# SoloManager API Quick Reference

## Authentication

### JWT Token
- **Algorithm:** HS256 (HMAC SHA-256)
- **Expiration:** 60 minutes (configurable)
- **Header:** `Authorization: Bearer <token>`
- **Claims:** UserId, FirstName, LastName, EmailId, JTI

### Login Endpoint
```
POST /api/auth/login
Body: { username, password }
Response: { token, expiresIn }
```

## API Endpoint Categories

### Financial Management (24 controllers)
```
Bills, Invoices, Expenses, Purchase Orders, Payments, GL Codes
Key Controller: BillsController (52KB - LARGE)
```

### Project Management (18 controllers)
```
Projects, Job Tickets, Change Orders, AFE Numbers
Key Controller: CommonController (82KB - LARGEST)
```

### Asset Management (15 controllers)
```
Fleet, Equipment, Bundles, Item Codes, Categories
Key Controller: BundleController, ItemCodeController
```

### Vendor Management (12 controllers)
```
Vendors, Vendor Portal, Vendor Portal Users, Bill.com, QB integration
Note: Vendor Portal uses separate authentication
```

### HR Management (14 controllers)
```
Employees, Timekeeping, Payroll, Time Off, Mileage
Key Controller: EmployeeController, ClockInClockOutController
```

### Configuration (16 controllers)
```
System Settings, Master Data, Email Settings
Key Controller: ApplicationConfigurationController
```

### Workflow (3 controllers)
```
Approvals, Notifications, Workflow Management
```

### Integrations (3 controllers)
```
QuickBooks, Bill.com, Azure Email Service
WARNING: Use GET for sync (non-RESTful - should be POST)
```

## Common Patterns

### Response Format
```json
{
    "Code": 200,
    "Message": "Success",
    "Data": { ... },
    "Timestamp": "2025-11-13T10:30:00Z"
}
```

### Error Response
```json
{
    "Code": 400,
    "Message": "Validation failed",
    "Data": null,
    "Timestamp": "2025-11-13T10:30:00Z"
}
```

### Pagination (Inconsistent)
```
?page=1&pageSize=20
- Some endpoints use this
- Others return ALL records (performance risk)
```

### Filtering
```
?status=Active&createdBy=John
- Ad-hoc per endpoint
- No standard query builder
```

## Integration Endpoints

### QuickBooks Sync
```
GET /QuickBooks/Sync                       # Manual sync trigger
GET /QuickBooks/SyncInvoice?id=<guid>      # Sync specific invoice
GET /QuickBooks/RefreshToken               # Refresh QB auth token
POST /QuickBooks/ReceiveWebhook            # Webhook handler
```

### Bill.com Sync
```
GET /BillDotCom/SyncBillDotComVendor       # Sync vendors
GET /BillDotCom/SyncBillDotComBills        # Sync bills
GET /BillDotCom/SyncBillDotComBillPay      # Sync payments
GET /BillDotCom/SyncBillDotComCustomers    # Sync customers
POST /BillDotCom/SaveSetting               # Update settings
```

### Azure Email Sync
```
GET /Azure/ReadAndProcessBills             # Check email
GET /Azure/UpdateSignatures                # Link signatures
```

## Key Files & Locations

| File | Size | Purpose | Status |
|------|------|---------|--------|
| Startup.cs | 21 KB | Middleware, DI, JWT config | ✅ Core |
| JwtHelper.cs | 3 KB | JWT generation | ✅ Working |
| ClaimsHelper.cs | 2 KB | Claims extraction | ❌ Bug: null ref |
| QuickbookRepository.cs | 661 KB | QB sync | ⚠️ Monolithic |
| BillDotComRepository.cs | 498 KB | Bill.com sync | ⚠️ Monolithic |
| AzureEmailServiceRepo.cs | 43 KB | Azure email | ✅ Focused |

## Security Concerns

### 🔴 CRITICAL
- [ ] Credentials in plain text (Bill.com username/password in DB)
- [ ] Tokens stored unencrypted (QB refresh tokens)
- [ ] No rate limiting

### 🟡 HIGH
- [ ] JWT issuer/audience validation disabled
- [ ] Sync endpoints use GET (state changes)
- [ ] ClaimsHelper null reference bug

### 🟠 MEDIUM
- [ ] No input validation on integration endpoints
- [ ] No circuit breaker for external APIs
- [ ] No retry logic

## Performance Concerns

### 🔴 CRITICAL
- [ ] 95% synchronous blocking code
- [ ] `.Result` calls on async operations
- [ ] HttpClient created per request

### 🟡 HIGH
- [ ] No caching strategy
- [ ] Possible N+1 query patterns
- [ ] Large controller classes (God Objects)

## Best Practices When Using API

### DO ✅
```csharp
// Use async/await in new code
await client.PostAsync(url, content);

// Check claims safely
var userId = identity.FindFirst("UserId")?.Value ?? "";

// Use singleton HttpClient
private static readonly HttpClient _client = new HttpClient();

// Add retry logic
var policy = Policy.Handle<HttpRequestException>()
    .WaitAndRetryAsync(new[] {
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4)
    });
```

### DON'T ❌
```csharp
// Never block on async
var result = asyncMethod().Result;  // WRONG

// Never create HttpClient per request
using (HttpClient client = new HttpClient()) { ... }  // WRONG

// Never store credentials in code
var password = "mypassword123";  // WRONG

// Never skip JWT validation
ValidateIssuer = false;  // WRONG (but current state)
```

## Common Errors

### 401 Unauthorized
- Token expired (60 min default)
- Token missing or malformed
- Invalid JWT signature

### 403 Forbidden
- [Authorize] attribute requires authentication
- Vendor portal requires separate login

### 500 Internal Server Error
- Check logs: `Rogue.API/*.log`
- Likely integration timeout or data issue

### Slow Response (>5s)
- External API call (QB, Bill.com, Azure)
- Large data set (no pagination)
- N+1 database query issue

## Monitoring & Logging

### Log Location
```
Logs written to: Resources/Logs/ (or configured path)
Format: .NET Serilog
Levels: Information, Warning, Error
```

### Integration Health
```
QuickBooks: Check Setting table (QuickBookIsConnected)
Bill.com: Check Setting table (BDCSessionId)
Azure: Hangfire job logs
```

### Performance
```
No built-in metrics (Application Insights optional)
API response time: Monitor externally
Database query time: Check SQL Server logs
```

## Upgrade Path

### Recommended Reading Order
1. AUDIT_EXECUTIVE_SUMMARY.md (this overview)
2. api-integration-audit.md (full technical analysis)
3. Individual sections for deep dives

### Key Sections in Full Audit
- Authentication & Authorization Analysis (JWT details)
- QuickBooks Integration Analysis (661KB complexity)
- Bill.com Integration Analysis (498KB complexity)
- Azure Email Integration Analysis (43KB focused)
- Security Analysis (4 critical issues)
- Performance Analysis (95% blocking code)
- Recommendations by Priority (5-6 month roadmap)

## Contact & Support

**For Questions About:**
- API Endpoints: [API Team]
- Integrations: [Integration Team]
- Security: [Security Team]
- Performance: [DevOps Team]

---

**Last Updated:** November 13, 2025
**Audit Version:** v1.0
**Status:** PRODUCTION with known issues
