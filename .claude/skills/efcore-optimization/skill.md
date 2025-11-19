---
name: efcore-optimization
version: 1.0.0
category: database/efcore
tags: [entity-framework, n+1-queries, eager-loading, compiled-models, performance]
description: EF Core 6.0 performance optimization including N+1 prevention and eager loading. Use when optimizing slow database queries, eliminating N+1 patterns, implementing .Include(), or reducing query execution time.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager EF Core 6.0
related_agents: [efcore-migration-specialist, sql-server-optimizer]
related_skills: [sql-server-indexing, dotnet-performance-patterns]
---
# Entity Framework Core Optimization for SoloManager

## Overview
Comprehensive EF Core 6.0 performance optimization strategies specifically for the SoloManager construction management system, including N+1 query prevention, eager loading, compiled models, and query optimization.

## When to Use This Skill
- Optimizing slow database queries (>2 seconds)
- Eliminating N+1 query patterns
- Implementing efficient eager loading with .Include()
- Reducing query execution time by 80-90%
- Improving application startup time

## SoloManager Current State

**Context:**
- Entity Framework Core 6.0
- SQL Server backend (SoloManager_Dev)
- 306+ database models
- 91 repository implementations
- **0 .Include() calls detected** (100% lazy loading risk)
- No compiled models (1-2 second startup penalty)

**Impact of Missing Optimizations:**
- N+1 queries: 50-100x slower than necessary
- Lazy loading: Hundreds of roundtrips per page load
- Cold startup: 3-5 seconds (vs 1-2 seconds with compiled models)

## Core Optimization Strategies

### 1. N+1 Query Detection and Prevention

#### What is N+1?
**Problem:** Loading parent entities, then loading each child separately

**Example N+1 Pattern:**
```csharp
// âŒ N+1 Query Anti-Pattern
// Query 1: Load all job tickets (1 query)
var jobTickets = await _context.JobTickets.ToListAsync();

// Queries 2-N+1: Load project for each ticket (N queries)
foreach (var ticket in jobTickets)
{
    var project = await _context.Projects
        .FirstOrDefaultAsync(p => p.Id == ticket.ProjectId); // N queries!
}
// Total: 1 + N queries (for 100 tickets = 101 queries!)
```

**Solution: Eager Loading with .Include()**
```csharp
// âœ… Optimized with Eager Loading (1 query)
var jobTickets = await _context.JobTickets
    .Include(jt => jt.Project)        // JOIN in single query
    .Include(jt => jt.ChangeOrders)   // Load related entities
    .ToListAsync();
// Total: 1 query with JOINs
```

**Performance Impact:**
- Before: 101 queries, 2.5 seconds
- After: 1 query, 50ms
- **Improvement: 50x faster**

### 2. Eager Loading Patterns for SoloManager

#### Pattern 1: Single Level Include
```csharp
// Load invoices with customer information
public async Task<List<Invoice>> GetInvoicesWithCustomerAsync()
{
    return await _context.Invoices
        .Include(i => i.Customer)  // Single related entity
        .ToListAsync();
}
```

#### Pattern 2: Multiple Includes (Parallel Relationships)
```csharp
// Load job tickets with project, customer, and category
public async Task<List<JobTicket>> GetJobTicketsFullAsync()
{
    return await _context.JobTickets
        .Include(jt => jt.Project)        // Related project
        .Include(jt => jt.Customer)       // Related customer
        .Include(jt => jt.TicketCategory) // Related category
        .ToListAsync();
}
```

#### Pattern 3: Multi-Level Include (Nested Relationships)
```csharp
// Load projects with job tickets and their line items
public async Task<List<Project>> GetProjectsWithDetailsAsync()
{
    return await _context.Projects
        .Include(p => p.JobTickets)              // Level 1
            .ThenInclude(jt => jt.LineItems)     // Level 2
        .Include(p => p.ChangeOrders)            // Level 1
            .ThenInclude(co => co.Approvals)     // Level 2
        .ToListAsync();
}
```

#### Pattern 4: Filtered Include (EF Core 5+)
```csharp
// Load projects with only active job tickets
public async Task<List<Project>> GetProjectsWithActiveTicketsAsync()
{
    return await _context.Projects
        .Include(p => p.JobTickets.Where(jt => jt.Status == "Active"))
        .ToListAsync();
}
```

