using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace SoloManager.Integration.Resilience
{
    #region Models

    /// <summary>
    /// Email message model
    /// </summary>
    public class EmailMessage
    {
        public int EmailId { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } // Sent, Queued, Failed
    }

    /// <summary>
    /// Pricing calculation request
    /// </summary>
    public class PricingRequest
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public int CustomerId { get; set; }
        public string ProjectType { get; set; }
    }

    /// <summary>
    /// Pricing calculation response
    /// </summary>
    public class PricingResponse
    {
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountApplied { get; set; }
        public string PricingTier { get; set; }
        public bool IsEstimate { get; set; } // True if from cache/fallback
    }

    /// <summary>
    /// Vendor approval request
    /// </summary>
    public class VendorApprovalRequest
    {
        public int PurchaseOrderId { get; set; }
        public int VendorId { get; set; }
        public decimal Amount { get; set; }
        public string Justification { get; set; }
    }

    /// <summary>
    /// Vendor approval response
    /// </summary>
    public class VendorApprovalResponse
    {
        public int ApprovalId { get; set; }
        public string Status { get; set; } // Approved, Rejected, Pending
        public string ApproverName { get; set; }
        public DateTime ApprovedAt { get; set; }
        public bool RequiresManualReview { get; set; }
    }

    #endregion

    #region Email Service with Queue Fallback

    /// <summary>
    /// Email service interface
    /// </summary>
    public interface IEmailClient
    {
        /// <summary>
        /// Sends email with fallback to queue on timeout
        /// </summary>
        Task<bool> SendEmailAsync(EmailMessage email, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Email queue for fallback when SendGrid is slow/unavailable
    /// </summary>
    public interface IEmailQueue
    {
        Task EnqueueAsync(EmailMessage email);
        Task<List<EmailMessage>> GetPendingEmailsAsync();
    }

    /// <summary>
    /// In-memory email queue
    /// </summary>
    public class InMemoryEmailQueue : IEmailQueue
    {
        private readonly ConcurrentQueue<EmailMessage> _queue = new();
        private readonly ILogger<InMemoryEmailQueue> _logger;

        public InMemoryEmailQueue(ILogger<InMemoryEmailQueue> logger)
        {
            _logger = logger;
        }

        public Task EnqueueAsync(EmailMessage email)
        {
            email.Status = "Queued";
            _queue.Enqueue(email);
            _logger.LogWarning(
                "Email {EmailId} queued for later delivery. Queue size: {QueueSize}",
                email.EmailId, _queue.Count);
            return Task.CompletedTask;
        }

        public Task<List<EmailMessage>> GetPendingEmailsAsync()
        {
            return Task.FromResult(_queue.ToList());
        }
    }

    /// <summary>
    /// SendGrid email client with 10s timeout and queue fallback
    /// </summary>
    public class SendGridEmailClient : IEmailClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SendGridEmailClient> _logger;
        private readonly IConfiguration _configuration;
        private readonly IEmailQueue _emailQueue;

        public SendGridEmailClient(
            HttpClient httpClient,
            ILogger<SendGridEmailClient> logger,
            IConfiguration configuration,
            IEmailQueue emailQueue)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            _emailQueue = emailQueue;
        }

        /// <summary>
        /// Sends email with timeout and queue fallback
        /// </summary>
        public async Task<bool> SendEmailAsync(EmailMessage email, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Sending email {EmailId} to {Recipient}", email.EmailId, email.To);

                // Add SendGrid API key
                var apiKey = _configuration["SendGrid:ApiKey"];
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                // Build request
                var request = new HttpRequestMessage(HttpMethod.Post, "mail/send")
                {
                    Content = new StringContent(JsonConvert.SerializeObject(new
                    {
                        personalizations = new[] { new { to = new[] { new { email = email.To } } } },
                        from = new { email = _configuration["SendGrid:FromEmail"] },
                        subject = email.Subject,
                        content = new[] { new { type = "text/html", value = email.Body } }
                    }), Encoding.UTF8, "application/json")
                };

                // Send request (timeout policy applied automatically)
                var response = await _httpClient.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    email.Status = "Sent";
                    _logger.LogInformation("Email {EmailId} sent successfully", email.EmailId);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Failed to send email {EmailId}. Status: {StatusCode}, Error: {Error}",
                        email.EmailId, response.StatusCode, errorContent);

                    // Fallback: Queue for retry
                    await _emailQueue.EnqueueAsync(email);
                    return false;
                }
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogWarning(ex, "Email {EmailId} send timed out. Queuing for later delivery.", email.EmailId);

                // Fallback: Queue email for background processing
                await _emailQueue.EnqueueAsync(email);
                return false; // Indicate async delivery
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error sending email {EmailId}", email.EmailId);

                // Fallback: Queue for retry
                await _emailQueue.EnqueueAsync(email);
                return false;
            }
        }
    }

    #endregion

    #region Pricing Service with Cache Fallback

    /// <summary>
    /// Pricing service interface
    /// </summary>
    public interface IPricingServiceClient
    {
        /// <summary>
        /// Calculates pricing with fallback to cached estimates on timeout
        /// </summary>
        Task<PricingResponse> CalculatePricingAsync(PricingRequest request, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Pricing cache for fallback when pricing service is slow
    /// </summary>
    public interface IPricingCache
    {
        Task<PricingResponse> GetEstimateAsync(int itemId, int customerId);
        Task SetPricingAsync(PricingRequest request, PricingResponse response, TimeSpan expiration);
    }

    /// <summary>
    /// Memory cache implementation for pricing estimates
    /// </summary>
    public class PricingCache : IPricingCache
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<PricingCache> _logger;

        public PricingCache(IMemoryCache cache, ILogger<PricingCache> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task<PricingResponse> GetEstimateAsync(int itemId, int customerId)
        {
            var cacheKey = $"pricing_{itemId}_{customerId}";
            if (_cache.TryGetValue(cacheKey, out PricingResponse estimate))
            {
                estimate.IsEstimate = true; // Mark as estimate (not real-time)
                _logger.LogInformation("Pricing estimate retrieved from cache for Item {ItemId}, Customer {CustomerId}",
                    itemId, customerId);
                return Task.FromResult(estimate);
            }
            return Task.FromResult<PricingResponse>(null);
        }

        public Task SetPricingAsync(PricingRequest request, PricingResponse response, TimeSpan expiration)
        {
            var cacheKey = $"pricing_{request.ItemId}_{request.CustomerId}";
            _cache.Set(cacheKey, response, expiration);
            _logger.LogDebug("Pricing cached for Item {ItemId}, Customer {CustomerId} for {Expiration}s",
                request.ItemId, request.CustomerId, expiration.TotalSeconds);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Pricing service client with 5s timeout and cache fallback
    /// </summary>
    public class PricingServiceClient : IPricingServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PricingServiceClient> _logger;
        private readonly IPricingCache _cache;

        public PricingServiceClient(
            HttpClient httpClient,
            ILogger<PricingServiceClient> logger,
            IPricingCache cache)
        {
            _httpClient = httpClient;
            _logger = logger;
            _cache = cache;
        }

        /// <summary>
        /// Calculates pricing with cache fallback on timeout
        /// </summary>
        public async Task<PricingResponse> CalculatePricingAsync(PricingRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation(
                    "Calculating pricing for Item {ItemId}, Customer {CustomerId}, Quantity {Quantity}",
                    request.ItemId, request.CustomerId, request.Quantity);

                // Build request
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, "pricing/calculate")
                {
                    Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json")
                };

                // Send request (5s timeout applied automatically)
                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var pricingResponse = JsonConvert.DeserializeObject<PricingResponse>(content);
                    pricingResponse.IsEstimate = false; // Real-time pricing

                    // Cache for future fallback
                    await _cache.SetPricingAsync(request, pricingResponse, TimeSpan.FromHours(1));

                    _logger.LogInformation(
                        "Pricing calculated for Item {ItemId}: ${UnitPrice} (Total: ${TotalPrice})",
                        request.ItemId, pricingResponse.UnitPrice, pricingResponse.TotalPrice);

                    return pricingResponse;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Pricing calculation failed for Item {ItemId}. Status: {StatusCode}, Error: {Error}",
                        request.ItemId, response.StatusCode, errorContent);

                    // Fallback to cache
                    return await GetCachedEstimateOrDefault(request);
                }
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogWarning(ex,
                    "Pricing calculation timed out for Item {ItemId}. Using cached estimate.",
                    request.ItemId);

                // Fallback: Return cached estimate
                return await GetCachedEstimateOrDefault(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error calculating pricing for Item {ItemId}", request.ItemId);

                // Fallback to cache
                return await GetCachedEstimateOrDefault(request);
            }
        }

        /// <summary>
        /// Gets cached estimate or default fallback pricing
        /// </summary>
        private async Task<PricingResponse> GetCachedEstimateOrDefault(PricingRequest request)
        {
            // Try cache first
            var cachedEstimate = await _cache.GetEstimateAsync(request.ItemId, request.CustomerId);
            if (cachedEstimate != null)
            {
                _logger.LogInformation(
                    "Using cached pricing estimate for Item {ItemId}, Customer {CustomerId}",
                    request.ItemId, request.CustomerId);
                return cachedEstimate;
            }

            // Ultimate fallback: Return default estimate with warning
            _logger.LogWarning(
                "No cached pricing available for Item {ItemId}. Returning default estimate.",
                request.ItemId);

            return new PricingResponse
            {
                UnitPrice = 0,
                TotalPrice = 0,
                DiscountApplied = 0,
                PricingTier = "Default",
                IsEstimate = true
            };
        }
    }

    #endregion

    #region Vendor Approval Service with Manual Review Fallback

    /// <summary>
    /// Vendor approval service interface
    /// </summary>
    public interface IVendorApprovalClient
    {
        /// <summary>
        /// Requests vendor approval with fallback to manual review queue on timeout
        /// </summary>
        Task<VendorApprovalResponse> RequestApprovalAsync(VendorApprovalRequest request, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Manual review queue for fallback when automated approval service is slow
    /// </summary>
    public interface IManualReviewQueue
    {
        Task EnqueueAsync(VendorApprovalRequest request);
        Task<List<VendorApprovalRequest>> GetPendingReviewsAsync();
    }

    /// <summary>
    /// In-memory manual review queue
    /// </summary>
    public class InMemoryManualReviewQueue : IManualReviewQueue
    {
        private readonly ConcurrentQueue<VendorApprovalRequest> _queue = new();
        private readonly ILogger<InMemoryManualReviewQueue> _logger;

        public InMemoryManualReviewQueue(ILogger<InMemoryManualReviewQueue> logger)
        {
            _logger = logger;
        }

        public Task EnqueueAsync(VendorApprovalRequest request)
        {
            _queue.Enqueue(request);
            _logger.LogWarning(
                "Purchase order {POId} queued for manual review. Queue size: {QueueSize}",
                request.PurchaseOrderId, _queue.Count);
            return Task.CompletedTask;
        }

        public Task<List<VendorApprovalRequest>> GetPendingReviewsAsync()
        {
            return Task.FromResult(_queue.ToList());
        }
    }

    /// <summary>
    /// Vendor approval client with 15s timeout and manual review fallback
    /// </summary>
    public class VendorApprovalClient : IVendorApprovalClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<VendorApprovalClient> _logger;
        private readonly IManualReviewQueue _manualReviewQueue;

        public VendorApprovalClient(
            HttpClient httpClient,
            ILogger<VendorApprovalClient> logger,
            IManualReviewQueue manualReviewQueue)
        {
            _httpClient = httpClient;
            _logger = logger;
            _manualReviewQueue = manualReviewQueue;
        }

        /// <summary>
        /// Requests vendor approval with manual review fallback on timeout
        /// </summary>
        public async Task<VendorApprovalResponse> RequestApprovalAsync(
            VendorApprovalRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation(
                    "Requesting vendor approval for PO {POId}, Vendor {VendorId}, Amount ${Amount}",
                    request.PurchaseOrderId, request.VendorId, request.Amount);

                // Build request
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, "approval/vendor")
                {
                    Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json")
                };

                // Send request (15s timeout applied automatically)
                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var approvalResponse = JsonConvert.DeserializeObject<VendorApprovalResponse>(content);
                    approvalResponse.RequiresManualReview = false;

                    _logger.LogInformation(
                        "Vendor approval {Status} for PO {POId} by {Approver}",
                        approvalResponse.Status, request.PurchaseOrderId, approvalResponse.ApproverName);

                    return approvalResponse;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Vendor approval request failed for PO {POId}. Status: {StatusCode}, Error: {Error}",
                        request.PurchaseOrderId, response.StatusCode, errorContent);

                    // Fallback to manual review
                    return await QueueForManualReview(request);
                }
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogWarning(ex,
                    "Vendor approval request timed out for PO {POId}. Routing to manual review queue.",
                    request.PurchaseOrderId);

                // Fallback: Queue for manual review
                return await QueueForManualReview(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error requesting approval for PO {POId}", request.PurchaseOrderId);

                // Fallback to manual review
                return await QueueForManualReview(request);
            }
        }

        /// <summary>
        /// Queues request for manual review and returns pending response
        /// </summary>
        private async Task<VendorApprovalResponse> QueueForManualReview(VendorApprovalRequest request)
        {
            await _manualReviewQueue.EnqueueAsync(request);

            _logger.LogInformation(
                "PO {POId} routed to manual review queue. User will be notified when reviewed.",
                request.PurchaseOrderId);

            return new VendorApprovalResponse
            {
                ApprovalId = 0,
                Status = "Pending",
                ApproverName = "Manual Review Queue",
                ApprovedAt = DateTime.UtcNow,
                RequiresManualReview = true
            };
        }
    }

    #endregion

    #region Startup Configuration

    /// <summary>
    /// Service registration for timeout and fallback patterns
    /// </summary>
    public static class TimeoutFallbackServiceExtensions
    {
        /// <summary>
        /// Registers all three services with timeout and fallback patterns
        /// </summary>
        public static IServiceCollection AddResilientIntegrations(this IServiceCollection services, IConfiguration configuration)
        {
            // Register shared dependencies
            services.AddMemoryCache();

            // Email service with 10s timeout and queue fallback
            services.AddSingleton<IEmailQueue, InMemoryEmailQueue>();
            services.AddHttpClient<IEmailClient, SendGridEmailClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["SendGrid:BaseUrl"] ?? "https://api.sendgrid.com/v3/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.Timeout = TimeSpan.FromSeconds(10); // Short timeout for email
            })
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetTimeoutPolicy(TimeSpan.FromSeconds(10)));

            // Pricing service with 5s timeout and cache fallback
            services.AddScoped<IPricingCache, PricingCache>();
            services.AddHttpClient<IPricingServiceClient, PricingServiceClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["PricingService:BaseUrl"] ?? "http://localhost:5000/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.Timeout = TimeSpan.FromSeconds(5); // Very short timeout for pricing
            })
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetTimeoutPolicy(TimeSpan.FromSeconds(5)));

            // Vendor approval service with 15s timeout and manual review fallback
            services.AddSingleton<IManualReviewQueue, InMemoryManualReviewQueue>();
            services.AddHttpClient<IVendorApprovalClient, VendorApprovalClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["ApprovalService:BaseUrl"] ?? "http://localhost:5001/api/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.Timeout = TimeSpan.FromSeconds(15); // Longer timeout for approval workflow
            })
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetTimeoutPolicy(TimeSpan.FromSeconds(15)));

            return services;
        }

        /// <summary>
        /// Retry policy for all services
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            var random = new Random();

            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<TimeoutRejectedException>()
                .WaitAndRetryAsync(
                    retryCount: 2, // Only 2 retries (timeout scenarios require fast failure)
                    sleepDurationProvider: retryAttempt =>
                    {
                        var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));
                        var jitter = TimeSpan.FromMilliseconds(random.Next(0, 500));
                        return exponentialDelay + jitter;
                    },
                    onRetryAsync: (outcome, timespan, retryAttempt, context) =>
                    {
                        var logger = context.GetLogger();
                        logger?.LogWarning(
                            "Retry attempt {RetryAttempt} after {Delay}ms. Status: {StatusCode}",
                            retryAttempt,
                            timespan.TotalMilliseconds,
                            outcome.Result?.StatusCode);
                        return Task.CompletedTask;
                    });
        }

        /// <summary>
        /// Timeout policy factory (configurable per service)
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(TimeSpan timeout)
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
                timeout: timeout,
                onTimeoutAsync: (context, timespan, task) =>
                {
                    var logger = context.GetLogger();
                    logger?.LogWarning("Request timeout after {Timeout}s. Fallback will be triggered.", timespan.TotalSeconds);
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
    }

    #endregion
}
