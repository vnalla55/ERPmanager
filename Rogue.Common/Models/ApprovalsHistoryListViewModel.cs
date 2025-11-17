using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ApprovalsHistoryListViewModel
    {
        public Guid Id { get; set; }
        public string ApprovalType { get; set; }
        public string UNo { get; set; }
        public string RedirectURL { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<DateTime> ActionTakenDate { get; set; }
        public string ApproverName { get; set; }
        public int ApprovedStatus { get; set; }
    }

    public class ApprovalsHistoryListViewModelData
    {
        public List<ApprovalsHistoryListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
