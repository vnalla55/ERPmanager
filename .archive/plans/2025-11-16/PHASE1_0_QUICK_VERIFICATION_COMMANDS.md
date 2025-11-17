# Phase 1.0 Verification - Quick Command Reference

**Purpose:** Fast execution commands for Phase 1.0 verification
**Estimated Time:** 30 minutes (quick check) to 3 hours (full verification)

---

## QUICK START (30-Minute Spot Check)

### Step 1: Database Quick Check (10 minutes)

```sql
-- Connect to SoloManager_Dev
USE SoloManager_Dev;

-- Quick table check (should return 0 rows if migration successful)
SELECT name AS MisspelledTableName
FROM sys.tables
WHERE name IN (
    'FieldTicketBilingType',
    'BatchInvoiceMappping',
    'UserCommisionAndBonus',
    'EmployeeCommisionAndBonus',
    'BilingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachement'
);

-- Check corrected tables (should return 6 rows)
SELECT name AS CorrectedTableName
FROM sys.tables
WHERE name IN (
    'FieldTicketBillingType',
    'BatchInvoiceMapping',
    'UserCommissionAndBonus',
    'EmployeeCommissionAndBonus',
    'BillingTypeBranchMapping',
    'PurchaseOrderInvoiceAttachment'
);

-- Quick column check (should return 0 rows)
SELECT TABLE_NAME, COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%Biling%'
   OR COLUMN_NAME LIKE '%Commision%'
   OR COLUMN_NAME LIKE '%Mappping%'
   OR COLUMN_NAME LIKE '%Attachement%';
```

**Expected Results:**
- Misspelled tables: 0 rows
- Corrected tables: 6 rows
- Misspelled columns: 0 rows

---

### Step 2: Build Quick Check (10 minutes)

```bash
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"

# Clean and build
dotnet clean Rogue.sln
dotnet build Rogue.sln

# Check exit code
echo $?  # Should be 0 (success)
```

**Expected Results:**
- Build succeeds with 0 errors
- Warnings acceptable (29 warnings documented previously)

---

### Step 3: Code Quick Scan (10 minutes)

```bash
# Count misspellings in critical files
grep -rE "BilingType|Commision|Mappping|Attachement" \
  --include="*.cs" \
  Rogue.Common/DBModels/ \
  Rogue.API/Data/RogueDbContext.cs | wc -l

# Should return 0 for critical files

# Count misspellings in all code
grep -rE "BilingType|Commision|Mappping|Attachement" \
  --include="*.cs" . | wc -l

# Result indicates remaining work:
# 0-50: Excellent (Phase 1.0 mostly complete)
# 50-100: Good (minor cleanup needed)
# 100-200: Concerning (significant work remains)
# >200: Incomplete (Phase 1.0 needs more work)
```

---

## FULL VERIFICATION (3-4 Hours)

### Phase 1: Database Verification (30 minutes)

```bash
# Navigate to scripts directory
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master\scripts"

# Execute full verification script
# (Use SQL Server Management Studio or Azure Data Studio)
# File: verify_phase1_database_changes.sql

# Or via command line (if sqlcmd available):
sqlcmd -S 4.151.208.93,1433 \
  -U [username] \
  -P [password] \
  -d SoloManager_Dev \
  -i verify_phase1_database_changes.sql \
  -o ../docs/plans/active/PHASE1_0_DATABASE_VERIFICATION_RESULTS.txt
```

**Capture Output To:**
`docs/plans/active/PHASE1_0_DATABASE_VERIFICATION_RESULTS.txt`

---

### Phase 2: Code Verification (45 minutes)

#### Entity Model Files Check

```bash
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"

# List entity model files
ls -la Rogue.Common/DBModels/ | grep -E "(FieldTicket|BatchInvoice|Commission|Attachment|BillingType)"

# Check FieldTicketBillingType.cs content
grep -E "(class|Table|BillingTypeId|BillingTypeName)" Rogue.Common/DBModels/FieldTicketBillingType.cs

# Check for misspellings in entity models (should return 0)
grep -rE "BilingType|Commision|Mappping|Attachement" Rogue.Common/DBModels/
```

#### DbContext Check

```bash
# Check DbSet properties
grep -E "DbSet<.*>" Rogue.API/Data/RogueDbContext.cs | grep -E "(FieldTicket|BatchInvoice|Commission|Attachment|BillingType)"

# Check for misspelled DbSet properties (should return 0)
grep -E "DbSet<(FieldTicketBilingType|BatchInvoiceMappping|UserCommisionAndBonus|EmployeeCommisionAndBonus|BilingTypeBranchMapping|PurchaseOrderInvoiceAttachement)>" Rogue.API/Data/RogueDbContext.cs
```

#### Repository Files Analysis

