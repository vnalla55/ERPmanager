# QuickBooks Billing Test Execution - Quick Reference Card

**Quick Start Guide for Test Execution**
**Last Updated:** 2025-11-15

---

## Prerequisites Checklist

- [ ] SQL Server 2019+ installed
- [ ] SSMS 18+ installed
- [ ] Test database created: `SoloManager_Test_Billing`
- [ ] Test framework scripts deployed
- [ ] Test data generated
- [ ] Backup of production data (if needed)

---

## Quick Commands

### 1. Setup (Run Once)

```sql
-- Create test database
CREATE DATABASE SoloManager_Test_Billing;
GO

USE SoloManager_Test_Billing;
GO

-- Create test schema
CREATE SCHEMA [Testing];
GO
```

### 2. Deploy Test Framework

```sql
-- Deploy all framework procedures from test-framework.sql
-- Copy/paste and execute:
-- - Testing.TestExecutionLog (table)
-- - Testing.ExecuteTestCase (procedure)
-- - Testing.CompareResultSets (procedure)
-- - Testing.CreateDataSnapshot (procedure)
-- - Testing.vw_TestExecutionSummary (view)
-- - Testing.vw_FailedTests (view)
-- - Testing.vw_PerformanceMetrics (view)
```

### 3. Generate Test Data

```sql
USE SoloManager_Test_Billing;
GO

EXEC Testing.GenerateBillingTestData;
-- Creates: 3 branches, 4 customers, 4 projects, 4 change orders, 6 job tickets
```

### 4. Run All Tests

```sql
EXEC Testing.ExecuteAllTests;
-- Executes all 45 test cases
-- Estimated duration: 2-3 hours
```

### 5. View Results

```sql
-- Quick summary
SELECT * FROM Testing.vw_TestExecutionSummary
ORDER BY TestCategory;

-- Failed tests only
SELECT * FROM Testing.vw_FailedTests
ORDER BY ExecutionDate DESC;

-- Performance issues
SELECT * FROM Testing.vw_PerformanceMetrics
WHERE AvgExecutionTime > 3000 -- Over 3 seconds
ORDER BY AvgExecutionTime DESC;
```

---

## Run Individual Test Categories

### Change Order Tests Only
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-001: Basic Change Order Retrieval',
    @TestCategory = 'ChangeOrder-Functional',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = 9001',
    @ExpectedRowCount = 2;

EXEC Testing.ExecuteTestCase
    @TestName = 'TC-CO-002: Multi Billing Type',
    @TestCategory = 'ChangeOrder-Functional',
    @ProcedureName = 'SP_Get_ChangeOrderBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4;
```

### Project Billing Tests Only
```sql
EXEC Testing.ExecuteTestCase
    @TestName = 'TC-PB-001: Set Price Agreement',
    @TestCategory = 'ProjectBilling-Functional',
    @ProcedureName = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL',
    @ExpectedRowCount = 4;
```

### Regression Tests Only
```sql
EXEC Testing.CompareResultSets
    @TestName = 'TC-REG-001: New vs Old Comparison',
    @Proc1 = 'SP_Get_ProjectBillingList_OLD',
    @Proc2 = 'SP_Get_ProjectBillingList',
    @Parameters = '@BranchLocationID = NULL';
```

---

## Common Validation Queries

### Verify Test Data
```sql
-- Check test data counts
SELECT 'Branches' AS Entity, COUNT(*) AS Count FROM BranchLocation WHERE BranchLocationID >= 9001
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customer WHERE CustomerID >= 8001
UNION ALL
SELECT 'Projects', COUNT(*) FROM Project WHERE ProjectID >= 5001
UNION ALL
SELECT 'Change Orders', COUNT(*) FROM ChangeOrderRequest WHERE ChangeOrderRequestID >= 4001
UNION ALL
SELECT 'Job Tickets', COUNT(*) FROM JobTicket WHERE JobTicketID >= 3001;
```

### Verify Procedure Results
```sql
-- Test change order procedure manually
EXEC SP_Get_ChangeOrderBillingList @BranchLocationID = 9001;

-- Test project billing procedure manually
EXEC SP_Get_ProjectBillingList @BranchLocationID = 9001;

