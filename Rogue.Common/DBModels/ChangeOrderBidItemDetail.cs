using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderBidItemDetail
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }

        public int BidItemQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetProfitMargin { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetProfitMarkup { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TotalTax { get; set; }

    }
}
