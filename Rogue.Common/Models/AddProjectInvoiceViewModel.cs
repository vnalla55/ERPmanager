using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AddProjectInvoiceViewModel
    {
        public decimal ProjectAmounts { get; set; }
        public Guid ProjectId { get; set; }
        public List<Guid> JobTicketId { get; set; }
        //public List<Guid> BidClassId { get; set; }
        //public List<Guid> BidItemId { get; set; }
        public bool IsRemainingTotal { get; set; }
        public decimal RemainingTotal { get; set; }
        public bool IsPercentageOfProject { get; set; }
        public decimal PercentageOfProject { get; set; }
        public bool IsCustomAmount { get; set; }
        public decimal CustomAmount { get; set; }
        public decimal PercetageAmount { get; set; }
    }

    public class AddInvoiceDetailRequestModel
    {
        public Guid ProjectId { get; set; }
        public List<Guid> JobTicketIds { get; set; } //Selected For Generate Invoice
        public decimal ProjectInvoiceAmount { get; set; }
    }
}
