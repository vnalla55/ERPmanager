# CI/CD Quick Reference Card

**TL;DR** - Essential commands and key info for developers

---

## Run Tests Locally (Before Pushing)

```powershell
# Complete test suite (recommended)
./test-after-changes.ps1

# Unit tests only (faster feedback)
./test-after-changes.ps1 -SkipIntegration

# Debug mode
./test-after-changes.ps1 -Verbose

# Skip everything (NOT RECOMMENDED - risky!)
./test-after-changes.ps1 -SkipIntegration -SkipSmoke
```

---

## Pipeline Status

### GitHub Actions
1. Push to GitHub
2. Go to **Actions** tab
3. See workflow: ".NET 6 CI with Tests"
4. Monitor 5 stages: Code Quality → Unit Tests → Integration Tests → Security → Smoke Test

### Azure DevOps
1. Push to Azure DevOps
2. Go to **Pipelines** → **All**
3. Select "solomanager-dev" or current pipeline
4. See stages: Build → Test → Quality Gate

---

## Test Execution Timeline

```
Stage 1: Code Quality        8 seconds
Stage 2: Unit Tests         45 seconds (parallel)
Stage 3: Integration Tests  75 seconds (parallel)
Stage 4: Security Scan      15 seconds (parallel)
Stage 5: Smoke Tests        30 seconds
────────────────────────────────────
TOTAL:                    ~2-3 minutes
```

---

## File Locations

| File | Purpose |
|------|---------|
| `.github/workflows/ci-complete.yml` | GitHub Actions workflow |
| `azure-pipelines-ci.yml` | Azure DevOps pipeline |
| `test-after-changes.ps1` | Local test automation |
| `docs/cicd/CI_CD_OPTIMIZATION_STRATEGY.md` | Full strategy (detailed) |
| `docs/cicd/IMPLEMENTATION_GUIDE.md` | Getting started guide |
| `docs/cicd/QUICK_REFERENCE.md` | This file |

---

## Common Errors & Fixes

| Error | Fix |
|-------|-----|
| "Health endpoint timeout" | Check database connectivity |
| "Tests take too long" | Normal (2-3 min). Use `-SkipIntegration` for faster feedback |
| "TELERIK_NUGET_KEY not set" | Add to GitHub Secrets or Azure DevOps Variables |
| "Integration tests fail locally" | Set: `$env:ConnectionStrings__DefaultConnection = "..."`  |
| "API won't start in CI" | Already fixed in Program.cs (Hangfire config) |

---

## Code Coverage

```
Current target:  ≥80%
Location:        coverage.cobertura.xml (generated after tests)
View in:         Codecov.io (with GitHub/Azure integration)
Branch rules:    Main branch requires ≥80% coverage
```

---

## Key Metrics

| Metric | Target | Current |
|--------|--------|---------|
| Build time | <2 min | ~8s |
| Unit test time | <1 min | ~45s |
| Integration test time | <2 min | ~75s |
| Smoke test time | <1 min | ~30s |
| Code coverage | ≥80% | TBD |
| Test pass rate | ≥99% | TBD |

---

## Pre-Commit Checklist

Before running `git push`:

```powershell
# 1. Run tests locally
./test-after-changes.ps1

# 2. Check linter (if configured)
dotnet build --configuration Release

# 3. Verify no hardcoded secrets
git diff --cached | grep -i "password\|key\|secret"

# 4. Push when all pass
git push
```

---

## PR Requirements

Pull requests must:
- ✅ Pass all unit tests
- ✅ Pass all integration tests
- ✅ Pass health endpoint check
- ✅ Maintain ≥80% code coverage
- ✅ Have 0 security vulnerabilities

---

## Environment Variables (Local Testing)

```powershell
# Set if not already configured
$env:ConnectionStrings__DefaultConnection = "Server=YOUR_SERVER;Database=SoloManager_Dev;User Id=sa;Password=YOUR_PASSWORD;"
$env:JWT__SecretKey = "your-256-bit-jwt-secret-key-here"
$env:Telerik__NugetKey = "your-telerik-key"

# Then run tests
./test-after-changes.ps1
```

