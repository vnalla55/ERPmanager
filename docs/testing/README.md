# Database Rename Refactoring - Testing Documentation

**Project:** SoloManager Construction Management System
**Scope:** Database schema refactoring affecting 8 tables, 8 columns, 17+ stored procedures, and 68+ code files
**Status:** Ready for Implementation
**Created:** 2025-11-15

---

## Overview

This directory contains comprehensive testing documentation for the large-scale database rename refactoring. The testing strategy ensures zero data loss, business logic preservation, and system stability throughout the migration.

---

## Document Navigation

### Primary Documents

| Document | Purpose | Target Audience | Use When |
|----------|---------|----------------|----------|
| **[DATABASE_RENAME_TESTING_STRATEGY.md](./DATABASE_RENAME_TESTING_STRATEGY.md)** | Comprehensive testing strategy with 6 phases, detailed test plans, and acceptance criteria | QA Lead, Tech Lead, Project Manager | Planning testing approach, understanding full scope |
| **[TESTING_EXECUTION_CHECKLIST.md](./TESTING_EXECUTION_CHECKLIST.md)** | Printable checklist for tracking test execution progress | QA Engineers, Testers | During test execution to record results |
| **[SQL_AND_CODE_TEMPLATES.md](./SQL_AND_CODE_TEMPLATES.md)** | Ready-to-use SQL scripts and C# test code templates | Developers, QA Engineers | Writing tests, running database verifications |

---

## Quick Start Guide

### For QA Leads / Project Managers

**Goal:** Understand the testing approach and timeline

1. **Read:** [DATABASE_RENAME_TESTING_STRATEGY.md](./DATABASE_RENAME_TESTING_STRATEGY.md) - Executive Summary section
2. **Review:** Phase breakdown and resource requirements
3. **Plan:** Allocate 4-6 weeks testing timeline with appropriate resources
4. **Track:** Use the Test Coverage Matrix to monitor progress

**Key Metrics:**
- 180+ total tests across 6 phases
- 30-35 hours estimated testing effort
- 12-14 person-weeks total resource allocation
- Target: 95%+ test pass rate before production

---

### For QA Engineers

**Goal:** Execute comprehensive testing across all layers

**Step-by-Step Process:**

#### Week 1: Pre-Deployment Validation
1. Print [TESTING_EXECUTION_CHECKLIST.md](./TESTING_EXECUTION_CHECKLIST.md) (Phase 1)
2. Copy SQL scripts from [SQL_AND_CODE_TEMPLATES.md](./SQL_AND_CODE_TEMPLATES.md)
3. Run baseline capture script BEFORE migration
4. After migration, run verification scripts
5. Check all 14 verification queries
6. Record results on checklist

#### Week 2: Data Access Layer Testing
1. Use C# repository test template to write tests
2. Create test project: `Rogue.API.Tests`
3. Write 8 repository test classes (64 tests total)
4. Execute: `dotnet test --filter "Repository"`
5. Record results on Phase 2 checklist

#### Week 3: API Layer Testing
1. Use controller test template to write API tests
2. Create 8 controller test classes (40+ tests)
3. Verify response models serialize correctly
4. Execute: `dotnet test --filter "Controller"`
5. Record results on Phase 3 checklist

#### Week 4-5: Integration & Regression
1. Identify 4 critical user workflows
2. Write end-to-end tests for each workflow
3. Execute regression test suite
4. Verify no existing functionality broken
5. Record results on Phase 4 checklist

#### Week 5-6: UAT & Performance
1. Prepare UAT test cases (20+ scenarios)
2. Train UAT team
3. Execute user acceptance testing
4. Run performance baseline queries
5. Execute load tests (50 concurrent users)
6. Record results on Phase 5-6 checklists

---

### For Developers

**Goal:** Write tests and fix issues

**Test Development:**

1. **Repository Tests:**
   - Copy template from [SQL_AND_CODE_TEMPLATES.md](./SQL_AND_CODE_TEMPLATES.md) - Section "Template 1"
   - Replace `NewTableName1` with actual table name
   - Replace `NewColumnName1/2` with actual column names
   - Run: `dotnet test --filter "ClassName=YourRepoTests"`

2. **API Controller Tests:**
   - Copy template from [SQL_AND_CODE_TEMPLATES.md](./SQL_AND_CODE_TEMPLATES.md) - Section "Template 2"
   - Replace controller and repository names
   - Mock repository calls
   - Test GET, POST, PUT, DELETE endpoints

