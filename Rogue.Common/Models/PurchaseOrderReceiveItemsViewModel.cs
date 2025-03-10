using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderReceiveItemsViewModel
    {
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string ReceiptNo { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public string FileName { get; set; }
        public IFormFile File { get; set; }

        public string FullFilePath { get; set; }


        public string DisplayName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public List<PurchaseOrderReceiveItemsDetailViewModel> PurchaseOrderReceiveItems { get; set; }
        public List<SelectListItem> ListOfInvoice { get; set; }

        public PurchaseOrderReceiveItemsViewModel()
        {
            PurchaseOrderReceiveItems = new List<PurchaseOrderReceiveItemsDetailViewModel>();
            ListOfInvoice = new List<SelectListItem>();
        }
    }


    public class PurchaseOrderReceiveItemsDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid POReceiveItemId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        public decimal ReceiveQty { get; set; }

        public decimal TotalQty { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal QtyRemaining { get; set; }

        public List<CustomPOItemListViewModel> ListOfItem { get; set; }

        public PurchaseOrderReceiveItemsDetailViewModel()
        {
            ListOfItem = new List<CustomPOItemListViewModel>();
        }

    }

    public class CustomPOItemListViewModel
    {
        public Nullable<Guid> ItemCodeId { get; set; }

        public string ItemDescription { get; set; }
        public string ItemName { get; set; }

        public decimal TotalQty { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal QtyRemaining { get; set; }
        public Guid ItemId { get; set; }
    }

    public class PurchaseOrderReceiveItemsListViewModel
    {
        public Guid POReceiveItemId { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string ReceiptNo { get; set; }

        public DateTime ReceiveDate { get; set; }

        public string InvoiceNo { get; set; }

        public decimal POUnitPrice { get; set; }

        public decimal ReceiveTotal { get; set; }

        public decimal InvoiceTotal { get; set; }

        public List<POReceiveItemChildListViewModel> POReceiveItemChildListViewModels { get; set; }
    }

    public class POReceiveItemChildListViewModel
    {
        public Guid Id { get; set; }

        public Guid POReceiveItemId { get; set; }

        public string ItemDescription { get; set; }

        public decimal ReceiveQty { get; set; }

        public decimal TotalQty { get; set; }

        public decimal POItemReceiveTotal { get; set; }

        public decimal POInvoiceItemReceiveTotal { get; set; }

    }

    public class SaveAssignReceiptInvoiceViewModel
    {
        public Guid InvoiceId { get; set; }
        public Guid ReceiptId { get; set; }
    }


    public class GetPOBillLineItemsData 
    {
        public List<PurchaseOrderInvoiceDetailViewModel> POReceiptItemDetails { get; set; } = new List<PurchaseOrderInvoiceDetailViewModel>();

        //public List<PurchaseOrderInvoiceReceiptViewModel> POReceiptItemServiceDateData { get; set; }= new List<PurchaseOrderInvoiceReceiptViewModel>();

        public List<SelectListItem> ListOfCustomer { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfBranch { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfItemClass { get; set; } = new List<SelectListItem>();
    }

    
}
