# SoloManager Startup Commands - Quick Reference

**Fast copy-paste startup commands for all scenarios.**

---

## Local Development Startup (Default)

```bash
# Terminal 1: Start API Server
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API
dotnet run --urls "https://localhost:44365"
```

```bash
# Terminal 2: Start Web Application
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web
dotnet run --urls "https://localhost:5002"
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
  Now listening on: https://localhost:44365

info: Microsoft.Hosting.Lifetime[0]
  Application started. Press Ctrl+C to stop.
```

---

## Initial Setup (First Time Only)

```bash
# Navigate to project
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Copy environment template
copy .env.example .env.local

# Edit .env.local with your credentials
# - MSSQL_CONNECTION_STRING=Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=YOUR_PASSWORD;...
# - TELERIK_LICENSE_PATH=C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt

# Restore packages
dotnet restore

# Build solution
dotnet build --configuration Release
```

---

## Rebuild & Clean

```bash
# Full clean build
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
dotnet clean
dotnet restore
dotnet build --configuration Release

# OR (faster):
dotnet clean && dotnet restore && dotnet build --configuration Release
```

---

## Run API Only

```bash
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API
dotnet run
```

**Access Points:**
- API: https://localhost:44365
- Swagger UI: https://localhost:44365/swagger/index.html
- Health Check: https://localhost:44365/health
- Hangfire Dashboard: https://localhost:44365/hangfire

---

## Run Web Only

```bash
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web
dotnet run
```

**Access Points:**
- Web App: https://localhost:5002
- Login: https://localhost:5002/Login
- Health Check: https://localhost:5002/health

---

## Run Tests

```bash
# Run all unit tests
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
dotnet test Rogue.API.Tests

# Run specific test class
dotnet test Rogue.API.Tests --filter "ClassName"

# Run with verbose output
dotnet test --verbosity detailed

# Run with code coverage
dotnet test /p:CollectCoverage=true
```

---

## Database Commands (Entity Framework Core)

```bash
# Add new migration
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API
dotnet ef migrations add MigrationName

# Update database (apply pending migrations)
dotnet ef database update

# Revert last migration
dotnet ef database update PreviousMigrationName

# List migrations
dotnet ef migrations list

# Remove last unapplied migration
dotnet ef migrations remove
```

---

## Publish & Build for Deployment

```bash
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Publish API
dotnet publish Rogue.API/Rogue.API.csproj --configuration Release --output ./publish/api

# Publish Web
dotnet publish Rogue.Web/Rogue.Web.csproj --configuration Release --output ./publish/web

# Both
dotnet publish --configuration Release --output ./publish
```

---

## SSL/HTTPS Certificate (Local Dev)

```bash
# Trust HTTPS certificate for local development
dotnet dev-certs https --trust

# Check certificate details
dotnet dev-certs https --check --verbose

# Remove certificate (if needed)
dotnet dev-certs https --clean
```

---

## Check System & Dependencies

```bash
# Check .NET version
dotnet --version

# Check SDK and runtime info
dotnet --info

# Check NuGet packages
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
dotnet package --outdated

# Check solution structure
dotnet sln list

# Verify project references
dotnet project-to-project-references
```

---

## Logging & Diagnostics

```bash
# Enable verbose logging
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API
dotnet run --verbosity diagnostic

# View log files
# Windows: Navigate to ./Logs/ folder
# Or: tail -f "Logs/log-YYYY-MM-DD.txt"

# Check database connection logs
# Search for "[DEBUGGER:]" entries in Logs/log-*.txt
```

---

## Environment Variable Testing

```bash
# Set environment variable (Windows Command Prompt)
set ASPNETCORE_ENVIRONMENT=Development
dotnet run

# Set environment variable (PowerShell)
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run

# Check current environment
echo %ASPNETCORE_ENVIRONMENT%  (CMD)
$env:ASPNETCORE_ENVIRONMENT   (PowerShell)
```

---

## NuGet Package Management

