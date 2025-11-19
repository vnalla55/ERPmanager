# SoloManager Integration Testing Guide

**Last Updated:** 2025-11-18

## Overview

This guide provides comprehensive patterns and best practices for writing integration tests in SoloManager. Integration tests verify the entire stack: HTTP request → controller → service → repository → database → response.

**Key Characteristics:**
- Test real database interactions (or test containers for isolation)
- Verify HTTP requests and responses end-to-end
- Include JWT authentication and authorization
- Test business logic workflows
- Validate database state after operations

**Current Status:**
- Test Framework: xUnit 2.4.1
- WebApplicationFactory for in-memory host
- Real database: `SoloManager_Dev` (can be replaced with test database)
- Location: `Rogue.API.Tests/Integration/`

---

## Table of Contents

1. [Test Architecture & Organization](#test-architecture--organization)
2. [Base Class Setup](#base-class-setup)
3. [Integration Test Examples](#integration-test-examples)
4. [JWT Authentication in Tests](#jwt-authentication-in-tests)
5. [Test Data Management](#test-data-management)
6. [Database Verification](#database-verification)
7. [Best Practices](#best-practices)
8. [Common Patterns](#common-patterns)

---

## Test Architecture & Organization

### Directory Structure

```
Rogue.API.Tests/
├── Integration/
│   ├── Base/
│   │   ├── IntegrationTestBase.cs          # Base class for all integration tests
│   │   ├── TestDataBuilder.cs              # Builder pattern for test data
│   │   └── TestAuthenticationHelper.cs     # JWT token generation
│   ├── Controllers/
│   │   ├── JobTicketControllerTests.cs
│   │   ├── InvoiceControllerTests.cs
│   │   ├── PurchaseOrderControllerTests.cs
│   │   └── ...
│   ├── Workflows/
│   │   ├── JobTicketApprovalWorkflowTests.cs
│   │   ├── InvoiceGenerationWorkflowTests.cs
│   │   └── PurchaseOrderApprovalWorkflowTests.cs
│   └── Fixtures/
│       ├── SampleCustomers.cs
│       ├── SampleProjects.cs
│       └── SampleUsers.cs
├── LoginIntegrationTests.cs                 # Existing login tests
└── LoginDiagnosticTest.cs                   # Existing diagnostic tests
```

### Test Organization by Feature

**Approach 1: Group by Controller**
```
JobTicketControllerTests.cs
  - CreateJobTicketTests
  - UpdateJobTicketTests
  - ApproveJobTicketTests
  - DeleteJobTicketTests
```

**Approach 2: Group by Workflow**
```
JobTicketApprovalWorkflowTests.cs
  - Create job ticket
  - Update purchase order quantities
  - Generate approval request
  - Approve job ticket
  - Verify purchase order status updated
```

**RECOMMENDED:** Use Approach 2 (workflow-based) for SoloManager because:
- Tests complex multi-step business logic
- Better reflects real user workflows
- Catches integration issues across multiple controllers/repositories
- More maintainable for construction domain

---

## Base Class Setup

### IntegrationTestBase.cs

```csharp
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API;
using Rogue.API.Data;
using Xunit;

namespace Rogue.API.Tests.Integration.Base
{
    /// <summary>
    /// Base class for all integration tests in SoloManager.
    /// Provides WebApplicationFactory, DbContext access, and JWT token generation.
    /// </summary>
    public abstract class IntegrationTestBase : IClassFixture<WebApplicationFactory<Startup>>, IAsyncLifetime
    {
        protected readonly WebApplicationFactory<Startup> _factory;
        protected HttpClient _client;
        protected RogueDbContext _dbContext;
        protected readonly TestAuthenticationHelper _authHelper;

        public IntegrationTestBase(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
            _authHelper = new TestAuthenticationHelper();
        }

        /// <summary>
        /// Initializes resources before each test runs (xUnit IAsyncLifetime).
        /// Creates fresh HttpClient and DbContext.
        /// </summary>
        public virtual async Task InitializeAsync()
        {
            _client = _factory.CreateClient();
            
            // Create new scope for DbContext
            using (var scope = _factory.Services.CreateScope())
            {
                _dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
                await _dbContext.Database.EnsureCreatedAsync();
            }
        }

        /// <summary>
        /// Cleans up resources after each test (xUnit IAsyncLifetime).
        /// Does NOT delete test data - preserve for debugging.
        /// </summary>
        public virtual async Task DisposeAsync()
        {
            _client?.Dispose();
            
            // Don't dispose DbContext here - keep transaction context
            await Task.CompletedTask;
        }

        /// <summary>
        /// Gets DbContext from DI container (creates new scope).
        /// Use this to query database state after operations.
        /// </summary>
        protected RogueDbContext GetDbContext()
        {
            var scope = _factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        }

        /// <summary>
        /// Executes HTTP POST and deserializes response.
        /// Automatically includes JWT token if userId provided.
        /// </summary>
        protected async Task<T> PostAsync<T>(
            string endpoint,
            object request,
            Guid? userId = null,
            Dictionary<string, string> additionalHeaders = null)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(request),
                Encoding.UTF8,
                "application/json");

            if (userId.HasValue)
            {
                var token = _authHelper.GenerateToken(userId.Value, "TestUser");
                _client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                {
                    _client.DefaultRequestHeaders.Add(header.Key, header.Value);
                }
            }

            var response = await _client.PostAsync(endpoint, content);
            var responseString = await response.Content.ReadAsStringAsync();
            
            return JsonSerializer.Deserialize<T>(responseString);
        }

        /// <summary>
        /// Executes HTTP GET and deserializes response.
        /// </summary>
        protected async Task<T> GetAsync<T>(
            string endpoint,
            Guid? userId = null)
        {
            if (userId.HasValue)
            {
                var token = _authHelper.GenerateToken(userId.Value, "TestUser");
                _client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _client.GetAsync(endpoint);
            var responseString = await response.Content.ReadAsStringAsync();
            
            return JsonSerializer.Deserialize<T>(responseString);
        }

        /// <summary>
        /// Executes HTTP PUT and deserializes response.
        /// </summary>
        protected async Task<T> PutAsync<T>(
            string endpoint,
            object request,
            Guid? userId = null)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(request),
                Encoding.UTF8,
                "application/json");

            if (userId.HasValue)
            {
                var token = _authHelper.GenerateToken(userId.Value, "TestUser");
                _client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _client.PutAsync(endpoint, content);
            var responseString = await response.Content.ReadAsStringAsync();
            
            return JsonSerializer.Deserialize<T>(responseString);
        }

        /// <summary>
        /// Executes HTTP DELETE.
        /// </summary>
        protected async Task<HttpResponseMessage> DeleteAsync(
            string endpoint,
            Guid? userId = null)
        {
            if (userId.HasValue)
            {
                var token = _authHelper.GenerateToken(userId.Value, "TestUser");
                _client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            return await _client.DeleteAsync(endpoint);
        }

        /// <summary>
        /// Waits for database to be available and verified.
        /// Call before any database operations in tests.
        /// </summary>
        protected async Task<bool> VerifyDatabaseAsync()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
                return await context.Database.CanConnectAsync();
            }
        }
    }
}
```

### TestAuthenticationHelper.cs

```csharp
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Rogue.API.Tests.Integration.Base
{
    /// <summary>
    /// Generates valid JWT tokens for testing authenticated endpoints.
    /// Matches the token generation in SoloManager's JWT configuration.
    /// </summary>
    public class TestAuthenticationHelper
    {
        // IMPORTANT: This must match the key used in Startup.cs JWT configuration
        // For testing, use a simple symmetric key
        private const string JwtKey = "your-256-bit-secret-key-for-testing-purposes-only";
        private const string JwtIssuer = "SoloManager.API";
        private const string JwtAudience = "SoloManager.Clients";

        /// <summary>
        /// Generates a valid JWT token with user claims.
        /// Valid for 1 hour by default.
        /// </summary>
        public string GenerateToken(
            Guid userId,
            string userName,
            string email = "test@example.com",
            List<string> roles = null,
            int expirationHours = 1)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(JwtKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Email, email),
                new Claim("UserId", userId.ToString()),  // SoloManager custom claim
            };

            // Add roles to claims
            if (roles != null && roles.Count > 0)
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            else
            {
                // Default role for testing
                claims.Add(new Claim(ClaimTypes.Role, "Employee"));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(expirationHours),
                Issuer = JwtIssuer,
                Audience = JwtAudience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Generates a token with specific roles (Admin, Supervisor, Approver, etc.)
        /// </summary>
        public string GenerateAdminToken(Guid userId, string userName = "AdminUser")
        {
            return GenerateToken(userId, userName, roles: new List<string> { "Admin", "Supervisor", "Approver" });
        }

        /// <summary>
        /// Generates a token with Supervisor role.
        /// </summary>
        public string GenerateSupervisorToken(Guid userId, string userName = "SupervisorUser")
        {
            return GenerateToken(userId, userName, roles: new List<string> { "Supervisor", "Approver" });
        }

        /// <summary>
        /// Generates a token with Employee role (default).
        /// </summary>
        public string GenerateEmployeeToken(Guid userId, string userName = "EmployeeUser")
        {
            return GenerateToken(userId, userName, roles: new List<string> { "Employee" });
        }

        /// <summary>
        /// Generates a token with Vendor role.
        /// </summary>
        public string GenerateVendorToken(Guid userId, string userName = "VendorUser")
        {
            return GenerateToken(userId, userName, roles: new List<string> { "Vendor" });
        }

        /// <summary>
        /// Extracts claims from a JWT token (for debugging/validation).
        /// </summary>
        public Dictionary<string, string> ExtractClaims(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);
            var claims = new Dictionary<string, string>();

            foreach (var claim in jwtToken.Claims)
            {
                claims[claim.Type] = claim.Value;
            }

            return claims;
        }
    }
}
```

### TestDataBuilder.cs

```csharp
using System;
using System.Collections.Generic;
using Rogue.Common.Models;

namespace Rogue.API.Tests.Integration.Base
{
    /// <summary>
    /// Builder pattern for creating test data.
    /// Provides fluent API for constructing complex objects.
    /// </summary>
    public class TestDataBuilder
    {
        private readonly JobTicketViewModel _jobTicket;
        private readonly CustomerViewModel _customer;
        private readonly PurchaseOrderViewModel _purchaseOrder;

        public TestDataBuilder()
        {
            _jobTicket = CreateDefaultJobTicket();
            _customer = CreateDefaultCustomer();
            _purchaseOrder = CreateDefaultPurchaseOrder();
        }

        // JobTicket Builder Methods
        public TestDataBuilder WithJobTicketId(Guid id)
        {
            _jobTicket.JobTicketId = id;
            return this;
        }

        public TestDataBuilder WithJobTicketNo(string no)
        {
            _jobTicket.JobTicketNo = no;
            return this;
        }

        public TestDataBuilder WithJobDate(DateTime date)
        {
            _jobTicket.JobDate = date;
            return this;
        }

        public TestDataBuilder WithCustomerId(long customerId)
        {
            _jobTicket.CustomerId = customerId;
            return this;
        }

        public TestDataBuilder WithBranchLocationId(long branchId)
        {
            _jobTicket.BranchLocationId = branchId;
            return this;
        }

        public TestDataBuilder WithTotalAmount(decimal amount)
        {
            _jobTicket.TotalJobTicketAmount = amount;
            return this;
        }

        public JobTicketViewModel BuildJobTicket()
        {
            return _jobTicket;
        }

        // Customer Builder Methods
        public TestDataBuilder WithCustomerName(string name)
        {
            _customer.CustomerName = name;
            return this;
        }

        public TestDataBuilder WithCustomerCity(string city)
        {
            _customer.City = city;
            return this;
        }

        public CustomerViewModel BuildCustomer()
        {
            return _customer;
        }

        // PurchaseOrder Builder Methods
        public TestDataBuilder WithPurchaseOrderNo(string poNo)
        {
            _purchaseOrder.PurchaseOrderNo = poNo;
            return this;
        }

        public TestDataBuilder WithPurchaseOrderAmount(decimal amount)
        {
            _purchaseOrder.TotalAmount = amount;
            return this;
        }

        public PurchaseOrderViewModel BuildPurchaseOrder()
        {
            return _purchaseOrder;
        }

        // Default Factory Methods
        private JobTicketViewModel CreateDefaultJobTicket()
        {
            return new JobTicketViewModel
            {
                JobTicketId = Guid.NewGuid(),
                JobTicketNo = $"JT-{DateTime.UtcNow.Ticks}",
                JobDate = DateTime.UtcNow,
                CustomerId = 1,
                BranchLocationId = 1,
                LeaseLocationId = Guid.NewGuid(),
                CustomerForemanId = Guid.NewGuid(),
                TotalJobTicketAmount = 1000.00m,
                IsSaveAsDraft = false,
                ApprovedStatus = 0, // Pending
                CreatedBy = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow
            };
        }

        private CustomerViewModel CreateDefaultCustomer()
        {
            return new CustomerViewModel
            {
                CustomerId = 1,
                CustomerName = "Test Customer",
                City = "TestCity",
                State = "TX",
                ZipCode = "12345"
            };
        }

        private PurchaseOrderViewModel CreateDefaultPurchaseOrder()
        {
            return new PurchaseOrderViewModel
            {
                PurchaseOrderId = Guid.NewGuid(),
                PurchaseOrderNo = $"PO-{DateTime.UtcNow.Ticks}",
                TotalAmount = 5000.00m,
                CreatedDate = DateTime.UtcNow
            };
        }
    }
}
```

---

## Integration Test Examples

### Example 1: Create Job Ticket

```csharp
using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Rogue.API.Tests.Integration.Base;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Integration.Controllers
{
    [Trait("Category", "Integration")]
    public class JobTicketCreateTests : IntegrationTestBase
    {
        public JobTicketCreateTests(WebApplicationFactory<Startup> factory) 
            : base(factory)
        {
        }

        [Fact(DisplayName = "Create job ticket with valid data should return 200 and inserted record")]
        public async Task CreateJobTicket_ValidData_ReturnsOkAndInsertsToDatabase()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var userId = Guid.NewGuid();
            var builder = new TestDataBuilder();
            var jobTicketRequest = builder
                .WithJobTicketNo("JT-TEST-001")
                .WithJobDate(DateTime.UtcNow)
                .WithCustomerId(1)
                .WithBranchLocationId(1)
                .WithTotalAmount(1500.00m)
                .BuildJobTicket();

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/JobTicket/Save",
                jobTicketRequest,
                userId: userId);

            // Assert - Response
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.OK, response.Code);
            Assert.NotNull(response.Data);

            // Assert - Database Verification
            using (var dbContext = GetDbContext())
            {
                var savedJobTicket = await dbContext.JobTickets.FindAsync(jobTicketRequest.JobTicketId);
                Assert.NotNull(savedJobTicket);
                Assert.Equal("JT-TEST-001", savedJobTicket.JobTicketNo);
                Assert.Equal(1500.00m, savedJobTicket.TotalJobTicketAmount);
                Assert.Equal(userId, savedJobTicket.CreatedBy);
                Assert.NotEqual(default(DateTime), savedJobTicket.CreatedDate);
            }
        }

        [Fact(DisplayName = "Create job ticket with invalid customer ID should return 400")]
        public async Task CreateJobTicket_InvalidCustomerId_ReturnsBadRequest()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var userId = Guid.NewGuid();
            var builder = new TestDataBuilder();
            var jobTicketRequest = builder
                .WithCustomerId(-1)  // Invalid ID
                .BuildJobTicket();

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/JobTicket/Save",
                jobTicketRequest,
                userId: userId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.BadRequest, response.Code);
            Assert.Contains("InvalidInputValues", response.Message);
        }

        [Fact(DisplayName = "Create duplicate job ticket should return 208 AlreadyReported")]
        public async Task CreateJobTicket_DuplicateNo_ReturnsAlreadyReported()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var userId = Guid.NewGuid();
            var jobTicketNo = "JT-DUPLICATE-001";
            
            var builder = new TestDataBuilder();
            var jobTicketRequest1 = builder
                .WithJobTicketNo(jobTicketNo)
                .BuildJobTicket();

            // Create first job ticket
            var response1 = await PostAsync<ApiResponseModel>(
                "/JobTicket/Save",
                jobTicketRequest1,
                userId: userId);
            Assert.Equal((int)HttpStatusCode.OK, response1.Code);

            // Act - Create duplicate
            var jobTicketRequest2 = builder
                .WithJobTicketId(Guid.NewGuid())  // Different ID
                .WithJobTicketNo(jobTicketNo)     // Same number
                .BuildJobTicket();

            var response2 = await PostAsync<ApiResponseModel>(
                "/JobTicket/Save",
                jobTicketRequest2,
                userId: userId);

            // Assert
            Assert.Equal((int)HttpStatusCode.AlreadyReported, response2.Code);
        }

        [Fact(DisplayName = "Create job ticket without authentication should return 401")]
        public async Task CreateJobTicket_NoAuthentication_ReturnsUnauthorized()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var builder = new TestDataBuilder();
            var jobTicketRequest = builder.BuildJobTicket();

            // Act - No userId means no JWT token
            var response = await PostAsync<ApiResponseModel>(
                "/JobTicket/Save",
                jobTicketRequest,
                userId: null);  // No auth

            // Assert
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.Unauthorized, response.Code);
        }
    }
}
```

### Example 2: List Invoices with Filtering and Paging

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Rogue.API.Tests.Integration.Base;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Integration.Controllers
{
    [Trait("Category", "Integration")]
    public class InvoiceListTests : IntegrationTestBase
    {
        public InvoiceListTests(WebApplicationFactory<Startup> factory) 
            : base(factory)
        {
        }

        [Fact(DisplayName = "Get all invoices with pagination should return paged results")]
        public async Task GetAllInvoices_WithPagination_ReturnsPagedResults()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var userId = Guid.NewGuid();

            var searchRequest = new SearchRequestModel
            {
                PageSize = 10,
                PageNumber = 1,
                SortBy = "InvoiceDate",
                SortOrder = "DESC"
            };

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/Invoice/GetAllInvoices",
                searchRequest,
                userId: userId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.OK, response.Code);
            
            var invoiceList = response.Data as List<InvoiceViewModel>;
            Assert.NotNull(invoiceList);
            Assert.True(invoiceList.Count <= 10, "Should not exceed page size");
        }

        [Fact(DisplayName = "Get invoices filtered by customer should return only customer invoices")]
        public async Task GetInvoices_FilterByCustomer_ReturnsFilteredResults()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var userId = Guid.NewGuid();
            var targetCustomerId = 1L;

            var searchRequest = new SearchRequestModel
            {
                PageSize = 100,
                PageNumber = 1,
                FilterBy = "CustomerId",
                FilterValue = targetCustomerId.ToString()
            };

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/Invoice/GetAllInvoices",
                searchRequest,
                userId: userId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.OK, response.Code);
            
            var invoiceList = response.Data as List<InvoiceViewModel>;
            Assert.NotNull(invoiceList);
            Assert.True(invoiceList.All(i => i.CustomerId == targetCustomerId),
                "All invoices should belong to the specified customer");
        }

        [Fact(DisplayName = "Get invoices with date range filter should return invoices in range")]
        public async Task GetInvoices_FilterByDateRange_ReturnsInvoicesInRange()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var userId = Guid.NewGuid();
            var startDate = DateTime.UtcNow.AddMonths(-1);
            var endDate = DateTime.UtcNow;

            var searchRequest = new SearchRequestModel
            {
                PageSize = 100,
                PageNumber = 1,
                FilterBy = "DateRange",
                FilterValue = $"{startDate:yyyy-MM-dd}|{endDate:yyyy-MM-dd}"
            };

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/Invoice/GetAllInvoices",
                searchRequest,
                userId: userId);

            // Assert
            Assert.NotNull(response);
            
            if (response.Code == (int)HttpStatusCode.OK && response.Data is List<InvoiceViewModel> invoices)
            {
                Assert.True(invoices.All(i => i.InvoiceDate >= startDate && i.InvoiceDate <= endDate),
                    "All invoices should be within the specified date range");
            }
        }

        [Fact(DisplayName = "Get invoices with no records should return NotFound")]
        public async Task GetInvoices_NoRecords_ReturnsNotFound()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var userId = Guid.NewGuid();

            var searchRequest = new SearchRequestModel
            {
                FilterBy = "InvoiceNo",
                FilterValue = "NONEXISTENT-99999"  // Invoice that doesn't exist
            };

            // Act
            var response = await PostAsync<ApiResponseModel>(
                "/Invoice/GetAllInvoices",
                searchRequest,
                userId: userId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal((int)HttpStatusCode.NotFound, response.Code);
        }
    }
}
```

### Example 3: Approval Workflow (PurchaseOrder)

```csharp
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Rogue.API.Tests.Integration.Base;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Integration.Workflows
{
    [Trait("Category", "Integration")]
    public class PurchaseOrderApprovalWorkflowTests : IntegrationTestBase
    {
        public PurchaseOrderApprovalWorkflowTests(WebApplicationFactory<Startup> factory) 
            : base(factory)
        {
        }

        [Fact(DisplayName = "Complete PO approval workflow: Create -> Submit -> Approve -> Verify status")]
        public async Task POApprovalWorkflow_CompleteFlow_UpdatesStatusCorrectly()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var supervisorId = Guid.NewGuid();
            var approverId = Guid.NewGuid();
            
            var builder = new TestDataBuilder();
            var poRequest = builder
                .WithPurchaseOrderNo("PO-WORKFLOW-001")
                .WithPurchaseOrderAmount(50000.00m)
                .BuildPurchaseOrder();

            // Act 1: Create Purchase Order
            var createResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Save",
                poRequest,
                userId: supervisorId);

            Assert.Equal((int)HttpStatusCode.OK, createResponse.Code);
            var createdPO = createResponse.Data as PurchaseOrderViewModel;
            Assert.NotNull(createdPO);
            var poId = createdPO.PurchaseOrderId;

            // Verify initial status is Draft
            using (var dbContext = GetDbContext())
            {
                var po = await dbContext.PurchaseOrders.FindAsync(poId);
                Assert.Equal((int)ApprovedStatusEnum.Draft, po.ApprovedStatus);
            }

            // Act 2: Submit for Approval
            var submitRequest = new ApproveRejectViewModel
            {
                Id = poId,
                ApprovedStatus = (int)ApprovedStatusEnum.Submitted
            };

            var submitResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/SubmitForApproval",
                submitRequest,
                userId: supervisorId);

            Assert.Equal((int)HttpStatusCode.OK, submitResponse.Code);

            // Verify status changed to Submitted
            using (var dbContext = GetDbContext())
            {
                var po = await dbContext.PurchaseOrders.FindAsync(poId);
                Assert.Equal((int)ApprovedStatusEnum.Submitted, po.ApprovedStatus);
            }

            // Act 3: Approve PurchaseOrder (by approver with Approver role)
            var approveRequest = new ApproveRejectViewModel
            {
                Id = poId,
                ApprovedStatus = (int)ApprovedStatusEnum.Approved
            };

            var token = _authHelper.GenerateAdminToken(approverId, "ApproverUser");
            _client.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var approveResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Approve",
                approveRequest,
                userId: approverId);

            Assert.Equal((int)HttpStatusCode.OK, approveResponse.Code);

            // Assert: Verify final status and audit trail
            using (var dbContext = GetDbContext())
            {
                var po = await dbContext.PurchaseOrders.FindAsync(poId);
                Assert.Equal((int)ApprovedStatusEnum.Approved, po.ApprovedStatus);
                Assert.Equal(approverId, po.ApprovedBy);
                Assert.NotEqual(default(DateTime), po.ApprovedDate);
            }
        }

        [Fact(DisplayName = "Reject PO with reason should save rejection reason and update status")]
        public async Task POApprovalWorkflow_Reject_SavesReasonAndUpdatesStatus()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var supervisorId = Guid.NewGuid();
            var approverId = Guid.NewGuid();
            var rejectionReason = "Budget exceeded for this quarter";

            var builder = new TestDataBuilder();
            var poRequest = builder.BuildPurchaseOrder();

            // Create and submit PO
            var createResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Save",
                poRequest,
                userId: supervisorId);

            var poId = (createResponse.Data as PurchaseOrderViewModel).PurchaseOrderId;

            // Act: Reject with reason
            var rejectRequest = new ApproveRejectViewModel
            {
                Id = poId,
                ApprovedStatus = (int)ApprovedStatusEnum.Rejected,
                RejectReason = rejectionReason
            };

            var rejectResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Reject",
                rejectRequest,
                userId: approverId);

            // Assert
            Assert.Equal((int)HttpStatusCode.OK, rejectResponse.Code);

            using (var dbContext = GetDbContext())
            {
                var po = await dbContext.PurchaseOrders.FindAsync(poId);
                Assert.Equal((int)ApprovedStatusEnum.Rejected, po.ApprovedStatus);
                Assert.Equal(rejectionReason, po.RejectReason);
            }
        }

        [Fact(DisplayName = "Unapproved users cannot approve PO should return Forbidden")]
        public async Task POApprovalWorkflow_UnauthorizedApprover_ReturnsForbidden()
        {
            // Arrange
            await VerifyDatabaseAsync();
            var supervisorId = Guid.NewGuid();
            var unauthorizedUserId = Guid.NewGuid();

            var builder = new TestDataBuilder();
            var poRequest = builder.BuildPurchaseOrder();

            // Create PO
            var createResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Save",
                poRequest,
                userId: supervisorId);

            var poId = (createResponse.Data as PurchaseOrderViewModel).PurchaseOrderId;

            // Act: Try to approve with employee role (no Approver role)
            var approveRequest = new ApproveRejectViewModel
            {
                Id = poId,
                ApprovedStatus = (int)ApprovedStatusEnum.Approved
            };

            var token = _authHelper.GenerateEmployeeToken(unauthorizedUserId);
            _client.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var approveResponse = await PostAsync<ApiResponseModel>(
                "/PurchaseOrder/Approve",
                approveRequest,
                userId: unauthorizedUserId);

            // Assert
            Assert.Equal((int)HttpStatusCode.Forbidden, approveResponse.Code);
        }
    }
}
```

### Example 4: Repository Integration Test

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rogue.API.IRepository;
using Rogue.API.Tests.Integration.Base;
using Rogue.Common.Models;
using Xunit;

namespace Rogue.API.Tests.Integration.Repositories
{
    [Trait("Category", "Integration")]
    public class JobTicketRepositoryTests : IntegrationTestBase
    {
        private readonly IJobTicketRepo _jobTicketRepo;

        public JobTicketRepositoryTests(WebApplicationFactory<Startup> factory) 
            : base(factory)
        {
            // Get repository from DI container
            var scope = factory.Services.CreateScope();
            _jobTicketRepo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();
        }

        [Fact(DisplayName = "Repository GetAllJobTicket should return filtered and sorted results")]
        public async Task GetAllJobTicket_WithSearchCriteria_ReturnsFilteredResults()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var userId = Guid.NewGuid();
            var searchRequest = new SearchRequestModel
            {
                UserId = userId,
                PageSize = 10,
                PageNumber = 1,
                SortBy = "JobDate",
                SortOrder = "DESC"
            };

            // Act
            var result = _jobTicketRepo.GetAllJobTicket(searchRequest);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count <= 10, "Should respect page size");
            
            // Verify sorting (most recent first)
            if (result.Data.Count > 1)
            {
                for (int i = 0; i < result.Data.Count - 1; i++)
                {
                    Assert.True(
                        result.Data[i].JobDate >= result.Data[i + 1].JobDate,
                        "Job tickets should be sorted by JobDate descending");
                }
            }
        }

        [Fact(DisplayName = "Repository SaveJobTicket should handle INSERT and UPDATE correctly")]
        public async Task SaveJobTicket_InsertAndUpdate_PersistsChangesToDatabase()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var userId = Guid.NewGuid();
            var builder = new TestDataBuilder();
            var jobTicket = builder
                .WithJobTicketId(Guid.NewGuid())
                .WithJobTicketNo("REPO-TEST-001")
                .BuildJobTicket();

            // Act 1: Insert new job ticket
            var insertResponse = _jobTicketRepo.SaveJobTicket(jobTicket, "Test User", userId.ToString());

            Assert.Equal(200, insertResponse.Code);

            // Verify inserted record
            using (var dbContext = GetDbContext())
            {
                var savedTicket = await dbContext.JobTickets
                    .FirstOrDefaultAsync(jt => jt.JobTicketNo == "REPO-TEST-001");

                Assert.NotNull(savedTicket);
                Assert.Equal(jobTicket.TotalJobTicketAmount, savedTicket.TotalJobTicketAmount);
                Assert.Equal(userId, savedTicket.CreatedBy);
            }

            // Act 2: Update the job ticket
            jobTicket.TotalJobTicketAmount = 2000.00m;
            jobTicket.ApprovedStatus = 1;
            var updateResponse = _jobTicketRepo.SaveJobTicket(jobTicket, "Test User", userId.ToString());

            Assert.Equal(200, updateResponse.Code);

            // Assert: Verify update
            using (var dbContext = GetDbContext())
            {
                var updatedTicket = await dbContext.JobTickets
                    .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);

                Assert.NotNull(updatedTicket);
                Assert.Equal(2000.00m, updatedTicket.TotalJobTicketAmount);
                Assert.Equal(1, updatedTicket.ApprovedStatus);
                Assert.Equal(userId, updatedTicket.UpdatedBy);
                Assert.NotEqual(default(DateTime), updatedTicket.UpdatedDate);
            }
        }

        [Fact(DisplayName = "Repository IsDuplicateJobTicketNo should return true for existing numbers")]
        public async Task IsDuplicateJobTicketNo_ExistingNumber_ReturnsTrue()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var ticketNo = "DUPLICATE-CHECK-001";
            var jobTicketId1 = Guid.NewGuid();
            var jobTicketId2 = Guid.NewGuid();

            // Create first job ticket
            var builder = new TestDataBuilder();
            var jobTicket1 = builder
                .WithJobTicketId(jobTicketId1)
                .WithJobTicketNo(ticketNo)
                .BuildJobTicket();

            _jobTicketRepo.SaveJobTicket(jobTicket1, "Test User", Guid.NewGuid().ToString());

            // Act: Check if same number exists with different ID
            var isDuplicate = _jobTicketRepo.IsDuplicateJobTicketNo(ticketNo, jobTicketId2);

            // Assert
            Assert.True(isDuplicate, "Should return true for existing ticket number");
        }

        [Fact(DisplayName = "Repository GetJobTicket with includes should load related entities")]
        public async Task GetJobTicket_WithIncludes_LoadsRelatedEntities()
        {
            // Arrange
            await VerifyDatabaseAsync();
            
            var jobTicketId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var builder = new TestDataBuilder();
            var jobTicket = builder
                .WithJobTicketId(jobTicketId)
                .BuildJobTicket();

            // Create job ticket with relationships
            _jobTicketRepo.SaveJobTicket(jobTicket, "Test User", userId.ToString());

            // Act: Get job ticket with all related data
            var response = _jobTicketRepo.GetJobTicket(jobTicketId.ToString(), userId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(200, response.Code);
            
            var retrievedTicket = response.Data as JobTicketViewModel;
            Assert.NotNull(retrievedTicket);
            
            // Verify relationships are loaded (not null)
            // These depend on your actual implementation:
            // Assert.NotNull(retrievedTicket.Customer);
            // Assert.NotNull(retrievedTicket.JobTicketFleetDetails);
            // Assert.NotEmpty(retrievedTicket.JobTicketFleetDetails);
        }
    }
}
```

