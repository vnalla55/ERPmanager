# SoloManager Plugin Configuration - Remediation Scripts

**Purpose:** Automated remediation for critical and high-severity deployment configuration issues
**Last Updated:** November 17, 2025

---

## Phase 1: Critical Security Remediation

### 1.1 Generate New JWT Secret

```powershell
# Windows PowerShell
$randomBytes = New-Object byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::new().GetBytes($randomBytes)
$jwtSecret = [Convert]::ToBase64String($randomBytes)
Write-Host "New JWT Secret (256-bit):"
Write-Host $jwtSecret

# Store in Azure Key Vault
az keyvault secret set `
  --vault-name "solomanager-kv" `
  --name "jwt-secret" `
  --value $jwtSecret
```

```bash
# Linux/macOS
openssl rand -base64 32

# Store in Azure Key Vault
az keyvault secret set \
  --vault-name "solomanager-kv" \
  --name "jwt-secret" \
  --value "$(openssl rand -base64 32)"
```

---

### 1.2 Create Azure Key Vault Secrets

```powershell
# Configure all secrets in Azure Key Vault
$secrets = @{
    "jwt-secret" = "$(openssl rand -base64 32)"
    "db-connection-string" = "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=<PASSWORD>;MultipleActiveResultSets=True;TrustServerCertificate=True;"
    "api-base-url-dev" = "https://localhost:44365"
    "api-base-url-staging" = "https://api-staging.solomanager.com"
    "api-base-url-prod" = "https://api.solomanager.com"
    "web-base-url-dev" = "https://localhost:5002"
    "web-base-url-staging" = "https://staging.solomanager.com"
    "web-base-url-prod" = "https://solomanager.com"
    "telerik-license-key" = "<TELERIK_LICENSE_KEY>"
    "telerik-license-email" = "<TELERIK_LICENSE_EMAIL>"
}

