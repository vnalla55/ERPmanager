# QuickBooks Billing Stored Procedures - Ambiguous Column Analysis & Fix

**Date:** 2025-11-15
**Database:** SoloManager_Dev (source: SoloManager_Prod)
**Analysis:** BillingTypeId ambiguous column errors after FieldTicketBilingType → FieldTicketBillingType rename

---

## Executive Summary

After renaming the misspelled table `FieldTicketBilingType` to `FieldTicketBillingType` and column `BilingTypeId` to `BillingTypeId`, three billing stored procedures now have **ambiguous column reference errors**. This occurs because multiple tables in the JOIN clauses contain a `BillingTypeId` column:

1. **FieldTicketBillingType.BillingTypeId** (lookup table - formerly BilingTypeId)
2. **JobTicket.BillingTypeId** (transaction table - FK reference)
3. **JobTicketInvoice.BillingTypeId** (invoice table - FK reference)

The current procedures use unqualified column names like `BillingTypeId=BilingTypeId` which SQL Server cannot resolve due to ambiguity.

---

## Affected Stored Procedures

| Procedure Name | Business Purpose | Lines of Code | Complexity |
|----------------|------------------|---------------|------------|
| **SP_Get_ChangeOrderBillingList** | Change Order billing summary for QuickBooks integration | ~450 | HIGH |
| **SP_Get_ProjectBillingList** | Project billing summary (current version with CTEs) | ~800 | VERY HIGH |
| **SP_Get_ProjectBillingList_NEW** | Project billing summary (legacy version) | ~500 | HIGH |

**Note:** Production database has `_NEW` suffix, not `_OLD` as documented.

---

## Root Cause Analysis

### Table Schema Context

**FieldTicketBillingType** (lookup table):
```sql
- BillingTypeId INT PRIMARY KEY  -- Lookup ID (1=T&M, 2=BID, 3=ChangeOrder, etc.)
- BillingTypeName VARCHAR(50)    -- 'T&M', 'Bid', 'ChangeOrder', etc.
```

**JobTicket** (transaction table):
```sql
- JobTicketId UNIQUEIDENTIFIER PRIMARY KEY
- BillingTypeId INT FOREIGN KEY  -- References FieldTicketBillingType.BillingTypeId
- ProjectId UNIQUEIDENTIFIER
- ChangeOrderRequestId UNIQUEIDENTIFIER
```

**JobTicketInvoiceDetail** (invoice table):
```sql
- JobTicketId UNIQUEIDENTIFIER
- BillingTypeId INT FOREIGN KEY  -- Copy of billing type from field ticket
```

### Ambiguous JOIN Pattern

**Current problematic code:**
```sql
FROM purchaseorder as po
    JOIN FieldTicketBillingType ON BillingTypeId=BilingTypeId  -- AMBIGUOUS!
    JOIN JobTicketEquipmentsDetail as jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket as jt ON jtmd.JobTicketId = jt.JobTicketId
```

**Problem:** Both `FieldTicketBillingType` and `JobTicket` have `BillingTypeId` columns. SQL Server doesn't know which table's column should be used on each side of the `=` operator.

---

## Detailed Procedure Analysis

### 1. SP_Get_ChangeOrderBillingList

**Purpose:** Generates billing summary for change orders (non-bid work) with costs and profit margins.

**Total ambiguous occurrences:** 31 instances

#### JOIN Analysis

| Line Pattern | Current Code | Correct Table | Fixed Code |
|--------------|--------------|---------------|------------|
| Equipment JOINs (6 instances) | `join FieldTicketBillingType on BillingTypeId=BilingTypeId` | Should join on `jt.BillingTypeId = FieldTicketBillingType.BillingTypeId` | `join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId` |
| Fleet JOINs (5 instances) | Same | Same | Same |
| Haul JOINs (5 instances) | Same | Same | Same |
| Service JOINs (5 instances) | Same | Same | Same |
| Material JOINs (5 instances) | Same | Same | Same |

#### WHERE Clause Analysis

| Line Pattern | Current Code | Correct Table | Fixed Code |
|--------------|--------------|---------------|------------|
| Billing type filter (5 instances) | `WHERE ... and BilingTypeName = 'ChangeOrder'` | `FieldTicketBillingType.BillingTypeName` | `WHERE ... and ftbt.BillingTypeName = 'ChangeOrder'` |

#### Left Join Analysis (Footer queries)

