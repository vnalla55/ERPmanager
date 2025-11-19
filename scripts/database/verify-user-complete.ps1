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
    Write-Host "`n=== COMPLETE USER RECORD FOR testlogin@test.com ===" -ForegroundColor Yellow
    $query1 = @"
SELECT
    ID,
    EmailId,
    Password,
    IsEnable,
    Status,
    IsEmailVerified,
    ApprovedStatus,
    CreatedDate,
    UpdatedDate,
    FirstName,
    LastName,
    UserName,
    LastLoginTime,
    ApprovedBy,
    RejectReason,
    IsContractor,
    EmployeeTitleId,
    BranchLocationId,
    DepartmentId
FROM [User]
WHERE EmailId = 'testlogin@test.com'
"@

    $command1 = $connection.CreateCommand()
    $command1.CommandText = $query1
    $reader1 = $command1.ExecuteReader()

    if ($reader1.Read()) {
        Write-Host "`n--- IDENTITY & AUTHENTICATION ---" -ForegroundColor Cyan
        Write-Host "ID: $($reader1['ID'])" -ForegroundColor White
        Write-Host "EmailId: $($reader1['EmailId'])" -ForegroundColor White
        Write-Host "UserName: $($reader1['UserName'])" -ForegroundColor White
        Write-Host "Password (Base64): $($reader1['Password'])" -ForegroundColor White

        Write-Host "`n--- STATUS FLAGS (CRITICAL FOR LOGIN) ---" -ForegroundColor Cyan
        $isEnable = $reader1['IsEnable']
        $status = $reader1['Status']
        $isEmailVerified = $reader1['IsEmailVerified']
        $approvedStatus = if ($reader1['ApprovedStatus'] -is [DBNull]) { "NULL" } else { $reader1['ApprovedStatus'] }

        Write-Host "IsEnable: $isEnable $(if ($isEnable -eq $true) {'✓ ENABLED'} else {'✗ DISABLED'})" -ForegroundColor $(if ($isEnable -eq $true) {'Green'} else {'Red'})
        Write-Host "Status: $status $(if ($status -eq 1) {'✓ ACTIVE'} else {'✗ INACTIVE'})" -ForegroundColor $(if ($status -eq 1) {'Green'} else {'Red'})
        Write-Host "IsEmailVerified: $isEmailVerified $(if ($isEmailVerified -eq $true) {'✓ VERIFIED'} else {'✗ NOT VERIFIED'})" -ForegroundColor $(if ($isEmailVerified -eq $true) {'Green'} else {'Yellow'})
        Write-Host "ApprovedStatus: $approvedStatus" -ForegroundColor White

        Write-Host "`n--- PERSONAL INFO ---" -ForegroundColor Cyan
        Write-Host "FirstName: $($reader1['FirstName'])" -ForegroundColor White
        Write-Host "LastName: $($reader1['LastName'])" -ForegroundColor White

        Write-Host "`n--- ORGANIZATIONAL INFO ---" -ForegroundColor Cyan
        Write-Host "IsContractor: $($reader1['IsContractor'])" -ForegroundColor White
        Write-Host "EmployeeTitleId: $($reader1['EmployeeTitleId'])" -ForegroundColor White
        Write-Host "BranchLocationId: $($reader1['BranchLocationId'])" -ForegroundColor White
        Write-Host "DepartmentId: $($reader1['DepartmentId'])" -ForegroundColor White

        Write-Host "`n--- DATES ---" -ForegroundColor Cyan
        Write-Host "CreatedDate: $($reader1['CreatedDate'])" -ForegroundColor White
        Write-Host "UpdatedDate: $($reader1['UpdatedDate'])" -ForegroundColor White
        Write-Host "LastLoginTime: $($reader1['LastLoginTime'])" -ForegroundColor White

        Write-Host "`n--- APPROVAL INFO ---" -ForegroundColor Cyan
        Write-Host "ApprovedBy: $($reader1['ApprovedBy'])" -ForegroundColor White
        Write-Host "RejectReason: $($reader1['RejectReason'])" -ForegroundColor White

        # Decode password for verification
        Write-Host "`n--- PASSWORD VERIFICATION ---" -ForegroundColor Yellow
        $encodedPassword = $reader1['Password']
        if ($encodedPassword -ne $null -and $encodedPassword -ne "") {
            try {
                $decodedPassword = [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($encodedPassword))
                Write-Host "Decoded Password: $decodedPassword" -ForegroundColor Magenta
            } catch {
                Write-Host "Could not decode password (may not be Base64)" -ForegroundColor Red
            }
        }

    } else {
        Write-Host "User not found!" -ForegroundColor Red
    }
    $reader1.Close()

    # Query 2: Check for Role table and user roles
    Write-Host "`n=== ROLE INFORMATION ===" -ForegroundColor Yellow
    $query2 = @"
