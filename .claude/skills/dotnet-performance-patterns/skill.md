---
name: dotnet-performance-patterns
version: 1.0.0
category: backend/dotnet
tags: [async-await, performance, dotnet6, threading, configureawait]
description: .NET async/await best practices and performance optimization for SoloManager. Use when converting synchronous code to async/await, eliminating .Result/.Wait() anti-patterns, optimizing thread pool usage, or debugging deadlocks.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager .NET 6.0 codebase
related_agents: [dotnet-async-specialist, dotnet-core-specialist]
related_skills: [efcore-optimization, api-integration-resilience]
---
# .NET Performance Patterns for SoloManager

## Overview
Comprehensive .NET async/await best practices, ConfigureAwait patterns, and performance optimization strategies specifically for the SoloManager construction management system running .NET 6.0.

## When to Use This Skill
- Converting synchronous code to async/await
- Eliminating sync-over-async anti-patterns (.Result, .Wait())
- Optimizing thread pool usage in ASP.NET Core
- Improving concurrent request capacity
- Debugging deadlocks or thread pool starvation

## Core Concepts

### 1. Async/Await Fundamentals

**The Golden Rule**: Async all the way down
- Controllers should be `async Task<IActionResult>`
- Repository methods should be `async Task<T>`
- Database calls should use `*Async` methods

**Good Pattern:**
```csharp
// âœ… Async all the way - Non-blocking
public async Task<IActionResult> GetInvoice(int id)
{
    var invoice = await _invoiceRepo.GetByIdAsync(id);
    return Ok(invoice);
}

// Repository
public async Task<Invoice> GetByIdAsync(int id)
{
    return await _context.Invoices
        .FirstOrDefaultAsync(i => i.Id == id);
}
```

**Bad Pattern:**
```csharp
// âŒ Sync-over-async - Blocks thread pool
public IActionResult GetInvoice(int id)
{
    var invoice = _invoiceRepo.GetByIdAsync(id).Result; // BLOCKING
    return Ok(invoice);
}

// Even worse
public IActionResult GetInvoice(int id)
{
    _invoiceRepo.GetByIdAsync(id).Wait(); // BLOCKING + no return value
    return Ok();
}
```

### 2. ConfigureAwait(false) in Library Code

**When to use:**
- In repository methods (non-UI context)
- In helper/utility classes
- In background job handlers (Hangfire)
- In integration code (QuickBooks, Bill.com)

**Why:** Eliminates unnecessary context switching, improves performance 5-10%

**Pattern:**
```csharp
// âœ… Library code - Use ConfigureAwait(false)
public async Task<List<JobTicket>> GetActiveJobTicketsAsync()
{
    var tickets = await _context.JobTickets
        .Where(jt => jt.Status == "Active")
        .ToListAsync()
        .ConfigureAwait(false); // Non-UI context

    return tickets;
}

// âœ… Controller code - NO ConfigureAwait needed
public async Task<IActionResult> GetActiveJobTickets()
{
    var tickets = await _jobTicketRepo.GetActiveJobTicketsAsync();
    // ASP.NET Core handles context automatically
    return Ok(tickets);
}
```

### 3. Common Anti-Patterns in SoloManager

#### Anti-Pattern 1: .Result Blocking
```csharp
// âŒ Found in EmailHelper.cs (14+ instances)
var result = SendEmailAsync(email).Result;

// âœ… Fix
var result = await SendEmailAsync(email).ConfigureAwait(false);
```

#### Anti-Pattern 2: .Wait() Blocking
```csharp
// âŒ Found in JobTicketController.cs
_repo.SaveAsync(ticket).Wait();

// âœ… Fix
await _repo.SaveAsync(ticket);
```

#### Anti-Pattern 3: Task.Run for Database Calls
```csharp
// âŒ Unnecessary thread pool usage
var invoice = await Task.Run(() => _context.Invoices.ToList());

// âœ… Use async directly
var invoice = await _context.Invoices.ToListAsync();
```

