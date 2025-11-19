# Async/Await Conversion Checklist

**Last Updated:** 2025-11-18  
**Audience:** .NET 6 developers converting sync code to async  
**Purpose:** Step-by-step checklist for safe async/await migration  
**Location:** `.claude/skills/quick-reference/async-await-checklist.md`

---

## Table of Contents

1. [Pre-Conversion Assessment](#pre-conversion-assessment)
2. [Method Signature Conversion](#method-signature-conversion)
3. [Database Call Conversion](#database-call-conversion)
4. [HTTP Call Conversion](#http-call-conversion)
5. [File I/O Conversion](#file-io-conversion)
6. [Caller Updates](#caller-updates)
7. [ConfigureAwait Strategy](#configureawait-strategy)
8. [Common Mistakes & Fixes](#common-mistakes--fixes)
9. [Testing Async Code](#testing-async-code)
10. [Validation & Verification](#validation--verification)

---

## Pre-Conversion Assessment

### Step 1: Identify Conversion Candidates

**Question:** Is this method suitable for async conversion?

```
Method: SyncMethod()
├─ Does it perform I/O operations?
│  ├─ Database query (ToList, FirstOrDefault) → YES, CONVERT
│  ├─ HTTP call (HttpClient) → YES, CONVERT
│  ├─ File I/O (File.ReadAllText) → YES, CONVERT
│  ├─ No I/O operations (pure logic) → NO, SKIP
│  └─ Sleeps/delays (Thread.Sleep) → YES, CONVERT to Task.Delay
│
├─ Is method called from Hangfire job?
│  └─ YES → MUST convert with async Task signature
│
├─ Is method called from constructor?
│  └─ YES → COMPLEX, reconsider design
│
└─ Does method use .Result or .Wait()?
   └─ YES → DANGER, fix these callers first
```

**Checklist for Each Method:**

```
Method: _____________________

Before Conversion:
  [ ] Determine if I/O operations exist
  [ ] Identify all direct callers
  [ ] Check for .Result/.Wait() usage
  [ ] Verify not called from constructor
  [ ] Document expected behavior

Conversion Plan:
  [ ] Change signature to async Task<T>
  [ ] Identify all I/O calls to convert
  [ ] Check for dependencies to update
  [ ] Plan caller updates
  [ ] Write test case first (RED)

Post-Conversion:
  [ ] Update all callers to use await
  [ ] No .Result or .Wait() in new code
  [ ] Tests passing
  [ ] No sync-over-async patterns
  [ ] Performance verified
```

---

## Method Signature Conversion

### Repository Method Conversion

**BEFORE (Synchronous):**
```csharp
public class UserRepository : IUserRepository
{
    public User GetUserById(int id)
    {
        return _context.Users.FirstOrDefault(u => u.UserId == id);
    }
    
    public List<User> GetAllUsers()
    {
        return _context.Users.ToList();
    }
    
    public void SaveUser(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }
}
```

**AFTER (Asynchronous):**
```csharp
public class UserRepository : IUserRepository
{
    // Single item retrieval
    public async Task<User> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id)
            .ConfigureAwait(false);
    }
    
    // Collection retrieval
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .ToListAsync()
            .ConfigureAwait(false);
    }
    
    // Insert/Update
    public async Task SaveUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync()
            .ConfigureAwait(false);
    }
    
    // Delete
    public async Task DeleteUserAsync(int id)
    {
        var user = await GetUserByIdAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync()
                .ConfigureAwait(false);
        }
    }
}
```

**Signature Changes:**
```
BEFORE:     public T Method()
AFTER:      public async Task<T> MethodAsync()

BEFORE:     public void Method()
AFTER:      public async Task MethodAsync()

BEFORE:     public List<T> Method()
AFTER:      public async Task<List<T>> MethodAsync()

PATTERN:    Add "Async" suffix to method name
PATTERN:    Change return type from T to Task<T>
PATTERN:    Add async keyword
```

**Naming Convention:**
- Sync: `GetUser()`, `SaveUser()`, `DeleteUser()`
- Async: `GetUserAsync()`, `SaveUserAsync()`, `DeleteUserAsync()`

### Service Method Conversion

**BEFORE:**
```csharp
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;
    
    public ProjectService(IProjectRepository projectRepo)
    {
        _projectRepo = projectRepo;
    }
    
    public Project GetProjectById(int id)
    {
        var project = _projectRepo.GetProjectById(id);
        if (project == null)
            throw new NotFoundException("Project not found");
        return project;
    }
    
    public List<Project> GetUserProjects(int userId)
    {
        return _projectRepo.GetProjectsByUserId(userId);
    }
}
```

**AFTER:**
```csharp
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;
    
    public ProjectService(IProjectRepository projectRepo)
    {
        _projectRepo = projectRepo;
    }
    
    public async Task<Project> GetProjectByIdAsync(int id)
    {
        var project = await _projectRepo.GetProjectByIdAsync(id)
            .ConfigureAwait(false);
        if (project == null)
            throw new NotFoundException("Project not found");
        return project;
    }
    
    public async Task<List<Project>> GetUserProjectsAsync(int userId)
    {
        return await _projectRepo.GetProjectsByUserIdAsync(userId)
            .ConfigureAwait(false);
    }
}
```

---

## Database Call Conversion

### EF Core Async Methods Reference

**Single Item Queries:**

| Sync | Async | Usage |
|------|-------|-------|
| `.FirstOrDefault()` | `.FirstOrDefaultAsync()` | Get single item or null |
| `.First()` | `.FirstAsync()` | Get single item or throw |
| `.Single()` | `.SingleAsync()` | Get exactly one item |
| `.Last()` | `.LastAsync()` | Get last item |
| `.Find()` | `.FindAsync()` | Find by primary key |

**Collection Queries:**

| Sync | Async | Usage |
|------|-------|-------|
| `.ToList()` | `.ToListAsync()` | Materialize query to list |
| `.Count()` | `.CountAsync()` | Get count of items |
| `.Any()` | `.AnyAsync()` | Check if any items exist |
| `.Max()` | `.MaxAsync()` | Get maximum value |
| `.Min()` | `.MinAsync()` | Get minimum value |

**Conversion Examples:**

```csharp
// ❌ WRONG - Sync method
public List<Invoice> GetInvoices()
{
    return _context.Invoices.ToList(); // Blocks thread during I/O
}

// ✅ CORRECT - Async method
public async Task<List<Invoice>> GetInvoicesAsync()
{
    return await _context.Invoices.ToListAsync(); // Non-blocking
}

// ❌ WRONG - Sync with Where clause
public List<Invoice> GetInvoicesByCustomer(int customerId)
{
    return _context.Invoices
        .Where(i => i.CustomerId == customerId)
        .ToList(); // Blocks thread
}

// ✅ CORRECT - Async with Where clause
public async Task<List<Invoice>> GetInvoicesByCustomerAsync(int customerId)
{
    return await _context.Invoices
        .Where(i => i.CustomerId == customerId)
        .ToListAsync(); // Non-blocking
}

// ❌ WRONG - FirstOrDefault sync
public User FindUserByEmail(string email)
{
    return _context.Users
        .FirstOrDefault(u => u.Email == email);
}

// ✅ CORRECT - FirstOrDefault async
public async Task<User> FindUserByEmailAsync(string email)
{
    return await _context.Users
        .FirstOrDefaultAsync(u => u.Email == email)
        .ConfigureAwait(false);
}

// ❌ WRONG - Count with sync
public int GetInvoiceCount()
{
    return _context.Invoices.Count(); // Blocks thread
}

// ✅ CORRECT - Count with async
public async Task<int> GetInvoiceCountAsync()
{
    return await _context.Invoices.CountAsync(); // Non-blocking
}
```

### SaveChanges Conversion

**BEFORE:**
```csharp
public void SaveInvoice(Invoice invoice)
{
    _context.Invoices.Add(invoice);
    _context.SaveChanges(); // Blocks thread during database write
}

public void UpdateInvoice(Invoice invoice)
{
    _context.Invoices.Update(invoice);
    _context.SaveChanges(); // Blocks thread during database write
}

public void DeleteInvoice(int invoiceId)
{
    var invoice = _context.Invoices.Find(invoiceId);
    if (invoice != null)
    {
        _context.Invoices.Remove(invoice);
        _context.SaveChanges(); // Blocks thread during database write
    }
}
```

**AFTER:**
```csharp
public async Task SaveInvoiceAsync(Invoice invoice)
{
    _context.Invoices.Add(invoice);
    await _context.SaveChangesAsync()
        .ConfigureAwait(false); // Non-blocking
}

public async Task UpdateInvoiceAsync(Invoice invoice)
{
    _context.Invoices.Update(invoice);
    await _context.SaveChangesAsync()
        .ConfigureAwait(false); // Non-blocking
}

public async Task DeleteInvoiceAsync(int invoiceId)
{
    var invoice = await _context.Invoices.FindAsync(invoiceId)
        .ConfigureAwait(false);
    if (invoice != null)
    {
        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync()
            .ConfigureAwait(false); // Non-blocking
    }
}
```

### Include/ThenInclude with Async

```csharp
// ❌ WRONG - Include but no ToListAsync
public List<Invoice> GetInvoicesWithLineItems(int projectId)
{
    return _context.Invoices
        .Include(i => i.LineItems)
        .Where(i => i.ProjectId == projectId)
        .ToList(); // Still blocks thread!
}

// ✅ CORRECT - Include + ToListAsync
public async Task<List<Invoice>> GetInvoicesWithLineItemsAsync(int projectId)
{
    return await _context.Invoices
        .Include(i => i.LineItems)
        .Where(i => i.ProjectId == projectId)
        .ToListAsync() // Non-blocking
        .ConfigureAwait(false);
}

// ✅ CORRECT - Multiple includes
public async Task<List<Invoice>> GetInvoicesWithAllDataAsync(int projectId)
{
    return await _context.Invoices
        .Include(i => i.LineItems)
            .ThenInclude(li => li.Product)
        .Include(i => i.Customer)
        .Include(i => i.ApprovalHistory)
        .Where(i => i.ProjectId == projectId)
        .ToListAsync()
        .ConfigureAwait(false);
}

// ✅ CORRECT - With projection (even better)
public async Task<List<InvoiceDto>> GetInvoicesProjectedAsync(int projectId)
{
    return await _context.Invoices
        .Where(i => i.ProjectId == projectId)
        .Select(i => new InvoiceDto
        {
            Id = i.Id,
            Number = i.Number,
            Total = i.Total,
            LineItems = i.LineItems.Select(li => new LineItemDto
            {
                Description = li.Description,
                Quantity = li.Quantity,
                ProductName = li.Product.Name
            }).ToList()
        })
        .ToListAsync() // Only selected columns
        .ConfigureAwait(false);
}
```

---

## HTTP Call Conversion

### HttpClient Async Conversion

**BEFORE (Synchronous):**
```csharp
public class QuickBooksService
{
    private readonly HttpClient _httpClient;
    
    public bool SyncInvoice(Invoice invoice)
    {
        // Synchronous POST - blocks thread
        var response = _httpClient.PostAsJsonAsync(
            "https://api.quickbooks.com/v2/invoices",
            invoice).Result; // ❌ .Result blocks thread!
        
        return response.IsSuccessStatusCode;
    }
    
    public Invoice GetInvoiceFromQuickBooks(string qbId)
    {
        // Synchronous GET - blocks thread
        var response = _httpClient.GetAsync(
            $"https://api.quickbooks.com/v2/invoices/{qbId}")
            .Result; // ❌ .Result blocks thread!
        
        var content = response.Content.ReadAsStringAsync().Result;
        return JsonSerializer.Deserialize<Invoice>(content);
    }
}
```

**AFTER (Asynchronous):**
```csharp
public class QuickBooksService
{
    private readonly HttpClient _httpClient;
    
    public async Task<bool> SyncInvoiceAsync(Invoice invoice)
    {
        // Asynchronous POST - non-blocking
        var response = await _httpClient.PostAsJsonAsync(
            "https://api.quickbooks.com/v2/invoices",
            invoice)
            .ConfigureAwait(false); // ✅ Proper async
        
        return response.IsSuccessStatusCode;
    }
    
    public async Task<Invoice> GetInvoiceFromQuickBooksAsync(string qbId)
    {
        // Asynchronous GET - non-blocking
        var response = await _httpClient.GetAsync(
            $"https://api.quickbooks.com/v2/invoices/{qbId}")
            .ConfigureAwait(false);
        
        var content = await response.Content.ReadAsStringAsync()
            .ConfigureAwait(false);
        return JsonSerializer.Deserialize<Invoice>(content);
    }
}
```

**HttpClient Async Methods:**

| Sync (BAD) | Async (GOOD) | Usage |
|------------|--------------|-------|
| `.PostAsync().Result` | `.PostAsync().await` | POST request |
| `.GetAsync().Result` | `.GetAsync().await` | GET request |
| `.PutAsync().Result` | `.PutAsync().await` | PUT request |
| `.DeleteAsync().Result` | `.DeleteAsync().await` | DELETE request |
| `.PostAsJsonAsync().Result` | `.PostAsJsonAsync().await` | POST JSON |
| `.GetAsAsync().Result` | `.GetAsAsync().await` | GET with type |
| `.ReadAsStringAsync().Result` | `.ReadAsStringAsync().await` | Read response |

### Timeout Best Practices

```csharp
public class ApiClientService
{
    private readonly HttpClient _httpClient;
    
    public ApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        
        // Set timeout on HttpClient (should be at Startup.cs level)
        // This is per-request timeout, not for connection
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }
    
    public async Task<QuickBooksInvoice> SyncInvoiceAsync(Invoice invoice)
    {
        try
        {
            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "/v2/invoices",
                    invoice,
                    cts.Token) // ✅ Request-specific timeout
                    .ConfigureAwait(false);
                
                return await response.Content.ReadAsAsync<QuickBooksInvoice>();
            }
        }
        catch (OperationCanceledException)
        {
            // Timeout occurred
            throw new TimeoutException("QuickBooks API request timed out");
        }
    }
}

// At Startup.cs:
services.AddHttpClient<IQuickBooksService, QuickBooksService>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri("https://api.quickbooks.com");
        client.Timeout = TimeSpan.FromSeconds(10); // Default timeout
    });
```

---

## File I/O Conversion

### File Operations Async

**BEFORE (Synchronous):**
```csharp
public class DocumentService
{
    public string ReadDocumentContent(string filePath)
    {
        // Synchronous read - blocks thread
        return File.ReadAllText(filePath);
    }
    
    public List<string> ReadAllLines(string filePath)
    {
        // Synchronous read - blocks thread
        return File.ReadAllLines(filePath).ToList();
    }
    
    public void WriteDocument(string filePath, string content)
    {
        // Synchronous write - blocks thread
        File.WriteAllText(filePath, content);
    }
}
```

**AFTER (Asynchronous):**
```csharp
public class DocumentService
{
    public async Task<string> ReadDocumentContentAsync(string filePath)
    {
        // Asynchronous read - non-blocking
        return await File.ReadAllTextAsync(filePath)
            .ConfigureAwait(false);
    }
    
    public async Task<List<string>> ReadAllLinesAsync(string filePath)
    {
        // Asynchronous read - non-blocking
        var lines = await File.ReadAllLinesAsync(filePath)
            .ConfigureAwait(false);
        return lines.ToList();
    }
    
    public async Task WriteDocumentAsync(string filePath, string content)
    {
        // Asynchronous write - non-blocking
        await File.WriteAllTextAsync(filePath, content)
            .ConfigureAwait(false);
    }
}
```

**File Async Methods:**

| Sync | Async | Usage |
|------|-------|-------|
| `File.ReadAllText()` | `File.ReadAllTextAsync()` | Read entire file as string |
| `File.ReadAllLines()` | `File.ReadAllLinesAsync()` | Read file lines as array |
| `File.ReadAllBytes()` | `File.ReadAllBytesAsync()` | Read file as bytes |
| `File.WriteAllText()` | `File.WriteAllTextAsync()` | Write string to file |
| `File.WriteAllLines()` | `File.WriteAllLinesAsync()` | Write lines to file |
| `File.WriteAllBytes()` | `File.WriteAllBytesAsync()` | Write bytes to file |
| `File.AppendAllText()` | `File.AppendAllTextAsync()` | Append to file |

---

## Caller Updates

### Controller Caller Updates

**BEFORE:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        // Synchronous service call
        var user = _userService.GetUser(id); // Blocks
        return Ok(user);
    }
    
    [HttpPost]
    public IActionResult CreateUser(CreateUserRequest request)
    {
        // Synchronous service call
        var user = _userService.CreateUser(request); // Blocks
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }
}
```

**AFTER:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        // Asynchronous service call
        var user = await _userService.GetUserAsync(id); // Non-blocking
        return Ok(user);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        // Asynchronous service call
        var user = await _userService.CreateUserAsync(request); // Non-blocking
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }
}
```

**Caller Pattern:**

```
BEFORE:
[HttpGet]
public IActionResult MyAction()
{
    var result = _service.DoSomething(); // Sync
    return Ok(result);
}

AFTER:
[HttpGet]
public async Task<IActionResult> MyAction()
{
    var result = await _service.DoSomethingAsync(); // Async
    return Ok(result);
}

KEY CHANGES:
  1. Change return type: IActionResult → async Task<IActionResult>
  2. Add async keyword
  3. Add await for service call
  4. Update service call to Async version
```

### Dependency Injection Registration

**BEFORE & AFTER (No change needed if using modern DI):**
```csharp
// In Startup.cs - No change required!
public void ConfigureServices(IServiceCollection services)
{
    // Same registration works for both sync and async methods
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IUserService, UserService>();
    
    // HttpClient configuration (already supports async)
    services.AddHttpClient<IQuickBooksService, QuickBooksService>();
}
```

---

## ConfigureAwait Strategy

### When to Use ConfigureAwait(false)

**USE ConfigureAwait(false) in:**
- Library code (repositories, services, utilities)
- Background jobs (Hangfire, service workers)
- Console applications
- Anything that doesn't need UI context

**DON'T USE in:**
- MVC view rendering (needs UI context for ViewBag, etc.)
- SignalR hubs
- ASP.NET Core Razor Pages (needs context)

### Examples

**CORRECT - Library code with ConfigureAwait(false):**
```csharp
public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByIdAsync(int id)
    {
        // Library code - use ConfigureAwait(false)
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id)
            .ConfigureAwait(false); // ✅ Correct
    }
}

public class UserService : IUserService
{
    public async Task<User> GetUserByIdAsync(int id)
    {
        // Service layer - use ConfigureAwait(false)
        return await _userRepository.GetUserByIdAsync(id)
            .ConfigureAwait(false); // ✅ Correct
    }
}
```

**CORRECT - Controller without ConfigureAwait(false):**
```csharp
[ApiController]
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        // API endpoint - no ConfigureAwait(false) needed
        var user = await _userService.GetUserAsync(id);
        // No ConfigureAwait here - context not important
        
        return Ok(user);
    }
}
```

**WRONG - Missing ConfigureAwait(false) in library:**
```csharp
public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByIdAsync(int id)
    {
        // ❌ WRONG - Missing ConfigureAwait(false)
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id);
        // This captures UI context unnecessarily
    }
}
```

---

## Common Mistakes & Fixes

### Mistake 1: Using .Result or .Wait()

**❌ WRONG - Fire-and-forget:**
```csharp
public class JobTicketService
{
    public void SyncJobTickets()
    {
        // ❌ WRONG - Fire-and-forget async task
        _syncService.SyncToQuickBooksAsync(ticket);
        // Method returns before sync completes!
    }
}

// In Hangfire job:
[JobName("sync-tickets")]
public void SyncTicketsJob()
{
    // ❌ WRONG - Hangfire thinks job is done,
    // but async work still running
    _service.SyncJobTickets();
}
```

**✅ CORRECT - Proper await:**
```csharp
public class JobTicketService
{
    public async Task SyncJobTicketsAsync()
    {
        // ✅ CORRECT - Await the async operation
        await _syncService.SyncToQuickBooksAsync(ticket)
            .ConfigureAwait(false);
    }
}

// In Hangfire job:
[JobName("sync-tickets")]
public async Task SyncTicketsJobAsync() // Make job async Task
{
    // ✅ CORRECT - Await ensures job waits for completion
    await _service.SyncJobTicketsAsync();
}
```

### Mistake 2: Not Updating Interface

**❌ WRONG - Interface still sync:**
```csharp
// Interface still has sync method
public interface IUserRepository
{
    User GetUserById(int id); // Sync
}

// Implementation is async - mismatch!
public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByIdAsync(int id) // Async
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id)
            .ConfigureAwait(false);
    }
}
```

**✅ CORRECT - Update interface too:**
```csharp
// Interface updated to async
public interface IUserRepository
{
    Task<User> GetUserByIdAsync(int id); // Async
}

// Implementation matches interface
public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByIdAsync(int id) // Async
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id)
            .ConfigureAwait(false);
    }
}
```

### Mistake 3: Async All the Way

**❌ WRONG - Making everything async:**
```csharp
public async Task<bool> ValidateUser(User user)
{
    // Pure validation - no I/O
    if (string.IsNullOrEmpty(user.Email))
        return false;
    
    return true;
    // ❌ No I/O here, async provides no benefit
}

public async Task<int> CalculateTotal(List<Invoice> invoices)
{
    // Pure calculation - no I/O
    return invoices.Sum(i => i.Total);
    // ❌ No I/O here, async provides no benefit
}
```

**✅ CORRECT - Only async for I/O:**
```csharp
public bool ValidateUser(User user) // Sync
{
    // Pure validation - no I/O, keep sync
    if (string.IsNullOrEmpty(user.Email))
        return false;
    
    return true;
}

public int CalculateTotal(List<Invoice> invoices) // Sync
{
    // Pure calculation - no I/O, keep sync
    return invoices.Sum(i => i.Total);
}

public async Task<List<Invoice>> GetInvoicesAndCalculateTotalAsync()
{
    // I/O operation - use async
    var invoices = await _repository.GetInvoicesAsync()
        .ConfigureAwait(false);
    
    var total = CalculateTotal(invoices); // Can call sync method from async
    return invoices;
}
```

### Mistake 4: Not Handling Async Exceptions

**❌ WRONG - Silent failures:**
```csharp
public async Task SyncToQuickBooksAsync(Invoice invoice)
{
    // ❌ If task throws, exception is silently lost
    var task = _httpClient.PostAsJsonAsync(
        "https://api.quickbooks.com/v2/invoices",
        invoice);
    
    // Task completes but exception never surfaced
}
```

**✅ CORRECT - Handle exceptions:**
```csharp
public async Task SyncToQuickBooksAsync(Invoice invoice)
{
    try
    {
        await _httpClient.PostAsJsonAsync(
            "https://api.quickbooks.com/v2/invoices",
            invoice)
            .ConfigureAwait(false);
    }
    catch (HttpRequestException ex)
    {
        _logger.LogError(ex, "Failed to sync invoice {InvoiceId}", invoice.Id);
        throw; // Re-throw or handle appropriately
    }
    catch (OperationCanceledException ex)
    {
        _logger.LogError(ex, "Invoice sync timeout {InvoiceId}", invoice.Id);
        throw;
    }
}
```

### Mistake 5: Blocking in Async Code

**❌ WRONG - Thread pool starvation:**
```csharp
public async Task<User> GetUserAsync(int id)
{
    var user = await _repository.GetUserByIdAsync(id)
        .ConfigureAwait(false);
    
    // ❌ WRONG - Blocking call in async method
    Thread.Sleep(1000); // Blocks thread!
    
    return user;
}
```

**✅ CORRECT - Use Task.Delay:**
```csharp
public async Task<User> GetUserAsync(int id)
{
    var user = await _repository.GetUserByIdAsync(id)
        .ConfigureAwait(false);
    
    // ✅ CORRECT - Non-blocking delay
    await Task.Delay(1000)
        .ConfigureAwait(false);
    
    return user;
}
```

---

## Testing Async Code

### Unit Test Template for Async Methods

```csharp
[TestClass]
public class UserRepositoryAsyncTests
{
    private Mock<DbContext> _mockContext;
    private UserRepository _repository;
    
    [TestInitialize]
    public void Setup()
    {
        _mockContext = new Mock<DbContext>();
        _repository = new UserRepository(_mockContext.Object);
    }
    
    // Test successful retrieval
    [TestMethod]
    public async Task GetUserByIdAsync_WithValidId_ReturnsUser()
    {
        // Arrange
        var expectedUser = new User { UserId = 1, FirstName = "John" };
        var users = new List<User> { expectedUser }.AsQueryable();
        
        _mockContext.Setup(c => c.Users)
            .Returns(new Mock<DbSet<User>>()
                .SetupData(users)
                .Object);
        
        // Act
        var result = await _repository.GetUserByIdAsync(1);
        
        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("John", result.FirstName);
    }
    
    // Test null return
    [TestMethod]
    public async Task GetUserByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var users = new List<User> { }.AsQueryable();
        _mockContext.Setup(c => c.Users)
            .Returns(new Mock<DbSet<User>>()
                .SetupData(users)
                .Object);
        
        // Act
        var result = await _repository.GetUserByIdAsync(999);
        
        // Assert
        Assert.IsNull(result);
    }
    
    // Test exception handling
    [TestMethod]
    [ExpectedException(typeof(OperationCanceledException))]
    public async Task GetUserByIdAsync_WithCancellation_ThrowsOperationCanceledException()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately
        
        // Act
        await _repository.GetUserByIdAsync(1, cts.Token);
        
        // Assert - ExpectedException handles
    }
}
```

### Integration Test for Async

```csharp
[TestClass]
public class UserServiceAsyncIntegrationTests
{
    private DbContext _context;
    private IUserRepository _repository;
    private IUserService _service;
    
    [TestInitialize]
    public async Task Setup()
    {
        // Use InMemory database for testing
        var options = new DbContextOptionsBuilder<DbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;
        
        _context = new DbContext(options);
        _repository = new UserRepository(_context);
        _service = new UserService(_repository);
    }
    
    [TestCleanup]
    public async Task Cleanup()
    {
        await _context.DisposeAsync();
    }
    
    [TestMethod]
    public async Task CreateAndRetrieveUserAsync_Works()
    {
        // Arrange
        var newUser = new User { FirstName = "Jane", Email = "jane@example.com" };
        
        // Act - Create
        var created = await _service.CreateUserAsync(newUser);
        
        // Assert - Created
        Assert.IsNotNull(created);
        Assert.IsTrue(created.UserId > 0);
        
        // Act - Retrieve
        var retrieved = await _service.GetUserByIdAsync(created.UserId);
        
        // Assert - Retrieved
        Assert.IsNotNull(retrieved);
        Assert.AreEqual("Jane", retrieved.FirstName);
    }
}
```

---

## Validation & Verification

### Pre-Deployment Checklist

**Code Review Items:**

```
[ ] All I/O calls are async (.ToListAsync, .ReadAllTextAsync, etc.)
[ ] All public async methods end with "Async" suffix
[ ] No .Result or .Wait() in any code
[ ] ConfigureAwait(false) in library/service code
[ ] ConfigureAwait(false) NOT in UI/controller code
[ ] All interface methods updated to async signatures
[ ] All callers updated to use await
[ ] Exception handling in place for async operations
[ ] Logging in place for async execution
[ ] No Thread.Sleep() in async methods (use Task.Delay)
[ ] No sync-over-async patterns
[ ] No blocking on GetAwaiter().GetResult()
```

### Performance Validation

**Metrics to Check After Conversion:**

```csharp
// CPU usage - should decrease
var cpuBefore = GC.GetTotalMemory(false);
var result = await MyAsyncMethod();
var cpuAfter = GC.GetTotalMemory(false);
Assert.IsTrue(cpuAfter <= cpuBefore, "Memory increased after async conversion");

// Throughput - should increase
var sw = Stopwatch.StartNew();
var tasks = Enumerable.Range(0, 100)
    .Select(i => MyAsyncMethodAsync())
    .ToList();
await Task.WhenAll(tasks);
sw.Stop();
// Throughput should be 2x+ faster than sync version

// Thread pool starvation - should not happen
var availableThreads = ThreadPool.GetAvailableThreads(out var completionThreads);
Assert.IsTrue(availableThreads > 100, "Thread pool starving");
```

### Common Async Pitfalls to Check

```
PITFALL 1: Fire-and-Forget Tasks
  ❌ Task.Run(() => SomethingAsync());
  ✅ await SomethingAsync();

PITFALL 2: Deadlocks
  ❌ var result = MyAsyncMethod().Result; // Deadlock possible
  ✅ var result = await MyAsyncMethodAsync();

PITFALL 3: Async Void
  ❌ public async void MyMethod() { ... }
  ✅ public async Task MyMethodAsync() { ... }
  (Exception: Event handlers can be async void)

PITFALL 4: Not Awaiting All Tasks
  ❌ var t1 = FetchDataAsync();
     var t2 = ProcessDataAsync();
     // Forgot to await!
  ✅ var t1 = await FetchDataAsync();
     var t2 = await ProcessDataAsync();

PITFALL 5: Mixed Sync/Async
  ❌ var result = _service.GetDataAsync().Result; // Blocks
  ✅ var result = await _service.GetDataAsync(); // Non-blocking
```

---

## Quick Reference Summary

**Key Conversions:**

```
Method:     Sync → Async
            void → Task
            T → Task<T>

I/O:        .ToList() → .ToListAsync()
            .FirstOrDefault() → .FirstOrDefaultAsync()
            .SaveChanges() → .SaveChangesAsync()
            .ReadAllText() → .ReadAllTextAsync()
            .PostAsync().Result → .PostAsync().await

Context:    Add ConfigureAwait(false) in library code
            Remove ConfigureAwait(false) in UI code

Naming:     GetUser() → GetUserAsync()
            SaveUser() → SaveUserAsync()
            UpdateUser() → UpdateUserAsync()
            DeleteUser() → DeleteUserAsync()

Signature:  public T Method()
            → public async Task<T> MethodAsync()

Caller:     var result = _service.Method();
            → var result = await _service.MethodAsync();
```

---

**File Location:** `.claude/skills/quick-reference/async-await-checklist.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Character Count:** ~3,700 words
