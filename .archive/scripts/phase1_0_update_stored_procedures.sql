-- ===================================================================
-- Phase 1.0: Update Stored Procedures After Table/Column Renames
-- ===================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Created: 2025-11-15
-- Author: Claude Code + Stephen Baltazar
--
-- PURPOSE: Update 19 stored procedures to reference renamed tables/columns
--
-- RENAME MAPPINGS:
-- Tables:
--   BatchInvoiceMappping → BatchInvoiceMapping
--   BilingTypeBranchMapping → BillingTypeBranchMapping
--   EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
--   UserCommisionAndBonus → UserCommissionAndBonus
--   LeaseLocaionSavage → LeaseLocationSalvage
--   BIllLineItemBillCom → BillLineItemBillCom
--   PurchaseOrderInvoiceAttachement → PurchaseOrderInvoiceAttachment
--   FieldTicketBilingType → FieldTicketBillingType
--
-- Columns:
--   BilingTypeId → BillingTypeId
--   BilingTypeName → BillingTypeName
--   Option4CommisionFrequencyId → Option4CommissionFrequencyId
--   Option5CommisionFrequencyId → Option5CommissionFrequencyId
-- ===================================================================

USE SoloManager_Dev;
GO

PRINT '============================================================';
PRINT 'PHASE 1.0: UPDATING 19 STORED PROCEDURES';
PRINT 'Database: ' + DB_NAME();
PRINT 'Server: ' + @@SERVERNAME;
PRINT 'Start Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

-- This script uses dynamic SQL to update all 19 stored procedures
-- by retrieving their current definitions, applying replacements,
-- and re-creating them.

DECLARE @ProcName NVARCHAR(128);
DECLARE @Definition NVARCHAR(MAX);
DECLARE @UpdatedDefinition NVARCHAR(MAX);
DECLARE @SQL NVARCHAR(MAX);
DECLARE @Counter INT = 0;

-- List of stored procedures to update
DECLARE @ProcsToUpdate TABLE (
    ProcName NVARCHAR(128)
);

INSERT INTO @ProcsToUpdate (ProcName) VALUES
('SP_Datatable_AFENumber'),
('SP_DataTable_CostByProject'),
('SP_DataTable_CostByProject_OLD'),
('SP_DataTable_CostByProject_RP29Nov'),
('SP_DataTable_GrossProfitByProject'),
('SP_Datatable_JobTicket'),
('SP_Datatable_POArchivedList'),
('SP_DataTable_POBatchList'),
('SP_Datatable_POClosedList'),
('SP_Datatable_POList'),
('SP_Datatable_POList_Old'),
('SP_Datatable_POListOptimizedVersion'),
('SP_Datatable_POOpenList'),
('SP_Datatable_POOpenList_Old'),
('SP_DataTable_POReadyToBatchList'),
('SP_DataTable_WorkFlowApprovalList'),
('SP_Get_ChangeOrderBillingList'),
('SP_Get_ProjectBillingList'),
('SP_Get_ProjectBillingList_OLD');

-- Cursor to process each stored procedure
DECLARE proc_cursor CURSOR FOR
SELECT ProcName FROM @ProcsToUpdate ORDER BY ProcName;

