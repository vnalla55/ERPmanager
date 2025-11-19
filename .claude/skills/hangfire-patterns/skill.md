---
name: hangfire-patterns
version: 1.0.0
category: background-jobs/scheduling
tags: [hangfire, background-jobs, scheduling, async-patterns, recurring-jobs]
description: Background job scheduling patterns using Hangfire for SoloManager recurring tasks and long-running operations. Use when configuring recurring jobs, implementing retry policies, monitoring job execution, or designing async job patterns for invoicing, notifications, and integrations.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager .NET 6.0 Background Job Infrastructure
related_agents: [hangfire-specialist, dotnet-async-specialist]
related_skills: [dotnet-performance-patterns, api-integration-resilience]
---

# Hangfire Patterns for SoloManager

## Overview
Comprehensive Hangfire background job patterns for SoloManager construction management system, covering job scheduling, retry policies, dashboard monitoring, and integration with QuickBooks/Bill.com sync operations.

## When to Use This Skill
- Configuring recurring background jobs (invoicing, notifications, data sync)
- Implementing retry policies for failed jobs
- Monitoring job execution via Hangfire dashboard
- Designing async job patterns for long-running operations
- Optimizing job queue performance and prioritization

---

## Hangfire Configuration in SoloManager

### Startup Configuration

```csharp
// Startup.cs - Configure Hangfire with SQL Server storage
public void ConfigureServices(IServiceCollection services)
{
    // Hangfire SQL Server storage
    services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(Configuration.GetConnectionString("DefaultConnection"),
            new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true,
                SchemaName = "Scheduler" // SoloManager uses Scheduler schema
            }));

    // Hangfire server with queue prioritization
    services.AddHangfireServer(options =>
    {
        options.Queues = new[] { "critical", "default", "low" };
        options.WorkerCount = Environment.ProcessorCount * 2;
        options.ServerTimeout = TimeSpan.FromMinutes(5);
        options.SchedulePollingInterval = TimeSpan.FromSeconds(15);
    });
}

public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    // Hangfire Dashboard with authorization
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAuthorizationFilter() },
        StatsPollingInterval = 2000 // 2 seconds for real-time updates
    });

    // Register recurring jobs
    ConfigureRecurringJobs();
}
```

### Dashboard Authorization Filter

```csharp
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // Only allow Admin and Supervisor roles
        return httpContext.User.Identity?.IsAuthenticated == true &&
               (httpContext.User.IsInRole("Admin") ||
                httpContext.User.IsInRole("Supervisor"));
    }
}
```

---

## Job Types and Patterns

### 1. Fire-and-Forget Jobs (One-Time Execution)

**Use When**: Immediate background processing without waiting for response

```csharp
// Send email notification after invoice created
public async Task<IActionResult> CreateInvoice(Invoice invoice)
{
    await _invoiceRepo.AddAsync(invoice);

    // Fire-and-forget email notification
    BackgroundJob.Enqueue<IEmailService>(x =>
        x.SendInvoiceCreatedNotificationAsync(invoice.Id));

    return Ok(invoice);
}
```

**Best Practices**:
- ✅ Use for non-critical operations (emails, notifications)
- ✅ Keep job execution time < 30 seconds
- ✅ Pass entity IDs, not full objects (avoid serialization issues)
- ❌ Don't use for critical operations requiring confirmation

### 2. Delayed Jobs (Execute After Delay)

**Use When**: Operations that should execute after specific time period

```csharp
// Send reminder email 7 days before invoice due date
public async Task<IActionResult> CreateInvoice(Invoice invoice)
{
    await _invoiceRepo.AddAsync(invoice);

    // Schedule reminder 7 days before due date
    var reminderDate = invoice.DueDate.AddDays(-7);
    var delay = reminderDate - DateTime.UtcNow;

    if (delay > TimeSpan.Zero)
    {
        BackgroundJob.Schedule<IEmailService>(
            x => x.SendInvoiceReminderAsync(invoice.Id),
            delay);
    }

    return Ok(invoice);
}
```

