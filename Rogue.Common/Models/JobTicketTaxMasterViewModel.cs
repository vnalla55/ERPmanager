using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobTicketTaxMasterViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid StateAgencyId { get; set; }
        public string StateAgencyName { get; set; }
        public long CountyId { get; set; }
        public long CityId { get; set; }
        public string StateName { get; set; }
        public string CountyName { get; set; }
        public string CityName { get; set; }
        public decimal TotalTaxPercentage { get; set; }
        public List<SelectListItem> ListOfStateAgency { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public JobTicketTaxMasterViewModel()
        {
            ListOfStateAgency = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
        }
    }

    public class JobTicketTaxMasterViewModelData
    {
        public List<JobTicketTaxMasterViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
