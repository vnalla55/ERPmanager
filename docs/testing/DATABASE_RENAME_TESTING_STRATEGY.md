# Database & Code Rename Refactoring Testing Strategy

**Project:** SoloManager
**Scope:** 8 database tables renamed + 8 columns renamed + 17+ stored procedures updated + 68+ code files affected
**Created:** 2025-11-15
**Status:** Ready for Implementation
**Testing Timeline:** 4-6 weeks total

---

## Executive Summary

This document provides a comprehensive testing strategy for a large-scale database refactoring affecting 8 tables and 8 columns across 68+ code files. The refactoring requires verification at four critical layers:

1. **Database Layer** - SQL schema and stored procedures
2. **Data Access Layer** - Entity Framework mappings and LINQ queries
3. **API Layer** - HTTP endpoints and response formats
4. **Integration Layer** - End-to-end user workflows

The strategy employs a phased approach with automated SQL validation, targeted integration tests, regression testing, and user acceptance testing (UAT).

---

## Phase 1: Pre-Deployment Validation (Week 1)

### 1.1 SQL Schema Verification

**Objective:** Confirm all table and column renames completed successfully.

**Execution Environment:** Development database (`SoloManager_Dev`)

#### SQL Verification Queries

Create a new SQL script file: `migration_verification_queries.sql`

```sql
-- ===================================================================
-- DATABASE RENAME VERIFICATION QUERIES
-- SoloManager Development Database
-- ===================================================================

-- 1. VERIFY TABLE RENAMES (Run before and after migration)
-- Expected: All 8 tables present with new names
SELECT
    TABLE_NAME,
    CREATED,
    MODIFIED
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'dbo'
AND TABLE_NAME IN (
    'NewTableName1',      -- Old: OldTableName1
    'NewTableName2',      -- Old: OldTableName2
    'NewTableName3',      -- Old: OldTableName3
    'NewTableName4',      -- Old: OldTableName4
    'NewTableName5',      -- Old: OldTableName5
    'NewTableName6',      -- Old: OldTableName6
    'NewTableName7',      -- Old: OldTableName7
    'NewTableName8'       -- Old: OldTableName8
)
ORDER BY TABLE_NAME;

-- 2. VERIFY OLD TABLES REMOVED (Should return 0 rows)
SELECT
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'dbo'
AND TABLE_NAME IN (
    'OldTableName1',
    'OldTableName2',
    'OldTableName3',
    'OldTableName4',
    'OldTableName5',
    'OldTableName6',
    'OldTableName7',
    'OldTableName8'
);

-- 3. VERIFY COLUMN RENAMES IN AFFECTED TABLES
-- Example: Table NewTableName1
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
AND TABLE_NAME = 'NewTableName1'
ORDER BY ORDINAL_POSITION;

-- 4. VERIFY NO OLD COLUMN NAMES EXIST (Should return 0 rows)
SELECT
    TABLE_NAME,
    COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
AND TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8')
AND COLUMN_NAME IN (
    'OldColumnName1',
    'OldColumnName2',
    'OldColumnName3',
    'OldColumnName4',
    'OldColumnName5',
    'OldColumnName6',
    'OldColumnName7',
    'OldColumnName8'
);

-- 5. VERIFY FOREIGN KEY RELATIONSHIPS
-- Check if FKs updated to reference new table names
SELECT
    CONSTRAINT_NAME,
    TABLE_NAME,
    REFERENCED_TABLE_NAME
FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
WHERE CONSTRAINT_SCHEMA = 'dbo'
AND TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8');

-- 6. VERIFY INDEX NAMES (Should reflect table renames)
SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc
FROM sys.indexes i
WHERE OBJECT_NAME(i.object_id) IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8');

-- 7. VERIFY DATA INTEGRITY (Row count checks)
SELECT
    'NewTableName1' AS TableName, COUNT(*) AS RowCount FROM NewTableName1
UNION ALL
SELECT 'NewTableName2', COUNT(*) FROM NewTableName2
UNION ALL
SELECT 'NewTableName3', COUNT(*) FROM NewTableName3
UNION ALL
SELECT 'NewTableName4', COUNT(*) FROM NewTableName4
UNION ALL
SELECT 'NewTableName5', COUNT(*) FROM NewTableName5
UNION ALL
SELECT 'NewTableName6', COUNT(*) FROM NewTableName6
UNION ALL
SELECT 'NewTableName7', COUNT(*) FROM NewTableName7
UNION ALL
SELECT 'NewTableName8', COUNT(*) FROM NewTableName8
ORDER BY TableName;

-- 8. VERIFY STORED PROCEDURE DEFINITIONS (Check for old column/table references)
-- Run after SP updates to find any remaining old names
SELECT
    ROUTINE_NAME,
    ROUTINE_TYPE,
    CREATED,
    LAST_ALTERED
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_SCHEMA = 'dbo'
AND ROUTINE_TYPE = 'PROCEDURE'
ORDER BY ROUTINE_NAME;

-- 9. STORED PROCEDURE SOURCE CODE CHECK
-- Search for old table names in SP code (should return 0 rows)
SELECT
    ROUTINE_NAME
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_SCHEMA = 'dbo'
AND ROUTINE_TYPE = 'PROCEDURE'
AND ROUTINE_DEFINITION LIKE '%OldTableName1%'
OR ROUTINE_DEFINITION LIKE '%OldTableName2%'
OR ROUTINE_DEFINITION LIKE '%OldColumnName1%';

-- 10. VIEWS DEFINITION CHECK (If applicable)
SELECT
    TABLE_NAME,
    VIEW_DEFINITION
FROM INFORMATION_SCHEMA.VIEWS
WHERE TABLE_SCHEMA = 'dbo'
ORDER BY TABLE_NAME;

-- 11. TRIGGERS CHECK (Verify they reference new names)
SELECT
    name AS TriggerName,
    parent_class_desc,
    OBJECT_NAME(parent_id) AS ParentTable,
    is_disabled
FROM sys.triggers
WHERE parent_class = 1; -- 1 = Object/Table

-- 12. CONSTRAINTS CHECK
SELECT
    CONSTRAINT_NAME,
    TABLE_NAME,
    CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_SCHEMA = 'dbo'
AND TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8')
ORDER BY TABLE_NAME, CONSTRAINT_TYPE;

-- 13. COMPARE DATA BEFORE/AFTER (Run pre-migration to capture baseline)
-- Run post-migration to verify data integrity
SELECT
    'NewTableName1' AS TableName,
    SUM(CASE WHEN NewColumnName1 IS NULL THEN 1 ELSE 0 END) AS NullCount,
    SUM(CASE WHEN NewColumnName1 = 0 THEN 1 ELSE 0 END) AS ZeroCount,
    COUNT(*) AS TotalCount
FROM NewTableName1;

-- 14. CHECK FOR ORPHANED FOREIGN KEYS
SELECT
    nFK.name AS FK_Name,
    OBJECT_NAME(nFK.parent_object_id) AS Table_Name,
    COL_NAME(nFKC.parent_object_id, nFKC.parent_column_id) AS Column_Name,
    OBJECT_NAME(nFK.referenced_object_id) AS Referenced_Table,
    COL_NAME(nFKC.referenced_object_id, nFKC.referenced_column_id) AS Referenced_Column
FROM sys.foreign_keys nFK
INNER JOIN sys.foreign_key_columns nFKC ON nFK.object_id = nFKC.constraint_object_id
WHERE OBJECT_NAME(nFK.parent_object_id) IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8');
```

**Verification Checklist:**

- [ ] All 8 table renames confirmed (new names present in schema)
- [ ] Old table names completely removed from database
- [ ] All 8 column renames confirmed in affected tables
- [ ] Old column names completely removed from schema
- [ ] Foreign key relationships updated to new table names
- [ ] Primary and unique key constraints intact
- [ ] Check constraints still functional
- [ ] Default values preserved
- [ ] Table and column comments/metadata updated
- [ ] Data integrity maintained (row counts match expected baseline)
- [ ] No NULL constraint violations
- [ ] No foreign key constraint violations after rename

**Time Estimate:** 30-45 minutes

---

### 1.2 Entity Framework Model Verification

**Objective:** Confirm EF Core models match renamed database schema.

**Files to Review:**

1. **DbContext File** - `RogueDbContext.cs`
   - Verify all DbSet<> properties match new table names
   - Check all entity configurations use new column names

