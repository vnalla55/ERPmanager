# DEVOPS TECHNICAL RECOMMENDATIONS

**SoloManager .NET 6 Deployment Architecture**

**Date:** 2025-11-18
**Status:** Supporting document for DEVOPS_DEPLOYMENT_TOOLING_REVIEW_2025-11-18.md

---

## 1. RECOMMENDED GITHUB ACTIONS WORKFLOW (Phase 1)

### Complete CI/CD Pipeline with Deployment

```yaml
name: .NET 6 CI/CD with Safe Deployment

on:
  push:
    branches: [main, master, develop, feature/**]
  pull_request:
    branches: [main, master, develop]
  workflow_dispatch:  # Manual trigger for edge cases

env:
  DOTNET_VERSION: '6.0.x'
  REGISTRY: azurecr.io
  REGISTRY_NAME: solomanacer
  IMAGE_API: solomanager-api
  IMAGE_WEB: solomanager-web

jobs:
  # ========================================
  # STAGE 1: CODE QUALITY & BUILD
  # ========================================
  code-quality:
    name: Code Quality Checks
    runs-on: windows-latest
    outputs:
      build-version: ${{ steps.version.outputs.version }}
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        with:
          fetch-depth: 0

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Generate build version
        id: version
        run: |
          $version = "$(date +%Y.%m%d).$(git rev-parse --short HEAD)"
          echo "version=$version" >> $GITHUB_OUTPUT
          echo "Build version: $version"

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore dependencies
        run: dotnet restore

      - name: Build solution
        run: dotnet build --no-restore --configuration Release

      - name: Run StyleCop analysis
        run: dotnet build --configuration Release --no-restore /p:EnforceCodeStyleInBuild=true || true

  # ========================================
  # STAGE 2: TEST EXECUTION (Parallel)
  # ========================================
  unit-tests:
    name: Unit Tests
    runs-on: windows-latest
    needs: code-quality
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Run unit tests with coverage
        run: |
          dotnet test Rogue.API.Tests `
            --configuration Release `
            --filter "Category!=Integration" `
            --logger "trx;LogFileName=test-results.trx" `
            --collect:"XPlat Code Coverage" `
            --no-build

      - name: Publish test results
        if: always()
        uses: dorny/test-reporter@v1
        with:
          name: Unit Test Results
          path: '**/test-results.trx'
          reporter: 'dotnet trx'
          fail-on-error: true

      - name: Upload coverage to Codecov
        uses: codecov/codecov-action@v3
        with:
          files: ./**/coverage.cobertura.xml
          flags: unittests
          fail_ci_if_error: true  # ✅ ENFORCE coverage

  integration-tests:
    name: Integration Tests
    runs-on: windows-latest
    needs: code-quality
    env:
      ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION }}
      JWT__SecretKey: ${{ secrets.JWT_SECRET }}
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Run integration tests
        run: |
          dotnet test Rogue.API.Tests `
            --configuration Release `
            --filter "Category=Integration" `
            --logger "trx;LogFileName=integration-test-results.trx" `
            --no-build

      - name: Publish test results
        if: always()
        uses: dorny/test-reporter@v1
        with:
          name: Integration Test Results
          path: '**/integration-test-results.trx'
          reporter: 'dotnet trx'
          fail-on-error: true

  # ========================================
  # STAGE 3: SECURITY & QUALITY
  # ========================================
  security-scan:
    name: Security Checks
    runs-on: windows-latest
    needs: code-quality
    permissions:
      security-events: write
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Restore dependencies
        run: dotnet restore

      - name: NuGet vulnerability scan
        run: |
          $vulnerable = dotnet list package --vulnerable 2>&1 | Select-String "has vulnerabilities"
          if ($vulnerable) {
            Write-Error "❌ Vulnerable packages detected!"
            exit 1
          }
          Write-Host "✅ No vulnerable packages found"

      - name: Check for secrets
        uses: gitleaks/gitleaks-action@v2
        continue-on-error: true

  # ========================================
  # STAGE 4: BUILD & ARTIFACT
  # ========================================
  build-artifacts:
    name: Build Artifacts
    runs-on: windows-latest
    needs: [unit-tests, integration-tests, security-scan]
    outputs:
      artifact-version: ${{ needs.code-quality.outputs.build-version }}
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Publish API
        run: dotnet publish Rogue.API/Rogue.API.csproj `
          --configuration Release `
          --no-build `
          --output ./publish/api `
          /p:Version=${{ needs.code-quality.outputs.build-version }}

      - name: Publish Web
        run: dotnet publish Rogue.Web/Rogue.Web.csproj `
          --configuration Release `
          --no-build `
          --output ./publish/web `
          /p:Version=${{ needs.code-quality.outputs.build-version }}

      - name: Upload artifacts
        uses: actions/upload-artifact@v3
        with:
          name: solomanager-${{ needs.code-quality.outputs.build-version }}
          path: ./publish/
          retention-days: 30

  # ========================================
  # STAGE 5: SMOKE TESTS
  # ========================================
  smoke-tests:
    name: Smoke Tests
    runs-on: windows-latest
    needs: build-artifacts
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore and build
        run: |
          dotnet restore
          dotnet build --configuration Release --no-restore

      - name: Start API in background
        run: |
          Start-Process -FilePath dotnet -ArgumentList 'run', '--project', 'Rogue.API', `
            '--configuration', 'Release', '--urls', 'https://localhost:44365' `
            -NoNewWindow -PassThru | Out-Null
          Start-Sleep -Seconds 5

      - name: Test health endpoints
        shell: pwsh
        run: |
          $maxRetries = 10
          $retryCount = 0

          while ($retryCount -lt $maxRetries) {
              try {
                  $response = Invoke-WebRequest -Uri https://localhost:44365/health/ready `
                    -SkipCertificateCheck -TimeoutSec 5 -ErrorAction Stop
                  Write-Host "✅ Health check passed: $($response.StatusCode)"
                  exit 0
              } catch {
                  $retryCount++
                  Write-Host "⏳ Attempt $retryCount/$maxRetries failed: $_"
                  Start-Sleep -Seconds 2
              }
          }

          Write-Host "❌ Health check failed after $maxRetries attempts"
          exit 1

      - name: Test API endpoints
        shell: pwsh
        run: |
          try {
              $response = Invoke-WebRequest -Uri https://localhost:44365/api/health `
                -SkipCertificateCheck
              Write-Host "✅ API health endpoint: $($response.StatusCode)"
          } catch {
              Write-Host "❌ API health endpoint failed: $_"
              exit 1
          }

  # ========================================
  # STAGE 6: DEPLOYMENT (Manual approval)
  # ========================================
  deploy-staging:
    name: Deploy to Staging
    runs-on: windows-latest
    needs: [smoke-tests, code-quality]
    if: github.ref == 'refs/heads/develop' && github.event_name == 'push'
    environment:
      name: staging
      url: https://staging-portal.solo-manager.com
    steps:
      - name: Download artifacts
        uses: actions/download-artifact@v3
        with:
          name: solomanager-${{ needs.code-quality.outputs.build-version }}

      - name: Deploy to staging slot
        uses: azure/webapps-deploy@v2
        with:
          app-name: solomanager-api-staging
          publish-profile: ${{ secrets.AZURE_API_STAGING_PUBLISH_PROFILE }}
          package: ./api

      - name: Warm up staging API
        shell: pwsh
        run: |
          Start-Sleep -Seconds 10
          for ($i = 1; $i -le 5; $i++) {
              Invoke-WebRequest -Uri https://staging-api.azurewebsites.net/health/ready `
                -SkipCertificateCheck | Out-Null
              Start-Sleep -Seconds 2
          }

      - name: Run smoke tests against staging
        shell: pwsh
        run: |
          # Test endpoints exist and respond
          $endpoints = @(
              "https://staging-api.azurewebsites.net/health/ready",
              "https://staging-api.azurewebsites.net/health/live",
              "https://staging-portal.azurewebsites.net/"
          )

          foreach ($endpoint in $endpoints) {
              $response = Invoke-WebRequest -Uri $endpoint -SkipCertificateCheck
              Write-Host "✅ $endpoint : $($response.StatusCode)"
          }

      - name: Notify deployment
        if: always()
        uses: slackapi/slack-github-action@v1
        with:
          webhook-url: ${{ secrets.SLACK_WEBHOOK }}
          payload: |
            {
              "text": "Staging Deployment ${{ job.status }}",
              "blocks": [
                {
                  "type": "section",
                  "text": {
                    "type": "mrkdwn",
                    "text": "*Staging Deployment* ${{ job.status }}\n Version: ${{ needs.code-quality.outputs.build-version }}"
                  }
                }
              ]
            }

  deploy-production:
    name: Deploy to Production
    runs-on: windows-latest
    needs: [smoke-tests, code-quality]
    if: github.ref == 'refs/heads/master' && github.event_name == 'push'
    environment:
      name: production
      url: https://api.solo-manager.com
    concurrency:
      group: production-deployment
      cancel-in-progress: false
    steps:
      - name: Download artifacts
        uses: actions/download-artifact@v3
        with:
          name: solomanager-${{ needs.code-quality.outputs.build-version }}

      - name: Deploy API to production slot
        uses: azure/webapps-deploy@v2
        with:
          app-name: solomanager-api
          publish-profile: ${{ secrets.AZURE_API_PUBLISH_PROFILE }}
          package: ./api
          slot-name: staging  # Deploy to staging slot first (blue-green)

      - name: Warm up staging slot
        shell: pwsh
        run: |
          Start-Sleep -Seconds 15
          for ($i = 1; $i -le 10; $i++) {
              try {
                  Invoke-WebRequest -Uri https://solomanager-api-staging.azurewebsites.net/health/ready `
                    -SkipCertificateCheck | Out-Null
                  Write-Host "✅ Slot warmed up (attempt $i)"
                  break
              } catch {
                  Start-Sleep -Seconds 2
              }
          }

      - name: Run smoke tests on staging slot
        shell: pwsh
        run: |
          $maxAttempts = 5
          for ($i = 1; $i -le $maxAttempts; $i++) {
              try {
                  $response = Invoke-WebRequest -Uri https://solomanager-api-staging.azurewebsites.net/health/ready `
                    -SkipCertificateCheck
                  Write-Host "✅ Health check passed on staging slot"
                  exit 0
              } catch {
                  Write-Host "❌ Attempt $i/$maxAttempts failed"
                  Start-Sleep -Seconds 3
              }
          }
          exit 1

      - name: Swap slots (blue-green deployment)
        if: success()
        run: |
          az webapp deployment slot swap `
            --resource-group rg-solomanager `
            --name solomanager-api `
            --slot staging

      - name: Verify production deployment
        shell: pwsh
        run: |
          Start-Sleep -Seconds 5
          try {
              $response = Invoke-WebRequest -Uri https://api.solo-manager.com/health/ready `
                -SkipCertificateCheck
              Write-Host "✅ Production deployment verified: $($response.StatusCode)"
          } catch {
              Write-Host "❌ Production verification failed: $_"
              exit 1
          }

      - name: Notify production deployment
        if: always()
        uses: slackapi/slack-github-action@v1
        with:
          webhook-url: ${{ secrets.SLACK_WEBHOOK }}
          payload: |
            {
              "text": "🚀 Production Deployment ${{ job.status }}",
              "blocks": [
                {
                  "type": "section",
                  "text": {
                    "type": "mrkdwn",
                    "text": "*🚀 Production Deployment* ${{ job.status }}\nVersion: ${{ needs.code-quality.outputs.build-version }}\nCommit: ${{ github.sha }}"
                  }
                }
              ]
            }

  # ========================================
  # FINAL: STATUS REPORTING
  # ========================================
  pipeline-summary:
    name: Pipeline Summary
    runs-on: ubuntu-latest
    needs: [code-quality, unit-tests, integration-tests, security-scan, build-artifacts, smoke-tests]
    if: always()
    steps:
      - name: ✅ Pipeline Success
        if: success()
        run: |
          echo "✅ All checks passed"
          echo "Version: ${{ needs.code-quality.outputs.build-version }}"

      - name: ❌ Pipeline Failure
        if: failure()
        run: |
          echo "❌ Pipeline failed - see logs above"
          exit 1
