using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketHistory
    {
        [Key]
        public long JobTicketHistoryId { get; set; }

        public Guid JobTicketId { get; set; }

        public Nullable<DateTime> EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }

    }
}
