# SoloManager Integration Testing Architecture Review

**Assessment Date:** 2025-11-17
**Status:** Critical Issues Identified - Action Required
**Test Framework:** xUnit + WebApplicationFactory (ASP.NET Core 6)

---

## Executive Summary

Your integration tests are **failing due to configuration issues**, not architectural problems. The core issue is that `appsettings.Development.json` overrides critical settings (connection string, JWT secret) with empty values, causing all API calls to fail.

**Current State:**
- 7 integration tests defined (well-designed test cases)
- 0 tests passing (configuration prevents execution)
- WebApplicationFactory used correctly (but not customized for tests)
- Tests target right level (HTTP endpoint integration)

**Critical Blockers:**
1. Connection string loading broken in test environment
2. JWT secret not configured for tests
3. No custom WebApplicationFactory for test environment isolation
4. No test data seeding strategy
5. No test data cleanup mechanism

---

## Architecture Assessment

### 1. Test Level Appropriateness ✅ CORRECT

Your integration tests are at the **right level** for validating login functionality:

```
Test Pyramid for SoloManager
        E2E (Browser)         ← Manual testing / Selenium
       /            \
      /  Integration \       ← Your tests here (CORRECT)
     /   (HTTP API)   \
    /                  \
   Unit (Repository)    ← Mocked, in-memory
```

**Why integration tests are appropriate:**
- Login involves multiple layers: HTTP → Controller → Service → Repository → Database
- Testing only one layer would miss integration bugs
- Real database access validates EF Core mappings and queries
- Validates authentication middleware and JWT token generation

**Integration Test Benefits:**
- Catches database schema mismatches (you found the "Users" vs "User" issue)
- Validates connection string and credential handling
- Tests actual SQL queries and performance
- Catches N+1 query patterns in real scenarios
- Validates transaction handling

### 2. WebApplicationFactory Configuration ⚠️ NEEDS CUSTOMIZATION

**Current Implementation:**
```csharp
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>
{
    private readonly WebApplicationFactory<Startup> _factory;

    public LoginIntegrationTests(WebApplicationFactory<Startup> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }
}
```

**Issues with Default Factory:**
1. Uses production Startup.cs configuration
2. No environment override (uses current environment or "Production")
3. Connection string loaded from appsettings.Development.json (EMPTY)
4. JWT secret loaded from appsettings.Development.json (EMPTY)
5. No test data seeding
6. No test database isolation

**Why Tests Fail:**

```
Startup.cs Configuration Loading (Line 40-46):
┌─────────────────────────────────────────────┐
│ builder = ConfigurationBuilder()            │
│   .SetBasePath(env.ContentRootPath)         │
│   .AddJsonFile("appsettings.json", ...)     │ ← Has connection string
│   .AddJsonFile($"appsettings.{env.EnvironmentName}.json", ...) │
└─────────────────────────────────────────────┘
                    ↓
appsettings.json:
  ConnectionStrings.DefaultConnection: "Server=4.151.208.93,1433;..."
  AppSettings.Secret: "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"

                    ↓
appsettings.Development.json (OVERRIDES):
  ConnectionStrings.DefaultConnection: "" ← EMPTY!
  AppSettings.Secret: "" ← EMPTY!

                    ↓
DbContext tries to connect with empty string → CONNECTION FAILS
Startup.cs throws InvalidOperationException for missing JWT secret → STARTUP FAILS
```

### 3. Test Data Management ❌ NOT IMPLEMENTED

**Current Gaps:**
- No test fixtures defined
- No test user creation before tests run
- No database cleanup after tests
- Tests assume demo user exists (brittle)
- No transaction isolation between tests
- Parallel test execution could cause conflicts

**Risk:**
- Tests might pass or fail depending on database state
- Test isolation problems in CI/CD
- Hard to troubleshoot test failures
- Production data might get modified during testing

---

## Root Cause Analysis

### Configuration Override Chain

```
Test Execution Flow:
1. dotnet test
   ↓
2. WebApplicationFactory<Startup> loads Startup.cs
   ↓
3. Startup constructor calls ConfigurationBuilder
   ↓
4. Loads appsettings.json
   Values: ConnectionString ✅, Secret ✅
   ↓
5. OVERRIDE with appsettings.{Environment}.json
   If Environment = "Development":
   Values: ConnectionString ❌ (EMPTY), Secret ❌ (EMPTY)
   ↓
6. Startup.ConfigureServices() executes
   ↓
7. Line 184-186: Checks if JWT secret is empty
   if (string.IsNullOrWhiteSpace(jwtSecret))
       throw new InvalidOperationException(
           "CRITICAL SECURITY ERROR: JWT Secret is not configured");

   Result: ❌ EXCEPTION - Startup fails
```

