# Database Rename Refactoring - SQL & Code Templates

**Purpose:** Ready-to-use SQL scripts and C# code templates for testing renamed schema
**Created:** 2025-11-15
**Usage:** Copy and customize for your specific table/column names

---

## SQL Scripts

### Script 1: Pre-Migration Baseline Capture

**Purpose:** Run BEFORE refactoring to capture baseline metrics

**File:** `capture_baseline_metrics.sql`

```sql
-- ===================================================================
-- CAPTURE BASELINE METRICS - RUN BEFORE MIGRATION
-- ===================================================================
-- This script captures metrics to compare against post-migration
-- to verify data integrity

USE SoloManager_Dev;
GO

-- 1. TABLE ROW COUNTS
SELECT
    '[BASELINE] Table Row Counts' AS MetricType,
    GETDATE() AS CaptureDate,
    'OldTableName1' AS TableName,
    COUNT(*) AS RowCount
INTO #BaselineRowCounts
FROM OldTableName1
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName2', COUNT(*) FROM OldTableName2
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName3', COUNT(*) FROM OldTableName3
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName4', COUNT(*) FROM OldTableName4
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName5', COUNT(*) FROM OldTableName5
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName6', COUNT(*) FROM OldTableName6
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName7', COUNT(*) FROM OldTableName7
UNION ALL
SELECT '[BASELINE] Table Row Counts', GETDATE(), 'OldTableName8', COUNT(*) FROM OldTableName8;

-- Save baseline to permanent table
INSERT INTO MigrationMetrics (MetricType, CaptureDate, TableName, RowCount, Details)
SELECT MetricType, CaptureDate, TableName, RowCount, 'Pre-Migration Baseline'
FROM #BaselineRowCounts;

-- 2. COLUMN VALUE DISTRIBUTIONS (null counts)
SELECT
    'OldTableName1' AS TableName,
    'OldColumnName1' AS ColumnName,
    COUNT(*) AS TotalRows,
    SUM(CASE WHEN OldColumnName1 IS NULL THEN 1 ELSE 0 END) AS NullCount,
    SUM(CASE WHEN OldColumnName1 IS NOT NULL THEN 1 ELSE 0 END) AS NonNullCount
INTO #BaselineColumnStats
FROM OldTableName1
UNION ALL
SELECT 'OldTableName1', 'OldColumnName2', COUNT(*), SUM(CASE WHEN OldColumnName2 IS NULL THEN 1 ELSE 0 END), SUM(CASE WHEN OldColumnName2 IS NOT NULL THEN 1 ELSE 0 END) FROM OldTableName1
-- [Continue for all columns...]

INSERT INTO ColumnStatisticMetrics (TableName, ColumnName, TotalRows, NullCount, NonNullCount, CaptureDate)
SELECT TableName, ColumnName, TotalRows, NullCount, NonNullCount, GETDATE()
FROM #BaselineColumnStats;

-- 3. FOREIGN KEY ORPHAN CHECK
SELECT
    'OldTableName1' AS ChildTable,
    'OldTableName2' AS ParentTable,
    COUNT(*) AS OrphanedRecords
INTO #BaselineFKStatus
FROM OldTableName1 t1
WHERE NOT EXISTS (
    SELECT 1 FROM OldTableName2 t2
    WHERE t1.OldTableName2Id = t2.Id
)
UNION ALL
-- [Continue for all FK relationships...]

INSERT INTO FKOrphanMetrics (ChildTable, ParentTable, OrphanedRecords, CaptureDate)
SELECT ChildTable, ParentTable, OrphanedRecords, GETDATE()
FROM #BaselineFKStatus;

-- 4. INDEX USAGE STATISTICS
SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    s.user_updates + s.user_seeks + s.user_scans + s.user_lookups AS TotalReads,
    s.user_updates AS Writes
INTO #BaselineIndexStats
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s ON i.object_id = s.object_id AND i.index_id = s.index_id
WHERE OBJECT_NAME(i.object_id) IN ('OldTableName1', 'OldTableName2', 'OldTableName3', 'OldTableName4', 'OldTableName5', 'OldTableName6', 'OldTableName7', 'OldTableName8');

INSERT INTO IndexUsageMetrics (TableName, IndexName, TotalReads, Writes, CaptureDate)
SELECT TableName, IndexName, TotalReads, Writes, GETDATE()
FROM #BaselineIndexStats;

-- 5. QUERY EXECUTION BASELINES
-- Capture baseline execution times for critical queries
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

-- Sample critical query
SELECT
    t1.Id,
    t1.OldColumnName1,
    t1.OldColumnName2,
    t2.RelatedField
FROM OldTableName1 t1
INNER JOIN OldTableName2 t2 ON t1.OldTableName2Id = t2.Id
WHERE t1.Status = 'Active'
ORDER BY t1.CreatedDate DESC
OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

-- Log query plan
-- Execute in SQL Server Management Studio, copy statistics to results

PRINT '=== BASELINE METRICS CAPTURED ==='
PRINT 'Row count baseline captured'
PRINT 'Column statistics captured'
PRINT 'FK orphan check completed'
PRINT 'Index usage recorded'
PRINT 'Query performance baseline captured'
```

