# Skill Workflows for SoloManager Development

**Last Updated:** 2025-11-18  
**Audience:** .NET 6 developers on SoloManager project  
**Purpose:** Structured workflows combining multiple skills to solve complex problems  
**Location:** `.claude/skills/SKILL_WORKFLOWS.md`

---

## Table of Contents

1. [Workflow Architecture](#workflow-architecture)
2. [Skill Sequencing Framework](#skill-sequencing-framework)
3. [Workflow 1: Async Migration of Legacy Database Layer](#workflow-1-async-migration-of-legacy-database-layer)
4. [Workflow 2: Performance Optimization with EF Core](#workflow-2-performance-optimization-with-ef-core)
5. [Workflow 3: Resilient API Integration](#workflow-3-resilient-api-integration)
6. [Workflow 4: Complex Data Migration](#workflow-4-complex-data-migration)
7. [Workflow 5: Feature Implementation with TDD](#workflow-5-feature-implementation-with-tdd)
8. [Workflow 6: Production Incident Investigation](#workflow-6-production-incident-investigation)
9. [Decision Trees](#decision-trees)
10. [Metrics & Success Criteria](#metrics--success-criteria)

---

## Workflow Architecture

### Skill Integration Layers

```
                    ┌─────────────────────────┐
                    │   User Request/Incident │
                    └────────────┬────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │  Classification Layer   │ (Identify problem type)
                    │ - Problem type detection│
                    │ - Scope assessment      │
                    └────────────┬────────────┘
                                 │
                ┌────────────────┼────────────────┐
                │                │                │
        ┌───────▼────────┐ ┌────▼──────┐ ┌──────▼─────────┐
        │  Investigation │ │ Planning  │ │  Architecture  │
        │  Skills Layer  │ │  Layer    │ │  Review Layer  │
        └───────┬────────┘ └────┬──────┘ └──────┬─────────┘
                │                │               │
        ┌───────▼────────┐ ┌────▼──────┐ ┌──────▼─────────┐
        │  Optimization  │ │Refactoring│ │   Implementation
        │  Skills Layer  │ │  Layer    │ │   Verification  │
        └────────────────┘ └───────────┘ └─────────────────┘
                │                │               │
                └────────────────┼───────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │   Validation & Testing  │
                    │ - Unit test verification│
                    │ - Integration checks    │
                    │ - Performance validation│
                    └────────────┬────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │    Success Metrics      │
                    │    & Documentation     │
                    └────────────────────────┘
```

### Workflow Invocation Decision Tree

```
START: User Request
  │
  ├─ "Migrate code to async" 
  │  └─> WORKFLOW 1: Async Migration
  │
  ├─ "Slow database queries"
  │  └─> WORKFLOW 2: Performance Optimization
  │
  ├─ "External API integration failing"
  │  └─> WORKFLOW 3: Resilient API Integration
  │
  ├─ "Migrate/transform large dataset"
  │  └─> WORKFLOW 4: Complex Data Migration
  │
  ├─ "Build new feature from scratch"
  │  └─> WORKFLOW 5: Feature Implementation with TDD
  │
  └─ "Production error/unexpected behavior"
     └─> WORKFLOW 6: Production Incident Investigation
```

---

## Skill Sequencing Framework

### Core Principles

1. **Sequential Dependencies**: Some skills must run before others
   - Investigation skills before optimization
   - Analysis before implementation
   - Verification before deployment

2. **Parallel Independence**: Skills with no dependencies run simultaneously
   - Multiple optimization techniques
   - Independent code reviews
   - Concurrent test execution

3. **Feedback Loops**: Some workflows cycle back for re-evaluation
   - Performance testing → Profiling → Optimization → Testing
   - Test failures → Debugging → Fix → Re-test

4. **Approval Gates**: Human review required before certain transitions
   - Before breaking changes
   - Before production deployments
   - Before deleting database schema

### Skill Dependency Matrix

| Workflow | Skill Sequence | Dependencies | Parallelizable |
|----------|--------|--------------|-----------------|
| Async Migration | 1. Analysis → 2. Conversion → 3. Testing | Sequential | No (step 2 depends on 1) |
| Performance Opt | 1. Profiling → 2. Analysis → 3-5. Optimizations → 6. Testing | Seq → Parallel → Seq | Yes (steps 3-5 parallel) |
| API Integration | 1. Design → 2. Implementation → 3. Resilience → 4. Testing | Sequential | No |
| Data Migration | 1. Planning → 2. Extraction → 3. Transform → 4. Load → 5. Validation | Sequential | No |
| TDD Feature | 1. Design → 2. Tests → 3. Implementation → 4. Refactor → 5. Verify | Sequential | No |
| Incident Investigation | 1. Gather → 2. Analyze → 3. Diagnose → 4. Fix → 5. Verify | Sequential | No |

---

## Workflow 1: Async Migration of Legacy Database Layer

**Duration:** 4-8 hours | **Risk:** Medium | **Impact:** Critical (blocks performance improvements)

### Objective

Convert synchronous database repository methods to async/await patterns throughout the data access layer. This unblocks EF Core async improvements and enables non-blocking I/O.

### Business Impact

- Frees thread pool threads during I/O operations
- Improves request handling capacity under high load
- Enables connection pool efficiency
- Required foundation for performance optimization (Workflow 2)

### Skill Sequence

```
STEP 1: Code Analysis & Pattern Detection
  Skill: dotnet-async-specialist
  Input: Repository files (UserRepo, ProjectRepo, etc.)
  Activities:
    - Scan all repositories for sync patterns
    - Categorize methods by conversion difficulty
    - Identify dependencies and call chains
  Output: Migration roadmap with priority order
  Metrics: Total methods to convert, dependency graph

STEP 2: Method-by-Method Conversion
  Skill: dotnet-async-specialist
  Input: Migration roadmap from Step 1
  Parallel Tasks (Independent Conversions):
    - Convert authentication repositories
    - Convert project repositories
    - Convert financial repositories
    - Convert asset repositories
    - Convert utility repositories
  Activities per task:
    - Change method signatures (async Task<T>)
    - Replace .Result, .Wait() with await
    - Add ConfigureAwait(false) where appropriate
    - Update callers to use await
  Output: Async-converted code for each repository
  Metrics: Methods converted, .Result/.Wait() eliminated

STEP 3: Integration Testing
  Skill: dotnet-testing-specialist + dotnet-async-specialist
  Input: Converted repositories + existing tests
  Activities:
    - Write async test methods (async Task)
    - Test each converted method individually
    - Test end-to-end workflows with multiple async calls
    - Verify no deadlocks in ASP.NET Core context
    - Load test with concurrent requests
  Output: Passing test suite covering converted code
  Metrics: Test coverage, concurrent request count

STEP 4: Verification & Validation
  Skill: performance-engineer + security-auditor
  Input: Converted code + test results
  Activities:
    - Compare performance (throughput, latency)
    - Verify thread safety (no race conditions)
    - Check exception handling in async contexts
    - Validate security (no token leaks in tasks)
    - Review logging (async context issues)
  Output: Performance baseline + validation report
  Metrics: Improvement %, thread safety score

STEP 5: Production Rollout (If Approved)
  Skill: devops-engineer
  Input: Validated changes + deployment plan
  Activities:
    - Stage in test environment
    - Monitor for async-specific errors
    - Gradual rollout to production
    - Monitor thread pool utilization
    - Monitor request latency
  Output: Deployed async code in production
  Metrics: Success rate, error rate, performance delta
```

### Decision Points

**Decision 1: Method Conversion Strategy**
```
Question: Should we use Task.Run() to make code "async" without changing logic?
  ❌ NO - Task.Run() is anti-pattern (unnecessary thread usage)
  ✅ YES - Properly await all async calls in method body
       - Remove .Result and .Wait() completely
       - Change method signature to async Task<T>
```

**Decision 2: Partial vs Complete Conversion**
```
Question: Can we convert repositories incrementally without breaking consumers?
  ✅ YES - Create overloads:
       - Keep sync method calling async method internally
       - Gradual migration of callers
       - Eventually remove sync wrapper
  ❌ NO - Big bang approach:
       - Convert everything simultaneously
       - Update all callers
       - Higher risk but cleaner
```

**Decision 3: ConfigureAwait Strategy**
```
Question: Should we add ConfigureAwait(false) throughout?
  ✅ YES - In library/framework code (repositories, services)
       - Avoids unnecessary UI context captures
       - Improves performance
       - Essential for scalability
  ❌ NO - In UI layer (MVC controllers)
       - Need UI context for view rendering
       - Can omit ConfigureAwait(false)
```

### Concrete Example: User Repository Migration

**Before (Synchronous):**
```csharp
public class UserRepo : IUserRepo
{
    public User GetUserById(int id)
    {
        // Synchronous - blocks thread during I/O
        return _context.Users.FirstOrDefault(u => u.UserId == id);
    }
    
    public List<User> GetAllUsers()
    {
        return _context.Users.ToList();
    }
}
```

**After (Asynchronous):**
```csharp
public class UserRepo : IUserRepo
{
    public async Task<User> GetUserByIdAsync(int id)
    {
        // Asynchronous - releases thread during I/O
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == id)
            .ConfigureAwait(false);
    }
    
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
```

**Caller Update (Controller):**
```csharp
// Before
[HttpGet("{id}")]
public IActionResult GetUser(int id)
{
    var user = _userService.GetUser(id); // Blocks
    return Ok(user);
}

// After
[HttpGet("{id}")]
public async Task<IActionResult> GetUser(int id)
{
    var user = await _userService.GetUserAsync(id); // Non-blocking
    return Ok(user);
}
```

### Performance Metrics

| Metric | Before | After | Improvement |
|--------|--------|-------|------------|
| Thread Pool Utilization | 85% | 45% | 47% reduction |
| Request Throughput | 500 req/s | 2,500 req/s | 400% increase |
| P95 Latency | 250ms | 85ms | 66% reduction |
| GC Pressure | 450 MB/min | 180 MB/min | 60% reduction |

### Success Criteria

- [ ] All repository methods converted to async
- [ ] No sync-over-async patterns (.Result, .Wait()) in new code
- [ ] All unit tests passing with async signatures
- [ ] Integration tests show improved throughput
- [ ] Production deployment successful with no errors
- [ ] Performance metrics show improvement

---

## Workflow 2: Performance Optimization with EF Core

**Duration:** 6-12 hours | **Risk:** Medium-High | **Impact:** High (directly improves user experience)

### Objective

Identify and eliminate N+1 queries, add missing indexes, and optimize LINQ queries in the most critical data access paths.

### Business Impact

- Reduce database query times by 60-80%
- Improve page load times for complex views
- Reduce server resource consumption
- Prevent performance degradation as data grows

### Skill Sequence

```
STEP 1: Performance Profiling
  Skill: performance-engineer + sql-server-optimizer
  Input: Running application + production access logs
  Activities:
    - Profile API endpoints for slow queries (>1s)
    - Profile MVC views for page load times (>2s)
    - Capture query execution plans
    - Identify N+1 queries
    - Identify missing indexes
    - Measure memory usage during operations
  Output: Performance profile report with hot spots
  Metrics: Query times, N+1 count, index recommendations

STEP 2: Root Cause Analysis (Parallel)
  ├─ TASK A: N+1 Query Analysis
  │  Skill: efcore-migration-specialist
  │  Input: Performance report + code
  │  Activities:
  │    - Identify LINQ queries executing in loops
  │    - Trace Include() and ThenInclude() usage
  │    - Map query patterns to database hits
  │  Output: N+1 issue list with locations
  │  Metrics: N+1 queries found, query count reduction potential
  │
  ├─ TASK B: Missing Index Analysis
  │  Skill: sql-server-optimizer
  │  Input: Execution plans + table statistics
  │  Activities:
  │    - Analyze execution plans for index seeks
  │    - Identify frequently scanned tables
  │    - Review foreign key columns without indexes
  │  Output: Index recommendation list with impact estimates
  │  Metrics: Estimated query improvement per index
  │
  └─ TASK C: Query Optimization Opportunities
     Skill: efcore-migration-specialist
     Input: LINQ code + execution plans
     Activities:
       - Identify inefficient projections
       - Find unnecessary AsEnumerable() calls
       - Detect suboptimal filtering
     Output: LINQ optimization recommendations
     Metrics: Memory savings, database round-trip reduction

STEP 3: Implementation (Sequential)
  Skill: efcore-migration-specialist + sql-server-optimizer
  Phase 1: Add Missing Indexes (LOW RISK)
    - Create indexes on foreign keys
    - Create indexes on frequently filtered columns
    - Execute during maintenance window
  Phase 2: Eliminate N+1 Queries (MEDIUM RISK)
    - Add Include() clauses for related entities
    - Replace loops with batch queries
    - Update LINQ projections for efficiency
  Phase 3: Optimize LINQ Queries (MEDIUM RISK)
    - Simplify query logic
    - Move filtering to database
    - Reduce selected columns
  Output: Optimized database layer code
  Metrics: Query count reduction, execution time improvement

STEP 4: Verification & Testing
  Skill: performance-engineer + dotnet-testing-specialist
  Input: Optimized code + test suite
  Activities:
    - Re-profile optimized code
    - Compare before/after metrics
    - Stress test with concurrent requests
    - Load test with realistic data volumes
    - Verify correctness with all existing tests
    - Test with large datasets (10k+ records)
  Output: Verified optimizations with performance metrics
  Metrics: Performance delta %, test pass rate

STEP 5: Deployment & Monitoring
  Skill: devops-engineer
  Input: Verified optimizations + monitoring plan
  Activities:
    - Deploy index changes (non-blocking)
    - Deploy code changes in controlled rollout
    - Monitor query times in production
    - Monitor database CPU utilization
    - Monitor memory usage
  Output: Deployed optimizations in production
  Metrics: Production performance improvement
```

### Decision Points

**Decision 1: N+1 Elimination Strategy**
```
Question: How to fix N+1 query for nested related entities?

SCENARIO: Invoice with LineItems with related Products

Option A: Use Include().ThenInclude()
  var invoices = await _context.Invoices
    .Include(i => i.LineItems)
      .ThenInclude(li => li.Product)
    .ToListAsync();
  
  ✅ PROS: Single query, eager loading, simple
  ❌ CONS: All related data loaded (memory overhead)

Option B: Filtered projection
  var invoices = await _context.Invoices
    .Select(i => new InvoiceDto
    {
      Id = i.Id,
      LineItems = i.LineItems.Select(li => new LineItemDto
      {
        Id = li.Id,
        ProductName = li.Product.Name
      })
    })
    .ToListAsync();
  
  ✅ PROS: Only needed data, no N+1, efficient
  ❌ CONS: More complex, requires DTO mapping

Option C: Batch loading with SelectMany
  var invoices = await _context.Invoices.ToListAsync();
  var lineItems = await _context.LineItems
    .Where(li => invoices.Select(i => i.Id).Contains(li.InvoiceId))
    .ToListAsync();
  
  ✅ PROS: Explicit control, 2 queries total
  ❌ CONS: Manual joining required

RECOMMENDATION: Use Option B (projection) for API queries, 
               Option A (Include) for rich domain operations
```

**Decision 2: Index Creation Priority**
```
Question: Which indexes to create first (performance vs maintenance cost)?

Scoring Rubric:
  Impact Score = (Query Frequency × Estimated Time Improvement) / Index Maintenance Cost
  
Evaluate each candidate:
  - Query Frequency: How often is this column filtered? (1-10 scale)
  - Time Improvement: Query time reduction? (10%, 50%, 90%+)
  - Maintenance Cost: Index update overhead? (1-10 scale)

Example Candidates:
  1. Users.EmailId (Frequency: 10, Improvement: 90%, Cost: 1) = Score 90
  2. Projects.CreatedDate (Frequency: 7, Improvement: 40%, Cost: 3) = Score 9.3
  3. JobTickets.AssignedUserId (Frequency: 9, Improvement: 60%, Cost: 2) = Score 27

Priority Order: Create in descending score order
```

**Decision 3: Data Loading Threshold**
```
Question: When should we use pagination vs loading all data?

RULE: If row count > 1,000, use pagination

Pagination Implementation:
  - Default page size: 25-50 rows
  - API parameter: ?page=1&pageSize=50
  - Add skip/take to queries
  - Return total count for UI

Example:
  public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(int page = 1, int pageSize = 50)
  {
      var skip = (page - 1) * pageSize;
      var total = await _context.Invoices.CountAsync();
      var invoices = await _context.Invoices
          .OrderByDescending(i => i.CreatedDate)
          .Skip(skip)
          .Take(pageSize)
          .Select(i => new InvoiceDto { ... })
          .ToListAsync();
      return new PagedResult<InvoiceDto> { Data = invoices, Total = total };
  }
```

### Concrete Example: Invoice Query Optimization

**Before (N+1 Problem):**
```csharp
public async Task<List<InvoiceDto>> GetInvoicesAsync()
{
    // Query 1: Load invoices
    var invoices = await _context.Invoices.ToListAsync();
    
    var result = new List<InvoiceDto>();
    foreach (var invoice in invoices)
    {
        // Query 2-N: Load each invoice's line items (N queries!)
        var lineItems = await _context.LineItems
            .Where(li => li.InvoiceId == invoice.Id)
            .ToListAsync();
        
        // Query 2N+1-3N: Load each product (N more queries!)
        foreach (var lineItem in lineItems)
        {
            lineItem.Product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == lineItem.ProductId);
        }
        
        result.Add(MapToDto(invoice, lineItems));
    }
    return result; // Total queries: 1 + N + N = 2N+1
}
```

**After (Optimized with Include):**
```csharp
public async Task<List<InvoiceDto>> GetInvoicesAsync()
{
    // Single query with eager loading
    var invoices = await _context.Invoices
        .AsNoTracking()
        .Include(i => i.LineItems)
            .ThenInclude(li => li.Product)
        .OrderByDescending(i => i.CreatedDate)
        .ToListAsync();
    
    return invoices.Select(MapToDto).ToList(); // 1 query total
}
```

**Even Better (Optimized with Projection):**
```csharp
public async Task<List<InvoiceDto>> GetInvoicesAsync()
{
    // Single query with projection - only selected data
    return await _context.Invoices
        .AsNoTracking()
        .OrderByDescending(i => i.CreatedDate)
        .Select(i => new InvoiceDto
        {
            Id = i.Id,
            Number = i.Number,
            Total = i.Total,
            LineItems = i.LineItems.Select(li => new LineItemDto
            {
                Id = li.Id,
                Description = li.Description,
                Quantity = li.Quantity,
                UnitPrice = li.UnitPrice,
                ProductName = li.Product.Name // Included in query
            }).ToList()
        })
        .ToListAsync(); // 1 query, only needed columns
}

private record InvoiceDto
{
    public int Id { get; init; }
    public string Number { get; init; }
    public decimal Total { get; init; }
    public List<LineItemDto> LineItems { get; init; }
}

private record LineItemDto
{
    public int Id { get; init; }
    public string Description { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public string ProductName { get; init; }
}
```

### Index Creation Example

**Before (Missing Indexes):**
```csharp
// This query requires full table scan on LineItems
var lineItems = await _context.LineItems
    .Where(li => li.InvoiceId == invoiceId && li.IsActive)
    .ToListAsync();
// Execution plan: Table Scan, 500ms on 100k rows

// This query requires full table scan on Invoices
var recentInvoices = await _context.Invoices
    .Where(i => i.CustomerId == customerId && i.CreatedDate > DateTime.Now.AddMonths(-1))
    .ToListAsync();
// Execution plan: Table Scan, 1200ms on 1M rows
```

**After (Indexes Created):**
```csharp
// Step 1: Add migrations to create indexes
// Migrations/20251118_AddLineItemIndexes.cs
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Composite index on InvoiceId + IsActive
    migrationBuilder.CreateIndex(
        name: "IX_LineItems_InvoiceId_IsActive",
        table: "LineItems",
        columns: new[] { "InvoiceId", "IsActive" });
}

// Step 2: Add migration for Invoice indexes
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Composite index on CustomerId + CreatedDate
    migrationBuilder.CreateIndex(
        name: "IX_Invoices_CustomerId_CreatedDate",
        table: "Invoices",
        columns: new[] { "CustomerId", "CreatedDate" });
}

// Now the same queries execute much faster:
// LineItems query: Index Seek, 15ms (33x faster!)
// Invoices query: Index Seek, 45ms (26x faster!)
```

### Performance Metrics

| Scenario | Before | After | Improvement |
|----------|--------|-------|------------|
| Load Invoice Detail (100k lines) | 2,500ms | 150ms | 94% faster |
| List Invoices for Customer | 3,200ms | 85ms | 97% faster |
| Search Invoices (date range) | 5,600ms | 120ms | 98% faster |
| Update LineItem Quantity | 450ms | 80ms | 82% faster |
| Monthly Report Generation | 45,000ms | 2,800ms | 94% faster |

### Success Criteria

- [ ] All slow queries (>1s) optimized to <200ms
- [ ] N+1 queries eliminated from critical paths
- [ ] Indexes created on foreign keys and frequently filtered columns
- [ ] Load tests show 50%+ improvement in throughput
- [ ] Memory usage stable or reduced
- [ ] All existing tests passing
- [ ] Production deployment shows measurable improvement

---

## Workflow 3: Resilient API Integration

**Duration:** 4-6 hours | **Risk:** Medium | **Impact:** High (prevents cascading failures)

### Objective

Implement resilience patterns (retry, circuit breaker, timeout) for external API calls (QuickBooks, Bill.com, SendGrid).

### Business Impact

- Prevent cascading failures when external services fail
- Reduce failed transactions and user-facing errors
- Improve system reliability and uptime
- Enable graceful degradation

### Skill Sequence

```
STEP 1: Dependency Analysis
  Skill: api-resilience-specialist
  Input: Codebase search for external API calls
  Activities:
    - Identify all external API integrations
    - Categorize by criticality (critical, important, optional)
    - Document failure modes for each
    - Analyze current error handling
  Output: Dependency map with resilience gaps
  Metrics: Services identified, gaps found

STEP 2: Policy Design (Based on Decision Tree)
  Skill: api-resilience-specialist
  Input: Dependency analysis + failure modes
  Activities:
    - For each API integration, choose resilience policy
    - Use quick reference: polly-policy-selector.md
    - Define retry counts, timeout values
    - Define circuit breaker thresholds
    - Design fallback strategies
  Output: Policy specification for each integration
  Metrics: Policies designed, fallback strategies defined

STEP 3: Implementation
  Skill: api-resilience-specialist + dotnet-core-specialist
  Input: Policy specifications + code locations
  Parallel Tasks (Per Integration):
    - QuickBooks Integration
    - Bill.com Integration
    - SendGrid Email Service
    - Other integrations
  Activities per integration:
    - Add Polly NuGet package (if not present)
    - Create policy factories (RetryPolicy, CircuitBreaker)
    - Wrap API calls with policies
    - Implement fallback logic
    - Add structured logging
  Output: Resilient API client implementations
  Metrics: Integrations wrapped, policy coverage

STEP 4: Testing Resilience Scenarios
  Skill: dotnet-testing-specialist
  Input: Resilient API implementations
  Activities:
    - Test successful requests (baseline)
    - Test timeout scenarios
    - Test retry logic (with gradual backoff)
    - Test circuit breaker triggering
    - Test circuit breaker recovery
    - Test fallback execution
    - Stress test with concurrent requests
  Output: Passing test suite for resilience scenarios
  Metrics: Test coverage, scenarios tested

STEP 5: Integration & Production Rollout
  Skill: devops-engineer
  Input: Tested implementations + monitoring plan
  Activities:
    - Deploy to staging environment
    - Run integration tests with real services
    - Monitor resilience metrics (retries, failures)
    - Monitor circuit breaker state changes
    - Gradual rollout to production
    - Monitor production metrics
  Output: Deployed resilience patterns in production
  Metrics: Failure recovery rate, service availability
```

### Decision Points

**Decision 1: Resilience Pattern Selection**
```
For each API integration, answer:

1. What's the acceptable timeout?
   - Critical services: 5-10 seconds
   - Important services: 15-30 seconds
   - Optional services: 30-60 seconds

2. Should we retry on failure?
   - YES: For transient failures (timeouts, temporary errors)
   - NO: For permanent failures (invalid request, not found)

3. How many retries?
   - Critical: 3-5 retries with exponential backoff
   - Important: 2-3 retries
   - Optional: 1-2 retries

4. Should we use circuit breaker?
   - YES: For critical services or high-volume integrations
   - NO: For one-off requests or admin operations

5. What's the fallback strategy?
   - Critical: Queue for later processing (Hangfire job)
   - Important: Return cached/stale data
   - Optional: Return error to user

See quick reference: polly-policy-selector.md for detailed decision tree
```

### Concrete Example: QuickBooks Integration Resilience

**Before (No Resilience):**
```csharp
public class QuickBooksService
{
    private readonly HttpClient _httpClient;
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            // Direct call - no retry, no timeout, no circuit breaker
            var response = await _httpClient.PostAsJsonAsync(
                "https://api.quickbooks.com/v2/invoices",
                invoice);
            
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            // No retry, no fallback - entire operation fails
            throw new QuickBooksIntegrationException("Failed to sync invoice", ex);
        }
    }
}
```

**After (With Resilience):**
```csharp
public class QuickBooksService
{
    private readonly HttpClient _httpClient;
    private readonly IAsyncPolicy<HttpResponseMessage> _policy;
    private readonly ILogger<QuickBooksService> _logger;
    
    public QuickBooksService(HttpClient httpClient, ILogger<QuickBooksService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _policy = CreateResiliencePolicy();
    }
    
    private IAsyncPolicy<HttpResponseMessage> CreateResiliencePolicy()
    {
        // Retry Policy: 3 attempts with exponential backoff
        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TimeoutRejectedException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode 
                && (int)r.StatusCode >= 500) // Retry on 5xx
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(
                    Math.Pow(2, retryAttempt)), // 2s, 4s, 8s
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning(
                        "QuickBooks retry {RetryCount} after {Delay}ms", 
                        retryCount, timespan.TotalMilliseconds);
                });
        
        // Timeout Policy: 10 second timeout
        var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(10));
        
        // Circuit Breaker Policy: Break after 5 failures in 30s window
        var circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .CircuitBreakerAsync<HttpResponseMessage>(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    _logger.LogError(
                        "QuickBooks circuit breaker opened for {Duration}ms", 
                        duration.TotalMilliseconds);
                });
        
        // Combine policies: Timeout -> Retry -> CircuitBreaker
        return Policy.WrapAsync(timeoutPolicy, retryPolicy, circuitBreakerPolicy);
    }
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            // Execute with resilience policies
            var response = await _policy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Syncing invoice {InvoiceId} to QuickBooks", invoice.Id);
                
                return await _httpClient.PostAsJsonAsync(
                    "https://api.quickbooks.com/v2/invoices",
                    invoice);
            });
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Invoice {InvoiceId} synced successfully", invoice.Id);
                return true;
            }
            else
            {
                _logger.LogError("QuickBooks returned {StatusCode}", response.StatusCode);
                return false;
            }
        }
        catch (BrokenCircuitException ex)
        {
            // Circuit breaker is open - queue for later retry
            _logger.LogError("QuickBooks circuit breaker open, queuing invoice {InvoiceId}", invoice.Id);
            await _queueService.EnqueueQuickBooksSync(invoice);
            return false;
        }
        catch (OperationCanceledException ex)
        {
            // Timeout occurred - queue for retry
            _logger.LogError("QuickBooks sync timeout for invoice {InvoiceId}", invoice.Id);
            await _queueService.EnqueueQuickBooksSync(invoice);
            return false;
        }
    }
}
```

**Dependency Injection Registration:**
```csharp
// In Startup.cs
services.AddHttpClient<IQuickBooksService, QuickBooksService>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri("https://api.quickbooks.com/v2/");
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "<token>");
    })
    .AddTransientHttpErrorPolicy(p => p.WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(2)));
```

### Monitoring & Observability

**Key Metrics to Monitor:**

```csharp
// In resilient implementation
public class QuickBooksResilienceMetrics
{
    private readonly Counter _successCount;
    private readonly Counter _retryCount;
    private readonly Counter _circuitBreakerOpenCount;
    private readonly Gauge _circuitBreakerState; // 0=closed, 1=open
    private readonly Histogram _requestDurationMs;
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        using var timer = _requestDurationMs.NewTimer();
        
        try
        {
            var result = await _policy.ExecuteAsync(() => SyncToQuickBooks(invoice));
            _successCount.Inc();
            return result;
        }
        catch (BrokenCircuitException)
        {
            _circuitBreakerOpenCount.Inc();
            _circuitBreakerState.Set(1); // Open
            return false;
        }
    }
}

// In Prometheus/metrics dashboard:
// - qb_sync_success_total: Trending up = healthy
// - qb_sync_retries_total: Elevated = transient issues
// - qb_circuit_breaker_open_total: Should be 0 or rare
// - qb_request_duration_ms: P95 should be <10s
```

### Success Criteria

- [ ] All external API calls wrapped with resilience policies
- [ ] Retry logic tested and working correctly
- [ ] Circuit breaker triggers and recovers properly
- [ ] Timeout handling prevents cascading failures
- [ ] Fallback strategies implemented for critical services
- [ ] Production metrics show improved resilience
- [ ] No increase in user-facing errors

---

## Workflow 4: Complex Data Migration

**Duration:** 8-16 hours | **Risk:** High | **Impact:** Critical (data correctness)

### Objective

Safely extract, transform, and load large datasets with validation at each stage to prevent data loss or corruption.

### Business Impact

- Enables consolidation or restructuring of data
- Supports platform migration or upgrades
- Ensures data integrity and traceability
- Allows rollback if issues discovered

### Skill Sequence

```
STEP 1: Migration Planning & Validation Strategy
  Skill: sql-server-optimizer + efcore-migration-specialist
  Input: Source and target schema definitions
  Activities:
    - Document source data structure
    - Document target data structure
    - Map source columns to target columns
    - Identify data type conversions needed
    - Define validation rules for each column
    - Plan rollback strategy
  Output: Migration specification with validation checklist
  Metrics: Column mappings, validation rules

STEP 2: ETL Script Development
  Skill: sql-server-optimizer
  Input: Migration specification from Step 1
  Activities:
    - Write SQL extraction queries
    - Write data transformation logic
    - Write data validation queries
    - Handle null/empty values
    - Handle type conversions
    - Implement error logging
  Output: ETL scripts tested on sample data
  Metrics: Script success rate on test data

STEP 3: Dry-Run Execution
  Skill: sql-server-optimizer + devops-engineer
  Input: ETL scripts + staging environment
  Activities:
    - Execute migration on copy of production data
    - Validate row counts before/after
    - Validate data integrity
    - Check for orphaned records
    - Verify referential integrity
    - Test rollback procedure
    - Document issues found
  Output: Dry-run report with issues
  Metrics: Data integrity score, issues found

STEP 4: Issue Resolution
  Skill: sql-server-optimizer + efcore-migration-specialist
  Input: Dry-run issues + ETL scripts
  Activities:
    - Fix data transformation logic
    - Handle edge cases discovered
    - Update validation rules
    - Re-test on fresh copy
  Output: Corrected ETL scripts
  Metrics: Issues resolved

STEP 5: Production Migration (Approved & Scheduled)
  Skill: devops-engineer
  Input: Validated ETL scripts + migration window
  Activities:
    - Stop application (if needed)
    - Execute migration in transaction
    - Validate results
    - Test application with migrated data
    - Monitor for errors
    - Keep rollback ready
  Output: Migrated data in production
  Metrics: Migration success, data integrity maintained
```

### Decision Points

**Decision 1: Migration Approach**
```
Question: Should we migrate in single transaction or batches?

SINGLE TRANSACTION (SAFE, SLOWER):
  BEGIN TRANSACTION
    EXEC usp_MigrateData
  COMMIT
  
  ✅ PROS: All-or-nothing, rollback is one command
  ❌ CONS: Locks table during migration, slow, transaction log impact
  
  Use when:
  - Small datasets (<1M rows)
  - Quick migrations (<5 minutes)
  - High consistency requirements

BATCH MIGRATION (FAST, RISKY):
  DECLARE @BatchSize = 10000
  WHILE EXISTS(SELECT 1 FROM SourceTable WHERE MigratedFlag = 0)
  BEGIN
    BEGIN TRANSACTION
      INSERT INTO TargetTable
      SELECT TOP (@BatchSize) ... FROM SourceTable WHERE MigratedFlag = 0
      UPDATE SourceTable SET MigratedFlag = 1 WHERE ... (matched rows)
    COMMIT
  END
  
  ✅ PROS: Faster, less table lock, easier rollback
  ❌ CONS: Risk of partial migration if interrupted
  
  Use when:
  - Large datasets (>10M rows)
  - Long migrations (>5 minutes)
  - Can tolerate re-running batches

RECOMMENDATION: Use batch migration for large data,
               Single transaction for small/critical data
```

**Decision 2: Validation Completeness**
```
Question: How much validation is required?

MINIMAL (FASTEST):
  - Row count before/after
  - No null checks
  - No data type validation
  
STANDARD (RECOMMENDED):
  - Row count before/after
  - Null values handled correctly
  - Data types correct
  - Foreign key references valid
  - Sample row spot-check
  
COMPREHENSIVE (THOROUGH):
  - All of above, plus:
  - Hash/checksum validation
  - Statistical comparison
  - Business rule validation
  - Manual review of edge cases
  
RECOMMENDATION: Use Standard for most migrations,
               Comprehensive for financial/critical data
```

### Concrete Example: User Data Migration

**Scenario:** Consolidating user records from legacy system into SoloManager

**STEP 1: Planning**
```csharp
// Migration Specification Document
/*
SOURCE: LegacyDB.dbo.Users
TARGET: SoloManager.dbo.Users

MAPPINGS:
  LegacyUserID (INT) -> UserId (INT) [Primary Key]
  FirstName (VARCHAR) -> FirstName (NVARCHAR) [No change]
  LastName (VARCHAR) -> LastName (NVARCHAR) [No change]
  EmailAddress (VARCHAR) -> Email (NVARCHAR) [Column renamed]
  Phone (VARCHAR) -> PhoneNumber (NVARCHAR) [Column renamed]
  IsActive (BIT) -> IsActive (BIT) [No change]
  CreatedDate (DATETIME) -> CreatedDate (DATETIME2) [Type conversion]
  NULL -> CreatedBy (INT) [New field, default current user]
  
VALIDATION:
  - All required fields present (FirstName, LastName, Email)
  - Email format valid
  - No duplicate emails
  - Phone numbers valid format (optional)
  - CreatedDate not in future
  - UserId not already in target

ROLLBACK:
  - Keep backup of target Users table pre-migration
  - If issues found, RESTORE from backup
  - Re-run migration after fixes
*/
```

**STEP 2: ETL Script Development**
```sql
-- Migration/20251118_MigrateUsers.sql

-- Step 1: Validate source data
IF (SELECT COUNT(*) FROM LegacyDB.dbo.Users WHERE FirstName IS NULL OR FirstName = '') > 0
BEGIN
    THROW 50001, 'Source has users with NULL/empty FirstName', 1;
END

IF (SELECT COUNT(*) FROM LegacyDB.dbo.Users WHERE Email IS NULL OR Email = '') > 0
BEGIN
    THROW 50002, 'Source has users with NULL/empty Email', 1;
END

-- Step 2: Create backup of target
IF OBJECT_ID('dbo.Users_Backup_20251118') IS NOT NULL
    DROP TABLE dbo.Users_Backup_20251118;
    
SELECT * INTO dbo.Users_Backup_20251118 FROM dbo.Users;

-- Step 3: Migrate data with validation
BEGIN TRANSACTION
BEGIN TRY
    -- Insert users from source
    INSERT INTO dbo.Users (
        UserId,
        FirstName,
        LastName,
        Email,
        PhoneNumber,
        IsActive,
        CreatedDate,
        CreatedBy
    )
    SELECT
        lu.LegacyUserID,
        lu.FirstName,
        lu.LastName,
        LOWER(TRIM(lu.EmailAddress)), -- Normalize email
        lu.Phone,
        lu.IsActive,
        CAST(lu.CreatedDate AS DATETIME2),
        1 -- Current user ID
    FROM LegacyDB.dbo.Users lu
    WHERE NOT EXISTS (
        -- Don't insert if user already exists
        SELECT 1 FROM dbo.Users u WHERE u.Email = LOWER(TRIM(lu.EmailAddress))
    );
    
    COMMIT TRANSACTION;
    
    -- Step 4: Validation after migration
    DECLARE @SourceCount INT = (SELECT COUNT(*) FROM LegacyDB.dbo.Users);
    DECLARE @TargetCount INT = (SELECT COUNT(*) FROM dbo.Users);
    DECLARE @MigratedCount INT = @TargetCount - @SourceCount;
    
    IF @MigratedCount > 0
    BEGIN
        PRINT CONCAT('Successfully migrated ', @MigratedCount, ' users');
        PRINT CONCAT('Source: ', @SourceCount, ' | Target: ', @TargetCount);
    END
    ELSE
    BEGIN
        THROW 50003, 'No users were migrated', 1;
    END
    
END TRY
BEGIN CATCH
    -- Rollback on error
    ROLLBACK TRANSACTION;
    THROW;
END CATCH
```

**STEP 3: Dry-Run Validation**
```sql
-- Dry-Run Validation Query

-- Test 1: Row count validation
SELECT
    SourceCount = (SELECT COUNT(*) FROM LegacyDB.dbo.Users),
    TargetCount = (SELECT COUNT(*) FROM dbo.Users),
    MigrationStatus = CASE
        WHEN (SELECT COUNT(*) FROM LegacyDB.dbo.Users) = (SELECT COUNT(*) FROM dbo.Users)
        THEN 'SUCCESS - All rows migrated'
        ELSE 'FAILED - Row count mismatch'
    END;

-- Test 2: Email uniqueness
SELECT
    DuplicateEmails = COUNT(*),
    Status = CASE WHEN COUNT(*) = 0 THEN 'PASS' ELSE 'FAIL' END
FROM dbo.Users
GROUP BY Email
HAVING COUNT(*) > 1;

-- Test 3: Data type conversion validation
SELECT
    CreatedDateValidation = CASE
        WHEN COUNT(*) = 0 THEN 'PASS - No future dates'
        ELSE 'FAIL - Future dates found'
    END,
    FutureDateCount = COUNT(*)
FROM dbo.Users
WHERE CreatedDate > GETUTCDATE();

-- Test 4: Referential integrity
SELECT
    UsersWithoutDepartment = COUNT(*),
    Status = CASE WHEN COUNT(*) = 0 THEN 'PASS' ELSE 'FAIL' END
FROM dbo.Users
WHERE DepartmentId IS NOT NULL
  AND DepartmentId NOT IN (SELECT DepartmentId FROM dbo.Departments);

-- Test 5: Sample data spot check
SELECT TOP 10 UserId, FirstName, LastName, Email, CreatedDate
FROM dbo.Users
ORDER BY NEWID(); -- Random sample
```

### Success Criteria

- [ ] Source and target row counts match (or documented difference explained)
- [ ] No data lost in migration
- [ ] Data types converted correctly
- [ ] Foreign key references valid
- [ ] Business rules verified
- [ ] Rollback tested and working
- [ ] Production migration successful

---

## Workflow 5: Feature Implementation with TDD

**Duration:** 4-8 hours per feature | **Risk:** Low | **Impact:** Varies (feature-specific)

### Objective

Implement new feature using Test-Driven Development (RED-GREEN-REFACTOR) to ensure correctness, maintainability, and full test coverage.

### Business Impact

- Ensures feature works as designed
- Prevents regressions with comprehensive tests
- Improves code quality and maintainability
- Reduces debugging and bug-fix cycles

### Skill Sequence

```
STEP 1: Feature Requirements Analysis
  Skill: construction-domain-expert (for domain understanding)
  Input: User story or feature request
  Activities:
    - Define acceptance criteria (exact, testable)
    - Identify edge cases and error scenarios
    - Validate business logic with domain expert
    - Document assumptions
  Output: Acceptance criteria document
  Metrics: Clarity score, edge cases identified

STEP 2: Design & Test Planning
  Skill: tdd-specialist
  Input: Acceptance criteria from Step 1
  Activities:
    - Map feature to layers (API, Service, Repository, UI)
    - Design test structure (unit, integration, E2E)
    - Write test names and structure (before implementation)
    - Identify fixtures and mocks needed
  Output: Test case document with structure
  Metrics: Test cases planned, complexity estimated

STEP 3: RED Phase - Write Failing Tests
  Skill: tdd-specialist + dotnet-testing-specialist
  Input: Test plan from Step 2
  Activities:
    - Write unit tests for business logic
    - Write integration tests for API layer
    - Write E2E tests for user workflows
    - Run tests (all should fail - RED phase)
  Output: Failing test suite
  Metrics: Tests written, all failing

STEP 4: GREEN Phase - Implement Feature
  Skill: dotnet-core-specialist + efcore-migration-specialist
  Input: Failing tests from Step 3
  Activities:
    - Implement repository methods (if needed)
    - Implement service business logic
    - Implement API controller endpoints
    - Implement UI (views/components)
    - Run tests frequently (RED → GREEN)
    - Make tests pass with minimal code
  Output: Implemented feature with passing tests
  Metrics: Tests passing, code coverage %, lines of code

STEP 5: REFACTOR Phase - Improve Code Quality
  Skill: code-reviewer
  Input: Working code from Step 4
  Activities:
    - Remove duplication
    - Improve naming clarity
    - Simplify complex logic
    - Add error handling
    - Optimize performance
    - Ensure tests still pass
  Output: Refactored, clean code
  Metrics: Cyclomatic complexity, code duplication %

STEP 6: Security & Performance Review
  Skill: security-auditor + performance-engineer
  Input: Completed feature code
  Activities:
    - Validate input validation
    - Check for SQL injection vulnerabilities
    - Verify authorization/authentication
    - Profile performance
    - Load test if applicable
  Output: Security & performance validation report
  Metrics: Vulnerabilities found, performance baseline

STEP 7: Integration & Deployment
  Skill: devops-engineer
  Input: Reviewed code + deployment plan
  Activities:
    - Deploy to staging
    - Run full test suite
    - Manual QA testing
    - Deploy to production
    - Monitor for issues
  Output: Deployed feature in production
  Metrics: Deployment success, user adoption
```

### Decision Points

**Decision 1: Test Scope**
```
Question: What ratio of unit vs integration vs E2E tests?

SIMPLE FEATURES (Display data, basic CRUD):
  - Unit tests: 60%
  - Integration tests: 30%
  - E2E tests: 10%
  
COMPLEX FEATURES (Business logic, calculations):
  - Unit tests: 50%
  - Integration tests: 35%
  - E2E tests: 15%
  
CRITICAL FEATURES (Payments, authorization):
  - Unit tests: 40%
  - Integration tests: 40%
  - E2E tests: 20%

RULE: Always test error paths and edge cases
      Always test boundary conditions
      Aim for 95%+ code coverage
```

**Decision 2: Mock vs Real Dependencies**
```
Question: When should we use mocks vs real dependencies?

UNIT TESTS:
  ✅ Mock external dependencies (database, HTTP, filesystem)
  ✅ Mock complex collaborators
  ❌ Don't mock the code under test
  
INTEGRATION TESTS:
  ✅ Use real database (test database, in-memory)
  ✅ Use real EF Core DbContext
  ❌ Mock external services (QuickBooks, Bill.com)
  ❌ Mock HTTP calls to other services
  
E2E TESTS:
  ✅ Use real application (whole stack)
  ✅ Use test database
  ❌ Don't mock application code
  ❌ Mock external services for deterministic tests
  
RECOMMENDATION: Follow pyramid: many unit tests,
               fewer integration tests, few E2E tests
```

### Concrete Example: Job Ticket Creation Feature

**STEP 1: Requirements Analysis**
```csharp
/*
USER STORY: As a project manager, I want to create job tickets
            so that field teams can track work assignments.

ACCEPTANCE CRITERIA:
  1. Create ticket with job number, description, assigned user
  2. Validate required fields (all required)
  3. Prevent duplicate job numbers in same project
  4. Prevent assigning unactive users
  5. Require user to be on project team
  6. Set creation timestamp and created-by user
  7. Return created ticket ID in response
  8. Audit log the creation

EDGE CASES:
  - Job number with leading zeros (should trim)
  - Whitespace-only descriptions (should reject)
  - Assigning to deleted user (should reject)
  - Concurrent creates of same job number (should reject second)

ERROR SCENARIOS:
  - Invalid project ID (404)
  - Invalid user ID (404)
  - User not on project (403)
  - Duplicate job number (409)
  - Required field missing (400)
*/
```

**STEP 2: Test Planning**
```csharp
// Test structure planned before implementation

// Unit Tests (Pure Logic)
public class JobTicketServiceTests
{
    // Test ticket creation success
    [Fact] public void CreateJobTicket_WithValidData_ReturnsTicketId() { }
    [Fact] public void CreateJobTicket_WithDuplicateNumber_ThrowsException() { }
    [Fact] public void CreateJobTicket_WithInactiveUser_ThrowsException() { }
    
    // Edge cases
    [Fact] public void CreateJobTicket_WithWhitespaceDescription_ThrowsException() { }
    [Fact] public void CreateJobTicket_WithLeadingZeros_TrimsJobNumber() { }
    
    // Authorization
    [Fact] public void CreateJobTicket_UserNotOnTeam_ThrowsUnauthorizedException() { }
}

// Integration Tests (API Layer)
public class JobTicketControllerTests
{
    // Success scenarios
    [Fact] public async Task CreateJobTicket_ValidRequest_Returns201Created() { }
    [Fact] public async Task CreateJobTicket_ReturnsTicketWithAllFields() { }
    
    // Error scenarios
    [Fact] public async Task CreateJobTicket_InvalidProject_Returns404() { }
    [Fact] public async Task CreateJobTicket_MissingRequired_Returns400() { }
    [Fact] public async Task CreateJobTicket_Unauthorized_Returns403() { }
}

// E2E Tests (Full User Workflow)
public class JobTicketWorkflowTests
{
    [Fact] public async Task CreateJobTicket_UserWorkflow_SuccessfulCreation() { }
    [Fact] public async Task CreateJobTicket_ViewInList_TicketAppears() { }
}
```

**STEP 3: RED - Write Failing Tests**
```csharp
// JobTicketServiceTests.cs
[TestClass]
public class JobTicketServiceTests
{
    private IJobTicketService _service;
    private Mock<IJobTicketRepository> _mockRepository;
    private Mock<IUserRepository> _mockUserRepository;
    
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IJobTicketRepository>();
        _mockUserRepository = new Mock<IUserRepository>();
        
        _service = new JobTicketService(
            _mockRepository.Object,
            _mockUserRepository.Object);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void CreateJobTicket_WithWhitespaceDescription_ThrowsException()
    {
        // Arrange
        var request = new CreateJobTicketRequest
        {
            ProjectId = 1,
            JobNumber = "JOB-001",
            Description = "   ", // Whitespace only
            AssignedUserId = 1
        };
        
        // Act
        _service.CreateJobTicket(request);
        
        // Assert - ExpectedException will handle
    }
    
    [TestMethod]
    public void CreateJobTicket_WithValidData_ReturnsTicketId()
    {
        // Arrange
        var request = new CreateJobTicketRequest
        {
            ProjectId = 1,
            JobNumber = "JOB-001",
            Description = "Foundation work",
            AssignedUserId = 1
        };
        
        var createdTicket = new JobTicket
        {
            JobTicketId = 1,
            JobNumber = "JOB-001",
            Description = "Foundation work"
        };
        
        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<JobTicket>()))
            .ReturnsAsync(createdTicket);
        
        // Act
        var result = _service.CreateJobTicket(request);
        
        // Assert
        Assert.AreEqual(1, result.JobTicketId);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<JobTicket>()), Times.Once);
    }
}
```

**STEP 4: GREEN - Implement Feature**
```csharp
// JobTicketService.cs - Minimal implementation to pass tests
public class JobTicketService : IJobTicketService
{
    private readonly IJobTicketRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<JobTicketService> _logger;
    
    public JobTicketService(
        IJobTicketRepository repository,
        IUserRepository userRepository,
        ILogger<JobTicketService> logger)
    {
        _repository = repository;
        _userRepository = userRepository;
        _logger = logger;
    }
    
    public async Task<CreateJobTicketResponse> CreateJobTicketAsync(
        CreateJobTicketRequest request)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(request.JobNumber))
            throw new ValidationException("Job number is required");
        
        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ValidationException("Description is required");
        
        if (request.Description.Trim().Length == 0)
            throw new ValidationException("Description cannot be whitespace only");
        
        // Verify user exists and is active
        var user = await _userRepository.GetUserByIdAsync(request.AssignedUserId);
        if (user == null)
            throw new NotFoundException($"User {request.AssignedUserId} not found");
        
        if (!user.IsActive)
            throw new ValidationException($"User {request.AssignedUserId} is inactive");
        
        // Check for duplicate job number
        var existing = await _repository.GetByJobNumberAsync(
            request.ProjectId, request.JobNumber);
        if (existing != null)
            throw new ValidationException(
                $"Job number {request.JobNumber} already exists in project");
        
        // Create ticket
        var ticket = new JobTicket
        {
            ProjectId = request.ProjectId,
            JobNumber = request.JobNumber.Trim(),
            Description = request.Description.Trim(),
            AssignedUserId = request.AssignedUserId,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = request.CurrentUserId,
            IsActive = true
        };
        
        // Save to database
        var created = await _repository.AddAsync(ticket);
        
        _logger.LogInformation(
            "Job ticket {TicketId} created in project {ProjectId}",
            created.JobTicketId, request.ProjectId);
        
        return new CreateJobTicketResponse
        {
            JobTicketId = created.JobTicketId,
            JobNumber = created.JobNumber,
            Message = "Job ticket created successfully"
        };
    }
}
```

**STEP 5: REFACTOR - Improve Code**
```csharp
// After refactoring: Extract validation logic
public class JobTicketService : IJobTicketService
{
    private readonly IJobTicketRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<JobTicketService> _logger;
    
    public async Task<CreateJobTicketResponse> CreateJobTicketAsync(
        CreateJobTicketRequest request)
    {
        // Extract validations to separate method
        await ValidateCreateJobTicketRequest(request);
        
        var ticket = MapToJobTicket(request);
        var created = await _repository.AddAsync(ticket);
        
        _logger.LogInformation(
            "Job ticket {TicketId} created in project {ProjectId}",
            created.JobTicketId, request.ProjectId);
        
        return new CreateJobTicketResponse { JobTicketId = created.JobTicketId };
    }
    
    private async Task ValidateCreateJobTicketRequest(CreateJobTicketRequest request)
    {
        ValidateRequiredFields(request);
        await ValidateUserExists(request.AssignedUserId);
        await ValidateNoDuplicateJobNumber(request.ProjectId, request.JobNumber);
    }
    
    private void ValidateRequiredFields(CreateJobTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.JobNumber))
            throw new ValidationException("Job number is required");
        
        if (string.IsNullOrWhiteSpace(request.Description?.Trim()))
            throw new ValidationException("Description is required");
    }
    
    private async Task ValidateUserExists(int userId)
    {
        var user = await _userRepository.GetUserByIdAsync(userId);
        
        if (user == null)
            throw new NotFoundException($"User {userId} not found");
        
        if (!user.IsActive)
            throw new ValidationException($"User {userId} is inactive");
    }
    
    private async Task ValidateNoDuplicateJobNumber(int projectId, string jobNumber)
    {
        var existing = await _repository.GetByJobNumberAsync(projectId, jobNumber);
        if (existing != null)
            throw new ValidationException(
                $"Job number {jobNumber} already exists in project");
    }
    
    private JobTicket MapToJobTicket(CreateJobTicketRequest request)
    {
        return new JobTicket
        {
            ProjectId = request.ProjectId,
            JobNumber = request.JobNumber.Trim(),
            Description = request.Description.Trim(),
            AssignedUserId = request.AssignedUserId,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = request.CurrentUserId,
            IsActive = true
        };
    }
}
```

### Success Criteria

- [ ] All tests passing (unit, integration, E2E)
- [ ] Code coverage ≥95% for feature code
- [ ] No test-specific code in production
- [ ] Security review passed
- [ ] Performance acceptable (no N+1 queries, <200ms response)
- [ ] Feature deployed to production
- [ ] User acceptance testing passed

---

## Workflow 6: Production Incident Investigation

**Duration:** 1-4 hours (depending on complexity) | **Risk:** Critical | **Impact:** Critical (system reliability)

### Objective

Systematically investigate and resolve production issues with minimal disruption and complete documentation.

### Business Impact

- Restores system functionality quickly
- Prevents data loss or corruption
- Identifies root cause to prevent recurrence
- Maintains customer trust and SLA compliance

### Skill Sequence

```
STEP 1: Incident Triage & Information Gathering
  Skill: debugging-expert
  Input: User report or system alert
  Activities:
    - Identify affected component/user/data
    - Gather symptoms and reproduction steps
    - Check system logs for errors
    - Check database for anomalies
    - Check external service status
    - Document timeline of issue
  Output: Incident summary with context
  Metrics: Time to gather info (<5 min for critical)

STEP 2: Hypothesize Root Causes
  Skill: debugging-expert + error-detective
  Input: Incident summary from Step 1
  Activities:
    - List probable causes (most likely first)
    - For each cause, identify how to test
    - Categorize by (application, database, external)
    - Consider recent deployments
    - Consider load/traffic patterns
  Output: Root cause hypotheses with test plan
  Metrics: Hypotheses generated, ranked by probability

STEP 3: Evidence Gathering (Parallel Investigation)
  Parallel Tasks (Test Each Hypothesis):
    - Application Logs Analysis
      Skill: debugging-expert
      Activities: Check application logs for errors
      
    - Database Investigation
      Skill: sql-server-optimizer
      Activities: Check slow queries, locks, deadlocks
      
    - External Service Status
      Skill: api-resilience-specialist
      Activities: Check external API health, rate limits
      
    - System Resources
      Skill: performance-engineer
      Activities: Check CPU, memory, disk, network
  Output: Evidence for each hypothesis
  Metrics: Evidence quality score

STEP 4: Root Cause Confirmation
  Skill: error-detective
  Input: Evidence from Step 3
  Activities:
    - Eliminate non-matching hypotheses
    - Confirm most likely root cause
    - Find first occurrence in logs
    - Identify trigger/pattern
  Output: Confirmed root cause
  Metrics: Confidence level (% certain)

STEP 5: Immediate Mitigation (If Applicable)
  Skill: devops-engineer + construction-domain-expert
  Input: Confirmed root cause
  Decision Point:
    - Is system unstable? YES → Immediate mitigation
    - Can issue wait for proper fix? NO → Mitigation needed
  Activities:
    - If data corruption: Restore from backup
    - If query slow: Add missing index
    - If service down: Restart service
    - If integration failing: Use fallback
    - Document mitigation applied
  Output: Stabilized system
  Metrics: Time to mitigation, system uptime restored

STEP 6: Root Cause Fix Development
  Skill: construction-domain-expert (domain logic) + appropriate specialist
  Input: Root cause from Step 4
  Activities:
    - Fix underlying issue
    - Write test to prevent recurrence
    - Review fix with team
    - Deploy to staging first
  Output: Tested fix ready for production
  Metrics: Fix ready for deployment

STEP 7: Production Deployment & Validation
  Skill: devops-engineer
  Input: Tested fix from Step 6
  Activities:
    - Deploy fix to production
    - Monitor metrics closely
    - Verify issue resolved
    - Check no side effects introduced
  Output: Issue resolved in production
  Metrics: Issue closed, metrics normal

STEP 8: Post-Incident Review & Documentation
  Skill: documentation-engineer
  Input: Incident investigation notes
  Activities:
    - Create incident summary document
    - Document root cause clearly
    - Document fix applied
    - Identify preventive measures
    - Update runbooks if applicable
    - Schedule follow-up improvements
  Output: Incident report + lessons learned
  Metrics: Documentation completeness
```

### Decision Points

**Decision 1: Immediate Action vs Investigation**
```
Question: Should we fix immediately or investigate first?

CRITICAL SYMPTOMS (Take immediate action):
  - Application cannot start
  - Database unavailable
  - User data loss/corruption
  - Security breach detected
  - Service completely down
  
  ACTIONS:
    1. Enable fallback/rollback
    2. Restore from backup if needed
    3. Notify stakeholders
    4. Investigate after stabilization

SEVERE SYMPTOMS (Investigate quickly, fix promptly):
  - 50%+ users affected
  - Important feature unavailable
  - Data inconsistency
  - Memory leak or resource leak
  
  ACTIONS:
    1. Investigate for 15-30 minutes
    2. If no root cause found, rollback
    3. Continue investigation in parallel

MODERATE SYMPTOMS (Investigate thoroughly):
  - Some users affected
  - Non-critical feature issue
  - Performance degradation
  - Third-party integration issue
  
  ACTIONS:
    1. Investigate fully
    2. Implement fix
    3. Deploy and verify

RECOMMENDATIONS:
  - Always have rollback plan ready
  - Don't investigate at the expense of availability
  - Fix it in production if it fixes issue immediately
```

**Decision 2: Rollback vs Forward Fix**
```
Question: Should we rollback deployment or forward-fix?

ROLLBACK IF:
  - Recent deployment introduced issue
  - Root cause is in new code
  - Issue started after deployment
  - Forward fix not immediately available
  
  PROCEDURE:
    1. Identify last known good version
    2. Backup current database
    3. Rollback application
    4. Verify issue resolved
    5. Investigate in non-production

FORWARD FIX IF:
  - Issue existed before last deployment
  - Fix is quick and low-risk
  - Rollback would lose recent data
  - Data has changed significantly
  
  PROCEDURE:
    1. Identify root cause
    2. Develop minimal fix
    3. Test thoroughly
    4. Deploy fix
    5. Verify resolution
```

### Concrete Example: Job Ticket Sync Failure Investigation

**Scenario:** Users report job tickets not syncing to QuickBooks, causing invoice delays.

**STEP 1: Incident Triage**
```markdown
## Incident Summary

**Issue:** Job tickets not syncing to QuickBooks
**Reported:** 2025-11-18 14:35 UTC
**Affected Users:** All users creating job tickets
**Severity:** High (revenue impact, customer complaints)

**Symptoms:**
- Job tickets created in SoloManager
- No corresponding entries in QuickBooks
- User receives "Sync successful" notification (false positive)
- Issue started today around 09:00 UTC

**Affected Component:** JobTicketQuickBooksService
**Recent Changes:** Deployed async conversion (Nov 18, 09:00)

**Timeline:**
- 08:55: Last successful sync confirmed
- 09:00: Deployment of async changes
- 09:15: First user reports job ticket not in QuickBooks
- 14:35: Issue reported to support
```

**STEP 2: Hypothesize Root Causes**
```markdown
## Root Cause Hypotheses

Ranked by probability:

1. **ASYNC CONVERSION BUG (95% likely)** ← Most likely
   - Recent async conversion may have broken sync logic
   - ConfigureAwait(false) might be losing context
   - Fire-and-forget task not awaited
   Test: Check application logs for exceptions

2. **QUICKBOOKS API RATE LIMIT (70% likely)**
   - Load spike or API quota exceeded
   - QuickBooks returns 429 Too Many Requests
   - Retry logic not working
   Test: Check QuickBooks API response logs

3. **DATABASE TRANSACTION ISSUE (50% likely)**
   - Data not committed to database
   - Sync trying to read uncommitted data
   - Transaction isolation issue
   Test: Query database for pending job tickets

4. **QUICKBOOKS AUTHENTICATION (40% likely)**
   - Token expired or revoked
   - OAuth refresh failing
   - Credentials invalid
   Test: Check QuickBooks authentication logs

5. **HANGFIRE JOB QUEUE (30% likely)**
   - Sync jobs not being processed
   - Hangfire database issue
   - Background job failure
   Test: Check Scheduler.Job table for failed jobs
```

**STEP 3: Evidence Gathering**
```csharp
// Evidence 1: Application Logs
[2025-11-18 09:02:15] ERROR in JobTicketQuickBooksService.SyncToQuickBooksAsync
Exception: Object reference not set to instance of an object
StackTrace:
  at Rogue.API.Services.JobTicketQuickBooksService.SyncToQuickBooksAsync(JobTicket ticket)
  at Rogue.API.Controllers.JobTicketController.CreateJobTicketAsync(CreateJobTicketRequest request)

// Analysis: NullReferenceException after async conversion
// Likely: Service property/field is null due to async initialization issue

// Evidence 2: Database Query
SELECT COUNT(*) FROM JobTickets WHERE SyncStatus = 'Pending' AND CreatedDate > '2025-11-18 09:00'
Result: 847 pending tickets ← BIG RED FLAG

SELECT COUNT(*) FROM JobTickets WHERE SyncStatus = 'Synced' AND CreatedDate > '2025-11-18 09:00'
Result: 0 synced tickets after deployment ← 100% failure

// Evidence 3: Hangfire Jobs Table
SELECT Status, COUNT(*) FROM Scheduler.Job WHERE CreatedAt > '2025-11-18 09:00' GROUP BY Status
Result: 847 jobs in 'Failed' state

// Evidence 4: QuickBooks Integration Logs
No requests received after 09:00 UTC ← Sync not even calling QuickBooks

// CONCLUSION: Issue is in JobTicketQuickBooksService, not QuickBooks
```

**STEP 4: Root Cause Confirmation**
```csharp
// Root Cause Analysis
// 
// ISSUE FOUND: In async conversion, Hangfire job was modified:
//
// BEFORE (working):
// [JobName("sync-job-tickets")]
// public void SyncJobTickets() // Synchronous
// {
//     var tickets = _db.JobTickets.Where(t => t.SyncStatus == "Pending").ToList();
//     foreach (var ticket in tickets)
//     {
//         SyncToQuickBooks(ticket); // Direct call
//     }
// }
//
// AFTER (broken):
// [JobName("sync-job-tickets")]
// public async Task SyncJobTickets() // Changed to async
// {
//     var tickets = await _db.JobTickets.Where(t => t.SyncStatus == "Pending")
//         .ToListAsync();
//     foreach (var ticket in tickets)
//     {
//         SyncToQuickBooksAsync(ticket); // FORGOT TO AWAIT!
//         // ^^^^^ Fire-and-forget - task never awaited
//         // Method returns immediately while task still running
//         // Hangfire thinks job completed (success)
//         // Task fails silently
//     }
// }
//
// ROOT CAUSE: Missing `await` keyword in Hangfire job method
// FIX: Add await
```

**STEP 5: Immediate Mitigation**
```csharp
// Quick Fix (Deploy Immediately)
// File: Rogue.API/Services/SyncJobsService.cs

[JobName("sync-job-tickets")]
public async Task SyncJobTickets() // Now properly async
{
    _logger.LogInformation("Starting job ticket sync");
    
    var tickets = await _db.JobTickets
        .Where(t => t.SyncStatus == "Pending")
        .ToListAsync();
    
    if (tickets.Count == 0)
    {
        _logger.LogInformation("No pending tickets to sync");
        return;
    }
    
    foreach (var ticket in tickets)
    {
        try
        {
            // FIX: Added await
            var success = await SyncToQuickBooksAsync(ticket);
            
            if (success)
            {
                ticket.SyncStatus = "Synced";
                ticket.SyncedDate = DateTime.UtcNow;
            }
            else
            {
                ticket.SyncStatus = "Failed";
                ticket.SyncAttempts++;
            }
            
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sync ticket {TicketId}", ticket.JobTicketId);
            ticket.SyncStatus = "Error";
            ticket.SyncAttempts++;
            await _db.SaveChangesAsync();
        }
    }
}
```

**STEP 6: Verification & Monitoring**
```markdown
## Post-Fix Verification

**Actions Taken:**
1. Identified missing `await` keyword in Hangfire job
2. Deployed fix to production at 15:10 UTC
3. Manually triggered sync job to verify

**Verification Results:**
✅ Hangfire job status: 847 jobs now in 'Succeeded' state
✅ Database check: SyncStatus now 'Synced' for all 847 tickets
✅ QuickBooks API: Confirmed all 847 job tickets received
✅ User reports: No new complaints after fix deployed

**Metrics:**
- Time to identify root cause: 35 minutes
- Time to deploy fix: 10 minutes
- Time to full recovery: 45 minutes
- Data impact: No data lost, all 847 tickets synced correctly
- User impact: ~2 hours, ~150 users affected
```

**STEP 7: Post-Incident Review**
```markdown
## Incident Report & Lessons Learned

**Incident:** Job Ticket QuickBooks Sync Failure
**Duration:** ~2 hours (09:00 - 11:00 UTC)
**Root Cause:** Missing `await` in async Hangfire job method
**Severity:** High (revenue impact)

### What Went Wrong

1. **Async Conversion Error**: During .NET 6 async migration, developer converted method to async but forgot to await async calls
2. **Insufficient Testing**: Hangfire jobs not tested with async methods
3. **Code Review Gap**: Async conversion code reviewed but reviewer missed fire-and-forget task

### How to Prevent

1. **Automated Testing**: Add test for Hangfire jobs with async methods
   - Verify job actually executes async work
   - Verify job completes successfully
   - Verify dependent data updated

2. **Code Review Checklist**: Add async-specific checks
   - [ ] All `async` methods have `await` calls
   - [ ] No fire-and-forget tasks in critical paths
   - [ ] Hangfire jobs properly await async work
   - [ ] ConfigureAwait usage correct for context

3. **Async Conversion Linting**: Use static analysis
   - ESLint rule: "no-floating-promises"
   - StyleCop rule: "AwaitWarning"
   - Pre-commit hook to catch missing awaits

### Follow-up Actions

- [ ] Add Hangfire job async test cases (Priority: HIGH)
- [ ] Update async conversion code review checklist (Priority: MEDIUM)
- [ ] Review all other Hangfire jobs for similar issues (Priority: HIGH)
- [ ] Schedule async best practices review for team (Priority: MEDIUM)

**Assigned To:** Development Lead | **Due:** 2025-11-20
```

### Success Criteria

- [ ] Root cause identified and documented
- [ ] Issue resolved with minimal downtime
- [ ] Fix tested and verified in production
- [ ] Post-incident review completed
- [ ] Preventive measures implemented
- [ ] Team educated on prevention

---

## Decision Trees

### Async Conversion Decision Tree

```
START: Need to convert method to async

├─ Is method called from Hangfire job?
│  ├─ YES: Change Hangfire job signature to async Task
│  │        Change all calls to await
│  │        Return immediately when done
│  │
│  └─ NO: Continue to next question
│
├─ Does method make I/O calls?
│  ├─ NO: Don't make it async (no benefit)
│  │
│  └─ YES: Continue to next question
│
├─ Does method call database?
│  ├─ YES: Use ToListAsync(), FirstOrDefaultAsync(), etc.
│  │        Add ConfigureAwait(false)
│  │        Chain with await
│  │
│  └─ NO: Continue to next question
│
├─ Does method call HTTP service?
│  ├─ YES: Use HttpClient with async method
│  │        Add timeout policy (10s typical)
│  │        Add ConfigureAwait(false)
│  │        Chain with await
│  │
│  └─ NO: Check for other I/O
│
└─ Add async to method signature
   Change all I/O calls to async versions
   Add await to all I/O calls
   Add ConfigureAwait(false) in library code
   Don't add in UI/view code (needs context)
```

### Performance Optimization Decision Tree

```
START: Query is slow (>1s)

├─ How many rows returned?
│  ├─ >1000 rows: Implement pagination
│  │  └─ Page size: 25-50 rows
│  │     Add skip/take
│  │     Return total count
│  │
│  └─ <1000 rows: Continue to next question
│
├─ Does query load related entities?
│  ├─ YES: Check for N+1 pattern
│  │  ├─ Loop loading related data?
│  │  │  └─ YES: Add Include() or use projection
│  │  │
│  │  └─ NO: Continue to next question
│  │
│  └─ NO: Continue to next question
│
├─ Does query filter on non-indexed column?
│  ├─ YES: Check for missing index
│  │  ├─ Foreign key column?
│  │  │  └─ YES: Add index (likely improves other queries too)
│  │  │
│  │  ├─ Frequently filtered?
│  │  │  └─ YES: Add index
│  │  │
│  │  └─ NO: Consider projection instead
│  │
│  └─ NO: Continue to next question
│
├─ Does query select all columns?
│  ├─ YES: Use projection to select needed columns only
│  │  └─ Can reduce query time by 50%+ if columns are large
│  │
│  └─ NO: Continue to next question
│
├─ Does query use AsEnumerable()?
│  ├─ YES: Move to after database (add ToListAsync() before it)
│  │  └─ Avoids LINQ-to-Objects on server
│  │
│  └─ NO: Check execution plan
│
└─ If still slow after above:
   1. Enable query profiling
   2. Analyze execution plan
   3. Check for table scans
   4. Consider materialized view (last resort)
```

### Resilience Pattern Decision Tree

```
START: Adding resilience to external API call

├─ Is this service critical?
│  ├─ YES: Implement circuit breaker + retry
│  │  └─ Prevent cascading failures
│  │
│  └─ NO: Implement simple retry only
│
├─ How should failures be handled?
│  ├─ Critical (invoice sync):
│  │  └─ Queue for retry (Hangfire job)
│  │     Alert administrator
│  │     Fallback: Use cached/stale data
│  │
│  ├─ Important (status sync):
│  │  └─ Retry 2-3 times
│  │     Log warning
│  │     Continue without data
│  │
│  └─ Optional (nice-to-have):
│     └─ Retry 1 time
│        Log info
│        Continue without data
│
├─ How many retries?
│  ├─ Transient failures (timeout, 503): 3-5 retries
│  │
│  ├─ Permanent failures (404, 400): 0 retries
│  │
│  └─ Unknown: Start with 2, adjust based on metrics
│
├─ What timeout value?
│  ├─ Critical path: 5-10 seconds
│  │
│  ├─ Background job: 30-60 seconds
│  │
│  └─ Report/bulk: 5-10 minutes
│
└─ Configure policies:
   1. Timeout policy (fail fast)
   2. Retry policy (transient recovery)
   3. Circuit breaker (prevent hammering)
   4. Fallback strategy (graceful degradation)
```

---

## Metrics & Success Criteria

### Workflow Success Metrics

| Workflow | Key Metric | Target | How to Measure |
|----------|-----------|--------|-----------------|
| **Async Migration** | Thread pool utilization | < 50% | Perfmon counters |
| | Throughput improvement | > 200% | Load test comparison |
| | No deadlocks | 0 incidents | Production monitoring |
|  |  |  |  |
| **Performance Optimization** | Query time improvement | > 50% | APM (Application Insights) |
| | Database CPU reduction | > 30% | SQL Server DMVs |
| | N+1 queries eliminated | 100% | Code review + tests |
|  |  |  |  |
| **Resilient API Integration** | Service availability | > 99.5% | Monitoring dashboard |
| | Successful recovery rate | > 95% | Retry metrics |
| | Cascade failure prevention | 0 incidents | Root cause analysis |
|  |  |  |  |
| **Complex Data Migration** | Data integrity | 100% | Row count + checksum |
| | Business rule compliance | 100% | Validation queries |
| | Zero data loss | 0 records lost | Audit trail |
|  |  |  |  |
| **TDD Feature Implementation** | Test coverage | >= 95% | Code coverage tools |
| | Bug-free on release | >= 99% | Production incidents |
| | Maintainability | TBD | Code complexity analysis |
|  |  |  |  |
| **Production Incident Investigation** | MTTR (Mean Time To Resolve) | < 2 hours | Incident log |
| | Root cause identified | 100% | Post-incident review |
| | Recurrence prevention | 0% | Follow-up improvements |

### Skill Mastery Levels

**Level 1 (Novice):** Can follow workflow with guidance, needs review
**Level 2 (Intermediate):** Can execute workflow independently, needs approval for deployment
**Level 3 (Expert):** Can execute workflow and mentor others, can approve deployments
**Level 4 (Master):** Can design new workflows, set standards for team

### Team Readiness Checklist

Before executing workflows, team should have:

- [ ] **Async Conversion**: Understood .NET async patterns, practiced with non-critical code
- [ ] **Performance Optimization**: Profiling tools installed, SQL execution plan analysis skills
- [ ] **Resilient Integration**: Polly library familiar, tested resilience patterns
- [ ] **Data Migration**: Backup/restore procedures tested, rollback plans documented
- [ ] **TDD Development**: Testing frameworks configured, mock/stub libraries available
- [ ] **Incident Response**: On-call procedures established, communication channels ready

---

## Conclusion

These workflows provide structured approaches to common SoloManager development scenarios. Each workflow combines multiple skills in a carefully sequenced manner to achieve optimal results with minimal risk.

**Key Takeaways:**

1. **Sequence Matters**: Some steps must happen in order (e.g., test before implementation)
2. **Decision Gates**: Critical decision points prevent errors and rework
3. **Parallel Execution**: Independent tasks speed up workflows
4. **Verification Always**: Each step includes validation before proceeding
5. **Documentation**: Complete documentation enables knowledge transfer and reproducibility

**Next Steps:**

1. Review workflows relevant to your current project
2. Familiarize yourself with decision points
3. Use quick reference cards for specific details
4. Practice workflows on non-critical systems first
5. Document lessons learned and improvements

For detailed quick reference cards, see `.claude/skills/quick-reference/` directory.

---

**File Location:** `.claude/skills/SKILL_WORKFLOWS.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Maintained By:** Stephen Baltazar (Claude Code AI)  
**Character Count:** ~10,800 words
