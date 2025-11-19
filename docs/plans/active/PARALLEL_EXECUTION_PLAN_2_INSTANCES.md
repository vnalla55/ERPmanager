# .NET 6 Migration - Parallel Execution Plan for 2 Claude Code Instances

**Document Version:** 1.0
**Created:** 2025-11-17
**Author:** Claude Code (Main Agent + 8 Specialists)
**Status:** AWAITING USER APPROVAL

**Execution Strategy:** Parallel with Conservative Checkpoints
**Timeline:** 9.6 weeks (vs 14 weeks sequential) = **31% time savings**
**Total Work:** 490 hours (440h approved + 51h missing MVC work - 1h rounding)
**Instances:** 2 Claude Code instances, each with 8 specialists (16 total)

---

## EXECUTIVE SUMMARY

### 8-Specialist Consensus

All 8 project-specific specialists have reviewed the .NET 6 Completion Master Plan and agree:

1. ✅ **Plan is sound** - 440 hours covers API work comprehensively
2. ⚠️ **+51h MVC work missing** - MVC project needs parallel attention
3. ✅ **Parallel execution safe** - Phases 2+4+6 and Phase 8 can run concurrently
4. 🔴 **Phase 3 BLOCKS both instances** - Database schema changes must complete first
5. ✅ **31% faster delivery** - 9.6 weeks vs 14 weeks sequential

### Recommended Approach

**Execute with 2 Claude Code instances in parallel:**

- **Instance 1 (Critical Path):** API focus, database work, external integrations (250h)
- **Instance 2 (Parallel Track):** MVC focus, code modernization, UI optimization (240h)
- **Coordination:** 5 merge points (Weeks 3, 6, 7, 10, 13) with mandatory smoke tests
- **Risk Level:** MEDIUM (manageable with daily sync + clear ownership boundaries)

---

## TIMELINE COMPARISON

| Execution Mode | Total Hours | Wall Clock | Weeks | Time Savings |
|----------------|-------------|------------|-------|--------------|
| **Sequential (Original)** | 542h | 542h | 14 weeks | Baseline |
| **Parallel (2 Instances)** | 490h | 370h | **9.6 weeks** | **4.4 weeks (31%)** |

**Cost-Benefit:**
- **Sequential:** 14 weeks × 1 developer = 14 developer-weeks
- **Parallel:** 9.6 weeks × 2 developers = 19.2 developer-weeks
- **Trade-off:** +5.2 developer-weeks (37% more effort) for 31% faster delivery

---

## INSTANCE ALLOCATION STRATEGY

### Instance 1: Critical Path (API Focus)

**Ownership:**
- Rogue.API project (all 100+ controllers)
- Database migrations and schema changes
- External API integrations (QuickBooks, Bill.com, Azure Email)
- Hangfire background jobs
- Polly resilience policies
- EF Core performance optimization

**Specialists (8 available):**
1. construction-domain-expert (Bill.com integration, OAuth security)
2. efcore-migration-specialist (database migrations, compiled models, N+1 fixes)
3. dotnet-async-specialist (HttpClient factory, API async patterns)
4. sql-server-optimizer (FK indexes, query optimization)
5. api-resilience-specialist (Polly policies, external API resilience)
6. backend-architect (API design, integration architecture)
7. code-reviewer (code quality, pattern compliance)
8. hangfire-specialist (background job monitoring)

---

### Instance 2: Parallel Track (MVC Focus)

**Ownership:**
- Rogue.Web project (all 103+ MVC controllers)
- MVC Startup.cs → Program.cs migration
- Telerik UI grid optimization
- COM interop modernization (Excel exports)
- MVC async/await patterns
- File-scoped namespaces, nullable types (MVC-specific)

**Specialists (8 available):**
1. aspnet-mvc-specialist (Startup.cs migration, MVC patterns, routing)
2. telerik-ui-specialist (grid optimization, AutoMapper, custom bindings)
3. dotnet-core-specialist (DI configuration, middleware, MVC setup)
4. dotnet-async-specialist (MVC controller async patterns)
5. architect-review (MVC architectural decisions)
6. code-reviewer (MVC code quality)
7. legacy-modernizer (COM interop refactoring)
8. construction-domain-expert (MVC business logic validation)

---

## WORK DISTRIBUTION BY PHASE

### Phase 0: Performance Baseline (Week 1 - 2 days)

