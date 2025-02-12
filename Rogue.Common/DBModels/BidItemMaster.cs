using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BidItemMaster
    {
        [Key]
        public Guid BidItemId { get; set; }

        public Guid BidClassId { get; set; }

        public string BidItemNo { get; set; }

        public string BidItemName { get; set; }

        public string Note { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }

    }
}
