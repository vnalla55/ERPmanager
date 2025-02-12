using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BillsClosedViewModel
    {
        public Guid InvoiceId { get; set; }
        public Guid PurchaseId { get; set; }
        public string InvoiceNo { get; set; }
        public string PONo { get; set; }
        public string VendorName { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal InvoiceAmount { get; set; }
        public int InvoiceApprovedStatus { get; set; }
        public string InvoiceFullPath { get; set; }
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
        public int BillPaymentStatus { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
        public string InvoiceApprovedBy { get; set; }
        public string InvoiceRejectReason { get; set; }
    }
    public class BillsClosedViewModelData
    {
        //public List<PurchaseOrderInvoiceCommentsViewModel> InvocieCommentsList { get; set; }
        public List<BillsClosedViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
