# MCP Server Integration Strategy: External API Operations

**Document Type:** Integration Architecture & Risk Assessment
**Date:** 2025-11-17
**Status:** Proposed Strategy for Custom MCP Servers
**Related:** Custom .NET MCP Server Evaluation

---

## Executive Summary

This document evaluates the integration implications of building custom .NET MCP servers for SoloManager, focusing specifically on **external API operations** with QuickBooks and Bill.com. Based on analysis of existing integration patterns, this strategy addresses resilience, error handling, and API rate limiting concerns.

**Key Finding:** Current integration code has **CRITICAL RESILIENCE GAPS** that must be addressed before MCP server implementation.

---

## Current State Analysis

### 1. Existing Integration Architecture

**QuickBooks Integration:**
- **SDK:** `IppDotNetSdkForQuickBooksApiV3` (Version 14.6.4)
- **Authentication:** OAuth2 with refresh tokens stored in `Resources/QuickBookData/QBTkn`
- **Token Refresh:** Manual refresh via `RefreshToken()` method
- **API Calls:** Synchronous SDK calls wrapped in async methods

**Bill.com Integration:**
- **API:** REST API (V2 and V3 hybrid implementation)
- **Authentication:** Session-based with username/password + developer key
- **Session Management:** Session ID stored in database `Setting` table
- **API Calls:** Manual `HttpClient` instantiation per request

**Integration Repositories:**
- `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Repository\QuickbookRepository.cs` (11,450+ lines)
- `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Repository\BillDotComRepository.cs` (4,000+ lines)

---

## Critical Issues Identified

### 🚨 Issue 1: HttpClient Anti-Pattern (Socket Exhaustion Risk)

**Current Implementation:**
```csharp
// Bill.com - WRONG PATTERN (repeated 20+ times)
using (HttpClient client = new HttpClient())
{
    client.DefaultRequestHeaders.Add("accept", "application/json");
    HttpResponseMessage response = await client.PostAsync(url, content);
}

// QuickBooks - WRONG PATTERN
using (var client = new HttpClient())
{
    using (var request = new HttpRequestMessage(HttpMethod.Post, qbSetting.BaseAuthURL))
    {
        var response = client.SendAsync(request).Result; // SYNC-OVER-ASYNC!
    }
}
```

**Problems:**
- ❌ Creates new `HttpClient` instance per request (socket exhaustion)
- ❌ Doesn't use `IHttpClientFactory` (recommended .NET 6 pattern)
- ❌ No connection pooling or keep-alive optimization
- ❌ Disposable `HttpClient` closes underlying socket handlers prematurely

**Impact:**
- Production socket exhaustion under load
- Degraded performance (TCP connection overhead per request)
- "Cannot access a disposed object" errors

**Fix Required:**
```csharp
// Startup.cs - Register HttpClients with IHttpClientFactory
services.AddHttpClient<IQuickBooksClient, QuickBooksClient>(client =>
{
    client.BaseAddress = new Uri("https://oauth.platform.intuit.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy());

services.AddHttpClient<IBillDotComClient, BillDotComClient>(client =>
{
    client.BaseAddress = new Uri(billDotComSettings.BaseApiUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy());
```

---

### 🚨 Issue 2: Sync-over-Async Anti-Pattern (Deadlock Risk)

**Current Implementation:**
```csharp
// QuickBooksRepository.cs - Line 206, 209 - DEADLOCK RISK
var response = client.SendAsync(request).Result;  // ❌ BLOCKING
var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(
    response.Content.ReadAsStringAsync().Result);  // ❌ BLOCKING

// QuickBooksRepository.cs - Line 8057, 8060
var response = client.GetAsync(tempDownloadUri).Result;  // ❌ BLOCKING
var fileBytes = response.Content.ReadAsByteArrayAsync().Result;  // ❌ BLOCKING

// QuickBooksRepository.cs - Line 11215-11216
tokenResp.Wait();  // ❌ BLOCKING
var data = tokenResp.Result;  // ❌ BLOCKING
```

**Problems:**
- ❌ `.Result` and `.Wait()` block thread pool threads
- ❌ Risk of deadlock in ASP.NET Core request context
- ❌ Prevents proper async/await propagation
- ❌ Reduces scalability (thread pool exhaustion)

**Impact:**
- Thread pool starvation under concurrent load
- Degraded performance (wasted threads waiting)
- Potential deadlocks in production

**Fix Required:**
```csharp
// CORRECT PATTERN - Pure async all the way
var response = await client.SendAsync(request);
var tokenResponse = JsonConvert.DeserializeObject<QuickBooksTokenResponse>(
    await response.Content.ReadAsStringAsync());
```

---

### 🚨 Issue 3: No Retry Logic (Transient Failure Vulnerability)

**Current Implementation:**
```csharp
// Bill.com - NO RETRY LOGIC
HttpResponseMessage response = await client.PostAsync(url, content);
if (response.IsSuccessStatusCode)
{
    // Success path
}
else
{
    // Fail immediately - NO RETRY
    res.Code = (int)HttpStatusCode.InternalServerError;
    res.Data = "Error occurred in bill.com api calling.";
}
```

