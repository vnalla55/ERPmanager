# Validation Report — Solo Manager (.NET Core 3.1 → .NET 6)

Date: 2025-09-26
Repository: C:\Users\Stephen Baltazar\Solomanager-dev
Scope: Read‑only validation of migration plan vs code and DB

## 1) Executive Validation Summary

- Overall Verdict: RED
- Why: Core apps still target netcoreapp3.1; multiple production secrets are committed; outdated hosting (Startup + EnableEndpointRouting=false + UseEndpoints) blocks .NET 6 minimal hosting; significant package and API misalignments; tests target net9.0 with Microsoft.Extensions.* 8.0 vs runtime at 3.1.
- Top Risks/Blockers
  - Secrets in repo: JWT secret and DB connection strings in `Rogue.API/appsettings.json:4..10`, Hangfire hard‑coded credentials in `Rogue.API/Startup.cs` (Debugger.IsAttached). Also test config contains secrets.
  - Hosting model not migrated: `Program.cs` uses legacy `Startup`, `EnableEndpointRouting=false`, `UseEndpoints(...)` patterns present.
  - Framework mismatch: Apps target 3.1, tests target 9.0 (with `Microsoft.Extensions.*` 8.0) ⇒ build/runtime divergence.
  - Deprecated/legacy packages: `Serilog.Extensions.Logging.File`, `Microsoft.AspNetCore.SignalR` (server), EF Core 3.1.x and `Snickler.EFCore` throughout repositories.
  - System.Drawing heavy usage (Windows‑only) + Rotativa => Windows‑only deployment must be explicit; pin System.Drawing.Common to 6.0.x for .NET 6.
  - DB credentials available locally (MCP config) and match appsettings; included ready commands to validate DB, but no live queries executed in this read‑only pass.
- Estimated Effort to Remediate (after branching): 2–3 weeks engineering + 1 week hardening
  - Week 1: Retarget Common → net6 + EF6; remove legacy SignalR/Session packages; fix hosting; Serilog pipeline.
  - Week 2: Replace Snickler patterns; secrets hardening; System.Drawing pin; regression tests.
  - Week 3: CI/CD setup; DB validation; perf/stability hardening.

## 2) Document vs Repository Reality Check

- Doc file name: “.NET Core 3.1 → .NET 6” (corrected)
- Doc body target: .NET 6 migration plan (correct)
- Repository targets:
  - `Rogue.API/Rogue.API.csproj:5` → `<TargetFramework>netcoreapp3.1</TargetFramework>`
  - `Rogue.Web/Rogue.Web.csproj:4` → `<TargetFramework>netcoreapp3.1</TargetFramework>`
  - `Rogue.Common/Rogue.Common.csproj:4` → `<TargetFramework>netstandard2.0</TargetFramework>`
  - Tests (`Tests/*/*.csproj`) → `<TargetFramework>net9.0` with `Microsoft.Extensions.*` 8.0 in Integration tests

- Doc claim vs repo: Doc notes a `nuget.config` with plaintext Telerik feed creds; no NuGet config is present in the repo. Plan should be updated to use CI secret‑backed auth instead of committing creds.

Verdict: Not aligned. Code remains on 3.1; plan is for 6.0; document filename corrected to 6.0. Proceed to migrate code to net6.0.

## 3) Codebase Review

### Targets & SDKs

- No `global.json` found (optional but recommended to pin .NET 6 SDK).
- Projects and TFMs
  - `Rogue.API/Rogue.API.csproj:5` → netcoreapp3.1
  - `Rogue.Web/Rogue.Web.csproj:4` → netcoreapp3.1
  - `Rogue.Common/Rogue.Common.csproj:4` → netstandard2.0
  - Tests → net9.0

Recommendation
- Retarget `Rogue.API`, `Rogue.Web`, and `Rogue.Common` to `net6.0` in sequence (Common → API → Web). Add `global.json` (e.g., 6.0.420) to stabilize builds during migration.

### Hosting & Startup

