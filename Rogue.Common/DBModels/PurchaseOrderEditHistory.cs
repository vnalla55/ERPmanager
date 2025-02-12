using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderEditHistory
    {
        [Key]
        public long EditHistoryId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Nullable<DateTime> EditedDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
