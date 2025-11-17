using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderRequest
    {
        [Key]
        public Guid ChangeOrderId { get; set; }
        public Guid ProjectId { get; set; }
        public string ChangeOrderNumber { get; set; }
        public string ChangeOrderName { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public Nullable<Guid> LeaseLocationId { get; set; }
        public string EmailId { get; set; }
        public string Phone { get; set; }
        public string AepartmentNoOrSiteNo { get; set; }
        public string Fax { get; set; }
        public string StreetAddress { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
        public string Zip { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> TargetCompleteDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ProfitMarginPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxRatePercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OverHeadRatePercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BondRatePercentage { get; set; }

        public Nullable<Guid> CustomerForemanId { get; set; }
        public string ContactFaxNumber { get; set; }
        public string ContactPhoneNumber { get; set; }
        public string ContactEmailId { get; set; }
        public bool IsRateFromMarkup { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> TotalRawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Nullable<decimal> TotalPriceToCustomer { get; set; }

        public string CustomerQuoteApproverName { get; set; }
        public Nullable<Guid> JobClassTypeId { get; set; }
        public Nullable<long> BranchLocationId { get; set; }
        public Nullable<int> CustomerSalesTaxTypeId { get; set; }
        public Nullable<Guid> CustomTaxRatesId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public Nullable<decimal> TaxPercentage { get; set; }

        public string TaxApplicable { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public Nullable<DateTime> CustomerReceiveDate { get; set; }
        public int CustomerApprovedSatus { get; set; }
        public string CustomerRejectReason { get; set; }

        public Nullable<int> ChangeOrderInvoiceType { get; set; }

    }
}