**SoloManager Examples**:
- Payment reminders (3 days, 1 day, day-of)
- Project milestone notifications
- Equipment rental expiration warnings
- Approval escalation (if no response in 48 hours)

### 3. Recurring Jobs (Scheduled Execution)

**Use When**: Operations that run on fixed schedule (cron expressions)

```csharp
private void ConfigureRecurringJobs()
{
    // QuickBooks invoice sync - Every 15 minutes during business hours
    RecurringJob.AddOrUpdate<IQuickBooksService>(
        "quickbooks-invoice-sync",
        x => x.SyncInvoicesAsync(),
        "*/15 6-18 * * 1-5", // Every 15 min, 6am-6pm, Mon-Fri
        new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
            QueueName = "critical"
        });

    // Bill.com attachment check - Daily at 2 AM
    RecurringJob.AddOrUpdate<IBillComService>(
        "billcom-attachment-check",
        x => x.CheckPendingAttachmentsAsync(),
        Cron.Daily(2), // 2:00 AM every day
        new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"),
            QueueName = "default"
        });

    // Email notification batch - Every 30 minutes
    RecurringJob.AddOrUpdate<IEmailService>(
        "email-notification-batch",
        x => x.ProcessPendingNotificationsAsync(),
        "*/30 * * * *", // Every 30 minutes
        new RecurringJobOptions { QueueName = "low" });

    // Purchase Order criteria validation - Every hour during business hours
    RecurringJob.AddOrUpdate<IPurchaseOrderService>(
        "po-criteria-validation",
        x => x.ValidatePendingPurchaseOrdersAsync(),
        "0 6-18 * * 1-5", // Hourly, 6am-6pm, Mon-Fri
        new RecurringJobOptions { QueueName = "default" });

    // Database cleanup - Weekly on Sunday at 3 AM
    RecurringJob.AddOrUpdate<IDatabaseCleanupService>(
        "database-cleanup",
        x => x.CleanupOldRecordsAsync(),
        Cron.Weekly(DayOfWeek.Sunday, 3),
        new RecurringJobOptions { QueueName = "low" });
}
```

**Cron Expression Reference**:
```
* * * * *    Field           Allowed Values
│ │ │ │ │
│ │ │ │ └──  Day of Week    0-6 (Sunday=0)
│ │ │ └────  Month          1-12
│ │ └──────  Day of Month   1-31
│ └────────  Hour           0-23
└──────────  Minute         0-59

Examples:
Cron.Minutely()              → */1 * * * *
Cron.Hourly()                → 0 * * * *
Cron.Daily(2)                → 0 2 * * *
Cron.Weekly(DayOfWeek.Monday, 9) → 0 9 * * 1
Cron.Monthly(15, 14, 30)     → 30 14 15 * *
```

### 4. Continuation Jobs (Chained Execution)

**Use When**: Second job depends on successful completion of first job

```csharp
// Chain jobs: Sync invoice → Update QB → Send confirmation
public async Task<IActionResult> ProcessInvoice(int invoiceId)
{
    // Job 1: Sync to QuickBooks
    var syncJobId = BackgroundJob.Enqueue<IQuickBooksService>(
        x => x.SyncInvoiceAsync(invoiceId));

    // Job 2: Update local status (runs after Job 1 succeeds)
    var updateJobId = BackgroundJob.ContinueJobWith<IInvoiceService>(
        syncJobId,
        x => x.UpdateQuickBooksSyncStatusAsync(invoiceId, true));

    // Job 3: Send confirmation email (runs after Job 2 succeeds)
    BackgroundJob.ContinueJobWith<IEmailService>(
        updateJobId,
        x => x.SendInvoiceSyncConfirmationAsync(invoiceId));

    return Accepted();
}
```

**SoloManager Workflow Examples**:
- Invoice workflow: Create → Sync QB → Generate PDF → Email customer
- PO workflow: Create → Get approvals → Sync Bill.com → Notify vendor
- Job ticket: Complete → Calculate costs → Create invoice → Update project

---

## Retry Policies and Error Handling

### Automatic Retry Attributes