---

## JWT Authentication in Tests

### Adding JWT Token to Requests

```csharp
// Method 1: Using TestAuthenticationHelper
var userId = Guid.NewGuid();
var token = _authHelper.GenerateToken(userId, "TestUser");
_client.DefaultRequestHeaders.Authorization = 
    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

// Method 2: Generate with specific role
var adminToken = _authHelper.GenerateAdminToken(userId);
var supervisorToken = _authHelper.GenerateSupervisorToken(userId);
var employeeToken = _authHelper.GenerateEmployeeToken(userId);

// Method 3: Using PostAsync helper (automatic)
var response = await PostAsync<ApiResponseModel>(
    "/JobTicket/Save",
    request,
    userId: userId);  // Token generated automatically
```

### Testing Role-Based Access Control

```csharp
[Fact]
public async Task CreateInvoice_WithoutApproverRole_ReturnsForbidden()
{
    var employeeId = Guid.NewGuid();
    var employeeToken = _authHelper.GenerateEmployeeToken(employeeId);
    
    _client.DefaultRequestHeaders.Authorization = 
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", employeeToken);

    var response = await PostAsync<ApiResponseModel>(
        "/Invoice/Approve",
        approveRequest,
        userId: employeeId);

    Assert.Equal((int)HttpStatusCode.Forbidden, response.Code);
}
```

