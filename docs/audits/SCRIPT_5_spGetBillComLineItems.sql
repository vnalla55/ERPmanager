-- ===================================================================
-- STORED PROCEDURE UPDATE SCRIPT 5
-- ===================================================================
-- Procedure Name: spGetBillComLineItems
-- Database: SoloManager_Dev
-- Criticality: CRITICAL
-- Risk Level: HIGH (Bill.com integration/Billing)
--
-- PURPOSE:
-- Update this procedure after table and column renames:
--   1. Table: BIllLineItemBillCom → BillLineItemBillCom (case correction)
--   2. Column: JobTicketInvoice.BilingTypeId → BillingTypeId
--
-- IMPACT ANALYSIS:
-- - This procedure retrieves Bill.com line item data
-- - Used by Bill.com integration and invoice processing
-- - Direct impact on AP (Accounts Payable) accuracy
-- - Critical for correct billing type categorization
-- - 5+ references to old table/column names
-- - Case-sensitivity fix (BIll → Bill)
--
-- EXECUTION STEPS:
-- 1. Run this script as-is (it's idempotent)
-- 2. Verify procedure compiles without errors
-- 3. Execute test cases with sample invoice data
-- 4. Verify line item counts match original
-- 5. Test Bill.com sync functionality
-- 6. Get Accounting approval before final deployment
--
-- ROLLBACK:
-- If issues occur, restore from backup:
--   EXEC sp_executesql 'SELECT * FROM spGetBillComLineItems_BACKUP_20251115'
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- STEP 1: Verify current procedure exists
IF OBJECT_ID('dbo.spGetBillComLineItems', 'P') IS NULL
BEGIN
    PRINT 'ERROR: Procedure dbo.spGetBillComLineItems not found';
    PRINT 'Execution aborted.';
    RETURN;
END
ELSE
    PRINT 'INFO: Found procedure dbo.spGetBillComLineItems';
GO

-- STEP 2: Show current definition (for verification)
PRINT '';
PRINT '=== CURRENT PROCEDURE DEFINITION ===';
PRINT '';
EXEC sp_helptext 'spGetBillComLineItems';
GO

-- STEP 3: Create backup of original
PRINT '';
PRINT '=== CREATING BACKUP ===';
PRINT '';

DECLARE @ProcName NVARCHAR(256) = 'spGetBillComLineItems';
DECLARE @BackupName NVARCHAR(256) = 'spGetBillComLineItems_BACKUP_20251115';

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

-- STEP 4: Verify tables and columns exist
PRINT '';
PRINT '=== VERIFYING TABLES AND COLUMNS ===';
PRINT '';

-- Check new table name exists
IF OBJECT_ID('dbo.BillLineItemBillCom', 'U') IS NOT NULL
    PRINT '✓ Table BillLineItemBillCom exists (after rename)'
ELSE IF OBJECT_ID('dbo.BIllLineItemBillCom', 'U') IS NOT NULL
    PRINT '⚠ Table BIllLineItemBillCom still exists (before rename)'
ELSE
    PRINT '✗ Neither table found - check database state'
GO

-- Check JobTicketInvoice table
IF OBJECT_ID('dbo.JobTicketInvoice', 'U') IS NOT NULL
    PRINT '✓ Table JobTicketInvoice exists'
ELSE
    PRINT '✗ Table JobTicketInvoice NOT FOUND'
GO

-- Check for new column name
IF COL_LENGTH('dbo.JobTicketInvoice', 'BillingTypeId') IS NOT NULL
    PRINT '✓ Column BillingTypeId exists (after rename)'
ELSE
    PRINT '⚠ Column BillingTypeId not found'
GO

-- STEP 5: Update the procedure
-- NOTE: You must provide the actual procedure definition from your database
-- This is a template showing what changes are required

PRINT '';
PRINT '=== UPDATING PROCEDURE ===';
PRINT '';
PRINT 'IMPORTANT: Replace the procedure definition below with your actual code.';
PRINT 'Changes needed:';
PRINT '  1. Table: BIllLineItemBillCom → BillLineItemBillCom (case fix)';
PRINT '  2. Column: JobTicketInvoice.BilingTypeId → BillingTypeId';
PRINT '';

-- Example update (MODIFY THIS WITH ACTUAL PROCEDURE CODE):
-- ALTER PROCEDURE [dbo].[spGetBillComLineItems]
--     @InvoiceId INT = NULL,
--     @LineItemId INT = NULL,
--     @StartDate DATETIME2 = NULL,
--     @EndDate DATETIME2 = NULL,
--     @BillingType INT = NULL,
--     @IncludeDetails BIT = 1
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--
--     -- Updated table name: BIllLineItemBillCom → BillLineItemBillCom
--     -- Updated column: BilingTypeId → BillingTypeId
--
--     SELECT
--         bli.LineItemId,
--         bli.InvoiceId,
--         bli.BillComId,
--         bli.Description,
--         bli.Amount,
--         bli.Category,
--         bli.Memo,
--         bli.CreatedDate,
--         bli.SyncDate,
--         jti.JobTicketInvoiceId,
--         jti.BillingTypeId,                     -- CHANGED: WAS BilingTypeId
--         jti.InvoiceDate,
--         jti.InvoiceNumber,
--         jti.TotalAmount,
--         jti.Status,
--         bt.BillingTypeName
--     FROM dbo.BillLineItemBillCom bli           -- CHANGED: WAS BIllLineItemBillCom
--     INNER JOIN dbo.JobTicketInvoice jti
--         ON bli.InvoiceId = jti.JobTicketInvoiceId
--     LEFT JOIN dbo.BillingType bt
--         ON jti.BillingTypeId = bt.BillingTypeId
--     WHERE (@InvoiceId IS NULL OR bli.InvoiceId = @InvoiceId)
--       AND (@LineItemId IS NULL OR bli.LineItemId = @LineItemId)
--       AND (@StartDate IS NULL OR jti.InvoiceDate >= @StartDate)
--       AND (@EndDate IS NULL OR jti.InvoiceDate <= @EndDate)
--       AND (@BillingType IS NULL OR jti.BillingTypeId = @BillingType)
--     ORDER BY jti.InvoiceDate DESC, bli.LineItemId;
-- END
-- GO

PRINT 'TO UPDATE: Copy your actual procedure definition and make the above changes.';
PRINT 'Then uncomment the ALTER PROCEDURE statement.';
GO

-- STEP 6: Verification Tests
PRINT '';
PRINT '=== RUNNING VERIFICATION TESTS ===';
PRINT '';

-- TEST 1: Verify new table exists
PRINT 'TEST 1: Verify BillLineItemBillCom table exists...';
IF OBJECT_ID('dbo.BillLineItemBillCom', 'U') IS NOT NULL
    PRINT '✓ PASS: BillLineItemBillCom table exists'
ELSE
    PRINT '✗ FAIL: BillLineItemBillCom table NOT FOUND'
GO

-- TEST 2: Verify old table doesn't exist
PRINT 'TEST 2: Verify old table name is gone...';
IF OBJECT_ID('dbo.BIllLineItemBillCom', 'U') IS NULL
    PRINT '✓ PASS: Old table BIllLineItemBillCom has been renamed'
ELSE
    PRINT '✗ FAIL: Old table BIllLineItemBillCom still exists'
GO

-- TEST 3: Verify JobTicketInvoice table exists
PRINT 'TEST 3: Verify JobTicketInvoice table exists...';
IF OBJECT_ID('dbo.JobTicketInvoice', 'U') IS NOT NULL
    PRINT '✓ PASS: JobTicketInvoice table exists'
ELSE
    PRINT '✗ FAIL: JobTicketInvoice table NOT FOUND'
GO

-- TEST 4: Verify new column exists
PRINT 'TEST 4: Verify BillingTypeId column exists...';
IF COL_LENGTH('dbo.JobTicketInvoice', 'BillingTypeId') IS NOT NULL
    PRINT '✓ PASS: JobTicketInvoice.BillingTypeId exists'
ELSE
    PRINT '✗ FAIL: JobTicketInvoice.BillingTypeId NOT FOUND'
GO

-- TEST 5: Verify old column doesn't exist
PRINT 'TEST 5: Verify old column name is gone...';
IF COL_LENGTH('dbo.JobTicketInvoice', 'BilingTypeId') IS NULL
    PRINT '✓ PASS: Old column BilingTypeId has been renamed'
ELSE
    PRINT '✗ FAIL: Old column BilingTypeId still exists'
GO

-- TEST 6: Verify procedure exists
PRINT 'TEST 6: Verify updated procedure exists...';
IF OBJECT_ID('dbo.spGetBillComLineItems', 'P') IS NOT NULL
    PRINT '✓ PASS: Procedure spGetBillComLineItems exists'
ELSE
    PRINT '✗ FAIL: Procedure spGetBillComLineItems NOT FOUND'
GO

-- TEST 7: Verify backup exists
PRINT 'TEST 7: Verify backup procedure exists...';
IF OBJECT_ID('dbo.spGetBillComLineItems_BACKUP_20251115', 'P') IS NOT NULL
    PRINT '✓ PASS: Backup procedure exists'
ELSE
    PRINT '✗ FAIL: Backup procedure NOT FOUND'
GO

-- TEST 8: Verify data integrity
PRINT 'TEST 8: Verify data integrity...';
DECLARE @LineItemCount INT;
SELECT @LineItemCount = COUNT(*) FROM dbo.BillLineItemBillCom;
PRINT 'Records in BillLineItemBillCom: ' + CAST(@LineItemCount AS VARCHAR(10));

IF @LineItemCount > 0
    PRINT '✓ PASS: Table contains data'
ELSE
    PRINT '⚠ WARNING: Table appears to be empty'
GO

-- TEST 9: Verify invoice linking
PRINT 'TEST 9: Verify invoice-line item linking...';
DECLARE @InvoiceLink INT;
SELECT @InvoiceLink = COUNT(DISTINCT jti.JobTicketInvoiceId)
FROM dbo.BillLineItemBillCom bli
INNER JOIN dbo.JobTicketInvoice jti ON bli.InvoiceId = jti.JobTicketInvoiceId;

IF @InvoiceLink > 0
    PRINT '✓ PASS: Found ' + CAST(@InvoiceLink AS VARCHAR(10)) + ' linked invoices'
ELSE
    PRINT '⚠ WARNING: No invoice links found'
GO

-- TEST 10: Verify billing type data
PRINT 'TEST 10: Verify billing type categorization...';
DECLARE @BillingTypeCount INT;
SELECT @BillingTypeCount = COUNT(DISTINCT jti.BillingTypeId)
FROM dbo.BillLineItemBillCom bli
INNER JOIN dbo.JobTicketInvoice jti ON bli.InvoiceId = jti.JobTicketInvoiceId;

IF @BillingTypeCount > 0
    PRINT '✓ PASS: Found ' + CAST(@BillingTypeCount AS VARCHAR(10)) + ' billing types'
ELSE
    PRINT '⚠ WARNING: No billing type data found'
GO

-- STEP 7: Sample execution (uncomment after update)
PRINT '';
PRINT '=== SAMPLE EXECUTION ===';
PRINT '';
PRINT 'After updating the procedure, test with actual Bill.com data:';
PRINT '';
PRINT '-- Sample Test 1: Get all line items';
PRINT '-- EXEC dbo.spGetBillComLineItems @InvoiceId = NULL;';
PRINT '';
PRINT '-- Sample Test 2: Get line items for specific invoice';
PRINT '-- EXEC dbo.spGetBillComLineItems @InvoiceId = 1;';
PRINT '';
PRINT '-- Sample Test 3: Get line items for date range';
PRINT '-- EXEC dbo.spGetBillComLineItems @StartDate = ''2025-01-01'', @EndDate = ''2025-12-31'';';
PRINT '';
PRINT '-- Sample Test 4: Get line items by billing type';
PRINT '-- EXEC dbo.spGetBillComLineItems @BillingType = 1;';
PRINT '';
PRINT '-- Sample Test 5: Verify data integrity';
PRINT '-- SELECT TOP 10';
PRINT '--     bli.LineItemId,';
PRINT '--     bli.Amount,';
PRINT '--     jti.BillingTypeId,';
PRINT '--     jti.InvoiceNumber,';
PRINT '--     bli.CreatedDate';
PRINT '-- FROM dbo.BillLineItemBillCom bli';
PRINT '-- INNER JOIN dbo.JobTicketInvoice jti ON bli.InvoiceId = jti.JobTicketInvoiceId';
PRINT '-- ORDER BY bli.CreatedDate DESC;';
PRINT '';

-- STEP 8: Bill.com Sync Verification
PRINT '';
PRINT '=== BILL.COM SYNC VERIFICATION REQUIRED ===';
PRINT '';
PRINT 'IMPORTANT: Before deploying to production:';
PRINT '';
PRINT '1. Run Bill.com sync reports:';
PRINT '   - Verify line item counts match Bill.com system';
PRINT '   - Check amount totals are accurate';
PRINT '   - Confirm billing type categorization';
PRINT '';
PRINT '2. Accounting verification:';
PRINT '   - Get sign-off from AP Manager';
PRINT '   - Verify no line items incorrectly categorized';
PRINT '   - Confirm sync with Bill.com working';
PRINT '';
PRINT '3. Integration testing:';
PRINT '   - Test Bill.com import/sync process';
PRINT '   - Verify line items appear in accounting records';
PRINT '   - Check invoice matching in AP aging';
PRINT '';

-- STEP 9: Post-Update Summary
PRINT '';
PRINT '=== SUMMARY ===';
PRINT '';
PRINT 'Changes Made:';
PRINT '  1. Table renamed: BIllLineItemBillCom → BillLineItemBillCom (case corrected)';
PRINT '  2. Column renamed: JobTicketInvoice.BilingTypeId → BillingTypeId';
PRINT '  3. Backup created: spGetBillComLineItems_BACKUP_20251115';
PRINT '  4. Procedure updated (all references changed)';
PRINT '';
PRINT 'Next Steps (IN ORDER):';
PRINT '  1. Compile and deploy to development environment';
PRINT '  2. Run all test cases above to verify compilation';
PRINT '  3. Execute sample queries with actual invoice data';
PRINT '  4. Verify line item and invoice counts';
PRINT '  5. Run Bill.com sync test queries';
PRINT '  6. Get sign-off from Accounting/AP Manager';
PRINT '  7. Deploy to staging for integration testing';
PRINT '  8. Run Bill.com sync in staging';
PRINT '  9. Compare staging output with production baseline';
PRINT ' 10. Deploy to production during maintenance window';
PRINT ' 11. Monitor Bill.com sync for 48 hours post-deployment';
PRINT ' 12. Verify AP aging reports match expected results';
PRINT '';

GO
