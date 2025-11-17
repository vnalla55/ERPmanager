using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketFleetDetail
    {
        [Key]
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        //public Guid AssignAssetId { get; set; }
        public Nullable<Guid> PurchaseOrderId { get; set; }
        public Nullable<Guid> AssignAssetId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }

        public Guid FleetId { get; set; }

        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }
        public bool IsMarkUp { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Note { get; set; }

        public Nullable<Guid> RefId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MarkUpAmount { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public long? ItemClassId { get; set; }

    }
}
