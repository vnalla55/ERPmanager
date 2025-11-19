# SoloManager Project-Specific Agents

**Last Updated:** 2025-11-19
**Total Core Agents:** 9
**Category:** solomanager
**Project:** SoloManager Construction Management System

---

## Overview

SoloManager has 9 core specialized agents providing deep domain expertise for construction management workflows, .NET 6 backend optimization, database performance tuning, and third-party integrations. These agents have intimate knowledge of SoloManager's business logic, database schema, and technology stack.

**Database:** `SoloManager_Dev` on `4.151.208.93,1433` (379 tables: 368 dbo + 11 Scheduler)

**Technology Stack:** .NET 6, ASP.NET Core MVC, Entity Framework Core 6.x, SQL Server, Telerik UI, Hangfire

---

## Agent Selection Protocol

**CRITICAL RULE: Always use SoloManager project agents BEFORE falling back to global agents.**

**Decision Tree:**
```
Task involves SoloManager business logic (job tickets, invoices, equipment)?
  YES → Use construction-domain-expert
  NO  → Continue

Task involves database schema, migrations, or N+1 queries?
  YES → Use efcore-migration-specialist or sql-server-optimizer
  NO  → Continue

Task involves .NET 6 async/await patterns or dependency injection?
  YES → Use dotnet-async-specialist or dotnet-core-specialist
  NO  → Continue

Task involves external API integrations (QuickBooks, Bill.com)?
  YES → Use api-resilience-specialist
  NO  → Continue

Task involves Telerik UI optimization or Grid performance?
  YES → Use telerik-ui-specialist
  NO  → Continue

Task involves ASP.NET Core MVC patterns or routing?
  YES → Use aspnet-mvc-specialist
  NO  → Continue

Task involves background jobs or scheduling?
  YES → Use hangfire-specialist
  NO  → Use global agent
```

---

## Core Agent Inventory

### 1. construction-domain-expert

**Purpose:** Construction management business logic validation and workflow expertise

**File:** `.claude/agents/construction-domain-expert.md` (701 lines)

**Expertise:**
- Construction project lifecycle (estimation, bidding, execution, closeout)
- Equipment rental and fleet management workflows
- Job ticket and work order management
- Financial operations (AR/AP, job costing, progress billing)
- Vendor and procurement management
- OSHA safety compliance and prevailing wage requirements
- Financial reporting and audit trail compliance

**Key Business Rules:**
- Job ticket approval hierarchy ($0-5K auto, $5K-25K manager, >$25K executive)
- Equipment rental rate calculation (hourly, daily, weekly, monthly optimization)
- Purchase order approval workflow (varies by dollar amount)
- Three-way matching (PO, receipt, invoice validation)
- Status transition validation (prevents invalid state changes)
- Cascade delete protection (preserves audit trail)
- Financial period locking (prevents modifications to closed periods)

**Use Cases:**
- Validate job ticket approval workflow before code changes
- Verify invoice generation logic preserves business rules
- Ensure equipment reservation system maintains availability rules
- Validate purchase order approval hierarchy
- Confirm compliance with OSHA/GAAP/tax regulations
- Review change order management workflow
- Audit financial calculations (retention, sales tax, markups)

**Activation Triggers:**
- Business logic questions: "How does job ticket approval work?"
- Workflow validation: "Does this preserve approval hierarchy?"
- Data integrity: "Can we delete a project with active job tickets?"
- Financial accuracy: "How are rental rates calculated?"

**Example:**
```
User: "Can we allow supervisors to approve invoices over $50K?"

construction-domain-expert validates:
✅ Current rule: >$25K requires executive approval
❌ Proposed change violates approval hierarchy
⚠️  Risk: Compliance issue, audit trail concern
✅ Recommendation: Keep existing rule, create exception workflow
```

---

### 2. efcore-migration-specialist

**Purpose:** Entity Framework Core migrations for construction domain schema

**File:** `.claude/agents/efcore-migration-specialist.md` (535 lines)

**Expertise:**
- EF Core 6.x migrations for SoloManager database
- Construction domain schema modeling
- Data seeding strategies for master data
- Multi-tenant migration patterns (IsActive soft deletes)
- Zero-downtime deployment strategies
- Filtered indexes for active records
- Foreign key relationships with ReferentialAction.Restrict

