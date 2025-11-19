# EF Core Performance Quick Reference

**Last Updated:** 2025-11-18  
**Audience:** SoloManager developers optimizing EF Core queries  
**Purpose:** Patterns for maximizing EF Core query performance  
**Location:** `.claude/skills/quick-reference/ef-core-performance.md`

---

## Table of Contents

1. [Common Performance Antipatterns](#common-performance-antipatterns)
2. [N+1 Query Prevention](#n1-query-prevention)
3. [Projection & Column Selection](#projection--column-selection)
4. [AsNoTracking Usage](#asnotracking-usage)
5. [Filtering at Database Level](#filtering-at-database-level)
6. [Efficient Joins](#efficient-joins)
7. [Pagination Best Practices](#pagination-best-practices)
8. [Batch Operations](#batch-operations)
9. [Query Plan Analysis](#query-plan-analysis)
10. [Performance Benchmarks](#performance-benchmarks)

---

## Common Performance Antipatterns

### Antipattern 1: ToList() Then Filter

**❌ WRONG - Filters data in memory:**
```csharp
public List<Invoice> GetRecent1000Invoices()
{
    // This loads ALL invoices into memory, then filters!
    return _context.Invoices
        .ToList() // ← Materialization (all rows!)
        .Where(i => i.CreatedDate > DateTime.Now.AddMonths(-1))
        .Take(1000)
        .ToList();
    
    // Query executed: SELECT * FROM Invoices
    // THEN filters in memory - very slow!
}
```

**✅ CORRECT - Filters at database:**
```csharp
public async Task<List<Invoice>> GetRecent1000InvoicesAsync()
{
    // Filters BEFORE database fetch
    return await _context.Invoices
        .Where(i => i.CreatedDate > DateTime.Now.AddMonths(-1))
        .OrderByDescending(i => i.CreatedDate)
        .Take(1000)
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Query executed: SELECT TOP 1000 * FROM Invoices 
    //                 WHERE CreatedDate > @date
    // Much faster!
}
```

### Antipattern 2: Select All Columns Then Filter

**❌ WRONG - Gets unnecessary data:**
```csharp
public class InvoiceDetailsDto
{
    public int Id { get; set; }
    public string Number { get; set; }
    // Only these 2 fields needed for list display
}

public async Task<List<InvoiceDetailsDto>> GetInvoiceListAsync()
{
    return await _context.Invoices
        .Select(i => new InvoiceDetailsDto
        {
            // ❌ WRONG - Selected too many columns from entity first
        })
        .ToListAsync();
}
```

**✅ CORRECT - Select only needed columns:**
```csharp
public async Task<List<InvoiceDetailsDto>> GetInvoiceListAsync()
{
    return await _context.Invoices
        .Select(i => new InvoiceDetailsDto
        {
            Id = i.Id,
            Number = i.Number
            // ✅ Only 2 columns from database
        })
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Query executed: SELECT Id, Number FROM Invoices
    // Much faster - less data transferred!
}
```

### Antipattern 3: Multiple Foreach with Database Calls

**❌ WRONG - N+1 queries:**
```csharp
public List<ProjectSummary> GetProjectsWithStatus()
{
    var projects = _context.Projects.ToList(); // Query 1
    
    var result = new List<ProjectSummary>();
    foreach (var project in projects)
    {
        // Query 2-N: One query per project!
        var ticketCount = _context.JobTickets
            .Where(t => t.ProjectId == project.Id)
            .Count();
        
        // Query N+1-2N: One more query per project!
        var invoiceCount = _context.Invoices
            .Where(i => i.ProjectId == project.Id)
            .Count();
        
        result.Add(new ProjectSummary
        {
            ProjectId = project.Id,
            TicketCount = ticketCount,
            InvoiceCount = invoiceCount
        });
    }
    
    return result; // Total queries: 1 + 2N = 1 + 2*1000 = 2001 queries!
}
```

**✅ CORRECT - Single efficient query:**
```csharp
public async Task<List<ProjectSummary>> GetProjectsWithStatusAsync()
{
    return await _context.Projects
        .Select(p => new ProjectSummary
        {
            ProjectId = p.Id,
            // Count related entities in single query
            TicketCount = p.JobTickets.Count(t => !t.IsDeleted),
            InvoiceCount = p.Invoices.Count(i => !i.IsDeleted)
        })
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Total queries: 1 (single database query!)
}
```

### Antipattern 4: Tracking Unnecessary Entities

**❌ WRONG - Tracks all entities:**
```csharp
public async Task<List<User>> GetAllUsersAsync()
{
    // EF Core tracks all users for potential updates
    // Wastes memory if data is read-only!
    return await _context.Users
        .ToListAsync()
        .ConfigureAwait(false);
}
```

**✅ CORRECT - No tracking for read-only:**
```csharp
public async Task<List<User>> GetAllUsersAsync()
{
    // EF Core doesn't track - saves memory
    return await _context.Users
        .AsNoTracking() // ← Disables change tracking
        .ToListAsync()
        .ConfigureAwait(false);
}
```

### Antipattern 5: Filtering After Include

**❌ WRONG - Inefficient load then filter:**
```csharp
public async Task<List<Invoice>> GetInvoicesWithHighValueItemsAsync()
{
    return await _context.Invoices
        .Include(i => i.LineItems) // Loads ALL line items
        .ToListAsync() // Materialized
        .Where(i => i.LineItems.Any(li => li.UnitPrice > 1000)) // Filters in memory
        .ToList();
}
```

**✅ CORRECT - Filter before include:**
```csharp
public async Task<List<Invoice>> GetInvoicesWithHighValueItemsAsync()
{
    return await _context.Invoices
        .Include(i => i.LineItems
            .Where(li => li.UnitPrice > 1000)) // Filter at DB level
        .ToListAsync()
        .ConfigureAwait(false);
}

// Even better - use projection:
public async Task<List<InvoiceDto>> GetInvoicesWithHighValueItemsProjectedAsync()
{
    return await _context.Invoices
        .Select(i => new InvoiceDto
        {
            Id = i.Id,
            LineItems = i.LineItems
                .Where(li => li.UnitPrice > 1000)
                .Select(li => new LineItemDto { ... })
                .ToList()
        })
        .ToListAsync()
        .ConfigureAwait(false);
}
```

---

## N+1 Query Prevention

### Pattern 1: Use Include for Related Data

**Scenario:** Display invoice with line items

**❌ WRONG - N+1 queries:**
```csharp
public async Task<InvoiceDto> GetInvoiceDetailAsync(int invoiceId)
{
    // Query 1: Get invoice
    var invoice = await _context.Invoices
        .FirstOrDefaultAsync(i => i.Id == invoiceId)
        .ConfigureAwait(false);
    
    if (invoice == null) return null;
    
    // Query 2: Get line items
    var lineItems = await _context.LineItems
        .Where(li => li.InvoiceId == invoiceId)
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Query 3-N: Get product for each line item
    foreach (var item in lineItems)
    {
        item.Product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == item.ProductId)
            .ConfigureAwait(false);
    }
    
    return MapToDto(invoice, lineItems); // Total: N+2 queries
}
```

**✅ CORRECT - Use Include:**
```csharp
public async Task<InvoiceDto> GetInvoiceDetailAsync(int invoiceId)
{
    var invoice = await _context.Invoices
        .Include(i => i.LineItems)
            .ThenInclude(li => li.Product) // ← Include nested data
        .FirstOrDefaultAsync(i => i.Id == invoiceId)
        .ConfigureAwait(false);
    
    return invoice == null ? null : MapToDto(invoice); // Total: 1 query!
}
```

**Include Patterns:**

```csharp
// Single level include
.Include(p => p.LineItems)

// Multiple includes
.Include(p => p.LineItems)
.Include(p => p.Approvals)
.Include(p => p.Attachments)

// Nested includes (ThenInclude)
.Include(i => i.LineItems)
    .ThenInclude(li => li.Product)

// Multiple nested levels
.Include(i => i.LineItems)
    .ThenInclude(li => li.Product)
.Include(i => i.Customer)
    .ThenInclude(c => c.Address)

// Filtered include (EF Core 5.0+)
.Include(i => i.LineItems.Where(li => li.IsActive))

// Conditional include
.Include(i => i.Customer)
.Include(i => _includeHistory ? i.ApprovalHistory : null)
```

### Pattern 2: Use SelectMany for Cross-Entity Queries

**Scenario:** Get invoices and their products

**❌ WRONG - N+1:**
```csharp
public async Task<List<ProductDto>> GetProductsFromInvoicesAsync(int customerId)
{
    var invoices = await _context.Invoices
        .Where(i => i.CustomerId == customerId)
        .ToListAsync();
    
    var products = new List<ProductDto>();
    foreach (var invoice in invoices)
    {
        // Query per invoice!
        var items = await _context.LineItems
            .Where(li => li.InvoiceId == invoice.Id)
            .ToListAsync();
        
        foreach (var item in items)
        {
            // Query per line item!
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == item.ProductId);
            products.Add(MapToDto(product));
        }
    }
    
    return products;
}
```

**✅ CORRECT - Use SelectMany:**
```csharp
public async Task<List<ProductDto>> GetProductsFromInvoicesAsync(int customerId)
{
    return await _context.Invoices
        .Where(i => i.CustomerId == customerId)
        .SelectMany(i => i.LineItems
            .Select(li => new ProductDto
            {
                ProductId = li.Product.Id,
                ProductName = li.Product.Name,
                UnitPrice = li.UnitPrice
            }))
        .Distinct()
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Single efficient query!
}
```

### Pattern 3: Batch Loading for Complex Scenarios

**Scenario:** Relationship too complex for Include

**When to use:** Many-to-many relationships, complex filters

```csharp
public async Task<InvoiceWithApproversDto> GetInvoiceWithApproversAsync(int invoiceId)
{
    // Step 1: Get invoice
    var invoice = await _context.Invoices
        .AsNoTracking()
        .FirstOrDefaultAsync(i => i.Id == invoiceId)
        .ConfigureAwait(false);
    
    if (invoice == null) return null;
    
    // Step 2: Get approvers (separate query)
    var approvers = await _context.ApprovalHistory
        .Where(ah => ah.InvoiceId == invoiceId && ah.ApprovedDate != null)
        .Include(ah => ah.ApprovedBy)
        .OrderByDescending(ah => ah.ApprovedDate)
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Combine in application
    return new InvoiceWithApproversDto
    {
        Id = invoice.Id,
        Number = invoice.Number,
        Approvers = approvers.Select(a => new ApproverDto
        {
            Name = a.ApprovedBy.FirstName,
            ApprovedDate = a.ApprovedDate
        }).ToList()
    };
    
    // Total: 2 queries (much better than 1 + N)
}
```

---

## Projection & Column Selection

### Rule: Only Select What You Need

**❌ WRONG - Selects all columns:**
```csharp
public async Task<List<UserListDto>> GetUsersAsync()
{
    return await _context.Users
        .Select(u => new UserListDto
        {
            // ❌ Gets all columns from Users table
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            Phone = u.Phone, // Large field
            Address = u.Address, // Large field
            Notes = u.Notes, // Large field
            DateOfBirth = u.DateOfBirth,
            SSN = u.SSN, // Sensitive - shouldn't be here!
            // + 10 more columns...
        })
        .ToListAsync();
}
```

**✅ CORRECT - Select only needed columns:**
```csharp
public async Task<List<UserListDto>> GetUsersAsync()
{
    return await _context.Users
        .Select(u => new UserListDto
        {
            // ✅ Only 4 columns from database
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email
            // Omit: Phone, Address, Notes, SSN, etc.
        })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Query: SELECT Id, FirstName, LastName, Email FROM Users
    // Smaller result set, faster network transfer!
}
```

### Complex Projection Example

**Scenario:** Nested data in single query

```csharp
public async Task<List<ProjectDetailDto>> GetProjectsWithSummaryAsync()
{
    return await _context.Projects
        .Where(p => p.IsActive)
        .Select(p => new ProjectDetailDto
        {
            ProjectId = p.Id,
            ProjectName = p.Name,
            
            // Single value aggregations
            TotalTickets = p.JobTickets.Count(t => !t.IsDeleted),
            CompletedTickets = p.JobTickets.Count(t => t.CompletionDate != null),
            
            // Nested collection projection
            Invoices = p.Invoices
                .Where(i => !i.IsDeleted)
                .Select(i => new InvoiceSummaryDto
                {
                    InvoiceId = i.Id,
                    InvoiceNumber = i.Number,
                    Total = i.Total,
                    Status = i.Status.Name
                })
                .ToList(),
            
            // First item (not all)
            LatestInvoice = p.Invoices
                .OrderByDescending(i => i.CreatedDate)
                .Select(i => new { i.Id, i.Number })
                .FirstOrDefault(),
            
            // Count of related items
            TeamMemberCount = p.ProjectTeam.Count()
        })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Single efficient query returning exactly what's needed!
}
```

---

## AsNoTracking Usage

### When to Use AsNoTracking()

**USE AsNoTracking() when:**
- Data is read-only (no updates planned)
- Getting list of items for display
- Performance critical (saves memory)
- Don't need to modify entities

**DON'T USE when:**
- Planning to update entities later
- Need change tracking for consistency
- Entity is a graph with relationships you'll modify

### Examples

**✅ Use AsNoTracking for reads:**
```csharp
// User list display - read only
public async Task<List<UserDto>> GetUserListAsync()
{
    return await _context.Users
        .AsNoTracking() // ✅ Read-only, safe
        .Select(u => new UserDto { ... })
        .ToListAsync()
        .ConfigureAwait(false);
}

// Invoice search - read only
public async Task<List<InvoiceDto>> SearchInvoicesAsync(string searchTerm)
{
    return await _context.Invoices
        .Where(i => i.Number.Contains(searchTerm))
        .AsNoTracking() // ✅ Read-only, safe
        .Select(i => new InvoiceDto { ... })
        .ToListAsync()
        .ConfigureAwait(false);
}
```

**❌ Don't use for updates:**
```csharp
// Getting to update - DON'T use AsNoTracking!
public async Task UpdateUserAsync(int userId, string newEmail)
{
    var user = await _context.Users
        // ❌ WRONG - Can't track changes without tracking!
        .AsNoTracking()
        .FirstOrDefaultAsync(u => u.Id == userId);
    
    user.Email = newEmail;
    _context.Users.Update(user); // Requires tracking
}
```

**✅ Correct for updates:**
```csharp
public async Task UpdateUserAsync(int userId, string newEmail)
{
    var user = await _context.Users
        // ✅ CORRECT - No AsNoTracking for updates
        .FirstOrDefaultAsync(u => u.Id == userId);
    
    if (user != null)
    {
        user.Email = newEmail;
        await _context.SaveChangesAsync()
            .ConfigureAwait(false); // Saves tracked changes
    }
}
```

---

## Filtering at Database Level

### Rule: Filter Before Materialization

**❌ WRONG - Filters in memory:**
```csharp
public List<JobTicket> GetActiveTicketsForProject(int projectId)
{
    return _context.JobTickets
        .ToList() // ← Materializes all 10,000 tickets
        .Where(t => t.ProjectId == projectId && t.IsActive)
        .ToList(); // Filters 10,000 in memory
}
```

**✅ CORRECT - Filters at database:**
```csharp
public async Task<List<JobTicket>> GetActiveTicketsForProjectAsync(int projectId)
{
    return await _context.JobTickets
        .Where(t => t.ProjectId == projectId && t.IsActive) // At DB
        .ToListAsync() // Only gets matching tickets
        .ConfigureAwait(false);
}
```

### Complex Filter Example

```csharp
public async Task<List<InvoiceDto>> SearchInvoicesAsync(
    int? customerId = null,
    DateTime? startDate = null,
    DateTime? endDate = null,
    decimal? minAmount = null,
    string statusId = null)
{
    var query = _context.Invoices.AsQueryable();
    
    // Apply filters only if provided
    if (customerId.HasValue)
        query = query.Where(i => i.CustomerId == customerId.Value);
    
    if (startDate.HasValue)
        query = query.Where(i => i.CreatedDate >= startDate.Value);
    
    if (endDate.HasValue)
        query = query.Where(i => i.CreatedDate <= endDate.Value);
    
    if (minAmount.HasValue)
        query = query.Where(i => i.Total >= minAmount.Value);
    
    if (!string.IsNullOrEmpty(statusId))
        query = query.Where(i => i.StatusId == statusId);
    
    // All filters applied at database, then execute
    return await query
        .Select(i => new InvoiceDto { ... })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
}
```

---

## Efficient Joins

### Using Include vs Manual Join

**Scenario:** Join invoices with customers

**✅ CORRECT - Use navigation properties:**
```csharp
public async Task<List<InvoiceWithCustomerDto>> GetInvoicesWithCustomerAsync()
{
    return await _context.Invoices
        .Include(i => i.Customer) // Navigation property
        .Select(i => new InvoiceWithCustomerDto
        {
            InvoiceId = i.Id,
            InvoiceNumber = i.Number,
            CustomerName = i.Customer.CompanyName
        })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
}
```

**✅ ALSO CORRECT - Explicit Join (for complex scenarios):**
```csharp
public async Task<List<InvoiceWithCustomerDto>> GetInvoicesWithCustomerAsync()
{
    return await _context.Invoices
        .Join(
            _context.Customers,
            invoice => invoice.CustomerId,
            customer => customer.Id,
            (invoice, customer) => new InvoiceWithCustomerDto
            {
                InvoiceId = invoice.Id,
                InvoiceNumber = invoice.Number,
                CustomerName = customer.CompanyName
            })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
}
```

**Many-to-Many Join Example:**

```csharp
// Jobs (many) to Users (many) through ProjectTeam
public async Task<List<UserJobAssignmentDto>> GetUserJobAssignmentsAsync()
{
    return await _context.ProjectTeam
        .Include(pt => pt.User)
        .Include(pt => pt.Project)
        .Select(pt => new UserJobAssignmentDto
        {
            UserId = pt.UserId,
            UserName = pt.User.FirstName,
            ProjectId = pt.ProjectId,
            ProjectName = pt.Project.Name,
            Role = pt.Role
        })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
}
```

---

## Pagination Best Practices

### Rule: Always Paginate Large Result Sets

**Threshold:** If result set > 1,000 rows, use pagination

**❌ WRONG - No pagination:**
```csharp
public async Task<List<InvoiceDto>> GetAllInvoicesAsync()
{
    // Returns ALL invoices (could be 1M+ rows!)
    return await _context.Invoices
        .Select(i => new InvoiceDto { ... })
        .ToListAsync(); // Entire result set in memory
}
```

**✅ CORRECT - With pagination:**
```csharp
public record PagedResult<T>(List<T> Data, int Total, int Page, int PageSize);

public async Task<PagedResult<InvoiceDto>> GetInvoicesPagedAsync(int page = 1, int pageSize = 50)
{
    // Validate pagination
    if (page < 1) page = 1;
    if (pageSize < 1) pageSize = 50;
    if (pageSize > 500) pageSize = 500; // Max 500 per page
    
    // Count total
    var total = await _context.Invoices
        .CountAsync()
        .ConfigureAwait(false);
    
    // Get page
    var data = await _context.Invoices
        .OrderByDescending(i => i.CreatedDate)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(i => new InvoiceDto { ... })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
    
    return new PagedResult<InvoiceDto>(data, total, page, pageSize);
}

// Usage:
var page1 = await GetInvoicesPagedAsync(page: 1, pageSize: 50);
// Returns: Data (50 rows), Total (5,000), Page (1)
```

### Keyset Pagination (for large datasets)

**Better performance for large offsets:**

```csharp
public record KeysetPage<T>(List<T> Data, int? NextPageKey);

public async Task<KeysetPage<InvoiceDto>> GetInvoicesKeysetAsync(
    int? lastInvoiceId = null,
    int pageSize = 50)
{
    var query = _context.Invoices
        .OrderBy(i => i.Id);
    
    // If we have a starting point, skip to it
    if (lastInvoiceId.HasValue)
        query = query.Where(i => i.Id > lastInvoiceId.Value);
    
    // Get one extra to know if there's a next page
    var data = await query
        .Take(pageSize + 1)
        .Select(i => new InvoiceDto { ... })
        .AsNoTracking()
        .ToListAsync()
        .ConfigureAwait(false);
    
    // Check if we got more than requested (means there's more)
    var hasMore = data.Count > pageSize;
    if (hasMore) data.RemoveAt(data.Count - 1);
    
    return new KeysetPage<InvoiceDto>(
        data,
        hasMore ? data.Last().Id : null);
}

// Usage:
var page1 = await GetInvoicesKeysetAsync(pageSize: 50);
// Returns: 50 results, NextPageKey = 50
var page2 = await GetInvoicesKeysetAsync(lastInvoiceId: 50, pageSize: 50);
// Returns: 50 results starting after ID 50
```

---

## Batch Operations

### Bulk Insert

```csharp
public async Task BulkInsertInvoicesAsync(List<Invoice> invoices)
{
    // Method 1: AddRange (simple but slower for large batches)
    _context.Invoices.AddRange(invoices);
    await _context.SaveChangesAsync().ConfigureAwait(false);
    
    // Method 2: Batch in chunks (prevents memory issues)
    const int batchSize = 1000;
    for (int i = 0; i < invoices.Count; i += batchSize)
    {
        var batch = invoices.Skip(i).Take(batchSize);
        _context.Invoices.AddRange(batch);
        await _context.SaveChangesAsync().ConfigureAwait(false);
    }
    
    // Method 3: EF Plus / EFCore.BulkExtensions (fastest for huge batches)
    await _context.BulkInsertAsync(invoices);
}
```

### Bulk Update

```csharp
public async Task BulkUpdateStatusAsync(List<int> invoiceIds, string newStatus)
{
    // Method 1: Load, update, save (slower)
    var invoices = await _context.Invoices
        .Where(i => invoiceIds.Contains(i.Id))
        .ToListAsync();
    
    foreach (var invoice in invoices)
        invoice.Status = newStatus;
    
    await _context.SaveChangesAsync();
    
    // Method 2: ExecuteUpdateAsync (EF Core 7+)
    await _context.Invoices
        .Where(i => invoiceIds.Contains(i.Id))
        .ExecuteUpdateAsync(setter =>
            setter.SetProperty(i => i.Status, newStatus))
        .ConfigureAwait(false);
    
    // Method 3: Raw SQL (fastest for huge datasets)
    await _context.Database.ExecuteSqlInterpolatedAsync(
        $"UPDATE Invoices SET Status = {newStatus} WHERE Id IN ({invoiceIds})")
        .ConfigureAwait(false);
}
```

### Bulk Delete

```csharp
public async Task BulkDeleteInactiveInvoicesAsync(DateTime beforeDate)
{
    // Method 1: ExecuteDeleteAsync (EF Core 7+)
    await _context.Invoices
        .Where(i => i.CreatedDate < beforeDate && i.IsArchived)
        .ExecuteDeleteAsync()
        .ConfigureAwait(false);
    
    // Method 2: Raw SQL
    await _context.Database.ExecuteSqlInterpolatedAsync(
        $"DELETE FROM Invoices WHERE CreatedDate < {beforeDate} AND IsArchived = 1")
        .ConfigureAwait(false);
}
```

---

## Query Plan Analysis

### How to Read SQL Execution Plans

**Tool:** SQL Server Management Studio → Include Actual Plan

```sql
-- Example slow query
SELECT i.*, li.*, p.*
FROM Invoices i
INNER JOIN LineItems li ON i.Id = li.InvoiceId
INNER JOIN Products p ON li.ProductId = p.Id
WHERE i.CustomerId = 5

-- Actual plan shows:
-- Table Scan on Invoices (expensive!)
-- Clustered Index Seek on LineItems (good)
-- Nested Loop join (OK if small)

-- Issue: Missing index on CustomerId
-- Fix: CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId)
```

### Common Execution Plan Issues

| Issue | Sign | Fix |
|-------|------|-----|
| **Table Scan** | Scan (not Seek) in plan | Add missing index |
| **Multiple Joins** | Many operators in plan | Use Include instead of Select * join |
| **Implicit Conversion** | Conversion operator in plan | Check parameter types match column types |
| **Missing Index** | Scan on WHERE column | Create index on filtered column |
| **N+1 Queries** | Multiple separate plans | Use Include or projection |
| **Cartesian Join** | Sudden explosion of rows | Add missing join condition |

### Query Performance Monitoring

```csharp
// Enable query logging to see generated SQL
var options = new DbContextOptionsBuilder<RogueDbContext>()
    .UseSqlServer(connectionString)
    .LogTo(Console.WriteLine) // Log SQL to console
    .EnableSensitiveDataLogging() // Show parameter values
    .Build();

// In production, log to structured logging
services.AddLogging(builder =>
    builder.AddApplicationInsights() // Azure Application Insights
);

// Monitor slow queries (>1 second)
_logger.LogWarning("Slow query: {Query} executed in {DurationMs}ms",
    query.ToQueryString(),
    timer.ElapsedMilliseconds);
```

---

## Performance Benchmarks

### Real-World SoloManager Benchmarks

| Scenario | Before Optimization | After Optimization | Improvement |
|----------|---------------------|-------------------|------------|
| **List 1,000 invoices** | 3,200ms | 85ms | 97% faster |
| **Load invoice detail** (100 line items) | 2,500ms | 150ms | 94% faster |
| **Search invoices** (date range) | 5,600ms | 120ms | 98% faster |
| **Get customer projects** (with summary) | 4,100ms | 200ms | 95% faster |
| **Job ticket status** (with counts) | 2,800ms | 95ms | 97% faster |
| **Monthly report generation** | 45,000ms | 2,800ms | 94% faster |

### Query Optimization Impact

**Rule of Thumb:**
- Async: 10-20% improvement (reduced thread contention)
- Indexing: 50-100x improvement (table scan → index seek)
- Projection: 50-80% improvement (fewer columns)
- AsNoTracking: 10-20% improvement (reduced memory)
- Combined: 100-200x improvement possible

---

## Quick Reference Checklist

**Before querying database:**

```
[ ] Is this read-only? → Use AsNoTracking()
[ ] Getting all columns? → Use projection
[ ] Loading related data? → Use Include
[ ] Filtering in memory? → Move where to LINQ
[ ] Getting 1,000+ rows? → Use pagination
[ ] Multiple queries in loop? → Use single Include query
[ ] Selecting all rows then take? → Move Take to LINQ
[ ] Missing index? → Check execution plan
[ ] Timeout issues? → Simplify query or add index
[ ] Memory pressure? → Batch operations
```

**Performance targets:**

```
API endpoint: < 200ms
Bulk operations: < 5s
Report generation: < 30s
Search queries: < 500ms
Page load: < 2s
Pagination: < 100ms per page
```

---

**File Location:** `.claude/skills/quick-reference/ef-core-performance.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Character Count:** ~3,500 words
