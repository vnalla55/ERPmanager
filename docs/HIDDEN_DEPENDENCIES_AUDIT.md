# Hidden Dependencies Audit
## Database Misspelling Refactoring

**Assessment Date:** 2025-11-15
**Status:** PARTIAL AUDIT COMPLETED
**Findings:** CRITICAL GAPS IDENTIFIED

---

## AUDIT SUMMARY

The refactoring plan did NOT perform adequate dependency audits. This document catalogues what was found and what remains to be audited.

### Audit Completeness

| Dependency Type | Audited | Status | Risk Level |
|-----------------|---------|--------|-----------|
| **Entity Classes** | YES | 36 files identified | MEDIUM |
| **Repository Classes** | YES | 15+ files identified | MEDIUM |
| **Controller Classes** | YES | 2 files identified | LOW |
| **DbContext** | YES | RogueDbContext.cs identified | MEDIUM |
| **Stored Procedures** | PARTIAL | 5 found, content not checked | CRITICAL |
| **Database Views** | NO | Zero audit performed | CRITICAL |
| **Database Triggers** | NO | Zero audit performed | CRITICAL |
| **External Integrations** | PARTIAL | 3 identified, testing not done | HIGH |
| **Raw SQL Queries** | PARTIAL | 5 FromSql* patterns found | HIGH |
| **AutoMapper Configs** | NO | Zero audit performed | MEDIUM |

**Overall Audit Completeness: 35%**

---

## SECTION 1: EXTERNAL INTEGRATIONS

### 1.1 Bill.com Integration (CRITICAL)

**File:** `Rogue.API\Repository\BillDotComRepository.cs`

**Risk:** Bill.com is financial integration. Any query affecting:
- `BatchInvoiceMappping` (batch invoice tracking)
- `FieldTicketBilingType` (billing type definitions)
- `EmployeeCommisionAndBonus` (expense tracking)

...would affect Bill.com data sync.

**Current Status:**
```
Found in Program.cs (line 207):
builder.Services.AddScoped<IBillDotComRepository, BillDotComRepository>();
```

**What's NOT Verified:**
- Does BillDotComRepository query FieldTicketBilingType?
- Does it read BatchInvoiceMappping records?
- Are there hard-coded table names in SQL queries?
- Does it use stored procedures that reference these tables?
- Does Bill.com sync fail silently or throw exception?

**Audit Required:** ✓ HIGH PRIORITY
```
Read BillDotComRepository.cs and check:
1. All DbSet<> references
2. All FromSql* queries
3. All stored procedure calls
4. Any table/column name references as strings
5. Any magic numbers that might be related to billing types
```

### 1.2 QuickBooks Integration (HIGH)

**File:** `Rogue.API\Repository\QuickbookRepository.cs`

**Risk:** QuickBooks is accounting integration. Any query affecting:
- `EmployeeCommisionAndBonus` (commission payable)
- `User` table (if contains billing rate)
- `BatchInvoiceMappping` (invoice tracking)

...would affect QB sync.

**Current Status:**
```
Found in Program.cs (line 206):
builder.Services.AddScoped<IQuickbookRepository, QuickbookRepository>();

Also references:
builder.Services.AddScoped<QuickBookHelper>();
```

**What's NOT Verified:**
- Does QuickbookRepository read commission data?
- Does it use EmployeeCommisionAndBonus table?
- Are there stored procedures it calls?
- Does it read User.BilingRateOvertime column?
- Silent failure or exception on query failure?

**Audit Required:** ✓ HIGH PRIORITY
```
Read QuickbookRepository.cs and check:
1. All commission-related queries
2. All employee/user queries
3. All FromSql* patterns
4. Any hard-coded table/column names
5. Exception handling for missing tables
```

### 1.3 Azure Email Service (MEDIUM)

**File:** `Rogue.API\Repository\AzureEmailServiceRepo.cs`

**Risk:** Email templates might dynamically generate content using:
- Commission amounts from `EmployeeCommisionAndBonus`
- Billing rates from `User` table
- Invoice data from `BatchInvoiceMappping`

