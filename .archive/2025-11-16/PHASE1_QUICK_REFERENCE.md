# Phase 1.0 Verification - Quick Reference Card

**Database:** SoloManager_Dev @ 4.151.208.93,1433
**Credentials:** solodevuser / 1careStar

---

## Quick Status Check

```sql
-- Run this single query to get overall status
USE SoloManager_Dev;

SELECT
    'Tables' AS Component,
    (SELECT COUNT(*) FROM sys.tables WHERE name IN (
        'FieldTicketBillingType','BatchInvoiceMapping','UserCommissionAndBonus',
        'EmployeeCommissionAndBonus','BillingTypeBranchMapping','PurchaseOrderInvoiceAttachment'
    )) AS Expected,
    6 AS Total,
    'Corrected tables exist' AS Status
UNION ALL
SELECT
    'Misspelled Tables',
    (SELECT COUNT(*) FROM sys.tables WHERE name IN (
        'FieldTicketBilingType','BatchInvoiceMappping','UserCommisionAndBonus',
        'EmployeeCommisionAndBonus','BilingTypeBranchMapping','PurchaseOrderInvoiceAttachement'
    )),
    0,
    'Should be 0'
UNION ALL
SELECT
    'Stored Procedures',
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.ROUTINES
     WHERE ROUTINE_TYPE = 'PROCEDURE'
       AND (ROUTINE_DEFINITION LIKE '%Biling%' OR ROUTINE_DEFINITION LIKE '%Commision%'
            OR ROUTINE_DEFINITION LIKE '%Mappping%' OR ROUTINE_DEFINITION LIKE '%Attachement%')),
    0,
    'Procedures with misspellings (should be 0)';
```

**Expected Output:**
- Tables: 6 of 6 ✅
- Misspelled Tables: 0 ✅
- Stored Procedures: **7** ❌ (should be 0)

---

## 1. Verify Table Renames (Expected: 6 of 6)

```sql
-- Check corrected table names exist
SELECT name FROM sys.tables
WHERE name IN (
    'FieldTicketBillingType',
    'BatchInvoiceMapping',
    'UserCommissionAndBonus',
    'EmployeeCommissionAndBonus',
    'BillingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachment'
)
ORDER BY name;
-- Expected: 6 rows
```

```sql
-- Check misspelled tables are gone
SELECT name FROM sys.tables
WHERE name IN (
    'FieldTicketBilingType',
    'BatchInvoiceMappping',
    'UserCommisionAndBonus',
    'EmployeeCommisionAndBonus',
    'BilingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachement'
);
-- Expected: 0 rows ✅
```

---

## 2. Verify Column Renames

```sql
-- Check BillingType columns (should all be correct)
SELECT
    OBJECT_NAME(c.object_id) AS TableName,
    c.name AS ColumnName
FROM sys.columns c
WHERE c.name IN ('BillingTypeId', 'BillingTypeName')
ORDER BY TableName;
-- Expected: 13 rows, all with correct spelling ✅
```

```sql
-- Check for misspelled BillingType columns
SELECT
    OBJECT_NAME(c.object_id) AS TableName,
    c.name AS ColumnName
FROM sys.columns c
WHERE c.name IN ('BilingTypeId', 'BilingTypeName');
-- Expected: 0 rows ✅
```

```sql
-- Check Commission columns (should all be correct)
SELECT
    OBJECT_NAME(c.object_id) AS TableName,
    c.name AS ColumnName
FROM sys.columns c
WHERE c.name LIKE '%Commission%'
ORDER BY TableName;
-- Expected: 6 rows, all with correct spelling ✅
```

---

## 3. Find Stored Procedures with Misspellings (Expected: 0, Actual: 7)

```sql
-- List all procedures with misspellings
SELECT
    ROUTINE_NAME AS StoredProcedure,
    LAST_ALTERED AS LastModified,
    LEN(ROUTINE_DEFINITION) AS CodeLength
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  )
ORDER BY ROUTINE_NAME;
-- Expected: 0 rows
-- Actual: 7 rows ❌
```

