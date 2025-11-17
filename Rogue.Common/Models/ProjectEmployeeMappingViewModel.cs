using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectEmployeeMappingViewModel
    {
        public Guid MappingId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid EmployeeTitleId { get; set; }

        public string EmployeeTitleName { get; set; }
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public bool IsUsed { get; set; }

        //Is Employee Is Used In Current Project 
        public List<EmployeeViewModel> EmployeeList { get; set; }
        public ProjectEmployeeMappingViewModel()
        {
            EmployeeList = new List<EmployeeViewModel>();
        }
    }

    public class EmployeeViewModel
    {
        public Guid MappingId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid EmployeeTitleId { get; set; }
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public bool IsUsed { get; set; }
    }
}