**Problems:**
- ❌ No retry for transient failures (network timeouts, 503 Service Unavailable)
- ❌ No exponential backoff strategy
- ❌ Immediate failure on temporary issues

**Impact:**
- Failed integrations due to transient network issues
- Lost data synchronization opportunities
- User-facing errors for temporary problems

**Fix Required (Polly):**
```csharp
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .Or<TimeoutException>()
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)) +
            TimeSpan.FromMilliseconds(new Random().Next(0, 1000)),
        onRetry: (outcome, timespan, retryAttempt, context) =>
        {
            _logger.LogWarning("Retry {RetryAttempt} after {Delay}ms",
                retryAttempt, timespan.TotalMilliseconds);
        });
```

---

### 🚨 Issue 4: No Circuit Breaker (Cascading Failure Risk)

**Current Implementation:**
- ❌ No circuit breaker pattern
- ❌ Continuous hammering of failing external services
- ❌ No fail-fast mechanism

**Problems:**
- API continues calling failed service indefinitely
- Wastes resources on guaranteed failures
- No graceful degradation
- Cascading failures to dependent operations

**Impact:**
- Extended downtime when QuickBooks/Bill.com are unavailable
- Resource exhaustion from repeated failed calls
- Poor user experience (slow failures)

**Fix Required:**
```csharp
var circuitBreakerPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 5,
        durationOfBreak: TimeSpan.FromSeconds(30),
        onBreak: (outcome, duration) =>
        {
            _logger.LogError("Circuit breaker OPENED for {Duration}s",
                duration.TotalSeconds);
        },
        onReset: () =>
        {
            _logger.LogInformation("Circuit breaker RESET");
        });
```

---

### 🚨 Issue 5: No Rate Limiting Handling

**Current Implementation:**
- ❌ No handling for HTTP 429 (Too Many Requests)
- ❌ No Retry-After header parsing
- ❌ No rate limit backoff strategy

**Known API Limits:**
- **QuickBooks:** 500 requests per minute per company
- **Bill.com:** 100 requests per minute (varies by plan)

**Problems:**
- Hit rate limits and fail permanently
- No respect for Retry-After headers
- Potential account throttling or suspension

**Fix Required:**
```csharp
// Custom rate limit handler
private static TimeSpan GetRetryDelay(HttpResponseMessage response)
{
    if (response.StatusCode == HttpStatusCode.TooManyRequests)
    {
        if (response.Headers.RetryAfter?.Delta.HasValue == true)
            return response.Headers.RetryAfter.Delta.Value;

        // Default backoff if no Retry-After header
        return TimeSpan.FromSeconds(60);
    }
    return TimeSpan.Zero;
}
```

---

### 🚨 Issue 6: No OAuth Token Refresh Strategy

**Current Implementation:**
```csharp
// QuickBooksRepository.cs - Manual token refresh
public void RefreshToken()
{
    var qbSetting = GetQuickbookSettings();
    using (var client = new HttpClient())  // ❌ New client per call
    {
        var response = client.SendAsync(request).Result;  // ❌ Sync-over-async
        // Update token in file system AND database
        File.WriteAllText(filePath, tokenResponse.RefreshToken);
        db.Setting.Update(...);
    }
}
```

**Problems:**
- ❌ No automatic token refresh before expiration
- ❌ No token caching strategy
- ❌ Dual storage (file + database) creates sync issues
- ❌ No proactive refresh monitoring

**Impact:**
- API calls fail with 401 Unauthorized
- Manual intervention required
- Race conditions between file and database updates

**Fix Required:**
```csharp
// Token refresh with caching
private async Task<string> GetAccessTokenAsync()
{
    var cachedToken = _cache.Get<string>("qb_access_token");
    if (!string.IsNullOrEmpty(cachedToken))
        return cachedToken;

    var tokenResponse = await RefreshAccessTokenAsync();
    _cache.Set("qb_access_token", tokenResponse.AccessToken,
        TimeSpan.FromMinutes(55)); // 1-hour token - 5 min buffer

    return tokenResponse.AccessToken;
}
```

---

## Polly Integration Status

**GOOD NEWS:** Polly packages are already installed!

**Installed Packages (from Rogue.API.csproj):**
- `Polly` Version 8.6.4 ✅
- `Microsoft.Extensions.Http.Polly` Version 10.0.0 ✅

**BUT:** No Polly policies are currently configured in `Startup.cs` or repository classes.

**Action Required:** Implement Polly resilience policies (see fixes above).

---

## MCP Server Integration Strategy

### Question 1: Should Integration MCP Server Reuse Existing Code?

**Answer:** **YES, with significant refactoring required first.**

**Reuse Strategy:**

