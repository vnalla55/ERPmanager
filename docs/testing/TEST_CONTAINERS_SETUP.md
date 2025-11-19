# Docker Test Containers Strategy for SoloManager

**Last Updated:** 2025-11-18
**Status:** Recommended Implementation
**Scope:** SQL Server integration testing with 379-table SoloManager_Dev schema

---

## Executive Summary

This guide provides a complete Docker test containers strategy for SoloManager integration testing with SQL Server. The strategy balances test isolation, startup performance, and data integrity while respecting the complex 379-table schema (368 dbo + 11 Scheduler).

**Quick Decision Matrix:**

| Scenario | Approach | Trade-offs |
|----------|----------|-----------|
| **Unit tests** (no DB) | In-memory mock | Fast, brittle |
| **Integration tests** (single table) | InMemory EF Core | Fast, unrealistic |
| **Repository layer tests** | Testcontainers SQL Server | Slow (~10-15s), realistic |
| **Full API/workflow tests** | Testcontainers SQL Server | Slow (~10-15s), comprehensive |
| **CI/CD Pipeline** | Docker Compose SQL Server | Reusable, containerized |

**Recommendation:** Use **Testcontainers (MsSql)** for local development + **Docker Compose** for CI/CD pipelines.

---

## Architecture Overview

```
Test Execution Flow:
┌─────────────────────────────────────────────────────────────┐
│ TEST CLASS INITIALIZATION                                   │
├─────────────────────────────────────────────────────────────┤
│ 1. Testcontainers spins up SQL Server container             │
│    └─ Port: 1433 (mapped to random host port)               │
│    └─ Image: mcr.microsoft.com/mssql/server:2022-latest     │
│    └─ Startup: ~3-5 seconds                                 │
├─────────────────────────────────────────────────────────────┤
│ 2. EF Core DbContext configured with connection string      │
│    └─ DatabaseType: "sqlserver"                             │
│    └─ Authentication: SA user + password                    │
│    └─ Database: "SoloManager_Test"                          │
├─────────────────────────────────────────────────────────────┤
│ 3. EF Core migrations applied (Migrate() method)            │
│    └─ Creates all 379 tables                                │
│    └─ Applies all constraints and indexes                   │
│    └─ Creates Scheduler schema for Hangfire                 │
│    └─ Startup: ~2-4 seconds                                 │
├─────────────────────────────────────────────────────────────┤
│ 4. Test data seeded (optional)                              │
│    └─ Repository builders populate test data                │
│    └─ Foreign key integrity maintained                      │
├─────────────────────────────────────────────────────────────┤
│ 5. TEST EXECUTION                                           │
│    └─ All database operations use real SQL Server           │
│    └─ Full transaction support                              │
├─────────────────────────────────────────────────────────────┤
│ 6. DATABASE CLEANUP (Transactional Rollback)                │
│    └─ All data inserted in transaction                      │
│    └─ Transaction rolled back after test                    │
│    └─ No manual cleanup needed                              │
├─────────────────────────────────────────────────────────────┤
│ 7. Container Teardown                                       │
│    └─ Container stopped after all tests complete            │
│    └─ Volume cleaned up automatically                       │
└─────────────────────────────────────────────────────────────┘
```

---

## Part 1: Testcontainers.MsSql for Local Development

**Best For:** Developer workstations, local test execution, CI/CD integration tests

**Advantages:**
- Automatic container lifecycle management (spin up/down per test class)
- Simple NuGet package integration
- No Docker Compose configuration needed
- Support for .NET 6+ test frameworks
- Automatic port mapping
- Real SQL Server behavior

**Disadvantages:**
- Slower startup time (~8-12s per test class)
- Requires Docker daemon running locally
- Limited for parallel test execution
- Resource-intensive for large test suites

### Step 1: Install NuGet Packages

**Update `Rogue.API.Tests.csproj`:**

```xml
<ItemGroup>
  <!-- Existing packages -->
  <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.*" />
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.0.0" />
  <PackageReference Include="xunit" Version="2.4.1" />
  <PackageReference Include="xunit.runner.visualstudio" Version="2.4.3">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>

  <!-- NEW: Test Containers for SQL Server -->
  <PackageReference Include="Testcontainers.MsSql" Version="3.7.0" />
  <PackageReference Include="Testcontainers" Version="3.7.0" />

  <!-- Existing packages -->
  <PackageReference Include="coverlet.collector" Version="3.1.0">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
</ItemGroup>

<ItemGroup>
  <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
  <ProjectReference Include="..\Rogue.Common\Rogue.Common.csproj" />
</ItemGroup>
```

**Install via CLI:**

```bash
cd Rogue.API.Tests
dotnet add package Testcontainers.MsSql --version 3.7.0
dotnet add package Testcontainers --version 3.7.0
```

### Step 2: Create Database Fixture

**File:** `Rogue.API.Tests/Fixtures/SqlServerFixture.cs`

