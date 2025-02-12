using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorPurchaseOrders
    {
        public Guid PurchaseOrderId { get; set; }

        public string PORecurringTypeName { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string CreadtedByName { get; set; }

        public DateTime CreatedDate { get; set; }

        public string PaymentMethodName { get; set; }

        public string LeaseLocationName { get; set; }

        public string BranchLocationName { get; set; }

        public decimal GrandTotal { get; set; }

        public Guid InvoiceId { get; set; }
        public string InvoiceNo { get; set; }

        public decimal InvoiceAmount { get; set; }
        public string FileName { get; set; }

        public int POStatus { get; set; }

        public string POStatusText
        {
            get
            {
                if (POStatus == (int)POStatusEnum.Open)
                    return CommonString.PO_Open;
                else if (POStatus == (int)POStatusEnum.ReadyToBatch)
                    return CommonString.PO_ReadyToBatch;
                else if (POStatus == (int)POStatusEnum.ApproveAndSendToBillDotCom)
                    return CommonString.PO_ApproveAndSendToBillDotCom;
                else if (POStatus == (int)POStatusEnum.Close)
                    return CommonString.PO_Close;
                else
                    return "";
            }
        }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    return CommonString.Draft;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int InvoiceCommentsCount { get; set; }

        public string InvoiceApprovedBy { get; set; }

        public int InvoiceApprovedStatus { get; set; }

        public string InvoiceApprovedStatusText
        {
            get
            {
                if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string InvoiceRejectReason { get; set; }

        public bool IsInvoiceUploded { get; set; }

        public Nullable<DateTime> ServiceDate { get; set; }
    }

    public class VendorPurchaseOrdersData
    {
        public List<VendorPurchaseOrders> Data { get; set; }
        public int Total { get; set; }
    }
}
