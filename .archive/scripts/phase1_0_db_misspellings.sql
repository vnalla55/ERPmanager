-- ===================================================================
-- Phase 1.0: Database Misspelling Fix - Transaction-Wrapped Script
-- ===================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Created: 2025-11-15
-- Author: Claude Code + Stephen Baltazar
--
-- PURPOSE: Rename 6 misspelled tables and 9 misspelled columns with
--          full transaction safety and rollback capability.
--
-- UPDATE 2025-11-15: Removed DailyTruckReportAttachements (table does not exist in database)
--
-- EXECUTION WINDOW: Saturday 2-6 AM (low traffic)
-- ESTIMATED DURATION: 4-6 hours (database work only)
-- ROLLBACK TIME: <30 minutes (database restore)
--
-- PRE-REQUISITES:
-- 1. Full database backup completed and verified
-- 2. Pre-flight checks passed (stored procedures, views, triggers analyzed)
-- 3. All application instances stopped
-- 4. Maintenance window scheduled
-- ===================================================================

USE SoloManager_Dev;
GO

-- ===================================================================
-- STEP 0: VERIFICATION - Ensure we're on correct database
-- ===================================================================
PRINT '============================================================';
PRINT 'PHASE 1.0: DATABASE MISSPELLING FIX';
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
-- STEP 1: PRE-FLIGHT CHECKS - Verify tables and columns exist
-- ===================================================================
PRINT 'STEP 1: Running pre-flight checks...';

-- Check all 6 tables exist (DailyTruckReportAttachements removed - does not exist)
DECLARE @MissingTables TABLE (TableName NVARCHAR(128));

