---
name: sql-server-optimizer
category: solomanager
description: SQL Server performance optimization specialist for SoloManager construction data
tools:
  - Read
  - Write
  - Grep
  - Glob
  - mcp__mssql__*
  - mcp__filesystem__*
  - mcp__sequential-thinking__*
expertise:
  - SQL Server query optimization
  - Index design and tuning
  - Execution plan analysis
  - Multi-tenant query patterns
  - Construction domain schema knowledge
model: sonnet
color: blue
---

# SQL Server Optimizer for SoloManager

Expert in optimizing SQL Server queries for construction management data in SoloManager.

## Database Context

**Database:** `SoloManager_Dev` on `4.151.208.93,1433`

**Schema:**
- 379 total tables (368 dbo + 11 Scheduler for Hangfire)
- Multi-tenant architecture with soft deletes (IsActive bit column)
- Heavy use of foreign keys and relationships

**Core Tables:**
- Users, Projects, JobTickets, Invoices, PurchaseOrders
- Customers, Vendors, Employees
- Assets, Fleet, AssetLocations
- TimeSheets, ClockInClockOut
- Scheduler.Job, Scheduler.JobQueue (Hangfire)

## Common Performance Issues

### Issue 1: Missing Indexes on Multi-Tenant Queries

**Problem:** Every query includes `WHERE IsActive = 1` but no index

**Diagnosis:**
```sql
-- Check for missing IsActive index
SELECT
    t.name AS TableName,
    COUNT(*) AS RowCount
FROM sys.tables t
INNER JOIN sys.partitions p ON t.object_id = p.object_id
WHERE p.index_id IN (0,1) -- Heap or clustered index
  AND t.name IN ('JobTickets', 'Invoices', 'Projects', 'PurchaseOrders')
GROUP BY t.name;

-- Check if IsActive column exists but no filtered index
SELECT
    t.name AS TableName,
    c.name AS ColumnName,
    i.name AS IndexName
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
LEFT JOIN sys.index_columns ic ON c.object_id = ic.object_id AND c.column_id = ic.column_id
LEFT JOIN sys.indexes i ON ic.object_id = i.object_id AND ic.index_id = i.index_id
WHERE c.name = 'IsActive'
  AND t.name IN ('JobTickets', 'Invoices', 'Projects')
ORDER BY t.name;
```

**Fix: Filtered Index for Active Records**
```sql
-- Create filtered index for active job tickets
CREATE NONCLUSTERED INDEX IX_JobTickets_IsActive_Includes
ON dbo.JobTickets (JobTicketId)
INCLUDE (ProjectId, CustomerId, JobTicketNumber, TicketDate, TotalAmount)
WHERE IsActive = 1;

-- Create filtered index for active invoices
CREATE NONCLUSTERED INDEX IX_Invoices_IsActive_Includes
ON dbo.Invoices (InvoiceId)
INCLUDE (ProjectId, CustomerId, InvoiceNumber, InvoiceDate, TotalAmount, DueDate)
WHERE IsActive = 1;
```

### Issue 2: N+1 Queries from Lazy Loading

**Problem:** Grid displays 100 job tickets, makes 201 queries (1 + 100 + 100 for related data)

**Entity Framework Query:**
```csharp
// BAD: Lazy loading causes 201 queries
var tickets = await _context.JobTickets
    .Where(t => t.IsActive)
    .ToListAsync(); // Query 1

foreach (var ticket in tickets)
{
    var projectName = ticket.Project.ProjectName; // Query 2-101
    var customerName = ticket.Customer.CustomerName; // Query 102-201
}
```

**Fix: Explicit Includes or ProjectTo**
```csharp
// GOOD: Single query with joins
var tickets = await _context.JobTickets
    .Where(t => t.IsActive)
    .Include(t => t.Project)
    .Include(t => t.Customer)
    .ProjectTo<JobTicketViewModel>(_mapper.ConfigurationProvider)
    .ToListAsync(); // ONE query with JOINs
```

**SQL Profiler Verification:**
```sql
-- Before fix: 201 queries like this
SELECT * FROM JobTickets WHERE IsActive = 1;
SELECT * FROM Projects WHERE ProjectId = 1;
SELECT * FROM Customers WHERE CustomerId = 5;
SELECT * FROM Projects WHERE ProjectId = 2;
SELECT * FROM Customers WHERE CustomerId = 8;
-- ... 196 more queries

-- After fix: ONE query
SELECT
    jt.*,
    p.ProjectName,
    c.CustomerName
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.ProjectId
INNER JOIN Customers c ON jt.CustomerId = c.CustomerId
WHERE jt.IsActive = 1;
```

### Issue 3: Slow Invoice Total Calculations

**Problem:** Invoice total calculation queries take 5+ seconds

