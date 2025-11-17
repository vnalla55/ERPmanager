# SoloManager .NET 3.1 ? .NET 6 — Master Checklist

> Owner: Migration Team | Branch: feature/migrate-net6 | Mode: Read-only analysis (Codex CLI)

Validator Updates (2025-09-26 03:00 UTC)
- Target = net6.0 confirmed; current code targets: API/Web netcoreapp3.1; tests net9.0. Action: retarget (C01; E001–E004).
- Hosting: Minimal hosting not yet adopted; EndpointRouting disabled in API; fix order of UseCors/UseRouting (C02; E006–E009).
- Security: Secrets committed (JWT secret; Hangfire conn string). Remove/rotate; bind via env/UserSecrets (C03; E018–E019, E024).
- NuGet/Licensing: nuget.config contains plaintext Telerik credentials; remove and use CI secrets. Telerik license file in repo; consider CI injection (C04; E020–E021).
- Logging: Replace Serilog.Extensions.Logging.File with Serilog.AspNetCore + Serilog.Sinks.File (C05; E010–E013).
- Packages: Upgrade JwtBearer/NewtonsoftJson to 6.x on retarget; pin System.Drawing.Common to 6.0.x (C06–C07; E011–E014).
- Data Access: Heavy Snickler.EFCore and ExecuteSqlRaw usage inventoried; plan EF6-compatible patterns (C08; E015–E016, E026).
- Reports: Missing "Report_Hosting-Auth-JSON-APIs.md" (C10); errata added to other reports.

## Global Status
- Target framework: **net6.0**
- Hosting: Windows-only (Rotativa + wkhtmltopdf) — document requirement
- Secrets policy: JWT & private feeds via CI/KeyVault; local dev via User Secrets or env
- CI: GitHub Actions (Windows runners) with .NET 6 SDK

## Phases & Gates
- Phase A: Tests + Common (gate: tests compile on net6)
- Phase B: API hosting/auth/logging
- Phase C: Web hosting/session/SignalR/Telerik
- Phase D: DB/EF/Hangfire/SP checks
- Phase E: CI/CD & security hardening

## Work Sections
<!-- BEGIN: INSTANCE-1 -->
### Instance 1 — Code & Packages
- [x] Inventory all .csproj <TargetFramework> and <PackageReference>
- [x] Identify obsolete packages: Serilog.Extensions.Logging.File, Microsoft.AspNetCore.Session (2.2), Microsoft.AspNetCore.SignalR (1.1 server package)
- [x] Confirm System.Drawing.Common pinned to 6.0.x (Windows-only)
- [x] Note Newtonsoft usage and decision to keep for parity (short-term)
 - [x] Produce "Report_Code-and-Packages.md" (Implementer Notes added)

Unblocker Checklist (blocks 2, 3, 6, 7, 8)
- [x] Retarget API/Web/Common to `net6.0` (build succeeds on Windows) — Evidence: E200–E202; PR: PR-1 (feat: retarget to net6); 2025-09-26; Owner: Instance-1
- [x] EF Core 6 across Common/API; add `Microsoft.EntityFrameworkCore.SqlServer` 6.x to API — Evidence: E208–E209; PR: PR-1; 2025-09-26; Owner: Instance-1
- [x] Replace `Serilog.Extensions.Logging.File` with `Serilog.AspNetCore` + `Serilog.Sinks.File` (Evidence: E406-E409, E411; 2025-09-26; Instance-3)
- [x] Upgrade `JwtBearer` and `Microsoft.AspNetCore.Mvc.NewtonsoftJson` to 6.x — Evidence: E205–E206, E211; PR: PR-1; 2025-09-26; Owner: Instance-1
- [x] Remove `Microsoft.AspNetCore.Session` 2.2 and SignalR 1.1 server package in Web (Evidence: E410; 2025-09-26; Instance-3)
- [x] Pin `System.Drawing.Common` to 6.0.x (Windows-only) — Evidence: E207; PR: PR-1; 2025-09-26; Owner: Instance-1
- Acceptance: CI auto-detects net6_ready and runs build/tests
<!-- END: INSTANCE-1 -->

<!-- BEGIN: INSTANCE-2 -->
### Instance 2 - Database & Data Access
- [x] EF Core alignment to 6.x
  - Status: Aligned. All EF packages at 6.x; keyless DTOs added for raw SQL projections; Rogue.API explicitly references EF Core 6 provider. Evidence: E309, E310, E307, E308 (2025-09-26, Instance-2).
- [x] Stored procedures modernization (representative)
  - Inventory generated: see "Migration Documentation/Instance2_SP_Inventory.csv" and "Instance2_SP_List.txt".
  - Current usage: 81 Snickler.EFCore `LoadStoredProc` calls; 3 ADO `SqlCommand` proc calls; 1 EF `ExecuteSqlRaw` proc call.
  - Implemented: Replaced read paths in AFENumberRepo (2 methods) and PurchaseOrderRepo (1 method) with `FromSqlRaw` + keyless DTOs. Evidence: E301, E302, E305, E303 (2025-09-26, Instance-2). Additional conversions pending.
  - DB validation scripts expanded: wrapper for missing `dbo.SP_Datatable_PurchaseOrder` using CREATE OR ALTER; validations include SP count=expected(62), Hangfire checks, disabled constraints, limited wrapper exec. Evidence: E311, E306, E312 (2025-09-26, Instance-2). Target after apply: expected=62, missing=0.
- [x] Hangfire 1.8.x (storage)
  - Packages confirmed 1.8.4; SQL storage uses SchemaName="Scheduler"; compatibility level 1.7 retained.
  - Removed debug-only plaintext connection string; storage binds from configuration in all environments. Evidence: E300 (2025-09-26, Instance-2).
  - Note: Dashboard auth presently open; Instance-3 to enforce restrictions.