**Instance 1 ONLY:**
- Execute all baseline measurements (16h)
- Document current performance metrics
- Establish 8-10s grid load baseline

**Instance 2:**
- WAIT (baseline establishes targets for both instances)

**Merge Point:** None (baseline complete, both instances proceed)

---

### Phase 1: Foundation Cleanup (Weeks 1-3 - 18.7 days)

**Instance 1 Work (40h wall clock):**

**Phase 1.3: System.Drawing → SkiaSharp (11-12h)**
- Files: BillsController.cs (9 instances), PurchaseOrderController.cs (2 instances)
- Specialists: dotnet-async-specialist (1), telerik-ui-specialist (1)
- Branch: `feature/phase-1.3-system-drawing`
- Risk: MEDIUM (affects image upload/preview components)

**Phase 1.4: Bill.com Integration Fix (53h → 28h parallel)**

- **Stream A (18h):** Bill.com API V2→V3 migration
  - Specialist: api-resilience-specialist
  - Branch: `feature/phase-1.4.0-api-migration`

- **Stream B (2h):** HttpClient anti-pattern fix (FOUNDATION)
  - Specialist: dotnet-async-specialist
  - Branch: `feature/phase-1.4.1-httpclient-factory`
  - **CRITICAL:** MUST complete before Stream D

- **Stream C (10h):** Credential encryption (Azure Key Vault)
  - Specialist: construction-domain-expert
  - Branch: `feature/phase-1.4.2-credential-encryption`

- **Stream D (8h):** Polly resilience policies
  - Specialist: api-resilience-specialist
  - Branch: `feature/phase-1.4.4-polly-policies`
  - **DEPENDENCY:** Requires Stream B completion

**Parallel Execution:**
```
Week 1: Streams A, B, C in parallel (18h wall clock)
Week 2: Stream D (8h) AFTER Stream B completes
Total: 28h wall clock (vs 53h sequential) = 25h saved (47%)
```

---

**Instance 2 Work (15h):**

**Phase 1.8: MVC Startup.cs → Program.cs Migration (15h) [MISSING FROM ORIGINAL PLAN]**
- Files: Rogue.Web/Program.cs, Rogue.Web/Startup.cs
- Specialists: aspnet-mvc-specialist (1), dotnet-core-specialist (1)
- Branch: `feature/phase-1.8-mvc-startup-migration`
- **CRITICAL:** Application won't start without this migration
- **Priority:** Execute FIRST (before any other MVC work)

**Migration Scope:**
- 15 service registrations to migrate (MVC, Razor, Cookie auth, Session, HttpClient, SignalR, Telerik, Notyf, JSON, helpers)
- 8 middleware components (exception handling, HTTPS, static files, routing, auth, session, endpoints)
- Session timeout configuration from appsettings.json
- SSL bypass for development (HttpClient)
- SignalR hub configuration (keep-alive intervals)

---

**MERGE POINT 1 (End of Week 3):**

**Merge Order:**
1. Instance 1: `feature/phase-1.3-system-drawing` → `feature/dotnet6-migration`
2. Instance 1: `feature/phase-1.4-billcom-httpclient-polly` → `feature/dotnet6-migration`
3. Instance 2: `feature/phase-1.8-mvc-startup-migration` → `feature/dotnet6-migration`
4. Merge `feature/dotnet6-migration` → `main`
5. Deploy to staging
6. Smoke test (5 critical workflows): job ticket creation, invoice generation, vendor portal login, equipment rental, purchase order submission

**Success Criteria:**
- ✅ Build succeeds (0 errors)
- ✅ Application starts (both Rogue.API and Rogue.Web)
- ✅ Hangfire dashboard accessible (`/hangfire`)
- ✅ 5 smoke tests pass
- ✅ Image upload/preview works (System.Drawing → SkiaSharp verified)
- ✅ Bill.com API V3 calls return 200 OK
- ✅ MVC application loads (Startup.cs migration successful)

---

### Phases 2+4+6: Code Modernization (Weeks 4-6 - 8.5 days)

**Instance 1 Work (72h wall clock):**

**Phase 2 API: .NET 6 Patterns (34h)**
- Global usings, file-scoped namespaces, IOptions, structured logging, nullable types
- Files: 100+ API controllers, repositories, helpers
- Specialists: code-reviewer (2), architect-review (1)
- Branch: `feature/phase-2-api-patterns`