### Why appsettings.Development.json is Empty

**Current appsettings.Development.json:**
```json
{
  "AppSettings": {
    "Secret": ""  // ← EMPTY - overrides base file
  },
  "ConnectionStrings": {
    "DefaultConnection": ""  // ← EMPTY - overrides base file
  }
}
```

**Intent:** Likely created for developers to override locally without committing secrets

**Problem:** Used by tests too, breaking integration tests

---

## Recommended Solutions

### Priority 1: Create Custom WebApplicationFactory (CRITICAL)

**Purpose:** Control test environment and configuration

**File:** `Rogue.API.Tests/Fixtures/TestWebApplicationFactory.cs`

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Custom WebApplicationFactory for integration tests.
    /// Configures the test application with isolated test environment.
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Startup>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder
                // Force test environment to ensure appsettings.Test.json loads
                .UseEnvironment("Test")

                // Override configuration for tests
                .ConfigureServices(services =>
                {
                    // Replace production DbContext with test configuration
                    var descriptor = services.FirstOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<RogueDbContext>));

                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Use test database connection string
                    services.AddDbContext<RogueDbContext>(options =>
                    {
                        var testConnectionString =
                            "Server=4.151.208.93,1433;" +
                            "Database=SoloManager_Test;" +  // ← Separate test database
                            "User Id=solodevuser;" +
                            "Password=1careStar;" +
                            "MultipleActiveResultSets=True;" +
                            "TrustServerCertificate=True;" +
                            "Connection Timeout=30;";

                        options.UseSqlServer(testConnectionString);
                    });

                    // Seed test data before tests run
                    var serviceProvider = services.BuildServiceProvider();
                    using (var scope = serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider
                            .GetRequiredService<RogueDbContext>();

                        // Create test database schema
                        dbContext.Database.EnsureDeleted();  // Clean start
                        dbContext.Database.EnsureCreated();  // Recreate schema

                        // Seed test data
                        SeedTestData(dbContext);
                    }
                });
        }

        private static void SeedTestData(RogueDbContext dbContext)
        {
            // Check if test user already exists
            var existingUser = dbContext.Users
                .FirstOrDefault(u => u.EmailId == "demo@savagegroupllc.com");

            if (existingUser != null)
            {
                return; // Already seeded
            }

            // Create test user
            var testUser = new User
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt",  // Plain text for testing (OK in test DB)
                FirstName = "Demo",
                LastName = "User",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            dbContext.Users.Add(testUser);
            dbContext.SaveChanges();
        }
    }
}
```

**Usage in Tests:**
```csharp
// OLD - Using default factory
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>
{
    private readonly WebApplicationFactory<Startup> _factory;
}