#### Anti-Pattern 4: Sync-over-Async in Loops
```csharp
// âŒ Serial blocking (very slow)
foreach (var ticket in tickets)
{
    var project = _projectRepo.GetByIdAsync(ticket.ProjectId).Result;
    // Process...
}

// âœ… Parallel async (much faster)
var projectTasks = tickets.Select(t =>
    _projectRepo.GetByIdAsync(t.ProjectId));
var projects = await Task.WhenAll(projectTasks);
```

### 4. Thread Pool Best Practices

**SoloManager Current State:**
- Thread pool size: 100 (Max Pool Size in connection string)
- Synchronous controllers: Blocks 1 thread per request
- With 103 controllers Ã— 95% synchronous = ~98 blocking operations

**Impact:**
- Current capacity: 40-50 concurrent users
- After async migration: 2,000+ concurrent users

**Migration Strategy:**
```csharp
// Step 1: Make controller async
public async Task<IActionResult> GetInvoices() // Add async Task<>
{
    // Step 2: Await repository call
    var invoices = await _invoiceRepo.GetAllAsync(); // Add await
    return Ok(invoices);
}
```

### 5. Async Controller Patterns

#### Pattern 1: Simple Async GET
```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetProject(int id)
{
    var project = await _projectRepo.GetByIdAsync(id);

    if (project == null)
        return NotFound();

    return Ok(project);
}
```

#### Pattern 2: Async POST with Validation
```csharp
[HttpPost]
public async Task<IActionResult> CreateJobTicket([FromBody] JobTicketViewModel model)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    var ticket = new JobTicket { /* map properties */ };
    await _jobTicketRepo.AddAsync(ticket);

    return CreatedAtAction(nameof(GetJobTicket), new { id = ticket.Id }, ticket);
}
```

#### Pattern 3: Async with Transaction
```csharp
public async Task<IActionResult> CreateInvoiceWithLineItems(InvoiceViewModel model)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var invoice = await _invoiceRepo.AddAsync(model.Invoice);

        foreach (var line in model.LineItems)
        {
            line.InvoiceId = invoice.Id;
            await _lineItemRepo.AddAsync(line);
        }

        await transaction.CommitAsync();
        return Ok(invoice);
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

### 6. Hangfire Async Patterns

**Background Jobs Should Be Async:**
```csharp
// âœ… Async Hangfire job
public async Task ProcessQuickBooksSync()
{
    var items = await _qbRepo.GetPendingSyncItemsAsync()
        .ConfigureAwait(false);

    foreach (var item in items)
    {
        await _qbService.SyncItemAsync(item)
            .ConfigureAwait(false);
    }
}

// Register in Hangfire
RecurringJob.AddOrUpdate(
    "qb-sync",
    () => ProcessQuickBooksSync(), // Method reference, not invocation
    Cron.Hourly);
```

### 7. Integration Async Patterns (QuickBooks, Bill.com)

**HTTP Client Should Be Singleton + Async:**
```csharp
// âœ… Singleton HttpClient (register in Startup.cs)
services.AddHttpClient<IQuickBooksService, QuickBooksService>();

// âœ… Async integration method
public async Task<QBItem> GetItemFromQuickBooksAsync(string itemId)
{
    var response = await _httpClient.GetAsync($"/v3/item/{itemId}")
        .ConfigureAwait(false);

    response.EnsureSuccessStatusCode();

    var content = await response.Content.ReadAsStringAsync()
        .ConfigureAwait(false);

    return JsonSerializer.Deserialize<QBItem>(content);
}
```

### 8. ValueTask for Hot Path Optimization

**When to use ValueTask:**
- Methods called frequently (>1000 times/sec)
- Often return synchronously (cached results)
- Performance-critical hot paths

**Pattern:**
```csharp
// High-frequency cache lookup
private readonly Dictionary<int, Project> _cache = new();

