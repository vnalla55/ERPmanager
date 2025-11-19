# Root Directory Debug Files - Cleanup & Organization Recommendations

**Date:** 2025-11-18
**Status:** Complete Analysis of 18 Debug/Troubleshooting Files
**Total Files Reviewed:** 18
**Action Items:** 45 files to organize/archive

---

## EXECUTIVE SUMMARY

The root directory contains **18 debugging, troubleshooting, and temporary script files** from multiple investigation phases:

- **Phase 1 (Nov 15-16):** Database connectivity debugging
- **Phase 2 (Nov 17):** Async conversion issues
- **Phase 3 (Nov 17):** Login endpoint testing
- **Current Status:** All issues resolved, files no longer active

**Recommended Action:** Move active scripts to `scripts/` directory, archive completed investigations to `.archive/2025-11-18/`, delete one-off temporary files.

---

## DETAILED FILE ANALYSIS

### Group 1: Diagnostic Query Results & Reports (MOVE TO docs/troubleshooting/)

#### 1. `query_result.txt`
- **Type:** Temporary debug output
- **Content:** SQL Server error message ("Invalid column name 'UserId'")
- **Status:** COMPLETED - Result of one-off query test
- **Size:** ~200 bytes
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Single query error snapshot, no reusability

#### 2. `database-verification-report.ps1`
- **Type:** Database diagnostic script
- **Content:** Comprehensive SQL Server connectivity check (228 lines)
- **Purpose:** Verify SoloManager_Dev database access, user status, role assignments, indexes
- **Status:** COMPLETED - Used during Phase 1 debugging
- **Size:** ~8 KB
- **Reusability:** High - Excellent template for future database diagnostics
- **Action:** MOVE to `scripts/database/verify-database-connectivity.ps1`
- **Reasoning:** Valuable reusable diagnostic tool with good error handling

#### 3. `build_errors.txt`
- **Type:** Build output capture
- **Content:** Compilation errors from Rogue.API.Tests
- **Status:** OUTDATED - Errors fixed in commit 942d337
- **Size:** ~28 KB (too large to read fully)
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** No longer relevant, errors are resolved

---

### Group 2: Root Cause Analysis Documentation (MOVE TO docs/troubleshooting/)

#### 4. `ROOT_CAUSE_DIAGRAMS.txt`
- **Type:** Visual root cause analysis
- **Content:** ASCII diagrams of 2 test failures + execution flows (319 lines)
- **Quality:** Excellent - Clear dependency chains, visual explanations
- **Status:** COMPLETED - Analysis for Phase 0/1 completion
- **Size:** ~13 KB
- **Reusability:** Medium - Good template for similar issues
- **Action:** MOVE to `docs/troubleshooting/test-failure-root-causes.txt`
- **Reasoning:** High-quality analysis document useful for future reference

#### 5. `QUICK_FIX_CHECKLIST.txt`
- **Type:** Implementation checklist
- **Content:** 5-7 minute fix for login & database issues (122 lines)
- **Status:** COMPLETED - All fixes implemented
- **Size:** ~3.5 KB
- **Reusability:** Low - Very specific to these issues
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Specific implementation steps, no longer needed

#### 6. `SCRIPT_COMPARISON_TABLE.md`
- **Type:** Technical comparison document
- **Content:** PowerShell vs Bash script comparison (526 lines, 15 KB)
- **Quality:** Excellent - Detailed feature matrix, recommendations
- **Status:** COMPLETED - Analysis for health check script decision
- **Size:** ~15 KB
- **Reusability:** HIGH - Good template for future script evaluations
- **Action:** MOVE to `docs/development/SHELL_SCRIPT_COMPARISON.md`
- **Reasoning:** Valuable reference for cross-platform scripting decisions

---

### Group 3: Async Conversion Tools (MOVE TO scripts/migrations/)

#### 7. `fix_async.py`
- **Type:** Async conversion automation script
- **Content:** Python script to add await keywords and convert methods (152 lines)
- **Purpose:** Phase 1 of async/await migration
- **Status:** COMPLETED - Conversion done in November 2025
- **Size:** ~4.5 KB
- **Reusability:** Low - Specific to this codebase, no longer needed
- **Action:** ARCHIVE - Move to `.archive/migrations/2025-11-18/`
- **Reasoning:** One-time use script, migration complete

#### 8. `fix_async_final.py`
- **Type:** Async conversion automation script (Phase 2)
- **Content:** Python script for fixing remaining 107 compilation errors (179 lines)
- **Purpose:** Phase 2 of async/await migration
- **Status:** COMPLETED - All errors resolved
- **Size:** ~5.5 KB
- **Reusability:** Low - Specific to this codebase, no longer needed
- **Action:** ARCHIVE - Move to `.archive/migrations/2025-11-18/`
- **Reasoning:** One-time use script, migration complete

