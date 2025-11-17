# PHASE 1.1 COMPLETE FIX SCRIPT
# Fixes all remaining misspellings in SoloManager codebase
# Run this script from: C:\Users\Stephen Baltazar\apps\solomanager-dev-master

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PHASE 1.1: Complete Misspelling Fix" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$ErrorActionPreference = "Continue"
$ProgressPreference = "SilentlyContinue"

# Set base directory
$baseDir = "C:\Users\Stephen Baltazar\apps\solomanager-dev-master"
Set-Location $baseDir

# ============================================
# STEP 1: Delete Old Misspelled Files
# ============================================
Write-Host "[1/7] Deleting old misspelled files..." -ForegroundColor Yellow

$filesToDelete = @(
    "$baseDir\Rogue.API\CustomBinding\FieldTicketBilingTypeCustomBinding.cs",
    "$baseDir\Rogue.API\Controllers\FieldTicketBilingTypeController.cs",
    "$baseDir\Rogue.Common\Models\FieldTicketBilingTypeViewModel.cs"
)

foreach ($file in $filesToDelete) {
    if (Test-Path $file) {
        Remove-Item $file -Force
        Write-Host "  ✓ Deleted: $(Split-Path $file -Leaf)" -ForegroundColor Green
    } else {
        Write-Host "  ℹ Already removed: $(Split-Path $file -Leaf)" -ForegroundColor Gray
    }
}

# ============================================
# STEP 2: Bulk Replace - "Biling" → "Billing"
# ============================================
Write-Host ""
Write-Host "[2/7] Fixing 'Biling' → 'Billing'..." -ForegroundColor Yellow

$extensions = @("*.cs", "*.cshtml", "*.js", "*.json")
$filesFixed = 0

foreach ($ext in $extensions) {
    $files = Get-ChildItem -Path $baseDir -Filter $ext -Recurse -File

    foreach ($file in $files) {
        $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue

        if ($content -and ($content -match "Biling")) {
            # Case-sensitive replacements
            $newContent = $content `
                -creplace 'BilingType', 'BillingType' `
                -creplace 'bilingType', 'billingType' `
                -creplace 'Biling ', 'Billing ' `
                -creplace 'biling ', 'billing '

            if ($newContent -ne $content) {
                Set-Content -Path $file.FullName -Value $newContent -NoNewline
                $filesFixed++
                Write-Host "  ✓ Fixed: $($file.Name)" -ForegroundColor Green
            }
        }
    }
}

Write-Host "  → Fixed $filesFixed files" -ForegroundColor Cyan

# ============================================
# STEP 3: Bulk Replace - "Commision" → "Commission"
# ============================================
Write-Host ""
Write-Host "[3/7] Fixing 'Commision' → 'Commission'..." -ForegroundColor Yellow

$filesFixed = 0

foreach ($ext in $extensions) {
    $files = Get-ChildItem -Path $baseDir -Filter $ext -Recurse -File

    foreach ($file in $files) {
        $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue

        if ($content -and ($content -match "Commision")) {
            # Case-sensitive replacements
            $newContent = $content `
                -creplace 'Commision', 'Commission' `
                -creplace 'commision', 'commission'

            if ($newContent -ne $content) {
                Set-Content -Path $file.FullName -Value $newContent -NoNewline
                $filesFixed++
                Write-Host "  ✓ Fixed: $($file.Name)" -ForegroundColor Green
            }
        }
    }
}

Write-Host "  → Fixed $filesFixed files" -ForegroundColor Cyan

# ============================================
# STEP 4: Bulk Replace - "Attachement" → "Attachment"
# ============================================
Write-Host ""
Write-Host "[4/7] Fixing 'Attachement' → 'Attachment'..." -ForegroundColor Yellow

$filesFixed = 0

foreach ($ext in $extensions) {
    $files = Get-ChildItem -Path $baseDir -Filter $ext -Recurse -File

    foreach ($file in $files) {
        $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue

        if ($content -and ($content -match "Attachement")) {
            # Case-sensitive replacements
            $newContent = $content `
                -creplace 'Attachement', 'Attachment' `
                -creplace 'attachement', 'attachment'

            if ($newContent -ne $content) {
                Set-Content -Path $file.FullName -Value $newContent -NoNewline
                $filesFixed++
                Write-Host "  ✓ Fixed: $($file.Name)" -ForegroundColor Green
            }
        }
    }
}

