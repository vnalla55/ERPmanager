# Setup Script for SoloManager .NET 6 Environment
# Run this script ON THE WEB VM to create new IIS sites for .NET 6 testing

param(
    [Parameter(Mandatory=$false)]
    [string]$AppPoolName = "SoloManager-Net6-Pool",

    [Parameter(Mandatory=$false)]
    [string]$ApiSiteName = "net6-api.solo-manager.com",

    [Parameter(Mandatory=$false)]
    [string]$PortalSiteName = "net6-portal.solo-manager.com",

    [Parameter(Mandatory=$false)]
    [int]$ApiPort = 8001,

    [Parameter(Mandatory=$false)]
    [int]$PortalPort = 8002
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SETUP SOLOMANAGER .NET 6 ENVIRONMENT" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if running as Administrator
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "ERROR: This script must be run as Administrator!" -ForegroundColor Red
    Write-Host "Right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Yellow
    exit 1
}

# Import WebAdministration module
Import-Module WebAdministration -ErrorAction Stop

# Base paths
$basePath = "C:\inetpub\wwwroot\SoloManager-Net6"
$apiPath = "$basePath\API"
$portalPath = "$basePath\Portal"

Write-Host "Creating directory structure..." -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path $apiPath | Out-Null
New-Item -ItemType Directory -Force -Path $portalPath | Out-Null
Write-Host "  Created: $apiPath" -ForegroundColor Green
Write-Host "  Created: $portalPath" -ForegroundColor Green
Write-Host ""

# Create Application Pool for .NET 6
Write-Host "Creating Application Pool..." -ForegroundColor Yellow
if (Test-Path "IIS:\AppPools\$AppPoolName") {
    Write-Host "  Application pool '$AppPoolName' already exists" -ForegroundColor Yellow
    Remove-WebAppPool -Name $AppPoolName -ErrorAction SilentlyContinue
}

New-WebAppPool -Name $AppPoolName
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "managedRuntimeVersion" -Value ""
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "enable32BitAppOnWin64" -Value $false
Write-Host "  Created: $AppPoolName (No Managed Code - for .NET 6)" -ForegroundColor Green
Write-Host ""

# Create API Site
Write-Host "Creating API IIS Site..." -ForegroundColor Yellow
if (Test-Path "IIS:\Sites\$ApiSiteName") {
    Write-Host "  Site '$ApiSiteName' already exists, removing..." -ForegroundColor Yellow
    Remove-Website -Name $ApiSiteName
}

New-Website -Name $ApiSiteName `
    -PhysicalPath $apiPath `
    -ApplicationPool $AppPoolName `
    -Port $ApiPort `
    -HostHeader $ApiSiteName

Write-Host "  Created: $ApiSiteName" -ForegroundColor Green
Write-Host "  URL: http://${ApiSiteName}:${ApiPort}" -ForegroundColor Cyan
Write-Host "  Path: $apiPath" -ForegroundColor Gray
Write-Host ""

# Create Portal Site
Write-Host "Creating Portal IIS Site..." -ForegroundColor Yellow
if (Test-Path "IIS:\Sites\$PortalSiteName") {
    Write-Host "  Site '$PortalSiteName' already exists, removing..." -ForegroundColor Yellow
    Remove-Website -Name $PortalSiteName
}

New-Website -Name $PortalSiteName `
    -PhysicalPath $portalPath `
    -ApplicationPool $AppPoolName `
    -Port $PortalPort `
    -HostHeader $PortalSiteName

Write-Host "  Created: $PortalSiteName" -ForegroundColor Green
Write-Host "  URL: http://${PortalSiteName}:${PortalPort}" -ForegroundColor Cyan
Write-Host "  Path: $portalPath" -ForegroundColor Gray
Write-Host ""

# Set folder permissions
Write-Host "Setting folder permissions..." -ForegroundColor Yellow
$acl = Get-Acl $basePath
$identity = "IIS AppPool\$AppPoolName"
$fileSystemRights = "ReadAndExecute"
$type = "Allow"
$accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule($identity, $fileSystemRights, "ContainerInherit,ObjectInherit", "None", $type)
$acl.SetAccessRule($accessRule)
Set-Acl $basePath $acl
Write-Host "  Granted permissions to: $identity" -ForegroundColor Green
Write-Host ""

