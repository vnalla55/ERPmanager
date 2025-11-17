# MCP Server Data Access Strategy - Executive Summary

**Status:** Proposed
**Created:** 2025-11-17
**Full Document:** `MCP_SERVER_DATA_ACCESS_STRATEGY.md`

---

## Key Recommendations (TL;DR)

### 1. Data Access: Use Existing Repositories ✅

**DECISION: MCP servers should integrate through repository layer, NOT direct DbContext**

**Why:**
- Preserves existing architecture patterns
- Reuses 50+ existing repository implementations
- Includes RBAC/authorization logic automatically
- Maintains consistency across API/Web/MCP layers
- Easier to test and maintain

**Implementation:**
```csharp
[McpTool("get_job_ticket")]
public async Task<JobTicketDto> GetJobTicket(Guid jobTicketId)
{
    using var scope = _serviceProvider.CreateScope();
    var jobTicketRepo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();

    var response = jobTicketRepo.GetJobTicket(jobTicketId);
    return MapToDto(response.Data);
}
```

---

### 2. Migration Sync: Automated Schema Validation ✅

**DECISION: MCP servers validate schema version on startup and fail fast if mismatch**

**Why:**
- Prevents runtime failures from schema drift
- Forces deployment order (migrations → servers)
- Provides visibility into schema health
- Enables safe rollback strategies

**Implementation:**
```csharp
// On MCP server startup
public static async Task Main(string[] args)
{
    var host = CreateHostBuilder(args).Build();

    using (var scope = host.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<RogueDbContext>();

        if (!await dbContext.IsDatabaseUpToDateAsync())
        {
            throw new InvalidOperationException(
                "CRITICAL: Database schema out of sync! Run migrations first.");
        }
    }

    await host.RunAsync();
}
```

**CI/CD Pipeline:**
```yaml
stages:
  1. Apply EF Core migrations to database
  2. Deploy Rogue.API (after migrations)
  3. Deploy MCP servers (after API)
```

---

### 3. N+1 Query Prevention: Compile-Time Detection ✅

**DECISION: Use Roslyn analyzers to detect N+1 patterns at compile time**

**Why:**
- Catches performance issues before deployment
- Enforces eager loading best practices
- Prevents common anti-patterns
- Provides immediate developer feedback

**Implementation:**
```xml
<!-- SoloManager.MCP.csproj -->
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Analyzers" Version="6.0.0" />
</ItemGroup>
```

```csharp
// ✅ CORRECT: Single query with eager loading
var tickets = await dbContext.JobTicket
    .Include(jt => jt.Project)
    .Include(jt => jt.Customer)
    .AsNoTracking()
    .ToListAsync();

// ❌ WRONG: N+1 query pattern (analyzer will flag this)
foreach (var ticket in tickets)
{
    ticket.Project = await dbContext.Project.FindAsync(ticket.ProjectId);
}
```

---

### 4. Transaction Management: Ambient Transactions ✅

**DECISION: Base MCP server class provides transaction wrapper with retry logic**

**Why:**
- Handles transient SQL Server errors automatically
- Ensures atomicity for multi-step operations
- Consistent error handling across all tools
- Exponential backoff for retry attempts

**Implementation:**
```csharp
public abstract class BaseMcpServer
{
    protected async Task<T> ExecuteInTransactionAsync<T>(
        Func<IServiceProvider, Task<T>> operation)
    {
        // Retry logic with exponential backoff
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
}
```

---

### 5. DbContext Lifetime: Scoped Per Tool Invocation ✅

**DECISION: Create new DbContext scope for each MCP tool call**

**Why:**
- Prevents state tracking conflicts between calls
- Ensures fresh data on each invocation
- Matches ASP.NET Core per-request pattern
- Proper disposal after each call

**Implementation:**
```csharp
[McpTool("get_job_ticket")]
public async Task<JobTicketDto> GetJobTicket(Guid jobTicketId)
{
    // Create scope at start of tool invocation
    using var scope = _serviceProvider.CreateScope();
    var repo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();

    var ticket = await repo.GetJobTicketAsync(jobTicketId);
    return MapToDto(ticket);

    // Scope disposed here → DbContext disposed
}
```

**Connection Pooling:**
```csharp
// Use AddDbContextPool for better performance
services.AddDbContextPool<RogueDbContext>(options =>
    options.UseSqlServer(connectionString),
    poolSize: 128); // Reuse DbContext instances
```

---

## Performance Targets

