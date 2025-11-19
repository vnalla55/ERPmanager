# PHASE EXECUTION CHECKLISTS

**Purpose:** Copy these checklists to GitHub Issues or use locally to track progress  
**Version:** 1.0  
**Created:** 2025-01-20

---

## 🔥 HOW TO USE

### Option 1: GitHub Issues (Recommended)
1. Copy checklist for your phase
2. Create new GitHub Issue: "Phase N Execution Checklist"
3. Paste checklist in issue body
4. Assign to yourself
5. Check boxes as you complete tasks
6. Close issue when phase complete

### Option 2: Local Tracking
1. Copy checklist to local file
2. Update manually as you work
3. Commit to repo at milestones
4. Use for verification

---

## 📋 PHASE 1 CHECKLIST (Developer A)

**Copy to GitHub Issue Title:** `Phase 1: Foundation Cleanup - Remaining Work`

```markdown
## Phase 1 Execution Checklist

**Developer:** Developer A  
**Duration:** 13.4 days remaining  
**Status:** 44% COMPLETE (68.5h / 162h)

### Pre-Flight
- [ ] Read master plan Phase 1 section
- [ ] Load 5 skills (dotnet-performance-patterns, api-integration-resilience, testing-strategies, authentication-authorization, advanced-testing-patterns)
- [ ] Load 8 specialists (error-debugging, backend-architect, billcom-integration, api-resilience, dotnet-performance-profiler, api-endpoint-testing, dotnet-testing, integration-testing)
- [ ] Create branch: `developer-a/phase-1-remaining-work`
- [ ] Push branch to remote

### Milestone 1: System.Drawing Replacement (11-12h)
- [ ] **Task 1.3.1:** Audit System.Drawing usage (4h)
  - [ ] Grep for System.Drawing references
  - [ ] Document 15 occurrences in audit file
  - [ ] Specialist sign-off: error-debugging
  - [ ] Commit: "Phase 1.3.1: System.Drawing audit"
- [ ] **Task 1.3.2:** Choose replacement strategy (2h)
  - [ ] Evaluate SkiaSharp vs ImageSharp
  - [ ] Use sequential-thinking MCP for decision
  - [ ] Document in SYSTEM_DRAWING_REPLACEMENT_STRATEGY.md
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 1.3.2: SkiaSharp chosen"
- [ ] **Task 1.3.3:** Implement SkiaSharp (8h)
  - [ ] Install SkiaSharp package
  - [ ] Create IGraphicsService abstraction
  - [ ] Update invoice generation code
  - [ ] Update PDF generation repositories
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 1.3.3: SkiaSharp implementation"
- [ ] **Task 1.3.4:** Remove System.Drawing.Common (1h)
  - [ ] Remove package from .csproj
  - [ ] Build verification: 0 errors
  - [ ] Generate test PDF
  - [ ] Specialist sign-off: dotnet-performance-profiler
  - [ ] Commit: "Phase 1.3.4: System.Drawing removed"
- [ ] **Milestone 1 Verification**
  - [ ] Build succeeds (0 errors)
  - [ ] Tests pass (100%)
  - [ ] PDFs generate correctly
  - [ ] Performance: 40x improvement documented

### Milestone 2: Bill.com Integration Fix (53h)
- [ ] **Task 1.4.1:** Diagnose Bill.com failures (3h)
  - [ ] Grep for BillDotCom code
  - [ ] Query BillDotComSetting table via MSSQL MCP
  - [ ] Use sequential-thinking for root cause
  - [ ] Document in BILLCOM_404_ANALYSIS.md
  - [ ] Specialist sign-off: billcom-integration
  - [ ] Commit: "Phase 1.4.1: Bill.com root cause identified"
- [ ] **Task 1.4.2:** Review API documentation (2h)
  - [ ] WebFetch Bill.com API docs
  - [ ] Compare current vs latest
  - [ ] Document in BILLCOM_API_CHANGES.md
  - [ ] Specialist sign-off: billcom-integration
  - [ ] Commit: "Phase 1.4.2: API changes documented"
- [ ] **Task 1.4.3:** Update API client (10h)
  - [ ] Update endpoints in BillDotComRepository
  - [ ] Fix authentication flow
  - [ ] Add Polly retry logic
  - [ ] Update data models
  - [ ] Specialist sign-off: api-resilience
  - [ ] Commit: "Phase 1.4.3: Bill.com client updated"
- [ ] **Task 1.4.4:** HttpClient refactoring (2h)
  - [ ] Identify all `new HttpClient()` instances
  - [ ] Implement IHttpClientFactory
  - [ ] Refactor service constructors
  - [ ] Specialist sign-off: api-resilience
  - [ ] Commit: "Phase 1.4.4: HttpClient anti-pattern fixed"
- [ ] **Task 1.4.5:** Credential encryption (10h)
  - [ ] Install Azure Key Vault SDK
  - [ ] Encrypt QuickBooks OAuth tokens
  - [ ] Encrypt Bill.com credentials
  - [ ] Add webhook signature validation
  - [ ] Specialist sign-off: api-resilience
  - [ ] Commit: "Phase 1.4.5: Credentials encrypted"
- [ ] **Task 1.4.6:** Integration security hardening (10h)
  - [ ] Add session validation endpoint
  - [ ] Separate V2/V3 session storage
  - [ ] Migrate to cursor-based pagination
  - [ ] Add rate limiting protection
  - [ ] Specialist sign-off: api-resilience
  - [ ] Commit: "Phase 1.4.6: Security hardening complete"
- [ ] **Task 1.4.7:** Polly resilience policies (8h)
  - [ ] Define 4 policies (retry, circuit breaker, timeout, bulkhead)
  - [ ] Apply to all HttpClients
  - [ ] Add policy event logging
  - [ ] Test resilience patterns
  - [ ] Specialist sign-off: api-resilience
  - [ ] Commit: "Phase 1.4.7: Polly policies implemented"
- [ ] **Task 1.4.8:** Integration tests (8h)
  - [ ] Test authentication flow
  - [ ] Test API endpoint calls
  - [ ] Specialist sign-off: api-endpoint-testing
  - [ ] Commit: "Phase 1.4.8: Integration tests pass"
- [ ] **Milestone 2 Verification**
  - [ ] Bill.com API returns 200 OK
  - [ ] 0 HttpClient anti-patterns
  - [ ] All credentials encrypted
  - [ ] Polly policies active
  - [ ] Integration tests pass

### Milestone 3: Test Infrastructure (8h)
- [ ] **Task 1.5.1:** Install xUnit framework (1h)
  - [ ] Create Rogue.Tests project
  - [ ] Install packages (xUnit, Moq, FluentAssertions)
  - [ ] Build verification
  - [ ] Specialist sign-off: dotnet-testing
  - [ ] Commit: "Phase 1.5.1: xUnit installed"
- [ ] **Task 1.5.2:** Create test base class (2h)
  - [ ] Create RepositoryTestBase.cs
  - [ ] Setup in-memory SQLite
  - [ ] Seed test data
  - [ ] Specialist sign-off: integration-testing
  - [ ] Commit: "Phase 1.5.2: Test base class created"
- [ ] **Task 1.5.3:** Write repository tests (3h)
  - [ ] InvoiceRepoTests.cs
  - [ ] BatchInvoiceRepoTests.cs
  - [ ] PurchaseOrderRepoTests.cs
  - [ ] 15-20 tests written
  - [ ] Specialist sign-off: integration-testing
  - [ ] Commit: "Phase 1.5.3: Repository tests complete"
- [ ] **Task 1.5.4:** Setup CI test execution (1h)
  - [ ] Add test step to .github/workflows/
  - [ ] Test locally
  - [ ] Specialist sign-off: dotnet-testing
  - [ ] Commit: "Phase 1.5.4: CI tests configured"
- [ ] **Task 1.5.5:** Document testing standards (1h)
  - [ ] Create TESTING_STANDARDS.md
  - [ ] Document conventions
  - [ ] Specialist sign-off: dotnet-testing
  - [ ] Commit: "Phase 1.5.5: Testing standards documented"
- [ ] **Milestone 3 Verification**
  - [ ] Rogue.Tests project compiles
  - [ ] 15-20 tests pass
  - [ ] CI pipeline runs tests
  - [ ] Test coverage report generated

### Milestone 4: Comprehensive Testing (7h)
- [ ] **Task 1.7.1:** Expand test coverage (3h)
  - [ ] Database connection tests
  - [ ] Hangfire job execution tests
  - [ ] Bill.com API tests
  - [ ] PDF generation tests
  - [ ] Target: 60%+ coverage
  - [ ] Specialist sign-off: integration-testing
  - [ ] Commit: "Phase 1.7.1: Test coverage expanded"
- [ ] **Task 1.7.2:** Execute regression tests (2h)
  - [ ] Run full test suite
  - [ ] All tests pass (100%)
  - [ ] Specialist sign-off: dotnet-testing
  - [ ] Commit: "Phase 1.7.2: Regression tests pass"
- [ ] **Task 1.7.3:** Manual smoke testing (2h)
  - [ ] Start application
  - [ ] Test login
  - [ ] Test invoice creation
  - [ ] Test PDF generation
  - [ ] Test Bill.com API call
  - [ ] Document results
  - [ ] Specialist sign-off: integration-testing
  - [ ] Commit: "Phase 1.7.3: Smoke tests pass"
- [ ] **Milestone 4 Verification**
  - [ ] Test coverage ≥60%
  - [ ] 100% test pass rate
  - [ ] All smoke tests pass
  - [ ] Application fully functional

### Phase 1 Completion
- [ ] **Full Build Verification**
  - [ ] `dotnet clean && dotnet build Rogue.sln` → 0 errors
  - [ ] `dotnet test Rogue.Tests` → 100% pass rate
  - [ ] Application starts successfully
  - [ ] All critical workflows work
- [ ] **Create Verification Report**
  - [ ] docs/verification/phase-1-verification-report.md
  - [ ] Include all specialist sign-offs
  - [ ] Include performance benchmarks
  - [ ] Include test coverage report
- [ ] **Create Pull Request**
  - [ ] Title: "Phase 1: Foundation Cleanup Complete"
  - [ ] Link verification report
  - [ ] Assign Developer B as reviewer (if applicable)
  - [ ] All checks pass
- [ ] **Merge and Cleanup**
  - [ ] PR approved
  - [ ] Merge to dev
  - [ ] Delete feature branch
  - [ ] Close GitHub issue

### Success Metrics
- [ ] Build: 0 errors
- [ ] Tests: 100% pass, 60%+ coverage
- [ ] PDFs: SkiaSharp working, 40x performance gain
- [ ] Bill.com: 200 OK responses, 0 plaintext credentials
- [ ] Test infrastructure: Ready for future phases
```

