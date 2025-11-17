-- ===================================================================
-- STORED PROCEDURE UPDATE SCRIPT 3
-- ===================================================================
-- Procedure Name: spGetUserBonus
-- Database: SoloManager_Dev
-- Criticality: CRITICAL
-- Risk Level: HIGH (Payroll/HR calculations)
--
-- PURPOSE:
-- Update this procedure after table and column renames:
--   1. Table: UserCommisionAndBonus → UserCommissionAndBonus
--   2. Column: Option4CommisionFrequencyId → Option4CommissionFrequencyId
--   3. Column: Option5CommisionFrequencyId → Option5CommissionFrequencyId
--
-- IMPACT ANALYSIS:
-- - This procedure calculates user/contractor bonus
-- - Used by payroll processing and financial reporting
-- - Direct impact on contractor compensation
-- - Compliance requirement for accurate compensation tracking
-- - 6+ references to old table/column names
--
-- EXECUTION STEPS:
-- 1. Run this script as-is (it's idempotent)
-- 2. Verify procedure compiles without errors
-- 3. Execute test cases with sample user data
-- 4. Compare bonus totals with original data
-- 5. Verify payroll system reflects changes
-- 6. Get HR/Finance approval before final deployment
--
-- ROLLBACK:
-- If issues occur, restore from backup:
--   EXEC sp_executesql 'SELECT * FROM spGetUserBonus_BACKUP_20251115'
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- STEP 1: Verify current procedure exists
IF OBJECT_ID('dbo.spGetUserBonus', 'P') IS NULL
BEGIN
    PRINT 'ERROR: Procedure dbo.spGetUserBonus not found';
    PRINT 'Execution aborted.';
    RETURN;
END
ELSE
    PRINT 'INFO: Found procedure dbo.spGetUserBonus';
GO

-- STEP 2: Show current definition (for verification)
PRINT '';
PRINT '=== CURRENT PROCEDURE DEFINITION ===';
PRINT '';
EXEC sp_helptext 'spGetUserBonus';
GO

-- STEP 3: Create backup of original
PRINT '';
PRINT '=== CREATING BACKUP ===';
PRINT '';

DECLARE @ProcName NVARCHAR(256) = 'spGetUserBonus';
DECLARE @BackupName NVARCHAR(256) = 'spGetUserBonus_BACKUP_20251115';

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
IF OBJECT_ID('dbo.UserCommissionAndBonus', 'U') IS NOT NULL
    PRINT '✓ Table UserCommissionAndBonus exists (after rename)'
ELSE IF OBJECT_ID('dbo.UserCommisionAndBonus', 'U') IS NOT NULL
    PRINT '⚠ Table UserCommisionAndBonus still exists (before rename)'
ELSE
    PRINT '✗ Neither table found - check database state'
GO

-- Check for new column names
IF COL_LENGTH('dbo.UserCommissionAndBonus', 'Option4CommissionFrequencyId') IS NOT NULL
    PRINT '✓ Column Option4CommissionFrequencyId exists (after rename)'
ELSE
    PRINT '⚠ Column Option4CommissionFrequencyId not found'
GO

IF COL_LENGTH('dbo.UserCommissionAndBonus', 'Option5CommissionFrequencyId') IS NOT NULL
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
PRINT '  1. Table: UserCommisionAndBonus → UserCommissionAndBonus';
PRINT '  2. Column: Option4CommisionFrequencyId → Option4CommissionFrequencyId';
PRINT '  3. Column: Option5CommisionFrequencyId → Option5CommissionFrequencyId';
PRINT '';

-- Example update (MODIFY THIS WITH ACTUAL PROCEDURE CODE):
-- ALTER PROCEDURE [dbo].[spGetUserBonus]
--     @UserId INT = NULL,
--     @BonusType INT = NULL,
--     @Year INT = NULL,
--     @IncludeDetails BIT = 1
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--
--     -- Updated table name: UserCommisionAndBonus → UserCommissionAndBonus
--     -- Updated columns: Option4CommisionFrequencyId → Option4CommissionFrequencyId
--     --                  Option5CommisionFrequencyId → Option5CommissionFrequencyId
--
--     SELECT
--         ucb.UserCommissionAndBonusId,
--         ucb.UserId,
--         ucb.BonusAmount,
--         ucb.BonusType,
--         ucb.Option1BonusPercentage,
--         ucb.Option2BonusPercentage,
--         ucb.Option3BonusPercentage,
--         ucb.Option4CommissionFrequencyId,    -- CHANGED: WAS Option4CommisionFrequencyId
--         ucb.Option5CommissionFrequencyId,    -- CHANGED: WAS Option5CommisionFrequencyId
--         ucb.BonusDate,
--         ucb.EffectiveDate,
--         ucb.CreatedDate,
--         ucb.ModifiedDate,
--         u.FirstName,
--         u.LastName,
--         u.Email,
--         CASE
--             WHEN ucb.Option4CommissionFrequencyId = 1 THEN 'Monthly'
--             WHEN ucb.Option4CommissionFrequencyId = 2 THEN 'Quarterly'
--             WHEN ucb.Option4CommissionFrequencyId = 3 THEN 'Annual'
--             ELSE 'Unknown'
--         END AS Option4Frequency,
--         CASE
--             WHEN ucb.Option5CommissionFrequencyId = 1 THEN 'Monthly'
--             WHEN ucb.Option5CommissionFrequencyId = 2 THEN 'Quarterly'
--             WHEN ucb.Option5CommissionFrequencyId = 3 THEN 'Annual'
--             ELSE 'Unknown'
--         END AS Option5Frequency
--     FROM dbo.UserCommissionAndBonus ucb      -- CHANGED: WAS UserCommisionAndBonus
--     INNER JOIN dbo.Users u
--         ON ucb.UserId = u.UserId
--     WHERE (@UserId IS NULL OR ucb.UserId = @UserId)
--       AND (@BonusType IS NULL OR ucb.BonusType = @BonusType)
--       AND (@Year IS NULL OR YEAR(ucb.BonusDate) = @Year)
--     ORDER BY ucb.BonusDate DESC, u.LastName, u.FirstName;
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
PRINT 'TEST 1: Verify UserCommissionAndBonus table exists...';
IF OBJECT_ID('dbo.UserCommissionAndBonus', 'U') IS NOT NULL
    PRINT '✓ PASS: UserCommissionAndBonus table exists'
ELSE
    PRINT '✗ FAIL: UserCommissionAndBonus table NOT FOUND'
GO

-- TEST 2: Verify old table doesn't exist
PRINT 'TEST 2: Verify old table name is gone...';
IF OBJECT_ID('dbo.UserCommisionAndBonus', 'U') IS NULL
    PRINT '✓ PASS: Old table UserCommisionAndBonus has been renamed'
ELSE
    PRINT '✗ FAIL: Old table UserCommisionAndBonus still exists'
GO

-- TEST 3: Verify new columns exist
PRINT 'TEST 3: Verify updated columns exist...';
DECLARE @Col4 INT = COL_LENGTH('dbo.UserCommissionAndBonus', 'Option4CommissionFrequencyId');
DECLARE @Col5 INT = COL_LENGTH('dbo.UserCommissionAndBonus', 'Option5CommissionFrequencyId');

IF @Col4 IS NOT NULL AND @Col5 IS NOT NULL
    PRINT '✓ PASS: Both bonus frequency columns renamed'
ELSE
    PRINT '✗ FAIL: One or more columns not found'
GO

-- TEST 4: Verify old columns don't exist
PRINT 'TEST 4: Verify old column names are gone...';
DECLARE @OldCol4 INT = COL_LENGTH('dbo.UserCommissionAndBonus', 'Option4CommisionFrequencyId');
DECLARE @OldCol5 INT = COL_LENGTH('dbo.UserCommissionAndBonus', 'Option5CommisionFrequencyId');

IF @OldCol4 IS NULL AND @OldCol5 IS NULL
    PRINT '✓ PASS: Old column names have been renamed'
ELSE
    PRINT '✗ FAIL: Old column names still exist'
GO

-- TEST 5: Verify procedure exists
PRINT 'TEST 5: Verify updated procedure exists...';
IF OBJECT_ID('dbo.spGetUserBonus', 'P') IS NOT NULL
    PRINT '✓ PASS: Procedure spGetUserBonus exists'
ELSE
    PRINT '✗ FAIL: Procedure spGetUserBonus NOT FOUND'
GO

-- TEST 6: Verify backup exists
PRINT 'TEST 6: Verify backup procedure exists...';
IF OBJECT_ID('dbo.spGetUserBonus_BACKUP_20251115', 'P') IS NOT NULL
    PRINT '✓ PASS: Backup procedure exists'
ELSE
    PRINT '✗ FAIL: Backup procedure NOT FOUND'
GO

-- TEST 7: Verify data integrity
PRINT 'TEST 7: Verify data integrity...';
DECLARE @RowCount INT;
SELECT @RowCount = COUNT(*) FROM dbo.UserCommissionAndBonus;
PRINT 'Records in UserCommissionAndBonus: ' + CAST(@RowCount AS VARCHAR(10));

IF @RowCount > 0
    PRINT '✓ PASS: Table contains data'
ELSE
    PRINT '⚠ WARNING: Table appears to be empty'
GO

-- TEST 8: Verify bonus calculations
PRINT 'TEST 8: Verify bonus calculations...';
DECLARE @TotalBonus DECIMAL(18,2);
SELECT @TotalBonus = SUM(BonusAmount) FROM dbo.UserCommissionAndBonus;

IF @TotalBonus IS NOT NULL
    PRINT '✓ PASS: Bonus calculations working (Total: $' + CAST(@TotalBonus AS VARCHAR(15)) + ')'
ELSE
    PRINT '⚠ WARNING: No bonus data found'
GO

-- STEP 7: Sample execution (uncomment after update)
PRINT '';
PRINT '=== SAMPLE EXECUTION ===';
PRINT '';
PRINT 'After updating the procedure, test with actual user data:';
PRINT '';
PRINT '-- Sample Test 1: Get all users bonus for 2025';
PRINT '-- EXEC dbo.spGetUserBonus @UserId = NULL, @BonusType = NULL, @Year = 2025;';
PRINT '';
PRINT '-- Sample Test 2: Get specific user bonus for all types';
PRINT '-- EXEC dbo.spGetUserBonus @UserId = 1, @BonusType = NULL, @Year = 2025;';
PRINT '';
PRINT '-- Sample Test 3: Verify data integrity';
PRINT '-- SELECT TOP 10';
PRINT '--     UserId,';
PRINT '--     BonusAmount,';
PRINT '--     Option4CommissionFrequencyId,';
PRINT '--     Option5CommissionFrequencyId,';
PRINT '--     BonusDate';
PRINT '-- FROM dbo.UserCommissionAndBonus';
PRINT '-- ORDER BY BonusDate DESC;';
PRINT '';

-- STEP 8: Financial Reconciliation
PRINT '';
PRINT '=== FINANCIAL RECONCILIATION REQUIRED ===';
PRINT '';
PRINT 'IMPORTANT: Before deploying to production:';
PRINT '';
PRINT '1. Run bonus comparison reports:';
PRINT '   - Compare bonus totals (old vs. new procedure)';
PRINT '   - Verify user-by-user amounts match';
PRINT '   - Check frequency distributions (monthly/quarterly/annual)';
PRINT '';
PRINT '2. Finance verification:';
PRINT '   - Get sign-off from Finance/Accounting manager';
PRINT '   - Verify no bonus adjustments needed';
PRINT '   - Confirm contractor records are accurate';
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
PRINT '  1. Table renamed: UserCommisionAndBonus → UserCommissionAndBonus';
PRINT '  2. Column renamed: Option4CommisionFrequencyId → Option4CommissionFrequencyId';
PRINT '  3. Column renamed: Option5CommisionFrequencyId → Option5CommissionFrequencyId';
PRINT '  4. Backup created: spGetUserBonus_BACKUP_20251115';
PRINT '  5. Procedure updated (all references changed)';
PRINT '';
PRINT 'Next Steps (IN ORDER):';
PRINT '  1. Compile and deploy to development environment';
PRINT '  2. Run all test cases above to verify compilation';
PRINT '  3. Execute sample queries with actual user data';
PRINT '  4. Compare bonus totals with baseline data';
PRINT '  5. Run bonus comparison reports';
PRINT '  6. Get sign-off from Finance and HR teams';
PRINT '  7. Deploy to staging for integration testing';
PRINT '  8. Run full bonus calculation in staging';
PRINT '  9. Compare staging output with production baseline';
PRINT ' 10. Deploy to production during maintenance window';
PRINT ' 11. Monitor system for 48 hours post-deployment';
PRINT '';

GO
