using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class MileageSettingViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Billable { get; set; }
        public decimal RatePerMile { get; set; }
        //public long CustomerId { get; set; }
        public List<long> CustomerIds { get; set; } // Assigned To
        public string StrCustomerIds { get; set; }
        public decimal BillableRate { get; set; }
        //public Guid UOMId { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfUOM { get; set; }
        public List<SelectListItem> ListOfBillable { get; set; }
        public MileageSettingViewModel()
        {
            ListOfBillable = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfUOM = new List<SelectListItem>();
        }
    }

    public class MileageSettingViewModelData
    {
        public List<MileageSettingListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
    public class MileageSettingListViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Billable { get; set; }
        public decimal RatePerMile { get; set; }
        public string CustomerName { get; set; }
        public decimal BillableRate { get; set; }
        //public string UOMName { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;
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
    }
}
