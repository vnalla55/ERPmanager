using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class Hauler
    {
        [Key]
        public Guid Id { get; set; }

        public string HaulerName { get; set; }

        public Nullable<long> VendorId { get; set; }

        public Nullable<Guid> CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public Nullable<long> VendorCreatedBy { get; set; }
        public Nullable<long> VendorUpdatedBy { get; set; }

    }
}