**Current Results:**
1. SP_Datatable_POList (6,522 chars)
2. SP_Datatable_POList_Old (6,208 chars)
3. SP_Datatable_POOpenList (21,026 chars)
4. SP_Datatable_POOpenList_Old (21,358 chars)
5. SP_Get_ChangeOrderBillingList (18,402 chars) - BILLING REPORT
6. SP_Get_ProjectBillingList (33,323 chars) - BILLING REPORT
7. SP_Get_ProjectBillingList_OLD (17,820 chars) - BILLING REPORT

---

## 4. Verify Billing Report Procedures (Expected: 3, All clean)

```sql
-- Check billing report procedures exist
SELECT
    ROUTINE_NAME,
    CREATED,
    LAST_ALTERED,
    CASE
        WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'Contains misspellings ❌'
        ELSE 'Clean ✅'
    END AS Status
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_NAME IN (
    'SP_Get_ChangeOrderBillingList',
    'SP_Get_ProjectBillingList',
    'SP_Get_ProjectBillingList_OLD'
  );
-- Expected: 3 rows, all clean
-- Actual: 3 rows, all contain misspellings ❌
```

---

## 5. Verify Foreign Keys (Expected: 0 misspelled references)

```sql
-- Check for foreign keys referencing misspelled tables
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ParentTable,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable
FROM sys.foreign_keys fk
WHERE OBJECT_NAME(fk.referenced_object_id) LIKE '%Biling%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Commision%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Mappping%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Attachement%';
-- Expected: 0 rows ✅
```

---

## 6. Verify Indexes (Expected: 0 on misspelled tables)

```sql
-- Check for indexes on misspelled tables
SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType
FROM sys.indexes i
WHERE OBJECT_NAME(i.object_id) LIKE '%Biling%'
   OR OBJECT_NAME(i.object_id) LIKE '%Commision%'
   OR OBJECT_NAME(i.object_id) LIKE '%Mappping%'
   OR OBJECT_NAME(i.object_id) LIKE '%Attachement%';
-- Expected: 0 rows ✅
```

---

## 7. Get Specific Procedure Definition

```sql
-- View a specific procedure's code to see misspellings
SELECT ROUTINE_DEFINITION
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_NAME = 'SP_Get_ProjectBillingList'
  AND ROUTINE_TYPE = 'PROCEDURE';
```

---

## Summary Query (Copy-Paste for Quick Check)

