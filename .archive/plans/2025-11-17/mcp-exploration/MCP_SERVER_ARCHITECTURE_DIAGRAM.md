# SoloManager MCP Server Architecture Diagram

**Created:** 2025-11-17
**Related Documents:** `MCP_SERVER_DATA_ACCESS_STRATEGY.md`, `MCP_SERVER_DATA_ACCESS_SUMMARY.md`

---

## 1. Recommended Architecture: Repository Layer Integration

```
┌───────────────────────────────────────────────────────────────────────────┐
│                           Claude AI Agent                                  │
│                     (Analyzes codebase, makes decisions)                   │
└────────────────────────────────┬──────────────────────────────────────────┘
                                 │
                                 │ MCP Protocol (JSON-RPC)
                                 ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                        MCP Server Layer                                    │
├───────────────────────────────────────────────────────────────────────────┤
│  ┌────────────────────────┐  ┌────────────────────────┐                  │
│  │ ConstructionDomainMCP  │  │  BusinessRulesMCP      │                  │
│  │                        │  │                        │                  │
│  │ - GetJobTicket()       │  │ - ValidateRBAC()       │                  │
│  │ - ApproveInvoice()     │  │ - CheckApproval()      │                  │
│  │ - CalculateTotal()     │  │ - EnforcePolicy()      │                  │
│  └───────────┬────────────┘  └───────────┬────────────┘                  │
│              │                            │                                │
│              │  ┌─────────────────────────┤                                │
│              │  │                         │                                │
│              ▼  ▼                         ▼                                │
│  ┌──────────────────────────────────────────────────────────┐             │
│  │            BaseMcpServer (Abstract)                       │             │
│  │                                                           │             │
│  │ - ExecuteInTransactionAsync() (Retry logic)              │             │
│  │ - GetOrCacheAsync() (Caching)                            │             │
│  │ - ValidateSchemaAsync() (Schema check)                   │             │
│  └──────────────────────────────────────────────────────────┘             │
└────────────────────────────────┬──────────────────────────────────────────┘
                                 │
                                 │ Dependency Injection (Scoped)
                                 ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                        Repository Layer                                    │
├───────────────────────────────────────────────────────────────────────────┤
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐              │
│  │ IJobTicketRepo │  │ IProjectRepo   │  │ IInvoiceRepo   │              │
│  │                │  │                │  │                │              │
│  │ (50+ repos)    │  │ (Business      │  │ (RBAC          │              │
│  │                │  │  logic)        │  │  included)     │              │
│  └───────┬────────┘  └───────┬────────┘  └───────┬────────┘              │
│          │                   │                    │                        │
│          │                   │                    │                        │
│          ▼                   ▼                    ▼                        │
│  ┌──────────────────────────────────────────────────────────┐             │
│  │           RogueDbContext (EF Core 6.x)                    │             │
│  │                                                           │             │
│  │ - DbSet<JobTicket>                                       │             │
│  │ - DbSet<Project>                                         │             │
│  │ - DbSet<Invoice>                                         │             │
│  │ - 150+ entities                                          │             │
│  └──────────────────────────────────────────────────────────┘             │
└────────────────────────────────┬──────────────────────────────────────────┘
                                 │
                                 │ SQL Connection Pool (Max 200)
                                 ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                    SQL Server Database                                     │
├───────────────────────────────────────────────────────────────────────────┤
│  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐              │
│  │   JobTicket    │  │    Project     │  │    Invoice     │              │
│  │   (150+ cols)  │  │   (100+ cols)  │  │   (80+ cols)   │              │
│  └────────────────┘  └────────────────┘  └────────────────┘              │
│                                                                            │
│  150+ tables, 500+ stored procedures, 1000+ indexes                       │
└───────────────────────────────────────────────────────────────────────────┘
```

---

## 2. DbContext Lifetime Management