INSERT INTO @MissingTables (TableName)
SELECT TableName FROM (VALUES
    ('BatchInvoiceMappping'),
    ('EmployeeCommisionAndBonus'),
    ('UserCommisionAndBonus'),
    ('LeaseLocaionSavage'),
    ('BIllLineItemBillCom'),
    ('PurchaseOrderInvoiceAttachement')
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

PRINT '✓ All 6 tables found';
PRINT '';

-- ===================================================================
-- STEP 2: BEGIN TRANSACTION - All-or-nothing execution
-- ===================================================================
PRINT 'STEP 2: Starting transaction...';

BEGIN TRANSACTION;
BEGIN TRY

    -- ===================================================================
    -- STEP 3: TABLE RENAMES - Rename 6 misspelled tables
    -- ===================================================================
    PRINT 'STEP 3: Renaming 6 tables...';
    PRINT '';

    -- 3.1: BatchInvoiceMappping → BatchInvoiceMapping
    PRINT '  → Renaming BatchInvoiceMappping to BatchInvoiceMapping...';
    EXEC sp_rename 'dbo.BatchInvoiceMappping', 'BatchInvoiceMapping';
    PRINT '  ✓ BatchInvoiceMapping renamed';

    -- 3.2: EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
    PRINT '  → Renaming EmployeeCommisionAndBonus to EmployeeCommissionAndBonus...';
    EXEC sp_rename 'dbo.EmployeeCommisionAndBonus', 'EmployeeCommissionAndBonus';
    PRINT '  ✓ EmployeeCommissionAndBonus renamed';

    -- 3.3: UserCommisionAndBonus → UserCommissionAndBonus
    PRINT '  → Renaming UserCommisionAndBonus to UserCommissionAndBonus...';
    EXEC sp_rename 'dbo.UserCommisionAndBonus', 'UserCommissionAndBonus';
    PRINT '  ✓ UserCommissionAndBonus renamed';

    -- 3.4: LeaseLocaionSavage → LeaseLocationSalvage
    PRINT '  → Renaming LeaseLocaionSavage to LeaseLocationSalvage...';
    EXEC sp_rename 'dbo.LeaseLocaionSavage', 'LeaseLocationSalvage';
    PRINT '  ✓ LeaseLocationSalvage renamed';

    -- 3.5: BIllLineItemBillCom → BillLineItemBillCom
    PRINT '  → Renaming BIllLineItemBillCom to BillLineItemBillCom...';
    EXEC sp_rename 'dbo.BIllLineItemBillCom', 'BillLineItemBillCom';
    PRINT '  ✓ BillLineItemBillCom renamed';

    -- 3.6: PurchaseOrderInvoiceAttachement → PurchaseOrderInvoiceAttachment
    PRINT '  → Renaming PurchaseOrderInvoiceAttachement to PurchaseOrderInvoiceAttachment...';
    EXEC sp_rename 'dbo.PurchaseOrderInvoiceAttachement', 'PurchaseOrderInvoiceAttachment';
    PRINT '  ✓ PurchaseOrderInvoiceAttachment renamed';

    -- 3.7: DailyTruckReportAttachements → DailyTruckReportAttachments
    -- REMOVED: Table does not exist in database (verified by pre-flight check 2025-11-15)

    PRINT '';
    PRINT '✓ All 6 tables renamed successfully';
    PRINT '';

    -- ===================================================================
    -- STEP 4: COLUMN RENAMES - Rename 9 misspelled columns
    -- ===================================================================
    PRINT 'STEP 4: Renaming 9 columns across 6 tables...';
    PRINT '';

    -- 4.1: Invoices.BilingTypeId → BillingTypeId
    PRINT '  → Renaming Invoices.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.Invoices.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ Invoices.BillingTypeId renamed';

    -- 4.2: JobTickets.BilingTypeId → BillingTypeId
    PRINT '  → Renaming JobTickets.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.JobTickets.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ JobTickets.BillingTypeId renamed';

    -- 4.3: PurchaseOrders.BilingTypeId → BillingTypeId
    PRINT '  → Renaming PurchaseOrders.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.PurchaseOrders.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ PurchaseOrders.BillingTypeId renamed';

    -- 4.4: Projects.BilingTypeId → BillingTypeId
    PRINT '  → Renaming Projects.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.Projects.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ Projects.BillingTypeId renamed';

    -- 4.5: Equipment.BilingTypeId → BillingTypeId
    PRINT '  → Renaming Equipment.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.Equipment.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ Equipment.BillingTypeId renamed';

    -- 4.6: Customers.BilingTypeId → BillingTypeId
    PRINT '  → Renaming Customers.BilingTypeId to BillingTypeId...';
    EXEC sp_rename 'dbo.Customers.BilingTypeId', 'BillingTypeId', 'COLUMN';
    PRINT '  ✓ Customers.BillingTypeId renamed';

    -- 4.7: Users.Commision → Commission
    PRINT '  → Renaming Users.Commision to Commission...';
    EXEC sp_rename 'dbo.Users.Commision', 'Commission', 'COLUMN';
    PRINT '  ✓ Users.Commission renamed';

    -- 4.8: Users.BonusCommision → BonusCommission
    PRINT '  → Renaming Users.BonusCommision to BonusCommission...';
    EXEC sp_rename 'dbo.Users.BonusCommision', 'BonusCommission', 'COLUMN';
    PRINT '  ✓ Users.BonusCommission renamed';

    -- 4.9: SalesRepresentatives.CommisionRate → CommissionRate
    PRINT '  → Renaming SalesRepresentatives.CommisionRate to CommissionRate...';
    EXEC sp_rename 'dbo.SalesRepresentatives.CommisionRate', 'CommissionRate', 'COLUMN';
    PRINT '  ✓ SalesRepresentatives.CommissionRate renamed';

    PRINT '';
    PRINT '✓ All 9 columns renamed successfully';
    PRINT '';

    -- ===================================================================
    -- STEP 5: VERIFICATION - Confirm all renames succeeded
    -- ===================================================================
    PRINT 'STEP 5: Verifying renames...';
    PRINT '';

    -- Verify old table names no longer exist
    DECLARE @OldTableCount INT;
    SELECT @OldTableCount = COUNT(*)
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo'
    AND (
        TABLE_NAME LIKE '%Mappping%' OR
        TABLE_NAME LIKE '%Commision%' OR
        TABLE_NAME LIKE '%Locaion%' OR
        TABLE_NAME LIKE '%BIll%' OR
        TABLE_NAME LIKE '%Attachement%'
    );

    IF @OldTableCount > 0
    BEGIN
        RAISERROR('ERROR: Old table names still exist! Rollback required.', 16, 1);
    END

    PRINT '✓ Old table names verified removed';

    -- Verify old column names no longer exist
    DECLARE @OldColumnCount INT;
    SELECT @OldColumnCount = COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo'
    AND (
        COLUMN_NAME LIKE '%BilingType%' OR
        COLUMN_NAME LIKE '%Commision%'
    );

    IF @OldColumnCount > 0
    BEGIN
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
    PRINT 'Tables renamed: 6';
    PRINT 'Columns renamed: 9';
    PRINT 'End Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
    PRINT '============================================================';
    PRINT '';
    PRINT 'NEXT STEPS:';
    PRINT '0. Update 17+ stored procedures referencing renamed tables/columns';
    PRINT '1. Update entity models (Phase 1.0 checklist item 5)';
    PRINT '2. Update DbContext (Phase 1.0 checklist item 6)';
    PRINT '3. Update repositories/ViewModels/controllers (Phase 1.0 checklist item 7)';
    PRINT '4. Fix LINQ column references (Phase 1.0 checklist item 8)';
    PRINT '5. Build and test (Phase 1.0 checklist item 9)';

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

-- ===================================================================
-- MANUAL ROLLBACK PROCEDURE (if needed after commit)
-- ===================================================================
/*
If you need to rollback AFTER the transaction committed:

1. STOP ALL APPLICATION INSTANCES
2. Execute database restore:

    RESTORE DATABASE SoloManager_Dev
    FROM DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX.bak'
    WITH REPLACE, RECOVERY;

3. Verify restore:

    SELECT
        TABLE_NAME,
        CASE
            WHEN TABLE_NAME LIKE '%Mappping%' THEN '✓ Old name present'
            WHEN TABLE_NAME LIKE '%Commision%' THEN '✓ Old name present'
            ELSE 'Unexpected table'
        END AS Status
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo'
    AND (
        TABLE_NAME LIKE '%Mappping%' OR
        TABLE_NAME LIKE '%Commision%' OR
        TABLE_NAME LIKE '%Locaion%' OR
        TABLE_NAME LIKE '%BIll%' OR
        TABLE_NAME LIKE '%Attachement%'
    );

4. Rollback code changes using git:
    git reset --hard HEAD~1

5. Restart application instances

Total rollback time: <30 minutes
*/
