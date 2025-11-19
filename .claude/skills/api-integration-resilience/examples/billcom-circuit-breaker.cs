using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using Polly.Bulkhead;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace SoloManager.Integration.BillCom
{
    #region Interfaces

    /// <summary>
    /// Bill.com API client interface for purchase order and vendor management
    /// </summary>
    public interface IBillComClient
    {
        /// <summary>
        /// Submits purchase order to Bill.com with circuit breaker and bulkhead protection
        /// </summary>
        Task<PurchaseOrder> SubmitPurchaseOrderAsync(PurchaseOrder po, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves vendor information from Bill.com
        /// </summary>
        Task<Vendor> GetVendorAsync(int vendorId, CancellationToken cancellationToken = default);
    }

    #endregion

    #region Models

    /// <summary>
    /// Purchase order model for Bill.com submission
    /// </summary>
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        public string BillComId { get; set; }
        public int VendorId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public List<PurchaseOrderLineItem> LineItems { get; set; } = new List<PurchaseOrderLineItem>();
    }

    /// <summary>
    /// Purchase order line item
    /// </summary>
    public class PurchaseOrderLineItem
    {
        public int LineItemId { get; set; }
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    /// <summary>
    /// Vendor model
    /// </summary>
    public class Vendor
    {
        public int VendorId { get; set; }
        public string BillComId { get; set; }
        public string VendorName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

    #endregion

    #region Custom Exceptions

    /// <summary>
    /// Base exception for Bill.com integration errors
    /// </summary>
    public class BillComException : Exception
    {
        public HttpStatusCode? StatusCode { get; set; }

        public BillComException(string message) : base(message) { }

        public BillComException(string message, Exception innerException)
            : base(message, innerException) { }

        public BillComException(string message, HttpStatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>
    /// Exception for rate limiting (429 Too Many Requests)
    /// </summary>
    public class RateLimitException : BillComException
    {
        public TimeSpan RetryAfter { get; set; }

        public RateLimitException(string message, TimeSpan retryAfter) : base(message)
        {
            RetryAfter = retryAfter;
        }
    }

    /// <summary>
    /// Exception when circuit breaker is open
    /// </summary>
    public class CircuitBreakerOpenException : BillComException
    {
        public CircuitBreakerOpenException(string message) : base(message) { }
    }

    /// <summary>
    /// Exception when bulkhead is full (too many concurrent requests)
    /// </summary>
    public class BulkheadFullException : BillComException
    {
        public BulkheadFullException(string message) : base(message) { }
    }

    #endregion

    #region Circuit Breaker State Management

    /// <summary>
    /// Circuit breaker states
    /// </summary>
    public enum CircuitBreakerState
    {
        Closed,   // Normal operation - requests flowing
        Open,     // Too many failures - requests blocked
        HalfOpen  // Testing if service recovered
    }

    /// <summary>
    /// Circuit breaker state store for monitoring
    /// </summary>
    public interface ICircuitBreakerStateStore
    {
        void RecordStateChange(string serviceName, CircuitBreakerState state, string reason);
        CircuitBreakerState GetCurrentState(string serviceName);
        List<CircuitBreakerEvent> GetRecentEvents(string serviceName, int count = 10);
    }

    /// <summary>
    /// Circuit breaker event for audit trail
    /// </summary>
    public class CircuitBreakerEvent
    {
        public DateTime Timestamp { get; set; }
        public string ServiceName { get; set; }
        public CircuitBreakerState State { get; set; }
        public string Reason { get; set; }
    }

    /// <summary>
    /// In-memory circuit breaker state store
    /// </summary>
    public class InMemoryCircuitBreakerStateStore : ICircuitBreakerStateStore
    {
        private readonly ConcurrentDictionary<string, CircuitBreakerState> _currentStates = new();
        private readonly ConcurrentDictionary<string, List<CircuitBreakerEvent>> _events = new();
        private readonly ILogger<InMemoryCircuitBreakerStateStore> _logger;

        public InMemoryCircuitBreakerStateStore(ILogger<InMemoryCircuitBreakerStateStore> logger)
        {
            _logger = logger;
        }

        public void RecordStateChange(string serviceName, CircuitBreakerState state, string reason)
        {
            _currentStates[serviceName] = state;

            var @event = new CircuitBreakerEvent
            {
                Timestamp = DateTime.UtcNow,
                ServiceName = serviceName,
                State = state,
                Reason = reason
            };

            _events.AddOrUpdate(
                serviceName,
                new List<CircuitBreakerEvent> { @event },
                (key, existing) =>
                {
                    existing.Insert(0, @event);
                    // Keep last 100 events
                    if (existing.Count > 100)
                        existing.RemoveRange(100, existing.Count - 100);
                    return existing;
                });

            _logger.LogInformation(
                "Circuit breaker state change: {ServiceName} -> {State}. Reason: {Reason}",
                serviceName, state, reason);

            // Send alerts for Open state
            if (state == CircuitBreakerState.Open)
            {
                _logger.LogError("🚨 Circuit breaker OPEN for {ServiceName}. Integration unavailable.", serviceName);
                // TODO: Send alert via email/Slack/PagerDuty
            }
        }

        public CircuitBreakerState GetCurrentState(string serviceName)
        {
            return _currentStates.TryGetValue(serviceName, out var state) ? state : CircuitBreakerState.Closed;
        }

        public List<CircuitBreakerEvent> GetRecentEvents(string serviceName, int count = 10)
        {
            if (_events.TryGetValue(serviceName, out var events))
            {
                return events.Take(count).ToList();
            }
            return new List<CircuitBreakerEvent>();
        }
    }

    #endregion

    #region Fallback Strategies

    /// <summary>
    /// Purchase order queue for fallback when Bill.com is unavailable
    /// </summary>
    public interface IPurchaseOrderQueue
    {
        Task EnqueueAsync(PurchaseOrder po);
        Task<List<PurchaseOrder>> GetPendingOrdersAsync();
    }

    /// <summary>
    /// In-memory purchase order queue (use persistent storage in production)
    /// </summary>
    public class InMemoryPurchaseOrderQueue : IPurchaseOrderQueue
    {
        private readonly ConcurrentQueue<PurchaseOrder> _queue = new();
        private readonly ILogger<InMemoryPurchaseOrderQueue> _logger;

        public InMemoryPurchaseOrderQueue(ILogger<InMemoryPurchaseOrderQueue> logger)
        {
            _logger = logger;
        }

        public Task EnqueueAsync(PurchaseOrder po)
        {
            _queue.Enqueue(po);
            _logger.LogWarning(
                "Purchase order {POId} queued for later submission to Bill.com. Queue size: {QueueSize}",
                po.PurchaseOrderId, _queue.Count);
            return Task.CompletedTask;
        }

        public Task<List<PurchaseOrder>> GetPendingOrdersAsync()
        {
            return Task.FromResult(_queue.ToList());
        }
    }

    /// <summary>
    /// Vendor data cache for fallback when Bill.com is unavailable
    /// </summary>
    public interface IBillComCache
    {
        Task<Vendor> GetVendorAsync(int vendorId);
        Task SetVendorAsync(Vendor vendor, TimeSpan expiration);
    }

    /// <summary>
    /// Memory cache implementation for vendor data
    /// </summary>
    public class BillComCache : IBillComCache
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<BillComCache> _logger;

        public BillComCache(IMemoryCache cache, ILogger<BillComCache> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task<Vendor> GetVendorAsync(int vendorId)
        {
            if (_cache.TryGetValue($"vendor_{vendorId}", out Vendor vendor))
            {
                _logger.LogInformation("Vendor {VendorId} retrieved from cache", vendorId);
                return Task.FromResult(vendor);
            }
            return Task.FromResult<Vendor>(null);
        }

        public Task SetVendorAsync(Vendor vendor, TimeSpan expiration)
        {
            _cache.Set($"vendor_{vendor.VendorId}", vendor, expiration);
            _logger.LogDebug("Vendor {VendorId} cached for {Expiration}s", vendor.VendorId, expiration.TotalSeconds);
            return Task.CompletedTask;
        }
    }

    #endregion

    #region Bill.com Client Implementation

    /// <summary>
    /// Bill.com API client with comprehensive resilience patterns:
    /// - Circuit breaker (5 failures → 60s break)
    /// - Bulkhead isolation (max 10 concurrent requests)
    /// - Retry with exponential backoff
    /// - Fallback strategies (queue, cache)
    /// - Retry-After header support
    /// </summary>
    public class BillComClient : IBillComClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BillComClient> _logger;
        private readonly IConfiguration _configuration;
        private readonly IPurchaseOrderQueue _poQueue;
        private readonly IBillComCache _cache;
        private readonly ICircuitBreakerStateStore _stateStore;

        private const string SERVICE_NAME = "BillCom";

        public BillComClient(
            HttpClient httpClient,
            ILogger<BillComClient> logger,
            IConfiguration configuration,
            IPurchaseOrderQueue poQueue,
            IBillComCache cache,
            ICircuitBreakerStateStore stateStore)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _poQueue = poQueue ?? throw new ArgumentNullException(nameof(poQueue));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _stateStore = stateStore ?? throw new ArgumentNullException(nameof(stateStore));
        }

        /// <summary>
        /// Submits purchase order to Bill.com with circuit breaker protection
        /// </summary>
        public async Task<PurchaseOrder> SubmitPurchaseOrderAsync(PurchaseOrder po, CancellationToken cancellationToken = default)
        {
            if (po == null)
                throw new ArgumentNullException(nameof(po));

            try
            {
                _logger.LogInformation("Submitting purchase order {POId} to Bill.com", po.PurchaseOrderId);

                // Add API credentials
                var apiKey = _configuration["BillCom:ApiKey"];
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);

                // Add idempotency key for safe retries
                var idempotencyKey = $"po-{po.PurchaseOrderId}-{DateTime.UtcNow:yyyyMMddHHmmss}";
                _httpClient.DefaultRequestHeaders.Add("Idempotency-Key", idempotencyKey);

                // Build request
                var request = new HttpRequestMessage(HttpMethod.Post, "purchaseorder")
                {
                    Content = new StringContent(JsonConvert.SerializeObject(po), Encoding.UTF8, "application/json")
                };

                // Send request (Polly policies applied automatically)
                var response = await _httpClient.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var submittedPo = JsonConvert.DeserializeObject<PurchaseOrder>(content);

                    _logger.LogInformation(
                        "Purchase order {POId} submitted successfully. BillComId: {BillComId}",
                        po.PurchaseOrderId, submittedPo.BillComId);

                    return submittedPo;
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    // Handle rate limiting
                    var retryAfter = GetRetryDelay(response);
                    _logger.LogWarning(
                        "Bill.com rate limit exceeded for PO {POId}. Retry after {RetryAfterSeconds}s",
                        po.PurchaseOrderId, retryAfter.TotalSeconds);

                    throw new RateLimitException($"Rate limit exceeded. Retry after {retryAfter.TotalSeconds}s", retryAfter);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Bill.com submission failed for PO {POId}. Status: {StatusCode}, Error: {Error}",
                        po.PurchaseOrderId, response.StatusCode, errorContent);

                    throw new BillComException($"Failed to submit purchase order: {response.StatusCode}", response.StatusCode);
                }
            }
            catch (BrokenCircuitException ex)
            {
                _logger.LogError(ex, "Circuit breaker is OPEN. Bill.com unavailable for PO {POId}", po.PurchaseOrderId);

                // Fallback: Queue for later submission
                await _poQueue.EnqueueAsync(po);

                throw new CircuitBreakerOpenException($"Bill.com temporarily unavailable. Purchase order queued for later submission.");
            }
            catch (BulkheadRejectedException ex)
            {
                _logger.LogError(ex, "Bulkhead full. Too many concurrent requests to Bill.com for PO {POId}", po.PurchaseOrderId);

                // Fallback: Queue for later submission
                await _poQueue.EnqueueAsync(po);

                throw new BulkheadFullException("Too many concurrent Bill.com requests. Purchase order queued for retry.");
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogError(ex, "Request to Bill.com timed out for PO {POId}", po.PurchaseOrderId);
                throw new BillComException("Bill.com request timed out", ex);
            }
            catch (BillComException)
            {
                // Re-throw Bill.com-specific exceptions
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error submitting PO {POId} to Bill.com", po.PurchaseOrderId);
                throw new BillComException("Unexpected error during Bill.com submission", ex);
            }
        }

        /// <summary>
        /// Retrieves vendor information with cache fallback
        /// </summary>
        public async Task<Vendor> GetVendorAsync(int vendorId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Retrieving vendor {VendorId} from Bill.com", vendorId);

                // Add API credentials
                var apiKey = _configuration["BillCom:ApiKey"];
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);

                // Send request
                var response = await _httpClient.GetAsync($"vendor/{vendorId}", cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var vendor = JsonConvert.DeserializeObject<Vendor>(content);

                    // Cache for future fallback
                    await _cache.SetVendorAsync(vendor, TimeSpan.FromHours(1));

                    _logger.LogInformation("Vendor {VendorId} retrieved successfully", vendorId);
                    return vendor;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Failed to retrieve vendor {VendorId}. Status: {StatusCode}, Error: {Error}",
                        vendorId, response.StatusCode, errorContent);

                    throw new BillComException($"Failed to retrieve vendor: {response.StatusCode}", response.StatusCode);
                }
            }
            catch (BrokenCircuitException ex)
            {
                _logger.LogWarning(ex, "Circuit breaker open. Attempting cache fallback for vendor {VendorId}", vendorId);

                // Fallback: Try cache
                var cachedVendor = await _cache.GetVendorAsync(vendorId);
                if (cachedVendor != null)
                {
                    _logger.LogInformation("Vendor {VendorId} retrieved from cache (Bill.com unavailable)", vendorId);
                    return cachedVendor;
                }

                throw new CircuitBreakerOpenException($"Bill.com unavailable and no cached vendor data for VendorId {vendorId}");
            }
            catch (BillComException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving vendor {VendorId} from Bill.com", vendorId);
                throw new BillComException("Unexpected error retrieving vendor", ex);
            }
        }

        /// <summary>
        /// Extracts retry delay from Retry-After header
        /// </summary>
        private TimeSpan GetRetryDelay(HttpResponseMessage response, int defaultSeconds = 60)
        {
            if (response.StatusCode == HttpStatusCode.TooManyRequests && response.Headers.RetryAfter != null)
            {
                if (response.Headers.RetryAfter.Delta.HasValue)
                    return response.Headers.RetryAfter.Delta.Value;

                if (response.Headers.RetryAfter.Date.HasValue)
                    return response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow;
            }

            return TimeSpan.FromSeconds(defaultSeconds);
        }
    }

    #endregion

    #region Startup Configuration

    /// <summary>
    /// HttpClientFactory configuration with circuit breaker and bulkhead
    /// </summary>
    public static class BillComServiceExtensions
    {
        /// <summary>
        /// Registers Bill.com client with comprehensive resilience policies
        /// </summary>
        public static IServiceCollection AddBillComClient(this IServiceCollection services, IConfiguration configuration)
        {
            // Register dependencies
            services.AddMemoryCache();
            services.AddSingleton<ICircuitBreakerStateStore, InMemoryCircuitBreakerStateStore>();
            services.AddSingleton<IPurchaseOrderQueue, InMemoryPurchaseOrderQueue>();
            services.AddScoped<IBillComCache, BillComCache>();

            // Register typed HttpClient with resilience policies
            services.AddHttpClient<IBillComClient, BillComClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["BillCom:BaseUrl"] ?? "https://api.bill.com/api/v2/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("User-Agent", "SoloManager/1.0");
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .AddPolicyHandler(GetBulkheadPolicy())        // Outermost: Limit concurrency
            .AddPolicyHandler(GetCircuitBreakerPolicy())  // Circuit breaker
            .AddPolicyHandler(GetRetryPolicy())           // Retry with backoff
            .AddPolicyHandler(GetTimeoutPolicy())         // Innermost: Timeout per attempt
            .SetHandlerLifetime(TimeSpan.FromMinutes(5));

            return services;
        }

        /// <summary>
        /// Bulkhead policy: Limit concurrent requests to prevent resource exhaustion
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetBulkheadPolicy()
        {
            return Policy.BulkheadAsync<HttpResponseMessage>(
                maxParallelization: 10,   // Max 10 concurrent requests
                maxQueuingActions: 20,    // Max 20 queued requests
                onBulkheadRejectedAsync: context =>
                {
                    var logger = context.GetLogger();
                    logger?.LogWarning("Bill.com bulkhead REJECTED request (queue full)");
                    return Task.CompletedTask;
                });
        }

        /// <summary>
        /// Circuit breaker policy: 5 failures → 60s break
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<TimeoutRejectedException>()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5, // Open after 5 consecutive failures
                    durationOfBreak: TimeSpan.FromSeconds(60), // Stay open for 60 seconds
                    onBreak: (outcome, duration, context) =>
                    {
                        var logger = context.GetLogger();
                        var stateStore = context.GetStateStore();

                        logger?.LogError(
                            "Bill.com circuit breaker OPENED for {Duration}s. Status: {StatusCode}, Reason: {Reason}",
                            duration.TotalSeconds,
                            outcome.Result?.StatusCode,
                            outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message);

                        stateStore?.RecordStateChange(
                            "BillCom",
                            CircuitBreakerState.Open,
                            outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message);
                    },
                    onReset: context =>
                    {
                        var logger = context.GetLogger();
                        var stateStore = context.GetStateStore();

                        logger?.LogInformation("Bill.com circuit breaker RESET");
                        stateStore?.RecordStateChange("BillCom", CircuitBreakerState.Closed, "Service recovered");
                    },
                    onHalfOpen: () =>
                    {
                        Console.WriteLine("Bill.com circuit breaker HALF-OPEN (testing recovery)");
                    });
        }

        /// <summary>
        /// Retry policy with exponential backoff and Retry-After support
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            var random = new Random();

            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<TimeoutRejectedException>()
                .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests)
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: (retryAttempt, outcome, context) =>
                    {
                        // Handle Retry-After header for 429 responses
                        if (outcome.Result?.StatusCode == HttpStatusCode.TooManyRequests)
                        {
                            var retryAfter = outcome.Result.Headers.RetryAfter;
                            if (retryAfter?.Delta.HasValue == true)
                                return retryAfter.Delta.Value;
                        }

                        // Exponential backoff: 2s, 4s, 8s + jitter
                        var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));
                        var jitter = TimeSpan.FromMilliseconds(random.Next(0, 1000));

                        return exponentialDelay + jitter;
                    },
                    onRetryAsync: (outcome, timespan, retryAttempt, context) =>
                    {
                        var logger = context.GetLogger();
                        logger?.LogWarning(
                            "Bill.com retry attempt {RetryAttempt} after {Delay}ms. Status: {StatusCode}, Reason: {Reason}",
                            retryAttempt,
                            timespan.TotalMilliseconds,
                            outcome.Result?.StatusCode,
                            outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message);

                        return Task.CompletedTask;
                    });
        }

        /// <summary>
        /// Timeout policy: 30s per request
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
                timeout: TimeSpan.FromSeconds(30),
                onTimeoutAsync: (context, timespan, task) =>
                {
                    var logger = context.GetLogger();
                    logger?.LogWarning("Bill.com request timeout after {Timeout}s", timespan.TotalSeconds);
                    return Task.CompletedTask;
                });
        }

        /// <summary>
        /// Extension method to retrieve ILogger from Polly context
        /// </summary>
        private static ILogger GetLogger(this Context context)
        {
            if (context.TryGetValue("Logger", out var logger))
            {
                return logger as ILogger;
            }
            return null;
        }

        /// <summary>
        /// Extension method to retrieve circuit breaker state store from Polly context
        /// </summary>
        private static ICircuitBreakerStateStore GetStateStore(this Context context)
        {
            if (context.TryGetValue("StateStore", out var store))
            {
                return store as ICircuitBreakerStateStore;
            }
            return null;
        }
    }

    #endregion
}
