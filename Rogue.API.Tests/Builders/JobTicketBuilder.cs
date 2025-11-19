using System;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for JobTicket entities with sensible defaults.
    /// Handles complex job tickets with multiple detail types and tax calculations.
    /// 
    /// Example:
    ///   var jobTicket = new JobTicketBuilder()
    ///     .WithJobTicketNo("JT-2024-001")
    ///     .WithEmployeeDetailTotalAmount(750.00m)
    ///     .WithMaterialDetailTotalAmount(500.00m)
    ///     .Build();
    /// </summary>
    public class JobTicketBuilder
    {
        private Guid _jobTicketId = Guid.NewGuid();
        private string _jobTicketNo = "JT-001";
        private DateTime _jobDate = DateTime.Now;
        private long _customerId = 1L;
        private Guid? _billingTypeId = Guid.NewGuid();
        private string _afeNumber = "AFE-001";
        private Guid? _supervisorId = Guid.NewGuid();
        private Guid _customerForemanId = Guid.NewGuid();
        private Guid? _jobClassTypeId = Guid.NewGuid();
        private Guid _leaseLocationId = Guid.NewGuid();
        private long _branchLocationId = 1L;
        private string _description = "Standard job ticket";
        private int _approvedStatus = 1; // Approved
        private decimal _taxPercentage = 10.00m;
        private decimal _employeeDetailTotalAmount = 500.00m;
        private decimal _materialDetailTotalAmount = 300.00m;
        private decimal _equipmentDetailTotalAmount = 400.00m;
        private decimal _fleetDetailTotalAmount = 0m;
        private decimal _haulDetailTotalAmount = 0m;
        private decimal _serviceDetailTotalAmount = 0m;
        private decimal _totalJobTicketAmount = 1200.00m;
        private decimal _totalJobTicketTax = 120.00m;
        private Guid _createdBy = Guid.NewGuid();
        private Guid? _projectId = null;

        public JobTicketBuilder()
        {
        }

        public JobTicketBuilder WithJobTicketId(Guid jobTicketId)
        {
            _jobTicketId = jobTicketId;
            return this;
        }

        public JobTicketBuilder WithJobTicketNo(string jobTicketNo)
        {
            _jobTicketNo = jobTicketNo;
            return this;
        }

        public JobTicketBuilder WithJobDate(DateTime jobDate)
        {
            _jobDate = jobDate;
            return this;
        }

        public JobTicketBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        public JobTicketBuilder WithBillingTypeId(Guid? billingTypeId)
        {
            _billingTypeId = billingTypeId;
            return this;
        }

        public JobTicketBuilder WithAfeNumber(string afeNumber)
        {
            _afeNumber = afeNumber;
            return this;
        }

        public JobTicketBuilder WithSupervisorId(Guid? supervisorId)
        {
            _supervisorId = supervisorId;
            return this;
        }

        public JobTicketBuilder WithCustomerForemanId(Guid customerForemanId)
        {
            _customerForemanId = customerForemanId;
            return this;
        }

        public JobTicketBuilder WithJobClassTypeId(Guid? jobClassTypeId)
        {
            _jobClassTypeId = jobClassTypeId;
            return this;
        }

        public JobTicketBuilder WithLeaseLocationId(Guid leaseLocationId)
        {
            _leaseLocationId = leaseLocationId;
            return this;
        }

        public JobTicketBuilder WithBranchLocationId(long branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public JobTicketBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public JobTicketBuilder WithApprovedStatus(int status)
        {
            _approvedStatus = status;
            return this;
        }

        /// <summary>Set tax percentage. Defaults to 10%.</summary>
        public JobTicketBuilder WithTaxPercentage(decimal percentage)
        {
            _taxPercentage = percentage;
            return this;
        }

        /// <summary>Set total employee charges. Defaults to $500.</summary>
        public JobTicketBuilder WithEmployeeDetailTotalAmount(decimal amount)
        {
            _employeeDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total material charges. Defaults to $300.</summary>
        public JobTicketBuilder WithMaterialDetailTotalAmount(decimal amount)
        {
            _materialDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total equipment charges. Defaults to $400.</summary>
        public JobTicketBuilder WithEquipmentDetailTotalAmount(decimal amount)
        {
            _equipmentDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total fleet charges. Defaults to $0.</summary>
        public JobTicketBuilder WithFleetDetailTotalAmount(decimal amount)
        {
            _fleetDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total haul charges. Defaults to $0.</summary>
        public JobTicketBuilder WithHaulDetailTotalAmount(decimal amount)
        {
            _haulDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total service charges. Defaults to $0.</summary>
        public JobTicketBuilder WithServiceDetailTotalAmount(decimal amount)
        {
            _serviceDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total job ticket amount before tax. Defaults to $1200.</summary>
        public JobTicketBuilder WithTotalJobTicketAmount(decimal amount)
        {
            _totalJobTicketAmount = amount;
            return this;
        }

        /// <summary>Set total job ticket tax. Defaults to $120.</summary>
        public JobTicketBuilder WithTotalJobTicketTax(decimal tax)
        {
            _totalJobTicketTax = tax;
            return this;
        }

        public JobTicketBuilder WithProjectId(Guid? projectId)
        {
            _projectId = projectId;
            return this;
        }

        public JobTicketBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        public JobTicket Build()
        {
            if (string.IsNullOrWhiteSpace(_jobTicketNo))
                throw new InvalidOperationException("JobTicketNo is required");

            if (_customerId <= 0)
                throw new InvalidOperationException("CustomerId must be greater than 0");

            if (_taxPercentage < 0 || _taxPercentage > 100)
                throw new InvalidOperationException("TaxPercentage must be between 0 and 100");

            if (_totalJobTicketAmount < 0)
                throw new InvalidOperationException("TotalJobTicketAmount cannot be negative");

            return new JobTicket
            {
                JobTicketId = _jobTicketId,
                JobTicketNo = _jobTicketNo,
                JobDate = _jobDate,
                CustomerId = _customerId,
                BillingTypeId = _billingTypeId,
                AFENumber = _afeNumber,
                SupervisorId = _supervisorId,
                CustomerForemanId = _customerForemanId,
                JobClassTypeId = _jobClassTypeId,
                LeaseLocationId = _leaseLocationId,
                BranchLocationId = _branchLocationId,
                Description = _description,
                ApprovedBy = null,
                ApprovedStatus = _approvedStatus,
                ItemClassIds = string.Empty,
                RejectReason = null,
                TaxPercentage = _taxPercentage,
                EmployeeDetailTotalAmount = _employeeDetailTotalAmount,
                MaterialDetailTotalAmount = _materialDetailTotalAmount,
                EquipmentDetailTotalAmount = _equipmentDetailTotalAmount,
                FleetDetailTotalAmount = _fleetDetailTotalAmount,
                HaulDetailTotalAmount = _haulDetailTotalAmount,
                ServiceDetailTotalAmount = _serviceDetailTotalAmount,
                ContractEmployeeTotalAmount = 0m,
                EmployeeTotalTax = 0m,
                ContractEmployeeTotalTax = 0m,
                FleetTotalTax = 0m,
                EquipmentTotalTax = 0m,
                HaulTotalTax = 0m,
                ServiceTotalTax = 0m,
                MaterialTotalTax = 0m,
                TotalJobTicketTax = _totalJobTicketTax,
                TotalJobTicketAmount = _totalJobTicketAmount,
                PerDiemRequestTotalAmount = 0m,
                MileageRequestTotalAmount = 0m,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                ProjectId = _projectId,
                BidClassId = null,
                BidItemId = null,
                TotalQuoteAmount = 0m,
                CustomerSalesTaxTypeId = null,
                CustomTaxRatesId = null,
                ParentId = null,
                ChangeOrderRequestId = null,
                JobTicketPdf = null,
                SubCustomerId = null
            };
        }
    }
}
