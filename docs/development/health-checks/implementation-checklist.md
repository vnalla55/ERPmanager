# Health Check Implementation Checklist

**Target Completion:** 4 weeks (18 developer hours)  
**Priority:** HIGH  
**Owner:** Backend/SQL Specialist

---

## Week 1: Critical Configuration Fixes (9 hours)

### Task 1.1: Fix Development Connection String

- [ ] Open `Rogue.API/appsettings.Development.json`
- [ ] Add valid connection string (or copy from appsettings.json)
- [ ] Test build: `dotnet build Rogue.API`
- [ ] Test run: `dotnet run --urls "https://localhost:44365"`
- [ ] Verify can connect to database
- [ ] Verify no hardcoded passwords in git (use git-secrets)

**Estimated Time:** 15 minutes  
**Success Criteria:** Application starts without connection string error

---

### Task 1.2: Implement Connection String Masking

**File:** `Rogue.API/HealthChecks/DatabaseHealthCheck.cs`

- [ ] Add MaskConnectionString() method
- [ ] Mask "Password=" and "pwd=" fields
- [ ] Use in exception data (replace full connection string)
- [ ] Test locally: Try health check with invalid connection
- [ ] Verify password not visible in response JSON

**Code Reference:**
```csharp
private string MaskConnectionString()
{
    var connStr = _context.Database.GetConnectionString();
    return Regex.Replace(connStr, @"Password=[^;]+", "Password=***");
}
```

**Estimated Time:** 20 minutes  
**Success Criteria:** Health check response shows "Password=***"

---

### Task 1.3: Update Performance Thresholds to Be Environment-Aware

**File:** `Rogue.API/HealthChecks/LoginHealthCheck.cs`

- [ ] Create PerformanceThresholds class
- [ ] Create GetPerformanceThresholds() method
- [ ] Detect if database is local or network
- [ ] Set thresholds:
  - Local: healthy <50ms, degraded <150ms, unhealthy >150ms
  - Network: healthy <100ms, degraded <300ms, unhealthy >300ms
- [ ] Add configuration option in appsettings.json
- [ ] Test with both local and remote database configs

**Configuration Reference:**
```json
{
  "HealthChecks": {
    "IsNetworkDatabase": true,
    "TestLoginEmail": "admin@solomanager.com"
  }
}
```

**Estimated Time:** 30 minutes  
**Success Criteria:** Thresholds adjust automatically based on environment

---

### Task 1.4: Update Startup.cs DbContext Configuration

**File:** `Rogue.API/Startup.cs` (lines 60-61)

- [ ] Add EnableRetryOnFailure() configuration
- [ ] Set CommandTimeout to 60 seconds
- [ ] Set maxRetryCount to 3
- [ ] Set maxRetryDelay to 5 seconds
- [ ] Test: Force temporary DB connection failure
- [ ] Verify application retries and recovers

**Code Reference:**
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

**Estimated Time:** 15 minutes  
**Success Criteria:** DbContext properly configured with retry policy

---

### Task 1.5: Update appsettings.json with New Parameters

**File:** `Rogue.API/appsettings.json`

- [ ] Add `Connection Lifetime=300` to DefaultConnection
- [ ] Add `Application Name=SoloManager-API` to DefaultConnection
- [ ] Add HealthChecks section with:
  - TestLoginEmail
  - IsNetworkDatabase
  - EmailLookupThresholdMs
- [ ] Verify JSON syntax (use online JSON validator if needed)
- [ ] Test build: `dotnet build Rogue.API`

**Updated Connection String Reference:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=10;Max Pool Size=100;Connection Lifetime=300;Application Name=SoloManager-API;"
  }
}
```

**Estimated Time:** 10 minutes  
**Success Criteria:** Configuration loads without errors

---

### Task 1.6: Test All Week 1 Changes

- [ ] Build solution: `dotnet build`
- [ ] Run API: `dotnet run --urls "https://localhost:44365"`
- [ ] Wait for startup complete (should show "Application started" in logs)
- [ ] Test health endpoint: `curl https://localhost:44365/health`
- [ ] Verify response includes all checks:
  - [ ] database
  - [ ] login
  - [ ] dbcontext
- [ ] Verify response shows proper JSON structure
- [ ] Verify no passwords visible in response
- [ ] Review logs for any warnings
- [ ] Test with invalid connection: verify masking works

**Estimated Time:** 2 hours  
**Success Criteria:** All health checks return Healthy or appropriate status

