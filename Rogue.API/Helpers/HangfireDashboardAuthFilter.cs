using Hangfire.Dashboard;

public class AllowAllDashboardAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return true; // Allow access to everyone (TEMP)
    }
}
