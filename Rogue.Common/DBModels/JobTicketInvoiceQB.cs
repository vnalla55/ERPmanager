using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketInvoiceQB
    {
        [Key]
        public Guid Id { get; set; }

        public long? CustomerId { get; set; }

        public string CustomerEmail { get; set; }

        public string BillingAddress { get; set; }

        public Guid? PaymentCycleId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string Description { get; set; }

        public decimal? SubTotal { get; set; }

        public decimal? TaxTotal { get; set; }

        public decimal? Total { get; set; }

        public decimal? GrandTotal { get; set; }

        public int? DiscountType { get; set; }

        public decimal? Discount { get; set; }

        public int? InvoiceFileType { get; set; }

        public string PrintFileName { get; set; }

        public string PrintWithTicketFileName { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public bool? IsStandalone { get; set; }

        public Guid? SalesTaxId { get; set; }

        public decimal SalesTaxAmount { get; set; }

        public decimal? SalesTaxPercentage { get; set; }

        public string QuickBookInvoiceId { get; set; }

        public string OrderedBy { get; set; }

        public string Lease { get; set; }

        public string AFE_LOE_PO { get; set; }

        public DateTime? EnteredInOT { get; set; }

        public DateTime? EnteredInOI { get; set; }

        public DateTime? EmailedToCustomer { get; set; }

        public DateTime? ApprovedInOI { get; set; }

        public DateTime? ApprovedInOT { get; set; }

        public DateTime? EmailedTOAP { get; set; }

        public string FTNo { get; set; }

        public int? Factored { get; set; }

        public Guid? BilllingClass { get; set; }

        public Guid? Location { get; set; }

        public string Tags { get; set; }

    }
}
