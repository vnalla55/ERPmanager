# SoloManager Deployment & Architecture Overview

**Visual representation of deployment configuration, CI/CD pipelines, and startup flow.**

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           SoloManager Architecture                          │
└─────────────────────────────────────────────────────────────────────────────┘

                          LOCAL DEVELOPMENT ENVIRONMENT
                                      │
                    ┌───────────────────┴───────────────────┐
                    ▼                                       ▼
            ┌──────────────┐                        ┌──────────────┐
            │  Rogue.API   │                        │  Rogue.Web   │
            │ (Port 44365) │                        │ (Port 5002)  │
            │              │                        │              │
            │ REST Backend │◄──────HTTP/HTTPS──────►│ MVC Frontend │
            │ Swagger UI   │                        │ Razor Views  │
            │ JWT Auth     │                        │ Session Auth │
            └──────┬───────┘                        └──────┬───────┘
                   │                                       │
                   └───────────────┬───────────────────────┘
                                   │
                    ┌──────────────▼──────────────┐
                    │   SQL Server (Dev)         │
                    │  4.151.208.93:1433         │
                    │  SoloManager_Dev (379 tbls)│
                    │                            │
                    │ ├─ dbo schema (368 tables) │
                    │ └─ Scheduler (11 tables)   │
                    └────────────────────────────┘
                                   ▲
                                   │
                    ┌──────────────┴──────────────┐
                    │   Services & Background    │
                    │                            │
                    ├─ Hangfire Job Scheduling   │
                    ├─ JWT Authentication        │
                    ├─ Entity Framework Core     │
                    ├─ Serilog Logging          │
                    ├─ SignalR Real-time        │
                    └────────────────────────────┘
```

---

## Deployment Flow (Local → Production)

```
┌──────────────────────────────────────────────────────────────────┐
│                    DEVELOPER WORKFLOW                           │
└──────────────────────────────────────────────────────────────────┘

1. LOCAL DEVELOPMENT
   ├─ dotnet restore
   ├─ dotnet build --configuration Release
   ├─ Run Rogue.API (dotnet run)
   └─ Run Rogue.Web (dotnet run)
           │
           ▼
2. COMMIT & PUSH
   ├─ Git add .
   ├─ Git commit -m "..."
   └─ Git push origin feature/branch
           │
           ▼
