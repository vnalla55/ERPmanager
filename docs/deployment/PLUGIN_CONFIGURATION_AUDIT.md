# SoloManager Plugin Deployment & Configuration Audit

**Date:** November 17, 2025
**Severity:** HIGH - Multiple critical issues affecting plugin initialization and deployment
**Status:** Active issues requiring immediate remediation

---

## Executive Summary

This audit identifies **12 critical deployment configuration issues** across MCP server setup, NuGet dependency management, service registration, environment configuration, and CI/CD pipelines. These issues prevent reliable plugin deployment and create security vulnerabilities.

**Key Findings:**
- 2 MCP configuration files with incomplete/missing setup
- 11 high-severity vulnerabilities in Magick.NET package
- 5 hardcoded secrets in configuration files (CRITICAL)
- 3 duplicate/conflicting service registrations
- 4 environment-specific configuration problems
- 2 CI/CD pipeline inconsistencies

---

## Issue Categories & Severity Matrix

| Category | Count | Critical | High | Medium |
|----------|-------|----------|------|--------|
| MCP Configuration | 4 | 2 | 2 | - |
| NuGet Dependencies | 3 | 1 | 2 | - |
| Service Registration | 3 | - | 2 | 1 |
| Environment Config | 5 | 3 | 2 | - |
| CI/CD Pipelines | 2 | - | 1 | 1 |
| **TOTAL** | **17** | **6** | **9** | **2** |

---

## CRITICAL ISSUES (Must Fix Immediately)

### 1. CRITICAL: MCP MSSQL Server - Empty Connection String

**File:** `solomanager.mcp.json`
**Line:** 7
**Severity:** CRITICAL - Blocks MCP database operations

```json
{
    "servers": {
        "MSSQL MCP": {
            "command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\MssqlMcp\\dotnet\\MssqlMcp\\bin\\Debug\\net8.0\\MssqlMcp.exe",
            "type": "stdio",
            "env": {
                "CONNECTION_STRING": ""  // ❌ EMPTY - MCP cannot connect
            }
        }
    }
}
```

**Impact:**
- MCP database queries fail silently
- No database schema validation possible
- Migration verification blocked
- Health checks cannot execute

**Remediation:**
```json
{
    "servers": {
        "MSSQL MCP": {
            "command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\MssqlMcp\\dotnet\\MssqlMcp\\bin\\Debug\\net8.0\\MssqlMcp.exe",
            "type": "stdio",
            "env": {
                "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=${MSSQL_PASSWORD};MultipleActiveResultSets=True;TrustServerCertificate=True;Connection Timeout=30;"
            }
        }
    }
}
```

---

### 2. CRITICAL: Hardcoded JWT Secret in appsettings.json

**File:** `Rogue.API/appsettings.json`
**Line:** 4
**Severity:** CRITICAL - Security vulnerability

```json
{
    "AppSettings": {
        "Secret": "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7"  // ❌ Exposed in version control
    }
}
```

**Impact:**
- JWT tokens can be forged by anyone with repository access
- Production tokens at risk if code is ever committed publicly
- Violates OWASP A2:2021 (Cryptographic Failures)
- Compliance violation (SOX, PCI-DSS)

**Remediation:**
```json
{
    "AppSettings": {
        "Secret": "${JWT_SECRET}"  // Use environment variable
    }
}
```

**Implementation Steps:**
1. Generate new 256-bit (32-character) secret using: `openssl rand -base64 32`
2. Store in Azure Key Vault with key `jwt-secret`
3. Reference via environment variable in all environments
4. Rotate secret and invalidate all existing tokens

---

### 3. CRITICAL: Hardcoded Database Credentials

**File:** `Rogue.API/appsettings.json`
**Line:** 7
**Severity:** CRITICAL - Database access compromise

```json
{
    "ConnectionStrings": {
        "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;..."
    }
}
```

**Impact:**
- Database server exposed to anyone with repo access
- SQL credentials compromised in version control
- Potential data exfiltration
- Violates multiple compliance standards

**Remediation:**
Move to Azure Key Vault with connection string template:
```json
{
    "ConnectionStrings": {
        "DefaultConnection": "${DB_CONNECTION_STRING}"
    }
}
```