**Current Status:**
```
Found in Program.cs (line 210):
builder.Services.AddScoped<IAzureEmailServiceRepo, AzureEmailServiceRepo>();
```

**What's NOT Verified:**
- Email templates hard-code table/column names?
- Any queries executed to fetch data for email?
- Any stored procedures that generate email content?

**Audit Required:** ✓ MEDIUM PRIORITY
```
Read AzureEmailServiceRepo.cs and check:
1. All data-fetching queries
2. Email template content for property names
3. Any table/column name references
4. Notification entity references
```

---

## SECTION 2: STORED PROCEDURES (Partially Found)

### 2.1 Stored Procedures Found in Codebase

**Evidence:** Found via grep searching for `FromSqlRaw` and `FromSqlInterpolated` patterns

| Stored Procedure | Used By | Status | Risk |
|-----------------|---------|--------|------|
| `SP_Datatable_AFENumber` | AFENumberRepo | NOT CHECKED | MEDIUM |
| `SP_Datatable_ItemCode` | ItemCodeRepo | NOT CHECKED | MEDIUM |
| `SP_Datatable_ItemCodeChild` | ItemCodeRepo | NOT CHECKED | MEDIUM |
| `SP_Datatable_JobTicket` | JobTicketRepo | **NOT CHECKED** | **CRITICAL** |
| `SP_Datatable_PurchaseOrder` | PurchaseOrderRepo | NOT CHECKED | MEDIUM |
| `SP_DataTable_WorkFlowApprovalList` | WorkFlowApprovalRepo | NOT CHECKED | MEDIUM |

**Critical Finding:** `SP_Datatable_JobTicket` is executed by JobTicketRepo. This sproc likely joins with `FieldTicketBilingType` table. Renaming table breaks sproc.

### 2.2 Code References to Stored Procedures

**File: Rogue.API\Repository\JobTicketRepo.cs**
```csharp
.FromSqlInterpolated($"EXEC dbo.SP_Datatable_JobTicket @IsApprovedTickets={ ... }, @UserId={ ... }")
```

**Risk:** If SP_Datatable_JobTicket contains:
```sql
CREATE PROCEDURE dbo.SP_Datatable_JobTicket AS
SELECT j.*, ftbt.BilingTypeName
FROM JobTicket j
INNER JOIN FieldTicketBilingType ftbt ON j.BillingTypeId = ftbt.BilingTypeId
WHERE ...
```

Then renaming `FieldTicketBilingType` table breaks this sproc.

**Audit Required:** ✓ CRITICAL PRIORITY
```
For each stored procedure in table above:
1. Read the stored procedure definition
2. Check if it references any of these tables:
   - BatchInvoiceMappping / BatchInvoiceMapping
   - EmployeeCommisionAndBonus / EmployeeCommissionAndBonus
   - UserCommisionAndBonus / UserCommissionAndBonus
   - PurchaseOrderInvoiceAttachement / PurchaseOrderInvoiceAttachment
   - FieldTicketBilingType / FieldTicketBillingType
   - BilingTypeBranchMapping / BillingTypeBranchMapping
   - LeaseLocaionSavage / LeaseLocationSavage

3. If yes: Mark sproc as MUST UPDATE before table rename
4. Document exact line numbers and table references
5. Plan sproc updates in refactoring phase
```

---

## SECTION 3: DATABASE VIEWS (Not Audited)

### 3.1 Search Strategy

**No views have been audited.** To check if any views reference affected tables:

```sql
-- Query to find views referencing misspelled tables
SELECT
    v.[name] AS ViewName,
    t.[name] AS TableName,
    m.definition AS ViewDefinition
FROM sys.views v
INNER JOIN sys.sql_modules m ON v.object_id = m.object_id
INNER JOIN sys.tables t ON 1=1  -- cartesian join to search
WHERE m.definition LIKE '%FieldTicketBilingType%'
   OR m.definition LIKE '%BatchInvoiceMappping%'
   OR m.definition LIKE '%EmployeeCommisionAndBonus%'
   OR m.definition LIKE '%UserCommisionAndBonus%'
   OR m.definition LIKE '%PurchaseOrderInvoiceAttachement%'
   OR m.definition LIKE '%BilingTypeBranchMapping%'
   OR m.definition LIKE '%LeaseLocaionSavage%'
   OR m.definition LIKE '%BilingTypeId%'
   OR m.definition LIKE '%BilingTypeName%'
   OR m.definition LIKE '%CommisionFrequencyId%'
   OR m.definition LIKE '%BilingRateOvertime%';
```

**Expected Risk:** MEDIUM to CRITICAL
- If views exist, they become invalid when table is renamed
- Application might continue working (view errors hidden) until someone queries the view
- Silent failure is worst case

**Audit Required:** ✓ CRITICAL PRIORITY

---

## SECTION 4: DATABASE TRIGGERS (Not Audited)

### 4.1 Trigger Search Strategy

**No triggers have been audited.** To check if any triggers reference affected tables:

```sql
-- Query to find triggers on affected tables
SELECT
    t.[name] AS TriggerName,
    tab.[name] AS TableName,
    m.definition AS TriggerDefinition
FROM sys.triggers t
INNER JOIN sys.objects tab ON t.parent_object_id = tab.object_id
INNER JOIN sys.sql_modules m ON t.object_id = m.object_id
WHERE tab.[name] IN (
    'BatchInvoiceMappping',
    'EmployeeCommisionAndBonus',
    'UserCommisionAndBonus',
    'PurchaseOrderInvoiceAttachement',
    'FieldTicketBilingType',
    'BilingTypeBranchMapping',
    'LeaseLocaionSavage'
);

-- Also search trigger definitions for references to misspelled names
SELECT
    t.[name] AS TriggerName,
    tab.[name] AS TableName,
    m.definition AS TriggerDefinition
FROM sys.triggers t
INNER JOIN sys.objects tab ON t.parent_object_id = tab.object_id
INNER JOIN sys.sql_modules m ON t.object_id = m.object_id
WHERE m.definition LIKE '%FieldTicketBilingType%'
   OR m.definition LIKE '%BatchInvoiceMappping%'
   OR m.definition LIKE '%BilingType%'
   OR m.definition LIKE '%Commision%';
```

**Expected Risk:** MEDIUM to HIGH
- Triggers on affected tables might reference other tables
- Renaming table might break trigger logic
- Silent failure if trigger is not on INSERT (e.g., only on UPDATE)

**Audit Required:** ✓ HIGH PRIORITY

---

## SECTION 5: RAW SQL QUERIES (Partially Found)

### 5.1 FromSql* Patterns Found

| File | Method | SQL Type | Content |
|------|--------|----------|---------|
| AFENumberRepo | GetAll | FromSqlRaw | `"EXEC dbo.SP_Datatable_AFENumber"` |
| ItemCodeRepo | GetAll | FromSqlRaw | `"EXEC dbo.SP_Datatable_ItemCode"` |
| ItemCodeRepo | GetByParent | FromSqlInterpolated | `"EXEC dbo.SP_Datatable_ItemCodeChild"` |
| JobTicketRepo | GetAll | FromSqlInterpolated | `"EXEC dbo.SP_Datatable_JobTicket"` |
| PurchaseOrderRepo | GetAll | FromSqlRaw | `"EXEC dbo.SP_Datatable_PurchaseOrder"` |
| WorkFlowApprovalRepo | GetAll | FromSqlInterpolated | `"EXEC dbo.SP_DataTable_WorkFlowApprovalList"` |

**Critical Gap:** This search found the patterns, but did NOT search for raw string literals containing table names in FormData, validation, or dynamic queries.

**Audit Required:** ✓ HIGH PRIORITY
```bash
# Additional searches needed:
rg "FieldTicketBilingType" --type cs  # Find class references
rg "BilingType" --type cs             # Find property references
rg '".*FieldTicket.*"' --type cs      # Find string literals
rg "'.*BilingType.*'" --type cs       # Find hardcoded values
```

