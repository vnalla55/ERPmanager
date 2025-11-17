using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class WorkFlowApprovalRequestDetail
    {
        [Key]
        public long Id { get; set; }
        public int WorkFlowApprovalRequestId { get; set; }
        public int ApprovalCriteriaId { get; set; }
        public string ApprovalCriteriaValue { get; set; }
        public string ApprovalCriteriaValueOther { get; set; }        
        public int Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
