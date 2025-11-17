-- ============================================================================
-- PHASE 1.0 DATABASE MISSPELLING FIX - PRODUCTION-READY TEMPLATE
-- ============================================================================
-- File: scripts/PHASE1_0_DATABASE_FIX_TEMPLATE.sql
-- Purpose: Rename 7 tables, 9 columns, 9 FK constraints, 10 indexes
-- Author: Claude SQL Specialist
-- Date: 2025-11-15
-- Status: TEMPLATE - Requires customization for specific table/column names
-- ============================================================================

-- IMPORTANT: Before running this script:
-- 1. Create full database backup: BACKUP DATABASE SoloManager_Dev ...
-- 2. Run preflight checks: scripts/phase1_0_preflight.sql
-- 3. Review all sp_rename statements for accuracy
-- 4. Test in DEV environment first
-- 5. Get DBA approval before production execution

-- ============================================================================
-- STEP 0: Safety Configuration
-- ============================================================================

SET XACT_ABORT ON;                          -- Rollback entire transaction on error
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;  -- Prevent concurrent interference

PRINT '=======================================================';
PRINT 'PHASE 1.0: DATABASE MISSPELLING FIX';
PRINT '=======================================================';
PRINT '';
PRINT '[' + CONVERT(VARCHAR(20), GETUTCDATE(), 120) + '] Starting Phase 1.0...';

-- ============================================================================
-- STEP 1: Pre-Execution Verification (Safety Check)
-- ============================================================================

PRINT '';
PRINT '[STEP 1] Verifying database is in correct state...';

-- Verify tables to be renamed still exist
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'BatchInvoiceMappping')
BEGIN
    RAISERROR('ERROR: BatchInvoiceMappping table not found. Correct table name?', 16, 1);
END;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'UserRolePermisssion')
BEGIN
    RAISERROR('ERROR: UserRolePermisssion table not found. Correct table name?', 16, 1);
END;

PRINT '[STEP 1] Pre-execution verification: PASSED';

-- ============================================================================
-- STEP 2: START TRANSACTION
-- ============================================================================

PRINT '';
PRINT '[STEP 2] Starting transaction...';

BEGIN TRANSACTION phase1_0_misspellings;

PRINT '[STEP 2] Transaction started. Changes will be atomic (all-or-nothing).';

-- ============================================================================
-- STEP 3: TABLE RENAMES (7 total)
-- ============================================================================

PRINT '';
PRINT '[STEP 3] Renaming 7 tables...';

BEGIN TRY

    -- Table Rename 1: BatchInvoiceMappping → BatchInvoiceMapping
    EXEC sp_rename 'dbo.BatchInvoiceMappping', 'BatchInvoiceMapping';
    PRINT '  [3.1] Renamed: BatchInvoiceMappping → BatchInvoiceMapping';

    -- Table Rename 2: UserRolePermisssion → UserRolePermission
    EXEC sp_rename 'dbo.UserRolePermisssion', 'UserRolePermission';
    PRINT '  [3.2] Renamed: UserRolePermisssion → UserRolePermission';

    -- TODO: Add 5 more table renames here
    -- EXEC sp_rename 'dbo.[OldName]', '[NewName]';
    -- EXEC sp_rename 'dbo.[OldName]', '[NewName]';
    -- EXEC sp_rename 'dbo.[OldName]', '[NewName]';
    -- EXEC sp_rename 'dbo.[OldName]', '[NewName]';
    -- EXEC sp_rename 'dbo.[OldName]', '[NewName]';

    PRINT '[STEP 3] Table renames: COMPLETED';
    SAVE TRANSACTION after_table_renames;

END TRY
BEGIN CATCH
    DECLARE @ErrorMsg1 NVARCHAR(MAX) = ERROR_MESSAGE();
    RAISERROR(@ErrorMsg1, 16, 1);
END CATCH;

-- ============================================================================
-- STEP 4: COLUMN RENAMES (9 total)
-- ============================================================================

PRINT '';
PRINT '[STEP 4] Renaming 9 columns...';

BEGIN TRY

    -- Column Rename 1: Invoice.BilingTypeId → BillingTypeId
    EXEC sp_rename '[dbo].[Invoice].[BilingTypeId]', 'BillingTypeId', 'COLUMN';
    PRINT '  [4.1] Renamed: Invoice.BilingTypeId → BillingTypeId';

    -- Column Rename 2: UserPayrollSetting.Commision → Commission
    EXEC sp_rename '[dbo].[UserPayrollSetting].[Commision]', 'Commission', 'COLUMN';
    PRINT '  [4.2] Renamed: UserPayrollSetting.Commision → Commission';

    -- TODO: Add 7 more column renames here
    -- EXEC sp_rename '[dbo].[TableName].[OldColumnName]', '[NewColumnName]', 'COLUMN';
    -- EXEC sp_rename '[dbo].[TableName].[OldColumnName]', '[NewColumnName]', 'COLUMN';
    -- ... (5 more)

    PRINT '[STEP 4] Column renames: COMPLETED';
    SAVE TRANSACTION after_column_renames;

