using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeePTOVacation
    {
        [Key]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public bool IsPTOPay { get; set; }

        public bool IsVacationPay { get; set; }

        public int? PayRuleId { get; set; }

        public decimal? Hours { get; set; }

        public decimal? MaxAllowedHrs { get; set; }

        public decimal? CurrentBalance { get; set; }

        public bool IsSickLeavePay { get; set; }

        public int PayType { get; set; }

    }
}
