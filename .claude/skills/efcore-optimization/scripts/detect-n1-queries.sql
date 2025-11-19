-- SQL Server Profiler template to detect N+1 query patterns
-- Run this in SQL Server Profiler or Extended Events

-- Step 1: Enable SQL Profiler
-- File → New Trace → Connect to SoloManager_Dev database

-- Step 2: Select Events
-- SQL:BatchStarting
-- SQL:BatchCompleted
-- RPC:Starting
-- RPC:Completed

-- Step 3: Column Filters
-- DatabaseName = 'SoloManager_Dev'
-- Duration > 0

-- Step 4: Run application and look for patterns like:
/*
PATTERN DETECTION:

N+1 ANTI-PATTERN (BAD):
-----------------------
SELECT * FROM JobTickets WHERE Status = 'Active'     -- Query 1 (0:00.050)
SELECT * FROM Projects WHERE Id = 1                  -- Query 2 (0:00.025)
SELECT * FROM Projects WHERE Id = 2                  -- Query 3 (0:00.025)
SELECT * FROM Projects WHERE Id = 3                  -- Query 4 (0:00.025)
...
SELECT * FROM Projects WHERE Id = 100                -- Query 101 (0:00.025)

Total: 101 queries, 2.5 seconds

OPTIMIZED EAGER LOADING (GOOD):
-------------------------------
SELECT jt.*, p.*
FROM JobTickets jt
INNER JOIN Projects p ON jt.ProjectId = p.Id
WHERE jt.Status = 'Active'                           -- Single query (0:00.050)

Total: 1 query, 50ms
*/

-- Step 5: Use this query to find missing .Include() opportunities
-- Query to find tables frequently queried in loops

WITH QueryCounts AS (
    SELECT
        OBJECT_NAME(s.object_id) AS TableName,
        COUNT(*) AS QueryCount,
        AVG(s.last_elapsed_time) AS AvgDuration_ms,
        MAX(s.last_elapsed_time) AS MaxDuration_ms
    FROM sys.dm_exec_query_stats s
    CROSS APPLY sys.dm_exec_sql_text(s.sql_handle) t
    WHERE t.text LIKE '%SELECT%FROM%'
        AND t.text LIKE '%WHERE%Id%=%'  -- Likely FK lookup
        AND OBJECT_NAME(s.object_id) IS NOT NULL
    GROUP BY OBJECT_NAME(s.object_id)
    HAVING COUNT(*) > 100  -- Queried more than 100 times
)
SELECT
    TableName,
    QueryCount,
    AvgDuration_ms,
    MaxDuration_ms,
    'Possible N+1 pattern - Consider .Include()' AS Recommendation
FROM QueryCounts
ORDER BY QueryCount DESC;

-- Step 6: Find specific query patterns that indicate N+1
-- This finds SELECT queries executed in loops

SELECT
    t.text AS QueryText,
    s.execution_count,
    s.total_elapsed_time / 1000 AS Total_ms,
    s.total_elapsed_time / s.execution_count / 1000 AS Avg_ms,
    s.creation_time,
    s.last_execution_time
FROM sys.dm_exec_query_stats s
CROSS APPLY sys.dm_exec_sql_text(s.sql_handle) t
WHERE t.text LIKE '%SELECT%FROM%JobTickets%'
   OR t.text LIKE '%SELECT%FROM%Projects%'
   OR t.text LIKE '%SELECT%FROM%Invoices%'
ORDER BY s.execution_count DESC;

-- Step 7: Real-time monitoring (run in separate window while testing)
-- This captures queries as they execute

DECLARE @StartTime DATETIME = GETDATE();

-- Wait 30 seconds while you navigate the app
WAITFOR DELAY '00:00:30';

-- Show queries executed in last 30 seconds
SELECT
    SUBSTRING(t.text, 1, 100) AS QueryText,
    s.execution_count,
    s.last_elapsed_time / 1000 AS Duration_ms,
    s.last_execution_time
FROM sys.dm_exec_query_stats s
CROSS APPLY sys.dm_exec_sql_text(s.sql_handle) t
WHERE s.last_execution_time >= @StartTime
ORDER BY s.last_execution_time DESC;

/*
HOW TO USE THIS SCRIPT:
1. Run SQL Server Profiler with events enabled
2. Navigate to job tickets list in application
3. Look for repeated SELECT queries with different WHERE Id = values
4. Count queries - if you see 1 + N pattern, you have N+1 issue
5. Add .Include() in repository to fix
6. Re-run profiler to verify fix (should see JOIN instead of loops)

EXPECTED RESULTS AFTER FIX:
- Query count: 100+ → 1-5 queries
- Execution time: 2-3s → 50-100ms
- Database load: High → Low
- Application performance: Slow → Fast
*/
