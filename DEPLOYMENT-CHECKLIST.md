# Azure Deployment Checklist

Use this checklist to deploy SoloManager to production.

## Phase 1: Azure Setup ☐

- [ ] **Create Azure Account**
  - Go to https://portal.azure.com
  - Sign up for free tier (if needed)

- [ ] **Create Resource Group**
  - Name: `solomanager-production`
  - Region: Choose closest to users

- [ ] **Create App Service Plan**
  - Name: `solomanager-plan`
  - Tier: B1 (Testing - $13/month) or P1v2 (Production - $146/month)
  - OS: Windows

- [ ] **Create App Services**
  - [ ] API: `solomanager-api` (name must be globally unique)
  - [ ] Web: `solomanager-web` (name must be globally unique)
  - [ ] Both use .NET 6 runtime

## Phase 2: Configure Database Access ☐

- [ ] **Configure SQL Server Firewall**
  - Your existing SQL Server: `4.151.208.93,1433`
  - Option A: Allow Azure IPs (0.0.0.0 - 0.0.0.0)
  - Option B: Add specific App Service outbound IPs

- [ ] **Prepare Connection String**
  - Format: `Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;`
  - Option 1: Use existing `SoloManager_Dev` database
  - Option 2: Create new `SoloManager_Prod` database
  - Save connection string securely

- [ ] **Test Database Connection**
  - Run: `sqlcmd -S 4.151.208.93,1433 -U {user} -P {pass} -d SoloManager_Dev -Q "SELECT @@VERSION"`
  - Verify successful connection from your machine

## Phase 3: Download Publish Profiles ☐

- [ ] **API Publish Profile**
  - [ ] Downloaded from `solomanager-api` App Service
  - [ ] Saved to secure location

- [ ] **Web Publish Profile**
  - [ ] Downloaded from `solomanager-web` App Service
  - [ ] Saved to secure location

## Phase 4: Configure GitHub Secrets ☐

Go to: https://github.com/sbaltazar30/Solomanager-dev/settings/secrets/actions

- [ ] **AZURE_API_PUBLISH_PROFILE**
  - Paste entire XML contents of API publish profile

- [ ] **AZURE_WEB_PUBLISH_PROFILE**
  - Paste entire XML contents of Web publish profile

Note: You already have `TELERIK_NUGET_KEY` configured ✓

## Phase 5: Configure API App Settings ☐

Azure Portal → `solomanager-api` → Configuration → Application settings

- [ ] `ConnectionStrings__DefaultConnection` = `Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;`
- [ ] `ConnectionStrings__Hangfire` = [Same as DefaultConnection]
- [ ] `AppSettings__Secret` = [Generate: `openssl rand -base64 32`]
- [ ] `JWT__SecretKey` = [Same as AppSettings__Secret]
- [ ] `JWT__Issuer` = `https://solomanager-api.azurewebsites.net`
- [ ] `JWT__Audience` = `https://solomanager-web.azurewebsites.net`
- [ ] `BaseAPIURL` = `https://solomanager-api.azurewebsites.net`
- [ ] `WebBaseUrl` = `https://solomanager-web.azurewebsites.net`
- [ ] `Env` = `PROD`
- [ ] Click **Save** at top

## Phase 6: Configure Web App Settings ☐

Azure Portal → `solomanager-web` → Configuration → Application settings

- [ ] `BaseAPIURL` = `https://solomanager-api.azurewebsites.net`
- [ ] `WebBaseUrl` = `https://solomanager-web.azurewebsites.net`
- [ ] `ConnectionStrings__DefaultConnection` = `Server=4.151.208.93,1433;Database=SoloManager_Prod;User Id=xxx;Password=xxx;MultipleActiveResultSets=true;`
- [ ] `AppSettings__Secret` = [MUST be identical to API]
- [ ] `JWT__SecretKey` = [MUST be identical to API]
- [ ] `Env` = `PROD`
- [ ] `SendGrid__ApiKey` = [Your SendGrid key - if using]
- [ ] `GoogleAPI__ApiKey` = [Your Google API key - if using]
- [ ] `QuickBooks__ConsumerKey` = [Your QuickBooks key - if using]
- [ ] `QuickBooks__ConsumerSecret` = [Your QuickBooks secret - if using]
- [ ] Click **Save** at top

