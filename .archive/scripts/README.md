# Operational Scripts

**Purpose:** Development, verification, and database maintenance scripts for SoloManager

---

## Directory Structure

- **database/** - Database schema and maintenance scripts
- **verification/** - Configuration verification and health check scripts
- **Root scripts/** - Environment setup and general-purpose scripts

---

## Database Scripts (`database/`)

### Schema & Verification
- `database-schema-verification.sql` - Verify database schema integrity and correctness
- `get_sp_definitions.sql` - Extract stored procedure definitions for analysis

### Optimization
- `database-index-optimization.sql` - Database indexing and performance optimization queries

---

## Verification Scripts (`verification/`)

### Bill.com Integration
- `check_billcom_config.sql` - Verify Bill.com API configuration settings
- `check_billcom_settings.sql` - Check Bill.com integration settings in database

---

## Environment Setup Scripts (Root)

### .NET 6 Migration
- `setup-net6-environment.ps1` - PowerShell script to set up .NET 6 development environment

---

## Usage Guidelines

### Database Scripts
```bash
# Execute verification script
sqlcmd -S server -U user -P password -d SoloManager_Dev -i scripts/database/database-schema-verification.sql

# Extract stored procedures
sqlcmd -S server -U user -P password -d SoloManager_Dev -i scripts/database/get_sp_definitions.sql -o output.txt
```

### Verification Scripts
```bash
# Check Bill.com configuration
sqlcmd -S server -U user -P password -d SoloManager_Dev -i scripts/verification/check_billcom_config.sql
```

### Environment Setup
```powershell
# Run .NET 6 setup
.\scripts\setup-net6-environment.ps1
```

---

## Adding New Scripts

1. **Determine category:**
   - Database operations → `database/`
   - Configuration verification → `verification/`
   - Environment setup → Root level

2. **Naming conventions:**
   - Use lowercase with hyphens: `script-name.sql`
   - Descriptive names indicating purpose
   - Include file extension (.sql, .ps1, .sh, etc.)

3. **Documentation:**
   - Add script description to this README
   - Include usage examples
   - Document required parameters

---

## Script Maintenance

### When to Archive
Scripts should be archived to `.archive/scripts/YYYY-MM-DD/` when:
- Replaced by newer versions
- No longer applicable (e.g., migration scripts after completion)
- Deprecated due to architectural changes

### Version Control
- Keep operational scripts in version control
- Document changes in commit messages
- Tag major script updates with version numbers

---

**Last Updated:** 2025-11-16
**Maintainer:** DevOps Team
