using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeeClockInClockOut
    {
        [Key]
        public long Id { get; set; }
        public DateTime JobDate { get; set; }
        public Guid EmployeeId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public Nullable<TimeSpan> BreakStartTime { get; set; }
        public Nullable<TimeSpan> BreakEndTime { get; set; }
        public string Description { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedDate { get; set; }
        public int ApprovedStatus { get; set; }
        public string RejectReason { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<long> ParentId { get; set; }
        public int Status { get; set; }
    }
}