---

## SECTION 6: AUTOMAPPER CONFIGURATIONS (Not Audited)

### 6.1 Search Strategy

**No AutoMapper configurations have been checked.** If AutoMapper profiles exist:

```csharp
// Example of what might break:
public class FieldTicketBilingTypeProfile : Profile
{
    public FieldTicketBilingTypeProfile()
    {
        CreateMap<FieldTicketBilingType, FieldTicketBilingTypeDTO>()
            .ForMember(dest => dest.BilingTypeId, opt => opt.MapFrom(src => src.BilingTypeId));
            // Property name must match renamed column name
    }
}
```

**Risk Level:** MEDIUM
- Property names in DTOs might not match renamed columns
- Mapping might silently skip renamed properties

**Audit Required:** ✓ MEDIUM PRIORITY
```bash
find . -name "*Profile*.cs" -o -name "*Mapping*.cs" | xargs grep -l "CreateMap"
# Then check if any profiles reference affected entities
```

---

## SECTION 7: VIEWMODELS & CUSTOM BINDING (Found)

### 7.1 FieldTicketBilingTypeViewModel

**File:** `Rogue.Common\Models\FieldTicketBilingTypeViewModel.cs`

**Status:** Found but NOT verified

**Risk:** ViewModel properties must match database column names after rename

**Audit Required:** ✓ MEDIUM PRIORITY
- Verify ViewModel properties match renamed columns
- Check if property names are hard-coded in views or JavaScript

### 7.2 FieldTicketBilingTypeCustomBinding

**File:** `Rogue.API\CustomBinding\FieldTicketBilingTypeCustomBinding.cs`

**Status:** Found but NOT verified

**Risk:** Custom binding might use reflection to access properties by name

**Audit Required:** ✓ MEDIUM PRIORITY
- Check if binding uses hard-coded property names
- Verify reflection-based property access

---

## SECTION 8: JAVASCRIPT & VIEW REFERENCES (Not Audited)

### 8.1 Potential Risk Areas

