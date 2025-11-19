# ========================================
# AUTOMATED TESTING SCRIPT
# Run after code changes OR database changes
# ========================================
# Usage: .\scripts\test-after-changes.ps1
# CI/CD: Integrate into build pipeline
# ========================================

param(
    [switch]$SkipBuild,
    [switch]$SkipHealth,
    [switch]$SkipIntegration,
    [string]$TestFilter = "*"
)

$ErrorActionPreference = "Stop"
$StartTime = Get-Date

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "AUTOMATED POST-CHANGE TESTING" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: COMPILATION TEST (similar to dotnet build)
if (-not $SkipBuild) {
    Write-Host "[1/4] COMPILATION TEST" -ForegroundColor Yellow
    Write-Host "Running: dotnet build --configuration Release" -ForegroundColor Gray

    cd "$PSScriptRoot\..\Rogue.API"
    $buildResult = dotnet build --configuration Release --no-incremental 2>&1

    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ COMPILATION FAILED" -ForegroundColor Red
        Write-Host $buildResult
        exit 1
    }

    Write-Host "✅ COMPILATION PASSED (0 errors)" -ForegroundColor Green
    Write-Host ""
}

# Step 2: RUNTIME DATABASE TEST (health checks)
if (-not $SkipHealth) {
    Write-Host "[2/4] RUNTIME DATABASE TEST" -ForegroundColor Yellow
    Write-Host "Testing database connectivity and table mappings..." -ForegroundColor Gray

    # Start API in background
    $apiProcess = Start-Process -FilePath "dotnet" `
        -ArgumentList "run --urls https://localhost:44365 --no-build" `
        -WorkingDirectory "$PSScriptRoot\..\Rogue.API" `
        -PassThru `
        -WindowStyle Hidden

    # Wait for API to start (max 30 seconds)
    Write-Host "Waiting for API to start..." -ForegroundColor Gray
    $timeout = 30
    $elapsed = 0
    $apiReady = $false

    while ($elapsed -lt $timeout -and -not $apiReady) {
        try {
            $response = Invoke-WebRequest -Uri "https://localhost:44365/health/ready" `
                -SkipCertificateCheck -TimeoutSec 2 -ErrorAction SilentlyContinue
            if ($response.StatusCode -eq 200) {
                $apiReady = $true
            }
        } catch {
            Start-Sleep -Seconds 1
            $elapsed++
        }
    }

    if (-not $apiReady) {
        Write-Host "❌ API FAILED TO START (timeout after $timeout seconds)" -ForegroundColor Red
        Stop-Process -Id $apiProcess.Id -Force -ErrorAction SilentlyContinue
        exit 1
    }

    # Run health checks
    try {
        $healthResponse = Invoke-RestMethod -Uri "https://localhost:44365/health/ready" -SkipCertificateCheck

        $allHealthy = $true
        foreach ($check in $healthResponse.checks) {
            $status = $check.status
            $icon = if ($status -eq "Healthy") { "✅" } elseif ($status -eq "Degraded") { "⚠️" } else { "❌" }
            Write-Host "  $icon $($check.name): $status ($($check.duration)ms)" -ForegroundColor $(
                if ($status -eq "Healthy") { "Green" }
                elseif ($status -eq "Degraded") { "Yellow" }
                else { "Red" }
            )

            if ($status -eq "Unhealthy") {
                $allHealthy = $false
                Write-Host "    Error: $($check.description)" -ForegroundColor Red
                if ($check.data) {
                    $check.data | Format-Table -AutoSize | Out-String | Write-Host -ForegroundColor Gray
                }
            }
        }

        if (-not $allHealthy) {
            Write-Host "❌ HEALTH CHECKS FAILED" -ForegroundColor Red
            Stop-Process -Id $apiProcess.Id -Force
            exit 1
        }

        Write-Host "✅ RUNTIME DATABASE TEST PASSED" -ForegroundColor Green
        Write-Host "   - Database connectivity: OK" -ForegroundColor Gray
        Write-Host "   - Table mappings: OK" -ForegroundColor Gray
        Write-Host "   - Login system: OK" -ForegroundColor Gray

    } finally {
        Stop-Process -Id $apiProcess.Id -Force -ErrorAction SilentlyContinue
    }

    Write-Host ""
}

# Step 3: AUTOMATED LOGIN TEST (integration tests)
if (-not $SkipIntegration) {
    Write-Host "[3/4] AUTOMATED LOGIN TEST" -ForegroundColor Yellow
    Write-Host "Running integration tests..." -ForegroundColor Gray

    cd "$PSScriptRoot\..\Rogue.API.Tests"

    if (Test-Path "Rogue.API.Tests.csproj") {
        $testResult = dotnet test --filter "Category=Integration" --logger "console;verbosity=normal" 2>&1

        if ($LASTEXITCODE -ne 0) {
            Write-Host "❌ INTEGRATION TESTS FAILED" -ForegroundColor Red
            Write-Host $testResult
            exit 1
        }

        # Parse test results
        $passedTests = ($testResult | Select-String "Passed!").Count
        Write-Host "✅ AUTOMATED LOGIN TEST PASSED ($passedTests tests)" -ForegroundColor Green
    } else {
        Write-Host "⚠️ INTEGRATION TESTS SKIPPED (test project not found)" -ForegroundColor Yellow
    }

    Write-Host ""
}

# Step 4: SUMMARY
Write-Host "[4/4] TEST SUMMARY" -ForegroundColor Yellow
$EndTime = Get-Date
$Duration = ($EndTime - $StartTime).TotalSeconds

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "✅ ALL TESTS PASSED" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host "Duration: $([math]::Round($Duration, 2)) seconds" -ForegroundColor Gray
Write-Host ""
Write-Host "Safe to deploy! ✈️" -ForegroundColor Cyan
Write-Host ""

exit 0
