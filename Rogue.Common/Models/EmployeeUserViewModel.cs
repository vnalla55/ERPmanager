using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeUserViewModel
    {
        public Guid Id { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeTitle { get; set; }
        public string Supervisor { get; set; }
        public string AssignToName { get; set; }
        public string Status { get; set; }
        public bool IsEnable { get; set; }
    }
    public class EmployeeUserViewModelData
    {
        public List<EmployeeUserViewModel> Data { get; set; }
        public int Total { get; set; }

    }
    public class EmployeeUserStatusModel
    {
        public string Value { get; set; }
        public string Name { get; set; }
    }

    public class EmployeeUserStatusChangeViewModel
    {
        public Guid Id { get; set; }

        public bool IsEnable { get; set; }
    }


}
