# SQL Server Configuration for Azure Deployment

## Your Existing SQL Server

**Server Address**: `4.151.208.93,1433`
**Database**: `SoloManager_Dev` (or create `SoloManager_Prod` for production)

## Required Configuration for Azure App Services

### Step 1: Configure SQL Server Firewall

Your SQL Server needs to allow connections from Azure App Services.

#### Option A: Allow All Azure Services (Easier)

Add this firewall rule to your SQL Server:
- **Rule Name**: `AllowAzureServices`
- **Start IP**: `0.0.0.0`
- **End IP**: `0.0.0.0`

This special IP range allows all Azure services to connect.

#### Option B: Specific App Service IPs (More Secure)

After creating your App Services in Azure:

1. **Get API App Outbound IPs**:
   - Azure Portal → App Services → `solomanager-api`
   - Click "Properties" (left menu)
   - Look for "Outbound IP addresses"
   - Copy all IPs (comma-separated list)

2. **Get Web App Outbound IPs**:
   - Azure Portal → App Services → `solomanager-web`
   - Click "Properties"
   - Copy all outbound IPs

3. **Add to SQL Server Firewall**:
   - Add each IP as a separate firewall rule
   - Example: `AzureAPI-IP1`, `AzureAPI-IP2`, etc.

### Step 2: Connection String Format

Use this exact format for Azure App Service configuration:

```
Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;
```

**Important Notes**:
- Replace `YOUR_USERNAME` with your SQL Server username
- Replace `YOUR_PASSWORD` with your SQL Server password
- Change database name to `SoloManager_Prod` (or keep `SoloManager_Dev` for testing)
- The semicolon at the end is optional but recommended

### Step 3: Test Connection from Azure

After deploying, you can test the connection:

1. **From Azure Portal**:
   - Go to App Service → Console (under Development Tools)
   - Run: `ping 4.151.208.93` (should respond)

2. **From App Service Logs**:
   - App Service → Log stream
   - Watch for database connection errors
   - Successful connection shows: "Entity Framework Core initialized"

## Production Database Recommendations

### Option 1: Use Existing Dev Database (Quick Start)

**Pros**:
- No migration needed
- Faster to get running
- Same data as development

**Cons**:
- Production and development share same database
- Risk of test data in production
- No separation of environments

**Configuration**:
```
Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;
```

### Option 2: Create New Production Database (Recommended)

**Pros**:
- Clean separation between dev and prod
- Better security (separate credentials)
- Independent data management

**Cons**:
- Requires database creation and migration
- Need to migrate schema and seed data

**Steps**:
1. Connect to SQL Server: `4.151.208.93,1433`
2. Create new database: `CREATE DATABASE SoloManager_Prod`
3. Run Entity Framework migrations:
   ```bash
   # Update connection string in appsettings.json
   dotnet ef database update --project Rogue.API
   ```
4. Seed initial data (users, settings, etc.)

**Configuration**:
```
Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;
```

## Security Best Practices

### 1. Use Dedicated SQL User for Production

Don't use your admin account for the application. Create a dedicated user:

```sql
-- Connect to SQL Server
USE master;
GO

-- Create login
CREATE LOGIN solomanager_app WITH PASSWORD = 'StrongPassword123!';
GO

-- Create user in database
USE SoloManager_Prod;
GO

CREATE USER solomanager_app FOR LOGIN solomanager_app;
GO

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER solomanager_app;
ALTER ROLE db_datawriter ADD MEMBER solomanager_app;
ALTER ROLE db_ddladmin ADD MEMBER solomanager_app; -- Only if app needs schema changes
GO
```

Then use these credentials in your connection string.

### 2. Enable SSL/TLS Encryption (Recommended)

If your SQL Server supports SSL, use this connection string:

```
Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=False;
```

### 3. Use Strong Passwords

- Minimum 16 characters
- Mix of uppercase, lowercase, numbers, symbols
- Don't reuse passwords from other systems
- Store securely in Azure App Service configuration (not in code!)

## Troubleshooting Connection Issues

### Error: "Cannot open server"

**Cause**: Firewall blocking Azure IPs

**Solution**:
- Verify firewall rules include Azure App Service IPs
- Check SQL Server is configured to allow remote connections
- Ensure SQL Server service is running

### Error: "Login failed for user"

**Cause**: Invalid credentials or permissions

**Solution**:
- Verify username and password in connection string
- Check user has permissions on the database
- Ensure SQL Server authentication is enabled (not Windows-only)

### Error: "A network-related or instance-specific error"

**Cause**: Network connectivity issue

**Solution**:
- Ping the server from App Service console: `ping 4.151.208.93`
- Verify port 1433 is open
- Check if your SQL Server is behind a NAT/firewall
- Test with `telnet 4.151.208.93 1433`

### Error: "Database does not exist"

**Cause**: Database name incorrect in connection string

**Solution**:
- Verify database name: `SoloManager_Dev` or `SoloManager_Prod`
- Check spelling and case sensitivity
- Ensure database exists on server

## Connection String Examples

### Development (Current)
```
Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=dev_user;Password=dev_pass;MultipleActiveResultSets=true;
```

### Production (Same Database)
```
Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=prod_user;Password=prod_pass;MultipleActiveResultSets=true;
```

### Production (Separate Database)
```
Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=prod_user;Password=prod_pass;MultipleActiveResultSets=true;
```

### Production with SSL
```
Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=prod_user;Password=prod_pass;MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=False;
```

## Where to Configure in Azure

### For Rogue.API:
1. Azure Portal → App Services → `solomanager-api`
2. Configuration → Application settings → New application setting
3. Name: `ConnectionStrings__DefaultConnection`
4. Value: [Your connection string]
5. Save

### For Rogue.Web:
1. Azure Portal → App Services → `solomanager-web`
2. Configuration → Application settings → New application setting
3. Name: `ConnectionStrings__DefaultConnection`
4. Value: [Same connection string as API]
5. Save

**Important**: The double underscore `__` is required for nested configuration in .NET Core!

## Quick Checklist

- [ ] SQL Server firewall allows Azure App Service IPs
- [ ] Connection string format is correct (with port 1433)
- [ ] Database exists on SQL Server
- [ ] SQL user has appropriate permissions
- [ ] Connection string configured in both API and Web App Services
- [ ] Test connection from Azure App Service console
- [ ] Monitor logs for successful database initialization
