# Watch Mode Implementation Checklist

**Last Updated:** 2025-11-18

Verify watch mode is properly configured and ready to use.

---

## ✅ Pre-Implementation Verification

- [ ] .NET 6 SDK installed
  ```powershell
  dotnet --version  # Should show 6.x.x
  ```

- [ ] Solution builds successfully
  ```powershell
  cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
  dotnet build Rogue.API.Tests/Rogue.API.Tests.csproj
  ```

- [ ] Tests run manually
  ```powershell
  dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj
  ```

---

## 📝 Configuration Files to Update

### 1. .csproj Watch Settings

**File:** `Rogue.API.Tests/Rogue.API.Tests.csproj`

**Status:** ✅ Already configured

**Verify contains:**
- [ ] `<CompileOnSave>true</CompileOnSave>`
- [ ] `<EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild>`
- [ ] `<TieredCompilation>true</TieredCompilation>`
- [ ] `<Watch Include="..\Rogue.API\**\*.cs" .../>` (Rogue.API pattern)
- [ ] `<Watch Include="..\Rogue.Common\**\*.cs" .../>` (Rogue.Common pattern)
- [ ] `<Watch Include="**\*.cs" .../>` (Test files pattern)

**View current configuration:**
```powershell
Get-Content "Rogue.API.Tests/Rogue.API.Tests.csproj" | Select-String "<Watch"
```

---

## 🔧 PowerShell Scripts to Create

### Scripts Checklist

| Script | Purpose | Location | Status |
|--------|---------|----------|--------|
| **start-watch-tests.ps1** | Main watch mode entry point | `scripts/` | ✅ Created |
| **quick-test.ps1** | Single test run | `scripts/` | ✅ Created |
| **run-test-category.ps1** | Test by category | `scripts/` | ✅ Created |
| **optimize-watch-tests.ps1** | Performance-optimized watch | `scripts/` | ✅ Created |

**Verify scripts exist:**
```powershell
dir "scripts\*.ps1" -Include @("start-watch-tests", "quick-test", "run-test-category", "optimize-watch-tests")
```

**Verify scripts are executable:**
```powershell
# Windows PowerShell 7+
Get-Item "scripts\start-watch-tests.ps1" | % {$_.PSIsContainer}
```

---

## 📄 Configuration Files to Create

### xunit.runner.json

**File:** `Rogue.API.Tests/xunit.runner.json`

**Status:** ✅ Created

**Verify contains:**
- [ ] `"parallelizeAssembly": true`
- [ ] `"parallelizeTestCollections": true`
- [ ] `"maxParallelThreads": 4`

**View configuration:**
```powershell
Get-Content "Rogue.API.Tests/xunit.runner.json"
```

---

## 📚 Documentation Files Created

| File | Purpose | Location |
|------|---------|----------|
| **WATCH_MODE_SETUP.md** | Complete watch mode guide | `docs/testing/` |
| **WATCH_MODE_QUICK_REFERENCE.md** | Quick command reference | `docs/testing/` |
| **WATCH_MODE_IMPLEMENTATION_CHECKLIST.md** | This checklist | `docs/testing/` |

---

## 🧪 Test Watch Mode Configuration

### Step 1: Verify Basic Watch Mode Works

```powershell
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Test basic watch command
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj --help

# Should show watch help without errors
```

**Expected Output:**
```
Microsoft (R) .NET Core Watch Command Line Tool
Usage: dotnet [runtime-options] watch [options] <dotnet-command>
...
```

**✅ Pass** - Watch command recognized
**❌ Fail** - Update .NET or reinstall dotnet-watch

### Step 2: Run Initial Test Cycle

```powershell
# Run PowerShell script
.\scripts\start-watch-tests.ps1
```

**Expected Output:**
```
╔════════════════════════════════════════════════════╗
║ DOTNET WATCH TEST MODE - SOLOMANGER               ║
╚════════════════════════════════════════════════════╝

✅ Project location verified
✅ .NET 6 SDK detected: 6.0.x

Configuration:
  • Test Project: Rogue.API.Tests
  ...

⏱️  Initial test run starting...

[TestProject test run output...]

✅ XX tests passed in XX.Xs
Press 'q' to quit, or press any other key to trigger a test run
```

