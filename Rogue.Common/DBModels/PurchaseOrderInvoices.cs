using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoices
    {
        [Key]
        public Guid InvoiceId { get; set; }
        public long VendorId { get; set; }
        public Nullable<Guid> PurchaseOrderId { get; set; }
        public string VendorName { get; set; }
        public Guid PaymentCycleId { get; set; }
        public string PurchaseOrderNo { get; set; }
        public string BillingAddress { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        public Nullable<Guid> SalesTaxId { get; set; }
        public Nullable<Guid> ReceiptId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal SalesTaxPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesTaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public int DiscountType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public string FileName { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public string  BillNo { get; set; }
        public string BillDescription { get; set; }
        public Nullable<bool> IsUseThisExpenseDescription { get; set; }
        public bool BillFrequency { get; set; }
        public int BillPaymentStatus { get; set; }


        #region Bill Com fields

        public string BillComId { get; set; }

        public string BillComApprovalStatus { get; set; }

        public DateTime? GlPostingDate { get; set; }

        public Nullable<decimal> ScheduledAmount { get; set; }

        public Nullable<decimal> PaidAmount { get; set; }

        public Nullable<decimal> DueAmount { get; set; }

        public Nullable<decimal> CreditAmount { get; set; }

        public string PaymentStatus { get; set; }

        public string UiPaymentStatus { get; set; }

        public string PONumberBillCom { get; set; }

        public Nullable<bool> HasAutoPay { get; set; }

        public Nullable<bool> EBillCreated { get; set; }

        public Nullable<Guid> GLCodeId { get; set; }

        public Nullable<long> LocationId { get; set; }

        public string actgClassId { get; set; }

        public Nullable<long> ItemClassId { get; set; }

        public string Source { get; set; }

        public Nullable<int> NumApprPolicyEx { get; set; }

        public Nullable<bool> Is1099MissingBill { get; set; }

        public Nullable<bool> DefaultInvoiceNumber { get; set; }

        public Nullable<bool> IsAutoSaved { get; set; }

        public DateTime? LastPaymentDate { get; set; }

        public DateTime? FullPaymentDate { get; set; }

        public Nullable<bool> hasLinkedPurchaseOrders { get; set; }

        public Nullable<bool> MultipleBillLineItems { get; set; }

        public string BillComVendorId { get; set; }

        public string BillComPaymentTermId { get; set; }

        public string BillComChartOfAccountId { get; set; }

        public string BillComLocationId { get; set; }

        public string BillComCreatedBy { get; set; }

        public int Status { get; set; }
        #endregion


    }
}
