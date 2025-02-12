using System;

namespace Rogue.Common.Models
{
    public class FleetRateViewModel
    {
        public Guid FleetRateId { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public long FleetId { get; set; }

        public string FleetName { get; set; }

        public decimal Rate { get; set; }

        public string EmployeeName { get; set; }

        public Guid EmployeeId { get; set; }

    }
}
