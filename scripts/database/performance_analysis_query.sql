-- Database Performance Metrics Query
-- SoloManager_Dev Performance Analysis

-- 1. Connection Pool Usage and Active Sessions
SELECT 
    DB_NAME(dbid) as DatabaseName,
    COUNT(*) as TotalConnections,
    SUM(CASE WHEN status = 'running' THEN 1 ELSE 0 END) as ActiveConnections,
    SUM(CASE WHEN status = 'sleeping' THEN 1 ELSE 0 END) as IdleConnections,
    MAX(login_time) as LastLoginTime
FROM sys.sysprocesses
WHERE DB_NAME(dbid) = 'SoloManager_Dev'
GROUP BY DB_NAME(dbid);

-- 2. Top 10 Most Expensive Queries (by total elapsed time)
SELECT TOP 10
    qs.execution_count,
    qs.total_elapsed_time / 1000000.0 as total_elapsed_seconds,
    qs.total_elapsed_time / qs.execution_count / 1000.0 as avg_elapsed_ms,
    qs.total_worker_time / qs.execution_count / 1000.0 as avg_cpu_ms,
    qs.total_logical_reads / qs.execution_count as avg_logical_reads,
    SUBSTRING(qt.text, (qs.statement_start_offset/2)+1,
        ((CASE qs.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE qs.statement_end_offset
        END - qs.statement_start_offset)/2)+1) AS statement_text
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) qt
WHERE qt.text LIKE '%JobTicket%' OR qt.text LIKE '%Invoice%' OR qt.text LIKE '%User%'
ORDER BY qs.total_elapsed_time DESC;

-- 3. Wait Statistics (thread starvation indicators)
SELECT TOP 10
    wait_type,
    wait_time_ms / 1000.0 as wait_time_seconds,
    waiting_tasks_count,
    wait_time_ms / NULLIF(waiting_tasks_count, 0) as avg_wait_ms
FROM sys.dm_os_wait_stats
WHERE wait_type NOT IN (
    'CLR_SEMAPHORE', 'LAZYWRITER_SLEEP', 'RESOURCE_QUEUE', 'SLEEP_TASK',
    'SLEEP_SYSTEMTASK', 'SQLTRACE_BUFFER_FLUSH', 'WAITFOR', 'LOGMGR_QUEUE',
    'CHECKPOINT_QUEUE', 'REQUEST_FOR_DEADLOCK_SEARCH', 'XE_TIMER_EVENT', 'BROKER_TO_FLUSH',
    'BROKER_TASK_STOP', 'CLR_MANUAL_EVENT', 'CLR_AUTO_EVENT', 'DISPATCHER_QUEUE_SEMAPHORE',
    'FT_IFTS_SCHEDULER_IDLE_WAIT', 'XE_DISPATCHER_WAIT', 'XE_DISPATCHER_JOIN'
)
ORDER BY wait_time_ms DESC;

-- 4. Table Statistics for Key Tables
SELECT 
    t.name AS TableName,
    p.rows AS RowCount,
    (SUM(a.total_pages) * 8) / 1024.0 AS TotalSpaceMB,
    (SUM(a.used_pages) * 8) / 1024.0 AS UsedSpaceMB
FROM sys.tables t
INNER JOIN sys.indexes i ON t.object_id = i.object_id
INNER JOIN sys.partitions p ON i.object_id = p.object_id AND i.index_id = p.index_id
INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id
WHERE t.name IN ('User', 'JobTicket', 'Invoice', 'PurchaseOrder', 'Project')
GROUP BY t.name, p.rows
ORDER BY p.rows DESC;

-- 5. Current Blocking Sessions
SELECT 
    r.session_id,
    r.blocking_session_id,
    r.wait_type,
    r.wait_time,
    r.status,
    r.command,
    SUBSTRING(qt.text, (r.statement_start_offset/2)+1,
        ((CASE r.statement_end_offset
            WHEN -1 THEN DATALENGTH(qt.text)
            ELSE r.statement_end_offset
        END - r.statement_start_offset)/2)+1) AS statement_text
FROM sys.dm_exec_requests r
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) qt
WHERE r.blocking_session_id > 0;
