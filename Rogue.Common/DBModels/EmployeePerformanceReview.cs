using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeePerformanceReview
    {
        [Key]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public DateTime StartsFromDate { get; set; }

        public DateTime EndToDate { get; set; }

        public string AccomplishmentsDuringPeriod { get; set; }

        public string RequiringImprovement { get; set; }

        public string ActionsTakenToImprovePerformance { get; set; }

        public string ProfessionalDevelopmentGoal { get; set; }

        public decimal OverallPerformanceRating { get; set; }

        public string EmployeeComments { get; set; }

        public string EmployeeSignaturePath { get; set; }

        public DateTime? EmployeeSignDate { get; set; }

        public string SupervisorSignaturePath { get; set; }

        public DateTime SupervisorSignDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int Status { get; set; }

    }
}
