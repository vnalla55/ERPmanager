using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class GenerateInvoice
    {
        [Required(ErrorMessage = "JobTicketId is required.")]
        public List<Guid> JobTicketId { get; set; }

        public Guid InvoiceId { get; set; }  //Single Invoice Have Single InvoiceId,Combine & generate Invoice Have Same Invoice Id 

        public int InvType { get; set; } 

        public GenerateInvoice()
        {
            JobTicketId = new List<Guid>();
        }
    }
}
