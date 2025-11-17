using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketInvoice
    {
        [Key]
        public Guid Id { get; set; }
        public long CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public string BillingAddress { get; set; }
        public Nullable<Guid> PaymentCycleId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string Description { get; set; }
        public string CustomerNote { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public int DiscountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }
        public int InvoiceFileType { get; set; }
        public string PrintFileName { get; set; }
        public string PrintWithTicketFileName { get; set; }
        public bool IsStandalone { get; set; }
        public string OrderBy { get; set; }
        public string Lease { get; set; }
        public string AFE { get; set; }
        public string Tag { get; set; }
        public Nullable<long> DepertmentId { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<Guid> SalesTaxId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesTaxAmount { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal SalesTaxPercentage { get; set; }
        public string QuickBookInvoiceId { get; set; }
        public string SyncToken { get; set; }
        public Nullable<bool> IsQuickBookInvoice { get; set; }
        public string DocNumber { get; set; }
        public Nullable<Decimal> Balance { get; set; }
        public int ApprovedStatus { get; set; }
        public Nullable<int> PaymentStatus { get; set; }

        public Nullable<bool> IsEmailed { get; set; }

        public Nullable<DateTime> EmailSendDate { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public Nullable<DateTime> EnteredInOT { get; set; }
        public Nullable<DateTime> EnteredInOI { get; set; }
        public Nullable<DateTime> EmailedToCustomer { get; set; }
        public Nullable<DateTime> ApprovedInOI { get; set; }
        public Nullable<DateTime> ApprovedInOT { get; set; }
        public Nullable<DateTime> EmailedToAP { get; set; }
        public string OrderByLableText { get; set; }
        public string LeaseLableText { get; set; }
        public string AFELableText { get; set; }
        public string DepartmentValue { get; set; }
        public string DepartmentName { get; set; }
        public string BillAddrId { get; set; }
        public string ShipAddrId { get; set; }
        public string SalesTermValue { get; set; }
        public string SalesTermName { get; set; }
        public string TaxRateRefValue { get; set; }
        public Nullable<decimal> TaxRateRefAmount { get; set; }
        public Nullable<decimal> TaxRateRefPercent { get; set; }
        public string CurrencyRefValue { get; set; }
        public string CurrencyRefName { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }
        public string JobTicketNos { get; set; }
        public Nullable<bool> Factored { get; set; }
        public Nullable<Guid> JobClassTypeId { get; set; }
        public Nullable<int> QuickBookStatus { get; set; }
        public Nullable<bool> IsCustomerSigned { get; set; }
        public Nullable<DateTime> CustomerSignedDate { get; set; }
        public string AzureEmailMessageId { get; set; }
    }
}
