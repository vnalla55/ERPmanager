using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ApproveRejectViewModel
    {
        public Guid Id { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        public int NewId { get; set; }
        public long IdLong { get; set; }
        public List<long> IdsLong { get; set; }
        public List<Guid> IdSList { get; set; }
    }

    public class ApproveRejectProjectViewModel
    {
        public Guid Id { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        public int NewId { get; set; }
        public int ProjectInvoiceType { get; set; }
        public List<Guid> IdSList { get; set; }
        public long IdLong { get; set; }
        public List<long> IdsLong { get; set; }

    }
}
