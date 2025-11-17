# Report: Database and Data Access (Instance 2)

Owner: Instance-2 (DB & Data Access)
Branch: feature/migrate-net6
Scope: Read-only analysis; code/script updates confined to EF/DB wiring

## Status: Done vs Pending (Instance-2)

Done
- EF Core 6 alignment in Rogue.Common and Rogue.API (E309, E310).
- Build success for Rogue.Common and Rogue.API on net6.0 (E307, E308).
- Representative refactors: FromSqlRaw/Interpolated + keyless DTOs in AFENumberRepo, PurchaseOrderRepo, ItemCodeRepo, JobTicketRepo, WorkFlowApprovalRepo (E301, E302, E303, E305, E320�E324, E325).
- Wrapper for dbo.SP_Datatable_PurchaseOrder via CREATE OR ALTER (E311; supersedes E304).
- DB validations expanded: SP count=expected(62), Hangfire checks, constraints, limited SP exec (E306, E312).
- Hangfire storage binds from configuration; plaintext debug connection removed (E300).

Pending
- Convert remaining Snickler read paths to FromSqlRaw/Interpolated with keyless DTOs (see Instance2_SP_List.txt for full list; examples below).
- Parameterize remaining ExecuteSqlRaw usage (updated SchedulingHelper.cs:14 to ExecuteSqlInterpolated; E314) and audit others.
- Re-run validations against target DB and attach outputs showing expected=62, present=62; reserve E314+ for that evidence.

Next E-IDs reserved: E314–E320 (Instance-2)

## Implementer Notes (Instance 2)
- Hangfire storage configuration updated to bind from configuration in all environments; removed debug-only plaintext connection string while retaining `SchemaName="Scheduler"` and compatibility level `Version_170` (Rogue.API/Startup.cs:148-178 replaced with a single config-bound block).
- Began Snickler.EFCore replacement with EF Core 6 patterns on representative paths:
  - AFENumberRepo: `GetAllAFENumbers` and `GetAllClosedAFENumbers` now use `FromSqlRaw("EXEC dbo.SP_Datatable_AFENumber")` with keyless DTOs (`AFENumberViewModelTemp`, `AFENumberViewModel`).
  - PurchaseOrderRepo: `GetAllPuchaseOrder` now uses `FromSqlRaw("EXEC dbo.SP_Datatable_PurchaseOrder")` with keyless DTO (`PurchaseOrderListViewModel`).
  - RogueDbContext: added keyless mappings for the above DTOs to support raw SQL projections.
- Stored procedure gap resolution: added `scripts/01_schema_conversion.sql` to create `dbo.SP_Datatable_PurchaseOrder` as a wrapper over existing `dbo.SP_Datatable_POList` when missing (idempotent). Added `scripts/03_validation_queries.sql` to verify presence and Hangfire schema.
- Rollback: `scripts/04_rollback_procedures.sql` drops the wrapper proc if rollback is required.

## Summary
- EF Core is not yet aligned to 6.x. `Rogue.Common` pins EF Core 3.1.15 and provides the provider transitively to `Rogue.API`.
- Stored procedures are heavily used via Snickler.EFCore (81 calls) and a few ADO.NET usages. One EF `ExecuteSqlRaw` call executes a proc.
- Hangfire packages are 1.8.4 and configured to use SQL Server with schema `Scheduler` and compatibility level 1.7.
- Multiple plaintext connection strings are present (API appsettings, debug-only Startup path, tests, and MCP config) and should be moved to env/KV.
- Windows-only note retained: Rotativa + wkhtmltopdf and System.Drawing.Common usage require Windows hosting.

---

## EF Core Packages & Provider Mapping

Project mapping and current status:

- Project: Rogue.Common (C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Common\Rogue.Common.csproj)
  - TargetFramework: net6.0
  - EF Core packages:
    - Microsoft.EntityFrameworkCore 6.*
    - Microsoft.EntityFrameworkCore.SqlServer 6.*
  - Status: Aligned to EF Core 6; verified by build (E307, E309).