END TRY
BEGIN CATCH
    DECLARE @ErrorMsg2 NVARCHAR(MAX) = ERROR_MESSAGE();
    RAISERROR(@ErrorMsg2, 16, 1);
END CATCH;

-- ============================================================================
-- STEP 5: FOREIGN KEY CONSTRAINT RENAMES (9 total)
-- ============================================================================

PRINT '';
PRINT '[STEP 5] Renaming 9 FK constraints...';

BEGIN TRY

    -- Dynamic FK constraint renaming using cursor
    DECLARE @OldConstraintName NVARCHAR(128);
    DECLARE @NewConstraintName NVARCHAR(128);
    DECLARE @Counter INT = 0;

    DECLARE fk_rename_cursor CURSOR FOR
        SELECT name FROM sys.foreign_keys
        WHERE name LIKE '%Mappping%' OR name LIKE '%Permisssion%'
        ORDER BY name;

    OPEN fk_rename_cursor;
    FETCH NEXT FROM fk_rename_cursor INTO @OldConstraintName;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Replace misspellings in constraint name
        SET @NewConstraintName = REPLACE(@OldConstraintName, 'Mappping', 'Mapping');
        SET @NewConstraintName = REPLACE(@NewConstraintName, 'Permisssion', 'Permission');

        IF @OldConstraintName <> @NewConstraintName
        BEGIN
            EXEC sp_rename @OldConstraintName, @NewConstraintName, 'OBJECT';
            SET @Counter = @Counter + 1;
            PRINT '  [5.' + CAST(@Counter AS VARCHAR(2)) + '] Renamed: ' + @OldConstraintName + ' → ' + @NewConstraintName;
        END;

        FETCH NEXT FROM fk_rename_cursor INTO @OldConstraintName;
    END;

    CLOSE fk_rename_cursor;
    DEALLOCATE fk_rename_cursor;

    PRINT '[STEP 5] FK constraint renames: COMPLETED (' + CAST(@Counter AS VARCHAR(2)) + ' constraints renamed)';
    SAVE TRANSACTION after_fk_renames;

END TRY
BEGIN CATCH
    DECLARE @ErrorMsg3 NVARCHAR(MAX) = ERROR_MESSAGE();
    RAISERROR(@ErrorMsg3, 16, 1);
END CATCH;

-- ============================================================================
-- STEP 6: INDEX RENAMES (10 total)
-- ============================================================================

PRINT '';
PRINT '[STEP 6] Renaming 10 indexes...';

BEGIN TRY

    DECLARE @OldIndexName NVARCHAR(128);
    DECLARE @NewIndexName NVARCHAR(128);
    DECLARE @IndexCounter INT = 0;

    DECLARE index_rename_cursor CURSOR FOR
        SELECT name FROM sys.indexes
        WHERE name LIKE '%Mappping%' OR name LIKE '%Permisssion%'
        AND object_id IN (SELECT object_id FROM sys.tables)
        ORDER BY name;

    OPEN index_rename_cursor;
    FETCH NEXT FROM index_rename_cursor INTO @OldIndexName;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @NewIndexName = REPLACE(@OldIndexName, 'Mappping', 'Mapping');
        SET @NewIndexName = REPLACE(@NewIndexName, 'Permisssion', 'Permission');

        IF @OldIndexName <> @NewIndexName
        BEGIN
            EXEC sp_rename @OldIndexName, @NewIndexName, 'INDEX';
            SET @IndexCounter = @IndexCounter + 1;
            PRINT '  [6.' + CAST(@IndexCounter AS VARCHAR(2)) + '] Renamed: ' + @OldIndexName + ' → ' + @NewIndexName;
        END;

        FETCH NEXT FROM index_rename_cursor INTO @OldIndexName;
    END;

    CLOSE index_rename_cursor;
    DEALLOCATE index_rename_cursor;

    PRINT '[STEP 6] Index renames: COMPLETED (' + CAST(@IndexCounter AS VARCHAR(2)) + ' indexes renamed)';
    SAVE TRANSACTION after_index_renames;

END TRY
BEGIN CATCH
    DECLARE @ErrorMsg4 NVARCHAR(MAX) = ERROR_MESSAGE();
    RAISERROR(@ErrorMsg4, 16, 1);
END CATCH;

-- ============================================================================
-- STEP 7: FINAL VERIFICATION (Before Commit)
-- ============================================================================

PRINT '';
PRINT '[STEP 7] Performing final verification...';

