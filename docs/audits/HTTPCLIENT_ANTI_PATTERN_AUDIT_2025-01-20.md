# HttpClient Anti-Pattern Audit Report
**Date**: January 20, 2025
**Phase**: Phase 1.4.2 - .NET 6 Migration
**Auditor**: Developer A (Data & Infrastructure)
**Branch**: `developer-a/phase-1-remaining-work`

## Executive Summary

This audit identifies **68 instances** of the HttpClient anti-pattern across the codebase where `new HttpClient()` is instantiated directly instead of using `IHttpClientFactory`. This anti-pattern causes:

- **Socket Exhaustion**: Creating/disposing HttpClient instances doesn't immediately release sockets
- **DNS Changes Not Respected**: Long-lived connections don't pick up DNS updates
- **No Resilience Policies**: Missing retry, circuit breaker, and timeout policies
- **Performance Degradation**: Overhead of creating new instances per request

### Critical Findings

1. **BillDotComRepository.cs**: 56 instances despite having `IBillDotComHttpClient` service available
2. **Security Issue**: Hardcoded API key in `JobTicketRepo.cs:18096`
3. **Missing Resilience**: QuickBooks OAuth and file download operations lack Polly policies

---

## Detailed Audit Results

### 1. Rogue.Web Project (4 instances)

| File | Line | Context | Severity | Notes |
|------|------|---------|----------|-------|
| `Helpers\ApiHelper.cs` | 165 | Custom SSL handler for API calls | Medium | One-off usage, but should use IHttpClientFactory |
| `Controllers\UserController.cs` | 303 | User Add action | Low | Appears unused, ApiHelper used instead |
| `Controllers\PurchaseOrderController.cs` | 3380 | File existence check (HEAD request) | Medium | Simple utility, good candidate for refactoring |
| `Startup.cs` | 80-91 | Direct HttpClient registration | Low | Already using DI pattern, but not IHttpClientFactory |

**Code Example (ApiHelper.cs:165)**:
```csharp
var httpClientHandler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};

using var client = new HttpClient(httpClientHandler)
{
    Timeout = TimeSpan.FromMinutes(30)
};
```

---

### 2. Rogue.API Project (62 instances)

#### 2.1 BillDotComRepository.cs (56 instances) - CRITICAL

**Lines with Anti-Pattern**:
- OAuth/Session: 221, 280, 9095, 9153
- Vendor Sync: 352, 585, 776, 960, 3853, 7180, 7334
- User Sync: 1148, 1335, 1517
- Payment Terms: 1735, 1950, 2141
- Locations: 2396, 2672, 2889
- Chart of Accounts: 3209, 6697, 6946, 8555, 8638, 8691, 8760, 8812, 8889, 8941
- Accounting Class: 7385, 9229
- Bills: 3489, 3789, 4020, 4125, 4255, 4479, 4694, 4889, 5169, 5431, 5526, 5895, 6239, 6312, 7726, 7917
- Attachments: 8014, 8131, 8201, 8290, 8355, 8455, 8508
- Bill Pay: Additional instances throughout

**Impact**:
- **CRITICAL** - Even though we have `IBillDotComHttpClient` service with Polly resilience policies (retry, circuit breaker, timeout), this repository is NOT using it!
- All Bill.com API calls lack resilience policies
- Potential socket exhaustion during bulk sync operations

**Code Example (BillDotComRepository.cs:221)**:
```csharp
var billDotComSetting = GetBillDotComSettings();
using (HttpClient client = new HttpClient())
{
    // Setting headers
    client.DefaultRequestHeaders.Add("accept", "application/json");
    client.DefaultRequestHeaders.Add("Content-Type", "application/x-www-form-urlencoded");

    var payload = new Dictionary<string, string>
    {
        { "userName", billDotComSetting.UserName },
        { "password", billDotComSetting.Password },
        // ... more payload
    };

    var content = new FormUrlEncodedContent(payload);
    var response = await client.PostAsync(url, content);
}
```

