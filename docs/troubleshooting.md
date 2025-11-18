# Troubleshooting Common Issues

**Last Updated:** 2025-11-18

This document provides solutions for common issues encountered during SoloManager development.

---

## Startup and Login Issues

### DLL File Lock During Build
**Symptom:** Build fails with error `MSB3027: Could not copy "Rogue.Common.dll"... The file is locked by: "Rogue.API (PID)"`

**Root Cause:** Running application processes (Rogue.API or Rogue.Web) have locked the DLL files, preventing the build system from updating them.

**Solution:**
```powershell
# Step 1: Stop all running dotnet processes
Get-Process -Name "dotnet" | Stop-Process -Force

# Step 2: Clean the solution
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
dotnet clean Rogue.sln

# Step 3: Rebuild
dotnet build Rogue.sln
```

**Prevention:**
- Always stop running applications (Ctrl+C) before rebuilding
- Don't close terminals - use Ctrl+C to properly stop the process
- When modifying `Rogue.Common`, stop BOTH API and Web before rebuilding

---

### Application "Hangs" at Step 20
**Symptom:** Console shows `[DIAGNOSTIC] Step 20: Starting application - calling app.Run()` and then appears stuck with no further output.

**Root Cause:** This is **NOT a bug** - it's normal behavior! `app.Run()` is a blocking call that starts the web server and keeps it running indefinitely.

**Understanding:**
- `app.Run()` = "Open the restaurant and wait for customers"
- The server is waiting for HTTP requests
- Console won't show "Step 21" until you manually stop the server (Ctrl+C)

**Verification:**
```powershell
# In a separate terminal or browser, test if server is responding:
curl https://localhost:44365/swagger  # For API
# OR
# Navigate browser to https://localhost:5002  # For Web
```

**Expected Behavior:**
- API should respond at https://localhost:44365
- Swagger UI should be accessible
- Web app should respond at https://localhost:5002
- Console remains at "Step 20" - this is correct!

---

### Login Returns 400 "Email or Password is Wrong"
**Symptom:** Login fails in development environment with credentials that work in staging/production.

**Root Cause:** Password encryption in `CommonMethods.Encrypt()` appends a secret key before Base64 encoding. Development and staging databases may have passwords encrypted with different keys or during different migrations.

**Diagnosis Steps:**

1. **Check API console for debug output:**
```
[PASSWORD DEBUG] Input: 'YourPassword'
[PASSWORD DEBUG] Encrypted (generated): '[Base64 string]'
[PASSWORD DEBUG] Expected (database): '[Base64 string]'
[PASSWORD DEBUG] Match: False/True
```

2. **Verify database password:**
```sql
SELECT EmailId, Password, FirstName, LastName
FROM [User]
WHERE EmailId = 'your.email@domain.com'
```

3. **Decode the stored password:**
```csharp
// Password format: Base64(PlainPassword + "mySecretkey@123")
// Example: "VGVzdDEyM215U2VjcmV0a2V5QDEyMw==" decodes to "Test123mySecretkey@123"
// Remove suffix "mySecretkey@123" to get plain password: "Test123"
```

**Solutions:**

**Option A: Use the correct development password**
- Decode the Base64 password from database
- Remove the secret key suffix (`mySecretkey@123`)
- Use the resulting plain password for login

**Option B: Update database password to match staging**
```sql
-- Encrypt your staging password
-- In C#: CommonMethods.Encrypt("YourStagingPassword")
-- Then update database:
UPDATE [User]
SET Password = '[Encrypted Base64 String]'
WHERE EmailId = 'your.email@domain.com'
```

**Example from 2025-11-18 fix:**
- Staging password: `Globalmgmt`
- Dev database stored: `VGVzdDEyM215U2VjcmV0a2V5QDEyMw==`
- Decoded: `Test123mySecretkey@123`
- Actual dev password: `Test123`

**Code Reference:**
- Encryption logic: `Rogue.Common\Helper\CommonMethods.cs:32`
- Secret key definition: `Rogue.Common\Helper\CommonMethods.cs:19`
- Login endpoint: `Rogue.API\Controllers\LogInController.cs:45`
- Password validation: `Rogue.API\Repository\UserRepo.cs:2371`

---

### Web Application Cannot Connect to API (Port Mismatch)
**Symptom:**
- Web console shows: `[DEBUGGER:] Full URL: https://localhost:5003/api/login`
- Error: `No connection could be made because the target machine actively refused it. (localhost:5003)`
- Response Code: 500

**Root Cause:** Web application is configured to call API on wrong port (5003 vs actual port 44365).

**Solution:**

1. **Check API is running on correct port:**
```powershell
# API console should show:
# Now listening on: https://localhost:44365
```