# Create placeholder index files
Write-Host "Creating placeholder files..." -ForegroundColor Yellow

$apiIndex = @"
<!DOCTYPE html>
<html>
<head>
    <title>SoloManager .NET 6 API</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 50px; background: #f0f0f0; }
        .container { background: white; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        h1 { color: #0078d4; }
        .status { color: #28a745; font-weight: bold; }
    </style>
</head>
<body>
    <div class="container">
        <h1>SoloManager .NET 6 API</h1>
        <p class="status">✓ Environment Ready</p>
        <p>This is the .NET 6 upgraded version of SoloManager API.</p>
        <p>Waiting for deployment...</p>
        <hr>
        <p><small>Site: $ApiSiteName | Port: $ApiPort</small></p>
    </div>
</body>
</html>
"@

$portalIndex = @"
<!DOCTYPE html>
<html>
<head>
    <title>SoloManager .NET 6 Portal</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 50px; background: #f0f0f0; }
        .container { background: white; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        h1 { color: #0078d4; }
        .status { color: #28a745; font-weight: bold; }
    </style>
</head>
<body>
    <div class="container">
        <h1>SoloManager .NET 6 Portal</h1>
        <p class="status">✓ Environment Ready</p>
        <p>This is the .NET 6 upgraded version of SoloManager Portal.</p>
        <p>Waiting for deployment...</p>
        <hr>
        <p><small>Site: $PortalSiteName | Port: $PortalPort</small></p>
    </div>
</body>
</html>
"@

$apiIndex | Out-File -FilePath "$apiPath\index.html" -Encoding UTF8
$portalIndex | Out-File -FilePath "$portalPath\index.html" -Encoding UTF8
Write-Host "  Created placeholder index.html files" -ForegroundColor Green
Write-Host ""

# Start sites
Write-Host "Starting IIS sites..." -ForegroundColor Yellow
Start-Website -Name $ApiSiteName
Start-Website -Name $PortalSiteName
Start-Sleep -Seconds 2

$apiSite = Get-Website -Name $ApiSiteName
$portalSite = Get-Website -Name $PortalSiteName

if ($apiSite.State -eq "Started") {
    Write-Host "  ✓ API site started" -ForegroundColor Green
} else {
    Write-Host "  ✗ API site failed to start" -ForegroundColor Red
}

if ($portalSite.State -eq "Started") {
    Write-Host "  ✓ Portal site started" -ForegroundColor Green
} else {
    Write-Host "  ✗ Portal site failed to start" -ForegroundColor Red
}
Write-Host ""

# Summary
Write-Host "========================================" -ForegroundColor Green
Write-Host "SETUP COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Environment: SoloManager-Net6" -ForegroundColor White
Write-Host "Application Pool: $AppPoolName" -ForegroundColor White
Write-Host ""
Write-Host "API Site:" -ForegroundColor Cyan
Write-Host "  Name: $ApiSiteName" -ForegroundColor White
Write-Host "  URL: http://${ApiSiteName}:${ApiPort}" -ForegroundColor Cyan
Write-Host "  Path: $apiPath" -ForegroundColor Gray
Write-Host ""
Write-Host "Portal Site:" -ForegroundColor Cyan
Write-Host "  Name: $PortalSiteName" -ForegroundColor White
Write-Host "  URL: http://${PortalSiteName}:${PortalPort}" -ForegroundColor Cyan
Write-Host "  Path: $portalPath" -ForegroundColor Gray
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "  1. Test sites in browser to verify they're running" -ForegroundColor White
Write-Host "  2. Configure DNS or host file entries for the domains" -ForegroundColor White
Write-Host "  3. Run the deployment pipeline to deploy .NET 6 code" -ForegroundColor White
Write-Host ""
Write-Host "Host File Entries (for testing):" -ForegroundColor Yellow
Write-Host "  Add these to C:\Windows\System32\drivers\etc\hosts:" -ForegroundColor Gray
Write-Host "  127.0.0.1  $ApiSiteName" -ForegroundColor Cyan
Write-Host "  127.0.0.1  $PortalSiteName" -ForegroundColor Cyan
Write-Host ""
