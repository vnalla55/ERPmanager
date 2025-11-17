using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class WorkFlowApprovalCriteria
    {
        [Key]
        public int Id { get; set; }
        public int ApprovalTypeId{ get; set; }
        public string CriteriaName{ get; set; }
        public string CriteriaColumnName { get; set; }
        public bool IsRangeCriteria { get; set; }
        public int Status { get; set; }
        public Nullable<Guid> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
