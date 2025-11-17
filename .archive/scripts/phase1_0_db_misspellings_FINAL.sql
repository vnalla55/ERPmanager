-- ===================================================================
-- Phase 1.0: Database Misspelling Fix - FINAL VERSION
-- ===================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Created: 2025-11-15
-- Author: Claude Code + Stephen Baltazar
-- Version: FINAL (Option A - Full Scope Approved)
--
-- PURPOSE: Rename 8 misspelled tables and 8 misspelled columns with
--          full transaction safety and rollback capability.
--
-- VERIFIED BY SPECIALISTS:
-- - SQL-Pro: 17+ stored procedures need manual updates
-- - Code-Reviewer: 118 files affected
-- - Performance-Engineer: <1 second database execution
-- - Test-Automator: 190+ test cases required
-- - Security-Auditor: 7.5/10 safety rating (conditional pass)
--
-- EXECUTION WINDOW: Development database (no active users confirmed)
-- ESTIMATED DURATION: <1 second (database only), 4 hours total
-- ROLLBACK TIME: <30 minutes (transaction rollback)
--
-- PRE-REQUISITES:
-- 1. Full database backup completed and verified
-- 2. Pre-flight checks completed
-- 3. All application instances stopped
-- 4. Comprehensive inventory completed (8 tables verified)
-- ===================================================================

USE SoloManager_Dev;
GO

-- ===================================================================
-- STEP 0: VERIFICATION - Ensure we're on correct database
-- ===================================================================
PRINT '============================================================';
PRINT 'PHASE 1.0: DATABASE MISSPELLING FIX - FINAL VERSION';
PRINT 'Database: ' + DB_NAME();
PRINT 'Server: ' + @@SERVERNAME;
PRINT 'Start Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

IF DB_NAME() <> 'SoloManager_Dev'
BEGIN
    RAISERROR('ERROR: Wrong database! Expected SoloManager_Dev, got %s', 16, 1, DB_NAME());
    RETURN;
END
GO

-- ===================================================================
-- STEP 1: PRE-FLIGHT CHECKS - Verify all 8 tables exist
-- ===================================================================
PRINT 'STEP 1: Running pre-flight checks...';

-- Check all 8 tables exist
DECLARE @MissingTables TABLE (TableName NVARCHAR(128));

INSERT INTO @MissingTables (TableName)
SELECT TableName FROM (VALUES
    ('BatchInvoiceMappping'),
    ('BilingTypeBranchMapping'),
    ('EmployeeCommisionAndBonus'),
    ('UserCommisionAndBonus'),
    ('LeaseLocaionSavage'),
    ('BIllLineItemBillCom'),
    ('PurchaseOrderInvoiceAttachement'),
    ('FieldTicketBilingType')
) AS T(TableName)
WHERE NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo'
    AND TABLE_NAME = T.TableName
);

IF EXISTS (SELECT 1 FROM @MissingTables)
BEGIN
    PRINT 'ERROR: Missing tables detected:';
    SELECT TableName FROM @MissingTables;
    RAISERROR('Pre-flight check failed: Missing tables', 16, 1);
    RETURN;
END

PRINT '✓ All 8 tables found';
PRINT '';

-- ===================================================================
-- STEP 2: BEGIN TRANSACTION - All-or-nothing execution
-- ===================================================================
PRINT 'STEP 2: Starting transaction...';

