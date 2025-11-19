---
name: api-integration-resilience
version: 1.0.0
category: integration/resilience
tags: [polly, retry-logic, circuit-breaker, resilience, api-integration]
description: Resilience patterns using Polly for external API integrations (QuickBooks, Bill.com). Use when implementing retry logic for external APIs, adding circuit breakers, handling transient failures, or designing timeout/fallback strategies.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager External Integrations
related_agents: [api-resilience-specialist]
related_skills: [dotnet-performance-patterns]
---
# API Integration Resilience Patterns for SoloManager

## Overview
Comprehensive resilience patterns using Polly for external API integrations in SoloManager, including retry logic, circuit breakers, timeout policies, and fallback strategies for QuickBooks, Bill.com, and Azure Email Service.

## When to Use This Skill
- Implementing retry logic for external API calls
- Adding circuit breaker patterns to prevent cascading failures
- Handling transient failures in QuickBooks/Bill.com integrations
- Designing timeout and fallback strategies
- Improving integration reliability from 95% to 99.9%

## SoloManager Current State

**Integrations:**
- QuickBooks: 661 KB repository, OAuth2, item/vendor sync
- Bill.com: 498 KB repository, bill processing via email OCR
- Azure Email Service: 43 KB repository, mailbox monitoring

**Current Issues:**
- **Zero retry logic** - Single failure = complete failure
- **No circuit breakers** - Cascading failures during outages
- **No timeout policies** - Hangs indefinitely on slow responses
- **No fallback strategies** - User-facing errors on integration failures

**Impact:**
- Integration success rate: ~95%
- Cascading failures: Yes (QB down â†’ invoice processing stops)
- User experience: Poor (errors exposed directly)

## Polly Resilience Library

### Installation
```bash
dotnet add package Polly
dotnet add package Polly.Extensions.Http
```

### Core Concepts

**1. Retry Policy** - Automatically retry failed operations
**2. Circuit Breaker** - Stop calling failing service temporarily
**3. Timeout Policy** - Limit how long operations can take
**4. Fallback Policy** - Provide alternative when operation fails
**5. Bulkhead Isolation** - Limit concurrent operations

## Pattern 1: Retry with Exponential Backoff

**Use Case:** Transient network failures, rate limiting

**QuickBooks Example:**
```csharp
using Polly;
using Polly.Retry;

// Define retry policy
private static readonly AsyncRetryPolicy<HttpResponseMessage> RetryPolicy =
    Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .Or<TaskCanceledException>()
        .OrResult(r => (int)r.StatusCode >= 500) // Retry on 5xx errors
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), // 2s, 4s, 8s
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                _logger.LogWarning(
                    "QuickBooks API call failed. Retry {RetryCount} after {Delay}s",
                    retryCount, timespan.TotalSeconds);
            });

// Use retry policy
public async Task<QBItem> GetItemAsync(string itemId)
{
    return await RetryPolicy.ExecuteAsync(async () =>
    {
        var response = await _httpClient.GetAsync($"/v3/item/{itemId}");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<QBItem>(content);
    });
}
```

**Benefits:**
- Handles transient failures automatically
- Exponential backoff prevents overwhelming the service
- Logs retries for monitoring

## Pattern 2: Circuit Breaker

**Use Case:** Prevent cascading failures when service is down

**Bill.com Example:**
```csharp
using Polly.CircuitBreaker;

// Define circuit breaker policy
private static readonly AsyncCircuitBreakerPolicy<HttpResponseMessage> CircuitBreakerPolicy =
    Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .OrResult(r => (int)r.StatusCode >= 500)
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5, // Open after 5 failures
            durationOfBreak: TimeSpan.FromMinutes(1), // Stay open for 1 minute
            onBreak: (outcome, duration) =>
            {
                _logger.LogError(
                    "Circuit breaker opened for Bill.com API. Duration: {Duration}s",
                    duration.TotalSeconds);
            },
            onReset: () =>
            {
                _logger.LogInformation("Circuit breaker reset for Bill.com API");
            },
            onHalfOpen: () =>
            {
                _logger.LogInformation("Circuit breaker half-open, testing Bill.com API");
            });

// Use circuit breaker
public async Task<BillComBill> ProcessBillAsync(string billId)
{
    try
    {
        return await CircuitBreakerPolicy.ExecuteAsync(async () =>
        {
            var response = await _httpClient.PostAsync($"/api/bills/{billId}/process", null);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<BillComBill>(content);
        });
    }
    catch (BrokenCircuitException ex)
    {
        _logger.LogWarning("Circuit breaker is open. Bill processing skipped.");
        // Return cached data or queue for later
        return await GetCachedBillAsync(billId);
    }
}
```