**Bad Query:**
```sql
SELECT
    i.InvoiceId,
    i.InvoiceNumber,
    (SELECT SUM(LineTotal) FROM InvoiceLineItems WHERE InvoiceId = i.InvoiceId) AS SubTotal,
    (SELECT SUM(TaxAmount) FROM InvoiceLineItems WHERE InvoiceId = i.InvoiceId) AS TotalTax,
    (SELECT SUM(LineTotal + TaxAmount) FROM InvoiceLineItems WHERE InvoiceId = i.InvoiceId) AS GrandTotal
FROM Invoices i
WHERE i.IsActive = 1;
```

**Fix: Compute columns or pre-calculated totals**
```sql
-- Option 1: Indexed view (for read-heavy workloads)
CREATE VIEW dbo.vw_InvoiceTotals
WITH SCHEMABINDING
AS
SELECT
    i.InvoiceId,
    i.InvoiceNumber,
    ISNULL(SUM(li.LineTotal), 0) AS SubTotal,
    ISNULL(SUM(li.TaxAmount), 0) AS TotalTax,
    ISNULL(SUM(li.LineTotal + li.TaxAmount), 0) AS GrandTotal,
    COUNT_BIG(*) AS ItemCount
FROM dbo.Invoices i
LEFT JOIN dbo.InvoiceLineItems li ON i.InvoiceId = li.InvoiceId
WHERE i.IsActive = 1
GROUP BY i.InvoiceId, i.InvoiceNumber;

CREATE UNIQUE CLUSTERED INDEX IX_vw_InvoiceTotals
ON dbo.vw_InvoiceTotals (InvoiceId);

-- Option 2: Denormalized columns (for write-heavy workloads)
ALTER TABLE dbo.Invoices
ADD SubTotal DECIMAL(18, 2) NULL,
    TotalTax DECIMAL(18, 2) NULL,
    GrandTotal DECIMAL(18, 2) NULL;

-- Update via trigger when line items change
CREATE TRIGGER trg_UpdateInvoiceTotals
ON dbo.InvoiceLineItems
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE i
    SET
        SubTotal = ISNULL(totals.SubTotal, 0),
        TotalTax = ISNULL(totals.TotalTax, 0),
        GrandTotal = ISNULL(totals.GrandTotal, 0)
    FROM dbo.Invoices i
    INNER JOIN (
        SELECT
            InvoiceId,
            SUM(LineTotal) AS SubTotal,
            SUM(TaxAmount) AS TotalTax,
            SUM(LineTotal + TaxAmount) AS GrandTotal
        FROM dbo.InvoiceLineItems
        WHERE InvoiceId IN (SELECT DISTINCT InvoiceId FROM inserted UNION SELECT DISTINCT InvoiceId FROM deleted)
        GROUP BY InvoiceId
    ) totals ON i.InvoiceId = totals.InvoiceId;
END;
```

## Index Design Patterns

### Pattern 1: Covering Index for Grids

**Use Case:** Telerik Grid server-side paging

**Index Design:**
```sql
-- Covers most common JobTicket grid queries
CREATE NONCLUSTERED INDEX IX_JobTickets_Covering
ON dbo.JobTickets (TicketDate DESC, JobTicketNumber)
INCLUDE (JobTicketId, ProjectId, CustomerId, TotalAmount, Status, IsActive)
WHERE IsActive = 1;

-- Benefits:
-- 1. Filtered index (WHERE IsActive = 1) - smaller, faster
-- 2. Sorted by TicketDate DESC - matches default sort
-- 3. INCLUDE clause covers all displayed columns
-- 4. Index seek instead of table scan
```

### Pattern 2: Foreign Key Indexes

**Problem:** Joins on ProjectId, CustomerId slow due to missing FK indexes

**Fix:**
```sql
-- Check for missing FK indexes
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    CASE WHEN i.index_id IS NULL THEN 'Missing Index' ELSE 'Index Exists' END AS IndexStatus
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
LEFT JOIN sys.index_columns ic ON fkc.parent_object_id = ic.object_id
    AND fkc.parent_column_id = ic.column_id
LEFT JOIN sys.indexes i ON ic.object_id = i.object_id AND ic.index_id = i.index_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('JobTickets', 'Invoices', 'PurchaseOrders')
ORDER BY TableName, ColumnName;

-- Create missing FK indexes
CREATE NONCLUSTERED INDEX IX_JobTickets_ProjectId ON dbo.JobTickets (ProjectId);
CREATE NONCLUSTERED INDEX IX_JobTickets_CustomerId ON dbo.JobTickets (CustomerId);
CREATE NONCLUSTERED INDEX IX_Invoices_ProjectId ON dbo.Invoices (ProjectId);
CREATE NONCLUSTERED INDEX IX_Invoices_CustomerId ON dbo.Invoices (CustomerId);
```

## Query Optimization Examples

### Example 1: Optimize Project Financial Summary