```
┌─────────────────────────────────────────────────────────────────────┐
│                    MCP Tool Invocation                               │
│                                                                      │
│  [McpTool("get_job_ticket")]                                        │
│  public async Task<JobTicketDto> GetJobTicket(Guid id)              │
│  {                                                                   │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 1: Create Scoped ServiceProvider            │          │
│      │  using var scope = _serviceProvider.CreateScope(); │          │
│      └───────────────────┬───────────────────────────────┘          │
│                          │                                           │
│                          ▼                                           │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 2: Resolve Repository from DI               │          │
│      │  var repo = scope.GetRequiredService<IRepo>();    │          │
│      └───────────────────┬───────────────────────────────┘          │
│                          │                                           │
│                          │ Repository constructor injects DbContext  │
│                          ▼                                           │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 3: DbContext Injected (Scoped Lifetime)     │          │
│      │  var dbContext = new RogueDbContext(options);     │          │
│      └───────────────────┬───────────────────────────────┘          │
│                          │                                           │
│                          ▼                                           │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 4: Execute Repository Method                │          │
│      │  var result = await repo.GetJobTicketAsync(id);   │          │
│      └───────────────────┬───────────────────────────────┘          │
│                          │                                           │
│                          ▼                                           │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 5: Return Result                             │          │
│      │  return MapToDto(result);                          │          │
│      └───────────────────┬───────────────────────────────┘          │
│                          │                                           │
│                          ▼                                           │
│      ┌───────────────────────────────────────────────────┐          │
│      │  Step 6: Scope Disposed (Automatic)               │          │
│      │  } // using var scope disposed here               │          │
│      │                                                    │          │
│      │  → DbContext disposed                             │          │
│      │  → SQL connection returned to pool                │          │
│      └───────────────────────────────────────────────────┘          │
│                                                                      │
└──────────────────────────────────────────────────────────────────────┘

Timeline: ~50-500ms total (depending on query complexity)
```

---

## 3. Transaction Management Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│           MCP Tool with Multi-Step Transaction                       │
│                                                                      │
│  [McpTool("approve_job_ticket")]                                    │
│  public async Task ApproveJobTicket(Guid id, Guid approverId)       │
│  {                                                                   │
│      return await ExecuteInTransactionAsync(async (sp) => {         │
│                                                                      │
│          ┌──────────────────────────────────────────────┐           │
│          │  Step 1: Begin Transaction                   │           │
│          │  using var tx = db.BeginTransaction();       │           │
│          └──────────────┬───────────────────────────────┘           │
│                         │                                            │
│                         ▼                                            │
│          ┌──────────────────────────────────────────────┐           │
│          │  Step 2: Update JobTicket.ApprovalStatus     │           │
│          │  var ticket = await repo.GetByIdAsync(id);   │           │
│          │  ticket.ApprovalStatus = Approved;           │           │
│          │  await db.SaveChangesAsync();                │           │
│          └──────────────┬───────────────────────────────┘           │
│                         │                                            │
│                         ▼                                            │
│          ┌──────────────────────────────────────────────┐           │
│          │  Step 3: Create Approval Record              │           │
│          │  var approval = new ApprovalRequest {...};   │           │
│          │  await approvalRepo.CreateAsync(approval);   │           │
│          │  await db.SaveChangesAsync();                │           │
│          └──────────────┬───────────────────────────────┘           │
│                         │                                            │
│                         ▼                                            │
│          ┌──────────────────────────────────────────────┐           │
│          │  Step 4: Send Notification                   │           │
│          │  await notificationRepo.NotifyAsync(...);    │           │
│          │  await db.SaveChangesAsync();                │           │
│          └──────────────┬───────────────────────────────┘           │
│                         │                                            │
│                         ▼                                            │
│          ┌──────────────────────────────────────────────┐           │
│          │  Step 5: Commit Transaction                  │           │
│          │  await tx.CommitAsync();                     │           │
│          └──────────────┬───────────────────────────────┘           │
│                         │                                            │
│                         ▼                                            │
│          ┌──────────────────────────────────────────────┐           │
│          │  SUCCESS: All steps committed atomically     │           │
│          └──────────────────────────────────────────────┘           │
│                                                                      │
│      }); // Transaction disposed (commit or rollback)               │
│  }                                                                   │
│                                                                      │
│  ┌─────────────────────────────────────────────────────┐            │
│  │  If ANY step fails:                                 │            │
│  │  → Transaction rolls back automatically             │            │
│  │  → No partial updates                               │            │
│  │  → Retry with exponential backoff (if transient)    │            │
│  └─────────────────────────────────────────────────────┘            │
└──────────────────────────────────────────────────────────────────────┘