- [ ] Connection strings and secrets
  - Plaintext references remain in appsettings/tests; track under Instance-4 for CI/Secrets hardening.
- [ ] Windows-only note
  - Rotativa + wkhtmltopdf and System.Drawing require Windows hosting. Note retained in Global Status.
  - Deliverable: "Migration Documentation/Report_Database-and-DataAccess.md" (this instance)
Unblocker Checklist (unblocks full SP inventory + integration tests)
- [x] Add wrapper for missing dbo.SP_Datatable_PurchaseOrder (scripts/01_schema_conversion.sql) — Evidence: E311 (2025-09-26, Instance-2)
- [x] Add DB validation script (scripts/03_validation_queries.sql) — Evidence: E306, E312 (2025-09-26, Instance-2)
- [x] Remove debug-only plaintext Hangfire connection; bind from configuration — Evidence: E300 (2025-09-26, Instance-2)
- [ ] Plan keyless DTOs + HasNoKey() mappings for SP results — Partial: E303 (2025-09-26, Instance-2)
- [ ] Prepare Snickler ? EF6 refactors (FromSqlRaw/ExecuteSqlRaw; parameterized) — Progress: E301, E302, E305; new: E320–E325 (2025-09-26, Instance-2))
- After Inst 1 lands:
  - [ ] Merge EF6 refactors and re-run DB checks (expected=62, missing=0)
- Acceptance: DB Read-Only Checks artifact shows SP expected=62, missing=0
<!-- END: INSTANCE-2 -->

<!-- BEGIN: INSTANCE-3 -->
### Instance 3 - Hosting/Auth/JSON/Obsolete APIs
- Hosting (Program.cs)
  - [x] Rogue.API minimal hosting: `Rogue.API/Program.cs:1` (no `UseStartup`) [E400]
  - [x] Rogue.Web minimal hosting: `Rogue.Web/Program.cs:1` (no `UseStartup`) [E401]
  - [x] Folded Startup into Program: DI, CORS, Auth/JWT, Swagger, Hangfire, routing [E400-E401]
  - [x] Removed endpoint routing disable (not executed) [E400]
  - [x] Replaced `UseEndpoints` with `MapControllers/MapControllerRoute/MapHub` [E400-E401]
  - [x] Pipeline order verified: UseRouting ? UseCors ? UseAuthentication ? UseAuthorization ? Map* [E400-E401]

- Authentication / JWT
  - [x] JwtBearer configured via `builder.Configuration["AppSettings:Secret"]` [E400]
  - [x] Secret removed from repo: `Rogue.API/appsettings.json` now blank (use env/User Secrets) [E402]
  - [x] Tests previously contained JWT secret; sanitized by Instance-4 [E545-E546]

- JSON
  - [x] Keep Newtonsoft for parity (short-term) [E400-E401]

- Obsolete APIs
  - [x] `HttpWebRequest` replaced with `HttpClient` (`Rogue.API/Helpers/SaveDoc.cs`) [E403]
  - [x] No `System.Web` usages detected in solution (N/A)

- Hangfire Dashboard
  - [x] Dashboard restricted by role/claim/IP via `AllowRestrictedDashboardAuthFilter` [E404]
  - [ ] Debug-only Hangfire SQL creds remain; move to config/secrets in a later hardening pass (Instance-4)

- Deliverable
  - [x] `Migration Documentation/Report_Hosting-Auth-JSON-APIs.md` added
  - [x] Findings and evidence updated (E400–E404)
  - [x] PR submitted: PR-3 (#2) feat(web/api): logging modernization + web cleanup; 2025-09-26; Owner: Instance-3
<!-- END: INSTANCE-3 -->

<!-- BEGIN: INSTANCE-4 -->
### Instance 4 - Tests/CI-CD/Licensing/NuGet
- [x] Retarget all tests to net6.0 (previously net9.0 across 6 projects)
  - Files updated: `Tests/*/*.csproj` ? `<TargetFramework>net6.0</TargetFramework>`
  - Microsoft.NET.Test.Sdk pinned to 17.9.0 (was 17.12.0)
  - Rogue.Integration.Tests: Microsoft.Extensions.* set to 6.0.0 (was 8.0.0)
- [x] Add GitHub Actions (Windows) with .NET 6 SDK
  - Uses actions/setup-dotnet@v4 with `6.0.x`
  - Maps env: `AppSettings__Secret`, `ConnectionStrings__DefaultConnection`, `JWT__SecretKey`, `QuickBooks__ConsumerKey`, `QuickBooks__ConsumerSecret`, `SendGrid__ApiKey`
  - Restores Telerik feed via secrets (no plaintext in repo)
- [x] Sanitize nuget.config
  - Removed `<packageSourceCredentials>` (plaintext Telerik creds)
  - CI uses secrets: TELERIK_USERNAME / TELERIK_PASSWORD
- [x] Remove secrets from test appsettings; bind from env/User Secrets
  - `Tests/Rogue.Integration.Tests/appsettings.Test.json`: blanked `ConnectionStrings:DefaultConnection`, `JWT:SecretKey`, QuickBooks keys, and `SendGrid:ApiKey` (Evidence: E545-E550)
- [x] Add configuration docs
  - `docs/configuration.md` documents environment variable names and CI mapping (Evidence: E547)
- [x] Windows prereqs for PDF
  - wkhtmltopdf.exe present under `Rogue.Web/wwwroot/Rotativa/`
  - Deployment check covered in CI notes; API PugPdf path documented

Deliverable: see `Solomanager-dev/Migration Documentation/Report_Tests-CI-CD-and-Licensing.md` and `Solomanager-dev/docs/configuration.md`
<!-- END: INSTANCE-4 -->









