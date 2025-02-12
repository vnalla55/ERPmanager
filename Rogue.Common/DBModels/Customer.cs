using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class Customer
    {
        [Key]
        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string FaxNumber { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public Nullable<long> StateId { get; set; }

        public Nullable<long> CountyId { get; set; }

        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public bool OvertimeRateEnabled { get; set; }

        public int CustomerSalesTaxTypeId { get; set; }

        public Nullable<Guid> CustomTaxRatesId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OvertimeRate { get; set; }
        public string QuickBookId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public bool IsShowUOMStartEndDateInInvoice { get; set; }
        public Nullable<int> InvoiceFileTypeId { get; set; }
        public Nullable<Guid> PaymentCycleId { get; set; }

        public string BillComId { get; set; }

        public string BillComPaymentTermId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> QbBalance { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> QbBalanceWithJobs { get; set; }

        public bool IsSubCustomer { get; set; }

        public Nullable<long> ParentCustomerId { get; set; }
        public Nullable<bool> ISExceptional { get; set; }

    }
}