3. **SQL Verification:**
   - Run pre-migration baseline: `capture_baseline_metrics.sql`
   - After migration: `verify_migration_success.sql`
   - Compare row counts, check for orphaned records

**Test Execution Commands:**

```bash
# Build solution
dotnet build Rogue.sln

# Run all tests
dotnet test Rogue.API.Tests

# Run specific phase
dotnet test --filter "Repository"
dotnet test --filter "Controller"
dotnet test --filter "Integration"

# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

---

### For Database Administrators

**Goal:** Verify database schema changes and integrity

**Critical Checks:**

1. **Before Migration:**
   - Run baseline capture script
   - Export database backup
   - Document current row counts
   - Note execution plans for critical queries

2. **After Migration:**
   - Verify all 8 tables renamed
   - Verify all 8 columns renamed
   - Check foreign key relationships intact
   - Verify constraints still enforced
   - Run performance comparison queries

3. **SQL Scripts to Run:**
   ```sql
   -- Pre-migration
   USE SoloManager_Dev;
   EXEC capture_baseline_metrics.sql;

   -- Post-migration
   EXEC verify_migration_success.sql;
   ```

4. **Performance Validation:**
   - Run queries with `SET STATISTICS TIME ON`
   - Compare execution times to baseline
   - Verify no N+1 patterns
   - Check index usage statistics

---

## Testing Timeline

```
┌─────────────────────────────────────────────────────────────────┐
│ Database Rename Refactoring - 6 Week Testing Timeline          │
└─────────────────────────────────────────────────────────────────┘

Week 1: PRE-DEPLOYMENT VALIDATION
├── Day 1-2: SQL schema verification
│   └── Run 14 verification queries
├── Day 3-4: Entity Framework model validation
│   └── Verify all models compile, DbContext instantiates
└── Day 5: LINQ query validation
    └── Search for old column names (should be 0)

Week 2: DATA ACCESS LAYER TESTING
├── Day 1-3: Repository integration tests
│   └── Write and execute 64 repository tests
└── Day 4-5: Stored procedure verification
    └── Test all 17+ stored procedures

Week 3: API LAYER TESTING
├── Day 1-2: API endpoint smoke tests
│   └── Test 40+ endpoints (GET/POST/PUT/DELETE)
└── Day 3-5: Response model verification
    └── Verify serialization, AutoMapper, DTOs

Week 4: INTEGRATION TESTING (Part 1)
├── Day 1-3: End-to-end workflow tests
│   └── Test 4 critical user workflows
└── Day 4-5: Start regression testing
    └── Test existing functionality intact

Week 5: INTEGRATION TESTING (Part 2) & UAT PREP
├── Day 1-2: Complete regression testing
│   └── 14+ regression tests
├── Day 3: UAT preparation
│   └── Prepare test cases, train testers
└── Day 4-5: UAT execution
    └── 20+ test cases by business users

Week 6: PERFORMANCE & FINAL VALIDATION
├── Day 1-2: Performance baseline
│   └── Compare query execution to baseline
├── Day 3-4: Load/stress testing
│   └── 50 concurrent users, 5 minute test
└── Day 5: Final sign-off
    └── Review all results, approve for production

