# Build SoloManager Solution

Build the entire SoloManager solution (all 3 projects: API, Web, Common).

## Task

1. Navigate to solution directory
2. Clean previous build artifacts
3. Restore NuGet packages
4. Build all projects in Release configuration
5. Report any build errors or warnings
6. Show build summary (success/failure, duration, warnings count)

## Commands to Run

```bash
cd "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master"
dotnet clean Rogue.sln
dotnet restore Rogue.sln
dotnet build Rogue.sln --configuration Release --no-restore
```

## Success Criteria

- All 3 projects compile successfully
- Zero build errors
- Report warning count (acceptable: <10)
- Build time <2 minutes

## On Failure

If build fails:
1. Show specific error messages with file:line references
2. Categorize errors (syntax, type, reference, etc.)
3. Suggest fixes for common errors
4. Ask if user wants to fix automatically or manually

## Related Commands

- `/test` - Run test suite after successful build
- `/clean` - Clean build artifacts only
