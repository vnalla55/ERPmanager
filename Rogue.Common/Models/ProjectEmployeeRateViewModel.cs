using System;

namespace Rogue.Common.Models
{
    public class ProjectEmployeeRateViewModel
    {
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string EmployeeTitleName { get; set; }

        public Nullable<Guid> EmployeTitleId { get; set; }

        public decimal PayRollRate { get; set; }

        public decimal Rate { get; set; }

        public Guid EmployeeItemId { get; set; }
        public string UOMType { get; set; }

    }
}
