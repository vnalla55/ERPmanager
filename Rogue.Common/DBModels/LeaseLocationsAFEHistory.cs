using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class LeaseLocationsAFEHistory
    {
        [Key]
        public long Id { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }

        public string AFENumber { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }

        public Nullable<DateTime> StartingDate { get; set; }

        public Nullable<DateTime> EndingDate { get; set; }

        public Nullable<Guid> SubmittedById { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalBilledout { get; set; }

        public Nullable<Guid> JobTicketId { get; set; }
    }
}
