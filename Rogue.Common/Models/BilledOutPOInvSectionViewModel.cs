using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BilledOutPOInvSectionViewModel
    {
        public POViewModel POViewModel { get; set; }
        public string InvoicePaymentId { get; set; }
        public PurchaseOrderInvoiceViewModel INVViewModel { get; set; }

        public List<BilledOutTicket> BilledOutViewModel { get; set; }

        public BilledOutSummary SummaryModel { get; set; }
        public List<POInvoicePaymentInfoViewModel> POInvoicePaymentInfoViewModel { get; set; }
        public BilledOutPOInvSectionViewModel()
        {
            POInvoicePaymentInfoViewModel = new List<POInvoicePaymentInfoViewModel>();
        }
    }

    public class POViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public string PurchaseOrderNo { get; set; }

        public DateTime RequestDate { get; set; }
        public long PORecurringTypeId { get; set; }
        public string PORecurringTypeName { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public Nullable<long> VendorId { get; set; }
        public string VendorName { get; set; }
        public Nullable<Guid> PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public long BranchLocationId { get; set; }
        public Nullable<Guid> LeaseLocationId { get; set; }
        public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public string POName { get; set; }
        public string PrinterOverrideName { get; set; }
        public Nullable<Guid> CustomerForemanId { get; set; }
        public string CustomerForeman { get; set; }
        public Nullable<Guid> BillingTypeId { get; set; }
        public string BillingTypeName { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public string ProjectName { get; set; }
        //public List<PurchaseOrderDetailViewModel> PurchaseOrderDetailViewModels { get; set; }
        public List<PODetailViewModel> PurchaseOrderDetailViewModels { get; set; }
        public List<PurchaseOrderTaxDetailRequest> PurchaseOrderTaxDetailRequests { get; set; }
        public Nullable<Guid> SalesTaxId { get; set; }
        public string SalesTaxName { get; set; }
        public decimal SalesTaxPercentage { get; set; }
        public decimal SalesTaxAmount { get; set; }
        public string LeaseLocation { get; set; }
        public string BranchLocation { get; set; }
        public string SupervisorsName { get; set; }
        public POViewModel()
        {
            //PurchaseOrderDetailViewModels = new List<PurchaseOrderDetailViewModel>();
            PurchaseOrderDetailViewModels = new List<PODetailViewModel>();
            PurchaseOrderTaxDetailRequests = new List<PurchaseOrderTaxDetailRequest>();
        }

    }

    public class PODetailViewModel
    {
        public long PurchaseOrderDetailId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Guid ItemCodeId { get; set; }
        public string ItemDescription { get; set; }

        public decimal Qty { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        public string UOMName { get; set; }

        public decimal UnitPrice { get; set; }

        public string GLCode { get; set; }

        public decimal SalesTax { get; set; }

        public decimal StateTax { get; set; }

        public decimal CitySalesTax { get; set; }

        public decimal TerpTax { get; set; }

        public decimal Tax { get; set; }

        public decimal AdditionalFees { get; set; }

        public decimal EnvironmentalFees { get; set; }

        public decimal Total { get; set; }
        public bool IsBillable { get; set; }

        public Nullable<bool> IsRogueAsset { get; set; }

        public string IsTaxApply { get; set; }
        public bool IsApplyTax { get; set; }

        public string ItemCodeName { get; set; } = string.Empty;

        public string FullyQualifiedCategoryName { get; set; } = string.Empty;

    }


    public class BilledOutTicket
    {
        public DateTime TicketDate { get; set; }
        public string TicketNo { get; set; }
        public Guid JobTicketId { get; set; }
        public string Item { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal ItemCost { get; set; }
        public decimal ItemBillableTotal { get; set; }
        public decimal ProfitMargin { get; set; }
        public decimal Markup { get; set; }
        public decimal ItemTax { get; set; }
    }

    public class BilledOutSummary
    {
        public int TicketTotal { get; set; }
        public decimal TotalTicketBilledOut { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal ProfitMargin { get; set; }
        public decimal MarkUp { get; set; }
    }
}
