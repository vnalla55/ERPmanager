using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Rogue.Common.Models
{
    public class StatusByProjectViewModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal OriginalProjectTotal { get; set; }
        public int NoOfChangeOrders { get; set; }
        public decimal ApprovedChangeOrderTotal { get; set; }
        public decimal RevisedProjectTotal { get; set; }
    }

    public class StatusByProjectViewModelData
    {
        public List<StatusByProjectViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
