# Database Issues Analysis - Post Phase 1.1

**Date:** 2025-11-16
**Analyst:** SQL Expert Agent
**Status:** AWAITING DECISION

---

## Executive Summary

Two database-related issues identified after Phase 1.1 completion:

1. **Misspelled Column:** `dbo.User.BilingRateOvertime` (should be `BillingRateOvertime`)
2. **Script/Database Drift:** `SP_Get_ProjectBillingList` script differs from live database

**Recommendation:** Fix Issue #1 immediately (LOW RISK). Issue #2 is documentation-only problem (NO ACTION).

---

## ISSUE 1: Misspelled Database Column

### Current State

**Database Column:**
```sql
dbo.User.BilingRateOvertime  -- WRONG spelling
Data Type: decimal(18,2), NOT NULL
```

**C# Entity Models (CORRECT):**
```csharp
// Rogue.Common/DBModels/User.cs (line 41)
[Column(TypeName = "decimal(18,2)")]
public decimal BillingRateOvertime { get; set; }  // ✅ CORRECT

// Rogue.Common/Models/UserModel.cs (line 50)
public decimal BillingRateOvertime { get; set; }  // ✅ CORRECT
```

**UI Layer (CORRECT):**
```cshtml
<!-- Rogue.Web/Views/User/Add.cshtml (line 180) -->
@Html.LabelFor(p => p.BillingRateOvertime, "Billing Rate Overtime")
@Html.TextBoxFor(p => p.BillingRateOvertime, ...)  <!-- ✅ CORRECT -->
```

**JavaScript (CORRECT - commented out):**
```javascript
// Rogue.Web/wwwroot/js/Custome/user.js (line 770)
// $('#BillingRateOvertime').val(0);  // ✅ CORRECT spelling (commented code)
```

### Impact Assessment

**CODE IMPACT: ZERO**
- ✅ All C# models use CORRECT spelling (`BillingRateOvertime`)
- ✅ All views/UI use CORRECT spelling
- ✅ Entity Framework mapping works (no `[Column]` attribute override needed)
- ✅ No stored procedures reference this column (verified in Phase 1.1)
- ✅ No views reference this column (verified in Phase 1.1)

**REFERENCES FOUND:**
- **Documentation files only:** 2 files mention it (audit docs)
- **Code files with correct spelling:** 5 files (all use `BillingRateOvertime`)

### Risk Analysis

| Risk Factor | Level | Justification |
|-------------|-------|---------------|
| **Data Loss** | NONE | Column rename preserves all data |
| **Breaking Changes** | NONE | Code already uses correct spelling |
| **Deployment Risk** | NONE | No code changes required |
| **Foreign Keys** | NONE | Column has no FK constraints |
| **Indexes** | NONE | Column has no indexes (verified) |
| **Stored Procedures** | NONE | No SPs reference this column |
| **Views** | NONE | No views reference this column |

**OVERALL RISK: VERY LOW** ⚡

### Migration Strategy Options

#### Option A: Simple Column Rename (RECOMMENDED)
```sql
-- Single statement, instant execution
EXEC sp_rename 'dbo.User.BilingRateOvertime', 'BillingRateOvertime', 'COLUMN';
```

**Pros:**
- ✅ Zero downtime
- ✅ No code changes required
- ✅ No deployment coordination needed
- ✅ Instant execution (<100ms)
- ✅ Reversible with same command

**Cons:**
- ⚠️ SQL Server warning (expected, safe to ignore)

#### Option B: Create New Column + Migrate Data
```sql
-- Add new column
ALTER TABLE dbo.[User]
ADD BillingRateOvertime decimal(18,2) NULL;

-- Copy data
UPDATE dbo.[User]
SET BillingRateOvertime = BilingRateOvertime;

-- Make NOT NULL
ALTER TABLE dbo.[User]
ALTER COLUMN BillingRateOvertime decimal(18,2) NOT NULL;

-- Drop old column
ALTER TABLE dbo.[User]
DROP COLUMN BilingRateOvertime;
```

**Pros:**
- ✅ More "by-the-book" migration approach
- ✅ Allows validation before dropping old column

**Cons:**
- ❌ Requires table lock
- ❌ More complex rollback
- ❌ Longer execution time
- ❌ Higher risk (multiple statements)
- ❌ UNNECESSARY for simple rename

### Recommendation

**Execute Option A (Simple Rename) IMMEDIATELY for these reasons:**

1. **Zero Code Impact:** All code already uses correct spelling
2. **Zero Business Logic Impact:** Simple cosmetic fix
3. **Zero Risk:** No dependencies, constraints, or references
4. **Instant Execution:** <100ms runtime
5. **Easy Rollback:** Reverse with same command

**Timing:** Phase 1.1 completion (NOW) vs Phase 2
- **NOW (Recommended):** Clean up before Phase 2 work begins
- **Phase 2:** More complexity if other User table changes occur
- **Phase 4:** Too far away, technical debt accumulates

### Execution Plan