**Key Patterns:**
- **Multi-tenant entities**: Every table has IsActive, CreatedDate, ModifiedDate
- **Decimal precision**: 18,2 for financial data, 10,3 for quantities
- **Audit fields**: CreatedByUserId, ModifiedByUserId, ApprovedByUserId
- **Filtered indexes**: `WHERE IsActive = 1` for performance
- **No cascade deletes**: All foreign keys use Restrict (preserve audit trail)
- **Zero-downtime**: Add columns as nullable first, backfill, then make required

**Use Cases:**
- Create migration for new ProjectBudgetTracking table
- Add QuickBooks integration fields (QuickBooksId, LastSyncDate)
- Seed master data (invoice statuses, user roles, equipment types)
- Add indexes for slow queries (JobTickets, Invoices, Projects)
- Modify table schema with zero downtime
- Backfill existing data during migration
- Validate migration rollback scenarios

**Migration Workflow:**
```bash
# Create migration
cd Rogue.API
dotnet ef migrations add AddProjectBudgetTracking --context ApplicationDbContext

# Preview SQL
dotnet ef migrations script AddProjectBudgetTracking --output Migration.sql

# Apply to dev database
dotnet ef database update --context ApplicationDbContext
```

**Example Migration:**
```csharp
public partial class AddProjectBudgetTracking : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProjectBudgets",
            columns: table => new
            {
                ProjectBudgetId = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(nullable: false),
                BudgetedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                CreatedDate = table.Column<DateTime>(nullable: false, defaultValueSql: "GETDATE()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectBudgets", x => x.ProjectBudgetId);
                table.ForeignKey(
                    name: "FK_ProjectBudgets_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "ProjectId",
                    onDelete: ReferentialAction.Restrict); // NEVER Cascade
            });

        migrationBuilder.CreateIndex(
            name: "IX_ProjectBudgets_IsActive",
            table: "ProjectBudgets",
            column: "IsActive",
            filter: "[IsActive] = 1"); // Filtered index
    }
}
```

---

### 3. hangfire-specialist

**Purpose:** Background job scheduling for construction management workflows

**File:** `.claude/agents/hangfire-specialist.md` (513 lines)

**Expertise:**
- Hangfire recurring job patterns (cron expressions, time zones)
- Construction domain scheduled tasks
- Job queue management (critical, default, low priority)
- Retry policies and error handling
- Dashboard security (Admin role only)
- SQL Server storage configuration (Scheduler schema)

**Common Background Jobs:**
- Daily invoice reminders (overdue invoices at 9 AM PST)
- Weekly payroll preparation (Sundays 11 PM)
- QuickBooks synchronization (every 4 hours)
- Monthly equipment maintenance reminders
- Bill.com invoice submission (nightly)
- Email digest for project managers (daily)
- Asset location tracking updates (hourly)

**Use Cases:**
- Schedule daily overdue invoice email reminders
- Configure weekly payroll time sheet aggregation
- Set up QuickBooks sync with retry policy
- Create equipment maintenance alert workflow
- Configure job queues (critical for payroll, low for reports)
- Secure Hangfire dashboard for Admin role only
- Implement exponential retry with Polly for external APIs