---

### Task 1.7: Commit and Create Pull Request

- [ ] Stage changes: `git add .`
- [ ] Commit: `git commit -m "fix(health-checks): fix dev connection string, add masking, environment-aware thresholds"`
- [ ] Push to branch: `git push origin feature/health-check-fixes`
- [ ] Create PR with description referencing analysis
- [ ] Request review from:
  - [ ] SQL specialist
  - [ ] Backend specialist
  - [ ] DevOps engineer
- [ ] Address review comments
- [ ] Merge after approval

**Estimated Time:** 1 hour  
**Success Criteria:** PR merged to main branch

---

## Week 2: Enhanced Monitoring (4 hours)

### Task 2.1: Create ConnectionPoolHealthCheck

**File:** Create `Rogue.API/HealthChecks/ConnectionPoolHealthCheck.cs`

- [ ] Create new file with IHealthCheck implementation
- [ ] Query sys.dm_exec_sessions for connection stats
- [ ] Track: TotalConnections, OpenConnections, IdleConnections, LockedConnections
- [ ] Set thresholds:
  - Healthy: <70% open connections
  - Degraded: 70-90% open
  - Unhealthy: >90% open
- [ ] Add logging for troubleshooting
- [ ] Add recommendation text

**Reference:** See `HEALTH_CHECK_IMPLEMENTATION_GUIDE.md` for full code

**Estimated Time:** 1.5 hours  
**Success Criteria:** Health check compiles and returns pool statistics

---

### Task 2.2: Create IndexHealthCheck

**File:** Create `Rogue.API/HealthChecks/IndexHealthCheck.cs`

- [ ] Create new file with IHealthCheck implementation
- [ ] Query sys.dm_db_index_physical_stats for fragmentation
- [ ] Monitor critical tables: Users, Customers, Projects, JobTickets
- [ ] Set thresholds:
  - Healthy: <10% fragmentation
  - Degraded: 10-30% fragmentation
  - Unhealthy: >30% fragmentation
- [ ] Return fragmented index details with recommendations
- [ ] Add logging for alerts

**Reference:** See `HEALTH_CHECK_IMPLEMENTATION_GUIDE.md` for full code

**Estimated Time:** 1.5 hours  
**Success Criteria:** Health check compiles and reports fragmentation

---

### Task 2.3: Register New Health Checks in Startup.cs

**File:** `Rogue.API/Startup.cs` (lines 334-347)

- [ ] Register ConnectionPoolHealthCheck:
  ```csharp
  .AddCheck<ConnectionPoolHealthCheck>("connection-pool",
      failureStatus: HealthStatus.Degraded,
      tags: new[] { "db", "ready" })
  ```
- [ ] Register IndexHealthCheck:
  ```csharp
  .AddCheck<IndexHealthCheck>("index-health",
      failureStatus: HealthStatus.Degraded,
      tags: new[] { "db", "ready" })
  ```
- [ ] Add to services:
  ```csharp
  services.AddScoped<ConnectionPoolHealthCheck>();
  services.AddScoped<IndexHealthCheck>();
  ```
- [ ] Build: `dotnet build`
- [ ] Verify no compilation errors

**Estimated Time:** 15 minutes  
**Success Criteria:** Both new checks compile without errors

---

### Task 2.4: Test Enhanced Health Checks

- [ ] Run API: `dotnet run`
- [ ] Test health endpoint: `curl https://localhost:44365/health/ready`
- [ ] Verify response includes 4 checks:
  - [ ] database
  - [ ] login
  - [ ] connection-pool
  - [ ] index-health
- [ ] Verify each check returns proper structure:
  - [ ] status field
  - [ ] description field
  - [ ] data field with relevant metrics
- [ ] Review connection pool stats (should show <10 open)
- [ ] Review index fragmentation (should show 0 or low percentage)
- [ ] Test error handling: simulate pool exhaustion
- [ ] Verify appropriate status returned

**Estimated Time:** 1 hour  
**Success Criteria:** All 4 health checks returning valid responses

---

### Task 2.5: Commit Enhanced Monitoring

- [ ] Stage new files: `git add Rogue.API/HealthChecks/`
- [ ] Stage Startup.cs changes: `git add Rogue.API/Startup.cs`
- [ ] Commit: `git commit -m "feat(health-checks): add connection pool and index health checks"`
- [ ] Push: `git push origin feature/health-check-improvements`
- [ ] Create/update PR with details of new checks
- [ ] Request review

