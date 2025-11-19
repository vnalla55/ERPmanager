# ============================================================================
# Async Conversion Script
# Purpose: Convert all _apiHelper calls to use await
# Date: 2025-11-17
# ============================================================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "ASYNC CONVERSION SCRIPT" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

$projectPath = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web"
$filesChanged = 0
$linesChanged = 0

# Get all C# files in Rogue.Web
$files = Get-ChildItem -Path $projectPath -Filter "*.cs" -Recurse

Write-Host "[1/3] Converting _apiHelper.PostAsync calls..." -ForegroundColor Yellow

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content

    # Pattern 1: response = _apiHelper.PostAsync(
    $content = $content -replace '(\s+)(response\s*=\s*)(_apiHelper\.PostAsync\()', '$1$2await $3'

    # Pattern 2: var response = _apiHelper.PostAsync(
    $content = $content -replace '(\s+)(var\s+response\s*=\s*)(_apiHelper\.PostAsync\()', '$1$2await $3'

    # Pattern 3: ApiResponseModel response = _apiHelper.PostAsync(
    $content = $content -replace '(\s+)(ApiResponseModel\s+response\s*=\s*)(_apiHelper\.PostAsync\()', '$1$2await $3'

    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        $filesChanged++
        $changes = ($content.ToCharArray() | Where-Object {$_ -eq "`n"}).Count - ($originalContent.ToCharArray() | Where-Object {$_ -eq "`n"}).Count
        $linesChanged += [Math]::Abs($changes)
        Write-Host "  ✓ Updated: $($file.Name)" -ForegroundColor Green
    }
}

Write-Host "`n[2/3] Converting _apiHelper.GetAsync calls..." -ForegroundColor Yellow

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content

    # Pattern 1: response = _apiHelper.GetAsync(
    $content = $content -replace '(\s+)(response\s*=\s*)(_apiHelper\.GetAsync\()', '$1$2await $3'

    # Pattern 2: var response = _apiHelper.GetAsync(
    $content = $content -replace '(\s+)(var\s+response\s*=\s*)(_apiHelper\.GetAsync\()', '$1$2await $3'

    # Pattern 3: ApiResponseModel response = _apiHelper.GetAsync(
    $content = $content -replace '(\s+)(ApiResponseModel\s+response\s*=\s*)(_apiHelper\.GetAsync\()', '$1$2await $3'

    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        $filesChanged++
        Write-Host "  ✓ Updated: $($file.Name)" -ForegroundColor Green
    }
}

Write-Host "`n[3/3] Converting _apiHelper.DeleteAsync calls..." -ForegroundColor Yellow

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content

    # Pattern 1: response = _apiHelper.DeleteAsync(
    $content = $content -replace '(\s+)(response\s*=\s*)(_apiHelper\.DeleteAsync\()', '$1$2await $3'

    # Pattern 2: var response = _apiHelper.DeleteAsync(
    $content = $content -replace '(\s+)(var\s+response\s*=\s*)(_apiHelper\.DeleteAsync\()', '$1$2await $3'

    # Pattern 3: ApiResponseModel response = _apiHelper.DeleteAsync(
    $content = $content -replace '(\s+)(ApiResponseModel\s+response\s*=\s*)(_apiHelper\.DeleteAsync\()', '$1$2await $3'

    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        $filesChanged++
        Write-Host "  ✓ Updated: $($file.Name)" -ForegroundColor Green
    }
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "CONVERSION SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Files Changed: $filesChanged" -ForegroundColor Green
Write-Host "`nNext Steps:" -ForegroundColor White
Write-Host "  1. Run fix-async-methods.ps1 to convert methods to async" -ForegroundColor Yellow
Write-Host "  2. Run: dotnet build Rogue.sln" -ForegroundColor Yellow
Write-Host "  3. Fix any remaining compilation errors" -ForegroundColor Yellow
Write-Host "`n========================================`n" -ForegroundColor Cyan
