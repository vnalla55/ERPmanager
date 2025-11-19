/*
    SoloManager Query Performance Analyzer

    Purpose: Identify slow queries, missing indexes, and table scan issues in SoloManager_Dev database

    Usage:
        1. Connect to SoloManager_Dev database
        2. Execute this script
        3. Review results for:
           - Top 20 slowest queries
           - Missing index recommendations
           - Table scan statistics
           - Critical table analysis

    Author: SoloManager Development Team
    Version: 1.0.0
    Last Updated: 2025-11-18
    Database: SQL Server 2019+
*/

USE SoloManager_Dev;
GO

-- =====================================================================
-- SECTION 1: TOP 20 SLOWEST QUERIES
-- =====================================================================
PRINT '========================================';
PRINT 'TOP 20 SLOWEST QUERIES';
PRINT '========================================';
PRINT '';

SELECT TOP 20
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2) + 1) AS [Query Text],
    qs.execution_count AS [Execution Count],
    qs.total_elapsed_time / 1000000.0 AS [Total Elapsed Time (sec)],
    qs.total_elapsed_time / qs.execution_count / 1000000.0 AS [Avg Elapsed Time (sec)],
    qs.total_logical_reads AS [Total Logical Reads],
    qs.total_logical_reads / qs.execution_count AS [Avg Logical Reads],
    qs.total_logical_writes AS [Total Logical Writes],
    qs.total_logical_writes / qs.execution_count AS [Avg Logical Writes],
    qs.total_physical_reads AS [Total Physical Reads],
    qs.total_physical_reads / qs.execution_count AS [Avg Physical Reads],
    qs.creation_time AS [Query Compiled],
    qs.last_execution_time AS [Last Executed],
    qp.query_plan AS [Execution Plan]
FROM sys.dm_exec_query_stats AS qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt
CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp
WHERE qt.dbid = DB_ID('SoloManager_Dev')
ORDER BY qs.total_elapsed_time DESC;
GO

PRINT '';
PRINT 'Analysis: Review queries with high average elapsed time and high logical reads.';
PRINT 'Focus on queries executed frequently (high execution count) with poor performance.';
PRINT '';

-- =====================================================================
-- SECTION 2: MISSING INDEX RECOMMENDATIONS
-- =====================================================================
PRINT '========================================';
PRINT 'MISSING INDEX RECOMMENDATIONS';
PRINT '========================================';
PRINT '';

SELECT TOP 50
    ROUND(s.avg_total_user_cost * s.avg_user_impact * (s.user_seeks + s.user_scans), 0) AS [Impact Score],
    d.statement AS [Table],
    d.equality_columns AS [Equality Columns],
    d.inequality_columns AS [Inequality Columns],
    d.included_columns AS [Included Columns],
    s.user_seeks AS [User Seeks],
    s.user_scans AS [User Scans],
    s.avg_total_user_cost AS [Avg Query Cost],
    s.avg_user_impact AS [Avg Impact %],
    'CREATE NONCLUSTERED INDEX [IX_' +
        OBJECT_NAME(d.object_id, DB_ID('SoloManager_Dev')) + '_' +
        REPLACE(REPLACE(REPLACE(ISNULL(d.equality_columns, ''), ', ', '_'), '[', ''), ']', '') +
        CASE
            WHEN d.inequality_columns IS NOT NULL THEN '_' + REPLACE(REPLACE(REPLACE(d.inequality_columns, ', ', '_'), '[', ''), ']', '')
            ELSE ''
        END + '] ON ' + d.statement +
        ' (' + ISNULL(d.equality_columns, '') +
        CASE
            WHEN d.inequality_columns IS NOT NULL THEN ', ' + d.inequality_columns
            ELSE ''
        END + ')' +
        CASE
            WHEN d.included_columns IS NOT NULL THEN ' INCLUDE (' + d.included_columns + ')'
            ELSE ''
        END + ';' AS [Create Index Statement]
FROM sys.dm_db_missing_index_details AS d
INNER JOIN sys.dm_db_missing_index_groups AS g ON d.index_handle = g.index_handle
INNER JOIN sys.dm_db_missing_index_group_stats AS s ON g.index_group_handle = s.group_handle
WHERE d.database_id = DB_ID('SoloManager_Dev')
ORDER BY [Impact Score] DESC;
GO

PRINT '';
PRINT 'Analysis: Focus on indexes with high Impact Score (>1000000).';
PRINT 'Review CREATE INDEX statements and test in development before production deployment.';
PRINT '';