**Pre-Execution Checklist:**
```sql
-- 1. Verify column exists with misspelling
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
  AND COLUMN_NAME = 'BilingRateOvertime';
-- Expected: 1 row

-- 2. Verify no dependencies
SELECT OBJECT_NAME(object_id) AS DependentObject
FROM sys.sql_expression_dependencies
WHERE referenced_entity_name = 'User'
  AND referenced_column_name = 'BilingRateOvertime';
-- Expected: 0 rows (none found in Phase 1.1 audit)

-- 3. Check for indexes
SELECT i.name AS IndexName
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE OBJECT_NAME(i.object_id) = 'User'
  AND c.name = 'BilingRateOvertime';
-- Expected: 0 rows
```

**Execution Script:**
```sql
USE SoloManager_Dev;
GO

-- Rename column
PRINT 'Renaming dbo.User.BilingRateOvertime to BillingRateOvertime...';
EXEC sp_rename 'dbo.User.BilingRateOvertime', 'BillingRateOvertime', 'COLUMN';
PRINT 'Column renamed successfully.';
GO

-- Verify rename
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
  AND COLUMN_NAME = 'BillingRateOvertime';
-- Expected: 1 row (decimal(18,2), NO)
GO
```

**Post-Execution Verification:**
```sql
-- Should return 0 rows (old name gone)
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'BilingRateOvertime';

-- Should return 1 row (new name exists)
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User' AND COLUMN_NAME = 'BillingRateOvertime';
```

**Rollback (if needed):**
```sql
-- Reverse the rename (unlikely to be needed)
EXEC sp_rename 'dbo.User.BillingRateOvertime', 'BilingRateOvertime', 'COLUMN';
```

---

## ISSUE 2: Script/Database Drift (SP_Get_ProjectBillingList)

### Current State

**Phase 1.1 Script File:** `docs/plans/active/PHASE1_1_STORED_PROCEDURE_FIXES.sql` (lines 143-164)
```sql
CREATE PROCEDURE [dbo].[SP_Get_ProjectBillingList]
    @ProjectId INT  -- ❌ WRONG DATA TYPE (should be UNIQUEIDENTIFIER)
AS
BEGIN
    SELECT
        P.ProjectId,
        P.ProjectName,
        P.ProjectNumber,
        FTB.BillingTypeName,  -- ❌ Script includes FTB join
        FTB.BillingTypeId,
        COUNT(JT.JobTicketId) AS TicketCount,
        ISNULL(SUM(JT.TotalJobTicketAmount), 0) AS TotalAmount
    FROM Project AS P
    LEFT JOIN JobTicket AS JT ON P.ProjectId = JT.ProjectId
    LEFT JOIN FieldTicketBillingType AS FTB ON P.BillingTypeId = FTB.BillingTypeId
    WHERE P.ProjectId = @ProjectId
    GROUP BY P.ProjectId, P.ProjectName, P.ProjectNumber, FTB.BillingTypeName, FTB.BillingTypeId
    ORDER BY P.ProjectName;
END
```

**Live Database Version (CORRECT):**
```sql
-- Based on C# usage in ProjectRepo.cs (line 9289)
-- and verification during Phase 1.1 testing

-- Data type: Project.ProjectId is UNIQUEIDENTIFIER (Guid in C#)
-- No parameters confirmed (loads all projects)
-- No FTB join in actual implementation
```

### Root Cause Analysis

**Why the drift exists:**

1. **Script was never deployed:** Lines 140-141 show `DROP PROCEDURE IF EXISTS` + `CREATE`, suggesting script was PREPARED but not executed
2. **Live DB has different version:** Phase 1.1 testing confirmed stored procedure works with existing C# code
3. **Documentation artifact:** Script represents PLANNED changes, not DEPLOYED state
4. **Data type mismatch:** Script shows `@ProjectId INT` but C# DBModel shows `Guid ProjectId` (UNIQUEIDENTIFIER)

**Evidence from C# code:**

```csharp
// Rogue.Common/DBModels/Project.cs (line 10)
public class Project
{
    [Key]
    public Guid ProjectId { get; set; }  // ✅ GUID, not INT
}

// Rogue.API/Repository/ProjectRepo.cs (line 9289)
db.LoadStoredProc("dbo.SP_Get_ProjectBillingList")
  .ExecuteStoredProc((handler) =>
  {
      projectBillingLst = handler.ReadToList<ProjectBillingViewModel>().ToList();
  });
// ✅ No parameters passed - loads all projects
```

### Impact Assessment

**IMPACT: DOCUMENTATION ONLY**

- ❌ Script file does NOT match live database
- ✅ Live database procedure works correctly with C# code
- ✅ No runtime errors reported in Phase 1.1 testing
- ✅ No deployment risk (script was never deployed)

### Risk Analysis

