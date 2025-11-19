using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Rogue.API.Data;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Infrastructure
{
    /// <summary>
    /// WebApplicationFactory for SoloManager API integration tests.
    /// Hosts the application in-memory with test configuration.
    ///
    /// Key Features:
    /// - In-memory SQLite database (fast, isolated)
    /// - Mocked external HTTP clients (Bill.com, QuickBooks, SendGrid)
    /// - Disabled Hangfire (background jobs not needed in tests)
    /// - JWT token generation for authenticated requests
    /// - Helper methods for common testing scenarios
    ///
    /// Usage Example:
    /// <code>
    /// public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
    /// {
    ///     private readonly TestWebApplicationFactory _factory;
    ///     private readonly HttpClient _client;
    ///
    ///     public LoginIntegrationTests(TestWebApplicationFactory factory)
    ///     {
    ///         _factory = factory;
    ///         _client = factory.CreateClient();
    ///     }
    ///
    ///     [Fact]
    ///     public async Task Login_WithValidCredentials_ReturnsToken()
    ///     {
    ///         var response = await _client.PostAsync("/api/login", content);
    ///         Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    ///     }
    ///
    ///     [Fact]
    ///     public async Task ProtectedEndpoint_WithoutToken_Returns401()
    ///     {
    ///         var response = await _client.GetAsync("/api/protected");
    ///         Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    ///     }
    ///
    ///     [Fact]
    ///     public async Task ProtectedEndpoint_WithToken_ReturnsSuccess()
    ///     {
    ///         var client = _factory.GetAuthenticatedClient(userId: 1);
    ///         var response = await client.GetAsync("/api/protected");
    ///         Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    ///     }
    /// }
    /// </code>
    /// </summary>
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        /// <summary>
        /// JWT secret for test tokens - must match appsettings.Test.json
        /// SECURITY: Only for testing, never use in production
        /// Minimum 32 characters for HS256 algorithm
        /// </summary>
        private const string TestJwtSecret = "test-secret-key-minimum-32-characters-required";

        /// <summary>
        /// Override WebHost configuration for testing.
        ///
        /// Changes from production:
        /// 1. Replace DbContext with in-memory SQLite database
        /// 2. Mock external HTTP clients (prevents real API calls)
        /// 3. Disable Hangfire (no background job processing)
        /// 4. Seed minimal test data
        /// </summary>
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // STEP 1: Remove real DbContext and add in-memory database
                RemoveDbContext(services);
                services.AddDbContext<RogueDbContext>(options =>
                {
                    options.UseSqlite("Data Source=:memory:");
                });

                // STEP 2: Mock external HTTP clients
                RemoveHttpClientServices(services);
                AddMockHttpClients(services);

                // STEP 3: Disable Hangfire (background jobs)
                RemoveHangfireServices(services);

                // STEP 4: Build provider and initialize database
                var serviceProvider = services.BuildServiceProvider();

                using (var scope = serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider
                        .GetRequiredService<RogueDbContext>();

                    // Create in-memory database schema
                    dbContext.Database.EnsureCreated();

                    // Seed test data
                    SeedTestData(dbContext);
                }
            });

            builder.UseEnvironment("Testing");
        }

        /// <summary>
        /// Remove production DbContext configuration
        /// </summary>
        private void RemoveDbContext(IServiceCollection services)
        {
            var descriptor = services.FirstOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<RogueDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);
        }

        /// <summary>
        /// Remove production HTTP client configurations
        /// These prevent actual calls to external APIs during testing
        /// </summary>
        private void RemoveHttpClientServices(IServiceCollection services)
        {
            // Remove named HttpClient factories if they exist
            var httpClientFactoryDescriptors = services
                .Where(d => d.ServiceType?.Name.Contains("HttpClient") == true)
                .ToList();

            foreach (var descriptor in httpClientFactoryDescriptors)
            {
                services.Remove(descriptor);
            }
        }

        /// <summary>
        /// Add mock implementations for external HTTP clients
        /// These return predictable responses for testing
        /// </summary>
        private void AddMockHttpClients(IServiceCollection services)
        {
            // Add mock HTTP client factory
            var mockHttpClientFactory = new Mock.MockHttpClientFactory();
            services.AddSingleton<HttpClient>(mockHttpClientFactory.CreateClient("default"));
        }

        /// <summary>
        /// Remove Hangfire services (background job processing)
        /// Not needed for API integration tests
        /// </summary>
        private void RemoveHangfireServices(IServiceCollection services)
        {
            var hangfireDescriptors = services
                .Where(d => d.ServiceType?.FullName?.Contains("Hangfire") == true)
                .ToList();

            foreach (var descriptor in hangfireDescriptors)
            {
                services.Remove(descriptor);
            }

            // Add mock BackgroundJobClient if repositories depend on it
            var bgJobDescriptor = services
                .FirstOrDefault(d => d.ServiceType == typeof(Hangfire.IBackgroundJobClient));

            if (bgJobDescriptor != null)
            {
                services.Remove(bgJobDescriptor);
            }

            // Register mock implementation
            services.AddSingleton<Hangfire.IBackgroundJobClient>(
                new Mock.MockBackgroundJobClient());
        }

        /// <summary>
        /// Seed minimal test data into the in-memory database.
        ///
        /// Creates:
        /// - Test roles (Admin, Employee)
        /// - Test user (demo@savagegroupllc.com / Globalmgmt)
        /// - Status values (Active, Inactive)
        /// - Minimal department/company structure
        /// </summary>
        private void SeedTestData(RogueDbContext dbContext)
        {
            // ROLES
            var adminRole = new Role
            {
                RoleId = 1,
                RoleName = "Admin",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var employeeRole = new Role
            {
                RoleId = 2,
                RoleName = "Employee",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var vendorRole = new Role
            {
                RoleId = 3,
                RoleName = "Vendor",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            // STATUS
            var activeStatus = new Status
            {
                StatusId = 1,
                StatusName = "Active",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            var inactiveStatus = new Status
            {
                StatusId = 2,
                StatusName = "Inactive",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            // TEST USER
            var testUser = new User
            {
                UserId = 1,
                FirstName = "Test",
                LastName = "User",
                EmailId = "demo@savagegroupllc.com",
                Password = "Globalmgmt", // In real scenario, should be hashed
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                RoleId = 1,
                StatusId = 1
            };

            var testEmployee = new User
            {
                UserId = 2,
                FirstName = "John",
                LastName = "Employee",
                EmailId = "employee@example.com",
                Password = "Password123",
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                RoleId = 2,
                StatusId = 1
            };

            // Add to context
            dbContext.Role.AddRange(adminRole, employeeRole, vendorRole);
            dbContext.Status.AddRange(activeStatus, inactiveStatus);
            dbContext.Users.AddRange(testUser, testEmployee);

            // Save changes
            dbContext.SaveChanges();
        }

        /// <summary>
        /// Generate a valid JWT token for testing authenticated endpoints.
        ///
        /// The token is signed with the test secret and includes claims
        /// that match SoloManager's authentication expectations.
        ///
        /// Usage Example:
        /// <code>
        /// var token = _factory.GenerateJwtToken(userId: 1, roleName: "Admin");
        /// client.DefaultRequestHeaders.Authorization =
        ///     new AuthenticationHeaderValue("Bearer", token);
        /// var response = await client.GetAsync("/api/admin/dashboard");
        /// </code>
        ///
        /// Parameters:
        /// - userId: User ID in claims (default: 1 for test user)
        /// - emailId: Email in claims (default: demo@savagegroupllc.com)
        /// - roleName: Role for authorization (default: Admin)
        /// - expiresAt: Token expiration time (default: +1 hour)
        ///
        /// Returns: Valid JWT token string (3 parts separated by dots)
        /// </summary>
        public string GenerateJwtToken(
            int userId = 1,
            string emailId = "demo@savagegroupllc.com",
            string roleName = "Admin",
            DateTime? expiresAt = null)
        {
            var key = Encoding.ASCII.GetBytes(TestJwtSecret);
            var tokenHandler = new JwtSecurityTokenHandler();

            var expirationTime = expiresAt ?? DateTime.UtcNow.AddHours(1);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("UserId", userId.ToString()),
                    new Claim("EmailId", emailId),
                    new Claim(ClaimTypes.Role, roleName),
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim("aud", "RogueAPI"),
                    new Claim("iss", "RogueAPI")
                }),
                Expires = expirationTime,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Get an HttpClient with pre-configured JWT authentication header.
        ///
        /// Convenience method that creates a client and adds authorization header
        /// in a single call, reducing boilerplate in tests.
        ///
        /// Usage Example:
        /// <code>
        /// var client = _factory.GetAuthenticatedClient(userId: 1, roleName: "Admin");
        /// var response = await client.GetAsync("/api/admin/settings");
        /// Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        /// </code>
        ///
        /// Parameters same as GenerateJwtToken
        ///
        /// Returns: HttpClient with "Authorization: Bearer {token}" header
        /// </summary>
        public HttpClient GetAuthenticatedClient(
            int userId = 1,
            string emailId = "demo@savagegroupllc.com",
            string roleName = "Admin")
        {
            var client = CreateClient();
            var token = GenerateJwtToken(userId, emailId, roleName);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        /// <summary>
        /// Get DbContext instance from a service scope.
        ///
        /// Useful for database assertions and data verification in tests.
        ///
        /// Usage Example:
        /// <code>
        /// using (var scope = _factory.Services.CreateScope())
        /// {
        ///     var dbContext = _factory.GetDbContext(scope);
        ///     var user = await dbContext.Users.FindAsync(1);
        ///     Assert.NotNull(user);
        ///     Assert.Equal("demo@savagegroupllc.com", user.EmailId);
        /// }
        /// </code>
        ///
        /// Parameters:
        /// - scope: IServiceScope from _factory.Services.CreateScope()
        ///
        /// Returns: RogueDbContext instance
        /// </summary>
        public RogueDbContext GetDbContext(IServiceScope scope)
        {
            return scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        }
    }

    /// <summary>
    /// Internal namespace for mock implementations
    /// These prevent actual external API calls during testing
    /// </summary>
    namespace Mock
    {
        /// <summary>
        /// Mock factory for creating test HttpClient instances
        /// </summary>
        internal class MockHttpClientFactory
        {
            public HttpClient CreateClient(string name = "default")
            {
                var mockHandler = new MockHttpMessageHandler();
                return new HttpClient(mockHandler)
                {
                    BaseAddress = new Uri("https://api.example.com/")
                };
            }
        }

        /// <summary>
        /// Mock HTTP message handler for intercepting HTTP requests
        /// Returns predictable responses without calling real APIs
        /// </summary>
        internal class MockHttpMessageHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                // Return 200 OK with empty JSON for any request
                var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }

        /// <summary>
        /// Mock Hangfire BackgroundJobClient
        /// Prevents background job scheduling during tests
        /// </summary>
        internal class MockBackgroundJobClient : Hangfire.IBackgroundJobClient
        {
            public string Create(
                System.Linq.Expressions.Expression<Action> methodCall,
                Hangfire.States.IState state)
            {
                return "mock-job-" + Guid.NewGuid().ToString().Substring(0, 8);
            }

            public string Create<T>(
                System.Linq.Expressions.Expression<Action<T>> methodCall,
                Hangfire.States.IState state)
            {
                return "mock-job-" + Guid.NewGuid().ToString().Substring(0, 8);
            }

            public bool ChangeState(
                string jobId,
                Hangfire.States.IState state,
                string expectedState)
            {
                return true;
            }
        }
    }
}
