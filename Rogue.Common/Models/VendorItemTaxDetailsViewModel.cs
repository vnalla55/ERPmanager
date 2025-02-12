using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorItemTaxDetailsViewModel
    {
        public Guid Id { get; set; }

        public Guid ItemCodeId { get; set; }

        public string VendorName { get; set; }

        public string ItemName { get; set; }

        //public int TaxCount { get; set; }

        public Guid TaxId { get; set; }

        public string TaxName { get; set; }

        public decimal TaxPercentage { get; set; }

        public List<SelectListItem> ListOfItem { get; set; }

        public List<SelectListItem> ListOfTax { get; set; }

        public long VendorId { get; set; }

        public Guid UniqueId { get; set; }

        public VendorItemTaxDetailsViewModel()
        {
            ListOfItem = new List<SelectListItem>();
            ListOfTax = new List<SelectListItem>();
        }

    }
}
