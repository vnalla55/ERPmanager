using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ApprovalsRequestsListViewModel
    {
        public Guid Id { get; set; }
        public string ApprovalType { get; set; }
        public string UNo { get; set; }
        public string RedirectURL { get; set; }
        public DateTime CreatedDate { get; set; }
        public string RequestBy { get; set; }
    }

    public class ApprovalsRequestsListViewModelData
    {
        public List<ApprovalsRequestsListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
