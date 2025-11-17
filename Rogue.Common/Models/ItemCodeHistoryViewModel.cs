using System;

namespace Rogue.Common.Models
{
    public class ItemCodeHistoryViewModel
    {
        public Guid Id { get; set; }

        public Guid ItemCodeId { get; set; }

        public DateTime EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
