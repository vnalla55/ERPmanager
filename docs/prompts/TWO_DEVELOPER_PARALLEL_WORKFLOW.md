# SOLOMANAGER .NET 6 MIGRATION - TWO DEVELOPER PARALLEL WORKFLOW

**Document Version:** 1.0  
**Created:** 2025-01-20  
**Purpose:** Orchestrate two Claude Code instances working in parallel on .NET 6 migration with comprehensive verification  
**Master Plan:** `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md`

---

## EXECUTIVE SUMMARY

This prompt enables **two developers** (Developer A and Developer B) to work **simultaneously** on the SoloManager .NET 6 migration using **separate git branches** with **multiple verification layers**:

1. **Branch Strategy:** Each developer works on isolated feature branches
2. **Specialist Swarms:** Each task uses 2-5 specialists working in parallel
3. **Skills Integration:** Every task leverages relevant skills from `.claude/skills/`
4. **MCP Tools:** All verification uses MSSQL, Telerik, and Filesystem MCP servers
5. **GitHub Reviews:** Optional Claude Code PR review at merge points
6. **Cross-Verification:** Specialists from opposite developer can review critical work

**Timeline:** 48-55 business days (9.6-11 weeks) with parallel execution  
**Total Effort:** 388 hours (Required Phases 1-8)  
**Risk Mitigation:** 5 verification layers + rollback procedures

---

## BRANCH STRATEGY

### Branch Architecture

```
main (production)
  ├── dev (integration branch)
  │   ├── developer-a/phase-1-foundation ← Developer A working branch
  │   ├── developer-a/phase-3-database ← Developer A working branch
  │   ├── developer-a/phase-5-dependencies ← Developer A working branch
  │   ├── developer-a/phase-7-performance ← Developer A working branch
  │   │
  │   ├── developer-b/phase-2-modernization ← Developer B working branch
  │   ├── developer-b/phase-4-api-standards ← Developer B working branch
  │   ├── developer-b/phase-6-com-refactor ← Developer B working branch
  │   └── developer-b/phase-8-optimization ← Developer B working branch
```

### Branch Workflow Rules

**✅ ALWAYS:**
- Create feature branch from `dev` before starting work
- Name branches: `developer-{a|b}/phase-{N}-{description}`
- Commit after every completed subtask (granular history)
- Push to remote after every major milestone
- Create PR to `dev` after phase completion
- Delete feature branch after successful merge

**❌ NEVER:**
- Commit directly to `main` or `dev`
- Work on same files simultaneously (coordinate via GitHub Issues)
- Merge without verification checklist completion
- Skip rollback procedure documentation

---

## DEVELOPER ASSIGNMENTS

### Developer A - Data & Infrastructure (Phases 1, 3, 5, 7)

**Phase 1: Foundation Cleanup** (20.8 days)
- Database misspelling fixes (✅ COMPLETE)
- Hangfire re-enablement (✅ COMPLETE)
- System.Drawing replacement
- Bill.com integration fixes
- Test infrastructure setup

**Phase 3: Database Schema Standardization** (6-8 days)
- Zero-downtime migration strategy
- Table renames (7 tables)
- Foreign key index optimization (50-60 indexes)

**Phase 5: Dependency Updates** (5-7 days)
- Package audit and updates
- iTextSharp → iText7 migration
- Security updates

**Phase 7: Performance Optimization** (9-11 days)
- EF Core compiled model (✅ Prerequisites complete)
- N+1 query fixes
- Async/await refactoring
- Database query optimization

**Total: ~41-47 days (can execute in parallel with Developer B)**

---

### Developer B - API & Modernization (Phases 2, 4, 6)

**Phase 2: .NET 6 Pattern Modernization** (6-8 days)
- GlobalUsings.cs creation
- File-scoped namespaces
- IOptions pattern implementation
- Structured logging
- Nullable reference types

**Phase 4: API Standardization** (6.6 days)
- API versioning (v7.1.0 packages)
- MVC client version updates (✅ CRITICAL - 15h)
- Endpoint consolidation
- Swagger documentation