---

## Test Data Management

### Approaches to Test Data

**Approach 1: Database Fixtures (Recommended for SoloManager)**
```csharp
public class InvoiceTestFixture : IAsyncLifetime
{
    private readonly RogueDbContext _dbContext;
    public long CustomerId { get; private set; }
    public long BranchId { get; private set; }

    public async Task InitializeAsync()
    {
        // Create test customers, projects, etc. once per test run
        var customer = new Customer { CustomerName = "Test Co", /* ... */ };
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync();
        CustomerId = customer.CustomerId;
    }

    public async Task DisposeAsync()
    {
        // Cleanup after tests
        await Task.CompletedTask;
    }
}
```

**Approach 2: Builder Pattern (For Individual Tests)**
```csharp
var builder = new TestDataBuilder();
var jobTicket = builder
    .WithJobTicketNo("JT-001")
    .WithCustomerId(1)
    .WithTotalAmount(5000.00m)
    .BuildJobTicket();
```

**Approach 3: Factory Methods**
```csharp
private JobTicketViewModel CreateJobTicketForApproval(long customerId)
{
    return new JobTicketViewModel
    {
        JobTicketId = Guid.NewGuid(),
        CustomerId = customerId,
        ApprovedStatus = (int)ApprovedStatusEnum.Submitted,
        // ... other properties
    };
}
```

