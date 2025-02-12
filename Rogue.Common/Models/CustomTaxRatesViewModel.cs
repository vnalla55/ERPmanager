using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CustomTaxRatesViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string CustomTaxName { get; set; }

        public Guid StateAgencyId { get; set; }

        public string StateAgencyName { get; set; }  //display only

        public string TaxDepartmentName { get; set; }   //display only

        public decimal TaxPercentage { get; set; }

        public List<SelectListItem> ListOfStateAgency { get; set; }

        public CustomTaxRatesViewModel()
        {
            ListOfStateAgency = new List<SelectListItem>();
        }
    }

    public class CustomTaxRatesViewModelData
    {
        public List<CustomTaxRatesViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class CustomTaxRatesListViewModel
    {
        public Guid Id { get; set; }
        public string CustomTaxName { get; set; }
        public decimal TaxPercentage { get; set; }
    }
}
