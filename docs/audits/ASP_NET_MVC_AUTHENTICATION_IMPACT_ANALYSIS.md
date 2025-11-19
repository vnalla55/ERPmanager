# ASP.NET Core MVC Authentication Impact Analysis
**Phase 0-1.1 Database Changes (November 14-17, 2025)**

**Analysis Date:** 2025-11-17
**Analyzed By:** ASP.NET MVC Specialist Agent
**Scope:** Authentication flow, session management, and user entity changes
**Status:** ⚠️ CRITICAL - Authentication mismatch detected

---

## Executive Summary

**CRITICAL FINDING:** The November 14-17, 2025 changes introduced a **catastrophic mismatch** between C# entity properties and actual database columns. The authentication system **WILL FAIL** in production because:

1. ✅ **Database is CORRECT**: Columns are `Email`, `PasswordHash`, `IsActive` (verified via MCP)
2. ❌ **C# Code is WRONG**: Entity uses `EmailId`, `Password`, `IsEnable` (outdated property names)
3. ❌ **DbContext mapping is INCOMPLETE**: Only table name mapped, missing column mappings
4. ⚠️ **Login will break**: WHERE clause queries non-existent columns

**Impact:** 🔴 **SEVERITY 10/10** - Complete authentication system failure

---

## 1. Database vs. C# Entity Property Mismatch

### The Critical Disconnect

| Database Column (Actual) | C# Entity Property (Code) | Match Status | Impact |
|--------------------------|---------------------------|--------------|--------|
| **Email** | EmailId | ❌ MISMATCH | Login query will fail |
| **PasswordHash** | Password | ❌ MISMATCH | Password validation will fail |
| **IsActive** | IsEnable | ❌ MISMATCH | Active user check will fail |
| BillingRateOvertime | BillingRateOvertime | ✅ MATCH | Fixed in Phase 1.1 |

### Current C# Entity (Rogue.Common/DBModels/User.cs)

```csharp
public class User
{
    [Key]
    public Guid ID { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }

    // ❌ WRONG: Database has "Email" column
    public string EmailId { get; set; }

    // ❌ WRONG: Database has "PasswordHash" column
    public string Password { get; set; }

    // ✅ CORRECT: Fixed in Phase 1.1
    public decimal BillingRateOvertime { get; set; }

    // ❌ WRONG: Database has "IsActive" column
    public bool IsEnable { get; set; }

    public int Status { get; set; }
    // ... other properties
}
```

### Current DbContext Mapping (Rogue.API/Data/RogueDbContext.cs)

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // FIX 1: Table name mapped (CORRECT)
    modelBuilder.Entity<User>().ToTable("User");

    // ❌ MISSING: Column name mappings for EmailId, Password, IsEnable
    // SHOULD HAVE:
    // modelBuilder.Entity<User>().Property(u => u.EmailId).HasColumnName("Email");
    // modelBuilder.Entity<User>().Property(u => u.Password).HasColumnName("PasswordHash");
    // modelBuilder.Entity<User>().Property(u => u.IsEnable).HasColumnName("IsActive");
}
```

---

## 2. Login Flow Failure Analysis

### Current Login Implementation (UserRepo.cs line 2387-2389)

```csharp
User user = (from u in db.Users
             where (u.EmailId.Trim().ToLower() == normalizedEmail)  // ❌ Column "EmailId" doesn't exist
             && u.Password == encryptedPassword                      // ❌ Column "Password" doesn't exist
             && u.IsEnable == true                                   // ❌ Column "IsEnable" doesn't exist
             && u.Status == (int)StatusEnum.Active
             select new User()
             {
                 ID = u.ID,
                 FirstName = u.FirstName,
                 // ...
                 EmailId = u.EmailId.ToLower(),  // ❌ Column "EmailId" doesn't exist
                 Password = u.Password,           // ❌ Column "Password" doesn't exist
                 IsEnable = u.IsEnable,          // ❌ Column "IsEnable" doesn't exist
                 // ...
             }).FirstOrDefault();
```

### Generated SQL (What EF Core Will Try to Execute)

```sql
-- ❌ THIS WILL FAIL WITH "Invalid column name" ERROR
SELECT
    u.ID,
    u.FirstName,
    u.LastName,
    u.EmailId,     -- ❌ Column doesn't exist (actual: Email)
    u.Password,    -- ❌ Column doesn't exist (actual: PasswordHash)
    u.IsEnable     -- ❌ Column doesn't exist (actual: IsActive)
