using System;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for PurchaseOrder entities with sensible defaults.
    /// Handles purchase orders with approval workflows and financial calculations.
    /// 
    /// Example:
    ///   var po = new PurchaseOrderBuilder()
    ///     .WithPurchaseOrderNo("PO-2024-001")
    ///     .WithVendorId(5)
    ///     .WithApprovedStatus(1)
    ///     .Build();
    /// </summary>
    public class PurchaseOrderBuilder
    {
        private Guid _purchaseOrderId = Guid.NewGuid();
        private string _purchaseOrderNo = "PO-001";
        private DateTime _requestDate = DateTime.Now;
        private long _poRecurringTypeId = 1L;
        private long _customerId = 1L;
        private long? _subCustomerId = null;
        private long? _vendorId = 1L;
        private Guid? _paymentMethodId = Guid.NewGuid();
        private Guid? _leaseLocationId = Guid.NewGuid();
        private long _branchLocationId = 1L;
        private string _description = "Standard purchase order";
        private decimal _subTotal = 5000.00m;
        private decimal _grandTotal = 5500.00m;
        private Guid _createdBy = Guid.NewGuid();
        private int _approvedStatus = 1; // Approved
        private string _approvedBy = null;
        private string _rejectReason = null;
        private int _poStatus = 1; // Active
        private bool _isManuallyArchive = false;
        private string _poName = "PO-001";
        private Guid? _customerForemanId = Guid.NewGuid();
        private Guid? _billingTypeId = Guid.NewGuid();
        private Guid? _projectId = null;
        private int _status = 1;
        private Guid? _salesTaxId = null;
        private decimal _salesTaxPercentage = 10.00m;
        private decimal _salesTaxAmount = 500.00m;

        public PurchaseOrderBuilder()
        {
        }

        public PurchaseOrderBuilder WithPurchaseOrderId(Guid purchaseOrderId)
        {
            _purchaseOrderId = purchaseOrderId;
            return this;
        }

        public PurchaseOrderBuilder WithPurchaseOrderNo(string purchaseOrderNo)
        {
            _purchaseOrderNo = purchaseOrderNo;
            return this;
        }

        public PurchaseOrderBuilder WithRequestDate(DateTime requestDate)
        {
            _requestDate = requestDate;
            return this;
        }

        public PurchaseOrderBuilder WithPoRecurringTypeId(long poRecurringTypeId)
        {
            _poRecurringTypeId = poRecurringTypeId;
            return this;
        }

        public PurchaseOrderBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        public PurchaseOrderBuilder WithSubCustomerId(long? subCustomerId)
        {
            _subCustomerId = subCustomerId;
            return this;
        }

        public PurchaseOrderBuilder WithVendorId(long? vendorId)
        {
            _vendorId = vendorId;
            return this;
        }

        public PurchaseOrderBuilder WithPaymentMethodId(Guid? paymentMethodId)
        {
            _paymentMethodId = paymentMethodId;
            return this;
        }

        public PurchaseOrderBuilder WithLeaseLocationId(Guid? leaseLocationId)
        {
            _leaseLocationId = leaseLocationId;
            return this;
        }

        public PurchaseOrderBuilder WithBranchLocationId(long branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public PurchaseOrderBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        /// <summary>Set subtotal amount. Defaults to $5000.</summary>
        public PurchaseOrderBuilder WithSubTotal(decimal subTotal)
        {
            _subTotal = subTotal;
            return this;
        }

        /// <summary>Set grand total (subtotal + tax). Defaults to $5500.</summary>
        public PurchaseOrderBuilder WithGrandTotal(decimal grandTotal)
        {
            _grandTotal = grandTotal;
            return this;
        }

        public PurchaseOrderBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public PurchaseOrderBuilder WithApprovedStatus(int status)
        {
            _approvedStatus = status;
            return this;
        }

        public PurchaseOrderBuilder WithApprovedBy(string approvedBy)
        {
            _approvedBy = approvedBy;
            return this;
        }

        public PurchaseOrderBuilder WithRejectReason(string rejectReason)
        {
            _rejectReason = rejectReason;
            return this;
        }

        /// <summary>Set PO status. 1=Active, 0=Inactive. Defaults to 1.</summary>
        public PurchaseOrderBuilder WithPoStatus(int poStatus)
        {
            _poStatus = poStatus;
            return this;
        }

        public PurchaseOrderBuilder WithIsManuallyArchive(bool isArchived)
        {
            _isManuallyArchive = isArchived;
            return this;
        }

        public PurchaseOrderBuilder WithPoName(string poName)
        {
            _poName = poName;
            return this;
        }

        public PurchaseOrderBuilder WithCustomerForemanId(Guid? customerForemanId)
        {
            _customerForemanId = customerForemanId;
            return this;
        }

        public PurchaseOrderBuilder WithBillingTypeId(Guid? billingTypeId)
        {
            _billingTypeId = billingTypeId;
            return this;
        }

        public PurchaseOrderBuilder WithProjectId(Guid? projectId)
        {
            _projectId = projectId;
            return this;
        }

        public PurchaseOrderBuilder WithStatus(int status)
        {
            _status = status;
            return this;
        }

        public PurchaseOrderBuilder WithSalesTaxId(Guid? salesTaxId)
        {
            _salesTaxId = salesTaxId;
            return this;
        }

        /// <summary>Set sales tax percentage. Defaults to 10%.</summary>
        public PurchaseOrderBuilder WithSalesTaxPercentage(decimal percentage)
        {
            _salesTaxPercentage = percentage;
            return this;
        }

        /// <summary>Set sales tax amount. Defaults to $500.</summary>
        public PurchaseOrderBuilder WithSalesTaxAmount(decimal amount)
        {
            _salesTaxAmount = amount;
            return this;
        }

        /// <summary>Mark PO as approved. Sets ApprovedStatus=1.</summary>
        public PurchaseOrderBuilder AsApproved()
        {
            _approvedStatus = 1;
            _rejectReason = null;
            return this;
        }

        /// <summary>Mark PO as pending approval. Sets ApprovedStatus=0.</summary>
        public PurchaseOrderBuilder AsPending()
        {
            _approvedStatus = 0;
            _rejectReason = null;
            return this;
        }

        /// <summary>Mark PO as rejected with reason. Sets ApprovedStatus=-1.</summary>
        public PurchaseOrderBuilder AsRejected(string reason)
        {
            _approvedStatus = -1;
            _rejectReason = reason;
            return this;
        }

        public PurchaseOrder Build()
        {
            if (string.IsNullOrWhiteSpace(_purchaseOrderNo))
                throw new InvalidOperationException("PurchaseOrderNo is required");

            if (_customerId <= 0)
                throw new InvalidOperationException("CustomerId must be greater than 0");

            if (_grandTotal < 0)
                throw new InvalidOperationException("GrandTotal cannot be negative");

            if (_approvedStatus < -1 || _approvedStatus > 1)
                throw new InvalidOperationException("ApprovedStatus must be -1, 0, or 1");

            return new PurchaseOrder
            {
                PurchaseOrderId = _purchaseOrderId,
                PurchaseOrderNo = _purchaseOrderNo,
                RequestDate = _requestDate,
                PORecurringTypeId = _poRecurringTypeId,
                CustomerId = _customerId,
                SubCustomerId = _subCustomerId,
                VendorId = _vendorId,
                PaymentMethodId = _paymentMethodId,
                LeaseLocationId = _leaseLocationId,
                BranchLocationId = _branchLocationId,
                Description = _description,
                SubTotal = _subTotal,
                GrandTotal = _grandTotal,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                ApprovedStatus = _approvedStatus,
                ApprovedBy = _approvedBy,
                RejectReason = _rejectReason,
                POStatus = _poStatus,
                IsManualyAchive = _isManuallyArchive,
                POCriteriaStatus = 1,
                POName = _poName,
                PrinterOverrideName = null,
                ApprovedDate = null,
                CustomerForemanId = _customerForemanId,
                TransferDate = null,
                ReleaseDate = null,
                HauledById = null,
                ReleaseGLCodeId = null,
                BillingTypeId = _billingTypeId,
                ProjectId = _projectId,
                Status = _status,
                SalesTaxId = _salesTaxId,
                SalesTaxPercentage = _salesTaxPercentage,
                SalesTaxAmount = _salesTaxAmount
            };
        }
    }
}
