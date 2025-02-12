using System;

namespace Rogue.Common.Models
{
    public class ProjectHistoryViewModel
    {
        public Guid ProjectHistoryId { get; set; }

        public Guid ProjectId { get; set; }

        public Nullable<DateTime> EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
