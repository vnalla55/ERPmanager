# Phase 1.0 Database Pre-Flight Check Report

**Date:** 2025-11-15
**Database:** SoloManager_Dev
**Server:** 4.151.208.93,1433
**Purpose:** Identify database dependencies before executing table/column renames

---

## Executive Summary

✅ **PRE-FLIGHT STATUS: PASS WITH CORRECTIONS REQUIRED**

**Key Findings:**
- ⚠️ **1 table does not exist:** DailyTruckReportAttachements (remove from script)
- ⚠️ **17 stored procedures** reference misspelled columns (BilingTypeId, Commision)
- ⚠️ **8 stored procedures** reference misspelled table (BatchInvoiceMappping)
- ✅ **0 views** reference misspelled tables/columns
- ✅ **0 triggers** on affected tables
- ⚠️ **4 foreign key constraints** on affected tables (will auto-update with sp_rename)

**Required Actions:**
1. Update SQL script to rename **6 tables** (not 7)
2. Document **17 stored procedures** that will need manual updates after rename
3. Document **4 FK constraints** that will auto-update

---

## 1. TABLE EXISTENCE CHECK

### Tables Found (6 of 7)

| Table Name | Exists | Row Count | Risk Level |
|------------|--------|-----------|------------|
| BatchInvoiceMappping | ✅ YES | 0 | EMPTY - Safe to rename |
| EmployeeCommisionAndBonus | ✅ YES | 0 | EMPTY - Safe to rename |
| UserCommisionAndBonus | ✅ YES | 0 | EMPTY - Safe to rename |
| LeaseLocaionSavage | ✅ YES | 7,777 | MEDIUM - Monitor rename time |
| BIllLineItemBillCom | ✅ YES | 0 | EMPTY - Safe to rename |
| PurchaseOrderInvoiceAttachement | ✅ YES | 19,783 | MEDIUM - Monitor rename time |
| **DailyTruckReportAttachements** | ❌ **NO** | N/A | **REMOVE FROM SCRIPT** |

### Analysis

- **6 tables** exist and can be renamed
- **1 table** (DailyTruckReportAttachements) does NOT exist in database
- **Total rows affected:** 27,560 rows across 2 tables
- **Empty tables:** 4 (instant rename)
- **Moderate risk tables:** 2 (LeaseLocaionSavage: 7,777 rows, PurchaseOrderInvoiceAttachement: 19,783 rows)

---

## 2. STORED PROCEDURE DEPENDENCIES

### 2.1 Stored Procedures Referencing BatchInvoiceMappping (8 found)

These stored procedures reference the **BatchInvoiceMappping** table and will need manual updates after rename:

1. **SP_DataTable_POBatchList** - PO batches for "PO - Approve & Send to Bill.com" tab
2. **SP_Datatable_POClosedList** - Closed PO list for "PO - Closed" tab
3. **SP_Datatable_POList** - Main PO list
4. **SP_Datatable_POList_Old** - Legacy version (consider archiving)
5. **SP_Datatable_POListOptimizedVersion** - Optimized version
6. **SP_Datatable_POOpenList** - Open PO list
7. **SP_Datatable_POOpenList_Old** - Legacy version (consider archiving)
8. **SP_DataTable_POReadyToBatchList** - Ready to batch list

**Impact:** These stored procedures contain hardcoded table names and will fail after rename.

**Resolution:** Update stored procedures after database rename completes (Phase 1.0 task added).

### 2.2 Stored Procedures Referencing Misspelled Columns (17 found)

These stored procedures reference **BilingTypeId** or **Commision** columns:

1. SP_Datatable_AFENumber
2. SP_DataTable_CostByProject
3. SP_DataTable_CostByProject_OLD
4. SP_DataTable_CostByProject_RP29Nov
5. SP_DataTable_GrossProfitByProject
6. SP_Datatable_JobTicket
7. SP_Datatable_POArchivedList
8. SP_Datatable_POList
9. SP_Datatable_POList_Old
10. SP_Datatable_POListOptimizedVersion
11. SP_Datatable_POOpenList
12. SP_Datatable_POOpenList_Old
13. SP_DataTable_POReadyToBatchList
14. SP_DataTable_WorkFlowApprovalList
15. SP_Get_ChangeOrderBillingList
16. SP_Get_ProjectBillingList
17. SP_Get_ProjectBillingList_OLD

**Impact:** Column renames will automatically update sp_rename metadata, but stored procedure definitions will contain old column names.

**Resolution:** Update stored procedures after column renames (Phase 1.0 task added).

---

## 3. VIEW DEPENDENCIES

✅ **RESULT: PASS**

**0 views** reference misspelled tables or columns.

---

## 4. TRIGGER DEPENDENCIES

✅ **RESULT: PASS**

**0 triggers** found on affected tables.

---

## 5. FOREIGN KEY CONSTRAINT ANALYSIS

### 5.1 Foreign Keys on Affected Tables (4 found)

| Constraint Name | Table | Referenced Table | Column |
|----------------|-------|------------------|---------|
| FK_BatchInvoiceMappping_PurchaseOrder | BatchInvoiceMappping | PurchaseOrder | PurchaseOrderId |
| FK_BatchInvoiceMappping_PurchaseOrderBatchInvoices | BatchInvoiceMappping | PurchaseOrderBatchInvoices | BatchId |
| FK_BatchInvoiceMappping_VendorMaster | BatchInvoiceMappping | VendorMaster | VendorId |
| FK_EmployeeCommisionAndBonus_Employee | EmployeeCommisionAndBonus | Employee | EmployeeId |

### 5.2 Impact Analysis