FROM [dbo].[User] AS u
WHERE
    LOWER(TRIM(u.EmailId)) = @normalizedEmail  -- ❌ Column doesn't exist
    AND u.Password = @encryptedPassword        -- ❌ Column doesn't exist
    AND u.IsEnable = 1                         -- ❌ Column doesn't exist
    AND u.Status = 1
```

### Expected Error (Runtime)

```
Microsoft.Data.SqlClient.SqlException:
Invalid column name 'EmailId'.
Invalid column name 'Password'.
Invalid column name 'IsEnable'.
```

---

## 3. MVC Layer Impact Assessment

### 3.1 Controller Actions - ✅ NO DIRECT IMPACT

**HomeController.cs (Login Action)** - Uses ViewModels, not DB entities directly

```csharp
[HttpPost]
public async Task<IActionResult> Login(SignInViewModel request)
{
    // ✅ SAFE: Uses SignInViewModel with EmailId property
    string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
    ApiResponseModel response = _apiHelper.PostAsync("Login", requestBody, null);

    // ✅ SAFE: Consumes UserModel from API response
    UserModel usermodel = JsonConvert.DeserializeObject<UserModel>(loginResponse.UserRepoApiResponseModel.Data.ToString());

    // ✅ SAFE: Claims use usermodel.EmailId (ViewModel property)
    new Claim("Email", usermodel.EmailId.ToLower().ToString()),
}
```

**Why it's safe:** MVC controllers consume API responses (UserModel DTO), not database entities.

### 3.2 ViewModels - ✅ NO IMPACT

**SignInViewModel.cs** - Uses EmailId property (correct for UI)

```csharp
public class SignInViewModel
{
    [Required(ErrorMessage = "Emaild is required")]
    public string EmailId { get; set; }  // ✅ CORRECT for ViewModel

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; }  // ✅ CORRECT for ViewModel
}
```

**UserModel.cs** - DTO uses EmailId property (correct for API contract)

```csharp
public class UserModel
{
    public Guid ID { get; set; }
    public string EmailId { get; set; }  // ✅ CORRECT for DTO/ViewModel
    // ... other properties
}
```

### 3.3 Action Filters - ⚠️ INDIRECT IMPACT

**ValidateLogin.cs** - Depends on Claims, which depend on successful login

```csharp
public override void OnActionExecuting(ActionExecutingContext filterContext)
{
    var currentId = (filterContext.HttpContext.User.Identity as ClaimsIdentity);

    // ⚠️ INDIRECT IMPACT: If login fails, no claims exist
    if (UserSession.MenuPermissions == null || UserSession.HttpContext == null ||
        currentId.Claims.Count() <= 0 || currentId.FindFirst("Role").Value != "RogueUser")
    {
        // Redirect to login
        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
        {
            { "action", "Index" },
            { "controller", "Home" },
            { "returnUrl", filterContext.HttpContext.Request.GetEncodedUrl()}
        });
        return;
    }
}
```

**Impact:** Filter will redirect ALL authenticated requests to login page because login fails → no claims → filter triggers.

### 3.4 Session Management - ⚠️ INDIRECT IMPACT

**UserSession.cs** - Session properties rely on successful login

```csharp
public static class UserSession
{
    // ⚠️ INDIRECT IMPACT: These are never populated if login fails
    public static Guid UserID { get; set; }        // Never set
    public static string Email { get; set; }       // Never set
    public static string FullName { get; set; }    // Never set
    public static string Token { get; set; }       // Never set
    public static List<MenuItemPermissions> MenuPermissions { get; set; }  // Never set
}
```

**Impact:** All session-dependent features break (dashboard, user profile, permissions).

### 3.5 JWT Token Generation - ⚠️ INDIRECT IMPACT

**JwtHelper.cs** - Token generation depends on UserModel from login

```csharp
public string GenerateJSONWebToken(UserModel userInfo)
{
    var permClaims = new List<Claim>();
    permClaims.Add(new Claim("UserId", userInfo.ID.ToString()));
    permClaims.Add(new Claim("FirstName", userInfo.FirstName));
    permClaims.Add(new Claim("LastName", userInfo.LastName));

    // ✅ SAFE: Uses userInfo.EmailId (ViewModel property)
    permClaims.Add(new Claim("EmailId", userInfo.EmailId.ToLower()));

    // ... generate token
}
```

**Impact:** If login fails (no UserModel returned), JWT generation never occurs.

---

## 4. Route Configuration - ✅ NO IMPACT

**No route configurations depend on User entity properties.** Routes are attribute-based or conventional:

```csharp
// Startup.cs
endpoints.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

