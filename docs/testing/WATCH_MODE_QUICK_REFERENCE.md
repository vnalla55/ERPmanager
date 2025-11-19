# Watch Mode Quick Reference

**Last Updated:** 2025-11-18

Quick commands for watch mode testing in SoloManager.

---

## 🚀 Start Watch Mode

### Primary Method (Recommended)
```powershell
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
.\scripts\start-watch-tests.ps1
```

### Alternative Methods
```powershell
# Direct dotnet command
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj

# With code coverage
.\scripts\start-watch-tests.ps1 -Coverage

# Verbose diagnostics
.\scripts\start-watch-tests.ps1 -Verbose

# Quiet mode
.\scripts\start-watch-tests.ps1 -QuietMode
```

---

## 🎯 Run Specific Test Categories

### Unit Tests Only (Fast)
```powershell
.\scripts\run-test-category.ps1 -Category Unit
```
**Duration:** 10-15 seconds

### Integration Tests (Slower)
```powershell
.\scripts\run-test-category.ps1 -Category Integration
```
**Duration:** 30-45 seconds

### API Tests
```powershell
.\scripts\run-test-category.ps1 -Category API
```

### Watch Mode for Category
```powershell
# Watch unit tests only
.\scripts\run-test-category.ps1 -Category Unit -Watch

# Watch integration tests only
.\scripts\run-test-category.ps1 -Category Integration -Watch
```

---

## ⚡ Run Once (No Watch)

### All Tests
```powershell
.\scripts\quick-test.ps1
```
**Duration:** 20-30 seconds

### All Tests with Coverage
```powershell
.\scripts\quick-test.ps1 -Coverage
```
**Duration:** 35-50 seconds

### Specific Category
```powershell
.\scripts\quick-test.ps1 -Category Unit
.\scripts\quick-test.ps1 -Category Integration
```

---

## 📊 Understanding Watch Mode Output

### Success ✅
```
[12:34:56] File changed: Rogue.API/Repository/UserRepo.cs
[12:34:57] Rebuilding project...
[12:35:10] Running tests...

  UserRepoTests [completed successfully]

  45 tests passed in 18.2s
```

**What to do:** Continue coding, next file change will trigger tests automatically

### Failure ❌
```
[12:35:10] Running tests...

  ❌ UserRepoTests.GetUser_WithValidId_ReturnUser
  Expected: User not null
  Actual: User is null

  5 tests failed in 12.3s
```

**What to do:**
1. Fix code based on error message
2. Save file
3. Tests run automatically

### Waiting 🔵
```
[12:35:33] ✅ All tests passed in 18.2 seconds
Press 'q' to quit, or press any other key to trigger a test run
```

**What to do:** Change any .cs file to trigger tests, or press any key to manually run

---

## 🔧 Common Watch Mode Commands

### Manually Trigger Test Run
```
Press any key (watch mode must be running)
```

### Exit Watch Mode
```
Press 'q' then Enter
```

### Change Test Filter While Running
```
# Stop watch (Ctrl+C)
# Run with category:
.\scripts\run-test-category.ps1 -Category Integration -Watch
```

---

## 📈 Performance Tips

### Speed Up Test Cycles

**Slow Cycle (45-60s)?** Try:
```powershell
# 1. Run unit tests only (fast)
.\scripts\run-test-category.ps1 -Category Unit -Watch

# 2. Run without code coverage
.\scripts\quick-test.ps1  # instead of .\scripts\start-watch-tests.ps1 -Coverage

# 3. Skip style checks
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj -- /p:EnforceCodeStyleInBuild=false
```

**Still Slow?** Check:
```powershell
# See which tests are slow
.\scripts\quick-test.ps1 -Verbose

# Look for tests marked [Fact(Skip="Slow")]
# Consider running them separately
```

### Parallel Execution
```powershell
# Already enabled in scripts (--maxParallelThreads 4)
# Increase if you have more CPU cores:
dotnet watch test -- --maxParallelThreads 8
```

---

## 🐛 Troubleshooting

### Tests Not Running After File Change
```powershell
# Check file is being watched
# Rogue.API.Tests.csproj watch patterns are configured

# Restart watch mode
Ctrl+C
.\scripts\start-watch-tests.ps1
```

### "Could not find assembly" Error
```powershell
# Rebuild solution
dotnet clean Rogue.API.Tests/Rogue.API.Tests.csproj
dotnet build Rogue.API.Tests/Rogue.API.Tests.csproj

# Try watch mode again
.\scripts\start-watch-tests.ps1
```

