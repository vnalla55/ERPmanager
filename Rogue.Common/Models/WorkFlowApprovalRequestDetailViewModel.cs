using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class WorkFlowApprovalRequestDetailViewModel :BaseViewModel
    {
        public long Id { get; set; }
        public int WorkFlowApprovalRequestId { get; set; }
        public int ApprovalCriteriaId { get; set; }
        public string ApprovalCriteriaValue { get; set; }
        public string ApprovalCriteriaValueOther { get; set; }
    }
}
