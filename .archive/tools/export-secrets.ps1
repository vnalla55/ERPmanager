Param(
  [string]$OutputPath = "docs/secret-removals.local.md"
)

$ErrorActionPreference = 'Stop'

function Get-EnvValue {
  Param([string]$Name, [string]$Fallback = '')
  $v = [System.Environment]::GetEnvironmentVariable($Name)
  if ([string]::IsNullOrWhiteSpace($v)) { return $Fallback }
  return $v
}

$defaultConn   = Get-EnvValue 'ConnectionStrings__DefaultConnection'
$hangfireConn  = Get-EnvValue 'ConnectionStrings__Hangfire' $defaultConn
$apiJwtSecret  = Get-EnvValue 'AppSettings__Secret'
$testJwtSecret = Get-EnvValue 'JWT__SecretKey'
$qbKey         = Get-EnvValue 'QuickBooks__ConsumerKey'
$qbSecret      = Get-EnvValue 'QuickBooks__ConsumerSecret'
$sendgridKey   = Get-EnvValue 'SendGrid__ApiKey'
$googleApiKey  = Get-EnvValue 'GoogleAPI__ApiKey'
$mcpConn       = Get-EnvValue 'MCP_CONNECTION_STRING' $defaultConn
$telerikUser   = Get-EnvValue 'TELERIK_USERNAME'
$telerikPass   = Get-EnvValue 'TELERIK_PASSWORD'

New-Item -ItemType Directory -Force -Path (Split-Path -LiteralPath $OutputPath) | Out-Null

$repoRoot = Split-Path -Parent $PSCommandPath | Split-Path -Parent

function Try-GetJsonValue {
  Param(
    [Parameter(Mandatory=$true)][string]$FilePath,
    [Parameter(Mandatory=$true)][string]$PathExpr
  )
  try {
    if ([string]::IsNullOrWhiteSpace($FilePath)) { return $null }
    if (-not (Test-Path -LiteralPath $FilePath)) { return $null }
    $raw = Get-Content -LiteralPath $FilePath -Raw -ErrorAction Stop
    $json = $raw | ConvertFrom-Json -ErrorAction Stop
    $cur = $json
    foreach ($seg in $PathExpr.Split('.')) {
      if ($null -eq $cur) { return $null }
      $cur = $cur.$seg
    }
    return $cur
  } catch { return $null }
}

function Find-JsonValueInAll {
  Param(
    [Parameter(Mandatory=$true)][string]$Base,
    [Parameter(Mandatory=$true)][string]$Name,
    [Parameter(Mandatory=$true)][string]$PathExpr
  )
  if (-not (Test-Path -LiteralPath $Base)) { return $null }
  $files = Get-ChildItem -LiteralPath $Base -Recurse -File -Filter $Name -ErrorAction SilentlyContinue |
           Sort-Object LastWriteTime -Descending
  foreach ($f in $files) {
    $val = Try-GetJsonValue -FilePath $f.FullName -PathExpr $PathExpr
    if (-not [string]::IsNullOrWhiteSpace($val)) { return $val }
  }
  return $null
}

# Fallbacks: compiled outputs
if ([string]::IsNullOrWhiteSpace($defaultConn)) {
  $defaultConn = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Tests\Rogue.Integration.Tests\bin') -Name 'appsettings.Test.json' -PathExpr 'ConnectionStrings.DefaultConnection'
  if ([string]::IsNullOrWhiteSpace($defaultConn)) {
    $defaultConn = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Rogue.API\bin') -Name 'appsettings.json' -PathExpr 'ConnectionStrings.DefaultConnection'
  }
  if ([string]::IsNullOrWhiteSpace($defaultConn)) {
    $defaultConn = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Rogue.API\bin') -Name 'appsettings.Development.json' -PathExpr 'ConnectionStrings.DefaultConnection'
  }
}

if ([string]::IsNullOrWhiteSpace($testJwtSecret)) {
  $testJwtSecret = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Tests\Rogue.Integration.Tests\bin') -Name 'appsettings.Test.json' -PathExpr 'JWT.SecretKey'
}
if ([string]::IsNullOrWhiteSpace($qbKey)) {
  $qbKey = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Tests\Rogue.Integration.Tests\bin') -Name 'appsettings.Test.json' -PathExpr 'QuickBooks.ConsumerKey'
}
if ([string]::IsNullOrWhiteSpace($qbSecret)) {
  $qbSecret = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Tests\Rogue.Integration.Tests\bin') -Name 'appsettings.Test.json' -PathExpr 'QuickBooks.ConsumerSecret'
}
if ([string]::IsNullOrWhiteSpace($sendgridKey)) {
  $sendgridKey = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Tests\Rogue.Integration.Tests\bin') -Name 'appsettings.Test.json' -PathExpr 'SendGrid.ApiKey'
}

