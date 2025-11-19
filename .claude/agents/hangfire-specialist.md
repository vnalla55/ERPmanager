---
name: hangfire-specialist
category: solomanager
description: Hangfire background job specialist for SoloManager construction management recurring tasks
tools:
  - Read
  - Write
  - Grep
  - Glob
  - Edit
  - mcp__mssql__*
  - mcp__filesystem__*
expertise:
  - Hangfire recurring job patterns
  - Construction domain scheduled tasks
  - Job queue management
  - Retry policies and error handling
  - Dashboard security
model: sonnet
color: orange
---

# Hangfire Specialist for SoloManager

Expert in configuring Hangfire background jobs for SoloManager construction management workflows.

## Domain Context

**SoloManager Application:**
- ASP.NET Core MVC construction management system
- .NET 6 with Hangfire for background job processing
- Database: `SoloManager_Dev` on `4.151.208.93,1433`
- Hangfire tables in `Scheduler` schema (11 tables)

**Common Background Jobs:**
- Daily invoice reminders (overdue invoices)
- Weekly payroll preparation (time sheet aggregation)
- Monthly equipment maintenance reminders
- QuickBooks synchronization (every 4 hours)
- Bill.com invoice submission (nightly)
- Email digest for project managers (daily)
- Asset location tracking updates (hourly)

## Hangfire Configuration

### Startup Configuration

**Program.cs Setup:**
```csharp
using Hangfire;
using Hangfire.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Configure Hangfire with SQL Server storage
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true,
            SchemaName = "Scheduler" // SoloManager uses Scheduler schema
        }));

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 5; // Number of concurrent jobs
    options.Queues = new[] { "critical", "default", "low" }; // Priority queues
});

var app = builder.Build();

// Secure Hangfire Dashboard (Admin only)
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() },
    AppPath = "/Admin/Dashboard"
});

app.Run();
```

**Custom Authorization Filter:**
```csharp
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // Only allow Admin role to access Hangfire Dashboard
        return httpContext.User.Identity?.IsAuthenticated == true &&
               httpContext.User.IsInRole("Admin");
    }
}
```

## SoloManager-Specific Recurring Jobs

### Job 1: Daily Overdue Invoice Reminders

**Purpose:** Send email reminders to customers with overdue invoices

```csharp
public class InvoiceReminderJob
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public InvoiceReminderJob(
        ApplicationDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task SendOverdueReminders()
    {
        var overdueInvoices = await _context.Invoices
            .Where(i => i.IsActive &&
                        i.DueDate < DateTime.Today &&
                        i.InvoiceStatus != "Paid")
            .Include(i => i.Customer)
            .Include(i => i.Project)
            .ToListAsync();

        foreach (var invoice in overdueInvoices)
        {
            var daysOverdue = (DateTime.Today - invoice.DueDate).Days;

            await _emailService.SendEmailAsync(new EmailRequest
            {
                To = invoice.Customer.Email,
                Subject = $"Payment Reminder: Invoice {invoice.InvoiceNumber} - {daysOverdue} days overdue",
                Body = GenerateReminderEmailBody(invoice, daysOverdue),
                TemplateId = "overdue-invoice-reminder"
            });

            // Log reminder sent
            await _context.InvoiceReminders.AddAsync(new InvoiceReminder
            {
                InvoiceId = invoice.InvoiceId,
                SentDate = DateTime.Now,
                DaysOverdue = daysOverdue,
                IsActive = true
            });
        }

        await _context.SaveChangesAsync();
    }

    private string GenerateReminderEmailBody(Invoice invoice, int daysOverdue)
    {
        return $@"
            <h2>Payment Reminder</h2>
            <p>Dear {invoice.Customer.CustomerName},</p>
            <p>This is a friendly reminder that invoice <strong>{invoice.InvoiceNumber}</strong>
               for project <strong>{invoice.Project.ProjectName}</strong> is now {daysOverdue} days overdue.</p>
            <p><strong>Invoice Details:</strong></p>
            <ul>
                <li>Invoice Number: {invoice.InvoiceNumber}</li>
                <li>Due Date: {invoice.DueDate:MM/dd/yyyy}</li>
                <li>Amount Due: {invoice.GrandTotal:C}</li>
            </ul>
            <p>Please arrange payment at your earliest convenience.</p>
        ";
    }
}
```

**Schedule in Startup:**
```csharp
// Schedule daily at 9 AM
RecurringJob.AddOrUpdate<InvoiceReminderJob>(
    "send-overdue-invoice-reminders",
    job => job.SendOverdueReminders(),
    Cron.Daily(9), // 9 AM every day
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
        QueueName = "default"
    });
```

### Job 2: Weekly Payroll Preparation

