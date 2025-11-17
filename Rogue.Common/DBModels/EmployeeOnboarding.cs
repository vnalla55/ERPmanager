using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeeOnboarding
    {
        [Key]
        public Guid Id { get; set; }
        public Guid EmpId { get; set; }
        public string TemplateName { get; set; }
        public string OnboardingStatus { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }
        public int TotalTask { get; set; }
    }
}
