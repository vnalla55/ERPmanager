using System;

namespace Rogue.Common.Models
{
    public class OnboardingTemplateTaskViewModel
    {
        public Guid Id { get; set; }
        public string Task { get; set; }
        public Guid TemplateId { get; set; }
        public Guid SectionId { get; set; }
        public Nullable<Guid> EmployeeId { get; set; }
    }
}
