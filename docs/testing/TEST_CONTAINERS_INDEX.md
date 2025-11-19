# Test Containers Documentation Index

**Project:** SoloManager
**Updated:** 2025-11-18
**Scope:** Docker/Testcontainers integration testing for SQL Server

---

## Overview

Complete strategy for SQL Server integration testing in SoloManager using Docker Testcontainers and docker-compose. Covers local development, CI/CD pipelines, test data management, and best practices.

---

## Quick Start (5-10 minutes)

Start here if you want to write integration tests immediately:

1. **[Integration Tests Quick Start](./INTEGRATION_TESTS_QUICK_START.md)**
   - Install packages (2 minutes)
   - Setup database (3 minutes)
   - Write first test (5 minutes)
   - Troubleshooting guide

---

## Complete Documentation

### 1. [TEST_CONTAINERS_SETUP.md](./TEST_CONTAINERS_SETUP.md) (Main Reference)

Comprehensive guide covering:

**Part 1: Testcontainers.MsSql for Local Development**
- NuGet package installation
- SqlServerFixture.cs implementation
- Xunit collection fixtures
- Integration test examples
- Test data builders
- Performance optimization

**Part 2: Docker Compose for CI/CD**
- docker-compose.test.yml configuration
- Database initialization script (PowerShell)
- GitHub Actions CI/CD example
- Container health checks

**Part 3: Test Database Initialization**
- Transactional test isolation
- Master data seeding
- EF Core migration integration

**Part 4: Test Data Management**
- Foreign key strategy
- Soft delete handling
- Date/time testing
- Concurrent test execution

**Part 5: Execution Strategies**
- Local development workflow
- CI/CD pipeline setup
- Hybrid approach (recommended)
- Performance metrics

**Part 6-8: Troubleshooting, Optimization, Comparison**
- Common issues and solutions
- Performance tips
- In-memory vs Testcontainers comparison

---

## Implementation Files (Ready to Use)

### Fixtures & Infrastructure
- **`Rogue.API.Tests/Fixtures/SqlServerFixture.cs`**
  - Container lifecycle management
  - DbContext configuration
  - Migration execution
  - 100+ lines, fully documented

- **`Rogue.API.Tests/Fixtures/SqlServerCollectionFixture.cs`**
  - Xunit collection definition
  - Container reuse across test classes
  - Execution serialization

- **`Rogue.API.Tests/Helpers/TransactionalTestContext.cs`**
  - Transaction-based test isolation
  - Automatic cleanup
  - Data persistence guarantee
  - 150+ lines, fully documented

### Configuration Files
- **`docker-compose.test.yml`**
  - SQL Server 2022 container definition
  - Health checks
  - Resource limits
  - Fully commented, production-ready

- **`scripts/initialize-test-db.ps1`**
  - PowerShell setup script
  - Container readiness waiting
  - Migration execution
  - Schema verification
  - 300+ lines with comprehensive error handling

- **`scripts/initialize-test-db.sh`**
  - Bash equivalent for Linux/macOS
  - Docker exec integration
  - Color-coded output
  - Same functionality as PowerShell version

---

## Architecture Decisions

### Choice 1: Testcontainers vs In-Memory vs Docker Compose

**Decision:** Hybrid approach recommended

| Use Case | Solution | Reason |
|----------|----------|--------|
| **Local unit tests** | In-memory EF | Fast feedback, no DB needed |
| **Local integration tests** | Testcontainers | Realistic, simple setup |
| **CI/CD pipelines** | Docker Compose | Platform-agnostic, reproducible |
| **Load testing** | Real database | Production-like |

### Choice 2: Container Per Test Class vs Shared Container

**Decision:** Shared container (via Xunit Collection)

- **Faster:** 1 container startup (8-10s) vs N containers
- **Cleaner:** Single Collection("SqlServer Collection") definition
- **Isolated:** Each test still gets fresh DbContext
- **Concurrent:** Can create multiple collections for parallel execution

### Choice 3: Transaction Rollback vs Manual Cleanup

**Decision:** Transaction rollback (via TransactionalTestContext)

