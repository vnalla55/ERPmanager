
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ProjectInvoice
    {
        [Key]
        public Guid Id { get; set; }
        public long CustomerId { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public string CustomerEmail { get; set; }
        public Guid TermId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public string BillingAddress { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Tax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }


        public int DiscountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProjectRemainingAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProjectAmount { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime>  UpdatedDate { get; set; }
        public string PrintWithTicketFileName { get; set; }


    }
}