TOTAL: 30-35 hours testing effort | 12-14 person-weeks
```

---

## Test Coverage Summary

### By Layer

| Layer | Tests | Files Affected | Risk Level |
|-------|-------|----------------|------------|
| **Database** | 14 queries | 8 tables, 8 columns | CRITICAL |
| **Entity Framework** | 10 checks | 8 model files, DbContext | HIGH |
| **Repositories** | 64 tests | 8 repository files | HIGH |
| **Stored Procedures** | 17+ tests | 17+ SP files | MEDIUM |
| **API Controllers** | 40+ tests | 8 controller files | HIGH |
| **Response Models** | 8 tests | 8 ViewModel files | MEDIUM |
| **Integration** | 4 workflows | All layers | CRITICAL |
| **Regression** | 14 tests | All layers | CRITICAL |
| **UAT** | 20+ cases | User workflows | HIGH |
| **Performance** | 11 tests | Queries, load | MEDIUM |

### By Risk Category

| Risk Level | Test Count | Description |
|------------|------------|-------------|
| **CRITICAL** | 32 | Data integrity, workflow completion, regression |
| **HIGH** | 122 | Code compilation, API functionality, repository operations |
| **MEDIUM** | 36 | Stored procedures, performance, response models |
| **TOTAL** | **190+** | Comprehensive test coverage |

---

## Success Criteria

### Phase Completion Criteria

Each phase must meet these criteria before proceeding:

**Phase 1 (Pre-Deployment):**
- [ ] All 14 SQL verification queries passing
- [ ] EF models compile without errors
- [ ] Zero old column/table name references found

**Phase 2 (Data Access):**
- [ ] 90%+ repository tests passing
- [ ] All stored procedures execute successfully
- [ ] No data loss or corruption

**Phase 3 (API Layer):**
- [ ] 95%+ API endpoint tests passing
- [ ] All response models serialize correctly
- [ ] Swagger documentation accurate

**Phase 4 (Integration):**
- [ ] All critical workflows complete successfully
- [ ] 100% regression tests passing
- [ ] No business logic broken

**Phase 5 (UAT):**
- [ ] 95%+ UAT test cases passing
- [ ] All critical issues resolved
- [ ] Business users sign off

**Phase 6 (Performance):**
- [ ] Performance within 10% of baseline
- [ ] Load test p95 latency < 2s
- [ ] Error rate < 0.5% under load

### Overall Success Metrics

**Production Readiness:**
- [ ] Overall test pass rate: 98%+
- [ ] All critical issues resolved: 100%
- [ ] Documentation updated: 100%
- [ ] Team trained: 100%
- [ ] Rollback procedure tested: Yes
- [ ] Final approval obtained: Yes

---

## Risk Management

### Known Risks & Mitigation

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|-----------|
| Missed column references | High | High | Comprehensive code search + regex |
| SP update failures | High | High | Execute verification queries + unit tests |
| FK constraint violations | Medium | High | Pre-migration constraint checks |
| Performance degradation | Medium | Medium | Baseline benchmarking + load testing |
| Rollback issues | Medium | High | Test rollback procedure on staging |

### Rollback Strategy

**If critical issues discovered:**

1. **STOP** - Halt testing, assess severity
2. **DOCUMENT** - Record issue details, impact
3. **DECIDE** - Fix forward vs. rollback
4. **ROLLBACK** (if necessary):
   - Restore database from pre-migration backup
   - Restore previous code version from git
   - Redeploy API
   - Verify with smoke tests
5. **INVESTIGATE** - Root cause analysis
6. **FIX** - Resolve issues
7. **RETEST** - Re-execute affected test phases

**Estimated Rollback Time:** 15-30 minutes

---

## Resource Requirements

### Team

| Role | Allocation | Duration | Responsibilities |
|------|------------|----------|------------------|
| **QA Lead** | 100% | 6 weeks | Strategy, risk, reporting |
| **Senior QA Engineer** | 100% | 5 weeks | Integration tests, performance |
| **QA Engineers (2)** | 75% | 6 weeks | Unit tests, execution |
| **Database Admin** | 30% | 6 weeks | SQL verification, monitoring |
| **Developers (pair)** | 20% | 6 weeks | Test implementation, fixes |
| **Business Users** | 50% | 1-2 weeks | UAT execution |

**Total Effort:** 12-14 person-weeks

### Tools Required

```
Development:
  - Visual Studio / VS Code
  - .NET 6 SDK
  - Entity Framework Core Tools

Database:
  - SQL Server Management Studio 19+
  - Azure Data Studio (optional)

Testing:
  - xUnit / NUnit test framework
  - Moq (mocking framework)
  - K6 or JMeter (load testing)

CI/CD:
  - Git for version control
  - dotnet test runner
```

---

## Reporting

### Daily Status Report Template

```
DATABASE RENAME REFACTORING - DAILY TEST STATUS
Date: YYYY-MM-DD
Phase: [1-6]
Status: [Green / Yellow / Red]

PROGRESS:
- Tests Executed Today: XX
- Tests Passed: XX (XX%)
- Tests Failed: X
- Blockers: [List any]

ISSUES FOUND:
1. [Issue Title] - Severity: [Critical/High/Medium]
   Status: [Open/In Progress/Resolved]

