using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PayScheduleViewModel
    {
        public Guid PayScheduleId { get; set; }
        public string PayScheduleName { get; set; }
        public int PayFrequency { get; set; }
        public string PayFrequencyName { get; set; }
        public DateTime BeginningNextPayPeriodDate { get; set; }
        public Nullable<DateTime> PayrollEndDate { get; set; }
        public Nullable<DateTime> NextPaydayDate { get; set; }
        public bool IsDefaultPaySchedule { get; set; }
        public string Default { get; set; }
        public int EmployeeAssigned { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int Status { get; set; }
        public List<EnumModel> FrequencyTypes { get; set; }

        public Nullable<DateTime> CurrentPayScheduleStartDate { get; set; }
        public Nullable<DateTime> CurrentPayScheduleEndDate { get; set; }
        public Nullable<DateTime> CurrentPaySchedulePaydayDate { get; set; }
        public PayScheduleViewModel()
        {
            FrequencyTypes = new List<EnumModel>();
        }
    }
    public class PayScheduleViewModelData
    {
        public List<PayScheduleViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
