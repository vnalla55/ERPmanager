using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ReceivePayment
    {
        public Guid ReceivePaymentId { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }
        public Nullable<Guid> DepositAccountId { get; set; }

        public DateTime PaymentDate { get; set; }

        public string AFENumberOrRefNo { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string ConfirmationNo { get; set; }
        public string QuickInvoicePaymentId { get; set; }
        public string SyncToken { get; set; }
        public string QuickBookPaymentMethodId { get; set; }
        public string CustomerRef { get; set; }
        public string DepositAccountRef { get; set; }
        public string Note { get; set; }

    }
}
