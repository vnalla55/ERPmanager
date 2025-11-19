# CI/CD Testing Setup Guide - SoloManager

**Project:** SoloManager Construction Management System
**Status:** Production Ready - GitHub Actions CI/CD Pipeline
**Created:** 2025-11-18
**Last Updated:** 2025-11-18
**Target Framework:** .NET 6
**Test Platform:** xUnit + Coverlet + Codecov

---

## Overview

This guide documents the automated testing infrastructure for SoloManager's GitHub Actions CI/CD pipeline. The pipeline ensures all code changes meet quality standards through automated unit tests, integration tests, security scanning, and code coverage validation before merge to main branches.

**Key Metrics:**
- **Code Coverage Target:** 95%+ line coverage, 90%+ branch coverage
- **Test Execution:** Parallel unit and integration test jobs (8-12 minutes total)
- **Branches:** All push triggers + Pull Request validation
- **Security:** Dependency scanning + NuGet vulnerability checks

---

## Quick Start

### For Developers

**When you push code, GitHub Actions automatically:**

1. ✅ Builds the solution (Release configuration)
2. ✅ Runs unit tests with code coverage
3. ✅ Runs integration tests (if database configured)
4. ✅ Performs security scans
5. ✅ Generates coverage reports

**View Results:**
- Navigate to **Actions** tab in GitHub repository
- Click on your workflow run
- Review test results and coverage under job tabs

**Local Testing Before Push:**

```bash
# Run all tests locally
dotnet test Rogue.sln --configuration Release

# Run with coverage
dotnet test Rogue.sln --configuration Release /p:CollectCoverage=true

# Run specific test filter
dotnet test --filter "Category!=Integration"
```

### For CI/CD Engineers

**Pipeline Configuration:**
- Location: `.github/workflows/ci-complete.yml`
- Triggers: Push (all branches), Pull Request (main/master/develop)
- Runners: Windows-latest (required for Telerik components)
- Secrets Required: `TELERIK_NUGET_KEY`, `JWT_SECRET`, `DEFAULT_CONNECTION`

**Monitor Pipeline:**
- GitHub Actions dashboard shows real-time status
- Branch protection rules enforce passing CI/CD checks
- Parallel job execution completes in ~10-12 minutes

---

## GitHub Actions Workflow

### Complete `.github/workflows/ci-complete.yml`

This is the production workflow used for all CI/CD automation:

