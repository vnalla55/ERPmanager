# SoloManager Custom Claude Code Agents

**Project-Specific Agents for SoloManager Construction Management System**

This directory contains 56 specialized Claude Code agents designed specifically for SoloManager's .NET 6 codebase. These agents cover comprehensive construction management workflows including Entity Framework Core, async/await patterns, SQL Server optimization, construction domain expertise, API resilience, Telerik UI optimization, employee management, vehicle fleet operations, Bill.com integration, financial reporting, document management, subcontractor management, API endpoint testing, authentication testing, client-side validation, and more.

## Agent Overview

| Agent | Purpose | Activation Keywords | Agent Type |
|-------|---------|---------------------|-----------|
| **efcore-migration-specialist** | EF Core 6.0 migrations, N+1 query optimization, index strategies | "database migration", "N+1 query", "create index" | Strategic |
| **dotnet-async-specialist** | Eliminate sync-over-async, convert to async/await, thread pool optimization | "convert to async", ".Result", ".Wait()", "sync-over-async" | Implementation |
| **sql-server-optimizer** | SQL Server performance tuning, index management, query optimization | "slow query", "missing index", "optimize database" | Quality |
| **construction-domain-expert** | Business logic validation, workflow compliance, industry regulations | "job ticket workflow", "business rules", "approval process" | Coordination |
| **api-resilience-specialist** | Retry logic, circuit breakers, fault tolerance for external APIs | "QuickBooks error", "Bill.com timeout", "add retry logic" | Implementation |
| **telerik-ui-specialist** | Telerik UI optimization, AutoMapper integration, grid performance | "Telerik Grid slow", "replace custom bindings", "optimize dropdown" | Implementation |
| **employee-management-specialist** | Construction workforce lifecycle, certification tracking, onboarding/offboarding | "employee onboarding", "certification expiration", "performance review" | Implementation |
| **vehicle-fleet-specialist** | Commercial vehicle fleet operations, DOT compliance, preventive maintenance, driver certification | "vehicle dispatch", "DOT inspection", "preventive maintenance", "driver qualification", "fuel tracking" | Implementation |
| **billcom-integration-specialist** | Bill.com API integration for accounts payable automation, OAuth 2.0, vendor sync, bill upload, approval routing, payment scheduling | "Bill.com sync", "vendor synchronization", "bill approval", "payment scheduling", "three-way matching" | Implementation |
| **financial-reporting-specialist** | Construction financial reporting, job costing, WIP reporting, AR/AP aging, revenue recognition, QuickBooks integration | "job cost variance", "gross profit report", "WIP schedule", "AR aging", "cash flow forecast", "percentage complete" | Implementation |
| **document-management-specialist** | Document storage, versioning, access control, retention policies, compliance documentation (local file system + Azure Blob migration) | "file upload", "document search", "version control", "retention policy", "legal hold", "Azure Blob migration" | Implementation |
| **subcontractor-management-specialist** | Subcontractor qualification, insurance compliance, lien waiver tracking, payment workflows, retention management | "subcontractor onboarding", "COI expired", "lien waiver", "retention release", "insurance requirements", "performance bond" | Implementation |
| **integration-testing-specialist** | QuickBooks/Bill.com integration testing, OAuth 2.0 flows, webhook validation, API contract testing, Polly resilience policy testing | "test QuickBooks integration", "webhook validation", "OAuth 2.0 flow test", "Bill.com API test", "integration test", "contract test", "Polly retry test", "circuit breaker test" | Quality |
| **api-endpoint-testing-specialist** | REST API endpoint testing, Swagger validation, HTTP status codes, request/response validation, WebApplicationFactory patterns, xUnit integration testing | "test API endpoint", "API integration test", "test controller", "validate REST API", "test HTTP status codes", "Swagger validation", "OpenAPI testing", "WebApplicationFactory" | Quality |
| **authentication-testing-specialist** | JWT token testing, RBAC validation, session management, password security, authentication workflows | "test authentication", "JWT token", "role-based authorization", "test login", "password security", "session timeout" | Quality |
| **error-handling-specialist** | Exception handling patterns, error response formats, structured logging with Serilog, resilience patterns with Polly, Application Insights monitoring | "exception handling", "error logging", "Serilog configuration", "retry logic", "circuit breaker", "error tracking", "Application Insights" | Quality |
| **data-validation-specialist** | Input validation testing, SQL injection prevention, XSS protection, data sanitization, OWASP Top 10 compliance | "validation testing", "SQL injection", "XSS vulnerability", "security testing", "OWASP", "input validation", "ModelState" | Quality |
| **css-framework-specialist** | CSS framework (Bootstrap 3.x/4.x), Kendo UI theming, custom CSS architecture, responsive design, performance optimization | "CSS not applying", "layout broken", "Bootstrap customization", "Kendo theme", "responsive design", "mobile layout", "dark mode", "status badges" | Implementation |
| **client-side-validation-specialist** | Client-side form validation, jQuery Validation, unobtrusive validation, custom validation rules, remote validation, Telerik component validation | "client-side validation", "jQuery validation", "validation not triggering", "custom validation rule", "remote validation", "Telerik validation" | Quality |
| **frontend-performance-specialist** | Frontend performance optimization, Core Web Vitals, page load speed, JavaScript performance, CSS optimization, image optimization, lazy loading, caching strategies | "slow page load", "Core Web Vitals", "LCP", "FID", "CLS", "optimize images", "lazy loading", "bundle size", "performance monitoring" | Quality |
| **signalr-realtime-specialist** | SignalR real-time communication, WebSocket connections, hub methods, client notifications, Azure SignalR Service scaling, session expiry warnings | "SignalR connection", "real-time notifications", "WebSocket", "live updates", "broadcast to users", "Azure SignalR Service", "session expiry" | Implementation |