**Phase 4 API: API Versioning (38h)**
- Add `/api/v1/` routing to all API controllers
- Swagger configuration updates
- Specialists: backend-architect (1)
- Branch: `feature/phase-4-api-versioning`
- **CRITICAL:** MUST deploy → test 24 hours → THEN Instance 2 executes Phase 4.1 MVC

---

**Instance 2 Work (64h):**

**Phase 2 MVC: .NET 6 Patterns (14h)**
- Apply patterns established by Instance 1 (API patterns as reference)
- File-scoped namespaces (6h)
- Nullable types (8h) - MVC-specific patterns (nullable model bindings)
- Specialists: code-reviewer (1), aspnet-mvc-specialist (1)
- Branch: `feature/phase-2-mvc-patterns`

**Phase 4.1 MVC: API Client Updates (15h) [MISSING FROM ORIGINAL PLAN]**
- Update 500-800 MVC API calls: `/api/JobTicket/` → `/api/v1/JobTicket/`
- Centralize version configuration in ApiHelper (single source of truth)
- Specialists: aspnet-mvc-specialist (1)
- Branch: `feature/phase-4.1-mvc-api-client-updates`
- **DEPENDENCY:** MUST wait for Phase 4 API deployed + tested 24 hours

**Phase 6: COM Modernization (35h)**
- Remove `System.Runtime.InteropServices` COM usage
- Replace `Microsoft.Office.Interop` Excel automation with ClosedXML/EPPlus
- Files: Excel export helpers
- Specialists: legacy-modernizer (1)
- Branch: `feature/phase-6-com-modernization`

---

**MERGE POINT 2 (End of Week 6):**

**Merge Order:**
1. Instance 1: `feature/phase-2-api-patterns` → `feature/dotnet6-migration`
2. Instance 1: `feature/phase-4-api-versioning` → `feature/dotnet6-migration`
3. **Deploy to staging, verify ALL API endpoints return 200 OK**
4. **24-hour soak test** (verify API versioning stable)
5. Instance 2: `feature/phase-2-mvc-patterns` → `feature/dotnet6-migration`
6. Instance 2: `feature/phase-4.1-mvc-api-client-updates` → `feature/dotnet6-migration` (AFTER soak test)
7. Instance 2: `feature/phase-6-com-modernization` → `feature/dotnet6-migration`
8. Merge `feature/dotnet6-migration` → `main`

**Success Criteria:**
- ✅ API versioning working (`/api/v1/user/1` returns 200)
- ✅ MVC API calls working (500-800 calls tested, 0 failures)
- ✅ Excel exports working (ClosedXML/EPPlus verified)
- ✅ Nullable types resolved (0 build warnings)

---

### Phase 3: Database Schema Standardization (Week 7 - 6.8 days)

**Instance 1 ONLY (25h wall clock):**

**🔴 CRITICAL: BLOCKS BOTH INSTANCES UNTIL COMPLETE**

**Phase 3: Database Schema (54h → 25h parallel)**
- FK index creation (50-60 indexes): 20h → 7h parallel (`WITH (ONLINE = ON)`)
- Table renames (7 tables with misspellings): 5h
- Zero-downtime migration with feature flags
- **Saturday 2-6 AM maintenance window** (4-hour execution window)
- Specialists: efcore-migration-specialist (1), sql-server-optimizer (1), database-admin (1)
- Branch: `feature/phase-3-database-schema`

**Parallel FK Index Creation:**
```sql
-- Execute 50-60 CREATE INDEX commands in parallel
-- Batch size: 5 indexes per batch (avoid resource saturation)
-- Total batches: 12 batches × 35 minutes = 7 hours
```

**Table Renames (Feature Flag Strategy):**
```csharp
// Support BOTH old and new table names temporarily
if (FeatureFlags.UseLegacyTableNames)
    context.Set<UserRolePermisssions>(); // Old (3 S's)
else
    context.Set<UserRolePermissions>(); // New (2 S's)
```

---

**Instance 2:**
- **WAIT** (blocked by database schema changes)
- **Alternative work:** Code review, documentation, test planning, Phase 5 preparation

---

**MERGE POINT 3 (End of Week 7 - CRITICAL):**

**Merge Order:**
1. Instance 1: `feature/phase-3-database-schema` → `feature/dotnet6-migration`
2. **Saturday 2-6 AM deployment** (low-traffic window)
3. **FULL REGRESSION TEST** (ALL critical workflows)
4. Merge `feature/dotnet6-migration` → `main` (ONLY if tests pass)

