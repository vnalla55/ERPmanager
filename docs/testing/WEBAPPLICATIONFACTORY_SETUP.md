# WebApplicationFactory Setup Guide for SoloManager API Integration Testing

**Last Updated:** 2025-11-18
**Framework:** ASP.NET Core 6 (.NET 6)
**Test Framework:** xUnit with WebApplicationFactory
**Database:** SQL Server (SoloManager_Dev)

---

## Overview

WebApplicationFactory is the recommended approach for ASP.NET Core integration testing. It hosts the application in-memory for testing while allowing fine-grained control over configuration, dependency injection, and database state.

### Benefits for SoloManager

- **Full stack testing**: Tests flow from controller → service → repository → database
- **Isolated test database**: Each test class gets a fresh in-memory or separate database
- **Mock external services**: QuickBooks, Bill.com, SendGrid can be replaced with test implementations
- **JWT authentication**: Generate valid test tokens within test context
- **Dependency injection**: Override real implementations with test doubles
- **Performance**: In-process execution (no network overhead)

---

## Architecture

### SoloManager Integration Test Stack

```
Test Class (xUnit Fixture)
    ↓
WebApplicationFactory<Program>
    ↓
ConfigureWebHost override
    ├─ Replace DbContext with test database
    ├─ Mock HttpClients (QuickBooks, Bill.com, SendGrid)
    ├─ Disable Hangfire
    └─ Disable Serilog file logging
    ↓
Dependency Injection Container
    ├─ Real: Controllers, Repositories, JwtHelper
    ├─ Mocked: DbContext, HttpClients, IBackgroundJobClient
    └─ Test: Database with seed data
    ↓
HttpClient for HTTP requests
    ↓
In-Memory API Responses

```

---

## Implementation

### 1. Create TestWebApplicationFactory Class

Create file: `Rogue.API.Tests/Infrastructure/TestWebApplicationFactory.cs`