2. **Entity Model Files** - `Rogue.Common/DBModels/`
   ```csharp
   // BEFORE
   public class OldTableName1
   {
       public int OldColumnName1 { get; set; }
   }

   // AFTER
   public class NewTableName1
   {
       public int NewColumnName1 { get; set; }
   }
   ```

3. **Fluent API Configurations** - Review all `HasColumnName()` mappings

**Verification Queries:**

```bash
# Check for compilation errors
dotnet build Rogue.Common.csproj

# Verify EF models can be reflected
dotnet ef dbcontext info --project Rogue.API
```

**EF Migration Check:**

```bash
# List pending migrations (should be empty after application)
dotnet ef migrations list --project Rogue.API

# If migrations exist, verify they match schema changes:
dotnet ef migrations script LastAppliedMigration --project Rogue.API
```

**Verification Checklist:**

- [ ] All model classes renamed to match table names
- [ ] All model properties renamed to match column names
- [ ] DbContext DbSet<> properties use correct names
- [ ] Entity configurations (Fluent API) reference new column names
- [ ] No `[Column("OldName")]` attributes referencing old column names
- [ ] No `[Table("OldName")]` attributes referencing old table names
- [ ] Entity relationships intact (ForeignKey attributes updated)
- [ ] Value converters use correct property names
- [ ] Project builds without errors
- [ ] EF Core can instantiate DbContext successfully

**Time Estimate:** 1-1.5 hours

---

### 1.3 Code File LINQ Query Validation

**Objective:** Verify all 556+ LINQ column references updated correctly.

**Automated Search:** Use IDE find-and-replace with verification

**Search Strategy:**

```
IDE: Visual Studio Code / Visual Studio
Tool: Find and Replace with Regular Expressions

Search Patterns to Verify:
Pattern 1: x.OldColumnName  → Should not match any results
Pattern 2: x.NewColumnName  → Should match expected counts
Pattern 3: ".OldColumnName" → String queries (if any)
Pattern 4: "[OldColumnName]" → SQL-in-string references
```

**Critical Code Files to Review (Repositories):**

```
Rogue.API/Repository/
├── [OldTableName1]Repo.cs          → [NewTableName1]Repo.cs
├── [OldTableName2]Repo.cs          → [NewTableName2]Repo.cs
├── [OldTableName3]Repo.cs          → [NewTableName3]Repo.cs
├── [OldTableName4]Repo.cs          → [NewTableName4]Repo.cs
├── [OldTableName5]Repo.cs          → [NewTableName5]Repo.cs
├── [OldTableName6]Repo.cs          → [NewTableName6]Repo.cs
├── [OldTableName7]Repo.cs          → [NewTableName7]Repo.cs
└── [OldTableName8]Repo.cs          → [NewTableName8]Repo.cs
```

**Code Review Checklist (per repository file):**

- [ ] Class name matches new table name
- [ ] All LINQ queries use DbSet for new table name
- [ ] All column selections use new column names
- [ ] All `.Where()` clauses reference new column names
- [ ] All `.OrderBy()` calls use new column names
- [ ] All `.Select()` projections map to new column names
- [ ] All `.GroupBy()` groupings use new column names
- [ ] All `.Include()` related entity loads updated (if renamed)
- [ ] No hardcoded column names in string queries
- [ ] Comment documentation updated with new names

**Test Query Creation:**

Create smoke test file: `Rogue.API/Repository/Tests/RenameVerificationTests.cs`

```csharp
[TestClass]
public class RenameVerificationTests
{
    private RogueDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        // Initialize test database context
        _context = new RogueDbContext(GetTestOptions());
    }

    // Test each renamed repository for basic functionality
    [TestMethod]
    public void NewTableName1Repo_CanFetchAllRecords()
    {
        var repo = new NewTableName1Repo(_context);
        var results = repo.GetAllAsync().Result;
        Assert.IsNotNull(results);
        Assert.IsInstanceOfType(results, typeof(IEnumerable<NewTableName1>));
    }

    [TestMethod]
    public void NewTableName1Repo_CanFilterByNewColumnName1()
    {
        var repo = new NewTableName1Repo(_context);
        // Test LINQ compilation and execution
        var results = repo.GetAsync(x => x.NewColumnName1 > 0).Result;
        Assert.IsNotNull(results);
    }

    // Repeat for all 8 renamed tables
}
```

**Time Estimate:** 2-3 hours

---

## Phase 2: Data Access Layer Testing (Week 2)

### 2.1 Repository Integration Tests

**Objective:** Verify all renamed repositories function correctly with updated schema.

**Test Framework:** xUnit + Moq + EF Core InMemory

**Test Project Structure:**

```
Rogue.API.Tests/
├── Repository/
│   ├── NewTableName1RepoTests.cs
│   ├── NewTableName2RepoTests.cs
│   ├── NewTableName3RepoTests.cs
│   ├── NewTableName4RepoTests.cs
│   ├── NewTableName5RepoTests.cs
│   ├── NewTableName6RepoTests.cs
│   ├── NewTableName7RepoTests.cs
│   ├── NewTableName8RepoTests.cs
│   └── RepositoryTestFixture.cs
├── Data/
│   └── TestDataSeeds.cs
└── Fixtures/
    └── DatabaseFixture.cs
```

**Sample Test Class:**

```csharp
// File: Rogue.API.Tests/Repository/NewTableName1RepoTests.cs

using Xunit;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;

public class NewTableName1RepoTests : IDisposable
{
    private readonly RogueDbContext _context;
    private readonly NewTableName1Repo _repository;

    public NewTableName1RepoTests()
    {
        var options = new DbContextOptionsBuilder<RogueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new RogueDbContext(options);
        _repository = new NewTableName1Repo(_context);
    }

    #region SELECT Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllRecords()
    {
        // Arrange - Seed test data with new column names
        var testData = new List<NewTableName1>
        {
            new NewTableName1 { Id = 1, NewColumnName1 = "Value1", NewColumnName2 = 100 },
            new NewTableName1 { Id = 2, NewColumnName1 = "Value2", NewColumnName2 = 200 },
            new NewTableName1 { Id = 3, NewColumnName1 = "Value3", NewColumnName2 = 300 }
        };

        _context.NewTableName1.AddRange(testData);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains(result, x => x.NewColumnName1 == "Value1");
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectRecord()
    {
        // Arrange
        var entity = new NewTableName1 { Id = 1, NewColumnName1 = "Test", NewColumnName2 = 50 };
        _context.NewTableName1.Add(entity);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test", result.NewColumnName1);
    }

    [Fact]
    public async Task GetAsync_WithPredicate_FiltersCorrectly()
    {
        // Arrange
        var testData = new List<NewTableName1>
        {
            new NewTableName1 { Id = 1, NewColumnName2 = 100 },
            new NewTableName1 { Id = 2, NewColumnName2 = 200 },
            new NewTableName1 { Id = 3, NewColumnName2 = 300 }
        };

        _context.NewTableName1.AddRange(testData);
        await _context.SaveChangesAsync();

        // Act - Filter by new column name
        var result = await _repository.GetAsync(x => x.NewColumnName2 > 150);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, x => Assert.True(x.NewColumnName2 > 150));
    }

    #endregion

    #region INSERT Tests

    [Fact]
    public async Task AddAsync_InsertsNewRecord()
    {
        // Arrange
        var newEntity = new NewTableName1 { NewColumnName1 = "New", NewColumnName2 = 999 };

        // Act
        var result = await _repository.AddAsync(newEntity);
        await _context.SaveChangesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result.NewColumnName1);

        // Verify in database
        var dbRecord = await _context.NewTableName1
            .FirstOrDefaultAsync(x => x.NewColumnName1 == "New");
        Assert.NotNull(dbRecord);
    }

    [Fact]
    public async Task AddRangeAsync_InsertsMultipleRecords()
    {
        // Arrange
        var entities = new List<NewTableName1>
        {
            new NewTableName1 { NewColumnName1 = "Bulk1", NewColumnName2 = 1 },
            new NewTableName1 { NewColumnName1 = "Bulk2", NewColumnName2 = 2 },
            new NewTableName1 { NewColumnName1 = "Bulk3", NewColumnName2 = 3 }
        };

        // Act
        await _repository.AddRangeAsync(entities);
        await _context.SaveChangesAsync();

        // Assert
        var count = _context.NewTableName1.Count();
        Assert.Equal(3, count);
    }

    #endregion

    #region UPDATE Tests

    [Fact]
    public async Task UpdateAsync_ModifiesRecord()
    {
        // Arrange
        var entity = new NewTableName1 { Id = 1, NewColumnName1 = "Original", NewColumnName2 = 100 };
        _context.NewTableName1.Add(entity);
        await _context.SaveChangesAsync();

        // Act
        entity.NewColumnName1 = "Updated";
        entity.NewColumnName2 = 200;
        await _repository.UpdateAsync(entity);
        await _context.SaveChangesAsync();

        // Assert
        var updated = await _repository.GetByIdAsync(1);
        Assert.Equal("Updated", updated.NewColumnName1);
        Assert.Equal(200, updated.NewColumnName2);
    }

    #endregion

    #region DELETE Tests

    [Fact]
    public async Task DeleteAsync_RemovesRecord()
    {
        // Arrange
        var entity = new NewTableName1 { Id = 1, NewColumnName1 = "ToDelete", NewColumnName2 = 100 };
        _context.NewTableName1.Add(entity);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(entity);
        await _context.SaveChangesAsync();

        // Assert
        var result = await _repository.GetByIdAsync(1);
        Assert.Null(result);
    }

    #endregion

    #region RELATIONSHIP Tests

    [Fact]
    public async Task GetAsync_WithInclude_LoadsRelatedData()
    {
        // Arrange - if NewTableName1 has foreign keys to other tables
        // Seed both parent and child records

        // Act
        var result = await _repository.GetAsync(
            filter: x => x.Id == 1,
            include: new[] { nameof(NewTableName1.RelatedEntity) }
        );

        // Assert
        Assert.NotEmpty(result);
        Assert.NotNull(result.FirstOrDefault()?.RelatedEntity);
    }

    #endregion

    public void Dispose()
    {
        _context?.Dispose();
    }
}
```

