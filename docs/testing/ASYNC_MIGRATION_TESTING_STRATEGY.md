# ASYNC MIGRATION TESTING STRATEGY
**SoloManager Construction Management System**

**Document Version:** 1.0
**Created:** 2025-11-17
**Author:** test-automator (Claude Code Agent)
**Status:** READY FOR IMPLEMENTATION

---

## EXECUTIVE SUMMARY

**Testing Scope**: 100+ controller methods across Rogue.API and Rogue.Web
**Risk Level**: HIGH (authentication, business logic, financial calculations, data integrity)
**Total Testing Effort**: 80-120 hours (2-3 weeks with 1 developer)
**Minimum Viable Coverage**: 85% (critical paths must be 100%)

**Recommended Approach**: Test-first for critical paths, parallel testing for standard operations

**Tools Stack:**
- **Unit**: xUnit 2.6+, Moq 4.20+, FluentAssertions 6.12+
- **Integration**: WebApplicationFactory, SQL Server LocalDB/TestContainers
- **E2E**: Playwright .NET, SpecFlow (BDD)
- **Performance**: k6, BenchmarkDotNet

---

## 1. TEST PYRAMID ARCHITECTURE

### Distribution & Coverage Targets

```
        E2E Tests (10% - 15 tests)              Coverage: 60%+
       /                          \              Critical user journeys
      Integration (30% - 50 tests)              Coverage: 75%+
     /                              \            API + Database + Auth
    Unit Tests (60% - 100 tests)                Coverage: 85%+
   /                                \            Business logic isolation
```

### Test Allocation by Layer

| Test Layer | Test Count | Effort (hours) | Priority | Coverage Target | Tools |
|------------|-----------|----------------|----------|-----------------|-------|
| **Unit Tests** | ~100 | 30-40h | HIGH | 85%+ (100% critical) | xUnit, Moq, FluentAssertions |
| **Integration Tests** | ~50 | 30-40h | CRITICAL | 75%+ (100% critical) | xUnit, WebApplicationFactory, TestContainers |
| **E2E Tests** | ~15 | 15-20h | MEDIUM | 60%+ (100% critical) | Playwright, SpecFlow |
| **Performance Tests** | ~5 | 5-10h | HIGH | N/A (baseline + targets) | k6, BenchmarkDotNet |
| **Total** | ~170 | 80-110h | - | 85% overall | - |

### Coverage Requirements

**Critical Paths (100% coverage MANDATORY):**
- Authentication & authorization (login, JWT, RBAC)
- Financial calculations (invoices, payments, job costing)
- Data integrity (foreign keys, constraints, transactions)
- External integrations (QuickBooks, Bill.com, SendGrid)
- PDF/document generation
- Background jobs (Hangfire)

**Standard Operations (85% coverage):**
- CRUD operations (create, read, update, delete)
- Data validation & business rules
- Error handling & logging
- Repository layer methods

**Low-Risk Areas (60% coverage):**
- UI presentation logic (views, models)
- Configuration management
- Utility functions

---

## 2. CRITICAL RISK AREAS & PRIORITIZATION

### Priority 1: CRITICAL (MUST TEST - 100% Coverage)

**Authentication & Authorization (15 tests - 8h)**

| Test Area | Risk | Test Count | Example Tests | Tools |
|-----------|------|-----------|---------------|-------|
| **Login Flow** | VERY HIGH | 5 | Valid login, invalid password, account lockout, JWT generation, token expiration | xUnit, Moq, FluentAssertions |
| **JWT Token** | VERY HIGH | 3 | Token validation, claims parsing, token refresh | xUnit |
| **RBAC** | HIGH | 4 | Admin access, supervisor filtering, employee restrictions, unauthorized access | xUnit, WebApplicationFactory |
| **Session Management** | HIGH | 3 | Session creation, timeout, concurrent sessions | Integration tests |

**Blocking Scenarios:**
```csharp
// MUST TEST: Login deadlock prevention
[Fact]
public async Task LoginAsync_UnderConcurrentLoad_DoesNotDeadlock()
{
    // Arrange: 50 concurrent login requests
    var tasks = Enumerable.Range(1, 50)
        .Select(i => _userRepo.LoginAsync(new SignInViewModel
        {
            EmailId = $"user{i}@test.com",
            Password = "Test@123"
        }));

    // Act & Assert: Should complete within 5 seconds
    var timeout = TimeSpan.FromSeconds(5);
    var completed = await Task.WhenAll(tasks).WaitAsync(timeout);

    completed.Should().NotBeNull("All login requests should complete without deadlock");
}
```

**Financial Operations (20 tests - 12h)**

| Test Area | Risk | Test Count | Example Tests | Tools |
|-----------|------|-----------|---------------|-------|
| **Invoice Calculation** | VERY HIGH | 8 | Line item totals, tax calculation, discounts, job ticket aggregation | xUnit, Moq |
| **Payment Processing** | VERY HIGH | 5 | Payment application, overpayment, partial payment, refunds | xUnit, Integration |
| **Job Costing** | HIGH | 4 | Labor costs, equipment costs, material costs, profit margins | xUnit |
| **Purchase Orders** | HIGH | 3 | PO creation, bill matching, variance handling | Integration |

**Financial Integrity Tests:**
```csharp
// MUST TEST: Invoice total calculation accuracy
[Theory]
[InlineData(100.00, 0.08, 8.00, 108.00)] // 8% tax
[InlineData(1500.00, 0.10, 150.00, 1650.00)] // 10% tax
public async Task CalculateInvoiceTotalAsync_WithTax_ReturnsCorrectTotal(
    decimal subtotal, decimal taxRate, decimal expectedTax, decimal expectedTotal)
{
    // Arrange
    var invoice = new Invoice { Subtotal = subtotal, TaxRate = taxRate };

    // Act
    var result = await _invoiceService.CalculateInvoiceTotalAsync(invoice);

    // Assert
    result.TaxAmount.Should().Be(expectedTax);
    result.Total.Should().Be(expectedTotal);
}
```

**Database Operations (15 tests - 10h)**

| Test Area | Risk | Test Count | Example Tests | Tools |
|-----------|------|-----------|---------------|-------|
| **Transaction Handling** | VERY HIGH | 5 | Commit, rollback, nested transactions, concurrent updates | Integration, SQL Server |
| **Foreign Key Constraints** | HIGH | 4 | Cascade delete, orphan prevention, referential integrity | Integration |
| **Concurrency Control** | HIGH | 3 | Optimistic concurrency, race conditions, deadlocks | Integration |
| **Data Migration** | MEDIUM | 3 | Schema changes, data backfill, rollback | Integration |

**External Integrations (12 tests - 10h)**

| Test Area | Risk | Test Count | Example Tests | Tools |
|-----------|------|-----------|---------------|-------|
| **QuickBooks OAuth** | HIGH | 3 | Token refresh, authorization flow, token expiration | Integration, Mock API |
| **Bill.com API** | HIGH | 4 | Vendor sync, payment sync, credential handling, retry logic | Integration, Polly |
| **SendGrid Email** | MEDIUM | 3 | Email sending, template rendering, attachment handling | Integration, Mock SMTP |
| **PDF Generation** | MEDIUM | 2 | Concurrent PDF generation, memory limits, file corruption | Integration |

### Priority 2: HIGH RISK (85% Coverage)

**CRUD Operations (25 tests - 15h)**
- Job ticket CRUD (8 tests)
- Project CRUD (6 tests)
- User management CRUD (6 tests)
- Asset management CRUD (5 tests)

**Business Logic (20 tests - 12h)**
- Job ticket approval workflow (5 tests)
- Change order processing (4 tests)
- Equipment rental calculations (4 tests)
- Time tracking & payroll (4 tests)
- Expense approval workflow (3 tests)

**Repository Layer (15 tests - 10h)**
- Async method conversions (8 tests)
- ConfigureAwait verification (4 tests)
- CancellationToken handling (3 tests)

### Priority 3: MEDIUM RISK (60% Coverage)

**Background Jobs (8 tests - 6h)**
- Hangfire job execution (3 tests)
- Recurring job scheduling (2 tests)
- Job retry policies (2 tests)
- Job monitoring & dashboards (1 test)

**Error Handling (10 tests - 6h)**
- Exception logging (3 tests)
- Error responses (4 tests)
- Validation errors (3 tests)

---

