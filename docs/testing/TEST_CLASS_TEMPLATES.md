# xUnit Test Class Templates for SoloManager

**Last Updated:** 2025-11-18

Use these templates as starting points for new test files. Copy and adapt to your specific needs.

---

## Template 1: Unit Test - Service/Repository Class

**File:** `Rogue.API.Tests/Unit/[ServiceName]Tests.cs`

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
    /// Unit tests for [ServiceName]
    /// Tests service logic in isolation with mocked dependencies
    /// </summary>
    [Trait("Category", "Unit")]
    public class [ServiceName]Tests
    {
        // Dependencies (typically one mock per dependency)
        private readonly Mock<IRepository> _mockRepository;
        private readonly [ServiceName] _service;

        // Constructor - runs once per test for fresh instances
        public [ServiceName]Tests()
        {
            _mockRepository = new Mock<IRepository>();
            _service = new [ServiceName](_mockRepository.Object);
        }

        #region [MethodName] Tests

        [Fact(DisplayName = "[Human-readable description of test]")]
        public async Task [MethodName]_[Scenario]_[ExpectedResult]()
        {
            // Arrange
            var input = new TestData { };

            // Act
            var result = await _service.[MethodName]Async(input);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task [MethodName]_[Scenario]_[ExpectedResult]()
        {
            // Arrange
            var input = new TestData { };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.[MethodName]Async(input));
        }

        [Theory]
        [InlineData("scenario1", true)]
        [InlineData("scenario2", false)]
        public async Task [MethodName]_VariousScenarios(string input, bool expectedResult)
        {
            // Arrange
            var testInput = input;

            // Act
            var result = await _service.[MethodName]Async(testInput);

            // Assert
            Assert.Equal(expectedResult, result);
        }

        #endregion
    }
}
```

---

## Template 2: Unit Test - Repository Pattern

**File:** `Rogue.API.Tests/Unit/[RepositoryName]Tests.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Unit tests for [RepositoryName]
    /// Tests repository methods with mocked DbContext
    /// </summary>
    [Trait("Category", "Unit")]
    public class [RepositoryName]Tests
    {
        private readonly Mock<RogueDbContext> _mockDbContext;
        private readonly [RepositoryName] _repository;

        public [RepositoryName]Tests()
        {
            _mockDbContext = new Mock<RogueDbContext>();
            _repository = new [RepositoryName](_mockDbContext.Object);
        }

        #region GetById Tests

        [Fact]
        public async Task GetByIdAsync_ReturnsEntityWhenFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            var entity = new Entity { Id = id, Name = "Test" };

            var mockDbSet = new Mock<DbSet<Entity>>();
            mockDbSet.Setup(m => m.FirstOrDefaultAsync(
                    It.IsAny<Func<Entity, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(entity);

            _mockDbContext.Setup(c => c.Entities).Returns(mockDbSet.Object);

            // Act
            var result = await _repository.GetByIdAsync(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNullWhenNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            var mockDbSet = new Mock<DbSet<Entity>>();
            mockDbSet.Setup(m => m.FirstOrDefaultAsync(
                    It.IsAny<Func<Entity, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Entity)null!);

            _mockDbContext.Setup(c => c.Entities).Returns(mockDbSet.Object);

            // Act
            var result = await _repository.GetByIdAsync(id);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region Save Tests

        [Fact]
        public async Task SaveAsync_InsertsNewEntity()
        {
            // Arrange
            var newEntity = new Entity { Name = "New", IsActive = true };

            _mockDbContext.Setup(c => c.Entities.Add(It.IsAny<Entity>()))
                .Callback<Entity>(e => newEntity.Id = Guid.NewGuid());

            _mockDbContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _repository.SaveAsync(newEntity);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
        }

        [Fact]
        public async Task SaveAsync_ThrowsArgumentNullException_WhenEntityIsNull()
        {
            // Arrange & Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _repository.SaveAsync(null!));
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task DeleteAsync_MarksAsInactive()
        {
            // Arrange
            var id = Guid.NewGuid();
            var entity = new Entity { Id = id, IsActive = true };

            var mockDbSet = new Mock<DbSet<Entity>>();
            mockDbSet.Setup(m => m.FirstOrDefaultAsync(
                    It.IsAny<Func<Entity, bool>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(entity);

            _mockDbContext.Setup(c => c.Entities).Returns(mockDbSet.Object);
            _mockDbContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            await _repository.DeleteAsync(id);

            // Assert
            Assert.False(entity.IsActive);
        }

        #endregion
    }
}
```

---

## Template 3: Integration Test - API Controller

**File:** `Rogue.API.Tests/Integration/[ControllerName]ControllerTests.cs`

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
    /// Integration tests for [ControllerName]Controller
    /// Tests full HTTP pipeline with real database and middleware
    /// </summary>
    [Trait("Category", "Integration")]
    public class [ControllerName]ControllerTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;
        private readonly HttpClient _client;

        public [ControllerName]ControllerTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        #region GET Tests

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkResultWithEntity()
        {
            // Arrange
            var entityId = "valid-id";

            // Act
            var response = await _client.GetAsync($"/api/[entity]/{entityId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var jsonElement = JsonSerializer.Deserialize<JsonElement>(content);
            Assert.True(jsonElement.TryGetProperty("data", out _));
        }

        [Fact]
        public async Task GetById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = "invalid-id";

            // Act
            var response = await _client.GetAsync($"/api/[entity]/{invalidId}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        #endregion

        #region POST Tests

        [Fact]
        public async Task Post_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var createRequest = new
            {
                Name = "Test Entity",
                Description = "Test Description"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(createRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/[entity]", content);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            var jsonElement = JsonSerializer.Deserialize<JsonElement>(responseContent);
            Assert.True(jsonElement.TryGetProperty("data", out var data));
        }

        [Fact]
        public async Task Post_WithInvalidData_ReturnsBadRequest()
        {
            // Arrange
            var invalidRequest = new { };

            var content = new StringContent(
                JsonSerializer.Serialize(invalidRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/[entity]", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion

        #region PUT Tests

        [Fact]
        public async Task Put_WithValidData_ReturnsOkResult()
        {
            // Arrange
            var entityId = "valid-id";
            var updateRequest = new
            {
                Name = "Updated Name",
                Description = "Updated Description"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(updateRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PutAsync($"/api/[entity]/{entityId}", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        #endregion

        #region DELETE Tests

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var entityId = "valid-id";

            // Act
            var response = await _client.DeleteAsync($"/api/[entity]/{entityId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        #endregion
    }
}
```

---

## Template 4: Integration Test - Database

**File:** `Rogue.API.Tests/Integration/[RepositoryName]IntegrationTests.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for [RepositoryName]
    /// Tests against in-memory or real database
    /// </summary>
    [Trait("Category", "Integration")]
    public class [RepositoryName]IntegrationTests : IAsyncLifetime
    {
        private RogueDbContext _dbContext = null!;
        private [RepositoryName] _repository = null!;

        // Setup - runs before each test
        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new RogueDbContext(options);
            _repository = new [RepositoryName](_dbContext);

            // Ensure database is created
            await _dbContext.Database.EnsureCreatedAsync();

            // Seed initial data if needed
            await SeedDataAsync();
        }

        // Cleanup - runs after each test
        public async Task DisposeAsync()
        {
            await _dbContext.Database.EnsureDeletedAsync();
            _dbContext.Dispose();
        }

        #region Save Tests

        [Fact]
        public async Task SaveAsync_InsertsNewEntity()
        {
            // Arrange
            var newEntity = new Entity
            {
                Id = Guid.NewGuid(),
                Name = "Test Entity",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Act
            _dbContext.Entities.Add(newEntity);
            await _dbContext.SaveChangesAsync();

            // Assert
            var savedEntity = await _repository.GetByIdAsync(newEntity.Id);
            Assert.NotNull(savedEntity);
            Assert.Equal("Test Entity", savedEntity.Name);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task UpdateAsync_UpdatesExistingEntity()
        {
            // Arrange
            var originalEntity = new Entity
            {
                Id = Guid.NewGuid(),
                Name = "Original Name",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _dbContext.Entities.Add(originalEntity);
            await _dbContext.SaveChangesAsync();

            // Act
            originalEntity.Name = "Updated Name";
            _dbContext.Entities.Update(originalEntity);
            await _dbContext.SaveChangesAsync();

            // Assert
            var updatedEntity = await _repository.GetByIdAsync(originalEntity.Id);
            Assert.Equal("Updated Name", updatedEntity!.Name);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task DeleteAsync_SoftDeletesEntity()
        {
            // Arrange
            var entityToDelete = new Entity
            {
                Id = Guid.NewGuid(),
                Name = "Delete Me",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _dbContext.Entities.Add(entityToDelete);
            await _dbContext.SaveChangesAsync();

            // Act
            entityToDelete.IsActive = false;
            _dbContext.Entities.Update(entityToDelete);
            await _dbContext.SaveChangesAsync();

            // Assert
            var deletedEntity = await _dbContext.Entities.FindAsync(entityToDelete.Id);
            Assert.NotNull(deletedEntity);
            Assert.False(deletedEntity.IsActive);
        }

        #endregion

        #region Query Tests

        [Fact]
        public async Task GetAllActiveAsync_ReturnsOnlyActiveEntities()
        {
            // Arrange
            var activeEntity = new Entity { Id = Guid.NewGuid(), Name = "Active", IsActive = true, CreatedDate = DateTime.Now };
            var inactiveEntity = new Entity { Id = Guid.NewGuid(), Name = "Inactive", IsActive = false, CreatedDate = DateTime.Now };

            _dbContext.Entities.AddRange(activeEntity, inactiveEntity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _dbContext.Entities
                .Where(e => e.IsActive)
                .ToListAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Active", result[0].Name);
        }

        #endregion

        #region Database Tests

        [Fact]
        public async Task Database_CanConnect_ReturnsTrue()
        {
            // Act
            var canConnect = await _dbContext.Database.CanConnectAsync();

            // Assert
            Assert.True(canConnect);
        }

        #endregion

        #region Helper Methods

        private async Task SeedDataAsync()
        {
            // Add any seed data needed for tests
            var seedEntity = new Entity
            {
                Id = Guid.NewGuid(),
                Name = "Seed Entity",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _dbContext.Entities.Add(seedEntity);
            await _dbContext.SaveChangesAsync();
        }

        #endregion
    }
}
```

---

## Template 5: Parameterized Test - Theory Pattern

**File:** `Rogue.API.Tests/Unit/[ValidatorName]Tests.cs`

```csharp
using System;
using System.Collections.Generic;
using Rogue.API.Validators;
using Xunit;

namespace Rogue.API.Tests.Unit
{
    /// <summary>
    /// Parameterized tests for [ValidatorName]
    /// Demonstrates Theory with InlineData and MemberData
    /// </summary>
    [Trait("Category", "Unit")]
    public class [ValidatorName]Tests
    {
        private readonly [ValidatorName] _validator;

        public [ValidatorName]Tests()
        {
            _validator = new [ValidatorName]();
        }

        #region Validation Tests - InlineData Pattern

        [Theory(DisplayName = "Valid inputs should pass validation")]
        [InlineData("valid1")]
        [InlineData("valid2")]
        [InlineData("valid3")]
        public void Validate_ValidInputs_ReturnsTrue(string input)
        {
            // Act
            var result = _validator.Validate(input);

            // Assert
            Assert.True(result, $"Input '{input}' should be valid");
        }

        [Theory(DisplayName = "Invalid inputs should fail validation")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Validate_InvalidInputs_ReturnsFalse(string input)
        {
            // Act
            var result = _validator.Validate(input);

            // Assert
            Assert.False(result, $"Input '{input}' should be invalid");
        }

        #endregion

        #region Validation Tests - MemberData Pattern

        [Theory]
        [MemberData(nameof(ValidTestData))]
        public void Validate_WithMemberData_Valid(string input, string description)
        {
            // Act
            var result = _validator.Validate(input);

            // Assert
            Assert.True(result, description);
        }

        [Theory]
        [MemberData(nameof(InvalidTestData))]
        public void Validate_WithMemberData_Invalid(string input, string description)
        {
            // Act
            var result = _validator.Validate(input);

            // Assert
            Assert.False(result, description);
        }

        #endregion

        #region Test Data

        public static TheoryData<string, string> ValidTestData =>
            new()
            {
                { "valid-input-1", "Standard valid input" },
                { "UPPERCASE", "Uppercase input" },
                { "mixed-Case_123", "Mixed case with numbers" }
            };

        public static TheoryData<string, string> InvalidTestData =>
            new()
            {
                { "", "Empty string" },
                { "   ", "Whitespace only" },
                { "!invalid", "Invalid characters" }
            };

        #endregion
    }
}
```

---

## Template 6: Fixture Pattern - Shared Setup

**File:** `Rogue.API.Tests/Fixtures/DatabaseFixture.cs`

```csharp
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Fixture for database setup and teardown
    /// Used by: IClassFixture<DatabaseFixture>
    /// </summary>
    public class DatabaseFixture : IAsyncLifetime
    {
        public RogueDbContext DbContext { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            DbContext = new RogueDbContext(options);
            await DbContext.Database.EnsureCreatedAsync();
            await SeedDataAsync();
        }

        public async Task DisposeAsync()
        {
            await DbContext.Database.EnsureDeletedAsync();
            DbContext.Dispose();
        }

        private async Task SeedDataAsync()
        {
            // Add seed data here
            var user = new User
            {
                Id = Guid.NewGuid(),
                EmailId = "seed@example.com",
                FirstName = "Seed",
                LastName = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();
        }
    }
}
```

**Usage:**

```csharp
[Trait("Category", "Integration")]
public class MyTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public MyTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Test_UsesSharedDatabase()
    {
        var users = await _fixture.DbContext.Users.ToListAsync();
        Assert.NotEmpty(users);
    }
}
```

---

## Tips for Using These Templates

1. **Copy the entire template** to a new file
2. **Replace `[PlaceholderName]`** with actual class names
3. **Adjust namespaces** to match your project structure
4. **Remove sections** you don't need
5. **Keep the region structure** for organization
6. **Follow naming conventions** from `XUNIT_CODING_STANDARDS.md`

---

**For complete guidelines, see:** `XUNIT_CODING_STANDARDS.md`
**For quick reference:** `XUNIT_QUICK_REFERENCE.md`