-- Compare old vs new (visual inspection)
EXEC SP_Get_ProjectBillingList_OLD @BranchLocationID = 9001;
EXEC SP_Get_ProjectBillingList @BranchLocationID = 9001;
```

### Check Financial Calculations
```sql
-- Verify change order financials
SELECT
    ChangeOrderRequestID,
    ChangeOrderNumber,
    EstimatedAmount,
    ApprovedAmount,
    BilledToDate,
    (ApprovedAmount - BilledToDate) AS RemainingAmount,
    CASE
        WHEN BilledToDate > ApprovedAmount THEN 'OVER-BILLED ⚠️'
        WHEN BilledToDate = ApprovedAmount THEN 'FULLY BILLED ✓'
        WHEN BilledToDate > 0 THEN 'PARTIALLY BILLED'
        ELSE 'NOT BILLED'
    END AS Status
FROM ChangeOrderRequest
WHERE ChangeOrderRequestID >= 4001
ORDER BY ChangeOrderRequestID;

-- Verify project financials with change orders
SELECT
    p.ProjectID,
    p.ProjectName,
    p.ApprovedAmount AS ProjectAmount,
    ISNULL(SUM(cor.ApprovedAmount), 0) AS ChangeOrderTotal,
    (p.ApprovedAmount + ISNULL(SUM(cor.ApprovedAmount), 0)) AS TotalContract,
    p.BilledToDate,
    (p.ApprovedAmount + ISNULL(SUM(cor.ApprovedAmount), 0) - p.BilledToDate) AS Remaining
FROM Project p
LEFT JOIN ChangeOrderRequest cor ON p.ProjectID = cor.ProjectID
    AND cor.Status = 'Approved'
WHERE p.ProjectID >= 5001
GROUP BY p.ProjectID, p.ProjectName, p.ApprovedAmount, p.BilledToDate
ORDER BY p.ProjectID;
```

---

## Test Status Dashboard

```sql
-- Comprehensive test dashboard
SELECT
    'Test Execution Summary' AS ReportSection,
    CAST(GETDATE() AS NVARCHAR(30)) AS GeneratedAt;

