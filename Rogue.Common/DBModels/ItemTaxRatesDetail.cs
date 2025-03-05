using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ItemTaxRatesDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public long VendorId { get; set; }

        public Guid TaxId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxRatePercentage { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public int AddEditAction { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<Guid> ItemId { get; set; }
    }
}