---

## 📋 PHASE 2 CHECKLIST (Developer B)

**Copy to GitHub Issue Title:** `Phase 2: .NET 6 Pattern Modernization`

```markdown
## Phase 2 Execution Checklist

**Developer:** Developer B  
**Duration:** 6-8 days  
**Status:** NOT STARTED (0 / 69.5h)

### Pre-Flight
- [ ] Read master plan Phase 2 section
- [ ] Load 3 skills (dotnet-performance-patterns, testing-strategies, efcore-optimization)
- [ ] Load 6 specialists (dotnet-core, backend-architect, dotnet-async, efcore-migration, code-reviewer, dotnet-testing)
- [ ] Create branch: `developer-b/phase-2-modernization`
- [ ] Push branch to remote

### Milestone 1: GlobalUsings + File-Scoped Namespaces (16h)
- [ ] **Task 2.1:** Create GlobalUsings.cs (6h)
  - [ ] Analyze common usings via grep
  - [ ] Create GlobalUsings.cs files (API, Web, Common)
  - [ ] Remove redundant usings
  - [ ] Specialist sign-off: dotnet-core
  - [ ] Commit: "Phase 2.1: GlobalUsings created"
- [ ] **Task 2.2:** Convert to file-scoped namespaces (10h)
  - [ ] Convert 103 controllers
  - [ ] Convert 91 repositories
  - [ ] Convert 306 models + 373 ViewModels
  - [ ] Specialist sign-off: code-reviewer
  - [ ] Commit: "Phase 2.2: File-scoped namespaces"
- [ ] **Milestone 1 Verification**
  - [ ] Build succeeds
  - [ ] 30-50% reduction in using statements
  - [ ] 0 block-scoped namespaces remaining

### Milestone 2: IOptions + Structured Logging (24h)
- [ ] **Task 2.3:** Implement IOptions pattern (16h)
  - [ ] Audit IConfiguration usage
  - [ ] Create strongly-typed options classes
  - [ ] Register options in Program.cs
  - [ ] Migrate 15-20 repositories to IOptions
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 2.3: IOptions implemented"
- [ ] **Task 2.4:** Structured logging (8h)
  - [ ] Audit logging patterns
  - [ ] Create STRUCTURED_LOGGING.md guidelines
  - [ ] Fix high-priority logging (auth, errors, integrations)
  - [ ] Specialist sign-off: dotnet-core
  - [ ] Commit: "Phase 2.4: Structured logging improved"
- [ ] **Milestone 2 Verification**
  - [ ] <5 IConfiguration references remaining
  - [ ] 50% reduction in string interpolation logging
  - [ ] Build succeeds

### Milestone 3: Nullable Reference Types (29.5h) ⚠️ LAST
- [ ] **Task 2.5:** Enable nullable types (29.5h)
  - [ ] Analyze nullable impact (4h)
  - [ ] Enable in .csproj files (0.5h)
  - [ ] Fix database models (306 files, 8h)
  - [ ] Fix ViewModels (373 files, 8h)
  - [ ] Fix repositories (91 files, 4h)
  - [ ] Fix controllers (103 files, 5h)
  - [ ] Enable warnings as errors (0h - done during fixes)
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 2.5: Nullable types enabled"
- [ ] **Milestone 3 Verification**
  - [ ] <100 nullable warnings
  - [ ] Build succeeds with TreatWarningsAsErrors=true
  - [ ] All tests pass

### Phase 2 Completion
- [ ] **Full Build Verification**
  - [ ] `dotnet clean && dotnet build Rogue.sln` → 0 errors
  - [ ] Nullable reference types enabled
  - [ ] <5 IConfiguration references
  - [ ] All tests pass
- [ ] **Create Verification Report**
  - [ ] docs/verification/phase-2-verification-report.md
  - [ ] Include specialist sign-offs
  - [ ] Include before/after metrics
- [ ] **Create Pull Request**
  - [ ] Title: "Phase 2: .NET 6 Pattern Modernization Complete"
  - [ ] Link verification report
  - [ ] All checks pass
- [ ] **Merge and Cleanup**
  - [ ] PR approved
  - [ ] Merge to dev
  - [ ] Delete feature branch
  - [ ] Close GitHub issue

### Success Metrics
- [ ] Nullable types: Enabled with <100 warnings
- [ ] IConfiguration: <5 usages
- [ ] GlobalUsings: 30-50% reduction in using statements
- [ ] File-scoped namespaces: 100% adoption
- [ ] Structured logging: 50% improvement
```