**✅ Pass** - Watch mode started and tests ran
**❌ Fail** - Check error message and [Troubleshooting](WATCH_MODE_SETUP.md#troubleshooting)

### Step 3: Verify File Watching

```powershell
# While watch mode is running in one terminal:

# In another PowerShell window:
# 1. Edit a test file
# 2. Add/remove whitespace and save
# 3. Return to watch terminal

# Expected: Tests automatically re-run
```

**Expected Behavior:**
```
[12:34:56] File changed: Rogue.API/Repository/UserRepo.cs
[12:34:57] Rebuilding...
[12:35:10] Running tests...
[12:35:30] ✅ XX tests passed in XX.Xs
```

**✅ Pass** - File changes detected and tests ran
**❌ Fail** - Check watch patterns in .csproj

### Step 4: Verify Performance

```powershell
# Check test cycle time from watch mode output
# Look for: "XX tests passed in XX.Xs"
```

**✅ Pass** - <60 seconds per cycle
**❌ Fail** - See [Performance Optimization](WATCH_MODE_SETUP.md#performance-optimization)

---

## 🎯 Quick Test Scripts Verification

### Quick Test (No Watch)

```powershell
.\scripts\quick-test.ps1
```

**Expected Output:**
```
[HH:MM:SS] 🧪 Running xunit tests...

[Test output...]

════════════════════════════════════════════════════
Total Duration: XX.Xs
✅ All tests passed!
════════════════════════════════════════════════════
```

**✅ Pass** - Tests ran and completed
**❌ Fail** - Verify dotnet test works directly

### Category Test

```powershell
.\scripts\run-test-category.ps1 -Category Unit
```

**Expected Output:**
```
[HH:MM:SS] 🎯 Running Unit tests...

[Test output for unit tests only...]
```

**✅ Pass** - Category filtering works
**❌ Fail** - Check test traits are properly attributed

### Category Watch

```powershell
# Start watch for specific category
.\scripts\run-test-category.ps1 -Category Unit -Watch

# While running, press 'q' to exit
```

**✅ Pass** - Watch mode started with category filter
**❌ Fail** - Try without category filter first

---

## 🔍 Verification Commands

### Check All Configuration Files

```powershell
# Verify .csproj has watch patterns
Select-String -Path "Rogue.API.Tests/Rogue.API.Tests.csproj" -Pattern "<Watch"

# Verify xunit.runner.json exists
Test-Path "Rogue.API.Tests/xunit.runner.json"

# Verify scripts exist
Get-ChildItem "scripts/*.ps1" | Where-Object Name -Match "watch|test"
```

### Verify File Watching Configuration

```powershell
# Show watch patterns currently configured
[xml]$csproj = Get-Content "Rogue.API.Tests/Rogue.API.Tests.csproj"
$csproj.Project.ItemGroup.Watch | Format-Table Include, Exclude
```

**Expected Output:**
```
Include                           Exclude
-------                           -------
..\Rogue.API\**\*.cs              ..\Rogue.API\Migrations\**\*.cs;...
..\Rogue.Common\**\*.cs           ..\Rogue.Common\bin\**;...
**\*.cs                           bin\**;obj\**
```

### Test Performance Baseline

```powershell
# Time a single test run
Measure-Command {
    & dotnet test Rogue.API.Tests/Rogue.API.Tests.csproj -q
} | Select-Object TotalSeconds
```

**Expected:** 20-30 seconds for full test suite

---

## 🚀 IDE Integration Setup

### Visual Studio 2022

- [ ] Open **Task Runner Explorer**
  - View → Other Windows → Task Runner Explorer

- [ ] Click **Scan for tasks**

- [ ] Verify "dotnet watch test" appears in list

- [ ] Right-click → **Run**

### VS Code

- [ ] Create `.vscode/tasks.json` (if not exists)

- [ ] Add task with label "dotnet: watch test"

- [ ] Test: `Ctrl+Shift+D` → Select task → Run

### Rider

- [ ] Open **Preferences** → **Tools** → **Terminal**

- [ ] Create Shell Script with:
  ```
  dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj
  ```

---

## 📊 Performance Benchmarks

### Expected Cycle Times

| Scenario | Target | Actual | Status |
|----------|--------|--------|--------|
| **Unit Tests Only** | <15s | ___ | ❓ |
| **All Tests** | <30s | ___ | ❓ |
| **All + Coverage** | <45s | ___ | ❓ |
| **Initial Build** | <45s | ___ | ❓ |

**How to measure:**
1. Start watch mode
2. Watch for "XX tests passed in XXs" message
3. Record the time
4. Update table above

---

## 🐛 Troubleshooting Verification

### File Changes Not Detected

- [ ] Verify file is in watched path
- [ ] Check file isn't in excluded patterns
- [ ] Restart watch mode
- [ ] Check .csproj `<Watch>` items

### Tests Won't Run

- [ ] Verify `dotnet test` works directly
- [ ] Check project builds: `dotnet build`
- [ ] Verify no build errors
- [ ] Clear cache: `dotnet clean`

### Slow Cycles (>60s)

- [ ] Run only unit tests: `.\scripts\run-test-category.ps1 -Category Unit -Watch`
- [ ] Disable coverage: Don't use `-Coverage` flag
- [ ] Increase threads: `-MaxThreads 8`
- [ ] Check individual test duration with `dotnet test --verbosity diagnostic`

### Memory Growing

- [ ] Restart watch mode every 30 minutes
- [ ] Check for memory leaks in tests
- [ ] Reduce number of parallel threads

---

## ✨ Final Checklist

### Pre-Use Verification

- [ ] .NET 6 SDK installed and verified
- [ ] Solution builds without errors
- [ ] Manual test run succeeds: `dotnet test`
- [ ] .csproj watch patterns configured
- [ ] xunit.runner.json exists
- [ ] All PowerShell scripts created
- [ ] Basic watch mode test succeeds
- [ ] File changes trigger test re-runs
- [ ] Performance is <60s per cycle

### Documentation Verification

- [ ] WATCH_MODE_SETUP.md exists and readable
- [ ] WATCH_MODE_QUICK_REFERENCE.md exists
- [ ] This checklist exists
- [ ] Links in docs are correct

### Ready to Use

- [ ] All items above checked ✅
- [ ] Watch mode is fully operational
- [ ] Team members can run watch mode
- [ ] Performance is acceptable

---

## 🎓 Team Onboarding

### Quick Start for Team

1. **Verify prerequisites:**
   ```powershell
   dotnet --version  # Should be 6.x.x
   cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
   ```

2. **Start watch mode:**
   ```powershell
   .\scripts\start-watch-tests.ps1
   ```

3. **Edit code and watch tests run**

### Learning Resources

- **Quick Reference:** `docs/testing/WATCH_MODE_QUICK_REFERENCE.md`
- **Full Setup Guide:** `docs/testing/WATCH_MODE_SETUP.md`
- **Troubleshooting:** See "Troubleshooting" section in setup guide

---

## 📞 Support

**For issues:**
1. Check [WATCH_MODE_SETUP.md Troubleshooting](WATCH_MODE_SETUP.md#troubleshooting)
2. Run with `-Verbose` flag for diagnostics
3. Check .NET version: `dotnet --version`
4. Verify dotnet watch installed: `dotnet watch --version`

**Common Commands:**
```powershell
# Restart watch
Ctrl+C
.\scripts\start-watch-tests.ps1

# Check performance
.\scripts\quick-test.ps1

# Rebuild solution
dotnet clean Rogue.API.Tests/Rogue.API.Tests.csproj
dotnet build Rogue.API.Tests/Rogue.API.Tests.csproj
```

---

**Setup Complete?** Run: `.\scripts\start-watch-tests.ps1`

**Next:** See [WATCH_MODE_QUICK_REFERENCE.md](WATCH_MODE_QUICK_REFERENCE.md) for common commands