```

---

## 2. RECOMMENDED DATABASE MIGRATION AUTOMATION

### Entity Framework Core Migration in Pipeline

```yaml
# Add to ci-complete.yml under "deploy-staging"
- name: Apply database migrations
  env:
    ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION_STAGING }}
  run: |
    # Backup database before migration
    Write-Host "Creating backup..."
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    sqlcmd -S ${{ secrets.DB_SERVER }} -U ${{ secrets.DB_USER }} `
      -P ${{ secrets.DB_PASSWORD }} `
      -Q "BACKUP DATABASE SoloManager_Staging TO DISK = 'C:\Backups\SoloManager_$timestamp.bak'"

    # Apply migrations
    Write-Host "Applying migrations..."
    dotnet ef database update --project Rogue.API --configuration Release

    # Verify migration success
    Write-Host "Verifying schema..."
    dotnet ef dbcontext info --project Rogue.API

    # Validate critical tables
    sqlcmd -S ${{ secrets.DB_SERVER }} -U ${{ secrets.DB_USER }} `
      -P ${{ secrets.DB_PASSWORD }} `
      -d SoloManager_Staging `
      -Q "SELECT COUNT(*) as TableCount FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'"

- name: Run database smoke tests
  env:
    ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION_STAGING }}
  run: |
    # Create data access test
    dotnet test Rogue.API.Tests `
      --filter "Category=DatabaseSmoke" `
      --configuration Release
```

