using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;


namespace Rogue.Common.Models
{
    public class CustomerForemanViewModel : BaseViewModel
    {
        public Guid CustomerForemanId { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string FullName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string FaxNumber { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string County { get; set; }

        public string ZipCode { get; set; }

        public string CustomerName { get; set; }

        //public List<SelectListItem> ListOfStates { get; set; }

        //public List<SelectListItem> ListOfCountries { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfSubCustomers { get; set; }
        public List<long> BranchsIds { get; set; }
        public string BranchesName { get; set; }
        public List<SelectListItem> ListOfBranchs { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;

        public CustomerForemanViewModel()
        {
            //ListOfStates = new List<SelectListItem>();
            //ListOfCountries = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListOfBranchs = new List<SelectListItem>();
            ListOfSubCustomers = new List<SelectListItem>();
        }

    }

    public class CustomerForemanViewModelData
    {
        public List<CustomerForemanViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class CustomerForemanExcelViewModel
    {
        public string CustomerName { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string County { get; set; }

        public string ZipCode { get; set; }
        public string RejectReason { get; set; }
    }

}