**Phase 1: Fix Existing Integration Code (MANDATORY BEFORE MCP)**
1. **Convert to HttpClientFactory pattern**
   - Replace all `new HttpClient()` with injected `HttpClient` instances
   - Register typed clients in `Startup.cs`
   - Estimated effort: 2-3 days (20+ files to update)

2. **Eliminate sync-over-async patterns**
   - Convert all `.Result` and `.Wait()` to proper `await`
   - Ensure async all the way up the call stack
   - Estimated effort: 1-2 days (9+ instances)

3. **Implement Polly resilience policies**
   - Add retry policies (exponential backoff + jitter)
   - Add circuit breaker policies
   - Add timeout policies
   - Add bulkhead isolation
   - Estimated effort: 2-3 days

4. **Implement rate limiting handling**
   - Handle HTTP 429 responses
   - Parse Retry-After headers
   - Add rate limit logging
   - Estimated effort: 1 day

**Phase 2: Create Integration Abstraction Layer**
```csharp
// Shared integration service interface
public interface IExternalIntegrationService
{
    Task<TResponse> ExecuteWithResilienceAsync<TResponse>(
        Func<Task<TResponse>> operation,
        string operationName);
}

// Concrete implementation with Polly policies
public class ExternalIntegrationService : IExternalIntegrationService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _resiliencePolicy;

    public ExternalIntegrationService()
    {
        // Combine retry + circuit breaker + timeout
        _resiliencePolicy = Policy.WrapAsync(
            GetCircuitBreakerPolicy(),
            GetRetryPolicy(),
            GetTimeoutPolicy()
        );
    }

    public async Task<TResponse> ExecuteWithResilienceAsync<TResponse>(
        Func<Task<TResponse>> operation,
        string operationName)
    {
        // Apply resilience policies to any operation
        return await _resiliencePolicy.ExecuteAsync(async () =>
        {
            return await operation();
        });
    }
}
```

**Phase 3: MCP Server Integration Wrapper**
```csharp
// MCP tool exposes resilient integration operations
[Tool("quickbooks_sync_invoice")]
public async Task<InvoiceSyncResult> SyncInvoiceToQuickBooks(Guid invoiceId)
{
    return await _integrationService.ExecuteWithResilienceAsync(async () =>
    {
        // Delegate to existing QuickbookRepository (now with resilience)
        var result = await _quickbookRepo.SyncInvoice(invoiceId);
        return new InvoiceSyncResult
        {
            Success = result.Code == 200,
            Message = result.Message,
            QuickBooksId = result.Data?.ToString()
        };
    }, "QuickBooks_SyncInvoice");
}
```

**Recommendation:** **REUSE existing integration code BUT ONLY after Phase 1 fixes are complete.**

---

### Question 2: How to Handle Retry Logic in MCP Context?

**Answer:** **Shared resilience pipeline with MCP-specific logging.**

**Architecture:**

```
┌─────────────────────────────────────────────────────────┐
│  MCP Server (Custom .NET)                               │
│                                                         │
│  ┌─────────────────────────────────────────────────┐   │
│  │ MCP Tool: quickbooks_sync_invoice               │   │
│  └─────────────────┬───────────────────────────────┘   │
│                    │                                    │
│  ┌─────────────────▼───────────────────────────────┐   │
│  │ Shared Resilience Service                       │   │
│  │ - Retry Policy (exponential backoff)            │   │
│  │ - Circuit Breaker (fail-fast)                   │   │
│  │ - Timeout Policy (prevent hangs)                │   │
│  │ - Bulkhead Isolation (resource limits)          │   │
│  └─────────────────┬───────────────────────────────┘   │
│                    │                                    │
│  ┌─────────────────▼───────────────────────────────┐   │
│  │ Integration Repository (refactored)             │   │
│  │ - QuickbookRepository (HttpClientFactory)       │   │
│  │ - BillDotComRepository (HttpClientFactory)      │   │
│  └─────────────────┬───────────────────────────────┘   │
│                    │                                    │
└────────────────────┼────────────────────────────────────┘
                     │
                     ▼
          ┌──────────────────────┐
          │ External APIs        │
          │ - QuickBooks OAuth2  │
          │ - Bill.com REST API  │
          └──────────────────────┘
```

**Implementation:**

1. **Shared Resilience Configuration (Single Source of Truth)**
```csharp
// ResilienceConfiguration.cs
public static class ResilienceConfiguration
{
    public static IAsyncPolicy<HttpResponseMessage> GetQuickBooksPolicy(ILogger logger)
    {
        var retry = HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    logger.LogWarning("[MCP] QuickBooks retry {Attempt} after {Delay}ms",
                        retryAttempt, timespan.TotalMilliseconds);
                });

        var circuitBreaker = HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    logger.LogError("[MCP] QuickBooks circuit breaker OPENED for {Duration}s",
                        duration.TotalSeconds);
                });

        var timeout = Policy.TimeoutAsync<HttpResponseMessage>(
            timeout: TimeSpan.FromSeconds(30));

        return Policy.WrapAsync(circuitBreaker, retry, timeout);
    }

    public static IAsyncPolicy<HttpResponseMessage> GetBillDotComPolicy(ILogger logger)
    {
        // Similar pattern for Bill.com with different timeouts/retries
    }
}
```

