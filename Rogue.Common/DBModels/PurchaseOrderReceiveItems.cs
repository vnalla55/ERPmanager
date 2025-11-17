using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderReceiveItems
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string ReceiptNo { get; set; }

        public string InvoiceNo { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public DateTime ReceiveDate { get; set; }

        public string FileName { get; set; }

        public string DisplayName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
