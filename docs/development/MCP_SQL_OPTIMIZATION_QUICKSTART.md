# MCP SQL Server Optimization Quick Start Guide

**Project:** SoloManager
**Purpose:** Pre-deployment optimization scripts for MCP servers
**Estimated Time:** 2-4 hours

---

## 1. Connection String Optimization

### Current Configuration (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=***;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=5;Max Pool Size=100;"
  }
}
```

### Optimized Configuration (RECOMMENDED)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=***;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=10;Max Pool Size=200;Connection Lifetime=60;Application Name=SoloManager_API;",
    "MCPServerConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=***;MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Min Pool Size=5;Max Pool Size=50;Connection Lifetime=60;Application Name=SoloManager_MCP;"
  }
}
```

**Changes:**
- `Min Pool Size`: 5 → 10 (faster connection availability)
- `Max Pool Size`: 100 → 200 (100% growth buffer)
- `Connection Lifetime`: Added (60 seconds, recycle stale connections)
- `Application Name`: Added (identify connections in SQL Server)
- `MCPServerConnection`: New dedicated pool for MCP servers

---

## 2. Enable Query Store (5 minutes)

**Purpose:** Baseline query performance before MCP deployment

```sql
-- Enable Query Store on SoloManager_Dev
USE master;
GO

ALTER DATABASE SoloManager_Dev
SET QUERY_STORE = ON (
    OPERATION_MODE = READ_WRITE,
    CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30),
    DATA_FLUSH_INTERVAL_SECONDS = 900,
    MAX_STORAGE_SIZE_MB = 1000,
    INTERVAL_LENGTH_MINUTES = 60,
    SIZE_BASED_CLEANUP_MODE = AUTO,
    MAX_PLANS_PER_QUERY = 200,
    WAIT_STATS_CAPTURE_MODE = ON
);
GO

-- Verify Query Store is enabled
SELECT
    name,
    is_query_store_on,
    query_store_state_desc
FROM sys.databases
WHERE name = 'SoloManager_Dev';
GO
```

**Expected Output:**
```
name              is_query_store_on  query_store_state_desc
SoloManager_Dev   1                  READ_WRITE
```

---

## 3. Monitor Current Connection Usage (Before Optimization)

**Purpose:** Establish baseline metrics

```sql
-- Current connection pool usage
USE SoloManager_Dev;
GO

SELECT
    DB_NAME(dbid) AS database_name,
    program_name,
    COUNT(*) AS connection_count,
    SUM(CASE WHEN status = 'running' THEN 1 ELSE 0 END) AS active_connections,
    SUM(CASE WHEN status = 'sleeping' THEN 1 ELSE 0 END) AS idle_connections,
    MAX(cpu) AS max_cpu,
    MAX(memusage) AS max_memory
FROM sys.sysprocesses
WHERE dbid = DB_ID('SoloManager_Dev')
GROUP BY DB_NAME(dbid), program_name
ORDER BY connection_count DESC;
GO

-- Top 10 slowest queries (current baseline)
SELECT TOP 10
    qs.execution_count,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS query_text,
    qs.total_elapsed_time / qs.execution_count AS avg_elapsed_time_ms,
    qs.total_logical_reads / qs.execution_count AS avg_logical_reads,
    qs.total_physical_reads / qs.execution_count AS avg_physical_reads
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
WHERE qt.dbid = DB_ID('SoloManager_Dev')
ORDER BY avg_elapsed_time_ms DESC;
GO
```

**Save Baseline Results:**
- Connection count: ___________
- Active connections: ___________
- Slowest query time: ___________ms

---

## 4. Deploy Critical Indexes (30-60 minutes)

**WARNING: This will lock tables during index creation. Deploy during maintenance window.**

**Option 1: Use existing script (RECOMMENDED)**
```bash
# Navigate to archived script
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\.archive\scripts\database

# Execute index optimization script
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P *** -d SoloManager_Dev -i database-index-optimization.sql -o index_deployment_log.txt
```