**Test Coverage Requirements:**

For each of the 8 renamed repositories:

- [ ] SELECT all records - verify new column names mapped correctly
- [ ] SELECT by ID - verify primary key still functional
- [ ] SELECT with filter - verify WHERE clauses work with renamed columns
- [ ] SELECT with include - verify foreign keys intact
- [ ] INSERT single record - verify all columns accept data
- [ ] INSERT multiple records - verify bulk operations work
- [ ] UPDATE record - verify all columns updatable
- [ ] DELETE record - verify cascade rules work correctly
- [ ] Complex LINQ queries - verify joins, groups, aggregations
- [ ] Pagination - verify skip/take on renamed tables
- [ ] Sorting - verify OrderBy on renamed columns

**Time Estimate:** 4-5 hours (writing tests)

---

### 2.2 Stored Procedure Verification

**Objective:** Verify all 17+ stored procedures updated and functional.

**Stored Procedures Inventory:**

Create verification script: `stored_procedures_verification.sql`

```sql
-- ===================================================================
-- STORED PROCEDURE VERIFICATION
-- ===================================================================

-- 1. List all stored procedures that reference renamed tables
-- (Run after SPs updated to verify old names removed)
SELECT
    ROUTINE_NAME,
    ROUTINE_DEFINITION
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_SCHEMA = 'dbo'
AND ROUTINE_TYPE = 'PROCEDURE'
AND (
    ROUTINE_DEFINITION LIKE '%OldTableName1%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName2%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName3%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName4%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName5%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName6%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName7%'
    OR ROUTINE_DEFINITION LIKE '%OldTableName8%'
)
ORDER BY ROUTINE_NAME;

-- 2. Verify stored procedures can be executed
-- Example: sp_GetNewTableName1Records
EXEC sp_GetNewTableName1Records @NewColumnName1 = 'TestValue';

-- 3. Verify procedure outputs match expected schema
DECLARE @Result TABLE (
    Id INT,
    NewColumnName1 NVARCHAR(255),
    NewColumnName2 INT,
    CreatedDate DATETIME,
    ModifiedDate DATETIME
);

INSERT INTO @Result
EXEC sp_GetNewTableName1Records @NewColumnName1 = '%';

SELECT * FROM @Result;

-- 4. Check procedure execution plans for issues
-- (Run in SQL Server Management Studio)
SET STATISTICS IO ON;
EXEC sp_GetNewTableName1Records @NewColumnName1 = 'Test';
SET STATISTICS IO OFF;

-- 5. Verify procedure permissions intact
SELECT
    p.name AS ProcedureName,
    u.name AS PrincipalName,
    pr.permission_name AS PermissionType
FROM sys.procedures p
LEFT JOIN sys.database_permissions pr ON pr.major_id = p.object_id
LEFT JOIN sys.database_principals u ON u.principal_id = pr.grantee_principal_id
WHERE p.schema_id = SCHEMA_ID('dbo');
```

**Manual Testing for Each SP:**

```csharp
// File: Rogue.API.Tests/StoredProcedure/StoredProcedureTests.cs

[TestClass]
public class StoredProcedureVerificationTests
{
    private readonly RogueDbContext _context;

    [TestMethod]
    public void sp_GetNewTableName1Records_ExecutesSuccessfully()
    {
        // Arrange
        var parameter = new SqlParameter("@NewColumnName1", "TestValue");

        // Act
        var results = _context.NewTableName1
            .FromSqlRaw("EXEC sp_GetNewTableName1Records @NewColumnName1", parameter)
            .ToList();

        // Assert
        Assert.IsNotNull(results);
        // Verify column names in result set
        Assert.IsTrue(results.All(r => r.NewColumnName1 != null));
    }

    [TestMethod]
    public void sp_InsertNewTableName1_InsertsRecord()
    {
        // Arrange
        var parameters = new[]
        {
            new SqlParameter("@NewColumnName1", "InsertTest"),
            new SqlParameter("@NewColumnName2", 500),
            new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output }
        };

        // Act
        _context.Database.ExecuteSqlRaw(
            "EXEC sp_InsertNewTableName1 @NewColumnName1, @NewColumnName2, @Result OUTPUT",
            parameters
        );

        // Assert
        var newId = (int)parameters.Last().Value;
        Assert.IsTrue(newId > 0);

        // Verify insert
        var record = _context.NewTableName1.FirstOrDefault(x => x.Id == newId);
        Assert.IsNotNull(record);
    }

    [TestMethod]
    public void sp_UpdateNewTableName1_UpdatesRecord()
    {
        // Arrange
        var id = 1;
        var newValue = "UpdatedValue";
        var parameters = new[]
        {
            new SqlParameter("@Id", id),
            new SqlParameter("@NewColumnName1", newValue)
        };

        // Act
        _context.Database.ExecuteSqlRaw(
            "EXEC sp_UpdateNewTableName1 @Id, @NewColumnName1",
            parameters
        );

        // Assert
        var updated = _context.NewTableName1.Find(id);
        Assert.NotNull(updated);
        Assert.AreEqual(newValue, updated.NewColumnName1);
    }

    [TestMethod]
    public void sp_DeleteNewTableName1_DeletesRecord()
    {
        // Arrange
        var id = 1;
        var beforeCount = _context.NewTableName1.Count();

        // Act
        _context.Database.ExecuteSqlRaw(
            "EXEC sp_DeleteNewTableName1 @Id",
            new SqlParameter("@Id", id)
        );

        // Assert
        var afterCount = _context.NewTableName1.Count();
        Assert.IsTrue(afterCount < beforeCount);
    }
}
```

**SP Test Execution Checklist:**

For each of the 17+ stored procedures:
- [ ] Can execute without syntax errors
- [ ] Returns expected columns
- [ ] Parameters bind correctly
- [ ] Output parameters populated correctly
- [ ] Handles NULL parameters gracefully
- [ ] Error handling works (try-catch in SP)
- [ ] Permissions set correctly (EXECUTE granted to app role)
- [ ] Performance acceptable (< 2 seconds for typical calls)
- [ ] Logging/audit triggers still fire if applicable
- [ ] Transactions handled correctly

**Time Estimate:** 3-4 hours

---

## Phase 3: API Layer Testing (Week 3)

### 3.1 API Endpoint Smoke Tests

**Objective:** Verify renamed repositories accessible through API without errors.

**Test Framework:** xUnit + HttpClient

**API Endpoints to Test:**

```
POST   /api/NewTableName1              - Create
GET    /api/NewTableName1              - List all
GET    /api/NewTableName1/{id}         - Get by ID
PUT    /api/NewTableName1/{id}         - Update
DELETE /api/NewTableName1/{id}         - Delete
GET    /api/NewTableName1/filter       - Advanced filtering

(Repeat for all 8 renamed tables)
```

**Test Implementation:**