---

## Branch Protection Rules

**Main/Master Branch:**
- Require pull request reviews: ✅ 1 reviewer
- Require status checks: ✅ All CI tests pass
- Require branches to be up to date: ✅ Yes
- Allow auto-merge: ❌ No (requires manual verification)
- Dismiss stale PR approvals: ✅ Yes

---

## Health Check Endpoints

| Endpoint | Purpose | Expected Response | Timeout |
|----------|---------|-------------------|---------|
| `/health/live` | Liveness probe (k8s) | `200 OK` | <100ms |
| `/health/ready` | Readiness probe | `200 OK` + details | <3s |
| `/health` | Full diagnostic | `200 OK` + all checks | <5s |

---

## Troubleshooting Quick Links

**Pipeline Issues:**
1. GitHub: Actions tab → Failed workflow → See logs
2. Azure DevOps: Pipelines → Runs → Click run → Logs tab

**Test Issues:**
1. Run locally with `-Verbose`: `./test-after-changes.ps1 -Verbose`
2. Check database connection: `dotnet user-secrets list`
3. Review `test-results.trx` (XML test results)

**Startup Issues:**
1. Check Program.cs diagnostic output
2. Verify Hangfire configuration (already optimized)
3. Check health endpoints work: `curl https://localhost:44365/health/ready`

---

## Deployment After Tests Pass

```bash
# When all CI tests pass:
1. PR is automatically ready for merge
2. Merge to main branch
3. Monitor deployment pipeline (separate from CI)
4. Verify health endpoints post-deployment
5. Monitor production logs for errors
```

---

## Performance Optimization (Phase 2)

If tests are slow, these optimizations help:

1. **Lighter health checks** (3-5s faster)
   - Remove LoginHealthCheck
   - Remove DbContextCheck
   - Keep connection-only check

2. **Parallel execution** (Already enabled)
   - Unit tests in parallel: 45s
   - Integration tests in parallel: 75s

3. **Hangfire lazy init** (5-8s faster)
   - Move to background task
   - Don't block HTTP startup

---

## Monitoring Dashboard

**GitHub:**
Go to repo → Insights → Actions to see:
- Pass/fail trends
- Workflow duration over time
- Top failed tests

**Azure DevOps:**
Go to Pipelines → Analytics to see:
- Pass/fail trends
- Pipeline duration
- Success rates by branch

---

## One-Liner Cheat Sheet

```powershell
# Run everything
./test-after-changes.ps1

# Fast unit-only tests
./test-after-changes.ps1 -SkipIntegration

# Verbose debugging
./test-after-changes.ps1 -Verbose

# See test results (Windows)
Invoke-Item unit-tests.trx

# Count passing tests
[xml]$results = Get-Content unit-tests.trx
$results.TestRun.Results.UnitTestResult | Where-Object { $_.outcome -eq 'Passed' } | Measure-Object
```

---

## Key Contacts / Resources

| Need | Resource |
|------|----------|
| **Full strategy** | `docs/cicd/CI_CD_OPTIMIZATION_STRATEGY.md` |
| **Getting started** | `docs/cicd/IMPLEMENTATION_GUIDE.md` |
| **Test failures** | GitHub Actions Logs OR Azure DevOps Logs |
| **Performance issues** | Run `./test-after-changes.ps1 -Verbose` |
| **.NET 6 migration** | `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` |

---

## Success = ✅

Your CI/CD is working when:

```
✅ Run: ./test-after-changes.ps1
✅ Result: All 5 stages pass
✅ Time: ~2-3 minutes total
✅ Coverage: ≥80%
✅ Push to GitHub/Azure DevOps
✅ Workflow runs automatically
✅ Tests pass without manual intervention
✅ PR requires tests to pass before merge
✅ No regressions reach production
```

---

**Last Updated:** 2025-11-17  
**Version:** 1.0  
**Status:** Ready for Production
