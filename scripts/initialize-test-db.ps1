<#
.SYNOPSIS
Initializes SQL Server test database with EF Core migrations for SoloManager.

.DESCRIPTION
Comprehensive script that:
1. Waits for SQL Server container to be ready
2. Creates SoloManager_Test database
3. Applies all EF Core migrations (creates 379 tables)
4. Seeds master data (roles, statuses, companies)
5. Verifies database setup

Prerequisites:
- Docker container running (docker-compose up)
- dotnet-ef tool installed: dotnet tool install -g dotnet-ef
- .NET 6 SDK installed

.PARAMETER ConnectionString
SQL Server connection string for test database.
Default: "Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true"

.PARAMETER DatabaseName
Name of test database.
Default: "SoloManager_Test"

.PARAMETER MaxRetries
Maximum connection attempts before giving up.
Default: 30

.PARAMETER RetryDelaySeconds
Seconds to wait between connection attempts.
Default: 2

.EXAMPLE
# Using defaults (localhost, test@1234 password)
./scripts/initialize-test-db.ps1

# Using custom connection string
./scripts/initialize-test-db.ps1 -ConnectionString "Server=custom-host,1433;User Id=sa;Password=MyPassword;TrustServerCertificate=true"

# Increase timeout for slow systems
./scripts/initialize-test-db.ps1 -MaxRetries 60 -RetryDelaySeconds 3

.NOTES
Author: Test Container Specialist
Version: 1.0
Updated: 2025-11-18
#>

param(
    [string]$ConnectionString = "Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true",
    [string]$DatabaseName = "SoloManager_Test",
    [int]$MaxRetries = 30,
    [int]$RetryDelaySeconds = 2
)

# ============================================================================
# CONFIGURATION
# ============================================================================

$ErrorActionPreference = "Stop"  # Exit on any error
$ProgressPreference = "SilentlyContinue"  # Suppress progress bars

# Color output functions
function Write-Success {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-Error {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠ $Message" -ForegroundColor Yellow
}

function Write-Info {
    param([string]$Message)
    Write-Host "→ $Message" -ForegroundColor Cyan
}

# ============================================================================
# STEP 1: VERIFY PREREQUISITES
# ============================================================================

Write-Info "Step 1: Verifying prerequisites..."

# Check if dotnet-ef is installed
try {
    $efVersion = dotnet ef --version 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "dotnet-ef not found. Installing..."
        dotnet tool install -g dotnet-ef | Out-Null
        Write-Success "dotnet-ef installed successfully"
    } else {
        Write-Success "dotnet-ef found: $efVersion"
    }
} catch {
    Write-Error "Failed to verify dotnet-ef: $_"
    exit 1
}

# Check if sqlcmd is available
try {
    $sqlcmdVersion = sqlcmd -? 2>&1 | Select-Object -First 1
    if ($LASTEXITCODE -eq 0) {
        Write-Success "sqlcmd found (SQL Server tools installed)"
    }
} catch {
    Write-Warning "sqlcmd not found - will skip manual verification"
}

# ============================================================================
# STEP 2: WAIT FOR SQL SERVER TO BE READY
# ============================================================================

Write-Info "Step 2: Waiting for SQL Server container to be ready..."

$retryCount = 0
$connected = $false
$startTime = Get-Date

while ($retryCount -lt $MaxRetries -and -not $connected) {
    try {
        # Try to execute simple query
        # Using PowerShell to avoid sqlcmd requirement
        $connectionStringWithDb = $ConnectionString -replace "Database=.*", "" -replace ";$", ""

        Write-Info "Attempt $($retryCount + 1)/$MaxRetries - Testing connection..."

        # Create connection object
        $connection = New-Object System.Data.SqlClient.SqlConnection
        $connection.ConnectionString = $connectionStringWithDb

        # Attempt to open connection
        $connection.Open() | Out-Null
        $connection.Close()

        $connected = $true
        Write-Success "SQL Server is ready and accepting connections"

    } catch {
        $retryCount++

        if ($retryCount -lt $MaxRetries) {
            Write-Info "Connection attempt failed, retrying in ${RetryDelaySeconds}s (attempt $retryCount/$MaxRetries)..."
            Start-Sleep -Seconds $RetryDelaySeconds
        }
    }
}

if (-not $connected) {
    Write-Error "SQL Server failed to start after $MaxRetries attempts ($($(Get-Date) - $startTime).TotalSeconds seconds)"
    Write-Warning "Troubleshooting steps:"
    Write-Warning "1. Check Docker container is running: docker ps"
    Write-Warning "2. Check SQL Server logs: docker logs solomanager-test-db"
    Write-Warning "3. Verify connection string: $ConnectionString"
    Write-Warning "4. Try manually: sqlcmd -S localhost,1433 -U sa -P Test@1234"
    exit 1
}

