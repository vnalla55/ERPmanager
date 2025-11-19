# xUnit Quick Reference Card

**Last Updated:** 2025-11-18
**For Full Documentation:** See `XUNIT_CODING_STANDARDS.md`

---

## Test Method Signature (CRITICAL)

```csharp
// ✅ CORRECT - Async test returning Task
[Fact]
public async Task MethodUnderTest_Scenario_ExpectedBehavior()

// ❌ WRONG - Void (for production) or async void (never use)
[Fact]
public void MethodUnderTest_Scenario_ExpectedBehavior()

[Fact]
public async void MethodUnderTest_Scenario_ExpectedBehavior() // NEVER!
```

---

## Naming Convention Quick Pattern

```
[MethodUnderTest]_[Scenario/Input]_[ExpectedResult]

Examples:
✅ GetUserById_ValidId_ReturnsUser
✅ SaveJobTicket_NullJobTicket_ThrowsArgumentNullException
✅ LoginAsync_InvalidPassword_ReturnsUnauthorized
```

---

## Arrange-Act-Assert Template

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedBehavior()
{
    // Arrange - Setup data and mocks
    var input = new SampleData { Id = Guid.NewGuid() };

    // Act - Execute method being tested
    var result = await _service.DoSomethingAsync(input);

    // Assert - Verify results
    Assert.NotNull(result);
    Assert.Equal(input.Id, result.Id);
}
```

---

## [Fact] vs [Theory] - Quick Decision

| Use | When | Example |
|-----|------|---------|
| **[Fact]** | ONE specific scenario | `ValidateEmail_ValidEmail_ReturnsTrue()` |
| **[Theory]** | MULTIPLE similar inputs | Testing email with 5 different valid formats |

### [Fact] Example
```csharp
[Fact]
public async Task GetUser_ValidId_ReturnsUser()
{
    var result = await _repo.GetUserAsync(Guid.NewGuid());
    Assert.NotNull(result);
}
```

### [Theory] Example
```csharp
[Theory]
[InlineData("valid@example.com", true)]
[InlineData("invalid.email", false)]
[InlineData("", false)]
public void ValidateEmail(string email, bool expected)
{
    Assert.Equal(expected, validator.IsValid(email));
}
```

---

## Essential Assertions

```csharp
// Null checks
Assert.Null(result);
Assert.NotNull(result);

// Equality
Assert.Equal(expected, actual);
Assert.NotEqual(expected, actual);

// Boolean
Assert.True(condition);
Assert.False(condition);

// Collections
Assert.Empty(collection);
Assert.NotEmpty(collection);
Assert.Single(collection);
Assert.Contains(item, collection);
Assert.Equal(3, collection.Count);

// Types
Assert.IsType<TargetType>(result);
Assert.IsAssignableFrom<BaseType>(result);

// Exceptions
Assert.Throws<ExceptionType>(() => method());
await Assert.ThrowsAsync<ExceptionType>(() => asyncMethod());

// Record exceptions (when you need the exception object)
var exception = Record.Exception(() => method());
var exception = await Record.ExceptionAsync(() => asyncMethod());
```

---

## Mocking with Moq - Quick Patterns

### Setup Return Value
```csharp
_mockRepo.Setup(r => r.GetUserAsync(userId))
    .ReturnsAsync(expectedUser);
```

### Setup Throw Exception
```csharp
_mockRepo.Setup(r => r.SaveAsync(It.IsAny<User>()))
    .ThrowsAsync(new InvalidOperationException());
```

### Verify Call Was Made
```csharp
_mockRepo.Verify(r => r.SaveAsync(expectedUser), Times.Once);
_mockRepo.Verify(r => r.GetUserAsync(userId), Times.Never);
```

### Any Parameter
```csharp
_mockRepo.Setup(r => r.SaveAsync(It.IsAny<User>()))
    .ReturnsAsync(true);
```

---

## Common Test Class Template

```csharp
using System;
using System.Threading.Tasks;
using Moq;
using Rogue.API.IRepository;
using Rogue.API.Services;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    [Trait("Category", "Unit")]
    public class ServiceNameTests
    {
        private readonly Mock<IRepository> _mockRepository;
        private readonly ServiceName _service;

        public ServiceNameTests()
        {
            _mockRepository = new Mock<IRepository>();
            _service = new ServiceName(_mockRepository.Object);
        }

        [Fact]
        public async Task MethodName_Scenario_ExpectedBehavior()
        {
            // Arrange
            var input = new TestData();

            // Act
            var result = await _service.MethodAsync(input);

            // Assert
            Assert.NotNull(result);
        }
    }
}
```

---

## Critical Rules (MUST Follow)

1. **Async Test Methods MUST Return Task**
   ```csharp
   ✅ public async Task TestAsync()
   ❌ public async void TestAsync()
   ```

2. **NO .Result or .Wait() in Tests**
   ```csharp
   ✅ var result = await method();
   ❌ var result = method().Result;
   ```

3. **One Logical Assertion Per Test**
   ```csharp
   ✅ Test creates user, then verify email set correctly
   ❌ Test creates user, verify email, verify name, verify permissions (too many)
   ```

4. **Tests Must Be Independent**
   ```csharp
   ✅ Each test creates its own test data
   ❌ Tests share state or depend on execution order
   ```

5. **No Console.WriteLine - Use [Fact(DisplayName = "...")]**
   ```csharp
   ✅ [Fact(DisplayName = "Detailed description")]
   ❌ Console.WriteLine("What this test does");
   ```

---

## Package Requirements (Update .csproj)

```xml
<ItemGroup>
  <PackageReference Include="xunit" Version="2.4.2" />
  <PackageReference Include="xunit.runner.visualstudio" Version="2.5.0" />
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.0" />
  <PackageReference Include="Moq" Version="4.20.0" />
  <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.20" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.0.20" />
  <PackageReference Include="coverlet.collector" Version="6.0.0" />
</ItemGroup>
```

---

## Running Tests

```bash
# All tests
dotnet test

# Only Unit tests
dotnet test --filter "Category=Unit"

# Only Integration tests
dotnet test --filter "Category=Integration"

# Specific test class
dotnet test --filter "FullyQualifiedName~UserRepositoryTests"

# With coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## Common Mistakes to Avoid

| Mistake | Fix |
|---------|-----|
| `async void` tests | Use `async Task` |
| `.Result` on async | Use `await` |
| No section comments | Add `// Arrange`, `// Act`, `// Assert` |
| Generic test data | Use domain-relevant data |
| Multiple assertions | Split into separate tests |
| Shared state between tests | Create data in constructor/setup |
| Testing implementation details | Test public behavior only |
| Unclear test names | Use `Method_Scenario_Result` pattern |

---

## File Organization

```
Rogue.API.Tests/
├── Unit/
│   ├── RepositoryNameTests.cs
│   ├── ServiceNameTests.cs
│   └── ValidatorNameTests.cs
├── Integration/
│   ├── ControllerNameTests.cs
│   └── RepositoryNameIntegrationTests.cs
└── E2E/
    └── UserJourneyTests.cs
```

---

**Keep this handy while writing tests!**
For complete details, see `XUNIT_CODING_STANDARDS.md`
