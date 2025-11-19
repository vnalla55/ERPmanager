# PowerShell script to detect sync-over-async anti-patterns in SoloManager codebase
# Finds .Result, .Wait(), and .GetAwaiter().GetResult() blocking calls

param(
    [string]$ProjectPath = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master",
    [switch]$ExportCsv,
    [string]$CsvPath = "blocking-calls-report.csv"
)

Write-Host "=== Detecting Sync-Over-Async Anti-Patterns ===" -ForegroundColor Cyan
Write-Host ""

$results = @()

# Pattern 1: .Result usage
Write-Host "Searching for .Result blocking calls..." -ForegroundColor Yellow
$resultCalls = Select-String -Path "$ProjectPath\**\*.cs" -Pattern "\.Result" -Exclude "*.Designer.cs","*.g.cs" |
    Where-Object { $_.Line -notmatch "//.*\.Result" } |  # Exclude commented
    Select-Object @{Name='File';Expression={$_.Filename}},
                  @{Name='Line';Expression={$_.LineNumber}},
                  @{Name='Code';Expression={$_.Line.Trim()}},
                  @{Name='AntiPattern';Expression={'.Result'}}

$results += $resultCalls
Write-Host "  Found $($resultCalls.Count) instances" -ForegroundColor $(if($resultCalls.Count -gt 0){'Red'}else{'Green'})

# Pattern 2: .Wait() usage
Write-Host "Searching for .Wait() blocking calls..." -ForegroundColor Yellow
$waitCalls = Select-String -Path "$ProjectPath\**\*.cs" -Pattern "\.Wait\(\)" -Exclude "*.Designer.cs","*.g.cs" |
    Where-Object { $_.Line -notmatch "//.*\.Wait\(\)" } |
    Select-Object @{Name='File';Expression={$_.Filename}},
                  @{Name='Line';Expression={$_.LineNumber}},
                  @{Name='Code';Expression={$_.Line.Trim()}},
                  @{Name='AntiPattern';Expression={'.Wait()'}}

$results += $waitCalls
Write-Host "  Found $($waitCalls.Count) instances" -ForegroundColor $(if($waitCalls.Count -gt 0){'Red'}else{'Green'})

# Pattern 3: .GetAwaiter().GetResult() usage
Write-Host "Searching for .GetAwaiter().GetResult() blocking calls..." -ForegroundColor Yellow
$getResultCalls = Select-String -Path "$ProjectPath\**\*.cs" -Pattern "\.GetAwaiter\(\)\.GetResult\(\)" -Exclude "*.Designer.cs","*.g.cs" |
    Where-Object { $_.Line -notmatch "//.*GetAwaiter" } |
    Select-Object @{Name='File';Expression={$_.Filename}},
                  @{Name='Line';Expression={$_.LineNumber}},
                  @{Name='Code';Expression={$_.Line.Trim()}},
                  @{Name='AntiPattern';Expression={'.GetAwaiter().GetResult()'}}

$results += $getResultCalls
Write-Host "  Found $($getResultCalls.Count) instances" -ForegroundColor $(if($getResultCalls.Count -gt 0){'Red'}else{'Green'})

# Summary
Write-Host ""
Write-Host "=== SUMMARY ===" -ForegroundColor Cyan
Write-Host "Total blocking calls found: $($results.Count)" -ForegroundColor $(if($results.Count -gt 0){'Red'}else{'Green'})
Write-Host ""

if ($results.Count -gt 0) {
    # Group by file
    $groupedByFile = $results | Group-Object File | Sort-Object Count -Descending

    Write-Host "Top 10 files with most blocking calls:" -ForegroundColor Yellow
    $groupedByFile | Select-Object -First 10 | ForEach-Object {
        Write-Host "  $($_.Name): $($_.Count) instances" -ForegroundColor Red
    }

    Write-Host ""
    Write-Host "Detailed findings:" -ForegroundColor Yellow
    $results | Select-Object -First 20 | ForEach-Object {
        Write-Host "  $($_.File):$($_.Line) - $($_.AntiPattern)" -ForegroundColor Red
        Write-Host "    $($_.Code)" -ForegroundColor Gray
    }

    if ($results.Count -gt 20) {
        Write-Host ""
        Write-Host "  ... and $($results.Count - 20) more" -ForegroundColor Gray
    }
}

# Export to CSV if requested
if ($ExportCsv) {
    $results | Export-Csv -Path $CsvPath -NoTypeInformation
    Write-Host ""
    Write-Host "Results exported to: $CsvPath" -ForegroundColor Green
}

Write-Host ""
Write-Host "=== RECOMMENDATIONS ===" -ForegroundColor Cyan
Write-Host "1. Replace .Result with await" -ForegroundColor Yellow
Write-Host "2. Replace .Wait() with await" -ForegroundColor Yellow
Write-Host "3. Make calling methods async" -ForegroundColor Yellow
Write-Host "4. Test for deadlocks after conversion" -ForegroundColor Yellow
Write-Host ""
Write-Host "Run with -ExportCsv to export results to CSV" -ForegroundColor Gray