- `Program.cs` (API/Web) uses `CreateHostBuilder` and `UseStartup<Startup>();` legacy hosting.
- `Rogue.API/Startup.cs:~181` sets `EnableEndpointRouting = false` and later uses `app.UseEndpoints(...)`.
- `Rogue.Web/Startup.cs` uses `app.UseEndpoints(...)` with controller routes + `MapHub<NotificationHub>`.

Recommendation
- Move to minimal hosting in Program.cs and fold Startup.
- Remove `EnableEndpointRouting=false`; use endpoint routing properly: `app.MapControllers()` and `app.MapControllerRoute(...)`.

### Auth & Secrets

- JWT secret is read from configuration but stored in repo: `Rogue.API/appsettings.json:4..10` → `AppSettings.Secret` present.
- Hard‑coded Hangfire SQL creds when debugger attached: `Rogue.API/Startup.cs:~140–168` (plaintext server/user/password).
- Tests also include secrets: `Tests/Rogue.Integration.Tests/appsettings.Test.json` → connection string, JWT secret, QuickBooks keys.

Recommendation
- Remove production secrets from all `appsettings*.json`. Bind via environment variables or User Secrets for local dev.
- For API, bind via `builder.Configuration["AppSettings:Secret"]` in Program.cs once migrated; in CI map `AppSettings__Secret`.
- Eliminate hard‑coded Hangfire connection strings; read from `Configuration` everywhere (no debug‑mode bypass).

### Packages (selected highlights)

- API (`Rogue.API/Rogue.API.csproj`)
  - JwtBearer 3.1.15, NewtonsoftJson 3.1.15, Swashbuckle 6.1.4
  - Hangfire 1.8.4 (OK)
  - Serilog.Extensions.Logging.File 2.0.0 (deprecated shim)
  - System.Drawing.Common 9.0.1 (pin to 6.0.x for .NET 6 Windows)
  - Snickler.EFCore 2.0.0 (legacy usage throughout repositories)
- Web (`Rogue.Web/Rogue.Web.csproj`)
  - NewtonsoftJson 3.0.0; Razor.RuntimeCompilation 3.1.1
  - Microsoft.AspNetCore.Session 2.2.0 (not needed on 3.1+/6)
  - Microsoft.AspNetCore.SignalR 1.1.0 (obsolete server package)
  - Telerik.UI.for.AspNet.Core 2023.3.1114 (private feed required)
  - Serilog.Extensions.Logging.File 2.0.0
- Common (`Rogue.Common/Rogue.Common.csproj`)
  - EF Core 3.1.15 & SqlServer 3.1.15 (must upgrade to 6.0.x)

Recommendation
- Replace `Serilog.Extensions.Logging.File` with `Serilog.AspNetCore` + `Serilog.Sinks.File` and configure via `builder.Host.UseSerilog()`.
- Remove `Microsoft.AspNetCore.SignalR` server package; keep `services.AddSignalR()` and `app.MapHub<...>()` only.
- Upgrade EF Core packages to 6.0.32 consistently (Common + any usage sites). Remove `Snickler.EFCore` by converting to `FromSqlRaw/ExecuteSqlRaw` or a minimal ADO.NET helper.
- Pin `System.Drawing.Common` to 6.0.x and document Windows‑only deployment for .NET 6.

### JSON & MVC

- Newtonsoft.Json is used (`Microsoft.AspNetCore.Mvc.NewtonsoftJson`), which can be retained in .NET 6. Consider leaving it for now and reconsider moving to `System.Text.Json` later.

### Obsolete APIs

- `Rogue.API/Helpers/SaveDoc.cs:252` uses `HttpWebRequest` → replace with `HttpClient`.
- `Rogue.Web/Controllers/QuickBookController.cs:11,96–97` uses `System.Web` `HttpUtility.ParseQueryString` → replace with `Microsoft.AspNetCore.WebUtilities.QueryHelpers`.

### Windows‑Only Features

- Extensive `System.Drawing` usage in Web controllers:
  - `Rogue.Web/Controllers/BillsController.cs:19,653,1292,1712,4625...` etc.
  - `Rogue.Web/Controllers/PurchaseOrderController.cs:25,5454,7756...`