**Estimated Time:** 30 minutes  
**Success Criteria:** Changes reviewed and merged

---

## Week 3: Database Optimization (3 hours)

### Task 3.1: Verify Required Indexes Exist

**Database:** SoloManager_Dev

- [ ] Connect to SQL Server: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar`
- [ ] Query existing indexes on Users table:
  ```sql
  SELECT name, type_desc, is_unique 
  FROM sys.indexes 
  WHERE object_id = OBJECT_ID('Users')
  ORDER BY name;
  ```
- [ ] Check if these indexes exist:
  - [ ] IX_Users_EmailId (CRITICAL)
  - [ ] IX_Users_Status
  - [ ] IX_Users_IsEnable
- [ ] Record results (for Task 3.2)

**Estimated Time:** 15 minutes  
**Success Criteria:** Know which indexes are missing

---

### Task 3.2: Create Missing Indexes

**File:** `scripts/sql/create-critical-indexes.sql` (create new)

- [ ] Create file with SQL to create missing indexes
- [ ] Include checks for existence (IF NOT EXISTS)
- [ ] Create IX_Users_EmailId:
  ```sql
  CREATE NONCLUSTERED INDEX IX_Users_EmailId 
  ON dbo.Users(EmailId)
  INCLUDE (PasswordHash, IsEnable)
  WITH (FILLFACTOR = 90, PAD_INDEX = ON);
  ```
- [ ] Create IX_Users_Status (filtered to Status=1)
- [ ] Create IX_Users_IsEnable (filtered to IsEnable=1)
- [ ] Execute in SQL Server
- [ ] Verify creation with query from Task 3.1

**Estimated Time:** 45 minutes  
**Success Criteria:** All critical indexes created and visible in sys.indexes

---

### Task 3.3: Verify Index Performance

**Database:** SoloManager_Dev

- [ ] Query index fragmentation:
  ```sql
  SELECT 
      i.name as IndexName,
      ips.avg_fragmentation_in_percent
  FROM sys.dm_db_index_physical_stats(DB_ID(), OBJECT_ID('Users'), NULL, NULL, 'LIMITED') ips
  INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
  WHERE i.name LIKE 'IX_Users_%'
  ORDER BY i.name;
  ```
- [ ] Verify fragmentation is 0% (new indexes)
- [ ] Run performance test:
  ```sql
  -- Should execute in <10ms with index
  SELECT EmailId, PasswordHash FROM Users WHERE EmailId = 'admin@solomanager.com';
  ```
- [ ] Check execution plan (should show Index Seek)

**Estimated Time:** 30 minutes  
**Success Criteria:** Email lookup uses Index Seek and completes in <10ms

---

### Task 3.4: Create Index Maintenance Script

**File:** `scripts/sql/index-maintenance.sql` (create new)

- [ ] Create stored procedure sp_IndexMaintenance
- [ ] Include logic to:
  - [ ] Query fragmented indexes (>10%)
  - [ ] Rebuild if >30% fragmented
  - [ ] Reorganize if 10-30% fragmented
  - [ ] Log actions for audit
- [ ] Test procedure:
  ```sql
  EXEC sp_IndexMaintenance;
  ```
- [ ] Verify it runs without errors

**Estimated Time:** 30 minutes  
**Success Criteria:** Stored procedure created and executes successfully

---

### Task 3.5: Schedule Index Maintenance via Hangfire

**File:** `Rogue.API/Helpers/SchedulingHelper.cs`

- [ ] Find RunCronJobs() method
- [ ] Add new recurring job:
  ```csharp
  RecurringJob.AddOrUpdate(
      "index-maintenance",
      () => ExecuteStoredProcedure("sp_IndexMaintenance"),
      Cron.Weekly(DayOfWeek.Sunday, 2));  // Sunday 2am
  ```
- [ ] Test: Manually trigger job via Hangfire dashboard
- [ ] Verify sp_IndexMaintenance executes successfully
- [ ] Check `/hangfire` dashboard shows job scheduled

**Estimated Time:** 30 minutes  
**Success Criteria:** Index maintenance scheduled and working

---

### Task 3.6: Verify Performance Improvement

**Local:** Rogue.API running

- [ ] Test health check endpoint: `curl https://localhost:44365/health/ready`
- [ ] Check login health check output:
  ```json
  {
    "name": "login",
    "data": {
      "EmailLookupMs": 8.5  // Should be <15ms
    }
  }
  ```
