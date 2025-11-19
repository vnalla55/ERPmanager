# Health Check Implementation Guide

**Last Updated:** 2025-11-17  
**Status:** Ready for Implementation  
**Scope:** Practical code changes to improve database health checks

---

## Quick Start: 4-Week Implementation Plan

### Week 1: Fix Configuration (High Priority)

#### Change 1: Update appsettings.Development.json

**File:** `Rogue.API/appsettings.Development.json`

**Current (BROKEN):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""
  }
}
```

**Fixed:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;Min Pool Size=0;Max Pool Size=25;Connection Timeout=30;Command Timeout=60;MultipleActiveResultSets=True;TrustServerCertificate=True;"
  },
  "HealthChecks": {
    "TestLoginEmail": "admin@solomanager.com",
    "EmailLookupThresholdMs": 150,
    "IsNetworkDatabase": true
  }
}
```

#### Change 2: Update appsettings.json (Production)

**File:** `Rogue.API/appsettings.json`

**Current:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=5;Max Pool Size=100;"
  }
}
```

**Improved:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=10;Max Pool Size=100;Connection Lifetime=300;Application Name=SoloManager-API;"
  },
  "HealthChecks": {
    "TestLoginEmail": "admin@solomanager.com",
    "EmailLookupThresholdMs": 150,
    "IsNetworkDatabase": true
  }
}
```

#### Change 3: Update Startup.cs DbContext Configuration

**File:** `Rogue.API/Startup.cs` (lines 60-61)

**Current:**
```csharp
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
```

**Improved:**
```csharp
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(
        Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptions =>
        {
            sqlServerOptions.CommandTimeout(60);
            sqlServerOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        }));
```

#### Change 4: Update DatabaseHealthCheck

**File:** `Rogue.API/HealthChecks/DatabaseHealthCheck.cs`

**Replace entire file with:**
```csharp
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Custom health check that verifies database connectivity and critical table accessibility
    /// Runs automatically on app startup and via /health endpoint
    /// 
    /// Performance targets:
    /// - Local: <50ms | Network: <150ms | Degraded: <500ms | Unhealthy: >500ms
    /// </summary>
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;

        public DatabaseHealthCheck(RogueDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                // Test 1: Database connectivity (should be <100ms for remote)
                var canConnect = await _context.Database
                    .CanConnectAsync(cancellationToken);
                
                if (!canConnect)
                {
                    return HealthCheckResult.Unhealthy(
                        "Cannot connect to database",
                        data: new Dictionary<string, object>
                        {
                            { "ConnectionString", MaskConnectionString() },
                            { "DurationMs", stopwatch.ElapsedMilliseconds }
                        });
                }

                // Test 2: Verify critical table exists and is accessible
                // Using AsNoTracking() for read-only check to minimize overhead
                var usersExist = await _context.Users
                    .AsNoTracking()
                    .AnyAsync(cancellationToken);

                if (!usersExist)
                {
                    return HealthCheckResult.Degraded(
                        "Users table empty - no users configured",
                        data: new Dictionary<string, object>
                        {
                            { "DurationMs", stopwatch.ElapsedMilliseconds }
                        });
                }

                // Test 3: Verify table mapping is correct and get user count
                // This validates EF Core DbSet mapping matches database schema
                var userCount = await _context.Users
                    .AsNoTracking()
                    .CountAsync(cancellationToken);

                stopwatch.Stop();

                // If total check takes >500ms, log as degraded
                // This helps catch index fragmentation or slow connections
                if (stopwatch.ElapsedMilliseconds > 500)
                {
                    return HealthCheckResult.Degraded(
                        "Database responds slowly",
                        data: new Dictionary<string, object>
                        {
                            { "Database", _context.Database.GetDbConnection().Database },
                            { "Server", _context.Database.GetDbConnection().DataSource },
                            { "UsersTableCount", userCount },
                            { "DurationMs", stopwatch.ElapsedMilliseconds },
                            { "Recommendation", "Check index fragmentation: DBCC SHOWCONTIG (Users)" }
                        });
                }

                return HealthCheckResult.Healthy(
                    "Database is healthy",
                    data: new Dictionary<string, object>
                    {
                        { "Database", _context.Database.GetDbConnection().Database },
                        { "Server", _context.Database.GetDbConnection().DataSource },
                        { "UsersTableCount", userCount },
                        { "DurationMs", stopwatch.ElapsedMilliseconds },
                        { "Timestamp", DateTime.UtcNow }
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Database health check failed",
                    exception: ex,
                    data: new Dictionary<string, object>
                    {
                        { "ErrorMessage", ex.Message },
                        { "ErrorType", ex.GetType().Name },
                        { "InnerException", ex.InnerException?.Message ?? "None" }
                    });
            }
        }

        /// <summary>
        /// Masks sensitive connection string details in logs
        /// Prevents passwords from being exposed in error messages
        /// </summary>
        private string MaskConnectionString()
        {
            try
            {
                var connStr = _context.Database.GetConnectionString();
                if (string.IsNullOrEmpty(connStr))
                    return "[Empty]";

                // Mask password field
                var masked = System.Text.RegularExpressions.Regex.Replace(
                    connStr,
                    @"Password=[^;]+",
                    "Password=***");

                // Mask user password if present
                masked = System.Text.RegularExpressions.Regex.Replace(
                    masked,
                    @"pwd=[^;]+",
                    "pwd=***");

                return masked;
            }
            catch
            {
                return "[Error reading connection string]";
            }
        }
    }
}
```

