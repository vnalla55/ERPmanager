# SoloManager Custom Claude Code Agents

**Project-Specific Agents for SoloManager Construction Management System**

This directory contains 6 specialized Claude Code agents designed specifically for SoloManager's .NET Core 3.1 codebase. These agents were created based on Phase 4 resource gap analysis identifying critical skill gaps in Entity Framework Core, async/await patterns, SQL Server optimization, construction domain expertise, API resilience, and Telerik UI optimization.

## Agent Overview

| Agent | Purpose | Activation Keywords | Agent Type |
|-------|---------|---------------------|-----------|
| **efcore-migration-specialist** | EF Core 6.0 migrations, N+1 query optimization, index strategies | "database migration", "N+1 query", "create index" | Strategic |
| **dotnet-async-specialist** | Eliminate sync-over-async, convert to async/await, thread pool optimization | "convert to async", ".Result", ".Wait()", "sync-over-async" | Implementation |
| **sql-server-optimizer** | SQL Server performance tuning, index management, query optimization | "slow query", "missing index", "optimize database" | Quality |
| **construction-domain-expert** | Business logic validation, workflow compliance, industry regulations | "job ticket workflow", "business rules", "approval process" | Coordination |
| **api-resilience-specialist** | Retry logic, circuit breakers, fault tolerance for external APIs | "QuickBooks error", "Bill.com timeout", "add retry logic" | Implementation |
| **telerik-ui-specialist** | Telerik UI optimization, AutoMapper integration, grid performance | "Telerik Grid slow", "replace custom bindings", "optimize dropdown" | Implementation |

## Installation

### Step 1: Verify Agent Files

All 6 agent files are located in:
```
C:\Users\Stephen Baltazar\apps\solomanager-dev-master\.claude\agents\solomanager\
```

Files:
- ✅ `efcore-migration-specialist.md`
- ✅ `dotnet-async-specialist.md`
- ✅ `sql-server-optimizer.md`
- ✅ `construction-domain-expert.md`
- ✅ `api-resilience-specialist.md`
- ✅ `telerik-ui-specialist.md`
- ✅ `README.md` (this file)

### Step 2: Activate Agents

Agents are **automatically discovered** by Claude Code from the `.claude/agents/` directory. No manual activation required.

### Step 3: Verify Agents Are Loaded

Run the following command in Claude Code to list all available agents:

```
/agents
```

You should see 6 new agents listed under "Project-Specific Agents":
- efcore-migration-specialist
- dotnet-async-specialist
- sql-server-optimizer
- construction-domain-expert
- api-resilience-specialist
- telerik-ui-specialist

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

---

**Last Updated:** 2025-11-13
**Agent Count:** 6 project-specific agents
**Total File Size:** ~350KB (comprehensive documentation)
**Maintained By:** Claude Code Agent Factory Guide

## Next Steps

1. **Test Each Agent:**
   - Run `/agents` to verify all 6 agents are loaded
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