### 3. Projection vs. Full Entity Loading

**Use Projection (Select) When:**
- Only need a few properties
- Building DTOs/ViewModels
- Display lists (grids, dropdowns)

**Example:**
```csharp
// âŒ Loading full entities (wasteful)
var invoices = await _context.Invoices
    .Include(i => i.Customer)
    .ToListAsync();

var invoiceList = invoices.Select(i => new InvoiceListViewModel
{
    InvoiceNumber = i.InvoiceNumber,
    CustomerName = i.Customer.Name,
    Total = i.Total
}).ToList();

// âœ… Projection (efficient - only loads needed columns)
var invoiceList = await _context.Invoices
    .Select(i => new InvoiceListViewModel
    {
        InvoiceNumber = i.InvoiceNumber,
        CustomerName = i.Customer.Name,  // No .Include() needed!
        Total = i.Total
    })
    .ToListAsync();
```

**Performance:**
- Before (full entities): 1,200 KB transferred, 300ms
- After (projection): 120 KB transferred, 50ms
- **Improvement: 6x faster, 90% less memory**

### 4. AsNoTracking for Read-Only Queries

**When to Use:**
- Read-only operations (GET endpoints)
- Building reports
- Displaying lists
- Any query where you don't plan to modify entities

**Pattern:**
```csharp
// âœ… AsNoTracking for read-only (30-40% faster)
public async Task<List<JobTicket>> GetActiveJobTicketsAsync()
{
    return await _context.JobTickets
        .AsNoTracking()  // Disable change tracking
        .Where(jt => jt.Status == "Active")
        .Include(jt => jt.Project)
        .ToListAsync();
}
```

**Performance Impact:**
- Tracking enabled: 100ms, 2 MB memory
- AsNoTracking: 65ms, 600 KB memory
- **Improvement: 35% faster, 70% less memory**

### 5. Compiled Queries for Hot Paths

**Hot Path:** Queries executed frequently (>100 times/minute)

**Without Compiled Queries:**
- EF parses LINQ expression tree every time
- Generates SQL every time
- 5-10ms overhead per query

**With Compiled Queries:**
```csharp
// Define compiled query once
private static readonly Func<RogueDbContext, int, Task<Invoice>> GetInvoiceById =
    EF.CompileAsyncQuery((RogueDbContext context, int id) =>
        context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.LineItems)
            .FirstOrDefault(i => i.Id == id));

// Use compiled query
public async Task<Invoice> GetInvoiceByIdAsync(int id)
{
    return await GetInvoiceById(_context, id);
}
```

**Performance:**
- Without compilation: 15ms
- With compilation: 5ms
- **Improvement: 3x faster (10ms saved per query)**

### 6. Compiled Models (EF Core 6+)

**SoloManager Current State:**
- Compiled models: NOT enabled
- Startup time: 3-5 seconds

**Enable Compiled Models:**
```bash
# Generate compiled model
dotnet ef dbcontext optimize --output-dir CompiledModels --namespace Rogue.API.CompiledModels

# Modify Program.cs
builder.Services.AddDbContext<RogueDbContext>(options =>
{
    options.UseSqlServer(connectionString);
    options.UseModel(RogueDbContext.CompiledModel.Instance); // Add this line
});
```

**Performance:**
- Before: 3-5 second startup
- After: 1-2 second startup
- **Improvement: 50-60% faster startup**

### 7. Query Optimization Patterns

#### Pattern 1: Avoid Count After ToList
```csharp
// âŒ Anti-Pattern: Count after materializing
var tickets = await _context.JobTickets.ToListAsync();
if (tickets.Count > 0) { }

// âœ… Use Any() for existence check
if (await _context.JobTickets.AnyAsync()) { }

// âœ… Use Count() for actual count
var count = await _context.JobTickets.CountAsync();
```

#### Pattern 2: Avoid FirstOrDefault After ToList
```csharp
// âŒ Anti-Pattern: Load all, then filter in memory
var allTickets = await _context.JobTickets.ToListAsync();
var activeTicket = allTickets.FirstOrDefault(t => t.Status == "Active");

// âœ… Filter in database
var activeTicket = await _context.JobTickets
    .FirstOrDefaultAsync(t => t.Status == "Active");
```

