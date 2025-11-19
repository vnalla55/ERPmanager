# Automated Testing Guide - SoloManager

**Created:** 2025-11-17
**Purpose:** Runtime database testing + automated login testing after code/DB changes

---

## 🎯 Quick Start (30 seconds)

### Test Everything After Code Changes:
```powershell
.\scripts\test-after-changes.ps1
```

**What it does:**
1. ✅ Compilation test (like `dotnet build`)
2. ✅ Runtime database test (connectivity + table mappings)
3. ✅ Automated login test (full login workflow)
4. ✅ Summary report with pass/fail

---

## 📋 Three Types of Automated Tests

### 1. Runtime Database Health Checks (2-3 seconds)

**When to use:** After ANY code or database change

**How to test:**
```bash
# Start API
cd Rogue.API
dotnet run --urls https://localhost:44365

# In another terminal:
curl https://localhost:44365/health/ready
```

**Expected response:**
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
        "Server": "4.151.208.93",
        "UsersTableCount": 145
      },
      "duration": 45.2
    },
    {
      "name": "login",
      "status": "Healthy",
      "description": "Login system healthy",
      "data": {
        "ActiveUsers": 120,
        "EnabledUsers": 118,
        "EmailLookupDurationMs": 12.5
      },
      "duration": 23.8
    }
  ],
  "totalDuration": 89.3
}
```

**What it tests:**
- ✅ Database connectivity
- ✅ Users table exists and is accessible
- ✅ Table mapping is correct (Users not User)
- ✅ Email lookup performance (<200ms = healthy, <500ms = degraded)
- ✅ Active users count
- ✅ Login system readiness

---

### 2. Automated Login Integration Tests (10-15 seconds)

**When to use:** Before deploying login-related changes

**How to test:**
```bash
cd Rogue.API.Tests
dotnet test --filter "Category=Integration"
```

**Test cases included:**
1. ✅ Login with valid credentials → Returns 200 + JWT token
2. ✅ Login with invalid password → Returns error
3. ✅ Login with non-existent email → Returns error
4. ✅ Login with whitespace in email → Succeeds (email trimming)
5. ✅ Login without email → Returns 400 BadRequest
6. ✅ Database Users table accessible
7. ✅ Table mapping uses "Users" not "User"

**Expected output:**
```
Starting test execution, please wait...
A total of 7 tests ran, all passed!

Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 12.4523 Seconds
```

---

### 3. Full Automated Test Suite (20-30 seconds)

**When to use:** Before ANY deployment (CI/CD pipeline)

**How to test:**
```powershell
.\scripts\test-after-changes.ps1
```

**Output:**
```
========================================
AUTOMATED POST-CHANGE TESTING
========================================

[1/4] COMPILATION TEST
Running: dotnet build --configuration Release
✅ COMPILATION PASSED (0 errors)

[2/4] RUNTIME DATABASE TEST
Testing database connectivity and table mappings...
Waiting for API to start...
  ✅ database: Healthy (45ms)
  ✅ login: Healthy (24ms)
  ✅ dbcontext: Healthy (12ms)
✅ RUNTIME DATABASE TEST PASSED
   - Database connectivity: OK
   - Table mappings: OK
   - Login system: OK

[3/4] AUTOMATED LOGIN TEST
Running integration tests...
✅ AUTOMATED LOGIN TEST PASSED (7 tests)

[4/4] TEST SUMMARY

========================================
✅ ALL TESTS PASSED
========================================
Duration: 28.45 seconds

Safe to deploy! ✈️
```

---

## 🔧 Setup Instructions

### 1. Install NuGet Packages

**Rogue.API.csproj:**
```xml
<PackageReference Include="Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore" Version="6.0.0" />
```

**Rogue.API.Tests.csproj:**
```xml
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.0.0" />
<PackageReference Include="xunit" Version="2.4.1" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.4.3" />
```

### 2. Restore Packages
```bash
cd Rogue.API
dotnet restore