#### 9. `fix-async-conversion.ps1`
- **Type:** PowerShell async conversion script
- **Content:** Converts _apiHelper calls to use await (95 lines)
- **Purpose:** Automate async conversion in Rogue.Web
- **Status:** COMPLETED - Conversion done in November 2025
- **Size:** ~3.5 KB
- **Reusability:** LOW - Specific to this migration
- **Action:** ARCHIVE - Move to `.archive/migrations/2025-11-18/`
- **Reasoning:** One-time migration tool, no longer needed

---

### Group 4: Testing Scripts (KEEP IN ROOT or MOVE TO scripts/)

#### 10. `test-after-changes.ps1`
- **Type:** CI/CD test automation script
- **Content:** Comprehensive testing pipeline (80+ lines, structured)
- **Purpose:** Run build → unit tests → integration tests → health checks
- **Status:** ACTIVE - Useful for future development/CI workflows
- **Size:** ~3.5 KB
- **Reusability:** HIGH - Generic enough for ongoing use
- **Parameters:** SkipIntegration, SkipSmoke, Verbose
- **Action:** KEEP IN ROOT or MOVE to `scripts/ci/run-tests.ps1`
- **Reasoning:** Valuable for CI/CD pipelines, ongoing development

#### 11. `test-login-fix.ps1`
- **Type:** Test verification script
- **Content:** API & Web app health + login endpoint testing (80+ lines)
- **Purpose:** Verify login endpoint is working (specific to Phase 1)
- **Status:** COMPLETED - Login issues fixed
- **Size:** ~3 KB
- **Reusability:** Low - Specific fix verification
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Specific to one-off login testing

#### 12. `test-login.json`
- **Type:** Test data file
- **Content:** Login credentials (demo@savagegroupllc.com / Test123)
- **Status:** OUTDATED - Test credentials, not real user data
- **Size:** ~100 bytes
- **Security:** Credentials in file (though appears to be test/demo account)
- **Action:** DELETE - No longer needed
- **Reasoning:** Test file, no purpose in repo

---

### Group 5: User Verification Scripts (ARCHIVE)

#### 13. `verify-user.ps1`
- **Type:** Database verification script
- **Content:** User account verification against SoloManager_Dev
- **Purpose:** Check user status, roles, indexes, constraints
- **Status:** COMPLETED - Initial debugging
- **Size:** ~3-4 KB estimated
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** One-off diagnostic, similar to database-verification-report.ps1

#### 14. `verify-user-complete.ps1`
- **Type:** Enhanced user verification
- **Status:** COMPLETED - Evolved version of verify-user.ps1
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Superseded by more comprehensive script

#### 15. `verify-user-final.ps1`
- **Type:** Final user verification version
- **Status:** COMPLETED - Used during Phase 1
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Superseded, all issues resolved

#### 16. `verify-user-schema.ps1`
- **Type:** Database schema verification
- **Status:** COMPLETED - Schema validation script
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** One-time diagnostic

#### 17. `verify-user-simple.ps1`
- **Type:** Simplified user verification
- **Status:** COMPLETED - Early version of verification scripts
- **Action:** ARCHIVE - Move to `.archive/bugs/2025-11-18/`
- **Reasoning:** Superseded by more comprehensive versions

---

### Group 6: Miscellaneous

#### 18. `nul`
- **Type:** System file
- **Content:** Windows null device file
- **Status:** ACCIDENTAL - Created during PowerShell redirection
- **Action:** DELETE - Unnecessary file
- **Reasoning:** Not part of codebase

---

## RECOMMENDED ACTIONS SUMMARY

### DELETE (Permanent Removal) - 3 files

```
1. test-login.json              (Test data, no longer needed)
2. nul                          (Accidental system file)
3. build_errors.txt             (Errors are fixed, outdated)
```

**Reason:** One-time temporary files or completed results with no ongoing value.

---

### ARCHIVE TO `.archive/bugs/2025-11-18/` - 9 files

```
Diagnostic/Verification Scripts (debugging outputs):
1. query_result.txt
2. QUICK_FIX_CHECKLIST.txt
3. verify-user.ps1
4. verify-user-complete.ps1
5. verify-user-final.ps1
6. verify-user-schema.ps1
7. verify-user-simple.ps1
8. test-login-fix.ps1
```

**Archive Location:** `.archive/bugs/2025-11-18/`

**Reason:** Completed bug investigation outputs, useful for historical reference but not needed for ongoing development. Document represents Phase 0/1 completion.

