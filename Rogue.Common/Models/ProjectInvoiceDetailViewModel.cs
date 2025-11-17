using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectInvoiceDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ProjectInvoiceId { get; set; }
        public Nullable<Guid> BidItemId { get; set; }
        public string BidItemName { get; set; }
        public Guid BidClassId { get; set; }
        public string BidClassName { get; set; }
        public string Description { get; set; }
        public decimal AmountEntered { get; set; }
        public decimal Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public decimal TaxAmount { get; set; }
        public int ProjectInvoiceType { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
        public List<SelectListItem> ListOfBidItem { get; set; }
        public List<SelectListItem> ListOfBidClass { get; set; }
        public List<EnumModel> ListOfAmountOrPercentage { get; set; }
        public Nullable<int> AmountOrPercentage { get; set; }
        public bool IsTaxApply { get; set; }

        public ProjectInvoiceDetailViewModel()
        {
            ListOfBidItem = new List<SelectListItem>();
            ListOfBidClass = new List<SelectListItem>();
            ListOfAmountOrPercentage = new List<EnumModel>();
        }
    }

    public class GetPriceAndTaxViewModel
    {
        public decimal Price { get; set; }

        public decimal Total { get; set; }

        public decimal TaxAmount { get; set; }
    }
}