**Option 2: Deploy critical indexes only (faster, 10-15 minutes)**
```sql
-- CRITICAL INDEXES FOR MCP SERVERS
USE SoloManager_Dev;
GO

PRINT 'Deploying critical indexes for MCP servers...';
GO

-- JobTicket (Core business entity - highest priority)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('JobTicket') AND name = 'IX_JobTicket_CustomerId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_JobTicket_CustomerId
    ON JobTicket(CustomerId)
    INCLUDE (JobTicketNo, JobDate, ApprovedStatus)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_JobTicket_CustomerId';
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('JobTicket') AND name = 'IX_JobTicket_ApprovedStatus')
BEGIN
    CREATE NONCLUSTERED INDEX IX_JobTicket_ApprovedStatus
    ON JobTicket(ApprovedStatus)
    INCLUDE (JobTicketNo, JobDate, CustomerId)
    WHERE ApprovedStatus <> 2  -- Filter for pending approvals
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_JobTicket_ApprovedStatus';
END;

-- Invoice (Financial critical)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Invoice') AND name = 'IX_Invoice_CustomerId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Invoice_CustomerId
    ON Invoice(CustomerId)
    INCLUDE (InvoiceNo, InvoiceDate, InvoiceAmount)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_Invoice_CustomerId';
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Invoice') AND name = 'IX_Invoice_InvoiceStatus')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Invoice_InvoiceStatus
    ON Invoice(InvoiceStatus)
    INCLUDE (InvoiceNo, InvoiceDate, CustomerId)
    WHERE InvoiceStatus <> 3  -- Filter for unpaid invoices
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_Invoice_InvoiceStatus';
END;

-- PurchaseOrder (Financial critical)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('PurchaseOrder') AND name = 'IX_PurchaseOrder_VendorId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_PurchaseOrder_VendorId
    ON PurchaseOrder(VendorId)
    INCLUDE (PONumber, TotalAmount)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_PurchaseOrder_VendorId';
END;

-- JobTicketEmployeeDetail (Heavy join from JobTicket)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('JobTicketEmployeeDetail') AND name = 'IX_JobTicketEmployeeDetail_JobTicketId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_JobTicketEmployeeDetail_JobTicketId
    ON JobTicketEmployeeDetail(JobTicketId)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_JobTicketEmployeeDetail_JobTicketId';
END;

-- JobTicketEquipmentsDetail
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('JobTicketEquipmentsDetail') AND name = 'IX_JobTicketEquipmentsDetail_JobTicketId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_JobTicketEquipmentsDetail_JobTicketId
    ON JobTicketEquipmentsDetail(JobTicketId)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_JobTicketEquipmentsDetail_JobTicketId';
END;

-- InvoiceDetail
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('InvoiceDetail') AND name = 'IX_InvoiceDetail_InvoiceId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_InvoiceDetail_InvoiceId
    ON InvoiceDetail(InvoiceId)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_InvoiceDetail_InvoiceId';
END;

-- PurchaseOrderDetail
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('PurchaseOrderDetail') AND name = 'IX_PurchaseOrderDetail_PurchaseOrderId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_PurchaseOrderDetail_PurchaseOrderId
    ON PurchaseOrderDetail(PurchaseOrderId)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_PurchaseOrderDetail_PurchaseOrderId';
END;

-- UserRoleMapping (RBAC critical)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('UserRoleMapping') AND name = 'IX_UserRoleMapping_UserId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_UserRoleMapping_UserId
    ON UserRoleMapping(UserId)
    WITH (ONLINE = OFF, FILLFACTOR = 90);
    PRINT 'Created: IX_UserRoleMapping_UserId';
END;

-- Update statistics
UPDATE STATISTICS JobTicket WITH FULLSCAN;
UPDATE STATISTICS Invoice WITH FULLSCAN;
UPDATE STATISTICS PurchaseOrder WITH FULLSCAN;
UPDATE STATISTICS Customer WITH FULLSCAN;

PRINT '';
PRINT '===== CRITICAL INDEXES DEPLOYED =====';
PRINT 'Verify index creation:';
GO

-- Verification
SELECT
    OBJECT_NAME(i.object_id) AS table_name,
    i.name AS index_name,
    i.type_desc,
    i.is_unique,
    ds.index_total_pages * 8 / 1024 AS size_mb
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'SAMPLED') ds
    ON i.object_id = ds.object_id AND i.index_id = ds.index_id
WHERE i.name LIKE 'IX_%'
    AND OBJECT_NAME(i.object_id) IN ('JobTicket', 'Invoice', 'PurchaseOrder', 'JobTicketEmployeeDetail', 'InvoiceDetail')
ORDER BY table_name, index_name;
GO
```

