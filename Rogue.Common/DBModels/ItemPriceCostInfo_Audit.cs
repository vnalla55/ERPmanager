using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ItemPriceCostInfo_Audit
    {
        public Guid Id { get; set; }

        public long PriceCostInfoId { get; set; }

        public Nullable<long> VendorId { get; set; }

        public Guid ItemCodeId { get; set; }

        public int ApprovedStatus { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Price { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<Guid> UOMforCustomerAndVendorId { get; set; }

        public int AddEditAction { get; set; }

        public string Flag { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