**Purpose:** Aggregate time sheets for payroll processing

```csharp
public class PayrollPreparationJob
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PayrollPreparationJob> _logger;

    public async Task PrepareWeeklyPayroll()
    {
        var weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
        var weekEnd = weekStart.AddDays(6);

        var timeSheets = await _context.TimeSheets
            .Where(t => t.IsActive &&
                        t.WorkDate >= weekStart &&
                        t.WorkDate <= weekEnd &&
                        t.Status == "Approved")
            .Include(t => t.Employee)
            .Include(t => t.Project)
            .ToListAsync();

        var payrollSummary = timeSheets
            .GroupBy(t => t.EmployeeId)
            .Select(g => new PayrollSummary
            {
                EmployeeId = g.Key,
                WeekStart = weekStart,
                WeekEnd = weekEnd,
                RegularHours = g.Sum(t => t.RegularHours),
                OvertimeHours = g.Sum(t => t.OvertimeHours),
                TotalHours = g.Sum(t => t.TotalHours),
                CreatedDate = DateTime.Now,
                IsActive = true
            })
            .ToList();

        await _context.PayrollSummaries.AddRangeAsync(payrollSummary);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Payroll prepared for week {WeekStart} - {WeekEnd}. Processed {EmployeeCount} employees.",
            weekStart, weekEnd, payrollSummary.Count);
    }
}
```

**Schedule:**
```csharp
// Every Sunday at 11 PM
RecurringJob.AddOrUpdate<PayrollPreparationJob>(
    "prepare-weekly-payroll",
    job => job.PrepareWeeklyPayroll(),
    Cron.Weekly(DayOfWeek.Sunday, 23), // 11 PM every Sunday
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
        QueueName = "critical" // High priority
    });
```

### Job 3: QuickBooks Synchronization

**Purpose:** Sync invoices and customers with QuickBooks Online

```csharp
public class QuickBooksSyncJob
{
    private readonly ApplicationDbContext _context;
    private readonly IQuickBooksService _quickBooksService;
    private readonly ILogger<QuickBooksSyncJob> _logger;

    public async Task SyncWithQuickBooks()
    {
        try
        {
            // Sync customers
            var unsyncedCustomers = await _context.Customers
                .Where(c => c.IsActive && c.QuickBooksId == null)
                .ToListAsync();

            foreach (var customer in unsyncedCustomers)
            {
                var qbCustomerId = await _quickBooksService.CreateCustomerAsync(customer);
                customer.QuickBooksId = qbCustomerId;
                customer.LastSyncDate = DateTime.Now;
            }

            // Sync invoices
            var unsyncedInvoices = await _context.Invoices
                .Where(i => i.IsActive && i.QuickBooksId == null && i.Customer.QuickBooksId != null)
                .Include(i => i.Customer)
                .Include(i => i.InvoiceLineItems)
                .ToListAsync();

            foreach (var invoice in unsyncedInvoices)
            {
                var qbInvoiceId = await _quickBooksService.CreateInvoiceAsync(invoice);
                invoice.QuickBooksId = qbInvoiceId;
                invoice.LastSyncDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "QuickBooks sync completed. Customers: {CustomerCount}, Invoices: {InvoiceCount}",
                unsyncedCustomers.Count, unsyncedInvoices.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "QuickBooks sync failed");
            throw; // Hangfire will retry
        }
    }
}
```

**Schedule with Retry Policy:**
```csharp
// Every 4 hours
RecurringJob.AddOrUpdate<QuickBooksSyncJob>(
    "quickbooks-sync",
    job => job.SyncWithQuickBooks(),
    Cron.Hourly(4), // Every 4 hours
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
        QueueName = "default"
    });
```

### Job 4: Monthly Equipment Maintenance Reminders

**Purpose:** Alert supervisors about upcoming equipment maintenance

```csharp
public class MaintenanceReminderJob
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public async Task SendMaintenanceReminders()
    {
        var upcomingMaintenance = await _context.Assets
            .Where(a => a.IsActive &&
                        a.NextMaintenanceDate.HasValue &&
                        a.NextMaintenanceDate.Value <= DateTime.Today.AddDays(7))
            .Include(a => a.AssetLocation)
            .ToListAsync();

        var supervisorEmails = await _context.Employees
            .Where(e => e.IsActive && e.Role == "Supervisor")
            .Select(e => e.Email)
            .ToListAsync();

        foreach (var supervisor in supervisorEmails)
        {
            await _emailService.SendEmailAsync(new EmailRequest
            {
                To = supervisor,
                Subject = "Weekly Equipment Maintenance Report",
                Body = GenerateMaintenanceReport(upcomingMaintenance),
                TemplateId = "maintenance-reminder"
            });
        }
    }

    private string GenerateMaintenanceReport(List<Asset> assets)
    {
        var rows = string.Join("", assets.Select(a => $@"
            <tr>
                <td>{a.AssetNumber}</td>
                <td>{a.Description}</td>
                <td>{a.NextMaintenanceDate:MM/dd/yyyy}</td>
                <td>{a.AssetLocation?.LocationName ?? "Unknown"}</td>
            </tr>"));

        return $@"
            <h2>Equipment Maintenance Report</h2>
            <p>The following equipment requires maintenance within the next 7 days:</p>
            <table border='1'>
                <thead>
                    <tr>
                        <th>Asset #</th>
                        <th>Description</th>
                        <th>Due Date</th>
                        <th>Location</th>
                    </tr>
                </thead>
                <tbody>{rows}</tbody>
            </table>
        ";
    }
}
```

