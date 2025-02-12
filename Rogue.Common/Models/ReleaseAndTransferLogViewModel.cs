using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ReleaseAndTransferLogViewModel
    {
        //public int Id { get; set; }
        public DateTime LogDate { get; set; }
        public Nullable<DateTime> ReleaseTransferDate { get; set; }
        public string PoNumber { get; set; }
        public string CreatedByName { get; set; }
        public string GLCode { get; set; }
        public string ReleasedTransferredType { get; set; }
        public string HaulerName { get; set; }
        public string RecipientName { get; set; }
        public Guid id { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; } = string.Empty;
        public Nullable<Guid> BillingTypeId { get; set; }
        public string BillingType { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public string ProjectName { get; set; }
    }
    public class ReleaseAndTransferLogViewModelData
    {
        public List<ReleaseAndTransferLogViewModel> Data { get; set; }

        public int Total { get; set; }

    }
}
