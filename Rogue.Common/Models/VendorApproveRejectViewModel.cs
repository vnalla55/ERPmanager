using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorApproveRejectViewModel
    {
        public long Id { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }
        public List<long> IdsLst { get; set; }
    }
}
