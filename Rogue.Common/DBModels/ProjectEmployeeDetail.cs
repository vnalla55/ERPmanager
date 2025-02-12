using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ProjectEmployeeDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public Guid ProjectBidItemDetailId { get; set; }

        public Guid EmployeeId { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        public Nullable<Guid> UOMForCustomerAndVendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraMarkupPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalMarkupPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public Nullable<Guid> RefId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxAmount { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalCost { get; set; }
        public Nullable<Guid> PerDiemSettingId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }
    }
}
