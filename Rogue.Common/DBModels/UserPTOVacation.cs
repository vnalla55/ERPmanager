using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UserPTOVacation
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public int PayType { get; set; }

        public bool IsPTOPay { get; set; }

        public bool IsVacationPay { get; set; }

        public bool IsSickLeavePay { get; set; }

        public Nullable<int> PayRuleId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> MaxAllowedHrs { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> CurrentBalance { get; set; }

    }
}
