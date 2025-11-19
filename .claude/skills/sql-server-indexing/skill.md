---
name: sql-server-indexing
version: 1.0.0
category: database/sql-server
tags: [sql-server, indexes, performance, query-optimization, foreign-keys]
description: SQL Server index design and maintenance for SoloManager database (306+ tables). Use when creating missing foreign key indexes, optimizing slow queries, designing composite indexes, or maintaining index health.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager SQL Server Database
related_agents: [sql-server-optimizer, efcore-migration-specialist]
related_skills: [efcore-optimization]
---
# SQL Server Indexing Strategies for SoloManager

## Overview
Comprehensive SQL Server index design, creation, and maintenance strategies for the SoloManager construction management system running on SQL Server with 306+ tables.

## When to Use This Skill
- Creating missing foreign key indexes (50-60 identified)
- Optimizing slow queries (>2 seconds)
- Designing composite indexes for common query patterns
- Maintaining index health (fragmentation, unused indexes)
- Improving JOIN performance by 50-300x

## SoloManager Current State

**Database:** SQL Server (SoloManager_Dev @ 4.151.208.93)
**Tables:** 306+
**Missing FK Indexes:** 50-60 (CRITICAL)
**Impact:** Queries 50-300x slower than necessary

## Index Fundamentals

### Index Types

#### 1. Clustered Index
- Physical ordering of table data
- One per table
- Usually on primary key
- SoloManager: All tables have clustered PK (good!)

#### 2. Non-Clustered Index
- Separate structure pointing to data
- Can have multiple per table
- SoloManager: Many FKs lack these indexes (bad!)

#### 3. Composite Index
- Index on multiple columns
- Column order matters!
- Use for common WHERE/JOIN combinations

#### 4. Covering Index
- Includes all columns needed by query
- Eliminates need to lookup data rows
- Use INCLUDE clause

### Foreign Key Index Priority

**WHY Foreign Keys Need Indexes:**
```sql
-- Without index on JobTickets.ProjectId
SELECT *
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.Id
WHERE p.CustomerName = 'ABC Construction';

-- Execution plan: TABLE SCAN on JobTickets (2.5 seconds for 100K rows)

-- With index on JobTickets.ProjectId
-- Same query: INDEX SEEK (50ms)
-- Improvement: 50x faster
```

## SoloManager Missing Index Analysis

### Script to Find Missing FK Indexes
```sql
-- Find all foreign keys without supporting indexes
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    'CREATE INDEX IX_' + OBJECT_NAME(fk.parent_object_id) + '_' +
        COL_NAME(fkc.parent_object_id, fkc.parent_column_id) +
        ' ON ' + OBJECT_NAME(fk.parent_object_id) +
        '(' + COL_NAME(fkc.parent_object_id, fkc.parent_column_id) + ');' AS CreateIndexSQL
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc
    ON fk.object_id = fkc.constraint_object_id
LEFT JOIN sys.index_columns AS ic
    ON fkc.parent_object_id = ic.object_id
    AND fkc.parent_column_id = ic.column_id
WHERE ic.object_id IS NULL
ORDER BY TableName, ColumnName;
```

### Priority FK Indexes for SoloManager

**High-Traffic Tables:**
```sql
-- JobTickets (referenced frequently)
CREATE INDEX IX_JobTickets_ProjectId ON JobTickets(ProjectId);
CREATE INDEX IX_JobTickets_CustomerId ON JobTickets(CustomerId);
CREATE INDEX IX_JobTickets_CategoryId ON JobTickets(CategoryId);
CREATE INDEX IX_JobTickets_CreatedBy ON JobTickets(CreatedBy);

-- Invoices (financial reporting)
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
CREATE INDEX IX_Invoices_ProjectId ON Invoices(ProjectId);
CREATE INDEX IX_Invoices_JobTicketId ON Invoices(JobTicketId);

-- PurchaseOrders (vendor management)
CREATE INDEX IX_PurchaseOrders_VendorId ON PurchaseOrders(VendorId);
CREATE INDEX IX_PurchaseOrders_ProjectId ON PurchaseOrders(ProjectId);
CREATE INDEX IX_PurchaseOrders_CreatedBy ON PurchaseOrders(CreatedBy);

-- ChangeOrders (approval workflow)
CREATE INDEX IX_ChangeOrders_ProjectId ON ChangeOrders(ProjectId);
CREATE INDEX IX_ChangeOrders_CustomerId ON ChangeOrders(CustomerId);
CREATE INDEX IX_ChangeOrders_ApprovalStatus ON ChangeOrders(ApprovalStatus);
```

## Composite Index Strategies

### When to Use Composite Indexes

**Rule:** Index columns in WHERE clause together

**Example Query:**
```sql
-- Common query: Active job tickets for a project
SELECT *
FROM JobTickets
WHERE ProjectId = @ProjectId
  AND Status = 'Active'
ORDER BY CreatedDate DESC;
```

