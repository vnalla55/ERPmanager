# Telerik NuGet Feed Configuration for GitHub Actions

## Overview
This project uses Telerik UI for ASP.NET Core, which requires authentication to access the Telerik NuGet feed. The CI/CD workflow needs proper credentials configured as GitHub Secrets.

## Required GitHub Secrets

You must configure the following secrets in your GitHub repository:

### 1. TELERIK_USERNAME
- **Description**: Your Telerik account email address
- **Example**: `your.email@company.com`

### 2. TELERIK_PASSWORD
- **Description**: Your Telerik account password (or license key)
- **Example**: Your Telerik account password

## How to Add GitHub Secrets

### Step 1: Navigate to Repository Settings
1. Go to your GitHub repository
2. Click **Settings** tab
3. In the left sidebar, click **Secrets and variables** → **Actions**

### Step 2: Add TELERIK_USERNAME Secret
1. Click **New repository secret**
2. Name: `TELERIK_USERNAME`
3. Value: Enter your Telerik account email
4. Click **Add secret**

### Step 3: Add TELERIK_PASSWORD Secret
1. Click **New repository secret**
2. Name: `TELERIK_PASSWORD`
3. Value: Enter your Telerik account password
4. Click **Add secret**

## Getting Telerik Credentials

If you don't have Telerik credentials:

1. **Your Organization License**: Contact your organization's Telerik license administrator
2. **New License**: Purchase from [Telerik website](https://www.telerik.com/purchase/aspnet-ajax)
3. **Trial License**: Sign up for a [free trial](https://www.telerik.com/aspnet-ajax)

## Verification

After adding the secrets:

1. Re-run the failed GitHub Actions workflow
2. Check the "Configure Telerik NuGet feed" step - it should show:
   ```
   Configuring Telerik NuGet feed...
   Telerik NuGet feed configured successfully
   ```
3. The "Restore" step should complete without 401 Unauthorized errors

## Troubleshooting

### Still Getting 401 Errors?

**Check Secret Names**: Ensure secrets are named exactly:
- `TELERIK_USERNAME` (all caps)
- `TELERIK_PASSWORD` (all caps)

**Verify Credentials**: Test your credentials locally:
```bash
dotnet nuget add source "https://nuget.telerik.com/v3/index.json" \
  --name Telerik \
  --username "your.email@company.com" \
  --password "your-password" \
  --store-password-in-clear-text
```

**Check Account Status**: Ensure your Telerik license is active

### Alternative: Use License File

If your organization uses a Telerik license file instead:
1. Contact DevOps to add the license file to the repository
2. Update the workflow to use the license file authentication method

## Security Notes

- Never commit Telerik credentials to the repository
- GitHub Secrets are encrypted and only exposed to workflow runs
- Credentials are not visible in workflow logs
- Use strong, unique passwords for your Telerik account

## Support

For issues with:
- **Telerik Account**: Contact [Telerik Support](https://www.telerik.com/account/support-tickets)
- **CI/CD Workflow**: Contact your DevOps team or repository maintainer
