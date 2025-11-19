# Integration Testing Quick Start (5-Minute Setup)

**Status:** Your tests are failing due to missing configuration, not architectural problems.

**Root Cause:** `appsettings.Development.json` overrides connection string and JWT secret with EMPTY values.

---

## The Problem Visualized

```
Production Config (appsettings.json):
  ✅ Connection String: "Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
  ✅ JWT Secret: "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"

Development Override (appsettings.Development.json):
  ❌ Connection String: "" (EMPTY - overrides above!)
  ❌ JWT Secret: "" (EMPTY - overrides above!)

Result:
  Startup.cs loads both files
  → Development file OVERWRITES production values
  → Empty values cause Startup.ConfigureServices() to throw exception
  → Tests fail before any HTTP request is made
```

---

## The Fix (4 Files to Create)

### File 1: `Rogue.API/appsettings.Test.json`

```json
{
  "AppSettings": {
    "Secret": "test-secret-key-minimum-32-characters-required-for-hs256--"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Test;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;"
  },
  "Env": "TEST",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  },
  "SyncSoloDataToQuickBook": false,
  "SyncQuickBookPeriodicallyEnable": false,
  "SyncQuickBookWebHookEnable": false,
  "SyncBillDotComPeriodicallyEnable": false
}
```

### File 2: `Rogue.API.Tests/Fixtures/TestWebApplicationFactory.cs`

```csharp
using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    public class TestWebApplicationFactory : WebApplicationFactory<Startup>
    {
        private const string TestConnectionString =
            "Server=4.151.208.93,1433;" +
            "Database=SoloManager_Test;" +
            "User Id=solodevuser;" +
            "Password=1careStar;" +
            "MultipleActiveResultSets=True;" +
            "TrustServerCertificate=True;" +
            "Connection Timeout=30;";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder
                .UseEnvironment("Test")
                .ConfigureServices(services =>
                {
                    var descriptor = services.FirstOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<RogueDbContext>));

                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<RogueDbContext>(options =>
                        options.UseSqlServer(TestConnectionString));

                    var serviceProvider = services.BuildServiceProvider();
                    using (var scope = serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider
                            .GetRequiredService<RogueDbContext>();

                        dbContext.Database.EnsureDeleted();
                        dbContext.Database.EnsureCreated();
                        SeedTestData(dbContext);
                    }
                });
        }

        private static void SeedTestData(RogueDbContext dbContext)
        {
            if (dbContext.Users.Any(u => u.EmailId == "demo@savagegroupllc.com"))
                return;

            var testUser = new User
            {
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt",
                FirstName = "Demo",
                LastName = "User",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            dbContext.Users.Add(testUser);
            dbContext.SaveChanges();
        }
    }
}
```

### File 3: `Rogue.API.Tests/Fixtures/TestDataBuilder.cs`

```csharp
using System;
using System.Collections.Generic;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    public static class TestDataBuilder
    {
        public static User CreateTestUser(
            string email = "demo@savagegroupllc.com",
            string password = "Globalmgmt",
            bool isActive = true)
        {
            return new User
            {
                EmailId = email,
                Password = password,
                FirstName = "Test",
                LastName = "User",
                IsActive = isActive,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
```

### File 4: Update `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`

Replace the entire file. See INTEGRATION_TEST_IMPLEMENTATION_GUIDE.md for full code.

**Key Change (Line 21):**
```csharp
// OLD:
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Startup>>

// NEW:
public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
```

---

## Setup Steps

```bash
# Step 1: Create test database
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar \
  -Q "CREATE DATABASE SoloManager_Test"

# Step 2: Create 4 files listed above
# (Use code provided above or see INTEGRATION_TEST_IMPLEMENTATION_GUIDE.md)

# Step 3: Run tests
cd Rogue.API.Tests
dotnet test --filter "Category=Integration"

# Expected result:
# Test Run Successful.
# Total tests: 7
#      Passed: 7
#      Failed: 0
```

---

## What Changed & Why

