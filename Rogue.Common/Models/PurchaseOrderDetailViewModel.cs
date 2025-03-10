using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PurchaseOrderDetailViewModel
    {
        public long PurchaseOrderDetailId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }
        public Nullable<Guid> ItemId { get; set; }
        public string ItemDescription { get; set; }

        public decimal Qty { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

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

        //public List<SelectListItem> ListOfItemDescription { get; set; }
        // public List<ItemCodeCustomListItem> ListOfItemDescription { get; set; }
        public List<ItemCodeSelectListData> ListOfItemDescription { get; set; }

        public List<SelectCustomeListItem> ListOfUOMVendor { get; set; }

        public Nullable<bool> IsRogueAsset { get; set; }

        public decimal ReceivedQty { get; set; }
        public string IsTaxApply { get; set; }
        public bool IsApplyTax { get; set; }

        public string ItemCodeName { get; set; }
        public string ItemName { get; set; }

        public PurchaseOrderDetailViewModel()
        {
            //ListOfItemDescription = new List<SelectListItem>();
            // ListOfItemDescription = new List<ItemCodeCustomListItem>();
            ListOfItemDescription = new List<ItemCodeSelectListData>();
            ListOfUOMVendor = new List<SelectCustomeListItem>();
        }
    }

    public class SelectCustomeListItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string UOMType { get; set; }
    }


    public class ItemCodeCustomListItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
