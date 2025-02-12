using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoiceAttachement
    {
        [Key]
        public Guid Id { get; set; }

        public Nullable<Guid> PurchaseOrderInvoiceId { get; set; }

        public string BillComId { get; set; }

        public string DocumentId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<int> NumPages { get; set; }

        public string UniqueFileName { get; set; }


        public string BillComUploadedId { get; set; }

        public string BillComUploadedStatus { get; set; }
    }
}
