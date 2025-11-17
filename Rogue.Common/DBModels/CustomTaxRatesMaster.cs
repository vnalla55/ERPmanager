using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class CustomTaxRatesMaster
    {
        [Key]
        public Guid Id { get; set; }

        public string CustomTaxName { get; set; }

        public Guid StateAgencyId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxPercentage { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

    }
}
