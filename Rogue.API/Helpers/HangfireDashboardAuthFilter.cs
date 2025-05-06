using Hangfire.Annotations;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http;

public class HangfireDashboardAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize([NotNull] DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // TEMP: Allow all users in staging. Change this before going to production.
        return true;

        // Uncomment this for real auth:
        // return httpContext.User.Identity.IsAuthenticated &&
        //        httpContext.User.IsInRole("Admin");
    }
}
