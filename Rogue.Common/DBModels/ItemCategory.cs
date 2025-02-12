using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ItemCategory
    {
        [Key]
        public long ItemCategoryId { get; set; }

        public string ItemCategoryName { get; set; }

        public string CategoryDescription { get; set; }
        public string FullyQualifiedCategoryName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<Guid> GLCodeId { get; set; }

        public bool IsSubCategory { get; set; }
        public Nullable<long> ParentCategoryId { get; set; }

        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
        public string ParentRefName { get; set; }
        public string ParentRefType { get; set; }
        public string ParentRefValue { get; set; }
    }
}
