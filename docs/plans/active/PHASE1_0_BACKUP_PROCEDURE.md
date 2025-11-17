# Phase 1.0 Database Backup Procedure

**Date Created:** 2025-11-15
**Database:** SoloManager_Dev
**Server:** 4.151.208.93,1433
**Purpose:** Create full database backup before executing table/column renames

---

## 1. BACKUP STRATEGY

### 1.1 Backup Type

**Full Database Backup** (not differential or transaction log)

**Reason:** Complete point-in-time snapshot for instant rollback if needed.

### 1.2 Backup Timing

**Execute immediately before running** `scripts/phase1_0_db_misspellings.sql`

**Recommended Window:** Saturday 2-6 AM (low traffic)

### 1.3 Backup Retention

- **Pre-migration backup:** Keep for 30 days
- **Verification:** Restore test before proceeding
- **Location:** Local disk + cloud storage (redundant)

---

## 2. BACKUP EXECUTION OPTIONS

### Option 1: SQL Server Management Studio (SSMS) - RECOMMENDED

**Steps:**

1. **Open SSMS** and connect to `4.151.208.93,1433`
   - Login: `solodevuser`
   - Password: `1careStar`

2. **Right-click SoloManager_Dev** → Tasks → Back Up...

3. **Configure Backup:**
   - Backup type: **Full**
   - Backup component: **Database**
   - Destination: Add disk location

4. **Set Backup Options:**
   - Backup name: `SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15`
   - Description: `Full backup before Phase 1.0 table/column renames (6 tables + 9 columns)`
   - Compression: **Compress backup** (faster, smaller)
   - Encryption: Optional (if compliance required)

5. **Backup File Location:**
   ```
   C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak
   ```

6. **Click OK** and wait for completion

**Expected Time:** 5-15 minutes (depends on database size)

---

### Option 2: T-SQL Script - FOR AUTOMATION

```sql
-- ===================================================================
-- PHASE 1.0 PRE-MIGRATION DATABASE BACKUP
-- ===================================================================

USE master;
GO

DECLARE @BackupPath NVARCHAR(500);
DECLARE @BackupName NVARCHAR(200);
DECLARE @Description NVARCHAR(500);

-- Configure backup location
SET @BackupPath = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_'
                  + CONVERT(VARCHAR, GETDATE(), 112) + '.bak';
SET @BackupName = 'SoloManager_Dev Pre-Migration Full Backup';
SET @Description = 'Full backup before Phase 1.0 table/column renames (6 tables + 9 columns)';

PRINT '============================================================';
PRINT 'PHASE 1.0: CREATING FULL DATABASE BACKUP';
PRINT 'Database: SoloManager_Dev';
PRINT 'Backup Path: ' + @BackupPath;
PRINT 'Start Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '============================================================';
PRINT '';

-- Execute full backup with compression
BACKUP DATABASE SoloManager_Dev
TO DISK = @BackupPath
WITH
    NAME = @BackupName,
    DESCRIPTION = @Description,
    COMPRESSION,
    INIT,  -- Overwrite existing file
    STATS = 10;  -- Progress updates every 10%

PRINT '';
PRINT '============================================================';
PRINT 'BACKUP COMPLETED SUCCESSFULLY';
PRINT 'End Time: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT 'Backup Location: ' + @BackupPath;
PRINT '============================================================';
PRINT '';
PRINT 'NEXT STEP: Verify backup before proceeding with migrations';

GO
```

**Execute:**
```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d master -i backup_script.sql
```

---

### Option 3: PowerShell Script - FOR CI/CD

```powershell
# Phase 1.0 Database Backup - PowerShell Script
# Database: SoloManager_Dev
# Purpose: Full backup before table/column renames

$ServerInstance = "4.151.208.93,1433"
$DatabaseName = "SoloManager_Dev"
$BackupDirectory = "C:\Backups"
$BackupFile = Join-Path $BackupDirectory ("$DatabaseName" + "_BEFORE_MISSPELLING_FIX_" + (Get-Date -Format "yyyyMMdd_HHmmss") + ".bak")

# Ensure backup directory exists
if (-not (Test-Path $BackupDirectory)) {
    New-Item -ItemType Directory -Path $BackupDirectory
}

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "PHASE 1.0: CREATING FULL DATABASE BACKUP" -ForegroundColor Cyan
Write-Host "Database: $DatabaseName" -ForegroundColor White
Write-Host "Server: $ServerInstance" -ForegroundColor White
Write-Host "Backup Path: $BackupFile" -ForegroundColor White
Write-Host "Start Time: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor White
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host ""

# Create backup using SQL Server SMO
Import-Module SqlServer

Backup-SqlDatabase `
    -ServerInstance $ServerInstance `
    -Database $DatabaseName `
    -BackupFile $BackupFile `
    -CompressionOption On `
    -Initialize