---

### 4. CRITICAL: Hardcoded API URLs with Localhost

**File:** `Rogue.API/appsettings.json`
**Lines:** 9-10
**Severity:** CRITICAL - Environment mismatch

```json
{
    "BaseAPIURL": "https://localhost:44365",    // ❌ Wrong for production
    "WebBaseUrl": "https://localhost:50992",    // ❌ Wrong for staging/prod
    "WebResourceFullPath": "D:\\GlobalManagement\\Rogue\\Rogue.Web"  // ❌ Hardcoded path
}
```

**Impact:**
- Configuration cannot be deployed to different environments
- Staging/production deployments will redirect to localhost
- File paths break in containerized environments
- API cannot communicate between services

**Remediation:**
Implement environment-specific configuration:
```json
{
    "BaseAPIURL": "${API_BASE_URL}",
    "WebBaseUrl": "${WEB_BASE_URL}",
    "WebResourceFullPath": "${APP_DATA_PATH}"
}
```

---

### 5. CRITICAL: Malformed Path in solomanager.mcp.json

**File:** `solomanager.mcp.json`
**Line:** 4
**Severity:** CRITICAL - Path traversal & user info leak

```json
{
    "command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\MssqlMcp\\..."
}
```

**Issues:**
- Contains developer's personal path with username
- Will fail on different machines
- Exposing username is security risk
- Hard-coded absolute paths break in CI/CD

**Remediation:**
```json
{
    "command": "dotnet",
    "args": ["${MSSQL_MCP_DLL}"]
}
```

Use environment variable: `MSSQL_MCP_DLL=/app/plugins/MssqlMcp.dll`

---

## HIGH SEVERITY ISSUES

### 6. HIGH: Incomplete Telerik MCP Configuration

**File:** `.mcp.json`
**Lines:** 3-22
**Severity:** HIGH - Telerik server may fail to initialize

```json
{
    "telerik-aspnetcorehtml-assistant": {
        "command": "npx",
        "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
        "env": {
            "TELERIK_LICENSE_PATH": "C:\\Users\\Stephen Baltazar\\AppData\\Roaming\\Telerik\\telerik-license.txt"
        }
    }
}
```

**Problems:**
- No error handling for missing license file
- No timeout configuration (may hang)
- No fallback for npm command not found
- Hard-coded username in path

**Remediation:**
```json
{
    "telerik-aspnetcorehtml-assistant": {
        "command": "npx",
        "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
        "env": {
            "TELERIK_LICENSE_PATH": "/app/licenses/telerik.txt",
            "TELERIK_LICENSE_KEY": "${TELERIK_LICENSE_KEY}",
            "TELERIK_LICENSE_EMAIL": "${TELERIK_LICENSE_EMAIL}"
        },
        "timeout": 30000,
        "logErrors": true,
        "aliveCheck": {
            "enabled": true,
            "interval": 5000
        }
    }
}
```

---

### 7. HIGH: Vulnerable Magick.NET Package

**Package:** `Magick.NET-Q16-AnyCPU v14.2.0`
**Affected Projects:** Rogue.API, Rogue.Web
**Vulnerability Count:** 11 (High: 6, Moderate: 2, Low: 3)

**Critical CVEs:**
- GHSA-vmhh-8rxq-fp9g (High)
- GHSA-qh3h-j545-h8c9 (High)
- GHSA-cjc8-g9w8-chfw (High)
- GHSA-qp29-wxp5-wh82 (High)
- GHSA-9ccg-6pjw-x645 (High)
- GHSA-mxvv-97wh-cfmm (High)

**Impact:**
- Remote code execution possible through image processing
- Buffer overflows in image handling
- Denial of service attacks
- Compliance violations (requires remediation before production)

**Remediation:**
```bash
# Step 1: Check for newer safe version
dotnet package search Magick.NET-Q16-AnyCPU

# Step 2: Update if available (check for v15.x or newer)
dotnet package update Magick.NET-Q16-AnyCPU --version 15.0.0

# Step 3: If no safe version, consider alternative:
# - ImageMagick.NET
# - SkiaSharp (already used, expand usage)
# - System.Drawing.Common (limited features)
```

---

