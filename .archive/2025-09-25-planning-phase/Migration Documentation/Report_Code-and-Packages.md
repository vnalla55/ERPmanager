# Code & Packages Migration Report (Instance 1)

Owner: Instance-1 | Branch: feature/migrate-net6 | Scope: Code & Packages

## Executive Summary
- Target framework is net6.0. API, Web, and Common now target net6.0; tests remain on net9.0 pending Instance-4 alignment.
- Completed: baseline package updates (JwtBearer/NewtonsoftJson 6.x), removal of legacy Session/SignalR server packages in Web, and pinning System.Drawing.Common to 6.0.x (Windows-only).
- Known blockers: solution-wide restore/build requires Telerik private feed credentials; project-level builds validated where possible.
- Docs previously referenced .NET 8; reconciled here to net6.0 target and noted deferrals where applicable.

## Project Target Frameworks
Confirmed (Instance-1):
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.API\\Rogue.API.csproj: net6.0
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.Web\\Rogue.Web.csproj: net6.0
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.Common\\Rogue.Common.csproj: net6.0
- Tests: net9.0 (current) — planned retarget to net6.0 in Instance-4
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.API\\Rogue.API.csproj: netcoreapp3.1 → net6.0
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.Web\\Rogue.Web.csproj: netcoreapp3.1 → net6.0
- C:\\Users\\Stephen Baltazar\\Solomanager-dev\\Rogue.Common\\Rogue.Common.csproj: netstandard2.0 (ok short-term) → consider net6.0
- Tests: net9.0 (all) → net6.0 (align toolchain); Integration.Tests also references Microsoft.Extensions 8.0.0

## Packages — Key Compatibility Actions

| Area | Package (Current) | Location | Action for net6.0 | Notes |
|---|---|---|---|---|
| Logging | Serilog.Extensions.Logging.File 2.0.0 | Rogue.API.csproj, Rogue.Web.csproj | Replace with Serilog.Sinks.File + Serilog.AspNetCore 6.x | Obsolete package; use UseSerilog() bootstrap |
| JSON | Microsoft.AspNetCore.Mvc.NewtonsoftJson 6.* | API/Web | Updated to 6.x (completed) | Keep Newtonsoft for parity; revisit to System.Text.Json later |
| Auth | Microsoft.AspNetCore.Authentication.JwtBearer 6.* | API | Updated to 6.x (completed) | Align with net6.0 |
| EF Core | Microsoft.EntityFrameworkCore 3.1.15 (+ SqlServer) | Common | Upgrade to 6.x | Plan minor breaking changes; migrations, LINQ |
| EF Ext | Snickler.EFCore 2.0.0 | API + Repos | Verify EF Core 6 compatibility or replace with FromSqlRaw/ExecuteSqlRaw | Heavy usage across repositories |
| Imaging | System.Drawing.Common 6.0.* | API | Pinned to 6.0.x (completed) | Windows-only; see docs/windows-notes.md |
| Web (Razor) | Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation 3.1.1 | Web | Upgrade to 6.x | Used for dev-time compilation |
| Session | Microsoft.AspNetCore.Session 2.2.0 | Web | Removed (completed); use built-in session on net6 | Use services.AddSession()/app.UseSession() |
| SignalR | Microsoft.AspNetCore.SignalR 1.1.0 | Web | Removed (completed); use built-in SignalR server | MapHub in minimal hosting |
| Swagger | Swashbuckle.AspNetCore 6.1.4 | API | OK; optionally upgrade to latest 6.x | Ensure SwaggerGen/SwaggerUI config compiles on net6 |
| PDF | Rotativa.AspNetCore 1.2.0 | Web | Validate/upgrade to version supporting net6 | Requires wkhtmltopdf on Windows |
| SDKs | Microsoft.Graph 5.68.0, QuickBooks SDK 14.6.4 | API | Validate on net6 | Likely fine; confirm at build |
| Imaging | SkiaSharp 3.116.1, Magick.NET-Q16-AnyCPU 13.3.0 | API/Web | Validate native deps on Windows | Confirm runtime assets present |

## Obsolete/Removed APIs and Patterns — Locations
- UseEndpoints pattern: Rogue.API\\Startup.cs:329; Rogue.Web\\Startup.cs:248 — move to app.MapControllers()/MapHub in Program.cs
- EndpointRouting disabled: Rogue.API\\Startup.cs:181 — remove p.EnableEndpointRouting = false
- HttpWebRequest: Rogue.API\\Helpers\\SaveDoc.cs:252 — replace with IHttpClientFactory + HttpClient
- System.Web usage: Rogue.Web\\Controllers\\QuickBookController.cs:11 — replace HttpUtility with System.Net.WebUtility or Microsoft.AspNetCore.WebUtilities
- System.Drawing usage: heavy in Rogue.Web Controllers (e.g., BillsController.cs) — ensure Windows-only and consider ImageSharp/SkiaSharp where feasible

## Code Snippets

csproj (API/Web)
```
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Serilog.AspNetCore" Version="6.*" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.*" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="6.*" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.NewtonsoftJson" Version="6.*" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.*" />
    <!-- EF Core 6 -->
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="6.*" />
    <!-- Remove Microsoft.AspNetCore.Session and Microsoft.AspNetCore.SignalR (server) packages -->
  </ItemGroup>
</Project>
```


