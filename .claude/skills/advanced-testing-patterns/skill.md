---
name: advanced-testing-patterns
version: 1.0.0
category: testing/advanced
tags: [testing, mocking, fixtures, test-data-builders, parameterized-tests, fluentassertions, autofixture]
description: Advanced testing patterns for SoloManager including sophisticated mocking strategies, test data builders with AutoFixture, parameterized tests, custom assertions, test fixtures, and test organization patterns. Use when implementing complex test scenarios, reducing test maintenance overhead, or improving test readability and reliability.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager Testing Infrastructure
related_agents: [tdd-specialist, test-automator]
related_skills: [testing-strategies, dotnet-performance-patterns]
---

# Advanced Testing Patterns for SoloManager

## Overview
Advanced testing techniques and patterns for SoloManager construction management system, including sophisticated mocking, test data generation, parameterized testing, and test organization strategies.

## When to Use This Skill
- Implementing complex mocking scenarios (external APIs, database)
- Creating reusable test data builders with AutoFixture
- Writing parameterized tests for multiple scenarios
- Building custom assertions for domain-specific validation
- Organizing large test suites for maintainability
- Reducing test maintenance overhead
- Improving test readability and reliability
- Testing async/await code patterns thoroughly

## 1. Advanced Mocking Patterns with Moq

### Sequential Behavior Setup

```csharp
using Moq;
using Xunit;
using System.Threading.Tasks;

namespace Rogue.API.Tests.Advanced
{
    public class SequentialMockingTests
    {
        [Fact]
        public async Task QuickBooksSync_WithIntermittentFailures_RetriesSuccessfully()
        {
            // Arrange: Simulate API that fails twice, then succeeds
            var mockQuickBooksClient = new Mock<IQuickBooksClient>();

            mockQuickBooksClient
                .SetupSequence(c => c.SyncInvoiceAsync(It.IsAny<Invoice>()))
                .ThrowsAsync(new QuickBooksApiException("Rate limit exceeded")) // 1st call fails
                .ThrowsAsync(new QuickBooksApiException("Temporary error"))     // 2nd call fails
                .ReturnsAsync(new QuickBooksInvoice { Id = "QB-123" });         // 3rd call succeeds

            var service = new QuickBooksSyncService(mockQuickBooksClient.Object);

            // Act
            var result = await service.SyncWithRetryAsync(new Invoice { Id = Guid.NewGuid() });

            // Assert
            result.Should().NotBeNull();
            result.QuickBooksId.Should().Be("QB-123");

            // Verify retry happened exactly 3 times
            mockQuickBooksClient.Verify(
                c => c.SyncInvoiceAsync(It.IsAny<Invoice>()),
                Times.Exactly(3));
        }

        [Fact]
        public async Task QuickBooksSync_WithProgressiveResponses_HandlesEachCorrectly()
        {
            // Arrange: Simulate API with different responses over time
            var mockClient = new Mock<IQuickBooksClient>();

            mockClient
                .SetupSequence(c => c.GetInvoiceStatusAsync(It.IsAny<string>()))
                .ReturnsAsync(InvoiceStatus.Pending)    // 1st check: Pending
                .ReturnsAsync(InvoiceStatus.Processing) // 2nd check: Processing
                .ReturnsAsync(InvoiceStatus.Completed); // 3rd check: Completed

            var service = new QuickBooksPollingService(mockClient.Object);

            // Act
            var finalStatus = await service.PollUntilCompletedAsync("QB-123", maxAttempts: 5);

            // Assert
            finalStatus.Should().Be(InvoiceStatus.Completed);
            mockClient.Verify(
                c => c.GetInvoiceStatusAsync("QB-123"),
                Times.Exactly(3)); // Should stop after 3rd check
        }
    }
}
```

### Argument Capture and Validation

