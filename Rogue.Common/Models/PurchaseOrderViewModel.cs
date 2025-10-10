using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderViewModel : BaseViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public DateTime RequestDate { get; set; }

        public long PORecurringTypeId { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }
        public long BillableId { get; set; }

        //public Nullable<long> ItemCategoryId { get; set; }

        //public Nullable<long> ItemClassId { get; set; }

        public Nullable<long> VendorId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }

        public long BranchLocationId { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }

        public string Description { get; set; }

        public decimal SubTotal { get; set; }

        public decimal GrandTotal { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int POStatus { get; set; }

        public bool IsSaveAsDraft { get; set; }

        public bool IsManuallyArchive { get; set; }
        //public bool IsPOGlobalAccessEdit { get; set; }

        public string POName { get; set; }
        public string PrinterOverrideName { get; set; }

        public List<Guid> AsignedToIds { get; set; } // Assigned To
        public string StrAsignedToIds { get; set; }

        public Nullable<Guid> CustomerForemanId { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public List<SelectListItem> ListOfProjects { get; set; }
        public List<SelectListItem> ListOfBilingType { get; set; }

        public List<SelectListItem> ListOfPORecurringType { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfCustomerRepresentative { get; set; }

        public List<SelectListItem> ListOfBillable { get; set; }

        public List<SelectListItem> ListOfVendor { get; set; }

        public List<SelectListItem> ListOfPaymentMethod { get; set; }

        public List<SelectListItem> ListOfSupervisor { get; set; } //Assigned To

        public List<SelectListItem> ListOfItemDescription { get; set; }

        public List<SelectListItem> ListOfUnitOfMeasure { get; set; }

        public List<SelectListItem> ListOfLeaseLocation { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }
        public List<SelectListItem> ListOfSubCustomer { get; set; }

        public List<PurchaseOrderDetailViewModel> PurchaseOrderDetailViewModels { get; set; }

        public List<PurchaseOrderDocumentsViewModel> PurchaseOrderDocumentsViewModels { get; set; }

        public List<PurchaseOrderTaxDetailRequest> PurchaseOrderTaxDetailRequests { get; set; }

        public List<PurchaseOrderEditHistoryViewModel> PurchaseOrderEditHistoryViewModels { get; set; }

        public VendorUploadedInvoiceViewModel POInvoice { get; set; }

        public List<PurchaseOrderInvoiceCommentsViewModel> POInvoiceComments { get; set; }
        public List<InvoicesList> InvoicesLists { get; set; }

        public List<SelectListItem> ListOfSalesTax { get; set; }

        public Nullable<Guid> SalesTaxId { get; set; }
        public decimal SalesTaxPercentage { get; set; }
        public decimal SalesTaxAmount { get; set; }
        public Nullable<Guid> InvoiceId { get; set; }
        public List<SelectListItem> ListOfInvoice { get; set; } //Vendor PO Invoices
        public List<PurchaseOrderReceiveItemsListViewModel> PurchaseOrderReceiveItemsListViewModels { get; set; }

        public PurchaseOrderViewModel()
        {
            PurchaseOrderDetailViewModels = new List<PurchaseOrderDetailViewModel>();
            PurchaseOrderDocumentsViewModels = new List<PurchaseOrderDocumentsViewModel>();
            PurchaseOrderTaxDetailRequests = new List<PurchaseOrderTaxDetailRequest>();
            PurchaseOrderEditHistoryViewModels = new List<PurchaseOrderEditHistoryViewModel>();
            POInvoiceComments = new List<PurchaseOrderInvoiceCommentsViewModel>();
            POInvoice = new VendorUploadedInvoiceViewModel();
            ListOfPORecurringType = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfBillable = new List<SelectListItem>();
            ListOfVendor = new List<SelectListItem>();
            ListOfPaymentMethod = new List<SelectListItem>();
            ListOfSupervisor = new List<SelectListItem>();
            ListOfItemDescription = new List<SelectListItem>();
            ListOfUnitOfMeasure = new List<SelectListItem>();
            ListOfLeaseLocation = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfCustomerRepresentative = new List<SelectListItem>();
            ListOfProjects = new List<SelectListItem>();
            ListOfBilingType = new List<SelectListItem>();
            InvoicesLists = new List<InvoicesList>();
            ListOfSalesTax = new List<SelectListItem>();
            ListOfInvoice = new List<SelectListItem>();
            PurchaseOrderReceiveItemsListViewModels = new List<PurchaseOrderReceiveItemsListViewModel>();
        }

    }
}
