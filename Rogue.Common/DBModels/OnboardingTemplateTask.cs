using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class OnboardingTemplateTask
    {
        [Key]
        public Guid Id { get; set; }
        public string Task { get; set; }
        public Guid TemplateId { get; set; }
        public Guid SectionId { get; set; }
        public Nullable<Guid> EmployeeId { get; set; }

    }
}
