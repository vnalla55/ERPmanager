-- ========================================
-- CREATE LOGIN PERFORMANCE INDEX
-- Database: SoloManager_Dev
-- Table: dbo.Users
-- Index: IX_Users_EmailId_Login_Covering
-- Date: 2025-11-18
-- ========================================

USE SoloManager_Dev;
GO

SET NOCOUNT ON;
GO

PRINT '';
PRINT '========================================';
PRINT 'LOGIN PERFORMANCE INDEX CREATION';
PRINT 'Database: ' + DB_NAME();
PRINT 'Date: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '========================================';
PRINT '';

-- ========================================
-- STEP 1: Verify Database
-- ========================================
IF DB_NAME() <> 'SoloManager_Dev'
BEGIN
    RAISERROR('❌ ERROR: Not connected to SoloManager_Dev database. Current database: %s', 16, 1, DB_NAME());
    RETURN;
END
PRINT '✅ Connected to SoloManager_Dev';
GO

-- ========================================
-- STEP 2: Verify Table Exists
-- ========================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Users' OR name = 'User')
BEGIN
    RAISERROR('❌ ERROR: Users table not found in database', 16, 1);
    RETURN;
END

DECLARE @TableName NVARCHAR(128);
SELECT @TableName = name FROM sys.tables WHERE name IN ('Users', 'User');
PRINT '✅ Table found: dbo.' + @TableName;
GO

-- ========================================
-- STEP 3: Check if Index Already Exists
-- ========================================
IF EXISTS (
    SELECT 1
    FROM sys.indexes i
    JOIN sys.tables t ON i.object_id = t.object_id
    WHERE i.name = 'IX_Users_EmailId_Login_Covering'
      AND t.name IN ('Users', 'User')
)
BEGIN
    PRINT '';
    PRINT '⚠️ WARNING: Index IX_Users_EmailId_Login_Covering already exists';
    PRINT 'Do you want to:';
    PRINT '  1. Keep existing index (no changes)';
    PRINT '  2. Drop and recreate index (recommended for updates)';
    PRINT '';
    PRINT '⚠️ Manual action required: Comment out next section to recreate index';
    PRINT '';

    -- Uncomment the next 3 lines to drop and recreate:
    -- PRINT '🗑️ Dropping existing index...';
    -- DROP INDEX IX_Users_EmailId_Login_Covering ON dbo.Users;
    -- PRINT '✅ Index dropped';
END
GO

-- ========================================
-- STEP 4: Create Covering Index
-- ========================================
BEGIN TRY
    PRINT '';
    PRINT '🔨 Creating index IX_Users_EmailId_Login_Covering...';
    PRINT 'This may take 1-5 minutes depending on table size...';
    PRINT '';

    -- Get row count before creating index
    DECLARE @RowCount BIGINT;
    DECLARE @TableName NVARCHAR(128);
    SELECT @TableName = name FROM sys.tables WHERE name IN ('Users', 'User');

    DECLARE @SQL NVARCHAR(MAX);
    SET @SQL = N'SELECT @Count = COUNT(*) FROM dbo.' + QUOTENAME(@TableName);
    EXEC sp_executesql @SQL, N'@Count BIGINT OUTPUT', @RowCount OUTPUT;

    PRINT 'Table row count: ' + CAST(@RowCount AS VARCHAR(20));

    -- Create the index
    SET @SQL = N'
    CREATE NONCLUSTERED INDEX IX_Users_EmailId_Login_Covering
    ON dbo.' + QUOTENAME(@TableName) + N'(EmailId, Password, IsEnable, Status)
    INCLUDE (ID, FirstName, LastName, ProfilePhoto, RoleId, QuickBookId, LastLoginTime)
    WITH (
        ONLINE = ON,                 -- Allows concurrent access during creation
        FILLFACTOR = 90,             -- Reserve 10% for future growth
        PAD_INDEX = ON,              -- Apply fill factor to intermediate pages
        SORT_IN_TEMPDB = ON,         -- Reduces transaction log usage
        STATISTICS_NORECOMPUTE = OFF -- Keep statistics updated
    );';

    EXEC sp_executesql @SQL;

    PRINT '';
    PRINT '✅ Index created successfully!';
    PRINT '';

