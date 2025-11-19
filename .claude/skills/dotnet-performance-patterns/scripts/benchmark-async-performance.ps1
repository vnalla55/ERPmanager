<#
.SYNOPSIS
    Benchmarks synchronous vs asynchronous endpoint performance in SoloManager API

.DESCRIPTION
    This script measures the performance difference between synchronous and asynchronous
    endpoints by making authenticated API calls and comparing response times, throughput,
    and resource utilization.

.PARAMETER ApiBaseUrl
    Base URL of the API (default: https://localhost:44365)

.PARAMETER Username
    Username for JWT authentication (required)

.PARAMETER Password
    Password for JWT authentication (required)

.PARAMETER Iterations
    Number of requests to make per endpoint (default: 100)

.PARAMETER ConcurrentRequests
    Number of concurrent requests (default: 10)

.PARAMETER ExportCsv
    Export detailed results to CSV file

.PARAMETER OutputPath
    Path for CSV export (default: ./benchmark-results.csv)

.EXAMPLE
    .\benchmark-async-performance.ps1 -Username "admin" -Password "password123" -Iterations 50

.EXAMPLE
    .\benchmark-async-performance.ps1 -Username "admin" -Password "password123" -ConcurrentRequests 20 -ExportCsv -OutputPath "results.csv"

.NOTES
    Author: SoloManager Development Team
    Version: 1.0.0
    Last Updated: 2025-11-18
    Requires: PowerShell 7.0+, .NET 6 SDK
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$ApiBaseUrl = "https://localhost:44365",

    [Parameter(Mandatory = $true)]
    [string]$Username,

    [Parameter(Mandatory = $true)]
    [string]$Password,

    [Parameter(Mandatory = $false)]
    [int]$Iterations = 100,

    [Parameter(Mandatory = $false)]
    [int]$ConcurrentRequests = 10,

    [Parameter(Mandatory = $false)]
    [switch]$ExportCsv,

    [Parameter(Mandatory = $false)]
    [string]$OutputPath = ".\benchmark-results.csv"
)

#Requires -Version 7.0

# Color codes for output
$script:ColorSuccess = "Green"
$script:ColorWarning = "Yellow"
$script:ColorError = "Red"
$script:ColorInfo = "Cyan"
$script:ColorHeader = "Magenta"

# Performance thresholds (milliseconds)
$script:ThresholdExcellent = 100
$script:ThresholdGood = 200
$script:ThresholdAcceptable = 500
$script:ThresholdPoor = 1000

# Results storage
$script:BenchmarkResults = @()
$script:JwtToken = $null

#region Helper Functions

function Write-ColorOutput {
    param(
        [string]$Message,
        [string]$Color = "White",
        [switch]$NoNewline
    )

    if ($NoNewline) {
        Write-Host $Message -ForegroundColor $Color -NoNewline
    } else {
        Write-Host $Message -ForegroundColor $Color
    }
}

function Write-Header {
    param([string]$Title)

    $separator = "=" * 80
    Write-ColorOutput "`n$separator" -Color $script:ColorHeader
    Write-ColorOutput "  $Title" -Color $script:ColorHeader
    Write-ColorOutput "$separator`n" -Color $script:ColorHeader
}

function Write-SectionHeader {
    param([string]$Title)

    $separator = "-" * 80
    Write-ColorOutput "`n$separator" -Color $script:ColorInfo
    Write-ColorOutput "  $Title" -Color $script:ColorInfo
    Write-ColorOutput "$separator" -Color $script:ColorInfo
}

function Get-PerformanceColor {
    param([double]$ResponseTimeMs)

    if ($ResponseTimeMs -le $script:ThresholdExcellent) { return $script:ColorSuccess }
    if ($ResponseTimeMs -le $script:ThresholdGood) { return "Green" }
    if ($ResponseTimeMs -le $script:ThresholdAcceptable) { return $script:ColorWarning }
    if ($ResponseTimeMs -le $script:ThresholdPoor) { return "DarkYellow" }
    return $script:ColorError
}