### Slow Test Cycles (>60s)
```powershell
# Run specific category
.\scripts\run-test-category.ps1 -Category Unit -Watch

# Or disable coverage
dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj
```

### Memory Growing Over Time
```powershell
# Restart watch mode periodically
# Or:
Ctrl+C  # Stop watch
.\scripts\start-watch-tests.ps1  # Restart
```

---

## 📁 Watch Configuration

**File:** `Rogue.API.Tests/Rogue.API.Tests.csproj`

**Watched:**
- `Rogue.API/**/*.cs` - All API code
- `Rogue.Common/**/*.cs` - Shared code
- `Rogue.API.Tests/**/*.cs` - Test code

**Excluded:**
- `Rogue.API/Migrations/**/*.cs` - Don't re-run tests on migration changes
- `bin/` and `obj/` - Build artifacts
- `.vs/` - Visual Studio cache

**Modify watch patterns:** Edit `<Watch>` section in `.csproj` file

---

## 💡 IDE Integration

### Visual Studio 2022
1. Open **Task Runner Explorer** (View → Other Windows → Task Runner Explorer)
2. Click **Scan for tasks**
3. Find "dotnet watch test"
4. Right-click → **Run**

### VS Code
```json
// .vscode/tasks.json
{
  "label": "dotnet: watch test",
  "command": "dotnet",
  "type": "process",
  "args": ["watch", "test", "Rogue.API.Tests/Rogue.API.Tests.csproj"],
  "isBackground": true,
  "problemMatcher": "$msCompile"
}
```

Press `Ctrl+Shift+D` → Select task → Run

### JetBrains Rider
1. Preferences → Tools → Terminal
2. Create new Shell Script
3. Command: `dotnet watch test Rogue.API.Tests/Rogue.API.Tests.csproj`
4. Assign keyboard shortcut

---

## 📊 Test Results Format

### Summary Line
```
✅ 45 tests passed in 18.2s          # All green
❌ 43 passed, 1 failed, 1 skipped    # Some failures
⏭️  44 passed, 1 skipped              # Tests skipped
```

### Detailed Output
```
Test Project: Rogue.API.Tests
  Rogue.API.Tests [net6.0]
    Running 45 tests...

    [PASS] UserRepoTests.GetUserById [18ms]
    [FAIL] UserRepoTests.UpdateUser [2.3s]
      at UserRepoTests.cs line 45

    ===================== Test Results =====================
    Total: 45 | Passed: 43 | Failed: 1 | Skipped: 1
    Duration: 18.2s
    ================================================
```

---

## 🔄 Typical Workflow

1. **Start watch mode**
   ```powershell
   .\scripts\start-watch-tests.ps1
   ```

2. **Edit code**
   - Change file in IDE (e.g., UserRepo.cs)

3. **Tests run automatically**
   - ~20-30 seconds for feedback

4. **See results**
   - ✅ Green = tests pass, keep coding
   - ❌ Red = fix code, save, tests run again

5. **Continue cycle**
   - Stay in watch mode for continuous feedback

---

## 📋 Command Cheat Sheet

| Task | Command |
|------|---------|
| **Start watch (all)** | `.\scripts\start-watch-tests.ps1` |
| **Unit tests only** | `.\scripts\run-test-category.ps1 -Category Unit -Watch` |
| **Quick run (no watch)** | `.\scripts\quick-test.ps1` |
| **With coverage** | `.\scripts\start-watch-tests.ps1 -Coverage` |
| **Verbose output** | `.\scripts\start-watch-tests.ps1 -Verbose` |
| **Quiet mode** | `.\scripts\start-watch-tests.ps1 -QuietMode` |
| **Exit watch** | Press `q` then Enter |
| **Restart watch** | Ctrl+C then `.\scripts\start-watch-tests.ps1` |
| **Manual test trigger** | Press any key (in watch mode) |

---

## ⏱️ Expected Cycle Times

| Scenario | Time | Notes |
|----------|------|-------|
| Unit tests only | 10-15s | Fastest |
| All tests | 20-30s | Typical |
| All + coverage | 35-50s | Detailed reports |
| Integration only | 30-45s | Database involved |

---

**Full Documentation:** See [WATCH_MODE_SETUP.md](WATCH_MODE_SETUP.md) for detailed configuration
