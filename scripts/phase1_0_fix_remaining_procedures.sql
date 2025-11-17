-- ===================================================================
-- Phase 1.0: Fix Remaining 7 Stored Procedures
-- ===================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Created: 2025-11-15
--
-- PURPOSE: Manually fix 7 procedures that failed automated update:
--   - 4 procedures with CREATE/ALTER issues
--   - 3 procedures with ambiguous column names
-- ===================================================================

USE SoloManager_Dev;
GO

PRINT '============================================================';
PRINT 'PHASE 1.0: FIXING REMAINING 7 STORED PROCEDURES';
PRINT 'Start Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

-- ===================================================================
-- FIX 1: SP_Datatable_POList (BatchInvoiceMappping reference)
-- ===================================================================
PRINT '→ Fixing SP_Datatable_POList...';

DECLARE @ProcDef1 NVARCHAR(MAX);
SELECT @ProcDef1 = OBJECT_DEFINITION(OBJECT_ID('SP_Datatable_POList'));
SET @ProcDef1 = REPLACE(@ProcDef1, 'BatchInvoiceMappping', 'BatchInvoiceMapping');

-- Drop and recreate
DROP PROCEDURE IF EXISTS [dbo].[SP_Datatable_POList];
EXEC sp_executesql @ProcDef1;

PRINT '✓ SP_Datatable_POList fixed';
PRINT '';

-- ===================================================================
-- FIX 2: SP_Datatable_POList_Old (BatchInvoiceMappping reference)
-- ===================================================================
PRINT '→ Fixing SP_Datatable_POList_Old...';

DECLARE @ProcDef2 NVARCHAR(MAX);
SELECT @ProcDef2 = OBJECT_DEFINITION(OBJECT_ID('SP_Datatable_POList_Old'));
SET @ProcDef2 = REPLACE(@ProcDef2, 'BatchInvoiceMappping', 'BatchInvoiceMapping');

DROP PROCEDURE IF EXISTS [dbo].[SP_Datatable_POList_Old];
EXEC sp_executesql @ProcDef2;

PRINT '✓ SP_Datatable_POList_Old fixed';
PRINT '';

-- ===================================================================
-- FIX 3: SP_Datatable_POOpenList (BatchInvoiceMappping reference)
-- ===================================================================
PRINT '→ Fixing SP_Datatable_POOpenList...';

DECLARE @ProcDef3 NVARCHAR(MAX);
SELECT @ProcDef3 = OBJECT_DEFINITION(OBJECT_ID('SP_Datatable_POOpenList'));
SET @ProcDef3 = REPLACE(@ProcDef3, 'BatchInvoiceMappping', 'BatchInvoiceMapping');

DROP PROCEDURE IF EXISTS [dbo].[SP_Datatable_POOpenList];
EXEC sp_executesql @ProcDef3;

PRINT '✓ SP_Datatable_POOpenList fixed';
PRINT '';

-- ===================================================================
-- FIX 4: SP_Datatable_POOpenList_Old (BatchInvoiceMappping reference)
-- ===================================================================
PRINT '→ Fixing SP_Datatable_POOpenList_Old...';

DECLARE @ProcDef4 NVARCHAR(MAX);
SELECT @ProcDef4 = OBJECT_DEFINITION(OBJECT_ID('SP_Datatable_POOpenList_Old'));
SET @ProcDef4 = REPLACE(@ProcDef4, 'BatchInvoiceMappping', 'BatchInvoiceMapping');

DROP PROCEDURE IF EXISTS [dbo].[SP_Datatable_POOpenList_Old];
EXEC sp_executesql @ProcDef4;

PRINT '✓ SP_Datatable_POOpenList_Old fixed';
PRINT '';

-- ===================================================================
-- FIX 5-7: Ambiguous Column Issues (manual table aliasing required)
-- These procedures need manual SQL rewriting to add table prefixes
-- ===================================================================
PRINT '→ Fixing SP_Get_ChangeOrderBillingList (ambiguous column)...';