**Available Service Not Being Used**:
```csharp
// Rogue.API\Services\IBillDotComHttpClient.cs
public interface IBillDotComHttpClient
{
    Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default);
}

// Already registered in Program.cs with Polly policies!
builder.Services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>(client =>
{
    var baseUrl = builder.Configuration["BillDotCom:BaseUrl"] ?? "https://api.bill.com/api/v2/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(ResiliencePolicies.GetCombinedPolicyWithSerilog("Bill.com"))
.SetHandlerLifetime(TimeSpan.FromMinutes(5));
```

#### 2.2 QuickbookRepository.cs (3 instances)

| Line | Context | Severity | Notes |
|------|---------|----------|-------|
| 188 | OAuth token refresh | High | Should use IHttpClientFactory with retry policy |
| 8055 | Download attachment from QuickBooks | Medium | File download, needs timeout policy |
| 11256 | OAuth token refresh (duplicate) | High | Same as line 188 |

**Code Example (QuickbookRepository.cs:188)**:
```csharp
var qbSetting = GetQuickbookSettings();
using (var client = new HttpClient())
{
    using (var request = new HttpRequestMessage(HttpMethod.Post, qbSetting.BaseAuthURL))
    {
        var authenticationString = $"{qbSetting.ClientID}:{qbSetting.ClientSecret}";
        var base64EncodedAuthenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(authenticationString));

        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "grant_type", "refresh_token" },
            { "refresh_token", refreshToken }
        });

        var response = await client.SendAsync(request);
    }
}
```

#### 2.3 JobTicketRepo.cs (1 instance) - SECURITY ISSUE

| Line | Context | Severity | Notes |
|------|---------|----------|-------|
| 18094 | External AI/GPT-3 API call | **CRITICAL** | **HARDCODED API KEY in line 18096!** |

**Code Example (JobTicketRepo.cs:18094-18097)**:
```csharp
using (var client = new HttpClient())
{
    string apiKey = "5SncW95H6z1DXkRrmmf0wGbCeBNot4DSQsYrz9f7";  // ⚠️ SECURITY ISSUE!
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    // ... API call
}
```

**Security Concerns**:
- API key committed to source control
- No key rotation capability
- Violates OWASP security best practices

#### 2.4 EmailHelper.cs (1 instance)

| Line | Context | Severity | Notes |
|------|---------|----------|-------|
| 369 | Microsoft Graph OAuth token acquisition | Medium | Should use IHttpClientFactory |

**Code Example**:
```csharp
string tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";
var client = new HttpClient();

var content = new FormUrlEncodedContent(new Dictionary<string, string>
{
    { "client_id", clientId },
    { "client_secret", clientSecret },
    // ... more OAuth parameters
});

var response = await client.PostAsync(tokenEndpoint, content);
```

#### 2.5 SaveDoc.cs (1 instance)

| Line | Context | Severity | Notes |
|------|---------|----------|-------|
| 251 | File download from URL | Medium | Custom handler for compression, needs proper DI |

**Code Example**:
```csharp
using var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All };
using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
using var response = client.GetAsync(url).GetAwaiter().GetResult();  // ⚠️ Blocking async call
response.EnsureSuccessStatusCode();
```

---

### 3. Rogue.Common Project (1 instance)

| File | Line | Context | Severity | Notes |
|------|------|---------|----------|-------|
| `Helper\CommonMethods.cs` | 192 | Download image from URL | Medium | Should use IHttpClientFactory |

**Code Example**:
```csharp
var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
};
var httClient = new HttpClient(handler);
var imageBytes = await httClient.GetByteArrayAsync(imageUrl);
```

---

## Remediation Plan

### Phase 1: Critical Fixes (Priority 1)

#### 1.1 BillDotComRepository - Migrate to IBillDotComHttpClient
**Effort**: 16 hours
**Files**: `Rogue.API\Repository\BillDotComRepository.cs`