Program.cs (minimal hosting sketch)
```
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.File("logs/app.log").CreateLogger();
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllers().AddNewtonsoftJson();
// builder.Services.AddDbContext<...>(...);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddSession();
builder.Services.AddSignalR();

var app = builder.Build();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllers();
// app.MapHub<ChatHub>("/hubs/chat");

app.Run();
```


## Prioritized Recommendations
1) Retarget API/Web to net6.0; update tests to net6.0. 
2) Replace Serilog.Extensions.Logging.File with Serilog.AspNetCore + Serilog.Sinks.File; wire UseSerilog().
3) Upgrade EF Core packages to 6.x; validate Snickler.EFCore compatibility or refactor stored procedure calls.
4) Remove Microsoft.AspNetCore.Session and Microsoft.AspNetCore.SignalR packages; configure session and SignalR via built-in services.
5) Remove p.EnableEndpointRouting = false; migrate UseEndpoints to MapControllers/MapHub in Program.cs.
6) Replace HttpWebRequest with IHttpClientFactory; address System.Web usages in Web controllers.
7) Pin System.Drawing.Common to 6.0.x and document Windows-only hosting; consider migrating heavy image ops to ImageSharp/SkiaSharp.
8) Resolve documentation references to .NET 8; align all docs to net6.0.

Validator Errata (2025-09-26 03:00 UTC)
- Target = .NET 6 (net6.0) confirmed; API/Web/Common retargeted (see E200–E202). Tests remain net9.0 pending Instance-4.
- Serilog pipeline packages present (API/Web) replacing obsolete file shim (E203–E205, E213). Further Serilog tuning out of scope for Instance-1.
- System.Drawing.Common pinned to 6.0.*; Windows-only note added (E207; docs/windows-notes.md).
- NewtonsoftJson and JwtBearer at 6.x (E205–E206, E211).
- Minimal hosting verified in Program.cs for API and Web (E400–E401).

## Implementer Notes (append-only)
- Format per entry:
  - Date:
  - Instance:
  - PR:
  - EvidenceIds:
  - Summary of changes:
  - Checklist updated:

## Implementer Notes (Instance 1)
- Retargeted projects to net6.0:
  - Rogue.API/Rogue.API.csproj:4 (TargetFramework=net6.0; LangVersion=10.0; ImplicitUsings=enable)
  - Rogue.Web/Rogue.Web.csproj:3 (TargetFramework=net6.0; ImplicitUsings=enable)
  - Rogue.Common/Rogue.Common.csproj:3 (TargetFramework=net6.0)
- Replaced Serilog file shim with Serilog pipeline packages:
  - Added Serilog.AspNetCore 6.* and Serilog.Sinks.File 5.* to API and Web (API:34–35; Web:47–48)
  - Removed loggerFactory.AddFile(...) calls from Startup (API: Configure(); Web: Configure())
- Upgraded auth/JSON packages to 6.x:
  - API: Microsoft.AspNetCore.Authentication.JwtBearer 6.* (line 21)
  - API/Web: Microsoft.AspNetCore.Mvc.NewtonsoftJson 6.* (API:22; Web:35)
  - Web: Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation 6.* (line 36)
- EF Core 6 alignment:
  - Common: Microsoft.EntityFrameworkCore 6.* and SqlServer 6.* (lines 17–18)
  - API: Added explicit Microsoft.EntityFrameworkCore 6.* and SqlServer 6.* (lines 36–37)
- Windows imaging:
  - API: System.Drawing.Common pinned to 6.0.* (line 30)
- Removed obsolete package references from Web:
  - Microsoft.AspNetCore.Session 2.2.0 and Microsoft.AspNetCore.SignalR 1.1.0 removed
- Build validation:
  - dotnet restore: OK (Windows, SDK 9 with net6 target packs)
  - dotnet build (Release): API and Web compile successfully targeting net6.0
  - Notes:
  - Tests remain on net9.0 and are addressed in Instance 4. Solution-wide build may fail due to tests until that step.

## Implementer Notes (Instance 3)
- Date: 2025-09-26
- EvidenceIds: E400, E401, E406, E407, E408, E409
- Summary of changes:
  - Logging swap complete in API/Web: removed reliance on `loggerFactory.AddFile` and configured Serilog pipeline via `builder.Host.UseSerilog`.
  - Added `Serilog.AspNetCore` and `Serilog.Sinks.File` package references (API/Web) and configured File sink in `appsettings.json` under `Serilog` section.
  - Startup log emitted in `Program.cs` (API/Web) to validate file sink writes.
  - Removed legacy package references from Web: no `Microsoft.AspNetCore.Session` 2.2.0 nor `Microsoft.AspNetCore.SignalR` 1.1.0 remain in `Rogue.Web.csproj` (session and SignalR configured via built-in services).
  - Confirmed `System.Drawing.Common` pinned to `6.0.*` in `Rogue.API.csproj` (Windows-only); aligns with Instance-1 docs note.
- Checklist updated:
  - Serilog replacement: done (E406-E409).
  - Obsolete Session/SignalR server packages: removed (Web csproj confirmed).
