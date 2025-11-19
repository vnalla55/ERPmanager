# xUnit Testing Guide for SoloManager

**Last Updated:** 2025-11-18
**Status:** Complete - All standards, templates, and examples provided

---

## Quick Start

1. **Read First:** `XUNIT_QUICK_REFERENCE.md` (2-3 minutes)
2. **Learn Standards:** `XUNIT_CODING_STANDARDS.md` (comprehensive guide)
3. **Copy Templates:** `TEST_CLASS_TEMPLATES.md` (6 ready-to-use templates)

---

## Documentation Overview

### For Quick Lookups
- **`XUNIT_QUICK_REFERENCE.md`** - One-page reference card
  - Test method signatures
  - Naming convention pattern
  - Common assertions
  - Critical rules (MUST follow)
  - Running tests commands

### For Complete Learning
- **`XUNIT_CODING_STANDARDS.md`** - Full 1,854 line comprehensive guide
  - Package requirements and setup
  - Naming conventions with examples
  - Arrange-Act-Assert pattern
  - Test class structure and fixtures
  - [Fact] vs [Theory] detailed comparison
  - Async test patterns (critical for .NET 6)
  - 5+ complete working examples
  - Best practices (8 key principles)
  - Integration testing patterns
  - Mocking patterns with Moq

### For Code Templates
- **`TEST_CLASS_TEMPLATES.md`** - Copy-paste ready templates
  - Unit test service/repository template
  - Unit test repository pattern template
  - Integration test API controller template
  - Integration test database template
  - Parameterized theory tests template
  - Fixture pattern shared setup template

---

## File Structure in SoloManager

```
Rogue.API.Tests/
├── Integration/
│   ├── LoginIntegrationTests.cs          (existing example)
│   ├── LoginDiagnosticTest.cs            (existing example)
│   └── [Add more integration tests]
├── Unit/
│   ├── [RepositoryName]Tests.cs          (use template)
│   ├── [ServiceName]Tests.cs             (use template)
│   └── [ValidatorName]Tests.cs           (use template)
├── Fixtures/
│   ├── DatabaseFixture.cs                (use template)
│   └── [CustomFixture].cs
└── Rogue.API.Tests.csproj               (has all dependencies)
```

---

## Critical Rules (Non-Negotiable)

### 1. Async Test Methods Must Return Task

```csharp
// ✅ CORRECT
[Fact]
public async Task GetUserByIdAsync_ReturnsUser()
{
    var result = await _repository.GetUserByIdAsync(userId);
    Assert.NotNull(result);
}

// ❌ WRONG - Returns void
[Fact]
public async void GetUserByIdAsync_ReturnsUser()
{
    // Never use async void for tests!
}

// ❌ WRONG - Uses .Result (causes deadlocks)
[Fact]
public void GetUserByIdAsync_ReturnsUser()
{
    var result = _repository.GetUserByIdAsync(userId).Result; // BAD!
}
```

### 2. Always Use Await for Async Methods

```csharp
// ✅ CORRECT
var result = await _service.GetDataAsync();

// ❌ WRONG - No await
var result = _service.GetDataAsync();

// ❌ WRONG - Using .Result
var result = _service.GetDataAsync().Result;

// ❌ WRONG - Using .Wait()
_service.GetDataAsync().Wait();
```

### 3. Naming Convention: Method_Scenario_Result

```csharp
// ✅ CORRECT
GetUserByIdAsync_ValidId_ReturnsUser()
SaveJobTicketAsync_NullJobTicket_ThrowsArgumentNullException()
LoginService_InvalidPassword_ReturnsUnauthorized()

// ❌ WRONG
Test()
LoginTest()
GetUserTest()
SaveAsync()
```

### 4. One Logical Assertion Per Test

```csharp
// ✅ CORRECT - One behavior tested
[Fact]
public void User_Constructor_SetsEmailCorrectly()
{
    var user = new User { EmailId = "test@example.com" };
    Assert.Equal("test@example.com", user.EmailId);
}

// ❌ WRONG - Multiple unrelated assertions
[Fact]
public void User_Constructor()
{
    var user = new User { EmailId = "test@example.com", FirstName = "John" };
    Assert.Equal("test@example.com", user.EmailId);
    Assert.Equal("John", user.FirstName);
    Assert.True(user.IsActive);
    Assert.NotNull(user.Permissions);
}
```

### 5. Arrange-Act-Assert Structure with Comments