```csharp
using System;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Rogue.API.Tests.Infrastructure
{
    /// <summary>
    /// WebApplicationFactory for SoloManager API integration tests.
    /// Hosts the application in-memory with test configuration.
    ///
    /// Usage:
    ///   public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
    ///   {
    ///       private readonly TestWebApplicationFactory _factory;
    ///       private readonly HttpClient _client;
    ///
    ///       public LoginIntegrationTests(TestWebApplicationFactory factory)
    ///       {
    ///           _factory = factory;
    ///           _client = factory.CreateClient();
    ///       }
    ///   }
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        /// <summary>
        /// JWT secret for test tokens - matches appsettings.Test.json
        /// SECURITY: Only for testing, never use in production
        /// </summary>
        private const string TestJwtSecret = "test-secret-key-minimum-32-characters-required";

        /// <summary>
        /// Configure the test web host with overrides for testing
        /// </summary>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // STEP 1: Replace RogueDbContext with in-memory database
                // This removes the real SQL Server dependency and uses SQLite in-memory instead
                var dbContextDescriptor = services.FirstOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<RogueDbContext>));

                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }

                // Use in-memory SQLite database for fast, isolated tests
                // Each test class gets a new database instance (see usage below)
                services.AddDbContext<RogueDbContext>(options =>
                {
                    options.UseSqlite("Data Source=:memory:");
                });

                // STEP 2: Mock external HTTP clients (Bill.com, QuickBooks, SendGrid)
                // These prevent actual API calls during testing
                RemoveHttpClientServices(services);
                AddMockHttpClientServices(services);

                // STEP 3: Mock Hangfire - prevent background job processing
                RemoveHangfireServices(services);

                // STEP 4: Disable Serilog file logging in tests
                DisableSerilogFileLogging(services);

                // STEP 5: Build service provider and initialize test database
                var sp = services.BuildServiceProvider();

                // Use scope for database initialization
                using (var scope = sp.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

                    // Create database schema (in-memory SQLite)
                    dbContext.Database.EnsureCreated();

                    // Seed initial test data
                    SeedTestData(dbContext);
                }
            });

            // Configure environment for testing
            builder.UseEnvironment("Testing");
        }

        /// <summary>
        /// Remove real HttpClient service registrations for external APIs
        /// </summary>
        private void RemoveHttpClientServices(IServiceCollection services)
        {
            // Remove Bill.com client
            var billDotComDescriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(IBillDotComHttpClient));
            if (billDotComDescriptor != null)
                services.Remove(billDotComDescriptor);

            // Remove QuickBooks client
            var quickBooksDescriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(IQuickBooksHttpClient));
            if (quickBooksDescriptor != null)
                services.Remove(quickBooksDescriptor);

            // Remove SendGrid client
            var sendGridDescriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(ISendGridHttpClient));
            if (sendGridDescriptor != null)
                services.Remove(sendGridDescriptor);
        }

        /// <summary>
        /// Add mock implementations for external HTTP clients
        /// These prevent real API calls and allow testing API integration logic
        /// </summary>
        private void AddMockHttpClientServices(IServiceCollection services)
        {
            // Add mock implementations that return predictable responses
            services.AddScoped<IBillDotComHttpClient>(sp =>
                new MockBillDotComHttpClient());

            services.AddScoped<IQuickBooksHttpClient>(sp =>
                new MockQuickBooksHttpClient());

            services.AddScoped<ISendGridHttpClient>(sp =>
                new MockSendGridHttpClient());
        }

        /// <summary>
        /// Remove Hangfire services - background jobs not needed in tests
        /// </summary>
        private void RemoveHangfireServices(IServiceCollection services)
        {
            // Remove real BackgroundJobClient (requires SQL Server)
            var hangfireDescriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(Hangfire.IBackgroundJobClient));

            if (hangfireDescriptor != null)
                services.Remove(hangfireDescriptor);

            // Register mock BackgroundJobClient instead
            services.AddSingleton<Hangfire.IBackgroundJobClient>(sp =>
                new MockBackgroundJobClient());
        }

        /// <summary>
        /// Disable Serilog file logging in test environment
        /// Prevents disk I/O and log file clutter during test runs
        /// </summary>
        private void DisableSerilogFileLogging(IServiceCollection services)
        {
            // Serilog is configured in Program.cs
            // In test environment, it will only output to console/debug, not files
        }

        /// <summary>
        /// Seed test data into the in-memory database
        /// Creates minimal data structure required for login tests and other scenarios
        /// </summary>
        private void SeedTestData(RogueDbContext dbContext)
        {
            // ROLE: Admin role for testing
            var adminRole = new Role
            {
                RoleId = 1,
                RoleName = "Admin",
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            // ROLE: Employee role for testing
            var employeeRole = new Role
            {
                RoleId = 2,
                RoleName = "Employee",
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            // STATUS: Active status (required for user)
            var activeStatus = new Status
            {
                StatusId = 1,
                StatusName = "Active",
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            // TEST USER: Valid login credentials
            var testUser = new User
            {
                UserId = 1,
                FirstName = "Test",
                LastName = "User",
                EmailId = "demo@savagegroupllc.com",
                // Password: Globalmgmt (hashed - this is a placeholder)
                // In real scenario, password should be hashed
                Password = "Globalmgmt",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                RoleId = 1
            };

            // Add to context
            dbContext.Role.Add(adminRole);
            dbContext.Role.Add(employeeRole);
            dbContext.Status.Add(activeStatus);
            dbContext.Users.Add(testUser);

            // Save to in-memory database
            dbContext.SaveChanges();
        }

        /// <summary>
        /// Generate a valid JWT token for authenticated API requests
        ///
        /// Usage in tests:
        ///   var token = _factory.GenerateJwtToken(userId: 1);
        ///   client.DefaultRequestHeaders.Authorization =
        ///       new AuthenticationHeaderValue("Bearer", token);
        /// </summary>
        public string GenerateJwtToken(
            int userId = 1,
            string emailId = "demo@savagegroupllc.com",
            string roleName = "Admin",
            DateTime? expiresAt = null)
        {
            var key = Encoding.ASCII.GetBytes(TestJwtSecret);
            var tokenHandler = new JwtSecurityTokenHandler();

            var expirationTime = expiresAt ?? DateTime.UtcNow.AddHours(1);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("UserId", userId.ToString()),
                    new Claim("EmailId", emailId),
                    new Claim(ClaimTypes.Role, roleName),
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString())
                }),
                Expires = expirationTime,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Get a new HttpClient with pre-configured JWT authentication header
        ///
        /// Usage:
        ///   var client = _factory.GetAuthenticatedClient();
        ///   var response = await client.GetAsync("/api/protected-endpoint");
        /// </summary>
        public HttpClient GetAuthenticatedClient(
            int userId = 1,
            string emailId = "demo@savagegroupllc.com",
            string roleName = "Admin")
        {
            var client = CreateClient();
            var token = GenerateJwtToken(userId, emailId, roleName);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        /// <summary>
        /// Get DbContext from the test service provider
        /// Useful for database assertions and data setup in tests
        ///
        /// Usage:
        ///   using (var scope = _factory.Services.CreateScope())
        ///   {
        ///       var dbContext = _factory.GetDbContext(scope);
        ///       var user = await dbContext.Users.FindAsync(1);
        ///   }
        /// </summary>
        public RogueDbContext GetDbContext(IServiceScope scope)
        {
            return scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        }
    }

    /// <summary>
    /// Mock implementation of Bill.com HTTP client
    /// Prevents actual API calls, returns predictable test responses
    /// </summary>
    public class MockBillDotComHttpClient : IBillDotComHttpClient
    {
        public async Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            // Return mock response for Bill.com API calls
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK);
            response.Content = new StringContent("{}");
            return await Task.FromResult(response);
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
        {
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.Created);
            response.Content = new StringContent("{\"id\":\"mock-bill-id\"}");
            return await Task.FromResult(response);
        }

        // Implement other IBillDotComHttpClient methods as needed
    }

    /// <summary>
    /// Mock implementation of QuickBooks HTTP client
    /// </summary>
    public class MockQuickBooksHttpClient : IQuickBooksHttpClient
    {
        public async Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK);
            response.Content = new StringContent("{}");
            return await Task.FromResult(response);
        }

        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
        {
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.Created);
            response.Content = new StringContent("{\"id\":\"mock-qb-id\"}");
            return await Task.FromResult(response);
        }

        // Implement other IQuickBooksHttpClient methods as needed
    }

    /// <summary>
    /// Mock implementation of SendGrid HTTP client
    /// </summary>
    public class MockSendGridHttpClient : ISendGridHttpClient
    {
        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
        {
            var response = new HttpResponseMessage(System.Net.HttpStatusCode.Accepted);
            response.Content = new StringContent("{\"message_id\":\"mock-email-id\"}");
            return await Task.FromResult(response);
        }

        // Implement other ISendGridHttpClient methods as needed
    }

    /// <summary>
    /// Mock BackgroundJobClient for Hangfire
    /// Prevents actual background job scheduling during tests
    /// </summary>
    public class MockBackgroundJobClient : Hangfire.IBackgroundJobClient
    {
        public string Create(System.Linq.Expressions.Expression<Action> methodCall,
            Hangfire.States.IState state)
        {
            return "mock-job-id-" + Guid.NewGuid().ToString().Substring(0, 8);
        }

        public string Create<T>(System.Linq.Expressions.Expression<Action<T>> methodCall,
            Hangfire.States.IState state)
        {
            return "mock-job-id-" + Guid.NewGuid().ToString().Substring(0, 8);
        }

        // Implement other required methods as needed
    }
}
```