foreach ($secret in $secrets.GetEnumerator()) {
    Write-Host "Setting secret: $($secret.Key)"
    az keyvault secret set `
      --vault-name "solomanager-kv" `
      --name $secret.Key `
      --value $secret.Value
}
```

---

### 1.3 Create Environment-Specific appsettings Files

**File: `Rogue.API/appsettings.Development.json`**
```json
{
  "AllowedHosts": "*",
  "AppSettings": {
    "Secret": "${JWT_SECRET}"
  },
  "ConnectionStrings": {
    "DefaultConnection": "${DB_CONNECTION_STRING}"
  },
  "BaseAPIURL": "${API_BASE_URL}",
  "WebBaseUrl": "${WEB_BASE_URL}",
  "WebResourceFullPath": "${APP_DATA_PATH}",
  "TokenExpirationTimeout": 60,
  "Env": "LOCAL",
  "EmailService": "SMTP",
  "Logging": {
    "PathFormat": "Logs/{Date}.txt",
    "OutputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}",
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Warning"
    }
  },
  "AzureKeyVault": {
    "VaultUri": "https://solomanager-kv.vault.azure.net/",
    "TenantId": "${AZURE_TENANT_ID}",
    "UseAzureKeyVault": false
  }
}
```

**File: `Rogue.API/appsettings.Production.json`**
```json
{
  "AllowedHosts": "api.solomanager.com",
  "AppSettings": {
    "Secret": "${JWT_SECRET}"
  },
  "ConnectionStrings": {
    "DefaultConnection": "${DB_CONNECTION_STRING}"
  },
  "BaseAPIURL": "${API_BASE_URL}",
  "WebBaseUrl": "${WEB_BASE_URL}",
  "WebResourceFullPath": "${APP_DATA_PATH}",
  "TokenExpirationTimeout": 60,
  "Env": "PROD",
  "EmailService": "SMTP",
  "Logging": {
    "PathFormat": "/var/log/solomanager/{Date}.txt",
    "OutputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}",
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "AzureKeyVault": {
    "VaultUri": "https://solomanager-kv.vault.azure.net/",
    "TenantId": "${AZURE_TENANT_ID}",
    "UseAzureKeyVault": true
  }
}
```

---

### 1.4 Update Program.cs to Load Azure Key Vault

**File: `Rogue.API/Program.cs` (Add to ConfigureAppConfiguration)**

```csharp
var builder = WebApplication.CreateBuilder(args);

// Load base configuration
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

// Load Azure Key Vault if configured
if (config["AzureKeyVault:UseAzureKeyVault"] == "true")
{
    var vaultUri = config["AzureKeyVault:VaultUri"];
    var tenantId = config["AzureKeyVault:TenantId"];

    if (!string.IsNullOrEmpty(vaultUri))
    {
        var credential = new DefaultAzureCredential(
            new DefaultAzureCredentialOptions
            {
                TenantId = tenantId,
                ExcludeEnvironmentCredential = false,
                ExcludeVisualStudioCodeCredential = builder.Environment.IsProduction(),
                ExcludeCLICredential = builder.Environment.IsProduction(),
                ExcludeVisualStudioCredential = builder.Environment.IsProduction()
            }
        );

        var client = new SecretClient(new Uri(vaultUri), credential);

        builder.Configuration.AddAzureKeyVault(
            client,
            new KeyVaultSecretManager()
        );

        Console.WriteLine($"✓ Azure Key Vault configured: {vaultUri}");
    }
}

var app = builder.Build();
```

---

## Phase 2: High Priority Remediation

### 2.1 Fix MSSQL MCP Configuration

**File: `solomanager.mcp.json`**

```json
{
  "servers": {
    "MSSQL MCP": {
      "command": "dotnet",
      "args": ["${MSSQL_MCP_DLL_PATH}", "--stdio"],
      "type": "stdio",
      "env": {
        "CONNECTION_STRING": "${DB_CONNECTION_STRING}",
        "MSSQL_SERVER": "4.151.208.93,1433",
        "MSSQL_DATABASE": "SoloManager_Dev",
        "MSSQL_USER": "${DB_USER}",
        "MSSQL_PASSWORD": "${DB_PASSWORD}"
      },
      "timeout": 30000,
      "logErrors": true,
      "aliveCheck": {
        "enabled": true,
        "interval": 5000
      }
    }
  }
}
```

---

### 2.2 Update Telerik MCP Configuration

**File: `.mcp.json`**

```json
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
      "env": {
        "TELERIK_LICENSE_KEY": "${TELERIK_LICENSE_KEY}",
        "TELERIK_LICENSE_EMAIL": "${TELERIK_LICENSE_EMAIL}",
        "TELERIK_LICENSE_PATH": "${TELERIK_LICENSE_PATH}"
      },
      "timeout": 30000,
      "logErrors": true,
      "aliveCheck": {
        "enabled": true,
        "interval": 5000
      }
    },
    "telerik-aspnetcoretag-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-tag-mcp"],
      "env": {
        "TELERIK_LICENSE_KEY": "${TELERIK_LICENSE_KEY}",
        "TELERIK_LICENSE_EMAIL": "${TELERIK_LICENSE_EMAIL}",
        "TELERIK_LICENSE_PATH": "${TELERIK_LICENSE_PATH}"
      },
      "timeout": 30000,
      "logErrors": true,
      "aliveCheck": {
        "enabled": true,
        "interval": 5000
      }
    }
  }
}
```

---

### 2.3 Fix Startup.cs Duplicate Service Registration

**File: `Rogue.API/Startup.cs` (ConfigureServices method)**

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddControllers();

    // ✓ Configure ONCE - Remove duplicate on second registration
    services.Configure<AppSettingsModel>(Configuration.GetSection("APIURL"));

    services.AddDbContext<RogueDbContext>(options =>
             options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

    // ... rest of service registrations ...
}
```

---

### 2.4 Update Magick.NET Package

**PowerShell Script:**
```powershell
# Check for updates
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"

# Update Magick.NET in Rogue.API
cd Rogue.API
dotnet package update Magick.NET-Q16-AnyCPU

# Update Magick.NET in Rogue.Web
cd ../Rogue.Web
dotnet package update Magick.NET-Q16-AnyCPU

# If no safe version, implement alternative image processing
# See next section: Image Processing Alternatives
```

**Alternative: If no safe version available**

File: `.devops/ImageProcessingAlternative.md`

```csharp
// Replace Magick.NET with SkiaSharp for image processing
// Already installed as dependency, expand its usage

using SkiaSharp;

public class ImageProcessor
{
    public static void ResizeImage(string inputPath, string outputPath, int width, int height)
    {
        using var stream = File.OpenRead(inputPath);
        using var bitmap = SKBitmap.Decode(stream);
        using var resized = bitmap.Resize(new SKImageInfo(width, height));
        using var image = SKImage.FromBitmap(resized);
        using var outputStream = File.OpenWrite(outputPath);
        image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(outputStream);
    }
}
```

---

### 2.5 Verify Hangfire Configuration

**File: `Rogue.API/Program.cs` (Verify these lines exist)**

```csharp
// Check that these Hangfire configurations exist:

// 1. In Program.cs, after services section:
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

// 2. Add Hangfire server and dashboard:
builder.Services.AddHangfireServer();

// 3. In app configuration, after middleware setup:
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
    {
        Users = new[]
        {
            new BasicAuthAuthorizationUser
            {
                Login = builder.Configuration["Hangfire:AdminLogin"],
                PasswordClear = builder.Configuration["Hangfire:AdminPassword"]
            }
        }
    })},
    IsReadOnlyFunc = (DashboardContext context) => false
});
```

---

## Phase 3: Medium Priority Remediation

### 3.1 Standardize JSON Serialization

**File: `Rogue.API/Startup.cs`**

```csharp
// Option: Use System.Text.Json consistently
public void ConfigureServices(IServiceCollection services)
{
    // Remove any Newtonsoft.Json references

    services.AddControllers()
        .ConfigureApiBehaviorOptions(options => { })
        .AddJsonOptions(options =>
        {
            // Preserve property names (PascalCase)
            options.JsonSerializerOptions.PropertyNamingPolicy = null;

            // Handle null values
            options.JsonSerializerOptions.DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;

            // Support enums as strings
            options.JsonSerializerOptions.Converters.Add(
                new System.Text.Json.Serialization.JsonStringEnumConverter());
        });
}
```

**File: `Rogue.Web/Startup.cs`**

```csharp
// Align with API serialization
services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// Remove Newtonsoft.Json AddNewtonsoftJson() call
```

---

### 3.2 Update AspNetCore Package Versions

**File: `Rogue.Common/Rogue.Common.csproj`**

```xml
<ItemGroup>
  <!-- Update to match .NET 6.0 -->
  <PackageReference Include="Microsoft.AspNetCore.Http.Features" Version="6.0.0" />
  <PackageReference Include="Microsoft.AspNetCore.Mvc.ViewFeatures" Version="6.0.0" />
  <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="6.0.0" />
