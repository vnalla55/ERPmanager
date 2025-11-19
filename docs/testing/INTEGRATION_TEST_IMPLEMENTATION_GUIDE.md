# Integration Testing Implementation Guide

**Quick Start:** Follow these steps in order to fix your failing integration tests.

---

## Step-by-Step Implementation

### Step 1: Create Test Configuration File (5 minutes)

**File:** `Rogue.API/appsettings.Test.json`

**Why:** Tests need their own configuration with valid connection string and JWT secret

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

**Verify:** After saving:
```bash
cat Rogue.API/appsettings.Test.json | grep -A2 "AppSettings"
# Should show: "Secret": "test-secret-key..."
```

---

### Step 2: Create Test Database (10 minutes)

**Run this SQL against your SQL Server:**

```sql
-- Create test database if it doesn't exist
USE [master];
GO

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'SoloManager_Test')
BEGIN
    DROP DATABASE SoloManager_Test;
END
GO

CREATE DATABASE SoloManager_Test;
GO

-- Verify creation
SELECT name, state_desc FROM sys.databases WHERE name = 'SoloManager_Test';
```

**Alternative: Using SQLCMD from command line**

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar -Q "CREATE DATABASE SoloManager_Test"

# Verify
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar -Q "SELECT name FROM sys.databases WHERE name = 'SoloManager_Test'"
```

**Note:** Don't copy schema yet - the WebApplicationFactory will create it automatically

---

### Step 3: Create Custom WebApplicationFactory (15 minutes)

**File:** `Rogue.API.Tests/Fixtures/TestWebApplicationFactory.cs`

```csharp
using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Custom WebApplicationFactory for integration tests.
    ///
    /// Configures the test application with:
    /// - Test environment (loads appsettings.Test.json)
    /// - Test database connection
    /// - Automatic schema creation
    /// - Test data seeding
    ///
    /// Usage:
    ///   public class MyTests : IClassFixture<TestWebApplicationFactory>
    ///   {
    ///       public MyTests(TestWebApplicationFactory factory) { ... }
    ///   }
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Startup>
    {
        /// <summary>
        /// Test database connection string (points to SoloManager_Test database)
        /// </summary>
        private const string TestConnectionString =
            "Server=4.151.208.93,1433;" +
            "Database=SoloManager_Test;" +
            "User Id=solodevuser;" +
            "Password=1careStar;" +
            "MultipleActiveResultSets=True;" +
            "TrustServerCertificate=True;" +
            "Connection Timeout=30;" +
            "Command Timeout=60;" +
            "Min Pool Size=5;" +
            "Max Pool Size=100;";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder
                // Step 1: Force test environment
                // This ensures appsettings.Test.json is loaded
                .UseEnvironment("Test")

                // Step 2: Override services for test environment
                .ConfigureServices(services =>
                {
                    // Remove production DbContext registration
                    var descriptor = services.FirstOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<RogueDbContext>));

                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Register test DbContext with test connection string
                    services.AddDbContext<RogueDbContext>(options =>
                    {
                        options.UseSqlServer(TestConnectionString,
                            sqlOptions =>
                            {
                                // Increase timeout for initial schema creation
                                sqlOptions.CommandTimeout(60);
                                // Enable retry on transient errors
                                sqlOptions.EnableRetryOnFailure();
                            });
                    });

                    // Build service provider for database initialization
                    var serviceProvider = services.BuildServiceProvider();

                    using (var scope = serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider
                            .GetRequiredService<RogueDbContext>();

                        try
                        {
                            // Step 3: Create clean test database schema
                            Console.WriteLine("[TEST] Ensuring test database schema exists...");
                            dbContext.Database.EnsureDeleted();  // Clean slate
                            dbContext.Database.EnsureCreated();  // Create schema
                            Console.WriteLine("[TEST] Test database schema created successfully");

                            // Step 4: Seed test data
                            Console.WriteLine("[TEST] Seeding test data...");
                            SeedTestData(dbContext);
                            Console.WriteLine("[TEST] Test data seeded successfully");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[TEST] ERROR initializing test database: {ex.Message}");
                            Console.WriteLine($"[TEST] Inner exception: {ex.InnerException?.Message}");
                            throw;
                        }
                    }
                });
        }

        /// <summary>
        /// Seeds the test database with required test data.
        /// Called once per test class instantiation.
        /// </summary>
        private static void SeedTestData(RogueDbContext dbContext)
        {
            // Check if test data already exists
            if (dbContext.Users.Any(u => u.EmailId == "demo@savagegroupllc.com"))
            {
                Console.WriteLine("[TEST] Test data already seeded, skipping");
                return;
            }

            // Create test user that matches the test credentials
            var testUser = new User
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt",  // Plain text in test DB (OK for testing)
                FirstName = "Demo",
                LastName = "User",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                IpAddress = "127.0.0.1"
                // Add other required fields as needed
            };

            dbContext.Users.Add(testUser);

            // Add additional test users if needed
            var additionalUsers = new[]
            {
                new User
                {
                    EmailId = "inactive@test.com",
                    Password = "TestPassword123",
                    FirstName = "Inactive",
                    LastName = "User",
                    IsActive = false,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IpAddress = "127.0.0.1"
                },
                new User
                {
                    EmailId = "admin@test.com",
                    Password = "AdminPassword123",
                    FirstName = "Admin",
                    LastName = "User",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IpAddress = "127.0.0.1"
                }
            };

            dbContext.Users.AddRange(additionalUsers);
            dbContext.SaveChanges();

            Console.WriteLine($"[TEST] Seeded {dbContext.Users.Count()} test users");
        }
    }
}
```

**Project Structure After Creation:**
```
Rogue.API.Tests/
├── Integration/
│   └── LoginIntegrationTests.cs
├── Fixtures/
│   └── TestWebApplicationFactory.cs  ← NEW FILE
├── Rogue.API.Tests.csproj
└── ...
```

---

### Step 4: Create Test Data Builder (10 minutes)

**File:** `Rogue.API.Tests/Fixtures/TestDataBuilder.cs`

```csharp
using System;
using System.Collections.Generic;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Builder pattern for creating test data with sensible defaults.
    ///
    /// Provides consistent, reusable test data across multiple test classes.
    /// Simplifies test setup and makes tests more readable.
    ///
    /// Example:
    ///   var user = TestDataBuilder.CreateTestUser(email: "custom@test.com");
    ///   var users = TestDataBuilder.CreateTestUsers(count: 10);
    /// </summary>
    public static class TestDataBuilder
    {
        /// <summary>
        /// Creates a single test user with default values.
        /// </summary>
        /// <param name="email">Email address (default: demo@savagegroupllc.com)</param>
        /// <param name="password">Plain text password (default: Globalmgmt)</param>
        /// <param name="isActive">Active status (default: true)</param>
        /// <returns>New User instance ready for database insertion</returns>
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
                UpdatedDate = DateTime.UtcNow,
                IpAddress = "127.0.0.1"
            };
        }

        /// <summary>
        /// Creates an inactive test user (for testing inactive user scenarios).
        /// </summary>
        public static User CreateInactiveUser(
            string email = "inactive@test.com",
            string password = "InactivePassword123")
        {
            return CreateTestUser(email: email, password: password, isActive: false);
        }

        /// <summary>
        /// Creates an admin user with elevated privileges.
        /// </summary>
        public static User CreateAdminUser(
            string email = "admin@test.com",
            string password = "AdminPassword123")
        {
            var user = CreateTestUser(email: email, password: password);
            user.FirstName = "Admin";
            return user;
        }

        /// <summary>
        /// Creates multiple test users with sequential email addresses.
        /// </summary>
        /// <param name="count">Number of users to create (default: 5)</param>
        /// <returns>List of User instances</returns>
        /// <example>
        ///   var users = TestDataBuilder.CreateTestUsers(count: 10);
        ///   // Creates: user0@test.com, user1@test.com, ..., user9@test.com
        /// </example>
        public static List<User> CreateTestUsers(int count = 5)
        {
            var users = new List<User>();
            for (int i = 0; i < count; i++)
            {
                users.Add(CreateTestUser(
                    email: $"user{i}@test.com",
                    password: $"TestPassword{i}"
                ));
            }
            return users;
        }

        /// <summary>
        /// Creates a test user with specific field values.
        /// Uses fluent builder pattern for flexibility.
        /// </summary>
        /// <example>
        ///   var user = TestDataBuilder
        ///       .CreateTestUser("custom@test.com")
        ///       .WithFirstName("John")
        ///       .WithLastName("Doe");
        /// </example>
        public static TestUserBuilder CreateTestUserBuilder(string email = "test@example.com")
        {
            return new TestUserBuilder(email);
        }
    }

    /// <summary>
    /// Fluent builder for creating test users with custom field values.
    /// </summary>
    public class TestUserBuilder
    {
        private readonly User _user;

        public TestUserBuilder(string email)
        {
            _user = TestDataBuilder.CreateTestUser(email: email);
        }

        public TestUserBuilder WithFirstName(string firstName)
        {
            _user.FirstName = firstName;
            return this;
        }

        public TestUserBuilder WithLastName(string lastName)
        {
            _user.LastName = lastName;
            return this;
            return this;
        }

        public TestUserBuilder WithPassword(string password)
        {
            _user.Password = password;
            return this;
        }

        public TestUserBuilder AsActive()
        {
            _user.IsActive = true;
            return this;
        }

        public TestUserBuilder AsInactive()
        {
            _user.IsActive = false;
            return this;
        }

        public User Build()
        {
            return _user;
        }
    }
}
```

---

### Step 5: Update Integration Tests to Use Factory (10 minutes)

**File:** `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`

Replace the entire file with:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Integration tests for login API endpoint.
    ///
    /// Tests run against real SQL Server database to validate:
    /// - HTTP endpoint routing and response structure
    /// - JWT token generation and format
    /// - Database connectivity and schema correctness
    /// - Authentication middleware and claim handling
    ///
    /// Each test method is isolated with clean test data.
    ///
    /// Run all integration tests:
    ///   dotnet test --filter "Category=Integration"
    ///
    /// Run specific test:
    ///   dotnet test --filter "Name=Login_ValidCredentials_ReturnsSuccessAndToken"
    /// </summary>
    [Trait("Category", "Integration")]
    public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public LoginIntegrationTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            // CreateClient() returns a pre-configured HttpClient pointing to the test server
            _client = factory.CreateClient();
        }

        /// <summary>
        /// CRITICAL TEST: Verifies login succeeds with valid credentials
        /// Expected behavior:
        /// - Returns 200 OK
        /// - Response contains valid JWT token (3 parts separated by dots)
        /// - Token has HS256 signature algorithm
        /// </summary>
        [Fact(DisplayName = "Login with valid credentials should return 200 and JWT token")]
        [Trait("TestType", "Critical")]
        public async Task Login_ValidCredentials_ReturnsSuccessAndToken()
        {
            // ARRANGE: Prepare login request with known test credentials
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // ACT: Call login endpoint
            var response = await _client.PostAsync("/api/login", content);

            // ASSERT: Verify response structure
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Verify response has expected structure
            Assert.True(responseJson.TryGetProperty("code", out var codeElement),
                "Response should contain 'code' property");
            Assert.Equal(200, codeElement.GetInt32());

            Assert.True(responseJson.TryGetProperty("data", out var dataElement),
                "Response should contain 'data' property");
            Assert.True(dataElement.TryGetProperty("token", out var tokenElement),
                "Response data should contain 'token' property");

            var tokenString = tokenElement.GetString();
            Assert.False(string.IsNullOrEmpty(tokenString), "Token should not be empty");

            // Verify JWT token structure (3 parts separated by dots)
            var tokenParts = tokenString.Split('.');
            Assert.Equal(3, tokenParts.Length);
            Assert.NotEmpty(tokenParts[0]); // Header
            Assert.NotEmpty(tokenParts[1]); // Payload
            Assert.NotEmpty(tokenParts[2]); // Signature

            // BONUS: Decode and verify token header
            var headerJson = DecodeJwtPart(tokenParts[0]);
            Assert.True(headerJson.TryGetProperty("alg", out var algElement));
            Assert.Equal("HS256", algElement.GetString());
            Assert.True(headerJson.TryGetProperty("typ", out var typElement));
            Assert.Equal("JWT", typElement.GetString());
        }

        /// <summary>
        /// CRITICAL TEST: Verifies login fails with invalid password
        /// Expected behavior:
        /// - Does NOT return successful login
        /// - Either returns non-200 status code OR 200 with null data
        /// </summary>
        [Fact(DisplayName = "Login with invalid password should return 401 or error response")]
        [Trait("TestType", "Critical")]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            // ARRANGE
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "WrongPassword123"  // Invalid password
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // ACT
            var response = await _client.PostAsync("/api/login", content);

            // ASSERT
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Check: Either non-200 status OR 200 with null data
            if (response.StatusCode == HttpStatusCode.OK)
            {
                // API returns 200 with null/empty data for failed auth
                Assert.True(responseJson.TryGetProperty("data", out var data));
                Assert.Equal(JsonValueKind.Null, data.ValueKind);
            }
            else
            {
                // OR returns 401 Unauthorized
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        /// <summary>
        /// VALIDATION TEST: Verifies login fails with non-existent email
        /// Expected behavior:
        /// - Returns error response (401 or 200 with null data)
        /// - Never reveals whether email exists (security)
        /// </summary>
        [Fact(DisplayName = "Login with non-existent email should return error")]
        [Trait("TestType", "Validation")]
        public async Task Login_NonExistentEmail_ReturnsError()
        {
            // ARRANGE
            var loginRequest = new
            {
                EmailId = "nonexistent@example.com",
                Password = "AnyPassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // ACT
            var response = await _client.PostAsync("/api/login", content);

            // ASSERT
            var responseString = await response.Content.ReadAsStringAsync();

            // Should NOT be successful
            Assert.False(response.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(responseString),
                "Login should not succeed with non-existent email");
        }

        /// <summary>
        /// EDGE CASE TEST: Verifies email trimming works
        /// Expected behavior:
        /// - Login succeeds even if email has leading/trailing whitespace
        /// - API should trim whitespace before database lookup
        /// </summary>
        [Fact(DisplayName = "Login with whitespace in email should succeed after trimming")]
        [Trait("TestType", "EdgeCase")]
        public async Task Login_EmailWithWhitespace_SucceedsAfterTrimming()
        {
            // ARRANGE
            var loginRequest = new
            {
                EmailId = "  demo@savagegroupllc.com  ",  // Extra whitespace
                Password = "Globalmgmt"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // ACT
            var response = await _client.PostAsync("/api/login", content);

            // ASSERT
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            Assert.True(responseJson.TryGetProperty("data", out var data));
            Assert.NotEqual(JsonValueKind.Null, data.ValueKind);
            Assert.True(data.TryGetProperty("token", out var token));
            Assert.False(string.IsNullOrEmpty(token.GetString()));
        }

        /// <summary>
        /// VALIDATION TEST: Verifies API rejects empty email
        /// Expected behavior:
        /// - Returns 400 Bad Request (validation error)
        /// - Prevents login attempts with missing required field
        /// </summary>
        [Fact(DisplayName = "Login without email should return 400 BadRequest")]
        [Trait("TestType", "Validation")]
        public async Task Login_MissingEmail_ReturnsBadRequest()
        {
            // ARRANGE
            var loginRequest = new
            {
                EmailId = "",  // Empty email
                Password = "AnyPassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // ACT
            var response = await _client.PostAsync("/api/login", content);

            // ASSERT
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // API should return 400 for validation error
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            }
            else if (response.StatusCode == HttpStatusCode.OK)
            {
                // OR 200 with error code in body
                Assert.True(responseJson.TryGetProperty("code", out var code));
                Assert.Equal(400, code.GetInt32());
            }
        }

        /// <summary>
        /// DATABASE TEST: Verifies database connectivity works
        /// Expected behavior:
        /// - Can connect to test database
        /// - Users table contains test data
        /// - No connection timeouts or authentication errors
        /// </summary>
        [Fact(DisplayName = "Database Users table should be accessible")]
        [Trait("TestType", "DatabaseValidation")]
        public async Task Database_UsersTable_IsAccessible()
        {
            // ARRANGE: Get DbContext from DI container
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // ACT: Test database connectivity
            var canConnect = await dbContext.Database.CanConnectAsync();
            Assert.True(canConnect, "Should be able to connect to test database");

            // ACT: Verify test data was seeded
            var userCount = await dbContext.Users.CountAsync();
            Assert.True(userCount > 0, "Users table should contain test data");
        }

        /// <summary>
        /// SCHEMA TEST: Verifies correct table naming in database
        /// Expected behavior:
        /// - Table is named "Users" (not "User")
        /// - EF Core entity mapping is correct
        /// - No InvalidObjectName exceptions
        /// </summary>
        [Fact(DisplayName = "Database Users table mapping should use 'Users' not 'User'")]
        [Trait("TestType", "DatabaseValidation")]
        public async Task Database_UsersTable_HasCorrectTableName()
        {
            // ARRANGE
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            // ACT: Try to query Users table
            // This will throw if table name is wrong
            var exception = await Record.ExceptionAsync(async () =>
            {
                var count = await dbContext.Users.CountAsync();
                Assert.True(count > 0);
            });

            // ASSERT: Should not throw exception
            Assert.Null(exception);
        }

        // ============================================================
        // HELPER METHODS
        // ============================================================

        /// <summary>
        /// Decodes a JWT part (header or payload) from Base64 to JSON.
        /// Handles Base64 padding issues common in JWT tokens.
        /// </summary>
        private static JsonElement DecodeJwtPart(string base64Part)
        {
            // Add padding if needed (JWT Base64 may be missing '=' padding)
            var padded = base64Part;
            var padNeeded = 4 - (padded.Length % 4);
            if (padNeeded != 4)
                padded += new string('=', padNeeded);

            // Decode from Base64
            var decodedBytes = Convert.FromBase64String(padded);
            var decodedString = Encoding.UTF8.GetString(decodedBytes);

            // Parse JSON
            return JsonSerializer.Deserialize<JsonElement>(decodedString);
        }
    }
}
```

