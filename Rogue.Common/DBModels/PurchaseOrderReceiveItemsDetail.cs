using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderReceiveItemsDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid POReceiveItemId { get; set; }

        public Guid ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReceiveQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalQty { get; set; }
    }
}