```csharp
// SoloManager QuickBooks sync with retry
public class QuickBooksService : IQuickBooksService
{
    [AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 10, 30, 60, 300, 600 })]
    [DisableConcurrentExecution(timeoutInSeconds: 300)] // Prevent concurrent syncs
    public async Task SyncInvoicesAsync()
    {
        try
        {
            var invoices = await _invoiceRepo.GetUnsyncedInvoicesAsync();

            foreach (var invoice in invoices)
            {
                await SyncInvoiceToQuickBooksAsync(invoice);
            }
        }
        catch (QuickBooksException ex) when (ex.IsRateLimitError)
        {
            // Log and let Hangfire retry after delay
            _logger.LogWarning("QuickBooks rate limit hit. Hangfire will retry.");
            throw; // Re-throw for automatic retry
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "QuickBooks sync failed permanently after retries");
            throw;
        }
    }
}
```

### Custom Retry Policy with State Management

```csharp
public class RetryableBillComService : IBillComService
{
    [AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
    public async Task ProcessBillAsync(int billId)
    {
        var retryCount = JobStorage.Current.GetMonitoringApi()
            .FailedCount(new Hangfire.Storage.Monitoring.JobDetailsDto
            {
                JobId = BackgroundJob.GetCurrentJobId()
            });

        if (retryCount >= 2)
        {
            // Last attempt - use fallback strategy
            await FallbackProcessBillAsync(billId);
        }
        else
        {
            // Normal processing
            await _billComClient.ProcessBillAsync(billId);
        }
    }

    private async Task FallbackProcessBillAsync(int billId)
    {
        // Queue for manual review instead of failing completely
        await _billRepo.MarkForManualReviewAsync(billId,
            "Automatic processing failed after 3 attempts");

        await _emailService.NotifyAccountingTeamAsync(billId);
    }
}
```

---

## Queue Prioritization

### Queue Configuration

```csharp
// Define queue priorities in appsettings.json
{
  "Hangfire": {
    "Queues": {
      "Critical": {
        "Priority": 1,
        "MaxWorkers": 8,
        "Examples": ["payment-processing", "quickbooks-invoice-sync"]
      },
      "Default": {
        "Priority": 2,
        "MaxWorkers": 4,
        "Examples": ["email-notifications", "report-generation"]
      },
      "Low": {
        "Priority": 3,
        "MaxWorkers": 2,
        "Examples": ["database-cleanup", "audit-log-archival"]
      }
    }
  }
}
```

### Queue Assignment Best Practices

```csharp
// Critical queue - Financial operations, integrations
BackgroundJob.Enqueue<IPaymentService>(
    x => x.ProcessPaymentAsync(paymentId),
    new EnqueuedState("critical"));

// Default queue - Standard operations
BackgroundJob.Enqueue<IReportService>(
    x => x.GenerateMonthlyReportAsync(projectId),
    new EnqueuedState("default"));

// Low priority queue - Cleanup, maintenance
BackgroundJob.Enqueue<ICleanupService>(
    x => x.ArchiveOldLogsAsync(),
    new EnqueuedState("low"));
```

**SoloManager Queue Strategy**:
- **Critical**: Payment processing, QuickBooks sync, Bill.com sync, approval notifications
- **Default**: Email notifications, report generation, data validation, PDF creation
- **Low**: Database cleanup, log archival, cache warming, metrics collection

---

## Dashboard Monitoring

### Dashboard Features

**URL**: `/hangfire` (requires Admin/Supervisor role)

**Key Metrics**:
- **Succeeded Jobs**: Total successful executions
- **Failed Jobs**: Jobs that exceeded retry attempts
- **Processing Jobs**: Currently executing
- **Scheduled Jobs**: Delayed jobs waiting for execution time
- **Recurring Jobs**: Cron-based scheduled jobs
- **Servers**: Active Hangfire server instances

### Custom Dashboard Filters

```csharp
public class SoloManagerDashboardFilter : IDashboardAsyncAuthorizationFilter
{
    public async Task<bool> AuthorizeAsync(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var user = httpContext.User;

        if (!user.Identity?.IsAuthenticated ?? true)
            return false;

        // Admin - full access
        if (user.IsInRole("Admin"))
            return true;

        // Supervisor - read-only access (no job deletion/retry)
        if (user.IsInRole("Supervisor"))
        {
            var request = httpContext.Request;
            return request.Method == "GET"; // Read-only
        }

        return false;
    }
}
```

