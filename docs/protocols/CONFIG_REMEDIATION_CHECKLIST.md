# Configuration Files Remediation Checklist

**Status:** Action Required
**Created:** 2025-11-18
**Severity:** CRITICAL (Database credentials exposed in git)

---

## IMMEDIATE ACTIONS (Do Today)

### Step 1: Rotate Database Credentials
- [ ] **Step 1.1:** Open SQL Server Management Studio
- [ ] **Step 1.2:** Connect to `4.151.208.93,1433` (SoloManager_Dev)
- [ ] **Step 1.3:** Right-click "solodevuser" login → Properties
- [ ] **Step 1.4:** Go to "General" tab
- [ ] **Step 1.5:** Enter new password (minimum 12 characters, mixed case + numbers + symbols)
- [ ] **Step 1.6:** Click OK to apply
- [ ] **Step 1.7:** Test new password: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "NewPassword"`
- [ ] **Step 1.8:** Update .env.local with new password (local file only)
- [ ] **Step 1.9:** Verify .env.local is git-ignored: `git check-ignore .env.local`
- [ ] **Step 1.10:** Restart Visual Studio / Claude Code to apply changes

**Time Estimate:** 15 minutes
**Testing:** After completion, verify with mssql MCP tool

---

### Step 2: Update .gitignore
- [ ] **Step 2.1:** Open `.gitignore` in project root
- [ ] **Step 2.2:** Add the following lines (if not present):
  ```
  # MCP Configuration Files
  .mcp.json
  .mcp.*.json
  solomanager.mcp.json

  # Environment Variables
  .env.local
  *.env.local
  ```
- [ ] **Step 2.3:** Save file
- [ ] **Step 2.4:** Verify entries exist: `cat .gitignore | grep -E "mcp|env"`
- [ ] **Step 2.5:** Stage and commit:
  ```bash
  git add .gitignore
  git commit -m "chore: add MCP and .env files to .gitignore"
  ```

**Time Estimate:** 5 minutes

---

### Step 3: Verify Credentials Not Currently Exposed (Check Now)
- [ ] **Step 3.1:** Check git log for exposed credentials:
  ```bash
  git log --all --oneline | grep -i "env\|mcp\|config"
  ```
- [ ] **Step 3.2:** Search git history for old password:
  ```bash
  git log -S "1careStar" --oneline
  ```
- [ ] **Step 3.3:** If credentials found, note the commits (you'll need these for cleanup)
- [ ] **Step 3.4:** If no results, credentials are not in git (GOOD!)
- [ ] **Step 3.5:** Document findings in a text file for Step 5

**Time Estimate:** 5 minutes
**Expected Result:** Should show credentials in git history (this is why cleanup is needed)

---

### Step 4: Remove Duplicate MCP Configuration
- [ ] **Step 4.1:** Verify `solomanager.mcp.json` exists:
  ```bash
  ls -la solomanager.mcp.json
  ```
- [ ] **Step 4.2:** Compare contents with `.mcp.json` to ensure no unique configuration
  ```bash
  diff .mcp.json solomanager.mcp.json
  ```
- [ ] **Step 4.3:** Delete the file:
  ```bash
  rm solomanager.mcp.json
  ```
- [ ] **Step 4.4:** Stage deletion:
  ```bash
  git add -A
  git commit -m "chore: remove duplicate MCP configuration (solomanager.mcp.json)"
  ```
- [ ] **Step 4.5:** Verify deletion:
  ```bash
  git status | grep solomanager.mcp.json
  ```

**Time Estimate:** 5 minutes
**Note:** This file contained duplicate credentials and conflicting paths

---

### Step 5: Clean Git History (If Credentials Found)
**SKIP THIS STEP IF: Step 3.2 showed "no results" (credentials not in git)**

**IF CREDENTIALS ARE IN GIT HISTORY:**

- [ ] **Step 5.1:** Install BFG Repo-Cleaner (if not installed):
  ```bash
  brew install bfg          # macOS
  choco install bfg         # Windows
  ```
- [ ] **Step 5.2:** Create a mirror clone (for safety):
  ```bash
  git clone --mirror https://github.com/YourOrg/SoloManager.git SoloManager.git.mirror
  ```
- [ ] **Step 5.3:** Remove .mcp.json from history:
  ```bash
  bfg --delete-files .mcp.json SoloManager.git.mirror
  ```
- [ ] **Step 5.4:** Remove solomanager.mcp.json from history:
  ```bash
  bfg --delete-files solomanager.mcp.json SoloManager.git.mirror
  ```
- [ ] **Step 5.5:** Apply cleanup:
  ```bash
  cd SoloManager.git.mirror
  git reflog expire --expire=now --all
  git gc --prune=now --aggressive
  ```
- [ ] **Step 5.6:** Force push to remote (REQUIRES ADMIN APPROVAL):
  ```bash
  git push --mirror
  ```
- [ ] **Step 5.7:** Delete mirror clone:
  ```bash
  cd ..
  rm -rf SoloManager.git.mirror
  ```
- [ ] **Step 5.8:** All local clones must be re-cloned from clean repository

**Time Estimate:** 30 minutes (plus team coordination for force push)
**⚠️ WARNING:** Force push affects all team members. Coordinate before Step 5.6.

**Approval Required:** Get repository admin approval before Step 5.6

---

## THIS WEEK (Priority 2)

### Step 6: Update .mcp.json for Environment Variables
- [ ] **Step 6.1:** Open `.mcp.json` in editor
- [ ] **Step 6.2:** Current content:
  ```json
  {
    "mcpServers": {
      "mssql": {
        "command": "node",
        "args": ["C:\\Users\\Stephen Baltazar\\SQL-AI-samples\\MssqlMcp\\Node\\dist\\index.js"],
        "env": {
          "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;..."
        }
      },
      // ... Telerik MCPs
    }
  }
  ```
- [ ] **Step 6.3:** Update to use environment variable:
  ```json
  {
    "mcpServers": {
      "mssql": {
        "command": "node",
        "args": ["C:\\Users\\Stephen Baltazar\\SQL-AI-samples\\MssqlMcp\\Node\\dist\\index.js"],
        "env": {
          "CONNECTION_STRING": "${MSSQL_CONNECTION_STRING}"
        }
      },
      // ... Telerik MCPs
    }
  }
  ```
- [ ] **Step 6.4:** Save file
- [ ] **Step 6.5:** Verify .env.local contains MSSQL_CONNECTION_STRING with new password
- [ ] **Step 6.6:** Test: Restart Claude Code and verify MSSQL MCP works
- [ ] **Step 6.7:** DO NOT commit `.mcp.json` if it still has hard-coded paths
  - If paths are hard-coded to your machine, keep it git-ignored
  - Only commit when paths use environment variables or relative paths

**Time Estimate:** 10 minutes
**Testing:** mcp__mssql__list_table should still work

---

### Step 7: Fix Hard-Coded Paths in .mcp.json
- [ ] **Step 7.1:** Identify all absolute paths in `.mcp.json`:
  ```json
  "args": ["C:\\Users\\Stephen Baltazar\\SQL-AI-samples\\..."]  // ❌ HARD-CODED
  ```
- [ ] **Step 7.2:** Create environment variable for MCP path:
  ```bash
  # In .env.local:
  MCP_MSSQL_PATH=C:\\Users\\Stephen Baltazar\\SQL-AI-samples\\MssqlMcp\\Node\\dist\\index.js
  ```
- [ ] **Step 7.3:** Update .mcp.json to use variable:
  ```json
  "args": ["${MCP_MSSQL_PATH}"]
  ```
- [ ] **Step 7.4:** Test: Restart Claude Code
- [ ] **Step 7.5:** Verify: mcp__mssql__list_table works
- [ ] **Step 7.6:** Consider: Is MCP path the same for all developers?
  - If YES: Update documentation with standard path
  - If NO: Make path configurable per developer

**Time Estimate:** 15 minutes

---

### Step 8: Create Setup Documentation
- [ ] **Step 8.1:** Create `docs/development/ENVIRONMENT_SETUP.md`
- [ ] **Step 8.2:** Document:
  - [ ] How to copy `.env.example` to `.env.local`
  - [ ] How to get credentials from team lead / Azure Key Vault
  - [ ] How to configure MCP paths
  - [ ] How to test the configuration
  - [ ] Troubleshooting common issues
- [ ] **Step 8.3:** Create checklist for new developers:
  ```markdown
  ## New Developer Setup Checklist

  - [ ] Clone repository
  - [ ] Copy .env.example to .env.local
  - [ ] Request database credentials from team lead
  - [ ] Update MSSQL_CONNECTION_STRING in .env.local
  - [ ] Verify MCP path in .mcp.json (or use environment variable)
  - [ ] Run: mcp__mssql__list_table (should list tables)
  - [ ] Run: "#telerik-aspnetcorehtml-assistant Generate a Telerik Grid"
  - [ ] Run: dotnet build
  - [ ] Run: dotnet run
  ```
- [ ] **Step 8.4:** Link documentation in main CLAUDE.md

**Time Estimate:** 30 minutes

---

## NEXT SPRINT (Priority 3)

### Step 9: Implement Azure Key Vault
- [ ] **Step 9.1:** Create Azure Key Vault (or use existing)
- [ ] **Step 9.2:** Add secrets to vault:
  - [ ] `MSSQL-ConnectionString`
  - [ ] `Telerik-LicensePath`
  - [ ] Other API keys (QuickBooks, SendGrid, etc.)
- [ ] **Step 9.3:** Configure local development:
  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "Mssql:ConnectionString" "Server=..."
  ```