2. **Update Web configuration:**
```json
// File: Rogue.Web\appsettings.Development.json
{
  "WebApiBaseUrl": "https://localhost:44365"  // Changed from 5003
}
```

3. **Verify fix:**
```powershell
# After saving, dotnet watch should auto-reload
# Web console should now show:
# [DEBUGGER:] Full URL: https://localhost:44365/api/login
```

**Configuration Hierarchy:**
- Development: `appsettings.Development.json` (overrides base)
- Production: `appsettings.json` (base configuration)
- Always check BOTH files for environment-specific settings

**Port Reference:**
- API (Rogue.API): `https://localhost:44365`
- Web (Rogue.Web): `https://localhost:5002`
- Swagger UI: `https://localhost:44365/swagger`
- Hangfire Dashboard: `https://localhost:44365/hangfire` (when enabled)

---

### Complete Startup Procedure (Working Example)

**Terminal 1 - API:**
```powershell
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API"
dotnet watch run --urls "https://localhost:44365"

# Expected output:
# [DIAGNOSTIC] Step 1-19: Various startup steps
# [DIAGNOSTIC] Step 20: Starting application - calling app.Run()
# (Console appears to "hang" here - THIS IS NORMAL)
```

**Terminal 2 - Web:**
```powershell
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web"
dotnet watch run --urls "https://localhost:5002"

# Expected output:
# Now listening on: https://localhost:5002
# Application started. Press Ctrl+C to shut down.
```

**Browser:**
```
Navigate to: https://localhost:5002
Login with:
  Email: demo@savagegroupllc.com
  Password: Test123
```

**Verification Checklist:**
- [ ] API console shows "Step 20" and stays there (normal)
- [ ] Web console shows "Now listening on: https://localhost:5002"
- [ ] Swagger accessible at https://localhost:44365/swagger
- [ ] Web login page loads at https://localhost:5002
- [ ] Login succeeds and redirects to dashboard
- [ ] Both terminals show warnings (yellow) - these are OK
- [ ] No RED error messages in either console

---

## Build Problems

### Package Conflicts
**Symptom:** NuGet package restore failures or version conflicts

**Solution:**
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages: `dotnet restore`
- Check project references and package versions

### Target Framework
**Symptom:** Build errors related to framework version

**Solution:**
- Ensure .NET 6 SDK is installed: `dotnet --version`
- Verify all projects target .NET 6 in `.csproj` files
- Update Visual Studio to latest version

### Missing Dependencies
**Symptom:** Build errors about missing assemblies or types

**Solution:**
- Check project references in `.csproj` files
- Verify all package versions are .NET 6 compatible
- Rebuild solution: `dotnet build --no-incremental`

---

## Runtime Issues

### Database Connectivity
**Symptom:** Cannot connect to SQL Server database

**Solution:**
- Verify connection strings in `appsettings.json`
- Check SQL Server access permissions
- Test database connectivity: `sqlcmd -S servername -U username -P password`
- Verify firewall settings allow SQL Server port 1433

### Authentication Failures
**Symptom:** 401 Unauthorized errors or JWT token issues

**Solution:**
- Check JWT configuration in `appsettings.json`
- Verify token expiration settings
- Ensure symmetric key matches between token generation and validation
- Check user roles and permissions in database

### File Access
**Symptom:** File upload/download failures

**Solution:**
- Ensure proper permissions for `Resources/` directory
- Check disk space availability
- Verify file path configuration in `appsettings.json`
- Check IIS application pool identity permissions (if deployed to IIS)

---

## Performance Issues

### Slow Queries
**Symptom:** Database queries taking >2 seconds

**Solution:**
- Review LINQ expressions and generated SQL
- Add appropriate indexes to frequently queried columns
- Use `.AsNoTracking()` for read-only queries
- Avoid N+1 query patterns
- Use SQL Server Profiler to analyze query execution

### Memory Usage
**Symptom:** High memory consumption or out-of-memory errors

**Solution:**
- Monitor object disposal and garbage collection
- Ensure `IDisposable` objects are properly disposed
- Use `using` statements for DbContext and file streams
- Check for memory leaks with dotMemory or similar tools

### Concurrent Users
**Symptom:** Deadlocks or performance degradation under load

**Solution:**
- Check for thread safety issues in shared resources
- Review database transaction isolation levels
- Avoid sync-over-async patterns (`.Result`, `.Wait()`)
- Implement proper connection pooling

---

## Specialist Invocation

For automatic troubleshooting assistance, see:
- [Error-Specialist Mapping](./specialists/error-specialist-mapping.md)
- [Execution Protocols](./protocols/execution-protocols.md)

---

**Related Documentation:**
- [Business Domains](./architecture/business-domains.md)
- [Future Roadmap](./roadmap.md)
- [Database Configuration](../CLAUDE.md#database-configuration)
