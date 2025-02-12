using System;

namespace Rogue.Common.Models
{
    public class ProjectBidItemDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public Guid BidClassId { get; set; }

        public Guid BidItemId { get; set; }

        public int BidItemQty { get; set; }

        public decimal RawUnitCost { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