---

## 📋 PHASE 3 CHECKLIST (Developer A)

**Copy to GitHub Issue Title:** `Phase 3: Database Schema Standardization` ⚠️ HIGH RISK

```markdown
## Phase 3 Execution Checklist

**Developer:** Developer A  
**Duration:** 6-8 days  
**Status:** NOT STARTED (0 / 53h)  
**Risk:** ⚠️ HIGH (requires cross-developer review)

### Pre-Flight
- [ ] Read master plan Phase 3 section
- [ ] Load 3 skills (sql-server-indexing, efcore-optimization, testing-strategies)
- [ ] Load 8 specialists (database-design:sql-pro, database-migrations:database-admin, sql-server-optimizer, efcore-migration, backend-architect, sql-execution-plan-analyzer, integration-testing, construction-domain-expert)
- [ ] Create branch: `developer-a/phase-3-database-schema`
- [ ] Push branch to remote
- [ ] **⚠️ Create full database backup BEFORE starting**

### Milestone 1: Zero-Downtime Strategy (6h)
- [ ] **Task 3.1:** Design feature flag system (2h)
  - [ ] Add FeatureFlags to appsettings.json
  - [ ] Create FeatureFlagService
  - [ ] Register in Program.cs
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 3.1: Feature flag infrastructure"
- [ ] **Task 3.2:** Wrap repository queries (3h)
  - [ ] Identify repositories using tables to rename
  - [ ] Wrap table references with feature flag
  - [ ] Verify application works with flag OFF
  - [ ] Specialist sign-off: database-migrations:database-admin
  - [ ] Commit: "Phase 3.2: Repository queries wrapped"
- [ ] **Task 3.3:** Document deployment procedure (1h)
  - [ ] Document 5-step deployment
  - [ ] Create rollback script
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 3.3: Deployment documented"
- [ ] **Milestone 1 Verification**
  - [ ] Feature flag service works
  - [ ] Application works with flag OFF
  - [ ] Deployment procedure documented

### Milestone 2: Table Renames (24h)
- [ ] **Task 3.4:** Database backup (1h)
  - [ ] Execute BACKUP DATABASE command via MSSQL MCP
  - [ ] Verify backup with RESTORE VERIFYONLY
  - [ ] Specialist sign-off: database-migrations:database-admin
  - [ ] Commit: "Phase 3.4: Database backup created"
- [ ] **Task 3.5:** Create rollback scripts (1h)
  - [ ] Create scripts/rollback_phase3.sql
  - [ ] Verify script syntax
  - [ ] Specialist sign-off: database-migrations:database-admin
  - [ ] Commit: "Phase 3.5: Rollback scripts ready"
- [ ] **Task 3.6:** Rename Table 1 (3h)
  - [ ] Check dependencies via MSSQL MCP
  - [ ] Execute sp_rename
  - [ ] Update C# entity [Table] attribute
  - [ ] Update DbContext DbSet
  - [ ] Update repository
  - [ ] Build verification
  - [ ] Query table via MSSQL MCP
  - [ ] Specialist sign-off: database-migrations:database-admin
  - [ ] Commit: "Phase 3.6.1: Table 1 renamed"
- [ ] **Task 3.7-3.12:** Rename Tables 2-7 (18h)
  - [ ] Repeat process for remaining 6 tables
  - [ ] 3h per table
  - [ ] Specialist sign-off per table
  - [ ] Commit per table
- [ ] **Milestone 2 Verification**
  - [ ] All 7 tables renamed
  - [ ] Build succeeds
  - [ ] Application starts
  - [ ] All tests pass
  - [ ] Zero data loss

### Milestone 3: FK Index Optimization (20h)
- [ ] **Task 3.13:** Identify missing FK indexes (4h)
  - [ ] Query sys.foreign_keys via MSSQL MCP
  - [ ] Use sequential-thinking to prioritize
  - [ ] Document in FK_INDEX_PRIORITY.md
  - [ ] Specialist sign-off: sql-server-optimizer
  - [ ] Commit: "Phase 3.13: FK indexes identified"
- [ ] **Task 3.14:** Create Priority 1 indexes (6h)
  - [ ] Create top 20 indexes with INCLUDE columns
  - [ ] Use covering indexes for hot queries
  - [ ] Monitor creation progress
  - [ ] Verify via sys.indexes query
  - [ ] Specialist sign-off: sql-server-optimizer
  - [ ] Commit: "Phase 3.14: Priority 1 indexes created"
- [ ] **Task 3.15:** Create Priority 2 indexes (8h)
  - [ ] Create remaining 30-40 indexes
  - [ ] Use WITH (ONLINE = ON) for large tables
  - [ ] Verify execution plans improve
  - [ ] Specialist sign-off: sql-server-optimizer
  - [ ] Commit: "Phase 3.15: Priority 2 indexes created"
- [ ] **Task 3.16:** Benchmark performance (2h)
  - [ ] Run baseline queries
  - [ ] Compare before/after
  - [ ] Document in FK_INDEX_BENCHMARK.md
  - [ ] Target: 5-10x improvement (realistic)
  - [ ] Specialist sign-off: sql-execution-plan-analyzer
  - [ ] Commit: "Phase 3.16: Performance benchmarked"
- [ ] **Milestone 3 Verification**
  - [ ] All 50-60 FK indexes created
  - [ ] Query performance: 2.5s → <500ms (5-10x)
  - [ ] Execution plans show index seeks
  - [ ] Zero performance regressions

### Phase 3 Completion
- [ ] **Full Build Verification**
  - [ ] `dotnet clean && dotnet build Rogue.sln` → 0 errors
  - [ ] All tests pass
  - [ ] Application starts successfully
  - [ ] Database queries work
- [ ] **Create Verification Report**
  - [ ] docs/verification/phase-3-verification-report.md
  - [ ] Include specialist sign-offs
  - [ ] Include performance benchmarks (before/after)
  - [ ] Include database schema verification
- [ ] **Create Pull Request**
  - [ ] Title: "Phase 3: Database Schema Standardization Complete"
  - [ ] Link verification report
  - [ ] Assign Developer B as reviewer ⚠️ REQUIRED
  - [ ] All checks pass
- [ ] **Cross-Developer Review**
  - [ ] Developer B reviews changes
  - [ ] Developer B runs verification queries
  - [ ] Developer B approves
- [ ] **Merge and Cleanup**
  - [ ] PR approved
  - [ ] Merge to dev
  - [ ] Delete feature branch
  - [ ] Close GitHub issue

### Success Metrics
- [ ] All 7 tables renamed
- [ ] All 50-60 FK indexes created
- [ ] Query performance: 5-10x improvement (realistic)
- [ ] Zero data loss
- [ ] Zero downtime (feature flag strategy)
- [ ] Database backup available for rollback
```

