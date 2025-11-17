using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorUserViewModel : VendorBaseViewModel
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Password { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string County { get; set; }

        public List<VendorUserRoleMappingViewModel> VendorUserRoleMappingViewModels { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }

        //public List<SelectListItem> ListOfCountry { get; set; }

        //public List<SelectListItem> ListOfState { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public List<SelectListItem> ListOfVendorUserRole { get; set; }

        public List<string> VendorUserRoleIds { get; set; }     // Selecting Different types of Role i.e. RoleIds 

        public List<string> VendorUserRoleNames { get; set; } // Displaying Role Names In List

        public string DisplayVendorUserRoleNames            // Displaying Comma separed String Role Names
        {
            get
            {
                if (VendorUserRoleNames != null)
                    return string.Join(",", VendorUserRoleNames);
                else
                    return string.Empty;
            }
        }

        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }
        public VendorUserViewModel()
        {
            VendorUserRoleMappingViewModels = new List<VendorUserRoleMappingViewModel>();
            ListOfVendorUserRole = new List<SelectListItem>();
            VendorUserRoleIds = new List<string>();
            VendorUserRoleNames = new List<string>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
        }

    }
}
