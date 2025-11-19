# File Organization Standard for SoloManager Docs/

**Last Updated:** November 18, 2025
**Status:** Active Reference Guide
**Applies To:** All documentation in `docs/` directory

---

## Overview

This guide establishes a consistent folder structure for the SoloManager documentation hub. It ensures discoverability, lifecycle management, and clear navigation for all team members.

---

## Folder Structure

```
docs/
├── README.md                              # 🔗 MASTER NAVIGATION HUB (START HERE)
├── FILE_ORGANIZATION.md                   # This file
│
├── audits/                                # Code & system audits (active)
│   ├── README.md                          # Navigation for audit documents
│   ├── api-integration-audit.md           # PRIMARY: 2,288-line technical audit
│   ├── AUDIT_EXECUTIVE_SUMMARY.md         # HIGH-LEVEL: For stakeholders (8 KB)
│   ├── dotnet-patterns-analysis.md        # Technical patterns analysis
│   └── subdirs/                           # Additional audits as needed
│       ├── security/
│       ├── performance/
│       └── database/
│
├── mcp/                                   # MCP (Model Context Protocol) docs
│   ├── README.md                          # Navigation hub for MCP docs
│   ├── MCP-README.md                      # Overview & benefits (starts here)
│   ├── MCP-QUICK-REFERENCE.md             # 5-min cheat sheet for developers
│   ├── mcp-capability-matrix.md           # Complete server analysis (61 KB)
│   ├── MCP-WORKFLOW-EXAMPLES.md           # 7 real-world workflows (46 KB)
│   ├── MCP-IMPLEMENTATION-CHECKLIST.md    # 27-day implementation roadmap
│   ├── MCP-EXECUTIVE-SUMMARY.md           # High-level overview
│   └── MCP-DELIVERY-SUMMARY.md            # Project completion summary
│
├── api/                                   # API documentation
│   ├── README.md                          # Navigation for API docs
│   ├── API_QUICK_REFERENCE.md             # Developer cheat sheet (10 min)
│   └── endpoints/                         # Endpoint-specific docs as needed
│
├── plans/active/                          # Active implementation & project plans
│   ├── README.md                          # Navigation for active plans
│   ├── SOLOMANAGER_OPTIMIZATION_MASTERPLAN_V4.md
│   ├── DOTNET6_COMPLETION_MASTER_PLAN.md
│   ├── MASTER_PLAN_ALIGNMENT_REPORT.md
│   ├── HANGFIRE_IMPLEMENTATION_CHECKLIST.md
│   ├── PERFORMANCE_BASELINE_REPORT.md
│   ├── PHASE_1_3_DEPENDENCY_ANALYSIS.md
│   ├── SYSTEM_DRAWING_AUDIT.md
│   ├── TESTING_GAP_EXECUTIVE_SUMMARY.md
│   └── decisions/                         # Phase-specific decisions & approvals
│       ├── PHASE_TIMING_APPROVAL.md
│       ├── PHASE_TIMING_DECISION_TREE.md
│       └── DECISION_FRAMEWORK.md
│
├── risk-assessments/                      # Risk analysis & mitigation
│   ├── README.md                          # Navigation for risk docs
│   ├── README_RISK_ASSESSMENT.md          # Master risk overview
│   ├── RISK_ASSESSMENT_EXECUTIVE_SUMMARY.md
│   ├── RISK_ASSESSMENT_DATABASE_REFACTORING.md
│   ├── resource-gap-analysis.md           # Resource requirements
│   └── HIDDEN_DEPENDENCIES_AUDIT.md       # Dependency discovery
│
├── meta/                                  # Meta-analyses & reviews
│   ├── README.md                          # Navigation for meta docs
│   ├── META_REVIEW_SOLOMANAGER_AGENTS.md  # Agent capability review
│   ├── META-ANALYSIS-MASTER-REPORT.md     # Master analysis summary
│   └── verification-report.md             # System verification results
│
├── development/                           # Development guides & patterns
│   ├── README.md                          # Navigation for dev docs
│   ├── configuration.md                   # Config & secrets setup
│   ├── windows-notes.md                   # Windows development notes
│   ├── secret-removals.md                 # Security: secret removal log
│   └── patterns/                          # Technical patterns as needed
│
├── migrations/                            # Database & code migrations
│   ├── README.md                          # Navigation for migrations
│   ├── TicketCategoryMapping_V2_Upgrade_Plan.md
│   └── [future migration docs]
│
├── testing/                               # Testing documentation
│   ├── README.md                          # Navigation for testing docs
│   ├── DATABASE_RENAME_TESTING_STRATEGY.md
│   ├── quickbooks-billing-procedures-test-strategy.md
│   ├── quickbooks-billing-test-summary.md
│   └── [future test docs]
│
├── deliverables/                          # Project deliverables & summaries
│   ├── DELIVERABLES.txt                   # Main deliverables checklist
│   └── [future deliverables]
│
└── .archive/                              # COMPLETED/HISTORICAL DOCS
    ├── YYYY-MM-DD/                        # Archive by completion date
    │   ├── plans/
    │   ├── audits/
    │   ├── risk-assessments/
    │   └── [other completed items]
    └── [older archives]
```

