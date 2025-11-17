# Deletion/Drop Approval Protocol (MANDATORY - NO EXCEPTIONS)

**Last Updated:** 2025-11-17
**Effective Date:** 2025-11-15 (Added after accidental deletion of 3 production stored procedures)

---

## ABSOLUTE RULE: NO DELETIONS WITHOUT EXPLICIT USER APPROVAL

**ANY operation that deletes, drops, or removes ANYTHING requires explicit user approval BEFORE execution:**

---

## Database Operations Requiring Approval

- ❌ `DROP TABLE`
- ❌ `DROP PROCEDURE` / `DROP FUNCTION` / `DROP VIEW`
- ❌ `DROP INDEX`
- ❌ `DROP CONSTRAINT`
- ❌ `DELETE FROM` (bulk deletes)
- ❌ `TRUNCATE TABLE`
- ❌ Any `sp_rename` that could break references

---

## Code/File Operations Requiring Approval

- ❌ Deleting files (even if "unused" or "deprecated")
- ❌ Removing classes/interfaces
- ❌ Removing methods/properties from public APIs
- ❌ Removing NuGet packages
- ❌ Removing configuration settings
- ❌ Removing environment variables

---

## Git Operations Requiring Approval

- ❌ `git reset --hard`
- ❌ `git clean -fd`
- ❌ `git rebase` with destructive flags
- ❌ Force pushing (`git push --force`)

---

## MANDATORY WORKFLOW FOR DELETIONS

### STEP 1: STOP - Identify deletion operation

```markdown
🛑 DELETION DETECTED: About to DROP PROCEDURE SP_Get_ProjectBillingList
```

### STEP 2: DOCUMENT - What will be deleted and impact

```markdown
**What:** SP_Get_ProjectBillingList stored procedure
**Where:** SoloManager_Dev database
**Used By:**
  - ChangeOrderRequestRepo.cs (line 6256)
  - ProjectRepo.cs (line 9289)
**Impact:** C# code will fail at runtime if procedure is deleted
**Backup Status:** Procedure definition backed up to [location]
```

### STEP 3: ASK - Get explicit user approval

```markdown
⚠️ DELETION APPROVAL REQUIRED

I need to DROP the following database object:
- SP_Get_ProjectBillingList

**Reason:** To recreate with fixed column names

**Risk:** If recreation fails, C# code will break

**Backup:** Procedure definition saved to scripts/backup/

**Do you approve this deletion?**
- Type "yes delete" to proceed
- Type "no" to cancel
```

### STEP 4: VERIFY - After user approves, execute with verification

```sql
-- BEFORE deletion
BEGIN TRANSACTION;

-- Save definition to backup
DECLARE @ProcDef NVARCHAR(MAX);
SELECT @ProcDef = OBJECT_DEFINITION(OBJECT_ID('SP_Get_ProjectBillingList'));
-- Save @ProcDef to backup file

-- Execute deletion
DROP PROCEDURE SP_Get_ProjectBillingList;

-- VERIFY recreation will succeed BEFORE committing
-- Test the new procedure definition
EXEC sp_executesql @NewProcDef;

-- If success, commit
COMMIT TRANSACTION;

-- If failure, ROLLBACK (procedure restored automatically)
ROLLBACK TRANSACTION;
```

### STEP 5: DOCUMENT - Record what was deleted and restored

```markdown
**Deletion Log Entry:**
- **Date:** 2025-11-15 14:30:00
- **Object:** SP_Get_ProjectBillingList
- **Reason:** Fix column name (BilingTypeId → BillingTypeId)
- **Approved By:** User (explicit "yes delete" confirmation)
- **Backup Location:** scripts/backup/SP_Get_ProjectBillingList_2025-11-15.sql
- **Status:** ✅ Deleted and recreated successfully
```

---

## TRIPLE-CHECK WORKFLOW (Mandatory for ALL Changes)

**Before ANY execution, run this workflow:**

### Agent 1: Documentation Agent
- Documents exactly what will be done
- Lists all files/database objects affected
- Identifies all dependencies
- Creates rollback plan

### Agent 2: Verification Agent
- Reviews Agent 1's documentation
- Checks for missed dependencies
- Verifies backup exists
- Confirms rollback plan is valid

### Agent 3: Main Execution Agent
- Executes ONLY after Agents 1 & 2 complete
- Follows documented plan exactly
- Documents actual results
- Compares expected vs actual

### User Approval Required
- After Agent 1 & 2 reports complete
- User reviews and approves/modifies/cancels
- Execution proceeds ONLY after explicit "proceed" command

---

## EXAMPLES OF WHAT WENT WRONG (Learn From Mistakes)

### ❌ MISTAKE: Deleted 3 stored procedures without approval (2025-11-15)

```sql
-- What I did wrong:
DROP PROCEDURE SP_Get_ChangeOrderBillingList;  -- ❌ No approval
DROP PROCEDURE SP_Get_ProjectBillingList;       -- ❌ No approval
DROP PROCEDURE SP_Get_ProjectBillingList_OLD;   -- ❌ No approval

EXEC sp_executesql @UpdatedDef;  -- ❌ Failed, procedures now GONE
```

### ✅ CORRECT APPROACH:

```markdown
🛑 DELETION APPROVAL REQUIRED

**Procedures to modify:**
1. SP_Get_ChangeOrderBillingList
2. SP_Get_ProjectBillingList
3. SP_Get_ProjectBillingList_OLD

**Method:** DROP and recreate with fixed column names

**Risk:** If recreation fails, procedures will be deleted permanently

**Mitigation:**
1. Backup all 3 procedure definitions
2. Use transaction wrapper
3. Test recreation BEFORE dropping
4. Rollback if any failure

**Backup files:**
- scripts/backup/SP_Get_ChangeOrderBillingList_2025-11-15.sql
- scripts/backup/SP_Get_ProjectBillingList_2025-11-15.sql
- scripts/backup/SP_Get_ProjectBillingList_OLD_2025-11-15.sql

**Do you approve this deletion?** (yes delete / no)
```

---

## EMERGENCY RECOVERY PROCEDURES

**IF deletion happens without approval:**

1. **STOP ALL EXECUTION IMMEDIATELY**
2. **Inform user of mistake**
3. **Document what was deleted**
4. **Present recovery options:**
   - Restore from database backup
   - Restore from Git (if tracked)
   - Restore from backup files (if created)
   - Manual recreation (last resort)
5. **Wait for user decision**
6. **Execute recovery with full documentation**

---

## CONSEQUENCES FOR VIOLATION

**IF this protocol is violated:**
- ⚠️ Session must be paused for review
- ⚠️ User must approve continuation
- ⚠️ All work since violation must be reviewed
- ⚠️ Rollback may be required

**This protocol exists because:**
- Production data is irreplaceable
- Business operations depend on database objects
- Deletions can cause catastrophic failures
- Recovery is time-consuming and risky

**REMEMBER: When in doubt, ASK. Never assume deletion is safe.**

---

**Related Documentation:**
- [Execution Protocols](./execution-protocols.md)
- [Verification Workflow](./verification-workflow.md)
- [Error-Specialist Mapping](../specialists/error-specialist-mapping.md)