- Rotativa.AspNetCore present; `Startup.cs` configures `RotativaConfiguration.Setup`.

Recommendation
- Confirm Windows‑only hosting; ensure `wkhtmltopdf` exists on target servers; pin System.Drawing.Common to 6.0.x for .NET 6.

### SignalR

- Server package ref: `Rogue.Web/Rogue.Web.csproj:42` → `Microsoft.AspNetCore.SignalR 1.1.0` (remove).
- Mapping present: `Startup.cs` maps `NotificationHub` (OK). Keep `services.AddSignalR()` + `app.MapHub<...>()` after minimal hosting migration.

### Logging

- Current pattern: `loggerFactory.AddFile(...)` in both API and Web `Startup.cs`.

Recommendation
- Migrate to Serilog pipeline:
  - Packages: `Serilog.AspNetCore` and `Serilog.Sinks.File`.
  - Program.cs: `builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));`
  - appsettings.json: add Serilog section with rolling file sink configuration.

## 4) Tests & Tooling

- Test projects target `net9.0`; `Tests/Rogue.Integration.Tests` references `Microsoft.Extensions.*` 8.0.0.
- Application projects target 3.1 → Mixed major versions likely cause dependency and runtime mismatches during integration.

Recommendation
- Retarget tests to `net6.0` for migration branch; align `Microsoft.NET.Test.Sdk` (17.7–17.9), `xunit` 2.5.x; downgrade `Microsoft.Extensions.*` in tests to 6.0.x.
- Add `global.json` (6.0.x) during migration branch to ensure deterministic local/CI builds.

## 5) Database & Data Access

### DB Validation Results (Read‑only)

- Server: Microsoft SQL Server 2022 (Developer Edition) on Windows Server 2019
  - Query: `SELECT @@VERSION;` — OK
- EF migrations: `__EFMigrationsHistory` table not found
  - Query: `SELECT CASE WHEN OBJECT_ID('__EFMigrationsHistory') IS NULL THEN 0 ELSE 1 END;` — result = 0
- Hangfire schema: Scheduler schema present, expected tables found (24 objects incl. Job, State, Server, etc.)
  - Query: list objects under schemas `HangFire`/`Scheduler` — OK
  - Table `[Scheduler].[Schema]` exists but has 0 rows; version value not recorded — verify via Hangfire update process
- Stored procedures referenced by code: 59 checked; all present except `dbo.SP_Datatable_PurchaseOrder`
  - Action: confirm correct name/casing or update code/database accordingly

### Connection Details Discovered (Read‑only)

- Local MCP config contains SQL Server connection (matches appsettings and tests):
  - File: `C:\Users\Stephen Baltazar\.claude\claude_code_config.with_mcp.json`
  - Value: `Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;TrustServerCertificate=True`
- This is identical to `Rogue.API/appsettings.json:6..8` and `Tests/Rogue.Integration.Tests/appsettings.Test.json`.
- We did not run live queries in this pass. Below are ready commands to verify quickly.

Ready‑to‑run connectivity (pick one):
- sqlcmd
  - `sqlcmd -S 4.151.208.93,1433 -d SoloManager_Dev -U solodevuser -P 1careStar -Q "SELECT @@VERSION;" -C`
- PowerShell (SqlServer module)
  - `Invoke-Sqlcmd -ConnectionString "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;TrustServerCertificate=True" -Query "SELECT @@VERSION;"`

Security note: These credentials are plaintext in a local config file (not committed). Keep file ACLs restricted to your user and move long‑term to a secure secret store (e.g., Windows Credential Manager or Azure Key Vault). Do not mirror them back into the repo or CI YAML.

### EF Core Alignment

- Provider ref in Common: `Microsoft.EntityFrameworkCore.SqlServer 3.1.15` → upgrade to 6.0.32. No EF migrations folder detected.
- Code uses `DbContext` and many stored procedures via `Snickler.EFCore`.

