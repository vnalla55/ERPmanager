# Master Plan Review - Specific Action Items and Fixes

**Prepared:** 2025-11-15
**Target:** Address all critical issues before Phase 1 execution

---

## ACTION ITEM #1: Fix Phase Numbering (CRITICAL)

**Time Required:** 4-6 hours
**Blocking:** YES - Execution cannot proceed with current numbering

**Current State:**
```
Total Phases: 7 (Phase 3 eliminated - work moved to Phase 1)  ✓ Correct statement
...
## PHASE 3: DATABASE SCHEMA STANDARDIZATION (line 839)  ✗ Wrong title
### Phase 4 Checklist (line 846)  ✗ Wrong numbering
...
## PHASE 4: API STANDARDIZATION (line 947)  ✗ Wrong numbering
...
## PHASE 5: DEPENDENCY UPDATES (line 1038)  ✗ Wrong numbering
...
## PHASE 6: COM MODERNIZATION (line 1132)  ✗ Wrong numbering
...
## PHASE 7: PERFORMANCE OPTIMIZATION (line 1215)  ✗ Wrong numbering
```

**Required Changes:**

| Current | Should Be | Action |
|---------|-----------|--------|
| Phase 3: Database Schema | DELETE ENTIRE SECTION | Contents moved to Phase 1.0 - remove old phase |
| Phase 4: API Standardization | Phase 3: API Standardization | Rename, update all line references |
| Phase 5: Dependency Updates | Phase 4: Dependency Updates | Rename, update all line references |
| Phase 6: COM Modernization | Phase 5: COM Modernization | Rename, update all line references |
| Phase 7: Performance Optimization | Phase 6: Performance Optimization | Rename, update all line references |

**Find/Replace Operations:**
```
Search: "## PHASE 3: DATABASE SCHEMA STANDARDIZATION"
Replace: [DELETE - this section is obsolete]

Search: "## PHASE 4:"
Replace: "## PHASE 3:"

Search: "## PHASE 5:"
Replace: "## PHASE 4:"

Search: "## PHASE 6:"
Replace: "## PHASE 5:"

Search: "## PHASE 7:"
Replace: "## PHASE 6:"

Search: "### Phase 4 Checklist"
Replace: "### Phase 3 Checklist"

Search: "### Phase 5 Checklist"
Replace: "### Phase 4 Checklist"

[Continue for all phase references...]
```

**Also Update:**
- Line 30: "Total Phases: 7" → "Total Phases: 6" (after Phase 3 deletion)
- Table on line 1377: Update all phase numbers
- Line 1443: "48-55 business days" → "48-55 business days" (no change in duration)

**Verification:**
After complete renumbering, there should be:
- NO references to "Phase 3: Database Schema"
- Exactly 6 major phases: 1, 2, 3, 4, 5, 6
- All cross-references updated

---

## ACTION ITEM #2: Add Phase 1.0 Blocking Validation (CRITICAL)

**Time Required:** 4-8 hours
**Blocking:** YES - Cannot execute Phase 1.0 without this

**Current Gap:**
Phase 1.0 lines 196-202 mention pre-flight checks but don't specify what happens if blockers are found. The document says "Success: All dependencies documented, no blockers found" but doesn't define "no blockers" criteria.

**Required Addition - Insert after line 201 (after "Sequential Thinking" use):**

