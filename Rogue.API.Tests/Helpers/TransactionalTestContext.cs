using Microsoft.EntityFrameworkCore.Storage;
using Rogue.API.Data;

namespace Rogue.API.Tests.Helpers
{
    /// <summary>
    /// Wraps DbContext in a transaction that's rolled back after test completion.
    ///
    /// Key Principle:
    /// Each test wraps all database modifications in a transaction that is automatically
    /// rolled back on disposal. This provides:
    /// - Automatic cleanup (no manual DELETE required)
    /// - Guaranteed test isolation (each test sees clean database)
    /// - Fast execution (rollback is faster than DELETE on 379 tables)
    /// - Proper constraint/trigger testing (full DB behavior)
    ///
    /// Usage Pattern:
    ///
    /// [Fact]
    /// public async Task CreateUser_PersistsToDatabase()
    /// {
    ///     // Arrange - create transactional context
    ///     using var testContext = new TransactionalTestContext(_fixture.CreateDbContext());
    ///     await testContext.BeginTransactionAsync();
    ///
    ///     var userRepo = new UserRepo(testContext.DbContext);
    ///     var newUser = new User { FirstName = "John", EmailId = "john@test.com" };
    ///
    ///     // Act - insert user (within transaction)
    ///     await userRepo.InsertAsync(newUser);
    ///     await testContext.DbContext.SaveChangesAsync();
    ///
    ///     // Assert - verify user exists
    ///     var retrieved = await userRepo.GetByIdAsync(newUser.UserId);
    ///     Assert.NotNull(retrieved);
    ///     Assert.Equal("John", retrieved.FirstName);
    ///
    ///     // Cleanup - when testContext.DisposeAsync() is called:
    ///     // 1. Transaction is rolled back (undo all inserts)
    ///     // 2. Database left in original state
    ///     // 3. Next test gets clean database
    /// }
    ///
    /// Transaction Isolation Benefits:
    /// - No need for manual table cleanup
    /// - Changes are ATOMIC (all or nothing)
    /// - Very fast (single ROLLBACK statement)
    /// - Simulates real application behavior
    /// - Foreign key constraints fully active
    /// - Triggers fire normally
    /// - Cascading deletes work as configured
    ///
    /// Comparison with alternatives:
    ///
    /// TRANSACTIONAL (Recommended):
    /// ✓ Fast cleanup (single ROLLBACK)
    /// ✓ Automatic isolation
    /// ✓ Full DB behavior (constraints, triggers)
    /// ✓ No manual cleanup code
    ///
    /// Manual DELETE cleanup:
    /// ✗ Slow (DELETE from 100+ tables)
    /// ✗ Order-dependent (FK constraints)
    /// ✗ Error-prone (missed tables = contamination)
    /// ✓ Simple if working correctly
    ///
    /// In-Memory database:
    /// ✓ Very fast
    /// ✗ Unrealistic (no constraint enforcement)
    /// ✗ Missing SQL Server behaviors
    /// ✗ Queries may pass in-memory but fail in production
    /// </summary>
    public class TransactionalTestContext : IAsyncDisposable
    {
        private readonly RogueDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        /// <summary>
        /// The DbContext instance for test operations
        /// </summary>
        public RogueDbContext DbContext => _dbContext;

        /// <summary>
        /// Flag indicating if transaction is active
        /// </summary>
        public bool IsTransactionActive => _transaction != null;

        public TransactionalTestContext(RogueDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        /// <summary>
        /// Begin a new transaction
        /// Must be called before test operations
        ///
        /// Note: Transaction isolation level defaults to READ_COMMITTED
        /// For specific isolation level, override and use DbContext.Database.BeginTransaction(IsolationLevel)
        /// </summary>
        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
                throw new InvalidOperationException("Transaction already active. Call Dispose first.");

            Console.WriteLine("[TEST TRANSACTION] Beginning transaction...");
            _transaction = await _dbContext.Database.BeginTransactionAsync();
            Console.WriteLine("[TEST TRANSACTION] Transaction active");
        }

        /// <summary>
        /// Manually commit transaction (optional - normally rolled back on dispose)
        /// Use this only if you want to verify data persists before rollback
        /// </summary>
        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
                throw new InvalidOperationException("No active transaction. Call BeginTransactionAsync first.");

            Console.WriteLine("[TEST TRANSACTION] Committing transaction...");
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
            Console.WriteLine("[TEST TRANSACTION] Transaction committed");
        }

        /// <summary>
        /// Dispose: Rollback transaction and cleanup DbContext
        ///
        /// Execution flow:
        /// 1. Check if transaction is active
        /// 2. If yes, rollback (undo all changes)
        /// 3. Dispose transaction
        /// 4. Dispose DbContext
        ///
        /// Result: Database is left in original state, ready for next test
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            Console.WriteLine("[TEST TRANSACTION] Disposing test context...");

            if (_transaction != null)
            {
                try
                {
                    // Rollback transaction (undo all database changes)
                    Console.WriteLine("[TEST TRANSACTION] Rolling back transaction...");
                    await _transaction.RollbackAsync();
                    await _transaction.DisposeAsync();
                    _transaction = null;
                    Console.WriteLine("[TEST TRANSACTION] Transaction rolled back - database unchanged");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[TEST TRANSACTION] ERROR during rollback: {ex.Message}");
                    throw;
                }
            }

            // Dispose DbContext
            await _dbContext.DisposeAsync();
            Console.WriteLine("[TEST TRANSACTION] Test context disposed");
        }

        /// <summary>
        /// Advanced: Get current transaction for custom operations
        /// Use with caution - modifying transaction state may affect test isolation
        /// </summary>
        public IDbContextTransaction? GetTransaction() => _transaction;
    }

    /// <summary>
    /// Extension method for convenient transactional test setup
    /// </summary>
    public static class TransactionalTestContextExtensions
    {
        /// <summary>
        /// Create and initialize transactional test context in one operation
        /// </summary>
        public static async Task<TransactionalTestContext> CreateWithTransactionAsync(RogueDbContext dbContext)
        {
            var context = new TransactionalTestContext(dbContext);
            await context.BeginTransactionAsync();
            return context;
        }
    }
}
