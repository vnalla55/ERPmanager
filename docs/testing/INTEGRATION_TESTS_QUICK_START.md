# Integration Tests Quick Start Guide

**Status:** Ready to implement
**Updated:** 2025-11-18
**Time to Complete:** 10-15 minutes

---

## Installation (5 minutes)

### 1. Install NuGet Packages

In `Rogue.API.Tests/` directory:

```bash
cd Rogue.API.Tests
dotnet add package Testcontainers.MsSql --version 3.7.0
dotnet add package Testcontainers --version 3.7.0
```

Or manually edit `Rogue.API.Tests.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Testcontainers.MsSql" Version="3.7.0" />
  <PackageReference Include="Testcontainers" Version="3.7.0" />
</ItemGroup>
```

Then run:
```bash
dotnet restore
```

### 2. Copy Files (Already Done!)

Files have been created in your project:
- `Rogue.API.Tests/Fixtures/SqlServerFixture.cs` ✓
- `Rogue.API.Tests/Fixtures/SqlServerCollectionFixture.cs` ✓
- `Rogue.API.Tests/Helpers/TransactionalTestContext.cs` ✓
- `docker-compose.test.yml` ✓
- `scripts/initialize-test-db.ps1` ✓
- `scripts/initialize-test-db.sh` ✓

---

## Setup (5 minutes)

### 1. Start SQL Server Container

```bash
# From project root
docker-compose -f docker-compose.test.yml up -d

# Verify container is running
docker ps | grep solomanager-test-db

# Check logs if startup issues
docker logs solomanager-test-db
```

### 2. Initialize Database

**PowerShell (Windows):**
```powershell
.\scripts\initialize-test-db.ps1
```

**Bash (Linux/macOS):**
```bash
bash scripts/initialize-test-db.sh
```

**Expected output:**
```
✓ dotnet-ef found
✓ SQL Server is ready
✓ Database 'SoloManager_Test' ready
✓ All migrations applied successfully
✓ Database schema verified:
  - dbo schema: 368 tables
  - Scheduler schema: 11 tables
  - Total: 379 tables
✓ Test database initialization complete!
```

---

## Create Your First Integration Test

### Option 1: Simple Repository Test

Create file: `Rogue.API.Tests/Integration/UserRepositoryTests.cs`

```csharp
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.API.Tests.Fixtures;
using Rogue.API.Tests.Helpers;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    [Collection("SqlServer Collection")]
    public class UserRepositoryTests : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;

        public UserRepositoryTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task CreateUser_WithValidData_PersistsToDatabase()
        {
            // Arrange
            using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
            await testContext.BeginTransactionAsync();

            var userRepo = new UserRepo(testContext.DbContext);
            var newUser = new User
            {
                FirstName = "John",
                LastName = "Doe",
                EmailId = "john.doe@test.com",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Act
            await userRepo.InsertAsync(newUser);
            await testContext.DbContext.SaveChangesAsync();

            // Assert
            var retrievedUser = await userRepo.GetByIdAsync(newUser.UserId);
            Assert.NotNull(retrievedUser);
            Assert.Equal("John", retrievedUser.FirstName);
            Assert.Equal("john.doe@test.com", retrievedUser.EmailId);

            // Cleanup happens automatically when testContext disposes
        }

        [Fact]
        public async Task GetUserByEmail_ReturnsCorrectUser()
        {
            // Arrange
            using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
            await testContext.BeginTransactionAsync();

            var userRepo = new UserRepo(testContext.DbContext);
            var user = new User
            {
                FirstName = "Jane",
                EmailId = "jane@example.com",
                IsActive = true
            };

            await userRepo.InsertAsync(user);
            await testContext.DbContext.SaveChangesAsync();

            // Act
            var found = await testContext.DbContext.Users
                .FirstOrDefaultAsync(u => u.EmailId == "jane@example.com");

            // Assert
            Assert.NotNull(found);
            Assert.Equal("Jane", found.FirstName);
        }
    }
}
```

### Option 2: Run Existing Tests

If you have existing integration tests:

1. Add `[Collection("SqlServer Collection")]` attribute to test class
2. Add constructor injection of `SqlServerFixture`
3. Replace database initialization with fixture usage

