# Tests, CI/CD, and Licensing Report (Instance 4)

Owner: Instance-4 | Branch: feature/inst4-tests-ci | Target: .NET 6 (net6.0)

## Tests Retarget Plan (net6.0)
- Enumerated test projects (all currently net9.0):
  - Tests/Rogue.Web.Tests/Rogue.Web.Tests.csproj
  - Tests/Rogue.API.Tests/Rogue.API.Tests.csproj
  - Tests/Rogue.Migration.Tests/Rogue.Migration.Tests.csproj
  - Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj
  - Tests/Rogue.Performance.Tests/Rogue.Performance.Tests.csproj
  - Tests/Rogue.Common.Tests/Rogue.Common.Tests.csproj

- Required framework change (all above):
  - Replace: <TargetFramework>net9.0</TargetFramework>
  - With:    <TargetFramework>net6.0</TargetFramework>

- Test SDK and runner alignment (net6-compatible):
  - Microsoft.NET.Test.Sdk: set to 17.9.0 (within 17.7–17.9 guidance).
  - xUnit packages in repo are already net6-compatible:
    - xunit: 2.9.2 (OK for net6)
    - xunit.runner.visualstudio: 2.8.2 (OK for net6)
    - coverlet.collector: 6.0.2 (OK for net6)
  - Action: Only pin Microsoft.NET.Test.Sdk to 17.9.0 across all test projects.

- Microsoft.Extensions.* in tests (downgrade to 6.0.x):
  - Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj currently references 8.0.0 for:
    - Microsoft.Extensions.Configuration
    - Microsoft.Extensions.Configuration.EnvironmentVariables
    - Microsoft.Extensions.Configuration.Json
    - Microsoft.Extensions.DependencyInjection
    - Microsoft.Extensions.Http
    - Microsoft.Extensions.Logging
    - Microsoft.Extensions.Logging.Console
  - Action: change each above to 6.0.0 to match net6.

### Exact edits per project
For each of the following files, make the two edits shown (framework + Test SDK). The Integration Tests project has additional edits listed.

1) Tests/Rogue.Web.Tests/Rogue.Web.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"

2) Tests/Rogue.API.Tests/Rogue.API.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"

3) Tests/Rogue.Migration.Tests/Rogue.Migration.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"

4) Tests/Rogue.Integration.Tests/Rogue.Integration.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"
   - Microsoft.Extensions.* packages: 8.0.0 → 6.0.0 for each listed above

5) Tests/Rogue.Performance.Tests/Rogue.Performance.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"

6) Tests/Rogue.Common.Tests/Rogue.Common.Tests.csproj
   - <TargetFramework>net9.0</TargetFramework> → <TargetFramework>net6.0</TargetFramework>
   - <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" /> → Version="17.9.0"

Notes:
- No NUnit/MSTest projects detected; all tests are xUnit. No runner changes required.
- If a business requirement mandates net9.0 isolation for a subset, keep those targeted and run with an additional `setup-dotnet` (9.x). Otherwise retarget all to net6.0 for migration.

## CI/CD (GitHub Actions, Windows, .NET 6)
- Workflows present under `.github/workflows/`:
  - `dotnet6-windows-ci.yml` (auto-enables build/tests when `net6_ready`)
  - `db-readonly-checks.yml` (manual run; uploads DB validation artifact)
  - `validator-checks.yml` (advisory validator script)

- `dotnet6-windows-ci.yml` highlights:
  - Installs SDK `6.0.x` via `actions/setup-dotnet@v4`.
  - Maps env: `AppSettings__Secret`, `ConnectionStrings__DefaultConnection`, `TELERIK_USERNAME`, `TELERIK_PASSWORD`.
  - Configures Telerik feed at restore time using CI secrets (no plaintext in repo).
  - Detects solution path recursively and builds/tests projects under the solution's `Tests` folder.
  - Gating: runs build/tests only when all csproj target `net6.0` and no `netcoreapp3.1`/`net9.0` remain.

Notes:
- If any project must remain on non-6.0 TFMs, add additional `setup-dotnet` steps for those SDKs and adjust gating accordingly.