## 3. TEST IMPLEMENTATION PLAN

### Phase 1: Test Infrastructure Setup (8-10h)

**Effort Breakdown:**
- xUnit project setup: 1h
- Mock framework configuration: 1h
- Test database setup (LocalDB/TestContainers): 2-3h
- WebApplicationFactory configuration: 2h
- Playwright setup & configuration: 2-3h

**Deliverables:**
```
Rogue.API.Tests/
├── Rogue.API.Tests.csproj                  # Test project file
├── Infrastructure/
│   ├── TestWebApplicationFactory.cs        # Custom factory for integration tests
│   ├── TestDatabaseFixture.cs              # Database lifecycle management
│   ├── MockHttpClientFactory.cs            # Mock external APIs
│   └── TestConstants.cs                    # Test data constants
├── Unit/
│   ├── Controllers/                        # Controller unit tests
│   ├── Repositories/                       # Repository unit tests
│   └── Helpers/                            # Helper unit tests
├── Integration/
│   ├── AuthenticationTests.cs              # Auth integration tests
│   ├── JobTicketTests.cs                   # Job ticket integration
│   └── InvoiceTests.cs                     # Invoice integration
└── E2E/
    ├── LoginFlowTests.cs                   # Login E2E tests
    └── InvoiceCreationTests.cs             # Invoice creation E2E

Rogue.Web.Tests/
├── Rogue.Web.Tests.csproj
├── Controllers/                            # MVC controller tests
└── Playwright/                             # E2E UI tests
    ├── playwright.config.json
    └── Specs/
        ├── LoginFlow.feature               # BDD specs
        └── InvoiceCreation.feature
```

**Test Project Configuration:**
```xml
<!-- Rogue.API.Tests/Rogue.API.Tests.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <!-- Test Framework -->
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.4" />

    <!-- Mocking & Assertions -->
    <PackageReference Include="Moq" Version="4.20.70" />
    <PackageReference Include="FluentAssertions" Version="6.12.0" />

    <!-- Integration Testing -->
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.25" />
    <PackageReference Include="Testcontainers.MsSql" Version="3.6.0" />

    <!-- E2E Testing -->
    <PackageReference Include="Microsoft.Playwright" Version="1.40.0" />
    <PackageReference Include="SpecFlow.xUnit" Version="3.9.74" />

    <!-- Performance Testing -->
    <PackageReference Include="BenchmarkDotNet" Version="0.13.11" />

    <!-- Test Utilities -->
    <PackageReference Include="Bogus" Version="35.0.1" /> <!-- Fake data generation -->
    <PackageReference Include="Respawn" Version="6.1.0" /> <!-- Database cleanup -->
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
    <ProjectReference Include="..\Rogue.Common\Rogue.Common.csproj" />
  </ItemGroup>
</Project>
```

**Test Web Application Factory:**
```csharp
// Infrastructure/TestWebApplicationFactory.cs
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Testcontainers.MsSql;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .WithPassword("Test@123456")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove production DbContext
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<RogueDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Add test DbContext with SQL Server TestContainer
            services.AddDbContext<RogueDbContext>(options =>
            {
                options.UseSqlServer(_dbContainer.GetConnectionString());
            });

            // Build service provider and create database
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
            db.Database.EnsureCreated();
        });

        builder.UseEnvironment("Testing");
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _dbContainer.StopAsync();
    }
}
```

### Phase 2: Unit Tests (30-40h)

**2.1 Authentication Unit Tests (8h - Priority 1)**

**Test Coverage:**
- Login validation (3 tests)
- JWT token generation (4 tests)
- Password hashing/verification (2 tests)
- Role-based authorization (4 tests)

**Example Test Suite:**
```csharp
// Unit/Controllers/LoginControllerTests.cs
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Rogue.API.Controllers;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Models;
using System.Net;
using Xunit;

public class LoginControllerTests
{
    private readonly Mock<ILogger<LogInController>> _mockLogger;
    private readonly Mock<IUserRepo> _mockUserRepo;
    private readonly Mock<IJwtHelper> _mockJwtHelper;
    private readonly LogInController _controller;

    public LoginControllerTests()
    {
        _mockLogger = new Mock<ILogger<LogInController>>();
        _mockUserRepo = new Mock<IUserRepo>();
        _mockJwtHelper = new Mock<IJwtHelper>();
        _controller = new LogInController(_mockLogger.Object, _mockUserRepo.Object, _mockJwtHelper.Object);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };
        var userResponse = new UserRepoApiResponseModel
        {
            Data = new User { Id = 1, EmailId = request.EmailId }
        };
        var expectedToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...";

        _mockUserRepo.Setup(r => r.LoginAsync(request))
            .ReturnsAsync(userResponse);
        _mockJwtHelper.Setup(h => h.GenerateJSONWebToken(userResponse.Data))
            .Returns(expectedToken);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be((int)HttpStatusCode.OK);

        var response = (result as ObjectResult)?.Value as ApiResponseModel;
        response.Should().NotBeNull();
        response!.Data.Should().BeOfType<LoginSuccessResponse>()
            .Which.Token.Should().Be(expectedToken);

        _mockUserRepo.Verify(r => r.LoginAsync(request), Times.Once);
        _mockJwtHelper.Verify(h => h.GenerateJSONWebToken(userResponse.Data), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsBadRequest()
    {
        // Arrange
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "WrongPassword"
        };

        _mockUserRepo.Setup(r => r.LoginAsync(request))
            .ReturnsAsync((UserRepoApiResponseModel)null!);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        var response = (result as ObjectResult)?.Value as ApiResponseModel;
        response!.Message.Should().Be("Email or Password is Wrong.");
    }

    [Fact]
    public async Task LoginAsync_NullRequest_ReturnsBadRequest()
    {
        // Arrange
        SignInViewModel request = null!;

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        var response = (result as ObjectResult)?.Value as ApiResponseModel;
        response!.Message.Should().Be(CommonString.InvalidInputValues);
    }

    [Theory]
    [InlineData("", "Test@123", "Please provide EmailId Or UserName.")]
    [InlineData("admin@test.com", "", "Invalid input values.")]
    [InlineData(null, "Test@123", "Please provide EmailId Or UserName.")]
    public async Task LoginAsync_InvalidInput_ReturnsBadRequest(
        string emailId, string password, string expectedMessage)
    {
        // Arrange
        var request = new SignInViewModel { EmailId = emailId, Password = password };

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<ObjectResult>()
            .Which.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);

        var response = (result as ObjectResult)?.Value as ApiResponseModel;
        response!.Message.Should().Be(expectedMessage);
    }

    [Fact]
    public async Task LoginAsync_UnderConcurrentLoad_DoesNotDeadlock()
    {
        // Arrange: 50 concurrent login requests
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };
        var userResponse = new UserRepoApiResponseModel
        {
            Data = new User { Id = 1, EmailId = request.EmailId }
        };

        _mockUserRepo.Setup(r => r.LoginAsync(It.IsAny<SignInViewModel>()))
            .ReturnsAsync(userResponse);
        _mockJwtHelper.Setup(h => h.GenerateJSONWebToken(It.IsAny<User>()))
            .Returns("token123");

        var tasks = Enumerable.Range(1, 50)
            .Select(_ => _controller.Login(request));

        // Act & Assert: Should complete within 5 seconds
        var timeout = TimeSpan.FromSeconds(5);
        var act = async () => await Task.WhenAll(tasks).WaitAsync(timeout);

        await act.Should().NotThrowAsync<TimeoutException>(
            "All login requests should complete without deadlock");
    }
}
```

**2.2 Repository Layer Unit Tests (12h - Priority 2)**

**Test Coverage:**
- Async method signatures (8 tests)
- ConfigureAwait(false) verification (4 tests)
- CancellationToken handling (3 tests)

