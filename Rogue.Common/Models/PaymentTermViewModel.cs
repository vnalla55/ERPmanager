using System;

namespace Rogue.Common.Models
{
    public class PaymentTermViewModel
    {
        public Guid PaymentCycleId { get; set; }

        public long VendorId { get; set; }

        public string PaymentTermName { get; set; } //Payment Cycle

    }
}
