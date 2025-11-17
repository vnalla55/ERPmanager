# SoloManager 3.1 → 6 Risk Register

> Grouped by Severity. Includes mitigation, owner, due date (TBD), and EvidenceId references. Sources: Validator Corrections, Findings Log, and Reports.

## Critical
- Secrets in repository (JWT secret; Hangfire connection string)
  - Evidence: E018, E019, E024
  - Mitigation: Remove from source; rotate credentials; bind via env/UserSecrets/Key Vault; enforce via CI.
  - Owner: Instance‑3/Instance‑4
  - Due Date: TBD
- nuget.config contains plaintext Telerik credentials
  - Evidence: E020
  - Mitigation: Sanitize repo `nuget.config`; inject Telerik credentials via GitHub Secrets in CI; rotate compromised creds.
  - Owner: Instance‑4
  - Due Date: TBD
- Telerik license file committed to repo
  - Evidence: E021
  - Mitigation: Remove license file from repo; inject license/keys at build or deploy time via secret.
  - Owner: Instance‑4
  - Due Date: TBD

## High
- Minimal hosting not adopted; EndpointRouting disabled; middleware ordering issues
  - Evidence: E006, E007, E008, E009
  - Mitigation: Fold Startup into Program; remove `EnableEndpointRouting=false`; use `app.Map*` endpoints; move CORS after `UseRouting` and before `UseAuthorization`.
  - Owner: Instance‑3
  - Due Date: TBD
- EF Core misalignment (3.1 → 6.0)
  - Evidence: E001, E002, E003
  - Mitigation: Retarget to net6.0; upgrade EF packages to 6.0.x across EF users; add explicit SqlServer provider to API.
  - Owner: Instance‑1/Instance‑2
  - Due Date: TBD
- Obsolete logging shim in use (Serilog.Extensions.Logging.File)
  - Evidence: E010, E011, E013
  - Mitigation: Replace with `Serilog.AspNetCore` + `Serilog.Sinks.File`; `builder.Host.UseSerilog(...)`.
  - Owner: Instance‑1
  - Due Date: TBD
- CI/CD missing for Windows builds on .NET 6
  - Evidence: E022
  - Mitigation: Add GitHub Actions (windows-latest) with `actions/setup-dotnet@v4` for `6.0.x`; map secrets.
  - Owner: Instance‑4
  - Due Date: TBD
- Tests target net9.0 (toolchain mismatch)
  - Evidence: E004
  - Mitigation: Retarget all tests to net6.0; pin Microsoft.NET.Test.Sdk=17.9.0; align Microsoft.Extensions.* to 6.0.0.
  - Owner: Instance‑4
  - Due Date: TBD
- Hangfire Dashboard open to all
  - Evidence: E017
  - Mitigation: Restrict dashboard by role/policy/IP in Production; remove debug paths.
  - Owner: Instance‑3
  - Due Date: TBD

## Medium
- System.Drawing.Common pinned to 9.0.1 (should be 6.0.x for .NET 6)
  - Evidence: E014
  - Mitigation: Pin to 6.0.x; document Windows-only runtime dependency.
  - Owner: Instance‑1
  - Due Date: TBD
- Heavy Snickler.EFCore dependency for stored procedures
  - Evidence: E015, E026
  - Mitigation: Replace with EF Core 6 `FromSqlRaw/ExecuteSqlRaw` or ADO.NET for multi-result; parameterize all calls.
  - Owner: Instance‑2
  - Due Date: TBD
- `ExecuteSqlRaw` executing stored procedure without parameterization review
  - Evidence: E016
  - Mitigation: Ensure safe parameter passing; replace with `ExecuteSqlRaw(@"EXEC dbo.SP_Name @p0", p0)` or ADO.NET as appropriate.
  - Owner: Instance‑2
  - Due Date: TBD
- Windows prerequisites for PDF (wkhtmltopdf)
  - Evidence: E023
  - Mitigation: Verify `Rogue.Web/wwwroot/Rotativa/wkhtmltopdf.exe` is deployed and executable; add deployment smoke test.
  - Owner: Instance‑4
  - Due Date: TBD