```csharp
// File: Rogue.API.Tests/Integration/NewTableName1ControllerTests.cs

using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Rogue.API.Controllers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;

[Collection("NewTableName1Controller Tests")]
public class NewTableName1ControllerTests
{
    private readonly Mock<INewTableName1Repo> _mockRepo;
    private readonly NewTableName1Controller _controller;

    public NewTableName1ControllerTests()
    {
        _mockRepo = new Mock<INewTableName1Repo>();
        _controller = new NewTableName1Controller(_mockRepo.Object);
    }

    #region GET Tests

    [Fact]
    public async Task GetAll_ReturnsOkResultWithItems()
    {
        // Arrange
        var testData = new List<NewTableName1>
        {
            new NewTableName1 { Id = 1, NewColumnName1 = "Test1", NewColumnName2 = 100 },
            new NewTableName1 { Id = 2, NewColumnName1 = "Test2", NewColumnName2 = 200 }
        };

        _mockRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(testData);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedItems = Assert.IsAssignableFrom<List<NewTableName1>>(okResult.Value);
        Assert.Equal(2, returnedItems.Count);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListWhenNoRecords()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<NewTableName1>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedItems = Assert.IsAssignableFrom<List<NewTableName1>>(okResult.Value);
        Assert.Empty(returnedItems);
    }

    [Fact]
    public async Task GetById_ReturnsOkResultWithItem()
    {
        // Arrange
        var testItem = new NewTableName1 { Id = 1, NewColumnName1 = "Test", NewColumnName2 = 100 };

        _mockRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(testItem);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedItem = Assert.IsType<NewTableName1>(okResult.Value);
        Assert.Equal("Test", returnedItem.NewColumnName1);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenIdDoesNotExist()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((NewTableName1)null);

        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region POST Tests

    [Fact]
    public async Task Create_ReturnsCreatedAtActionWithNewItem()
    {
        // Arrange
        var newItem = new NewTableName1 { NewColumnName1 = "New", NewColumnName2 = 500 };
        var createdItem = new NewTableName1 { Id = 1, NewColumnName1 = "New", NewColumnName2 = 500 };

        _mockRepo.Setup(r => r.AddAsync(It.IsAny<NewTableName1>()))
            .ReturnsAsync(createdItem);

        // Act
        var result = await _controller.Create(newItem);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
        Assert.Equal(1, ((NewTableName1)createdResult.Value).Id);
    }

    [Fact]
    public async Task Create_ReturnsBadRequestWhenItemInvalid()
    {
        // Arrange
        NewTableName1 nullItem = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _controller.Create(nullItem)
        );
    }

    #endregion

    #region PUT Tests

    [Fact]
    public async Task Update_ReturnsNoContentWhenSuccessful()
    {
        // Arrange
        var itemToUpdate = new NewTableName1 { Id = 1, NewColumnName1 = "Updated", NewColumnName2 = 600 };

        _mockRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(itemToUpdate);

        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<NewTableName1>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(1, itemToUpdate);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockRepo.Verify(r => r.UpdateAsync(itemToUpdate), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenIdDoesNotExist()
    {
        // Arrange
        var itemToUpdate = new NewTableName1 { Id = 999, NewColumnName1 = "Updated" };

        _mockRepo.Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((NewTableName1)null);

        // Act
        var result = await _controller.Update(999, itemToUpdate);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region DELETE Tests

    [Fact]
    public async Task Delete_ReturnsNoContentWhenSuccessful()
    {
        // Arrange
        var itemToDelete = new NewTableName1 { Id = 1, NewColumnName1 = "Delete" };

        _mockRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(itemToDelete);

        _mockRepo.Setup(r => r.DeleteAsync(It.IsAny<NewTableName1>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _mockRepo.Verify(r => r.DeleteAsync(itemToDelete), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundWhenIdDoesNotExist()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((NewTableName1)null);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion
}
```

**API Test Coverage Checklist:**

For each of the 8 renamed tables:
- [ ] GET all - returns 200 with list
- [ ] GET all - empty list handled
- [ ] GET by ID - returns 200 with single item
- [ ] GET by ID - returns 404 when not found
- [ ] GET with filter - correct columns used in where clause
- [ ] POST create - returns 201 with location header
- [ ] POST create - validates all required columns
- [ ] POST create - returns 400 for invalid data
- [ ] PUT update - returns 204 no content
- [ ] PUT update - updates all columns correctly
- [ ] PUT update - returns 404 when not found
- [ ] DELETE - returns 204 no content
- [ ] DELETE - returns 404 when not found
- [ ] Response models use correct column names

**Time Estimate:** 3-4 hours

---

### 3.2 Response Model Verification

**Objective:** Verify DTOs/ViewModels use renamed column names.

**Files to Check:**

```
Rogue.Common/Models/
├── NewTableName1ViewModel.cs
├── NewTableName2ViewModel.cs
├── NewTableName3ViewModel.cs
├── NewTableName4ViewModel.cs
├── NewTableName5ViewModel.cs
├── NewTableName6ViewModel.cs
├── NewTableName7ViewModel.cs
└── NewTableName8ViewModel.cs
```

**Verification:**

```csharp
// BEFORE
public class OldTableName1ViewModel
{
    public int OldColumnName1 { get; set; }
    public string OldColumnName2 { get; set; }
}

// AFTER
public class NewTableName1ViewModel
{
    public int NewColumnName1 { get; set; }
    public string NewColumnName2 { get; set; }
}
```

**AutoMapper Configuration Check:**

```csharp
// Verify mappings in MappingProfile or AutoMapperConfig
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Ensure mappings reference new model names
        CreateMap<NewTableName1, NewTableName1ViewModel>()
            .ForMember(dest => dest.NewColumnName1, opt => opt.MapFrom(src => src.NewColumnName1))
            .ForMember(dest => dest.NewColumnName2, opt => opt.MapFrom(src => src.NewColumnName2));

        // Old mapping should be removed
        // CreateMap<OldTableName1, OldTableName1ViewModel>().ReverseMap();
    }
}
```

**Serialization Test:**

```csharp
[TestMethod]
public void NewTableName1_SerializesCorrectly()
{
    // Arrange
    var model = new NewTableName1ViewModel
    {
        NewColumnName1 = 123,
        NewColumnName2 = "TestValue"
    };

    // Act
    var json = JsonSerializer.Serialize(model);
    var deserialized = JsonSerializer.Deserialize<NewTableName1ViewModel>(json);

    // Assert
    Assert.AreEqual(model.NewColumnName1, deserialized.NewColumnName1);
    Assert.AreEqual(model.NewColumnName2, deserialized.NewColumnName2);
}
```

**Time Estimate:** 1-2 hours

---

## Phase 4: End-to-End Testing (Weeks 4-5)

### 4.1 Critical User Workflows

**Objective:** Verify complete user workflows function end-to-end.

**Identify Critical Workflows:** (Requires domain knowledge - examples provided)

```
WORKFLOW 1: Project Management Flow
├── Create project (affects Project table)
├── Add job tickets to project (affects JobTicket table)
├── Assign equipment/resources (affects related tables)
├── Generate invoice (aggregates renamed tables)
└── Verify invoice contains correct renamed columns

WORKFLOW 2: Financial Operations Flow
├── Create purchase order (affects PurchaseOrder table)
├── Record vendor invoice (affects Invoice table)
├── Match PO to invoice (joins renamed tables)
├── Generate payment (aggregates renamed columns)
└── Verify payment calculations correct

WORKFLOW 3: Asset Management Flow
├── Register asset (affects Asset/Equipment table)
├── Assign asset to project (affects Assignment table)
├── Track asset movement (audit tables with renamed columns)
├── Generate asset report (aggregates renamed columns)
└── Verify report accuracy

WORKFLOW 4: Employee Management Flow
├── Onboard employee (affects Employee table)
├── Assign to project (affects EmployeeAssignment table)
├── Clock time (affects TimeTracking table)
├── Generate payroll (aggregates renamed columns)
└── Verify payroll calculations correct
```

**End-to-End Test Template:**

