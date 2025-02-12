using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class BidItemViewModel : BaseViewModel
    {
        public Guid BidItemId { get; set; }

        public Guid BidClassId { get; set; }

        public string BidClassName { get; set; }  //BidClassNo+BidClassName

        public string BidItemNo { get; set; }

        public string BidItemName { get; set; }

        public string Note { get; set; }

        public List<SelectListItem> ListOfBidClass { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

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

        public BidItemViewModel()
        {
            ListOfBidClass = new List<SelectListItem>();
        }
    }

    public class BidItemViewModelData
    {
        public List<BidItemViewModel> Data { get; set; }

        public int Total { get; set; }
    }

}
