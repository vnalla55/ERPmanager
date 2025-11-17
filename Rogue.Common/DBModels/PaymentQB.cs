using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class PaymentQB
    {
        [Key]
        public Guid TransactionId { get; set; }

        public string QuickBooksId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerRefValue { get; set; }

        public string RemitToRef { get; set; }

        public string ARAccountRef { get; set; }

        public string DepositToAccountRef { get; set; }

        public string PaymentMethodRef { get; set; }

        public string PaymentRefNum { get; set; }

        public decimal? TotalAmt { get; set; }

        public decimal? UnappliedAmt { get; set; }

        public bool? ProcessPayment { get; set; }

        public string DocNumber { get; set; }

        public DateTimeOffset? TxnDate { get; set; }

        public string DepartmentRef { get; set; }

        public string CurrencyName { get; set; }

        public string CurrencyValue { get; set; }

        public string PrivateNote { get; set; }

        public string TxnStatus { get; set; }

        public string TxnSource { get; set; }

        public string TaxFormType { get; set; }

        public string TaxFormNum { get; set; }

        public string TransactionLocationType { get; set; }

        public string Tag { get; set; }

        public string TxnApprovalInfo { get; set; }

        public string RecurDataRef { get; set; }

        public string RecurringInfo { get; set; }

        public string ProjectRef { get; set; }

        public string SyncToken { get; set; }

        public string CreatedByRef { get; set; }

        public DateTimeOffset? CreateTime { get; set; }

        public string LastModifiedByRef { get; set; }

        public DateTimeOffset? LastUpdatedTime { get; set; }

        public string Domain { get; set; }

        public bool? Sparse { get; set; }

        public string NameAndId { get; set; }

        public string Overview { get; set; }

        public string HeaderLite { get; set; }

        public string HeaderFull { get; set; }

    }

    public class PaymentDetailQB
    {
        [Key]
        public Guid LineId { get; set; }

        public Guid? TransactionId { get; set; }

        public int? LineNum { get; set; } = 0;

        public string Description { get; set; }

        public decimal? Amount { get; set; }

        public string TxnId { get; set; }

        public string TxnType { get; set; }

        public string TxnLineId { get; set; }

        public decimal? txnOpenBalance { get; set; }

        public string txnReferenceNumber { get; set; }

        public string ProjectRef { get; set; }

    }
}