```markdown
- [ ] **Decision: Blocking Dependencies Found?** (Main Agent, MCP: mssql, Est: 2h)
  - [ ] Main Agent: Execute all queries from pre-flight checks
  - [ ] Check results:
    - Query 1 (line 197): `SELECT * FROM sys.procedures WHERE definition LIKE '%BatchInvoiceMappping%'`
      - IF > 0 results: BLOCKERS FOUND
    - Query 2 (line 198): `SELECT * FROM sys.views WHERE definition LIKE '%Commision%'`
      - IF > 0 results: BLOCKERS FOUND
    - Query 3 (line 199): `SELECT * FROM sys.triggers WHERE definition LIKE '%Mappping%'`
      - IF > 0 results: BLOCKERS FOUND
    - Query 4 (NEW): Check computed columns using renamed columns
      ```sql
      SELECT OBJECT_NAME(object_id) as TableName, name as ComputedColumnName
      FROM sys.columns
      WHERE is_computed = 1
      AND object_id IN (
        SELECT object_id FROM sys.columns
        WHERE name LIKE '%BilingType%' OR name LIKE '%Commision%'
      )
      ```
      - IF > 0 results: BLOCKERS FOUND

  - [ ] IF BLOCKERS FOUND:
    1. Document all blocking objects in `docs/plans/active/PHASE1_0_BLOCKERS.md`
    2. For EACH blocker, provide options:
       - Option A: Fix stored procedure/view/trigger BEFORE table rename
         - Estimate: Time to fix
         - Risk: Medium (adding scope before Phase 1.0)
       - Option B: Defer table rename until Phase where SP is updated
         - Impact: Phase 1.0 becomes partial
       - Option C: Rename table + update SP atomically in same phase
         - Estimate: Original time + SP update time
    3. STOP execution and ask user:
       ```
       Blockers Found in Phase 1.0:
       - Stored Procedure: [name] (uses old column name)
       - View: [name] (references old column)

       Options:
       A) Fix SP/views first (add 2-4 hours)
       B) Defer table renames to Phase [X]
       C) Rename + update atomically

       Approval needed: Select A, B, or C
       ```
    4. Wait for user approval before proceeding

  - [ ] IF NO BLOCKERS:
    - Verification: Document clean check in `docs/plans/active/PHASE1_0_BLOCKERS.md`
    - "SUCCESS: Zero blockers found, Phase 1.0 may proceed"
    - Proceed to line 204 (Create Full Database Backup)

  - [ ] Success: Blocking dependencies identified, documented, and resolved
```

**How to Insert:**
Add this new sub-section between current lines 202 and 204 (between "Sequential Thinking" and "Create Full Database Backup").

**Supporting Document to Create:**
New file: `docs/plans/active/PHASE1_0_BLOCKERS.md`

```markdown
# Phase 1.0 Blocking Dependencies Check

**Execution Date:** [To be filled during execution]
**Status:** [PASS/BLOCKED]

## Stored Procedure Scan
Query: Check for procedures using old table/column names
Result: [Query output]
Blockers: [Count: __ ]

## View Scan
Query: Check for views using old column names
Result: [Query output]
Blockers: [Count: __ ]

## Trigger Scan
Query: Check for triggers using old table names
Result: [Query output]
Blockers: [Count: __ ]

## Computed Column Scan
Query: Check for computed columns referencing renamed columns
Result: [Query output]
Blockers: [Count: __ ]

## Summary
- Total Blockers: __
- Action Taken: [PASSED / DEFERRED / FIXED]
- Details: [Description of resolution]

## Approved By
User: [Name]
Date: [Date]
```

---

## ACTION ITEM #3: Fix Phase 1.5 Circular Dependency (CRITICAL)

**Time Required:** 2-3 hours
**Blocking:** YES - Cannot execute Phase 1 safely without this

**Current Problem:**
- Line 192: Phase 1.0 (Database Misspelling Fix) - "EXECUTE FIRST"
- Line 425: Phase 1.5 (Test Infrastructure Setup) - "CRITICAL FOUNDATION"
- Line 477: Phase 1.6 (Internal Code Misspelling Fix) - "With test safety net from 1.5"

Execution order is: 1.0 → 1.1-1.4 → 1.5 → 1.6

This means: Database entities modified (1.0) → No tests (1.5 not done yet) → Tests created (1.5) → Code misspellings fixed (1.6)

**Required Changes:**

### Step 1: Split Phase 1.5 into Two Parts

**DELETE current Phase 1.5 section (lines 425-472)**

**CREATE Phase 1.5a:**
Insert BEFORE Phase 1.0 (before line 192):

