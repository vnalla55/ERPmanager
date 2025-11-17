using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderBatchInvoices
    {
        [Key]
        public Guid BatchId { get; set; }

        public string BatchNo { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BatchAmount { get; set; }

        public long VendorId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int BatchStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<DateTime> BatchApprovalDate { get; set; }
    }
}