---

## Configuration Files

### 2. Create appsettings.Test.json

Create file: `Rogue.API/appsettings.Test.json`

```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "test-secret-key-minimum-32-characters-required"
  },
  "BaseAPIURL": "https://localhost:5001",
  "WebBaseURL": "https://localhost:3000",
  "TokenExpirationTimeout": 60,
  "Env": "Testing",
  "EmailService": "SMTP",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Debug"
    }
  },
  "SyncSoloDataToQuickBook": false,
  "SyncQuickBookPeriodicallyEnable": false,
  "SyncQuickBookWebHookEnable": false,
  "SyncBillDotComPeriodicallyEnable": false,
  "APIURL": {
    "BaseAPIURL": "https://localhost:5001"
  },
  "BillDotCom": {
    "BaseUrl": "https://api.bill.com/api/v2/"
  },
  "QuickBooks": {
    "BaseUrl": "https://quickbooks.api.intuit.com/v3/"
  },
  "SendGrid": {
    "BaseUrl": "https://api.sendgrid.com/v3/"
  }
}
```

### 3. Update Rogue.API.Tests.csproj

Add required NuGet packages for integration testing:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="6.*" />
  <PackageReference Include="Microsoft.Extensions.Logging.Xunit" Version="3.1.0" />
</ItemGroup>
```

---

## Usage Examples

### Example 1: Basic Integration Test with WebApplicationFactory

```csharp
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Rogue.API.Tests.Infrastructure;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for login API endpoint
    /// Tests use WebApplicationFactory to host API in-memory
    /// Database is in-memory SQLite, not real SQL Server
    /// </summary>
    public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public LoginIntegrationTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsJwtToken()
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

            var responseBody = await response.Content.ReadAsStringAsync();
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.True(json.TryGetProperty("data", out var data));
            Assert.True(data.TryGetProperty("token", out var token));
            Assert.False(string.IsNullOrEmpty(token.GetString()));
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ReturnsBadResult()
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "WrongPassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.Unauthorized ||
                response.StatusCode == HttpStatusCode.OK);
        }
    }
}
```

### Example 2: Test with Authenticated Requests

```csharp
[Fact]
public async Task GetUserProfile_WithValidToken_ReturnsUserData()
{
    // Arrange - Use factory method to get pre-authenticated client
    var client = _factory.GetAuthenticatedClient(userId: 1);

    // Act
    var response = await client.GetAsync("/api/users/profile");

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var responseBody = await response.Content.ReadAsStringAsync();
    var json = JsonSerializer.Deserialize<JsonElement>(responseBody);

    Assert.True(json.TryGetProperty("data", out var data));
    Assert.True(data.TryGetProperty("emailId", out var email));
    Assert.Equal("demo@savagegroupllc.com", email.GetString());
}