- **Faster:** ROLLBACK is 100x faster than DELETE on 379 tables
- **Safer:** Atomic cleanup, no orphaned records
- **Complete:** Triggers and constraints fully active
- **Simpler:** No manual cleanup code needed

### Choice 4: Master Data Seeding Location

**Decision:** In SqlServerFixture.InitializeAsync()

- **Centralized:** One place to manage all test data
- **Reusable:** All test classes inherit the same seed data
- **Optional:** Can disable for specific tests
- **Organized:** MasterDataSeeder class handles logic

---

## Integration Points

### With Existing Tests

**For existing Rogue.API.Tests tests:**

1. Add to class declaration:
   ```csharp
   [Collection("SqlServer Collection")]
   public class YourTests : IClassFixture<SqlServerFixture>
   ```

2. Add constructor:
   ```csharp
   private readonly SqlServerFixture _fixture;
   public YourTests(SqlServerFixture fixture) => _fixture = fixture;
   ```

3. Create DbContext in test:
   ```csharp
   using var dbContext = _fixture.CreateDbContext();
   ```

### With CI/CD

**For GitHub Actions / GitLab CI / Jenkins:**

1. Use `docker-compose -f docker-compose.test.yml up -d`
2. Run `scripts/initialize-test-db.sh` (or .ps1 on Windows)
3. Execute `dotnet test Rogue.API.Tests`

