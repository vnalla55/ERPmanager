using System;

namespace Rogue.Common.Models
{
    public class ProjectQuoteUOMTypeModel
    {
        public decimal UnitPrice { get; set; }
        public string UOMType { get; set; }
    }

    public class PurchaseOrderInvoiceItemDetail
    {
        public decimal ItemTax { get; set; }
        public string ItemCodeName { get; set; }
        public Guid GlCodeId { get; set; }
    }
}