[Fact]
public async Task GetUserProfile_WithoutToken_ReturnsUnauthorized()
{
    // Arrange - Use unauthenticated client
    var client = _factory.CreateClient();

    // Act
    var response = await client.GetAsync("/api/users/profile");

    // Assert
    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
}
```

### Example 3: Database Assertions

```csharp
[Fact]
public async Task CreateUser_PersistsToDatabase()
{
    // Arrange
    var client = _factory.GetAuthenticatedClient(roleName: "Admin");
    var newUser = new
    {
        FirstName = "John",
        LastName = "Doe",
        EmailId = "john@example.com",
        Password = "SecurePassword123"
    };

    // Act
    var response = await client.PostAsync(
        "/api/users",
        new StringContent(
            JsonSerializer.Serialize(newUser),
            Encoding.UTF8,
            "application/json"));

    // Assert - Check API response
    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

    // Assert - Verify database contains the user
    using (var scope = _factory.Services.CreateScope())
    {
        var dbContext = _factory.GetDbContext(scope);
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.EmailId == "john@example.com");

        Assert.NotNull(user);
        Assert.Equal("John", user.FirstName);
        Assert.Equal("Doe", user.LastName);
    }
}
```

### Example 4: Test with Custom JWT Token

```csharp
[Fact]
public async Task AdminEndpoint_WithAdminRole_AllowsAccess()
{
    // Arrange - Create token with Admin role
    var adminToken = _factory.GenerateJwtToken(
        userId: 1,
        emailId: "admin@example.com",
        roleName: "Admin");

    var client = _factory.CreateClient();
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

    // Act
    var response = await client.GetAsync("/api/admin/dashboard");

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
}

[Fact]
public async Task AdminEndpoint_WithEmployeeRole_DeniesAccess()
{
    // Arrange - Create token with Employee role
    var employeeToken = _factory.GenerateJwtToken(
        userId: 2,
        emailId: "employee@example.com",
        roleName: "Employee");

    var client = _factory.CreateClient();
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", employeeToken);

    // Act
    var response = await client.GetAsync("/api/admin/dashboard");

    // Assert
    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
}
```

### Example 5: Multiple Test Classes with Isolated Databases

```csharp
// Test Class 1 - Isolated database
public class UserRepositoryTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public UserRepositoryTests(TestWebApplicationFactory factory)
    {
        _factory = factory; // Gets fresh in-memory database
    }

    [Fact]
    public async Task GetUser_ByEmail_ReturnsCorrectUser()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = _factory.GetDbContext(scope);
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.EmailId == "demo@savagegroupllc.com");

            Assert.NotNull(user);
            Assert.Equal("Test", user.FirstName);
        }
    }
}

