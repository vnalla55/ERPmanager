# SoloManager .NET 3.1 → .NET 6 — Validator Corrections

Owner: Validator Architect (read-only validation)
Date: 2025-09-26

## 1) Executive Summary
- Verdict: Amber — Target net6.0 is confirmed, but code remains on netcoreapp3.1 (API/Web) and tests net9.0; several critical security findings (secrets in repo, plaintext NuGet creds) and hosting gaps remain.

Top 10 corrections applied/noted
1. Target = .NET 6 confirmed; current targets are API/Web netcoreapp3.1; tests net9.0 (C01; E001–E004)
2. Minimal hosting not adopted; Startup used, and EndpointRouting disabled in API (C02; E006–E008)
3. JWT secret committed in `appsettings.json`; Hangfire plaintext conn string under debugger (C03; E019, E018)
4. `nuget.config` contains plaintext Telerik credentials (C04; E020)
5. Serilog file shim used; Serilog.AspNetCore + Sinks.File not configured (C05; E010–E013)
6. System.Drawing.Common pinned to 9.0.1; should be 6.0.x for net6 Windows-only (C06; E014)
7. JwtBearer and NewtonsoftJson packages at 3.x; need 6.x on retarget (C07; E011–E013)
8. Heavy Snickler.EFCore usage; plan EF6-compliant patterns (C08; E015)
9. EF `ExecuteSqlRaw` proc call present; catalog and parameterize (C08; E016)
10. Missing Instance 3 report (Hosting/Auth/JSON/APIs) (C10; Missing file)

## 2) Evidence-backed Corrections

Claim C01: “Target framework is net6.0.” (as status)
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Rogue.API.csproj
  - Line(s): 5
  - Snippet: "<TargetFramework>netcoreapp3.1</TargetFramework>" (E001)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Web\Rogue.Web.csproj
  - Line(s): 4
  - Snippet: "<TargetFramework>netcoreapp3.1</TargetFramework>" (E002)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Common\Rogue.Common.csproj
  - Line(s): 4
  - Snippet: "<TargetFramework>netstandard2.0</TargetFramework>" (E003)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Tests\Rogue.API.Tests\Rogue.API.Tests.csproj
  - Line(s): 4
  - Snippet: "<TargetFramework>net9.0</TargetFramework>" (E004)
- Verdict: Partially True (target is net6.0; current code not retargeted)
- Correction: Checklists updated to reflect current targets and required retargeting.
- Severity: Medium

Claim C02: “Minimal hosting adopted; Startup removed.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Program.cs
  - Line(s): 17
  - Snippet: "webBuilder.UseStartup<Startup>();" (E006)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Web\Program.cs
  - Line(s): 17
  - Snippet: "webBuilder.UseStartup<Startup>();" (E007)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Startup.cs
  - Line(s): 181
  - Snippet: "p.EnableEndpointRouting = false;" (E008)
- Verdict: False
- Correction: Checklist flags to fold Startup into Program, remove `EnableEndpointRouting=false`, and map endpoints.
- Severity: High

Claim C03: “Secrets handled via CI/KeyVault; not in appsettings.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\appsettings.json
  - Line(s): 4
  - Snippet: '"Secret": "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"' (E019)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Startup.cs
  - Line(s): 154–162
  - Snippet: 'UseSqlServerStorage("Server=...;User Id=rogue;Password=...;")' (E018)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Helpers\JwtHelper.cs
  - Line(s): 56, 82
  - Snippet: 'GetValue<string>("AppSettings:Secret")' (E024)
- Verdict: False
- Correction: Checklist updated; Corrections call to externalize secrets via env/UserSecrets/GH Secrets; rotate compromised secrets.
- Severity: Critical (upgraded due to committed credentials)

Claim C04: “nuget.config has no plaintext credentials.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\nuget.config
  - Line(s): 9–10
  - Snippet: '<add key="Username" ... />' and '<add key="ClearTextPassword" ... />' (E020)
- Verdict: False
- Correction: Remove credentials from repo; use GH Secrets (TELERIK_USERNAME, TELERIK_PASSWORD) in CI restore.
- Severity: Critical

Claim C05: “Serilog.AspNetCore + File sink in use; no file shim.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Startup.cs (logging)
  - Line(s): 264
  - Snippet: 'loggerFactory.AddFile(...)' (E010)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Rogue.API.csproj (packages)
  - Line(s): 28
  - Snippet: '<PackageReference Include="Serilog.Extensions.Logging.File" Version="2.0.0" />' (E011)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Web\Rogue.Web.csproj
  - Line(s): 49
  - Snippet: '<PackageReference Include="Serilog.Extensions.Logging.File" Version="2.0.0" />' (E013)
- Verdict: False
- Correction: Replace with `Serilog.AspNetCore` + `Serilog.Sinks.File`; bootstrap via `builder.Host.UseSerilog()`.
- Severity: High

Claim C06: “System.Drawing.Common pinned to 6.0.x (Windows-only).”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Rogue.API.csproj
  - Line(s): 33
  - Snippet: '<PackageReference Include="System.Drawing.Common" Version="9.0.1" />' (E014)
- Verdict: False
- Correction: Pin to 6.0.x for net6; document Windows-only.
- Severity: Medium

