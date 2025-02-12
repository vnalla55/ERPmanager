using System;

namespace Rogue.Common.Models
{
    public class InvoiceDetailViewModel
    {
        public Guid InvoiceDetailId { get; set; }

        public Guid InvoiceId { get; set; }

        public string Item { get; set; }

        public string Description { get; set; }

        public Nullable<DateTime> ServiceDate { get; set; }

        public int Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}