```csharp
using Moq;
using Xunit;
using FluentAssertions;

namespace Rogue.API.Tests.Advanced
{
    public class ArgumentCaptureTests
    {
        [Fact]
        public async Task CreateInvoice_WithLineItems_CalculatesTotalCorrectly()
        {
            // Arrange: Capture the argument passed to repository
            Invoice capturedInvoice = null;

            var mockRepo = new Mock<IInvoiceRepo>();
            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Invoice>()))
                .Callback<Invoice>(invoice => capturedInvoice = invoice) // Capture argument
                .ReturnsAsync((Invoice i) => i);

            var service = new InvoiceService(mockRepo.Object);

            // Act
            var invoice = new Invoice
            {
                LineItems = new List<InvoiceLineItem>
                {
                    new InvoiceLineItem { Quantity = 5, UnitPrice = 100.00m },  // $500
                    new InvoiceLineItem { Quantity = 2, UnitPrice = 250.00m }   // $500
                }
            };

            await service.CreateInvoiceAsync(invoice);

            // Assert: Verify captured invoice has correct total
            capturedInvoice.Should().NotBeNull();
            capturedInvoice.TotalAmount.Should().Be(1000.00m);
            capturedInvoice.LineItems.Should().HaveCount(2);

            // Verify each line item amount was calculated
            capturedInvoice.LineItems[0].Amount.Should().Be(500.00m);
            capturedInvoice.LineItems[1].Amount.Should().Be(500.00m);
        }

        [Fact]
        public async Task SendEmail_CapturesCorrectRecipients()
        {
            // Arrange
            EmailMessage capturedMessage = null;

            var mockEmailService = new Mock<IEmailService>();
            mockEmailService
                .Setup(s => s.SendAsync(It.IsAny<EmailMessage>()))
                .Callback<EmailMessage>(msg => capturedMessage = msg)
                .ReturnsAsync(true);

            var service = new NotificationService(mockEmailService.Object);

            // Act
            await service.NotifyInvoiceApprovalAsync(new Invoice
            {
                InvoiceNumber = "INV-001",
                ProjectManager = new User { Email = "pm@example.com" },
                CreatedBy = new User { Email = "creator@example.com" }
            });

            // Assert
            capturedMessage.Should().NotBeNull();
            capturedMessage.To.Should().Contain("pm@example.com");
            capturedMessage.Cc.Should().Contain("creator@example.com");
            capturedMessage.Subject.Should().Contain("INV-001");
        }
    }
}
```

### Mock Property and Method Chaining

```csharp
using Moq;
using Xunit;

namespace Rogue.API.Tests.Advanced
{
    public class MockChainingTests
    {
        [Fact]
        public async Task JobTicketService_WithNestedEntities_LoadsCorrectly()
        {
            // Arrange: Mock nested relationships (JobTicket → Project → Customer)
            var mockRepo = new Mock<IJobTicketRepo>();

            var customer = new Customer { Id = Guid.NewGuid(), Name = "ACME Construction" };
            var project = new Project { Id = Guid.NewGuid(), Customer = customer };
            var jobTicket = new JobTicket { Id = Guid.NewGuid(), Project = project };

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(jobTicket);

            var service = new JobTicketService(mockRepo.Object);

            // Act
            var result = await service.GetJobTicketDetailsAsync(jobTicket.Id);

            // Assert
            result.Should().NotBeNull();
            result.Project.Should().NotBeNull();
            result.Project.Customer.Should().NotBeNull();
            result.Project.Customer.Name.Should().Be("ACME Construction");
        }

        [Fact]
        public async Task InvoiceService_WithComplexQuery_ReturnsFilteredResults()
        {
            // Arrange: Mock IQueryable with chained methods
            var invoices = new List<Invoice>
            {
                new Invoice { Id = Guid.NewGuid(), Status = "Approved", TotalAmount = 1000m },
                new Invoice { Id = Guid.NewGuid(), Status = "Pending", TotalAmount = 500m },
                new Invoice { Id = Guid.NewGuid(), Status = "Approved", TotalAmount = 1500m }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Invoice>>();
            mockSet.As<IQueryable<Invoice>>().Setup(m => m.Provider).Returns(invoices.Provider);
            mockSet.As<IQueryable<Invoice>>().Setup(m => m.Expression).Returns(invoices.Expression);
            mockSet.As<IQueryable<Invoice>>().Setup(m => m.ElementType).Returns(invoices.ElementType);
            mockSet.As<IQueryable<Invoice>>().Setup(m => m.GetEnumerator()).Returns(invoices.GetEnumerator());

            var mockContext = new Mock<RogueDbContext>();
            mockContext.Setup(c => c.Invoices).Returns(mockSet.Object);

            var repo = new InvoiceRepo(mockContext.Object);

            // Act
            var approvedInvoices = await repo.GetApprovedInvoicesOverAmountAsync(750m);

            // Assert
            approvedInvoices.Should().HaveCount(1);
            approvedInvoices[0].TotalAmount.Should().Be(1500m);
        }
    }
}
```

