using System;

namespace Rogue.Common.DBModels
{
    public class ProjectSupervisorMapping_Audit
    {
        public Guid AuditId { get; set; }

        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public Guid SupervisorId { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string Flag { get; set; }
    }
}