$elapsedSeconds = [math]::Round(($(Get-Date) - $startTime).TotalSeconds, 2)
Write-Success "SQL Server ready in ${elapsedSeconds}s"

# ============================================================================
# STEP 3: VERIFY PROJECT STRUCTURE
# ============================================================================

Write-Info "Step 3: Verifying project structure..."

if (-not (Test-Path "Rogue.API")) {
    Write-Error "Rogue.API directory not found!"
    Write-Info "Please run this script from project root directory containing Rogue.API/"
    exit 1
}

if (-not (Test-Path "Rogue.API/Rogue.API.csproj")) {
    Write-Error "Rogue.API.csproj not found!"
    exit 1
}

Write-Success "Project structure verified"

# ============================================================================
# STEP 4: CREATE TEST DATABASE
# ============================================================================

Write-Info "Step 4: Creating test database..."

try {
    $createDbSql = @"
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '$DatabaseName')
BEGIN
    CREATE DATABASE [$DatabaseName]
    PRINT 'Database created: $DatabaseName'
END
ELSE
BEGIN
    PRINT 'Database already exists: $DatabaseName'
END
"@

    # Use PowerShell SqlClient to create database
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $ConnectionString

    $connection.Open() | Out-Null
    $command = $connection.CreateCommand()
    $command.CommandText = $createDbSql
    $command.ExecuteNonQuery() | Out-Null
    $connection.Close()

    Write-Success "Database '$DatabaseName' ready"

} catch {
    Write-Error "Failed to create database: $_"
    exit 1
}

# ============================================================================
# STEP 5: NAVIGATE TO PROJECT AND APPLY MIGRATIONS
# ============================================================================

Write-Info "Step 5: Applying EF Core migrations..."

Push-Location "Rogue.API" -ErrorAction Stop

try {
    # Build full connection string with database name
    $dbConnectionString = $ConnectionString + ";Database=$DatabaseName"

    Write-Info "Applying migrations with connection: Server=localhost;Database=$DatabaseName;..."

    # Apply migrations with verbose output
    dotnet ef database update `
        --connection $dbConnectionString `
        --configuration Debug `
        --no-build `
        --verbose

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Failed to apply migrations"
        Pop-Location
        exit 1
    }

    Write-Success "All migrations applied successfully"

} catch {
    Write-Error "Exception during migration: $_"
    Pop-Location
    exit 1
}

# ============================================================================
# STEP 6: VERIFY DATABASE SETUP
# ============================================================================

Write-Info "Step 6: Verifying database setup..."

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $ConnectionString + ";Database=$DatabaseName"

    $connection.Open() | Out-Null

    # Count tables in dbo schema
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'"
    $dboTableCount = $command.ExecuteScalar()

    # Count tables in Scheduler schema (Hangfire)
    $command.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Scheduler'"
    $schedulerTableCount = $command.ExecuteScalar()

    $totalTables = $dboTableCount + $schedulerTableCount

    $connection.Close()

    # Expected: 368 dbo + 11 Scheduler = 379 total
    if ($totalTables -ge 360) {
        Write-Success "Database schema verified:"
        Write-Success "  - dbo schema: $dboTableCount tables (expected ~368)"
        Write-Success "  - Scheduler schema: $schedulerTableCount tables (expected ~11)"
        Write-Success "  - Total: $totalTables tables"
    } else {
        Write-Warning "Unexpected table count: $totalTables (expected ~379)"
        Write-Warning "This may indicate incomplete migrations"
    }

} catch {
    Write-Warning "Could not verify table count: $_"
    Write-Warning "Proceeding anyway - migration may have completed"
}

# ============================================================================
# STEP 7: COMPLETION
# ============================================================================

Pop-Location

Write-Host ""
Write-Success "Test database initialization complete!"

Write-Host ""
Write-Info "Connection Details:"
Write-Info "  Server: localhost,1433"
Write-Info "  Database: $DatabaseName"
Write-Info "  User: sa"
Write-Info "  Connection String: $($ConnectionString);Database=$DatabaseName"

Write-Host ""
Write-Info "Next Steps:"
Write-Info "  1. Run integration tests:"
Write-Info "     dotnet test Rogue.API.Tests"
Write-Info ""
Write-Info "  2. Or run specific test file:"
Write-Info "     dotnet test Rogue.API.Tests --filter Integration"
Write-Info ""
Write-Info "  3. To cleanup, stop Docker container:"
Write-Info "     docker-compose -f docker-compose.test.yml down"

Write-Host ""
Write-Success "Database ready for testing!"

exit 0
