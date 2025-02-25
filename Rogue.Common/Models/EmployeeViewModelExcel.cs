using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class EmployeeViewModelExcel
    {
        public string EmployeeName { get; set; }
        public string EmployeeTitle { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string BranchName { get; set; }
        public string Department { get; set; }
        public string SupervisorName { get; set; }
        public string TicketBillingAccess { get; set; }
        public string PayScheduleType { get; set; }
        public decimal HourlyPayRate { get; set; }
    }

}
