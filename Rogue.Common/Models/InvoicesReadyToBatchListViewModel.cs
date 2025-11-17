using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class InvoicesReadyToBatchListViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public string PurchaseOrderNo { get; set; }

        public decimal InvoiceAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string VendorName { get; set; }

        public DateTime DueDate { get; set; }

        public string Action { get; set; }
        public int InvoiceApprovedStatus { get; set; }
        public string InvoiceApprovedBy { get; set; }
        public string InvoiceRejectReason { get; set; }
        public int BillPaymentStatus { get; set; }
        public Nullable<decimal> PaidAmount { get; set; }
    }


    public class InvoicesReadyToBatchListViewModelData
    {
        public int Total { get; set; }
        public List<InvoicesReadyToBatchListViewModel> Data { get; set; }

        public InvoicesReadyToBatchListViewModelData()
        {
            Data = new List<InvoicesReadyToBatchListViewModel>();
        }
    }


}