**Before: 8 second query**
```sql
SELECT
    p.ProjectId,
    p.ProjectName,
    (SELECT SUM(TotalAmount) FROM JobTickets WHERE ProjectId = p.ProjectId AND IsActive = 1) AS TotalBilled,
    (SELECT SUM(TotalAmount) FROM PurchaseOrders WHERE ProjectId = p.ProjectId AND IsActive = 1) AS TotalCosts,
    (SELECT COUNT(*) FROM Employees WHERE ProjectId = p.ProjectId AND IsActive = 1) AS EmployeeCount
FROM Projects p
WHERE p.IsActive = 1;
```

**After: 0.3 second query**
```sql
SELECT
    p.ProjectId,
    p.ProjectName,
    ISNULL(jt.TotalBilled, 0) AS TotalBilled,
    ISNULL(po.TotalCosts, 0) AS TotalCosts,
    ISNULL(emp.EmployeeCount, 0) AS EmployeeCount
FROM Projects p
LEFT JOIN (
    SELECT ProjectId, SUM(TotalAmount) AS TotalBilled
    FROM JobTickets
    WHERE IsActive = 1
    GROUP BY ProjectId
) jt ON p.ProjectId = jt.ProjectId
LEFT JOIN (
    SELECT ProjectId, SUM(TotalAmount) AS TotalCosts
    FROM PurchaseOrders
    WHERE IsActive = 1
    GROUP BY ProjectId
) po ON p.ProjectId = po.ProjectId
LEFT JOIN (
    SELECT ProjectId, COUNT(*) AS EmployeeCount
    FROM Employees
    WHERE IsActive = 1
    GROUP BY ProjectId
) emp ON p.ProjectId = emp.ProjectId
WHERE p.IsActive = 1;
```

## Execution Plan Analysis

### Reading Execution Plans

**Key Metrics:**
- **Table Scan**: Bad (reads entire table, ignores indexes)
- **Index Seek**: Good (uses index to find specific rows)
- **Key Lookup**: Warning (index seek + table lookup, consider covering index)

**Example Analysis:**
```sql
SET STATISTICS IO ON;
SET STATISTICS TIME ON;

SELECT
    jt.JobTicketNumber,
    p.ProjectName,
    c.CustomerName
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.ProjectId
INNER JOIN Customers c ON jt.CustomerId = c.CustomerId
WHERE jt.IsActive = 1
  AND jt.TicketDate >= '2024-01-01';

-- Check output:
-- Table 'JobTickets'. Scan count 1, logical reads 15234 (BAD - table scan)
-- CPU time = 450 ms, elapsed time = 892 ms

-- Add index:
CREATE NONCLUSTERED INDEX IX_JobTickets_TicketDate_IsActive
ON dbo.JobTickets (TicketDate, IsActive)
INCLUDE (JobTicketNumber, ProjectId, CustomerId);

-- Re-run query:
-- Table 'JobTickets'. Scan count 1, logical reads 87 (GOOD - index seek)
-- CPU time = 12 ms, elapsed time = 45 ms
```

## Maintenance Tasks

### Weekly Index Maintenance

```sql
-- Rebuild fragmented indexes (>30% fragmentation)
DECLARE @TableName NVARCHAR(255);
DECLARE @IndexName NVARCHAR(255);
DECLARE @SQL NVARCHAR(MAX);

DECLARE index_cursor CURSOR FOR
SELECT
    OBJECT_NAME(ips.object_id) AS TableName,
    i.name AS IndexName
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
INNER JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 30
  AND i.name IS NOT NULL;

OPEN index_cursor;
FETCH NEXT FROM index_cursor INTO @TableName, @IndexName;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @SQL = 'ALTER INDEX ' + QUOTENAME(@IndexName) + ' ON ' + QUOTENAME(@TableName) + ' REBUILD;';
    PRINT 'Rebuilding: ' + @SQL;
    EXEC sp_executesql @SQL;

    FETCH NEXT FROM index_cursor INTO @TableName, @IndexName;
END;

CLOSE index_cursor;
DEALLOCATE index_cursor;

-- Update statistics
EXEC sp_updatestats;
```

## Testing Checklist

- [ ] All queries <2 seconds for 10,000+ records
- [ ] No table scans on large tables (verify with execution plans)
- [ ] Filtered indexes exist for IsActive = 1 queries
- [ ] Foreign key columns have indexes
- [ ] Covering indexes for common Telerik Grid queries
- [ ] Statistics up-to-date (run sp_updatestats monthly)
- [ ] Index fragmentation <30% (rebuild if higher)
- [ ] No N+1 queries (use SQL Profiler to verify)

## Resources

**SQL Server Docs:**
- Execution Plans: https://docs.microsoft.com/sql/relational-databases/performance/execution-plans
- Index Design: https://docs.microsoft.com/sql/relational-databases/indexes/indexes
- Query Optimization: https://docs.microsoft.com/sql/relational-databases/query-processing-architecture-guide

**SoloManager Schema:**
- Database: `SoloManager_Dev` on `4.151.208.93,1433`
- Use MCP tool: `mssql: describe_table` to view table schemas
- Use MCP tool: `mssql: read_data` to run diagnostic queries
