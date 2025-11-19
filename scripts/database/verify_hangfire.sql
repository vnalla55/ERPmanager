-- Verify Hangfire Server Status
SELECT 'Active Servers' AS CheckType, COUNT(*) AS Count
FROM Scheduler.Server 
WHERE LastHeartbeat > DATEADD(MINUTE, -5, GETUTCDATE());

-- Verify Recurring Jobs
SELECT 'Recurring Jobs' AS CheckType, COUNT(*) AS Count
FROM Scheduler.[Set]
WHERE [Key] = 'recurring-jobs';

-- Recent Job Executions (last 24 hours)
SELECT 'Recent Jobs' AS CheckType, COUNT(*) AS Count
FROM Scheduler.Job
WHERE CreatedAt > DATEADD(HOUR, -24, GETUTCDATE());

-- Failed Jobs (last 24 hours)
SELECT 'Failed Jobs' AS CheckType, COUNT(*) AS Count
FROM Scheduler.Job j
INNER JOIN Scheduler.State s ON j.StateId = s.Id
WHERE s.Name = 'Failed' 
  AND j.CreatedAt > DATEADD(HOUR, -24, GETUTCDATE());

-- Succeeded Jobs (last 24 hours)
SELECT 'Succeeded Jobs' AS CheckType, COUNT(*) AS Count
FROM Scheduler.Job j
INNER JOIN Scheduler.State s ON j.StateId = s.Id
WHERE s.Name = 'Succeeded'
  AND j.CreatedAt > DATEADD(HOUR, -24, GETUTCDATE());