---

## 5. MCP-Specific Stored Procedures

### Construction Domain MCP Server

```sql
-- Job ticket workflow state resolver
CREATE OR ALTER PROCEDURE SP_MCP_JobTicket_GetWorkflowState
    @JobTicketId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        jt.JobTicketId,
        jt.JobTicketNo,
        jt.ApprovedStatus,
        jt.InvoiceStatus,
        jt.CustomerId,
        c.CustomerName,
        jt.ProjectId,
        p.ProjectName,
        CASE
            WHEN jt.ApprovedStatus = 0 THEN 'Draft'
            WHEN jt.ApprovedStatus = 1 THEN 'PendingApproval'
            WHEN jt.ApprovedStatus = 2 THEN 'Approved'
            WHEN jt.ApprovedStatus = 3 THEN 'Rejected'
        END AS WorkflowState,
        CASE
            WHEN jt.ApprovedStatus IN (0, 3) THEN 1  -- Can edit if Draft or Rejected
            ELSE 0
        END AS CanEdit,
        CASE
            WHEN jt.ApprovedStatus = 1 THEN 1  -- Can approve if PendingApproval
            ELSE 0
        END AS CanApprove
    FROM JobTicket jt
    LEFT JOIN Customer c ON jt.CustomerId = c.CustomerId
    LEFT JOIN Project p ON jt.ProjectId = p.ProjectId
    WHERE jt.JobTicketId = @JobTicketId;
END;
GO

-- Equipment availability check (real-time)
CREATE OR ALTER PROCEDURE SP_MCP_Equipment_CheckAvailability
    @EquipmentId INT,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        jt.JobTicketId,
        jt.JobTicketNo,
        jt.JobDate,
        jted.EquipmentId,
        ic.ItemName AS EquipmentName,
        jted.Quantity,
        jted.Rate,
        CASE
            WHEN jt.ApprovedStatus IN (0, 1) THEN 'Reserved'
            WHEN jt.ApprovedStatus = 2 THEN 'InUse'
            ELSE 'Available'
        END AS AvailabilityStatus
    FROM JobTicketEquipmentsDetail jted
    JOIN JobTicket jt ON jted.JobTicketId = jt.JobTicketId
    LEFT JOIN ItemCode ic ON jted.EquipmentId = ic.ItemCodeId
    WHERE jted.EquipmentId = @EquipmentId
        AND jt.JobDate BETWEEN @StartDate AND @EndDate
        AND jt.ApprovedStatus IN (0, 1, 2)  -- Draft, PendingApproval, Approved
    ORDER BY jt.JobDate;
END;
GO
```

### Business Rules MCP Server

```sql
-- Resolve user permissions for entity
CREATE OR ALTER PROCEDURE SP_MCP_ResolveUserPermissions
    @UserId UNIQUEIDENTIFIER,
    @MenuItemName NVARCHAR(100) = NULL  -- Optional: filter by specific menu item
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        mi.MenuItemId,
        mi.MenuItemName,
        mi.MenuItemTitle,
        mi.Controller,
        mi.Action,
        MAX(CAST(rp.IsView AS INT)) AS CanView,
        MAX(CAST(rp.IsCreate AS INT)) AS CanCreate,
        MAX(CAST(rp.IsUpdate AS INT)) AS CanUpdate,
        MAX(CAST(rp.IsDelete AS INT)) AS CanDelete,
        MAX(CASE WHEN r.RoleId = 1 THEN 1 ELSE 0 END) AS IsAdmin
    FROM UserRoleMapping urm
    JOIN Role r ON urm.RoleId = r.RoleId
    JOIN RolePermission rp ON r.RoleId = rp.RoleId
    JOIN MenuItem mi ON rp.MenuItemId = mi.MenuItemId
    WHERE urm.UserId = @UserId
        AND mi.IsActive = 1
        AND r.IsActive = 1
        AND (@MenuItemName IS NULL OR mi.MenuItemName = @MenuItemName)
    GROUP BY
        mi.MenuItemId,
        mi.MenuItemName,
        mi.MenuItemTitle,
        mi.Controller,
        mi.Action
    ORDER BY mi.MenuItemName;
END;
GO

-- Approval workflow routing
CREATE OR ALTER PROCEDURE SP_MCP_GetApprovalWorkflowRoute
    @EntityType NVARCHAR(50),
    @EntityId INT,
    @CurrentUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        wf.WorkFlowApprovalId,
        wf.EntityType,
        wf.EntityId,
        wf.ApprovalStatus,
        wf.ApproverUserId,
        u.FirstName + ' ' + u.LastName AS ApproverName,
        wf.ApprovalDate,
        wf.Comments,
        CASE
            WHEN wf.ApproverUserId = @CurrentUserId THEN 1
            ELSE 0
        END AS CanApprove
    FROM WorkFlowApproval wf
    LEFT JOIN [User] u ON wf.ApproverUserId = u.UserId
    WHERE wf.EntityType = @EntityType
        AND wf.EntityId = @EntityId
    ORDER BY wf.CreatedDate;
END;
GO
```

