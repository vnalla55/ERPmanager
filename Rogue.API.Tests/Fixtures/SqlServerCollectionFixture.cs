using Xunit;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Xunit collection fixture for SQL Server container.
    ///
    /// This class establishes a collection definition that allows multiple test classes
    /// to SHARE a SINGLE SQL Server container instance, rather than creating a new
    /// container for each test class.
    ///
    /// Benefits of using collections:
    /// - Much faster test execution (8-10s per collection vs per class)
    /// - Container startup overhead amortized across all tests
    /// - Tests still run serially to avoid database contention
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
    ///     public async Task Test1() { /* ... */ }
    /// }
    ///
    /// [Collection("SqlServer Collection")]
    /// public class ProjectRepositoryTests : IClassFixture[SqlServerFixture]
    /// {
    ///     private readonly SqlServerFixture _fixture;
    ///
    ///     public ProjectRepositoryTests(SqlServerFixture fixture)
    ///     {
    ///         _fixture = fixture;
    ///     }
    ///
    ///     [Fact]
    ///     public async Task Test2() { /* ... */ }
    /// }
    ///
    /// Execution flow:
    /// 1. Xunit sees both classes have [Collection("SqlServer Collection")]
    /// 2. Creates ONE SqlServerFixture instance
    /// 3. Initializes container (one-time, ~8-10 seconds)
    /// 4. Runs all tests in UserRepositoryTests sequentially
    /// 5. Runs all tests in ProjectRepositoryTests sequentially
    /// 6. After all tests complete, disposes container (cleanup)
    /// 7. Total execution time: 8-10s startup + individual test times
    ///
    /// vs. without collection:
    /// 1. UserRepositoryTests starts → creates container (8-10s)
    /// 2. Runs tests
    /// 3. Disposes container
    /// 4. ProjectRepositoryTests starts → creates NEW container (8-10s)
    /// 5. Runs tests
    /// 6. Disposes container
    /// 7. Total: 16-20s startup overhead + test times
    ///
    /// Isolation notes:
    /// - Each test still gets its own DbContext (clean state)
    /// - Use TransactionalTestContext for data cleanup between tests
    /// - Tests in same collection run serially, not parallel
    /// - If you need parallel execution, create separate collections:
    ///   [Collection("SqlServer Collection 1")]
    ///   [Collection("SqlServer Collection 2")]
    /// </summary>
    [CollectionDefinition("SqlServer Collection")]
    public class SqlServerCollection : ICollectionFixture<SqlServerFixture>
    {
        // This class is just a marker for Xunit
        // The actual fixture lifecycle is managed by Xunit based on this class definition
        // No code needed here
    }
}
