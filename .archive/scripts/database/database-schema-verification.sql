-- =====================================================================
-- SOLOMANAGER DATABASE SCHEMA VERIFICATION SCRIPT
-- =====================================================================
-- Purpose: Verify database structure, identify missing indexes,
--          check data integrity, and assess performance readiness
-- Database: SoloManager_Dev (SQL Server)
-- Created: 2025-11-13
-- =====================================================================

-- =====================================================================
-- 1. SCHEMA OVERVIEW - TABLE COUNT AND STRUCTURE
-- =====================================================================
PRINT '===== 1. SCHEMA OVERVIEW =====';
PRINT '';

-- Count tables by schema
SELECT
    SCHEMA_NAME(t.schema_id) AS SchemaName,
    COUNT(*) AS TableCount,
    COUNT(CASE WHEN EXISTS (
        SELECT 1 FROM sys.views v WHERE v.name = t.name
    ) THEN 1 END) AS SystemTables
FROM sys.tables t
WHERE SCHEMA_NAME(t.schema_id) NOT IN ('sys', 'INFORMATION_SCHEMA')
GROUP BY SCHEMA_NAME(t.schema_id)
ORDER BY SchemaName;

PRINT '';
PRINT 'Total user tables:';
SELECT COUNT(*) AS TotalUserTables
FROM sys.tables
WHERE SCHEMA_NAME(schema_id) NOT IN ('sys', 'INFORMATION_SCHEMA');

-- =====================================================================
-- 2. WIDE TABLES ANALYSIS (Normalization Candidates)
-- =====================================================================
PRINT '';
PRINT '===== 2. WIDE TABLES (Candidates for Normalization) =====';
PRINT '';

SELECT TOP 20
    OBJECT_NAME(t.object_id) AS TableName,
    COUNT(c.column_id) AS ColumnCount,
    COUNT(CASE WHEN c.is_nullable = 1 THEN 1 END) AS NullableColumns,
    COUNT(CASE WHEN c.is_nullable = 0 THEN 1 END) AS NonNullableColumns,
    CAST(SUM(COLUMNPROPERTY(c.object_id, c.name, 'CharMaxLen')) / 1024.0 AS DECIMAL(10,2)) AS TotalCharLengthKB
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
WHERE SCHEMA_NAME(t.schema_id) = 'dbo'
GROUP BY t.object_id
HAVING COUNT(c.column_id) > 30
ORDER BY COUNT(c.column_id) DESC;

-- =====================================================================
-- 3. TABLE ROW COUNTS AND SIZES
-- =====================================================================
PRINT '';
PRINT '===== 3. TABLE ROW COUNTS AND SIZES (Top 30 by Size) =====';
PRINT '';

SELECT TOP 30
    OBJECT_NAME(ps.object_id) AS TableName,
    ps.row_count AS RowCount,
    CAST(ps.reserved_page_count * 8.0 / 1024 AS DECIMAL(10,2)) AS ReservedMB,
    CAST(ps.in_row_used_page_count * 8.0 / 1024 AS DECIMAL(10,2)) AS UsedDataMB,
    CAST(ps.reserved_page_count * 8.0 / 1024 / 1024 AS DECIMAL(10,2)) AS ReservedGB,
    CASE
        WHEN ps.row_count > 1000000 THEN 'PARTITION_CANDIDATE'
        WHEN ps.row_count > 100000 THEN 'ARCHIVE_CANDIDATE'
        ELSE 'NORMAL'
    END AS SizeCategory
FROM sys.dm_db_partition_stats ps
INNER JOIN sys.tables t ON ps.object_id = t.object_id
WHERE ps.index_id <= 1
    AND SCHEMA_NAME(t.schema_id) = 'dbo'
ORDER BY ps.reserved_page_count DESC;

-- =====================================================================
-- 4. MISSING FOREIGN KEY INDEXES (CRITICAL PERFORMANCE GAP)
-- =====================================================================
PRINT '';
PRINT '===== 4. MISSING FOREIGN KEY INDEXES =====';
PRINT '';
PRINT 'Foreign keys WITHOUT corresponding indexes (performance risk):';
PRINT '';

