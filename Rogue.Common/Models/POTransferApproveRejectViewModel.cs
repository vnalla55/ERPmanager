using System;

namespace Rogue.Common.Models
{
    public class POTransferApproveRejectViewModel
    {
        public Guid Id { get; set; }

        public Nullable<int> ApprovedStatus { get; set; }

        public string RejectReason { get; set; }
    }
}