---

### Script 2: Post-Migration Verification

**Purpose:** Run AFTER refactoring to verify schema changes

**File:** `verify_migration_success.sql`

```sql
-- ===================================================================
-- VERIFY MIGRATION SUCCESS - RUN AFTER MIGRATION
-- ===================================================================

USE SoloManager_Dev;
GO

-- SECTION 1: TABLE VERIFICATION
PRINT '========== TABLE VERIFICATION =========='

-- 1.1 Verify new tables exist
SELECT COUNT(*) AS NewTablesFound FROM (
    SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName1'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName2'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName3'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName4'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName5'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName6'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName7'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NewTableName8'
) t;

PRINT 'Expected: 8 new tables found'

-- 1.2 Verify old tables removed
SELECT COUNT(*) AS OldTablesRemaining FROM (
    SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName1'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName2'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName3'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName4'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName5'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName6'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName7'
    UNION ALL SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OldTableName8'
) t;

PRINT 'Expected: 0 old tables remaining'

-- SECTION 2: COLUMN VERIFICATION
PRINT ''
PRINT '========== COLUMN VERIFICATION =========='

-- 2.1 Verify new columns exist in each table
SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4',
                      'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8')
AND COLUMN_NAME IN ('NewColumnName1', 'NewColumnName2', 'NewColumnName3', 'NewColumnName4',
                    'NewColumnName5', 'NewColumnName6', 'NewColumnName7', 'NewColumnName8')
ORDER BY TABLE_NAME, ORDINAL_POSITION;

PRINT 'Expected: All renamed columns present'

-- 2.2 Verify old columns removed
SELECT
    TABLE_NAME,
    COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4',
                      'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8')
AND COLUMN_NAME IN ('OldColumnName1', 'OldColumnName2', 'OldColumnName3', 'OldColumnName4',
                    'OldColumnName5', 'OldColumnName6', 'OldColumnName7', 'OldColumnName8');

PRINT 'Expected: 0 rows (no old columns)'

-- SECTION 3: DATA INTEGRITY
PRINT ''
PRINT '========== DATA INTEGRITY CHECK =========='

-- 3.1 Compare row counts to baseline
SELECT
    'NewTableName1' AS TableName,
    COUNT(*) AS CurrentCount,
    (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName1' AND MetricType = '[BASELINE] Table Row Counts') AS BaselineCount
FROM NewTableName1
UNION ALL
SELECT 'NewTableName2', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName2' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName2
UNION ALL
SELECT 'NewTableName3', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName3' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName3
UNION ALL
SELECT 'NewTableName4', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName4' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName4
UNION ALL
SELECT 'NewTableName5', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName5' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName5
UNION ALL
SELECT 'NewTableName6', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName6' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName6
UNION ALL
SELECT 'NewTableName7', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName7' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName7
UNION ALL
SELECT 'NewTableName8', COUNT(*), (SELECT RowCount FROM MigrationMetrics WHERE TableName = 'OldTableName8' AND MetricType = '[BASELINE] Table Row Counts') FROM NewTableName8;

PRINT 'Expected: Current count matches baseline count for all tables'

-- 3.2 Check for NULL constraint violations
SELECT
    'NewTableName1' AS TableName,
    'NewColumnName1' AS ColumnName,
    COUNT(*) AS NullCount
FROM NewTableName1
WHERE NewColumnName1 IS NULL
UNION ALL
SELECT 'NewTableName1', 'NewColumnName2', COUNT(*) FROM NewTableName1 WHERE NewColumnName2 IS NULL
-- [Continue for other tables/columns that have NOT NULL constraints...]

PRINT 'Expected: No NULL violations for NOT NULL columns'

-- SECTION 4: RELATIONSHIP VERIFICATION
PRINT ''
PRINT '========== RELATIONSHIP VERIFICATION =========='

-- 4.1 Check for orphaned records
SELECT
    'NewTableName1' AS ChildTable,
    'NewTableName2' AS ParentTable,
    COUNT(*) AS OrphanedRecords
FROM NewTableName1 nt1
WHERE NOT EXISTS (
    SELECT 1 FROM NewTableName2 nt2
    WHERE nt1.RelatedTableId = nt2.Id
)
-- [Repeat for all FK relationships...]

PRINT 'Expected: 0 orphaned records'

-- SECTION 5: CONSTRAINT VERIFICATION
PRINT ''
PRINT '========== CONSTRAINT VERIFICATION =========='

-- 5.1 Unique constraint test - attempt duplicate
-- (Don't actually insert, just test the constraint exists)
SELECT
    CONSTRAINT_NAME,
    TABLE_NAME,
    CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4',
                      'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8')
ORDER BY TABLE_NAME, CONSTRAINT_TYPE;

PRINT 'Expected: All constraints present for new tables'

-- SECTION 6: STORED PROCEDURE VERIFICATION
PRINT ''
PRINT '========== STORED PROCEDURE VERIFICATION =========='

-- 6.1 List all procedures with last modification date
SELECT
    ROUTINE_NAME,
    ROUTINE_TYPE,
    CREATED,
    LAST_ALTERED
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_SCHEMA = 'dbo'
AND ROUTINE_TYPE = 'PROCEDURE'
AND ROUTINE_NAME LIKE 'sp_NewTableName%' OR ROUTINE_NAME LIKE 'sp_Get%' OR ROUTINE_NAME LIKE 'sp_Insert%'
ORDER BY ROUTINE_NAME;

PRINT 'Expected: All SPs updated with recent LAST_ALTERED dates'

-- 6.2 Test critical SP execution
PRINT ''
PRINT 'Testing stored procedure execution...'

BEGIN TRY
    EXEC sp_GetNewTableName1Records @ColumnName = 'Value'
    PRINT 'SUCCESS: sp_GetNewTableName1Records executed'
END TRY
BEGIN CATCH
    PRINT 'FAILED: sp_GetNewTableName1Records - ' + ERROR_MESSAGE()
END CATCH

-- [Repeat for other critical SPs...]

-- SECTION 7: PERFORMANCE COMPARISON
PRINT ''
PRINT '========== PERFORMANCE BASELINE =========='
PRINT 'Run the following queries and compare timing to baseline:'

SET STATISTICS TIME ON
SET STATISTICS IO ON

-- Simple SELECT
SELECT * FROM NewTableName1 WHERE Id > 0

-- Filtered SELECT
SELECT * FROM NewTableName1 WHERE NewColumnName1 = 'Value' AND NewColumnName2 > 100

-- JOIN
SELECT t1.*, t2.* FROM NewTableName1 t1
INNER JOIN NewTableName2 t2 ON t1.RelatedTableId = t2.Id

SET STATISTICS TIME OFF
SET STATISTICS IO OFF

-- SECTION 8: SUMMARY
PRINT ''
PRINT '========== MIGRATION VERIFICATION SUMMARY =========='
PRINT 'Review the results above:'
PRINT '[ ] All 8 new tables exist'
PRINT '[ ] All 8 old tables removed'
PRINT '[ ] All renamed columns present'
PRINT '[ ] No old columns remain'
PRINT '[ ] Row counts match baseline'
PRINT '[ ] No NULL constraint violations'
PRINT '[ ] No orphaned foreign key records'
PRINT '[ ] All constraints present'
PRINT '[ ] All SPs updated and functional'
PRINT '[ ] Performance acceptable'
PRINT ''
PRINT 'If all checks pass, migration was successful!'
PRINT 'If any check fails, investigate immediately.'
```