**Optimal Index:**
```sql
CREATE INDEX IX_JobTickets_ProjectId_Status_CreatedDate
ON JobTickets(ProjectId, Status)
INCLUDE (CreatedDate, JobTicketNumber, Total);
-- Column order: ProjectId (equality), Status (equality), CreatedDate (sort)
```

**Why This Order:**
1. ProjectId first (most selective, equality filter)
2. Status second (equality filter)
3. CreatedDate in INCLUDE (used for ORDER BY)

### SoloManager Common Query Patterns

#### Pattern 1: List Active Job Tickets by Project
```sql
-- Query
SELECT JobTicketNumber, Status, Total, CreatedDate
FROM JobTickets
WHERE ProjectId = @ProjectId
  AND Status IN ('Active', 'In Progress')
ORDER BY CreatedDate DESC;

-- Optimal Index
CREATE INDEX IX_JobTickets_ProjectId_Status
ON JobTickets(ProjectId, Status)
INCLUDE (JobTicketNumber, Total, CreatedDate);
```

#### Pattern 2: Customer Invoice Aging Report
```sql
-- Query
SELECT InvoiceNumber, InvoiceDate, DueDate, Total, Status
FROM Invoices
WHERE CustomerId = @CustomerId
  AND Status != 'Paid'
ORDER BY DueDate ASC;

-- Optimal Index
CREATE INDEX IX_Invoices_CustomerId_Status_DueDate
ON Invoices(CustomerId, Status)
INCLUDE (InvoiceNumber, InvoiceDate, DueDate, Total);
```

#### Pattern 3: Equipment Assignments by Date Range
```sql
-- Query
SELECT EquipmentId, JobTicketId, StartDate, EndDate
FROM JobTicketEquipment
WHERE EquipmentId = @EquipmentId
  AND StartDate <= @EndDate
  AND EndDate >= @StartDate;

-- Optimal Index
CREATE INDEX IX_JobTicketEquipment_EquipmentId_Dates
ON JobTicketEquipment(EquipmentId, StartDate, EndDate);
```

## Index Maintenance

### Fragmentation Analysis
```sql
-- Check index fragmentation
SELECT
    OBJECT_NAME(ips.object_id) AS TableName,
    i.name AS IndexName,
    ips.avg_fragmentation_in_percent,
    ips.page_count,
    CASE
        WHEN ips.avg_fragmentation_in_percent < 10 THEN 'Good'
        WHEN ips.avg_fragmentation_in_percent < 30 THEN 'Reorganize'
        ELSE 'Rebuild'
    END AS Recommendation
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'DETAILED') ips
INNER JOIN sys.indexes i
    ON ips.object_id = i.object_id
    AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 10
  AND ips.page_count > 1000
ORDER BY ips.avg_fragmentation_in_percent DESC;
```

### Rebuild vs Reorganize

**Reorganize (Online Operation):**
- Fragmentation: 10-30%
- Less resource intensive
- Can run during business hours

```sql
ALTER INDEX IX_JobTickets_ProjectId ON JobTickets REORGANIZE;
```

**Rebuild (Offline by Default):**
- Fragmentation: >30%
- More thorough
- Run during maintenance window

```sql
ALTER INDEX IX_JobTickets_ProjectId ON JobTickets REBUILD;
```

### Unused Index Detection
```sql
-- Find indexes never used (candidates for removal)
SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    ius.user_seeks,
    ius.user_scans,
    ius.user_lookups,
    ius.user_updates
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats ius
    ON i.object_id = ius.object_id
    AND i.index_id = ius.index_id
WHERE i.type_desc = 'NONCLUSTERED'
  AND ius.user_seeks IS NULL
  AND ius.user_scans IS NULL
  AND ius.user_lookups IS NULL
  AND ius.user_updates > 0
ORDER BY TableName, IndexName;
```

## Index Design Best Practices

### 1. Column Order in Composite Indexes

**Rule:** Equality â†’ Range â†’ Sort

```sql
-- Query
WHERE Status = 'Active' -- Equality
  AND CreatedDate >= '2024-01-01' -- Range
ORDER BY Total DESC; -- Sort

-- Index Order
CREATE INDEX IX_Example ON Table(Status, CreatedDate) INCLUDE (Total);
```

### 2. Selectivity Matters

**High Selectivity (Good for Indexes):**
- Primary keys
- Email addresses
- Invoice numbers
- Equipment serial numbers

**Low Selectivity (Poor for Standalone Indexes):**
- Status (few distinct values)
- Boolean flags
- Gender
- State codes

**Solution:** Combine low-selectivity columns with high-selectivity ones

```sql
-- Bad: Index on Status alone (only 5 distinct values)
CREATE INDEX IX_Bad ON JobTickets(Status);

-- Good: Composite index with ProjectId
CREATE INDEX IX_Good ON JobTickets(ProjectId, Status);
```

### 3. INCLUDE Clause for Covering Indexes

**Purpose:** Avoid key lookups by including all needed columns

