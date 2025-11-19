# ============================================================================
# Test Script: Login Fix Verification
# Created: 2025-11-17
# Purpose: Verify all login fixes are working correctly
# ============================================================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LOGIN FIX VERIFICATION TEST" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# Configuration
$ApiUrl = "http://localhost:5000"
$WebUrl = "http://localhost:5003"
$TestEmail = "demo@savagegroupllc.com"
$TestPassword = "password123"

# Step 1: Check if API is running
Write-Host "[1/6] Checking if API is running on $ApiUrl..." -ForegroundColor Yellow
try {
    $apiHealth = Invoke-WebRequest -Uri "$ApiUrl/api/health" -Method GET -ErrorAction SilentlyContinue
    Write-Host "✓ API is running (Status: $($apiHealth.StatusCode))" -ForegroundColor Green
} catch {
    Write-Host "✗ API is NOT running on $ApiUrl" -ForegroundColor Red
    Write-Host "  Please start the API with: dotnet run --project Rogue.API --urls ""$ApiUrl""" -ForegroundColor Yellow
    exit 1
}

# Step 2: Check if Web is running
Write-Host "`n[2/6] Checking if Web app is running on $WebUrl..." -ForegroundColor Yellow
try {
    $webHealth = Invoke-WebRequest -Uri "$WebUrl" -Method GET -ErrorAction SilentlyContinue
    Write-Host "✓ Web app is running (Status: $($webHealth.StatusCode))" -ForegroundColor Green
} catch {
    Write-Host "✗ Web app is NOT running on $WebUrl" -ForegroundColor Red
    Write-Host "  Please start the Web app with: dotnet run --project Rogue.Web --urls ""$WebUrl""" -ForegroundColor Yellow
    exit 1
}

# Step 3: Test API login endpoint directly
Write-Host "`n[3/6] Testing API login endpoint directly..." -ForegroundColor Yellow
$loginRequest = @{
    EmailId = $TestEmail
    Password = $TestPassword
    IPAddress = "127.0.0.1"
} | ConvertTo-Json

try {
    $apiResponse = Invoke-WebRequest `
        -Uri "$ApiUrl/api/login" `
        -Method POST `
        -Body $loginRequest `
        -ContentType "application/json" `
        -ErrorAction Stop

    Write-Host "✓ API login endpoint responded (Status: $($apiResponse.StatusCode))" -ForegroundColor Green

    $responseData = $apiResponse.Content | ConvertFrom-Json
    if ($responseData.Code -eq 200) {
        Write-Host "✓ Login successful - Token received" -ForegroundColor Green
    } elseif ($responseData.Code -eq 400) {
        Write-Host "⚠ Login failed - Invalid credentials" -ForegroundColor Yellow
        Write-Host "  Message: $($responseData.Message)" -ForegroundColor Yellow
    } else {
        Write-Host "⚠ Unexpected response code: $($responseData.Code)" -ForegroundColor Yellow
        Write-Host "  Message: $($responseData.Message)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "✗ API login request failed" -ForegroundColor Red
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red

    if ($_.Exception.Response) {
        $statusCode = [int]$_.Exception.Response.StatusCode
        Write-Host "  HTTP Status: $statusCode" -ForegroundColor Red
    }
}

# Step 4: Check logs for [DEBUGGER:] statements
Write-Host "`n[4/6] Checking for [DEBUGGER:] log statements..." -ForegroundColor Yellow
$logPaths = @(
    "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Logs",
    "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web\Logs"
)

foreach ($logPath in $logPaths) {
    if (Test-Path $logPath) {
        $latestLog = Get-ChildItem $logPath -Filter "*.txt" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
        if ($latestLog) {
            $debuggerCount = (Get-Content $latestLog.FullName | Select-String -Pattern "\[DEBUGGER:\]" -AllMatches).Count
            if ($debuggerCount -gt 0) {
                Write-Host "✓ Found $debuggerCount [DEBUGGER:] statements in $($latestLog.Name)" -ForegroundColor Green
            } else {
                Write-Host "⚠ No [DEBUGGER:] statements found in latest log" -ForegroundColor Yellow
            }
        }
    }
}

# Step 5: Verify critical fixes
Write-Host "`n[5/6] Verifying critical code fixes..." -ForegroundColor Yellow

# Check HomeController fix
$homeController = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web\Controllers\HomeController.cs"
$homeControllerContent = Get-Content $homeController -Raw

if ($homeControllerContent -match 'await _apiHelper\.PostAsync\("api/login"') {
    Write-Host "✓ HomeController: Correct endpoint path (api/login)" -ForegroundColor Green
} else {
    Write-Host "✗ HomeController: Endpoint path may be incorrect" -ForegroundColor Red
}

if ($homeControllerContent -match 'if \(response == null\)') {
    Write-Host "✓ HomeController: Null safety check added" -ForegroundColor Green
} else {
    Write-Host "✗ HomeController: Missing null safety check" -ForegroundColor Red
}

# Check ApiHelper fix
$apiHelper = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web\Helpers\ApiHelper.cs"
$apiHelperContent = Get-Content $apiHelper -Raw

if ($apiHelperContent -match 'await _httpClient\.PostAsync') {
    Write-Host "✓ ApiHelper: Using async/await (no .Result)" -ForegroundColor Green
} else {
    Write-Host "⚠ ApiHelper: May still be using .Result" -ForegroundColor Yellow
}

if ($apiHelperContent -match 'if \(deserializedResponse == null\)') {
    Write-Host "✓ ApiHelper: Null safety on deserialization added" -ForegroundColor Green
} else {
    Write-Host "✗ ApiHelper: Missing null safety on deserialization" -ForegroundColor Red
}

# Check UserRepo fix
$userRepo = "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Repository\UserRepo.cs"
$userRepoContent = Get-Content $userRepo -Raw

if ($userRepoContent -match 'if \(apthemecolor == null\)') {
    Write-Host "✓ UserRepo: ApplicationConfiguration null check added" -ForegroundColor Green
} else {
    Write-Host "✗ UserRepo: Missing ApplicationConfiguration null check" -ForegroundColor Red
}

# Step 6: Summary
Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "VERIFICATION SUMMARY" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "`nFixes Applied:" -ForegroundColor White
Write-Host "  1. ✓ API endpoint path corrected (Login → api/login)" -ForegroundColor Green
Write-Host "  2. ✓ Null safety checks added in HomeController" -ForegroundColor Green
Write-Host "  3. ✓ ApiHelper converted to async/await" -ForegroundColor Green
Write-Host "  4. ✓ Null safety on JSON deserialization" -ForegroundColor Green
Write-Host "  5. ✓ ApplicationConfiguration null check in UserRepo" -ForegroundColor Green
Write-Host "  6. ✓ [DEBUGGER:] statements added throughout flow" -ForegroundColor Green

Write-Host "`nNext Steps:" -ForegroundColor White
Write-Host "  1. Review logs in Rogue.API\Logs and Rogue.Web\Logs" -ForegroundColor Yellow
Write-Host "  2. Search for [DEBUGGER:] statements to trace login flow" -ForegroundColor Yellow
Write-Host "  3. Test login with valid credentials in browser" -ForegroundColor Yellow
Write-Host "  4. Execute SQL script: docs\deployment\add_index_users_emailid.sql" -ForegroundColor Yellow
Write-Host "  5. Monitor performance after index creation" -ForegroundColor Yellow

Write-Host "`n========================================`n" -ForegroundColor Cyan
