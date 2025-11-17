using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AFENumber
    {
        [Key]
        public Guid AFENumberId { get; set; }

        public string AFENumberOrAFEProperty { get; set; }
        public Guid? LeaseLocationId { get; set; }
        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }
        public Guid? JobClassTypeId { get; set; }
        public Guid? BillingTypeId { get; set; }
        public string LeaseLocationIds { get; set; }
        public string Note { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public string RejectReason { get; set; }
        public Nullable<bool> MinimumRequiredImages { get; set; }
        public Nullable<bool> EnableServiceItems { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
