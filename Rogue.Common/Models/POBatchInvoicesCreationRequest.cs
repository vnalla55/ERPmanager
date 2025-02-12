using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class POBatchInvoicesCreationRequest
    {
        [Required(ErrorMessage = "InvoiceId is required.")]
        public List<Guid> InvoiceIds { get; set; }

        public POBatchInvoicesCreationRequest()
        {
            InvoiceIds = new List<Guid>();
        }

    }
}
