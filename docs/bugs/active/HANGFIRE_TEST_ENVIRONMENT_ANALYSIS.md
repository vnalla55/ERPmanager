# Hangfire Test Environment Analysis

**Date:** 2025-11-17
**Analyzed By:** Hangfire Background Job Specialist
**Issue:** DbContext errors in integration tests - potential Hangfire interference

---

## Executive Summary

**CRITICAL FINDING:** Hangfire IS running in test environment and WILL cause DbContext conflicts.

**Root Cause:** WebApplicationFactory loads full Startup.cs/Program.cs which:
1. Configures Hangfire with SQL Server storage (line 289-323 in Program.cs)
2. Registers Hangfire background processing server with 1 worker (line 309-312)
3. Calls `schedulingHelper.RunCronJobs()` on startup (line 429 in Startup.cs)
4. Enables Hangfire dashboard at `/hangfire` (line 433 in Program.cs)

**Impact:** Tests share DbContext with Hangfire background jobs → concurrency conflicts → test failures

---

## Hangfire Configuration Analysis

### 1. Hangfire Services Registration (Program.cs lines 276-323)

```csharp
// HANGFIRE CONFIGURATION - Re-enabled with root cause fixes
try
{
    var hangfireConnection = builder.Configuration.GetConnectionString("Hangfire");
    if (string.IsNullOrWhiteSpace(hangfireConnection))
    {
        hangfireConnection = builder.Configuration.GetConnectionString("DefaultConnection");
    }

    Console.WriteLine("[DIAGNOSTIC] Step 12.5a: Configuring Hangfire services");
    builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(hangfireConnection, new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true,
            SchemaName = "Scheduler",
            PrepareSchemaIfNecessary = false,
            TryAutoDetectSchemaDependentOptions = false
        }));

    builder.Services.AddHangfireServer(options =>
    {
        options.WorkerCount = 1; // RUNNING IN TEST ENVIRONMENT
    });
}
catch (Exception ex)
{
    Log.Error(ex, "CRITICAL: Failed to configure Hangfire");
    // Does NOT throw - Hangfire may silently fail or partially initialize
}
```

**ISSUE:** Hangfire server ALWAYS starts (unless exception occurs), even in test environment.

### 2. Recurring Jobs Registration (Startup.cs lines 427-436)

```csharp
// AUTO-REGISTER HANGFIRE RECURRING JOBS ON STARTUP
try
{
    schedulingHelper.RunCronJobs();
    Log.Information("Hangfire recurring jobs registered successfully");
}
catch (Exception ex)
{
    Log.Error(ex, "CRITICAL: Failed to register Hangfire recurring jobs");
    // Does NOT throw - allows API to start even if job registration fails
}
```

**Registered Jobs (from SchedulingHelper.cs):**
1. `UpdateAllPaySchedule` - runs hourly
2. `RefreshQBApiToken` - removed if exists
3. Azure email sync jobs (conditional)
4. QuickBooks sync jobs (conditional)
5. Bill.com sync jobs (conditional)

### 3. Database Schema Usage

**Hangfire Tables (Scheduler schema):**
- `Scheduler.Job`
- `Scheduler.State`
- `Scheduler.Set`
- `Scheduler.Hash`
- `Scheduler.List`
- `Scheduler.Counter`
- `Scheduler.AggregatedCounter`
- `Scheduler.JobQueue`
- `Scheduler.Server`

**POTENTIAL CONFLICT:** Hangfire worker threads access same database as test DbContext → table locking, transaction conflicts

---

## How Hangfire Interferes with Tests

### Scenario 1: DbContext Lifetime Conflicts

**Test Code:**
```csharp
[Fact]
public async Task Database_UsersTable_IsAccessible()
{
    using var scope = _factory.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

    var canConnect = await dbContext.Database.CanConnectAsync();
    Assert.True(canConnect);
}
```

**Hangfire Background Process (running simultaneously):**
```csharp
public void UpdateAllPaySchedule()
{
    // Hangfire injects scoped RogueDbContext
    var paySchedules = db.PaySchedule.ToList();
    // ... database operations
}
```

**CONFLICT:** Two DbContext instances (test + Hangfire worker) may:
- Compete for database connections (connection pool exhaustion)
- Create transaction isolation issues
- Cause change tracking conflicts if accessing same entities

### Scenario 2: Table Locking

**Test writes to Users table:**
```csharp
await dbContext.Users.AddAsync(newUser);
await dbContext.SaveChangesAsync();
```

**Hangfire reads from Users table (for email jobs):**
```sql
-- Hangfire worker executing scheduled job
SELECT * FROM Users WHERE IsActive = 1
```

**CONFLICT:** SQL Server may block test transaction if Hangfire holds shared lock.