| Line Pattern | Current Code | Correct Table | Fixed Code |
|--------------|--------------|---------------|------------|
| currentProject LEFT JOIN | `LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId` | Already qualified correctly | `LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId` |
| tickets LEFT JOIN | Same | Same | Same |
| totalBilledOut LEFT JOIN | Same | Same | Same |
| payrollCost LEFT JOIN | Same | Same | Same |

**Key Insight:** The footer LEFT JOIN queries already use proper aliasing (`b.BilingTypeId`). The problem is in the subquery JOINs within the cost calculations.

---

### 2. SP_Get_ProjectBillingList

**Purpose:** Generates billing summary for standard bid projects with advanced quantity tracking via CTEs.

**Total ambiguous occurrences:** 36 instances (more complex due to CTE structure)

#### CTE Structure

This procedure uses **11 CTEs** to track quantities:
1. `JTEquipmentQty` - Job ticket equipment quantities
2. `BilledEquQty` - Billed equipment quantities
3. `JTFleetQty` - Job ticket fleet hours
4. `BilledFleetQty` - Billed fleet hours
5. `JTHaulQty` - Job ticket haul quantities
6. `BilledHaulQty` - Billed haul quantities
7. `JTMaterialQty` - Job ticket material quantities
8. `BilledMaterialQty` - Billed material quantities
9. `JTServiceQty` - Job ticket service quantities
10. `BilledServiceQty` - Billed service quantities
11. Main SELECT query

Each CTE has the same ambiguous JOIN pattern.

#### JOIN Analysis (Per CTE)

| CTE Name | Ambiguous Occurrences | Current Code | Fixed Code |
|----------|----------------------|--------------|------------|
| JTEquipmentQty | 1 | `JOIN FieldTicketBillingType ON BillingTypeId = BilingTypeId` | `JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId` |
| BilledEquQty | 1 | Same | Same |
| JTFleetQty | 1 | Same | Same |
| BilledFleetQty | 1 | Same | Same |
| JTHaulQty | 1 | Same | Same |
| BilledHaulQty | 1 | Same | Same |
| JTMaterialQty | 1 | Same | Same |
| BilledMaterialQty | 1 | Same | Same |
| JTServiceQty | 1 | Same | Same |
| BilledServiceQty | 1 | Same | Same |

**Total CTE JOINs:** 10 instances

#### Main Query Subquery Analysis

The main SELECT statement contains 11 nested subqueries for cost calculations (5 for billed invoices, 5 for open POs, 1 for payroll).

Each subquery has the ambiguous pattern:
```sql
FROM purchaseorder as po
    join FieldTicketBillingType on BillingTypeId=BilingTypeId  -- AMBIGUOUS
```

**Total subquery JOINs:** 11 instances (each appears in billEqupCost, billFleetCost, etc.)

#### WHERE Clause Analysis

| Subquery Type | Filter | Current Code | Fixed Code |
|---------------|--------|--------------|------------|
| All cost subqueries (11 instances) | Billing type filter | `WHERE ... and BilingTypeName = 'Bid'` | `WHERE ... and ftbt.BillingTypeName = 'Bid'` |

#### Footer LEFT JOIN Analysis

| Join | Current Code | Already Correct? |
|------|--------------|------------------|
| currentProject | `LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId` | YES (uses alias) |
| tickets | Same | YES |
| totalBilledOut | N/A (no billing type join) | YES |
| payrollCost | `LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId` | YES |

---

### 3. SP_Get_ProjectBillingList_NEW (Legacy Version)

**Purpose:** Original project billing summary logic (before CTE optimization).

**Total ambiguous occurrences:** 21 instances

This is a simpler version without CTEs. All ambiguous patterns match `SP_Get_ChangeOrderBillingList`:
- 11 subquery JOINs (5 billed invoices + 5 open POs + 1 for employee cost calculation)
- 11 WHERE clause filters for `BilingTypeName = 'Bid'`

**Same fix applies:** Add table alias `ftbt` and qualify all references.

---

## Comprehensive Fix Strategy

### Fix Pattern (Global Replace with Validation)

**Step 1:** Add table alias to all FieldTicketBillingType JOINs
```sql
-- BEFORE (ambiguous)
join FieldTicketBillingType on BillingTypeId=BilingTypeId

-- AFTER (explicit)
join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
```

**Step 2:** Qualify all BillingTypeName references
```sql
-- BEFORE (ambiguous if another table adds this column)
WHERE ... and BilingTypeName = 'Bid'

-- AFTER (explicit)
WHERE ... and ftbt.BillingTypeName = 'Bid'
```

