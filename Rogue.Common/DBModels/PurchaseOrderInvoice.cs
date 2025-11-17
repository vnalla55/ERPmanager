using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoice
    {
        [Key]
        public Guid InvoiceId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InvoiceAmount { get; set; }

        public long VendorId { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string FileName { get; set; }

        public string DisplayName { get; set; }

        public bool IsBatchCreated { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<DateTime> ServiceDate { get; set; }

        public string Description { get; set; }

    }
}

