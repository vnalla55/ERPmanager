using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;

namespace Rogue.Tests.Infrastructure;

/// <summary>
/// Base class for repository tests providing in-memory database setup and utilities.
/// Ensures each test has an isolated database instance for reliable testing.
/// </summary>
public abstract class RepositoryTestBase : IDisposable
{
    protected RogueDbContext Context { get; private set; }
    private bool _disposed = false;

    protected RepositoryTestBase()
    {
        // Create a unique in-memory database for each test to ensure isolation
        var options = new DbContextOptionsBuilder<RogueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        Context = new RogueDbContext(options);

        // Seed test data
        SeedTestData();
        Context.SaveChanges();
    }

    /// <summary>
    /// Override this method to seed specific test data for your test class.
    /// Called during test setup before any tests run.
    /// </summary>
    protected virtual void SeedTestData()
    {
        // Base implementation - can be overridden by derived classes
    }

    /// <summary>
    /// Helper method to add and save an entity to the test database.
    /// </summary>
    protected T AddEntity<T>(T entity) where T : class
    {
        Context.Set<T>().Add(entity);
        Context.SaveChanges();
        return entity;
    }

    /// <summary>
    /// Helper method to add multiple entities to the test database.
    /// </summary>
    protected void AddEntities<T>(params T[] entities) where T : class
    {
        Context.Set<T>().AddRange(entities);
        Context.SaveChanges();
    }

    /// <summary>
    /// Helper method to clear all entities of a specific type from the test database.
    /// </summary>
    protected void ClearEntities<T>() where T : class
    {
        Context.Set<T>().RemoveRange(Context.Set<T>());
        Context.SaveChanges();
    }

    /// <summary>
    /// Dispose pattern implementation to clean up database resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                Context?.Dispose();
            }
            _disposed = true;
        }
    }
}
