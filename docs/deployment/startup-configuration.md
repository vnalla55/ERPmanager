# SoloManager Deployment & Startup Configuration Report

**Generated:** 2025-11-18
**Framework:** .NET 6 (C# 10.0)
**Status:** Production-Ready with CI/CD Pipelines

---

## Executive Summary

SoloManager is a fully containerization-ready .NET 6 ASP.NET Core application with:
- **No Docker setup** currently configured (built for traditional Windows/Azure deployment)
- **Two-tier architecture**: Rogue.API (REST backend) + Rogue.Web (MVC frontend)
- **Automated CI/CD**: Azure Pipelines (self-hosted) + GitHub Actions (cloud)
- **Database**: SQL Server 2019+ with 379 tables (368 dbo + 11 Scheduler)
- **Background Jobs**: Hangfire for recurring tasks and job scheduling
- **Authentication**: JWT Bearer tokens (API) + Session-based (Web)

---

## Project Structure

```
Solomanager-dev/
├── Rogue.API/                     # ASP.NET Core 6 Web API
│   ├── Program.cs                 # Startup (minimal hosting model)
│   ├── appsettings.json           # Configuration
│   ├── Properties/launchSettings.json (MISSING - using Program.cs)
│   ├── Controllers/               # 100+ API endpoints
│   ├── Repository/                # IRepository implementation
│   └── Rogue.API.csproj           # Project file
│
├── Rogue.Web/                     # ASP.NET Core 6 MVC Application
│   ├── Program.cs                 # Legacy hosting (old style)
│   ├── Startup.cs                 # Service configuration
│   ├── appsettings.json           # Configuration
│   ├── Controllers/               # MVC controllers
│   ├── Views/                     # Razor views
│   └── Rogue.Web.csproj           # Project file
│
├── Rogue.Common/                  # Shared library
│   └── Models, DTOs, Constants
│
├── Rogue.API.Tests/               # Unit tests (.NET 6)
│
├── .env.local                     # Local environment variables (CONTAINS SECRETS)
├── .env.example                   # Template for .env.local
├── azure-pipelines-ci.yml         # Azure DevOps CI/CD
├── azure-pipelines-build.yml      # Build pipeline
├── azure-pipelines-deploy.yml     # Deployment pipeline
│
└── .github/workflows/
    ├── dotnet6-windows-ci.yml     # GitHub Actions CI (Windows)
    ├── deploy-production.yml      # GitHub Actions CD (to Azure)
    └── ci-complete.yml            # Complete CI workflow
```

---

## Environment Configuration

### Required Environment Variables

#### Database Connection
```
MSSQL_CONNECTION_STRING=Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=***;TrustServerCertificate=true
```

**Production Override:**
- Stored in Azure Key Vault: `solomanager-kv.vault.azure.net`
- Loaded via `Azure.Identity` + `Azure.Security.KeyVault.Secrets`

#### Telerik License
```
TELERIK_LICENSE_PATH=C:\\Users\\YOUR_USERNAME\\AppData\\Roaming\\Telerik\\telerik-license.txt
```

#### API Configuration
```
JWT_SECRET=krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7
ASPNETCORE_ENVIRONMENT=Development|Staging|Production
ASPNETCORE_URLS=https://localhost:44365  # API
                 https://localhost:5002   # Web
```

#### Third-Party Integrations (Optional)
```
# QuickBooks
QuickBooks__ConsumerKey=***
QuickBooks__ConsumerSecret=***

# SendGrid Email
SENDGRID_API_KEY=***

# Azure Storage
AZURE_STORAGE_CONNECTION_STRING=***

# Google Translate API
GoogleAPI__ApiKey=***

# Bill.com
BILLCOM_API_KEY=***
BILLCOM_API_URL=https://api.bill.com/v2
```

### Configuration Files

#### Rogue.API/appsettings.json
```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
  },
  "BaseAPIURL": "https://localhost:44365",
  "WebBaseUrl": "https://localhost:50992",
  "Env": "LOCAL",  // LOCAL|STAGING|PROD
  "EmailService": "SMTP",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "AzureKeyVault": {
    "VaultUri": "https://solomanager-kv.vault.azure.net/",
    "UseAzureKeyVault": true
  }
}
```

#### Rogue.Web/appsettings.json
```json
{
  "Serilog": {
    "MinimumLevel": { "Default": "Information" },
    "WriteTo": [{
      "Name": "File",
      "Args": { "path": "Logs/log-.txt", "rollingInterval": "Day" }
    }]
  },
  "SessionTimeOut": 60,
  "WebApiBaseUrl": "https://localhost:44365"
}
```

---

## Startup Procedures

### Prerequisites
- **.NET 6 SDK** (`dotnet --version` should show 6.0.x or higher)
- **SQL Server** access to `SoloManager_Dev` database
- **Telerik License** file in `C:\Users\YOUR_USERNAME\AppData\Roaming\Telerik\`
- **Visual Studio 2022** or **VS Code** with C# extension

### Local Development Startup

#### Step 1: Setup Environment
```bash
# Clone repository
git clone https://github.com/YourOrg/Solomanager-dev.git
cd Solomanager-dev-master

# Copy environment template
cp .env.example .env.local

# Edit .env.local with your credentials
# - MSSQL_CONNECTION_STRING: Get from team lead
# - TELERIK_LICENSE_PATH: Verify path exists
```

#### Step 2: Restore & Build
```bash
# Restore NuGet packages (includes Telerik)
dotnet restore

# Build solution (Release configuration)
dotnet build --configuration Release
```

**Expected Output:**
```
Build succeeded. 0 Warning(s)
```

#### Step 3: Run API Server
```bash
# Terminal 1: Start API (Port 44365)
cd Rogue.API
dotnet run --urls "https://localhost:44365"

# Expected output:
# info: Microsoft.Hosting.Lifetime[14]
#   Now listening on: https://localhost:44365
# info: Microsoft.Hosting.Lifetime[0]
#   Application started. Press Ctrl+C to stop.
```

#### Step 4: Run Web Application
```bash
# Terminal 2: Start Web App (Port 5002)
cd Rogue.Web
dotnet run --urls "https://localhost:5002"

# Expected output:
# info: Microsoft.Hosting.Lifetime[14]
#   Now listening on: https://localhost:5002
```

#### Step 5: Access Applications
- **API Swagger UI**: https://localhost:44365/swagger/index.html
- **Web Application**: https://localhost:5002
- **Hangfire Dashboard**: https://localhost:44365/hangfire (requires admin role)

### Startup Verification Checklist

- [ ] API responds on https://localhost:44365 (HTTP 200)
- [ ] Swagger UI loads at /swagger/index.html
- [ ] Database connection successful (check logs for "Connected to SoloManager_Dev")
- [ ] Web app loads at https://localhost:5002
- [ ] Login page appears without errors
- [ ] Hangfire jobs table accessible in database
- [ ] No SSL certificate warnings in browser
- [ ] Log files created in `Logs/` directory

---

## Startup Configuration Details

### Rogue.API Startup (Program.cs)

**Framework**: Minimal Hosting Model (.NET 6+)

**Initialization Steps:**
1. Create WebApplication builder
2. Configure Serilog logging pipeline (file output: `Logs/log-*.txt`)
3. Register Controllers with System.Text.Json (NOT Newtonsoft.Json)
4. Setup Swagger/OpenAPI documentation
5. Configure JWT authentication
6. Register database context (DbContext)
7. Setup Hangfire background jobs
8. Configure CORS
9. Enable health checks
10. Build and run application

**Key Configuration:**
```csharp
// System.Text.Json (10-20x faster than Newtonsoft)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // PascalCase
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// Hangfire Jobs (SQL Server)
services.AddHangfire(config =>
    config.UseSqlServerStorage(connectionString));
services.AddHangfireServer();
```

### Rogue.Web Startup (Startup.cs + Program.cs)

**Framework**: Legacy Hosting Model (IHostBuilder)

**Service Registration (ConfigureServices):**
1. Session timeout configuration (default: 60 minutes)
2. MVC with Razor Runtime Compilation
3. HttpClient with SSL bypass in Development
4. Distributed Memory Cache
5. SignalR for real-time updates
6. Cookie Authentication
7. Telerik UI Components

**Middleware Configuration (Configure):**
1. Exception handling
2. HTTPS redirection
3. Static file serving
4. Routing
5. Authentication/Authorization
6. Session management

**Key Configuration:**
```csharp
// HttpClient with SSL bypass (Dev only)
services.AddHttpClient<IApiHelper, ApiHelper>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
})
.ConfigurePrimaryHttpMessageHandler(provider =>
{
    var handler = new HttpClientHandler();
    if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    {
        handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
    }
    return handler;
});