2. **MCP Tools Use Shared Policies**
```csharp
// QuickBooksMcpServer.cs
[Tool("quickbooks_sync_invoice")]
public async Task<InvoiceSyncResult> SyncInvoice(Guid invoiceId)
{
    var policy = ResilienceConfiguration.GetQuickBooksPolicy(_logger);

    return await policy.ExecuteAsync(async () =>
    {
        var result = await _quickbookRepo.SyncInvoice(invoiceId);
        return MapToMcpResult(result);
    });
}
```

**Benefits:**
- ✅ Single resilience configuration for web app + MCP servers
- ✅ Consistent retry/circuit breaker behavior
- ✅ Centralized monitoring and logging
- ✅ No duplicate policy logic

---

### Question 3: Would MCP Servers Introduce New Failure Points?

**Answer:** **YES, but manageable with proper design.**

**New Failure Points:**

1. **MCP Server Availability**
   - **Risk:** MCP server process crashes or becomes unresponsive
   - **Mitigation:**
     - Health check endpoints for MCP servers
     - Process monitoring (restart on failure)
     - Fallback to direct repository calls if MCP unavailable

2. **Inter-Process Communication (IPC) Latency**
   - **Risk:** Additional network/IPC overhead for MCP tool calls
   - **Mitigation:**
     - Use named pipes or Unix sockets (faster than HTTP)
     - Keep MCP servers on same machine as web app
     - Cache frequently used results

3. **Serialization Overhead**
   - **Risk:** JSON serialization/deserialization adds latency
   - **Mitigation:**
     - Use efficient serializers (System.Text.Json)
     - Minimize payload size
     - Stream large responses

4. **Circuit Breaker State Coordination**
   - **Risk:** Circuit breaker state not shared between web app and MCP server
   - **Mitigation:**
     - Share circuit breaker state via Redis or distributed cache
     - Centralized circuit breaker service

**Failure Point Comparison:**

| Failure Point | Current (Web App Only) | With MCP Server | Mitigation |
|---------------|------------------------|-----------------|------------|
| **QuickBooks API Down** | ❌ Fails | ❌ Fails | Circuit breaker (both) |
| **Bill.com API Down** | ❌ Fails | ❌ Fails | Circuit breaker (both) |
| **Network Timeout** | ❌ Fails | ❌ Fails | Retry policy (both) |
| **Token Expired** | ❌ Fails | ❌ Fails | Auto-refresh (both) |
| **MCP Server Crash** | N/A | ⚠️ New Failure | Process monitoring + fallback |
| **IPC Failure** | N/A | ⚠️ New Failure | Timeout + fallback to direct call |

**Recommendation:** **MCP servers add minimal new failure points if designed with fallback mechanisms.**

**Fallback Pattern:**
```csharp
// Graceful degradation if MCP server unavailable
public async Task<InvoiceSyncResult> SyncInvoice(Guid invoiceId)
{
    try
    {
        // Try MCP server first
        return await _mcpClient.SyncInvoiceAsync(invoiceId);
    }
    catch (McpServerUnavailableException)
    {
        _logger.LogWarning("MCP server unavailable, falling back to direct repository call");

        // Fallback to direct repository call
        var result = await _quickbookRepo.SyncInvoice(invoiceId);
        return MapToMcpResult(result);
    }
}
```

---

### Question 4: API Rate Limiting - Coordination Between Web Apps and MCP Servers

**Answer:** **Shared rate limiter with distributed state.**

**Problem:**
- QuickBooks: 500 req/min per company
- Bill.com: 100 req/min
- Web app + MCP servers could exceed limits independently

**Solution: Distributed Rate Limiter**

**Architecture:**
```
┌─────────────────────────────────────────────────────────┐
│  Shared Rate Limiter (Redis-backed)                     │
│                                                         │
│  QuickBooks:  ▓▓▓▓▓▓▓▓▓▓░░░░░░░░░░ 300/500 req/min    │
│  Bill.com:    ▓▓▓▓▓░░░░░░░░░░░░░░░  50/100 req/min    │
│                                                         │
└──────────────────┬──────────────────┬───────────────────┘
                   │                  │
         ┌─────────▼─────────┐  ┌────▼─────────────┐
         │  Web App          │  │ MCP Servers      │
         │  (Rogue.API)      │  │ (Custom .NET)    │
         └───────────────────┘  └──────────────────┘
```

**Implementation:**

1. **Install Redis Rate Limiter Package**
```bash
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
dotnet add package AspNetCoreRateLimit
```

