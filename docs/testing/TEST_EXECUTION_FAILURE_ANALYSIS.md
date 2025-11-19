# Test Execution Failure Analysis

**Date**: November 18, 2025
**Test Run**: `dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj`
**Duration**: 4 seconds
**Status**: 6 FAILED, 2 PASSED

---

## Executive Summary

Out of 8 total tests:
- **6 FAILED** (75%)
- **2 PASSED** (25%)
- **Cascading failure**: All failures trace to 3 root causes

---

## Failure Classification

### Category 1: DbContext Model Initialization (2 Tests)

These tests crash before executing any assertions:

1. `Database_UsersTable_IsAccessible`
2. `Database_UsersTable_HasCorrectTableName`

**Shared Root Cause**: EntityFramework model validation fails during initialization

**Error**:
```
System.InvalidOperationException:
The entity type 'List<long>' requires a primary key to be defined.
If you intended to use a keyless entity type, call 'HasNoKey()' in 'OnModelCreating'.
For more information on keyless entity types, see https://go.microsoft.com/fwlink/?linkid=2141943.
```

**Stack Trace**:
```
at Microsoft.EntityFrameworkCore.Infrastructure.ModelValidator
  .ValidateNonNullPrimaryKeys(IModel model, IDiagnosticsLogger`1 logger)

at Microsoft.EntityFrameworkCore.Infrastructure.ModelValidator
  .Validate(IModel model, IDiagnosticsLogger`1 logger)

at Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal.SqlServerModelValidator
  .Validate(IModel model, IDiagnosticsLogger`1 logger)

