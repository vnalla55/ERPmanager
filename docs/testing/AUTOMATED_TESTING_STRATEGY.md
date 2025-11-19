# SoloManager Automated Testing Strategy

**Version:** 1.0
**Last Updated:** 2025-11-18
**Status:** Draft - Awaiting Review & Approval
**Objective:** Enable fast test-driven development (TDD) with `dotnet watch test` for instant feedback without manual backend/frontend startup

---

## Executive Summary

**User Requirement:** "I want it to be able to change code and then it can test to make sure it didn't break any code and the new code works without me having to start the backend then the frontend"

**Solution:** Implement a three-tier test strategy with watch-mode automation that validates code changes in <60 seconds with zero manual setup.

**Current State:**
- 75% test failure rate with unknown coverage
- Existing `Rogue.API.Tests` project (xUnit, WebApplicationFactory)
- 104 API controllers, 91 repositories, 379 database tables
- Repository pattern with service layer

**Target State:**
- 95%+ code coverage with 0% flaky tests
- 3-step testing hierarchy: Unit → Integration → E2E
- Automated watch-mode execution within development workflow
- Full test suite runs in <5 minutes, single test in <10 seconds

---

## Part 1: Test Strategy Overview

### 1.1 Three-Tier Test Pyramid

```
                    E2E Tests
                   /         \
                 6%            6%
               /                 \
              /                   \
           Integration Tests
          /                    \
        27%                      27%
       /                          \
      /                            \
   Unit Tests
  67%              67%
  ========================
  Total: 100% | ~3000-5000 tests
  Target Coverage: 95%+
```

#### Tier 1: Unit Tests (67% - ~2000 tests)

**Purpose:** Fast, isolated validation of business logic without database or HTTP

**Scope:**
- Business logic in `Rogue.Common` (utilities, validators, calculators)
- Service layer logic (business rules, transformations, calculations)
- Repository interfaces and contracts
- Helper functions and extensions

**Technology Stack:**
- **Framework:** xUnit
- **Assertions:** FluentAssertions (`Assert.That().Should()` syntax)
- **Mocking:** Moq for repository/service dependencies
- **Test Doubles:** Fakes for external services (QuickBooks, Bill.com, SendGrid)

**Execution:** < 5 seconds for full suite

**Example Test Structure:**
```csharp
[UnitTest]
public class InvoiceCalculatorTests
{
    private readonly Mock<IItemRepository> _mockItemRepo;
    private readonly InvoiceCalculator _calculator;

    public InvoiceCalculatorTests()
    {
        _mockItemRepo = new Mock<IItemRepository>();
        _calculator = new InvoiceCalculator(_mockItemRepo.Object);
    }

    [Fact(DisplayName = "Calculate total with tax should add tax to subtotal")]
    public void CalculateTotal_WithTax_AddsTaxToSubtotal()
    {
        // Arrange
        var invoice = new InvoiceData { Subtotal = 100m, TaxRate = 0.1m };

        // Act
        var total = _calculator.CalculateTotal(invoice);

        // Assert
        total.Should().Be(110m);
    }
}
```

---

#### Tier 2: Integration Tests (27% - ~1000 tests)

**Purpose:** Validate layers work together (controllers + services + repositories + database)

**Scope:**
- API controller endpoints (POST, GET, PUT, DELETE)
- Repository + DbContext interactions
- Service + Repository integration
- Authentication/Authorization flows
- Error handling across layers
- Business workflow validation

**Technology Stack:**
- **Framework:** xUnit with WebApplicationFactory
- **HTTP Client:** HttpClient via factory
- **Database:** SQLite in-memory (via EF Core in-memory provider) for speed, SQL Server test container for schema validation
- **Assertions:** FluentAssertions
- **Database Seeding:** TestDataBuilder pattern for consistent test data

**Database Strategy:**
```
LOCAL DEVELOPMENT (Fast Feedback)
├─ SQLite In-Memory
│  ├─ Speed: < 100ms per test
│  ├─ Setup: No external dependencies
│  └─ Use: 90% of integration tests
└─ SQL Server TestContainer
   ├─ Speed: 2-5 seconds per test
   ├─ Setup: Docker required
   └─ Use: Schema validation tests (10% of integration tests)

CI/CD PIPELINE
├─ SQLite In-Memory (fast feedback)
├─ SQL Server TestContainer (schema validation)
└─ Real Database (deployment verification)
```

**Execution:** < 30 seconds for full suite

