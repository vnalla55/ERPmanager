using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderAssetDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public string TabType { get; set; }
        public Guid AssignAssetId { get; set; }
        public decimal Qty { get; set; }
        public decimal RawUnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public Nullable<Guid> CustomerUOMId { get; set; }
        public decimal ExtraMarkUpPercentage { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal AdditionalCost { get; set; }
        public decimal VendorQty { get; set; }
        public bool IsTaxApply { get; set; }
        public Nullable<decimal> TaxAmount { get; set; }
        public decimal SubTotal { get; set; }

        public Nullable<Guid> ChangeOrderBidItemDetailId { get; set; }
        public Guid ProjectId { get; set; }
        public bool IsRateFromMarkup { get; set; }
        public string AssetName { get; set; }
        public string CustomerUOMName { get; set; }
        public List<SelectListItem> ListOfAsset { get; set; }
        public List<SelectListItem> ListOfCustomerUOM { get; set; }
        public string TaxApplicable { get; set; }
        public string AssetUOMType { get; set; }
        public ChangeOrderAssetDetailViewModel()
        {
            ListOfAsset = new List<SelectListItem>();
            ListOfCustomerUOM = new List<SelectListItem>();
        }
    }
}
