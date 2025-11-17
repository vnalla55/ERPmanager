using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POBatchListViewModel
    {
        public Guid BatchId { get; set; }
        public string BatchNo { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string SubmittedBy { get; set; }
        public int InvoiceQty { get; set; }
        public decimal TotalBatchCost { get; set; }
        public string BillableTypeName { get; set; }
        public decimal BillOutTotal { get; set; }
        public decimal Markup { get; set; }
        public int BatchStatus { get; set; }

        public string BatchStatusText
        {
            get
            {
                if (BatchStatus == (int)BatchStatusEnum.Pending)
                    return CommonString.Pending;
                else if (BatchStatus == (int)BatchStatusEnum.Approved)
                    return CommonString.Approved;
                else if (BatchStatus == (int)BatchStatusEnum.Rejected)
                    return CommonString.Rejected;
                else if (BatchStatus == (int)BatchStatusEnum.ApproveAndSendToBillDotCom)
                    return CommonString.PO_ApproveAndSendToBillDotCom;
                else
                    return "";
            }
        }
    }

    public class POBatchListViewModelData
    {
        public List<POBatchListViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class PurchaseOrderBillableListViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string BillableName { get; set; }
        public decimal GrandTotal { get; set; }

    }

    public class POBatchInvoiceListViewModel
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

        public string InvoiceApprovedBy { get; set; }
        public string InvoiceRejectReason { get; set; }
    }

    public class POBatchInvoicesListViewModelData
    {
        //public List<PurchaseOrderInvoiceCommentsViewModel> InvocieCommentsList { get; set; }
        public List<POBatchInvoiceListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