-- =====================================================================
-- SECTION 3: TABLE SCAN STATISTICS
-- =====================================================================
PRINT '========================================';
PRINT 'TABLE SCAN STATISTICS';
PRINT '========================================';
PRINT '';

SELECT
    OBJECT_NAME(s.object_id) AS [Table Name],
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [User Seeks],
    s.user_scans AS [User Scans],
    s.user_lookups AS [User Lookups],
    s.user_updates AS [User Updates],
    s.last_user_seek AS [Last User Seek],
    s.last_user_scan AS [Last User Scan],
    s.last_user_lookup AS [Last User Lookup],
    s.last_user_update AS [Last User Update],
    CASE
        WHEN s.user_scans > s.user_seeks THEN 'HIGH TABLE SCANS - Consider Indexes'
        WHEN s.user_scans > 1000 THEN 'MODERATE TABLE SCANS'
        ELSE 'OK'
    END AS [Recommendation]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECTPROPERTY(s.object_id, 'IsUserTable') = 1
    AND s.user_scans > 0
ORDER BY s.user_scans DESC;
GO

PRINT '';
PRINT 'Analysis: Tables with high user_scans and low user_seeks need better indexing.';
PRINT 'Review "HIGH TABLE SCANS" tables and add appropriate indexes.';
PRINT '';

-- =====================================================================
-- SECTION 4: CRITICAL SOLOMANAGER TABLES ANALYSIS
-- =====================================================================
PRINT '========================================';
PRINT 'CRITICAL TABLES ANALYSIS';
PRINT '========================================';
PRINT '';

-- Users table
PRINT 'Users Table:';
SELECT
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [Seeks],
    s.user_scans AS [Scans],
    s.user_lookups AS [Lookups],
    s.user_updates AS [Updates]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECT_NAME(s.object_id) = 'Users';
PRINT '';

-- Projects table
PRINT 'Projects Table:';
SELECT
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [Seeks],
    s.user_scans AS [Scans],
    s.user_lookups AS [Lookups],
    s.user_updates AS [Updates]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECT_NAME(s.object_id) = 'Projects';
PRINT '';

-- JobTickets table
PRINT 'JobTickets Table:';
SELECT
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [Seeks],
    s.user_scans AS [Scans],
    s.user_lookups AS [Lookups],
    s.user_updates AS [Updates]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECT_NAME(s.object_id) = 'JobTickets';
PRINT '';

-- Invoices table
PRINT 'Invoices Table:';
SELECT
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [Seeks],
    s.user_scans AS [Scans],
    s.user_lookups AS [Lookups],
    s.user_updates AS [Updates]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECT_NAME(s.object_id) = 'Invoices';
PRINT '';

-- PurchaseOrders table
PRINT 'PurchaseOrders Table:';
SELECT
    i.name AS [Index Name],
    i.type_desc AS [Index Type],
    s.user_seeks AS [Seeks],
    s.user_scans AS [Scans],
    s.user_lookups AS [Lookups],
    s.user_updates AS [Updates]
FROM sys.dm_db_index_usage_stats AS s
INNER JOIN sys.indexes AS i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE s.database_id = DB_ID('SoloManager_Dev')
    AND OBJECT_NAME(s.object_id) = 'PurchaseOrders';
PRINT '';

PRINT 'Analysis: Review critical tables for missing indexes or inefficient index usage.';
PRINT '';

-- =====================================================================
-- SECTION 5: SUMMARY RECOMMENDATIONS
-- =====================================================================
PRINT '========================================';
PRINT 'SUMMARY RECOMMENDATIONS';
PRINT '========================================';
PRINT '';
PRINT '1. Review slowest queries and optimize with indexes or query rewriting';
PRINT '2. Implement missing indexes with high Impact Scores (>1000000)';
PRINT '3. Address tables with excessive table scans (scans > seeks)';
PRINT '4. Ensure critical tables (Users, Projects, JobTickets, Invoices, PurchaseOrders) have proper indexes';
PRINT '5. Monitor query performance after index creation to verify improvements';
PRINT '';
PRINT 'Next Steps:';
PRINT '- Export missing index CREATE statements';
PRINT '- Test indexes in development environment';
PRINT '- Measure performance impact before production deployment';
PRINT '- Schedule regular performance analysis (weekly recommended)';
PRINT '';
PRINT '========================================';
PRINT 'ANALYSIS COMPLETE';
PRINT '========================================';
GO