Claim C07: “JwtBearer 6.x and NewtonsoftJson 6.x throughout.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Rogue.API.csproj
  - Line(s): 23–24
  - Snippet: JwtBearer 3.1.15; NewtonsoftJson 3.1.15 (E011–E012)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.Web\Rogue.Web.csproj
  - Line(s): 39–42
  - Snippet: NewtonsoftJson 3.0.0; Session 2.2.0; SignalR 1.1.0 (E013)
- Verdict: False
- Correction: Upgrade to 6.x with retargeting to net6.0; remove legacy Session/SignalR server package references.
- Severity: High

Claim C08: “Stored procedure usage inventoried and EF6-compatible plan set.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Repository\CustomerRepo.cs
  - Line(s): 965–971
  - Snippet: 'db.LoadStoredProc("dbo.SP_ImportCustomer", ...).ExecuteStoredProc(...)' (E015)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Repository\SchedulingHelper.cs
  - Line(s): 175
  - Snippet: 'db.Database.ExecuteSqlRaw("EXEC dbo.SP_UpdateJobTicketInvoiceWithOpenInvoiceLive");' (E016)
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Migration Documentation\Instance2_SP_Inventory.csv
  - Line(s): 2–12
  - Snippet: 'Snickler.LoadStoredProc ... dbo.SP_*' (E026)
- Verdict: Partially True (inventory exists; modernization not applied). DB validation: 61/62 SPs present; missing dbo.SP_Datatable_PurchaseOrder. [E104]
- Correction: Adopt EF6 patterns (`FromSqlRaw`/`ExecuteSqlRaw`) or ADO.NET for multi-result.
- Severity: Medium

Claim C09: “Hangfire SQL storage configured securely.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Rogue.API\Startup.cs
  - Line(s): 151–178
  - Snippet: 'SetDataCompatibilityLevel(Version_170)' and 'SchemaName = "Scheduler"' and plaintext conn string under debugger (E018)
- Verdict: Partially True (config ok; insecure secret present). DB validated: 9 Scheduler tables present. [Scheduler].[Schema] exists but has 0 rows (no Version recorded). [E102][E105]
- Correction: Remove plaintext; bind from configuration; keep Scheduler schema and compatibility 1.7.
- Severity: High

Claim C10: “All Instance reports exist.”
- Evidence:
  - File: C:\Users\Stephen Baltazar\Solomanager-dev\Migration Documentation\Report_Hosting-Auth-JSON-APIs.md
  - Line(s): n/a
  - Snippet: "File not found" (missing)
- Verdict: False
- Correction: Author the missing report or consolidate into other reports with clear sections.
- Severity: Medium

## 3) Severity Changes
- Secrets in repo (JWT secret; Hangfire conn string) → Critical (was Medium) — direct credential exposure in source.
- NuGet plaintext Telerik credentials → Critical — compromise risk of private feed/account.
- Minimal hosting gap → High — blocks net6 migration readiness; routing/auth lifecycles differ.
- System.Drawing.Common mismatch → Medium — runtime/platform risk, but contained by Windows-only deployment.

## 4) Open Items (Unvalidated) and How to Validate
- Hangfire DB schema version (Scheduler)
  - How to validate (read-only):
    1) SELECT @@VERSION;
    2) Verify Scheduler tables exist; 3) SELECT TOP(1) Version FROM [Scheduler].[Schema].
    3) Confirm no orphaned jobs/queues.
- Stored procedures existence (all referenced)
  - How to validate: Run the checklist script block in Report_Database-and-DataAccess.md (DB Validation Checklist section) and diff missing names.
- CI/CD enforcement
  - How to validate: Add .github/workflows pipeline with actions/setup-dotnet 6.x; ensure restore/build/test succeed on windows-latest; secrets mapped (AppSettings__Secret, TELERIK_*).
- Telerik license handling
  - How to validate: Remove license file from repo; inject via secret at build; confirm app runs with license when env var present.

## 5) Final Recommended Next Actions
1) Retarget projects to net6.0 (API/Web/Common) and update packages (EF Core 6, JwtBearer 6.x, NewtonsoftJson 6.x, Serilog.AspNetCore + Sinks.File). Acceptance: projects build on net6; no package downgrade warnings.
2) Adopt minimal hosting in Program.cs; remove Startup; fix pipeline order; replace UseEndpoints with app.Map*. Acceptance: app starts; endpoint routing works; integration tests pass.
3) Secrets remediation: remove plaintext JWT secret and Hangfire conn string from repo; rotate credentials; bind via env/UserSecrets/KeyVault. Acceptance: no secrets in repo; runtime reads from configuration provider.
4) Replace Serilog file shim with Serilog pipeline. Acceptance: logs written via Serilog; no loggerFactory.AddFile usages left.
5) EF/SP modernization: replace Snickler usages with EF6 or ADO.NET patterns; parameterize. Acceptance: representative SP paths executed in tests without runtime errors.
6) CI setup: add Windows GitHub Actions with dotnet 6.0.x; restore Telerik via secrets; run tests. Acceptance: successful pipeline on PR with secrets mapping.
7) Pin System.Drawing.Common to 6.0.x and document Windows-only deployment. Acceptance: builds and image operations run on Windows host.
8) Author missing Hosting/Auth/JSON/APIs report (or merge into existing reports) and include Validator Errata references. Acceptance: report present with errata header.
