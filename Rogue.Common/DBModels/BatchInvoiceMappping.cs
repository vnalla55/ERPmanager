using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BatchInvoiceMappping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid BatchId { get; set; }

        public Guid InvoiceId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public long VendorId { get; set; }

    }
}
