using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ExpenseBillPaymentQB
    {
        [Key]
        public Guid Id { get; set; }
        public string QuickBooksBillId { get; set; }
        public int? VendorRef_Value { get; set; }

        public string VendorRef_Name { get; set; }

        public int? PayType { get; set; }

        public int? BankAccountRef_Value { get; set; }

        public string BankAccountRef_Name { get; set; }

        public decimal? TotalAmt { get; set; }

        public DateTime? TxnDate { get; set; }

        public int? DepartmentRef_Value { get; set; }

        public string CurrencyRef_Value { get; set; }

        public string PrivateNote { get; set; }

        public string TxnStatus { get; set; }

        public string DocNumber { get; set; }

        public int? SyncToken { get; set; }

        public DateTime? CreateTime { get; set; }

        public DateTime? LastUpdatedTime { get; set; }

    }

    public class ExpenseBillPaymentDetailQB
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? BillPaymentId { get; set; }

        public decimal? Amount { get; set; }

        public int? LinkedTxn_TxnId { get; set; }

        public string LinkedTxn_TxnType { get; set; }

        public int? LinkedTxn_TxnLineId { get; set; }

    }
}