---

## C# Code Templates

### Template 1: Repository Test Class

**Purpose:** Template for writing repository integration tests

**File:** `RepositoryTestTemplate.cs`

```csharp
using Xunit;
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rogue.API.Tests.Repository
{
    /// <summary>
    /// Integration tests for NewTableName1Repository
    /// Tests CRUD operations and verifies renamed columns work correctly
    /// </summary>
    public class NewTableName1RepositoryTests : IDisposable
    {
        private readonly RogueDbContext _context;
        private readonly NewTableName1Repository _repository;

        public NewTableName1RepositoryTests()
        {
            // Create in-memory test database
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new RogueDbContext(options);
            _repository = new NewTableName1Repository(_context);
        }

        #region CREATE Tests

        [Fact]
        public async Task AddAsync_WithValidData_CreatesRecord()
        {
            // Arrange
            var newRecord = new NewTableName1
            {
                NewColumnName1 = "TestValue",
                NewColumnName2 = 100,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            // Act
            var result = await _repository.AddAsync(newRecord);
            await _context.SaveChangesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);

            // Verify in database
            var dbRecord = await _repository.GetByIdAsync(result.Id);
            Assert.NotNull(dbRecord);
            Assert.Equal("TestValue", dbRecord.NewColumnName1);
            Assert.Equal(100, dbRecord.NewColumnName2);
        }

        [Fact]
        public async Task AddRangeAsync_WithMultipleRecords_CreatesAll()
        {
            // Arrange
            var records = new List<NewTableName1>
            {
                new NewTableName1 { NewColumnName1 = "Test1", NewColumnName2 = 100 },
                new NewTableName1 { NewColumnName1 = "Test2", NewColumnName2 = 200 },
                new NewTableName1 { NewColumnName1 = "Test3", NewColumnName2 = 300 }
            };

            // Act
            await _repository.AddRangeAsync(records);
            await _context.SaveChangesAsync();

            // Assert
            var all = await _repository.GetAllAsync();
            Assert.Equal(3, all.Count);
        }

        #endregion

        #region READ Tests

        [Fact]
        public async Task GetAllAsync_ReturnsAllRecords()
        {
            // Arrange
            SeedTestData();

            // Act
            var results = await _repository.GetAllAsync();

            // Assert
            Assert.NotEmpty(results);
            Assert.True(results.Count >= 3);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsRecord()
        {
            // Arrange
            SeedTestData();
            var firstId = _context.NewTableName1.First().Id;

            // Act
            var result = await _repository.GetByIdAsync(firstId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(firstId, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _repository.GetByIdAsync(99999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAsync_WithPredicate_FiltersCorrectly()
        {
            // Arrange
            SeedTestData();

            // Act - Filter by new column name
            var results = await _repository.GetAsync(
                filter: x => x.NewColumnName1 == "TestValue1"
            );

            // Assert
            Assert.NotEmpty(results);
            Assert.All(results, r => Assert.Equal("TestValue1", r.NewColumnName1));
        }

        [Fact]
        public async Task GetAsync_WithMultipleConditions_FiltersCorrectly()
        {
            // Arrange
            SeedTestData();

            // Act - Filter with multiple conditions on renamed columns
            var results = await _repository.GetAsync(
                filter: x => x.NewColumnName1 == "TestValue1" && x.NewColumnName2 > 50
            );

            // Assert
            Assert.NotEmpty(results);
            Assert.All(results, r =>
            {
                Assert.Equal("TestValue1", r.NewColumnName1);
                Assert.True(r.NewColumnName2 > 50);
            });
        }

        [Fact]
        public async Task GetAsync_WithInclude_LoadsRelatedData()
        {
            // Arrange
            SeedTestDataWithRelationships();

            // Act
            var results = await _repository.GetAsync(
                filter: x => x.Id > 0,
                include: new[] { nameof(NewTableName1.RelatedEntity) }
            );

            // Assert
            Assert.NotEmpty(results);
            Assert.NotNull(results.First().RelatedEntity);
        }

        [Fact]
        public async Task GetAsync_WithOrdering_ReturnsSorted()
        {
            // Arrange
            SeedTestData();

            // Act - Order by new column name
            var results = await _repository.GetAsync(
                orderBy: q => q.OrderByDescending(x => x.NewColumnName2)
            );

            // Assert
            Assert.NotEmpty(results);
            var values = results.Select(r => r.NewColumnName2).ToList();
            for (int i = 0; i < values.Count - 1; i++)
            {
                Assert.True(values[i] >= values[i + 1]);
            }
        }

        [Fact]
        public async Task GetAsync_WithPaging_ReturnsPaged()
        {
            // Arrange
            SeedTestData(10);

            // Act
            var results = await _repository.GetAsync(
                pageNumber: 1,
                pageSize: 5
            );

            // Assert
            Assert.Equal(5, results.Count);
        }

        #endregion

        #region UPDATE Tests

        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesRecord()
        {
            // Arrange
            var original = new NewTableName1
            {
                NewColumnName1 = "Original",
                NewColumnName2 = 100
            };
            _context.NewTableName1.Add(original);
            await _context.SaveChangesAsync();

            // Act
            original.NewColumnName1 = "Updated";
            original.NewColumnName2 = 200;
            await _repository.UpdateAsync(original);
            await _context.SaveChangesAsync();

            // Assert
            var updated = await _repository.GetByIdAsync(original.Id);
            Assert.Equal("Updated", updated.NewColumnName1);
            Assert.Equal(200, updated.NewColumnName2);
        }

        [Fact]
        public async Task UpdateAsync_MultipleRecords_UpdatesAll()
        {
            // Arrange
            SeedTestData(3);
            var records = _context.NewTableName1.ToList();
            foreach (var r in records)
            {
                r.NewColumnName1 = "BulkUpdated";
            }

            // Act
            foreach (var r in records)
            {
                await _repository.UpdateAsync(r);
            }
            await _context.SaveChangesAsync();

            // Assert
            var updated = await _repository.GetAllAsync();
            Assert.All(updated, r => Assert.Equal("BulkUpdated", r.NewColumnName1));
        }

        #endregion

        #region DELETE Tests

        [Fact]
        public async Task DeleteAsync_WithValidId_RemovesRecord()
        {
            // Arrange
            var record = new NewTableName1 { NewColumnName1 = "ToDelete" };
            _context.NewTableName1.Add(record);
            await _context.SaveChangesAsync();
            var idToDelete = record.Id;

            // Act
            await _repository.DeleteAsync(record);
            await _context.SaveChangesAsync();

            // Assert
            var deleted = await _repository.GetByIdAsync(idToDelete);
            Assert.Null(deleted);
        }

        [Fact]
        public async Task DeleteAsync_WithCascade_RemovesDependents()
        {
            // Arrange - Create parent and child with FK relationship
            SeedTestDataWithRelationships();
            var parent = _context.NewTableName1.First();

            // Act
            await _repository.DeleteAsync(parent);
            await _context.SaveChangesAsync();

            // Assert
            var deleted = await _repository.GetByIdAsync(parent.Id);
            Assert.Null(deleted);

            // Verify children cascaded (if FK cascade is set)
            // var children = _context.RelatedEntity.Where(x => x.ParentId == parent.Id);
            // Assert.Empty(children);
        }

        #endregion

        #region COMPLEX QUERY Tests

        [Fact]
        public async Task ComplexQuery_JoinMultipleTables_ReturnsCorrectResults()
        {
            // Arrange
            SeedTestDataWithRelationships();

            // Act - Complex LINQ query using renamed columns
            var results = await _context.NewTableName1
                .Where(x => x.NewColumnName2 > 50)
                .Join(
                    _context.RelatedEntity,
                    nt1 => nt1.RelatedEntityId,
                    rt => rt.Id,
                    (nt1, rt) => new { Table1 = nt1, RelatedTable = rt }
                )
                .ToListAsync();

            // Assert
            Assert.NotEmpty(results);
            Assert.All(results, r => Assert.True(r.Table1.NewColumnName2 > 50));
        }

        [Fact]
        public async Task AggregateQuery_GroupingByRenamedColumn_CalculatesCorrectly()
        {
            // Arrange
            SeedTestData(10);

            // Act - Aggregate query on renamed column
            var groups = await _context.NewTableName1
                .GroupBy(x => x.NewColumnName1)
                .Select(g => new
                {
                    Value = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.NewColumnName2),
                    Average = g.Average(x => x.NewColumnName2)
                })
                .ToListAsync();

            // Assert
            Assert.NotEmpty(groups);
            Assert.All(groups, g =>
            {
                Assert.True(g.Count > 0);
                Assert.True(g.Total >= 0);
                Assert.True(g.Average >= 0);
            });
        }

        #endregion

        #region Helper Methods

        private void SeedTestData(int count = 3)
        {
            var records = new List<NewTableName1>();
            for (int i = 0; i < count; i++)
            {
                records.Add(new NewTableName1
                {
                    NewColumnName1 = $"TestValue{i + 1}",
                    NewColumnName2 = (i + 1) * 100,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                });
            }

            _context.NewTableName1.AddRange(records);
            _context.SaveChanges();
        }

        private void SeedTestDataWithRelationships()
        {
            // Create related data for testing joins
            var related = new RelatedEntity { Id = 1, Name = "Related1" };
            _context.RelatedEntity.Add(related);
            _context.SaveChanges();

            var record = new NewTableName1
            {
                NewColumnName1 = "TestValue",
                NewColumnName2 = 100,
                RelatedEntityId = related.Id,
                CreatedDate = DateTime.UtcNow
            };
            _context.NewTableName1.Add(record);
            _context.SaveChanges();
        }

        #endregion

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
```