## Installation

### Step 1: Verify Agent Files

All agent files are located in:
```
C:\Users\Stephen Baltazar\apps\solomanager-dev-master\.claude\agents\
```

**Core Agent Files (Priority):**
- ✅ `efcore-migration-specialist.md`
- ✅ `dotnet-async-specialist.md`
- ✅ `sql-server-optimizer.md`
- ✅ `construction-domain-expert.md`
- ✅ `api-resilience-specialist.md`
- ✅ `telerik-ui-specialist.md`
- ✅ `frontend-performance-specialist.md` **[NEW]**
- ✅ `employee-management-specialist.md`
- ✅ `vehicle-fleet-specialist.md`
- ✅ `billcom-integration-specialist.md`
- ✅ `financial-reporting-specialist.md`
- ✅ `document-management-specialist.md`
- ✅ `subcontractor-management-specialist.md`
- ✅ `authentication-testing-specialist.md`
- ✅ `error-handling-specialist.md`
- ✅ `data-validation-specialist.md`
- ✅ `client-side-validation-specialist.md`
- ✅ `README.md` (this file)
- ... and 40+ more specialized agents

### Step 2: Activate Agents

Agents are **automatically discovered** by Claude Code from the `.claude/agents/` directory. No manual activation required.

### Step 3: Verify Agents Are Loaded

Run the following command in Claude Code to list all available agents:

```
/agents
```

You should see 15 new agents listed under "Project-Specific Agents":
- efcore-migration-specialist
- dotnet-async-specialist
- sql-server-optimizer
- construction-domain-expert
- api-resilience-specialist
- telerik-ui-specialist
- employee-management-specialist
- vehicle-fleet-specialist
- billcom-integration-specialist
- financial-reporting-specialist
- document-management-specialist
- subcontractor-management-specialist
- authentication-testing-specialist
- error-handling-specialist
- data-validation-specialist
- css-framework-specialist

## Usage Examples

### Example 1: Fix N+1 Query Problem

**User Request:**
```
The GetJobTickets endpoint is generating 100+ database queries. Fix the N+1 problem.
```

**Expected Behavior:**
- Claude automatically invokes `efcore-migration-specialist`
- Agent analyzes query patterns using EF Core logging
- Implements `.Include()` eager loading for related entities
- Verifies query count reduced to 1-2 queries

### Example 2: Convert Controller to Async

**User Request:**
```
Convert JobTicketController to use async/await instead of blocking calls.
```

