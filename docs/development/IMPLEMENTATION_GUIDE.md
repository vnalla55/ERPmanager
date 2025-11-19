# Test Failure Fix - Implementation Guide

**Status:** Ready for execution
**Estimated Time:** 5-10 minutes
**Files to Modify:** 4 files (2 creates, 2 edits)

---

## Quick Summary

Two test failures fixed by:
1. Creating appsettings configuration in test project
2. Adding "api/" prefix to login controller route

---

## Implementation Steps

### Step 1: Create Test Project appsettings.Development.json

**File to create:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API.Tests\appsettings.Development.json`

**Content:**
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

### Step 2: Create Test Project appsettings.json

**File to create:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API.Tests\appsettings.json`

**Content:**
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

### Step 3: Update Test Project .csproj

**File to modify:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API.Tests\Rogue.API.Tests.csproj`

**Current content:**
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

</Project>
```

**Add this ItemGroup before the closing `</Project>` tag:**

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

**Complete updated file:**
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

### Step 4: Fix Login Controller Route

**File to modify:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Controllers\LogInController.cs`

**Current (line 13):**
```csharp
[Route("[controller]")]
```

**Change to:**
```csharp
[Route("api/[controller]")]
```

**Full updated section (lines 11-16):**
```csharp
namespace Rogue.API.Controllers
{
    [Route("api/[controller]")]  // ← CHANGED: Added "api/" prefix
    [ApiController]
    public class LogInController : ControllerBase
    {
```

---

## Verification

### After making all changes:

1. **Build the solution:**
   ```bash
   cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
   dotnet build
   ```

2. **Run integration tests:**
   ```bash
   dotnet test Rogue.API.Tests --filter "Category=Integration" -v normal
   ```

3. **Expected results:**
   - All 6 login tests should pass
   - Database connection should succeed
   - No 404 errors

4. **Specific test commands:**
   ```bash
   # Test database connection
   dotnet test Rogue.API.Tests --filter "Database_UsersTable_IsAccessible" -v normal

   # Test valid login
   dotnet test Rogue.API.Tests --filter "Login_ValidCredentials_ReturnsSuccessAndToken" -v normal

   # Run all login tests
   dotnet test Rogue.API.Tests --filter "FullyQualifiedName~LoginIntegrationTests" -v normal
   ```

### Troubleshooting

**If connection still fails:**
- Verify appsettings.json has been copied to `Rogue.API.Tests\bin\Debug\net6.0\appsettings.json`
- Check connection string matches your database credentials
- Verify database server `4.151.208.93` is accessible

**If route still returns 404:**
- Confirm file saved and solution rebuilt
- Check endpoint URL is exactly `POST /api/login` (lowercase)
- Verify controller change was applied correctly

---

## What These Changes Do

### Why appsettings Files Are Needed
- WebApplicationFactory needs configuration to initialize the database context
- Without valid connection string, EF Core cannot instantiate DbContext
- Tests need same secrets/settings as the main application

### Why .csproj Update Is Needed
- Ensures appsettings files are copied to build output directory
- WebApplicationFactory loads from output directory, not source
- PreserveNewest means newer source files override older compiled versions

### Why Controller Route Needs "api/" Prefix
- Makes endpoint follow ASP.NET Core API conventions
- Tests expect this standard pattern
- Aligns with OpenAPI documentation expectations
- Other API consumers will expect `/api/` prefix on all endpoints

---

## Files Changed Summary

| File | Change Type | Reason |
|------|-------------|--------|
| `Rogue.API.Tests/appsettings.Development.json` | CREATE | Provide configuration for test execution |
| `Rogue.API.Tests/appsettings.json` | CREATE | Provide default test configuration |
| `Rogue.API.Tests/Rogue.API.Tests.csproj` | MODIFY | Ensure appsettings files copied to build output |
| `Rogue.API/Controllers/LogInController.cs` | MODIFY | Fix route from `/login` to `/api/login` |

---

## Total Time Estimate

- Creating 2 appsettings files: 2 minutes
- Editing .csproj file: 1 minute
- Editing LogInController: 30 seconds
- Building solution: 1-2 minutes
- Running tests for verification: 2-3 minutes
- **Total: 6-8 minutes**

---

## Next Steps After Fix

1. Commit changes:
   ```bash
   git add .
   git commit -m "fix: configure integration tests with appsettings and fix login endpoint route"
   ```

2. Review all other API controllers to ensure they use `[Route("api/[controller]")]` for consistency

3. Consider implementing custom WebApplicationFactory for advanced test scenarios

4. Add more integration tests for other API endpoints

---