**Steps**:
1. Inject `IBillDotComHttpClient` into `BillDotComRepository` constructor
2. Replace all 56 instances of `new HttpClient()` with `_billDotComHttpClient` service calls
3. Update method signatures to use `HttpRequestMessage` pattern
4. Test all Bill.com sync operations (vendor, bills, payments, etc.)
5. Verify Polly resilience policies are applied

**Before**:
```csharp
public class BillDotComRepository : IBillDotComRepository
{
    private readonly RogueDbContext _context;
    private readonly IConfiguration _configuration;

    public BillDotComRepository(RogueDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<ApiResponseModel> LoginToBillDotComV3()
    {
        using (HttpClient client = new HttpClient())  // ❌ Anti-pattern
        {
            // ... login logic
        }
    }
}
```

**After**:
```csharp
public class BillDotComRepository : IBillDotComRepository
{
    private readonly RogueDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IBillDotComHttpClient _billDotComHttpClient;  // ✅ Injected service

    public BillDotComRepository(
        RogueDbContext context,
        IConfiguration configuration,
        IBillDotComHttpClient billDotComHttpClient)
    {
        _context = context;
        _configuration = configuration;
        _billDotComHttpClient = billDotComHttpClient;
    }

    public async Task<ApiResponseModel> LoginToBillDotComV3()
    {
        var content = new FormUrlEncodedContent(/* payload */);
        var response = await _billDotComHttpClient.PostAsync(url, content);  // ✅ With Polly policies
        // ... process response
    }
}
```

#### 1.2 Remove Hardcoded API Key - JobTicketRepo.cs
**Effort**: 2 hours
**Files**: `Rogue.API\Repository\JobTicketRepo.cs`

**Steps**:
1. Move API key to `appsettings.json` or Azure Key Vault
2. Inject `IConfiguration` to read API key
3. Create typed HttpClient service for external AI API (if needed)
4. Update `.gitignore` to exclude secrets
5. Rotate API key immediately after fix

**Implementation**:
```csharp
// appsettings.json
{
  "ExternalServices": {
    "AiApiKey": ""  // To be filled from environment variable or Key Vault
  }
}

// JobTicketRepo.cs
private readonly IConfiguration _configuration;

public async Task ProcessAiRequest()
{
    var apiKey = _configuration["ExternalServices:AiApiKey"];
    using var client = _httpClientFactory.CreateClient();  // ✅ Use IHttpClientFactory
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
}
```

### Phase 2: High Priority Fixes (Priority 2)

#### 2.1 QuickbookRepository - Create IQuickBooksHttpClient Service
**Effort**: 8 hours
**Files**:
- New: `Rogue.API\Services\IQuickBooksHttpClient.cs` (already exists!)
- Update: `Rogue.API\Repository\QuickbookRepository.cs`

**Note**: `IQuickBooksHttpClient` already exists! Just need to use it in the repository.

**Steps**:
1. Inject `IQuickBooksHttpClient` into `QuickbookRepository`
2. Replace 3 instances of `new HttpClient()` with typed client
3. Add Polly retry policy for OAuth token refresh (transient failures)
4. Add timeout policy for file downloads
5. Test QuickBooks integration end-to-end

#### 2.2 EmailHelper - Create ISendGridHttpClient Service
**Effort**: 4 hours
**Files**:
- Existing: `Rogue.API\Services\ISendGridHttpClient.cs` (already exists!)
- Update: `Rogue.API\Helpers\EmailHelper.cs`

**Note**: `ISendGridHttpClient` already exists for SendGrid, but Microsoft Graph OAuth needs separate client.

**Recommendation**: Create `IMicrosoftGraphHttpClient` service for Graph API calls.

### Phase 3: Medium Priority Fixes (Priority 3)

#### 3.1 Web Controllers and Helpers
**Effort**: 4 hours
**Files**:
- `Rogue.Web\Helpers\ApiHelper.cs`
- `Rogue.Web\Controllers\PurchaseOrderController.cs`
- `Rogue.Web\Controllers\UserController.cs`

