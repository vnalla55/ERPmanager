using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoiceHistory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }

        public DateTime EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }
}
