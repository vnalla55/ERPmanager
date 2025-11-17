# Bill.com API 404 Error Analysis

**Date:** 2025-11-15
**Status:** Diagnosis Complete - Ready for Implementation
**Priority:** HIGH - Revenue-Critical Integration

---

## Executive Summary

The Bill.com integration is experiencing 404 errors due to **inconsistent API version usage** and **incorrect base URLs**. The codebase mixes V2 and V3 API endpoints while using outdated base URL patterns.

### Root Causes Identified

1. **Incorrect Base URL Format** - Using old V2 URL patterns for V3 endpoints
2. **Mixed API Versions** - Code alternates between V2 and V3 endpoints without proper migration
3. **Authentication Flow Issues** - Session management not aligned with V3 requirements
4. **No Error Resilience** - Missing retry logic, circuit breakers, and proper error handling

---

## Current Implementation Issues

### 1. Base URL Mismatch (PRIMARY CAUSE OF 404s)

**Current Configuration (INCORRECT):**
```csharp
// Line 138-141 in BillDotComRepository.cs
billDotComSettingModel.BaseApiUrlSandBox = "https://api-sandbox.bill.com/api/v2/";
billDotComSettingModel.BaseApiUrlProduction = "https://api.bill.com/api/v2/";
billDotComSettingModel.BaseApiUrlSandBoxV3 = "https://api-sandbox.bill.com/api/";
billDotComSettingModel.BaseApiUrlProductionV3 = "https://api.bill.com/api/";
```

**Correct V3 URLs (from official documentation):**
```
Sandbox:    https://gateway.stage.bill.com/connect/v3/
Production: https://gateway.bill.com/connect/v3/
```

### 2. Mixed Endpoint Versions

**V2 Endpoints Still in Use:**
```csharp
// Lines 597-598, 630-631, 972-973, etc.
url = bcSetting.AppEnvironment == "Sandbox"
    ? $"{bcSetting.BaseApiUrlSandBox}List/User.json"  // V2 pattern
    : $"{bcSetting.BaseApiUrlProduction}List/User.json";
```

**V3 Endpoints Using Wrong Base URL:**
```csharp
// Lines 358-359 - V3 endpoint with V2 base URL
url = bcSetting.AppEnvironment == "Sandbox"
    ? $"{bcSetting.BaseApiUrlSandBox}/v3/vendors?sort=createdTime:desc&max={maxRecord}"
    : $"{bcSetting.BaseApiUrlProduction}/v3/vendors?sort=createdTime:desc&max={maxRecord}";
```

This creates URLs like:
```
https://api-sandbox.bill.com/api/v2//v3/vendors  ❌ (Double path, 404 error)
```

Should be:
```
https://gateway.stage.bill.com/connect/v3/vendors  ✅
```

### 3. Authentication Implementation Issues

**Current Login (V3) - Lines 266-293:**
```csharp
public async Task<ApiResponseModel> LoginToBillDotComV3()
{
    var url = billDotComSetting.AppEnvironment == "Sandbox"
        ? billDotComSetting.BaseApiUrlSandBoxV3 + "/v3/login"  // Incorrect
        : billDotComSetting.BaseApiUrlProductionV3 + "/v3/login";
}
```

**Issues:**
- Appending `/v3/login` to base URL that may already have path fragments
- Session expiration after 35 minutes not handled with refresh logic
- No validation of sessionId before making API calls

### 4. Endpoint Mapping Analysis

| Endpoint Category | Current Implementation | Status | Line Numbers |
|------------------|----------------------|--------|-------------|
| **Vendors** | Mixed V2/V3 | ⚠️ PARTIAL | 358-368 (V3), 597-631 (V2) |
| **Payment Terms** | V2 Only | ❌ OUTDATED | 972-1005 |
| **Locations** | V2 Only | ❌ OUTDATED | 1530-1563 |
| **Chart of Accounts** | V2 Only | ❌ OUTDATED | 2154-2187 |
| **Bills** | V2 Only | ❌ OUTDATED | Multiple |
| **Bill Attachments** | V3 | ✅ CORRECT | 7920-8010 |
| **Documents** | V3 | ✅ CORRECT | 8451-8506 |
| **Session Check** | V3 | ✅ CORRECT | 9150-9151 |

**Pattern Detected:** Only recently touched code (attachments, documents) uses V3 correctly. Core sync operations still use V2.

---

## Database Configuration Analysis

### Settings Table (Expected Values)

Based on code analysis, these database settings control Bill.com integration:

```sql
-- Configuration settings that need validation
SELECT SettingOption, Value
FROM Setting
WHERE SettingOption LIKE 'BDC%'
ORDER BY SettingOption;
```

**Expected Settings:**
- `BDCEnvironment` - "Sandbox" or "Production"
- `BDCUsername` - Bill.com account username
- `BDCPassword` - Bill.com account password
- `BDCOrganizationId` - Organization identifier
- `BDCDeveloperKey` - API developer key
- `BDCBaseUrlSandbox` - ❌ Should be `https://gateway.stage.bill.com/connect/v3/`
- `BDCBaseUrlProduction` - ❌ Should be `https://gateway.bill.com/connect/v3/`
- `BDCBaseUrlSandboxV3` - ❌ DUPLICATE (remove after migration)
- `BDCBaseUrlProductionV3` - ❌ DUPLICATE (remove after migration)
- `BDCSessionId` - Current session ID (expires every 35 minutes)

### Sync Enable Flags

```sql
-- Feature flags controlling which entities sync to Bill.com
SELECT SettingOption, Value
FROM Setting
WHERE SettingOption LIKE 'Sync%BDC%' OR SettingOption LIKE '%Bill%'
ORDER BY SettingOption;
```

**Feature Flags:**
- `SyncSoloToBDCBill` - Enable bill sync
- `SyncSoloToBDCBillAttachements` - Enable attachment sync
- `SyncSoloToBDCPaymentTerms` - Enable payment terms sync
- `SyncSoloToBDCLocation` - Enable location sync
- `SyncSoloToBDCItemClass` - Enable accounting class sync
- `SyncSoloToBDCGlCode` - Enable chart of accounts sync
- `SyncSoloToBDCBillNotes` - Enable bill notes sync
- `SyncSoloToBDCCustomer` - Enable customer sync
- `SyncSoloToVendors` - Enable vendor sync
- `SyncVendorPaymentBill` - Enable vendor payment sync
- `SyncBillDotComPeriodicallyEnable` - Enable periodic background sync (appsettings.json)

---

## Bill.com V3 API Reference

### Official Documentation
- **Base URL Sandbox:** `https://gateway.stage.bill.com/connect/v3/`
- **Base URL Production:** `https://gateway.bill.com/connect/v3/`
- **Authentication:** Session-based with 35-minute expiration
- **Headers Required:** `devKey`, `sessionId`

### V3 Endpoints (from official docs)

#### Authentication
```
POST /v3/login
Body: { "username", "password", "organizationId", "devKey" }
Response: { "sessionId", ...session details }
```

#### Vendors
```
GET  /v3/vendors?sort=createdTime:desc&max=100          # List vendors
POST /v3/vendors                                         # Create vendor
GET  /v3/vendors/{vendorId}                             # Get vendor details
PATCH /v3/vendors/{vendorId}                            # Update vendor
POST /v3/vendors/{vendorId}/archive                     # Archive vendor
POST /v3/vendors/{vendorId}/restore                     # Restore vendor
```

#### Vendor Bank Accounts
```
GET  /v3/vendor-bank-accounts
POST /v3/vendor-bank-accounts
```

### Session Management
```
GET  /v3/login/session                                  # Validate session
POST /v3/logout                                         # End session
```

**Session Expiration:** 35 minutes of inactivity
**Best Practice:** Validate session before each API call or implement token refresh

---

## Error Handling Analysis

### Current Implementation (INADEQUATE)

```csharp
// Lines 403-410 - Generic error handling
else
{
    string errorContent = await response.Content.ReadAsStringAsync();
    res.Code = (int)HttpStatusCode.InternalServerError;
    res.Message = "Error occurred in bill.com api calling.";
    hasMoreRecords = false;
}
```

**Problems:**
- ❌ No retry logic for transient failures
- ❌ No circuit breaker to prevent cascade failures
- ❌ No specific error type handling (401, 403, 404, 429, 500)
- ❌ Error responses not logged with context
- ❌ No exponential backoff for rate limiting
- ❌ Session expiration not detected and refreshed

### Required Error Handling

**HTTP Status Codes to Handle:**

| Status | Meaning | Action Required |
|--------|---------|----------------|
| 400 | Bad Request | Log request payload, validate input schema |
| 401 | Unauthorized | Refresh session, re-authenticate |
| 403 | Forbidden | Check permissions, alert admin |
| 404 | Not Found | ⚠️ **CURRENT ISSUE** - Fix endpoint URLs |
| 429 | Rate Limited | Exponential backoff, respect retry-after header |
| 500 | Server Error | Retry with backoff (max 3 attempts) |
| 503 | Service Unavailable | Circuit breaker activation, retry later |

