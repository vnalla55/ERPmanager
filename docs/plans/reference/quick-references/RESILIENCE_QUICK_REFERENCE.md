# API Resilience Quick Reference
**Production-Ready Checklist**

**Last Updated:** 2025-11-17

---

## Polly Implementation Status

### ✅ COMPLETE (Phase 1.2)

```
Polly 8.6.4 installed
4 policies operational
3 typed HttpClients created
Socket exhaustion prevention
Retry-After header support
Structured logging
```

---

## Resilience Policies Overview

### 1. Retry Policy
- **Retries:** 3 attempts
- **Backoff:** Exponential (2s, 4s, 8s) + jitter (0-1000ms)
- **Triggers:** 408, 429, 5xx, network errors
- **Special:** Respects Retry-After header for 429

### 2. Circuit Breaker Policy
- **Opens After:** 5 consecutive failures
- **Break Duration:** 60 seconds
- **States:** Closed → Open → Half-Open → Closed
- **Purpose:** Prevent cascading failures

### 3. Timeout Policy
- **Default:** 30 seconds (Bill.com, QuickBooks)
- **Email:** 10 seconds (SendGrid)
- **Purpose:** Prevent hung requests

### 4. Fallback Policy
- **Returns:** 503 Service Unavailable
- **Purpose:** Graceful degradation
- **Message:** "{Service} is temporarily unavailable. Please try again later."

---

## External API Coverage

### Bill.com
- ✅ Typed HttpClient: `IBillDotComHttpClient`
- ✅ Polly policies: Combined (Retry + Circuit Breaker + Timeout + Fallback)
- ❌ **CRITICAL:** `BillDotComRepository.cs` still uses `new HttpClient()` (60+ instances)
- **Fix:** Phase 1.3.1 (2 hours)

### QuickBooks
- ✅ Typed HttpClient: `IQuickBooksHttpClient`
- ✅ Polly policies: Combined
- ⚠️ **VERIFY:** Check if repositories use typed client
- **Action:** Grep for `new HttpClient()` in QuickBooks code

### SendGrid
- ✅ Typed HttpClient: `ISendGridHttpClient`
- ✅ Polly policies: Combined (shorter timeout: 10s)
- 🟢 **READY:** No issues identified

---

## Critical Gaps

### 🔴 Gap 1: BillDotComRepository Refactoring
**Problem:** 60+ `new HttpClient()` instances bypass Polly policies
**Impact:** Socket exhaustion + no retry/circuit breaker
**Fix:** Phase 1.3.1 (2 hours)
**Priority:** CRITICAL - blocks production

### 🔴 Gap 2: Plaintext Credentials
**Problem:** OAuth tokens, API keys unencrypted in database
**Impact:** Security compliance failure (GDPR, PCI-DSS)
**Fix:** Phase 1.3.2 (10 hours)
**Priority:** CRITICAL - blocks production

### 🟡 Gap 3: No Health Checks
**Problem:** Can't monitor circuit breaker state
**Impact:** Limited observability
**Fix:** Phase 1.3.3 (3 hours)
**Priority:** MEDIUM - recommended before production

---

## Production Readiness Checklist

### Before Deployment (MUST)
- [ ] Complete Phase 1.3.1 (HttpClient refactoring) - 2h
- [ ] Complete Phase 1.3.2 (Credential encryption) - 10h
- [ ] Test resilience patterns (unit tests) - 1h
- [ ] Test integration end-to-end - 2h
- [ ] Verify no `new HttpClient()` in Bill.com/QuickBooks code

### Recommended Before Deployment
- [ ] Complete Phase 1.3.3 (Health checks + rate limiting) - 10h
- [ ] Load testing with Polly policies - 3h
- [ ] Add circuit breaker monitoring

### Post-Deployment (Nice to Have)
- [ ] Application Insights metrics
- [ ] Secondary email provider (Azure Communication Services)
- [ ] Email delivery queue

---

## How to Use Typed HttpClients

### ❌ WRONG (Current State)
```csharp
// BillDotComRepository.cs (60+ instances)
using (HttpClient client = new HttpClient())
{
    var response = await client.PostAsync(url, content);
}
// NO POLLY POLICIES APPLIED
```