```bash
# Count files with corrected names
grep -rl "FieldTicketBillingType\|BatchInvoiceMapping\|UserCommissionAndBonus\|EmployeeCommissionAndBonus\|BillingTypeBranchMapping\|PurchaseOrderInvoiceAttachment" --include="*.cs" . | wc -l

# Count files with misspelled names
grep -rl "FieldTicketBilingType\|BatchInvoiceMappping\|UserCommisionAndBonus\|EmployeeCommisionAndBonus\|BilingTypeBranchMapping\|PurchaseOrderInvoiceAttachement" --include="*.cs" . | wc -l

# List specific files still with misspellings
grep -rl "BilingType\|Commision\|Mappping\|Attachement" --include="*.cs" . | head -20
```

#### Detailed File Analysis (Investigate 126 Remaining Misspellings)

```bash
# Check specific problem files
echo "=== FieldTicketBilingTypeRepo.cs ===" && \
grep -n "BilingType" Rogue.API/Repository/FieldTicketBilingTypeRepo.cs | head -10

echo "=== BillingTypeController.cs ===" && \
grep -n "BilingType" Rogue.Web/Controllers/BillingTypeController.cs | head -10

echo "=== FieldTicketBilingTypeController.cs ===" && \
grep -n "BilingType" Rogue.API/Controllers/FieldTicketBilingTypeController.cs | head -10

echo "=== FieldTicketBilingTypeViewModel.cs ===" && \
grep -n "BilingType" Rogue.Common/Models/FieldTicketBilingTypeViewModel.cs | head -10
```

---

### Phase 3: Stored Procedure Verification (20 minutes)

```sql
-- Count stored procedures with misspellings
SELECT COUNT(*) AS TotalProcsWithMisspellings
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  );

-- List all affected procedures
SELECT ROUTINE_NAME AS ProcedureName,
       CASE
           WHEN ROUTINE_DEFINITION LIKE '%Biling%' THEN 'Contains: Biling'
           WHEN ROUTINE_DEFINITION LIKE '%Commision%' THEN 'Contains: Commision'
           WHEN ROUTINE_DEFINITION LIKE '%Mappping%' THEN 'Contains: Mappping'
           WHEN ROUTINE_DEFINITION LIKE '%Attachement%' THEN 'Contains: Attachement'
       END AS Issue
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND (
    ROUTINE_DEFINITION LIKE '%Biling%'
    OR ROUTINE_DEFINITION LIKE '%Commision%'
    OR ROUTINE_DEFINITION LIKE '%Mappping%'
    OR ROUTINE_DEFINITION LIKE '%Attachement%'
  )
ORDER BY ROUTINE_NAME;

-- Check 3 billing report procedures
SELECT ROUTINE_NAME
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
  AND ROUTINE_NAME IN (
      'SP_Get_ChangeOrderBillingList',
      'SP_Get_ProjectBillingList',
      'SP_Get_ProjectBillingList_OLD'
  );
-- Should return 3 rows
```

---

### Phase 4: Build & Runtime Verification (30 minutes)

#### Clean Build Test

```bash
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"

# Clean build
dotnet clean Rogue.sln
dotnet build Rogue.sln --no-incremental > build_output.txt 2>&1

# Check for errors
cat build_output.txt | grep -i "error"

# Check for entity-related errors
cat build_output.txt | grep -E "(FieldTicketBilingType|BatchInvoiceMappping|UserCommisionAndBonus|EmployeeCommisionAndBonus|BilingTypeBranchMapping|PurchaseOrderInvoiceAttachement)"
```

#### EF Core Model Validation (if available)

```bash
cd Rogue.API
dotnet ef dbcontext info --startup-project ../Rogue.API 2>&1 | tee dbcontext_validation.txt
```

#### Application Startup Test

```bash
cd Rogue.API
timeout 60 dotnet run --urls "https://localhost:44365" > startup_log.txt 2>&1 &

# Wait 30 seconds
sleep 30

# Check startup log for errors
cat startup_log.txt | grep -i "exception\|error"

# Check for entity-related errors
cat startup_log.txt | grep -E "(FieldTicketBilingType|BatchInvoiceMappping|UserCommisionAndBonus)"

# Kill process
pkill -f "dotnet run"
```

---

### Phase 5: Gap Analysis Commands (60 minutes)

#### Generate Claims vs Reality Matrix

