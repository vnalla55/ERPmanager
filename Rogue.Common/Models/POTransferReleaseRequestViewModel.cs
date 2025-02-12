using System;

namespace Rogue.Common.Models
{
    public class POTransferReleaseRequestViewModel : BaseViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public Nullable<Guid> TransferToEmpId { get; set; }
        public Nullable<DateTime> ReleaseTransferDate { get; set; }
        public string Type { get; set; }
        public string GLCode { get; set; }
        public Nullable<Guid> HaulerId { get; set; }

    }
}