## 2. Test Data Builders with AutoFixture

### AutoFixture Setup and Customization

```csharp
using AutoFixture;
using AutoFixture.Xunit2;
using Xunit;

namespace Rogue.API.Tests.Advanced
{
    public class AutoFixtureTests
    {
        private readonly IFixture _fixture;

        public AutoFixtureTests()
        {
            _fixture = new Fixture();

            // Customize default behavior
            _fixture.Behaviors.Remove(new ThrowingRecursionBehavior());
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());

            // Configure value ranges
            _fixture.Customize<Invoice>(c => c
                .With(i => i.TotalAmount, () => _fixture.Create<decimal>() % 10000)
                .With(i => i.InvoiceDate, () => DateTime.UtcNow.AddDays(-30))
                .With(i => i.DueDate, () => DateTime.UtcNow.AddDays(30))
                .With(i => i.Status, "Pending")
                .Without(i => i.ApprovedBy) // Null for pending invoices
                .Without(i => i.ApprovedAt));
        }

        [Fact]
        public void CreateInvoice_WithAutoFixture_GeneratesValidData()
        {
            // Arrange
            var invoice = _fixture.Create<Invoice>();

            // Assert: AutoFixture created valid test data
            invoice.Should().NotBeNull();
            invoice.InvoiceNumber.Should().NotBeNullOrEmpty();
            invoice.TotalAmount.Should().BeGreaterThan(0);
            invoice.InvoiceDate.Should().BeBefore(DateTime.UtcNow);
            invoice.Status.Should().Be("Pending");
        }

        [Theory, AutoData] // AutoData attribute uses AutoFixture
        public async Task CalculateInvoiceTotal_WithGeneratedLineItems_ReturnsCorrectSum(
            List<InvoiceLineItem> lineItems) // AutoFixture generates random line items
        {
            // Arrange
            var service = new InvoiceCalculationService();

            // Act
            var total = service.CalculateTotal(lineItems);

            // Assert
            var expectedTotal = lineItems.Sum(li => li.Quantity * li.UnitPrice);
            total.Should().Be(expectedTotal);
        }

        [Theory]
        [InlineAutoData("Approved")]
        [InlineAutoData("Rejected")]
        [InlineAutoData("Pending")]
        public async Task UpdateInvoiceStatus_WithVariousStatuses_UpdatesCorrectly(
            string status,
            Invoice invoice, // AutoFixture generates this
            Mock<IInvoiceRepo> mockRepo) // AutoFixture generates mock
        {
            // Arrange
            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Invoice>())).ReturnsAsync(invoice);
            var service = new InvoiceService(mockRepo.Object);

            // Act
            invoice.Status = status;
            await service.UpdateStatusAsync(invoice.Id, status);

            // Assert
            mockRepo.Verify(r => r.UpdateAsync(It.Is<Invoice>(i => i.Status == status)), Times.Once);
        }
    }
}
```

### Custom Specimen Builders

```csharp
using AutoFixture;
using AutoFixture.Kernel;

namespace Rogue.API.Tests.Advanced.Builders
{
    // Custom builder for creating valid job tickets
    public class JobTicketSpecimenBuilder : ISpecimenBuilder
    {
        public object Create(object request, ISpecimenContext context)
        {
            if (request is Type type && type == typeof(JobTicket))
            {
                var jobTicket = new JobTicket
                {
                    Id = Guid.NewGuid(),
                    JobTicketNumber = $"JT-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                    Status = "Draft",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    TotalAmount = (decimal)(Random.Shared.NextDouble() * 10000),
                    IsActive = true,

                    // Ensure related entities are created
                    Project = context.Create<Project>(),
                    LineItems = context.CreateMany<JobTicketLineItem>(3).ToList()
                };

                return jobTicket;
            }

            return new NoSpecimen();
        }
    }

    // Usage
    public class JobTicketBuilderTests
    {
        [Fact]
        public void CreateJobTicket_WithCustomBuilder_GeneratesValidStructure()
        {
            // Arrange
            var fixture = new Fixture();
            fixture.Customizations.Add(new JobTicketSpecimenBuilder());

            // Act
            var jobTicket = fixture.Create<JobTicket>();

            // Assert
            jobTicket.Should().NotBeNull();
            jobTicket.JobTicketNumber.Should().MatchRegex(@"JT-\d{8}-\d{4}");
            jobTicket.Project.Should().NotBeNull();
            jobTicket.LineItems.Should().HaveCount(3);
            jobTicket.TotalAmount.Should().BeGreaterThan(0);
        }
    }
}
```