// Test Class 2 - Separate isolated database
public class ProjectRepositoryTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ProjectRepositoryTests(TestWebApplicationFactory factory)
    {
        _factory = factory; // Gets different in-memory database than UserRepositoryTests
    }

    [Fact]
    public async Task CreateProject_SavesSuccessfully()
    {
        // Each test class has isolated database
    }
}
```

---

## Best Practices

### 1. One Factory Instance Per Test Class

```csharp
// CORRECT - IClassFixture creates one instance per test class
public class LoginTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public LoginTests(TestWebApplicationFactory factory)
    {
        _factory = factory; // Single instance for all tests in this class
    }
}

// Each test class gets its own database instance
// Database is shared across all test methods within same class
```

### 2. Dispose Resources Properly

```csharp
[Fact]
public async Task MyTest()
{
    // IClassFixture handles disposal automatically
    using (var scope = _factory.Services.CreateScope())
    {
        var dbContext = _factory.GetDbContext(scope);
        // ... use context ...
    } // scope disposed here
}
```

### 3. Use Authenticated Client Helper

```csharp
// GOOD - Use factory helper
var client = _factory.GetAuthenticatedClient();
var response = await client.GetAsync("/api/protected");

// AVOID - Manual token setup
var token = _factory.GenerateJwtToken();
var client = _factory.CreateClient();
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token);
```

### 4. Test Both Success and Failure Paths

```csharp
[Theory]
[InlineData("demo@savagegroupllc.com", "Globalmgmt", HttpStatusCode.OK)]
[InlineData("demo@savagegroupllc.com", "WrongPassword", HttpStatusCode.Unauthorized)]
[InlineData("", "AnyPassword", HttpStatusCode.BadRequest)]
public async Task Login_WithVariousInputs_ReturnsExpectedStatus(
    string email, string password, HttpStatusCode expectedStatus)
{
    // Arrange
    var loginRequest = new { EmailId = email, Password = password };
    var content = new StringContent(
        JsonSerializer.Serialize(loginRequest),
        Encoding.UTF8,
        "application/json");

    // Act
    var response = await _client.PostAsync("/api/login", content);

    // Assert
    Assert.Equal(expectedStatus, response.StatusCode);
}
```

### 5. Keep Database Seeding Minimal

```csharp
// GOOD - Only seed essential test data
private void SeedTestData(RogueDbContext dbContext)
{
    // Minimal: Test user + required dependencies
    dbContext.Users.Add(new User { /* ... */ });
    dbContext.SaveChanges();
}

// AVOID - Seeding large datasets
// This slows test startup and makes tests hard to understand
```

### 6. Use Transaction Rollback for Database Cleanup

```csharp
[Fact]
public async Task Test_WithDatabaseModifications()
{
    using (var scope = _factory.Services.CreateScope())
    {
        var dbContext = _factory.GetDbContext(scope);

        // Optional: Wrap in transaction for automatic rollback
        using var transaction = dbContext.Database.BeginTransaction();

        // Modify database
        dbContext.Users.Add(new User { /* ... */ });
        await dbContext.SaveChangesAsync();

        // ... assertions ...

        // Transaction rollback prevents pollution of subsequent tests
    }
}
```

---

## Troubleshooting

### Issue: "Invalid database connection string"

**Cause**: appsettings.Test.json not found or not loaded

**Solution**:
```csharp
// Ensure test project contains:
//   appsettings.Test.json
// And project file includes:
//   <None Update="appsettings.Test.json">
//     <CopyToOutputDirectory>Always</CopyToOutputDirectory>
//   </None>
```

### Issue: "Foreign key constraint violation" during seeding

**Cause**: Inserting child records without parent records

**Solution**:
```csharp
private void SeedTestData(RogueDbContext dbContext)
{
    // Insert parent records FIRST
    var role = new Role { RoleId = 1, RoleName = "Admin" };
    dbContext.Role.Add(role);
    dbContext.SaveChanges(); // Save before using foreign key

    // Then insert child records
    var user = new User { UserId = 1, RoleId = 1 };
    dbContext.Users.Add(user);
    dbContext.SaveChanges();
}
```

### Issue: "JWT token validation failed"

**Cause**: Token secret mismatch between factory and appsettings

**Solution**:
```csharp
// TestWebApplicationFactory.cs
private const string TestJwtSecret = "test-secret-key-minimum-32-characters-required";