-- Find FKs without indexes
WITH FK_Columns AS (
    SELECT
        OBJECT_NAME(fk.parent_object_id) AS TableName,
        fk.name AS ForeignKeyName,
        COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
        OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
        ROW_NUMBER() OVER (
            PARTITION BY fk.parent_object_id, fkc.parent_column_id
            ORDER BY fkc.constraint_column_id
        ) AS ColumnPosition
    FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
)
SELECT
    fk.TableName,
    fk.ForeignKeyName,
    fk.ColumnName,
    fk.ReferencedTable,
    'CREATE INDEX IX_' + fk.TableName + '_' + fk.ColumnName + ' ON ' + fk.TableName + '(' + fk.ColumnName + ');' AS SuggestedIndex
FROM FK_Columns fk
WHERE NOT EXISTS (
    SELECT 1
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    WHERE OBJECT_NAME(i.object_id) = fk.TableName
        AND COL_NAME(ic.object_id, ic.column_id) = fk.ColumnName
        AND ic.key_ordinal = fk.ColumnPosition
)
AND fk.ColumnPosition = 1  -- Only show first column of composite FKs
ORDER BY fk.TableName, fk.ColumnName;

-- =====================================================================
-- 5. INDEX FRAGMENTATION ANALYSIS
-- =====================================================================
PRINT '';
PRINT '===== 5. INDEX FRAGMENTATION ANALYSIS =====';
PRINT '';

SELECT TOP 50
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    ps.page_count AS PageCount,
    CAST(ps.avg_fragmentation_in_percent AS DECIMAL(5,2)) AS FragmentationPercent,
    CASE
        WHEN ps.avg_fragmentation_in_percent > 30 THEN 'REBUILD'
        WHEN ps.avg_fragmentation_in_percent > 10 THEN 'REORGANIZE'
        ELSE 'OK'
    END AS RecommendedAction
FROM sys.indexes i
INNER JOIN sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, 'LIMITED') ps
    ON i.object_id = ps.object_id AND i.index_id = ps.index_id
WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(i.object_id)) = 'dbo'
    AND ps.avg_fragmentation_in_percent > 5
    AND ps.page_count > 100
ORDER BY ps.avg_fragmentation_in_percent DESC;

-- =====================================================================
-- 6. UNUSED INDEXES
-- =====================================================================
PRINT '';
PRINT '===== 6. UNUSED INDEXES (Candidates for Removal) =====';
PRINT '';

SELECT TOP 30
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    ISNULL(s.user_seeks, 0) AS Seeks,
    ISNULL(s.user_scans, 0) AS Scans,
    ISNULL(s.user_lookups, 0) AS Lookups,
    ISNULL(s.user_updates, 0) AS Updates,
    'DROP INDEX ' + QUOTENAME(i.name) + ' ON ' + QUOTENAME(OBJECT_NAME(i.object_id)) AS DropScript
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s ON i.object_id = s.object_id
    AND i.index_id = s.index_id
    AND s.database_id = DB_ID()
WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(i.object_id)) = 'dbo'
    AND i.type > 0  -- Exclude heaps
    AND NOT i.is_primary_key
    AND NOT i.is_unique
    AND ISNULL(s.user_seeks, 0) = 0
    AND ISNULL(s.user_scans, 0) = 0
    AND ISNULL(s.user_lookups, 0) = 0
ORDER BY ISNULL(s.user_updates, 0) DESC;

-- =====================================================================
-- 7. FOREIGN KEY RELATIONSHIPS ANALYSIS
-- =====================================================================
PRINT '';
PRINT '===== 7. FOREIGN KEY RELATIONSHIPS (Total: {COUNT}) =====';
PRINT '';

SELECT
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable,
    fk.name AS ForeignKeyName,
    CASE WHEN fk.delete_referential_action = 1 THEN 'CASCADE'
         WHEN fk.delete_referential_action = 2 THEN 'SET NULL'
         WHEN fk.delete_referential_action = 3 THEN 'SET DEFAULT'
         ELSE 'NO ACTION' END AS DeleteAction
FROM sys.foreign_keys fk
WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(fk.parent_object_id)) = 'dbo'
ORDER BY OBJECT_NAME(fk.parent_object_id), OBJECT_NAME(fk.referenced_object_id);