### Integration MCP Server

```sql
-- Get entities pending QuickBooks sync
CREATE OR ALTER PROCEDURE SP_MCP_GetQuickBooksSyncQueue
AS
BEGIN
    SET NOCOUNT ON;

    -- Invoices pending sync
    SELECT
        'Invoice' AS EntityType,
        InvoiceId AS EntityId,
        InvoiceNo AS EntityReference,
        QuickBooksSyncStatus AS SyncStatus,
        QuickBooksSyncError AS LastError,
        LastSyncAttempt,
        DATEDIFF(MINUTE, ISNULL(LastSyncAttempt, DATEADD(HOUR, -1, GETDATE())), GETDATE()) AS MinutesSinceLastAttempt,
        InvoiceDate,
        InvoiceAmount
    FROM Invoice
    WHERE QuickBooksSyncStatus IN (0, 1) -- Pending, InProgress
        AND (LastSyncAttempt IS NULL OR DATEDIFF(MINUTE, LastSyncAttempt, GETDATE()) > 15)
    ORDER BY InvoiceDate DESC;
END;
GO

-- Get entities pending Bill.com sync
CREATE OR ALTER PROCEDURE SP_MCP_GetBillComSyncQueue
AS
BEGIN
    SET NOCOUNT ON;

    -- Purchase order invoices pending sync
    SELECT
        'PurchaseOrderInvoice' AS EntityType,
        poi.POInvoiceId AS EntityId,
        po.PONumber AS EntityReference,
        poi.BillComSyncStatus AS SyncStatus,
        poi.BillComSyncError AS LastError,
        poi.LastSyncAttempt,
        DATEDIFF(MINUTE, ISNULL(poi.LastSyncAttempt, DATEADD(HOUR, -1, GETDATE())), GETDATE()) AS MinutesSinceLastAttempt,
        poi.InvoiceDate,
        poi.TotalAmount
    FROM PurchaseOrderInvoices poi
    JOIN PurchaseOrder po ON poi.PurchaseOrderId = po.PurchaseOrderId
    WHERE poi.BillComSyncStatus IN ('Pending', 'InProgress')
        AND (poi.LastSyncAttempt IS NULL OR DATEDIFF(MINUTE, poi.LastSyncAttempt, GETDATE()) > 15)
    ORDER BY poi.InvoiceDate DESC;
END;
GO
```

---

## 6. Repository .AsNoTracking() Audit Script

**Purpose:** Identify repositories missing .AsNoTracking() for read-only queries

