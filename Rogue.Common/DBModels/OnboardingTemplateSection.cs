using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class OnboardingTemplateSection
    {
        [Key]
        public Guid Id { get; set; }
        public string SectionName { get; set; }
        public Guid TemplateId { get; set; }

    }
}