```markdown
#### 1.5a TEST INFRASTRUCTURE SETUP - PART 1 (Specialist 9 - test-automator) 🆕

**⚠️ EXECUTE FIRST - Before database changes**

- [ ] **Install xUnit.net Test Framework** (Specialist: 9, MCP: bash + filesystem, Est: 1h)
  - [ ] Add to solution: `dotnet new xunit -n Rogue.Tests -o Rogue.Tests`
  - [ ] Install packages:
    - `dotnet add Rogue.Tests package xunit --version 2.9.2`
    - `dotnet add Rogue.Tests package xunit.runner.visualstudio --version 2.8.2`
    - `dotnet add Rogue.Tests package Moq --version 4.20.72`
    - `dotnet add Rogue.Tests package FluentAssertions --version 6.12.2`
  - [ ] Add project reference: `dotnet add Rogue.Tests reference Rogue.API/Rogue.API.csproj`
  - [ ] Verification: `dotnet build Rogue.Tests/Rogue.Tests.csproj`
  - [ ] Success: Test project compiles

- [ ] **Create Repository Test Base Class** (Specialist: 9, MCP: filesystem, Est: 1h)
  - [ ] Create: `Rogue.Tests/Infrastructure/RepositoryTestBase.cs`
  - [ ] Setup in-memory SQLite database for testing
  - [ ] Create test DbContext with test data seeding
  - [ ] Verification: Run sample test
  - [ ] Success: Base class reusable for all repository tests

**Sub-Total: 2 hours**
```

**CREATE Phase 1.5b:**
Insert AFTER Phase 1.4 (after line 421, before Phase 1.6):

```markdown
#### 1.5b TEST INFRASTRUCTURE SETUP - PART 2 (Specialist 9 - test-automator) 🆕

**⚠️ EXECUTE AFTER Phase 1.0 - Expand coverage for renamed entities**

- [ ] **Write Critical Repository Tests for Renamed Entities** (Specialist: 9, MCP: filesystem, Est: 2h)
  - [ ] Priority: Test repositories affected by Phase 1.0 misspelling fixes
  - [ ] Create test files:
    - `Rogue.Tests/Repositories/InvoiceRepoTests.cs` (tests BillingTypeId column)
    - `Rogue.Tests/Repositories/BatchInvoiceRepoTests.cs` (tests BatchInvoiceMapping table)
    - `Rogue.Tests/Repositories/PurchaseOrderRepoTests.cs` (tests PurchaseOrderInvoiceAttachment table)
  - [ ] Write tests for:
    - GetById methods (ensure entity mapping works)
    - GetAll methods (ensure DbSet references correct)
    - Create/Update methods (ensure LINQ column references work)
  - [ ] Verification: `dotnet test Rogue.Tests` - all pass
  - [ ] Success: 15-20 tests passing, coverage for misspelling-affected areas

- [ ] **Setup Test Execution in CI** (Specialist: 9, MCP: filesystem, Est: 0.5h)
  - [ ] Create: `.github/workflows/test.yml` (if using GitHub Actions)
  - [ ] Add test step to build pipeline
  - [ ] Verification: Run locally `dotnet test`
  - [ ] Success: Tests execute automatically

- [ ] **Document Testing Standards** (Specialist: 9, MCP: filesystem, Est: 0.5h)
  - [ ] Create: `docs/development/TESTING_STANDARDS.md`
  - [ ] Document test naming conventions (MethodName_StateUnderTest_ExpectedBehavior)
  - [ ] Document test coverage requirements (60%+ Phase 1, 80%+ Phase 8)
  - [ ] Verification: File exists and accessible
  - [ ] Success: Team has clear testing guidelines

**Sub-Total: 3 hours**
```

### Step 2: Reorder Phase 1 Execution

**Update the Phase 1 Checklist header (line 190) to show new order:**

```markdown
### Phase 1 Execution Order (UPDATED)

**CRITICAL: Execute in this sequence to ensure test coverage during entity modifications**

1. **Phase 1.5a (2h)** - Test infrastructure setup (FIRST - before any code changes)
2. **Phase 1.0 (32h)** - Database misspelling fix (with test protection)
3. **Phase 1.5b (3h)** - Expand test coverage for renamed entities
4. **Phase 1.1-1.4 (43.5h)** - Hangfire, System.Drawing, Bill.com, Startup.cs (PARALLEL)
5. **Phase 1.6 (37h)** - Internal code misspelling fix (safe with test infrastructure)
6. **Phase 1.7 (7h)** - Comprehensive testing & verification

**Total: 124.5 hours (instead of previous ordering)**
```

### Step 3: Update All Cross-References

Find and update:
- Line 426: "**⚠️ CRITICAL FOUNDATION - Enables safe misspelling fixes in 1.6**"
  - Update to: "**⚠️ CRITICAL FOUNDATION - Execute BEFORE Phase 1.0 to protect entity changes**"

