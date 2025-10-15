using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrder
    {
        [Key]
        public Guid PurchaseOrderId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public DateTime RequestDate { get; set; }

        public long PORecurringTypeId { get; set; }

        public long CustomerId { get; set; }
        public long? SubCustomerId { get; set; }

        //public long BillableId { get; set; }

        //public Nullable<long> ItemCategoryId { get; set; }

        //public Nullable<long> ItemClassId { get; set; }

        public Nullable<long> VendorId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }

        //public Nullable<Guid> SupervisorId { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }

        public long BranchLocationId { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int POStatus { get; set; }

        [NotMapped]
        public bool IsManuallyArchive { get; set; }

        public int POCriteriaStatus { get; set; }

        public string POName { get; set; }
        public string PrinterOverrideName { get; set; }

        public Nullable<DateTime> ApprovedDate { get; set; }

        public Nullable<Guid> CustomerForemanId { get; set; }
        //public bool IsPOGlobalAccess { get; set; }
        public Nullable<DateTime> TransferDate { get; set; }
        public Nullable<DateTime> ReleaseDate { get; set; }
        public Nullable<Guid> HauledById { get; set; }
        public Nullable<Guid> ReleaseGLCodeId { get; set; }
        public Nullable<Guid> BillingTypeId { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public int Status { get; set; }

        public Nullable<Guid> SalesTaxId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal SalesTaxPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesTaxAmount { get; set; }

    }
}