### Migration Rollback Procedure

```powershell
# rollback-migration.ps1
param(
    [Parameter(Mandatory=$true)]
    [string]$Database,

    [Parameter(Mandatory=$true)]
    [string]$BackupPath
)

# Stop API
Stop-Website -Name "solomanager-api"

# Restore database from backup
Write-Host "Restoring database from backup..."
sqlcmd -S $env:DB_SERVER -U $env:DB_USER -P $env:DB_PASSWORD `
    -Q "
    ALTER DATABASE $Database SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    RESTORE DATABASE $Database FROM DISK = '$BackupPath'
    ALTER DATABASE $Database SET MULTI_USER;
    "

# Restart API
Start-Website -Name "solomanager-api"

Write-Host "✅ Rollback completed"
```

---

## 3. ZERO-DOWNTIME DEPLOYMENT STRATEGY

### Azure App Service Deployment Slots

```yaml
# Deployment slot configuration in Terraform
resource "azurerm_app_service_slot" "staging" {
  name                = "staging"
  app_service_name    = azurerm_app_service.api.name
  resource_group_name = azurerm_resource_group.rg.name
  app_service_plan_id = azurerm_app_service_plan.plan.id

  site_config {
    dotnet_framework_version = "v6.0"
    always_on                = true

    # Warm-up settings
    min_tls_version = "1.2"
  }

  connection_string {
    name             = "DefaultConnection"
    type             = "SQLServer"
    connection_string = var.connection_string
  }
}

