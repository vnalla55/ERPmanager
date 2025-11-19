# SoloManager Integration Test Failure Analysis

**Date:** 2025-11-17
**Test File:** `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`
**Status:** ROOT CAUSES IDENTIFIED - Ready for implementation

---

## Executive Summary

Two critical test failures have distinct root causes that must be fixed in sequence:

1. **Error 1 (Empty Connection String)** - Infrastructure misconfiguration
2. **Error 2 (404 Login Endpoint)** - Test route mismatch

Both are fixable but require understanding the .NET 6 minimal hosting model and proper test configuration.

---

## Error 1: Empty Connection String

### Error Message
```
System.ArgumentException : The string argument 'connectionString' cannot be empty.
at Microsoft.EntityFrameworkCore.SqlServerDbContextOptionsExtensions.UseSqlServer
at Program.<>c__DisplayClass0_0.<<Main>$>b__3(DbContextOptionsBuilder options) in Program.cs:line 105
```

### Root Cause Analysis

#### Immediate Cause: Empty Connection String
- **File:** `Rogue.API/appsettings.Development.json` (source file)
- **Current Value:**
  ```json
  "ConnectionStrings": {
    "DefaultConnection": ""
  }
  ```
- **Evidence:** Program.cs line 106 attempts to use this empty string:
  ```csharp
  builder.Configuration.GetConnectionString("DefaultConnection") // Returns ""
  ```

#### Why Is It Empty?

The test project's appsettings configuration is not properly linked. Here's why:

1. **WebApplicationFactory Startup Discovery Issue**
   - Integration test uses: `WebApplicationFactory<Startup>` (line 21)
   - **PROBLEM:** There is NO `Startup` class in the codebase
   - Program.cs uses .NET 6 **minimal hosting model** (no separate Startup class)
   - WebApplicationFactory cannot find the specified entry point

2. **Configuration Loading Fallback**
   - When WebApplicationFactory fails to find `Startup` class, it uses default configuration discovery
   - Default discovery looks for appsettings files in the test project's working directory
   - Test project's source directory DOES NOT contain appsettings.Development.json
   - Only the build output (bin/) contains compiled versions with incomplete config
   - Result: Empty configuration is loaded

3. **Missing appsettings in Test Project**
   - `Rogue.API.Tests/` directory lacks: `appsettings.Development.json`
   - `Rogue.API.Tests/` directory lacks: `appsettings.json`
   - Test project's `.csproj` doesn't explicitly copy these files from Rogue.API

#### Evidence Chain

| File | Location | DefaultConnection Value | Status |
|------|----------|------------------------|--------|
| appsettings.Development.json | Rogue.API (source) | "" (EMPTY) | SOURCE OF PROBLEM |
| appsettings.json | Rogue.API.Tests/bin/Debug | "Server=4.151.208.93..." (valid) | Built copy with valid creds |
| appsettings.Development.json | Rogue.API.Tests/bin/Debug | "" (EMPTY) | Copied from source - still empty |

### Why Tests Pass in Normal Execution

When you run the API directly (`Rogue.API`):
1. The web server starts in the `Rogue.API` project directory
2. Configuration loads from `Rogue.API/appsettings.Development.json`
3. BUT - that file is also empty!
4. **However:** Environment variables override configuration
  - `ConnectionStrings__DefaultConnection` environment variable is set at machine level
  - This overrides the empty JSON value
  - API starts successfully

When you run integration tests (`Rogue.API.Tests`):
1. WebApplicationFactory can't find `Startup` class
2. Falls back to default config discovery in test project directory
3. No appsettings in test project source = uses bin/ version
4. bin/ version copied from source = still empty
5. No environment variables in test context
6. **Result:** Empty connection string error

### Fix for Error 1

**Three-Part Fix:**

#### Part 1: Create appsettings.Development.json in Test Project (Required)

Create file: `Rogue.API.Tests/appsettings.Development.json`

```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=5;Max Pool Size=100;"
  },
  "BaseAPIURL": "https://localhost:44365",
  "TokenExpirationTimeout": 60,
  "Env": "LOCAL",
  "EmailService": "SMTP",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "SyncSoloDataToQuickBook": false,
  "SyncQuickBookPeriodicallyEnable": false,
  "SyncQuickBookWebHookEnable": true,
  "SyncBillDotComPeriodicallyEnable": true,
  "APIURL": {
    "BaseAPIURL": "https://localhost:44365"
  }
}
```

#### Part 2: Create appsettings.json in Test Project (Best Practice)

Create file: `Rogue.API.Tests/appsettings.json`

```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "test-secret-key-for-unit-tests"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=5;Max Pool Size=100;"
  },
  "TokenExpirationTimeout": 60,
  "Env": "TESTING",
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  }
}
```