2. **Shared Rate Limiter Service**
```csharp
// RateLimiterService.cs (shared by web app + MCP)
public interface IRateLimiterService
{
    Task<bool> TryAcquireAsync(string apiName, int maxRequests, TimeSpan window);
}

public class RedisRateLimiterService : IRateLimiterService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisRateLimiterService> _logger;

    public RedisRateLimiterService(IConnectionMultiplexer redis, ILogger<RedisRateLimiterService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<bool> TryAcquireAsync(string apiName, int maxRequests, TimeSpan window)
    {
        var db = _redis.GetDatabase();
        var key = $"ratelimit:{apiName}";
        var currentCount = await db.StringIncrementAsync(key);

        if (currentCount == 1)
        {
            // First request in window - set expiration
            await db.KeyExpireAsync(key, window);
        }

        if (currentCount > maxRequests)
        {
            _logger.LogWarning("Rate limit exceeded for {ApiName}: {CurrentCount}/{MaxRequests}",
                apiName, currentCount, maxRequests);
            return false; // Rate limit exceeded
        }

        _logger.LogDebug("Rate limit OK for {ApiName}: {CurrentCount}/{MaxRequests}",
            apiName, currentCount, maxRequests);
        return true; // OK to proceed
    }
}
```

3. **Usage in Integration Code**
```csharp
// QuickbookRepository.cs (and MCP server)
public async Task<ApiResponseModel> SyncInvoice(Guid id)
{
    // Check rate limit BEFORE making API call
    var canProceed = await _rateLimiter.TryAcquireAsync(
        apiName: "QuickBooks",
        maxRequests: 500,
        window: TimeSpan.FromMinutes(1));

    if (!canProceed)
    {
        _logger.LogWarning("QuickBooks rate limit exceeded, deferring request");

        // Option 1: Queue for later (Hangfire background job)
        BackgroundJob.Schedule(() => SyncInvoice(id), TimeSpan.FromMinutes(1));

        // Option 2: Return rate limit error
        return new ApiResponseModel
        {
            Code = (int)HttpStatusCode.TooManyRequests,
            Message = "QuickBooks rate limit exceeded, request queued for retry"
        };
    }

    // Proceed with API call
    // ...
}
```

4. **Startup Configuration**
```csharp
// Startup.cs (web app)
services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(Configuration.GetConnectionString("Redis")));

services.AddScoped<IRateLimiterService, RedisRateLimiterService>();

// MCP server Program.cs (same configuration)
services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(Configuration.GetConnectionString("Redis")));

services.AddScoped<IRateLimiterService, RedisRateLimiterService>();
```

**Benefits:**
- ✅ Shared rate limit counter across all processes
- ✅ Prevents exceeding API limits
- ✅ Centralized monitoring of API usage
- ✅ Automatic reset per time window

**Alternative (If No Redis):**
- Use SQL Server table as rate limit store
- Performance: Slower but works
- Implementation: Replace Redis with SQL queries

---

### Question 5: Error Handling and Fallback Strategies for MCP Server Integration Calls

**Answer:** **Multi-level fallback with graceful degradation.**

**Error Handling Strategy:**

**Level 1: Polly Resilience (Retry)**
```csharp
// Automatically retry transient failures
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
```

**Level 2: Circuit Breaker (Fail-Fast)**
```csharp
// Stop calling failing service
var circuitBreaker = HttpPolicyExtensions
    .HandleTransientHttpError()
    .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
```

**Level 3: Fallback (Graceful Degradation)**
```csharp
// Fallback to cached data or alternative approach
var fallbackPolicy = Policy<ApiResponseModel>
    .Handle<BrokenCircuitException>()
    .Or<HttpRequestException>()
    .FallbackAsync(
        fallbackAction: (cancellationToken) =>
        {
            _logger.LogWarning("Using fallback strategy for QuickBooks sync");

            // Option 1: Return cached invoice data
            var cached = _cache.Get<Invoice>($"qb_invoice_{invoiceId}");
            if (cached != null)
            {
                return Task.FromResult(new ApiResponseModel
                {
                    Code = 200,
                    Message = "Returned cached data (QuickBooks unavailable)",
                    Data = cached
                });
            }

            // Option 2: Queue for later synchronization
            BackgroundJob.Enqueue(() => SyncInvoice(invoiceId));

            return Task.FromResult(new ApiResponseModel
            {
                Code = 202, // Accepted
                Message = "QuickBooks temporarily unavailable, sync queued for later",
                Data = null
            });
        });
```

**Level 4: User Notification**
```csharp
// Inform user of integration status
if (result.Code == 202)
{
    await _notificationService.NotifyAsync(userId, new Notification
    {
        Type = NotificationType.Warning,
        Message = "QuickBooks sync delayed due to service unavailability. Will retry automatically.",
        Action = "View Queue Status"
    });
}
```

**Complete Resilience Pipeline:**
```csharp
// Startup.cs - Comprehensive resilience configuration
services.AddHttpClient<IQuickBooksClient, QuickBooksClient>()
    .AddPolicyHandler((services, request) =>
    {
        var logger = services.GetRequiredService<ILogger<QuickBooksClient>>();

        // Combine all policies (order matters!)
        return Policy.WrapAsync(
            GetFallbackPolicy(logger),        // Outermost: Last resort
            GetCircuitBreakerPolicy(logger),  // Stop calling failing service
            GetRetryPolicy(logger),           // Retry transient failures
            GetTimeoutPolicy(logger)          // Innermost: Timeout per attempt
        );
    });
```

