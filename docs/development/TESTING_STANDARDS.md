# Testing Standards - Solo Manager

**Project:** Solo Manager (Rogue API & Rogue Web)
**Framework:** xUnit.net 2.9.2
**Target:** .NET 6.0
**Last Updated:** 2025-11-19

---

## Table of Contents

1. [Overview](#overview)
2. [Test Infrastructure](#test-infrastructure)
3. [Naming Conventions](#naming-conventions)
4. [Test Organization](#test-organization)
5. [Coverage Requirements](#coverage-requirements)
6. [Best Practices](#best-practices)
7. [Testing Patterns](#testing-patterns)
8. [CI/CD Integration](#cicd-integration)
9. [Examples](#examples)

---

## Overview

This document defines the testing standards and conventions for the Solo Manager project as part of the .NET 6 migration (Phase 1.5). All developers must follow these standards when writing unit tests, integration tests, and smoke tests.

### Testing Framework Stack

- **Test Framework:** xUnit.net 2.9.2
- **Assertion Library:** FluentAssertions 6.12.2
- **Mocking Framework:** Moq 4.20.72
- **Code Coverage:** Coverlet.Collector 6.0.2
- **Database Testing:** EF Core InMemory Provider 6.0.36

---

## Test Infrastructure

### Test Project Structure

```
Rogue.Tests/
├── Infrastructure/
│   └── RepositoryTestBase.cs       # Base class for repository tests
├── Repositories/
│   ├── DbContextTests.cs           # Infrastructure smoke tests
│   └── [EntityName]RepositoryTests.cs
├── Controllers/
│   └── [ControllerName]ControllerTests.cs
├── Services/
│   └── [ServiceName]ServiceTests.cs
└── Rogue.Tests.csproj
```

### RepositoryTestBase

All repository tests should inherit from `RepositoryTestBase` which provides:

- **In-memory database** - Isolated instance per test using `Guid.NewGuid()`
- **DbContext access** - Protected `Context` property
- **Helper methods:**
  - `AddEntity<T>(T entity)` - Add and save single entity
  - `AddEntities<T>(params T[] entities)` - Add and save multiple entities
  - `ClearEntities<T>()` - Remove all entities of type
  - `SeedTestData()` - Override to seed test-specific data

**Example:**

```csharp
public class CustomerRepositoryTests : RepositoryTestBase
{
    private readonly CustomerRepository _repository;

    public CustomerRepositoryTests()
    {
        _repository = new CustomerRepository(Context);
    }

    protected override void SeedTestData()
    {
        // Add test data that all tests in this class need
        AddEntity(new Customer { Name = "Test Customer" });
    }

    [Fact]
    public void GetById_ExistingCustomer_ReturnsCustomer()
    {
        // Arrange
        var customer = AddEntity(new Customer { Name = "John Doe" });

        // Act
        var result = _repository.GetById(customer.Id);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("John Doe");
    }
}
```

---

## Naming Conventions

### Test Method Naming

**Pattern:** `MethodName_StateUnderTest_ExpectedBehavior`

**Rules:**
1. Start with the method/feature being tested
2. Describe the scenario/state being tested
3. State the expected outcome
4. Use PascalCase with underscores as separators
5. Be descriptive and specific

**Examples:**

```csharp
// GOOD ✅
GetById_ExistingCustomer_ReturnsCustomer()
GetById_NonExistentCustomer_ReturnsNull()
CreateCustomer_ValidData_SavesToDatabase()
CreateCustomer_DuplicateName_ThrowsException()
UpdateCustomer_ChangedEmail_UpdatesEmailInDatabase()
DeleteCustomer_HasActiveOrders_ThrowsValidationException()

// BAD ❌
Test1()                           // Not descriptive
GetByIdTest()                     // Missing scenario and expectation
TestGetByIdMethod()               // Poor naming
GetById_Test()                    // Missing scenario and expectation
CustomerTest()                    // Too vague
```

### Test Class Naming

**Pattern:** `[ClassName]Tests`

```csharp
// GOOD ✅
CustomerRepositoryTests
JobTicketControllerTests
EmailServiceTests
DbContextTests

// BAD ❌
TestCustomerRepository
CustomerTest
Tests
```

### Test Category Naming

Use `[Trait("Category", "...")]` to categorize tests:

- **Unit** - Isolated unit tests (default, no trait needed)
- **Integration** - Tests requiring external resources (database, API, files)
- **Smoke** - Basic health check tests
- **Slow** - Tests that take >1 second

```csharp
[Fact]
[Trait("Category", "Integration")]
public void SendEmail_RealSmtpServer_SendsSuccessfully()
{
    // Integration test code
}
```

---

## Test Organization

### Arrange-Act-Assert (AAA) Pattern

All tests must follow the AAA pattern with clear separation:

```csharp
[Fact]
public void MethodName_Scenario_ExpectedBehavior()
{
    // Arrange - Set up test data and dependencies
    var customer = new Customer { Name = "John Doe" };
    var repository = new CustomerRepository(Context);

    // Act - Execute the method under test
    var result = repository.Create(customer);

    // Assert - Verify the outcome
    result.Should().NotBeNull();
    result.Id.Should().BeGreaterThan(0);
}
```

### Test File Organization

1. **Usings** - Organized at top of file
2. **Namespace** - Matches folder structure
3. **Test class** - One per file
4. **Constructor** - Setup shared across tests
5. **Test methods** - Grouped by feature/method being tested
6. **Helper methods** - Private methods at bottom

```csharp
using FluentAssertions;
using Rogue.API.Repository;
using Rogue.Tests.Infrastructure;
using Xunit;

namespace Rogue.Tests.Repositories;

public class CustomerRepositoryTests : RepositoryTestBase
{
    private readonly CustomerRepository _repository;

    public CustomerRepositoryTests()
    {
        _repository = new CustomerRepository(Context);
    }

    // Tests for GetById
    [Fact]
    public void GetById_ExistingCustomer_ReturnsCustomer() { }

    [Fact]
    public void GetById_NonExistentCustomer_ReturnsNull() { }

    // Tests for Create
    [Fact]
    public void Create_ValidCustomer_SavesSuccessfully() { }

    // Helper methods
    private Customer CreateTestCustomer() => new() { Name = "Test" };
}
```

---

## Coverage Requirements

### Phase-Based Coverage Goals

| Phase | Minimum Coverage | Target Coverage | Notes |
|-------|-----------------|-----------------|-------|
| **Phase 1** (Current) | 60% | 70% | Initial test infrastructure |
| **Phase 2-7** | 70% | 80% | Incremental improvement |
| **Phase 8** | 80% | 90% | Production-ready |

### Coverage Enforcement

Coverage is enforced in CI/CD pipeline (`.github/workflows/test.yml`):

```yaml
env:
  COVERAGE_THRESHOLD: 95  # Target for future phases
```

**Current enforcement (Phase 1):**
- Coverage tracking enabled
- Coverage threshold: 60% (informational warnings, not blocking)
- Codecov integration for PR comments

**Future enforcement (Phase 8):**
- Coverage threshold: 80% (blocking)
- Branch coverage tracking
- Mutation testing

### What to Test

**High Priority (Required):**
- Public methods in repositories
- Controller actions
- Business logic in services
- Critical validation logic
- Error handling paths
- Security-sensitive code (authentication, authorization)

**Medium Priority (Recommended):**
- Edge cases and boundary conditions
- Exception scenarios
- Complex LINQ queries
- Data transformation logic

**Low Priority (Optional):**
- Simple getters/setters
- Auto-properties
- DTOs without logic
- Framework code (ASP.NET Core middleware)

---

## Best Practices

### 1. Test Isolation

Each test must be independent and not rely on execution order:

```csharp
// GOOD ✅
[Fact]
public void Test1()
{
    var customer = AddEntity(new Customer { Name = "Test" });
    // Test uses its own data
}

[Fact]
public void Test2()
{
    var customer = AddEntity(new Customer { Name = "Test" });
    // Test uses its own data, doesn't depend on Test1
}

// BAD ❌
private static Customer _sharedCustomer;

[Fact]
public void Test1()
{
    _sharedCustomer = AddEntity(new Customer { Name = "Test" });
}

[Fact]
public void Test2()
{
    // Depends on Test1 running first!
    var result = _repository.GetById(_sharedCustomer.Id);
}
```

### 2. Use FluentAssertions

FluentAssertions provides more readable and detailed error messages:

```csharp
// GOOD ✅
result.Should().NotBeNull();
result.Name.Should().Be("John Doe");
result.Email.Should().Contain("@");
result.Orders.Should().HaveCount(3);
result.CreatedDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));

// ACCEPTABLE (but less readable)
Assert.NotNull(result);
Assert.Equal("John Doe", result.Name);
Assert.Contains("@", result.Email);
Assert.Equal(3, result.Orders.Count);
```

### 3. Mock External Dependencies

Use Moq to mock dependencies that are not part of the unit under test:

```csharp
[Fact]
public void SendInvoice_ValidInvoice_SendsEmail()
{
    // Arrange
    var mockEmailService = new Mock<IEmailService>();
    var invoiceService = new InvoiceService(mockEmailService.Object);

    // Act
    invoiceService.SendInvoice(new Invoice());

    // Assert
    mockEmailService.Verify(
        x => x.SendEmail(It.IsAny<string>(), It.IsAny<string>()),
        Times.Once
    );
}
```

### 4. Test Data Builders

Use builder pattern or factory methods for complex test data:

```csharp
// Helper method in test class
private Customer CreateTestCustomer(
    string name = "Test Customer",
    string email = "test@example.com",
    bool isActive = true)
{
    return new Customer
    {
        Name = name,
        Email = email,
        IsActive = isActive,
        CreatedDate = DateTime.Now
    };
}

// Usage in tests
[Fact]
public void Test1()
{
    var customer = CreateTestCustomer(name: "John Doe");
    // ...
}
```

### 5. Test One Thing Per Test

Each test should verify a single behavior:

```csharp
// GOOD ✅
[Fact]
public void CreateCustomer_ValidData_SavesCustomer()
{
    var customer = CreateTestCustomer();
    var result = _repository.Create(customer);
    result.Should().NotBeNull();
}

[Fact]
public void CreateCustomer_ValidData_ReturnsCustomerWithId()
{
    var customer = CreateTestCustomer();
    var result = _repository.Create(customer);
    result.Id.Should().BeGreaterThan(0);
}

// BAD ❌ (tests multiple things)
[Fact]
public void CreateCustomer_ValidData_SavesAndReturnsCustomerWithIdAndSetsCreatedDate()
{
    var customer = CreateTestCustomer();
    var result = _repository.Create(customer);
    result.Should().NotBeNull();
    result.Id.Should().BeGreaterThan(0);
    result.CreatedDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
    // Too many assertions - split into separate tests
}
```

### 6. Avoid Test Fragility

Don't test implementation details, test behavior:

```csharp
// GOOD ✅ - Tests behavior
[Fact]
public void GetActiveCustomers_ReturnsOnlyActiveCustomers()
{
    AddEntities(
        new Customer { Name = "Active1", IsActive = true },
        new Customer { Name = "Active2", IsActive = true },
        new Customer { Name = "Inactive", IsActive = false }
    );

    var result = _repository.GetActiveCustomers();

    result.Should().HaveCount(2);
    result.Should().OnlyContain(c => c.IsActive);
}

// BAD ❌ - Tests implementation details
[Fact]
public void GetActiveCustomers_UsesWhereClause()
{
    // Don't test LINQ implementation, test the outcome
}
```

---

## Testing Patterns

### Testing Exceptions

```csharp
[Fact]
public void CreateCustomer_NullCustomer_ThrowsArgumentNullException()
{
    // Act & Assert
    Action act = () => _repository.Create(null);

    act.Should().Throw<ArgumentNullException>()
        .WithMessage("*customer*");
}

[Fact]
public void CreateCustomer_DuplicateEmail_ThrowsValidationException()
{
    // Arrange
    var existing = AddEntity(new Customer { Email = "test@example.com" });

    // Act
    Action act = () => _repository.Create(
        new Customer { Email = "test@example.com" }
    );

    // Assert
    act.Should().Throw<ValidationException>()
        .WithMessage("*email*already exists*");
}
```

### Testing Async Methods

```csharp
[Fact]
public async Task GetByIdAsync_ExistingCustomer_ReturnsCustomer()
{
    // Arrange
    var customer = AddEntity(new Customer { Name = "John Doe" });

    // Act
    var result = await _repository.GetByIdAsync(customer.Id);

    // Assert
    result.Should().NotBeNull();
    result.Name.Should().Be("John Doe");
}
```

### Testing Collections

```csharp
[Fact]
public void GetAll_MultipleCustomers_ReturnsAllCustomers()
{
    // Arrange
    var customers = new[]
    {
        new Customer { Name = "Customer 1" },
        new Customer { Name = "Customer 2" },
        new Customer { Name = "Customer 3" }
    };
    AddEntities(customers);

    // Act
    var result = _repository.GetAll();

    // Assert
    result.Should().HaveCount(3);
    result.Should().Contain(c => c.Name == "Customer 1");
    result.Should().Contain(c => c.Name == "Customer 2");
    result.Should().Contain(c => c.Name == "Customer 3");
}
```

### Testing with Theory (Data-Driven Tests)

```csharp
[Theory]
[InlineData("", false)]              // Empty string
[InlineData("invalid", false)]       // No @ symbol
[InlineData("test@", false)]         // Missing domain
[InlineData("@example.com", false)]  // Missing local part
[InlineData("test@example.com", true)] // Valid email
public void ValidateEmail_VariousInputs_ReturnsExpectedResult(
    string email,
    bool expectedResult)
{
    // Act
    var result = EmailValidator.IsValid(email);

    // Assert
    result.Should().Be(expectedResult);
}
```

---

## CI/CD Integration

### GitHub Actions Workflow

Tests are automatically executed on:
- **Push** to `main`, `master`, `develop`, `feature/**` branches
- **Pull requests** to `main`, `master`, `develop` branches

### Test Execution Stages

1. **Build & Code Quality** - Compile solution, check warnings
2. **Unit Tests** - Run tests with `Category!=Integration`
3. **Integration Tests** - Run tests with `Category=Integration`
4. **Security Scan** - Audit NuGet packages for vulnerabilities
5. **Smoke Tests** - Health check endpoints
6. **Test Summary** - Overall status and coverage report

### Running Tests Locally

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific category
dotnet test --filter "Category!=Integration"

# Run specific test
dotnet test --filter "FullyQualifiedName~CustomerRepositoryTests.GetById"

# Run with detailed output
dotnet test --verbosity detailed
```

### Coverage Reports

Coverage reports are generated using Coverlet and uploaded to Codecov:

```bash
# Generate coverage report
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults

# View coverage report (requires ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./CoverageReport"
```

---

## Examples

### Complete Repository Test Example

```csharp
using FluentAssertions;
using Rogue.API.DBModel;
using Rogue.API.Repository;
using Rogue.Tests.Infrastructure;
using Xunit;

namespace Rogue.Tests.Repositories;

/// <summary>
/// Tests for CustomerRepository to verify CRUD operations and business logic.
/// </summary>
public class CustomerRepositoryTests : RepositoryTestBase
{
    private readonly CustomerRepository _repository;

    public CustomerRepositoryTests()
    {
        _repository = new CustomerRepository(Context);
    }

    protected override void SeedTestData()
    {
        // Seed data needed by multiple tests
        AddEntity(new Customer
        {
            Name = "Default Customer",
            Email = "default@example.com",
            IsActive = true
        });
    }

    #region GetById Tests

    [Fact]
    public void GetById_ExistingCustomer_ReturnsCustomer()
    {
        // Arrange
        var customer = AddEntity(new Customer
        {
            Name = "John Doe",
            Email = "john@example.com"
        });

        // Act
        var result = _repository.GetById(customer.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(customer.Id);
        result.Name.Should().Be("John Doe");
        result.Email.Should().Be("john@example.com");
    }

    [Fact]
    public void GetById_NonExistentCustomer_ReturnsNull()
    {
        // Arrange
        var nonExistentId = 99999;

        // Act
        var result = _repository.GetById(nonExistentId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region Create Tests

    [Fact]
    public void Create_ValidCustomer_SavesSuccessfully()
    {
        // Arrange
        var customer = new Customer
        {
            Name = "Jane Smith",
            Email = "jane@example.com",
            IsActive = true
        };

        // Act
        var result = _repository.Create(customer);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);

        // Verify it was saved to database
        var saved = Context.Customers.Find(result.Id);
        saved.Should().NotBeNull();
        saved.Name.Should().Be("Jane Smith");
    }

    [Fact]
    public void Create_NullCustomer_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _repository.Create(null);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("customer");
    }

    #endregion

    #region Helper Methods

    private Customer CreateTestCustomer(
        string name = "Test Customer",
        string email = "test@example.com",
        bool isActive = true)
    {
        return new Customer
        {
            Name = name,
            Email = email,
            IsActive = isActive,
            CreatedDate = DateTime.Now
        };
    }

    #endregion
}
```

---

## References

- **xUnit Documentation:** https://xunit.net/
- **FluentAssertions Documentation:** https://fluentassertions.com/
- **Moq Documentation:** https://github.com/moq/moq4
- **EF Core Testing:** https://learn.microsoft.com/en-us/ef/core/testing/
- **Test-Driven Development:** https://martinfowler.com/bliki/TestDrivenDevelopment.html

---

## Document History

| Date | Version | Author | Changes |
|------|---------|--------|---------|
| 2025-11-19 | 1.0 | Claude | Initial version for Phase 1.5.5 |

---

**Questions or improvements?** Submit a PR or contact the development team.
