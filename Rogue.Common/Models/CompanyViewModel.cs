using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class CompanyViewModel : BaseViewModel
    {
        public long CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Industry { get; set; }
        public string LogoImageUrl { get; set; }
        public IFormFile logofile { get; set; }
        public string ImageBase64 { get; set; }
        public string ZipCode { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountryId { get; set; }
        public Nullable<long> CityId { get; set; }
        public List<SelectListItem> ListofStates { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public CompanyViewModel()
        {
            ListofStates = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
        }

    }

    public class CompanyDataViewModel
    {
        public long CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string StateName { get; set; }
        public string CountyName { get; set; }
        public string CityName { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string LogoImageUrl { get; set; }
    }

}
