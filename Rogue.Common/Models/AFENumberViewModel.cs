using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class AFENumberViewModel : BaseViewModel
    {
        public Guid AFENumberId { get; set; }

        public string AFENumberOrAFEProperty { get; set; }

        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public Guid LeaseLocationId { get; set; }

        public string LeaseLocationName { get; set; }

        public string Note { get; set; }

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

        public string CreatedByName { get; set; }

        public string UpdatedByName { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public List<long> BranchIds { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfleaselocations { get; set; }

        public List<SelectListItem> ListOfBranch { get; set; }

        public string BranchNames { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

        public AFENumberViewModel()
        {
            ListOfCustomer = new List<SelectListItem>();
            ListOfleaselocations = new List<SelectListItem>();
            ListOfBranch=new List<SelectListItem>();
            BranchIds = new List<long>();
        }
    }

    public class AFENumberViewModelData
    {
        public List<AFENumberViewModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class CustomerBranchsLocationsModel
    {
        public List<SelectListItem> ListOfBranch { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListOfLeaseLocation { get; set; }=new List<SelectListItem>();

    }
}
