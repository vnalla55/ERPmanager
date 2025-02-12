using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectEquipmentDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid ProjectBidItemDetailId { get; set; }
        public long VendorId { get; set; }
        public string VendorName { get; set; }
        public Guid ItemCodeId { get; set; }
        public string ItemDescription { get; set; }
        public decimal Qty { get; set; }
        public Guid UOMForCustomerAndVendorId { get; set; }
        public string RateTypeName { get; set; }
        public decimal RawUnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ExtraMarkupPercentage { get; set; }
        public decimal AdditionalMarkupPercentage { get; set; }
        //public string AdditionalMarkup { get; set; }
        public decimal TotalPrice { get; set; }
        public Nullable<Guid> CustomerUOMId { get; set; }
        public string CustomerUOMName { get; set; }
        public List<SelectListItem> ListOfVendor { get; set; }
        public List<SelectListItem> ListOfItemCode { get; set; }
        public List<SelectListItem> ListOfRateType { get; set; }
        public List<SelectListItem> ListOfCustomerUOM { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public decimal AdditionalCost { get; set; }
        public decimal VendorQty { get; set; }
        public bool IsTaxApply { get; set; }
        public decimal TaxAmount { get; set; }
        public string TaxApplicable { get; set; }
        public decimal SubTotal { get; set; }
        public string UOMType { get; set; }
        public string VendorUOMType { get; set; }

        public ProjectEquipmentDetailViewModel()
        {
            ListOfVendor = new List<SelectListItem>();
            ListOfItemCode = new List<SelectListItem>();
            ListOfRateType = new List<SelectListItem>();
            ListOfCustomerUOM = new List<SelectListItem>();
        }

    }
}