- [ ] **Step 9.4:** Update .mcp.json to read from Key Vault
- [ ] **Step 9.5:** Update CI/CD pipeline to inject secrets from Key Vault

**Time Estimate:** 2-3 hours

---

### Step 10: Add Pre-Commit Hook
- [ ] **Step 10.1:** Create `.git/hooks/pre-commit`:
  ```bash
  #!/bin/bash

  # Prevent committing .env.local, .mcp.json, etc.
  if git diff --cached --name-only | grep -E "\.env\.|\.mcp\.json"; then
    echo "ERROR: Cannot commit sensitive files:"
    echo "  - .env.local"
    echo "  - .mcp.json"
    echo "  - solomanager.mcp.json"
    echo ""
    echo "These files should be git-ignored and contain no secrets."
    exit 1
  fi

  # Prevent committing hardcoded credentials
  if git diff --cached | grep -E "Password=|password=|SECRET|API_KEY"; then
    echo "WARNING: Possible hardcoded credentials detected in staged changes."
    echo "Please review before committing."
    exit 1
  fi
  ```
- [ ] **Step 10.2:** Make executable:
  ```bash
  chmod +x .git/hooks/pre-commit
  ```
- [ ] **Step 10.3:** Test by attempting to commit sensitive file
- [ ] **Step 10.4:** Document for team: `.git/hooks/README.md`

