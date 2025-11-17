using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UserPayrollSetting
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Nullable<Guid> PayScheduleId { get; set; }

        ////public DateTime EffectiveDate { get; set; }

        ////public int StartWeekDay { get; set; }

        public int RegularPayType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RegularPayRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> SupplementalWagesPayRate { get; set; }

        public bool IsCommission { get; set; }

        public bool IsBonus { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> NoOfHoursWeek { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> NoOfHoursDay { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> SalaryPayRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> HourlyPayRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> DayRatePayRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> HourlyContractPayRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OTRate { get; set; }

    }
}
