using System;

namespace Rogue.Common.Models
{
    public class UserHistoryViewModel
    {
        public Guid UserHistoryId { get; set; }

        public Guid UserId { get; set; }

        public Nullable<DateTime> EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }

    }
}