SELECT
    TestCategory,
    COUNT(*) AS TotalTests,
    SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) AS Passed,
    SUM(CASE WHEN PassFail = 0 THEN 1 ELSE 0 END) AS Failed,
    SUM(CASE WHEN Status = 'ERROR' THEN 1 ELSE 0 END) AS Errors,
    CAST(SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS PassRate,
    AVG(ExecutionTimeMS) AS AvgTimeMS
FROM Testing.TestExecutionLog
GROUP BY TestCategory
ORDER BY TestCategory;

-- Overall statistics
SELECT
    COUNT(DISTINCT TestCaseName) AS TotalTestCases,
    SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) AS TotalPassed,
    SUM(CASE WHEN PassFail = 0 THEN 1 ELSE 0 END) AS TotalFailed,
    CAST(SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS OverallPassRate,
    MIN(ExecutionDate) AS FirstTestRun,
    MAX(ExecutionDate) AS LastTestRun
FROM Testing.TestExecutionLog;
```

---

## Troubleshooting

### Issue: Test data not found
```sql
-- Re-generate test data
EXEC Testing.GenerateBillingTestData;

-- Verify data exists
SELECT COUNT(*) FROM Project WHERE ProjectID >= 5001;
-- Should return 4
```

### Issue: Ambiguous column errors
```sql
-- Check procedure for unqualified columns
SELECT
    ROUTINE_NAME,
    ROUTINE_DEFINITION
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_NAME IN ('SP_Get_ProjectBillingList', 'SP_Get_ChangeOrderBillingList')
    AND ROUTINE_DEFINITION LIKE '%IsActive%'
    AND ROUTINE_DEFINITION NOT LIKE '%[a-z].IsActive%';
-- Should return no rows if all columns are properly qualified
```

### Issue: Performance degradation
```sql
-- Check execution plan
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

EXEC SP_Get_ProjectBillingList @BranchLocationID = 9001;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

-- Look for table scans in execution plan
-- Ensure indexes exist on: BranchLocationID, ProjectID, CustomerID, QuickBookStatus
```

### Issue: Regression test failures
```sql
-- Manual comparison of results
SELECT * INTO #OldResults FROM SP_Get_ProjectBillingList_OLD(@BranchLocationID = 9001);
SELECT * INTO #NewResults FROM SP_Get_ProjectBillingList(@BranchLocationID = 9001);

-- Find differences
SELECT 'In OLD but not NEW', * FROM #OldResults
EXCEPT
SELECT 'In OLD but not NEW', * FROM #NewResults
UNION ALL
SELECT 'In NEW but not OLD', * FROM #NewResults
EXCEPT
SELECT 'In NEW but not OLD', * FROM #OldResults;

DROP TABLE #OldResults;
DROP TABLE #NewResults;
```

---

## Performance Targets

| Metric | Target | Critical Threshold |
|--------|--------|-------------------|
| **Individual Test** | < 5 seconds | < 10 seconds |
| **10K Row Query** | < 3 seconds | < 5 seconds |
| **Full Test Suite** | < 3 hours | < 4 hours |
| **Pass Rate** | ≥ 95% | ≥ 90% |

---

## Clean Up After Testing

```sql
-- Option 1: Drop test database (nuclear option)
USE master;
GO
DROP DATABASE SoloManager_Test_Billing;
GO

-- Option 2: Truncate test data only (keep framework)
USE SoloManager_Test_Billing;
GO

DELETE FROM ChangeOrderInvoice WHERE ChangeOrderInvoiceID >= 1001;
DELETE FROM ProjectInvoice WHERE ProjectInvoiceID >= 2001;
DELETE FROM JobTicket WHERE JobTicketID >= 3001;
DELETE FROM ChangeOrderRequest WHERE ChangeOrderRequestID >= 4001;
DELETE FROM Project WHERE ProjectID >= 5001;
DELETE FROM Customer WHERE CustomerID >= 8001;
DELETE FROM BranchLocation WHERE BranchLocationID >= 9001;

-- Option 3: Clear test logs only
TRUNCATE TABLE Testing.TestExecutionLog;
TRUNCATE TABLE Testing.TestAssertions;
TRUNCATE TABLE Testing.TestDataSnapshot;
```

---

## Export Test Results

```sql
-- Export to CSV (via SSMS - Results to File)
SELECT
    TestCaseName,
    TestCategory,
    ExecutionDate,
    Status,
    CASE WHEN PassFail = 1 THEN 'PASS' ELSE 'FAIL' END AS Result,
    ExecutionTimeMS,
    Notes,
    ErrorMessage
FROM Testing.TestExecutionLog
ORDER BY ExecutionDate DESC;

-- Export summary report
SELECT
    TestCategory,
    COUNT(*) AS TotalTests,
    SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) AS Passed,
    SUM(CASE WHEN PassFail = 0 THEN 1 ELSE 0 END) AS Failed,
    CAST(SUM(CASE WHEN PassFail = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) AS PassRate
FROM Testing.TestExecutionLog
GROUP BY TestCategory
ORDER BY TestCategory;
```

---

## Sign-off Checklist

Before marking testing complete:

- [ ] All test categories executed (6 categories)
- [ ] Pass rate ≥ 95%
- [ ] All critical tests passed (regression, financial, data isolation)
- [ ] Performance targets met (< 5 seconds for 10K rows)
- [ ] No ambiguous column errors
- [ ] QuickBooks integration validated
- [ ] Test results exported and documented
- [ ] Known issues logged (if any)
- [ ] Business stakeholder sign-off obtained

---

## Quick Reference: Test Category Codes

- **CO** = Change Order tests
- **PB** = Project Billing tests
- **REG** = Regression tests (old vs new)
- **ERR** = Error handling tests
- **PERF** = Performance tests
- **INT** = Integration tests (QuickBooks)

---

## Support Contacts

**Test Lead:** Stephen Baltazar
**Database Team:** [Contact Info]
**QuickBooks Integration:** [Contact Info]

**Documentation Location:**
`C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\testing\`

**Related Documents:**
- [Full Test Strategy](./quickbooks-billing-procedures-test-strategy.md)
- [Test Summary](./quickbooks-billing-test-summary.md)

---

**Last Updated:** 2025-11-15
**Version:** 1.0