BEGIN TRANSACTION;
BEGIN TRY

    -- ===================================================================
    -- STEP 3: TABLE RENAMES - Rename 8 misspelled tables
    -- ===================================================================
    PRINT 'STEP 3: Renaming 8 tables...';
    PRINT '';

    -- 3.1: BatchInvoiceMappping → BatchInvoiceMapping
    PRINT '  → Renaming BatchInvoiceMappping to BatchInvoiceMapping...';
    EXEC sp_rename 'dbo.BatchInvoiceMappping', 'BatchInvoiceMapping';
    PRINT '  ✓ BatchInvoiceMapping renamed';

    -- 3.2: BilingTypeBranchMapping → BillingTypeBranchMapping
    PRINT '  → Renaming BilingTypeBranchMapping to BillingTypeBranchMapping...';
    EXEC sp_rename 'dbo.BilingTypeBranchMapping', 'BillingTypeBranchMapping';
    PRINT '  ✓ BillingTypeBranchMapping renamed';

    -- 3.3: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
    PRINT '  → Renaming EmployeeCommisionAndBonus to EmployeeCommissionAndBonus...';
    EXEC sp_rename 'dbo.EmployeeCommisionAndBonus', 'EmployeeCommissionAndBonus';
    PRINT '  ✓ EmployeeCommissionAndBonus renamed';

    -- 3.4: UserCommisionAndBonus → UserCommissionAndBonus
    PRINT '  → Renaming UserCommisionAndBonus to UserCommissionAndBonus...';
    EXEC sp_rename 'dbo.UserCommisionAndBonus', 'UserCommissionAndBonus';
    PRINT '  ✓ UserCommissionAndBonus renamed';

    -- 3.5: LeaseLocaionSavage → LeaseLocationSalvage
    PRINT '  → Renaming LeaseLocaionSavage to LeaseLocationSalvage...';
    EXEC sp_rename 'dbo.LeaseLocaionSavage', 'LeaseLocationSalvage';
    PRINT '  ✓ LeaseLocationSalvage renamed';

    -- 3.6: BIllLineItemBillCom → BillLineItemBillCom
    PRINT '  → Renaming BIllLineItemBillCom to BillLineItemBillCom...';
    EXEC sp_rename 'dbo.BIllLineItemBillCom', 'BillLineItemBillCom';
    PRINT '  ✓ BillLineItemBillCom renamed';

    -- 3.7: PurchaseOrderInvoiceAttachement → PurchaseOrderInvoiceAttachment
    PRINT '  → Renaming PurchaseOrderInvoiceAttachement to PurchaseOrderInvoiceAttachment...';
    EXEC sp_rename 'dbo.PurchaseOrderInvoiceAttachement', 'PurchaseOrderInvoiceAttachment';
    PRINT '  ✓ PurchaseOrderInvoiceAttachment renamed';

    -- 3.8: FieldTicketBilingType → FieldTicketBillingType
    PRINT '  → Renaming FieldTicketBilingType to FieldTicketBillingType...';
    EXEC sp_rename 'dbo.FieldTicketBilingType', 'FieldTicketBillingType';
    PRINT '  ✓ FieldTicketBillingType renamed';

    PRINT '';
    PRINT '✓ All 8 tables renamed successfully';
    PRINT '';

    -- ===================================================================
    -- STEP 4: COLUMN RENAMES - Rename 8 misspelled columns
    -- ===================================================================
    PRINT 'STEP 4: Renaming 8 columns across 4 tables...';
    PRINT '';

    -- 4.1: BillingTypeBranchMapping.BilingTypeId → BillingTypeId
    PRINT '  → Renaming BillingTypeBranchMapping.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.BillingTypeBranchMapping.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ BillingTypeBranchMapping.BillingTypeId renamed';

    -- 4.2: FieldTicketBillingType.BilingTypeId → BillingTypeId
    PRINT '  → Renaming FieldTicketBillingType.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.FieldTicketBillingType.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ FieldTicketBillingType.BillingTypeId renamed';

    -- 4.3: FieldTicketBillingType.BilingTypeName → BillingTypeName
    PRINT '  → Renaming FieldTicketBillingType.BilingTypeName to BillingTypeName...';
    EXEC sp_rename 'dbo.FieldTicketBillingType.BilingTypeName', 'BillingTypeName', 'COLUMN';
    PRINT '  ✓ FieldTicketBillingType.BillingTypeName renamed';

    -- 4.4: JobTicketInvoice.BilingTypeId → BillingTypeId
    PRINT '  → Renaming JobTicketInvoice.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.JobTicketInvoice.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ JobTicketInvoice.BillingTypeId renamed';

    -- 4.5: EmployeeCommissionAndBonus.Option4CommisionFrequencyId → Option4CommissionFrequencyId
    PRINT '  → Renaming EmployeeCommissionAndBonus.Option4CommisionFrequencyId to Option4CommissionFrequencyId...';
    EXEC sp_rename 'dbo.EmployeeCommissionAndBonus.Option4CommisionFrequencyId', 'Option4CommissionFrequencyId', 'COLUMN';
    PRINT '  ✓ EmployeeCommissionAndBonus.Option4CommissionFrequencyId renamed';

    -- 4.6: EmployeeCommissionAndBonus.Option5CommisionFrequencyId → Option5CommissionFrequencyId
    PRINT '  → Renaming EmployeeCommissionAndBonus.Option5CommisionFrequencyId to Option5CommissionFrequencyId...';
    EXEC sp_rename 'dbo.EmployeeCommissionAndBonus.Option5CommisionFrequencyId', 'Option5CommissionFrequencyId', 'COLUMN';
    PRINT '  ✓ EmployeeCommissionAndBonus.Option5CommissionFrequencyId renamed';

    -- 4.7: UserCommissionAndBonus.Option4CommisionFrequencyId → Option4CommissionFrequencyId
    PRINT '  → Renaming UserCommissionAndBonus.Option4CommisionFrequencyId to Option4CommissionFrequencyId...';
    EXEC sp_rename 'dbo.UserCommissionAndBonus.Option4CommisionFrequencyId', 'Option4CommissionFrequencyId', 'COLUMN';
    PRINT '  ✓ UserCommissionAndBonus.Option4CommissionFrequencyId renamed';

    -- 4.8: UserCommissionAndBonus.Option5CommisionFrequencyId → Option5CommissionFrequencyId
    PRINT '  → Renaming UserCommissionAndBonus.Option5CommisionFrequencyId to Option5CommissionFrequencyId...';
    EXEC sp_rename 'dbo.UserCommissionAndBonus.Option5CommisionFrequencyId', 'Option5CommissionFrequencyId', 'COLUMN';
    PRINT '  ✓ UserCommissionAndBonus.Option5CommissionFrequencyId renamed';

    PRINT '';
    PRINT '✓ All 8 columns renamed successfully';
    PRINT '';

    -- ===================================================================
    -- STEP 5: VERIFICATION - Confirm all renames succeeded
    -- ===================================================================
    PRINT 'STEP 5: Verifying renames...';
    PRINT '';

    -- Verify old table names no longer exist (using sys.tables for immediate reflection)
    DECLARE @OldTableCount INT;
    SELECT @OldTableCount = COUNT(*)
    FROM sys.tables
    WHERE schema_id = SCHEMA_ID('dbo')
    AND (
        name LIKE '%Mappping%' OR
        name LIKE '%Commision%' OR
        name LIKE '%Locaion%' OR
        name LIKE '%BIll%' COLLATE Latin1_General_BIN OR  -- Case-sensitive: BIll (cap B, cap I)
        name LIKE '%Attachement%' OR
        name LIKE '%BilingType%'
    );

    IF @OldTableCount > 0
    BEGIN
        PRINT 'ERROR: Found ' + CAST(@OldTableCount AS VARCHAR) + ' tables with old naming patterns:';
        SELECT name FROM sys.tables
        WHERE schema_id = SCHEMA_ID('dbo')
        AND (
            name LIKE '%Mappping%' OR
            name LIKE '%Commision%' OR
            name LIKE '%Locaion%' OR
            name LIKE '%BIll%' COLLATE Latin1_General_BIN OR  -- Case-sensitive: BIll (cap B, cap I)
            name LIKE '%Attachement%' OR
            name LIKE '%BilingType%'
        );
        RAISERROR('ERROR: Old table names still exist! Rollback required.', 16, 1);
    END

    PRINT '✓ Old table names verified removed';

    -- Verify old column names no longer exist (using sys.columns for immediate reflection)
    DECLARE @OldColumnCount INT;
    SELECT @OldColumnCount = COUNT(*)
    FROM sys.columns c
    INNER JOIN sys.tables t ON c.object_id = t.object_id
    WHERE t.schema_id = SCHEMA_ID('dbo')
    AND (
        c.name LIKE '%BilingType%' OR
        c.name LIKE '%Commision%'
    );

    IF @OldColumnCount > 0
    BEGIN
        PRINT 'ERROR: Found ' + CAST(@OldColumnCount AS VARCHAR) + ' columns with old naming patterns:';
        SELECT t.name AS TableName, c.name AS ColumnName
        FROM sys.columns c
        INNER JOIN sys.tables t ON c.object_id = t.object_id
        WHERE t.schema_id = SCHEMA_ID('dbo')
        AND (
            c.name LIKE '%BilingType%' OR
            c.name LIKE '%Commision%'
        );
        RAISERROR('ERROR: Old column names still exist! Rollback required.', 16, 1);
    END

    PRINT '✓ Old column names verified removed';
    PRINT '';

    -- ===================================================================
    -- STEP 6: COMMIT TRANSACTION - All changes successful
    -- ===================================================================
    PRINT 'STEP 6: Committing transaction...';
    COMMIT TRANSACTION;
    PRINT '✓ Transaction committed successfully';
    PRINT '';

    PRINT '============================================================';
    PRINT 'SUCCESS: All database misspellings fixed';
    PRINT 'Tables renamed: 8';
    PRINT 'Columns renamed: 8';
    PRINT 'End Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
    PRINT '============================================================';
    PRINT '';
    PRINT 'NEXT STEPS:';
    PRINT '0. Update 17+ stored procedures referencing renamed tables/columns';
    PRINT '1. Update entity models (8 files)';
    PRINT '2. Update DbContext (8 DbSet properties)';
    PRINT '3. Update repositories/ViewModels/controllers (118 files)';
    PRINT '4. Fix LINQ column references (BilingTypeId, Commision patterns)';
    PRINT '5. Execute 190+ test cases';
    PRINT '6. Build and verify (Phase 1.0 completion)';

END TRY
BEGIN CATCH
    -- ===================================================================
    -- ERROR HANDLER - Rollback on any failure
    -- ===================================================================
    PRINT '';
    PRINT '============================================================';
    PRINT 'ERROR: Transaction failed, rolling back...';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR);
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS VARCHAR);
    PRINT '============================================================';

    ROLLBACK TRANSACTION;

    PRINT '✓ Transaction rolled back';
    PRINT '';
    PRINT 'DATABASE RESTORED TO ORIGINAL STATE';
    PRINT 'All table and column names unchanged';
    PRINT '';

    -- Re-throw error for calling application
    THROW;
END CATCH
GO