---

## Migration Impact Assessment

### Endpoints Requiring Updates (15+ methods)

**High Priority (Sync Operations):**
1. `SyncBillDotComVendor()` - Lines 329-423 (PARTIAL - uses V3 incorrectly)
2. `PeriodicSyncBillDotComUsersAdd()` - Lines 559-552 (V2)
3. `PeriodicSyncBillDotComUsersUpdate()` - Lines 744-747 (V2)
4. `SyncBillDotComPaymentTerms()` - Lines 941-935 (V2)
5. `PeriodicSyncBillDotComPaymentTermsAdd()` - Lines 1113-1116 (V2)
6. `PeriodicSyncBillDotComPaymentTermsUpdate()` - Lines 1302-1305 (V2)
7. `SyncBillDotComLocations()` - Lines 1486-1490 (V2)
8. `PeriodicSyncBillDotComLocationsAdd()` - Lines 1689-1692 (V2)
9. `PeriodicSyncBillDotComLocationsUpdate()` - Lines 1909-1912 (V2)
10. `SyncBillDotComChartOfAccounts()` - Lines 2111-2114 (V2)
11. `PeriodicSyncBillComChartOfAccountsAdd()` - Lines 2356-2359 (V2)
12. `PeriodicSyncBillComChartOfAccountsUpdate()` - Lines 2632-2635 (V2)
13. `SyncBillDotComBills()` - Multiple occurrences (V2)
14. `SyncBillDotComBillPay()` - Multiple occurrences (V2)
15. `SyncBillDotComAccountingClass()` - Multiple occurrences (V2)

**Medium Priority (CRUD Operations):**
- `VendorsSaveBillCom()` - Vendor create/update
- `CreateOrUpdateBillSoloToBilCom()` - Bill management
- `GLCodesSaveBillCom()` - Chart of accounts
- `ItemClassesSaveBillCom()` - Accounting classes
- `LocationsSaveBillCom()` - Location management
- `PaymentTermsSaveBillCom()` - Payment terms

**Already V3 (Keep):**
- `CreateOrUpdateAttachementSoloToBillCom()` - Lines 7996-8045 ✅
- `GetBillComApiSessionDetail()` - Lines 9139-9165 ✅

---

## Recommended Fix Strategy

### Phase 1: Base URL Configuration (IMMEDIATE - 1 hour)

**Update Database Settings:**
```sql
-- Update base URLs to correct V3 endpoints
UPDATE Setting
SET Value = 'https://gateway.stage.bill.com/connect/v3/'
WHERE SettingOption = 'BDCBaseUrlSandbox';

UPDATE Setting
SET Value = 'https://gateway.bill.com/connect/v3/'
WHERE SettingOption = 'BDCBaseUrlProduction';

-- Remove duplicate V3 settings (legacy)
UPDATE Setting
SET Value = NULL
WHERE SettingOption IN ('BDCBaseUrlSandboxV3', 'BDCBaseUrlProductionV3');
```

**Update Code to Use Single Base URL:**
```csharp
// Simplify to single base URL property
billDotComSettingModel.BaseApiUrl = setting
    .FirstOrDefault(x => x.SettingOption ==
        (billDotComSettingModel.AppEnvironment == "Sandbox"
            ? "BDCBaseUrlSandbox"
            : "BDCBaseUrlProduction"))?.Value;
```

### Phase 2: Authentication Refresh (2 hours)

**Implement Session Validation:**
```csharp
private async Task<bool> ValidateAndRefreshSession()
{
    var sessionDetail = await GetBillComApiSessionDetail(bcSetting, bcSetting.SessionId);

    if (sessionDetail.response_status != 0 || IsSessionExpired(sessionDetail))
    {
        // Re-authenticate
        var loginResult = await LoginToBillDotComV3();
        return loginResult.Code == 200;
    }

    return true;
}
```

**Pre-Request Session Check:**
```csharp
// Add to all API methods
await BillComSessionIdCheck(); // Already exists, ensure it's called
```

### Phase 3: Endpoint Migration (8-10 hours)

**V2 to V3 Endpoint Mapping:**

| V2 Endpoint | V3 Endpoint | Changes Required |
|------------|-------------|------------------|
| `List/User.json` | `/v3/vendors` | Different response schema, pagination |
| `List/PaymentTerm.json` | `/v3/payment-terms` | TBD (check V3 docs) |
| `List/Location.json` | `/v3/locations` | TBD |
| `List/ChartOfAccount.json` | `/v3/chart-of-accounts` | TBD |