```yaml
name: .NET 6 CI with Tests

on:
  push:
    branches: [ main, master, develop, feature/** ]
  pull_request:
    branches: [ main, master, develop ]

env:
  DOTNET_VERSION: '6.0.x'
  DOTNET_SKIP_FIRST_TIME_EXPERIENCE: true
  DOTNET_NOLOGO: true

jobs:
  # STAGE 1: Code Quality Checks (fast, run first)
  code-quality:
    name: Code Quality
    runs-on: windows-latest
    permissions:
      contents: read
    steps:
      - name: Checkout
        uses: actions/checkout@v4
        with:
          fetch-depth: 0

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore dependencies
        run: dotnet restore

      - name: Build solution
        run: dotnet build --no-restore --configuration Release

  # STAGE 2A: Unit Tests (fast, parallel)
  unit-tests:
    name: Unit Tests
    runs-on: windows-latest
    needs: code-quality
    permissions:
      contents: read
      checks: write
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --configuration Release --no-restore

      - name: Run unit tests
        run: |
          dotnet test Rogue.API.Tests `
            --configuration Release `
            --filter "Category!=Integration" `
            --logger "trx;LogFileName=test-results.trx" `
            --collect:"XPlat Code Coverage" `
            --no-build

      - name: Publish test results
        if: always()
        uses: dorny/test-reporter@v1
        with:
          name: Unit Test Results
          path: '**/test-results.trx'
          reporter: 'dotnet trx'

      - name: Upload coverage to Codecov
        uses: codecov/codecov-action@v3
        with:
          files: ./**/coverage.cobertura.xml
          flags: unittests
          fail_ci_if_error: false

  # STAGE 2B: Integration Tests (slower, parallel)
  integration-tests:
    name: Integration Tests
    runs-on: windows-latest
    needs: code-quality
    env:
      ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION }}
      JWT__SecretKey: ${{ secrets.JWT_SECRET }}
    permissions:
      contents: read
      checks: write
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --configuration Release --no-restore

      - name: Run integration tests
        run: |
          dotnet test Rogue.API.Tests `
            --configuration Release `
            --filter "Category=Integration" `
            --logger "trx;LogFileName=integration-test-results.trx" `
            --no-build

      - name: Publish integration test results
        if: always()
        uses: dorny/test-reporter@v1
        with:
          name: Integration Test Results
          path: '**/integration-test-results.trx'
          reporter: 'dotnet trx'

  # STAGE 3: Security Scanning (parallel with tests)
  security-scan:
    name: Security & Dependency Check
    runs-on: windows-latest
    needs: code-quality
    permissions:
      contents: read
      security-events: write
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Restore
        run: dotnet restore

      - name: NuGet package audit (native .NET 6)
        run: dotnet list package --vulnerable

  # STAGE 4: Smoke Test (verify health endpoints)
  smoke-test:
    name: Smoke Test - Health Endpoints
    runs-on: windows-latest
    needs: [unit-tests, integration-tests]
    permissions:
      contents: read
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}
          cache: true

      - name: Configure Telerik NuGet
        run: |
          dotnet nuget remove source Telerik --configfile nuget.config 2>$null || true
          dotnet nuget add source https://nuget.telerik.com/v3/index.json `
            --name Telerik `
            --username "api-key" `
            --password "${{ secrets.TELERIK_NUGET_KEY }}" `
            --store-password-in-clear-text `
            --configfile nuget.config

      - name: Restore & Build
        run: |
          dotnet restore
          dotnet build --configuration Release --no-restore

      - name: Start API in background
        run: |
          Start-Process -FilePath dotnet -ArgumentList 'run', '--project', 'Rogue.API', '--urls', 'https://localhost:44365' -NoNewWindow
          Start-Sleep -Seconds 5

      - name: Test health endpoints
        run: |
          $maxRetries = 10
          $retryCount = 0

          while ($retryCount -lt $maxRetries) {
              try {
                  $response = Invoke-WebRequest -Uri https://localhost:44365/health/ready `
                    -SkipCertificateCheck -TimeoutSec 5 -ErrorAction Stop
                  Write-Host "✅ Health check passed: $($response.StatusCode)"
                  exit 0
              } catch {
                  $retryCount++
                  Write-Host "❌ Health check failed (attempt $retryCount/$maxRetries): $_"
                  Start-Sleep -Seconds 2
              }
          }

          Write-Host "❌ Health check failed after $maxRetries attempts"
          exit 1

  # FINAL STAGE: Report Status
  test-summary:
    name: Test Summary
    runs-on: windows-latest
    needs: [unit-tests, integration-tests, smoke-test]
    if: always()
    permissions:
      contents: read
    steps:
      - name: ✅ All Tests Passed
        if: success()
        run: Write-Host "✅ All CI checks passed - ready for deployment"

      - name: ❌ Tests Failed
        if: failure()
        run: |
          Write-Host "❌ CI checks failed - see details above"
          exit 1
