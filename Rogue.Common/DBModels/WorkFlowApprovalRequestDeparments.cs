using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class WorkFlowApprovalRequestDeparments
    {
        [Key]
        public long Id { get; set; }
        public int WorkFlowReqId { get; set; }
        public int ApprovalCriteriaId { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
