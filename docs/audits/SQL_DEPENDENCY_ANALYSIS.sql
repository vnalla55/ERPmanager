-- ===================================================================
-- SQL DEPENDENCY ANALYSIS FOR DATABASE MISSPELLING FIX
-- ===================================================================
-- Database: SoloManager_Dev
-- Server: 4.151.208.93,1433
-- Created: 2025-11-15
-- Purpose: Comprehensive dependency analysis for table/column renames
--
-- Tables Being Renamed (6):
-- 1. BatchInvoiceMappping → BatchInvoiceMapping
-- 2. BilingTypeBranchMapping (COLUMN: BilingTypeId → BillingTypeId)
-- 3. EmployeeCommisionAndBonus → EmployeeCommissionAndBonus
-- 4. UserCommisionAndBonus → UserCommissionAndBonus
-- 5. LeaseLocaionSavage → LeaseLocationSalvage
-- 6. BIllLineItemBillCom → BillLineItemBillCom
-- 7. PurchaseOrderInvoiceAttachement → PurchaseOrderInvoiceAttachment
-- 8. FieldTicketBilingType (COLUMN: BilingTypeId → BillingTypeId)
-- 9. FieldTicketBilingType (COLUMN: BilingTypeName → BillingTypeName)
--
-- Columns Being Renamed (8):
-- 1. EmployeeCommissionAndBonus.Option4CommisionFrequencyId → Option4CommissionFrequencyId
-- 2. EmployeeCommissionAndBonus.Option5CommisionFrequencyId → Option5CommissionFrequencyId
-- 3. UserCommissionAndBonus.Option4CommisionFrequencyId → Option4CommissionFrequencyId
-- 4. UserCommissionAndBonus.Option5CommisionFrequencyId → Option5CommissionFrequencyId
-- 5. BilingTypeBranchMapping.BilingTypeId → BillingTypeId
-- 6. FieldTicketBilingType.BilingTypeId → BillingTypeId
-- 7. FieldTicketBilingType.BilingTypeName → BillingTypeName
-- 8. JobTicketInvoice.BilingTypeId → BillingTypeId
--
-- ===================================================================

USE SoloManager_Dev;
GO

-- ===================================================================
-- SECTION 1: IDENTIFY ALL STORED PROCEDURES WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 1: STORED PROCEDURES WITH DEPENDENCIES ON RENAMED TABLES/COLUMNS';
PRINT '===============================================================================';
PRINT '';

-- Create temp table to store results
CREATE TABLE #SPDependencies (
    SprocName NVARCHAR(256),
    SchemaName NVARCHAR(128),
    ObjectType NVARCHAR(60),
    DependencyType NVARCHAR(MAX),
    DefinitionContains NVARCHAR(256),
    LineNumber INT,
    CodeLine NVARCHAR(MAX),
    SearchPattern NVARCHAR(256)
);

-- Array of search patterns (old names to find)
DECLARE @SearchPatterns TABLE (
    TableName NVARCHAR(256),
    ColumnName NVARCHAR(256),
    PatternType NVARCHAR(50)
);

INSERT INTO @SearchPatterns (TableName, ColumnName, PatternType) VALUES
    ('BatchInvoiceMappping', NULL, 'TABLE'),
    ('EmployeeCommisionAndBonus', NULL, 'TABLE'),
    ('UserCommisionAndBonus', NULL, 'TABLE'),
    ('LeaseLocaionSavage', NULL, 'TABLE'),
    ('BIllLineItemBillCom', NULL, 'TABLE'),
    ('PurchaseOrderInvoiceAttachement', NULL, 'TABLE'),
    ('BilingTypeBranchMapping', 'BilingTypeId', 'COLUMN'),
    ('FieldTicketBilingType', 'BilingTypeId', 'COLUMN'),
    ('FieldTicketBilingType', 'BilingTypeName', 'COLUMN'),
    ('JobTicketInvoice', 'BilingTypeId', 'COLUMN'),
    ('EmployeeCommissionAndBonus', 'Option4CommisionFrequencyId', 'COLUMN'),
    ('EmployeeCommissionAndBonus', 'Option5CommisionFrequencyId', 'COLUMN'),
    ('UserCommissionAndBonus', 'Option4CommisionFrequencyId', 'COLUMN'),
    ('UserCommissionAndBonus', 'Option5CommisionFrequencyId', 'COLUMN'),
    ('BilingTypeBranchMapping', 'BilingTypeId', 'COLUMN'),
    (NULL, 'Commision', 'PARTIAL_COLUMN'),
    (NULL, 'BilingType', 'PARTIAL_TABLE');

