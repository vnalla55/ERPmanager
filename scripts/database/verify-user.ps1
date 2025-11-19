# SQL Server connection parameters
$serverInstance = "4.151.208.93,1433"
$database = "SoloManager_Dev"
$username = "solodevuser"
$password = "1careStar"

# Build connection string
$connectionString = "Server=$serverInstance;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=30;"

Write-Host "Connecting to database: $database on $serverInstance" -ForegroundColor Cyan

try {
    # Create connection
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()

    Write-Host "Connection successful!" -ForegroundColor Green

    # Query 1: Get complete user record
    Write-Host "`n=== COMPLETE USER RECORD ===" -ForegroundColor Yellow
    $query1 = @"
SELECT
    UserId,
    EmailId,
    Password,
    IsEnable,
    Status,
    IsEmailVerified,
    ApprovedStatus,
    CreatedDate,
    ModifiedDate,
    RoleId,
    FirstName,
    LastName
FROM [User]
WHERE EmailId = 'testlogin@test.com'
"@

    $command1 = $connection.CreateCommand()
    $command1.CommandText = $query1
    $reader1 = $command1.ExecuteReader()

    if ($reader1.Read()) {
        Write-Host "UserId: $($reader1['UserId'])" -ForegroundColor White
        Write-Host "EmailId: $($reader1['EmailId'])" -ForegroundColor White
        Write-Host "Password (Base64): $($reader1['Password'])" -ForegroundColor White
        Write-Host "IsEnable: $($reader1['IsEnable'])" -ForegroundColor White
        Write-Host "Status: $($reader1['Status'])" -ForegroundColor White
        Write-Host "IsEmailVerified: $($reader1['IsEmailVerified'])" -ForegroundColor White
        Write-Host "ApprovedStatus: $($reader1['ApprovedStatus'])" -ForegroundColor White
        Write-Host "CreatedDate: $($reader1['CreatedDate'])" -ForegroundColor White
        Write-Host "ModifiedDate: $($reader1['ModifiedDate'])" -ForegroundColor White
        Write-Host "RoleId: $($reader1['RoleId'])" -ForegroundColor White
        Write-Host "FirstName: $($reader1['FirstName'])" -ForegroundColor White
        Write-Host "LastName: $($reader1['LastName'])" -ForegroundColor White
    } else {
        Write-Host "User not found!" -ForegroundColor Red
    }
    $reader1.Close()

    # Query 2: Check User table schema
    Write-Host "`n=== USER TABLE SCHEMA ===" -ForegroundColor Yellow
    $query2 = @"
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
ORDER BY ORDINAL_POSITION
"@

    $command2 = $connection.CreateCommand()
    $command2.CommandText = $query2
    $reader2 = $command2.ExecuteReader()

    while ($reader2.Read()) {
        $colName = $reader2['COLUMN_NAME']
        $dataType = $reader2['DATA_TYPE']
        $nullable = $reader2['IS_NULLABLE']
        $default = $reader2['COLUMN_DEFAULT']
        Write-Host "$colName ($dataType) - Nullable: $nullable - Default: $default" -ForegroundColor Gray
    }
    $reader2.Close()

    # Query 3: Check for constraints on User table
    Write-Host "`n=== USER TABLE CONSTRAINTS ===" -ForegroundColor Yellow
    $query3 = @"
SELECT
    tc.CONSTRAINT_NAME,
    tc.CONSTRAINT_TYPE,
    cc.COLUMN_NAME
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
LEFT JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE cc
    ON tc.CONSTRAINT_NAME = cc.CONSTRAINT_NAME
WHERE tc.TABLE_NAME = 'User'
"@

    $command3 = $connection.CreateCommand()
    $command3.CommandText = $query3
    $reader3 = $command3.ExecuteReader()

    while ($reader3.Read()) {
        Write-Host "$($reader3['CONSTRAINT_TYPE']): $($reader3['CONSTRAINT_NAME']) on $($reader3['COLUMN_NAME'])" -ForegroundColor Gray
    }
    $reader3.Close()

    # Query 4: Check for triggers on User table
    Write-Host "`n=== USER TABLE TRIGGERS ===" -ForegroundColor Yellow
    $query4 = @"
SELECT
    name,
    is_disabled,
    type_desc
FROM sys.triggers
WHERE parent_id = OBJECT_ID('User')
"@

    $command4 = $connection.CreateCommand()
    $command4.CommandText = $query4
    $reader4 = $command4.ExecuteReader()

    $triggerFound = $false
    while ($reader4.Read()) {
        $triggerFound = $true
        Write-Host "Trigger: $($reader4['name']) - Type: $($reader4['type_desc']) - Disabled: $($reader4['is_disabled'])" -ForegroundColor Magenta
    }
    if (-not $triggerFound) {
        Write-Host "No triggers found on User table" -ForegroundColor Gray
    }
    $reader4.Close()

    # Query 5: Check for UserLoginHistory or audit tables
    Write-Host "`n=== LOGIN HISTORY/AUDIT TABLES ===" -ForegroundColor Yellow
    $query5 = @"
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME LIKE '%Login%' OR TABLE_NAME LIKE '%Audit%' OR TABLE_NAME LIKE '%History%'
ORDER BY TABLE_NAME
"@

    $command5 = $connection.CreateCommand()
    $command5.CommandText = $query5
    $reader5 = $command5.ExecuteReader()

    while ($reader5.Read()) {
        Write-Host "Found table: $($reader5['TABLE_NAME'])" -ForegroundColor Cyan
    }
    $reader5.Close()

    # Query 6: Check for stored procedures related to authentication
    Write-Host "`n=== AUTHENTICATION STORED PROCEDURES ===" -ForegroundColor Yellow
    $query6 = @"
SELECT
    name,
    type_desc
FROM sys.objects
WHERE type = 'P'
    AND (name LIKE '%Login%' OR name LIKE '%Auth%' OR name LIKE '%User%')
ORDER BY name
"@

    $command6 = $connection.CreateCommand()
    $command6.CommandText = $query6
    $reader6 = $command6.ExecuteReader()

    while ($reader6.Read()) {
        Write-Host "Stored Procedure: $($reader6['name'])" -ForegroundColor Cyan
    }
    $reader6.Close()

    $connection.Close()
    Write-Host "`nConnection closed successfully" -ForegroundColor Green

} catch {
    Write-Host "Error: $_" -ForegroundColor Red
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}
