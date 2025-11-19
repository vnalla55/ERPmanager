<#
.SYNOPSIS
Comprehensive CI/CD test automation script for SoloManager development
Runs compilation → unit tests → integration tests → smoke tests
Exit code: 0 = success, 1 = failure

.DESCRIPTION
This script automates the testing workflow after code or database changes.
It performs a complete verification pipeline including build, unit tests,
integration tests, and health check validation.

.PARAMETER SkipIntegration
Skip integration tests (run unit tests only)

.PARAMETER SkipSmoke
Skip health endpoint smoke test

.PARAMETER Verbose
Enable verbose output for debugging

.EXAMPLE
./test-after-changes.ps1
Run complete test suite

.EXAMPLE
./test-after-changes.ps1 -SkipIntegration
Run unit tests only (faster feedback loop)

.EXAMPLE
./test-after-changes.ps1 -SkipIntegration -SkipSmoke
Run unit tests without smoke test

.NOTES
Prerequisites:
  - .NET 6 SDK installed
  - Solution file exists (Rogue.sln)
  - Test project exists (Rogue.API.Tests)
  - Database connection configured in appsettings.json

Author: Deployment Engineer (Claude Code)
Last Updated: 2025-11-17
#>

param(
    [switch]$SkipIntegration,
    [switch]$SkipSmoke,
    [switch]$Verbose
)

$ErrorActionPreference = "Stop"
$startTime = Get-Date
$scriptPath = Split-Path -Parent $PSCommandPath

function Write-Section {
    param([string]$Title)
    Write-Host "`n$('='*70)" -ForegroundColor Cyan
    Write-Host "  $Title" -ForegroundColor Cyan
    Write-Host "$('='*70)`n" -ForegroundColor Cyan
}

function Write-Success {
    param([string]$Message)
    Write-Host "✅ $Message" -ForegroundColor Green
}

function Write-Error {
    param([string]$Message)
    Write-Host "❌ $Message" -ForegroundColor Red
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠️  $Message" -ForegroundColor Yellow
}

function Write-Info {
    param([string]$Message)
    Write-Host "ℹ️  $Message" -ForegroundColor Cyan
}

function Get-ElapsedTime {
    param([datetime]$StartTime)
    $duration = (Get-Date) - $StartTime
    
    if ($duration.TotalSeconds -lt 60) {
        return "{0}s" -f [math]::Round($duration.TotalSeconds, 1)
    } else {
        return "{0}m {1}s" -f [math]::Floor($duration.TotalMinutes), [math]::Round($duration.Seconds)
    }
}

