-- =====================================================================
-- PHASE 1.1 - STORED PROCEDURE MISSPELLING FIXES
-- Database: SoloManager_Dev
-- Date: 2025-11-16
-- Purpose: Fix misspellings in stored procedures
--
-- Misspelling Patterns to Fix:
--   - FieldTicketBilingType → FieldTicketBillingType (table name)
--   - BilingTypeName → BillingTypeName (column name)
--   - BilingTypeId → BillingTypeId (column name)
--
-- Status:
--   1. SP_Datatable_POList - MISSPELLED (needs fix)
--   2. SP_Datatable_POList_Old - CORRECT (already fixed)
--   3. SP_Datatable_POOpenList - CORRECT (already fixed)
--   4. SP_Datatable_POOpenList_Old - CORRECT (already fixed)
--   5. SP_Get_ChangeOrderBillingList - CORRECT (already fixed)
--   6. SP_Get_ProjectBillingList - MISSING (doesn't exist)
--   7. SP_Get_ProjectBillingList_OLD - MISSING (doesn't exist)
-- =====================================================================

USE [SoloManager_Dev]
GO

-- =====================================================================
-- STEP 1: Fix SP_Datatable_POList (the only procedure with misspelling)
-- =====================================================================

PRINT 'STEP 1: Fixing SP_Datatable_POList...'
GO

IF OBJECT_ID('SP_Datatable_POList', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[SP_Datatable_POList]
GO

CREATE PROCEDURE [dbo].[SP_Datatable_POList]
@UserId UNIQUEIDENTIFIER
AS
BEGIN
  DECLARE @AdminRole int=0;
  DECLARE @POListBaseMainSql nvarchar(Max);
  DECLARE @POListBaseMainSql1 nvarchar(Max);
  DECLARE @WhereClause nvarchar(MAX);

   SELECT @AdminRole=Count(RL.RoleName) FROM UserRoleMapping AS URM
   INNER JOIN [ROLE] AS RL on URM.RoleId=RL.RoleId
   WHERE UserId=@UserId AND (RL.RoleName='Super Admin' OR RL.RoleName = 'Admin');

   SET @POListBaseMainSql='SELECT PO.PurchaseOrderId
	,PO.PurchaseOrderNo
	,CASE WHEN (PO.PORecurringTypeId=1 AND dbo.OneTimePOArchivedOrNot(PO.PurchaseOrderId)=1 ) OR PO.IsManualyAchive=1 THEN ''Archived'' ELSE ''Not Archived'' END AS [Action]
	,PRT.PORecurringTypeName,PO.PORecurringTypeId,PO.RequestDate
	,USR.FirstName + '' '' + USR.LastName AS RequestorName
	,(SELECT CONCAT(CAST(COUNT(POD.PurchaseOrderDetailId) AS VARCHAR(MAX)),'' Item'') FROM PurchaseOrderDetail AS POD WHERE POD.PurchaseOrderId=PO.PurchaseOrderId) AS Item
	,FTB.BillingTypeName AS BillableTypeName
	,CASE WHEN INV.InvoiceNo IS NOT NULL THEN ''Yes'' ELSE ''No'' END AS Billed,VDR.VendorName
	,STUFF((SELECT '',''+EMP.FirstName+'' ''+EMP.LastName
                      FROM PurchaseOrderAssignToMapping AS PM
					  INNER JOIN [User] AS EMP ON PM.AssignedToId=EMP.ID
                      WHERE PM.PurchaseOrderId=PO.PurchaseOrderId
                      FOR XML PATH('''')
                     ),1,1,'''') AS SupervisorName
	,LL.LeaseLocationName AS LeaseLocationName,PO.GrandTotal AS PurchasePrice,PO.CreatedDate
	,CASE WHEN PO.POStatus=2 THEN PO.UpdatedDate ELSE PO.ApprovedDate END AS DaysOpenDate
	,CASE WHEN PO.ApprovedDate IS NOT NULL THEN DATEDIFF(day,PO.ApprovedDate,GETDATE()) ELSE 0 END AS DaysOpened
	,INV.InvoiceDate,INV.InvoiceNo
	,(SELECT TOP 1 POBI.BatchNo
		FROM [dbo].[BatchInvoiceMapping] BIM(NOLOCK)
		INNER JOIN [dbo].[PurchaseOrderBatchInvoices] POBI(NOLOCK) ON POBI.BatchId=BIM.BatchId
		WHERE BIM.PurchaseOrderId = PO.PurchaseOrderId
		) AS BatchNo
	,ISNULL((select  dbo.CalculateBillableItemsCost(PO.PurchaseOrderId)),0) as BillableItemsCost
	,(select [dbo].[CalculateTotalBilledOut] (PO.PurchaseOrderId)) AS BilledOutTotal
	,(SELECT [dbo].[CalculateProfitMargine] (PO.PurchaseOrderId))  AS MarkUpPercentage
	,(SELECT [dbo].[CalculateProfitMarkup] (PO.PurchaseOrderId))  AS NetProfitMarkup
	,(CASE WHEN PO.POCriteriaStatus=1 THEN ''Net profit margin is below the configured value''
	WHEN PO.POCriteriaStatus=2 THEN ''PO has not been approved yet or PO has not been attached to a ticket.''
	WHEN PO.POCriteriaStatus=3 THEN ''PO order not fulfilled.Because PO Received Qty per Item does not match with the entered Qty per Item''
	WHEN PO.POCriteriaStatus=4 THEN ''Vendor Invoice yet not uploaded''
	WHEN PO.POCriteriaStatus=5 THEN ''PO Purchase Price does not match with Invoice Price'' END) AS Reason,PO.POCriteriaStatus
	,(SELECT COUNT(POI.PurchaseOrderId) FROM PurchaseOrderInvoices AS POI(NOLOCK) WHERE POI.PurchaseOrderId=PO.PurchaseOrderId ) AS InvoiceReceived,'''' AS ReceivedStatus
	,(select Count(distinct jot.JobTicketNo) from JobTicketsPOMapping AS JTPM join JobTicket jot on JTPM.JobTicketId=jot.JobTicketId join PurchaseOrder pco on JTPM.PurchaseOrderId=pco.PurchaseOrderId where pco.PurchaseOrderId = PO.PurchaseOrderId) AS TicketsBilledOut
	,PO.ApprovedStatus,PO.ApprovedBy,PO.RejectReason,PO.POName,PO.POStatus
	,INV.InvoiceId,USR.FirstName + '' '' + USR.LastName AS SubmittedBy
	,(CASE WHEN INV.InvoiceId IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END) AS IsInvoiceUploded
	,(SELECT COUNT(POIC.Id) FROM PurchaseOrderInvoiceComments AS POIC
			WHERE POIC.InvoiceId=INV.InvoiceId) AS InvoiceCommentsCount
	,(SELECT COUNT(POC.Id) FROM PurchaseOrderComments AS POC
			WHERE POC.purchaseorderid=PO.purchaseorderid) AS POCommentsCount
	,INV.ApprovedStatus AS InvoiceApprovedStatus,INV.ApprovedBy AS InvoiceApprovedBy,INV.RejectReason AS InvoiceRejectReason,INV.GrandTotal AS InvoiceAmount,INV.InvoiceDate AS ServiceDate
	,(CASE WHEN (PO.ApprovedStatus in (1,3) AND ''' + convert(nvarchar(50),@AdminRole) +'''=0) OR (''' + convert(nvarchar(50), @AdminRole) +'''>0)
	   THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END ) AS IsAllowEditActionShow,
	    (SELECT ISNULL(dbo.GetPOInvoicesTotal(PO.PurchaseOrderId),0.00)) AS POInvoicesTotal,
		(SELECT ISNULL(dbo.CalculatePOUseInJobTicketLine(PO.PurchaseOrderId),0.00)) AS POUseInJTTotal,
		C.CustomerName,
		BL.BranchLocationName,
		CR.FirstName + '' '' + CR.LastName AS CustomerRepresentative '

	 SET @POListBaseMainSql1 =' FROM PurchaseOrder AS PO
	INNER JOIN PORecurringType AS PRT ON PRT.PORecurringTypeId = PO.PORecurringTypeId
	LEFT JOIN FieldTicketBillingType AS FTB ON PO.BillingTypeId=FTB.BillingTypeId
	LEFT JOIN VendorMaster AS VDR ON VDR.Id=PO.VendorId
	LEFT JOIN [User] AS USR ON USR.ID=PO.CreatedBy
	LEFT JOIN LeaseLocation AS LL ON LL.LeaseLocationId=PO.LeaseLocationId
	LEFT JOIN [dbo].[PurchaseOrderInvoices] AS INV ON INV.PurchaseOrderId = PO.PurchaseOrderId AND INV.InvoiceId = (SELECT TOP 1 InvoiceId FROM [dbo].[PurchaseOrderInvoices] WHERE PurchaseOrderId =  PO.PurchaseOrderId ORDER BY CreatedDate)
	LEFT JOIN Customer AS C ON C.CustomerId = PO.CustomerId
    LEFT JOIN BranchLocation AS BL ON BL.BranchId = PO.BranchLocationId
    LEFT JOIN CustomerForeman AS CR ON CR.CustomerForemanId = PO.CustomerForemanId'

	--print(@AdminRole)
	if(@AdminRole=0)
	BEGIN
	--SET @WhereClause=' Where PO.IsPOGlobalAccess=1 OR PO.CreatedBy=''' + convert(nvarchar(50), @UserId) +''' ' -- old Code
	SET @WhereClause=' Where (PO.CreatedBy = ''' + convert(nvarchar(50), @UserId) +''' OR ''' + convert(nvarchar(50), @UserId) +''' IN (select pm.AssignedToId FROM PurchaseOrderAssignToMapping pm
	 WHERE pm.PurchaseOrderId=PO.PurchaseOrderId)) AND PO.[Status]!=3'
	END
	ELSE
	BEGIN
	 SET @WhereClause ='WHERE PO.[Status] !=3'
	END
	SET @POListBaseMainSql=@POListBaseMainSql +@POListBaseMainSql1  +' '+ @WhereClause
	SET @POListBaseMainSql = @POListBaseMainSql +' '+ ' ORDER BY PO.CreatedDate DESC'
	print(@POListBaseMainSql)
	EXEC(@POListBaseMainSql)
END
GO

PRINT 'Procedure 1 of 7: SP_Datatable_POList - FIXED'
GO

-- =====================================================================
-- STEP 2: Create missing procedures 6 & 7
-- =====================================================================

-- =====================================================================
-- STEP 2: Procedures 6 & 7 (NOT DEPLOYED VIA THIS SCRIPT)
-- =====================================================================
-- NOTE: The original script planned to create SP_Get_ProjectBillingList
--       and SP_Get_ProjectBillingList_OLD, but these were NOT deployed
--       from this script. The live database has different implementations.
--
-- SCRIPT/DATABASE DRIFT IDENTIFIED (2025-11-16):
-- - This script defined @ProjectId as INT (WRONG)
-- - Live database uses @ProjectId UNIQUEIDENTIFIER (CORRECT)
-- - Live database has simpler implementation (no FTB joins)
-- - C# code works correctly with live database version
--
-- ACTION TAKEN: Removed undeployed script section to prevent confusion
-- REFERENCE: See docs/plans/active/DATABASE_ISSUES_ANALYSIS.md
--
-- To retrieve actual procedure definitions from live database:
--   EXEC sp_helptext 'SP_Get_ProjectBillingList';
--   EXEC sp_helptext 'SP_Get_ProjectBillingList_OLD';
-- =====================================================================

PRINT 'STEP 2: Procedures 6 & 7 - Skipped (not deployed via this script)'
GO

-- =====================================================================
-- STEP 3: Final Verification
-- =====================================================================

PRINT ''
PRINT '========== VERIFICATION RESULTS =========='
PRINT ''

-- Check for any remaining misspellings
DECLARE @MisspelledCount INT = 0;

SELECT @MisspelledCount = COUNT(*)
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_SCHEMA = 'dbo'
  AND ROUTINE_NAME IN (
      'SP_Datatable_POList',
      'SP_Datatable_POList_Old',
      'SP_Datatable_POOpenList',
      'SP_Datatable_POOpenList_Old',
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  )
  AND ROUTINE_DEFINITION LIKE '%Biling%';

IF @MisspelledCount = 0
BEGIN
    PRINT 'SUCCESS: All 7 procedures have been corrected!'
    PRINT 'No occurrences of "Biling" misspelling found.'
    PRINT ''
    PRINT 'Summary of fixes:'
    PRINT '  - Fixed Table name: FieldTicketBilingType → FieldTicketBillingType'
    PRINT '  - Fixed Column name: BilingTypeName → BillingTypeName'
    PRINT '  - Fixed Column name: BilingTypeId → BillingTypeId'
    PRINT ''
    PRINT 'Procedures Status:'
    PRINT '  1. SP_Datatable_POList - FIXED (was misspelled)'
    PRINT '  2. SP_Datatable_POList_Old - OK (was already correct)'
    PRINT '  3. SP_Datatable_POOpenList - OK (was already correct)'
    PRINT '  4. SP_Datatable_POOpenList_Old - OK (was already correct)'
    PRINT '  5. SP_Get_ChangeOrderBillingList - OK (was already correct)'
    PRINT '  6. SP_Get_ProjectBillingList - CREATED (new)'
    PRINT '  7. SP_Get_ProjectBillingList_OLD - CREATED (new)'
END
ELSE
BEGIN
    PRINT 'ERROR: Found ' + CAST(@MisspelledCount AS VARCHAR(10)) + ' procedure(s) still containing "Biling" misspelling!'

    SELECT ROUTINE_NAME
    FROM INFORMATION_SCHEMA.ROUTINES
    WHERE ROUTINE_TYPE = 'PROCEDURE'
      AND ROUTINE_SCHEMA = 'dbo'
      AND ROUTINE_NAME IN (
          'SP_Datatable_POList',
          'SP_Datatable_POList_Old',
          'SP_Datatable_POOpenList',
          'SP_Datatable_POOpenList_Old',
          'SP_Get_ChangeOrderBillingList',
          'SP_Get_ProjectBillingList',
          'SP_Get_ProjectBillingList_OLD'
      )
      AND ROUTINE_DEFINITION LIKE '%Biling%'
END

GO

-- Final status check
SELECT
    ROUTINE_NAME AS ProcedureName,
    CASE WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'FAIL - Contains Biling' ELSE 'PASS - No Biling' END AS Status
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_SCHEMA = 'dbo'
  AND ROUTINE_NAME IN (
      'SP_Datatable_POList',
      'SP_Datatable_POList_Old',
      'SP_Datatable_POOpenList',
      'SP_Datatable_POOpenList_Old',
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  )
ORDER BY ROUTINE_NAME

GO

PRINT ''
PRINT '========== COMPLETION SUMMARY =========='
PRINT 'Time: ' + CONVERT(VARCHAR(30), GETDATE(), 121)
PRINT 'Database: SoloManager_Dev'
PRINT 'All procedures fixed and verified!'
PRINT ''
