<#
.SYNOPSIS
Run tests once without watch mode.

.DESCRIPTION
Executes the test suite once and displays results.
Useful for quick validation without continuous monitoring.

.PARAMETER Coverage
Enable code coverage collection

.PARAMETER Verbose
Enable verbose output

.PARAMETER Category
Run specific test category: Integration, Unit, API, Service, Repository, Validation

.EXAMPLE
PS> .\scripts\quick-test.ps1
Run all tests once

.EXAMPLE
PS> .\scripts\quick-test.ps1 -Coverage
Run all tests with code coverage

.EXAMPLE
PS> .\scripts\quick-test.ps1 -Category Unit
Run unit tests only

.NOTES
Duration: ~20-30 seconds for typical test suite
#>

param(
    [switch]$Coverage = $false,
    [switch]$Verbose = $false,
    [ValidateSet("Integration", "Unit", "API", "Service", "Repository", "Validation", "All")]
    [string]$Category = "All"
)

$timestamp = Get-Date -Format "HH:mm:ss"

Write-Host "[$timestamp] 🧪 Running xunit tests..." -ForegroundColor Cyan

$args = @("test", "Rogue.API.Tests/Rogue.API.Tests.csproj")

# Add test category filter if specified
if ($Category -ne "All") {
    $filter = switch ($Category.ToLower()) {
        "integration" { "Type=Integration" }
        "unit" { "Type=Unit" }
        "api" { "Type=Api" }
        "service" { "Category=Service" }
        "repository" { "Category=Repository" }
        "validation" { "Category=Validation" }
        default { "*" }
    }
    $args += @("--filter", $filter)
    Write-Host "[$timestamp] 🎯 Running $Category tests..." -ForegroundColor Yellow
}

# Add code coverage
if ($Coverage) {
    $args += @(
        "/p:CollectCoverage=true",
        "/p:CoverageFormat=json",
        "/p:Include=[Rogue.*]*"
    )
    Write-Host "[$timestamp] 📊 Code coverage enabled" -ForegroundColor Yellow
}

# Add verbose flag
if ($Verbose) {
    $args += "-v"
    Write-Host "[$timestamp] 🔍 Verbose output enabled" -ForegroundColor Yellow
}

# Add parallel execution
$args += @("--maxParallelThreads", "4")

# Run tests
$startTime = Get-Date
& dotnet @args
$exitCode = $LASTEXITCODE
$duration = (Get-Date) - $startTime

Write-Host ""
Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray
Write-Host "Total Duration: $([Math]::Round($duration.TotalSeconds, 1))s" -ForegroundColor White

if ($exitCode -eq 0) {
    Write-Host "✅ All tests passed!" -ForegroundColor Green
} else {
    Write-Host "❌ Some tests failed (exit code: $exitCode)" -ForegroundColor Red
}

Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray

exit $exitCode
