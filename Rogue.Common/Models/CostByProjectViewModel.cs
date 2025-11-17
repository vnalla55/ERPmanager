using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class CostByProjectViewModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal CurrentTotalProjectCost { get; set; }
        public decimal Payrollcost { get; set; }
        public decimal BillInvoiceCost { get; set; }
        public decimal CurrentProjectCost { get; set; }
        public decimal OpenPOCost { get; set; }
        public decimal RemainingCost { get; set; }
        public decimal RemainingCostPercentage { get; set; }
    }

    public class CostByProjectViewModelData
    {
        public List<CostByProjectViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