### Performance Monitoring

```csharp
// Add performance tracking to jobs
public class PerformanceTrackingFilter : JobFilterAttribute, IServerFilter
{
    public void OnPerforming(PerformingContext filterContext)
    {
        filterContext.Items["StartTime"] = DateTime.UtcNow;
    }

    public void OnPerformed(PerformedContext filterContext)
    {
        var startTime = (DateTime)filterContext.Items["StartTime"];
        var duration = DateTime.UtcNow - startTime;

        if (duration > TimeSpan.FromMinutes(5))
        {
            // Alert for long-running jobs
            var logger = filterContext.GetJobParameter<ILogger>("logger");
            logger?.LogWarning(
                "Job {JobName} took {Duration}ms to complete",
                filterContext.BackgroundJob.Job.Type.Name,
                duration.TotalMilliseconds);
        }
    }
}

// Register globally
GlobalJobFilters.Filters.Add(new PerformanceTrackingFilter());
```

---

## Performance Optimization

### 1. Batch Processing Pattern

```csharp
// ❌ BAD: Process one invoice at a time (100 jobs = 100 DB connections)
foreach (var invoice in invoices)
{
    BackgroundJob.Enqueue<IQuickBooksService>(x =>
        x.SyncInvoiceAsync(invoice.Id));
}

// ✅ GOOD: Batch process (1 job = 1 DB connection, bulk API call)
BackgroundJob.Enqueue<IQuickBooksService>(x =>
    x.SyncInvoicesBatchAsync(invoices.Select(i => i.Id).ToList()));

// Implementation
public async Task SyncInvoicesBatchAsync(List<int> invoiceIds)
{
    const int batchSize = 50; // QuickBooks API limit

    for (int i = 0; i < invoiceIds.Count; i += batchSize)
    {
        var batch = invoiceIds.Skip(i).Take(batchSize).ToList();
        var invoices = await _invoiceRepo.GetByIdsAsync(batch);

        await _quickBooksClient.BatchCreateInvoicesAsync(invoices);

        // Small delay between batches to avoid rate limiting
        if (i + batchSize < invoiceIds.Count)
            await Task.Delay(1000);
    }
}
```

### 2. Idempotent Job Design

```csharp
// Ensure jobs can safely retry without side effects
[AutomaticRetry(Attempts = 3)]
public async Task ProcessInvoiceAsync(int invoiceId)
{
    var invoice = await _invoiceRepo.GetByIdAsync(invoiceId);

    // Check if already processed (idempotency check)
    if (invoice.QuickBooksId != null)
    {
        _logger.LogInformation("Invoice {InvoiceId} already synced to QuickBooks", invoiceId);
        return; // Safe to skip
    }

    // Process only if not already done
    var qbInvoice = await _quickBooksClient.CreateInvoiceAsync(invoice);

    // Use transaction to ensure atomicity
    using var transaction = await _dbContext.Database.BeginTransactionAsync();
    try
    {
        invoice.QuickBooksId = qbInvoice.Id;
        invoice.QuickBooksSyncDate = DateTime.UtcNow;
        await _invoiceRepo.UpdateAsync(invoice);

        await transaction.CommitAsync();
    }
    catch
    {
        await transaction.RollbackAsync();
        throw; // Let Hangfire retry
    }
}
```

### 3. Transaction-Wrapped Operations