- Project: Rogue.API (C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Rogue.API.csproj)
  - TargetFramework: net6.0
  - EF Core usage: Yes (AddDbContext + UseSqlServer in Program/DI)
  - Direct EF package references: Microsoft.EntityFrameworkCore 6.*; Microsoft.EntityFrameworkCore.SqlServer 6.* (E310)
  - Status: Aligned to EF Core 6; verified by build (E308, E310).

- Project: Rogue.Web (C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Web\Rogue.Web.csproj)
  - TargetFramework: netcoreapp3.1
  - EF Core packages: None observed.
  - Status: No EF provider usage.

Provider: SQL Server via `Microsoft.EntityFrameworkCore.SqlServer`.

Recommended alignment steps (no code changes made here):
- Retarget projects to `net6.0`.
- Upgrade EF Core packages to 6.0.x in all projects using EF.
- Add explicit `Microsoft.EntityFrameworkCore.SqlServer` 6.0.x to `Rogue.API`.
- Rebuild and run EF-related integration tests.

---

## Stored Procedures: Usage Inventory and Modernization Plan

Observed usage patterns:
- Snickler.EFCore `LoadStoredProc(...).ExecuteStoredProc(...)` — 81 occurrences across repositories under `Rogue.API/Repository/*`.
- ADO.NET `new SqlCommand("<ProcName>")` with `CommandType.StoredProcedure` — 3 occurrences.
- EF Core `Database.ExecuteSqlRaw("EXEC ...")` — at least 1 occurrence.

Artifacts generated:
- Full inventory (file:line, kind, proc): `Migration Documentation/Instance2_SP_Inventory.csv`
- Unique proc names: `Migration Documentation/Instance2_SP_List.txt`

Representative examples:
- Snickler
  - Rogue.API/Repository/AFENumberRepo.cs:175 → dbo.SP_Datatable_AFENumber
  - Rogue.API/Repository/CustomerRepo.cs:965 → dbo.SP_ImportCustomer
  - Rogue.API/Repository/ItemCodeRepo.cs:358 → dbo.SP_Datatable_ItemCode
- ADO.NET
  - Rogue.API/Repository/JobTicketRepo.cs:9591 → GetJobTicketDetailsByJobClassType
  - Rogue.API/Repository/PurchaseOrderRepo.cs:11194 → BulkInsertProcessBills
- EF ExecuteSqlRaw
  - Rogue.API/Repository/SchedulingHelper.cs:175 → EXEC dbo.SP_UpdateJobTicketInvoiceWithOpenInvoiceLive

Modernization plan (for EF Core 6):
- Reads returning entities/DTOs:
  - Prefer `FromSqlRaw` / `FromSqlInterpolated` with proper DbSet/Keyless entity mapping.
  - Example:
    - Keyless model: `modelBuilder.Entity<MyRow>().HasNoKey();`
    - Query: `var rows = await db.Set<MyRow>().FromSqlRaw("EXEC dbo.SP_MyProc @p0, @p1", a, b).ToListAsync();`
- Non-query writes/maintenance:
  - Use `await db.Database.ExecuteSqlRawAsync("EXEC dbo.SP_MyProc @p0", p0);`
- For complex multi-result sets:
  - Use `DbConnection` + `DbCommand` via `db.Database.GetDbConnection()` with `DbDataReader.NextResultAsync()`.
- Migration helper for Snickler patterns:
  - Map each `LoadStoredProc("dbo.SP_X")` to either `FromSqlRaw` (for data reads) or `ExecuteSqlRaw` (for non-queries), ensuring all input parameters are passed as `SqlParameter` (or interpolated safely with `FromSqlInterpolated`).

Verification plan:
- For each proc in `Instance2_SP_List.txt`, add a validation query in `scripts/03_validation_queries.sql` to confirm existence before runtime.
- Add minimal smoke tests that exercise one path per major repo (once tests target net6.0).