- [ ] Compare before/after:
  - [ ] Before: Unknown (no baseline)
  - [ ] After: 5-10ms expected with index
- [ ] Test index health check:
  ```json
  {
    "name": "index-health",
    "status": "Healthy"
  }
  ```

**Estimated Time:** 30 minutes  
**Success Criteria:** Email lookup shows <15ms, indexes healthy

---

### Task 3.7: Commit Database Changes

- [ ] Create feature branch: `feature/database-optimization`
- [ ] Add SQL scripts to git
- [ ] Commit: `git commit -m "feat(database): create critical indexes and maintenance job"`
- [ ] Push: `git push origin feature/database-optimization`
- [ ] Create PR
- [ ] Get DBA approval before merging
- [ ] Include in deployment to staging first

**Estimated Time:** 30 minutes  
**Success Criteria:** Database changes reviewed and tracked in git

---

## Week 4: Testing Infrastructure (2 hours)

### Task 4.1: Create Test Database

**Database Admin Action**

- [ ] Create new database SoloManager_Test:
  ```sql
  CREATE DATABASE SoloManager_Test
  ON PRIMARY (
      NAME = SoloManager_Test_data,
      FILENAME = 'C:\SQL\SoloManager_Test.mdf',
      SIZE = 100MB,
      FILEGROWTH = 10MB
  );
  ```
- [ ] Verify creation
- [ ] Set recovery model to SIMPLE (for testing)

**Estimated Time:** 15 minutes  
**Success Criteria:** SoloManager_Test database exists and is empty

---

### Task 4.2: Update Test Connection String

**File:** `Rogue.API.Tests/appsettings.json` (create if missing)