---

## Folder Purposes & Responsibilities

### `docs/` Root Level

| File | Purpose | Owner | Update Frequency |
|------|---------|-------|------------------|
| **README.md** | Master navigation hub for all documentation | Tech Lead | Monthly |
| **FILE_ORGANIZATION.md** | This file - folder structure standards | Tech Lead | As needed |

### `audits/`

**Purpose:** Code reviews, system audits, and compliance analyses

**Contains:**
- API audit (2,288 lines)
- Code pattern analysis
- Security assessments
- Performance evaluations

**Update Trigger:** After significant analysis or system changes
**Retention:** Active until superseded, then archive to `.archive/audits/YYYY-MM-DD/`

### `mcp/`

**Purpose:** Model Context Protocol integration documentation

**Contains:**
- MCP server capabilities (11 servers)
- Integration workflows (42+)
- Implementation roadmap
- Quick reference guides

**Update Trigger:** When MCP capabilities expand or new workflows discovered
**Retention:** Always active (reference material)

### `api/`

**Purpose:** API documentation and developer references

**Contains:**
- API quick reference
- Endpoint documentation
- Authentication/authorization details
- Integration patterns

**Update Trigger:** After API changes or endpoint additions
**Retention:** Active until API redesigned, then archive

### `plans/active/`

**Purpose:** Active implementation and project plans

**Contains:**
- Master optimization plans
- Phase-by-phase roadmaps
- Dependency analyses
- Decision approvals

**Update Trigger:** Weekly (during active phases)
**Transition to Archive:** When phase complete + 7 days verification → `.archive/plans/YYYY-MM-DD/`

**Decision Subdirectory:**
- Phase timing decisions
- Architecture approvals
- Risk decisions
- Timeline adjustments

### `risk-assessments/`

**Purpose:** Risk analysis, mitigation strategies, and impact assessments

**Contains:**
- Risk scoring and analysis
- Resource gap analysis
- Hidden dependency discovery
- Failure mode analysis

**Update Trigger:** Before major decisions or phase transitions
**Retention:** Active during planning, archive after decision documented

### `meta/`

**Purpose:** Meta-level analyses and system reviews

**Contains:**
- Cross-domain analysis
- Agent capability reviews
- Master verification reports
- System integration reviews

**Update Trigger:** Quarterly or after major changes
**Retention:** Active reference, archive annually

### `development/`

**Purpose:** Development environment and technical setup

**Contains:**
- Configuration procedures
- Environment setup
- Security practices (secret management)
- Platform-specific notes

**Update Trigger:** When environment changes
**Retention:** Always current (update in place)

### `migrations/`

**Purpose:** Database and code migration documentation

**Contains:**
- Migration strategies
- Data mapping plans
- Upgrade procedures
- Rollback plans

**Update Trigger:** Before each migration phase
**Retention:** Active + 30 days post-completion, then archive

### `testing/`

**Purpose:** Testing strategies, test plans, and validation documentation

**Contains:**
- Test strategies by domain
- Test coverage reports
- Integration test plans
- Regression test results

**Update Trigger:** Before testing phases
**Retention:** Active during testing, archive with phase completion

### `deliverables/`

**Purpose:** Project deliverables, completion summaries, and checklists

**Contains:**
- Deliverables checklist
- Project completion reports
- Acceptance criteria