SELECT
    r.ID as RoleId,
    r.Name as RoleName,
    r.Description,
    ur.UserId
FROM Role r
INNER JOIN UserRole ur ON r.ID = ur.RoleId
WHERE ur.UserId = (SELECT ID FROM [User] WHERE EmailId = 'testlogin@test.com')
"@

    $command2 = $connection.CreateCommand()
    $command2.CommandText = $query2
    $reader2 = $command2.ExecuteReader()

    $hasRoles = $false
    while ($reader2.Read()) {
        $hasRoles = $true
        Write-Host "Role: $($reader2['RoleName']) (ID: $($reader2['RoleId']))" -ForegroundColor Cyan
        Write-Host "Description: $($reader2['Description'])" -ForegroundColor Gray
    }
    if (-not $hasRoles) {
        Write-Host "No roles assigned to user" -ForegroundColor Yellow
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
ORDER BY tc.CONSTRAINT_TYPE, tc.CONSTRAINT_NAME
"@

    $command3 = $connection.CreateCommand()
    $command3.CommandText = $query3
    $reader3 = $command3.ExecuteReader()

    while ($reader3.Read()) {
        Write-Host "$($reader3['CONSTRAINT_TYPE']): $($reader3['CONSTRAINT_NAME']) on column [$($reader3['COLUMN_NAME'])]" -ForegroundColor Gray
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

    $auditTablesFound = $false
    while ($reader5.Read()) {
        $auditTablesFound = $true
        Write-Host "Found table: $($reader5['TABLE_NAME'])" -ForegroundColor Cyan
    }
    if (-not $auditTablesFound) {
        Write-Host "No login/audit/history tables found" -ForegroundColor Gray
    }
    $reader5.Close()

    # Query 6: Check for stored procedures related to authentication
    Write-Host "`n=== AUTHENTICATION STORED PROCEDURES ===" -ForegroundColor Yellow
    $query6 = @"
SELECT
    name,
    type_desc,
    create_date,
    modify_date
FROM sys.objects
WHERE type = 'P'
    AND (name LIKE '%Login%' OR name LIKE '%Auth%' OR name LIKE '%User%')
ORDER BY name
"@

    $command6 = $connection.CreateCommand()
    $command6.CommandText = $query6
    $reader6 = $command6.ExecuteReader()

    $spFound = $false
    while ($reader6.Read()) {
        $spFound = $true
        Write-Host "Stored Procedure: $($reader6['name']) (Modified: $($reader6['modify_date']))" -ForegroundColor Cyan
    }
    if (-not $spFound) {
        Write-Host "No authentication-related stored procedures found" -ForegroundColor Gray
    }
    $reader6.Close()

    # Query 7: Count total users for context
    Write-Host "`n=== USER TABLE STATISTICS ===" -ForegroundColor Yellow
    $query7 = @"
SELECT
    COUNT(*) as TotalUsers,
    SUM(CASE WHEN IsEnable = 1 THEN 1 ELSE 0 END) as EnabledUsers,
    SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) as ActiveUsers,
    SUM(CASE WHEN IsEmailVerified = 1 THEN 1 ELSE 0 END) as VerifiedUsers
FROM [User]
"@

    $command7 = $connection.CreateCommand()
    $command7.CommandText = $query7
    $reader7 = $command7.ExecuteReader()

    if ($reader7.Read()) {
        Write-Host "Total Users: $($reader7['TotalUsers'])" -ForegroundColor White
        Write-Host "Enabled Users: $($reader7['EnabledUsers'])" -ForegroundColor Green
        Write-Host "Active Users: $($reader7['ActiveUsers'])" -ForegroundColor Green
        Write-Host "Email Verified Users: $($reader7['VerifiedUsers'])" -ForegroundColor Yellow
    }
    $reader7.Close()

    $connection.Close()
    Write-Host "`nConnection closed successfully" -ForegroundColor Green

} catch {
    Write-Host "`nError: $_" -ForegroundColor Red
    Write-Host $_.Exception.StackTrace -ForegroundColor Red
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}