**Success Criteria:**
- ✅ All FK indexes created (50-60 indexes verified)
- ✅ Table renames complete (7 tables verified)
- ✅ Query performance improved: 2.5s → 250-500ms (5-10x)
- ✅ Job ticket creation works
- ✅ Invoice generation works
- ✅ Equipment rental works
- ✅ Purchase order submission works
- ✅ ZERO SQL errors in logs

**Rollback Plan:**
- Full database restore from backup (30-60 minutes)
- Revert feature flag to legacy table names

---

### Phase 5: Dependency Updates (Week 8 - 6 days)

**Instance 1 ONLY (48h):**

**Phase 5: NuGet Package Updates (48h)**
- Hangfire 1.7 → 1.8 (CRITICAL - test job serialization)
- iTextSharp → iText7 (BREAKING CHANGE - invoice PDF generation)
- Update 50+ packages to .NET 6 compatible versions
- Specialists: deployment-engineer (1), dotnet-core-specialist (1)
- Branch: `feature/phase-5-dependency-updates`

**Critical Testing:**
- ✅ Test all 5 Hangfire jobs execute successfully
- ✅ Generate 10+ invoice types (standard, change order, batch, progress billing)
- ✅ Compare PDF output byte-by-byte with original

---

**Instance 2:**
- **WAIT** (or help with testing)

---

**Merge Point:** Deploy to staging, test 24 hours, merge to main

---

### Phase 8: Performance Optimization (Weeks 9-10 - 8.2 days)

**Instance 1 Work (54.5h):**

**Phase 8.1: EF Core Compiled Models (23.5h)**
- Regenerate compiled model (delete old, create new)
- Enable in Program.cs: `options.UseModel(RogueDbContextModel.Instance);`
- Expected: 3-5s startup → <500ms (8-10x faster)
- Specialist: efcore-migration-specialist
- Branch: `feature/phase-8.1-compiled-models`

**Phase 8.2: N+1 Query Fixes (20h)**
- Fix 100+ N+1 patterns (ToList().FirstOrDefault() → FirstOrDefaultAsync())
- Add `.AsNoTracking()` for read-only queries
- Expected: 2.5s → 250-500ms queries (5-10x faster)
- Specialist: efcore-migration-specialist
- Branch: `feature/phase-8.2-n+1-fixes`

**Phase 8.4: Query Optimization (11h)**
- Add 10 covering indexes for hot queries
- **DEPENDENCY:** Requires Phase 3 complete (database schema stable)
- Specialist: sql-server-optimizer
- Branch: `feature/phase-8.4-query-optimization`

---

**Instance 2 Work (27h):**

**Phase 8.3: Async/Await Fixes (12h)**
- Eliminate 94 sync-over-async blocking calls (.Result, .Wait())
- Add ConfigureAwait(false) for library code (0% → 80%+)
- Expected: 40 → 2,000+ concurrent users (50x improvement)
- Specialist: dotnet-async-specialist
- Branch: `feature/phase-8.3-async-fixes`

**Phase 8.5: Grid Optimization (15h)**
- Implement server-side paging (Telerik Grid ServerOperation: true)
- Add response compression (70-80% payload reduction)
- Expected: 8-10s → <1s grid load time (8-10x faster)
- Specialist: telerik-ui-specialist
- Branch: `feature/phase-8.5-grid-optimization`

---

**MERGE POINT 4 (End of Week 10):**

**Merge Order:**
1. Instance 1: `feature/phase-8.1-compiled-models` → `feature/dotnet6-migration`
2. Instance 1: `feature/phase-8.2-n+1-fixes` → `feature/dotnet6-migration`
3. Instance 1: `feature/phase-8.4-query-optimization` → `feature/dotnet6-migration`
4. Instance 2: `feature/phase-8.3-async-fixes` → `feature/dotnet6-migration`
5. Instance 2: `feature/phase-8.5-grid-optimization` → `feature/dotnet6-migration`
6. Merge `feature/dotnet6-migration` → `main`

**Success Criteria:**
- ✅ Startup time: 3-5s → <500ms (8-10x faster)
- ✅ Query time: 2.5s → 250-500ms (5-10x faster)
- ✅ Grid load: 8-10s → <1s (8-10x faster)
- ✅ Concurrent users: 40 → 2,000+ (50x improvement)
- ✅ Sync-over-async calls: 94 → 0 (100% elimination)

---

