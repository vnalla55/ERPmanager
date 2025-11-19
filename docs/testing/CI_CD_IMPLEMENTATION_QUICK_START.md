# CI/CD Testing Implementation Quick Start

**For:** Developers implementing testing in SoloManager
**Duration:** 15-30 minutes to set up and verify
**Complexity:** Intermediate

---

## Step 1: Verify GitHub Secrets (5 minutes)

Before running CI/CD, ensure all required secrets are configured:

### Check Current Secrets

1. Go to repository: https://github.com/Global-Management/Solomanager-dev
2. **Settings** → **Secrets and variables** → **Actions**
3. Verify these exist:
   - ✅ `TELERIK_NUGET_KEY`
   - ✅ `JWT_SECRET`
   - ✅ `DEFAULT_CONNECTION`

### If Secrets Missing

Contact DevOps or repository admin to add:

```
TELERIK_NUGET_KEY=
  [Get from Telerik account settings]

JWT_SECRET=
  [Min 32 chars, e.g., "your-super-secret-key-minimum-32-characters-long"]

DEFAULT_CONNECTION=
  Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=[pwd];Encrypt=true;TrustServerCertificate=true;
```

---

## Step 2: Run Tests Locally First (10 minutes)

Always test locally before pushing to GitHub:

### Build Solution

```bash
cd C:\Users\Stephen\ Baltazar\apps\Solomanager-dev-master

# Restore all NuGet packages
dotnet restore

# Build in Release configuration (same as CI)
dotnet build --configuration Release
```

**Expected:** No build errors or warnings

### Run Unit Tests

```bash
# Run all unit tests (no database needed)
dotnet test Rogue.API.Tests `
  --configuration Release `
  --filter "Category!=Integration"
```

**Expected:** Tests pass, duration <5 minutes

### Run Integration Tests (Optional)

```bash
# Only if database configured locally
# Set these environment variables first:
$env:ConnectionStrings__DefaultConnection = "..."
$env:JWT__SecretKey = "..."

dotnet test Rogue.API.Tests `
  --configuration Release `
  --filter "Category=Integration"
```

### Check Code Coverage

```bash
# Collect coverage
dotnet test Rogue.sln `
  /p:CollectCoverage=true `
  /p:CoverageFormat=cobertura `
  /p:CoverageIncludeSource=true

# View coverage files
Get-ChildItem -Path . -Filter "coverage.cobertura.xml" -Recurse

# Expected: 95%+ line coverage
```

---

## Step 3: Create Feature Branch (5 minutes)

```bash
# Create branch from develop
git checkout develop
git pull origin develop

# Create feature branch
git checkout -b feature/your-feature-name

# Make your changes
# ... edit files ...

# Commit with clear message
git add .
git commit -m "feat(area): describe your change"
```

**Branch Naming:** `feature/`, `bugfix/`, `hotfix/`, `refactor/`

---

## Step 4: Push and Trigger GitHub Actions (2 minutes)

```bash
# Push to GitHub
git push origin feature/your-feature-name

# GitHub Actions will automatically trigger
# Watch: https://github.com/Global-Management/Solomanager-dev/actions
```

### Monitor Workflow

1. Go to **Actions** tab
2. Click your workflow run
3. Watch real-time execution:
   - 🟡 Yellow = running
   - 🟢 Green = passed
   - 🔴 Red = failed

---

## Step 5: Create Pull Request (2 minutes)

```bash
# Push to origin
git push origin feature/your-feature-name
```

Then on GitHub:

1. Go to repository
2. Click **Pull requests** tab
3. Click **New pull request**
4. Select base: `main` or `develop`
5. Select compare: `feature/your-feature-name`
6. Fill in PR title and description
7. Click **Create pull request**

### PR Description Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation

## Testing
- [ ] Unit tests added
- [ ] Integration tests added
- [ ] Manual testing done

## Checklist
- [ ] My code follows the style guidelines
- [ ] I have performed a self-review
- [ ] All tests pass locally
- [ ] Coverage is 95%+
```

---

## Step 6: Monitor CI/CD Pipeline (10-12 minutes)

GitHub Actions will run automatically:

### What Happens

```
Your PR Created
    ↓
GitHub Actions Triggered (auto)
    ├─ Stage 1: Build (2 min)
    ├─ Stage 2: Tests (8-10 min parallel)
    │  ├─ Unit Tests
    │  ├─ Integration Tests
    │  └─ Security Scan
    ├─ Stage 3: Smoke Tests (3-4 min)
    └─ Stage 4: Summary

Total: 10-12 minutes
```

### View Results

- **Success:** Green checkmark ✅
- **Failure:** Red X ❌
- **In Progress:** Yellow circle 🟡

### Fix Failures

If tests fail:

1. **Read error message** in GitHub Actions log
2. **Reproduce locally:**
   ```bash
   git checkout your-branch
   dotnet test Rogue.API.Tests --filter "YourFailedTest"
   ```
