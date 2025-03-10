using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BundleViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string BundleName { get; set; }

        public Nullable<int> ItemType { get; set; }

        public string Sku { get; set; }

        public string SalesDescription { get; set; }

        public bool IsDisplayPrintingOrSending { get; set; }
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
        public List<BundleItemMappingViewModel> BundleItems { get; set; } = new List<BundleItemMappingViewModel>();
        public List<SelectListItem> ListOfItemType { get; set; } = new List<SelectListItem>();

    }

    public class BundleItemMappingViewModel
    {
        public Guid Id { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        public string ItemDescription { get; set; }
        public string ItemName { get; set; }

        public int Qty { get; set; }

        public List<SelectListItem> ListOfItem { get; set; } = new List<SelectListItem>();
    }


    public class BundleListViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string BundleName { get; set; }

        public string Sku { get; set; }

        public string SalesDescription { get; set; }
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

    public class BundleListViewModelData
    {
        public List<BundleListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
