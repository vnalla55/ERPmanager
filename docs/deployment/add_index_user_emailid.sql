-- ============================================================================
-- Script: Add nonclustered index on User.EmailId column
-- Database: SoloManager_Dev
-- Purpose: Optimize login query performance by indexing EmailId lookup
-- Author: Stephen Baltazar
-- Date: 2025-11-17
-- ============================================================================

-- Prerequisite check: Verify table exists
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES
               WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'User')
BEGIN
    RAISERROR('Table dbo.[User] does not exist. Cannot create index.', 16, 1)
    RETURN
END

-- Check if index already exists
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE object_id = OBJECT_ID('dbo.[User]')
           AND name = 'IX_User_EmailId')
BEGIN
    PRINT 'Index IX_User_EmailId already exists on dbo.[User]. Skipping creation.'
    RETURN
END

-- Create nonclustered index on EmailId column
-- Included columns: Password, IsEnable, Status for covering index optimization
-- This allows the login query to be satisfied entirely from the index without table lookup
CREATE NONCLUSTERED INDEX IX_User_EmailId
ON dbo.[User] (EmailId)
INCLUDE (Password, IsEnable, Status)
WITH (
    FILLFACTOR = 90,           -- Reserve 10% free space for future inserts/updates
    ONLINE = ON,               -- Allow concurrent DML operations during index creation
    SORT_IN_TEMPDB = ON,       -- Use tempdb for sort operations (faster on large tables)
    DATA_COMPRESSION = PAGE    -- Enable page-level compression to reduce storage
);

-- Verify index was created successfully
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE object_id = OBJECT_ID('dbo.[User]')
           AND name = 'IX_User_EmailId')
BEGIN
    PRINT 'SUCCESS: Index IX_User_EmailId created on dbo.[User].'
    PRINT 'Index details:'

    SELECT
        i.name AS IndexName,
        i.type_desc AS IndexType,
        i.fill_factor AS FillFactor,
        COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
        ic.is_included_column AS IsIncludedColumn,
        ic.key_ordinal AS KeyOrdinal
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    WHERE i.object_id = OBJECT_ID('dbo.[User]')
      AND i.name = 'IX_User_EmailId'
    ORDER BY ic.is_included_column, ic.key_ordinal;
END
ELSE
BEGIN
    RAISERROR('ERROR: Index IX_User_EmailId was not created successfully.', 16, 1)
END

-- Usage notes:
-- This index optimizes the login query in UserRepo.LoginAsync:
--   WHERE u.EmailId.Trim().ToLower() == normalizedEmail
--     AND u.Password == encryptedPassword
--     AND u.IsEnable == true
--     AND u.Status == (int)StatusEnum.Active
--
-- The index covers all columns needed for the WHERE clause (EmailId, Password, IsEnable, Status)
-- This eliminates the need for a key lookup to the base table, improving query performance.
--
-- Estimated performance improvement:
-- - Before: Table scan or clustered index scan
-- - After: Index seek on IX_User_EmailId (significantly faster for single-user lookups)
--
-- Maintenance:
-- - Run UPDATE STATISTICS dbo.[User] (IX_User_EmailId) after bulk data changes
-- - Monitor index fragmentation: SELECT * FROM sys.dm_db_index_physical_stats(DB_ID(), OBJECT_ID('dbo.[User]'), NULL, NULL, 'DETAILED')
-- - Rebuild if fragmentation > 30%: ALTER INDEX IX_User_EmailId ON dbo.[User] REBUILD