---

## Hangfire

Packages and configuration:
- Packages (Rogue.API.csproj): Hangfire.Core 1.8.4, Hangfire.AspNetCore 1.8.4, Hangfire.SqlServer 1.8.4.
- Startup configuration (Rogue.API/Startup.cs:150-184):
  - `SetDataCompatibilityLevel(CompatibilityLevel.Version_170)`
  - `UseSqlServerStorage(..., new SqlServerStorageOptions { SchemaName = "Scheduler", ... })`
  - `services.AddHangfireServer()`
  - Dashboard authorization filter currently allows all access (see Security note).

DB schema validation SQL (read-only):
- See section “DB Validation Checklist (T-SQL)” below for ready-to-run queries that check:
  - SQL Server version
  - Presence and version of `Scheduler.[Schema]`
  - Existence of expected Hangfire tables (Job, State, Hash, Set, List, Counter, Server, JobQueue, JobParameter)

Upgrade path guidance:
- If `Scheduler.[Schema]` version is behind required by 1.8.x, the storage initializer typically applies migrations automatically on app start.
- In controlled environments, pre-provision the schema by running the Hangfire SQL install/upgrade script for 1.8.x against the configured schema name (`Scheduler`).

Security note:
- Dashboard policy (`AllowAllDashboardAuthFilter`) currently permits unrestricted access; coordinate with Instance-3 to restrict to admins/IP allowlist.

---

## Connection Strings, Sources, and Secret Handling

Observed sources:
- API configs
  - Rogue.API/appsettings.json → `ConnectionStrings:DefaultConnection` with plaintext credentials
  - Rogue.API/appsettings.Development.json → same
  - Rogue.API/Startup.cs (debug-only block) → Hardcoded connection string in `UseSqlServerStorage(...)`
- Integration tests
  - Tests/Rogue.Integration.Tests/appsettings.Test.json → `ConnectionStrings:DefaultConnection` with plaintext credentials
- MCP tooling config
  - solomanager.mcp.json → `CONNECTION_STRING` with plaintext credentials

Guidance:
- Remove plaintext credentials from source control; rotate credentials immediately.
- Use environment variables or Key Vault references in deployment:
  - `ConnectionStrings__DefaultConnection` (ASP.NET Core configuration binder)
- Ops validation of externalized config:
  - Launch API with env override set and verify successful DB connection via health endpoint or Hangfire dashboard.
  - Alternatively, verify connectivity via `sqlcmd` using the externalized connection string.

Windows-only note:
- System.Drawing.Common and Rotativa/wkhtmltopdf require Windows hosting. Keep the Windows-only deployment requirement documented and validated in hosting plans.

---

## Keyless DTOs: Done vs Pending

Done (mapped via HasNoKey)
- AFENumberViewModelTemp, AFENumberViewModel (E303)
- PurchaseOrderListViewModel (E303)

Pending (representative; see full list in Instance2_SP_List.txt)
- dbo.SP_Datatable_ItemCode; dbo.SP_Datatable_ItemCodeChild
- dbo.SP_Datatable_JobTicket; dbo.SP_Datatable_JobTicketInvoiceForPayment
- dbo.SP_DataTable_WorkFlowApprovalList; dbo.SP_DataTable_WFApprovalsHistoryList
- dbo.SP_DataTable_VendorPurchaseOrder; dbo.SP_Datatable_VendorInvoiceForPayment
- dbo.SP_DataTable_ProjectBidItemList; dbo.SP_Get_ProjectBillingList
- dbo.SP_DataTable_CostByProject; dbo.SP_GetInvoiceTrackerList
- dbo.SP_DataTable_StateAgencyTaxReports; dbo.SP_DataTable_UOMForCustomerAndVendor
- dbo.TagSearch; dbo.SP_VendorDashboardData

Notes
- Keep import/maintenance procedures on non-query paths (ExecuteSqlRaw/ADO.NET): dbo.SP_Import*, UpdateDefaultAllPaySchedule, BulkInsertProcessBills.