```sql
USE SoloManager_Dev;

PRINT '=== PHASE 1.0 VERIFICATION SUMMARY ===';
PRINT '';

-- 1. Table Renames
DECLARE @CorrectedTables INT, @MisspelledTables INT;
SELECT @CorrectedTables = COUNT(*) FROM sys.tables
WHERE name IN ('FieldTicketBillingType','BatchInvoiceMapping','UserCommissionAndBonus',
               'EmployeeCommissionAndBonus','BillingTypeBranchMapping','PurchaseOrderInvoiceAttachment');
SELECT @MisspelledTables = COUNT(*) FROM sys.tables
WHERE name IN ('FieldTicketBilingType','BatchInvoiceMappping','UserCommisionAndBonus',
               'EmployeeCommisionAndBonus','BilingTypeBranchMapping','PurchaseOrderInvoiceAttachement');

PRINT '1. Tables: ' + CAST(@CorrectedTables AS VARCHAR) + ' of 6 corrected | ' +
      CAST(@MisspelledTables AS VARCHAR) + ' misspelled remaining (should be 0)';

-- 2. Columns
DECLARE @BillingCols INT, @MisspelledBillingCols INT;
SELECT @BillingCols = COUNT(*) FROM sys.columns WHERE name IN ('BillingTypeId','BillingTypeName');
SELECT @MisspelledBillingCols = COUNT(*) FROM sys.columns WHERE name IN ('BilingTypeId','BilingTypeName');

PRINT '2. BillingType Columns: ' + CAST(@BillingCols AS VARCHAR) + ' corrected | ' +
      CAST(@MisspelledBillingCols AS VARCHAR) + ' misspelled (should be 0)';

-- 3. Stored Procedures
DECLARE @ProcsWithMisspellings INT;
SELECT @ProcsWithMisspellings = COUNT(*) FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (ROUTINE_DEFINITION LIKE '%Biling%' OR ROUTINE_DEFINITION LIKE '%Commision%'
       OR ROUTINE_DEFINITION LIKE '%Mappping%' OR ROUTINE_DEFINITION LIKE '%Attachement%');

PRINT '3. Stored Procedures: ' + CAST(@ProcsWithMisspellings AS VARCHAR) + ' with misspellings (should be 0)';

-- 4. Foreign Keys & Indexes
DECLARE @BadFKs INT, @BadIndexes INT;
SELECT @BadFKs = COUNT(*) FROM sys.foreign_keys fk
WHERE OBJECT_NAME(fk.referenced_object_id) LIKE '%Biling%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Commision%';
SELECT @BadIndexes = COUNT(*) FROM sys.indexes i
WHERE OBJECT_NAME(i.object_id) LIKE '%Biling%'
   OR OBJECT_NAME(i.object_id) LIKE '%Commision%';

PRINT '4. Foreign Keys: ' + CAST(@BadFKs AS VARCHAR) + ' referencing misspelled tables (should be 0)';
PRINT '5. Indexes: ' + CAST(@BadIndexes AS VARCHAR) + ' on misspelled tables (should be 0)';

PRINT '';
PRINT '=== OVERALL STATUS ===';
IF @CorrectedTables = 6 AND @MisspelledTables = 0 AND @MisspelledBillingCols = 0
   AND @BadFKs = 0 AND @BadIndexes = 0 AND @ProcsWithMisspellings = 0
    PRINT '✅ PHASE 1.0 COMPLETE - All misspellings fixed';
ELSE IF @ProcsWithMisspellings > 0
    PRINT '⚠️ PHASE 1.0 95% COMPLETE - ' + CAST(@ProcsWithMisspellings AS VARCHAR) + ' stored procedures need updating';
ELSE
    PRINT '❌ PHASE 1.0 INCOMPLETE - Multiple issues found';
```

**Expected Output:**
```
=== PHASE 1.0 VERIFICATION SUMMARY ===

1. Tables: 6 of 6 corrected | 0 misspelled remaining (should be 0)
2. BillingType Columns: 13 corrected | 0 misspelled (should be 0)
3. Stored Procedures: 7 with misspellings (should be 0)
4. Foreign Keys: 0 referencing misspelled tables (should be 0)
5. Indexes: 0 on misspelled tables (should be 0)

=== OVERALL STATUS ===
⚠️ PHASE 1.0 95% COMPLETE - 7 stored procedures need updating
```

---

## Remaining Work (7 Procedures)

To complete Phase 1.0, update these procedures:

1. SP_Datatable_POList - Replace "Biling" → "Billing"
2. SP_Datatable_POList_Old - Replace "Biling" → "Billing"
3. SP_Datatable_POOpenList - Replace "Biling" → "Billing"
4. SP_Datatable_POOpenList_Old - Replace "Biling" → "Billing"
5. SP_Get_ChangeOrderBillingList - Replace "Biling" → "Billing" (BILLING REPORT)
6. SP_Get_ProjectBillingList - Replace "Biling" → "Billing" (BILLING REPORT)
7. SP_Get_ProjectBillingList_OLD - Replace "Biling" → "Billing" (BILLING REPORT)

**Estimated Time to Complete:** 1-2 hours

---

**Quick Reference Card Generated:** 2025-11-16
**Database:** SoloManager_Dev @ 4.151.208.93,1433