```csharp
// ✅ CORRECT
[Fact]
public async Task GetUserAsync_ValidId_ReturnsUser()
{
    // Arrange
    var userId = Guid.NewGuid();
    var expectedUser = new User { Id = userId, EmailId = "test@example.com" };
    _mockRepository.Setup(r => r.GetUserByIdAsync(userId))
        .ReturnsAsync(expectedUser);

    // Act
    var result = await _service.GetUserAsync(userId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(userId, result.Id);
}

// ❌ WRONG - No clear sections
[Fact]
public async Task GetUserAsync_ValidId_ReturnsUser()
{
    var userId = Guid.NewGuid();
    var expectedUser = new User { Id = userId };
    _mockRepository.Setup(r => r.GetUserByIdAsync(userId)).ReturnsAsync(expectedUser);
    var result = await _service.GetUserAsync(userId);
    Assert.NotNull(result);
}
```

---

## Test Pyramid for SoloManager

```
         E2E (6%)          ← Full user workflows, Selenium
        /        \
    Integration   (27%)    ← API + Database, WebApplicationFactory
    /                  \
Unit Tests          (67%)  ← Business logic, mocked dependencies
```

### Test Distribution Target

- **Unit Tests (67%):** 50+ tests for services, repositories, validators
- **Integration Tests (27%):** 20+ tests for controllers, database operations
- **E2E Tests (6%):** 5-10 tests for critical user flows

---

## Package Requirements

### Current Setup in Rogue.API.Tests.csproj

All required packages are already configured:

```xml
<ItemGroup>
  <!-- xUnit Framework -->
  <PackageReference Include="xunit" Version="2.4.1+" />
  <PackageReference Include="xunit.runner.visualstudio" Version="2.4.3+" />

  <!-- Test Infrastructure -->
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.0.0+" />
  <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0+" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.*" />

  <!-- Code Coverage -->
  <PackageReference Include="coverlet.collector" Version="3.1.0+" />
</ItemGroup>
```

### Recommended Additions

```xml
<!-- Mocking Framework (for unit tests) -->
<PackageReference Include="Moq" Version="4.20.0" />

<!-- Fluent Assertions (optional but recommended) -->
<PackageReference Include="FluentAssertions" Version="6.12.0" />
```

---

## Common Test Patterns

### Pattern 1: Unit Test with Mocks

```csharp
[Trait("Category", "Unit")]
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _service = new UserService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetUserAsync_ValidId_ReturnsUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId };
        _mockRepository.Setup(r => r.GetUserByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _service.GetUserAsync(userId);

        // Assert
        Assert.NotNull(result);
        _mockRepository.Verify(r => r.GetUserByIdAsync(userId), Times.Once);
    }
}
```

### Pattern 2: Integration Test with WebApplicationFactory

```csharp
[Trait("Category", "Integration")]
public class LoginControllerTests : IClassFixture<WebApplicationFactory<Startup>>
{
    private readonly HttpClient _client;

    public LoginControllerTests(WebApplicationFactory<Startup> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostLogin_ValidCredentials_ReturnsToken()
    {
        var content = new StringContent(
            JsonSerializer.Serialize(new { EmailId = "test@example.com", Password = "password" }),
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("/api/login", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

### Pattern 3: Database Integration Test with In-Memory Database

```csharp
[Trait("Category", "Integration")]
public class UserRepositoryIntegrationTests : IAsyncLifetime
{
    private RogueDbContext _dbContext = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<RogueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new RogueDbContext(options);
        await _dbContext.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        _dbContext.Dispose();
    }

    [Fact]
    public async Task SaveUser_InsertsNewUser()
    {
        var user = new User { EmailId = "test@example.com" };
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        Assert.NotNull(user.Id);
    }
}
```

### Pattern 4: Parameterized Tests with Theory

```csharp
[Theory(DisplayName = "Valid emails pass validation")]
[InlineData("user@example.com", true)]
[InlineData("invalid.email", false)]
[InlineData("", false)]
public void ValidateEmail_VariousInputs(string email, bool expected)
{
    var result = _validator.IsValid(email);
    Assert.Equal(expected, result);
}
```

---

## Running Tests

### Command Line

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

# Generate code coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Visual Studio

1. **Test Explorer:** View → Test Explorer (Ctrl+E, T)
2. **Run Tests:** Click test name and press Ctrl+R, T
3. **Run with Coverage:** Test → Analyze Code Coverage
4. **Debug:** Right-click test → Debug

---

## Best Practices Summary

### Organization
- [ ] One test class per production class
- [ ] Tests in `Rogue.API.Tests/Unit/` or `Integration/` folder
- [ ] Namespace matches source: `Rogue.API.Services` → `Rogue.API.Tests.Unit`
- [ ] Tests suffixed with `Tests`: `UserService` → `UserServiceTests`

### Naming
- [ ] Method naming: `Method_Scenario_Result`
- [ ] Clear, descriptive test names
- [ ] Use `[Fact(DisplayName = "...")]` for complex scenarios

### Structure
- [ ] Arrange-Act-Assert with section comments
- [ ] One logical assertion per test
- [ ] Clear setup and teardown
- [ ] No hardcoded test data (use domain-relevant data)

### Async Patterns
- [ ] All database methods use `async Task`
- [ ] Always `await` async calls
- [ ] No `.Result` or `.Wait()`
- [ ] No `async void` tests

### Dependencies
- [ ] Mock external dependencies only
- [ ] Test real objects with mocked dependencies
- [ ] Verify mock interactions with `Times.Once`, etc.
- [ ] Keep mocks simple and focused

### Test Independence
- [ ] No shared state between tests
- [ ] No test interdependencies
- [ ] Tests runnable in any order
- [ ] Each test is self-contained

---

## Quick Links in This Documentation Set

| Document | Purpose | Read Time |
|----------|---------|-----------|
| `XUNIT_QUICK_REFERENCE.md` | One-page cheat sheet | 2-3 min |
| `XUNIT_CODING_STANDARDS.md` | Complete comprehensive guide | 20-30 min |
| `TEST_CLASS_TEMPLATES.md` | Copy-paste ready templates | 10-15 min |
| This file | Overview and navigation | 5-10 min |

---

## Creating Your First Test

### Step 1: Choose a Template
- Copy from `TEST_CLASS_TEMPLATES.md`
- Pick the appropriate template type (unit/integration/parameterized)

### Step 2: Create the File
- Name: `[ClassName]Tests.cs`
- Location: `/Rogue.API.Tests/Unit/` or `/Integration/`
- Namespace: `Rogue.API.Tests.Unit` or `Rogue.API.Tests.Integration`

### Step 3: Update Placeholders
- Replace `[ServiceName]` with actual class name
- Update mock dependencies
- Add meaningful test data

### Step 4: Write Tests
- Start with Arrange section
- Then Act section
- Finally Assert section
- Follow naming convention: `Method_Scenario_Result`

### Step 5: Verify
```bash
# Run just your tests
dotnet test --filter "FullyQualifiedName~YourTestClassName"