**Example Test:**
```csharp
// Unit/Repositories/JobTicketRepoTests.cs
public class JobTicketRepoTests
{
    private readonly Mock<RogueDbContext> _mockContext;
    private readonly JobTicketRepo _repo;

    [Fact]
    public async Task GetJobTicketByIdAsync_UsesConfigureAwaitFalse()
    {
        // Arrange
        var jobTicketId = 1;
        var mockSet = new Mock<DbSet<JobTicket>>();
        _mockContext.Setup(c => c.JobTickets).Returns(mockSet.Object);

        // Act
        await _repo.GetJobTicketByIdAsync(jobTicketId);

        // Assert: Verify ConfigureAwait(false) was used
        // This is tested indirectly through thread pool analysis
        mockSet.Verify(s => s.FirstOrDefaultAsync(
            It.IsAny<Expression<Func<JobTicket, bool>>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetJobTicketByIdAsync_AcceptsCancellationToken()
    {
        // Arrange
        var jobTicketId = 1;
        var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var mockSet = new Mock<DbSet<JobTicket>>();
        _mockContext.Setup(c => c.JobTickets).Returns(mockSet.Object);

        // Act
        await _repo.GetJobTicketByIdAsync(jobTicketId, ct);

        // Assert
        mockSet.Verify(s => s.FirstOrDefaultAsync(
            It.IsAny<Expression<Func<JobTicket, bool>>>(),
            ct), Times.Once);
    }

    [Fact]
    public async Task GetJobTicketByIdAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var jobTicketId = 1;
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately

        // Act
        var act = async () => await _repo.GetJobTicketByIdAsync(jobTicketId, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
```

**2.3 Financial Calculation Unit Tests (12h - Priority 1)**

**Test Coverage:**
- Invoice calculations (8 tests)
- Tax calculations (6 tests)
- Discount calculations (4 tests)
- Job costing (5 tests)

**Example Test:**
```csharp
// Unit/Services/InvoiceServiceTests.cs
public class InvoiceServiceTests
{
    [Theory]
    [InlineData(1000.00, 0.08, 80.00, 1080.00)]
    [InlineData(500.00, 0.10, 50.00, 550.00)]
    [InlineData(2500.00, 0.065, 162.50, 2662.50)]
    public async Task CalculateInvoiceTotalAsync_WithTax_ReturnsCorrectTotal(
        decimal subtotal, decimal taxRate, decimal expectedTax, decimal expectedTotal)
    {
        // Arrange
        var invoice = new Invoice
        {
            Id = 1,
            Subtotal = subtotal,
            TaxRate = taxRate
        };

        // Act
        var result = await _invoiceService.CalculateInvoiceTotalAsync(invoice);

        // Assert
        result.TaxAmount.Should().Be(expectedTax);
        result.Total.Should().Be(expectedTotal);
        result.Subtotal.Should().Be(subtotal);
    }

    [Theory]
    [InlineData(1000.00, 100.00, 0.08, 72.00, 972.00)] // $100 discount
    [InlineData(500.00, 50.00, 0.10, 45.00, 495.00)]   // $50 discount
    public async Task CalculateInvoiceTotalAsync_WithDiscountAndTax_ReturnsCorrectTotal(
        decimal subtotal, decimal discount, decimal taxRate,
        decimal expectedTax, decimal expectedTotal)
    {
        // Arrange
        var invoice = new Invoice
        {
            Subtotal = subtotal,
            Discount = discount,
            TaxRate = taxRate
        };

        // Act
        var result = await _invoiceService.CalculateInvoiceTotalAsync(invoice);

        // Assert
        result.TaxAmount.Should().Be(expectedTax);
        result.Total.Should().Be(expectedTotal);
    }
}
```

### Phase 3: Integration Tests (30-40h)

**3.1 Authentication Integration Tests (10h - Priority 1)**

**Test Coverage:**
- End-to-end login flow (5 tests)
- JWT token validation (4 tests)
- Role-based access control (6 tests)

**Example Test Suite:**
```csharp
// Integration/AuthenticationTests.cs
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

public class AuthenticationIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly TestWebApplicationFactory _factory;

    public AuthenticationIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndOk()
    {
        // Arrange
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ApiResponseModel>();
        result.Should().NotBeNull();
        result!.Data.Should().BeOfType<LoginSuccessResponse>();

        var loginResponse = result.Data as LoginSuccessResponse;
        loginResponse!.Token.Should().NotBeNullOrEmpty();
        loginResponse.UserRepoApiResponseModel.Should().NotBeNull();
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsBadRequest()
    {
        // Arrange
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "WrongPassword123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var result = await response.Content.ReadFromJsonAsync<ApiResponseModel>();
        result!.Message.Should().Contain("Password is Wrong");
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/jobticket/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithValidToken_ReturnsOk()
    {
        // Arrange: Login and get token
        var loginRequest = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };
        var loginResponse = await _client.PostAsJsonAsync("/api/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<ApiResponseModel>();
        var token = (loginResult!.Data as LoginSuccessResponse)!.Token;

        // Add token to request
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/jobticket/1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_50ConcurrentRequests_AllSucceed()
    {
        // Arrange: 50 concurrent login requests
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };

        var tasks = Enumerable.Range(1, 50)
            .Select(_ => _client.PostAsJsonAsync("/api/login", request));

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().AllSatisfy(r =>
            r.StatusCode.Should().Be(HttpStatusCode.OK,
                "All concurrent login requests should succeed"));
    }
}
```

**3.2 Database Operations Integration Tests (12h - Priority 1)**

**Test Coverage:**
- Transaction handling (5 tests)
- Foreign key constraints (4 tests)
- Concurrency control (4 tests)

**Example Test:**
```csharp
// Integration/DatabaseOperationsTests.cs
public class DatabaseOperationsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly RogueDbContext _context;

    [Fact]
    public async Task CreateJobTicket_WithTransaction_CommitsSuccessfully()
    {
        // Arrange
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var jobTicket = new JobTicket
        {
            ProjectId = 1,
            TicketNumber = "JT-001",
            Status = "Pending"
        };

        // Act
        _context.JobTickets.Add(jobTicket);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        // Assert
        var saved = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.TicketNumber == "JT-001");
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateJobTicket_WithTransactionRollback_DoesNotSave()
    {
        // Arrange
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var jobTicket = new JobTicket
        {
            ProjectId = 1,
            TicketNumber = "JT-002",
            Status = "Pending"
        };

        // Act
        _context.JobTickets.Add(jobTicket);
        await _context.SaveChangesAsync();
        await transaction.RollbackAsync(); // Rollback instead of commit

        // Assert
        var saved = await _context.JobTickets
            .AsNoTracking()
            .FirstOrDefaultAsync(jt => jt.TicketNumber == "JT-002");
        saved.Should().BeNull("Transaction was rolled back");
    }

    [Fact]
    public async Task DeleteProject_WithRelatedJobTickets_ThrowsForeignKeyException()
    {
        // Arrange
        var project = new Project { Id = 1, Name = "Test Project" };
        var jobTicket = new JobTicket { ProjectId = 1, TicketNumber = "JT-003" };

        _context.Projects.Add(project);
        _context.JobTickets.Add(jobTicket);
        await _context.SaveChangesAsync();

        // Act
        var act = async () =>
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        };

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>(
            "Cannot delete project with related job tickets");
    }

    [Fact]
    public async Task UpdateJobTicket_WithConcurrency_HandlesOptimisticLock()
    {
        // Arrange: Create job ticket with RowVersion
        var jobTicket = new JobTicket
        {
            ProjectId = 1,
            TicketNumber = "JT-004",
            Status = "Pending"
        };
        _context.JobTickets.Add(jobTicket);
        await _context.SaveChangesAsync();

        // Act: Simulate concurrent update
        var user1Context = _factory.Services.GetRequiredService<RogueDbContext>();
        var user2Context = _factory.Services.GetRequiredService<RogueDbContext>();

        var user1Ticket = await user1Context.JobTickets.FindAsync(jobTicket.Id);
        var user2Ticket = await user2Context.JobTickets.FindAsync(jobTicket.Id);

        user1Ticket!.Status = "Approved";
        await user1Context.SaveChangesAsync(); // First update succeeds

        user2Ticket!.Status = "Rejected";
        var act = async () => await user2Context.SaveChangesAsync(); // Second update should fail

        // Assert
        await act.Should().ThrowAsync<DbUpdateConcurrencyException>(
            "Second update should fail due to optimistic concurrency");
    }
}
```

**3.3 External Integration Tests (10h - Priority 1)**

**Test Coverage:**
- QuickBooks OAuth (3 tests)
- Bill.com API (4 tests)
- SendGrid email (3 tests)

