using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoiceDetail
    {
        [Key]
        public Guid InvoiceDetailId { get; set; }
        public Guid InvoiceId { get; set; }
        public long? PurchaseOrderDetailId { get; set; }
        public Guid? ItemCodeId { get; set; }
        public Guid? UOMforCustomerAndVendorId { get; set; }
        public Nullable<Guid> GLCodeId { get; set; }
        public string UOMName { get; set; }
        public Nullable<DateTime> ServiceStartDate { get; set; }
        public Nullable<DateTime> ServiceEndDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Tax { get; set; }

        public string Note { get; set; }



        public string BillComLineItemId { get; set; }

        public string BillComBillId { get; set; }

        public Nullable<long> LocationId { get; set; }

        public Nullable<long> CustomerId { get; set; }

        public string BillComCustomerId { get; set; }

        public Nullable<bool> JobBillable { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string LineType { get; set; }

        public string actgClassId { get; set; }

        public Nullable<long> ItemClassId { get; set; }

        public Nullable<int> LineOrder { get; set; }

        public Nullable<bool> IsReportable { get; set; }

        public string BillComChartOfAccountId { get; set; }

        public string BillComLocationId { get; set; }
        public Guid ItemId { get; set; }
    }
}