**Steps**:
1. Register named HttpClient for internal API calls: `services.AddHttpClient("InternalApi")`
2. Inject `IHttpClientFactory` into controllers/helpers
3. Use `_httpClientFactory.CreateClient("InternalApi")` instead of `new HttpClient()`

#### 3.2 Utility Methods
**Effort**: 2 hours
**Files**:
- `Rogue.API\Helpers\SaveDoc.cs`
- `Rogue.Common\Helper\CommonMethods.cs`

**Steps**:
1. Inject `IHttpClientFactory` where needed
2. Create named clients for file downloads: `services.AddHttpClient("FileDownload")`
3. Configure appropriate timeouts and compression handlers

---

## Implementation Priority

| Priority | Component | Instances | Effort | Risk if Not Fixed |
|----------|-----------|-----------|--------|-------------------|
| **P1** | BillDotComRepository | 56 | 16h | Socket exhaustion, no resilience, API failures |
| **P1** | JobTicketRepo (API key) | 1 | 2h | **SECURITY BREACH** - key exposed in source control |
| **P2** | QuickbookRepository | 3 | 8h | OAuth failures, no retry logic |
| **P2** | EmailHelper | 1 | 4h | Graph API failures |
| **P3** | Web Controllers/Helpers | 4 | 4h | Minor performance impact |
| **P3** | Utility Methods | 2 | 2h | Minor performance impact |
| **Total** | | **68** | **36h** | |

---

## Testing Strategy

### Unit Tests
- Mock `IHttpClientFactory` and typed HttpClient services
- Verify all HttpClient anti-patterns replaced
- Test Polly policy behavior (retry, circuit breaker, timeout)

### Integration Tests
- Bill.com API sync operations (vendor, bills, payments)
- QuickBooks OAuth token refresh
- File download operations
- Email sending with Microsoft Graph

### Performance Tests
- Socket usage monitoring (before/after)
- Concurrent API call handling
- Resilience policy effectiveness (intentional failures)

---

## Success Criteria

- ✅ Zero instances of `new HttpClient()` in production code
- ✅ All external API calls use `IHttpClientFactory` with typed clients
- ✅ Polly resilience policies applied to all HTTP calls
- ✅ No hardcoded secrets in codebase
- ✅ Build succeeds with 0 errors
- ✅ All integration tests pass
- ✅ Socket exhaustion issue resolved (verified via monitoring)

---

## References

- [Microsoft: IHttpClientFactory Best Practices](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests)
- [Polly Resilience Policies](https://github.com/App-vNext/Polly)
- [OWASP: Secrets Management](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- Internal: `docs\development\POLLY_RESILIENCE_IMPLEMENTATION.md`
- Internal: `Rogue.API\Policies\ResiliencePolicies.cs`

---

## Appendix: Complete Instance List

### Rogue.Web (4 instances)
1. `Helpers\ApiHelper.cs:165`
2. `Controllers\UserController.cs:303`
3. `Controllers\PurchaseOrderController.cs:3380`
4. `Startup.cs:80-91`

### Rogue.API (62 instances)
**BillDotComRepository.cs (56)**:
221, 280, 352, 585, 776, 960, 1148, 1335, 1517, 1735, 1950, 2141, 2396, 2672, 2889, 3209, 3489, 3789, 3853, 4020, 4125, 4255, 4479, 4694, 4889, 5169, 5431, 5526, 5895, 6239, 6312, 6697, 6946, 7180, 7334, 7385, 7726, 7917, 8014, 8131, 8201, 8290, 8355, 8455, 8508, 8555, 8638, 8691, 8760, 8812, 8889, 8941, 9095, 9153, 9229

**QuickbookRepository.cs (3)**:
188, 8055, 11256

**JobTicketRepo.cs (1)**:
18094 (**SECURITY ISSUE**: hardcoded API key at line 18096)

**EmailHelper.cs (1)**:
369

**SaveDoc.cs (1)**:
251

### Rogue.Common (1 instance)
1. `Helper\CommonMethods.cs:192`

---

**End of Report**