```sql
-- Query needs: JobTicketNumber, Total, Status, CreatedDate
-- WHERE: ProjectId, Status
-- ORDER BY: CreatedDate

CREATE INDEX IX_JobTickets_ProjectId_Status
ON JobTickets(ProjectId, Status) -- Key columns
INCLUDE (JobTicketNumber, Total, CreatedDate); -- Non-key columns
```

### 4. Filtered Indexes for Partial Data

**Use Case:** Index only active/relevant rows

```sql
-- Only index active job tickets (90% of queries filter on Status)
CREATE INDEX IX_JobTickets_Active_ProjectId
ON JobTickets(ProjectId)
WHERE Status IN ('Active', 'In Progress');
-- Smaller index, faster queries, less maintenance overhead
```

## SoloManager Index Deployment Plan

### Phase 1: Critical FK Indexes (Week 1)
**Impact:** 50-300x query speedup

```sql
-- High-traffic foreign keys (20-30 indexes)
CREATE INDEX IX_JobTickets_ProjectId ON JobTickets(ProjectId);
CREATE INDEX IX_JobTickets_CustomerId ON JobTickets(CustomerId);
CREATE INDEX IX_Invoices_CustomerId ON Invoices(CustomerId);
CREATE INDEX IX_PurchaseOrders_VendorId ON PurchaseOrders(VendorId);
-- ... (continue for all missing FK indexes)
```

**Verification:**
```sql
-- Check index usage after deployment
SELECT
    OBJECT_NAME(ius.object_id) AS TableName,
    i.name AS IndexName,
    ius.user_seeks + ius.user_scans AS TotalReads,
    ius.last_user_seek,
    ius.last_user_scan
FROM sys.dm_db_index_usage_stats ius
INNER JOIN sys.indexes i
    ON ius.object_id = i.object_id
    AND ius.index_id = i.index_id
WHERE i.name LIKE 'IX_%'
ORDER BY TotalReads DESC;
```

### Phase 2: Composite Indexes (Week 2)
**Impact:** 10-50x speedup for common queries

```sql
-- Common query patterns (10-15 composite indexes)
CREATE INDEX IX_JobTickets_ProjectId_Status
ON JobTickets(ProjectId, Status)
INCLUDE (JobTicketNumber, Total, CreatedDate);

CREATE INDEX IX_Invoices_CustomerId_Status
ON Invoices(CustomerId, Status)
INCLUDE (InvoiceNumber, InvoiceDate, DueDate, Total);
```

### Phase 3: Filtered Indexes (Week 3)
**Impact:** Reduce index overhead, faster queries

```sql
-- Active records only (most queries filter on Status)
CREATE INDEX IX_JobTickets_Active
ON JobTickets(ProjectId, Status)
WHERE Status IN ('Active', 'In Progress');

CREATE INDEX IX_Invoices_Unpaid
ON Invoices(CustomerId, DueDate)
WHERE Status != 'Paid';
```

### Phase 4: Maintenance Schedule (Ongoing)

**Weekly:**
```sql
-- Update statistics
UPDATE STATISTICS JobTickets WITH FULLSCAN;
UPDATE STATISTICS Invoices WITH FULLSCAN;
```

**Monthly:**
```sql
-- Reorganize fragmented indexes (10-30%)
EXEC sp_MSforeachtable @command1="PRINT 'Reorganizing indexes on ?'",
    @command2="ALTER INDEX ALL ON ? REORGANIZE";
```

**Quarterly:**
```sql
-- Rebuild heavily fragmented indexes (>30%)
ALTER INDEX ALL ON JobTickets REBUILD;
ALTER INDEX ALL ON Invoices REBUILD;
```

## Performance Testing

### Before/After Comparison
```sql
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

-- Test query before index
SELECT *
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.Id
WHERE p.CustomerName = 'ABC Construction';

-- Create index
CREATE INDEX IX_JobTickets_ProjectId ON JobTickets(ProjectId);

-- Test same query after index
SELECT *
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.Id
WHERE p.CustomerName = 'ABC Construction';

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;
```

## Expected Performance Improvements

| Query Type | Before | After | Improvement |
|-----------|--------|-------|-------------|
| Job Tickets by Project | 2.5s | 50ms | **50x** |
| Invoices by Customer | 1.8s | 60ms | **30x** |
| Equipment Availability | 3.2s | 25ms | **128x** |
| Change Order List | 1.5s | 45ms | **33x** |
| PO by Vendor | 2.0s | 40ms | **50x** |

## Common Mistakes to Avoid

1. **Too Many Indexes**
   - Slows down INSERT/UPDATE/DELETE
   - Increases storage cost
   - Rule: Max 5-7 non-clustered per table

2. **Wrong Column Order**
   - Equality before range before sort
   - Most selective column first

3. **Duplicate Indexes**
   - IX_Table(A, B) makes IX_Table(A) redundant
   - Use index analysis to find duplicates

4. **Missing Statistics Updates**
   - Stale statistics = wrong execution plans
   - Update weekly for high-change tables

---

**Version:** 1.0
**Last Updated:** 2025-11-13
**Applies To:** SoloManager SQL Server Database
**Related Agents:** sql-server-optimizer, efcore-migration-specialist

