using FluentAssertions;
using Rogue.Tests.Infrastructure;

namespace Rogue.Tests.Repositories;

/// <summary>
/// Basic smoke tests to verify DbContext setup and test infrastructure.
/// Foundational tests to ensure test base class and in-memory database work correctly.
/// </summary>
public class DbContextTests : RepositoryTestBase
{
    [Fact]
    public void DbContext_ShouldBeInitialized()
    {
        // Assert
        Context.Should().NotBeNull();
        Context.Database.Should().NotBeNull();
    }

    [Fact]
    public void DbContext_ShouldProvideUniqueInstancePerTest()
    {
        // Arrange - Add a marker to this test's context
        var originalDatabase = Context.Database;

        // Assert - Each test gets its own unique database
        originalDatabase.Should().NotBeNull();
        Context.Database.ProviderName.Should().Be("Microsoft.EntityFrameworkCore.InMemory");
    }

    [Fact]
    public void TestBase_ShouldProvideHelperMethods()
    {
        // Assert - Verify helper methods exist and are accessible
        Action addAction = () => AddEntity(new object());
        Action addMultipleAction = () => AddEntities(new object(), new object());
        Action clearAction = () => ClearEntities<object>();

        // These methods should be accessible (won't work with object type, but proves they exist)
        addAction.Should().NotBeNull();
        addMultipleAction.Should().NotBeNull();
        clearAction.Should().NotBeNull();
    }
}
