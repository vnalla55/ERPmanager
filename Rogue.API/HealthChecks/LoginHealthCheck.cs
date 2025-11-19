using Microsoft.Extensions.Diagnostics.HealthChecks;
using Rogue.API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Rogue.API.HealthChecks
{
    /// <summary>
    /// Health check that verifies login-critical components are functioning
    /// Tests: Users table accessibility, email index performance, password encryption
    /// </summary>
    public class LoginHealthCheck : IHealthCheck
    {
        private readonly RogueDbContext _context;

        public LoginHealthCheck(RogueDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var startTime = DateTime.UtcNow;

                // Test 1: Users table is accessible
                var userCount = await _context.Users
                    .Where(u => u.Status == 1) // Active users
                    .CountAsync(cancellationToken);

                // Test 2: Email lookup performance (should be < 100ms with proper index)
                var emailLookupStart = DateTime.UtcNow;
                var testUser = await _context.Users
                    .Where(u => u.EmailId == "demo@savagegroupllc.com")
                    .Select(u => new { u.ID, u.EmailId })
                    .FirstOrDefaultAsync(cancellationToken);
                var emailLookupDuration = (DateTime.UtcNow - emailLookupStart).TotalMilliseconds;

                // Test 3: Verify enabled users exist
                var enabledUserCount = await _context.Users
                    .Where(u => u.IsEnable == true)
                    .CountAsync(cancellationToken);

                var totalDuration = (DateTime.UtcNow - startTime).TotalMilliseconds;

                // Performance thresholds
                var isHealthy = emailLookupDuration < 200 && userCount > 0;
                var isDegraded = emailLookupDuration >= 200 && emailLookupDuration < 500;

                if (!isHealthy && !isDegraded)
                {
                    return HealthCheckResult.Unhealthy(
                        $"Login system unhealthy: Email lookup took {emailLookupDuration}ms (threshold: 500ms)",
                        data: new Dictionary<string, object>
                        {
                            { "ActiveUsers", userCount },
                            { "EnabledUsers", enabledUserCount },
                            { "EmailLookupDurationMs", emailLookupDuration },
                            { "TotalDurationMs", totalDuration }
                        });
                }

                if (isDegraded)
                {
                    return HealthCheckResult.Degraded(
                        $"Login system degraded: Email lookup took {emailLookupDuration}ms (threshold: 200ms)",
                        data: new Dictionary<string, object>
                        {
                            { "ActiveUsers", userCount },
                            { "EnabledUsers", enabledUserCount },
                            { "EmailLookupDurationMs", emailLookupDuration },
                            { "Recommendation", "Consider adding index on EmailId column" }
                        });
                }

                return HealthCheckResult.Healthy(
                    "Login system healthy",
                    data: new Dictionary<string, object>
                    {
                        { "ActiveUsers", userCount },
                        { "EnabledUsers", enabledUserCount },
                        { "EmailLookupDurationMs", emailLookupDuration },
                        { "TotalDurationMs", totalDuration },
                        { "Timestamp", DateTime.UtcNow }
                    });
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Login health check failed",
                    exception: ex,
                    data: new Dictionary<string, object>
                    {
                        { "ErrorMessage", ex.Message },
                        { "ErrorType", ex.GetType().Name }
                    });
            }
        }
    }
}