### Phase 9: Service Layer Refactoring (Weeks 11-13 - 12.8 days) [OPTIONAL]

**🔴 USER APPROVAL REQUIRED (+102 hours, +$15K-$25K cost)**

**Instance 1 Work (51h):**

**High-Traffic Repositories:**
- JobTicketService (job approval, equipment assignment, billing)
- InvoiceService (invoice generation, QuickBooks sync, Bill.com integration)
- ProjectService (project management, change order approval)
- Specialists: construction-domain-expert (1), backend-architect (1)
- Branch: `feature/phase-9-high-traffic-services`

---

**Instance 2 Work (51h):**

**Asset & Vendor Repositories:**
- EquipmentService (rental rate calculation, availability tracking)
- PurchaseOrderService (vendor portal, Bill.com submission)
- VendorService (vendor management, payment processing)
- Specialists: construction-domain-expert (1), backend-architect (1)
- Branch: `feature/phase-9-asset-vendor-services`

---

**MERGE POINT 5 (End of Week 13):**

**Merge Order:**
1. Instance 1: `feature/phase-9-high-traffic-services` → `feature/dotnet6-migration`
2. Instance 2: `feature/phase-9-asset-vendor-services` → `feature/dotnet6-migration`
3. Delete 115 custom binding files (17,250 lines removed)
4. Merge `feature/dotnet6-migration` → `main`

**Success Criteria:**
- ✅ Service layer tests ≥95% coverage
- ✅ Controllers thin (business logic moved to services)
- ✅ AutoMapper ProjectTo<T> working (8-10x grid performance)
- ✅ Custom binding files deleted (115 files removed)

---

## COORDINATION PROTOCOL

### Daily Sync (15 minutes)

**Morning Standup (Both Instances):**
1. Instance 1 reports: Active branches, specialist assignments, blockers
2. Instance 2 reports: Active branches, specialist assignments, blockers
3. Identify conflicts: Shared files (Program.cs), database dependencies
4. Plan handoffs: Instance 1 → Instance 2 dependencies (e.g., Phase 4 API → Phase 4.1 MVC)

---

### Ownership Boundaries

| Resource | Owner | Notes |
|----------|-------|-------|
| **Rogue.API/Program.cs** | Instance 1 | Instance 2 rebases daily |
| **Rogue.Web/Program.cs** | Instance 2 | Instance 1 avoids |
| **Database Migrations** | Instance 1 | Instance 2 never creates migrations |
| **Hangfire Configuration** | Instance 1 | Instance 2 monitors dashboard only |
| **Telerik Grid Configuration** | Instance 2 | Instance 1 avoids |
| **API Controllers** | Instance 1 | Instance 2 only calls APIs |
| **MVC Controllers** | Instance 2 | Instance 1 avoids |

---

### Merge Conflict Prevention

**Strategy:**
- Instance 1 merges first at all merge points
- Instance 2 rebases on Instance 1's merged work before merging
- Shared files (Program.cs): Use feature flags for conflicting changes
- Daily rebase: Instance 2 rebases on `feature/dotnet6-migration` every morning

---

## RISK MITIGATION

### Risk 1: Merge Conflicts (MEDIUM)

**Mitigation:**
- Clear ownership boundaries (API vs MVC)
- Instance 1 merges first, Instance 2 rebases
- Feature flags for conflicting changes
- Daily rebase by Instance 2

---

### Risk 2: Phase 3 Database Blocking (HIGH)

**Mitigation:**
- Execute Phase 3 early (Week 7 vs Week 11 original)
- Saturday 2-6 AM maintenance window (4-hour execution)
- Feature flag strategy (support old+new schemas temporarily)
- Instance 2 productive during wait (code review, testing, documentation)

---

### Risk 3: Phase 4 API Versioning Breaks MVC (CRITICAL)

**Mitigation:**
- **MANDATORY:** Deploy Phase 4 API → Test 24 hours → Deploy Phase 4.1 MVC
- API versioning (v1 + v2 coexist) for rollback safety
- Centralize API client in ApiHelper (single source of truth)
- Load test: Verify 500-800 MVC API calls return 200 OK

---

### Risk 4: Communication Overhead (MEDIUM)

**Mitigation:**
- Async communication preferred (Slack, GitHub comments)
- Daily standup: 15 minutes max
- Documented decision log (prevents re-litigating)
- Clear ownership boundaries

---

## SUCCESS METRICS

