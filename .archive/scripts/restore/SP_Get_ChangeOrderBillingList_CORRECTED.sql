-- ===================================================================
-- CORRECTED VERSION - Ready for restore to SoloManager_Dev
-- DATE: 2025-11-15
-- CHANGES: Fixed misspellings and ambiguous column references
--   - FieldTicketBilingType → FieldTicketBillingType (with alias 'ftbt')
--   - BilingTypeId → BillingTypeId
--   - BilingTypeName → BillingTypeName
--   - Added explicit table prefixes to resolve ambiguous joins
-- ===================================================================

CREATE PROCEDURE [dbo].[SP_Get_ChangeOrderBillingList]

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


   SELECT
   cor.ChangeOrderId,
   cor.ChangeOrderName,
    p.ProjectId,
    p.ProjectName,
    isnull(cor.TotalPriceToCustomer,0) AS ProjectTotal,
    isnull(cor.TotalRawUnitCost,0) AS ProjectCost,
    CASE
        WHEN cor.TotalPriceToCustomer != 0
        THEN (cor.TotalPriceToCustomer - cor.TotalRawUnitCost) / cor.TotalPriceToCustomer * 100
        ELSE 0
    END AS Profitmargin,
    COALESCE(currentProjectTotal, 0) AS CurrentProjectTotal,
    COALESCE(payrollCost, 0) +
	---------------Bill Invoice Cost--------------
	isnull((
	SELECT SUM (billEqupCost)
    FROM
    (
        SELECT
            (poinvd.UnitPrice * jtmd.Quantity)  +  (jtmd.Quantity * poinvd.Tax / jtmd.Quantity) as billEqupCost
        from purchaseorder as po
            join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderInvoices as poinv on po.PurchaseOrderId=poinv.PurchaseOrderId
            join PurchaseOrderInvoicedetail as poinvd on poinv.invoiceid=poinvd.invoiceid and jtmd.EquipmentId =poinvd.ItemCodeId
			left join VendorMaster VM ON poinv.VendorId = VM.Id
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
			and LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
            AND V.Id = VM.Id)
   ) EqupCost),0)
 +
	isnull((SELECT SUM (billFleetCost)
    FROM
    (
        SELECT
            (poinvd.UnitPrice * jtmd.Hours)  +  (jtmd.Hours * poinvd.Tax / jtmd.Hours) as billFleetCost
        from purchaseorder as po
            join JobTicketFleetDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderInvoices as poinv on po.PurchaseOrderId=poinv.PurchaseOrderId
            join PurchaseOrderInvoicedetail as poinvd on poinv.invoiceid=poinvd.invoiceid and jtmd.FleetId =poinvd.ItemCodeId
			left join VendorMaster VM ON poinv.VendorId = VM.Id
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
			and LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
            AND V.Id = VM.Id)
    )FleetCost),0)
	+
	isnull((SELECT SUM (billHaulCost)
    FROM
    (
        SELECT
           (poinvd.UnitPrice * jtmd.Quantity)  +  (jtmd.Quantity * poinvd.Tax / jtmd.Quantity) as billHaulCost
        from purchaseorder as po
            join JobTicketHaulDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderInvoices as poinv on po.PurchaseOrderId=poinv.PurchaseOrderId
            join PurchaseOrderInvoicedetail as poinvd on poinv.invoiceid=poinvd.invoiceid and jtmd.HaulId =poinvd.ItemCodeId
			left join VendorMaster VM ON poinv.VendorId = VM.Id
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
			and LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
            AND V.Id = VM.Id)
    ) HaulCost),0)
	+
	isnull((
	SELECT SUM (billServiceCost)
    FROM
    (
        SELECT
           (poinvd.UnitPrice * jtmd.Quantity)  +  (jtmd.Quantity * poinvd.Tax / jtmd.Quantity) as billServiceCost
        from purchaseorder as po
            join JobTicketServiceDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
           join PurchaseOrderInvoices as poinv on po.PurchaseOrderId=poinv.PurchaseOrderId
            join PurchaseOrderInvoicedetail as poinvd on poinv.invoiceid=poinvd.invoiceid and jtmd.ServiceId =poinvd.ItemCodeId
			left join VendorMaster VM ON poinv.VendorId = VM.Id
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
			and LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
            AND V.Id = VM.Id)
    ) ServiceCost),0)
	+
	isnull((
	SELECT SUM (billMaterialCost)
    FROM
    (
        SELECT
            (poinvd.UnitPrice * jtmd.Quantity)  +  (jtmd.Quantity * poinvd.Tax / jtmd.Quantity) as billMaterialCost
        from purchaseorder as po
            join JobTicketMaterialDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderInvoices as poinv on po.PurchaseOrderId=poinv.PurchaseOrderId
            join PurchaseOrderInvoicedetail as poinvd on poinv.invoiceid=poinvd.invoiceid and jtmd.MaterialId =poinvd.ItemCodeId
			left join VendorMaster VM ON poinv.VendorId = VM.Id
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
			and LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
            AND V.Id = VM.Id)
    ) MaterialCost),0)
	-------------------------------------------------------------------------------
	+
	------------- OPEN PO Equipment,Haul,Fleet,Service & Materail JT Cost --------------
	isnull((
	SELECT SUM (openPOEqupCost)
    FROM
    (
        SELECT
            case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
                (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.EquipmentId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            end as openPOEqupCost
        from purchaseorder as po
            join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.EquipmentId =pod.ItemCodeId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
   ) EqupCost),0)
 +
	isnull((SELECT SUM (openPOFleetCost)
    FROM
    (
        SELECT
            case when pod.istaxapply=0 then (jtmd.Hours * pod.UnitPrice) else
                (select ((jtmd.Hours * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Hours * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.FleetId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            end as openPOFleetCost
        from purchaseorder as po
            join JobTicketFleetDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.FleetId =pod.ItemCodeId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
    )FleetCost),0)
	+
	isnull((SELECT SUM (openPOHaulCost)
    FROM
    (
        SELECT
            case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
                (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.HaulId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            end as openPOHaulCost
        from purchaseorder as po
            join JobTicketHaulDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.HaulId =pod.ItemCodeId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
    ) HaulCost),0)
	+
	isnull((
	SELECT SUM (openPOServiceCost)
    FROM
    (
        SELECT
            case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
                (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.ServiceId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            end as openPOServiceCost
        from purchaseorder as po
            join JobTicketServiceDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.ServiceId =pod.ItemCodeId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
    ) ServiceCost),0)
	+
	isnull((
	SELECT SUM (openPOMaterialCost)
    FROM
    (
        SELECT
            case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
                (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.MaterialId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            end as openPOMaterialCost
        from purchaseorder as po
            join JobTicketMaterialDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.MaterialId =pod.ItemCodeId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'ChangeOrder'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId and jt.ChangeOrderRequestId =cor.ChangeOrderId
    ) MaterialCost),0)
	-------------------------------------------------------------------------------
	AS CurrentProjectCost,
    ----CASE
    ----    WHEN currentProjectTotal != 0
    ----    THEN (currentProjectTotal - (COALESCE(payrollCost, 0) + COALESCE(invoiceCost, 0))) / currentProjectTotal * 100
    ----    ELSE 0
    ----END AS ProfitMargin,
	0.00 AS CurrentProfitMargin,
    isnull(cor.TotalPriceToCustomer - COALESCE(currentProjectTotal, 0),0) AS RemainingTotal,
    ----p.TotalRawUnitCost - (COALESCE(payrollCost, 0) + COALESCE(invoiceCost, 0)) AS RemainingCost,
    isnull(cor.TotalRawUnitCost,0)  AS RemainingCost,
    isnull(tickets.Tickets,0) as Tickets,
    isnull(totalBilledOut.TotalBilledOut,0) as TotalBilledOut,
    isnull(cor.TotalPriceToCustomer - totalBilledOut.TotalBilledOut,0) AS RemainingBillOut
FROM
 ChangeOrderRequest as cor
join  Project as p on cor.ProjectId=p.ProjectId
LEFT JOIN (
    SELECT
        jt.ChangeOrderRequestId,
        SUM(jt.TotalJobTicketAmount) AS currentProjectTotal
    FROM
        JobTicket jt
    LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
    WHERE
        jt.ApprovedStatus = 2
        AND jt.BidClassId IS NOT NULL
        AND jt.BidItemId IS NOT NULL
        AND b.BillingTypeName = 'ChangeOrder'
    GROUP BY jt.ChangeOrderRequestId
) currentProject ON cor.ChangeOrderId = currentProject.ChangeOrderRequestId
LEFT JOIN (
    SELECT
        a.ChangeOrderRequestId,
        COUNT(a.JobTicketId) AS Tickets
    FROM
        JobTicket a
    LEFT JOIN FieldTicketBillingType b ON a.BillingTypeId = b.BillingTypeId
    WHERE
        a.ApprovedStatus = 2
        AND a.BidClassId IS NOT NULL
        AND a.BidItemId IS NOT NULL
        AND b.BillingTypeName = 'ChangeOrder'
    GROUP BY a.ChangeOrderRequestId
) tickets ON cor.ChangeOrderId = tickets.ChangeOrderRequestId
LEFT JOIN (
    SELECT
        a.ChangeOrderRequestId,
        SUM(CASE
            WHEN id.IsTaxApply = 1 THEN id.Total + id.Tax
            ELSE id.Total
        END) AS TotalBilledOut
    FROM
        JobTicket a
    LEFT JOIN JobTicketInvoiceDetail id ON a.JobTicketId = id.JobTicketId
    LEFT JOIN FieldTicketBillingType b ON a.BillingTypeId = b.BillingTypeId
    WHERE
        a.ApprovedStatus = 2
        AND a.BidClassId IS NOT NULL
        AND a.BidItemId IS NOT NULL
        AND b.BillingTypeName = 'ChangeOrder'
    GROUP BY a.ChangeOrderRequestId
) totalBilledOut ON cor.ChangeOrderId = totalBilledOut.ChangeOrderRequestId
LEFT JOIN (
    SELECT
        jt.ChangeOrderRequestId,
        SUM(
            CASE
                WHEN uomcv.UnitOfMeasureName = 'Daily' THEN UPS.DayRatePayRate
                WHEN uomcv.UnitOfMeasureName = 'Hourly' THEN UPS.HourlyPayRate * jtemp.Hours
                WHEN uomcv.UnitOfMeasureName = 'OverTime' THEN UPS.HourlyPayRate * COALESCE(UPS.OTRate, 1) * jtemp.Hours
                ELSE 0
            END
        ) AS payrollCost

    FROM
        JobTicket jt
	left join Project proj on jt.ProjectId=proj.ProjectId
    JOIN JobTicketEmployeeDetail jtemp ON jt.JobTicketId = jtemp.JobTicketId
    JOIN UOMforCustomerAndVendor uomcv ON jtemp.UOMforCustomerAndVendorId = uomcv.Id
    JOIN UserPayrollSetting UPS ON jtemp.EmployeeId = UPS.UserId
    LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
    WHERE
        uomcv.Status = 1
        AND uomcv.ApprovedStatus = 2
        AND jt.ApprovedStatus = 2
     and jt.JobDate>=proj.StartDate
	 and jt.JobDate<=proj.TargetCompleteDate
        AND jt.BidClassId IS NOT NULL
        AND jt.BidItemId IS NOT NULL
        AND b.BillingTypeName = 'ChangeOrder'
    GROUP BY jt.ChangeOrderRequestId

) payrollCost ON cor.ChangeOrderId = payrollCost.ChangeOrderRequestId

 WHERE cor.ApprovedStatus = 2  -- Approved
ORDER BY p.CreatedDate DESC;

END
