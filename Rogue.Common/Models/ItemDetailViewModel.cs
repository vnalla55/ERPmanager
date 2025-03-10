using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemDetailViewModel
    {
        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string GLCodeIncome { get; set; }

        public string GLCodeExpense { get; set; }
        public bool IsTaxApply { get; set; }
        public List<SelectListItem> ListOfUnitOfMeasure { get; set; } //Fill from ItemPriceCostInfo

        public List<DisplyItemTaxDetail> DisplyItemTaxDetails { get; set; }

        public List<DisplyItemPriceDetail> DisplyItemPriceDetails { get; set; }
        public string ItemName { get; set; }

        public ItemDetailViewModel()
        {
            ListOfUnitOfMeasure = new List<SelectListItem>();
            DisplyItemTaxDetails = new List<DisplyItemTaxDetail>();
            DisplyItemPriceDetails = new List<DisplyItemPriceDetail>();
        }

        //public string IsItAsset { get; set; }

        //public bool IsAdditionalFees { get; set; }

        //public decimal AdditionalFees { get; set; }

        //public bool IsSalesTax { get; set; }

        //public decimal SalesTax { get; set; }

        //public bool IsCitySalesTax { get; set; }

        //public decimal CitySalesTax { get; set; }

        //public bool IsTerpTax { get; set; }

        //public decimal TerpTax { get; set; }

        //public bool IsStateTax { get; set; }

        //public decimal StateTax { get; set; }

        //public bool IsEnvironmentalFee { get; set; }

        //public decimal EnvironmentalFees { get; set; }

        //public decimal Tax { get; set; } //SUM=SalesTax+CitySalesTax+TerpTax


        //public decimal RentalHourlyRate { get; set; }

        //public byte RentalHourlyStart { get; set; }

        //public byte RentalHourlyEnd { get; set; }

        //public decimal RentalDailyRate { get; set; }

        //public byte RentalDailyStart { get; set; }

        //public byte RentalDailyEnd { get; set; }

        //public decimal RentalWeeklyRate { get; set; }

        //public byte RentalWeeklyStart { get; set; }

        //public byte RentalWeeklyEnd { get; set; }

        //public decimal RentalMonthlyRate { get; set; }

        //public byte RentalMonthlyStart { get; set; }

        //public byte RentalMonthlyEnd { get; set; }

        //public decimal PurchaseRate { get; set; }

        //public byte LeaseUnitDays { get; set; }

    }

    public class PurchaseOrderItemListViewModel
    {
        public long PurchaseOrderDetailId { get; set; }
        public Guid ItemCodeId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string ItemCodeName { get; set; }
        public string ItemDescription { get; set; }
        public string GLCode { get; set; }
        public string ItemClassName { get; set; }
        public string ItemCategoryName { get; set; }
        public decimal ReceivedQty { get; set; }
        public decimal Qty { get; set; }
        public decimal RemainingQty { get; set; }
        public List<PurchaseItemDetailReceivedQtyViewModel> PurchaseItemDetailReceivedQtyViewModels { get; set; }
        public Guid ItemId { get; set; }
        public string ItemName { get; set; }
        public string GLCodeIncome { get; set; }
        public string GLCodeExpense { get; set; }

        public PurchaseOrderItemListViewModel()
        {
            PurchaseItemDetailReceivedQtyViewModels = new List<PurchaseItemDetailReceivedQtyViewModel>();
        }
    }

    public class PurchaseOrderBilledOutItemListViewModel
    {
        public string JobTicketNo { get; set; }
        public Guid JobTicketId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CustomerName { get; set; }
        public string LeaseLocationName { get; set; }
        public string AFENumber { get; set; }
        public string DateAdded { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal BillableTicketTotal { get; set; }

        public Guid ItemCodeId { get; set; }
        public string ItemCodeName { get; set; }
        public string ItemDescription { get; set; }
        public string GLCode { get; set; }
        public string ItemClassName { get; set; }
        public string ItemCategoryName { get; set; }
        public decimal TotalJobTicketAmount { get; set; }
    }

    public class DisplyItemPriceDetail
    {
        public Guid UnitOfMeasureId { get; set; }

        public string UnitOfMeasureName { get; set; }

        public decimal Price { get; set; }
    }

    public class DisplyItemTaxDetail
    {
        public Guid TaxId { get; set; }

        public string TaxName { get; set; }

        public decimal TaxPercentage { get; set; }
    }

    public class PurchaseOrderInvoiceListViewModel
    {
        public Guid InvoiceId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public long VendorId { get; set; }
        public string VendorName { get; set; }
        public int InvoiceCommentsCount { get; set; }

        public int InvoiceApprovedStatus { get; set; }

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
}