### Scenario 3: Scheduler Schema Interference

**Hangfire continuously polls `Scheduler.JobQueue` table:**
```sql
-- Every QueuePollInterval (TimeSpan.Zero = instant polling)
UPDATE Scheduler.JobQueue
SET FetchedAt = @Now
WHERE FetchedAt IS NULL
```

**IMPACT:** Database connection overhead, potential connection pool saturation during test runs.

---

## Evidence from Codebase

### 1. Hangfire Jobs Use DbContext

**SchedulingHelper.cs (line 22):**
```csharp
public class SchedulingHelper : ISchedulingHelper
{
    public RogueDbContext db; // SHARED DbContext
    private readonly ICommonRepo _commonRepo;
    private readonly IQuickbookRepository _quickbookRepository;

    // Constructor injects dependencies (including DbContext)
}
```

**Repository Pattern Usage:**
- 100+ repositories registered in DI (all depend on DbContext)
- Hangfire jobs call repositories → repositories use DbContext
- **EVERY Hangfire job execution creates scoped DbContext**

### 2. Fire-and-Forget Jobs in Repositories

**Found 100+ usages of `BackgroundJob.Enqueue` across:**
- `ApprovalsRequestsRepo.cs` (40+ email jobs)
- `CommonRepo.cs` (30+ email jobs)
- `InvoiceRepo.cs` (email and sync jobs)
- `PurchaseOrderRepo.cs` (Bill.com sync jobs)

**Example (ApprovalsRequestsRepo.cs line 893):**
```csharp
BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
```

**RISK:** If test triggers approval workflow → background job enqueued → executes during test → DbContext conflict.

### 3. Recurring Jobs Always Active

**SchedulingHelper.cs (line 43):**
```csharp
RecurringJob.AddOrUpdate<SchedulingHelper>("UpdateAllPaySchedule", i => i.UpdateAllPaySchedule(), Cron.Hourly());
```

**ISSUE:** Even if no tests trigger jobs, recurring jobs run hourly → guaranteed DbContext usage during test suite execution.

---

## Recommended Solutions

### Option 1: Disable Hangfire in Test Environment (RECOMMENDED)

**Implementation:**

1. **Create custom WebApplicationFactory** to override Hangfire configuration:

```csharp
// Rogue.API.Tests/CustomWebApplicationFactory.cs
public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup>
    where TStartup : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove Hangfire server registration
            var hangfireServerDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IBackgroundProcessingServer));
            if (hangfireServerDescriptor != null)
            {
                services.Remove(hangfireServerDescriptor);
            }

            // Register mock ISchedulingHelper to prevent job registration
            services.AddScoped<ISchedulingHelper, MockSchedulingHelper>();
        });

        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Force test environment
            context.HostingEnvironment.EnvironmentName = "Testing";

            // Override connection string to use test database (optional)
            config.AddInMemoryCollection(new Dictionary<string, string>
            {
                { "ConnectionStrings:DefaultConnection", "test-database-connection" }
            });
        });
    }
}

// Mock SchedulingHelper that does nothing
public class MockSchedulingHelper : ISchedulingHelper
{
    public void RunCronJobs() { } // No-op
    public void UpdateAllPaySchedule() { }
    public void SoloManagerAzureEmailSync() { }
    // ... implement all interface methods as no-ops
}
```

2. **Update test class to use custom factory:**

```csharp
// LoginIntegrationTests.cs
public class LoginIntegrationTests : IClassFixture<CustomWebApplicationFactory<Startup>>
{
    private readonly CustomWebApplicationFactory<Startup> _factory;

    public LoginIntegrationTests(CustomWebApplicationFactory<Startup> factory)
    {
        _factory = factory;
    }
}
```

**PROS:**
- Complete isolation from Hangfire
- No DbContext conflicts
- Tests run faster (no background processing overhead)
- Predictable test environment

**CONS:**
- Cannot test Hangfire job behavior in integration tests
- Need to maintain mock implementations

---

### Option 2: Environment Variable Detection

**Modify Program.cs to check for test environment:**

```csharp
// Program.cs line 276
var isTestEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Testing";

if (!isTestEnvironment)
{
    try
    {
        // ... Hangfire configuration
    }
}
else
{
    Console.WriteLine("[TEST MODE] Hangfire disabled for integration tests");
}
```

**Set environment variable in test project:**

