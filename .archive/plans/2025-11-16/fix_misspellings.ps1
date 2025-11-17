# SoloManager Phase 1.1 - Bulk Misspelling Fix Script
# Fixes: Biling->Billing, Commision->Commission, Attachement->Attachment, Mappping->Mapping

$ErrorActionPreference = "Stop"
$basePath = "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"

# Initialize counters
$stats = @{
    'Biling' = @{ files = 0; occurrences = 0 }
    'Commision' = @{ files = 0; occurrences = 0 }
    'Attachement' = @{ files = 0; occurrences = 0 }
    'Mappping' = @{ files = 0; occurrences = 0 }
}

Write-Host "=== SoloManager Phase 1.1 Misspelling Fix ===" -ForegroundColor Cyan
Write-Host "Starting bulk find/replace operations..." -ForegroundColor Yellow
Write-Host ""

# Function to fix misspellings in a file
function Fix-Misspellings {
    param($filePath)

    $content = Get-Content -Path $filePath -Raw -Encoding UTF8
    $originalContent = $content
    $fileFixed = $false

    # Fix 1: Biling -> Billing
    if ($content -match 'Biling') {
        $matches = ([regex]::Matches($content, 'Biling')).Count
        $content = $content -replace 'Biling', 'Billing'
        $stats['Biling'].files++
        $stats['Biling'].occurrences += $matches
        $fileFixed = $true
    }

    # Fix 2: Commision -> Commission
    if ($content -match 'Commision') {
        $matches = ([regex]::Matches($content, 'Commision')).Count
        $content = $content -replace 'Commision', 'Commission'
        $stats['Commision'].files++
        $stats['Commision'].occurrences += $matches
        $fileFixed = $true
    }

    # Fix 3: Attachement -> Attachment
    if ($content -match 'Attachement') {
        $matches = ([regex]::Matches($content, 'Attachement')).Count
        $content = $content -replace 'Attachement', 'Attachment'
        $stats['Attachement'].files++
        $stats['Attachement'].occurrences += $matches
        $fileFixed = $true
    }

    # Fix 4: Mappping -> Mapping
    if ($content -match 'Mappping') {
        $matches = ([regex]::Matches($content, 'Mappping')).Count
        $content = $content -replace 'Mappping', 'Mapping'
        $stats['Mappping'].files++
        $stats['Mappping'].occurrences += $matches
        $fileFixed = $true
    }

    # Save if changes were made
    if ($fileFixed -and $content -ne $originalContent) {
        Set-Content -Path $filePath -Value $content -Encoding UTF8 -NoNewline
        return $true
    }

    return $false
}

# Get all code files (excluding docs, scripts, migration docs)
$filePatterns = @('*.cs', '*.cshtml', '*.js', '*.html')
$excludePaths = @('docs', 'scripts', 'Migration Documentation', '.archive', 'bin', 'obj', 'node_modules')

$filesToProcess = @()
foreach ($pattern in $filePatterns) {
    $files = Get-ChildItem -Path $basePath -Filter $pattern -Recurse -File | Where-Object {
        $exclude = $false
        foreach ($excludePath in $excludePaths) {
            if ($_.FullName -like "*\$excludePath\*") {
                $exclude = $true
                break
            }
        }
        -not $exclude
    }
    $filesToProcess += $files
}

Write-Host "Found $($filesToProcess.Count) code files to process" -ForegroundColor Green
Write-Host ""

# Process each file
$processedCount = 0
foreach ($file in $filesToProcess) {
    if (Fix-Misspellings -filePath $file.FullName) {
        $processedCount++
        Write-Host "Fixed: $($file.FullName.Replace($basePath, '.'))" -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host "=== Fix Summary ===" -ForegroundColor Cyan
Write-Host "Total files processed: $($filesToProcess.Count)"
Write-Host "Files modified: $processedCount"
Write-Host ""
Write-Host "Misspelling fixes:" -ForegroundColor Yellow
Write-Host "  Biling -> Billing: $($stats['Biling'].occurrences) occurrences in $($stats['Biling'].files) files"
Write-Host "  Commision -> Commission: $($stats['Commision'].occurrences) occurrences in $($stats['Commision'].files) files"
Write-Host "  Attachement -> Attachment: $($stats['Attachement'].occurrences) occurrences in $($stats['Attachement'].files) files"
Write-Host "  Mappping -> Mapping: $($stats['Mappping'].occurrences) occurrences in $($stats['Mappping'].files) files"
Write-Host ""
Write-Host "Phase 1.1 bulk fix complete!" -ForegroundColor Green
