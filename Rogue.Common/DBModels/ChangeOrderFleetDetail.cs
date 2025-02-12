using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderFleetDetail
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public long VendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalMarkupPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraMarkupPercentage { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }
        public Nullable<Guid> RefId { get; set; }
        public Nullable<Guid> AssignAssetId { get; set; }
        public Nullable<Guid> ChangeOrderBidItemDetailId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public Nullable<Guid> CustomerUOMId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VendorQty { get; set; }
        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public Nullable<decimal> TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

    }
}
