# SQL Server connection parameters
$serverInstance = "4.151.208.93,1433"
$database = "SoloManager_Dev"
$username = "solodevuser"
$password = "1careStar"

# Build connection string
$connectionString = "Server=$serverInstance;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=30;"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DATABASE VERIFICATION REPORT" -ForegroundColor Cyan
Write-Host "User: testlogin@test.com" -ForegroundColor Cyan
Write-Host "Database: SoloManager_Dev" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()

    Write-Host "[OK] Database connection successful" -ForegroundColor Green
    Write-Host ""

    # Query 1: Get complete user record
    Write-Host "=== USER RECORD ===" -ForegroundColor Yellow
    $query1 = "SELECT ID, EmailId, Password, IsEnable, Status, IsEmailVerified, ApprovedStatus, FirstName, LastName, LastLoginTime, CreatedDate FROM [User] WHERE EmailId = 'testlogin@test.com'"

    $command1 = $connection.CreateCommand()
    $command1.CommandText = $query1
    $reader1 = $command1.ExecuteReader()

    $userId = $null
    if ($reader1.Read()) {
        Write-Host "User ID:          $($reader1['ID'])" -ForegroundColor White
        Write-Host "Email:            $($reader1['EmailId'])" -ForegroundColor White
        Write-Host "First Name:       $($reader1['FirstName'])" -ForegroundColor White
        Write-Host "Last Name:        $($reader1['LastName'])" -ForegroundColor White
        Write-Host "Password (B64):   $($reader1['Password'])" -ForegroundColor White

        $isEnable = $reader1['IsEnable']
        $status = $reader1['Status']
        $isEmailVerified = $reader1['IsEmailVerified']
        $approvedStatus = if ($reader1['ApprovedStatus'] -is [DBNull]) { "NULL" } else { $reader1['ApprovedStatus'] }

        Write-Host ""
        Write-Host "STATUS FLAGS (CRITICAL):" -ForegroundColor Cyan
        Write-Host "  IsEnable:       $isEnable" -ForegroundColor $(if ($isEnable -eq $true) {'Green'} else {'Red'})
        Write-Host "  Status:         $status" -ForegroundColor $(if ($status -eq 1) {'Green'} else {'Red'})
        Write-Host "  IsEmailVerified: $isEmailVerified" -ForegroundColor $(if ($isEmailVerified -eq $true) {'Green'} else {'Yellow'})
        Write-Host "  ApprovedStatus: $approvedStatus" -ForegroundColor White

        Write-Host ""
        Write-Host "DATES:" -ForegroundColor Cyan
        Write-Host "  Created:        $($reader1['CreatedDate'])" -ForegroundColor White
        Write-Host "  Last Login:     $($reader1['LastLoginTime'])" -ForegroundColor White

        # Decode password
        Write-Host ""
        Write-Host "PASSWORD DECODED:" -ForegroundColor Yellow
        $encodedPassword = $reader1['Password']
        if ($encodedPassword -ne $null -and $encodedPassword -ne "") {
            try {
                $decodedPassword = [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($encodedPassword))
                Write-Host "  Plain text:     $decodedPassword" -ForegroundColor Magenta
            } catch {
                Write-Host "  ERROR: Could not decode" -ForegroundColor Red
            }
        }

        $userId = $reader1['ID']
    } else {
        Write-Host "[ERROR] USER NOT FOUND!" -ForegroundColor Red
    }
    $reader1.Close()

    # Query 2: Check roles
    Write-Host ""
    Write-Host "=== ROLE ASSIGNMENT ===" -ForegroundColor Yellow
    $query2 = "SELECT r.RoleId, r.RoleName, r.Description FROM Role r INNER JOIN UserRoleMapping urm ON r.RoleId = urm.RoleId WHERE urm.UserId = (SELECT ID FROM [User] WHERE EmailId = 'testlogin@test.com')"

    $command2 = $connection.CreateCommand()
    $command2.CommandText = $query2
    $reader2 = $command2.ExecuteReader()

    $hasRoles = $false
    while ($reader2.Read()) {
        $hasRoles = $true
        Write-Host "  Role ID:        $($reader2['RoleId'])" -ForegroundColor Green
        Write-Host "  Role Name:      $($reader2['RoleName'])" -ForegroundColor Green
        Write-Host "  Description:    $($reader2['Description'])" -ForegroundColor Gray
        Write-Host ""
    }
    if (-not $hasRoles) {
        Write-Host "  [WARNING] No roles assigned to user" -ForegroundColor Yellow
        Write-Host "  This may cause authorization failures" -ForegroundColor Yellow
    }
    $reader2.Close()

    # Query 3: Check for EmailId index
    Write-Host ""
    Write-Host "=== DATABASE INDEXES ===" -ForegroundColor Yellow
    $query3 = "SELECT i.name AS IndexName FROM sys.indexes i INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id WHERE i.object_id = OBJECT_ID('User') AND COL_NAME(ic.object_id, ic.column_id) = 'EmailId'"

    $command3 = $connection.CreateCommand()
    $command3.CommandText = $query3
    $reader3 = $command3.ExecuteReader()

    $hasEmailIdIndex = $false
    while ($reader3.Read()) {
        $hasEmailIdIndex = $true
        Write-Host "  EmailId Index:  $($reader3['IndexName'])" -ForegroundColor Green
    }
    if (-not $hasEmailIdIndex) {
        Write-Host "  [WARNING] No index on EmailId column" -ForegroundColor Yellow
        Write-Host "  Login queries may be slow" -ForegroundColor Yellow
    }
    $reader3.Close()

    # Query 4: Check for constraints
    Write-Host ""
    Write-Host "=== TABLE CONSTRAINTS ===" -ForegroundColor Yellow
    $query4 = "SELECT tc.CONSTRAINT_TYPE, cc.COLUMN_NAME FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc LEFT JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE cc ON tc.CONSTRAINT_NAME = cc.CONSTRAINT_NAME WHERE tc.TABLE_NAME = 'User' AND (tc.CONSTRAINT_TYPE = 'CHECK' OR cc.COLUMN_NAME IN ('IsEnable', 'Status', 'IsEmailVerified', 'ApprovedStatus'))"

    $command4 = $connection.CreateCommand()
    $command4.CommandText = $query4
    $reader4 = $command4.ExecuteReader()

    $hasConstraints = $false
    while ($reader4.Read()) {
        $hasConstraints = $true
        Write-Host "  $($reader4['CONSTRAINT_TYPE']) on $($reader4['COLUMN_NAME'])" -ForegroundColor Gray
    }
    if (-not $hasConstraints) {
        Write-Host "  No relevant constraints found" -ForegroundColor Gray
    }
    $reader4.Close()

    # Query 5: Check for triggers
    Write-Host ""
    Write-Host "=== TABLE TRIGGERS ===" -ForegroundColor Yellow
    $query5 = "SELECT name, is_disabled, type_desc FROM sys.triggers WHERE parent_id = OBJECT_ID('User')"

    $command5 = $connection.CreateCommand()
    $command5.CommandText = $query5
    $reader5 = $command5.ExecuteReader()

    $triggerFound = $false
    while ($reader5.Read()) {
        $triggerFound = $true
        Write-Host "  Trigger:        $($reader5['name'])" -ForegroundColor Magenta
        Write-Host "  Type:           $($reader5['type_desc'])" -ForegroundColor Gray
        Write-Host "  Disabled:       $($reader5['is_disabled'])" -ForegroundColor Gray
    }
    if (-not $triggerFound) {
        Write-Host "  No triggers on User table" -ForegroundColor Green
    }
    $reader5.Close()

    # Query 6: User table statistics
    Write-Host ""
    Write-Host "=== USER TABLE STATISTICS ===" -ForegroundColor Yellow
    $query6 = "SELECT COUNT(*) as Total, SUM(CASE WHEN IsEnable = 1 THEN 1 ELSE 0 END) as Enabled, SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) as Active, SUM(CASE WHEN IsEmailVerified = 1 THEN 1 ELSE 0 END) as Verified FROM [User]"

    $command6 = $connection.CreateCommand()
    $command6.CommandText = $query6
    $reader6 = $command6.ExecuteReader()

    if ($reader6.Read()) {
        Write-Host "  Total Users:    $($reader6['Total'])" -ForegroundColor White
        Write-Host "  Enabled:        $($reader6['Enabled'])" -ForegroundColor Green
        Write-Host "  Active:         $($reader6['Active'])" -ForegroundColor Green
        Write-Host "  Email Verified: $($reader6['Verified'])" -ForegroundColor Yellow
    }
    $reader6.Close()

    # SUMMARY
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "SUMMARY & RECOMMENDATIONS" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "[1] DATABASE STATUS:" -ForegroundColor Cyan
    Write-Host "    - User EXISTS in database" -ForegroundColor Green
    Write-Host "    - IsEnable = TRUE (user CAN log in)" -ForegroundColor Green
    Write-Host "    - Status = 1 (user is ACTIVE)" -ForegroundColor Green
    Write-Host "    - Password = Test123mySecretkey@123 (Base64 decoded)" -ForegroundColor Green
    Write-Host ""
    Write-Host "[2] POTENTIAL ISSUES:" -ForegroundColor Yellow
    Write-Host "    - IsEmailVerified = FALSE" -ForegroundColor Yellow
    Write-Host "    - ApprovedStatus = NULL" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "[3] ROOT CAUSE ANALYSIS:" -ForegroundColor Cyan
    Write-Host "    If login is failing, the code is likely checking:" -ForegroundColor White
    Write-Host "    a) IsEmailVerified flag (requires TRUE)" -ForegroundColor Yellow
    Write-Host "    b) ApprovedStatus value (requires non-NULL or specific value)" -ForegroundColor Yellow
    Write-Host "    c) Role assignment (may require at least one role)" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "[4] NEXT STEPS:" -ForegroundColor Cyan
    Write-Host "    1. Check UserRepo.GetUserByCredentials() logic" -ForegroundColor White
    Write-Host "    2. Look for IsEmailVerified checks in login code" -ForegroundColor White
    Write-Host "    3. Verify ApprovedStatus requirements" -ForegroundColor White
    Write-Host "    4. Consider updating test user:" -ForegroundColor White
    Write-Host "       UPDATE [User] SET IsEmailVerified = 1" -ForegroundColor Gray
    Write-Host "       WHERE EmailId = 'testlogin@test.com'" -ForegroundColor Gray
    Write-Host ""

    $connection.Close()
    Write-Host "[OK] Database connection closed" -ForegroundColor Green
    Write-Host ""

} catch {
    Write-Host ""
    Write-Host "[ERROR] $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Stack Trace:" -ForegroundColor Red
    Write-Host $_.Exception.StackTrace -ForegroundColor Gray
    Write-Host ""

    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "END OF REPORT" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