---

## 📋 PHASE 4 CHECKLIST (Developer B)

**Copy to GitHub Issue Title:** `Phase 4: API Standardization`

```markdown
## Phase 4 Execution Checklist

**Developer:** Developer B  
**Duration:** 6.6 days  
**Status:** NOT STARTED (0 / 53h)

### Pre-Flight
- [ ] Read master plan Phase 4 section
- [ ] Load 3 skills (api-integration-resilience, dotnet-performance-patterns, testing-strategies)
- [ ] Load 8 specialists (backend-architect, aspnet-mvc, api-documentation, api-endpoint-testing, code-reviewer, api-security, dotnet-testing, integration-testing)
- [ ] Create branch: `developer-b/phase-4-api-standards`
- [ ] Push branch to remote

### Milestone 1: API Versioning (13h)
- [ ] **Task 4.1:** Add versioning packages (1h)
  - [ ] Install Asp.Versioning.Mvc v7.1.0
  - [ ] Install Asp.Versioning.Mvc.ApiExplorer v7.1.0
  - [ ] Build verification
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 4.1: Versioning packages installed"
- [ ] **Task 4.2:** Configure versioning (2h)
  - [ ] Add versioning to Program.cs
  - [ ] Add versioned API explorer
  - [ ] Build verification
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 4.2: Versioning configured"
- [ ] **Task 4.3:** Update controller routes (8h)
  - [ ] Update all 103 controllers
  - [ ] Change to /api/v{version}/[controller]
  - [ ] Add [ApiVersion("1.0")] attribute
  - [ ] Build verification
  - [ ] Swagger verification
  - [ ] Specialist sign-off: aspnet-mvc
  - [ ] Commit: "Phase 4.3: Controller routes versioned"
- [ ] **Task 4.4:** Update Swagger (2h)
  - [ ] Update Swagger config for v1
  - [ ] Update SwaggerUI config
  - [ ] Navigate to Swagger UI
  - [ ] Specialist sign-off: api-documentation
  - [ ] Commit: "Phase 4.4: Swagger updated"
- [ ] **Milestone 1 Verification**
  - [ ] All endpoints versioned (/api/v1/...)
  - [ ] Swagger displays v1
  - [ ] Build succeeds

### Milestone 2: MVC Client Updates (15h) ⚠️ CRITICAL
- [ ] **Task 4.5:** Inventory API client calls (4h)
  - [ ] Grep for HttpClient calls
  - [ ] Grep for API endpoint patterns
  - [ ] Document 40-50 files, 500-800 calls
  - [ ] Specialist sign-off: aspnet-mvc
  - [ ] Commit: "Phase 4.5: API client inventory"
- [ ] **Task 4.6:** Create VersionedApiClient helper (3h)
  - [ ] Create Rogue.Web/Helpers/VersionedApiClient.cs
  - [ ] Implement extension methods (Get, Post, Put, Delete)
  - [ ] Default to v1
  - [ ] Integrate Polly retry
  - [ ] Build verification
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 4.6: VersionedApiClient created"
- [ ] **Task 4.7:** Update MVC controllers (6h)
  - [ ] Replace HttpClient with VersionedApiClient
  - [ ] Update all 40-50 files
  - [ ] Build verification after each batch
  - [ ] Specialist sign-off: aspnet-mvc
  - [ ] Commit: "Phase 4.7: MVC controllers updated"
- [ ] **Task 4.8:** E2E API call testing (2h)
  - [ ] Start Rogue.API (port 44365)
  - [ ] Start Rogue.Web (port 5002)
  - [ ] Test login flow
  - [ ] Test dashboard
  - [ ] Test job tickets
  - [ ] Test invoices
  - [ ] Monitor X-API-Version header
  - [ ] Specialist sign-off: api-endpoint-testing
  - [ ] Commit: "Phase 4.8: E2E tests pass"
- [ ] **Milestone 2 Verification**
  - [ ] VersionedApiClient helper created
  - [ ] All 500-800 API calls include version headers
  - [ ] 0 build errors
  - [ ] All tested API calls return 200 OK
  - [ ] Login, dashboard, job tickets, invoices functional

### Milestone 3: Endpoint Consolidation (16h)
- [ ] **Task 4.9:** Audit duplication (4h)
  - [ ] Grep for HTTP routes
  - [ ] Use sequential-thinking to identify consolidation
  - [ ] Document in ENDPOINT_CONSOLIDATION_PLAN.md
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 4.9: Endpoint audit complete"
- [ ] **Task 4.10:** Consolidate top 20 controllers (12h)
  - [ ] Consolidate multiple GET endpoints
  - [ ] Use query params instead of separate endpoints
  - [ ] Test consolidated endpoints
  - [ ] Verify backward compatibility
  - [ ] Specialist sign-off: backend-architect
  - [ ] Commit: "Phase 4.10: Endpoints consolidated"
- [ ] **Milestone 3 Verification**
  - [ ] 200-300 endpoints reduced
  - [ ] Backward compatibility maintained
  - [ ] All tests pass

### Milestone 4: Swagger Documentation (9h)
- [ ] **Task 4.11:** Add XML documentation (8h)
  - [ ] Enable GenerateDocumentationFile
  - [ ] Add XML comments to top 20 controllers
  - [ ] Add [ProducesResponseType] attributes
  - [ ] Swagger displays descriptions
  - [ ] Specialist sign-off: api-documentation
  - [ ] Commit: "Phase 4.11: XML documentation added"
- [ ] **Task 4.12:** Configure Swagger (1h)
  - [ ] Update Program.cs to include XML comments
  - [ ] Verify Swagger displays descriptions
  - [ ] Specialist sign-off: api-documentation
  - [ ] Commit: "Phase 4.12: Swagger configured"
- [ ] **Milestone 4 Verification**
  - [ ] Top 20 controllers documented
  - [ ] Swagger displays descriptions
  - [ ] XML comments visible

### Phase 4 Completion
- [ ] **Full Build Verification**
  - [ ] `dotnet clean && dotnet build Rogue.sln` → 0 errors
  - [ ] All tests pass
  - [ ] API versioning works (/api/v1/...)
  - [ ] MVC client works with version headers
- [ ] **Create Verification Report**
  - [ ] docs/verification/phase-4-verification-report.md
  - [ ] Include specialist sign-offs
  - [ ] Include API call test results
- [ ] **Create Pull Request**
  - [ ] Title: "Phase 4: API Standardization Complete"
  - [ ] Link verification report
  - [ ] All checks pass
- [ ] **Merge and Cleanup**
  - [ ] PR approved
  - [ ] Merge to dev
  - [ ] Delete feature branch
  - [ ] Close GitHub issue

### Success Metrics
- [ ] All endpoints versioned (/api/v1/...)
- [ ] MVC client includes X-API-Version headers
- [ ] Swagger displays v1
- [ ] 0 API 400 errors
- [ ] 200-300 endpoints consolidated
- [ ] Top 20 controllers documented
```

