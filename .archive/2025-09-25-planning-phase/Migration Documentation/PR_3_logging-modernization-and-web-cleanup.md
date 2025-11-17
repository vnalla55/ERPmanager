Title: feat(web/api): logging modernization + web cleanup (PR 3)

Summary
- Replace Serilog.Extensions.Logging.File with Serilog.AspNetCore + Serilog.Sinks.File and wire via UseSerilog(ReadFrom.Configuration).
- Adopt minimal hosting routing (app.Map*) and remove legacy EnableEndpointRouting=false/UseEndpoints.
- Remove obsolete Session/SignalR server package refs from Web; retain native net6 services only as needed.
- Optional: restrict Hangfire Dashboard for non‑Development.

Scope (Files)
- Serilog pipeline & config:
  - Rogue.API/Program.cs
  - Rogue.Web/Program.cs
  - Rogue.API/appsettings.json
  - Rogue.Web/appsettings.json
- Minimal hosting alignment (legacy Startup cleaned/not used):
  - Rogue.API/Startup.cs
  - Rogue.Web/Startup.cs
- Obsolete web bits removed:
  - Rogue.Web/Rogue.Web.csproj (no Microsoft.AspNetCore.Session 2.2 or SignalR 1.1)
- Optional (included):
  - Rogue.API/Helpers/HangfireDashboardAuthFilter.cs (restrict dashboard)

Risks
- Config drift in appsettings*.json; coordinate with Instance‑4 secrets/CI work.
- Dashboard restriction may impact QA smoke checks; document bypass for DEV.

Rollback
- Revert Program/Startup diffs and appsettings Serilog blocks; restore previous logging shim if absolutely necessary.

Validation
- Run API/Web, confirm Logs/log-*.txt gets a startup line and sample request lines.
- Hit /swagger, a sample controller, and (if included) confirm /hangfire rejects anonymous in non‑DEV.

Evidence IDs (E‑4xx)
- E406, E407: appsettings Serilog File sink (API/Web)
- E408, E409: Program.cs startup log entry (API/Web)
- E410, E411: Package states (Web clean; API logging packages present)
- E412, E413: Runtime log files present (Web/API)
- E416, E417: Serilog.Settings.Configuration present (API/Web)

Notes
- Runtime verification from this environment is blocked by private Telerik feed (NU1301). Validation must run in CI or a dev machine with Telerik credentials configured.
