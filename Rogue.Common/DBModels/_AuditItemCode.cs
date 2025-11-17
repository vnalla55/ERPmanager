using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class _AuditItemCode
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string StockedItems { get; set; }
        public string SerialNumber { get; set; }

        public long ItemClassId { get; set; }

        public long ItemCategoryId { get; set; }

        public bool IsCustomerRate { get; set; }
        public bool IsTaxable { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid GLCodeIdExpense { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<Guid> CreatedBy { get; set; }
        public Nullable<long> VendorCreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public string Flag { get; set; }

    }
}
