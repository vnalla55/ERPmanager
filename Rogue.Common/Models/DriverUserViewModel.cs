using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class DriverUserViewModel
    {
        public Guid Id { get; set; }
        public string DriverName { get; set; }
        public string EmployeeTitle { get; set; }
        public string Supervisor { get; set; }
        public string AssignToName { get; set; }
        public string Status { get; set; }
        public bool IsEnable { get; set; }
    }

    public class DriverUserViewModelData
    {
        public List<DriverUserViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
