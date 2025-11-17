# SoloManager Plugin Deployment - Quick Reference Guide

**At a Glance: All Critical Issues in One Document**

---

## Critical Issues - Must Fix Immediately

### 1. CRITICAL SECURITY: Hardcoded Secrets Exposed

**What's Wrong:**
```
File: Rogue.API/appsettings.json
- Line 4: JWT Secret in plaintext
- Line 7: Database password in plaintext
```

**Quick Fix:**
```bash
# Generate new JWT secret
openssl rand -base64 32

# Store in Azure Key Vault
az keyvault secret set --vault-name "solomanager-kv" --name "jwt-secret" --value "<GENERATED_SECRET>"

# Update appsettings.json
# OLD: "Secret": "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"
# NEW: "Secret": "${JWT_SECRET}"
```

**Why This Matters:** Anyone with repository access can forge authentication tokens and access the database.

---

### 2. CRITICAL: Empty MCP Database Connection

**What's Wrong:**
```json
File: solomanager.mcp.json
"env": {
    "CONNECTION_STRING": ""  // Empty!
}
```

**Quick Fix:**
```json
"env": {
    "CONNECTION_STRING": "${DB_CONNECTION_STRING}"
}
```

**Why This Matters:** MCP cannot query database, blocking schema validation and migration verification.

---

### 3. CRITICAL: Hardcoded Localhost URLs

**What's Wrong:**
```json
"BaseAPIURL": "https://localhost:44365",
"WebBaseUrl": "https://localhost:50992"
```

**Quick Fix:**
Use environment variables for each environment:
```bash
Development:  https://localhost:44365
Staging:      https://api-staging.solomanager.com
Production:   https://api.solomanager.com
```

**Why This Matters:** Cannot deploy to production; staging will redirect to localhost.

---

### 4. CRITICAL: Developer Path Leak in Config

**What's Wrong:**
```json
"command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\..."
```

**Quick Fix:**
```json
"command": "dotnet",
"args": ["${MSSQL_MCP_DLL_PATH}"]
```

**Why This Matters:** Exposes username, breaks on different machines, fails in CI/CD.

---

## High Priority Issues - Fix This Week

### 5. HIGH: Magick.NET Has 11 Security Vulnerabilities

**What's Wrong:**
```xml
<PackageReference Include="Magick.NET-Q16-AnyCPU" Version="14.2.0" />
```

**Issue:** 6 high-severity CVEs including remote code execution

**Quick Check:**
```bash
dotnet list package --vulnerable
```

**Remediation:**
```bash
# Check for newer version
dotnet outdated

# Update or replace
dotnet package update Magick.NET-Q16-AnyCPU
# OR use SkiaSharp (already in project)
```

---

### 6. HIGH: Duplicate Service Registration

**What's Wrong:**
```csharp
// Line 49
services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));

// Line 51 - DUPLICATE!
services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));
```

**Quick Fix:**
Delete line 51.

---

### 7. HIGH: Hangfire May Not Be Configured

**What's Wrong:**
Comment in Startup.cs says "HANGFIRE REMOVED FROM STARTUP.CS - Now configured ONLY in Program.cs"

**Quick Check:**
```bash
# Verify these exist in Program.cs
grep -n "AddHangfire\|UseHangfireServer" Rogue.API/Program.cs

# Should see:
# - services.AddHangfire(...)
# - services.AddHangfireServer()
# - app.UseHangfireDashboard(...)
```

---

### 8. HIGH: Self-Hosted CI/CD Agent

**What's Wrong:**
```yaml
pool:
  name: 'Solom'  # Pipeline fails if this agent pool is down
```

**Quick Fix:**
```yaml
pool:
  vmImage: 'windows-latest'
  demands:
    - msbuild
    - visualstudio
```

---

## Medium Priority Issues - Fix Next Sprint

### 9. MEDIUM: Mixed JSON Libraries

**What's Wrong:**
- API uses: System.Text.Json
- Web uses: Newtonsoft.Json

**Quick Fix:**
Standardize on System.Text.Json (faster, built-in):

```csharp
// Rogue.API/Startup.cs - KEEP as is
services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Rogue.Web/Startup.cs - CHANGE to System.Text.Json
services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
// REMOVE: .AddNewtonsoftJson(...)
```

---

### 10. MEDIUM: Outdated Package Versions

**What's Wrong:**
```xml
<!-- Rogue.Common/Rogue.Common.csproj -->
<PackageReference Include="Microsoft.AspNetCore.Http.Features" Version="5.0.6" />
<!-- Should be 6.0.0 -->
```

**Quick Fix:**
```bash
cd Rogue.Common
dotnet package update
```

---

## Deployment Checklist (Copy & Paste)