cd ../Rogue.API.Tests
dotnet restore
```

### 3. Build Test Project
```bash
cd Rogue.API.Tests
dotnet build
```

---

## 📊 Health Check Endpoints

### Available Endpoints:

| Endpoint | Purpose | Speed | Use Case |
|----------|---------|-------|----------|
| `/health` | Basic health | <50ms | Kubernetes liveness |
| `/health/ready` | Full readiness | <200ms | Load balancer ready check |
| `/health/live` | Lightweight | <10ms | Container orchestration |

### Example Usage:

**Basic health check:**
```bash
curl https://localhost:44365/health
# Response: Healthy
```

**Detailed readiness check:**
```bash
curl https://localhost:44365/health/ready | jq
```

**Response:**
```json
{
  "status": "Healthy",
  "checks": [...],
  "totalDuration": 89.3
}
```

---

## 🚀 CI/CD Integration

### GitHub Actions Example:

```yaml
name: Test After Changes

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]

jobs:
  test:
    runs-on: windows-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET 6
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 6.0.x

    - name: Run Automated Tests
      run: .\scripts\test-after-changes.ps1

    - name: Upload Test Results
      if: failure()
      uses: actions/upload-artifact@v3
      with:
        name: test-results
        path: TestResults/
```

### Azure DevOps Example:

```yaml
trigger:
- main
- develop

pool:
  vmImage: 'windows-latest'

steps:
- task: UseDotNet@2
  inputs:
    version: '6.0.x'

- powershell: |
    .\scripts\test-after-changes.ps1
  displayName: 'Run Automated Tests'

- task: PublishTestResults@2
  condition: succeededOrFailed()
  inputs:
    testResultsFormat: 'XUnit'
    testResultsFiles: '**/TestResults/*.xml'
```

---

## 🐛 Troubleshooting

### Health Check Returns "Unhealthy"

**Error:** `Invalid object name 'User'`

**Fix:** Table mapping is wrong in RogueDbContext.cs
```csharp
// Wrong:
modelBuilder.Entity<User>().ToTable("User");

// Correct:
modelBuilder.Entity<User>().ToTable("Users");
```

---

### Integration Tests Fail with "Cannot connect to database"

**Fix:** Update connection string in appsettings.Development.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;..."
  }
}
```

---

### Test Script Hangs on "Waiting for API to start"

**Possible causes:**
1. Port 44365 already in use
2. Database not accessible
3. Compilation errors

**Fix:**
```powershell
# Check port usage
netstat -ano | findstr 44365

# Test database connectivity
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "SELECT COUNT(*) FROM Users"

# Run build first
cd Rogue.API
dotnet build
```

---

## 📈 Performance Benchmarks

**Expected performance:**

| Test Type | Duration | Status |
|-----------|----------|--------|
| Compilation | 5-10s | Normal |
| Health checks | 2-3s | ✅ Excellent |
| Integration tests | 10-15s | ✅ Good |
| Full suite | 20-30s | ✅ Acceptable |

**Warning thresholds:**
- Email lookup > 200ms = DEGRADED
- Email lookup > 500ms = UNHEALTHY
- Total health check > 1s = Needs optimization

---

## 🔐 Security Considerations

**Health check endpoints:**
- ✅ Enable in Development/Staging
- ⚠️ Consider authentication in Production
- ✅ Don't expose connection strings in responses

**Test data:**
- ✅ Use dedicated test database
- ✅ Don't hardcode real passwords in tests
- ✅ Clean up test data after runs

---

## 📚 Further Reading

- [ASP.NET Core Health Checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks)
- [xUnit Testing Best Practices](https://xunit.net/docs/getting-started/netcore/cmdline)
- [Integration Testing in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)

---

## 🎓 Training Your Team

**For developers:**
1. Run `.\scripts\test-after-changes.ps1` before EVERY commit
2. Fix health check issues immediately (blocking issues)
3. Keep integration tests passing (quality gate)

**For QA:**
1. Use `/health/ready` to verify deployment readiness
2. Run integration tests as smoke tests
3. Report health check failures to dev team

**For DevOps:**
1. Integrate test script into CI/CD pipeline
2. Configure health checks in load balancers
3. Set up monitoring alerts for health check failures

---

**Version:** 1.0
**Last Updated:** 2025-11-17
**Maintained By:** Development Team

