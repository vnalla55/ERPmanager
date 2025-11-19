# Async Conversion Quick Reference

**Quick Guide:** How to fix the ApiHelper async breaking changes in Rogue.Web controllers

**Context:** IApiHelper methods changed to async, breaking 1,633+ controller calls across 91 files

---

## 🚨 The Problem (1-Minute Summary)

**BEFORE (Broken):**
```csharp
public IActionResult Index()
{
    var response = _apiHelper.GetAsync("api/endpoint", token);
    //             ^^^^^^^^^ Returns Task<ApiResponseModel>, NOT ApiResponseModel

    if (response.Code == 200) // ❌ RUNTIME ERROR - Task doesn't have .Code property
    {
        // ...
    }
}
```

**AFTER (Fixed):**
```csharp
public async Task<IActionResult> Index()
//     ^^^^^ ^^^^^^^^^^^^^^^^^ Add these two keywords
{
    var response = await _apiHelper.GetAsync("api/endpoint", token);
    //             ^^^^^ Add await keyword

    if (response.Code == 200) // ✅ Now response is ApiResponseModel, not Task<ApiResponseModel>
    {
        // ...
    }
}
```

---

## 📋 Step-by-Step Conversion

### Step 1: Find Your Controller Method

Look for patterns like this:
```csharp
public IActionResult SomeMethod()
//     ^^^^^^^^^^^^^ Synchronous return type
{
    var response = _apiHelper.GetAsync(...);    // Missing await
    var response = _apiHelper.PostAsync(...);   // Missing await
    var response = _apiHelper.DeleteAsync(...); // Missing await
}
```

### Step 2: Update Method Signature

**Change the return type from `IActionResult` to `async Task<IActionResult>`:**

```csharp
// BEFORE
public IActionResult Index()

// AFTER
public async Task<IActionResult> Index()
```

**Other common patterns:**

```csharp
// BEFORE → AFTER
public IActionResult Edit()           → public async Task<IActionResult> Edit()
public JsonResult GetData()           → public async Task<JsonResult> GetData()
public ActionResult<T> Get()          → public async Task<ActionResult<T>> Get()
public RedirectResult Save()          → public async Task<RedirectResult> Save()
```

### Step 3: Add `await` to All ApiHelper Calls

**Find every line with `_apiHelper` and add `await` before it:**

```csharp
// BEFORE
var response = _apiHelper.GetAsync("api/customers", token);
var result = _apiHelper.PostAsync("api/invoices", json, token);

// AFTER
var response = await _apiHelper.GetAsync("api/customers", token);
var result = await _apiHelper.PostAsync("api/invoices", json, token);
```

### Step 4: Verify Return Statements (Usually No Change)

**Most return statements DON'T need changes:**
```csharp
return View();                     // ✅ Still works
return Json(data);                 // ✅ Still works
return RedirectToAction("Index");  // ✅ Still works
return PartialView("_Grid");       // ✅ Still works
```

---

## 🔍 Common Patterns

### Pattern 1: Single API Call

```csharp
// BEFORE
public IActionResult GetCustomers()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var response = _apiHelper.GetAsync("api/customers", token);

    if (response.Code == (int)HttpStatusCode.OK)
    {
        var customers = JsonConvert.DeserializeObject<List<Customer>>(response.Data.ToString());
        return View(customers);
    }

    return View(new List<Customer>());
}

// AFTER
public async Task<IActionResult> GetCustomers()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var response = await _apiHelper.GetAsync("api/customers", token);

    if (response.Code == (int)HttpStatusCode.OK)
    {
        var customers = JsonConvert.DeserializeObject<List<Customer>>(response.Data.ToString());
        return View(customers);
    }

    return View(new List<Customer>());
}
```

**Changes Made:**
1. Added `async` keyword to method signature
2. Changed return type from `IActionResult` to `Task<IActionResult>`
3. Added `await` before `_apiHelper.GetAsync`

---

### Pattern 2: Multiple Sequential API Calls

```csharp
// BEFORE
public IActionResult CreateInvoice(InvoiceViewModel model)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    // Validate customer exists
    var customerCheck = _apiHelper.GetAsync($"api/customers/{model.CustomerId}", token);
    if (customerCheck.Code != 200)
    {
        return Json(new { success = false, message = "Customer not found" });
    }

    // Create invoice
    var json = JsonConvert.SerializeObject(model);
    var response = _apiHelper.PostAsync("api/invoices", json, token);

    return Json(new { success = response.Code == 200, message = response.Message });
}

// AFTER
public async Task<IActionResult> CreateInvoice(InvoiceViewModel model)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    // Validate customer exists
    var customerCheck = await _apiHelper.GetAsync($"api/customers/{model.CustomerId}", token);
    if (customerCheck.Code != 200)
    {
        return Json(new { success = false, message = "Customer not found" });
    }

    // Create invoice
    var json = JsonConvert.SerializeObject(model);
    var response = await _apiHelper.PostAsync("api/invoices", json, token);

    return Json(new { success = response.Code == 200, message = response.Message });
}
```

