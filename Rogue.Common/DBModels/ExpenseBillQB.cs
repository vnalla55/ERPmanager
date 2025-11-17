using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ExpenseBillQB
    {
        [Key]
        public Guid Id { get; set; }

        public string QuickBooksBillId { get; set; }

        public DateTime? DueDate { get; set; }

        public decimal? Balance { get; set; }

        public decimal? TotalAmt { get; set; }

        public string DocNumber { get; set; }

        public DateTime? TxnDate { get; set; }

        public string PrivateNote { get; set; }

        public string SyncToken { get; set; }

        public string CreatedByRef { get; set; }

        public DateTimeOffset? CreateTime { get; set; }

        public string LastModifiedByRef { get; set; }

        public DateTimeOffset? LastUpdatedTime { get; set; }

        public string VendorRefName { get; set; }

        public string VendorRefValue { get; set; }

        public string APAccountRefName { get; set; }

        public string APAccountRefValue { get; set; }

        public string DepartmentRefName { get; set; }

        public string DepartmentRefValue { get; set; }

        public string CurrencyRefName { get; set; }

        public string CurrencyRefValue { get; set; }

        public string VendorAddrId { get; set; }

        public string VendorAddrLine1 { get; set; }

        public string VendorAddrCity { get; set; }

        public string VendorAddrCountry { get; set; }

        public string VendorAddrCountrySubDivisionCode { get; set; }

        public string VendorAddrPostalCode { get; set; }

    }

    public class ExpenseBillDetailQB
    {
        [Key]
        public Guid LineId { get; set; }

        public Guid QuickBooksBillId { get; set; }

        public int? LineNum { get; set; }

        public string LineDescription { get; set; }

        public decimal? LineAmount { get; set; }

        public string CustomerRefName { get; set; }

        public string CustomerRefValue { get; set; }

        public string ClassRefName { get; set; }

        public string ClassRefValue { get; set; }

        public string AccountRefName { get; set; }

        public string AccountRefValue { get; set; }

        public string BillableStatus { get; set; }

        public string TaxCodeRefValue { get; set; }

    }
}
