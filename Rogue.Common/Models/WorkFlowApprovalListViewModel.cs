using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class WorkFlowApprovalListViewModel
    {
        public int Id { get; set; }
        public string ApprovalType { get; set; }
        public int HierarchyLevel { get; set; }
        public string Criteria { get; set; }
        public string ApproverName { get; set; }
        public string AlternateApproverName { get; set; }
    }

    public class WorkFlowApprovalListViewModelData
    {
        public List<WorkFlowApprovalListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