function Get-PerformanceRating {
    param([double]$ResponseTimeMs)

    if ($ResponseTimeMs -le $script:ThresholdExcellent) { return "EXCELLENT" }
    if ($ResponseTimeMs -le $script:ThresholdGood) { return "GOOD" }
    if ($ResponseTimeMs -le $script:ThresholdAcceptable) { return "ACCEPTABLE" }
    if ($ResponseTimeMs -le $script:ThresholdPoor) { return "POOR" }
    return "CRITICAL"
}

#endregion

#region Authentication

function Get-JwtToken {
    param(
        [string]$BaseUrl,
        [string]$Username,
        [string]$Password
    )

    Write-SectionHeader "Authenticating to API"

    try {
        $loginUrl = "$BaseUrl/api/login"
        $loginBody = @{
            username = $Username
            password = $Password
        } | ConvertTo-Json

        Write-ColorOutput "  Requesting JWT token from: $loginUrl" -Color $script:ColorInfo

        $response = Invoke-RestMethod -Uri $loginUrl `
            -Method Post `
            -Body $loginBody `
            -ContentType "application/json" `
            -SkipCertificateCheck

        if ($response.token) {
            Write-ColorOutput "  ✓ Authentication successful" -Color $script:ColorSuccess
            return $response.token
        } else {
            Write-ColorOutput "  ✗ No token in response" -Color $script:ColorError
            return $null
        }
    }
    catch {
        Write-ColorOutput "  ✗ Authentication failed: $($_.Exception.Message)" -Color $script:ColorError
        return $null
    }
}

#endregion

#region Benchmarking Functions

function Invoke-BenchmarkRequest {
    param(
        [string]$Url,
        [string]$Token,
        [string]$Method = "GET",
        [object]$Body = $null
    )

    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()

    try {
        $headers = @{
            "Authorization" = "Bearer $Token"
            "Content-Type" = "application/json"
        }

        $params = @{
            Uri = $Url
            Method = $Method
            Headers = $headers
            SkipCertificateCheck = $true
            TimeoutSec = 30
        }

        if ($Body) {
            $params.Body = ($Body | ConvertTo-Json)
        }

        $response = Invoke-RestMethod @params
        $stopwatch.Stop()

        return @{
            Success = $true
            ResponseTimeMs = $stopwatch.ElapsedMilliseconds
            StatusCode = 200
            Error = $null
        }
    }
    catch {
        $stopwatch.Stop()

        return @{
            Success = $false
            ResponseTimeMs = $stopwatch.ElapsedMilliseconds
            StatusCode = $_.Exception.Response.StatusCode.value__
            Error = $_.Exception.Message
        }
    }
}