```csharp
// File: Rogue.API.Tests/EndToEnd/ProjectManagementWorkflowTests.cs

[TestClass]
public class ProjectManagementWorkflowTests
{
    private IServiceProvider _serviceProvider;
    private RogueDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        var services = new ServiceCollection()
            .AddDbContext<RogueDbContext>(options =>
                options.UseSqlServer(GetTestConnectionString()))
            .AddScoped<INewTableName1Repo, NewTableName1Repo>()
            .AddScoped<INewTableName2Repo, NewTableName2Repo>()
            // ... register other repos
            .BuildServiceProvider();

        _serviceProvider = services;
        _context = services.GetRequiredService<RogueDbContext>();
    }

    [TestMethod]
    public async Task ProjectCreationToInvoiceGeneration_WorksEndToEnd()
    {
        // ARRANGE: Setup test data
        var projectRepo = _serviceProvider.GetRequiredService<IProjectRepo>();
        var jobTicketRepo = _serviceProvider.GetRequiredService<IJobTicketRepo>();
        var invoiceRepo = _serviceProvider.GetRequiredService<IInvoiceRepo>();

        // ACT: Step 1 - Create Project (uses renamed table/columns)
        var newProject = new Project
        {
            ProjectName = "Test Project",
            ProjectCode = "TP001",
            // ... populate with new column names
        };
        var createdProject = await projectRepo.AddAsync(newProject);

        // ACT: Step 2 - Add Job Ticket
        var jobTicket = new JobTicket
        {
            ProjectId = createdProject.Id,
            TicketNumber = "JT001",
            // ... use new column names
        };
        var createdTicket = await jobTicketRepo.AddAsync(jobTicket);

        // ACT: Step 3 - Generate Invoice
        var invoice = new Invoice
        {
            ProjectId = createdProject.Id,
            InvoiceNumber = "INV001",
            InvoiceDate = DateTime.UtcNow,
            // ... reference renamed columns
        };
        var createdInvoice = await invoiceRepo.AddAsync(invoice);

        // ASSERT: Verify data integrity through workflow
        Assert.IsNotNull(createdProject.Id);
        Assert.IsNotNull(createdTicket.Id);
        Assert.IsNotNull(createdInvoice.Id);

        // ASSERT: Verify relationships work
        var retrievedProject = await projectRepo.GetByIdAsync(createdProject.Id);
        Assert.NotNull(retrievedProject);
        Assert.AreEqual("Test Project", retrievedProject.ProjectName);

        // ASSERT: Verify renamed columns contain correct data
        var retrievedTicket = await jobTicketRepo.GetByIdAsync(createdTicket.Id);
        Assert.NotNull(retrievedTicket);
        // Assert new column values...
    }

    [TestMethod]
    public async Task ComplexQuery_JoiningRenamedTables_ReturnsCorrectResults()
    {
        // Test that LINQ queries correctly join renamed tables
        var projectRepo = _serviceProvider.GetRequiredService<IProjectRepo>();

        // Query should use new table/column names internally
        var results = await projectRepo.GetAsync(
            filter: x => x.Status == "Active",
            include: new[] { "JobTickets", "Invoices" }
        );

        Assert.IsNotEmpty(results);
        Assert.All(results, proj =>
        {
            Assert.NotNull(proj.JobTickets);
            Assert.NotNull(proj.Invoices);
        });
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context?.Dispose();
        _serviceProvider?.Dispose();
    }
}
```

**Workflow Testing Checklist:**

For each critical workflow:
- [ ] All steps complete successfully
- [ ] Data persists correctly to renamed tables
- [ ] Renamed columns contain expected values
- [ ] Foreign key relationships work across renames
- [ ] Complex queries (joins, groups, aggregations) work
- [ ] Calculated/derived fields correct
- [ ] Audit trails update with correct column references
- [ ] Validations still enforce business rules
- [ ] Error handling works as expected
- [ ] Performance acceptable (< 5 seconds per workflow step)

**Time Estimate:** 5-6 hours

---

### 4.2 Regression Testing

**Objective:** Ensure refactoring didn't break existing functionality.

**Regression Test Suite:**

```csharp
// File: Rogue.API.Tests/Regression/RenameRegressionTests.cs

[TestClass]
public class RenameRegressionTests
{
    private RogueDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        // Initialize with test database containing renamed schema
        _context = GetTestDbContext();
    }

    #region Data Integrity Tests

    [TestMethod]
    public void ExistingData_StillAccessible_AfterRename()
    {
        // Arrange: Get baseline count before refactoring
        var baselineCount = _context.NewTableName1.Count();

        // Act: Query renamed table
        var results = _context.NewTableName1.ToList();

        // Assert: All records still present
        Assert.AreEqual(baselineCount, results.Count);
        Assert.IsTrue(results.All(r => r.NewColumnName1 != null || r.NewColumnName1 == null)); // Some may be null
    }

    [TestMethod]
    public void ForeignKeyRelationships_StillIntact_AfterRename()
    {
        // Verify FK constraints weren't broken
        var newTableName1Records = _context.NewTableName1.Include(x => x.RelatedEntity);

        foreach (var record in newTableName1Records)
        {
            if (record.RelatedEntityId.HasValue)
            {
                Assert.IsNotNull(record.RelatedEntity);
            }
        }
    }

    [TestMethod]
    public void Constraints_StillEnforced_AfterRename()
    {
        // Arrange
        var invalidRecord = new NewTableName1 { NewColumnName1 = null }; // If NOT NULL

        // Act & Assert - Should throw constraint violation
        Assert.ThrowsException<DbUpdateException>(() =>
        {
            _context.NewTableName1.Add(invalidRecord);
            _context.SaveChanges();
        });
    }

    #endregion

    #region Query Functionality Tests

    [TestMethod]
    public void SimpleSelect_StillWorks_AfterRename()
    {
        var results = _context.NewTableName1.Where(x => x.Id > 0).ToList();
        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void FilterQuery_StillWorks_OnRenamedColumns()
    {
        var results = _context.NewTableName1
            .Where(x => x.NewColumnName1 == "TestValue")
            .ToList();

        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void SortQuery_StillWorks_OnRenamedColumns()
    {
        var results = _context.NewTableName1
            .OrderBy(x => x.NewColumnName1)
            .ThenByDescending(x => x.NewColumnName2)
            .ToList();

        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void AggregateQuery_StillWorks_OnRenamedColumns()
    {
        var aggregates = _context.NewTableName1
            .GroupBy(x => x.NewColumnName1)
            .Select(g => new
            {
                Value = g.Key,
                Count = g.Count(),
                Sum = g.Sum(x => x.NewColumnName2)
            })
            .ToList();

        Assert.IsNotNull(aggregates);
    }

    [TestMethod]
    public void JoinQuery_StillWorks_BetweenRenamedTables()
    {
        var results = _context.NewTableName1
            .Join(
                _context.RelatedTable,
                nt1 => nt1.RelatedTableId,
                rt => rt.Id,
                (nt1, rt) => new { nt1, rt }
            )
            .ToList();

        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void GroupJoinQuery_StillWorks_WithRenamedTables()
    {
        var results = _context.RelatedTable
            .GroupJoin(
                _context.NewTableName1,
                rt => rt.Id,
                nt1 => nt1.RelatedTableId,
                (rt, nt1Group) => new
                {
                    Parent = rt,
                    Children = nt1Group.ToList()
                }
            )
            .ToList();

        Assert.IsNotNull(results);
    }

    #endregion

    #region Business Logic Tests

    [TestMethod]
    public void CalculatedProperties_StillWork_UsingRenamedColumns()
    {
        var record = _context.NewTableName1.FirstOrDefault();

        if (record != null)
        {
            // If model has calculated property like:
            // public decimal Total => (decimal)NewColumnName2 * UnitPrice;
            var total = record.Total;
            Assert.IsTrue(total >= 0);
        }
    }

    [TestMethod]
    public void DefaultValues_StillApplied_ToRenamedColumns()
    {
        // If NewColumnName3 has default value like GETDATE()
        var newRecord = new NewTableName1
        {
            NewColumnName1 = "Test",
            NewColumnName2 = 100
            // NewColumnName3 not explicitly set
        };

        _context.NewTableName1.Add(newRecord);
        _context.SaveChanges();

        var saved = _context.NewTableName1.Find(newRecord.Id);
        Assert.IsNotNull(saved.NewColumnName3); // Should have default value
    }

    #endregion

    [TestCleanup]
    public void Cleanup()
    {
        _context?.Dispose();
    }
}
```

**Regression Coverage:**

- [ ] All SELECT queries still return correct data
- [ ] WHERE filters use renamed columns correctly
- [ ] ORDER BY works on renamed columns
- [ ] GROUP BY aggregations correct
- [ ] JOINs between tables work
- [ ] COUNT/SUM/AVG functions work
- [ ] NULL handling still works
- [ ] Default values still apply
- [ ] CHECK constraints still enforce rules
- [ ] Foreign keys still prevent orphaned records
- [ ] Unique constraints still prevent duplicates
- [ ] Cascading deletes still work
- [ ] Triggers fire on renamed tables
- [ ] Permissions unchanged

