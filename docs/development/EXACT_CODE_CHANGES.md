# Exact Code Changes - Copy & Paste Ready

This file contains the exact changes needed to fix both test failures. Copy and paste directly into files.

---

## File 1: Create appsettings.Development.json

**Location:** `Rogue.API.Tests/appsettings.Development.json` (NEW FILE)

**Complete content to copy:**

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

---

## File 2: Create appsettings.json

**Location:** `Rogue.API.Tests/appsettings.json` (NEW FILE)

**Complete content to copy:**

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

---

## File 3: Update Rogue.API.Tests.csproj

**Location:** `Rogue.API.Tests/Rogue.API.Tests.csproj`

**What to do:** Replace the entire file with this content:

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

**OR:** If you prefer to just add the new lines to the existing file:

Find this section near the end:
```xml
  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
  </ItemGroup>

</Project>
```

Add this BEFORE the closing `</Project>` tag:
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

---

## File 4: Update LogInController.cs

**Location:** `Rogue.API/Controllers/LogInController.cs`

**What to do:** Find line 13 and change ONE LINE

**BEFORE (lines 11-16):**
```csharp
namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LogInController : ControllerBase
    {
```

**AFTER (lines 11-16):**
```csharp
namespace Rogue.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogInController : ControllerBase
    {
```

**Key change:** Line 13 only
- **Remove:** `[Route("[controller]")]`
- **Add:** `[Route("api/[controller]")]`

**That's it - nothing else changes in this file!**

---

## Summary of Changes

| File | Action | Change |
|------|--------|--------|
| `Rogue.API.Tests/appsettings.Development.json` | CREATE | New file with DB connection string |
| `Rogue.API.Tests/appsettings.json` | CREATE | New file with test configuration |
| `Rogue.API.Tests/Rogue.API.Tests.csproj` | MODIFY | Add 7 lines to copy appsettings files |
| `Rogue.API/Controllers/LogInController.cs` | MODIFY | Change 1 line: add "api/" to route |

---

## Verification Commands

After making all changes:

```bash
# Navigate to project
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Build solution
dotnet build

# Run all integration tests
dotnet test Rogue.API.Tests --filter "Category=Integration"

# Run specific test (database connection)
dotnet test Rogue.API.Tests --filter "Database_UsersTable_IsAccessible"

# Run specific test (login with valid credentials)
dotnet test Rogue.API.Tests --filter "Login_ValidCredentials_ReturnsSuccessAndToken"
```

Expected results:
- Build succeeds with no errors
- All 6+ integration tests pass
- Database connection test passes
- Login test returns 200 OK with JWT token

---

## If Using Visual Studio Code

1. **Create new files:**
   - Right-click `Rogue.API.Tests` folder → New File
   - Name: `appsettings.Development.json`
   - Paste content above
   - Repeat for `appsettings.json`

2. **Edit .csproj file:**
   - Open `Rogue.API.Tests/Rogue.API.Tests.csproj`
   - Find end of file (before `</Project>`)
   - Add the 7-line ItemGroup (copy from above)
   - Save file

3. **Edit LogInController:**
   - Open `Rogue.API/Controllers/LogInController.cs`
   - Find line 13 with `[Route("[controller]")]`
   - Change to `[Route("api/[controller]")]`
   - Save file

4. **Build & Test:**
   - Open terminal in VS Code
   - Run: `dotnet build`
   - Run: `dotnet test Rogue.API.Tests --filter "Category=Integration"`

---

## If Using Visual Studio 2022

1. **Create new files:**
   - Right-click `Rogue.API.Tests` project → Add → New Item
   - Select "JSON File" template
   - Name: `appsettings.Development.json`
   - Paste content
   - Repeat for `appsettings.json`

2. **Edit .csproj file:**
   - Right-click `Rogue.API.Tests.csproj` → Edit Project File
   - Find end of file
   - Add the ItemGroup lines
   - File automatically saves

3. **Edit LogInController:**
   - Open `Rogue.API/Controllers/LogInController.cs`
   - Find `[Route("[controller]")]` on line 13
   - Change to `[Route("api/[controller]")]`
   - Ctrl+S to save

4. **Build & Test:**
   - Build → Build Solution
   - Test Explorer → Run Category=Integration tests

---

## Troubleshooting Checklist

After making changes:

- [ ] Both new JSON files created in `Rogue.API.Tests/` folder
- [ ] .csproj file includes the ItemGroup for copying files
- [ ] LogInController.cs line 13 has `"api/[controller]"` (with quotes)
- [ ] Solution builds without errors
- [ ] Test project bin folder contains appsettings.Development.json
- [ ] First test (Database_UsersTable_IsAccessible) passes
- [ ] Login test (Login_ValidCredentials_ReturnsSuccessAndToken) passes

If any step fails, check the detailed analysis in `DEBUG_TEST_FAILURES.md`

---