function Measure-EndpointPerformance {
    param(
        [string]$EndpointName,
        [string]$Url,
        [string]$Token,
        [int]$Iterations,
        [int]$ConcurrentRequests,
        [string]$Method = "GET",
        [object]$Body = $null,
        [bool]$IsAsync = $false
    )

    Write-ColorOutput "`n  Testing: $EndpointName" -Color $script:ColorInfo
    Write-ColorOutput "    Iterations: $Iterations | Concurrency: $ConcurrentRequests" -Color "Gray"

    $results = @()
    $successCount = 0
    $errorCount = 0

    # Progress bar setup
    $progressParams = @{
        Activity = "Benchmarking $EndpointName"
        Status = "0 / $Iterations requests completed"
        PercentComplete = 0
    }
    Write-Progress @progressParams

    # Execute requests
    $batches = [Math]::Ceiling($Iterations / $ConcurrentRequests)

    for ($batch = 0; $batch -lt $batches; $batch++) {
        $batchSize = [Math]::Min($ConcurrentRequests, $Iterations - ($batch * $ConcurrentRequests))

        $jobs = 1..$batchSize | ForEach-Object {
            Start-Job -ScriptBlock {
                param($Url, $Token, $Method, $Body)

                $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()

                try {
                    $headers = @{
                        "Authorization" = "Bearer $Token"
                        "Content-Type" = "application/json"
                    }

                    $params = @{
                        Uri = $Url
                        Method = $Method
                        Headers = $headers
                        SkipCertificateCheck = $true
                        TimeoutSec = 30
                    }

                    if ($Body) {
                        $params.Body = ($Body | ConvertTo-Json)
                    }

                    $response = Invoke-RestMethod @params
                    $stopwatch.Stop()

                    return @{
                        Success = $true
                        ResponseTimeMs = $stopwatch.ElapsedMilliseconds
                        StatusCode = 200
                        Error = $null
                    }
                }
                catch {
                    $stopwatch.Stop()

                    return @{
                        Success = $false
                        ResponseTimeMs = $stopwatch.ElapsedMilliseconds
                        StatusCode = 500
                        Error = $_.Exception.Message
                    }
                }
            } -ArgumentList $Url, $Token, $Method, $Body
        }

        # Wait for batch completion
        $batchResults = $jobs | Wait-Job | Receive-Job
        $jobs | Remove-Job

        $results += $batchResults

        # Update progress
        $completed = ($batch + 1) * $batchSize
        $percentComplete = [Math]::Min(100, [Math]::Round(($completed / $Iterations) * 100))
        Write-Progress -Activity "Benchmarking $EndpointName" `
            -Status "$completed / $Iterations requests completed" `
            -PercentComplete $percentComplete
    }

    Write-Progress -Activity "Benchmarking $EndpointName" -Completed

    # Calculate statistics
    $successfulResults = $results | Where-Object { $_.Success -eq $true }
    $successCount = $successfulResults.Count
    $errorCount = $results.Count - $successCount

    if ($successCount -eq 0) {
        Write-ColorOutput "    ✗ All requests failed" -Color $script:ColorError
        return $null
    }

    $responseTimes = $successfulResults | ForEach-Object { $_.ResponseTimeMs }
    $sortedTimes = $responseTimes | Sort-Object

    $stats = @{
        EndpointName = $EndpointName
        IsAsync = $IsAsync
        TotalRequests = $Iterations
        SuccessCount = $successCount
        ErrorCount = $errorCount
        SuccessRate = [Math]::Round(($successCount / $Iterations) * 100, 2)
        MinMs = ($sortedTimes | Measure-Object -Minimum).Minimum
        MaxMs = ($sortedTimes | Measure-Object -Maximum).Maximum
        AvgMs = [Math]::Round(($responseTimes | Measure-Object -Average).Average, 2)
        MedianMs = if ($sortedTimes.Count % 2 -eq 0) {
            [Math]::Round((($sortedTimes[($sortedTimes.Count / 2) - 1] + $sortedTimes[$sortedTimes.Count / 2]) / 2), 2)
        } else {
            $sortedTimes[[Math]::Floor($sortedTimes.Count / 2)]
        }
        P95Ms = $sortedTimes[[Math]::Floor($sortedTimes.Count * 0.95)]
        P99Ms = $sortedTimes[[Math]::Floor($sortedTimes.Count * 0.99)]
        StdDevMs = [Math]::Round([Math]::Sqrt(($responseTimes | ForEach-Object { [Math]::Pow($_ - ($responseTimes | Measure-Object -Average).Average, 2) } | Measure-Object -Average).Average), 2)
        RequestsPerSec = [Math]::Round($successCount / (($responseTimes | Measure-Object -Sum).Sum / 1000), 2)
    }

    # Display results
    $color = Get-PerformanceColor -ResponseTimeMs $stats.AvgMs
    $rating = Get-PerformanceRating -ResponseTimeMs $stats.AvgMs

    Write-ColorOutput "    ✓ Completed: $successCount/$Iterations requests" -Color $script:ColorSuccess
    Write-ColorOutput "    Average: $($stats.AvgMs)ms | Median: $($stats.MedianMs)ms | Rating: $rating" -Color $color
    Write-ColorOutput "    Min: $($stats.MinMs)ms | Max: $($stats.MaxMs)ms | StdDev: $($stats.StdDevMs)ms" -Color "Gray"
    Write-ColorOutput "    P95: $($stats.P95Ms)ms | P99: $($stats.P99Ms)ms" -Color "Gray"
    Write-ColorOutput "    Throughput: $($stats.RequestsPerSec) req/sec" -Color "Gray"

    return $stats
}

#endregion

#region Comparison and Reporting

