# Archived Plans - 2025-11-17

**Archive Date:** November 17, 2025
**Archived By:** Claude Code + Stephen Baltazar
**Reason:** Planning cycles complete, decisions made, findings integrated into active plans

---

## MCP Server Exploration (Decision: DO NOT BUILD)

**Location:** `mcp-exploration/`

**Files Archived:**
1. MCP_SERVER_INTEGRATION_STRATEGY.md
2. MCP_SERVER_DATA_ACCESS_STRATEGY.md
3. MCP_SERVER_ARCHITECTURE_DIAGRAM.md
4. MCP_INTEGRATION_STRATEGY.md
5. MCP_SERVER_DATA_ACCESS_SUMMARY.md

**Decision Summary:**
8 specialists (100% consensus) recommended NOT building custom .NET MCP servers due to:
- Business logic duplication: 18,157+ lines in JobTicketRepo alone
- Repository pattern violation (153 interfaces bypassed)
- RBAC enforcement challenges (644 middleware checks + 149 service layer filters lost)
- Audit trail compromise (GAAP compliance violation)
- DbContext lifetime mismatch (scoped per request ≠ MCP server singleton)
- **ROI:** STRONGLY NEGATIVE (-200% to -400%)

**Alternative Path:** Phase 9 - Service Layer Refactoring
- **Cost:** $15,000-$25,000 (vs. $150K-$250K for MCP servers)
- **Timeline:** 2-3 weeks (vs. 6-12 months)
- **ROI:** STRONGLY POSITIVE (+300% to +500%)
- **Status:** OPTIONAL - pending user approval

**Decision Document:** See `docs/audits/MCP_RECOMMENDATION_VERIFICATION_REPORT.md`

---

## Phase 1.2 Completion Assessments

**Location:** `phase-1.2-assessments/`

**Files Archived:**
1. DOTNET6_MIGRATION_COMPLETENESS_REVIEW.md
2. HANGFIRE_BACKGROUND_JOB_IMPACT_ASSESSMENT.md
3. CONSTRUCTION_BUSINESS_IMPACT_ASSESSMENT.md
4. API_RESILIENCE_ASSESSMENT_REPORT.md

**Phase 1.2 Summary:**
- **Status:** ✅ 100% COMPLETE (November 2025)
- **Actual Effort:** 4 hours (vs. 18 hours estimated - massive efficiency gain)
- **Hangfire Success Rate:** 99.24% (1,704 jobs succeeded, 13 failed)
- **Startup Time:** 30 seconds (acceptable)
- **Specialist Reports:** 8 comprehensive analyses completed

**Key Findings (Incorporated into Master Plan):**

### From DOTNET6_MIGRATION_COMPLETENESS_REVIEW.md:
- .NET 6 migration 65% complete (runtime stable, modern features not adopted)
- Phase 2 work justified: Nullable types, IOptions, Global usings, File-scoped namespaces
- Total Phase 2 effort: 64.5 hours

### From HANGFIRE_BACKGROUND_JOB_IMPACT_ASSESSMENT.md:
- 5 recurring jobs operational
- 0.76% failure rate (13 of 1,717 jobs) - acceptable
- Polly resilience implemented (4 policies: Retry, Circuit Breaker, Timeout, Fallback)
- Critical bugs identified: HttpClient anti-pattern (60 instances), sync-over-async (9+ instances)

### From CONSTRUCTION_BUSINESS_IMPACT_ASSESSMENT.md:
- 3 business validation gaps identified (lien waiver compliance, certified payroll, retention tracking)
- Proposed Phase 1.5: Business Validation Rules (18 hours)
- Legal compliance risks documented (Davis-Bacon Act, government contracts)

### From API_RESILIENCE_ASSESSMENT_REPORT.md:
- Polly implementation complete (Phase 1.2)
- 3 critical gaps identified for Phase 1.3:
  - Gap 1: BillDotComRepository HttpClient refactoring (60 instances)
  - Gap 2: Credential encryption (CVSS 9.8 - CRITICAL)
  - Gap 3: Integration health checks

**Next Steps:**
All findings integrated into `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md`:
- Phase 1.3: Security & Integration (52 hours)
- Phase 2: Modern .NET 6 Features (64.5 hours)
- Phase 1.5: Business Validation Rules (18 hours - proposed)

**Completion Report:** See `docs/plans/active/PHASE_1_2_COMPLETION_REPORT.md`

---

## Archive Statistics

**Total Files Archived:** 9
- MCP Exploration: 5 files (~300,000 characters)
- Phase 1.2 Assessments: 4 files (~150,000 characters)

**Total Effort Represented:** ~200 hours of planning and analysis
**Cost Savings from MCP Decision:** $125,000-$225,000

**Specialist Contributors:**
1. debugging-expert
2. construction-domain-expert
3. efcore-migration-specialist
4. dotnet-core-specialist
5. aspnet-mvc-specialist
6. api-resilience-specialist
7. sql-server-optimizer
8. hangfire-specialist

---

## Related Active Documents

**Master Planning:**
- `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` (Phases 0-9)
- `docs/plans/active/PHASE_1_2_COMPLETION_REPORT.md`

**Ongoing Implementation:**
- `docs/plans/active/EFCORE6_REQUIREMENTS_ANALYSIS.md` (Phase 8 reference)
- `docs/plans/active/DATABASE_IMPACT_ASSESSMENT_PHASE_1.2_ONWARDS.md` (Phases 1.3-7)
- `docs/plans/active/SYSTEM_DRAWING_MIGRATION_PLAN.md` (Phase 1.3)
- `docs/plans/active/TELERIK_UI_IMPACT_ASSESSMENT.md` (Phase 7)
- `docs/plans/active/RESILIENCE_QUICK_REFERENCE.md` (Phase 1.3 checklist)

**Audit Records:**
- `docs/audits/MCP_RECOMMENDATION_VERIFICATION_REPORT.md`

---

## Archive Maintenance

**When to Reference Archived Documents:**
- Historical context: "Why didn't we build MCP servers?"
- Planning lessons: "How did we assess Phase 1.2 impact?"
- Decision rationale: "What were the findings from 8-specialist analysis?"

**Do NOT Reference for:**
- Current implementation work (use active plans)
- Future planning (use master plan)
- Execution checklists (use active guides)

**Archive Retention:** Permanent (git history preserves all versions)

---

**Last Updated:** 2025-11-17
**Next Review:** After Phase 1.3 completion (anticipated early 2026)
