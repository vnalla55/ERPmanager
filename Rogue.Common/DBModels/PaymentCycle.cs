using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PaymentCycle
    {
        [Key]
        public Guid PaymentCycleId { get; set; }

        public string PaymentCycleName { get; set; }

        public long VendorId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