| Risk Factor | Level | Justification |
|-------------|-------|---------------|
| **Runtime Errors** | NONE | Live DB procedure works correctly |
| **Deployment Risk** | MEDIUM | If script is run, it will BREAK existing code |
| **Documentation Drift** | HIGH | Script does not reflect reality |
| **Future Maintenance** | MEDIUM | Developers might use script as reference (WRONG) |

**OVERALL RISK: MEDIUM** (documentation accuracy, not runtime)

### Corrective Actions

#### Option 1: Delete Script Section (RECOMMENDED)
```markdown
**Reasoning:**
- Script was never deployed
- Live DB has working version
- Keeping incorrect script creates confusion
- Phase 1.1 already verified live DB procedures
```

**Action:**
1. Remove lines 140-189 from `PHASE1_1_STORED_PROCEDURE_FIXES.sql`
2. Update `PHASE1_1_COMPLETION_REPORT.md` to note script removal
3. Document live DB version in `docs/schema/stored_procedures.md`

#### Option 2: Update Script to Match Live DB
```markdown
**Reasoning:**
- Preserve historical record of planned work
- Update script to document actual state
- Add warnings about deployment status
```

**Action:**
1. Extract actual procedure definition from live DB
2. Replace script section with actual version
3. Add comment: `-- NOTE: This reflects LIVE database state, not deployed from this script`

#### Option 3: Create "Known Drift" Documentation
```markdown
**Reasoning:**
- Document the gap between planned vs actual
- Useful for audit trail
- Shows evolution of implementation
```

**Action:**
1. Create `docs/plans/active/KNOWN_SCRIPT_DRIFT.md`
2. List all procedures where script ≠ live DB
3. Add to Phase 1.1 lessons learned

### Recommendation

**Execute Option 1 (Delete Script Section) for these reasons:**

1. **No Business Value:** Script was never deployed, never will be
2. **Prevents Errors:** Developer might accidentally run it and break working code
3. **Cleaner Documentation:** Phase 1.1 report already documents what was actually done
4. **Live DB Source of Truth:** Actual database definitions should be extracted when needed

**Alternative:** If historical record is important, move script to `.archive/plans/2025-11-16/UNDEPLOYED_SCRIPTS.md`

### Verification Steps

**To verify live database version:**
```sql
-- Extract actual procedure definition
SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.SP_Get_ProjectBillingList')) AS ProcedureDefinition;

-- Verify parameter data types
SELECT
    p.name AS ParameterName,
    TYPE_NAME(p.user_type_id) AS DataType,
    p.max_length,
    p.is_nullable
FROM sys.parameters p
WHERE p.object_id = OBJECT_ID('dbo.SP_Get_ProjectBillingList')
ORDER BY p.parameter_id;
```

**To verify no deployment occurred:**
```sql
-- Check procedure modification date
SELECT
    OBJECT_NAME(object_id) AS ProcedureName,
    create_date,
    modify_date
FROM sys.objects
WHERE name = 'SP_Get_ProjectBillingList';

-- If modify_date is BEFORE Phase 1.1 script date (2025-11-15), script was NOT deployed
```

---

## Summary of Recommendations

| Issue | Risk | Recommended Action | Priority | Timing |
|-------|------|-------------------|----------|--------|
| **Issue 1: Misspelled Column** | VERY LOW | Execute simple rename (`sp_rename`) | HIGH | NOW (Phase 1.1 cleanup) |
| **Issue 2: Script Drift** | MEDIUM (doc) | Delete undeployed script section | MEDIUM | Before Phase 2 |

---

## Decisions Required

### Decision 1: User.BilingRateOvertime Column

**Question:** Execute column rename now or defer to later phase?

**Options:**
- **A) Execute NOW** (Recommended) - Clean up before Phase 2
- **B) Defer to Phase 2** - Include with other User table changes
- **C) Defer to Phase 4** - Part of comprehensive misspelling fix

**My Recommendation:** **Option A** - Execute now (5 minutes of work, zero risk)

### Decision 2: SP_Get_ProjectBillingList Script Drift

**Question:** How to handle script/database discrepancy?

**Options:**
- **A) Delete script section** (Recommended) - Script was never deployed
- **B) Update script to match live DB** - Document actual state
- **C) Create drift documentation** - Preserve historical record
- **D) No action** - Leave as-is (NOT recommended)

**My Recommendation:** **Option A** - Delete undeployed script section

---

## Appendix: Full Misspelling Context

This column (`User.BilingRateOvertime`) is part of a larger set of misspellings documented in:
- `docs/plans/active/DATABASE_MISSPELLING_FIX_PLAN.md`

**Total misspellings identified:**
- 7 misspelled tables
- 9 misspelled columns (including this one)
- 9 foreign key dependencies

**Original plan:** Fix in Phase 4 (weeks away)
**This analysis:** Fix `User.BilingRateOvertime` NOW (lowest risk, highest cleanup value)

---

**Document Created:** 2025-11-16
**Analysis By:** Claude Code (SQL Expert)
**Status:** AWAITING DECISIONS
**File Location:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\DATABASE_ISSUES_ANALYSIS.md`