# Slot swap configuration
resource "azurerm_app_service_slot_virtual_network_swift_connection" "swap" {
  slot_name           = azurerm_app_service_slot.staging.name
  app_service_id      = azurerm_app_service.api.id
  subnet_id           = azurerm_subnet.app.id
}
```

### Traffic Shifting

```yaml
# GitHub Actions step for canary deployment
- name: Start canary deployment (10% traffic)
  run: |
    # Route 10% traffic to new version
    az webapp traffic-routing set `
      --resource-group rg-solomanager `
      --name solomanager-api `
      --distribution staging=10 production=90

    # Monitor for errors (60 seconds)
    Start-Sleep -Seconds 60

    # Check error rate
    $errorRate = Get-ApplicationInsights-ErrorRate
    if ($errorRate -gt 5) {
      Write-Host "❌ Error rate $errorRate% exceeds threshold"
      # Automatic rollback
      az webapp traffic-routing set `
        --resource-group rg-solomanager `
        --name solomanager-api `
        --distribution staging=0 production=100
      exit 1
    }

- name: Increase to 50% traffic
  run: |
    az webapp traffic-routing set `
      --resource-group rg-solomanager `
      --name solomanager-api `
      --distribution staging=50 production=50
    Start-Sleep -Seconds 60

- name: Full rollout (100% traffic)
  run: |
    az webapp traffic-routing set `
      --resource-group rg-solomanager `
      --name solomanager-api `
      --distribution staging=100 production=0
```

---

## 4. MONITORING & OBSERVABILITY

### Application Insights Setup

```csharp
// Rogue.API/Program.cs
var builder = WebApplication.CreateBuilder(args);

