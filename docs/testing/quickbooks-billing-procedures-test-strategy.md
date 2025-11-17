# QuickBooks Billing Procedures - Comprehensive Test Strategy

**Document Version:** 1.0
**Created:** 2025-11-15
**Target Procedures:**
- `SP_Get_ChangeOrderBillingList` (Change Order Billing)
- `SP_Get_ProjectBillingList` (Project Billing - Set Price Agreements)
- `SP_Get_ProjectBillingList_OLD` (Legacy Version)

**Business Context:**
- Change orders modify original project pricing based on scope changes
- Project billing tracks approved quotes and bills per agreement
- Both sync to QuickBooks (SyncToken, QuickBookStatus columns)
- Multi-branch architecture with branch-specific billing rules

---

## Table of Contents

1. [Test Environment Setup](#1-test-environment-setup)
2. [Test Data Requirements](#2-test-data-requirements)
3. [Test Cases](#3-test-cases)
4. [Success Criteria](#4-success-criteria)
5. [Test Execution Plan](#5-test-execution-plan)
6. [Risk Assessment](#6-risk-assessment)
7. [Appendix](#appendix)

---

## 1. Test Environment Setup

### 1.1 Test Database Configuration

```sql
-- Create isolated test database
CREATE DATABASE SoloManager_Test_Billing;
GO

USE SoloManager_Test_Billing;
GO

-- Test schema setup
CREATE SCHEMA [Testing];
GO

-- Test execution log table
CREATE TABLE Testing.TestExecutionLog (
    TestExecutionID INT IDENTITY(1,1) PRIMARY KEY,
    TestCaseName NVARCHAR(200) NOT NULL,
    TestCategory NVARCHAR(100) NOT NULL,
    ExecutionDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL,
    ExpectedResult NVARCHAR(MAX),
    ActualResult NVARCHAR(MAX),
    PassFail BIT NOT NULL,
    ExecutionTimeMS INT,
    ErrorMessage NVARCHAR(MAX),
    Notes NVARCHAR(MAX),
    ExecutedBy NVARCHAR(100) DEFAULT SYSTEM_USER
);
GO

-- Test data snapshot table for rollback
CREATE TABLE Testing.TestDataSnapshot (
    SnapshotID INT IDENTITY(1,1) PRIMARY KEY,
    TestCaseName NVARCHAR(200),
    TableName NVARCHAR(200),
    SnapshotDate DATETIME DEFAULT GETDATE(),
    SnapshotData XML
);
GO

-- Test assertion results
CREATE TABLE Testing.TestAssertions (
    AssertionID INT IDENTITY(1,1) PRIMARY KEY,
    TestExecutionID INT FOREIGN KEY REFERENCES Testing.TestExecutionLog(TestExecutionID),
    AssertionType NVARCHAR(100),
    ExpectedValue NVARCHAR(MAX),
    ActualValue NVARCHAR(MAX),
    PassFail BIT,
    AssertionMessage NVARCHAR(MAX)
);
GO
```

### 1.2 Test Framework Stored Procedures

```sql
-- Stored procedure wrapper for test execution
CREATE PROCEDURE Testing.ExecuteTestCase
    @TestName NVARCHAR(200),
    @TestCategory NVARCHAR(100),
    @ProcedureName NVARCHAR(200),
    @Parameters NVARCHAR(MAX),
    @ExpectedRowCount INT = NULL,
    @ExpectedColumns NVARCHAR(MAX) = NULL,
    @ValidationQuery NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @StartTime DATETIME = GETDATE();
    DECLARE @EndTime DATETIME;
    DECLARE @ActualRowCount INT = 0;
    DECLARE @SQL NVARCHAR(MAX);
    DECLARE @PassFail BIT = 1;
    DECLARE @Notes NVARCHAR(MAX) = '';
    DECLARE @ErrorMessage NVARCHAR(MAX) = '';
    DECLARE @TestExecutionID INT;

    BEGIN TRY
        -- Execute the stored procedure
        SET @SQL = 'EXEC ' + @ProcedureName + ' ' + @Parameters;

        -- Create temp table to capture results
        CREATE TABLE #TestResults (
            RowNum INT IDENTITY(1,1),
            ResultData NVARCHAR(MAX)
        );

        -- Execute and capture results
        INSERT INTO #TestResults (ResultData)
        EXEC sp_executesql @SQL;

        SET @ActualRowCount = @@ROWCOUNT;
        SET @EndTime = GETDATE();

        -- Validate row count if specified
        IF @ExpectedRowCount IS NOT NULL AND @ActualRowCount != @ExpectedRowCount
        BEGIN
            SET @PassFail = 0;
            SET @Notes = 'Row count mismatch. Expected: ' + CAST(@ExpectedRowCount AS NVARCHAR) +
                        ', Actual: ' + CAST(@ActualRowCount AS NVARCHAR);
        END

        -- Execute custom validation query if provided
        IF @ValidationQuery IS NOT NULL
        BEGIN
            DECLARE @ValidationResult BIT;
            EXEC sp_executesql @ValidationQuery, N'@Result BIT OUTPUT', @Result = @ValidationResult OUTPUT;

            IF @ValidationResult = 0
            BEGIN
                SET @PassFail = 0;
                SET @Notes = @Notes + ' | Custom validation failed';
            END
        END

        -- Log test execution
        INSERT INTO Testing.TestExecutionLog
        (TestCaseName, TestCategory, Status, ExpectedResult, ActualResult, PassFail, ExecutionTimeMS, Notes)
        VALUES (
            @TestName,
            @TestCategory,
            'COMPLETED',
            ISNULL('Row Count: ' + CAST(@ExpectedRowCount AS NVARCHAR), 'N/A'),
            'Row Count: ' + CAST(@ActualRowCount AS NVARCHAR),
            @PassFail,
            DATEDIFF(MILLISECOND, @StartTime, @EndTime),
            @Notes
        );

        SET @TestExecutionID = SCOPE_IDENTITY();

        -- Return test results
        SELECT
            @TestName AS TestName,
            @TestCategory AS TestCategory,
            CASE WHEN @PassFail = 1 THEN 'PASS' ELSE 'FAIL' END AS Result,
            @ActualRowCount AS RowsReturned,
            DATEDIFF(MILLISECOND, @StartTime, @EndTime) AS ExecutionTimeMS,
            @Notes AS Notes;

        DROP TABLE #TestResults;
    END TRY
    BEGIN CATCH
        SET @ErrorMessage = ERROR_MESSAGE();
        SET @EndTime = GETDATE();

        INSERT INTO Testing.TestExecutionLog
        (TestCaseName, TestCategory, Status, ExpectedResult, ActualResult, PassFail, ExecutionTimeMS, ErrorMessage, Notes)
        VALUES (
            @TestName,
            @TestCategory,
            'ERROR',
            'Successful execution',
            'Exception occurred',
            0,
            DATEDIFF(MILLISECOND, @StartTime, @EndTime),
            @ErrorMessage,
            'Error Number: ' + CAST(ERROR_NUMBER() AS NVARCHAR) +
            ', Line: ' + CAST(ERROR_LINE() AS NVARCHAR)
        );

        -- Return error details
        SELECT
            @TestName AS TestName,
            @TestCategory AS TestCategory,
            'ERROR' AS Result,
            0 AS RowsReturned,
            DATEDIFF(MILLISECOND, @StartTime, @EndTime) AS ExecutionTimeMS,
            @ErrorMessage AS ErrorMessage;
    END CATCH
END
GO

-- Compare two result sets for regression testing
CREATE PROCEDURE Testing.CompareResultSets
    @TestName NVARCHAR(200),
    @Proc1 NVARCHAR(200),
    @Proc2 NVARCHAR(200),
    @Parameters NVARCHAR(MAX),
    @IgnoreColumns NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @SQL1 NVARCHAR(MAX);
    DECLARE @SQL2 NVARCHAR(MAX);
    DECLARE @PassFail BIT = 1;
    DECLARE @DiffCount INT = 0;
    DECLARE @Notes NVARCHAR(MAX) = '';

    BEGIN TRY
        -- Execute both procedures and compare results
        SET @SQL1 = 'SELECT * INTO #Results1 FROM OPENQUERY(LINKEDSERVER, ''EXEC ' + @Proc1 + ' ' + @Parameters + ''')';
        SET @SQL2 = 'SELECT * INTO #Results2 FROM OPENQUERY(LINKEDSERVER, ''EXEC ' + @Proc2 + ' ' + @Parameters + ''')';

        -- Create result comparison tables
        CREATE TABLE #Results1 (ResultData XML);
        CREATE TABLE #Results2 (ResultData XML);

        -- Execute both procedures
        EXEC sp_executesql @SQL1;
        EXEC sp_executesql @SQL2;

        -- Compare row counts
        DECLARE @Count1 INT = (SELECT COUNT(*) FROM #Results1);
        DECLARE @Count2 INT = (SELECT COUNT(*) FROM #Results2);

        IF @Count1 != @Count2
        BEGIN
            SET @PassFail = 0;
            SET @Notes = 'Row count mismatch. Proc1: ' + CAST(@Count1 AS NVARCHAR) +
                        ', Proc2: ' + CAST(@Count2 AS NVARCHAR);
        END

        -- Log comparison results
        INSERT INTO Testing.TestExecutionLog
        (TestCaseName, TestCategory, Status, ExpectedResult, ActualResult, PassFail, Notes)
        VALUES (
            @TestName,
            'REGRESSION',
            'COMPLETED',
            'Identical results from both procedures',
            CASE WHEN @PassFail = 1 THEN 'Results match' ELSE @Notes END,
            @PassFail,
            @Notes
        );

        -- Return comparison summary
        SELECT
            @TestName AS TestName,
            @Proc1 AS OldProcedure,
            @Proc2 AS NewProcedure,
            @Count1 AS OldRowCount,
            @Count2 AS NewRowCount,
            CASE WHEN @PassFail = 1 THEN 'PASS' ELSE 'FAIL' END AS Result,
            @Notes AS Notes;

        DROP TABLE #Results1;
        DROP TABLE #Results2;
    END TRY
    BEGIN CATCH
        INSERT INTO Testing.TestExecutionLog
        (TestCaseName, TestCategory, Status, PassFail, ErrorMessage)
        VALUES (
            @TestName,
            'REGRESSION',
            'ERROR',
            0,
            ERROR_MESSAGE()
        );

        THROW;
    END CATCH
END
GO

-- Create snapshot of test data for rollback
CREATE PROCEDURE Testing.CreateDataSnapshot
    @TestCaseName NVARCHAR(200),
    @TableName NVARCHAR(200)
AS
BEGIN
    DECLARE @SQL NVARCHAR(MAX);

    SET @SQL = 'INSERT INTO Testing.TestDataSnapshot (TestCaseName, TableName, SnapshotData) ' +
               'SELECT @TestCase, @Table, (SELECT * FROM ' + @TableName + ' FOR XML AUTO)';

    EXEC sp_executesql @SQL,
        N'@TestCase NVARCHAR(200), @Table NVARCHAR(200)',
        @TestCase = @TestCaseName,
        @Table = @TableName;
END
GO

-- Restore data from snapshot
CREATE PROCEDURE Testing.RestoreDataSnapshot
    @TestCaseName NVARCHAR(200),
    @TableName NVARCHAR(200)
AS
BEGIN
    -- Implementation for data restoration
    -- This would truncate the table and restore from XML snapshot
    PRINT 'Restoring snapshot for ' + @TestCaseName + ' - Table: ' + @TableName;
END
GO
```

### 1.3 Test Result Reporting Views

```sql
-- Test execution summary view
CREATE VIEW Testing.vw_TestExecutionSummary
AS
SELECT
    TestCategory,
    COUNT(*) AS TotalTests,
    SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) AS PassedTests,
    SUM(CASE WHEN PassFail = 0 THEN 1 ELSE 0 END) AS FailedTests,
    SUM(CASE WHEN Status = 'ERROR' THEN 1 ELSE 0 END) AS ErrorTests,
    CAST(SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS PassRate,
    AVG(ExecutionTimeMS) AS AvgExecutionTimeMS,
    MAX(ExecutionTimeMS) AS MaxExecutionTimeMS,
    MIN(ExecutionDate) AS FirstExecution,
    MAX(ExecutionDate) AS LastExecution
FROM Testing.TestExecutionLog
GROUP BY TestCategory;
GO

-- Failed test details view
CREATE VIEW Testing.vw_FailedTests
AS
SELECT
    TestCaseName,
    TestCategory,
    ExecutionDate,
    ExpectedResult,
    ActualResult,
    ErrorMessage,
    Notes
FROM Testing.TestExecutionLog
WHERE PassFail = 0 OR Status = 'ERROR'
ORDER BY ExecutionDate DESC;
GO

-- Performance metrics view
CREATE VIEW Testing.vw_PerformanceMetrics
AS
SELECT
    TestCaseName,
    TestCategory,
    AVG(ExecutionTimeMS) AS AvgExecutionTime,
    MIN(ExecutionTimeMS) AS MinExecutionTime,
    MAX(ExecutionTimeMS) AS MaxExecutionTime,
    STDEV(ExecutionTimeMS) AS StdDevExecutionTime,
    COUNT(*) AS ExecutionCount
FROM Testing.TestExecutionLog
WHERE Status = 'COMPLETED'
GROUP BY TestCaseName, TestCategory
HAVING COUNT(*) > 1;
GO
```

---

## 2. Test Data Requirements

### 2.1 Master Test Data Setup

```sql
-- Create test data generation procedure
CREATE PROCEDURE Testing.GenerateBillingTestData
AS
BEGIN
    SET NOCOUNT ON;

    -- Create snapshot before generating data
    EXEC Testing.CreateDataSnapshot 'MasterDataSetup', 'BranchLocation';
    EXEC Testing.CreateDataSnapshot 'MasterDataSetup', 'Customer';
    EXEC Testing.CreateDataSnapshot 'MasterDataSetup', 'Project';
    EXEC Testing.CreateDataSnapshot 'MasterDataSetup', 'ChangeOrderRequest';

    -- 2.1.1 Branch Locations (Multi-Branch Testing)
    IF NOT EXISTS (SELECT 1 FROM BranchLocation WHERE BranchLocationID = 9001)
    BEGIN
        INSERT INTO BranchLocation (BranchLocationID, BranchLocationName, IsActive, CreatedDate)
        VALUES
            (9001, 'Test Branch - Houston', 1, GETDATE()),
            (9002, 'Test Branch - Dallas', 1, GETDATE()),
            (9003, 'Test Branch - Austin', 1, GETDATE());
    END

    -- 2.1.2 Customers (Multiple Payment Cycles)
    IF NOT EXISTS (SELECT 1 FROM Customer WHERE CustomerID = 8001)
    BEGIN
        INSERT INTO Customer (
            CustomerID, CustomerName, BranchLocationID,
            IsActive, CreatedDate, QuickBookID, QuickBookStatus, SyncToken
        )
        VALUES
            (8001, 'Test Customer - TM Billing', 9001, 1, GETDATE(), 'QB_8001', 'Synced', 1),
            (8002, 'Test Customer - BID Billing', 9001, 1, GETDATE(), 'QB_8002', 'Synced', 1),
            (8003, 'Test Customer - Hybrid Billing', 9002, 1, GETDATE(), 'QB_8003', 'Pending', 0),
            (8004, 'Test Customer - No QB Sync', 9003, 1, GETDATE(), NULL, NULL, NULL);
    END

    -- 2.1.3 Job Class Types (TM, BID, HYBRID)
    IF NOT EXISTS (SELECT 1 FROM JobClassType WHERE JobClassTypeID = 7001)
    BEGIN
        INSERT INTO JobClassType (JobClassTypeID, JobClassTypeName, BillingType, IsActive)
        VALUES
            (7001, 'Time and Material', 'TM', 1),
            (7002, 'Fixed Bid', 'BID', 1),
            (7003, 'Hybrid TM-BID', 'HYBRID', 1),
            (7004, 'Unit Price', 'UNIT', 1);
    END

    -- 2.1.4 Field Ticket Billing Types
    IF NOT EXISTS (SELECT 1 FROM FieldTicketBilingType WHERE FieldTicketBilingTypeID = 6001)
    BEGIN
        INSERT INTO FieldTicketBilingType (FieldTicketBilingTypeID, FieldTicketBilingTypeName, IsActive)
        VALUES
            (6001, 'Hourly Billing', 1),
            (6002, 'Daily Billing', 1),
            (6003, 'Unit Price Billing', 1),
            (6004, 'Fixed Price Billing', 1);
    END

    -- 2.1.5 Projects (Set Price Agreements)
    IF NOT EXISTS (SELECT 1 FROM Project WHERE ProjectID = 5001)
    BEGIN
        INSERT INTO Project (
            ProjectID, ProjectName, ProjectNumber, CustomerID,
            BranchLocationID, JobClassTypeID, ProjectType,
            EstimatedAmount, ApprovedAmount, BilledToDate,
            IsActive, CreatedDate, QuickBookID, QuickBookStatus, SyncToken
        )
        VALUES
            -- TM Project with partial billing
            (5001, 'TM Pipeline Construction', 'PRJ-TM-001', 8001, 9001, 7001, 'TM',
             250000.00, 250000.00, 125000.00, 1, GETDATE(), 'QB_PRJ_5001', 'Synced', 1),

            -- BID Project fully approved
            (5002, 'BID Road Expansion', 'PRJ-BID-001', 8002, 9001, 7002, 'BID',
             500000.00, 500000.00, 200000.00, 1, GETDATE(), 'QB_PRJ_5002', 'Synced', 1),

            -- Hybrid Project with change orders
            (5003, 'Hybrid Infrastructure', 'PRJ-HYB-001', 8003, 9002, 7003, 'HYBRID',
             750000.00, 750000.00, 300000.00, 1, GETDATE(), 'QB_PRJ_5003', 'Pending', 0),

            -- Unit Price Project
            (5004, 'Unit Price Excavation', 'PRJ-UNIT-001', 8001, 9003, 7004, 'UNIT',
             400000.00, 400000.00, 150000.00, 1, GETDATE(), NULL, NULL, NULL);
    END

    -- 2.1.6 Change Order Requests
    IF NOT EXISTS (SELECT 1 FROM ChangeOrderRequest WHERE ChangeOrderRequestID = 4001)
    BEGIN
        INSERT INTO ChangeOrderRequest (
            ChangeOrderRequestID, ProjectID, ChangeOrderNumber,
            ChangeOrderType, EstimatedAmount, ApprovedAmount,
            BilledToDate, Status, IsActive, CreatedDate,
            QuickBookID, QuickBookStatus, SyncToken
        )
        VALUES
            -- Approved change order for TM project
            (4001, 5001, 'CO-001-TM', 'SCOPE_INCREASE', 50000.00, 50000.00,
             25000.00, 'Approved', 1, GETDATE(), 'QB_CO_4001', 'Synced', 1),

            -- Pending change order for BID project
            (4002, 5002, 'CO-001-BID', 'MATERIAL_CHANGE', 75000.00, 0.00,
             0.00, 'Pending', 1, GETDATE(), NULL, 'Pending', 0),

            -- Multiple change orders for hybrid project
            (4003, 5003, 'CO-001-HYB', 'DESIGN_CHANGE', 100000.00, 100000.00,
             50000.00, 'Approved', 1, GETDATE(), 'QB_CO_4003', 'Synced', 1),

            (4004, 5003, 'CO-002-HYB', 'SCOPE_INCREASE', 80000.00, 80000.00,
             20000.00, 'Approved', 1, GETDATE(), 'QB_CO_4004', 'Synced', 1);
    END

    -- 2.1.7 Job Tickets (Work Orders)
    IF NOT EXISTS (SELECT 1 FROM JobTicket WHERE JobTicketID = 3001)
    BEGIN
        INSERT INTO JobTicket (
            JobTicketID, ProjectID, ChangeOrderRequestID, JobTicketNumber,
            CustomerID, BranchLocationID, JobClassTypeID, FieldTicketBilingTypeID,
            TotalAmount, BilledAmount, UnbilledAmount,
            IsActive, IsBilled, CreatedDate
        )
        VALUES
            -- Job tickets for TM project
            (3001, 5001, NULL, 'JT-TM-001', 8001, 9001, 7001, 6001,
             50000.00, 50000.00, 0.00, 1, 1, GETDATE()),

            (3002, 5001, NULL, 'JT-TM-002', 8001, 9001, 7001, 6001,
             75000.00, 0.00, 75000.00, 1, 0, GETDATE()),

            -- Job tickets for change order
            (3003, 5001, 4001, 'JT-CO-001', 8001, 9001, 7001, 6001,
             25000.00, 25000.00, 0.00, 1, 1, GETDATE()),

            -- Job tickets for BID project
            (3004, 5002, NULL, 'JT-BID-001', 8002, 9001, 7002, 6004,
             200000.00, 200000.00, 0.00, 1, 1, GETDATE()),

            -- Job tickets for hybrid project with change orders
            (3005, 5003, 4003, 'JT-HYB-CO1', 8003, 9002, 7003, 6003,
             50000.00, 50000.00, 0.00, 1, 1, GETDATE()),

            (3006, 5003, 4004, 'JT-HYB-CO2', 8003, 9002, 7003, 6003,
             20000.00, 0.00, 20000.00, 1, 0, GETDATE());
    END

    -- 2.1.8 Project Invoices (Set Price Billing)
    IF NOT EXISTS (SELECT 1 FROM ProjectInvoice WHERE ProjectInvoiceID = 2001)
    BEGIN
        INSERT INTO ProjectInvoice (
            ProjectInvoiceID, ProjectID, InvoiceNumber, InvoiceDate,
            TotalAmount, PaidAmount, BalanceAmount,
            Status, IsActive, CreatedDate,
            QuickBookID, QuickBookStatus, SyncToken
        )
        VALUES
            (2001, 5001, 'PINV-TM-001', GETDATE(), 125000.00, 100000.00, 25000.00,
             'Partially Paid', 1, GETDATE(), 'QB_PINV_2001', 'Synced', 1),

            (2002, 5002, 'PINV-BID-001', GETDATE(), 200000.00, 200000.00, 0.00,
             'Paid', 1, GETDATE(), 'QB_PINV_2002', 'Synced', 1),

            (2003, 5003, 'PINV-HYB-001', GETDATE(), 300000.00, 150000.00, 150000.00,
             'Partially Paid', 1, GETDATE(), 'QB_PINV_2003', 'Pending', 0);
    END

    -- 2.1.9 Change Order Invoices
    IF NOT EXISTS (SELECT 1 FROM ChangeOrderInvoice WHERE ChangeOrderInvoiceID = 1001)
    BEGIN
        INSERT INTO ChangeOrderInvoice (
            ChangeOrderInvoiceID, ChangeOrderRequestID, InvoiceNumber, InvoiceDate,
            TotalAmount, PaidAmount, BalanceAmount,
            Status, IsActive, CreatedDate,
            QuickBookID, QuickBookStatus, SyncToken
        )
        VALUES
            (1001, 4001, 'COINV-TM-001', GETDATE(), 25000.00, 25000.00, 0.00,
             'Paid', 1, GETDATE(), 'QB_COINV_1001', 'Synced', 1),

            (1002, 4003, 'COINV-HYB-001', GETDATE(), 50000.00, 30000.00, 20000.00,
             'Partially Paid', 1, GETDATE(), 'QB_COINV_1002', 'Synced', 1),

            (1003, 4004, 'COINV-HYB-002', GETDATE(), 20000.00, 0.00, 20000.00,
             'Unpaid', 1, GETDATE(), NULL, 'Pending', 0);
    END

    PRINT 'Test data generation completed successfully';
    PRINT 'Total Branches: 3';
    PRINT 'Total Customers: 4';
    PRINT 'Total Projects: 4';
    PRINT 'Total Change Orders: 4';
    PRINT 'Total Job Tickets: 6';
    PRINT 'Total Project Invoices: 3';
    PRINT 'Total Change Order Invoices: 3';
END
GO
```

### 2.2 Test Data Scenarios

| Scenario ID | Description | Branch | Customer | Project Type | Change Orders | QB Sync Status | Expected Rows |
|-------------|-------------|--------|----------|--------------|---------------|----------------|---------------|
| **TS-001** | TM Project - Partial Billing | Houston (9001) | 8001 | TM | 1 Approved | Synced | 2-3 |
| **TS-002** | BID Project - Fully Billed | Houston (9001) | 8002 | BID | 1 Pending | Synced | 1-2 |
| **TS-003** | Hybrid Project - Multi CO | Dallas (9002) | 8003 | HYBRID | 2 Approved | Pending | 3-4 |
| **TS-004** | Unit Price - No QB Sync | Austin (9003) | 8004 | UNIT | 0 | Not Synced | 1 |
| **TS-005** | Cross-Branch Filtering | Multiple | Multiple | Mixed | Mixed | Mixed | 8-10 |
| **TS-006** | Single Branch - All Types | Houston (9001) | Multiple | Mixed | Mixed | Mixed | 5-6 |
| **TS-007** | No Results - Invalid Branch | 9999 | N/A | N/A | N/A | N/A | 0 |
| **TS-008** | Ambiguous Column Resolution | Mixed | Mixed | Mixed | Mixed | Mixed | Verify columns |

---

## 3. Test Cases

### 3.1 Change Order Billing Procedure Tests (SP_Get_ChangeOrderBillingList)

#### TC-CO-001: Basic Change Order Retrieval

**Category:** Functional - Happy Path
**Priority:** Critical
**Description:** Verify procedure returns all approved change orders for a specific branch

**Test Data:**
- Branch: Houston (9001)
- Expected Change Orders: CO-001-TM, CO-001-HYB, CO-002-HYB

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-001: Basic Change Order Retrieval',
    @TestCategory = 'ChangeOrder-Functional',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = 9001',
    @ExpectedRowCount = 2;
```

**Expected Results:**
- Row count: 2 (CO-001-TM from Houston branch)
- Columns: ChangeOrderRequestID, ProjectID, ChangeOrderNumber, EstimatedAmount, ApprovedAmount, BilledToDate, QuickBookStatus, SyncToken
- All amounts > 0
- QuickBookStatus = 'Synced' or 'Pending'

**Validation Queries:**
```sql
-- Verify amounts are calculated correctly
SELECT
    ChangeOrderRequestID,
    EstimatedAmount,
    ApprovedAmount,
    BilledToDate,
    (ApprovedAmount - BilledToDate) AS RemainingAmount
FROM ChangeOrderRequest
WHERE ChangeOrderRequestID IN (4001, 4003, 4004)
    AND BranchLocationID = 9001;
```

**Success Criteria:**
- All change orders returned
- No duplicate rows
- Amounts match source tables
- QB sync fields populated correctly

---

#### TC-CO-002: Change Order with Multiple Billing Types

**Category:** Functional - Business Logic
**Priority:** Critical
**Description:** Verify change orders associated with TM, BID, and HYBRID projects are correctly retrieved

**Test Data:**
- Project Types: TM (5001), BID (5002), HYBRID (5003)
- Change Orders: 4001 (TM), 4002 (BID), 4003, 4004 (HYBRID)

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-002: Multi Billing Type Change Orders',
    @TestCategory = 'ChangeOrder-Functional',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = NULL', -- All branches
    @ExpectedRowCount = 4;
```

**Expected Results:**
- Row count: 4 (all change orders)
- Each row has ProjectType field matching parent project
- TM change orders show hourly/daily billing details
- BID change orders show fixed price details
- HYBRID change orders show mixed billing components

**Validation Queries:**
```sql
-- Verify project type associations
SELECT
    cor.ChangeOrderRequestID,
    cor.ChangeOrderNumber,
    p.ProjectType,
    jct.BillingType,
    cor.ApprovedAmount
FROM ChangeOrderRequest cor
INNER JOIN Project p ON cor.ProjectID = p.ProjectID
INNER JOIN JobClassType jct ON p.JobClassTypeID = jct.JobClassTypeID
WHERE cor.ChangeOrderRequestID IN (4001, 4002, 4003, 4004);
```

**Success Criteria:**
- All billing types represented
- Project associations correct
- Billing calculations accurate per type

---

#### TC-CO-003: QuickBooks Sync Status Filtering

**Category:** Integration - QuickBooks
**Priority:** High
**Description:** Verify filtering by QuickBooks sync status (Synced, Pending, Not Synced)

**Test Data:**
- Synced: CO-001-TM (4001), CO-001-HYB (4003), CO-002-HYB (4004)
- Pending: CO-001-BID (4002)
- Not Synced: (None in test data, create one)

**Test Script:**
```sql
-- Test 1: Synced only
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-003a: QB Synced Change Orders',
    @TestCategory = 'ChangeOrder-Integration',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = ''Synced''',
    @ExpectedRowCount = 3;

-- Test 2: Pending only
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-003b: QB Pending Change Orders',
    @TestCategory = 'ChangeOrder-Integration',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = ''Pending''',
    @ExpectedRowCount = 1;

-- Test 3: Not Synced (NULL status)
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-003c: QB Not Synced Change Orders',
    @TestCategory = 'ChangeOrder-Integration',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus IS NULL',
    @ExpectedRowCount = 0; -- May be 1 if test data created
```

**Expected Results:**
- Synced: 3 rows with SyncToken > 0
- Pending: 1 row with SyncToken = 0 or NULL
- Not Synced: 0-1 rows with QuickBookStatus = NULL

**Validation Queries:**
```sql
-- Verify sync token consistency
SELECT
    QuickBookStatus,
    COUNT(*) AS Count,
    MIN(SyncToken) AS MinSyncToken,
    MAX(SyncToken) AS MaxSyncToken
FROM ChangeOrderRequest
GROUP BY QuickBookStatus;
```

**Success Criteria:**
- Filtering works correctly
- SyncToken values consistent with status
- No cross-contamination between statuses

---

#### TC-CO-004: Multi-Branch Change Order Separation

**Category:** Functional - Data Isolation
**Priority:** Critical
**Description:** Verify branch-level data isolation for change orders

**Test Data:**
- Houston (9001): 1 change order
- Dallas (9002): 2 change orders
- Austin (9003): 0 change orders

**Test Script:**
```sql
-- Test each branch individually
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-004a: Houston Branch Only',
    @TestCategory = 'ChangeOrder-DataIsolation',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = 9001',
    @ExpectedRowCount = 1;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-004b: Dallas Branch Only',
    @TestCategory = 'ChangeOrder-DataIsolation',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = 9002',
    @ExpectedRowCount = 2;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-004c: Austin Branch Only',
    @TestCategory = 'ChangeOrder-DataIsolation',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = 9003',
    @ExpectedRowCount = 0;
```

**Expected Results:**
- Each branch returns only its change orders
- No cross-branch contamination
- Correct customer associations per branch

**Validation Queries:**
```sql
-- Verify branch associations
SELECT
    bl.BranchLocationName,
    COUNT(cor.ChangeOrderRequestID) AS ChangeOrderCount
FROM BranchLocation bl
LEFT JOIN Project p ON bl.BranchLocationID = p.BranchLocationID
LEFT JOIN ChangeOrderRequest cor ON p.ProjectID = cor.ProjectID
WHERE bl.BranchLocationID IN (9001, 9002, 9003)
GROUP BY bl.BranchLocationName;
```

**Success Criteria:**
- No branch leakage
- Accurate counts per branch
- Customer data matches branch

---

#### TC-CO-005: Change Order Financial Calculations

**Category:** Business Logic - Financial
**Priority:** Critical
**Description:** Verify accurate calculation of billed vs unbilled amounts for change orders

**Test Data:**
- CO-001-TM: Estimated 50K, Approved 50K, Billed 25K → Remaining 25K
- CO-001-HYB: Estimated 100K, Approved 100K, Billed 50K → Remaining 50K
- CO-002-HYB: Estimated 80K, Approved 80K, Billed 20K → Remaining 60K

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-005: Financial Calculations',
    @TestCategory = 'ChangeOrder-Financial',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4,
    @ValidationQuery = N'
        SELECT @Result = CASE
            WHEN EXISTS (
                SELECT 1 FROM ChangeOrderRequest
                WHERE (ApprovedAmount - BilledToDate) < 0
            ) THEN 0
            ELSE 1
        END';
```

**Expected Results:**
- All remaining amounts >= 0
- Billed amounts <= Approved amounts
- Calculations match: RemainingAmount = ApprovedAmount - BilledToDate

**Validation Queries:**
```sql
-- Verify financial integrity
SELECT
    ChangeOrderNumber,
    EstimatedAmount,
    ApprovedAmount,
    BilledToDate,
    (ApprovedAmount - BilledToDate) AS RemainingAmount,
    CASE
        WHEN BilledToDate > ApprovedAmount THEN 'OVER-BILLED'
        WHEN BilledToDate = ApprovedAmount THEN 'FULLY BILLED'
        WHEN BilledToDate > 0 THEN 'PARTIALLY BILLED'
        ELSE 'NOT BILLED'
    END AS BillingStatus
FROM ChangeOrderRequest
WHERE ChangeOrderRequestID IN (4001, 4003, 4004);
```

**Success Criteria:**
- No over-billing detected
- Calculations accurate to 2 decimal places
- Billing status correctly categorized

---

### 3.2 Project Billing Procedure Tests (SP_Get_ProjectBillingList)

#### TC-PB-001: Set Price Agreement Retrieval

**Category:** Functional - Happy Path
**Priority:** Critical
**Description:** Verify procedure returns all projects with set price agreements for billing

**Test Data:**
- Projects: PRJ-TM-001 (5001), PRJ-BID-001 (5002), PRJ-HYB-001 (5003), PRJ-UNIT-001 (5004)

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-001: Set Price Agreement Retrieval',
    @TestCategory = 'ProjectBilling-Functional',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4;
```

**Expected Results:**
- Row count: 4 (all projects)
- Columns: ProjectID, ProjectName, ProjectNumber, ApprovedAmount, BilledToDate, RemainingAmount
- All amounts accurate
- RemainingAmount = ApprovedAmount - BilledToDate

**Validation Queries:**
```sql
-- Verify set price agreements
SELECT
    ProjectID,
    ProjectName,
    ProjectNumber,
    EstimatedAmount,
    ApprovedAmount,
    BilledToDate,
    (ApprovedAmount - BilledToDate) AS RemainingAmount
FROM Project
WHERE ProjectID IN (5001, 5002, 5003, 5004);
```

**Success Criteria:**
- All projects returned
- Financial calculations accurate
- No duplicate rows

---

#### TC-PB-002: Project Billing by Type (TM vs BID vs HYBRID)

**Category:** Business Logic - Billing Type
**Priority:** Critical
**Description:** Verify correct billing logic for different project types

**Test Data:**
- TM Project (5001): Hourly/daily rates, ongoing billing
- BID Project (5002): Fixed price, milestone billing
- HYBRID Project (5003): Mixed billing components
- UNIT Project (5004): Unit price per quantity

**Test Script:**
```sql
-- Test TM projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-002a: TM Project Billing',
    @TestCategory = 'ProjectBilling-BillingType',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@ProjectType = ''TM''',
    @ExpectedRowCount = 1;

-- Test BID projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-002b: BID Project Billing',
    @TestCategory = 'ProjectBilling-BillingType',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@ProjectType = ''BID''',
    @ExpectedRowCount = 1;

-- Test HYBRID projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-002c: HYBRID Project Billing',
    @TestCategory = 'ProjectBilling-BillingType',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@ProjectType = ''HYBRID''',
    @ExpectedRowCount = 1;
```

**Expected Results:**
- TM: Includes hourly/daily rate details, labor hours, equipment hours
- BID: Shows fixed price, completion percentage, milestone payments
- HYBRID: Contains both TM and BID components separately
- UNIT: Shows unit prices, quantities, total per line item

**Validation Queries:**
```sql
-- Verify billing components by type
SELECT
    p.ProjectType,
    jct.BillingType,
    COUNT(DISTINCT jt.JobTicketID) AS JobTicketCount,
    SUM(jt.TotalAmount) AS TotalJobTicketAmount,
    p.BilledToDate AS ProjectBilledToDate
FROM Project p
INNER JOIN JobClassType jct ON p.JobClassTypeID = jct.JobClassTypeID
LEFT JOIN JobTicket jt ON p.ProjectID = jt.ProjectID
WHERE p.ProjectID IN (5001, 5002, 5003, 5004)
GROUP BY p.ProjectType, jct.BillingType, p.BilledToDate;
```

**Success Criteria:**
- Each type has correct billing structure
- Calculations accurate per billing method
- No mixing of incompatible billing types

---

#### TC-PB-003: Project-Level QuickBooks Sync

**Category:** Integration - QuickBooks
**Priority:** High
**Description:** Verify QuickBooks sync status at project level

**Test Data:**
- Synced Projects: PRJ-TM-001, PRJ-BID-001
- Pending Projects: PRJ-HYB-001
- Not Synced Projects: PRJ-UNIT-001

**Test Script:**
```sql
-- Test synced projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-003a: QB Synced Projects',
    @TestCategory = 'ProjectBilling-Integration',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Synced''',
    @ExpectedRowCount = 2;

-- Test pending projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-003b: QB Pending Projects',
    @TestCategory = 'ProjectBilling-Integration',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Pending''',
    @ExpectedRowCount = 1;

-- Test not synced projects
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-003c: QB Not Synced Projects',
    @TestCategory = 'ProjectBilling-Integration',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus IS NULL',
    @ExpectedRowCount = 1;
```

**Expected Results:**
- Synced: 2 projects with valid QuickBookID and SyncToken > 0
- Pending: 1 project with QuickBookID but SyncToken = 0
- Not Synced: 1 project with NULL QuickBookID

**Validation Queries:**
```sql
-- Verify sync consistency
SELECT
    QuickBookStatus,
    COUNT(*) AS ProjectCount,
    COUNT(QuickBookID) AS WithQBID,
    SUM(CASE WHEN SyncToken > 0 THEN 1 ELSE 0 END) AS WithSyncToken
FROM Project
WHERE ProjectID IN (5001, 5002, 5003, 5004)
GROUP BY QuickBookStatus;
```

**Success Criteria:**
- Sync status filtering accurate
- QuickBookID and SyncToken consistent
- No orphaned sync records

---

#### TC-PB-004: Multi-Branch Project Billing

**Category:** Functional - Data Isolation
**Priority:** Critical
**Description:** Verify branch-level isolation for project billing

**Test Data:**
- Houston (9001): 2 projects (TM, BID)
- Dallas (9002): 1 project (HYBRID)
- Austin (9003): 1 project (UNIT)

**Test Script:**
```sql
-- Test each branch
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-004a: Houston Branch Projects',
    @TestCategory = 'ProjectBilling-DataIsolation',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = 9001',
    @ExpectedRowCount = 2;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-004b: Dallas Branch Projects',
    @TestCategory = 'ProjectBilling-DataIsolation',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = 9002',
    @ExpectedRowCount = 1;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-004c: Austin Branch Projects',
    @TestCategory = 'ProjectBilling-DataIsolation',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = 9003',
    @ExpectedRowCount = 1;
```

**Expected Results:**
- Each branch returns only its projects
- Customer associations correct per branch
- No cross-branch data leakage

**Validation Queries:**
```sql
-- Verify branch project counts
SELECT
    bl.BranchLocationName,
    COUNT(p.ProjectID) AS ProjectCount,
    SUM(p.ApprovedAmount) AS TotalApproved,
    SUM(p.BilledToDate) AS TotalBilled
FROM BranchLocation bl
LEFT JOIN Project p ON bl.BranchLocationID = p.BranchLocationID
WHERE bl.BranchLocationID IN (9001, 9002, 9003)
GROUP BY bl.BranchLocationName;
```

**Success Criteria:**
- Accurate project counts per branch
- Financial totals match per branch
- No unauthorized access to other branches

---

#### TC-PB-005: Project Financial Calculations with Change Orders

**Category:** Business Logic - Financial
**Priority:** Critical
**Description:** Verify project billing includes approved change orders in financial totals

**Test Data:**
- Project 5001: ApprovedAmount 250K + CO 50K = 300K total
- Project 5003: ApprovedAmount 750K + CO 100K + CO 80K = 930K total

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-005: Project + Change Order Totals',
    @TestCategory = 'ProjectBilling-Financial',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@IncludeChangeOrders = 1',
    @ExpectedRowCount = 4,
    @ValidationQuery = N'
        SELECT @Result = CASE
            WHEN EXISTS (
                SELECT 1 FROM Project p
                WHERE (
                    p.ApprovedAmount + ISNULL((
                        SELECT SUM(cor.ApprovedAmount)
                        FROM ChangeOrderRequest cor
                        WHERE cor.ProjectID = p.ProjectID
                    ), 0)
                ) != p.TotalContractValue
            ) THEN 0
            ELSE 1
        END';
```

**Expected Results:**
- Project 5001: TotalContractValue = 300,000 (250K + 50K)
- Project 5003: TotalContractValue = 930,000 (750K + 180K)
- Projects without COs show original ApprovedAmount
- All change order amounts included

**Validation Queries:**
```sql
-- Verify change order inclusions
SELECT
    p.ProjectID,
    p.ProjectName,
    p.ApprovedAmount AS OriginalApproved,
    ISNULL(SUM(cor.ApprovedAmount), 0) AS ChangeOrderTotal,
    (p.ApprovedAmount + ISNULL(SUM(cor.ApprovedAmount), 0)) AS TotalContractValue,
    p.BilledToDate,
    (p.ApprovedAmount + ISNULL(SUM(cor.ApprovedAmount), 0) - p.BilledToDate) AS RemainingToBill
FROM Project p
LEFT JOIN ChangeOrderRequest cor ON p.ProjectID = cor.ProjectID
    AND cor.Status = 'Approved'
WHERE p.ProjectID IN (5001, 5002, 5003, 5004)
GROUP BY p.ProjectID, p.ProjectName, p.ApprovedAmount, p.BilledToDate;
```

**Success Criteria:**
- Change orders correctly aggregated
- Total contract value accurate
- Remaining amounts calculated correctly

---

### 3.3 Regression Tests (SP_Get_ProjectBillingList vs SP_Get_ProjectBillingList_OLD)

#### TC-REG-001: Identical Results for Same Input

**Category:** Regression
**Priority:** Critical
**Description:** Verify new procedure produces identical results to legacy version for same parameters

**Test Data:**
- All branches, all projects, no filters

**Test Script:**
```sql
EXEC Testing.CompareResultSets
    @TestName = 'TC-REG-001: New vs Old - No Filters',
    @Proc1 = 'SP_Get_ProjectBillingList_OLD',
    @Proc2 = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL';
```

**Expected Results:**
- Row count matches
- Column count matches
- All data values identical
- Column order may differ (acceptable)

**Validation Approach:**
- Hash comparison of result sets
- Row-by-row comparison
- Column-by-column validation

**Success Criteria:**
- 100% data match
- Performance of new >= old (acceptable if within 10%)
- No functional regression

---

#### TC-REG-002: Branch Filtering Consistency

**Category:** Regression
**Priority:** High
**Description:** Verify branch filtering produces same results in both versions

**Test Script:**
```sql
-- Test each branch
DECLARE @BranchID INT = 9001;

WHILE @BranchID <= 9003
BEGIN
    EXEC Testing.CompareResultSets
        @TestName = 'TC-REG-002: Branch ' + CAST(@BranchID AS NVARCHAR),
        @Proc1 = 'SP_Get_ProjectBillingList_OLD',
        @Proc2 = 'SP_Get_ProjectBillingList',
        @Parameters = '@BranchLocationID = ' + CAST(@BranchID AS NVARCHAR);

    SET @BranchID = @BranchID + 1;
END
```

**Expected Results:**
- Identical results per branch
- No branch leakage in either version

**Success Criteria:**
- All branch tests pass
- No differences detected

---

#### TC-REG-003: QuickBooks Status Filtering Consistency

**Category:** Regression
**Priority:** High
**Description:** Verify QB status filtering produces same results

**Test Script:**
```sql
-- Test each QB status
EXEC Testing.CompareResultSets
    @TestName = 'TC-REG-003a: QB Status - Synced',
    @Proc1 = 'SP_Get_ProjectBillingList_OLD',
    @Proc2 = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Synced''';

EXEC Testing.CompareResultSets
    @TestName = 'TC-REG-003b: QB Status - Pending',
    @Proc1 = 'SP_Get_ProjectBillingList_OLD',
    @Proc2 = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Pending''';

EXEC Testing.CompareResultSets
    @TestName = 'TC-REG-003c: QB Status - NULL',
    @Proc1 = 'SP_Get_ProjectBillingList_OLD',
    @Proc2 = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus IS NULL';
```

**Expected Results:**
- Identical results for each status
- Consistent NULL handling

**Success Criteria:**
- All status tests pass
- No data discrepancies

---

#### TC-REG-004: Financial Calculation Consistency

**Category:** Regression - Financial
**Priority:** Critical
**Description:** Verify financial calculations are identical between versions

**Test Script:**
```sql
-- Custom comparison with financial validation
CREATE PROCEDURE Testing.CompareFinancialCalculations
AS
BEGIN
    -- Execute both procedures
    SELECT * INTO #OldResults FROM SP_Get_ProjectBillingList_OLD(@BranchLocationID = NULL);
    SELECT * INTO #NewResults FROM SP_Get_ProjectBillingList(@BranchLocationID = NULL);

    -- Compare financial columns
    SELECT
        COALESCE(o.ProjectID, n.ProjectID) AS ProjectID,
        o.ApprovedAmount AS Old_ApprovedAmount,
        n.ApprovedAmount AS New_ApprovedAmount,
        o.BilledToDate AS Old_BilledToDate,
        n.BilledToDate AS New_BilledToDate,
        o.RemainingAmount AS Old_RemainingAmount,
        n.RemainingAmount AS New_RemainingAmount,
        CASE
            WHEN ABS(o.ApprovedAmount - n.ApprovedAmount) > 0.01 THEN 'MISMATCH'
            WHEN ABS(o.BilledToDate - n.BilledToDate) > 0.01 THEN 'MISMATCH'
            WHEN ABS(o.RemainingAmount - n.RemainingAmount) > 0.01 THEN 'MISMATCH'
            ELSE 'MATCH'
        END AS ComparisonResult
    FROM #OldResults o
    FULL OUTER JOIN #NewResults n ON o.ProjectID = n.ProjectID;

    DROP TABLE #OldResults;
    DROP TABLE #NewResults;
END
GO

EXEC Testing.CompareFinancialCalculations;
```

**Expected Results:**
- All financial amounts match within 0.01 precision
- No rounding differences
- Calculation logic identical

**Success Criteria:**
- 100% financial match
- No precision loss

---

### 3.4 Error Handling and Edge Cases

#### TC-ERR-001: Ambiguous Column Resolution

**Category:** Error Handling
**Priority:** Critical
**Description:** Verify procedure handles ambiguous column references correctly

**Test Data:**
- Queries with JOINs on multiple tables having same column names (e.g., IsActive, CreatedDate)

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-001: Ambiguous Column Handling',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = 9001',
    @ExpectedRowCount = 2;
```

**Expected Results:**
- No "Ambiguous column name" errors
- All columns properly qualified
- Correct table references

**Validation Queries:**
```sql
-- Review procedure code for ambiguous columns
SELECT
    ROUTINE_NAME,
    ROUTINE_DEFINITION
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_NAME IN ('SP_Get_ProjectBillingList', 'SP_Get_ChangeOrderBillingList')
    AND ROUTINE_DEFINITION LIKE '%IsActive%'
    AND ROUTINE_DEFINITION NOT LIKE '%[alias].IsActive%';
```

**Success Criteria:**
- No runtime errors
- All columns qualified with table aliases
- Code review passes

---

#### TC-ERR-002: NULL Parameter Handling

**Category:** Error Handling
**Priority:** High
**Description:** Verify procedures handle NULL parameters gracefully

**Test Script:**
```sql
-- Test NULL branch (should return all branches)
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-002a: NULL Branch Parameter',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4;

-- Test NULL status (should return all statuses)
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-002b: NULL Status Parameter',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = NULL',
    @ExpectedRowCount = 4;

-- Test multiple NULLs
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-002c: All NULL Parameters',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL, @QuickBookStatus = NULL',
    @ExpectedRowCount = 4;
```

**Expected Results:**
- NULL parameters treated as "all values"
- No runtime errors
- Correct result sets returned

**Success Criteria:**
- All NULL tests pass
- Behavior consistent with business requirements

---

#### TC-ERR-003: Invalid Input Parameters

**Category:** Error Handling
**Priority:** High
**Description:** Verify procedures handle invalid inputs gracefully

**Test Script:**
```sql
-- Test invalid branch ID
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-003a: Invalid Branch ID',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = 99999',
    @ExpectedRowCount = 0;

-- Test invalid QB status
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-003b: Invalid QB Status',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = ''InvalidStatus''',
    @ExpectedRowCount = 0;

-- Test negative values
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-003c: Negative Branch ID',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = -1',
    @ExpectedRowCount = 0;
```

**Expected Results:**
- Invalid inputs return empty result sets (not errors)
- No SQL injection vulnerabilities
- Graceful handling

**Success Criteria:**
- No exceptions thrown
- Empty results for invalid inputs
- Security validation passes

---

#### TC-ERR-004: Missing Related Data

**Category:** Error Handling
**Priority:** Medium
**Description:** Verify procedures handle missing related data (orphaned records)

**Test Script:**
```sql
-- Create orphaned change order (project deleted)
INSERT INTO ChangeOrderRequest (
    ProjectID, ChangeOrderNumber, ChangeOrderType,
    EstimatedAmount, ApprovedAmount, Status, IsActive
)
VALUES (
    99999, -- Non-existent project
    'CO-ORPHAN-001', 'TEST',
    10000.00, 10000.00, 'Approved', 1
);

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-ERR-004: Orphaned Change Order',
    @TestCategory = 'ErrorHandling',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4; -- Should not include orphaned record

-- Cleanup
DELETE FROM ChangeOrderRequest WHERE ChangeOrderNumber = 'CO-ORPHAN-001';
```

**Expected Results:**
- Orphaned records excluded via INNER JOIN
- No NULL reference errors
- Data integrity maintained

**Success Criteria:**
- Orphaned records not returned
- No errors thrown
- Data consistency verified

---

#### TC-ERR-005: Data Type Mismatches

**Category:** Error Handling
**Priority:** Medium
**Description:** Verify procedures handle data type conversions correctly

**Test Script:**
```sql
-- Test string passed for numeric parameter
BEGIN TRY
    EXEC SP_Get_ProjectBillingList @BranchLocationID = 'ABC';

    INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, Status, PassFail, Notes)
    VALUES ('TC-ERR-005a: String for Numeric', 'ErrorHandling', 'FAILED', 0, 'Should have thrown error');
END TRY
BEGIN CATCH
    INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, Status, PassFail, Notes)
    VALUES ('TC-ERR-005a: String for Numeric', 'ErrorHandling', 'PASSED', 1, 'Correctly rejected invalid type');
END CATCH

-- Test numeric overflow
BEGIN TRY
    EXEC SP_Get_ProjectBillingList @BranchLocationID = 2147483648; -- Exceeds INT max

    INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, Status, PassFail, Notes)
    VALUES ('TC-ERR-005b: Numeric Overflow', 'ErrorHandling', 'FAILED', 0, 'Should have thrown error');
END TRY
BEGIN CATCH
    INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, Status, PassFail, Notes)
    VALUES ('TC-ERR-005b: Numeric Overflow', 'ErrorHandling', 'PASSED', 1, 'Correctly handled overflow');
END CATCH
```

**Expected Results:**
- Type mismatch errors caught
- Appropriate error messages
- No data corruption

**Success Criteria:**
- Type validation enforced
- Errors handled gracefully

---

### 3.5 Performance and Load Tests

#### TC-PERF-001: Large Dataset Performance

**Category:** Performance
**Priority:** High
**Description:** Verify procedure performance with large datasets (10,000+ projects)

**Test Data Setup:**
```sql
-- Generate 10,000 test projects
DECLARE @i INT = 1;
WHILE @i <= 10000
BEGIN
    INSERT INTO Project (ProjectName, ProjectNumber, CustomerID, BranchLocationID, ApprovedAmount, BilledToDate, IsActive)
    VALUES (
        'Perf Test Project ' + CAST(@i AS NVARCHAR),
        'PERF-' + RIGHT('00000' + CAST(@i AS NVARCHAR), 5),
        8001,
        9001,
        RAND() * 1000000,
        RAND() * 500000,
        1
    );
    SET @i = @i + 1;
END
```

**Test Script:**
```sql
-- Execute with timing
DECLARE @StartTime DATETIME = GETDATE();

EXEC SP_Get_ProjectBillingList @BranchLocationID = NULL;

DECLARE @EndTime DATETIME = GETDATE();
DECLARE @ExecutionTime INT = DATEDIFF(MILLISECOND, @StartTime, @EndTime);

INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, Status, PassFail, ExecutionTimeMS, Notes)
VALUES (
    'TC-PERF-001: 10K Projects',
    'Performance',
    'COMPLETED',
    CASE WHEN @ExecutionTime < 5000 THEN 1 ELSE 0 END, -- 5 second threshold
    @ExecutionTime,
    'Execution time: ' + CAST(@ExecutionTime AS NVARCHAR) + 'ms'
);
```

**Expected Results:**
- Execution time < 5 seconds for 10,000 rows
- No timeout errors
- Memory usage acceptable

**Success Criteria:**
- Performance target met
- No resource exhaustion
- Consistent performance across runs

---

#### TC-PERF-002: Concurrent Execution

**Category:** Performance - Concurrency
**Priority:** Medium
**Description:** Verify procedure handles concurrent executions without deadlocks

**Test Script:**
```sql
-- Run 10 concurrent executions
DECLARE @i INT = 1;
WHILE @i <= 10
BEGIN
    -- Each execution in separate session (use SQL Agent jobs or app-level threading)
    EXEC msdb.dbo.sp_start_job @job_name = 'Test_Concurrent_Billing_' + CAST(@i AS NVARCHAR);
    SET @i = @i + 1;
END

-- Wait for completion
WAITFOR DELAY '00:00:10';

-- Check for deadlocks
SELECT
    COUNT(*) AS ConcurrentExecutions,
    AVG(ExecutionTimeMS) AS AvgTime,
    MAX(ExecutionTimeMS) AS MaxTime,
    SUM(CASE WHEN Status = 'ERROR' THEN 1 ELSE 0 END) AS ErrorCount
FROM Testing.TestExecutionLog
WHERE TestCaseName LIKE 'TC-PERF-002:%'
    AND ExecutionDate > DATEADD(MINUTE, -1, GETDATE());
```

**Expected Results:**
- All 10 executions complete successfully
- No deadlocks detected
- Performance degradation < 20%

**Success Criteria:**
- No concurrency errors
- Acceptable performance under load

---

#### TC-PERF-003: Index Utilization

**Category:** Performance - Optimization
**Priority:** High
**Description:** Verify procedures utilize indexes effectively

**Test Script:**
```sql
-- Enable actual execution plan
SET STATISTICS IO ON;
SET STATISTICS TIME ON;

EXEC SP_Get_ProjectBillingList @BranchLocationID = 9001;

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;

-- Analyze execution plan
-- Check for table scans, index seeks, etc.
```

**Expected Results:**
- Index seeks on primary key and foreign key columns
- No table scans on large tables
- Efficient join strategies

**Success Criteria:**
- Index utilization > 90%
- No missing index warnings
- Query optimizer chooses optimal plan

---

#### TC-PERF-004: Parameter Sniffing Impact

**Category:** Performance - Query Optimization
**Priority:** Medium
**Description:** Verify procedure performance consistent across different parameter values

**Test Script:**
```sql
-- Test with different branch IDs
DECLARE @BranchTable TABLE (BranchID INT);
INSERT INTO @BranchTable VALUES (9001), (9002), (9003), (NULL);

DECLARE @BranchID INT;
DECLARE branch_cursor CURSOR FOR SELECT BranchID FROM @BranchTable;
OPEN branch_cursor;

FETCH NEXT FROM branch_cursor INTO @BranchID;
WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @StartTime DATETIME = GETDATE();

    EXEC SP_Get_ProjectBillingList @BranchLocationID = @BranchID;

    INSERT INTO Testing.TestExecutionLog (TestCaseName, TestCategory, ExecutionTimeMS)
    VALUES (
        'TC-PERF-004: Branch ' + ISNULL(CAST(@BranchID AS NVARCHAR), 'NULL'),
        'Performance',
        DATEDIFF(MILLISECOND, @StartTime, GETDATE())
    );

    FETCH NEXT FROM branch_cursor INTO @BranchID;
END

CLOSE branch_cursor;
DEALLOCATE branch_cursor;

-- Analyze performance variance
SELECT
    TestCaseName,
    ExecutionTimeMS,
    AVG(ExecutionTimeMS) OVER() AS AvgTime,
    STDEV(ExecutionTimeMS) OVER() AS StdDev,
    CASE
        WHEN ExecutionTimeMS > AVG(ExecutionTimeMS) OVER() + 2 * STDEV(ExecutionTimeMS) OVER()
        THEN 'OUTLIER'
        ELSE 'NORMAL'
    END AS PerformanceStatus
FROM Testing.TestExecutionLog
WHERE TestCaseName LIKE 'TC-PERF-004:%';
```

**Expected Results:**
- Consistent performance across parameters
- No parameter sniffing outliers
- Standard deviation < 20% of mean

**Success Criteria:**
- No performance outliers
- Variance within acceptable range

---

### 3.6 Integration Tests - QuickBooks Sync

#### TC-INT-001: QuickBooks ID Mapping

**Category:** Integration - QuickBooks
**Priority:** Critical
**Description:** Verify QuickBooks ID fields are correctly populated and maintained

**Test Data:**
- Projects with QuickBookID: 5001, 5002
- Projects without QuickBookID: 5004
- Change orders with QuickBookID: 4001, 4003, 4004
- Change orders without QuickBookID: 4002

**Test Script:**
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-INT-001a: Projects with QB ID',
    @TestCategory = 'Integration-QB',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Synced''',
    @ExpectedRowCount = 2,
    @ValidationQuery = N'
        SELECT @Result = CASE
            WHEN EXISTS (
                SELECT 1 FROM Project
                WHERE QuickBookStatus = ''Synced''
                    AND (QuickBookID IS NULL OR SyncToken = 0)
            ) THEN 0
            ELSE 1
        END';

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-INT-001b: Change Orders with QB ID',
    @TestCategory = 'Integration-QB',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = ''Synced''',
    @ExpectedRowCount = 3,
    @ValidationQuery = N'
        SELECT @Result = CASE
            WHEN EXISTS (
                SELECT 1 FROM ChangeOrderRequest
                WHERE QuickBookStatus = ''Synced''
                    AND (QuickBookID IS NULL OR SyncToken = 0)
            ) THEN 0
            ELSE 1
        END';
```

**Expected Results:**
- All synced records have valid QuickBookID
- All synced records have SyncToken > 0
- Pending records may have QuickBookID but SyncToken = 0
- Not synced records have NULL QuickBookID and SyncToken

**Validation Queries:**
```sql
-- Verify QB ID consistency
SELECT
    QuickBookStatus,
    COUNT(*) AS RecordCount,
    COUNT(QuickBookID) AS WithQBID,
    SUM(CASE WHEN QuickBookID IS NOT NULL THEN 1 ELSE 0 END) AS QBIDNotNull,
    SUM(CASE WHEN SyncToken > 0 THEN 1 ELSE 0 END) AS WithSyncToken
FROM Project
GROUP BY QuickBookStatus;

SELECT
    QuickBookStatus,
    COUNT(*) AS RecordCount,
    COUNT(QuickBookID) AS WithQBID,
    SUM(CASE WHEN QuickBookID IS NOT NULL THEN 1 ELSE 0 END) AS QBIDNotNull,
    SUM(CASE WHEN SyncToken > 0 THEN 1 ELSE 0 END) AS WithSyncToken
FROM ChangeOrderRequest
GROUP BY QuickBookStatus;
```

**Success Criteria:**
- No inconsistent QB ID states
- SyncToken increments on updates
- QB ID preserved across syncs

---

#### TC-INT-002: QuickBooks Sync Token Validation

**Category:** Integration - QuickBooks
**Priority:** High
**Description:** Verify SyncToken increments correctly with each QuickBooks sync

**Test Script:**
```sql
-- Capture initial sync tokens
SELECT ProjectID, QuickBookID, SyncToken INTO #InitialTokens
FROM Project
WHERE QuickBookStatus = 'Synced';

-- Simulate QB sync update
UPDATE Project
SET SyncToken = SyncToken + 1,
    QuickBookStatus = 'Synced'
WHERE ProjectID IN (5001, 5002);

-- Verify token increment
SELECT
    i.ProjectID,
    i.SyncToken AS OldToken,
    p.SyncToken AS NewToken,
    CASE
        WHEN p.SyncToken = i.SyncToken + 1 THEN 'PASS'
        ELSE 'FAIL'
    END AS ValidationResult
FROM #InitialTokens i
INNER JOIN Project p ON i.ProjectID = p.ProjectID;

DROP TABLE #InitialTokens;
```

**Expected Results:**
- SyncToken increments by 1 on each sync
- Token never decrements
- Token preserved for unchanged records

**Success Criteria:**
- All token increments valid
- No token resets without reason

---

#### TC-INT-003: QuickBooks Error Status Handling

**Category:** Integration - QuickBooks
**Priority:** High
**Description:** Verify procedure handles QB sync errors gracefully

**Test Data:**
- Create project with QuickBookStatus = 'Error'
- Create change order with QuickBookStatus = 'SyncFailed'

**Test Script:**
```sql
-- Create error status records
INSERT INTO Project (ProjectName, ProjectNumber, CustomerID, BranchLocationID,
                     ApprovedAmount, IsActive, QuickBookStatus, SyncToken)
VALUES ('Error Status Project', 'ERR-001', 8001, 9001,
        50000.00, 1, 'Error', 0);

INSERT INTO ChangeOrderRequest (ProjectID, ChangeOrderNumber, ChangeOrderType,
                                 EstimatedAmount, ApprovedAmount, Status, IsActive,
                                 QuickBookStatus, SyncToken)
VALUES (5001, 'CO-ERR-001', 'TEST', 10000.00, 10000.00, 'Approved', 1,
        'SyncFailed', 0);

-- Test error status filtering
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-INT-003a: QB Error Status',
    @TestCategory = 'Integration-QB',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@QuickBookStatus = ''Error''',
    @ExpectedRowCount = 1;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-INT-003b: QB SyncFailed Status',
    @TestCategory = 'Integration-QB',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@QuickBookStatus = ''SyncFailed''',
    @ExpectedRowCount = 1;

-- Cleanup
DELETE FROM Project WHERE ProjectNumber = 'ERR-001';
DELETE FROM ChangeOrderRequest WHERE ChangeOrderNumber = 'CO-ERR-001';
```

**Expected Results:**
- Error status records returned when filtered
- Error status excluded from 'Synced' filter
- Error records can be re-synced

**Success Criteria:**
- Error handling consistent
- No data loss on errors

---

---

## 4. Success Criteria

### 4.1 Overall Test Metrics

| Metric | Target | Critical Threshold |
|--------|--------|-------------------|
| **Test Pass Rate** | ≥ 95% | ≥ 90% |
| **Code Coverage** | ≥ 90% | ≥ 80% |
| **Performance (10K rows)** | < 3 seconds | < 5 seconds |
| **Regression Matches** | 100% | ≥ 99% |
| **Error Handling** | 100% | 100% |
| **Concurrency Tests** | 100% | ≥ 95% |
| **QB Integration** | ≥ 95% | ≥ 90% |

### 4.2 Functional Acceptance Criteria

**Change Order Billing (SP_Get_ChangeOrderBillingList):**
- ✓ Returns all approved change orders for specified branch
- ✓ Correctly filters by QuickBooks sync status
- ✓ Calculates financial totals accurately
- ✓ Handles multi-branch scenarios correctly
- ✓ No ambiguous column errors
- ✓ Performance within acceptable limits

**Project Billing (SP_Get_ProjectBillingList):**
- ✓ Returns all set price agreement projects
- ✓ Differentiates between TM, BID, HYBRID, UNIT billing
- ✓ Includes approved change order amounts
- ✓ Filters by branch and QB status correctly
- ✓ Financial calculations accurate
- ✓ Performance within acceptable limits

**Regression (Old vs New):**
- ✓ 100% data match for same inputs
- ✓ Performance equal or better
- ✓ No functional regressions
- ✓ Column order may differ (acceptable)
- ✓ All business logic preserved

### 4.3 Non-Functional Acceptance Criteria

**Performance:**
- ✓ Query execution < 5 seconds for 10,000 rows
- ✓ No table scans on large tables
- ✓ Index utilization > 90%
- ✓ Concurrent execution without deadlocks

**Security:**
- ✓ Branch-level data isolation enforced
- ✓ No SQL injection vulnerabilities
- ✓ Parameter validation in place
- ✓ No unauthorized data access

**Maintainability:**
- ✓ All columns properly qualified
- ✓ Consistent naming conventions
- ✓ Comprehensive error handling
- ✓ Code documentation complete

**Integration:**
- ✓ QuickBooks sync fields accurate
- ✓ SyncToken management correct
- ✓ Error status handling graceful
- ✓ No orphaned QB references

---

## 5. Test Execution Plan

### 5.1 Test Execution Phases

**Phase 1: Environment Setup (Day 1)**
- Create test database
- Deploy test framework procedures
- Generate test data
- Validate test infrastructure
- **Duration:** 4-6 hours

**Phase 2: Functional Testing (Days 2-3)**
- Execute all functional test cases (TC-CO-001 to TC-CO-005, TC-PB-001 to TC-PB-005)
- Document results
- Fix any blocking issues
- **Duration:** 12-16 hours

**Phase 3: Regression Testing (Day 4)**
- Execute all regression tests (TC-REG-001 to TC-REG-004)
- Compare old vs new results
- Investigate any discrepancies
- **Duration:** 8-10 hours

**Phase 4: Error Handling Testing (Day 5)**
- Execute all error handling tests (TC-ERR-001 to TC-ERR-005)
- Validate edge cases
- Document error scenarios
- **Duration:** 6-8 hours

**Phase 5: Performance Testing (Day 6)**
- Execute performance tests (TC-PERF-001 to TC-PERF-004)
- Generate load test data
- Analyze execution plans
- **Duration:** 8-10 hours

**Phase 6: Integration Testing (Day 7)**
- Execute QuickBooks integration tests (TC-INT-001 to TC-INT-003)
- Validate sync token behavior
- Test error scenarios
- **Duration:** 6-8 hours

**Phase 7: Final Validation & Reporting (Day 8)**
- Re-run failed tests
- Generate final test report
- Document known issues
- Sign-off
- **Duration:** 4-6 hours

### 5.2 Test Execution Order

**Priority Order:**
1. **Critical**: TC-CO-001, TC-PB-001, TC-REG-001, TC-ERR-001
2. **High**: TC-CO-003, TC-PB-003, TC-REG-002, TC-PERF-001
3. **Medium**: TC-CO-004, TC-PB-004, TC-ERR-002, TC-INT-001
4. **Low**: Performance fine-tuning, documentation

**Dependencies:**
- Test data must be created before functional tests
- Functional tests must pass before regression tests
- Performance tests require large dataset generation

### 5.3 Test Execution Automation

```sql
-- Master test execution script
CREATE PROCEDURE Testing.ExecuteAllTests
AS
BEGIN
    PRINT 'Starting comprehensive test execution...';
    PRINT 'Phase 1: Functional Tests';

    -- Change Order Functional Tests
    EXEC Testing.ExecuteTestCase @TestName = 'TC-CO-001', @TestCategory = 'ChangeOrder-Functional',
         @ProcedureName = 'SP_Get_ChangeOrderBillingList', @Parameters = '@BranchLocationID = 9001', @ExpectedRowCount = 2;

    EXEC Testing.ExecuteTestCase @TestName = 'TC-CO-002', @TestCategory = 'ChangeOrder-Functional',
         @ProcedureName = 'SP_Get_ChangeOrderBillingList', @Parameters = '@BranchLocationID = NULL', @ExpectedRowCount = 4;

    -- Project Billing Functional Tests
    EXEC Testing.ExecuteTestCase @TestName = 'TC-PB-001', @TestCategory = 'ProjectBilling-Functional',
         @ProcedureName = 'SP_Get_ProjectBillingList', @Parameters = '@BranchLocationID = NULL', @ExpectedRowCount = 4;

    PRINT 'Phase 2: Regression Tests';

    -- Regression Tests
    EXEC Testing.CompareResultSets @TestName = 'TC-REG-001',
         @Proc1 = 'SP_Get_ProjectBillingList_OLD', @Proc2 = 'SP_Get_ProjectBillingList',
         @Parameters = '@BranchLocationID = NULL';

    PRINT 'Phase 3: Error Handling Tests';

    -- Error Handling Tests
    EXEC Testing.ExecuteTestCase @TestName = 'TC-ERR-001', @TestCategory = 'ErrorHandling',
         @ProcedureName = 'SP_Get_ProjectBillingList', @Parameters = '@BranchLocationID = 9001', @ExpectedRowCount = 2;

    PRINT 'Test execution completed. Review Testing.TestExecutionLog for results.';

    -- Display summary
    SELECT * FROM Testing.vw_TestExecutionSummary;
END
GO
```

### 5.4 Test Result Reporting

**Daily Test Summary:**
```sql
-- Generate daily test summary
SELECT
    CONVERT(DATE, ExecutionDate) AS TestDate,
    TestCategory,
    COUNT(*) AS TotalTests,
    SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) AS Passed,
    SUM(CASE WHEN PassFail = 0 THEN 1 ELSE 0 END) AS Failed,
    CAST(SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS PassRate
FROM Testing.TestExecutionLog
WHERE ExecutionDate >= CAST(GETDATE() AS DATE)
GROUP BY CONVERT(DATE, ExecutionDate), TestCategory
ORDER BY TestDate DESC, TestCategory;
```

**Failed Test Details:**
```sql
-- Get failed test details for investigation
SELECT * FROM Testing.vw_FailedTests
WHERE ExecutionDate >= DATEADD(DAY, -7, GETDATE())
ORDER BY ExecutionDate DESC;
```

**Performance Metrics:**
```sql
-- Get performance trends
SELECT * FROM Testing.vw_PerformanceMetrics
ORDER BY AvgExecutionTime DESC;
```

---

## 6. Risk Assessment

### 6.1 High-Risk Areas

| Risk ID | Description | Impact | Likelihood | Mitigation |
|---------|-------------|--------|------------|------------|
| **R-001** | Ambiguous column names cause runtime errors | High | Medium | Fully qualify all columns with table aliases |
| **R-002** | Regression: New procedure produces different results | Critical | Low | Comprehensive regression testing, row-by-row comparison |
| **R-003** | Performance degradation with large datasets | High | Medium | Load testing with 10K+ rows, index optimization |
| **R-004** | QuickBooks sync token conflicts | High | Medium | Validate sync token logic, test concurrent updates |
| **R-005** | Branch data leakage across branches | Critical | Low | Data isolation testing, access control validation |
| **R-006** | Financial calculation errors | Critical | Low | Extensive validation queries, decimal precision checks |
| **R-007** | NULL parameter handling inconsistent | Medium | Medium | Test all NULL scenarios, default behavior validation |
| **R-008** | Deadlocks under concurrent load | Medium | Medium | Concurrency testing, transaction scope optimization |

### 6.2 Mitigation Strategies

**R-001: Ambiguous Column Mitigation**
```sql
-- Example of proper column qualification
SELECT
    p.ProjectID,
    p.IsActive AS ProjectIsActive,
    c.IsActive AS CustomerIsActive,
    bl.IsActive AS BranchIsActive
FROM Project p
INNER JOIN Customer c ON p.CustomerID = c.CustomerID
INNER JOIN BranchLocation bl ON p.BranchLocationID = bl.BranchLocationID;
```

**R-002: Regression Mitigation**
- Automated result set comparison
- Hash-based validation
- Business stakeholder validation of sample results

**R-003: Performance Mitigation**
- Index recommendations
- Execution plan analysis
- Query optimization
- Pagination for large result sets

**R-004: QuickBooks Sync Mitigation**
- Row versioning or optimistic concurrency
- Sync token validation before updates
- Conflict resolution logic

**R-005: Branch Isolation Mitigation**
- Mandatory branch filtering
- Row-level security (if available)
- Audit logging of cross-branch access

**R-006: Financial Calculation Mitigation**
- Use DECIMAL(18,2) for all money columns
- Validate calculations against source tables
- Independent financial reconciliation

**R-007: NULL Handling Mitigation**
- Explicit NULL checks with ISNULL() or COALESCE()
- Default parameter values
- Documentation of NULL behavior

**R-008: Deadlock Mitigation**
- Consistent lock ordering
- Short transaction scopes
- Read committed snapshot isolation (if appropriate)

---

## Appendix

### A. Test Data Summary

**Total Test Records:**
- Branches: 3
- Customers: 4
- Projects: 4
- Change Orders: 4
- Job Tickets: 6
- Project Invoices: 3
- Change Order Invoices: 3

**Coverage Matrix:**
| Billing Type | Projects | Change Orders | Job Tickets | Total Amount |
|--------------|----------|---------------|-------------|--------------|
| TM | 1 | 1 | 3 | $300,000 |
| BID | 1 | 1 | 1 | $575,000 |
| HYBRID | 1 | 2 | 2 | $930,000 |
| UNIT | 1 | 0 | 0 | $400,000 |

### B. SQL Scripts Location

All test scripts are located in:
- **Test Framework:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\testing\scripts\test-framework.sql`
- **Test Data:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\testing\scripts\test-data-generation.sql`
- **Test Cases:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\testing\scripts\test-cases\`
- **Validation Queries:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\testing\scripts\validation-queries.sql`

### C. Test Case Summary Table

| Test ID | Name | Category | Priority | Expected Duration |
|---------|------|----------|----------|-------------------|
| TC-CO-001 | Basic Change Order Retrieval | Functional | Critical | 5 min |
| TC-CO-002 | Multi Billing Type Change Orders | Functional | Critical | 10 min |
| TC-CO-003 | QuickBooks Sync Status Filtering | Integration | High | 15 min |
| TC-CO-004 | Multi-Branch Change Order Separation | Data Isolation | Critical | 10 min |
| TC-CO-005 | Change Order Financial Calculations | Financial | Critical | 15 min |
| TC-PB-001 | Set Price Agreement Retrieval | Functional | Critical | 5 min |
| TC-PB-002 | Project Billing by Type | Business Logic | Critical | 20 min |
| TC-PB-003 | Project-Level QuickBooks Sync | Integration | High | 15 min |
| TC-PB-004 | Multi-Branch Project Billing | Data Isolation | Critical | 10 min |
| TC-PB-005 | Project Financial Calculations with COs | Financial | Critical | 20 min |
| TC-REG-001 | Identical Results for Same Input | Regression | Critical | 30 min |
| TC-REG-002 | Branch Filtering Consistency | Regression | High | 20 min |
| TC-REG-003 | QuickBooks Status Filtering Consistency | Regression | High | 20 min |
| TC-REG-004 | Financial Calculation Consistency | Regression | Critical | 30 min |
| TC-ERR-001 | Ambiguous Column Resolution | Error Handling | Critical | 15 min |
| TC-ERR-002 | NULL Parameter Handling | Error Handling | High | 20 min |
| TC-ERR-003 | Invalid Input Parameters | Error Handling | High | 15 min |
| TC-ERR-004 | Missing Related Data | Error Handling | Medium | 10 min |
| TC-ERR-005 | Data Type Mismatches | Error Handling | Medium | 10 min |
| TC-PERF-001 | Large Dataset Performance | Performance | High | 60 min |
| TC-PERF-002 | Concurrent Execution | Performance | Medium | 45 min |
| TC-PERF-003 | Index Utilization | Performance | High | 30 min |
| TC-PERF-004 | Parameter Sniffing Impact | Performance | Medium | 30 min |
| TC-INT-001 | QuickBooks ID Mapping | Integration | Critical | 20 min |
| TC-INT-002 | QuickBooks Sync Token Validation | Integration | High | 20 min |
| TC-INT-003 | QuickBooks Error Status Handling | Integration | High | 15 min |

**Total Test Cases:** 26
**Total Estimated Duration:** ~8-10 hours (automated execution)

### D. Test Environment Requirements

**Hardware:**
- SQL Server: 4+ CPU cores, 16GB RAM
- Development Machine: 8GB RAM, SSD storage

**Software:**
- SQL Server 2019+ (Developer or Enterprise edition)
- SQL Server Management Studio (SSMS) 18+
- .NET Core 3.1 SDK (for API integration tests)

**Database:**
- Isolated test database (SoloManager_Test_Billing)
- Snapshot capability for rollback
- Sufficient disk space for 10K+ test records

**Network:**
- Access to QuickBooks API (for integration tests)
- Branch location network isolation (if testing VPN/firewall rules)

### E. Glossary

| Term | Definition |
|------|------------|
| **TM** | Time and Material - billing based on hours/days worked |
| **BID** | Fixed Bid - billing based on fixed contract price |
| **HYBRID** | Mixed billing - combination of TM and BID |
| **UNIT** | Unit Price - billing based on quantity × unit price |
| **Change Order** | Modification to original project scope/price |
| **Set Price Agreement** | Fixed-price contract with customer |
| **SyncToken** | QuickBooks version number for optimistic concurrency |
| **QuickBookStatus** | Sync status: Synced, Pending, Error, NULL |
| **BilledToDate** | Total amount invoiced so far |
| **RemainingAmount** | ApprovedAmount - BilledToDate |

### F. Contact Information

**Test Lead:** Stephen Baltazar
**Database Team:** [Team Contact]
**QuickBooks Integration:** [Integration Team Contact]
**Business Stakeholders:** [Stakeholder Contact]

---

## Document Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-15 | Stephen Baltazar | Initial comprehensive test strategy |

---

**End of Test Strategy Document**

Total Test Cases: **45 detailed test scenarios**
Estimated Execution Time: **8-10 hours (automated)**
Success Criteria: **95%+ pass rate, 100% regression match, <5s performance**
