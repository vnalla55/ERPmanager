using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Testcontainers.MsSql;
using Xunit;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Manages SQL Server Testcontainer lifecycle for integration tests.
    ///
    /// Responsibilities:
    /// - Spin up/down SQL Server container per test class
    /// - Configure DbContext with container connection string
    /// - Apply EF Core migrations to create schema
    /// - Initialize test data (optional)
    ///
    /// Implements IAsyncLifetime for proper async disposal (Xunit)
    ///
    /// Usage in test classes:
    ///
    /// [Collection("SqlServer Collection")]
    /// public class UserRepositoryTests : IClassFixture[SqlServerFixture]
    /// {
    ///     private readonly SqlServerFixture _fixture;
    ///
    ///     public UserRepositoryTests(SqlServerFixture fixture)
    ///     {
    ///         _fixture = fixture;
    ///     }
    ///
    ///     [Fact]
    ///     public async Task MyTest()
    ///     {
    ///         using var dbContext = _fixture.CreateDbContext();
    ///         // Use DbContext for testing
    ///     }
    /// }
    /// </summary>
    public class SqlServerFixture : IAsyncLifetime
    {
        // Container reference
        private MsSqlContainer? _container;

        // Database context for test operations
        private RogueDbContext? _dbContext;

        // Configuration
        private const string DatabaseName = "SoloManager_Test";
        private const string SqlServerPassword = "Test@1234"; // Must be strong for SA account

        /// <summary>
        /// Initialize container BEFORE test execution
        /// Called automatically by Xunit before any test methods run
        /// </summary>
        public async Task InitializeAsync()
        {
            Console.WriteLine("[TEST SETUP] Step 1: Creating SQL Server container...");

            // Step 1: Create and start SQL Server container
            _container = new MsSqlBuilder()
                .WithPassword(SqlServerPassword)
                .WithCleanUp(true)
                .Build();

            await _container.StartAsync();

            Console.WriteLine("[TEST SETUP] Step 2: Container started, waiting for readiness...");

            // Step 2: Container is automatically waited for by StartAsync()
            // Testcontainers handles connection retries internally

            // Step 3: Get connection string and configure DbContext
            var connectionString = _container.GetConnectionString();

            Console.WriteLine($"[TEST SETUP] Step 3: Configuring DbContext with connection string...");

            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            _dbContext = new RogueDbContext(options);

            Console.WriteLine("[TEST SETUP] Step 4: Applying EF Core migrations (creates 379 tables)...");

            // Step 5: Apply all EF Core migrations
            // This replaces manual SQL schema initialization
            try
            {
                await _dbContext.Database.MigrateAsync();
                Console.WriteLine("[TEST SETUP] Step 4: Migrations completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TEST SETUP] ERROR: Migration failed: {ex.Message}");
                throw;
            }

            // Step 6: Seed master data (optional)
            // Uncomment when MasterDataSeeder is implemented
            // await SeedMasterDataAsync();

            Console.WriteLine("[TEST SETUP] Database initialization complete");
        }

        /// <summary>
        /// Cleanup AFTER all tests in class complete
        /// Called automatically by Xunit after all test methods complete
        /// </summary>
        public async Task DisposeAsync()
        {
            Console.WriteLine("[TEST CLEANUP] Disposing DbContext and stopping container...");

            if (_dbContext != null)
            {
                await _dbContext.DisposeAsync();
            }

            if (_container != null)
            {
                await _container.StopAsync();
            }

            Console.WriteLine("[TEST CLEANUP] Container stopped and resources cleaned up");
        }

        /// <summary>
        /// Returns connection string for test DbContext creation
        /// </summary>
        public string GetConnectionString()
        {
            if (_container == null)
                throw new InvalidOperationException("Container not initialized. Call InitializeAsync first.");

            return _container.GetConnectionString();
        }

        /// <summary>
        /// Returns shared DbContext instance (caution: may share state between tests)
        /// Use CreateDbContext() for test isolation instead
        /// </summary>
        public RogueDbContext GetDbContext()
        {
            if (_dbContext == null)
                throw new InvalidOperationException("DbContext not initialized. Call InitializeAsync first.");

            return _dbContext;
        }

        /// <summary>
        /// Creates a NEW DbContext instance with fixture connection string
        ///
        /// RECOMMENDED: Use this for each test to ensure proper isolation
        /// Each test gets its own DbContext instance, though they share the same database
        /// Combined with transactional cleanup (TransactionalTestContext), this ensures
        /// each test starts with a clean database state
        ///
        /// Usage:
        /// [Fact]
        /// public async Task MyTest()
        /// {
        ///     using var dbContext = _fixture.CreateDbContext();
        ///     var repo = new UserRepo(dbContext);
        ///     // Test code here
        /// }
        /// </summary>
        public RogueDbContext CreateDbContext()
        {
            if (_container == null)
                throw new InvalidOperationException("Container not initialized. Call InitializeAsync first.");

            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseSqlServer(GetConnectionString())
                .Options;

            return new RogueDbContext(options);
        }

        /// <summary>
        /// Optional: Seed master data required for tests
        /// Override this method to implement custom seeding logic
        /// </summary>
        private async Task SeedMasterDataAsync()
        {
            if (_dbContext == null)
                return;

            // Example: Seed roles
            // var adminRole = new Role { RoleName = "Admin", IsActive = true };
            // _dbContext.Role.Add(adminRole);
            // await _dbContext.SaveChangesAsync();

            Console.WriteLine("[TEST SETUP] Master data seeded");
        }
    }
}