#### Change 5: Update LoginHealthCheck

**File:** `Rogue.API/HealthChecks/LoginHealthCheck.cs`

**Replace entire file with:**
```csharp
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Health check that verifies login-critical components are functioning
    /// 
    /// Tests:
    /// 1. Users table is accessible with proper filtering
    /// 2. Email lookup performance (critical login path)
    /// 3. User enabled status verification
    /// 
    /// Performance thresholds are environment-aware:
    /// - Local DB: <50ms | Network DB: <150ms | Degraded: <300ms
    /// </summary>
    public class LoginHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<LoginHealthCheck> _logger;

        public LoginHealthCheck(
            RogueDbContext context,
            IConfiguration configuration,
            ILogger<LoginHealthCheck> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var startTime = DateTime.UtcNow;
                var stopwatch = Stopwatch.StartNew();

                // Test 1: Active/enabled users exist (required for login functionality)
                var activeUserCount = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.Status == 1)  // Active status
                    .CountAsync(cancellationToken);

                if (activeUserCount == 0)
                {
                    stopwatch.Stop();
                    return HealthCheckResult.Unhealthy(
                        "No active users configured",
                        data: new Dictionary<string, object>
                        {
                            { "Message", "At least one user with Status=1 required for login" },
                            { "DurationMs", stopwatch.ElapsedMilliseconds }
                        });
                }

                // Test 2: Email lookup performance (critical login path)
                // This simulates the actual login authentication query
                var testEmail = _configuration["HealthChecks:TestLoginEmail"]
                    ?? "admin@solomanager.com";

                var emailLookupStart = Stopwatch.StartNew();
                var testUser = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.EmailId == testEmail)
                    .Select(u => new { u.ID, u.EmailId, u.IsEnable })
                    .FirstOrDefaultAsync(cancellationToken);
                emailLookupStart.Stop();

                // Test 3: Verify enabled users status works correctly
                var enabledUserCount = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.IsEnable == true)
                    .CountAsync(cancellationToken);

                stopwatch.Stop();

                // Determine performance thresholds based on database location
                var thresholds = GetPerformanceThresholds();
                var emailLookupMs = emailLookupStart.ElapsedMilliseconds;
                var totalDurationMs = stopwatch.ElapsedMilliseconds;

                _logger.LogInformation(
                    "Login health check: Email lookup {EmailLookupMs}ms, Total {TotalMs}ms, " +
                    "Active users {ActiveCount}, Enabled {EnabledCount}",
                    emailLookupMs, totalDurationMs, activeUserCount, enabledUserCount);

                // Evaluate health status
                if (emailLookupMs > thresholds.UnhealthyThreshold)
                {
                    _logger.LogError(
                        "Login system UNHEALTHY: Email lookup took {DurationMs}ms (threshold: {Threshold}ms). " +
                        "This will cause login timeouts.",
                        emailLookupMs, thresholds.UnhealthyThreshold);

                    return HealthCheckResult.Unhealthy(
                        $"Email lookup too slow: {emailLookupMs}ms (max: {thresholds.UnhealthyThreshold}ms)",
                        data: new Dictionary<string, object>
                        {
                            { "ActiveUsers", activeUserCount },
                            { "EnabledUsers", enabledUserCount },
                            { "EmailLookupMs", emailLookupMs },
                            { "TotalDurationMs", totalDurationMs },
                            { "TestEmail", testEmail },
                            { "Threshold", thresholds.UnhealthyThreshold },
                            { "Recommendation", "Run index maintenance: DBCC DBREINDEX ('Users', 'IX_Users_EmailId')" },
                            { "NextStep", "Contact DBA - possible missing index on EmailId column" }
                        });
                }

                if (emailLookupMs > thresholds.DegradedThreshold)
                {
                    _logger.LogWarning(
                        "Login system DEGRADED: Email lookup took {DurationMs}ms (threshold: {Threshold}ms)",
                        emailLookupMs, thresholds.DegradedThreshold);

                    return HealthCheckResult.Degraded(
                        $"Email lookup slower than expected: {emailLookupMs}ms",
                        data: new Dictionary<string, object>
                        {
                            { "ActiveUsers", activeUserCount },
                            { "EnabledUsers", enabledUserCount },
                            { "EmailLookupMs", emailLookupMs },
                            { "TotalDurationMs", totalDurationMs },
                            { "TestEmail", testEmail },
                            { "HealthyThreshold", thresholds.HealthyThreshold },
                            { "DegradedThreshold", thresholds.DegradedThreshold },
                            { "Recommendation", "Monitor performance. May need index reorganization." }
                        });
                }

                return HealthCheckResult.Healthy(
                    "Login system healthy",
                    data: new Dictionary<string, object>
                    {
                        { "ActiveUsers", activeUserCount },
                        { "EnabledUsers", enabledUserCount },
                        { "EmailLookupMs", emailLookupMs },
                        { "TotalDurationMs", totalDurationMs },
                        { "TestEmail", testEmail },
                        { "HealthyThreshold", thresholds.HealthyThreshold },
                        { "Timestamp", DateTime.UtcNow }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login health check failed with exception");
                return HealthCheckResult.Unhealthy(
                    "Login health check failed",
                    exception: ex,
                    data: new Dictionary<string, object>
                    {
                        { "ErrorMessage", ex.Message },
                        { "ErrorType", ex.GetType().Name },
                        { "StackTrace", ex.StackTrace }
                    });
            }
        }

        /// <summary>
        /// Gets performance thresholds based on database location
        /// Accounts for network latency in cloud deployments
        /// </summary>
        private PerformanceThresholds GetPerformanceThresholds()
        {
            // Check if database is local or remote
            var isNetworkDb = _configuration.GetValue("HealthChecks:IsNetworkDatabase", true);
            var dataSource = _context.Database.GetDbConnection().DataSource ?? "";

            // Override based on actual data source
            if (dataSource.Contains("localhost") || dataSource.Contains("(localdb)"))
            {
                isNetworkDb = false;
            }

            return isNetworkDb
                ? new PerformanceThresholds(
                    healthyThreshold: 100,      // <100ms for network
                    degradedThreshold: 300,     // 100-300ms = degraded
                    unhealthyThreshold: 500)    // >500ms = unhealthy
                : new PerformanceThresholds(
                    healthyThreshold: 50,       // <50ms for local
                    degradedThreshold: 150,     // 50-150ms = degraded
                    unhealthyThreshold: 300);   // >300ms = unhealthy
        }

        private class PerformanceThresholds
        {
            public int HealthyThreshold { get; }
            public int DegradedThreshold { get; }
            public int UnhealthyThreshold { get; }

            public PerformanceThresholds(int healthyThreshold, int degradedThreshold, int unhealthyThreshold)
            {
                HealthyThreshold = healthyThreshold;
                DegradedThreshold = degradedThreshold;
                UnhealthyThreshold = unhealthyThreshold;
            }
        }
    }
}
```

