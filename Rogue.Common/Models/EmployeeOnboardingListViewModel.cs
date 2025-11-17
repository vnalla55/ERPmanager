using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeOnboardingListViewModel
    {
        public Guid Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmployeeName { get; set; }
        public string SupvisorName { get; set; }
        //public Guid TemplateId { get; set; }
        public string TemplateName { get; set; }
        public string OnboardingStatus { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalTaskcount { get; set; }
        public int CompleteTaskCount { get; set; }
        public decimal completePercentage { get; set; }

    }


    public class EmployeeOnboardingListViewModelData
    {
        public List<EmployeeOnboardingListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