**Changes Made:**
1. Added `async Task<IActionResult>` to method signature
2. Added `await` to both API calls

---

### Pattern 3: File Upload

```csharp
// BEFORE
[HttpPost]
public IActionResult UploadDocument(IFormFile file, int jobTicketId)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    var formData = new MultipartFormDataContent();
    var fileContent = new StreamContent(file.OpenReadStream());
    formData.Add(fileContent, "file", file.FileName);
    formData.Add(new StringContent(jobTicketId.ToString()), "jobTicketId");

    var response = _apiHelper.PostFormDataAsync(formData, "api/documents/upload", token);

    return Json(new { success = response.Code == 200 });
}

// AFTER
[HttpPost]
public async Task<IActionResult> UploadDocument(IFormFile file, int jobTicketId)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    var formData = new MultipartFormDataContent();
    var fileContent = new StreamContent(file.OpenReadStream());
    formData.Add(fileContent, "file", file.FileName);
    formData.Add(new StringContent(jobTicketId.ToString()), "jobTicketId");

    var response = await _apiHelper.PostFormDataAsync(formData, "api/documents/upload", token);

    return Json(new { success = response.Code == 200 });
}
```

---

### Pattern 4: POST with JSON Body

```csharp
// BEFORE
[HttpPost]
public IActionResult SaveJobTicket(JobTicketViewModel model)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var json = JsonConvert.SerializeObject(model);
    var response = _apiHelper.PostAsync("api/jobtickets", json, token);

    if (response.Code == (int)HttpStatusCode.OK)
    {
        return RedirectToAction("Index");
    }

    ModelState.AddModelError("", response.Message);
    return View(model);
}

// AFTER
[HttpPost]
public async Task<IActionResult> SaveJobTicket(JobTicketViewModel model)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var json = JsonConvert.SerializeObject(model);
    var response = await _apiHelper.PostAsync("api/jobtickets", json, token);

    if (response.Code == (int)HttpStatusCode.OK)
    {
        return RedirectToAction("Index");
    }

    ModelState.AddModelError("", response.Message);
    return View(model);
}
```

---

### Pattern 5: DELETE Operation

```csharp
// BEFORE
[HttpPost]
public IActionResult Delete(int id)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var response = _apiHelper.DeleteAsync($"api/customers/{id}", token);

    return Json(new { success = response.Code == 200, message = response.Message });
}

// AFTER
[HttpPost]
public async Task<IActionResult> Delete(int id)
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
    var response = await _apiHelper.DeleteAsync($"api/customers/{id}", token);

    return Json(new { success = response.Code == 200, message = response.Message });
}
```

---

## ⚡ Performance Optimization (Advanced)

### Parallel API Calls (When Multiple Calls Are Independent)

**BEFORE (Sequential - Slow):**
```csharp
public async Task<IActionResult> Dashboard()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    // Each call takes 200ms = 600ms total
    var jobTickets = await _apiHelper.GetAsync("api/jobtickets/summary", token);
    var invoices = await _apiHelper.GetAsync("api/invoices/summary", token);
    var projects = await _apiHelper.GetAsync("api/projects/summary", token);

    var model = new DashboardViewModel
    {
        JobTicketCount = JsonConvert.DeserializeObject<int>(jobTickets.Data.ToString()),
        InvoiceCount = JsonConvert.DeserializeObject<int>(invoices.Data.ToString()),
        ProjectCount = JsonConvert.DeserializeObject<int>(projects.Data.ToString())
    };

    return View(model);
}
```

**AFTER (Parallel - 3x Faster!):**
```csharp
public async Task<IActionResult> Dashboard()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    // Start all 3 tasks at once (takes 200ms total, not 600ms)
    var jobTicketsTask = _apiHelper.GetAsync("api/jobtickets/summary", token);
    var invoicesTask = _apiHelper.GetAsync("api/invoices/summary", token);
    var projectsTask = _apiHelper.GetAsync("api/projects/summary", token);

    // Wait for all to complete
    await Task.WhenAll(jobTicketsTask, invoicesTask, projectsTask);

    var model = new DashboardViewModel
    {
        JobTicketCount = JsonConvert.DeserializeObject<int>(jobTicketsTask.Result.Data.ToString()),
        InvoiceCount = JsonConvert.DeserializeObject<int>(invoicesTask.Result.Data.ToString()),
        ProjectCount = JsonConvert.DeserializeObject<int>(projectsTask.Result.Data.ToString())
    };

    return View(model);
}
```

**Performance Gain:**
- Sequential: 3 × 200ms = **600ms**
- Parallel: max(200ms, 200ms, 200ms) = **200ms**
- **3x faster!** ✅

---

## ❌ Common Mistakes to Avoid

### Mistake 1: Forgetting `await` Keyword

```csharp
// ❌ WRONG - Missing await
public async Task<IActionResult> Index()
{
    var response = _apiHelper.GetAsync("api/endpoint", token);
    // response is Task<ApiResponseModel>, not ApiResponseModel!
    if (response.Code == 200) // RUNTIME ERROR
    {
        // ...
    }
}

// ✅ CORRECT
public async Task<IActionResult> Index()
{
    var response = await _apiHelper.GetAsync("api/endpoint", token);
    if (response.Code == 200)
    {
        // ...
    }
}
```