---

### Week 2: Add Monitoring (New Health Checks)

#### New File 1: ConnectionPoolHealthCheck.cs

**File:** `Rogue.API/HealthChecks/ConnectionPoolHealthCheck.cs`

```csharp
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Monitors SQL Server connection pool health
    /// Alerts if connections are near max limit (99+ of 100)
    /// </summary>
    public class ConnectionPoolHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;

        public ConnectionPoolHealthCheck(RogueDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Query SQL Server for active connections to this database
                const string poolQuery = @"
                    SELECT 
                        COUNT(*) as TotalConnections,
                        SUM(CASE WHEN status = 1 THEN 1 ELSE 0 END) as OpenConnections,
                        SUM(CASE WHEN status = 2 THEN 1 ELSE 0 END) as IdleConnections,
                        SUM(CASE WHEN status = 3 THEN 1 ELSE 0 END) as LockedConnections
                    FROM sys.dm_exec_sessions
                    WHERE database_id = DB_ID()";

                var result = await _context.Database
                    .SqlQueryRaw<PoolStats>(poolQuery)
                    .FirstOrDefaultAsync(cancellationToken);

                if (result == null)
                {
                    return HealthCheckResult.Unhealthy("Unable to query connection pool stats");
                }

                var openPercent = result.OpenConnections * 100 / 100;  // Assuming max pool 100

                // Alert if near capacity (>90%)
                if (result.OpenConnections > 90)
                {
                    return HealthCheckResult.Unhealthy(
                        $"Connection pool near capacity: {result.OpenConnections}/100 open",
                        data: new Dictionary<string, object>
                        {
                            { "OpenConnections", result.OpenConnections },
                            { "IdleConnections", result.IdleConnections },
                            { "LockedConnections", result.LockedConnections },
                            { "PoolUtilization", $"{openPercent}%" },
                            { "Recommendation", "Investigate connection leak - check application logs for unclosed connections" }
                        });
                }

                // Warn if moderately high (70-90%)
                if (result.OpenConnections > 70)
                {
                    return HealthCheckResult.Degraded(
                        $"Connection pool moderately utilized: {result.OpenConnections}/100 open",
                        data: new Dictionary<string, object>
                        {
                            { "OpenConnections", result.OpenConnections },
                            { "IdleConnections", result.IdleConnections },
                            { "LockedConnections", result.LockedConnections },
                            { "PoolUtilization", $"{openPercent}%" }
                        });
                }

                return HealthCheckResult.Healthy(
                    "Connection pool healthy",
                    data: new Dictionary<string, object>
                    {
                        { "OpenConnections", result.OpenConnections },
                        { "IdleConnections", result.IdleConnections },
                        { "LockedConnections", result.LockedConnections },
                        { "PoolUtilization", $"{openPercent}%" }
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Connection pool health check failed",
                    exception: ex);
            }
        }

        private class PoolStats
        {
            public int TotalConnections { get; set; }
            public int OpenConnections { get; set; }
            public int IdleConnections { get; set; }
            public int LockedConnections { get; set; }
        }
    }
}
```

