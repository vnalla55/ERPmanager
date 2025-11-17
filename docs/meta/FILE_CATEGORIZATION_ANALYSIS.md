# Documentation File Categorization Analysis

**Date:** November 16, 2025
**Purpose:** Categorize reference files by status (active vs historical) and assign proper subdirectories
**Author:** Claude Code (Deployment Engineer)

---

## Executive Summary

Your `docs/` folder contains **6 reference files** that require proper categorization and organization. Currently all sit at root level; they need to be moved to appropriate subdirectories based on content type and lifecycle status.

**Status:**
- 3 files → **Keep Active** (current operations/development)
- 2 files → **Archive** (completed work, reference only)
- 1 file → **Index/Meta** (navigation hub)

---

## File-by-File Categorization

### 1. **API_QUICK_REFERENCE.md**

**Current Location:** `docs/API_QUICK_REFERENCE.md`
**Status:** ✅ ACTIVE - KEEP
**Classification:** Developer Reference Guide
**Size:** 6.6 KB | 276 lines
**Updated:** November 13, 2025

**Content Analysis:**
- Quick reference for API developers
- Authentication details (JWT HS256, 60-min tokens)
- Endpoint categories by domain (Financial, Project, Asset, Vendor, HR, Config)
- Common patterns and response formats
- Security concerns (4 critical, 6 high issues)
- Performance concerns and best practices
- Common errors and troubleshooting

**Purpose:**
Cheat sheet for developers integrating with or debugging the SoloManager API. Frequently referenced during active development.

**Recommended Action:**
```
MOVE TO: docs/reference/API_QUICK_REFERENCE.md
REASON: Quick reference guides belong in docs/reference/ for easy discovery
STRUCTURE: Create if needed:
  docs/reference/
  ├── API_QUICK_REFERENCE.md
  ├── DATABASE_QUICK_REFERENCE.md  (future)
  └── DEPLOYMENT_QUICK_REFERENCE.md (future)
```

**Lifecycle:** Never archive. Keep updated with API changes.

---

### 2. **configuration.md**

**Current Location:** `docs/configuration.md`
**Status:** ✅ ACTIVE - KEEP
**Classification:** Configuration & Deployment Guide
**Size:** 1.3 KB | 52 lines
**Updated:** September 26, 2025

**Content Analysis:**
- Environment-specific configuration (.NET 6 migration)
- Required environment variables for local development:
  - `ConnectionStrings__DefaultConnection`
  - `ConnectionStrings__Hangfire`
  - `AppSettings__Secret` (JWT signing secret)
  - `JWT__SecretKey`
  - `QuickBooks__ConsumerKey` and `__ConsumerSecret`
  - `SendGrid__ApiKey`
  - `TELERIK_USERNAME` and `__PASSWORD`
  - `GoogleAPI__ApiKey`
- Local development setup (PowerShell)
- GitHub Actions CI/CD environment mapping
- Test configuration details

**Purpose:**
Operational reference for setting up development and CI/CD environments. This is a **living document** that developers and DevOps reference regularly.

**Recommended Action:**
```
MOVE TO: docs/config/ENVIRONMENT_SETUP.md
REASON: Configuration guides belong in docs/config/ subdirectory
RENAME TO: ENVIRONMENT_SETUP.md (more descriptive)
STRUCTURE: Create subdirectory:
  docs/config/
  ├── ENVIRONMENT_SETUP.md (was: configuration.md)
  ├── APPSETTINGS.md (future: detailed config schema)
  └── SECRETS_MANAGEMENT.md (cross-reference to secret-removals.md)
```

**Lifecycle:**
- Keep active and update with any new environment variables
- Update when framework/dependencies change
- Reference from CI/CD workflows documentation

---

### 3. **windows-notes.md**

**Current Location:** `docs/windows-notes.md`
**Status:** ✅ ACTIVE - KEEP
**Classification:** Operational/Deployment Notes
**Size:** 0.5 KB | 17 lines
**Updated:** September 26, 2025

