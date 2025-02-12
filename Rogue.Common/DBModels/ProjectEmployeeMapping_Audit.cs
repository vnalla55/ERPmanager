using System;

namespace Rogue.Common.DBModels
{
    public class ProjectEmployeeMapping_Audit
    {
        public Guid AuditId { get; set; }

        public Guid MappingId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid EmployeeId { get; set; }

        public bool IsUsed { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Flag { get; set; }
    }
}