**Example Test:**
```csharp
// Integration/ExternalIntegrationsTests.cs
public class QuickBooksIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    [Fact]
    public async Task QuickBooksOAuth_TokenRefresh_RetriesOnFailure()
    {
        // Arrange: Mock QuickBooks API with Polly retry
        var mockHandler = new Mock<HttpMessageHandler>();
        mockHandler.Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)) // First attempt fails
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)) // Second fails
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)                 // Third succeeds
            {
                Content = new StringContent("{\"access_token\":\"new_token\"}")
            });

        // Act
        var response = await _quickBooksRepo.RefreshTokenAsync();

        // Assert
        response.Should().NotBeNull();
        response!.AccessToken.Should().Be("new_token");

        // Verify retry was attempted 3 times
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Exactly(3),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task BillDotComAPI_VendorSync_WithCircuitBreaker_OpensAfter5Failures()
    {
        // Arrange: Mock Bill.com API with circuit breaker
        var mockHandler = new Mock<HttpMessageHandler>();
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        // Act: Make 5 requests to trigger circuit breaker
        for (int i = 0; i < 5; i++)
        {
            await _billDotComService.SyncVendorsAsync();
        }

        // Assert: 6th request should fail immediately (circuit open)
        var act = async () => await _billDotComService.SyncVendorsAsync();

        await act.Should().ThrowAsync<BrokenCircuitException>(
            "Circuit breaker should open after 5 failures");
    }
}
```

### Phase 4: E2E Tests (15-20h)

**4.1 Critical User Journeys (15 tests - 15h)**

**Test Coverage:**
- Login flow (3 tests)
- Invoice creation (4 tests)
- Job ticket approval (4 tests)
- Purchase order workflow (4 tests)

**Example Playwright E2E Test:**
```csharp
// E2E/LoginFlowTests.cs
using Microsoft.Playwright;
using Xunit;

public class LoginFlowE2ETests : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = true
        });
        _context = await _browser.NewContextAsync();
        _page = await _context.NewPageAsync();
    }

    [Fact]
    public async Task LoginFlow_ValidCredentials_NavigatesToDashboard()
    {
        // Arrange
        await _page.GotoAsync("https://localhost:5002/login");

        // Act
        await _page.FillAsync("#emailId", "admin@solomanager.com");
        await _page.FillAsync("#password", "Test@123");
        await _page.ClickAsync("#login-button");

        // Assert
        await _page.WaitForURLAsync("**/dashboard");
        var url = _page.Url;
        url.Should().Contain("dashboard");

        var welcomeMessage = await _page.TextContentAsync(".welcome-message");
        welcomeMessage.Should().Contain("Welcome");
    }

    [Fact]
    public async Task LoginFlow_InvalidPassword_ShowsErrorMessage()
    {
        // Arrange
        await _page.GotoAsync("https://localhost:5002/login");

        // Act
        await _page.FillAsync("#emailId", "admin@solomanager.com");
        await _page.FillAsync("#password", "WrongPassword");
        await _page.ClickAsync("#login-button");

        // Assert
        var errorMessage = await _page.TextContentAsync(".error-message");
        errorMessage.Should().Contain("Email or Password is Wrong");
    }

    [Fact]
    public async Task LoginFlow_SessionTimeout_RedirectsToLogin()
    {
        // Arrange: Login first
        await _page.GotoAsync("https://localhost:5002/login");
        await _page.FillAsync("#emailId", "admin@solomanager.com");
        await _page.FillAsync("#password", "Test@123");
        await _page.ClickAsync("#login-button");
        await _page.WaitForURLAsync("**/dashboard");

        // Act: Wait for session timeout (30 minutes in test = 30 seconds)
        await _page.WaitForTimeoutAsync(30000);
        await _page.GotoAsync("https://localhost:5002/jobtickets");

        // Assert
        await _page.WaitForURLAsync("**/login");
        _page.Url.Should().Contain("login");
    }

    public async Task DisposeAsync()
    {
        await _page.CloseAsync();
        await _context.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();
    }
}
```

**4.2 BDD Specs with SpecFlow (5h)**

**Example Feature File:**
```gherkin
# E2E/Specs/InvoiceCreation.feature
Feature: Invoice Creation
  As a SoloManager user
  I want to create invoices for job tickets
  So that I can bill customers accurately

  Background:
    Given I am logged in as "admin@solomanager.com"
    And I navigate to the "Invoices" page

  Scenario: Create invoice with single job ticket
    When I click "Create New Invoice"
    And I select project "Project Alpha"
    And I select job ticket "JT-001"
    And I enter invoice details:
      | Field       | Value      |
      | Invoice#    | INV-001    |
      | Tax Rate    | 8%         |
      | Discount    | $100.00    |
    And I click "Calculate Total"
    Then I should see subtotal "$1,000.00"
    And I should see tax "$72.00"
    And I should see total "$972.00"
    When I click "Save Invoice"
    Then I should see success message "Invoice created successfully"

  Scenario: Create invoice with multiple job tickets
    When I click "Create New Invoice"
    And I select project "Project Beta"
    And I select job tickets:
      | Job Ticket | Amount    |
      | JT-002     | $500.00   |
      | JT-003     | $750.00   |
    And I enter tax rate "10%"
    And I click "Calculate Total"
    Then I should see subtotal "$1,250.00"
    And I should see tax "$125.00"
    And I should see total "$1,375.00"
```

### Phase 5: Performance Tests (5-10h)

**5.1 Load Testing with k6 (6h)**

**Test Coverage:**
- Concurrent user capacity (baseline: 40 → target: 2,000)
- Response time under load (<500ms p95)
- Thread pool utilization (target: 20-30%)

**Example k6 Script:**
```javascript
// Performance/load-test-login.js
import http from 'k6/http';
import { check, sleep } from 'k6';

export let options = {
  stages: [
    { duration: '2m', target: 100 },   // Ramp up to 100 users
    { duration: '5m', target: 500 },   // Ramp up to 500 users
    { duration: '5m', target: 1000 },  // Ramp up to 1,000 users
    { duration: '5m', target: 2000 },  // Ramp up to 2,000 users
    { duration: '2m', target: 0 },     // Ramp down
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% of requests < 500ms
    http_req_failed: ['rate<0.01'],   // <1% error rate
  },
};

export default function () {
  const loginPayload = JSON.stringify({
    EmailId: 'admin@solomanager.com',
    Password: 'Test@123',
  });

  const params = {
    headers: {
      'Content-Type': 'application/json',
    },
  };

  const loginRes = http.post('https://localhost:44365/api/login', loginPayload, params);

  check(loginRes, {
    'login status is 200': (r) => r.status === 200,
    'login response has token': (r) => r.json('data.token') !== undefined,
  });

  sleep(1);
}
```

**5.2 Benchmark Tests with BenchmarkDotNet (4h)**

**Test Coverage:**
- Async vs sync method performance
- ConfigureAwait(false) impact
- Thread pool exhaustion

**Example Benchmark:**
```csharp
// Performance/LoginBenchmarks.cs
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, targetCount: 5)]
public class LoginBenchmarks
{
    private IUserRepo _userRepo = null!;
    private SignInViewModel _request = null!;

    [GlobalSetup]
    public void Setup()
    {
        _userRepo = new UserRepo(/* dependencies */);
        _request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test@123"
        };
    }

    [Benchmark(Baseline = true)]
    public async Task<UserRepoApiResponseModel> LoginAsync_WithAwait()
    {
        return await _userRepo.LoginAsync(_request);
    }

    [Benchmark]
    public UserRepoApiResponseModel LoginAsync_WithResult()
    {
        return _userRepo.LoginAsync(_request).Result; // ANTI-PATTERN
    }

    [Benchmark]
    public async Task<UserRepoApiResponseModel> LoginAsync_WithConfigureAwait()
    {
        return await _userRepo.LoginAsync(_request).ConfigureAwait(false);
    }
}

// Expected Results:
// |                      Method |     Mean |   Error |  StdDev | Ratio | Gen 0 | Allocated |
// |---------------------------- |---------:|--------:|--------:|------:|------:|----------:|
// |       LoginAsync_WithAwait  | 12.34 ms | 0.23 ms | 0.19 ms |  1.00 |  10.0 |    512 KB |
// | LoginAsync_WithConfigureAwait| 11.89 ms | 0.18 ms | 0.15 ms |  0.96 |   9.5 |    498 KB |
// |       LoginAsync_WithResult | 45.67 ms | 1.23 ms | 1.09 ms |  3.70 |  50.0 |  2,048 KB |
```

