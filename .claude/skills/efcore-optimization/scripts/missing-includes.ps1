<#
.SYNOPSIS
    Detects LINQ queries with potential N+1 problems in SoloManager codebase

.DESCRIPTION
    This script scans C# files for LINQ queries that access navigation properties
    without using .Include() or .ThenInclude(), which causes N+1 query problems.

    Identifies:
    - Missing .Include() for navigation properties
    - Lazy loading in loops
    - ToList() followed by property access
    - Select projections that could benefit from includes

.PARAMETER Path
    Root directory to scan (default: current directory)

.PARAMETER FilePattern
    File pattern to match (default: *.cs)

.PARAMETER ExcludePatterns
    Patterns to exclude (default: bin, obj, node_modules, .git)

.PARAMETER MinSeverity
    Minimum severity to report (Critical, High, Medium, Low)

.PARAMETER ExportCsv
    Export results to CSV file

.PARAMETER OutputPath
    Path for CSV export (default: ./n1-issues.csv)

.PARAMETER ShowContext
    Show code context around detected issues

.PARAMETER GroupByFile
    Group results by file instead of severity

.EXAMPLE
    .\missing-includes.ps1 -Path "C:\SoloManager\Rogue.API" -MinSeverity High

.EXAMPLE
    .\missing-includes.ps1 -ShowContext -ExportCsv -OutputPath "n1-report.csv"

.NOTES
    Author: SoloManager Development Team
    Version: 1.0.0
    Last Updated: 2025-11-18
    Requires: PowerShell 7.0+
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Path = ".",

    [Parameter(Mandatory = $false)]
    [string]$FilePattern = "*.cs",

    [Parameter(Mandatory = $false)]
    [string[]]$ExcludePatterns = @("bin", "obj", "node_modules", ".git", "Migrations"),

    [Parameter(Mandatory = $false)]
    [ValidateSet("Critical", "High", "Medium", "Low")]
    [string]$MinSeverity = "Low",

    [Parameter(Mandatory = $false)]
    [switch]$ExportCsv,

    [Parameter(Mandatory = $false)]
    [string]$OutputPath = ".\n1-issues.csv",

    [Parameter(Mandatory = $false)]
    [switch]$ShowContext,

    [Parameter(Mandatory = $false)]
    [switch]$GroupByFile
)

#Requires -Version 7.0

# Color codes
$script:ColorCritical = "Red"
$script:ColorHigh = "DarkRed"
$script:ColorMedium = "Yellow"
$script:ColorLow = "Gray"
$script:ColorSuccess = "Green"
$script:ColorInfo = "Cyan"
$script:ColorHeader = "Magenta"

# Severity levels
$script:SeverityLevels = @{
    "Critical" = 4
    "High" = 3
    "Medium" = 2
    "Low" = 1
}

# Results storage
$script:Issues = @()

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

function Get-SeverityColor {
    param([string]$Severity)

    switch ($Severity) {
        "Critical" { return $script:ColorCritical }
        "High" { return $script:ColorHigh }
        "Medium" { return $script:ColorMedium }
        "Low" { return $script:ColorLow }
        default { return "White" }
    }
}

function Test-ShouldInclude {
    param([string]$Severity)

    $minLevel = $script:SeverityLevels[$MinSeverity]
    $currentLevel = $script:SeverityLevels[$Severity]

    return $currentLevel -ge $minLevel
}

#endregion

#region Pattern Detection

