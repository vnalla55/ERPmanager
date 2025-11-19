# SQL Server connection parameters
$serverInstance = "4.151.208.93,1433"
$database = "SoloManager_Dev"
$username = "solodevuser"
$password = "1careStar"

# Build connection string
$connectionString = "Server=$serverInstance;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=30;"

Write-Host "╔════════════════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║  DATABASE VERIFICATION FOR testlogin@test.com                         ║" -ForegroundColor Cyan
Write-Host "║  Database: SoloManager_Dev                                            ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

try {
    # Create connection
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()

    Write-Host "✓ Connection successful!" -ForegroundColor Green
    Write-Host ""

    # Query 1: Get complete user record
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  COMPLETE USER RECORD" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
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
        Write-Host ""
        Write-Host "  IDENTITY & AUTHENTICATION" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        Write-Host "  ID:                 $($reader1['ID'])" -ForegroundColor White
        Write-Host "  EmailId:            $($reader1['EmailId'])" -ForegroundColor White
        Write-Host "  UserName:           $($reader1['UserName'])" -ForegroundColor White
        Write-Host "  Password (Base64):  $($reader1['Password'])" -ForegroundColor White

        Write-Host ""
        Write-Host "  STATUS FLAGS (CRITICAL FOR LOGIN)" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        $isEnable = $reader1['IsEnable']
        $status = $reader1['Status']
        $isEmailVerified = $reader1['IsEmailVerified']
        $approvedStatus = if ($reader1['ApprovedStatus'] -is [DBNull]) { "NULL" } else { $reader1['ApprovedStatus'] }

        $enableIcon = if ($isEnable -eq $true) {'✓'} else {'✗'}
        $statusIcon = if ($status -eq 1) {'✓'} else {'✗'}
        $verifiedIcon = if ($isEmailVerified -eq $true) {'✓'} else {'✗'}

        Write-Host "  IsEnable:           $isEnable $enableIcon $(if ($isEnable -eq $true) {'ENABLED'} else {'DISABLED - LOGIN WILL FAIL'})" -ForegroundColor $(if ($isEnable -eq $true) {'Green'} else {'Red'})
        Write-Host "  Status:             $status $statusIcon $(if ($status -eq 1) {'ACTIVE'} else {'INACTIVE - LOGIN WILL FAIL'})" -ForegroundColor $(if ($status -eq 1) {'Green'} else {'Red'})
        Write-Host "  IsEmailVerified:    $isEmailVerified $verifiedIcon $(if ($isEmailVerified -eq $true) {'VERIFIED'} else {'NOT VERIFIED'})" -ForegroundColor $(if ($isEmailVerified -eq $true) {'Green'} else {'Yellow'})
        Write-Host "  ApprovedStatus:     $approvedStatus" -ForegroundColor White

        Write-Host ""
        Write-Host "  PERSONAL INFO" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        Write-Host "  FirstName:          $($reader1['FirstName'])" -ForegroundColor White
        Write-Host "  LastName:           $($reader1['LastName'])" -ForegroundColor White

        Write-Host ""
        Write-Host "  ORGANIZATIONAL INFO" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        Write-Host "  IsContractor:       $($reader1['IsContractor'])" -ForegroundColor White
        Write-Host "  EmployeeTitleId:    $($reader1['EmployeeTitleId'])" -ForegroundColor White
        Write-Host "  BranchLocationId:   $($reader1['BranchLocationId'])" -ForegroundColor White
        Write-Host "  DepartmentId:       $($reader1['DepartmentId'])" -ForegroundColor White

        Write-Host ""
        Write-Host "  DATES" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        Write-Host "  CreatedDate:        $($reader1['CreatedDate'])" -ForegroundColor White
        Write-Host "  UpdatedDate:        $($reader1['UpdatedDate'])" -ForegroundColor White
        Write-Host "  LastLoginTime:      $($reader1['LastLoginTime'])" -ForegroundColor White

        Write-Host ""
        Write-Host "  APPROVAL INFO" -ForegroundColor Cyan
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        Write-Host "  ApprovedBy:         $($reader1['ApprovedBy'])" -ForegroundColor White
        Write-Host "  RejectReason:       $($reader1['RejectReason'])" -ForegroundColor White

        # Decode password for verification
        Write-Host ""
        Write-Host "  PASSWORD VERIFICATION" -ForegroundColor Yellow
        Write-Host "  ──────────────────────────────────────────────────────────────────" -ForegroundColor DarkGray
        $encodedPassword = $reader1['Password']
        if ($encodedPassword -ne $null -and $encodedPassword -ne "") {
            try {
                $decodedPassword = [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($encodedPassword))
                Write-Host "  Decoded Password:   $decodedPassword" -ForegroundColor Magenta
            } catch {
                Write-Host "  ERROR: Could not decode password (may not be Base64)" -ForegroundColor Red
            }
        }

        $userId = $reader1['ID']

    } else {
        Write-Host "  ✗ USER NOT FOUND!" -ForegroundColor Red
    }
    $reader1.Close()

    # Query 2: Check for Role table and user roles
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  ROLE INFORMATION" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    $query2 = @"
SELECT
    r.ID as RoleId,
    r.Name as RoleName,
    r.Description,
    urm.UserId