### Transaction Handling

```csharp
[Fact]
public async Task Test_RollsBackOnFailure()
{
    // Use DbContext transactions to rollback after test
    using var transaction = _dbContext.Database.BeginTransaction();
    
    // Perform operations
    var result = await _jobTicketRepo.SaveJobTicket(/* ... */);
    
    // Verify
    Assert.NotNull(result);
    
    // Rollback at end of test
    await transaction.RollbackAsync();
}
```

---

## Database Verification

### Verify Database State After API Calls

```csharp
// After HTTP POST to create record
using (var dbContext = GetDbContext())
{
    var createdRecord = await dbContext.JobTickets.FindAsync(recordId);
    
    Assert.NotNull(createdRecord);
    Assert.Equal("expected value", createdRecord.PropertyName);
    Assert.Equal(userId, createdRecord.CreatedBy);
    Assert.NotEqual(default(DateTime), createdRecord.CreatedDate);
}
```

### Query Relationships

```csharp
using (var dbContext = GetDbContext())
{
    var jobTicket = await dbContext.JobTickets
        .Include(jt => jt.Customer)
        .Include(jt => jt.JobTicketFleetDetails)
        .ThenInclude(f => f.Fleet)
        .FirstOrDefaultAsync(jt => jt.JobTicketId == id);

    Assert.NotNull(jobTicket.Customer);
    Assert.NotEmpty(jobTicket.JobTicketFleetDetails);
}
```

