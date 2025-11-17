using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class SalesTax
    {
        [Key]
        public Guid SalesTaxId { get; set; }
        public string SalesTaxName { get; set; }

        [Column(TypeName = "decimal(20,4)")]
        public decimal Tax { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
    }
}