---

## DB Validation Checklist (T-SQL)

Purpose: Read-only checks to validate server, Hangfire schema, required stored procedures, and EF migrations history.

1) Server version
```
SELECT @@VERSION AS SqlServerVersion;
```

2) Hangfire schema and version (schema name is `Scheduler`)
```
DECLARE @Schema sysname = N'Scheduler';
-- Verify tables exist under the schema
SELECT s.name AS [Schema], t.name AS [Table]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = @Schema
  AND t.name IN (N'Job',N'State',N'Hash',N'Set',N'List',N'Counter',N'Server',N'JobQueue',N'JobParameter')
ORDER BY t.name;

-- Check Hangfire schema version
DECLARE @sql nvarchar(max) = N'SELECT TOP (1) Version FROM ' + QUOTENAME(@Schema) + N'.[Schema]';
BEGIN TRY
    EXEC sp_executesql @sql;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS ErrorNumber, ERROR_MESSAGE() AS ErrorMessage;
END CATCH;
```

3) Stored procedures required by application
```
DECLARE @ExpectedProcedures TABLE (Name sysname);
INSERT INTO @ExpectedProcedures (Name) VALUES
(N'SP_AutoNumber'), (N'SP_Datatable_AFENumber'), (N'SP_DataTable_AssignedAssetList'),
(N'SP_Datatable_BilledOutItemListByPO'), (N'SP_DataTable_ChangeOrderBidItemList'),
(N'SP_DataTable_CostByProject'), (N'SP_DataTable_EditAssetHistoryList'),
(N'SP_DataTable_EditAssetReservationList'), (N'SP_DataTable_EditMergedAssetList'),
(N'SP_DataTable_EmployeeCertificateList'), (N'SP_DataTable_GetEditAssetDetailList'),
(N'SP_DataTable_GetJobTicketEmployeeDetails'), (N'SP_DataTable_GrossProfitByProject'),
(N'SP_DataTable_InvoicesOnHold'), (N'SP_DataTable_InvoicesPartiallyPaid'),
(N'SP_DataTable_InvoicesReadyToBatch'), (N'SP_Datatable_ItemCode'),
(N'SP_Datatable_ItemCodeChild'), (N'SP_Datatable_JobTicket'),
(N'SP_Datatable_JobTicketInvoiceForPayment'), (N'SP_DataTable_ManageAssetList'),
(N'SP_Datatable_POArchivedList'), (N'SP_DataTable_POBatchList'),
(N'SP_Datatable_POClosedList'), (N'SP_Datatable_POList'), (N'SP_Datatable_POOpenList'),
(N'SP_DataTable_POPaymentInfo'), (N'SP_DataTable_POReadyToBatchList'),
(N'SP_DataTable_POsToAsset'), (N'SP_DataTable_ProjectBidItemList'),
(N'SP_Datatable_PurchaseOrder'), (N'SP_DataTable_StateAgencyTaxReports'),
(N'SP_DataTable_UOMForCustomerAndVendor'), (N'SP_Datatable_VendorInvoiceForPayment'),
(N'SP_DataTable_VendorPurchaseOrder'), (N'SP_DataTable_WFApprovalsHistoryList'),
(N'SP_DataTable_WFApprovalsRequestList'), (N'SP_DataTable_WorkFlowApprovalList'),
(N'SP_FillPurchaseOrderNo'), (N'SP_Get_ChangeOrderBillingList'),
(N'SP_Get_ProjectBillingList'), (N'SP_GetInvoiceTrackerList'),
(N'SP_GetItemCodeHistroyDetail'), (N'SP_GetJobTicketHistoryDetail'),
(N'SP_GetProjectHistoryDetail'), (N'SP_ImportAFENumber'), (N'SP_ImportCustomer'),
(N'SP_ImportCustomerPriceSheet_New'), (N'SP_ImportCustomerRepresentative'),
(N'SP_ImportGLcode'), (N'SP_ImportItemCategory'), (N'SP_ImportItemcode'),
(N'SP_ImportLeaseLocation'), (N'SP_ImportVendor'), (N'SP_JobTicketFillPOItemNo'),
(N'SP_PurchaseOrderHistoryDetail'), (N'SP_UpdateJobTicketInvoiceWithOpenInvoiceLive'),
(N'SP_VendorDashboardData'), (N'TagSearch'), (N'UpdateDefaultAllPaySchedule'),
(N'BulkInsertProcessBills'), (N'GetJobTicketDetailsByJobClassType');

SELECT e.Name AS ProcName,
       COALESCE(OBJECT_SCHEMA_NAME(p.object_id), '(missing)') AS [Schema],
       CASE WHEN p.object_id IS NULL THEN 'MISSING' ELSE 'PRESENT' END AS [Status]
FROM @ExpectedProcedures e
LEFT JOIN sys.procedures p ON p.name = e.Name
ORDER BY e.Name;
```

