using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using System;
using System.Net;
using System.Net.Http;

namespace Rogue.API.Policies
{
    /// <summary>
    /// Centralized resilience policies for external API integrations (Bill.com, QuickBooks, SendGrid).
    /// Implements retry with exponential backoff, circuit breaker, timeout, and fallback patterns.
    /// </summary>
    public static class ResiliencePolicies
    {
        /// <summary>
        /// Retry policy: 3 retries with exponential backoff (2^n seconds) + jitter.
        /// Handles transient HTTP errors (408, 5xx) and network exceptions.
        /// </summary>
        /// <param name="logger">Logger for retry events</param>
        /// <param name="serviceName">Name of the external service (for logging)</param>
        public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger, string serviceName = "External API")
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError() // 408 (Request Timeout), 5xx (Server Errors)
                .Or<TaskCanceledException>() // Network timeout
                .Or<HttpRequestException>()  // Network connection failure
                .OrResult(response => response.StatusCode == HttpStatusCode.TooManyRequests) // 429 Rate Limit
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: (retryAttempt, outcome, context) =>
                    {
                        // Handle Retry-After header for 429 responses
                        if (outcome.Result?.StatusCode == HttpStatusCode.TooManyRequests)
                        {
                            var retryAfter = outcome.Result.Headers.RetryAfter;
                            if (retryAfter?.Delta.HasValue == true)
                            {
                                logger.LogWarning("{Service} - Rate limited. Retrying after {Delay}s (from Retry-After header)",
                                    serviceName, retryAfter.Delta.Value.TotalSeconds);
                                return retryAfter.Delta.Value;
                            }
                        }

                        // Exponential backoff: 2^1=2s, 2^2=4s, 2^3=8s
                        var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));

                        // Add jitter (0-1000ms) to prevent thundering herd
                        var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000));

                        var totalDelay = exponentialDelay + jitter;

                        logger.LogWarning("{Service} - Retry {RetryAttempt}/3 after {Delay}ms",
                            serviceName, retryAttempt, totalDelay.TotalMilliseconds);

                        return totalDelay;
                    },
                    onRetryAsync: (outcome, timespan, retryAttempt, context) =>
                    {
                        var statusCode = outcome.Result?.StatusCode.ToString() ?? "N/A";
                        var reasonPhrase = outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message ?? "Unknown";

                        logger.LogWarning("{Service} - Retry {RetryAttempt}/3 triggered. Status: {StatusCode}, Reason: {Reason}, Delay: {Delay}ms",
                            serviceName, retryAttempt, statusCode, reasonPhrase, timespan.TotalMilliseconds);

                        return Task.CompletedTask;
                    });
        }

        /// <summary>
        /// Circuit breaker policy: Opens after 5 consecutive failures, stays open for 60 seconds.
        /// Prevents cascading failures by failing fast when external service is down.
        /// </summary>
        /// <param name="logger">Logger for circuit breaker events</param>
        /// <param name="serviceName">Name of the external service (for logging)</param>
        public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ILogger logger, string serviceName = "External API")
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .Or<TaskCanceledException>()
                .Or<HttpRequestException>()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5, // Open after 5 consecutive failures
                    durationOfBreak: TimeSpan.FromSeconds(60), // Stay open for 60 seconds
                    onBreak: (outcome, duration, context) =>
                    {
                        var statusCode = outcome.Result?.StatusCode.ToString() ?? "N/A";
                        var reasonPhrase = outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message ?? "Unknown";

                        logger.LogError("{Service} - Circuit breaker OPENED for {Duration}s. Status: {StatusCode}, Reason: {Reason}",
                            serviceName, duration.TotalSeconds, statusCode, reasonPhrase);
                    },
                    onReset: context =>
                    {
                        logger.LogInformation("{Service} - Circuit breaker RESET (service recovered)",
                            serviceName);
                    },
                    onHalfOpen: () =>
                    {
                        logger.LogInformation("{Service} - Circuit breaker HALF-OPEN (testing if service recovered)",
                            serviceName);
                    });
        }

        /// <summary>
        /// Timeout policy: 30 seconds for API calls.
        /// Prevents hung requests from blocking threads indefinitely.
        /// </summary>
        /// <param name="logger">Logger for timeout events</param>
        /// <param name="serviceName">Name of the external service (for logging)</param>
        /// <param name="timeoutSeconds">Timeout duration in seconds (default: 30)</param>
        public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(ILogger logger, string serviceName = "External API", int timeoutSeconds = 30)
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
                timeout: TimeSpan.FromSeconds(timeoutSeconds),
                onTimeoutAsync: (context, timespan, task) =>
                {
                    logger.LogWarning("{Service} - Request TIMEOUT after {Timeout}s",
                        serviceName, timespan.TotalSeconds);

                    return Task.CompletedTask;
                });
        }

        /// <summary>
        /// Fallback policy: Returns cached data or error response when service is unavailable.
        /// Provides graceful degradation when all retries and circuit breaker fail.
        /// </summary>
        /// <param name="logger">Logger for fallback events</param>
        /// <param name="serviceName">Name of the external service (for logging)</param>
        public static IAsyncPolicy<HttpResponseMessage> GetFallbackPolicy(ILogger logger, string serviceName = "External API")
        {
            return Policy<HttpResponseMessage>
                .Handle<Exception>()
                .OrResult(response => !response.IsSuccessStatusCode)
                .FallbackAsync(
                    fallbackAction: (outcome, context, cancellationToken) =>
                    {
                        logger.LogWarning("{Service} - Fallback triggered. Returning default error response.",
                            serviceName);

                        // Return 503 Service Unavailable with error message
                        var fallbackResponse = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                        {
                            Content = new StringContent($"{serviceName} is temporarily unavailable. Please try again later."),
                            ReasonPhrase = "Service Temporarily Unavailable"
                        };

                        return Task.FromResult(fallbackResponse);
                    },
                    onFallbackAsync: (outcome, context) =>
                    {
                        var error = outcome.Exception?.Message ?? outcome.Result?.ReasonPhrase ?? "Unknown";
                        logger.LogWarning("{Service} - Fallback executed due to: {Error}",
                            serviceName, error);

                        return Task.CompletedTask;
                    });
        }

        /// <summary>
        /// Combined policy (PolicyWrap): Applies all resilience patterns in correct order.
        /// Order matters: Fallback → Circuit Breaker → Retry → Timeout
        /// </summary>
        /// <param name="logger">Logger for all policy events</param>
        /// <param name="serviceName">Name of the external service (for logging)</param>
        public static IAsyncPolicy<HttpResponseMessage> GetCombinedPolicy(ILogger logger, string serviceName = "External API")
        {
            return Policy.WrapAsync(
                GetFallbackPolicy(logger, serviceName),      // Outermost: Graceful degradation
                GetCircuitBreakerPolicy(logger, serviceName), // Circuit breaker: Fail fast when service is down
                GetRetryPolicy(logger, serviceName),         // Retry: Exponential backoff for transient errors
                GetTimeoutPolicy(logger, serviceName)        // Innermost: Timeout per attempt
            );
        }

        /// <summary>
        /// Helper method to identify transient errors that should be retried.
        /// </summary>
        public static bool IsTransientError(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.RequestTimeout ||          // 408
                   statusCode == HttpStatusCode.TooManyRequests ||         // 429
                   statusCode == HttpStatusCode.InternalServerError ||     // 500
                   statusCode == HttpStatusCode.BadGateway ||              // 502
                   statusCode == HttpStatusCode.ServiceUnavailable ||      // 503
                   statusCode == HttpStatusCode.GatewayTimeout;            // 504
        }

        /// <summary>
        /// Helper method to determine if an error is permanent (should NOT be retried).
        /// </summary>
        public static bool IsPermanentError(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.BadRequest ||          // 400
                   statusCode == HttpStatusCode.Unauthorized ||        // 401
                   statusCode == HttpStatusCode.Forbidden ||           // 403
                   statusCode == HttpStatusCode.NotFound ||            // 404
                   statusCode == HttpStatusCode.Conflict ||            // 409
                   statusCode == HttpStatusCode.UnprocessableEntity;   // 422
        }
    }
}
