# Secrets Redaction Report (Instance 4)

Purpose: Document every place where API keys, tokens, or credentials were removed and show the before/after code with redactions, plus how configuration now binds via environment variables.

Date: 2025-09-26
Owner: Instance-4

Notes
- All shown “before” blocks are redacted to remove sensitive values.
- Scope excludes build outputs (`bin/`, `obj/`).

1) Tests — Rogue.Integration.Tests/appsettings.Test.json

Before (redacted):
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=SoloManager_Dev;User Id=...;Password=REDACTED;MultipleActiveResultSets=True;TrustServerCertificate=True;"
  },
  "JWT": {
    "SecretKey": "REDACTED",
    "Issuer": "SoloManager",
    "Audience": "SoloManager-Users",
    "ExpiryMinutes": "60",
    "RequireHttps": "false"
  },
  "QuickBooks": {
    "ConsumerKey": "REDACTED",
    "ConsumerSecret": "REDACTED",
    "BaseUrl": "https://sandbox-quickbooks.api.intuit.com",
    "ApiVersion": "v3",
    "Environment": "Sandbox"
  },
  "SendGrid": {
    "ApiKey": "REDACTED"
  }
}
```

After:
```
{
  "ConnectionStrings": { "DefaultConnection": "" },
  "JWT": { "SecretKey": "", "Issuer": "SoloManager", "Audience": "SoloManager-Users", "ExpiryMinutes": "60", "RequireHttps": "false" },
  "QuickBooks": { "ConsumerKey": "", "ConsumerSecret": "", "BaseUrl": "https://sandbox-quickbooks.api.intuit.com", "ApiVersion": "v3", "Environment": "Sandbox" },
  "SendGrid": { "ApiKey": "" }
}
```
Env vars: `ConnectionStrings__DefaultConnection`, `JWT__SecretKey`, `QuickBooks__ConsumerKey`, `QuickBooks__ConsumerSecret`, `SendGrid__ApiKey`.
Evidence: E545, E546, E549, E550.

2) API — Rogue.API/appsettings.json

Before (redacted):
```
{
  "AppSettings": { "Secret": "" },
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=SoloManager_Dev;User Id=...;Password=REDACTED;MultipleActiveResultSets=True;TrustServerCertificate=True;"
  }
}
```

After:
```
{
  "AppSettings": { "Secret": "" },
  "ConnectionStrings": { "DefaultConnection": "" }
}
```
Env vars: `AppSettings__Secret`, `ConnectionStrings__DefaultConnection`.
Evidence: E551 (and E402 for earlier AppSettings.Secret blank).

3) API — Rogue.API/appsettings.Development.json

Before (redacted):
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=SoloManager_Dev;User Id=...;Password=REDACTED;MultipleActiveResultSets=True;"
  }
}
```

After:
```
{
  "ConnectionStrings": { "DefaultConnection": "" }
}
```
Env vars: `ConnectionStrings__DefaultConnection`.
Evidence: E552.

4) Web — Rogue.Web/appsettings.json

Before (redacted):
```
{
  "GoogleAPI": { "ApiKey": "REDACTED" }
}
```

After:
```
{
  "GoogleAPI": { "ApiKey": "" }
}
```
Env var: `GoogleAPI__ApiKey`.
Evidence: E553.

5) MCP — solomanager.mcp.json

Before (redacted):
```
{
  "servers": {
    "MSSQL MCP": {
      "env": {
        "CONNECTION_STRING": "Server=...;Database=SoloManager_Dev;User Id=...;Password=REDACTED;..."
      }
    }
  }
}
```

After:
```
{
  "servers": {
    "MSSQL MCP": {
      "env": { "CONNECTION_STRING": "" }
    }
  }
}
```
Env var: set externally for the MCP tool when used locally.
Evidence: E556.

6) API — Rogue.API/Program.cs (Hangfire storage)

Before (redacted):
```
// Debug-only branch
builder.Services.AddHangfire(configuration => configuration
  .UseSqlServerStorage("Server=...;User Id=...;Password=REDACTED;...", new SqlServerStorageOptions { SchemaName = "Scheduler" }));

// Else branch
builder.Services.AddHangfire(configuration => configuration
  .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions { SchemaName = "Scheduler" }));
```

After (config-only binding):
```
var hangfireConnection = builder.Configuration.GetConnectionString("Hangfire");
if (string.IsNullOrWhiteSpace(hangfireConnection))
{
    hangfireConnection = builder.Configuration.GetConnectionString("DefaultConnection");
}
builder.Services.AddHangfire(configuration => configuration
  .UseSqlServerStorage(hangfireConnection, new SqlServerStorageOptions { SchemaName = "Scheduler" }));
```
Env vars: `ConnectionStrings__Hangfire` (optional), `ConnectionStrings__DefaultConnection`.
Evidence: E557.

7) NuGet — nuget.config (Telerik feed)

Before (redacted):
```
<configuration>
  <packageSources>
    <add key="telerik" value="https://nuget.telerik.com/v3/index.json" />
  </packageSources>
  <packageSourceCredentials>
    <telerik>
      <add key="Username" value="REDACTED" />
      <add key="ClearTextPassword" value="REDACTED" />
    </telerik>
  </packageSourceCredentials>
</configuration>
```

After:
```
<configuration>
  <packageSources>
    <add key="telerik" value="https://nuget.telerik.com/v3/index.json" />
  </packageSources>
</configuration>
```
CI injects credentials via secrets (see below). Evidence: E520.

Binding and CI Mapping (How it’s set up)

Local (PowerShell):
```
$env:AppSettings__Secret = 'your-strong-secret'
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=SoloManager_Dev;Trusted_Connection=True;TrustServerCertificate=True;'
$env:ConnectionStrings__Hangfire = $env:ConnectionStrings__DefaultConnection
$env:JWT__SecretKey = 'your-strong-secret'
$env:QuickBooks__ConsumerKey = '...'
$env:QuickBooks__ConsumerSecret = '...'
$env:SendGrid__ApiKey = '...'
$env:GoogleAPI__ApiKey = '...'
```

GitHub Actions (excerpt):
```
env:
  ConnectionStrings__DefaultConnection: ${{ secrets.DEFAULT_CONNECTION }}
  ConnectionStrings__Hangfire:        ${{ secrets.HANGFIRE_CONNECTION }}
  AppSettings__Secret:                ${{ secrets.APPSETTINGS_SECRET }}
  JWT__SecretKey:                     ${{ secrets.JWT_SECRET }}
  QuickBooks__ConsumerKey:            ${{ secrets.QB_CONSUMER_KEY }}
  QuickBooks__ConsumerSecret:         ${{ secrets.QB_CONSUMER_SECRET }}
  SendGrid__ApiKey:                   ${{ secrets.SENDGRID_API_KEY }}
  GoogleAPI__ApiKey:                  ${{ secrets.GOOGLE_API_KEY }}
  TELERIK_USERNAME:                   ${{ secrets.TELERIK_USERNAME }}
  TELERIK_PASSWORD:                   ${{ secrets.TELERIK_PASSWORD }}
```