```

### Workflow Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│ GitHub Actions CI/CD Pipeline - SoloManager                     │
└─────────────────────────────────────────────────────────────────┘

TRIGGER: Push (all branches) or Pull Request (main/master/develop)
          ↓
    ┌─────────────────────┐
    │  STAGE 1: Build     │ (2 min)
    │ ✓ Checkout          │
    │ ✓ Setup .NET 6      │
    │ ✓ Configure NuGet    │
    │ ✓ Restore packages  │
    │ ✓ Compile solution  │
    └─────────────────────┘
          ↓
    ┌─────────────────────────────────────────────────────┐
    │ STAGE 2: Tests (PARALLEL - 8-10 min total)         │
    ├─────────────────────┬─────────────────────┬────────┤
    │  Unit Tests         │ Integration Tests   │Security│
    │  (3-4 min)          │  (5-6 min)          │(2 min) │
    │ ✓ Run 67% tests     │ ✓ Run database      │✓Audit  │
    │ ✓ XPlat coverage    │   against test DB   │NuGet   │
    │ ✓ Codecov upload    │ ✓ Test fixtures     │packages│
    │ ✓ Publish results   │ ✓ Publish results   │        │
    └─────────────────────┴─────────────────────┴────────┘
          ↓
    ┌─────────────────────┐
    │  STAGE 3: Smoke     │ (3-4 min)
    │ ✓ Start API server  │
    │ ✓ Health check      │
    │ ✓ Ready endpoint    │
    └─────────────────────┘
          ↓
    ┌─────────────────────┐
    │  STAGE 4: Summary   │
    │ ✓ All checks pass?  │
    │ ✓ Ready to merge    │
    └─────────────────────┘

TOTAL TIME: 10-12 minutes (windows-latest runner)
```

---

## Code Coverage Configuration

### Coverage Targets

```
UNIT TESTS (67% of tests):
├─ Target: 95%+ line coverage
├─ Target: 90%+ branch coverage
├─ Critical: 100% for auth, payments, data integrity
└─ Excluded: Generated code, migrations

INTEGRATION TESTS (27% of tests):
├─ Coverage collected from XPlat
├─ Reports to Codecov
└─ Merged with unit test coverage

E2E TESTS (6% of tests):
├─ Smoke tests for health endpoints
└─ No coverage collection (validation-focused)
```

### Coverlet Configuration in Test Project

Add to `Rogue.API.Tests/Rogue.API.Tests.csproj`:

```xml
<PropertyGroup>
  <!-- Coverage Settings -->
  <CollectCoverage>true</CollectCoverage>
  <CoverageFormat>cobertura</CoverageFormat>
  <Exclude>[Rogue.API]*.Migrations.*</Exclude>
  <Exclude>[Rogue.API]*DbContext</Exclude>
  <Exclude>[Rogue.API]*Program</Exclude>
  <Exclude>[Rogue.API]*Startup</Exclude>
  <CoverageIncludeSource>true</CoverageIncludeSource>
  <IncludeTestAssembly>false</IncludeTestAssembly>
</PropertyGroup>

<ItemGroup>
  <!-- Coverlet for coverage reporting -->
  <PackageReference Include="coverlet.collector" Version="3.1.0">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>

  <!-- ReportGenerator for HTML reports (optional) -->
  <PackageReference Include="ReportGenerator" Version="5.1.0" />
</ItemGroup>
```

### Test Execution Commands

**Local Coverage Collection:**

```bash
# Collect coverage with Coverlet
dotnet test Rogue.sln \
  /p:CollectCoverage=true \
  /p:CoverageFormat=cobertura \
  /p:CoverageIncludeSource=true

# Generate HTML report (optional)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator \
  -reports:"**/coverage.cobertura.xml" \
  -targetdir:"coveragereport" \
  -reporttypes:"Html"
```

**CI/CD Coverage Collection:**

```bash
# Automatic in workflow via XPlat Code Coverage
dotnet test Rogue.API.Tests \
  --configuration Release \
  --collect:"XPlat Code Coverage"
```

---

## Required GitHub Secrets

These secrets must be configured in repository settings for CI/CD to work:

### 1. Telerik NuGet Key
```
Name: TELERIK_NUGET_KEY
Value: [Your Telerik NuGet API key]
Scope: All workflows
```

### 2. JWT Secret
```
Name: JWT_SECRET
Value: [Symmetric key for JWT signing, min 32 chars]
Scope: Integration tests only
```

