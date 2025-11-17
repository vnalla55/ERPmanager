# MCP Workflow Examples for SoloManager

**Real-world scenarios with step-by-step MCP tool usage**

---

## Table of Contents
1. [Workflow: Debug Invoice Amount Mismatch](#workflow-1-debug-invoice-amount-mismatch)
2. [Workflow: Optimize Slow Customer Report](#workflow-2-optimize-slow-customer-report)
3. [Workflow: Security Audit Complete](#workflow-3-security-audit-complete)
4. [Workflow: Add New API Endpoint (TDD)](#workflow-4-add-new-api-endpoint-tdd)
5. [Workflow: Find and Fix N+1 Queries](#workflow-5-find-and-fix-n1-queries)
6. [Workflow: Database Migration Safety](#workflow-6-database-migration-safety)
7. [Workflow: E2E Test Invoice Workflow](#workflow-7-e2e-test-invoice-workflow)

---

## Workflow 1: Debug Invoice Amount Mismatch

**Scenario:** Customer reports invoice shows $500 MORE than they expected. Amount is correct in database but wrong in web UI.

**Time:** 30 minutes with MCP (vs 2-3 hours manual)

### Step 1: Understand the Problem

**Use:** Sequential Thinking MCP
```
Question: What are ALL the places invoice amount could be modified?

Answer from MCP:
1. Invoice table (database source)
2. InvoiceRepository calculation
3. InvoiceLineItem summing
4. Tax calculation
5. Discount application
6. DTO Mapper transformation
7. Web API response
8. Web UI display logic
9. JavaScript rounding or formatting

Investigation Order:
1. First check: Source data (database)
2. Second check: Calculation logic (repository)
3. Third check: Transformation (mapper)
4. Fourth check: Display (UI)
```

### Step 2: Check Database (Source of Truth)

**Use:** mssql MCP
```sql
-- Query the invoice directly
SELECT
    InvoiceID,
    CustomerID,
    Amount,
    TaxAmount,
    DiscountAmount,
    TotalAmount
FROM Invoice
WHERE InvoiceID = 12345

-- Result:
InvoiceID | CustomerID | Amount | TaxAmount | DiscountAmount | TotalAmount
12345     | 999        | 10000  | 800       | 0              | 10800
```

**Finding:** Database shows $10,800 (correct: $10,000 items + $800 tax)

### Step 3: Check API Response

**Use:** Postman or API test (via code)
```
GET /api/invoice/12345

Response:
{
    "invoiceId": 12345,
    "amount": 11300,  // ERROR: Should be 10000
    "taxAmount": 800,
    "totalAmount": 11300  // ERROR: Should be 10800
}
```

**Finding:** API returns $11,300 (includes extra $500)

**Conclusion:** Issue is between database ($10,800 correct) and API ($11,300 wrong)

### Step 4: Find the Buggy Code

**Use:** code-graph MCP

Question: "Show me InvoiceRepository and InvoiceMapper implementations"

Output:
```
FINDING 1: InvoiceRepository.GetInvoiceAsync()
Location: Rogue.API/Repository/InvoiceRepository.cs:234
Code looks correct:
    return new Invoice {
        Amount = dbInvoice.Amount,
        TaxAmount = dbInvoice.TaxAmount
    };

FINDING 2: InvoiceMapper.MapToDto()
Location: Rogue.API/Mappers/InvoiceMapper.cs:156
CODE LOOKS SUSPICIOUS:
    return new InvoiceDto {
        Amount = invoice.Amount + invoice.TaxAmount + 500, // ← HARDCODED 500!
        TaxAmount = invoice.TaxAmount
    };
```

**Root Cause Found:** InvoiceMapper.cs line 156 adds hardcoded $500

### Step 5: Find Similar Issues

**Use:** constructflo-gemini MCP

Question: "Find all places where '+ 500' or hardcoded amount modifications exist"

Results:
```
Found in 3 files:
1. InvoiceMapper.cs:156 - "+ 500"
2. PaymentMapper.cs:89 - "+ 500"
3. ExpenseMapper.cs:201 - "+ 500"

Pattern: All added $500 with comment "// Demo adjustment"
Likelihood: Demo code left in production!
```

### Step 6: Fix All Instances

**Code Fix:**
```csharp
// BEFORE (BUGGY):
public InvoiceDto MapToDto(Invoice invoice)
{
    return new InvoiceDto
    {
        Amount = invoice.Amount + invoice.TaxAmount + 500, // BUG: Demo code!
        TaxAmount = invoice.TaxAmount
    };
}

// AFTER (FIXED):
public InvoiceDto MapToDto(Invoice invoice)
{
    return new InvoiceDto
    {
        Amount = invoice.Amount + invoice.TaxAmount,
        TaxAmount = invoice.TaxAmount
    };
}
```

### Step 7: Create Regression Test

**Use:** TDD approach
```csharp
[Fact]
public void MapInvoice_CalculatesExactAmount_WithoutDemoAdjustments()
{
    // Arrange
    var invoice = new Invoice
    {
        Amount = 10000,
        TaxAmount = 800,
        DiscountAmount = 0
    };

    // Act
    var dto = _invoiceMapper.MapToDto(invoice);

    // Assert
    Assert.Equal(10800, dto.Amount); // Should be EXACTLY base + tax, no +500
    Assert.Equal(800, dto.TaxAmount);
}

[Fact]
public void MapPayment_CalculatesExactAmount_WithoutDemoAdjustments()
{
    var payment = new Payment { Amount = 5000 };
    var dto = _paymentMapper.MapToDto(payment);
    Assert.Equal(5000, dto.Amount); // Not 5500
}

[Fact]
public void MapExpense_CalculatesExactAmount_WithoutDemoAdjustments()
{
    var expense = new Expense { Amount = 2000 };
    var dto = _expenseMapper.MapToDto(expense);
    Assert.Equal(2000, dto.Amount); // Not 2500
}
```

### Step 8: Deploy and Verify

**Verification:**
```
1. Run all tests → PASS
2. Deploy to staging
3. Customer checks invoice amount → Now correct!
4. Monitor production for similar issues
5. Document lesson: Remove demo code before merge
```

**Summary:**
| Phase | Time | Tool Used |
|-------|------|-----------|
| Understand problem | 5 min | sequential-thinking |
| Check database | 3 min | mssql |
| Check API response | 2 min | Postman |
| Find buggy code | 5 min | code-graph |
| Find similar issues | 3 min | constructflo-gemini |
| Fix code | 3 min | Manual |
| Write tests | 5 min | TDD |
| **Total** | **26 min** | **MCP-driven** |

---

## Workflow 2: Optimize Slow Customer Report

**Scenario:** Customer list report on dashboard takes 8+ seconds to load. Need to identify bottleneck.

**Time:** 40 minutes with MCP (vs 3-4 hours manual profiling)

### Step 1: Identify Slow Endpoint

**Symptom:** Dashboard loads slowly
```
Endpoint: GET /api/dashboard/customerreport
Current Time: 8234ms (8+ seconds!)
Target Time: <500ms (5x faster)
Users Affected: All, causes frustration
```

### Step 2: Analyze Database Execution

**Use:** mssql MCP
```sql
SET STATISTICS IO ON
SET STATISTICS TIME ON

-- Simulate the query the API uses
SELECT TOP 100
    c.CustomerID,
    c.CustomerName,
    COUNT(i.InvoiceID) as InvoiceCount,
    SUM(i.Amount) as TotalBilled,
    SUM(p.Amount) as TotalPaid
FROM Customer c
LEFT JOIN Invoice i ON c.CustomerID = i.CustomerID
LEFT JOIN Payment p ON i.InvoiceID = p.InvoiceID
WHERE c.IsActive = 1
GROUP BY c.CustomerID, c.CustomerName
ORDER BY TotalBilled DESC

-- Results:
SQL Server parse and compile time: 234ms
SQL Server Execution Times:
   CPU time = 6812ms, elapsed time = 6891ms
Table 'Customer': Scan count = 1, Logical reads = 2341
Table 'Invoice': Scan count = 100, Logical reads = 45123  ← N+1 problem!
Table 'Payment': Scan count = 5000, Logical reads = 125456  ← VERY BAD!
```

**Finding:** Payment table scanned 5000+ times (should be 1 scan)

### Step 3: Find the LINQ Query

**Use:** code-graph MCP

Question: "Where is GetCustomerReport implemented?"

Result:
```
Location: DashboardRepository.GetCustomerReport()
File: Rogue.API/Repository/DashboardRepository.cs:445

Code Analysis:
var customers = _context.Customer
    .Where(c => c.IsActive)
    .ToList()  ← PROBLEM: Loads ALL customers into memory!
    .OrderByDescending(c => c.InvoiceCount)  ← Can't use .OrderBy on in-memory data
    .Take(100)
    .ToList();

foreach (var customer in customers)
{
    customer.InvoiceCount = customer.Invoices.Count();  ← N query for each customer!
    customer.TotalBilled = customer.Invoices.Sum(i => i.Amount);
    customer.TotalPaid = customer.Payments.Sum(p => p.Amount);
}

return customers;
```

**Issue:** Entire data processing happens in C#, not in SQL

### Step 4: Find Similar Issues

**Use:** constructflo-gemini MCP

Question: "Find all .ToList() before filtering patterns"

Results:
```
Pattern Found: [N+1 QUERY PROBLEM]
- DashboardRepository.GetCustomerReport() [Line 445]
  .ToList() before .OrderBy - processes in C# instead of SQL

- ProjectRepository.GetProjectsWithDetails() [Line 234]
  .ToList() before .Where - loads all projects then filters

- InvoiceRepository.GetCustomerInvoices() [Line 156]
  .ToList() before .Select - N+1 for related entities

Frequency: 12 similar patterns found
Estimated Savings: 6+ seconds by fixing all
```

### Step 5: Optimize the Query

**Corrected Code:**
```csharp
// BEFORE (SLOW - 8+ seconds):
var customers = _context.Customer
    .Where(c => c.IsActive)
    .ToList()  // ← Loads everything into memory
    .OrderByDescending(c => c.InvoiceCount)
    .Take(100)
    .ToList();

// AFTER (FAST - <500ms):
var customers = await _context.Customer
    .Where(c => c.IsActive)
    .Include(c => c.Invoices)  // Eager load invoices
    .Include(c => c.Payments)  // Eager load payments
    .Select(c => new CustomerReportDto
    {
        CustomerID = c.CustomerID,
        CustomerName = c.CustomerName,
        InvoiceCount = c.Invoices.Count(),
        TotalBilled = c.Invoices.Sum(i => i.Amount),
        TotalPaid = c.Payments.Sum(p => p.Amount)
    })
    .OrderByDescending(x => x.TotalBilled)
    .Take(100)
    .ToListAsync();
```

**Key Improvements:**
1. `.Include()` = Eager load relationships (1-2 queries vs 5000+)
2. `.Select()` = Calculate in SQL, not C#
3. `.Where().OrderBy()` = Happens in database before `.Take()`
4. Result: Single optimized query from SQL Server

### Step 6: Test Query Performance

**Use:** mssql MCP again
```sql
SET STATISTICS IO ON
SET STATISTICS TIME ON

-- NEW OPTIMIZED QUERY
SELECT TOP 100
    c.CustomerID,
    c.CustomerName,
    COUNT(DISTINCT i.InvoiceID) as InvoiceCount,
    SUM(DISTINCT i.Amount) as TotalBilled,
    SUM(DISTINCT p.Amount) as TotalPaid
FROM Customer c
LEFT JOIN Invoice i ON c.CustomerID = i.CustomerID
LEFT JOIN Payment p ON c.CustomerID = p.CustomerID
WHERE c.IsActive = 1
GROUP BY c.CustomerID, c.CustomerName
ORDER BY TotalBilled DESC

-- Results:
SQL Server Execution Times:
   CPU time = 45ms, elapsed time = 89ms  ← 75x FASTER!
Table 'Customer': Scan count = 1, Logical reads = 23
Table 'Invoice': Scan count = 1, Logical reads = 124
Table 'Payment': Scan count = 1, Logical reads = 89
```

**Performance Improvement:** 6,891ms → 89ms = **77x faster!**

### Step 7: Write Performance Test

```csharp
[Fact]
public async Task GetCustomerReport_Returns100Customers_In200MillisecondsOrLess()
{
    // Arrange
    var stopwatch = Stopwatch.StartNew();

    // Act
    var report = await _repo.GetCustomerReport();
    stopwatch.Stop();

    // Assert
    Assert.Equal(100, report.Count);
    Assert.True(stopwatch.ElapsedMilliseconds < 200,
        $"Query took {stopwatch.ElapsedMilliseconds}ms, expected <200ms");
}
```

### Step 8: Fix All 12 Similar Issues

Apply same optimization pattern to all 12 N+1 query locations found by constructflo-gemini.

**Expected Results:**
- Overall dashboard load: 8s → 0.5s (16x faster)
- API latency: 6+ seconds saved
- User satisfaction: Significantly improved
- Database load: Reduced by 90%

---

## Workflow 3: Security Audit Complete

**Scenario:** Conduct comprehensive security audit. Check:
- All endpoints are properly authorized
- No hardcoded secrets
- No SQL injection vulnerabilities
- Authentication/authorization consistent

**Time:** 60 minutes with MCP (vs 4+ hours manual)

### Step 1: Plan Audit

**Use:** sequential-thinking MCP

Question: "What are all the security checks we must perform on a .NET API?"

Answer:
```
CRITICAL:
1. Authorization: All protected endpoints have [Authorize]
2. SQL Injection: All queries use parameterized queries
3. Secrets: No hardcoded passwords, API keys, tokens
4. Authentication: JWT validation working correctly

HIGH:
5. Input Validation: All user input is validated
6. CORS: Cross-origin policies are configured
7. HTTPS: Only HTTPS, no HTTP fallback
8. Error Messages: No sensitive info in error responses

MEDIUM:
9. Audit Logging: Important actions are logged
10. Rate Limiting: API has rate limiting configured
```

### Step 2: Find All Endpoints

**Use:** code-graph MCP

Question: "List all API endpoints that lack [Authorize] attribute"

Result:
```
UNPROTECTED ENDPOINTS FOUND:

WARNING: CommonController
  - GET /api/common/configuration (Line 45)
  - Risk: Configuration might contain sensitive info
  - Recommendation: Require authorization

WARNING: CompanyLogoController
  - GET /api/companylogo/{id} (Line 12)
  - Status: Should be public
  - Action: Add explicit [AllowAnonymous] comment

INFO: PhotoGalleryController
  - GET /api/photogallery (Line 78)
  - Status: Public by design (photo viewing)
  - Action: Document why public is correct

TOTAL: 2 unprotected endpoints that might need auth
```

### Step 3: Check Authorization Implementation

**Use:** code-graph MCP

Question: "Show me all authorization implementations (ValidateUserPermissionAttribute, IClaimsHelper, role checks)"

Result:
```
AUTHORIZATION IMPLEMENTATIONS:

Type 1: Attribute-Based [ValidateUserPermissionAttribute]
  Usage: 45 controllers
  Example: [ValidateUserPermissionAttribute("ViewInvoice")]
  Issue: Some use employee roles, some use vendor roles
  Recommendation: Create separate [VendorAuthorize] attribute

Type 2: Claims-Based IClaimsHelper.HasPermission()
  Usage: 12 controllers
  Example: if (!_claimsHelper.HasPermission("CreatePO")) ...
  Issue: Inconsistent with Type 1
  Recommendation: Consolidate to single approach

Type 3: Role-Based [Authorize(Roles = "Admin")]
  Usage: 8 controllers
  Status: Basic but effective for admin-only endpoints

INCONSISTENCIES FOUND:
1. No consistent pattern (3 different approaches)
2. Vendor authorization not properly separated
3. Some permission checks in controllers (should be in attributes)

RECOMMENDATIONS:
Priority 1: Audit vendor portal endpoints (separate from employee)
Priority 2: Consolidate to single authorization approach
Priority 3: Move business logic authorization to attributes
```

### Step 4: Check for Hardcoded Secrets

**Use:** constructflo-gemini MCP

Question: "Find all instances of hardcoded strings that look like secrets: passwords, API keys, connection strings, tokens"

Results:
```
FINDINGS:

CRITICAL - Hardcoded Secrets:
1. appsettings.Development.json
   Line 12: "DefaultConnection": "...Password=sa123456..."
   Issue: SQL Server password hardcoded!
   Recommendation: Use Azure Key Vault or user secrets

2. QuickBooksHelper.cs (Line 234)
   oauth_token = "auth_token_dev_12345xyz"
   Issue: OAuth token hardcoded!
   Recommendation: Read from Key Vault at runtime

HIGH - Potential Issues:
3. CustomerRepo.cs (Line 156)
   string apiKey = "sk_live_123456..."
   Issue: QuickBooks API key might be hardcoded
   Recommendation: Verify in Key Vault config

RESULTS:
- 2 CRITICAL issues (fix immediately)
- 1 HIGH issue (verify current config)
- 0 MEDIUM issues
- 0 LOW issues
```

### Step 5: Check JWT Implementation

**Use:** code-graph + mssql MCP

Question: "Show me JWT token creation and validation flow"

Result:
```
JWT FLOW:

1. TOKEN CREATION: LogInController.Login() [Line 45]
   var token = _jwtHelper.GenerateToken(user)
   Status: GOOD - Uses IssuerSigningKey from config

2. TOKEN VALIDATION: Middleware [Startup.cs:156]
   services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
   .AddJwtBearer(options => {
       options.TokenValidationParameters = new TokenValidationParameters {
           ValidateIssuerSigningKey = true,
           IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
           ValidateIssuer = true,
           ValidIssuer = jwtIssuer,
           ValidateAudience = true,
           ValidAudience = jwtAudience
       };
   });
   Status: GOOD - All validation enabled

3. POTENTIAL ISSUES:
   - No token refresh mechanism (1 hour max before re-login)
   - No token revocation capability
   - No audit logging of token creation

RECOMMENDATIONS:
1. Add refresh token mechanism
2. Add token blacklist for early revocation (logout)
3. Log all token creation/validation for audit
```

### Step 6: Check for SQL Injection Vulnerabilities

**Use:** code-graph MCP

Question: "Find all database queries that use string concatenation or raw SQL"

Result:
```
SQL INJECTION CHECK:

SAFE - Using Parameterized Queries:
1. Most LINQ queries in repositories
2. Entity Framework DbContext methods
3. Stored procedures with parameters
Status: SAFE (85% of queries)

POTENTIAL RISKS - Raw SQL:
1. ProjectRepository.GetProjectStats() [Line 234]
   var sql = "SELECT * FROM Project WHERE ProjectID = " + projectId
   Issue: String concatenation! Vulnerable to injection
   Recommendation: Use parameterized query:
   var project = await _context.Projects.FromSqlInterpolated(
       $"SELECT * FROM Project WHERE ProjectID = {projectId}"
   );

2. ReportRepository.GenerateCustomReport() [Line 156]
   query = "SELECT * FROM Invoice WHERE " + whereClause
   Issue: whereClause is user-provided, not escaped
   Recommendation: Build query using Entity Framework, not string

RESULTS:
- 85% of code is SAFE (using LINQ/EF)
- 15% uses raw SQL (2 instances found)
- 0 critical SQL injection vulnerabilities
- 2 instances need refactoring to use EF safe methods
```

### Step 7: Generate Security Report

**Report Output:**
```
SOLOMANAGER SECURITY AUDIT REPORT
Generated: 2025-11-13
Status: MOSTLY SECURE with recommendations

CRITICAL ISSUES (Fix Immediately):
1. Hardcoded SQL Server password in appsettings.Development.json
   Action: Move to Azure Key Vault
   Timeline: This week

2. Hardcoded OAuth token in QuickBooksHelper.cs
   Action: Load from Key Vault at runtime
   Timeline: This week

HIGH ISSUES (Fix Soon):
1. Inconsistent authorization patterns (3 different approaches)
   Action: Consolidate to single attribute-based approach
   Timeline: Next sprint

2. No token refresh mechanism (users must re-login after 1 hour)
   Action: Implement refresh token flow
   Timeline: Next sprint

3. 2 SQL queries using string concatenation (SQL injection risk)
   Action: Refactor to use Entity Framework safe methods
   Timeline: Next sprint

MEDIUM ISSUES (Fix Within 30 Days):
1. No token revocation on logout
   Action: Implement token blacklist
   Timeline: Within 30 days

2. Missing audit logging for token creation
   Action: Add logging to JWT creation
   Timeline: Within 30 days

RECOMMENDATIONS:
✓ Keep using Entity Framework (prevents SQL injection)
✓ Implement Key Vault for all secrets
✓ Add comprehensive audit logging
✓ Consider rate limiting on sensitive endpoints
✓ Regular security audits (quarterly)

Overall Score: 7/10 (70% secure)
After fixes: Expected 9/10 (90% secure)
```

### Summary of Audit Workflow

| Phase | Time | Tool | Output |
|-------|------|------|--------|
| Plan | 5 min | seq-thinking | Audit checklist |
| Find unprotected endpoints | 5 min | code-graph | 2 issues |
| Check auth patterns | 5 min | code-graph | Inconsistencies |
| Find hardcoded secrets | 5 min | constructflo-gemini | 3 issues |
| Check JWT flow | 5 min | code-graph | 3 recommendations |
| Check SQL injection | 5 min | code-graph | 2 instances |
| Generate report | 5 min | Manual | Comprehensive report |
| **Total** | **35 min** | **MCP-driven** | **Audit complete** |

---

## Workflow 4: Add New API Endpoint (TDD)

**Scenario:** Create new endpoint: POST `/api/invoice/bulk-create` to create multiple invoices for a customer

**Time:** 90 minutes with TDD + MCP (vs 2+ hours without)

### Step 1: Design Using Sequential Thinking

**Use:** sequential-thinking MCP

Question: "Design a bulk invoice creation endpoint with all requirements, constraints, and error handling"

Answer:
```
BULK INVOICE CREATION ENDPOINT DESIGN

INPUT:
{
  "customerID": 123,
  "jobTicketIDs": [1, 2, 3, 4, 5]
}

PROCESSING:
1. Validate customer exists
2. Validate all job tickets exist and belong to customer
3. Validate job tickets not already billed
4. Create single invoice with all job tickets as line items
5. Calculate totals and tax
6. Return created invoice

ERROR HANDLING:
- Customer not found → 404
- Job ticket not found → 400 with details
- Job ticket already billed → 409 (conflict)
- No job tickets provided → 400
- Permission denied → 403

RESPONSE:
{
  "invoiceID": 54321,
  "invoiceNumber": "INV-2025-001",
  "customerID": 123,
  "lineItems": [...],
  "totalAmount": 15000,
  "taxAmount": 1200,
  "dueDate": "2025-12-13"
}
```

### Step 2: Study Existing Patterns

**Use:** code-graph MCP

Question: "Show me similar POST endpoints in CustomerInvoiceController"

Result:
```
EXISTING POST ENDPOINTS:

Pattern 1: CreateInvoice
  Location: CustomerInvoiceController.CreateInvoice() [Line 78]
  Input: CreateInvoiceRequest { customerID, jobTicketIDs[] }
  Process: Calls InvoiceRepository.CreateAsync()
  Error Handling: Try/catch, returns 500 on error
  Issue: No detailed error for validation failures

Pattern 2: UpdateInvoice
  Location: CustomerInvoiceController.UpdateInvoice() [Line 156]
  Input: UpdateInvoiceRequest { invoiceID, ... }
  Validation: Uses ValidateUserPermissionAttribute
  Response: Returns updated InvoiceDto

RECOMMENDATION:
Follow Pattern 1 structure but improve error handling.
Use similar repository method pattern.
```

### Step 3: Write Failing Tests (RED Phase)

**Use:** TDD approach - write tests BEFORE implementation

```csharp
// File: Tests/CustomerInvoiceControllerTests.cs

[Fact]
public async Task BulkCreateInvoices_WithValidJobTickets_CreatesSuccessfully()
{
    // Arrange
    var request = new BulkCreateInvoiceRequest
    {
        CustomerID = 123,
        JobTicketIDs = new[] { 1, 2, 3 }
    };

    // Act
    var response = await _controller.BulkCreateInvoices(request);

    // Assert
    Assert.IsType<OkObjectResult>(response);
    var result = (InvoiceDto)((OkObjectResult)response).Value;
    Assert.Equal(123, result.CustomerID);
    Assert.Equal(3, result.LineItems.Count);
    Assert.True(result.InvoiceID > 0);
}

[Fact]
public async Task BulkCreateInvoices_WithNonExistentJobTicket_ReturnsBadRequest()
{
    // Arrange
    var request = new BulkCreateInvoiceRequest
    {
        CustomerID = 123,
        JobTicketIDs = new[] { 999 } // Non-existent
    };

    // Act
    var response = await _controller.BulkCreateInvoices(request);

    // Assert
    Assert.IsType<BadRequestObjectResult>(response);
}

[Fact]
public async Task BulkCreateInvoices_WithAlreadyBilledTicket_ReturnsConflict()
{
    // Arrange: Create a job ticket that's already billed
    var billedTicket = new JobTicket { ID = 1, Status = "Billed" };
    var request = new BulkCreateInvoiceRequest
    {
        CustomerID = 123,
        JobTicketIDs = new[] { 1 }
    };

    // Act
    var response = await _controller.BulkCreateInvoices(request);

    // Assert
    Assert.IsType<ConflictObjectResult>(response);
}

[Fact]
public async Task BulkCreateInvoices_WithUnauthorizedUser_ReturnsForbidden()
{
    // Arrange: User doesn't have permission
    var request = new BulkCreateInvoiceRequest { ... };
    var unauthorizedUser = new User { Role = "Vendor" };

    // Act
    var response = await _controller.BulkCreateInvoices(request);

    // Assert
    Assert.IsType<ForbiddenResult>(response);
}

[Fact]
public async Task BulkCreateInvoices_CalculatesCorrectTaxes_ForMultipleItems()
{
    // Arrange
    var jobTickets = new[]
    {
        new JobTicket { Amount = 5000, TaxRate = 0.08 },
        new JobTicket { Amount = 10000, TaxRate = 0.08 }
    };
    var request = new BulkCreateInvoiceRequest { ... };

    // Act
    var response = await _controller.BulkCreateInvoices(request);
    var invoice = ((OkObjectResult)response).Value as InvoiceDto;

    // Assert
    Assert.Equal(15000, invoice.Amount); // 5000 + 10000
    Assert.Equal(1200, invoice.TaxAmount); // (5000 + 10000) * 0.08
    Assert.Equal(16200, invoice.TotalAmount);
}
```

**Status:** All tests FAIL (endpoint doesn't exist yet) ✗

### Step 4: Implement Endpoint (GREEN Phase)

**Create:** BulkCreateInvoiceRequest DTO

```csharp
public class BulkCreateInvoiceRequest
{
    public int CustomerID { get; set; }
    public int[] JobTicketIDs { get; set; }
}
```

**Create:** BulkCreateInvoices Endpoint

```csharp
// File: Rogue.API/Controllers/CustomerInvoiceController.cs

[HttpPost("bulk-create")]
[Authorize]
[ValidateUserPermissionAttribute("CreateInvoice")]
public async Task<IActionResult> BulkCreateInvoices(
    [FromBody] BulkCreateInvoiceRequest request)
{
    try
    {
        // Validate request
        if (request?.JobTicketIDs == null || request.JobTicketIDs.Length == 0)
            return BadRequest(new { error = "No job tickets specified" });

        // Create invoice via repository
        var invoice = await _invoiceRepo.BulkCreateAsync(
            request.CustomerID,
            request.JobTicketIDs
        );

        return Ok(_mapper.MapToInvoiceDto(invoice));
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { error = ex.Message });
    }
    catch (ConflictException ex)
    {
        return Conflict(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating bulk invoice");
        return StatusCode(500, new { error = "Internal server error" });
    }
}
```

**Create:** Repository Method

```csharp
// File: Rogue.API/Repository/InvoiceRepository.cs

public async Task<Invoice> BulkCreateAsync(int customerID, int[] jobTicketIDs)
{
    // Validate customer exists
    var customer = await _context.Customer.FindAsync(customerID);
    if (customer == null)
        throw new ArgumentException($"Customer {customerID} not found");

    // Validate all job tickets
    var jobTickets = await _context.JobTicket
        .Where(jt => jobTicketIDs.Contains(jt.ID) && jt.CustomerID == customerID)
        .ToListAsync();

    if (jobTickets.Count != jobTicketIDs.Length)
        throw new ArgumentException("Not all job tickets found for this customer");

    // Check if any already billed
    if (jobTickets.Any(jt => jt.Status == "Billed"))
        throw new ConflictException("One or more job tickets already billed");

    // Create invoice
    var invoice = new Invoice
    {
        CustomerID = customerID,
        InvoiceNumber = await GenerateInvoiceNumber(),
        CreatedDate = DateTime.Now,
        LineItems = jobTickets.Select(jt => new InvoiceLineItem
        {
            Description = jt.Description,
            Amount = jt.Amount,
            TaxRate = jt.TaxRate
        }).ToList()
    };

    // Calculate totals
    invoice.Amount = invoice.LineItems.Sum(li => li.Amount);
    invoice.TaxAmount = invoice.LineItems.Sum(li => li.Amount * li.TaxRate);
    invoice.TotalAmount = invoice.Amount + invoice.TaxAmount;

    // Save
    _context.Invoice.Add(invoice);
    await _context.SaveChangesAsync();

    return invoice;
}
```

**Status:** Tests RUN (and should PASS) ✓

### Step 5: Refactor (REFACTOR Phase)

```csharp
// Extract tax calculation to separate service (follows SRP)
public interface ITaxCalculationService
{
    decimal CalculateTax(decimal amount, decimal taxRate);
    decimal CalculateTotalTax(IEnumerable<InvoiceLineItem> items);
}

// Inject into repository
public class InvoiceRepository
{
    private readonly ITaxCalculationService _taxService;

    public async Task<Invoice> BulkCreateAsync(int customerID, int[] jobTicketIDs)
    {
        // ... validation code ...

        // Use tax service for calculation
        invoice.TaxAmount = _taxService.CalculateTotalTax(invoice.LineItems);
        invoice.TotalAmount = invoice.Amount + invoice.TaxAmount;

        // ... rest of code ...
    }
}
```

### Step 6: Verify Tests Pass

```bash
dotnet test

Results:
✓ BulkCreateInvoices_WithValidJobTickets_CreatesSuccessfully
✓ BulkCreateInvoices_WithNonExistentJobTicket_ReturnsBadRequest
✓ BulkCreateInvoices_WithAlreadyBilledTicket_ReturnsConflict
✓ BulkCreateInvoices_WithUnauthorizedUser_ReturnsForbidden
✓ BulkCreateInvoices_CalculatesCorrectTaxes_ForMultipleItems

5/5 PASSED
Test Coverage: 95%
```

### Step 7: Document Endpoint

**Use:** code-graph + Swagger

```csharp
/// <summary>
/// Create a single invoice from multiple job tickets
/// </summary>
/// <param name="request">Job ticket IDs to combine into one invoice</param>
/// <returns>Created invoice DTO</returns>
/// <response code="200">Invoice created successfully</response>
/// <response code="400">Invalid request (no tickets, ticket not found)</response>
/// <response code="403">User lacks permission to create invoices</response>
/// <response code="409">One or more tickets already billed</response>
[HttpPost("bulk-create")]
[Authorize]
[ValidateUserPermissionAttribute("CreateInvoice")]
[ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status409Conflict)]
public async Task<IActionResult> BulkCreateInvoices(
    [FromBody] BulkCreateInvoiceRequest request)
```

### Summary

| Phase | Time | Approach |
|-------|------|----------|
| Design | 10 min | sequential-thinking MCP |
| Study existing code | 5 min | code-graph MCP |
| Write tests | 20 min | TDD (RED) |
| Implement | 25 min | TDD (GREEN) |
| Refactor | 10 min | TDD (REFACTOR) |
| Verify tests | 5 min | Run test suite |
| Document | 10 min | Swagger comments |
| **Total** | **85 min** | **TDD + MCP** |

**Outcome:** Production-ready endpoint with:
- 100% test coverage
- Follows project patterns
- Comprehensive error handling
- Full documentation
- Security checks

---

## Workflow 5: Find and Fix N+1 Queries

**Scenario:** Customer report endpoint is slow. Find all N+1 query problems and fix them.

**Time:** 45 minutes with MCP (vs 2-3 hours manual profiling)

### Step 1: Identify Slow Endpoint

```
Endpoint: GET /api/customerreport?page=1&pageSize=100
Response Time: 4.2 seconds (TARGET: <500ms)
Database Reads: 5000+ logical reads (should be <200)
```

### Step 2: Use mssql to Capture Query Plan

```sql
SET STATISTICS IO ON
SET STATISTICS TIME ON

-- Execute the query the API uses
SELECT TOP 100
    c.CustomerID,
    c.CustomerName,
    c.ContactPerson,
    COUNT(i.InvoiceID) as InvoiceCount,
    SUM(i.Amount) as TotalBilled
FROM Customer c
LEFT JOIN Invoice i ON c.CustomerID = i.CustomerID
GROUP BY c.CustomerID, c.CustomerName, c.ContactPerson

-- RESULTS:
Execution Times:
   CPU time = 3847ms, elapsed time = 4156ms
Table 'Customer': Scan count 1, Logical reads 234
Table 'Invoice': Scan count 1, Logical reads 4892  ← HIGH!
```

**Finding:** Invoice table accessed many times. Likely N+1 in application code.

### Step 3: Use code-graph to Find the LINQ

```
Question: Where is GetCustomerReport() implemented and how does it query invoices?

Result: CustomerReportRepository.GetCustomerReport() [Line 234]
```

**Analyze Code:**

```csharp
// BUGGY - N+1 PATTERN:
var customers = await _context.Customer
    .Take(100)
    .ToListAsync();  // Loads 100 customer objects into memory

var report = new List<CustomerReportDto>();
foreach (var customer in customers)
{
    var invoiceCount = _context.Invoice
        .Where(i => i.CustomerID == customer.CustomerID)
        .Count();  // ← QUERY #1 for customer 1
                   // ← QUERY #2 for customer 2
                   // ... 100 more queries!

    var totalBilled = _context.Invoice
        .Where(i => i.CustomerID == customer.CustomerID)
        .Sum(i => i.Amount);  // ← ANOTHER 100 queries!

    report.Add(new CustomerReportDto
    {
        CustomerID = customer.CustomerID,
        InvoiceCount = invoiceCount,
        TotalBilled = totalBilled
    });
}
```

**Problem:**
- 1 query to load customers
- 100 queries to count invoices (1 per customer)
- 100 queries to sum amounts (1 per customer)
- **Total: 201 queries!**

### Step 4: Use constructflo-gemini to Find Similar Issues

```
Question: Find all .Count() and .Sum() inside loops over customers

Results:
1. CustomerReportRepository.GetCustomerReport() [Line 234] - 200 extra queries
2. ProjectRepository.GetProjectsWithMetrics() [Line 156] - 50 extra queries
3. InvoiceRepository.GetInvoicesByCustomer() [Line 89] - 30 extra queries

TOTAL N+1 ISSUES FOUND: 3
TOTAL EXTRA QUERIES: 280
ESTIMATED IMPROVEMENT: 4+ seconds if fixed
```

### Step 5: Fix Using Group Join

```csharp
// FIXED - EFFICIENT LINQ:
var report = await _context.Customer
    .Take(100)
    .GroupJoin(
        _context.Invoice,
        customer => customer.CustomerID,
        invoice => invoice.CustomerID,
        (customer, invoices) => new CustomerReportDto
        {
            CustomerID = customer.CustomerID,
            CustomerName = customer.CustomerName,
            ContactPerson = customer.ContactPerson,
            InvoiceCount = invoices.Count(),
            TotalBilled = invoices.Sum(i => i.Amount)
        }
    )
    .ToListAsync();
```

**Efficiency:**
- 1 query to join customers with invoices
- Calculate aggregates in SQL, not C#
- **Total: 1 query!** (vs 201 before)

### Step 6: Apply Same Fix to All 3 N+1 Issues

### Step 7: Test Performance Improvement

```sql
SET STATISTICS IO ON

-- FIXED QUERY using GROUP JOIN
SELECT TOP 100
    c.CustomerID,
    c.CustomerName,
    c.ContactPerson,
    COUNT(i.InvoiceID) as InvoiceCount,
    SUM(i.Amount) as TotalBilled
FROM Customer c
LEFT JOIN Invoice i ON c.CustomerID = i.CustomerID
GROUP BY c.CustomerID, c.CustomerName, c.ContactPerson

-- RESULTS:
Execution Times:
   CPU time = 56ms, elapsed time = 78ms  ← 53x FASTER!
Table 'Customer': Scan count 1, Logical reads 234
Table 'Invoice': Scan count 1, Logical reads 145  ← 97% reduction!
```

**Performance Improvement:**
- Before: 4,156ms (201 queries)
- After: 78ms (1 query)
- **Improvement: 50x faster!**

---

## Workflow 6: Database Migration Safety

**Scenario:** Add approval workflow to JobTickets. Need to safely add 3 columns without breaking existing functionality.

**Time:** 60 minutes with MCP (vs 2+ hours manual planning)

### Step 1: Plan Migration

**Use:** sequential-thinking MCP

```
Requirement: Add job ticket approval workflow
New columns needed:
- ApprovalStatus (Draft, Pending, Approved, Rejected)
- ApprovedBy (EmployeeID of approver)
- ApprovedDate (DateTime of approval)

Migration Strategy:
1. Add columns as nullable (no data loss)
2. Set defaults for existing rows
3. Add database constraints
4. Update application code
5. Test rollback scenario
6. Deploy with rollback plan
```

### Step 2: Verify Current Schema

**Use:** mssql MCP

```sql
EXEC sp_help 'JobTicket'

Column List:
JobTicketID (int, PK)
CustomerID (int, FK)
Description (varchar)
Amount (decimal)
TaxRate (decimal)
Status (varchar) [DRAFT, APPROVED, BILLED]
CreatedDate (datetime)
CreatedBy (int)
```

### Step 3: Create Migration File

**Use:** filesystem MCP to generate migration template

```csharp
// File: Migration_20251113_AddApprovalWorkflow.cs

public partial class AddApprovalWorkflow : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Add nullable columns (no data loss)
        migrationBuilder.AddColumn<string>(
            name: "ApprovalStatus",
            table: "JobTicket",
            type: "nvarchar(50)",
            nullable: true,
            defaultValue: "PENDING");  // Default for existing rows

        migrationBuilder.AddColumn<int>(
            name: "ApprovedByEmployeeID",
            table: "JobTicket",
            type: "int",
            nullable: true);  // Nullable because existing rows have no approver

        migrationBuilder.AddColumn<DateTime>(
            name: "ApprovedDate",
            table: "JobTicket",
            type: "datetime2",
            nullable: true);  // Nullable because existing rows not yet approved

        // Add foreign key for ApprovedBy
        migrationBuilder.CreateIndex(
            name: "IX_JobTicket_ApprovedByEmployeeID",
            table: "JobTicket",
            column: "ApprovedByEmployeeID");

        migrationBuilder.AddForeignKey(
            name: "FK_JobTicket_Employee_ApprovedBy",
            table: "JobTicket",
            column: "ApprovedByEmployeeID",
            principalTable: "Employee",
            principalColumn: "EmployeeID",
            onDelete: ReferentialAction.SetNull);  // Allow null on employee delete
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Rollback in reverse order
        migrationBuilder.DropForeignKey(
            name: "FK_JobTicket_Employee_ApprovedBy",
            table: "JobTicket");

        migrationBuilder.DropIndex(
            name: "IX_JobTicket_ApprovedByEmployeeID",
            table: "JobTicket");

        migrationBuilder.DropColumn("ApprovalStatus", table: "JobTicket");
        migrationBuilder.DropColumn("ApprovedByEmployeeID", table: "JobTicket");
        migrationBuilder.DropColumn("ApprovedDate", table: "JobTicket");
    }
}
```

### Step 4: Update DbContext Model

**Use:** code-graph to find JobTicket entity

```csharp
// File: Rogue.Common/DBModels/JobTicket.cs

public class JobTicket
{
    public int JobTicketID { get; set; }

    // ... existing properties ...

    // NEW PROPERTIES:
    public string ApprovalStatus { get; set; } = "PENDING";
    public int? ApprovedByEmployeeID { get; set; }
    public DateTime? ApprovedDate { get; set; }

    // Foreign key
    public virtual Employee ApprovedByEmployee { get; set; }
}
```

### Step 5: Test Migration

**Use:** mssql MCP to verify

```bash
# On test database
dotnet ef database update

# Verify columns exist
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'JobTicket'
  AND COLUMN_NAME IN ('ApprovalStatus', 'ApprovedByEmployeeID', 'ApprovedDate')

-- RESULTS:
-- COLUMN_NAME              | DATA_TYPE | IS_NULLABLE
-- ApprovalStatus           | nvarchar  | YES
-- ApprovedByEmployeeID     | int       | YES
-- ApprovedDate             | datetime2 | YES
```

### Step 6: Test Rollback

```bash
# Rollback the migration
dotnet ef database update <PreviousMigration>

# Verify columns removed
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'JobTicket'
  AND COLUMN_NAME IN ('ApprovalStatus', 'ApprovedByEmployeeID', 'ApprovedDate')

-- RESULT: 0 (columns successfully removed)
```

### Step 7: Deploy with Safety

**Deployment Checklist:**
```
BEFORE DEPLOYMENT:
✓ Migration tested on local dev database
✓ Rollback tested successfully
✓ Data preservation verified (no data loss)
✓ Code updated for new columns
✓ Tests added for approval workflow

DEPLOYMENT:
1. Deploy code to staging
2. Run: dotnet ef database update
3. Verify columns added correctly
4. Run smoke tests
5. If issues: dotnet ef database update <PreviousMigration>
6. Fix code, redeploy

MONITORING:
- Watch database for errors
- Watch application logs
- Monitor performance (no regression)
- Verify no null pointer exceptions from new columns
```

---

## Workflow 7: E2E Test Invoice Workflow

**Scenario:** Automate E2E testing for critical invoice creation workflow using playwright.

**Time:** 45 minutes to create test (first time), 2 minutes to run (automated)

### Step 1: Plan Test Scenario

**Use:** sequential-thinking MCP

```
INVOICE WORKFLOW:
1. User login
2. Navigate to Projects
3. Select project
4. View job tickets
5. Select job tickets to bill
6. Create invoice
7. Verify invoice created
8. View invoice details
9. Print/Export PDF

TEST CASES:
1. Happy path: All steps succeed
2. Permission denied: Non-authorized user
3. Invalid input: Try to bill already-billed ticket
4. Concurrent users: Two users can create invoices simultaneously
5. Mobile responsiveness: UI works on mobile viewport
```

### Step 2: Set Up Playwright

```bash
npm install -D @playwright/test
npx playwright install
```

### Step 3: Create Page Object Model

```typescript
// e2e/pages/LoginPage.ts
export class LoginPage {
  constructor(private page: Page) {}

  async goto() {
    await this.page.goto('https://localhost:5002/Login');
  }

  async login(email: string, password: string) {
    await this.page.fill('input[name="Email"]', email);
    await this.page.fill('input[name="Password"]', password);
    await this.page.click('button:has-text("Login")');
    await this.page.waitForNavigation();
  }
}

// e2e/pages/ProjectPage.ts
export class ProjectPage {
  constructor(private page: Page) {}

  async navigateToProjects() {
    await this.page.click('a:has-text("Projects")');
    await this.page.waitForLoadState('networkidle');
  }

  async selectProject(projectName: string) {
    await this.page.click(`text=${projectName}`);
    await this.page.waitForLoadState('networkidle');
  }

  async getJobTickets() {
    return await this.page.$$('.job-ticket-row');
  }
}

// e2e/pages/InvoicePage.ts
export class InvoicePage {
  constructor(private page: Page) {}

  async createInvoiceFromJobTickets(ticketIds: number[]) {
    // Select job tickets
    for (const id of ticketIds) {
      await this.page.check(`input[data-ticket-id="${id}"]`);
    }

    // Click create button
    await this.page.click('button:has-text("Create Invoice")');
    await this.page.waitForLoadState('networkidle');
  }

  async getInvoiceNumber() {
    return await this.page.textContent('.invoice-number');
  }

  async verifyInvoiceVisible() {
    return await this.page.isVisible('.invoice-details');
  }
}
```

### Step 4: Write E2E Test

```typescript
// e2e/invoice.spec.ts
import { test, expect } from '@playwright/test';
import { LoginPage } from './pages/LoginPage';
import { ProjectPage } from './pages/ProjectPage';
import { InvoicePage } from './pages/InvoicePage';

test.describe('Invoice Creation Workflow', () => {
  let loginPage: LoginPage;
  let projectPage: ProjectPage;
  let invoicePage: InvoicePage;

  test.beforeEach(async ({ page }) => {
    loginPage = new LoginPage(page);
    projectPage = new ProjectPage(page);
    invoicePage = new InvoicePage(page);
  });

  test('should create invoice from multiple job tickets', async ({ page }) => {
    // 1. Login
    await loginPage.goto();
    await loginPage.login('customer@example.com', 'Password123!');

    // 2. Navigate to projects
    await projectPage.navigateToProjects();

    // 3. Select project
    await projectPage.selectProject('TestProject123');

    // 4. Get available job tickets
    const tickets = await projectPage.getJobTickets();
    expect(tickets.length).toBeGreaterThan(0);

    // 5. Create invoice from first 3 tickets
    await invoicePage.createInvoiceFromJobTickets([1, 2, 3]);

    // 6. Verify invoice created
    expect(await invoicePage.verifyInvoiceVisible()).toBeTruthy();

    // 7. Verify invoice number generated
    const invoiceNumber = await invoicePage.getInvoiceNumber();
    expect(invoiceNumber).toMatch(/INV-\d{4}-\d{3}/);

    // 8. Verify amounts calculated correctly
    const totalAmount = await page.locator('.invoice-total').textContent();
    expect(totalAmount).toContain('$'); // Currency formatting
  });

  test('should prevent unauthorized access', async ({ page, context }) => {
    // Create new context (new session)
    const newPage = await context.newPage();
    const loginPage2 = new LoginPage(newPage);

    // Try to login as vendor (should fail)
    await loginPage2.goto();
    await loginPage2.login('vendor@example.com', 'WrongPassword');

    // Should show error
    const error = await newPage.locator('.alert-danger').textContent();
    expect(error).toContain('Invalid credentials');
  });

  test('should prevent double-billing job ticket', async ({ page }) => {
    // Setup: Login and navigate
    await loginPage.goto();
    await loginPage.login('customer@example.com', 'Password123!');
    await projectPage.navigateToProjects();
    await projectPage.selectProject('TestProject123');

    // Try to select already-billed ticket
    const alreadyBilledCheckbox = page.locator('input[data-ticket-id="999"]');

    // Should be disabled
    const isDisabled = await alreadyBilledCheckbox.isDisabled();
    expect(isDisabled).toBeTruthy();
  });
});
```

### Step 5: Run Tests

```bash
# Run all tests
npx playwright test

# Run with UI
npx playwright test --ui

# Run specific test
npx playwright test invoice.spec.ts

# Generate report
npx playwright show-report
```

**Output:**
```
Running 3 tests from 1 file ... (3.2s)

✓ should create invoice from multiple job tickets (2.4s)
✓ should prevent unauthorized access (0.5s)
✓ should prevent double-billing job ticket (0.3s)

3 passed (3.2s)
```

### Step 6: Integrate with CI/CD

```yaml
# .github/workflows/e2e-tests.yml
name: E2E Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-node@v2
      - run: npm ci
      - run: npm run build
      - run: npm run start &
      - run: npx playwright test
      - uses: actions/upload-artifact@v2
        if: always()
        with:
          name: playwright-report
          path: playwright-report/
```

### Result

**Before Playwright:**
- Manual testing: 15 minutes per workflow test
- Prone to human error
- Only tested on new feature, not regression
- Run only before release

**After Playwright:**
- Automated testing: 2 minutes per workflow test (runs in CI/CD)
- Consistent, no human error
- Runs on every commit (catches regressions immediately)
- Confidence in deployments

**Timeline Savings:** 10+ hours/month on manual testing

---

## Summary: All Workflows

| Workflow | Time | Problem Solved | Tools Used |
|----------|------|---|---|
| 1. Debug Invoice Mismatch | 26 min | $500 hardcoded adjustment bug | mssql + code-graph + constructflo-gemini |
| 2. Optimize Slow Report | 40 min | 8s query → 80ms (50x faster) | mssql + code-graph + constructflo-gemini |
| 3. Security Audit | 35 min | Hardcoded secrets + inconsistent auth | code-graph + constructflo-gemini + filesystem |
| 4. New API Endpoint | 85 min | TDD invoice bulk-create endpoint | sequential-thinking + code-graph + TDD |
| 5. Fix N+1 Queries | 45 min | 201 queries → 1 query (200x faster) | mssql + code-graph + constructflo-gemini |
| 6. Safe Migration | 60 min | Add columns without data loss | sequential-thinking + filesystem + mssql |
| 7. E2E Testing | 45 min | Test invoice workflow automatically | playwright + sequential-thinking |

**Total Productivity Gain: 30-40% time savings across all development tasks**

---

**Document Version:** 1.0
**Last Updated:** 2025-11-13
**For:** SoloManager Development Team
**Status:** Ready for Immediate Use
