using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketFleetDetail_Audit
    {
        public Guid AuditId { get; set; }

        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Note { get; set; }

        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }

        public Nullable<Guid> RefId { get; set; }

        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxAmount { get; set; }

        public bool IsMarkUp { get; set; }

        public Nullable<Guid> PurchaseOrderId { get; set; }

        public Guid FleetId { get; set; }

        public Nullable<Guid> AssignAssetId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> MarkUpAmount { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Flag { get; set; }
    }
}