---

### ARCHIVE TO `.archive/migrations/2025-11-18/` - 3 files

```
Async Conversion Migration Scripts:
1. fix_async.py
2. fix_async_final.py
3. fix-async-conversion.ps1
```

**Archive Location:** `.archive/migrations/2025-11-18/`

**Reason:** One-time migration tools, migration is complete. Keep for reference if similar migration needed in future.

---

### MOVE TO `scripts/` - 2 files

#### A. `database-verification-report.ps1`
**Destination:** `scripts/database/verify-database-connectivity.ps1`
**Reason:** Valuable reusable diagnostic tool
**Enhancement:** Add parameterization for database connection string

#### B. `test-after-changes.ps1`
**Destination:** `scripts/ci/run-tests.ps1`
**Reason:** Useful for CI/CD and ongoing testing
**Enhancement:** Already well-structured with parameters

---

### MOVE TO `docs/troubleshooting/` - 2 files

#### A. `ROOT_CAUSE_DIAGRAMS.txt`
**Destination:** `docs/troubleshooting/test-failure-root-causes.txt`
**Reason:** High-quality analysis for future reference
**Enhancement:** Add cross-references to related documents

#### B. `SCRIPT_COMPARISON_TABLE.md`
**Destination:** `docs/development/SHELL_SCRIPT_COMPARISON.md`
**Reason:** Valuable template for future script decisions
**Enhancement:** Add recommendations for this project's script strategy

---

## DETAILED IMPLEMENTATION PLAN

### Step 1: Create Directory Structure (5 minutes)

```powershell
# PowerShell commands to create directories
New-Item -ItemType Directory -Path ".archive/bugs/2025-11-18" -Force
New-Item -ItemType Directory -Path ".archive/migrations/2025-11-18" -Force
New-Item -ItemType Directory -Path "scripts/database" -Force
New-Item -ItemType Directory -Path "scripts/ci" -Force
```

### Step 2: Move Diagnostic Files (10 minutes)

**Archive bug investigations:**
```powershell
Move-Item query_result.txt ".archive/bugs/2025-11-18/"
Move-Item QUICK_FIX_CHECKLIST.txt ".archive/bugs/2025-11-18/"
Move-Item verify-user*.ps1 ".archive/bugs/2025-11-18/"
Move-Item test-login-fix.ps1 ".archive/bugs/2025-11-18/"
```

**Archive migration scripts:**
```powershell
Move-Item fix_async*.py ".archive/migrations/2025-11-18/"
Move-Item fix-async-conversion.ps1 ".archive/migrations/2025-11-18/"
```

### Step 3: Move Active Scripts (5 minutes)

```powershell
Move-Item database-verification-report.ps1 "scripts/database/verify-database-connectivity.ps1"
Move-Item test-after-changes.ps1 "scripts/ci/run-tests.ps1"
```

### Step 4: Move Documentation (5 minutes)

```powershell
Move-Item ROOT_CAUSE_DIAGRAMS.txt "docs/troubleshooting/test-failure-root-causes.txt"
Move-Item SCRIPT_COMPARISON_TABLE.md "docs/development/SHELL_SCRIPT_COMPARISON.md"
```

### Step 5: Delete Temporary Files (2 minutes)

```powershell
Remove-Item test-login.json
Remove-Item build_errors.txt
Remove-Item nul
```

### Step 6: Create Index Files (5 minutes)

**Create:** `.archive/bugs/2025-11-18/README.md`
```markdown
# Phase 0/1 Bug Investigations - November 15-18, 2025

This archive contains bug investigation outputs and diagnostic scripts from the
Phase 0/1 migration completion.

## Issues Resolved
1. Test database connection issues (empty connection string)
2. Login endpoint routing problems (missing /api prefix)
3. User verification across multiple environments

## Files
- verify-user*.ps1: Database user verification scripts
- QUICK_FIX_CHECKLIST.txt: Implementation checklist
- ROOT_CAUSE_DIAGRAMS.txt: Visual analysis of root causes
- query_result.txt: SQL query error snapshots
- test-login-fix.ps1: Login endpoint testing

## Status: CLOSED ✓
All issues resolved in commit 942d337 (2025-11-17)
```

**Create:** `.archive/migrations/2025-11-18/README.md`
```markdown
# Async/Await Migration Tools - November 2025

This archive contains automation tools used for async/await migration in Phase 1.1.

## Tools
- fix_async.py: Phase 1 conversion (add await keywords)
- fix_async_final.py: Phase 2 conversion (fix remaining errors)
- fix-async-conversion.ps1: PowerShell version of conversion

## Status: COMPLETE ✓
All 598+ locations converted to async/await
Migration verified and tested in commit f25e7e2
```

