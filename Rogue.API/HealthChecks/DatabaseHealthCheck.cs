using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Custom health check that verifies database connectivity and critical table accessibility
    /// Runs automatically on app startup and via /health endpoint
    /// </summary>
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;

        public DatabaseHealthCheck(RogueDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Test 1: Database connectivity
                var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
                if (!canConnect)
                {
                    return HealthCheckResult.Unhealthy(
                        "Cannot connect to database",
                        data: new Dictionary<string, object>
                        {
                            { "ConnectionString", _context.Database.GetConnectionString()?.Replace("Password=", "Password=***") }
                        });
                }

                // Test 2: Verify critical table exists (Users table)
                var usersTableExists = await _context.Users.AnyAsync(cancellationToken);

                // Test 3: Verify table mapping is correct (should query "Users" not "User")
                var tableCount = await _context.Users.CountAsync(cancellationToken);

                return HealthCheckResult.Healthy(
                    "Database is healthy",
                    data: new Dictionary<string, object>
                    {
                        { "Database", _context.Database.GetDbConnection().Database },
                        { "Server", _context.Database.GetDbConnection().DataSource },
                        { "UsersTableCount", tableCount },
                        { "Timestamp", DateTime.UtcNow }
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Database health check failed",
                    exception: ex,
                    data: new Dictionary<string, object>
                    {
                        { "ErrorMessage", ex.Message },
                        { "InnerException", ex.InnerException?.Message ?? "None" }
                    });
            }
        }
    }
}
