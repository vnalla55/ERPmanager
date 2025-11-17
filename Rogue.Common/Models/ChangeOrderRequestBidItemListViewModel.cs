using System;

namespace Rogue.Common.Models
{
    public class ChangeOrderRequestBidItemListViewModel
    {
        public Guid Id { get; set; }
        public Guid ChangeOrderId { get; set; }
        public Guid BidClassId { get; set; }
        public string BidClassNo { get; set; }
        public string BidClassName { get; set; }
        public Guid BidItemId { get; set; }
        public string BidItemNo { get; set; }
        public string BidItemName { get; set; }
        public int BidItemQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal RawUnitCost { get; set; }
        public decimal TotalPrice { get; set; }
        public int ApprovedStatus { get; set; }
    }
}
