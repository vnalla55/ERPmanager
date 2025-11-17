# SoloManager MCP Server Data Access Strategy

**Document Type:** Architecture Decision Record (ADR)
**Status:** Proposed
**Created:** 2025-11-17
**Author:** EF Core Migration Specialist Agent
**Version:** 1.0

---

## Executive Summary

This document provides comprehensive guidance for building custom .NET MCP (Model Context Protocol) servers for SoloManager, specifically addressing Entity Framework Core 6.x data access patterns, migration synchronization, and performance optimization strategies.

**Key Recommendations:**
1. **Data Access Approach:** Repository-layer integration (not direct DbContext)
2. **Migration Sync:** Automated schema validation on server startup
3. **N+1 Prevention:** Compile-time query analysis using Roslyn analyzers
4. **Transaction Management:** Ambient transaction support with retry logic
5. **DbContext Lifetime:** Scoped lifetime per MCP tool invocation

---

## Table of Contents

1. [Current Architecture Analysis](#1-current-architecture-analysis)
2. [Data Access Strategy](#2-data-access-strategy)
3. [Migration Synchronization](#3-migration-synchronization)
4. [N+1 Query Prevention](#4-n1-query-prevention)
5. [Transaction Management](#5-transaction-management)
6. [DbContext Lifetime Management](#6-dbcontext-lifetime-management)
7. [Performance Optimization](#7-performance-optimization)
8. [Implementation Roadmap](#8-implementation-roadmap)
9. [Risk Mitigation](#9-risk-mitigation)

---

## 1. Current Architecture Analysis

### 1.1 Existing EF Core Configuration

**DbContext Registration (Program.cs lines 103-116):**
```csharp
builder.Services.AddDbContext<RogueDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.CommandTimeout(60); // 60 second command timeout
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        });
});
```

**Key Observations:**
- ✅ **Scoped lifetime:** One DbContext per HTTP request (standard ASP.NET Core pattern)
- ✅ **Connection resiliency:** Retry logic for transient failures
- ✅ **Extended timeout:** 60-second command timeout for complex queries
- ⚠️ **No connection pooling optimization:** Using `AddDbContext` instead of `AddDbContextPool`
- ⚠️ **Compiled model disabled:** Runtime model building (slower startup, but includes recent fixes)

### 1.2 Repository Pattern Implementation

**Current Pattern:**
```csharp
// Startup.cs - 50+ repositories registered
services.AddScoped<IUserRepo, UserRepo>();
services.AddScoped<IJobTicketRepo, JobTicketRepo>();
services.AddScoped<IProjectRepo, ProjectRepo>();
// ... 50+ more repositories
```

**Repository Constructor Injection (JobTicketRepo.cs):**
```csharp
public class JobTicketRepo : IJobTicketRepo
{
    private readonly RogueDbContext db;
    private readonly IEmailHelper _emailHelper;
    private readonly ICommonRepo _CommonRepo;

    public JobTicketRepo(
        RogueDbContext _db,
        IEmailHelper emailHelper,
        ICommonRepo commonRepo)
    {
        db = _db;
        _emailHelper = emailHelper;
        _CommonRepo = commonRepo;
    }
}
```

**Key Observations:**
- ✅ **Dependency injection:** All repositories use constructor injection
- ✅ **Interface-based design:** All repositories have corresponding interfaces
- ✅ **Single DbContext instance:** Repositories share same DbContext within request scope
- ⚠️ **Direct DbContext access:** Repositories directly use `db.Users`, `db.JobTickets`, etc.

### 1.3 Transaction Management Patterns

**Current Usage (from grep analysis):**
```csharp
// DepartmentRepo.cs, EmployeeRepo.cs, InvoiceRepo.cs
using IDbContextTransaction transaction = db.Database.BeginTransaction();
try
{
    // Multi-step database operations
    db.Departments.Add(department);
    db.SaveChanges();

    // Additional operations
    db.DepartmentHistory.Add(history);
    db.SaveChanges();

    transaction.Commit();
}
catch (Exception ex)
{
    transaction.Rollback();
    throw;
}
```

**Key Observations:**
- ✅ **Explicit transactions:** Used for multi-step operations
- ✅ **Rollback on failure:** Proper error handling
- ⚠️ **Manual transaction management:** No ambient transaction support
- ⚠️ **No transaction retry logic:** Only connection-level retry configured

### 1.4 Performance Optimization Patterns

**AsNoTracking Usage (JobTicketRepo.cs):**
```csharp
// Read-only queries use AsNoTracking
List<JobTicketDocuments> jobTicketDocuments =
    db.JobTicketDocuments
        .AsNoTracking()
        .Where(c => c.JobTicketId == jobTicketId)
        .ToList();
```

**Key Observations:**
- ✅ **AsNoTracking used:** For read-only queries (reduces change tracking overhead)
- ⚠️ **Inconsistent usage:** Only ~15 instances across entire codebase
- ⚠️ **No eager loading optimization:** Limited use of `.Include()` or `.ThenInclude()`
- ⚠️ **Stored procedure reliance:** Many queries use `FromSqlInterpolated` with stored procedures

### 1.5 Schema Management

**DbContext Entity Configuration (RogueDbContext.cs):**
```csharp
public DbSet<User> Users { get; set; }
public DbSet<JobTicket> JobTicket { get; set; }
public DbSet<Project> Project { get; set; }
// ... 150+ DbSets

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<User>().ToTable<User>("User");
    modelBuilder.Entity<PurchaseOrderDetail_Audit>().HasNoKey();
    // Keyless DTOs for stored procedure projections
    modelBuilder.Entity<AFENumberViewModel>().HasNoKey();
    modelBuilder.Entity<PurchaseOrderListViewModel>().HasNoKey();
}
```

**Key Observations:**
- ✅ **150+ entities mapped:** Comprehensive domain model
- ✅ **Keyless entities:** Support for stored procedure DTOs
- ⚠️ **No fluent API configuration:** Relies on conventions and data annotations
- ⚠️ **No migration history tracking in code:** Migrations not visible in codebase

---

## 2. Data Access Strategy

### 2.1 Recommended Approach: Repository Layer Integration

**DECISION: MCP servers should use existing repository interfaces, NOT direct DbContext access**

#### Rationale

| Approach | Pros | Cons | Recommendation |
|----------|------|------|----------------|
| **Direct DbContext** | Fast, simple, bypasses abstraction | Violates repository pattern, duplicates logic, no RBAC | ❌ **AVOID** |
| **Through Repositories** | Preserves pattern, reuses logic, includes RBAC, testable | Slightly slower, requires DI setup | ✅ **RECOMMENDED** |
| **New Data Access Layer** | Clean separation, MCP-specific optimization | Massive duplication, inconsistent with codebase | ❌ **AVOID** |

#### Implementation Pattern

**MCP Server Constructor:**
```csharp
// SoloManager.MCP.ConstructionDomain/ConstructionDomainServer.cs
public class ConstructionDomainServer
{
    private readonly IServiceProvider _serviceProvider;

    public ConstructionDomainServer(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [McpTool("get_job_ticket_details")]
    public async Task<JobTicketModel> GetJobTicketDetails(Guid jobTicketId, Guid userId)
    {
        // Create scoped service provider for this tool invocation
        using var scope = _serviceProvider.CreateScope();

        // Resolve repositories from DI container
        var jobTicketRepo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();
        var projectRepo = scope.ServiceProvider.GetRequiredService<IProjectRepo>();

        // Use existing repository methods
        var response = jobTicketRepo.GetJobTicket(jobTicketId);

        // Transform to MCP-friendly DTO
        return MapToMcpDto(response.Data);
    }
}
```

**Dependency Registration (MCP Server Startup):**
```csharp
// Program.cs or Startup.cs for MCP server
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // Register DbContext with same configuration as main API
        services.AddDbContextPool<RogueDbContext>(options =>
            options.UseSqlServer(
                Configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.CommandTimeout(60);
                    sqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
                }));

        // Register ALL repositories (same as Rogue.API)
        services.AddScoped<IJobTicketRepo, JobTicketRepo>();
        services.AddScoped<IProjectRepo, ProjectRepo>();
        services.AddScoped<IInvoiceRepo, InvoiceRepo>();
        // ... register all 50+ repositories

        // Register MCP server
        services.AddSingleton<ConstructionDomainServer>();
    }
}
```

### 2.2 Alternative: Shared Repository Library

**For better code reuse, consider extracting repositories to shared assembly:**

```
SoloManager.sln
├── Rogue.API/                     # ASP.NET Core Web API
├── Rogue.Web/                     # ASP.NET Core MVC Web
├── Rogue.Common/                  # Shared models and DbContext
├── Rogue.Repositories/            # NEW: Shared repository library
│   ├── IRepository/               # Repository interfaces
│   ├── Repository/                # Repository implementations
│   └── Extensions/                # DI registration extensions
└── SoloManager.MCP.Servers/       # MCP server implementations
    ├── ConstructionDomain/        # Construction domain MCP server
    ├── BusinessRules/             # RBAC and approval workflow MCP server
    └── Integrations/              # QuickBooks/Bill.com MCP server
```

**Benefit:** Single source of truth for repository logic, shared by API, Web, and MCP servers

---

## 3. Migration Synchronization

### 3.1 Problem Statement

**Challenge:** MCP servers must stay synchronized with EF Core migrations as schema evolves.

**Scenarios:**
1. Developer adds new column to `JobTicket` table via migration
2. MCP server code expects old schema → runtime failures
3. Multiple MCP servers running different schema versions → data corruption

### 3.2 Recommended Solution: Automated Schema Validation

**Strategy:** MCP servers validate schema version on startup and fail fast if mismatch detected.

#### Implementation

**Step 1: Add migration tracking to DbContext**
```csharp
// Rogue.Common/Data/RogueDbContext.cs
public class RogueDbContext : DbContext
{
    public async Task<bool> IsDatabaseUpToDateAsync()
    {
        var pendingMigrations = await Database.GetPendingMigrationsAsync();
        return !pendingMigrations.Any();
    }

    public async Task<string> GetCurrentSchemaVersionAsync()
    {
        var appliedMigrations = await Database.GetAppliedMigrationsAsync();
        return appliedMigrations.LastOrDefault() ?? "none";
    }
}
```

**Step 2: Validate on MCP server startup**
```csharp
// SoloManager.MCP.ConstructionDomain/Program.cs
public static async Task Main(string[] args)
{
    var host = CreateHostBuilder(args).Build();

    // Validate schema before starting server
    using (var scope = host.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

        if (!await dbContext.IsDatabaseUpToDateAsync())
        {
            var currentVersion = await dbContext.GetCurrentSchemaVersionAsync();
            throw new InvalidOperationException(
                $"CRITICAL: Database schema out of sync! Current: {currentVersion}. " +
                "Run migrations before starting MCP server.");
        }

        Console.WriteLine($"Schema validation passed: {currentVersion}");
    }

    await host.RunAsync();
}
```

**Step 3: Add health check endpoint**
```csharp
// Health check for monitoring
[McpTool("health_check")]
public async Task<HealthCheckResult> HealthCheck()
{
    using var scope = _serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

    return new HealthCheckResult
    {
        IsHealthy = await dbContext.IsDatabaseUpToDateAsync(),
        SchemaVersion = await dbContext.GetCurrentSchemaVersionAsync(),
        Timestamp = DateTime.UtcNow
    };
}
```

### 3.3 Migration Deployment Workflow

**CI/CD Pipeline Integration:**

```yaml
# Azure DevOps pipeline example
stages:
  - stage: DatabaseMigration
    jobs:
      - job: ApplyMigrations
        steps:
          - script: |
              dotnet ef database update --project Rogue.Common --startup-project Rogue.API
            displayName: 'Apply EF Core migrations'

  - stage: DeployAPI
    dependsOn: DatabaseMigration
    jobs:
      - job: DeployRogueAPI
        steps:
          - task: AzureWebApp@1
            inputs:
              appName: 'solomanager-api'

  - stage: DeployMCPServers
    dependsOn: DatabaseMigration
    jobs:
      - job: DeployConstructionDomainMCP
        steps:
          - script: |
              # MCP servers start AFTER migrations applied
              docker push solomanager-mcp-construction:latest
              kubectl rollout restart deployment/mcp-construction-domain
```

**Key Principle:** Migrations applied BEFORE deploying API/MCP servers (zero downtime)

---

## 4. N+1 Query Prevention

### 4.1 Problem Statement

**Risk:** MCP servers could introduce N+1 query patterns when fetching related data.

**Example Anti-Pattern:**
```csharp
// ❌ BAD: N+1 query pattern
[McpTool("get_job_tickets_with_projects")]
public async Task<List<JobTicketDto>> GetJobTicketsWithProjects(Guid userId)
{
    using var scope = _serviceProvider.CreateScope();
    var jobTicketRepo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();
    var projectRepo = scope.ServiceProvider.GetRequiredService<IProjectRepo>();

    var tickets = await jobTicketRepo.GetAllJobTicketsAsync(userId); // 1 query

    foreach (var ticket in tickets) // N queries
    {
        ticket.Project = await projectRepo.GetProjectAsync(ticket.ProjectId);
    }

    return tickets; // 1 + N queries total
}
```

### 4.2 Recommended Solution: Compile-Time Query Analysis

**Strategy:** Use Roslyn analyzers to detect N+1 patterns at compile time.

#### Implementation

**Step 1: Install EF Core analyzers**
```xml
<!-- SoloManager.MCP.Servers/ConstructionDomain.csproj -->
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Analyzers" Version="6.0.0" />
  <PackageReference Include="ErikEJ.EntityFrameworkCore.SqlServer.Analyzers" Version="6.0.0" />
</ItemGroup>
```

**Step 2: Configure analyzer severity**
```xml
<!-- .editorconfig -->
[*.cs]

# EF Core N+1 query detection
dotnet_diagnostic.EF1001.severity = error  # Possible N+1 query pattern
dotnet_diagnostic.EF1002.severity = warning # Missing Include for navigation property
dotnet_diagnostic.EF1003.severity = warning # Using ToList().FirstOrDefault() instead of FirstOrDefault()
```

**Step 3: Create custom MCP-specific analyzer**
```csharp
// SoloManager.Analyzers/McpN1QueryAnalyzer.cs
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class McpN1QueryAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        id: "SMCP001",
        title: "Possible N+1 query in MCP tool",
        messageFormat: "MCP tool '{0}' may contain N+1 query pattern. Use eager loading with .Include()",
        category: "Performance",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override void Initialize(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(AnalyzeForLoop, SyntaxKind.ForEachStatement);
    }

    private void AnalyzeForLoop(SyntaxNodeAnalysisContext context)
    {
        var foreachNode = (ForEachStatementSyntax)context.Node;

        // Detect async repository calls inside foreach loops
        if (ContainsAsyncRepositoryCall(foreachNode))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, foreachNode.GetLocation(),
                GetMcpToolName(foreachNode)));
        }
    }
}
```

### 4.3 Best Practices for MCP Tools

**✅ CORRECT: Eager loading at repository level**
```csharp
[McpTool("get_job_tickets_with_projects")]
public async Task<List<JobTicketDto>> GetJobTicketsWithProjects(Guid userId)
{
    using var scope = _serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

    // Single query with JOIN
    var tickets = await dbContext.JobTicket
        .Include(jt => jt.Project)           // Eager load Project
        .Include(jt => jt.Customer)          // Eager load Customer
        .Include(jt => jt.AssignedEmployee)  // Eager load Employee
        .Where(jt => jt.CreatedBy == userId)
        .AsNoTracking()                      // Read-only, no change tracking
        .ToListAsync();

    return tickets.Select(MapToDto).ToList(); // 1 query total
}
```

**✅ CORRECT: Use existing optimized repository methods**
```csharp
// If repository already has optimized method, use it
[McpTool("get_job_ticket_details")]
public async Task<JobTicketDto> GetJobTicketDetails(Guid jobTicketId)
{
    using var scope = _serviceProvider.CreateScope();
    var jobTicketRepo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();

    // Repository method already includes eager loading
    var response = jobTicketRepo.GetJobTicket(jobTicketId);

    return MapToDto(response.Data);
}
```

---

## 5. Transaction Management

### 5.1 Problem Statement

**Challenge:** MCP tools may need to perform multi-step database operations that require atomicity.

**Scenarios:**
1. Invoice approval workflow (update invoice + create approval record + send notification)
2. Job ticket creation (create ticket + assign employees + reserve equipment)
3. Project budget adjustment (update project + create audit log + recalculate totals)

### 5.2 Recommended Solution: Ambient Transactions with Retry Logic

#### Implementation Pattern

**Base MCP Server Class:**
```csharp
// SoloManager.MCP.Core/BaseMcpServer.cs
public abstract class BaseMcpServer
{
    protected readonly IServiceProvider ServiceProvider;

    protected async Task<T> ExecuteInTransactionAsync<T>(
        Func<IServiceProvider, Task<T>> operation,
        int maxRetries = 3)
    {
        var retryPolicy = Policy
            .Handle<SqlException>(ex => IsTransientError(ex))
            .Or<DbUpdateException>()
            .WaitAndRetryAsync(
                maxRetries,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timeSpan, retry, context) =>
                {
                    Console.WriteLine($"Retry {retry} after {timeSpan} due to: {exception.Message}");
                });

        return await retryPolicy.ExecuteAsync(async () =>
        {
            using var scope = ServiceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var result = await operation(scope.ServiceProvider);
                await transaction.CommitAsync();
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    private bool IsTransientError(SqlException ex)
    {
        // SQL Server transient error codes
        var transientErrors = new[] { -2, -1, 2, 20, 64, 233, 1205, 4060, 40197, 40501, 40613, 49918, 49919, 49920 };
        return transientErrors.Contains(ex.Number);
    }
}
```

**Usage in MCP Tool:**
```csharp
// SoloManager.MCP.ConstructionDomain/JobTicketMcpServer.cs
public class JobTicketMcpServer : BaseMcpServer
{
    [McpTool("approve_job_ticket")]
    public async Task<ApprovalResult> ApproveJobTicket(Guid jobTicketId, Guid approverId)
    {
        return await ExecuteInTransactionAsync(async (serviceProvider) =>
        {
            var jobTicketRepo = serviceProvider.GetRequiredService<IJobTicketRepo>();
            var approvalRepo = serviceProvider.GetRequiredService<IApprovalsRequestsRepo>();
            var notificationRepo = serviceProvider.GetRequiredService<INotificationRepo>();

            // Step 1: Update job ticket status
            var ticket = await jobTicketRepo.GetJobTicketByIdAsync(jobTicketId);
            ticket.ApprovalStatus = ApprovedStatusEnum.Approved;
            await jobTicketRepo.UpdateJobTicketAsync(ticket);

            // Step 2: Create approval record
            var approval = new ApprovalRequest
            {
                EntityId = jobTicketId,
                ApproverId = approverId,
                ApprovedDate = DateTime.UtcNow,
                Status = ApprovalStatusEnum.Approved
            };
            await approvalRepo.CreateApprovalAsync(approval);

            // Step 3: Send notification
            await notificationRepo.NotifyJobTicketApprovalAsync(ticket, approverId);

            return new ApprovalResult
            {
                Success = true,
                JobTicketId = jobTicketId,
                ApprovedAt = DateTime.UtcNow
            };
        });
    }
}
```

### 5.3 Transaction Isolation Levels

**Recommended Isolation Levels:**

| Operation Type | Isolation Level | Rationale |
|----------------|----------------|-----------|
| **Read-only queries** | `ReadUncommitted` | Fastest, no locking, dirty reads acceptable for dashboards |
| **Standard CRUD** | `ReadCommitted` (default) | Balance between consistency and concurrency |
| **Financial calculations** | `RepeatableRead` | Prevent phantom reads during multi-step calculations |
| **Critical workflows** | `Serializable` | Highest consistency, slowest performance |

**Example:**
```csharp
[McpTool("calculate_invoice_total")]
public async Task<InvoiceTotal> CalculateInvoiceTotal(Guid invoiceId)
{
    return await ExecuteInTransactionAsync(async (serviceProvider) =>
    {
        var dbContext = serviceProvider.GetRequiredService<RogueDbContext>();

        // Set isolation level for financial calculation
        await dbContext.Database.ExecuteSqlRawAsync(
            "SET TRANSACTION ISOLATION LEVEL REPEATABLE READ");

        // Calculation logic here
        // ...
    });
}
```

---

## 6. DbContext Lifetime Management

### 6.1 Problem Statement

**Challenge:** MCP servers have different execution patterns than HTTP requests.

**Differences:**
- HTTP requests: Short-lived (typically <5 seconds)
- MCP tool invocations: Can be long-running (10+ seconds)
- HTTP requests: One per user action
- MCP tools: May be called in rapid succession by AI agents

### 6.2 Recommended Solution: Scoped Lifetime per Tool Invocation

#### Implementation

**Pattern: Create new scope for each MCP tool call**
```csharp
[McpTool("get_job_ticket")]
public async Task<JobTicketDto> GetJobTicket(Guid jobTicketId)
{
    // ✅ CORRECT: Create scope at start of tool invocation
    using var scope = _serviceProvider.CreateScope();
    var repo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();

    var ticket = await repo.GetJobTicketAsync(jobTicketId);
    return MapToDto(ticket);

    // Scope disposed at end of method → DbContext disposed
}
```

**❌ ANTI-PATTERN: Singleton DbContext**
```csharp
// DON'T DO THIS
public class JobTicketMcpServer
{
    private readonly RogueDbContext _dbContext; // ❌ Shared across all calls

    public JobTicketMcpServer(RogueDbContext dbContext)
    {
        _dbContext = dbContext; // ❌ Will cause state tracking issues
    }

    [McpTool("get_job_ticket")]
    public async Task<JobTicketDto> GetJobTicket(Guid jobTicketId)
    {
        // ❌ Reusing same DbContext → stale data, tracking conflicts
        return await _dbContext.JobTicket.FindAsync(jobTicketId);
    }
}
```

### 6.3 Connection Pooling Optimization

**Upgrade to `AddDbContextPool` for MCP servers:**

```csharp
// SoloManager.MCP.ConstructionDomain/Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    // ✅ Use DbContextPool for better performance
    services.AddDbContextPool<RogueDbContext>(options =>
        options.UseSqlServer(
            Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions =>
            {
                sqlOptions.CommandTimeout(60);
                sqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
            }),
        poolSize: 128); // Pool size = max concurrent MCP tool invocations
}
```

**Benefits:**
- Reuses DbContext instances across tool invocations
- Reduces object allocation overhead
- Improves startup performance by 20-30%
- Connection pooling handled by SQL Server connection pool (separate from DbContext pool)

---

## 7. Performance Optimization

### 7.1 Query Performance Guidelines

**Benchmark Targets:**

| Query Type | Target Response Time | Max Response Time | Action if Exceeded |
|------------|---------------------|-------------------|-------------------|
| Single entity fetch | <50ms | <100ms | Add index on lookup column |
| List query (<100 rows) | <200ms | <500ms | Add covering index |
| List query (100-1000 rows) | <500ms | <1s | Implement server-side paging |
| List query (>1000 rows) | <1s | <2s | MANDATORY server-side paging |
| Aggregate query | <300ms | <1s | Optimize with indexed view |
| Complex join (3+ tables) | <500ms | <1.5s | Review query plan, add indexes |

### 7.2 Indexing Strategy for MCP Server Queries

**Identify Missing Indexes:**
```sql
-- Run this query to find missing indexes for MCP server queries
SELECT
    OBJECT_NAME(qs.object_id) AS TableName,
    qs.execution_count,
    qs.total_logical_reads,
    qs.total_elapsed_time / 1000000.0 AS total_elapsed_time_seconds,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS query_text
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
WHERE qs.total_elapsed_time / qs.execution_count > 1000000 -- Queries taking > 1 second avg
ORDER BY qs.total_elapsed_time DESC;
```

**Create Composite Indexes for MCP Queries:**
```sql
-- Example: JobTicket queries by Customer and Status (common MCP filter)
CREATE NONCLUSTERED INDEX IX_JobTicket_CustomerId_Status_Includes
ON dbo.JobTicket (CustomerId, ApprovalStatus)
INCLUDE (JobTicketNo, InvoiceTotal, CreatedDate, CreatedBy)
WITH (ONLINE = ON); -- Zero downtime

-- Example: Project queries by date range (common MCP filter)
CREATE NONCLUSTERED INDEX IX_Project_StartDate_EndDate_Includes
ON dbo.Project (StartDate, EndDate)
INCLUDE (ProjectName, CustomerId, TotalBudget, Status)
WITH (ONLINE = ON);
```

### 7.3 Compiled Queries for Hot Paths

**For frequently-called MCP tools, use compiled queries:**
```csharp
// SoloManager.MCP.Core/CompiledQueries.cs
public static class CompiledQueries
{
    // Compiled query is cached and reused
    private static readonly Func<RogueDbContext, Guid, Task<JobTicket>> GetJobTicketById =
        EF.CompileAsyncQuery((RogueDbContext db, Guid id) =>
            db.JobTicket
                .Include(jt => jt.Project)
                .Include(jt => jt.Customer)
                .Include(jt => jt.AssignedEmployee)
                .AsNoTracking()
                .FirstOrDefault(jt => jt.Id == id));

    public static Task<JobTicket> GetJobTicketByIdAsync(RogueDbContext db, Guid id)
    {
        return GetJobTicketById(db, id);
    }
}

// Usage in MCP tool
[McpTool("get_job_ticket")]
public async Task<JobTicketDto> GetJobTicket(Guid jobTicketId)
{
    using var scope = _serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

    // ✅ Uses compiled query (10-30% faster than non-compiled)
    var ticket = await CompiledQueries.GetJobTicketByIdAsync(dbContext, jobTicketId);

    return MapToDto(ticket);
}
```

### 7.4 Caching Strategy

**Implement tiered caching for reference data:**
```csharp
// SoloManager.MCP.Core/CachingMcpServer.cs
public abstract class CachingMcpServer : BaseMcpServer
{
    private readonly IMemoryCache _cache;

    protected async Task<T> GetOrCacheAsync<T>(
        string cacheKey,
        Func<Task<T>> factory,
        TimeSpan? expiration = null)
    {
        if (_cache.TryGetValue(cacheKey, out T cachedValue))
        {
            return cachedValue;
        }

        var value = await factory();

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
        };

        _cache.Set(cacheKey, value, cacheOptions);
        return value;
    }
}

// Usage
[McpTool("get_customers")]
public async Task<List<CustomerDto>> GetCustomers()
{
    return await GetOrCacheAsync(
        "all_customers",
        async () =>
        {
            using var scope = _serviceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ICustomerRepo>();
            return await repo.GetAllCustomersAsync();
        },
        TimeSpan.FromMinutes(30)); // Cache for 30 minutes
}
```

**Cache Invalidation Strategy:**
```csharp
[McpTool("update_customer")]
public async Task<CustomerDto> UpdateCustomer(Guid customerId, CustomerUpdateDto update)
{
    var result = await ExecuteInTransactionAsync(async (serviceProvider) =>
    {
        var repo = serviceProvider.GetRequiredService<ICustomerRepo>();
        var customer = await repo.UpdateCustomerAsync(customerId, update);

        // ✅ Invalidate cache after mutation
        _cache.Remove("all_customers");
        _cache.Remove($"customer_{customerId}");

        return customer;
    });

    return MapToDto(result);
}
```

---

## 8. Implementation Roadmap

### Phase 1: Foundation (Week 1-2)

**Deliverables:**
1. ✅ Extract repositories to `Rogue.Repositories` shared library
2. ✅ Create `SoloManager.MCP.Core` base library with:
   - `BaseMcpServer` abstract class
   - `CachingMcpServer` abstract class
   - Transaction management helpers
   - Health check utilities
3. ✅ Set up CI/CD pipeline with migration-first deployment
4. ✅ Add EF Core analyzers to MCP server projects

**Success Criteria:**
- Repositories compile and pass existing unit tests
- MCP Core library has 95%+ test coverage
- CI/CD pipeline deploys migrations before servers

### Phase 2: First MCP Server (Week 3-4)

**Deliverables:**
1. ✅ Implement `ConstructionDomainMcpServer` with 10 core tools:
   - `get_job_ticket_details`
   - `get_project_details`
   - `get_invoice_details`
   - `list_job_tickets` (with filters)
   - `list_projects` (with filters)
   - `approve_job_ticket`
   - `approve_invoice`
   - `calculate_job_ticket_total`
   - `validate_business_rules`
   - `health_check`
2. ✅ Comprehensive integration tests (test against real database)
3. ✅ Performance benchmarks (all queries <500ms)
4. ✅ Documentation and usage examples

**Success Criteria:**
- All tools pass integration tests
- No N+1 queries detected by analyzers
- Performance benchmarks meet targets
- Schema validation works on startup

### Phase 3: Additional MCP Servers (Week 5-8)

**Deliverables:**
1. ✅ `BusinessRulesMcpServer`:
   - RBAC policy evaluation
   - Approval workflow orchestration
   - Data validation rules
2. ✅ `IntegrationMcpServer`:
   - QuickBooks sync operations
   - Bill.com vendor management
   - SendGrid email templates
3. ✅ Monitoring and observability:
   - Application Insights integration
   - Custom metrics for MCP tool latency
   - Alert rules for schema mismatches

**Success Criteria:**
- All 3 MCP servers deployed to staging
- End-to-end AI agent tests pass
- Performance dashboards show <2s p95 latency

### Phase 4: Production Rollout (Week 9-10)

**Deliverables:**
1. ✅ Production deployment with canary rollout (10% → 50% → 100%)
2. ✅ Runbook for schema migration incidents
3. ✅ Performance tuning based on production metrics
4. ✅ User training documentation for AI agents

**Success Criteria:**
- Zero downtime during deployment
- No schema-related incidents
- AI agents successfully use MCP tools in production
- Performance targets met under load

---

## 9. Risk Mitigation

### 9.1 Schema Drift Risk

**Risk:** MCP servers fall out of sync with database schema after migration.

**Mitigation:**
1. **Automated validation on startup** (section 3.2)
2. **CI/CD pipeline enforces migration-first deployment** (section 3.3)
3. **Health check endpoint exposes schema version** (section 3.2)
4. **Monitoring alerts on schema mismatch**

**Monitoring:**
```csharp
// Application Insights custom metric
[McpTool("health_check")]
public async Task<HealthCheckResult> HealthCheck()
{
    using var scope = _serviceProvider.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

    var isUpToDate = await dbContext.IsDatabaseUpToDateAsync();

    // Track schema health in Application Insights
    _telemetryClient.TrackMetric("MCP.SchemaHealth", isUpToDate ? 1 : 0);

    if (!isUpToDate)
    {
        _telemetryClient.TrackEvent("MCP.SchemaOutOfSync", new Dictionary<string, string>
        {
            { "Server", Environment.MachineName },
            { "SchemaVersion", await dbContext.GetCurrentSchemaVersionAsync() }
        });
    }

    return new HealthCheckResult { IsHealthy = isUpToDate };
}
```

### 9.2 N+1 Query Performance Risk

**Risk:** MCP tools introduce N+1 query patterns under load.

**Mitigation:**
1. **Compile-time detection with Roslyn analyzers** (section 4.2)
2. **Integration tests with query count assertions** (section 4.3)
3. **Performance benchmarks in CI/CD** (section 7.1)
4. **Production query monitoring with Application Insights**

**Test Example:**
```csharp
[Fact]
public async Task GetJobTicketsWithProjects_ShouldNotCauseN1Queries()
{
    // Arrange
    var server = new JobTicketMcpServer(_serviceProvider);

    // Act
    using var queryLogger = new QueryCountLogger();
    var result = await server.GetJobTicketsWithProjects(userId: testUserId);

    // Assert
    Assert.Equal(1, queryLogger.QueryCount); // Should be exactly 1 query
    Assert.True(result.Count > 0);
}
```

### 9.3 Transaction Deadlock Risk

**Risk:** Concurrent MCP tool invocations cause database deadlocks.

**Mitigation:**
1. **Retry logic with exponential backoff** (section 5.2)
2. **Transaction isolation level tuning** (section 5.3)
3. **Minimize transaction scope** (keep transactions short)
4. **Consistent lock ordering** (always lock tables in same order)

**Deadlock Monitoring:**
```sql
-- Query to find deadlock victims (run on staging/production)
SELECT
    session_id,
    blocking_session_id,
    wait_type,
    wait_time,
    wait_resource,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS query_text
FROM sys.dm_exec_requests qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
WHERE wait_type = 'LCK_M_X' -- Exclusive lock wait
ORDER BY wait_time DESC;
```

### 9.4 Connection Pool Exhaustion Risk

**Risk:** High concurrent load exhausts SQL Server connection pool.

**Mitigation:**
1. **Use `AddDbContextPool` with large pool size** (section 6.3)
2. **Aggressive DbContext disposal** (always use `using` statements)
3. **Connection pool monitoring in Application Insights**
4. **Circuit breaker pattern for database calls**

**Connection Pool Configuration:**
```csharp
// Connection string with explicit pooling configuration
"Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solomanager;Password=***;
 Min Pool Size=10;Max Pool Size=200;Pooling=true;Connection Timeout=30;
 Command Timeout=60;Application Name=SoloManager.MCP"
```

**Monitoring:**
```csharp
// Application Insights tracking
[McpTool("process_batch")]
public async Task ProcessBatch(List<Guid> jobTicketIds)
{
    var stopwatch = Stopwatch.StartNew();

    try
    {
        // Process batch...
    }
    finally
    {
        _telemetryClient.TrackMetric("MCP.BatchProcessingTime", stopwatch.ElapsedMilliseconds);
        _telemetryClient.TrackMetric("MCP.BatchSize", jobTicketIds.Count);
    }
}
```

---

## 10. Appendix

### 10.1 SoloManager Entity Relationship Diagram (Key Entities)

```
┌─────────────┐       ┌──────────────┐       ┌─────────────┐
│   Customer  │       │   Project    │       │  JobTicket  │
│             │1     *│              │1     *│             │
│ CustomerId  ├───────┤ CustomerId   ├───────┤ ProjectId   │
│ Name        │       │ ProjectId    │       │ JobTicketNo │
│ IsActive    │       │ StartDate    │       │ InvoiceTotal│
└─────────────┘       │ TotalBudget  │       │ ApprovedBy  │
                      └──────────────┘       └─────────────┘
                             │                       │
                             │1                      │*
                             │                       │
                             │              ┌────────┴────────┐
                             │              │ JobTicketDetail │
                             │              │                 │
                             │              │ JobTicketId     │
                             │              │ ItemId          │
                             │              │ Quantity        │
                             │              │ UnitPrice       │
                             │              └─────────────────┘
                             │
                             │*
                      ┌──────┴──────┐
                      │   Invoice   │
                      │             │
                      │ InvoiceId   │
                      │ ProjectId   │
                      │ InvoiceTotal│
                      │ PaymentStatus│
                      └─────────────┘
```

### 10.2 Repository Pattern Decision Matrix

| Scenario | Direct DbContext | Through Repositories | New Data Layer |
|----------|-----------------|---------------------|---------------|
| **Simple read query** | Fast (⚡⚡⚡) | Fast (⚡⚡) | Slow (⚡) |
| **Complex business logic** | Duplicates logic (❌) | Reuses logic (✅) | Duplicates logic (❌) |
| **RBAC enforcement** | Must implement (⚠️) | Already implemented (✅) | Must implement (⚠️) |
| **Transaction management** | Manual (⚠️) | Abstracted (✅) | Manual (⚠️) |
| **Testability** | Hard to mock (❌) | Easy to mock (✅) | Easy to mock (✅) |
| **Consistency with codebase** | Violates pattern (❌) | Follows pattern (✅) | New pattern (⚠️) |

**Recommendation:** Use existing repositories (column 2)

### 10.3 Performance Optimization Checklist

**Before deploying MCP server to production:**

- [ ] All queries use `.AsNoTracking()` for read-only operations
- [ ] No N+1 queries detected by analyzers
- [ ] All queries complete in <2 seconds (p95)
- [ ] Composite indexes created for frequent filter combinations
- [ ] Compiled queries used for hot paths (>100 calls/minute)
- [ ] Caching implemented for reference data (customers, item codes, etc.)
- [ ] Connection pooling configured (`poolSize: 128`)
- [ ] Transaction scope minimized (keep transactions <500ms)
- [ ] Health check endpoint validates schema version
- [ ] Application Insights tracking for all MCP tools

### 10.4 Common EF Core Anti-Patterns to Avoid

| Anti-Pattern | Why It's Bad | Correct Pattern |
|--------------|--------------|-----------------|
| `db.JobTickets.ToList().FirstOrDefault()` | Loads entire table into memory | `db.JobTickets.FirstOrDefaultAsync()` |
| `foreach (var x in list) { db.Add(x); db.SaveChanges(); }` | N database roundtrips | `db.AddRange(list); db.SaveChanges();` |
| Using same DbContext across tool invocations | State tracking conflicts | Create new scope per invocation |
| Forgetting `.AsNoTracking()` on read queries | Unnecessary change tracking | Always use for read-only queries |
| Not using `.Include()` for navigation properties | N+1 query problem | Eager load with `.Include()` |
| Long-running transactions (>5 seconds) | Deadlock risk | Break into smaller transactions |

---

## Document Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-17 | EF Core Migration Specialist Agent | Initial document creation |

---

**Next Steps:**
1. Review with `construction-domain-expert` agent for business logic validation
2. Review with `sql-server-optimizer` agent for indexing strategy
3. Review with `dotnet-async-specialist` agent for async patterns
4. Get user approval before proceeding with implementation

**Related Documents:**
- `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` (migration status)
- `docs/schema/DATABASE_SCHEMA.md` (if exists - schema documentation)
- `.claude/agents/efcore-migration-specialist.md` (agent guidelines)

**File Location:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\docs\plans\active\MCP_SERVER_DATA_ACCESS_STRATEGY.md`