Transaction Duration: <300ms (target), <1s (max allowed)
```

---

## 4. Migration Synchronization Workflow

```
┌─────────────────────────────────────────────────────────────────────┐
│                     CI/CD Pipeline                                   │
└─────────────────────────────────────────────────────────────────────┘

STAGE 1: Database Migration
┌──────────────────────────────────────────┐
│ 1. Generate migration (developer)        │
│    dotnet ef migrations add FixColumns   │
│                                          │
│ 2. Review SQL script (DBA)               │
│    dotnet ef migrations script           │
│                                          │
│ 3. Apply to staging database             │
│    dotnet ef database update             │
│                                          │
│ 4. Verify schema (automated)             │
│    SELECT * FROM __EFMigrationsHistory   │
└──────────────┬───────────────────────────┘
               │ ✅ Migration succeeded
               ▼
STAGE 2: Deploy API (Rogue.API)
┌──────────────────────────────────────────┐
│ 5. Build API project                     │
│    dotnet build --configuration Release  │
│                                          │
│ 6. Deploy to App Service                 │
│    az webapp deploy                      │
│                                          │
│ 7. Validate schema on startup            │
│    if (!IsDatabaseUpToDate())            │
│      throw "Schema mismatch!"            │
└──────────────┬───────────────────────────┘
               │ ✅ API healthy
               ▼
STAGE 3: Deploy MCP Servers
┌──────────────────────────────────────────┐
│ 8. Build MCP server projects             │
│    dotnet build MCPServer.csproj         │
│                                          │
│ 9. Deploy to container registry          │
│    docker push mcp-construction:latest   │
│                                          │
│ 10. Rollout to Kubernetes                │
│     kubectl rollout restart deployment   │
│                                          │
│ 11. Validate schema on MCP startup       │
│     if (!IsDatabaseUpToDate())           │
│       throw "Schema mismatch!"           │
└──────────────┬───────────────────────────┘
               │ ✅ All systems operational
               ▼
MONITORING: Continuous Schema Validation
┌──────────────────────────────────────────┐
│ Health Check Endpoint (every 30s)        │
│                                          │
│ GET /health/schema                       │
│ Response: {                              │
│   "isHealthy": true,                     │
│   "schemaVersion": "20251117_FixColumns",│
│   "lastChecked": "2025-11-17T10:30:00Z" │
│ }                                        │
│                                          │
│ Application Insights Alert:              │
│ IF isHealthy == false                    │
│   THEN notify DevOps team                │
└──────────────────────────────────────────┘

KEY PRINCIPLE: Migrations ALWAYS applied BEFORE deploying servers
```

---

## 5. N+1 Query Prevention Strategy

```
┌─────────────────────────────────────────────────────────────────────┐
│                  Compile-Time Detection                              │
└─────────────────────────────────────────────────────────────────────┘

DEVELOPER WRITES CODE:
┌──────────────────────────────────────────┐
│ [McpTool("get_job_tickets")]             │
│ public async Task GetJobTickets()        │
│ {                                        │
│     var tickets = await repo             │
│         .GetAllJobTicketsAsync();        │ ← 1 query
│                                          │
│     foreach (var ticket in tickets)      │
│     {                                    │
│         ticket.Project = await repo      │ ← N queries (BAD!)
│             .GetProjectAsync(            │
│                 ticket.ProjectId);       │
│     }                                    │
│ }                                        │
└──────────────┬───────────────────────────┘
               │
               ▼