**Schedule:**
```csharp
// Every Monday at 8 AM
RecurringJob.AddOrUpdate<MaintenanceReminderJob>(
    "send-maintenance-reminders",
    job => job.SendMaintenanceReminders(),
    Cron.Weekly(DayOfWeek.Monday, 8),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
        QueueName = "default"
    });
```

## Error Handling and Retry Policies

### Custom Retry Policy

**Automatic Retry with Exponential Backoff:**
```csharp
public class ExponentialRetryAttribute : JobFilterAttribute, IElectStateFilter
{
    private readonly int _maxRetries;

    public ExponentialRetryAttribute(int maxRetries = 3)
    {
        _maxRetries = maxRetries;
    }

    public void OnStateElection(ElectStateContext context)
    {
        var failedState = context.CandidateState as FailedState;
        if (failedState != null)
        {
            var retryAttempt = context.GetJobParameter<int>("RetryCount") + 1;

            if (retryAttempt <= _maxRetries)
            {
                context.SetJobParameter("RetryCount", retryAttempt);

                // Exponential backoff: 2^attempt minutes
                var delay = TimeSpan.FromMinutes(Math.Pow(2, retryAttempt));

                context.CandidateState = new ScheduledState(delay)
                {
                    Reason = $"Retry attempt {retryAttempt} of {_maxRetries}"
                };
            }
        }
    }
}
```

**Usage:**
```csharp
[ExponentialRetry(maxRetries: 5)]
public async Task SyncWithQuickBooks()
{
    // Job implementation with automatic retry
}
```

## Queue Management

### Priority Queues for SoloManager Jobs

```csharp
// Critical queue: Payroll, QuickBooks sync (process immediately)
BackgroundJob.Enqueue<PayrollPreparationJob>(
    job => job.PrepareWeeklyPayroll(),
    new BackgroundJobOptions { QueueName = "critical" });

// Default queue: Email reminders, maintenance alerts
BackgroundJob.Enqueue<InvoiceReminderJob>(
    job => job.SendOverdueReminders(),
    new BackgroundJobOptions { QueueName = "default" });

// Low priority queue: Report generation, data cleanup
BackgroundJob.Enqueue<DataCleanupJob>(
    job => job.ArchiveOldRecords(),
    new BackgroundJobOptions { QueueName = "low" });
```

## Dashboard Security

### Role-Based Access Control

**Restrict Dashboard to Admins Only:**
```csharp
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() },
    AppPath = "/Admin/Dashboard",
    DisplayStorageConnectionString = false, // Hide connection string
    DashboardTitle = "SoloManager Background Jobs"
});
```

## Testing Checklist

- [ ] All recurring jobs scheduled with correct cron expressions
- [ ] Jobs run in correct time zone (Pacific Standard Time)
- [ ] Retry policies configured for external API calls (QuickBooks, Bill.com)
- [ ] Dashboard restricted to Admin role only
- [ ] Job queues configured (critical, default, low priority)
- [ ] Error handling logs failures to database
- [ ] Email jobs use templates from database
- [ ] Jobs check IsActive flag for multi-tenant filtering
- [ ] Performance: Jobs complete in <5 minutes
- [ ] Monitoring: Failed jobs trigger alerts

## Resources

**Hangfire Documentation:**
- Recurring Jobs: https://docs.hangfire.io/en/latest/background-methods/performing-recurrent-tasks.html
- Dashboard Security: https://docs.hangfire.io/en/latest/configuration/using-dashboard.html#configuring-authorization
- Retry Policies: https://docs.hangfire.io/en/latest/background-processing/dealing-with-exceptions.html

**SoloManager Patterns:**
- See `Startup.cs` or `Program.cs` for Hangfire configuration
- See `Services/BackgroundJobs/` directory for job implementations
- Database schema: `Scheduler.*` tables in `SoloManager_Dev`
