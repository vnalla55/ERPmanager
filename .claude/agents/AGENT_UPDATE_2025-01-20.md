# Agent Update - January 20, 2025

## New Agent Added: regression-testing-specialist

**File:** `.claude/agents/regression-testing-specialist.md`
**Size:** 1,881 lines (comprehensive documentation)
**Category:** Quality Agent
**Agent Type:** Quality (Red - testing, review, automation)

### Agent Overview

The **regression-testing-specialist** provides comprehensive automated regression testing and CI/CD integration expertise for SoloManager's .NET 6 construction management system.

### Capabilities

1. **Regression Test Suite Organization**
   - Critical path test suite (must-pass before deployment)
   - Core functionality regression suite (job tickets, invoices, POs)
   - Integration test suite (QuickBooks, Bill.com, external APIs)
   - Performance regression suite (load testing, baseline tracking)
   - Smoke test suite (health endpoints, basic functionality)
   - Full regression suite (nightly comprehensive testing)

2. **CI/CD Pipeline Configuration**
   - GitHub Actions workflows (.github/workflows/)
   - Azure DevOps pipelines (azure-pipelines.yml)
   - Parallel test execution strategies
   - Test result reporting and trending
   - Code coverage tracking (95%+ target)

3. **Test Automation Strategy**
   - Unit tests: Every build (<5 minutes)
   - Integration tests: Every PR (<15 minutes)
   - Full regression: Nightly (<2 hours)
   - Performance tests: Weekly
   - Manual exploratory: Pre-release

4. **Test Categorization & Filtering**
   - xUnit trait-based categorization
   - Selective test execution by category
   - Parallel test isolation
   - Test data management (in-memory, Docker SQL Server)

### Activation Keywords

The agent auto-invokes when user mentions:
- "regression test", "regression suite", "run all tests"
- "CI/CD pipeline", "GitHub Actions", "Azure DevOps"
- "automated testing", "test automation", "continuous testing"
- "test categorization", "test filtering", "test traits"
- "nightly tests", "smoke tests", "integration tests"
- "test coverage", "code coverage", "coverage report"
- "test results", "test reporting", "test trending"
- "flaky tests", "test failures", "test retry"
- "parallel tests", "test isolation", "test database"

### When to Use

- Setting up or optimizing CI/CD pipelines
- Organizing regression test suites
- Troubleshooting flaky tests or slow test execution
- Implementing test categorization strategies
- Configuring code coverage reporting
- Setting up nightly regression builds
- Debugging test failures in CI/CD (works locally but fails in pipeline)

### Key Features

**Comprehensive Test Suite Examples:**
- Critical path tests (authentication, CRUD, financial calculations)
- Core functionality tests (job ticket workflows, invoice generation)
- Integration tests (QuickBooks, Bill.com with retry logic)
- Performance tests (query speed, N+1 detection, load testing)
- Smoke tests (health endpoints, deployment verification)

**CI/CD Configuration:**
- Complete GitHub Actions workflow (multi-stage: Build → Test → Security → Smoke)
- Complete Azure DevOps pipeline (Build → Test → Quality Gate)
- Parallel execution strategies (unit + integration tests run simultaneously)
- Test result publishing (TRX format, trending, coverage)

**Test Automation Best Practices:**
- Fast feedback loop (<5 minutes for unit tests)
- Fail-fast strategy (stop on first critical failure)
- Test retry logic (integration tests only, not unit tests)
- Consistent test environments (Docker, in-memory DB)
- Test result trending (track flaky tests, execution time)

**Troubleshooting Guide:**
- Flaky tests in CI/CD (race conditions, network timeouts, shared state)
- Tests fail in CI but work locally (cross-platform paths, time zones, connection strings)
- Slow test execution (parallel execution, N+1 queries, test categorization)
- Test database connection issues (Docker SQL Server, retry logic)
- Code coverage not reporting (coverlet.collector, Cobertura format)

### SoloManager-Specific Examples

**Example 1: Job Ticket Workflow Regression Test**
```csharp
[Trait("Category", "CoreFunctionality")]
[Trait("Priority", "P1")]
public class JobTicketWorkflowRegressionTests
{
    [Theory]
    [InlineData("Draft", "Pending", true)]
    [InlineData("Pending", "Approved", true)]
    [InlineData("Approved", "Closed", true)]
    [InlineData("Draft", "Approved", false)] // Invalid transition
    public async Task JobTicketStatusTransition_ValidatesStateRules(...)
}
```

**Example 2: QuickBooks Integration with Retry**
```csharp
[RetryFact(MaxRetries = 1)]
[Trait("Category", "Integration")]
public async Task SyncCustomer_ToQuickBooks_CreateQBCustomer()
{
    // Integration test with automatic retry on failure
}
```

**Example 3: Performance Regression Test**
```csharp
[Trait("Category", "Performance")]
public async Task GetJobTickets_WithPaging_NoN1Queries()
{
    // Performance: <500ms
    // N+1 Detection: Should be 1-2 queries
}
```

### Integration with Existing CI/CD

The agent provides guidance for both existing pipelines:

**GitHub Actions (`.github/workflows/ci-complete.yml`):**
- Already configured with 5-stage pipeline
- Uses xUnit trait filtering for test categorization
- Publishes test results with dorny/test-reporter
- Codecov integration for coverage tracking

**Azure DevOps (`azure-pipelines-ci.yml`):**
- Multi-stage pipeline (Build → Test → QualityGate)
- Self-hosted Windows agent support
- VSTest result publishing
- Cobertura coverage reports

### Current Agent Count

**Total SoloManager Agents:** 14 specialized agents

1. efcore-migration-specialist (Strategic)
2. dotnet-async-specialist (Implementation)
3. sql-server-optimizer (Quality)
4. construction-domain-expert (Coordination)
5. api-resilience-specialist (Implementation)
6. telerik-ui-specialist (Implementation)
7. employee-management-specialist (Implementation)
8. vehicle-fleet-specialist (Implementation)
9. billcom-integration-specialist (Implementation)
10. financial-reporting-specialist (Implementation)
11. document-management-specialist (Implementation)
12. subcontractor-management-specialist (Implementation)
13. authentication-testing-specialist (Quality)
14. **regression-testing-specialist** (Quality) ← NEW

### Files to Update

To complete the agent integration, update these files:

1. **`.claude/agents/README.md`** - Add regression-testing-specialist to:
   - Agent Overview table
   - Installation section (file list)
   - Verification section (agent count)
   - Agent Capabilities section (new specialist description)

2. **No code changes required** - Agent is documentation/guidance only, uses existing:
   - `Rogue.API.Tests/` project (xUnit tests)
   - `.github/workflows/ci-complete.yml` (GitHub Actions)
   - `azure-pipelines-ci.yml` (Azure DevOps)

### Next Steps

1. **Verify agent loaded:**
   ```
   /agents
   ```
   Should list 14 project-specific agents including regression-testing-specialist

2. **Test agent invocation:**
   ```
   Use regression-testing-specialist to review our CI/CD pipeline configuration.
   ```

3. **Apply recommendations:**
   - Organize tests into categories (Unit, Integration, Performance, Smoke)
   - Add xUnit traits to existing tests
   - Configure parallel test execution
   - Set up nightly regression builds

---

**Created:** 2025-01-20
**Agent File:** regression-testing-specialist.md (1,881 lines)
**Status:** ✅ Ready for use
**Integration:** Automatic (Claude Code discovers agents from `.claude/agents/`)