4) EF migrations history table
```
SELECT s.name AS [Schema], t.name AS [Table]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE t.name = N'__EFMigrationsHistory';
```

---

## Risks & Recommendations (with Acceptance Criteria)

- EF Core misalignment (3.1 → 6.0)
  - Risk: Incompatibilities, missing APIs; blocks net6 migration.
  - Recommendation: Upgrade EF packages to 6.0.x, retarget to net6.0, add explicit provider to API.
  - Acceptance: All projects build on net6.0; EF packages resolved at 6.x; startup uses `UseSqlServer` from 6.x package; smoke tests pass.

- Snickler.EFCore dependency
  - Risk: Package may not support EF Core 6; heavy usage (81 calls) increases migration effort.
  - Recommendation: Replace with EF Core 6 `FromSqlRaw/ExecuteSqlRaw` or ADO.NET patterns; prioritize high-traffic paths first.
  - Acceptance: All stored-proc calls use supported EF6 patterns; integration tests cover the migrated paths.

- Secrets in repository
  - Risk: Credential leakage in appsettings, Startup debug path, tests, and MCP config.
  - Recommendation: Move to env/KV; purge secrets from Git history where feasible; rotate credentials.
  - Acceptance: No plaintext secrets in repo; runtime uses env/KV; operational verification documented.

- Hangfire schema
  - Risk: Mismatched schema version or missing tables under `Scheduler`.
  - Recommendation: Run DB validation; pre-provision/upgrade schema as needed; restrict dashboard access.
  - Acceptance: `Scheduler` schema validated; version current for 1.8.x; dashboard gated by policy.

- Windows-only runtime dependencies
  - Risk: Non-Windows hosting would break PDF/Imaging features.
  - Recommendation: Keep Windows-only hosting documented; ensure wkhtmltopdf present and accessible.
  - Acceptance: Deployment verification includes `wkhtmltopdf --version` and PDF generation smoke test.

---

## Cross-References
- Master checklist updated in section: “Instance 2 - Database & Data Access”.
- Stored procedure inventory: `Migration Documentation/Instance2_SP_Inventory.csv` and `Migration Documentation/Instance2_SP_List.txt`.
Validator Errata (2025-09-26 03:00 UTC)
- EF Core alignment remains at 3.1.15 (Common); API relies transitively. Action: upgrade to EF Core 6 across involved projects. [E003]
- Snickler.EFCore heavy usage confirmed; representative example in CustomerRepo Import path. Action: plan EF6-compliant patterns or ADO.NET. [E015]
- EF ExecuteSqlRaw proc call confirmed (SchedulingHelper). Action: catalog and parameterize. [E016]
- Hangfire config validated (1.8.4, SchemaName=Scheduler, Compatibility=1.7). DB schema check pending (no DB access). [E018]
- Sensitive Hangfire connection string present under debugger branch (Startup.cs). Severity upgraded to Critical. [E018]