if ([string]::IsNullOrWhiteSpace($apiJwtSecret)) {
  $apiJwtSecret = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Rogue.API\bin') -Name 'appsettings.json' -PathExpr 'AppSettings.Secret'
  if ([string]::IsNullOrWhiteSpace($apiJwtSecret)) {
    $legacyApi = Join-Path $repoRoot 'Rogue.API\bin\Debug\netcoreapp3.1\appsettings.json'
    $apiJwtSecret = Try-GetJsonValue -FilePath $legacyApi -PathExpr 'AppSettings.Secret'
  }
}

if ([string]::IsNullOrWhiteSpace($googleApiKey)) {
  $googleApiKey = Find-JsonValueInAll -Base (Join-Path $repoRoot 'Rogue.Web\bin') -Name 'appsettings.json' -PathExpr 'GoogleAPI.ApiKey'
}

if ([string]::IsNullOrWhiteSpace($hangfireConn)) { $hangfireConn = $defaultConn }
if ([string]::IsNullOrWhiteSpace($mcpConn)) { $mcpConn = $defaultConn }

$missing = @()
foreach ($pair in @(
  @{ n='ConnectionStrings__DefaultConnection'; v=$defaultConn },
  @{ n='ConnectionStrings__Hangfire'; v=$hangfireConn },
  @{ n='AppSettings__Secret'; v=$apiJwtSecret },
  @{ n='JWT__SecretKey'; v=$testJwtSecret },
  @{ n='QuickBooks__ConsumerKey'; v=$qbKey },
  @{ n='QuickBooks__ConsumerSecret'; v=$qbSecret },
  @{ n='SendGrid__ApiKey'; v=$sendgridKey },
  @{ n='GoogleAPI__ApiKey'; v=$googleApiKey },
  @{ n='MCP_CONNECTION_STRING'; v=$mcpConn },
  @{ n='TELERIK_USERNAME'; v=$telerikUser },
  @{ n='TELERIK_PASSWORD'; v=$telerikPass }
)) { if ([string]::IsNullOrWhiteSpace($pair.v)) { $missing += $pair.n } }

$warning = ''
if ($missing.Count -gt 0) {
  $warning = "WARNING: Missing environment variables:`n- " + ($missing -join "`n- ") + "`nPopulate them before rerunning to include full values."
}

$template = @'
# Secrets Redaction Report (Local, Unredacted)

Purpose: Local-only record of previous inline secrets and current configuration. Do NOT commit this file.

Generated: {{NOW}}
{{WARNING}}

## 1) Tests — Tests/Rogue.Integration.Tests/appsettings.Test.json

Before (unredacted):
```
{
  "ConnectionStrings": {
    "DefaultConnection": "{{DEFAULT_CONNECTION}}"
  },
  "JWT": {
    "SecretKey": "{{TEST_JWT_SECRET}}",
    "Issuer": "SoloManager",
    "Audience": "SoloManager-Users",
    "ExpiryMinutes": "60",
    "RequireHttps": "false"
  },
  "QuickBooks": {
    "ConsumerKey": "{{QB_KEY}}",
    "ConsumerSecret": "{{QB_SECRET}}",
    "BaseUrl": "https://sandbox-quickbooks.api.intuit.com",
    "ApiVersion": "v3",
    "Environment": "Sandbox"
  },
  "SendGrid": {
    "ApiKey": "{{SENDGRID_KEY}}"
  }
}
```

After (committed):
```
{
  "ConnectionStrings": { "DefaultConnection": "" },
  "JWT": { "SecretKey": "", "Issuer": "SoloManager", "Audience": "SoloManager-Users", "ExpiryMinutes": "60", "RequireHttps": "false" },
  "QuickBooks": { "ConsumerKey": "", "ConsumerSecret": "", "BaseUrl": "https://sandbox-quickbooks.api.intuit.com", "ApiVersion": "v3", "Environment": "Sandbox" },
  "SendGrid": { "ApiKey": "" }
}
```

## 2) API — Rogue.API/appsettings.json

Before (unredacted):
```
{
  "AppSettings": { "Secret": "{{API_JWT_SECRET}}" },
  "ConnectionStrings": {
    "DefaultConnection": "{{DEFAULT_CONNECTION}}"
  }
}
```