```csharp
public async Task ProcessJobTicketCompletionAsync(int jobTicketId)
{
    using var transaction = await _dbContext.Database.BeginTransactionAsync();
    try
    {
        // Step 1: Mark job ticket complete
        var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
        jobTicket.Status = JobTicketStatus.Completed;
        jobTicket.CompletedDate = DateTime.UtcNow;
        await _jobTicketRepo.UpdateAsync(jobTicket);

        // Step 2: Calculate final costs
        var costs = await _costCalculationService.CalculateFinalCostsAsync(jobTicketId);

        // Step 3: Create invoice
        var invoice = new Invoice
        {
            JobTicketId = jobTicketId,
            TotalAmount = costs.TotalAmount,
            CreatedDate = DateTime.UtcNow
        };
        await _invoiceRepo.AddAsync(invoice);

        // Step 4: Update project billing
        await _projectService.UpdateBillingAsync(jobTicket.ProjectId, costs.TotalAmount);

        await transaction.CommitAsync();

        // Step 5: Enqueue notification job (outside transaction)
        BackgroundJob.Enqueue<IEmailService>(x =>
            x.SendJobTicketCompletedNotificationAsync(jobTicketId));
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        _logger.LogError(ex, "Failed to process job ticket {JobTicketId}", jobTicketId);
        throw; // Let Hangfire retry entire operation
    }
}
```

---

## Best Practices

### ✅ DO:
1. **Pass entity IDs, not full objects** (avoid serialization issues)
2. **Use transactions for multi-step operations** (ensure atomicity)
3. **Design idempotent jobs** (safe to retry without duplicates)
4. **Use queue prioritization** (critical jobs get processed first)
5. **Monitor dashboard regularly** (identify failing jobs quickly)
6. **Set appropriate retry limits** (don't retry forever)
7. **Log extensively** (track job execution history)
8. **Use continuation jobs for workflows** (chain dependent operations)

### ❌ DON'T:
1. **Don't pass large objects** (use IDs and fetch from database)
2. **Don't use Thread.Sleep** (use async Task.Delay)
3. **Don't ignore exceptions** (log and re-throw for retry)
4. **Don't create infinite retry loops** (set max attempts)
5. **Don't process in foreground** (use background jobs for long operations)
6. **Don't skip idempotency checks** (jobs may retry unexpectedly)
7. **Don't use default queue for everything** (prioritize critical jobs)
8. **Don't forget transaction wrappers** (partial updates cause data corruption)

---

## Testing Hangfire Jobs

### Unit Testing Background Jobs

```csharp
public class QuickBooksServiceTests
{
    [Fact]
    public async Task SyncInvoiceAsync_WhenSuccessful_UpdatesQuickBooksId()
    {
        // Arrange
        var mockRepo = new Mock<IInvoiceRepo>();
        var mockClient = new Mock<IQuickBooksClient>();
        var invoice = new Invoice { Id = 1, QuickBooksId = null };

        mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);
        mockClient.Setup(c => c.CreateInvoiceAsync(invoice))
            .ReturnsAsync(new QBInvoice { Id = "QBO-12345" });

        var service = new QuickBooksService(mockRepo.Object, mockClient.Object);

        // Act
        await service.SyncInvoiceAsync(1);

        // Assert
        mockRepo.Verify(r => r.UpdateAsync(It.Is<Invoice>(i =>
            i.QuickBooksId == "QBO-12345")), Times.Once);
    }

    [Fact]
    public async Task SyncInvoiceAsync_WhenAlreadySynced_SkipsProcessing()
    {
        // Arrange
        var mockRepo = new Mock<IInvoiceRepo>();
        var mockClient = new Mock<IQuickBooksClient>();
        var invoice = new Invoice { Id = 1, QuickBooksId = "QBO-EXISTING" };

        mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);

        var service = new QuickBooksService(mockRepo.Object, mockClient.Object);

        // Act
        await service.SyncInvoiceAsync(1);

        // Assert (idempotency - no API call made)
        mockClient.Verify(c => c.CreateInvoiceAsync(It.IsAny<Invoice>()), Times.Never);
    }
}
```

---

## Related Skills
- **dotnet-performance-patterns**: Async/await best practices for job implementations
- **api-integration-resilience**: Retry policies for external API calls in jobs

---

## Resources

**Hangfire Documentation**: https://docs.hangfire.io/
**SoloManager Dashboard**: https://localhost:5002/hangfire
**Cron Expression Reference**: https://crontab.guru/

---

**Version:** 1.0.0
**Last Updated:** 2025-11-18
**Applies To:** SoloManager Background Job Infrastructure
