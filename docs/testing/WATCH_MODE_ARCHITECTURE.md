# Watch Mode Architecture & Data Flow

**Last Updated:** 2025-11-18

Visual architecture and data flow for SoloManager watch mode testing.

---

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        Developer Workflow                        │
│                    (VS2022, VS Code, Rider)                      │
└───────────────┬───────────────────────────────────────────────────┘
                │
                │ 1. Save .cs file
                │
┌───────────────▼───────────────────────────────────────────────────┐
│                    File System Watcher                            │
│  (Monitors: Rogue.API, Rogue.Common, Rogue.API.Tests)           │
│  (Ignores: Migrations, build artifacts)                          │
└───────────────┬───────────────────────────────────────────────────┘
                │
                │ 2. File change detected
                │
┌───────────────▼───────────────────────────────────────────────────┐
│                    Incremental Builder                            │
│  • Rebuilds only changed projects                                │
│  • Uses TieredCompilation for speed                              │
│  • CompileOnSave enables parallel compilation                    │
└───────────────┬───────────────────────────────────────────────────┘
                │
                │ 3. Project rebuild
                │
┌───────────────▼───────────────────────────────────────────────────┐
│                    xunit Test Runner                              │
│  • Parallel execution (4 threads)                                │
│  • Tests configured in xunit.runner.json                         │
│  • Shadow copy disabled for speed                                │
└───────────────┬───────────────────────────────────────────────────┘
                │
                │ 4. Tests execute
                │
┌───────────────▼───────────────────────────────────────────────────┐
│                  Console Output & Feedback                        │
│  • Colored results (✅ green, ❌ red)                             │
│  • Test summary (passed/failed/skipped)                          │
│  • Duration in seconds                                           │
│  • Return to waiting for changes                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## File Watching Flow

```
┌──────────────────────────────────────┐
│  Watched Paths                       │
├──────────────────────────────────────┤
│  ✓ Rogue.API/**/*.cs                │
│  ✓ Rogue.Common/**/*.cs              │
│  ✓ Rogue.API.Tests/**/*.cs           │
│                                      │
│  ✗ Rogue.API/Migrations/**/*.cs      │
│  ✗ bin/** obj/**                     │
└──────────────────────────────────────┘
         │
         ├─→ File saved in Rogue.API/Repository/UserRepo.cs
         │   → TRIGGER ✅
         │
         ├─→ File saved in Rogue.API/Migrations/Migration.cs
         │   → IGNORE ❌
         │
         └─→ Folder changed: obj/
             → IGNORE ❌
```

---

## Test Execution Pipeline

```
START
  │
  ├─→ Detect file change
  │
  ├─→ Rebuild affected projects
  │   ├─ Rogue.API
  │   └─ Rogue.API.Tests
  │
  ├─→ Create test assembly
  │   └─ Rogue.API.Tests.dll
  │
  ├─→ Load tests from assembly
  │   ├─ Scan for [Fact] and [Theory] attributes
  │   └─ Load test fixtures and setup
  │
  ├─→ Execute tests in parallel
  │   ├─ Thread 1: Tests 1-11
  │   ├─ Thread 2: Tests 12-23
  │   ├─ Thread 3: Tests 24-35
  │   └─ Thread 4: Tests 36-45
  │
  ├─→ Collect results
  │   ├─ Passed tests
  │   ├─ Failed tests with stack traces
  │   └─ Skipped tests
  │
  ├─→ Display output
  │   ├─ Summary line: "45 passed in 18.2s"
  │   └─ Detailed failures (if any)
  │
  └─→ Return to watching
```

---

## Script Invocation Architecture

