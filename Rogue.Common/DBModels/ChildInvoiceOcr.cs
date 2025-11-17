using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChildInvoiceOcr
    {
        public Guid Id { get; set; }
        public Guid MainInvoiceOcrId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Left { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Top { get; set; }
    }
}
