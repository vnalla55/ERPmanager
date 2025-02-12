using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ProjectInvoiceJobTicketMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid ProjectInvoiceId { get; set; }
    }
}