**MCP Server Error Handling:**
```csharp
// QuickBooksMcpServer.cs
[Tool("quickbooks_sync_invoice")]
public async Task<InvoiceSyncResult> SyncInvoice(Guid invoiceId)
{
    try
    {
        // Try with full resilience pipeline
        var result = await _quickbookClient.SyncInvoiceAsync(invoiceId);

        return new InvoiceSyncResult
        {
            Success = result.Code == 200,
            Message = result.Message,
            QuickBooksId = result.Data?.ToString(),
            Status = GetSyncStatus(result.Code)
        };
    }
    catch (BrokenCircuitException ex)
    {
        _logger.LogError(ex, "QuickBooks circuit breaker is OPEN");

        return new InvoiceSyncResult
        {
            Success = false,
            Message = "QuickBooks service temporarily unavailable (circuit breaker open)",
            Status = SyncStatus.Deferred,
            RetryAfter = TimeSpan.FromMinutes(1)
        };
    }
    catch (TimeoutException ex)
    {
        _logger.LogError(ex, "QuickBooks sync timeout");

        return new InvoiceSyncResult
        {
            Success = false,
            Message = "QuickBooks sync timed out",
            Status = SyncStatus.Timeout,
            RetryAfter = TimeSpan.FromSeconds(30)
        };
    }
    catch (HttpRequestException ex)
    {
        _logger.LogError(ex, "QuickBooks sync HTTP error");

        return new InvoiceSyncResult
        {
            Success = false,
            Message = $"QuickBooks sync failed: {ex.Message}",
            Status = SyncStatus.Error,
            RetryAfter = TimeSpan.FromMinutes(5)
        };
    }
}
```

**Fallback Strategies by Scenario:**

| Failure Scenario | Retry? | Circuit Break? | Fallback Action | User Impact |
|------------------|--------|----------------|-----------------|-------------|
| **Network timeout** | ✅ Yes (3x) | ❌ No | Queue for later | Minimal (retry works) |
| **503 Service Unavailable** | ✅ Yes (3x) | ✅ After 5 failures | Use cached data | Minimal (cached) |
| **401 Unauthorized (token expired)** | ✅ Once (after refresh) | ❌ No | Refresh token + retry | Transparent |
| **429 Too Many Requests** | ✅ Yes (with Retry-After delay) | ❌ No | Respect rate limit | Delayed sync |
| **400 Bad Request** | ❌ No | ❌ No | Log error, alert admin | User notified |
| **500 Internal Server Error** | ✅ Yes (3x) | ✅ After 5 failures | Queue for later | Minimal (queued) |
| **Circuit breaker open** | ❌ No | N/A | Immediate queue | Fastest (fail-fast) |

---

## Risk Assessment

### High Risks (Must Address Before MCP Implementation)

| Risk | Severity | Probability | Impact | Mitigation |
|------|----------|-------------|--------|------------|
| **Socket exhaustion from `new HttpClient()`** | HIGH | HIGH | API failures under load | Refactor to HttpClientFactory |
| **Deadlocks from sync-over-async (.Result)** | HIGH | MEDIUM | Thread pool exhaustion | Convert to pure async/await |
| **No retry logic for transient failures** | HIGH | HIGH | Lost sync operations | Implement Polly retry policies |
| **No circuit breaker** | MEDIUM | HIGH | Cascading failures | Implement Polly circuit breaker |
| **No rate limiting coordination** | MEDIUM | MEDIUM | API account throttling | Implement distributed rate limiter |

### Medium Risks (Address During MCP Development)

| Risk | Severity | Probability | Impact | Mitigation |
|------|----------|-------------|--------|------------|
| **MCP server process crashes** | MEDIUM | LOW | Integration unavailable | Process monitoring + fallback |
| **IPC latency overhead** | LOW | MEDIUM | Slower API calls | Use named pipes, optimize serialization |
| **OAuth token sync issues** | MEDIUM | MEDIUM | Auth failures | Centralized token service |

### Low Risks (Monitor)

| Risk | Severity | Probability | Impact | Mitigation |
|------|----------|-------------|--------|------------|
| **Redis cache unavailability** | LOW | LOW | Rate limiter disabled | Fallback to SQL-based rate limiting |
| **Polly policy misconfiguration** | LOW | MEDIUM | Ineffective resilience | Comprehensive testing + monitoring |

---

## Recommended Implementation Roadmap

### Phase 0: Critical Fixes (BEFORE MCP Development)
**Duration:** 1 week
**Priority:** CRITICAL

1. ✅ **Refactor to HttpClientFactory**
   - Replace all `new HttpClient()` instances
   - Register typed clients in Startup.cs
   - **Files to update:**
     - `QuickbookRepository.cs`
     - `BillDotComRepository.cs`
     - `JobTicketRepo.cs` (if uses HttpClient)