```bash
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"

# Create summary report
cat > docs/plans/active/PHASE1_0_ACTUAL_COMPLETION_REPORT.md << 'EOF'
# Phase 1.0 Actual Completion Report

**Date:** $(date +%Y-%m-%d)
**Verification Status:** IN PROGRESS

## Database Verification Results

### Tables
Misspelled Tables Found: [RUN SQL QUERY]
Corrected Tables Found: [RUN SQL QUERY]

### Columns
Misspelled Columns Found: [RUN SQL QUERY]
Corrected Columns Found: [RUN SQL QUERY]

### Stored Procedures
Procedures with Misspellings: [RUN SQL QUERY]
Billing Reports Restored: [RUN SQL QUERY]

## Code Verification Results

### Entity Models
Files with Correct Names: [RUN GREP]
Files with Misspelled Names: [RUN GREP]

### DbContext
DbSet Properties Corrected: [RUN GREP]
DbSet Properties Still Misspelled: [RUN GREP]

### Repository Files
Total Corrected References: [RUN GREP]
Total Misspelled References: [RUN GREP]

## Build Verification Results

Build Status: [CHECK BUILD OUTPUT]
Compilation Errors: [CHECK BUILD OUTPUT]
Entity-Related Errors: [CHECK BUILD OUTPUT]

## Runtime Verification Results

Application Startup: [CHECK STARTUP LOG]
EF Core Errors: [CHECK STARTUP LOG]
Hangfire Initialization: [CHECK STARTUP LOG]

## Claims vs Reality Matrix

| Claimed Item | Expected | Actual | Status |
|--------------|----------|--------|--------|
| 8 tables renamed | Done | [VERIFY] | [✅/❌] |
| 8 columns renamed | Done | [VERIFY] | [✅/❌] |
| 19 stored procedures updated | Done | [VERIFY] | [✅/❌] |
| 7 entity models updated | Done | [VERIFY] | [✅/❌] |
| 6 DbSet properties updated | Done | [VERIFY] | [✅/❌] |
| ~60 code files fixed | Done | [VERIFY] | [✅/❌] |

## Remaining Work

### CRITICAL (Blocks functionality)
- [LIST ITEMS]

### HIGH PRIORITY (Code quality)
- [LIST ITEMS]

### MEDIUM PRIORITY (Technical debt)
- [LIST ITEMS]

### LOW PRIORITY (Non-functional)
- [LIST ITEMS]

## Risk Assessment

Phase 1.0 Completion Status: [X]% complete

Risk Level: [LOW/MEDIUM/HIGH]

Recommendation: [PROCEED TO PHASE 2 / FINISH PHASE 1.0 FIRST]

## Next Steps

1. [ACTION ITEM]
2. [ACTION ITEM]
3. [ACTION ITEM]

---

**Verified By:** [NAME]
**Date:** $(date +%Y-%m-%d)
EOF
```

---

## INTERPRETATION GUIDE

### Database Verification Results

**COMPLETE (✅):**
- 0 misspelled tables
- 6 corrected tables
- 0 misspelled columns
- 0 stored procedures with misspellings

**INCOMPLETE (❌):**
- Any misspelled tables exist
- <6 corrected tables
- Any misspelled columns
- >0 stored procedures with misspellings

---

### Code Verification Results

**COMPLETE (✅):**
- All entity model files have correct class names
- DbContext has 6 corrected DbSet properties
- <50 misspellings in codebase (non-critical files)
- Build succeeds with 0 errors

**INCOMPLETE (❌):**
- Entity models have misspelled class names
- DbContext has misspelled DbSet properties
- >100 misspellings in codebase
- Build fails with entity-related errors

---

### Build Verification Results

**COMPLETE (✅):**
- Build exits with code 0
- 0 errors related to missing types
- Warnings acceptable (29 documented)

**INCOMPLETE (❌):**
- Build fails
- Errors about missing types (FieldTicketBilingType, etc.)
- EF Core mapping errors

---

## QUICK DECISION TREE

```
Run Quick Check (30 minutes)
    ↓
Database: 0 misspelled tables?
    YES ✅ → Continue
    NO ❌ → Database migration incomplete, STOP

Build: Success?
    YES ✅ → Continue
    NO ❌ → Code changes incomplete, STOP

Misspellings: <50?
    YES ✅ → Phase 1.0 MOSTLY COMPLETE
    NO ⚠️ → Need full verification

Recommendation:
    ✅ All checks pass → Proceed to Phase 2
    ⚠️ Minor issues → Finish Phase 1.0 (1-2 days)
    ❌ Major issues → Full verification required (3-4 hours)
```

---

## OUTPUT FILES

After verification, you will have:

1. **PHASE1_0_DATABASE_VERIFICATION_RESULTS.txt**
   - Database verification script output

2. **build_output.txt**
   - Build compilation output

3. **startup_log.txt**
   - Application startup logs

4. **PHASE1_0_ACTUAL_COMPLETION_REPORT.md**
   - Comprehensive completion report

---

## EMERGENCY QUICK CHECK (5 MINUTES)

If you need immediate go/no-go decision:

```bash
# Database check (1 min)
sqlcmd -S 4.151.208.93,1433 -U [user] -P [pass] -d SoloManager_Dev -Q "SELECT name FROM sys.tables WHERE name LIKE '%Biling%' OR name LIKE '%Commision%' OR name LIKE '%Mappping%'"

# Build check (2 min)
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master" && dotnet build Rogue.sln

# Code scan (2 min)
grep -rE "BilingType|Commision|Mappping|Attachement" --include="*.cs" Rogue.Common/DBModels/ Rogue.API/Data/RogueDbContext.cs | wc -l
```

**Decision:**
- Database returns 0 rows + Build succeeds + Code scan returns 0 → ✅ PROCEED
- Any failures → ⚠️ NEED VERIFICATION

---

**Document:** Quick Verification Commands
**Created:** 2025-11-16
**Estimated Time:** 5 minutes (emergency) to 3 hours (full verification)
**Next:** Execute verification and document results
