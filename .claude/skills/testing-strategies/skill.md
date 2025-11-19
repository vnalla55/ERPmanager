---
name: testing-strategies
version: 1.0.0
category: testing/quality
tags: [xunit, integration-testing, tdd, test-automation, webapplicationfactory]
description: Comprehensive testing strategies for SoloManager including xUnit patterns, integration testing with WebApplicationFactory, mocking, and TDD workflows. Use when implementing test-driven development, writing unit tests, creating integration tests, or establishing testing best practices for .NET 6 applications.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager .NET 6.0 Testing Infrastructure
related_agents: [tdd-specialist, test-automator]
related_skills: [dotnet-performance-patterns]
---

# Testing Strategies for SoloManager

## Overview
Comprehensive testing strategies and patterns for SoloManager construction management system using xUnit, WebApplicationFactory, and modern .NET 6 testing practices.

## When to Use This Skill
- Implementing test-driven development (TDD) workflows
- Writing unit tests for controllers, services, and repositories
- Creating integration tests with real database
- Testing async/await code patterns
- Mocking external dependencies (QuickBooks, Bill.com)
- Establishing 95%+ code coverage goals

## Testing Pyramid for SoloManager

```
      E2E Tests (6%)
     /              \
    Integration (27%)
   /                  \
  Unit Tests (67%)
```

**Coverage Requirements:**
- MANDATORY: 95%+ overall code coverage
- 100% coverage for critical paths (authentication, invoicing, payments)
- All edge cases tested
- All error paths tested

## Unit Testing Patterns

### 1. xUnit Test Structure

```csharp
using Xunit;
using FluentAssertions;
using Moq;

namespace Rogue.API.Tests.Controllers
{
    public class InvoiceControllerTests
    {
        // ✅ PATTERN: Arrange-Act-Assert (AAA)
        [Fact]
        public async Task GetInvoice_WithValidId_ReturnsOkResult()
        {
            // Arrange
            var mockRepo = new Mock<IInvoiceRepo>();
            mockRepo.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Invoice { Id = 1, InvoiceNumber = "INV-001" });

            var controller = new InvoiceController(mockRepo.Object, Mock.Of<ILogger<InvoiceController>>());

            // Act
            var result = await controller.GetInvoice(1);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
        }

        // ✅ PATTERN: Theory for parameterized tests
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MaxValue)]
        public async Task GetInvoice_WithInvalidId_ReturnsNotFound(int invalidId)
        {
            // Arrange
            var mockRepo = new Mock<IInvoiceRepo>();
            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Invoice)null);

            var controller = new InvoiceController(mockRepo.Object, Mock.Of<ILogger<InvoiceController>>());

            // Act
            var result = await controller.GetInvoice(invalidId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }
    }
}
```

### 2. Integration Testing with WebApplicationFactory

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    public class InvoiceIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public InvoiceIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Use in-memory database for testing
                    services.AddDbContext<RogueDbContext>(options =>
                        options.UseInMemoryDatabase("TestDb"));
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetInvoice_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/invoice/1");

            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal("application/json; charset=utf-8",
                response.Content.Headers.ContentType.ToString());
        }
    }
}
```

### 3. Testing Async Code

```csharp
[Fact]
public async Task ProcessInvoiceAsync_WhenSuccessful_ReturnsInvoiceId()
{
    // Arrange
    var service = new InvoiceService(_mockRepo.Object);

    // Act
    var invoiceId = await service.ProcessInvoiceAsync(new Invoice());

    // Assert
    invoiceId.Should().BeGreaterThan(0);
    _mockRepo.Verify(r => r.AddAsync(It.IsAny<Invoice>()), Times.Once);
}
```

## Test Organization

```
Rogue.API.Tests/
├── Unit/
│   ├── Controllers/
│   │   ├── InvoiceControllerTests.cs
│   │   ├── JobTicketControllerTests.cs
│   │   └── PurchaseOrderControllerTests.cs
│   ├── Services/
│   │   ├── InvoiceServiceTests.cs
│   │   └── JobTicketServiceTests.cs
│   └── Repositories/
│       └── InvoiceRepoTests.cs
├── Integration/
│   ├── InvoiceIntegrationTests.cs
│   ├── JobTicketIntegrationTests.cs
│   └── AuthenticationIntegrationTests.cs
├── E2E/
│   ├── InvoiceWorkflowTests.cs
│   └── JobTicketWorkflowTests.cs
└── Helpers/
    ├── TestDataBuilder.cs
    └── MockHelpers.cs
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Run specific test class
dotnet test --filter "FullyQualifiedName~InvoiceControllerTests"

# Run in watch mode
dotnet watch test
```

## Best Practices

1. ✅ Follow AAA pattern (Arrange-Act-Assert)
2. ✅ One assertion per test (or related assertions)
3. ✅ Use descriptive test names (MethodName_Scenario_ExpectedResult)
4. ✅ Use Theory for parameterized tests
5. ✅ Mock external dependencies
6. ✅ Use FluentAssertions for readable assertions
7. ✅ Test both success and failure paths
8. ✅ Test edge cases and boundaries

## Related Skills
- dotnet-performance-patterns (async/await testing)
- api-integration-resilience (testing resilience policies)

---

**Version:** 1.0.0
**Last Updated:** 2025-11-18
**Applies To:** SoloManager Testing Infrastructure