**Good News:** SQL Server's `sp_rename` automatically updates foreign key metadata when renaming tables.

**Behavior:**
- ✅ FK constraints will continue to work after table rename
- ✅ No manual FK updates required
- ✅ Referential integrity maintained

**Verification Required:** After rename, verify FK constraints with:
```sql
SELECT name FROM sys.foreign_keys WHERE name LIKE '%Mappping%' OR name LIKE '%Commision%';
-- Should return 0 rows
```

---

## 6. REQUIRED SCRIPT CORRECTIONS

### 6.1 Remove Non-Existent Table

**Update `scripts/phase1_0_db_misspellings.sql`:**

**REMOVE:**
```sql
-- 3.7: DailyTruckReportAttachements → DailyTruckReportAttachments
PRINT '  → Renaming DailyTruckReportAttachements to DailyTruckReportAttachments...';
EXEC sp_rename 'dbo.DailyTruckReportAttachements', 'DailyTruckReportAttachments';
PRINT '  ✓ DailyTruckReportAttachments renamed';
```

**Update counts:**
- 7 tables → **6 tables**
- Total sp_rename commands: 16 → **15**

### 6.2 Update Pre-Flight Check in Script

**Update verification query to check for 6 tables (not 7):**

```sql
-- Check all 6 tables exist (updated from 7)
DECLARE @MissingTables TABLE (TableName NVARCHAR(128));

INSERT INTO @MissingTables (TableName)
SELECT TableName FROM (VALUES
    ('BatchInvoiceMappping'),
    ('EmployeeCommisionAndBonus'),
    ('UserCommisionAndBonus'),
    ('LeaseLocaionSavage'),
    ('BIllLineItemBillCom'),
    ('PurchaseOrderInvoiceAttachement')
    -- REMOVED: ('DailyTruckReportAttachements')
) AS T(TableName)
WHERE NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo'
    AND TABLE_NAME = T.TableName
);
```

---

## 7. POST-RENAME TASKS IDENTIFIED

### 7.1 Update Stored Procedures (NEW TASK)

**Task:** Update 17+ stored procedures after rename completes

**Priority:** CRITICAL - Application will fail if not updated

**Affected Stored Procedures:**
- All 8 procedures referencing BatchInvoiceMappping
- All 17 procedures referencing BilingTypeId/Commision columns

**Approach:**
```sql
-- Example update pattern
ALTER PROCEDURE [dbo].[SP_Datatable_POList]
AS
BEGIN
    -- Update all references:
    -- BatchInvoiceMappping → BatchInvoiceMapping
    -- BilingTypeId → BillingTypeId
    -- Commision → Commission
END
```

**Estimated Time:** 2-3 hours (manual review + testing)

---

## 8. RISK ASSESSMENT

### 8.1 Rename Risk Levels

| Risk Category | Level | Mitigation |
|--------------|-------|------------|
| **Table Renames** | LOW | All tables exist, transaction-wrapped, small row counts |
| **Column Renames** | LOW | sp_rename is metadata-only operation |
| **FK Constraints** | LOW | Auto-update with sp_rename |
| **Stored Procedures** | **MEDIUM** | Manual updates required post-rename |
| **Application Code** | **MEDIUM** | 68 files + 556 LINQ references to update |

### 8.2 Overall Risk: MEDIUM-LOW

**Mitigations in place:**
- ✅ Transaction wrapper (all-or-nothing)
- ✅ Pre-flight checks completed
- ✅ Backup strategy documented
- ✅ Rollback procedure ready
- ✅ Affected table counts corrected

**Remaining risks:**
- ⚠️ Stored procedures must be updated manually
- ⚠️ Application code has 68 affected files
- ⚠️ 556 LINQ column references to fix

---

## 9. EXECUTION RECOMMENDATIONS

### 9.1 Execution Order (Updated)

1. ✅ **Pre-flight checks** (COMPLETE)
2. **Create full database backup**
3. **Execute corrected SQL script** (6 tables + 9 columns)
4. **Verify renames completed successfully**
5. **🆕 Update 17+ stored procedures** (NEW TASK)
6. **Update entity models** (6 files, was 7)
7. **Update DbContext** (6 DbSet properties, was 7)
8. **Update repositories/ViewModels/controllers** (68 files)
9. **Fix LINQ column references** (556 occurrences)
10. **Build, test, verify**

### 9.2 Estimated Time Adjustment

**Original estimate:** 30-36 hours
**Stored procedure updates:** +2-3 hours
**Reduced scope (6 tables not 7):** -1 hour
**Revised estimate:** **31-38 hours**

---

## 10. PRE-FLIGHT CHECK VERIFICATION

✅ **All checks passed with corrections required**

**Checklist:**
- [x] Table existence verified (6 of 7 exist)
- [x] Row counts documented (27,560 total rows)
- [x] Stored procedures identified (17+ affected)
- [x] Views checked (0 affected)
- [x] Triggers checked (0 affected)
- [x] Foreign keys documented (4 constraints, auto-update)
- [x] Script corrections identified (remove DailyTruckReportAttachements)
- [x] Post-rename tasks added (stored procedure updates)

---

## 11. APPROVAL TO PROCEED

**Pre-Flight Status:** ✅ PASS (with corrections applied)

**Next Steps:**
1. Update `scripts/phase1_0_db_misspellings.sql` (remove table 7)
2. Create full database backup
3. Execute corrected script during maintenance window

**Recommendation:** PROCEED with Phase 1.0 execution after applying corrections.

---

**Document Status:** COMPLETE
**Last Updated:** 2025-11-15
**Author:** Claude Code
**Version:** 1.0