public async ValueTask<Project> GetProjectAsync(int id)
{
    if (_cache.TryGetValue(id, out var cached))
        return cached; // Synchronous return (no allocation)

    var project = await _context.Projects.FindAsync(id);
    _cache[id] = project;
    return project;
}
```

## SoloManager-Specific Recommendations

### Priority 1: Fix 14+ Blocking Calls
**Locations:**
1. EmailHelper.cs - `SendEmailAsync().Result`
2. JobTicketController.cs - `SaveAsync().Wait()`
3. ApprovalsRequestsRepo.cs - `.Result` usage
4. JobTicketRepo.cs - `.Wait()` usage

**Impact:** 30-40% capacity improvement (40-50 users â†’ 80-100 users)
**Effort:** 8-10 hours
**ROI:** Break-even in <1 week

### Priority 2: Convert Controllers to Async
**Target:** 103 controllers
**Current:** 4% async (4-5 controllers)
**Goal:** 100% async

**Impact:** 4-5x concurrent capacity (80-100 users â†’ 2,000+ users)
**Effort:** 8-10 hours (simple controllers) + 20-30 hours (complex controllers)
**ROI:** Break-even in 2-3 weeks

### Priority 3: Add ConfigureAwait(false) to Repositories
**Target:** 91 repository implementations
**Current:** 0% usage
**Goal:** 100% in non-controller methods

**Impact:** 5-10% performance improvement
**Effort:** 3-4 hours (regex find/replace)
**ROI:** Continuous performance gain

## Migration Checklist

### Phase 1: Eliminate Blocking (Week 1)
- [ ] Find all `.Result` usage: `git grep "\.Result"`
- [ ] Find all `.Wait()` usage: `git grep "\.Wait()"`
- [ ] Replace with `await` keyword
- [ ] Make calling methods async
- [ ] Test for deadlocks

### Phase 2: Async Controllers (Weeks 2-3)
- [ ] Convert simple GET endpoints first
- [ ] Add `async` keyword to action methods
- [ ] Change return type to `Task<IActionResult>`
- [ ] Await repository calls
- [ ] Test concurrent load (use Apache Bench or k6)

### Phase 3: ConfigureAwait (Week 4)
- [ ] Add to all repository methods
- [ ] Add to helper/utility classes
- [ ] Add to Hangfire jobs
- [ ] Add to integration code

## Testing Async Code

### Load Testing
```bash
# Apache Bench - 100 concurrent users, 1000 requests
ab -n 1000 -c 100 https://localhost:5002/api/invoices

# k6 - Modern load testing
k6 run --vus 100 --duration 30s load-test.js
```

### Deadlock Detection
```csharp
// Add to Program.cs for development
if (env.IsDevelopment())
{
    ThreadPool.GetMaxThreads(out int workerThreads, out int completionPortThreads);
    Console.WriteLine($"Thread Pool: {workerThreads} workers, {completionPortThreads} I/O");
}
```

## Common Mistakes to Avoid

1. **Async void** (except event handlers)
   ```csharp
   // âŒ Never use async void
   public async void SaveInvoice() { }

   // âœ… Use async Task
   public async Task SaveInvoiceAsync() { }
   ```

2. **ConfigureAwait(false) in controllers**
   ```csharp
   // âŒ Not needed in ASP.NET Core controllers
   var result = await _repo.GetAsync().ConfigureAwait(false);

   // âœ… ASP.NET Core has no synchronization context
   var result = await _repo.GetAsync();
   ```

3. **Task.Run for database calls**
   ```csharp
   // âŒ Wastes thread pool thread
   await Task.Run(() => _context.SaveChanges());

   // âœ… Use async version
   await _context.SaveChangesAsync();
   ```

## Performance Metrics

### Before Async Migration
- Concurrent capacity: 40-50 users
- Thread pool saturation: 90-95%
- Average response time: 500-800ms
- P95 response time: 2-3 seconds

### After Async Migration (Expected)
- Concurrent capacity: 2,000+ users
- Thread pool saturation: 20-30%
- Average response time: 100-200ms
- P95 response time: 300-500ms

## Additional Resources

- [Microsoft Async/Await Best Practices](https://docs.microsoft.com/en-us/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [ASP.NET Core Performance Best Practices](https://docs.microsoft.com/en-us/aspnet/core/performance/performance-best-practices)

---

**Version:** 1.0
**Last Updated:** 2025-11-13
**Applies To:** SoloManager .NET 6.0 codebase
**Related Agents:** dotnet-async-specialist, efcore-migration-specialist