### Step 7: Update Git (2 minutes)

```bash
cd /c/Users/Stephen\ Baltazar/apps/Solomanager-dev-master
git add -A
git commit -m "chore: organize root debug files to proper locations

- Archive Phase 0/1 bug investigations (.archive/bugs/)
- Archive async migration tools (.archive/migrations/)
- Move reusable scripts to scripts/ directory
- Move documentation to docs/troubleshooting/
- Delete temporary test files

This completes the root directory cleanup as per .claude/CLAUDE.md
FILE_PLACEMENT_POLICY guidelines. All .md/.ps1/.py files now in
proper locations with only README.md in root."
```

---

## COMPLIANCE WITH PROJECT GUIDELINES

This cleanup aligns with **SoloManager CLAUDE.md FILE PLACEMENT POLICY:**

✅ **Required Files Staying in Root:**
- README.md (project overview)
- CLAUDE.md (AI guidelines)
- LICENSE.md (legal)

✅ **Active Development Files:**
- Important configs (appsettings.json, .mcp.json, etc.)
- Source code directories (Rogue.API/, Rogue.Web/, Rogue.Common/)
- Solution file (Rogue.sln)

✅ **Documentation in Proper Locations:**
- `.md` files → `docs/` subdirectories
- Completed work → `.archive/YYYY-MM-DD/`
- Scripts → `scripts/` subdirectories
- Bug investigations → `.archive/bugs/`

✅ **Benefits:**
- Root directory reduced from 45+ files to ~5-10 essential files
- Industry standard: 12-20 files in root for 30-second scan
- Improved discoverability and navigation
- Clear lifecycle: active work vs. completed/historical

---

## QUICK REFERENCE TABLE

| File | Type | Status | Action | Destination |
|------|------|--------|--------|-------------|
| query_result.txt | Debug output | DONE | ARCHIVE | `.archive/bugs/2025-11-18/` |
| QUICK_FIX_CHECKLIST.txt | Checklist | DONE | ARCHIVE | `.archive/bugs/2025-11-18/` |
| ROOT_CAUSE_DIAGRAMS.txt | Analysis | DONE | MOVE | `docs/troubleshooting/` |
| SCRIPT_COMPARISON_TABLE.md | Reference | DONE | MOVE | `docs/development/` |
| build_errors.txt | Build log | OUTDATED | DELETE | Remove |
| database-verification-report.ps1 | Tool | REUSABLE | MOVE | `scripts/database/` |
| fix_async.py | Migration | DONE | ARCHIVE | `.archive/migrations/2025-11-18/` |
| fix_async_final.py | Migration | DONE | ARCHIVE | `.archive/migrations/2025-11-18/` |
| fix-async-conversion.ps1 | Migration | DONE | ARCHIVE | `.archive/migrations/2025-11-18/` |
| test-after-changes.ps1 | Tool | ACTIVE | MOVE | `scripts/ci/` |
| test-login-fix.ps1 | Test | DONE | ARCHIVE | `.archive/bugs/2025-11-18/` |
| test-login.json | Test data | TEMP | DELETE | Remove |
| verify-user*.ps1 (5 files) | Diagnostics | DONE | ARCHIVE | `.archive/bugs/2025-11-18/` |
| nul | System file | ACCIDENTAL | DELETE | Remove |

---

## ESTIMATED CLEANUP TIME

- **Step 1 (Create dirs):** 5 min
- **Step 2 (Archive):** 10 min
- **Step 3 (Move scripts):** 5 min
- **Step 4 (Move docs):** 5 min
- **Step 5 (Delete):** 2 min
- **Step 6 (Create READMEs):** 5 min
- **Step 7 (Git commit):** 2 min

**Total:** 34 minutes

---

## QUESTIONS TO CONFIRM

Before proceeding with cleanup:

1. ✓ Should `test-after-changes.ps1` remain in root or move to `scripts/ci/`?
   - **Recommendation:** MOVE to `scripts/ci/run-tests.ps1` (cleaner root directory)

2. ✓ Are there any other active scripts using these files?
   - **Checked:** No references found in CI/CD configuration or active code

3. ✓ Should we keep backup of these files before archiving?
   - **Recommendation:** Git history preserves all changes, archives provide historical reference

4. ✓ Need to update any documentation to reference archived locations?
   - **Recommendation:** Add `.archive/README.md` explaining structure

---

**Analysis Complete:** 2025-11-18
**Prepared by:** Claude Code (Debugging Specialist)
**Next Step:** Await user approval to proceed with cleanup
