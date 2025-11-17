using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class InvoiceDetail
    {
        [Key]
        public Guid InvoiceDetailId { get; set; }

        public Guid InvoiceId { get; set; }

        public string Item { get; set; }

        public string Description { get; set; }

        public Nullable<DateTime> ServiceDate { get; set; }

        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public Nullable<Guid> JobTicketId { get; set; }

    }
}