ROSLYN ANALYZER DETECTS PATTERN:
┌──────────────────────────────────────────┐
│ [ERROR] SMCP001:                         │
│ Possible N+1 query in MCP tool           │
│ 'get_job_tickets'                        │
│                                          │
│ Detected async repository call inside    │
│ foreach loop. Use eager loading with     │
│ .Include() instead.                      │
│                                          │
│ File: JobTicketMcpServer.cs, Line 42     │
└──────────────┬───────────────────────────┘
               │ ❌ Build fails
               ▼
DEVELOPER FIXES CODE:
┌──────────────────────────────────────────┐
│ [McpTool("get_job_tickets")]             │
│ public async Task GetJobTickets()        │
│ {                                        │
│     var tickets = await dbContext        │
│         .JobTicket                       │
│         .Include(jt => jt.Project)       │ ← Single query with JOIN
│         .Include(jt => jt.Customer)      │ ← All related data
│         .AsNoTracking()                  │ ← No change tracking
│         .ToListAsync();                  │
│                                          │
│     return tickets.Select(MapToDto);     │
│ }                                        │
└──────────────┬───────────────────────────┘
               │ ✅ Build succeeds
               ▼
INTEGRATION TEST VALIDATES:
┌──────────────────────────────────────────┐
│ [Fact]                                   │
│ public async Task                        │
│   GetJobTickets_ShouldNotCauseN1()       │
│ {                                        │
│     using var queryLogger =              │
│         new QueryCountLogger();          │
│                                          │
│     var result = await                   │
│         server.GetJobTickets();          │
│                                          │
│     Assert.Equal(1,                      │
│         queryLogger.QueryCount);         │ ← Verify exactly 1 query
│ }                                        │
└──────────────────────────────────────────┘

RESULT: N+1 queries prevented at compile time, not production!
```

---

## 6. Connection Pooling and Performance

```
┌─────────────────────────────────────────────────────────────────────┐
│                  SQL Server Connection Pool                          │
└─────────────────────────────────────────────────────────────────────┘

Connection String Configuration:
Server=4.151.208.93,1433;
Database=SoloManager_Dev;
Min Pool Size=10;          ← Always maintain 10 connections
Max Pool Size=200;         ← Max 200 concurrent connections
Pooling=true;              ← Enable connection pooling
Connection Timeout=30;     ← 30s timeout for new connections
Command Timeout=60;        ← 60s timeout for queries

┌──────────────────────────────────────────┐
│         Connection Pool State            │
├──────────────────────────────────────────┤
│  Available Connections: 185              │
│  In-Use Connections: 15                  │
│  Total Connections: 200                  │
└──────────────────────────────────────────┘

MCP Tool Invocation Flow:
┌──────────────────────────────────────────┐
│ 1. MCP tool called                       │
│    → Create scoped ServiceProvider       │
│                                          │
│ 2. Resolve DbContext from DI             │
│    → Get connection from pool (5-10ms)   │ ← Reuse existing connection
│                                          │
│ 3. Execute query                         │
│    → Command timeout: 60s                │
│    → Retry on transient failure (3x)     │
│                                          │
│ 4. Dispose DbContext                     │
│    → Return connection to pool (instant) │ ← Connection NOT closed
│                                          │
│ 5. Next invocation reuses connection     │
└──────────────────────────────────────────┘

DbContextPool Optimization:
┌──────────────────────────────────────────┐
│  WITHOUT DbContextPool:                  │
│  - Create new DbContext: 20-30ms         │
│  - Configure options: 10-15ms            │
│  - Build model: 50-100ms                 │
│  Total overhead: 80-145ms per call       │
└──────────────────────────────────────────┘