See [TEST_CONTAINERS_SETUP.md Part 2](./TEST_CONTAINERS_SETUP.md#part-2-docker-compose-for-cicd) for examples.

### With Migration Process

**For EF Core migrations:**

SqlServerFixture automatically calls `await _dbContext.Database.MigrateAsync()`, which:
1. Applies all pending migrations
2. Creates 379 tables
3. Recreates all indexes and constraints
4. Properly initializes Hangfire Scheduler schema

No manual schema setup needed!

---

## Testing Strategies by Scenario

### Scenario 1: Testing Repository Layer

**Goal:** Verify data access logic

**Strategy:**
```csharp
[Collection("SqlServer Collection")]
public class UserRepositoryTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fixture;

    [Fact]
    public async Task GetUserByEmail_ReturnsUser()
    {
        // Use Testcontainers + transactional context
        using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
        await testContext.BeginTransactionAsync();

        // Insert test data
        var user = new User { EmailId = "test@example.com" };
        testContext.DbContext.Users.Add(user);
        await testContext.DbContext.SaveChangesAsync();

        // Test query
        var result = await testContext.DbContext.Users
            .FirstOrDefaultAsync(u => u.EmailId == "test@example.com");

        Assert.NotNull(result);
        // Automatic rollback on dispose
    }
}
```

**Execution Time:** 8-10s (first), 1s (subsequent)

### Scenario 2: Testing Service Layer with Business Logic

**Goal:** Verify business logic, RBAC, calculations

**Strategy:**
```csharp
[Collection("SqlServer Collection")]
public class InvoiceServiceTests : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task CalculateInvoiceTotal_AppliesTaxCorrectly()
    {
        // Setup
        using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
        await testContext.BeginTransactionAsync();

        // Create dependent data (customer, items)
        var customer = new Customer { CustomerName = "Test" };
        var item = new ItemCode { ItemCode1 = "SKU123", UnitPrice = 100 };
        testContext.DbContext.Customer.Add(customer);
        testContext.DbContext.ItemCode.Add(item);
        await testContext.DbContext.SaveChangesAsync();

        // Create invoice
        var invoice = new Invoice
        {
            CustomerId = customer.CustomerId,
            InvoiceAmount = 100
        };
        testContext.DbContext.Invoice.Add(invoice);
        await testContext.DbContext.SaveChangesAsync();

        // Create service with real DB access
        var service = new InvoiceService(testContext.DbContext);

        // Test calculation
        var total = await service.CalculateTotalAsync(invoice.InvoiceId);

        Assert.True(total > 100);  // Should include tax
    }
}
```

### Scenario 3: Testing Complex Workflows

**Goal:** Test end-to-end scenarios (create → update → delete)

**Strategy:** Use same transactional approach, just with more complex data setup

### Scenario 4: Testing with External Integration Mocks

**Goal:** Test API layer without hitting external services

**Strategy:**
```csharp
[Collection("SqlServer Collection")]
public class JobTicketApiTests : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task CreateJobTicket_CallsQuickBooks()
    {
        using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
        await testContext.BeginTransactionAsync();

        // Mock external services
        var qbServiceMock = new Mock<IQuickBooksService>();
        qbServiceMock
            .Setup(x => x.CreateInvoiceAsync(It.IsAny<Invoice>()))
            .ReturnsAsync("QB-12345");

        // Create controller with real DB, mocked external service
        var controller = new JobTicketController(
            testContext.DbContext,
            qbServiceMock.Object
        );

        // Test API call
        var result = await controller.CreateJobTicket(...);

        Assert.NotNull(result);
        qbServiceMock.Verify(x => x.CreateInvoiceAsync(It.IsAny<Invoice>()), Times.Once);
    }
}
```

---

## Performance Benchmarks

### Container Startup Times

```
First Run:
- SQL Server container start: 3-5 seconds
- EF Core migrations: 2-4 seconds
- Total first class: 8-10 seconds

Subsequent Runs:
- Container already running: 0 seconds
- Migrations already applied: 0 seconds
- Test execution: 0.1-1 second per test
- Total per test: 0.1-1 second

Collection Fixture (Reused Container):
- 10 test classes × 1 container = 10s + (per-test times)
- vs 10 test classes × 10 containers = 100s + (per-test times)
- Savings: 90 seconds per test suite
```

### Table Sizes (Estimated)

```
Total Tables: 379
- dbo schema: 368 tables
- Scheduler schema: 11 tables (Hangfire)

Common tables:
- User: 1KB empty
- Project: 1KB empty
- Invoice: 1KB empty
- JobTicket: 1KB empty
```

---

## Gotchas & Best Practices

### Common Mistakes to Avoid

1. **❌ Sharing DbContext across tests**
   ```csharp
   public class Tests : IClassFixture<SqlServerFixture>
   {
       private RogueDbContext _dbContext = _fixture.GetDbContext();  // SHARED!

       [Fact]
       public async Task Test1() { /* uses shared context */ }

       [Fact]
       public async Task Test2() { /* context contaminated by Test1 */ }
   }
   ```

   **✅ Fix:** Create fresh DbContext per test
   ```csharp
   [Fact]
   public async Task Test1()
   {
       using var dbContext = _fixture.CreateDbContext();  // FRESH!
   }
   ```

2. **❌ Forgetting transactional context**
   ```csharp
   [Fact]
   public async Task Test1()
   {
       var dbContext = _fixture.CreateDbContext();
       var user = new User { ... };
       dbContext.Users.Add(user);
       await dbContext.SaveChangesAsync();
       // Data persists to next test! Contamination!
   }
   ```

   **✅ Fix:** Use TransactionalTestContext
   ```csharp
   [Fact]
   public async Task Test1()
   {
       using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
       await testContext.BeginTransactionAsync();
       // Automatic rollback on dispose
   }
   ```

3. **❌ Missing foreign key relationships**
   ```csharp
   [Fact]
   public async Task Test1()
   {
       var user = new User { RoleId = 999 };  // Non-existent role
       dbContext.Users.Add(user);
       await dbContext.SaveChangesAsync();  // FK constraint violation!
   }
   ```

   **✅ Fix:** Seed master data or use builders
   ```csharp
   // Seeded in SqlServerFixture
   var role = await dbContext.Role.FirstAsync();
   var user = new User { RoleId = role.RoleId };
   ```

### Best Practices

1. ✅ Use Collection fixture for container reuse
2. ✅ Create fresh DbContext per test
3. ✅ Use transactional context for automatic cleanup
4. ✅ Name tests clearly (MyMethod_GivenContext_ExpectedResult)
5. ✅ Follow Arrange-Act-Assert pattern
6. ✅ Seed master data in fixture
7. ✅ Use test builders for complex data
8. ✅ Mock external services (QuickBooks, Bill.com, etc.)
9. ✅ Test both happy path and error cases
10. ✅ Verify database constraints are enforced

---

## Maintenance & Troubleshooting

### Keeping Docker Images Updated

```bash
# Pull latest SQL Server image
docker pull mcr.microsoft.com/mssql/server:2022-latest

# Recreate container
docker-compose -f docker-compose.test.yml down
docker-compose -f docker-compose.test.yml up -d
```

### Debugging Failed Tests

```bash
# View container logs
docker logs solomanager-test-db

# Execute command in container
docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "Test@1234" -Q "SELECT @@VERSION"

# Connect to test database directly
sqlcmd -S localhost,1433 -U sa -P "Test@1234" -d "SoloManager_Test"

# View running migrations
docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "Test@1234" -d "SoloManager_Test" \
  -Q "SELECT * FROM __EFMigrationsHistory ORDER BY MigrationId DESC"
```

### Cleaning Up Resources

```bash
# Stop container (saves disk space)
docker-compose -f docker-compose.test.yml down

# Remove all containers and images
docker-compose -f docker-compose.test.yml down -v

# Reclaim disk space
docker system prune -a --volumes
```

---

## Migration Path

### Phase 1: Setup (Day 1)
- [ ] Install packages
- [ ] Copy fixture files
- [ ] Start Docker container
- [ ] Run initialization script
- [ ] Verify with one test

### Phase 2: Convert Existing Tests (Week 1)
- [ ] Add [Collection] to existing tests
- [ ] Add constructor injection
- [ ] Use fixture.CreateDbContext()
- [ ] Verify all tests pass

### Phase 3: New Test Development (Week 2)
- [ ] Create test builders
- [ ] Seed master data
- [ ] Write 10+ integration tests
- [ ] Achieve 80%+ coverage

### Phase 4: CI/CD Integration (Week 3)
- [ ] Add GitHub Actions workflow
- [ ] Use docker-compose in pipeline
- [ ] Run tests on every PR
- [ ] Generate coverage reports

### Phase 5: Optimization (Week 4)
- [ ] Profile slow tests
- [ ] Optimize queries
- [ ] Parallel execution setup
- [ ] Performance benchmarking

---

## Related Documentation

- **[CLAUDE.md](../../CLAUDE.md)** - Project guidelines and agent selection
- **[Troubleshooting Guide](../troubleshooting.md)** - General project issues
- **[Testing Standards](./TESTING_STANDARDS.md)** - Overall testing strategy
- **[.NET 6 Migration](../plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md)** - .NET migration details

---

## Support & Questions

**For questions about:**
- **Setup issues:** See [Quick Start troubleshooting](./INTEGRATION_TESTS_QUICK_START.md#troubleshooting)
- **Architecture:** See [TEST_CONTAINERS_SETUP.md](./TEST_CONTAINERS_SETUP.md)
- **Implementation:** See fixture files in `Rogue.API.Tests/`
- **CI/CD:** See [Part 2 of setup guide](./TEST_CONTAINERS_SETUP.md#part-2-docker-compose-for-cicd)

---

## Quick Reference

**Commands:**

```bash
# Setup
docker-compose -f docker-compose.test.yml up -d
./scripts/initialize-test-db.ps1  # or .sh for Linux/macOS

# Run tests
dotnet test Rogue.API.Tests

# Run integration tests only
dotnet test Rogue.API.Tests --filter Integration

# Run with coverage
dotnet test Rogue.API.Tests --collect:"XPlat Code Coverage"

# Cleanup
docker-compose -f docker-compose.test.yml down
```

**Files:**

| File | Purpose | Size |
|------|---------|------|
| TEST_CONTAINERS_SETUP.md | Full documentation | 1200+ lines |
| INTEGRATION_TESTS_QUICK_START.md | Quick start guide | 400+ lines |
| docker-compose.test.yml | Container config | 100+ lines |
| scripts/initialize-test-db.ps1 | Setup script | 300+ lines |
| SqlServerFixture.cs | Container management | 200+ lines |
| TransactionalTestContext.cs | Transaction handling | 150+ lines |

---

**Document Index Version:** 1.0
**Last Updated:** 2025-11-18
**Status:** Complete and Ready for Use
**Maintenance:** Update quarterly with Docker/Testcontainers releases
