-- ========================================
-- LOGIN PERFORMANCE ANALYSIS
-- Database: SoloManager_Dev
-- Table: dbo.Users
-- Date: 2025-11-18
-- ========================================

-- ========================================
-- STEP 1: Database Verification
-- ========================================
SELECT DB_NAME() AS CurrentDatabase;
GO

-- ========================================
-- STEP 2: User Table Schema Analysis
-- ========================================

-- Check if User or Users table exists
SELECT
    SCHEMA_NAME(schema_id) AS SchemaName,
    name AS TableName,
    type_desc AS TableType,
    create_date AS CreatedDate,
    modify_date AS ModifiedDate
FROM sys.tables
WHERE name IN ('User', 'Users')
ORDER BY name;
GO

-- Get column details for User/Users table
SELECT
    t.name AS TableName,
    c.name AS ColumnName,
    TYPE_NAME(c.user_type_id) AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity,
    CASE
        WHEN c.name = 'EmailId' THEN '⚠️ LOGIN KEY COLUMN'
        WHEN c.name = 'Password' THEN '⚠️ LOGIN KEY COLUMN'
        WHEN c.name = 'IsEnable' THEN '⚠️ LOGIN FILTER'
        WHEN c.name = 'Status' THEN '⚠️ LOGIN FILTER'
        ELSE ''
    END AS Importance
FROM sys.tables t
JOIN sys.columns c ON t.object_id = c.object_id
WHERE t.name IN ('User', 'Users')
ORDER BY t.name, c.column_id;
GO

-- ========================================
-- STEP 3: Current Index Analysis
-- ========================================

-- List ALL indexes on User/Users table
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique,
    i.is_primary_key AS IsPrimaryKey,
    STUFF((
        SELECT ', ' + COL_NAME(ic.object_id, ic.column_id)
        FROM sys.index_columns ic
        WHERE ic.object_id = i.object_id
          AND ic.index_id = i.index_id
          AND ic.is_included_column = 0
        ORDER BY ic.key_ordinal
        FOR XML PATH('')
    ), 1, 2, '') AS KeyColumns,
    STUFF((
        SELECT ', ' + COL_NAME(ic.object_id, ic.column_id)
        FROM sys.index_columns ic
        WHERE ic.object_id = i.object_id
          AND ic.index_id = i.index_id
          AND ic.is_included_column = 1
        ORDER BY ic.key_ordinal
        FOR XML PATH('')
    ), 1, 2, '') AS IncludedColumns,
    i.fill_factor AS FillFactor
FROM sys.tables t
JOIN sys.indexes i ON t.object_id = i.object_id
WHERE t.name IN ('User', 'Users')
  AND i.type_desc <> 'HEAP'
ORDER BY t.name, i.index_id;
GO

-- ========================================
-- STEP 4: Index Usage Statistics
-- ========================================

