# Authentication Fix - Quick Start Guide
**CRITICAL: Apply before next deployment**

**Issue:** User entity properties don't match database columns → Login will fail
**Impact:** 🔴 **CRITICAL** - Complete authentication system failure
**Fix Time:** ⏱️ 5 minutes
**Testing Time:** ⏱️ 30 minutes

---

## The Problem (In 30 Seconds)

| C# Property | Database Column | Match? |
|-------------|-----------------|--------|
| EmailId | Email | ❌ NO |
| Password | PasswordHash | ❌ NO |
| IsEnable | IsActive | ❌ NO |

**Result:** Login query fails with "Invalid column name" error.

---

## The Fix (Copy-Paste Ready)

### Step 1: Open File

**File:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Data\RogueDbContext.cs`

### Step 2: Find OnModelCreating Method

**Location:** Around line 372

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Existing code:
    modelBuilder.Entity<User>().ToTable("User");
```

### Step 3: Add Column Mappings (After line 376)

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Map entity to actual table name in SoloManager_Dev
    modelBuilder.Entity<User>().ToTable("User");

    // FIX: Map C# properties to correct database column names
    modelBuilder.Entity<User>()
        .Property(u => u.EmailId)
        .HasColumnName("Email");

    modelBuilder.Entity<User>()
        .Property(u => u.Password)
        .HasColumnName("PasswordHash");

    modelBuilder.Entity<User>()
        .Property(u => u.IsEnable)
        .HasColumnName("IsActive");

    // ... rest of existing code (audit tables, keyless DTOs, etc.)
```

### Step 4: Save File

**That's it!** No other code changes needed.

---

## Testing Checklist

### Local Testing (5 minutes)

```bash
# 1. Build solution
dotnet build Rogue.sln

# 2. Start API
cd Rogue.API
dotnet run --urls "https://localhost:44365"

# 3. Start Web (new terminal)
cd Rogue.Web
dotnet run --urls "https://localhost:5002"

# 4. Test login
# - Navigate to https://localhost:5002
# - Enter valid credentials
# - ✅ Should redirect to Dashboard (not error page)
```

### Integration Testing (10 minutes)

```bash
# Run existing integration tests
dotnet test Rogue.API.Tests/Integration/LoginIntegrationTests.cs
```

**Expected Results:**
- ✅ All login tests pass
- ✅ No "Invalid column name" errors
- ✅ UserRepo.Login() returns valid UserModel

### Smoke Testing (15 minutes)

**Test Scenarios:**

1. **Login with valid credentials**
   - ✅ Redirects to Dashboard
   - ✅ User name displayed in header
   - ✅ Menu items visible

2. **Login with invalid email**
   - ✅ Shows "Email or Password is Wrong" message
   - ✅ Stays on login page

3. **Login with invalid password**
   - ✅ Shows "Email or Password is Wrong" message
   - ✅ Stays on login page

4. **Access protected page without login**
   - ✅ Redirects to login page
   - ✅ Shows "session timed out" message

5. **Access protected page after login**
   - ✅ Page loads successfully
   - ✅ User can perform actions

---

## Why This Fix Works

### Before Fix (BROKEN)

```csharp
// EF Core generates:
SELECT * FROM [User] WHERE EmailId = 'admin@example.com'
//                           ^^^^^^^ Column doesn't exist! ❌
```

### After Fix (WORKING)

```csharp
// DbContext mapping:
.Property(u => u.EmailId).HasColumnName("Email");

// EF Core generates:
SELECT * FROM [User] WHERE Email = 'admin@example.com'
//                          ^^^^^ Correct column! ✅
```

**C# code stays the same**, database column names are correct.

---

## What If Something Breaks?

### Rollback (30 seconds)

1. Open `RogueDbContext.cs`
2. Remove the 3 column mappings you added
3. Save and rebuild

```csharp
// REMOVE THESE LINES:
modelBuilder.Entity<User>().Property(u => u.EmailId).HasColumnName("Email");
modelBuilder.Entity<User>().Property(u => u.Password).HasColumnName("PasswordHash");
modelBuilder.Entity<User>().Property(u => u.IsEnable).HasColumnName("IsActive");
```

### Common Issues

**Issue:** "Build fails with compilation error"

**Solution:** Check for typos in property names (EmailId, Password, IsEnable are case-sensitive)

---

**Issue:** "Login still fails after fix"

**Solution:** Verify database has correct column names:

```sql
-- Run in SQL Server Management Studio
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
  AND COLUMN_NAME IN ('Email', 'PasswordHash', 'IsActive', 'EmailId', 'Password', 'IsEnable');
```

**Expected Result:**
- ✅ Email (exists)
- ✅ PasswordHash (exists)
- ✅ IsActive (exists)
- ❌ EmailId (NOT exists)
- ❌ Password (NOT exists)
- ❌ IsEnable (NOT exists)

If old column names exist, database needs migration.

---

**Issue:** "Integration tests fail"

**Solution:** Check test database connection string points to SoloManager_Dev (not local test DB)

---

## Next Steps (After Fix Deployed)

### Recommended

1. **Add schema validation tests** (2 hours)
   - Prevent future property/column mismatches
   - See `docs/audits/ASP_NET_MVC_AUTHENTICATION_IMPACT_ANALYSIS.md` (FIX 3)

2. **Document API contract** (30 minutes)
   - Clarify EmailId vs Email naming convention
   - Update Swagger documentation

3. **Add E2E login tests** (4 hours)
   - Playwright tests for complete login flow
   - See `docs/audits/ASP_NET_MVC_AUTHENTICATION_IMPACT_ANALYSIS.md` (Phase 3)

### Optional

1. **Consider renaming C# properties** (16 hours)
   - EmailId → Email
   - Password → PasswordHash
   - IsEnable → IsActive
   - **WARNING:** Requires updating 91+ files
   - **BENEFIT:** Property names match database (clearer intent)

---

## Related Documentation

- **Full Analysis:** `docs/audits/ASP_NET_MVC_AUTHENTICATION_IMPACT_ANALYSIS.md`
- **Database Verification:** `.archive/plans/2025-11-16/DATABASE_ALIGNMENT_VERIFICATION_REPORT.md`
- **Master Plan:** `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md`

---

**Fix Priority:** 🔴 **CRITICAL** - Apply before next deployment
**Estimated Risk:** 🟢 **LOW** - Single configuration change, no API contract changes
**Rollback Risk:** 🟢 **LOW** - Simple revert if issues occur

**Created:** 2025-11-17
**Updated:** 2025-11-17
**Status:** ⚠️ **PENDING** - Awaiting deployment
