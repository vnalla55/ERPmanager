using System;

namespace Rogue.Common.Models
{
    public class PurchaseItemDetailReceivedQtyViewModel
    {
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Nullable<DateTime> ReceivedDate { get; set; }

        public Nullable<Guid> ReceivedBy { get; set; }
        public Guid ItemCodeId { get; set; }
        public string ReceivedByName { get; set; }

        public decimal ReceivedQty { get; set; }
        public string ReceiptNumber { get; set; }
        public Guid ItemId { get; set; }
    }
}
