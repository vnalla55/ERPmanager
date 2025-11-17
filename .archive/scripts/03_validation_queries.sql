/*
  Purpose: Read-only validation queries for DB after Instance-2 changes
  Author: Instance-2 EF/SQL Modernizer
  Date: 2025-09-26
  Ticket: Instance-2 / DB & Data Access
*/

-- 1) Validate missing SP now exists
SELECT name AS ProcName,
       SCHEMA_NAME(schema_id) AS [Schema],
       'PRESENT' AS [Status]
FROM sys.procedures
WHERE name = N'SP_Datatable_PurchaseOrder' AND SCHEMA_NAME(schema_id) = N'dbo';

-- 2) Hangfire schema spot-check (configured schema: Scheduler)
SELECT s.name AS [Schema], t.name AS [ObjectName]
FROM sys.objects t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = N'Scheduler' AND t.type IN ('U','V','P')
ORDER BY t.type, t.name;

-- 3) Server and database info
SELECT @@SERVERNAME AS ServerName,
       DB_NAME()     AS DatabaseName,
       CONVERT(varchar(128), SERVERPROPERTY('ProductVersion')) AS ProductVersion,
       CONVERT(varchar(128), SERVERPROPERTY('ProductLevel'))   AS ProductLevel,
       CONVERT(varchar(128), SERVERPROPERTY('Edition'))        AS Edition;

GO

-- 5) Hangfire schema version rowcount (Scheduler.Schema)
BEGIN TRY
  SELECT COUNT(*) AS HangfireSchemaVersionRows
  FROM [Scheduler].[Schema];
END TRY
BEGIN CATCH
  SELECT -1 AS HangfireSchemaVersionRows,
         ERROR_NUMBER() AS ErrorNumber,
         ERROR_MESSAGE() AS ErrorMessage;
END CATCH;

-- 6) Disabled or untrusted constraints (global)
SELECT OBJECT_SCHEMA_NAME(parent_object_id) AS [Schema],
       OBJECT_NAME(parent_object_id)        AS [Table],
       name                                 AS ConstraintName,
       is_disabled,
       is_not_trusted
FROM sys.check_constraints
WHERE is_disabled = 1 OR is_not_trusted = 1
ORDER BY [Schema],[Table],ConstraintName;

-- 7) Exercise wrapper proc (limit output to 5 rows to avoid noise)
SET NOCOUNT ON;
SET ROWCOUNT 5;
EXEC dbo.SP_Datatable_PurchaseOrder;
SET ROWCOUNT 0;


-- 4) Stored procedures count vs expected
DECLARE @EXPECTED INT = 62;
WITH APP_PROCS AS (
  SELECT p.name AS ProcName,
         s.name AS [Schema]
  FROM sys.procedures p
  JOIN sys.schemas s ON s.schema_id = p.schema_id
  WHERE s.name = N'dbo'
)
SELECT COUNT(*) AS present_count,
       @EXPECTED AS expected_count,
       CASE WHEN COUNT(*) = @EXPECTED THEN 'OK' ELSE 'MISMATCH' END AS [Status]
FROM APP_PROCS;