#### New File 2: IndexHealthCheck.cs

**File:** `Rogue.API/HealthChecks/IndexHealthCheck.cs`

```csharp
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Monitors index fragmentation on critical tables
    /// Alerts if indexes are fragmented >10% (indicates need for maintenance)
    /// </summary>
    public class IndexHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;

        public IndexHealthCheck(RogueDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Query for index fragmentation on critical tables
                const string fragQuery = @"
                    SELECT 
                        OBJECT_NAME(ips.object_id) as TableName,
                        i.name as IndexName,
                        ips.avg_fragmentation_in_percent as FragmentationPercent,
                        ips.page_count as PageCount
                    FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
                    INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
                    WHERE OBJECT_NAME(ips.object_id) IN ('Users', 'Customers', 'Projects', 'JobTickets')
                        AND ips.avg_fragmentation_in_percent > 10
                        AND ips.page_count > 1000
                    ORDER BY ips.avg_fragmentation_in_percent DESC";

                var fragmentedIndexes = await _context.Database
                    .SqlQueryRaw<IndexFragmentationData>(fragQuery)
                    .ToListAsync(cancellationToken);

                if (fragmentedIndexes.Count > 0)
                {
                    // Alert if critical indexes are fragmented >30%
                    var criticalFragments = fragmentedIndexes
                        .Where(x => x.FragmentationPercent > 30)
                        .ToList();

                    if (criticalFragments.Count > 0)
                    {
                        return HealthCheckResult.Unhealthy(
                            $"{criticalFragments.Count} critical indexes fragmented >30%",
                            data: new Dictionary<string, object>
                            {
                                { "CriticalFragments", criticalFragments.Count },
                                { "TotalFragmented", fragmentedIndexes.Count },
                                { "Indexes", fragmentedIndexes },
                                { "Recommendation", "Run DBCC DBREINDEX immediately - performance degradation expected" }
                            });
                    }

                    // Warn if moderately fragmented
                    return HealthCheckResult.Degraded(
                        $"{fragmentedIndexes.Count} indexes fragmented 10-30%",
                        data: new Dictionary<string, object>
                        {
                            { "FragmentedIndexes", fragmentedIndexes.Count },
                            { "Indexes", fragmentedIndexes },
                            { "Recommendation", "Schedule index maintenance window within next 48 hours" }
                        });
                }

                return HealthCheckResult.Healthy(
                    "All critical indexes healthy",
                    data: new Dictionary<string, object>
                    {
                        { "FragmentedIndexes", 0 },
                        { "CheckTime", DateTime.UtcNow }
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Index health check failed",
                    exception: ex);
            }
        }

        private class IndexFragmentationData
        {
            public string TableName { get; set; }
            public string IndexName { get; set; }
            public float FragmentationPercent { get; set; }
            public int PageCount { get; set; }
        }
    }
}
```