## 3. Parameterized Testing Patterns

### Theory with MemberData

```csharp
using Xunit;
using FluentAssertions;

namespace Rogue.API.Tests.Advanced
{
    public class ParameterizedTestsWithMemberData
    {
        // Define test cases as static data
        public static IEnumerable<object[]> InvoiceCalculationTestCases =>
            new List<object[]>
            {
                // quantity, unitPrice, taxRate, expectedTotal
                new object[] { 5, 100.00m, 0.0825m, 541.25m },
                new object[] { 10, 50.00m, 0.0825m, 541.25m },
                new object[] { 1, 1000.00m, 0.0m, 1000.00m },
                new object[] { 0, 100.00m, 0.0825m, 0.00m } // Edge case: zero quantity
            };

        [Theory]
        [MemberData(nameof(InvoiceCalculationTestCases))]
        public void CalculateInvoiceTotal_WithVariousInputs_ReturnsCorrectAmount(
            int quantity,
            decimal unitPrice,
            decimal taxRate,
            decimal expectedTotal)
        {
            // Arrange
            var service = new InvoiceCalculationService();

            // Act
            var total = service.Calculate(quantity, unitPrice, taxRate);

            // Assert
            total.Should().Be(expectedTotal);
        }

        // Complex test data with custom objects
        public static IEnumerable<object[]> JobTicketApprovalTestCases =>
            new List<object[]>
            {
                // jobTicketAmount, userRole, expectedApprovalStatus
                new object[] { 4999.99m, "Employee", "AutoApproved" },        // < $5K
                new object[] { 5000.00m, "Employee", "PendingManagerApproval" }, // $5K-$25K
                new object[] { 15000.00m, "Manager", "PendingManagerApproval" },
                new object[] { 25000.00m, "Manager", "PendingExecutiveApproval" }, // ≥ $25K
                new object[] { 50000.00m, "Executive", "PendingExecutiveApproval" }
            };

        [Theory]
        [MemberData(nameof(JobTicketApprovalTestCases))]
        public async Task SubmitJobTicketForApproval_WithDifferentAmountsAndRoles_RoutesCorrectly(
            decimal amount,
            string userRole,
            string expectedStatus)
        {
            // Arrange
            var service = new JobTicketApprovalService();
            var jobTicket = new JobTicket { TotalAmount = amount };
            var user = new User { Role = userRole };

            // Act
            var result = await service.SubmitForApprovalAsync(jobTicket, user);

            // Assert
            result.Status.Should().Be(expectedStatus);
        }
    }
}
```

### ClassData for Complex Test Cases

```csharp
using Xunit;
using System.Collections;

namespace Rogue.API.Tests.Advanced
{
    // Dedicated test data class
    public class InvoiceStatusTransitionTestData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            // Valid transitions
            yield return new object[] { "Draft", "PendingReview", true };
            yield return new object[] { "PendingReview", "Approved", true };
            yield return new object[] { "Approved", "Paid", true };

            // Invalid transitions
            yield return new object[] { "Draft", "Paid", false };
            yield return new object[] { "Approved", "Draft", false };
            yield return new object[] { "Paid", "PendingReview", false };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class InvoiceStatusTransitionTests
    {
        [Theory]
        [ClassData(typeof(InvoiceStatusTransitionTestData))]
        public async Task TransitionInvoiceStatus_WithVariousTransitions_ValidatesCorrectly(
            string fromStatus,
            string toStatus,
            bool isValid)
        {
            // Arrange
            var service = new InvoiceStatusTransitionService();
            var invoice = new Invoice { Status = fromStatus };

            // Act
            var result = await service.CanTransitionAsync(invoice, toStatus);

            // Assert
            result.Should().Be(isValid);
        }
    }
}
```

## 4. Custom Assertions with FluentAssertions

### Domain-Specific Assertion Extensions