Write-Host "  → Fixed $filesFixed files" -ForegroundColor Cyan

# ============================================
# STEP 5: Bulk Replace - "Mappping" → "Mapping"
# ============================================
Write-Host ""
Write-Host "[5/7] Fixing 'Mappping' → 'Mapping'..." -ForegroundColor Yellow

$filesFixed = 0

foreach ($ext in $extensions) {
    $files = Get-ChildItem -Path $baseDir -Filter $ext -Recurse -File

    foreach ($file in $files) {
        $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue

        if ($content -and ($content -match "Mappping")) {
            # Case-sensitive replacements
            $newContent = $content `
                -creplace 'Mappping', 'Mapping' `
                -creplace 'mappping', 'mapping'

            if ($newContent -ne $content) {
                Set-Content -Path $file.FullName -Value $newContent -NoNewline
                $filesFixed++
                Write-Host "  ✓ Fixed: $($file.Name)" -ForegroundColor Green
            }
        }
    }
}

Write-Host "  → Fixed $filesFixed files" -ForegroundColor Cyan

# ============================================
# STEP 6: Build Verification
# ============================================
Write-Host ""
Write-Host "[6/7] Running build verification..." -ForegroundColor Yellow

dotnet clean | Out-Null
Write-Host "  ✓ Clean complete" -ForegroundColor Green

$buildOutput = dotnet build 2>&1
$buildSuccess = $LASTEXITCODE -eq 0

if ($buildSuccess) {
    Write-Host "  ✓ BUILD SUCCESS - 0 errors" -ForegroundColor Green
} else {
    Write-Host "  ✗ BUILD FAILED - Review errors below:" -ForegroundColor Red
    Write-Host $buildOutput
}

# ============================================
# STEP 7: Final Verification
# ============================================
Write-Host ""
Write-Host "[7/7] Running final verification..." -ForegroundColor Yellow

# Count remaining misspellings
$bilingCount = (Get-ChildItem -Path $baseDir -Include @("*.cs","*.cshtml","*.js") -Recurse | Select-String "Biling" -CaseSensitive).Count
$commisionCount = (Get-ChildItem -Path $baseDir -Include @("*.cs","*.cshtml","*.js") -Recurse | Select-String "Commision" -CaseSensitive).Count
$attachementCount = (Get-ChildItem -Path $baseDir -Include @("*.cs","*.cshtml","*.js") -Recurse | Select-String "Attachement" -CaseSensitive).Count
$mapppingCount = (Get-ChildItem -Path $baseDir -Include @("*.cs","*.cshtml","*.js") -Recurse | Select-String "Mappping" -CaseSensitive).Count

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FINAL VERIFICATION RESULTS" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Remaining 'Biling' occurrences:     $bilingCount" -ForegroundColor $(if($bilingCount -eq 0){"Green"}else{"Yellow"})
Write-Host "Remaining 'Commision' occurrences:  $commisionCount" -ForegroundColor $(if($commisionCount -eq 0){"Green"}else{"Yellow"})
Write-Host "Remaining 'Attachement' occurrences: $attachementCount" -ForegroundColor $(if($attachementCount -eq 0){"Green"}else{"Yellow"})
Write-Host "Remaining 'Mappping' occurrences:   $mapppingCount" -ForegroundColor $(if($mapppingCount -eq 0){"Green"}else{"Yellow"})
Write-Host ""
Write-Host "Build Status: $(if($buildSuccess){'✓ SUCCESS'}else{'✗ FAILED'})" -ForegroundColor $(if($buildSuccess){"Green"}else{"Red"})
Write-Host ""

# ============================================
# COMPLETION
# ============================================
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PHASE 1.1 COMPLETE" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Review build output if any errors occurred" -ForegroundColor Gray
Write-Host "2. Run: dotnet test (if you have tests)" -ForegroundColor Gray
Write-Host "3. Commit changes with: git add . && git commit -m 'fix: correct all database misspellings (Phase 1.1)'" -ForegroundColor Gray
Write-Host ""