```csharp
[Collection("SqlServer Collection")]
public class ExistingIntegrationTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fixture;

    public ExistingIntegrationTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ExistingTest()
    {
        using var dbContext = _fixture.CreateDbContext();
        // Test code using dbContext
    }
}
```

---

## Run Tests

### Run All Tests

```bash
dotnet test Rogue.API.Tests
```

### Run Integration Tests Only

```bash
dotnet test Rogue.API.Tests --filter Integration
```

### Run Specific Test File

```bash
dotnet test Rogue.API.Tests --filter "Namespace.ClassName"
```

### Run with Verbose Output

```bash
dotnet test Rogue.API.Tests --verbosity normal --logger "console;verbosity=detailed"
```

### Run with Code Coverage

```bash
dotnet test Rogue.API.Tests \
  --collect:"XPlat Code Coverage" \
  --logger "trx" \
  --results-directory ./TestResults
```

---

## Expected Behavior

### First Run (Initial Setup)
- SQL Server container starts: ~8-10 seconds
- Migrations applied: ~2-4 seconds
- Tests execute: ~1-5 seconds
- **Total:** 12-20 seconds

### Subsequent Runs
- Container already running: ~0 seconds
- Migrations already applied: ~0 seconds
- Tests execute: ~1-5 seconds
- **Total:** 1-5 seconds

### Test Output Example

```
[TEST SETUP] Step 1: Creating SQL Server container...
[TEST SETUP] Step 2: Container started, waiting for readiness...
[TEST SETUP] Step 3: Configuring DbContext with connection string...
[TEST SETUP] Step 4: Applying EF Core migrations (creates 379 tables)...
[TEST SETUP] Step 4: Migrations completed successfully
[TEST SETUP] Database initialization complete

Running: UserRepositoryTests.CreateUser_WithValidData_PersistsToDatabase
[TEST TRANSACTION] Beginning transaction...
[TEST TRANSACTION] Transaction active
[TEST TRANSACTION] Rolling back transaction...
[TEST TRANSACTION] Transaction rolled back - database unchanged
PASSED ✓

Running: UserRepositoryTests.GetUserByEmail_ReturnsCorrectUser
[TEST TRANSACTION] Beginning transaction...
[TEST TRANSACTION] Transaction active
[TEST TRANSACTION] Rolling back transaction...
[TEST TRANSACTION] Transaction rolled back - database unchanged
PASSED ✓

[TEST CLEANUP] Disposing DbContext and stopping container...
[TEST CLEANUP] Container stopped and resources cleaned up

2 test(s) passed
```

---

## Troubleshooting

### Issue: "Cannot connect to Docker daemon"

**Error:**
```
error during connect: This error may indicate the docker daemon is not running
```

**Solution:**
1. Start Docker Desktop (Windows/macOS)
2. Or start Docker daemon (Linux): `sudo systemctl start docker`
3. Verify: `docker ps`

### Issue: "Port 1433 already in use"

**Error:**
```
Error response from daemon: driver failed programming external connectivity
```

**Solution:**
```bash
# Stop existing container
docker-compose -f docker-compose.test.yml down

# Or use different port in docker-compose.test.yml
# Change: ports: - "1433:1433"
# To:     ports: - "1434:1433"

# Then restart
docker-compose -f docker-compose.test.yml up -d
```

### Issue: "Tests timeout or hang"

**Cause:** First run takes longer for container startup

**Solution:**
```bash
# Increase test timeout in xunit.runner.json
{
  "longRunningTestSeconds": 30  // Default is 10
}
```

Or use test attribute:
```csharp
[Fact(Timeout = 30000)]  // 30 second timeout
public async Task SlowTest()
{
    // test code
}
```

### Issue: "Migrations fail to apply"

**Error:**
```
Microsoft.Data.SqlClient.SqlException: Cannot open database
```

**Solution:**
1. Verify SQL Server container is running: `docker ps`
2. Check connection string in error message
3. Verify database was created: `docker-compose -f docker-compose.test.yml logs sqlserver`
4. Manually test connection:
   ```bash
   docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
     -S localhost -U sa -P "Test@1234" -Q "SELECT 1"
   ```