**Time Estimate:** 4-5 hours

---

## Phase 5: User Acceptance Testing (Week 5-6)

### 5.1 UAT Test Cases

**Objective:** Verify renamed system works from end-user perspective.

**UAT Test Plan Template:**

```
TEST CASE: UT-001
Title: Create Project and View Details
Preconditions: User logged in, has Create Project permission
Steps:
  1. Navigate to Projects page
  2. Click "Create New Project"
  3. Fill form: Project Name, Code, Location, etc.
  4. Click Save
  5. View project details page
Expected Results:
  - Project created successfully
  - Details display all renamed columns correctly
  - No validation errors
  - Database saved with correct structure
Actual Results: [UAT tester fills in]
Pass/Fail: [UAT tester selects]
Bugs Found: [If any]

TEST CASE: UT-002
Title: Create Invoice and Verify Line Items
Preconditions: Project exists with job tickets
Steps:
  1. Navigate to Invoices
  2. Click "Create New Invoice"
  3. Select project (uses renamed Project table)
  4. Verify job tickets load (uses renamed JobTicket table)
  5. Review total amount (aggregates renamed columns)
  6. Click Submit
Expected Results:
  - Invoice created
  - All line items show with correct descriptions
  - Total amount calculated correctly
  - Email sent with invoice details
Actual Results: [UAT tester fills in]
Pass/Fail: [UAT tester selects]
Bugs Found: [If any]

TEST CASE: UT-003
Title: Generate Financial Report
Preconditions: Multiple projects with invoices exist
Steps:
  1. Navigate to Reports > Financial
  2. Select date range
  3. Click "Generate Report"
  4. Review report columns and data
Expected Results:
  - Report generates without errors
  - All columns display renamed field names
  - Data aggregations correct
  - Export to PDF works
Actual Results: [UAT tester fills in]
Pass/Fail: [UAT tester selects]
Bugs Found: [If any]
```

**UAT Execution Checklist:**

- [ ] Test cases prepared and documented
- [ ] UAT environment prepared with renamed schema
- [ ] Test data seeded with realistic scenarios
- [ ] UAT team trained on changes
- [ ] All critical workflows tested by business users
- [ ] Form validation messages show correct field names
- [ ] Reports display renamed columns
- [ ] Email templates reference correct columns
- [ ] Export functions (PDF, Excel) work correctly
- [ ] Error messages reference correct column names
- [ ] Help documentation updated
- [ ] All UAT findings documented
- [ ] Critical issues resolved
- [ ] Regression issues identified

**Time Estimate:** 5-10 hours (UAT tester dependent)

---

## Phase 6: Performance & Stress Testing (Week 6)

### 6.1 Performance Baseline

**Objective:** Ensure renamed schema performs as well as original.

**Performance Test Queries:**

```sql
-- Run baseline tests on BOTH old and new schema to compare

-- 1. Simple SELECT Performance
SET STATISTICS TIME ON
SET STATISTICS IO ON

SELECT * FROM NewTableName1 WHERE Id > 0;

SET STATISTICS TIME OFF
SET STATISTICS IO OFF

-- Record: Execution time, logical reads, physical reads

-- 2. FILTER Performance (on renamed column)
SET STATISTICS TIME ON

SELECT * FROM NewTableName1
WHERE NewColumnName1 = 'TestValue'
AND NewColumnName2 > 100;

SET STATISTICS TIME OFF

-- 3. AGGREGATE Performance
SET STATISTICS TIME ON

SELECT
    NewColumnName1,
    COUNT(*) AS Count,
    SUM(NewColumnName2) AS Total,
    AVG(NewColumnName2) AS Average
FROM NewTableName1
GROUP BY NewColumnName1;

SET STATISTICS TIME OFF

-- 4. JOIN Performance (multi-table)
SET STATISTICS TIME ON

SELECT
    nt1.Id,
    nt1.NewColumnName1,
    rt.RelatedValue,
    nt3.AdditionalInfo
FROM NewTableName1 nt1
INNER JOIN RelatedTable rt ON nt1.RelatedTableId = rt.Id
LEFT JOIN NewTableName3 nt3 ON nt1.Id = nt3.ParentId
WHERE nt1.Status = 'Active';

SET STATISTICS TIME OFF

-- 5. Sorting + Paging
SET STATISTICS TIME ON

SELECT * FROM NewTableName1
ORDER BY NewColumnName1
OFFSET 0 ROWS FETCH NEXT 50 ROWS ONLY;

SET STATISTICS TIME OFF
```

**Performance Benchmarking:**

```csharp
// File: Rogue.API.Tests/Performance/QueryPerformanceTests.cs

[TestClass]
public class QueryPerformanceTests
{
    private RogueDbContext _context;
    private const int ACCEPTABLE_EXECUTION_TIME_MS = 2000;

    [TestInitialize]
    public void Setup()
    {
        _context = GetTestDbContext();
        // Ensure test data exists
        SeedPerformanceTestData();
    }

    [TestMethod]
    public void GetAll_NewTableName1_PerformanceAcceptable()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();

        var results = _context.NewTableName1
            .Where(x => x.Status == "Active")
            .ToList();

        watch.Stop();

        Assert.IsTrue(watch.ElapsedMilliseconds < ACCEPTABLE_EXECUTION_TIME_MS,
            $"Query took {watch.ElapsedMilliseconds}ms, exceeds limit of {ACCEPTABLE_EXECUTION_TIME_MS}ms");
        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void ComplexQuery_MultipleJoins_PerformanceAcceptable()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();

        var results = _context.NewTableName1
            .Include(x => x.RelatedTable)
            .Include(x => x.NewTableName2)
            .Where(x => x.CreatedDate >= DateTime.UtcNow.AddMonths(-1))
            .OrderByDescending(x => x.CreatedDate)
            .Take(100)
            .ToList();

        watch.Stop();

        Assert.IsTrue(watch.ElapsedMilliseconds < ACCEPTABLE_EXECUTION_TIME_MS);
        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void AggregateQuery_Grouping_PerformanceAcceptable()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();

        var results = _context.NewTableName1
            .GroupBy(x => x.NewColumnName1)
            .Select(g => new
            {
                Value = g.Key,
                Count = g.Count(),
                Total = g.Sum(x => (decimal?)x.NewColumnName2) ?? 0
            })
            .Where(r => r.Count > 0)
            .OrderByDescending(r => r.Total)
            .ToList();

        watch.Stop();

        Assert.IsTrue(watch.ElapsedMilliseconds < ACCEPTABLE_EXECUTION_TIME_MS);
    }

    private void SeedPerformanceTestData()
    {
        // Generate 10,000 test records for performance testing
        var records = new List<NewTableName1>();
        for (int i = 0; i < 10000; i++)
        {
            records.Add(new NewTableName1
            {
                NewColumnName1 = $"Value{i % 100}",
                NewColumnName2 = i % 1000,
                Status = i % 10 == 0 ? "Inactive" : "Active",
                CreatedDate = DateTime.UtcNow.AddDays(-(i % 365))
            });
        }

        _context.NewTableName1.AddRange(records);
        _context.SaveChanges();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context?.Dispose();
    }
}
```

**Performance Acceptance Criteria:**

- [ ] Simple SELECT queries < 500ms for 10K records
- [ ] Filter queries < 1000ms
- [ ] Aggregate queries < 2000ms
- [ ] JOIN queries < 2000ms
- [ ] No regression vs. pre-refactor baseline
- [ ] No N+1 query patterns
- [ ] Indexes still in use (verify query plan)
- [ ] Table statistics up-to-date

**Time Estimate:** 2-3 hours

---

### 6.2 Load/Stress Testing

**Objective:** Verify renamed system handles concurrent load.

**Load Test Scenario:**

```yaml
Name: "Rename Refactor Load Test"
Duration: 5 minutes
Ramp Up: 1 minute
Users: 50

Endpoints:
  - GET /api/NewTableName1 (weight: 30%)
  - POST /api/NewTableName1 (weight: 10%)
  - GET /api/NewTableName1/{id} (weight: 40%)
  - PUT /api/NewTableName1/{id} (weight: 10%)
  - DELETE /api/NewTableName1/{id} (weight: 10%)

Success Criteria:
  - 95th percentile response time < 2000ms
  - Error rate < 0.5%
  - No timeouts
  - Database connections stable
```