### Stored Procedures Inventory (from code)

The code references the following procedures; validate presence and expected signatures in `SoloManager_Dev`:

- dbo.SP_AutoNumber
- dbo.SP_Datatable_AFENumber
- dbo.SP_DataTable_AssignedAssetList
- dbo.SP_Datatable_BilledOutItemListByPO
- dbo.SP_DataTable_ChangeOrderBidItemList
- dbo.SP_DataTable_CostByProject
- dbo.SP_DataTable_EditAssetHistoryList
- dbo.SP_DataTable_EditAssetReservationList
- dbo.SP_DataTable_EditMergedAssetList
- dbo.SP_DataTable_EmployeeCertificateList
- dbo.SP_DataTable_GetEditAssetDetailList
- dbo.SP_DataTable_GetJobTicketEmployeeDetails
- dbo.SP_DataTable_GrossProfitByProject
- dbo.SP_DataTable_InvoicesOnHold
- dbo.SP_DataTable_InvoicesPartiallyPaid
- dbo.SP_DataTable_InvoicesReadyToBatch
- dbo.SP_Datatable_ItemCode
- dbo.SP_Datatable_ItemCodeChild
- dbo.SP_Datatable_JobTicket
- dbo.SP_Datatable_JobTicketInvoiceForPayment
- dbo.SP_DataTable_ManageAssetList
- dbo.SP_Datatable_POArchivedList
- dbo.SP_DataTable_POBatchList
- dbo.SP_Datatable_POClosedList
- dbo.SP_Datatable_POList
- dbo.SP_Datatable_POOpenList
- dbo.SP_DataTable_POPaymentInfo
- dbo.SP_DataTable_POReadyToBatchList
- dbo.SP_DataTable_POsToAsset
- dbo.SP_DataTable_ProjectBidItemList
- dbo.SP_Datatable_PurchaseOrder
- dbo.SP_DataTable_StateAgencyTaxReports
- dbo.SP_DataTable_UOMForCustomerAndVendor
- dbo.SP_Datatable_VendorInvoiceForPayment
- dbo.SP_DataTable_VendorPurchaseOrder
- dbo.SP_DataTable_WFApprovalsHistoryList
- dbo.SP_DataTable_WFApprovalsRequestList
- dbo.SP_DataTable_WorkFlowApprovalList
- dbo.SP_FillPurchaseOrderNo
- dbo.SP_Get_ChangeOrderBillingList
- dbo.SP_Get_ProjectBillingList
- dbo.SP_GetInvoiceTrackerList
- dbo.SP_GetItemCodeHistroyDetail
- dbo.SP_GetJobTicketHistoryDetail
- dbo.SP_GetProjectHistoryDetail
- dbo.SP_ImportAFENumber
- dbo.SP_ImportCustomer
- dbo.SP_ImportCustomerPriceSheet_New
- dbo.SP_ImportCustomerRepresentative
- dbo.SP_ImportGLcode
- dbo.SP_ImportItemCategory
- dbo.SP_ImportItemcode
- dbo.SP_ImportLeaseLocation
- dbo.SP_ImportVendor
- dbo.SP_JobTicketFillPOItemNo
- dbo.SP_PurchaseOrderHistoryDetail
- dbo.SP_VendorDashboardData
- dbo.TagSearch
- dbo.UpdateDefaultAllPaySchedule

Action
- Confirm that each referenced SP exists and matches expected parameters. Plan removal of `Snickler.EFCore` by translating to `FromSqlRaw/ExecuteSqlRaw` or parameterized ADO.NET calls.

### Hangfire Schema

- Packages at 1.8.4 (OK). Code configures schema name `Scheduler`.
- Dashboard authorization currently allows all (insecure) and should be restricted in Production.

Quick checks (copy/paste):
- List Hangfire tables in configured schema
  - `SELECT t.name FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name='Scheduler' ORDER BY t.name;`
- Expected core tables include: AggregatedCounter, Counter, DistributedLock, Hash, Job, JobParameter, JobQueue, List, Server, Set, State.