-- Query 1: Find stored procedures containing misspelled names
DECLARE @StoredProcCursor CURSOR;
SET @StoredProcCursor = CURSOR FOR
SELECT o.name, s.name
FROM sys.objects o
INNER JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type = 'P'
ORDER BY s.name, o.name;

DECLARE @SpName NVARCHAR(256), @SchName NVARCHAR(128);

OPEN @StoredProcCursor;
FETCH NEXT FROM @StoredProcCursor INTO @SpName, @SchName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @SqlModule NVARCHAR(MAX);
    SELECT @SqlModule = sm.definition
    FROM sys.sql_modules sm
    INNER JOIN sys.objects o ON sm.object_id = o.object_id
    WHERE o.name = @SpName AND o.schema_id = (SELECT schema_id FROM sys.schemas WHERE name = @SchName);

    -- Check for each search pattern
    IF @SqlModule LIKE '%BatchInvoiceMappping%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'BatchInvoiceMappping', NULL, NULL, 'BatchInvoiceMappping');

    IF @SqlModule LIKE '%EmployeeCommisionAndBonus%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'EmployeeCommisionAndBonus', NULL, NULL, 'EmployeeCommisionAndBonus');

    IF @SqlModule LIKE '%UserCommisionAndBonus%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'UserCommisionAndBonus', NULL, NULL, 'UserCommisionAndBonus');

    IF @SqlModule LIKE '%LeaseLocaionSavage%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'LeaseLocaionSavage', NULL, NULL, 'LeaseLocaionSavage');

    IF @SqlModule LIKE '%BIllLineItemBillCom%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'BIllLineItemBillCom', NULL, NULL, 'BIllLineItemBillCom');

    IF @SqlModule LIKE '%PurchaseOrderInvoiceAttachement%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'PurchaseOrderInvoiceAttachement', NULL, NULL, 'PurchaseOrderInvoiceAttachement');

    IF @SqlModule LIKE '%BilingTypeId%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'COLUMN_REFERENCE', 'BilingTypeId', NULL, NULL, 'BilingTypeId');

    IF @SqlModule LIKE '%BilingTypeName%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'COLUMN_REFERENCE', 'BilingTypeName', NULL, NULL, 'BilingTypeName');

    IF @SqlModule LIKE '%BilingTypeBranchMapping%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'BilingTypeBranchMapping', NULL, NULL, 'BilingTypeBranchMapping');

    IF @SqlModule LIKE '%FieldTicketBilingType%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'FieldTicketBilingType', NULL, NULL, 'FieldTicketBilingType');

    IF @SqlModule LIKE '%JobTicketInvoice%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'TABLE_REFERENCE', 'JobTicketInvoice', NULL, NULL, 'JobTicketInvoice');

    IF @SqlModule LIKE '%Option4CommisionFrequencyId%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'COLUMN_REFERENCE', 'Option4CommisionFrequencyId', NULL, NULL, 'Option4CommisionFrequencyId');

    IF @SqlModule LIKE '%Option5CommisionFrequencyId%'
        INSERT INTO #SPDependencies VALUES (@SpName, @SchName, 'STORED_PROCEDURE', 'COLUMN_REFERENCE', 'Option5CommisionFrequencyId', NULL, NULL, 'Option5CommisionFrequencyId');

    FETCH NEXT FROM @StoredProcCursor INTO @SpName, @SchName;
END

CLOSE @StoredProcCursor;
DEALLOCATE @StoredProcCursor;