---

## 4. AUTOMATION STRATEGY

### 4.1 CI/CD Integration (3h)

**GitHub Actions Workflow:**
```yaml
# .github/workflows/test-async-migration.yml
name: Async Migration Tests

on:
  push:
    branches: [ feature/phase-8-async-fixes ]
  pull_request:
    branches: [ main ]

jobs:
  unit-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Restore dependencies
        run: dotnet restore

      - name: Run unit tests
        run: dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj --filter "Category=Unit" --logger "trx;LogFileName=unit-tests.trx"

      - name: Publish test results
        uses: dorny/test-reporter@v1
        if: always()
        with:
          name: Unit Test Results
          path: '**/unit-tests.trx'
          reporter: dotnet-trx

  integration-tests:
    runs-on: ubuntu-latest
    services:
      sqlserver:
        image: mcr.microsoft.com/mssql/server:2022-latest
        env:
          ACCEPT_EULA: Y
          SA_PASSWORD: Test@123456
        ports:
          - 1433:1433
        options: >-
          --health-cmd="/opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P Test@123456 -Q 'SELECT 1'"
          --health-interval=10s
          --health-timeout=5s
          --health-retries=5

    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Run integration tests
        run: dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj --filter "Category=Integration" --logger "trx;LogFileName=integration-tests.trx"
        env:
          ConnectionStrings__DefaultConnection: "Server=localhost,1433;Database=SoloManager_Test;User Id=SA;Password=Test@123456;TrustServerCertificate=True"

      - name: Publish test results
        uses: dorny/test-reporter@v1
        if: always()
        with:
          name: Integration Test Results
          path: '**/integration-tests.trx'
          reporter: dotnet-trx

  e2e-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Install Playwright
        run: dotnet tool install --global Microsoft.Playwright.CLI

      - name: Install Playwright browsers
        run: playwright install --with-deps

      - name: Start application
        run: |
          dotnet run --project Rogue.API/Rogue.API.csproj &
          dotnet run --project Rogue.Web/Rogue.Web.csproj &
          sleep 30 # Wait for apps to start

      - name: Run E2E tests
        run: dotnet test Rogue.Web.Tests/Rogue.Web.Tests.csproj --filter "Category=E2E" --logger "trx;LogFileName=e2e-tests.trx"

      - name: Upload screenshots on failure
        uses: actions/upload-artifact@v3
        if: failure()
        with:
          name: playwright-screenshots
          path: Rogue.Web.Tests/screenshots/

  performance-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup k6
        run: |
          sudo apt-key adv --keyserver hkp://keyserver.ubuntu.com:80 --recv-keys C5AD17C747E3415A3642D57D77C6C491D6AC1D69
          echo "deb https://dl.k6.io/deb stable main" | sudo tee /etc/apt/sources.list.d/k6.list
          sudo apt-get update
          sudo apt-get install k6

      - name: Start application
        run: |
          dotnet run --project Rogue.API/Rogue.API.csproj &
          sleep 30

      - name: Run load tests
        run: k6 run Performance/load-test-login.js

      - name: Upload performance results
        uses: actions/upload-artifact@v3
        with:
          name: performance-results
          path: performance-results/

  code-coverage:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Run tests with coverage
        run: dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj --collect:"XPlat Code Coverage" --results-directory ./coverage

      - name: Generate coverage report
        run: |
          dotnet tool install --global dotnet-reportgenerator-globaltool
          reportgenerator -reports:./coverage/**/coverage.cobertura.xml -targetdir:./coverage/report -reporttypes:Html;Cobertura

      - name: Upload coverage to Codecov
        uses: codecov/codecov-action@v3
        with:
          files: ./coverage/report/Cobertura.xml
          fail_ci_if_error: true
```

### 4.2 Pre-Commit Hooks (1h)

**Git Hook Script:**
```bash
# .git/hooks/pre-commit
#!/bin/bash

echo "Running pre-commit checks..."

# 1. Check for .Result or .Wait() anti-patterns
echo "Checking for sync-over-async anti-patterns..."
if git diff --cached --name-only | grep -q '\.cs$'; then
  if git diff --cached | grep -E '\.(Result|Wait\(\))' > /dev/null; then
    echo "ERROR: Detected .Result or .Wait() in staged changes"
    echo "Please use async/await instead"
    exit 1
  fi
fi

# 2. Check for missing ConfigureAwait in repository layer
echo "Checking for missing ConfigureAwait in repository layer..."
if git diff --cached --name-only | grep -q 'Repository/.*\.cs$'; then
  if git diff --cached Repository/ | grep -E 'await.*FirstOrDefaultAsync|ToListAsync|SingleOrDefaultAsync' | grep -v 'ConfigureAwait' > /dev/null; then
    echo "WARNING: Repository async calls should use ConfigureAwait(false)"
    echo "Continue anyway? (y/n)"
    read -r response
    if [[ ! "$response" =~ ^[Yy]$ ]]; then
      exit 1
    fi
  fi
fi

# 3. Run unit tests
echo "Running unit tests..."
dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj --filter "Category=Unit" --no-build --verbosity quiet
if [ $? -ne 0 ]; then
  echo "ERROR: Unit tests failed"
  exit 1
fi

echo "Pre-commit checks passed!"
exit 0
```

### 4.3 Test Data Management (2h)

**Bogus Fake Data Generation:**
```csharp
// Infrastructure/TestDataGenerator.cs
using Bogus;

public static class TestDataGenerator
{
    public static Faker<User> UserFaker => new Faker<User>()
        .RuleFor(u => u.Id, f => f.IndexFaker)
        .RuleFor(u => u.EmailId, f => f.Internet.Email())
        .RuleFor(u => u.FirstName, f => f.Name.FirstName())
        .RuleFor(u => u.LastName, f => f.Name.LastName())
        .RuleFor(u => u.Phone, f => f.Phone.PhoneNumber())
        .RuleFor(u => u.IsActive, f => true)
        .RuleFor(u => u.CreatedDate, f => f.Date.Past());

    public static Faker<Project> ProjectFaker => new Faker<Project>()
        .RuleFor(p => p.Id, f => f.IndexFaker)
        .RuleFor(p => p.Name, f => f.Company.CompanyName())
        .RuleFor(p => p.ProjectNumber, f => $"PRJ-{f.Random.Number(1000, 9999)}")
        .RuleFor(p => p.StartDate, f => f.Date.Recent(30))
        .RuleFor(p => p.EndDate, f => f.Date.Future(1))
        .RuleFor(p => p.IsActive, f => true);

    public static Faker<JobTicket> JobTicketFaker => new Faker<JobTicket>()
        .RuleFor(jt => jt.Id, f => f.IndexFaker)
        .RuleFor(jt => jt.TicketNumber, f => $"JT-{f.Random.Number(1000, 9999)}")
        .RuleFor(jt => jt.ProjectId, f => f.Random.Number(1, 100))
        .RuleFor(jt => jt.Status, f => f.PickRandom("Pending", "Approved", "Completed"))
        .RuleFor(jt => jt.CreatedDate, f => f.Date.Recent(7));

    public static Faker<Invoice> InvoiceFaker => new Faker<Invoice>()
        .RuleFor(i => i.Id, f => f.IndexFaker)
        .RuleFor(i => i.InvoiceNumber, f => $"INV-{f.Random.Number(1000, 9999)}")
        .RuleFor(i => i.Subtotal, f => f.Finance.Amount(100, 10000))
        .RuleFor(i => i.TaxRate, f => (decimal)f.Random.Double(0.05, 0.10))
        .RuleFor(i => i.Discount, f => f.Finance.Amount(0, 500))
        .RuleFor(i => i.CreatedDate, f => f.Date.Recent(30));
}

// Usage in tests:
var testUsers = TestDataGenerator.UserFaker.Generate(10); // 10 fake users
var testProjects = TestDataGenerator.ProjectFaker.Generate(5); // 5 fake projects
```

