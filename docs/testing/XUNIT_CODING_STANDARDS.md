# xUnit Coding Standards for SoloManager

**Last Updated:** 2025-11-18

A comprehensive guide to writing consistent, maintainable, and effective xUnit tests for the SoloManager .NET 6 codebase.

---

## Table of Contents

1. [Overview](#overview)
2. [Package Requirements](#package-requirements)
3. [Test Naming Conventions](#test-naming-conventions)
4. [Test Organization (Arrange-Act-Assert)](#test-organization-arrange-act-assert)
5. [Test Class Structure](#test-class-structure)
6. [Fact vs Theory Usage](#fact-vs-theory-usage)
7. [Async Test Patterns](#async-test-patterns)
8. [Test Examples](#test-examples)
9. [Best Practices](#best-practices)
10. [Integration Testing](#integration-testing)
11. [Mocking Patterns](#mocking-patterns)
12. [Code Examples Repository](#code-examples-repository)

---

## Overview

xUnit is SoloManager's test framework, chosen for its:
- Clean, attribute-based syntax
- Strong async/await support (critical for .NET 6 applications)
- Built-in fixtures for dependency injection and lifecycle management
- Excellent integration with Visual Studio Test Explorer
- First-class support for parameterized tests (Theory)
- No static methods (cleaner test isolation)

**Target Framework:** .NET 6.0
**Test Project Location:** `/Rogue.API.Tests/`

---

## Package Requirements

### Minimum Required Packages

```xml
<ItemGroup>
  <!-- Core xUnit Framework -->
  <PackageReference Include="xunit" Version="2.4.2" />

  <!-- Visual Studio Test Explorer Integration -->
  <PackageReference Include="xunit.runner.visualstudio" Version="2.5.0">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>

  <!-- .NET Test SDK (required for dotnet test) -->
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.0" />

  <!-- Code Coverage -->
  <PackageReference Include="coverlet.collector" Version="6.0.0">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
</ItemGroup>
```

### Recommended Additional Packages

```xml
<ItemGroup>
  <!-- Mocking Library (for unit tests) -->
  <PackageReference Include="Moq" Version="4.20.0" />

  <!-- ASP.NET Core Integration Testing -->
  <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.20" />

  <!-- Entity Framework Core Testing -->
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.0.20" />

  <!-- Assertions Library (optional but recommended) -->
  <PackageReference Include="FluentAssertions" Version="6.12.0" />
</ItemGroup>
```

### Updated Rogue.API.Tests.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <LangVersion>10.0</LangVersion>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <!-- xUnit Framework -->
    <PackageReference Include="xunit" Version="2.4.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>

    <!-- Test Infrastructure -->
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.0" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.20" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.0.20" />

    <!-- Mocking -->
    <PackageReference Include="Moq" Version="4.20.0" />

    <!-- Fluent Assertions (Optional but recommended) -->
    <PackageReference Include="FluentAssertions" Version="6.12.0" />

    <!-- Code Coverage -->
    <PackageReference Include="coverlet.collector" Version="6.0.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
    <ProjectReference Include="..\Rogue.Common\Rogue.Common.csproj" />
  </ItemGroup>

</Project>
```

---

## Test Naming Conventions

### Method Naming Pattern

**Standard Pattern:** `MethodName_Scenario_ExpectedBehavior`

**Format:**
```
[MethodUnderTest]_[Scenario/Context]_[ExpectedResult]
```

### Examples

**❌ POOR:**
```csharp
[Fact]
public void Test() { }

[Fact]
public void LoginTest() { }

[Fact]
public async Task TestSaveUser() { }
```

**✅ GOOD:**
```csharp
[Fact]
public void UserRepo_GetUserById_ReturnsUserWhenFound() { }

[Fact]
public async Task LoginService_LoginAsync_ReturnsTokenForValidCredentials() { }

[Fact]
public async Task JobTicketRepo_SaveJobTicketAsync_ThrowsArgumentNullException_WhenJobTicketIsNull() { }
```

### Naming Guidelines

| Element | Convention | Example |
|---------|-----------|---------|
| **Method Name** | What is being tested | `GetUserById`, `SaveJobTicket`, `ValidateJobNumber` |
| **Scenario** | Input conditions or context | `WhenUserNotFound`, `WithNullJobTicket`, `ForInvalidDate` |
| **Expected Behavior** | Result or exception | `ReturnsNull`, `ThrowsArgumentException`, `UpdatesDatabase` |
| **Async Tests** | Append `Async` suffix to method | `GetUserByIdAsync`, `SaveJobTicketAsync` |

### Special Cases

**Testing Exceptions:**
```csharp
// Good pattern for exception testing
[Fact]
public void UserValidator_ValidateEmail_ThrowsFormatException_WhenEmailInvalid() { }

[Fact]
public void JobTicketRepo_GetJobTicketAsync_ThrowsArgumentNullException_WhenJobTicketIdIsNull() { }
```

**Testing Multiple Scenarios (Use DisplayName):**
```csharp
[Fact(DisplayName = "Should trim whitespace from email before lookup")]
public async Task LoginService_LoginAsync_TrimsWhitespace() { }

[Fact(DisplayName = "Database connection should be verified before operations")]
public async Task RogueDbContext_CanConnectAsync_ReturnsTrue() { }
```

---

## Test Organization (Arrange-Act-Assert)

All tests must follow the **Arrange-Act-Assert (AAA)** pattern with clear section comments.

### Structure

```csharp
[Fact(DisplayName = "Description of what is being tested")]
public async Task TestMethodName()
{
    // Arrange - Setup test data and mocks
    var userId = Guid.NewGuid();
    var expectedUser = new User { Id = userId, EmailId = "test@example.com" };

    // Act - Execute the method being tested
    var result = await _userRepository.GetUserByIdAsync(userId);

    // Assert - Verify the results
    Assert.NotNull(result);
    Assert.Equal(expectedUser.Id, result.Id);
    Assert.Equal(expectedUser.EmailId, result.EmailId);
}
```

### Guidelines

1. **One Assertion Focus**: Each test should focus on ONE behavior
2. **Clear Setup**: Arrange section clearly shows what is being tested
3. **No Logic in Assertions**: Assertions should be simple comparisons, not calculations
4. **Meaningful Variable Names**: Use descriptive names that explain the test's purpose
5. **Comment Major Sections**: Use `// Arrange`, `// Act`, `// Assert` comments

### Anti-Patterns

```csharp
// ❌ WRONG - No clear sections
[Fact]
public async Task GetUser()
{
    var id = new Guid();
    var repo = new UserRepo();
    var result = await repo.GetUserByIdAsync(id);
    if (result != null) {
        Console.WriteLine("Result: " + result);
    }
}

// ❌ WRONG - Multiple assertions on unrelated behaviors
[Fact]
public async Task GetUser()
{
    // Arrange
    var userId = Guid.NewGuid();

    // Act
    var result = await _userRepository.GetUserByIdAsync(userId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("test@example.com", result.EmailId);
    Assert.True(result.IsActive);
    Assert.Equal(5, result.Projects.Count);
    Assert.NotEmpty(result.Roles);
    // Too many unrelated assertions!
}

// ✅ CORRECT - Split into focused tests
[Fact]
public async Task GetUserByIdAsync_ReturnsUserWhenFound()
{
    // Arrange
    var userId = Guid.NewGuid();
    var expectedUser = new User { Id = userId, EmailId = "test@example.com" };
    _mockRepository.Setup(r => r.GetUserByIdAsync(userId))
        .ReturnsAsync(expectedUser);

    // Act
    var result = await _userRepository.GetUserByIdAsync(userId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(userId, result.Id);
}

[Fact]
public async Task GetUserByIdAsync_ReturnsNullWhenNotFound()
{
    // Arrange
    var userId = Guid.NewGuid();
    _mockRepository.Setup(r => r.GetUserByIdAsync(userId))
        .ReturnsAsync((User)null!);

    // Act
    var result = await _userRepository.GetUserByIdAsync(userId);

    // Assert
    Assert.Null(result);
}
```

---

## Test Class Structure

### Anatomy of a Test Class

```csharp
using System;
using System.Threading.Tasks;
using Moq;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Unit tests for UserRepository
    /// Tests repository methods in isolation with mocked DbContext
    /// </summary>
    [Trait("Category", "Unit")]
    public class UserRepositoryTests
    {
        // Fields for dependencies
        private readonly Mock<RogueDbContext> _mockDbContext;
        private readonly UserRepository _userRepository;

        // Constructor for setup - runs once per test
        public UserRepositoryTests()
        {
            _mockDbContext = new Mock<RogueDbContext>();
            _userRepository = new UserRepository(_mockDbContext.Object);
        }

        // Test methods follow...
    }
}
```

### Fixture Pattern for Shared Setup

Use `IClassFixture<T>` for shared setup across multiple tests:

```csharp
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>
{
    private readonly WebApplicationFactory<Startup> _factory;
    private readonly HttpClient _client;

    // Fixture injected via constructor
    public LoginIntegrationTests(WebApplicationFactory<Startup> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        // Use _factory and _client here
    }
}
```

### Cleanup Pattern (IDisposable)

When resources need cleanup:

```csharp
public class DatabaseTestFixture : IDisposable
{
    private readonly RogueDbContext _dbContext;

    public DatabaseTestFixture()
    {
        // Setup
        _dbContext = new RogueDbContext();
        _dbContext.Database.EnsureCreated();
    }

    public void Dispose()
    {
        // Cleanup
        _dbContext.Database.EnsureDeleted();
        _dbContext?.Dispose();
    }
}

[Trait("Category", "Integration")]
public class JobTicketRepositoryIntegrationTests : IDisposable
{
    private readonly RogueDbContext _dbContext;
    private readonly JobTicketRepository _jobTicketRepository;

    public JobTicketRepositoryIntegrationTests()
    {
        _dbContext = new RogueDbContext();
        _jobTicketRepository = new JobTicketRepository(_dbContext);
    }

    public void Dispose()
    {
        _dbContext?.Dispose();
    }

    [Fact]
    public async Task SaveJobTicketAsync_InsertsNewJobTicket()
    {
        // Test implementation
    }
}
```

### Best Practices for Test Classes

1. **One Test Class Per Production Class**: `UserRepository.cs` → `UserRepositoryTests.cs`
2. **Trait for Categorization**: Use `[Trait("Category", "Unit|Integration|E2E")]`
3. **Namespace Follows Source**: `Rogue.API.Repository` → `Rogue.API.Tests.Unit`
4. **Descriptive Class Names**: `UserRepositoryTests`, `LoginControllerTests`, `JobTicketServiceTests`
5. **Constructor for Setup**: Initialize mocks and dependencies in constructor
6. **One Assertion Focus**: Each test verifies ONE behavior or result

---

## Fact vs Theory Usage

### [Fact] - Single Scenario Tests

Use `[Fact]` for tests with **one specific input and expected output**.

**When to use:**
- Testing a specific scenario with known values
- Testing exception cases
- Testing boundary conditions with specific values

**Example:**
```csharp
[Fact]
public async Task UserValidator_ValidateEmail_ReturnsTrueForValidEmail()
{
    // Arrange
    var email = "user@example.com";

    // Act
    var result = _validator.ValidateEmail(email);

    // Assert
    Assert.True(result);
}

[Fact]
public void UserValidator_ValidateEmail_ThrowsFormatException_WhenEmailIsNull()
{
    // Arrange
    string? email = null;

    // Act & Assert
    Assert.Throws<ArgumentNullException>(() => _validator.ValidateEmail(email!));
}
```

### [Theory] - Multiple Scenario Tests

Use `[Theory]` with `[InlineData]` for testing the same logic with **multiple inputs**.

**When to use:**
- Testing with multiple similar inputs
- Boundary value testing (min, max, zero, null)
- Parametric testing with different data
- Testing valid and invalid inputs

**Example:**
```csharp
[Theory]
[InlineData("user@example.com", true)]
[InlineData("invalid.email", false)]
[InlineData("", false)]
[InlineData(null, false)]
public void UserValidator_ValidateEmail_TestsMultipleEmails(string email, bool expectedResult)
{
    // Arrange
    var input = email;

    // Act
    var result = _validator.ValidateEmail(input);

    // Assert
    Assert.Equal(expectedResult, result);
}

[Theory]
[InlineData("ABC")]
[InlineData("123")]
[InlineData("XYZ")]
public void JobNumberValidator_ValidateJobNumber_AcceptsValidFormats(string jobNumber)
{
    // Arrange
    var input = jobNumber;

    // Act
    var result = _validator.IsValidJobNumber(input);

    // Assert
    Assert.True(result);
}
```

### MemberData for Complex Scenarios

For complex data, use `[MemberData(nameof(TestData))]`:

```csharp
[Theory]
[MemberData(nameof(InvalidUserData))]
public void UserValidator_ValidateUser_RejectsInvalidUsers(User user, string reason)
{
    // Arrange
    var input = user;

    // Act & Assert
    Assert.False(_validator.IsValid(input), reason);
}

public static TheoryData<User, string> InvalidUserData =>
    new()
    {
        { new User { EmailId = "" }, "Empty email" },
        { new User { FirstName = null }, "Null first name" },
        { new User { IsActive = false }, "Inactive user" }
    };
```

### Comparison: Fact vs Theory

| Aspect | [Fact] | [Theory] |
|--------|--------|---------|
| **Number of Inputs** | One | Multiple |
| **Data Source** | Inline | InlineData, MemberData, ClassData |
| **When to Use** | Specific scenarios | Multiple scenarios, boundary testing |
| **Example Use** | Exception testing | Validation with multiple inputs |
| **Readability** | Very clear | Clear with good naming |

---

## Async Test Patterns

### Critical Rule: All Database Operations Must Be Async

**SoloManager requirement:** Every test involving database operations must use async/await.

### Correct Async Test Signature

```csharp
// ✅ CORRECT - Async test method returning Task
[Fact]
public async Task GetUserByIdAsync_ReturnsUserWhenFound()
{
    // Arrange
    var userId = Guid.NewGuid();

    // Act
    var result = await _userRepository.GetUserByIdAsync(userId);

    // Assert
    Assert.NotNull(result);
}

// ❌ WRONG - Returning void
[Fact]
public async void GetUserByIdAsync_ReturnsUserWhenFound()
{
    // Don't use async void for tests!
}

// ❌ WRONG - Using .Result (causes deadlocks)
[Fact]
public void GetUserByIdAsync_ReturnsUserWhenFound()
{
    var result = _userRepository.GetUserByIdAsync(userId).Result;
    Assert.NotNull(result);
}
```

### Pattern: Awaiting Async Methods

```csharp
// ✅ CORRECT - Await all async calls
[Fact]
public async Task SaveJobTicketAsync_InsertsNewTicket()
{
    // Arrange
    var jobTicket = new JobTicket { JobNumber = "JT001", Description = "Test" };

    // Act
    var result = await _jobTicketRepository.SaveJobTicketAsync(jobTicket);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("JT001", result.JobNumber);
}

// ✅ CORRECT - Testing exception from async method
[Fact]
public async Task SaveJobTicketAsync_ThrowsArgumentNullException_WhenJobTicketIsNull()
{
    // Arrange
    JobTicket? jobTicket = null;

    // Act & Assert
    var exception = await Assert.ThrowsAsync<ArgumentNullException>(
        async () => await _jobTicketRepository.SaveJobTicketAsync(jobTicket!)
    );
}

// ✅ CORRECT - Using Record.ExceptionAsync for alternative patterns
[Fact]
public async Task GetJobTicketAsync_ReturnsNull_WhenNotFound()
{
    // Arrange
    var jobTicketId = "NONEXISTENT";

    // Act
    var exception = await Record.ExceptionAsync(
        async () => await _jobTicketRepository.GetJobTicketAsync(jobTicketId)
    );

    // Assert
    Assert.Null(exception);
}
```

### Async with Multiple Awaits

```csharp
[Fact]
public async Task CompleteWorkflow_CreatesAndProcessesJobTicket()
{
    // Arrange
    var jobTicket = new JobTicket { JobNumber = "JT001" };

    // Act
    var savedTicket = await _jobTicketRepository.SaveJobTicketAsync(jobTicket);
    var retrievedTicket = await _jobTicketRepository.GetJobTicketAsync(savedTicket.Id);
    var deletedCount = await _jobTicketRepository.DeleteJobTicketAsync(savedTicket.Id);

    // Assert
    Assert.NotNull(savedTicket);
    Assert.NotNull(retrievedTicket);
    Assert.Equal(1, deletedCount);
}
```

### Async with Mocks

```csharp
[Fact]
public async Task LoginService_LoginAsync_ReturnsTokenForValidUser()
{
    // Arrange
    var email = "user@example.com";
    var password = "password123";
    var user = new User { EmailId = email, Id = Guid.NewGuid() };

    // Setup mock to return async
    _mockUserRepository.Setup(r => r.GetUserByEmailAsync(email))
        .ReturnsAsync(user);

    // Act
    var token = await _loginService.LoginAsync(email, password);

    // Assert
    Assert.NotNull(token);
    _mockUserRepository.Verify(r => r.GetUserByEmailAsync(email), Times.Once);
}
```

### Async Collection Testing

```csharp
[Fact]
public async Task GetAllJobTicketsAsync_ReturnsAllTickets()
{
    // Arrange
    var expectedTickets = new List<JobTicket>
    {
        new JobTicket { JobNumber = "JT001" },
        new JobTicket { JobNumber = "JT002" },
        new JobTicket { JobNumber = "JT003" }
    };

    _mockRepository.Setup(r => r.GetAllJobTicketsAsync())
        .ReturnsAsync(expectedTickets);

    // Act
    var result = await _jobTicketRepository.GetAllJobTicketsAsync();

    // Assert
    Assert.NotNull(result);
    Assert.Equal(3, result.Count);
    Assert.All(result, ticket => Assert.NotNull(ticket.JobNumber));
}
```

---

## Test Examples

### Example 1: Unit Test - Repository Method with Mocks

**File:** `Rogue.API.Tests/Unit/UserRepositoryTests.cs`

```csharp
using System;
using System.Threading.Tasks;
using Moq;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Unit tests for UserRepository
    /// Tests repository methods with mocked DbContext
    /// </summary>
    [Trait("Category", "Unit")]
    public class UserRepositoryTests
    {
        private readonly Mock<RogueDbContext> _mockDbContext;
        private readonly UserRepository _userRepository;

        public UserRepositoryTests()
        {
            _mockDbContext = new Mock<RogueDbContext>();
            _userRepository = new UserRepository(_mockDbContext.Object);
        }

        [Fact]
        public async Task GetUserByIdAsync_ReturnsUserWhenFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var expectedUser = new User
            {
                Id = userId,
                EmailId = "john.doe@example.com",
                FirstName = "John",
                LastName = "Doe",
                IsActive = true
            };

            // Setup mock to return the user
            var mockDbSet = new Mock<DbSet<User>>();
            mockDbSet.Setup(m => m.FirstOrDefaultAsync(
                    It.IsAny<Func<User, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedUser);

            _mockDbContext.Setup(c => c.Users).Returns(mockDbSet.Object);

            // Act
            var result = await _userRepository.GetUserByIdAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.Id);
            Assert.Equal("john.doe@example.com", result.EmailId);
            Assert.True(result.IsActive);
        }

        [Fact]
        public async Task GetUserByIdAsync_ReturnsNullWhenNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var mockDbSet = new Mock<DbSet<User>>();
            mockDbSet.Setup(m => m.FirstOrDefaultAsync(
                    It.IsAny<Func<User, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((User)null!);

            _mockDbContext.Setup(c => c.Users).Returns(mockDbSet.Object);

            // Act
            var result = await _userRepository.GetUserByIdAsync(userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserByIdAsync_ThrowsArgumentNullException_WhenUserIdIsEmpty()
        {
            // Arrange
            var emptyId = Guid.Empty;

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                async () => await _userRepository.GetUserByIdAsync(emptyId)
            );

            Assert.Contains("User ID cannot be empty", exception.Message);
        }

        [Theory]
        [InlineData("user1@example.com", true)]
        [InlineData("user2@example.com", true)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public async Task IsValidEmailAsync_ReturnsExpectedResult(string email, bool shouldBeValid)
        {
            // Arrange
            var mockDbSet = new Mock<DbSet<User>>();
            mockDbSet.Setup(m => m.AnyAsync(
                    It.IsAny<Func<User, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(shouldBeValid);

            _mockDbContext.Setup(c => c.Users).Returns(mockDbSet.Object);

            // Act
            var result = await _userRepository.IsValidEmailAsync(email);

            // Assert
            Assert.Equal(shouldBeValid, result);
        }
    }
}
```

### Example 2: Integration Test - API Controller

**File:** `Rogue.API.Tests/Integration/LoginControllerTests.cs`

```csharp
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Rogue.API;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for LoginController
    /// Tests full HTTP pipeline with actual database connection
    /// </summary>
    [Trait("Category", "Integration")]
    public class LoginControllerTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _client;

        public LoginControllerTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact(DisplayName = "POST /api/login with valid credentials returns 200 and JWT token")]
        public async Task LoginController_PostLogin_ReturnsTokenForValidCredentials()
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

            // Verify JWT format (3 parts separated by dots)
            var tokenString = token.GetString()!;
            var parts = tokenString.Split('.');
            Assert.Equal(3, parts.Length);
        }

        [Fact]
        public async Task LoginController_PostLogin_ReturnsUnauthorizedForInvalidPassword()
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
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            // Should return error or null data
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

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task LoginController_PostLogin_ReturnsBadRequest_WhenEmailIsInvalid(string email)
        {
            // Arrange
            var loginRequest = new
            {
                EmailId = email,
                Password = "SomePassword"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/login", content);

            // Assert
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);

            Assert.True(responseJson.TryGetProperty("code", out var code));
            Assert.True(code.GetInt32() >= 400, "Expected error code");
        }
    }
}
```

### Example 3: Business Logic Test - Service

**File:** `Rogue.API.Tests/Unit/JobTicketServiceTests.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Rogue.API.IRepository;
using Rogue.API.Services;
using Rogue.Common.DBModels;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Unit tests for JobTicketService
    /// Tests business logic and service methods
    /// </summary>
    [Trait("Category", "Unit")]
    public class JobTicketServiceTests
    {
        private readonly Mock<IJobTicketRepo> _mockJobTicketRepo;
        private readonly Mock<IUserRepo> _mockUserRepo;
        private readonly JobTicketService _jobTicketService;

        public JobTicketServiceTests()
        {
            _mockJobTicketRepo = new Mock<IJobTicketRepo>();
            _mockUserRepo = new Mock<IUserRepo>();
            _jobTicketService = new JobTicketService(_mockJobTicketRepo.Object, _mockUserRepo.Object);
        }

        [Fact]
        public async Task CreateJobTicketAsync_CreatesNewTicketWithValidInput()
        {
            // Arrange
            var jobTicketViewModel = new JobTicketViewModel
            {
                JobNumber = "JT001",
                Description = "Test Job Ticket",
                ProjectId = Guid.NewGuid(),
                Status = "Open"
            };

            var userId = Guid.NewGuid();
            var createdBy = "test@example.com";

            var expectedJobTicket = new JobTicket
            {
                Id = Guid.NewGuid(),
                JobNumber = jobTicketViewModel.JobNumber,
                Description = jobTicketViewModel.Description,
                CreatedDate = DateTime.Now,
                CreatedBy = createdBy
            };

            _mockJobTicketRepo.Setup(r => r.SaveJobTicket(
                    It.IsAny<JobTicketViewModel>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .Returns(new ApiResponseModel { Code = 200, Data = expectedJobTicket });

            // Act
            var result = _jobTicketService.CreateJobTicket(jobTicketViewModel, createdBy, userId.ToString());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.Code);
            var returnedTicket = result.Data as JobTicket;
            Assert.Equal(jobTicketViewModel.JobNumber, returnedTicket!.JobNumber);

            // Verify repository was called
            _mockJobTicketRepo.Verify(
                r => r.SaveJobTicket(
                    It.IsAny<JobTicketViewModel>(),
                    createdBy,
                    userId.ToString()),
                Times.Once);
        }

        [Fact]
        public void CreateJobTicketAsync_ThrowsArgumentNullException_WhenJobTicketIsNull()
        {
            // Arrange
            JobTicketViewModel? jobTicket = null;
            var userId = Guid.NewGuid();
            var createdBy = "test@example.com";

            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                () => _jobTicketService.CreateJobTicket(jobTicket!, createdBy, userId.ToString()));
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void CreateJobTicketAsync_ThrowsArgumentException_WhenJobNumberIsInvalid(string jobNumber)
        {
            // Arrange
            var jobTicket = new JobTicketViewModel { JobNumber = jobNumber };
            var userId = Guid.NewGuid();
            var createdBy = "test@example.com";

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => _jobTicketService.CreateJobTicket(jobTicket, createdBy, userId.ToString()));
        }

        [Fact]
        public void ApplyApprovalRules_SetsCorrectApprovalStatus()
        {
            // Arrange
            var jobTicket = new JobTicket
            {
                Amount = 15000m,
                Status = "Pending"
            };

            // Act
            _jobTicketService.ApplyApprovalRules(jobTicket);

            // Assert
            Assert.Equal("RequiresApproval", jobTicket.Status);
        }

        [Theory]
        [InlineData(500, "Approved")]
        [InlineData(5000, "RequiresApproval")]
        [InlineData(50000, "RequiresSupervisorApproval")]
        public void ApplyApprovalRules_SetsStatusBasedOnAmount(decimal amount, string expectedStatus)
        {
            // Arrange
            var jobTicket = new JobTicket { Amount = amount };

            // Act
            _jobTicketService.ApplyApprovalRules(jobTicket);

            // Assert
            Assert.Equal(expectedStatus, jobTicket.Status);
        }
    }
}
```

### Example 4: Async Database Test with Record.ExceptionAsync

**File:** `Rogue.API.Tests/Integration/UserRepositoryIntegrationTests.cs`

```csharp
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for UserRepository against real database
    /// </summary>
    [Trait("Category", "Integration")]
    public class UserRepositoryIntegrationTests : IAsyncLifetime
    {
        private RogueDbContext _dbContext = null!;
        private UserRepository _userRepository = null!;

        public async Task InitializeAsync()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new RogueDbContext(options);
            _userRepository = new UserRepository(_dbContext);

            // Ensure database is created and seed initial data
            await _dbContext.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await _dbContext.Database.EnsureDeletedAsync();
            _dbContext.Dispose();
        }

        [Fact]
        public async Task SaveUserAsync_InsertsNewUser()
        {
            // Arrange
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                EmailId = "newuser@example.com",
                FirstName = "New",
                LastName = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Act
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            // Assert
            var savedUser = await _userRepository.GetUserByIdAsync(newUser.Id);
            Assert.NotNull(savedUser);
            Assert.Equal("newuser@example.com", savedUser.EmailId);
        }

        [Fact]
        public async Task UpdateUserAsync_UpdatesExistingUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                EmailId = "original@example.com",
                FirstName = "Original",
                LastName = "Name",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            user.EmailId = "updated@example.com";
            user.FirstName = "Updated";
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            // Assert
            var updatedUser = await _userRepository.GetUserByIdAsync(userId);
            Assert.NotNull(updatedUser);
            Assert.Equal("updated@example.com", updatedUser.EmailId);
            Assert.Equal("Updated", updatedUser.FirstName);
        }

        [Fact]
        public async Task DeleteUserAsync_SoftDeletesUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                EmailId = "delete@example.com",
                FirstName = "Delete",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            // Act
            user.IsActive = false;
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();

            // Assert
            var deletedUser = await _dbContext.Users.FindAsync(userId);
            Assert.NotNull(deletedUser);
            Assert.False(deletedUser.IsActive);
        }

        [Fact]
        public async Task Database_CanConnect_ReturnsTrue()
        {
            // Act
            var canConnect = await _dbContext.Database.CanConnectAsync();

            // Assert
            Assert.True(canConnect);
        }

        [Fact]
        public async Task InvalidQuery_ThrowsSqlException()
        {
            // Act & Assert
            var exception = await Record.ExceptionAsync(async () =>
            {
                // This will throw because we're using a DbSet method incorrectly
                _ = await _dbContext.Users
                    .FromSqlInterpolated($"SELECT * FROM InvalidTable")
                    .ToListAsync();
            });

            Assert.NotNull(exception);
            Assert.IsType<InvalidOperationException>(exception);
        }
    }
}
```

### Example 5: Parameterized Test with Multiple Data Sources

**File:** `Rogue.API.Tests/Unit/ValidationServiceTests.cs`

```csharp
using System;
using System.Collections.Generic;
using Rogue.API.Services;
using Rogue.API.Validators;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Unit tests for various validators using Theory and InlineData
    /// Demonstrates parameterized testing patterns
    /// </summary>
    [Trait("Category", "Unit")]
    public class ValidationServiceTests
    {
        private readonly ValidationService _validationService;

        public ValidationServiceTests()
        {
            _validationService = new ValidationService();
        }

        [Theory(DisplayName = "Valid emails should pass validation")]
        [InlineData("user@example.com")]
        [InlineData("john.doe@company.org")]
        [InlineData("test+tag@example.co.uk")]
        public void ValidateEmail_ValidEmails_ReturnsTrue(string email)
        {
            // Act
            var result = _validationService.IsValidEmail(email);

            // Assert
            Assert.True(result, $"Email '{email}' should be valid");
        }

        [Theory(DisplayName = "Invalid emails should fail validation")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("invalid")]
        [InlineData("user@")]
        [InlineData("@example.com")]
        public void ValidateEmail_InvalidEmails_ReturnsFalse(string email)
        {
            // Act
            var result = _validationService.IsValidEmail(email);

            // Assert
            Assert.False(result, $"Email '{email}' should be invalid");
        }

        [Theory]
        [InlineData("JT001", true)]
        [InlineData("JT999", true)]
        [InlineData("JT", false)]
        [InlineData("JT00", false)]
        [InlineData("", false)]
        public void ValidateJobNumber_ValidatesFormat(string jobNumber, bool expectedResult)
        {
            // Act
            var result = _validationService.IsValidJobNumber(jobNumber);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Theory]
        [MemberData(nameof(GetValidAmounts))]
        public void ValidateAmount_ValidAmounts_ReturnsTrue(decimal amount, string description)
        {
            // Act
            var result = _validationService.IsValidAmount(amount);

            // Assert
            Assert.True(result, description);
        }

        [Theory]
        [MemberData(nameof(GetInvalidAmounts))]
        public void ValidateAmount_InvalidAmounts_ReturnsFalse(decimal amount, string description)
        {
            // Act
            var result = _validationService.IsValidAmount(amount);

            // Assert
            Assert.False(result, description);
        }

        public static TheoryData<decimal, string> GetValidAmounts =>
            new()
            {
                { 0.01m, "Minimum positive amount" },
                { 100m, "Standard amount" },
                { 999999.99m, "Large amount" }
            };

        public static TheoryData<decimal, string> GetInvalidAmounts =>
            new()
            {
                { 0m, "Zero amount" },
                { -100m, "Negative amount" },
                { decimal.MaxValue, "Exceeds max" }
            };
    }
}
```

---

## Best Practices

### 1. One Assertion Focus (Primary Rule)

Each test should verify **one logical behavior** or result.

```csharp
// ❌ BAD - Testing multiple unrelated behaviors
[Fact]
public void User_HaveMultipleBehaviors()
{
    var user = new User { EmailId = "test@example.com" };
    Assert.NotNull(user);
    Assert.Equal("test@example.com", user.EmailId);
    Assert.True(user.IsActive);
    Assert.Equal(5, user.Permissions.Count);
    // Too many things being tested!
}

// ✅ GOOD - Each test focuses on one behavior
[Fact]
public void UserCreation_SetsEmailCorrectly()
{
    var user = new User { EmailId = "test@example.com" };
    Assert.Equal("test@example.com", user.EmailId);
}

[Fact]
public void UserCreation_SetsDefaultActiveStatus()
{
    var user = new User();
    Assert.True(user.IsActive);
}

[Fact]
public void UserCreation_InitializesPermissions()
{
    var user = new User();
    Assert.NotEmpty(user.Permissions);
}
```

### 2. Avoid Test Interdependencies

Tests must be **completely independent** and runnable in any order.

```csharp
// ❌ BAD - Tests depend on execution order
private static List<User> _users = new();

[Fact]
public void CreateUser()
{
    var user = new User { EmailId = "test@example.com" };
    _users.Add(user); // Shared state!
}

[Fact]
public void GetUser()
{
    var user = _users.First(); // Depends on CreateUser running first!
}

// ✅ GOOD - Each test is independent
[Fact]
public void CreateUser()
{
    var user = new User { EmailId = "test@example.com" };
    Assert.NotNull(user);
}

[Fact]
public void GetUser()
{
    var existingUser = CreateTestUser();
    Assert.NotNull(existingUser);
}

private User CreateTestUser()
{
    return new User { EmailId = "test@example.com", Id = Guid.NewGuid() };
}
```

### 3. Meaningful Test Data

Use realistic test data that matches the domain.

```csharp
// ❌ BAD - Generic, meaningless test data
[Fact]
public void SaveUser_Works()
{
    var user = new User { EmailId = "x", FirstName = "y" };
    // What are we testing?
}

// ✅ GOOD - Domain-relevant test data
[Fact]
public void SaveUser_SavesConstructionManagerWithCorrectDepartment()
{
    var user = new User
    {
        EmailId = "project.manager@constructioncompany.com",
        FirstName = "John",
        LastName = "Smith",
        Department = "Project Management",
        IsActive = true
    };

    var result = _userRepository.SaveUser(user);

    Assert.NotNull(result);
    Assert.Equal("Project Management", result.Department);
}
```

### 4. Clear Failure Messages

Assertions should have messages that explain what failed.

```csharp
// ❌ BAD - No context
Assert.Equal(expectedUser.Id, actualUser.Id);

// ✅ GOOD - Clear failure message
Assert.Equal(
    expectedUser.Id,
    actualUser.Id,
    $"User ID mismatch: expected {expectedUser.Id}, got {actualUser.Id}");

// ✅ GOOD - Using assertion libraries
Assert.True(
    string.IsNullOrEmpty(result.ErrorMessage),
    $"Expected no error, but got: {result.ErrorMessage}");
```

### 5. Avoid Test Fixtures (Use Constructor)

Use constructor injection, not static fixtures.

```csharp
// ❌ BAD - Static fixture
public static class TestFixture
{
    public static readonly Mock<IUserRepo> MockUserRepo = new();
}

[Fact]
public void Test()
{
    TestFixture.MockUserRepo.Verify(...); // Global state!
}

// ✅ GOOD - Constructor injection
public class UserRepositoryTests
{
    private readonly Mock<IUserRepo> _mockUserRepo;

    public UserRepositoryTests()
    {
        _mockUserRepo = new Mock<IUserRepo>();
    }
}
```

### 6. Mock External Dependencies, Not Core Objects

Mock **only external dependencies** (databases, APIs), not the objects you're testing.

```csharp
// ❌ BAD - Mocking the class being tested
var mockJobTicket = new Mock<JobTicket>();
var result = _jobTicketService.Process(mockJobTicket.Object);

// ✅ GOOD - Real object, mocked dependencies
var jobTicket = new JobTicket { Id = Guid.NewGuid(), Amount = 1000m };
_mockRepository.Setup(r => r.SaveAsync(jobTicket)).ReturnsAsync(true);
var result = _jobTicketService.Process(jobTicket);
```

### 7. Use Specific Assertions

Be specific about what you're asserting.

```csharp
// ❌ BAD - Too vague
Assert.True(result != null);

// ✅ GOOD - Specific assertions
Assert.NotNull(result);
Assert.IsType<JobTicket>(result);
Assert.Equal(jobTicket.Id, result.Id);
Assert.Single(result.LineItems);
```

### 8. Arrange-Act-Assert Pattern Strictly

Never mix arrange, act, and assert steps.

```csharp
// ❌ BAD - Mixed steps
[Fact]
public void Test()
{
    var user = new User { EmailId = "test@example.com" };
    Assert.Equal("test@example.com", user.EmailId); // Assert mixed with Arrange
    user.FirstName = "John";
    Assert.Equal("John", user.FirstName); // Assert mixed with Act
}

// ✅ GOOD - Clear separation
[Fact]
public void Test()
{
    // Arrange
    var user = new User { EmailId = "test@example.com", FirstName = "John" };

    // Act
    var savedUser = _repository.SaveUser(user);

    // Assert
    Assert.Equal("test@example.com", savedUser.EmailId);
    Assert.Equal("John", savedUser.FirstName);
}
```

---

## Integration Testing

### WebApplicationFactory Pattern

```csharp
[Trait("Category", "Integration")]
public class JobTicketControllerTests : IClassFixture<WebApplicationFactory<Startup>>
{
    private readonly WebApplicationFactory<Startup> _factory;
    private readonly HttpClient _client;

    public JobTicketControllerTests(WebApplicationFactory<Startup> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetJobTicket_ReturnsOkResultWithJobTicket()
    {
        // Arrange
        var jobTicketId = "JT001";

        // Act
        var response = await _client.GetAsync($"/api/job-tickets/{jobTicketId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var jobTicket = JsonSerializer.Deserialize<JobTicket>(content);
        Assert.NotNull(jobTicket);
        Assert.Equal(jobTicketId, jobTicket.Id);
    }
}
```

### In-Memory Database for Integration Tests

```csharp
[Trait("Category", "Integration")]
public class JobTicketRepositoryIntegrationTests : IAsyncLifetime
{
    private RogueDbContext _dbContext = null!;
    private JobTicketRepository _repository = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<RogueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new RogueDbContext(options);
        _repository = new JobTicketRepository(_dbContext);
        await _dbContext.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        _dbContext.Dispose();
    }

    [Fact]
    public async Task SaveJobTicket_InsertsNewJobTicket()
    {
        // Arrange
        var jobTicket = new JobTicket { JobNumber = "JT001", Description = "Test" };

        // Act
        var result = await _repository.SaveJobTicketAsync(jobTicket);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("JT001", result.JobNumber);
    }
}
```

---

## Mocking Patterns

### Mocking Repository Pattern

```csharp
[Fact]
public async Task UserService_GetUser_CallsRepository()
{
    // Arrange
    var userId = Guid.NewGuid();
    var mockUser = new User { Id = userId, EmailId = "test@example.com" };

    _mockUserRepository
        .Setup(r => r.GetUserByIdAsync(userId))
        .ReturnsAsync(mockUser);

    // Act
    var result = await _userService.GetUserAsync(userId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(userId, result.Id);

    // Verify the repository was called exactly once
    _mockUserRepository.Verify(r => r.GetUserByIdAsync(userId), Times.Once);
}
```

### Mocking DbContext

```csharp
[Fact]
public async Task GetUsers_ReturnsAllActiveUsers()
{
    // Arrange
    var users = new List<User>
    {
        new User { Id = Guid.NewGuid(), EmailId = "user1@example.com", IsActive = true },
        new User { Id = Guid.NewGuid(), EmailId = "user2@example.com", IsActive = true }
    };

    var mockDbSet = new Mock<DbSet<User>>();
    mockDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.AsQueryable().Provider);
    mockDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.AsQueryable().Expression);
    mockDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.AsQueryable().ElementType);
    mockDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.AsQueryable().GetEnumerator());

    _mockDbContext.Setup(c => c.Users).Returns(mockDbSet.Object);

    // Act
    var result = await _mockDbContext.Users.Where(u => u.IsActive).ToListAsync();

    // Assert
    Assert.Equal(2, result.Count);
}
```

---

## Code Examples Repository

The following example test files demonstrate all patterns:

### File Structure

```
Rogue.API.Tests/
├── Unit/
│   ├── UserRepositoryTests.cs
│   ├── JobTicketServiceTests.cs
│   ├── ValidationServiceTests.cs
│   └── LoginServiceTests.cs
├── Integration/
│   ├── LoginIntegrationTests.cs
│   ├── JobTicketControllerTests.cs
│   └── UserRepositoryIntegrationTests.cs
└── Fixtures/
    ├── TestDataFactory.cs
    └── DatabaseFixture.cs
```

### Running Tests

```bash
# Run all tests
dotnet test

# Run only unit tests
dotnet test --filter "Category=Unit"

# Run only integration tests
dotnet test --filter "Category=Integration"

# Run specific test class
dotnet test --filter "FullyQualifiedName~UserRepositoryTests"

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Generate code coverage report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Test Categories

Use `[Trait]` to categorize tests:

```csharp
// Unit tests (fast, isolated, mocked)
[Trait("Category", "Unit")]

// Integration tests (slower, real database)
[Trait("Category", "Integration")]

// End-to-end tests (slowest, full system)
[Trait("Category", "E2E")]
```

---

## Summary

### Key Takeaways

1. **Naming:** Use `MethodName_Scenario_ExpectedBehavior` pattern
2. **Structure:** Always follow Arrange-Act-Assert with clear comments
3. **Async:** All database operations must be async (return `Task`, not `void`)
4. **Focus:** One assertion per test, testing one behavior
5. **Independence:** Tests must run in any order without dependencies
6. **Isolation:** Mock external dependencies, test real objects
7. **Categories:** Use `[Trait]` to organize Unit/Integration/E2E tests
8. **Clarity:** Use `[Fact(DisplayName = "...")]` for complex tests

### Compliance Checklist

Before committing tests:

- [ ] All test methods are `async Task` (not `async void`)
- [ ] Test names follow `MethodName_Scenario_ExpectedBehavior` pattern
- [ ] All database calls use async/await
- [ ] Tests are independent and don't share state
- [ ] Arrange-Act-Assert sections are clearly commented
- [ ] Each test has one logical assertion focus
- [ ] All external dependencies are mocked
- [ ] Tests include meaningful failure messages
- [ ] No hardcoded test data (use meaningful domain data)
- [ ] Test class categorized with appropriate `[Trait]`
- [ ] All mocks are properly verified with `Times.Once` or similar
- [ ] Tests pass locally before committing

---

**Last Updated:** 2025-11-18
**Framework Version:** xUnit 2.4.2+
**Target Framework:** .NET 6.0
**Author:** SoloManager Test Automation Specialist
