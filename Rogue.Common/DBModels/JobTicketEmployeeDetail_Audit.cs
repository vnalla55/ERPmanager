using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketEmployeeDetail_Audit
    {
        public Guid AuditId { get; set; }

        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid EmployeeId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Hours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Note { get; set; }

        public string EmployeeTitleName { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }

        public Nullable<Guid> RefId { get; set; }

        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxAmount { get; set; }

        public Nullable<TimeSpan> Starttime { get; set; }

        public Nullable<TimeSpan> Endtime { get; set; }

        public Nullable<Guid> EmployeeItemId { get; set; }

        public Nullable<Guid> PerDiemRequestId { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Flag { get; set; }

        public Nullable<Guid> MileageRequestId { get; set; }

        public bool IsOverTime { get; set; }

    }
}