**Configuration Example:**
```csharp
// Startup.cs - Hangfire configuration
builder.Services.AddHangfire(config => config
    .UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new SqlServerStorageOptions
        {
            SchemaName = "Scheduler" // SoloManager uses Scheduler schema
        }));

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 5;
    options.Queues = new[] { "critical", "default", "low" };
});

// Schedule recurring jobs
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

**Retry Policy Example:**
```csharp
[ExponentialRetry(maxRetries: 5)]
public async Task SyncWithQuickBooks()
{
    // Automatic retry with exponential backoff: 2^attempt minutes
    // 1st retry: 2 min, 2nd: 4 min, 3rd: 8 min, 4th: 16 min, 5th: 32 min
}
```

---

### 4. sql-server-optimizer

**Purpose:** SQL Server performance optimization for construction data

**File:** `.claude/agents/sql-server-optimizer.md` (400 lines)

**Expertise:**
- SQL Server query optimization for SoloManager_Dev
- Index design and tuning (filtered, covering, foreign key)
- Execution plan analysis (seek vs scan, key lookups)
- Multi-tenant query patterns (IsActive filtering)
- Construction domain schema knowledge

**Common Performance Issues:**
- **Missing IsActive indexes**: Every query uses `WHERE IsActive = 1` but no filtered index
- **N+1 queries**: Lazy loading causes 201 queries instead of 1 with joins
- **Slow invoice totals**: Subqueries instead of indexed views or denormalized columns
- **Missing FK indexes**: Joins on ProjectId, CustomerId slow without indexes

**Use Cases:**
- Diagnose slow JobTicket grid loading (10+ seconds)
- Create filtered indexes for `WHERE IsActive = 1` queries
- Fix N+1 queries with Include() or ProjectTo()
- Optimize invoice total calculations with indexed views
- Add covering indexes for Telerik Grid queries
- Analyze execution plans for table scans
- Weekly index maintenance (rebuild fragmented indexes)

**Index Design Patterns:**

**Pattern 1: Filtered Index for Active Records**
```sql
CREATE NONCLUSTERED INDEX IX_JobTickets_IsActive_Includes
ON dbo.JobTickets (JobTicketId)
INCLUDE (ProjectId, CustomerId, JobTicketNumber, TicketDate, TotalAmount)
WHERE IsActive = 1; -- Only index active records (smaller, faster)
```

**Pattern 2: Covering Index for Grids**
```sql
CREATE NONCLUSTERED INDEX IX_JobTickets_Covering
ON dbo.JobTickets (TicketDate DESC, JobTicketNumber)
INCLUDE (JobTicketId, ProjectId, CustomerId, TotalAmount, Status, IsActive)
WHERE IsActive = 1;
-- Benefits: Index seek, sorted by default sort, covers all displayed columns
```

**Pattern 3: Foreign Key Indexes**
```sql
-- Check for missing FK indexes
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('JobTickets', 'Invoices');

-- Create missing indexes
CREATE NONCLUSTERED INDEX IX_JobTickets_ProjectId ON dbo.JobTickets (ProjectId);
CREATE NONCLUSTERED INDEX IX_JobTickets_CustomerId ON dbo.JobTickets (CustomerId);
```

**Query Optimization Example:**

**Before: 8 second query**
```sql
SELECT
    p.ProjectId,
    (SELECT SUM(TotalAmount) FROM JobTickets WHERE ProjectId = p.ProjectId AND IsActive = 1) AS TotalBilled,
    (SELECT SUM(TotalAmount) FROM PurchaseOrders WHERE ProjectId = p.ProjectId AND IsActive = 1) AS TotalCosts
FROM Projects p
WHERE p.IsActive = 1;
```

**After: 0.3 second query**
```sql
SELECT
    p.ProjectId,
    ISNULL(jt.TotalBilled, 0) AS TotalBilled,
    ISNULL(po.TotalCosts, 0) AS TotalCosts