# Define N+1 detection patterns
$script:Patterns = @(
    # CRITICAL: ToList() followed by navigation property access in loop
    @{
        Name = "ToList with navigation property in foreach"
        Severity = "Critical"
        Pattern = '\.ToList\(\).*?foreach\s*\([^)]+\)\s*\{[^}]*?\.\w+\.\w+'
        Description = "Query materialized with ToList(), then navigation properties accessed in loop"
        Example = "var users = db.Users.ToList(); foreach (var u in users) { var role = u.Role.Name; }"
        Fix = "Use .Include(u => u.Role) before ToList()"
    },

    # CRITICAL: ToListAsync() followed by navigation property access
    @{
        Name = "ToListAsync with navigation property in foreach"
        Severity = "Critical"
        Pattern = '\.ToListAsync\(\).*?foreach\s*\([^)]+\)\s*\{[^}]*?\.\w+\.\w+'
        Description = "Async query materialized, then navigation properties accessed in loop"
        Example = "var users = await db.Users.ToListAsync(); foreach (var u in users) { var role = u.Role.Name; }"
        Fix = "Use .Include(u => u.Role) before ToListAsync()"
    },

    # HIGH: Where clause without Include
    @{
        Name = "Where without Include"
        Severity = "High"
        Pattern = '\.Where\([^)]+\)(?!.*\.Include)'
        Description = "Filtering query without eager loading navigation properties"
        Example = "db.Users.Where(u => u.IsActive)"
        Fix = "Add .Include(u => u.Role) if navigation properties are accessed later"
    },

    # HIGH: FirstOrDefault without Include
    @{
        Name = "FirstOrDefault without Include"
        Severity = "High"
        Pattern = '\.FirstOrDefault\([^)]*\)(?!.*\.Include)'
        Description = "Single entity query without eager loading"
        Example = "db.Users.FirstOrDefault(u => u.Id == id)"
        Fix = "Add .Include(u => u.Role) before FirstOrDefault if needed"
    },

    # HIGH: FirstOrDefaultAsync without Include
    @{
        Name = "FirstOrDefaultAsync without Include"
        Severity = "High"
        Pattern = '\.FirstOrDefaultAsync\([^)]*\)(?!.*\.Include)'
        Description = "Async single entity query without eager loading"
        Example = "await db.Users.FirstOrDefaultAsync(u => u.Id == id)"
        Fix = "Add .Include(u => u.Role) before FirstOrDefaultAsync if needed"
    },

    # MEDIUM: Select projection without navigation properties
    @{
        Name = "Select with navigation property access"
        Severity = "Medium"
        Pattern = '\.Select\([^)]*=>\s*new[^{]*\{[^}]*\.\w+\.\w+'
        Description = "Projection accessing navigation properties (may cause N+1)"
        Example = "db.Users.Select(u => new { u.Name, RoleName = u.Role.Name })"
        Fix = "Add .Include(u => u.Role) or use Join for better performance"
    },

    # MEDIUM: Any() with navigation property
    @{
        Name = "Any with navigation property"
        Severity = "Medium"
        Pattern = '\.Any\([^)]*\.\w+\.\w+'
        Description = "Existence check with navigation property access"
        Example = "db.Users.Any(u => u.Role.Name == 'Admin')"
        Fix = "Use Include or rewrite as Join"
    },

    # MEDIUM: Count() with navigation property
    @{
        Name = "Count with navigation property"
        Severity = "Medium"
        Pattern = '\.Count\([^)]*\.\w+\.\w+'
        Description = "Count with navigation property filter"
        Example = "db.Users.Count(u => u.Role.Name == 'Admin')"
        Fix = "Use Include or rewrite as Join"
    },

    # LOW: OrderBy with navigation property
    @{
        Name = "OrderBy with navigation property"
        Severity = "Low"
        Pattern = '\.OrderBy\([^)]*\.\w+\.\w+'
        Description = "Sorting by navigation property without Include"
        Example = "db.Users.OrderBy(u => u.Role.Name)"
        Fix = "Add .Include(u => u.Role) for better performance"
    },

    # LOW: Single/SingleOrDefault without Include
    @{
        Name = "Single/SingleOrDefault without Include"
        Severity = "Low"
        Pattern = '\.(Single|SingleOrDefault)\([^)]*\)(?!.*\.Include)'
        Description = "Single entity query without eager loading"
        Example = "db.Users.Single(u => u.Id == id)"
        Fix = "Add .Include() if navigation properties will be accessed"
    }
)