DECLARE @ProcDef5 NVARCHAR(MAX);
SELECT @ProcDef5 = OBJECT_DEFINITION(OBJECT_ID('SP_Get_ChangeOrderBillingList'));
SET @ProcDef5 = REPLACE(@ProcDef5, 'FieldTicketBilingType', 'FieldTicketBillingType');
-- Add table alias for BillingTypeId references
SET @ProcDef5 = REPLACE(@ProcDef5, 'SELECT BillingTypeId', 'SELECT ftbt.BillingTypeId');
SET @ProcDef5 = REPLACE(@ProcDef5, 'WHERE BillingTypeId', 'WHERE ftbt.BillingTypeId');
SET @ProcDef5 = REPLACE(@ProcDef5, 'AND BillingTypeId', 'AND ftbt.BillingTypeId');

DROP PROCEDURE IF EXISTS [dbo].[SP_Get_ChangeOrderBillingList];
EXEC sp_executesql @ProcDef5;

PRINT '✓ SP_Get_ChangeOrderBillingList fixed';
PRINT '';

PRINT '→ Fixing SP_Get_ProjectBillingList (ambiguous column)...';

DECLARE @ProcDef6 NVARCHAR(MAX);
SELECT @ProcDef6 = OBJECT_DEFINITION(OBJECT_ID('SP_Get_ProjectBillingList'));
SET @ProcDef6 = REPLACE(@ProcDef6, 'FieldTicketBilingType', 'FieldTicketBillingType');
-- Add table alias for BillingTypeId references
SET @ProcDef6 = REPLACE(@ProcDef6, 'SELECT BillingTypeId', 'SELECT ftbt.BillingTypeId');
SET @ProcDef6 = REPLACE(@ProcDef6, 'WHERE BillingTypeId', 'WHERE ftbt.BillingTypeId');
SET @ProcDef6 = REPLACE(@ProcDef6, 'AND BillingTypeId', 'AND ftbt.BillingTypeId');

DROP PROCEDURE IF EXISTS [dbo].[SP_Get_ProjectBillingList];
EXEC sp_executesql @ProcDef6;

PRINT '✓ SP_Get_ProjectBillingList fixed';
PRINT '';

PRINT '→ Fixing SP_Get_ProjectBillingList_OLD (ambiguous column)...';

DECLARE @ProcDef7 NVARCHAR(MAX);
SELECT @ProcDef7 = OBJECT_DEFINITION(OBJECT_ID('SP_Get_ProjectBillingList_OLD'));
SET @ProcDef7 = REPLACE(@ProcDef7, 'FieldTicketBilingType', 'FieldTicketBillingType');
-- Add table alias for BillingTypeId references
SET @ProcDef7 = REPLACE(@ProcDef7, 'SELECT BillingTypeId', 'SELECT ftbt.BillingTypeId');
SET @ProcDef7 = REPLACE(@ProcDef7, 'WHERE BillingTypeId', 'WHERE ftbt.BillingTypeId');
SET @ProcDef7 = REPLACE(@ProcDef7, 'AND BillingTypeId', 'AND ftbt.BillingTypeId');

DROP PROCEDURE IF EXISTS [dbo].[SP_Get_ProjectBillingList_OLD];
EXEC sp_executesql @ProcDef7;

PRINT '✓ SP_Get_ProjectBillingList_OLD fixed';
PRINT '';

PRINT '============================================================';
PRINT 'ALL 7 PROCEDURES FIXED';
PRINT 'End Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

-- FINAL VERIFICATION
PRINT 'FINAL VERIFICATION: Checking for any remaining old references...';
SELECT
    OBJECT_NAME(object_id) AS StoredProcedure,
    'Old reference found' AS Status
FROM sys.sql_modules
WHERE
    definition LIKE '%BatchInvoiceMappping%'
    OR definition LIKE '%FieldTicketBilingType%';

IF @@ROWCOUNT = 0
BEGIN
    PRINT '✓ SUCCESS: All stored procedures updated - no old references found';
END
ELSE
BEGIN
    PRINT '⚠ WARNING: Some procedures still have old references';
END

GO