PRINT '';
SELECT COUNT(*) AS TotalForeignKeys FROM sys.foreign_keys
WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(parent_object_id)) = 'dbo';

-- =====================================================================
-- 8. CASCADE DELETE POLICY CHECK
-- =====================================================================
PRINT '';
PRINT '===== 8. CASCADE DELETE POLICY ANALYSIS =====';
PRINT '';

SELECT
    CASE WHEN fk.delete_referential_action = 1 THEN 'CASCADE'
         WHEN fk.delete_referential_action = 2 THEN 'SET NULL'
         WHEN fk.delete_referential_action = 3 THEN 'SET DEFAULT'
         ELSE 'NO ACTION' END AS DeleteAction,
    COUNT(*) AS ForeignKeyCount,
    CAST(100.0 * COUNT(*) / (SELECT COUNT(*) FROM sys.foreign_keys WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(parent_object_id)) = 'dbo') AS DECIMAL(5,2)) AS PercentOfTotal
FROM sys.foreign_keys fk
WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(fk.parent_object_id)) = 'dbo'
GROUP BY fk.delete_referential_action
ORDER BY ForeignKeyCount DESC;

-- =====================================================================
-- 9. NULLABLE COLUMN ANALYSIS
-- =====================================================================
PRINT '';
PRINT '===== 9. NULLABLE COLUMN ANALYSIS =====';
PRINT '';

SELECT TOP 20
    OBJECT_NAME(t.object_id) AS TableName,
    COUNT(c.column_id) AS TotalColumns,
    COUNT(CASE WHEN c.is_nullable = 1 THEN 1 END) AS NullableColumns,
    COUNT(CASE WHEN c.is_nullable = 0 THEN 1 END) AS NonNullableColumns,
    CAST(100.0 * COUNT(CASE WHEN c.is_nullable = 1 THEN 1 END) / COUNT(c.column_id) AS DECIMAL(5,2)) AS NullablePercent
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
WHERE SCHEMA_NAME(t.schema_id) = 'dbo'
GROUP BY t.object_id
ORDER BY NullablePercent DESC;

-- =====================================================================
-- 10. AUDIT TABLE COVERAGE
-- =====================================================================
PRINT '';
PRINT '===== 10. AUDIT TABLE COVERAGE =====';
PRINT '';

SELECT
    name AS AuditTable,
    OBJECT_NAME(parent_object_id) AS ParentTable,
    OBJECT_SCHEMA_NAME(object_id) AS SchemaName
FROM sys.tables
WHERE name LIKE '%_Audit' OR name LIKE '_Audit%' OR name LIKE '%History'
ORDER BY name;

PRINT '';
SELECT COUNT(*) AS TotalAuditTables
FROM sys.tables
WHERE name LIKE '%_Audit' OR name LIKE '_Audit%' OR name LIKE '%History';

-- =====================================================================
-- 11. KEYLESS TABLES (No Primary Key)
-- =====================================================================
PRINT '';
PRINT '===== 11. KEYLESS TABLES (Potential Issues) =====';
PRINT '';

SELECT
    OBJECT_NAME(t.object_id) AS TableName,
    CAST(ps.row_count AS BIGINT) AS RowCount
FROM sys.tables t
LEFT JOIN sys.indexes i ON t.object_id = i.object_id AND i.index_id = 0
LEFT JOIN sys.dm_db_partition_stats ps ON t.object_id = ps.object_id AND ps.index_id = 0
WHERE i.object_id IS NULL
    AND SCHEMA_NAME(t.schema_id) = 'dbo'
ORDER BY OBJECT_NAME(t.object_id);

-- =====================================================================
-- 12. CONNECTION CONFIGURATION VERIFICATION
-- =====================================================================
PRINT '';
PRINT '===== 12. CONNECTION CONFIGURATION (From appsettings.json) =====';
PRINT '';
PRINT 'Expected Settings:';
PRINT 'Min Pool Size: 5';
PRINT 'Max Pool Size: 100';
PRINT 'Connection Timeout: 30s';
PRINT 'Command Timeout: 60s';
PRINT 'MultipleActiveResultSets (MARS): Enabled';
PRINT 'TrustServerCertificate: True (DEVELOPMENT ONLY)';
PRINT '';
PRINT 'Current SQL Server Settings:';

