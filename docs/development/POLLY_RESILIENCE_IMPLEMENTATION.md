# Polly Resilience Implementation for External API Integrations

**Date:** 2025-11-17
**Phase:** 1.2 - Hangfire Re-enablement
**Author:** Claude (API Resilience Specialist)

---

## Overview

This document describes the implementation of Polly resilience policies for external API integrations (Bill.com, QuickBooks, SendGrid) in the SoloManager application.

### What is Polly?

Polly is a .NET resilience and transient-fault-handling library that allows developers to express policies such as Retry, Circuit Breaker, Timeout, Bulkhead Isolation, and Fallback in a fluent and thread-safe manner.

### Why Implement Resilience Policies?

External API integrations are inherently unreliable:
- **Network failures**: Intermittent connectivity issues
- **Rate limiting**: APIs throttle requests when limits are exceeded (429 Too Many Requests)
- **Service outages**: External services experience downtime
- **Timeouts**: Slow API responses can hang threads indefinitely
- **Cascading failures**: One failed service can bring down the entire application

Resilience policies prevent these transient failures from causing complete integration failure.

---

## Architecture

### Resilience Patterns Implemented

1. **Retry with Exponential Backoff**
   - **Purpose**: Automatically retry failed requests for transient errors
   - **Configuration**: 3 retries with exponential backoff (2^n seconds) + jitter
   - **Handles**: 408 (Timeout), 429 (Rate Limit), 5xx (Server Errors), network exceptions
   - **Jitter**: Adds 0-1000ms randomness to prevent thundering herd problem

2. **Circuit Breaker**
   - **Purpose**: Fail fast when external service is down (prevent wasting resources)
   - **Configuration**: Opens after 5 consecutive failures, stays open for 60 seconds
   - **States**:
     - **Closed**: Requests flow normally
     - **Open**: Requests blocked immediately (service is down)
     - **Half-Open**: Testing if service recovered (allows 1 test request)

3. **Timeout**
   - **Purpose**: Prevent hung requests from blocking threads indefinitely
   - **Configuration**: 30 seconds for Bill.com/QuickBooks, 10 seconds for SendGrid
   - **Behavior**: Cancels requests that exceed timeout threshold

4. **Fallback**
   - **Purpose**: Graceful degradation when all else fails
   - **Configuration**: Returns 503 Service Unavailable with error message
   - **Behavior**: Can be extended to return cached data or alternative responses

### Policy Execution Order

Policies are applied in a **PolicyWrap** with specific order (outermost to innermost):

```
Fallback → Circuit Breaker → Retry → Timeout
```

**Why this order?**
- **Fallback**: Outermost - catches all failures and provides graceful degradation
- **Circuit Breaker**: Second - prevents retries when service is known to be down
- **Retry**: Third - attempts exponential backoff retries for transient errors
- **Timeout**: Innermost - applied per individual attempt (not per request)

---

## Implementation Details

### 1. Resilience Policies (Centralized Configuration)

**File:** `Rogue.API/Policies/ResiliencePolicies.cs`

```csharp
public static class ResiliencePolicies
{
    // Retry: 3 attempts with exponential backoff (2^n seconds) + jitter
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger, string serviceName);

    // Circuit Breaker: Open after 5 failures, reset after 60 seconds
    public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ILogger logger, string serviceName);

    // Timeout: 30 seconds (configurable)
    public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(ILogger logger, string serviceName, int timeoutSeconds = 30);

    // Fallback: Return 503 Service Unavailable
    public static IAsyncPolicy<HttpResponseMessage> GetFallbackPolicy(ILogger logger, string serviceName);

    // Combined: All policies wrapped together
    public static IAsyncPolicy<HttpResponseMessage> GetCombinedPolicy(ILogger logger, string serviceName);
}
```

### 2. Typed HttpClients (Service-Specific Clients)

**Files:**
- `Rogue.API/Services/IBillDotComHttpClient.cs` / `BillDotComHttpClient.cs`
- `Rogue.API/Services/IQuickBooksHttpClient.cs` / `QuickBooksHttpClient.cs`
- `Rogue.API/Services/ISendGridHttpClient.cs` / `SendGridHttpClient.cs`

**Benefits of Typed HttpClients:**
- Automatic policy application via HttpClientFactory
- Prevents socket exhaustion (SetHandlerLifetime)
- Centralized logging and configuration
- Dependency injection friendly

### 3. HttpClientFactory Registration (Program.cs)

```csharp
// Bill.com API Client with resilience
builder.Services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>(client =>
{
    client.BaseAddress = new Uri("https://api.bill.com/api/v2/");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler((services, request) =>
{
    var logger = services.GetRequiredService<ILogger<BillDotComHttpClient>>();
    return ResiliencePolicies.GetCombinedPolicy(logger, "Bill.com");
})
.SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Prevent socket exhaustion
```

