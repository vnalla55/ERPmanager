# Code Coverage Configuration Guide

**Project:** SoloManager API Tests (Rogue.API.Tests)
**Tool:** Coverlet (.NET Code Coverage)
**Target:** 95%+ line coverage, 90%+ branch coverage
**Framework:** xUnit Test Framework

---

## Overview

Code coverage measures how much of your production code is executed by tests. SoloManager targets **95%+ line coverage** to ensure reliability and reduce production bugs.

**Coverage Metrics:**
- **Line Coverage:** Percentage of executable lines tested
- **Branch Coverage:** Percentage of conditional branches tested
- **Method Coverage:** Percentage of methods called by tests

---

## Coverlet Configuration

### Install Coverlet in Test Project

The test project already has Coverlet configured:

```xml
<!-- Rogue.API.Tests/Rogue.API.Tests.csproj -->
<ItemGroup>
  <PackageReference Include="coverlet.collector" Version="3.1.0">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
</ItemGroup>
```

### Add Coverage Settings

Add these properties to `Rogue.API.Tests.csproj` for automated coverage collection:

```xml
<PropertyGroup>
  <!-- Coverlet Code Coverage Configuration -->
  <CollectCoverage>false</CollectCoverage>
  <CoverageFormat>cobertura</CoverageFormat>
  <Include>[Rogue.API]*</Include>
  <Exclude>[Rogue.API]*.Migrations.*</Exclude>
  <Exclude>[Rogue.API]*DbContext</Exclude>
  <Exclude>[Rogue.API]*Program</Exclude>
  <Exclude>[Rogue.API]*Startup</Exclude>
  <ExcludeByFile>**/*.xaml.cs</ExcludeByFile>
  <CoverageIncludeSource>true</CoverageIncludeSource>
  <IncludeTestAssembly>false</IncludeTestAssembly>
  <CoverageDirectory>$(SolutionDir)CodeCoverage</CoverageDirectory>
</PropertyGroup>
```

### Configuration Explanation

| Setting | Value | Purpose |
|---------|-------|---------|
| `CollectCoverage` | false | Don't collect by default (opt-in via CLI) |
| `CoverageFormat` | cobertura | XML format for tools like Codecov |
| `Include` | [Rogue.API]* | Only measure Rogue.API project |
| `Exclude` | *.Migrations.* | Skip EF migrations (auto-generated) |
| `Exclude` | *DbContext | Skip DbContext setup code |
| `Exclude` | *Program | Skip entry point |
| `ExcludeByFile` | **.xaml.cs | Skip WPF/XAML generated code |
| `CoverageIncludeSource` | true | Include source code in XML report |
| `IncludeTestAssembly` | false | Don't measure test code itself |
| `CoverageDirectory` | CodeCoverage | Output directory for reports |

---

## Collecting Coverage Locally

### Option 1: Run Tests with Coverage Collection

```bash
# Collect coverage for all tests
dotnet test Rogue.API.Tests `
  /p:CollectCoverage=true `
  /p:CoverageFormat=cobertura
```

**Output:** `CodeCoverage/coverage.cobertura.xml`

### Option 2: Using Test Explorer

In Visual Studio:

1. Open **Test Explorer** (View → Test Explorer)
2. Click **Run All Tests**
3. Right-click test results → **Code Coverage** → **Analyze Code Coverage**
4. View coverage by class and method

### Option 3: Using XPlat Coverage (GitHub Actions method)

```bash
dotnet test Rogue.API.Tests `
  --configuration Release `
  --collect:"XPlat Code Coverage"
```

Creates `coverage.cobertura.xml` automatically.

---

## Analyzing Coverage Reports

### View Coverage XML

```bash
# Find coverage files
Get-ChildItem -Path . -Filter "coverage.cobertura.xml" -Recurse

# Open in text editor to see line-by-line coverage
[xml]$coverage = Get-Content "CodeCoverage/coverage.cobertura.xml"

# Extract overall coverage percentage
$lineRate = [double]$coverage.coverage.'line-rate' * 100
Write-Host "Overall Line Coverage: $lineRate%"

# Find uncovered lines
foreach ($package in $coverage.coverage.packages.package) {
  foreach ($class in $package.classes.class) {
    $name = $class.name
    $lineCoverage = [double]$class.'line-rate' * 100
    if ($lineCoverage -lt 90) {
      Write-Host "Low coverage in $name : $lineCoverage%"
    }
  }
}
```

### Generate HTML Report

Install ReportGenerator (optional):

```bash
# Install globally
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator `
  -reports:"CodeCoverage/coverage.cobertura.xml" `
  -targetdir:"coveragereport" `
  -reporttypes:"Html"

# Open report
Start-Process "coveragereport\index.html"
```

**Features:**
- Visual coverage by file
- Highlighted uncovered lines
- Branch coverage details
- Trend analysis

### Codecov Dashboard

Coverage automatically uploads to Codecov in GitHub Actions:

1. Visit [codecov.io](https://codecov.io)
2. Click **Global-Management/Solomanager-dev** repo
3. View:
   - Coverage trend over time
   - File-by-file coverage
   - Pull request coverage comparison
   - Coverage badges

---

## Identifying Low Coverage

### Find Untested Code

```bash
# Run tests with coverage
dotnet test Rogue.API.Tests /p:CollectCoverage=true

