using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UserPerformanceReview
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public DateTime StartsFromDate { get; set; }

        public DateTime EndToDate { get; set; }

        public string AccomplishmentsDuringPeriod { get; set; }

        public string RequiringImprovement { get; set; }

        public string ActionsTakenToImprovePerformance { get; set; }

        public string ProfessionalDevelopmentGoal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OverallPerformanceRating { get; set; }

        public string EmployeeComments { get; set; }

        public string EmployeeSignaturePath { get; set; }

        public Nullable<DateTime> EmployeeSignDate { get; set; }

        public string SupervisorSignaturePath { get; set; }

        public DateTime SupervisorSignDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

    }
}