---

## Best Practices

### 1. Test Naming Convention

Use descriptive names that explain: Method_Scenario_ExpectedResult

```csharp
// Good
public async Task CreateJobTicket_ValidData_ReturnsOkAndInsertsRecord()
public async Task ApproveInvoice_WithoutApproverRole_ReturnsForbidden()
public async Task ListInvoices_FilterByCustomer_ReturnsOnlyCustomerInvoices()

// Avoid
public async Task Test1()
public async Task CreateTest()
public async Task TestApproval()
```

### 2. Arrange-Act-Assert Pattern

```csharp
[Fact]
public async Task Example_Test()
{
    // ARRANGE: Set up test data, mocks, and preconditions
    await VerifyDatabaseAsync();
    var userId = Guid.NewGuid();
    var request = CreateTestRequest();
    
    // ACT: Execute the operation
    var response = await PostAsync<ApiResponseModel>("/endpoint", request, userId);
    
    // ASSERT: Verify results and database state
    Assert.Equal((int)HttpStatusCode.OK, response.Code);
    using (var dbContext = GetDbContext())
    {
        var record = await dbContext.SomeTable.FindAsync(id);
        Assert.NotNull(record);
    }
}
```

### 3. Isolate Tests

Each test should be independent:
- Don't rely on execution order
- Create fresh test data for each test
- Clean up resources in DisposeAsync

