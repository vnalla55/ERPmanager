using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseInvoiceItemDetailQty
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public Guid ItemCodeId { get; set; }

        public Guid InvoiceId { get; set; }

        public Nullable<DateTime> ServiceStartDate { get; set; }

        public Nullable<DateTime> ServiceEndDate { get; set; }

        public Guid ReceivedBy { get; set; }
        public DateTime ReceivedDate { get; set; }
    }
}
