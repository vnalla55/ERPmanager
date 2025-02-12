using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class LeaseTransferAsset
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public DateTime LeaseBeginsDate { get; set; }

        public DateTime LeaseEndDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> CustomerRepresentativeId { get; set; }

        public Nullable<Guid> CustomerLocationId { get; set; }

        public Guid SupervisorId { get; set; }

        public string Notes { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
