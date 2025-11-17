using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class CustomerPriceSheet
    {
        [Key]
        public Guid CustomerPriceSheetId { get; set; }

        public long CustomerId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MarkUpPercentage { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
