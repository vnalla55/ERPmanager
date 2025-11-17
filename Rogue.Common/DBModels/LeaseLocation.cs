using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class LeaseLocation
    {
        [Key]
        public Guid LeaseLocationId { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }

        public string LeaseLocationName { get; set; }

        public string AFENumber { get; set; }

        public string Address { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }

        public string Note { get; set; }

        public string ApprovedBy { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