**Load Test Implementation (K6):**

```javascript
// File: tests/load-test-rename-verification.js

import http from 'k6/http';
import { check, group, sleep } from 'k6';

export const options = {
  vus: 50,
  duration: '5m',
  rampUp: '1m',
  thresholds: {
    http_req_duration: ['p(95)<2000'],
    http_req_failed: ['rate<0.01'],
  },
};

const BASE_URL = 'http://localhost:44365/api';

export default function () {
  group('NewTableName1 Operations', () => {
    // GET all
    let response = http.get(`${BASE_URL}/NewTableName1`);
    check(response, {
      'GET all returns 200': (r) => r.status === 200,
      'GET all response time < 2s': (r) => r.timings.duration < 2000,
    });
    sleep(1);

    // GET by ID
    response = http.get(`${BASE_URL}/NewTableName1/1`);
    check(response, {
      'GET by ID returns 200': (r) => r.status === 200,
      'GET by ID has correct structure': (r) => {
        const data = JSON.parse(r.body);
        return data.NewColumnName1 !== undefined;
      },
    });
    sleep(1);

    // POST create
    const newRecord = {
      NewColumnName1: `Test_${Date.now()}`,
      NewColumnName2: 100,
    };
    response = http.post(`${BASE_URL}/NewTableName1`, JSON.stringify(newRecord), {
      headers: { 'Content-Type': 'application/json' },
    });
    check(response, {
      'POST create returns 201': (r) => r.status === 201,
    });
    sleep(1);

    // PUT update
    response = http.put(`${BASE_URL}/NewTableName1/1`, JSON.stringify(newRecord), {
      headers: { 'Content-Type': 'application/json' },
    });
    check(response, {
      'PUT update returns 204': (r) => r.status === 204,
    });
    sleep(1);

    // DELETE
    response = http.del(`${BASE_URL}/NewTableName1/999`);
    check(response, {
      'DELETE returns 204 or 404': (r) => r.status === 204 || r.status === 404,
    });
  });

  sleep(2);
}
```

**Execution:**

```bash
# Run load test
k6 run tests/load-test-rename-verification.js

# Run with custom options
k6 run --vus 100 --duration 10m tests/load-test-rename-verification.js
```

**Load Test Acceptance Criteria:**

- [ ] p95 latency < 2 seconds
- [ ] p99 latency < 5 seconds
- [ ] Error rate < 0.5%
- [ ] No server errors (5xx)
- [ ] Database connection pool healthy
- [ ] No memory leaks
- [ ] All endpoints respond under load

**Time Estimate:** 1-2 hours

---

## Summary: Test Coverage Matrix

| Layer | Test Type | Count | Estimated Time | Status |
|-------|-----------|-------|-----------------|--------|
| **Database** | SQL Verification | 14 queries | 1 hour | Phase 1 |
| **Database** | EF Model Mapping | 10 checks | 1.5 hours | Phase 1 |
| **Data Access** | Repository Tests | 64 tests (8 tables × 8 tests) | 4-5 hours | Phase 2 |
| **Data Access** | Stored Procedure Tests | 17+ tests | 3-4 hours | Phase 2 |
| **API** | Endpoint Smoke Tests | 40+ tests (5 endpoints × 8 tables) | 3-4 hours | Phase 3 |
| **API** | Response Model Tests | 8 tests | 1-2 hours | Phase 3 |
| **Integration** | End-to-End Workflows | 4 scenarios | 5-6 hours | Phase 4 |
| **Integration** | Regression Tests | 15+ tests | 4-5 hours | Phase 4 |
| **User Acceptance** | UAT Test Cases | 20+ cases | 5-10 hours | Phase 5 |
| **Performance** | Performance Baseline | 5 queries | 1 hour | Phase 6 |
| **Performance** | Load Testing | 1 scenario | 1-2 hours | Phase 6 |
| **TOTAL** | **All Tests** | **200+ tests** | **30-35 hours** | **4-6 weeks** |

---

## Testing Environment Requirements

### Database Environment

```
Development (SoloManager_Dev):
  - Target: Full refactoring testing
  - Schema: Renamed tables and columns
  - Data: 2-3 months of realistic data
  - Backup: BEFORE refactoring applied
  - Restore point: Available for rollback testing

Staging (if available):
  - Target: Pre-production testing
  - Schema: Matches production after refactoring
  - Data: Snapshot of recent production data (anonymized)
  - Purpose: Final validation before production

Testing Database:
  - Purpose: Unit and integration test isolation
  - Schema: Renamed schema
  - Data: Test seed data + dynamic test data
  - Reset: Between major test phases
```

### Required Tools

```
SQL Server Management Studio:
  - Version: 19.x or higher
  - Purpose: Query execution, index analysis, execution plans

Visual Studio or VS Code:
  - C# language support
  - Entity Framework Core tools
  - Test runner (NUnit, xUnit, MSTest)

Performance Testing Tools:
  - K6 or JMeter for load testing
  - SQL Server Profiler (optional, for detailed query analysis)
  - Azure Data Studio (optional, for query plans)

Code Analysis Tools:
  - SonarQube or similar for code quality
  - FxCop/Roslyn analyzers
```

---

## Risk Mitigation

### Known Risks

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|-----------|
| **Missed column references in code** | High | High | Comprehensive code search + regex validation |
| **Stored procedure update failures** | High | High | Execute verification queries + unit tests |
| **Foreign key constraint violations** | Medium | High | Pre-migration constraint checks + data validation |
| **Performance degradation** | Medium | Medium | Baseline benchmarking + load testing |
| **Migration script rollback issues** | Medium | High | Test rollback procedure on staging |
| **Cached query results** | Low | Medium | Clear application cache post-deployment |
| **Outdated documentation** | High | Low | Update docs during refactoring + UAT review |

### Rollback Strategy

```
IF ISSUES DISCOVERED:

1. Stop API (graceful shutdown, drain requests)
2. Disable Hangfire jobs
3. Restore database from pre-refactoring backup
4. Restore previous code version from git
5. Re-deploy API
6. Verify with smoke tests
7. Investigate root cause
8. Fix and re-test before retry

Estimated Rollback Time: 15-30 minutes
```

---

## Success Criteria

### Testing Phase Completion Criteria

**Phase 1 (Pre-Deployment):**
- [ ] All SQL verification queries return expected results
- [ ] EF models compile without errors
- [ ] No LINQ compilation errors detected
- [ ] 100% of renamed entities found in codebase

**Phase 2 (Data Access):**
- [ ] 90%+ of repository tests passing
- [ ] All 17+ stored procedures execute successfully
- [ ] No timeout or connection errors
- [ ] Data integrity maintained

**Phase 3 (API):**
- [ ] 95%+ of API endpoint tests passing
- [ ] All response models serialize correctly
- [ ] No null reference exceptions
- [ ] Swagger documentation accurate

**Phase 4 (Integration):**
- [ ] All critical workflows complete successfully
- [ ] Regression test suite 100% passing
- [ ] No data loss during workflows
- [ ] Complex queries execute correctly

**Phase 5 (UAT):**
- [ ] All UAT test cases executed
- [ ] 95%+ test cases passing
- [ ] All critical issues resolved
- [ ] Business users sign off

**Phase 6 (Performance):**
- [ ] Performance within baseline (< 10% regression)
- [ ] Load test p95 latency < 2s
- [ ] Error rate < 0.5% under load
- [ ] No resource exhaustion

### Overall Success Metrics

- [ ] **Code Coverage:** 85%+ for affected code
- [ ] **Test Pass Rate:** 98%+ across all test suites
- [ ] **Defect Density:** < 0.5 defects per 1000 lines changed
- [ ] **Documentation:** 100% of user-facing changes documented
- [ ] **Deployment Confidence:** 95%+ team confidence
- [ ] **Zero Production Issues:** 24-hour stability post-deployment

---

## Testing Schedule & Resource Allocation

### Timeline

```
Week 1 (Phase 1): Pre-Deployment Validation
  Mon-Tue: Database schema verification
  Wed-Thu: Entity Framework model validation
  Fri:     Code LINQ query validation

Week 2 (Phase 2): Data Access Testing
  Mon-Wed: Repository integration tests
  Thu-Fri: Stored procedure verification

Week 3 (Phase 3): API Layer Testing
  Mon-Tue: API endpoint smoke tests
  Wed-Thu: Response model verification
  Fri:     Cross-API integration testing

Week 4-5 (Phase 4): End-to-End Testing
  Week 4: Critical workflow tests + regression suite
  Week 5: Additional regression tests + UAT preparation

Week 5-6 (Phase 5-6): UAT & Performance
  Week 5: User acceptance testing
  Week 6: Performance baseline + load testing
```

