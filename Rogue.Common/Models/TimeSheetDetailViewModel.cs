using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class TimeSheetDetailViewModel
    {
        public Guid PayScheduleDetailId { get; set; }
        public Guid PayScheduleId { get; set; }
        public string EmployeeName { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeePayRollType { get; set; }
        public decimal RegularBilliableHours { get; set; }
        public decimal RegularUnBilliableHours { get; set; }
        public decimal TotalRegularHours { get; set; }
        public decimal RegularRate { get; set; }
        public decimal RegularPay { get; set; }
        public decimal OvertimeBilliableHours { get; set; }
        public decimal OvertimeUnBilliableHours { get; set; }
        public decimal TotalOvertimeHours { get; set; }
        public decimal OvertimeRate { get; set; }
        public decimal OvertimePay { get; set; }
        public decimal PTOHours { get; set; }
        public decimal PTOPay { get; set; }
        public decimal TotalHours { get; set; }
        public decimal TotalPay { get; set; }
        public decimal PerDiemTotal { get; set; }
        public decimal MileageTotal { get; set; }

    }

    public class TimeSheetDetailViewModelData
    {
        public List<TimeSheetDetailViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