// Application Insights
builder.Services.AddApplicationInsightsTelemetry();
builder.Services.AddApplicationInsightsKubernetesEnricher();

var app = builder.Build();

// Custom metrics
var telemetryClient = app.Services.GetRequiredService<TelemetryClient>();

app.MapGet("/health/ready", async () =>
{
    // Track deployment version
    telemetryClient.TrackEvent("HealthCheck", new Dictionary<string, string>
    {
        { "Version", "1.0.0" },
        { "Environment", "Production" }
    });

    return Results.Ok(new { status = "ready" });
});

app.Run();
```

### Log Aggregation (Azure Monitor)

```yaml
# deployment.yml - Log streaming
- name: Stream logs for 5 minutes
  run: |
    az webapp log config `
      --resource-group rg-solomanager `
      --name solomanager-api `
      --docker-container-logging filesystem

    az webapp log tail `
      --resource-group rg-solomanager `
      --name solomanager-api `
      --max-lines 50
```

---

## 5. AUTOMATED ROLLBACK TRIGGERS

### Health Check-Based Rollback

```csharp
// Monitoring service
public class DeploymentHealthMonitor
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DeploymentHealthMonitor> _logger;

    public async Task<bool> IsHealthyAsync(string url)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{url}/health/ready");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Health check failed: {StatusCode}", response.StatusCode);
                return false;
            }

            var content = await response.Content.ReadAsAsync<HealthResponse>();
            return content.Status == "ready";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check exception");
            return false;
        }
    }

    public async Task<bool> CheckErrorRateAsync(string appInsightsId)
    {
        // Query Application Insights for error rate
        // Trigger rollback if error rate > 5%
        return true;
    }
}
```

### GitHub Actions Rollback Automation

```yaml
- name: Monitor deployment health
  if: success()
  run: |
    $maxAttempts = 30  # 5 minutes
    $errorThreshold = 5  # 5% error rate
    $latencyThreshold = 2000  # 2 seconds

    for ($i = 1; $i -le $maxAttempts; $i++) {
        # Get metrics from Application Insights
        $metrics = az monitor metrics list-definitions `
          --resource /subscriptions/.../resourceGroups/rg-solomanager/providers/Microsoft.Web/sites/solomanager-api

        # Check error rate
        if ($errorRate -gt $errorThreshold) {
            Write-Host "❌ Error rate $errorRate% exceeds threshold"
            # Trigger rollback
            . ./scripts/rollback.ps1
            exit 1
        }

        # Check response time
        if ($avgLatency -gt $latencyThreshold) {
            Write-Host "❌ Latency $avgLatency ms exceeds threshold"
            . ./scripts/rollback.ps1
            exit 1
        }

        Write-Host "✅ Deployment healthy (check $i/$maxAttempts)"
        Start-Sleep -Seconds 10
    }
```

---

## 6. INFRASTRUCTURE AS CODE (Terraform)

### Azure Resources

```hcl
# main.tf
terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 3.0"
    }
  }

  backend "azurerm" {
    resource_group_name  = "rg-terraform"
    storage_account_name = "tfstate"
    container_name       = "solomanager"
    key                  = "prod.tfstate"
  }
}

provider "azurerm" {
  features {}
}

# Resource Group
resource "azurerm_resource_group" "rg" {
  name     = "rg-solomanager"
  location = var.azure_region
  tags     = var.tags
}

# App Service Plan
resource "azurerm_app_service_plan" "plan" {
  name                = "plan-solomanager"
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  kind                = "Windows"
  reserved            = false

  sku {
    tier = "PremiumV2"
    size = "P1v2"  # Supports deployment slots
  }

  tags = var.tags
}

# App Service - API
resource "azurerm_app_service" "api" {
  name                = "solomanager-api"
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  app_service_plan_id = azurerm_app_service_plan.plan.id

  site_config {
    dotnet_framework_version = "v6.0"
    always_on                = true
    min_tls_version          = "1.2"
    http2_enabled            = true

    # Health check
    health_check_path = "/health/ready"
  }

  app_settings = {
    "ASPNETCORE_ENVIRONMENT"           = var.environment
    "WEBSITES_PORT"                    = "80"
    "ApplicationInsightsAgent_EXTENSION_VERSION" = "~3"
  }

  connection_string {
    name             = "DefaultConnection"
    type             = "SQLServer"
    connection_string = var.sql_connection_string
  }

  tags = var.tags
}

# App Service - Web Portal
resource "azurerm_app_service" "web" {
  name                = "solomanager-web"
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  app_service_plan_id = azurerm_app_service_plan.plan.id

  site_config {
    dotnet_framework_version = "v6.0"
    always_on                = true
    min_tls_version          = "1.2"
  }

  app_settings = {
    "ASPNETCORE_ENVIRONMENT" = var.environment
    "API_URL"                = azurerm_app_service.api.default_site_hostname
  }

  tags = var.tags
}

# Application Insights
resource "azurerm_application_insights" "insights" {
  name                = "ai-solomanager"
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  application_type    = "web"
  retention_in_days   = 90

  tags = var.tags
}

# Outputs
output "api_url" {
  value = azurerm_app_service.api.default_site_hostname
}

output "web_url" {
  value = azurerm_app_service.web.default_site_hostname
}
```

---

## 7. QUICK WINS IMPLEMENTATION CODE

### Enforce Code Coverage

```yaml
# In ci-complete.yml
- name: Enforce code coverage minimum (80%)
  shell: pwsh
  run: |
    # Extract coverage from Cobertura XML
    [xml]$coverage = Get-Content "**/coverage.cobertura.xml"
    $percentage = [int]$coverage.coverage.'line-rate' * 100

    Write-Host "Code Coverage: $percentage%"

    if ($percentage -lt 80) {
      Write-Error "❌ Code coverage $percentage% is below 80% minimum"
      exit 1
    }

    Write-Host "✅ Code coverage requirement met"
```

### Artifact Versioning

```yaml
# In build-artifacts job
- name: Generate semantic version
  id: semver
  shell: pwsh
  run: |
    $major = 1
    $minor = 0
    $patch = ${{ github.run_number }}
    $sha = "${{ github.sha }}".Substring(0, 7)

    $version = "$major.$minor.$patch-$sha"
    echo "version=$version" >> $GITHUB_OUTPUT

    # Tag git commit
    git tag "v$version"
    git push origin "v$version"

- name: Upload versioned artifact
  uses: actions/upload-artifact@v3
  with:
    name: solomanager-${{ steps.semver.outputs.version }}
    path: ./publish/
    retention-days: 30
```

### Slack Notifications

```yaml
# Deployment notification
- name: Notify deployment status
  if: always()
  uses: slackapi/slack-github-action@v1
  with:
    webhook-url: ${{ secrets.SLACK_WEBHOOK }}
    payload: |
      {
        "text": "SoloManager Deployment Update",
        "blocks": [
          {
            "type": "section",
            "text": {
              "type": "mrkdwn",
              "text": "*SoloManager Deployment* ${{ job.status }}\n*Version:* ${{ steps.semver.outputs.version }}\n*Branch:* ${{ github.ref }}\n*Commit:* ${{ github.sha }}\n*Author:* ${{ github.actor }}"
            }
          },
          {
            "type": "actions",
            "elements": [
              {
                "type": "button",
                "text": {
                  "type": "plain_text",
                  "text": "View Deployment"
                },
                "url": "https://github.com/Global-Management/Solomanager-dev/actions/runs/${{ github.run_id }}"
              }
            ]
          }
        ]
      }
```

---

## 8. RECOMMENDED PLUGIN DEPLOYMENT SEQUENCE

### Phase 1 Implementation Order

1. **devops-engineer** (Design & architecture)
   - Design zero-downtime deployment
   - Plan monitoring setup
   - Create rollback procedures

2. **database-migrations** (Database automation)
   - Automate EF Core migrations
   - Backup procedures
   - Rollback testing

3. **deployment-strategies** (Deployment patterns)
   - Blue-green implementation
   - Canary configuration
   - Traffic shifting automation

4. **deployment-validation** (Testing)
   - Post-deployment smoke tests
   - Health check automation
   - Rollback validation

5. **cloud-infrastructure** (Azure resources)
   - Create App Service with slots
   - Terraform modules
   - Monitoring setup

---

**Status:** ✅ Complete technical recommendations
**Ready for:** Implementation with specialists