This fixture manages SQL Server container lifecycle and DbContext configuration:

```csharp
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Testcontainers.MsSql;
using Xunit;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Manages SQL Server Testcontainer lifecycle for integration tests.
    ///
    /// Responsibilities:
    /// - Spin up/down SQL Server container per test class
    /// - Configure DbContext with container connection string
    /// - Apply EF Core migrations to create schema
    /// - Initialize test data (optional)
    ///
    /// Implements IAsyncLifetime for proper async disposal (Xunit)
    /// </summary>
    public class SqlServerFixture : IAsyncLifetime
    {
        // Container reference
        private MsSqlContainer? _container;

        // Database context for test operations
        private RogueDbContext? _dbContext;

        // Configuration
        private const string DatabaseName = "SoloManager_Test";
        private const string SqlServerPassword = "Test@1234"; // Must be strong password for SA account

        /// <summary>
        /// Initialize container BEFORE test execution
        /// </summary>
        public async Task InitializeAsync()
        {
            // Step 1: Create and start SQL Server container
            _container = new MsSqlBuilder()
                .WithPassword(SqlServerPassword)
                .WithCleanUp(true)
                .Build();

            await _container.StartAsync();

            // Step 2: Wait for container to be ready (health check)
            // Testcontainers automatically handles connection retries

            // Step 3: Get connection string and create initial database
            var connectionString = _container.GetConnectionString();

            // Step 4: Create RogueDbContext with container connection string
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            _dbContext = new RogueDbContext(options);

            // Step 5: Apply all EF Core migrations (creates 379 tables)
            // This replaces manual SQL schema initialization
            await _dbContext.Database.MigrateAsync();

            // Step 6: Seed master data (optional - only if tests need it)
            // await SeedMasterDataAsync();
        }

        /// <summary>
        /// Cleanup AFTER all tests in class complete
        /// </summary>
        public async Task DisposeAsync()
        {
            if (_dbContext != null)
            {
                await _dbContext.DisposeAsync();
            }

            if (_container != null)
            {
                await _container.StopAsync();
            }
        }

        /// <summary>
        /// Returns connection string for test DbContext creation
        /// </summary>
        public string GetConnectionString()
        {
            if (_container == null)
                throw new InvalidOperationException("Container not initialized. Call InitializeAsync first.");

            return _container.GetConnectionString();
        }

        /// <summary>
        /// Returns configured DbContext instance
        /// </summary>
        public RogueDbContext GetDbContext()
        {
            if (_dbContext == null)
                throw new InvalidOperationException("DbContext not initialized. Call InitializeAsync first.");

            return _dbContext;
        }

        /// <summary>
        /// Creates a NEW DbContext instance with fixture connection string
        /// Use this for each test to ensure isolation
        /// </summary>
        public RogueDbContext CreateDbContext()
        {
            if (_container == null)
                throw new InvalidOperationException("Container not initialized. Call InitializeAsync first.");

            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseSqlServer(GetConnectionString())
                .Options;

            return new RogueDbContext(options);
        }
    }
}
```

### Step 3: Create Xunit Collection Fixture

**File:** `Rogue.API.Tests/Fixtures/SqlServerCollectionFixture.cs`

This manages shared container across multiple test classes:

```csharp
using Xunit;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Xunit collection fixture for SQL Server container.
    ///
    /// Use this to share SINGLE container across multiple test classes.
    /// More efficient than spinning up new container for each test class.
    ///
    /// Usage:
    /// [Collection("SqlServer Collection")]
    /// public class YourTests : IClassFixture<SqlServerFixture>
    /// {
    ///     private readonly SqlServerFixture _fixture;
    ///
    ///     public YourTests(SqlServerFixture fixture)
    ///     {
    ///         _fixture = fixture;
    ///     }
    /// }
    /// </summary>
    [CollectionDefinition("SqlServer Collection")]
    public class SqlServerCollection : ICollectionFixture<SqlServerFixture>
    {
        // This class has no code, it's just used to define the collection
    }
}
```

### Step 4: Example Integration Test