```
                    ┌──────────────────┐
                    │   User Runs      │
                    │  *.ps1 Script    │
                    └────────┬─────────┘
                             │
             ┌───────────────┼───────────────┐
             │               │               │
             ▼               ▼               ▼
    ┌─────────────────┐ ┌─────────────┐ ┌──────────────┐
    │ start-watch-    │ │ quick-test  │ │ run-test-    │
    │ tests.ps1       │ │ .ps1        │ │ category.ps1 │
    │                 │ │             │ │              │
    │ Main entry      │ │ Single run  │ │ Filtered     │
    │ point           │ │ no watch    │ │ tests        │
    └────────┬────────┘ └─────┬───────┘ └──────┬───────┘
             │                 │                 │
             └─────────────────┼─────────────────┘
                               │
                    ┌──────────▼──────────┐
                    │  Build Command Args │
                    │                     │
                    │ dotnet watch test   │
                    │ [options]           │
                    └──────────┬──────────┘
                               │
                    ┌──────────▼──────────┐
                    │  Execute dotnet CLI │
                    │                     │
                    │ • Watch mode active │
                    │ • Tests running     │
                    │ • Output displayed  │
                    └─────────────────────┘
```

---

## Script Configuration Options

```
Start Watch Tests (start-watch-tests.ps1)
│
├─→ Verbose
│   └─ Display diagnostic output
│
├─→ QuietMode
│   └─ Minimize console output
│
├─→ Coverage
│   ├─ Collect code coverage metrics
│   └─ Takes 10-15s additional per cycle
│
├─→ Category
│   ├─ Unit (fast, mocked)
│   ├─ Integration (slower, real deps)
│   ├─ API (controller tests)
│   ├─ Service (service layer)
│   ├─ Repository (data access)
│   ├─ Validation (business logic)
│   └─ All (default)
│
└─→ Timeout
    └─ Maximum seconds to wait (default: 120)
```

---

## Performance Optimization Flow

```
Initial Test Cycle: 30-45 seconds
    │
    ├─→ [+15s] First compilation includes style checks
    │
    ├─→ [+10s] Full rebuild of all projects
    │
    └─→ [+5s] Test discovery and loading

Subsequent Cycles: 15-25 seconds
    │
    ├─→ Incremental compilation: only changed files
    │
    ├─→ TieredCompilation: faster JIT
    │
    ├─→ TieredCompilationQuickJit: instant startup
    │
    └─→ Parallel execution: 4 threads

Optimized Mode: 8-15 seconds
    │
    ├─→ Disable style checking: -3s
    │
    ├─→ Run Unit tests only: -10-15s
    │
    ├─→ Parallel threads: 4 (configured)
    │
    └─→ Skip slow tests: -5-10s
```

---

## Watch Mode vs. Manual Testing

```
┌──────────────────────────────────────┐
│     Manual Testing (Old Way)         │
├──────────────────────────────────────┤
│ 1. Edit code                  (~1s)  │
│ 2. Open terminal              (~2s)  │
│ 3. Run: dotnet test           (~2s)  │
│ 4. Wait for compilation       (~8s)  │
│ 5. Wait for tests to run      (~15s) │
│ 6. Read results               (~2s)  │
│ 7. Go back to editor          (~1s)  │
├──────────────────────────────────────┤
│ Total per cycle:              31s    │
│ Manual interventions:         5      │
│ Context switches:             Multiple
└──────────────────────────────────────┘

vs.

┌──────────────────────────────────────┐
│    Watch Mode (New Way)              │
├──────────────────────────────────────┤
│ 1. Edit code                  (~1s)  │
│ 2. Save file                  (~1s)  │
│ 3. [AUTOMATIC]                       │
│    • Detect change            (~100ms)
│    • Compile                  (~8s)  │
│    • Run tests                (~15s) │
│    • Display results          (~1s)  │
│ 4. Continue editing           (~1s)  │
├──────────────────────────────────────┤
│ Total per cycle:              ~25s   │
│ Manual interventions:         0      │
│ Context switches:             0      │
└──────────────────────────────────────┘

BENEFIT: Save 6+ seconds per cycle, eliminate context switches
```

---

## Configuration Hierarchy