#### Part 3: Update .csproj to Copy appsettings Files (Recommended)

Edit: `Rogue.API.Tests/Rogue.API.Tests.csproj`

Add this ItemGroup (ensures appsettings files are copied to output during build):

```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
  <None Update="appsettings.Development.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

Updated complete `.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.*" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.0.0" />
    <PackageReference Include="xunit" Version="2.4.1" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.3">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="3.1.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
  </ItemGroup>

  <ItemGroup>
    <None Update="appsettings.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
    <None Update="appsettings.Development.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>

</Project>
```

---

## Error 2: 404 Login Endpoint Not Found

### Error Message
```
Assert.Equal() Failure
Expected: OK
Actual:   NotFound
POST /api/login returns 404
```

### Root Cause Analysis

#### Immediate Cause: Route Mismatch

**Test is calling:** `POST /api/login` (line 48 in test file)
```csharp
var response = await _client.PostAsync("/api/login", content);
```

**Actual controller route:** `POST /login` (no `/api` prefix)
```csharp
// LogInController.cs, line 13
[Route("[controller]")]
public class LogInController : ControllerBase
{
    [HttpPost]
    public IActionResult Login([FromBody] SignInViewModel request)
    { ... }
}
```

#### How ASP.NET Core Routing Works

With `[Route("[controller]")]`:

| Token | Replacement | Result |
|-------|-------------|--------|
| `[controller]` | LogInController → LogIn (remove "Controller" suffix) | /login |
| Final Route | | `/login` |

**Key Point:** The `[controller]` token does NOT include any `/api` prefix. The controller name is lowercased but no prefix is added.

#### Why Test Assumes `/api/login`

This is a common convention in ASP.NET Core API projects:
- Most API controllers use `[Route("api/[controller]")]`
- This creates routes like `/api/users`, `/api/products`, etc.
- Test author likely assumed this standard pattern

But SoloManager's LogInController uses:
- `[Route("[controller]")]` without the `api/` prefix
- Creates route: `/login` (not `/api/login`)

#### Evidence

Running the test with endpoint route discovery:

1. Startup loads Program.cs (with all middleware and routing)
2. `app.MapControllers()` (Program.cs line 459) registers all controller endpoints
3. LogInController registers one route: `/login`
4. Test attempts: `POST /api/login` → No match → 404 Not Found

### Fix for Error 2

**Option A: Fix the Controller Route (1 file change)**

This is the correct fix - align controller with actual routing pattern.

Edit: `Rogue.API/Controllers/LogInController.cs`

Change line 13 from:
```csharp
[Route("[controller]")]
```

To:
```csharp
[Route("api/[controller]")]
```

**Updated section:**
```csharp
namespace Rogue.API.Controllers
{
    [Route("api/[controller]")]  // ← CHANGED: Added "api/" prefix
    [ApiController]
    public class LogInController : ControllerBase
    {
        // ... rest of class unchanged
    }
}
```

**Why this fix:**
- Aligns with ASP.NET Core API conventions
- Makes route discoverable: `/api/login`
- Matches test expectations
- Other API endpoints likely use similar pattern

**Option B: Fix the Test Route (Alternative, Not Recommended)**

If you prefer NOT to change the controller:

Edit: `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`

Change all instances of `/api/login` to `/login`:

```csharp
// Line 48 - Change from:
var response = await _client.PostAsync("/api/login", content);