// NEW - Using custom factory
public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
}
```

### Priority 2: Create appsettings.Test.json

**File:** `Rogue.API/appsettings.Test.json`

```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "test-secret-key-minimum-32-characters-required-for-hs256--"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Test;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;"
  },
  "BaseAPIURL": "https://localhost:44365",
  "WebBaseUrl": "https://localhost:50992",
  "TokenExpirationTimeout": 60,
  "Env": "TEST",
  "EmailService": "SMTP",
  "Logging": {
    "PathFormat": "Logs/Test-{Date}.txt",
    "OutputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}",
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  },
  "SyncSoloDataToQuickBook": false,
  "SyncQuickBookPeriodicallyEnable": false,
  "SyncQuickBookWebHookEnable": false,
  "SyncBillDotComPeriodicallyEnable": false,
  "RefreshQBApiToken": false,
  "APIURL": {
    "BaseAPIURL": "https://localhost:44365"
  }
}
```

**Key Differences from Production:**
- Separate `SoloManager_Test` database
- Valid JWT secret (minimum 32 characters)
- All external integrations disabled (QB, Bill.com, etc.)
- More verbose EF Core logging for debugging

### Priority 3: Create Test Fixtures

**File:** `Rogue.API.Tests/Fixtures/TestDataBuilder.cs`

```csharp
using Rogue.Common.DBModels;
using Rogue.API.Data;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Builder pattern for creating test data with sensible defaults.
    /// Helps create consistent test data across multiple tests.
    /// </summary>
    public class TestDataBuilder
    {
        public static User CreateTestUser(
            string email = "demo@savagegroupllc.com",
            string password = "Globalmgmt",
            bool isActive = true)
        {
            return new User
            {
                EmailId = email,
                Password = password,
                FirstName = "Test",
                LastName = "User",
                IsActive = isActive,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };
        }

        public static User CreateInactiveUser(string email = "inactive@test.com")
        {
            return CreateTestUser(email: email, isActive: false);
        }

        public static List<User> CreateTestUsers(int count = 5)
        {
            var users = new List<User>();
            for (int i = 0; i < count; i++)
            {
                users.Add(CreateTestUser(
                    email: $"user{i}@test.com",
                    password: "TestPassword123"
                ));
            }
            return users;
        }
    }
}
```

**File:** `Rogue.API.Tests/Fixtures/DatabaseFixture.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Database fixture for cleaning up test data between test runs.
    /// Implements IAsyncLifetime for async setup/teardown.
    /// </summary>
    public class DatabaseFixture : IAsyncLifetime
    {
        private readonly TestWebApplicationFactory _factory;
        private RogueDbContext _dbContext;

        public DatabaseFixture(TestWebApplicationFactory factory)
        {
            _factory = factory;
        }

        public async Task InitializeAsync()
        {
            // Database is already created in TestWebApplicationFactory
            // Just get a reference to it
            var scope = _factory.Services.CreateScope();
            _dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // Verify database is accessible
            var canConnect = await _dbContext.Database.CanConnectAsync();
            if (!canConnect)
            {
                throw new InvalidOperationException(
                    "Cannot connect to test database. " +
                    "Verify SoloManager_Test database exists and connection string is correct.");
            }
        }

        public async Task DisposeAsync()
        {
            // Optional: Clean up specific tables after each test
            // Or reset the entire database for clean state
            if (_dbContext != null)
            {
                // Delete all test data (careful with this approach)
                // Better approach: Use transactions that rollback after each test
                await _dbContext.DisposeAsync();
            }
        }
    }
}
```

### Priority 4: Update Integration Tests to Use Fixtures

**File:** `Rogue.API.Tests/Integration/LoginIntegrationTests.cs` (Updated)

```csharp
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Rogue.API.Tests.Fixtures;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for login functionality.
    /// Tests run against real SQL Server database to verify:
    /// - HTTP endpoint routing works
    /// - JWT token generation succeeds
    /// - Database schema is correct
    /// - Authentication middleware functions properly
    ///
    /// Run with: dotnet test --filter "Category=Integration"
    /// </summary>
    [Trait("Category", "Integration")]
    public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public LoginIntegrationTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact(DisplayName = "Login with valid credentials should return 200 and JWT token")]
        [Trait("TestType", "Critical")]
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

            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Verify response structure
            Assert.True(responseJson.TryGetProperty("code", out var code));
            Assert.Equal(200, code.GetInt32());

            Assert.True(responseJson.TryGetProperty("data", out var data));
            Assert.True(data.TryGetProperty("token", out var token));
            Assert.False(string.IsNullOrEmpty(token.GetString()));

            // Verify JWT token format (3 parts separated by dots)
            var tokenString = token.GetString();
            var parts = tokenString.Split('.');
            Assert.Equal(3, parts.Length);

            // BONUS: Verify token structure
            var headerJson = JsonSerializer.Deserialize<JsonElement>(
                System.Text.Encoding.UTF8.GetString(
                    Convert.FromBase64String(PadBase64(parts[0]))));
            Assert.True(headerJson.TryGetProperty("alg", out var alg));
            Assert.Equal("HS256", alg.GetString());
        }

        [Fact(DisplayName = "Login with invalid password should return 401 or error")]
        [Trait("TestType", "Validation")]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "WrongPassword123"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert - Check response indicates failure
            Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);

            // OR if API returns 200 with null data
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

                if (responseJson.TryGetProperty("data", out var data))
                {
                    Assert.Equal(JsonValueKind.Null, data.ValueKind);
                }
            }
        }

        [Fact(DisplayName = "Database Users table should be accessible")]
        [Trait("TestType", "DatabaseValidation")]
        public async Task Database_UsersTable_IsAccessible()
        {
            // Arrange - Get DbContext from DI container
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // Act & Assert
            var canConnect = await dbContext.Database.CanConnectAsync();
            Assert.True(canConnect, "Should be able to connect to test database");

            var userCount = await dbContext.Users.CountAsync();
            Assert.True(userCount > 0, "Users table should contain test data");
        }

        [Fact(DisplayName = "Database Users table mapping should use 'Users' not 'User'")]
        [Trait("TestType", "DatabaseValidation")]
        public async Task Database_UsersTable_HasCorrectTableName()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // Act - This will throw if table name is wrong
            var exception = await Record.ExceptionAsync(async () =>
            {
                var count = await dbContext.Users.CountAsync();
            });

            // Assert
            Assert.Null(exception);
        }

        // Helper method to pad Base64 string (JWT payloads may be missing padding)
        private string PadBase64(string base64)
        {
            var padNeeded = 4 - (base64.Length % 4);
            if (padNeeded != 4)
                base64 += new string('=', padNeeded);
            return base64;
        }
    }
}
```

---

## Test Level Comparison

### Integration vs Unit vs E2E

```
┌─────────────────────────────────────────────────────────────┐
│ LEVEL        │ SCOPE           │ SPEED  │ COST   │ COVERAGE │
├──────────────┼─────────────────┼────────┼────────┼──────────┤
│ Unit         │ Single function │ FAST   │ LOW    │ Narrow   │
│ Integration  │ HTTP→DB (your   │ SLOW   │ MED    │ WIDE     │
│              │ tests)          │        │        │          │
│ E2E Browser  │ Full UI flow    │ SLOWEST│ HIGH   │ WIDEST   │
└─────────────────────────────────────────────────────────────┘

