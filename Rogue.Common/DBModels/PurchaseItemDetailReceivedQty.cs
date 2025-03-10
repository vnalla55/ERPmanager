using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseItemDetailReceivedQty
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Nullable<DateTime> ReceivedDate { get; set; }

        public Nullable<Guid> ReceivedBy { get; set; }
        public Guid ItemCodeId { get; set; }
        public Guid ItemId { get; set; }
    }
}
