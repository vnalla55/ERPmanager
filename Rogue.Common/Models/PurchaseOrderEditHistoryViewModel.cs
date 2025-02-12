using System;

namespace Rogue.Common.Models
{
    public class PurchaseOrderEditHistoryViewModel
    {
        public long EditHistoryId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Nullable<DateTime> EditedDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