Write-Host ""
Write-Host "============================================================" -ForegroundColor Green
Write-Host "BACKUP COMPLETED SUCCESSFULLY" -ForegroundColor Green
Write-Host "End Time: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor White
Write-Host "Backup Location: $BackupFile" -ForegroundColor White
Write-Host "File Size: $((Get-Item $BackupFile).Length / 1MB) MB" -ForegroundColor White
Write-Host "============================================================" -ForegroundColor Green
```

**Execute:**
```powershell
.\backup_database.ps1
```

---

## 3. BACKUP VERIFICATION

### 3.1 Verify Backup File Created

```sql
-- Check backup history
SELECT
    database_name,
    backup_start_date,
    backup_finish_date,
    DATEDIFF(SECOND, backup_start_date, backup_finish_date) AS DurationSeconds,
    backup_size / 1024 / 1024 AS BackupSizeMB,
    compressed_backup_size / 1024 / 1024 AS CompressedSizeMB,
    type_desc AS BackupType,
    physical_device_name AS BackupLocation
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE database_name = 'SoloManager_Dev'
ORDER BY backup_start_date DESC;
```

### 3.2 Test Backup Restore (CRITICAL)

**⚠️ REQUIRED: Test restore to temporary database BEFORE proceeding**

```sql
-- Test restore to verify backup integrity
RESTORE DATABASE SoloManager_Dev_TEST
FROM DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak'
WITH
    MOVE 'SoloManager_Dev' TO 'C:\Temp\SoloManager_Dev_TEST.mdf',
    MOVE 'SoloManager_Dev_log' TO 'C:\Temp\SoloManager_Dev_TEST_log.ldf',
    REPLACE,
    STATS = 10;

-- Verify restored database
USE SoloManager_Dev_TEST;
GO

SELECT COUNT(*) AS TableCount FROM INFORMATION_SCHEMA.TABLES;
SELECT COUNT(*) AS StoredProcCount FROM sys.procedures;

-- Verify critical tables exist
SELECT name FROM sys.tables WHERE name IN (
    'BatchInvoiceMappping',
    'EmployeeCommisionAndBonus',
    'UserCommisionAndBonus',
    'LeaseLocaionSavage',
    'BIllLineItemBillCom',
    'PurchaseOrderInvoiceAttachement'
);

-- Clean up test database
USE master;
DROP DATABASE SoloManager_Dev_TEST;
```

**Expected Result:** All 6 tables exist in restored backup.

---

## 4. ROLLBACK PROCEDURE

### 4.1 When to Rollback

**Rollback if:**
- Any sp_rename command fails
- Post-rename verification fails
- Application fails to start after code updates
- Critical functionality broken

### 4.2 Rollback Steps

```sql
-- ===================================================================
-- EMERGENCY ROLLBACK: Restore from backup
-- ===================================================================

USE master;
GO

-- STEP 1: Terminate all connections to SoloManager_Dev
DECLARE @kill varchar(8000) = '';
SELECT @kill = @kill + 'KILL ' + CONVERT(varchar(5), session_id) + ';'
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('SoloManager_Dev')
  AND session_id <> @@SPID;

EXEC(@kill);

-- STEP 2: Restore database from backup
RESTORE DATABASE SoloManager_Dev
FROM DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak'
WITH REPLACE, RECOVERY, STATS = 10;

-- STEP 3: Verify rollback successful
USE SoloManager_Dev;
GO

SELECT 'ROLLBACK SUCCESSFUL - Old table names restored' AS Status;