**Migration Template:**
```csharp
// OLD (V2)
url = $"{bcSetting.BaseApiUrlSandBox}List/User.json";

// NEW (V3)
url = $"{bcSetting.BaseApiUrl}vendors?sort=createdTime:desc&max={maxRecord}";
```

### Phase 4: Resilience Patterns with Polly (4 hours)

**Install Polly:**
```bash
dotnet add Rogue.API package Polly --version 8.4.2
dotnet add Rogue.API package Polly.Extensions.Http --version 3.0.0
```

**Implement Retry Policy:**
```csharp
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

// Retry policy for transient failures
private static readonly AsyncRetryPolicy<HttpResponseMessage> RetryPolicy =
    Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .OrResult(r => (int)r.StatusCode >= 500 || r.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                _logger.LogWarning($"Bill.com API retry {retryCount} after {timespan.TotalSeconds}s. Status: {outcome.Result?.StatusCode}");
            });

// Circuit breaker to prevent cascade failures
private static readonly AsyncCircuitBreakerPolicy<HttpResponseMessage> CircuitBreakerPolicy =
    Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .OrResult(r => (int)r.StatusCode >= 500)
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5,
            durationOfBreak: TimeSpan.FromMinutes(1),
            onBreak: (outcome, duration) =>
            {
                _logger.LogError($"Bill.com API circuit breaker opened for {duration.TotalSeconds}s");
            },
            onReset: () =>
            {
                _logger.LogInformation("Bill.com API circuit breaker reset");
            });

// Combined policy
private static readonly IAsyncPolicy<HttpResponseMessage> ResiliencePolicy =
    Policy.WrapAsync(RetryPolicy, CircuitBreakerPolicy);
```

**Apply to HTTP Calls:**
```csharp
// Wrap all HttpClient calls
HttpResponseMessage response = await ResiliencePolicy.ExecuteAsync(async () =>
    await client.GetAsync(url));
```

### Phase 5: Enhanced Error Logging (2 hours)

**Structured Logging with Context:**
```csharp
catch (Exception ex)
{
    _logger.LogError(ex,
        "BillDotComRepository {Method} failed. URL: {Url}, SessionId: {SessionId}, Environment: {Environment}",
        nameof(SyncBillDotComVendor),
        url,
        bcSetting.SessionId?.Substring(0, 8) + "...",  // Partial for security
        bcSetting.AppEnvironment);

    res.Code = (int)HttpStatusCode.InternalServerError;
    res.Message = "Bill.com API integration error. Please contact support.";
    res.Data = new {
        ErrorId = Guid.NewGuid(),  // For support ticket tracking
        Timestamp = DateTime.UtcNow
    };
}
```

**API Response Logging:**
```csharp
if (!response.IsSuccessStatusCode)
{
    string errorContent = await response.Content.ReadAsStringAsync();

    _logger.LogError(
        "Bill.com API error. Status: {StatusCode}, Method: {Method}, URL: {Url}, Response: {Response}",
        response.StatusCode,
        nameof(SyncBillDotComVendor),
        url,
        errorContent);

    // Parse error response if available
    try
    {
        var errorResponse = JsonConvert.DeserializeObject<BillDotComErrorResponse>(errorContent);
        res.Message = $"Bill.com API Error: {errorResponse.Error.Message}";
    }
    catch
    {
        res.Message = $"Bill.com API Error (HTTP {(int)response.StatusCode})";
    }
}
```

---

## Testing Strategy

### 1. Unit Tests (New)

Create `Rogue.API.Tests/Repository/BillDotComRepositoryTests.cs`:

```csharp
[TestClass]
public class BillDotComRepositoryTests
{
    [TestMethod]
    public void GetBillDotComSettings_ReturnsCorrectV3BaseUrl()
    {
        // Arrange
        var mockDbContext = CreateMockDbContext();
        var repo = new BillDotComRepository(logger, mockDbContext, config, env);

        // Act
        var settings = repo.GetBillDotComSettings();

        // Assert
        Assert.AreEqual("https://gateway.stage.bill.com/connect/v3/", settings.BaseApiUrl);
    }

    [TestMethod]
    public async Task LoginToBillDotComV3_Returns200_OnSuccess()
    {
        // Test authentication flow
    }

    [TestMethod]
    public async Task SyncBillDotComVendor_Retries_OnTransientFailure()
    {
        // Test Polly retry policy
    }

    [TestMethod]
    public async Task SyncBillDotComVendor_CircuitBreaks_OnRepeatedFailures()
    {
        // Test circuit breaker
    }
}
```