# Parse XML to find low coverage areas
[xml]$coverage = Get-Content "CodeCoverage/coverage.cobertura.xml"

foreach ($package in $coverage.coverage.packages.package) {
  foreach ($class in $package.classes.class) {
    $coverage = [double]$class.'line-rate' * 100
    if ($coverage -lt 80) {
      Write-Host "⚠️  $($class.name): $coverage% coverage"
    }
  }
}
```

### Common Areas with Low Coverage

| Area | Why | How to Test |
|------|-----|-----------|
| **Error Handlers** | Edge cases hard to trigger | Add tests for exceptions |
| **External APIs** | Hard to mock | Use Moq for external calls |
| **Async/Await** | Complex execution paths | Test cancellation, timeouts |
| **Database** | Requires test DB | Integration tests |
| **Configuration** | Static initialization | Unit tests for settings |

### Add Tests for Untested Code

```csharp
// Example: Test error handling
[Fact]
public async Task ProcessInvoice_WithNullInput_ThrowsArgumentNullException()
{
    // Arrange
    var service = new InvoiceService(_mockRepository);

    // Act & Assert
    await Assert.ThrowsAsync<ArgumentNullException>(() =>
        service.ProcessInvoice(null));
}

// Example: Test edge cases
[Theory]
[InlineData(0)]
[InlineData(-1)]
[InlineData(10000000)]
public void CalculateTotal_WithEdgeCaseAmounts_ReturnsCorrectResult(decimal amount)
{
    // Arrange
    var calculator = new PricingCalculator();

    // Act
    var result = calculator.CalculateTotal(amount);

    // Assert
    Assert.NotNull(result);
    Assert.True(result >= 0);
}
```

---

## Coverage Threshold Enforcement

### CI/CD Coverage Check

GitHub Actions automatically checks coverage:

```yaml
# .github/workflows/test.yml
- name: Check coverage threshold
  run: |
    $coverage = [double]$xml.coverage.'line-rate' * 100
    if ($coverage -lt 95) {
      Write-Host "❌ Coverage below 95%: $coverage%"
      exit 1
    }