---

## 📋 PHASES 5-7 CHECKLISTS

**Note:** Checklists for Phases 5, 6, and 7 follow the same structure as above.

For brevity, these are summarized. Full checklists available in master plan.

### Phase 5: Dependency Updates (Developer A)
- Milestone 1: Package Audit (4h)
- Milestone 2: Low-Risk Updates (5h)
- Milestone 3: iTextSharp Migration (14-26h)
- Milestone 4: Security Updates (3h)

### Phase 6: COM Modernization (Developer B)
- Milestone 1: COM Inventory (6h)
- Milestone 2: Office Automation Replacement (20h)
- Milestone 3: Cross-Platform Compatibility (5h)

### Phase 7: Performance Optimization (Developer A)
- Milestone 1: EF Core Compiled Model (6.5h)
- Milestone 2: N+1 Query Fixes (27h)
- Milestone 3: Async/Await Refactoring (12h)
- Milestone 4: Database Query Optimization (11h)
- Milestone 5: Telerik Grid Optimization (15h)

---

## 📋 PHASE 9 PLANNING CHECKLIST

**Copy to GitHub Issue Title:** `Phase 9: Service Layer Refactoring - Planning`

```markdown
## Phase 9 Planning Checklist

**Planner:** Project Dependency Specialist  
**Status:** REQUIRES APPROVAL + PLANNING  
**Duration:** TBD after planning

### Planning Tasks
- [ ] **Task 1:** Load planner specialist
  - [ ] Read project-dependency-specialist.md
  - [ ] Planner ready
- [ ] **Task 2:** Analyze master plan Phase 9
  - [ ] Read Phase 9 section (9.1-9.6)
  - [ ] Identify all 15 tasks
  - [ ] Map task dependencies
  - [ ] Identify parallel execution opportunities
  - [ ] Calculate critical path
- [ ] **Task 3:** Create specialist assignment matrix
  - [ ] Assign specialists to tasks (up to 8 parallel)
  - [ ] Load balance specialists
  - [ ] Identify fallback specialists
- [ ] **Task 4:** Calculate execution timeline
  - [ ] Sequential timeline
  - [ ] Parallel timeline (2 developers)
  - [ ] Critical path milestones
  - [ ] Risk mitigation points
- [ ] **Task 5:** Map skills to milestones
  - [ ] Identify required skills per milestone
  - [ ] Determine skill read order
  - [ ] Define skill compliance checks
- [ ] **Task 6:** Design verification strategy
  - [ ] Milestone verification checklists
  - [ ] MCP tool usage per milestone
  - [ ] Test coverage targets
  - [ ] Performance benchmarking plan
- [ ] **Task 7:** Execution recommendations
  - [ ] Option 1: Sequential (after Phase 8)
  - [ ] Option 2: Parallel (after Phase 1.3)
  - [ ] Option 3: Defer to future sprint
  - [ ] Option 4: Skip entirely
  - [ ] Provide recommendation with ROI

### Deliverables
- [ ] **Create execution plan document**
  - [ ] docs/plans/active/PHASE_9_EXECUTION_PLAN.md
  - [ ] Executive Summary
  - [ ] Task Dependency Graph
  - [ ] Specialist Assignment Matrix (8 parallel max)
  - [ ] Execution Timeline (sequential vs parallel)
  - [ ] Skill Requirements per Milestone
  - [ ] Verification Strategy
  - [ ] Risk Assessment
  - [ ] Cost/Benefit Analysis
  - [ ] Recommendation (with justification)

### User Decision
- [ ] **Review execution plan**
- [ ] **Approve or defer Phase 9**
- [ ] **If approved, create Phase 9 execution checklist**
```

---

## 📊 PROGRESS TRACKING

### Overall Progress Dashboard

| Phase | Developer | Tasks | Hours | % Complete | Status |
|-------|-----------|-------|-------|------------|--------|
| 1 | A | 45+ | 68.5 / 162 | 44% | ⏳ In Progress |
| 2 | B | 15 | 0 / 69.5 | 0% | ⏸️ Not Started |
| 3 | A | 16 | 0 / 53 | 0% | ⏸️ Not Started |
| 4 | B | 8 | 0 / 53 | 0% | ⏸️ Not Started |
| 5 | A | 8 | 0 / 26-38 | 0% | ⏸️ Not Started |
| 6 | B | 7 | 0 / 31 | 0% | ⏸️ Not Started |
| 7 | A | 15 | 0 / 71.5 | 0% | ✅ Prerequisites Met |
| **Total** | **Both** | **114+** | **68.5 / 466** | **15%** | **⏳ Active** |

---

**Document Status:** ✅ READY TO USE  
**Last Updated:** 2025-01-20  
**Version:** 1.0