**Expected Behavior:**
- Claude automatically invokes `dotnet-async-specialist`
- Agent scans for `.Result`, `.Wait()`, `.GetAwaiter().GetResult()` patterns
- Converts all methods to async `Task<IActionResult>`
- Adds `ConfigureAwait(false)` in repository layer
- Updates interface signatures with async alternatives

### Example 3: Optimize Slow Invoice Query

**User Request:**
```
The invoice search query takes 8 seconds. Optimize it.
```

**Expected Behavior:**
- Claude automatically invokes `sql-server-optimizer`
- Agent analyzes query execution plan
- Identifies missing indexes on foreign keys
- Creates covering indexes for search predicates
- Verifies query time reduced to <500ms

### Example 4: Validate Job Ticket Workflow

**User Request:**
```
Can we allow deleting job tickets that are already invoiced?
```

**Expected Behavior:**
- Claude automatically invokes `construction-domain-expert`
- Agent explains cascade delete rules and audit trail requirements
- Validates that deleting invoiced job tickets violates financial compliance
- Recommends soft delete with audit trail preservation
- Explains business impact and alternative approaches

### Example 5: Add Retry Logic to QuickBooks Integration

**User Request:**
```
QuickBooks sync is failing randomly with timeout errors. Add retry logic.
```

**Expected Behavior:**
- Claude automatically invokes `api-resilience-specialist`
- Agent implements Polly retry policy with exponential backoff
- Adds circuit breaker to prevent cascading failures
- Configures HttpClientFactory with resilience policies
- Adds idempotency keys for safe retries
- Implements health checks for monitoring

### Example 6: Optimize Telerik Grid Performance

**User Request:**
```
The Job Tickets grid is loading 10,000 rows and taking 15 seconds. Make it faster.
```

**Expected Behavior:**
- Claude automatically invokes `telerik-ui-specialist`
- Agent enables server-side paging, sorting, filtering
- Replaces custom binding with AutoMapper projections
- Implements AJAX DataSource with `[DataSourceRequest]`
- Verifies grid loads in <1 second

### Example 7: Employee Certification Expiration Alerts

**User Request:**
```
Set up automatic alerts for OSHA certifications expiring in the next 30 days.
```

**Expected Behavior:**
- Claude automatically invokes `employee-management-specialist`
- Agent creates Hangfire recurring job for daily certification checks
- Implements 30/60/90 day alert system with email notifications
- Creates renewal tasks in employee dashboard
- Flags non-compliant employees to restrict field assignments
- Provides compliance reporting for audit purposes

### Example 8: Vehicle Fleet DOT Compliance Tracking

**User Request:**
```
Implement DOT inspection tracking and prevent dispatching vehicles with expired inspections.
```

**Expected Behavior:**
- Claude automatically invokes `vehicle-fleet-specialist`
- Agent creates FleetInspectionRecords table for DOT annual inspections and DVIR tracking
- Implements pre-dispatch validation checking DOT inspection expiration dates
- Creates Hangfire recurring job for 30/60/90 day expiration alerts
- Blocks vehicle assignment if DOT inspection expired
- Creates compliance dashboard showing inspection status for all vehicles
- Implements mobile app integration for daily DVIR (Driver Vehicle Inspection Report) completion

### Example 9: Generate WIP Schedule for Month-End Close

**User Request:**
```
Generate the Work-in-Progress schedule for all active projects as of October 31, 2025.
```

**Expected Behavior:**
- Claude automatically invokes `financial-reporting-specialist`
- Agent calculates percentage-of-completion using cost-to-cost method
- Determines earned revenue based on % complete and contract value
- Compares earned revenue to billed-to-date amounts
- Classifies projects as underbilled (contract asset) or overbilled (contract liability)
- Generates WIP journal entries for month-end close
- Exports report to Excel with QuickBooks GL account mapping
- Provides reconciliation totals and audit trail

### Example 10: Bill.com Vendor Sync Authentication Issues

**User Request:**
```
The Bill.com vendor sync is failing with 401 Unauthorized errors. Fix the authentication.
```

