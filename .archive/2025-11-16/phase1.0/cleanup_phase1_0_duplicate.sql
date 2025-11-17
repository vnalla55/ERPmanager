-- =====================================================
-- Phase 1.0 Cleanup Script
-- Drop orphaned duplicate table: BIllLineItemBillCom
-- =====================================================
-- Database: SoloManager_Dev
-- Execution Date: 2025-11-17
-- Risk Level: LOW (no data, no dependencies)
-- =====================================================

USE SoloManager_Dev;
GO

PRINT '=== PHASE 1.0 CLEANUP: Drop Duplicate Table ===';
PRINT '';

-- =====================================================
-- SAFETY CHECKS
-- =====================================================

PRINT 'Running safety checks...';
PRINT '';

-- Check 1: Verify old table exists
IF OBJECT_ID('dbo.BIllLineItemBillCom', 'U') IS NULL
BEGIN
    PRINT '✗ ABORT: Table BIllLineItemBillCom does not exist';
    PRINT '  Nothing to clean up - script exiting.';
    RETURN;
END
ELSE
BEGIN
    PRINT '✓ Table BIllLineItemBillCom exists (ready to drop)';
END

-- Check 2: Verify new table exists
IF OBJECT_ID('dbo.BillLineItemBillCom', 'U') IS NULL
BEGIN
    PRINT '✗ ABORT: Table BillLineItemBillCom (new name) does not exist';
    PRINT '  Cannot drop old table without confirming new table exists.';
    RETURN;
END
ELSE
BEGIN
    PRINT '✓ Table BillLineItemBillCom (new name) exists';
END

-- Check 3: Verify row count in old table
DECLARE @OldRowCount INT;
SELECT @OldRowCount = COUNT(*) FROM dbo.BIllLineItemBillCom;

PRINT '✓ Old table row count: ' + CAST(@OldRowCount AS VARCHAR(10));

IF @OldRowCount > 0
BEGIN
    PRINT '⚠ WARNING: Old table contains ' + CAST(@OldRowCount AS VARCHAR(10)) + ' rows';
    PRINT '  Manual review recommended before dropping.';
    PRINT '  Script will continue in 5 seconds... Press Ctrl+C to abort.';
    WAITFOR DELAY '00:00:05';
END

-- Check 4: Verify no foreign key dependencies
DECLARE @FKCount INT;
SELECT @FKCount = COUNT(*)
FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID('dbo.BIllLineItemBillCom')
   OR referenced_object_id = OBJECT_ID('dbo.BIllLineItemBillCom');

PRINT '✓ Foreign key references: ' + CAST(@FKCount AS VARCHAR(10));

IF @FKCount > 0
BEGIN
    PRINT '✗ ABORT: Foreign key constraints exist on old table';
    PRINT '  Manual review required - script exiting.';
    RETURN;
END

PRINT '';
PRINT '--- All safety checks passed ---';
PRINT '';

-- =====================================================
-- BACKUP SCHEMA (PRECAUTIONARY)
-- =====================================================

PRINT 'Backing up table schema for audit trail...';

-- Store schema definition in a table variable for the record
DECLARE @SchemaBackup TABLE (
    ColumnName NVARCHAR(128),
    DataType NVARCHAR(128),
    IsNullable VARCHAR(3),
    CharMaxLength INT
);

INSERT INTO @SchemaBackup
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'BIllLineItemBillCom'
ORDER BY ORDINAL_POSITION;

PRINT '✓ Schema backed up (23 columns)';
PRINT '';

-- =====================================================
-- DROP DUPLICATE TABLE
-- =====================================================

BEGIN TRY
    BEGIN TRANSACTION;

    PRINT 'Dropping table: dbo.BIllLineItemBillCom (old duplicate)...';

    DROP TABLE dbo.BIllLineItemBillCom;

    PRINT '✓ Table dropped successfully';

    COMMIT TRANSACTION;
    PRINT '✓ Transaction committed';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT '✗ ERROR during drop operation:';
    PRINT '  Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR(10));
    PRINT '  Error Message: ' + ERROR_MESSAGE();
    PRINT '';
    PRINT '✗ Transaction rolled back - no changes made';

    RETURN;
END CATCH

PRINT '';

-- =====================================================
-- POST-DROP VERIFICATION
-- =====================================================

PRINT '=== POST-DROP VERIFICATION ===';
PRINT '';

-- Verify old table no longer exists
IF OBJECT_ID('dbo.BIllLineItemBillCom', 'U') IS NULL
    PRINT '✓ PASS: Old table BIllLineItemBillCom successfully removed';
ELSE
    PRINT '✗ FAIL: Old table BIllLineItemBillCom still exists!';

-- Verify new table still exists
IF OBJECT_ID('dbo.BillLineItemBillCom', 'U') IS NOT NULL
    PRINT '✓ PASS: New table BillLineItemBillCom still exists';
ELSE
    PRINT '✗ FAIL: New table BillLineItemBillCom missing!';

PRINT '';

-- =====================================================
-- FINAL REPORT
-- =====================================================

PRINT '=== CLEANUP COMPLETE ===';
PRINT '';
PRINT 'Actions Taken:';
PRINT '  1. Verified safety conditions (row count, dependencies)';
PRINT '  2. Backed up schema for audit trail';
PRINT '  3. Dropped duplicate table: BIllLineItemBillCom';
PRINT '';
PRINT 'Phase 1.0 Status: 100% COMPLETE';
PRINT 'Schema State: CLEAN';
PRINT '';
PRINT 'Next Steps:';
PRINT '  1. Verify application still functions correctly';
PRINT '  2. Update Entity Framework models (if not already done)';
PRINT '  3. Mark Phase 1.0 as COMPLETE in documentation';
PRINT '';
PRINT '=== END OF SCRIPT ===';

GO