**Key Configuration:**
- `AddHttpClient<TInterface, TImplementation>`: Registers typed client with DI
- `AddPolicyHandler`: Applies Polly policies to all requests
- `SetHandlerLifetime`: Prevents socket exhaustion by rotating handlers every 5 minutes

---

## Service-Specific Configurations

### Bill.com API

**Configuration:**
- **Base URL**: `https://api.bill.com/api/v2/`
- **Timeout**: 30 seconds
- **Retry Policy**: 3 retries with exponential backoff
- **Rate Limiting**: Respects `Retry-After` header for 429 responses
- **Circuit Breaker**: Opens after 5 consecutive failures

**Critical Operations:**
- Submit purchase orders (POST /purchaseorder)
- Upload vendor invoices (POST /invoice/upload)
- Sync payments (POST /payment)
- Query status (GET /purchaseorder/{id})

**Known Issues:**
- Bill.com has strict rate limits (100 requests/minute)
- File uploads can timeout on slow connections (consider longer timeout)
- Three-way match validation can fail transiently

### QuickBooks API

**Configuration:**
- **Base URL**: `https://quickbooks.api.intuit.com/v3/`
- **Timeout**: 30 seconds
- **Retry Policy**: 3 retries with exponential backoff
- **Authentication**: OAuth 2.0 (token expires every 1 hour, refresh token every 100 days)
- **Rate Limiting**: 500 requests/minute per company

**Critical Operations:**
- Sync invoices to QuickBooks (POST /invoice)
- Sync payments (POST /payment)
- Sync customers (POST /customer)
- Query transactions (GET /query?query=...)

**Known Issues:**
- OAuth token refresh on 401 (authentication expired)
- Rate limiting errors (429) require Retry-After header handling
- Idempotency keys required for safe retries on POST operations

### SendGrid Email

**Configuration:**
- **Base URL**: `https://api.sendgrid.com/v3/`
- **Timeout**: 10 seconds (shorter for email)
- **Retry Policy**: 3 retries with exponential backoff
- **Circuit Breaker**: Opens after 10 failures (more lenient for email)

**Critical Operations:**
- Send transactional email (POST /mail/send)
- Query delivery status (GET /messages/{id})

**Known Issues:**
- SendGrid does not support idempotency (use client-side tracking)
- Consider fallback to alternative email provider if available

---

## Error Handling

### Transient Errors (RETRY)

The following HTTP status codes are considered transient and will be retried:

| Status Code | Description | Retry Strategy |
|-------------|-------------|----------------|
| **408** | Request Timeout | Retry with exponential backoff |
| **429** | Too Many Requests | Retry after delay (Retry-After header) |
| **500** | Internal Server Error | Retry with exponential backoff |
| **502** | Bad Gateway | Retry with exponential backoff |
| **503** | Service Unavailable | Retry with exponential backoff |
| **504** | Gateway Timeout | Retry with exponential backoff |

### Permanent Errors (DO NOT RETRY)

The following HTTP status codes are permanent and will NOT be retried:

| Status Code | Description | Action |
|-------------|-------------|--------|
| **400** | Bad Request | Log error, return to caller |
| **401** | Unauthorized | Refresh token, retry once |
| **403** | Forbidden | Log error, return to caller |
| **404** | Not Found | Log error, return to caller |
| **409** | Conflict | Log error, return to caller |
| **422** | Unprocessable Entity | Log error, return to caller |

### Network Exceptions (RETRY)

- `HttpRequestException`: Network connection failure → Retry
- `TaskCanceledException`: Request timeout → Retry
- `TimeoutRejectedException`: Polly timeout → Fail (already retried)

---

## Monitoring & Observability

### Logging

All resilience events are logged with structured logging:

```csharp
// Retry event
logger.LogWarning("Bill.com - Retry {RetryAttempt}/3 after {Delay}ms. Status: {StatusCode}, Reason: {Reason}");

// Circuit breaker opened
logger.LogError("Bill.com - Circuit breaker OPENED for {Duration}s. Status: {StatusCode}, Reason: {Reason}");

// Circuit breaker reset
logger.LogInformation("Bill.com - Circuit breaker RESET (service recovered)");

// Timeout event
logger.LogWarning("Bill.com - Request TIMEOUT after {Timeout}s");

// Fallback event
logger.LogWarning("Bill.com - Fallback triggered. Returning default error response.");
```

### Metrics to Monitor

1. **Success Rate**: Percentage of requests that succeed (target: >99%)
2. **Retry Success Rate**: Percentage of retried requests that eventually succeed (target: >80%)
3. **Circuit Breaker State**: Open/Closed/Half-Open (target: Closed 99%+ of time)
4. **Average Latency**: Time to complete requests (target: <3 seconds for 95th percentile)
5. **Timeout Rate**: Percentage of requests that timeout (target: <1%)

