<#
.SYNOPSIS
Optimize watch mode for maximum performance.

.DESCRIPTION
Runs watch mode with all performance optimizations:
- Disables code style enforcement
- Enables parallel execution
- Skips slow tests
- Minimizes output

.PARAMETER MaxThreads
Maximum parallel threads (default: 4)

.PARAMETER ExcludeSlow
Skip tests marked as slow (default: $true)

.EXAMPLE
PS> .\scripts\optimize-watch-tests.ps1
Run optimized watch mode with default settings

.EXAMPLE
PS> .\scripts\optimize-watch-tests.ps1 -MaxThreads 8
Run with 8 parallel threads on high-core systems

.NOTES
Use this when test cycles exceed 60 seconds
#>

param(
    [int]$MaxThreads = 4,
    [bool]$ExcludeSlow = $true
)

$timestamp = Get-Date -Format "HH:mm:ss"

Write-Host ""
Write-Host "╔════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║ OPTIMIZED WATCH MODE                               ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════╝" -ForegroundColor Cyan

Write-Host "`n[$timestamp] 🚀 Starting optimized watch mode..." -ForegroundColor Green
Write-Host "[$timestamp] ⚙️  Configuration:" -ForegroundColor Yellow
Write-Host "  • Code style enforcement: DISABLED" -ForegroundColor Gray
Write-Host "  • Parallel threads: $MaxThreads" -ForegroundColor Gray
if ($ExcludeSlow) {
    Write-Host "  • Slow tests: EXCLUDED" -ForegroundColor Gray
}
Write-Host ""

$args = @(
    "watch",
    "test",
    "Rogue.API.Tests/Rogue.API.Tests.csproj",
    "--",
    "/p:EnforceCodeStyleInBuild=false",
    "/p:TieredCompilation=true",
    "/p:TieredCompilationQuickJit=true",
    "--maxParallelThreads", $MaxThreads,
    "-q"  # Quiet mode
)

if ($ExcludeSlow) {
    $args += @("--filter", "Category!=Slow")
}

Write-Host "[$timestamp] ⏱️  Running tests (optimized)..." -ForegroundColor Magenta
Write-Host ""

& dotnet @args

$exitCode = $LASTEXITCODE

Write-Host ""
Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray
if ($exitCode -eq 0) {
    Write-Host "✅ Watch mode completed successfully" -ForegroundColor Green
} else {
    Write-Host "⚠️  Watch mode exited with code: $exitCode" -ForegroundColor Yellow
}
Write-Host "════════════════════════════════════════════════════" -ForegroundColor Gray

exit $exitCode
