# Database Misspelling Fix Plan - UPDATED

**Status:** AWAITING APPROVAL
**Date:** 2025-11-15
**Database:** SoloManager_Dev (4.151.208.93:1433)
**Priority:** MOVED TO PHASE 1 (originally Phase 4)

---

## VERIFICATION COMPLETE ✅

All misspellings identified in the master plan have been **CONFIRMED** in the database:

### Misspelled Tables (7 confirmed)

| Current Name (WRONG) | Correct Name | Impact |
|---------------------|--------------|---------|
| `BatchInvoiceMappping` | `BatchInvoiceMapping` | 3 FK constraints, 2 indexes |
| `EmployeeCommisionAndBonus` | `EmployeeCommissionAndBonus` | 1 FK constraint, 1 PK, 2 misspelled columns |
| `UserCommisionAndBonus` | `UserCommissionAndBonus` | 2 misspelled columns |
| `PurchaseOrderInvoiceAttachement` | `PurchaseOrderInvoiceAttachment` | 1 PK |
| `FieldTicketBilingType` | `FieldTicketBillingType` | 2 FK constraints, 3 indexes, 2 misspelled columns |
| `BilingTypeBranchMapping` | `BillingTypeBranchMapping` | 2 FK constraints, 2 indexes, 1 misspelled column |
| `LeaseLocaionSavage` | `LeaseLocationSavage` | No FK/indexes (low risk) |

### Misspelled Columns (9 confirmed)

| Table | Column Name (WRONG) | Correct Name |
|-------|-------------------|--------------|
| `EmployeeCommisionAndBonus` | `Option4CommisionFrequencyId` | `Option4CommissionFrequencyId` |
| `EmployeeCommisionAndBonus` | `Option5CommisionFrequencyId` | `Option5CommissionFrequencyId` |
| `UserCommisionAndBonus` | `Option4CommisionFrequencyId` | `Option4CommissionFrequencyId` |
| `UserCommisionAndBonus` | `Option5CommisionFrequencyId` | `Option5CommissionFrequencyId` |
| `FieldTicketBilingType` | `BilingTypeId` | `BillingTypeId` |
| `FieldTicketBilingType` | `BilingTypeName` | `BillingTypeName` |
| `BilingTypeBranchMapping` | `BilingTypeId` | `BillingTypeId` |
| `JobTicketInvoice` | `BilingTypeId` | `BillingTypeId` |
| `User` | `BilingRateOvertime` | `BillingRateOvertime` |

### Foreign Key Dependencies (9 confirmed)

```
BatchInvoiceMappping:
  - FK_BatchInvoiceMappping_PurchaseOrder
  - FK_BatchInvoiceMappping_PurchaseOrderBatchInvoices
  - FK_BatchInvoiceMappping_VendorMaster

BilingTypeBranchMapping:
  - FK_BilingTypeBranchMapping_BranchLocation
  - FK_BilingTypeBranchMapping_FieldTicketBilingType

BillingTypeGlCodeMapping:
  - FK_BillingTypeGlCodeMapping_BillingTypeId (references misspelled table)

EmployeeCommisionAndBonus:
  - FK_EmployeeCommisionAndBonus_Employee

JobTicket:
  - FK_JobTicket_FieldTicketBilingType

LeaseLocationsAFEHistory:
  - FK_LeaseLocationsAFEHistory_FieldTicketBilingType
```

---

## PROPOSED EXECUTION PLAN

### Phase 1: Preparation & Backup (30 minutes)

**Task 1.1: Create Full Database Backup**
```sql
BACKUP DATABASE SoloManager_Dev
TO DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak'
WITH FORMAT, INIT, COMPRESSION, STATS = 10;
```

**Task 1.2: Verify Backup**
```sql
RESTORE VERIFYONLY
FROM DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak';
```

**Task 1.3: Create Rollback Script**
- Generate reverse rename statements
- Save as: `docs/plans/active/ROLLBACK_DATABASE_MISSPELLINGS.sql`

---

### Phase 2: Table Renames (2-3 hours)

**Execute in this order (dependencies matter):**

#### Step 1: LeaseLocaionSavage (LOWEST RISK - no dependencies)
```sql
-- No FK dependencies, safe to rename first
EXEC sp_rename 'dbo.LeaseLocaionSavage', 'LeaseLocationSavage';
```

#### Step 2: PurchaseOrderInvoiceAttachement (LOW RISK - only PK)
```sql
EXEC sp_rename 'dbo.PurchaseOrderInvoiceAttachement', 'PurchaseOrderInvoiceAttachment';
```

