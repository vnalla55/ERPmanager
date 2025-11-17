using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UserCommissionAndBonus
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public int Flag { get; set; }

        public int PayType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PayRate { get; set; }

        public int PayRuleType { get; set; }

        public bool IsSelectItem { get; set; }

        public string ItemIds { get; set; }

        public bool Option1IsCustomerOrAll { get; set; }

        public string Option1CustomerIds { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Option1ProfitMarginPer { get; set; }

        public bool Option2IsInvoiceBilledOutOn { get; set; }

        public bool Option2IsPOorAsset { get; set; }

        public int Option2POorAsset { get; set; }

        public bool Option2IsCustomerOrAll { get; set; }

        public string Option2CustomerIds { get; set; }

        public bool Option3IsCustomerRepresentative { get; set; }

        public string Option3CustomerRepresentativeIds { get; set; }

        public bool Option3IsInvoiceBilledOutOn { get; set; }

        public bool Option4IsNotToExceed { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Option4Rate { get; set; }

        public Nullable<int> Option4CommissionFrequencyId { get; set; }

        public Nullable<int> Option4PayFrequencyId { get; set; }

        public bool Option4IsCustomerRepresentative { get; set; }

        public string Option4CustomerRepresentativeIds { get; set; }

        public bool Option5IsNotToExceed { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Option5Rate { get; set; }

        public Nullable<int> Option5CommissionFrequencyId { get; set; }

        public Nullable<int> Option5PayFrequencyId { get; set; }
    }
}