**Expected Behavior:**
- Claude automatically invokes `billcom-integration-specialist`
- Agent diagnoses session ID expiration (30-minute timeout)
- Adds `BillComSessionIdCheck()` call before all API operations
- Implements automatic re-authentication on 401 errors
- Adds session refresh 5 minutes before expiration (proactive)
- Implements retry logic with new session ID after re-authentication
- Logs session lifecycle events for monitoring
- Verifies credentials in Settings table (Username, Password, OrganizationId, DeveloperKey)

### Example 10: Bill.com Three-Way Matching Validation

**User Request:**
```
Implement three-way matching for vendor bills (PO → Receipt → Invoice validation).
```

**Expected Behavior:**
- Claude automatically invokes `billcom-integration-specialist`
- Agent implements quantity validation (Invoice ≤ Receipt ≤ PO)
- Adds price variance detection (>10% triggers manager approval)
- Validates total amount variance (>10% requires CFO approval)
- Blocks bill creation if no matching receipt found
- Creates approval escalation workflow based on variance thresholds
- Logs all validation failures with specific variance details
- Generates variance report for accounting review

### Example 11: Subcontractor Insurance Compliance

**User Request:**
```
Block payment to subcontractor ABC Electric - their general liability insurance expired yesterday.
```

**Expected Behavior:**
- Claude automatically invokes `subcontractor-management-specialist`
- Agent checks insurance expiration dates in SubcontractorInsurance table
- Validates GL insurance expired (ExpirationDate <= today)
- Blocks all payments to subcontractor automatically
- Suspends subcontractor from active projects
- Sends urgent COI renewal request to subcontractor
- Alerts all project managers of active projects with this subcontractor
- Generates insurance compliance report showing deficiency
- Provides renewal workflow instructions

### Example 12: Lien Waiver Generation and Validation

**User Request:**
```
Generate conditional lien waiver for subcontractor invoice #SI-12345 ($50,000 progress payment).
```

**Expected Behavior:**
- Claude automatically invokes `subcontractor-management-specialist`
- Agent retrieves invoice details and project state (e.g., California requires notarization)
- Loads state-specific conditional lien waiver template
- Populates template with subcontractor, project, and invoice data
- Generates PDF document with proper legal language
- Creates SubcontractorLienWaiver database record (unsigned)
- Includes notarization section if required by state law
- Emails generated waiver to subcontractor for signature
- Validates waiver amount matches invoice amount ($50,000)
- Blocks payment until signed waiver uploaded

### Example 13: Retention Release Validation

**User Request:**
```
Release $25,000 retention for subcontractor XYZ Concrete on Project #123.
```

**Expected Behavior:**
- Claude automatically invokes `subcontractor-management-specialist`
- Agent validates all retention release requirements:
  - Substantial completion date recorded
  - Final completion date recorded (punchlist complete)
  - Final unconditional lien waiver received
  - No outstanding warranty claims
  - No outstanding backcharges
  - Contract balance paid (except retention)
- If requirements NOT met: Lists specific blocking issues and action items
- If requirements met: Processes retention release payment
- Creates retention release invoice
- Updates contract: RetentionHeld = $0, ContractStatus = "Complete"
- Sends payment confirmation to subcontractor

### Example 14: Authentication and Authorization Testing

**User Request:**
```
Write comprehensive tests for login authentication and role-based authorization for the JobTicketController.
```

**Expected Behavior:**
- Claude automatically invokes `authentication-testing-specialist`
- Agent creates JWT token generation and validation tests
- Implements login workflow tests (valid credentials, invalid password, inactive user, account lockout)
- Creates RBAC test matrix for JobTicketController endpoints
- Tests Admin role has full access to all endpoints
- Tests Supervisor role has team-level access only
- Tests Employee role has own-records-only access
- Tests Vendor and Customer roles have portal access only
- Validates 401 Unauthorized for missing/invalid tokens
- Validates 403 Forbidden for insufficient permissions
- Tests password security policies (strength, hashing, no plaintext storage)
- Tests session management (token expiration, concurrent logins, refresh tokens)
- Generates 100% code coverage for authentication and authorization logic

## Agent Capabilities

### EF Core Migration Specialist