// SignalR Configuration
services.AddSignalR(options =>
{
    options.KeepAliveInterval = TimeSpan.FromMinutes(60);
    options.ClientTimeoutInterval = TimeSpan.FromMinutes(60);
});
```

---

## Containerization Status

### Currently NOT Dockerized
- No `Dockerfile` present
- No `docker-compose.yml` present
- Designed for Azure App Service or Windows Server deployment
- **Recommendation**: Add Docker support for:
  - Local development (docker-compose)
  - Production deployment (Azure Container Registry)
  - Kubernetes orchestration (if scaling required)

### Required for Containerization

**Dockerfile (Multi-stage):**
```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS builder
WORKDIR /src

# Copy project files
COPY ["Rogue.API/Rogue.API.csproj", "Rogue.API/"]
COPY ["Rogue.Common/Rogue.Common.csproj", "Rogue.Common/"]

# Restore packages
RUN dotnet restore "Rogue.API/Rogue.API.csproj"

# Copy source code
COPY . .
WORKDIR "/src/Rogue.API"

# Build and publish
RUN dotnet build "Rogue.API.csproj" -c Release -o /app/build
RUN dotnet publish "Rogue.API.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=builder /app/publish .

EXPOSE 80 443
ENTRYPOINT ["dotnet", "Rogue.API.dll"]
```

---

## CI/CD Pipelines

### Azure DevOps Pipeline (azure-pipelines-ci.yml)

**Agent**: Self-hosted Windows runner (`Solom`)

**Build Variables:**
```yaml
buildConfiguration: 'Release'
DOTNET_SKIP_FIRST_TIME_EXPERIENCE: 1
DOTNET_NOLOGO: 1
```

**Pipeline Stages:**

#### Stage 1: Build & Quality
```
Checkout Code
  ↓