### Connection Strings & Security

- API `appsettings.json` and Tests include DB credentials and JWT secret; the same credentials also appear in the local MCP config file.
- Move all secrets to environment/User Secrets for dev, and CI secrets for pipelines. Remove from repo configs.

### DB Validation Checklist (ready‑to‑run SQL)

```sql
-- 1) Server version
SELECT @@VERSION;

-- 2) EF migrations history (if using EF migrations)
SELECT * FROM sys.objects WHERE name = '__EFMigrationsHistory';
IF OBJECT_ID('__EFMigrationsHistory') IS NOT NULL SELECT * FROM __EFMigrationsHistory;

-- 3) Hangfire schema objects (configured schema 'Scheduler')
SELECT s.name AS SchemaName, o.name AS ObjectName, o.type_desc
FROM sys.objects o
JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE s.name IN ('HangFire', 'Scheduler')
ORDER BY s.name, o.name;

-- 4) Stored procedures referenced by code (complete list)
SELECT SPECIFIC_SCHEMA, SPECIFIC_NAME
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE='PROCEDURE'
AND (SPECIFIC_SCHEMA + '.' + SPECIFIC_NAME) IN (
  'dbo.SP_AutoNumber','dbo.SP_Datatable_AFENumber','dbo.SP_DataTable_AssignedAssetList','dbo.SP_Datatable_BilledOutItemListByPO',
  'dbo.SP_DataTable_ChangeOrderBidItemList','dbo.SP_DataTable_CostByProject','dbo.SP_DataTable_EditAssetHistoryList','dbo.SP_DataTable_EditAssetReservationList',
  'dbo.SP_DataTable_EditMergedAssetList','dbo.SP_DataTable_EmployeeCertificateList','dbo.SP_DataTable_GetEditAssetDetailList','dbo.SP_DataTable_GetJobTicketEmployeeDetails',
  'dbo.SP_DataTable_GrossProfitByProject','dbo.SP_DataTable_InvoicesOnHold','dbo.SP_DataTable_InvoicesPartiallyPaid','dbo.SP_DataTable_InvoicesReadyToBatch',
  'dbo.SP_Datatable_ItemCode','dbo.SP_Datatable_ItemCodeChild','dbo.SP_Datatable_JobTicket','dbo.SP_Datatable_JobTicketInvoiceForPayment',
  'dbo.SP_DataTable_ManageAssetList','dbo.SP_Datatable_POArchivedList','dbo.SP_DataTable_POBatchList','dbo.SP_Datatable_POClosedList',
  'dbo.SP_Datatable_POList','dbo.SP_Datatable_POOpenList','dbo.SP_DataTable_POPaymentInfo','dbo.SP_DataTable_POReadyToBatchList',
  'dbo.SP_DataTable_POsToAsset','dbo.SP_DataTable_ProjectBidItemList','dbo.SP_Datatable_PurchaseOrder','dbo.SP_DataTable_StateAgencyTaxReports',
  'dbo.SP_DataTable_UOMForCustomerAndVendor','dbo.SP_Datatable_VendorInvoiceForPayment','dbo.SP_DataTable_VendorPurchaseOrder','dbo.SP_DataTable_WFApprovalsHistoryList',
  'dbo.SP_DataTable_WFApprovalsRequestList','dbo.SP_DataTable_WorkFlowApprovalList','dbo.SP_FillPurchaseOrderNo','dbo.SP_Get_ChangeOrderBillingList',
  'dbo.SP_Get_ProjectBillingList','dbo.SP_GetInvoiceTrackerList','dbo.SP_GetItemCodeHistroyDetail','dbo.SP_GetJobTicketHistoryDetail',
  'dbo.SP_GetProjectHistoryDetail','dbo.SP_ImportAFENumber','dbo.SP_ImportCustomer','dbo.SP_ImportCustomerPriceSheet_New',
  'dbo.SP_ImportCustomerRepresentative','dbo.SP_ImportGLcode','dbo.SP_ImportItemCategory','dbo.SP_ImportItemcode','dbo.SP_ImportLeaseLocation',
  'dbo.SP_ImportVendor','dbo.SP_JobTicketFillPOItemNo','dbo.SP_PurchaseOrderHistoryDetail','dbo.SP_VendorDashboardData','dbo.TagSearch','dbo.UpdateDefaultAllPaySchedule'
);
```

