using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class JobTicketInvoiceDocuments
    {
        [Key]
        public long DocumentId { get; set; }

        public Guid? InvoiceId { get; set; }

        public string FileName { get; set; }
        public string OriginalFileName { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set;}
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<bool> IsAttachToEmail { get; set; }
        public Nullable<bool> IsCustomerSigned { get; set; }

    }
}