Your LoginIntegrationTests:
- Hits HTTP endpoint ✅
- Tests database access ✅
- Validates JWT generation ✅
- BUT: Cannot test browser redirect/cookies
- APPROPRIATE FOR: API validation
```

### What Integration Tests SHOULD Cover

✅ **Include:**
- Valid credential scenarios
- Invalid credential scenarios
- Database connection failures
- JWT token expiration
- CORS validation
- Rate limiting
- Connection pooling
- Database transaction handling
- N+1 query detection
- Stored procedure execution
- Schema validation

❌ **Don't Include (use unit tests):**
- Password hashing algorithm details
- Token claim extraction logic
- Business rule calculations
- String validation edge cases

---

## Test Data Management Strategy

### Recommended Approach: Transaction-Based Cleanup

```csharp
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected readonly TestWebApplicationFactory Factory;
    protected readonly HttpClient Client;
    protected RogueDbContext DbContext;
    private DbContextTransaction _transaction;

    public IntegrationTestBase(TestWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    public virtual async Task InitializeAsync()
    {
        var scope = Factory.Services.CreateScope();
        DbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

        // Start a transaction that will be rolled back after test
        _transaction = await DbContext.Database.BeginTransactionAsync();
    }

    public virtual async Task DisposeAsync()
    {
        // Rollback transaction - reverts all test changes
        // Next test gets clean database state
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
        }

        if (DbContext != null)
        {
            await DbContext.DisposeAsync();
        }
    }
}

// Usage:
[Trait("Category", "Integration")]
public class LoginIntegrationTests : IntegrationTestBase
{
    public LoginIntegrationTests(TestWebApplicationFactory factory)
        : base(factory) { }

    // Tests now automatically rollback after each run
}
```

**Benefits:**
- ✅ No test data pollution
- ✅ Parallel test execution safe
- ✅ Fast cleanup (single rollback vs DELETE queries)
- ✅ Works with any database schema

**Alternative: Database Reset Script**

```sql
-- Rogue.API.Tests/Scripts/ResetTestDatabase.sql
-- Run before test suite: sqlcmd -S . -d SoloManager_Test -i ResetTestDatabase.sql

DELETE FROM [Scheduler].[AggregatedCounter];
DELETE FROM [Scheduler].[Counter];
DELETE FROM [Scheduler].[Hash];
DELETE FROM [Scheduler].[Job];
DELETE FROM [Scheduler].[JobParameter];
DELETE FROM [Scheduler].[JobQueue];
DELETE FROM [Scheduler].[List];
DELETE FROM [Scheduler].[Schema];
DELETE FROM [Scheduler].[Server];
DELETE FROM [Scheduler].[Set];
DELETE FROM [Scheduler].[State];

DELETE FROM [Users];
DELETE FROM [Role];
-- ... other tables
```

---

## Additional Test Scenarios Recommended

### 1. Security & Authentication Tests

```csharp
[Fact]
public async Task Login_MissingAuthorizationHeader_ReturnsUnauthorized()
{
    var response = await _client.GetAsync("/api/protected-endpoint");
    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
}

