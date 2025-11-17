# Polly Resilience Usage Examples

**Date:** 2025-11-17
**Phase:** 1.2 - Hangfire Re-enablement

---

## Quick Start

The resilient HttpClients are automatically configured with Polly policies. Simply inject and use them:

### Example 1: Bill.com Integration

```csharp
public class BillDotComRepository : IBillDotComRepository
{
    private readonly IBillDotComHttpClient _httpClient;
    private readonly ILogger<BillDotComRepository> _logger;

    public BillDotComRepository(IBillDotComHttpClient httpClient, ILogger<BillDotComRepository> logger)
    {
        _httpClient = httpClient; // Automatically has retry, circuit breaker, timeout, fallback
        _logger = logger;
    }

    public async Task<PurchaseOrder> SubmitPurchaseOrderAsync(PurchaseOrder po, CancellationToken cancellationToken = default)
    {
        try
        {
            // Add idempotency key for safe retries
            var idempotencyKey = $"po-{po.PurchaseOrderId}-{DateTime.UtcNow:yyyyMMddHHmmss}";

            var request = new HttpRequestMessage(HttpMethod.Post, "purchaseorder")
            {
                Headers = { { "Idempotency-Key", idempotencyKey } },
                Content = new StringContent(JsonSerializer.Serialize(po), Encoding.UTF8, "application/json")
            };

            // Send request - Polly automatically handles retries, circuit breaker, timeout
            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var submittedPo = JsonSerializer.Deserialize<PurchaseOrder>(content);

                _logger.LogInformation("Purchase order {POId} submitted successfully", po.PurchaseOrderId);
                return submittedPo;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Bill.com submission failed. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorContent);

                throw new BillComException($"Failed to submit purchase order: {response.StatusCode}");
            }
        }
        catch (BrokenCircuitException ex)
        {
            _logger.LogError(ex, "Circuit breaker is OPEN. Bill.com integration unavailable.");
            throw new IntegrationUnavailableException("Bill.com service temporarily unavailable", ex);
        }
        catch (TimeoutRejectedException ex)
        {
            _logger.LogError(ex, "Request to Bill.com timed out");
            throw new IntegrationTimeoutException("Bill.com request timed out", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request to Bill.com failed");
            throw new IntegrationException("Bill.com request failed", ex);
        }
    }
}
```

### Example 2: QuickBooks Integration

```csharp
public class QuickbookRepository : IQuickbookRepository
{
    private readonly IQuickBooksHttpClient _httpClient;
    private readonly ILogger<QuickbookRepository> _logger;

    public QuickbookRepository(IQuickBooksHttpClient httpClient, ILogger<QuickbookRepository> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Invoice> SyncInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        try
        {
            // Add OAuth2 token
            var accessToken = await GetAccessTokenAsync(cancellationToken);
            var request = new HttpRequestMessage(HttpMethod.Post, $"company/{companyId}/invoice")
            {
                Headers =
                {
                    { "Authorization", $"Bearer {accessToken}" },
                    { "Idempotency-Key", $"invoice-{invoice.InvoiceId}-{DateTime.UtcNow:yyyyMMdd}" }
                },
                Content = new StringContent(JsonSerializer.Serialize(invoice), Encoding.UTF8, "application/json")
            };

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                return JsonSerializer.Deserialize<Invoice>(content);
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                // Refresh token and retry once
                _logger.LogWarning("QuickBooks OAuth token expired. Refreshing...");
                await RefreshAccessTokenAsync(cancellationToken);

                // Retry once with new token
                return await SyncInvoiceAsync(invoice, cancellationToken);
            }
            else
            {
                throw new QuickBooksException($"Failed to sync invoice: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "QuickBooks integration error");
            throw;
        }
    }
}
```

### Example 3: SendGrid Email

```csharp
public class EmailHelper : IEmailHelper
{
    private readonly ISendGridHttpClient _httpClient;
    private readonly ILogger<EmailHelper> _logger;

    public EmailHelper(ISendGridHttpClient httpClient, ILogger<EmailHelper> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        try
        {
            var message = new
            {
                personalizations = new[]
                {
                    new { to = new[] { new { email = to } } }
                },
                from = new { email = "noreply@solomanager.com", name = "SoloManager" },
                subject = subject,
                content = new[]
                {
                    new { type = "text/html", value = body }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "mail/send")
            {
                Headers = { { "Authorization", $"Bearer {_apiKey}" } },
                Content = new StringContent(JsonSerializer.Serialize(message), Encoding.UTF8, "application/json")
            };

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email sent successfully to {To}", to);
                return true;
            }
            else
            {
                _logger.LogWarning("SendGrid failed to send email. Status: {StatusCode}", response.StatusCode);
                return false; // Polly fallback already logged the error
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email sending error");
            return false;
        }
    }
}
```

---

## Manual Testing

### Test Retry on 503 Error

```bash
# Use Fiddler/Postman to simulate 503 Service Unavailable
# Expected behavior:
#  - Retry 1/3 after 2000ms (2^1 + jitter)
#  - Retry 2/3 after 4000ms (2^2 + jitter)
#  - Retry 3/3 after 8000ms (2^3 + jitter)
#  - Total time: ~14 seconds

# Check logs:
# [WARN] Bill.com - Retry 1/3 after 2123ms. Status: ServiceUnavailable
# [WARN] Bill.com - Retry 2/3 after 4567ms. Status: ServiceUnavailable
# [WARN] Bill.com - Retry 3/3 after 8901ms. Status: ServiceUnavailable
# [ERROR] Bill.com - All retries exhausted
```