| Component | Before | After | Why |
|-----------|--------|-------|-----|
| **Environment** | Development (default) | Test (custom) | Avoid overriding config |
| **Connection String** | Empty (from .Development.json) | Valid (from .Test.json) | Connect to test DB |
| **JWT Secret** | Empty (from .Development.json) | Valid (from .Test.json) | Generate tokens |
| **Test Data** | Manual setup needed | Auto-seeded | Consistent test data |
| **WebApplicationFactory** | Default (generic) | Custom (specific) | Full control |
| **Database** | SoloManager_Dev | SoloManager_Test | Data isolation |

---

## Root Cause Explanation

**Why Tests Fail:**

1. `dotnet test` runs in environment (default: Development)
2. Startup.cs loads configuration in order:
   - appsettings.json (base config - HAS values)
   - appsettings.{Environment}.json (overrides)
3. If Environment=Development:
   - appsettings.Development.json loads (HAS EMPTY values)
   - Empty values OVERRIDE base values
4. Startup.ConfigureServices() validates JWT secret (Line 184):
   ```csharp
   if (string.IsNullOrWhiteSpace(jwtSecret))
       throw InvalidOperationException("JWT Secret not configured");
   ```
5. Exception thrown → Startup fails → Tests never run

**How Custom Factory Fixes It:**

1. Custom WebApplicationFactory forces Environment=Test
2. Startup.cs loads:
   - appsettings.json (HAS values)
   - appsettings.Test.json (overrides WITH values)
3. Configuration complete → Startup succeeds → Tests run

---

## Verification Checklist

- [ ] Created `appsettings.Test.json` with valid secret and connection string
- [ ] Created `SoloManager_Test` database
- [ ] Created `TestWebApplicationFactory.cs` in Fixtures folder
- [ ] Created `TestDataBuilder.cs` in Fixtures folder
- [ ] Updated `LoginIntegrationTests.cs` to use `TestWebApplicationFactory`
- [ ] Run `dotnet test --filter "Category=Integration"`
- [ ] All 7 tests pass

---

## Common Mistakes to Avoid

❌ **Don't:** Put `appsettings.Test.json` in test project folder
✅ **Do:** Put it in `Rogue.API/` main project folder

❌ **Don't:** Forget to create `SoloManager_Test` database
✅ **Do:** Create database before running tests

❌ **Don't:** Copy `appsettings.Development.json` as template
✅ **Do:** Create fresh `appsettings.Test.json` with valid values

❌ **Don't:** Use default `WebApplicationFactory<Startup>`
✅ **Do:** Use custom `TestWebApplicationFactory`

❌ **Don't:** Change test environment back to Development
✅ **Do:** Keep custom factory forcing environment="Test"

---

## Files Reference

| File | Purpose | Status |
|------|---------|--------|
| `appsettings.Test.json` | Test configuration | ❌ Create |
| `TestWebApplicationFactory.cs` | Custom factory for test setup | ❌ Create |
| `TestDataBuilder.cs` | Test data builder | ❌ Create |
| `LoginIntegrationTests.cs` | Updated tests | ❌ Update |

---

## Quick Commands

```bash
# Run all integration tests
dotnet test --filter "Category=Integration"

# Run specific test
dotnet test --filter "Name=Login_ValidCredentials_ReturnsSuccessAndToken"

# Run with detailed output
dotnet test --filter "Category=Integration" --verbosity detailed

# Watch mode (auto-rerun)
dotnet watch test

# Check test database exists
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar \
  -Q "SELECT name FROM sys.databases WHERE name='SoloManager_Test'"
```

---

## Support

See `INTEGRATION_TEST_ARCHITECTURE_REVIEW.md` for comprehensive analysis.
See `INTEGRATION_TEST_IMPLEMENTATION_GUIDE.md` for detailed step-by-step setup with troubleshooting.

**Status:** Ready to implement - All information provided above
**Estimated Time:** 30 minutes (5 minutes to create files + 25 minutes to test)
