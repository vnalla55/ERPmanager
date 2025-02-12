using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ClockInClockOutViewModel
    {
        public long Id { get; set; }
        public DateTime JobDate { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Guid SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string BreakStartTime { get; set; }
        public string BreakEndTime { get; set; }
        public string Description { get; set; }
        public string TotalHours { get; set; }
        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    return CommonString.Draft;
                else
                    return "";
            }
        }
        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
    }

    public class ClockInClockOutViewData
    {
        public List<ClockInClockOutViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