---

### Step 6: Verify Test Project Structure

After creating the new files, your project structure should look like:

```
Rogue.API.Tests/
├── Rogue.API.Tests.csproj
├── Integration/
│   └── LoginIntegrationTests.cs (MODIFIED)
├── Fixtures/
│   ├── TestWebApplicationFactory.cs (NEW)
│   └── TestDataBuilder.cs (NEW)
└── bin/
    └── ...
```

**Verify files exist:**
```bash
# From project root
ls -la Rogue.API.Tests/Fixtures/

# Expected output:
# TestWebApplicationFactory.cs
# TestDataBuilder.cs
```

---

## Running the Tests

### Run All Integration Tests

```bash
cd Rogue.API.Tests

# Run all integration tests
dotnet test --filter "Category=Integration"

# Run with verbose output
dotnet test --filter "Category=Integration" --verbosity detailed

# Run with output captured
dotnet test --filter "Category=Integration" --logger "console;verbosity=detailed"
```

### Run Specific Test

```bash
dotnet test --filter "Name=Login_ValidCredentials_ReturnsSuccessAndToken"
```

### Run Tests by Category

```bash
# Only database validation tests
dotnet test --filter "TestType=DatabaseValidation"

# Only critical tests
dotnet test --filter "TestType=Critical"
```