**Compiler Warning:**
```
CS4014: Because this call is not awaited, execution continues before the call is completed
```

---

### Mistake 2: Using `.Result` or `.Wait()` (Sync-over-Async Anti-Pattern)

```csharp
// ❌ WRONG - Causes deadlocks and thread pool exhaustion
public IActionResult Index()
{
    var response = _apiHelper.GetAsync("api/endpoint", token).Result; // DEADLOCK RISK
    // ...
}

// ❌ ALSO WRONG
public IActionResult Index()
{
    var response = _apiHelper.GetAsync("api/endpoint", token).GetAwaiter().GetResult(); // STILL BAD
    // ...
}

// ✅ CORRECT
public async Task<IActionResult> Index()
{
    var response = await _apiHelper.GetAsync("api/endpoint", token);
    // ...
}
```

**Why This Is Harmful:**
- Blocks thread pool threads (causes starvation under load)
- Can cause deadlocks in ASP.NET request context
- Prevents request cancellation
- Microsoft recommends NEVER using `.Result` or `.Wait()` in ASP.NET Core

---

### Mistake 3: Forgetting to Update Method Signature

```csharp
// ❌ WRONG - Added async/await but forgot to change return type
public IActionResult Index()
//     ^^^^^^^^^^^^^ Missing "async Task<...>"
{
    var response = await _apiHelper.GetAsync("api/endpoint", token);
    // ...
}

// ✅ CORRECT
public async Task<IActionResult> Index()
//     ^^^^^ ^^^^^^^^^^^^^^^^^ Both keywords required
{
    var response = await _apiHelper.GetAsync("api/endpoint", token);
    // ...
}
```

**Compiler Error:**
```
CS4033: The 'await' operator can only be used within an async method
```

---

### Mistake 4: Mixing Parallel and Sequential Incorrectly

```csharp
// ❌ WRONG - Sequential when should be parallel
public async Task<IActionResult> Dashboard()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    // These 3 calls are INDEPENDENT but executed sequentially (slow!)
    var jobTickets = await _apiHelper.GetAsync("api/jobtickets/summary", token); // 200ms
    var invoices = await _apiHelper.GetAsync("api/invoices/summary", token);    // 200ms
    var projects = await _apiHelper.GetAsync("api/projects/summary", token);    // 200ms
    // Total: 600ms
}

// ✅ CORRECT - Parallel execution
public async Task<IActionResult> Dashboard()
{
    var token = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

    var jobTicketsTask = _apiHelper.GetAsync("api/jobtickets/summary", token);
    var invoicesTask = _apiHelper.GetAsync("api/invoices/summary", token);
    var projectsTask = _apiHelper.GetAsync("api/projects/summary", token);

    await Task.WhenAll(jobTicketsTask, invoicesTask, projectsTask);
    // Total: 200ms (3x faster!)
}
```

---

## 🧪 Testing Your Changes

### Step 1: Ensure Code Compiles

```bash
cd Rogue.Web
dotnet build
```

**No errors? ✅ Good!**
**Compiler warnings about missing `await`? ❌ Fix them!**

---

### Step 2: Test the Page in Browser

1. Run Rogue.Web project
2. Navigate to the controller/action you modified
3. Verify page loads correctly
4. Check for errors in browser console

---

### Step 3: Check Application Logs

Look for errors like:
```
System.InvalidOperationException: Unable to cast object of type 'System.Threading.Tasks.Task`1[ApiResponseModel]' to type 'ApiResponseModel'
```

**If you see this:** You forgot `await` somewhere!

---

### Step 4: Performance Check (Optional)

Use browser DevTools Network tab:
- Before async: ~600ms for sequential API calls
- After async: ~200ms for parallel API calls (3x improvement!)

---

## 📚 Additional Resources

**Full Analysis:** `docs\architecture\async-breaking-change-analysis.md` (comprehensive guide)

**Microsoft Docs:**
- [Async/Await Best Practices](https://docs.microsoft.com/en-us/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming)
- [ASP.NET Core Performance](https://docs.microsoft.com/en-us/aspnet/core/performance/performance-best-practices)

**SoloManager-Specific:**
- ApiHelper interface: `Rogue.Web\Helpers\IApiHelper.cs`
- Example async controller: `Rogue.Web\Controllers\HomeController.cs` (Login method - lines 116-150)

---

## 🆘 Need Help?

**Common Issues:**

| Error | Solution |
|-------|----------|
| CS4014: Call not awaited | Add `await` keyword before `_apiHelper` call |
| CS4033: Await outside async method | Add `async Task<IActionResult>` to method signature |
| Runtime error: Can't access .Code | Missing `await` - returns Task instead of ApiResponseModel |
| Page hangs / timeout | Check for `.Result` or `.Wait()` - replace with `await` |

**Still stuck?** Review the full analysis document or ask the team for help.

---

**Last Updated:** 2025-11-17
**Version:** 1.0
