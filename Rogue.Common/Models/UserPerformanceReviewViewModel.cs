using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserPerformanceReviewViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string EmployeeName { get; set; }

        public string Position { get; set; }  //Employee Title Name

        public string SupervisorName { get; set; }

        public string DepartmentName { get; set; }

        public DateTime StartsFromDate { get; set; }

        public DateTime EndToDate { get; set; }

        public string AccomplishmentsDuringPeriod { get; set; }

        public string RequiringImprovement { get; set; }

        public string ActionsTakenToImprovePerformance { get; set; }

        public string ProfessionalDevelopmentGoal { get; set; }

        public decimal OverallPerformanceRating { get; set; }

        public string EmployeeComments { get; set; }

        public string EmployeeSignaturePath { get; set; } //Store - Image Name

        public Nullable<DateTime> EmployeeSignDate { get; set; }

        public string EmployeeSignatureFullPath { get; set; } // Edit Time Display Sign Image

        public string EmployeeSignBase64 { get; set; }   // To Save Image 

        public string SupervisorSignaturePath { get; set; }   //Store - Image Name

        public string SupervisorSignatureFullPath { get; set; } // Edit Time Display Sign Image

        public DateTime SupervisorSignDate { get; set; }

        public string SupervisorSignBase64 { get; set; } // To Save Image

        public List<UserPerformanceReviewDetailViewModel> UserPerformanceReviews { get; set; }

        public UserPerformanceReviewViewModel()
        {
            UserPerformanceReviews = new List<UserPerformanceReviewDetailViewModel>();
        }
    }

    public class UserPerformanceReviewDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid PerformanceReviewId { get; set; }

        public string Title { get; set; }  //Criteria Title

        public string Description { get; set; }  //Criteria Description

        public Guid CriteriaId { get; set; }

        public int CriteriaValue { get; set; }
    }
}