**Circuit States:**
1. **Closed** (Normal): Requests pass through
2. **Open** (Failure): All requests fail immediately (no calls to service)
3. **Half-Open** (Testing): One request allowed to test if service recovered

**Benefits:**
- Prevents overwhelming failing service
- Fails fast instead of waiting for timeouts
- Allows service time to recover

## Pattern 3: Timeout Policy

**Use Case:** Prevent indefinite hangs on slow responses

**Azure Email Service Example:**
```csharp
using Polly.Timeout;

// Define timeout policy
private static readonly AsyncTimeoutPolicy TimeoutPolicy =
    Policy.TimeoutAsync(
        timeout: TimeSpan.FromSeconds(30),
        timeoutStrategy: TimeoutStrategy.Pessimistic,
        onTimeoutAsync: (context, timespan, task) =>
        {
            _logger.LogWarning("Azure Email API timeout after {Timeout}s", timespan.TotalSeconds);
            return Task.CompletedTask;
        });

// Use timeout policy
public async Task<List<EmailMessage>> GetInboxMessagesAsync()
{
    return await TimeoutPolicy.ExecuteAsync(async () =>
    {
        var response = await _httpClient.GetAsync("/api/mail/inbox");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<EmailMessage>>(content);
    });
}
```

**Timeout Strategies:**
- **Optimistic**: Relies on CancellationToken
- **Pessimistic**: Uses Task.Wait with timeout (safer)

## Pattern 4: Fallback Policy

**Use Case:** Provide alternative when operation fails

**QuickBooks Fallback Example:**
```csharp
using Polly.Fallback;

// Define fallback policy
private static readonly AsyncFallbackPolicy<List<QBItem>> FallbackPolicy =
    Policy<List<QBItem>>
        .Handle<Exception>()
        .FallbackAsync(
            fallbackValue: new List<QBItem>(), // Empty list
            onFallbackAsync: async (outcome, context) =>
            {
                _logger.LogWarning("QuickBooks API failed. Using cached data.");
                // Could also queue sync for later
                await QueueItemSyncForLaterAsync();
            });

// Use fallback policy
public async Task<List<QBItem>> GetItemsAsync()
{
    return await FallbackPolicy.ExecuteAsync(async () =>
    {
        // Try to get from QuickBooks
        var response = await _httpClient.GetAsync("/v3/items");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<QBItem>>(content);
    });
}
```

## Pattern 5: Policy Wrap (Combining Policies)

**Best Practice:** Combine multiple policies for comprehensive resilience

**SoloManager Recommended Pattern:**
```csharp
// Combine retry, circuit breaker, and timeout
private static readonly IAsyncPolicy<HttpResponseMessage> ResiliencePolicy =
    Policy.WrapAsync(
        // Outermost: Fallback (catches all failures)
        Policy<HttpResponseMessage>
            .Handle<Exception>()
            .FallbackAsync(
                fallbackAction: async (ct) => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
                onFallbackAsync: async (outcome, context) =>
                {
                    _logger.LogError("All resilience policies exhausted. Using fallback.");
                }),

        // Middle: Circuit breaker (prevents repeated failures)
        Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .CircuitBreakerAsync(5, TimeSpan.FromMinutes(1)),

        // Middle: Timeout (prevents hangs)
        Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(30)),

        // Innermost: Retry (handles transient failures)
        Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
    );
```

**Execution Order:**
1. Retry (innermost - tries 3 times)
2. Timeout (30s limit)
3. Circuit Breaker (opens after 5 failures)
4. Fallback (outermost - catches everything)

## SoloManager Integration Implementations

### QuickBooks Resilience Strategy

**Current Issues:**
- 661 KB repository with no error handling
- Token refresh failures break sync
- Rate limiting (100 requests/minute) not handled

**Resilient Implementation:**
```csharp
public class QuickBooksService : IQuickBooksService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<QuickBooksService> _logger;

    // Combined resilience policy
    private readonly IAsyncPolicy<HttpResponseMessage> _resiliencePolicy;

    public QuickBooksService(HttpClient httpClient, ILogger<QuickBooksService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        // Build resilience policy
        var retry = Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests) // Rate limit
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning(
                        "QB API retry {RetryCount} after {Delay}s. Reason: {Reason}",
                        retryCount, timespan.TotalSeconds, outcome.Result?.StatusCode);
                });

        var circuitBreaker = Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromMinutes(2));

        var timeout = Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(45));

        _resiliencePolicy = Policy.WrapAsync(circuitBreaker, timeout, retry);
    }

    public async Task<QBItem> SyncItemAsync(Item item)
    {
        return await _resiliencePolicy.ExecuteAsync(async () =>
        {
            var qbItem = MapToQBItem(item);
            var json = JsonSerializer.Serialize(qbItem);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/v3/item", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<QBItem>(responseContent);
        });
    }
}
```