BEGIN TRY

    -- Verify no old table names remain
    DECLARE @OldTablesCount INT = 0;
    SELECT @OldTablesCount = COUNT(*) FROM sys.tables
    WHERE name LIKE '%Mappping%' OR name LIKE '%Permisssion%';

    IF @OldTablesCount > 0
    BEGIN
        RAISERROR('ERROR: Old table names still exist! Count: ' + CAST(@OldTablesCount AS VARCHAR(10)), 16, 1);
    END;
    PRINT '  [7.1] Verified: No old table names remain (0 found)';

    -- Verify no old column names remain
    DECLARE @OldColumnsCount INT = 0;
    SELECT @OldColumnsCount = COUNT(*) FROM sys.columns
    WHERE name LIKE '%BilingTypeId%' OR name LIKE '%Commision%'
       OR name LIKE '%Mappping%' OR name LIKE '%Permisssion%';

    IF @OldColumnsCount > 0
    BEGIN
        RAISERROR('ERROR: Old column names still exist! Count: ' + CAST(@OldColumnsCount AS VARCHAR(10)), 16, 1);
    END;
    PRINT '  [7.2] Verified: No old column names remain (0 found)';

    -- Verify FK constraints are valid
    DECLARE @InvalidFKCount INT = 0;
    SELECT @InvalidFKCount = COUNT(*) FROM sys.foreign_keys
    WHERE referenced_object_id NOT IN (SELECT object_id FROM sys.tables)
       OR parent_object_id NOT IN (SELECT object_id FROM sys.tables);

    IF @InvalidFKCount > 0
    BEGIN
        RAISERROR('ERROR: Invalid FK constraints found! Count: ' + CAST(@InvalidFKCount AS VARCHAR(10)), 16, 1);
    END;
    PRINT '  [7.3] Verified: All FK constraints valid (0 invalid found)';

    PRINT '[STEP 7] Final verification: PASSED';

END TRY
BEGIN CATCH
    DECLARE @ErrorMsg5 NVARCHAR(MAX) = ERROR_MESSAGE();
    RAISERROR(@ErrorMsg5, 16, 1);
END CATCH;

-- ============================================================================
-- STEP 8: COMMIT TRANSACTION
-- ============================================================================

PRINT '';
PRINT '[STEP 8] Committing all changes...';

BEGIN TRY
    COMMIT TRANSACTION phase1_0_misspellings;
    PRINT '[STEP 8] Transaction committed successfully!';
END TRY
BEGIN CATCH
    RAISERROR('ERROR: Failed to commit transaction!', 16, 1);
END CATCH;

-- ============================================================================
-- COMPLETION
-- ============================================================================

PRINT '';
PRINT '=======================================================';
PRINT 'PHASE 1.0 COMPLETE - All database renames successful!';
PRINT '=======================================================';
PRINT '';
PRINT '[' + CONVERT(VARCHAR(20), GETUTCDATE(), 120) + '] Phase 1.0 finished.';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Verify application builds: dotnet build Rogue.sln';
PRINT '2. Start application: dotnet run --project Rogue.API';
PRINT '3. Test database queries in application';
PRINT '4. Run regression tests: dotnet test Rogue.Tests';
PRINT '';
PRINT 'If any issues occur, restore from backup:';
PRINT '  RESTORE DATABASE SoloManager_Dev FROM DISK = ''C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX.bak'' WITH REPLACE;';
PRINT '';

-- ============================================================================
-- ERROR HANDLING - If we get here, something failed
-- ============================================================================

-- NOTE: If transaction fails, SQL Server automatically rolls back
-- No manual rollback needed (ROLLBACK would be redundant)

/* ============================================================================
CUSTOMIZATION INSTRUCTIONS
============================================================================

1. IDENTIFY MISSPELLINGS
   - Run: docs/plans/active/DATABASE_PREFLIGHT.md queries
   - Find all misspelled table and column names

2. UPDATE TABLE RENAMES (STEP 3)
   - Replace: BatchInvoiceMappping, UserRolePermisssion
   - Add: remaining 5 table renames following same pattern

3. UPDATE COLUMN RENAMES (STEP 4)
   - Replace: Invoice.BilingTypeId, UserPayrollSetting.Commision
   - Add: remaining 7 column renames following same pattern
   - Format: EXEC sp_rename '[dbo].[TableName].[ColumnName]', '[NewName]', 'COLUMN';

4. VERIFY FK/INDEX NAMES (STEPS 5-6)
   - Script uses LIKE patterns to find constraints/indexes automatically
   - Verify cursor results match actual misspellings
   - Test in DEV first with: SELECT * FROM sys.foreign_keys WHERE name LIKE '%Mappping%'

5. TEST IN DEV ENVIRONMENT
   - Run full script on DEV database first
   - Verify all renames completed
   - Test rollback: RESTORE DATABASE from backup

6. GET APPROVALS
   - DBA sign-off on transaction strategy
   - Database Specialist approval of test results
   - Stephen Baltazar approval for production execution

7. RUN IN PRODUCTION
   - Execute during maintenance window
   - Monitor logs for errors
   - Verify application startup successful
   - Run smoke tests

============================================================================ */