**Update Trigger:** At phase completion
**Retention:** Always current (add new items as completed)

### Completion Reports (Special Placement Policy)

**Principle:** Completion reports stay WITH the work they document, then archive together.

**Placement by Type:**

1. **Plan Completion Reports**
   - **Location:** `docs/plans/active/[PLAN_NAME]_COMPLETION.md`
   - **Example:** `docs/plans/active/DOTNET6_PHASE_1_COMPLETION.md`
   - **Archive Trigger:** All phases complete → `.archive/plans/YYYY-MM-DD/`
   - **Purpose:** Document what was accomplished in each plan phase

2. **Bug Fix Completion Reports**
   - **Location:** `docs/bugs/active/[BUG_ID]_RESOLUTION.md`
   - **Example:** `docs/bugs/active/SIGNALR_TIMEOUT_RESOLUTION.md`
   - **Archive Trigger:** Bug verified fixed in production → `.archive/bugs/YYYY-MM-DD/`
   - **Purpose:** Document root cause, fix, and verification

3. **Audit Completion Reports**
   - **Location:** `docs/audits/[AUDIT_NAME]_COMPLETION.md`
   - **Example:** `docs/audits/FILE_ORGANIZATION_CLEANUP_COMPLETION.md`
   - **Archive Trigger:** All recommendations implemented → `.archive/audits/YYYY-MM-DD/`
   - **Purpose:** Document completion of audit recommendations

4. **Sprint/Iteration Reports**
   - **Location:** `docs/reports/sprints/SPRINT_[N]_RETROSPECTIVE.md`
   - **Archive Trigger:** Sprint older than 90 days → `.archive/reports/YYYY-MM-DD/`
   - **Purpose:** Retrospective summaries and lessons learned

**Critical Rule:** ❌ **NO completion reports in project root EVER** (not even with `.` prefix)

**Rationale:**
- Keeps related documents together (easier to find)
- Maintains clear lifecycle (active → archive together)
- Prevents root directory clutter
- Enables contextual archival (report + work it documents)

### `.archive/` (Historical Records)

**Purpose:** Store completed/historical documentation organized by date

**Structure:** `.archive/plans/YYYY-MM-DD/[subcategory]/`

**Archive Triggers:**
- Implementation plans: After phase complete + 7 days verification
- Risk assessments: After decision made and documented
- Audits: When superseded by new audit OR decision made (move major decision audits to `docs/audits/`)
- Testing docs: After phase complete
- Migrations: After completion + 30 days

**Recent Archives:**
- **2025-11-17 - MCP Exploration** (5 files): Decision NOT to build custom MCP servers
  - Location: `.archive/plans/2025-11-17/mcp-exploration/`
  - Decision document moved to: `docs/audits/MCP_RECOMMENDATION_VERIFICATION_REPORT.md`
  - Reason: Planning complete, 8-specialist unanimous recommendation against custom MCP servers

- **2025-11-17 - Phase 1.2 Assessments** (4 files): Post-completion validation reports
  - Location: `.archive/plans/2025-11-17/phase-1.2-assessments/`
  - Findings integrated into: `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` (Phase 1.3+)
  - Reason: Phase 1.2 complete (99.24% job success rate), all findings incorporated

- **2025-11-16 - Phase 1.0/1.1 Completion** (59 files): Database misspelling fixes
  - Location: `.archive/plans/2025-11-16/`
  - Reason: Phases 1.0 & 1.1 complete, verified, deployed

---

## File Naming Conventions

### Active Documentation

**Format:** `DESCRIPTOR_TYPE.md` or `descriptor-type.md`

**Examples:**
- `SOLOMANAGER_OPTIMIZATION_MASTERPLAN_V4.md` (plan)
- `RISK_ASSESSMENT_DATABASE_REFACTORING.md` (assessment)
- `api-integration-audit.md` (audit)
- `MCP-QUICK-REFERENCE.md` (reference)

**Rules:**
- Use UPPERCASE for executive/decision documents
- Use lowercase with hyphens for technical documents
- Include version number if multiple versions exist (V4, v2.1)
- Include domain if part of larger suite (DATABASE_*, QB_*, etc.)

### README Files in Subdirectories

**Purpose:** Navigation hub for each category