OPEN proc_cursor;
FETCH NEXT FROM proc_cursor INTO @ProcName;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT '  → Processing ' + @ProcName + '...';

    -- Get current stored procedure definition
    SELECT @Definition = OBJECT_DEFINITION(OBJECT_ID(@ProcName));

    IF @Definition IS NULL
    BEGIN
        PRINT '    ⚠ WARNING: Could not retrieve definition for ' + @ProcName;
        FETCH NEXT FROM proc_cursor INTO @ProcName;
        CONTINUE;
    END

    -- Apply all replacements (tables and columns)
    SET @UpdatedDefinition = @Definition;

    -- Table replacements
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'BatchInvoiceMappping', 'BatchInvoiceMapping');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'BilingTypeBranchMapping', 'BillingTypeBranchMapping');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'EmployeeCommisionAndBonus', 'EmployeeCommissionAndBonus');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'UserCommisionAndBonus', 'UserCommissionAndBonus');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'LeaseLocaionSavage', 'LeaseLocationSalvage');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'BIllLineItemBillCom', 'BillLineItemBillCom');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'PurchaseOrderInvoiceAttachement', 'PurchaseOrderInvoiceAttachment');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'FieldTicketBilingType', 'FieldTicketBillingType');

    -- Column replacements
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'BilingTypeId', 'BillingTypeId');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'BilingTypeName', 'BillingTypeName');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'Option4CommisionFrequencyId', 'Option4CommissionFrequencyId');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'Option5CommisionFrequencyId', 'Option5CommissionFrequencyId');

    -- Replace CREATE with ALTER for re-creation
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'CREATE PROCEDURE', 'ALTER PROCEDURE');
    SET @UpdatedDefinition = REPLACE(@UpdatedDefinition, 'CREATE PROC', 'ALTER PROC');

    -- Execute the updated definition
    BEGIN TRY
        EXEC sp_executesql @UpdatedDefinition;
        PRINT '    ✓ ' + @ProcName + ' updated successfully';
        SET @Counter = @Counter + 1;
    END TRY
    BEGIN CATCH
        PRINT '    ✗ ERROR updating ' + @ProcName;
        PRINT '    Error: ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM proc_cursor INTO @ProcName;
END

CLOSE proc_cursor;
DEALLOCATE proc_cursor;

PRINT '';
PRINT '============================================================';
PRINT 'STORED PROCEDURE UPDATE COMPLETE';
PRINT 'Procedures updated: ' + CAST(@Counter AS VARCHAR) + ' of 19';
PRINT 'End Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

-- Verification: Check for remaining old references
PRINT 'VERIFICATION: Checking for remaining old references...';
PRINT '';

SELECT
    OBJECT_NAME(object_id) AS StoredProcedure,
    CASE
        WHEN definition LIKE '%BatchInvoiceMappping%' THEN 'BatchInvoiceMappping'
        WHEN definition LIKE '%BilingTypeBranchMapping%' THEN 'BilingTypeBranchMapping'
        WHEN definition LIKE '%EmployeeCommisionAndBonus%' THEN 'EmployeeCommisionAndBonus'
        WHEN definition LIKE '%UserCommisionAndBonus%' THEN 'UserCommisionAndBonus'
        WHEN definition LIKE '%LeaseLocaionSavage%' THEN 'LeaseLocaionSavage'
        WHEN definition LIKE '%BIllLineItemBillCom%' THEN 'BIllLineItemBillCom'
        WHEN definition LIKE '%PurchaseOrderInvoiceAttachement%' THEN 'PurchaseOrderInvoiceAttachement'
        WHEN definition LIKE '%FieldTicketBilingType%' THEN 'FieldTicketBilingType'
        WHEN definition LIKE '%BilingTypeId%' THEN 'BilingTypeId'
        WHEN definition LIKE '%BilingTypeName%' THEN 'BilingTypeName'
        WHEN definition LIKE '%CommisionFrequencyId%' THEN 'CommisionFrequencyId'
    END AS RemainingOldReference
FROM sys.sql_modules
WHERE
    definition LIKE '%BatchInvoiceMappping%'
    OR definition LIKE '%BilingTypeBranchMapping%'
    OR definition LIKE '%EmployeeCommisionAndBonus%'
    OR definition LIKE '%UserCommisionAndBonus%'
    OR definition LIKE '%LeaseLocaionSavage%'
    OR definition LIKE '%BIllLineItemBillCom%'
    OR definition LIKE '%PurchaseOrderInvoiceAttachement%'
    OR definition LIKE '%FieldTicketBilingType%'
    OR definition LIKE '%BilingTypeId%'
    OR definition LIKE '%BilingTypeName%'
    OR definition LIKE '%CommisionFrequencyId%';

IF @@ROWCOUNT = 0
BEGIN
    PRINT '✓ VERIFICATION PASSED: No old references found in stored procedures';
END
ELSE
BEGIN
    PRINT '⚠ WARNING: Some stored procedures still contain old references';
    PRINT '  Manual review recommended';
END

GO
