# DOTNET6 v4.2 Amendment Verification Checklist

**Purpose:** Verify all 9 amendments from DOTNET6_PLAN_AMENDMENTS_2025-11-18.md are correctly applied to DOTNET6_COMPLETION_MASTER_PLAN.md

**Amendment Source:** docs/plans/active/DOTNET6_PLAN_AMENDMENTS_2025-11-18.md
**Target Plan:** docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md
**Amendment Version:** v4.2
**Amendments Count:** 9 critical corrections + missing work additions
**Approval Status:** ✅ APPROVED FOR IMMEDIATE APPLICATION (2025-11-18)

---

## VERIFICATION PROCESS

**Instructions:**
1. Read DOTNET6_COMPLETION_MASTER_PLAN.md
2. Check each item below against plan content
3. Mark items as complete `[x]` when verified
4. Flag mismatches with ❌ and document issue
5. Require 100% completion before approving plan as v4.2

**How to Use:**
- ✅ = Verification item passed
- ❌ = Verification item failed (document specific mismatch)
- ⚠️ = Partial pass (document what's missing)

---

## AMENDMENT 1: PHASE 1.2 HANGFIRE STATUS CORRECTION

### Phase 1.2 Header
- [ ] Phase header shows: "⚠️ **BLOCKED - PENDING RUNTIME TESTING** (2025-11-17)"
- [ ] Status line shows: "⚠️ **ANALYSIS COMPLETE, RUNTIME VERIFICATION FAILED** - Hangfire currently DISABLED"
- [ ] ❌ Status does NOT show "✅ **COMPLETE**" or "100% COMPLETE"

### Actual Status Section
- [ ] Contains subsection: "**Actual Status (Verified 2025-11-18):**"
- [ ] Lists 4 items with ❌ status:
  - [ ] "❌ **Hangfire server DISABLED** - Lines 264-322 in Program.cs commented out"
  - [ ] "❌ **Mock IBackgroundJobClient registered** - No-op implementation (line 321)"
  - [ ] "❌ **5 recurring jobs NOT executing** - QuickBooks sync, Bill.com sync, etc."
  - [ ] "❌ **Previous completion claim INVALID** - Based on code analysis, not runtime verification"
- [ ] Lists 1 item with ⚠️ status:
  - [ ] "⚠️ **Root cause:** 'AddHangfireServer() connects to database synchronously during initialization'"

### Evidence Section
- [ ] Contains subsection: "**Evidence:**"
- [ ] Lists 3 evidence items with Program.cs line numbers:
  - [ ] "**Program.cs Line 264-267:** Explicit disable comment"
  - [ ] "**Program.cs Line 268-317:** Entire Hangfire configuration commented out (50 lines)"
  - [ ] "**Program.cs Line 321:** `MockBackgroundJobClient` registered"

### Work Actually Completed Section
- [ ] Contains subsection: "**Work Actually Completed:**"
- [ ] Shows 2 items with ✅ status:
  - [ ] "✅ **Analysis complete** - 90-page comprehensive report created"
  - [ ] "✅ **Root cause identified**"
- [ ] Shows 1 item with ✅ status:
  - [ ] "✅ **Fix strategy documented** - PrepareSchemaIfNecessary=false, DisableGlobalLocks=true"
- [ ] Shows 1 item with ⚠️ status:
  - [ ] "⚠️ **Fix NOT applied** - Code changes present but commented out"
- [ ] Shows 1 item with ❌ status:
  - [ ] "❌ **Runtime verification failed** - Application starts but Hangfire not active"

### Required Follow-up Work Section
- [ ] Contains subsection: "**Required Follow-up Work:**"
- [ ] References: "**Phase 1.2.4: Hangfire Runtime Testing (NEW - 4h)**"
- [ ] Lists 5 work items with bullet points
- [ ] Includes success criteria line
- [ ] Shows SQL query: `SELECT COUNT(*) FROM Scheduler.Job WHERE SucceededAt > DATEADD(day, -7, GETDATE())`

### Updated Phase 1.2 Effort Section
- [ ] Shows original estimate: 18h
- [ ] Shows actual analysis work: 4h (completed)
- [ ] Shows remaining runtime testing: 4h (not started)
- [ ] Shows total: 8h (4h complete + 4h pending)

**Amendment 1 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 2: PHASE 1.8 MVC STARTUP.CS MIGRATION (NEW CRITICAL PHASE)

### Phase 1.8 Existence
- [ ] Phase 1.8 exists in Phase 1 section
- [ ] Phase 1.8 appears AFTER Phase 1.7
- [ ] Phase 1.8 appears BEFORE Phase 2

### Phase 1.8 Header
- [ ] Header: "### 1.8 MVC STARTUP.CS → PROGRAM.CS MIGRATION"
- [ ] Contains: "**Goal:** Migrate Rogue.Web/Startup.cs to Program.cs pattern (required for .NET 6)"
- [ ] Contains: "**Duration:** 1.9 business days (15 hours)"
- [ ] Contains: "**Specialists:** 7 (aspnet-mvc-specialist) OR 6 (dotnet-core-specialist) - SINGLE SPECIALIST"
- [ ] Contains: "**Risk Level:** MEDIUM (requires careful middleware order preservation)"
- [ ] Contains: "**Priority:** 🔴 **CRITICAL - APPLICATION BLOCKER** (app won't start without this)"

### Phase 1.8 Dependencies
- [ ] Contains subsection: "**Dependencies:**"
- [ ] Lists "**Requires:** Phase 1.0-1.1 complete (misspellings fixed)"
- [ ] Lists "**Blocks:** Phase 2 (cannot proceed with MVC modernization until Startup.cs migrated)"
- [ ] Lists "**Parallel execution:** Can run in parallel with Phase 1.3-1.7 if 2nd Claude Code instance available"

### Phase 1.8 Work Breakdown (4 Sub-phases)
- [ ] Contains "**Work Breakdown:**" subsection
- [ ] Contains "#### 1.8.1 Read and Analyze Rogue.Web/Startup.cs (2h)"
  - [ ] Has 5 checkboxes for tasks
  - [ ] Has "**Verification:**" line
  - [ ] Has "**Success:**" line
- [ ] Contains "#### 1.8.2 Create New Rogue.Web/Program.cs (6h)"
  - [ ] Has 6 checkboxes for tasks
  - [ ] Has "**Verification:**" line
  - [ ] Has "**Success:**" line
- [ ] Contains "#### 1.8.3 Side-by-Side Verification (3h)"
  - [ ] Has 5 checkboxes for tasks
  - [ ] Has "**Verification:**" line
  - [ ] Has "**Success:**" line
- [ ] Contains "#### 1.8.4 Delete Startup.cs and Test Application Startup (4h)"
  - [ ] Has 8 checkboxes for tasks
  - [ ] Has "**Verification:**" line
  - [ ] Has "**Success:**" line

### Phase 1.8 Rollback Procedure
- [ ] Contains "**Rollback Procedure:**" subsection
- [ ] Shows bash code block with 5 steps
- [ ] Step 1: "Rename Startup.cs.BACKUP → Startup.cs"
- [ ] Step 5: "Verify application starts on Startup.cs"

### Phase 1.8 Success Criteria
- [ ] Contains "**Success Criteria:**" subsection
- [ ] Lists 7 items with ✅ checkboxes
- [ ] Includes "✅ Program.cs created with all services and middleware"
- [ ] Includes "✅ 0 build errors, 0 startup exceptions"

### Phase 1.8 Effort Estimate
- [ ] Shows: "**Estimated Effort:** 15 hours"
- [ ] Shows: "**Actual Effort:** TBD (not yet started)"

**Amendment 2 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 3: PHASE 4.1 MVC API CLIENT VERSION UPDATES (NEW CRITICAL PHASE)

### Phase 4.1 Existence
- [ ] Phase 4.1 exists in Phase 4 section
- [ ] Phase 4.1 appears AFTER Phase 4.0 (API versioning server-side)
- [ ] Phase 4.1 appears BEFORE Phase 4.2

### Phase 4.1 Header
- [ ] Header: "### 4.1 MVC API CLIENT VERSION UPDATES"
- [ ] Contains: "**Goal:** Update 500-800 API client calls in Rogue.Web with X-API-Version headers"
- [ ] Contains: "**Duration:** 1.9 business days (15 hours)"
- [ ] Contains: "**Specialists:** 7 (aspnet-mvc-specialist) OR 2 (code-reviewer) - SINGLE SPECIALIST"
- [ ] Contains: "**Risk Level:** MEDIUM (requires comprehensive testing of all API calls)"
- [ ] Contains: "**Priority:** 🔴 **CRITICAL - API CALLS WILL BREAK** (400 Bad Request without version headers)"

### Phase 4.1 Dependencies
- [ ] Contains subsection: "**Dependencies:**"
- [ ] Lists "**Requires:** Phase 4.0 complete (API versioning implemented server-side)"
- [ ] Lists "**Blocks:** Phase 5+ (cannot test performance if API calls broken)"
- [ ] Lists "**Parallel execution:** Can run in parallel with Phase 4.2-4.3 if 2nd Claude Code instance available"

### Phase 4.1 Work Breakdown (4 Sub-phases)
- [ ] Contains "**Work Breakdown:**" subsection
- [ ] Contains "#### 4.1.1 Inventory All API Client Calls (4h)"
  - [ ] Has grep commands: `rg "HttpClient|WebClient|RestSharp" Rogue.Web/ --type cs`
  - [ ] Has grep commands: `rg "\"api/|'/api/" Rogue.Web/ --type cs`
  - [ ] Mentions expected: "40-50 files, 500-800 calls"
- [ ] Contains "#### 4.1.2 Create API Client Helper with Versioning (3h)"
  - [ ] Mentions "Rogue.Web/Helpers/VersionedApiClient.cs"
  - [ ] Mentions extension methods: GetAsync, PostAsync, PutAsync, DeleteAsync
- [ ] Contains "#### 4.1.3 Update MVC Controllers with Versioned Client (6h)"
  - [ ] Mentions "Replace direct HttpClient calls with VersionedApiClient"
  - [ ] Mentions updating GET/POST/PUT/DELETE requests
- [ ] Contains "#### 4.1.4 End-to-End API Call Testing (2h)"
  - [ ] Mentions testing login flow, dashboard, job tickets, invoices
  - [ ] Mentions verifying 200 OK responses (not 400 Bad Request)
  - [ ] Mentions checking logs for `X-API-Version: 1`

### Phase 4.1 Rollback Procedure
- [ ] Contains "**Rollback Procedure:**" subsection
- [ ] Shows bash code block with 5 steps
- [ ] Step 1: "Git revert changes to Rogue.Web controllers"
- [ ] Step 2: "Delete Rogue.Web/Helpers/VersionedApiClient.cs"

### Phase 4.1 Success Criteria
- [ ] Contains "**Success Criteria:**" subsection
- [ ] Lists 6 items with ✅ checkboxes
- [ ] Includes "✅ All 500-800 API calls updated with version headers"
- [ ] Includes "✅ API logs show `X-API-Version: 1` on all requests"

### Phase 4.1 Effort Estimate
- [ ] Shows: "**Estimated Effort:** 15 hours"
- [ ] Shows: "**Actual Effort:** TBD (not yet started)"

**Amendment 3 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 4: PHASE 2 MVC EXPANSION (+14H)

### Phase 2.0 Unchanged
- [ ] Phase 2.0 exists: "### 2.0 FILE-SCOPED NAMESPACES (8h)"
- [ ] Scope mentions: "Convert all files in Rogue.API, Rogue.Common to file-scoped namespaces"
- [ ] Estimate: 8h (unchanged)

### Phase 2.2 Added (NEW)
- [ ] Phase 2.2 exists: "### 2.2 MVC FILE-SCOPED NAMESPACES (14h)"
- [ ] Contains 🆕 marker or similar indicator
- [ ] Contains: "**Goal:** Convert Rogue.Web to file-scoped namespaces"
- [ ] Contains: "**Specialists:** 2 (code-reviewer) OR 7 (aspnet-mvc-specialist)"
- [ ] Contains: "**Files affected:** ~103 controllers + 200+ views/helpers (expected 300+ files)"

### Phase 2.2 Work Items
- [ ] Lists 5 checkboxes for work items:
  - [ ] Convert all Rogue.Web/Controllers/*.cs (103 files)
  - [ ] Convert all Rogue.Web/Helpers/*.cs (~50 files)
  - [ ] Convert all Rogue.Web/Models/*.cs (~80 files)
  - [ ] Convert all Rogue.Web/Areas/*/Controllers/*.cs (~30 files)
  - [ ] Test compilation after each batch
- [ ] Contains "**Verification:**" line
- [ ] Contains "**Success:**" line

### Phase 2 Total Updated
- [ ] Phase 2 section shows updated total hours
- [ ] Shows old total: 32h (or similar reference to original)
- [ ] Shows new total: 46h
- [ ] Shows increase: +14h MVC work

**Amendment 4 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 5: PHASE 8.3 ASYNC/AWAIT SCOPE CORRECTION

### Phase 8.3 Header
- [ ] Header: "### 8.3 SYNC-OVER-ASYNC ELIMINATION (15h)"
- [ ] ❌ Does NOT show "12h" (old estimate)
- [ ] Contains 🔴 marker: "🔴 SCOPE INCREASED" or similar

### Phase 8.3 Goal
- [ ] Goal shows: "Eliminate 115 sync-over-async blocking calls (21 more than estimated)"
- [ ] ❌ Does NOT show "94 sync-over-async blocking calls"
- [ ] Mentions "21 undiscovered blocking calls = production deadlock risk"

### Evidence of Underestimate Section
- [ ] Contains subsection: "**Evidence of Underestimate:**"
- [ ] Mentions grep verification (2025-11-18): **115 instances**
- [ ] Mentions original estimate: 94 calls across 30-35 files
- [ ] Mentions actual: 115 calls across 45-50 files
- [ ] Mentions underestimate by 21 calls

### Impact of 21 Undiscovered Calls
- [ ] Contains subsection: "**Impact of 21 Undiscovered Calls:**"
- [ ] Lists 3 impacts:
  - [ ] 2-4x performance degradation under load
  - [ ] Thread pool exhaustion risk
  - [ ] Potential deadlocks in concurrent scenarios

### Updated Work Breakdown
- [ ] Contains: "**Updated Work Breakdown:**"
- [ ] First item: "Grep verification FIRST: `rg \"\.Result|\.Wait\(\)\" --type cs | wc -l` (expected: 115)"
- [ ] Mentions: "Expected: **115 instances across 45-50 files** (revised from 94 across 30-35)"
- [ ] Final verification item: "`rg \"\.Result|\.Wait\(\)\" --type cs | wc -l` returns **0**"

### Success Criteria Updated
- [ ] Contains: "**Success Criteria (Updated):**"
- [ ] First item: "✅ All 115 blocking calls eliminated (not 94)"
- [ ] Item: "✅ Final grep returns 0 results"

### Effort Estimate
- [ ] Shows: "**Estimated Effort:** 15h (increased from 12h due to +21 calls)"
- [ ] Shows: "**Actual Effort:** TBD (not yet started)"

**Amendment 5 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 6: PHASE 8.5 TELERIK OPTIMIZATION - DEFER TO PHASE 9

### Phase 8.5 Header
- [ ] Header contains: "### 8.5 TELERIK GRID OPTIMIZATION - ⚠️ DEFERRED TO PHASE 9 (OPTIONAL)"
- [ ] Contains ⚠️ marker indicating deferral

### Deferral Explanation Section
- [ ] Contains original estimate: "**Original Estimate:** 15 hours (all 103 controllers)"
- [ ] Contains realistic estimate: "**Realistic Estimate:** 150-167 hours (comprehensive optimization)"
- [ ] Contains decision: "**Decision:** DEFER to Phase 9 (tied to service layer implementation)"

### Rationale for Deferral
- [ ] Contains subsection: "**Rationale for Deferral:**"
- [ ] Lists 4 rationale items:
  - [ ] Underestimate Factor: 10-18x (15h vs 150-167h actual)
  - [ ] AutoMapper Dependency: Requires Phase 9 service layer
  - [ ] ROI Without Service Layer: Limited (60-70% gain on 20% of grids)
  - [ ] ROI With Service Layer: Significant (300-500% gain, 8-10x faster)

### Phase 8.5 Replacement (Minimal Scope)
- [ ] Contains: "**Phase 8.5 Replacement (Minimal Scope - 15h):**"
- [ ] Goal: "Optimize 5-10 highest-traffic grids only (no comprehensive overhaul)"

### Minimal Scope Work Breakdown (4 Sub-phases)
- [ ] Contains "#### 8.5.1 Identify High-Traffic Grids (2h)"
- [ ] Contains "#### 8.5.2 Server-Side Paging for High-Traffic Grids (8h)"
- [ ] Contains "#### 8.5.3 Response Compression (2h)"
- [ ] Contains "#### 8.5.4 Documentation for Future Phase 9 Work (3h)"
- [ ] Each sub-phase has checkboxes, verification, and success criteria

### Minimal Scope Success Criteria
- [ ] Contains: "**Minimal Scope Success Criteria:**"
- [ ] Lists 5 items:
  - [ ] "✅ 5-10 highest-traffic grids optimized (not all 103)"
  - [ ] "✅ 60-70% performance improvement on targeted grids"
  - [ ] "✅ Response compression enabled"
  - [ ] "✅ Remaining 93-98 grids documented for Phase 9"
  - [ ] "✅ 15 hour estimate maintained (no scope creep)"

### Full Optimization Moved to Phase 9
- [ ] Contains: "**Full Optimization Moved to Phase 9:**"
- [ ] Mentions: "**Phase 9.4 Telerik Comprehensive Optimization (150h)**"
- [ ] Shows requirements: "**Requires:** Phase 9.1-9.3 service layer complete"
- [ ] Shows ROI: "**ROI:** 300-500% performance gain (8-10x faster)"
- [ ] Shows status: "**Status:** OPTIONAL - only execute if Phase 9 approved"

### Effort Estimate
- [ ] Shows minimal effort: "**Estimated Effort (Minimal):** 15h (maintained)"
- [ ] Shows comprehensive effort: "**Estimated Effort (Comprehensive, Phase 9):** 150-167h (deferred)"

**Amendment 6 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 7: TOTAL HOURS UPDATE

### Document Header Totals
- [ ] Document header or executive summary shows: "**Phases 1-8 (Required):** 491 hours"
- [ ] ❌ Does NOT show "440 hours" for Phases 1-8
- [ ] Shows: "**Phase 9 (Optional):** +252 hours if approved"
- [ ] ❌ Does NOT show "102 hours" for Phase 9

### Breakdown of Hours
- [ ] Contains breakdown section showing:
  - [ ] Phase 1: Shows total including +4h adjustment (likely 166h total)
  - [ ] Phase 1.8: +15h (MVC Startup.cs migration) 🆕
  - [ ] Phase 2: Shows 46h total (32h original + 14h)
  - [ ] Phase 4.1: +15h (MVC API client updates) 🆕
  - [ ] Phase 8.3: Shows 15h (increased from 12h)
  - [ ] Phase 8.5: 15h minimal scope maintained

### Phase 9 Breakdown
- [ ] Shows Phase 9.1-9.3: 102h (service layer - original estimate)
- [ ] Shows Phase 9.4: +150h (Telerik comprehensive optimization - deferred from Phase 8.5) 🆕
- [ ] Total Phase 9: 252h

### Missing Work Summary
- [ ] Contains section: "**Breakdown of +51h Missing Work:**"
- [ ] Lists 5 items:
  - [ ] +4h: Phase 1.2.4 Hangfire runtime testing
  - [ ] +15h: Phase 1.8 MVC Startup.cs → Program.cs migration
  - [ ] +14h: Phase 2.2 MVC file-scoped namespaces
  - [ ] +15h: Phase 4.1 MVC API client version updates
  - [ ] +3h: Phase 8.3 additional 21 blocking calls
- [ ] Shows total: 51 hours missing work added

**Amendment 7 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 8: UPDATED PHASE 1 COMPLETION STATUS

### Phase 1 Progress Summary Section
- [ ] Contains section: "**Phase 1 Progress Summary (Updated 2025-11-18):**"
- [ ] Lists all Phase 1 sub-phases with status icons

### Phase 1 Sub-phase Statuses
- [ ] ✅ **Phase 1.0:** Code & Database Misspelling Fix - **COMPLETE** (51h actual)
- [ ] ✅ **Phase 1.1:** Final Cleanup & Column Rename - **COMPLETE** (4h actual)
- [ ] ⚠️ **Phase 1.2:** Hangfire Re-enablement & Analysis - **BLOCKED - PENDING RUNTIME TESTING** (4h analysis complete, 4h runtime testing pending)
  - [ ] ❌ Does NOT show "COMPLETE" status
- [ ] ✅ **Phase 1.2.1:** Login Async Conversion - **COMPLETE** (6.5h actual)
- [ ] ✅ **Phase 1.2.2:** EF Core Entity Type Fix - **COMPLETE** (1h actual)
- [ ] ✅ **Phase 1.2.3:** Development Environment Startup & Login Fix - **COMPLETE** (2h actual)
- [ ] ⏸️ **Phase 1.2.4:** Hangfire Runtime Testing - **NOT STARTED** (4h estimated) 🆕
- [ ] ⏸️ **Phase 1.3:** System.Drawing Replacement - **NOT STARTED** (11-12h revised)
- [ ] ⏸️ **Phase 1.4:** Bill.com Integration Fix - **NOT STARTED** (53h estimated)
- [ ] ⏸️ **Phase 1.5:** Test Infrastructure Setup - **NOT STARTED** (8h estimated)
- [ ] ⏸️ **Phase 1.6:** *(Merged into Phase 1.0)* - **COMPLETE**
- [ ] ⏸️ **Phase 1.7:** Comprehensive Testing - **NOT STARTED** (7h estimated)
- [ ] ⏸️ **Phase 1.8:** MVC Startup.cs → Program.cs Migration - **NOT STARTED** (15h estimated) 🆕

### Overall Phase 1 Completion
- [ ] Shows completion percentage: "**Overall Phase 1 Completion: 41%**"
- [ ] Shows hours completed: "68.5h completed of 166h total"
- [ ] Shows increase note: "(increased from 162h)" or similar
- [ ] ❌ Does NOT show "44% completion" (old calculation)

**Amendment 8 Verification:** ☐ PASS / ☐ FAIL

---

## AMENDMENT 9: EXECUTION STRATEGY - HYBRID APPROACH

### Primary Plan Section
- [ ] Contains: "**Primary Plan: DOTNET6_COMPLETION_MASTER_PLAN.md (Sequential)**"
- [ ] Shows timeline: "**Timeline:** 14 weeks (baseline)" or "12-13 weeks"
- [ ] Shows effort: "**Effort:** 491 hours (updated from 440h)"
- [ ] Shows instances: "**Instances:** 1 Claude Code instance (primary)"
- [ ] Shows risk: "**Risk:** LOW (sequential execution, no coordination)"
- [ ] Shows progress: "**Progress:** Preserve 44% Phase 1 complete (68.5h invested)" or updated percentage

### Opportunistic Parallel Execution Section
- [ ] Contains: "**Opportunistic Parallel Execution (When 2nd Instance Available):**"
- [ ] Mentions MVC phases can run in parallel: 1.8, 4.1, 2.2
- [ ] Shows instance 1 focus: API work (Phases 1.3-1.7, 2-8)
- [ ] Shows instance 2 focus: MVC work (Phase 1.8 Week 1, Phase 4.1 Week 6, Phase 2.2 Week 3)
- [ ] Shows parallel timeline: "**Timeline if parallel:** 11-12 weeks (2-3 weeks faster)"
- [ ] Shows risk: "**Risk:** LOW-MEDIUM (minimal coordination, clear boundaries)"

### Reference Plan Section
- [ ] Contains: "**Reference Plan: PARALLEL_EXECUTION_PLAN_2_INSTANCES.md**"
- [ ] Shows use as: "**Use as:** Reference for optimization opportunities"
- [ ] Shows status: "**Status:** Keep in docs/plans/active/ for comparison"
- [ ] Shows note: "**Note:** Contains all missing MVC work (51h) already scoped"

**Amendment 9 Verification:** ☐ PASS / ☐ FAIL

---

## TOTALS VERIFICATION

### Document Header/Executive Summary
- [ ] Header shows Phases 1-8 total: **491 hours**
  - [ ] ❌ Does NOT show "440 hours"
- [ ] Header shows Phase 9 total: **252 hours (optional)**
  - [ ] ❌ Does NOT show "102 hours"
- [ ] Header shows Phase 1 completion: **41%** or **68.5h of 166h**
  - [ ] ❌ Does NOT show "44%" (old calculation with 162h denominator)

### Individual Phase Totals
- [ ] **Phase 1 Total:** 166h (increased from 162h)
  - [ ] Breakdown includes +4h (1.2.4) + 15h (1.8) = +19h over original 147h
- [ ] **Phase 2 Total:** 46h (increased from 32h)
  - [ ] Shows 8h (2.0) + 14h (2.2) + other sub-phases
- [ ] **Phase 4 Total:** Includes +15h for Phase 4.1
  - [ ] Shows Phase 4.1 as new 15h addition
- [ ] **Phase 8 Total:** Includes 15h for 8.3 (not 12h), 15h for 8.5 (maintained)
  - [ ] Phase 8.3: 15h (increased from 12h)
  - [ ] Phase 8.5: 15h (minimal scope maintained)
- [ ] **Phase 9 Total:** 252h
  - [ ] Breakdown shows 102h (9.1-9.3) + 150h (9.4 Telerik comprehensive)

### Duration Estimates
- [ ] Shows sequential timeline: **12-13 weeks** or **14 weeks** (baseline)
- [ ] Shows parallel timeline: **11-12 weeks** (if 2 instances available)
- [ ] Shows duration reduction: **2-3 weeks faster** with parallel execution

**Totals Verification:** ☐ PASS / ☐ FAIL

---

## CRITICAL MARKERS VERIFICATION

### Phase 1.8 CRITICAL Marker
- [ ] Phase 1.8 header contains: "🔴 **CRITICAL - APPLICATION BLOCKER**"
- [ ] Phase 1.8 priority explicitly states: "app won't start without this" or similar

### Phase 4.1 CRITICAL Marker
- [ ] Phase 4.1 header contains: "🔴 **CRITICAL - API CALLS WILL BREAK**"
- [ ] Phase 4.1 priority explicitly states: "400 Bad Request without version headers" or similar

### Phase 8.3 SCOPE INCREASED Marker
- [ ] Phase 8.3 header contains: "🔴 SCOPE INCREASED" or similar marker
- [ ] Phase 8.3 mentions 21 undiscovered blocking calls = deadlock risk

### Phase 8.5 DEFERRED Marker
- [ ] Phase 8.5 header contains: "⚠️ DEFERRED TO PHASE 9 (OPTIONAL)"
- [ ] Phase 8.5 clearly shows minimal scope (15h) vs comprehensive scope (150h deferred)

### Phase 1.2 BLOCKED Marker
- [ ] Phase 1.2 header contains: "⚠️ **BLOCKED - PENDING RUNTIME TESTING**"
- [ ] Phase 1.2 does NOT show "✅ COMPLETE" status

**Critical Markers Verification:** ☐ PASS / ☐ FAIL

---

## ADDITIONAL QUALITY CHECKS

### Amendment References
- [ ] Plan mentions amendment version: "v4.2" or "Amendment v4.2"
- [ ] Plan mentions amendment date: "2025-11-18" or "Updated 2025-11-18"
- [ ] Plan references DOTNET6_PLAN_AMENDMENTS_2025-11-18.md document

### Approval References
- [ ] Plan mentions approval status: "APPROVED FOR IMMEDIATE APPLICATION"
- [ ] Plan mentions approver: "Stephen Baltazar"
- [ ] Plan mentions approval date: "2025-11-18"

### Cross-Reference Consistency
- [ ] All phase hour estimates in individual sections match totals summary
- [ ] All phase numbers sequential (no missing numbers like 1.7 → 2.0 skipping 1.8)
- [ ] All 🆕 markers correctly identify new phases (1.2.4, 1.8, 4.1, 2.2)

### Documentation Links
- [ ] Plan references PARALLEL_EXECUTION_PLAN_2_INSTANCES.md for opportunistic parallel work
- [ ] Plan mentions keeping PARALLEL plan in docs/plans/active/ for comparison
- [ ] Plan references Phase 9 for deferred Telerik work

**Additional Quality Checks:** ☐ PASS / ☐ FAIL

---

## FINAL VERIFICATION SUMMARY

### Amendment Verification Results
- [ ] Amendment 1 (Phase 1.2 Status): ☐ PASS / ☐ FAIL
- [ ] Amendment 2 (Phase 1.8 New): ☐ PASS / ☐ FAIL
- [ ] Amendment 3 (Phase 4.1 New): ☐ PASS / ☐ FAIL
- [ ] Amendment 4 (Phase 2 Expansion): ☐ PASS / ☐ FAIL
- [ ] Amendment 5 (Phase 8.3 Scope): ☐ PASS / ☐ FAIL
- [ ] Amendment 6 (Phase 8.5 Deferral): ☐ PASS / ☐ FAIL
- [ ] Amendment 7 (Total Hours): ☐ PASS / ☐ FAIL
- [ ] Amendment 8 (Phase 1 Status): ☐ PASS / ☐ FAIL
- [ ] Amendment 9 (Execution Strategy): ☐ PASS / ☐ FAIL

### Verification Totals
- [ ] Totals Verification: ☐ PASS / ☐ FAIL
- [ ] Critical Markers Verification: ☐ PASS / ☐ FAIL
- [ ] Additional Quality Checks: ☐ PASS / ☐ FAIL

### Overall Verification Status
- [ ] **ALL CHECKS PASSED** ✅ - Plan approved as v4.2
- [ ] **SOME CHECKS FAILED** ❌ - Document discrepancies below

---

## DISCREPANCY LOG

**Instructions:** Document any verification failures below with specific details.

| Amendment # | Check Item | Expected | Actual | Issue Description |
|------------|------------|----------|--------|-------------------|
| Example: 1 | Phase 1.2 Header | "⚠️ BLOCKED" | "✅ COMPLETE" | Status not corrected |
|  |  |  |  |  |
|  |  |  |  |  |
|  |  |  |  |  |

---

## APPROVAL GATE

**Requirement:** 100% verification pass (all checks ✅) before approving DOTNET6_COMPLETION_MASTER_PLAN.md as v4.2

**Verification Status:**
- ☐ **APPROVED** - All 9 amendments verified, plan is v4.2 compliant
- ☐ **REJECTED** - Discrepancies found, plan needs correction

**Verified By:** _______________________
**Verification Date:** _______________________
**Verification Notes:**

---

**Checklist Version:** 1.0
**Created:** 2025-11-19
**Purpose:** Verify DOTNET6_COMPLETION_MASTER_PLAN.md compliance with v4.2 amendments
**Maintained By:** Stephen Baltazar
**File Location:** docs/plans/active/DOTNET6_V4.2_AMENDMENT_VERIFICATION_CHECKLIST.md
