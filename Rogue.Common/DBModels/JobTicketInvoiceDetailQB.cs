using System;

namespace Rogue.Common.DBModels
{
    public class JobTicketInvoiceDetailQB
    {
        public Guid Id { get; set; }

        public Guid JobTicketInvoiceId { get; set; }

        public Guid? ItemId { get; set; }

        public string ItemName { get; set; }

        public DateTime? SeviceDate { get; set; }

        public Guid? JobTicketId { get; set; }

        public string TicketNo { get; set; }

        public Guid? UOMId { get; set; }

        public string UOMName { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public decimal? Total { get; set; }

        public decimal? Tax { get; set; }

        public string ItemDescription { get; set; }

        public bool? IsTaxApply { get; set; }

        public string SKU { get; set; }

        public Nullable<long> JobClassType { get; set; }

    }
}