### Bill.com Resilience Strategy

**Current Issues:**
- OCR failures not retried
- Vendor matching failures crash process
- No fallback for partial data

**Resilient Implementation:**
```csharp
public class BillComService : IBillComService
{
    // Retry with jitter for OCR processing
    private readonly IAsyncPolicy _ocrRetryPolicy = Policy
        .Handle<OcrProcessingException>()
        .WaitAndRetryAsync(
            retryCount: 5,
            sleepDurationProvider: (retryAttempt, context) =>
            {
                var baseDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));
                var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(0, 1000));
                return baseDelay + jitter; // Prevent thundering herd
            },
            onRetry: (exception, timespan, retryCount, context) =>
            {
                _logger.LogWarning(
                    "OCR processing retry {RetryCount} after {Delay}s",
                    retryCount, timespan.TotalSeconds);
            });

    public async Task<ProcessedBill> ProcessBillFromEmailAsync(EmailAttachment attachment)
    {
        // Retry OCR extraction
        var extractedData = await _ocrRetryPolicy.ExecuteAsync(async () =>
            await ExtractBillDataFromPdfAsync(attachment));

        // Fallback for vendor matching
        var vendor = await Policy<Vendor>
            .Handle<VendorNotFoundException>()
            .FallbackAsync(
                fallbackValue: await CreateUnknownVendorAsync(extractedData.VendorName),
                onFallbackAsync: async (outcome, context) =>
                {
                    _logger.LogWarning(
                        "Vendor {VendorName} not found. Creating placeholder.",
                        extractedData.VendorName);
                    await NotifyAccountingOfNewVendorAsync(extractedData.VendorName);
                })
            .ExecuteAsync(async () => await FindVendorByNameAsync(extractedData.VendorName));

        return new ProcessedBill
        {
            Vendor = vendor,
            InvoiceNumber = extractedData.InvoiceNumber,
            Amount = extractedData.Amount,
            Status = "Pending Review"
        };
    }
}
```

## HttpClient Configuration

**Singleton HttpClient with Polly:**
```csharp
// Startup.cs or Program.cs
services.AddHttpClient<IQuickBooksService, QuickBooksService>(client =>
{
    client.BaseAddress = new Uri("https://sandbox-quickbooks.api.intuit.com");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy())
.SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Avoid DNS issues

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(r => r.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(5, TimeSpan.FromMinutes(1));
}
```

## Monitoring and Observability

### Log Resilience Events
```csharp
// Add structured logging
_logger.LogInformation(
    "QB API call succeeded after {Attempts} attempts. Duration: {Duration}ms",
    context.GetRetryCount() + 1,
    stopwatch.ElapsedMilliseconds);

_logger.LogWarning(
    "Circuit breaker opened for {Service}. Failures: {FailureCount}",
    "QuickBooks",
    context.GetFailureCount());
```

### Metrics to Track
- Retry attempts (by service, endpoint)
- Circuit breaker state changes
- Timeout occurrences
- Fallback activations
- Integration success rate (target: 99.9%)

## Expected Improvements

| Metric | Before | After | Improvement |
|--------|--------|-------|-------------|
| QB Success Rate | 95% | 99.9% | **+4.9%** |
| Bill.com Failures | 5% | <0.1% | **50x better** |
| Cascading Failures | Frequent | Prevented | **100% reduction** |
| User-Facing Errors | Many | Rare | **90% reduction** |
| Mean Time to Recovery | Hours | Minutes | **10-60x faster** |

## Implementation Checklist

### Week 1: Foundation
- [ ] Install Polly NuGet packages
- [ ] Configure HttpClient with base policies
- [ ] Implement retry for QuickBooks
- [ ] Add structured logging

### Week 2: Circuit Breakers
- [ ] Implement circuit breaker for Bill.com
- [ ] Add circuit breaker for Azure Email
- [ ] Configure timeout policies
- [ ] Test failure scenarios

### Week 3: Advanced Patterns
- [ ] Implement fallback strategies
- [ ] Add bulkhead isolation
- [ ] Create policy wraps
- [ ] Setup monitoring dashboards

### Week 4: Testing & Tuning
- [ ] Load test with failures
- [ ] Tune retry counts and delays
- [ ] Validate circuit breaker thresholds
- [ ] Document runbooks for incidents

---

**Version:** 1.0
**Last Updated:** 2025-11-13
**Applies To:** SoloManager External Integrations
**Related Agents:** api-resilience-specialist