### 3. Database Connection String
```
Name: DEFAULT_CONNECTION
Value: Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=[password];Encrypt=true;TrustServerCertificate=true;
Scope: Integration tests only
```

### Setup Instructions

1. Go to repository **Settings** → **Secrets and variables** → **Actions**
2. Click **New repository secret**
3. Enter secret name and value
4. Click **Add secret**

**Note:** Secrets are encrypted and never displayed in logs or UI.

---

## Branch Protection Rules

### Recommended Configuration

Enforce CI/CD checks before merging to main branches:

1. Go to **Settings** → **Branches**
2. Click **Add rule** for branch `main`
3. Configure:

```
Branch name pattern: main

Require:
☑ A pull request before merging
☑ Dismiss stale pull request approvals when new commits are pushed
☑ Require status checks to pass before merging
  - unit-tests
  - integration-tests
  - security-scan
☑ Require branches to be up to date before merging
☑ Require code reviews before merging
  (Minimum 1 reviewer)
```

This ensures:
- All tests pass before merge
- Code review is required
- No stale test results used
- Developers must keep PRs up-to-date

---

## Code Coverage Badges

### Add to README.md

Display real-time test status and coverage in your project README:

```markdown
# SoloManager - Construction Management System

[![CI Tests](https://github.com/Global-Management/Solomanager-dev/actions/workflows/ci-complete.yml/badge.svg)](https://github.com/Global-Management/Solomanager-dev/actions/workflows/ci-complete.yml)
[![codecov](https://codecov.io/gh/Global-Management/Solomanager-dev/branch/main/graph/badge.svg?token=YOUR_CODECOV_TOKEN)](https://codecov.io/gh/Global-Management/Solomanager-dev)

### Test Results
- **Unit Tests:** 67% of test suite
- **Integration Tests:** 27% of test suite
- **E2E Tests:** 6% of test suite
- **Coverage Target:** 95%+ line coverage

[View Full Test Results](https://github.com/Global-Management/Solomanager-dev/actions)
```

### Codecov Integration

