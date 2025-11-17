using System;

namespace Rogue.Common.Models
{
    public class LeaseLocationHistoryViewModel
    {
        public Guid Id { get; set; }

        public Guid LeaseLocationId { get; set; }

        public DateTime EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
