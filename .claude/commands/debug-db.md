# Debug Database Issues

Quick database diagnostics and common queries for troubleshooting.

## Task

1. Test MSSQL MCP connection
2. List all tables and row counts
3. Check for common database issues
4. Show recent audit log entries
5. Verify database schema matches code expectations

## Diagnostic Queries

### 1. Connection Test

```sql
-- Via MCP tool
mcp__mssql__list_table(parameters: ["dbo"])

-- Expected: 64+ tables listed
```

### 2. Table Row Counts

```sql
SELECT
    t.NAME AS TableName,
    p.rows AS RowCount
FROM sys.tables t
INNER JOIN sys.indexes i ON t.OBJECT_ID = i.object_id
INNER JOIN sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
WHERE
    t.is_ms_shipped = 0
    AND i.index_id <= 1
ORDER BY p.rows DESC
```

### 3. Recent Errors (AuditLog)

```sql
SELECT TOP 20
    Timestamp,
    UserName,
    Action,
    Details
FROM dbo.AuditLog
WHERE Action LIKE '%Error%' OR Action LIKE '%Exception%'
ORDER BY Timestamp DESC
```

### 4. Active Users

```sql
SELECT
    UserId,
    UserName,
    Email,
    Role,
    IsActive,
    LastLoginDate
FROM dbo.Users
WHERE IsActive = 1
ORDER BY LastLoginDate DESC
```

### 5. Recent Projects

```sql
SELECT TOP 10
    ProjectId,
    ProjectName,
    CustomerName,
    Status,
    StartDate,
    EstimatedEndDate
FROM dbo.Projects
ORDER BY CreatedDate DESC
```

### 6. Pending Job Tickets

```sql
SELECT
    JobTicketId,
    ProjectId,
    Status,
    AssignedToUserId,
    CreatedDate,
    ScheduledDate
FROM dbo.JobTickets
WHERE Status IN ('Pending', 'InProgress')
ORDER BY ScheduledDate ASC
```

## Common Issues Checklist

### Issue: "Can't connect to database"
```sql
-- Check connection string in solomanager.mcp.json
-- Verify credentials in .env.local
-- Test with: mcp__mssql__list_table
```

### Issue: "Table not found"
```sql
-- List all tables
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
```

### Issue: "Migration failed"
```sql
-- Check last applied migration
SELECT TOP 5
    MigrationId,
    ProductVersion
FROM dbo.__EFMigrationsHistory
ORDER BY MigrationId DESC
```

### Issue: "Slow queries"
```sql
-- Find tables missing indexes
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    dm_ius.user_seeks,
    dm_ius.user_scans,
    dm_ius.user_lookups
FROM sys.tables t
LEFT JOIN sys.indexes i ON t.object_id = i.object_id
LEFT JOIN sys.dm_db_index_usage_stats dm_ius
    ON i.object_id = dm_ius.object_id
    AND i.index_id = dm_ius.index_id
WHERE t.is_ms_shipped = 0
ORDER BY dm_ius.user_scans DESC
```

## Quick Commands

**List all tables:**
```
mcp__mssql__list_table(parameters: ["dbo"])
```

**Describe table schema:**
```
mcp__mssql__describe_table(tableName: "Users")
```

**Query data:**
```
mcp__mssql__read_data(query: "SELECT TOP 10 * FROM Users WHERE IsActive = 1")
```

**Count records:**
```
mcp__mssql__read_data(query: "SELECT COUNT(*) as TotalUsers FROM Users")
```

## Safety Warnings

⚠️ **READ-ONLY OPERATIONS ONLY**
- Never use DROP, DELETE, TRUNCATE, or UPDATE in debug queries
- Use transactions for any data modifications
- Backup database before structural changes
- Test queries on Dev database first, never Production

## Related Commands

- `/migrate` - Apply database migrations
- `/setup` - Verify database connectivity during setup
- Use `sql-server-optimizer` agent for query performance issues
- Use `efcore-migration-specialist` agent for schema changes

## Troubleshooting Resources

- [Database Configuration](../docs/architecture/business-domains.md#database-configuration)
- [SQL Server Troubleshooting](../docs/troubleshooting.md#database-connectivity)
- [MSSQL MCP Documentation](../.claude/docs/mcp/MCP_TOOLS.md)
