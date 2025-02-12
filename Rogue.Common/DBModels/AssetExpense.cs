using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class AssetExpense
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }
        public long ExpenseType { get; set; }
        public long VendorId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public bool Source { get; set; }
        public Nullable<DateTime> ExpenseDate { get; set; }
        public string Note { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public Nullable<int> FrequencyTypeId { get; set; }
    }
}