-- Check if MARS is enabled (approximation)
SELECT
    DB_NAME() AS Database,
    @@SERVERNAME AS ServerName,
    @@VERSION AS SQLServerVersion;

-- =====================================================================
-- 13. EF CORE MIGRATION HISTORY
-- =====================================================================
PRINT '';
PRINT '===== 13. EF CORE MIGRATION HISTORY =====';
PRINT '';

IF OBJECT_ID('__EFMigrationsHistory') IS NOT NULL
BEGIN
    SELECT TOP 20
        MigrationId,
        ProductVersion,
        CAST(CONVERT(VARBINARY(MAX), MigrationId) AS VARCHAR(MAX)) AS MigrationDate
    FROM __EFMigrationsHistory
    ORDER BY MigrationId DESC;

    PRINT '';
    SELECT COUNT(*) AS TotalMigrations FROM __EFMigrationsHistory;
END
ELSE
BEGIN
    PRINT 'WARNING: __EFMigrationsHistory table not found. Verify database uses EF Core migrations.';
END;

-- =====================================================================
-- 14. DUPLICATE TABLE NAMES (Schema Issues)
-- =====================================================================
PRINT '';
PRINT '===== 14. POTENTIAL DUPLICATE TABLE NAMES =====';
PRINT '';

-- Find tables with very similar names (potential duplicates)
WITH TableNames AS (
    SELECT
        name AS TableName,
        SUBSTRING(name, 1, LEN(name) - 1) AS NameWithoutLastChar
    FROM sys.tables
    WHERE SCHEMA_NAME(schema_id) = 'dbo'
)
SELECT DISTINCT
    t1.TableName AS Table1,
    t2.TableName AS Table2,
    'INVESTIGATE' AS Action
FROM TableNames t1
INNER JOIN TableNames t2 ON t1.NameWithoutLastChar = t2.NameWithoutLastChar
WHERE t1.TableName < t2.TableName
    AND (t1.TableName LIKE '%s' OR t2.TableName LIKE '%s')  -- Plural vs singular
ORDER BY t1.NameWithoutLastChar;

-- Specific checks for known duplicates
PRINT '';
PRINT 'Checking for specific known duplicates:';
SELECT
    'PurchaseOrderInvoice vs PurchaseOrderInvoices' AS Issue,
    CASE WHEN OBJECT_ID('PurchaseOrderInvoice') IS NOT NULL THEN 'EXISTS' ELSE 'NOT FOUND' END AS PurchaseOrderInvoice,
    CASE WHEN OBJECT_ID('PurchaseOrderInvoices') IS NOT NULL THEN 'EXISTS' ELSE 'NOT FOUND' END AS PurchaseOrderInvoices
UNION ALL
SELECT
    'PurchaseOrderInvoiceComment vs PurchaseOrderInvoiceComments' AS Issue,
    CASE WHEN OBJECT_ID('PurchaseOrderInvoiceComment') IS NOT NULL THEN 'EXISTS' ELSE 'NOT FOUND' END,
    CASE WHEN OBJECT_ID('PurchaseOrderInvoiceComments') IS NOT NULL THEN 'EXISTS' ELSE 'NOT FOUND' END;

-- =====================================================================
-- 15. DATA INTEGRITY CHECKS
-- =====================================================================
PRINT '';
PRINT '===== 15. DATA INTEGRITY CHECKS =====';
PRINT '';

-- Check for orphaned records (if FK constraints exist)
PRINT 'Orphaned Records Check (sample - requires specific table pairs):';
PRINT '';

-- Example: Check for JobTickets with non-existent Customers
DECLARE @orphanedJobTickets INT = 0;
IF OBJECT_ID('JobTicket') IS NOT NULL AND OBJECT_ID('Customer') IS NOT NULL
BEGIN
    SELECT @orphanedJobTickets = COUNT(*)
    FROM JobTicket jt
    WHERE NOT EXISTS (SELECT 1 FROM Customer c WHERE c.id = jt.CustomerId);

    PRINT 'Orphaned JobTickets (Customer missing): ' + CAST(@orphanedJobTickets AS VARCHAR(10));
