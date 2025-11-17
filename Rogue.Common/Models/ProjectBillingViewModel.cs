using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectBillingViewModel
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; }
        public decimal ProjectTotal { get; set; }
        public decimal ProjectCost { get; set; }
        public decimal Profitmargin { get; set; }
        public decimal CurrentProjectTotal { get; set; }
        public decimal CurrentProjectCost { get; set; }
        public decimal CurrentProfitMargin { get; set; }
        public decimal RemainingTotal { get; set; }
        public decimal RemainingCost { get; set; }
        public int Tickets { get; set; }
        public decimal TotalBilledOut { get; set; }
        public decimal RemainingBillOut { get; set; }

    }
    public class ProjectBillingViewModellData
    {
        public List<ProjectBillingViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class TicketListVideModel
    {
        public Guid JobTicketId { get; set; }
        public string JobTicketNumber { get; set; }
    }
}