```csharp
using FluentAssertions;
using FluentAssertions.Execution;
using FluentAssertions.Primitives;

namespace Rogue.API.Tests.Advanced.Assertions
{
    public static class InvoiceAssertionExtensions
    {
        public static InvoiceAssertions Should(this Invoice invoice)
        {
            return new InvoiceAssertions(invoice);
        }
    }

    public class InvoiceAssertions : ReferenceTypeAssertions<Invoice, InvoiceAssertions>
    {
        public InvoiceAssertions(Invoice subject) : base(subject) { }

        protected override string Identifier => "invoice";

        public AndConstraint<InvoiceAssertions> BeApproved(string because = "", params object[] becauseArgs)
        {
            Execute.Assertion
                .BecauseOf(because, becauseArgs)
                .ForCondition(Subject.Status == "Approved")
                .FailWith("Expected invoice to be approved{reason}, but status was {0}.", Subject.Status);

            Execute.Assertion
                .ForCondition(Subject.ApprovedBy != null)
                .FailWith("Expected invoice to have ApprovedBy set{reason}.");

            Execute.Assertion
                .ForCondition(Subject.ApprovedAt != null)
                .FailWith("Expected invoice to have ApprovedAt set{reason}.");

            return new AndConstraint<InvoiceAssertions>(this);
        }

        public AndConstraint<InvoiceAssertions> HaveCorrectTotal(string because = "", params object[] becauseArgs)
        {
            var calculatedTotal = Subject.LineItems.Sum(li => li.Amount);

            Execute.Assertion
                .BecauseOf(because, becauseArgs)
                .ForCondition(Subject.TotalAmount == calculatedTotal)
                .FailWith(
                    "Expected invoice total to be {0}{reason}, but found {1}.",
                    calculatedTotal,
                    Subject.TotalAmount);

            return new AndConstraint<InvoiceAssertions>(this);
        }

        public AndConstraint<InvoiceAssertions> HaveValidLineItems(string because = "", params object[] becauseArgs)
        {
            Execute.Assertion
                .BecauseOf(because, becauseArgs)
                .ForCondition(Subject.LineItems != null && Subject.LineItems.Any())
                .FailWith("Expected invoice to have line items{reason}.");

            foreach (var lineItem in Subject.LineItems)
            {
                Execute.Assertion
                    .ForCondition(lineItem.Quantity > 0)
                    .FailWith("Expected all line items to have positive quantity{reason}.");

                Execute.Assertion
                    .ForCondition(lineItem.UnitPrice > 0)
                    .FailWith("Expected all line items to have positive unit price{reason}.");

                Execute.Assertion
                    .ForCondition(lineItem.Amount == lineItem.Quantity * lineItem.UnitPrice)
                    .FailWith("Expected line item amount to equal quantity × unit price{reason}.");
            }

            return new AndConstraint<InvoiceAssertions>(this);
        }
    }

    // Usage example
    public class InvoiceCustomAssertionTests
    {
        [Fact]
        public async Task ApproveInvoice_WithValidInvoice_SetsAllApprovalFields()
        {
            // Arrange
            var service = new InvoiceApprovalService();
            var invoice = new Invoice
            {
                Status = "PendingReview",
                LineItems = new List<InvoiceLineItem>
                {
                    new InvoiceLineItem { Quantity = 5, UnitPrice = 100m, Amount = 500m }
                },
                TotalAmount = 500m
            };

            // Act
            await service.ApproveAsync(invoice, approvedByUserId: Guid.NewGuid());

            // Assert: Use custom assertions
            invoice.Should().BeApproved()
                .And.HaveCorrectTotal()
                .And.HaveValidLineItems();
        }
    }
}
```

## 5. Test Fixtures for Shared Setup

### Class Fixture (Shared Across Test Class)