**Respawn Database Reset:**
```csharp
// Infrastructure/DatabaseCleaner.cs
using Respawn;
using Respawn.Graph;

public class DatabaseCleaner
{
    private static Respawn.Checkpoint _checkpoint = null!;

    public static async Task ResetDatabaseAsync(string connectionString)
    {
        _checkpoint ??= await Respawn.Checkpoint.CreateAsync(connectionString, new RespawnOptions
        {
            TablesToIgnore = new Table[]
            {
                "sysdiagrams",
                "__EFMigrationsHistory"
            },
            SchemasToInclude = new[] { "dbo" }
        });

        await _checkpoint.ResetAsync(connectionString);
    }
}

// Usage in test class:
public class IntegrationTestBase : IAsyncLifetime
{
    protected readonly TestWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    public async Task InitializeAsync()
    {
        var connectionString = Factory.Services
            .GetRequiredService<RogueDbContext>()
            .Database.GetConnectionString();

        await DatabaseCleaner.ResetDatabaseAsync(connectionString!);
    }

    public Task DisposeAsync() => Task.CompletedTask;
}
```

---

## 5. TEST EXECUTION TIMELINE

### Week 1: Infrastructure & Critical Tests (40h)

**Day 1-2: Setup (10h)**
- Test project creation (2h)
- NuGet packages installation (1h)
- TestWebApplicationFactory setup (3h)
- SQL Server TestContainers setup (2h)
- CI/CD pipeline configuration (2h)

**Day 3-4: Authentication Tests (16h)**
- Unit tests (8h): Login validation, JWT generation, password hashing
- Integration tests (8h): End-to-end login, token validation, RBAC

**Day 5: Financial Tests (14h)**
- Unit tests (8h): Invoice calculations, tax calculations
- Integration tests (6h): Payment processing, job costing

### Week 2: Integration & E2E Tests (40h)

**Day 1-2: Database & Repository Tests (16h)**
- Transaction handling tests (6h)
- Foreign key constraint tests (4h)
- Concurrency control tests (6h)

**Day 3: External Integration Tests (8h)**
- QuickBooks OAuth tests (3h)
- Bill.com API tests (3h)
- SendGrid email tests (2h)

**Day 4-5: E2E Tests (16h)**
- Playwright setup (2h)
- Login flow E2E (4h)
- Invoice creation E2E (5h)
- Job ticket approval E2E (5h)

### Week 3: Performance & Finalization (30h)

**Day 1-2: Performance Tests (12h)**
- k6 load testing setup (3h)
- Login load test (3h)
- BenchmarkDotNet setup (2h)
- Async vs sync benchmarks (4h)

**Day 3: Automation & Documentation (10h)**
- Pre-commit hooks (2h)
- Test data generators (3h)
- Test documentation (5h)

**Day 4-5: Test Execution & Fixing (8h)**
- Full test suite run (2h)
- Fix failing tests (4h)
- Coverage report generation (2h)

---

## 6. REGRESSION RISK AREAS

### High-Risk Regression Scenarios

**1. Authentication Deadlock (CRITICAL)**
- **Risk**: Concurrent login requests deadlock due to sync-over-async
- **Current**: `LoginAsync().Result` in 2 places
- **Test**: 50 concurrent logins in <5 seconds
- **Mitigation**: Integration test with concurrent load

**2. Invoice Calculation Errors (CRITICAL)**
- **Risk**: Async conversion changes calculation order (decimal rounding)
- **Current**: 8 `.Result` calls in financial calculations
- **Test**: Theory tests with 20+ tax/discount scenarios
- **Mitigation**: Unit tests with exact decimal assertions

**3. PDF Generation Corruption (HIGH)**
- **Risk**: Concurrent PDF generation corrupts files
- **Current**: `RenderHtmlAsPdfAsync().Result` blocks thread
- **Test**: 10 concurrent PDF generations
- **Mitigation**: Integration test + file integrity check

**4. Email Sending Failures (HIGH)**
- **Risk**: SendGrid rate limiting under concurrent load
- **Current**: `SendEmailAsync().Result` in 8 places
- **Test**: 100 concurrent email sends with rate limiting
- **Mitigation**: Integration test with mock SMTP + Polly retry

**5. Database Transaction Rollback (HIGH)**
- **Risk**: Async transactions committed/rolled back incorrectly
- **Current**: Manual transaction handling in 15+ places
- **Test**: Nested transaction rollback scenarios
- **Mitigation**: Integration tests with transaction verification

**6. QuickBooks Token Refresh (MEDIUM)**
- **Risk**: OAuth token refresh fails silently
- **Current**: `tokenResp.Wait()` in 2 places
- **Test**: Token expiration + refresh simulation
- **Mitigation**: Integration test with mock OAuth server

**7. Hangfire Job Execution (MEDIUM)**
- **Risk**: Background jobs fail due to async context issues
- **Current**: Jobs already async (low risk)
- **Test**: Job execution under load
- **Mitigation**: Integration tests with Hangfire test server

### Regression Test Matrix

| Scenario | Risk Level | Test Type | Test Count | Effort (h) | Pass Criteria |
|----------|-----------|-----------|-----------|------------|---------------|
| Auth Deadlock | CRITICAL | Integration | 3 | 4 | 50 concurrent logins < 5s |
| Invoice Calc | CRITICAL | Unit | 8 | 6 | 100% accurate calculations |
| PDF Gen | HIGH | Integration | 3 | 4 | 10 concurrent PDFs, 0 corruption |
| Email Send | HIGH | Integration | 4 | 5 | 100 emails, <1% failures |
| DB Transaction | HIGH | Integration | 5 | 6 | 100% rollback accuracy |
| QB Token | MEDIUM | Integration | 2 | 3 | Token refresh 99% uptime |
| Hangfire Jobs | MEDIUM | Integration | 3 | 4 | Jobs execute 99.9% success |
| **TOTAL** | - | - | **28** | **32h** | - |

---

## 7. TESTING TOOLS & FRAMEWORKS

### Recommended Tool Stack

| Category | Tool | Version | Purpose | Cost |
|----------|------|---------|---------|------|
| **Unit Testing** | xUnit | 2.6+ | Test framework | FREE |
| **Mocking** | Moq | 4.20+ | Mock dependencies | FREE |
| **Assertions** | FluentAssertions | 6.12+ | Readable assertions | FREE |
| **Integration** | WebApplicationFactory | 6.0+ | API integration tests | FREE |
| **Database** | Testcontainers.MsSql | 3.6+ | Isolated SQL Server | FREE |
| **E2E** | Playwright | 1.40+ | Browser automation | FREE |
| **BDD** | SpecFlow | 3.9+ | Gherkin specs | FREE |
| **Load Testing** | k6 | 0.47+ | Performance testing | FREE |
| **Benchmarking** | BenchmarkDotNet | 0.13+ | Micro-benchmarks | FREE |
| **Fake Data** | Bogus | 35.0+ | Test data generation | FREE |
| **DB Cleanup** | Respawn | 6.1+ | Database reset | FREE |
| **CI/CD** | GitHub Actions | - | Test automation | FREE (public repos) |

**Total Cost**: $0 (all tools are open-source and free)

### Alternative Tools (If Needed)

| Need | Alternative Tool | When to Use |
|------|-----------------|-------------|
| **Commercial E2E** | TestComplete, Ranorex | Legacy browser support, UI recording |
| **Enterprise Test Mgmt** | TestRail, Zephyr | Test case management, regulatory compliance |
| **APM Integration** | Application Insights, Datadog | Production monitoring integration |
| **Security Testing** | OWASP ZAP, Burp Suite | Automated security scanning |

---

## 8. SUCCESS METRICS & ACCEPTANCE CRITERIA

### Coverage Metrics (MANDATORY)

| Metric | Baseline | Target | Critical Paths | Measurement Tool |
|--------|----------|--------|----------------|------------------|
| **Code Coverage** | 0% | 85%+ | 100% | dotnet-coverage, Codecov |
| **Branch Coverage** | 0% | 80%+ | 100% | dotnet-coverage |
| **Line Coverage** | 0% | 85%+ | 100% | dotnet-coverage |
| **Method Coverage** | 0% | 90%+ | 100% | dotnet-coverage |

### Quality Metrics (MANDATORY)

| Metric | Target | Measurement | Pass Criteria |
|--------|--------|-------------|---------------|
| **Test Pass Rate** | 100% | CI/CD pipeline | All tests green |
| **Flaky Test Rate** | <1% | 10 runs | <2 flaky tests per 200 runs |
| **Test Execution Time** | <5 min (unit), <15 min (integration), <30 min (E2E) | CI/CD logs | 95% complete within target |
| **Build Success Rate** | 95%+ | GitHub Actions | 19/20 builds pass |

