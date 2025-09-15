using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketInvoiceViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public string InvoiceNo { get; set; }
        public string DocNumber { get; set; }
        public long CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public string BillingAddress { get; set; }
        public Nullable<Guid> PaymentCycleId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string Description { get; set; }
        public string CustomerNote { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal Total { get; set; }
        public decimal GrandTotal { get; set; }
        public int DiscountType { get; set; }
        public decimal Discount { get; set; }
        public int InvoiceFileType { get; set; }
        public string PrintFileName { get; set; }
        public bool IsStandalone { get; set; }
        public string PrintWithTicketFileName { get; set; }

        public Nullable<Guid> SalesTaxId { get; set; }
        public string SalesTaxName { get; set; }
        public decimal SalesTaxPercentage { get; set; }
        public decimal SalesTaxAmount { get; set; }
        public string OrderBy { get; set; }
        public string Lease { get; set; }
        public string AFE { get; set; }
        public string Tag { get; set; }
        public string OrderByLableText { get; set; } = "ORDERED BY";
        public string LeaseLableText { get; set; } = "LEASE";
        public string AFELableText { get; set; } = "AFE/LOE/PO";
        public Nullable<long> DepertmentId { get; set; }

        public Nullable<DateTime> EnteredInOT { get; set; }
        public Nullable<DateTime> EnteredInOI { get; set; }
        public Nullable<DateTime> EmailedToCustomer { get; set; }
        public Nullable<DateTime> ApprovedInOI { get; set; }
        public Nullable<DateTime> ApprovedInOT { get; set; }
        public Nullable<DateTime> EmailedToAP { get; set; }

        public bool IsSaveAndSend { get; set; }
        public Nullable<Guid> BilingTypeId { get; set; }
        public string JobTicketNos { get; set; }
        public Nullable<Guid> JobTicketId { get; set; }
        public Nullable<bool> Factored { get; set; }
        public Nullable<Guid> JobClassTypeId { get; set; }
        public List<SelectListItem> ListOfBilingType { get; set; }
        public List<SelectListJTItemOption> ListOfJobClassType { get; set; }
        public List<SelectListItem> ListOfFactored { get; set; }
        public List<SelectListItem> ListOfPaymentCycle { get; set; }
        public List<SelectListItem> ListOfDiscountType { get; set; }
        public List<CustomerSelectList> ListOfCustomer { get; set; }
        public List<SelectListItem> ListInvoiceFileType { get; set; }
        public List<JobTicketInvoiceDetailViewModel> JobTicketInvoiceDetailViewModels { get; set; }
        public List<SelectListItem> ListOfSalesTax { get; set; }
        public List<SelectListItem> ListOfDepartment { get; set; }
        public List<JobTicketInvoiceDocumentsViewModel> InvoiceDocument { get; set; }
        public int ApprovedStatus { get; set; }
        public Nullable<int> PaymentStatus { get; set; }
        public decimal Balance { get; set; }
        public string RejectReason { get; set; }
        public string ApprovedBy { get; set; }
        public bool IsDuplicateInvoice { get; set; }

        public Nullable<Guid> PreviousRecordId { get; set; }

        public Nullable<Guid> NextRecordId { get; set; }

        //Extra Properties
        public int TabIndex { get; set; }
        public int TotalCount { get; set; }
        public bool IsNext { get; set; }
        public bool IsPrevious { get; set; }
        public bool IsSave { get; set; }
        public JobTicketInvoiceViewModel()
        {
            ListOfPaymentCycle = new List<SelectListItem>();
            ListOfDiscountType = new List<SelectListItem>();
            ListOfCustomer = new List<CustomerSelectList>();
            JobTicketInvoiceDetailViewModels = new List<JobTicketInvoiceDetailViewModel>();
            ListInvoiceFileType = new List<SelectListItem>();
            ListOfSalesTax = new List<SelectListItem>();
            ListOfDepartment = new List<SelectListItem>();
            InvoiceDocument = new List<JobTicketInvoiceDocumentsViewModel>();
            ListOfBilingType = new List<SelectListItem>();
            ListOfJobClassType = new List<SelectListJTItemOption>();
            ListOfFactored = new List<SelectListItem>();
        }
    }

    public class JobTicketInvoiceListViewModel
    {
        public Guid Id { get; set; }
        public string InvoiceNo { get; set; }
        public string DocNumber { get; set; }
        public long CustomerId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string JobTicketNo { get; set; }
        public List<string> JobTicketNos { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string BillingAddress { get; set; }
        public Nullable<Guid> PaymentCycleId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal Total { get; set; }
        public decimal GrandTotal { get; set; }
        public int DiscountType { get; set; }
        public decimal Discount { get; set; }
        public int InvoiceFileType { get; set; }
        public bool IsStandalone { get; set; }
        public string PrintFileName { get; set; }
        public string PrintWithTicketFileName { get; set; }
        public Guid ReceivePaymentId { get; set; }
        public Nullable<DateTime> EnteredInOT { get; set; }
        public Nullable<DateTime> EnteredInOI { get; set; }
        public Nullable<DateTime> EmailedToCustomer { get; set; }
        public Nullable<DateTime> ApprovedInOI { get; set; }
        public Nullable<DateTime> ApprovedInOT { get; set; }
        public Nullable<DateTime> EmailedToAP { get; set; }
        public int ApprovedStatus { get; set; }
        public Nullable<int> PaymentStatus { get; set; }
        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public string PaymentStatusText
        {
            get
            {
                if (PaymentStatus.HasValue)
                {
                    if (PaymentStatus.Value == (int)InvoicePaidStatusEnum.Pending)
                        return CommonString.Pending;
                    else if (PaymentStatus.Value == (int)InvoicePaidStatusEnum.Paid)
                        return CommonString.Paid;
                    else if (PaymentStatus.Value == (int)InvoicePaidStatusEnum.PartiallyPaid)
                        return CommonString.PartiallyPaid;
                    return "";
                }
                else
                    return "";
            }
        }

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
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Void)
                    return CommonString.Void;
                else
                    return "";
            }
        }
        public Nullable<bool> IsCustomerSigned { get; set; }

        public string IsCustomerSignedYesNo
        {
            get
            {
                if (IsCustomerSigned.HasValue && IsCustomerSigned == true)
                    return "Yes";
                else
                    return "No";
            }
        }
    }

    public class JobTicketInvoiceDetailViewModel
    {
        public Guid UniqueId { get; set; }
        public Guid Id { get; set; }
        public Guid JobTicketInvoiceId { get; set; }
        public Guid ItemId { get; set; }
        public Guid JobClassTypeId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemCategory { get; set; }
        public Nullable<DateTime> SeviceDate { get; set; }
        public Nullable<Guid> JobTicketId { get; set; }
        public string TicketNo { get; set; }
        public Nullable<Guid> UOMId { get; set; }
        public string SKU { get; set; }
        public string UOMName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal Tax { get; set; }
        public bool IsTaxApply { get; set; }
        public bool IsStandalone { get; set; }
        public string ItemClass { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public bool IsBundle { get; set; }
        public string BundleName { get; set; }
        public bool IsBundleItem { get; set; }
        public Guid? BundleId { get; set; }
        public int InvoiceFileType { get; set; }

        public List<ItemCodeSelectListData> ListOfItemCode { get; set; }
        public List<SelectListItem> ListOfUOM { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public JobTicketInvoiceDetailViewModel()
        {
            ListOfItemCode = new List<ItemCodeSelectListData>();
            ListOfUOM = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }
    }

    public class ItemCodeSelectList
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string ItemDescription { get; set; }
    }

    public class ItemCodeSelectListData
    {
        public string id { get; set; }
        public string text { get; set; }
        public string category { get; set; }
        public bool isbundle { get; set; }
        public Nullable<long> itemclassid { get; set; }
        public string ItemName { get; set; }
        public Guid UOMId { get; set; }
        public string UOMName { get; set; }
        public decimal Price { get; set; }
        public bool IsTaxable { get; set; }
    }

    public class ItemCodePaginationModel
    {
        public List<ItemCodeSelectListData> results { get; set; }
        public dynamic pagination { get; set; }
        public ItemCodePaginationModel()
        {
            results = new List<ItemCodeSelectListData>();
        }
    }

    public class CustomerSelectList
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string EmailAddresss { get; set; }
        public string CustomerAddress { get; set; }
        public string InvoiceTypeId { get; set; }
        public Nullable<Guid> PaymentTermId { get; set; }
    }

    public class JobTicketInvoiceListViewModelData
    {
        public List<JobTicketInvoiceListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
    public class CustomerDetailInvoice
    {
        public Nullable<Guid> PaymentCycleId { get; set; }
        public List<SelectListItem> ItemclassList { get; set; }
        public CustomerDetailInvoice()
        {
            ItemclassList = new List<SelectListItem>();
        }
    }

    public class JobTicketInvoiceDocumentsViewModel
    {
        public long DocumentId { get; set; }

        public Guid InvoiceId { get; set; }

        public string FileName { get; set; }

        public string ImageBase64 { get; set; }
        public string OriginalFileName { get; set; }
        public string ImageFullPath { get; set; }
        public bool IsJtInvoice { get; set; }
        public IFormFile file { get; set; }
        public bool IsAttachToEmail { get; set; } = false;

    }

    public class JobTicketInvoiceFileViewModel
    {
        public string PrintFileName { get; set; }
        public string PrintWithTicketFileName { get; set; }
    }

    public class MultiplJobTicketInvoiceViewModel
    {
        public List<JobTicketInvoiceViewModel> JobTicketInvoiceViewModels { get; set; }

        public MultiplJobTicketInvoiceViewModel()
        {
            JobTicketInvoiceViewModels = new List<JobTicketInvoiceViewModel>();
        }
    }

    public class JobTicketInvoiceViewModelData
    {
        public JobTicketInvoiceViewModel JobTicket { get; set; }
        public List<JobTicketInvoiceViewModel> JobTickets { get; set; }
        public List<JobTicketInvoiceDetailViewModel> EquipmentDetails { get; set; }
    }
}