```xml
<!-- Rogue.API.Tests.csproj -->
<PropertyGroup>
  <IsTestProject>true</IsTestProject>
  <DefineConstants>$(DefineConstants);TEST_ENVIRONMENT</DefineConstants>
</PropertyGroup>

<ItemGroup>
  <None Update="xunit.runner.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

**xunit.runner.json:**
```json
{
  "environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Testing"
  }
}
```

**PROS:**
- Minimal code changes
- Easy to understand
- Can be toggled via environment variable

**CONS:**
- Production code includes test-specific logic
- Environment variable must be set correctly (easy to forget)

---

### Option 3: Separate Test Database + In-Memory Background Job Client

**Use in-memory implementation for tests:**

```csharp
// Rogue.API.Tests/InMemoryBackgroundJobClient.cs
public class InMemoryBackgroundJobClient : IBackgroundJobClient
{
    private readonly List<BackgroundJob> _jobs = new();

    public string Enqueue(Expression<Action> methodCall)
    {
        // Store job but don't execute
        _jobs.Add(new BackgroundJob { Expression = methodCall });
        return Guid.NewGuid().ToString();
    }

    // ... implement interface
}

// CustomWebApplicationFactory.cs
protected override void ConfigureWebHost(IWebHostBuilder builder)
{
    builder.ConfigureServices(services =>
    {
        // Replace Hangfire with in-memory implementation
        services.AddSingleton<IBackgroundJobClient, InMemoryBackgroundJobClient>();
        services.AddSingleton<IRecurringJobManager, InMemoryRecurringJobManager>();
    });
}
```

**PROS:**
- Jobs are logged but not executed
- Can verify jobs were enqueued in tests
- No database interference

**CONS:**
- More code to maintain
- Need to implement full Hangfire interface

---

## Immediate Action Required

**CRITICAL:** Tests CANNOT run reliably while Hangfire is active. Choose one solution:

1. **Quick Fix (5 minutes):** Add environment variable check in Program.cs (Option 2)
2. **Proper Fix (30 minutes):** Create CustomWebApplicationFactory (Option 1)
3. **Advanced Fix (1 hour):** Implement in-memory background job client (Option 3)

**Recommended Path:**
1. Start with Option 2 (environment variable) for immediate test fix
2. Migrate to Option 1 (custom factory) for long-term maintainability
3. Consider Option 3 if you need to test background job behavior

---

## Verification Steps

After implementing solution, verify:

```bash
# Run all integration tests
dotnet test --filter "Category=Integration" --verbosity normal

# Check for Hangfire diagnostics in output (should NOT appear in test run)
# These lines should be ABSENT:
# [DIAGNOSTIC] Step 12.5a: Configuring Hangfire services
# [DIAGNOSTIC] Step 12.5b: Adding Hangfire server with single worker
# Hangfire recurring jobs registered successfully
```

**Expected Test Output (after fix):**
```
[xUnit.net] Starting test execution
[TEST MODE] Hangfire disabled for integration tests
[DIAGNOSTIC] Step 13: Mock BackgroundJobClient registration SKIPPED
...
Test Run Successful.
Total tests: 6
     Passed: 6
```

---

## Additional Considerations

### Database Connection Pool Settings

**Current Configuration (Program.cs lines 103-116):**
```csharp
builder.Services.AddDbContext<RogueDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.CommandTimeout(60);
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        });
});
```

**RECOMMENDATION:** Add connection pool limits for test environment:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (isTestEnvironment)
{
    // Limit connections in test environment
    connectionString += ";Max Pool Size=10;Min Pool Size=0;Pooling=true;Connection Timeout=5";
}

options.UseSqlServer(connectionString, sqlOptions => { ... });
```

### Test Isolation Best Practices

**After fixing Hangfire:**
1. Use transactions in tests (rollback after each test)
2. Consider separate test database (not dev database)
3. Seed minimal test data (faster tests)
4. Mock external dependencies (QuickBooks, Bill.com, SendGrid)

---

## References

**Hangfire Documentation:**
- Hangfire Testing: https://docs.hangfire.io/en/latest/background-methods/testing.html
- ASP.NET Core Integration: https://docs.hangfire.io/en/latest/configuration/using-sql-server.html

**WebApplicationFactory:**
- Microsoft Docs: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
- Custom Configuration: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests#customize-webapplicationfactory

**Related Files:**
- `Rogue.API/Program.cs` (lines 276-323, 429-443)
- `Rogue.API/Startup.cs` (lines 161-164, 427-436, 464-467)
- `Rogue.API/Repository/SchedulingHelper.cs` (lines 39-153)
- `Rogue.API/Helpers/HangfireDashboardAuthFilter.cs`
- `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`

---

**Next Steps:**
1. Choose solution approach (recommend Option 2 for quick fix → Option 1 for long-term)
2. Implement chosen solution
3. Run tests to verify Hangfire is disabled
4. Add verification to CI/CD pipeline
5. Document test environment setup in README

**Estimated Time:**
- Option 2: 10 minutes
- Option 1: 45 minutes
- Option 3: 2 hours

**Priority:** HIGH (blocking test suite reliability)