FROM Projects p
LEFT JOIN (
    SELECT ProjectId, SUM(TotalAmount) AS TotalBilled
    FROM JobTickets WHERE IsActive = 1 GROUP BY ProjectId
) jt ON p.ProjectId = jt.ProjectId
LEFT JOIN (
    SELECT ProjectId, SUM(TotalAmount) AS TotalCosts
    FROM PurchaseOrders WHERE IsActive = 1 GROUP BY ProjectId
) po ON p.ProjectId = po.ProjectId
WHERE p.IsActive = 1;
```

---

### 5. telerik-ui-specialist

**Purpose:** Telerik UI for ASP.NET Core optimization for SoloManager

**File:** `.claude/agents/telerik-ui-specialist.md` (325 lines)

**Expertise:**
- Telerik UI for ASP.NET Core (Grid, DropDownList, DatePicker, Upload)
- Server-side paging and filtering for large datasets
- AutoMapper ProjectTo() for eliminating N+1 queries
- Data binding optimization for SoloManager entities
- Client-side performance tuning

**Common Components:**
- **Grid**: Job tickets, invoices, purchase orders, projects
- **DropDownList**: Projects, customers, vendors, employees, equipment
- **AutoComplete**: Large lists (5000+ customers) with server filtering
- **DatePicker**: Invoice dates, job ticket dates, project start/end dates
- **Upload**: Project documents, invoice attachments, employee files

**Use Cases:**
- Fix slow Grid loading (10+ seconds for 10,000 records)
- Eliminate N+1 queries with ProjectTo()
- Implement server-side paging for large datasets
- Replace DropDownList with AutoComplete for 5000+ items
- Configure multi-tenant filtering (IsActive) on all grids
- Implement role-based data filtering (Admin, Supervisor, Employee)

**Grid Optimization Pattern:**

**BEFORE: Loads ALL data (SLOW)**
```csharp
public async Task<JsonResult> GetJobTickets()
{
    var tickets = await _jobTicketRepo.GetAllAsync(); // Loads ALL records
    var model = tickets.Select(t => new JobTicketViewModel
    {
        ProjectName = t.Project.ProjectName,  // N+1 query!
        CustomerName = t.Customer.CustomerName // N+1 query!
    }).ToList();
    return Json(model);
}
```

**AFTER: Server-side paging + ProjectTo (FAST)**
```csharp
public async Task<JsonResult> GetJobTickets([DataSourceRequest] DataSourceRequest request)
{
    var query = _context.JobTickets
        .Where(t => t.IsActive) // Multi-tenant filter
        .ProjectTo<JobTicketViewModel>(_mapper.ConfigurationProvider); // ONE query with joins

    var result = await query.ToDataSourceResultAsync(request); // Server-side paging
    return Json(result);
}
```

**Grid Configuration:**
```cshtml
@(Html.Kendo().Grid<JobTicketViewModel>()
    .Name("jobTicketsGrid")
    .Columns(columns =>
    {
        columns.Bound(j => j.JobTicketNumber).Title("Ticket #");
        columns.Bound(j => j.ProjectName).Title("Project");
        columns.Bound(j => j.CustomerName).Title("Customer");
        columns.Bound(j => j.TotalAmount).Format("{0:C}");
    })
    .Pageable(p => p.PageSizes(new[] { 10, 25, 50, 100 }))
    .Sortable()
    .Filterable()
    .DataSource(dataSource => dataSource
        .Ajax()
        .PageSize(25)
        .ServerOperation(true) // CRITICAL: Server-side processing
        .Model(m => m.Id(j => j.JobTicketId))
        .Read(read => read.Action("GetJobTickets", "JobTicket"))
    )
)
```

**AutoComplete for Large Lists:**
```csharp
public async Task<JsonResult> SearchCustomers(string filter)
{
    var customers = await _context.Customers
        .Where(c => c.IsActive && c.CustomerName.Contains(filter))
        .OrderBy(c => c.CustomerName)
        .Take(50) // Limit results
        .Select(c => new { value = c.CustomerId, text = c.CustomerName })
        .ToListAsync();
    return Json(customers);
}
```

---

### 6. aspnet-mvc-specialist

**Purpose:** ASP.NET Core MVC patterns for SoloManager web layer

**File:** `.claude/agents/aspnet-mvc-specialist.md` (stub - needs expansion)

**Expertise:**
- ASP.NET Core MVC controller design patterns
- Routing and action filters
- Model binding and validation
- View composition and partial views
- Session management and authentication
- API consumption from Rogue.API layer

**Use Cases:**
- Design JobTicketController with CRUD + role-based authorization
- Implement custom action filters for audit logging
- Configure routing for RESTful endpoints
- Validate model binding for complex forms
- Compose views with partial views for reusability
- Manage session state for user preferences

**Example Controller Pattern:**
```csharp
[Authorize(Roles = "Admin,Supervisor")]
public class JobTicketController : Controller
{
    private readonly IJobTicketService _jobTicketService;

    public JobTicketController(IJobTicketService jobTicketService)
    {
        _jobTicketService = jobTicketService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Render grid view
        return View();
    }

