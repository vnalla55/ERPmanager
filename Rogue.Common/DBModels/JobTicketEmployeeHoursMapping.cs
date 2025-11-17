using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketEmployeeHoursMapping
    {
        [Key]
        public Guid Id { get; set; }
        public Nullable<Guid> JobTicketId { get; set; }
        public Guid EmployeeId { get; set; }
        public long ClockInClockOutId { get; set; }
        public Nullable<Guid> PayScheduleDetailId { get; set; }
        public Nullable<Guid> MainEmployeeHoursMapping { get; set; }
        public Nullable<long> JobTicketEmployeeDetailId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        public bool IsOverTime { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModuleCreateDate { get; set; }
    }
}
