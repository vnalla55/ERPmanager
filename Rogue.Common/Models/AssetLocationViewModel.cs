using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetLocationViewModel : BaseViewModel
    {
        public Guid AssetLocationId { get; set; }

        public string AssetLocationName { get; set; }

        public long BranchLocationId { get; set; }

        public string BranchLocationName { get; set; }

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

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public AssetLocationViewModel()
        {
            ListOfBranchLocation = new List<SelectListItem>();
        }
    }

    public class AssetLocationViewModelData
    {
        public List<AssetLocationViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
