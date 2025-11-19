<#
.SYNOPSIS
    Cleanup duplicate agents from global agent library that conflict with SoloManager-specific agents.

.DESCRIPTION
    Scans global agent directory (~/.claude/agents/) for agents that duplicate SoloManager-specific
    functionality. Provides safe deletion with backup and detailed logging.

.PARAMETER DryRun
    If specified, only lists duplicates without deleting (default: $true)

.PARAMETER Force
    Skip confirmation prompts (requires -DryRun:$false)

.EXAMPLE
    .\cleanup-duplicate-agents.ps1
    # Dry-run mode: Lists duplicates without deleting

.EXAMPLE
    .\cleanup-duplicate-agents.ps1 -DryRun:$false
    # Interactive mode: Shows duplicates and prompts for deletion

.EXAMPLE
    .\cleanup-duplicate-agents.ps1 -DryRun:$false -Force
    # Automatic deletion without confirmation (use with caution)

.NOTES
    File Name      : cleanup-duplicate-agents.ps1
    Author         : Stephen Baltazar
    Prerequisite   : PowerShell 5.1 or higher
    Created        : 2025-11-19
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory=$false)]
    [switch]$DryRun = $true,

    [Parameter(Mandatory=$false)]
    [switch]$Force = $false
)

# Script configuration
$ErrorActionPreference = "Stop"
$globalAgentPath = "C:\Users\Stephen Baltazar\.claude\agents"
$archivePath = "C:\Users\Stephen Baltazar\.claude\.archive\agents"
$logFile = "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\logs\agent-cleanup-$(Get-Date -Format 'yyyy-MM-dd-HHmmss').log"

# Ensure log directory exists
$logDir = Split-Path $logFile -Parent
if (-not (Test-Path $logDir)) {
    New-Item -ItemType Directory -Path $logDir -Force | Out-Null
}

# SoloManager-specific agents (project-specific, should NOT be in global library)
$soloManagerAgents = @(
    "construction-domain-expert.md",
    "efcore-migration-specialist.md",
    "hangfire-specialist.md",
    "sql-server-optimizer.md",
    "telerik-ui-specialist.md",
    "aspnet-mvc-specialist.md",
    "dotnet-core-specialist.md",
    "api-resilience-specialist.md",
    "dotnet-async-specialist.md"
)

# Additional agents to check for overlap (technology-specific that may duplicate)
$potentialDuplicates = @{
    "entity-framework-specialist.md" = "Overlaps with efcore-migration-specialist"
    "ef-core-specialist.md" = "Overlaps with efcore-migration-specialist"
    "background-job-specialist.md" = "Overlaps with hangfire-specialist"
    "job-queue-specialist.md" = "Overlaps with hangfire-specialist"
    "sql-specialist.md" = "Overlaps with sql-server-optimizer"
    "database-optimizer.md" = "Overlaps with sql-server-optimizer"
    "ui-component-specialist.md" = "Overlaps with telerik-ui-specialist"
    "asp-net-specialist.md" = "Overlaps with aspnet-mvc-specialist"
    "dotnet-specialist.md" = "Overlaps with dotnet-core-specialist"
    "csharp-specialist.md" = "May overlap with dotnet-core-specialist"
    "api-specialist.md" = "Overlaps with api-resilience-specialist"
    "async-specialist.md" = "Overlaps with dotnet-async-specialist"
}

# Logging function
function Write-Log {
    param(
        [Parameter(Mandatory=$true)]
        [string]$Message,

        [Parameter(Mandatory=$false)]
        [ValidateSet('Info', 'Success', 'Warning', 'Error')]
        [string]$Level = 'Info'
    )

    $timestamp = Get-Date -Format 'yyyy-MM-dd HH:mm:ss'
    $logMessage = "[$timestamp] [$Level] $Message"

    # Console output with colors
    switch ($Level) {
        'Success' { Write-Host $logMessage -ForegroundColor Green }
        'Warning' { Write-Host $logMessage -ForegroundColor Yellow }
        'Error'   { Write-Host $logMessage -ForegroundColor Red }
        default   { Write-Host $logMessage }
    }

    # File output
    Add-Content -Path $logFile -Value $logMessage
}

# Banner
function Show-Banner {
    Write-Host "`n========================================" -ForegroundColor Cyan
    Write-Host "  SoloManager Agent Cleanup Utility" -ForegroundColor Cyan
    Write-Host "========================================`n" -ForegroundColor Cyan
}