**Phase 6: COM Modernization** (6-8 days)
- COM inventory
- Office automation replacement (EPPlus)
- Legacy DLL refactoring
- Cross-platform compatibility

**Total: ~18.6-23.6 days (executes in parallel with Developer A)**

---

## VERIFICATION FRAMEWORK

### Layer 1: Real-Time Specialist Verification

**Every Task Uses 2-5 Specialists:**

```yaml
Example: Phase 1.3 - System.Drawing Replacement
  Specialists:
    - error-debugging:debugger (analyze current usage)
    - backend-architect (design replacement strategy)
    - dotnet-performance-profiler (benchmark before/after)
    - integration-testing-specialist (test PDF generation)
    - api-documentation-specialist (document changes)
  
  Execution:
    1. Specialist 1 + 2 analyze in parallel (8h)
    2. Specialist 2 + 3 implement + test in parallel (16h)
    3. Specialist 4 + 5 verify + document in parallel (6h)
  
  Verification:
    ✅ All 5 specialists sign off
    ✅ Build succeeds (0 errors)
    ✅ Tests pass (100% coverage for changed code)
    ✅ Performance meets target (50x improvement documented)
```

**Specialist Load Balancing:**
- If specialist fails → Find replacement from different plugin
- Document replacement in execution log
- NEVER skip tasks due to specialist unavailability
- Use sequential-thinking MCP tool for complex decisions

---

### Layer 2: Skills-Based Verification

**Every Task Reads Relevant Skills Before Execution:**

```yaml
Example: Phase 4.2 - API Versioning
  Skills to Read:
    - .claude/skills/api-integration-resilience/
    - .claude/skills/dotnet-performance-patterns/
    - .claude/skills/testing-strategies/
  
  Process:
    1. Claude Code reads skill BEFORE writing any code
    2. Specialist applies skill best practices
    3. Verification checks skill compliance
  
  Example Skill Check:
    ✅ HttpClient uses IHttpClientFactory (not `new HttpClient()`)
    ✅ Polly policies applied (retry, circuit breaker, timeout)
    ✅ API versioning uses Asp.Versioning.Mvc v7.1.0
    ✅ Tests verify version header: X-API-Version: 1
```

**Available Skills:**
- `dotnet-performance-patterns/` - Async, caching, compiled models
- `efcore-optimization/` - N+1 fixes, indexing, query optimization
- `hangfire-patterns/` - Background job resilience
- `sql-server-indexing/` - FK indexes, covering indexes
- `telerik-ui-optimization/` - Grid performance, server-side paging
- `api-integration-resilience/` - Polly, HttpClient, retry logic
- `testing-strategies/` - Unit, integration, E2E testing
- `authentication-authorization/` - RBAC, JWT, security

---

### Layer 3: MCP Tool Verification

**All Factual Claims Must Use MCP Tools:**

```yaml
Database Verification (MSSQL MCP):
  - Query table existence: mssql.query("SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'User'")
  - Verify column types: mssql.describe_table("User")
  - Check FK relationships: mssql.query("SELECT * FROM sys.foreign_keys")
  - Count records: mssql.query("SELECT COUNT(*) FROM JobTickets")

Telerik Verification (Telerik MCP):
  - Check grid configuration: telerik-aspnetcore-html-assistant
  - Verify TagHelper syntax: telerik-aspnetcore-tag-assistant
  - Test server-side paging implementation

File System Verification (Filesystem MCP):
  - Read files: filesystem.read_text_file("Rogue.API/Program.cs")
  - List directory: filesystem.list_directory("Rogue.API/Controllers")
  - Search files: filesystem.search_files("/", "*.csproj")
  - Get file info: filesystem.get_file_info("Rogue.API/Rogue.API.csproj")
```

**MCP Tool Protocol:**
- Main Agent (not specialists) uses MCP tools
- Every database claim requires mssql.query verification
- Every file claim requires filesystem verification
- NEVER guess or assume - always verify

