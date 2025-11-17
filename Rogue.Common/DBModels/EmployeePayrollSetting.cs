using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeePayrollSetting
    {
        [Key]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public int RegularPayType { get; set; }

        public decimal RegularPayRate { get; set; }

        public decimal? SupplementalWagesPayRate { get; set; }

        public bool IsCommission { get; set; }

        public bool IsBonus { get; set; }

        public decimal? NoOfHoursWeek { get; set; }

        public decimal? NoOfHoursDay { get; set; }

        public decimal? SalaryPayRate { get; set; }

        public decimal? HourlyPayRate { get; set; }

        public decimal? DayRatePayRate { get; set; }

        public decimal? HourlyContractPayRate { get; set; }

        public Guid? PayScheduleId { get; set; }

        public decimal OTRate { get; set; }

    }

}
