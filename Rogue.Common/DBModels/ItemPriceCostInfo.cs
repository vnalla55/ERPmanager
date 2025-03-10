using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ItemPriceCostInfo
    {
        [Key]
        public long PriceCostInfoId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public long VendorId { get; set; }

        public int? ApprovedStatus { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int AddEditAction { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<Guid> ItemId { get; set; }
    }
}
