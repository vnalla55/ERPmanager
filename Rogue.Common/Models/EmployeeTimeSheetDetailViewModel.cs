using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeTimeSheetDetailViewModel
    {
        public DateTime Date { get; set; }
        public string JTicketID { get; set; }
        public string JTicketNo { get; set; }
        public string TimeType { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public decimal Hours { get; set; }
        public decimal TotalHours { get; set; }
        public decimal TotalOTHours { get; set; }
        public string Description { get; set; }
        public decimal PerDiemRate { get; set; }
        public Nullable<long> ClockInClockOutId { get; set; }
        public Nullable<long> ParentId { get; set; }
        public Nullable<long> ChildId { get; set; }
        public Nullable<Guid> JobTicketParentId { get; set; }
        public Nullable<Guid> JobTicketChildId { get; set; }
        public decimal Miles { get; set; }
        public decimal RatePerMile { get; set; }
        public bool IsOverTime { get; set; }
    }

    public class EmpTimesheetList
    {
        public int PayFreqType { get; set; }
        public string ScheduleDate { get; set; }
        //public List<EmployeeTimeSheetDetailViewModel> Data { get; set; }
        public List<EmployeeTimeSheetDetailViewModel> WeekOne { get; set; }
        public List<EmployeeTimeSheetDetailViewModel> WeekTwo { get; set; }
    }

    public class PayScheduleData
    {
        public string PayscheduleName { get; set; }
        public int PayFreqType { get; set; }
        public DateTime PayStartDate { get; set; }
        public DateTime PayEndDate { get; set; }
    }
}
