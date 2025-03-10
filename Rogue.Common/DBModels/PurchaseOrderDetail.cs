using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderDetail
    {
        [Key]
        public long PurchaseOrderDetailId { get; set; }

        public Guid PurchaseOrderId { get; set; }
        public Nullable<Guid> ItemCodeId { get; set; }
        public Nullable<Guid> ItemId { get; set; }
        public string ItemDescription { get; set; }
        public string GLCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Qty { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public Nullable<bool> IsRogueAsset { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReceivedQty { get; set; }
        public bool IsRelease { get; set; }
        public bool IsBillable { get; set; }
        public bool IsTaxApply { get; set; }

        public int ConvertedItemCount { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