Display dotnet info
  ↓
Configure Telerik NuGet feed (using TELERIK_NUGET_KEY secret)
  ↓
Restore NuGet packages
  ↓
Build solution (Release configuration)
```

#### Stage 2: Test Execution
```
Run Unit Tests (.NET 6)
  ↓
Generate code coverage reports
  ↓
Publish test results
```

#### Stage 3: Code Quality
```
Run SonarQube analysis (if configured)
  ↓
Generate SAST reports
```

**Trigger Conditions:**
- Push: master, main, develop, feature/*
- Pull Request: master, main, develop
- Exclude: docs/**, .github/**

---

### GitHub Actions Workflows

#### 1. CI: dotnet6-windows-ci.yml
**Trigger:** Push to main/master/develop/feature/*, PR to main/master/develop

**Environment Variables (Secrets):**
- `DEFAULT_CONNECTION` → appsettings.json ConnectionStrings
- `HANGFIRE_CONNECTION` → Hangfire job storage
- `JWT_SECRET` → API authentication secret
- `TELERIK_NUGET_KEY` → Telerik package feed
- `QB_CONSUMER_KEY` / `QB_CONSUMER_SECRET` → QuickBooks
- `SENDGRID_API_KEY` → Email service
- `GOOGLE_API_KEY` → Translation service

**Jobs:**
```
Checkout Code
  ↓
Setup .NET 6 SDK
  ↓
Configure Telerik NuGet feed
  ↓
Restore packages
  ↓
Build (Release)
```

#### 2. CD: deploy-production.yml
**Trigger:** Push to master branch OR manual workflow_dispatch

**Deployment Targets:**
- **API**: Azure App Service `solomanager-api`
- **Web**: Azure App Service `solomanager-web`

**Deployment Steps:**
```
Checkout & Setup .NET 6
  ↓
Configure Telerik NuGet
  ↓
Restore & Build
  ↓
Publish Rogue.API → ./publish/api
  ↓
Publish Rogue.Web → ./publish/web
  ↓
Deploy API to Azure (using publish profile)
  ↓
Deploy Web to Azure (using publish profile)
  ↓
Verify API health check
  ↓