---

### Layer 4: GitHub PR Review (Optional)

**Claude Code PR Review Integration:**

```yaml
Trigger: When Developer A creates PR to merge phase branch → dev
Process:
  1. Developer A: Push branch to GitHub
  2. Developer A: Create PR (developer-a/phase-1-foundation → dev)
  3. User: Assigns Claude Code as reviewer
  4. Claude Code: Reviews PR using GitHub API
     - Check: All tests pass
     - Check: No merge conflicts
     - Check: Verification checklist complete
     - Check: Rollback procedure documented
     - Check: Specialist sign-offs present
  5. Claude Code: Approves or requests changes
  6. Developer A: Address feedback
  7. Merge to dev after Claude approval

Benefits:
  - Independent verification layer
  - Catches issues before merge
  - Maintains code quality standards
  - Documents review decisions
```

**Setup (if using GitHub PR review):**
1. Enable GitHub API access in Claude Code settings
2. Configure branch protection rules (require Claude review)
3. Add verification checklist to PR template
4. Document Claude's review criteria

---

### Layer 5: Cross-Developer Verification (Critical Phases)

**High-Risk Phases Require Cross-Review:**

```yaml
Example: Phase 3 - Database Schema Changes (High Risk)
  Primary: Developer A
  Cross-Reviewer: Developer B + 2 specialists
  
  Process:
    1. Developer A completes Phase 3 (table renames, FK indexes)
    2. Developer A creates PR with verification checklist
    3. Developer B reviews PR:
       - Specialist 1 (sql-server-optimizer): Verify index strategy
       - Specialist 2 (efcore-migration-specialist): Verify EF mapping
    4. Developer B runs verification queries via mssql MCP
    5. Developer B approves or requests changes
    6. Developer A addresses feedback
    7. Merge after cross-developer approval

High-Risk Phases Requiring Cross-Review:
  - Phase 1.0-1.1: Database misspelling fixes (✅ COMPLETE)
  - Phase 3: Database schema changes (table renames, FK indexes)
  - Phase 5: iTextSharp migration (licensing risk)
  - Phase 7: EF Core compiled model regeneration
```

---

## CLAUDE CODE PROMPT TEMPLATE

Use this prompt for each phase. Replace `{PHASE}`, `{DEVELOPER}`, and `{TASKS}` with actual values.

---

### **PROMPT START**

```markdown
# SOLOMANAGER .NET 6 MIGRATION - {PHASE} ({DEVELOPER})

## CONTEXT

I am {DEVELOPER} working on Phase {PHASE} of the SoloManager .NET 6 migration.

**Master Plan:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md`

**My Phase:** Phase {PHASE} - {PHASE_NAME}
**Duration:** {DURATION} business days
**Estimated Effort:** {EFFORT} hours
**Risk Level:** {RISK_LEVEL}

**Dependencies:**
- ✅ Phase {N-1} complete
- ⏳ Phase {N+1} blocked until this phase completes

---

## EXECUTION PROTOCOL

### Step 1: Read Master Plan (MANDATORY)

```bash
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md
```

**Focus on:**
- Phase {PHASE} Checklist (tasks 1-N)
- Specialist assignments
- MCP tool usage
- Verification criteria
- Rollback procedures

---

### Step 2: Create Feature Branch

```bash
git checkout dev
git pull origin dev
git checkout -b {DEVELOPER}/phase-{PHASE}-{DESCRIPTION}
git push -u origin {DEVELOPER}/phase-{PHASE}-{DESCRIPTION}
```

**Verification:**
✅ Branch created from latest `dev`
✅ Branch pushed to remote
✅ Branch name follows convention

---

### Step 3: Read Relevant Skills (MANDATORY)

**For Phase {PHASE}, read these skills BEFORE starting:**

```bash
# Read all relevant skills
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\{SKILL_1}\README.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\{SKILL_2}\README.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\{SKILL_3}\README.md
```

