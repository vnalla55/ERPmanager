using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PerDiemRequest
    {
        [Key]
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public Guid PerDiemSettingId { get; set; }
        public string Billable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PayDiemRate { get; set; }

        public long CustomerId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BillableRate { get; set; }

        public Guid UOMId { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public Nullable<DateTime> Updateddate { get; set; }
        public Nullable<Guid> Updatedby { get; set; }
        public Nullable<DateTime> ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string RejectReason { get; set; }
        public int Status { get; set; }
        public bool IsUsed { get; set; }
    }
}
