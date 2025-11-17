using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class TimeOffRequest
    {
        [Key]
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int ReasonId { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalHours { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int Status { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Duration { get; set; }

    }
}
