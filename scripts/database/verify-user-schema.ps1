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

    # Query: Check User table schema to get actual column names
    Write-Host "`n=== USER TABLE SCHEMA (ALL COLUMNS) ===" -ForegroundColor Yellow
    $query = @"
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'User'
ORDER BY ORDINAL_POSITION
"@

    $command = $connection.CreateCommand()
    $command.CommandText = $query
    $reader = $command.ExecuteReader()

    Write-Host "`nColumn Name | Data Type | Nullable | Max Length | Default" -ForegroundColor Cyan
    Write-Host "----------------------------------------------------------------" -ForegroundColor Cyan

    while ($reader.Read()) {
        $colName = $reader['COLUMN_NAME']
        $dataType = $reader['DATA_TYPE']
        $nullable = $reader['IS_NULLABLE']
        $maxLength = $reader['CHARACTER_MAXIMUM_LENGTH']
        $default = $reader['COLUMN_DEFAULT']

        Write-Host "$colName | $dataType | $nullable | $maxLength | $default"
    }
    $reader.Close()

    $connection.Close()
    Write-Host "`nConnection closed successfully" -ForegroundColor Green

} catch {
    Write-Host "Error: $_" -ForegroundColor Red
    if ($connection.State -eq 'Open') {
        $connection.Close()
    }
}