-- Check index usage for User/Users table
SELECT
    OBJECT_NAME(s.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    s.user_seeks AS UserSeeks,
    s.user_scans AS UserScans,
    s.user_lookups AS UserLookups,
    s.user_updates AS UserUpdates,
    s.last_user_seek AS LastUserSeek,
    s.last_user_scan AS LastUserScan,
    CASE
        WHEN s.user_seeks = 0 AND s.user_scans = 0 AND s.user_lookups = 0 THEN '🚨 UNUSED INDEX'
        WHEN s.user_seeks + s.user_scans + s.user_lookups < s.user_updates THEN '⚠️ MORE WRITES THAN READS'
        ELSE '✅ ACTIVELY USED'
    END AS Status
FROM sys.dm_db_index_usage_stats s
JOIN sys.indexes i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID()
  AND OBJECT_NAME(s.object_id) IN ('User', 'Users')
ORDER BY UserSeeks DESC, UserScans DESC;
GO

-- ========================================
-- STEP 5: Missing Index Analysis
-- ========================================

-- Check for missing indexes recommended by SQL Server
SELECT
    migs.avg_total_user_cost * (migs.avg_user_impact / 100.0) * (migs.user_seeks + migs.user_scans) AS ImprovementMeasure,
    OBJECT_NAME(mid.object_id, mid.database_id) AS TableName,
    mid.equality_columns AS EqualityColumns,
    mid.inequality_columns AS InequalityColumns,
    mid.included_columns AS IncludedColumns,
    migs.user_seeks AS UserSeeks,
    migs.user_scans AS UserScans,
    migs.avg_user_impact AS AvgUserImpact,
    'CREATE NONCLUSTERED INDEX IX_' + OBJECT_NAME(mid.object_id, mid.database_id) + '_' +
        REPLACE(REPLACE(REPLACE(ISNULL(mid.equality_columns, ''), ', ', '_'), '[', ''), ']', '') +
        CASE WHEN mid.inequality_columns IS NOT NULL THEN '_' + REPLACE(REPLACE(REPLACE(mid.inequality_columns, ', ', '_'), '[', ''), ']', '') ELSE '' END +
        ' ON ' + mid.statement +
        ' (' + ISNULL(mid.equality_columns, '') +
        CASE WHEN mid.equality_columns IS NOT NULL AND mid.inequality_columns IS NOT NULL THEN ', ' ELSE '' END +
        ISNULL(mid.inequality_columns, '') + ')' +
        CASE WHEN mid.included_columns IS NOT NULL THEN ' INCLUDE (' + mid.included_columns + ')' ELSE '' END AS CreateIndexStatement
FROM sys.dm_db_missing_index_groups mig
JOIN sys.dm_db_missing_index_group_stats migs ON migs.group_handle = mig.index_group_handle
JOIN sys.dm_db_missing_index_details mid ON mig.index_handle = mid.index_handle
WHERE mid.database_id = DB_ID()
  AND OBJECT_NAME(mid.object_id, mid.database_id) IN ('User', 'Users')
ORDER BY ImprovementMeasure DESC;
GO

-- ========================================
-- STEP 6: Index Fragmentation Analysis
-- ========================================

-- Check index fragmentation on User/Users table
SELECT
    OBJECT_NAME(ips.object_id) AS TableName,
    i.name AS IndexName,
    ips.index_type_desc AS IndexType,
    ips.avg_fragmentation_in_percent AS FragmentationPercent,
    ips.page_count AS PageCount,
    ips.record_count AS RecordCount,
    CASE
        WHEN ips.avg_fragmentation_in_percent > 30 THEN '🚨 REBUILD REQUIRED'
        WHEN ips.avg_fragmentation_in_percent > 10 THEN '⚠️ REORGANIZE RECOMMENDED'
        ELSE '✅ HEALTHY'
    END AS RecommendedAction
FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ips
JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id
WHERE OBJECT_NAME(ips.object_id) IN ('User', 'Users')
  AND i.name IS NOT NULL
ORDER BY ips.avg_fragmentation_in_percent DESC;
GO

-- ========================================
-- STEP 7: Query Execution Plan Analysis
-- ========================================

-- Simulate login query to analyze execution plan
-- NOTE: Replace 'test@example.com' and encrypted password with real test values
DECLARE @TestEmail NVARCHAR(256) = 'test@example.com';
DECLARE @TestPassword NVARCHAR(256) = 'EncryptedPasswordHere';

SET STATISTICS IO ON;
SET STATISTICS TIME ON;

-- Test Query 1: Current implementation (with LTRIM/RTRIM/LOWER)
SELECT TOP 1
    ID, EmailId, Password, IsEnable, Status, FirstName, LastName
FROM dbo.Users
WHERE LTRIM(RTRIM(LOWER(EmailId))) = LOWER(@TestEmail)
  AND Password = @TestPassword
  AND IsEnable = 1
  AND Status = 1;

-- Test Query 2: Optimized with direct comparison (requires case-insensitive collation)
SELECT TOP 1
    ID, EmailId, Password, IsEnable, Status, FirstName, LastName
FROM dbo.Users
WHERE EmailId = @TestEmail
  AND Password = @TestPassword
  AND IsEnable = 1
  AND Status = 1;

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- ========================================
-- STEP 8: Collation Check
-- ========================================

-- Check collation settings (important for case-insensitive comparisons)
SELECT
    t.name AS TableName,
    c.name AS ColumnName,
    c.collation_name AS CollationName,
    CASE
        WHEN c.collation_name LIKE '%_CI_%' THEN '✅ Case-Insensitive'
        WHEN c.collation_name LIKE '%_CS_%' THEN '⚠️ Case-Sensitive'
        ELSE '❓ Check Collation'
    END AS CaseSensitivity
FROM sys.tables t
JOIN sys.columns c ON t.object_id = c.object_id
WHERE t.name IN ('User', 'Users')
  AND c.name IN ('EmailId', 'Password')
ORDER BY t.name, c.name;
GO

-- ========================================
-- STEP 9: Table Statistics
-- ========================================

-- Get row count and table size
SELECT
    t.name AS TableName,
    p.rows AS ApproxRowCount,
    SUM(a.total_pages) * 8 AS TotalSpaceKB,
    SUM(a.used_pages) * 8 AS UsedSpaceKB,
    (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS UnusedSpaceKB
FROM sys.tables t
JOIN sys.indexes i ON t.object_id = i.object_id
JOIN sys.partitions p ON i.object_id = p.object_id AND i.index_id = p.index_id
JOIN sys.allocation_units a ON p.partition_id = a.container_id
WHERE t.name IN ('User', 'Users')
GROUP BY t.name, p.rows
ORDER BY t.name;
GO

-- ========================================
-- STEP 10: Active Connection Analysis
-- ========================================

-- Check active connections to the database
SELECT
    DB_NAME(dbid) AS DatabaseName,
    COUNT(dbid) AS ConnectionCount,
    loginame AS LoginName,
    hostname AS HostName,
    program_name AS ProgramName
FROM sys.sysprocesses
WHERE DB_NAME(dbid) = 'SoloManager_Dev'
GROUP BY DB_NAME(dbid), loginame, hostname, program_name
ORDER BY ConnectionCount DESC;
GO

-- ========================================
-- STEP 11: Recent Slow Queries (Login-related)
-- ========================================

-- Find slow queries related to User/Users table
SELECT TOP 10
    qs.execution_count AS ExecutionCount,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS StatementText,
    qs.total_elapsed_time / qs.execution_count AS AvgElapsedTimeMs,
    qs.total_logical_reads / qs.execution_count AS AvgLogicalReads,
    qs.total_physical_reads / qs.execution_count AS AvgPhysicalReads,
    qs.creation_time AS CreationTime,
    qs.last_execution_time AS LastExecutionTime
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
WHERE qt.text LIKE '%User%'
  AND (qt.text LIKE '%EmailId%' OR qt.text LIKE '%Password%')
  AND qt.text NOT LIKE '%dm_exec_query_stats%'
ORDER BY AvgElapsedTimeMs DESC;
GO

-- ========================================
-- END OF ANALYSIS
-- ========================================

PRINT '✅ Login Performance Analysis Complete';
PRINT 'Review the results above to identify optimization opportunities.';
GO
