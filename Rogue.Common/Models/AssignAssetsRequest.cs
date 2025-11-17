using System;

namespace Rogue.Common.Models
{
    public class AssignAssetsRequest
    {
        public Guid PurchaseOrderId { get; set; }
        public Guid ItenCodeId { get; set; }
        public long ItemCount { get; set; }

        public long PurchaseOrderDetailId { get; set; }
    }
}
