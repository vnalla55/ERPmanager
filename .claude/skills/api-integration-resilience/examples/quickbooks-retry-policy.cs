using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace SoloManager.Integration.QuickBooks
{
    #region Interfaces

    /// <summary>
    /// QuickBooks API client interface for financial data synchronization
    /// </summary>
    public interface IQuickBooksClient
    {
        /// <summary>
        /// Synchronizes invoice to QuickBooks with retry logic and idempotency
        /// </summary>
        /// <param name="invoice">Invoice to sync</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Synced invoice with QuickBooks ID</returns>
        Task<Invoice> SyncInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default);

        /// <summary>
        /// Synchronizes payment to QuickBooks
        /// </summary>
        /// <param name="payment">Payment to sync</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Synced payment with QuickBooks ID</returns>
        Task<Payment> SyncPaymentAsync(Payment payment, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves company information from QuickBooks (lightweight health check)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Company information</returns>
        Task<CompanyInfo> GetCompanyInfoAsync(CancellationToken cancellationToken = default);
    }

    #endregion

    #region Models

    /// <summary>
    /// Invoice model for QuickBooks synchronization
    /// </summary>
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string QuickBooksId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public List<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();
    }

    /// <summary>
    /// Invoice line item model
    /// </summary>
    public class InvoiceLineItem
    {
        public int LineItemId { get; set; }
        public string Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Payment model for QuickBooks synchronization
    /// </summary>
    public class Payment
    {
        public int PaymentId { get; set; }
        public string QuickBooksId { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
    }

    /// <summary>
    /// QuickBooks company information
    /// </summary>
    public class CompanyInfo
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string LegalName { get; set; }
        public string Country { get; set; }
    }

    /// <summary>
    /// OAuth token response model
    /// </summary>
    public class OAuthTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }
    }

    #endregion

    #region Custom Exceptions

    /// <summary>
    /// Base exception for QuickBooks integration errors
    /// </summary>
    public class QuickBooksException : Exception
    {
        public HttpStatusCode? StatusCode { get; set; }

        public QuickBooksException(string message) : base(message) { }

        public QuickBooksException(string message, Exception innerException)
            : base(message, innerException) { }

        public QuickBooksException(string message, HttpStatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>
    /// Exception thrown when QuickBooks integration is temporarily unavailable (circuit breaker open)
    /// </summary>
    public class IntegrationUnavailableException : QuickBooksException
    {
        public IntegrationUnavailableException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when QuickBooks request times out
    /// </summary>
    public class IntegrationTimeoutException : QuickBooksException
    {
        public IntegrationTimeoutException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// Exception thrown when rate limit is exceeded
    /// </summary>
    public class RateLimitException : QuickBooksException
    {
        public TimeSpan RetryAfter { get; set; }

        public RateLimitException(string message, TimeSpan retryAfter) : base(message)
        {
            RetryAfter = retryAfter;
        }
    }

    #endregion

    #region QuickBooks Client Implementation

    /// <summary>
    /// QuickBooks API client with comprehensive resilience patterns:
    /// - Retry with exponential backoff and jitter
    /// - Circuit breaker pattern
    /// - OAuth token refresh
    /// - Idempotency for safe retries
    /// - Retry-After header respect
    /// </summary>
    public class QuickBooksClient : IQuickBooksClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<QuickBooksClient> _logger;
        private readonly IConfiguration _configuration;
        private readonly ITokenCache _tokenCache;

        // QuickBooks API configuration
        private const string API_VERSION = "v3";
        private const int RATE_LIMIT_REQUESTS_PER_MINUTE = 500;

        public QuickBooksClient(
            HttpClient httpClient,
            ILogger<QuickBooksClient> logger,
            IConfiguration configuration,
            ITokenCache tokenCache)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _tokenCache = tokenCache ?? throw new ArgumentNullException(nameof(tokenCache));
        }

        /// <summary>
        /// Synchronizes invoice to QuickBooks with retry logic and idempotency
        /// </summary>
        public async Task<Invoice> SyncInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default)
        {
            if (invoice == null)
                throw new ArgumentNullException(nameof(invoice));

            try
            {
                _logger.LogInformation("Starting QuickBooks invoice sync for InvoiceId {InvoiceId}", invoice.InvoiceId);

                // Ensure valid OAuth token
                var accessToken = await GetAccessTokenAsync(cancellationToken);
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                // Add idempotency key for safe retries (stable across retry attempts)
                var idempotencyKey = GenerateIdempotencyKey("invoice", invoice.InvoiceId);

                // Build request
                var companyId = _configuration["QuickBooks:CompanyId"];
                var request = new HttpRequestMessage(HttpMethod.Post, $"company/{companyId}/invoice")
                {
                    Headers = { { "Idempotency-Key", idempotencyKey } },
                    Content = new StringContent(JsonConvert.SerializeObject(invoice), Encoding.UTF8, "application/json")
                };

                // Send request (Polly policies applied automatically via HttpClientFactory)
                var response = await _httpClient.SendAsync(request, cancellationToken);

                // Handle response
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var syncedInvoice = JsonConvert.DeserializeObject<Invoice>(content);

                    _logger.LogInformation(
                        "Invoice {InvoiceId} synced successfully to QuickBooks. QuickBooksId: {QuickBooksId}",
                        invoice.InvoiceId,
                        syncedInvoice.QuickBooksId);

                    return syncedInvoice;
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    // Handle rate limiting (Polly will retry based on Retry-After header)
                    var retryAfter = GetRetryDelay(response);
                    _logger.LogWarning(
                        "QuickBooks rate limit exceeded for Invoice {InvoiceId}. Retry after {RetryAfterSeconds}s",
                        invoice.InvoiceId,
                        retryAfter.TotalSeconds);

                    throw new RateLimitException($"Rate limit exceeded. Retry after {retryAfter.TotalSeconds}s", retryAfter);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "QuickBooks invoice sync failed for InvoiceId {InvoiceId}. Status: {StatusCode}, Error: {Error}",
                        invoice.InvoiceId,
                        response.StatusCode,
                        errorContent);

                    throw new QuickBooksException($"Failed to sync invoice: {response.StatusCode}", response.StatusCode);
                }
            }
            catch (BrokenCircuitException ex)
            {
                _logger.LogError(ex, "Circuit breaker is OPEN. QuickBooks integration unavailable for Invoice {InvoiceId}", invoice.InvoiceId);
                throw new IntegrationUnavailableException("QuickBooks service temporarily unavailable", ex);
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogError(ex, "Request to QuickBooks timed out for Invoice {InvoiceId}", invoice.InvoiceId);
                throw new IntegrationTimeoutException("QuickBooks request timed out", ex);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request to QuickBooks failed for Invoice {InvoiceId}", invoice.InvoiceId);
                throw new QuickBooksException("QuickBooks request failed", ex);
            }
            catch (QuickBooksException)
            {
                // Re-throw QuickBooks-specific exceptions
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error syncing Invoice {InvoiceId} to QuickBooks", invoice.InvoiceId);
                throw new QuickBooksException("Unexpected error during QuickBooks sync", ex);
            }
        }

        /// <summary>
        /// Synchronizes payment to QuickBooks
        /// </summary>
        public async Task<Payment> SyncPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            try
            {
                _logger.LogInformation("Starting QuickBooks payment sync for PaymentId {PaymentId}", payment.PaymentId);

                // Ensure valid OAuth token
                var accessToken = await GetAccessTokenAsync(cancellationToken);
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                // Add idempotency key
                var idempotencyKey = GenerateIdempotencyKey("payment", payment.PaymentId);

                // Build request
                var companyId = _configuration["QuickBooks:CompanyId"];
                var request = new HttpRequestMessage(HttpMethod.Post, $"company/{companyId}/payment")
                {
                    Headers = { { "Idempotency-Key", idempotencyKey } },
                    Content = new StringContent(JsonConvert.SerializeObject(payment), Encoding.UTF8, "application/json")
                };

                // Send request
                var response = await _httpClient.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var syncedPayment = JsonConvert.DeserializeObject<Payment>(content);

                    _logger.LogInformation(
                        "Payment {PaymentId} synced successfully to QuickBooks. QuickBooksId: {QuickBooksId}",
                        payment.PaymentId,
                        syncedPayment.QuickBooksId);

                    return syncedPayment;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "QuickBooks payment sync failed for PaymentId {PaymentId}. Status: {StatusCode}, Error: {Error}",
                        payment.PaymentId,
                        response.StatusCode,
                        errorContent);

                    throw new QuickBooksException($"Failed to sync payment: {response.StatusCode}", response.StatusCode);
                }
            }
            catch (BrokenCircuitException ex)
            {
                _logger.LogError(ex, "Circuit breaker is OPEN. QuickBooks integration unavailable for Payment {PaymentId}", payment.PaymentId);
                throw new IntegrationUnavailableException("QuickBooks service temporarily unavailable", ex);
            }
            catch (TimeoutRejectedException ex)
            {
                _logger.LogError(ex, "Request to QuickBooks timed out for Payment {PaymentId}", payment.PaymentId);
                throw new IntegrationTimeoutException("QuickBooks request timed out", ex);
            }
        }

        /// <summary>
        /// Retrieves company information (lightweight health check)
        /// </summary>
        public async Task<CompanyInfo> GetCompanyInfoAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var accessToken = await GetAccessTokenAsync(cancellationToken);
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var companyId = _configuration["QuickBooks:CompanyId"];
                var response = await _httpClient.GetAsync($"company/{companyId}/companyinfo/{companyId}", cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<CompanyInfo>(content);
                }
                else
                {
                    throw new QuickBooksException($"Failed to retrieve company info: {response.StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex) when (!(ex is QuickBooksException))
            {
                _logger.LogError(ex, "Error retrieving QuickBooks company information");
                throw new QuickBooksException("Failed to retrieve company information", ex);
            }
        }

        #region Token Management

        /// <summary>
        /// Gets valid access token (from cache or refresh if expired)
        /// </summary>
        private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            // Check if cached token is still valid
            var cachedToken = await _tokenCache.GetTokenAsync("quickbooks_access_token");
            if (!string.IsNullOrEmpty(cachedToken))
            {
                _logger.LogDebug("Using cached QuickBooks access token");
                return cachedToken;
            }

            // Refresh token
            _logger.LogInformation("QuickBooks access token expired or missing. Refreshing...");
            var tokenResponse = await RefreshAccessTokenAsync(cancellationToken);

            // Cache new token (expires in 1 hour)
            await _tokenCache.SetTokenAsync("quickbooks_access_token", tokenResponse.AccessToken, TimeSpan.FromSeconds(tokenResponse.ExpiresIn - 60));
            await _tokenCache.SetTokenAsync("quickbooks_refresh_token", tokenResponse.RefreshToken, TimeSpan.FromDays(99)); // Refresh token expires in 100 days

            return tokenResponse.AccessToken;
        }

        /// <summary>
        /// Refreshes OAuth access token using refresh token
        /// </summary>
        private async Task<OAuthTokenResponse> RefreshAccessTokenAsync(CancellationToken cancellationToken)
        {
            var refreshToken = await _tokenCache.GetTokenAsync("quickbooks_refresh_token");
            if (string.IsNullOrEmpty(refreshToken))
            {
                throw new QuickBooksException("No refresh token available. Re-authentication required.");
            }

            var tokenEndpoint = _configuration["QuickBooks:TokenEndpoint"];
            var clientId = _configuration["QuickBooks:ClientId"];
            var clientSecret = _configuration["QuickBooks:ClientSecret"];

            var requestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("refresh_token", refreshToken),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret)
            });

            var response = await _httpClient.PostAsync(tokenEndpoint, requestContent, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OAuthTokenResponse>(content);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to refresh QuickBooks access token. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorContent);
                throw new QuickBooksException($"Failed to refresh access token: {response.StatusCode}");
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Generates stable idempotency key for safe retries
        /// </summary>
        private string GenerateIdempotencyKey(string entityType, int entityId)
        {
            // Use stable identifier to ensure same request = same idempotency key across retries
            var date = DateTime.UtcNow.ToString("yyyyMMdd");
            return $"solomanager-{entityType}-{entityId}-{date}";
        }

        /// <summary>
        /// Extracts retry delay from Retry-After header (for rate limiting)
        /// </summary>
        private TimeSpan GetRetryDelay(HttpResponseMessage response, int defaultSeconds = 60)
        {
            if (response.StatusCode == HttpStatusCode.TooManyRequests && response.Headers.RetryAfter != null)
            {
                // Check Retry-After header (can be seconds or HTTP date)
                if (response.Headers.RetryAfter.Delta.HasValue)
                    return response.Headers.RetryAfter.Delta.Value;

                if (response.Headers.RetryAfter.Date.HasValue)
                    return response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow;
            }

            return TimeSpan.FromSeconds(defaultSeconds);
        }

        #endregion
    }

    #endregion

    #region Token Cache Interface & Implementation

    /// <summary>
    /// Token cache interface for OAuth token storage
    /// </summary>
    public interface ITokenCache
    {
        Task<string> GetTokenAsync(string key);
        Task SetTokenAsync(string key, string token, TimeSpan expiration);
    }

    /// <summary>
    /// In-memory token cache implementation (use Redis in production)
    /// </summary>
    public class InMemoryTokenCache : ITokenCache
    {
        private static readonly Dictionary<string, CachedToken> _cache = new Dictionary<string, CachedToken>();
        private static readonly object _lock = new object();

        public Task<string> GetTokenAsync(string key)
        {
            lock (_lock)
            {
                if (_cache.TryGetValue(key, out var cached) && cached.ExpiresAt > DateTime.UtcNow)
                {
                    return Task.FromResult(cached.Token);
                }
                return Task.FromResult<string>(null);
            }
        }

        public Task SetTokenAsync(string key, string token, TimeSpan expiration)
        {
            lock (_lock)
            {
                _cache[key] = new CachedToken
                {
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.Add(expiration)
                };
            }
            return Task.CompletedTask;
        }

        private class CachedToken
        {
            public string Token { get; set; }
            public DateTime ExpiresAt { get; set; }
        }
    }

    #endregion

    #region Startup Configuration

    /// <summary>
    /// HttpClientFactory configuration with Polly resilience policies
    /// </summary>
    public static class QuickBooksServiceExtensions
    {
        /// <summary>
        /// Registers QuickBooks client with resilience policies
        /// </summary>
        public static IServiceCollection AddQuickBooksClient(this IServiceCollection services, IConfiguration configuration)
        {
            // Register token cache
            services.AddSingleton<ITokenCache, InMemoryTokenCache>();

            // Register typed HttpClient with resilience policies
            services.AddHttpClient<IQuickBooksClient, QuickBooksClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["QuickBooks:BaseUrl"] ?? "https://quickbooks.api.intuit.com/v3/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("User-Agent", "SoloManager/1.0");
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetCircuitBreakerPolicy())
            .SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Prevent socket exhaustion

            return services;
        }

        /// <summary>
        /// Retry policy with exponential backoff, jitter, and Retry-After support
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            var random = new Random();

            return HttpPolicyExtensions
                .HandleTransientHttpError() // 408, 5xx errors
                .Or<TimeoutRejectedException>() // Polly timeout
                .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests) // 429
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

                        // Exponential backoff: 2s, 4s, 8s
                        var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));

                        // Jitter: Add random 0-1000ms to prevent thundering herd
                        var jitter = TimeSpan.FromMilliseconds(random.Next(0, 1000));

                        return exponentialDelay + jitter;
                    },
                    onRetryAsync: (outcome, timespan, retryAttempt, context) =>
                    {
                        var logger = context.GetLogger();
                        logger?.LogWarning(
                            "QuickBooks retry attempt {RetryAttempt} after {Delay}ms. Status: {StatusCode}, Reason: {Reason}",
                            retryAttempt,
                            timespan.TotalMilliseconds,
                            outcome.Result?.StatusCode,
                            outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message);

                        return Task.CompletedTask;
                    });
        }

        /// <summary>
        /// Circuit breaker policy: 5 failures → 30s break
        /// </summary>
        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5, // Open after 5 consecutive failures
                    durationOfBreak: TimeSpan.FromSeconds(30), // Stay open for 30 seconds
                    onBreak: (outcome, duration, context) =>
                    {
                        var logger = context.GetLogger();
                        logger?.LogError(
                            "QuickBooks circuit breaker OPENED for {Duration}s. Status: {StatusCode}, Reason: {Reason}",
                            duration.TotalSeconds,
                            outcome.Result?.StatusCode,
                            outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message);
                    },
                    onReset: context =>
                    {
                        var logger = context.GetLogger();
                        logger?.LogInformation("QuickBooks circuit breaker RESET");
                    },
                    onHalfOpen: () =>
                    {
                        Console.WriteLine("QuickBooks circuit breaker HALF-OPEN (testing recovery)");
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