### Recommended Dashboards

1. **Integration Health Dashboard**:
   - Circuit breaker states for all services
   - Success rate by service (last 24 hours)
   - Retry attempts by service
   - Timeout rate by service

2. **Alerting**:
   - Circuit breaker opened → Page on-call engineer
   - Success rate <95% for 5 minutes → Warn team
   - Timeout rate >5% for 5 minutes → Investigate

---

## Testing

### Unit Tests

**File:** `Rogue.API/Tests/ResiliencePolicyTests.cs`

Tests verify:
- ✅ Transient error identification (408, 429, 5xx)
- ✅ Permanent error identification (400, 401, 403, 404, 409, 422)
- ✅ Retry policy retries on transient errors
- ✅ Fallback policy returns error response on failure
- ✅ All policy factory methods return valid policies

### Integration Tests (Manual)

**Test 1: Verify Retry on 503 Error**

```bash
# Simulate 503 Service Unavailable
# Expected: 3 retries with exponential backoff (2s, 4s, 8s)
# Check logs for: "Retry 1/3 after 2000ms", "Retry 2/3 after 4000ms", "Retry 3/3 after 8000ms"
```

**Test 2: Verify Circuit Breaker Opens After 5 Failures**

```bash
# Simulate 5 consecutive failures
# Expected: Circuit breaker opens, subsequent requests fail immediately
# Check logs for: "Circuit breaker OPENED for 60s"
```

**Test 3: Verify Timeout After 30 Seconds**

```bash
# Simulate slow API response (>30 seconds)
# Expected: Request timeout after 30 seconds
# Check logs for: "Request TIMEOUT after 30s"
```

**Test 4: Verify Retry-After Header Handling (429 Rate Limit)**

```bash
# Simulate 429 Too Many Requests with Retry-After: 60
# Expected: Retry after 60 seconds (not exponential backoff)
# Check logs for: "Rate limited. Retrying after 60s (from Retry-After header)"
```

---

## Migration from Legacy HttpClient

### Before (Legacy Pattern - Socket Exhaustion Risk)

```csharp
// PROBLEM: Creates new HttpClient on every request → socket exhaustion
using (HttpClient client = new HttpClient())
{
    var response = await client.GetAsync("https://api.bill.com/api/v2/purchaseorder");
    // No retry, no circuit breaker, no timeout handling
}
```

### After (Resilient Pattern)

```csharp
// SOLUTION: Inject typed HttpClient with automatic resilience policies
public class BillDotComRepository : IBillDotComRepository
{
    private readonly IBillDotComHttpClient _httpClient;

    public BillDotComRepository(IBillDotComHttpClient httpClient)
    {
        _httpClient = httpClient; // Automatically has retry, circuit breaker, timeout, fallback
    }

    public async Task<PurchaseOrder> GetPurchaseOrderAsync(int id)
    {
        var response = await _httpClient.GetAsync($"purchaseorder/{id}");
        // Polly automatically handles retries, circuit breaker, timeout
        return await response.Content.ReadAsAsync<PurchaseOrder>();
    }
}
```

### Migration Steps (For Existing Code)

1. **Identify all `new HttpClient()` usages**:
   ```bash
   grep -r "new HttpClient()" --include="*.cs"
   ```

2. **Replace with typed HttpClient**:
   - Inject `IBillDotComHttpClient`, `IQuickBooksHttpClient`, or `ISendGridHttpClient`
   - Replace `new HttpClient()` with injected client
   - Remove manual error handling (Polly handles it)

3. **Add idempotency keys for POST/PUT requests**:
   ```csharp
   request.Headers.Add("Idempotency-Key", $"invoice-{invoiceId}-{DateTime.UtcNow:yyyyMMdd}");
   ```

4. **Test resilience**:
   - Simulate failures (network errors, 503 errors)
   - Verify retry attempts in logs
   - Verify circuit breaker opens after 5 failures

---

## Best Practices

### 1. Idempotency for Safe Retries

**ALWAYS** use idempotency keys for POST/PUT requests to prevent duplicate records:

```csharp
var idempotencyKey = $"invoice-create-{invoice.InvoiceId}-{DateTime.UtcNow:yyyyMMdd}";
request.Headers.Add("Idempotency-Key", idempotencyKey);
```

**Why?** If a request times out, Polly will retry. Without idempotency, you risk creating duplicate invoices.

### 2. Exponential Backoff with Jitter

**ALWAYS** add jitter (randomness) to prevent thundering herd:

```csharp
var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)); // 2s, 4s, 8s
var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000));     // +0-1000ms
var totalDelay = exponentialDelay + jitter;
```