</ItemGroup>
```

**Execute:**
```bash
cd Rogue.Common
dotnet package update
```

---

### 3.3 Create Configuration Validation at Startup

**File: `Rogue.API/Helpers/ConfigurationValidator.cs`**

```csharp
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace Rogue.API.Helpers
{
    public class ConfigurationValidator
    {
        public static void ValidateConfiguration(IConfiguration configuration)
        {
            var errors = new List<string>();

            // Validate critical settings
            var jwtSecret = configuration["AppSettings:Secret"];
            if (string.IsNullOrWhiteSpace(jwtSecret))
                errors.Add("Missing AppSettings:Secret (must be set via environment variable)");
            else if (jwtSecret.Length < 32)
                errors.Add($"JWT Secret too short ({jwtSecret.Length * 8} bits, must be 256+ bits)");

            var connString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connString))
                errors.Add("Missing DefaultConnection string");
            else if (connString.Contains("localhost"))
                errors.Add("Connection string contains localhost (check environment configuration)");

            var apiUrl = configuration["BaseAPIURL"];
            if (string.IsNullOrWhiteSpace(apiUrl))
                errors.Add("Missing BaseAPIURL");
            else if (apiUrl.Contains("localhost") &&
                     !new[] { "LOCAL", "Development" }.Contains(configuration["Env"]))
                errors.Add($"BaseAPIURL contains localhost in {configuration["Env"]} environment");

            // Validate Azure Key Vault if enabled
            if (configuration["AzureKeyVault:UseAzureKeyVault"] == "true")
            {
                var vaultUri = configuration["AzureKeyVault:VaultUri"];
                if (string.IsNullOrWhiteSpace(vaultUri))
                    errors.Add("Azure Key Vault enabled but VaultUri not configured");
            }

            if (errors.Count > 0)
            {
                var message = "CONFIGURATION VALIDATION FAILED:\n" +
                    string.Join("\n", errors.Select(e => $"  ✗ {e}"));
                throw new InvalidOperationException(message);
            }

            Console.WriteLine("✓ Configuration validation passed");
        }
    }
}
```

**File: `Rogue.API/Program.cs` (Call validator)**

```csharp
// After building configuration
var app = builder.Build();

