using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketInvoiceDetail
    {
        public Guid Id { get; set; }
        public Guid JobTicketInvoiceId { get; set; }
        public Guid ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public Nullable<DateTime> SeviceDate { get; set; }
        public Nullable<Guid> JobTicketId { get; set; }
        public string TicketNo { get; set; }
        public Nullable<Guid> UOMId { get; set; }
        public string UOMName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Tax { get; set; }
        public bool IsTaxApply { get; set; }
        public string SKU { get; set; }
        public string JobClassType { get; set; }
        public Nullable<long> JobClassTypeId { get; set; }
        public string TaxCodeRef { get; set; }
        public string TaxCodeRefName { get; set; }
        public string ItemAccountValue { get; set; }
        public string ItemAccountName { get; set; }
        public Nullable<long> LineNum { get; set; }
        public Nullable<Guid> ParentItemId { get; set; }
        public Nullable<int> DetailType { get; set; }
        public bool IsBundleItem { get; set; }
    }
}