**Tools:** Read, Write, Grep, Bash
**Expertise:**
- Generate and apply EF Core 6.0 migrations
- Create indexes for foreign keys and composite columns
- Detect and eliminate N+1 queries with `.Include()` eager loading
- Generate compiled models for faster startup (1-2 second improvement)
- Optimize DbContext configuration and connection pooling

**When to Use:**
- Database schema changes required
- Slow queries due to N+1 patterns
- Missing indexes on foreign keys
- Application startup slow due to model building

### .NET Async/Await Specialist

**Tools:** Read, Write, Edit, Grep, Bash
**Expertise:**
- Eliminate `.Result`, `.Wait()`, `.GetAwaiter().GetResult()` blocking calls
- Convert synchronous controllers to async `Task<IActionResult>`
- Implement `ConfigureAwait(false)` for non-UI contexts
- Optimize thread pool usage and prevent deadlocks
- Add cancellation token support for request cancellation

**When to Use:**
- Sync-over-async patterns detected
- Thread pool starvation under load
- Deadlock issues in async code
- Need to improve concurrent request capacity

### SQL Server Optimizer

**Tools:** Read, Write, Grep, Bash
**Expertise:**
- Analyze query execution plans for bottlenecks
- Create covering indexes to eliminate key lookups
- Rebuild fragmented indexes
- Optimize T-SQL queries and stored procedures
- Configure connection pooling for high concurrency

**When to Use:**
- Queries taking >2 seconds
- Missing index warnings from SQL Server DMVs
- Index fragmentation >30%
- Connection pool exhaustion errors

### Construction Domain Expert

**Tools:** Read, Grep
**Expertise:**
- Validate business logic for construction workflows
- Ensure compliance with OSHA, GAAP, prevailing wage regulations
- Explain job ticket approval hierarchies
- Validate equipment rental rate calculations
- Enforce financial period locking and audit trail requirements

**When to Use:**
- Questions about business workflows (job tickets, invoices, purchase orders)
- Validating code changes don't break business rules
- Understanding construction industry compliance requirements
- Data integrity validation (cascade deletes, status transitions)

### API Resilience Specialist

**Tools:** Read, Write, Edit, Grep, Bash
**Expertise:**
- Implement Polly retry policies with exponential backoff and jitter
- Configure circuit breakers to prevent cascading failures
- Add bulkhead isolation for resource exhaustion prevention
- Handle rate limiting (429 responses with Retry-After headers)
- Implement idempotency keys for safe retries

**When to Use:**
- QuickBooks, Bill.com, SendGrid integration failures
- Timeout errors from external APIs
- Rate limiting (429 Too Many Requests)
- Need to improve integration reliability

### Telerik UI Specialist

**Tools:** Read, Write, Edit, Grep, Bash
**Expertise:**
- Configure Telerik Grid with server-side paging, sorting, filtering
- Replace custom bindings with AutoMapper projections
- Optimize DropDownList with AJAX data sources and caching
- Implement client-side validation with Kendo Validator
- Excel/PDF export with custom formatting

**When to Use:**
- Telerik Grid performance issues (slow loading, large payloads)
- Need to replace ViewBag/ViewData with strongly-typed ViewModels
- DropDownList binding errors or performance issues
- Need to add client-side validation to forms

## Agent Execution Model

### Strategic Agents (Blue)
- **Agent:** efcore-migration-specialist
- **Execution:** Can run 4-5 in parallel
- **Tools:** Read, Write, Grep only (no heavy execution)
- **Purpose:** Planning, research, architecture

### Implementation Agents (Green/Purple)
- **Agents:** dotnet-async-specialist, api-resilience-specialist, telerik-ui-specialist
- **Execution:** 2-3 coordinated agents
- **Tools:** Read, Write, Edit, Bash, Grep, Glob
- **Purpose:** Code writing, feature implementation

### Quality Agents (Red)
- **Agent:** sql-server-optimizer
- **Execution:** ONE at a time (never parallel)
- **Tools:** All tools including heavy Bash
- **Purpose:** Testing, review, performance tuning

### Coordination Agents (Orange)
- **Agent:** construction-domain-expert
- **Execution:** Can run in parallel with others
- **Tools:** Read, Grep only (lightweight, no modifications)
- **Purpose:** Validation, orchestration, business logic verification

