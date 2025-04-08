using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketHaulDetailViewModel
    {
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public Guid RemovePurchaseOrderId { get; set; }
        public long PurchaseOrderDetailId { get; set; }
        public string POName { get; set; }
        public Guid HaulId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public string ItemCategory { get; set; }

        public string HaulName { get; set; }

        public decimal Quantity { get; set; }
        public bool IsMarkUp { get; set; }

        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; } //New Property
        public string UOMforCustomerAndVendorName { get; set; }
        public Nullable<Guid> POUOMforCustomerAndVendorId { get; set; }
        public string POUOMforCustomerAndVendorName { get; set; }

        public string RateTypeName { get; set; }

        public decimal Rate { get; set; }
        public decimal UnitPrice { get; set; }

        public bool IsTaxApply { get; set; }

        public decimal TaxAmount { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public decimal Amount { get; set; }

        public string Note { get; set; }
        public bool IsPoRemove { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public bool IsAsset { get; set; }
        public string JobClassType { get; set; }
        public string UOMType { get; set; }

        public decimal MarkUpAmount { get; set; }
        public bool IsMarkUpDisable { get; set; }
        public List<SelectListItem> ListOfHaul { get; set; }

        public List<SelectListItem> ListOfEquipmentChargesType { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public List<SelectListItemCustome> ListOfHaulPurchaseOrder { get; set; }

        public JobTicketHaulDetailViewModel()
        {
            ListOfHaul = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfEquipmentChargesType = new List<SelectListItem>();
            ListOfHaulPurchaseOrder = new List<SelectListItemCustome>();
        }
    }
}