Verify Web health check
```

**Required Secrets:**
```
AZURE_API_PUBLISH_PROFILE      # Azure App Service API
AZURE_WEB_PUBLISH_PROFILE      # Azure App Service Web
TELERIK_NUGET_KEY              # Telerik packages
```

---

## Hangfire Configuration

### Background Job Scheduling

**Database Storage**: SQL Server Scheduler schema (11 tables)

**Key Tables:**
- `Scheduler.Job` - Job definitions and state
- `Scheduler.JobQueue` - Queued jobs for processing
- `Scheduler.Set` - Time-indexed job collections
- `Scheduler.List` - Generic list storage
- `Scheduler.Hash` - Generic key-value storage

**Recurring Jobs (Examples):**
- QuickBooks API token refresh (30 minutes)
- Bill.com synchronization (hourly)
- Invoice generation from job tickets (daily)
- Email notifications (varies)

**Dashboard Access:**
```
https://localhost:44365/hangfire
```

**Requires Admin role to access**

---

## Database Connection

### Development Connection String
```
Server=4.151.208.93,1433;
Database=SoloManager_Dev;
User Id=solodevuser;
Password=***;
TrustServerCertificate=true;
MultipleActiveResultSets=True;
Connection Timeout=30;
Command Timeout=60;
Min Pool Size=5;
Max Pool Size=100;
```

### Production Connection String
- Stored in Azure Key Vault
- Loaded via Managed Identity (Azure.Identity)
- Never exposed in code or logs

### Database Schema
- **Total Tables**: 379 (368 dbo + 11 Scheduler)
- **Main Schemas**: dbo, Scheduler
- **Key Tables**:
  - Users, UserRoles, UserClaims
  - Projects, JobTickets, ChangeOrders
  - Invoices, PurchaseOrders, Payments
  - Assets, Equipment, Fleet
  - Vendors, Customers, Employees
  - Hangfire job tables (Scheduler schema)

---

## Logging Configuration

### Serilog Setup (Both Projects)

**API (Program.cs):**
```csharp
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.File(
            path: Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt"),
            rollingInterval: RollingInterval.Day,
            shared: false,
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message}");
});
```

**Log Output:**
- **Location**: `./Logs/log-YYYY-MM-DD.txt`
- **Rotation**: Daily
- **Levels**: Information, Warning, Error, Fatal

**Log Levels:**
- Default: Information
- Microsoft.* : Warning (suppress noisy framework logs)
- Microsoft.Hosting.Lifetime: Information (startup/shutdown)

---

## Required Secrets for Deployment

### GitHub Actions Secrets
```
Name                          Purpose
────────────────────────────────────────────────────────
AZURE_API_PUBLISH_PROFILE     Azure App Service API deployment
AZURE_WEB_PUBLISH_PROFILE     Azure App Service Web deployment
DEFAULT_CONNECTION            MSSQL connection string
HANGFIRE_CONNECTION           Hangfire job storage connection
JWT_SECRET                    API authentication secret
TELERIK_NUGET_KEY             Telerik component library
QB_CONSUMER_KEY               QuickBooks authentication
QB_CONSUMER_SECRET            QuickBooks authentication
SENDGRID_API_KEY              Email service API key
GOOGLE_API_KEY                Google Translate API key
```

### Azure DevOps Pipeline Variables
```
TELERIK_NUGET_KEY             (marked as Secret)
```

---

## Troubleshooting Startup Issues

### Build Failures

**Problem**: `fatal: no matching function for call to 'DotNetCoreCLI'`
- **Cause**: Telerik NuGet feed not configured
- **Solution**: Run `dotnet nuget add source` step before restore

**Problem**: "Could not find a version of the product that matched"
- **Cause**: Telerik license expired or NuGet key invalid
- **Solution**: Verify TELERIK_NUGET_KEY in secrets

**Problem**: "error CS0246: The type or namespace name could not be found"
- **Cause**: Package restore incomplete
- **Solution**: `dotnet clean && dotnet restore`

### Runtime Issues

**Problem**: "Connection refused" on https://localhost:44365
- **Cause**: HTTPS certificate not trusted
- **Solution**: Run `dotnet dev-certs https --trust` (Windows/Linux)

**Problem**: "Could not connect to database"
- **Cause**: Wrong connection string in appsettings.json
- **Solution**: Verify credentials in .env.local, check VPN/firewall

**Problem**: "Telerik license not found"
- **Cause**: TELERIK_LICENSE_PATH incorrect
- **Solution**: Verify path in .env.local (example: `C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt`)

**Problem**: "JWT validation failed"
- **Cause**: Secret key mismatch between API and Web
- **Solution**: Ensure AppSettings.Secret matches in both appsettings.json files

**Problem**: Session timeout errors in Web app
- **Cause**: Session store not properly configured
- **Solution**: Verify distributed cache is running (AddDistributedMemoryCache)

---

## Production Deployment Checklist

### Pre-Deployment
- [ ] All unit tests pass (95%+ coverage)
- [ ] Build succeeds in Release configuration
- [ ] No security vulnerabilities detected
- [ ] Database migrations tested on staging
- [ ] Hangfire jobs configured and tested
- [ ] Email service configured (SendGrid)
- [ ] QuickBooks/Bill.com credentials updated

### Azure Deployment
- [ ] Create App Service plans (API + Web)
- [ ] Configure application settings (all secrets in Key Vault)
- [ ] Setup managed identity for Azure authentication
- [ ] Configure database firewall rules
- [ ] Enable Application Insights monitoring
- [ ] Setup log aggregation (Application Insights Logs)

### Post-Deployment
- [ ] Run health check endpoints
- [ ] Verify database connectivity
- [ ] Check Hangfire dashboard
- [ ] Monitor application insights logs
- [ ] Test login/authentication flow
- [ ] Verify email notifications work
- [ ] Check QuickBooks sync operations

---

## Performance Optimization

### Current Settings
- **Connection Pool**: 5-100 (configured in connection string)
- **Session Timeout**: 60 minutes
- **SignalR Keep-Alive**: 60 minutes
- **HttpClient Timeout**: 5 minutes
- **Database Command Timeout**: 60 seconds

### Recommendations for Production
1. **Enable Response Compression**: Add gzip/brotli compression for API responses
2. **Implement Caching**: Redis for distributed caching
3. **Add CDN**: For static assets (wwwroot/)
4. **Optimize Database**: Add indexes for frequently queried fields
5. **Monitor Performance**: Application Insights APM
6. **Load Testing**: Conduct before deployment

---

## Maintenance & Monitoring

### Health Check Endpoints
- **API**: `https://api.solomanager.com/health`
- **Web**: `https://solomanager.com/health`