- Line 480: "**⚠️ FIX NOW APPROVED - With test safety net from 1.5**"
  - Update to: "**⚠️ FIX NOW APPROVED - Test infrastructure from Phase 1.5a+1.5b provides safety net**"

- Phase 1 Summary (around line 623): Update hours
  - Old: "1.5: 8 hours"
  - New: "1.5a: 2 hours, 1.5b: 3 hours (5 total, same work, split)"

### Step 4: Update Phase 1 Completion Criteria

Line 632-654 completion verification:
```markdown
**Phase 1.5a-1.7 Completion Criteria:**
```bash
# Test infrastructure in place
ls Rogue.Tests/Rogue.Tests.csproj                # Exists
ls Rogue.Tests/Infrastructure/RepositoryTestBase.cs  # Exists
dotnet test Rogue.Tests                          # 20-30 tests passing

# Database misspellings fixed
rg "BatchInvoiceMappping|Commision|BilingType" Rogue.Common/**/*.cs  # 0

# Internal code misspellings fixed
rg "Permisssion|Recieve|Seperator" Rogue.API/**/*.cs  # <10

# Application functionality restored
dotnet build Rogue.sln --no-incremental          # Success
dotnet test Rogue.Tests                          # 100% pass rate
curl https://localhost:44365/hangfire            # 200 OK
curl https://localhost:44365/api/invoice/generate/123  # PDF
curl https://localhost:44365/api/billcom/vendors # 200 OK

# Zero legacy code
grep -r "System.Drawing" Rogue.API/**/*.cs       # 0
find . -name "Startup.cs"                         # 0

# Test infrastructure ready
dotnet test --collect:"XPlat Code Coverage"      # 60%+ coverage
```
```

---

## ACTION ITEM #4: Add Phase 0 - Pre-Execution Verification (RECOMMENDED)

**Time Required:** 2 hours
**Blocking:** NO (recommended but not critical)

**Insert before Phase 1.5a:**

```markdown
## PHASE 0: PRE-EXECUTION VERIFICATION ✅ NEW

**Goal:** Verify all tools, specialists, and MCP servers are available before Phase 1 execution
**Duration:** 2 business hours
**Specialists:** Main Agent only
**Risk Level:** LOW

### Phase 0 Checklist

#### 0.1 MCP TOOL VERIFICATION (Main Agent)

- [ ] **Test Sequential Thinking** (Est: 0.5h)
  - [ ] Execute: `mcp__sequential-thinking__sequentialthinking("What is 2+2?", "Explain your reasoning")`
  - [ ] Verify: Response received within 5 seconds
  - [ ] Success: Tool responds with answer

- [ ] **Test MSSQL Server Connection** (Est: 0.5h)
  - [ ] Execute: `mcp__mssql__query("SELECT 1 AS test")`
  - [ ] Verify: Query executes, returns 1 row
  - [ ] If fails: Check database connection string
  - [ ] Success: MSSQL tool working

- [ ] **Test Filesystem Operations** (Est: 0.5h)
  - [ ] Read: `filesystem: read_file("docs/plans/active/README.md")`
  - [ ] Write: `filesystem: write_file("docs/plans/active/TEST_PHASE0.md", "test content")`
  - [ ] Verify: File created successfully
  - [ ] Delete: Remove test file
  - [ ] Success: Filesystem operations working

- [ ] **Test Code-Graph Analysis** (Est: 0.5h)
  - [ ] Execute: `code-graph: analyze("Rogue.API/Program.cs")`
  - [ ] Verify: Tool returns dependency information
  - [ ] Success: Code-graph working

#### 0.2 SPECIALIST PLUGIN VERIFICATION (Main Agent)

- [ ] **Verify Specialist 1: Error Debugging** (Est: 0.25h)
  - [ ] Load: `error-debugging:debugger`
  - [ ] If fails: Try replacement `debugging-toolkit:error-detective`
  - [ ] Success: At least one available

- [ ] **Verify Specialist 2: Code Reviewer** (Est: 0.25h)
  - [ ] Load: `comprehensive-review:code-reviewer`
  - [ ] If fails: Try replacement `tdd-workflows:code-reviewer`
  - [ ] Success: At least one available

- [ ] **Verify Specialist 3-9** (Est: 1.5h)
  - [ ] Repeat verification for all specialists
  - [ ] Document: Which versions loaded successfully
  - [ ] If any fails: Document replacement used

#### 0.3 ENVIRONMENT VERIFICATION (Main Agent)

- [ ] **Check .NET Version** (Est: 0.25h)
  - [ ] Command: `dotnet --version`
  - [ ] Expected: 6.0.x
  - [ ] If wrong: Adjust and document

- [ ] **Check SQL Server Connection** (Est: 0.25h)
  - [ ] Database: SoloManager_Dev on 4.151.208.93
  - [ ] Test: `sqlcmd -S 4.151.208.93,1433 -U [user] -P [pass] -Q "SELECT 1"`
  - [ ] Success: Database accessible

- [ ] **Check Git Status** (Est: 0.25h)
  - [ ] Current branch documented
  - [ ] Any uncommitted changes? Document them
  - [ ] Success: Clean working directory or documented

#### 0.4 RESULTS SUMMARY (Main Agent)

- [ ] **Generate Pre-Execution Report** (Est: 0.25h)
  - [ ] Create: `docs/plans/active/PHASE0_VERIFICATION_REPORT.md`
  - [ ] Document: All tools working / tool substitutions made / failures found
  - [ ] If failures: STOP and ask user for approval
  - [ ] If all pass: Proceed to Phase 1.5a

---

## PHASE 1: FOUNDATION CLEANUP + TESTING ⚡ CRITICAL

[Continue with existing Phase 1 content...]
```

