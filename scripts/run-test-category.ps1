<#
.SYNOPSIS
Run specific test category in watch mode or single run.

.DESCRIPTION
Filters tests by category and runs either in watch mode
(continuous monitoring) or single run.

Test Categories:
  - Integration: Integration tests requiring dependencies
  - Unit: Fast unit tests with mocked dependencies
  - API: API controller tests
  - Service: Service layer tests
  - Repository: Repository/data access tests
  - Validation: Validation and business logic tests

.PARAMETER Category
Test category to run (default: Unit)

.PARAMETER Watch
Enable watch mode (default: false, runs once)

.PARAMETER Verbose
Enable verbose output

.EXAMPLE
PS> .\scripts\run-test-category.ps1
Run unit tests once

.EXAMPLE
PS> .\scripts\run-test-category.ps1 -Category Integration -Watch
Watch integration tests continuously

.EXAMPLE
PS> .\scripts\run-test-category.ps1 -Category API -Verbose
Run API tests once with verbose output

.NOTES
Requires test code to use [Trait("Category", "CategoryName")] attributes
#>

param(
    [ValidateSet("Integration", "Unit", "API", "Service", "Repository", "Validation", "All")]
    [string]$Category = "Unit",
    [switch]$Watch = $false,
    [switch]$Verbose = $false
)

$timestamp = Get-Date -Format "HH:mm:ss"

# Map category to test filter
$testFilter = switch ($Category.ToLower()) {
    "integration" { "Type=Integration" }
    "unit" { "Type=Unit" }
    "api" { "Type=Api" }
    "service" { "Category=Service" }
    "repository" { "Category=Repository" }
    "validation" { "Category=Validation" }
    "all" { "*" }
    default { "Type=Unit" }
}

$args = @("test", "Rogue.API.Tests/Rogue.API.Tests.csproj", "--filter", $testFilter)

if ($Watch) {
    # Switch to watch command
    $args[0] = "watch"
    $args += @("--")
    Write-Host "[$timestamp] 👀 Watch mode enabled" -ForegroundColor Yellow
}

Write-Host "[$timestamp] 🎯 Running $Category tests..." -ForegroundColor Cyan

if ($Verbose) {
    $args += "-v"
    Write-Host "[$timestamp] 🔍 Verbose output enabled" -ForegroundColor Yellow
}

# Add parallel execution
$args += @("--maxParallelThreads", "4")

Write-Host ""

# Run tests
$startTime = Get-Date
& dotnet @args
$exitCode = $LASTEXITCODE

if (-not $Watch) {
    $duration = (Get-Date) - $startTime
    Write-Host ""
    Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray
    Write-Host "Duration: $([Math]::Round($duration.TotalSeconds, 1))s" -ForegroundColor White
    Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray
}

exit $exitCode
