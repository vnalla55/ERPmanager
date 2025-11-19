# PHASE-SPECIFIC CLAUDE CODE PROMPTS

**Version:** 1.0  
**Created:** 2025-01-20  
**Purpose:** Ready-to-use prompts for each phase with correct specialists and skills

---

## 📋 QUICK REFERENCE

| Phase | Developer | Duration | Status | Prompt Section |
|-------|-----------|----------|--------|----------------|
| 1 | A | 20.8 days | 44% complete | [Phase 1](#phase-1-prompt) |
| 2 | B | 6-8 days | Not started | [Phase 2](#phase-2-prompt) |
| 3 | A | 6-8 days | Not started | [Phase 3](#phase-3-prompt) |
| 4 | B | 6.6 days | Not started | [Phase 4](#phase-4-prompt) |
| 5 | A | 5-7 days | Not started | [Phase 5](#phase-5-prompt) |
| 6 | B | 6-8 days | Not started | [Phase 6](#phase-6-prompt) |
| 7 | A | 9-11 days | Prerequisites met | [Phase 7](#phase-7-prompt) |
| **9** | **PLANNER** | **TBD** | **Planning needed** | [Phase 9](#phase-9-planning-prompt) |

---

## 🎯 PHASE 1 PROMPT

**Copy this entire section into Claude Code**

````markdown
# PHASE 1: FOUNDATION CLEANUP - REMAINING WORK

## CONTEXT
**Phase:** 1 (Foundation Cleanup + Testing)  
**Developer:** Developer A  
**Status:** 44% COMPLETE  
**Remaining:** 107.5 hours (1.3-1.7)

## SKILLS TO READ (5)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\api-integration-resilience\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\authentication-authorization\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\advanced-testing-patterns\README.md"
```

## SPECIALISTS (8)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\error-debugging-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\billcom-integration-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-resilience-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-performance-profiler.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-endpoint-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-a/phase-1-remaining-work
```

## MILESTONES
1. **System.Drawing Replacement** (11-12h)
2. **Bill.com Integration Fix** (53h)
3. **Test Infrastructure** (8h)
4. **Comprehensive Testing** (7h)

## VERIFICATION
- Build: 0 errors
- Tests: 100% pass
- PDF generation works (SkiaSharp)
- Bill.com API returns 200 OK
- Test coverage ≥60%

---

**READY TO BEGIN? Type: BEGIN PHASE 1**
````

---

## 🎯 PHASE 2 PROMPT

````markdown
# PHASE 2: .NET 6 PATTERN MODERNIZATION

## CONTEXT
**Phase:** 2 (.NET 6 Patterns)  
**Developer:** Developer B  
**Status:** NOT STARTED  
**Effort:** 69.5 hours

## SKILLS TO READ (3)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\efcore-optimization\README.md"
```

## SPECIALISTS (6)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-core-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-async-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\efcore-migration-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\comprehensive-review:code-reviewer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-b/phase-2-modernization
```

## MILESTONES
1. **GlobalUsings + File-Scoped Namespaces** (16h)
2. **IOptions Pattern + Structured Logging** (24h)
3. **Nullable Reference Types** (29.5h) ⚠️ LAST

## VERIFICATION
- Build: 0 errors
- Nullable warnings: <100
- IConfiguration usage: <5 instances
- All controllers use file-scoped namespaces

---

**READY TO BEGIN? Type: BEGIN PHASE 2**
````

---

## 🎯 PHASE 3 PROMPT

````markdown
# PHASE 3: DATABASE SCHEMA STANDARDIZATION

## CONTEXT
**Phase:** 3 (Database Schema)  
**Developer:** Developer A  
**Status:** NOT STARTED  
**Effort:** 53 hours  
**Risk:** ⚠️ HIGH

## SKILLS TO READ (3)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\sql-server-indexing\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\efcore-optimization\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
```

## SPECIALISTS (8)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\database-design:sql-pro.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\database-migrations:database-admin.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\sql-server-optimizer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\efcore-migration-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\sql-execution-plan-analyzer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\construction-domain-expert.md"
```

## BRANCH
```bash
git checkout -b developer-a/phase-3-database-schema
```

## MILESTONES
1. **Zero-Downtime Strategy** (6h)
2. **Table Renames** (24h) - 7 tables
3. **FK Index Optimization** (20h) - 50-60 indexes

## VERIFICATION
- Database backup created
- All 7 tables renamed
- All 50-60 FK indexes created
- Query performance: 2.5s → <500ms (5-10x)
- Zero data loss

⚠️ **CRITICAL: Requires cross-developer review (Developer B)**

---

**READY TO BEGIN? Type: BEGIN PHASE 3**
````

---

## 🎯 PHASE 4 PROMPT

````markdown
# PHASE 4: API STANDARDIZATION

## CONTEXT
**Phase:** 4 (API Standards)  
**Developer:** Developer B  
**Status:** NOT STARTED  
**Effort:** 53 hours

## SKILLS TO READ (3)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\api-integration-resilience\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
```

## SPECIALISTS (8)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\aspnet-mvc-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-documentation-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-endpoint-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\comprehensive-review:code-reviewer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\api-security-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-b/phase-4-api-standards
```

## MILESTONES
1. **API Versioning** (13h) - v7.1.0 packages
2. **MVC Client Updates** (15h) ⚠️ CRITICAL
3. **Endpoint Consolidation** (16h)
4. **Swagger Documentation** (9h)

## VERIFICATION
- All API endpoints versioned (/api/v1/...)
- MVC client includes X-API-Version headers
- Swagger UI displays v1
- 0 API 400 errors

⚠️ **CRITICAL: MVC client must include version headers or API calls break**

---

**READY TO BEGIN? Type: BEGIN PHASE 4**
````

---

## 🎯 PHASE 5 PROMPT

````markdown
# PHASE 5: DEPENDENCY UPDATES

## CONTEXT
**Phase:** 5 (Dependencies)  
**Developer:** Developer A  
**Status:** NOT STARTED  
**Effort:** 26-38 hours

## SKILLS TO READ (2)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
```

## SPECIALISTS (6)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\full-stack-orchestration:deployment-engineer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-security-scanner.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\document-management-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-a/phase-5-dependencies
```

## MILESTONES
1. **Package Audit** (4h)
2. **Low-Risk Updates** (5h)
3. **iTextSharp Migration** (14-26h) ⚠️ Licensing decision
4. **Security Updates** (3h)

## VERIFICATION
- 0 vulnerable packages
- 0 outdated packages
- All PDFs generate correctly
- EF Core 6.0.35 installed

---

**READY TO BEGIN? Type: BEGIN PHASE 5**
````

---

## 🎯 PHASE 6 PROMPT

````markdown
# PHASE 6: COM MODERNIZATION

## CONTEXT
**Phase:** 6 (COM Refactor)  
**Developer:** Developer B  
**Status:** NOT STARTED  
**Effort:** 31 hours

## SKILLS TO READ (2)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
```

## SPECIALISTS (7)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\error-debugging-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\comprehensive-review:architect-review.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\backend-architect.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\document-management-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\financial-reporting-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-b/phase-6-com-refactor
```

## MILESTONES
1. **COM Inventory** (6h)
2. **Office Automation Replacement** (20h) - EPPlus
3. **Cross-Platform Compatibility** (5h)

## VERIFICATION
- 0 COM references
- 0 Microsoft.Office.Interop usage
- Excel exports work (EPPlus)
- Cross-platform compatible

---

**READY TO BEGIN? Type: BEGIN PHASE 6**
````

---

## 🎯 PHASE 7 PROMPT

````markdown
# PHASE 7: PERFORMANCE OPTIMIZATION

## CONTEXT
**Phase:** 7 (Performance)  
**Developer:** Developer A  
**Status:** PREREQUISITES MET (EF Core fix complete)  
**Effort:** 71.5 hours  
**Risk:** LOW

## SKILLS TO READ (5)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\dotnet-performance-patterns\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\efcore-optimization\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\sql-server-indexing\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\telerik-ui-optimization\README.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\testing-strategies\README.md"
```

## SPECIALISTS (8)
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\full-stack-orchestration:performance-engineer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-performance-profiler.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\efcore-migration-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\sql-server-optimizer.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\dotnet-async-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\telerik-ui-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\performance-testing-specialist.md"
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\integration-testing-specialist.md"
```

## BRANCH
```bash
git checkout -b developer-a/phase-7-performance
```

## MILESTONES
1. **EF Core Compiled Model** (6.5h) ✅ Prerequisites met
2. **N+1 Query Fixes** (27h)
3. **Async/Await Refactoring** (12h)
4. **Database Query Optimization** (11h)
5. **Telerik Grid Optimization** (15h) - Minimal scope

## VERIFICATION
- Startup time: 20-40% improvement
- Query performance: 2.5s → 250-500ms (5-10x)
- Grid load time: 8-10s → <1s (8-10x)
- 0 blocking calls (.Result, .Wait())

✅ **EF Core Issue RESOLVED**: `List<long>` and `List<string>` ignore fix applied

---

**READY TO BEGIN? Type: BEGIN PHASE 7**
````

---

## 🎯 PHASE 9 PLANNING PROMPT

**⚠️ SPECIAL: Uses Planner Specialist to Design Execution Strategy**

````markdown
# PHASE 9: SERVICE LAYER REFACTORING - PLANNING

## CONTEXT
**Phase:** 9 (Service Layer - OPTIONAL)  
**Planner:** Use project-dependency-specialist  
**Status:** REQUIRES APPROVAL + PLANNING  
**Effort:** 252 hours (if approved)  
**Cost:** $37,800-$63,000

## OBJECTIVE
Use the **planner specialist** to design the optimal execution strategy for Phase 9.

## PLANNER SPECIALIST
```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\project-dependency-specialist.md"
```

## PLANNING TASKS

### Task 1: Analyze Master Plan Phase 9
**Planner Actions:**
1. Read master plan Phase 9 section
2. Identify all 15 tasks across 9.1-9.6
3. Map task dependencies
4. Identify parallel execution opportunities
5. Calculate critical path

```bash
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\plans\active\DOTNET6_COMPLETION_MASTER_PLAN.md"
```

### Task 2: Specialist Assignment Matrix
**Planner Creates:**
- Which specialists for which tasks (up to 8 parallel)
- Specialist load balancing (avoid overload)
- Fallback specialists if primary unavailable

### Task 3: Execution Timeline
**Planner Calculates:**
- Sequential timeline: X days
- Parallel timeline: Y days (with 2 developers)
- Critical path milestones
- Risk mitigation points

### Task 4: Skill Mapping
**Planner Identifies:**
- Which skills needed for each milestone
- Skill read order (dependencies)
- Skill compliance verification points

### Task 5: Verification Strategy
**Planner Designs:**
- Milestone verification checklists
- MCP tool usage per milestone
- Test coverage targets per phase section
- Performance benchmarking plan

### Task 6: Execution Recommendations
**Planner Provides:**
- Option 1: Sequential execution (after Phase 8)
- Option 2: Parallel execution (after Phase 1.3)
- Option 3: Defer to future sprint
- Option 4: Skip entirely

**Recommendation with ROI analysis**

## OUTPUT
Create comprehensive execution plan document:
```
docs/plans/active/PHASE_9_EXECUTION_PLAN.md
```

**Contents:**
- Executive Summary
- Task Dependency Graph
- Specialist Assignment Matrix (8 parallel max)
- Execution Timeline (sequential vs parallel)
- Skill Requirements per Milestone
- Verification Strategy
- Risk Assessment
- Cost/Benefit Analysis
- Recommendation (with justification)

---

**READY TO BEGIN PLANNING? Type: BEGIN PHASE 9 PLANNING**
````

---

## 📝 USAGE INSTRUCTIONS

### How to Use These Prompts

**Step 1: Choose Your Phase**
- Developer A: Use Phase 1, 3, 5, or 7 prompts
- Developer B: Use Phase 2, 4, or 6 prompts

**Step 2: Copy Entire Prompt**
- Copy the full prompt for your phase
- Paste into Claude Code

**Step 3: Execute**
- Claude Code will:
  1. Read master plan
  2. Load all skills (automatically)
  3. Load all specialists (automatically)
  4. Create feature branch
  5. Execute milestones
  6. Generate verification reports
  7. Create PR

**Step 4: Monitor Progress**
- Check GitHub issues for checklist updates
- Review execution logs in `docs/verification/`
- Track metrics in verification reports

---

## 🔧 CUSTOMIZATION GUIDE

### Adding More Specialists

If you want to add a 9th or 10th specialist:

```yaml
# Find available specialists
filesystem.list_directory("C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents")

# Add to specialist list
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\{NEW_SPECIALIST}.md"
```

### Changing Skills

If you want to use different skills:

```yaml
# See available skills
filesystem.list_directory("C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills")

# Add skill to read list
file_read "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\skills\{SKILL_NAME}\README.md"
```

### Adjusting Milestones

To change milestone groupings:

1. Review master plan task list
2. Group related tasks into logical milestones
3. Update milestone sections in prompt
4. Ensure verification at each milestone boundary

---

## ✅ SUCCESS CHECKLIST

**Before Starting Any Phase:**
- [ ] Master plan read and understood
- [ ] All skills read (5-10 per phase)
- [ ] All specialists loaded (up to 8)
- [ ] Feature branch created
- [ ] GitHub issue created with checklist
- [ ] Execution log template prepared

**During Phase Execution:**
- [ ] Commit at every milestone completion
- [ ] Update GitHub issue checklist
- [ ] Document specialist actions in execution log
- [ ] Run verification at milestone boundaries
- [ ] Push changes to remote regularly

**After Phase Completion:**
- [ ] Full build & test suite passes
- [ ] Application starts successfully
- [ ] Phase-specific verification passes
- [ ] Verification report created
- [ ] Rollback procedure documented
- [ ] PR created with all documentation
- [ ] Cross-developer review (if high-risk)
- [ ] PR merged to dev
- [ ] Feature branch deleted

---

**Document Status:** ✅ READY TO USE  
**Last Updated:** 2025-01-20  
**Version:** 1.0
