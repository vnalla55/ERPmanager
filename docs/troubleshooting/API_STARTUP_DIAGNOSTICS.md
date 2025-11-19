# API Startup Diagnostics Guide

**Purpose:** Troubleshoot Rogue.API startup issues, particularly database connection hangs and timeouts.

**Quick Links:**
- [Diagnostic Output](#diagnostic-output-guide)
- [Common Issues](#common-startup-issues)
- [Database Verification](#database-verification)
- [Connection Pool Analysis](#connection-pool-analysis)

---

## Diagnostic Output Guide

The API prints [DIAGNOSTIC] messages during startup. These indicate progress through each initialization step.

### Expected Startup Sequence

```
[DIAGNOSTIC] Step 1: Creating WebApplication builder
[DIAGNOSTIC] Step 2: Configuring Serilog
[DIAGNOSTIC] Step 3: Adding Controllers with System.Text.Json
[DIAGNOSTIC] Step 4: Adding Endpoints API Explorer
[DIAGNOSTIC] Step 5: Adding Swagger
[DIAGNOSTIC] Step 6: Swagger configured with System.Text.Json
[DIAGNOSTIC] Step 7: Configuring AppSettings
[DIAGNOSTIC] Step 8: Configuring DbContext WITHOUT compiled model
[DIAGNOSTIC] Step 9: DbContext configured successfully
[DIAGNOSTIC] Step 10: Registering repositories and helpers
[DIAGNOSTIC] Step 11: All repositories registered
[DIAGNOSTIC] Step 11.5: Configuring resilient HttpClients with Polly policies
[DIAGNOSTIC] Step 11.6: Resilient HttpClients configured successfully
[DIAGNOSTIC] Step 12: Adding memory cache and CORS
[DIAGNOSTIC] Step 12.5: Hangfire DISABLED for startup troubleshooting
[DIAGNOSTIC] Step 13: Mock BackgroundJobClient registered (Hangfire disabled)
[DIAGNOSTIC] Step 14: Configuring JWT authentication
[DIAGNOSTIC] Step 15: JWT authentication configured
[DIAGNOSTIC] Step 16: Building WebApplication
[DIAGNOSTIC] Step 17: WebApplication built successfully
[DIAGNOSTIC] Step 18: Configuring middleware pipeline
[DIAGNOSTIC] Step 19: Hangfire dashboard DISABLED (services not registered)
[DIAGNOSTIC] Step 19: Endpoints mapped
[DIAGNOSTIC] Step 20: Starting application - calling app.Run()
[DIAGNOSTIC] Step 21: Application stopped
```

### Timeout Location Analysis

**If startup hangs, identify WHICH step it stops at:**

| Diagnostic Step | Likely Cause | Time > 30s |
|-----------------|-------------|-----------|
| Step 1-7 | Serilog/Controllers config | Very unlikely |
| **Step 8-9** | **DbContext initialization** | **MOST COMMON** |
| Step 10-11 | Repository registration | Unlikely |
| Step 11.5-11.6 | HttpClient Polly policies | Possible (slow network) |
| **Step 12.5** | **Hangfire initialization** | **COMMON** |
| Step 20 | app.Run() waiting for requests | Expected (not a hang) |

---

## Common Startup Issues

### Issue 1: Hangs at "Step 9: DbContext configured successfully"

**Symptom:** Console prints Step 8, then freezes for 30+ seconds before timeout

**Root Cause:** Database connection or model compilation blocking

**Solutions:**

1. **Verify Database Connectivity**
   ```powershell
   # Test TCP connection to database server
   Test-NetConnection -ComputerName 4.151.208.93 -Port 1433

   # Test SQL Server login
   sqlcmd -S 4.151.208.93,1433 -U solodevuser -P 1careStar -d SoloManager_Dev -Q "SELECT @@VERSION"
   ```

2. **Check Connection String in appsettings.json**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
     }
   }
   ```

3. **Verify Firewall Allows 1433**
   ```powershell
   # Windows Firewall check
   netstat -an | grep 1433

   # If no connection, allow firewall rule:
   New-NetFirewallRule -DisplayName "SQL Server 1433" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
   ```

4. **Check Connection Pool Exhaustion**
   ```sql
   SELECT COUNT(*) as ActiveConnections
   FROM sys.dm_exec_connections
   WHERE database_id = DB_ID('SoloManager_Dev')
   ```
   If count > 80 (near Max Pool Size of 100), restart SQL Server or API

5. **Increase Command Timeout (Temporary)**
   Edit Program.cs line 109:
   ```csharp
   sqlOptions.CommandTimeout(120); // Increase from 60 to 120 seconds
   ```

---

### Issue 2: Hangs at "Step 12.5: Hangfire DISABLED"

**Symptom:** Reaches Hangfire disabled message, then hangs before Step 13

**Root Cause:** Usually means previous step (step 11.6) took too long, hanging on current thread

**Solutions:**

1. **Check Network Latency**
   ```powershell
   # Measure latency to database server
   ping 4.151.208.93

   # Should be <50ms for local network
   ```

2. **Restart SQL Server Service**
   ```powershell
   # Stop
   net stop MSSQLSERVER

   # Start
   net start MSSQLSERVER
   ```

3. **Clear Cached Connections**
   - Close any SSMS connections to SoloManager_Dev
   - Close any other apps connecting to database

---

### Issue 3: "Connection timeout expired" Error

**Symptom:**
```
System.Data.SqlClient.SqlException: Timeout expired. The timeout period elapsed
prior to obtaining a connection from the pool.
```

**Root Cause:** Connection pool exhausted (100 connections in use)

**Solutions:**

1. **Check Active Connections**
   ```powershell
   # Open SSMS and run:
   SELECT COUNT(*) FROM sys.dm_exec_connections WHERE database_id = DB_ID('SoloManager_Dev')
   ```

2. **Kill Idle Connections**
   ```sql
   DECLARE @kill varchar(8000) = '';
   SELECT @kill = @kill + 'KILL ' + CONVERT(varchar(5), session_id) + ';'
   FROM sys.dm_exec_sessions
   WHERE database_id = DB_ID('SoloManager_Dev')
     AND session_id > 50 -- Skip system sessions
   EXECUTE(@kill);
   ```

3. **Reduce Pool Size (Short-term)**
   Edit appsettings.json connection string:
   ```
   Max Pool Size=50;
   ```
   (Then increase after API is stable)

4. **Implement Connection Leak Detection**
   Add logging to identify unclosed connections:
   ```csharp
   // In Startup.cs
   options.LogTo(Console.WriteLine, new[] { RelationalEventId.CommandExecuting });
   ```

---

### Issue 4: "Login failed for user 'solodevuser'"

**Symptom:**
```
SqlException: Login failed for user 'solodevuser'.
Reason: Server not accessible from this login time.
```

**Root Cause:** SQL Server authentication disabled or user permissions issue

**Solutions:**

1. **Verify SQL Server Authentication is Enabled**
   - Open SQL Server Management Studio
   - Right-click server → Properties
   - Select "Security" page
   - Ensure "SQL Server and Windows Authentication mode" is selected

2. **Verify User Credentials**
   ```sql
   -- In SSMS, connect as sa, then:
   SELECT * FROM sys.sql_logins WHERE name = 'solodevuser'

   -- Check if login is enabled
   SELECT is_disabled FROM sys.sql_logins WHERE name = 'solodevuser'
   ```

3. **Reset User Password**
   ```sql
   ALTER LOGIN solodevuser WITH PASSWORD = '1careStar'
   ```

4. **Grant Database Access**
   ```sql
   USE SoloManager_Dev
   CREATE USER [solodevuser] FOR LOGIN [solodevuser]
   ALTER ROLE db_owner ADD MEMBER [solodevuser]
   ```

---

### Issue 5: "Cannot find table 'dbo.User'"

**Symptom:**
```
SqlException: Invalid object name 'dbo.User'.
```

**Root Cause:** Connected to wrong database or schema doesn't match

**Solutions:**

1. **Verify Connected Database**
   ```sql
   SELECT DB_NAME() -- Should return: SoloManager_Dev
   ```

2. **Verify User Table Exists**
   ```sql
   SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
   WHERE TABLE_NAME = 'User' AND TABLE_SCHEMA = 'dbo'
   ```

3. **Check Connection String**
   - Verify `Database=SoloManager_Dev` in connection string
   - Not `Database=Constructflo` or other database

4. **Run EF Core Migrations**
   ```powershell
   cd Rogue.API
   dotnet ef database update
   ```

---

## Database Verification

### Quick Health Check Script

Run this in PowerShell to verify database is ready:

```powershell
$connString = 'Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;Connection Timeout=10;'
$conn = New-Object System.Data.SqlClient.SqlConnection($connString)

try {
    $conn.Open()
    Write-Host "✓ Database connection successful"

    $cmd = $conn.CreateCommand()

    # Check table count
    $cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES"
    $tableCount = $cmd.ExecuteScalar()
    Write-Host "✓ Total tables: $tableCount"

    # Check User table
    $cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'User'"
    $userTableExists = $cmd.ExecuteScalar()
    if ($userTableExists -eq 1) {
        Write-Host "✓ User table exists"
    } else {
        Write-Host "✗ User table NOT FOUND"
    }

    # Check Hangfire schema
    $cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Scheduler'"
    $schedulerCount = $cmd.ExecuteScalar()
    Write-Host "✓ Hangfire Scheduler tables: $schedulerCount"

    $conn.Close()
}
catch {
    Write-Host "✗ Database connection failed:"
    Write-Host $_.Exception.Message
}
```

---

## Connection Pool Analysis

### Monitor Connection Pool Usage

Add this to Program.cs for real-time connection monitoring:

```csharp
// Add periodic connection pool reporting
_ = Task.Run(async () =>
{
    while (true)
    {
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
            var connection = db.Database.GetDbConnection() as System.Data.SqlClient.SqlConnection;

            // Log pool statistics
            Log.Information("Connection Pool: Open={Open}, Max={Max}",
                connection?.State, 100);
        }
        await Task.Delay(TimeSpan.FromMinutes(1));
    }
});
```

### Identify Connection Leaks

```sql
-- Run in SSMS to see who's holding connections
SELECT
    session_id,
    login_name,
    program_name,
    client_interface_name,
    STATUS
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('SoloManager_Dev')
ORDER BY session_id
```

---

## Hangfire Diagnostics

### When Hangfire is Enabled

**Expected Startup Step:**
```
[DIAGNOSTIC] Step 12.5a: Configuring Hangfire services
[DIAGNOSTIC] Step 12.5b: Adding Hangfire server with single worker
[DIAGNOSTIC] Step 12.5c: Hangfire services added successfully
```

**If Hangfire Hangs:**

1. **Check Hangfire Lock**
   ```sql
   SELECT * FROM Scheduler.Hash
   WHERE Key LIKE '%lock%'
   ```

2. **Clear Locks (Last Resort)**
   ```sql
   DELETE FROM Scheduler.Hash
   WHERE Key LIKE '%lock%'
   ```

3. **Verify Scheduler Schema**
   ```sql
   SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
   WHERE TABLE_SCHEMA = 'Scheduler'
   -- Should return 11
   ```

---

## Performance Metrics

### Expected Startup Times

| Phase | Duration | Status |
|-------|----------|--------|
| WebApplication builder | <100ms | ✓ Fast |
| Serilog config | <500ms | ✓ Fast |
| Controllers/JSON | <200ms | ✓ Fast |
| DbContext init | <1000ms | ✓ Fast |
| Repositories | <500ms | ✓ Fast |
| HttpClients | <500ms | ✓ Fast |
| Authentication | <200ms | ✓ Fast |
| **Total to app.Run()** | **< 5 seconds** | ✓ Target |

**If total > 15 seconds:** Database connectivity issue

---

## Next Steps

1. **Run diagnostic sequence above**
2. **Identify which step times out**
3. **Apply relevant solution**
4. **Restart API and verify startup**
5. **Check `/swagger` endpoint responds in <2 seconds**

---

**Document Location:** `docs/troubleshooting/API_STARTUP_DIAGNOSTICS.md`
**Last Updated:** 2025-11-18
