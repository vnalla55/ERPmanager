using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderInvoiceViewModel
    {
        public Guid InvoiceId { get; set; }
        public long VendorId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string VendorName { get; set; }
        public string PhoneNo { get; set; }
        public string Website { get; set; }
        public string Email { get; set; }
        public Guid PaymentCycleId { get; set; }
        public string Terms { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string BillingAddress { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxTotal { get; set; }
        public decimal Total
        {
            get
            {
                return (SubTotal + TaxTotal);
            }
        }
        public int DiscountType { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalDiscount { get; set; }
        public string PaymentCycleText { get; set; }
        public decimal GrandTotal { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public List<SelectListItem> ListOfPaymentCycle { get; set; }
        public List<SelectListItem> ListOfDiscountType { get; set; }
        public Nullable<Guid> ReceiptId { get; set; }
        public List<SelectListItem> ListOfReceipt { get; set; }
        public List<PurchaseOrderInvoiceDetailViewModel> PurchaseOrderInvoiceDetailViewModels { get; set; }
        public List<POInvoicePaymentInfoViewModel> POInvoicePaymentInfoViewModel { get; set; }
        public byte[] Invoice { get; set; }

        public IFormFile InvoiceFile { get; set; } //for Multipart data saving

        public string OrderBy { get; set; }
        public string LeaseLocation { get; set; }
        public string AFE { get; set; }
        public List<SelectListItem> ListOfSalesTax { get; set; }

        public Nullable<Guid> SalesTaxId { get; set; }
        public string SalesTaxName { get; set; }
        public decimal SalesTaxPercentage { get; set; }
        public decimal SalesTaxAmount { get; set; }

        public List<string> ReceiptNumbers { get; set; }
        public List<SelectListItem> ReceiptNo { get; set; }
        public List<SelectListItem> ListOfPurchaseNo { get; set; }
        public string ReceiptIds
        {
            get
            {
                if (ReceiptNumbers != null)
                    return string.Join(",", ReceiptNumbers);
                else
                    return string.Empty;
            }
        }

        public bool IsPopulated { get; set; }
        public string InvoiceFileName { get; set; }
        public string InvoiceFullPath { get; set; }
        public Nullable<long> BillNo { get; set; }
        public string BillDescription { get; set; }
        public bool IsUseThisExpenseDescription { get; set; }
        public bool BillFrequency { get; set; }
        public List<AttachmentViewModel> AttachmentViewModels { get; set; }
        public List<PurchaseItemDetailQtyViewModel> PurchaseItemDetailQtyViewModel { get; set; }
        public List<MainInvoiceOcrViewModel> MainInvoiceOcrViewModels { get; set; }
        public bool IsVendorExist { get; set; }

        public int BillNotesCount { get; set; } = 0;
        public List<PurchaseOrderInvoiceCommentsViewModel> BillNotesList { get; set; } = new List<PurchaseOrderInvoiceCommentsViewModel>();

        public int BillApproverCount { get; set; } = 0;
        public List<PurchaseOrderInvoiceApproversViewModel> BillApproverList { get; set; } = new List<PurchaseOrderInvoiceApproversViewModel>();



        public string AttchementBase64 { get; set; }
        public string AttchedFileName { get; set; } 

        public List<AttachmentUploadViewModel> Attachements { get; set; } = new List<AttachmentUploadViewModel>(); // to save aatchement

        public string OcrTermName { get; set; }

        public PurchaseOrderInvoiceViewModel()
        {
            PurchaseOrderInvoiceDetailViewModels = new List<PurchaseOrderInvoiceDetailViewModel>();
            ListOfPaymentCycle = new List<SelectListItem>();
            ListOfDiscountType = new List<SelectListItem>();
            ListOfSalesTax = new List<SelectListItem>();
            PurchaseItemDetailQtyViewModel = new List<PurchaseItemDetailQtyViewModel>();
            ReceiptNo = new List<SelectListItem>();
            POInvoicePaymentInfoViewModel = new List<POInvoicePaymentInfoViewModel>();
            MainInvoiceOcrViewModels = new List<MainInvoiceOcrViewModel>();
            ListOfReceipt = new List<SelectListItem>();
            ListOfPurchaseNo = new List<SelectListItem>();
            AttachmentViewModels = new List<AttachmentViewModel>();
        }
    }

    public class AttachmentViewModel
    {
        public string AttachementUrl { get; set; }
        public string OriginalAttchementName { get; set; }
    }

    public class AttachmentUploadViewModel
    {
        public string FileName { get; set; }
        public IFormFile File { get; set; }
        
    }

    public class AttachmentRequest
    {
        public Guid InvoiceId { get; set; }
        public List<AttachmentUploadViewModel> AttachmentUpload{ get; set; }
        public AttachmentRequest()
        {
            AttachmentUpload = new List<AttachmentUploadViewModel>();
        }
    }



    public class PurchaseOrderInvoiceDetailViewModel
    {
        public Guid InvoiceDetailId { get; set; }
        public Guid InvoiceId { get; set; }
        public long PurchaseOrderDetailId { get; set; }
        public long VendorId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public Guid ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemCodeName { get; set; }
        public Guid UOMforCustomerAndVendorId { get; set; }
        public string GLCode { get; set; }
        public string GLName { get; set; }
        public Nullable<Guid> GLCodeId { get; set; }
        public string UOMName { get; set; }
        public Nullable<DateTime> ServiceStartDate { get; set; }
        public Nullable<DateTime> ServiceEndDate { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal Tax { get; set; }
        public string Note { get; set; }

        public Nullable<long> CustomerId { get; set; }
        public Nullable<long> LocationId { get; set; } // Branch Location
        public Nullable<long> ItemClassId { get; set; }
        public bool IsBillable { get; set; }


        public int? LineOrder { get; set; }
        public string BillComLineItemId { get; set; }
        //{
        //    get
        //    {
        //        if (TaxPercentage > 0)
        //            return (Total * TaxPercentage) / 100;
        //        else
        //            return 0;
        //    }
        //    set
        //    {

        //    }
        //}
        public List<ItemCodeSelectListData> ListOfItemDescription { get; set; }
        public List<SelectListItem> ListOfUOMVendor { get; set; }
        public List<SelectListItem> ListOfGLCode { get; set; }
        public List<PurchaseItemDetailQtyViewModel> PurchaseItemDetailQtyViewModel { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; } 
        public List<SelectListItem> ListOfLocation { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public List<GlCodeSelectListItem> ListOfChartOfAccount { get; set; }

        public string LocationName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string ItemClassName { get; set; } = string.Empty;
        public string ItemName { get; set; }

        public PurchaseOrderInvoiceDetailViewModel()
        {
            ListOfItemDescription = new List<ItemCodeSelectListData>();
            ListOfUOMVendor = new List<SelectListItem>();
            PurchaseItemDetailQtyViewModel = new List<PurchaseItemDetailQtyViewModel>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfLocation = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfChartOfAccount = new List<GlCodeSelectListItem>();
        }
    }

    //public List<PurchaseItemDetailReceivedQtyViewModel> PurchaseItemDetailReceivedQtyViewModels { get; set; }

    public class PurchaseItemDetailQtyViewModel
    {
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public Nullable<DateTime> ServiceStartDate { get; set; }

        public Nullable<DateTime> ServiceEndDate { get; set; }
        public Nullable<DateTime> ReceivedDate { get; set; }

        public Nullable<Guid> ReceivedBy { get; set; }
        public Guid ItemCodeId { get; set; }
        public Guid InvoiceId { get; set; }
        public string ReceivedByName { get; set; }
    }

    public class InvoiceTextBounding
    {
        public string Word { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public int PageNumber { get; set; }
        public string FontSize { get; set; }
    }

    public class PurchaseOrderInvoiceReceiptViewModel
    {
        public List<Guid> ItemCodeIds { get; set; }
        public DateTime ServiceStartDate { get; set; }
        public DateTime ServiceEndDate { get; set; }
        public PurchaseOrderInvoiceReceiptViewModel()
        {
            ItemCodeIds = new List<Guid>();
        }
    }

    public class BillInvoiceListViewModel
    {
        public string FileName { get; set; }
        public string VendorName { get; set; }
        public string Amount { get; set; }
        public string PdfName { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class BillInvoiceListViewModelData
    {
        public List<BillInvoiceListViewModel> BillInvoiceListViewModel { get; set; }
        public BillInvoiceListViewModelData()
        {
            BillInvoiceListViewModel = new List<BillInvoiceListViewModel>();
        }
    }


    public class ListOfPurchaseOrderInvoiceViewModel
    {
        public List<PurchaseOrderInvoiceViewModel> PurchaseOrderInvoiceViewModels { get; set; }
        public ListOfPurchaseOrderInvoiceViewModel()
        {
            PurchaseOrderInvoiceViewModels = new List<PurchaseOrderInvoiceViewModel>();
        }
    }
}
