# Run SoloManager Test Suite

Run unit tests, integration tests, and report coverage.

## Task

1. Build solution if not already built
2. Run all test projects
3. Generate code coverage report
4. Report test results (passed/failed/skipped)
5. Show failing test details with stack traces
6. Display code coverage percentage

## Commands to Run

```bash
cd "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master"

# Build if needed
dotnet build Rogue.sln --configuration Release

# Run tests with coverage
dotnet test Rogue.sln --configuration Release --no-build --verbosity normal --collect:"XPlat Code Coverage"

# Display coverage report (if available)
# Note: Requires coverlet.collector package
```

## Success Criteria

- All tests pass
- Code coverage ≥95% (target)
- No skipped tests (investigate if any)
- Test execution time <5 minutes

## On Failure

If tests fail:
1. List all failing tests with names
2. Show stack traces for each failure
3. Identify patterns (all in same class? same feature?)
4. Suggest fixes based on error messages
5. Ask if user wants to run only failed tests for debugging

## Test Categories

- **Unit Tests**: Fast, isolated, no external dependencies
- **Integration Tests**: Database, API, external services
- **E2E Tests**: Full user workflows (if available)

## Related Commands

- `/build` - Build solution before running tests
- `/test-coverage` - Generate detailed coverage report
- `/test-watch` - Run tests in watch mode for TDD