```
┌──────────────────────────────────────────────────────┐
│         Rogue.API.Tests.csproj                       │
│  ┌────────────────────────────────────────────────┐  │
│  │ <PropertyGroup>                                │  │
│  │  • CompileOnSave: true                        │  │
│  │  • TieredCompilation: true                    │  │
│  │  • EnforceCodeStyleInBuild: false             │  │
│  └────────────────────────────────────────────────┘  │
│  ┌────────────────────────────────────────────────┐  │
│  │ <ItemGroup>                                    │  │
│  │  <Watch> patterns for watched paths           │  │
│  │  Inclusions: Rogue.API, Rogue.Common, tests   │  │
│  │  Exclusions: Migrations, bin/, obj/           │  │
│  └────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────┘
         │
         ├─→ xunit.runner.json
         │   ├─ parallelizeAssembly: true
         │   ├─ maxParallelThreads: 4
         │   └─ shadowCopy: false
         │
         └─→ *.ps1 Scripts
             ├─ start-watch-tests.ps1
             ├─ quick-test.ps1
             ├─ run-test-category.ps1
             └─ optimize-watch-tests.ps1
```

---

## Event Flow Diagram

```
Timeline of Watch Mode Cycle
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

T=0s    [USER ACTION] Save UserRepo.cs
        └─→ FileSystemWatcher detects change

T=0.1s  [DOTNET WATCH] File change detected
        └─→ Trigger rebuild

T=0.5s  [COMPILER] Start incremental compilation
        ├─→ Analyze dependencies
        ├─→ Compile changed files
        └─→ Link assembly

T=8s    [BUILD COMPLETE] Rogue.API.dll ready
        └─→ Queue test execution

T=8.5s  [XUNIT] Load test assembly
        ├─→ Scan for test attributes
        ├─→ Create test instances
        └─→ Ready to execute

T=9s    [XUNIT] Execute tests in parallel
        ├─→ Thread 1: Tests 1-11
        ├─→ Thread 2: Tests 12-23
        ├─→ Thread 3: Tests 24-35
        └─→ Thread 4: Tests 36-45

T=24s   [XUNIT] All tests complete
        ├─→ Collect results
        ├─→ Aggregate statistics
        └─→ Format output

T=25s   [OUTPUT] Display results
        ├─→ Color code results (✅ green / ❌ red)
        ├─→ Show summary: "45 passed in 15.8s"
        └─→ Ready for next change

T=25+   [WAITING] Return to file watching
        └─→ Go to T=0s when next change detected
```

---

## Parallel Test Execution Architecture

```
Test Execution:
┌──────────────────────────────────────────────────────┐
│              xunit Test Harness                       │
│                                                      │
│  ┌─────────────┐  ┌─────────────┐  ┌──────────────┐ │
│  │   Thread 1  │  │   Thread 2  │  │   Thread 3   │ │
│  ├─────────────┤  ├─────────────┤  ├──────────────┤ │
│  │ Test 1      │  │ Test 12     │  │ Test 24      │ │
│  │ Test 2      │  │ Test 13     │  │ Test 25      │ │
│  │ Test 3      │  │ Test 14     │  │ ...          │ │
│  │ ...         │  │ ...         │  │ Test 34      │ │
│  │ Test 11     │  │ Test 23     │  │ Test 35      │ │
│  └──────┬──────┘  └──────┬──────┘  └───────┬──────┘ │
│         │                │                 │         │
│         └────────────────┼─────────────────┘         │
│                          │                           │
│                  ┌───────▼────────┐                 │
│                  │ Results Merger  │                 │
│                  │ Aggregate all   │                 │
│                  │ test results    │                 │
│                  └────────────────┘                  │
│                                                      │
│  Thread-safe: xunit guarantees no test interference │
│  Speed: 4 parallel threads ≈ 4x faster than serial │
└──────────────────────────────────────────────────────┘
```

---

## IDE Integration Architecture

