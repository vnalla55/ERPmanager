using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemClassViewModel : BaseViewModel
    {
        public long ItemClassId { get; set; }

        public string ItemClassName { get; set; }

        public List<long> BranchsIds { get; set; }
        public List<Guid> JobClassTypeIds { get; set; }
        public string BranchesName { get; set; }
        public string JobTypesName { get; set; }
        public List<SelectListItem> ListOfBranchs { get; set; }
        public List<SelectListItem> ListOfJobClassTypes { get; set; }
        public string SystemUseNo { get; set; }

        public List<SelectListItem> ListOfCategory { get; set; }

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

        public ItemClassViewModel()
        {
            ListOfCategory = new List<SelectListItem>();
            ListOfJobClassTypes = new List<SelectListItem>();
        }

    }

    public class ItemClassViewModelData
    {
        public List<ItemClassViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