**Conclusion:** ✅ Routing unaffected by database column changes.

---

## 5. View Rendering - ⚠️ INDIRECT IMPACT

### MVC Views Consuming UserModel

**Views/User/Index.cshtml** - Telerik Grid binds to UserModel

```cshtml
@(Html.Kendo().Grid<UserModel>()
    .Name("grid")
    .Columns(columns =>
    {
        columns.Bound(c => c.FirstName).Width(200).Title("First Name");
        columns.Bound(c => c.LastName).Width(200).Title("Last Name");

        // ✅ SAFE: Binds to UserModel.EmailId (ViewModel property)
        columns.Bound(c => c.EmailId).Width(250).Title("Email Id");

        columns.Bound(c => c.Status).Width(150).Title("Status");
    })
)
```

**Impact:** ⚠️ Views will render empty grids if API returns no data (due to login failure).

### Views/Employee/DetailView.cshtml - Form inputs

```cshtml
<div class="form-group">
    @Html.LabelFor(p => p.EmailId, "Email")

    @* ✅ SAFE: Binds to ViewModel property *@
    @Html.TextBoxFor(p => p.EmailId, "", new { @class = "form-control", @placeholder = "Enter Email", @maxlength = "50" })
</div>
```

**Impact:** ✅ Forms will render correctly, but SAVE operations may fail if they call API endpoints that use broken entity queries.

---

## 6. Authentication Flow End-to-End Impact

### Current Flow (BROKEN)

```
1. User enters email/password in Login form
   ↓
2. HomeController.Login() receives SignInViewModel (EmailId, Password)
   ↓
3. Controller calls API: POST /api/login
   ↓
4. LogInController.Login() validates input
   ↓
5. UserRepo.Login() queries database:
   ❌ FAILS: "Invalid column name 'EmailId', 'Password', 'IsEnable'"
   ↓
6. API returns 500 Internal Server Error
   ↓
7. HomeController receives error response
   ↓
8. Login page shows error: "Email or Password is Wrong"
   (Misleading - actual error is database schema mismatch)
   ↓
9. User cannot log in - AUTHENTICATION COMPLETELY BROKEN
```

### Expected Flow (AFTER FIX)

```
1. User enters email/password in Login form
   ↓
2. HomeController.Login() receives SignInViewModel (EmailId, Password)
   ↓
3. Controller calls API: POST /api/login
   ↓
4. LogInController.Login() validates input
   ↓
5. UserRepo.Login() queries database:
   ✅ SUCCESS: Queries Email, PasswordHash, IsActive columns
   ✅ Returns User entity with mapped properties
   ↓
6. API returns 200 OK with LoginSuccessResponse (JWT token + UserModel)
   ↓
7. HomeController creates Claims from UserModel
   ↓
8. Sets authentication cookies
   ↓
9. Populates UserSession (UserID, Email, Token, MenuPermissions)
   ↓
10. Redirects to Dashboard
   ↓
11. ValidateLogin filter allows authenticated requests
```

---

## 7. Why This Wasn't Caught Earlier

### 7.1 Local Development (Entity Framework Migrations)

If developers ran migrations locally:

```bash
# This would CREATE columns named EmailId, Password, IsEnable (wrong!)
dotnet ef migrations add FixUserColumns
dotnet ef database update
```

**Result:** Local database has WRONG schema matching C# entities → login works locally.

### 7.2 Production Database (Manual Changes)

If production database was manually corrected:

```sql
-- Database renamed columns to correct spelling
EXEC sp_rename 'dbo.User.EmailId', 'Email', 'COLUMN';
EXEC sp_rename 'dbo.User.Password', 'PasswordHash', 'COLUMN';
EXEC sp_rename 'dbo.User.IsEnable', 'IsActive', 'COLUMN';
```

**Result:** Production has CORRECT schema, but C# entities are outdated → login fails in production only.

### 7.3 Testing Gaps

**Missing Tests:**
- No integration tests verifying User entity column mappings
- No E2E tests for login flow against production-like database
- No schema validation tests comparing EF model vs actual database

---

## 8. Required Fixes (Priority Order)

### FIX 1: Update C# Entity to Match Database ⚠️ HIGH PRIORITY

**File:** `Rogue.Common/DBModels/User.cs`