**Content Template:**
```markdown
# [Category] Documentation Hub

**Last Updated:** YYYY-MM-DD

## Quick Navigation

- [File 1](./file1.md) - Brief description
- [File 2](./file2.md) - Brief description

## Organization

This folder contains [description of category].

### By Role
- For [Role 1]: Read [file] first
- For [Role 2]: Read [file] first

## Filing Rules

[Category-specific filing rules]
```

---

## Lifecycle Management

### Active → Archive Transition

**Decision Tree:**

```
Is document complete/superseded?
  ├─ NO → Keep in active folder
  └─ YES → Check retention period
       ├─ Still within retention? → Keep in active
       └─ Retention expired? → Archive to .archive/
```

**Retention Periods:**

| Document Type | Retention | Archive Location |
|---------------|-----------|-----------------|
| Implementation Plans | Until phase complete + 7 days | `.archive/plans/YYYY-MM-DD/` |
| Audits | Until superseded | `.archive/audits/YYYY-MM-DD/` |
| Risk Assessments | Until decision + 30 days | `.archive/risk-assessments/YYYY-MM-DD/` |
| Testing Docs | Until phase complete + 14 days | `.archive/testing/YYYY-MM-DD/` |
| Migrations | Until completion + 30 days | `.archive/migrations/YYYY-MM-DD/` |
| Development Docs | NEVER (always current) | N/A |
| API Docs | Until API redesigned | `.archive/api/YYYY-MM-DD/` |
| MCP Docs | NEVER (reference material) | N/A |
| Meta Analyses | Annual review | `.archive/meta/YYYY-MM-DD/` |

### Archive Structure

```
.archive/
├── 2025-11-16/
│   ├── plans/
│   │   ├── PHASE_1_COMPLETION.md
│   │   └── MIGRATION_REPORT.md
│   ├── audits/
│   │   └── SYSTEM_AUDIT_V1.md
│   └── risk-assessments/
│       └── PHASE_2_RISKS.md
├── 2025-10-01/
│   └── [older docs]
└── README.md  # Index of archived documents
```

---

## Navigation & Discovery

### Master Hub (docs/README.md)

**Must Include Sections:**
1. **Quick Navigation** - Entry points by role
2. **By Category** - Links to folder READMEs
3. **By Document Type** - Links to doc types
4. **By Phase/Project** - Links to phase-related docs
5. **Search Tips** - How to find specific topics
6. **Recently Updated** - Last 5 modified docs

### Category READMEs

**Each folder's README.md must:**
1. Brief category description
2. File listing with purposes
3. Recommended reading order by role
4. Update frequency
5. Links to parent README.md

### Cross-References

**Rules:**
- Documents should reference related files
- Use relative paths: `./file.md` or `../category/file.md`
- Add "Related Documents" section to end of major docs
- Link from master README to all primary docs

---

## Creation Guidelines

### Before Creating New Documents

**Checklist:**

```
☐ Does similar document exist?
  └─ YES: Update existing instead
  └─ NO: Proceed

☐ Which category does it belong in?
  └─ Determine folder (see Folder Purposes section)

☐ Is it active or historical?
  └─ Active: Create in appropriate folder
  └─ Historical: Don't create (archive only)

☐ Naming convention applied?
  └─ Verify against File Naming Conventions section

☐ Header metadata included?
  └─ Title, Last Updated date, status
```

### Document Header Template

Every document should start with:

```markdown
# [Document Title]

**Last Updated:** YYYY-MM-DD
**Status:** [DRAFT | ACTIVE | COMPLETE | ARCHIVED]
**Category:** [audits | mcp | api | plans | risk-assessments | etc.]
**Owner:** [Name/Team]

---

## Overview

[Brief description of what this document contains]

---

## Quick Navigation

[Links to major sections or related documents]
```

---

## Maintenance Schedule

### Monthly Review

**First Monday of each month:**
- Review docs/README.md for completeness
- Update "Recently Updated" section
- Check for orphaned documents
- Verify all links work

### Quarterly Archive Review

**End of each quarter:**
- Review retention periods
- Archive documents that have expired
- Update `.archive/README.md` index
- Remove duplicate/obsolete versions

### Annual Cleanup

**January 1st:**
- Archive all 2024 completed documents
- Consolidate overlapping documentation
- Review folder structure for optimization
- Update FILE_ORGANIZATION.md if needed