### VS Code

```
.vscode/
├─ launch.json
│  ├─ Configuration: .NET Watch Tests
│  └─ Task: dotnet watch test
│
└─ tasks.json
   ├─ Task: dotnet: watch test
   ├─ Type: process
   ├─ Command: dotnet
   ├─ Args: [watch, test, ...]
   └─ isBackground: true
        └─→ Runs in background
             └─→ Accessible via Terminal
```

### VS2022

```
Task Runner Explorer
│
├─ Open View → Other Windows → Task Runner Explorer
│
├─ Click: Scan for tasks
│
├─ Find: dotnet watch test (from tasks.json)
│
└─ Right-click → Run
   └─→ Runs in Task Output window
       └─→ Real-time feedback
```

### Rider

```
Preferences
│
├─ Tools → Terminal
│
├─ New Shell Script
│  ├─ Name: Watch Tests
│  ├─ Command: dotnet watch test ...
│  └─ Keyboard shortcut: Ctrl+Shift+T
│
└─ Run: Ctrl+Shift+T
   └─→ Executes in terminal
       └─→ Shows real-time output
```

---

## Troubleshooting Flow

```
Watch mode not working?
│
├─→ Verify .NET version
│   └─ dotnet --version (should be 6.x)
│
├─→ Verify project builds
│   └─ dotnet build Rogue.API.Tests.csproj
│
├─→ Verify tests run
│   └─ dotnet test Rogue.API.Tests.csproj
│
├─→ Check watch patterns
│   └─ Get-Content .csproj | Select-String "<Watch"
│
├─→ Restart watch mode
│   └─ Ctrl+C, then .\scripts\start-watch-tests.ps1
│
└─→ Clean and rebuild
    ├─ dotnet clean Rogue.API.Tests.csproj
    ├─ dotnet build Rogue.API.Tests.csproj
    └─ Try watch again
```

---

## Performance Monitoring

```
Measure test cycle:
┌────────────────────────────┐
│ Watch output shows:        │
│ "45 tests passed in 18.2s" │
└────────────────────────────┘
        │
        ├─→ <15s  ✅ Excellent (Unit tests only)
        ├─→ 15-30s ✅ Good (Typical all tests)
        ├─→ 30-45s ⚠️  Fair (With integration)
        └─→ >45s   ⚠️  Slow (Needs optimization)

Optimization path:
  Slow? → Run unit only: .\scripts\run-test-category.ps1 -Category Unit
       → Or use optimized: .\scripts\optimize-watch-tests.ps1
```

---

## Configuration Validation Matrix

```
Configuration Item          │ Required │ Current │ Status
────────────────────────────┼──────────┼─────────┼───────
CompileOnSave              │ true     │ true    │ ✅
TieredCompilation          │ true     │ true    │ ✅
TieredCompilationQuickJit  │ true     │ true    │ ✅
EnforceCodeStyleInBuild    │ false    │ false   │ ✅
────────────────────────────┼──────────┼─────────┼───────
Watch Rogue.API pattern    │ yes      │ yes     │ ✅
Watch Rogue.Common pattern │ yes      │ yes     │ ✅
Watch test files pattern   │ yes      │ yes     │ ✅
────────────────────────────┼──────────┼─────────┼───────
Exclude Migrations         │ yes      │ yes     │ ✅
Exclude bin/obj            │ yes      │ yes     │ ✅
────────────────────────────┼──────────┼─────────┼───────
parallelizeAssembly        │ true     │ true    │ ✅
maxParallelThreads         │ 4        │ 4       │ ✅
shadowCopy                 │ false    │ false   │ ✅
```

---

**For Visual Workflow:** See diagrams above
**For Implementation Details:** See WATCH_MODE_SETUP.md
**For Quick Commands:** See WATCH_MODE_QUICK_REFERENCE.md
**For Verification:** See WATCH_MODE_IMPLEMENTATION_CHECKLIST.md
