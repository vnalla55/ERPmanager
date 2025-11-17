using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BidTicketsBilledOutViewModel
    {
        public Guid ProjectId { get; set; }
        public Guid ChangeOrderId { get; set; }
        public Guid JobTicketId { get; set; }
        public string JobTicketNo { get; set; }
        public DateTime ServiceDate { get; set; }
        public string ProjectName { get; set; }
        public string CustomerName { get; set; }
        public string Supervisor { get; set; }
        public string OrderBy { get; set; }
        public string LeaseLocationName { get; set; }
        public string AFENumber { get; set; }
        public string BillingTypeName { get; set; }
        public string BidClassName { get; set; }
        public string BidItemName { get; set; }
        public string JobClassTypeName { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceTotal { get; set; }
        public decimal ProjectTotal { get; set; }
        public string ChangeOrderName { get; set; }

        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }
        public Guid ProjectInvoiceId { get; set; }
        public string PrintWithTicketFileName { get; set; }
    }

    public class BidTicketsBilledOutViewModellData
    {
        public List<BidTicketsBilledOutViewModel> Data { get; set; }
        public int Total { get; set; }
        public decimal ProjectTotal { get; set; }
        public decimal InvoiceTotal { get; set; }
    }

    public class BidTicketsBilledOutAmount
    {
        public decimal ProjectTotal { get; set; }
        public decimal InvoiceTotal { get; set; }
        public string InvoiceType { get; set; }
    }
}