**Example Test Structure:**
```csharp
[IntegrationTest]
public class LoginApiIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly RogueDbContext _dbContext;

    public LoginApiIntegrationTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _dbContext = factory.Services.GetRequiredService<RogueDbContext>();
    }

    [Fact(DisplayName = "POST /api/login with valid credentials returns 200 and JWT token")]
    public async Task Login_ValidCredentials_Returns200AndJwtToken()
    {
        // Arrange
        var user = new UserTestDataBuilder()
            .WithEmail("test@example.com")
            .WithPassword("SecurePassword123")
            .Build();
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        var loginRequest = new { EmailId = "test@example.com", Password = "SecurePassword123" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var responseData = await response.Content.ReadAsAsync<LoginResponse>();
        responseData.Token.Should().NotBeNullOrEmpty();
    }
}
```

---

#### Tier 3: E2E Tests (6% - ~200 tests)

**Purpose:** Validate critical user workflows end-to-end (UI → API → Database)

**Scope:**
- Critical business workflows (login, invoice creation, project setup)
- Multi-step user journeys
- UI interactions with Telerik controls
- Real browser automation
- Post-deployment verification

**Technology Stack:**
- **Framework:** Playwright with xUnit
- **Browser:** Chromium (fast), Firefox (validation), Webkit (edge cases)
- **Headless:** Yes (faster), No (debugging)
- **Page Objects:** POM (Page Object Model) for maintainability
- **Assertions:** FluentAssertions + Playwright assertions

**Execution:** < 120 seconds for critical workflows

**Example Test Structure:**
```csharp
[E2ETest]
public class LoginWorkflowE2ETests
{
    private IPage _page;
    private readonly IBrowserContext _context;

    [Fact(DisplayName = "User can login and navigate to dashboard")]
    public async Task UserLogin_SuccessfullyAccessesDashboard()
    {
        // Arrange
        var browser = await Playwright.Chromium.LaunchAsync(new BrowserLaunchOptions { Headless = true });
        _context = await browser.NewContextAsync();
        _page = await _context.NewPageAsync();

        // Act - Navigate to login
        await _page.GotoAsync("https://localhost:5002/login");

        // Enter credentials
        await _page.FillAsync("input#email", "demo@example.com");
        await _page.FillAsync("input#password", "Password123");

        // Click login button
        await _page.ClickAsync("button:has-text('Login')");

        // Wait for redirect to dashboard
        await _page.WaitForURLAsync("**/dashboard");

        // Assert
        var dashboardTitle = await _page.GetByRole(AriaRole.Heading, new() { NameString = "Dashboard" });
        dashboardTitle.Should().BeVisible();
    }
}
```

---

### 1.2 Test Coverage Targets

| Layer | Target | Critical Paths |
|-------|--------|-----------------|
| **Unit (Business Logic)** | 95%+ | Calculations, validations, transformations |
| **Integration (API)** | 90%+ | All public endpoints, error scenarios |
| **E2E (Workflows)** | 80%+ | Login, invoice creation, project workflow |
| **Overall** | 95%+ | All code paths except infrastructure |

**Coverage Measurement:**
```bash
# Unit test coverage
dotnet test Rogue.API.Tests --collect:"XPlat Code Coverage" --logger trx

# View coverage report
reportgenerator -reports:coverage.xml -targetdir:coverage -reporttypes:Html
```

---

## Part 2: Watch Mode Configuration

### 2.1 Watch Test Execution Workflow

**User Action:** Change code → Watch detects → Tests run automatically → Results displayed

```
STEP 1: File Change Detection
  └─ Edit any .cs file in Rogue.API, Rogue.Web, or Rogue.Common

STEP 2: Automatic Test Filtering
  └─ Unit tests only (fast, < 5 sec): Touch files in Rogue.API/Services or Rogue.Common
  └─ Integration tests (medium, < 30 sec): Touch files in Rogue.API/Controllers or Rogue.API/Repository
  └─ All tests (thorough, < 5 min): Manual execution with --verbose

STEP 3: Test Execution
  ├─ Compile assembly (< 5 sec)
  ├─ Run filtered tests (< 30 sec)
  └─ Display results (pass/fail/coverage)

STEP 4: Feedback Loop
  ├─ ✅ All tests pass → Continue development
  ├─ ❌ Test fails → Shows exact line and assertion that failed
  └─ 🔧 Debug → Fix code → Watch re-runs automatically
```

---

### 2.2 Watch Mode Commands

