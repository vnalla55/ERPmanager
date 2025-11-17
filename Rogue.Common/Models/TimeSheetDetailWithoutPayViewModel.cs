using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class TimeSheetDetailWithoutPayViewModel
    {
        public Guid PayScheduleDetailId { get; set; }
        public Guid PayScheduleId { get; set; }
        public string EmployeeName { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeePayRollType { get; set; }
        public decimal RegularBilliableHours { get; set; }
        public decimal RegularUnBilliableHours { get; set; }
        public decimal TotalRegularHours { get; set; }
        public decimal OvertimeBilliableHours { get; set; }
        public decimal OvertimeUnBilliableHours { get; set; }
        public decimal TotalOvertimeHours { get; set; }
        public decimal PTOHours { get; set; }
        public decimal TotalHours { get; set; }
    }

    public class TimeSheetDetailWithoutPayViewModelData
    {
        public List<TimeSheetDetailWithoutPayViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