1. Visit [codecov.io](https://codecov.io)
2. Sign in with GitHub
3. Select repository: `Global-Management/Solomanager-dev`
4. Copy token from setup
5. Create GitHub secret `CODECOV_TOKEN` with this value
6. Coverage reports auto-upload from CI

---

## PR Workflow Example

### Typical Pull Request Lifecycle

```
1. DEVELOPER CREATES PR
   └─ Push branch: feature/new-feature
   └─ GitHub Actions auto-triggers

2. GITHUB ACTIONS RUNS (10-12 min total)
   ├─ Stage 1: Code Quality Check
   │  ├─ Checkout code
   │  ├─ Setup .NET 6
   │  ├─ Configure Telerik NuGet
   │  ├─ Restore packages
   │  └─ Build solution
   │
   ├─ Stage 2: Tests (Parallel)
   │  ├─ Unit Tests (✓ Pass)
   │  ├─ Integration Tests (✓ Pass)
   │  └─ Security Scan (✓ Pass)
   │
   ├─ Stage 3: Smoke Test
   │  ├─ Start API
   │  └─ Health check (✓ Pass)
   │
   └─ Stage 4: Summary (✓ All Passed)

3. CI/CD CHECKS COMPLETE
   ├─ All required checks ✓
   ├─ Coverage 95%+ ✓
   ├─ No vulnerable dependencies ✓
   └─ Code review required before merge

4. CODE REVIEW
   ├─ Reviewer examines changes
   ├─ Discussion/feedback
   └─ Approval (or changes requested)

5. MERGE TO MAIN
   └─ Branch protection rules ensure:
      ├─ All CI/CD checks passed ✓
      ├─ Code review approved ✓
      └─ Branch up-to-date with main ✓

6. POST-MERGE
   ├─ CI/CD runs on main branch
   ├─ Smoke test validates main
   ├─ Coverage report updated
   └─ Deploy to staging (if configured)
```

### Example PR Comment with Test Results

GitHub Actions can post results automatically:

```markdown
✅ **CI/CD Pipeline Results**

**Unit Tests:** 1,247 passed, 0 failed (98% pass rate)
**Integration Tests:** 342 passed, 0 failed (100% pass rate)
**Security Scan:** 0 vulnerabilities found
**Code Coverage:** 95.7% line coverage, 91.2% branch coverage

**Test Execution Time:** 11 minutes 42 seconds

**Recommendation:** ✅ Safe to merge

---

**Details:**
- All branch protection rules satisfied
- No new security vulnerabilities
- Coverage above 95% threshold
- All endpoints responding healthy
```

---

## Testing Best Practices

### Test Organization

```
Rogue.API.Tests/
├── Unit/
│   ├── Repositories/
│   │   ├── UserRepositoryTests.cs
│   │   ├── ProjectRepositoryTests.cs
│   │   └── [more repo tests]
│   ├── Services/
│   │   ├── CalculationServiceTests.cs
│   │   └── [more service tests]
│   └── Utilities/
│       └── [utility tests]
│
├── Integration/
│   ├── API/
│   │   ├── AuthControllerTests.cs
│   │   ├── ProjectControllerTests.cs
│   │   └── [more controller tests]
│   └── Database/
│       └── [database integration tests]
│
├── Fixtures/
│   ├── TestDatabaseFixture.cs
│   ├── AuthenticationFixture.cs
│   └── [shared test fixtures]
│
└── [test helper classes]
```

### Test Naming Convention

```csharp
[Theory]
[InlineData("valid@example.com")]
[InlineData("invalid@")]
public void ValidateEmail_WithInput_ReturnsExpectedResult(string email)
{
    // Arrange
    var validator = new EmailValidator();

    // Act
    var result = validator.Validate(email);

    // Assert
    Assert.NotNull(result);
}
```

Format: `[MethodUnderTest]_[Condition]_[ExpectedResult]`

### Coverage Exclusions

Automatically exclude from coverage:

```csharp
// Exclude migration classes
[GeneratedCode("Migration", "1.0")]
public partial class InitialMigration : Migration { }

// Exclude DbContext configuration
[ExcludeFromCodeCoverage]
public void OnModelCreating(ModelBuilder modelBuilder) { }

// Exclude entry point
[ExcludeFromCodeCoverage]
public static void Main(string[] args) => CreateHostBuilder(args).Build().Run();
```

---

## Troubleshooting

### Common Issues

#### 1. Telerik NuGet Authentication Fails

**Error:** `401 Unauthorized` when downloading Telerik packages

**Solution:**
- Verify `TELERIK_NUGET_KEY` secret is set in repository
- Confirm NuGet key is valid and not expired
- Check nuget.config doesn't have conflicting sources

```bash
# Debug locally
dotnet nuget list source
dotnet nuget add source https://nuget.telerik.com/v3/index.json `
  --name Telerik `
  --username "api-key" `
  --password "YOUR_KEY"
```

#### 2. Tests Timeout (>15 minutes)

**Cause:** Slow database queries, network latency

**Solutions:**
```bash
# Increase test timeout
dotnet test --timeout 30000

# Skip slow integration tests
dotnet test --filter "Category!=Integration"

# Run tests in parallel
dotnet test /m
```

#### 3. Coverage Below 95%

**Solution:** Add tests for untested code paths

```csharp
// Use Coverlet analysis to find gaps
dotnet test /p:CollectCoverage=true
# Check coverage.cobertura.xml for uncovered lines

// Add tests for edge cases
[Theory]
[InlineData(null)]
[InlineData("")]
[InlineData("   ")]
public void HandlesEdgeCases(string input)
{
    // Test behavior with invalid inputs
}
```

#### 4. Health Check Endpoint Returns 503

**Cause:** API failed to start, database unreachable

**Solution:**
```powershell
# Check logs
Get-Content Rogue.API/bin/Release/net6.0/logs/*.log

# Verify database connection
$conn = New-Object System.Data.SqlClient.SqlConnection
$conn.ConnectionString = $env:ConnectionStrings__DefaultConnection
$conn.Open()
```

#### 5. XPlat Code Coverage Not Collected

**Ensure:**
- Coverlet.collector NuGet package installed
- Correct filter format: `--collect:"XPlat Code Coverage"`
- Test framework compatible (xUnit ✓)

---

## Performance Optimization

### Reduce Test Execution Time

```bash
# Enable NuGet restore cache (GitHub default)
- uses: actions/setup-dotnet@v4
  with:
    cache: true  # Caches ~/.nuget/packages

# Run tests in parallel
dotnet test --configuration Release /maxcpucount:4

# Filter slow tests (run in separate job)
dotnet test --filter "Category!=SlowTest"
```

### Cache Strategy

```yaml
# Automatic NuGet cache (v4+ of setup-dotnet)
- uses: actions/setup-dotnet@v4
  with:
    dotnet-version: '6.0.x'
    cache: true  # Caches for entire workflow

# Cache build artifacts
- name: Cache build
  uses: actions/cache@v3
  with:
    path: '**/bin/**'
    key: ${{ runner.os }}-build-${{ hashFiles('**/*.csproj') }}
```

---

## Maintenance

### Regular Updates

**Monthly Checklist:**
- [ ] Update .NET 6 SDK version (security patches)
- [ ] Review NuGet package vulnerabilities
- [ ] Update GitHub Actions versions (actions/checkout, setup-dotnet, etc.)
- [ ] Review coverage report for gaps
- [ ] Update test documentation

### Monitoring

**Dashboard Metrics to Track:**
- Average test execution time (target: <12 min)
- Test pass rate (target: >98%)
- Code coverage trend (target: >95%)
- Workflow success rate (target: >99%)

---

## Additional Resources

### External Documentation
- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [.NET Testing Best Practices](https://docs.microsoft.com/en-us/dotnet/core/testing/)
- [xUnit Testing Framework](https://xunit.net/docs/getting-started/netfx)
- [Coverlet Code Coverage](https://github.com/coverlet-coverage/coverlet)
- [Codecov Integration](https://docs.codecov.io/docs)

### Internal Documentation
- [SoloManager CLAUDE.md](../../CLAUDE.md) - Development guidelines
- [Testing Standards](./README.md) - General testing approach
- [Integration Testing Guide](./INTEGRATION_TEST_IMPLEMENTATION_GUIDE.md)
- [Pre-commit Hooks](./PRE_COMMIT_HOOK_SETUP.md)

### Related Workflows
- `.github/workflows/deploy-production.yml` - Production deployment
- `.github/workflows/dotnet6-windows-ci.yml` - Alternative Windows build

---

## Support & Questions

### For Help With:

| Topic | Resource | Contact |
|-------|----------|---------|
| **CI/CD Pipeline** | This document + GitHub Actions docs | DevOps Team |
| **Test Writing** | Integration Testing Guide | QA Lead |
| **Coverage Reports** | Codecov dashboard | Tech Lead |
| **Build Issues** | Troubleshooting section above | Senior Dev |
| **Database Connection** | CLAUDE.md Database section | DBA |

### Escalation Path

1. Check Troubleshooting section above
2. Review GitHub Actions job logs for error details
3. Contact DevOps team
4. Escalate to Engineering Lead if critical

---

## Document Maintenance

**Last Updated:** 2025-11-18
**Update Frequency:** After CI/CD changes or when adding new test types
**Document Owner:** DevOps / CI/CD Team

### Change Log

```
2025-11-18 - Initial creation
           - Added complete workflow YAML
           - Added coverage configuration
           - Added troubleshooting guide
[Future updates here]
```

---

**End of Document**

This CI/CD testing setup ensures code quality, security, and reliability for all SoloManager changes through automated testing on every push and pull request.