### Log Monitoring
- **Location**: Application Insights (production)
- **Local**: `./Logs/log-YYYY-MM-DD.txt` (development)

### Database Maintenance
- Weekly: Backup verification
- Monthly: Index fragmentation analysis
- Quarterly: Archive old logs/job records

---

## Key Files Summary

| File | Purpose | Type |
|------|---------|------|
| `.env.local` | Local environment variables (SECRETS) | Config |
| `.env.example` | Template for .env.local | Template |
| `Rogue.API/appsettings.json` | API configuration | Config |
| `Rogue.Web/appsettings.json` | Web app configuration | Config |
| `Rogue.API/Program.cs` | API startup code | Code |
| `Rogue.Web/Startup.cs` | Web app configuration | Code |
| `Rogue.API/Rogue.API.csproj` | API project file | Project |
| `Rogue.Web/Rogue.Web.csproj` | Web project file | Project |
| `azure-pipelines-ci.yml` | Azure DevOps build pipeline | CI/CD |
| `.github/workflows/dotnet6-windows-ci.yml` | GitHub Actions CI | CI/CD |
| `.github/workflows/deploy-production.yml` | GitHub Actions CD | CI/CD |

---

## Quick Command Reference

```bash
# Restore & Build
dotnet restore
dotnet build --configuration Release

# Run locally
cd Rogue.API && dotnet run --urls "https://localhost:44365"
cd Rogue.Web && dotnet run --urls "https://localhost:5002"

# Run tests
dotnet test Rogue.API.Tests

# Publish for deployment
dotnet publish Rogue.API -c Release -o ./publish/api
dotnet publish Rogue.Web -c Release -o ./publish/web

# Trust HTTPS certificate (local dev)
dotnet dev-certs https --trust

# Create EF Core migration
dotnet ef migrations add MigrationName -p Rogue.API -s Rogue.API

# Update database
dotnet ef database update -p Rogue.API -s Rogue.API

# Clean build
dotnet clean && dotnet restore && dotnet build
```

---

## Contact & Support

- **Database Issues**: Check .mcp.json MCP Server configuration
- **Build Failures**: Verify Telerik NuGet credentials in CI/CD secrets
- **Deployment Issues**: Check Azure App Service logs in Application Insights
- **Business Logic**: See docs/architecture/business-domains.md

---

**Document Version**: 1.0
**Last Updated**: 2025-11-18
**Status**: Production-Ready
