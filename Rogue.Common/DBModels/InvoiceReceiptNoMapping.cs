using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class InvoiceReceiptNoMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }

        public Guid POReceiveItemId { get; set; }
    }
}
