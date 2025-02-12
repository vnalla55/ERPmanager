using System;

namespace Rogue.Common.Models
{
    public class PurchaseOrderTaxDetailRequest
    {
        public Guid TaxId { get; set; }

        public decimal TaxValue { get; set; }
        public string TaxName { get; set; }

        public bool IsUsed { get; set; }
    }
}
