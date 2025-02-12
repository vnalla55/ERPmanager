using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectCustomerDetailsViewModel
    {
        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        //public long CityId { get; set; }

        //public long StateId { get; set; }

        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public string FaxNumber { get; set; }

        public List<SelectListItem> ListOfLeaseLocation { get; set; }

        public List<SelectListItem> ListOfCustomerForeman { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }


        public ProjectCustomerDetailsViewModel()
        {
            ListOfLeaseLocation = new List<SelectListItem>();
            ListOfCustomerForeman = new List<SelectListItem>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
        }
    }
}
