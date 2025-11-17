# PR 2: EF Core 6 Upgrade and Data Access Refactors (Instance-2)

Owner: Instance-2 | Branch: feature/migrate-net6

Scope
- EF Core 6 across Common/API; add explicit `Microsoft.EntityFrameworkCore.SqlServer` to API.
- Replace EF6-era APIs with EF Core 6 equivalents; parameterize ad-hoc SQL.
- Introduce keyless DTOs (`HasNoKey`) for SP-read projections.
- DB scripts: wrapper for `dbo.SP_Datatable_PurchaseOrder` (CREATE OR ALTER) and expanded validations.

Changes
- Packages/Build
  - Rogue.Common: `Microsoft.EntityFrameworkCore` 6.*, `Microsoft.EntityFrameworkCore.SqlServer` 6.* (E309)
  - Rogue.API: `Microsoft.EntityFrameworkCore` 6.*, `Microsoft.EntityFrameworkCore.SqlServer` 6.* (E310)
  - Builds: `dotnet build` succeeds (E307, E308, E315)
- Data Access
  - Representative Snickler→EF6 conversions: AFENumberRepo and PurchaseOrderRepo use `FromSqlRaw` + keyless DTOs (E301, E302, E305, E303)
  - Non-query ad-hoc SQL uses interpolated variant: `ExecuteSqlInterpolated` in `SchedulingHelper.cs` (E314)
- DB Scripts
  - scripts/01_schema_conversion.sql: `CREATE OR ALTER PROCEDURE dbo.SP_Datatable_PurchaseOrder` delegates to `dbo.SP_Datatable_POList` (E311)
  - scripts/03_validation_queries.sql: added SP count vs expected (62), Hangfire `[Scheduler].[Schema]` rowcount, disabled/untrusted constraints, limited wrapper `EXEC` sample (E306, E312)

Validation
- Build
  - `dotnet build` on Rogue.Common and Rogue.API (see Artifacts E307, E308, E315)
- Database (run on DB host)
  - sqlcmd -S <server> -d <database> -E -i C:\Users\Stephen Baltazar\scripts\03_validation_queries.sql -o C:\Users\Stephen Baltazar\Solomanager-dev\Migration Documentation\Artifacts\validation_E316.txt
  - Expected: `present_count=62`, `expected_count=62`, `Status=OK`; wrapper proc present; Hangfire schema rowcount >= 1

Acceptance
- Build succeeds; EF compile-time changes resolved
- Representative SP projections mapped with keyless DTOs
- DB validations report expected=62, missing=0

Notes
- Further Snickler conversions planned; see `Instance2_SP_List.txt` and Report for pending DTOs
- Out of scope: Serilog swap, secrets hardening, test secret cleanup
