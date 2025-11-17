-- =====================================================================
-- DATABASE VERIFICATION SCRIPT - Phase 1.0/1.1 Completion Check
-- =====================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Date: 2025-11-16
-- Purpose: Verify database state against Master Plan Phase 1.0 requirements
-- =====================================================================

PRINT '====================================================================';
PRINT 'DATABASE MISSPELLING VERIFICATION REPORT';
PRINT 'Date: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '====================================================================';
PRINT '';

-- =====================================================================
-- CHECK 1: Table Name Misspellings
-- =====================================================================
PRINT '--- CHECK 1: TABLE NAME MISSPELLINGS ---';
PRINT '';

SELECT
    'TABLE' AS ObjectType,
    TABLE_NAME AS ObjectName,
    CASE
        WHEN TABLE_NAME LIKE '%Biling%' THEN 'Biling → Billing'
        WHEN TABLE_NAME LIKE '%Commision%' THEN 'Commision → Commission'
        WHEN TABLE_NAME LIKE '%Mappping%' THEN 'Mappping → Mapping'
        WHEN TABLE_NAME LIKE '%Attachement%' THEN 'Attachement → Attachment'
    END AS MisspellingType
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME LIKE '%Biling%'
   OR TABLE_NAME LIKE '%Commision%'
   OR TABLE_NAME LIKE '%Mappping%'
   OR TABLE_NAME LIKE '%Attachement%';

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspelled table names found';
ELSE
    PRINT '❌ FAIL: Misspelled table names exist (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 2: Column Name Misspellings
-- =====================================================================
PRINT '--- CHECK 2: COLUMN NAME MISSPELLINGS ---';
PRINT '';

SELECT
    'COLUMN' AS ObjectType,
    TABLE_NAME + '.' + COLUMN_NAME AS ObjectName,
    CASE
        WHEN COLUMN_NAME LIKE '%Biling%' THEN 'Biling → Billing'
        WHEN COLUMN_NAME LIKE '%Commision%' THEN 'Commision → Commission'
        WHEN COLUMN_NAME LIKE '%Mappping%' THEN 'Mappping → Mapping'
        WHEN COLUMN_NAME LIKE '%Attachement%' THEN 'Attachement → Attachment'
    END AS MisspellingType,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%Biling%'
   OR COLUMN_NAME LIKE '%Commision%'
   OR COLUMN_NAME LIKE '%Mappping%'
   OR COLUMN_NAME LIKE '%Attachement%';

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspelled column names found';
ELSE
    PRINT '❌ FAIL: Misspelled column names exist (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 3: Stored Procedure Definition Misspellings
-- =====================================================================
PRINT '--- CHECK 3: STORED PROCEDURE MISSPELLINGS ---';
PRINT '';

SELECT
    'PROCEDURE' AS ObjectType,
    ROUTINE_NAME AS ObjectName,
    CASE
        WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'Contains: Biling'
        WHEN ROUTINE_DEFINITION LIKE '%Commision%' THEN 'Contains: Commision'
    END AS MisspellingType
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (ROUTINE_DEFINITION LIKE '%Biling%'
       OR ROUTINE_DEFINITION LIKE '%Commision%');

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspellings in stored procedures';
ELSE
    PRINT '❌ FAIL: Stored procedures contain misspellings (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 4: View Definition Misspellings
-- =====================================================================
PRINT '--- CHECK 4: VIEW MISSPELLINGS ---';
PRINT '';

SELECT
    'VIEW' AS ObjectType,
    TABLE_NAME AS ObjectName,
    CASE
        WHEN VIEW_DEFINITION LIKE '%Biling%' THEN 'Contains: Biling'
        WHEN VIEW_DEFINITION LIKE '%Commision%' THEN 'Contains: Commision'
    END AS MisspellingType
FROM INFORMATION_SCHEMA.VIEWS
WHERE VIEW_DEFINITION LIKE '%Biling%'
   OR VIEW_DEFINITION LIKE '%Commision%';

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspellings in views';
ELSE
    PRINT '❌ FAIL: Views contain misspellings (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 5: Trigger Definition Misspellings
-- =====================================================================
PRINT '--- CHECK 5: TRIGGER MISSPELLINGS ---';
PRINT '';

SELECT
    'TRIGGER' AS ObjectType,
    t.name AS ObjectName,
    OBJECT_NAME(t.parent_id) AS TableName,
    CASE
        WHEN OBJECT_DEFINITION(t.object_id) LIKE '%Biling%' THEN 'Contains: Biling'
        WHEN OBJECT_DEFINITION(t.object_id) LIKE '%Commision%' THEN 'Contains: Commision'
    END AS MisspellingType
FROM sys.triggers t
WHERE OBJECT_DEFINITION(t.object_id) LIKE '%Biling%'
   OR OBJECT_DEFINITION(t.object_id) LIKE '%Commision%';

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspellings in triggers';
ELSE
    PRINT '❌ FAIL: Triggers contain misspellings (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 6: Function Definition Misspellings
-- =====================================================================
PRINT '--- CHECK 6: FUNCTION MISSPELLINGS ---';
PRINT '';

SELECT
    'FUNCTION' AS ObjectType,
    ROUTINE_NAME AS ObjectName,
    ROUTINE_TYPE,
    CASE
        WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'Contains: Biling'
        WHEN ROUTINE_DEFINITION LIKE '%Commision%' THEN 'Contains: Commision'
    END AS MisspellingType
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE IN ('FUNCTION', 'TABLE FUNCTION')
  AND (ROUTINE_DEFINITION LIKE '%Biling%'
       OR ROUTINE_DEFINITION LIKE '%Commision%');

