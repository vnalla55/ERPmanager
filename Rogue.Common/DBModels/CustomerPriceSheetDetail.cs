using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class CustomerPriceSheetDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CustomerPriceSheetId { get; set; }

        public Nullable<long> ItemCategoryId { get; set; }

        public Nullable<long> ItemClassId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }

        public Guid UOMForCustomerAndVendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> NewPrice { get; set; }
        public string Taxable { get; set; }

        public bool IsDeleted { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public int AddEditAction { get; set; }

        public Nullable<Guid> ItemId { get; set; }

    }
}