**Time Estimate:** 30 minutes

---

### Step 11: Update CI/CD Pipeline
- [ ] **Step 11.1:** Update GitHub Actions / Azure Pipeline to use environment variables
- [ ] **Step 11.2:** Remove any hardcoded credentials from pipeline files
- [ ] **Step 11.3:** Use official secret management in CI/CD:
  - GitHub: Secrets in repository settings
  - Azure DevOps: Secure variables in pipeline
- [ ] **Step 11.4:** Add credential rotation to pipeline (if possible)

**Time Estimate:** 1-2 hours

---

## VERIFICATION CHECKLIST

### After All Steps Complete

**Configuration Files:**
- [ ] `.env.example` exists and is tracked in git
- [ ] `.env.local` exists but is git-ignored
- [ ] `.env.local` does NOT contain old password (1careStar)
- [ ] `.mcp.json` exists and is git-ignored (OR uses environment variables)
- [ ] `solomanager.mcp.json` does NOT exist (deleted)
- [ ] `.gitignore` includes `.mcp.json` and `.env.local`

**Git History:**
- [ ] No credentials in recent commits
- [ ] Old password (1careStar) not in git history (use: `git log --all | grep 1careStar`)
- [ ] No `.mcp.json` files in git history (except .gitignore update)
- [ ] Clean force-push completed (if credentials were exposed)

**Database:**
- [ ] Database password changed from "1careStar" to new password
- [ ] Test connection works: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "NewPassword"`
- [ ] MSSQL MCP works: `mcp__mssql__list_table` returns tables
- [ ] Telerik MCP works: "#telerik-aspnetcorehtml-assistant Generate a Grid"

**Documentation:**
- [ ] Environment setup guide created
- [ ] New developer checklist created
- [ ] Troubleshooting guide updated
- [ ] Team notified of password change

**Security:**
- [ ] No hardcoded passwords in source code
- [ ] Pre-commit hook installed and working
- [ ] All developers using new password
- [ ] No backup files with old credentials

---

## TEAM COMMUNICATION TEMPLATE

Use this to notify team of changes:

```markdown
### Configuration Security Update - 2025-11-18

**ACTION REQUIRED:** All developers must complete the following by [DATE]

#### What Changed
- Database password for `solodevuser` has been rotated
- MCP configuration files removed from git tracking
- Git history cleaned to remove exposed credentials

#### What You Need to Do
1. **Update .env.local** with new database password
2. **Pull latest changes** including updated .gitignore
3. **Verify connection:** Run mcp__mssql__list_table
4. **Restart Claude Code** to apply changes

#### New Password
- Request from: [Team Lead/Azure Key Vault]
- DO NOT share in chat/email
- Store in .env.local only (never commit)

#### Questions?
See: docs/development/ENVIRONMENT_SETUP.md

#### Timeline
- Credentials rotated: [DATE]
- Git history cleaned: [DATE]
- Support ends: [DATE - no support for old password after this]
```

---

## TRACKING & FOLLOW-UP

### Checklist Status
- [ ] All immediate actions completed (Step 1-5)
- [ ] All this-week actions completed (Step 6-8)
- [ ] All next-sprint actions completed (Step 9-11)

### Sign-Off
- [ ] Team Lead: ___________________________ Date: ________
- [ ] Security: ___________________________ Date: ________
- [ ] Completed by: ________________________ Date: ________

### Next Review Date
- Recommended: 2 weeks after remediation completion
- Focus: Verify no re-exposure, credential rotation audit

---

**Document Version:** 1.0
**Last Updated:** 2025-11-18
**Next Review:** 2025-12-02