```csharp
using Xunit;
using System;

namespace Rogue.API.Tests.Advanced.Fixtures
{
    // Fixture class - initialized once per test class
    public class DatabaseFixture : IDisposable
    {
        public RogueDbContext Context { get; private set; }

        public DatabaseFixture()
        {
            // Setup: Create in-memory database
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            Context = new RogueDbContext(options);

            // Seed test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            var customer = new Customer { Id = Guid.NewGuid(), Name = "Test Customer" };
            var project = new Project { Id = Guid.NewGuid(), CustomerId = customer.Id };

            Context.Customers.Add(customer);
            Context.Projects.Add(project);
            Context.SaveChanges();
        }

        public void Dispose()
        {
            Context?.Dispose();
        }
    }

    // Test class using fixture
    public class InvoiceRepositoryTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public InvoiceRepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GetInvoiceById_WithExistingInvoice_ReturnsInvoice()
        {
            // Arrange
            var repo = new InvoiceRepo(_fixture.Context);
            var invoice = new Invoice { Id = Guid.NewGuid() };
            _fixture.Context.Invoices.Add(invoice);
            await _fixture.Context.SaveChangesAsync();

            // Act
            var result = await repo.GetByIdAsync(invoice.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(invoice.Id);
        }
    }
}
```

### Collection Fixture (Shared Across Multiple Test Classes)

```csharp
using Xunit;

namespace Rogue.API.Tests.Advanced.Fixtures
{
    // Collection fixture - shared across multiple test classes
    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // No implementation needed
    }

    // Test class 1
    [Collection("Database collection")]
    public class InvoiceTests
    {
        private readonly DatabaseFixture _fixture;

        public InvoiceTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void Test1() { /* ... */ }
    }

    // Test class 2 - shares same database fixture instance
    [Collection("Database collection")]
    public class JobTicketTests
    {
        private readonly DatabaseFixture _fixture;

        public JobTicketTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void Test2() { /* ... */ }
    }
}
```

## 6. Testing Async/Await Code Thoroughly

### Testing Concurrent Operations

```csharp
using Xunit;
using System.Threading.Tasks;

namespace Rogue.API.Tests.Advanced
{
    public class ConcurrentAsyncTests
    {
        [Fact]
        public async Task ProcessInvoicesBatch_WithConcurrentRequests_HandlesCorrectly()
        {
            // Arrange
            var service = new InvoiceBatchProcessor();
            var invoiceIds = Enumerable.Range(1, 100)
                .Select(_ => Guid.NewGuid())
                .ToList();

            // Act: Process 100 invoices concurrently
            var tasks = invoiceIds.Select(id => service.ProcessInvoiceAsync(id));
            var results = await Task.WhenAll(tasks);

            // Assert
            results.Should().HaveCount(100);
            results.Should().OnlyContain(r => r.Success);
        }

        [Fact]
        public async Task QuickBooksSync_WithRateLimiting_RespectsLimits()
        {
            // Arrange
            var rateLimiter = new QuickBooksRateLimiter(maxRequestsPerMinute: 500);
            var service = new QuickBooksSyncService(rateLimiter);

            var stopwatch = Stopwatch.StartNew();

            // Act: Attempt 600 requests (should take >1 minute due to rate limiting)
            var tasks = Enumerable.Range(1, 600)
                .Select(_ => service.SyncInvoiceAsync(new Invoice()));

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            // Assert: Should take >60 seconds due to rate limit
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThan(60);
        }
    }
}
```

### Testing Cancellation Tokens

```csharp
using Xunit;
using System.Threading;

namespace Rogue.API.Tests.Advanced
{
    public class CancellationTokenTests
    {
        [Fact]
        public async Task LongRunningOperation_WhenCancelled_StopsGracefully()
        {
            // Arrange
            var service = new LongRunningJobService();
            var cts = new CancellationTokenSource();

            // Act: Start long operation, cancel after 500ms
            var task = service.ProcessLargeDatasetAsync(cts.Token);
            await Task.Delay(500);
            cts.Cancel();

            // Assert: Should throw OperationCanceledException
            await Assert.ThrowsAsync<OperationCanceledException>(() => task);
        }

        [Fact]
        public async Task QuickBooksFullSync_WithTimeout_CancelsAfterTimeout()
        {
            // Arrange
            var service = new QuickBooksFullSyncService();
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5)); // 5 second timeout

            // Act & Assert
            await Assert.ThrowsAsync<OperationCanceledException>(
                () => service.PerformFullSyncAsync("realm-id", cts.Token));
        }
    }
}
```

## 7. Test Organization Strategies

### Organizing Tests by Feature