#### Update Startup.cs to Register New Health Checks

**File:** `Rogue.API/Startup.cs` (lines 334-347)

**Current:**
```csharp
services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "sql", "ready" })
    .AddCheck<LoginHealthCheck>("login",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "login", "ready" })
    .AddDbContextCheck<RogueDbContext>("dbcontext",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "ready" });

services.AddScoped<DatabaseHealthCheck>();
services.AddScoped<LoginHealthCheck>();
```

**Updated:**
```csharp
services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "sql", "ready" })
    .AddCheck<LoginHealthCheck>("login",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "login", "ready" })
    .AddCheck<ConnectionPoolHealthCheck>("connection-pool",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "db", "ready" })
    .AddCheck<IndexHealthCheck>("index-health",
        failureStatus: HealthStatus.Degraded,
        tags: new[] { "db", "ready" })
    .AddDbContextCheck<RogueDbContext>("dbcontext",
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "db", "ready" });

// Register custom health checks for DI
services.AddScoped<DatabaseHealthCheck>();
services.AddScoped<LoginHealthCheck>();
services.AddScoped<ConnectionPoolHealthCheck>();
services.AddScoped<IndexHealthCheck>();
```

---

### Week 3: Database Maintenance

#### SQL Script: Create Required Indexes

**File:** `scripts/sql/create-critical-indexes.sql`

```sql
-- Critical indexes for SoloManager performance
-- Run once during deployment

-- PRIMARY: Email lookup for login (CRITICAL PATH)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Users_EmailId' 
    AND object_id = OBJECT_ID('Users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Users_EmailId 
    ON dbo.Users(EmailId)
    INCLUDE (PasswordHash, IsEnable)
    WITH (FILLFACTOR = 90, PAD_INDEX = ON);
    PRINT 'Created IX_Users_EmailId';
END
ELSE
    PRINT 'IX_Users_EmailId already exists';

-- SECONDARY: Status filtering
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Users_Status' 
    AND object_id = OBJECT_ID('Users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Users_Status
    ON dbo.Users(Status)
    WHERE Status = 1
    WITH (FILLFACTOR = 90);
    PRINT 'Created IX_Users_Status';
END
ELSE
    PRINT 'IX_Users_Status already exists';

-- TERTIARY: IsEnable status
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Users_IsEnable' 
    AND object_id = OBJECT_ID('Users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Users_IsEnable
    ON dbo.Users(IsEnable)
    WHERE IsEnable = 1
    WITH (FILLFACTOR = 90);
    PRINT 'Created IX_Users_IsEnable';
END
ELSE
    PRINT 'IX_Users_IsEnable already exists';

-- Index usage check query
SELECT 
    OBJECT_NAME(i.object_id) as TableName,
    i.name as IndexName,
    ips.avg_fragmentation_in_percent as FragmentationPercent,
    ips.page_count as PageCount,
    CASE 
        WHEN ips.avg_fragmentation_in_percent < 10 THEN 'OK'
        WHEN ips.avg_fragmentation_in_percent < 30 THEN 'Reorganize'
        ELSE 'Rebuild'
    END as Recommendation
FROM sys.dm_db_index_physical_stats(DB_ID(), OBJECT_ID('Users'), NULL, NULL, 'LIMITED') ips
INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
ORDER BY ips.avg_fragmentation_in_percent DESC;
```

