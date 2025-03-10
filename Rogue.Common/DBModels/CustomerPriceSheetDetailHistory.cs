using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CustomerPriceSheetDetailHistory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CustomerPriceSheetDetailId { get; set; }

        public Nullable<long> ItemCategoryId { get; set; }

        public Nullable<long> ItemClassId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public Guid UOMForCustomerAndVendorId { get; set; }

        public decimal? Price { get; set; }

        public int? ApprovedStatus { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<Guid> ItemId { get; set; }

    }
}