```
Rogue.API.Tests/
├── Features/
│   ├── Invoicing/
│   │   ├── InvoiceCreationTests.cs
│   │   ├── InvoiceApprovalTests.cs
│   │   ├── InvoiceCalculationTests.cs
│   │   └── InvoiceQuickBooksSyncTests.cs
│   ├── JobTickets/
│   │   ├── JobTicketCreationTests.cs
│   │   ├── JobTicketApprovalWorkflowTests.cs
│   │   └── JobTicketEquipmentValidationTests.cs
│   └── PurchaseOrders/
│       ├── PurchaseOrderCreationTests.cs
│       └── PurchaseOrderVendorApprovalTests.cs
└── Shared/
    ├── Fixtures/
    ├── Builders/
    └── Assertions/
```

### Base Test Classes for Reusability

```csharp
using Xunit;

namespace Rogue.API.Tests.Advanced.Base
{
    // Base test class with common setup
    public abstract class IntegrationTestBase : IAsyncLifetime
    {
        protected RogueDbContext Context { get; private set; }
        protected IMapper Mapper { get; private set; }

        public async Task InitializeAsync()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            Context = new RogueDbContext(options);

            // Setup AutoMapper
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<InvoiceMappingProfile>();
                cfg.AddProfile<JobTicketMappingProfile>();
            });
            Mapper = config.CreateMapper();

            // Seed common test data
            await SeedCommonDataAsync();
        }

        protected virtual async Task SeedCommonDataAsync()
        {
            // Override in derived classes for specific test data
            await Task.CompletedTask;
        }

        public async Task DisposeAsync()
        {
            await Context.DisposeAsync();
        }
    }

    // Derived test class
    public class InvoiceIntegrationTests : IntegrationTestBase
    {
        protected override async Task SeedCommonDataAsync()
        {
            // Invoice-specific test data
            Context.Customers.Add(new Customer { Id = Guid.NewGuid(), Name = "Test Customer" });
            await Context.SaveChangesAsync();
        }

        [Fact]
        public async Task CreateInvoice_WithValidData_PersistsToDatabase()
        {
            // Arrange
            var repo = new InvoiceRepo(Context, Mapper);

            // Act
            var invoice = new Invoice { /* ... */ };
            await repo.AddAsync(invoice);

            // Assert
            var saved = await Context.Invoices.FindAsync(invoice.Id);
            saved.Should().NotBeNull();
        }
    }
}
```

## Best Practices

### 1. Use SetupSequence for Retry Logic Testing
```csharp
// ✅ CORRECT: Test retry behavior with progressive failures
mockClient.SetupSequence(c => c.CallApi())
    .ThrowsAsync(new Exception("Transient error"))
    .ThrowsAsync(new Exception("Transient error"))
    .ReturnsAsync(successResult);
```

### 2. Capture Arguments for Complex Validation
```csharp
// ✅ CORRECT: Capture and validate complex objects
Invoice capturedInvoice = null;
mockRepo.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
    .Callback<Invoice>(i => capturedInvoice = i);

// ... later ...
capturedInvoice.TotalAmount.Should().Be(expectedTotal);
```

### 3. Use AutoFixture for Test Data Generation
```csharp
// ✅ CORRECT: AutoFixture generates randomized test data
[Theory, AutoData]
public void Method_WithRandomData_WorksCorrectly(Invoice invoice, List<LineItem> items)
{
    // Test with generated data
}
```

### 4. Create Custom Assertions for Readability
```csharp
// ✅ CORRECT: Custom assertion improves readability
invoice.Should().BeApproved().And.HaveCorrectTotal();

// ❌ WRONG: Manual assertions are verbose
invoice.Status.Should().Be("Approved");
invoice.ApprovedBy.Should().NotBeNull();
invoice.TotalAmount.Should().Be(calculatedTotal);
```

### 5. Use Fixtures for Expensive Setup
```csharp
// ✅ CORRECT: Share expensive database setup across tests
public class MyTests : IClassFixture<DatabaseFixture>
{
    // Database created once, reused for all tests
}
```

## Related Skills
- testing-strategies (basic testing patterns)
- dotnet-performance-patterns (async/await testing)
- api-integration-resilience (testing retry logic)

## References
- [xUnit Documentation](https://xunit.net/)
- [Moq Documentation](https://github.com/moq/moq4)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [AutoFixture Documentation](https://autofixture.github.io/)

---

**Version:** 1.0.0
**Last Updated:** 2025-11-18
**Applies To:** SoloManager Testing Infrastructure