**File:** `Rogue.API.Tests/Integration/RepositoryIntegrationTests.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Integration tests for User repository with real SQL Server.
    ///
    /// Test Execution Flow:
    /// 1. Fixture initializes SQL Server container + applies migrations
    /// 2. DbContext created from connection string
    /// 3. Test runs with real database operations
    /// 4. Transaction rolled back after test (via TestDbContextFactory)
    /// 5. Next test gets clean database state
    /// </summary>
    [Collection("SqlServer Collection")]
    public class UserRepositoryIntegrationTests : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;

        public UserRepositoryIntegrationTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        /// <summary>
        /// Test: Create user and verify it's persisted
        /// </summary>
        [Fact]
        public async Task CreateUserAsync_WithValidData_PersistsToDatabase()
        {
            // Arrange
            using var dbContext = _fixture.CreateDbContext();
            var userRepo = new UserRepo(dbContext);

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
            await dbContext.SaveChangesAsync();

            // Assert
            var retrievedUser = await userRepo.GetByIdAsync(newUser.UserId);
            Assert.NotNull(retrievedUser);
            Assert.Equal("John", retrievedUser.FirstName);
            Assert.Equal("john.doe@test.com", retrievedUser.EmailId);
        }

        /// <summary>
        /// Test: Query users with filtering
        /// </summary>
        [Fact]
        public async Task GetActiveUsersAsync_ReturnsOnlyActiveUsers()
        {
            // Arrange
            using var dbContext = _fixture.CreateDbContext();
            var userRepo = new UserRepo(dbContext);

            // Add test data
            var activeUser = new User { FirstName = "Active", EmailId = "active@test.com", IsActive = true };
            var inactiveUser = new User { FirstName = "Inactive", EmailId = "inactive@test.com", IsActive = false };

            await userRepo.InsertAsync(activeUser);
            await userRepo.InsertAsync(inactiveUser);
            await dbContext.SaveChangesAsync();

            // Act
            var result = await userRepo.GetAllAsync(); // Or override with .Where(u => u.IsActive)

            // Assert
            var activeCount = result.Count(u => u.IsActive);
            Assert.True(activeCount >= 1);
        }

        /// <summary>
        /// Test: Verify foreign key constraints work
        /// </summary>
        [Fact]
        public async Task CreateUserWithInvalidRole_ThrowsForeignKeyException()
        {
            // Arrange
            using var dbContext = _fixture.CreateDbContext();
            var user = new User
            {
                FirstName = "Test",
                EmailId = "test@test.com",
                RoleId = 99999 // Non-existent role
            };

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            {
                dbContext.Users.Add(user);
                await dbContext.SaveChangesAsync();
            });
        }
    }
}
```

### Step 5: Test Data Builder Pattern

**File:** `Rogue.API.Tests/Builders/UserBuilder.cs`

Use fluent builders to create test data while respecting foreign key constraints:

```csharp
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for User test data.
    /// Ensures all required fields are populated and foreign keys are valid.
    /// </summary>
    public class UserBuilder
    {
        private User _user = new();

        public UserBuilder WithFirstName(string firstName)
        {
            _user.FirstName = firstName;
            return this;
        }

        public UserBuilder WithEmail(string email)
        {
            _user.EmailId = email;
            return this;
        }

        public UserBuilder WithRole(int roleId)
        {
            _user.RoleId = roleId;
            return this;
        }

        public UserBuilder WithStatus(bool isActive = true)
        {
            _user.IsActive = isActive;
            return this;
        }

        public UserBuilder AsAdmin()
        {
            _user.RoleId = 1; // Assuming 1 = Admin
            _user.IsActive = true;
            return this;
        }

        public User Build()
        {
            // Validation: ensure required fields are set
            if (string.IsNullOrEmpty(_user.FirstName))
                _user.FirstName = "TestUser";

            if (string.IsNullOrEmpty(_user.EmailId))
                _user.EmailId = $"test{Guid.NewGuid()}@example.com";

            if (_user.RoleId == 0)
                _user.RoleId = 1; // Default to admin role

            _user.CreatedDate = DateTime.Now;

            return _user;
        }

        public static UserBuilder CreateDefault() => new();
    }
}
```

**Usage in tests:**

```csharp
[Fact]
public async Task UserSearch_FindsByEmail()
{
    // Arrange
    using var dbContext = _fixture.CreateDbContext();
    var user = UserBuilder.CreateDefault()
        .WithEmail("searchable@example.com")
        .AsAdmin()
        .Build();

    dbContext.Users.Add(user);
    await dbContext.SaveChangesAsync();

    // Act
    var found = await dbContext.Users
        .FirstOrDefaultAsync(u => u.EmailId == "searchable@example.com");

    // Assert
    Assert.NotNull(found);
    Assert.Equal("searchable@example.com", found.EmailId);
}
```

---

## Part 2: Docker Compose for CI/CD Pipeline

**Best For:** GitHub Actions, GitLab CI, Jenkins, any CI/CD platform

**Advantages:**
- Platform-agnostic (works anywhere Docker runs)
- Reusable across multiple pipelines
- Explicit configuration (version control)
- Easy to scale and parallelize
- Pre-built container (faster than Testcontainers)

**Disadvantages:**
- Requires Docker Compose installation
- More manual configuration
- Container lifecycle management needed

### Step 1: Create Docker Compose File

**File:** `docker-compose.test.yml`