**Skills for Phase {PHASE}:**
- {SKILL_1} - {SKILL_1_PURPOSE}
- {SKILL_2} - {SKILL_2_PURPOSE}
- {SKILL_3} - {SKILL_3_PURPOSE}

**Apply skill best practices to all code changes.**

---

### Step 4: Load Specialists (PARALLEL EXECUTION)

**For Phase {PHASE}, deploy these specialists:**

```yaml
Primary Specialists (Execute Tasks):
  - {SPECIALIST_1} - {TASK_1}
  - {SPECIALIST_2} - {TASK_2}
  - {SPECIALIST_3} - {TASK_3}

Verification Specialists (Review Work):
  - {SPECIALIST_4} - {VERIFICATION_1}
  - {SPECIALIST_5} - {VERIFICATION_2}

Execution Strategy:
  - Specialists {1-3} work in PARALLEL on independent tasks
  - Specialists {4-5} review in PARALLEL after completion
  - Use sequential-thinking MCP for complex decisions
```

**Load specialists:**

```bash
# Load specialist files
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{SPECIALIST_1}.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{SPECIALIST_2}.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{SPECIALIST_3}.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{SPECIALIST_4}.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{SPECIALIST_5}.md
```

---

### Step 5: Execute Phase Tasks (WITH VERIFICATION)

**For each task in Phase {PHASE}:**

#### Task {N}: {TASK_NAME}

**Responsible Specialist:** {SPECIALIST_NAME}

**MCP Tools Required:**
- mssql (database verification)
- filesystem (file operations)
- telerik-aspnetcore-html-assistant (if Telerik work)

**Execution Steps:**

1. **Pre-Flight Verification:**
   ```bash
   # Use MCP tools to verify current state
   mssql.query("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{TABLE}'")
   filesystem.read_text_file("Rogue.API/Program.cs")
   ```

2. **Specialist Analysis:**
   - {SPECIALIST_NAME} reads relevant code files
   - {SPECIALIST_NAME} uses sequential-thinking MCP for complex decisions
   - {SPECIALIST_NAME} creates implementation plan

3. **Implementation:**
   - {SPECIALIST_NAME} writes code changes
   - {SPECIALIST_NAME} writes tests alongside implementation
   - {SPECIALIST_NAME} documents changes

4. **Build Verification:**
   ```bash
   dotnet clean
   dotnet build Rogue.sln
   # Expected: 0 errors, <10 warnings
   ```

5. **Test Verification:**
   ```bash
   dotnet test Rogue.Tests
   # Expected: 100% pass rate
   ```

6. **MCP Verification:**
   ```bash
   # Verify database changes (if applicable)
   mssql.query("SELECT COUNT(*) FROM {TABLE}")
   
   # Verify file changes
   filesystem.read_text_file("{CHANGED_FILE}")
   ```

7. **Commit Changes:**
   ```bash
   git add .
   git commit -m "Phase {PHASE}.{N}: {TASK_NAME} - {SUMMARY}"
   git push origin {DEVELOPER}/phase-{PHASE}-{DESCRIPTION}
   ```

**Verification Checklist:**
- [ ] Build succeeds (0 errors)
- [ ] Tests pass (100% of new code covered)
- [ ] MCP verification complete (database/files verified)
- [ ] Specialist sign-off documented
- [ ] Changes committed and pushed
- [ ] Rollback procedure documented

**If Anything Fails:**
1. **STOP immediately**
2. Document the failure
3. Present options to user:
   - Option 1: Rollback changes
   - Option 2: Fix issue
   - Option 3: Skip task (requires approval)
4. **WAIT for user approval** before proceeding

---

### Step 6: Phase Completion Verification

**After all tasks complete:**

1. **Run Full Verification Suite:**
   ```bash
   # Build verification
   dotnet clean
   dotnet build Rogue.sln
   
   # Test verification
   dotnet test Rogue.Tests --collect:"XPlat Code Coverage"
   
   # Application startup test
   dotnet run --project Rogue.API &
   sleep 10
   curl https://localhost:44365/api/health
   
   # Kill application
   pkill -f "dotnet.*Rogue.API"
   ```