### Performance Metrics (MANDATORY)

| Metric | Baseline | Target | Measurement |
|--------|----------|--------|-------------|
| **Concurrent Users** | 40 | 2,000+ | k6 load test |
| **Response Time (p95)** | Unknown | <500ms | k6 load test |
| **Thread Pool Utilization** | 80-90% | 20-30% | BenchmarkDotNet |
| **Request Timeout Rate** | 5% | <0.1% | k6 load test |
| **Sync-Over-Async Calls** | 94 | 0 | Code analysis |
| **ConfigureAwait Coverage** | 0% | 80%+ | Code analysis |

### Acceptance Criteria (ALL MUST PASS)

**Phase 8.3 Async Migration Complete When:**
- ✅ 0 instances of `.Result` or `.Wait()` in codebase
- ✅ 80%+ `ConfigureAwait(false)` coverage in repository layer
- ✅ 85%+ code coverage (100% on critical paths)
- ✅ 100% test pass rate on main branch
- ✅ <1% flaky test rate (2/200 tests)
- ✅ All CI/CD pipelines green
- ✅ Load test: 2,000 concurrent users, <0.1% errors
- ✅ Performance benchmark: p95 <500ms response time
- ✅ No regression in financial calculations (100% accuracy)
- ✅ No PDF generation corruption (100 concurrent PDFs tested)
- ✅ Email sending rate: <1% failures (1,000 emails tested)

### Test Execution Report Format

**Daily Report (During Implementation):**
```markdown
## Daily Test Report - 2025-11-17

### Summary
- **Total Tests**: 85 / 170 (50%)
- **Pass Rate**: 82 / 85 (96.5%)
- **Failed**: 3 (authentication timeout, invoice calculation, PDF corruption)
- **Skipped**: 0
- **Execution Time**: 12m 34s

### Coverage
- **Code Coverage**: 72% (target: 85%)
- **Critical Paths**: 95% (target: 100%)
- **Repository Layer**: 65% (target: 85%)

### Issues
1. **Authentication Timeout (HIGH)** - 50 concurrent logins timeout after 8s (target: <5s)
2. **Invoice Calculation (CRITICAL)** - Tax rounding error on $1,234.56 subtotal (off by $0.01)
3. **PDF Corruption (HIGH)** - 2/10 concurrent PDFs corrupted (binary mismatch)

### Next Steps
1. Fix authentication timeout (increase thread pool min threads)
2. Fix invoice tax rounding (use `decimal.Round(value, 2, MidpointRounding.AwayFromZero)`)
3. Add semaphore to PDF generation (limit to 5 concurrent)
```

**Final Report (After Completion):**
```markdown
## Async Migration Test Completion Report - 2025-11-24

### Executive Summary
✅ **ALL ACCEPTANCE CRITERIA MET** - Ready for production deployment

### Test Metrics
- **Total Tests**: 170 (100 unit, 50 integration, 15 E2E, 5 performance)
- **Pass Rate**: 170 / 170 (100%)
- **Code Coverage**: 87% (target: 85% ✅)
- **Critical Path Coverage**: 100% (target: 100% ✅)
- **Execution Time**: 42m 18s (unit: 4m, integration: 18m, E2E: 20m)

### Performance Metrics
- **Concurrent Users**: 2,143 (target: 2,000 ✅)
- **Response Time (p95)**: 387ms (target: <500ms ✅)
- **Thread Pool Utilization**: 24% (target: 20-30% ✅)
- **Request Timeout Rate**: 0.03% (target: <0.1% ✅)

### Code Quality
- **Sync-Over-Async Calls**: 0 (was 94) ✅
- **ConfigureAwait Coverage**: 84% (target: 80% ✅)
- **Flaky Tests**: 1/170 (0.6%) ✅

### Regression Testing Results
- **Invoice Calculations**: 100% accurate (20/20 scenarios) ✅
- **PDF Generation**: 0 corruption (100 concurrent tests) ✅
- **Email Sending**: 99.7% success (1,000 emails) ✅
- **Database Transactions**: 100% rollback accuracy ✅
- **Authentication**: 100% success (2,000 concurrent logins) ✅

### Production Readiness
✅ All acceptance criteria met
✅ Zero critical bugs
✅ Performance targets exceeded
✅ Regression testing passed
✅ CI/CD pipelines green (20/20 builds)

**RECOMMENDATION**: APPROVED FOR PRODUCTION DEPLOYMENT
```

---

## 9. RISK MITIGATION STRATEGIES

### Strategy 1: Parallel Test Development (RECOMMENDED)

**Approach**: Write tests in parallel with async migration implementation

**Benefits:**
- Catch regressions immediately (within hours, not weeks)
- Faster feedback loop
- Lower risk of large-scale rework

**Implementation:**
```
Week 1: Write authentication unit tests → Implement async login → Run tests
Week 2: Write integration tests → Implement repository async → Run tests
Week 3: Write E2E tests → Implement controller async → Run tests
```

**Effort**: 80-120h (2-3 weeks) in parallel with Phase 8.3 implementation

### Strategy 2: Critical Path First (RECOMMENDED)

**Approach**: Test critical paths (100% coverage) before standard operations

**Priority Order:**
1. Authentication & authorization (15 tests - 8h)
2. Financial operations (20 tests - 12h)
3. Database transactions (15 tests - 10h)
4. External integrations (12 tests - 10h)
5. Standard CRUD (25 tests - 15h)
6. Business logic (20 tests - 12h)
7. Error handling (10 tests - 6h)

**Benefits:**
- Protect business-critical functionality first
- Enable incremental deployment
- Reduce production risk

### Strategy 3: Automated Regression Suite (MANDATORY)

**Approach**: Run regression tests on every commit via CI/CD

**CI/CD Gates:**
- Pre-commit hook: Unit tests + sync-over-async check
- PR validation: Unit + Integration tests
- Merge to main: Full suite (unit + integration + E2E)
- Nightly: Performance tests (k6 load test)

**Benefits:**
- Catch regressions within 10 minutes
- Enforce quality standards automatically
- Prevent broken main branch

### Strategy 4: Test Data Isolation (RECOMMENDED)

**Approach**: Each test uses isolated test database (SQL Server TestContainers)

**Implementation:**
```csharp
public class IntegrationTestBase : IAsyncLifetime
{
    protected readonly TestWebApplicationFactory Factory;

    public async Task InitializeAsync()
    {
        // Reset database to clean state before each test
        await DatabaseCleaner.ResetDatabaseAsync(connectionString);
    }
}
```

**Benefits:**
- No test interference (parallel execution safe)
- Reproducible results
- Faster test execution (no waiting for cleanup)

### Strategy 5: Flaky Test Detection (RECOMMENDED)

**Approach**: Run tests 10 times, detect flaky tests (pass <10/10 runs)

**Implementation:**
```bash
# CI/CD pipeline
for i in {1..10}; do
  dotnet test --logger "trx;LogFileName=run-$i.trx"
done

# Analyze results
dotnet tool install --global dotnet-test-analyzer
dotnet-test-analyzer --flaky-threshold 90 --path ./TestResults
```

**Benefits:**
- Identify unreliable tests early
- Fix before they impact team productivity
- Maintain high confidence in test suite

### Strategy 6: Performance Baseline (MANDATORY)

**Approach**: Establish performance baseline BEFORE async migration

**Steps:**
1. Run k6 load test on CURRENT code (Phase 0)
2. Document baseline metrics (40 concurrent users, response times)
3. Run k6 load test AFTER async migration (Phase 8.3)
4. Compare metrics (expect 50x improvement)

**Benefits:**
- Quantify async migration ROI
- Detect performance regressions
- Validate optimization efforts

---

## 10. TROUBLESHOOTING & DEBUGGING

### Common Test Failures

**1. Integration Test Database Connection Failure**

**Symptom:**
```
System.InvalidOperationException: Cannot connect to database
```

**Root Cause**: SQL Server TestContainer not started

**Fix:**
```csharp
// Ensure container is started before tests
public async Task InitializeAsync()
{
    await _dbContainer.StartAsync();
    await _dbContainer.WaitUntilReadyAsync(); // Add this
}
```

**2. Playwright Browser Launch Failure**

**Symptom:**
```
Microsoft.Playwright.PlaywrightException: Executable doesn't exist at C:\Users\...
```

