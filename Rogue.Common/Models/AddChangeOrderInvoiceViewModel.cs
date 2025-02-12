using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AddChangeOrderInvoiceViewModel
    {
        public Guid ChangeOrderId { get; set; }
        public List<Guid> JobTicketId { get; set; }
        public bool IsRemainingTotal { get; set; }
        public decimal RemainingTotal { get; set; }
        public bool IsPercentageOfChangeOrder { get; set; }
        public decimal PercentageOfChangeOrder { get; set; }
        public decimal PercetageAmount { get; set; }
        public bool IsCustomAmount { get; set; }
        public decimal CustomAmount { get; set; }
        public decimal ChangeOrderAmounts { get; set; }
    }

    public class AddChangeOrderInvoiceDetailRequestModel
    {
        public Guid ChangeOrderId { get; set; }
        public List<Guid> JobTicketIds { get; set; } //Selected For Generate Invoice
        public decimal ChangeOrderIdInvoiceAmount { get; set; }
    }
}