## Phase 7: Update Workflow File ☐

- [ ] **Edit `.github/workflows/deploy-production.yml`**
  ```yaml
  env:
    AZURE_API_APP_NAME: 'solomanager-api'  # Your actual API name
    AZURE_WEB_APP_NAME: 'solomanager-web'  # Your actual Web name
  ```

- [ ] **Commit and push changes**
  ```bash
  git add .github/workflows/deploy-production.yml
  git add DEPLOYMENT.md DEPLOYMENT-CHECKLIST.md
  git commit -m "Add Azure production deployment"
  git push origin master
  ```

## Phase 8: Deploy! ☐

- [ ] **Trigger Deployment**
  - [ ] Automatic: Pushed to master (workflow runs automatically)
  - [ ] Manual: GitHub → Actions → "Deploy to Azure Production" → Run workflow

- [ ] **Monitor Deployment**
  - [ ] Watch GitHub Actions workflow
  - [ ] Check for green checkmarks on all steps
  - [ ] Review any error messages

- [ ] **Verify Deployment**
  - [ ] API: https://solomanager-api.azurewebsites.net responds
  - [ ] Web: https://solomanager-web.azurewebsites.net loads
  - [ ] Can log in successfully
  - [ ] Database connection working

## Phase 9: Post-Deployment Testing ☐

- [ ] **Functional Testing**
  - [ ] User login works
  - [ ] Dashboard loads
  - [ ] Create/read/update operations work
  - [ ] Reports generate correctly
  - [ ] File uploads work

- [ ] **Integration Testing**
  - [ ] QuickBooks integration (if applicable)
  - [ ] Email notifications sending
  - [ ] Background jobs running (Hangfire)

## Phase 10: Production Hardening ☐

- [ ] **Security**
  - [ ] Enable HTTPS only
  - [ ] Review CORS settings
  - [ ] Enable Application Insights logging
  - [ ] Set up alerts for errors

- [ ] **Backup & Recovery**
  - [ ] Configure automatic SQL backups
  - [ ] Document rollback procedure
  - [ ] Test database restore process

- [ ] **Monitoring**
  - [ ] Set up uptime monitoring
  - [ ] Configure error alerting
  - [ ] Monitor database performance

## Optional Enhancements ☐

- [ ] **Custom Domain**
  - [ ] Configure custom domain (e.g., app.solomanager.com)
  - [ ] Enable SSL certificate
  - [ ] Update JWT Issuer/Audience settings

- [ ] **Staging Environment**
  - [ ] Create separate staging resources
  - [ ] Set up separate workflow for staging
  - [ ] Test deployments in staging first

- [ ] **Performance**
  - [ ] Enable Azure CDN for static files
  - [ ] Configure caching policies
  - [ ] Optimize database indexes

---

## Quick Command Reference

### Check deployment status:
```bash
# View recent GitHub Actions runs
gh run list --workflow=deploy-production.yml --limit 5

# View specific run logs
gh run view [run-id] --log
```

### Manual deployment:
```bash
# Trigger deployment from command line
gh workflow run deploy-production.yml --ref master
```

### View Azure logs:
```bash
# Install Azure CLI: https://aka.ms/installazurecli
az login
az webapp log tail --name solomanager-api --resource-group solomanager-production
```

---

## Need Help?

- **Azure Portal**: https://portal.azure.com
- **GitHub Actions**: https://github.com/sbaltazar30/Solomanager-dev/actions
- **Deployment Guide**: See DEPLOYMENT.md for detailed instructions