┌──────────────────────────────────────────┐
│  WITH DbContextPool:                     │
│  - Get pooled DbContext: 1-2ms           │ ← 40-50x faster!
│  - Reset state: 1-2ms                    │
│  - Model already built: 0ms              │
│  Total overhead: 2-4ms per call          │
└──────────────────────────────────────────┘

Performance Improvement: 80-145ms → 2-4ms (97% reduction!)
```

---

## 7. Caching Strategy for Reference Data

```
┌─────────────────────────────────────────────────────────────────────┐
│                  Multi-Tier Caching Architecture                     │
└─────────────────────────────────────────────────────────────────────┘

TIER 1: Memory Cache (In-Process)
┌──────────────────────────────────────────┐
│  Cache Key: "all_customers"              │
│  Expiration: 30 minutes                  │
│  Size: ~2 MB                             │
│                                          │
│  Cache Key: "item_codes_active"          │
│  Expiration: 1 hour                      │
│  Size: ~500 KB                           │
│                                          │
│  Total Memory Usage: ~50 MB              │
└──────────────┬───────────────────────────┘
               │ Cache hit: <1ms
               │ Cache miss: 50-200ms (query database)
               ▼
TIER 2: Database Query (When Cache Miss)
┌──────────────────────────────────────────┐
│  Query: SELECT * FROM Customer           │
│         WHERE IsActive = 1               │
│         ORDER BY Name                    │
│                                          │
│  Execution Time: 50-200ms                │
│  Result: 500 customers                   │
└──────────────┬───────────────────────────┘
               │ Store in cache
               ▼
CACHE INVALIDATION (On Mutation):
┌──────────────────────────────────────────┐
│ [McpTool("update_customer")]             │
│ public async Task UpdateCustomer(...)    │
│ {                                        │
│     var customer = await                 │
│         repo.UpdateCustomerAsync(...);   │
│                                          │
│     // Invalidate cache                  │
│     _cache.Remove("all_customers");      │ ← Clear stale data
│     _cache.Remove($"customer_{id}");     │
│                                          │
│     return customer;                     │
│ }                                        │
└──────────────────────────────────────────┘

Cache Hit Rate Target: >90% for reference data
Cache Invalidation Strategy: Invalidate on write (simple, safe)
```

---

## 8. Error Handling and Retry Logic

```
┌─────────────────────────────────────────────────────────────────────┐
│              Transient Error Retry Flow                              │
└─────────────────────────────────────────────────────────────────────┘

MCP Tool Execution:
┌──────────────────────────────────────────┐
│ 1. Execute query                         │
│    var result = await repo               │
│        .GetJobTicketAsync(id);           │
└──────────────┬───────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────┐
│ SQL Server Error Detected:               │
│ SqlException Code: -2                    │ ← Timeout
│ Message: "Timeout expired"               │
└──────────────┬───────────────────────────┘
               │ Is transient error?
               ▼
┌──────────────────────────────────────────┐
│ RETRY POLICY (Polly):                    │
│                                          │
│ Attempt 1: Wait 2^1 = 2 seconds          │ ← Exponential backoff
│ Attempt 2: Wait 2^2 = 4 seconds          │
│ Attempt 3: Wait 2^3 = 8 seconds          │
│                                          │
│ Max Retries: 3                           │
│ Total Wait: 14 seconds                   │
└──────────────┬───────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────┐
│ Retry Succeeded on Attempt 2:            │
│ ✅ Query completed successfully          │
│ Result: JobTicket returned               │
└──────────────────────────────────────────┘

Transient SQL Server Error Codes:
- -2: Timeout
- -1: Connection broken
- 2: Connection not found
- 1205: Deadlock victim
- 40197: Service unavailable (Azure)
- 40501: Service busy (Azure)

NON-Transient Errors (Don't Retry):
- 207: Invalid column name (schema issue)
- 2627: Unique constraint violation (data issue)
- 50000: Custom application error
```

---

**File Location:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\docs\plans\active\MCP_SERVER_ARCHITECTURE_DIAGRAM.md`
