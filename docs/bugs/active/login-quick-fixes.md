# Login Database Issues - Quick Fix Guide

**Date**: 2025-11-17
**Severity**: Critical
**Estimated Fix Time**: 30 minutes

---

## IMMEDIATE ACTION REQUIRED

### Fix #1: Create Missing Index (CRITICAL - 30x Performance Gain)

**File**: Create new migration
**Command**:
```bash
dotnet ef migrations add AddIndexUserEmailId --project Rogue.API --startup-project Rogue.API
```

**Migration Content**:
```csharp
public partial class AddIndexUserEmailId : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
            CREATE NONCLUSTERED INDEX IX_User_EmailId
            ON dbo.[User] (EmailId)
            INCLUDE (Password, IsEnable, Status, FirstName, LastName, ProfilePhoto, LastLoginTime)
            WITH (ONLINE = ON, FILLFACTOR = 90);
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP INDEX IF EXISTS IX_User_EmailId ON dbo.[User];");
    }
}
```

**Apply Migration**:
```bash
dotnet ef database update --project Rogue.API --startup-project Rogue.API
```

**Expected Improvement**: Login time 300ms → 8-10ms

---

### Fix #2: Add Null Check for ApplicationConfiguration (CRITICAL)

**File**: `Rogue.API/Repository/UserRepo.cs`
**Line**: 2442-2461

**Current Code** (UNSAFE):
```csharp
var apthemecolor = await db.ApplicationConfiguration.FirstOrDefaultAsync(ct);

actcm.HeaderColor = apthemecolor.HeaderColor;  // NullReferenceException if null!
```

**Fixed Code**:
```csharp
var appConfig = await db.ApplicationConfiguration.FirstOrDefaultAsync(ct);

if (appConfig == null)
{
    _logger.LogError("ApplicationConfiguration table is empty - cannot complete login");
    response.Code = (int)HttpStatusCode.InternalServerError;
    response.Message = "Application configuration error. Please contact support.";
    return response;
}

string appconfigFullUrl = appConfig.LogoUrl == null
    ? "/images/NoImage103x52.png"
    : $"{_configuration.GetSection("BaseAPIURL").Value}{doc.GetImageURL(appConfig.LogoUrl, ImageTypeEnum.ApplicationconfigurationLogo)}";

actcm.HeaderColor = appConfig.HeaderColor;
actcm.HeaderIconColor = appConfig.HeaderIconColor;
actcm.MenuLinkColor = appConfig.MenuLinkColor;
actcm.MenuButtonColor = appConfig.MenuLinkColor;
actcm.MenuFontColor = appConfig.MenuFontColor;
actcm.ButtonFontColor = appConfig.ButtonFontColor;
actcm.NavigationLink = appConfig.NavigationLink;
actcm.ActionIconGrid = appConfig.ActionIconGrid;
actcm.PrimaryButtonColor = appConfig.PrimaryButtonColor;
actcm.PrimaryButtonHover = appConfig.PrimaryButtonHover;
actcm.SideMenuBackgroundColor = appConfig.SideMenuBackgroundColor;
```

---

### Fix #3: Eliminate Duplicate Query (HIGH PRIORITY)

**File**: `Rogue.API/Repository/UserRepo.cs`
**Lines**: 2442, 2445

**Current Code** (INEFFICIENT - 2 queries):
```csharp
string appconfiglogourl = (await db.ApplicationConfiguration.FirstOrDefaultAsync(ct))?.LogoUrl;
// ... lines 2443-2444 ...
var apthemecolor = await db.ApplicationConfiguration.FirstOrDefaultAsync(ct);
```

**Fixed Code** (1 query):
```csharp
var appConfig = await db.ApplicationConfiguration.FirstOrDefaultAsync(ct);

if (appConfig == null)
{
    // Handle error (see Fix #2)
}

string appconfigFullUrl = appConfig.LogoUrl == null
    ? "/images/NoImage103x52.png"
    : $"{_configuration.GetSection("BaseAPIURL").Value}{doc.GetImageURL(appConfig.LogoUrl, ImageTypeEnum.ApplicationconfigurationLogo)}";

actcm.HeaderColor = appConfig.HeaderColor;
// ... use appConfig for all properties
```