**Step 3:** Verify footer LEFT JOINs (already correct, but rename table)
```sql
-- BEFORE (table name misspelled but logic correct)
LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId

-- AFTER (table name corrected)
LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
```

---

## Line-by-Line Fix Instructions

### SP_Get_ChangeOrderBillingList

**Fix 1:** Equipment billed invoice cost subquery (Line ~40)
```sql
-- BEFORE
FROM purchaseorder as po
    join FieldTicketBilingType on BillingTypeId=BilingTypeId
    join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
    join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3

-- AFTER
FROM purchaseorder as po
    join JobTicket as jt on jt.ApprovedStatus != 3  -- Move JobTicket join first
    join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
    join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId = jtmd.PurchaseOrderId
        and jtmd.JobTicketId = jt.JobTicketId
```

**Fix 2:** Update WHERE clause for all subqueries (31 occurrences)
```sql
-- BEFORE
WHERE POStatus=1
    and po.ApprovedStatus=2
    and POCriteriaStatus !=0
    and po.Status !=3
    and BilingTypeName = 'ChangeOrder'  -- AMBIGUOUS
    and jt.ProjectId is not null

-- AFTER
WHERE POStatus=1
    and po.ApprovedStatus=2
    and POCriteriaStatus !=0
    and po.Status !=3
    and ftbt.BillingTypeName = 'ChangeOrder'  -- EXPLICIT
    and jt.ProjectId is not null
```

**Fix 3:** Update footer LEFT JOINs (4 occurrences)
```sql
-- BEFORE
LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId

-- AFTER
LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
```

---

### SP_Get_ProjectBillingList

**Fix 1:** Update all CTE JOINs (10 occurrences - one per CTE)

**Example from JTEquipmentQty CTE:**
```sql
-- BEFORE
WITH JTEquipmentQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.EquipmentId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN FieldTicketBillingType ON BillingTypeId = BilingTypeId  -- AMBIGUOUS
    JOIN JobTicketEquipmentsDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3

-- AFTER
WITH JTEquipmentQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.EquipmentId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketEquipmentsDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
```

**Fix 2:** Update all WHERE clauses in CTEs (10 occurrences)
```sql
-- BEFORE
WHERE POStatus = 1
    AND po.ApprovedStatus = 2
    AND POCriteriaStatus != 0
    AND po.Status != 3
    AND BilingTypeName = 'Bid'  -- AMBIGUOUS
    AND jt.ProjectId IS NOT NULL

-- AFTER
WHERE POStatus = 1
    AND po.ApprovedStatus = 2
    AND POCriteriaStatus != 0
    AND po.Status != 3
    AND ftbt.BillingTypeName = 'Bid'  -- EXPLICIT
    AND jt.ProjectId IS NOT NULL
```

**Fix 3:** Update main query subqueries (11 occurrences)

**Example from billEqupCost subquery:**
```sql
-- BEFORE
FROM purchaseorder as po
    join FieldTicketBillingType on BillingTypeId=BilingTypeId
    join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
    join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
WHERE ... and BilingTypeName = 'Bid'

-- AFTER
FROM purchaseorder as po
    join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId = jtmd.PurchaseOrderId
    join JobTicket as jt on jtmd.JobTicketId = jt.JobTicketId and jt.ApprovedStatus != 3
    join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
WHERE ... and ftbt.BillingTypeName = 'Bid'
```

**Fix 4:** Update footer LEFT JOINs (table rename only)
```sql
-- BEFORE
LEFT JOIN FieldTicketBilingType b ON jt.BillingTypeId = b.BilingTypeId

-- AFTER
LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
```

---

### SP_Get_ProjectBillingList_NEW

**Same fix pattern as SP_Get_ChangeOrderBillingList** (11 subquery JOINs + 11 WHERE clauses + 4 footer LEFT JOINs).

---

## Automated Fix Script

### Approach: DROP + CREATE (Safer than ALTER with complex string replacement)

**Rationale:**
1. These procedures don't exist in `SoloManager_Dev` yet (they're only in production)
2. The naive REPLACE approach in `phase1_0_fix_remaining_procedures.sql` won't work due to:
   - Need to reorder JOINs (put JobTicket before FieldTicketBillingType)
   - Need to qualify both sides of JOIN condition
   - Need to update WHERE clause references
   - Simple string replacement will cause syntax errors

