using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class WorkFlowApprovalExemptedUsers
    {
        [Key]
        public int Id { get; set; }
        public int WorkFlowApprovalRequestId { get; set; }
        public Guid ApproverUserId{ get; set; }
        public int Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