After (committed):
```
{
  "AppSettings": { "Secret": "" },
  "ConnectionStrings": { "DefaultConnection": "" }
}
```

## 3) API — Rogue.API/appsettings.Development.json

Before (unredacted):
```
{
  "ConnectionStrings": { "DefaultConnection": "{{DEFAULT_CONNECTION}}" }
}
```

After (committed):
```
{
  "ConnectionStrings": { "DefaultConnection": "" }
}
```

## 4) Web — Rogue.Web/appsettings.json

Before (unredacted):
```
{
  "GoogleAPI": { "ApiKey": "{{GOOGLE_API_KEY}}" }
}
```

After (committed):
```
{
  "GoogleAPI": { "ApiKey": "" }
}
```

## 5) MCP — solomanager.mcp.json

Before (unredacted):
```
{
  "servers": { "MSSQL MCP": { "env": { "CONNECTION_STRING": "{{MCP_CONNECTION}}" } } }
}
```

After (committed):
```
{
  "servers": { "MSSQL MCP": { "env": { "CONNECTION_STRING": "" } } }
}
```

## 6) API — Rogue.API/Program.cs (Hangfire storage)

Before (unredacted example):
```
.UseSqlServerStorage("{{HF_CONNECTION}}", new SqlServerStorageOptions { SchemaName = "Scheduler" })
```

After (committed):
```
var hangfireConnection = builder.Configuration.GetConnectionString("Hangfire");
if (string.IsNullOrWhiteSpace(hangfireConnection))
{
    hangfireConnection = builder.Configuration.GetConnectionString("DefaultConnection");
}
builder.Services.AddHangfire(configuration => configuration
  .UseSqlServerStorage(hangfireConnection, new SqlServerStorageOptions { SchemaName = "Scheduler" }));
```

## 7) NuGet — nuget.config (Telerik feed)

Before (unredacted):
```
<configuration>
  <packageSources>
    <add key="telerik" value="https://nuget.telerik.com/v3/index.json" />
  </packageSources>
  <packageSourceCredentials>
    <telerik>
      <add key="Username" value="{{TELERIK_USER}}" />
      <add key="ClearTextPassword" value="{{TELERIK_PASS}}" />
    </telerik>
  </packageSourceCredentials>
  </configuration>
```

After (committed):
```
<configuration>
  <packageSources>
    <add key="telerik" value="https://nuget.telerik.com/v3/index.json" />
  </packageSources>
</configuration>
```

## Environment Setup (PowerShell)

```
$env:AppSettings__Secret = '<jwt secret>'
$env:ConnectionStrings__DefaultConnection = '<sql connection string>'
$env:ConnectionStrings__Hangfire = $env:ConnectionStrings__DefaultConnection
$env:JWT__SecretKey = '<tests jwt secret>'
$env:QuickBooks__ConsumerKey = '<qb key>'
$env:QuickBooks__ConsumerSecret = '<qb secret>'
$env:SendGrid__ApiKey = '<sendgrid api key>'
$env:GoogleAPI__ApiKey = '<google api key>'
$env:MCP_CONNECTION_STRING = '<mcp connection string>'
$env:TELERIK_USERNAME = '<telerik user>'
$env:TELERIK_PASSWORD = '<telerik password>'
```
'@

$md = $template
$md = $md.Replace('{{NOW}}', (Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz'))
$md = $md.Replace('{{WARNING}}', $warning)
$md = $md.Replace('{{DEFAULT_CONNECTION}}', $defaultConn)
$md = $md.Replace('{{HF_CONNECTION}}', $hangfireConn)
$md = $md.Replace('{{API_JWT_SECRET}}', $apiJwtSecret)
$md = $md.Replace('{{TEST_JWT_SECRET}}', $testJwtSecret)
$md = $md.Replace('{{QB_KEY}}', $qbKey)
$md = $md.Replace('{{QB_SECRET}}', $qbSecret)
$md = $md.Replace('{{SENDGRID_KEY}}', $sendgridKey)
$md = $md.Replace('{{GOOGLE_API_KEY}}', $googleApiKey)
$md = $md.Replace('{{MCP_CONNECTION}}', $mcpConn)
$md = $md.Replace('{{TELERIK_USER}}', $telerikUser)
$md = $md.Replace('{{TELERIK_PASS}}', $telerikPass)

Set-Content -LiteralPath $OutputPath -Value $md -Encoding UTF8
Write-Host "Wrote local unredacted report to $OutputPath"