```powershell
# PowerShell script to audit repositories
$repoPath = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Repository"
$results = @()

Get-ChildItem -Path $repoPath -Filter "*.cs" | ForEach-Object {
    $content = Get-Content $_.FullName -Raw
    $fileName = $_.Name

    # Count .ToListAsync() occurrences
    $toListAsyncCount = ([regex]::Matches($content, "\.ToListAsync\(\)")).Count

    # Count .AsNoTracking() occurrences
    $asNoTrackingCount = ([regex]::Matches($content, "\.AsNoTracking\(\)")).Count

    # Calculate missing AsNoTracking (potential opportunities)
    $missingAsNoTracking = $toListAsyncCount - $asNoTrackingCount

    if ($missingAsNoTracking -gt 0) {
        $results += [PSCustomObject]@{
            FileName = $fileName
            ToListAsyncCount = $toListAsyncCount
            AsNoTrackingCount = $asNoTrackingCount
            MissingAsNoTracking = $missingAsNoTracking
        }
    }
}

# Display results sorted by missing count
$results | Sort-Object -Property MissingAsNoTracking -Descending | Format-Table -AutoSize

# Summary
Write-Host ""
Write-Host "===== SUMMARY ====="
Write-Host "Total repositories audited: $($results.Count)"
Write-Host "Total .ToListAsync() calls: $(($results | Measure-Object -Property ToListAsyncCount -Sum).Sum)"
Write-Host "Total .AsNoTracking() calls: $(($results | Measure-Object -Property AsNoTrackingCount -Sum).Sum)"
Write-Host "Potential optimization opportunities: $(($results | Measure-Object -Property MissingAsNoTracking -Sum).Sum)"
```

**Sample Output:**
```
FileName                     ToListAsyncCount  AsNoTrackingCount  MissingAsNoTracking
--------                     ----------------  -----------------  -------------------
JobTicketRepo.cs             45                10                 35
InvoiceRepo.cs               32                2                  30
PurchaseOrderRepo.cs         28                2                  26
...
```

---

## 7. Performance Monitoring Queries

### Connection Pool Health Check

```sql
-- Run every 5 minutes to monitor connection pool
SELECT
    GETDATE() AS snapshot_time,
    program_name,
    COUNT(*) AS total_connections,
    SUM(CASE WHEN status = 'running' THEN 1 ELSE 0 END) AS active,
    SUM(CASE WHEN status = 'sleeping' THEN 1 ELSE 0 END) AS idle,
    CAST(SUM(CASE WHEN status = 'running' THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS active_percentage
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('SoloManager_Dev')
    AND program_name IN ('SoloManager_API', 'SoloManager_MCP')
GROUP BY program_name;
```

### MCP Server Query Performance

```sql
-- Top 10 queries executed by MCP servers (last 1 hour)
SELECT TOP 10
    qs.execution_count,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS query_text,
    qs.total_elapsed_time / qs.execution_count AS avg_elapsed_time_ms,
    qs.total_logical_reads / qs.execution_count AS avg_logical_reads,
    qs.last_execution_time
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
CROSS APPLY sys.dm_exec_plan_attributes(qs.plan_handle) pa
WHERE pa.attribute = 'program_name'
    AND pa.value LIKE '%MCP%'
    AND qs.last_execution_time > DATEADD(HOUR, -1, GETDATE())
ORDER BY avg_elapsed_time_ms DESC;
```

### Index Fragmentation Check

```sql
-- Check index fragmentation (run weekly)
SELECT
    OBJECT_NAME(ips.object_id) AS table_name,
    i.name AS index_name,
    ips.index_type_desc,
    ips.avg_fragmentation_in_percent,
    ips.page_count,
    CASE
        WHEN ips.avg_fragmentation_in_percent > 30 THEN 'REBUILD'
        WHEN ips.avg_fragmentation_in_percent > 10 THEN 'REORGANIZE'
        ELSE 'OK'
    END AS recommended_action
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE ips.avg_fragmentation_in_percent > 10
    AND ips.page_count > 1000 -- Ignore small tables
ORDER BY ips.avg_fragmentation_in_percent DESC;
```

---

## 8. Post-Deployment Validation Checklist

**After MCP server deployment, verify:**