function Compare-AsyncVsSync {
    param(
        [object]$AsyncResults,
        [object]$SyncResults
    )

    Write-Header "PERFORMANCE COMPARISON"

    if (-not $AsyncResults -or -not $SyncResults) {
        Write-ColorOutput "Unable to compare: Missing results" -Color $script:ColorError
        return
    }

    $improvement = [Math]::Round((($SyncResults.AvgMs - $AsyncResults.AvgMs) / $SyncResults.AvgMs) * 100, 2)
    $throughputIncrease = [Math]::Round((($AsyncResults.RequestsPerSec - $SyncResults.RequestsPerSec) / $SyncResults.RequestsPerSec) * 100, 2)

    Write-ColorOutput "Endpoint Comparison:" -Color $script:ColorInfo
    Write-ColorOutput "  Async:  $($AsyncResults.EndpointName)" -Color "Gray"
    Write-ColorOutput "  Sync:   $($SyncResults.EndpointName)" -Color "Gray"
    Write-ColorOutput ""

    # Response Time Comparison
    Write-ColorOutput "Response Time (Average):" -Color $script:ColorInfo
    Write-ColorOutput "  Async:  $($AsyncResults.AvgMs)ms" -Color (Get-PerformanceColor -ResponseTimeMs $AsyncResults.AvgMs)
    Write-ColorOutput "  Sync:   $($SyncResults.AvgMs)ms" -Color (Get-PerformanceColor -ResponseTimeMs $SyncResults.AvgMs)

    if ($improvement -gt 0) {
        Write-ColorOutput "  Improvement: $improvement% faster with async" -Color $script:ColorSuccess
    } elseif ($improvement -lt 0) {
        Write-ColorOutput "  Regression: $([Math]::Abs($improvement))% slower with async" -Color $script:ColorWarning
    } else {
        Write-ColorOutput "  No significant difference" -Color "Gray"
    }

    Write-ColorOutput ""

    # Throughput Comparison
    Write-ColorOutput "Throughput:" -Color $script:ColorInfo
    Write-ColorOutput "  Async:  $($AsyncResults.RequestsPerSec) req/sec" -Color (Get-PerformanceColor -ResponseTimeMs $AsyncResults.AvgMs)
    Write-ColorOutput "  Sync:   $($SyncResults.RequestsPerSec) req/sec" -Color (Get-PerformanceColor -ResponseTimeMs $SyncResults.AvgMs)

    if ($throughputIncrease -gt 0) {
        Write-ColorOutput "  Improvement: $throughputIncrease% higher throughput with async" -Color $script:ColorSuccess
    } elseif ($throughputIncrease -lt 0) {
        Write-ColorOutput "  Regression: $([Math]::Abs($throughputIncrease))% lower throughput with async" -Color $script:ColorWarning
    }

    Write-ColorOutput ""

    # Percentile Comparison
    Write-ColorOutput "Percentiles:" -Color $script:ColorInfo
    Write-ColorOutput "  P95  - Async: $($AsyncResults.P95Ms)ms | Sync: $($SyncResults.P95Ms)ms" -Color "Gray"
    Write-ColorOutput "  P99  - Async: $($AsyncResults.P99Ms)ms | Sync: $($SyncResults.P99Ms)ms" -Color "Gray"

    Write-ColorOutput ""

    # Recommendations
    Write-SectionHeader "RECOMMENDATIONS"

    if ($improvement -ge 20) {
        Write-ColorOutput "  ✓ Async implementation shows significant performance improvement" -Color $script:ColorSuccess
        Write-ColorOutput "    Recommended: Prioritize async/await conversion for this endpoint" -Color $script:ColorSuccess
    } elseif ($improvement -ge 10) {
        Write-ColorOutput "  ✓ Async implementation shows moderate performance improvement" -Color $script:ColorSuccess
        Write-ColorOutput "    Recommended: Convert to async/await during regular maintenance" -Color $script:ColorSuccess
    } elseif ($improvement -ge 0) {
        Write-ColorOutput "  ~ Async implementation shows minimal performance improvement" -Color $script:ColorWarning
        Write-ColorOutput "    Recommended: Convert to async/await for scalability, not performance" -Color $script:ColorWarning
    } else {
        Write-ColorOutput "  ⚠ Async implementation is slower than sync" -Color $script:ColorWarning
        Write-ColorOutput "    Investigate: Potential sync-over-async patterns or blocking calls" -Color $script:ColorWarning
    }
}

