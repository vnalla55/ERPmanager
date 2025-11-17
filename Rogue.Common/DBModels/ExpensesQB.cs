using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ExpensesQB
    {
        [Key]
        public Guid Id { get; set; }
        public string QuickBookId { get; set; }

        public string AccountName { get; set; }

        public string AccountValue { get; set; }

        public int? PaymentType { get; set; }

        public string EntityName { get; set; }

        public string EntityType { get; set; }

        public string EntityValue { get; set; }

        public int? AddrId { get; set; }

        public string Line1 { get; set; }

        public string Line2 { get; set; }

        public string Line3 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }

        public decimal? TotalAmt { get; set; }

        public string TxnNum { get; set; }

        public string Memo { get; set; }

        public int? PrintStatus { get; set; }

        public int? TxnType { get; set; }

        public string DocNumber { get; set; }

        public DateTime? TxnDate { get; set; }

        public string DepartmentName { get; set; }

        public string DepartmentValue { get; set; }

        public string CurrencyName { get; set; }

        public string CurrencyValue { get; set; }

        public string PrivateNote { get; set; }

        public string SyncToken { get; set; }

        public DateTime? CreatedTime { get; set; }

        public DateTime? LastUpdatedTime { get; set; }

    }
}