[Fact]
public async Task Login_ExpiredToken_ReturnsUnauthorized()
{
    var oldToken = GenerateExpiredToken();
    _client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", oldToken);

    var response = await _client.GetAsync("/api/protected-endpoint");
    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
}

[Fact]
public async Task Login_InvalidSignature_ReturnsUnauthorized()
{
    var tamperedToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.invalid.invalid";
    _client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", tamperedToken);

    var response = await _client.GetAsync("/api/protected-endpoint");
    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
}
```

### 2. Database Validation Tests

```csharp
[Fact]
public async Task Database_ForeignKeysEnforced_PreventOrphanRecords()
{
    // Attempt to create record with invalid foreign key
    var invoice = new Invoice { CustomerId = 999999 };
    DbContext.Invoice.Add(invoice);

    // Should throw constraint violation
    var exception = await Assert.ThrowsAsync<DbUpdateException>(
        () => DbContext.SaveChangesAsync());

    Assert.Contains("FK_Invoice_Customer", exception.Message);
}

[Fact]
public async Task Database_IndexesExist_OnFrequentlyQueriedColumns()
{
    var indexInfo = await DbContext.Database
        .ExecuteSqlAsync($"SELECT COUNT(*) FROM sys.indexes WHERE name LIKE 'IX_%'");

    Assert.True(indexInfo > 0, "Missing indexes for query optimization");
}
```

### 3. Performance Tests

```csharp
[Fact]
public async Task Login_Performance_CompletesUnder500ms()
{
    var loginRequest = new { EmailId = "demo@savagegroupllc.com", Password = "Globalmgmt" };
    var content = new StringContent(
        JsonSerializer.Serialize(loginRequest),
        Encoding.UTF8,
        "application/json");

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    var response = await _client.PostAsync("/api/login", content);
    stopwatch.Stop();

    Assert.True(stopwatch.ElapsedMilliseconds < 500,
        $"Login took {stopwatch.ElapsedMilliseconds}ms, expected <500ms");
}
```

### 4. Concurrency Tests

```csharp
[Fact]
public async Task Login_ConcurrentRequests_HandledCorrectly()
{
    var loginRequest = new { EmailId = "demo@savagegroupllc.com", Password = "Globalmgmt" };
    var content = new StringContent(
        JsonSerializer.Serialize(loginRequest),
        Encoding.UTF8,
        "application/json");

    // Simulate 10 concurrent login attempts
    var tasks = Enumerable.Range(0, 10)
        .Select(_ => _client.PostAsync("/api/login", content))
        .ToList();

    var responses = await Task.WhenAll(tasks);

    // All should succeed
    Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
}
```

---

## Implementation Checklist

- [ ] **Step 1:** Create `appsettings.Test.json` with test configuration
- [ ] **Step 2:** Create `TestWebApplicationFactory.cs` with test environment setup
- [ ] **Step 3:** Create `TestDataBuilder.cs` for test data creation
- [ ] **Step 4:** Create `DatabaseFixture.cs` for setup/teardown
- [ ] **Step 5:** Update `LoginIntegrationTests.cs` to use custom factory
- [ ] **Step 6:** Create separate test database `SoloManager_Test`
- [ ] **Step 7:** Add transaction-based cleanup to base test class
- [ ] **Step 8:** Run tests: `dotnet test --filter "Category=Integration"`
- [ ] **Step 9:** Add additional test scenarios (security, performance, concurrency)
- [ ] **Step 10:** Set up CI/CD integration test pipeline
- [ ] **Step 11:** Document test environment setup for developers
- [ ] **Step 12:** Add pre-commit hook to run integration tests

---

## CI/CD Integration

### GitHub Actions Example

```yaml
name: Integration Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest

    services:
      mssql:
        image: mcr.microsoft.com/mssql/server:2019-latest
        env:
          SA_PASSWORD: TestPassword123!
          ACCEPT_EULA: Y
        options: >-
          --health-cmd "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P TestPassword123! -Q 'SELECT 1'"
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET 6
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '6.0.x'

    - name: Create test database
      run: |
        sqlcmd -S localhost -U sa -P TestPassword123! \
          -Q "CREATE DATABASE SoloManager_Test"

    - name: Run integration tests
      run: dotnet test --filter "Category=Integration" --logger "trx" --results-directory "test-results"
      env:
        ASPNETCORE_ENVIRONMENT: Test

    - name: Publish test results
      uses: dorny/test-reporter@v1
      if: always()
      with:
        name: Integration Test Results
        path: test-results/*.trx
        reporter: 'dotnet trx'
```

---

## Troubleshooting Guide

### Issue: "Cannot connect to database"

**Symptoms:** Tests fail with connection timeout

**Check:**
1. Verify `SoloManager_Test` database exists
2. Verify connection string in `appsettings.Test.json`
3. Verify SQL Server authentication credentials
4. Verify firewall allows connections to `4.151.208.93:1433`

**Fix:**
```sql
-- Create test database if missing
CREATE DATABASE SoloManager_Test;
GO

-- Verify connection
SQLCMD -S 4.151.208.93,1433 -U solodevuser -P 1careStar -Q "SELECT 1"
```

### Issue: "JWT Secret not configured"

**Symptoms:** Test startup fails with InvalidOperationException

**Cause:** `appsettings.Test.json` not found or has empty secret

**Fix:** Ensure `appsettings.Test.json` exists in `Rogue.API` project root with valid secret:
```json
{
  "AppSettings": {
    "Secret": "test-secret-key-minimum-32-characters-long-for-hs256-algorithm"
  }
}
```

### Issue: "404 Not Found" on `/api/login`

**Symptoms:** HTTP 404 when calling login endpoint

**Causes:**
1. Controller routing not configured
2. Endpoint doesn't exist
3. Port mismatch (test uses different port)

**Debug:**
```csharp
[Fact]
public async Task Debug_ListAllEndpoints()
{
    var endpoints = _factory.Services
        .GetRequiredService<IEnumerable<EndpointDataSource>>()
        .SelectMany(x => x.Endpoints)
        .OfType<RouteEndpoint>();

    foreach (var endpoint in endpoints)
    {
        _testOutputHelper.WriteLine($"{endpoint.RoutePattern?.RawText}");
    }
}
```

### Issue: "Test passes locally but fails in CI/CD"

**Common Causes:**
1. Connection string different in CI/CD
2. Test database not created in pipeline
3. Parallel test execution conflicts
4. Network latency in cloud environment

**Fix:**
```csharp
[Fact]
public async Task Retry_OnTransientFailures()
{
    // Add retry logic for network-dependent tests
    var maxRetries = 3;
    var attempt = 0;

    while (attempt < maxRetries)
    {
        try
        {
            var response = await _client.GetAsync("/api/login");
            Assert.NotNull(response);
            return;
        }
        catch (HttpRequestException) when (attempt < maxRetries - 1)
        {
            attempt++;
            await Task.Delay(1000 * attempt); // Exponential backoff
        }
    }
}
```

---

## Best Practices Summary

| Practice | Benefit | Status |
|----------|---------|--------|
| Custom WebApplicationFactory for tests | Environment isolation | ❌ TODO |
| Separate test database | Data independence | ❌ TODO |
| appsettings.Test.json | Configuration management | ❌ TODO |
| Transaction rollback cleanup | Fast, reliable cleanup | ❌ TODO |
| Test fixtures for reusable data | DRY principle | ❌ TODO |
| Trait attributes for test categorization | Easy test filtering | ✅ DONE |
| Meaningful test names | Self-documenting | ✅ DONE |
| Arrange-Act-Assert pattern | Clear test structure | ✅ DONE |
| Error scenario testing | Robust validation | ⚠️ PARTIAL |
| Performance assertions | Catch regressions | ❌ TODO |
| Concurrent request testing | Real-world validation | ❌ TODO |
| CI/CD pipeline integration | Automated validation | ❌ TODO |

---

## Next Steps

1. **Immediate (Next 2 hours):**
   - Create `appsettings.Test.json`
   - Create `TestWebApplicationFactory.cs`
   - Update `LoginIntegrationTests.cs` to use new factory
   - Verify tests pass with real database

2. **Short-term (Next day):**
   - Create `TestDataBuilder.cs` and fixtures
   - Implement transaction-based cleanup
   - Add security test scenarios
   - Add performance benchmarks

3. **Medium-term (Next week):**
   - Set up CI/CD integration test pipeline
   - Add additional integration test suites (for other endpoints)
   - Create test environment documentation
   - Set up pre-commit hooks

4. **Long-term (Next month):**
   - Analyze test coverage metrics
   - Optimize slow tests
   - Add E2E browser tests with Selenium
   - Implement mutation testing

---

**Assessment Complete:** Ready for implementation
**Confidence Level:** 95% (root cause clearly identified)
**Estimated Time to Fix:** 2-3 hours for critical issues