## NuGet & Licensing (Telerik/private feeds)
- Current `nuget.config` contains plaintext Telerik credentials (username/password). This must be removed from the repo and rotated.
- Recommended approach:
  1) Sanitize repo `nuget.config` to only include the Telerik source URL without credentials (no <packageSourceCredentials> block).
  2) In CI, inject credentials via secrets and `dotnet nuget add source` (as shown above). This writes ephemeral credentials on the runner only.
  3) Store credentials in GitHub Secrets: `TELERIK_USERNAME`, `TELERIK_PASSWORD` (or a Telerik access token as password). Rotate existing creds immediately.
  4) Do not commit any vendor license keys to the repo. If a license file is required at runtime, inject at CI time from a secret (e.g., `VENDOR_LICENSE_B64`) and write to the expected path, then delete in post-step.

## Windows Prerequisites (wkhtmltopdf)
- Rotativa.AspNetCore is used by Rogue.Web and configured via `RotativaConfiguration.Setup(env.WebRootPath, "Rotativa")`. The repo includes `Rogue.Web/wwwroot/Rotativa/wkhtmltopdf.exe`.
- API also includes a PugPdf driver that looks for `wkhtmltopdf` under an application-relative `wkhtmltopdf/windows/x64/wkhtmltopdf.exe` path.
- Deployment checklist:
  - Verify `Rogue.Web/wwwroot/Rotativa/wkhtmltopdf.exe` is deployed and executable on Windows servers.
  - If API uses PugPdf in production, ensure its expected directory structure and binaries are present or install wkhtmltopdf on the server PATH.
  - Add a smoke check to CI/CD deployment scripts to run `& "$(WebRoot)/Rotativa/wkhtmltopdf.exe" --version` on Windows targets.

## Risks & Acceptance Criteria
Risks
- Test projects on net9.0 will not run on environments pinned to .NET 6 SDK; restore/build will fail without an additional 9.x SDK install.
- Plaintext Telerik credentials in `nuget.config` pose security risk and may get revoked.
- Missing wkhtmltopdf at runtime will break PDF generation in both Web and API paths.

Acceptance Criteria
- All test projects retargeted to net6.0 and build with Microsoft.NET.Test.Sdk=17.9.0.
- Rogue.Integration.Tests uses Microsoft.Extensions.* 6.0.x packages.
- GitHub Actions workflow exists for Windows with `actions/setup-dotnet@v4` installing `6.0.x`, mapping `AppSettings__Secret` from secrets, and restoring Telerik packages via secrets.
- `nuget.config` in repo contains no plaintext credentials.
- Servers have wkhtmltopdf available where Rotativa/PugPdf expect it; deployment verifies binary presence.
Validator Errata (2025-09-26 03:00 UTC)
- Tests target net9.0 across projects; migration target is net6.0. Action: retarget tests to net6.0 and align package versions. [E004]
- No GitHub Actions workflows exist in repo. Action: add windows-latest workflow with actions/setup-dotnet 6.x and secrets mapping. [E022]
- nuget.config contains plaintext Telerik credentials. Severity: Critical. Action: remove from repo; use CI secrets. [E020]
- Telerik license file present in repo. Action: move to CI injection pattern. [E021]

## Implementer Notes (append-only)
- Format per entry:
  - Date:
  - Instance:
  - PR:
  - EvidenceIds:
  - Summary of changes:
  - Checklist updated:
  
  
  - Date: 2025-09-26
    Instance: 4 (Tests/CI-CD/Licensing/NuGet)
    PR: feature/inst4-tests-ci (local update)
    EvidenceIds: E500, E501, E502, E520, E521, E530, E531, E540
    Summary of changes:
      - Retargeted all six test csproj to net6.0; pinned Microsoft.NET.Test.Sdk=17.9.0.
      - Downgraded Microsoft.Extensions.* in Rogue.Integration.Tests to 6.0.0.
      - Sanitized `nuget.config` (removed plaintext Telerik credentials).
      - Hardened `dotnet6-windows-ci.yml` to locate nested solution/tests; kept `net6_ready` gating; mapped secrets.
      - Confirmed `wkhtmltopdf.exe` present under Web Rotativa folder; documented deployment check.
      - Defined CI-time license injection pattern via secrets (avoid committing license files/keys).
    Checklist updated: Master Checklist Instance 4 marked complete.