**Why?** Many clients retrying simultaneously can overwhelm the service. Jitter spreads out retries.

### 3. Respect Retry-After Header

**ALWAYS** check for `Retry-After` header in 429 responses:

```csharp
if (response.StatusCode == HttpStatusCode.TooManyRequests)
{
    var retryAfter = response.Headers.RetryAfter?.Delta;
    if (retryAfter.HasValue)
    {
        return retryAfter.Value; // Use API's suggested delay
    }
}
```

**Why?** APIs know their rate limits better than you do. Respect their guidance.

### 4. Use Different Timeouts for Different Operations

```csharp
// Lightweight GET requests: 10 seconds
if (request.Method == HttpMethod.Get)
    return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(10));

// POST/PUT requests (data processing): 30 seconds
return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(30));
```

### 5. Monitor Circuit Breaker State

**ALWAYS** alert when circuit breaker opens:

```csharp
onBreak: (outcome, duration, context) =>
{
    logger.LogError("Circuit breaker OPENED for {Duration}s", duration.TotalSeconds);
    // Send alert (email, Slack, PagerDuty)
    SendAlert($"Bill.com integration is DOWN. Circuit breaker opened.");
}
```

---

## Troubleshooting

### Issue: Circuit Breaker Opens Too Frequently

**Symptoms**: Circuit breaker opens every few minutes, blocking all requests.

**Root Cause**: External service is genuinely down, or threshold is too low.

**Solutions**:
1. Increase `handledEventsAllowedBeforeBreaking` from 5 to 10
2. Increase `durationOfBreak` from 60 seconds to 5 minutes
3. Investigate external service status (contact vendor support)

### Issue: Requests Still Timing Out After Retry

**Symptoms**: All 3 retries timeout, request fails after 90+ seconds.

**Root Cause**: Timeout is applied per attempt (3 attempts × 30s = 90s total).

**Solutions**:
1. Reduce timeout from 30s to 10s (3 attempts × 10s = 30s total)
2. Reduce retry count from 3 to 2 (2 attempts × 30s = 60s total)
3. Investigate slow API endpoint (contact vendor support)

### Issue: Duplicate Records Created

**Symptoms**: Invoice created twice after timeout + retry.

**Root Cause**: Missing idempotency keys.

**Solutions**:
1. Add idempotency key to all POST/PUT requests
2. Verify API supports idempotency (check API documentation)
3. Implement client-side duplicate detection (track request IDs)

### Issue: Rate Limiting Not Respected

**Symptoms**: Still getting 429 errors despite retry delays.

**Root Cause**: Not honoring Retry-After header.

**Solutions**:
1. Verify retry policy checks `response.Headers.RetryAfter`
2. Increase initial retry delay
3. Implement request throttling (limit requests per minute)

---

## Future Enhancements

### 1. Bulkhead Isolation

**Purpose**: Limit concurrent requests to prevent resource exhaustion.

**Implementation**:
```csharp
var bulkheadPolicy = Policy.BulkheadAsync<HttpResponseMessage>(
    maxParallelization: 10,  // Max 10 concurrent requests
    maxQueuingActions: 20,   // Queue up to 20 requests
    onBulkheadRejectedAsync: context =>
    {
        logger.LogWarning("Bulkhead rejected request (queue full)");
        return Task.CompletedTask;
    });
```

### 2. Response Caching

**Purpose**: Cache successful responses to reduce API calls.

**Implementation**:
```csharp
services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>()
    .AddPolicyHandler(cachingPolicy) // Cache GET responses for 5 minutes
    .AddPolicyHandler(retryPolicy);
```

### 3. Alternative Email Provider Fallback

**Purpose**: Fallback to alternative email provider (e.g., AWS SES) if SendGrid fails.

**Implementation**:
```csharp
var fallbackPolicy = Policy<HttpResponseMessage>
    .Handle<Exception>()
    .FallbackAsync(async (context, cancellationToken) =>
    {
        // Send via AWS SES instead
        return await _awsSesClient.SendAsync(message);
    });
```

### 4. Health Check Endpoints

**Purpose**: Expose circuit breaker state via health check endpoint.

**Implementation**:
```csharp
services.AddHealthChecks()
    .AddCheck<BillDotComHealthCheck>("billcom", tags: new[] { "integration" });

// GET /health → Returns circuit breaker state
```

---

## References

- [Polly Documentation](https://github.com/App-vNext/Polly)
- [HttpClientFactory Best Practices](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests)
- [Polly + HttpClientFactory Integration](https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/implement-http-call-retries-exponential-backoff-polly)

---

**Document Status**: ✅ Complete
**Last Updated**: 2025-11-17
**Next Review**: After Phase 1.2 completion
