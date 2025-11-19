# Polly Resilience Policy Selector

**Last Updated:** 2025-11-18  
**Audience:** SoloManager developers implementing resilient external API calls  
**Purpose:** Decision framework for choosing Polly policies  
**Location:** `.claude/skills/quick-reference/polly-policy-selector.md`

---

## Table of Contents

1. [Policy Decision Tree](#policy-decision-tree)
2. [Timeout Policy](#timeout-policy)
3. [Retry Policy](#retry-policy)
4. [Circuit Breaker Policy](#circuit-breaker-policy)
5. [Fallback Policy](#fallback-policy)
6. [Bulkhead Policy](#bulkhead-policy)
7. [Policy Combinations](#policy-combinations)
8. [SoloManager Integration Examples](#solomanager-integration-examples)
9. [Testing Resilience](#testing-resilience)
10. [Monitoring & Observability](#monitoring--observability)

---

## Policy Decision Tree

### START: External API Integration

```
Adding resilience to external API call
  │
  ├─ Is this a critical path?
  │  ├─ YES: Purchase orders, invoices, payments
  │  │  └─ Go to "Critical Service" strategy
  │  │
  │  └─ NO: Non-critical integration
  │     └─ Go to "Optional Service" strategy
  │
  ├─ Can the service fail temporarily?
  │  ├─ YES: Network timeout, 503 unavailable
  │  │  └─ Use RETRY + TIMEOUT
  │  │
  │  └─ NO: Permanent error (404, 401)
  │     └─ Use NO RETRY + TIMEOUT
  │
  └─ Is the service called frequently?
     ├─ YES (>100x/hour): Use CIRCUIT BREAKER
     │
     └─ NO (<100x/hour): RETRY alone is OK
```

### Critical Service Strategy

```
Critical path (revenue impact if fails)
  │
  ├─ POLICY 1: Timeout Policy (Fail Fast)
  │  └─ Timeout: 10 seconds
  │     Reason: Prevent hanging indefinitely
  │
  ├─ POLICY 2: Retry Policy (Transient Recovery)
  │  └─ Retries: 3
  │     Backoff: Exponential (2s, 4s, 8s)
  │     Reason: Recover from temporary failures
  │
  ├─ POLICY 3: Circuit Breaker (Cascade Prevention)
  │  └─ Failures: 5 failures → Open
  │     Duration: 30 seconds
  │     Reason: Don't hammer failing service
  │
  ├─ POLICY 4: Fallback (Graceful Degradation)
  │  └─ Action: Queue for retry via Hangfire
  │     Reason: Don't lose transaction
  │
  └─ POLICY 5: Bulkhead (Resource Protection)
     └─ Parallel: 50 requests max
        Reason: Don't exhaust connection pool
```

### Optional Service Strategy

```
Optional integration (nice-to-have, not critical)
  │
  ├─ POLICY 1: Timeout Policy
  │  └─ Timeout: 30 seconds
  │
  ├─ POLICY 2: Retry Policy
  │  └─ Retries: 1-2 only
  │
  └─ Skip: Circuit Breaker, Bulkhead
     Reason: Not critical, simple retry sufficient
```

---

## Timeout Policy

### Rule: Always Set Timeout

**Why:** Prevent requests hanging indefinitely

**Timeout Values by Service Type:**

| Service | Timeout | Example |
|---------|---------|---------|
| **Critical synchronous** | 5-10s | API endpoint |
| **Background job** | 30-60s | Hangfire job |
| **Bulk operation** | 5 minutes | Report generation |
| **File download** | 2-5 minutes | Document fetch |

### Timeout Implementation

**✅ CORRECT - Explicit timeout:**
```csharp
public class QuickBooksService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _timeoutPolicy;
    
    public QuickBooksService()
    {
        // Timeout policy: 10 second limit
        _timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(10),
            TimeoutStrategy.Optimistic); // Use optimistic timeout
    }
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            var response = await _timeoutPolicy.ExecuteAsync(async () =>
            {
                return await _httpClient.PostAsJsonAsync(
                    "https://api.quickbooks.com/v2/invoices",
                    invoice);
            });
            
            return response.IsSuccessStatusCode;
        }
        catch (OperationCanceledException)
        {
            _logger.LogError("QuickBooks API timeout");
            throw;
        }
    }
}
```

**❌ WRONG - No timeout:**
```csharp
public async Task<bool> SyncInvoiceAsync(Invoice invoice)
{
    // ❌ WRONG - No timeout, could hang forever
    var response = await _httpClient.PostAsJsonAsync(
        "https://api.quickbooks.com/v2/invoices",
        invoice);
    
    return response.IsSuccessStatusCode;
}
```

### Timeout Strategies

**Optimistic vs Pessimistic:**

```csharp
// Optimistic Timeout (Recommended for I/O)
// Cancels the operation via CancellationToken
// The operation might still complete, but we don't wait
var policy = Policy.TimeoutAsync<T>(
    TimeSpan.FromSeconds(10),
    TimeoutStrategy.Optimistic);

// Pessimistic Timeout (Strict)
// Throws immediately at timeout
// Used when strict guarantees needed
var policy = Policy.TimeoutAsync<T>(
    TimeSpan.FromSeconds(10),
    TimeoutStrategy.Pessimistic);
```

---

## Retry Policy

### Rule: Only Retry Transient Failures

**Transient Failures (RETRY):**
- Timeout (network issue)
- 503 Service Unavailable
- 504 Gateway Timeout
- 429 Too Many Requests (rate limit)
- Connection refused

**Permanent Failures (DON'T RETRY):**
- 400 Bad Request
- 401 Unauthorized
- 403 Forbidden
- 404 Not Found
- 422 Unprocessable Entity

### Retry Configuration

**Basic Retry:**
```csharp
public class QuickBooksService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;
    
    public QuickBooksService()
    {
        // Retry on timeout or server error
        _retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<OperationCanceledException>() // Timeout
            .OrResult<HttpResponseMessage>(r => 
                (int)r.StatusCode >= 500) // 5xx errors
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning(
                        "QuickBooks retry {RetryCount} after {Delay}ms",
                        retryCount, timespan.TotalMilliseconds);
                });
    }
}
```

**Exponential Backoff (Recommended):**

```csharp
// Delays: 2s, 4s, 8s
.WaitAndRetryAsync(
    retryCount: 3,
    sleepDurationProvider: attempt => 
        TimeSpan.FromSeconds(Math.Pow(2, attempt)));

// Result:
// Attempt 1: Immediate
// Attempt 2: Wait 2s
// Attempt 3: Wait 4s
// Attempt 4: Wait 8s
// Total: 14 seconds maximum
```

**Jittered Backoff (For Thunder Herd):**

```csharp
// Prevents all retries at same time
.WaitAndRetryAsync(
    retryCount: 3,
    sleepDurationProvider: attempt =>
    {
        var exponential = Math.Pow(2, attempt);
        var jitter = new Random().NextDouble() * 0.1 * exponential;
        return TimeSpan.FromSeconds(exponential + jitter);
    });

// Result:
// Attempt 1: Immediate
// Attempt 2: Wait 2-2.2s
// Attempt 3: Wait 4-4.4s
// Attempt 4: Wait 8-8.8s
// Randomness prevents synchronized retries
```

### Retry Decision Tree

**For each error, decide: Retry or Fail?**

```
Error Type              Transient?  Retry?  Times  Notes
─────────────────────────────────────────────────────────────
Timeout                 YES         YES     3-5    Network issue
503 Service Down        YES         YES     3-5    Service recovering
504 Gateway Timeout     YES         YES     3-5    Proxy issue
429 Rate Limited        YES         YES     3-5    Backoff needed
Connection Refused      YES         YES     3      Service offline
HttpRequestException    YES         YES     2-3    Network error

400 Bad Request         NO          NO      -      Malformed request
401 Unauthorized        NO          NO      -      Invalid credentials
403 Forbidden           NO          NO      -      Access denied
404 Not Found           NO          NO      -      Resource missing
422 Unprocessable       NO          NO      -      Validation error
500 Internal Error      DEPENDS     MAYBE   1      Could be transient
```

### Retry Count by Service Criticality

| Service Type | Retries | Rationale |
|--------------|---------|-----------|
| Critical (Payments, Invoices) | 3-5 | High importance, worth multiple attempts |
| Important (QuickBooks sync) | 2-3 | Important but not user-blocking |
| Optional (Analytics) | 1 | Nice-to-have, fail fast |
| Background job | 5-10 | Retried by Hangfire anyway |

---

## Circuit Breaker Policy

### Rule: Use Circuit Breaker for Frequently Called Services

**Threshold:** >100 calls/hour = consider circuit breaker

### Circuit Breaker States

```
CLOSED STATE
  │ (Service working normally)
  │ ├─ All calls succeed → Stay closed
  │ └─ Failures accumulate → Open after threshold
  │
OPEN STATE
  │ (Service is down, stop calling it)
  │ ├─ Reject new calls (throw BrokenCircuitException)
  │ └─ After duration → Half-open
  │
HALF-OPEN STATE
  │ (Testing if service recovered)
  │ ├─ Allow single test call
  │ ├─ If succeeds → Close
  │ └─ If fails → Open again
```

### Circuit Breaker Configuration

**Basic Configuration:**
```csharp
public class QuickBooksService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _circuitBreakerPolicy;
    
    public QuickBooksService()
    {
        // Open circuit after 5 failures in 30 seconds
        _circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync<HttpResponseMessage>(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    _logger.LogError(
                        "QuickBooks circuit breaker opened for {Duration}ms",
                        duration.TotalMilliseconds);
                    // Alert ops team
                },
                onReset: () =>
                {
                    _logger.LogInformation("QuickBooks circuit breaker closed");
                },
                onHalfOpen: () =>
                {
                    _logger.LogInformation("QuickBooks circuit breaker half-open, testing...");
                });
    }
}
```

### Circuit Breaker Parameters

| Parameter | Recommended | Notes |
|-----------|-------------|-------|
| **Failures before break** | 5-10 | Lower = more sensitive, higher = more tolerant |
| **Break duration** | 30s-5min | Longer = more time for recovery |
| **Sliding window** | 10s | Time window to count failures |

**Tuning Guide:**

```csharp
// Service: QuickBooks API (critical, frequently called)
// Scenario: 1,000 calls/hour
_circuitBreakerPolicy = Policy
    .Handle<HttpRequestException>()
    .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
    .CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 5,  // 5 fails = open
        durationOfBreak: TimeSpan.FromSeconds(30), // Wait 30s to retry
        slidingWindow: 10); // Count failures in 10s window

// Service: SendGrid Email (less critical, less frequent)
_circuitBreakerPolicy = Policy
    .Handle<HttpRequestException>()
    .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
    .CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 10, // More tolerant
        durationOfBreak: TimeSpan.FromSeconds(60)); // Longer wait

// Service: Analytics API (optional)
// Skip circuit breaker, use retry only
```

---

## Fallback Policy

### Rule: Define Fallback for Critical Paths

**Fallback Options:**
1. **Retry later** (Queue to Hangfire)
2. **Use cached data** (Stale but functional)
3. **Degrade gracefully** (Partial functionality)
4. **Fail safely** (Don't corrupt data)

### Fallback Examples

**Option 1: Queue for Retry**
```csharp
public class QuickBooksService
{
    private readonly IBackgroundJobClient _backgroundJobClient;
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            // Try to sync immediately
            return await _syncPolicy.ExecuteAsync(() =>
                SyncToQuickBooks(invoice));
        }
        catch (BrokenCircuitException)
        {
            // Circuit broken - queue for later
            _backgroundJobClient.Enqueue<IQuickBooksService>(
                service => service.SyncInvoiceAsync(invoice));
            
            _logger.LogInformation("Invoice {InvoiceId} queued for later sync", invoice.Id);
            return false; // Not synced yet, but will retry
        }
    }
}
```

**Option 2: Use Cached Data**
```csharp
public class CustomerService
{
    private readonly IMemoryCache _cache;
    
    public async Task<Customer> GetCustomerAsync(int customerId)
    {
        try
        {
            var customer = await _externalApiPolicy.ExecuteAsync(() =>
                _externalApi.GetCustomerAsync(customerId));
            
            _cache.Set($"customer_{customerId}", customer, TimeSpan.FromHours(1));
            return customer;
        }
        catch (BrokenCircuitException)
        {
            // Try cache
            if (_cache.TryGetValue($"customer_{customerId}", out Customer cached))
            {
                _logger.LogWarning("Using cached customer data");
                return cached;
            }
            
            throw; // No cache, fail
        }
    }
}
```

**Option 3: Degrade Gracefully**
```csharp
public async Task<InvoiceDetailDto> GetInvoiceDetailAsync(int invoiceId)
{
    var invoice = await _context.Invoices
        .FirstOrDefaultAsync(i => i.Id == invoiceId);
    
    try
    {
        // Try to enrich with external data
        var externalData = await _externalApiPolicy.ExecuteAsync(() =>
            _externalApi.GetInvoiceDetailAsync(invoiceId));
        
        return new InvoiceDetailDto
        {
            InvoiceId = invoice.Id,
            Total = invoice.Total,
            ExternalStatus = externalData.Status, // Enriched
            LastSyncDate = externalData.SyncDate  // Enriched
        };
    }
    catch (Exception ex)
    {
        _logger.LogWarning(ex, "External enrichment failed");
        
        // Degrade: Return without external data
        return new InvoiceDetailDto
        {
            InvoiceId = invoice.Id,
            Total = invoice.Total,
            ExternalStatus = "UNKNOWN",
            LastSyncDate = null
        };
    }
}
```

---

## Bulkhead Policy

### Rule: Limit Concurrent Requests to Prevent Resource Exhaustion

**When to Use:**
- Service called from multiple threads/tasks
- Shared HttpClient connection pool
- Prevent connection starvation

### Bulkhead Configuration

```csharp
public class QuickBooksService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _bulkheadPolicy;
    
    public QuickBooksService()
    {
        // Allow maximum 50 concurrent requests
        // Queue up to 100 more
        _bulkheadPolicy = Policy.BulkheadAsync<HttpResponseMessage>(
            maxParallelization: 50,      // 50 concurrent
            maxQueuingActions: 100,       // Queue 100 more
            onBulkheadRejectedAsync: context =>
            {
                _logger.LogWarning("QuickBooks bulkhead rejected request");
                return Task.CompletedTask;
            });
    }
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            return await _bulkheadPolicy.ExecuteAsync(async () =>
            {
                return await _httpClient.PostAsJsonAsync(...);
            });
        }
        catch (BulkheadRejectedException)
        {
            _logger.LogError("QuickBooks bulkhead saturated");
            throw;
        }
    }
}
```

**Sizing Bulkhead:**

| Scenario | Max Parallel | Queue | Rationale |
|----------|--------------|-------|-----------|
| **Light API** | 10 | 20 | Low throughput |
| **Standard API** | 50 | 100 | Normal load |
| **High-volume** | 100+ | 200+ | Heavy usage |
| **Background job** | 10 | 50 | Don't overwhelm |

---

## Policy Combinations

### Recommended: Wrap Policies in Order

**Rule: Timeout → Retry → Circuit Breaker → Bulkhead → Fallback**

```csharp
public class QuickBooksService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _policy;
    
    public QuickBooksService(HttpClient httpClient, ILogger logger)
    {
        // STEP 1: Timeout (fail fast)
        var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(10));
        
        // STEP 2: Retry (recover transient errors)
        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<OperationCanceledException>()
            .OrResult<HttpResponseMessage>(r => (int)r.StatusCode >= 500)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => 
                    TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        
        // STEP 3: Circuit Breaker (prevent cascading)
        var circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30));
        
        // STEP 4: Bulkhead (resource protection)
        var bulkheadPolicy = Policy.BulkheadAsync<HttpResponseMessage>(
            maxParallelization: 50);
        
        // STEP 5: Wrap in order (wrap last = execute first)
        _policy = Policy.WrapAsync(
            timeoutPolicy,      // Execute first
            retryPolicy,        // Then retry if timeout
            circuitBreakerPolicy, // Then check circuit
            bulkheadPolicy);    // Then limit concurrency
    }
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            var response = await _policy.ExecuteAsync(async () =>
            {
                return await httpClient.PostAsJsonAsync(...);
            });
            
            return response.IsSuccessStatusCode;
        }
        catch (BrokenCircuitException)
        {
            // Queue for retry
            _backgroundJobClient.Enqueue<IQuickBooksService>(
                svc => svc.SyncInvoiceAsync(invoice));
            return false;
        }
        catch (BulkheadRejectedException)
        {
            _logger.LogError("Bulkhead saturated");
            throw;
        }
    }
}
```

### Simpler Combination (For Less Critical Services)

```csharp
// Just timeout + retry (no circuit breaker or bulkhead)
var policy = Policy.WrapAsync(
    timeoutPolicy,
    retryPolicy);
```

### Alternative: Use Polly.Extensions.Http (Recommended)

```csharp
// In Startup.cs - cleaner registration
services.AddHttpClient<IQuickBooksService, QuickBooksService>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri("https://api.quickbooks.com");
        client.Timeout = TimeSpan.FromSeconds(10);
    })
    .AddTransientHttpErrorPolicy(p => p
        .Or<OperationCanceledException>()
        .WaitAndRetryAsync(3, retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))))
    .AddTransientHttpErrorPolicy(p => p
        .Or<OperationCanceledException>()
        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));
```

---

## SoloManager Integration Examples

### Example 1: QuickBooks Invoice Sync (Critical)

```csharp
public interface IQuickBooksService
{
    Task<bool> SyncInvoiceAsync(Invoice invoice);
}

public class QuickBooksService : IQuickBooksService
{
    private readonly HttpClient _httpClient;
    private readonly IAsyncPolicy<HttpResponseMessage> _policy;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly ILogger<QuickBooksService> _logger;
    
    public QuickBooksService(
        HttpClient httpClient,
        IBackgroundJobClient backgroundJobClient,
        ILogger<QuickBooksService> logger)
    {
        _httpClient = httpClient;
        _backgroundJobClient = backgroundJobClient;
        _logger = logger;
        _policy = CreateResiliencePolicy();
    }
    
    private IAsyncPolicy<HttpResponseMessage> CreateResiliencePolicy()
    {
        // Timeout: 10 seconds
        var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(10));
        
        // Retry: 3 times with exponential backoff
        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<OperationCanceledException>()
            .OrResult<HttpResponseMessage>(r => (int)r.StatusCode >= 500)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => 
                    TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning(
                        "QuickBooks sync retry {RetryCount} after {Delay}ms",
                        retryCount, timespan.TotalMilliseconds);
                });
        
        // Circuit Breaker: Open after 5 failures
        var circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync<HttpResponseMessage>(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    _logger.LogError(
                        "QuickBooks circuit breaker opened, will retry in {Duration}s",
                        duration.TotalSeconds);
                });
        
        // Combine policies
        return Policy.WrapAsync(timeoutPolicy, retryPolicy, circuitBreakerPolicy);
    }
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            var response = await _policy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Syncing invoice {InvoiceId} to QuickBooks", invoice.Id);
                
                return await _httpClient.PostAsJsonAsync(
                    "v2/invoices",
                    MapToQuickBooksInvoice(invoice));
            });
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Invoice {InvoiceId} synced successfully", invoice.Id);
                return true;
            }
            else
            {
                _logger.LogError("QuickBooks returned {StatusCode}", response.StatusCode);
                return false;
            }
        }
        catch (BrokenCircuitException)
        {
            // Circuit is open - queue for later
            _logger.LogError("QuickBooks circuit breaker open, queuing invoice {InvoiceId}", invoice.Id);
            _backgroundJobClient.Enqueue<IQuickBooksService>(
                svc => svc.SyncInvoiceAsync(invoice));
            return false;
        }
        catch (OperationCanceledException)
        {
            // Timeout - queue for retry
            _logger.LogError("QuickBooks sync timeout for invoice {InvoiceId}", invoice.Id);
            _backgroundJobClient.Schedule<IQuickBooksService>(
                svc => svc.SyncInvoiceAsync(invoice),
                TimeSpan.FromMinutes(5)); // Retry in 5 minutes
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error syncing invoice {InvoiceId}", invoice.Id);
            throw;
        }
    }
}
```

### Example 2: SendGrid Email (Important but Not Critical)

```csharp
public class EmailService
{
    private readonly HttpClient _httpClient;
    private readonly IAsyncPolicy<HttpResponseMessage> _policy;
    
    public EmailService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _policy = CreateSimpleResiliencePolicy();
    }
    
    private IAsyncPolicy<HttpResponseMessage> CreateSimpleResiliencePolicy()
    {
        // Simpler: Just timeout + 2 retries
        // No circuit breaker (not critical)
        
        var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(15)); // Email can be slower
        
        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<OperationCanceledException>()
            .OrResult<HttpResponseMessage>(r => (int)r.StatusCode >= 500)
            .WaitAndRetryAsync(2, attempt => 
                TimeSpan.FromSeconds(attempt * 2));
        
        return Policy.WrapAsync(timeoutPolicy, retryPolicy);
    }
    
    public async Task SendEmailAsync(EmailMessage message)
    {
        try
        {
            await _policy.ExecuteAsync(async () =>
            {
                return await _httpClient.PostAsJsonAsync(
                    "https://api.sendgrid.com/v3/mail/send",
                    message);
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Email send failed: {Message}", message.To);
            // Don't throw - email is not critical
        }
    }
}
```

---

## Testing Resilience

### Test 1: Simulate Timeout

```csharp
[TestClass]
public class QuickBooksResilienceTests
{
    private HttpClientFactory _httpClientFactory;
    private QuickBooksService _service;
    
    [TestInitialize]
    public void Setup()
    {
        _httpClientFactory = new HttpClientFactory();
        _service = new QuickBooksService(_httpClientFactory.CreateClient());
    }
    
    [TestMethod]
    [ExpectedException(typeof(OperationCanceledException))]
    public async Task SyncInvoice_WithTimeout_ThrowsOperationCanceledException()
    {
        // Arrange
        var invoice = CreateTestInvoice();
        var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        
        // Act
        await _service.SyncInvoiceAsync(invoice);
        
        // Assert - ExpectedException handles
    }
}
```

### Test 2: Simulate Transient Failure (Retry)

```csharp
[TestMethod]
public async Task SyncInvoice_With503ThenSuccess_Retries()
{
    // Arrange
    var invoiceId = 1;
    var attempt = 0;
    
    _httpClient.SetupSequence("POST", "*")
        .ReturnsAsync(new HttpResponseMessage { StatusCode = HttpStatusCode.ServiceUnavailable })
        .ReturnsAsync(new HttpResponseMessage { StatusCode = HttpStatusCode.OK });
    
    // Act
    var result = await _service.SyncInvoiceAsync(CreateTestInvoice());
    
    // Assert
    Assert.IsTrue(result);
    Assert.AreEqual(2, _httpClient.RequestCount); // Called twice
}
```

### Test 3: Circuit Breaker

```csharp
[TestMethod]
public async Task SyncInvoice_With5Failures_OpensCircuitBreaker()
{
    // Arrange
    _httpClient.SetupAll("POST", "*")
        .ReturnsAsync(new HttpResponseMessage { StatusCode = HttpStatusCode.InternalServerError });
    
    // Act - Fail 5 times to open circuit
    for (int i = 0; i < 5; i++)
    {
        try
        {
            await _service.SyncInvoiceAsync(CreateTestInvoice());
        }
        catch { } // Ignore failures
    }
    
    // Circuit should be open now
    try
    {
        await _service.SyncInvoiceAsync(CreateTestInvoice());
        Assert.Fail("Should throw BrokenCircuitException");
    }
    catch (BrokenCircuitException)
    {
        // Expected
    }
}
```

---

## Monitoring & Observability

### Key Metrics to Track

```csharp
public class QuickBooksResilienceMetrics
{
    private readonly Counter _successCount;
    private readonly Counter _retryCount;
    private readonly Counter _circuitBreakerOpenCount;
    private readonly Gauge _circuitBreakerState;
    private readonly Histogram _requestDurationMs;
    
    public async Task<bool> SyncInvoiceWithMetricsAsync(Invoice invoice)
    {
        using var timer = _requestDurationMs.NewTimer();
        
        try
        {
            var result = await _policy.ExecuteAsync(
                () => SyncToQuickBooks(invoice));
            
            _successCount.Inc();
            return result;
        }
        catch (BrokenCircuitException)
        {
            _circuitBreakerOpenCount.Inc();
            _circuitBreakerState.Set(1); // Open
            return false;
        }
        catch (OperationCanceledException)
        {
            _retryCount.Inc();
            return false;
        }
    }
}
```

### Monitoring Dashboard

**Prometheus queries:**

```promql
# Success rate
sum(rate(qb_sync_success_total[5m])) / 
  (sum(rate(qb_sync_total[5m])) + 0.001) * 100

# Circuit breaker open
qb_circuit_breaker_state == 1

# Retry rate (should be low)
rate(qb_sync_retries_total[5m])

# Request latency p95
histogram_quantile(0.95, qb_request_duration_ms)
```

**Alert Rules:**

```yaml
- alert: QuickBooksCircuitBreakerOpen
  expr: qb_circuit_breaker_state == 1
  for: 1m
  annotations:
    summary: "QuickBooks circuit breaker open for 1+ minute"

- alert: QuickBooksHighRetryRate
  expr: rate(qb_sync_retries_total[5m]) > 0.1
  for: 5m
  annotations:
    summary: "QuickBooks retry rate >10% for 5 minutes"

- alert: QuickBooksHighLatency
  expr: histogram_quantile(0.95, qb_request_duration_ms) > 10000
  for: 5m
  annotations:
    summary: "QuickBooks P95 latency >10 seconds"
```

---

## Quick Reference: Policy Selection

**For your API:**

```
Is it critical?
├─ YES: Use Timeout + Retry + Circuit Breaker + Fallback
└─ NO: Use Timeout + Retry

Is it frequently called (>100/hour)?
├─ YES: Add Circuit Breaker
└─ NO: Retry only

Is it high-concurrency?
├─ YES: Add Bulkhead
└─ NO: Bulkhead optional

Timeout values:
├─ Sync API endpoint: 5-10s
├─ Background job: 30-60s
└─ Bulk operation: 5 minutes

Retry strategy:
├─ Critical: 3-5 retries, exponential backoff
├─ Important: 2-3 retries
└─ Optional: 1 retry

Circuit Breaker:
├─ Failures before break: 5-10
├─ Break duration: 30s-5min
└─ Only for >100 calls/hour
```

---

**File Location:** `.claude/skills/quick-reference/polly-policy-selector.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Character Count:** ~5,800 words