#### Step 3: UserCommisionAndBonus (MEDIUM RISK - no FKs, but has columns)
```sql
EXEC sp_rename 'dbo.UserCommisionAndBonus', 'UserCommissionAndBonus';
```

#### Step 4: EmployeeCommisionAndBonus (MEDIUM RISK - 1 FK)
```sql
-- Must update FK constraint name after rename
EXEC sp_rename 'dbo.EmployeeCommisionAndBonus', 'EmployeeCommissionAndBonus';
EXEC sp_rename 'FK_EmployeeCommisionAndBonus_Employee', 'FK_EmployeeCommissionAndBonus_Employee';
```

#### Step 5: BatchInvoiceMappping (HIGH RISK - 3 FKs)
```sql
-- Update all FK constraint names after rename
EXEC sp_rename 'dbo.BatchInvoiceMappping', 'BatchInvoiceMapping';
EXEC sp_rename 'FK_BatchInvoiceMappping_PurchaseOrder', 'FK_BatchInvoiceMapping_PurchaseOrder';
EXEC sp_rename 'FK_BatchInvoiceMappping_PurchaseOrderBatchInvoices', 'FK_BatchInvoiceMapping_PurchaseOrderBatchInvoices';
EXEC sp_rename 'FK_BatchInvoiceMappping_VendorMaster', 'FK_BatchInvoiceMapping_VendorMaster';
EXEC sp_rename 'PK_BatchInvoiceMappping', 'PK_BatchInvoiceMapping';
EXEC sp_rename 'IX_BIM_PurchaseOrderId', 'IX_BatchInvoiceMapping_PurchaseOrderId';
```

#### Step 6: FieldTicketBilingType (HIGHEST RISK - referenced by 2 tables)
```sql
-- This table is referenced by JobTicket and LeaseLocationsAFEHistory
EXEC sp_rename 'dbo.FieldTicketBilingType', 'FieldTicketBillingType';
EXEC sp_rename 'FK_JobTicket_FieldTicketBilingType', 'FK_JobTicket_FieldTicketBillingType';
EXEC sp_rename 'FK_LeaseLocationsAFEHistory_FieldTicketBilingType', 'FK_LeaseLocationsAFEHistory_FieldTicketBillingType';
EXEC sp_rename 'PK_FieldTicketBilingType', 'PK_FieldTicketBillingType';
```

#### Step 7: BilingTypeBranchMapping (HIGH RISK - references FieldTicketBilingType)
```sql
-- Must rename AFTER FieldTicketBilingType
EXEC sp_rename 'dbo.BilingTypeBranchMapping', 'BillingTypeBranchMapping';
EXEC sp_rename 'FK_BilingTypeBranchMapping_BranchLocation', 'FK_BillingTypeBranchMapping_BranchLocation';
EXEC sp_rename 'FK_BilingTypeBranchMapping_FieldTicketBilingType', 'FK_BillingTypeBranchMapping_FieldTicketBillingType';
EXEC sp_rename 'PK_BilingTypeBranchMapping', 'PK_BillingTypeBranchMapping';
```

---

### Phase 3: Column Renames (1-2 hours)

**EmployeeCommissionAndBonus:**
```sql
EXEC sp_rename 'dbo.EmployeeCommissionAndBonus.Option4CommisionFrequencyId', 'Option4CommissionFrequencyId', 'COLUMN';
EXEC sp_rename 'dbo.EmployeeCommissionAndBonus.Option5CommisionFrequencyId', 'Option5CommissionFrequencyId', 'COLUMN';
```

**UserCommissionAndBonus:**
```sql
EXEC sp_rename 'dbo.UserCommissionAndBonus.Option4CommisionFrequencyId', 'Option4CommissionFrequencyId', 'COLUMN';
EXEC sp_rename 'dbo.UserCommissionAndBonus.Option5CommisionFrequencyId', 'Option5CommissionFrequencyId', 'COLUMN';
```

**FieldTicketBillingType:**
```sql
EXEC sp_rename 'dbo.FieldTicketBillingType.BilingTypeId', 'BillingTypeId', 'COLUMN';
EXEC sp_rename 'dbo.FieldTicketBillingType.BilingTypeName', 'BillingTypeName', 'COLUMN';
```

**BillingTypeBranchMapping:**
```sql
EXEC sp_rename 'dbo.BillingTypeBranchMapping.BilingTypeId', 'BillingTypeId', 'COLUMN';
```

