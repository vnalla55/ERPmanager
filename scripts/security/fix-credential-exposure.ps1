# Security Remediation Script
# Fixes critical credential exposure issues identified in security audit 2025-11-17
#
# IMPORTANT: Review this script before running
# This script will modify .gitignore and remove tracked files from git

param(
    [switch]$DryRun = $false,
    [switch]$Force = $false
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Security Remediation Script" -ForegroundColor Cyan
Write-Host "Date: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Change to repository root
$repoRoot = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
Set-Location $repoRoot

Write-Host "[INFO] Repository: $repoRoot" -ForegroundColor Green
Write-Host ""

# Step 1: Verify current status
Write-Host "[STEP 1] Verifying current git status..." -ForegroundColor Yellow
$gitStatus = git status --porcelain
Write-Host "Current uncommitted changes:" -ForegroundColor White
$gitStatus | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }
Write-Host ""

# Step 2: Check if sensitive files are tracked
Write-Host "[STEP 2] Checking for tracked sensitive files..." -ForegroundColor Yellow
$trackedSensitiveFiles = @(
    "solomanager.mcp.json",
    ".claude/settings.local.json"
)

$filesToRemove = @()
foreach ($file in $trackedSensitiveFiles) {
    $isTracked = git ls-files | Select-String -Pattern "^$([regex]::Escape($file))$" -Quiet
    if ($isTracked) {
        Write-Host "  [FOUND] $file is tracked in git" -ForegroundColor Red
        $filesToRemove += $file
    } else {
        Write-Host "  [SAFE] $file is not tracked" -ForegroundColor Green
    }
}
Write-Host ""

# Step 3: Update .gitignore
Write-Host "[STEP 3] Updating .gitignore..." -ForegroundColor Yellow
$gitignorePath = Join-Path $repoRoot ".gitignore"
$gitignoreContent = Get-Content $gitignorePath -Raw

$missingPatterns = @(
    "*.mcp.json",
    "!*.mcp.example.json",
    ".claude/settings.local.json",
    "appsettings.Development.json",
    "appsettings.Staging.json",
    "appsettings.Production.json"
)

$needsUpdate = $false
foreach ($pattern in $missingPatterns) {
    if (-not $gitignoreContent.Contains($pattern)) {
        Write-Host "  [MISSING] Pattern not in .gitignore: $pattern" -ForegroundColor Red
        $needsUpdate = $true
    } else {
        Write-Host "  [EXISTS] Pattern already in .gitignore: $pattern" -ForegroundColor Green
    }
}

if ($needsUpdate -and -not $DryRun) {
    Write-Host ""
    Write-Host "[ACTION] Adding missing patterns to .gitignore..." -ForegroundColor Cyan

    # Add section header if not exists
    if (-not $gitignoreContent.Contains("# MCP Configuration Files")) {
        $gitignoreContent += "`n# MCP Configuration Files (SECURITY: Never commit credentials)`n"
    }

    foreach ($pattern in $missingPatterns) {
        if (-not $gitignoreContent.Contains($pattern)) {
            $gitignoreContent += "$pattern`n"
            Write-Host "  [ADDED] $pattern" -ForegroundColor Green
        }
    }

    Set-Content -Path $gitignorePath -Value $gitignoreContent
    Write-Host "[SUCCESS] .gitignore updated" -ForegroundColor Green
} elseif ($DryRun) {
    Write-Host "[DRY-RUN] Would update .gitignore with missing patterns" -ForegroundColor Yellow
}
Write-Host ""

# Step 4: Remove tracked sensitive files
if ($filesToRemove.Count -gt 0) {
    Write-Host "[STEP 4] Removing tracked sensitive files from git..." -ForegroundColor Yellow

    foreach ($file in $filesToRemove) {
        if (-not $DryRun) {
            Write-Host "  [ACTION] Removing $file from git tracking..." -ForegroundColor Cyan
            git rm --cached $file 2>&1 | Out-Null
            Write-Host "  [SUCCESS] $file removed from tracking (file preserved locally)" -ForegroundColor Green
        } else {
            Write-Host "  [DRY-RUN] Would run: git rm --cached $file" -ForegroundColor Yellow
        }
    }
    Write-Host ""
} else {
    Write-Host "[STEP 4] No sensitive files tracked - skipping" -ForegroundColor Green
    Write-Host ""
}

# Step 5: Create example files
Write-Host "[STEP 5] Creating example configuration files..." -ForegroundColor Yellow

