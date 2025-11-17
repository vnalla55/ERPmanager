using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ItemCode
    {
        [Key]
        public Guid ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string StockedItems { get; set; }
        public string SerialNumber { get; set; }

        public long ItemClassId { get; set; }

        public Nullable<long> ItemCategoryId { get; set; }

        public bool IsCustomerRate { get; set; }
        public bool IsTaxable { get; set; }

        //public bool IsAttachItemToEmployeeTitle { get; set; }

        //public Nullable<Guid> EmployeeTitleId { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Nullable<Guid> GLCodeIdExpense { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<Guid> CreatedBy { get; set; }
        public Nullable<long> VendorCreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public string ClassRefValue { get; set; }
        public string ClassRefName { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
        public Nullable<int> Type { get; set; }
        public string ParentRefName { get; set; }
        public string ParentRefType { get; set; }
        public string ParentRefValue { get; set; }
        public string ItemName { get; set; }
        public string ItemFullName { get; set; }
        public Nullable<Guid> GLCodeIdExpenseNonBillable { get; set; }
        public Nullable<Guid> ParentItemCodeId { get; set; }
        public int RequiredImageCount { get; set; } = 3;

        // JobTicket Category relationship
        public Nullable<long> JobTicketCategoryId { get; set; }

        [ForeignKey("JobTicketCategoryId")]
        public virtual JobTicketCategory JobTicketCategory { get; set; }
    }
}
