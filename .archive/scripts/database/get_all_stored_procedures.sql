-- Query to get all 72 stored procedures in the database
-- This will help identify the 10 missing from Instance2_SP_Inventory.csv

SELECT
    SCHEMA_NAME(schema_id) + '.' + name AS FullProcedureName,
    name AS ProcedureName,
    create_date AS CreatedDate,
    modify_date AS ModifiedDate,
    CASE
        WHEN create_date >= '2025-08-01' THEN 'MIGRATION_OR_RECENT'
        ELSE 'PRE_EXISTING'
    END AS Category
FROM sys.procedures
WHERE schema_id = SCHEMA_ID('dbo')
ORDER BY name;

-- Get count to verify 72
SELECT COUNT(*) AS TotalStoredProcedures
FROM sys.procedures
WHERE schema_id = SCHEMA_ID('dbo');

-- Get procedures created/modified in recent months
SELECT
    name AS ProcedureName,
    create_date AS CreatedDate,
    modify_date AS ModifiedDate
FROM sys.procedures
WHERE schema_id = SCHEMA_ID('dbo')
    AND (create_date >= '2025-08-01' OR modify_date >= '2025-08-01')
ORDER BY modify_date DESC, create_date DESC;