**Content Analysis:**
- Windows-only requirements
- System.Drawing.Common pinned to 6.0.x (GDI+ dependency, Windows-only)
- PDF generation: Rotativa/wkhtmltopdf binary requirement
- Serilog file logging: requires write permissions to `Logs/` directory
- Operational checklist:
  - Validate .NET 6 runtime
  - Verify wkhtmltopdf presence
  - Confirm `Logs/` directory writeable
  - Migration path to non-Windows (replace System.Drawing, adopt alternatives)

**Purpose:**
Platform-specific operational guidance. Critical for Windows deployments and server setup.

**Recommended Action:**
```
MOVE TO: docs/deployment/WINDOWS_PLATFORM_NOTES.md
REASON: Platform-specific deployment guides belong in docs/deployment/
RENAME TO: WINDOWS_PLATFORM_NOTES.md (more descriptive)
STRUCTURE: Create subdirectory:
  docs/deployment/
  ├── WINDOWS_PLATFORM_NOTES.md (was: windows-notes.md)
  ├── DOCKER_DEPLOYMENT.md (future: if containerizing)
  ├── IIS_HOSTING.md (future: if using IIS)
  └── OPERATIONAL_CHECKLIST.md (consolidate checklists)
```

**Lifecycle:**
- Keep active and update with deployment changes
- Reference from infrastructure documentation
- Update if moving to cross-platform deployment

---

### 4. **secret-removals.md**

**Current Location:** `docs/secret-removals.md`
**Status:** ✅ ACTIVE - KEEP (SECURITY-CRITICAL)
**Classification:** Security Audit / Compliance Documentation
**Size:** 5.2 KB | 222 lines
**Updated:** September 26, 2025

**Content Analysis:**
- Records of every credential removal
- Before/after redacted code samples showing removals
- 7 major secret removal events:
  1. Test config: DB connection string, JWT secret, QB/SendGrid keys
  2. API appsettings.json: DB connection string
  3. API appsettings.Development.json: DB connection string
  4. Web appsettings.json: Google API key
  5. MCP solomanager.mcp.json: SQL Server connection string
  6. Hangfire storage configuration in Program.cs
  7. NuGet Telerik feed credentials
- Environment variable binding strategy
- GitHub Actions CI/CD secret mappings

**Purpose:**
**COMPLIANCE & SECURITY EVIDENCE.** Demonstrates:
- No secrets currently in repository
- Proper secret management practices
- Audit trail of security fixes
- Reference for security reviews/compliance audits

**Recommended Action:**
```
MOVE TO: docs/security/SECRET_REMOVAL_AUDIT.md
REASON: Security audit records belong in docs/security/ for proper access control
RENAME TO: SECRET_REMOVAL_AUDIT.md (more official tone)
STRUCTURE: Create subdirectory:
  docs/security/
  ├── SECRET_REMOVAL_AUDIT.md (was: secret-removals.md)
  ├── SECURITY_CHECKLIST.md (future: pre-commit checks)
  ├── THREAT_MODEL.md (future: if needed)
  └── COMPLIANCE.md (future: SOX, PCI-DSS, etc.)
```

**Lifecycle:**
- Keep active and append new removals
- Update when new secrets are found and removed
- Reference in security documentation and code reviews
- NEVER delete (audit trail)
- Consider restricting access (security-sensitive)

---

### 5. **TicketCategoryMapping_V2_Upgrade_Plan.md**

**Current Location:** `docs/TicketCategoryMapping_V2_Upgrade_Plan.md`
**Status:** ⏳ COMPLETED - ARCHIVE
**Classification:** Implementation Plan (Completed)
**Size:** 2.5 KB | 84 lines
**Updated:** Date applied (no specific date in file)