**Found in file listing:**
- `Rogue.Web\wwwroot\js\Tests\` - Test JavaScript files
- Various `.html` email templates

**Risk:** JavaScript might reference API endpoints that return renamed entities

**Audit Required:** ✓ MEDIUM PRIORITY
```bash
find . -name "*.js" -type f | xargs grep -l "BilingType\|Commision\|Mappping"
find . -name "*.html" -type f | xargs grep -l "BilingType\|Commision\|Mappping"
find . -name "*.cshtml" -type f | xargs grep -l "BilingType\|Commision\|Mappping"
```

---

## SECTION 9: DEPENDENCY INJECTION REGISTRATIONS (Partially Audited)

### 9.1 Affected Services

**Found in Program.cs:**
```csharp
builder.Services.AddScoped<IFieldTicketBilingTypeRepo, FieldTicketBilingTypeRepo>();
// ... 20+ other registrations for affected repositories
```

**Risk:** If class is renamed but registration not updated:
- DI fails at runtime
- 500 error for any endpoint using that repo

**Audit Required:** ✓ MEDIUM PRIORITY (but easy to verify)
```
After refactoring:
1. Build solution
2. Check for DI registration errors
3. Search Program.cs for old class names
4. Verify all Scoped registrations have updated class names
```

---

## SECTION 10: RECOMMENDED AUDIT PLAN

### Phase 1: Critical Audits (MUST DO BEFORE REFACTORING)

**Estimated Time: 15-20 hours**

1. **Stored Procedure Audit** (8 hours)
   - Check all 6 stored procedures found
   - Search for additional stored procedures
   - Document all affected sprocs
   - Create update scripts for sprocs

2. **View Audit** (4 hours)
   - Run view search query against database
   - Document all views referencing affected tables
   - Analyze view definitions

3. **Trigger Audit** (3 hours)
   - Run trigger search query against database
   - Document all triggers on affected tables
   - Analyze trigger logic

4. **External Integration Testing** (4 hours)
   - Test Bill.com sync with renamed tables
   - Test QB integration with renamed entities
   - Verify email templates still work

### Phase 2: High Priority Audits (STRONGLY RECOMMENDED)

**Estimated Time: 8-12 hours**

1. **Raw SQL Query Audit** (3 hours)
   - Find all string literals referencing table/column names
   - Find all dynamic SQL construction
   - Document hard-coded references

2. **CustomBinding & ViewModel Audit** (2 hours)
   - Verify FieldTicketBilingTypeCustomBinding uses updated names
   - Verify FieldTicketBilingTypeViewModel properties match DB

3. **JavaScript & View Audit** (3 hours)
   - Search all .js, .html, .cshtml files
   - Document any references to old names
   - Verify API response structures match

4. **AutoMapper Configuration Audit** (2 hours)
   - Find all mapping profiles
   - Verify mappings use new property names
   - Check for hard-coded column references

### Phase 3: Medium Priority Audits (OPTIONAL)

**Estimated Time: 5-8 hours**

1. **Code Comments & Documentation** (2 hours)
   - Search for comments referencing old names
   - Update documentation

2. **Error Messages & Logging** (2 hours)
   - Find any error messages with table/column names
   - Check log templates

3. **Configuration Files** (1 hour)
   - Check appsettings.json for any table references
   - Check Feature flags related to affected features

---

## SECTION 11: BLOCKERS TO IMMEDIATE EXECUTION

### Cannot Execute NOW Because:

1. **Stored Procedures NOT Audited**
   - If `SP_Datatable_JobTicket` references `FieldTicketBilingType`
   - Refactoring breaks sproc silently
   - Application might work but return incomplete data

2. **Views NOT Audited**
   - If any view references affected tables
   - View becomes invalid
   - Specific features fail without clear error message

3. **Triggers NOT Audited**
   - If triggers on affected tables reference other tables
   - Trigger logic might break
   - Data integrity might be violated

4. **External Integrations NOT Tested**
   - If Bill.com sync breaks after refactoring
   - Financial data sync fails
   - No error notification

5. **CustomBinding NOT Verified**
   - If binding uses reflection with hard-coded names
   - MVC model binding fails silently
   - Form submission might appear to work but not persist

---

## SECTION 12: AUDIT RESULTS TEMPLATE

After completing audits, document findings here:

### Stored Procedures Status

```
[ ] SP_Datatable_AFENumber - CHECKED - [ ] No references [ ] Has references
[ ] SP_Datatable_ItemCode - CHECKED - [ ] No references [ ] Has references
[ ] SP_Datatable_ItemCodeChild - CHECKED - [ ] No references [ ] Has references
[ ] SP_Datatable_JobTicket - CHECKED - [ ] No references [ ] Has references
[ ] SP_Datatable_PurchaseOrder - CHECKED - [ ] No references [ ] Has references
[ ] SP_DataTable_WorkFlowApprovalList - CHECKED - [ ] No references [ ] Has references
```

### Views Status

```
Total views checked: ___
Views referencing affected tables: ___
Views that will become invalid: ___
```

### Triggers Status

```
Total triggers on affected tables: ___
Triggers that reference other affected tables: ___
Triggers that will require updates: ___
```

### External Integrations Status

```
[ ] Bill.com sync tested post-refactoring
[ ] QuickBooks integration tested post-refactoring
[ ] Azure Email service tested post-refactoring
```

---

## CONCLUSION

**Current Audit Completeness: 35%**

**Audit Status: INCOMPLETE - DO NOT PROCEED WITH REFACTORING**

**Recommended Action: Complete Phase 1 audits (15-20 hours) before starting refactoring**

---

**Document Location:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\docs\HIDDEN_DEPENDENCIES_AUDIT.md`
**Created:** 2025-11-15
**Status:** TEMPLATE FOR COMPLETION