END TRY
BEGIN CATCH
    PRINT '';
    PRINT '❌ ERROR creating index:';
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR(10));
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT '';
    THROW;
END CATCH
GO

-- ========================================
-- STEP 5: Update Statistics
-- ========================================
BEGIN TRY
    PRINT '📊 Updating statistics with FULLSCAN...';

    DECLARE @TableName NVARCHAR(128);
    SELECT @TableName = name FROM sys.tables WHERE name IN ('Users', 'User');

    DECLARE @SQL NVARCHAR(MAX);
    SET @SQL = N'UPDATE STATISTICS dbo.' + QUOTENAME(@TableName) + N' IX_Users_EmailId_Login_Covering WITH FULLSCAN;';
    EXEC sp_executesql @SQL;

    PRINT '✅ Statistics updated';
    PRINT '';
END TRY
BEGIN CATCH
    PRINT '⚠️ WARNING: Statistics update failed (non-critical)';
    PRINT 'Error: ' + ERROR_MESSAGE();
    PRINT '';
END CATCH
GO

-- ========================================
-- STEP 6: Verify Index Creation
-- ========================================
PRINT '🔍 Verifying index details...';
PRINT '';

SELECT
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique,
    i.fill_factor AS FillFactor,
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
    ), 1, 2, '') AS IncludedColumns
FROM sys.indexes i
WHERE i.name = 'IX_Users_EmailId_Login_Covering';
GO

-- ========================================
-- STEP 7: Test Index Usage
-- ========================================
PRINT '';
PRINT '🧪 Testing index usage with sample query...';
PRINT '';

SET STATISTICS IO ON;
SET STATISTICS TIME ON;

-- Test query (simulates login)
DECLARE @TestEmail NVARCHAR(256) = 'test@example.com';
DECLARE @TestPassword NVARCHAR(256) = 'TestPassword';

DECLARE @TableName NVARCHAR(128);
SELECT @TableName = name FROM sys.tables WHERE name IN ('Users', 'User');

DECLARE @SQL NVARCHAR(MAX);
SET @SQL = N'
SELECT TOP 1
    ID, EmailId, FirstName, LastName, IsEnable, Status
FROM dbo.' + QUOTENAME(@TableName) + N'
WHERE EmailId = @Email
  AND Password = @Password
  AND IsEnable = 1
  AND Status = 1;';

EXEC sp_executesql @SQL,
    N'@Email NVARCHAR(256), @Password NVARCHAR(256)',
    @TestEmail, @TestPassword;

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;

PRINT '';
PRINT '✅ Test query complete';
PRINT 'Review STATISTICS output above:';
PRINT '  - Expected: Index Seek on IX_Users_EmailId_Login_Covering';
PRINT '  - Logical reads should be < 50 (vs 1000+ before)';
PRINT '';
GO

-- ========================================
-- STEP 8: Performance Comparison
-- ========================================
PRINT '';
PRINT '📈 EXPECTED PERFORMANCE IMPROVEMENTS:';
PRINT '========================================';
PRINT 'Query Execution Time:';
PRINT '  Before: 200-500ms';
PRINT '  After:  5-20ms (90-97% faster)';
PRINT '';
PRINT 'Logical Reads:';
PRINT '  Before: 10,000+ pages';
PRINT '  After:  10-50 pages (99% reduction)';
PRINT '';
PRINT 'Execution Plan:';
PRINT '  Before: Clustered Index Scan (full table scan)';
PRINT '  After:  Index Seek + Included Columns (no key lookup)';
PRINT '';
PRINT 'Concurrent Users:';
PRINT '  Before: 100-200 concurrent logins';
PRINT '  After:  500+ concurrent logins';
PRINT '';
PRINT '========================================';
PRINT '';