2. ✅ **Eliminate Sync-over-Async**
   - Convert all `.Result` and `.Wait()` to `await`
   - Propagate async up call stack
   - **9+ instances in QuickbookRepository.cs alone**

3. ✅ **Implement Polly Resilience Policies**
   - Retry policy (exponential backoff + jitter)
   - Circuit breaker policy
   - Timeout policy
   - **Register in Startup.cs for all HTTP clients**

4. ✅ **Add Rate Limiting Handling**
   - Detect HTTP 429 responses
   - Parse Retry-After headers
   - Log rate limit violations

### Phase 1: Integration Abstraction Layer
**Duration:** 3 days
**Priority:** HIGH

1. Create `IExternalIntegrationService` interface
2. Implement shared resilience pipeline
3. Centralize token management
4. Add comprehensive logging

### Phase 2: Distributed Rate Limiter
**Duration:** 2 days
**Priority:** MEDIUM

1. Install Redis (or use SQL-based alternative)
2. Implement `IRateLimiterService`
3. Integrate into QuickBooks/Bill.com repositories
4. Add monitoring dashboard

### Phase 3: MCP Server Development
**Duration:** 1 week
**Priority:** MEDIUM

1. Create custom .NET MCP servers
2. Implement MCP tools for QuickBooks/Bill.com
3. Add fallback mechanisms (MCP → direct repository)
4. Comprehensive testing (integration + resilience)

### Phase 4: Monitoring & Observability
**Duration:** 2 days
**Priority:** MEDIUM

1. Circuit breaker state dashboard
2. Rate limit usage metrics
3. Integration health checks
4. Alert configuration (email/Slack)

---

## Monitoring & Alerting Strategy

### Key Metrics to Track

**Integration Health:**
- Success rate (by API: QuickBooks, Bill.com)
- Average response time (95th percentile)
- Error rate (transient vs permanent)
- Circuit breaker state (open/closed/half-open)

**Rate Limiting:**
- API usage (requests per minute)
- Rate limit violations
- Queued requests (deferred due to rate limits)

**Resilience:**
- Retry success rate (% of retries that eventually succeed)
- Circuit breaker open duration (time spent in open state)
- Fallback invocations (how often fallback used)

**OAuth Tokens:**
- Token expiration time (proactive refresh alerts)
- Token refresh failures
- Manual reauthorization required alerts

### Recommended Dashboards

**1. Integration Overview Dashboard**
```
┌─────────────────────────────────────────────────────────┐
│ QuickBooks Integration Status                           │
├─────────────────────────────────────────────────────────┤
│ Success Rate:    ▓▓▓▓▓▓▓▓▓▓░░ 98.5%                    │
│ Avg Response:    1.2s                                   │
│ Circuit Breaker: ● CLOSED                               │
│ Rate Limit:      ▓▓▓▓▓▓░░░░ 350/500 req/min            │
│ Last Error:      2 hours ago (429 Too Many Requests)    │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│ Bill.com Integration Status                             │
├─────────────────────────────────────────────────────────┤
│ Success Rate:    ▓▓▓▓▓▓▓▓▓░░░ 96.3%                    │
│ Avg Response:    2.1s                                   │
│ Circuit Breaker: ⚠ HALF-OPEN (testing)                 │
│ Rate Limit:      ▓▓▓░░░░░░░ 45/100 req/min             │
│ Last Error:      15 minutes ago (503 Service Unavailable)│
└─────────────────────────────────────────────────────────┘
```

**2. Resilience Dashboard**
```
Retry Success Rate (Last 24h):
  QuickBooks:  ████████░░ 82% (123/150 retries succeeded)
  Bill.com:    ██████████ 95% (87/91 retries succeeded)

Circuit Breaker Events:
  QuickBooks:  2 opens (total downtime: 4 minutes)
  Bill.com:    7 opens (total downtime: 18 minutes)

Fallback Invocations:
  Cached data returned: 12 times
  Queued for later: 34 times
```

### Alert Configuration

**CRITICAL Alerts (Immediate Response):**
- Circuit breaker open for >5 minutes
- OAuth token expires in <24 hours
- Error rate >10% for >5 minutes
- All retries failing

**WARNING Alerts (Monitor):**
- Circuit breaker opened (initial alert)
- Rate limit >80% utilization
- Token refresh failures
- Average response time >3 seconds

**INFO Alerts (Logging Only):**
- Successful token refresh
- Circuit breaker reset
- Fallback invoked

---

## Testing Strategy

