using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemCategoryViewModel : BaseViewModel
    {
        public long ItemCategoryId { get; set; }

        public string ItemCategoryName { get; set; }

        public string CategoryDescription { get; set; }
        public string FullyQualifiedCategoryName { get; set; }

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
        public Nullable<Guid> GLCodeId { get; set; }
        public List<GlCodeSelectListItem> ListOfGlCode { get; set; }

        public bool IsSubCategory { get; set; }
        public Nullable<long> ParentCategoryId { get; set; }
        public string ParentCategoryName { get; set; }

        public List<CategorySelectListItem> ListOfCategory { get; set; }

        public ItemCategoryViewModel()
        {
            ListOfGlCode = new List<GlCodeSelectListItem>();
            ListOfCategory = new List<CategorySelectListItem>();
        }
    }

    public class ItemCategoryViewModelData
    {
        public List<ItemCategoryViewModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class CategorySelectListItem
    {
        public long Id { get; set; }
        public string CategoryName { get; set; }
        public long? ParentId { get; set; }
        public string ParentCategoryName { get; set; }

    }

    public class ItemCategoryExcelViewModel
    {
        public long Id { get; set; }
        public string CategoryName { get; set; }
        public string IsSubCategory { get; set; }
        public string ParentCategoryName { get; set; }
        public string Description { get; set; }
        public string RejectReason { get; set; }
        public int IsUpdateOrNew { get; set; }
    }

    public class ItemCategoryFlatModel
    {
        public long ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public long? ParentCategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
    }
    public class CategoryTreeNode
    {
        public long ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public List<CategoryTreeNode> items { get; set; }
    }
}
