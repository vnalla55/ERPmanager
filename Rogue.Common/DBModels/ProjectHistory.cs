using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ProjectHistory
    {
        [Key]
        public Guid ProjectHistoryId { get; set; }

        public Guid ProjectId { get; set; }

        public Nullable<DateTime> EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