### Unit Tests
```csharp
// Test retry policy
[Fact]
public async Task SyncInvoice_Should_Retry_On_Transient_Failure()
{
    // Arrange
    var mockHandler = new Mock<HttpMessageHandler>();
    mockHandler.SetupSequence(m => m.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)) // First: fail
        .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)) // Second: fail
        .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)); // Third: success

    var httpClient = new HttpClient(mockHandler.Object);
    var repo = new QuickbookRepository(httpClient, _logger);

    // Act
    var result = await repo.SyncInvoice(invoiceId);

    // Assert
    Assert.Equal(200, result.Code);
    mockHandler.Verify(m => m.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()), Times.Exactly(3));
}

// Test circuit breaker
[Fact]
public async Task SyncInvoice_Should_Open_Circuit_After_5_Failures()
{
    // Arrange - configure mock to always fail
    // Act - call SyncInvoice 6 times
    // Assert - 6th call should throw BrokenCircuitException
}

// Test rate limiting
[Fact]
public async Task SyncInvoice_Should_Respect_Rate_Limit()
{
    // Arrange - configure rate limiter with low limit (e.g., 5 req/min)
    // Act - call SyncInvoice 10 times in 1 minute
    // Assert - first 5 succeed, next 5 queued or rate-limited
}
```

### Integration Tests
```csharp
// Test OAuth token refresh
[Fact]
public async Task Should_Refresh_Token_Before_Expiration()
{
    // Arrange - set token expiration to 1 minute
    // Act - wait 45 seconds, then call API
    // Assert - token refreshed proactively
}

// Test QuickBooks API integration (sandbox)
[Fact]
public async Task Should_Sync_Invoice_To_QuickBooks_Sandbox()
{
    // Arrange - create test invoice
    // Act - sync to QuickBooks sandbox
    // Assert - invoice created in QuickBooks
}
```

### Load Tests
```csharp
// Test rate limiting under load
[Fact]
public async Task Should_Coordinate_Rate_Limits_Across_Multiple_Instances()
{
    // Arrange - start 3 web app instances + 2 MCP servers
    // Act - each instance makes 100 API calls
    // Assert - total calls respect rate limit (500 req/min)
}
```

---

## Conclusion

### Summary of Recommendations

**1. CRITICAL: Fix Existing Integration Code FIRST (Phase 0)**
- Replace `new HttpClient()` with `IHttpClientFactory`
- Eliminate sync-over-async patterns (`.Result`, `.Wait()`)
- Implement Polly resilience policies (retry, circuit breaker, timeout)
- Add rate limiting handling (HTTP 429, Retry-After headers)

**Estimated Effort:** 1 week (5-7 days)
**Risk if Skipped:** HIGH - Production failures, socket exhaustion, deadlocks

**2. YES: Reuse Existing Integration Code in MCP Servers**
- After Phase 0 fixes, existing code is suitable for reuse
- Wrap in shared resilience service
- Add MCP-specific logging and error handling

**3. Shared Resilience Pipeline**
- Single source of truth for Polly policies
- Consistent retry/circuit breaker behavior across web app + MCP
- Centralized monitoring

**4. Distributed Rate Limiter (Redis-backed)**
- Coordinate API usage across all processes
- Prevent exceeding QuickBooks/Bill.com rate limits
- Real-time usage monitoring

**5. Multi-Level Fallback Strategy**
- Retry → Circuit Breaker → Fallback (cached data or queue)
- Graceful degradation when APIs unavailable
- User notifications for delayed operations

### Success Criteria

**Before proceeding with MCP server development:**
- ✅ Zero `new HttpClient()` instances in codebase
- ✅ Zero `.Result` or `.Wait()` calls in async methods
- ✅ Polly policies registered for all external API clients
- ✅ Rate limiting tested and verified
- ✅ Circuit breaker tested (manual failures + recovery)
- ✅ Comprehensive monitoring dashboard operational

**After MCP server deployment:**
- ✅ Integration success rate >99% (excluding permanent failures)
- ✅ Circuit breaker open duration <5 minutes per incident
- ✅ Retry success rate >80%
- ✅ Zero rate limit violations
- ✅ MCP server fallback tested and working

---

## Next Steps

**Immediate Actions (Next 48 Hours):**
1. Review this document with team
2. Prioritize Phase 0 fixes (critical)
3. Create tasks in project management system
4. Assign developers to HttpClientFactory refactoring

**Week 1: Phase 0 Implementation**
1. Refactor QuickbookRepository.cs
2. Refactor BillDotComRepository.cs
3. Implement Polly policies in Startup.cs
4. Test retry and circuit breaker behavior

**Week 2: Integration Abstraction**
1. Create shared resilience service
2. Implement distributed rate limiter
3. Add monitoring dashboard
4. Load testing

**Week 3+: MCP Server Development**
1. Build custom .NET MCP servers
2. Implement MCP tools
3. Add fallback mechanisms
4. Comprehensive testing

---

**Document Version:** 1.0
**Last Updated:** 2025-11-17
**Author:** API Resilience Specialist Agent
**Review Status:** AWAITING TEAM REVIEW

**Related Documents:**
- `.claude/agents/api-resilience-specialist.md` - Agent expertise documentation
- `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` - .NET 6 migration plan
- Future: `docs/plans/active/POLLY_RESILIENCE_IMPLEMENTATION.md` - Detailed implementation guide