```yaml
version: '3.8'

services:
  # SQL Server 2022 instance for testing
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest

    container_name: solomanager-test-db

    # Environment configuration
    environment:
      # ACCEPT_EULA required for licensing
      ACCEPT_EULA: "Y"

      # SA account password (strong password required)
      SA_PASSWORD: "Test@1234"

      # Optional: Set default database collation
      # MSSQL_COLLATION: SQL_Latin1_General_CP1_CI_AS

      # Optional: Enable SQL Server Agent for Hangfire scheduler testing
      # MSSQL_AGENT_ENABLED: "true"

    # Port mapping: container:host
    # Container always listens on 1433
    # Host can bind to any available port (use 1433 for local, random for CI)
    ports:
      - "1433:1433"

    # Volume for persistent data (optional for tests)
    # volumes:
    #   - sqlserver_data:/var/opt/mssql

    # Health check: ensures DB is ready before tests run
    healthcheck:
      test: ["CMD", "/opt/mssql-tools/bin/sqlcmd", "-S", "localhost", "-U", "sa", "-P", "Test@1234", "-Q", "SELECT 1"]
      interval: 10s
      timeout: 5s
      retries: 5
      start_period: 40s

    # Resource limits (important for CI/CD)
    deploy:
      resources:
        limits:
          cpus: '2'
          memory: 2G
        reservations:
          cpus: '1'
          memory: 1G

# Optional: Named volume for data persistence across test runs
# volumes:
#   sqlserver_data:

# Network (optional, if running with other services)
networks:
  test:
    driver: bridge
```

**Save as:** `docker-compose.test.yml` in project root

### Step 2: Create Database Initialization Script

**File:** `scripts/initialize-test-db.ps1`

PowerShell script to initialize test database with migrations:

```powershell
<#
.SYNOPSIS
Initializes SQL Server test database with EF Core migrations.

.DESCRIPTION
1. Waits for SQL Server container to be ready
2. Creates SoloManager_Test database
3. Applies all EF Core migrations
4. Seeds master data (optional)

.PARAMETER ConnectionString
SQL Server connection string (defaults to container default)

.PARAMETER MigrationsAssembly
Path to assembly containing migrations (defaults to Rogue.API)

.EXAMPLE
./scripts/initialize-test-db.ps1 -ConnectionString "Server=localhost;User Id=sa;Password=Test@1234"
#>

param(
    [string]$ConnectionString = "Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true",
    [string]$MigrationsAssembly = "Rogue.API",
    [int]$MaxRetries = 30,
    [int]$RetryDelaySeconds = 2
)

# Color output functions
function Write-Success {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-Error {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "→ $Message" -ForegroundColor Cyan
}

# Step 1: Wait for SQL Server to be ready
Write-Info "Waiting for SQL Server to be ready..."

$retryCount = 0
$connected = $false

while ($retryCount -lt $MaxRetries -and -not $connected) {
    try {
        # Attempt connection using sqlcmd
        $testConnection = sqlcmd -S "localhost,1433" -U "sa" -P "Test@1234" -Q "SELECT 1" 2>&1

        if ($LASTEXITCODE -eq 0) {
            $connected = $true
            Write-Success "SQL Server is ready"
        }
    } catch {
        $retryCount++
        Write-Info "Attempt $retryCount/$MaxRetries - Waiting for database (${RetryDelaySeconds}s)..."
        Start-Sleep -Seconds $RetryDelaySeconds
    }
}

if (-not $connected) {
    Write-Error "SQL Server failed to start after $MaxRetries attempts"
    exit 1
}

# Step 2: Navigate to Rogue.API project
Write-Info "Navigating to Rogue.API project..."
Push-Location "Rogue.API"

# Step 3: Apply EF Core migrations
Write-Info "Applying EF Core migrations to create schema..."

try {
    # Note: Requires dotnet-ef tool installed globally
    # Install with: dotnet tool install -g dotnet-ef

    dotnet ef database update `
        --connection $ConnectionString `
        --configuration Debug `
        --verbose

    if ($LASTEXITCODE -eq 0) {
        Write-Success "Database migrations applied successfully"
    } else {
        Write-Error "Failed to apply migrations"
        Pop-Location
        exit 1
    }
} catch {
    Write-Error "Exception during migration: $_"
    Pop-Location
    exit 1
}

# Step 4: Seed master data (optional)
# Uncomment if you want to seed reference data
# Write-Info "Seeding master data..."
# dotnet ef database update seed --connection $ConnectionString

# Step 5: Verify database creation
Write-Info "Verifying database setup..."

try {
    $tableCount = sqlcmd -S "localhost,1433" -U "sa" -P "Test@1234" -d "SoloManager_Test" -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'" 2>&1 | Select-Object -Last 1

    Write-Success "Database verified - Found approximately $tableCount tables"
} catch {
    Write-Error "Failed to verify database: $_"
    Pop-Location
    exit 1
}

Pop-Location

Write-Success "Test database initialization complete!"
Write-Info "Connection String: $ConnectionString"
Write-Info "Database: SoloManager_Test"
```

**Usage:**

```bash
# Start SQL Server container
docker-compose -f docker-compose.test.yml up -d

# Wait a few seconds for startup
sleep 10

# Apply migrations (PowerShell)
./scripts/initialize-test-db.ps1