### 4. Test Error Paths

```csharp
[Theory]
[InlineData("")]
[InlineData(null)]
[InlineData("INVALID")]
public async Task ValidateInput_InvalidValue_ReturnsBadRequest(string invalidInput)
{
    var request = new CreateRequest { Email = invalidInput };
    var response = await PostAsync<ApiResponseModel>("/create", request, userId);
    Assert.Equal((int)HttpStatusCode.BadRequest, response.Code);
}
```

### 5. Verify Business Logic

```csharp
// Not just: record was created
// But also: business rules were enforced

[Fact]
public async Task CreateInvoice_AppliesTaxCorrectly()
{
    var response = await CreateInvoice(subtotal: 1000.00m, taxRate: 0.08m);
    
    using (var dbContext = GetDbContext())
    {
        var invoice = await dbContext.Invoices.FindAsync(invoiceId);
        Assert.Equal(1080.00m, invoice.TotalAmount);  // 1000 * 1.08
    }
}
```

### 6. Use Traits for Organization

```csharp
[Trait("Category", "Integration")]
[Trait("Feature", "JobTickets")]
[Trait("WorkflowType", "Approval")]
public class JobTicketApprovalTests : IntegrationTestBase
{
    // Run specific tests: dotnet test --filter "Category=Integration"
    // Or: dotnet test --filter "Feature=JobTickets"
}
```

