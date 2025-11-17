using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BidClassMasterViewModel : BaseViewModel
    {
        public Guid BidClassId { get; set; }

        public string BidClassNo { get; set; }

        public string BidClassName { get; set; }

        public string Note { get; set; }

        //[IgnoreDataMember]
        //public string IsViewOnly { get; set; }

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

    }

    public class BidClassMasterViewModelData
    {
        public List<BidClassMasterViewModel> Data { get; set; }

        public int Total { get; set; }

    }
}
