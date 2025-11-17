using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeAssignOnboardingTaskViewModel
    {
        public Guid Id { get; set; }
        public Guid EmpId { get; set; }
        public string EmpName { get; set; }
        public string SupvisorName { get; set; }
        public Guid TemplateId { get; set; }
        public string TemplateName { get; set; }
        public string OnboardingStatus { get; set; }
        public int TotalTaskcount { get; set; }
        public int CompleteTaskCount { get; set; }
        public decimal completePercentage { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        public List<SelectListItem> ListOfTemplate { get; set; }
        public List<EmployeeAssignOnboardTaskviewModel> EmployeeAssignOnboardTaskModel { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public EmployeeAssignOnboardingTaskViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfTemplate = new List<SelectListItem>();
            EmployeeAssignOnboardTaskModel = new List<EmployeeAssignOnboardTaskviewModel>();
        }
    }

    public class EmployeeAssignOnboardTaskviewModel
    {
        public Guid Id { get; set; }
        public string SectionName { get; set; }
        public List<EmployeeAsignTaskViewModel> EmployeeAsignTaskModel { get; set; }
        public EmployeeAssignOnboardTaskviewModel()
        {
            EmployeeAsignTaskModel = new List<EmployeeAsignTaskViewModel>();
        }
    }

    public class EmployeeAsignTaskViewModel
    {
        public Guid Id { get; set; }
        public Guid EmpOnboardingId { get; set; }
        public string SectionName { get; set; }
        public string Task { get; set; }
        public bool IsComplete { get; set; }
        public Guid? AssignEmpId { get; set; }
        public Nullable<DateTime> Duedate { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }

        public EmployeeAsignTaskViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
        }
    }
}