### Resource Requirements

```
QA Team Lead:
  - Oversee test strategy execution
  - Risk assessment and mitigation
  - Test results analysis and reporting
  Allocation: 100% for 6 weeks

Senior QA Engineer:
  - Write integration and E2E tests
  - Execute performance tests
  - Debug failed tests
  Allocation: 100% for 5 weeks

QA Engineers (2):
  - Execute unit tests
  - Document test results
  - Support UAT execution
  Allocation: 75% for 6 weeks

Database Administrator:
  - Verify SQL migration scripts
  - Monitor performance
  - Manage test databases
  Allocation: 30% for 6 weeks

Developers (Pair Review):
  - Code review of test implementations
  - Resolve test failures
  - Performance optimization
  Allocation: 20% for 6 weeks

Business Users (UAT):
  - Execute end-user test cases
  - Validate business logic
  - Sign off on functionality
  Allocation: 50% for 1-2 weeks (Week 5)

Total Effort: ~12-14 person-weeks
```

---

## Reporting & Metrics

### Test Execution Report Template

```
RENAME REFACTORING TEST EXECUTION REPORT
Date: YYYY-MM-DD
Phase: [1-6]
Status: [In Progress / Completed / Issues Found]

SUMMARY:
- Total Tests Planned: XXX
- Tests Executed: XXX
- Tests Passed: XXX (XX%)
- Tests Failed: X (X%)
- Tests Blocked: X

RESULTS BY CATEGORY:
Database Tests:       XX/XX passing (XX%)
Data Access Tests:    XX/XX passing (XX%)
API Tests:            XX/XX passing (XX%)
Integration Tests:    XX/XX passing (XX%)
UAT Tests:            XX/XX passing (XX%)
Performance Tests:    XX/XX passing (XX%)

CRITICAL ISSUES:
1. [Issue Title] - Severity: [Critical/High/Medium]
   Description: [Details]
   Impact: [What fails]
   Resolution: [Fix applied]
   Status: [Open/Closed]

2. [Additional issues...]

RISKS IDENTIFIED:
1. [Risk description]
   Mitigation: [Action taken]

RECOMMENDATIONS:
1. [Action item]
2. [Action item]

SIGN OFF:
QA Lead: ________________  Date: _________
Product Owner: ________________  Date: _________
```

### Key Metrics to Track

```
Database Verification:
  - Schema verification completion: XXX%
  - Foreign key validation: XXX records checked
  - Data integrity issues: X found, X resolved

Test Execution:
  - Phase completion: XXX%
  - Test pass rate: XXX%
  - Average bug resolution time: X hours
  - Test cycle time: X days

Code Quality:
  - LINQ query compilation success rate: XXX%
  - Code review findings: X issues
  - Performance regression: X% (vs baseline)

Risk Metrics:
  - Critical issues remaining: X
  - High priority issues: X
  - Release readiness score: X/10
```

---

## Approval & Sign-Off

```
Testing Strategy Approval:

QA Lead:     ________________________  Date: ________
Tech Lead:   ________________________  Date: ________
Product Manager: ________________________  Date: ________
Database Admin: ________________________  Date: ________

Execution Sign-Off (upon completion):

Testing Complete: ________________________  Date: ________
All critical issues resolved: ________________________  Date: ________
Performance validated: ________________________  Date: ________
UAT approved: ________________________  Date: ________
Ready for production: ________________________  Date: ________
```

---

## Appendix A: SQL Rename Mapping Reference

Keep this updated during refactoring for traceability:

| Old Table Name | New Table Name | Old Columns | New Columns | Status |
|---|---|---|---|---|
| OldTableName1 | NewTableName1 | OldCol1, OldCol2 | NewCol1, NewCol2 | Pending |
| OldTableName2 | NewTableName2 | OldCol3, OldCol4 | NewCol3, NewCol4 | Pending |
| ... | ... | ... | ... | ... |

---

## Appendix B: Code Files Affected

**Estimated 68+ files to review:**

```
Rogue.Common/DBModels/ (8 model files)
Rogue.Common/Models/ (8 ViewModel files)
Rogue.API/Repository/ (8 repository files + interfaces)
Rogue.API/Controllers/ (8 controller files)
Rogue.API/IRepository/ (8 interface files)
Rogue.API/Data/ (DbContext + configurations)
Rogue.Web/Controllers/ (4-5 web controllers)
Rogue.Web/Views/ (12-16 view files)
Rogue.Web/Services/ (4-6 service files)
AutoMapper/ (Profile configurations)
Helpers/ (Utility classes)
Configuration/ (Startup, migration scripts)
Tests/ (New test files for validation)
```

---

## Appendix C: Testing Checklist

**Use this checklist to track progress:**

```
PRE-DEPLOYMENT (Phase 1):
  [ ] SQL schema verification script created and executed
  [ ] 14/14 SQL verification queries passing
  [ ] Entity Framework models updated with new names
  [ ] All model files compile successfully
  [ ] LINQ query search completed (0 old column references found)
  [ ] DbContext DbSet properties updated

DATA ACCESS LAYER (Phase 2):
  [ ] Repository test project created
  [ ] 8 repository test classes created
  [ ] 64+ repository tests written
  [ ] Repository tests 90%+ passing
  [ ] 17+ stored procedures verified
  [ ] Stored procedure tests passing

API LAYER (Phase 3):
  [ ] API controller tests created
  [ ] 40+ endpoint tests written
  [ ] Response model tests created
  [ ] API tests 95%+ passing
  [ ] Swagger documentation verified

INTEGRATION TESTING (Phase 4):
  [ ] End-to-end test scenarios identified
  [ ] E2E tests written (4+ scenarios)
  [ ] Workflow tests passing
  [ ] Regression test suite created
  [ ] 15+ regression tests passing

USER ACCEPTANCE (Phase 5):
  [ ] UAT test cases documented (20+)
  [ ] UAT team trained
  [ ] UAT environment prepared
  [ ] 95%+ UAT tests passing
  [ ] Critical issues resolved
  [ ] Business sign-off obtained

PERFORMANCE (Phase 6):
  [ ] Performance baseline queries executed
  [ ] Performance within acceptable range
  [ ] Load test configured (50 users)
  [ ] Load test successful (p95 < 2s)
  [ ] No resource exhaustion under load

FINAL VALIDATION:
  [ ] All test reports compiled
  [ ] Risk assessment completed
  [ ] Deployment checklist verified
  [ ] Documentation updated
  [ ] Team trained
  [ ] Rollback procedure tested
  [ ] Release approval obtained
```

---

**Document Version:** 1.0
**Last Updated:** 2025-11-15
**Next Review:** Upon test phase completion
**Author:** Test Automation Strategy Team
**Approvers:** QA Lead, Tech Lead, Product Manager

---

## Quick Reference: Command Checklists

### Pre-Deployment Commands

```bash
# Build solution
dotnet build Rogue.sln

# Run EF validation
dotnet ef migrations list --project Rogue.API
dotnet ef dbcontext info --project Rogue.API

# Execute SQL verification (in SQL Server Management Studio)
# Run migration_verification_queries.sql

# Search for old column names in code
find . -type f -name "*.cs" | xargs grep -l "OldColumnName"
```

### Test Execution Commands

```bash
# Run all unit tests
dotnet test Rogue.API.Tests

# Run specific test class
dotnet test Rogue.API.Tests --filter "ClassName=NewTableName1RepoTests"

# Run with verbose output
dotnet test Rogue.API.Tests --logger "console;verbosity=detailed"

# Run load test
k6 run tests/load-test-rename-verification.js

# Run with HTML report
dotnet test Rogue.API.Tests /p:CollectCoverage=true /p:CoverageFormat=opencover
```

### Post-Deployment Verification

```bash
# Smoke test critical endpoints
curl -H "Authorization: Bearer TOKEN" http://localhost:44365/api/NewTableName1

# Check application logs for errors
tail -f logs/application.log | grep -i "error"

# Verify database connectivity
sqlcmd -S ServerName -U username -P password -d SoloManager_Dev -Q "SELECT COUNT(*) FROM NewTableName1"
```

This comprehensive testing strategy ensures the database refactoring is thoroughly validated across all layers before production deployment.