### 2. Integration Tests (Sandbox)

**Test Against Bill.com Sandbox:**
```csharp
[TestClass]
[TestCategory("Integration")]
public class BillDotComIntegrationTests
{
    [TestMethod]
    public async Task Login_SandboxEnvironment_ReturnsValidSession()
    {
        // Real call to sandbox
        var result = await _repository.LoginToBillDotComV3();
        Assert.AreEqual(200, result.Code);
        Assert.IsNotNull(result.Data);
    }

    [TestMethod]
    public async Task SyncVendors_SandboxEnvironment_Returns200()
    {
        // Real vendor sync
        var result = await _repository.SyncBillDotComVendor(testUserId, "Test User");
        Assert.AreEqual(200, result.Code);
    }
}
```

### 3. Manual Testing Checklist

**Pre-Deployment Verification:**
- [ ] Verify database settings updated with correct base URLs
- [ ] Test authentication in sandbox environment
- [ ] Sync vendors from Bill.com sandbox
- [ ] Sync payment terms from Bill.com sandbox
- [ ] Sync locations from Bill.com sandbox
- [ ] Sync chart of accounts from Bill.com sandbox
- [ ] Create test bill in Bill.com sandbox
- [ ] Upload attachment to test bill
- [ ] Verify all API calls return 200 status
- [ ] Check logs for errors
- [ ] Validate data appears correctly in SoloManager database

**Post-Deployment Verification (Production):**
- [ ] Monitor logs for 404 errors (should be zero)
- [ ] Verify periodic sync jobs complete successfully
- [ ] Check Hangfire dashboard for failed jobs
- [ ] Validate vendor data synchronization
- [ ] Test manual sync from SoloManager UI
- [ ] Monitor circuit breaker status (should remain closed)

---

## Risk Assessment

| Risk | Likelihood | Impact | Mitigation |
|------|-----------|--------|-----------|
| Production downtime during migration | Low | High | Deploy during maintenance window, test in staging first |
| Data sync failures | Medium | High | Implement rollback plan, keep V2 code temporarily |
| Session expiration mid-sync | Medium | Medium | Implement automatic session refresh |
| Rate limiting (429 errors) | Low | Medium | Polly retry with exponential backoff |
| Breaking changes in V3 API | Medium | High | Thorough testing in sandbox, consult Bill.com docs |
| Legacy V2 endpoints removed | Low | Critical | Complete migration ASAP (V2 likely deprecated soon) |

---

## Rollback Plan

If V3 migration causes issues:

1. **Database Rollback:**
   ```sql
   -- Restore V2 base URLs
   UPDATE Setting SET Value = 'https://api-sandbox.bill.com/api/v2/' WHERE SettingOption = 'BDCBaseUrlSandbox';
   UPDATE Setting SET Value = 'https://api.bill.com/api/v2/' WHERE SettingOption = 'BDCBaseUrlProduction';
   ```

2. **Code Rollback:**
   - Revert to previous commit
   - Redeploy Rogue.API

3. **Verification:**
   - Test one sync operation
   - Monitor logs for errors
   - Resume normal operations

---

## Success Criteria

- ✅ Zero 404 errors in Bill.com API calls
- ✅ All sync operations return HTTP 200
- ✅ Session management handles 35-minute expiration
- ✅ Polly retry policy reduces transient failures by 90%+
- ✅ Circuit breaker activates on repeated failures
- ✅ Comprehensive logging provides debugging context
- ✅ Unit tests achieve 80%+ code coverage
- ✅ Integration tests validate all endpoints
- ✅ Production monitoring shows no errors for 7 days

---

## Next Steps

1. **Review this document with team** - Validate findings and approach
2. **Create API changes documentation** (separate document)
3. **Update database settings** in development environment
4. **Implement base URL fix** and test in sandbox
5. **Migrate one endpoint to V3** as proof of concept
6. **Implement Polly resilience** patterns
7. **Full endpoint migration** with testing
8. **Production deployment** during maintenance window

---

## References

- **Bill.com V3 API Docs:** https://developer.bill.com/reference/api-reference-overview
- **Authentication Guide:** https://developer.bill.com/reference/login
- **Polly Documentation:** https://github.com/App-vNext/Polly
- **SoloManager Codebase:** `Rogue.API/Repository/BillDotComRepository.cs` (487KB, 9000+ lines)

---

**Document Prepared By:** Backend System Architect (Claude Code)
**Last Updated:** 2025-11-15
