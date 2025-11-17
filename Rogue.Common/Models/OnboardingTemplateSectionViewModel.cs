using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class OnboardingTemplateSectionViewModel
    {
        public Guid Id { get; set; }
        public string SectionName { get; set; }
        public Guid TemplateId { get; set; }

        public List<OnboardingTemplateTaskViewModel> OnboardingTemplateTaskViewModel { get; set; }
        public OnboardingTemplateSectionViewModel()
        {
            OnboardingTemplateTaskViewModel = new List<OnboardingTemplateTaskViewModel>();
        }
    }
}