2. **Phase-Specific Verification:**
   ```bash
   # Run phase-specific verification commands from master plan
   {PHASE_VERIFICATION_COMMANDS}
   ```

3. **Create Verification Report:**
   ```bash
   file_create C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\verification\phase-{PHASE}-verification-report.md
   ```

**Report Structure:**
- Executive Summary
- Tasks Completed (list all with ✅)
- Build Results (errors/warnings count)
- Test Coverage (percentage)
- MCP Verification Results (all queries/checks passed)
- Specialist Sign-Offs (all specialists listed)
- Performance Benchmarks (before/after if applicable)
- Rollback Procedure (detailed steps)

---

### Step 7: Create Pull Request

```bash
# Ensure all changes committed
git status
# Expected: nothing to commit, working tree clean

# Push final changes
git push origin {DEVELOPER}/phase-{PHASE}-{DESCRIPTION}
```

**Create PR on GitHub:**
- Title: `Phase {PHASE}: {PHASE_NAME}`
- Description: Include verification report summary
- Assign: {OTHER_DEVELOPER} as reviewer (for cross-verification)
- Labels: `phase-{PHASE}`, `{DEVELOPER}`, `migration`
- Link: Verification report file
- Link: Rollback procedure file

**PR Checklist Template:**
```markdown
## Phase {PHASE} Completion Checklist

- [ ] All tasks from master plan completed
- [ ] Build succeeds (0 errors, <10 warnings)
- [ ] Tests pass (100% for new code)
- [ ] MCP verification complete
- [ ] All specialists signed off
- [ ] Verification report created
- [ ] Rollback procedure documented
- [ ] Performance targets met
- [ ] No merge conflicts with dev

## Verification Report
[Link to report file]

## Rollback Procedure
[Link to rollback file]

## Specialist Sign-Offs
- ✅ {SPECIALIST_1}: {TASK_1}
- ✅ {SPECIALIST_2}: {TASK_2}
- ✅ {SPECIALIST_3}: {TASK_3}
- ✅ {SPECIALIST_4}: {VERIFICATION_1}
- ✅ {SPECIALIST_5}: {VERIFICATION_2}
```

---

### Step 8: Cross-Developer Review (High-Risk Phases Only)

**If Phase {PHASE} is HIGH-RISK:**

```yaml
Reviewer: {OTHER_DEVELOPER}
Review Specialists:
  - {REVIEW_SPECIALIST_1}
  - {REVIEW_SPECIALIST_2}

Review Process:
  1. {OTHER_DEVELOPER} reads verification report
  2. {OTHER_DEVELOPER} reviews code changes
  3. {REVIEW_SPECIALIST_1} verifies technical correctness
  4. {REVIEW_SPECIALIST_2} verifies skill compliance
  5. {OTHER_DEVELOPER} runs verification commands
  6. {OTHER_DEVELOPER} approves or requests changes
```

---

### Step 9: Merge to Dev

**After PR approved:**

```bash
# Merge PR via GitHub interface (squash and merge)
# Delete feature branch after merge
git checkout dev
git pull origin dev
git branch -d {DEVELOPER}/phase-{PHASE}-{DESCRIPTION}
```

---

## ROLLBACK PROCEDURE

**If Phase {PHASE} needs rollback:**

```bash
# Option 1: Revert PR merge
git revert -m 1 {MERGE_COMMIT_SHA}
git push origin dev

# Option 2: Restore from backup (database changes)
# See phase-specific rollback procedure in verification report

# Option 3: Cherry-pick good commits (partial rollback)
git checkout dev
git revert {BAD_COMMIT_SHA}
git push origin dev
```

---

## SUCCESS CRITERIA

Phase {PHASE} is complete when:

✅ All tasks from master plan completed
✅ Build succeeds (0 errors, <10 warnings)
✅ Tests pass (100% new code covered, 60%+ overall)
✅ MCP verification complete (all database/file checks passed)
✅ All specialists signed off
✅ Verification report created and reviewed
✅ Rollback procedure documented and tested
✅ Performance targets met (from master plan)
✅ PR merged to dev
✅ Feature branch deleted

---

## ERROR HANDLING

**If specialist fails to load:**
1. Check error message
2. Find replacement specialist from different plugin
3. Document replacement in execution log
4. NEVER skip the task
5. If no replacement available → ASK USER for approval

**If build fails:**
1. Document exact error
2. Check if error is expected (new warnings from nullable types = OK)
3. Present options to user:
   - Fix error immediately
   - Rollback last change
   - Skip file (requires approval)
4. WAIT for user approval

**If tests fail:**
1. Document failing tests
2. Analyze root cause
3. Present options to user:
   - Fix tests
   - Update test expectations (if behavior changed intentionally)
   - Rollback changes
4. WAIT for user approval

**If MCP verification fails:**
1. Document exact query/check that failed
2. Verify MCP server is running
3. Present options to user:
   - Re-run verification
   - Manual verification
   - Rollback changes
4. WAIT for user approval

---

## NOTES TO CLAUDE CODE

- **Read master plan FIRST** before executing any tasks
- **Read skills BEFORE** writing any code
- **Use MCP tools** for all verification (never guess)
- **Deploy specialists in PARALLEL** when tasks are independent
- **Use sequential-thinking MCP** for complex decisions
- **Commit frequently** (after every subtask)
- **Document everything** (specialists, verification, rollback)
- **Ask user approval** if anything unexpected happens
- **NEVER skip verification** steps

---

**Ready to begin Phase {PHASE}? Type "BEGIN" to start execution.**
```

### **PROMPT END**

---

## EXAMPLE PROMPTS FOR EACH PHASE

### Developer A - Phase 1 Prompt

```markdown
# SOLOMANAGER .NET 6 MIGRATION - PHASE 1 (DEVELOPER A)

## CONTEXT

I am Developer A working on Phase 1 of the SoloManager .NET 6 migration.

**Master Plan:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md`

**My Phase:** Phase 1 - Foundation Cleanup + Testing
**Duration:** 20.8 business days
**Estimated Effort:** 166 hours
**Risk Level:** LOW-MEDIUM

**Dependencies:**
- ✅ Phase 0 complete (Performance Baseline)
- ⏳ Phase 2 blocked until Phase 1 completes

**Status:**
- ✅ Phase 1.0-1.1 COMPLETE (Database misspelling fixes)
- ✅ Phase 1.2 COMPLETE (Hangfire re-enablement)
- ✅ Phase 1.2.1 COMPLETE (Login async conversion)
- ✅ Phase 1.2.3 COMPLETE (Development environment startup)
- ⏳ Phase 1.3 NOT STARTED (System.Drawing replacement)
- ⏳ Phase 1.4 NOT STARTED (Bill.com integration fix)
- ⏳ Phase 1.5 NOT STARTED (Test infrastructure)
- ⏳ Phase 1.6 NOT STARTED (Internal code misspelling fix)
- ⏳ Phase 1.7 NOT STARTED (Comprehensive testing)

---

## EXECUTION PROTOCOL

### Step 1: Read Master Plan (MANDATORY)

```bash
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md
```

Focus on Phase 1.3-1.7 (remaining work).

---

### Step 2: Create Feature Branch

```bash
git checkout dev
git pull origin dev
git checkout -b developer-a/phase-1-system-drawing-replacement
git push -u origin developer-a/phase-1-system-drawing-replacement
```

---

### Step 3: Read Relevant Skills (MANDATORY)

```bash
# Read System.Drawing replacement skill
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md

# Read testing infrastructure skill
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md

