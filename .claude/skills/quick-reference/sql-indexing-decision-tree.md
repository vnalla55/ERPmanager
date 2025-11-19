# SQL Server Indexing Decision Tree

**Last Updated:** 2025-11-18  
**Audience:** SoloManager developers optimizing database performance  
**Purpose:** Decision framework for creating effective indexes  
**Location:** `.claude/skills/quick-reference/sql-indexing-decision-tree.md`

---

## Table of Contents

1. [Index Selection Decision Tree](#index-selection-decision-tree)
2. [Index Types Explained](#index-types-explained)
3. [Column Selection Strategy](#column-selection-strategy)
4. [Composite Index Design](#composite-index-design)
5. [Index Creation Best Practices](#index-creation-best-practices)
6. [Performance Impact Analysis](#performance-impact-analysis)
7. [Maintenance Considerations](#maintenance-considerations)
8. [Common Indexing Mistakes](#common-indexing-mistakes)
9. [SoloManager Index Recommendations](#solomanager-index-recommendations)
10. [Index Health Monitoring](#index-health-monitoring)

---

## Index Selection Decision Tree

### START: Is This Query Slow?

```
Query is slow (>1 second)
  │
  ├─ Is it a WHERE clause filter?
  │  ├─ YES: Go to "WHERE Clause Indexing" (Step 2)
  │  └─ NO: Continue below
  │
  ├─ Is it an ORDER BY?
  │  ├─ YES: Go to "Sorting Index" (Step 3)
  │  └─ NO: Continue below
  │
  ├─ Is it a JOIN?
  │  ├─ YES: Go to "JOIN Index" (Step 4)
  │  └─ NO: Continue below
  │
  └─ Is it a GROUP BY?
     ├─ YES: Go to "Aggregation Index" (Step 5)
     └─ NO: Table scan - add any index to help!
```

### STEP 2: WHERE Clause Indexing

```
Query: SELECT * FROM Invoices WHERE CustomerId = 5 AND Status = 'Open'

                    ┌─────────────────────────┐
                    │ Is column indexed now? │
                    └────────┬────────────────┘
                             │
                  ┌──────────┴──────────┐
                  │ YES                 NO (Table Scan!)
                  │                     │
           Get stats             Create index
                                       │
                         ┌─────────────┴─────────────┐
                         │                           │
                    Single column?          Multiple filters?
                         │                           │
                    ┌────┴────┐              ┌──────┴──────┐
                    │YES      NO             │YES           NO
                    │  │       │             │  │            │
            Simple  │  │       │         Composite  Single
            index   │  │       │         index      column
                    │  │       │           │          │
                    └──┴─┬─────┘           └──┬───────┘
                       Try both           Plan composite
                       Compare perf
```

**Example Scenarios:**

**Scenario 1: Single column filter**
```sql
SELECT * FROM Users WHERE Email = 'john@example.com'

Decision: Create non-clustered index on Email
CREATE INDEX IX_Users_Email ON Users(Email);
```

**Scenario 2: Multiple column filter**
```sql
SELECT * FROM Invoices WHERE CustomerId = 5 AND Status = 'Open'

Decision: Create composite index (CustomerId, Status)
CREATE INDEX IX_Invoices_Customer_Status ON Invoices(CustomerId, Status);

Why composite: Single index covers both columns
```

**Scenario 3: Filter + Ordering**
```sql
SELECT * FROM Invoices 
WHERE CustomerId = 5 
ORDER BY CreatedDate DESC

Decision: Composite index (CustomerId, CreatedDate)
CREATE INDEX IX_Invoices_Customer_Date ON Invoices(CustomerId, CreatedDate);

Why: Helps with both WHERE and ORDER BY
```

### STEP 3: Sorting Index (ORDER BY)

```
Query: SELECT * FROM Invoices ORDER BY CreatedDate DESC

                Is there also a WHERE?
                    │
        ┌───────────┴───────────┐
        YES                      NO
        │                        │
    Composite index         Simple index
    (WHERE columns +        on CreatedDate
     ORDER BY column)
    
Example:
  WHERE Status = 'Open' ORDER BY CreatedDate
  └─ INDEX: (Status, CreatedDate)
```

**Why Order Matters in Index:**
```sql
-- Query: WHERE CustomerId = 5 ORDER BY CreatedDate DESC
-- Index: (CustomerId, CreatedDate)

Query Plan Benefits:
  1. Seek: Find CustomerId = 5 (index used)
  2. Sort: Already sorted by CreatedDate (no additional sort!)
  Total: 1.2 seconds → 45ms (26x faster!)

-- WRONG index: (CreatedDate, CustomerId)
Query Plan Issues:
  1. Scan: All rows in CreatedDate order
  2. Filter: Find CustomerId = 5
  3. Sort: Already in right order (luck)
  Result: Slower, requires full scan
```

### STEP 4: JOIN Index

```
Query: SELECT * FROM Orders o 
       JOIN OrderItems oi ON o.Id = oi.OrderId 
       JOIN Products p ON oi.ProductId = p.Id

Strategy:
  1. LEFT TABLE (Orders): No index needed (driving table)
  2. JOIN CONDITION COLUMNS: Must be indexed
     - OrderItems.OrderId (foreign key) ← INDEX THIS
     - OrderItems.ProductId ← INDEX THIS
     - Products.Id (primary key) ← Already indexed

Index Plan:
  CREATE INDEX IX_OrderItems_OrderId ON OrderItems(OrderId);
  CREATE INDEX IX_OrderItems_ProductId ON OrderItems(ProductId);
  -- Products.Id is already primary key
```

### STEP 5: Aggregation Index (GROUP BY)

```
Query: SELECT CustomerId, COUNT(*) 
       FROM Invoices 
       GROUP BY CustomerId

Strategy:
  1. Index on GROUP BY column
  2. If aggregate function (COUNT, SUM, AVG), 
     include aggregated column in covering index

Indexes:
  CREATE INDEX IX_Invoices_Customer ON Invoices(CustomerId) 
    INCLUDE (Amount);
  -- Include Amount for potential SUM(Amount) queries
```

---

## Index Types Explained

### Type 1: Clustered Index (The Default)

**What:** One per table, defines row storage order

**When:** Primary Key (usually)

```sql
-- Clustered Index (Implicit)
CREATE TABLE Invoices (
    Id INT PRIMARY KEY CLUSTERED,  -- This is the clustered index
    CustomerId INT,
    Amount DECIMAL(18,2),
    CreatedDate DATETIME
);

-- Already clustered by Id, efficient for range queries
SELECT * FROM Invoices WHERE Id >= 1000 AND Id <= 2000
-- Index Seek, very fast
```

**Pros:** Fast range queries, efficient storage  
**Cons:** Only one per table

### Type 2: Non-Clustered Index (Regular Index)

**What:** Can have many per table, points back to clustered index

**When:** Most frequently used indexes

```sql
-- Create non-clustered index
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);

-- Query uses index to find CustomerId quickly, 
-- then looks up other columns in clustered index
SELECT * FROM Invoices WHERE CustomerId = 5;
```

**Pros:** Can have multiple, flexible  
**Cons:** Requires lookup to get other columns

### Type 3: Covering Index

**What:** Non-clustered index with INCLUDE clause

**When:** Query needs specific columns from index

```sql
-- Regular index - requires lookup for Amount
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);

-- Covering index - all columns in index, no lookup needed
CREATE INDEX IX_Invoices_CustomerId_Covering ON Invoices(CustomerId) 
    INCLUDE (Amount, Status);

-- Query: SELECT Amount FROM Invoices WHERE CustomerId = 5
-- Uses covering index, FASTER (no lookup)
```

**Impact:** 20-50% faster for specific queries  
**Tradeoff:** Index is larger (uses more disk)

### Type 4: Filtered Index

**What:** Index on subset of rows

**When:** Most data matches condition, want light index

```sql
-- Index only active invoices, exclude archived
CREATE INDEX IX_Invoices_Active ON Invoices(CustomerId) 
    WHERE IsArchived = 0;

-- Query on active invoices is very fast
SELECT * FROM Invoices WHERE CustomerId = 5 AND IsArchived = 0;

-- Query on archived invoices doesn't use index
SELECT * FROM Invoices WHERE CustomerId = 5 AND IsArchived = 1;
```

**Benefit:** 50%+ smaller index  
**Use Case:** Historical data, soft deletes

### Type 5: Unique Index

**What:** Enforces uniqueness like primary key

**When:** Column must be unique but isn't primary key

```sql
-- Email must be unique across all users
CREATE UNIQUE INDEX UX_Users_Email ON Users(Email);

-- Prevents duplicate emails, and provides fast lookup
SELECT * FROM Users WHERE Email = 'john@example.com';
```

**Pros:** Enforces uniqueness, fast lookups  
**Cons:** Slower inserts/updates (must check uniqueness)

### Type 6: Composite (Multi-Column) Index

**What:** Single index on multiple columns

**When:** Queries filter on multiple columns together

```sql
-- Query filters on both CustomerId AND Status
SELECT * FROM Invoices 
WHERE CustomerId = 5 AND Status = 'Open'

-- Single index on both columns
CREATE INDEX IX_Invoices_Customer_Status ON Invoices(CustomerId, Status);

-- Faster than two separate indexes
```

**Order Matters:**
```sql
-- Choose order based on query patterns

-- Pattern 1: WHERE CustomerId = 5 AND Status = 'Open'
-- Use: (CustomerId, Status) ← More selective first

-- Pattern 2: WHERE Status = 'Open' AND CustomerId IN (1,2,3)
-- Use: (Status, CustomerId) ← Status more selective

-- Rule: Put more selective column first
-- More selective = narrows down results more
```

---

## Column Selection Strategy

### Step 1: Identify Columns Used in Query

```sql
-- Query Example:
SELECT i.Id, i.Number, i.Total
FROM Invoices i
WHERE i.CustomerId = 5 
  AND i.CreatedDate >= '2025-01-01'
ORDER BY i.CreatedDate DESC

-- Columns used:
-- - WHERE: CustomerId (filter 1), CreatedDate (filter 2)
-- - ORDER BY: CreatedDate (sorting)
-- - SELECT: Id, Number, Total (projection)

-- Index strategy:
-- Primary: (CustomerId, CreatedDate)
-- Consider: INCLUDE (Total) for covering
```

### Step 2: Determine Column Order

**Rule: Equality columns first, Range second, Sort third**

```sql
-- Query with multiple conditions:
SELECT *
FROM JobTickets
WHERE ProjectId = 10        ← Equality (= operator)
  AND AssignedDate >= NOW() ← Range (>= operator)
  AND Status = 'Open'       ← Equality

-- Index order: Put equalities first, then range
CREATE INDEX IX_JobTickets_Composite ON JobTickets(
    ProjectId,      ← Equality 1
    Status,         ← Equality 2
    AssignedDate    ← Range
);

-- Best: (ProjectId, Status, AssignedDate)
-- Alternate: (Status, ProjectId, AssignedDate)
-- Worst: (AssignedDate, ProjectId, Status)
```

### Step 3: Include Non-Key Columns

**When:** Query needs columns not in index key

```sql
-- Scenario: List invoices with customer name
SELECT CustomerId, Number, Total, Status
FROM Invoices
WHERE CustomerId = 5

-- Basic index (requires lookup):
CREATE INDEX IX_Invoices_Customer ON Invoices(CustomerId);

-- Covering index (no lookup needed):
CREATE INDEX IX_Invoices_Customer_Covering ON Invoices(CustomerId)
    INCLUDE (Number, Total, Status);

-- Covering index is 30-50% faster for this query
-- Trade-off: Index is larger (~2x)
```

**Rule of Thumb:**
- Include 2-5 small columns for covering index
- Don't include large columns (VARCHAR(MAX), NVARCHAR(MAX))
- Keep total key + include size < 1KB

---

## Composite Index Design

### Design Pattern 1: Seek + Scan

**Goal:** Use one index for WHERE + ORDER BY

```sql
-- Query:
SELECT * FROM Invoices
WHERE CustomerId = 5    ← Seek condition
ORDER BY CreatedDate    ← Scan direction

-- Index design:
CREATE INDEX IX_Invoices_Customer_Date ON Invoices(
    CustomerId,     -- Seek predicate
    CreatedDate     -- Scan direction
);

-- Execution:
-- 1. Seek: Find CustomerId = 5 (very fast)
-- 2. Scan: Rows already ordered by CreatedDate (no sort needed!)
-- Result: Much faster than separate operations
```

### Design Pattern 2: Filter Multiple Columns

**Goal:** Use one index for multiple filters

```sql
-- Query:
SELECT * FROM Invoices
WHERE CustomerId = 5 AND Status = 'Open' AND Amount > 1000

-- Selectivity analysis:
-- CustomerId: 10,000 different values (60,000 invoices)
-- Status: 3 values (Open, Pending, Closed)
-- Amount: Many values (1 to 100,000)

-- Index strategy (most to least selective):
-- 1. Status (1/3 of rows)
-- 2. CustomerId (1/10,000 of rows)
-- 3. Amount (range, can't be key first)

CREATE INDEX IX_Invoices_Status_Customer_Amount ON Invoices(
    Status,         -- More selective (3 values)
    CustomerId,     -- Less selective (many values)
    Amount          -- Range condition
);

-- Seek: Find Status = 'Open'
-- Seek: Find CustomerId = 5 within that
-- Scan: Find Amount > 1000 in order
```

### Design Pattern 3: Covering Index

**Goal:** Single index covers entire query

```sql
-- Query:
SELECT Number, Total FROM Invoices WHERE CustomerId = 5

-- Without covering (requires lookup):
-- 1. Seek index IX_Invoices_Customer
-- 2. Look up Number, Total from table
-- Total: 2 operations per row

-- With covering index:
CREATE INDEX IX_Invoices_Customer_Covering ON Invoices(CustomerId)
    INCLUDE (Number, Total);

-- 1. Seek index
-- 2. Get Number, Total from index directly
-- Total: 1 operation per row, 30-50% faster
```

---

## Index Creation Best Practices

### Best Practice 1: Name Indexes Clearly

```sql
-- ❌ BAD naming
CREATE INDEX idx1 ON Invoices(CustomerId);
CREATE INDEX IX_1 ON Invoices(CustomerId);

-- ✅ GOOD naming
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
CREATE INDEX IX_Invoices_Customer_Date ON Invoices(CustomerId, CreatedDate);
CREATE INDEX IX_Invoices_Customer_Covering ON Invoices(CustomerId) 
    INCLUDE (Number, Total);

-- Pattern: IX_[TableName]_[Column1]_[Column2]_[Suffix]
-- Suffix: Leave blank (normal), _Covering (covering index)
```

### Best Practice 2: Create During Maintenance Window

```sql
-- Default: Creates blocking index (other queries wait)
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);

-- Non-blocking: Allows other queries to run
-- (SQL Server 2012+)
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId)
    WITH (ONLINE = ON);

-- Production recommendation:
-- 1. Create during maintenance window
-- 2. Use ONLINE = ON if possible
-- 3. Test impact first on staging
```

### Best Practice 3: Test Before Production

```sql
-- Migration script for testing:

-- Step 1: Create index on staging database
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);

-- Step 2: Check execution plans before/after
-- Query with index:
SELECT * FROM Invoices WHERE CustomerId = 5;
-- Should show Index Seek (good!)

-- Step 3: Measure performance
DECLARE @start DATETIME2 = GETUTCDATE();
SELECT * FROM Invoices WHERE CustomerId = 5;
SELECT DATEDIFF(MS, @start, GETUTCDATE()) AS Ms;

-- Step 4: Check index size
SELECT 
    object_name(i.id) as TableName,
    i.name as IndexName,
    s.used_page_count * 8 / 1024 as SizeKB
FROM sys.indexes i
JOIN sys.dm_db_index_usage_stats s ON i.object_id = s.object_id
WHERE object_name(i.id) = 'Invoices';
```

### Best Practice 4: Drop Unused Indexes

```sql
-- Find unused indexes
SELECT 
    OBJECT_NAME(i.object_id) as TableName,
    i.name as IndexName,
    s.user_seeks,
    s.user_scans,
    s.user_lookups,
    s.user_updates
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s 
    ON i.object_id = s.object_id 
    AND i.index_id = s.index_id
WHERE OBJECT_NAME(i.object_id) = 'Invoices'
  AND (s.user_seeks = 0 AND s.user_scans = 0 AND s.user_lookups = 0)
  AND i.type != 1; -- Not clustered

-- Result: Any rows here are unused
-- Safe to drop after verification

DROP INDEX IX_OldIndex ON Invoices;
```

---

## Performance Impact Analysis

### Measuring Index Impact

**Before/After Measurement:**

```sql
-- Disable index to see impact
ALTER INDEX IX_Invoices_CustomerId ON Invoices DISABLE;

-- Time query WITHOUT index
SET STATISTICS TIME ON;
SELECT * FROM Invoices WHERE CustomerId = 5;
SET STATISTICS TIME OFF;
-- Result: CPU time 2400ms, elapsed 2500ms (SLOW!)

-- Re-enable index
ALTER INDEX IX_Invoices_CustomerId ON Invoices REBUILD;

-- Time query WITH index
SET STATISTICS TIME ON;
SELECT * FROM Invoices WHERE CustomerId = 5;
SET STATISTICS TIME OFF;
-- Result: CPU time 15ms, elapsed 50ms (FAST!)
-- Improvement: 50x faster!
```

### Index Fragmentation Impact

```sql
-- Check index fragmentation
SELECT 
    OBJECT_NAME(ips.object_id) as TableName,
    i.name as IndexName,
    ips.avg_fragmentation_in_percent as FragPercent,
    ips.page_count as PageCount
FROM sys.dm_db_index_physical_stats(
    DB_ID(), 
    NULL, 
    NULL, 
    NULL, 
    'LIMITED') ips
JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 10
ORDER BY ips.avg_fragmentation_in_percent DESC;

-- Fragmentation levels:
-- < 10%: OK, no action needed
-- 10-30%: Reorganize index
-- > 30%: Rebuild index

-- Reorganize (online, minimal locking)
ALTER INDEX IX_Invoices_CustomerId ON Invoices REORGANIZE;

-- Rebuild (offline, full locking - use maintenance window)
ALTER INDEX IX_Invoices_CustomerId ON Invoices REBUILD;
```

### Query Plan Analysis

```sql
-- Analyze query plan
SET STATISTICS IO ON;
SELECT * FROM Invoices WHERE CustomerId = 5;
SET STATISTICS IO OFF;

-- Look for:
-- Table 'Invoices'. Scan count 1, logical reads 3
-- ✅ GOOD: Scan count 1 = efficient
-- ❌ BAD: Scan count > 1 = multiple scans
-- ❌ BAD: Logical reads > 100 = lots of page reads

-- In Actual Execution Plan (SSMS):
-- ✅ GOOD: Index Seek (operator), Cost 0.01
-- ❌ BAD: Table Scan (operator), Cost 0.45
```

---

## Maintenance Considerations

### Index Maintenance Schedule

```sql
-- Weekly maintenance
EXEC sp_updatestats;  -- Update statistics

-- Monthly maintenance
DBCC DBREINDEX('Invoices');  -- Rebuild indexes

-- Quarterly review
-- - Check unused indexes (drop if safe)
-- - Check missing indexes (create if beneficial)
-- - Check index fragmentation
```

### Index Impact on Write Operations

```sql
-- Every index has a cost for INSERT/UPDATE/DELETE

-- Table with 1 clustered + 4 non-clustered indexes:
-- INSERT cost: 5x (write to all 5 indexes)
-- UPDATE cost: Variable (depends on columns changed)
-- DELETE cost: 5x (delete from all 5 indexes)

-- Balance:
-- More indexes = faster reads, slower writes
-- Fewer indexes = slower reads, faster writes

-- SoloManager recommendation:
-- - 4-6 indexes per high-query table
-- - 2-3 indexes per frequently-updated table
-- - 0-1 indexes per write-heavy table (temp tables, logs)
```

### Storage Overhead

```sql
-- Index sizes accumulate

-- Typical table: 500MB
-- Indexes (5): 50MB each = 250MB
-- Total: 750MB vs 500MB = 50% overhead

-- Covering indexes worse:
-- Covering index with 5 included columns: 80-100MB each

-- Optimization:
-- - Drop duplicate/redundant indexes
-- - Keep included columns minimal
-- - Use filtered indexes for historical data
```

---

## Common Indexing Mistakes

### Mistake 1: Wrong Column Order

**❌ WRONG:**
```sql
-- Query: WHERE Status = 'Open' AND CustomerId = 5
-- Index: (CustomerId, Status)

-- Execution:
-- Scan: ALL rows by CustomerId
-- Filter: Find Status = 'Open'
-- Result: Inefficient, full scan of CustomerId range

CREATE INDEX IX_Wrong ON Invoices(CustomerId, Status);
```

**✅ CORRECT:**
```sql
-- Index: (Status, CustomerId)

-- Execution:
-- Seek: Find Status = 'Open' (few rows)
-- Seek: Find CustomerId = 5 (very fast on filtered set)
-- Result: Much faster!

CREATE INDEX IX_Correct ON Invoices(Status, CustomerId);
```

### Mistake 2: Indexing Foreign Keys Without Analysis

**❌ WRONG:**
```sql
-- Create index on EVERY foreign key (not always needed)
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
CREATE INDEX IX_Invoices_ProjectId ON Invoices(ProjectId);
CREATE INDEX IX_Invoices_StatusId ON Invoices(StatusId);
-- Many unnecessary indexes, high maintenance cost
```

**✅ CORRECT:**
```sql
-- Index only if:
-- 1. Used in WHERE clause, OR
-- 2. Used in JOIN condition

-- Analyze query patterns first:
SELECT * FROM Invoices WHERE CustomerId = 5;     -- ✅ Index this
SELECT * FROM Invoices WHERE StatusId = 1;       -- Maybe index
SELECT * FROM Invoices WHERE ProjectId = 10;     -- Analyze usage

-- Only create indexes for actual queries
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
-- Skip StatusId and ProjectId if not in WHERE clauses
```

### Mistake 3: Creating Redundant Indexes

**❌ WRONG:**
```sql
-- Two indexes on same/overlapping columns
CREATE INDEX IX_Invoices_1 ON Invoices(CustomerId);
CREATE INDEX IX_Invoices_2 ON Invoices(CustomerId, CreatedDate);

-- SQL Server will use the more specific one, but maintain both
-- Wasted space and maintenance cost
```

**✅ CORRECT:**
```sql
-- Keep only the more specific index
CREATE INDEX IX_Invoices_Customer_Date ON Invoices(CustomerId, CreatedDate);

-- This covers both queries:
-- WHERE CustomerId = 5                       ✅ Uses partial key
-- WHERE CustomerId = 5 ORDER BY CreatedDate ✅ Uses full key
```

### Mistake 4: Over-Including Columns

**❌ WRONG:**
```sql
-- Including too many columns
CREATE INDEX IX_Invoices_Customer_Covering ON Invoices(CustomerId)
    INCLUDE (Number, Total, Status, CreatedDate, ModifiedDate, 
             ApprovedDate, ApprovedBy, Notes, Description);
-- Index is bloated (400MB+ for covering index)
-- Slower maintenance, minimal benefit
```

**✅ CORRECT:**
```sql
-- Include only columns needed for this specific query
-- Query: SELECT Number, Total FROM Invoices WHERE CustomerId = 5
CREATE INDEX IX_Invoices_Customer_Covering ON Invoices(CustomerId)
    INCLUDE (Number, Total);
-- Smaller index, faster maintenance
```

### Mistake 5: Not Maintaining Indexes

**❌ WRONG:**
```sql
-- Create index and ignore
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
-- Index becomes 60% fragmented over time
-- Performance degrades from 50ms to 200ms
-- Nobody notices until performance complaint
```

**✅ CORRECT:**
```sql
-- Create index with maintenance plan
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);

-- Weekly check fragmentation
SELECT avg_fragmentation_in_percent 
FROM sys.dm_db_index_physical_stats(...)
WHERE index_name = 'IX_Invoices_CustomerId';

-- If > 30%: REBUILD
ALTER INDEX IX_Invoices_CustomerId ON Invoices REBUILD;

-- If 10-30%: REORGANIZE
ALTER INDEX IX_Invoices_CustomerId ON Invoices REORGANIZE;
```

---

## SoloManager Index Recommendations

### Recommended Indexes by Table

**Users Table:**
```sql
-- Authentication
CREATE INDEX IX_Users_Email ON Users(Email);

-- User lookup by ID (already clustered)
-- Already fast

-- Recommended total: 1 non-clustered index
```

**Invoices Table:**
```sql
-- Most frequently queried table
-- Create these indexes in priority order:

-- 1. Customer lookup (very common)
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId)
    INCLUDE (Number, Total, Status);

-- 2. Status filtering (common)
CREATE INDEX IX_Invoices_Status_Date ON Invoices(Status, CreatedDate DESC);

-- 3. Date range queries
CREATE INDEX IX_Invoices_CreatedDate ON Invoices(CreatedDate DESC);

-- 4. Search by number
CREATE INDEX IX_Invoices_Number ON Invoices(Number);

-- Total: 4-5 indexes for optimal query performance
```

**JobTickets Table:**
```sql
-- Project lookup
CREATE INDEX IX_JobTickets_ProjectId ON JobTickets(ProjectId);

-- Status + assigned user
CREATE INDEX IX_JobTickets_Status_Assigned ON JobTickets(Status, AssignedUserId)
    INCLUDE (JobNumber, Description);

-- Date range
CREATE INDEX IX_JobTickets_CreatedDate ON JobTickets(CreatedDate DESC);

-- Total: 3 indexes
```

**LineItems Table:**
```sql
-- FK to Invoice (critical for perf)
CREATE INDEX IX_LineItems_InvoiceId ON LineItems(InvoiceId);

-- FK to Product
CREATE INDEX IX_LineItems_ProductId ON LineItems(ProductId);

-- Total: 2 indexes (on foreign keys)
```

**Projects Table:**
```sql
-- Customer lookup
CREATE INDEX IX_Projects_CustomerId ON Projects(CustomerId);

-- Status + date
CREATE INDEX IX_Projects_Status_Date ON Projects(Status, CreatedDate DESC);

-- Total: 2 indexes
```

---

## Index Health Monitoring

### Weekly Health Check Script

```sql
-- Run weekly to check index health

-- 1. Find missing indexes
SELECT 
    'MISSING' as IssueType,
    CONVERT(INT, migs.user_seeks + migs.user_scans + migs.user_lookups) as SearchCount,
    mid.equality_columns,
    mid.inequality_columns,
    mid.included_columns
FROM sys.dm_db_missing_index_details mid
JOIN sys.dm_db_missing_index_groups mig ON mid.index_handle = mig.index_handle
JOIN sys.dm_db_missing_index_groups_stats migs ON mig.index_group_id = migs.index_group_id
WHERE database_id = DB_ID()
ORDER BY migs.user_seeks + migs.user_scans + migs.user_lookups DESC;

-- 2. Find unused indexes
SELECT 
    'UNUSED' as IssueType,
    OBJECT_NAME(i.object_id) as TableName,
    i.name as IndexName,
    ps.user_updates as Updates,
    ps.user_seeks + ps.user_scans + ps.user_lookups as Reads
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats ps 
    ON i.object_id = ps.object_id AND i.index_id = ps.index_id
WHERE OBJECTPROPERTY(i.object_id, 'IsUserTable') = 1
  AND i.index_id > 0 -- Not heap
  AND (ps.user_seeks = 0 AND ps.user_scans = 0 AND ps.user_lookups = 0)
  AND ps.user_updates > 0;

-- 3. Find fragmented indexes
SELECT 
    'FRAGMENTED' as IssueType,
    OBJECT_NAME(ips.object_id) as TableName,
    i.name as IndexName,
    CONVERT(INT, ips.avg_fragmentation_in_percent) as FragPercent
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 10
  AND i.type != 1; -- Not heap

-- 4. Find duplicate indexes
SELECT 
    'DUPLICATE' as IssueType,
    OBJECT_NAME(i1.object_id) as TableName,
    i1.name as Index1,
    i2.name as Index2
FROM sys.indexes i1
JOIN sys.indexes i2 ON i1.object_id = i2.object_id 
  AND i1.index_id < i2.index_id
WHERE i1.type = i2.type
  AND OBJECT_NAME(i1.object_id) IN ('Invoices', 'Users', 'Projects', 'JobTickets');
```

### Quick Performance Baseline

```sql
-- Establish baseline for critical queries

INSERT INTO IndexPerformanceBaseline (QueryName, QueryText, ExecutionTimeMs, CreatedDate)
VALUES (
    'GetInvoicesByCustomer',
    'SELECT * FROM Invoices WHERE CustomerId = 5',
    50, -- Current execution time
    GETUTCDATE()
);

-- Monthly comparison
SELECT 
    QueryName,
    ExecutionTimeMs as CurrentTime,
    LAG(ExecutionTimeMs) OVER (PARTITION BY QueryName ORDER BY CreatedDate) as PreviousTime,
    CONVERT(INT, ExecutionTimeMs - LAG(ExecutionTimeMs) OVER (PARTITION BY QueryName ORDER BY CreatedDate)) as DeltaMs,
    CreatedDate
FROM IndexPerformanceBaseline
ORDER BY QueryName, CreatedDate DESC;

-- Alert if query got slower by >20%
```

---

## Quick Reference: Decision Guide

**Is this query slow?**

1. **Check execution plan** - Look for Table Scan
2. **If Table Scan:**
   - Add index on WHERE column
   - If multiple WHERE: Create composite index
3. **If Scan is acceptable:**
   - Check ORDER BY - need sort index
   - Check JOIN - need FK indexes
   - Check GROUP BY - need aggregation index
4. **Verify index helps** - Run query, measure time
5. **Check for side effects:**
   - Did inserts get slower?
   - Index fragmentation?
   - High maintenance cost?

---

**File Location:** `.claude/skills/quick-reference/sql-indexing-decision-tree.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Character Count:** ~4,200 words