**Command 1: Watch Unit Tests Only (Fastest)**
```bash
cd Rogue.API.Tests
dotnet watch test --filter "Category=Unit" --verbosity minimal
```
- **Execution Time:** < 5 seconds
- **Use When:** Making small changes to business logic
- **Output:** Only test results, no debug noise

**Command 2: Watch Integration Tests (Recommended)**
```bash
cd Rogue.API.Tests
dotnet watch test --filter "Category=Integration" --verbosity normal
```
- **Execution Time:** < 30 seconds
- **Use When:** Modifying controllers, repositories, or API endpoints
- **Output:** Test results + stack traces on failure

**Command 3: Watch All Tests (Comprehensive)**
```bash
cd Rogue.API.Tests
dotnet watch test --verbosity quiet
```
- **Execution Time:** < 5 minutes
- **Use When:** Ready to push code
- **Output:** Summary statistics, code coverage

**Command 4: Watch with Code Coverage**
```bash
cd Rogue.API.Tests
dotnet watch test --collect:"XPlat Code Coverage" --settings coverlet.runsettings
```
- **Execution Time:** < 6 minutes
- **Use When:** Verifying coverage targets
- **Output:** Coverage report after each test run

---

### 2.3 .NET Watch Configuration File

**Create:** `Rogue.API.Tests/dotnet-watch.json`

```json
{
  "watch": {
    "action": "run",
    "include": [
      "../Rogue.API/**/*.cs",
      "../Rogue.Common/**/*.cs",
      "../Rogue.Web/**/*.cs",
      "**/*.cs"
    ],
    "exclude": [
      "../**/bin/**",
      "../**/obj/**",
      "../**/*.Designer.cs",
      "**/.vscode/**"
    ],
    "throttle": 500
  }
}
```

---

### 2.4 IDE Integration

**Visual Studio 2022:**

1. **Menu:** Tools → Options → Test Explorer → Run tests after build
2. **View:** Test Explorer → Filter by "Category" → Select "Unit"
3. **Keyboard:** Alt+T, T to run tests, Ctrl+, then T to re-run failed tests

**VS Code:**

1. **Install:** C# extension + .NET Test Explorer extension
2. **Command Palette:** (Ctrl+Shift+P) → "Run All Tests"
3. **Sidebar:** View → Explorer → .NET Test Explorer → Right-click test → Run

**JetBrains Rider:**

1. **View:** Tool Windows → Unit Tests
2. **Run:** Alt+Shift+F10 → Select test class/method
3. **Watch:** Click watch icon on test class

---

## Part 3: Test Infrastructure

### 3.1 Test Project Structure

```
Rogue.API.Tests/
├── Integration/                    # API + Repository + Service tests
│   ├── LoginApiIntegrationTests.cs
│   ├── InvoiceApiIntegrationTests.cs
│   ├── JobTicketApiIntegrationTests.cs
│   └── ...
├── Unit/                          # Business logic isolation tests
│   ├── Services/
│   │   ├── InvoiceCalculatorTests.cs
│   │   ├── JobTicketValidatorTests.cs
│   │   └── ...
│   └── Repositories/
│       ├── UserRepositoryTests.cs
│       └── ...
├── E2E/                           # Workflow tests (Playwright)
│   ├── LoginWorkflowE2ETests.cs
│   ├── InvoiceWorkflowE2ETests.cs
│   └── ...
├── Fixtures/                      # Test data builders and helpers
│   ├── TestWebApplicationFactory.cs
│   ├── TestDatabaseSeeder.cs
│   ├── UserTestDataBuilder.cs
│   ├── InvoiceTestDataBuilder.cs
│   └── ...
├── Mocks/                         # Mock implementations
│   ├── MockQuickBooksService.cs
│   ├── MockBillComService.cs
│   └── MockEmailService.cs
├── PageObjects/                   # Playwright page objects
│   ├── LoginPage.cs
│   ├── InvoicePage.cs
│   └── ...
├── appsettings.test.json         # Test-specific configuration
├── coverlet.runsettings          # Code coverage configuration
├── xunit.runner.json             # xUnit configuration
└── Rogue.API.Tests.csproj        # Test project file
```

