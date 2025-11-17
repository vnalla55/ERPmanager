using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ProcessBill
    {
        [Key]
        public Guid ProcessBillId { get; set; }
        public long BillNo { get; set; }
        public string VendorName { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<DateTime> InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string PoNo { get; set; }
        public decimal Total { get; set; }
        public string ImageName { get; set; }
        public string OriginalFileName { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public Nullable<DateTime> InboxReceivedDate { get; set; }
        public string AzureEmailMessageId { get; set; }
    }
}