function Find-N1Issues {
    param(
        [string]$FilePath,
        [string]$Content
    )

    $fileIssues = @()
    $lines = $Content -split "`n"

    foreach ($pattern in $script:Patterns) {
        if (-not (Test-ShouldInclude -Severity $pattern.Severity)) {
            continue
        }

        # Find all matches in file
        $matches = [regex]::Matches($Content, $pattern.Pattern, [System.Text.RegularExpressions.RegexOptions]::Singleline)

        foreach ($match in $matches) {
            # Find line number
            $lineNumber = 1
            $position = 0
            foreach ($line in $lines) {
                $position += $line.Length + 1
                if ($position -ge $match.Index) {
                    break
                }
                $lineNumber++
            }

            # Get context lines
            $contextBefore = if ($lineNumber -gt 1) { $lines[$lineNumber - 2] } else { "" }
            $contextLine = $lines[$lineNumber - 1]
            $contextAfter = if ($lineNumber -lt $lines.Count) { $lines[$lineNumber] } else { "" }

            $issue = [PSCustomObject]@{
                File = $FilePath
                LineNumber = $lineNumber
                Severity = $pattern.Severity
                IssueType = $pattern.Name
                Description = $pattern.Description
                CodeSnippet = $match.Value.Trim()
                ContextBefore = $contextBefore.Trim()
                ContextLine = $contextLine.Trim()
                ContextAfter = $contextAfter.Trim()
                Example = $pattern.Example
                Fix = $pattern.Fix
            }

            $fileIssues += $issue
        }
    }

    return $fileIssues
}

#endregion

#region File Scanning

function Get-CSharpFiles {
    param([string]$RootPath)

    Write-SectionHeader "Scanning for C# Files"

    $files = Get-ChildItem -Path $RootPath -Filter $FilePattern -Recurse -File |
        Where-Object {
            $exclude = $false
            foreach ($pattern in $ExcludePatterns) {
                if ($_.FullName -like "*$pattern*") {
                    $exclude = $true
                    break
                }
            }
            -not $exclude
        }

    Write-ColorOutput "  Found $($files.Count) C# files to analyze" -Color $script:ColorInfo
    return $files
}

function Scan-Files {
    param([array]$Files)

    Write-SectionHeader "Analyzing Files for N+1 Issues"

    $progressParams = @{
        Activity = "Scanning for N+1 query patterns"
        Status = "0 / $($Files.Count) files processed"
        PercentComplete = 0
    }
    Write-Progress @progressParams

    $processedCount = 0

    foreach ($file in $Files) {
        $processedCount++
        $percentComplete = [Math]::Round(($processedCount / $Files.Count) * 100)

        Write-Progress -Activity "Scanning for N+1 query patterns" `
            -Status "$processedCount / $($Files.Count) files processed - $($file.Name)" `
            -PercentComplete $percentComplete

        try {
            $content = Get-Content -Path $file.FullName -Raw -ErrorAction Stop
            $fileIssues = Find-N1Issues -FilePath $file.FullName -Content $content

            if ($fileIssues.Count -gt 0) {
                $script:Issues += $fileIssues
                Write-ColorOutput "    $($file.Name): Found $($fileIssues.Count) potential issues" -Color $script:ColorMedium
            }
        }
        catch {
            Write-ColorOutput "    Error reading $($file.Name): $($_.Exception.Message)" -Color $script:ColorCritical
        }
    }

    Write-Progress -Activity "Scanning for N+1 query patterns" -Completed
}

#endregion

#region Reporting

function Show-IssueSummary {
    Write-Header "N+1 QUERY DETECTION SUMMARY"

    if ($script:Issues.Count -eq 0) {
        Write-ColorOutput "  ✓ No N+1 issues detected!" -Color $script:ColorSuccess
        return
    }

    # Group by severity
    $bySeverity = $script:Issues | Group-Object -Property Severity

    Write-ColorOutput "Total Issues Found: $($script:Issues.Count)" -Color $script:ColorInfo
    Write-ColorOutput ""

    foreach ($group in ($bySeverity | Sort-Object { $script:SeverityLevels[$_.Name] } -Descending)) {
        $color = Get-SeverityColor -Severity $group.Name
        $percentage = [Math]::Round(($group.Count / $script:Issues.Count) * 100, 1)
        Write-ColorOutput "  $($group.Name): $($group.Count) issues ($percentage%)" -Color $color
    }

    Write-ColorOutput ""

    # Group by file
    $byFile = $script:Issues | Group-Object -Property File | Sort-Object Count -Descending | Select-Object -First 10

    Write-ColorOutput "Top 10 Files with Most Issues:" -Color $script:ColorInfo
    foreach ($fileGroup in $byFile) {
        $fileName = Split-Path -Leaf $fileGroup.Name
        Write-ColorOutput "  $fileName: $($fileGroup.Count) issues" -Color $script:ColorMedium
    }
}

function Show-DetailedIssues {
    Write-Header "DETAILED ISSUE REPORT"

    if ($GroupByFile) {
        Show-IssuesByFile
    } else {
        Show-IssuesBySeverity
    }
}

