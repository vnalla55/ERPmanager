-- ============================================================================
-- Phase 1.0 Database Verification Script
-- Purpose: Verify actual database state vs claimed Phase 1.0 changes
-- Database: SoloManager_Dev (4.151.208.93,1433)
-- Date: 2025-11-16
-- ============================================================================

USE SoloManager_Dev;
GO

PRINT '============================================================================';
PRINT 'PHASE 1.0 DATABASE VERIFICATION REPORT';
PRINT 'Checking what actually exists vs what was claimed in migration';
PRINT '============================================================================';
PRINT '';

-- ============================================================================
-- SECTION 1: TABLE NAME VERIFICATION (8 tables claimed to be renamed)
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 1: TABLE EXISTENCE CHECK - CORRECTED vs MISSPELLED NAMES';
PRINT '============================================================================';
PRINT '';

-- Check 1: FieldTicketBillingType (corrected) vs FieldTicketBilingType (misspelled)
PRINT '1. FieldTicketBillingType Status:';
IF OBJECT_ID('dbo.FieldTicketBillingType', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: FieldTicketBillingType'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: FieldTicketBillingType';

IF OBJECT_ID('dbo.FieldTicketBilingType', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: FieldTicketBilingType (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: FieldTicketBilingType';
PRINT '';

-- Check 2: BatchInvoiceMapping (corrected) vs BatchInvoiceMappping (misspelled)
PRINT '2. BatchInvoiceMapping Status:';
IF OBJECT_ID('dbo.BatchInvoiceMapping', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: BatchInvoiceMapping'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: BatchInvoiceMapping';

IF OBJECT_ID('dbo.BatchInvoiceMappping', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: BatchInvoiceMappping (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: BatchInvoiceMappping';
PRINT '';

-- Check 3: UserCommissionAndBonus (corrected) vs UserCommisionAndBonus (misspelled)
PRINT '3. UserCommissionAndBonus Status:';
IF OBJECT_ID('dbo.UserCommissionAndBonus', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: UserCommissionAndBonus'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: UserCommissionAndBonus';

IF OBJECT_ID('dbo.UserCommisionAndBonus', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: UserCommisionAndBonus (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: UserCommisionAndBonus';
PRINT '';

-- Check 4: EmployeeCommissionAndBonus (corrected) vs EmployeeCommisionAndBonus (misspelled)
PRINT '4. EmployeeCommissionAndBonus Status:';
IF OBJECT_ID('dbo.EmployeeCommissionAndBonus', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: EmployeeCommissionAndBonus'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: EmployeeCommissionAndBonus';

IF OBJECT_ID('dbo.EmployeeCommisionAndBonus', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: EmployeeCommisionAndBonus (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: EmployeeCommisionAndBonus';
PRINT '';

-- Check 5: BillingTypeBranchMapping (corrected) vs BilingTypeBranchMapping (misspelled)
PRINT '5. BillingTypeBranchMapping Status:';
IF OBJECT_ID('dbo.BillingTypeBranchMapping', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: BillingTypeBranchMapping'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: BillingTypeBranchMapping';

IF OBJECT_ID('dbo.BilingTypeBranchMapping', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: BilingTypeBranchMapping (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: BilingTypeBranchMapping';
PRINT '';

-- Check 6: PurchaseOrderInvoiceAttachment (corrected) vs PurchaseOrderInvoiceAttachement (misspelled)
PRINT '6. PurchaseOrderInvoiceAttachment Status:';
IF OBJECT_ID('dbo.PurchaseOrderInvoiceAttachment', 'U') IS NOT NULL
    PRINT '   ✓ CORRECTED table exists: PurchaseOrderInvoiceAttachment'
ELSE
    PRINT '   ✗ CORRECTED table MISSING: PurchaseOrderInvoiceAttachment';

IF OBJECT_ID('dbo.PurchaseOrderInvoiceAttachement', 'U') IS NOT NULL
    PRINT '   ✗ MISSPELLED table still exists: PurchaseOrderInvoiceAttachement (SHOULD NOT EXIST)'
ELSE
    PRINT '   ✓ MISSPELLED table removed: PurchaseOrderInvoiceAttachement';
PRINT '';

-- Check 7: LeaseLocationSavage (verify if this was renamed)
PRINT '7. LeaseLocationSavage Status:';
IF OBJECT_ID('dbo.LeaseLocationSavage', 'U') IS NOT NULL
    PRINT '   ✓ Table exists: LeaseLocationSavage'
ELSE
    PRINT '   ✗ Table MISSING: LeaseLocationSavage';

-- Check if there's a corrected version
IF OBJECT_ID('dbo.LeaseLocationSalvage', 'U') IS NOT NULL
    PRINT '   ⚠ POSSIBLE CORRECTED version exists: LeaseLocationSalvage'
ELSE
    PRINT '   ℹ No alternate spelling found';
PRINT '';

-- Check 8: BillLineItemBillCom (verify if this was renamed)
PRINT '8. BillLineItemBillCom Status:';
IF OBJECT_ID('dbo.BillLineItemBillCom', 'U') IS NOT NULL
    PRINT '   ✓ Table exists: BillLineItemBillCom'
ELSE
    PRINT '   ✗ Table MISSING: BillLineItemBillCom';
PRINT '';

-- ============================================================================
-- SECTION 2: COLUMN NAME VERIFICATION
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 2: COLUMN NAME VERIFICATION';
PRINT '============================================================================';
PRINT '';

-- Check if BillingTypeId/BillingTypeName columns exist (corrected)
PRINT 'Checking for BillingTypeId (corrected) vs BilingTypeId (misspelled):';
SELECT
    OBJECT_NAME(c.object_id) AS TableName,
    c.name AS ColumnName,
    TYPE_NAME(c.user_type_id) AS DataType,
    CASE
        WHEN c.name LIKE '%Billing%' THEN '✓ CORRECTED spelling'
        WHEN c.name LIKE '%Biling%' THEN '✗ MISSPELLED (needs fix)'
        ELSE 'ℹ Other'
    END AS Status
FROM sys.columns c
INNER JOIN sys.tables t ON c.object_id = t.object_id
WHERE c.name IN ('BillingTypeId', 'BilingTypeId', 'BillingTypeName', 'BilingTypeName')
ORDER BY TableName, c.name;
PRINT '';

-- Check for CommissionAmount (corrected) vs CommisionAmount (misspelled)
PRINT 'Checking for CommissionAmount (corrected) vs CommisionAmount (misspelled):';
SELECT
    OBJECT_NAME(c.object_id) AS TableName,
    c.name AS ColumnName,
    TYPE_NAME(c.user_type_id) AS DataType,
    CASE
        WHEN c.name LIKE '%Commission%' THEN '✓ CORRECTED spelling'
        WHEN c.name LIKE '%Commision%' THEN '✗ MISSPELLED (needs fix)'
        ELSE 'ℹ Other'
    END AS Status
FROM sys.columns c
INNER JOIN sys.tables t ON c.object_id = t.object_id
WHERE c.name LIKE '%Commis%ion%'
ORDER BY TableName, c.name;
PRINT '';

-- ============================================================================
-- SECTION 3: STORED PROCEDURE VERIFICATION (19 claimed to be updated)
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 3: STORED PROCEDURE VERIFICATION';
PRINT '============================================================================';
PRINT '';

PRINT 'Checking for stored procedures with misspelled references:';
SELECT
    ROUTINE_NAME AS StoredProcedure,
    CASE
        WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN '✗ Contains "Biling" (misspelled)'
        WHEN ROUTINE_DEFINITION LIKE '%Commision%' THEN '✗ Contains "Commision" (misspelled)'
        WHEN ROUTINE_DEFINITION LIKE '%Mappping%' THEN '✗ Contains "Mappping" (misspelled)'
        WHEN ROUTINE_DEFINITION LIKE '%Attachement%' THEN '✗ Contains "Attachement" (misspelled)'
        ELSE '✓ No misspellings found'
    END AS SpellingStatus,
    CASE
        WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'Contains Biling'
        WHEN ROUTINE_DEFINITION LIKE '%Commision%' THEN 'Contains Commision'
        WHEN ROUTINE_DEFINITION LIKE '%Mappping%' THEN 'Contains Mappping'
        WHEN ROUTINE_DEFINITION LIKE '%Attachement%' THEN 'Contains Attachement'
        ELSE NULL
    END AS MisspellingType
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  )
ORDER BY ROUTINE_NAME;

PRINT '';
PRINT 'Total stored procedures with misspellings:';
SELECT COUNT(*) AS TotalProcsWithMisspellings
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  );
PRINT '';

-- ============================================================================
-- SECTION 4: BILLING REPORT PROCEDURES (3 specific procedures)
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 4: BILLING REPORT PROCEDURES VERIFICATION';
PRINT '============================================================================';
PRINT '';

-- Check 1: SP_Get_ChangeOrderBillingList
PRINT '1. SP_Get_ChangeOrderBillingList:';
IF OBJECT_ID('dbo.SP_Get_ChangeOrderBillingList', 'P') IS NOT NULL
    PRINT '   ✓ Exists'
ELSE
    PRINT '   ✗ MISSING';
PRINT '';

-- Check 2: SP_Get_ProjectBillingList
PRINT '2. SP_Get_ProjectBillingList:';
IF OBJECT_ID('dbo.SP_Get_ProjectBillingList', 'P') IS NOT NULL
    PRINT '   ✓ Exists'
ELSE
    PRINT '   ✗ MISSING';
PRINT '';

-- Check 3: SP_Get_ProjectBillingList_OLD
PRINT '3. SP_Get_ProjectBillingList_OLD:';
IF OBJECT_ID('dbo.SP_Get_ProjectBillingList_OLD', 'P') IS NOT NULL
    PRINT '   ✓ Exists'
ELSE
    PRINT '   ✗ MISSING';
PRINT '';

-- ============================================================================
-- SECTION 5: DETAILED TABLE COLUMN ANALYSIS
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 5: DETAILED TABLE COLUMN ANALYSIS';
PRINT '============================================================================';
PRINT '';

-- Analyze each table that should have been renamed
PRINT 'Columns in FieldTicketBillingType (if exists):';
IF OBJECT_ID('dbo.FieldTicketBillingType', 'U') IS NOT NULL
BEGIN
    SELECT c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID('dbo.FieldTicketBillingType')
    ORDER BY c.column_id;
END
ELSE
    PRINT '   Table does not exist';
PRINT '';

PRINT 'Columns in FieldTicketBilingType (misspelled - should NOT exist):';
IF OBJECT_ID('dbo.FieldTicketBilingType', 'U') IS NOT NULL
BEGIN
    SELECT c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID('dbo.FieldTicketBilingType')
    ORDER BY c.column_id;
END
ELSE
    PRINT '   Table does not exist (GOOD - should be removed)';
PRINT '';

-- ============================================================================
-- SECTION 6: FOREIGN KEY REFERENCES CHECK
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 6: FOREIGN KEY REFERENCES TO MISSPELLED TABLES';
PRINT '============================================================================';
PRINT '';

PRINT 'Checking for foreign keys still referencing misspelled table names:';
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ParentTable,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
    CASE
        WHEN OBJECT_NAME(fk.referenced_object_id) LIKE '%Biling%' THEN '✗ References misspelled table'
        WHEN OBJECT_NAME(fk.referenced_object_id) LIKE '%Commision%' THEN '✗ References misspelled table'
        WHEN OBJECT_NAME(fk.referenced_object_id) LIKE '%Mappping%' THEN '✗ References misspelled table'
        WHEN OBJECT_NAME(fk.referenced_object_id) LIKE '%Attachement%' THEN '✗ References misspelled table'
        ELSE '✓ OK'
    END AS Status
FROM sys.foreign_keys fk
WHERE OBJECT_NAME(fk.referenced_object_id) LIKE '%Biling%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Commision%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Mappping%'
   OR OBJECT_NAME(fk.referenced_object_id) LIKE '%Attachement%';

IF @@ROWCOUNT = 0
    PRINT '   ✓ No foreign keys referencing misspelled tables';
PRINT '';

-- ============================================================================
-- SECTION 7: INDEX REFERENCES CHECK
-- ============================================================================
PRINT '============================================================================';
PRINT 'SECTION 7: INDEX REFERENCES TO MISSPELLED TABLES';
PRINT '============================================================================';
PRINT '';

PRINT 'Checking for indexes on misspelled tables:';
SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    CASE
        WHEN OBJECT_NAME(i.object_id) LIKE '%Biling%' THEN '✗ On misspelled table'
        WHEN OBJECT_NAME(i.object_id) LIKE '%Commision%' THEN '✗ On misspelled table'
        WHEN OBJECT_NAME(i.object_id) LIKE '%Mappping%' THEN '✗ On misspelled table'
        WHEN OBJECT_NAME(i.object_id) LIKE '%Attachement%' THEN '✗ On misspelled table'
        ELSE '✓ OK'
    END AS Status
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE OBJECT_NAME(i.object_id) LIKE '%Biling%'
   OR OBJECT_NAME(i.object_id) LIKE '%Commision%'
   OR OBJECT_NAME(i.object_id) LIKE '%Mappping%'
   OR OBJECT_NAME(i.object_id) LIKE '%Attachement%';

IF @@ROWCOUNT = 0
    PRINT '   ✓ No indexes on misspelled tables';
PRINT '';

-- ============================================================================
-- SUMMARY SECTION
-- ============================================================================
PRINT '============================================================================';
PRINT 'VERIFICATION SUMMARY';
PRINT '============================================================================';
PRINT '';

DECLARE @CorrectedTableCount INT = 0;
DECLARE @MisspelledTableCount INT = 0;
DECLARE @ProcsWithMisspellings INT = 0;

-- Count corrected tables
SELECT @CorrectedTableCount = COUNT(*)
FROM sys.tables
WHERE name IN (
    'FieldTicketBillingType',
    'BatchInvoiceMapping',
    'UserCommissionAndBonus',
    'EmployeeCommissionAndBonus',
    'BillingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachment'
);

-- Count misspelled tables still present
SELECT @MisspelledTableCount = COUNT(*)
FROM sys.tables
WHERE name IN (
    'FieldTicketBilingType',
    'BatchInvoiceMappping',
    'UserCommisionAndBonus',
    'EmployeeCommisionAndBonus',
    'BilingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachement'
);

-- Count stored procedures with misspellings
SELECT @ProcsWithMisspellings = COUNT(*)
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  );

PRINT 'Tables with CORRECTED names present: ' + CAST(@CorrectedTableCount AS VARCHAR(10)) + ' of 6 expected';
PRINT 'Tables with MISSPELLED names still present: ' + CAST(@MisspelledTableCount AS VARCHAR(10)) + ' (should be 0)';
PRINT 'Stored procedures with misspellings: ' + CAST(@ProcsWithMisspellings AS VARCHAR(10)) + ' (19 claimed to be fixed)';
PRINT '';

PRINT '============================================================================';
PRINT 'END OF VERIFICATION REPORT';
PRINT '============================================================================';