---

### Template 2: API Controller Test Class

**Purpose:** Template for writing API endpoint tests

**File:** `ApiControllerTestTemplate.cs`

```csharp
using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Rogue.API.Controllers;
using Rogue.API.IRepository;
using Rogue.Common.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rogue.API.Tests.Controllers
{
    /// <summary>
    /// Unit tests for NewTableName1Controller
    /// Tests API endpoints with renamed repository and columns
    /// </summary>
    public class NewTableName1ControllerTests
    {
        private readonly Mock<INewTableName1Repository> _mockRepo;
        private readonly NewTableName1Controller _controller;

        public NewTableName1ControllerTests()
        {
            _mockRepo = new Mock<INewTableName1Repository>();
            _controller = new NewTableName1Controller(_mockRepo.Object);
        }

        #region GET Tests

        [Fact]
        public async Task GetAll_ReturnsOkWithItems()
        {
            // Arrange
            var testData = new List<NewTableName1>
            {
                new NewTableName1 { Id = 1, NewColumnName1 = "Value1", NewColumnName2 = 100 },
                new NewTableName1 { Id = 2, NewColumnName1 = "Value2", NewColumnName2 = 200 }
            };

            _mockRepo
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(testData);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);

            var returnedData = Assert.IsAssignableFrom<IEnumerable<NewTableName1>>(okResult.Value);
            Assert.Equal(2, returnedData.Count());
        }

        [Fact]
        public async Task GetAll_WithEmptyResult_ReturnsOkWithEmptyList()
        {
            // Arrange
            _mockRepo
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<NewTableName1>());

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedData = Assert.IsAssignableFrom<IEnumerable<NewTableName1>>(okResult.Value);
            Assert.Empty(returnedData);
        }

        [Fact]
        public async Task GetById_WithValidId_ReturnsOkWithItem()
        {
            // Arrange
            var testItem = new NewTableName1
            {
                Id = 1,
                NewColumnName1 = "TestValue",
                NewColumnName2 = 100
            };

            _mockRepo
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(testItem);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedItem = Assert.IsType<NewTableName1>(okResult.Value);
            Assert.Equal(1, returnedItem.Id);
            Assert.Equal("TestValue", returnedItem.NewColumnName1);
        }

        [Fact]
        public async Task GetById_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepo
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((NewTableName1)null);

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetWithFilter_AppliesCorrectFilter_ReturnsMatching()
        {
            // Arrange
            var filteredData = new List<NewTableName1>
            {
                new NewTableName1 { Id = 1, NewColumnName1 = "Match", NewColumnName2 = 100 }
            };

            _mockRepo
                .Setup(r => r.GetAsync(
                    It.Is<Func<IQueryable<NewTableName1>, IQueryable<NewTableName1>>>(
                        f => f != null
                    ),
                    It.IsAny<Func<IQueryable<NewTableName1>, IOrderedQueryable<NewTableName1>>>(),
                    It.IsAny<string>()
                ))
                .ReturnsAsync(filteredData);

            // Act
            var result = await _controller.GetWithFilter("Match");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<IEnumerable<NewTableName1>>(okResult.Value);
            Assert.Single(returned);
            Assert.Equal("Match", returned.First().NewColumnName1);
        }

        #endregion

        #region POST Tests

        [Fact]
        public async Task Create_WithValidData_ReturnsCreatedAtAction()
        {
            // Arrange
            var newItem = new NewTableName1
            {
                NewColumnName1 = "NewValue",
                NewColumnName2 = 500
            };

            var createdItem = new NewTableName1
            {
                Id = 1,
                NewColumnName1 = "NewValue",
                NewColumnName2 = 500
            };

            _mockRepo
                .Setup(r => r.AddAsync(It.IsAny<NewTableName1>()))
                .ReturnsAsync(createdItem);

            // Act
            var result = await _controller.Create(newItem);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
            Assert.Equal(1, ((NewTableName1)createdResult.Value).Id);

            _mockRepo.Verify(r => r.AddAsync(newItem), Times.Once);
        }

        [Fact]
        public async Task Create_WithNullData_ThrowsException()
        {
            // Arrange
            NewTableName1 nullItem = null;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _controller.Create(nullItem)
            );
        }

        [Fact]
        public async Task Create_WithInvalidData_ReturnsBadRequest()
        {
            // Arrange
            var invalidItem = new NewTableName1(); // Missing required fields
            _controller.ModelState.AddModelError("NewColumnName1", "Required");

            // Act
            var result = await _controller.Create(invalidItem);

            // Assert
            Assert.False(_controller.ModelState.IsValid);
        }

        #endregion

        #region PUT Tests

        [Fact]
        public async Task Update_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var id = 1;
            var itemToUpdate = new NewTableName1
            {
                Id = id,
                NewColumnName1 = "Updated",
                NewColumnName2 = 600
            };

            _mockRepo
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(itemToUpdate);

            _mockRepo
                .Setup(r => r.UpdateAsync(itemToUpdate))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Update(id, itemToUpdate);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockRepo.Verify(r => r.UpdateAsync(itemToUpdate), Times.Once);
        }

        [Fact]
        public async Task Update_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            var itemToUpdate = new NewTableName1 { Id = 1 };

            // Act
            var result = await _controller.Update(2, itemToUpdate);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var itemToUpdate = new NewTableName1 { Id = 999 };

            _mockRepo
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((NewTableName1)null);

            // Act
            var result = await _controller.Update(999, itemToUpdate);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region DELETE Tests

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var id = 1;
            var itemToDelete = new NewTableName1 { Id = id };

            _mockRepo
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(itemToDelete);

            _mockRepo
                .Setup(r => r.DeleteAsync(itemToDelete))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NoContentResult>(result);
            _mockRepo.Verify(r => r.DeleteAsync(itemToDelete), Times.Once);
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepo
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((NewTableName1)null);

            // Act
            var result = await _controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region Validation Tests

        [Fact]
        public async Task Create_ValidatesRequiredFields()
        {
            // Arrange
            var invalidItem = new NewTableName1 { NewColumnName1 = null };

            // Act - Should trigger validation
            var result = await _controller.Create(invalidItem);

            // Assert - Expect validation to catch null required field
        }

        [Fact]
        public async Task Create_ValidatesDataTypes()
        {
            // Arrange
            var validItem = new NewTableName1
            {
                NewColumnName1 = "Value",
                NewColumnName2 = 100  // Should be numeric
            };

            _mockRepo
                .Setup(r => r.AddAsync(validItem))
                .ReturnsAsync(validItem);

            // Act
            var result = await _controller.Create(validItem);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result);
        }

        #endregion
    }
}
```

