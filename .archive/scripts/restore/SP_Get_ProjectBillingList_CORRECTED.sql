-- ===================================================================
-- CORRECTED VERSION - Ready for restore to SoloManager_Dev
-- DATE: 2025-11-15
-- CHANGES: Fixed misspellings and ambiguous column references
--   - FieldTicketBilingType → FieldTicketBillingType (with alias 'ftbt')
--   - BilingTypeId → BillingTypeId
--   - BilingTypeName → BillingTypeName
--   - Added explicit table prefixes to resolve ambiguous joins
-- ===================================================================

CREATE PROCEDURE [dbo].[SP_Get_ProjectBillingList]

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

  -------- (JTQty - BillQty) 0 > then unitprice open po cost esle 0 --------------

  WITH JTEquipmentQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.EquipmentId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketEquipmentsDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderDetail AS pod ON jtmd.PurchaseOrderId = pod.PurchaseOrderId
        AND jtmd.EquipmentId = pod.ItemCodeId
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
),
BilledEquQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.EquipmentId,
        SUM(poinvd.Quantity) AS BillEquQty
    FROM purchaseorder AS po
    JOIN JobTicketEquipmentsDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderInvoices AS poinv ON po.PurchaseOrderId = poinv.PurchaseOrderId
    JOIN PurchaseOrderInvoicedetail AS poinvd ON poinv.invoiceid = poinvd.invoiceid
        AND jtmd.EquipmentId = poinvd.ItemCodeId
    LEFT JOIN VendorMaster VM ON poinv.VendorId = VM.Id
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
        AND LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
                AND V.Id = VM.Id
        )
    GROUP BY jtmd.PurchaseOrderId, jtmd.EquipmentId
),
JTFleetQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.FleetId,
        jtmd.Hours AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketFleetDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderDetail AS pod ON jtmd.PurchaseOrderId = pod.PurchaseOrderId
        AND jtmd.FleetId = pod.ItemCodeId
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
),
BilledFleetQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.FleetId,
        SUM(poinvd.Quantity) AS BillEquQty
    FROM purchaseorder AS po
    JOIN JobTicketFleetDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderInvoices AS poinv ON po.PurchaseOrderId = poinv.PurchaseOrderId
    JOIN PurchaseOrderInvoicedetail AS poinvd ON poinv.invoiceid = poinvd.invoiceid
        AND jtmd.FleetId = poinvd.ItemCodeId
    LEFT JOIN VendorMaster VM ON poinv.VendorId = VM.Id
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
        AND LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
                AND V.Id = VM.Id
        )
    GROUP BY jtmd.PurchaseOrderId, jtmd.FleetId
),
JTHaulQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.HaulId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketHaulDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderDetail AS pod ON jtmd.PurchaseOrderId = pod.PurchaseOrderId
        AND jtmd.HaulId = pod.ItemCodeId
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
),
BilledHaulQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.HaulId,
        SUM(poinvd.Quantity) AS BillEquQty
    FROM purchaseorder AS po
    JOIN JobTicketHaulDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderInvoices AS poinv ON po.PurchaseOrderId = poinv.PurchaseOrderId
    JOIN PurchaseOrderInvoicedetail AS poinvd ON poinv.invoiceid = poinvd.invoiceid
        AND jtmd.HaulId = poinvd.ItemCodeId
    LEFT JOIN VendorMaster VM ON poinv.VendorId = VM.Id
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
        AND LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
                AND V.Id = VM.Id
        )
    GROUP BY jtmd.PurchaseOrderId, jtmd.HaulId
),
JTMaterialQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.MaterialId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketMaterialDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderDetail AS pod ON jtmd.PurchaseOrderId = pod.PurchaseOrderId
        AND jtmd.MaterialId = pod.ItemCodeId
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
),
BilledMaterialQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.MaterialId,
        SUM(poinvd.Quantity) AS BillEquQty
    FROM purchaseorder AS po
    JOIN JobTicketMaterialDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderInvoices AS poinv ON po.PurchaseOrderId = poinv.PurchaseOrderId
    JOIN PurchaseOrderInvoicedetail AS poinvd ON poinv.invoiceid = poinvd.invoiceid
        AND jtmd.MaterialId = poinvd.ItemCodeId
    LEFT JOIN VendorMaster VM ON poinv.VendorId = VM.Id
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
        AND LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
                AND V.Id = VM.Id
        )
    GROUP BY jtmd.PurchaseOrderId, jtmd.MaterialId
),
JTServiceQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.ServiceId,
        jtmd.Quantity AS JTEquQty
    FROM purchaseorder AS po
    JOIN JobTicketServiceDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderDetail AS pod ON jtmd.PurchaseOrderId = pod.PurchaseOrderId
        AND jtmd.ServiceId = pod.ItemCodeId
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
),
BilledServiceQty AS (
    SELECT
        jtmd.PurchaseOrderId,
        jtmd.ServiceId,
        SUM(poinvd.Quantity) AS BillEquQty
    FROM purchaseorder AS po
    JOIN JobTicketServiceDetail AS jtmd ON po.PurchaseOrderId = jtmd.PurchaseOrderId
    JOIN JobTicket AS jt ON jtmd.JobTicketId = jt.JobTicketId
        AND jt.ApprovedStatus != 3
    JOIN FieldTicketBillingType ftbt ON jt.BillingTypeId = ftbt.BillingTypeId
    JOIN PurchaseOrderInvoices AS poinv ON po.PurchaseOrderId = poinv.PurchaseOrderId
    JOIN PurchaseOrderInvoicedetail AS poinvd ON poinv.invoiceid = poinvd.invoiceid
        AND jtmd.ServiceId = poinvd.ItemCodeId
    LEFT JOIN VendorMaster VM ON poinv.VendorId = VM.Id
    WHERE POStatus = 1
        AND po.ApprovedStatus = 2
        AND POCriteriaStatus != 0
        AND po.Status != 3
        AND ftbt.BillingTypeName = 'Bid'
        AND jt.ProjectId IS NOT NULL
        AND LOWER(poinv.InvoiceNo) NOT IN (
            SELECT LOWER(InvoiceNo)
            FROM ProcessBill PB
            JOIN VendorMaster V ON PB.VendorName = V.VendorName
            WHERE PB.[Status] != 3
                AND V.Id = VM.Id
        )
    GROUP BY jtmd.PurchaseOrderId, jtmd.ServiceId
)


  SELECT
    p.ProjectId,
    p.ProjectName,
    p.TotalPriceToCustomer AS ProjectTotal,
    p.TotalRawUnitCost AS ProjectCost,
    CASE
        WHEN p.TotalPriceToCustomer != 0
        THEN (p.TotalPriceToCustomer - p.TotalRawUnitCost) / p.TotalPriceToCustomer * 100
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
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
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
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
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
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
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
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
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
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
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
		 CASE
                    WHEN (eq.JTEquQty - bq.BillEquQty) > 0 THEN
                        CASE
                            WHEN pod.istaxapply = 0 THEN
                                (eq.JTEquQty - bq.BillEquQty) * pod.UnitPrice
                            ELSE
                                ((eq.JTEquQty - bq.BillEquQty) * pod.UnitPrice) *
                                (
                                    SELECT SUM(TaxRatePercentage) / 100
                                    FROM itemtaxratesdetail AS itrd
                                    WHERE jtmd.EquipmentId = itrd.ItemCodeId
                                        AND po.VendorId = itrd.VendorId
                                        AND itrd.ApprovedStatus = 2
                                )
                        END
                    ELSE 0
                END AS openPOEqupCost
            --case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
            --    (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.EquipmentId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            --end as openPOEqupCost
        from purchaseorder as po
            join JobTicketEquipmentsDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.EquipmentId =pod.ItemCodeId
			 LEFT JOIN JTEquipmentQty AS eq ON eq.PurchaseOrderId = po.PurchaseOrderId AND eq.EquipmentId = jtmd.EquipmentId
            LEFT JOIN BilledEquQty AS bq ON bq.PurchaseOrderId = po.PurchaseOrderId AND bq.EquipmentId = jtmd.EquipmentId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
   ) EqupCost),0)
 +
	isnull((SELECT SUM (openPOFleetCost)
    FROM
    (
        SELECT
            --case when pod.istaxapply=0 then (jtmd.Hours * pod.UnitPrice) else
            --    (select ((jtmd.Hours * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Hours * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.FleetId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            --end
			 CASE
                    WHEN (fq.JTEquQty - bfq.BillEquQty) > 0 THEN
                        CASE
                            WHEN pod.istaxapply = 0 THEN
                                (fq.JTEquQty - bfq.BillEquQty) * pod.UnitPrice
                            ELSE
                                ((fq.JTEquQty - bfq.BillEquQty) * pod.UnitPrice) *
                                (
                                    SELECT SUM(TaxRatePercentage) / 100
                                    FROM itemtaxratesdetail AS itrd
                                    WHERE jtmd.FleetId = itrd.ItemCodeId
                                        AND po.VendorId = itrd.VendorId
                                        AND itrd.ApprovedStatus = 2
                                )
                        END
                    ELSE 0
                END
			as openPOFleetCost
        from purchaseorder as po
            join JobTicketFleetDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.FleetId =pod.ItemCodeId
			LEFT JOIN JTFleetQty AS fq ON fq.PurchaseOrderId = po.PurchaseOrderId AND fq.FleetId = jtmd.FleetId
            LEFT JOIN BilledFleetQty AS bfq ON bfq.PurchaseOrderId = po.PurchaseOrderId AND bfq.FleetId = jtmd.FleetId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
    )FleetCost),0)
	+
	isnull((SELECT SUM (openPOHaulCost)
    FROM
    (
        SELECT
		 CASE
                    WHEN (hq.JTEquQty - bhq.BillEquQty) > 0 THEN
                        CASE
                            WHEN pod.istaxapply = 0 THEN
                                (hq.JTEquQty - bhq.BillEquQty) * pod.UnitPrice
                            ELSE
                                ((hq.JTEquQty - bhq.BillEquQty) * pod.UnitPrice) *
                                (
                                    SELECT SUM(TaxRatePercentage) / 100
                                    FROM itemtaxratesdetail AS itrd
                                    WHERE jtmd.HaulId = itrd.ItemCodeId
                                        AND po.VendorId = itrd.VendorId
                                        AND itrd.ApprovedStatus = 2
                                )
                        END
                    ELSE 0
                END
            --case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
            --    (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.HaulId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            --end
			as openPOHaulCost
        from purchaseorder as po
            join JobTicketHaulDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.HaulId =pod.ItemCodeId
			LEFT JOIN JTHaulQty AS hq ON hq.PurchaseOrderId = po.PurchaseOrderId AND hq.HaulId = jtmd.HaulId
            LEFT JOIN BilledHaulQty AS bhq ON bhq.PurchaseOrderId = po.PurchaseOrderId AND bhq.HaulId = jtmd.HaulId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
    ) HaulCost),0)
	+
	isnull((
	SELECT SUM (openPOServiceCost)
    FROM
    (
        SELECT
            --case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
            --    (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.ServiceId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            --end
			CASE
                    WHEN (sq.JTEquQty - bsq.BillEquQty) > 0 THEN
                        CASE
                            WHEN pod.istaxapply = 0 THEN
                                (sq.JTEquQty - bsq.BillEquQty) * pod.UnitPrice
                            ELSE
                                ((sq.JTEquQty - bsq.BillEquQty) * pod.UnitPrice) *
                                (
                                    SELECT SUM(TaxRatePercentage) / 100
                                    FROM itemtaxratesdetail AS itrd
                                    WHERE jtmd.ServiceId = itrd.ItemCodeId
                                        AND po.VendorId = itrd.VendorId
                                        AND itrd.ApprovedStatus = 2
                                )
                        END
                    ELSE 0
                END
			as openPOServiceCost
        from purchaseorder as po
            join JobTicketServiceDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.ServiceId =pod.ItemCodeId
			LEFT JOIN JTServiceQty AS sq ON sq.PurchaseOrderId = po.PurchaseOrderId AND sq.ServiceId = jtmd.ServiceId
            LEFT JOIN BilledServiceQty AS bsq ON bsq.PurchaseOrderId = po.PurchaseOrderId AND bsq.ServiceId = jtmd.ServiceId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
    ) ServiceCost),0)
	+
	isnull((
	SELECT SUM (openPOMaterialCost)
    FROM
    (
        SELECT
            --case when pod.istaxapply=0 then (jtmd.Quantity * pod.UnitPrice) else
            --    (select ((jtmd.Quantity * pod.UnitPrice) * sum(TaxRatePercentage)) / 100 + (jtmd.Quantity * pod.UnitPrice)   from itemtaxratesdetail as itrd  where jtmd.MaterialId=itrd.ItemCodeId and po.VendorId= itrd.VendorId and itrd.ApprovedStatus=2)
            --end
			CASE
                    WHEN (mq.JTEquQty - bmq.BillEquQty) > 0 THEN
                        CASE
                            WHEN pod.istaxapply = 0 THEN
                                (mq.JTEquQty - bmq.BillEquQty) * pod.UnitPrice
                            ELSE
                                ((mq.JTEquQty - bmq.BillEquQty) * pod.UnitPrice) *
                                (
                                    SELECT SUM(TaxRatePercentage) / 100
                                    FROM itemtaxratesdetail AS itrd
                                    WHERE jtmd.MaterialId = itrd.ItemCodeId
                                        AND po.VendorId = itrd.VendorId
                                        AND itrd.ApprovedStatus = 2
                                )
                        END
                    ELSE 0
                END
			as openPOMaterialCost
        from purchaseorder as po
            join JobTicketMaterialDetail as jtmd on po.PurchaseOrderId =jtmd.PurchaseOrderId
            join JobTicket as jt on jtmd.JobTicketId =jt.JobTicketId and jt.ApprovedStatus !=3
            join FieldTicketBillingType ftbt on jt.BillingTypeId = ftbt.BillingTypeId
            join PurchaseOrderDetail as pod on jtmd.PurchaseOrderId= pod.PurchaseOrderId and jtmd.MaterialId =pod.ItemCodeId
			LEFT JOIN JTMaterialQty AS mq ON mq.PurchaseOrderId = po.PurchaseOrderId AND mq.MaterialId = jtmd.MaterialId
            LEFT JOIN BilledMaterialQty AS bmq ON mq.PurchaseOrderId = po.PurchaseOrderId AND bmq.MaterialId = jtmd.MaterialId
        where  POStatus=1
            and po.ApprovedStatus=2
            and POCriteriaStatus !=0
            and po.Status !=3
            and ftbt.BillingTypeName = 'Bid'
            and jt.ProjectId is not null
			and jt.ProjectId=p.ProjectId and po.ProjectId=p.ProjectId
    ) MaterialCost),0)
	-------------------------------------------------------------------------------
	AS CurrentProjectCost,
    ----CASE
    ----    WHEN currentProjectTotal != 0
    ----    THEN (currentProjectTotal - (COALESCE(payrollCost, 0) + COALESCE(invoiceCost, 0))) / currentProjectTotal * 100
    ----    ELSE 0
    ----END AS ProfitMargin,
	0.00 AS CurrentProfitMargin,
    p.TotalPriceToCustomer - COALESCE(currentProjectTotal, 0) AS RemainingTotal,
    ----p.TotalRawUnitCost - (COALESCE(payrollCost, 0) + COALESCE(invoiceCost, 0)) AS RemainingCost,
    p.TotalRawUnitCost  AS RemainingCost,
    isnull(tickets.Tickets,0) as Tickets,
    isnull(totalBilledOut.TotalBilledOut,0) as TotalBilledOut,
    isnull(p.TotalPriceToCustomer - totalBilledOut.TotalBilledOut,0) AS RemainingBillOut
FROM
    Project p
LEFT JOIN (
    SELECT
        jt.ProjectId,
        SUM(jt.TotalJobTicketAmount) AS currentProjectTotal
    FROM
        JobTicket jt
    LEFT JOIN FieldTicketBillingType b ON jt.BillingTypeId = b.BillingTypeId
    WHERE
        jt.ApprovedStatus = 2
        AND jt.BidClassId IS NOT NULL
        AND jt.BidItemId IS NOT NULL
        AND b.BillingTypeName != 'ChangeOrder'
    GROUP BY jt.ProjectId
) currentProject ON p.ProjectId = currentProject.ProjectId
LEFT JOIN (
    SELECT
        a.ProjectId,
        COUNT(a.JobTicketId) AS Tickets
    FROM
        JobTicket a
    LEFT JOIN FieldTicketBillingType b ON a.BillingTypeId = b.BillingTypeId
    WHERE
        a.ApprovedStatus = 2
        AND a.BidClassId IS NOT NULL
        AND a.BidItemId IS NOT NULL
        AND b.BillingTypeName != 'ChangeOrder'
    GROUP BY a.ProjectId
) tickets ON p.ProjectId = tickets.ProjectId
--LEFT JOIN (
--    SELECT
--        a.ProjectId,
--        SUM(CASE
--            WHEN id.IsTaxApply = 1 THEN id.Total + id.Tax
--            ELSE id.Total
--        END) AS TotalBilledOut
--    FROM
--        JobTicket a
--    LEFT JOIN JobTicketInvoiceDetail id ON a.JobTicketId = id.JobTicketId
--    LEFT JOIN FieldTicketBillingType b ON a.BillingTypeId = b.BillingTypeId
--    WHERE
--        a.ApprovedStatus = 2
--        AND a.BidClassId IS NOT NULL
--        AND a.BidItemId IS NOT NULL
--        AND b.BillingTypeName != 'ChangeOrder'
--    GROUP BY a.ProjectId
--) totalBilledOut ON p.ProjectId = totalBilledOut.ProjectId
LEFT JOIN (
    SELECT
        a.ProjectId,
        SUM(a.GrandTotal) AS TotalBilledOut
    FROM
        [ProjectInvoice] a
    WHERE
        a.[Status] = 1
    GROUP BY a.ProjectId
) totalBilledOut ON p.ProjectId = totalBilledOut.ProjectId
LEFT JOIN (
    SELECT
        jt.ProjectId,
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
        AND b.BillingTypeName != 'ChangeOrder'
    GROUP BY jt.ProjectId

) payrollCost ON p.ProjectId = payrollCost.ProjectId


 WHERE p.ApprovedStatus = 2  -- Approved
ORDER BY p.CreatedDate DESC;



END

