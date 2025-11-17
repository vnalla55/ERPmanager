using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POClosedListViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string Item { get; set; }
        //public string ItemClass { get; set; }
        public string VendorName { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal MarkUp { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime ReceivedDate { get; set; }
        public Nullable<DateTime> InvoiceApprovalDate { get; set; }
        public Nullable<DateTime> BatchDate { get; set; }
        public Nullable<DateTime> BatchApprovalDate { get; set; }

        public decimal POInvoicesTotal { get; set; }
        public decimal POUseInJTTotal { get; set; }
        public string CustomerName { get; set; }
        public string CustomerRepresentative { get; set; }
        public string POName { get; set; }
        public string BranchLocationName { get; set; }
    }

    public class POClosedListViewModelData
    {
        public List<POClosedListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