# Read API resilience skill (for Bill.com work)
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\api-integration-resilience\README.md
```

---

### Step 4: Load Specialists (PARALLEL EXECUTION)

```yaml
Phase 1.3 - System.Drawing Replacement:
  Primary Specialists:
    - error-debugging:debugger (analyze current usage)
    - backend-architect (design SkiaSharp replacement)
    - dotnet-performance-profiler (benchmark performance)
  
  Verification Specialists:
    - integration-testing-specialist (test PDF generation)
    - api-documentation-specialist (document changes)

Phase 1.4 - Bill.com Integration:
  Primary Specialists:
    - billcom-integration-specialist (diagnose API failures)
    - api-resilience-specialist (implement Polly policies)
    - backend-architect (refactor HttpClient usage)
  
  Verification Specialists:
    - api-endpoint-testing-specialist (test API calls)
    - dotnet-security-scanner (verify credential encryption)

Phase 1.5 - Test Infrastructure:
  Primary Specialists:
    - dotnet-testing-specialist (setup xUnit framework)
    - integration-testing-specialist (create test base class)
  
  Verification Specialists:
    - performance-testing-specialist (verify test execution speed)

Execution Strategy:
  - Phases 1.3, 1.4, 1.5 can execute in PARALLEL (different code areas)
  - Use 3-5 specialists per phase
  - Sequential-thinking MCP for architectural decisions
```

Load specialists:

```bash
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\error-debugging-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-performance-profiler.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\billcom-integration-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-resilience-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-endpoint-testing-specialist.md
```

---

### Step 5: Execute Phase 1.3 - System.Drawing Replacement

#### Task 1.3.1: Audit System.Drawing Usage

**Responsible Specialist:** error-debugging:debugger

**MCP Tools Required:** filesystem

**Execution Steps:**

1. **Pre-Flight Verification:**
   ```bash
   # Search for System.Drawing usage
   filesystem.search_files("C:\\Users\\Stephen Baltazar\\Apps\\Solomanager-dev-master\\Rogue.API", "*.cs")
   ```

2. **Specialist Analysis:**
   - error-debugging:debugger uses grep to find all System.Drawing references
   - Uses sequential-thinking MCP to analyze replacement strategy
   - Creates comprehensive audit document

3. **Expected Findings:**
   - 15 occurrences in 2 files (BillsController, PurchaseOrderController)
   - Invoice PDF generation logic
   - Image manipulation for reports

4. **Create Audit Document:**
   ```bash
   file_create C:\\Users\\Stephen Baltazar\\Apps\\Solomanager-dev-master\\docs\\plans\\active\\SYSTEM_DRAWING_AUDIT.md
   ```

5. **Commit Changes:**
   ```bash
   git add docs/plans/active/SYSTEM_DRAWING_AUDIT.md
   git commit -m "Phase 1.3.1: System.Drawing audit complete - 15 occurrences found"
   git push origin developer-a/phase-1-system-drawing-replacement
   ```

**Verification Checklist:**
- [ ] Audit document created
- [ ] All 15 occurrences documented
- [ ] Replacement strategy recommended (SkiaSharp)
- [ ] Specialist sign-off documented

---

[Continue with remaining tasks following same pattern...]

---

**Ready to begin Phase 1? Type "BEGIN" to start execution.**
```

---

### Developer B - Phase 2 Prompt

```markdown
# SOLOMANAGER .NET 6 MIGRATION - PHASE 2 (DEVELOPER B)

## CONTEXT

I am Developer B working on Phase 2 of the SoloManager .NET 6 migration.

**Master Plan:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md`

**My Phase:** Phase 2 - .NET 6 Pattern Modernization
**Duration:** 6-8 business days
**Estimated Effort:** 69.5 hours
**Risk Level:** MEDIUM

**Dependencies:**
- ✅ Phase 1 complete (Foundation cleanup)
- ⏳ Phase 3 blocked until Phase 2 completes

---

## EXECUTION PROTOCOL

### Step 1: Read Master Plan (MANDATORY)

```bash
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md
```

Focus on Phase 2.1-2.5 (all tasks).

---

### Step 2: Create Feature Branch

