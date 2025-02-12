using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderReleaseTransferLogHistory
    {
        [Key]
        public Guid LogId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Nullable<DateTime> ReleaseTransferDate { get; set; }
        public DateTime LogDate { get; set; }
        public Guid LogBy { get; set; }
        public Nullable<Guid> GLCodeId { get; set; }
        public string ReleasedTransferredType { get; set; }
        public Nullable<Guid> HaulerId { get; set; }
        public Nullable<Guid> RecipientId { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public Nullable<Guid> BillingTypeId { get; set; }
    }
}