function Export-ResultsToCsv {
    param(
        [array]$Results,
        [string]$OutputPath
    )

    Write-SectionHeader "Exporting Results to CSV"

    try {
        $Results | Export-Csv -Path $OutputPath -NoTypeInformation
        Write-ColorOutput "  ✓ Results exported to: $OutputPath" -Color $script:ColorSuccess
    }
    catch {
        Write-ColorOutput "  ✗ Failed to export CSV: $($_.Exception.Message)" -Color $script:ColorError
    }
}

#endregion

#region Main Execution

function Start-Benchmark {
    Write-Header "SOLOMANAGER API PERFORMANCE BENCHMARK"

    Write-ColorOutput "Configuration:" -Color $script:ColorInfo
    Write-ColorOutput "  API Base URL: $ApiBaseUrl" -Color "Gray"
    Write-ColorOutput "  Username: $Username" -Color "Gray"
    Write-ColorOutput "  Iterations: $Iterations" -Color "Gray"
    Write-ColorOutput "  Concurrent Requests: $ConcurrentRequests" -Color "Gray"
    Write-ColorOutput ""

    # Authenticate
    $script:JwtToken = Get-JwtToken -BaseUrl $ApiBaseUrl -Username $Username -Password $Password

    if (-not $script:JwtToken) {
        Write-ColorOutput "`nAuthentication failed. Exiting." -Color $script:ColorError
        return
    }

    # Define test endpoints (customize based on your API)
    $endpoints = @(
        @{
            Name = "GET Users (Async)"
            Url = "$ApiBaseUrl/api/users"
            Method = "GET"
            IsAsync = $true
        },
        @{
            Name = "GET Users (Sync)"
            Url = "$ApiBaseUrl/api/users/sync"
            Method = "GET"
            IsAsync = $false
        },
        @{
            Name = "GET Projects (Async)"
            Url = "$ApiBaseUrl/api/projects"
            Method = "GET"
            IsAsync = $true
        },
        @{
            Name = "GET Projects (Sync)"
            Url = "$ApiBaseUrl/api/projects/sync"
            Method = "GET"
            IsAsync = $false
        }
    )

    # Run benchmarks
    Write-Header "RUNNING BENCHMARKS"

    foreach ($endpoint in $endpoints) {
        $result = Measure-EndpointPerformance `
            -EndpointName $endpoint.Name `
            -Url $endpoint.Url `
            -Token $script:JwtToken `
            -Iterations $Iterations `
            -ConcurrentRequests $ConcurrentRequests `
            -Method $endpoint.Method `
            -IsAsync $endpoint.IsAsync

        if ($result) {
            $script:BenchmarkResults += $result
        }
    }

    # Compare async vs sync for same endpoints
    if ($script:BenchmarkResults.Count -ge 2) {
        $asyncUsers = $script:BenchmarkResults | Where-Object { $_.EndpointName -like "*Users*Async*" }
        $syncUsers = $script:BenchmarkResults | Where-Object { $_.EndpointName -like "*Users*Sync*" }

        if ($asyncUsers -and $syncUsers) {
            Compare-AsyncVsSync -AsyncResults $asyncUsers -SyncResults $syncUsers
        }

        $asyncProjects = $script:BenchmarkResults | Where-Object { $_.EndpointName -like "*Projects*Async*" }
        $syncProjects = $script:BenchmarkResults | Where-Object { $_.EndpointName -like "*Projects*Sync*" }

        if ($asyncProjects -and $syncProjects) {
            Compare-AsyncVsSync -AsyncResults $asyncProjects -SyncResults $syncProjects
        }
    }

    # Export to CSV if requested
    if ($ExportCsv) {
        Export-ResultsToCsv -Results $script:BenchmarkResults -OutputPath $OutputPath
    }

    Write-Header "BENCHMARK COMPLETE"
    Write-ColorOutput "Total endpoints tested: $($script:BenchmarkResults.Count)" -Color $script:ColorInfo
    Write-ColorOutput ""
}

# Execute benchmark
Start-Benchmark

#endregion