# Verify they pass
# Verify code coverage if needed
```

---

## Troubleshooting Common Issues

### Issue: Tests are slow
**Solution:**
- Use in-memory databases instead of real ones
- Mock external API calls
- Use [Theory] instead of multiple [Fact] for similar tests

### Issue: Test fails intermittently
**Solution:**
- Check for test interdependencies
- Ensure no shared state
- Review async/await patterns
- Check database cleanup in DisposeAsync

### Issue: "Invalid object name 'User'" error
**Solution:**
- This indicates wrong database table name
- Verify DbContext uses `Users` not `User`
- Check entity mapping in OnModelCreating

### Issue: Tests timeout
**Solution:**
- Check for deadlocks (using .Result without async)
- Verify database connections work
- Increase test timeout if needed
- Check for infinite loops in test setup

### Issue: Mock setup doesn't work
**Solution:**
- Verify mock returns correct type
- Check It.IsAny<T>() usage
- Ensure mock is passed to class being tested
- Verify setup called before test execution

---

## Advanced Topics

### Code Coverage Analysis
```bash
# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Check coverage by file
dotnet test /p:CollectCoverage=true /p:CoverletOutput=coverage.json
```

### Test Organization by Category
```bash
# Run categorized tests
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
dotnet test --filter "Category=E2E"
```

### Performance Benchmarking
```csharp
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, targetCount: 5)]
public class PerformanceBenchmark
{
    // Add BenchmarkDotNet benchmarks here
}
```

---

## Reference Documents

- **SoloManager CLAUDE.md** - Project-specific guidelines
- **Rogue.API.Tests.csproj** - Current package configuration
- **Existing examples** - `LoginIntegrationTests.cs` in `/Rogue.API.Tests/Integration/`

---

## Success Criteria Checklist

- [ ] All new tests follow naming convention `Method_Scenario_Result`
- [ ] All async tests return `Task` (not `void`)
- [ ] All tests have Arrange-Act-Assert sections
- [ ] Each test focuses on one logical behavior
- [ ] Tests are organized in Unit/Integration folders
- [ ] Mock dependencies are properly verified
- [ ] Code coverage remains above 80%
- [ ] All tests pass locally before commit
- [ ] Integration tests use in-memory databases
- [ ] No hardcoded credentials in tests

---

## Getting Help

1. **Quick answer?** Check `XUNIT_QUICK_REFERENCE.md`
2. **Learning from examples?** See 5+ examples in `XUNIT_CODING_STANDARDS.md`
3. **Need a template?** Copy from `TEST_CLASS_TEMPLATES.md`
4. **Troubleshooting?** Check the Troubleshooting section above

---

**Last Updated:** 2025-11-18
**Maintained By:** SoloManager Test Automation Specialist
**Framework Version:** xUnit 2.4.2+
**Target Framework:** .NET 6.0