---

### Verification Checklist

- [ ] `appsettings.Development.json` has valid connection string
- [ ] `appsettings.json` updated with `Connection Lifetime=300`
- [ ] `Startup.cs` DbContext uses `EnableRetryOnFailure`
- [ ] `DatabaseHealthCheck.cs` implements masking
- [ ] `LoginHealthCheck.cs` uses environment-aware thresholds
- [ ] `ConnectionPoolHealthCheck.cs` created and registered
- [ ] `IndexHealthCheck.cs` created and registered
- [ ] New indexes created in database
- [ ] Health check endpoints tested and return valid JSON
- [ ] No connection string appears in error messages

---

## Testing the Changes

### Test 1: Verify Connection String Configuration

```bash
# Test that Development config loads
cd Rogue.API
dotnet build
```

### Test 2: Check Health Endpoints

```bash
# Test overall health
curl -X GET https://localhost:44365/health

# Test readiness (includes all "ready" tagged checks)
curl -X GET https://localhost:44365/health/ready

# Test liveness (lightweight)
curl -X GET https://localhost:44365/health/live
```

**Expected Response:**
```json
{
  "status": "Healthy",
  "checks": [
    {
      "name": "database",
      "status": "Healthy",
      "description": "Database is healthy",
      "data": {
        "Database": "SoloManager_Dev",
        "Server": "4.151.208.93,1433",
        "UsersTableCount": 45,
        "DurationMs": 12
      }
    },
    {
      "name": "login",
      "status": "Healthy",
      "description": "Login system healthy",
      "data": {
        "ActiveUsers": 38,
        "EnabledUsers": 35,
        "EmailLookupMs": 8.5,
        "TotalDurationMs": 10.2
      }
    },
    {
      "name": "connection-pool",
      "status": "Healthy",
      "description": "Connection pool healthy",
      "data": {
        "OpenConnections": 5,
        "IdleConnections": 3,
        "LockedConnections": 0,
        "PoolUtilization": "5%"
      }
    },
    {
      "name": "index-health",
      "status": "Healthy",
      "description": "All critical indexes healthy",
      "data": {
        "FragmentedIndexes": 0
      }
    }
  ],
  "totalDuration": 0.0456
}
```

### Test 3: Verify Masking

```bash
# Kill the database connection to trigger error
# Should see masked password in response, not actual password
curl -X GET https://localhost:44365/health/ready
```

**Expected (masked):**
```json
{
  "status": "Unhealthy",
  "checks": [
    {
      "name": "database",
      "status": "Unhealthy",
      "description": "Cannot connect to database",
      "data": {
        "ConnectionString": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=***;..."
      }
    }
  ]
}
```

---

## Deployment Notes

### Azure App Service Health Check Integration

Add to your App Service configuration:

```json
{
  "healthCheckPath": "/health/ready",
  "healthCheckInterval": 60,
  "healthCheckTimeout": 10
}
```

### Kubernetes Health Check Integration

If deploying to AKS:

```yaml
livenessProbe:
  httpGet:
    path: /health/live
    port: 443
    scheme: HTTPS
  initialDelaySeconds: 30
  periodSeconds: 10

readinessProbe:
  httpGet:
    path: /health/ready
    port: 443
    scheme: HTTPS
  initialDelaySeconds: 10
  periodSeconds: 5
```

---

**Implementation Status:** Ready for deployment  
**Estimated Effort:** 4 hours (Week 1) + 3 hours (Week 2) + 2 hours (Week 3) = **9 hours total**

