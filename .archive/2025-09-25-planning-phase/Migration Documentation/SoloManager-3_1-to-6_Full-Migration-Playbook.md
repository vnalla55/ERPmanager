# SoloManager 3.1 → 6 Full Migration Playbook

> Source: Validator‑corrected materials only. Target = net6.0 (Windows-only deployment for PDF/imaging).
> Prefer Validator corrections where conflicts exist. Evidence cited by EvidenceId.

## 1. Executive Summary (Final Verdict + Risks)
- Verdict: Amber — Migration to .NET 6 is feasible, with notable risks to address before merge.
- Key risks (with evidence):
  - Secrets committed in repo (JWT secret; Hangfire conn string) [E018, E019, E024].
  - Plaintext Telerik credentials in `nuget.config` [E020] and license file in repo [E021].
  - Minimal hosting not adopted; EndpointRouting disabled and middleware order issues [E006, E007, E008, E009].
  - EF Core 3.1 in codebase; packages and projects not aligned to 6.x [E001–E003].
  - Obsolete logging shim: `Serilog.Extensions.Logging.File` instead of Serilog pipeline [E010–E013].
  - System.Drawing.Common pinned to 9.0.1; must be 6.0.x for .NET 6 Windows [E014].
  - Heavy Snickler.EFCore stored procedure usage and raw SQL patterns [E015, E016, E026].
- Mitigations exist in the sections below and in the Risk Register.

## 2. Scope & Target
- Target Framework: net6.0 across API, Web, Common, and tests (retarget tests from net9.0) [E001–E004].
- OS Target: Windows-only hosting explicitly documented due to Rotativa/wkhtmltopdf and System.Drawing usage [E023; Report_Tests-CI-CD-and-Licensing.md].
- Out of scope: Any non-net6 content; prior references superseded by net6.0 (see Validator Corrections and Findings Log entries).

## 3. Final Step-by-Step Plan (Numbered, Owners, Acceptance Criteria)
1) Retarget and align packages (Owner: Instance‑1)
   - Actions: Retarget API/Web to net6.0; upgrade EF Core, JwtBearer, NewtonsoftJson to 6.x; replace `Serilog.Extensions.Logging.File` with `Serilog.AspNetCore` + `Serilog.Sinks.File`; pin System.Drawing.Common to 6.0.x.
   - Evidence: [E001–E003], [E011–E014].
   - Acceptance: Projects compile on net6.0; no references to `Serilog.Extensions.Logging.File`; System.Drawing.Common=6.0.x; Swagger/JSON compile with 6.x packages.

2) Adopt minimal hosting & fix middleware (Owner: Instance‑3)
   - Actions: Fold Startup into Program; remove `EnableEndpointRouting=false`; map endpoints with `app.MapControllers()`/`MapControllerRoute`/`MapHub`; correct CORS/Auth ordering.
   - Evidence: [E006–E009].
   - Acceptance: App boots on net6.0; endpoint routing functional; CORS after `UseRouting` and before `UseAuthorization`.

3) Authentication & secrets remediation (Owner: Instance‑3/4)
   - Actions: Upgrade JwtBearer to 6.x; remove committed JWT secret and Hangfire conn string; bind via env/UserSecrets/Key Vault; update JwtHelper binding.
   - Evidence: [E012, E018, E019, E024].
   - Acceptance: No plaintext secrets in repo; `AppSettings__Secret` provided at runtime; auth middleware validates tokens.

4) JSON and obsolete API replacements (Owner: Instance‑3)
   - Actions: Keep `Microsoft.AspNetCore.Mvc.NewtonsoftJson` 6.x for parity; replace `HttpWebRequest` with `HttpClient`; replace `System.Web` HttpUtility with `QueryHelpers`.
   - Evidence: [E012, E013].
   - Acceptance: Controllers compile with Newtonsoft 6.x; obsolete usages removed; integration paths pass.

5) EF/SP modernization (Owner: Instance‑2)
   - Actions: Upgrade EF Core to 6.x; replace Snickler patterns with `FromSqlRaw/ExecuteSqlRaw` or ADO.NET for multi-result; parameterize.
   - Evidence: [E015, E016, E026].
   - Acceptance: All SP paths switched to EF6‑supported patterns; DB validation checklist passes; smoke tests succeed.

6) Hangfire hardening (Owner: Instance‑2/3)
   - Actions: Keep SQL storage with schema `Scheduler`; restrict dashboard; remove plaintext connection string.
   - Evidence: [E017, E018].
   - Acceptance: Dashboard gated in PROD; storage configured via configuration providers; schema validated (see SQL checklist).

7) Tests, CI/CD, licensing and Windows prereqs (Owner: Instance‑4)
   - Actions: Retarget tests to net6.0; pin Microsoft.NET.Test.Sdk=17.9.0; downgrade Microsoft.Extensions.* in Integration Tests to 6.0.0; add Windows GH Actions workflow with setup‑dotnet 6.x; sanitize `nuget.config`; inject Telerik creds via secrets; verify wkhtmltopdf.
   - Evidence: [E004, E020–E023].
   - Acceptance: CI pipeline green on Windows; no plaintext creds; wkhtmltopdf present and versioned during deployment.

## 4. Code & Packages Decisions
- EF Core 6: Upgrade `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.SqlServer` to 6.0.x across EF users; add explicit provider to API (Report_Code-and-Packages.md; Report_Database-and-DataAccess.md).
- Serilog pipeline: Remove `loggerFactory.AddFile` and `Serilog.Extensions.Logging.File`; add `Serilog.AspNetCore` + `Serilog.Sinks.File`; bootstrap via `builder.Host.UseSerilog(...)` [E010–E013].
- Newtonsoft parity: Retain `Microsoft.AspNetCore.Mvc.NewtonsoftJson` 6.x initially for compatibility; consider staged move to System.Text.Json later (Report_Code-and-Packages.md).
- System.Drawing: Pin `System.Drawing.Common` to 6.0.x and document Windows-only runtime [E014].

