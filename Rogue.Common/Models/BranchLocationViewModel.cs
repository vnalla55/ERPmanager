using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BranchLocationViewModel : BaseViewModel
    {
        public long BranchId { get; set; }

        public string BranchProfileName { get; set; }
        public List<long> CustomerIds { get; set; }
        public string CustomerName { get; set; }
        public List<Guid> JobTypeIds { get; set; }
        public string JobTypeName { get; set; }
        public List<long> ItemClassIds { get; set; }
        public string ItemClassName { get; set; }
        public List<Guid> BillingTypeIds { get; set; }
        public string BillingTypeName { get; set; }

        //public Nullable<Guid> BranchAdminId { get; set; }

        //public string BranchAdminUserEmail { get; set; }

        //public string BranchAdminUserName { get; set; }

        public string Address { get; set; }

        public string State { get; set; }

        public string County { get; set; }

        public string City { get; set; }

        public string ZipCode { get; set; }

        public string Note { get; set; }

        public Nullable<long> DefaultCurrencyId { get; set; }

        public string TimezoneId { get; set; }

        public string PhoneNumber { get; set; }

        public Nullable<long> StateId { get; set; }

        public Nullable<long> CountyId { get; set; }

        public Nullable<long> CityId { get; set; }

        public List<SelectListItem> ListofStates { get; set; }

        public List<SelectListItem> ListOfCounty { get; set; }

        public List<SelectListItem> ListOfCity { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfBillingType{ get; set; }
        public List<SelectListItem> ListOfJobType { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<SelectListItem> ListOfDefaultCurrency { get; set; }

        public List<SelectListItem> ListOfTimezone { get; set; }

        public long NoOfUsers { get; set; }

        //[IgnoreDataMember]
        //public string IsViewOnly { get; set; }

        public BranchLocationViewModel()
        {
            ListofStates = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfDefaultCurrency = new List<SelectListItem>();
            ListOfTimezone = new List<SelectListItem>();
            ListOfBillingType = new List<SelectListItem>();
            ListOfJobType = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }

    }

    public class BranchLocationViewModelData
    {
        public List<BranchLocationViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