3. **Fix the issue**
4. **Commit and push**
   ```bash
   git add .
   git commit -m "fix: resolve test failure"
   git push origin feature/your-feature-name
   ```
5. **GitHub Actions re-runs automatically**

---

## Step 7: Request Code Review (2 minutes)

Once tests pass:

1. On your PR, request a reviewer
2. Add anyone from the team
3. Provide context if needed
4. Address feedback promptly

### Code Review Checklist

Reviewers will check:
- ✅ Tests pass
- ✅ Coverage 95%+
- ✅ No security issues
- ✅ Code quality
- ✅ Business logic preserved

---

## Step 8: Merge to Main (1 minute)

Once approved and all checks pass:

1. Click **Squash and merge** (preferred)
   - Keeps history clean
   - One commit per feature

2. Or **Create a merge commit**
   - Preserves all commits
   - Good for documentation

3. **Delete branch** after merge

---

## Troubleshooting Quick Reference

| Error | Cause | Solution |
|-------|-------|----------|
| `401 Unauthorized` | Telerik key invalid | Verify `TELERIK_NUGET_KEY` secret |
| Tests timeout | Slow queries | Run without integration tests locally |
| Coverage < 95% | Missing tests | Add tests for untested code |
| Health check fails | API won't start | Check database connection env vars |
| Build fails | Compilation error | `dotnet build` locally to see details |

---

## Sample Workflow: Complete Example

```bash
# 1. Create branch
git checkout develop
git pull origin develop
git checkout -b feature/add-invoice-validation

# 2. Make changes
code Rogue.API/Controllers/InvoiceController.cs
code Rogue.API.Tests/Invoice/InvoiceValidationTests.cs

# 3. Test locally
dotnet test Rogue.API.Tests --filter "InvoiceValidation"
# ✅ All tests pass

# 4. Commit
git add .
git commit -m "feat(invoice): add validation for line items"

# 5. Push
git push origin feature/add-invoice-validation

# 6. Create PR on GitHub
# GitHub Actions starts automatically

# 7. Monitor
# Open Actions tab → Watch workflow
# Takes 10-12 minutes

# 8. Results
# ✅ Build: Pass
# ✅ Unit Tests: 1,250 passed (95.2% coverage)
# ✅ Integration Tests: 342 passed
# ✅ Security: 0 vulnerabilities
# ✅ Smoke Tests: Health endpoints OK

# 9. Request review
# Add reviewer comment

# 10. Get approved & merge
git pull origin develop
git merge feature/add-invoice-validation
git push origin develop
# Delete branch on GitHub
```

---

## Testing in GitHub Actions vs. Local

| Scenario | Local Testing | GitHub Actions |
|----------|--------------|-----------------|
| **When** | Before push | After push (auto) |
| **Speed** | Fast (your machine) | 10-12 min (shared runner) |
| **Coverage** | Manual collection | Auto via XPlat |
| **DB Access** | Your local DB | Test DB via secrets |
| **Security** | No scanning | Full scan included |
| **Cost** | Free (local) | Free (GitHub included) |

---

## Key Commands Reference

```bash
# Daily workflow
git checkout -b feature/description      # Create branch
dotnet build --configuration Release    # Build locally
dotnet test --filter "Category!=Integration"  # Test locally
git add .                                # Stage changes
git commit -m "type(scope): message"    # Commit
git push origin feature/description      # Push & trigger GitHub Actions

# Test specifically
dotnet test --filter "ClassName=MyTest"  # Run specific test class
dotnet test --filter "TestMethod=TestName"  # Run specific test
dotnet test --filter "Category=Integration"  # Run only integration
dotnet test --filter "Category!=Integration" # Run only unit

# Coverage
dotnet test /p:CollectCoverage=true     # Collect locally
dotnet test Rogue.API.Tests              # All test projects
dotnet test Rogue.API.Tests --configuration Release  # Match CI
```

---

## CI/CD Status in README

Your actions contribute to repo health:

```markdown
# SoloManager - Construction Management System

[![CI Tests](https://github.com/Global-Management/Solomanager-dev/actions/workflows/ci-complete.yml/badge.svg)](https://github.com/Global-Management/Solomanager-dev/actions)

Test Status: [Click badge to see latest results]
Coverage: 95%+ line coverage requirement enforced
```

---

## Getting Help

**Problem?** Check in this order:

1. **Local test pass?** → Run `dotnet test` locally first
2. **GitHub Actions logs?** → Click job in Actions tab for details
3. **Secrets configured?** → Verify in Settings → Secrets
4. **This guide?** → See Troubleshooting section
5. **Team?** → Ask senior dev for help

---

## Next Steps

- ✅ Verify secrets configured
- ✅ Run tests locally
- ✅ Push first branch and watch GitHub Actions
- ✅ Fix any failures
- ✅ Request code review
- ✅ Merge and celebrate!

---

**Document Version:** 1.0
**Last Updated:** 2025-11-18
**Maintainer:** DevOps Team
