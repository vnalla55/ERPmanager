using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class POInvoicePaymentInfo
    {
        [Key]
        public Guid PaymentInfoId { get; set; }
        public Nullable<Guid> PurchaseOrderId { get; set; }
        public Guid InvoiceDetailId { get; set; }
        public DateTime PaymentDate { get; set; }
        public Nullable<Guid> PaymentMethodId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> Amount { get; set; }

        public string ConfirmationNo { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string ReferenceNumber { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public string RejectReason { get; set; }
        public int Status { get; set; }

        public Nullable<Guid> GLCodeId { get; set; }

        #region  Bill Com Fields

        public string BillComBillId { get; set; }
        public string BillComPaymentId { get; set; }
        public string BillComDescription { get; set; }
        public string BillComPaymentStatus { get; set; }
        public string BillComPaymentType { get; set; }
        public string BillComSentPayId { get; set; }
        public Nullable<bool> BillComToPrintCheck { get; set; }
        public Nullable<bool> BillComAllowExport { get; set; } 

        #endregion

    }
}