**JobTicketInvoice:**
```sql
EXEC sp_rename 'dbo.JobTicketInvoice.BilingTypeId', 'BillingTypeId', 'COLUMN';
```

**User:**
```sql
EXEC sp_rename 'dbo.User.BilingRateOvertime', 'BillingRateOvertime', 'COLUMN';
```

---

### Phase 4: C# Entity Model Updates (3-4 hours)

**Files to Update:**

1. **Rogue.Common/Models/BatchInvoiceMappping.cs** → `BatchInvoiceMapping.cs`
   - Rename file
   - Rename class
   - Update `[Table("BatchInvoiceMapping")]` attribute

2. **Rogue.Common/Models/EmployeeCommisionAndBonus.cs** → `EmployeeCommissionAndBonus.cs`
   - Rename file and class
   - Update `[Table("EmployeeCommissionAndBonus")]`
   - Rename properties: `Option4CommisionFrequencyId`, `Option5CommisionFrequencyId`

3. **Rogue.Common/Models/UserCommisionAndBonus.cs** → `UserCommissionAndBonus.cs`
   - Rename file and class
   - Update `[Table("UserCommissionAndBonus")]`
   - Rename properties: `Option4CommisionFrequencyId`, `Option5CommisionFrequencyId`

4. **Rogue.Common/Models/PurchaseOrderInvoiceAttachement.cs** → `PurchaseOrderInvoiceAttachment.cs`
   - Rename file and class
   - Update `[Table("PurchaseOrderInvoiceAttachment")]`

5. **Rogue.Common/Models/FieldTicketBilingType.cs** → `FieldTicketBillingType.cs`
   - Rename file and class
   - Update `[Table("FieldTicketBillingType")]`
   - Rename properties: `BilingTypeId`, `BilingTypeName`

6. **Rogue.Common/Models/BilingTypeBranchMapping.cs** → `BillingTypeBranchMapping.cs`
   - Rename file and class
   - Update `[Table("BillingTypeBranchMapping")]`
   - Rename property: `BilingTypeId`

7. **Rogue.Common/Models/LeaseLocaionSavage.cs** → `LeaseLocationSavage.cs`
   - Rename file and class
   - Update `[Table("LeaseLocationSavage")]`

8. **Rogue.Common/Models/JobTicketInvoice.cs**
   - Rename property: `BilingTypeId` → `BillingTypeId`

9. **Rogue.Common/Models/User.cs**
   - Rename property: `BilingRateOvertime` → `BillingRateOvertime`

---

### Phase 5: DbContext Updates (1 hour)

**Rogue.API/Data/RogueDbContext.cs:**

```csharp
// Update DbSet property names
public DbSet<BatchInvoiceMapping> BatchInvoiceMapping { get; set; }           // was: BatchInvoiceMappping
public DbSet<EmployeeCommissionAndBonus> EmployeeCommissionAndBonus { get; set; } // was: EmployeeCommisionAndBonus
public DbSet<UserCommissionAndBonus> UserCommissionAndBonus { get; set; }     // was: UserCommisionAndBonus
public DbSet<PurchaseOrderInvoiceAttachment> PurchaseOrderInvoiceAttachment { get; set; } // was: PurchaseOrderInvoiceAttachement
public DbSet<FieldTicketBillingType> FieldTicketBillingType { get; set; }     // was: FieldTicketBilingType
public DbSet<BillingTypeBranchMapping> BillingTypeBranchMapping { get; set; } // was: BilingTypeBranchMapping
public DbSet<LeaseLocationSavage> LeaseLocationSavage { get; set; }           // was: LeaseLocaionSavage
```

---

### Phase 6: Repository Updates (2-3 hours)

**Search and Replace Across All Repositories:**

```bash
# Find all repository files using misspelled entities
rg "BatchInvoiceMappping" --type cs -l
rg "EmployeeCommisionAndBonus" --type cs -l
rg "UserCommisionAndBonus" --type cs -l
rg "PurchaseOrderInvoiceAttachement" --type cs -l
rg "FieldTicketBilingType" --type cs -l
rg "BilingTypeBranchMapping" --type cs -l
rg "LeaseLocaionSavage" --type cs -l
rg "BilingTypeId" --type cs -l
rg "BilingTypeName" --type cs -l
rg "BilingRateOvertime" --type cs -l
rg "CommisionFrequencyId" --type cs -l
```