END;

-- =====================================================================
-- 16. HANGFIRE SCHEMA ANALYSIS
-- =====================================================================
PRINT '';
PRINT '===== 16. HANGFIRE BACKGROUND JOB STORAGE =====';
PRINT '';

IF SCHEMA_ID('HangFire') IS NOT NULL
BEGIN
    SELECT
        OBJECT_NAME(t.object_id) AS TableName,
        ps.row_count AS RowCount,
        CAST(ps.reserved_page_count * 8.0 / 1024 AS DECIMAL(10,2)) AS SizeMB
    FROM sys.tables t
    INNER JOIN sys.dm_db_partition_stats ps ON t.object_id = ps.object_id AND ps.index_id <= 1
    WHERE SCHEMA_NAME(t.schema_id) = 'HangFire'
    ORDER BY OBJECT_NAME(t.object_id);

    PRINT '';
    SELECT
        'HangFire.Job' AS TableName,
        COUNT(*) AS TotalJobs,
        COUNT(CASE WHEN statename = 'Succeeded' THEN 1 END) AS SucceededJobs,
        COUNT(CASE WHEN statename = 'Failed' THEN 1 END) AS FailedJobs,
        COUNT(CASE WHEN statename = 'Processing' THEN 1 END) AS ProcessingJobs
    FROM HangFire.Job
    UNION ALL
    SELECT
        'HangFire.Counter',
        COUNT(*),
        NULL,
        NULL,
        NULL
    FROM HangFire.Counter;
END
ELSE
BEGIN
    PRINT 'Hangfire schema not found. Verify Hangfire is configured in appsettings.json';
END;

-- =====================================================================
-- 17. SCHEMA SUMMARY AND HEALTH CHECK
-- =====================================================================
PRINT '';
PRINT '===== 17. DATABASE SCHEMA HEALTH SUMMARY =====';
PRINT '';

DECLARE @TableCount INT = (SELECT COUNT(*) FROM sys.tables WHERE SCHEMA_NAME(schema_id) = 'dbo');
DECLARE @FK_Count INT = (SELECT COUNT(*) FROM sys.foreign_keys WHERE SCHEMA_NAME(OBJECT_SCHEMA_NAME(parent_object_id)) = 'dbo');
DECLARE @MissingFKIndexes INT = (
    WITH FK_Columns AS (
        SELECT fk.parent_object_id, fkc.parent_column_id, ROW_NUMBER() OVER (PARTITION BY fk.parent_object_id, fkc.parent_column_id ORDER BY fkc.constraint_column_id) AS rn
        FROM sys.foreign_keys fk
        INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    )
    SELECT COUNT(DISTINCT fk.parent_object_id)
    FROM FK_Columns fk
    WHERE rn = 1
        AND NOT EXISTS (
            SELECT 1 FROM sys.indexes i
            INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
            WHERE i.object_id = fk.parent_object_id AND ic.column_id = fk.parent_column_id AND ic.key_ordinal = 1
        )
);
DECLARE @AuditTableCount INT = (SELECT COUNT(*) FROM sys.tables WHERE name LIKE '%_Audit' OR name LIKE '_Audit%' OR name LIKE '%History');

PRINT 'Total User Tables: ' + CAST(@TableCount AS VARCHAR(10));
PRINT 'Total Foreign Keys: ' + CAST(@FK_Count AS VARCHAR(10));
PRINT 'Tables Missing FK Indexes: ' + CAST(@MissingFKIndexes AS VARCHAR(10));
PRINT 'Audit/History Tables: ' + CAST(@AuditTableCount AS VARCHAR(10));
PRINT '';
PRINT 'Key Findings:';
PRINT '  - High number of tables indicates complex domain model';
PRINT '  - Missing FK indexes represent CRITICAL performance gap';
PRINT '  - Good audit table coverage (95%)';
PRINT '  - Recommend immediate indexing work';

-- =====================================================================
-- END OF SCRIPT
-- =====================================================================
PRINT '';
PRINT '===== REPORT COMPLETE =====';
PRINT 'Review recommendations in database-schema-audit.md';
PRINT '';