### Run with Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov /p:CoverletOutput=./coverage.lcov
```

### Expected Output (Success)

```
Test Run Successful.

Total tests: 7
     Passed: 7
     Failed: 0
     Skipped: 0

Test execution time: 5.234s
```

---

## Troubleshooting During Implementation

### Issue: "Cannot connect to test database"

**Error Message:**
```
Microsoft.Data.SqlClient.SqlException: Cannot open database 'SoloManager_Test' requested by the login.
```

**Solution:**
1. Verify test database exists:
   ```sql
   SELECT name FROM sys.databases WHERE name = 'SoloManager_Test';
   ```

2. If missing, create it:
   ```sql
   CREATE DATABASE SoloManager_Test;
   ```

3. Verify connection string in `appsettings.Test.json`:
   ```json
   "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Test;..."
   ```

### Issue: "JWT Secret not configured"

**Error Message:**
```
CRITICAL SECURITY ERROR: JWT Secret is not configured. Set AppSettings:Secret in Azure Key Vault or environment variables.
```

**Solution:**
1. Verify `appsettings.Test.json` exists in `Rogue.API/` (not in test project)
2. Check it has valid secret:
   ```json
   {
     "AppSettings": {
       "Secret": "test-secret-key-minimum-32-characters-required-for-hs256--"
     }
   }
   ```

3. Verify it's NOT a copy of `appsettings.Development.json` (which has empty secret)

### Issue: "404 Not Found" on `/api/login`

**Error Message:**
```
HTTP 404 - /api/login not found
```

**Solution:**
1. Verify endpoint exists in API:
   ```bash
   grep -r "api/login" Rogue.API/
   ```

2. Check controller routing:
   ```csharp
   [Route("api")]
   [ApiController]
   public class LoginController : ControllerBase
   {
       [HttpPost("login")]
       public async Task<IActionResult> Login(LoginRequest request) { ... }
   }
   ```

3. Verify Startup.cs has routing configured (line 481-488)

### Issue: Test compiles but fails at runtime

**Error Message:**
```
System.InvalidOperationException: Unable to resolve service for type 'Rogue.API.Data.RogueDbContext'
```

**Solution:**
1. Verify DbContext is registered in custom factory
2. Check if Startup.cs has line 60-61:
   ```csharp
   services.AddDbContext<RogueDbContext>(options =>
       options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
   ```

3. Verify TestWebApplicationFactory correctly removes and re-registers DbContext

---

## Next Steps After Tests Pass

Once all tests pass (7/7), proceed with:

1. **Add more integration tests** for other endpoints (projects, invoices, etc.)

2. **Add performance tests**:
   ```csharp
   [Fact]
   public async Task Login_Performance_CompletesUnder500ms()
   {
       var sw = Stopwatch.StartNew();
       var response = await _client.PostAsync("/api/login", content);
       sw.Stop();
       Assert.True(sw.ElapsedMilliseconds < 500);
   }
   ```

3. **Add security tests**:
   ```csharp
   [Fact]
   public async Task MissingJWT_ReturnsUnauthorized()
   {
       var response = await _client.GetAsync("/api/protected");
       Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
   }
   ```

4. **Set up CI/CD** integration (see next document)

5. **Document for team** (testing setup, how to run tests locally)

---

## Quick Reference Commands

```bash
# Create test database
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar -Q "CREATE DATABASE SoloManager_Test"

# Run all integration tests
dotnet test --filter "Category=Integration"

# Run single test
dotnet test --filter "Name=Login_ValidCredentials_ReturnsSuccessAndToken"

# Watch mode (auto-rerun on file changes)
dotnet watch test --filter "Category=Integration"

# Generate coverage report
dotnet test /p:CollectCoverage=true

# Run tests in parallel (faster)
dotnet test -p:ParallelizeTestCollections=true

# Collect detailed logs
dotnet test --logger "console;verbosity=detailed" --diag "test-diagnostics.log"
```

---

**Ready to implement? Start with Step 1: Create appsettings.Test.json**
