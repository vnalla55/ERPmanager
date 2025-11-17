using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorPODetailViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public DateTime RequestDate { get; set; }

        public string RequestName { get; set; }

        public string PaymentMethodName { get; set; }

        public string LeaseLocationName { get; set; }

        public string BranchLocationName { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public decimal InvoiceAmount { get; set; }

        public string InvoiceApprovedStatusText { get; set; }

        public string InvoiceApprovedBy { get; set; }

        public string InvoiceRejectReason { get; set; }

        public int InvoiceApprovedStatus { get; set; }

        public string Note { get; set; }

        public decimal SubTotal { get; set; }

        public decimal GrandTotal { get; set; }

        public List<VendorPOItemsDetailsViewModel> VendorPOItemsDetailsViewModels { get; set; }

        public List<PurchaseOrderTaxDetailRequest> PurchaseOrderTaxDetailRequests { get; set; }

        public VendorPODetailViewModel()
        {
            VendorPOItemsDetailsViewModels = new List<VendorPOItemsDetailsViewModel>();
            PurchaseOrderTaxDetailRequests = new List<PurchaseOrderTaxDetailRequest>();
        }
    }

    public class VendorPOItemsDetailsViewModel
    {
        public string ItemDescription { get; set; }

        public decimal Qty { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }

    }
}
