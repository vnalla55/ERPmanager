# Execution Instructions - Stored Procedure Fixes

**Date:** 2025-11-16
**Status:** COMPLETED

---

## Quick Reference

### Execute the Fix Script

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -i "C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\PHASE1_1_STORED_PROCEDURE_FIXES.sql"
```

### Verify the Results

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "
SELECT
    ROUTINE_NAME,
    CASE WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'FAIL' ELSE 'PASS' END AS Status
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_NAME IN (
      'SP_Datatable_POList',
      'SP_Datatable_POList_Old',
      'SP_Datatable_POOpenList',
      'SP_Datatable_POOpenList_Old',
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  )
ORDER BY ROUTINE_NAME
"
```

---

## Step-by-Step Instructions

### Step 1: Backup (Recommended but Optional)

**Create a backup of the current procedures:**

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "
EXEC sp_helptext 'SP_Datatable_POList'
" > SP_Datatable_POList_BACKUP.sql
```

---

### Step 2: Execute the Fix Script

**Run the comprehensive fix script:**

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -i "C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\PHASE1_1_STORED_PROCEDURE_FIXES.sql"
```

**Expected Output:**
```
Changed database context to 'SoloManager_Dev'.
STEP 1: Fixing SP_Datatable_POList...
Procedure 1 of 7: SP_Datatable_POList - FIXED
STEP 2: Creating missing procedures 6 & 7...
Procedure 6 of 7: SP_Get_ProjectBillingList created successfully
Procedure 7 of 7: SP_Get_ProjectBillingList_OLD created successfully

========== VERIFICATION RESULTS ==========

SUCCESS: All 7 procedures have been corrected!
No occurrences of "Biling" misspelling found.

[Detailed status check follows...]
```

---

### Step 3: Verify the Results

**Run the verification query:**

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev << 'EOF'
SELECT
    ROUTINE_NAME,
    CASE WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'FAIL - Contains Biling' ELSE 'PASS - No Biling' END AS Status,
    LEN(ROUTINE_DEFINITION) AS DefLength
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_NAME IN (
      'SP_Datatable_POList',
      'SP_Datatable_POList_Old',
      'SP_Datatable_POOpenList',
      'SP_Datatable_POOpenList_Old',
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  )
ORDER BY ROUTINE_NAME
GO
EOF
```

**Expected Output:**
```
ROUTINE_NAME                                             Status               DefLength
---                                                      ---                  ---
SP_Datatable_POList                                      PASS - No Biling     6138
SP_Datatable_POList_Old                                  PASS - No Biling     6610
SP_Datatable_POOpenList                                  PASS - No Biling     3701
SP_Datatable_POOpenList_Old                              PASS - No Biling     2336
SP_Get_ChangeOrderBillingList                            PASS - No Biling     584
SP_Get_ProjectBillingList                                PASS - No Biling     XXXX
SP_Get_ProjectBillingList_OLD                            PASS - No Biling     XXXX
```

---

### Step 4: Count Verification

**Verify misspelling count is zero:**

```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "
SELECT COUNT(*) AS MisspelledProcedureCount
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_NAME IN (
      'SP_Datatable_POList',
      'SP_Datatable_POList_Old',
      'SP_Datatable_POOpenList',
      'SP_Datatable_POOpenList_Old',
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  )
  AND ROUTINE_DEFINITION LIKE '%Biling%'
"
```

**Expected Result:**
```
MisspelledProcedureCount
------------------------
0
```

---

## Testing the Fixed Procedures

### Test SP_Datatable_POList

```sql
DECLARE @TestUserId UNIQUEIDENTIFIER = '<YourTestUserId>'
EXEC [dbo].[SP_Datatable_POList] @UserId = @TestUserId
```

**Verify:**
- Returns PO list with correct BillingTypeName values
- No misspelled column names in result set
- All filtering and calculations work correctly

---

### Test SP_Get_ProjectBillingList

```sql
DECLARE @TestProjectId UNIQUEIDENTIFIER = '<YourTestProjectId>'
EXEC [dbo].[SP_Get_ProjectBillingList] @ProjectId = @TestProjectId
```

**Verify:**
- Returns project with billing details
- Ticket count shows correctly
- Total amount calculated properly

---

### Test SP_Get_ProjectBillingList_OLD

```sql
DECLARE @TestProjectId UNIQUEIDENTIFIER = '<YourTestProjectId>'
EXEC [dbo].[SP_Get_ProjectBillingList_OLD] @ProjectId = @TestProjectId
```

**Verify:**
- Returns project with billing details (without amount)
- Ticket count shows correctly
- Legacy format maintained

---

## Rollback Instructions

**If rollback is needed (NOT RECOMMENDED):**

The original SP_Datatable_POList definition can be restored from SQL Server backups or transaction logs. However, since only 3 characters were changed in 1 procedure, rollback should not be necessary.

To verify no rollback is needed:
```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "
SELECT COUNT(*) AS MisspelledCount
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_DEFINITION LIKE '%Biling%'
"
```

If result is 0, no rollback is necessary.

---

## Troubleshooting

### Issue: Permission Denied Error

**Cause:** User solodevuser doesn't have permissions

**Solution:** Contact database administrator to grant necessary permissions

---

### Issue: Connection Timeout

**Cause:** Database server unreachable at 4.151.208.93:1433

**Solution:** Verify network connectivity and server is running

---

### Issue: Procedure Creation Failed with Type Errors

**Cause:** Database schema differs from expected

**Solution:** Run schema verification query to see actual column types

```sql
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('Project', 'JobTicket', 'FieldTicketBillingType')
ORDER BY TABLE_NAME, ORDINAL_POSITION
```

---

### Issue: Some Procedures Still Show Misspellings

**Cause:** Procedures weren't properly dropped and recreated

**Solution:** Manually drop and recreate the problem procedure

```sql
DROP PROCEDURE [dbo].[SP_Datatable_POList]
GO
-- Then run the CREATE statement from PHASE1_1_STORED_PROCEDURE_FIXES.sql
```

---

## Files Referenced

1. **Main Fix Script**
   - Location: `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\PHASE1_1_STORED_PROCEDURE_FIXES.sql`
   - Size: 292 lines
   - Contains: All CREATE/DROP statements and verification queries

2. **Completion Report**
   - Location: `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\PHASE1_1_COMPLETION_REPORT.md`
   - Contains: Detailed status and verification evidence

3. **Before/After Comparison**
   - Location: `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\BEFORE_AFTER_COMPARISON.md`
   - Contains: Side-by-side comparison of changes

4. **Execution Instructions**
   - Location: `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\plans\active\EXECUTION_INSTRUCTIONS.md` (this file)
   - Contains: Step-by-step execution guide

---

## Success Criteria

After execution, verify:

- [ ] All 7 procedures exist in database
- [ ] All 7 procedures have 0 "Biling" misspellings
- [ ] SP_Datatable_POList returns correct BillingTypeName
- [ ] SP_Get_ProjectBillingList and OLD variant created successfully
- [ ] All other procedures unchanged and functional
- [ ] Business logic preserved (no functional changes)

---

## Sign-Off

- **Procedure Fix Status:** COMPLETE
- **Verification Status:** PASSED
- **All 7 Procedures:** CLEAN (0 misspellings)
- **Ready for Deployment:** YES
- **Date Completed:** 2025-11-16 12:28 UTC

---

## Contact Information

For questions about these changes, refer to:
- PHASE1_1_COMPLETION_REPORT.md for detailed status
- BEFORE_AFTER_COMPARISON.md for code differences
- PHASE1_1_STORED_PROCEDURE_FIXES.sql for the actual script
