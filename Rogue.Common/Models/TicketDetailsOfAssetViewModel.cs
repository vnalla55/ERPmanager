using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class TicketDetailsOfAssetViewModel
    {
        public Guid AssignAssetId { get; set; }
        public Guid JobTicketId { get; set; }
        public DateTime ServiceDate { get; set; }
        public string JobTicketNo { get; set; }
        public string CustomerName { get; set; }
        public string LeaseLocationName { get; set; }
        public string AFENumber { get; set; }
        public string BillingTypeName { get; set; }
        public string JobClassType { get; set; }
        public string OrderedBy { get; set; }
        public string SupervisorName { get; set; }
        public decimal TicketTotal { get; set; }
    }

    public class TicketDetailsOfAssetViewModelData
    {
        public List<TicketDetailsOfAssetViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