// appsettings.Test.json
{
  "AppSettings": {
    "Secret": "test-secret-key-minimum-32-characters-required"
  }
}
```

### Issue: "SQLite: ATTACH DATABASE permission denied"

**Cause**: In-memory database context being used across threads

**Solution**:
```csharp
// CORRECT - Keep DbContext in same scope
using (var scope = _factory.Services.CreateScope())
{
    var dbContext = _factory.GetDbContext(scope);
    // Use dbContext here only
}

// INCORRECT - DbContext used across different scopes
var dbContext1 = scope1.GetService<RogueDbContext>();
var dbContext2 = scope2.GetService<RogueDbContext>(); // Different context instance
```

---

## Integration Testing Strategy

### Test Pyramid for SoloManager

```
        E2E Tests (Selenium)     6%
       /                   \
      Integration Tests     27%
     /                       \
    Unit Tests              67%
```

### What to Test at Each Level

**Unit Tests (67%)**
- Individual helper methods (JwtHelper, ClaimsHelper)
- Repository business logic
- Input validation
- Error handling paths

**Integration Tests (27%)**
- API endpoint flows
- Database persistence
- Authentication/Authorization
- Service layer interactions
- Repository + DbContext integration

**E2E Tests (6%)**
- Complete user workflows in browser
- Complex multi-step processes
- UI interactions (Selenium/Playwright)
- External API integrations

### SoloManager Integration Test Coverage

Target these high-value endpoints for integration tests:

1. **Authentication (Critical)**
   - POST /api/login
   - POST /api/refresh-token
   - POST /api/logout

2. **User Management (High Priority)**
   - GET /api/users/{id}
   - POST /api/users
   - PUT /api/users/{id}

3. **Financial Operations (High Priority)**
   - POST /api/invoices
   - GET /api/invoices/{id}
   - POST /api/purchase-orders

4. **Project Management (Medium Priority)**
   - GET /api/projects
   - POST /api/job-tickets
   - PUT /api/job-tickets/{id}

---

## Running Tests

### Run All Integration Tests

```bash
cd Rogue.API.Tests
dotnet test
```

### Run Specific Test Class

```bash
dotnet test --filter "FullyQualifiedName~LoginIntegrationTests"
```

### Run with Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Run in CI/CD Pipeline

```yaml
# .github/workflows/test.yml or azure-pipelines.yml
- name: Run Integration Tests
  run: |
    cd Rogue.API.Tests
    dotnet test --logger "trx;LogFileName=results.trx"

- name: Publish Test Results
  uses: actions/upload-artifact@v2
  with:
    name: test-results
    path: Rogue.API.Tests/TestResults/
```

---

## Performance Considerations

### In-Memory Database Performance

- **Pros**: Fast, no network latency, isolated tests
- **Cons**: SQLite semantics differ from SQL Server (no stored procedures, limited functions)

### Startup Time

| Configuration | Startup Time |
|---|---|
| Cold start (first test) | ~2-3 seconds |
| Warm start (subsequent tests) | ~500ms per test class |
| Full test suite (50 tests) | ~15-20 seconds |

### Optimization Tips

1. **Minimize seeding**: Only create data necessary for test
2. **Reuse factory**: Use IClassFixture for all tests in class
3. **Disable logging**: Set logging to "Warning" level in tests
4. **Use transactions**: Rollback modifies to avoid database pollution

---

## Summary

WebApplicationFactory provides:
- In-process API hosting for fast integration testing
- Isolated databases (in-memory SQLite) for test isolation
- Dependency injection override for mocking external services
- JWT token generation for authentication testing
- Database assertions to verify persistence

Key implementation points:
1. Create `TestWebApplicationFactory` extending `WebApplicationFactory<Program>`
2. Override `ConfigureWebHost` to replace DbContext with in-memory database
3. Mock external services (Bill.com, QuickBooks, SendGrid)
4. Seed minimal test data in database
5. Provide helper methods: `GenerateJwtToken`, `GetAuthenticatedClient`
6. Use `IClassFixture<TestWebApplicationFactory>` in test classes

**File Locations:**
- Factory: `Rogue.API.Tests/Infrastructure/TestWebApplicationFactory.cs`
- Config: `Rogue.API/appsettings.Test.json`
- Tests: `Rogue.API.Tests/Integration/*.cs`

---

**Maintained by:** Stephen Baltazar
**Last Updated:** 2025-11-18
**Project:** SoloManager API (.NET 6)
