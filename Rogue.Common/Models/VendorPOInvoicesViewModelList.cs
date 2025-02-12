using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorPOInvoicesViewModelList
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid InvoiceId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string InvoiceNo { get; set; }

        public decimal InvoiceAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public DateTime DueDate { get; set; }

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
                    return "On Hold / " + CommonString.Rejected;
                else
                    return "";
            }
        }
        public string InvoiceApprovedBy { get; set; }

        public string InvoiceRejectReason { get; set; }

        public string InvoiceFullPath { get; set; }
        public Nullable<DateTime> ReceiptDate { get; set; }
        public Nullable<DateTime> ClearDate { get; set; }
        public string PaymentMethod { get; set; }
        public Nullable<Guid> ReceiptId { get; set; }
        public Nullable<Guid> PaymentId { get; set; }
        public long VendorId { get; set; }
    }

    public class VendorPOInvoicesViewModelListData
    {
        public List<VendorPOInvoicesViewModelList> Data { get; set; }

        public int Total { get; set; }
    }
}