**Recommended approach:**
1. Extract procedure definitions from production (`OBJECT_DEFINITION`)
2. Manually edit the 3 procedures with proper JOIN ordering and aliases
3. Deploy corrected versions to `SoloManager_Dev` via `CREATE PROCEDURE`
4. Test with sample data
5. Deploy to staging/production via `ALTER PROCEDURE`

---

## Testing Strategy

### Test Data Requirements

**Verify each procedure returns correct results:**

1. **SP_Get_ChangeOrderBillingList**
   - Should only include ChangeOrder billing types
   - Should calculate costs from POs linked to change order tickets
   - Should sum payroll costs for change order work

2. **SP_Get_ProjectBillingList**
   - Should exclude ChangeOrder billing types (only Bid, T&M, etc.)
   - Should use CTE quantity tracking for accurate cost calculations
   - Should handle partially billed POs correctly

3. **SP_Get_ProjectBillingList_NEW**
   - Should match results from SP_Get_ProjectBillingList for non-quantity-based cost calculations
   - Legacy logic should still work for backward compatibility

### Sample Test Query

```sql
-- Test SP_Get_ChangeOrderBillingList
EXEC SP_Get_ChangeOrderBillingList;

-- Verify BillingTypeName filtering worked
SELECT DISTINCT ftbt.BillingTypeName
FROM JobTicket jt
JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
WHERE jt.ChangeOrderRequestId IN (
    SELECT ChangeOrderId FROM [result set from procedure]
);
-- Expected: Only 'ChangeOrder'

-- Test SP_Get_ProjectBillingList
EXEC SP_Get_ProjectBillingList;

-- Verify BillingTypeName filtering worked
SELECT DISTINCT ftbt.BillingTypeName
FROM JobTicket jt
JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
WHERE jt.ProjectId IN (
    SELECT ProjectId FROM [result set from procedure]
);
-- Expected: 'Bid', 'T&M', etc. but NOT 'ChangeOrder'
```

---

## Implementation Checklist

- [ ] Extract current procedures from SoloManager_Prod to SQL files
- [ ] Create corrected versions with:
  - [ ] All `FieldTicketBilingType` → `FieldTicketBillingType`
  - [ ] All `BilingTypeId` → `BillingTypeId`
  - [ ] All ambiguous JOINs replaced with `ftbt` alias
  - [ ] All `BilingTypeName` → `ftbt.BillingTypeName`
  - [ ] JOIN order corrected (JobTicket before FieldTicketBillingType)
- [ ] Deploy to SoloManager_Dev via `CREATE PROCEDURE`
- [ ] Test with production-like data
- [ ] Verify no syntax errors
- [ ] Verify correct result sets (billing type filtering works)
- [ ] Deploy to staging via `ALTER PROCEDURE`
- [ ] Smoke test in staging
- [ ] Deploy to production during maintenance window
- [ ] Verify QuickBooks integration still works
- [ ] Monitor for errors in application logs

---

## Risk Assessment

| Risk Category | Level | Mitigation |
|---------------|-------|------------|
| **SQL Syntax Errors** | MEDIUM | Use DROP + CREATE with manual validation instead of blind REPLACE |
| **Wrong Billing Type Filter** | MEDIUM | Test queries to verify `ftbt.BillingTypeName` filtering works |
| **Performance Regression** | LOW | JOIN order change should not impact performance (same execution plan) |
| **QuickBooks Integration** | MEDIUM | Test billing export after deployment to ensure data format unchanged |
| **Business Logic Change** | LOW | Only fixing column ambiguity, not changing business logic |

---

## Files to Create

1. **`scripts/fix_sp_get_changeorderbillinglist.sql`** - Corrected CREATE PROCEDURE script
2. **`scripts/fix_sp_get_projectbillinglist.sql`** - Corrected CREATE PROCEDURE script
3. **`scripts/fix_sp_get_projectbillinglist_new.sql`** - Corrected CREATE PROCEDURE script
4. **`scripts/deploy_billing_procedures.sql`** - Master deployment script that calls all 3

---

## Next Steps

1. Create individual SQL files for each corrected procedure
2. Generate master deployment script
3. Test in SoloManager_Dev
4. Document test results
5. Schedule production deployment

---

**Document Status:** ANALYSIS COMPLETE - READY FOR IMPLEMENTATION
**Last Updated:** 2025-11-15
**Author:** Claude Code (sql-pro)
**Reviewed By:** Pending