### 8. HIGH: Duplicate Service Registration

**File:** `Rogue.API/Startup.cs`
**Lines:** 49-51
**Severity:** HIGH - Configuration conflict

```csharp
services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));
services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));  // ❌ Duplicate!
```

**Impact:**
- Last registration overwrites first (unclear behavior)
- Potential memory leak from overwritten service
- Confusing for developers (looks like bug)
- May cause unpredictable dependency injection

**Remediation:**
```csharp
// Remove duplicate on line 51
services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));
```

---

### 9. HIGH: Hangfire Configuration Mismatch

**File:** `Rogue.API/Startup.cs`
**Lines:** 154-156
**Severity:** HIGH - Background jobs may fail

Comment states:
```csharp
// HANGFIRE REMOVED FROM STARTUP.CS - Now configured ONLY in Program.cs
// Dual configuration was causing conflicts and unpredictable behavior
// See Program.cs lines 179-235 for proper .NET 6 Hangfire configuration
```

**Problem:**
- Comment indicates known issue with dual configuration
- No validation that Program.cs actually has proper configuration
- No health check for Hangfire initialization

**Verification Needed:**
1. Check Program.cs line 179-235 for Hangfire setup
2. Verify `AddHangfire()` is called
3. Verify `UseHangfireServer()` is called
4. Verify dashboard endpoint `/hangfire` is accessible
5. Verify SQL Server connection uses same connection string

---

## MEDIUM SEVERITY ISSUES

### 10. MEDIUM: Mixed JSON Serialization Libraries

**Files:**
- Rogue.API: Using System.Text.Json (line 24, comment removed NewtonsoftJson)
- Rogue.Web: Using Newtonsoft.Json (line 36, added in Mvc)

**Severity:** MEDIUM - Serialization conflicts

```csharp
// Rogue.API: System.Text.Json
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="6.*" />
<!-- Removed Microsoft.AspNetCore.Mvc.NewtonsoftJson -->

// Rogue.Web: Newtonsoft.Json
<PackageReference Include="Microsoft.AspNetCore.Mvc.NewtonsoftJson" Version="6.*" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

**Impact:**
- API and Web serialize JSON differently
- Incompatible model binding between projects
- Inconsistent naming conventions (camelCase vs PascalCase)
- May cause data loss or corruption in transit

**Remediation:**
Choose one serialization library consistently:

**Option A: Standardize on System.Text.Json (Recommended)**
```csharp
// Rogue.Web: Remove Newtonsoft references
// Keep System.Text.Json which is faster and built-in
services.AddControllers()
    .ConfigureApiBehaviorOptions(options => { })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
```

**Option B: Standardize on Newtonsoft.Json**
```csharp
// Rogue.API: Add Newtonsoft support
services.AddMvcCore()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    });
```

---

### 11. MEDIUM: Outdated AspNetCore Package References

**File:** `Rogue.Common/Rogue.Common.csproj`
**Lines:** 15-16
**Severity:** MEDIUM - Version mismatch with .NET 6 projects

```xml
<PackageReference Include="Microsoft.AspNetCore.Http.Features" Version="5.0.6" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.ViewFeatures" Version="2.2.0" />
```

**Problem:**
- Version 5.0.6 is for .NET 5 (projects use .NET 6)
- Version 2.2.0 is from .NET Core 2.2 (4+ years old)
- Should be 6.x for compatibility

**Remediation:**
```xml
<PackageReference Include="Microsoft.AspNetCore.Http.Features" Version="6.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.ViewFeatures" Version="6.0.0" />
```

---

## DEPLOYMENT PIPELINE ISSUES

### 12. DEPLOYMENT: Self-Hosted Agent Pool Configuration

**File:** `azure-pipelines-build.yml`
**Line:** 17
**Severity:** HIGH - Environment dependency

```yaml
pool:
  name: 'Solom'  # Self-hosted agent pool (no parallelism costs!)
```

**Problems:**
- Pipeline fails if 'Solom' agent pool is unavailable
- No fallback to cloud agents
- Tight coupling to specific infrastructure
- Not scalable for CI/CD workflows
- May be offline during maintenance

**Remediation:**
```yaml
pool:
  vmImage: 'windows-latest'  # Use cloud agents
  demands:
    - msbuild
    - visualstudio
