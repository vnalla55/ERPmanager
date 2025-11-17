using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderEmployeeDetail
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid EmployeeId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalMarkupPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraMarkupPercentage { get; set; }
        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }
        public Nullable<Guid> EmployeeTitleId { get; set; }
        public Nullable<Guid> ChangeOrderBidItemDetailId { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public Nullable<decimal> TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalCost { get; set; }
        public Nullable<Guid> PerDiemSettingId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

    }
}