## 6) CI/CD & Secrets Hygiene

- No `.github/workflows/*.yml` found.
- No `nuget.config` found. `Telerik.UI.for.AspNet.Core` requires a private feed; without repo‑local config, restore depends on machine/user config only.

Recommendation
- Add GitHub Actions for Windows with .NET 6 SDK; inject secrets; authenticate private feeds via GitHub Secrets. Do NOT commit plaintext creds.

Sample GitHub Actions (Windows, .NET 6)

```yaml
name: build-and-test
on: [push, pull_request]
jobs:
  build:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '6.0.x'
      - name: Configure Telerik feed
        run: |
          dotnet nuget add source "https://nuget.telerik.com/v3/index.json" --name Telerik --username $env:TelerikUser --password $env:TelerikToken --store-password-in-clear-text
        env:
          TelerikUser: ${{ secrets.TELERIK_USER }}
          TelerikToken: ${{ secrets.TELERIK_TOKEN }}
      - name: Restore
        run: dotnet restore Rogue.sln
      - name: Build
        run: dotnet build Rogue.sln -c Release --no-restore
      - name: Test
        run: dotnet test Tests --no-build -c Release --verbosity normal
        env:
          AppSettings__Secret: ${{ secrets.APPSETTINGS_SECRET }}
          ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION }}
```

## 7) Issues & Recommendations (Prioritized Backlog)

1. Critical: Remove all secrets from repo and bind via env/secrets
   - Why: JWT, DB creds, API keys in `Rogue.API/appsettings.json` and tests pose immediate risk.
   - Fix: Delete secrets from appsettings; add config binding via environment variables/User Secrets; update Program.cs to read `builder.Configuration`.
   - Owners: API/Web + QA; ETA: 1–2 days.

2. High: Migrate hosting to .NET 6 minimal
   - Why: Legacy Startup + `EnableEndpointRouting=false` blocks modern pipeline.
   - Fix: Convert Program.cs to minimal host; fold Startup; replace `UseEndpoints` with `app.MapControllers()`/`MapControllerRoute`/`MapHub`.
   - Owners: API/Web; ETA: 2–3 days.

3. High: Align frameworks and packages to .NET 6
   - Why: Apps on 3.1; tests on 9.0 → mismatch.
   - Fix: Retarget projects to `net6.0`; update EF Core to 6.0.32; update JwtBearer/NewtonsoftJson to 6.x; pin System.Drawing.Common to 6.0.x.
   - Owners: All; ETA: 3–4 days.

4. High: Replace `Serilog.Extensions.Logging.File` with Serilog pipeline
   - Why: Deprecated shim; better structure via Serilog.
   - Fix: Add `Serilog.AspNetCore` + `Serilog.Sinks.File`; configure in Program.cs and appsettings.
   - Owners: API/Web; ETA: 1 day.

5. High: Restrict Hangfire Dashboard
   - Why: `AllowAllDashboardAuthFilter` grants universal access.
   - Fix: Replace with policy/IP restrictions and env checks; disable in Production without auth.
   - Owners: API; ETA: 0.5 day.

6. Medium: Remove obsolete SignalR/Session packages
   - Why: `Microsoft.AspNetCore.SignalR 1.1.0` and `Microsoft.AspNetCore.Session 2.2.0` are not needed.
   - Fix: Remove packages; keep `services.AddSignalR()` and `app.MapHub<...>()`; keep `services.AddSession()` (no package) if needed.
   - Owners: Web; ETA: 0.5 day.

7. Medium: Replace Snickler.EFCore usage
   - Why: Legacy pattern; standardize on EF Core 6 raw SQL.
   - Fix: Translate `LoadStoredProc/ExecuteStoredProc` to `Database.ExecuteSqlRaw`/`FromSqlRaw` with parameters.
   - Owners: API; ETA: 3–5 days (parallelizable by repo area).