| Metric | Baseline | Target | Improvement |
|--------|----------|--------|-------------|
| **Timeline** | 14 weeks | 9.6 weeks | **31% faster** |
| **Developer Effort** | 542h (1 dev) | 490h (2 devs) | **-52h (9.6%)** |
| **Merge Points** | N/A | 5 checkpoints | Quality gates |
| **Startup Time** | 3-5s | <500ms | **8-10x faster** |
| **Query Time** | 2.5s | 250-500ms | **5-10x faster** |
| **Grid Load** | 8-10s | <1s | **8-10x faster** |
| **Concurrent Users** | 40 | 2,000+ | **50x improvement** |
| **Sync-Over-Async** | 94 calls | 0 calls | **100% eliminated** |

---

## USER DECISIONS REQUIRED

### Decision 1: Approve Parallel Execution?

**Options:**
- ✅ **Approve Parallel (RECOMMENDED):** 9.6 weeks, 2 developers, MEDIUM RISK
- ⏸️ **Sequential:** 14 weeks, 1 developer, LOW RISK (slower)
- ⏸️ **Aggressive Parallel:** 8 weeks, 2 developers, HIGH RISK (merge conflicts)

**Recommendation:** Approve Parallel with Conservative Checkpoints

---

### Decision 2: Approve +51h Missing MVC Work?

**Missing Work:**
- Phase 1.8: MVC Startup.cs → Program.cs (15h) - **CRITICAL**
- Phase 2 MVC: File-scoped namespaces + Nullable types (14h)
- Phase 4.1 MVC: API client version updates (15h) - **CRITICAL**
- Phase 5.5 MVC: Package updates (7h)

**Total:** +51 hours (included in 490h total)

**Recommendation:** APPROVE (application won't start without Phase 1.8)

---

### Decision 3: Approve Phase 9 (Optional Service Layer)?

**Investment:** +102 hours (+$15K-$25K cost)
**ROI:** +300% to +500% (annual maintenance savings $11K-$16K)
**Benefits:**
- Reusable business logic (Web, API, Mobile, future MCP clients)
- Centralized RBAC enforcement
- 95%+ test coverage
- AutoMapper ProjectTo<T> (8-10x grid performance)
- Delete 115 custom binding files (17,250 lines)

**Options:**
- ✅ **Approve Phase 9** (execute Weeks 11-13)
- ⏸️ **Defer Phase 9** (evaluate after Phase 8 success)
- ❌ **Skip Phase 9** (maintain current architecture)

**Recommendation:** Defer until after Phase 8 complete (validate performance gains first)

---

## NEXT STEPS

**If Approved:**

1. **Create Git branches** (both instances):
   - `feature/dotnet6-migration` (base integration branch)
   - Instance 1 branches: `feature/phase-1.3-*`, `feature/phase-1.4-*`, `feature/phase-3-*`, etc.
   - Instance 2 branches: `feature/phase-1.8-*`, `feature/phase-2-mvc-*`, `feature/phase-4.1-*`, etc.

2. **Week 1 kickoff:**
   - Instance 1: Start Phase 1.3 (System.Drawing) + Phase 1.4.1 (HttpClient)
   - Instance 2: Start Phase 1.8 (MVC Startup.cs migration)
   - Daily standup: 9:00 AM (15 minutes)

3. **Merge Point 1 (Week 3):**
   - Smoke test 5 critical workflows
   - Deploy to staging
   - Proceed to Phases 2+4+6

---

## APPENDIX: SPECIALIST REPORTS

**Full specialist analyses available:**
- `ASYNC_AWAIT_MIGRATION_ANALYSIS.md` (31KB, 9 sections)
- `SQL_PERFORMANCE_OPTIMIZATION_ANALYSIS.md` (26 pages)
- `MVC_MIGRATION_ANALYSIS.md` (15 pages)
- `EFCORE_MIGRATION_DATABASE_ANALYSIS.md` (12 pages)

**8 Specialists Consulted:**
1. construction-domain-expert
2. efcore-migration-specialist
3. dotnet-async-specialist
4. sql-server-optimizer
5. api-resilience-specialist
6. telerik-ui-specialist
7. aspnet-mvc-specialist
8. hangfire-specialist

---

**Document Status:** READY FOR USER APPROVAL
**Last Updated:** 2025-11-17
**Version:** 1.0
**Author:** Claude Code (Main Agent + 8 Specialists + Sequential Thinking MCP Tool)