```bash
# Before deploying:
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# 1. Check for hardcoded secrets
echo "=== Checking for hardcoded secrets ==="
grep -r "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7" . 2>/dev/null || echo "✓ JWT secret not found in code"
grep -r "1careStar" . 2>/dev/null || echo "✓ DB password not found in code"
grep -r "localhost:44365" . --include="*.json" 2>/dev/null | grep -v node_modules || echo "✓ Localhost URLs properly externalized"

# 2. Check for vulnerable packages
echo "=== Checking for vulnerable packages ==="
dotnet list package --vulnerable

# 3. Run build
echo "=== Building solution ==="
dotnet clean
dotnet restore
dotnet build --configuration Release

# 4. Run tests
echo "=== Running tests ==="
dotnet test --configuration Release --filter "Category!=Integration"

# 5. Validate configuration
echo "=== Validating configuration ==="
# Verify these environment variables are set:
# - JWT_SECRET
# - DB_CONNECTION_STRING
# - API_BASE_URL
# - WEB_BASE_URL
```

---

## Quick Environment Setup

### Development
```bash
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:JWT_SECRET = "your-256-bit-secret-here"
$env:DB_CONNECTION_STRING = "Server=localhost;Database=SoloManager_Dev;..."
$env:API_BASE_URL = "https://localhost:44365"
$env:WEB_BASE_URL = "https://localhost:5002"
$env:APP_DATA_PATH = "C:\app\data"
```

### Staging
```bash
$env:ASPNETCORE_ENVIRONMENT = "Staging"
$env:JWT_SECRET = (Get from Azure Key Vault)
$env:DB_CONNECTION_STRING = (Get from Azure Key Vault)
$env:API_BASE_URL = "https://api-staging.solomanager.com"
$env:WEB_BASE_URL = "https://staging.solomanager.com"
$env:APP_DATA_PATH = "/var/app/data"
```

### Production
```bash
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:JWT_SECRET = (Get from Azure Key Vault)
$env:DB_CONNECTION_STRING = (Get from Azure Key Vault)
$env:API_BASE_URL = "https://api.solomanager.com"
$env:WEB_BASE_URL = "https://solomanager.com"
$env:APP_DATA_PATH = "/var/app/data"
```

---

## Files That Need Changes

### Must Change (Security):
- [ ] `Rogue.API/appsettings.json` - Remove hardcoded secrets
- [ ] `solomanager.mcp.json` - Fix empty connection string and path
- [ ] Create `Rogue.API/appsettings.Production.json` - Environment-specific config
- [ ] Create `Rogue.API/appsettings.Staging.json` - Environment-specific config

### Should Change (Functionality):
- [ ] `Rogue.API/Startup.cs` - Remove duplicate service registration (line 51)
- [ ] `Rogue.API/Program.cs` - Verify Hangfire configuration exists
- [ ] `.mcp.json` - Add timeout and error handling for Telerik
- [ ] `azure-pipelines-build.yml` - Use cloud agents instead of 'Solom' pool

### Nice to Have (Quality):
- [ ] `Rogue.Common/Rogue.Common.csproj` - Update to .NET 6 packages
- [ ] `Rogue.API/Rogue.API.csproj` - Update Magick.NET or replace with SkiaSharp
- [ ] `Rogue.Web/Startup.cs` - Standardize on System.Text.Json
- [ ] Add configuration validation at application startup

---

## Test Commands

```powershell
# Test MCP MSSQL connection
$env:CONNECTION_STRING = "Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
& "path\to\MssqlMcp.exe"

# Test Telerik MCP
npx @progress/telerik-aspnetcore-html-mcp --version

# Test application can start
cd Rogue.API
dotnet run

# Test API is responding
curl -X GET https://localhost:44365/api/health
```

---

## Key Files for Reference

| Document | Purpose |
|----------|---------|
| `PLUGIN_CONFIGURATION_AUDIT.md` | **Complete audit** of all 17 issues with details |
| `REMEDIATION_SCRIPTS.md` | **Ready-to-use scripts** to fix each issue |
| `CONFIGURATION_ISSUES_SUMMARY.json` | **Machine-readable** summary for tooling |
| `QUICK_REFERENCE.md` | **This file** - quick overview |

---

## Priority By Risk

| Priority | Risk | Issues | Time |
|----------|------|--------|------|
| 🔴 Critical (Do Today) | Security/Auth failures | 1,2,3,4,5,16 | 4 hours |
| 🟠 High (Do This Week) | Functionality broken | 6,7,8,9,12,13 | 5 hours |
| 🟡 Medium (Do This Sprint) | Quality/Performance | 10,11,14,15,17 | 6 hours |

---

## Who To Ask

**Questions about:**
- Security/Secrets → Ask about Azure Key Vault integration
- Database/MCP → Check MCP server configuration files
- Deployment → Review CI/CD pipeline files
- Application startup → Check Program.cs and Startup.cs

---

**Last Updated:** November 17, 2025
**Status:** 17 issues identified, 6 critical
**Next Step:** Start with Critical Security issues (Phase 1)