```bash
# Restore packages
dotnet restore

# List packages
dotnet package search "PackageName"

# Update specific package
dotnet package update PackageName

# Configure NuGet source
dotnet nuget add source "https://nuget.telerik.com/v3/index.json" `
  --name Telerik `
  --username "api-key" `
  --password "YOUR_TELERIK_KEY" `
  --store-password-in-clear-text `
  --configfile nuget.config
```

---

## Port Management

```bash
# Check what's listening on port 44365 (Windows)
netstat -ano | findstr :44365
Get-NetTCPConnection -LocalPort 44365 | Select-Object -ExpandProperty OwningProcess

# Kill process on port (Windows PowerShell - Admin)
Stop-Process -Id PROCESSID -Force

# Run on different port
dotnet run --urls "https://localhost:44366"
```

---

## Git & Version Control

```bash
# Check git status
git status

# See recent commits
git log --oneline -10

# View changes
git diff

# Create feature branch
git checkout -b feature/my-feature

# Push changes
git add .
git commit -m "feat: description"
git push origin feature/my-feature

# Update from remote
git pull origin master
```

---

## Docker Commands (When Containerized)

```bash
# Build Docker image
docker build -t solomanager-api:latest .

# Run container
docker run -p 44365:80 solomanager-api:latest

# Docker Compose
docker-compose up -d
docker-compose logs -f
docker-compose down
```

---

## Azure Deployment Commands

```bash
# Login to Azure
az login

# Check current subscription
az account show

# Deploy using publish profile
dotnet publish -c Release
# Then use Azure Portal or Azure CLI to deploy

# View app logs
az webapp log tail --name solomanager-api --resource-group YOUR_RG

# Set configuration
az webapp config appsettings set -n solomanager-api -g YOUR_RG --settings KEY=VALUE
```

---

## Troubleshooting Commands

```bash
# Check all dependencies
dotnet restore --verbosity diagnostic

# Rebuild project cache
dotnet clean -c Release
dotnet build -c Release

# Check for deprecated APIs
dotnet package analyze

# Verify solution integrity
dotnet sln list
dotnet build --no-restore

# Force full rebuild
dotnet clean --configuration Release
dotnet build --configuration Release --no-incremental
```

---

## Common Workflow

```bash
# Daily startup (assuming previous setup complete)
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Update code
git pull origin develop

# Restore packages
dotnet restore

# Run API (Terminal 1)
cd Rogue.API
dotnet run --urls "https://localhost:44365"

# Run Web (Terminal 2)
cd ..\Rogue.Web
dotnet run --urls "https://localhost:5002"

# Test in browser
# API: https://localhost:44365/swagger/index.html
# Web: https://localhost:5002

# When done (Ctrl+C in both terminals)
# Commit changes
git add .
git commit -m "fix: description"
git push origin feature/my-feature
```

---

## Quick Access

| Task | Command |
|------|---------|
| Start API | `cd Rogue.API && dotnet run` |
| Start Web | `cd Rogue.Web && dotnet run` |
| Build | `dotnet build --configuration Release` |
| Test | `dotnet test` |
| Clean | `dotnet clean && dotnet restore` |
| Database Update | `dotnet ef database update` |
| Create Migration | `dotnet ef migrations add MigrationName` |
| Publish | `dotnet publish -c Release -o ./publish` |

---

## Port Numbers

```
Rogue.API:     44365
Rogue.Web:     5002
SQL Server:    4.151.208.93:1433
```

---

## Files to Edit

```
.env.local                          (credentials - never commit)
Rogue.API/appsettings.json          (API config)
Rogue.Web/appsettings.json          (Web config)
Rogue.API/Program.cs                (API startup)
Rogue.Web/Startup.cs                (Web config)
```

---

**For full documentation**, see:
- `docs/QUICK_START_GUIDE.md`
- `docs/DEPLOYMENT_STARTUP_CONFIGURATION.md`
- `docs/DEPLOYMENT_ARCHITECTURE_OVERVIEW.md`

