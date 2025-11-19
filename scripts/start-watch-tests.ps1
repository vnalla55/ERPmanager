<#
.SYNOPSIS
Start dotnet watch mode for automatic test execution on code changes.

.DESCRIPTION
Watches Rogue.API, Rogue.Common, and Rogue.API.Tests for changes and
automatically runs tests. Provides colored output and summary statistics.

.PARAMETER Verbose
Enable verbose output for diagnostics

.PARAMETER QuietMode
Minimize console output (only show essential info)

.PARAMETER Coverage
Enable code coverage collection (adds 10-15s per run)

.PARAMETER Category
Run specific test category: Integration, Unit, API, Service, Repository, Validation

.PARAMETER Timeout
Timeout in seconds for watch process (default: 120)

.EXAMPLE
PS> .\scripts\start-watch-tests.ps1
Start watch mode with default settings

.EXAMPLE
PS> .\scripts\start-watch-tests.ps1 -Coverage
Start watch mode with code coverage enabled

.EXAMPLE
PS> .\scripts\start-watch-tests.ps1 -Category Integration -Verbose
Run integration tests only with verbose output

.NOTES
Requires: .NET 6 SDK
Duration: <60 seconds per test cycle
#>

param(
    [switch]$Verbose = $false,
    [switch]$QuietMode = $false,
    [switch]$Coverage = $false,
    [ValidateSet("Integration", "Unit", "API", "Service", "Repository", "Validation", "All")]
    [string]$Category = "All",
    [int]$Timeout = 120
)

# ============================================================================
# Color Output Helpers
# ============================================================================

function Write-Header {
    param([string]$Message)
    Write-Host "`n" -ForegroundColor Black
    Write-Host "╔════════════════════════════════════════════════════╗" -ForegroundColor Cyan
    Write-Host "║ $Message" -ForegroundColor Cyan
    Write-Host "╚════════════════════════════════════════════════════╝" -ForegroundColor Cyan
}

function Write-Success {
    param([string]$Message)
    Write-Host "✅ $Message" -ForegroundColor Green
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠️  $Message" -ForegroundColor Yellow
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "❌ $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "ℹ️  $Message" -ForegroundColor Cyan
}

function Write-Watch {
    param([string]$Message)
    Write-Host "⏱️  $Message" -ForegroundColor Magenta
}

function Write-Divider {
    Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray
}

# ============================================================================
# Main Script
# ============================================================================

# Display header
Write-Header "DOTNET WATCH TEST MODE - SOLOMANGER"

# Verify we're in the right directory
$projectRoot = Get-Location
$testProjPath = Join-Path $projectRoot "Rogue.API.Tests" "Rogue.API.Tests.csproj"

if (-not (Test-Path $testProjPath)) {
    Write-Error-Custom "Cannot find Rogue.API.Tests.csproj in $projectRoot"
    Write-Info "Please run this script from the solution root directory"
    Write-Info "Example: cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
    exit 1
}

Write-Success "Project location verified"

# Verify .NET 6 SDK is installed
try {
    $dotnetVersion = dotnet --version
    if ($dotnetVersion -like "6.*") {
        Write-Success ".NET 6 SDK detected: $dotnetVersion"
    } else {
        Write-Warning ".NET version is $dotnetVersion (expected .NET 6)"
    }
}
catch {
    Write-Error-Custom "dotnet CLI not found. Please install .NET 6 SDK"
    Write-Info "Download from: https://dotnet.microsoft.com/download/dotnet/6.0"
    exit 1
}

Write-Divider

# Display configuration
Write-Host "`nConfiguration:" -ForegroundColor White
Write-Host "  • Project Root: $projectRoot" -ForegroundColor Gray
Write-Host "  • Test Project: Rogue.API.Tests" -ForegroundColor Gray
Write-Host "  • Test Framework: xunit" -ForegroundColor Gray
Write-Host "  • Target Framework: .NET 6" -ForegroundColor Gray

if ($Coverage) {
    Write-Info "Code coverage enabled (adds ~10-15s per run)"
}

if ($QuietMode) {
    Write-Info "Quiet mode enabled (minimal console output)"
}

if ($Category -ne "All") {
    Write-Info "Running $Category tests only"
}

if ($Verbose) {
    Write-Info "Verbose diagnostics enabled"
}

# Display watch patterns
Write-Host "`nWatch Patterns:" -ForegroundColor White
Write-Host "  ✓ Rogue.API/**/*.cs (excluding Migrations)" -ForegroundColor Green
Write-Host "  ✓ Rogue.Common/**/*.cs" -ForegroundColor Green
Write-Host "  ✓ Rogue.API.Tests/**/*.cs" -ForegroundColor Green
Write-Host "  ✗ Rogue.API/Migrations/** (excluded)" -ForegroundColor Red
Write-Host "  ✗ Build artifacts (bin/, obj/)" -ForegroundColor Red

Write-Divider

# Build the watch command
$watchArgs = @(
    "watch",
    "test",
    "Rogue.API.Tests/Rogue.API.Tests.csproj",
    "--"
)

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
    $watchArgs += @("--filter", $filter)
}

# Add code coverage if requested
if ($Coverage) {
    $watchArgs += @(
        "/p:CollectCoverage=true",
        "/p:CoverageFormat=json",
        "/p:Include=[Rogue.*]*"
    )
}

# Add verbose flag if requested
if ($Verbose) {
    $watchArgs += @("--verbosity", "diagnostic")
}

# Add quiet mode if requested
if ($QuietMode) {
    $watchArgs += @("--no-logo", "-q")
}

# Add parallel execution
$watchArgs += @("--maxParallelThreads", "4")

# Display startup info
Write-Header "STARTING WATCH MODE"
Write-Watch "Change any .cs file → Tests run automatically"
Write-Watch "Initial test run starting..."
Write-Info "Press 'q' to quit, or press any other key to trigger a test run"
Write-Host ""

# Display command being executed (for debugging)
if ($Verbose) {
    Write-Info "Command: dotnet $watchArgs"
}

# Start watch mode
try {
    # Show real-time output by using & instead of Start-Process
    & dotnet @watchArgs
    $exitCode = $LASTEXITCODE

    if ($exitCode -ne 0 -and $exitCode -ne $null) {
        Write-Warning "Watch mode exited with code: $exitCode"
        exit $exitCode
    }
}
catch {
    Write-Error-Custom "Failed to start watch mode: $_"
    Write-Info "Ensure .NET 6 SDK is installed: dotnet --version"
    exit 1
}