NEXT STEPS:
1. [Tomorrow's priority 1]
2. [Tomorrow's priority 2]

RISKS:
[Any new risks identified]

SIGN-OFF: _________________ (QA Lead)
```

### Weekly Executive Summary

```
WEEK X SUMMARY - DATABASE RENAME REFACTORING TESTING

OVERALL STATUS: [On Track / At Risk / Behind Schedule]

ACCOMPLISHMENTS:
- Phase X completed (XX/XX tests passing)
- XX critical issues resolved
- XX test scripts created

METRICS:
- Total Tests Executed: XXX
- Pass Rate: XX%
- Critical Issues: X (open), X (resolved)
- Team Velocity: XX tests/day

UPCOMING MILESTONES:
- Phase X completion: [Date]
- UAT sign-off: [Date]
- Production deployment: [Date]

ISSUES & RISKS:
[Top 3 concerns]

RECOMMENDATION: [Proceed / Hold / Escalate]
```

---

## Post-Deployment

### 24-Hour Monitoring

**Immediate Post-Deployment Checks:**
- [ ] API health check passing
- [ ] Database connectivity verified
- [ ] All critical endpoints responding
- [ ] Error logs normal (no spike)
- [ ] Response times within baseline
- [ ] User workflows functional

**Monitoring Tools:**
- Application Insights
- SQL Server Profiler
- Hangfire dashboard
- Serilog file logs

### 7-Day Stability Period

**Daily Checks:**
- [ ] Error rate < 0.1%
- [ ] Performance stable
- [ ] No user-reported issues
- [ ] Database integrity maintained
- [ ] Backup procedures working

**Final Validation:** After 7 days of stability, refactoring considered successful.

---

## Additional Resources

### External References

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [xUnit Testing Documentation](https://xunit.net/)
- [SQL Server Migration Best Practices](https://docs.microsoft.com/en-us/sql/sql-server/)
- [K6 Load Testing Guide](https://k6.io/docs/)

### Internal Documentation

- Project CLAUDE.md - SoloManager development guidelines
- Rogue.API/README.md - API documentation
- Database schema diagrams (if available)

---

## Support & Contacts

**For Questions:**
- **Testing Strategy:** QA Lead
- **Code Issues:** Tech Lead / Senior Developers
- **Database Issues:** Database Administrator
- **Business Logic:** Product Owner

**Escalation Path:**
1. QA Lead → Tech Lead
2. Tech Lead → Engineering Manager
3. Engineering Manager → CTO

---

## Document Maintenance

**Last Updated:** 2025-11-15

**Update Frequency:** After each testing phase completion

**Document Owners:**
- Testing Strategy: QA Lead
- Execution Checklist: QA Engineers
- SQL Templates: Database Administrator

**Change Log:**
```
2025-11-15 - Initial creation
[Future updates here]
```

---

## Appendix: File Inventory

### Testing Documentation Files

```
docs/testing/
├── README.md                                 # This file - Navigation hub
├── DATABASE_RENAME_TESTING_STRATEGY.md       # Comprehensive testing strategy
├── TESTING_EXECUTION_CHECKLIST.md            # Printable execution checklist
└── SQL_AND_CODE_TEMPLATES.md                 # Ready-to-use templates

Total: 4 files, ~25,000 lines, comprehensive coverage
```

### Test Code Files (To Be Created)

```
Rogue.API.Tests/
├── Repository/
│   ├── NewTableName1RepoTests.cs
│   ├── NewTableName2RepoTests.cs
│   └── [6 more repository test classes]
├── Controllers/
│   ├── NewTableName1ControllerTests.cs
│   └── [7 more controller test classes]
├── Integration/
│   ├── ProjectManagementWorkflowTests.cs
│   ├── FinancialOperationsWorkflowTests.cs
│   ├── AssetManagementWorkflowTests.cs
│   └── EmployeeManagementWorkflowTests.cs
├── Regression/
│   └── RenameRegressionTests.cs
└── Performance/
    └── QueryPerformanceTests.cs

Estimated: 20+ test files, 190+ test methods
```

### SQL Script Files (To Be Created)

```
database/testing/
├── capture_baseline_metrics.sql
├── verify_migration_success.sql
├── stored_procedure_verification.sql
└── performance_baseline_queries.sql

Total: 4 SQL scripts, ~500 lines
```

---

**This testing documentation provides complete coverage for the database rename refactoring. Follow the phase-by-phase approach, record results on checklists, and maintain communication throughout the process.**

**For immediate assistance, refer to the Quick Start Guide above for your role.**