    [HttpPost]
    public async Task<JsonResult> GetJobTickets([DataSourceRequest] DataSourceRequest request)
    {
        // API call for data
        var result = await _jobTicketService.GetJobTicketsAsync(request);
        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobTicketViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _jobTicketService.CreateJobTicketAsync(model);
        return RedirectToAction(nameof(Index));
    }
}
```

---

### 7. dotnet-core-specialist

**Purpose:** .NET 6 patterns, dependency injection, and middleware

**File:** `.claude/agents/dotnet-core-specialist.md` (stub - needs expansion)

**Expertise:**
- .NET 6 dependency injection patterns
- Startup configuration and middleware pipelines
- Service lifetime management (Scoped, Singleton, Transient)
- Configuration management (appsettings.json, environment variables)
- Logging and error handling middleware

**Use Cases:**
- Register repositories and services in Program.cs
- Configure middleware pipeline (authentication, logging, error handling)
- Implement custom middleware for request/response logging
- Manage service lifetimes (DbContext as Scoped, Configuration as Singleton)
- Configure environment-specific settings (LOCAL, STAGING, PROD)

**Dependency Injection Pattern:**
```csharp
// Program.cs - Service registration
builder.Services.AddScoped<IJobTicketRepo, JobTicketRepo>();
builder.Services.AddScoped<IJobTicketService, JobTicketService>();
builder.Services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Middleware pipeline
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});
```

---

### 8. api-resilience-specialist

**Purpose:** External API integration reliability (QuickBooks, Bill.com)

**File:** `.claude/agents/api-resilience-specialist.md` (stub - needs expansion)

**Expertise:**
- Retry policies with Polly for external API calls
- Circuit breaker patterns for fault tolerance
- Timeout and throttling strategies
- OAuth token refresh handling
- Error handling and logging for integrations

**Use Cases:**
- Add retry policy for QuickBooks API calls (3 retries with exponential backoff)
- Implement circuit breaker for Bill.com integration
- Handle OAuth token expiration and automatic refresh
- Configure timeout policies (30s for normal, 60s for bulk operations)
- Log integration failures for monitoring and alerting

**Retry Policy Example:**
```csharp
// Configure Polly retry policy
var retryPolicy = Policy
    .Handle<HttpRequestException>()
    .Or<TimeoutException>()
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
        onRetry: (exception, timeSpan, retryCount, context) =>
        {
            _logger.LogWarning($"Retry {retryCount} for QuickBooks API after {timeSpan}");
        });

public async Task<Invoice> SyncInvoiceToQuickBooksAsync(int invoiceId)
{
    return await retryPolicy.ExecuteAsync(async () =>
    {
        var invoice = await _context.Invoices.FindAsync(invoiceId);
        var qbInvoice = await _quickBooksClient.CreateInvoiceAsync(invoice);
        invoice.QuickBooksId = qbInvoice.Id;
        await _context.SaveChangesAsync();
        return invoice;
    });
}
```

---

### 9. dotnet-async-specialist

**Purpose:** Async/await conversion and concurrency optimization

**File:** `.claude/agents/dotnet-async-specialist.md` (stub - needs expansion)

**Expertise:**
- Async/await best practices for .NET 6
- Eliminate sync-over-async anti-patterns (.Result, .Wait())
- Fix deadlocks in async code
- Improve concurrency with Task.WhenAll
- ConfigureAwait(false) for library code

**Use Cases:**
- Convert synchronous repository methods to async
- Eliminate .Result and .Wait() calls (causes deadlocks)
- Fix async void methods (should be async Task)
- Optimize parallel operations with Task.WhenAll
- Resolve async deadlocks in ASP.NET Core

**Anti-Pattern Fix:**

**BEFORE: Sync-over-async (DEADLOCK RISK)**
```csharp
public List<JobTicket> GetJobTickets()
{
    var tickets = _context.JobTickets.ToListAsync().Result; // DEADLOCK!
    return tickets;
}
```

**AFTER: Proper async/await**
```csharp
public async Task<List<JobTicket>> GetJobTicketsAsync()
{
    var tickets = await _context.JobTickets.ToListAsync();
    return tickets;
}
```

**Parallel Operations:**
```csharp
// BEFORE: Sequential (slow)
var projects = await _projectService.GetProjectsAsync();
var invoices = await _invoiceService.GetInvoicesAsync();
var jobTickets = await _jobTicketService.GetJobTicketsAsync();