// Validate configuration before starting
try
{
    ConfigurationValidator.ValidateConfiguration(builder.Configuration);
}
catch (InvalidOperationException ex)
{
    Console.Error.WriteLine(ex.Message);
    Environment.Exit(1);
}
```

---

## CI/CD Pipeline Remediation

### 4.1 Update Azure Pipelines to Use Cloud Agents

**File: `azure-pipelines-build.yml`**

```yaml
trigger:
  branches:
    include:
      - master
      - main
      - develop
      - feature/*

pr:
  branches:
    include:
      - master
      - main
      - develop

pool:
  vmImage: 'windows-latest'
  demands:
    - msbuild
    - visualstudio
    - DotNetCore

variables:
  buildConfiguration: 'Release'
  DOTNET_SKIP_FIRST_TIME_EXPERIENCE: 1
  DOTNET_NOLOGO: 1

steps:
- checkout: self
  displayName: 'Checkout code'

- task: UseDotNet@2
  displayName: 'Install .NET 6 SDK'
  inputs:
    version: '6.0.x'
    includePreviewVersions: false

- task: PowerShell@2
  displayName: 'Configure Telerik NuGet feed'
  env:
    TELERIK_KEY: $(TELERIK_NUGET_KEY)
  inputs:
    targetType: 'inline'
    script: |
      if ([string]::IsNullOrEmpty($env:TELERIK_KEY)) {
        Write-Error "TELERIK_NUGET_KEY is not set in pipeline variables!"
        exit 1
      }

      dotnet nuget add source "https://nuget.telerik.com/v3/index.json" `
        --name Telerik `
        --username "api-key" `
        --password "$env:TELERIK_KEY" `
        --store-password-in-clear-text `
        --configfile nuget.config

      Write-Host "✓ Telerik NuGet feed configured"

- task: DotNetCoreCLI@2
  displayName: 'Restore NuGet packages'
  inputs:
    command: 'restore'
    projects: '**/*.sln'
    feedsToUse: 'config'
    nugetConfigPath: 'nuget.config'

- task: DotNetCoreCLI@2
  displayName: 'Build solution (Release)'
  inputs:
    command: 'build'
    projects: '**/*.sln'
    arguments: '--configuration $(buildConfiguration) --no-restore'

- task: DotNetCoreCLI@2
  displayName: 'Run tests'
  inputs:
    command: 'test'
    projects: '**/*Tests.csproj'
    arguments: '--configuration $(buildConfiguration) --no-build --logger "trx;LogFileName=test-results.trx"'
    publishTestResults: true

- task: PublishBuildArtifacts@1
  displayName: 'Publish build artifacts'
  inputs:
    pathToPublish: '$(Build.ArtifactStagingDirectory)'
    artifactName: 'drop'
```

---

### 4.2 Create Shared Telerik Configuration Template

**File: `.devops/templates/configure-telerik.yml`**

```yaml
parameters:
  - name: configFile
    type: string
    default: 'nuget.config'

steps:
  - task: PowerShell@2
    displayName: 'Configure Telerik NuGet feed'
    env:
      TELERIK_KEY: $(TELERIK_NUGET_KEY)
    inputs:
      targetType: 'inline'
      script: |
        $configFile = '${{ parameters.configFile }}'

        if ([string]::IsNullOrEmpty($env:TELERIK_KEY)) {
          Write-Error "TELERIK_NUGET_KEY environment variable is not set!"
          exit 1
        }

        Write-Host "Configuring Telerik NuGet feed in $configFile..."

        # Remove existing sources
        dotnet nuget remove source Telerik --configfile $configFile 2>$null | Out-Null
        dotnet nuget remove source telerik --configfile $configFile 2>$null | Out-Null

        # Add Telerik source
        dotnet nuget add source "https://nuget.telerik.com/v3/index.json" `
          --name Telerik `
          --configfile $configFile

        # Set credentials
        dotnet nuget update source Telerik `
          --username "api-key" `
          --password "$env:TELERIK_KEY" `
          --store-password-in-clear-text `
          --configfile $configFile

        Write-Host "✓ Telerik NuGet feed configured successfully"
        dotnet nuget list source --configfile $configFile