**Update All References:**
- Repository method signatures
- LINQ queries
- Navigation properties
- AutoMapper configurations
- Dependency injection registrations

---

### Phase 7: Build & Test (1 hour)

**Step 1: Clean Build**
```bash
dotnet clean Rogue.sln
dotnet build Rogue.sln --no-incremental
```

**Step 2: Verify Zero References to Old Names**
```bash
# Should return ZERO results
rg "Mappping" --type cs
rg "Commision" --type cs
rg "Attachement" --type cs
rg "Biling" --type cs
rg "Locaion" --type cs
```

**Step 3: Test Database Connectivity**
```bash
dotnet run --project Rogue.API
# Check logs for EF Core model validation
# Verify no errors about missing tables/columns
```

---

### Phase 8: Verification (30 minutes)

**Database Verification:**
```sql
-- Verify all tables renamed
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME LIKE '%Mappping%'
   OR TABLE_NAME LIKE '%Commision%'
   OR TABLE_NAME LIKE '%Attachement%'
   OR TABLE_NAME LIKE '%Biling%'
   OR TABLE_NAME LIKE '%Locaion%';
-- Should return: 0 rows

-- Verify all columns renamed
SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
WHERE COLUMN_NAME LIKE '%Commision%'
   OR COLUMN_NAME LIKE '%Attachement%'
   OR COLUMN_NAME LIKE '%Biling%';
-- Should return: 0 rows
```

**Code Verification:**
```bash
# All builds succeed
dotnet build Rogue.sln
# Exit code: 0

# Zero misspellings in code
rg "Mappping|Commision|Attachement|Biling|Locaion" --type cs | wc -l
# Output: 0
```

---

## ROLLBACK PROCEDURE

**If issues occur, execute rollback SQL:**

```sql
-- Restore database from backup
ALTER DATABASE SoloManager_Dev SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE SoloManager_Dev
FROM DISK = 'C:\Backups\SoloManager_Dev_BEFORE_MISSPELLING_FIX_2025-11-15.bak'
WITH REPLACE;
ALTER DATABASE SoloManager_Dev SET MULTI_USER;
```

**Restore C# code:**
```bash
git reset --hard HEAD
# Or restore specific files from git
```

---

## ESTIMATED EFFORT

| Phase | Description | Effort |
|-------|-------------|--------|
| 1 | Preparation & Backup | 30 min |
| 2 | Table Renames (7 tables) | 2-3 hours |
| 3 | Column Renames (9 columns) | 1-2 hours |
| 4 | C# Entity Model Updates | 3-4 hours |
| 5 | DbContext Updates | 1 hour |
| 6 | Repository Updates | 2-3 hours |
| 7 | Build & Test | 1 hour |
| 8 | Verification | 30 min |
| **TOTAL** | **11-15 hours** |

---

## RISK ASSESSMENT

| Risk Level | Tables | Reason |
|-----------|--------|--------|
| **LOW** | LeaseLocaionSavage, PurchaseOrderInvoiceAttachement | No FK dependencies |
| **MEDIUM** | UserCommisionAndBonus, EmployeeCommisionAndBonus | Column renames + 1 FK |
| **HIGH** | BatchInvoiceMappping | 3 FK constraints |
| **HIGHEST** | FieldTicketBilingType, BilingTypeBranchMapping | Cross-referenced by multiple tables |

**Overall Risk:** MEDIUM-HIGH (mitigated by backup and rollback procedures)

---

## SUCCESS CRITERIA

✅ All 7 tables renamed correctly
✅ All 9 columns renamed correctly
✅ All FK constraints updated
✅ All indexes renamed
✅ C# entity models updated
✅ DbContext updated
✅ All repositories updated
✅ Clean build (0 errors)
✅ Zero grep results for old names
✅ Application starts without errors
✅ Database queries work correctly

---

## DECISION REQUIRED

**Original Plan:** Phase 4 (weeks from now)
**Proposed:** Phase 1 (NOW - before other work)

**Reasoning:**
1. Database changes cascade through ALL code
2. Fixing now prevents rework later
3. Makes all subsequent phases cleaner
4. Reduces technical debt immediately

**Recommendation:** Execute now in Phase 1, verify thoroughly, then continue with remaining work.

---

**Status:** ⏳ AWAITING YOUR APPROVAL TO PROCEED

**Created:** 2025-11-15
**Database Verified:** ✅ YES
**Backup Plan:** ✅ YES
**Rollback Plan:** ✅ YES