## Multi-Agent Workflows

### Workflow 1: Feature Development (Async + EF Core + Domain Validation)

**Scenario:** Implement new "Equipment Reservation" feature

**Agent Sequence:**
1. **construction-domain-expert** validates business requirements and workflow
2. **efcore-migration-specialist** creates database migration for reservation tables
3. **dotnet-async-specialist** implements async controller and repository methods
4. **sql-server-optimizer** creates indexes for reservation queries
5. **construction-domain-expert** validates implementation matches business rules

### Workflow 2: Performance Optimization (SQL + EF Core + Telerik)

**Scenario:** Optimize slow Job Tickets page (15 seconds → <1 second)

**Agent Sequence:**
1. **sql-server-optimizer** analyzes slow queries and creates missing indexes
2. **efcore-migration-specialist** fixes N+1 queries with eager loading
3. **telerik-ui-specialist** enables server-side grid operations
4. **dotnet-async-specialist** ensures async data loading throughout stack

### Workflow 3: Integration Reliability (Async + Resilience + Domain)

**Scenario:** Improve QuickBooks invoice sync reliability

**Agent Sequence:**
1. **construction-domain-expert** validates invoice sync business rules
2. **api-resilience-specialist** implements retry logic and circuit breakers
3. **dotnet-async-specialist** ensures async HTTP calls with cancellation tokens
4. **efcore-migration-specialist** creates audit table for sync tracking

## Troubleshooting

### Agents Not Listed in /agents Command

**Cause:** Agent files not in correct directory or invalid YAML format

**Fix:**
1. Verify files are in `.claude/agents/solomanager/`
2. Check YAML frontmatter has valid format:
   ```yaml
   ---
   name: agent-name
   description: Clear description
   tools: Read, Write, Grep, Bash
   model: sonnet
   color: blue
   field: backend
   expertise: expert
   ---
   ```
3. Ensure file extension is `.md` (not `.txt` or `.markdown`)

### Agent Not Auto-Invoked

**Cause:** Description doesn't match user request keywords

**Fix:**
- Use manual invocation: `"Use the [agent-name] agent to [task]"`
- Example: `"Use the efcore-migration-specialist agent to fix N+1 queries in JobTicketRepo"`

### Agent Returns Generic Response

**Cause:** Agent lacks domain-specific context

**Fix:**
- Agent files include extensive SoloManager-specific examples
- If agent needs more context, manually provide:
  ```
  Use the construction-domain-expert agent. Context: Job ticket workflow in SoloManager requires Project Manager approval for tickets >$5,000.
  ```

## Success Metrics

After implementing agent recommendations, expect:

**Performance:**
- ✅ Grid load times: 8-10 seconds → <1 second (8-10x improvement)
- ✅ Concurrent request capacity: 20 req/sec → 80-100 req/sec (4-5x improvement)
- ✅ Query response time: >2 seconds → <500ms (4x improvement)

**Code Quality:**
- ✅ 100% elimination of `.Result` and `.Wait()` blocking calls
- ✅ 100% of foreign keys have supporting indexes
- ✅ Zero N+1 query patterns in production code
- ✅ 100% of grids use server-side operations

**Reliability:**
- ✅ Integration success rate: >99% (with retries)
- ✅ Circuit breaker opens: <5 times per week
- ✅ Zero data loss incidents from integration failures

**Business Logic:**
- ✅ 100% business rule preservation during technical changes
- ✅ Zero invalid state transitions in workflows
- ✅ Complete audit trail for financial transactions

## Additional Resources

### Documentation
- **Global Agents:** `~/.claude/agents/README.md` (universal agents for all projects)
- **MCP Tools:** `~/.claude/docs/mcp/MCP_TOOLS.md` (database, code analysis, browser automation)
- **Skills Library:** `~/.claude/docs/skills-guide.md` (testing patterns, async programming, API design)

### SoloManager-Specific Docs
- **Project CLAUDE.md:** `C:\Users\Stephen Baltazar\apps\solomanager-dev-master\CLAUDE.md`
- **Architecture Overview:** See CLAUDE.md section "Solution Architecture"
- **Database Schema:** See CLAUDE.md section "Database Configuration"