---

## Common Patterns

### Pattern 1: Create and Verify

```csharp
// Create resource and verify it exists in database
var createResponse = await PostAsync<ApiResponseModel>("/create", request, userId);
Assert.Equal(200, createResponse.Code);

using (var dbContext = GetDbContext())
{
    var created = await dbContext.Table.FindAsync(id);
    Assert.NotNull(created);
    Assert.Equal("value", created.Property);
}
```

### Pattern 2: Modify and Verify

```csharp
// Modify resource and verify changes persisted
var updateResponse = await PutAsync<ApiResponseModel>("/update", updateRequest, userId);
Assert.Equal(200, updateResponse.Code);

using (var dbContext = GetDbContext())
{
    var updated = await dbContext.Table.FindAsync(id);
    Assert.Equal("new value", updated.Property);
    Assert.Equal(userId, updated.UpdatedBy);
}
```

### Pattern 3: Multi-Step Workflow

```csharp
// Create -> Modify -> Approve -> Verify final state
var created = await Create(request1, userId1);
await Update(created.Id, request2, userId1);
await Approve(created.Id, approverId);

using (var dbContext = GetDbContext())
{
    var final = await dbContext.Table.FindAsync(created.Id);
    Assert.Equal(ApprovedStatus.Approved, final.Status);
    Assert.Equal(approverId, final.ApprovedBy);
}
```

