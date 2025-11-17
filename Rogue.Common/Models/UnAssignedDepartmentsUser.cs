using System;

namespace Rogue.Common.Models
{
    public class UnAssignedDepartmentsUser
    {
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public bool IsChecked { get; set; }
    }
}
