using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetCategoryViewModel : BaseViewModel
    {
        public Guid AssetCategoryId { get; set; }

        public string AssetCategoryName { get; set; }

        public long ItemCategoryId { get; set; }

        public string ItemCategoryName { get; set; }

        //public long ItemClassId { get; set; }

        //public string ItemClassName { get; set; }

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

        public List<SelectListItem> ListOfItemCategory { get; set; }

        //public List<SelectListItem> ListOfItemClass { get; set; }

        public AssetCategoryViewModel()
        {
            ListOfItemCategory = new List<SelectListItem>();
            //ListOfItemClass = new List<SelectListItem>();
        }
    }

    public class AssetCategoryViewModelData
    {
        public List<AssetCategoryViewModel> Data { get; set; }

        public int Total { get; set; }
    }
}
