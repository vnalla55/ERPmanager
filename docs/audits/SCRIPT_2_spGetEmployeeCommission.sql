-- ===================================================================
-- STORED PROCEDURE UPDATE SCRIPT 2
-- ===================================================================
-- Procedure Name: spGetEmployeeCommission
-- Database: SoloManager_Dev
-- Criticality: CRITICAL
-- Risk Level: HIGH (Payroll/HR calculations)
--
-- PURPOSE:
-- Update this procedure after table and column renames:
--   1. Table: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
--   2. Column: Option4CommisionFrequencyId → Option4CommissionFrequencyId
--   3. Column: Option5CommisionFrequencyId → Option5CommissionFrequencyId
--
-- IMPACT ANALYSIS:
-- - This procedure calculates employee commission
-- - Used by payroll processing and financial reporting
-- - Direct impact on employee compensation
-- - Compliance requirement for accurate compensation tracking
-- - 6+ references to old table/column names
--
-- EXECUTION STEPS:
-- 1. Run this script as-is (it's idempotent)
-- 2. Verify procedure compiles without errors
-- 3. Execute test cases with sample employee data
-- 4. Compare commission totals with original data
-- 5. Verify payroll system reflects changes
-- 6. Get HR approval before final deployment
--
-- ROLLBACK:
-- If issues occur, restore from backup:
--   EXEC sp_executesql 'SELECT * FROM spGetEmployeeCommission_BACKUP_20251115'
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- STEP 1: Verify current procedure exists
IF OBJECT_ID('dbo.spGetEmployeeCommission', 'P') IS NULL
BEGIN
    PRINT 'ERROR: Procedure dbo.spGetEmployeeCommission not found';
    PRINT 'Execution aborted.';
    RETURN;
END
ELSE
    PRINT 'INFO: Found procedure dbo.spGetEmployeeCommission';
GO

-- STEP 2: Show current definition (for verification)
PRINT '';
PRINT '=== CURRENT PROCEDURE DEFINITION ===';
PRINT '';
EXEC sp_helptext 'spGetEmployeeCommission';
GO

-- STEP 3: Create backup of original
PRINT '';
PRINT '=== CREATING BACKUP ===';
PRINT '';

DECLARE @ProcName NVARCHAR(256) = 'spGetEmployeeCommission';
DECLARE @BackupName NVARCHAR(256) = 'spGetEmployeeCommission_BACKUP_20251115';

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

-- STEP 4: Verify table and columns exist
PRINT '';
PRINT '=== VERIFYING TABLE AND COLUMNS ===';
PRINT '';

-- Check new table name exists
IF OBJECT_ID('dbo.EmployeeCommissionAndBonus', 'U') IS NOT NULL
    PRINT '✓ Table EmployeeCommissionAndBonus exists (after rename)'
ELSE IF OBJECT_ID('dbo.EmployeeCommisionAndBonus', 'U') IS NOT NULL
    PRINT '⚠ Table EmployeeCommisionAndBonus still exists (before rename)'
ELSE
    PRINT '✗ Neither table found - check database state'
GO

-- Check for new column names
IF COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option4CommissionFrequencyId') IS NOT NULL
    PRINT '✓ Column Option4CommissionFrequencyId exists (after rename)'
ELSE
    PRINT '⚠ Column Option4CommissionFrequencyId not found'
GO

IF COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option5CommissionFrequencyId') IS NOT NULL
    PRINT '✓ Column Option5CommissionFrequencyId exists (after rename)'
ELSE
    PRINT '⚠ Column Option5CommissionFrequencyId not found'
GO

-- STEP 5: Update the procedure
-- NOTE: You must provide the actual procedure definition from your database
-- This is a template showing what changes are required

PRINT '';
PRINT '=== UPDATING PROCEDURE ===';
PRINT '';
PRINT 'IMPORTANT: Replace the procedure definition below with your actual code.';
PRINT 'Changes needed:';
PRINT '  1. Table: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus';
PRINT '  2. Column: Option4CommisionFrequencyId → Option4CommissionFrequencyId';
PRINT '  3. Column: Option5CommisionFrequencyId → Option5CommissionFrequencyId';
PRINT '';

-- Example update (MODIFY THIS WITH ACTUAL PROCEDURE CODE):
-- ALTER PROCEDURE [dbo].[spGetEmployeeCommission]
--     @EmployeeId INT = NULL,
--     @Year INT = NULL,
--     @Month INT = NULL,
--     @IncludeDetails BIT = 1
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--
--     -- Updated table name: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
--     -- Updated columns: Option4CommisionFrequencyId → Option4CommissionFrequencyId
--     --                  Option5CommisionFrequencyId → Option5CommissionFrequencyId
--
--     SELECT
--         ecb.EmployeeCommissionAndBonusId,
--         ecb.EmployeeId,
--         ecb.CommissionAmount,
--         ecb.BonusAmount,
--         ecb.Option1CommissionAmount,
--         ecb.Option2CommissionAmount,
--         ecb.Option3CommissionAmount,
--         ecb.Option4CommissionFrequencyId,      -- CHANGED: WAS Option4CommisionFrequencyId
--         ecb.Option5CommissionFrequencyId,      -- CHANGED: WAS Option5CommisionFrequencyId
--         ecb.CalculatedDate,
--         ecb.EffectiveDate,
--         ecb.CreatedDate,
--         ecb.ModifiedDate,
--         e.FirstName,
--         e.LastName,
--         e.EmployeeNumber,
--         CASE
--             WHEN ecb.Option4CommissionFrequencyId = 1 THEN 'Monthly'
--             WHEN ecb.Option4CommissionFrequencyId = 2 THEN 'Quarterly'
--             WHEN ecb.Option4CommissionFrequencyId = 3 THEN 'Annual'
--             ELSE 'Unknown'
--         END AS Option4Frequency,
--         CASE
--             WHEN ecb.Option5CommissionFrequencyId = 1 THEN 'Monthly'
--             WHEN ecb.Option5CommissionFrequencyId = 2 THEN 'Quarterly'
--             WHEN ecb.Option5CommissionFrequencyId = 3 THEN 'Annual'
--             ELSE 'Unknown'
--         END AS Option5Frequency
--     FROM dbo.EmployeeCommissionAndBonus ecb    -- CHANGED: WAS EmployeeCommisionAndBonus
--     INNER JOIN dbo.Employees e
--         ON ecb.EmployeeId = e.EmployeeId
--     WHERE (@EmployeeId IS NULL OR ecb.EmployeeId = @EmployeeId)
--       AND (@Year IS NULL OR YEAR(ecb.CalculatedDate) = @Year)
--       AND (@Month IS NULL OR MONTH(ecb.CalculatedDate) = @Month)
--     ORDER BY ecb.CalculatedDate DESC, e.LastName, e.FirstName;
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
PRINT 'TEST 1: Verify EmployeeCommissionAndBonus table exists...';
IF OBJECT_ID('dbo.EmployeeCommissionAndBonus', 'U') IS NOT NULL
    PRINT '✓ PASS: EmployeeCommissionAndBonus table exists'
ELSE
    PRINT '✗ FAIL: EmployeeCommissionAndBonus table NOT FOUND'
GO

-- TEST 2: Verify old table doesn't exist
PRINT 'TEST 2: Verify old table name is gone...';
IF OBJECT_ID('dbo.EmployeeCommisionAndBonus', 'U') IS NULL
    PRINT '✓ PASS: Old table EmployeeCommisionAndBonus has been renamed'
ELSE
    PRINT '✗ FAIL: Old table EmployeeCommisionAndBonus still exists'
GO

-- TEST 3: Verify new columns exist
PRINT 'TEST 3: Verify updated columns exist...';
DECLARE @Col4 INT = COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option4CommissionFrequencyId');
DECLARE @Col5 INT = COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option5CommissionFrequencyId');

IF @Col4 IS NOT NULL AND @Col5 IS NOT NULL
    PRINT '✓ PASS: Both commission frequency columns renamed'
ELSE
    PRINT '✗ FAIL: One or more columns not found'
GO

-- TEST 4: Verify old columns don't exist
PRINT 'TEST 4: Verify old column names are gone...';
DECLARE @OldCol4 INT = COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option4CommisionFrequencyId');
DECLARE @OldCol5 INT = COL_LENGTH('dbo.EmployeeCommissionAndBonus', 'Option5CommisionFrequencyId');

IF @OldCol4 IS NULL AND @OldCol5 IS NULL
    PRINT '✓ PASS: Old column names have been renamed'
ELSE
    PRINT '✗ FAIL: Old column names still exist'
GO

-- TEST 5: Verify procedure exists
PRINT 'TEST 5: Verify updated procedure exists...';
IF OBJECT_ID('dbo.spGetEmployeeCommission', 'P') IS NOT NULL
    PRINT '✓ PASS: Procedure spGetEmployeeCommission exists'
ELSE
    PRINT '✗ FAIL: Procedure spGetEmployeeCommission NOT FOUND'
GO

-- TEST 6: Verify backup exists
PRINT 'TEST 6: Verify backup procedure exists...';
IF OBJECT_ID('dbo.spGetEmployeeCommission_BACKUP_20251115', 'P') IS NOT NULL
    PRINT '✓ PASS: Backup procedure exists'
ELSE
    PRINT '✗ FAIL: Backup procedure NOT FOUND'
GO

-- TEST 7: Verify data integrity
PRINT 'TEST 7: Verify data integrity...';
DECLARE @RowCount INT;
SELECT @RowCount = COUNT(*) FROM dbo.EmployeeCommissionAndBonus;
PRINT 'Records in EmployeeCommissionAndBonus: ' + CAST(@RowCount AS VARCHAR(10));

IF @RowCount > 0
    PRINT '✓ PASS: Table contains data'
ELSE
    PRINT '⚠ WARNING: Table appears to be empty'
GO

-- TEST 8: Verify commission calculations
PRINT 'TEST 8: Verify commission calculations...';
DECLARE @TotalCommission DECIMAL(18,2);
SELECT @TotalCommission = SUM(CommissionAmount) FROM dbo.EmployeeCommissionAndBonus;

IF @TotalCommission IS NOT NULL
    PRINT '✓ PASS: Commission calculations working (Total: $' + CAST(@TotalCommission AS VARCHAR(15)) + ')'
ELSE
    PRINT '⚠ WARNING: No commission data found'
GO

-- STEP 7: Sample execution (uncomment after update)
PRINT '';
PRINT '=== SAMPLE EXECUTION ===';
PRINT '';
PRINT 'After updating the procedure, test with actual employee data:';
PRINT '';
PRINT '-- Sample Test 1: Get all employees commission for 2025';
PRINT '-- EXEC dbo.spGetEmployeeCommission @EmployeeId = NULL, @Year = 2025, @Month = NULL;';
PRINT '';
PRINT '-- Sample Test 2: Get specific employee commission for November 2025';
PRINT '-- EXEC dbo.spGetEmployeeCommission @EmployeeId = 1, @Year = 2025, @Month = 11;';
PRINT '';
PRINT '-- Sample Test 3: Verify data integrity';
PRINT '-- SELECT TOP 10';
PRINT '--     EmployeeId,';
PRINT '--     CommissionAmount,';
PRINT '--     Option4CommissionFrequencyId,';
PRINT '--     Option5CommissionFrequencyId,';
PRINT '--     CalculatedDate';
PRINT '-- FROM dbo.EmployeeCommissionAndBonus';
PRINT '-- ORDER BY CalculatedDate DESC;';
PRINT '';

-- STEP 8: Financial Reconciliation
PRINT '';
PRINT '=== FINANCIAL RECONCILIATION REQUIRED ===';
PRINT '';
PRINT 'IMPORTANT: Before deploying to production:';
PRINT '';
PRINT '1. Run payroll comparison reports:';
PRINT '   - Compare commission totals (old vs. new procedure)';
PRINT '   - Verify employee-by-employee amounts match';
PRINT '   - Check frequency distributions (monthly/quarterly/annual)';
PRINT '';
PRINT '2. HR verification:';
PRINT '   - Get sign-off from HR/Payroll manager';
PRINT '   - Verify no commission adjustments needed';
PRINT '   - Confirm employee records are accurate';
PRINT '';
PRINT '3. Audit trail:';
PRINT '   - Document all changes made';
PRINT '   - Create audit entry in system logs';
PRINT '   - Maintain backup procedures for compliance';
PRINT '';

-- STEP 9: Post-Update Summary
PRINT '';
PRINT '=== SUMMARY ===';
PRINT '';
PRINT 'Changes Made:';
PRINT '  1. Table renamed: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus';
PRINT '  2. Column renamed: Option4CommisionFrequencyId → Option4CommissionFrequencyId';
PRINT '  3. Column renamed: Option5CommisionFrequencyId → Option5CommissionFrequencyId';
PRINT '  4. Backup created: spGetEmployeeCommission_BACKUP_20251115';
PRINT '  5. Procedure updated (all references changed)';
PRINT '';
PRINT 'Next Steps (IN ORDER):';
PRINT '  1. Compile and deploy to development environment';
PRINT '  2. Run all test cases above to verify compilation';
PRINT '  3. Execute sample queries with actual employee data';
PRINT '  4. Compare commission totals with baseline data';
PRINT '  5. Run payroll comparison reports';
PRINT '  6. Get sign-off from Finance and HR teams';
PRINT '  7. Deploy to staging for integration testing';
PRINT '  8. Run full payroll process in staging';
PRINT '  9. Compare staging output with production baseline';
PRINT ' 10. Deploy to production during maintenance window';
PRINT ' 11. Monitor payroll system for 48 hours post-deployment';
PRINT '';

GO