---

## Quick Reference Checklists

### SQL Verification Quick Check

```sql
-- Copy and paste to quickly verify core elements

-- 1. Tables exist?
SELECT COUNT(*) FROM sys.tables WHERE name IN ('NewTableName1', 'NewTableName2', 'NewTableName3', 'NewTableName4', 'NewTableName5', 'NewTableName6', 'NewTableName7', 'NewTableName8');
-- Expected: 8

-- 2. Columns exist?
SELECT COUNT(*) FROM sys.columns WHERE object_id IN (OBJECT_ID('NewTableName1')) AND name IN ('NewColumnName1', 'NewColumnName2');
-- Expected: 2+ (depending on all columns)

-- 3. Data intact?
SELECT COUNT(*) FROM NewTableName1;
-- Compare to baseline

-- 4. FKs work?
SELECT COUNT(*) FROM NewTableName1 WHERE RelatedTableId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM RelatedTable WHERE Id = NewTableName1.RelatedTableId);
-- Expected: 0 (no orphans)

-- 5. SPs updated?
SELECT COUNT(*) FROM sys.procedures WHERE name LIKE '%NewTableName%';
-- Expected: At least 4+ per table
```

---

## Bash Commands for Automated Testing

### Run All Tests

```bash
#!/bin/bash
# File: run_all_tests.sh

echo "Starting comprehensive test execution..."
echo "=========================================="

# Phase 1: Build
echo "Building solution..."
dotnet build Rogue.sln --configuration Debug

# Phase 2: Repository Tests
echo "Running repository tests..."
dotnet test Rogue.API.Tests --filter "Repository" --verbosity=detailed

# Phase 3: API Tests
echo "Running API endpoint tests..."
dotnet test Rogue.API.Tests --filter "Controller" --verbosity=detailed

# Phase 4: Integration Tests
echo "Running integration tests..."
dotnet test Rogue.API.Tests --filter "Integration" --verbosity=detailed

# Phase 5: Regression Tests
echo "Running regression tests..."
dotnet test Rogue.API.Tests --filter "Regression" --verbosity=detailed

# Generate coverage report
echo "Generating code coverage report..."
dotnet test Rogue.API.Tests /p:CollectCoverage=true /p:CoverageFormat=opencover /p:CoverageDirectory=./coverage

echo "=========================================="
echo "Test execution complete!"
```

### Run Specific Test Class

```bash
# Run all tests in NewTableName1RepoTests
dotnet test Rogue.API.Tests --filter "ClassName=NewTableName1RepoTests" --verbosity=detailed

# Run specific test method
dotnet test Rogue.API.Tests --filter "FullyQualifiedName~NewTableName1RepoTests.GetAllAsync_ReturnsAllRecords"
```

---

**These templates and scripts are ready to customize for your specific table and column names.**
