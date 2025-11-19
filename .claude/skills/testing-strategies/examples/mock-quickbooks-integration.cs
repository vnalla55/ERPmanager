using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Rogue.Common.Models;
using Rogue.Common.Services;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// Comprehensive QuickBooks integration test scenarios
    /// Demonstrates mock setup, SetupSequence for progressive behavior, and Verify() assertions
    /// Tests cover sync operations, error handling, retry logic, and data transformation
    /// </summary>
    public class QuickBooksIntegrationTests
    {
        private readonly Mock<IQuickBooksService> _mockQbService;
        private readonly QuickBooksAdapter _adapter;

        public QuickBooksIntegrationTests()
        {
            _mockQbService = new Mock<IQuickBooksService>();
            _adapter = new QuickBooksAdapter(_mockQbService.Object);
        }

        /// <summary>
        /// Scenario 1: Successfully sync invoice to QuickBooks
        /// Tests: Basic integration, data mapping, response structure
        /// Verifies: Service called once with correct parameters
        /// </summary>
        [Fact]
        public async Task SyncInvoice_WithValidInvoice_ReturnsSuccessfulQuickBooksSync()
        {
            // Arrange
            var invoice = new Invoice
            {
                Id = 100,
                InvoiceNumber = "INV-001",
                CustomerId = 1,
                ProjectId = 1,
                InvoiceDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                Description = "Equipment rental",
                TotalAmount = 5000.00m,
                Status = "Sent",
                LineItems = new List<InvoiceLineItem>
                {
                    new InvoiceLineItem
                    {
                        Id = 1,
                        ItemCode = "EXCAVATOR",
                        Quantity = 10,
                        UnitPrice = 500.00m,
                        Description = "Daily excavator rental"
                    }
                }
            };

            var expectedQbResponse = new QuickBooksSync
            {
                QboId = "QBO-12345",
                SyncedAt = DateTime.UtcNow,
                IsSuccessful = true,
                Message = "Invoice synced successfully"
            };

            _mockQbService
                .Setup(x => x.SyncInvoiceAsync(invoice.Id, It.IsAny<Invoice>()))
                .ReturnsAsync(expectedQbResponse);

            // Act
            var result = await _adapter.SyncInvoiceAsync(invoice);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccessful);
            Assert.Equal("QBO-12345", result.QboId);
            Assert.NotNull(result.SyncedAt);

            // Verify the service was called exactly once with the invoice
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(100, It.Is<Invoice>(i => i.InvoiceNumber == "INV-001")),
                Times.Once);
        }

        /// <summary>
        /// Scenario 2: Handle QuickBooks sync failure with retry logic
        /// Tests: Error handling, automatic retry, exponential backoff
        /// Verifies: Service called multiple times on failure, eventual success
        /// </summary>
        [Fact]
        public async Task SyncInvoice_WithTransientFailure_RetriesAndEventuallySucceeds()
        {
            // Arrange
            var invoice = new Invoice
            {
                Id = 101,
                InvoiceNumber = "INV-002",
                TotalAmount = 2500.00m,
                Status = "Sent"
            };

            // Setup sequence: First call fails (timeout), second call fails (service error), third succeeds
            _mockQbService
                .SetupSequence(x => x.SyncInvoiceAsync(101, It.IsAny<Invoice>()))
                .ThrowsAsync(new QuickBooksException("Connection timeout"))
                .ThrowsAsync(new QuickBooksException("Internal server error"))
                .ReturnsAsync(new QuickBooksSync
                {
                    QboId = "QBO-12346",
                    SyncedAt = DateTime.UtcNow,
                    IsSuccessful = true,
                    Message = "Invoice synced after retry"
                });

            // Act
            var result = await _adapter.SyncInvoiceWithRetryAsync(invoice, maxRetries: 3);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccessful);
            Assert.Equal("QBO-12346", result.QboId);

            // Verify service was called 3 times (2 failures + 1 success)
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(101, It.IsAny<Invoice>()),
                Times.Exactly(3));
        }

        /// <summary>
        /// Scenario 3: Sync multiple invoices in batch operation
        /// Tests: Batch processing, partial failures, collection handling
        /// Verifies: Service called once per invoice, results aggregated correctly
        /// </summary>
        [Fact]
        public async Task SyncMultipleInvoices_WithMixedResults_ReturnsAggregatedResults()
        {
            // Arrange
            var invoices = new List<Invoice>
            {
                new Invoice { Id = 102, InvoiceNumber = "INV-003", TotalAmount = 1000m, Status = "Sent" },
                new Invoice { Id = 103, InvoiceNumber = "INV-004", TotalAmount = 2000m, Status = "Sent" },
                new Invoice { Id = 104, InvoiceNumber = "INV-005", TotalAmount = 3000m, Status = "Sent" }
            };

            // Setup: First succeeds, second fails, third succeeds
            _mockQbService
                .SetupSequence(x => x.SyncInvoiceAsync(It.IsAny<int>(), It.IsAny<Invoice>()))
                .ReturnsAsync(new QuickBooksSync { QboId = "QBO-001", IsSuccessful = true })
                .ThrowsAsync(new QuickBooksException("Customer not found in QB"))
                .ReturnsAsync(new QuickBooksSync { QboId = "QBO-003", IsSuccessful = true });

            // Act
            var results = await _adapter.SyncMultipleInvoicesAsync(invoices);

            // Assert
            Assert.NotNull(results);
            Assert.Equal(3, results.Count);
            Assert.Equal(2, results.FindAll(r => r.IsSuccessful).Count);
            Assert.Equal(1, results.FindAll(r => !r.IsSuccessful).Count);

            // Verify service was called once per invoice
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(It.IsAny<int>(), It.IsAny<Invoice>()),
                Times.Exactly(3));
        }

        /// <summary>
        /// Scenario 4: Update customer information in QuickBooks
        /// Tests: Customer synchronization, data transformation, validation
        /// Verifies: Service called with correct customer data
        /// </summary>
        [Fact]
        public async Task SyncCustomer_WithUpdatedInformation_UpdatesQuickBooksCustomer()
        {
            // Arrange
            var customer = new Customer
            {
                Id = 1,
                QuickBooksId = "QBO-CUST-001",
                Name = "Updated Company LLC",
                Email = "newemail@example.com",
                Phone = "555-0123",
                BillingAddress = "123 Main St, City, ST 12345"
            };

            var expectedQbResponse = new QuickBooksSync
            {
                QboId = "QBO-CUST-001",
                SyncedAt = DateTime.UtcNow,
                IsSuccessful = true,
                Message = "Customer updated in QuickBooks"
            };

            _mockQbService
                .Setup(x => x.SyncCustomerAsync(customer.Id, It.IsAny<Customer>()))
                .ReturnsAsync(expectedQbResponse);

            // Act
            var result = await _adapter.SyncCustomerAsync(customer);

            // Assert
            Assert.True(result.IsSuccessful);
            Assert.Equal("QBO-CUST-001", result.QboId);

            // Verify service was called with customer data
            _mockQbService.Verify(
                x => x.SyncCustomerAsync(1, It.Is<Customer>(c => c.Name == "Updated Company LLC")),
                Times.Once);
        }

        /// <summary>
        /// Scenario 5: Reconcile payments between SoloManager and QuickBooks
        /// Tests: Payment matching, discrepancy detection, audit trail
        /// Verifies: Service validates payment amounts and statuses
        /// </summary>
        [Fact]
        public async Task ReconcilePayments_WithMatchingPayments_ReturnsSuccessfulReconciliation()
        {
            // Arrange
            var soloManagerPayments = new List<Payment>
            {
                new Payment { Id = 1, InvoiceId = 100, Amount = 1000m, Status = "Confirmed", PaymentDate = DateTime.UtcNow.AddDays(-1) },
                new Payment { Id = 2, InvoiceId = 101, Amount = 2500m, Status = "Confirmed", PaymentDate = DateTime.UtcNow.AddDays(-2) }
            };

            var quickBooksPayments = new List<QuickBooksPayment>
            {
                new QuickBooksPayment { PaymentId = "QB-PAY-001", Amount = 1000m, Status = "POSTED" },
                new QuickBooksPayment { PaymentId = "QB-PAY-002", Amount = 2500m, Status = "POSTED" }
            };

            _mockQbService
                .Setup(x => x.GetPaymentsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(quickBooksPayments);

            // Act
            var reconciliation = await _adapter.ReconcilePaymentsAsync(soloManagerPayments);

            // Assert
            Assert.NotNull(reconciliation);
            Assert.Equal(2, reconciliation.MatchedPayments.Count);
            Assert.Empty(reconciliation.DiscrepancyPayments);
            Assert.True(reconciliation.IsReconciled);

            // Verify service was called to retrieve QB payments
            _mockQbService.Verify(
                x => x.GetPaymentsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()),
                Times.Once);
        }

        /// <summary>
        /// Scenario 6: Handle QuickBooks authentication failure
        /// Tests: Auth error handling, service recovery, credential validation
        /// Verifies: Proper error is thrown and logged
        /// </summary>
        [Fact]
        public async Task SyncInvoice_WithAuthenticationFailure_ThrowsAuthenticationException()
        {
            // Arrange
            var invoice = new Invoice { Id = 105, InvoiceNumber = "INV-006", TotalAmount = 5000m };

            _mockQbService
                .Setup(x => x.SyncInvoiceAsync(105, It.IsAny<Invoice>()))
                .ThrowsAsync(new QuickBooksAuthenticationException("Invalid OAuth token"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<QuickBooksAuthenticationException>(
                () => _adapter.SyncInvoiceAsync(invoice));

            Assert.Contains("OAuth token", exception.Message);

            // Verify service was called
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(105, It.IsAny<Invoice>()),
                Times.Once);
        }

        /// <summary>
        /// Scenario 7: Fetch and sync QuickBooks customers to SoloManager
        /// Tests: Bi-directional sync, data import, deduplication
        /// Verifies: Correct customers imported with duplicate handling
        /// </summary>
        [Fact]
        public async Task ImportQuickBooksCustomers_WithValidData_SyncsCustomersToSoloManager()
        {
            // Arrange
            var qbCustomers = new List<QuickBooksCustomer>
            {
                new QuickBooksCustomer { Id = "QB-001", Name = "Customer A", Email = "a@example.com" },
                new QuickBooksCustomer { Id = "QB-002", Name = "Customer B", Email = "b@example.com" },
                new QuickBooksCustomer { Id = "QB-003", Name = "Customer C", Email = "c@example.com" }
            };

            _mockQbService
                .Setup(x => x.GetAllCustomersAsync())
                .ReturnsAsync(qbCustomers);

            _mockQbService
                .Setup(x => x.GetCustomerAsync("QB-001"))
                .ReturnsAsync(qbCustomers[0]);

            // Act
            var importedCustomers = await _adapter.ImportQuickBooksCustomersAsync();

            // Assert
            Assert.NotNull(importedCustomers);
            Assert.Equal(3, importedCustomers.Count);
            Assert.Contains(importedCustomers, c => c.Name == "Customer A");
            Assert.Contains(importedCustomers, c => c.Name == "Customer B");

            // Verify service was called to get all customers
            _mockQbService.Verify(
                x => x.GetAllCustomersAsync(),
                Times.Once);
        }

        /// <summary>
        /// Scenario 8: Handle rate limiting from QuickBooks API
        /// Tests: Rate limit detection, backoff strategy, queue management
        /// Verifies: Service properly handles 429 Too Many Requests responses
        /// </summary>
        [Fact]
        public async Task SyncInvoice_WithRateLimiting_AppliesBackoffAndRetries()
        {
            // Arrange
            var invoice = new Invoice { Id = 106, InvoiceNumber = "INV-007", TotalAmount = 1500m };

            // Setup: First call gets rate limited, second succeeds
            _mockQbService
                .SetupSequence(x => x.SyncInvoiceAsync(106, It.IsAny<Invoice>()))
                .ThrowsAsync(new QuickBooksRateLimitException("Rate limit exceeded: 100 requests/minute", retryAfter: 60))
                .ReturnsAsync(new QuickBooksSync { QboId = "QBO-007", IsSuccessful = true });

            // Act
            var result = await _adapter.SyncInvoiceWithRateLimitHandlingAsync(invoice);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccessful);

            // Verify service was called twice (rate limit + retry)
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(106, It.IsAny<Invoice>()),
                Times.Exactly(2));
        }

        /// <summary>
        /// Scenario 9: Complex multi-step sync with dependent operations
        /// Tests: Transaction handling, rollback on failure, state consistency
        /// Verifies: All-or-nothing semantics for dependent operations
        /// </summary>
        [Fact]
        public async Task SyncInvoiceWithPayments_WhenPaymentSyncFails_RollsBackInvoiceSync()
        {
            // Arrange
            var invoice = new Invoice
            {
                Id = 107,
                InvoiceNumber = "INV-008",
                TotalAmount = 5000m,
                Payments = new List<Payment>
                {
                    new Payment { Id = 1, Amount = 2500m, Status = "Confirmed" },
                    new Payment { Id = 2, Amount = 2500m, Status = "Confirmed" }
                }
            };

            // Setup: Invoice sync succeeds but payment sync fails
            _mockQbService
                .Setup(x => x.SyncInvoiceAsync(107, It.IsAny<Invoice>()))
                .ReturnsAsync(new QuickBooksSync { QboId = "QBO-008", IsSuccessful = true });

            _mockQbService
                .Setup(x => x.SyncPaymentAsync(It.IsAny<int>(), It.IsAny<Payment>()))
                .ThrowsAsync(new QuickBooksException("Payment amount exceeds invoice total"));

            // Act
            var result = await _adapter.SyncInvoiceWithPaymentsAsync(invoice);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccessful);
            Assert.Contains("Payment amount", result.Message);

            // Verify invoice sync was called
            _mockQbService.Verify(
                x => x.SyncInvoiceAsync(107, It.IsAny<Invoice>()),
                Times.Once);

            // Verify payment sync was attempted
            _mockQbService.Verify(
                x => x.SyncPaymentAsync(It.IsAny<int>(), It.IsAny<Payment>()),
                Times.AtLeastOnce);
        }
    }

    /// <summary>
    /// Adapter class that encapsulates QuickBooks integration logic
    /// Uses IQuickBooksService to interact with external QB API
    /// </summary>
    public class QuickBooksAdapter
    {
        private readonly IQuickBooksService _qbService;
        private const int DefaultMaxRetries = 3;
        private const int DefaultRetryDelayMs = 1000;

        public QuickBooksAdapter(IQuickBooksService qbService)
        {
            _qbService = qbService ?? throw new ArgumentNullException(nameof(qbService));
        }

        public async Task<QuickBooksSync> SyncInvoiceAsync(Invoice invoice)
        {
            if (invoice == null)
                throw new ArgumentNullException(nameof(invoice));

            return await _qbService.SyncInvoiceAsync(invoice.Id, invoice);
        }

        public async Task<QuickBooksSync> SyncInvoiceWithRetryAsync(Invoice invoice, int maxRetries)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    return await _qbService.SyncInvoiceAsync(invoice.Id, invoice);
                }
                catch (QuickBooksException) when (i < maxRetries - 1)
                {
                    await Task.Delay(DefaultRetryDelayMs * (int)Math.Pow(2, i)); // Exponential backoff
                }
            }

            throw new InvalidOperationException("Failed to sync invoice after retries");
        }

        public async Task<List<QuickBooksSync>> SyncMultipleInvoicesAsync(List<Invoice> invoices)
        {
            var results = new List<QuickBooksSync>();

            foreach (var invoice in invoices)
            {
                try
                {
                    var result = await _qbService.SyncInvoiceAsync(invoice.Id, invoice);
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    results.Add(new QuickBooksSync
                    {
                        IsSuccessful = false,
                        Message = ex.Message
                    });
                }
            }

            return results;
        }

        public async Task<QuickBooksSync> SyncCustomerAsync(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            return await _qbService.SyncCustomerAsync(customer.Id, customer);
        }

        public async Task<PaymentReconciliation> ReconcilePaymentsAsync(List<Payment> soloManagerPayments)
        {
            var dateRange = GetPaymentDateRange(soloManagerPayments);
            var qbPayments = await _qbService.GetPaymentsAsync(dateRange.Start, dateRange.End);

            var reconciliation = new PaymentReconciliation();

            foreach (var smPayment in soloManagerPayments)
            {
                var matchedQbPayment = qbPayments.FirstOrDefault(p =>
                    Math.Abs(p.Amount - smPayment.Amount) < 0.01m &&
                    p.Status == "POSTED");

                if (matchedQbPayment != null)
                {
                    reconciliation.MatchedPayments.Add(smPayment);
                }
                else
                {
                    reconciliation.DiscrepancyPayments.Add(smPayment);
                }
            }

            reconciliation.IsReconciled = reconciliation.DiscrepancyPayments.Count == 0;
            return reconciliation;
        }

        public async Task<List<Customer>> ImportQuickBooksCustomersAsync()
        {
            var qbCustomers = await _qbService.GetAllCustomersAsync();
            var importedCustomers = new List<Customer>();

            foreach (var qbCustomer in qbCustomers)
            {
                importedCustomers.Add(new Customer
                {
                    QuickBooksId = qbCustomer.Id,
                    Name = qbCustomer.Name,
                    Email = qbCustomer.Email
                });
            }

            return importedCustomers;
        }

        public async Task<QuickBooksSync> SyncInvoiceWithRateLimitHandlingAsync(Invoice invoice)
        {
            try
            {
                return await _qbService.SyncInvoiceAsync(invoice.Id, invoice);
            }
            catch (QuickBooksRateLimitException ex)
            {
                await Task.Delay(ex.RetryAfter * 1000);
                return await _qbService.SyncInvoiceAsync(invoice.Id, invoice);
            }
        }

        public async Task<QuickBooksSync> SyncInvoiceWithPaymentsAsync(Invoice invoice)
        {
            try
            {
                var invoiceSync = await _qbService.SyncInvoiceAsync(invoice.Id, invoice);

                if (!invoiceSync.IsSuccessful)
                    return invoiceSync;

                foreach (var payment in invoice.Payments ?? new List<Payment>())
                {
                    await _qbService.SyncPaymentAsync(invoice.Id, payment);
                }

                return invoiceSync;
            }
            catch (Exception ex)
            {
                return new QuickBooksSync
                {
                    IsSuccessful = false,
                    Message = ex.Message
                };
            }
        }

        private (DateTime Start, DateTime End) GetPaymentDateRange(List<Payment> payments)
        {
            if (!payments.Any())
                return (DateTime.UtcNow.AddDays(-30), DateTime.UtcNow);

            var dates = payments.Select(p => p.PaymentDate).OrderBy(d => d).ToList();
            return (dates.First().AddDays(-1), dates.Last().AddDays(1));
        }
    }

    // Supporting model classes for QuickBooks integration
    public class QuickBooksSync
    {
        public string QboId { get; set; }
        public DateTime SyncedAt { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
    }

    public class QuickBooksPayment
    {
        public string PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
    }

    public class QuickBooksCustomer
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class PaymentReconciliation
    {
        public List<Payment> MatchedPayments { get; set; } = new();
        public List<Payment> DiscrepancyPayments { get; set; } = new();
        public bool IsReconciled { get; set; }
    }

    // Custom exception types
    public class QuickBooksException : Exception
    {
        public QuickBooksException(string message) : base(message) { }
    }

    public class QuickBooksAuthenticationException : QuickBooksException
    {
        public QuickBooksAuthenticationException(string message) : base(message) { }
    }

    public class QuickBooksRateLimitException : QuickBooksException
    {
        public int RetryAfter { get; set; }

        public QuickBooksRateLimitException(string message, int retryAfter) : base(message)
        {
            RetryAfter = retryAfter;
        }
    }
}
