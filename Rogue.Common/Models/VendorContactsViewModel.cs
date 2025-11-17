using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorContactsViewModel
    {
        public Guid VendorContactId { get; set; }

        public long VendorId { get; set; }

        public string CompanyName { get; set; }

        public string Name { get; set; }

        public string JobTitle { get; set; }


        public string Email { get; set; }

        public string Phone { get; set; }

        public string IsContactPersonNotification { get; set; }

        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }


        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }


        public List<SelectListItem> ListOfContactPersonNotification { get; set; }

        public VendorContactsViewModel()
        {
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListOfContactPersonNotification = new List<SelectListItem>();
        }
    }
}