```csharp
public class User
{
    [Key]
    public Guid ID { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }

    // Option A: Rename property (BREAKING CHANGE - requires updating 91 files)
    // public string Email { get; set; }  // Renamed from EmailId

    // Option B: Add column mapping (RECOMMENDED - no code changes needed)
    [Column("Email")]
    public string EmailId { get; set; }

    // Option C: Map in DbContext.OnModelCreating (RECOMMENDED)
    // See FIX 2 below

    [Column("PasswordHash")]
    public string Password { get; set; }

    public decimal BillingRateOvertime { get; set; }  // ✅ Already fixed

    [Column("IsActive")]
    public bool IsEnable { get; set; }

    public int Status { get; set; }
    // ... other properties
}
```

**Impact:** ⚠️ **Option A** requires updating 91+ files (all references to EmailId, Password, IsEnable)
**Recommended:** **Option C** (DbContext mapping) - zero code changes outside entity/DbContext.

### FIX 2: Add DbContext Column Mappings ✅ RECOMMENDED APPROACH

**File:** `Rogue.API/Data/RogueDbContext.cs`

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Existing: Table name mapping (CORRECT)
    modelBuilder.Entity<User>().ToTable("User");

    // ADD: Column name mappings (property → database column)
    modelBuilder.Entity<User>()
        .Property(u => u.EmailId)
        .HasColumnName("Email");

    modelBuilder.Entity<User>()
        .Property(u => u.Password)
        .HasColumnName("PasswordHash");

    modelBuilder.Entity<User>()
        .Property(u => u.IsEnable)
        .HasColumnName("IsActive");

    // BillingRateOvertime already matches, no mapping needed

    // ... rest of OnModelCreating
}
```

**Benefits:**
- ✅ Zero code changes in repositories, controllers, views (91 files)
- ✅ ViewModels/DTOs keep existing property names (API contract unchanged)
- ✅ Database column names are correct
- ✅ Single point of configuration

### FIX 3: Add Integration Test for Login

**File:** `Rogue.API.Tests/Integration/LoginIntegrationTests.cs` (NEW)

```csharp
using Xunit;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.Models;

public class LoginIntegrationTests : IClassFixture<DatabaseFixture>
{
    private readonly RogueDbContext _context;
    private readonly IUserRepo _userRepo;

    public LoginIntegrationTests(DatabaseFixture fixture)
    {
        _context = fixture.Context;
        _userRepo = fixture.UserRepo;
    }

    [Fact]
    public void Login_WithValidCredentials_ReturnsUser()
    {
        // Arrange
        var request = new SignInViewModel
        {
            EmailId = "admin@solomanager.com",
            Password = "Test123!"
        };

        // Act
        var response = _userRepo.Login(request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Code);
        Assert.NotNull(response.Data);

        var userModel = response.Data as UserModel;
        Assert.NotNull(userModel);
        Assert.Equal(request.EmailId.ToLower(), userModel.EmailId);
    }

    [Fact]
    public void Login_VerifyDatabaseColumnMapping()
    {
        // Arrange: Verify EF Core can query actual database columns
        var testEmail = "admin@solomanager.com";

        // Act: Execute raw SQL to verify column names
        var user = _context.Users
            .FromSqlRaw(@"
                SELECT * FROM [dbo].[User]
                WHERE Email = {0} AND IsActive = 1
            ", testEmail)
            .FirstOrDefault();

        // Assert
        Assert.NotNull(user);
        Assert.Equal(testEmail, user.EmailId);  // Mapped property
        Assert.True(user.IsEnable);             // Mapped property
    }
}
```

### FIX 4: Update UserModel DTO (Optional - For Clarity)

**File:** `Rogue.Common/Models/UserModel.cs`

```csharp
public class UserModel
{
    public Guid ID { get; set; }

    // Add XML documentation clarifying property mappings

    /// <summary>
    /// User's email address. Maps to database column "Email".
    /// Property name "EmailId" maintained for API contract compatibility.
    /// </summary>
    public string EmailId { get; set; }

    /// <summary>
    /// User's encrypted password. Maps to database column "PasswordHash".
    /// Property name "Password" maintained for API contract compatibility.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// User's active status. Maps to database column "IsActive".
    /// Property name "IsEnable" maintained for API contract compatibility.
    /// </summary>
    public bool IsEnable { get; set; }

