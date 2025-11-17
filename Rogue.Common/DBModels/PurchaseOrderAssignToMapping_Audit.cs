using System;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderAssignToMapping_Audit
    {
        public Guid AuditId { get; set; }

        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Guid AssignedToId { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Flag { get; set; }
    }
}