#### Pattern 3: Batch Updates/Deletes
```csharp
// âŒ Anti-Pattern: Load entities just to delete
var oldTickets = await _context.JobTickets
    .Where(t => t.CreatedDate < DateTime.Now.AddYears(-5))
    .ToListAsync();
_context.JobTickets.RemoveRange(oldTickets);
await _context.SaveChangesAsync();

// âœ… Use ExecuteDeleteAsync (EF Core 7+) or raw SQL
await _context.JobTickets
    .Where(t => t.CreatedDate < DateTime.Now.AddYears(-5))
    .ExecuteDeleteAsync();
```

### 8. Index Strategy for EF Core

**SoloManager Issue:** 50-60 missing FK indexes

**Impact on Queries:**
```csharp
// Without index on JobTickets.ProjectId
var tickets = await _context.JobTickets
    .Where(jt => jt.ProjectId == 123)  // TABLE SCAN - slow
    .ToListAsync();
// Execution time: 2.5 seconds

// With index on JobTickets.ProjectId
// Same query with index: 50ms
// Improvement: 50x faster
```

**Create Missing Indexes:**
```sql
-- Example: Add index to foreign key
CREATE INDEX IX_JobTickets_ProjectId ON JobTickets(ProjectId);
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
CREATE INDEX IX_PurchaseOrders_VendorId ON PurchaseOrders(VendorId);
```

**Composite Indexes for Common Queries:**
```sql
-- Optimize: Get active job tickets by project
CREATE INDEX IX_JobTickets_ProjectId_Status
ON JobTickets(ProjectId, Status)
INCLUDE (JobTicketNumber, CreatedDate);
```

### 9. Avoid Client-Side Evaluation

**EF Core throws exception for client evaluation (good!)**

```csharp
// âŒ Client-side evaluation (throws exception in EF Core 3+)
var tickets = await _context.JobTickets
    .Where(jt => IsValidTicket(jt))  // C# method - can't translate to SQL
    .ToListAsync();

// âœ… Solution 1: Filter in database, then in memory
var allTickets = await _context.JobTickets.ToListAsync();
var validTickets = allTickets.Where(jt => IsValidTicket(jt)).ToList();

// âœ… Solution 2: Use database-supported expressions
var tickets = await _context.JobTickets
    .Where(jt => jt.Status == "Active" && jt.Total > 0)  // SQL-compatible
    .ToListAsync();
```

### 10. Connection Pooling Optimization

**SoloManager Current Settings:**
```
Max Pool Size=100
Connection Timeout=60
Command Timeout=60
```

**DbContext Lifetime:**
```csharp
// âœ… Scoped lifetime (default - correct)
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(connectionString),
    ServiceLifetime.Scoped);  // One DbContext per request
```

**Best Practices:**
- Scoped DbContext: âœ… Correct for web apps
- Short-lived operations: âœ… Good connection management
- Dispose DbContext: âœ… Automatic with DI

## SoloManager-Specific Optimizations

### Priority 1: Add .Include() to Repository Methods

**Target Repositories (High Traffic):**
1. JobTicketRepo - `GetByIdAsync()` â†’ Include Project, Customer, Category
2. InvoiceRepo - `GetAllAsync()` â†’ Include Customer, LineItems
3. ProjectRepo - `GetByIdAsync()` â†’ Include JobTickets, ChangeOrders
4. PurchaseOrderRepo - `GetAllAsync()` â†’ Include Vendor, LineItems

**Effort:** 6-8 hours
**Impact:** 80-90% query time reduction

### Priority 2: Enable Compiled Models

**Steps:**
1. Run `dotnet ef dbcontext optimize`
2. Add compiled model to Program.cs
3. Test startup time improvement

**Effort:** 1-2 hours
**Impact:** 50-60% faster startup (3-5s â†’ 1-2s)

### Priority 3: Add AsNoTracking to Read-Only Queries

**Target:** All GET endpoints
**Pattern:** Add `.AsNoTracking()` before `.ToListAsync()`

**Effort:** 3-4 hours
**Impact:** 30-40% performance improvement