### Issue: "Foreign key constraint violations"

**Error:**
```
Microsoft.EntityFrameworkCore.DbUpdateException:
The INSERT, UPDATE, or DELETE statement conflicted with a FOREIGN KEY constraint
```

**Cause:** Test data missing required parent record

**Solution:** Use master data seeding in fixture:
```csharp
// In SqlServerFixture.InitializeAsync()
await MasterDataSeeder.SeedAllAsync(_dbContext);
```

---

## Best Practices

### 1. Use Collection Fixture for Container Reuse

```csharp
[Collection("SqlServer Collection")]  // Share container
public class Test1 : IClassFixture<SqlServerFixture> { }

[Collection("SqlServer Collection")]  // Same container
public class Test2 : IClassFixture<SqlServerFixture> { }

// Both classes share ONE container (faster)
```

### 2. Use Transactional Context for Cleanup

```csharp
using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
await testContext.BeginTransactionAsync();
// Automatic rollback on dispose
```

### 3. Create Fresh DbContext Per Test

```csharp
[Fact]
public async Task Test1()
{
    using var dbContext = _fixture.CreateDbContext();  // Fresh context
    // Test code
}

[Fact]
public async Task Test2()
{
    using var dbContext = _fixture.CreateDbContext();  // Fresh context
    // Test code
}
```

### 4. Name Tests Clearly

```csharp
[Fact]
public async Task CreateUser_WithValidEmail_SavesSuccessfully()  // Good
{
}

[Fact]
public async Task Test1()  // Bad - unclear what's tested
{
}
```

### 5. Arrange-Act-Assert Pattern

```csharp
[Fact]
public async Task MyTest()
{
    // Arrange - setup test data
    var user = new User { FirstName = "John" };

    // Act - perform operation
    await repo.InsertAsync(user);
    await dbContext.SaveChangesAsync();

    // Assert - verify results
    Assert.NotNull(await repo.GetByIdAsync(user.UserId));
}
```

---

## Next Steps

1. **Create test builders** (`Rogue.API.Tests/Builders/UserBuilder.cs`, etc.)
   - Makes test data creation easier
   - Handles foreign key relationships

2. **Create master data seeder** (`Rogue.API.Tests/Seeds/MasterDataSeeder.cs`)
   - Seeds required reference data
   - Uncomment in SqlServerFixture.InitializeAsync()

3. **Convert existing tests** to use fixtures
   - Add [Collection] attribute
   - Replace database initialization

4. **Add CI/CD integration** (GitHub Actions, etc.)
   - Use docker-compose.test.yml
   - Run tests on PR/push

---

## Complete File Reference

**Created Files:**
- `docs/testing/TEST_CONTAINERS_SETUP.md` - Full documentation
- `docs/testing/INTEGRATION_TESTS_QUICK_START.md` - This file
- `docker-compose.test.yml` - SQL Server container configuration
- `scripts/initialize-test-db.ps1` - PowerShell setup script
- `scripts/initialize-test-db.sh` - Bash setup script
- `Rogue.API.Tests/Fixtures/SqlServerFixture.cs` - Container management
- `Rogue.API.Tests/Fixtures/SqlServerCollectionFixture.cs` - Collection definition
- `Rogue.API.Tests/Helpers/TransactionalTestContext.cs` - Transaction management

**Files to Create Next:**
- `Rogue.API.Tests/Seeds/MasterDataSeeder.cs` - Reference data
- `Rogue.API.Tests/Builders/UserBuilder.cs` - Test data builders
- `Rogue.API.Tests/Integration/SampleTests.cs` - Example tests

---

## Additional Resources

- [Full Setup Guide](./TEST_CONTAINERS_SETUP.md)
- [Testcontainers Documentation](https://testcontainers.com/)
- [Xunit Documentation](https://xunit.net/)
- [EF Core Testing Guide](https://docs.microsoft.com/en-us/ef/core/testing/)
- [SoloManager CLAUDE.md](../../CLAUDE.md)

---

**Ready to start?** Run this command:

```bash
# Verify everything is working
dotnet test Rogue.API.Tests --filter Integration -v normal
```

If all tests pass, you're ready to write integration tests!