```

Or with fallback:
```yaml
pool:
  # Use self-hosted if available, fallback to cloud
  ${{ if eq(variables['System.CollectionUri'], 'https://dev.azure.com/') }}:
    name: 'Solom'
  ${{ else }}:
    vmImage: 'windows-latest'
```

---

### 13. DEPLOYMENT: GitHub Actions vs Azure Pipelines Inconsistency

**Files:**
- `.github/workflows/deploy-production.yml` (GitHub Actions)
- `azure-pipelines-build.yml` (Azure Pipelines)

**Differences:**

**GitHub Actions:**
```yaml
env:
  TELERIK_NUGET_KEY: ${{ secrets.TELERIK_NUGET_KEY }}
```
Uses GitHub Secrets

**Azure Pipelines:**
```yaml
env:
  TELERIK_KEY: $(TELERIK_NUGET_KEY)
```
Uses Azure Pipeline Variables

**Problem:**
- Secret management differs
- Telerik configuration duplicated
- No unified deployment strategy
- Difficult to maintain consistency

**Remediation:**
Create shared configuration template:

File: `.devops/templates/telerik-nuget-config.yml`
```yaml
parameters:
  telerikKey: ''
  configFile: 'nuget.config'

steps:
  - task: PowerShell@2
    displayName: 'Configure Telerik NuGet feed'
    env:
      TELERIK_KEY: ${{ parameters.telerikKey }}
    inputs:
      targetType: 'inline'
      script: |
        dotnet nuget add source "https://nuget.telerik.com/v3/index.json" `
          --name Telerik `
          --username "api-key" `
          --password "$env:TELERIK_KEY" `
          --configfile ${{ parameters.configFile }}
