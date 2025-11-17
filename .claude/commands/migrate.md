# Create and Apply EF Core Migration

Create a new Entity Framework Core migration and optionally apply it to the database.

## Task

1. Ask user for migration name (e.g., "AddEmailVerifiedColumn")
2. Generate migration files in Rogue.API/Migrations/
3. Show what changes will be applied (Up and Down methods)
4. Ask user to confirm before applying to database
5. Apply migration if confirmed
6. Verify migration was applied successfully

## Commands to Run

```bash
cd "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\Rogue.API"

# Create migration
dotnet ef migrations add {MigrationName} --context RogueDbContext

# Review migration (show Up and Down methods)
# File: Migrations/{Timestamp}_{MigrationName}.cs

# Apply migration (after user confirmation)
dotnet ef database update --context RogueDbContext --connection "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;TrustServerCertificate=true"
```

## Safety Checks

Before applying migration:
1. ✅ Verify migration file was created
2. ✅ Review Up() and Down() methods for destructive operations
3. ✅ Check for data loss warnings (DROP COLUMN, DROP TABLE)
4. ✅ Confirm target database is correct (Dev vs Prod)
5. ⚠️ **NEVER apply to production without explicit user confirmation**

## Naming Conventions

Use descriptive migration names:
- ✅ Good: `AddEmailVerifiedColumnToUsers`
- ✅ Good: `CreateProjectDocumentsTable`
- ✅ Good: `AddIndexToJobTicketsStatus`
- ❌ Bad: `Update1`
- ❌ Bad: `FixBug`
- ❌ Bad: `Changes`

## On Failure

If migration fails:
1. Show specific error message
2. Check for common issues:
   - Conflicting column names
   - Invalid data type conversions
   - Missing foreign key references
   - Duplicate migration names
3. Suggest fixes
4. Offer to rollback if database was partially modified

## Related Commands

- `/migrate-list` - List all migrations
- `/migrate-rollback` - Rollback last migration
- `/migrate-script` - Generate SQL script without applying