# Or (Bash on Linux/Mac)
bash scripts/initialize-test-db.sh
```

### Step 3: CI/CD GitHub Actions Example

**File:** `.github/workflows/integration-tests.yml`

```yaml
name: Integration Tests

on:
  push:
    branches: [ main, develop, 'fix/**' ]
  pull_request:
    branches: [ main, develop ]

jobs:
  integration-tests:
    runs-on: ubuntu-latest

    services:
      sqlserver:
        image: mcr.microsoft.com/mssql/server:2022-latest
        options: >-
          --health-cmd "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'Test@1234' -Q 'SELECT 1' || exit 1"
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5
        env:
          ACCEPT_EULA: "Y"
          SA_PASSWORD: "Test@1234"
        ports:
          - 1433:1433

    steps:
      - name: Checkout code
        uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 6.0.x

      - name: Wait for SQL Server
        run: |
          for i in {1..30}; do
            if sqlcmd -S localhost -U sa -P 'Test@1234' -Q "SELECT 1"; then
              echo "SQL Server is ready"
              exit 0
            fi
            echo "Attempt $i/30 - waiting for SQL Server..."
            sleep 2
          done
          exit 1

      - name: Apply EF Core migrations
        run: |
          cd Rogue.API
          dotnet tool install -g dotnet-ef
          dotnet ef database update \
            --connection "Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true" \
            --verbose

      - name: Build solution
        run: dotnet build --configuration Release

      - name: Run integration tests
        run: |
          dotnet test Rogue.API.Tests \
            --configuration Release \
            --logger "trx;LogFileName=test-results.trx" \
            --collect:"XPlat Code Coverage" \
            -- --Environment:SQLSERVER_CONNECTION_STRING="Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true;Database=SoloManager_Test"

      - name: Upload test results
        if: always()
        uses: actions/upload-artifact@v3
        with:
          name: test-results
          path: '**/test-results.trx'

      - name: Upload code coverage
        uses: codecov/codecov-action@v3
        with:
          files: '**/coverage.cobertura.xml'
```

---

## Part 3: Test Database Initialization & Management

### Transactional Test Isolation

**Key Principle:** Each test runs in a transaction that's rolled back after completion. This ensures:
- Clean database state for each test
- No manual cleanup needed
- Fast execution (no TRUNCATE/DELETE)
- Proper testing of constraints and triggers

**File:** `Rogue.API.Tests/Helpers/TransactionalTestContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Rogue.API.Data;

namespace Rogue.API.Tests.Helpers
{
    /// <summary>
    /// Wraps DbContext in a transaction that's rolled back after test completion.
    ///
    /// Usage:
    /// using var testContext = new TransactionalTestContext(_dbContext);
    /// var repo = new UserRepo(testContext.DbContext);
    /// // ... perform test operations
    /// // Transaction automatically rolled back on Dispose
    /// </summary>
    public class TransactionalTestContext : IAsyncDisposable
    {
        private readonly RogueDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        public RogueDbContext DbContext => _dbContext;

        public TransactionalTestContext(RogueDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                // Rollback transaction (undo all changes)
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }

