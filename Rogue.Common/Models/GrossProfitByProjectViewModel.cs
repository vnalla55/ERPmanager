using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Rogue.Common.Models
{
    public class GrossProfitByProjectViewModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal CurrentProjectTotal { get; set; }
        public decimal CurrentTotalProjectCost { get; set; }
        public decimal CurrentGrossProfit { get; set; }
        public decimal CurrentGrossProfitPercentage { get; set; }
    }

    public class GrossProfitByProjectViewModelData
    {
        public List<GrossProfitByProjectViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
