using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class OnboardingTemplateViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string TemplateName { get; set; }

        public string Note { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; }
        public List<OnboardingTemplateSectionViewModel> OnboardingTemplateSectionViewModel { get; set; }
        public OnboardingTemplateViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            OnboardingTemplateSectionViewModel = new List<OnboardingTemplateSectionViewModel>();
        }
    }

    public class OnboardingTemplateListViewModel
    {
        public Guid Id { get; set; }

        public string TemplateName { get; set; }

        public int TaskCount { get; set; }

        public int AssignedCount { get; set; }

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

    public class OnboardingTemplateViewModelData
    {
        public List<OnboardingTemplateListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
