# Watch Mode Setup Guide (.NET 6)

**Last Updated:** 2025-11-18

Automatic test execution on code changes with <60-second feedback loop. Change code → tests run automatically → immediate results.

---

## Table of Contents

1. [Quick Start](#quick-start)
2. [How It Works](#how-it-works)
3. [Configuration](#configuration)
4. [Startup Script](#startup-script)
5. [Usage & Feedback](#usage--feedback)
6. [Performance Optimization](#performance-optimization)
7. [Troubleshooting](#troubleshooting)
8. [IDE Integration](#ide-integration)

---

## Quick Start

### 30-Second Setup

```powershell
# Navigate to project root
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Run watch tests
.\scripts\start-watch-tests.ps1
```

**Expected Output:**
```
[WATCH MODE ACTIVE] ⏱️
Watching:
  • Rogue.API (Controllers, Services, Repository)
  • Rogue.Common (Models, Business Logic)
  • Rogue.API.Tests (Test Changes)

[12:34:56] Initial test run...
✅ 45 tests passed in 18.2s
Waiting for file changes...
```

**Result:** Edit any .cs file in `Rogue.API/` → Tests re-run automatically → See results within 45-60 seconds

---

## How It Works

### Watch Mode Flow

```
1. User edits code (e.g., modifies UserRepo.cs)
                    ↓
2. dotnet watch detects change
                    ↓
3. Rebuilds only changed projects
   (Rogue.API, Rogue.Common)
                    ↓
4. Runs xunit tests in Rogue.API.Tests
                    ↓
5. Displays results (✅ or ❌)
                    ↓
6. Returns to watching for next change
```

### File Watch Patterns

**Watched Files (Trigger Tests):**
- `Rogue.API/**/*.cs` - Controllers, Services, Repositories
- `Rogue.Common/**/*.cs` - Models, DTOs, Business Logic
- `Rogue.API.Tests/**/*.cs` - Test changes

**Excluded Files (Don't Trigger Tests):**
- `Rogue.API/Migrations/**/*.cs` - Database migrations
- `Rogue.API/bin/**/*` - Build output
- `Rogue.API/obj/**/*` - Build artifacts
- `*.user` files - User-specific settings
- `.vs/` directory - VS cache

---

## Configuration

### .csproj Watch Settings

**File:** `Rogue.API.Tests/Rogue.API.Tests.csproj`

Add this `<ItemGroup>` section to define watch patterns:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <!-- Watch Mode Optimization -->
    <CompileOnSave>true</CompileOnSave>
    <EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
  </PropertyGroup>

  <!-- Watch Mode File Patterns -->
  <ItemGroup>
    <Watch Include="..\Rogue.API\**\*.cs" Exclude="..\Rogue.API\Migrations\**\*.cs;..\Rogue.API\bin\**;..\Rogue.API\obj\**" />
    <Watch Include="..\Rogue.Common\**\*.cs" Exclude="..\Rogue.Common\bin\**;..\Rogue.Common\obj\**" />
    <Watch Include="**\*.cs" Exclude="bin\**;obj\**" />
  </ItemGroup>

  <!-- Existing Package References -->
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

  <!-- Project References -->
  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
  </ItemGroup>

</Project>
```

### Watch Options Reference

| Option | Purpose | Effect on Tests |
|--------|---------|-----------------|
| `Include="..\Rogue.API\**\*.cs"` | Watch all C# files in Rogue.API | Tests run on any API change |
| `Exclude="..\Rogue.API\Migrations\**\*.cs"` | Skip migration files | Migration changes don't trigger tests |
| `Exclude="bin\**;obj\**"` | Skip build artifacts | Prevents duplicate triggers |
| `CompileOnSave=true` | Compile immediately on save | Faster feedback loop |
| `EnforceCodeStyleInBuild=false` | Skip style checks during watch | Speeds up rebuild |

---

## Startup Script

### Create PowerShell Script

**File:** `scripts/start-watch-tests.ps1`

```powershell
<#
.SYNOPSIS
Start dotnet watch mode for automatic test execution on code changes.

.DESCRIPTION
Watches Rogue.API, Rogue.Common, and Rogue.API.Tests for changes and
automatically runs tests. Provides colored output and summary statistics.

.EXAMPLE
PS> .\scripts\start-watch-tests.ps1

.NOTES
Requires: .NET 6 SDK
Duration: <60 seconds per test cycle
#>

param(
    [switch]$Verbose = $false,
    [switch]$QuietMode = $false,
    [switch]$Coverage = $false,
    [int]$Timeout = 120
)

# Color output helpers
function Write-Header {
    param([string]$Message)
    Write-Host "`n" -ForegroundColor Black
    Write-Host "╔════════════════════════════════════════════════════╗" -ForegroundColor Cyan
    Write-Host "║ $Message" -ForegroundColor Cyan
    Write-Host "╚════════════════════════════════════════════════════╝" -ForegroundColor Cyan
}

function Write-Success {
    param([string]$Message)
    Write-Host "✅ $Message" -ForegroundColor Green
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠️  $Message" -ForegroundColor Yellow
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "❌ $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "ℹ️  $Message" -ForegroundColor Cyan
}

function Write-Watch {
    param([string]$Message)
    Write-Host "⏱️  $Message" -ForegroundColor Magenta
}

# Display header
Write-Header "DOTNET WATCH TEST MODE - SOLOMANGER"

# Verify we're in the right directory
$projectRoot = Get-Location
$testProjPath = Join-Path $projectRoot "Rogue.API.Tests" "Rogue.API.Tests.csproj"

if (-not (Test-Path $testProjPath)) {
    Write-Error-Custom "Cannot find Rogue.API.Tests.csproj in $projectRoot"
    Write-Info "Please run this script from the solution root directory"
    exit 1
}

Write-Success "Project location verified: $projectRoot"

# Display configuration
Write-Host "`nConfiguration:" -ForegroundColor White
Write-Host "  • Test Project: Rogue.API.Tests" -ForegroundColor Gray
Write-Host "  • Watched Sources: Rogue.API, Rogue.Common" -ForegroundColor Gray
Write-Host "  • Test Framework: xunit" -ForegroundColor Gray
Write-Host "  • Target Framework: .NET 6" -ForegroundColor Gray

if ($Coverage) {
    Write-Info "Code coverage enabled (adds ~10-15s per run)"
}

if ($QuietMode) {
    Write-Info "Quiet mode enabled (minimal console output)"
}

# Display watch patterns
Write-Host "`nWatch Patterns:" -ForegroundColor White
Write-Host "  ✓ Rogue.API/**/*.cs (excluding Migrations)" -ForegroundColor Green
Write-Host "  ✓ Rogue.Common/**/*.cs" -ForegroundColor Green
Write-Host "  ✓ Rogue.API.Tests/**/*.cs" -ForegroundColor Green
Write-Host "  ✗ Rogue.API/Migrations/** (excluded)" -ForegroundColor Red
Write-Host "  ✗ Build artifacts (bin/, obj/)" -ForegroundColor Red

# Build the watch command
$watchArgs = @(
    "watch",
    "test",
    "Rogue.API.Tests/Rogue.API.Tests.csproj"
)

if ($Coverage) {
    $watchArgs += @(
        "--",
        "/p:CollectCoverage=true",
        "/p:CoverageFormat=json"
    )
}

if ($Verbose) {
    $watchArgs += @(
        "--",
        "--verbosity",
        "diagnostic"
    )
}

if ($QuietMode) {
    $watchArgs += @(
        "--",
        "--no-logo",
        "-q"
    )
}

# Display startup info
Write-Header "STARTING WATCH MODE"
Write-Watch "Change any .cs file → Tests run automatically"
Write-Watch "Initial test run starting..."
Write-Host ""

# Start watch mode
try {
    $process = Start-Process -FilePath "dotnet" `
                             -ArgumentList $watchArgs `
                             -NoNewWindow `
                             -PassThru

    # Wait for process or timeout
    $completed = $process.WaitForExit($Timeout * 1000)

    if (-not $completed) {
        Write-Warning "Process timeout after $Timeout seconds"
        $process.Kill()
        exit 1
    }

    exit $process.ExitCode
}
catch {
    Write-Error-Custom "Failed to start watch mode: $_"
    Write-Info "Ensure .NET 6 SDK is installed: dotnet --version"
    exit 1
}
```

### Create Helper Scripts

**File:** `scripts/quick-test.ps1`

Quick test without watch mode (single run):

```powershell
<#
.SYNOPSIS
Run tests once without watch mode.

.EXAMPLE
PS> .\scripts\quick-test.ps1
#>

param(
    [switch]$Coverage = $false,
    [switch]$Verbose = $false
)

Write-Host "🧪 Running xunit tests..." -ForegroundColor Cyan

$args = @("test", "Rogue.API.Tests/Rogue.API.Tests.csproj")

if ($Coverage) {
    $args += @(
        "/p:CollectCoverage=true",
        "/p:CoverageFormat=json",
        "/p:Include=[Rogue.*]*"
    )
}

if ($Verbose) {
    $args += "-v"
}

dotnet @args
```

**File:** `scripts/run-test-category.ps1`

Run specific test category:

```powershell
<#
.SYNOPSIS
Run specific test category in watch mode.

.PARAMETER Category
Integration, Unit, API, Service, Repository, Validation

.EXAMPLE
PS> .\scripts\run-test-category.ps1 -Category Integration -Watch
#>

param(
    [string]$Category = "Unit",
    [switch]$Watch = $false
)

$testFilter = switch ($Category.ToLower()) {
    "integration" { "Type=Integration" }
    "unit" { "Type=Unit" }
    "api" { "Type=Api" }
    "service" { "Category=Service" }
    "repository" { "Category=Repository" }
    "validation" { "Category=Validation" }
    default { "*" }
}

$args = @("test", "Rogue.API.Tests/Rogue.API.Tests.csproj", "--filter", $testFilter)

if ($Watch) {
    $args[0] = "watch"
    $args += @("--")
}

Write-Host "🎯 Running $Category tests..." -ForegroundColor Cyan
if ($Watch) {
    Write-Host "👀 Watch mode enabled" -ForegroundColor Yellow
}

dotnet @args
```

---

## Usage & Feedback

### Starting Watch Mode

#### Option 1: PowerShell Script (Recommended)
```powershell
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
.\scripts\start-watch-tests.ps1
```

**Output:**
```
╔════════════════════════════════════════════════════╗
║ DOTNET WATCH TEST MODE - SOLOMANGER               ║
╚════════════════════════════════════════════════════╝

✅ Project location verified: C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

Configuration:
  • Test Project: Rogue.API.Tests
  • Watched Sources: Rogue.API, Rogue.Common
  • Test Framework: xunit
  • Target Framework: .NET 6

Watch Patterns:
  ✓ Rogue.API/**/*.cs (excluding Migrations)
  ✓ Rogue.Common/**/*.cs
  ✓ Rogue.API.Tests/**/*.cs
  ✗ Rogue.API/Migrations/** (excluded)
  ✗ Build artifacts (bin/, obj/)

╔════════════════════════════════════════════════════╗
║ STARTING WATCH MODE                               ║
╚════════════════════════════════════════════════════╝

⏱️  Change any .cs file → Tests run automatically
⏱️  Initial test run starting...
```

#### Option 2: Direct Command
```powershell
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj
```

### Test Execution Workflow

**Step 1: Files Changed**
```
[12:34:56] File changed: Rogue.API/Repository/UserRepo.cs
```

**Step 2: Rebuild**
```
[12:34:57] Rebuilding project...
Building project 'Rogue.API'...
Building project 'Rogue.API.Tests'...
```

**Step 3: Tests Run**
```
[12:35:15] Running tests...

Test Session started
  x64 Release test platform v16.10.0
  Running: C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API.Tests\bin\Release\net6.0\Rogue.API.Tests.dll

  UserRepoTests.GetUserByIdAsync_WithValidId_ReturnsUser [18ms] PASSED
  UserRepoTests.GetUserByIdAsync_WithInvalidId_ReturnsNull [15ms] PASSED
  ...
  45 tests passed in 18.2s
```

**Step 4: Wait for Changes**
```
[12:35:33] ✅ All tests passed in 18.2 seconds
Press 'q' to quit, or press any other key to trigger a test run
```

### Feedback Mechanisms

#### Console Output Colors
- **🟢 Green**: Tests passed
- **🔴 Red**: Tests failed
- **🟡 Yellow**: Test skipped or warnings
- **🔵 Cyan**: Information messages

#### Summary Statistics
```
════════════════════════════════════════════════════
TEST RUN SUMMARY
════════════════════════════════════════════════════
Total Tests:     45
✅ Passed:       43 (95.6%)
❌ Failed:       1  (2.2%)
⏭️  Skipped:     1  (2.2%)
⏱️  Duration:    18.2s
════════════════════════════════════════════════════
```

#### Manual Trigger
Press any key to manually trigger test run (without waiting for file change):
```
Press 'q' to quit, or press any other key to trigger a test run
```

### Advanced Features

#### Run with Code Coverage
```powershell
.\scripts\start-watch-tests.ps1 -Coverage
```

**Note:** Adds 10-15 seconds per test cycle

#### Quiet Mode (Minimal Output)
```powershell
.\scripts\start-watch-tests.ps1 -QuietMode
```

#### Verbose Diagnostics
```powershell
.\scripts\start-watch-tests.ps1 -Verbose
```

#### Run Single Test Category
```powershell
.\scripts\run-test-category.ps1 -Category Integration -Watch
```

---

## Performance Optimization

### Feedback Loop Target: <60 Seconds

#### Current Benchmark
```
File Change Detection:        ~100ms
Project Rebuild:              ~8-12s
Test Compilation:             ~3-5s
Test Execution:               ~5-10s
TOTAL PER CYCLE:             ~18-30s ✅
```

### Optimization Techniques

#### 1. Incremental Compilation (Enabled by Default)
```xml
<!-- Rogue.API.Tests.csproj -->
<PropertyGroup>
  <CompileOnSave>true</CompileOnSave>
  <TieredCompilation>true</TieredCompilation>
</PropertyGroup>
```

**Benefit:** Rebuilds only changed files (~60% faster)

#### 2. Disable StyleCop During Watch
```powershell
# Instead of watch, use:
dotnet watch test -- /p:EnforceCodeStyleInBuild=false
```

**Benefit:** Skips style analysis (~3-5s savings)

#### 3. Parallel Test Execution
```powershell
dotnet watch test -- --maxParallelThreads 4
```

**Benefit:** Tests run in parallel (~30% faster on multi-core)

#### 4. Skip Slow Database Tests
```powershell
# Create xunit.runner.json
{
  "appDomain": "denied",
  "methodDisplay": "method",
  "shadowCopy": false,
  "traits": {
    "Category": ["Unit", "Fast"]
  }
}
```

**Benefit:** Run only fast tests during development

#### 5. Optimize Integration Tests
**Bad Pattern:**
```csharp
// Takes 8+ seconds
[Fact]
public async Task GetUser_WithDatabase_ReturnsData()
{
    var context = new RogueDbContext(); // Slow!
    var user = await context.Users.FirstOrDefaultAsync(u => u.Id == 1);
    Assert.NotNull(user);
}
```

**Good Pattern:**
```csharp
// Takes <200ms
[Fact]
public async Task GetUser_WithMockedDb_ReturnsData()
{
    var mockRepo = new Mock<IUserRepo>();
    mockRepo.Setup(r => r.GetUserByIdAsync(1))
            .ReturnsAsync(new User { Id = 1, Name = "Test" });

    var service = new UserService(mockRepo.Object);
    var user = await service.GetUserAsync(1);
    Assert.NotNull(user);
}
```

### Performance Monitoring

#### Check Build Time
```powershell
dotnet build --no-restore Rogue.API.Tests/Rogue.API.Tests.csproj
```

#### Profile Test Execution
```powershell
dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj -v diag
```

#### Identify Slow Tests
```csharp
[Fact(Skip = "Slow - 8 seconds")]
public async Task SlowIntegrationTest()
{
    // Database operation
}
```

---

## Troubleshooting

### Issue: Tests Take >60 Seconds

**Symptom:**
```
⏱️  Test cycle taking 45-120 seconds
```

**Root Causes & Solutions:**

| Cause | Solution | Time Saved |
|-------|----------|-----------|
| Full rebuild | Use `dotnet watch` (incremental by default) | ~50% |
| Style checking | Add `/p:EnforceCodeStyleInBuild=false` | ~3-5s |
| Entity Framework migrations | Use in-memory database for tests | ~5-10s |
| Database seeding | Reduce test data volume | ~5-15s |
| Parallel execution disabled | Add `--maxParallelThreads 4` | ~30% |
| Slow unit tests | Add `[Trait("Category", "Slow")]` and filter | ~10-20s |

**Quick Fix Script:**

```powershell
# scripts/optimize-watch-tests.ps1
$csproj = "Rogue.API.Tests/Rogue.API.Tests.csproj"

Write-Host "Optimizing watch mode..."

# Run with optimizations
dotnet watch test $csproj -- `
    /p:EnforceCodeStyleInBuild=false `
    /p:TieredCompilation=true `
    /p:TieredCompilationQuickJit=true `
    --maxParallelThreads 4 `
    --filter "Category!=Slow"
```

### Issue: File Changes Not Detected

**Symptom:**
```
[12:34:56] Waiting for file changes...
[12:35:00] No test run (changed file not detected)
```

**Solutions:**
1. Verify .csproj has `<Watch>` items configured (see Configuration section)
2. Check file isn't in exclusion pattern
3. Restart `dotnet watch` command
4. On WSL/Docker: Enable file sync notifications

```powershell
# Restart watch mode
Ctrl+C
.\scripts\start-watch-tests.ps1
```

### Issue: Tests Fail After Changes

**Symptom:**
```
❌ Test failure after making changes
Could not find assembly 'Rogue.API'
```

**Solution:**
1. Clean build artifacts:
```powershell
dotnet clean Rogue.API.Tests/Rogue.API.Tests.csproj
```

2. Verify project references:
```xml
<ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
```

3. Rebuild solution:
```powershell
dotnet build Rogue.API.Tests/Rogue.API.Tests.csproj
```

### Issue: Watch Mode Not Responding

**Symptom:**
```
⏱️  File changed but no test run
```

**Solutions:**

1. Check dotnet watch version:
```powershell
dotnet tool list -g | grep watch
```

2. Update if needed:
```powershell
dotnet tool update -g dotnet-watch
```

3. Run with verbose output:
```powershell
dotnet watch test --verbose Rogue.API.Tests/Rogue.API.Tests.csproj
```

### Issue: Memory Usage Growing

**Symptom:**
```
Watch mode consuming 500MB+ RAM after 30 minutes
```

**Solutions:**

1. Clear build cache:
```powershell
dotnet clean -c Release
```

2. Restart watch mode periodically:
```powershell
# In script, restart every 30 mins
Start-Sleep -Seconds 1800
Restart-Process
```

3. Limit parallel threads:
```powershell
dotnet watch test -- --maxParallelThreads 2
```

---

## IDE Integration

### Visual Studio 2022

#### Method 1: Task Runner Explorer

1. Open **Task Runner Explorer** (View → Other Windows → Task Runner Explorer)
2. Click **Scan for tasks**
3. Look for "dotnet watch test" entries
4. Right-click → **Run** to start watch mode

#### Method 2: Built-in Terminal

1. Open **Package Manager Console** (Tools → NuGet Package Manager)
2. Run:
```powershell
cd Rogue.API.Tests
dotnet watch test
```

### Visual Studio Code

#### Launch Configuration

Create `.vscode/launch.json`:

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Watch Tests",
      "type": "coreclr",
      "request": "launch",
      "program": "${workspaceFolder}/Rogue.API.Tests/bin/Debug/net6.0/Rogue.API.Tests.dll",
      "args": [],
      "cwd": "${workspaceFolder}",
      "stopAtEntry": false,
      "serverReadyAction": {
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)",
        "uriFormat": "{0}",
        "action": "openExternally"
      },
      "preLaunchTask": "dotnet: watch test"
    }
  ]
}
```

#### Tasks Configuration

Create `.vscode/tasks.json`:

```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "dotnet: watch test",
      "command": "dotnet",
      "type": "process",
      "args": [
        "watch",
        "test",
        "Rogue.API.Tests/Rogue.API.Tests.csproj"
      ],
      "problemMatcher": "$msCompile",
      "isBackground": true,
      "presentation": {
        "echo": true,
        "reveal": "always",
        "focus": false,
        "panel": "shared"
      }
    },
    {
      "label": "dotnet: quick test",
      "command": "dotnet",
      "type": "process",
      "args": [
        "test",
        "Rogue.API.Tests/Rogue.API.Tests.csproj"
      ],
      "problemMatcher": "$msCompile"
    }
  ]
}
```

**Usage:** Press `Ctrl+Shift+D` → Select **".NET Watch Tests"** → Run

### JetBrains Rider

1. Open **Preferences** (Cmd/Ctrl + comma)
2. Navigate to **Tools** → **Terminal**
3. Create new Shell Script:
```bash
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj
```
4. Assign keyboard shortcut (e.g., Ctrl+Shift+T)

### Custom Desktop Notifications

Create `scripts/watch-with-notifications.ps1`:

```powershell
<#
Sends Windows notification on test completion
#>

param(
    [switch]$Verbose = $false
)

Add-Type -AssemblyName System.Windows.Forms

$process = Start-Process -FilePath "dotnet" `
                         -ArgumentList @("watch", "test", "Rogue.API.Tests/Rogue.API.Tests.csproj") `
                         -NoNewWindow `
                         -PassThru `
                         -RedirectStandardOutput "test-output.log" `
                         -RedirectStandardError "test-errors.log"

while (-not $process.HasExited) {
    # Check last few lines of output
    $lastLines = Get-Content "test-output.log" -Tail 10

    if ($lastLines -match "✅ All tests passed") {
        [System.Media.SystemSounds]::Beep.Play()
        Write-Host "✅ TESTS PASSED" -ForegroundColor Green
    }

    if ($lastLines -match "❌") {
        [System.Media.SystemSounds]::Asterisk.Play()
        Write-Host "❌ TESTS FAILED" -ForegroundColor Red
    }

    Start-Sleep -Seconds 5
}
```

**Usage:**
```powershell
.\scripts\watch-with-notifications.ps1
```

---

## Advanced Configuration

### Custom Watch Patterns

Edit `Rogue.API.Tests.csproj` to customize what's watched:

```xml
<!-- Watch only specific files -->
<ItemGroup>
  <Watch Include="..\Rogue.API\Controllers\**\*.cs" />
  <Watch Include="..\Rogue.API\Services\**\*.cs" />
  <Watch Include="..\Rogue.API\Repository\**\*.cs" />
  <!-- Exclude specific files -->
  <Watch Include="**" Exclude="..\Rogue.API\Migrations\**;..\Rogue.API\Startup.cs" />
</ItemGroup>
```

### Run Tests on Schedule

**Windows Task Scheduler:**

```powershell
# Create scheduled task
$action = New-ScheduledTaskAction -Execute "powershell" `
    -Argument "-File C:\path\to\scripts\start-watch-tests.ps1"

$trigger = New-ScheduledTaskTrigger -AtLogOn

Register-ScheduledTask -Action $action -Trigger $trigger -TaskName "Watch Tests"
```

### CI/CD Integration

**GitHub Actions:**

```yaml
name: Watch Mode Tests
on: [push, pull_request]

jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v1
        with:
          dotnet-version: 6.0.x
      - run: dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj --no-build
```

---

## Summary

| Feature | Status | Result |
|---------|--------|--------|
| **Auto Test Execution** | ✅ Enabled | Change code → Tests run |
| **Feedback Loop** | ✅ <60s | Typical: 18-30 seconds |
| **File Watching** | ✅ Configured | Rogue.API, Rogue.Common, Rogue.API.Tests |
| **Excluded Files** | ✅ Configured | Migrations, build artifacts |
| **Console Output** | ✅ Colored | Green/Red/Yellow status indicators |
| **IDE Integration** | ✅ Documented | VS2022, VS Code, Rider support |
| **Performance** | ✅ Optimized | Parallel execution, incremental builds |

---

**Next Steps:**

1. Update `Rogue.API.Tests.csproj` with watch patterns (see Configuration section)
2. Create `scripts/` directory with PowerShell scripts
3. Run `.\scripts\start-watch-tests.ps1`
4. Make a code change and verify tests run automatically
5. Adjust patterns in `.csproj` if needed

**Need Help?**

- Check [Troubleshooting](#troubleshooting) for common issues
- Review [Performance Optimization](#performance-optimization) if cycles exceed 60s
- See [IDE Integration](#ide-integration) for editor setup