## 5. Hosting/Auth/JSON & Obsolete API Replacements (Concrete Patterns)
- Minimal hosting (Program.cs):
  - Configure services via `builder.Services.AddControllers().AddNewtonsoftJson(...)`.
  - Map endpoints with `app.MapControllers()` / `app.MapControllerRoute(...)` / `app.MapHub<...>(...)`.
  - Remove `EnableEndpointRouting=false` and `UseEndpoints` patterns [E006–E009].
- JWT auth:
  - `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` (packages at 6.x).
  - Bind `AppSettings:Secret` from env/UserSecrets/KeyVault; remove secrets from repo [E019, E024].
- Logging:
  - `builder.Host.UseSerilog((ctx,cfg)=>cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.File("Logs/app-.log", rollingInterval: Day))` [E010–E013].
- Obsolete APIs:
  - Replace `HttpWebRequest` with `IHttpClientFactory` + `HttpClient`.
  - Replace `System.Web` HttpUtility with `Microsoft.AspNetCore.WebUtilities.QueryHelpers` (Report_Code-and-Packages.md).

## 6. DB/EF/SP/Hangfire Validation Guide (with SQL Checklist)
- EF/Packages:
  - Confirm EF Core packages at 6.0.x; provider `Microsoft.EntityFrameworkCore.SqlServer` present in API (Report_Database-and-DataAccess.md).
- Stored procedures:
  - Inventory from `Instance2_SP_Inventory.csv` and `Instance2_SP_List.txt`; ensure all required SPs exist before runtime [E026].
- Hangfire (schema `Scheduler`):
  - Validate tables and schema version; restrict dashboard (Report_Database-and-DataAccess.md; [E017, E018]).

Ready SQL checklist (extracts; run per target DB):

1) Hangfire core tables under `Scheduler` schema
```
DECLARE @Schema sysname = N'Scheduler';
SELECT s.name AS [Schema], t.name AS [Table]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = @Schema
  AND t.name IN (N'Job',N'State',N'Hash',N'Set',N'List',N'Counter',N'Server',N'JobQueue',N'JobParameter')
ORDER BY t.name;
```

2) Hangfire schema version
```
DECLARE @Schema sysname = N'Scheduler';
DECLARE @sql nvarchar(max) = N'SELECT TOP (1) Version FROM ' + QUOTENAME(@Schema) + N'.[Schema]';
BEGIN TRY
    EXEC sp_executesql @sql;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS ErrorNumber, ERROR_MESSAGE() AS ErrorMessage;
END CATCH;
```

3) Stored procedures required by application (sample set)
```
DECLARE @ExpectedProcedures TABLE (Name sysname);
INSERT INTO @ExpectedProcedures (Name) VALUES
(N'SP_AutoNumber'), (N'SP_Datatable_AFENumber'), (N'SP_ImportCustomer'),
(N'BulkInsertProcessBills'), (N'GetJobTicketDetailsByJobClassType'),
(N'SP_UpdateJobTicketInvoiceWithOpenInvoiceLive');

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

## 7. Tests/CI‑CD/Licensing/Secrets
- Tests:
  - Retarget all test projects to net6.0; pin Microsoft.NET.Test.Sdk=17.9.0; set Microsoft.Extensions.* to 6.0.0 in Integration Tests [E004].
- CI/CD (Windows runners):
  - Add GitHub Actions workflow using `actions/setup-dotnet@v4` with `dotnet-version: 6.0.x`; map `AppSettings__Secret`, `TELERIK_USERNAME`, `TELERIK_PASSWORD` from GH Secrets [E022].
- Licensing/Secrets:
  - Remove plaintext Telerik credentials from `nuget.config`; inject via CI secrets [E020]. Remove Telerik license file from repo; use build-time secret injection [E021].
  - Remove JWT secret and Hangfire conn string from source; rotate and bind via env/UserSecrets/Key Vault [E018, E019, E024].
- Windows prerequisites:
  - Ensure `Rogue.Web/wwwroot/Rotativa/wkhtmltopdf.exe` is deployed and executable [E023]; add smoke check to deployment.

## 8. Open Items (Post‑Migration Hardening)
- Hangfire DB schema version confirmation and orphaned jobs check (see SQL checklist) — pending run against target DB.
- Stored procedure existence coverage for full list in `Instance2_SP_List.txt` — confirm against target DB.
- CI pipeline enforcement on PRs — add and validate `.github/workflows` on Windows.
- Telerik license handling — move to CI injection and verify runtime behavior.
- Missing consolidated Hosting/Auth/JSON/APIs report — covered here; keep errata in linked reports per Validator note.

## 9. Change Log (What Validator Corrected)
- Target confirmation: net6.0; current projects at netcoreapp3.1 and tests at net9.0 (C01) [E001–E004].
- Minimal hosting gap documented; `EnableEndpointRouting=false` flagged (C02) [E006–E008].
- Secrets in repo (JWT; Hangfire) flagged Critical (C03) [E018–E019, E024].
- `nuget.config` plaintext Telerik credentials flagged Critical (C04) [E020]; Telerik license in repo [E021].
- Logging shim replacement required (C05) [E010–E013].
- System.Drawing.Common version mismatch corrected to 6.0.x guidance (C06) [E014].
- JwtBearer/NewtonsoftJson upgrades to 6.x on retarget (C07) [E012–E013].
- Snickler/ExecuteSqlRaw usage cataloged; modernization guidance (C08) [E015–E016, E026].
- Missing Instance‑3 report noted; content consolidated into other reports (C10).