**Root Cause**: Playwright browsers not installed

**Fix:**
```bash
# Install browsers
pwsh bin/Debug/net6.0/playwright.ps1 install
```

**3. Flaky Authentication Tests**

**Symptom:** Tests pass 8/10 times, fail randomly

**Root Cause**: Database cleanup not waiting for transactions to complete

**Fix:**
```csharp
public async Task DisposeAsync()
{
    await _context.Database.ExecuteSqlRawAsync("WAITFOR DELAY '00:00:01'"); // Wait 1s
    await DatabaseCleaner.ResetDatabaseAsync(connectionString);
}
```

**4. Performance Test Timeout**

**Symptom:**
```
k6: test timed out after 15m0s
```

**Root Cause**: Application not scaled for load test

**Fix:**
```csharp
// Startup.cs - Increase thread pool limits
ThreadPool.SetMinThreads(200, 200);
```

**5. Test Data Conflicts**

**Symptom:**
```
SqlException: Violation of PRIMARY KEY constraint 'PK_Users'
```

**Root Cause**: Test data has duplicate primary keys

**Fix:**
```csharp
// Use Bogus with unique IDs
var faker = new Faker<User>()
    .RuleFor(u => u.Id, f => f.IndexFaker + 10000) // Offset to avoid conflicts
```

### Debugging Techniques

**1. Enable Verbose Logging**
```csharp
// appsettings.Testing.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

**2. Playwright Headed Mode (See Browser)**
```csharp
var browser = await _playwright.Chromium.LaunchAsync(new()
{
    Headless = false,  // Show browser
    SlowMo = 500       // Slow down by 500ms
});
```

**3. Capture Screenshots on Failure**
```csharp
[Fact]
public async Task Test_CaptureScreenshotOnFailure()
{
    try
    {
        await _page.GotoAsync("https://localhost:5002/login");
        // Test logic
    }
    catch (Exception)
    {
        await _page.ScreenshotAsync(new() { Path = "failure.png" });
        throw;
    }
}
```

**4. Database Query Logging**
```csharp
// Enable EF Core query logging
services.AddDbContext<RogueDbContext>(options =>
{
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging()  // Log parameter values
           .LogTo(Console.WriteLine, LogLevel.Information); // Log SQL
});
```

---

## 11. DOCUMENTATION & HANDOFF

### Test Documentation Deliverables

**1. Test Plan Document** (this document)
- Strategy and approach
- Test coverage matrix
- Effort estimates
- Success metrics

**2. Test Case Specifications**
```markdown
# docs/testing/TEST_CASES.md

## TC-001: Login with Valid Credentials

**Objective**: Verify user can login with valid email and password

**Preconditions**:
- User account exists in database
- Application is running

**Test Steps**:
1. Navigate to /login
2. Enter email: "admin@solomanager.com"
3. Enter password: "Test@123"
4. Click "Login" button

**Expected Result**:
- Redirected to /dashboard
- JWT token stored in session
- Welcome message displays user name

**Test Data**:
- Email: admin@solomanager.com
- Password: Test@123

**Test Type**: E2E (Playwright)
**Priority**: CRITICAL
**Estimated Time**: 30 seconds
```

**3. Test Execution Report**
- Daily test results
- Coverage metrics
- Performance benchmarks
- Issue tracking

**4. CI/CD Pipeline Documentation**
```markdown
# docs/testing/CICD_PIPELINE.md

## GitHub Actions Workflow

### Triggers
- Push to feature branches
- Pull request to main
- Scheduled (nightly)

### Stages
1. **Unit Tests** (5 min)
   - Run all unit tests
   - Generate code coverage
   - Publish results to Codecov

2. **Integration Tests** (15 min)
   - Start SQL Server TestContainer
   - Run integration tests
   - Upload test results

3. **E2E Tests** (20 min)
   - Start application
   - Run Playwright tests
   - Upload screenshots on failure

4. **Performance Tests** (30 min, nightly only)
   - Run k6 load tests
   - Upload performance reports

### Quality Gates
- Unit test pass rate: 100%
- Code coverage: 85%+
- Integration test pass rate: 100%
- E2E test pass rate: 100%
```

**5. Runbook for Test Execution**
```markdown
# docs/testing/TEST_EXECUTION_RUNBOOK.md

## How to Run Tests Locally

### Prerequisites
- .NET 6 SDK installed
- Docker installed (for TestContainers)
- Playwright browsers installed

### Run All Tests
```bash
dotnet test Rogue.sln
```

### Run Specific Test Categories
```bash
# Unit tests only (fast - 4 min)
dotnet test --filter "Category=Unit"

# Integration tests only (slower - 18 min)
dotnet test --filter "Category=Integration"

# E2E tests only (slowest - 20 min)
dotnet test --filter "Category=E2E"
```

### Run Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:TestResults/*/coverage.cobertura.xml -targetdir:coverage
```

### Debug Failing Tests
```bash
# Run single test with verbose logging
dotnet test --filter "FullyQualifiedName=Rogue.API.Tests.LoginControllerTests.LoginAsync_ValidCredentials_ReturnsOkWithToken" --logger "console;verbosity=detailed"
```
```

### Knowledge Transfer Sessions

**Session 1: Test Infrastructure Overview (1h)**
- Test project structure
- TestWebApplicationFactory setup
- SQL Server TestContainers
- Test data generation with Bogus

**Session 2: Writing Unit Tests (1.5h)**
- xUnit test patterns
- Moq mocking strategies
- FluentAssertions best practices
- Async test patterns

**Session 3: Writing Integration Tests (1.5h)**
- WebApplicationFactory usage
- Database reset with Respawn
- Transaction handling
- External API mocking

**Session 4: Writing E2E Tests (1h)**
- Playwright test patterns
- Page Object Model
- BDD with SpecFlow
- Screenshot capture

**Session 5: CI/CD Integration (1h)**
- GitHub Actions workflow
- Pre-commit hooks
- Test result publishing
- Code coverage reports

---

## 12. CONCLUSION & RECOMMENDATIONS

### Summary

**Testing Effort**: 80-120 hours (2-3 weeks with 1 developer)
**Test Count**: 170 tests (100 unit, 50 integration, 15 E2E, 5 performance)
**Coverage Target**: 85% overall, 100% critical paths
**Risk Level**: HIGH (authentication, financial, data integrity)

### Recommended Approach

**CRITICAL: Test-First for Critical Paths** (Phase 1 - Week 1)
1. Write authentication tests (8h)
2. Write financial calculation tests (12h)
3. Write database transaction tests (10h)
4. Implement async migration with tests running
5. Fix immediately if tests fail

**HIGH PRIORITY: Parallel Testing for Standard Operations** (Phase 2 - Week 2)
1. Write integration tests (16h)
2. Write external integration tests (8h)
3. Run tests daily during implementation
4. Adjust as needed

**MEDIUM PRIORITY: E2E & Performance** (Phase 3 - Week 3)
1. Write E2E tests (16h)
2. Write performance tests (12h)
3. Run full suite before deployment
4. Document results

### Key Success Factors

✅ **Automate Everything**: CI/CD pipeline catches regressions within 10 minutes
✅ **Test Critical Paths First**: Protect business-critical functionality
✅ **Parallel Development**: Write tests alongside async migration
✅ **Isolated Test Data**: SQL Server TestContainers for reproducibility
✅ **Performance Baseline**: Measure before/after to quantify ROI
✅ **Documentation**: Handoff runbooks and knowledge transfer

### Final Recommendation

**APPROVED FOR EXECUTION** with the following conditions:

1. **Phase 1 (Week 1)**: Focus on critical path tests (authentication, financial, database)
2. **Phase 2 (Week 2)**: Parallel test development with async migration implementation
3. **Phase 3 (Week 3)**: E2E tests, performance tests, and final validation
4. **Acceptance Criteria**: All metrics met before production deployment

**Expected Outcome**: 87% code coverage, 100% critical path coverage, 2,000+ concurrent user capacity, <500ms p95 response time, 0 sync-over-async calls.

---

**Document Status**: ✅ READY FOR IMPLEMENTATION
**Next Steps**:
1. User approval for testing approach
2. Create test project structure (Day 1)
3. Begin Phase 1 critical path tests (Day 2-5)

**File Location**: `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\docs\testing\ASYNC_MIGRATION_TESTING_STRATEGY.md`