- [ ] Create file with test configuration
- [ ] Add test connection string:
  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Test;User Id=solodevuser;Password=1careStar;Min Pool Size=0;Max Pool Size=10;"
    }
  }
  ```
- [ ] Verify JSON syntax

**Estimated Time:** 10 minutes  
**Success Criteria:** Test configuration exists and is valid

---

### Task 4.3: Create DatabaseFixture for Test Reset

**File:** `Rogue.API.Tests/Fixtures/DatabaseFixture.cs` (create new)

- [ ] Create class implementing IAsyncLifetime
- [ ] Implement InitializeAsync():
  - [ ] Delete test database schema
  - [ ] Recreate schema (apply migrations)
  - [ ] Seed minimal test data
- [ ] Implement DisposeAsync():
  - [ ] Clean up database connections
  - [ ] Optional: delete test database
- [ ] Make available to tests via XUnit fixture

**Estimated Time:** 45 minutes  
**Success Criteria:** Tests can reset database between runs

---

### Task 4.4: Add Health Check Integration Tests

**File:** `Rogue.API.Tests/Integration/HealthCheckTests.cs` (create new)

- [ ] Test DatabaseHealthCheck:
  - [ ] Verify returns Healthy with valid connection
  - [ ] Verify returns Unhealthy with invalid connection
  - [ ] Verify connection string is masked
- [ ] Test LoginHealthCheck:
  - [ ] Verify returns Healthy with active users
  - [ ] Verify email lookup performance <150ms
  - [ ] Verify returns Unhealthy with no users
- [ ] Test ConnectionPoolHealthCheck:
  - [ ] Verify returns pool statistics
- [ ] Test IndexHealthCheck:
  - [ ] Verify no fragmented indexes on fresh DB

**Estimated Time:** 30 minutes  
**Success Criteria:** Integration tests pass locally

---

### Task 4.5: Run Full Test Suite

- [ ] Build test project: `dotnet build Rogue.API.Tests`
- [ ] Run all tests: `dotnet test Rogue.API.Tests`
- [ ] Run health check tests specifically: `dotnet test Rogue.API.Tests --filter "HealthCheck"`
- [ ] Verify all pass
- [ ] Check code coverage: `dotnet test --collect:"XPlat Code Coverage"`
- [ ] Aim for >95% coverage on health checks

**Estimated Time:** 1 hour  
**Success Criteria:** All tests pass, coverage >95%

---

### Task 4.6: Commit Testing Infrastructure

- [ ] Create fixtures directory
- [ ] Add DatabaseFixture.cs
- [ ] Add HealthCheckTests.cs
- [ ] Add/update appsettings.json in test project
- [ ] Commit: `git commit -m "test(health-checks): add integration tests and database fixture"`
- [ ] Push: `git push origin feature/test-infrastructure`
- [ ] Create PR for review

**Estimated Time:** 30 minutes  
**Success Criteria:** Test infrastructure reviewed and merged

---

## Final Verification (Before Merge)

### Pre-Merge Checklist

- [ ] All 4 weeks of tasks completed
- [ ] Code review approved by 2+ reviewers
- [ ] All tests passing locally: `dotnet test`
- [ ] Code coverage >95% on health checks
- [ ] No hardcoded secrets in code
- [ ] No console.WriteLine() statements left in code
- [ ] All connection strings from configuration (never hardcoded)
- [ ] Health check endpoints tested manually
- [ ] Performance targets met:
  - [ ] /health/ready completes in <200ms
  - [ ] Email lookup <150ms
  - [ ] Connection pool check <50ms
  - [ ] Index health check <100ms
- [ ] Logging working: check `Logs/log-*.txt`
- [ ] No unhandled exceptions in logs
- [ ] Database changes (indexes, procedures) applied to dev DB
- [ ] All documentation updated

---

## Deployment Checklist

### Pre-Deployment (To Staging)

- [ ] All PRs merged to main branch
- [ ] Build passes in CI/CD pipeline
- [ ] All tests pass in CI
- [ ] Security scan passed (no secrets exposed)
- [ ] Code review approved

### Deployment (To Staging)

- [ ] Deploy to staging environment
- [ ] Wait for application to start (check logs)
- [ ] Test health endpoints:
  - [ ] `GET /health` returns Healthy
  - [ ] `GET /health/ready` includes all 4 checks
  - [ ] `GET /health/live` responds instantly
- [ ] Test login with email lookup:
  - [ ] Email lookup completes in <150ms
  - [ ] Login authentication succeeds
- [ ] Monitor for errors (first 5 minutes critical)
- [ ] Check Hangfire dashboard for index maintenance job
- [ ] Verify database indexes created successfully

### Post-Deployment Monitoring (24 Hours)

- [ ] Check health check frequency:
  - [ ] No exceptions in logs
  - [ ] All checks returning expected status
- [ ] Monitor email lookup performance:
  - [ ] Average <50ms (should be better with index)
  - [ ] P95 <150ms
  - [ ] No spikes >300ms
- [ ] Check connection pool utilization:
  - [ ] Average <10 open connections
  - [ ] Peak <25 open
  - [ ] No leaks (stable over time)
- [ ] Verify index maintenance didn't cause issues:
  - [ ] No performance regression
  - [ ] Maintenance completed successfully

### Rollback Plan (If Issues)

If critical issues:

1. **Option 1: Disable new checks** (30 seconds)
   - Comment out new checks in Startup.cs
   - Redeploy

2. **Option 2: Revert to previous version** (2 minutes)
   - Git revert
   - Redeploy

3. **Option 3: Restore indexes** (if index caused performance issues)
   ```sql
   DROP INDEX IX_Users_EmailId ON Users;
   ```

---

## Success Criteria (Final)

- [x] Week 1: Critical fixes - connection string, masking, thresholds
- [x] Week 2: Monitoring - connection pool and index health checks
- [x] Week 3: Optimization - indexes created, maintenance scheduled
- [x] Week 4: Testing - test database, integration tests
- [x] Deployment: Staged to staging, monitored 24 hours
- [x] All health checks return Healthy
- [x] Performance targets met
- [x] No security issues
- [x] Documentation complete
- [x] Team trained on health check endpoints

---

## Team Sign-Off

| Role | Name | Approval | Date |
|------|------|----------|------|
| Backend Lead | | ☐ | |
| SQL DBA | | ☐ | |
| DevOps Lead | | ☐ | |
| Project Manager | | ☐ | |

---

**Last Updated:** 2025-11-17  
**Status:** Ready for Implementation  
**Total Estimated Effort:** 18 developer hours (2.25 days)

---

## Quick Reference: Week by Week

### Week 1 (9 hours): Make It Work
- Fix connection string ✓
- Add password masking ✓
- Update thresholds ✓
- Add retry policy ✓

### Week 2 (4 hours): Add Visibility
- Connection pool health check ✓
- Index fragmentation health check ✓
- Register and test ✓

### Week 3 (3 hours): Optimize
- Create required indexes ✓
- Schedule index maintenance ✓
- Verify performance ✓

### Week 4 (2 hours): Test
- Create test database ✓
- Write integration tests ✓
- Run full test suite ✓

---

**Print this checklist and track progress daily!**
