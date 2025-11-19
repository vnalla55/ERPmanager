-- Script to find and create missing foreign key indexes in SoloManager_Dev
-- This identifies 50-60 missing FK indexes that cause table scans

USE SoloManager_Dev;
GO

PRINT '=== Finding Missing Foreign Key Indexes ===';
PRINT '';

-- Step 1: Find all foreign keys without supporting indexes
DECLARE @MissingIndexes TABLE (
    TableName NVARCHAR(128),
    ColumnName NVARCHAR(128),
    ForeignKeyName NVARCHAR(128),
    CreateIndexSQL NVARCHAR(MAX)
);

INSERT INTO @MissingIndexes
SELECT
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    fk.name AS ForeignKeyName,
    'CREATE NONCLUSTERED INDEX IX_' + OBJECT_NAME(fk.parent_object_id) + '_' +
        COL_NAME(fkc.parent_column_id, fkc.parent_column_id) +
        ' ON ' + SCHEMA_NAME(OBJECTPROPERTY(fk.parent_object_id, 'SchemaId')) + '.' +
        OBJECT_NAME(fk.parent_object_id) +
        '(' + COL_NAME(fkc.parent_object_id, fkc.parent_column_id) + ');' AS CreateIndexSQL
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc
    ON fk.object_id = fkc.constraint_object_id
LEFT JOIN sys.index_columns AS ic
    ON fkc.parent_object_id = ic.object_id
    AND fkc.parent_column_id = ic.column_id
    AND ic.index_column_id = 1  -- First column in index
WHERE ic.object_id IS NULL  -- No index found
    AND OBJECT_NAME(fk.parent_object_id) NOT LIKE 'sys%'  -- Exclude system tables
ORDER BY TableName, ColumnName;

-- Step 2: Display summary
DECLARE @TotalMissing INT = (SELECT COUNT(*) FROM @MissingIndexes);
PRINT 'Found ' + CAST(@TotalMissing AS NVARCHAR(10)) + ' missing foreign key indexes';
PRINT '';

-- Step 3: Display top 20 tables with missing indexes
PRINT '=== Top 20 Tables with Missing FK Indexes ===';
SELECT TOP 20
    TableName,
    COUNT(*) AS MissingIndexCount
FROM @MissingIndexes
GROUP BY TableName
ORDER BY COUNT(*) DESC;

PRINT '';
PRINT '=== Missing Index Details ===';
SELECT TableName, ColumnName, ForeignKeyName
FROM @MissingIndexes
ORDER BY TableName;

-- Step 4: Generate CREATE INDEX statements
PRINT '';
PRINT '=== Generated CREATE INDEX Statements ===';
PRINT 'Copy and execute these statements to create missing indexes:';
PRINT '';

DECLARE @SQL NVARCHAR(MAX);
DECLARE index_cursor CURSOR FOR
    SELECT CreateIndexSQL FROM @MissingIndexes ORDER BY TableName;

OPEN index_cursor;
FETCH NEXT FROM index_cursor INTO @SQL;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT @SQL;
    FETCH NEXT FROM index_cursor INTO @SQL;
END;

CLOSE index_cursor;
DEALLOCATE index_cursor;

-- Step 5: (OPTIONAL) Execute index creation
-- UNCOMMENT BELOW TO AUTO-CREATE INDEXES (USE WITH CAUTION!)
/*
PRINT '';
PRINT '=== Creating Missing Indexes ===';

DECLARE create_cursor CURSOR FOR
    SELECT CreateIndexSQL FROM @MissingIndexes ORDER BY TableName;

OPEN create_cursor;
FETCH NEXT FROM create_cursor INTO @SQL;

WHILE @@FETCH_STATUS = 0
BEGIN
    BEGIN TRY
        EXEC sp_executesql @SQL;
        PRINT '✓ Created: ' + @SQL;
    END TRY
    BEGIN CATCH
        PRINT '✗ Failed: ' + @SQL;
        PRINT '  Error: ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM create_cursor INTO @SQL;
END;

CLOSE create_cursor;
DEALLOCATE create_cursor;

PRINT '';
PRINT '=== Index Creation Complete ===';
*/

-- Step 6: Verify index usage after creation
-- Run this query 24 hours after creating indexes to verify they're being used
/*
SELECT
    OBJECT_NAME(ius.object_id) AS TableName,
    i.name AS IndexName,
    ius.user_seeks + ius.user_scans AS TotalReads,
    ius.user_updates AS TotalWrites,
    ius.last_user_seek AS LastUsed,
    CASE
        WHEN ius.user_seeks + ius.user_scans = 0 THEN 'Not used - consider dropping'
        WHEN ius.user_seeks + ius.user_scans < 100 THEN 'Low usage'
        ELSE 'Good usage'
    END AS UsageAssessment
FROM sys.dm_db_index_usage_stats ius
INNER JOIN sys.indexes i
    ON ius.object_id = i.object_id
    AND ius.index_id = i.index_id
WHERE i.name LIKE 'IX_%'
    AND OBJECT_NAME(ius.object_id) IN (SELECT TableName FROM @MissingIndexes)
ORDER BY TotalReads DESC;
*/

PRINT '';
PRINT '=== Script Complete ===';
PRINT 'Review the generated CREATE INDEX statements above';
PRINT 'Uncomment Step 5 to auto-execute (backup database first!)';

GO