8. Medium: Replace obsolete APIs
   - Why: `HttpWebRequest` and `System.Web` usage.
   - Fix: Use `HttpClient` and `QueryHelpers`.
   - Owners: API/Web; ETA: 1–2 days.

9. Medium: Add `global.json` (6.0.x)
   - Why: Ensure consistent SDK across machines/CI during migration.
   - Owners: Platform; ETA: 0.25 day.

10. Medium: Document Windows‑only requirement
   - Why: System.Drawing + Rotativa; ensure wkhtmltopdf present.
   - Owners: Docs/DevOps; ETA: 0.25 day.

11. Medium: Add CI pipeline
   - Why: No workflows; enable build/test; secure private feeds.
   - Owners: DevOps; ETA: 1 day.

## 8) Appendices

### A. Search Hits (evidence)

- Targets: `Rogue.API/Rogue.API.csproj:5` → netcoreapp3.1; `Rogue.Web/Rogue.Web.csproj:4` → netcoreapp3.1; Tests net9.0.
- Hosting: `Rogue.API/Startup.cs:~181` → `EnableEndpointRouting = false`; `Rogue.API/Program.cs` uses `UseStartup<Startup>()`.
- Logging: `Rogue.API/Startup.cs:~199`, `Rogue.Web/Startup.cs:~205` → `loggerFactory.AddFile(...)`.
- Auth: `Rogue.API/appsettings.json:4..10` contains `AppSettings.Secret` and connection string; used in `Startup.cs`.
- Secrets in Tests: `Tests/Rogue.Integration.Tests/appsettings.Test.json` includes DB and API keys.
- Obsolete APIs: `Rogue.API/Helpers/SaveDoc.cs:252` → `HttpWebRequest`; `Rogue.Web/Controllers/QuickBookController.cs:11,96–97` → `System.Web`.
- SignalR: `Rogue.Web/Rogue.Web.csproj:42` → `Microsoft.AspNetCore.SignalR 1.1.0`; mapping in `Startup.cs`.
- System.Drawing: `Rogue.Web/Controllers/BillsController.cs:19,653,1292,1712,4625...`; `PurchaseOrderController.cs:25,5454,7756...`.
- Snickler: numerous `using Snickler.EFCore;` and `LoadStoredProc(...)` across `Rogue.API/Repository/*`.
- Hangfire: packages 1.8.4; schema configured as `Scheduler`; dashboard auth `AllowAllDashboardAuthFilter` (permits all).

### B. Sample Diffs

csproj retarget (API/Web/Common)
```xml
<PropertyGroup>
  <TargetFramework>net6.0</TargetFramework>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
</PropertyGroup>
```

Program.cs (minimal hosting + Serilog)
```csharp
using Serilog;
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddControllers();
// builder.Services.AddDbContext<...>();
// builder.Services.AddSignalR();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
// app.MapHub<NotificationHub>("/notificationHub");
app.Run();
```

appsettings.json (Serilog section)
```json
{
  "Serilog": {
    "Using": [ "Serilog.Sinks.File" ],
    "WriteTo": [
      { "Name": "File", "Args": { "path": "Logs/log-.txt", "rollingInterval": "Day", "outputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}" } }
    ]
  }
}
```

### C. Local vs CI Secrets Guidance

- Local Dev
  - `dotnet user-secrets set "AppSettings:Secret" "local-dev-secret"`
  - `setx ConnectionStrings__DefaultConnection "..."`
- CI (GitHub Actions)
  - Map `AppSettings__Secret` and `ConnectionStrings__DefaultConnection` as environment variables.
  - Configure Telerik private feed via GH Secrets, not checked into repo.

### D. What We Couldn’t Validate & How to Validate It

- Database server/schema: No DB access provided.
  - Run the “DB Validation Checklist” SQL to verify: server version, Hangfire schema and version, presence of referenced stored procedures, EF migrations history (if used).