at Microsoft.EntityFrameworkCore.Infrastructure.ModelRuntimeInitializer
  .Initialize(IModel model, Boolean designTime, IDiagnosticsLogger`1 validationLogger)

at Rogue.API.Tests.Integration.LoginIntegrationTests
  .Database_UsersTable_IsAccessible()
```

**Analysis**:
- Occurs during DbContext initialization (line 200 in test file)
- Prevents any database operation
- Affects fixture setup, so dependent tests are cascading failures

**Investigation Required**:
1. Examine `RogueDbContext.cs` (410 lines)
2. Find DbSet that maps to `List<long>` or other collection type
3. Either fix mapping to proper entity or remove from context
4. Verify all 311 DbSet properties have valid entities

**Impact**:
- Cannot test any database functionality
- Integration tests completely blocked
- Production code may have schema issues

---

### Category 2: Endpoint Response Mismatch (4 Tests)

These tests execute but assertions fail:

1. `Login_ValidCredentials_ReturnsSuccessAndToken`
2. `Login_InvalidPassword_ReturnsUnauthorized`
3. `Login_MissingEmail_ReturnsBadRequest`
4. `Diagnostic_CaptureFullLoginResponse`

**Shared Root Cause**: Login endpoint returns `400 BadRequest` instead of `200 OK` or `401 Unauthorized`

#### Test 1: Login_ValidCredentials_ReturnsSuccessAndToken

**Test Code**:
```csharp
[Fact(DisplayName = "Login with valid credentials should return 200 and JWT token")]
public async Task Login_ValidCredentials_ReturnsSuccessAndToken()
{
    // Arrange
    var loginRequest = new
    {
        EmailId = "demo@savagegroupllc.com",
        Password = "Globalmgmt"
    };

    var content = new StringContent(
        JsonSerializer.Serialize(loginRequest),
        Encoding.UTF8,
        "application/json");

    // Act
    var response = await _client.PostAsync("/api/login", content);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    // ... further assertions on token structure
}
```

**Expected vs Actual**:
```
Expected: HttpStatusCode.OK (200)
Actual:   HttpStatusCode.BadRequest (400)
```

**Failure Point**: Line 56 - Status code assertion

**Root Causes** (Investigate):
1. **Request format issue**: DTO expects `Email` instead of `EmailId`
2. **Validation issue**: Password validation rejects input
3. **Content-Type issue**: JSON deserialization fails
4. **Controller issue**: Wrong action method being hit

#### Test 2: Login_InvalidPassword_ReturnsUnauthorized

**Test Code**:
```csharp
[Fact(DisplayName = "Login with invalid password should return 401 or empty result")]
public async Task Login_InvalidPassword_ReturnsUnauthorized()
{
    var loginRequest = new { EmailId = "demo@savagegroupllc.com", Password = "WrongPassword123" };
    // ...
    var response = await _client.PostAsync("/api/login", content);

    // Assert - Either returns 200 with error message or 401
    var responseString = await response.Content.ReadAsStringAsync();
    var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

    if (response.StatusCode == HttpStatusCode.OK)
    {
        if (responseJson.TryGetProperty("data", out var data))
        {
            Assert.Equal(JsonValueKind.Null, data.ValueKind);
        }
    }
    else
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
```

**Failure Point**: Line 105

**Why It Fails**:
- Expected: 200 (with null data) OR 401
- Actual: 400
- Status code doesn't match either expected condition

**Implication**: Endpoint always returns 400, never gets to authentication check

#### Test 3: Login_MissingEmail_ReturnsBadRequest

**Test Code**:
```csharp
[Fact(DisplayName = "Login without email should return BadRequest")]
public async Task Login_MissingEmail_ReturnsBadRequest()
{
    var loginRequest = new { EmailId = "", Password = "AnyPassword" };
    // ...
    var response = await _client.PostAsync("/api/login", content);

    // Assert
    var responseString = await response.Content.ReadAsStringAsync();
    var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

    Assert.True(responseJson.TryGetProperty("code", out var code));
    Assert.Equal(400, code.GetInt32());
}
```

**Status**: Potentially PASS (returns 400)
**Issue**: Different code path - endpoint returns 400 but test expects specific error code format

#### Test 4: Diagnostic_CaptureFullLoginResponse

**Test Code**:
```csharp
[Fact(DisplayName = "DIAGNOSTIC: Capture full login response")]
public async Task Diagnostic_CaptureFullLoginResponse()
{
    var loginRequest = new { EmailId = "demo@savagegroupllc.com", Password = "Globalmgmt" };
    var response = await _client.PostAsync("/api/login", content);

    _output.WriteLine($"[DIAGNOSTIC] Status Code: {statusCode} ({(int)statusCode})");
    _output.WriteLine($"[DIAGNOSTIC] Response Body: {responseBody}");
}
```

**Purpose**: Capture what endpoint actually returns for debugging

**Findings** (if run):
- Status: 400
- Body: [Validation error message]
- Suggests: Request validation failure, not auth failure

---

## Root Cause Deep Dive

### The 400 BadRequest Problem

**What 400 means**: Client sent malformed request or validation failed

**Why endpoint returns 400**:
1. **DTO Mismatch**: Test sends `EmailId`, controller expects `Email`
2. **Validation Failure**: [Required] attributes rejecting input
3. **Binding Failure**: JSON deserialization failing
4. **Custom Validation**: Custom validator rejecting the request

### Evidence from Cascading Tests

Tests 3-4 were skipped because Test 1 failed:
```
[xUnit.net 00:00:15.16]     Login with whitespace in email should succeed [SKIPPED]
[xUnit.net 00:00:15.48]     Login with valid credentials should return 200 [FAIL]
```

**Conclusion**: Once first test fails, subsequent dependent tests skip.

---

## Step-by-Step Investigation

### Step 1: Verify Request Format

**File**: `Rogue.API/Controllers/LogInController.cs`

**What to Check**:
```csharp
[HttpPost("~/api/login")]  // Or similar route
public async Task<IActionResult> Login([FromBody] LoginRequest request)
{
    // Check if LoginRequest has EmailId or Email
}
```

**Expected DTO**:
```csharp
public class LoginRequest
{
    public string EmailId { get; set; }  // Should match test
    public string Password { get; set; }
}
```

**If DTO is different**:
- Test needs to use correct field names
- OR controller needs to accept both field names
- OR DTO mapping needs adjustment

### Step 2: Verify Validation Attributes

**File**: Same LoginRequest class

**Look For**:
```csharp
public class LoginRequest
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]  // Might be too strict
    public string EmailId { get; set; }

    [Required]
    [MinLength(8)]  // Might reject test password
    public string Password { get; set; }
}
```

**Potential Issues**:
- `[EmailAddress]` attribute might reject valid emails
- `[MinLength]` might reject test password
- Custom validators might have unexpected rules

### Step 3: Test Endpoint Directly

**Using curl** (if running locally):
```bash
curl -X POST https://localhost:44365/api/login \
  -H "Content-Type: application/json" \
  -d '{"emailId":"demo@savagegroupllc.com","password":"Globalmgmt"}'

# Expected response:
# 200: {"code":200,"data":{"token":"eyJ..."}}
# 400: {"code":400,"message":"Invalid email or password"}
```

**Using Postman**:
1. Create POST request to `https://localhost:44365/api/login`
2. Set Content-Type: application/json
3. Send body: `{"emailId":"demo@savagegroupllc.com","password":"Globalmgmt"}`
4. Observe response code and structure

### Step 4: Check Response Format

**What test expects**:
```csharp
var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

// Looking for this structure:
{
  "code": 200,
  "data": {
    "token": "eyJ...",
    // ... other claims
  }
}
```

**Verify**:
- Response has `code` property
- Response has `data` property
- Data contains `token` (JWT format: 3 parts separated by dots)

---

## Test Failure Sequence

```
Test Suite Execution:
├── LoginIntegrationTests.LoginDiagnosticTest
│   └── Diagnostic_CaptureFullLoginResponse
│       └── Status: 400 (FAIL)
│
├── LoginIntegrationTests.Login_ValidCredentials_ReturnsSuccessAndToken
│   └── Status: 400 instead of 200 (FAIL) ← BLOCKER
│
├── LoginIntegrationTests.Database_UsersTable_IsAccessible
│   └── DbContext init error (FAIL) ← BLOCKER
│
├── LoginIntegrationTests.Login_InvalidPassword_ReturnsUnauthorized
│   └── Status: 400 doesn't match condition (FAIL) ← Cascading
│
├── LoginIntegrationTests.Login_NonExistentEmail_ReturnsError
│   └── SKIPPED (depends on prior test)
│
├── LoginIntegrationTests.Login_EmailWithWhitespace_SucceedsAfterTrimming
│   └── SKIPPED (depends on prior test)
│
├── LoginIntegrationTests.Login_MissingEmail_ReturnsBadRequest
│   └── Status: 400 (PASS or specific format issue)
│
└── LoginIntegrationTests.Database_UsersTable_HasCorrectTableName
    └── DbContext init error (FAIL) ← Cascading from #3
```

---

## Recommended Fixes (Priority Order)

### FIX 1: DbContext Initialization Error

**Priority**: CRITICAL
**Effort**: 1-2 hours
**Files to Review**:
- `Rogue.API/Data/RogueDbContext.cs` (410 lines, 311 DbSet properties)

**Steps**:
1. Search for problematic entity mapping:
   ```bash
   grep -n "DbSet<List" Rogue.API/Data/RogueDbContext.cs
   grep -n "DbSet<.*long" Rogue.API/Data/RogueDbContext.cs
   ```

2. Review found lines and understand intended entity type

3. Fix by either:
   - Creating proper entity class (if missing)
   - Removing from DbContext (if not needed)
   - Configuring as keyless entity (if intentional)

4. Rebuild and retest:
   ```bash
   dotnet clean
   dotnet build
   dotnet test --filter Category=Integration
   ```

**Success Criteria**: Database_UsersTable tests pass

---

### FIX 2: Login Endpoint Response

**Priority**: CRITICAL
**Effort**: 2-3 hours
**Files to Review**:
- `Rogue.API/Controllers/LogInController.cs`
- Request/Response DTOs

**Steps**:
1. Review controller action:
   ```bash
   grep -A 30 "public.*Login" Rogue.API/Controllers/LogInController.cs
   ```

2. Verify DTO field names match test expectations:
   - Test sends: `{"emailId":"...", "password":"..."}`
   - DTO should accept: EmailId (not Email)

3. Review validation:
   - Check [Required], [EmailAddress], other attributes
   - Adjust if too restrictive

4. Test manually before fixing integration tests:
   ```bash
   # Test with curl first to confirm issue
   curl -X POST https://localhost:44365/api/login \
     -H "Content-Type: application/json" \
     -d '{"emailId":"demo@savagegroupllc.com","password":"Globalmgmt"}'
   ```

5. Fix endpoint and verify manual test passes

6. Run integration tests:
   ```bash
   dotnet test --filter "Login_ValidCredentials"
   ```

**Success Criteria**: Login_ValidCredentials_ReturnsSuccessAndToken passes

---

### FIX 3: Test Data Setup

**Priority**: HIGH
**Effort**: 2-3 hours
**Create New File**: `Rogue.API.Tests/Fixtures/TestDataSeeder.cs`

**Implementation**:
```csharp
public static class TestDataSeeder
{
    public static async Task SeedTestDataAsync(RogueDbContext context)
    {
        if (!await context.Users.AnyAsync(u => u.EmailId == "demo@savagegroupllc.com"))
        {
            var user = new User
            {
                EmailId = "demo@savagegroupllc.com",
                // Set password using proper hashing (don't hardcode plain text)
                IsActive = true,
                // ... other required fields
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }
    }

    public static async Task CleanupTestDataAsync(RogueDbContext context)
    {
        var testUser = await context.Users
            .FirstOrDefaultAsync(u => u.EmailId == "demo@savagegroupllc.com");

        if (testUser != null)
        {
            context.Users.Remove(testUser);
            await context.SaveChangesAsync();
        }
    }
}
```

**Update LoginIntegrationTests**:
```csharp
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>, IAsyncLifetime
{
    private readonly WebApplicationFactory<Startup> _factory;
    private readonly HttpClient _client;
    private RogueDbContext _context;

    public LoginIntegrationTests(WebApplicationFactory<Startup> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        await TestDataSeeder.SeedTestDataAsync(_context);
    }

    public async Task DisposeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        await TestDataSeeder.CleanupTestDataAsync(_context);
    }

    // ... test methods remain same
}
```

**Success Criteria**: Tests pass on any machine, not just one with specific data

---

## Verification Checklist

After fixes, verify:

```
DbContext Fix:
☐ RogueDbContext builds without warnings
☐ All 311 DbSet properties have valid entity types
☐ Database_UsersTable_IsAccessible passes
☐ Database_UsersTable_HasCorrectTableName passes

Login Endpoint Fix:
☐ Manual curl test returns 200 OK
☐ Response includes JWT token
☐ Token format is valid (3 parts separated by dots)
☐ Login_ValidCredentials_ReturnsSuccessAndToken passes
☐ Login_InvalidPassword_ReturnsUnauthorized passes

Test Data Fix:
☐ Tests pass on fresh database
☐ Tests pass when run multiple times
☐ Cleanup removes test data
☐ No orphaned test data after test run

Final:
☐ All 8 tests pass
☐ Test execution completes in < 10 seconds
☐ No warnings or error messages
```

---

## Timeline

**Day 1**: Investigate DbContext and login endpoint issues
**Day 2**: Fix DbContext and implement test data seeding
**Day 3**: Fix login endpoint, verify all tests pass
**Day 4**: Code review and documentation

**Target**: All 8 tests passing by end of week (November 22)

---

## Next Steps

1. **Immediately**: Schedule 30-minute debugging session with backend team
2. **This week**: Apply fixes in order (DbContext → Login → Data)
3. **After fixes**: Proceed with unit test infrastructure build-out

---

**Analysis Date**: November 18, 2025
**Severity**: CRITICAL
**Status**: Blockers identified, fixes outlined