-- Report results
SELECT DISTINCT
    SchemaName,
    SprocName,
    DependencyType,
    DefinitionContains,
    COUNT(*) OVER (PARTITION BY SprocName) AS DependencyCount
FROM #SPDependencies
ORDER BY SprocName, DependencyType;

PRINT '';
PRINT 'Total Stored Procedures with Dependencies: ' + CAST((SELECT COUNT(DISTINCT SprocName) FROM #SPDependencies) AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 2: IDENTIFY FUNCTIONS WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 2: FUNCTIONS WITH DEPENDENCIES ON RENAMED TABLES/COLUMNS';
PRINT '===============================================================================';
PRINT '';

CREATE TABLE #FunctionDependencies (
    FunctionName NVARCHAR(256),
    SchemaName NVARCHAR(128),
    FunctionType NVARCHAR(60),
    DependencyType NVARCHAR(MAX),
    DefinitionContains NVARCHAR(256)
);

DECLARE @FunctionCursor CURSOR;
SET @FunctionCursor = CURSOR FOR
SELECT o.name, s.name, o.type
FROM sys.objects o
INNER JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type IN ('FN', 'IF', 'TF')  -- Scalar, Inline, and Table-valued functions
ORDER BY s.name, o.name;

DECLARE @FnName NVARCHAR(256), @SchName NVARCHAR(128), @FnType NVARCHAR(60);

OPEN @FunctionCursor;
FETCH NEXT FROM @FunctionCursor INTO @FnName, @SchName, @FnType;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @FnModule NVARCHAR(MAX);
    SELECT @FnModule = sm.definition
    FROM sys.sql_modules sm
    INNER JOIN sys.objects o ON sm.object_id = o.object_id
    WHERE o.name = @FnName AND o.schema_id = (SELECT schema_id FROM sys.schemas WHERE name = @SchName);

    -- Check for misspelled names
    IF @FnModule LIKE '%BatchInvoiceMappping%' OR
       @FnModule LIKE '%EmployeeCommisionAndBonus%' OR
       @FnModule LIKE '%UserCommisionAndBonus%' OR
       @FnModule LIKE '%LeaseLocaionSavage%' OR
       @FnModule LIKE '%BIllLineItemBillCom%' OR
       @FnModule LIKE '%PurchaseOrderInvoiceAttachement%' OR
       @FnModule LIKE '%BilingTypeId%' OR
       @FnModule LIKE '%BilingTypeName%' OR
       @FnModule LIKE '%BilingTypeBranchMapping%' OR
       @FnModule LIKE '%FieldTicketBilingType%' OR
       @FnModule LIKE '%JobTicketInvoice%' OR
       @FnModule LIKE '%Option4CommisionFrequencyId%' OR
       @FnModule LIKE '%Option5CommisionFrequencyId%'
    BEGIN
        INSERT INTO #FunctionDependencies
        SELECT @FnName, @SchName, @FnType, 'CONTAINS_REFERENCE',
               CASE
                   WHEN @FnModule LIKE '%BatchInvoiceMappping%' THEN 'BatchInvoiceMappping'
                   WHEN @FnModule LIKE '%EmployeeCommisionAndBonus%' THEN 'EmployeeCommisionAndBonus'
                   WHEN @FnModule LIKE '%UserCommisionAndBonus%' THEN 'UserCommisionAndBonus'
                   WHEN @FnModule LIKE '%LeaseLocaionSavage%' THEN 'LeaseLocaionSavage'
                   WHEN @FnModule LIKE '%BIllLineItemBillCom%' THEN 'BIllLineItemBillCom'
                   WHEN @FnModule LIKE '%PurchaseOrderInvoiceAttachement%' THEN 'PurchaseOrderInvoiceAttachement'
                   WHEN @FnModule LIKE '%BilingTypeId%' THEN 'BilingTypeId'
                   WHEN @FnModule LIKE '%BilingTypeName%' THEN 'BilingTypeName'
                   WHEN @FnModule LIKE '%BilingTypeBranchMapping%' THEN 'BilingTypeBranchMapping'
                   WHEN @FnModule LIKE '%FieldTicketBilingType%' THEN 'FieldTicketBilingType'
                   WHEN @FnModule LIKE '%JobTicketInvoice%' THEN 'JobTicketInvoice'
                   WHEN @FnModule LIKE '%Option4CommisionFrequencyId%' THEN 'Option4CommisionFrequencyId'
                   WHEN @FnModule LIKE '%Option5CommisionFrequencyId%' THEN 'Option5CommisionFrequencyId'
               END;
    END

    FETCH NEXT FROM @FunctionCursor INTO @FnName, @SchName, @FnType;
END

CLOSE @FunctionCursor;
DEALLOCATE @FunctionCursor;

SELECT DISTINCT
    SchemaName,
    FunctionName,
    FunctionType,
    DefinitionContains
FROM #FunctionDependencies
ORDER BY FunctionName;

PRINT '';
PRINT 'Total Functions with Dependencies: ' + CAST((SELECT COUNT(DISTINCT FunctionName) FROM #FunctionDependencies) AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 3: IDENTIFY VIEWS WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 3: VIEWS WITH DEPENDENCIES ON RENAMED TABLES/COLUMNS';
PRINT '===============================================================================';
PRINT '';

CREATE TABLE #ViewDependencies (
    ViewName NVARCHAR(256),
    SchemaName NVARCHAR(128),
    DependencyType NVARCHAR(MAX),
    DefinitionContains NVARCHAR(256)
);

DECLARE @ViewCursor CURSOR;
SET @ViewCursor = CURSOR FOR
SELECT o.name, s.name
FROM sys.objects o
INNER JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type = 'V'  -- Views
ORDER BY s.name, o.name;

DECLARE @ViewName NVARCHAR(256), @ViewSchName NVARCHAR(128);

OPEN @ViewCursor;
FETCH NEXT FROM @ViewCursor INTO @ViewName, @ViewSchName;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @ViewModule NVARCHAR(MAX);
    SELECT @ViewModule = sm.definition
    FROM sys.sql_modules sm
    INNER JOIN sys.objects o ON sm.object_id = o.object_id
    WHERE o.name = @ViewName AND o.schema_id = (SELECT schema_id FROM sys.schemas WHERE name = @ViewSchName);

    IF @ViewModule LIKE '%BatchInvoiceMappping%' OR
       @ViewModule LIKE '%EmployeeCommisionAndBonus%' OR
       @ViewModule LIKE '%UserCommisionAndBonus%' OR
       @ViewModule LIKE '%LeaseLocaionSavage%' OR
       @ViewModule LIKE '%BIllLineItemBillCom%' OR
       @ViewModule LIKE '%PurchaseOrderInvoiceAttachement%' OR
       @ViewModule LIKE '%BilingTypeId%' OR
       @ViewModule LIKE '%BilingTypeName%' OR
       @ViewModule LIKE '%BilingTypeBranchMapping%' OR
       @ViewModule LIKE '%FieldTicketBilingType%' OR
       @ViewModule LIKE '%JobTicketInvoice%' OR
       @ViewModule LIKE '%Option4CommisionFrequencyId%' OR
       @ViewModule LIKE '%Option5CommisionFrequencyId%'
    BEGIN
        INSERT INTO #ViewDependencies
        SELECT @ViewName, @ViewSchName, 'CONTAINS_REFERENCE',
               CASE
                   WHEN @ViewModule LIKE '%BatchInvoiceMappping%' THEN 'BatchInvoiceMappping'
                   WHEN @ViewModule LIKE '%EmployeeCommisionAndBonus%' THEN 'EmployeeCommisionAndBonus'
                   WHEN @ViewModule LIKE '%UserCommisionAndBonus%' THEN 'UserCommisionAndBonus'
                   WHEN @ViewModule LIKE '%LeaseLocaionSavage%' THEN 'LeaseLocaionSavage'
                   WHEN @ViewModule LIKE '%BIllLineItemBillCom%' THEN 'BIllLineItemBillCom'
                   WHEN @ViewModule LIKE '%PurchaseOrderInvoiceAttachement%' THEN 'PurchaseOrderInvoiceAttachement'
                   WHEN @ViewModule LIKE '%BilingTypeId%' THEN 'BilingTypeId'
                   WHEN @ViewModule LIKE '%BilingTypeName%' THEN 'BilingTypeName'
                   WHEN @ViewModule LIKE '%BilingTypeBranchMapping%' THEN 'BilingTypeBranchMapping'
                   WHEN @ViewModule LIKE '%FieldTicketBilingType%' THEN 'FieldTicketBilingType'
                   WHEN @ViewModule LIKE '%JobTicketInvoice%' THEN 'JobTicketInvoice'
                   WHEN @ViewModule LIKE '%Option4CommisionFrequencyId%' THEN 'Option4CommisionFrequencyId'
                   WHEN @ViewModule LIKE '%Option5CommisionFrequencyId%' THEN 'Option5CommisionFrequencyId'
               END;
    END

    FETCH NEXT FROM @ViewCursor INTO @ViewName, @ViewSchName;
END

CLOSE @ViewCursor;
DEALLOCATE @ViewCursor;

SELECT DISTINCT
    SchemaName,
    ViewName,
    DefinitionContains
FROM #ViewDependencies
ORDER BY ViewName;

PRINT '';
PRINT 'Total Views with Dependencies: ' + CAST((SELECT COUNT(DISTINCT ViewName) FROM #ViewDependencies) AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 4: IDENTIFY TRIGGERS WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 4: TRIGGERS WITH DEPENDENCIES ON RENAMED TABLES/COLUMNS';
PRINT '===============================================================================';
PRINT '';

CREATE TABLE #TriggerDependencies (
    TriggerName NVARCHAR(256),
    SchemaName NVARCHAR(128),
    ParentTable NVARCHAR(256),
    DependencyType NVARCHAR(MAX),
    DefinitionContains NVARCHAR(256)
);

DECLARE @TriggerCursor CURSOR;
SET @TriggerCursor = CURSOR FOR
SELECT o.name, s.name, p.name
FROM sys.objects o
INNER JOIN sys.schemas s ON o.schema_id = s.schema_id
INNER JOIN sys.objects p ON o.parent_object_id = p.object_id
WHERE o.type = 'TR'  -- Triggers
ORDER BY s.name, o.name;

DECLARE @TriggerName NVARCHAR(256), @TrigSchName NVARCHAR(128), @ParentTable NVARCHAR(256);

OPEN @TriggerCursor;
FETCH NEXT FROM @TriggerCursor INTO @TriggerName, @TrigSchName, @ParentTable;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @TrigModule NVARCHAR(MAX);
    SELECT @TrigModule = sm.definition
    FROM sys.sql_modules sm
    INNER JOIN sys.objects o ON sm.object_id = o.object_id
    WHERE o.name = @TriggerName AND o.schema_id = (SELECT schema_id FROM sys.schemas WHERE name = @TrigSchName);

    IF @TrigModule LIKE '%BatchInvoiceMappping%' OR
       @TrigModule LIKE '%EmployeeCommisionAndBonus%' OR
       @TrigModule LIKE '%UserCommisionAndBonus%' OR
       @TrigModule LIKE '%LeaseLocaionSavage%' OR
       @TrigModule LIKE '%BIllLineItemBillCom%' OR
       @TrigModule LIKE '%PurchaseOrderInvoiceAttachement%' OR
       @TrigModule LIKE '%BilingTypeId%' OR
       @TrigModule LIKE '%BilingTypeName%' OR
       @TrigModule LIKE '%BilingTypeBranchMapping%' OR
       @TrigModule LIKE '%FieldTicketBilingType%' OR
       @TrigModule LIKE '%JobTicketInvoice%' OR
       @TrigModule LIKE '%Option4CommisionFrequencyId%' OR
       @TrigModule LIKE '%Option5CommisionFrequencyId%'
    BEGIN
        INSERT INTO #TriggerDependencies
        SELECT @TriggerName, @TrigSchName, @ParentTable, 'CONTAINS_REFERENCE',
               CASE
                   WHEN @TrigModule LIKE '%BatchInvoiceMappping%' THEN 'BatchInvoiceMappping'
                   WHEN @TrigModule LIKE '%EmployeeCommisionAndBonus%' THEN 'EmployeeCommisionAndBonus'
                   WHEN @TrigModule LIKE '%UserCommisionAndBonus%' THEN 'UserCommisionAndBonus'
                   WHEN @TrigModule LIKE '%LeaseLocaionSavage%' THEN 'LeaseLocaionSavage'
                   WHEN @TrigModule LIKE '%BIllLineItemBillCom%' THEN 'BIllLineItemBillCom'
                   WHEN @TrigModule LIKE '%PurchaseOrderInvoiceAttachement%' THEN 'PurchaseOrderInvoiceAttachement'
                   WHEN @TrigModule LIKE '%BilingTypeId%' THEN 'BilingTypeId'
                   WHEN @TrigModule LIKE '%BilingTypeName%' THEN 'BilingTypeName'
                   WHEN @TrigModule LIKE '%BilingTypeBranchMapping%' THEN 'BilingTypeBranchMapping'
                   WHEN @TrigModule LIKE '%FieldTicketBilingType%' THEN 'FieldTicketBilingType'
                   WHEN @TrigModule LIKE '%JobTicketInvoice%' THEN 'JobTicketInvoice'
                   WHEN @TrigModule LIKE '%Option4CommisionFrequencyId%' THEN 'Option4CommisionFrequencyId'
                   WHEN @TrigModule LIKE '%Option5CommisionFrequencyId%' THEN 'Option5CommisionFrequencyId'
               END;
    END

    FETCH NEXT FROM @TriggerCursor INTO @TriggerName, @TrigSchName, @ParentTable;
END

CLOSE @TriggerCursor;
DEALLOCATE @TriggerCursor;

SELECT DISTINCT
    SchemaName,
    TriggerName,
    ParentTable,
    DefinitionContains
FROM #TriggerDependencies
ORDER BY TriggerName;

PRINT '';
PRINT 'Total Triggers with Dependencies: ' + CAST((SELECT COUNT(DISTINCT TriggerName) FROM #TriggerDependencies) AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 5: IDENTIFY COMPUTED COLUMNS WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 5: COMPUTED COLUMNS WITH DEPENDENCIES ON RENAMED COLUMNS';
PRINT '===============================================================================';
PRINT '';

SELECT
    t.name AS TableName,
    c.name AS ColumnName,
    cc.definition AS ComputedDefinition
FROM sys.computed_columns cc
INNER JOIN sys.columns c ON cc.object_id = c.object_id AND cc.column_id = c.column_id
INNER JOIN sys.tables t ON cc.object_id = t.object_id
WHERE cc.definition LIKE '%BilingTypeId%' OR
      cc.definition LIKE '%BilingTypeName%' OR
      cc.definition LIKE '%CommisionFrequencyId%' OR
      cc.definition LIKE '%Commision%'
ORDER BY t.name, c.name;

PRINT '';
PRINT 'Total Computed Columns with Dependencies: ' + CAST(@@ROWCOUNT AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 6: IDENTIFY CHECK CONSTRAINTS WITH DEPENDENCIES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 6: CHECK CONSTRAINTS WITH DEPENDENCIES ON RENAMED COLUMNS';
PRINT '===============================================================================';
PRINT '';

SELECT
    OBJECT_NAME(ckc.parent_object_id) AS TableName,
    ckc.name AS ConstraintName,
    ckc.definition AS CheckDefinition
FROM sys.check_constraints ckc
WHERE ckc.definition LIKE '%BilingTypeId%' OR
      ckc.definition LIKE '%BilingTypeName%' OR
      ckc.definition LIKE '%CommisionFrequencyId%' OR
      ckc.definition LIKE '%Commision%'
ORDER BY TableName, ckc.name;

PRINT '';
PRINT 'Total Check Constraints with Dependencies: ' + CAST(@@ROWCOUNT AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 7: FOREIGN KEY CONSTRAINTS ON AFFECTED TABLES
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 7: FOREIGN KEY CONSTRAINTS ON AFFECTED TABLES';
PRINT '===============================================================================';
PRINT '';

SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    c1.name AS ChildColumn,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable,
    c2.name AS ParentColumn,
    'ALTER CONSTRAINT' AS ActionRequired
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.columns c1 ON fkc.parent_object_id = c1.object_id AND fkc.parent_column_id = c1.column_id
INNER JOIN sys.columns c2 ON fkc.referenced_object_id = c2.object_id AND fkc.referenced_column_id = c2.column_id
WHERE OBJECT_NAME(fk.parent_object_id) IN (
    'BatchInvoiceMappping',
    'EmployeeCommisionAndBonus',
    'UserCommisionAndBonus',
    'LeaseLocaionSavage',
    'BIllLineItemBillCom',
    'PurchaseOrderInvoiceAttachement',
    'BilingTypeBranchMapping',
    'FieldTicketBilingType',
    'JobTicketInvoice'
) OR OBJECT_NAME(fk.referenced_object_id) IN (
    'BatchInvoiceMappping',
    'EmployeeCommisionAndBonus',
    'UserCommisionAndBonus',
    'LeaseLocaionSavage',
    'BIllLineItemBillCom',
    'PurchaseOrderInvoiceAttachement',
    'BilingTypeBranchMapping',
    'FieldTicketBilingType',
    'JobTicketInvoice'
)
ORDER BY ChildTable, ForeignKeyName;

PRINT '';
PRINT 'Total Foreign Key Constraints: ' + CAST(@@ROWCOUNT AS VARCHAR(10));
PRINT '';

-- ===================================================================
-- SECTION 8: DETAILED STORED PROCEDURE ANALYSIS
-- ===================================================================
PRINT '===============================================================================';
PRINT 'SECTION 8: DETAILED STORED PROCEDURE REFERENCE COUNT';
PRINT '===============================================================================';
PRINT '';

SELECT TOP 30
    SchemaName,
    SprocName,
    COUNT(*) AS ReferenceCount,
    STRING_AGG(DISTINCT DependencyType, ', ') AS ReferencedObjects,
    CASE
        WHEN COUNT(*) >= 5 THEN 'CRITICAL'
        WHEN COUNT(*) >= 3 THEN 'HIGH'
        WHEN COUNT(*) >= 1 THEN 'MEDIUM'
        ELSE 'LOW'
    END AS Complexity
FROM #SPDependencies
GROUP BY SchemaName, SprocName
ORDER BY ReferenceCount DESC, SprocName;

PRINT '';
PRINT '===============================================================================';
PRINT 'SUMMARY REPORT';
PRINT '===============================================================================';
PRINT '';

DECLARE @SPCount INT = (SELECT COUNT(DISTINCT SprocName) FROM #SPDependencies);
DECLARE @FnCount INT = (SELECT COUNT(DISTINCT FunctionName) FROM #FunctionDependencies);
DECLARE @ViewCount INT = (SELECT COUNT(DISTINCT ViewName) FROM #ViewDependencies);
DECLARE @TrigCount INT = (SELECT COUNT(DISTINCT TriggerName) FROM #TriggerDependencies);

PRINT 'Total Stored Procedures with Dependencies: ' + CAST(@SPCount AS VARCHAR(10));
PRINT 'Total Functions with Dependencies: ' + CAST(@FnCount AS VARCHAR(10));
PRINT 'Total Views with Dependencies: ' + CAST(@ViewCount AS VARCHAR(10));
PRINT 'Total Triggers with Dependencies: ' + CAST(@TrigCount AS VARCHAR(10));
PRINT '';
PRINT 'TOTAL DATABASE OBJECTS TO UPDATE: ' + CAST((@SPCount + @FnCount + @ViewCount + @TrigCount) AS VARCHAR(10));
PRINT '';

-- Cleanup
DROP TABLE #SPDependencies;
DROP TABLE #FunctionDependencies;
DROP TABLE #ViewDependencies;
DROP TABLE #TriggerDependencies;

GO
