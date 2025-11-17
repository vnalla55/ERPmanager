using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderEmployeeMappingViewModel
    {
        public Guid MappingId { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid EmployeeTitleId { get; set; }
        public string EmployeeTitleName { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public bool IsUsed { get; set; }
        public List<ChangeOrderEmployeeViewModel> EmployeeList { get; set; }
        public ChangeOrderEmployeeMappingViewModel()
        {
            EmployeeList = new List<ChangeOrderEmployeeViewModel>();
        }
    }

    public class ChangeOrderEmployeeViewModel
    {
        public Guid MappingId { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid EmployeeTitleId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public bool IsUsed { get; set; }
    }
}