**Content Analysis:**
- UI upgrade plan for Ticket Category Mapping page
- Goals: Make V2 primary, modern toolbar, expand/collapse, rows-per-page selector
- Scope: Rogue.Web only, no framework changes
- Changes implemented:
  1. UI/UX upgrades (pills, search, buttons)
  2. Endpoint aliases (remove V2* nomenclature)
  3. Made V2 the default view
  4. Bootstrap 4.6.2 and Font Awesome 5.15.4 upgrades
- File-by-file changes
- Validation: Build succeeds
- Rollback procedure documented

**Status Indicator:**
- "Applied" status indicates work completed
- No outstanding action items
- Functional upgrade deployed

**Recommended Action:**
```
ARCHIVE TO: .archive/plans/2025-11-16/TICKETCATEGORYMAPPING_V2_UPGRADE_COMPLETED.md
REASON: Completed upgrade plan. Keep in archive as reference for future UI improvements
KEEP IN ACTIVE DOCS: NO (unless still in rollout phase)
ACTION: Archive if fully deployed and stable for 7+ days
```

**Lifecycle:**
- This should have been archived to `.archive/plans/2025-11-16/` already
- Keep as reference in archive for pattern matching on future UI upgrades
- If still in testing/rollout, keep active; otherwise archive

---

### 6. **DELIVERABLES.txt**

**Current Location:** `docs/DELIVERABLES.txt`
**Status:** ⏳ REFERENCE/INDEX - SPECIAL HANDLING
**Classification:** Audit Deliverables Index & Navigation Hub
**Size:** 10.8 KB | 322 lines
**Updated:** November 13, 2025

**Content Analysis:**
- **Navigation hub** for API & Integration Audit (November 2025)
- Master index of 4 audit documents:
  1. README.md (10 KB) - Overview
  2. AUDIT_EXECUTIVE_SUMMARY.md (8 KB) - For leadership
  3. api-integration-audit.md (64 KB) - Primary deliverable
  4. API_QUICK_REFERENCE.md (6.6 KB) - For developers
- Coverage matrix (103 controllers, 1,221 endpoints)
- Key findings summary
- 6-phase recommendations roadmap (5-6 months)
- Audit statistics and quality metrics
- Instructions by role (executives, developers, architects, security, DevOps)
- Deliverable QA checklist
- Document version and status

**Purpose:**
**Master navigation and index document.** This is your "start here" for understanding the audit scope and finding specific documents.

**Current Status:**
- Partially outdated (references 4 documents, but audit is more comprehensive)
- Good as index structure, but needs updating

**Recommended Action:**
```
MOVE TO: docs/README.md (REPLACE OR MERGE)
REASON: This should BE your docs/README.md - the master navigation hub
ACTION:
  1. Integrate into or REPLACE docs/README.md
  2. Or rename to docs/AUDIT_INDEX.md if separate index is preferred
  3. Update to include ALL current doc files (not just 4)
  4. Cross-reference to other subdirectories
STRUCTURE: If creating docs/README.md:
  docs/
  ├── README.md (Master navigation hub - update this file)
  ├── FILE_ORGANIZATION.md (file placement guidelines)
  ├── reference/
  ├── config/
  ├── security/
  ├── deployment/
  ├── audits/
  ├── plans/
  ├── bugs/
  └── patterns/
```

**Lifecycle:**
- Update whenever new major documents are added
- Keep as navigation hub
- Never archive (always needed for new team members)

---

## Recommended Directory Structure

Based on the analysis above, here's the optimized structure:

```
docs/
├── README.md                          # Master navigation (from DELIVERABLES.txt)
├── FILE_ORGANIZATION.md               # File placement guidelines (new)
│
├── reference/                         # Developer & operational quick references
│   ├── API_QUICK_REFERENCE.md
│   ├── DATABASE_QUICK_REFERENCE.md    (future)
│   └── DEPLOYMENT_QUICK_REFERENCE.md  (future)
│
├── config/                            # Configuration & environment setup
│   ├── ENVIRONMENT_SETUP.md           (from configuration.md)
│   ├── APPSETTINGS.md                 (future)
│   └── SECRETS_MANAGEMENT.md          (cross-reference)
│
├── security/                          # Security audits & compliance
│   ├── SECRET_REMOVAL_AUDIT.md        (from secret-removals.md)
│   ├── SECURITY_CHECKLIST.md          (future)
│   ├── THREAT_MODEL.md                (future)
│   └── COMPLIANCE.md                  (future)
│
├── deployment/                        # Deployment guides & operational notes
│   ├── WINDOWS_PLATFORM_NOTES.md      (from windows-notes.md)
│   ├── DOCKER_DEPLOYMENT.md           (future)
│   ├── IIS_HOSTING.md                 (future)
│   └── OPERATIONAL_CHECKLIST.md       (consolidate)
│
├── audits/                            # Completed audits (ACTIVE)
│   ├── api-integration-audit.md       (keep - primary audit)
│   ├── AUDIT_EXECUTIVE_SUMMARY.md     (keep - summary)
│   ├── [existing audit files]
│   └── ...
│
├── plans/active/                      # Active implementation plans
│   └── [current plans]
│
├── bugs/active/                       # Active bug investigations
│   └── [current bugs]
│
└── patterns/                          # Design patterns & best practices
    └── [guidelines, examples]

.archive/
├── plans/2025-11-16/
│   ├── TICKETCATEGORYMAPPING_V2_UPGRADE_COMPLETED.md
│   └── [other completed plans]
│
├── bugs/2025-11-16/
│   └── [resolved bugs]
│
└── audits/2025-11-16/
    └── [archived audits]
```

---

## Categorization Decision Table

| File | Current | Action | New Location | Reason |
|------|---------|--------|--------------|--------|
| **API_QUICK_REFERENCE.md** | docs/API_QUICK_REFERENCE.md | MOVE | docs/reference/API_QUICK_REFERENCE.md | Developer reference guide; keep active |
| **configuration.md** | docs/configuration.md | MOVE + RENAME | docs/config/ENVIRONMENT_SETUP.md | Config guide; keep active; more descriptive name |
| **windows-notes.md** | docs/windows-notes.md | MOVE + RENAME | docs/deployment/WINDOWS_PLATFORM_NOTES.md | Platform-specific deployment; keep active |
| **secret-removals.md** | docs/secret-removals.md | MOVE + RENAME | docs/security/SECRET_REMOVAL_AUDIT.md | Security audit record; keep active; should be archived when next cycle completes |
| **TicketCategoryMapping_V2_Upgrade_Plan.md** | docs/TicketCategoryMapping_V2_Upgrade_Plan.md | ARCHIVE | .archive/plans/2025-11-16/TICKETCATEGORYMAPPING_V2_UPGRADE_COMPLETED.md | Completed upgrade plan; archive |
| **DELIVERABLES.txt** | docs/DELIVERABLES.txt | MERGE/REPLACE | docs/README.md | Index document should BE the README; update to include all docs |

---

## Implementation Roadmap

### Phase 1: Create Subdirectories
```bash
mkdir -p docs/reference
mkdir -p docs/config
mkdir -p docs/security
mkdir -p docs/deployment
```

### Phase 2: Move & Rename Files
```bash
# Move to reference/
mv docs/API_QUICK_REFERENCE.md docs/reference/

# Move to config/
mv docs/configuration.md docs/config/ENVIRONMENT_SETUP.md

# Move to deployment/
mv docs/windows-notes.md docs/deployment/WINDOWS_PLATFORM_NOTES.md

# Move to security/
mv docs/secret-removals.md docs/security/SECRET_REMOVAL_AUDIT.md

# Archive completed upgrade plan
mv docs/TicketCategoryMapping_V2_Upgrade_Plan.md .archive/plans/2025-11-16/TICKETCATEGORYMAPPING_V2_UPGRADE_COMPLETED.md
```

