using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderTaxDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Guid TaxId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxValue { get; set; }

        public bool IsUsed { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
