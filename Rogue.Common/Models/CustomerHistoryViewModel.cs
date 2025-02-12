using System;

namespace Rogue.Common.Models
{
    public class CustomerHistoryViewModel
    {
        public Guid Id { get; set; }

        public long CustomerId { get; set; }

        public Nullable<DateTime> EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
