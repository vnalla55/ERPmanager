> # Solo Manager: .NET Core 3.1 → .NET 6 Migration Plan

  ## 1) Executive Summary

  - Effort: Medium–Large (3–5 weeks incl. hardening); Feasibility: High (Windows-only).
  - Branching: Create and use feature/migrate-net6 before any edits.
  - Order: Tests → Rogue.Common → Rogue.API → Rogue.Web → integration + hardening.
  - Key risks: Newtonsoft.Json reliance, Snickler.EFCore (referenced), Serilog file shim, System.Drawing (Windows-only), Telerik licensing, HttpWebRequest usage.
  - Hosting: Migrate both apps to minimal hosting (Program.cs) and endpoint routing.
  - EF Core: Upgrade to 6.x; validate query translation and raw SQL/SP usage.
  - Auth: Update JwtBearer to 6.x; bind JWT secret from CI/Key Vault (not appsettings).
  - Logging: Replace loggerFactory.AddFile with Serilog pipeline + File sink.
  - CI/CD: GitHub Actions on Windows; install .NET 6 SDK; rotate NuGet creds.

  ## 2) Inventory & Dependency Map

  - Solution
      - Rogue.sln
  - Projects and targets
      - Rogue.API/Rogue.API.csproj:5 → <TargetFramework>netcoreapp3.1</TargetFramework>
      - Rogue.Web/Rogue.Web.csproj:4 → <TargetFramework>netcoreapp3.1</TargetFramework>
      - Rogue.Common/Rogue.Common.csproj:4 → <TargetFramework>netstandard2.0</TargetFramework>
      - Tests (all net9.0): Tests/Rogue.API.Tests/Rogue.API.Tests.csproj:5, Tests/Rogue.Common.Tests/Rogue.Common.Tests.csproj:5, Tests/Rogue.Web.Tests/Rogue.Web.Tests.csproj:5, Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj:5 (Microsoft.Extensions.* 8.0.0), Tests/
  Rogue.Migration.Tests/Rogue.Migration.Tests.csproj:5, Tests/Rogue.Performance.Tests/Rogue.Performance.Tests.csproj:5
  - SDK/global props
      - No global.json (optional to pin .NET 6 SDK for this branch).
  - Notable packages to align
      - API: JwtBearer 3.1.15, NewtonsoftJson 3.1.15, Swashbuckle 6.1.4, Hangfire 1.8.4, Snickler.EFCore 2.0.0, Serilog.Extensions.Logging.File 2.0.0, System.Drawing.Common 9.0.1
      - Web: NewtonsoftJson 3.0.0, RuntimeCompilation 3.1.1, Session 2.2.0, SignalR 1.1.0, CodeGeneration.Design 3.1.5, Telerik 2023.3.1114, Rotativa 1.2.0
      - Common: EF Core 3.1.15, MVC.ViewFeatures 2.2.0, Http.Features 5.0.6, Config.Json 5.0.0, Newtonsoft 13.0.x
  - Third-party/native
      - Tesseract, Magick.NET, SkiaSharp, Telerik UI.
  - NuGet feeds and creds
      - nuget.config:1 contains Telerik feed with plaintext credentials; rotate and move to GitHub Actions secrets.

  ## 3) Breaking Changes & Hotspots (by category)

  - Hosting/Startup → minimal hosting
      - Rogue.API/Startup.cs:42,304,329 → Use Startup + UseEndpoints. Fix: fold into Rogue.API/Program.cs and app.MapControllers().
      - Rogue.API/Startup.cs:181 → EnableEndpointRouting=false. Fix: remove; use endpoint routing.
      - Rogue.Web/Startup.cs:239–248 → UseEndpoints routes + MapHub. Fix: Program.cs with app.MapControllerRoute(...) and app.MapHub<...>.
  - Configuration & Logging
      - Rogue.API/Startup.cs:10–24, Rogue.Web/Startup.cs:22–33 manually build config. Fix: builder.Configuration + env vars.
      - Rogue.API/Startup.cs:199, Rogue.Web/Startup.cs:205 use loggerFactory.AddFile. Fix: Serilog (Serilog.AspNetCore + Serilog.Sinks.File) and builder.Host.UseSerilog().
  - Auth (JWT/Cookies)
      - Rogue.API/Startup.cs:187–205, Rogue.API/Helpers/JwtHelper.cs:56,82 read AppSettings:Secret. Fix: upgrade JwtBearer to 6.x; bind secret from env/Key Vault; remove production secret from appsettings.
      - Rogue.Web/Startup.cs:118–141 Cookie auth OK; remove Session package (see below).
  - EF Core
      - Rogue.Common/Rogue.Common.csproj:19–22 EF Core 3.1.15. Fix: upgrade to 6.x consistently.
      - Rogue.API/Repository/* many using Snickler.EFCore; (e.g., Rogue.API/Repository/CustomerRepo.cs:16). Fix: remove package; use FromSqlRaw/ExecuteSqlRaw or thin ADO.NET helper.
  - JSON
      - Newtonsoft.Json across API/tests (e.g., Rogue.API/Controllers/JobTicketController.cs:11,201–205). Fix: keep Microsoft.AspNetCore.Mvc.NewtonsoftJson 6.x initially.
  - Obsolete/Removed APIs
      - Rogue.API/Helpers/SaveDoc.cs:252 uses WebRequest. Fix: replace with HttpClient.
      - Rogue.Web/Controllers/QuickBookController.cs:11 uses System.Web. Fix: Microsoft.AspNetCore.WebUtilities.QueryHelpers.
  - System.Drawing (Windows-only)
      - Rogue.Web/Controllers/BillsController.cs:19,3030+, Rogue.Web/Controllers/PurchaseOrderController.cs:25. Fix: pin System.Drawing.Common to 6.0.x for .NET 6; Windows-only deployment.
  - SignalR
      - Rogue.Web/Rogue.Web.csproj:42 server package 1.1.0. Fix: remove package; keep services.AddSignalR() and app.MapHub(...).
  - Hangfire dashboard
      - Rogue.API/Helpers/HangfireDashboardAuthFilter.cs:3 allows all. Fix: restrict in Production via policy/IP allow list.

  ## 4) Step‑by‑Step Migration Plan

  - Step 0 — Create migration branch
      - CLI: git -C "C:\Users\Stephen Baltazar\Solomanager-dev" checkout -b feature/migrate-net6
      - Acceptance: git status -sb → ## feature/migrate-net6
  - Step 1 — Pin SDK (optional) and restore
      - Add global.json:

        { "sdk": { "version": "6.0.420", "rollForward": "latestFeature" } }
      - CLI: dotnet restore
  - Step 2 — Retarget tests to net6.0
      - Files: Tests/*/*.csproj:5
      - Edits: <TargetFramework>net6.0</TargetFramework>; align Microsoft.NET.Test.Sdk (~17.7–17.9), xunit 2.5.x; downgrade Microsoft.Extensions.* 8.0.0 to 6.0.x in Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj:15–22.
  - Step 3 — Upgrade Rogue.Common to net6 + EF6
      - Files: Rogue.Common/Rogue.Common.csproj:4,19–25
      - Edits: TFM → net6.0; add <Nullable>enable</Nullable>, <ImplicitUsings>enable</ImplicitUsings>; EFCore→6.0.32; remove MVC.ViewFeatures if unused.
  - Step 4 — Package cleanup/alignment
      - Files: API/Web csproj
      - Actions: replace Serilog.Extensions.Logging.File with Serilog.AspNetCore + Serilog.Sinks.File; remove Microsoft.AspNetCore.Session and Microsoft.AspNetCore.SignalR from Web; pin System.Drawing.Common to 6.0.x.
  - Step 5 — Migrate Rogue.API to .NET 6 minimal hosting
      - Files: Rogue.API/Rogue.API.csproj:5, Rogue.API/Program.cs:1; fold Rogue.API/Startup.cs into Program; remove EnableEndpointRouting=false.
  - Step 6 — Migrate Rogue.Web to .NET 6 minimal hosting
      - Files: Rogue.Web/Rogue.Web.csproj:4, Rogue.Web/Program.cs:1; fold Rogue.Web/Startup.cs; map routes and hub; keep Session (no package), Notyf, Telerik.
  - Step 7 — Remove Snickler.EFCore and replace usages
      - Files: Rogue.API/Repository/* occurrences; replace with FromSqlRaw/ExecuteSqlRaw or small ADO.NET helper.
  - Step 8 — Replace WebRequest and System.Web APIs
      - Files: Rogue.API/Helpers/SaveDoc.cs:252 → HttpClient; Rogue.Web/Controllers/QuickBookController.cs:11 → QueryHelpers.ParseQuery.
  - Step 9 — JWT secret hardening (Windows-only deployment)
      - Files: Rogue.API/Program.cs, Rogue.API/Helpers/JwtHelper.cs:56,82
      - Edits: read AppSettings:Secret from env/Key Vault; remove production secret from appsettings; document Windows-only + wkhtmltopdf presence for Rotativa.
  - Step 10 — CI/CD on GitHub Actions (Windows)
      - Build/test with .NET 6; move Telerik creds to GH secrets; ensure wkhtmltopdf installed on servers.

  Special Note: Local vs CI/CD Secrets

  - In GitHub Actions (CI/CD), JWT secrets and Telerik credentials must be injected from GitHub Secrets (not hardcoded in repo).
  - For local development/testing, developers may continue to run the app by providing secrets via:
      - .NET User Secrets: dotnet user-secrets set "AppSettings:Secret" "local-dev-secret"
      - Environment variables: AppSettings__Secret=local-dev-secret
      - appsettings.Development.json (only for dummy local values, not production keys).
  - The code must read secrets through builder.Configuration["AppSettings:Secret"], ensuring the same binding works in both CI and local setups.

  ## 5) File‑Level Change List (Top 20)

  - Rogue.Common/Rogue.Common.csproj:4

    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  - Rogue.Common/Rogue.Common.csproj:15

    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.0.32" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="6.0.32" />
    <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="6.0.0" />
    <!-- Remove Microsoft.AspNetCore.Mvc.ViewFeatures 2.2.0 if unused -->
  - Rogue.API/Rogue.API.csproj:5

    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>10.0</LangVersion>
  - Rogue.API/Rogue.API.csproj:23–35

    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="6.0.32" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.NewtonsoftJson" Version="6.0.20" />
    <PackageReference Include="Serilog.AspNetCore" Version="7.0.0" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
    <!-- Remove: Snickler.EFCore, Serilog.Extensions.Logging.File -->
    <!-- Pin System.Drawing.Common to 6.0.x if referenced -->
  - Rogue.Web/Rogue.Web.csproj:4

    <TargetFramework>net6.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  - Rogue.Web/Rogue.Web.csproj:31–45

    <PackageReference Include="Microsoft.AspNetCore.Mvc.NewtonsoftJson" Version="6.0.20" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation" Version="6.0.20" />
    <PackageReference Include="Serilog.AspNetCore" Version="7.0.0" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
    <!-- Remove Microsoft.AspNetCore.Session, Microsoft.AspNetCore.SignalR packages -->
  - Rogue.API/Startup.cs:181

    // Remove: services.AddMvcCore(p => { p.EnableEndpointRouting = false; })
  - Rogue.API/Program.cs:1 (replace)

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration)
                                             .Enrich.FromLogContext()
                                             .WriteTo.File("Logs/api-.log", rollingInterval: RollingInterval.Day));
    builder.Services.AddControllers()
        .AddNewtonsoftJson(o => o.SerializerSettings.ContractResolver = new DefaultContractResolver());
    builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
    builder.Services.AddDbContext<RogueDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    var key = builder.Configuration["AppSettings:Secret"]!;
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(o => {
            o.RequireHttpsMetadata = false;
            o.TokenValidationParameters = new TokenValidationParameters {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                ValidateIssuer = false, ValidateAudience = false
            };
        });
    builder.Services.AddSwaggerGen();
    builder.Services.AddHangfire(cfg => cfg.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
    builder.Services.AddHangfireServer();
    var app = builder.Build();
    if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage(); else { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
    app.UseRouting(); app.UseCors(); app.UseAuthentication(); app.UseAuthorization();
    app.UseSwagger(); if (!app.Environment.IsProduction()) app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rogue.API v1"); c.RoutePrefix = ""; });
    app.UseHangfireDashboard("/hangfire"); // lock down in Prod
    app.MapControllers();
    app.Run();
  - Rogue.Web/Program.cs:1 (replace)

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration)
                                             .Enrich.FromLogContext()
                                             .WriteTo.File("Logs/web-.log", rollingInterval: RollingInterval.Day));
    var sessionMinutes = double.TryParse(builder.Configuration["SessionTimeOut"], out var m) ? m : 60;
    var sessionTimeout = TimeSpan.FromMinutes(sessionMinutes);
    builder.Services.AddControllersWithViews()
        .AddNewtonsoftJson(o => o.SerializerSettings.ContractResolver = new DefaultContractResolver())
        .AddSessionStateTempDataProvider();
    builder.Services.Configure<FormOptions>(o => { o.ValueCountLimit = int.MaxValue; o.ValueLengthLimit = int.MaxValue; o.MultipartBodyLengthLimit = long.MaxValue; });
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o => { o.Cookie.Name = "rogue.web"; o.SlidingExpiration = true; o.Cookie.HttpOnly = true; o.ExpireTimeSpan = sessionTimeout; });
    builder.Services.AddSession(o => { o.IdleTimeout = sessionTimeout; o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; });
    builder.Services.AddSignalR(o => { o.KeepAliveInterval = TimeSpan.FromMinutes(60); o.ClientTimeoutInterval = TimeSpan.FromMinutes(60); });
    builder.Services.AddNotyf(o => { o.DurationInSeconds = 10; o.IsDismissable = true; o.Position = NotyfPosition.TopRight; });
    var app = builder.Build();
    if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
    app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization(); app.UseSession();
    app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
    app.MapHub<NotificationHub>("/notificationHub");
    app.Run();
  - Rogue.API/Helpers/SaveDoc.cs:252 → HttpClient

    using var client = new HttpClient();
    var bytes = await client.GetByteArrayAsync(url);
  - Rogue.Web/Controllers/QuickBookController.cs:11 → QueryHelpers

    using Microsoft.AspNetCore.WebUtilities;
    var q = QueryHelpers.ParseQuery(Request.QueryString.Value ?? "");
    var code = q["code"].ToString();
    var realmId = q["realmId"].ToString();
  - Rogue.API/Helpers/HangfireDashboardAuthFilter.cs:3

    // Replace AllowAllDashboardAuthFilter with role/IP-limited implementation in Production
  - Tests *.csproj:5

    <TargetFramework>net6.0</TargetFramework>
  - nuget.config:1

    <!-- Remove plaintext Telerik creds; use GitHub Actions secrets-backed auth -->

  ## 6) Test Strategy

  - Retarget all test projects to net6.0; align Microsoft.NET.Test.Sdk (~17.7–17.9), xunit 2.5.x.
  - Downgrade Microsoft.Extensions.* to 6.0.x in Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj:15–22.
  - Smoke tests
      - API: startup, /swagger (non-PROD), controller 200, Hangfire dashboard loads, JWT-protected endpoint with env-secret.
      - Web: home page, login/logout, session persistence, SignalR /notificationHub, Telerik views.
      - EF: representative LINQ and any stored-procedure-backed flows.
  - CI regression (GitHub Actions, Windows)
      - dotnet build Rogue.sln -c Release
      - dotnet test Tests -c Release --collect:"XPlat Code Coverage"

  ## 7) Package Upgrade Table

  Project        Package                                 Current    → net6.0      Notes / Breaking                         Action
  Rogue.Common   Microsoft.EntityFrameworkCore           3.1.15     6.0.32        Query translation diffs                   Update
  Rogue.Common   Microsoft.EntityFrameworkCore.SqlServer 3.1.15     6.0.32        Provider align                            Update
  Rogue.Common   Microsoft.AspNetCore.Mvc.ViewFeatures   2.2.0      N/A           In shared framework                       Remove
  Rogue.Common   Microsoft.AspNetCore.Http.Features      5.0.6      6.0.x         May be unused                             Update/Remove
  Rogue.Common   Microsoft.Extensions.Configuration.Json 5.0.0      6.0.0         Use builder.Configuration                  Update
  Rogue.API      Microsoft.AspNetCore.Authentication.Jwt 3.1.15     6.0.32        Rebind options                            Update
  Rogue.API      Microsoft.AspNetCore.Mvc.NewtonsoftJson 3.1.15     6.0.20        Keep Newtonsoft                           Update
  Rogue.API      Serilog.Extensions.Logging.File         2.0.0      N/A           Deprecated shim                           Replace
  Rogue.API      Serilog.AspNetCore / Sinks.File         —          7.0.0 / 5.0.0 New pipeline                              Add
  Rogue.API      Snickler.EFCore                         2.0.0      N/A           Not EF6-oriented                          Remove/Replace
  Rogue.API      System.Drawing.Common                   9.0.1      6.0.x         Windows-only support in .NET 6           Pin/Downgrade
  Rogue.Web      Microsoft.AspNetCore.Mvc.NewtonsoftJson 3.0.0      6.0.20        Align MVC                                 Update
  Rogue.Web      Microsoft.AspNetCore.Mvc.Razor.RuntimeC 3.1.1      6.0.20        Align MVC                                 Update
  Rogue.Web      Microsoft.AspNetCore.Session            2.2.0      N/A           Built-in in .NET 6                        Remove
  Rogue.Web      Microsoft.AspNetCore.SignalR            1.1.0      N/A           Server built-in                            Remove
  Rogue.Web      Serilog.Extensions.Logging.File         2.0.0      N/A           Deprecated shim                           Replace
  Rogue.Web      Serilog.AspNetCore / Sinks.File         —          7.0.0 / 5.0.0 New pipeline                              Add
  Tests          Microsoft.NET.Test.Sdk                  17.12.0    17.7–17.9     Works on net6                             Align
  Tests          Microsoft.Extensions.* (Integration)    8.0.0      6.0.x         Avoid assembly mismatch                   Downgrade

  ## 8) Open Questions / Assumptions (Answered)

  - OS/Hosting: Windows-only (Azure/Windows). Continue using System.Drawing and Rotativa; ensure wkhtmltopdf present on servers. Document Windows-only requirement explicitly in migration notes; no Linux support.
  - Authentication (JWT): Loaded from appsettings (Rogue.API/Helpers/JwtHelper.cs:56,82, Rogue.API/Startup.cs:185). Action: move AppSettings:Secret to GitHub Actions secrets / Azure Key Vault; bind via environment variable or Key Vault provider in .NET 6.
  - Snickler.EFCore: Referenced but not actively used; safe to remove/replace.
  - Hangfire Dashboard: Currently open (Rogue.API/Helpers/HangfireDashboardAuthFilter.cs:3). Restrict in production via policy/role/IP allow list.
  - Telerik Licensing: License file present; verify no plaintext key committed. Prefer CI/CD secret injection.
  - NuGet Credentials: Rotate Telerik credentials in nuget.config; migrate to GitHub Packages/CI secret-backed auth.
  - CI/CD System: GitHub Actions (Windows runners). Ensure .NET 6 SDK installed; add workflow to build/test.
  - Tests Target: Retarget all test projects to net6.0 for alignment.
> Correction Banner (2025-09-26): Target = .NET 6 (net6.0), not .NET 8.
> - Evidence: API/Web csproj currently target netcoreapp3.1 (Rogue.API.csproj:5; Rogue.Web.csproj:4) and tests target net9.0 (Rogue.API.Tests.csproj:4). Migration target is confirmed as net6.0 (Evidence E001–E004).
> - Impacted sections: SDK/Targeting, Hosting & Startup, Packages & APIs, Tests & CI/CD. Update any .NET 8 wording to .NET 6.
> - See: SoloManager-3_1-to-6_Validator-Corrections.md (C01, C02, C07) and SoloManager-3_1-to-6_Evidence-Index.csv.