### ✅ CORRECT (Target State)
```csharp
// BillDotComRepository.cs (after Phase 1.3.1)
public class BillDotComRepository
{
    private readonly IBillDotComHttpClient _httpClient;

    public BillDotComRepository(IBillDotComHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SyncVendors()
    {
        var response = await _httpClient.PostAsync(url, content);
        // POLLY POLICIES AUTOMATICALLY APPLIED
    }
}
```

### Program.cs Registration (Already Done ✅)
```csharp
builder.Services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>()
    .AddPolicyHandler(ResiliencePolicies.GetCombinedPolicy(logger, "Bill.com"))
    .SetHandlerLifetime(TimeSpan.FromMinutes(5));
```

---

## Testing Commands

### Verify Polly Installation
```bash
grep -i "polly" Rogue.API/Rogue.API.csproj
# Expected: Polly 8.6.4 + Microsoft.Extensions.Http.Polly 10.0.0
```

### Find HttpClient Anti-Patterns
```bash
grep -r "new HttpClient()" --include="*.cs" Rogue.API/
# Target: 0 results after Phase 1.3.1
```

### Check Circuit Breaker State (Future)
```http
GET /api/integrations/health
# Expected: { "Bill.com": "Closed", "QuickBooks": "Closed", "SendGrid": "Closed" }
```

---

## Key Files

### Polly Policies
- `Rogue.API/Policies/ResiliencePolicies.cs` (204 lines)

### Typed HttpClients
- `Rogue.API/Services/BillDotComHttpClient.cs`
- `Rogue.API/Services/QuickBooksHttpClient.cs`
- `Rogue.API/Services/SendGridHttpClient.cs`

### DI Registration
- `Rogue.API/Program.cs` (lines 217-264)

### Repositories (Need Refactoring)
- `Rogue.API/Repository/BillDotComRepository.cs` (60+ `new HttpClient()` instances)
- (Search for QuickBooks repositories with `new HttpClient()`)

---

## Monitoring Queries

### Circuit Breaker Events (Future)
```sql
-- Application Insights (when implemented)
SELECT timestamp, message, severityLevel
FROM traces
WHERE message LIKE '%Circuit breaker%'
ORDER BY timestamp DESC
```

### Retry Attempts (Future)
```sql
SELECT timestamp, message
FROM traces
WHERE message LIKE '%Retry %/%'
ORDER BY timestamp DESC
```

### Failed Integrations (Current - Logs)
```bash
# Search Serilog logs
grep "Circuit breaker OPENED" Rogue.API/Logs/log-*.txt
grep "Retry 3/3" Rogue.API/Logs/log-*.txt
grep "Fallback triggered" Rogue.API/Logs/log-*.txt
```

---

## Emergency Troubleshooting

### Circuit Breaker Stuck Open
**Symptom:** All Bill.com API calls return 503
**Diagnosis:** Check logs for "Circuit breaker OPENED"
**Fix:** Wait 60 seconds for auto-reset, or restart application

### Too Many Retries
**Symptom:** Slow API responses (6-15 seconds)
**Diagnosis:** Check logs for "Retry 1/3", "Retry 2/3", "Retry 3/3"
**Fix:** Investigate external service health (Bill.com, QuickBooks)

### Socket Exhaustion (if Phase 1.3.1 not complete)
**Symptom:** "No connection could be made because the target machine actively refused it"
**Diagnosis:** 60+ `new HttpClient()` instances in BillDotComRepository.cs
**Fix:** Complete Phase 1.3.1 immediately (2 hours)

---

## Success Metrics

### Target SLAs
- Success Rate: >99%
- Retry Success Rate: >80%
- Circuit Breaker Open Duration: <5 minutes
- Integration Latency (95th): <3 seconds
- Socket Exhaustion: 0 incidents

### Observed Metrics (Phase 1.2)
- Hangfire Job Success: 99.24% (1,704/1,717 jobs)
- Startup Time: 30 seconds (no hang)
- Polly Policies: Operational ✅

---

**Quick Reference By:** API Resilience Specialist
**Full Report:** `docs/plans/active/API_RESILIENCE_ASSESSMENT_REPORT.md`