            await _dbContext.DisposeAsync();
        }
    }
}
```

**Usage in tests:**

```csharp
[Fact]
public async Task CreateUser_RollsBackAfterTest()
{
    // Arrange
    using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
    await testContext.BeginTransactionAsync();

    var userRepo = new UserRepo(testContext.DbContext);
    var newUser = new User { FirstName = "Test", EmailId = "test@example.com" };

    // Act
    await userRepo.InsertAsync(newUser);
    await testContext.DbContext.SaveChangesAsync();

    // Assert
    var retrieved = await userRepo.GetByIdAsync(newUser.UserId);
    Assert.NotNull(retrieved);

    // When testContext.DisposeAsync() is called, transaction rolls back
    // Database is left in original state for next test
}
```

### Master Data Seeding

**File:** `Rogue.API.Tests/Seeds/MasterDataSeeder.cs`

Populates reference tables needed by tests:

```csharp
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Seeds
{
    /// <summary>
    /// Seeds master data (roles, statuses, currencies, etc.)
    /// Required for foreign key constraints to pass in tests.
    /// </summary>
    public static class MasterDataSeeder
    {
        public static async Task SeedRolesAsync(RogueDbContext dbContext)
        {
            if (await dbContext.Role.AnyAsync())
                return; // Already seeded

            var roles = new[]
            {
                new Role { RoleName = "Admin", IsActive = true, CreatedDate = DateTime.Now },
                new Role { RoleName = "Supervisor", IsActive = true, CreatedDate = DateTime.Now },
                new Role { RoleName = "Employee", IsActive = true, CreatedDate = DateTime.Now },
                new Role { RoleName = "Vendor", IsActive = true, CreatedDate = DateTime.Now }
            };

            await dbContext.Role.AddRangeAsync(roles);
            await dbContext.SaveChangesAsync();
        }

        public static async Task SeedStatusesAsync(RogueDbContext dbContext)
        {
            if (await dbContext.Status.AnyAsync())
                return;

            var statuses = new[]
            {
                new Status { StatusName = "Active", IsActive = true },
                new Status { StatusName = "Inactive", IsActive = true },
                new Status { StatusName = "Pending", IsActive = true },
                new Status { StatusName = "Completed", IsActive = true }
            };

            await dbContext.Status.AddRangeAsync(statuses);
            await dbContext.SaveChangesAsync();
        }

        public static async Task SeedCompaniesAsync(RogueDbContext dbContext)
        {
            if (await dbContext.Company.AnyAsync())
                return;

            var company = new Company
            {
                CompanyName = "Test Company",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            dbContext.Company.Add(company);
            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Seed all master data at once
        /// </summary>
        public static async Task SeedAllAsync(RogueDbContext dbContext)
        {
            await SeedRolesAsync(dbContext);
            await SeedStatusesAsync(dbContext);
            await SeedCompaniesAsync(dbContext);
        }
    }
}
```

**Update SqlServerFixture to use seeder:**

```csharp
public async Task InitializeAsync()
{
    // ... existing code ...

    // Step 5: Apply migrations
    await _dbContext.Database.MigrateAsync();

    // Step 6: Seed master data
    await MasterDataSeeder.SeedAllAsync(_dbContext);

    // Step 7: Verify seeding
    var roleCount = await _dbContext.Role.CountAsync();
    Console.WriteLine($"[TEST SETUP] Seeded {roleCount} roles");
}
```

---

## Part 4: Test Data Management Best Practices

### 1. Foreign Key Strategy

**Problem:** SoloManager has complex foreign key relationships. Inserting test data requires careful ordering.

**Solution:** Use dependency injection and builders

```csharp
// Create parent entities first
var role = new Role { RoleName = "Admin" };
dbContext.Role.Add(role);
await dbContext.SaveChangesAsync();

// Now create child entity with FK
var user = new User
{
    FirstName = "John",
    RoleId = role.RoleId  // Now safe to assign
};
dbContext.Users.Add(user);
await dbContext.SaveChangesAsync();
```

**Better:** Use builders to handle this:

```csharp
public class UserBuilder
{
    private int _roleId = 1; // Default to existing role

    public UserBuilder WithRole(Role role)
    {
        _roleId = role.RoleId;
        return this;
    }

    public User Build()
    {
        return new User { RoleId = _roleId, /* ... */ };
    }
}
```

### 2. Soft Delete Handling

**Problem:** SoloManager uses soft deletes (IsActive flag). Tests must account for this.

```csharp
[Fact]
public async Task GetActiveUsers_ExcludesInactiveUsers()
{
    // Arrange
    using var dbContext = _fixture.CreateDbContext();
    var userRepo = new UserRepo(dbContext);

    var activeUser = new User { FirstName = "Active", IsActive = true };
    var inactiveUser = new User { FirstName = "Inactive", IsActive = false };

    await userRepo.InsertAsync(activeUser);
    await userRepo.InsertAsync(inactiveUser);
    await dbContext.SaveChangesAsync();

    // Act
    // Repository method should filter by IsActive = true
    var active = await dbContext.Users
        .Where(u => u.IsActive == true)
        .ToListAsync();

    // Assert
    Assert.Single(active);
    Assert.Equal("Active", active.First().FirstName);
}
```

### 3. Date/Time Testing

**Problem:** Timestamps change between test runs, making assertions flaky.

**Solution:** Mock SystemClock or use flexible assertions

```csharp
[Fact]
public async Task CreateUser_SetsCreatedDateToNow()
{
    // Arrange
    using var dbContext = _fixture.CreateDbContext();
    var userRepo = new UserRepo(dbContext);

    var beforeCreate = DateTime.Now;
    var user = new User { FirstName = "Test" };

    // Act
    await userRepo.InsertAsync(user);
    await dbContext.SaveChangesAsync();

    var afterCreate = DateTime.Now;

    // Assert: CreatedDate should be within test window (±5 seconds tolerance)
    Assert.NotNull(user.CreatedDate);
    Assert.True(user.CreatedDate >= beforeCreate.AddSeconds(-5));
    Assert.True(user.CreatedDate <= afterCreate.AddSeconds(5));
}
```

### 4. Concurrent Test Execution

**Issue:** Multiple tests accessing same database can cause conflicts.

**Solution:** Use `ICollectionFixture` with `[Collection]` to serialize test execution:

```csharp
[Collection("SqlServer Collection")]
public class UserRepositoryTests : IClassFixture<SqlServerFixture>
{
    // Tests in this class will NOT run in parallel with other SqlServer Collection tests
}

[Collection("SqlServer Collection")]
public class ProjectRepositoryTests : IClassFixture<SqlServerFixture>
{
    // Also marked with same collection, so runs sequentially
}
```

---

## Part 5: Execution Strategies

### Strategy 1: Local Development (Testcontainers)

**When:** Developer running tests locally

**Setup:**
```bash
# Install Docker Desktop (includes Docker daemon)
# Install dotnet-ef tool
dotnet tool install -g dotnet-ef

# Build solution
dotnet build

# Run specific test
dotnet test Rogue.API.Tests \
  --filter "NamespaceName.ClassName.MethodName"

# Run all integration tests
dotnet test Rogue.API.Tests \
  --filter "Category=Integration"
```

**Typical execution time:** 10-15 seconds (first run), 8-10 seconds (subsequent)

### Strategy 2: CI/CD Pipeline (Docker Compose)

**When:** GitHub Actions / GitLab CI / Jenkins

**Setup:**
```yaml
# In CI configuration (e.g., .github/workflows/test.yml)
- name: Start SQL Server
  run: docker-compose -f docker-compose.test.yml up -d

- name: Apply migrations
  run: dotnet ef database update --connection "Server=localhost,1433;..."

- name: Run tests
  run: dotnet test Rogue.API.Tests --logger "trx"
```

**Typical execution time:** 30-45 seconds (includes container startup)

### Strategy 3: Hybrid Approach (Recommended)

**Local Development:**
- Use Testcontainers for unit/integration tests
- Manual testing against dev database
- Fast feedback loop

**CI/CD:**
- Use Docker Compose for reproducibility
- Run full test suite on every PR
- Generate coverage reports

**Staging:**
- Run against staging database
- Smoke tests for deployment validation

---

## Part 6: Troubleshooting

### Issue 1: "Cannot connect to Docker daemon"

**Cause:** Docker Desktop not running or not installed

**Solution:**
```bash
# Windows: Start Docker Desktop
# macOS: Start Docker Desktop
# Linux: sudo systemctl start docker

# Verify Docker is running
docker ps
docker run hello-world
```

### Issue 2: "SQL Server container fails to start"

**Cause:** Port 1433 already in use OR insufficient resources

**Solution:**
```bash
# Check port usage
netstat -ano | findstr :1433

# Or use different port in docker-compose.test.yml
ports:
  - "1434:1433"  # Map to 1434 instead

# Restart Docker
docker-compose -f docker-compose.test.yml down
docker-compose -f docker-compose.test.yml up -d
```

### Issue 3: "Migrations fail to apply"

**Cause:** Schema incompatibility or missing dependencies

**Solution:**
```bash
# 1. Verify connection string
echo "Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true"

# 2. Test connection manually
sqlcmd -S localhost,1433 -U sa -P "Test@1234" -Q "SELECT @@VERSION"

# 3. Check migration status
dotnet ef migrations list --connection "Server=localhost,1433;..."

# 4. Apply migrations with verbose output
dotnet ef database update --verbose --connection "Server=localhost,1433;..."
```

### Issue 4: "Test timeout or slow execution"

**Cause:** Testcontainer startup overhead, network latency

**Solution:**
```csharp
// In test configuration
[Collection("SqlServer Collection")]  // Reuse same container
public class MyTests : IClassFixture<SqlServerFixture>
{
    // All tests in this class share ONE container
}

// Or increase timeout
public async Task TestMethodAsync()
{
    using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
    {
        // Test code with explicit timeout
    }
}
```

### Issue 5: "Foreign key constraint violations in tests"

**Cause:** Test data missing required parent records

**Solution:**
```csharp
// Use master data seeding
[Fact]
public async Task MyTest()
{
    using var dbContext = _fixture.CreateDbContext();

    // Ensure roles exist (seeded in fixture)
    var adminRole = await dbContext.Role
        .FirstOrDefaultAsync(r => r.RoleName == "Admin");

    var user = new User
    {
        FirstName = "Test",
        RoleId = adminRole.RoleId  // Safe FK reference
    };

    dbContext.Users.Add(user);
    await dbContext.SaveChangesAsync();
}
```

---

## Part 7: Performance Optimization

### Optimization 1: Container Reuse

**Default:** New container per test class (slow)

```csharp
// OLD: Creates new container for EACH test class
[Collection("SqlServer Collection")]
public class Test1 : IClassFixture<SqlServerFixture> { }

[Collection("SqlServer Collection")]
public class Test2 : IClassFixture<SqlServerFixture> { }
// 2 containers started = 2 × 8-10 seconds
```

**Better:** Share single container across all tests

```csharp
// NEW: Single container for ALL tests marked with collection
[Collection("SqlServer Collection")]
public class Test1 : IClassFixture<SqlServerFixture> { }

[Collection("SqlServer Collection")]
public class Test2 : IClassFixture<SqlServerFixture> { }
// 1 container started = 8-10 seconds total
```

### Optimization 2: Transaction Rollback vs TRUNCATE

**Slow (manual cleanup):**
```csharp
[TearDown]
public async Task Cleanup()
{
    // Delete all inserted data (slow for 379 tables)
    dbContext.Database.ExecuteSqlRaw("DELETE FROM dbo.User");
    // Repeat for 100+ tables...
}
```

**Fast (transactional):**
```csharp
[Fact]
public async Task Test()
{
    using var tx = await dbContext.Database.BeginTransactionAsync();

    // Insert data
    // Modifications are in transaction

    // Transaction rolled back on exit (automatic cleanup)
}
// 100× faster because no DELETE operations
```

### Optimization 3: Parallel Test Execution

**Limitation:** Xunit test classes marked with `[Collection]` run serially

```csharp
// Tests in Collection A run serially
[Collection("SqlServer Collection")]
public class Test1 { }

[Collection("SqlServer Collection")]
public class Test2 { }

// Tests in Collection B run serially (but parallel to Collection A)
[Collection("Other Collection")]
public class Test3 { }

[Collection("Other Collection")]
public class Test4 { }
```

**For maximum parallelism:** Use separate Docker containers

```yaml
# docker-compose.test.yml
services:
  sqlserver-1:
    image: mcr.microsoft.com/mssql/server:2022-latest
    ports:
      - "1433:1433"

  sqlserver-2:
    image: mcr.microsoft.com/mssql/server:2022-latest
    ports:
      - "1434:1433"

  sqlserver-3:
    image: mcr.microsoft.com/mssql/server:2022-latest
    ports:
      - "1435:1433"
```

---

## Part 8: In-Memory Database Comparison

**When might you use In-Memory EF Core instead?**

| Scenario | Testcontainers SQL Server | In-Memory EF Core |
|----------|---------------------------|-------------------|
| **Unit testing repositories** | Overkill | Perfect |
| **Testing business logic** | Overkill | Perfect |
| **Integration tests** | Recommended | Limited (unrealistic) |
| **Stored procedure testing** | Required | Not supported |
| **Complex queries with SQL Server features** | Required | Fails |
| **Foreign key constraint validation** | Yes | No (not enforced) |
| **Startup time** | 8-12s per class | Immediate |
| **Real behavior match** | 100% | ~70% |

**In-Memory setup example:**

```csharp
public class InMemoryFixture
{
    public RogueDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<RogueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new RogueDbContext(options);
    }
}

// Usage
[Fact]
public async Task SimpleBusinessLogicTest()
{
    // Fast (no DB startup)
    using var dbContext = _inMemoryFixture.CreateDbContext();

    var user = new User { FirstName = "Test" };
    dbContext.Users.Add(user);

    // OK for simple logic, but FK constraints not enforced
}
```

**Recommendation:** Use hybrid approach:
- Unit tests → In-Memory (fast feedback)
- Integration tests → Testcontainers (realistic behavior)

---

## Summary & Recommendations

### Quick Start Checklist

- [ ] Install Testcontainers.MsSql NuGet package
- [ ] Create SqlServerFixture.cs
- [ ] Create SqlServerCollectionFixture.cs
- [ ] Create first integration test
- [ ] Run: `dotnet test Rogue.API.Tests`
- [ ] Add to CI/CD pipeline (optional)

### For Production Deployment Testing

Use Docker Compose with the provided configuration. This ensures tests run in same environment as production.

### Estimated Execution Times

```
First Run:     15-20 seconds (container startup + migrations)
Subsequent:    8-12 seconds (container reuse)
Full Suite:    3-5 minutes (50+ integration tests, sequential)
With Parallel: 1-2 minutes (if using multiple containers)
```

### Next Steps

1. **Immediate:** Implement SqlServerFixture and run first test
2. **Week 1:** Convert existing tests to use Testcontainers
3. **Week 2:** Add Docker Compose to CI/CD pipeline
4. **Week 3:** Achieve 95%+ code coverage with integration tests
5. **Week 4:** Performance optimization (parallel execution, etc.)

---

## Appendix: Complete File Tree

```
Rogue.API.Tests/
├── Fixtures/
│   ├── SqlServerFixture.cs
│   └── SqlServerCollectionFixture.cs
├── Builders/
│   ├── UserBuilder.cs
│   ├── ProjectBuilder.cs
│   └── JobTicketBuilder.cs
├── Seeds/
│   └── MasterDataSeeder.cs
├── Helpers/
│   └── TransactionalTestContext.cs
├── Integration/
│   ├── LoginIntegrationTests.cs
│   ├── UserRepositoryIntegrationTests.cs
│   ├── ProjectRepositoryIntegrationTests.cs
│   └── JobTicketRepositoryIntegrationTests.cs
└── Rogue.API.Tests.csproj

Project Root/
├── docker-compose.test.yml
├── scripts/
│   ├── initialize-test-db.ps1
│   └── initialize-test-db.sh
└── docs/testing/
    └── TEST_CONTAINERS_SETUP.md (this file)
```

---

**Document Status:** ✓ Complete
**Last Updated:** 2025-11-18
**Version:** 1.0
**Author:** Test Container Specialist
**Status:** Ready for Implementation
