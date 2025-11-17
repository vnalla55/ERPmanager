using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class LeaseLocationViewModel : BaseViewModel
    {
        public Guid LeaseLocationId { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }
        public string CustomerName { get; set; }

        public string LeaseLocationName { get; set; }

        public string AFENumber { get; set; }

        public string Address { get; set; }

        public string City { get; set; }
        public Nullable<long> StateId { get; set; }
        public string BranchName { get; set; }
        public string BranchsIdsJson { get; set; }
        public List<long> BranchsIds { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
        public string State { get; set; }

        public string County { get; set; }

        public string ZipCode { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Note { get; set; }

        public string ApprovedBy { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public string CreatedByName { get; set; }

        public string UpdatedByName { get; set; }

        public string StatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return "Active";
                else if (Status == (int)StatusEnum.InActive)
                    return "InActive";
                else
                    return "";
            }
        }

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

        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfSubCustomer { get; set; }
        public List<SelectListItem> ListOfBranchs { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public List<LeaseLocationsAFEHistoryViewModel> LeaseLocationsAFEHistoryViewModels { get; set; }

        public List<LeaseLocationHistoryViewModel> LeaseLocationHistory { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

        public LeaseLocationViewModel()
        {
            BranchsIds = new List<long>(); 
            ListOfBranchs = new List<SelectListItem>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            LeaseLocationsAFEHistoryViewModels = new List<LeaseLocationsAFEHistoryViewModel>();
            LeaseLocationHistory = new List<LeaseLocationHistoryViewModel>();
        }

    }

    public class LeaseLocationViewModelData
    {
        public List<LeaseLocationViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
