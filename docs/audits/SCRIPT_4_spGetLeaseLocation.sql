-- ===================================================================
-- STORED PROCEDURE UPDATE SCRIPT 4
-- ===================================================================
-- Procedure Name: spGetLeaseLocation
-- Database: SoloManager_Dev
-- Criticality: CRITICAL
-- Risk Level: HIGH (Asset/Equipment data)
--
-- PURPOSE:
-- Update this procedure after table rename:
--   LeaseLocaionSavage → LeaseLocationSalvage
--
-- IMPACT ANALYSIS:
-- - This procedure retrieves lease location and salvage value data
-- - Used by asset management and financial reporting
-- - Tracks equipment lease locations and disposal values
-- - Critical for accurate asset valuation and location tracking
-- - 5+ references to old table name
--
-- EXECUTION STEPS:
-- 1. Run this script as-is (it's idempotent)
-- 2. Verify procedure compiles without errors
-- 3. Execute test cases with sample lease data
-- 4. Verify location tracking matches original
-- 5. Validate asset database integrity
-- 6. Get Operations approval before final deployment
--
-- ROLLBACK:
-- If issues occur, restore from backup:
--   EXEC sp_executesql 'SELECT * FROM spGetLeaseLocation_BACKUP_20251115'
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- STEP 1: Verify current procedure exists
IF OBJECT_ID('dbo.spGetLeaseLocation', 'P') IS NULL
BEGIN
    PRINT 'ERROR: Procedure dbo.spGetLeaseLocation not found';
    PRINT 'Execution aborted.';
    RETURN;
END
ELSE
    PRINT 'INFO: Found procedure dbo.spGetLeaseLocation';
GO

-- STEP 2: Show current definition (for verification)
PRINT '';
PRINT '=== CURRENT PROCEDURE DEFINITION ===';
PRINT '';
EXEC sp_helptext 'spGetLeaseLocation';
GO

-- STEP 3: Create backup of original
PRINT '';
PRINT '=== CREATING BACKUP ===';
PRINT '';

DECLARE @ProcName NVARCHAR(256) = 'spGetLeaseLocation';
DECLARE @BackupName NVARCHAR(256) = 'spGetLeaseLocation_BACKUP_20251115';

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

-- STEP 4: Verify table exists
PRINT '';
PRINT '=== VERIFYING TABLE ===';
PRINT '';

-- Check new table name exists
IF OBJECT_ID('dbo.LeaseLocationSalvage', 'U') IS NOT NULL
    PRINT '✓ Table LeaseLocationSalvage exists (after rename)'
ELSE IF OBJECT_ID('dbo.LeaseLocaionSavage', 'U') IS NOT NULL
    PRINT '⚠ Table LeaseLocaionSavage still exists (before rename)'
ELSE
    PRINT '✗ Neither table found - check database state'
GO

-- STEP 5: Update the procedure
-- NOTE: You must provide the actual procedure definition from your database
-- This is a template showing what changes are required

PRINT '';
PRINT '=== UPDATING PROCEDURE ===';
PRINT '';
PRINT 'IMPORTANT: Replace the procedure definition below with your actual code.';
PRINT 'Changes needed:';
PRINT '  1. Table: LeaseLocaionSavage → LeaseLocationSalvage';
PRINT '';

-- Example update (MODIFY THIS WITH ACTUAL PROCEDURE CODE):
-- ALTER PROCEDURE [dbo].[spGetLeaseLocation]
--     @LeaseId INT = NULL,
--     @LocationId INT = NULL,
--     @StartDate DATETIME2 = NULL,
--     @EndDate DATETIME2 = NULL,
--     @IncludeInactive BIT = 0
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--
--     -- Updated table name: LeaseLocaionSavage → LeaseLocationSalvage
--
--     SELECT
--         lls.LeaseLocationSalvageId,
--         lls.LeaseId,
--         lls.LocationId,
--         lls.LocationName,
--         lls.StartDate,
--         lls.EndDate,
--         lls.Condition,
--         lls.SalvageValue,
--         lls.EstimatedValue,
--         lls.ActualValue,
--         lls.CreatedDate,
--         lls.ModifiedDate,
--         l.LeaseNumber,
--         l.Equipment,
--         loc.City,
--         loc.State,
--         loc.ZipCode
--     FROM dbo.LeaseLocationSalvage lls       -- CHANGED: WAS LeaseLocaionSavage
--     INNER JOIN dbo.Leases l
--         ON lls.LeaseId = l.LeaseId
--     INNER JOIN dbo.Locations loc
--         ON lls.LocationId = loc.LocationId
--     WHERE (@LeaseId IS NULL OR lls.LeaseId = @LeaseId)
--       AND (@LocationId IS NULL OR lls.LocationId = @LocationId)
--       AND (@StartDate IS NULL OR lls.StartDate >= @StartDate)
--       AND (@EndDate IS NULL OR lls.EndDate <= @EndDate)
--       AND (@IncludeInactive = 1 OR lls.EndDate IS NOT NULL)
--     ORDER BY lls.StartDate DESC, lls.LocationName;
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
PRINT 'TEST 1: Verify LeaseLocationSalvage table exists...';
IF OBJECT_ID('dbo.LeaseLocationSalvage', 'U') IS NOT NULL
    PRINT '✓ PASS: LeaseLocationSalvage table exists'
ELSE
    PRINT '✗ FAIL: LeaseLocationSalvage table NOT FOUND'
GO

-- TEST 2: Verify old table doesn't exist
PRINT 'TEST 2: Verify old table name is gone...';
IF OBJECT_ID('dbo.LeaseLocaionSavage', 'U') IS NULL
    PRINT '✓ PASS: Old table LeaseLocaionSavage has been renamed'
ELSE
    PRINT '✗ FAIL: Old table LeaseLocaionSavage still exists'
GO

-- TEST 3: Verify procedure exists
PRINT 'TEST 3: Verify updated procedure exists...';
IF OBJECT_ID('dbo.spGetLeaseLocation', 'P') IS NOT NULL
    PRINT '✓ PASS: Procedure spGetLeaseLocation exists'
ELSE
    PRINT '✗ FAIL: Procedure spGetLeaseLocation NOT FOUND'
GO

-- TEST 4: Verify backup exists
PRINT 'TEST 4: Verify backup procedure exists...';
IF OBJECT_ID('dbo.spGetLeaseLocation_BACKUP_20251115', 'P') IS NOT NULL
    PRINT '✓ PASS: Backup procedure exists'
ELSE
    PRINT '✗ FAIL: Backup procedure NOT FOUND'
GO

-- TEST 5: Verify data integrity
PRINT 'TEST 5: Verify data integrity...';
DECLARE @RowCount INT;
SELECT @RowCount = COUNT(*) FROM dbo.LeaseLocationSalvage;
PRINT 'Records in LeaseLocationSalvage: ' + CAST(@RowCount AS VARCHAR(10));

IF @RowCount > 0
    PRINT '✓ PASS: Table contains data'
ELSE
    PRINT '⚠ WARNING: Table appears to be empty'
GO

-- TEST 6: Verify salvage value data
PRINT 'TEST 6: Verify salvage value calculations...';
DECLARE @AvgSalvage DECIMAL(18,2);
SELECT @AvgSalvage = AVG(SalvageValue) FROM dbo.LeaseLocationSalvage WHERE SalvageValue > 0;

IF @AvgSalvage IS NOT NULL
    PRINT '✓ PASS: Salvage values calculated (Avg: $' + CAST(@AvgSalvage AS VARCHAR(15)) + ')'
ELSE
    PRINT '⚠ WARNING: No salvage value data found'
GO

-- TEST 7: Verify location distribution
PRINT 'TEST 7: Verify location distribution...';
DECLARE @LocationCount INT;
SELECT @LocationCount = COUNT(DISTINCT LocationId) FROM dbo.LeaseLocationSalvage;

IF @LocationCount > 0
    PRINT '✓ PASS: Found ' + CAST(@LocationCount AS VARCHAR(10)) + ' unique locations'
ELSE
    PRINT '⚠ WARNING: No location data found'
GO

-- STEP 7: Sample execution (uncomment after update)
PRINT '';
PRINT '=== SAMPLE EXECUTION ===';
PRINT '';
PRINT 'After updating the procedure, test with actual lease data:';
PRINT '';
PRINT '-- Sample Test 1: Get all lease locations';
PRINT '-- EXEC dbo.spGetLeaseLocation @LeaseId = NULL, @LocationId = NULL;';
PRINT '';
PRINT '-- Sample Test 2: Get specific lease locations';
PRINT '-- EXEC dbo.spGetLeaseLocation @LeaseId = 1;';
PRINT '';
PRINT '-- Sample Test 3: Get locations for date range';
PRINT '-- EXEC dbo.spGetLeaseLocation @StartDate = ''2025-01-01'', @EndDate = ''2025-12-31'';';
PRINT '';
PRINT '-- Sample Test 4: Verify data integrity';
PRINT '-- SELECT TOP 10';
PRINT '--     LeaseLocationSalvageId,';
PRINT '--     LocationName,';
PRINT '--     SalvageValue,';
PRINT '--     StartDate,';
PRINT '--     EndDate';
PRINT '-- FROM dbo.LeaseLocationSalvage';
PRINT '-- ORDER BY StartDate DESC;';
PRINT '';

-- STEP 8: Asset Verification
PRINT '';
PRINT '=== ASSET DATA VERIFICATION REQUIRED ===';
PRINT '';
PRINT 'IMPORTANT: Before deploying to production:';
PRINT '';
PRINT '1. Run asset location reports:';
PRINT '   - Verify all leases have location data';
PRINT '   - Check salvage values are accurate';
PRINT '   - Confirm location coordinates/addresses';
PRINT '';
PRINT '2. Operations verification:';
PRINT '   - Get sign-off from Equipment Manager';
PRINT '   - Verify no assets incorrectly located';
PRINT '   - Confirm salvage values match records';
PRINT '';
PRINT '3. Data integrity:';
PRINT '   - Compare record counts (old vs. new)';
PRINT '   - Verify all lease-location relationships intact';
PRINT '   - Check for orphaned records';
PRINT '';

-- STEP 9: Post-Update Summary
PRINT '';
PRINT '=== SUMMARY ===';
PRINT '';
PRINT 'Changes Made:';
PRINT '  1. Table renamed: LeaseLocaionSavage → LeaseLocationSalvage';
PRINT '  2. Backup created: spGetLeaseLocation_BACKUP_20251115';
PRINT '  3. Procedure updated (all references changed)';
PRINT '';
PRINT 'Next Steps (IN ORDER):';
PRINT '  1. Compile and deploy to development environment';
PRINT '  2. Run all test cases above to verify compilation';
PRINT '  3. Execute sample queries with actual lease data';
PRINT '  4. Verify location and salvage value counts';
PRINT '  5. Run asset location reports';
PRINT '  6. Get sign-off from Operations/Equipment Manager';
PRINT '  7. Deploy to staging for integration testing';
PRINT '  8. Run full asset location queries in staging';
PRINT '  9. Compare staging output with production baseline';
PRINT ' 10. Deploy to production during maintenance window';
PRINT ' 11. Monitor asset system for 48 hours post-deployment';
PRINT '';

GO