---

## ACTION ITEM #5: Update Phase 1.1 to Verification-Only (RECOMMENDED)

**Time Required:** 1 hour
**Impact:** Saves 14 hours (18h → 4h), acknowledges completed work

**Current Header (line 263):**
```markdown
#### 1.1 HANGFIRE RE-ENABLEMENT (Specialist 1: debugger)
```

**New Header:**
```markdown
#### 1.1 HANGFIRE VERIFICATION (Specialist 1: debugger) - ALREADY COMPLETE

**Status:** Phase 1 Completion Summary shows Hangfire is already working.
See: `docs/plans/active/PHASE1_COMPLETION_SUMMARY.md` (lines 24-42)

**Changes from Original Plan:**
- Estimated effort reduced: 18 hours → 4 hours
- Scope changed: From "re-enablement" to "verification"
- Rationale: Hangfire successfully deployed and verified in prior work
```

**Replace entire 1.1 content (lines 263-304) with:**

```markdown
#### 1.1 HANGFIRE VERIFICATION (Specialist 1: debugger) - ALREADY COMPLETE

**Status:** ✅ COMPLETE - See PHASE1_COMPLETION_SUMMARY.md (lines 24-42)
**Estimated Time:** 4 hours (verification only, NOT re-enablement)
**Specialist:** 1 (debugger)

**Prior Work Summary:**
- Hangfire startup hang fixed (Program.cs configuration updated)
- Dashboard accessible at `/hangfire`
- Background jobs registered and running
- SQL Server connection successful

**Remaining Phase 1.1 Tasks (4h):**

- [ ] **Verify Hangfire Dashboard** (Specialist: 1, MCP: mssql, Est: 1h)
  - [ ] Start application: `dotnet run --project Rogue.API`
  - [ ] Navigate to: https://localhost:44365/hangfire
  - [ ] Verify: Dashboard loads without errors
  - [ ] Check: Recurring Jobs tab shows registered jobs
  - [ ] Success: Dashboard accessible and functional

- [ ] **Monitor Background Job Execution** (Specialist: 1, MCP: mssql, Est: 1.5h)
  - [ ] Check Hangfire logs for past 24 hours
  - [ ] Query database: `SELECT TOP 10 * FROM Scheduler.Job ORDER BY CreatedAt DESC`
  - [ ] Verify: Recent jobs show successful execution
  - [ ] Check: Failed jobs (if any) are documented
  - [ ] Success: Jobs executing normally

- [ ] **Consolidate Duplicate Job Registration** (Specialist: 1, MCP: grep, Est: 1.5h)
  - [ ] Issue: QuickBookWebHookSync may be registered twice
  - [ ] Grep: `rg "RecurringJob\.AddOrUpdate.*QuickBook" --type cs`
  - [ ] If found: Consolidate to single registration point
  - [ ] Verification: Only one `QuickBookWebHookSync` registration
  - [ ] Success: No duplicate job registrations

**Sub-Total: 4 hours (instead of 18h)**
```