### Test Circuit Breaker Opens After 5 Failures

```bash
# Simulate 5 consecutive 500 errors
# Expected behavior:
#  - First 5 requests: Retry 3 times each (15 total attempts)
#  - 6th request: Circuit breaker opens, request fails immediately
#  - Next 60 seconds: All requests fail immediately (circuit is open)
#  - After 60 seconds: Circuit half-opens, allows 1 test request
#  - If test succeeds: Circuit closes, normal operation resumes

# Check logs:
# [ERROR] Bill.com - Circuit breaker OPENED for 60s. Status: InternalServerError
# [WARN] Bill.com - Request blocked by circuit breaker (circuit is open)
# [INFO] Bill.com - Circuit breaker HALF-OPEN (testing if service recovered)
# [INFO] Bill.com - Circuit breaker RESET (service recovered)
```

### Test Timeout After 30 Seconds

```bash
# Simulate slow API response (>30 seconds)
# Expected behavior:
#  - Request timeout after 30 seconds
#  - Retry 3 times (each times out after 30s)
#  - Total time: ~90 seconds

# Check logs:
# [WARN] Bill.com - Request TIMEOUT after 30s
# [WARN] Bill.com - Retry 1/3 after 2000ms
# [WARN] Bill.com - Request TIMEOUT after 30s
# [WARN] Bill.com - Retry 2/3 after 4000ms
# [WARN] Bill.com - Request TIMEOUT after 30s
# [ERROR] Bill.com - All retries exhausted
```

### Test Rate Limiting (429 Too Many Requests)

```bash
# Simulate 429 Too Many Requests with Retry-After: 60
# Expected behavior:
#  - Retry after 60 seconds (not exponential backoff)
#  - Check for Retry-After header in response

# Check logs:
# [WARN] Bill.com - Rate limited. Retrying after 60s (from Retry-After header)
# [WARN] Bill.com - Retry 1/3 after 60000ms
```

---

## Migrating Legacy Code

### Before (Vulnerable to Failures)

```csharp
// PROBLEM: No retry, no circuit breaker, no timeout handling, socket exhaustion risk
public async Task<PurchaseOrder> SubmitPurchaseOrderAsync(PurchaseOrder po)
{
    using (HttpClient client = new HttpClient()) // BAD: Creates new HttpClient each time
    {
        client.BaseAddress = new Uri("https://api.bill.com/api/v2/");

        var request = new HttpRequestMessage(HttpMethod.Post, "purchaseorder")
        {
            Content = new StringContent(JsonSerializer.Serialize(po), Encoding.UTF8, "application/json")
        };

        var response = await client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Failed: {response.StatusCode}"); // No retry, immediate failure
        }

        return await response.Content.ReadAsAsync<PurchaseOrder>();
    }
}
```

### After (Resilient)

```csharp
// SOLUTION: Automatic retry, circuit breaker, timeout, proper HttpClient lifecycle
public class BillDotComRepository : IBillDotComRepository
{
    private readonly IBillDotComHttpClient _httpClient; // Injected, reused, resilient
    private readonly ILogger<BillDotComRepository> _logger;

    public BillDotComRepository(IBillDotComHttpClient httpClient, ILogger<BillDotComRepository> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PurchaseOrder> SubmitPurchaseOrderAsync(PurchaseOrder po, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "purchaseorder")
        {
            Headers = { { "Idempotency-Key", $"po-{po.PurchaseOrderId}-{DateTime.UtcNow:yyyyMMddHHmmss}" } },
            Content = new StringContent(JsonSerializer.Serialize(po), Encoding.UTF8, "application/json")
        };

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Polly already retried 3 times, circuit breaker checked, timeout applied
            throw new BillComException($"Failed: {response.StatusCode}");
        }

        return await response.Content.ReadAsAsync<PurchaseOrder>();
    }
}
```

---

## Configuration (appsettings.json)

Add base URLs for external APIs:

```json
{
  "BillDotCom": {
    "BaseUrl": "https://api.bill.com/api/v2/",
    "ApiKey": "<your-api-key>"
  },
  "QuickBooks": {
    "BaseUrl": "https://quickbooks.api.intuit.com/v3/",
    "ClientId": "<your-client-id>",
    "ClientSecret": "<your-client-secret>"
  },
  "SendGrid": {
    "BaseUrl": "https://api.sendgrid.com/v3/",
    "ApiKey": "<your-api-key>"
  }
}
```

---

## Summary

**What you get automatically:**
- ✅ Retry with exponential backoff (3 attempts)
- ✅ Circuit breaker (opens after 5 failures)
- ✅ Timeout (30 seconds for Bill.com/QuickBooks, 10 seconds for SendGrid)
- ✅ Fallback (503 Service Unavailable response)
- ✅ Socket exhaustion prevention (HttpClientFactory with handler rotation)
- ✅ Structured logging for all resilience events

**What you need to do:**
- ✅ Inject typed HttpClient (`IBillDotComHttpClient`, `IQuickBooksHttpClient`, `ISendGridHttpClient`)
- ✅ Add idempotency keys for POST/PUT requests
- ✅ Handle specific exceptions (`BrokenCircuitException`, `TimeoutRejectedException`)
- ✅ Log success/failure for business monitoring

**What you DON'T need to do:**
- ❌ Manually implement retry logic
- ❌ Check for transient errors (Polly does it)
- ❌ Worry about socket exhaustion (HttpClientFactory handles it)
- ❌ Implement circuit breaker state machine (Polly manages it)

