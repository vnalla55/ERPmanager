using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeeAssignOnboardingTask
    {
        [Key]
        public Guid Id { get; set; }
        public Guid EmpOnboardingId { get; set; }
        public string SectionName { get; set; }
        public string TaskName { get; set; }
        public Guid? AssignEmpId { get; set; }
        public Nullable<DateTime> Duedate { get; set; }
        public bool IsComplete { get; set; }
    }
}