**Rogue.Common.Tests/** (Future)
```
Rogue.Common.Tests/
├── Unit/
│   ├── Models/
│   │   ├── InvoiceTests.cs
│   │   └── ProjectTests.cs
│   ├── Validators/
│   │   └── ...
│   └── Extensions/
│       └── ...
└── Fixtures/
    └── TestDataBuilders/
```

---

### 3.2 WebApplicationFactory for Integration Tests

**Create:** `Rogue.API.Tests/Fixtures/TestWebApplicationFactory.cs`

```csharp
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Factory for creating test instances of the API with in-memory SQLite database
    /// Provides isolated database per test to prevent test pollution
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Startup>
    {
        // Keep connection alive for in-memory SQLite during test
        private SqliteConnection _connection;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove production DbContext
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<RogueDbContext>));
                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }

                // Add in-memory SQLite for fast tests
                services.AddDbContext<RogueDbContext>(options =>
                {
                    // Create SQLite in-memory database
                    _connection = new SqliteConnection("DataSource=:memory:");
                    _connection.Open();

                    options.UseSqlite(_connection);
                    options.EnableDetailedErrors();
                    options.EnableSensitiveDataLogging();
                });

                // Seed test data
                using var scope = services.BuildServiceProvider().CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
                dbContext.Database.EnsureCreated();
                TestDatabaseSeeder.Seed(dbContext);
            });
        }

        public override ValueTask DisposeAsync()
        {
            _connection?.Dispose();
            return base.DisposeAsync();
        }
    }
}
```

---

### 3.3 Test Database Seeder

**Create:** `Rogue.API.Tests/Fixtures/TestDatabaseSeeder.cs`

```csharp
using System;
using System.Collections.Generic;
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    public static class TestDatabaseSeeder
    {
        /// <summary>
        /// Seeds minimal test data required for all integration tests
        /// Called once per test via TestWebApplicationFactory
        /// </summary>
        public static void Seed(RogueDbContext context)
        {
            // Clear existing data
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // Seed users
            var testUser = new User
            {
                UserId = 1,
                EmailId = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Password = BCrypt.Net.BCrypt.HashPassword("TestPassword123"),
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var adminUser = new User
            {
                UserId = 2,
                EmailId = "admin@example.com",
                FirstName = "Admin",
                LastName = "User",
                Password = BCrypt.Net.BCrypt.HashPassword("AdminPassword123"),
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            context.Users.AddRange(testUser, adminUser);

            // Seed company profile
            var company = new Company
            {
                CompanyId = 1,
                CompanyName = "Test Company",
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };
            context.Companies.Add(company);

            // Seed other minimal required data...
            context.SaveChanges();
        }
    }
}
```

---

### 3.4 Test Data Builder Pattern

**Create:** `Rogue.API.Tests/Fixtures/UserTestDataBuilder.cs`

```csharp
using System;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Fluent builder for creating test User instances
    /// Reduces boilerplate in test Arrange sections
    ///
    /// Usage:
    ///   var user = new UserTestDataBuilder()
    ///     .WithEmail("custom@example.com")
    ///     .WithRole("Manager")
    ///     .Build();
    /// </summary>
    public class UserTestDataBuilder
    {
        private string _email = "testuser@example.com";
        private string _firstName = "Test";
        private string _lastName = "User";
        private string _password = "TestPassword123";
        private bool _isActive = true;
        private string _role = "Employee";

        public UserTestDataBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public UserTestDataBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public UserTestDataBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public UserTestDataBuilder WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public UserTestDataBuilder AsInactive()
        {
            _isActive = false;
            return this;
        }

        public UserTestDataBuilder WithRole(string role)
        {
            _role = role;
            return this;
        }

        public User Build()
        {
            return new User
            {
                EmailId = _email,
                FirstName = _firstName,
                LastName = _lastName,
                Password = BCrypt.Net.BCrypt.HashPassword(_password),
                IsActive = _isActive,
                CreatedDate = DateTime.UtcNow
            };
        }
    }
}
```

---

### 3.5 Test Attributes for Filtering

**Create:** `Rogue.API.Tests/Traits/TestCategoryAttribute.cs`

```csharp
using Xunit;

namespace Rogue.API.Tests.Traits
{
    public static class TestCategory
    {
        public const string Unit = "Unit";
        public const string Integration = "Integration";
        public const string E2E = "E2E";
        public const string Performance = "Performance";
        public const string Smoke = "Smoke";
    }
}

// Usage in tests:
// [Trait("Category", TestCategory.Unit)]
// public class UserServiceTests { }
```

---

### 3.6 Project File Configuration

**Update:** `Rogue.API.Tests/Rogue.API.Tests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <LangVersion>10.0</LangVersion>
  </PropertyGroup>

  <!-- Test Execution Configuration -->
  <PropertyGroup>
    <ParallelizeAssembly>true</ParallelizeAssembly>
    <ParallelizeTestCollections>true</ParallelizeTestCollections>
    <TestFramework>xunit</TestFramework>
  </PropertyGroup>

  <ItemGroup>
    <!-- Testing Frameworks -->
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.1">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>

    <!-- ASP.NET Testing -->
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.20" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="6.*" />

    <!-- Assertions & Mocking -->
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
    <PackageReference Include="Moq" Version="4.20.70" />

    <!-- Code Coverage -->
    <PackageReference Include="coverlet.collector" Version="6.0.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.msbuild" Version="6.0.0">
      <IncludeAssets>build; buildTransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>

    <!-- E2E Testing (Future) -->
    <PackageReference Include="Microsoft.Playwright" Version="1.40.0" />

    <!-- Database TestContainers -->
    <PackageReference Include="Testcontainers" Version="3.5.0" />
    <PackageReference Include="Testcontainers.MsSql" Version="3.5.0" />

    <!-- Password Hashing -->
    <PackageReference Include="BCrypt.Net-Core" Version="1.6.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
    <ProjectReference Include="..\Rogue.Common\Rogue.Common.csproj" />
  </ItemGroup>

</Project>
```

---

### 3.7 Code Coverage Configuration

**Create:** `Rogue.API.Tests/coverlet.runsettings`

```xml
<?xml version="1.0" encoding="utf-8"?>
<RunSettings>
  <!-- Code Coverage Configuration -->
  <DataCollectionRunSettings>
    <DataCollectors>
      <DataCollector friendlyName="XPlat Code Coverage" assemblyQualifiedName="Coverlet.Collector.DataCollection.CoverletInstrumentationMethod, coverlet.collector">
        <Configuration>
          <!-- File exclusions -->
          <ExcludeByFile>
            **/Program.cs,
            **/Startup.cs,
            **/*.Designer.cs,
            **/obj/**
          </ExcludeByFile>

          <!-- Attribute exclusions -->
          <ExcludeByAttribute>
            ExcludeFromCodeCoverage,
            Obsolete,
            GeneratedCode,
            CompilerGenerated
          </ExcludeByAttribute>

          <!-- Coverage format -->
          <Format>opencover</Format>
          <UseSourceLink>true</UseSourceLink>
        </Configuration>
      </DataCollector>
    </DataCollectors>
  </DataCollectionRunSettings>

  <!-- MSTest Configuration -->
  <RunConfiguration>
    <MaxCpuCount>4</MaxCpuCount>
    <ResultsDirectory>.\TestResults</ResultsDirectory>
    <TestSessionTimeout>600000</TestSessionTimeout>
  </RunConfiguration>
</RunSettings>
```

---

### 3.8 xUnit Configuration

**Create:** `Rogue.API.Tests/xunit.runner.json`

```json
{
  "$schema": "https://xunit.net/schema/current/xunit.runner.schema.json",
  "appDomain": "denied",
  "methodDisplay": "method",
  "parallelizeAssembly": true,
  "parallelizeTestCollections": true,
  "maxParallelThreads": 4,
  "shadowCopy": false,
  "internalDiagnosticMessages": false,
  "diagnosticMessages": false,
  "preEnumerateTheories": false
}
```

---

## Part 4: Test Organization & Naming Standards

### 4.1 Test Class Naming Convention

```
[TestTarget][TestScenario]Tests

Examples:
- UserRepositoryTests
- LoginApiIntegrationTests
- InvoiceCalculatorTests
- JobTicketWorkflowE2ETests
```

### 4.2 Test Method Naming Convention

```
[MethodUnderTest]_[Scenario]_[ExpectedResult]

Examples:
- GetUserById_ValidId_ReturnsUser()
- Login_InvalidPassword_Returns401Unauthorized()
- CalculateTax_ValidAmount_ReturnsCorrectTotal()
- CreateInvoice_DuplicateItemCode_ThrowsValidationException()
```

### 4.3 Test Method Structure (AAA Pattern)

```csharp
[Fact(DisplayName = "Clear, business-focused description")]
public void TestMethodName()
{
    // ARRANGE - Set up test data and dependencies
    var user = new UserTestDataBuilder().WithEmail("test@example.com").Build();
    var mockRepository = new Mock<IUserRepository>();
    mockRepository.Setup(r => r.GetUserByIdAsync(1))
        .ReturnsAsync(user);

    // ACT - Execute the method under test
    var result = await _userService.GetUserByIdAsync(1);

    // ASSERT - Verify the result
    result.Should().NotBeNull();
    result.Email.Should().Be("test@example.com");
}
```

### 4.4 Assertion Standards

**Use FluentAssertions (Not xUnit Assert):**

```csharp
// ❌ WRONG - Old style
Assert.NotNull(result);
Assert.Equal(user.Email, "test@example.com");
Assert.True(result.IsActive);

// ✅ CORRECT - FluentAssertions
result.Should().NotBeNull();
result.Email.Should().Be("test@example.com");
result.IsActive.Should().BeTrue();

// ✅ CORRECT - Complex assertions
result.Should()
    .NotBeNull()
    .And.BeOfType<User>()
    .And.Subject.Email.Should().Be("test@example.com");

// ✅ CORRECT - Collections
users.Should().HaveCount(5);
users.Should().AllSatisfy(u => u.IsActive.Should().BeTrue());
users.Should().Contain(u => u.Email == "test@example.com");
```

---

## Part 5: Success Criteria & Metrics

### 5.1 Test Execution Speed Targets

| Test Type | Single Test | Full Suite | Target |
|-----------|-------------|-----------|--------|
| **Unit** | < 100ms | < 5 sec | 67% of tests |
| **Integration** | 100-500ms | < 30 sec | 27% of tests |
| **E2E** | 1-5 sec | < 2 min | 6% of tests |
| **All** | - | < 5 min | 100% |

**Watch Mode Targets:**
- Unit tests only: < 5 seconds from file save to results
- Integration tests: < 30 seconds from file save to results
- Compile time: < 3 seconds
- Database setup: < 1 second per test

---

### 5.2 Code Coverage Targets

| Layer | Target | Minimum |
|-------|--------|---------|
| **Rogue.Common** | 95%+ | 90% |
| **Rogue.API Services** | 95%+ | 90% |
| **Rogue.API Controllers** | 90%+ | 80% |
| **Rogue.API Repositories** | 85%+ | 75% |
| **Overall** | 95%+ | 85% |

**Critical Path Coverage (100% Required):**
- Authentication/Authorization logic
- Payment/Invoice calculations
- Data validation rules
- Error handling paths

**Exclusions (No Coverage Required):**
- Infrastructure code (Program.cs, Startup.cs)
- Entity Framework model configuration
- Third-party integrations (Telerik UI)
- Generated code (migrations, proxies)

---

### 5.3 Test Reliability Targets

| Metric | Target | Definition |
|--------|--------|-----------|
| **Flakiness** | 0% | Tests pass consistently regardless of execution order |
| **Determinism** | 100% | Same input always produces same output |
| **Isolation** | 100% | No test dependencies or shared state |
| **Maintainability** | High | Code reads like documentation |

**Flaky Test Prevention:**
- ❌ Time-dependent assertions (dates, timestamps)
- ❌ Hardcoded delays (Thread.Sleep)
- ❌ File system operations
- ❌ Network calls without mocks
- ❌ Random data without seeds
- ✅ Use mocks for external services
- ✅ Use test doubles (Fake, Mock, Stub)
- ✅ Reset database state per test
- ✅ Use deterministic test data builders

---

### 5.4 Coverage Validation Gates

**Pre-Commit (Local):**
```bash
# Must pass before git commit
dotnet test --collect:"XPlat Code Coverage"
# Verify: Overall > 85%, Critical paths = 100%
```

**Pre-Push (Local):**
```bash
# Must pass before git push
dotnet test --filter "Category=Integration or Category=Unit"
# Verify: All tests pass, no flaky failures
```

**Pre-Merge (CI/CD):**
```bash
# Pipeline must pass before PR merge
dotnet test
dotnet test --collect:"XPlat Code Coverage"
# Verify: 95%+ coverage, all tests pass, E2E smoke tests pass
```

---

## Part 6: Implementation Roadmap

### Phase 1: Foundation (Week 1-2)

- [ ] Set up test infrastructure (WebApplicationFactory, TestDataBuilder, Seeder)
- [ ] Create 20 unit tests for Rogue.Common business logic
- [ ] Create 20 integration tests for key API endpoints (Login, User, Project)
- [ ] Configure watch mode and IDE integration
- [ ] Achieve 40% code coverage

**Commands Ready:**
```bash
dotnet watch test --filter "Category=Unit"
```

---

### Phase 2: Expansion (Week 3-4)

- [ ] Add 50 more integration tests for financial operations (Invoice, PO, Payment)
- [ ] Add 30 unit tests for service layer
- [ ] Create 5 E2E tests for critical workflows (Login, Invoice creation)
- [ ] Achieve 70% code coverage
- [ ] Configure CI/CD pipeline integration

**Commands Ready:**
```bash
dotnet watch test --filter "Category=Integration"
dotnet test --collect:"XPlat Code Coverage"
```

---

### Phase 3: Optimization (Week 5-6)

- [ ] Add remaining tests to reach 95% coverage
- [ ] Identify and fix all flaky tests
- [ ] Optimize performance (aim for < 5 min full suite)
- [ ] Set up continuous code coverage reporting
- [ ] Train team on watch-mode workflow

**Commands Ready:**
```bash
# All test modes fully operational
dotnet watch test  # Default: all categories
dotnet test --configuration Release  # Performance testing
```

---

## Part 7: Troubleshooting Common Issues

### 7.1 Watch Mode Not Triggering

**Problem:** File change detected but tests don't run

**Solutions:**
```bash
# Check watch configuration
dotnet watch --version

# Verify file path watching
dotnet watch test --verbose

# Restart watch (Ctrl+C, then):
dotnet watch test

# Clear build cache
dotnet clean
dotnet build
dotnet watch test
```

---

### 7.2 Flaky Tests (Pass/Fail Randomly)

**Root Causes:**
1. **Timing dependencies** → Use `Wait.Until()` instead of `Thread.Sleep()`
2. **Database state** → Ensure seeder runs per-test, not per-class
3. **Parallel execution** → Add `[CollectionDefinition]` to isolate tests
4. **External APIs** → Mock all HTTP calls

**Fix Example:**
```csharp
// ❌ FLAKY
await Task.Delay(500); // May fail if slower than 500ms
var user = await _client.GetAsync("/api/user");

// ✅ RELIABLE
await _client.GetAsync("/api/user");
var result = await _result.Content.ReadAsAsync<User>();
result.Should().NotBeNull();
```

---

### 7.3 Database Connection Issues

**Problem:** Tests fail with "Cannot connect to database"

**Solutions:**
```bash
# Verify SQLite is installed
dotnet package search sqlite

# Check DbContext configuration
# Ensure TestWebApplicationFactory calls UseSqlite()

# View connection string
dotnet user-secrets list

# Reset test database
rm *.db  # Delete any .db files
dotnet test  # Recreates fresh database
```

---

### 7.4 Test Timeout Issues

**Problem:** Tests run slowly, exceed timeout

**Solutions:**
1. **Parallel Execution:** Ensure `parallelizeTestCollections: true` in xunit.runner.json
2. **Database Size:** Reduce seeded data in TestDatabaseSeeder
3. **Network Calls:** Mock external APIs (QuickBooks, Bill.com, SendGrid)
4. **Compilation:** Use `dotnet build` before `dotnet test` to separate concerns

**Increase Timeout (if necessary):**
```xml
<!-- In xunit.runner.json -->
{
  "longRunningTestSeconds": 30
}
```

---

## Part 8: Integration with CI/CD

### 8.1 GitHub Actions Workflow

**Create:** `.github/workflows/tests.yml`

```yaml
name: Test Suite

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 6.0.x

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore --configuration Release

      - name: Run Unit Tests
        run: dotnet test Rogue.API.Tests --filter "Category=Unit" --no-build --verbosity normal

      - name: Run Integration Tests
        run: dotnet test Rogue.API.Tests --filter "Category=Integration" --no-build --verbosity normal

      - name: Run Code Coverage
        run: dotnet test Rogue.API.Tests --collect:"XPlat Code Coverage" --no-build

      - name: Upload Coverage
        uses: codecov/codecov-action@v3
        with:
          files: ./coverage.xml
          flags: unittests
          name: code-coverage
```

---

## Part 9: Test Examples by Domain

### 9.1 Unit Test: Invoice Calculator

```csharp
[Trait("Category", TestCategory.Unit)]
public class InvoiceCalculatorTests
{
    [Fact(DisplayName = "Calculate subtotal from items")]
    public void CalculateSubtotal_MultipleItems_ReturnsSumOfPrices()
    {
        // Arrange
        var items = new[]
        {
            new InvoiceItem { Quantity = 2, UnitPrice = 50m },
            new InvoiceItem { Quantity = 1, UnitPrice = 100m }
        };
        var calculator = new InvoiceCalculator();

        // Act
        var subtotal = calculator.CalculateSubtotal(items);

        // Assert
        subtotal.Should().Be(200m);
    }

    [Theory(DisplayName = "Apply tax rate correctly")]
    [InlineData(100m, 0.1m, 110m)]
    [InlineData(500m, 0.08m, 540m)]
    [InlineData(0m, 0.1m, 0m)]
    public void CalculateWithTax_VaryingAmounts_AppliesTaxCorrectly(
        decimal subtotal, decimal taxRate, decimal expected)
    {
        // Arrange
        var calculator = new InvoiceCalculator();

        // Act
        var total = calculator.CalculateWithTax(subtotal, taxRate);

        // Assert
        total.Should().Be(expected);
    }

    [Fact(DisplayName = "Discount reduces subtotal")]
    public void ApplyDiscount_PercentageDiscount_ReducesSubtotal()
    {
        // Arrange
        var calculator = new InvoiceCalculator();
        decimal subtotal = 100m;
        decimal discountPercent = 10m;

        // Act
        var discounted = calculator.ApplyDiscount(subtotal, discountPercent);

        // Assert
        discounted.Should().Be(90m);
    }
}
```

---

### 9.2 Integration Test: Login API

```csharp
[Trait("Category", TestCategory.Integration)]
public class LoginApiIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly RogueDbContext _dbContext;

    public LoginApiIntegrationTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        _dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
    }

    [Fact(DisplayName = "POST /api/login with valid credentials returns JWT token")]
    public async Task LoginWithValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var testUser = new UserTestDataBuilder()
            .WithEmail("integration@test.com")
            .WithPassword("TestPass123!")
            .Build();

        _dbContext.Users.Add(testUser);
        await _dbContext.SaveChangesAsync();

        var loginRequest = new { EmailId = "integration@test.com", Password = "TestPass123!" };
        var content = new StringContent(
            JsonSerializer.Serialize(loginRequest),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseData = await response.Content.ReadAsAsync<LoginResponse>();
        responseData.Token.Should().NotBeNullOrEmpty();

        var parts = responseData.Token.Split('.');
        parts.Should().HaveCount(3); // Valid JWT format
    }

    [Fact(DisplayName = "POST /api/login with invalid password returns 401")]
    public async Task LoginWithInvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var testUser = new UserTestDataBuilder()
            .WithEmail("invalidpwd@test.com")
            .WithPassword("CorrectPassword123!")
            .Build();

        _dbContext.Users.Add(testUser);
        await _dbContext.SaveChangesAsync();

        var loginRequest = new { EmailId = "invalidpwd@test.com", Password = "WrongPassword" };
        var content = new StringContent(
            JsonSerializer.Serialize(loginRequest),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/login", content);

        // Assert
        response.StatusCode.Should().NotBe(HttpStatusCode.OK);
    }
}
```

---

### 9.3 E2E Test: Invoice Workflow (Future)

```csharp
[Trait("Category", TestCategory.E2E)]
public class InvoiceWorkflowE2ETests : IAsyncLifetime
{
    private IPage _page;
    private IBrowser _browser;

    public async Task InitializeAsync()
    {
        _browser = await Playwright.Chromium.LaunchAsync(new() { Headless = true });
        var context = await _browser.NewContextAsync();
        _page = await context.NewPageAsync();
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _browser.CloseAsync();
    }

    [Fact(DisplayName = "User can create and save invoice")]
    public async Task CreateInvoice_AllFieldsValid_SavesSuccessfully()
    {
        // Arrange
        await _page.GotoAsync("https://localhost:5002/invoices/create");

        // Act - Fill invoice form
        await _page.FillAsync("input[name='CustomerName']", "Test Customer");
        await _page.FillAsync("input[name='Amount']", "1000");
        await _page.FillAsync("input[name='DueDate']", "2025-12-31");

        // Click save button
        await _page.ClickAsync("button:has-text('Save Invoice')");

        // Wait for success message
        await _page.WaitForSelectorAsync("text=Invoice created successfully");

        // Assert
        var successMessage = await _page.GetByText("Invoice created successfully");
        successMessage.Should().NotBeNull();
    }
}
```

---

## Conclusion

This automated testing strategy enables you to **change code and immediately verify it didn't break anything** with `dotnet watch test`. The three-tier pyramid (unit/integration/E2E) provides fast feedback loops while maintaining comprehensive coverage.

**Next Steps:**
1. Review and approve this strategy
2. Phase 1: Implement test infrastructure (1-2 weeks)
3. Phase 2: Expand test coverage (2 weeks)
4. Phase 3: Optimize and train team (2 weeks)

---

**Document Status:** Ready for Review
**Awaiting:** User approval to proceed with implementation