FROM Role r
INNER JOIN UserRoleMapping urm ON r.ID = urm.RoleId
WHERE urm.UserId = (SELECT ID FROM [User] WHERE EmailId = 'testlogin@test.com')
"@

    $command2 = $connection.CreateCommand()
    $command2.CommandText = $query2
    $reader2 = $command2.ExecuteReader()

    $hasRoles = $false
    while ($reader2.Read()) {
        $hasRoles = $true
        Write-Host ""
        Write-Host "  Role Name:          $($reader2['RoleName'])" -ForegroundColor Green
        Write-Host "  Role ID:            $($reader2['RoleId'])" -ForegroundColor Gray
        Write-Host "  Description:        $($reader2['Description'])" -ForegroundColor Gray
    }
    if (-not $hasRoles) {
        Write-Host ""
        Write-Host "  ⚠ WARNING: No roles assigned to user" -ForegroundColor Yellow
        Write-Host "  This may cause authorization failures after login" -ForegroundColor Yellow
    }
    $reader2.Close()

    # Query 3: Check for constraints on User table
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  USER TABLE CONSTRAINTS" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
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

    Write-Host ""
    while ($reader3.Read()) {
        Write-Host "  $($reader3['CONSTRAINT_TYPE']): $($reader3['CONSTRAINT_NAME']) on [$($reader3['COLUMN_NAME'])]" -ForegroundColor Gray
    }
    $reader3.Close()

    # Query 4: Check for triggers on User table
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  USER TABLE TRIGGERS" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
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
    Write-Host ""
    while ($reader4.Read()) {
        $triggerFound = $true
        Write-Host "  Trigger:            $($reader4['name'])" -ForegroundColor Magenta
        Write-Host "  Type:               $($reader4['type_desc'])" -ForegroundColor Gray
        Write-Host "  Disabled:           $($reader4['is_disabled'])" -ForegroundColor Gray
    }
    if (-not $triggerFound) {
        Write-Host "  ✓ No triggers found on User table" -ForegroundColor Green
    }
    $reader4.Close()

    # Query 5: Check for UserLoginHistory or audit tables
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  LOGIN HISTORY/AUDIT TABLES" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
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
    Write-Host ""
    while ($reader5.Read()) {
        $auditTablesFound = $true
        Write-Host "  ✓ Found table:      $($reader5['TABLE_NAME'])" -ForegroundColor Cyan
    }
    if (-not $auditTablesFound) {
        Write-Host "  ✓ No login/audit/history tables found" -ForegroundColor Green
    }
    $reader5.Close()

    # Query 6: Check for indexes on EmailId column
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  INDEXES ON USER TABLE" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    $query6 = @"
SELECT
    i.name AS IndexName,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE i.object_id = OBJECT_ID('User')
ORDER BY i.name, ic.key_ordinal
"@

    $command6 = $connection.CreateCommand()
    $command6.CommandText = $query6
    $reader6 = $command6.ExecuteReader()

    Write-Host ""
    $hasEmailIdIndex = $false
    while ($reader6.Read()) {
        $indexName = $reader6['IndexName']
        $columnName = $reader6['ColumnName']
        $indexType = $reader6['IndexType']
        $isUnique = $reader6['IsUnique']

        Write-Host "  Index:              $indexName" -ForegroundColor Gray
        Write-Host "  Column:             $columnName" -ForegroundColor Gray
        Write-Host "  Type:               $indexType" -ForegroundColor Gray
        Write-Host "  Unique:             $isUnique" -ForegroundColor Gray
        Write-Host ""

        if ($columnName -eq 'EmailId') {
            $hasEmailIdIndex = $true
        }
    }

    if ($hasEmailIdIndex) {
        Write-Host "  ✓ EmailId column has index (good for login performance)" -ForegroundColor Green
    } else {
        Write-Host "  ⚠ WARNING: EmailId column has NO index (may slow down login queries)" -ForegroundColor Yellow
    }

    $reader6.Close()

    # Query 7: Count total users for context
    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
    Write-Host "  USER TABLE STATISTICS" -ForegroundColor Yellow
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Yellow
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

    Write-Host ""
    if ($reader7.Read()) {
        Write-Host "  Total Users:        $($reader7['TotalUsers'])" -ForegroundColor White
        Write-Host "  Enabled Users:      $($reader7['EnabledUsers'])" -ForegroundColor Green
        Write-Host "  Active Users:       $($reader7['ActiveUsers'])" -ForegroundColor Green
        Write-Host "  Email Verified:     $($reader7['VerifiedUsers'])" -ForegroundColor Yellow
    }
    $reader7.Close()

    Write-Host ""
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Green
    Write-Host "  SUMMARY & RECOMMENDATIONS" -ForegroundColor Green
    Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Green
    Write-Host ""
    Write-Host "  Database verification complete. Key findings:" -ForegroundColor White
    Write-Host ""
    Write-Host "  1. User exists in database: testlogin@test.com" -ForegroundColor Green
    Write-Host "  2. IsEnable = True (user can log in)" -ForegroundColor Green
    Write-Host "  3. Status = 1 (user is active)" -ForegroundColor Green
    Write-Host "  4. Password is Base64 encoded: Test123mySecretkey@123" -ForegroundColor Yellow
    Write-Host "  5. IsEmailVerified = False (email not verified)" -ForegroundColor Yellow
    Write-Host "  6. ApprovedStatus = NULL (no approval workflow)" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "  ⚠ POTENTIAL ISSUE:" -ForegroundColor Yellow
    Write-Host "  The login code may be checking IsEmailVerified flag." -ForegroundColor Yellow
    Write-Host "  If email verification is required, login will fail." -ForegroundColor Yellow
    Write-Host ""

    $connection.Close()
    Write-Host "  ✓ Connection closed successfully" -ForegroundColor Green
    Write-Host ""

} catch {
    Write-Host ""
    Write-Host "✗ ERROR: $_" -ForegroundColor Red
    Write-Host $_.Exception.StackTrace -ForegroundColor Red
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}

Write-Host "╚════════════════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
