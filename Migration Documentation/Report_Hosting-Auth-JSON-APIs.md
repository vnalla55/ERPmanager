Implementer Notes — Instance 3 (Hosting/Auth/JSON/Obsolete APIs)

Summary
- Migrated API and Web to .NET 6 minimal hosting (single `Program.cs`).
- Replaced legacy endpoint routing with `app.Map*` methods.
- Moved JWT secret out of repo; bind via env/User Secrets `AppSettings__Secret`.
- Switched logging to Serilog pipeline (`builder.Host.UseSerilog`) with File sink via appsettings `Serilog` section.
  - Uses `Serilog.Settings.Configuration` to bind sinks/levels from configuration.
- Replaced obsolete `HttpWebRequest` with `HttpClient`.
- Restricted Hangfire Dashboard with role/claim/IP policy.

Key Changes (by file)
- API minimal hosting: `Rogue.API/Program.cs`
  - Adds Serilog pipeline reading from `Serilog` section (WriteTo: File).
  - Registers DI from former Startup, DB context, CORS, Swagger, Hangfire 1.8 server.
  - JWT: reads `builder.Configuration["AppSettings:Secret"]` and configures `JwtBearer`.
  - Pipeline order: `UseRouting` → `UseCors` → `UseAuthentication` → `UseAuthorization` → `MapControllers`.
  - Static files preserved at `/Resources` with CORS header.
  - Schedules recurring jobs via `ISchedulingHelper`.

- Web minimal hosting: `Rogue.Web/Program.cs`
  - Adds Serilog pipeline (reads `Serilog` section; File sink configured).
  - `Serilog.Settings.Configuration` referenced for configuration-based sink wiring.
  - Moves MVC/Session/Notyf/SignalR/HttpClient registrations into Program.
  - Pipeline order updated; maps routes and `MapHub<NotificationHub>("/notificationHub")`.
  - Preserves custom routes and Rotativa setup.

- JWT secret removed from repo: `Rogue.API/appsettings.json`
  - `AppSettings:Secret` now blank; load at runtime via env or user-secrets.

- Obsolete APIs
  - `Rogue.API/Helpers/SaveDoc.cs`: `HttpWebRequest` -> `HttpClient` for image fetch (base64 conversion).

- Hangfire Dashboard policy
  - `Rogue.API/Helpers/HangfireDashboardAuthFilter.cs`: new `AllowRestrictedDashboardAuthFilter` restricts access.
  - Behavior: allow all in Development; otherwise allow if request IP is in `Hangfire:AllowedIPs` or user has role `Admin`, claim `HangfireAccess=true|1`, or role claim `HangfireAdmin`.

Local Setup
- API JWT secret (required for auth):
  - Windows PowerShell (session): `setx AppSettings__Secret "<your-strong-secret>"`
  - dotnet user-secrets (API project dir): `dotnet user-secrets set AppSettings:Secret "<your-strong-secret>"`

- Optional Hangfire allowlist:
  - Add to `appsettings.{Environment}.json`:
    "Hangfire": { "AllowedIPs": ["127.0.0.1", "::1", "10.0.0.12"] }

Serilog Configuration (current)
- appsettings (API/Web):
  - `Serilog:WriteTo: File` with `path = Logs/log-.txt`, `rollingInterval = Day`, `shared = true`.
  - `outputTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}"`.
- Program.cs (API/Web): emits a startup `Log.Information(...)` entry to validate sink.

Validation Checklist
- API starts and serves controllers under minimal hosting.
- Web starts, sessions/SignalR function, routes resolved.
- `/hangfire` blocked for anonymous users in non-Development.
- No usages of `HttpWebRequest` remain in solution.
- Serilog writes to `Logs/log-*.txt` (daily rolling) using configured template.

Instance-1 Notes
- Verified minimal hosting present in `Rogue.API/Program.cs` and `Rogue.Web/Program.cs` (E400–E401).
- Confirmed session and SignalR configured via built-in services; obsolete packages removed from Web csproj (E214).
- No code changes required for hosting in Instance-1.

Evidence IDs
- E400: API minimal hosting `Rogue.API/Program.cs`
- E401: Web minimal hosting `Rogue.Web/Program.cs`
- E402: JWT secret removed `Rogue.API/appsettings.json`
- E403: Obsolete API replaced `Rogue.API/Helpers/SaveDoc.cs`
- E404: Hangfire policy `Rogue.API/Helpers/HangfireDashboardAuthFilter.cs`
- E406: Serilog File sink configured (API) `Rogue.API/appsettings.json`
- E407: Serilog File sink configured (Web) `Rogue.Web/appsettings.json`
- E408: Serilog startup log (API) `Rogue.API/Program.cs`
- E409: Serilog startup log (Web) `Rogue.Web/Program.cs`
