using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class AccountTypeMasterQB
    {
        [Key]
        public Guid AccountId { get; set; }

        public string Name { get; set; }

        public bool SubAccount { get; set; }

        public string ParentRefValue { get; set; }
        public string ParentRefName { get; set; }

        public string Description { get; set; }

        public string FullyQualifiedName { get; set; }

        public bool Active { get; set; }

        public string Classification { get; set; }

        public string AccountType { get; set; }

        public string AccountSubType { get; set; }

        public string AcctNum { get; set; }

        public decimal? CurrentBalance { get; set; }

        public decimal? CurrentBalanceWithSubAccounts { get; set; }

        public string CurrencyRefValue { get; set; }

        public string CurrencyRefName { get; set; }

        public string Domain { get; set; }

        public bool? Sparse { get; set; }

        public string QuickBooksId { get; set; }

        public string SyncToken { get; set; }

        public DateTime? CreateTime { get; set; }

        public DateTime? LastUpdatedTime { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? Status { get; set; }

    }
}