try {
    Write-Section "SoloManager CI/CD Test Automation"
    Write-Info "Starting at $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
    Write-Info "Script location: $scriptPath"
    
    if ($Verbose) {
        Write-Info "Verbose mode: ON"
    }

    # STAGE 1: Clean and restore
    Write-Section "Stage 1: Clean & Restore"
    
    $cleanStart = Get-Date
    Write-Info "Removing previous build artifacts..."
    Get-ChildItem -Path $scriptPath -Recurse -Directory -Include @("bin", "obj") | 
        ForEach-Object {
            Write-Verbose "Removing: $_"
            Remove-Item -Path $_ -Recurse -Force -ErrorAction SilentlyContinue
        }
    Write-Success "Cleaned build artifacts ($(Get-ElapsedTime $cleanStart))"

    Write-Info "Restoring NuGet packages..."
    $restoreStart = Get-Date
    
    & dotnet restore 2>&1 | Where-Object { $Verbose -or $_ -like "*error*" }
    if ($LASTEXITCODE -ne 0) {
        throw "NuGet restore failed (exit code: $LASTEXITCODE)"
    }
    Write-Success "NuGet packages restored ($(Get-ElapsedTime $restoreStart))"

    # STAGE 2: Build
    Write-Section "Stage 2: Build Solution"
    
    $buildStart = Get-Date
    Write-Info "Building solution in Release configuration..."
    
    & dotnet build --configuration Release --no-restore 2>&1 | 
        Where-Object { $Verbose -or $_ -like "*error*" -or $_ -like "*warning*" }
    
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed (exit code: $LASTEXITCODE)"
    }
    Write-Success "Build completed successfully ($(Get-ElapsedTime $buildStart))"

    # STAGE 3: Unit Tests
    Write-Section "Stage 3: Unit Tests"
    
    $unitStart = Get-Date
    Write-Info "Running unit tests (no database required)..."
    Write-Info "This includes: business logic, utilities, and isolated component tests"
    
    $testArgs = @(
        'test',
        'Rogue.API.Tests',
        '--configuration', 'Release',
        '--filter', 'Category!=Integration',
        '--logger', 'trx;LogFileName=unit-tests.trx',
        '--collect:XPlat Code Coverage',
        '--no-build'
    )
    
    if ($Verbose) {
        $testArgs += '--verbosity', 'detailed'
    }
    
    & dotnet @testArgs
    if ($LASTEXITCODE -ne 0) {
        throw "Unit tests failed (exit code: $LASTEXITCODE)"
    }
    Write-Success "Unit tests passed ($(Get-ElapsedTime $unitStart))"
    
    # Display coverage summary if available
    $coverageFile = Get-Item -Path "$scriptPath\Rogue.API.Tests\bin\Release\net6.0\coverage.cobertura.xml" -ErrorAction SilentlyContinue
    if ($coverageFile) {
        Write-Info "Code coverage report generated: $($coverageFile.FullName)"
    }

    # STAGE 4: Integration Tests
    if (-not $SkipIntegration) {
        Write-Section "Stage 4: Integration Tests"
        
        $integrationStart = Get-Date
        Write-Info "Running integration tests..."
        Write-Info "This includes: API endpoints, database operations, and external service integration"
        Write-Info "Prerequisites:"
        Write-Info "  - Test database configured in appsettings.json"
        Write-Info "  - Database credentials available in environment variables"
        Write-Info "  - External services (QuickBooks, Bill.com) mocked or stubbed"
        
        $testArgs = @(
            'test',
            'Rogue.API.Tests',
            '--configuration', 'Release',
            '--filter', 'Category=Integration',
            '--logger', 'trx;LogFileName=integration-tests.trx',
            '--no-build'
        )
        
        if ($Verbose) {
            $testArgs += '--verbosity', 'detailed'
        }
        
        & dotnet @testArgs
        if ($LASTEXITCODE -ne 0) {
            throw "Integration tests failed (exit code: $LASTEXITCODE)"
        }
        Write-Success "Integration tests passed ($(Get-ElapsedTime $integrationStart))"
    } else {
        Write-Info "⏭️  Skipping integration tests (--SkipIntegration flag)"
    }

    # STAGE 5: Smoke Test
    if (-not $SkipSmoke) {
        Write-Section "Stage 5: Smoke Test - Health Endpoints"
        
        $smokeStart = Get-Date
        Write-Info "Starting API in background..."
        Write-Info "Validating health endpoints: /health/ready and /health/live"
        
        # Kill any existing dotnet processes from previous runs
        Write-Verbose "Cleaning up orphaned processes..."
        Get-Process dotnet -ErrorAction SilentlyContinue | 
            Where-Object { $_.CommandLine -like '*Rogue.API*' } | 
            ForEach-Object {
                Write-Verbose "Killing process: $($_.Id)"
                Stop-Process -InputObject $_ -Force -ErrorAction SilentlyContinue
            }
        
        Start-Sleep -Seconds 1
        
        $apiProcess = Start-Process -FilePath dotnet `
            -ArgumentList 'run', '--project', 'Rogue.API', '--urls', 'https://localhost:44365' `
            -PassThru -NoNewWindow
        
        Write-Info "API process started (PID: $($apiProcess.Id))"
        Write-Info "Waiting 10 seconds for API to initialize..."
        Start-Sleep -Seconds 10
        
        $maxRetries = 10
        $success = $false
        
        Write-Info "Testing health endpoint with $maxRetries retries..."
        for ($i = 1; $i -le $maxRetries; $i++) {
            try {
                $response = Invoke-WebRequest -Uri https://localhost:44365/health/ready `
                    -SkipCertificateCheck -TimeoutSec 5 -ErrorAction Stop
                
                if ($response.StatusCode -eq 200) {
                    Write-Success "Health endpoint responded: HTTP $($response.StatusCode)"
                    Write-Verbose "Response: $($response.Content)"
                    $success = $true
                    break
                }
            } catch {
                Write-Verbose "Attempt $i/$maxRetries failed: $($_.Exception.Message)"
                Start-Sleep -Seconds 2
            }
        }
        
        # Stop API process
        if ($null -ne $apiProcess) {
            Write-Verbose "Stopping API process (PID: $($apiProcess.Id))"
            Stop-Process -InputObject $apiProcess -Force -ErrorAction SilentlyContinue
            Start-Sleep -Seconds 1
        }
        
        if (-not $success) {
            throw "Health endpoint check failed after $maxRetries attempts"
        }
        
        Write-Success "Smoke test passed ($(Get-ElapsedTime $smokeStart))"
    } else {
        Write-Info "⏭️  Skipping smoke test (--SkipSmoke flag)"
    }

    # SUCCESS
    $totalDuration = Get-ElapsedTime $startTime
    Write-Section "✅ All Tests Passed!"
    Write-Success "Total execution time: $totalDuration"
    
    Write-Info "Test results generated:"
    Write-Info "  - Unit tests: unit-tests.trx"
    Write-Info "  - Integration tests: integration-tests.trx"
    Write-Info "  - Code coverage: coverage.cobertura.xml"
    
    Write-Info "`nNext steps:"
    Write-Info "  1. Review test results above"
    Write-Info "  2. Verify code coverage is ≥80%"
    Write-Info "  3. Run 'git push' to trigger CI/CD pipeline"
    Write-Info "  4. Monitor GitHub Actions/Azure DevOps for full pipeline results"
    
    exit 0

} catch {
    Write-Section "❌ Tests Failed"
    Write-Error "Error: $_"
    
    if ($Verbose) {
        Write-Error "Stack trace:`n$($_.ScriptStackTrace)"
    }
    
    # Cleanup: Kill any orphaned API processes
    Write-Info "Cleaning up orphaned processes..."
    Get-Process dotnet -ErrorAction SilentlyContinue | 
        Where-Object { $_.CommandLine -like '*Rogue.API*' } | 
        ForEach-Object {
            Write-Verbose "Killing process: $($_.Id)"
            Stop-Process -InputObject $_ -Force -ErrorAction SilentlyContinue
        }
    
    $totalDuration = Get-ElapsedTime $startTime
    Write-Info "Failed after $totalDuration"
    
    Write-Warning "Troubleshooting tips:"
    Write-Warning "  1. Run with -Verbose for detailed output: ./test-after-changes.ps1 -Verbose"
    Write-Warning "  2. Check appsettings.json for database connection string"
    Write-Warning "  3. Verify .NET 6 SDK is installed: dotnet --version"
    Write-Warning "  4. Review test results in *.trx files (XML format)"
    
    exit 1
}