```bash
git checkout dev
git pull origin dev
git checkout -b developer-b/phase-2-modernization
git push -u origin developer-b/phase-2-modernization
```

---

### Step 3: Read Relevant Skills (MANDATORY)

```bash
# Read .NET 6 patterns skill
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md

# Read testing skill (for nullable reference types)
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md
```

---

### Step 4: Load Specialists (PARALLEL EXECUTION)

```yaml
Phase 2.1 - GlobalUsings:
  Primary Specialists:
    - dotnet-core-specialist (analyze common usings)
    - code-reviewer (remove redundant usings)

Phase 2.2 - File-Scoped Namespaces:
  Primary Specialists:
    - dotnet-core-specialist (convert namespaces)
    - code-reviewer (verify conversions)

Phase 2.3 - IOptions Pattern:
  Primary Specialists:
    - dotnet-core-specialist (create options classes)
    - backend-architect (design configuration strategy)

Phase 2.4 - Structured Logging:
  Primary Specialists:
    - dotnet-core-specialist (implement structured logging)

Phase 2.5 - Nullable Reference Types (LAST):
  Primary Specialists:
    - dotnet-core-specialist (enable nullable)
    - code-reviewer (fix warnings)
    - backend-architect (strategy for 2000+ warnings)

Execution Strategy:
  - Phases 2.1-2.4 execute SEQUENTIALLY (cascading changes)
  - Phase 2.5 executes LAST (prevents warning overload)
  - Use 2-3 specialists per phase
```

Load specialists:

```bash
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-core-specialist.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\code-reviewer.md
file_read C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md
```

---

[Continue with task execution following same pattern as Developer A...]

---

**Ready to begin Phase 2? Type "BEGIN" to start execution.**
```

---

## COORDINATION PROTOCOL

### Daily Sync (15 minutes)

**Developer A and Developer B should sync daily:**

1. **What did I complete yesterday?**
2. **What am I working on today?**
3. **Any blockers or conflicts?**

**Use GitHub Issues for async coordination:**
- Create issue: "Developer A working on InvoiceRepo.cs (Phase 1)"
- Assign to self
- Close when complete

### Merge Conflict Prevention

**Before starting work on a file:**

1. Check GitHub Issues - Is anyone else working on this file?
2. If yes → Coordinate timing or split work differently
3. If no → Create issue to claim the file

**High-conflict files (avoid simultaneous edits):**
- `Rogue.API/Program.cs` (both developers may need to update)
- `Rogue.Common/DBModels/*.cs` (entity models)
- `Rogue.API/Controllers/*.cs` (if both working on same controller)

### Integration Testing (Weekly)

**Every Friday, merge both developers' work to `dev`:**

1. Developer A merges phase branch → dev
2. Developer B merges phase branch → dev
3. Run full integration test suite
4. Fix any merge conflicts or integration issues
5. Document integration test results

---

## QUESTIONS OR SUGGESTIONS?

**Before starting, please confirm:**

1. **Branch Strategy**: Do you want to use the proposed branch structure? Any modifications?

2. **Verification Layers**: Are all 5 verification layers acceptable? Do you want to add GitHub PR review (Layer 4)?

3. **Specialist Usage**: Do you want to use multiple specialists per task, or simplify to 1-2 specialists?

4. **Skills Integration**: Should Claude Code read skills BEFORE every task, or just at phase start?

5. **MCP Tool Usage**: Are the MSSQL, Telerik, and Filesystem MCP servers set up and running?

6. **Cross-Developer Review**: Do you want Developer B to review Developer A's high-risk phases (Phase 3, Phase 7)?

7. **Timeline**: Are you aiming for fastest completion (parallel execution), or safer approach (sequential execution)?

8. **Phase 9 (Optional)**: Should Developer A start Phase 9 (Service Layer) after Phase 1, or defer until Phases 1-8 complete?

**Please let me know your preferences, and I'll customize the prompts accordingly!**

---

**Document Status:** ✅ READY FOR REVIEW
**Last Updated:** 2025-01-20
**Version:** 1.0