SELECT name FROM sys.tables WHERE name IN (
    'BatchInvoiceMappping',
    'EmployeeCommisionAndBonus',
    'UserCommisionAndBonus',
    'LeaseLocaionSavage',
    'BIllLineItemBillCom',
    'PurchaseOrderInvoiceAttachement'
);
```

**Expected Rollback Time:** 10-20 minutes

### 4.3 Code Rollback

**If database rollback executed, also rollback code:**

```bash
# Rollback git changes to before migration
cd "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"
git reset --hard HEAD~1  # Undo last commit
git clean -fd  # Remove untracked files

# Rebuild application
dotnet clean
dotnet build

# Restart application
dotnet run --project Rogue.API
```

---

## 5. BACKUP CHECKLIST

**Before executing Phase 1.0 script:**

- [ ] **Backup created** (verify .bak file exists)
- [ ] **Backup size verified** (matches expected database size)
- [ ] **Test restore successful** (SoloManager_Dev_TEST created and verified)
- [ ] **Backup location accessible** (C:\Backups\ permissions OK)
- [ ] **Cloud backup uploaded** (optional but recommended)
- [ ] **Rollback procedure tested** (dry run in test environment)
- [ ] **All application instances stopped** (verify no active connections)
- [ ] **Maintenance window confirmed** (Saturday 2-6 AM)

**Only proceed when ALL checkboxes are ✅**

---

## 6. EXECUTION TIMELINE

### 6.1 Recommended Execution Order

| Time | Duration | Task |
|------|----------|------|
| 2:00 AM | 5 min | Stop all application instances |
| 2:05 AM | 15 min | Create full database backup |
| 2:20 AM | 10 min | Test restore to verify backup |
| 2:30 AM | 5 min | Execute pre-flight checks (Phase 1.0) |
| 2:35 AM | 2 min | Execute `phase1_0_db_misspellings.sql` |
| 2:37 AM | 2 min | Verify renames completed |
| 2:39 AM | 30 min | Update stored procedures (17+) |
| 3:09 AM | 45 min | Update application code (68 files + 556 LINQ refs) |
| 3:54 AM | 15 min | Build and test application |
| 4:09 AM | 30 min | Smoke testing |
| 4:39 AM | 5 min | Start application instances |
| **4:44 AM** | **DONE** | **Total: 2h 44m** |

### 6.2 Contingency Time

**Buffer:** 1h 16m (maintenance window ends 6:00 AM)

**Rollback Time (if needed):** 30 minutes

---

## 7. POST-BACKUP ACTIONS

### 7.1 Immediate

- ✅ Verify backup file size (expect 100 MB - 2 GB)
- ✅ Test restore to temporary database
- ✅ Document backup location in Phase 1.0 execution log

### 7.2 Within 24 Hours

- Upload backup to cloud storage (Azure Blob, AWS S3, etc.)
- Verify cloud backup accessible
- Document backup retention policy

### 7.3 After Migration Success (7 days)

- Archive backup file to cold storage
- Update backup inventory
- Clean up old backups (retain 30 days)

---

## 8. BACKUP METADATA

**Database Information:**
- **Database Name:** SoloManager_Dev
- **Server:** 4.151.208.93,1433
- **Estimated Size:** 100 MB - 2 GB (verify with `sp_spaceused`)
- **Tables Affected:** 6 (27,560 rows total)
- **Columns Affected:** 9 (across 6 tables)

**Backup File:**
- **Name:** `SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak`
- **Location:** `C:\Backups\`
- **Type:** Full database backup
- **Compression:** Enabled (reduces size 50-70%)
- **Encryption:** Optional (enable if compliance required)

---

## 9. APPROVAL CHECKLIST

**Sign-off Required Before Execution:**

- [ ] **Database Administrator:** Backup strategy approved
- [ ] **Development Lead:** Migration plan approved
- [ ] **Operations:** Maintenance window confirmed
- [ ] **Business Owner:** Downtime acceptable
- [ ] **Backup Verified:** Test restore successful
- [ ] **Rollback Tested:** Emergency procedure validated

**Approvals Required:** 6 of 6

**Status:** PENDING EXECUTION

---

**Document Status:** READY FOR EXECUTION
**Last Updated:** 2025-11-15
**Author:** Claude Code
**Version:** 1.0