### Phase 3: Create/Update Master Navigation
- Create/update `docs/README.md` with master navigation
- Include all subdirectories
- Add "by role" quick links
- Cross-reference to audit documents

### Phase 4: Create FILE_ORGANIZATION.md
- Document file placement rules
- Provide decision tree for new files
- Link to this categorization analysis

### Phase 5: Update Cross-References
- Update any links in existing documents
- Ensure navigation hub (README.md) points to new locations
- Add breadcrumbs to moved files

---

## Lifecycle Guidelines

### ACTIVE References (Keep in docs/)
- **API_QUICK_REFERENCE.md** → Frequently used by developers
- **configuration.md** → Used in every local setup and CI/CD
- **windows-notes.md** → Required for Windows deployments
- **secret-removals.md** → Security compliance record

**Update Frequency:** Whenever operational parameters change
**Archive Trigger:** Only when document is completely superseded

### COMPLETED Plans (Archive after 7+ days)
- **TicketCategoryMapping_V2_Upgrade_Plan.md** → Deployed and stable
- **Archive Location:** `.archive/plans/YYYY-MM-DD/`
- **Keep For:** Pattern matching on future UI upgrades

### INDEX/NAVIGATION (Never Archive)
- **DELIVERABLES.txt → docs/README.md** → Always current
- **Update Trigger:** New major documents added
- **Purpose:** Help new team members navigate docs

---

## Security Considerations

**SENSITIVE FILES:**
- `docs/security/SECRET_REMOVAL_AUDIT.md` - Contains evidence of past credential issues
  - Consider access restrictions (view-only for non-security staff)
  - Keep detailed for compliance audits
  - Archive old versions (not delete)

**CONFIGURATION FILES:**
- `docs/config/ENVIRONMENT_SETUP.md` - Contains env var names (not secrets)
  - Can be freely shared
  - Keep placeholder values empty
  - Supplement with wiki/internal docs for actual values

**REFERENCE FILES:**
- `docs/reference/API_QUICK_REFERENCE.md` - OK to share
- `docs/deployment/WINDOWS_PLATFORM_NOTES.md` - OK to share

---

## Cross-Reference Matrix

**For developers setting up local environment:**
1. Start: docs/README.md
2. Read: docs/config/ENVIRONMENT_SETUP.md
3. Reference: docs/deployment/WINDOWS_PLATFORM_NOTES.md (if on Windows)
4. Quick lookup: docs/reference/API_QUICK_REFERENCE.md

**For security/compliance:**
1. Start: docs/README.md → security section
2. Review: docs/security/SECRET_REMOVAL_AUDIT.md
3. Reference: docs/config/ENVIRONMENT_SETUP.md (how secrets are managed)

**For deployment teams:**
1. Start: docs/README.md → deployment section
2. Read: docs/deployment/WINDOWS_PLATFORM_NOTES.md
3. Reference: docs/config/ENVIRONMENT_SETUP.md
4. Verify: docs/security/SECRET_REMOVAL_AUDIT.md (no exposed secrets)

---

## Summary & Next Steps

**✅ Files Reviewed:** 6
**✅ Active References:** 4 (need reorganization)
**✅ Completed Plans:** 1 (needs archiving)
**✅ Index/Navigation:** 1 (needs updating)

**Next Actions:**
1. Create subdirectories (reference/, config/, security/, deployment/)
2. Move and rename files per categorization table
3. Archive TicketCategoryMapping upgrade plan
4. Create/update docs/README.md as master navigation
5. Create docs/FILE_ORGANIZATION.md with guidelines
6. Update cross-references in other documents
7. Add breadcrumb navigation to moved files

**Estimated Time:** 1-2 hours (mostly organization, no content creation)

---

**Last Updated:** November 16, 2025
**Status:** Ready for Implementation