```

**Usage in pipeline:**

```yaml
jobs:
  - job: Build
    steps:
      - template: .devops/templates/configure-telerik.yml
        parameters:
          configFile: 'nuget.config'

      - task: DotNetCoreCLI@2
        displayName: 'Restore packages'
        inputs:
          command: 'restore'
          projects: '**/*.sln'
```

---

## Validation & Testing

### 5.1 Configuration Validation Script

**File: `.devops/scripts/validate-config.ps1`**

```powershell
param(
    [string]$Environment = "Development",
    [string]$ConfigPath = "Rogue.API"
)

Write-Host "Validating configuration for $Environment environment..."

$errors = @()

# Check required files
$requiredFiles = @(
    "Rogue.API/appsettings.json",
    "Rogue.API/appsettings.$Environment.json",
    "nuget.config",
    ".mcp.json",
    "solomanager.mcp.json"
)

foreach ($file in $requiredFiles) {
    if (-not (Test-Path $file)) {
        $errors += "Missing required file: $file"
    }
}

# Validate appsettings.json structure
try {
    $config = Get-Content "Rogue.API/appsettings.json" | ConvertFrom-Json

    if ([string]::IsNullOrEmpty($config.AppSettings.Secret)) {
        $errors += "AppSettings.Secret is empty or missing"
    }

    if ([string]::IsNullOrEmpty($config.ConnectionStrings.DefaultConnection)) {
        $errors += "ConnectionStrings.DefaultConnection is empty or missing"
    }
}
catch {
    $errors += "Failed to parse appsettings.json: $_"
}

# Validate .mcp.json
try {
    $mcp = Get-Content ".mcp.json" | ConvertFrom-Json
    if ($null -eq $mcp.mcpServers) {
        $errors += ".mcp.json missing mcpServers section"
    }
}
catch {
    $errors += "Failed to parse .mcp.json: $_"
}

# Report results
if ($errors.Count -gt 0) {
    Write-Host "❌ Configuration validation FAILED with $($errors.Count) error(s):" -ForegroundColor Red
    $errors | ForEach-Object { Write-Host "  ✗ $_" -ForegroundColor Red }
    exit 1
}
else {
    Write-Host "✓ Configuration validation PASSED" -ForegroundColor Green
    exit 0
}
```

---

### 5.2 MCP Connection Test

**File: `.devops/scripts/test-mcp-connections.ps1`**

```powershell
Write-Host "Testing MCP server connections..."

# Test MSSQL MCP
Write-Host "`nTesting MSSQL MCP connection..."
if ([string]::IsNullOrEmpty($env:CONNECTION_STRING)) {
    Write-Error "CONNECTION_STRING environment variable not set"
}
else {
    try {
        $connectionTest = Test-Connection -ComputerName "4.151.208.93" -Count 1 -Quiet
        if ($connectionTest) {
            Write-Host "✓ MSSQL server is reachable" -ForegroundColor Green
        }
        else {
            Write-Host "✗ Cannot reach MSSQL server" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "✗ Error testing MSSQL connection: $_" -ForegroundColor Red
    }
}

# Test Telerik NuGet feed
Write-Host "`nTesting Telerik NuGet feed..."
try {
    $nugetTest = Invoke-WebRequest -Uri "https://nuget.telerik.com/v3/index.json" `
        -Method Head -TimeoutSec 10 -UseBasicParsing

    if ($nugetTest.StatusCode -eq 200) {
        Write-Host "✓ Telerik NuGet feed is accessible" -ForegroundColor Green
    }
}
catch {
    Write-Host "✗ Cannot access Telerik NuGet feed: $_" -ForegroundColor Red
}

Write-Host "`nMCP connection testing complete."
```

---

## Deployment Checklist

### Pre-Deployment Steps

```bash
# 1. Validate configuration
./.devops/scripts/validate-config.ps1 -Environment Production

# 2. Test MCP connections
./.devops/scripts/test-mcp-connections.ps1

# 3. Run unit tests
dotnet test --configuration Release --filter "Category!=Integration"

# 4. Run integration tests
dotnet test --configuration Release --filter "Category=Integration"

# 5. Security scan
dotnet list package --vulnerable

# 6. Build release
dotnet build --configuration Release

# 7. Verify no hardcoded secrets
grep -r "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7" .  # JWT secret
grep -r "1careStar" .                            # DB password
grep -r "localhost:44365" .                      # Hardcoded URL
```

---

**End of Remediation Scripts**

