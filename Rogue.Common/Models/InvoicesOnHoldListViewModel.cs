using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class InvoicesOnHoldListViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public Guid InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public string PurchaseOrderNo { get; set; }

        public decimal InvoiceAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string VendorName { get; set; }

        public DateTime DueDate { get; set; }

        public string InvoiceStatus { get; set; }

        public string Action { get; set; }
        public int InvoiceApprovedStatus { get; set; }
        public string InvoiceApprovedBy { get; set; }
        public string InvoiceRejectReason { get; set; }
    }

    public class InvoicesOnHoldListViewModelData
    {
        public int Total { get; set; }
        public List<InvoicesOnHoldListViewModel> Data { get; set; }

        public InvoicesOnHoldListViewModelData()
        {
            Data = new List<InvoicesOnHoldListViewModel>();
        }
    }
}