IF @@ROWCOUNT = 0
    PRINT '✅ PASS: No misspellings in functions';
ELSE
    PRINT '❌ FAIL: Functions contain misspellings (see results above)';

PRINT '';

-- =====================================================================
-- CHECK 7: Verify Specific Phase 1.1 Changes
-- =====================================================================
PRINT '--- CHECK 7: PHASE 1.1 SPECIFIC CHANGES ---';
PRINT '';

PRINT 'Checking User.BillingRateOvertime column...';
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    CASE
        WHEN COLUMN_NAME = 'BillingRateOvertime' THEN '✅ Correct Spelling'
        WHEN COLUMN_NAME = 'BilingRateOvertime' THEN '❌ Old Misspelling Still Exists'
    END AS Status
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
  AND (COLUMN_NAME = 'BillingRateOvertime' OR COLUMN_NAME = 'BilingRateOvertime');

PRINT '';

-- =====================================================================
-- SUMMARY REPORT
-- =====================================================================
PRINT '';
PRINT '====================================================================';
PRINT 'VERIFICATION SUMMARY';
PRINT '====================================================================';

DECLARE @TableCount INT, @ColumnCount INT, @ProcCount INT, @ViewCount INT, @TriggerCount INT, @FunctionCount INT;

SELECT @TableCount = COUNT(*)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME LIKE '%Biling%' OR TABLE_NAME LIKE '%Commision%'
   OR TABLE_NAME LIKE '%Mappping%' OR TABLE_NAME LIKE '%Attachement%';

SELECT @ColumnCount = COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%Biling%' OR COLUMN_NAME LIKE '%Commision%'
   OR COLUMN_NAME LIKE '%Mappping%' OR COLUMN_NAME LIKE '%Attachement%';

SELECT @ProcCount = COUNT(*)
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (ROUTINE_DEFINITION LIKE '%Biling%' OR ROUTINE_DEFINITION LIKE '%Commision%');

SELECT @ViewCount = COUNT(*)
FROM INFORMATION_SCHEMA.VIEWS
WHERE VIEW_DEFINITION LIKE '%Biling%' OR VIEW_DEFINITION LIKE '%Commision%';

SELECT @TriggerCount = COUNT(*)
FROM sys.triggers
WHERE OBJECT_DEFINITION(object_id) LIKE '%Biling%' OR OBJECT_DEFINITION(object_id) LIKE '%Commision%';

SELECT @FunctionCount = COUNT(*)
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE IN ('FUNCTION', 'TABLE FUNCTION')
  AND (ROUTINE_DEFINITION LIKE '%Biling%' OR ROUTINE_DEFINITION LIKE '%Commision%');

PRINT 'Misspelled Tables Found: ' + CAST(@TableCount AS VARCHAR);
PRINT 'Misspelled Columns Found: ' + CAST(@ColumnCount AS VARCHAR);
PRINT 'Procedures with Misspellings: ' + CAST(@ProcCount AS VARCHAR);
PRINT 'Views with Misspellings: ' + CAST(@ViewCount AS VARCHAR);
PRINT 'Triggers with Misspellings: ' + CAST(@TriggerCount AS VARCHAR);
PRINT 'Functions with Misspellings: ' + CAST(@FunctionCount AS VARCHAR);
PRINT '';

DECLARE @TotalIssues INT = @TableCount + @ColumnCount + @ProcCount + @ViewCount + @TriggerCount + @FunctionCount;

IF @TotalIssues = 0
BEGIN
    PRINT '✅✅✅ ALL CHECKS PASSED - Database is clean of misspellings ✅✅✅';
    PRINT 'Phase 1.0/1.1 database misspelling fixes VERIFIED COMPLETE';
END
ELSE
BEGIN
    PRINT '❌❌❌ VERIFICATION FAILED - ' + CAST(@TotalIssues AS VARCHAR) + ' issues found ❌❌❌';
    PRINT 'Phase 1.0 database schema changes may be INCOMPLETE';
    PRINT '';
    PRINT 'RECOMMENDATION: Review verification results above and execute remaining fixes';
END

PRINT '====================================================================';
PRINT 'Report generated: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '====================================================================';

-- =====================================================================
-- DETAILED BREAKDOWN (IF ISSUES FOUND)
-- =====================================================================

-- List all misspelled tables (if any)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES
           WHERE TABLE_NAME LIKE '%Biling%' OR TABLE_NAME LIKE '%Commision%'
              OR TABLE_NAME LIKE '%Mappping%' OR TABLE_NAME LIKE '%Attachement%')
BEGIN
    PRINT '';
    PRINT '--- DETAILED TABLE LIST ---';
    SELECT TABLE_SCHEMA, TABLE_NAME, TABLE_TYPE
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_NAME LIKE '%Biling%' OR TABLE_NAME LIKE '%Commision%'
       OR TABLE_NAME LIKE '%Mappping%' OR TABLE_NAME LIKE '%Attachement%'
    ORDER BY TABLE_NAME;
END

-- List all misspelled columns (if any)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE COLUMN_NAME LIKE '%Biling%' OR COLUMN_NAME LIKE '%Commision%'
              OR COLUMN_NAME LIKE '%Mappping%' OR COLUMN_NAME LIKE '%Attachement%')
BEGIN
    PRINT '';
    PRINT '--- DETAILED COLUMN LIST ---';
    SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE COLUMN_NAME LIKE '%Biling%' OR COLUMN_NAME LIKE '%Commision%'
       OR COLUMN_NAME LIKE '%Mappping%' OR COLUMN_NAME LIKE '%Attachement%'
    ORDER BY TABLE_NAME, COLUMN_NAME;
END