| Metric | Target | Max Allowed | Action if Exceeded |
|--------|--------|-------------|-------------------|
| Single entity fetch | <50ms | <100ms | Add index |
| List query (<100 rows) | <200ms | <500ms | Add covering index |
| List query (100-1000 rows) | <500ms | <1s | Server-side paging |
| List query (>1000 rows) | <1s | <2s | MANDATORY paging |
| Transaction commit | <300ms | <1s | Minimize scope |

---

## Risk Mitigation Summary

### Schema Drift Risk → Automated Validation
- MCP servers validate schema on startup
- CI/CD enforces migration-first deployment
- Health check endpoint exposes schema version
- Monitoring alerts on schema mismatch

### N+1 Query Risk → Compile-Time Detection
- Roslyn analyzers flag N+1 patterns at compile time
- Integration tests assert query counts
- Performance benchmarks in CI/CD pipeline
- Production query monitoring with Application Insights

### Transaction Deadlock Risk → Retry Logic
- Exponential backoff retry policy
- Transaction isolation level tuning
- Minimize transaction scope (<500ms)
- Consistent lock ordering

### Connection Pool Exhaustion → DbContextPool
- Use `AddDbContextPool` with large pool size (128)
- Aggressive DbContext disposal (always `using` statements)
- Connection pool monitoring in Application Insights
- Circuit breaker pattern for database calls

---

## Implementation Roadmap

### Phase 1: Foundation (Week 1-2)
- Extract repositories to `Rogue.Repositories` shared library
- Create `SoloManager.MCP.Core` base library
- Set up CI/CD pipeline with migration-first deployment
- Add EF Core analyzers to MCP server projects

### Phase 2: First MCP Server (Week 3-4)
- Implement `ConstructionDomainMcpServer` with 10 core tools
- Comprehensive integration tests
- Performance benchmarks (all queries <500ms)
- Documentation and usage examples

### Phase 3: Additional MCP Servers (Week 5-8)
- `BusinessRulesMcpServer` (RBAC, approval workflows)
- `IntegrationMcpServer` (QuickBooks, Bill.com, SendGrid)
- Monitoring and observability setup
- Performance tuning based on metrics

### Phase 4: Production Rollout (Week 9-10)
- Production deployment with canary rollout (10% → 50% → 100%)
- Runbook for schema migration incidents
- Performance tuning based on production metrics
- User training documentation for AI agents

---

## Quick Reference Commands

**Generate EF Core Migration:**
```bash
dotnet ef migrations add [MigrationName] --project Rogue.Common --startup-project Rogue.API
```

**Apply Migrations:**
```bash
dotnet ef database update --project Rogue.Common --startup-project Rogue.API
```

**Validate Schema (in MCP server):**
```csharp
var isUpToDate = await dbContext.IsDatabaseUpToDateAsync();
var version = await dbContext.GetCurrentSchemaVersionAsync();
```

**Register Repository in MCP Server:**
```csharp
services.AddScoped<IJobTicketRepo, JobTicketRepo>();
services.AddScoped<IProjectRepo, ProjectRepo>();
```

**Use Repository in MCP Tool:**
```csharp
using var scope = _serviceProvider.CreateScope();
var repo = scope.ServiceProvider.GetRequiredService<IJobTicketRepo>();
var result = await repo.GetJobTicketAsync(jobTicketId);
```

---

## Architecture Decision Records (ADRs)

| Decision | Status | Rationale |
|----------|--------|-----------|
| Use repository layer (not direct DbContext) | ✅ Approved | Preserves patterns, reuses logic, includes RBAC |
| Automated schema validation on startup | ✅ Approved | Prevents runtime failures, enforces deployment order |
| Compile-time N+1 detection with analyzers | ✅ Approved | Catches issues before deployment, enforces best practices |
| Ambient transactions with retry logic | ✅ Approved | Handles transient errors, ensures atomicity |
| Scoped DbContext lifetime per tool call | ✅ Approved | Prevents state conflicts, ensures fresh data |
| Use AddDbContextPool for connection pooling | ✅ Approved | 20-30% startup improvement, better concurrency |

---

## Next Steps

1. **Review this document** with construction-domain-expert agent
2. **Validate indexing strategy** with sql-server-optimizer agent
3. **Review async patterns** with dotnet-async-specialist agent
4. **Get user approval** before proceeding with Phase 1 implementation
5. **Create proof-of-concept** for ConstructionDomainMcpServer

---

**Related Documents:**
- `MCP_SERVER_DATA_ACCESS_STRATEGY.md` (full 15,000-word detailed analysis)
- `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` (migration status)
- `.claude/agents/efcore-migration-specialist.md` (agent guidelines)

**File Location:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\docs\plans\active\MCP_SERVER_DATA_ACCESS_SUMMARY.md`
