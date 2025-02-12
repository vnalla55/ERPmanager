using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderInvoiceJobTicketMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid ChangeOrderInvoiceId { get; set; }
    }
}