# Check if global agent directory exists
function Test-GlobalAgentDirectory {
    if (-not (Test-Path $globalAgentPath)) {
        Write-Log "Global agent directory not found: $globalAgentPath" -Level Error
        Write-Log "Nothing to clean up." -Level Warning
        return $false
    }
    return $true
}

# Scan for duplicate agents
function Get-DuplicateAgents {
    Write-Log "Scanning global agent directory: $globalAgentPath" -Level Info

    $duplicates = @{
        'Exact' = @()
        'Potential' = @()
    }

    # Check for exact SoloManager agent names
    foreach ($agentFile in $soloManagerAgents) {
        $agentPath = Join-Path $globalAgentPath $agentFile
        if (Test-Path $agentPath) {
            $duplicates['Exact'] += @{
                'Path' = $agentPath
                'Name' = $agentFile
                'Reason' = "SoloManager-specific agent (belongs in project directory)"
            }
        }
    }

    # Check for potential overlapping agents
    foreach ($agentFile in $potentialDuplicates.Keys) {
        $agentPath = Join-Path $globalAgentPath $agentFile
        if (Test-Path $agentPath) {
            $duplicates['Potential'] += @{
                'Path' = $agentPath
                'Name' = $agentFile
                'Reason' = $potentialDuplicates[$agentFile]
            }
        }
    }

    return $duplicates
}

# Display duplicates
function Show-Duplicates {
    param(
        [Parameter(Mandatory=$true)]
        [hashtable]$Duplicates
    )

    $exactCount = $Duplicates['Exact'].Count
    $potentialCount = $Duplicates['Potential'].Count
    $totalCount = $exactCount + $potentialCount

    Write-Host "`n========================================" -ForegroundColor Yellow
    Write-Host "  Duplicate Agent Analysis" -ForegroundColor Yellow
    Write-Host "========================================`n" -ForegroundColor Yellow

    if ($exactCount -eq 0 -and $potentialCount -eq 0) {
        Write-Log "No duplicate agents found. Global library is clean." -Level Success
        return $false
    }

    # Show exact duplicates
    if ($exactCount -gt 0) {
        Write-Host "EXACT DUPLICATES (Recommended: DELETE):" -ForegroundColor Red
        Write-Host "These agents are SoloManager-specific and should NOT be in global library.`n" -ForegroundColor Yellow

        foreach ($agent in $Duplicates['Exact']) {
            Write-Host "  [X] $($agent.Name)" -ForegroundColor Red
            Write-Host "      Path: $($agent.Path)" -ForegroundColor Gray
            Write-Host "      Reason: $($agent.Reason)" -ForegroundColor Gray
            Write-Host ""
        }
    }

    # Show potential duplicates
    if ($potentialCount -gt 0) {
        Write-Host "POTENTIAL DUPLICATES (Recommended: REVIEW):" -ForegroundColor Yellow
        Write-Host "These agents may overlap with SoloManager agents.`n" -ForegroundColor Yellow

        foreach ($agent in $Duplicates['Potential']) {
            Write-Host "  [?] $($agent.Name)" -ForegroundColor Yellow
            Write-Host "      Path: $($agent.Path)" -ForegroundColor Gray
            Write-Host "      Reason: $($agent.Reason)" -ForegroundColor Gray
            Write-Host ""
        }
    }

    Write-Host "----------------------------------------" -ForegroundColor Cyan
    Write-Host "Total duplicates found: $totalCount ($exactCount exact, $potentialCount potential)" -ForegroundColor Cyan
    Write-Host "----------------------------------------`n" -ForegroundColor Cyan

    return $true
}

# Create backup before deletion
function Backup-Agents {
    param(
        [Parameter(Mandatory=$true)]
        [array]$AgentsToBackup
    )

    $backupDate = Get-Date -Format 'yyyy-MM-dd'
    $backupDir = Join-Path $archivePath $backupDate

    if (-not (Test-Path $backupDir)) {
        New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
        Write-Log "Created backup directory: $backupDir" -Level Info
    }

    foreach ($agent in $AgentsToBackup) {
        $destPath = Join-Path $backupDir $agent.Name
        try {
            Copy-Item -Path $agent.Path -Destination $destPath -Force
            Write-Log "Backed up: $($agent.Name) -> $backupDir" -Level Success
        }
        catch {
            Write-Log "Failed to backup $($agent.Name): $_" -Level Error
            throw
        }
    }

    return $backupDir
}