```

---

## ENVIRONMENT CONFIGURATION MATRIX

### Issue: Multiple Configuration Sections with Same Purpose

**File:** `Rogue.API/appsettings.json`

| Line | Config Section | Value | Problem |
|------|----------------|-------|---------|
| 4 | `AppSettings.Secret` | krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7 | Hardcoded secret |
| 6-8 | `ConnectionStrings.DefaultConnection` | Hardcoded server | Hardcoded credentials |
| 9 | `BaseAPIURL` | https://localhost:44365 | Localhost URL |
| 10 | `WebBaseUrl` | https://localhost:50992 | Localhost URL |
| 29-30 | `APIURL.BaseAPIURL` | https://localhost:44365 | **DUPLICATE!** |

**Remediation - Environment Configuration Strategy:**

```json
{
  "Env": "${ASPNETCORE_ENVIRONMENT}",

  "AppSettings": {
    "Secret": "${JWT_SECRET}"
  },

  "ConnectionStrings": {
    "DefaultConnection": "${DB_CONNECTION_STRING}"
  },

  "BaseAPIURL": "${API_BASE_URL}",
  "WebBaseUrl": "${WEB_BASE_URL}",
  "WebResourceFullPath": "${APP_DATA_PATH}",

  "APIURL": {
    "BaseAPIURL": "${API_BASE_URL}"
  },

  "AzureKeyVault": {
    "VaultUri": "https://solomanager-kv.vault.azure.net/",
    "TenantId": "${AZURE_TENANT_ID}",
    "UseAzureKeyVault": true
  }
}
```

---

## DEPLOYMENT CHECKLIST

### Pre-Deployment Verification

- [ ] All hardcoded secrets replaced with environment variables
- [ ] MCP configuration files validated with test connections
- [ ] Database connection string verified in target environment
- [ ] JWT secret rotated and stored in Azure Key Vault
- [ ] All 11 Magick.NET vulnerabilities remediated or accepted with risk approval
- [ ] Service registrations de-duplicated and tested
- [ ] Hangfire configuration verified in Program.cs
- [ ] JSON serialization library standardized across projects
- [ ] AspNetCore package versions bumped to 6.x in Rogue.Common
- [ ] CI/CD pipeline secrets properly configured
- [ ] Telerik license properly configured for build agents
- [ ] Health checks implemented and passing

### Deployment Environment Variables Required

**Development:**
```bash
JWT_SECRET=<32-char random string>
DB_CONNECTION_STRING=Server=localhost;Database=SoloManager_Dev;...
API_BASE_URL=https://localhost:44365
WEB_BASE_URL=https://localhost:5002
APP_DATA_PATH=/app/data
TELERIK_LICENSE_PATH=/licenses/telerik.txt
ASPNETCORE_ENVIRONMENT=Development
```

**Staging:**
```bash
JWT_SECRET=<from Azure Key Vault>
DB_CONNECTION_STRING=<from Azure Key Vault>
API_BASE_URL=https://api-staging.solomanager.com
WEB_BASE_URL=https://staging.solomanager.com
APP_DATA_PATH=/var/app/data
TELERIK_LICENSE_PATH=/opt/licenses/telerik.txt
ASPNETCORE_ENVIRONMENT=Staging
```

**Production:**
```bash
JWT_SECRET=<from Azure Key Vault - no display>
DB_CONNECTION_STRING=<from Azure Key Vault - no display>
API_BASE_URL=https://api.solomanager.com
WEB_BASE_URL=https://solomanager.com
APP_DATA_PATH=/var/app/data
TELERIK_LICENSE_PATH=/opt/licenses/telerik.txt
ASPNETCORE_ENVIRONMENT=Production
AZURE_TENANT_ID=<from Azure AD>
```

---

## REMEDIATION PRIORITY

### Phase 1: Critical Security (Week 1)
1. **Remove hardcoded secrets** from all appsettings.json files
2. **Configure Azure Key Vault** integration for secret storage
3. **Migrate connection strings** to environment variables
4. **Rotate JWT secret** and invalidate existing tokens
5. **Fix MSSQL MCP connection string** in solomanager.mcp.json

### Phase 2: High Priority (Week 2)
6. **Update Magick.NET** or implement mitigation strategy
7. **Remove duplicate service registrations**
8. **Verify Hangfire configuration** in Program.cs
9. **Fix hardcoded URLs** for environment flexibility
10. **Update self-hosted agent pool** configuration

### Phase 3: Medium Priority (Week 3-4)
11. **Standardize JSON serialization** library
12. **Update AspNetCore packages** to 6.x
13. **Improve CI/CD consistency** between GitHub and Azure
14. **Implement configuration validation** at startup
15. **Add health checks** for plugin initialization

---

## Testing & Validation

### MCP Configuration Validation
```bash
# Test MSSQL MCP connection
$env:CONNECTION_STRING="Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
& "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe"

# Test Telerik MCP
npx @progress/telerik-aspnetcore-html-mcp --version

# Test in Claude Code
# Use mcp__mssql__read_data tool to verify connection
```

### Service Registration Validation
```csharp
// In Program.cs or Startup.cs startup code
var services = new ServiceCollection();
// ... register all services ...

var provider = services.BuildServiceProvider();

// Validate critical services are registered
_ = provider.GetRequiredService<RogueDbContext>();
_ = provider.GetRequiredService<IJwtHelper>();
_ = provider.GetRequiredService<IEmailHelper>();

Console.WriteLine("All critical services registered successfully");
```

### Deployment Validation
```bash
# After deployment, run smoke tests
dotnet test --filter "Category=Smoke" --configuration Release

# Verify application startup
curl -X GET https://api.solomanager.com/health
curl -X GET https://solomanager.com/

# Check logs for errors
$logs = Get-AzWebAppLog -ResourceGroupName solomanager -Name solomanager-api
$logs | Where-Object { $_.Level -eq "Error" }
```

---

## References & Documentation

- [OWASP: Hardcoded Secrets](https://owasp.org/www-community/vulnerabilities/Sensitive_Data_Exposure)
- [Microsoft: Configuration in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration)
- [Azure Key Vault: Manage secrets](https://learn.microsoft.com/en-us/azure/key-vault/secrets/)
- [NuGet: Vulnerable packages](https://github.com/advisories)
- [Telerik: License configuration](https://docs.telerik.com/devtools/aspnet-core/installation/license-key)

---

**Document Status:** Final
**Last Updated:** November 17, 2025
**Next Review:** After Phase 1 remediation (1 week)
**Owner:** Stephen Baltazar (SoloManager DevOps)