# Create solomanager.mcp.example.json
$mcpExamplePath = Join-Path $repoRoot "solomanager.mcp.example.json"
if (-not (Test-Path $mcpExamplePath) -and -not $DryRun) {
    $mcpExample = @"
{
  "servers": {
    "MSSQL MCP": {
      "command": "C:\\Path\\To\\MssqlMcp.exe",
      "type": "stdio",
      "env": {
        "CONNECTION_STRING": "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true"
      }
    }
  }
}
"@
    Set-Content -Path $mcpExamplePath -Value $mcpExample
    Write-Host "  [CREATED] solomanager.mcp.example.json" -ForegroundColor Green
} elseif ($DryRun) {
    Write-Host "  [DRY-RUN] Would create solomanager.mcp.example.json" -ForegroundColor Yellow
} else {
    Write-Host "  [EXISTS] solomanager.mcp.example.json already exists" -ForegroundColor Green
}

# Create .claude/settings.example.json
$claudeExamplePath = Join-Path $repoRoot ".claude\settings.example.json"
if (-not (Test-Path $claudeExamplePath) -and -not $DryRun) {
    New-Item -Path (Split-Path $claudeExamplePath) -ItemType Directory -Force | Out-Null

    $claudeExample = @"
{
  "permissions": {
    "allow": [
      "Bash(git add:*)",
      "Bash(git commit:*)",
      "Bash(git push:*)",
      "Bash(cd:*)",
      "Bash(dotnet --version:*)",
      "Bash(dotnet tool list:*)",
      "mcp__filesystem__list_directory",
      "mcp__sequential-thinking__sequentialthinking"
    ],
    "deny": [],
    "ask": []
  },
  "enabledMcpjsonServers": [
    "sequential-thinking",
    "constructflo-gemini",
    "mssql",
    "filesystem",
    "memory",
    "playwright",
    "QuickBooks Online",
    "telerik-aspnetcorehtml-assistant",
    "telerik-aspnetcoretag-assistant"
  ]
}
"@
    Set-Content -Path $claudeExamplePath -Value $claudeExample
    Write-Host "  [CREATED] .claude/settings.example.json" -ForegroundColor Green
} elseif ($DryRun) {
    Write-Host "  [DRY-RUN] Would create .claude/settings.example.json" -ForegroundColor Yellow
} else {
    Write-Host "  [EXISTS] .claude/settings.example.json already exists" -ForegroundColor Green
}

Write-Host ""

# Step 6: Security verification
Write-Host "[STEP 6] Running security verification..." -ForegroundColor Yellow

# Check for credentials in tracked files
$credentialPatterns = @("1careStar", "krj2Fnj1rs1DB0oyF61nKY1ci09qPlZ7", "solodevuser")
$trackedFiles = git ls-files

$foundCredentials = @()
foreach ($file in $trackedFiles) {
    $content = Get-Content $file -Raw -ErrorAction SilentlyContinue
    if ($content) {
        foreach ($pattern in $credentialPatterns) {
            if ($content -match [regex]::Escape($pattern)) {
                $foundCredentials += "$file contains '$pattern'"
            }
        }
    }
}

if ($foundCredentials.Count -gt 0) {
    Write-Host "  [WARNING] Credentials still found in tracked files:" -ForegroundColor Red
    $foundCredentials | ForEach-Object { Write-Host "    $_" -ForegroundColor Red }
    Write-Host "  [ACTION REQUIRED] Remove credentials from these files and move to .env.local" -ForegroundColor Yellow
} else {
    Write-Host "  [PASS] No obvious credentials found in tracked files" -ForegroundColor Green
}

Write-Host ""

# Summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Remediation Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

if ($DryRun) {
    Write-Host "[DRY-RUN MODE] No changes were made" -ForegroundColor Yellow
    Write-Host "Run script without -DryRun to apply changes" -ForegroundColor Yellow
} else {
    Write-Host "[COMPLETED] Security remediation applied" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "  1. Review changes: git status" -ForegroundColor White
    Write-Host "  2. Commit changes: git commit -m 'security: fix credential exposure'" -ForegroundColor White
    Write-Host "  3. Rotate compromised credentials (database password, JWT secret)" -ForegroundColor White
    Write-Host "  4. Update .env.local with new credentials" -ForegroundColor White
    Write-Host "  5. Review docs/security/SECURITY_AUDIT_2025-11-17.md for full remediation plan" -ForegroundColor White
}

Write-Host ""
Write-Host "For git history redaction, see:" -ForegroundColor Cyan
Write-Host "  docs/security/SECURITY_AUDIT_2025-11-17.md (section: Redact Git History)" -ForegroundColor White
Write-Host ""
