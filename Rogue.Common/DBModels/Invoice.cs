using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class Invoice
    {
        [Key]
        public Guid InvoiceId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public Nullable<DateTime> OpenTicketDate { get; set; }

        public Nullable<DateTime> OpenInvoiceDate { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string Terms { get; set; }

        public long CustomerId { get; set; }

        public int PaidStatus { get; set; }

        public Nullable<DateTime> PaymentDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountDueTotal { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
