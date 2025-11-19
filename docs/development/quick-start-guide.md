# SoloManager Quick Start Guide

**For impatient developers who just want to get running.**

---

## 5-Minute Setup (Windows/Mac/Linux)

### 1. Prerequisites Check
```bash
# Check .NET 6 is installed
dotnet --version
# Should output: 6.0.x or higher

# Check you have SQL Server access
# Test connection to 4.151.208.93:1433
```

### 2. Clone & Setup
```bash
git clone https://github.com/YourOrg/Solomanager-dev.git
cd Solomanager-dev-master

# Copy environment file
cp .env.example .env.local

# Edit .env.local (REQUIRED - add your credentials)
# - MSSQL_CONNECTION_STRING: Get from team lead
# - TELERIK_LICENSE_PATH: Path to your Telerik license
```

### 3. Build
```bash
dotnet restore
dotnet build --configuration Release
```

### 4. Run (Two Terminal Windows)

**Terminal 1 - API:**
```bash
cd Rogue.API
dotnet run --urls "https://localhost:44365"
```

**Terminal 2 - Web:**
```bash
cd Rogue.Web
dotnet run --urls "https://localhost:5002"
```

### 5. Access
- **API**: https://localhost:44365 (Swagger UI: /swagger/index.html)
- **Web**: https://localhost:5002 (MVC application)

---

## Common Startup Commands

```bash
# Full clean build
dotnet clean && dotnet restore && dotnet build --configuration Release

# Run API only (for backend testing)
cd Rogue.API && dotnet run

# Run Web only (for UI testing)
cd Rogue.Web && dotnet run

# Run unit tests
dotnet test Rogue.API.Tests

# Create database migration
dotnet ef migrations add YourMigrationName -p Rogue.API -s Rogue.API

# Apply database migration
dotnet ef database update -p Rogue.API -s Rogue.API

# Publish for production
dotnet publish Rogue.API -c Release -o ./publish/api
dotnet publish Rogue.Web -c Release -o ./publish/web
```

---

## Typical Errors & Fixes

| Error | Fix |
|-------|-----|
| "nuget: The type or namespace name could not be found" | Run `dotnet nuget add source` for Telerik, then `dotnet restore` |
| "Could not connect to database" | Check MSSQL_CONNECTION_STRING in .env.local |
| "Telerik license not found" | Verify TELERIK_LICENSE_PATH exists and is correct |
| "HTTPS certificate validation failed" | Run `dotnet dev-certs https --trust` |
| "Port 44365 already in use" | Change port: `dotnet run --urls "https://localhost:44366"` |
| "JWT validation failed" | Ensure AppSettings.Secret in appsettings.json matches API |

---

## File Locations You'll Need

- **Environment config**: `.env.local` (NEVER commit this)
- **Database config**: `Rogue.API/appsettings.json` (ConnectionStrings section)
- **Web app config**: `Rogue.Web/appsettings.json`
- **API startup**: `Rogue.API/Program.cs` (minimal hosting model)
- **Web startup**: `Rogue.Web/Startup.cs` + `Rogue.Web/Program.cs` (legacy model)
- **Logs**: `./Logs/log-YYYY-MM-DD.txt` (created at runtime)

---

## Port Reference

| Application | Port | URL |
|-------------|------|-----|
| Rogue.API | 44365 | https://localhost:44365 |
| Rogue.Web | 5002 | https://localhost:5002 |
| Hangfire Dashboard | 44365 | https://localhost:44365/hangfire |
| Swagger UI | 44365 | https://localhost:44365/swagger/index.html |

---

## Need Help?

1. **Can't build?** → Check `docs/troubleshooting.md`
2. **Database errors?** → Run database verification in `.mcp.json`
3. **Deployment?** → See `docs/DEPLOYMENT_STARTUP_CONFIGURATION.md`
4. **Architecture questions?** → Check `docs/architecture/business-domains.md`

---

## Key Technologies

- **.NET 6** with C# 10.0
- **ASP.NET Core** Web API + MVC
- **Entity Framework Core 6.x**
- **SQL Server 2019+**
- **Hangfire** for background jobs
- **JWT Authentication**
- **Telerik UI** components
- **Serilog** for logging

---

## Next Steps After Running

1. **Test login** at https://localhost:5002
2. **Check API** at https://localhost:44365/swagger/index.html
3. **View logs** in `./Logs/log-*.txt`
4. **Monitor jobs** at https://localhost:44365/hangfire (requires admin)

---

**For complete documentation**, see `DEPLOYMENT_STARTUP_CONFIGURATION.md`