---

## ACTION ITEM #6: Document Decision for Phase 1.2 System.Drawing (RECOMMENDED)

**Time Required:** 2 hours
**Impact:** Clarifies Phase 1.2 strategy, reduces implementation ambiguity

**Insert new section before Phase 1.2 (before line 308):**

```markdown
#### 1.2 SYSTEM.DRAWING REPLACEMENT STRATEGY DECISION 🆕

**⚠️ DECISION REQUIRED - Strategy selection before implementation**

**Current Status:**
- System.Drawing.Common already working in .NET 6
- SkiaSharp 3.116.1 already installed
- Magick.NET 14.2.0 has 11 security vulnerabilities
- iTextSharp 5.5.13.3 is outdated (.NET Framework only)

**Reference:** See prior audit at `docs/plans/active/SYSTEM_DRAWING_AUDIT.md`

- [ ] **Evaluate Replacement Options** (Specialist: 1, MCP: sequential-thinking, Est: 2h)
  - [ ] Use `mcp__sequential-thinking` to analyze:
    - **Option A:** Keep System.Drawing.Common (lowest risk)
      - Rationale: Already works, no blockers
      - Risk: Windows-only, not ideal for containerization
      - Timeline: 0 hours (no change)

    - **Option B:** Replace with SkiaSharp (medium risk, high benefit)
      - Rationale: Cross-platform, modern, already installed
      - Risk: May change PDF visual output slightly
      - Timeline: 8-12 hours + 4h visual regression testing

    - **Option C:** Replace with ImageSharp (medium risk)
      - Rationale: Pure C#, no native dependencies
      - Risk: Different API, learning curve
      - Timeline: 12-16 hours

  - [ ] DECISION: Select one option and document rationale
  - [ ] If Option A: Update scope (skip 1.2.3-1.2.4, proceed to 1.3)
  - [ ] If Option B or C: Proceed with selected replacement
  - [ ] Verification: Decision documented in `docs/plans/active/PHASE1_2_DECISION.md`
  - [ ] Success: Clear path forward with user approval

- [ ] **Get User Approval** (Main Agent, Est: 0.5h)
  - [ ] Present three options with pros/cons
  - [ ] Wait for user selection: A, B, or C
  - [ ] Document approval

**Sub-Total: 2.5 hours**
```

Then modify the rest of Phase 1.2 (starting at line 308) to be conditional:

**If Option A (Keep System.Drawing):**
```markdown
- [ ] **No Changes Required** (Specialist: None needed)
  - [ ] System.Drawing.Common already functional
  - [ ] Proceed to Phase 1.3 (Bill.com)
  - [ ] Success: Skipped replacement, move to next phase
```

**If Option B or C (Replace with SkiaSharp/ImageSharp):**
```markdown
#### 1.2.3 IMPLEMENT SKIAШARP FOR GRAPHICS [Conditional on Option B selection]
[Keep existing content from lines 327-333]

#### 1.2.4 UPDATE PDF GENERATION REPOSITORIES [Conditional]
[Keep existing content from lines 335-348]
```

---

## ACTION ITEM #7: Add Test Baseline to Phase 1.6 (RECOMMENDED)

**Time Required:** 3 hours
**Impact:** Prevents regression, provides rollback criteria

**Before Phase 1.6 (before line 477), insert:**