┌──────────────────────────────────────────────────────────────────┐
│           GITHUB ACTIONS (Continuous Integration)              │
│         (.github/workflows/dotnet6-windows-ci.yml)             │
├──────────────────────────────────────────────────────────────────┤
│ Trigger: Push to feature/*, develop, master, main              │
│ Agent: Windows Latest                                          │
│                                                                 │
│ ┌─────────────────────────────────────────────────────────┐    │
│ │ STEPS:                                                  │    │
│ ├─────────────────────────────────────────────────────────┤    │
│ │ 1. Checkout code                                        │    │
│ │ 2. Setup .NET 6 SDK                                     │    │
│ │ 3. Configure Telerik NuGet feed                         │    │
│ │    (TELERIK_NUGET_KEY secret)                           │    │
│ │ 4. Restore NuGet packages                               │    │
│ │ 5. Build solution (Release configuration)               │    │
│ └─────────────────────────────────────────────────────────┘    │
│                                                                 │
│ OUTPUT: Build Success/Failure                                 │
└──────────────────────────────────────────────────────────────────┘
           │
           ├─ BUILD FAILED ──────────────────────► STOP
           │                                      (Fix errors)
           │
           └─ BUILD SUCCESS
                    │
                    ▼
3. PULL REQUEST (if applicable)
   ├─ Create PR against master/develop
   ├─ GitHub Actions CI runs automatically
   ├─ Review & approve
   └─ Merge to target branch
           │
           ▼
4. PUSH TO MASTER (Trigger Deployment)
   ├─ Merge feature branch to master
   └─ Git push origin master
           │
           ▼
┌──────────────────────────────────────────────────────────────────┐
│        GITHUB ACTIONS (Continuous Deployment)                  │
│       (.github/workflows/deploy-production.yml)                 │
├──────────────────────────────────────────────────────────────────┤
│ Trigger: Push to master OR Manual (workflow_dispatch)          │
│ Agent: Windows Latest                                          │
│                                                                 │
│ ┌─────────────────────────────────────────────────────────┐    │
│ │ DEPLOYMENT STEPS:                                       │    │
│ ├─────────────────────────────────────────────────────────┤    │
│ │ 1. Checkout code                                        │    │
│ │ 2. Setup .NET 6 SDK                                     │    │
│ │ 3. Configure Telerik NuGet feed                         │    │
│ │ 4. Restore & Build (Release)                            │    │
│ │ 5. Publish Rogue.API → ./publish/api                    │    │
│ │ 6. Publish Rogue.Web → ./publish/web                    │    │
│ │ 7. Deploy API to Azure App Service (solomanager-api)    │    │
│ │    └─ Using: AZURE_API_PUBLISH_PROFILE secret          │    │
│ │ 8. Deploy Web to Azure App Service (solomanager-web)    │    │
│ │    └─ Using: AZURE_WEB_PUBLISH_PROFILE secret          │    │
│ │ 9. Verify API health check (GET /health)                │    │
│ │ 10. Verify Web health check (GET /health)               │    │
│ └─────────────────────────────────────────────────────────┘    │
│                                                                 │
│ FAILURES: Deployment halts, manual rollback required          │
└──────────────────────────────────────────────────────────────────┘
           │
           ▼
5. PRODUCTION DEPLOYMENT
   ├─ Azure App Service: solomanager-api
   ├─ Azure App Service: solomanager-web
   └─ Automatic health checks verify deployment
```

---

## Startup Sequence Diagram

```
┌──────────────────────────────────────────────────────────────────┐
│                    ROGUE.API STARTUP (Program.cs)              │
└──────────────────────────────────────────────────────────────────┘

WebApplication.CreateBuilder(args)
         │
         ▼
[DIAGNOSTIC] Step 1: Builder created
         │
         ▼
Configure Serilog
├─ ReadFrom Configuration
├─ Enrich.FromLogContext
└─ WriteTo.File(Logs/log-*.txt)
         │
         ▼
Add Controllers (System.Text.Json)
├─ PropertyNamingPolicy: null (PascalCase)
├─ ReferenceHandler: IgnoreCycles
└─ DefaultIgnoreCondition: WhenWritingNull
         │
         ▼
Add Swagger/OpenAPI
├─ API documentation
└─ JWT Bearer security definition
         │
         ▼
Add Authentication (JWT Bearer)
├─ IssuerSigningKey: From AppSettings.Secret
├─ ValidateIssuerSigningKey: true
└─ ValidateIssuer/Audience: false
         │
         ▼
Register DbContext
├─ SqlServer(ConnectionString)
└─ Migration history tracking
         │
         ▼
Configure Hangfire
├─ SqlServer storage (Scheduler schema)
└─ Background job server
         │
         ▼
Add CORS (AllowedHosts: *)
         │
         ▼
Add Health Checks
├─ Generic health check
└─ SQL Server health check
         │
         ▼
Build Application
         │
         ▼
Apply Pending Migrations (if any)
         │
         ▼
Start Server
├─ Listen on https://localhost:44365
├─ Application started message
└─ Ready for requests

ERROR AT ANY STEP ──► Exception logged & startup halts


┌──────────────────────────────────────────────────────────────────┐
│                  ROGUE.WEB STARTUP (Startup.cs)               │
└──────────────────────────────────────────────────────────────────┘

Startup(IWebHostEnvironment env)
         │
         ▼
ConfigureServices(IServiceCollection services)
├─ Session Timeout (60 minutes)
├─ Add MVC + Razor Runtime Compilation
├─ Add HttpClient (with SSL bypass for Dev)
├─ Add Distributed Memory Cache
├─ Add SignalR (KeepAliveInterval: 60 min)
├─ Add Authentication (Cookie-based)
├─ Add Telerik UI Components
├─ Add Toast Notifications
└─ Register Services/Repositories
         │
         ▼
Configure(IApplicationBuilder app, IWebHostEnvironment env)
├─ Exception handling middleware
├─ HTTPS redirection
├─ Static file serving (wwwroot/)
├─ Request localization (CultureInfo)
├─ Session middleware
├─ Authentication middleware
├─ Authorization middleware
├─ Routing
├─ Endpoints mapping
│  ├─ Controllers
│  ├─ Razor Pages
│  └─ Health checks
└─ Request logging via Serilog
         │
         ▼
Build & Run
├─ Listen on https://localhost:5002
├─ "Application started" message
└─ Ready for browser requests
```

---

## Environment Variable Flow

```
┌────────────────────────────────────────────────────────────────┐
│             ENVIRONMENT VARIABLE RESOLUTION                   │
└────────────────────────────────────────────────────────────────┘

                          .env.local
                             │
                (Loaded by environment variable reader)
                             │
                ┌────────────┼────────────┐
                ▼            ▼            ▼
        MSSQL_CONNECTION   TELERIK_    JWT_
        _STRING            LICENSE_PATH SECRET
                │            │            │
                └────────────┼────────────┘
                             │
                    appsettings.json
                    ┌────────┴────────┐
                    ▼                ▼
            ConnectionStrings    AppSettings
            {DefaultConnection}  {Secret}
                    │                │
                    └────────┬────────┘
                             │
            ┌────────────────┼────────────────┐
            ▼                ▼                ▼
        Entity Framework   JWT Token      API Response
        DbContext          Generation     Serialization
```

---

## CI/CD Pipeline Comparison

```
┌──────────────────────────────────────────────────────────────────┐
│                   AZURE DEVOPS PIPELINE                         │
│            (azure-pipelines-ci.yml - Self-hosted)               │
├──────────────────────────────────────────────────────────────────┤
│ Agent: windows-latest (Self-hosted: 'Solom')                   │
│ Trigger: Push to master/main/develop/feature/*, PR             │
│                                                                 │
│ Stage 1: BUILD & QUALITY                                        │
│  └─ Checkout → Info → Telerik Setup → Restore → Build          │
│                                                                 │
│ Stage 2: TEST EXECUTION                                         │
│  └─ Unit Tests → Coverage → Publish Results                    │
│                                                                 │
│ Stage 3: CODE QUALITY                                           │
│  └─ SonarQube Analysis (if configured)                         │
│                                                                 │
│ Output: Build artifacts + test results                         │
└──────────────────────────────────────────────────────────────────┘

           ┌─────────────────────────────────────────┐
           │                                         │
           ▼                                         ▼

┌──────────────────────────────────────────────────────────────────┐
│                 GITHUB ACTIONS CI WORKFLOW                       │
│          (.github/workflows/dotnet6-windows-ci.yml)              │
├──────────────────────────────────────────────────────────────────┤
│ Agent: windows-latest (GitHub Hosted)                           │
│ Trigger: Push/PR to main/master/develop                         │
│                                                                 │
│ Job: build-test                                                 │
│  1. Checkout code (v4)                                          │
│  2. Setup .NET 6 SDK (actions/setup-dotnet@v4)                 │
│  3. Display dotnet info                                         │
│  4. Configure Telerik NuGet feed (PowerShell)                   │
│  5. Restore packages (dotnet restore)                           │
│  6. Build Release (dotnet build --configuration Release)        │
│                                                                 │
│ Secrets Used: DEFAULT_CONNECTION, JWT_SECRET, etc.             │
│ Output: Build success/failure status                           │
└──────────────────────────────────────────────────────────────────┘

           ┌─────────────────────────────────────────┐
           │ ONLY IF: Push to master                 │
           │          OR manual workflow_dispatch   │
           └─────────────────────────────────────────┘
                             │
                             ▼

┌──────────────────────────────────────────────────────────────────┐
│              GITHUB ACTIONS CD WORKFLOW                          │
│        (.github/workflows/deploy-production.yml)                 │
├──────────────────────────────────────────────────────────────────┤
│ Agent: windows-latest (GitHub Hosted)                           │
│ Trigger: Push to master OR manual (workflow_dispatch)           │
│                                                                 │
│ Job: build-and-deploy                                           │
│  1. Checkout code (v4)                                          │
│  2. Setup .NET 6 SDK                                            │
│  3. Configure Telerik NuGet feed                                │
│  4. Restore → Build (Release)                                   │
│  5. Publish Rogue.API → ./publish/api                          │
│  6. Publish Rogue.Web → ./publish/web                          │
│  7. Deploy API to Azure App Service (solomanager-api)          │
│     └─ Using: azure/webapps-deploy@v2                         │
│     └─ Profile: AZURE_API_PUBLISH_PROFILE                      │
│  8. Deploy Web to Azure App Service (solomanager-web)          │
│     └─ Using: azure/webapps-deploy@v2                         │
│     └─ Profile: AZURE_WEB_PUBLISH_PROFILE                      │
│  9. Health check API endpoint (/health)                        │
│  10. Health check Web endpoint (/health)                        │
│                                                                 │
│ Secrets: AZURE_API_PUBLISH_PROFILE, AZURE_WEB_PUBLISH_PROFILE │
│ Variables: AZURE_API_APP_NAME, AZURE_WEB_APP_NAME              │
│ Output: Deployment status + health check results               │
└──────────────────────────────────────────────────────────────────┘
```

---

## Database Connection Architecture

```
┌──────────────────────────────────────────────────────────────────┐
│                   DATABASE CONNECTIONS                          │
└──────────────────────────────────────────────────────────────────┘

DEVELOPMENT                          PRODUCTION
┌──────────────────────┐             ┌──────────────────────┐
│  Local .env.local    │             │  Azure Key Vault     │
│ (Plaintext secrets)  │             │ (Encrypted secrets)  │
└──────────┬───────────┘             └──────────┬───────────┘
           │                                    │
           └────────────────┬────────────────────┘
                            │
                ┌───────────▼───────────┐
                │ appsettings.json      │
                │ ConnectionStrings {}  │
                └───────────┬───────────┘
                            │
            ┌───────────────▼───────────────┐
            │  SqlConnection              │
            │  Server: 4.151.208.93:1433  │
            │  Database: SoloManager_Dev   │
            │  Auth: SQL Server            │
            └───────────┬───────────────────┘
                        │
            ┌───────────▼───────────┐
            │  DbContext (EF Core)  │
            │  Connection pooling   │
            │  Min: 5, Max: 100    │
            └───────────┬───────────┘
                        │
        ┌───────────────┼───────────────┐
        ▼               ▼               ▼
    Controllers    Services        Repositories
        │               │               │
        └───────────────┼───────────────┘
                        │
        ┌───────────────▼───────────────┐
        │  SQL Server Database          │
        │  ┌──────────────────────────┐ │
        │  │ dbo (368 tables)         │ │
        │  │ ├─ Users                 │ │
        │  │ ├─ Projects              │ │
        │  │ ├─ JobTickets            │ │
        │  │ ├─ Invoices              │ │
        │  │ ├─ PurchaseOrders        │ │
        │  │ └─ ... (363 more)        │ │
        │  │                          │ │
        │  │ Scheduler (11 tables)    │ │
        │  │ ├─ Job                   │ │
        │  │ ├─ JobQueue              │ │
        │  │ ├─ Set                   │ │
        │  │ ├─ List                  │ │
        │  │ └─ ... (7 more)          │ │
        │  └──────────────────────────┘ │
        └────────────────────────────────┘
```

---

## Configuration Precedence

```
┌────────────────────────────────────────────────────────────────┐
│         CONFIGURATION LOADING ORDER (Highest Priority First)    │
└────────────────────────────────────────────────────────────────┘

1. Environment Variables (HIGHEST PRIORITY)
   ├─ MSSQL_CONNECTION_STRING
   ├─ TELERIK_LICENSE_PATH
   ├─ ASPNETCORE_ENVIRONMENT
   ├─ JWT_SECRET
   └─ All CI/CD secrets

2. User Secrets (.NET User Secrets API)
   └─ Loaded via UsersSecretsId in .csproj

3. appsettings.{Environment}.json
   └─ appsettings.Development.json
   └─ appsettings.Staging.json
   └─ appsettings.Production.json

4. appsettings.json (LOWEST PRIORITY)
   └─ Base configuration

Environment variables OVERRIDE all file-based config.
This allows local dev to override prod settings.
```

---

## Deployment Environments

```
┌──────────────────────────────────────────────────────────────────┐
│                   ENVIRONMENT TARGETS                           │
└──────────────────────────────────────────────────────────────────┘

LOCAL DEVELOPMENT
├─ Env: "LOCAL"
├─ URLs: https://localhost:44365 (API), https://localhost:5002 (Web)
├─ Database: SoloManager_Dev (4.151.208.93)
├─ Logging: File (Logs/*.txt)
├─ Swagger: ENABLED
├─ HTTPS: Self-signed certificate (accepted)
└─ External Services: Can be stubbed/mocked


STAGING (If Configured)
├─ Env: "STAGING"
├─ URLs: https://staging-api.solomanager.com, https://staging.solomanager.com
├─ Database: SoloManager_Staging (production database replica)
├─ Logging: Application Insights
├─ Swagger: DISABLED (production-like)
├─ HTTPS: Valid certificate
└─ External Services: Real connections (QBks, Bill.com)


PRODUCTION
├─ Env: "PROD"
├─ URLs: https://api.solomanager.com, https://solomanager.com
├─ Database: SoloManager_Prod (production database)
├─ Logging: Application Insights with alerting
├─ Swagger: DISABLED (security best practice)
├─ HTTPS: Valid certificate (auto-renewed)
├─ External Services: Real connections with monitoring
├─ Backup: Automated daily backups
└─ Monitoring: 24/7 uptime monitoring
```

---

## Secrets Management

```
┌──────────────────────────────────────────────────────────────────┐
│              SECRETS HANDLING ARCHITECTURE                       │
└──────────────────────────────────────────────────────────────────┘

LOCAL DEVELOPMENT
├─ .env.local (Plaintext - NEVER COMMIT)
├─ User Secrets API (dotnet user-secrets)
└─ Local appsettings.Development.json

         │
         ▼

CI/CD PIPELINES (GitHub Actions / Azure DevOps)
├─ GitHub Secrets (Encrypted)
│  ├─ AZURE_API_PUBLISH_PROFILE
│  ├─ AZURE_WEB_PUBLISH_PROFILE
│  ├─ DEFAULT_CONNECTION
│  ├─ JWT_SECRET
│  ├─ TELERIK_NUGET_KEY
│  ├─ QB_CONSUMER_KEY / SECRET
│  ├─ SENDGRID_API_KEY
│  └─ GOOGLE_API_KEY
│
└─ Azure DevOps Variables (Encrypted)
   └─ TELERIK_NUGET_KEY

         │
         ▼

PRODUCTION (Azure)
├─ Azure Key Vault (Encrypted at rest)
│  ├─ DefaultConnection
│  ├─ JwtSecret
│  ├─ QuickBooksKey
│  ├─ SendGridApiKey
│  └─ ... other secrets
│
├─ Managed Identity (No plaintext creds)
│  └─ API/Web app uses managed identity to access Key Vault
│
└─ Application Insights
   └─ Logs contain no sensitive data (secrets filtered)
```

---

## Health Check Flow

```
┌────────────────────────────────────────────────────────────────┐
│                    DEPLOYMENT VERIFICATION                     │
└────────────────────────────────────────────────────────────────┘

AFTER DEPLOYMENT TO AZURE
         │
         ▼
Wait 30 seconds (app startup)
         │
         ▼
┌─ Check API Health
│  GET https://solomanager-api.azurewebsites.net/health
│  Expected: HTTP 200
│  │
│  ├─ Success: "✓ API is responding with status: 200"
│  └─ Failure: "⚠ API health check failed"
│
└─ Check Web Health
   GET https://solomanager-web.azurewebsites.net/health
   Expected: HTTP 200
   │
   ├─ Success: "✓ Web app is responding with status: 200"
   └─ Failure: "⚠ Web app health check failed"
         │
         ▼
DEPLOYMENT STATUS
├─ All checks passed → Deployment successful
└─ Any check failed → Manual investigation required
```

---

## File Organization

```
Solomanager-dev/
├── Rogue.API/                          # Backend API
│   ├── Program.cs                      # Startup
│   ├── appsettings.json                # Configuration
│   ├── Controllers/                    # API endpoints
│   ├── Repository/                     # Data access
│   ├── Services/                       # Business logic
│   ├── Data/                           # DbContext
│   └── Rogue.API.csproj
│
├── Rogue.Web/                          # Frontend MVC
│   ├── Program.cs                      # Legacy startup
│   ├── Startup.cs                      # Service config
│   ├── appsettings.json                # Configuration
│   ├── Controllers/                    # MVC controllers
│   ├── Views/                          # Razor templates
│   ├── wwwroot/                        # Static assets
│   └── Rogue.Web.csproj
│
├── Rogue.Common/                       # Shared
│   ├── Models/                         # Domain entities
│   ├── DTOs/                           # Data transfer objects
│   └── Rogue.Common.csproj
│
├── Rogue.API.Tests/                    # Unit tests
│   └── Rogue.API.Tests.csproj
│
├── Rogue.sln                           # Solution file
├── nuget.config                        # NuGet sources
│
├── .env.local                          # Secrets (NOT IN GIT)
├── .env.example                        # Secrets template
├── .gitignore
│
├── docs/                               # Documentation
│   ├── DEPLOYMENT_STARTUP_CONFIGURATION.md
│   ├── QUICK_START_GUIDE.md
│   └── ... (other docs)
│
├── azure-pipelines-ci.yml              # Azure DevOps build
├── azure-pipelines-deploy.yml          # Azure DevOps deploy
│
└── .github/workflows/                  # GitHub Actions
    ├── dotnet6-windows-ci.yml          # Build workflow
    └── deploy-production.yml           # Deploy workflow
```

---

## Key Port Mappings

```
┌────────────────────────────────────────────────────────────────┐
│                     PORT REFERENCE                             │
└────────────────────────────────────────────────────────────────┘

LOCAL DEVELOPMENT
├─ Rogue.API (REST Backend):          https://localhost:44365
│  ├─ Swagger UI:                      /swagger/index.html
│  ├─ API Health Check:                /health
│  └─ Hangfire Dashboard:              /hangfire (admin only)
│
├─ Rogue.Web (MVC Frontend):          https://localhost:5002
│  ├─ Login:                           /Login
│  ├─ Dashboard:                       /Home/Index
│  └─ Health Check:                    /health
│
└─ SQL Server:                         4.151.208.93:1433
   ├─ Database: SoloManager_Dev
   ├─ Auth: SQL Server (solodevuser)
   └─ Connection pooling: 5-100


PRODUCTION (AZURE)
├─ Rogue.API:                         https://api.solomanager.com
├─ Rogue.Web:                         https://solomanager.com
├─ SQL Server:                        Private endpoint (Azure VNet)
└─ Application Insights:              Centralized logging/monitoring
```

---

This document provides complete visibility into SoloManager's deployment and startup architecture.

For quick start, see **QUICK_START_GUIDE.md**

For detailed configuration, see **DEPLOYMENT_STARTUP_CONFIGURATION.md**