---

## Special Cases

### Multi-Version Documents

If multiple versions of same document exist:

```
docs/
├── PLAN_V1.md (archived)
├── PLAN_V2.md (archived)
├── PLAN_V3.md (archived)
└── PLAN_V4.md (current)
```

**Rule:** Keep latest in active folder, move older versions to `.archive/`

### Long Documents

If document exceeds 10,000 lines, consider splitting:

```
docs/
├── api/
│   ├── API_QUICK_REFERENCE.md
│   ├── API_DETAILED_GUIDE.md
│   └── API_TROUBLESHOOTING.md
```

### Decision Documents

Decisions should be documented with:
- Date made
- Options considered
- Rationale
- Link to implementation plan

```
docs/plans/active/decisions/
├── PHASE_TIMING_DECISION_TREE.md
└── DECISION_FRAMEWORK.md
```

---

## Quick Reference: Where to Put Documents

| Document Type | Folder | Naming | Notes |
|---------------|--------|--------|-------|
| API design/patterns | `api/` | `API_*` | For developers |
| Code audit | `audits/` | `*-audit.md` | Technical analysis |
| MCP workflows | `mcp/` | `MCP-*` | For Claude integration |
| Implementation plan | `plans/active/` | `PLAN_NAME.md` | Reference decisions |
| **Plan completion report** | `plans/active/` | `[PLAN]_COMPLETION.md` | **Same folder as plan** |
| Phase decision | `plans/active/decisions/` | `DECISION_*.md` | Time-sensitive |
| Risk analysis | `risk-assessments/` | `RISK_*.md` | Before decisions |
| Configuration | `development/` | `*.md` | Environment setup |
| Database migration | `migrations/` | `*-migration.md` | Schema changes |
| Test strategy | `testing/` | `*-test-*.md` | QA/validation |
| **Audit completion report** | `audits/` | `[AUDIT]_COMPLETION.md` | **Same folder as audit** |
| **Bug fix completion** | `bugs/active/` | `[BUG]_RESOLUTION.md` | **Root cause + fix** |
| **Sprint retrospective** | `reports/sprints/` | `SPRINT_[N]_RETRO.md` | **Lessons learned** |
| Project completion | `deliverables/` | `DELIVERABLES.txt` | Final checklist |
| System review | `meta/` | `META_*.md` | Cross-domain |

---

## Integration with Git Workflow

### Commit Messages

When updating documentation:

```
docs(category): brief description

- File: docs/folder/file.md
- Change: Added/Updated/Archived
- Reason: [Why this change was needed]

Related: [Issue/PR numbers if applicable]
```

### Branch Naming

```
docs/[feature|update|archive]/[descriptor]
docs/update/folder-reorganization
docs/archive/completed-phase-1
```

### PR Review

Documentation changes should include:
- ✅ Updated FILE_ORGANIZATION.md if structure changed
- ✅ Updated relevant README.md files
- ✅ Updated cross-references
- ✅ Header metadata correct
- ✅ No broken links

---

## Troubleshooting

### "I can't find a document"

**Solution:**
1. Check docs/README.md - Master hub
2. Check relevant category README.md
3. Search .archive/ if doc seems old
4. Use grep: `grep -r "keyword" docs/`

### "I need to archive a document"

**Process:**
1. Create directory: `.archive/YYYY-MM-DD/[category]/`
2. Move document there
3. Update relevant README.md files
4. Update .archive/README.md index
5. Commit with message: `docs(archive): YYYY-MM-DD category`

### "Where should this new document go?"

**Process:**
1. Read "Quick Reference: Where to Put Documents" table above
2. Check if category folder exists
3. If not, create new folder following structure
4. Create README.md in new folder
5. Add to docs/README.md

---

## Contact & Ownership

| Area | Owner | Contact |
|------|-------|---------|
| Overall Structure | Tech Lead | stephen.baltazar@... |
| API Docs | API Team Lead | |
| MCP Docs | Claude Integration Lead | |
| Plans & Roadmaps | Project Manager | |
| Risk Assessments | CTO | |
| Development Setup | DevOps Lead | |
| Testing Docs | QA Lead | |

---

**Version:** 1.0
**Effective Date:** November 16, 2025
**Next Review:** January 16, 2026
