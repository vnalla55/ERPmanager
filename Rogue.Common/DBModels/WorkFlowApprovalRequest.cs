using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class WorkFlowApprovalRequest
    {
        [Key]
        public int Id { get; set; }
        public int ApprovalTypeId { get; set; }
        public int HierarchyLevel { get; set; }
        public Guid Approver1 { get; set; }
        public Guid AlternateApprover1 { get; set; }
        public Nullable<Guid> Approver2 { get; set; }
        public Nullable<Guid> AlternateApprover2 { get; set; }
        public Nullable<Guid> Approver3 { get; set; }
        public Nullable<Guid> AlternateApprover3 { get; set; }
        public bool IsSendAlertAlternateApprover { get; set; }
        public bool IsApproversApproveOwntransactions { get; set; }
        public Nullable<int> MainBranchId { get; set; }
        public int Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