```markdown
#### 1.5c TEST BASELINE CAPTURE (Specialist 9) 🆕

**⚠️ EXECUTE BEFORE Phase 1.6 misspelling fixes - Establish regression baseline**

- [ ] **Create Test Baseline Report** (Specialist: 9, MCP: bash + filesystem, Est: 1h)
  - [ ] Run: `dotnet test Rogue.Tests --logger "console;verbosity=detailed" > reports/test-baseline.log`
  - [ ] Capture: Coverage baseline: `dotnet test Rogue.Tests --collect:"XPlat Code Coverage" --logger "console"`
  - [ ] Document:
    - Total test count (target: 20-30 before Phase 1.6)
    - Pass rate (expected: 100%)
    - Coverage %: By assembly
  - [ ] Create file: `docs/plans/active/PHASE1_TEST_BASELINE.md`
  - [ ] Success: Baseline documented for rollback comparison

- [ ] **Define Regression Criteria** (Specialist: 9, MCP: filesystem, Est: 1h)
  - [ ] Document acceptable regression thresholds:
    - Test count decrease: Maximum 5% loss (from baseline)
    - Pass rate: Must stay 100%
    - Coverage decrease: Maximum 2% loss (per assembly)
  - [ ] Define rollback triggers:
    - If test failures > 2 per batch → Investigate
    - If coverage drops > 3% → Stop and review
    - If new error patterns emerge → Pause and document
  - [ ] Success: Clear regression metrics defined

- [ ] **Prepare Batch Rollback Procedure** (Specialist: 9, MCP: filesystem, Est: 1h)
  - [ ] Create template: `docs/plans/active/PHASE1_6_BATCH_ROLLBACK_TEMPLATE.md`
  - [ ] Document for each batch:
    - What files changed
    - Quick rollback command: `git checkout -- [batch files]`
    - Time to rollback: ~5 minutes
    - Re-execution steps
  - [ ] Success: Per-batch rollback procedure ready

**Sub-Total: 3 hours**

**Then update existing Phase 1.6 to reference these baselines:**

At line 500, 514, 527, 544, 555 where it says:
```markdown
- [ ] Verification: Run tests after each batch: `dotnet test Rogue.Tests`
```

Change to:
```markdown
- [ ] Verification: Run tests after each batch: `dotnet test Rogue.Tests`
  - Compare against baseline from Phase 1.5c
  - If regressions > thresholds: Execute batch rollback
  - Document results in batch report
```
```

---

## ACTION ITEM #8: Fix Phase 2 Nullable Estimates (OPTIONAL)

**Time Required:** 1 hour
**Impact:** Improves timeline accuracy

**Current State (line 686):**
```markdown
- [ ] **Fix Critical Nullable Warnings** (Specialist: 6, MCP: grep + filesystem, Est: 20h)
```

**Problem:** 2,000 warnings at 2-4 min per warning = 65-130 hours, not 20h

**Options:**

**Option A: Reduce warning count estimate** (more realistic for Phase 1 state)
```markdown
- [ ] **Fix Critical Nullable Warnings** (Specialist: 6, MCP: grep + filesystem, Est: 40h)
  - [ ] Realistic estimate: 500-1,000 warnings in Phase 1 state
  - [ ] At 2-3 min per warning: 16-50 hours
  - [ ] Allocating 40h for critical path (controllers, repos, models)
  - [ ] Remaining warnings deferred to Phase 2.6 (optional cleanup)
```

**Option B: Acknowledge as multi-phase work** (more practical)
```markdown
- [ ] **Fix Critical Nullable Warnings - Phase 2 (Estimated 50% coverage)** (Specialist: 6, MCP: grep + filesystem, Est: 30h)
  - [ ] Realistic estimate: 1,000-2,000 warnings total
  - [ ] Phase 2 scope: 50% of warnings (critical path)
  - [ ] Remaining 50% deferred to Phase 2.6
  - [ ] Rationale: Allows Phase 2 to complete in reasonable time
```

**Recommendation:** Use Option B and update Phase 2 Summary (line 821) and total hours.

---

## SUMMARY OF ALL FIXES

| Action Item | Priority | Time | Blocking | Status |
|---|---|---|---|---|
| #1: Fix Phase Numbering | CRITICAL | 4-6h | YES | Must do |
| #2: Add Phase 1.0 Blocking Validation | CRITICAL | 4-8h | YES | Must do |
| #3: Fix Phase 1.5 Circular Dependency | CRITICAL | 2-3h | YES | Must do |
| #4: Add Phase 0 Pre-Verification | RECOMMENDED | 2h | NO | Should do |
| #5: Update Phase 1.1 to Verification | RECOMMENDED | 1h | NO | Should do (saves 14h) |
| #6: Document Phase 1.2 Decision | RECOMMENDED | 2h | NO | Should do |
| #7: Add Phase 1.6 Test Baseline | RECOMMENDED | 3h | NO | Should do |
| #8: Fix Phase 2 Nullable Estimates | OPTIONAL | 1h | NO | Nice to do |

**Total time to address all items:** 18-26 hours
**Timeline impact:** Add 1 week to schedule for fixes + re-review
**Confidence improvement:** 6/10 → 8-9/10

---

**Next Step:** User decision on which items to address before Phase 1 execution

