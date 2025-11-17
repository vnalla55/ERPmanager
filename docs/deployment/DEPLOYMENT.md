# Azure App Service Deployment Guide

This guide explains how to deploy SoloManager to Azure App Service using GitHub Actions.

## Prerequisites

- Azure subscription (free tier available at https://azure.microsoft.com/free/)
- GitHub repository with Actions enabled (already set up ✓)
- Azure CLI installed (optional, for command-line setup)

## Step 1: Create Azure Resources

### Option A: Using Azure Portal (Recommended for first-time setup)

1. **Sign in to Azure Portal**: https://portal.azure.com

2. **Create Resource Group**:
   - Click "Resource groups" → "Create"
   - Name: `solomanager-production`
   - Region: Choose closest to your users (e.g., `East US`, `West US 2`)

3. **Create SQL Server Database**:
   - Search for "SQL databases" → "Create"
   - Resource group: `solomanager-production`
   - Database name: `SoloManager_Prod`
   - Server: Create new server
     - Server name: `solomanager-sql-server` (must be globally unique)
     - Authentication: SQL authentication
     - Admin login: `solomanager_admin`
     - Password: [Strong password - save this!]
     - Location: Same as resource group
   - Compute + storage: Choose appropriate tier (Standard S1 is good for production)
   - Click "Review + Create"

4. **Create App Service Plan**:
   - Search for "App Service plans" → "Create"
   - Resource group: `solomanager-production`
   - Name: `solomanager-plan`
   - Operating System: Windows
   - Region: Same as resource group
   - Pricing tier: `Production` → `P1v2` (or higher for production)
   - Click "Review + Create"

5. **Create App Service for API**:
   - Search for "App Services" → "Create"
   - Resource group: `solomanager-production`
   - Name: `solomanager-api` (must be globally unique - this becomes your URL)
   - Publish: Code
   - Runtime stack: `.NET 6 (LTS)`
   - Operating System: Windows
   - Region: Same as resource group
   - App Service Plan: Select `solomanager-plan` (created above)
   - Click "Review + Create"

6. **Create App Service for Web**:
   - Repeat step 5 but use name: `solomanager-web`

### Option B: Using Azure CLI (Advanced)

```bash
# Login to Azure
az login

# Create resource group
az group create --name solomanager-production --location eastus

# Create SQL Server
az sql server create \
  --name solomanager-sql-server \
  --resource-group solomanager-production \
  --location eastus \
  --admin-user solomanager_admin \
  --admin-password [YourSecurePassword]

# Create SQL Database
az sql db create \
  --resource-group solomanager-production \
  --server solomanager-sql-server \
  --name SoloManager_Prod \
  --service-objective S1

# Create App Service Plan
az appservice plan create \
  --name solomanager-plan \
  --resource-group solomanager-production \
  --sku P1V2 \
  --is-linux false

# Create App Services
az webapp create \
  --name solomanager-api \
  --resource-group solomanager-production \
  --plan solomanager-plan \
  --runtime "DOTNET|6.0"

az webapp create \
  --name solomanager-web \
  --resource-group solomanager-production \
  --plan solomanager-plan \
  --runtime "DOTNET|6.0"
```

## Step 2: Configure Database Access

### Using Your Existing SQL Server

Since you already have a SQL Server, you'll configure Azure App Services to connect to it.

1. **Configure SQL Server Firewall**:

   You need to allow Azure App Services to access your SQL Server at `4.151.208.93,1433`.

   **Option A: Allow all Azure IPs** (Easier but less secure):
   - In your SQL Server firewall settings
   - Add firewall rule:
     - Name: `AzureServices`
     - Start IP: `0.0.0.0`
     - End IP: `0.0.0.0`

   **Option B: Use App Service Outbound IPs** (More secure):
   - After creating App Services (Step 1), get their outbound IPs:
     - Azure Portal → App Service → Properties → "Outbound IP addresses"
   - Add each IP to your SQL Server firewall rules

2. **Verify Connection String**:

   Your current connection string format (from existing setup):
   ```
   Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id={username};Password={password};MultipleActiveResultSets=true;
   ```

   For production, you might want to:
   - Create a new database: `SoloManager_Prod` (or use existing `SoloManager_Dev`)
   - Create dedicated SQL user for production access
   - Update connection string with production credentials

3. **Test Connection**:

   Ensure your SQL Server is accessible from the internet:
   ```bash
   # Test from your machine
   sqlcmd -S 4.151.208.93,1433 -U {username} -P {password} -d SoloManager_Dev -Q "SELECT @@VERSION"
   ```

   If this works, Azure App Services will also be able to connect.

## Step 3: Download Publish Profiles

1. **Get API Publish Profile**:
   - Go to Azure Portal → App Services → `solomanager-api`
   - Click "Download publish profile" (top toolbar)
   - Save the file (it's XML)
   - Copy the entire contents

2. **Get Web Publish Profile**:
   - Go to Azure Portal → App Services → `solomanager-web`
   - Click "Download publish profile"
   - Save and copy contents

## Step 4: Configure GitHub Secrets

1. Go to your GitHub repository: https://github.com/sbaltazar30/Solomanager-dev
2. Click "Settings" → "Secrets and variables" → "Actions"
3. Click "New repository secret" for each of these:

   | Secret Name | Value |
   |-------------|-------|
   | `AZURE_API_PUBLISH_PROFILE` | Paste entire contents of API publish profile XML |
   | `AZURE_WEB_PUBLISH_PROFILE` | Paste entire contents of Web publish profile XML |

   **Note**: You don't need to add the SQL connection string as a GitHub secret since you'll configure it directly in Azure App Service settings.

## Step 5: Configure App Service Settings

### For Rogue.API:

1. Go to Azure Portal → App Services → `solomanager-api`
2. Click "Configuration" → "Application settings"
3. Add the following settings (click "New application setting" for each):

   | Name | Value | Example |
   |------|-------|---------|
   | `ConnectionStrings__DefaultConnection` | Your existing SQL Server connection | `Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=your_user;Password=your_password;MultipleActiveResultSets=true;` |
   | `ConnectionStrings__Hangfire` | Same as DefaultConnection | (same as above) |
   | `AppSettings__Secret` | Your JWT secret key | Generate a strong random string (min 32 characters) |
   | `JWT__SecretKey` | Same as AppSettings__Secret | (same as JWT secret) |
   | `JWT__Issuer` | Your API URL | `https://solomanager-api.azurewebsites.net` |
   | `JWT__Audience` | Your Web URL | `https://solomanager-web.azurewebsites.net` |
   | `BaseAPIURL` | Your API URL | `https://solomanager-api.azurewebsites.net` |
   | `WebBaseUrl` | Your Web URL | `https://solomanager-web.azurewebsites.net` |
   | `Env` | Environment | `PROD` |

4. Click "Save" (top toolbar)

   **Important Notes**:
   - Replace database name with `SoloManager_Prod` (or keep `SoloManager_Dev` for testing)
   - Use your actual SQL Server username and password
   - For JWT secret, generate a random string: `openssl rand -base64 32` (run in terminal)

### For Rogue.Web:

1. Go to Azure Portal → App Services → `solomanager-web`
2. Click "Configuration" → "Application settings"
3. Add these settings:

   | Name | Value | Example |
   |------|-------|---------|
   | `BaseAPIURL` | Your API URL | `https://solomanager-api.azurewebsites.net` |
   | `WebBaseUrl` | Your Web URL | `https://solomanager-web.azurewebsites.net` |
   | `ConnectionStrings__DefaultConnection` | Same SQL connection as API | `Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=your_user;Password=your_password;MultipleActiveResultSets=true;` |
   | `AppSettings__Secret` | Same JWT secret as API | (same 32+ char random string) |
   | `JWT__SecretKey` | Same JWT secret as API | (same 32+ char random string) |
   | `Env` | Environment | `PROD` |
   | `SendGrid__ApiKey` | Your SendGrid API key | (if using SendGrid for emails) |
   | `GoogleAPI__ApiKey` | Your Google API key | (if using Google APIs) |
   | `QuickBooks__ConsumerKey` | Your QuickBooks consumer key | (if using QuickBooks integration) |
   | `QuickBooks__ConsumerSecret` | Your QuickBooks consumer secret | (if using QuickBooks integration) |

4. Click "Save"

   **Important**: The JWT secret must be identical on both API and Web for authentication to work.

## Step 6: Update Workflow Configuration

1. Open `.github/workflows/deploy-production.yml`
2. Update these environment variables at the top:

   ```yaml
   env:
     AZURE_API_APP_NAME: 'solomanager-api'  # Change if you used different name
     AZURE_WEB_APP_NAME: 'solomanager-web'  # Change if you used different name
   ```

3. Commit and push:
   ```bash
   git add .github/workflows/deploy-production.yml
   git commit -m "Configure Azure deployment"
   git push origin master
   ```

## Step 7: Deploy!

The deployment will automatically trigger when you push to `master`. You can also:

1. **Manual Trigger**:
   - Go to GitHub → Actions tab
   - Select "Deploy to Azure Production" workflow
   - Click "Run workflow"
   - Select branch: `master`
   - Click "Run workflow"

2. **Monitor Deployment**:
   - Watch the workflow run in GitHub Actions
   - Check deployment logs for any errors

3. **Verify Deployment**:
   - API URL: `https://solomanager-api.azurewebsites.net`
   - Web URL: `https://solomanager-web.azurewebsites.net`

## Step 8: Configure Custom Domain (Optional)

If you have a custom domain (e.g., `app.solomanager.com`):

1. Go to App Service → "Custom domains"
2. Click "Add custom domain"
3. Enter your domain name
4. Follow DNS verification steps
5. Add SSL certificate (free with Azure App Service Managed Certificate)

## Troubleshooting

### Deployment fails with "Publish profile is invalid"
- Re-download publish profile from Azure Portal
- Update GitHub secret with new content
- Ensure no extra whitespace in secret value

### Application won't start
- Check App Service logs: App Service → "Log stream"
- Verify all connection strings are correct
- Check Application Settings match your appsettings.json requirements

### Database connection errors
- Verify firewall rules allow Azure services
- Test connection string in Azure Portal query editor
- Check that database migration completed successfully

### 500 Internal Server Error
- Check App Service logs
- Verify environment variables are set correctly
- Ensure `Env` is set to `PROD`

## Cost Estimation

Approximate monthly costs for production deployment:

- **App Service Plan (P1v2)**: ~$146/month
- **Existing SQL Server**: $0/month (you already have this!)
- **Total**: ~$146/month

**Cost Savings Tips**:
- Use B1 App Service tier for testing (~$13/month per app = $26/month total)
- Scale up to P1v2 only when needed for production traffic
- Use deployment slots for staging (included in Premium tier)

## Next Steps

1. **Set up staging environment**: Create separate resources with `-staging` suffix
2. **Configure monitoring**: Enable Application Insights for error tracking
3. **Set up backups**: Configure automatic database backups
4. **Implement CI/CD branches**: Separate workflows for staging vs production
5. **Add health checks**: Implement /health endpoints in API

## Support

- Azure Documentation: https://learn.microsoft.com/en-us/azure/app-service/
- GitHub Actions: https://docs.github.com/en/actions
- SoloManager Issues: https://github.com/sbaltazar30/Solomanager-dev/issues