### Pattern 4: Test Authorization

```csharp
// Test different roles see different results
var adminResponse = await GetAsync<T>("/admin-endpoint", adminId);
var employeeResponse = await GetAsync<T>("/admin-endpoint", employeeId);

Assert.Equal(200, adminResponse.Code);
Assert.Equal(403, employeeResponse.Code);
```

### Pattern 5: Test Validation Rules

```csharp
[Theory]
[InlineData(-1, "Invalid customer")]
[InlineData(0, "Invalid amount")]
[InlineData(null, "Missing required field")]
public async Task CreateWithInvalidData_ReturnsBadRequest(object value, string reason)
{
    var request = CreateRequest(value);
    var response = await PostAsync<ApiResponseModel>("/create", request, userId);
    Assert.Equal(400, response.Code);
}
```

---

## Running Integration Tests

```bash
# Run all integration tests
dotnet test --filter "Category=Integration"

# Run specific test class
dotnet test --filter "ClassName=JobTicketCreateTests"

# Run specific feature
dotnet test --filter "Feature=JobTickets"

# Run with verbose output
dotnet test --logger "console;verbosity=detailed" --filter "Category=Integration"

# Run and capture code coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura

# Parallel execution (faster)
dotnet test -p:ParallelizeTestCollections=true

# Sequential execution (for database isolation)
dotnet test -p:ParallelizeTestCollections=false
```

---

## Troubleshooting Integration Tests

### Issue: Database Connection Failed

```
Error: "Cannot open database SoloManager_Dev"

Solution: Verify appsettings.json has correct connection string
Check: Rogue.API.Tests/bin/Debug/net6.0/appsettings.json
```

### Issue: JWT Token Not Valid

```
Error: 401 Unauthorized even with token

Solution: Verify JwtKey in TestAuthenticationHelper matches Startup.cs
Check: The key length must be at least 256 bits (32 bytes)
```

### Issue: Tests Pass Individually but Fail in Batch

```
Cause: Database state leaking between tests

Solution: Call DisposeAsync() properly or use transaction rollback
Verify: Each test creates fresh DbContext with GetDbContext()
```

### Issue: Test Data Not Visible in Next Test

```
Cause: Changes not persisted to database

Solution: Ensure SaveChangesAsync() is called in repository/service
Verify: Use DbContext.SaveChangesAsync() not SaveChanges()
```

---

## Continuous Integration

### GitHub Actions Configuration

```yaml
name: Integration Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    
    services:
      mssql:
        image: mcr.microsoft.com/mssql/server:2019-latest
        env:
          SA_PASSWORD: MyPassword123!
          ACCEPT_EULA: Y
        options: >-
          --health-cmd="/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P MyPassword123! -Q 'SELECT 1'"
          --health-interval=10s
          --health-timeout=3s
          --health-retries=3

    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '6.0.x'
      
      - name: Restore dependencies
        run: dotnet restore
      
      - name: Build
        run: dotnet build --no-restore
      
      - name: Run integration tests
        run: dotnet test --filter "Category=Integration" --no-build
```

---

## Resources

- **xUnit Documentation:** https://xunit.net/docs/getting-started
- **WebApplicationFactory:** https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests
- **Entity Framework Core Testing:** https://docs.microsoft.com/en-us/ef/core/testing/
- **JWT Testing Patterns:** https://tools.ietf.org/html/rfc8174

---

## Summary

**Integration tests in SoloManager should:**

1. Test complete workflows (UI → API → DB → Response)
2. Verify both HTTP responses AND database state
3. Use WebApplicationFactory for in-memory host
4. Include JWT authentication for protected endpoints
5. Follow Arrange-Act-Assert pattern
6. Use descriptive test names
7. Handle multi-step business logic workflows
8. Verify role-based access control
9. Test error paths and validation
10. Run both in parallel (fast) and sequentially (safe)

**Key Directories:**
- Integration tests: `Rogue.API.Tests/Integration/`
- Test helpers: `Rogue.API.Tests/Integration/Base/`
- Run tests: `dotnet test --filter "Category=Integration"`
