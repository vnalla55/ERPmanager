using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class Project
    {
        [Key]
        public Guid ProjectId { get; set; }

        public string ProjectNumber { get; set; }

        public string ProjectName { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }

        public Nullable<Guid> CustomerForemanId { get; set; }

        public bool IsRateFromMarkup { get; set; }

        public string AepartmentNoOrSiteNo { get; set; }

        public Nullable<DateTime> StartDate { get; set; }

        public Nullable<DateTime> TargetCompleteDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Decimal ProfitMarginPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Decimal TaxRatePercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Decimal OverHeadRatePercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public Decimal BondRatePercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRawUnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPriceToCustomer { get; set; }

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

        public string CustomerQuoteApproverName { get; set; }

        public Nullable<Guid> JobClassTypeId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }

        public Nullable<int> CustomerSalesTaxTypeId { get; set; }
        public Nullable<Guid> CustomTaxRatesId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxPercentage { get; set; }

        public string TaxApplicable { get; set; }
        public Nullable<int> ProjectInvoiceType { get; set; }


        public string Phone { get; set; }

        public string Email { get; set; }

        public string FaxNumber { get; set; }

        public string SteetAddress { get; set; }

        public Nullable<long> StateId { get; set; }

        public Nullable<long> CountyId { get; set; }

        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public string QuoteInvoiceFileName { get; set; }

    }
}