```sql
-- 1. Connection pool usage (should be <70%)
SELECT
    program_name,
    COUNT(*) AS connections,
    CAST(COUNT(*) * 100.0 / 200 AS DECIMAL(5,2)) AS pool_usage_percentage
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('SoloManager_Dev')
GROUP BY program_name;

-- Expected: SoloManager_API <40%, SoloManager_MCP <30%

-- 2. Query performance (95th percentile <500ms)
SELECT
    PERCENTILE_CONT(0.95) WITHIN GROUP (ORDER BY total_elapsed_time / execution_count) OVER () AS p95_elapsed_time_ms
FROM sys.dm_exec_query_stats
WHERE last_execution_time > DATEADD(HOUR, -1, GETDATE());

-- Expected: <500ms

-- 3. Database CPU usage (should be <70%)
SELECT
    DATEADD(ms, -1 * (@@CPU_BUSY * @@TIMETICKS / 1000), GETDATE()) AS last_activity_time,
    @@CPU_BUSY AS cpu_busy_ms,
    @@IDLE AS idle_ms,
    CAST(@@CPU_BUSY * 100.0 / (@@CPU_BUSY + @@IDLE) AS DECIMAL(5,2)) AS cpu_usage_percentage
FROM sys.dm_exec_requests
WHERE session_id = @@SPID;

-- Expected: <70%

-- 4. Index usage statistics (verify new indexes are used)
SELECT
    OBJECT_NAME(ius.object_id) AS table_name,
    i.name AS index_name,
    ius.user_seeks,
    ius.user_scans,
    ius.user_lookups,
    ius.user_updates,
    ius.last_user_seek,
    ius.last_user_scan
FROM sys.dm_db_index_usage_stats ius
JOIN sys.indexes i ON ius.object_id = i.object_id AND ius.index_id = i.index_id
WHERE ius.database_id = DB_ID('SoloManager_Dev')
    AND i.name LIKE 'IX_%'
    AND OBJECT_NAME(ius.object_id) IN ('JobTicket', 'Invoice', 'PurchaseOrder')
ORDER BY ius.user_seeks + ius.user_scans DESC;

-- Expected: New indexes have user_seeks > 0
```

---

## 9. Emergency Rollback Plan

**IF performance degrades after MCP deployment:**

```sql
-- Step 1: Disable MCP server connection pool (via appsettings.json)
-- Change "MCPServerConnection" to "Disabled" temporarily

-- Step 2: Kill long-running MCP queries
SELECT
    session_id,
    status,
    command,
    wait_time,
    SUBSTRING(qt.text, (req.statement_start_offset/2)+1,
        ((CASE req.statement_end_offset WHEN -1 THEN DATALENGTH(qt.text)
        ELSE req.statement_end_offset END - req.statement_start_offset)/2)+1) AS query_text
FROM sys.dm_exec_requests req
CROSS APPLY sys.dm_exec_sql_text(req.sql_handle) qt
WHERE session_id IN (
    SELECT session_id FROM sys.dm_exec_sessions WHERE program_name = 'SoloManager_MCP'
)
AND wait_time > 5000; -- Queries running >5 seconds

-- Kill specific session (replace XXXX with session_id)
-- KILL XXXX;

-- Step 3: Rebuild fragmented indexes
ALTER INDEX ALL ON JobTicket REBUILD WITH (ONLINE = OFF, FILLFACTOR = 90);
ALTER INDEX ALL ON Invoice REBUILD WITH (ONLINE = OFF, FILLFACTOR = 90);
ALTER INDEX ALL ON PurchaseOrder REBUILD WITH (ONLINE = OFF, FILLFACTOR = 90);

-- Step 4: Update statistics
UPDATE STATISTICS JobTicket WITH FULLSCAN;
UPDATE STATISTICS Invoice WITH FULLSCAN;
UPDATE STATISTICS PurchaseOrder WITH FULLSCAN;
```

---

## 10. Contact & Escalation

**For urgent issues during deployment:**

1. **Database CPU >85%:** Increase connection timeout, reduce concurrent MCP operations
2. **Connection pool exhaustion:** Increase Max Pool Size to 300 (emergency)
3. **Query timeout errors:** Increase Command Timeout to 120 seconds
4. **Index creation failure:** Reduce FILLFACTOR to 80, retry

**Escalation Path:**
- Level 1: Check monitoring queries above
- Level 2: Review Query Store for regressed queries
- Level 3: Engage SQL Server Performance Optimizer Agent
- Level 4: Database administrator intervention

---

**Document Version:** 1.0
**Last Updated:** 2025-11-17
**Maintenance Schedule:** Review after Week 4 (post-deployment)
