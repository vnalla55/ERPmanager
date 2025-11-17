using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class JobClassTypeViewModel : BaseViewModel
    {
        public Guid JobClassTypeId { get; set; }

        public string JobClassTypeName { get; set; }
        public List<long> BranchsIds { get; set; }
        public List<Guid> BillingTypeIds { get; set; }
        public List<long> ItemCategoryIds { get; set; }
        public string BranchesName { get; set; }
        public string BilligTypeName { get; set; }
        public string ItemCategoryName { get; set; }
        public string TaxApplicable { get; set; }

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
        public string RejectReason { get; set; } = string.Empty;
        public List<SelectListItem> ListOfBranchs { get; set; }
        public List<SelectListItem> ListOfBillingTypes { get; set; }
        public List<SelectListItem> ItemCategory { get; set; }
        public List<CategorySelectListItem> ListOfItemCategory { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }
        public List<Guid> GLCodeIdIncomeIds { get; set; }

        public JobClassTypeViewModel()
        {
            ListOfBranchs = new List<SelectListItem>();
            ListOfBillingTypes= new List<SelectListItem>();
            ItemCategory = new List<SelectListItem>();
            ListOfItemCategory = new List<CategorySelectListItem> ();
        }
    }

    public class JobClassTypeViewModelData
    {
        public List<JobClassTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