```

### Local Coverage Check

```bash
# Script to verify coverage locally
$coverage = [double](Select-Xml -Path "CodeCoverage/coverage.cobertura.xml" `
  -XPath "/coverage/@line-rate").Node.Value * 100

if ($coverage -lt 95) {
  Write-Host "❌ Coverage is $coverage%, need 95%+"
  exit 1
} else {
  Write-Host "✅ Coverage is $coverage% - meets threshold"
}
```

### Pre-commit Hook

Add to `.git/hooks/pre-commit`:

```bash
#!/bin/bash
# Check coverage before commit

echo "Checking code coverage..."
dotnet test Rogue.API.Tests /p:CollectCoverage=true

# Parse and check
COVERAGE=$(grep -oP 'line-rate="\K[^"]*' CodeCoverage/coverage.cobertura.xml | head -1)
PERCENT=$(awk "BEGIN {printf \"%.0f\", $COVERAGE * 100}")

if [ $PERCENT -lt 95 ]; then
  echo "❌ Coverage $PERCENT% below 95% threshold"
  exit 1
fi

echo "✅ Coverage $PERCENT% meets threshold"
exit 0
```

---

## Excluding Code from Coverage

### Exclude Specific Methods

```csharp
using System.Diagnostics.CodeAnalysis;

public class ApplicationConfiguration
{
    [ExcludeFromCodeCoverage]
    public void OnModelCreating(ModelBuilder modelBuilder)
    {
        // EF Core configuration - auto-generated
        // Not worth testing
    }
}
```

### Exclude Generated Code

```csharp
[GeneratedCode("EF Migration", "1.0")]
public partial class InitialMigration : Migration
{
    // Auto-generated migrations
}
```

### Exclude Entire Files

Add to `Rogue.API.Tests.csproj`:

```xml
<PropertyGroup>
  <Exclude>[Rogue.API]Migrations\*</Exclude>
  <Exclude>[Rogue.API]*DbContext</Exclude>
  <Exclude>[Rogue.API]*Startup</Exclude>
</PropertyGroup>
```

---

## Best Practices

### What to Test (Improves Coverage)

✅ **DO test:**
- Business logic and calculations
- Data validation
- Error handling and exceptions
- Edge cases and boundaries
- Async/await behavior
- Database queries
- API endpoints

### What Not to Test (Can Exclude)

❌ **DON'T test:**
- Generated code (migrations, scaffolded code)
- Framework code (ASP.NET, EF Core)
- Property getters/setters with no logic
- Static initialization
- UI code rendering

### Coverage Anti-Patterns

❌ **Avoid:**
```csharp
// Bad: Testing nothing
[Fact]
public void Test1()
{
    var obj = new MyClass();
    // No assertions!
}

// Bad: Testing implementation details
[Fact]
public void Test_GetPrivateField_Returns123()
{
    // Tests internal state, not behavior
    var reflection = typeof(MyClass).GetField("_value");
}

// Bad: Unrealistic mocks
[Fact]
public void Test_WithMockedEverything()
{
    var mock1 = new Mock<IService1>();
    var mock2 = new Mock<IService2>();
    // Not testing real interactions
}
```

✅ **Better:**
```csharp
// Good: Test behavior with realistic scenarios
[Fact]
public void CalculatePrice_With20PercentDiscount_ReturnsCorrectAmount()
{
    // Arrange
    var order = new Order { Items = new[] { new Item(100) } };
    var calculator = new PricingService();

    // Act
    var result = calculator.CalculatePrice(order, discount: 0.20m);

    // Assert
    Assert.Equal(80, result);
}

// Good: Test integration with real dependencies
[Fact]
public async Task SaveOrder_WithValidData_SavesSuccessfully()
{
    // Arrange
    using var context = new TestDbContext();
    var repository = new OrderRepository(context);
    var order = CreateValidOrder();

    // Act
    await repository.SaveAsync(order);

    // Assert
    var saved = await context.Orders.FindAsync(order.Id);
    Assert.NotNull(saved);
}
```

---

## Troubleshooting Coverage

### Issue: Coverage File Not Generated

**Cause:** Coverlet not installed or disabled

**Solution:**
```bash
# Verify package installed
dotnet package search coverlet

# Check .csproj has package reference
grep -n "coverlet" Rogue.API.Tests/Rogue.API.Tests.csproj

# Re-add if missing:
dotnet add Rogue.API.Tests package coverlet.collector
```

### Issue: Coverage Below Threshold

**Cause:** Not enough tests

**Solution:**
```bash
# Find low-coverage areas
[xml]$coverage = Get-Content "CodeCoverage/coverage.cobertura.xml"
foreach ($class in $coverage.coverage.packages.package.classes.class) {
  $pct = [double]$class.'line-rate' * 100
  if ($pct -lt 90) {
    Write-Host "$($class.name): $pct%"
  }
}

# Add tests for those classes
```

### Issue: Coverage Not Uploading to Codecov

**Cause:** Secrets not configured

**Solution:**
```bash
# Verify GitHub secret exists
# Settings → Secrets → Check CODECOV_TOKEN

# Test locally
curl -X POST https://codecov.io/upload/v4 \
  -F file=@CodeCoverage/coverage.cobertura.xml \
  -F token=$CODECOV_TOKEN
```

---

## Coverage Trends

### Track Coverage Over Time

Codecov automatically tracks trends:

1. Visit https://codecov.io/gh/Global-Management/Solomanager-dev
2. Click **Coverage** chart
3. View coverage history

### Reporting

Share coverage in team:

```markdown
## Code Coverage Report

**Current:** 95.7% line coverage, 91.2% branch coverage
**Target:** 95%+ line, 90%+ branch
**Status:** ✅ Meets target

**Trend:** +0.5% from last week (trend: improving)

**Lowest Coverage Areas:**
1. EmailService: 78% (needs 5+ tests)
2. PaymentProcessor: 82% (needs 3+ tests)
3. ReportGenerator: 81% (needs 4+ tests)

**Next Priority:** Focus on EmailService tests
```

---

## CI/CD Integration

### GitHub Actions Coverage Report

The `.github/workflows/test.yml` automatically:

1. ✅ Collects coverage during unit tests
2. ✅ Uploads to Codecov
3. ✅ Checks 95%+ threshold
4. ✅ Posts results in PR comments
5. ✅ Creates coverage badge

### Example PR Comment

```
✅ Coverage Report

Line Coverage:     95.7% (+0.3%)
Branch Coverage:   91.2% (+0.1%)

Status: PASS (exceeds 95% threshold)
Details: https://codecov.io/[...]/commits/[SHA]
```

---

## Tools & Resources

### Local Tools

| Tool | Purpose | Command |
|------|---------|---------|
| **Coverlet** | Collect coverage | `dotnet test /p:CollectCoverage=true` |
| **ReportGenerator** | HTML reports | `reportgenerator -reports:*.xml -targetdir:report` |
| **VS Test Explorer** | Visual coverage | View → Test Explorer → Code Coverage |

### Online Tools

| Tool | Purpose | Link |
|------|---------|------|
| **Codecov** | Coverage dashboard | https://codecov.io |
| **OpenCoverage** | Coverage analysis | https://opencov.dev |

### Documentation

- [Coverlet Documentation](https://github.com/coverlet-coverage/coverlet)
- [xUnit Testing](https://xunit.net/)
- [Codecov Setup](https://docs.codecov.io/docs/quick-start)

---

## Summary Checklist

- [ ] Coverlet configured in Rogue.API.Tests.csproj
- [ ] Coverage target: 95%+ line coverage
- [ ] Running tests locally collects coverage
- [ ] GitHub Actions uploads coverage to Codecov
- [ ] Pre-commit hook checks coverage threshold
- [ ] Coverage badge in README
- [ ] Team understands what to test
- [ ] Low-coverage areas identified and prioritized

---

**Version:** 1.0
**Last Updated:** 2025-11-18
**Maintainer:** QA Lead
