using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicket_Audit
    {
        public Guid AuditId { get; set; }

        public Guid JobTicketId { get; set; }

        public string JobTicketNo { get; set; }

        public DateTime JobDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }

        public string AFENumber { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public Guid CustomerForemanId { get; set; }

        public Nullable<Guid> JobClassTypeId { get; set; }

        public Guid LeaseLocationId { get; set; }

        public long BranchLocationId { get; set; }

        public string Description { get; set; }

        public string ApprovedBy { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ContractEmployeeTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EmployeeDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FleetDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EquipmentsDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HaulDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ServiceDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MaterialDetailTotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalJobTicketAmount { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TaxPercentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EmployeeTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ContractEmployeeTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FleetTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HaulTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ServiceTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MaterialTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalJobTicketTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EquipmentTotalTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PerDiemRequestTotalAmount { get; set; }

        public Nullable<Guid> ProjectId { get; set; }

        public Nullable<Guid> BidClassId { get; set; }

        public Nullable<Guid> BidItemId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalQuoteAmount { get; set; }

        public Nullable<int> CustomerSalesTaxTypeId { get; set; }

        public Nullable<Guid> CustomTaxRatesId { get; set; }

        public string Flag { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MileageRequestTotalAmount { get; set; }

    }
}