---

### Fix #4: Add Connection Retry Policy (HIGH PRIORITY)

**File**: `Rogue.API/Startup.cs`
**Line**: 60-61

**Current Code**:
```csharp
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
```

**Fixed Code**:
```csharp
services.AddDbContext<RogueDbContext>(options =>
    options.UseSqlServer(
        Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null
        )
    ));
```

---

## Database Verification Script

**Run this to verify database connectivity**:

```sql
-- 1. Verify database connection
SELECT DB_NAME() AS CurrentDatabase;

-- 2. Check User table exists
SELECT
    TABLE_SCHEMA,
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME = 'User';

-- 3. Verify User table schema
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
ORDER BY ORDINAL_POSITION;

-- 4. Check for existing indexes on User table
SELECT
    i.name AS IndexName,
    i.type_desc AS IndexType,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
    ic.is_included_column AS IsIncluded
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE i.object_id = OBJECT_ID('dbo.User')
ORDER BY i.name, ic.key_ordinal;

-- 5. Check if any users exist
SELECT
    COUNT(*) AS TotalUsers,
    SUM(CASE WHEN IsEnable = 1 AND Status = 1 THEN 1 ELSE 0 END) AS ActiveUsers
FROM dbo.[User];

-- 6. Check ApplicationConfiguration table
SELECT COUNT(*) AS ConfigRowCount
FROM dbo.ApplicationConfiguration;

-- 7. Test login query performance (BEFORE index)
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

SELECT
    ID, FirstName, LastName, EmailId, ProfilePhoto, LastLoginTime
FROM dbo.[User]
WHERE EmailId = 'test@example.com' -- Replace with actual email
  AND IsEnable = 1
  AND Status = 1;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;
```

---

## Testing Procedure

### Step 1: Verify Database Connection
```bash
# Use MCP tool to verify database
mssql: list_table
# Expected: 379 tables (368 dbo + 11 Scheduler)
```

### Step 2: Check User Table
```sql
SELECT TOP 1 * FROM dbo.[User] WHERE IsEnable = 1 AND Status = 1;
```

### Step 3: Apply Index Migration
```bash
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API"
dotnet ef migrations add AddIndexUserEmailId --project . --startup-project .
dotnet ef database update --project . --startup-project .
```

### Step 4: Test Login Performance
```bash
# Start API
dotnet run --urls "https://localhost:44365"

# Test login endpoint
curl -X POST https://localhost:44365/api/login \
  -H "Content-Type: application/json" \
  -d '{"EmailId":"test@example.com","Password":"test123"}'
```

### Step 5: Verify Improvements
```sql
-- Check index was created
SELECT name FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.User') AND name = 'IX_User_EmailId';

-- Test query performance (AFTER index)
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

SELECT
    ID, FirstName, LastName, EmailId, ProfilePhoto, LastLoginTime
FROM dbo.[User]
WHERE EmailId = 'test@example.com'
  AND IsEnable = 1
  AND Status = 1;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

-- Should show:
-- - Logical reads: ~2-3 (was 100+)
-- - Execution time: <10ms (was 300ms+)
```

---

## Rollback Plan

If issues occur after applying fixes:

### Rollback Migration
```bash
dotnet ef database update <PreviousMigrationName> --project Rogue.API --startup-project Rogue.API
```

### Manual Index Removal
```sql
DROP INDEX IF EXISTS IX_User_EmailId ON dbo.[User];
```

---

## Success Criteria

✅ **After Fixes Applied**:
- [ ] Login query executes in <10ms (check logs)
- [ ] No NullReferenceException errors (check logs)
- [ ] ApplicationConfiguration queried only once per login
- [ ] Connection retry policy handles transient failures
- [ ] 100 concurrent logins complete successfully

---

## Contact Information

**For Database Issues**: Contact DBA or use `sql-server-optimizer` agent
**For EF Core Issues**: Use `efcore-migration-specialist` agent
**For Async Issues**: Use `dotnet-async-specialist` agent

---

**Full Analysis**: `docs/bugs/active/login-database-analysis-2025-11-17.md`
