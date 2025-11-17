using System;
using System.Linq;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Rogue.API.Helpers
{
    /// <summary>
    /// Restricts Hangfire Dashboard access by environment, IP allowlist, and user claims/roles.
    /// - Allows all access in Development.
    /// - Allows requests from configured IPs (Hangfire:AllowedIPs).
    /// - Allows authenticated users with role "Admin" or claim "HangfireAccess" == true/1 or role claim "HangfireAdmin".
    /// </summary>
    public class AllowRestrictedDashboardAuthFilter : IDashboardAuthorizationFilter
    {
        private readonly IConfiguration _configuration;

        public AllowRestrictedDashboardAuthFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Authorize(DashboardContext context)
        {
            var http = context.GetHttpContext();
            var env = http.RequestServices.GetRequiredService<IWebHostEnvironment>();

            if (env.EnvironmentName.Equals("Development", StringComparison.OrdinalIgnoreCase))
                return true;

            // IP allowlist support
            var allowed = (_configuration.GetSection("Hangfire:AllowedIPs").Get<string[]>() ?? Array.Empty<string>())
                .Select(ip => ip?.Trim())
                .Where(ip => !string.IsNullOrWhiteSpace(ip))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var remoteIp = http.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(remoteIp) && allowed.Contains(remoteIp))
                return true;

            // Claims/roles
            var user = http.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                if (user.IsInRole("Admin")) return true;
                if (user.HasClaim(c => string.Equals(c.Type, "HangfireAccess", StringComparison.OrdinalIgnoreCase) &&
                                       (string.Equals(c.Value, "true", StringComparison.OrdinalIgnoreCase) || c.Value == "1")))
                    return true;
                if (user.HasClaim(c => (string.Equals(c.Type, "role", StringComparison.OrdinalIgnoreCase) ||
                                        string.Equals(c.Type, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", StringComparison.OrdinalIgnoreCase)) &&
                                        string.Equals(c.Value, "HangfireAdmin", StringComparison.OrdinalIgnoreCase)))
                    return true;
            }

            return false;
        }
    }
}

