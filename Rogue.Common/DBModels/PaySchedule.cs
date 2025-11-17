using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PaySchedule
    {
        [Key]
        public Guid PayScheduleId { get; set; }
        public string PayScheduleName { get; set; }
        public int PayFrequency { get; set; }
        public DateTime BeginningNextPayPeriodDate { get; set; }
        public Nullable<DateTime> PayrollEndDate { get; set; }
        public Nullable<DateTime> NextPaydayDate { get; set; }
        public Nullable<DateTime> CurrentPayScheduleStartDate { get; set; }
        public Nullable<DateTime> CurrentPayScheduleEndDate { get; set; }
        public bool IsDefaultPaySchedule { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }

    }
}
