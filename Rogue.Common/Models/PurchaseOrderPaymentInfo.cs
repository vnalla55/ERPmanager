using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderPaymentInfo
    {
        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string PORecurringTypeName { get; set; }

        public string InvoiceReceivedDate { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string PaymentTermNote { get; set; }

        public string PaymentDeliveryDate { get; set; }

        public string PaymentMethodName { get; set; }

        public string InvoiceNo { get; set; }

        public int PaidStatus { get; set; }

        public string PaidStatusText
        {
            get
            {
                if (PaidStatus == (int)PaidStatusEnum.Paid)
                    return "Paid";
                else if (PaidStatus == (int)PaidStatusEnum.Unpaid)
                    return "Unpaid";
                else
                    return "";
            }
        }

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
    }

    public class PurchaseOrderPaymentInfoData
    {
        public List<PurchaseOrderPaymentInfo> Data { get; set; }
        public int Total { get; set; }
    }
}
