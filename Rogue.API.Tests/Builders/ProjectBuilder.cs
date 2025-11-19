using System;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for Project entities with sensible defaults.
    /// Handles projects with financial calculations and approval workflows.
    /// 
    /// Example:
    ///   var project = new ProjectBuilder()
    ///     .WithProjectName("Highway Expansion")
    ///     .WithTotalRawUnitCost(50000.00m)
    ///     .Build();
    /// </summary>
    public class ProjectBuilder
    {
        private Guid _projectId = Guid.NewGuid();
        private string _projectNumber = "PROJ-001";
        private string _projectName = "Test Project";
        private long _customerId = 1L;
        private Guid? _leaseLocationId = Guid.NewGuid();
        private Guid? _customerForemanId = Guid.NewGuid();
        private bool _isRateFromMarkup = false;
        private DateTime? _startDate = DateTime.Now;
        private DateTime? _targetCompleteDate = DateTime.Now.AddMonths(1);
        private decimal _profitMarginPercentage = 15.00m;
        private decimal _taxRatePercentage = 10.00m;
        private decimal _overHeadRatePercentage = 5.00m;
        private decimal _bondRatePercentage = 2.00m;
        private decimal _totalRawUnitCost = 10000.00m;
        private decimal _totalPriceToCustomer = 12000.00m;
        private int _approvedStatus = 1; // Approved
        private Guid? _jobClassTypeId = Guid.NewGuid();
        private long? _branchLocationId = 1L;
        private Guid _createdBy = Guid.NewGuid();

        public ProjectBuilder()
        {
        }

        public ProjectBuilder WithProjectId(Guid projectId)
        {
            _projectId = projectId;
            return this;
        }

        public ProjectBuilder WithProjectNumber(string projectNumber)
        {
            _projectNumber = projectNumber;
            return this;
        }

        public ProjectBuilder WithProjectName(string projectName)
        {
            _projectName = projectName;
            return this;
        }

        public ProjectBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        public ProjectBuilder WithLeaseLocationId(Guid? leaseLocationId)
        {
            _leaseLocationId = leaseLocationId;
            return this;
        }

        public ProjectBuilder WithCustomerForemanId(Guid? customerForemanId)
        {
            _customerForemanId = customerForemanId;
            return this;
        }

        public ProjectBuilder WithIsRateFromMarkup(bool isRate)
        {
            _isRateFromMarkup = isRate;
            return this;
        }

        public ProjectBuilder WithStartDate(DateTime? startDate)
        {
            _startDate = startDate;
            return this;
        }

        public ProjectBuilder WithTargetCompleteDate(DateTime? targetDate)
        {
            _targetCompleteDate = targetDate;
            return this;
        }

        /// <summary>Set profit margin percentage. Defaults to 15%.</summary>
        public ProjectBuilder WithProfitMarginPercentage(decimal percentage)
        {
            _profitMarginPercentage = percentage;
            return this;
        }

        /// <summary>Set tax rate percentage. Defaults to 10%.</summary>
        public ProjectBuilder WithTaxRatePercentage(decimal percentage)
        {
            _taxRatePercentage = percentage;
            return this;
        }

        /// <summary>Set overhead rate percentage. Defaults to 5%.</summary>
        public ProjectBuilder WithOverHeadRatePercentage(decimal percentage)
        {
            _overHeadRatePercentage = percentage;
            return this;
        }

        /// <summary>Set bond rate percentage. Defaults to 2%.</summary>
        public ProjectBuilder WithBondRatePercentage(decimal percentage)
        {
            _bondRatePercentage = percentage;
            return this;
        }

        /// <summary>Set total raw unit cost. Defaults to $10,000.</summary>
        public ProjectBuilder WithTotalRawUnitCost(decimal cost)
        {
            _totalRawUnitCost = cost;
            return this;
        }

        /// <summary>Set total price to customer. Defaults to $12,000.</summary>
        public ProjectBuilder WithTotalPriceToCustomer(decimal price)
        {
            _totalPriceToCustomer = price;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public ProjectBuilder WithApprovedStatus(int status)
        {
            _approvedStatus = status;
            return this;
        }

        public ProjectBuilder WithJobClassTypeId(Guid? jobClassTypeId)
        {
            _jobClassTypeId = jobClassTypeId;
            return this;
        }

        public ProjectBuilder WithBranchLocationId(long? branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public ProjectBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        public Project Build()
        {
            if (string.IsNullOrWhiteSpace(_projectName))
                throw new InvalidOperationException("ProjectName is required");

            if (_customerId <= 0)
                throw new InvalidOperationException("CustomerId must be greater than 0");

            if (_profitMarginPercentage < 0 || _profitMarginPercentage > 100)
                throw new InvalidOperationException("ProfitMarginPercentage must be between 0 and 100");

            return new Project
            {
                ProjectId = _projectId,
                ProjectNumber = _projectNumber,
                ProjectName = _projectName,
                CustomerId = _customerId,
                LeaseLocationId = _leaseLocationId,
                CustomerForemanId = _customerForemanId,
                IsRateFromMarkup = _isRateFromMarkup,
                AepartmentNoOrSiteNo = "SITE-001",
                StartDate = _startDate,
                TargetCompleteDate = _targetCompleteDate,
                ProfitMarginPercentage = _profitMarginPercentage,
                TaxRatePercentage = _taxRatePercentage,
                OverHeadRatePercentage = _overHeadRatePercentage,
                BondRatePercentage = _bondRatePercentage,
                TotalRawUnitCost = _totalRawUnitCost,
                TotalPriceToCustomer = _totalPriceToCustomer,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                ApprovedStatus = _approvedStatus,
                ApprovedBy = null,
                RejectReason = null,
                CustomerReceiveDate = null,
                CustomerApprovedSatus = 1,
                CustomerRejectReason = null,
                CustomerQuoteApproverName = null,
                JobClassTypeId = _jobClassTypeId,
                BranchLocationId = _branchLocationId,
                CustomerSalesTaxTypeId = null,
                CustomTaxRatesId = null,
                TaxPercentage = 0,
                TaxApplicable = "Y",
                ProjectInvoiceType = 1,
                Phone = "555-0000",
                Email = "project@test.com",
                FaxNumber = null,
                SteetAddress = "123 Construction Ave",
                StateId = null,
                CountyId = null,
                CityId = null,
                ZipCode = "12345",
                QuoteInvoiceFileName = null
            };
        }
    }
}