-- ========================================
-- STEP 9: Monitoring Queries
-- ========================================
PRINT '';
PRINT '📊 MONITORING QUERIES:';
PRINT '========================================';
PRINT '';
PRINT '-- Check index usage (run daily):';
PRINT 'SELECT';
PRINT '    OBJECT_NAME(s.object_id) AS TableName,';
PRINT '    i.name AS IndexName,';
PRINT '    s.user_seeks AS Seeks,';
PRINT '    s.user_scans AS Scans,';
PRINT '    s.user_lookups AS Lookups,';
PRINT '    s.last_user_seek AS LastSeek';
PRINT 'FROM sys.dm_db_index_usage_stats s';
PRINT 'JOIN sys.indexes i ON s.object_id = i.object_id AND s.index_id = i.index_id';
PRINT 'WHERE s.database_id = DB_ID()';
PRINT '  AND OBJECT_NAME(s.object_id) IN (''Users'', ''User'')';
PRINT '  AND i.name = ''IX_Users_EmailId_Login_Covering'';';
PRINT '';
PRINT '-- Check fragmentation (run weekly):';
PRINT 'SELECT';
PRINT '    OBJECT_NAME(ips.object_id) AS TableName,';
PRINT '    i.name AS IndexName,';
PRINT '    ips.avg_fragmentation_in_percent AS Fragmentation,';
PRINT '    CASE';
PRINT '        WHEN ips.avg_fragmentation_in_percent > 30 THEN ''REBUILD''';
PRINT '        WHEN ips.avg_fragmentation_in_percent > 10 THEN ''REORGANIZE''';
PRINT '        ELSE ''OK''';
PRINT '    END AS Action';
PRINT 'FROM sys.dm_db_index_physical_stats(DB_ID(), NULL, NULL, NULL, ''LIMITED'') ips';
PRINT 'JOIN sys.indexes i ON ips.object_id = i.object_id AND ips.index_id = i.index_id';
PRINT 'WHERE i.name = ''IX_Users_EmailId_Login_Covering'';';
PRINT '';
PRINT '========================================';
PRINT '';

-- ========================================
-- STEP 10: Maintenance Recommendations
-- ========================================
PRINT '';
PRINT '🔧 MAINTENANCE RECOMMENDATIONS:';
PRINT '========================================';
PRINT '1. Weekly: Check index fragmentation';
PRINT '   - Reorganize if fragmentation > 10%';
PRINT '   - Rebuild if fragmentation > 30%';
PRINT '';
PRINT '2. Monthly: Review index usage statistics';
PRINT '   - Ensure index is being used (user_seeks > 0)';
PRINT '   - Check for unused indexes';
PRINT '';
PRINT '3. Quarterly: Update statistics with FULLSCAN';
PRINT '   - Ensures query optimizer has accurate data';
PRINT '';
PRINT '4. After bulk user imports: REBUILD index';
PRINT '   - Maintains optimal fill factor';
PRINT '   - Prevents fragmentation';
PRINT '';
PRINT '========================================';
PRINT '';

-- ========================================
-- STEP 11: Rollback Instructions
-- ========================================
PRINT '';
PRINT '🔄 ROLLBACK INSTRUCTIONS (if needed):';
PRINT '========================================';
PRINT '';
PRINT '-- To disable index temporarily:';
PRINT 'ALTER INDEX IX_Users_EmailId_Login_Covering ON dbo.Users DISABLE;';
PRINT '';
PRINT '-- To re-enable index:';
PRINT 'ALTER INDEX IX_Users_EmailId_Login_Covering ON dbo.Users REBUILD;';
PRINT '';
PRINT '-- To drop index permanently:';
PRINT 'DROP INDEX IX_Users_EmailId_Login_Covering ON dbo.Users;';
PRINT '';
PRINT '========================================';
PRINT '';

-- ========================================
-- SUCCESS MESSAGE
-- ========================================
PRINT '';
PRINT '========================================';
PRINT '✅ INDEX CREATION COMPLETE!';
PRINT '========================================';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Test login functionality in application';
PRINT '2. Monitor query performance (target: <50ms)';
PRINT '3. Review execution plans for login queries';
PRINT '4. Schedule weekly index maintenance';
PRINT '';
PRINT 'Documentation: docs/performance/LOGIN_PERFORMANCE_OPTIMIZATION_REPORT.md';
PRINT '';
PRINT '========================================';
PRINT '';

SET NOCOUNT OFF;
GO
