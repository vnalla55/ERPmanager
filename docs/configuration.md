# Configuration & Secrets (Instance 4)

Purpose: document how the solution binds configuration and secrets for local development, CI, and tests after the .NET 6 migration.

Key points
- No secrets in repo. Test config files contain placeholders only.
- Bind via environment variables or User Secrets for local runs; GitHub Secrets in CI.

Required environment variables
- `ConnectionStrings__DefaultConnection` — SQL Server connection string (used by API, Hangfire, and integration tests).
- `ConnectionStrings__Hangfire` — Optional. If set, Hangfire can bind to its own storage connection (code may continue to use `DefaultConnection` until updated).
- `AppSettings__Secret` — JWT signing secret used by the API.
- `JWT__SecretKey` — JWT secret key used by tests that read `JWT:SecretKey`.
- `QuickBooks__ConsumerKey` and `QuickBooks__ConsumerSecret` — QuickBooks sandbox credentials for integration paths.
- `SendGrid__ApiKey` — SendGrid API key for email paths (optional in CI; keep disabled unless needed).
- `TELERIK_USERNAME` and `TELERIK_PASSWORD` — Telerik NuGet feed credentials (CI only).
 - `GoogleAPI__ApiKey` — Optional. Web app Google API key (e.g., Maps).

Local development (Windows PowerShell)
```powershell
# API JWT secret
$env:AppSettings__Secret = 'your-strong-secret'
# Tests JWT secret (if needed by integration tests)
$env:JWT__SecretKey = 'your-strong-secret'
# DB connection
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=SoloManager_Dev;Trusted_Connection=True;TrustServerCertificate=True;'
# Optional Hangfire-specific storage connection
$env:ConnectionStrings__Hangfire = $env:ConnectionStrings__DefaultConnection
# Optional external services
$env:QuickBooks__ConsumerKey = '...'
$env:QuickBooks__ConsumerSecret = '...'
$env:SendGrid__ApiKey = '...'
```

Local development (User Secrets)
- API project: set `AppSettings__Secret` and `ConnectionStrings__DefaultConnection` via `dotnet user-secrets` in the API project directory.
- Tests: set environment variables in your shell or CI; test projects typically do not use User Secrets.

GitHub Actions (Windows)
- Repository secrets expected:
  - `DEFAULT_CONNECTION`, `APPSETTINGS_SECRET`, `JWT_SECRET`
  - `QB_CONSUMER_KEY`, `QB_CONSUMER_SECRET` (optional)
  - `SENDGRID_API_KEY` (optional)
  - `HANGFIRE_CONNECTION` (optional)
  - `GOOGLE_API_KEY` (optional)
  - `TELERIK_USERNAME`, `TELERIK_PASSWORD` (optional; for private Telerik feed)
- Workflow maps these into the environment for restore/build/test.

Notes
- Tests default to blank placeholders in `Tests/Rogue.Integration.Tests/appsettings.Test.json`. Provide environment variables to enable integration scenarios.
- Do not commit real connection strings, API keys, or secrets to the repo.
