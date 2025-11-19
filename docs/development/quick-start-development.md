# SoloManager Development Quick Start

**Last Updated:** 2025-11-18

**For:** Developers starting SoloManager in local development environment

---

## ⚡ Quick Start (Copy-Paste Commands)

### 1. Start API (Terminal 1)
```powershell
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API"
dotnet watch run --urls "https://localhost:44365"
```

**Expected:** Console shows Steps 1-20, then "hangs" at Step 20 (this is normal!)

### 2. Start Web (Terminal 2 - New Window)
```powershell
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web"
dotnet watch run --urls "https://localhost:5002"
```

**Expected:** Console shows "Now listening on: https://localhost:5002"

### 3. Open Browser
Navigate to: **https://localhost:5002**

### 4. Login
- **Email:** `demo@savagegroupllc.com`
- **Password:** `Test123`

**Expected:** Redirected to SoloManager dashboard

---

## 🛑 Stopping Development

**Option 1: Proper Shutdown**
- Press `Ctrl+C` in each terminal
- Wait for graceful shutdown message

**Option 2: Quick Shutdown**
- Close both terminal windows
- (Not recommended - may leave processes running)

**Option 3: Force Kill (If Stuck)**
```powershell
Get-Process -Name "dotnet" | Stop-Process -Force
```

---

## 🔧 Before Rebuilding Code

**CRITICAL:** Stop both applications before rebuilding!

```powershell
# Step 1: Stop both API and Web (Ctrl+C in both terminals)

# Step 2: Stop any remaining processes
Get-Process -Name "dotnet" | Stop-Process -Force

# Step 3: Clean solution
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
dotnet clean Rogue.sln

# Step 4: Rebuild
dotnet build Rogue.sln

# Step 5: Restart API and Web (see Quick Start above)
```

---

## 📍 Important URLs

| Service | URL | Purpose |
|---------|-----|---------|
| **Web Application** | https://localhost:5002 | Main user interface |
| **API Swagger** | https://localhost:44365/swagger | API documentation/testing |
| **Hangfire Dashboard** | https://localhost:44365/hangfire | Background jobs (when enabled) |

---

## ✅ Verification Checklist

After startup, verify:
- [ ] API terminal shows "Step 20" and stays there
- [ ] Web terminal shows "Now listening on: https://localhost:5002"
- [ ] Browser loads https://localhost:5002
- [ ] Login page appears
- [ ] Login with `demo@savagegroupllc.com` / `Test123` succeeds
- [ ] Dashboard loads without errors

---

## ⚠️ Common Issues (Quick Fixes)

### "Could not copy Rogue.Common.dll" Error
```powershell
# Solution: Kill processes and rebuild
Get-Process -Name "dotnet" | Stop-Process -Force
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"
dotnet clean Rogue.sln
dotnet build Rogue.sln
```

### Console "Hangs" at Step 20
**This is NORMAL!** The API is running and waiting for requests.
- Verify by opening https://localhost:44365/swagger
- Should see Swagger UI if API is running

### Login Fails with "Email or Password is Wrong"
**Check database connection and password:**
- Development password: `Test123`
- Staging password: `Globalmgmt`
- Databases are separate - use correct password for environment

### Web Shows "Connection Refused" Error
**Check API port configuration:**
1. Verify API is running on port 44365
2. Check `Rogue.Web\appsettings.Development.json`:
   ```json
   "WebApiBaseUrl": "https://localhost:44365"
   ```
3. Should be 44365, NOT 5003 or other port

### Hot Reload Not Working
```powershell
# Restart with hot reload
dotnet watch run --urls "https://localhost:44365"
```

---

## 🧪 Testing the Setup

### Test API Directly (Swagger)
1. Navigate to: https://localhost:44365/swagger
2. Find **POST /api/login**
3. Click "Try it out"
4. Enter JSON:
   ```json
   {
     "email": "demo@savagegroupllc.com",
     "password": "Test123"
   }
   ```
5. Click "Execute"
6. **Expected:** 200 Success with JWT token

### Test Web Application
1. Navigate to: https://localhost:5002
2. Login with credentials above
3. **Expected:** Dashboard loads

---

## 📊 System Status Reference

### Healthy Startup Logs

**API Terminal:**
```
[DIAGNOSTIC] Step 1: Creating WebApplication builder
[DIAGNOSTIC] Step 2: Configuring Serilog
...
[DIAGNOSTIC] Step 19: Endpoints mapped
[DIAGNOSTIC] Step 20: Starting application - calling app.Run()
(stays here - NORMAL)
```

**Web Terminal:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5002
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Expected Warnings (Safe to Ignore)

- ⚠️ `NETSDK1138: The target framework 'net6.0' is out of support`
- ⚠️ `NU1903: Package 'Magick.NET-Q16-AnyCPU' 14.2.0 has a known high severity vulnerability`
- ⚠️ `NU1701: Package 'BouncyCastle' was restored using .NETFramework`

**These are warnings, not errors** - application will run fine.

### Red Flags (Actual Errors)

- ❌ `Application startup exception`
- ❌ `Database connection failed`
- ❌ `System.Exception` with stack trace
- ❌ `Failed to bind to address`

---

## 🔍 Debugging Tips

### View Debug Logs
- **API logs:** Console output (both terminals)
- **File logs:** `Rogue.API\Logs\` and `Rogue.Web\Logs\`

### Check Database Connection
```powershell
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "1careStar" -d SoloManager_Dev -Q "SELECT TOP 1 EmailId FROM [User]"
```

### Verify Ports are Free
```powershell
# Check if ports are already in use
netstat -ano | findstr :44365
netstat -ano | findstr :5002
```

---

## 💡 Pro Tips

1. **Keep terminals visible** - Monitor logs for errors
2. **Use dotnet watch** - Auto-reload on file changes
3. **Ctrl+C to stop** - Don't just close terminals
4. **Stop before rebuilding** - Prevents DLL lock issues
5. **Check both terminals** - Errors may appear in either
6. **Yellow warnings OK** - Only red errors are problems
7. **Save before hot reload** - Trigger auto-reload

---

## 📚 Related Documentation

- [Full Troubleshooting Guide](./troubleshooting.md)
- [Master Plan](./plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md)
- [CLAUDE.md](../CLAUDE.md) - Development guidelines

---

**Questions or Issues?** Check [troubleshooting.md](./troubleshooting.md) for detailed solutions.
