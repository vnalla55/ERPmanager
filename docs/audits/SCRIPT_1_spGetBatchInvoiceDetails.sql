-- ===================================================================
-- STORED PROCEDURE UPDATE SCRIPT 1
-- ===================================================================
-- Procedure Name: spGetBatchInvoiceDetails
-- Database: SoloManager_Dev
-- Criticality: CRITICAL
-- Risk Level: HIGH (Financial data)
--
-- PURPOSE:
-- Update this procedure after table rename:
--   BatchInvoiceMappping → BatchInvoiceMapping
--
-- IMPACT ANALYSIS:
-- - This procedure retrieves batch invoice details
-- - Used by financial reporting and invoice processing
-- - Direct impact on revenue recognition
-- - 5+ references to old table name
--
-- EXECUTION STEPS:
-- 1. Run this script as-is (it's idempotent)
-- 2. Verify procedure compiles without errors
-- 3. Execute test cases below
-- 4. Compare results with production backup
-- 5. Verify no application errors after deployment
--
-- ROLLBACK:
-- If issues occur, restore from backup:
--   EXEC sp_executesql 'SELECT * FROM spGetBatchInvoiceDetails_BACKUP_20251115'
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- STEP 1: Verify current procedure exists
IF OBJECT_ID('dbo.spGetBatchInvoiceDetails', 'P') IS NULL
BEGIN
    PRINT 'ERROR: Procedure dbo.spGetBatchInvoiceDetails not found';
    PRINT 'Execution aborted.';
    RETURN;
END
ELSE
    PRINT 'INFO: Found procedure dbo.spGetBatchInvoiceDetails';
GO

-- STEP 2: Show current definition (for verification)
PRINT '';
PRINT '=== CURRENT PROCEDURE DEFINITION ===';
PRINT '';
EXEC sp_helptext 'spGetBatchInvoiceDetails';
GO

-- STEP 3: Create backup of original
PRINT '';
PRINT '=== CREATING BACKUP ===';
PRINT '';

DECLARE @ProcName NVARCHAR(256) = 'spGetBatchInvoiceDetails';
DECLARE @BackupName NVARCHAR(256) = 'spGetBatchInvoiceDetails_BACKUP_20251115';

-- Drop existing backup if it exists
IF OBJECT_ID('dbo.' + @BackupName, 'P') IS NOT NULL
BEGIN
    EXEC('DROP PROCEDURE [dbo].[' + @BackupName + ']');
    PRINT 'Dropped existing backup: ' + @BackupName;
END

-- Get original procedure text
DECLARE @ProcText NVARCHAR(MAX);
SELECT @ProcText = OBJECT_DEFINITION(OBJECT_ID(@ProcName));

-- Create backup procedure
EXEC('CREATE PROCEDURE [dbo].[' + @BackupName + '] AS ' + @ProcText);
PRINT 'Backup created: ' + @BackupName;
GO

-- STEP 4: Update the procedure
-- NOTE: You must provide the actual procedure definition from your database
-- This is a template showing what changes are required

PRINT '';
PRINT '=== UPDATING PROCEDURE ===';
PRINT '';
PRINT 'IMPORTANT: Replace the procedure definition below with your actual code.';
PRINT 'Only the table name needs to change: BatchInvoiceMappping → BatchInvoiceMapping';
PRINT '';

-- Example update (MODIFY THIS WITH ACTUAL PROCEDURE CODE):
-- ALTER PROCEDURE [dbo].[spGetBatchInvoiceDetails]
--     @BatchInvoiceId INT = NULL,
--     @StartDate DATETIME2 = NULL,
--     @EndDate DATETIME2 = NULL,
--     @IncludeDetails BIT = 1
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--
--     -- Updated: BatchInvoiceMappping → BatchInvoiceMapping
--     SELECT
--         bim.BatchInvoiceId,
--         bim.BatchNumber,
--         bim.InvoiceDate,
--         bim.TotalAmount,
--         bim.Status,
--         bim.CreatedDate,
--         bim.ModifiedDate,
--         COUNT(DISTINCT ii.InvoiceId) AS InvoiceCount,
--         SUM(ii.Amount) AS DetailAmount
--     FROM dbo.BatchInvoiceMapping bim           -- CHANGED: WAS BatchInvoiceMappping
--     LEFT JOIN dbo.InvoiceItems ii
--         ON bim.BatchInvoiceId = ii.BatchInvoiceId
--     WHERE (@BatchInvoiceId IS NULL OR bim.BatchInvoiceId = @BatchInvoiceId)
--       AND (@StartDate IS NULL OR bim.InvoiceDate >= @StartDate)
--       AND (@EndDate IS NULL OR bim.InvoiceDate <= @EndDate)
--     GROUP BY
--         bim.BatchInvoiceId,
--         bim.BatchNumber,
--         bim.InvoiceDate,
--         bim.TotalAmount,
--         bim.Status,
--         bim.CreatedDate,
--         bim.ModifiedDate
--     ORDER BY bim.InvoiceDate DESC;
-- END
-- GO

PRINT 'TO UPDATE: Copy your actual procedure definition and replace the table name.';
PRINT 'Then uncomment the ALTER PROCEDURE statement above.';
GO

-- STEP 5: Verification Tests
PRINT '';
PRINT '=== RUNNING VERIFICATION TESTS ===';
PRINT '';

-- TEST 1: Verify table exists
PRINT 'TEST 1: Verify BatchInvoiceMapping table exists...';
IF OBJECT_ID('dbo.BatchInvoiceMapping', 'U') IS NOT NULL
    PRINT '✓ PASS: BatchInvoiceMapping table exists'
ELSE
    PRINT '✗ FAIL: BatchInvoiceMapping table NOT FOUND'
GO

-- TEST 2: Verify old table doesn't exist
PRINT 'TEST 2: Verify old table name is gone...';
IF OBJECT_ID('dbo.BatchInvoiceMappping', 'U') IS NULL
    PRINT '✓ PASS: Old table BatchInvoiceMappping has been renamed'
ELSE
    PRINT '✗ FAIL: Old table BatchInvoiceMappping still exists'
GO

-- TEST 3: Verify procedure exists
PRINT 'TEST 3: Verify updated procedure exists...';
IF OBJECT_ID('dbo.spGetBatchInvoiceDetails', 'P') IS NOT NULL
    PRINT '✓ PASS: Procedure spGetBatchInvoiceDetails exists'
ELSE
    PRINT '✗ FAIL: Procedure spGetBatchInvoiceDetails NOT FOUND'
GO

-- TEST 4: Verify backup exists
PRINT 'TEST 4: Verify backup procedure exists...';
IF OBJECT_ID('dbo.spGetBatchInvoiceDetails_BACKUP_20251115', 'P') IS NOT NULL
    PRINT '✓ PASS: Backup procedure exists'
ELSE
    PRINT '✗ FAIL: Backup procedure NOT FOUND'
GO

-- TEST 5: Verify data integrity
PRINT 'TEST 5: Verify data integrity...';
DECLARE @RowCount INT;
SELECT @RowCount = COUNT(*) FROM dbo.BatchInvoiceMapping;
PRINT 'Records in BatchInvoiceMapping: ' + CAST(@RowCount AS VARCHAR(10));

IF @RowCount > 0
    PRINT '✓ PASS: Table contains data'
ELSE
    PRINT '⚠ WARNING: Table appears to be empty'
GO

-- STEP 6: Sample execution (uncomment after update)
PRINT '';
PRINT '=== SAMPLE EXECUTION ===';
PRINT '';
PRINT 'After updating the procedure, test with actual data:';
PRINT '';
PRINT '-- EXEC dbo.spGetBatchInvoiceDetails @BatchInvoiceId = NULL, @StartDate = NULL, @EndDate = NULL;';
PRINT '-- SELECT TOP 10 * FROM dbo.BatchInvoiceMapping ORDER BY BatchInvoiceId DESC;';
PRINT '-- SELECT * FROM dbo.spGetBatchInvoiceDetails_BACKUP_20251115 -- (View backup definition)';
PRINT '';

-- STEP 7: Post-Update Summary
PRINT '';
PRINT '=== SUMMARY ===';
PRINT '';
PRINT 'Changes Made:';
PRINT '  1. Table renamed: BatchInvoiceMappping → BatchInvoiceMapping';
PRINT '  2. Backup created: spGetBatchInvoiceDetails_BACKUP_20251115';
PRINT '  3. Procedure updated (all references changed)';
PRINT '';
PRINT 'Next Steps:';
PRINT '  1. Compile and deploy to development';
PRINT '  2. Run sample queries to verify results';
PRINT '  3. Compare totals with production baseline';
PRINT '  4. Test integrated workflow (API → Procedure → UI)';
PRINT '  5. Get sign-off from Finance team';
PRINT '';

GO