# Delete agents
function Remove-DuplicateAgents {
    param(
        [Parameter(Mandatory=$true)]
        [array]$AgentsToDelete
    )

    $deletedCount = 0
    $failedCount = 0

    foreach ($agent in $AgentsToDelete) {
        try {
            Remove-Item -Path $agent.Path -Force
            Write-Log "Deleted: $($agent.Name)" -Level Success
            $deletedCount++
        }
        catch {
            Write-Log "Failed to delete $($agent.Name): $_" -Level Error
            $failedCount++
        }
    }

    return @{
        'Deleted' = $deletedCount
        'Failed' = $failedCount
    }
}

# Get user confirmation
function Get-UserConfirmation {
    param(
        [Parameter(Mandatory=$true)]
        [hashtable]$Duplicates
    )

    Write-Host "`nWhat would you like to do?" -ForegroundColor Cyan
    Write-Host "  [1] Delete EXACT duplicates only (recommended)" -ForegroundColor Green
    Write-Host "  [2] Delete EXACT + POTENTIAL duplicates (use with caution)" -ForegroundColor Yellow
    Write-Host "  [3] Cancel (no changes)" -ForegroundColor Gray
    Write-Host ""

    $choice = Read-Host "Enter choice [1-3]"

    switch ($choice) {
        '1' {
            return @{
                'Proceed' = $true
                'AgentsToDelete' = $Duplicates['Exact']
            }
        }
        '2' {
            return @{
                'Proceed' = $true
                'AgentsToDelete' = $Duplicates['Exact'] + $Duplicates['Potential']
            }
        }
        '3' {
            return @{
                'Proceed' = $false
                'AgentsToDelete' = @()
            }
        }
        default {
            Write-Log "Invalid choice. Aborting." -Level Warning
            return @{
                'Proceed' = $false
                'AgentsToDelete' = @()
            }
        }
    }
}

# Main execution
function Main {
    try {
        Show-Banner
        Write-Log "Agent Cleanup Utility started" -Level Info
        Write-Log "Mode: $(if ($DryRun) { 'DRY RUN' } else { 'LIVE' })" -Level Info
        Write-Log "Log file: $logFile" -Level Info

        # Validate global agent directory
        if (-not (Test-GlobalAgentDirectory)) {
            return
        }

        # Scan for duplicates
        $duplicates = Get-DuplicateAgents

        # Display results
        $hasDuplicates = Show-Duplicates -Duplicates $duplicates

        if (-not $hasDuplicates) {
            Write-Log "Agent Cleanup Utility completed successfully" -Level Success
            return
        }

        # Dry run mode - exit after displaying
        if ($DryRun) {
            Write-Host "`n[DRY RUN MODE]" -ForegroundColor Yellow
            Write-Host "No changes made. Run with -DryRun:`$false to perform actual deletion.`n" -ForegroundColor Yellow
            Write-Log "Dry run completed - no changes made" -Level Info
            return
        }

        # Interactive mode - get user confirmation
        if (-not $Force) {
            $confirmation = Get-UserConfirmation -Duplicates $duplicates

            if (-not $confirmation.Proceed) {
                Write-Log "User cancelled operation" -Level Warning
                return
            }

            $agentsToDelete = $confirmation.AgentsToDelete
        }
        else {
            # Force mode - delete all exact duplicates
            $agentsToDelete = $duplicates['Exact']
            Write-Log "Force mode: Deleting all exact duplicates" -Level Warning
        }

        if ($agentsToDelete.Count -eq 0) {
            Write-Log "No agents selected for deletion" -Level Warning
            return
        }

        # Create backup
        Write-Host "`nCreating backup..." -ForegroundColor Cyan
        $backupDir = Backup-Agents -AgentsToBackup $agentsToDelete
        Write-Log "Backup created: $backupDir" -Level Success

        # Delete agents
        Write-Host "`nDeleting duplicate agents..." -ForegroundColor Cyan
        $result = Remove-DuplicateAgents -AgentsToDelete $agentsToDelete

        # Summary
        Write-Host "`n========================================" -ForegroundColor Green
        Write-Host "  Cleanup Summary" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "Deleted: $($result.Deleted) agents" -ForegroundColor Green
        Write-Host "Failed: $($result.Failed) agents" -ForegroundColor $(if ($result.Failed -gt 0) { 'Red' } else { 'Green' })
        Write-Host "Backup location: $backupDir" -ForegroundColor Cyan
        Write-Host "Log file: $logFile" -ForegroundColor Cyan
        Write-Host "========================================`n" -ForegroundColor Green

        Write-Log "Agent Cleanup Utility completed successfully" -Level Success
    }
    catch {
        Write-Log "Fatal error: $_" -Level Error
        Write-Log $_.ScriptStackTrace -Level Error
        exit 1
    }
}

# Execute main function
Main