// AFTER: Parallel (fast)
var projectsTask = _projectService.GetProjectsAsync();
var invoicesTask = _invoiceService.GetInvoicesAsync();
var jobTicketsTask = _jobTicketService.GetJobTicketsAsync();
await Task.WhenAll(projectsTask, invoicesTask, jobTicketsTask);
var projects = projectsTask.Result;
var invoices = invoicesTask.Result;
var jobTickets = jobTicketsTask.Result;
```

---

## Quick Reference

**Need to...** → **Use Agent** → **Example Task**

| Need to... | Use Agent | Example Task |
|------------|-----------|--------------|
| Validate business logic | construction-domain-expert | Verify job ticket approval hierarchy before code change |
| Add database table | efcore-migration-specialist | Create ProjectBudgetTracking table with multi-tenant fields |
| Optimize slow query | sql-server-optimizer | Fix JobTicket grid loading >2 seconds with indexes |
| Fix Telerik Grid performance | telerik-ui-specialist | Implement server-side paging with DataSourceRequest |
| Design MVC controller | aspnet-mvc-specialist | JobTicketController with CRUD + role-based auth |
| Configure dependency injection | dotnet-core-specialist | Register repositories, services in Program.cs |
| Fix QuickBooks sync | api-resilience-specialist | Add retry policy for OAuth token refresh |
| Fix async deadlock | dotnet-async-specialist | Eliminate .Result/.Wait() in repository methods |
| Schedule background job | hangfire-specialist | Daily invoice reminders at 9 AM PST |

---

## Multi-Agent Workflows

### Workflow 1: Feature Development (TDD + Domain + Security)

**Scenario:** Add new "Equipment Rental Rate Override" feature

**Steps:**
1. **construction-domain-expert** - Validate business rules (customer-specific rates, approval workflow)
2. **efcore-migration-specialist** - Create migration for EquipmentRateOverrides table
3. **sql-server-optimizer** - Add indexes for rate lookup queries
4. **aspnet-mvc-specialist** - Design RateOverrideController with CRUD
5. **telerik-ui-specialist** - Implement Grid with server-side paging
6. **dotnet-async-specialist** - Ensure all repository methods are async

### Workflow 2: Bug Investigation (N+1 Query Fix)

**Scenario:** Invoice grid loading very slowly (10+ seconds)

**Steps:**
1. **sql-server-optimizer** - Diagnose N+1 query pattern (201 queries instead of 1)
2. **telerik-ui-specialist** - Fix with ProjectTo() and server-side paging
3. **efcore-migration-specialist** - Add filtered index for `WHERE IsActive = 1`
4. **construction-domain-expert** - Validate business logic preserved (invoice totals correct)

### Workflow 3: External Integration (QuickBooks Sync Reliability)

**Scenario:** QuickBooks sync failing intermittently

**Steps:**
1. **api-resilience-specialist** - Add retry policy with exponential backoff
2. **hangfire-specialist** - Schedule recurring sync job (every 4 hours)
3. **dotnet-async-specialist** - Fix async/await issues in sync service
4. **construction-domain-expert** - Validate financial data integrity after sync

---

## Agent Architecture

### Coordination Agents (Business Validation)

**construction-domain-expert** - Read/Grep only, validates business logic, no code modifications

### Implementation Agents (Technical Execution)

All other agents can modify code, execute migrations, configure services, optimize queries.

### Parallel vs Sequential Execution

**Parallel (Independent Tasks):**
- sql-server-optimizer + efcore-migration-specialist (index + migration)
- telerik-ui-specialist + aspnet-mvc-specialist (UI + controller)

**Sequential (Dependent Tasks):**
- construction-domain-expert validates → efcore-migration-specialist implements
- sql-server-optimizer diagnoses → telerik-ui-specialist fixes

---

## Resources

**Agent Directory:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\`

**Project Documentation:**
- Main CLAUDE.md: `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\CLAUDE.md`
- Business Domains: `docs/architecture/business-domains.md`
- Error-Specialist Mapping: `docs/specialists/error-specialist-mapping.md`
- Deletion Protocol: `docs/protocols/deletion-protocol.md`

**Database Access:**
- Use `mcp__mssql__*` tools for schema inspection
- Database: `SoloManager_Dev` on `4.151.208.93,1433`
- Verify connection before operations: `mssql: list_table`

**MCP Tools:**
- `mssql: read_data` - Query database
- `mssql: describe_table` - View table schema
- `filesystem: read_file` - Read C# files
- `sequential-thinking: sequentialthinking` - Complex problem-solving

---

## Testing Checklist

**Before deploying agent recommendations:**

- [ ] Business logic validated by construction-domain-expert
- [ ] Database schema changes have zero-downtime migrations
- [ ] All queries use `WHERE IsActive = 1` multi-tenant filter
- [ ] Telerik Grids use server-side paging (no client-side with 10K+ records)
- [ ] Foreign keys use ReferentialAction.Restrict (never Cascade)
- [ ] All repository methods are async (no .Result or .Wait())
- [ ] External API calls have retry policies
- [ ] Background jobs registered in Hangfire with correct cron
- [ ] Filtered indexes created for active records
- [ ] Role-based authorization applied (Admin, Supervisor, Employee)

---

**Last Updated:** 2025-11-19
**Maintained By:** SoloManager Development Team
**Agent Count:** 9 core agents + 50+ supporting specialist agents