function Show-IssuesBySeverity {
    $sortedIssues = $script:Issues | Sort-Object { $script:SeverityLevels[$_.Severity] }, File, LineNumber -Descending

    $currentSeverity = $null

    foreach ($issue in $sortedIssues) {
        if ($issue.Severity -ne $currentSeverity) {
            $currentSeverity = $issue.Severity
            Write-SectionHeader "$currentSeverity Severity Issues"
        }

        Show-Issue -Issue $issue
    }
}

function Show-IssuesByFile {
    $byFile = $script:Issues | Group-Object -Property File | Sort-Object Name

    foreach ($fileGroup in $byFile) {
        Write-SectionHeader "File: $($fileGroup.Name)"

        foreach ($issue in ($fileGroup.Group | Sort-Object LineNumber)) {
            Show-Issue -Issue $issue -SkipFileName
        }
    }
}

function Show-Issue {
    param(
        [object]$Issue,
        [switch]$SkipFileName
    )

    $color = Get-SeverityColor -Severity $Issue.Severity

    if (-not $SkipFileName) {
        Write-ColorOutput "`n  File: $($Issue.File)" -Color "Gray"
    }

    Write-ColorOutput "  Line $($Issue.LineNumber): " -Color "Gray" -NoNewline
    Write-ColorOutput "[$($Issue.Severity)] $($Issue.IssueType)" -Color $color
    Write-ColorOutput "    Description: $($Issue.Description)" -Color "Gray"

    if ($ShowContext) {
        Write-ColorOutput "`n    Code Context:" -Color $script:ColorInfo
        if ($Issue.ContextBefore) {
            Write-ColorOutput "      $($Issue.ContextBefore)" -Color "DarkGray"
        }
        Write-ColorOutput "    → $($Issue.ContextLine)" -Color $color
        if ($Issue.ContextAfter) {
            Write-ColorOutput "      $($Issue.ContextAfter)" -Color "DarkGray"
        }
    }

    Write-ColorOutput "    Detected Pattern: $($Issue.CodeSnippet)" -Color "Gray"
    Write-ColorOutput "    Fix: $($Issue.Fix)" -Color $script:ColorSuccess
    Write-ColorOutput ""
}

function Export-IssuesToCsv {
    param([string]$OutputPath)

    Write-SectionHeader "Exporting Results to CSV"

    try {
        $exportData = $script:Issues | Select-Object File, LineNumber, Severity, IssueType, Description, CodeSnippet, Fix
        $exportData | Export-Csv -Path $OutputPath -NoTypeInformation
        Write-ColorOutput "  ✓ Results exported to: $OutputPath" -Color $script:ColorSuccess
    }
    catch {
        Write-ColorOutput "  ✗ Failed to export CSV: $($_.Exception.Message)" -Color $script:ColorCritical
    }
}

#endregion

#region Main Execution

function Start-Analysis {
    Write-Header "SOLOMANAGER N+1 QUERY DETECTION"

    Write-ColorOutput "Configuration:" -Color $script:ColorInfo
    Write-ColorOutput "  Scan Path: $Path" -Color "Gray"
    Write-ColorOutput "  File Pattern: $FilePattern" -Color "Gray"
    Write-ColorOutput "  Minimum Severity: $MinSeverity" -Color "Gray"
    Write-ColorOutput "  Show Context: $ShowContext" -Color "Gray"
    Write-ColorOutput ""

    # Get files
    $files = Get-CSharpFiles -RootPath $Path

    if ($files.Count -eq 0) {
        Write-ColorOutput "No C# files found to analyze. Exiting." -Color $script:ColorMedium
        return
    }

    # Scan files
    Scan-Files -Files $files

    # Show results
    Show-IssueSummary

    if ($script:Issues.Count -gt 0) {
        Show-DetailedIssues

        # Export if requested
        if ($ExportCsv) {
            Export-IssuesToCsv -OutputPath $OutputPath
        }
    }

    Write-Header "ANALYSIS COMPLETE"
    Write-ColorOutput "Files scanned: $($files.Count)" -Color $script:ColorInfo
    Write-ColorOutput "Issues found: $($script:Issues.Count)" -Color $script:ColorInfo
    Write-ColorOutput ""
}

# Execute analysis
Start-Analysis

#endregion