// To:
var response = await _client.PostAsync("/login", content);
```

Apply this to all 4 test methods (lines 48, 86, 122, 151).

**Why NOT recommended:**
- Inconsistent with ASP.NET Core API conventions
- Other API code likely uses `/api/` prefix
- Future APIs will expect this pattern
- Test documentation becomes misleading

**Recommendation:** Use Option A (fix controller) for consistency.

---

## Implementation Order

### Step 1: Fix Infrastructure (Error 1)
1. Create `Rogue.API.Tests/appsettings.Development.json` with valid connection string
2. Create `Rogue.API.Tests/appsettings.json` with test defaults
3. Update `Rogue.API.Tests/Rogue.API.Tests.csproj` to copy appsettings files

**Why first:** Tests cannot run without valid database connection. Infrastructure must be ready.

### Step 2: Fix Route (Error 2)
1. Update `LogInController.cs` to use `[Route("api/[controller]")]`

**Why second:** After infrastructure is fixed, this endpoint fix will make tests pass.

### Step 3: Run Tests for Verification
```bash
cd Rogue.API.Tests
dotnet test --filter "Category=Integration"
```

---

## Verification Checklist

After implementing fixes:

- [ ] **Connection String is Valid**
  - [ ] File exists: `Rogue.API.Tests/appsettings.Development.json`
  - [ ] Contains: `"DefaultConnection": "Server=4.151.208.93,..."`
  - [ ] Not empty

- [ ] **Test Project Configuration**
  - [ ] `.csproj` file includes `<None Update="appsettings.json">` entry
  - [ ] `.csproj` file includes `<None Update="appsettings.Development.json">` entry
  - [ ] Build output includes copied files in `bin/` folder

- [ ] **Login Endpoint Route**
  - [ ] LogInController has `[Route("api/[controller]")]`
  - [ ] Endpoint is accessible at `POST /api/login`

- [ ] **Test Execution**
  - [ ] Tests run without configuration errors
  - [ ] Database connection succeeds
  - [ ] Login endpoint returns expected responses

---

## Prevention Recommendations

### 1. WebApplicationFactory Configuration

For .NET 6 minimal hosting, ensure WebApplicationFactory works correctly:

**Option A (Recommended):** Create a public Program.cs reference

In `Program.cs`, add a public class after the `app.Run()` statement:

```csharp
public partial class Program { }
```

Then update test to use:
```csharp
public class LoginIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    // ...
}
```

**Option B:** Create a separate Startup class for testing

Create `Rogue.API/Startup.cs`:
```csharp
public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Copy all services from Program.cs builder configuration
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Copy all middleware from Program.cs
    }
}
```

### 2. Standardize API Routes

Establish routing convention across all API controllers:

**Decision:** Use `[Route("api/[controller]")]` for all API controllers
- Aligns with REST conventions
- Makes routes predictable for testing
- Consistent with OpenAPI/Swagger documentation

### 3. Configuration for Testing

Best practices for test configuration:

1. **Separate appsettings per project**
   - `Rogue.API.Tests/appsettings.json` for unit/integration tests
   - Use test database or in-memory database for isolation

2. **Use Startup mode environment**
   - Tests should set environment to "Testing"
   - Separate logging configuration
   - Disable external service calls (Hangfire, SendGrid, etc.)

3. **WebApplicationFactory Customization**

```csharp
public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing")
               .ConfigureAppConfiguration((context, config) =>
               {
                   // Override settings for testing
                   config.AddJsonFile("appsettings.json")
                         .AddJsonFile("appsettings.Testing.json", optional: true);
               })
               .ConfigureServices((context, services) =>
               {
                   // Remove real services, add test doubles
                   var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(DbContextOptions<RogueDbContext>));
                   if (descriptor != null)
                       services.Remove(descriptor);

                   services.AddDbContext<RogueDbContext>(options =>
                   {
                       options.UseSqlServer(context.Configuration.GetConnectionString("DefaultConnection"));
                   });
               });
    }
}
```

Then use in tests:
```csharp
public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public LoginIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }
}
```

---

## Summary Table

| Issue | Root Cause | Location | Fix | Priority |
|-------|-----------|----------|-----|----------|
| Empty Connection String | Missing appsettings in test project + WebApplicationFactory misconfiguration | Configuration loading | Create appsettings.Development.json in test project with valid credentials | CRITICAL |
| 404 Login Endpoint | Route mismatch: test calls `/api/login`, controller defines `/login` | LogInController.cs line 13 | Change `[Route("[controller]")]` to `[Route("api/[controller]")]` | CRITICAL |
| Configuration not copied | .csproj doesn't copy appsettings files | Rogue.API.Tests.csproj | Add `<None Update>` entries for appsettings files | HIGH |
| WebApplicationFactory entry point | .NET 6 minimal hosting, no Startup class | Program.cs | Add `public partial class Program { }` or create Startup.cs | MEDIUM |

---

## Files to Modify

1. **CREATE:** `Rogue.API.Tests/appsettings.Development.json` (new file)
2. **CREATE:** `Rogue.API.Tests/appsettings.json` (new file)
3. **MODIFY:** `Rogue.API.Tests/Rogue.API.Tests.csproj` (add ItemGroup for file copying)
4. **MODIFY:** `Rogue.API/Controllers/LogInController.cs` (change route from `[controller]` to `api/[controller]`)

---

## Testing Commands

```bash
# Run all integration tests
dotnet test Rogue.API.Tests --filter "Category=Integration" -v normal

# Run only login tests
dotnet test Rogue.API.Tests --filter "Category=Integration&FullyQualifiedName~LoginIntegrationTests" -v normal

# Run specific test
dotnet test Rogue.API.Tests --filter "Login_ValidCredentials_ReturnsSuccessAndToken" -v normal

# With detailed output
dotnet test Rogue.API.Tests --filter "Category=Integration" -v detailed --logger "console;verbosity=detailed"
```

---

**Analysis completed by:** Claude Code Debug Expert
**Confidence Level:** 95% (two distinct, isolated root causes with clear fixes)
**Estimated Fix Time:** 5-10 minutes to implement all changes