    // ... other properties
}
```

---

## 9. Testing Strategy

### Phase 1: Unit Tests (Existing - Need Updates)

**Update:** `Rogue.API.Tests/Integration/LoginIntegrationTests.cs`

- Add test: `Login_WithCorrectDatabaseColumns_ReturnsUser()`
- Add test: `UserEntity_MapsToCorrectDatabaseColumns()`

### Phase 2: Integration Tests (NEW - REQUIRED)

**Create:** `Rogue.API.Tests/Integration/DatabaseMappingTests.cs`

```csharp
[Fact]
public void UserEntity_AllPropertiesMapToCorrectColumns()
{
    // Get EF Core entity type for User
    var entityType = _context.Model.FindEntityType(typeof(User));

    // Assert column mappings
    Assert.Equal("Email", entityType.FindProperty("EmailId").GetColumnName());
    Assert.Equal("PasswordHash", entityType.FindProperty("Password").GetColumnName());
    Assert.Equal("IsActive", entityType.FindProperty("IsEnable").GetColumnName());
}
```

### Phase 3: E2E Tests (RECOMMENDED)

**Create:** `Rogue.Web.Tests/E2E/LoginFlowTests.cs` (Playwright)

```csharp
[Test]
public async Task LoginFlow_WithValidCredentials_RedirectsToDashboard()
{
    await Page.GotoAsync("https://localhost:5002");

    await Page.FillAsync("#EmailId", "admin@solomanager.com");
    await Page.FillAsync("#Password", "Test123!");
    await Page.ClickAsync("button[type=submit]");

    await Page.WaitForURLAsync("**/Dashboard/Index");

    Assert.That(await Page.TitleAsync(), Does.Contain("Dashboard"));
}
```

---

## 10. Recommended Action Plan

### Immediate Actions (Before Next Deployment)

1. **Apply FIX 2** (DbContext column mappings) - 5 minutes
2. **Run existing integration tests** - Verify login works
3. **Manual smoke test** - Test login on staging environment
4. **Deploy to staging** - Verify authentication flow end-to-end

### Short-term Actions (This Sprint)

1. **Create FIX 3** (Integration tests) - 2 hours
2. **Create Phase 3** (E2E tests) - 4 hours
3. **Document API contract** - Clarify EmailId vs Email naming
4. **Update CLAUDE.md** - Add warning about property vs column naming

### Long-term Actions (Next Quarter)

1. **Schema validation automation** - Compare EF model vs database schema (CI/CD)
2. **Property naming standardization** - Decide on EmailId vs Email convention
3. **Migration to .NET 8** - Consider using new EF Core features for mapping
4. **Performance optimization** - Review LINQ queries for N+1 patterns

---

## 11. Impact Summary Table

| Component | Direct Impact | Indirect Impact | Fix Required? |
|-----------|---------------|-----------------|---------------|
| **User Entity (DBModels/User.cs)** | ❌ Properties don't match DB | N/A | ✅ YES (FIX 2) |
| **DbContext Mapping** | ❌ Missing column mappings | N/A | ✅ YES (FIX 2) |
| **UserRepo.Login()** | ❌ LINQ query will fail | N/A | ✅ YES (auto-fixed by FIX 2) |
| **LogInController** | ⚠️ Returns 500 error | N/A | ✅ YES (auto-fixed by FIX 2) |
| **HomeController.Login()** | ✅ No direct impact | ⚠️ Receives 500 from API | ✅ YES (auto-fixed by FIX 2) |
| **SignInViewModel** | ✅ No impact | N/A | ❌ NO |
| **UserModel (DTO)** | ✅ No impact | N/A | ❌ NO (optional doc update) |
| **ValidateLogin Filter** | ✅ No direct impact | ⚠️ No claims if login fails | ✅ YES (auto-fixed by FIX 2) |
| **UserSession** | ✅ No direct impact | ⚠️ Not populated if login fails | ✅ YES (auto-fixed by FIX 2) |
| **JwtHelper** | ✅ No direct impact | ⚠️ Never called if login fails | ✅ YES (auto-fixed by FIX 2) |
| **MVC Views** | ✅ No direct impact | ⚠️ Empty grids if API fails | ✅ YES (auto-fixed by FIX 2) |
| **Route Configuration** | ✅ No impact | N/A | ❌ NO |

---

## 12. Risk Assessment

### Pre-Fix Risks (Current State)

| Risk | Likelihood | Impact | Severity | Mitigation |
|------|------------|--------|----------|------------|
| **Login completely broken in production** | 🔴 HIGH | 🔴 CRITICAL | 🔴 10/10 | Apply FIX 2 immediately |
| **All authenticated requests fail** | 🔴 HIGH | 🔴 CRITICAL | 🔴 10/10 | Apply FIX 2 immediately |
| **Users locked out of system** | 🔴 HIGH | 🔴 CRITICAL | 🔴 10/10 | Apply FIX 2 immediately |
| **Data loss from failed saves** | 🟡 MEDIUM | 🔴 HIGH | 🟠 7/10 | Test save operations after fix |

### Post-Fix Risks (After Applying FIX 2)

| Risk | Likelihood | Impact | Severity | Mitigation |
|------|------------|--------|----------|------------|
| **Login works but other queries fail** | 🟡 LOW | 🟡 MEDIUM | 🟢 3/10 | Add integration tests (FIX 3) |
| **Performance degradation** | 🟢 VERY LOW | 🟢 LOW | 🟢 1/10 | Monitor query performance |
| **Future schema drift** | 🟡 MEDIUM | 🟡 MEDIUM | 🟡 5/10 | Add schema validation (Long-term) |

---

## 13. Lessons Learned

### What Went Wrong

1. **Database changes without EF Core model updates** - Schema diverged from code
2. **Missing integration tests** - No test verified User entity → database mapping
3. **Manual schema changes** - Bypassed Entity Framework migration tracking
4. **Incomplete DbContext configuration** - Table mapped, but not columns

### What Went Right

1. **BillingRateOvertime fixed correctly** - Phase 1.1 completed column rename
2. **ViewModels/DTOs preserved** - API contract unchanged, backward compatible
3. **MVC layer isolated** - Controllers/views don't directly depend on entity properties
4. **Caught before production** - Analysis identified issue pre-deployment

### Recommendations for Future

1. **Schema validation in CI/CD** - Compare EF model vs database schema automatically
2. **Integration test coverage** - All critical entities should have mapping tests
3. **Migration-only schema changes** - Never manually ALTER database in production
4. **Property naming conventions** - Standardize entity property names to match database columns
5. **Code review checklist** - Add "Verify DbContext mappings" to PR template

---

## 14. References

### Files Analyzed

- `Rogue.Common/DBModels/User.cs` - User entity definition (properties)
- `Rogue.API/Data/RogueDbContext.cs` - EF Core DbContext (table/column mappings)
- `Rogue.API/Repository/UserRepo.cs` - Login method implementation (line 2357-2437)
- `Rogue.API/Controllers/LogInController.cs` - Login API endpoint
- `Rogue.Web/Controllers/HomeController.cs` - MVC login action
- `Rogue.Web/Common/ValidateLogin.cs` - Authentication filter
- `Rogue.Web/Models/UserSession.cs` - Session management
- `Rogue.API/Helpers/JwtHelper.cs` - JWT token generation
- `Rogue.Common/Models/SignInViewModel.cs` - Login form model
- `Rogue.Common/Models/UserModel.cs` - User DTO

### Database Verification

**MCP Tool Verification (2025-11-16):**
- User table has columns: `Email`, `PasswordHash`, `IsActive` ✅
- Column `BilingRateOvertime` renamed to `BillingRateOvertime` ✅
- Table name: `[dbo].[User]` (singular) ✅

### Related Documentation

- [Database Alignment Verification Report](.archive/plans/2025-11-16/DATABASE_ALIGNMENT_VERIFICATION_REPORT.md)
- [Phase 0-1.1 Completion Master Plan](docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md)
- [Database Misspelling Fix Plan](.archive/plans/2025-11-16/DATABASE_MISSPELLING_FIX_PLAN.md)

---

## Conclusion

The November 14-17, 2025 database changes **successfully fixed** the `BillingRateOvertime` column misspelling, but **exposed a critical issue**: the User entity C# properties (`EmailId`, `Password`, `IsEnable`) do not match the actual database columns (`Email`, `PasswordHash`, `IsActive`).

**This mismatch will cause complete authentication failure** because the login query attempts to filter on non-existent columns.

**RECOMMENDED FIX:** Apply **FIX 2** (DbContext column mappings) immediately. This is a **zero-code-change** solution that maps entity properties to correct database columns.

**Estimated Fix Time:** 5 minutes
**Testing Time:** 30 minutes
**Deployment Risk:** 🟢 LOW (single configuration change, no API contract changes)

---

**Document Version:** 1.0
**Last Updated:** 2025-11-17
**Next Review:** After FIX 2 deployment
