using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Newtonsoft.Json;
using Rogue.API;
using Rogue.Common.Models;
using Rogue.Common.Services;
using Xunit;

namespace Rogue.API.Tests.Integration
{
    /// <summary>
    /// WebApplicationFactory-based integration tests for invoice API endpoints
    /// Demonstrates complete setup with in-memory database, mock external services, and JWT authentication
    /// </summary>
    public class InvoiceApiIntegrationTests : IAsyncLifetime
    {
        private readonly WebApplicationFactory<Program> _factory;
        private HttpClient _client;
        private readonly Mock<IQuickBooksService> _mockQuickBooksService;
        private readonly Mock<IBillComService> _mockBillComService;
        private readonly string _testJwtToken;
        private readonly int _testUserId = 1;
        private readonly int _testProjectId = 1;

        public InvoiceApiIntegrationTests()
        {
            _mockQuickBooksService = new Mock<IQuickBooksService>();
            _mockBillComService = new Mock<IBillComService>();
            _testJwtToken = GenerateTestJwtToken(_testUserId);

            // Configure custom WebApplicationFactory with in-memory database and mocked services
            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        // Remove existing DbContext registration
                        var descriptor = services.ServiceDescriptor.FirstOrDefault(d =>
                            d.ServiceType == typeof(DbContextOptions<RogueDbContext>));
                        if (descriptor != null)
                            services.Remove(descriptor);

                        // Register in-memory database for testing
                        services.AddDbContext<RogueDbContext>(options =>
                        {
                            options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
                        });

                        // Replace external service implementations with mocks
                        services.AddScoped(_ => _mockQuickBooksService.Object);
                        services.AddScoped(_ => _mockBillComService.Object);

                        // Ensure database is created
                        var sp = services.BuildServiceProvider();
                        using (var scope = sp.CreateScope())
                        {
                            var db = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
                            db.Database.EnsureCreated();
                        }
                    });
                });
        }

        public async Task InitializeAsync()
        {
            _client = _factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _testJwtToken);

            // Seed database with test data
            await SeedTestData();
        }

        public async Task DisposeAsync()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        /// <summary>
        /// Scenario 1: Successfully create invoice with customer and line items
        /// Tests: Valid input validation, database persistence, response structure
        /// </summary>
        [Fact]
        public async Task CreateInvoice_WithValidData_ReturnsCreatedStatusAndInvoiceId()
        {
            // Arrange
            var createRequest = new CreateInvoiceRequest
            {
                ProjectId = _testProjectId,
                CustomerId = 1,
                InvoiceDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                Description = "Equipment rental services",
                LineItems = new List<InvoiceLineItemRequest>
                {
                    new InvoiceLineItemRequest
                    {
                        ItemCode = "EXCAVATOR",
                        Quantity = 5,
                        UnitPrice = 250.00m,
                        Description = "Daily excavator rental"
                    }
                }
            };

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(createRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/invoices", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync();
            var createdInvoice = JsonConvert.DeserializeObject<InvoiceResponse>(responseContent);

            Assert.NotNull(createdInvoice);
            Assert.True(createdInvoice.Id > 0);
            Assert.Equal("Equipment rental services", createdInvoice.Description);
            Assert.Single(createdInvoice.LineItems);
        }

        /// <summary>
        /// Scenario 2: Update invoice status and sync to QuickBooks
        /// Tests: Status validation, external service integration, state mutation
        /// </summary>
        [Fact]
        public async Task UpdateInvoiceStatus_WithValidStatus_SyncsToQuickBooksAndReturnsSuccess()
        {
            // Arrange
            var invoiceId = 1;
            var updateRequest = new UpdateInvoiceStatusRequest
            {
                Status = "Sent",
                SyncToQuickBooks = true
            };

            // Configure QuickBooks mock to return successful sync response
            _mockQuickBooksService
                .Setup(x => x.SyncInvoiceAsync(invoiceId, It.IsAny<Invoice>()))
                .ReturnsAsync(new QuickBooksSync
                {
                    QboId = "QB-INV-12345",
                    SyncedAt = DateTime.UtcNow,
                    IsSuccessful = true
                });

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(updateRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PutAsync($"/api/invoices/{invoiceId}/status", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            // Verify QuickBooks service was called exactly once
            _mockQuickBooksService.Verify(
                x => x.SyncInvoiceAsync(invoiceId, It.IsAny<Invoice>()),
                Times.Once);

            var responseContent = await response.Content.ReadAsStringAsync();
            var updatedInvoice = JsonConvert.DeserializeObject<InvoiceResponse>(responseContent);
            Assert.Equal("Sent", updatedInvoice.Status);
            Assert.Equal("QB-INV-12345", updatedInvoice.QuickBooksId);
        }

        /// <summary>
        /// Scenario 3: Process payment with Bill.com integration
        /// Tests: Payment processing, external service async calls, transaction handling
        /// </summary>
        [Fact]
        public async Task ProcessPayment_WithBillComIntegration_ReturnsPaymentConfirmation()
        {
            // Arrange
            var invoiceId = 1;
            var paymentRequest = new ProcessPaymentRequest
            {
                Amount = 1250.00m,
                PaymentMethod = "BANK_TRANSFER",
                ProcessWithBillCom = true
            };

            // Configure Bill.com mock with sequential setup for progressive behavior
            _mockBillComService
                .SetupSequence(x => x.ProcessPaymentAsync(invoiceId, It.IsAny<decimal>(), It.IsAny<string>()))
                .ReturnsAsync(new PaymentResult
                {
                    PaymentId = "BILL-PAY-67890",
                    TransactionId = "TXN-98765",
                    Status = "PENDING",
                    ProcessedAt = DateTime.UtcNow
                })
                .ReturnsAsync(new PaymentResult
                {
                    PaymentId = "BILL-PAY-67890",
                    TransactionId = "TXN-98765",
                    Status = "CONFIRMED",
                    ProcessedAt = DateTime.UtcNow.AddSeconds(5)
                });

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(paymentRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync($"/api/invoices/{invoiceId}/payments", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            var paymentResponse = JsonConvert.DeserializeObject<PaymentResponse>(responseContent);

            Assert.NotNull(paymentResponse);
            Assert.Equal("BILL-PAY-67890", paymentResponse.PaymentId);
            Assert.Equal("TXN-98765", paymentResponse.TransactionId);
            Assert.Equal("PENDING", paymentResponse.Status);

            // Verify Bill.com service was called exactly once
            _mockBillComService.Verify(
                x => x.ProcessPaymentAsync(invoiceId, 1250.00m, "BANK_TRANSFER"),
                Times.Once);
        }

        /// <summary>
        /// Scenario 4: Validation error when creating invoice with missing required fields
        /// Tests: Input validation, error response structure, proper HTTP status codes
        /// </summary>
        [Fact]
        public async Task CreateInvoice_WithMissingCustomerId_ReturnsBadRequestWithValidationErrors()
        {
            // Arrange
            var invalidRequest = new CreateInvoiceRequest
            {
                ProjectId = _testProjectId,
                CustomerId = 0, // Invalid: must be > 0
                InvoiceDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                Description = "Invalid invoice"
                // Missing: LineItems
            };

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(invalidRequest),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/invoices", jsonContent);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(responseContent);

            Assert.NotNull(errorResponse);
            Assert.NotEmpty(errorResponse.Errors);
            Assert.Contains("CustomerId", errorResponse.Errors[0].Field);
        }

        /// <summary>
        /// Scenario 5: Retrieve invoices with filtering and pagination
        /// Tests: Query filtering, pagination, sorting, response envelope structure
        /// </summary>
        [Fact]
        public async Task GetInvoices_WithFilterAndPagination_ReturnsFilteredPagedResults()
        {
            // Arrange
            // Database already seeded with invoices in InitializeAsync

            // Act
            var response = await _client.GetAsync(
                "/api/invoices?projectId=1&status=Draft&pageNumber=1&pageSize=10&sortBy=InvoiceDate&sortOrder=desc");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseContent = await response.Content.ReadAsStringAsync();
            var invoicesResponse = JsonConvert.DeserializeObject<PagedResponse<InvoiceResponse>>(responseContent);

            Assert.NotNull(invoicesResponse);
            Assert.True(invoicesResponse.TotalCount > 0);
            Assert.NotEmpty(invoicesResponse.Items);
            Assert.True(invoicesResponse.CurrentPage == 1);
            Assert.True(invoicesResponse.PageSize <= 10);

            // Verify items are sorted by InvoiceDate descending
            for (int i = 1; i < invoicesResponse.Items.Count; i++)
            {
                Assert.True(
                    invoicesResponse.Items[i - 1].InvoiceDate >= invoicesResponse.Items[i].InvoiceDate,
                    "Items should be sorted by InvoiceDate descending");
            }
        }

        /// <summary>
        /// Helper method to seed test data into in-memory database
        /// Called during InitializeAsync
        /// </summary>
        private async Task SeedTestData()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

                // Create test user
                var testUser = new User
                {
                    Id = _testUserId,
                    Email = "testuser@solomanger.local",
                    FirstName = "Test",
                    LastName = "User",
                    IsActive = true
                };

                // Create test project
                var testProject = new Project
                {
                    Id = _testProjectId,
                    Name = "Test Construction Project",
                    Description = "Integration test project",
                    UserId = _testUserId,
                    IsActive = true
                };

                // Create test customer
                var testCustomer = new Customer
                {
                    Id = 1,
                    Name = "Test Customer LLC",
                    Email = "customer@example.com",
                    IsActive = true
                };

                // Create test invoices with varying statuses
                var invoice1 = new Invoice
                {
                    Id = 1,
                    ProjectId = _testProjectId,
                    CustomerId = 1,
                    InvoiceNumber = "INV-001",
                    InvoiceDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(30),
                    Status = "Draft",
                    Description = "First test invoice",
                    TotalAmount = 1250.00m,
                    IsActive = true
                };

                var invoice2 = new Invoice
                {
                    Id = 2,
                    ProjectId = _testProjectId,
                    CustomerId = 1,
                    InvoiceNumber = "INV-002",
                    InvoiceDate = DateTime.UtcNow.AddDays(-1),
                    DueDate = DateTime.UtcNow.AddDays(29),
                    Status = "Sent",
                    Description = "Second test invoice",
                    TotalAmount = 2500.00m,
                    IsActive = true
                };

                // Add entities to context
                db.Users.Add(testUser);
                db.Projects.Add(testProject);
                db.Customers.Add(testCustomer);
                db.Invoices.Add(invoice1);
                db.Invoices.Add(invoice2);

                // Save all changes
                await db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Generates a valid JWT token for testing
        /// In production, use proper JWT generation with claims
        /// </summary>
        private string GenerateTestJwtToken(int userId)
        {
            // This is a simplified example. In production, use proper JWT libraries
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("your-256-bit-secret-key-for-testing");

            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim("userId", userId.ToString()),
                    new System.Security.Claims.Claim("email", "testuser@solomanger.local"),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "User")
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    /// <summary>
    /// Request/Response DTOs for invoice operations
    /// These would typically be in separate files, shown here for completeness
    /// </summary>
    public class CreateInvoiceRequest
    {
        public int ProjectId { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; }
        public List<InvoiceLineItemRequest> LineItems { get; set; } = new();
    }

    public class InvoiceLineItemRequest
    {
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Description { get; set; }
    }

    public class UpdateInvoiceStatusRequest
    {
        public string Status { get; set; }
        public bool SyncToQuickBooks { get; set; }
    }

    public class ProcessPaymentRequest
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public bool ProcessWithBillCom { get; set; }
    }

    public class InvoiceResponse
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public int ProjectId { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public decimal TotalAmount { get; set; }
        public string QuickBooksId { get; set; }
        public List<InvoiceLineItemResponse> LineItems { get; set; } = new();
    }

    public class InvoiceLineItemResponse
    {
        public int Id { get; set; }
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string Description { get; set; }
    }

    public class PaymentResponse
    {
        public string PaymentId { get; set; }
        public string TransactionId { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
        public DateTime ProcessedAt { get; set; }
    }

    public class PagedResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
    }

    public class ErrorResponse
    {
        public string Message { get; set; }
        public List<FieldError> Errors { get; set; } = new();
    }

    public class FieldError
    {
        public string Field { get; set; }
        public string Message { get; set; }
    }
}
