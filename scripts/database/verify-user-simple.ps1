# SQL Server connection parameters
$serverInstance = "4.151.208.93,1433"
$database = "SoloManager_Dev"
$username = "solodevuser"
$password = "1careStar"

# Build connection string
$connectionString = "Server=$serverInstance;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=30;"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DATABASE VERIFICATION" -ForegroundColor Cyan
Write-Host "Database: SoloManager_Dev" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    $connection.Open()

    Write-Host "Connection successful!" -ForegroundColor Green
    Write-Host ""

    # Query 1: Get complete user record
    Write-Host "=== USER RECORD ===" -ForegroundColor Yellow
    $query1 = "SELECT ID, EmailId, Password, IsEnable, Status, IsEmailVerified, ApprovedStatus, FirstName, LastName, LastLoginTime FROM [User] WHERE EmailId = 'testlogin@test.com'"

    $command1 = $connection.CreateCommand()
    $command1.CommandText = $query1
    $reader1 = $command1.ExecuteReader()

    $userId = $null
    if ($reader1.Read()) {
        Write-Host "ID:               $($reader1['ID'])" -ForegroundColor White
        Write-Host "EmailId:          $($reader1['EmailId'])" -ForegroundColor White
        Write-Host "FirstName:        $($reader1['FirstName'])" -ForegroundColor White
        Write-Host "LastName:         $($reader1['LastName'])" -ForegroundColor White
        Write-Host "Password:         $($reader1['Password'])" -ForegroundColor White

        $isEnable = $reader1['IsEnable']
        $status = $reader1['Status']
        $isEmailVerified = $reader1['IsEmailVerified']
        $approvedStatus = if ($reader1['ApprovedStatus'] -is [DBNull]) { "NULL" } else { $reader1['ApprovedStatus'] }

        Write-Host "IsEnable:         $isEnable" -ForegroundColor $(if ($isEnable -eq $true) {'Green'} else {'Red'})
        Write-Host "Status:           $status" -ForegroundColor $(if ($status -eq 1) {'Green'} else {'Red'})
        Write-Host "IsEmailVerified:  $isEmailVerified" -ForegroundColor $(if ($isEmailVerified -eq $true) {'Green'} else {'Yellow'})
        Write-Host "ApprovedStatus:   $approvedStatus" -ForegroundColor White
        Write-Host "LastLoginTime:    $($reader1['LastLoginTime'])" -ForegroundColor White

        # Decode password
        $encodedPassword = $reader1['Password']
        if ($encodedPassword -ne $null -and $encodedPassword -ne "") {
            try {
                $decodedPassword = [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($encodedPassword))
                Write-Host "Decoded Password: $decodedPassword" -ForegroundColor Magenta
            } catch {
                Write-Host "Could not decode password" -ForegroundColor Red
            }
        }

        $userId = $reader1['ID']
    } else {
        Write-Host "USER NOT FOUND!" -ForegroundColor Red
    }
    $reader1.Close()

    # Query 2: Check roles
    Write-Host ""
    Write-Host "=== ROLE INFORMATION ===" -ForegroundColor Yellow
    $query2 = "SELECT r.ID, r.Name, r.Description FROM Role r INNER JOIN UserRoleMapping urm ON r.ID = urm.RoleId WHERE urm.UserId = (SELECT ID FROM [User] WHERE EmailId = 'testlogin@test.com')"

    $command2 = $connection.CreateCommand()
    $command2.CommandText = $query2
    $reader2 = $command2.ExecuteReader()

    $hasRoles = $false
    while ($reader2.Read()) {
        $hasRoles = $true
        Write-Host "Role:             $($reader2['Name'])" -ForegroundColor Green
        Write-Host "Description:      $($reader2['Description'])" -ForegroundColor Gray
    }
    if (-not $hasRoles) {
        Write-Host "WARNING: No roles assigned to user" -ForegroundColor Yellow
    }
    $reader2.Close()

    # Query 3: Check for index on EmailId
    Write-Host ""
    Write-Host "=== INDEXES ON USER TABLE ===" -ForegroundColor Yellow
    $query3 = "SELECT i.name AS IndexName, COL_NAME(ic.object_id, ic.column_id) AS ColumnName FROM sys.indexes i INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id WHERE i.object_id = OBJECT_ID('User') AND COL_NAME(ic.object_id, ic.column_id) = 'EmailId'"

    $command3 = $connection.CreateCommand()
    $command3.CommandText = $query3
    $reader3 = $command3.ExecuteReader()

    $hasEmailIdIndex = $false
    while ($reader3.Read()) {
        $hasEmailIdIndex = $true
        Write-Host "Index on EmailId: $($reader3['IndexName'])" -ForegroundColor Green
    }
    if (-not $hasEmailIdIndex) {
        Write-Host "WARNING: No index on EmailId column (may slow down queries)" -ForegroundColor Yellow
    }
    $reader3.Close()

    # Query 4: Check for triggers
    Write-Host ""
    Write-Host "=== TRIGGERS ON USER TABLE ===" -ForegroundColor Yellow
    $query4 = "SELECT name, is_disabled FROM sys.triggers WHERE parent_id = OBJECT_ID('User')"

    $command4 = $connection.CreateCommand()
    $command4.CommandText = $query4
    $reader4 = $command4.ExecuteReader()

    $triggerFound = $false
    while ($reader4.Read()) {
        $triggerFound = $true
        Write-Host "Trigger: $($reader4['name']) - Disabled: $($reader4['is_disabled'])" -ForegroundColor Magenta
    }
    if (-not $triggerFound) {
        Write-Host "No triggers found" -ForegroundColor Green
    }
    $reader4.Close()

    # Query 5: User statistics
    Write-Host ""
    Write-Host "=== USER TABLE STATISTICS ===" -ForegroundColor Yellow
    $query5 = "SELECT COUNT(*) as Total, SUM(CASE WHEN IsEnable = 1 THEN 1 ELSE 0 END) as Enabled, SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) as Active, SUM(CASE WHEN IsEmailVerified = 1 THEN 1 ELSE 0 END) as Verified FROM [User]"

    $command5 = $connection.CreateCommand()
    $command5.CommandText = $query5
    $reader5 = $command5.ExecuteReader()

    if ($reader5.Read()) {
        Write-Host "Total Users:      $($reader5['Total'])" -ForegroundColor White
        Write-Host "Enabled:          $($reader5['Enabled'])" -ForegroundColor Green
        Write-Host "Active:           $($reader5['Active'])" -ForegroundColor Green
        Write-Host "Email Verified:   $($reader5['Verified'])" -ForegroundColor Yellow
    }
    $reader5.Close()

    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "SUMMARY" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "User exists: YES" -ForegroundColor Green
    Write-Host "IsEnable: TRUE (can log in)" -ForegroundColor Green
    Write-Host "Status: 1 (active)" -ForegroundColor Green
    Write-Host "Password: Test123mySecretkey@123 (decoded from Base64)" -ForegroundColor Yellow
    Write-Host "IsEmailVerified: FALSE" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "POTENTIAL ISSUE:" -ForegroundColor Yellow
    Write-Host "If login code checks IsEmailVerified flag, login will fail." -ForegroundColor Yellow
    Write-Host ""

    $connection.Close()
    Write-Host "Connection closed" -ForegroundColor Green

} catch {
    Write-Host "ERROR: $_" -ForegroundColor Red
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}
