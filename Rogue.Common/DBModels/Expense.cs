using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class Expense
    {
        [Key]
        public Guid ExpenseId { get; set; }

        public DateTime ExpenseDate { get; set; }

        public Nullable<long> ExpenseTypeId { get; set; } = 0;

        public string Reason { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public Nullable<Guid> PaymentMethodId { get; set; }
        public string PayeeId { get; set; }
        //public Nullable<Guid> PaymentMethodId { get; set; }
        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public Nullable<Guid> PaymentAccountId { get; set; }
        public string AccountRefName { get; set; }
        public string AccountRefValue { get; set; }
        public string PaymentMethodRefName { get; set; }
        public string PaymentMethodRefValue { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<long> DepartmentId { get; set; }
        public string DepartmentRefName { get; set; }
        public string DepartmentRefValue { get; set; }
        public string EntityRefValue { get; set; }
        public string EntityRefName { get; set; }
        public string EntityRefType { get; set; }
        public string QuickBookId { get; set; }
        public string SynkToken { get; set; }

    }
}