### Support
- **Agent Issues:** Check agent YAML frontmatter format, ensure files in correct directory
- **Performance Issues:** Use `sql-server-optimizer` agent to analyze queries
- **Integration Issues:** Use `api-resilience-specialist` agent to add retry logic

### Authentication Testing Specialist

**Tools:** Read, Write, Grep, Bash, mcp__mssql__read_data, mcp__mssql__describe_table
**Expertise:**
- JWT token generation, validation, and security testing
- Role-based authorization (RBAC) test matrix creation
- Login workflow testing (valid credentials, invalid password, account lockout)
- Password security testing (strength validation, hashing, no plaintext)
- Session management testing (token expiration, concurrent logins, refresh tokens)
- Authorization endpoint testing (401 Unauthorized, 403 Forbidden)
- Security best practices validation (OWASP authentication checklist)

**When to Use:**
- Creating authentication test suites for API endpoints
- Testing JWT token generation and validation logic
- Validating role-based access control implementation
- Testing password security policies and enforcement
- Verifying session management and timeout behavior
- Security testing for authentication vulnerabilities

### Vehicle Fleet Management Specialist

**Tools:** Read, Write, Grep, Bash, mcp__mssql__read_data, mcp__mssql__describe_table
**Expertise:**
- Commercial vehicle fleet operations and dispatch workflows
- DOT compliance (annual inspections, DVIR, driver qualification files)
- Preventive maintenance scheduling based on mileage/time/engine hours
- Driver certification tracking (CDL classes, endorsements, DOT physicals)
- Fuel cost allocation to job tickets with mileage-based or actual consumption
- Fleet utilization reporting and Total Cost of Ownership (TCO) analysis

**When to Use:**
- Vehicle assignment conflicts or availability questions
- DOT inspection tracking and compliance alerts
- Preventive maintenance scheduling automation
- Driver qualification validation (CDL requirements for vehicle types)
- Fuel tracking and cost allocation to projects
- Fleet utilization optimization and reporting

### CSS Framework Specialist

**Tools:** Read, Write, Edit, Grep, Bash
**Expertise:**
- Bootstrap 3.x/4.x framework (grid system, components, utilities, responsive design)
- Kendo UI (Telerik) theming and customization (Grid, DropDownList, DatePicker, buttons)
- Custom CSS architecture and utility class systems (BEM methodology, SMACSS)
- CSS layout techniques (CSS Grid, Flexbox, positioning patterns)
- Theming and branding (CSS variables, color palette, dark mode, typography system)
- CSS performance optimization (bundling, minification, critical CSS, GPU acceleration)
- Responsive design (mobile-first approach, media queries, breakpoints)
- SoloManager-specific styling patterns (dashboard cards, navigation sidebar, forms, status badges)

**When to Use:**
- CSS not applying or being overridden by other styles
- Layout breaks on mobile devices (horizontal scrolling, overlapping elements)
- Bootstrap customization not working as expected
- Kendo UI (Telerik) component styling issues or theme conflicts
- Responsive design problems (need media queries, breakpoints, fluid layouts)
- CSS performance issues (large bundle size, slow page load)
- Theming and branding (implement dark mode, custom color palette, typography)
- Need to create reusable CSS components following best practices

---

**Last Updated:** 2025-11-18
**Agent Count:** 56+ project-specific agents
**Total File Size:** ~1050KB (comprehensive documentation)
**Maintained By:** Claude Code Agent Factory Guide

## Next Steps

1. **Test Each Agent:**
   - Run `/agents` to verify all 14 agents are loaded
   - Try example requests for each agent (see "Usage Examples" section)

2. **Monitor Performance:**
   - Track grid load times, query response times, concurrent capacity
   - Measure before/after metrics for optimizations

3. **Iterate & Improve:**
   - Update agent descriptions if auto-invocation misses cases
   - Add more SoloManager-specific examples to agent files
   - Create custom workflows for common tasks

4. **Share with Team:**
   - Commit `.claude/agents/solomanager/` to Git repository
   - Document agent usage in team wiki
   - Train team members on manual agent invocation

**These agents are ready to use immediately. Start optimizing SoloManager today!**
