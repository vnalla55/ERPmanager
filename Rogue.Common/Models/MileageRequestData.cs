using System;

namespace Rogue.Common.Models
{
    public class MileageRequestData
    {
        public decimal RatePerMile { get; set; }

        public decimal BillableRate { get; set; }

        public string MileageName { get; set; }

        public string UOMName { get; set; }
        public Guid UOMId { get; set; }
        public string UOMType { get; set; }
    }
}