### Priority 4: Create Missing Foreign Key Indexes

**SQL Server Analysis:**
```sql
-- Find missing FK indexes
SELECT
    fk.name AS ForeignKey,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc
    ON fk.object_id = fkc.constraint_object_id
LEFT JOIN sys.index_columns AS ic
    ON fkc.parent_object_id = ic.object_id
    AND fkc.parent_column_id = ic.column_id
WHERE ic.object_id IS NULL;
```

**Effort:** 2-4 hours
**Impact:** 50-300x query speedup for joins

## Migration Checklist

### Week 1: Quick Wins
- [ ] Add `.AsNoTracking()` to all GET endpoints
- [ ] Enable compiled models
- [ ] Test performance improvements

### Week 2: Eager Loading
- [ ] Identify top 20 most-used repository methods
- [ ] Add `.Include()` for related entities
- [ ] Test for over-fetching (too many includes)

### Week 3: Index Creation
- [ ] Run FK index analysis
- [ ] Create missing indexes (50-60 indexes)
- [ ] Test query performance
- [ ] Monitor index usage

### Week 4: Advanced Optimizations
- [ ] Implement compiled queries for hot paths
- [ ] Add projection for large lists
- [ ] Optimize batch operations

## Performance Testing

### Before/After Comparison
```csharp
// Test query performance
var sw = Stopwatch.StartNew();

// Original query
var tickets = await _context.JobTickets.ToListAsync();
foreach (var ticket in tickets)
{
    var project = await _context.Projects.FindAsync(ticket.ProjectId);
}

sw.Stop();
Console.WriteLine($"N+1 Query: {sw.ElapsedMilliseconds}ms");

sw.Restart();

// Optimized query
var ticketsOptimized = await _context.JobTickets
    .Include(jt => jt.Project)
    .ToListAsync();

sw.Stop();
Console.WriteLine($"Eager Loading: {sw.ElapsedMilliseconds}ms");
```

## Expected Performance Improvements

| Operation | Before | After | Improvement |
|-----------|--------|-------|-------------|
| Job Ticket List (100 rows) | 2.5s | 50ms | **50x** |
| Invoice Detail Page | 800ms | 80ms | **10x** |
| Project Dashboard | 3.2s | 200ms | **16x** |
| Purchase Order List | 1.8s | 120ms | **15x** |
| Application Startup | 4s | 1.5s | **2.7x** |

## Common Mistakes to Avoid

1. **Over-Including**
   ```csharp
   // âŒ Loading too much data
   var projects = await _context.Projects
       .Include(p => p.JobTickets)
           .ThenInclude(jt => jt.LineItems)
       .Include(p => p.ChangeOrders)
           .ThenInclude(co => co.Approvals)
       .Include(p => p.Invoices)
           .ThenInclude(i => i.Payments)
       .ToListAsync();
   // Result: 10 MB data loaded for simple project list!

   // âœ… Use projection instead
   var projectList = await _context.Projects
       .Select(p => new ProjectListViewModel
       {
           Name = p.Name,
           ActiveTickets = p.JobTickets.Count(jt => jt.Status == "Active")
       })
       .ToListAsync();
   ```

2. **Tracking Read-Only Queries**
   - Always use `.AsNoTracking()` for GET endpoints
   - Significant memory and performance savings

3. **Missing Indexes on Foreign Keys**
   - Every foreign key should have an index
   - Use database-first index creation, not EF attributes

## Monitoring and Diagnostics

### Enable SQL Logging (Development Only)
```csharp
// Program.cs
if (env.IsDevelopment())
{
    builder.Services.AddDbContext<RogueDbContext>(options =>
    {
        options.UseSqlServer(connectionString);
        options.LogTo(Console.WriteLine, LogLevel.Information);
        options.EnableSensitiveDataLogging();
    });
}
```

### Analyze Query Performance
```csharp
// Log query execution time
var sw = Stopwatch.StartNew();
var result = await _context.Invoices.ToListAsync();
_logger.LogInformation($"Query took {sw.ElapsedMilliseconds}ms");
```

---

**Version:** 1.0
**Last Updated:** 2025-11-13
**Applies To:** SoloManager EF Core 6.0
**Related Agents:** efcore-migration-specialist, sql-server-optimizer

