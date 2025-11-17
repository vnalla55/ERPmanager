# Agent Selection Guide - Decision Tree

**🎯 Goal:** Choose the right agent in <30 seconds
**📅 Last Updated:** 2025-11-17

---

## Quick Decision Tree

```
START: What are you trying to do?
│
├─ Construction business logic? ────────→ construction-domain-expert
├─ Database query slow (>2s)? ──────────→ sql-server-optimizer
├─ Database migration needed? ──────────→ efcore-migration-specialist
├─ Async/await error (.Result/.Wait())? → dotnet-async-specialist
├─ External API failing? ───────────────→ api-resilience-specialist
├─ Telerik UI issue? ───────────────────→ telerik-ui-specialist
├─ MVC routing problem? ────────────────→ aspnet-mvc-specialist
├─ Background job issue? ───────────────→ hangfire-specialist
├─ .NET 6 DI/middleware? ───────────────→ dotnet-core-specialist
│
├─ Writing tests (TDD)? ────────────────→ tdd-specialist (global)
├─ Security audit needed? ──────────────→ security-auditor (global)
├─ Multi-day bug investigation? ────────→ debugging-expert (global)
├─ Git/PR workflow? ────────────────────→ git-workflow-manager (global)
│
└─ Not sure? ───────────────────────────→ Read sections below
```

---

## Rule #1: Project Agents ALWAYS Win

**🚨 CRITICAL: Always check project-specific agents FIRST before using global agents.**

### Why?
- Project agents know SoloManager's business rules
- Project agents understand the database schema
- Project agents are familiar with custom APIs and integrations
- Global agents provide generic solutions that may not fit

### Example:

```
❌ WRONG: "Use the debugging-expert agent to fix this invoice calculation bug"
✅ CORRECT: "Use the construction-domain-expert agent to fix this invoice calculation bug"

Why? construction-domain-expert knows:
- Invoice approval workflows
- Equipment rental pricing rules
- Project billing cycles
- Change order calculation logic

debugging-expert only knows:
- Generic debugging patterns
- Common code anti-patterns
- No SoloManager domain knowledge
```

---

## Project Agents (SoloManager-Specific)

### construction-domain-expert

**Use When:**
- Validating business logic (invoice calculations, job tickets, equipment rental)
- Understanding workflows (approval processes, change orders, time tracking)
- Compliance questions (construction industry regulations, safety requirements)
- Feature planning (what's the standard process for X in construction management?)

**Example Tasks:**
```
✅ "Validate this invoice calculation formula against SoloManager's business rules"
✅ "Explain the job ticket approval workflow for this project"
✅ "What's the correct way to handle equipment rental returns?"
✅ "How should change orders be calculated for T&M projects?"
```

**Don't Use For:**
- Generic programming questions
- Database schema changes (use efcore-migration-specialist)
- Code optimization (use appropriate specialist)

---

### efcore-migration-specialist

**Use When:**
- Creating database migrations (adding/removing columns, tables, indexes)
- Fixing N+1 query problems (`.Include()`, `.ThenInclude()`)
- EF Core configuration issues (relationships, navigation properties)
- Performance problems with LINQ queries

**Example Tasks:**
```
✅ "Create a migration to add EmailVerified column to Users table"
✅ "Fix this N+1 query that's loading all projects individually"
✅ "Configure many-to-many relationship between Projects and Employees"
✅ "Why is this LINQ query generating 100+ SQL queries?"
```

**Don't Use For:**
- Raw SQL optimization (use sql-server-optimizer)
- Business logic validation (use construction-domain-expert)
- API design (use aspnet-mvc-specialist)

---

### dotnet-async-specialist

**Use When:**
- Converting synchronous code to async/await
- Eliminating `.Result`, `.Wait()`, `.GetAwaiter().GetResult()`
- Fixing deadlocks or thread pool exhaustion
- Improving API response times through better async patterns

**Example Tasks:**
```
✅ "Convert this repository to use async/await instead of .Result"
✅ "Why is this async method causing a deadlock?"
✅ "Replace all .Wait() calls with proper await"
✅ "Improve API concurrency by fixing sync-over-async patterns"
```

**Don't Use For:**
- Background job scheduling (use hangfire-specialist)
- Database migration (use efcore-migration-specialist)
- General debugging (use debugging-expert)

---

### sql-server-optimizer

**Use When:**
- Queries taking >2 seconds to execute
- Analyzing SQL Server execution plans
- Adding indexes to improve performance
- Optimizing complex T-SQL stored procedures

**Example Tasks:**
```
✅ "This invoice query is taking 8 seconds, optimize it"
✅ "Analyze the execution plan for this report query"
✅ "What indexes should I add to speed up project search?"
✅ "Optimize this stored procedure that aggregates equipment usage"
```

**Don't Use For:**
- EF Core LINQ queries (use efcore-migration-specialist)
- Schema changes (use efcore-migration-specialist)
- Business logic validation (use construction-domain-expert)

---

### api-resilience-specialist

**Use When:**
- QuickBooks API integration failing
- Bill.com API returning errors
- Need retry logic for external APIs
- Implementing circuit breakers or fault tolerance

**Example Tasks:**
```
✅ "Add retry logic to QuickBooks invoice sync with exponential backoff"
✅ "Implement circuit breaker for Bill.com API calls"
✅ "Handle transient failures in SendGrid email sending"
✅ "Why is the QuickBooks integration timing out?"
```

**Don't Use For:**
- Internal API design (use aspnet-mvc-specialist)
- Database connections (use sql-server-optimizer)
- Background job retry logic (use hangfire-specialist)

---

### telerik-ui-specialist

**Use When:**
- Optimizing Telerik Grid performance (server-side paging, filtering)
- Replacing custom model bindings with AutoMapper
- Debugging Telerik component issues (DropDownList, DatePicker, etc.)
- Implementing Telerik best practices

**Example Tasks:**
```
✅ "Replace this custom DropDownList binding with AutoMapper"
✅ "Implement server-side paging for this Telerik Grid with 10,000+ rows"
✅ "Why is the Telerik DatePicker not binding to the model?"
✅ "Optimize this Grid to use deferred loading"
```

**Don't Use For:**
- Non-Telerik UI components (use aspnet-mvc-specialist)
- Backend API optimization (use other specialists)
- Business logic (use construction-domain-expert)

---

### aspnet-mvc-specialist

**Use When:**
- MVC routing issues (404 errors, route conflicts)
- Controller design patterns (action filters, model binding)
- View rendering problems (Razor syntax, partial views)
- MVC-specific conventions and best practices

**Example Tasks:**
```
✅ "Fix this route conflict between /projects/{id} and /projects/new"
✅ "Create an action filter for logging all API requests"
✅ "Why is model binding failing for this complex object?"
✅ "Implement proper error handling in MVC controllers"
```

**Don't Use For:**
- Telerik components (use telerik-ui-specialist)
- Background jobs (use hangfire-specialist)
- Database queries (use efcore-migration-specialist or sql-server-optimizer)

---

### hangfire-specialist

**Use When:**
- Configuring background jobs or recurring tasks
- Debugging job failures or stuck jobs
- Implementing retry policies for failed jobs
- Monitoring Hangfire dashboard issues

**Example Tasks:**
```
✅ "Create a recurring job to sync QuickBooks invoices every night at 2am"
✅ "Why is this job retrying infinitely?"
✅ "Implement exponential backoff for failed email jobs"
✅ "Configure Hangfire to use separate database schema"
```

**Don't Use For:**
- Real-time processing (use SignalR or immediate execution)
- Scheduled tasks outside Hangfire (use Task.Delay patterns)
- API retry logic (use api-resilience-specialist)

---

### dotnet-core-specialist

**Use When:**
- Dependency injection configuration (Startup.cs, Program.cs)
- Middleware pipeline issues
- .NET 6 migration questions
- Service lifetime issues (Scoped vs Singleton vs Transient)

**Example Tasks:**
```
✅ "Register all repositories using convention-based DI instead of manual AddScoped"
✅ "Why is my scoped service being created multiple times per request?"
✅ "Add custom middleware to log all incoming requests"
✅ "Migrate this .NET Core 3.1 code to .NET 6"
```

**Don't Use For:**
- Async/await patterns (use dotnet-async-specialist)
- Database configuration (use efcore-migration-specialist)
- Specific framework features (use specialized agents)

---

## Global Agents (Universal Patterns)

**Use these when project agents don't cover the task:**

### tdd-specialist (Test-Driven Development)

**Use When:**
- Enforcing RED-GREEN-REFACTOR cycle
- Writing tests BEFORE implementation
- Test coverage below 95%
- Need testing strategy for new feature

**Example Tasks:**
```
✅ "Write tests for this invoice calculation before implementing it"
✅ "Create test plan for new equipment rental feature"
✅ "Refactor this code while keeping all tests passing"
```

---

### security-auditor

**Use When:**
- Security vulnerabilities found (SQL injection, XSS, etc.)
- OWASP Top 10 compliance check needed
- Credential management issues
- Pre-commit security scan

**Example Tasks:**
```
✅ "Audit this controller for SQL injection vulnerabilities"
✅ "Check if JWT secret is properly secured"
✅ "Scan codebase for hardcoded credentials"
```

---

### debugging-expert

**Use When:**
- Multi-day bugs with unclear root cause
- Need systematic 7-Phase Investigation Protocol
- Complex error that requires [DEBUGGER:] evidence gathering
- Project agents can't solve the issue

**Example Tasks:**
```
✅ "Investigate this 500 error that only happens in production"
✅ "Debug why this feature works locally but fails in staging"
✅ "Find root cause of this intermittent timeout error"
```

**⚠️ Important:** Use construction-domain-expert FIRST for business logic bugs!

---

### code-reviewer

**Use When:**
- Pre-commit quality check needed
- Code review before PR submission
- Enforce code standards and conventions
- Check for anti-patterns

**Example Tasks:**
```
✅ "Review this code before I commit"
✅ "Check for code quality issues in these changes"
✅ "Verify naming conventions and formatting"
```

---

### performance-engineer

**Use When:**
- Application-wide performance profiling
- Memory leak investigation
- CPU usage optimization
- Not database-specific (use sql-server-optimizer for DB)

**Example Tasks:**
```
✅ "Profile memory usage of this API endpoint"
✅ "Why is CPU usage spiking to 100%?"
✅ "Optimize memory allocation in this loop"
```

---

### git-workflow-manager

**Use When:**
- Branch strategy questions
- PR management and merge conflicts
- Commit message conventions
- Git workflow automation

**Example Tasks:**
```
✅ "Help me resolve this merge conflict"
✅ "Create a PR with proper commit message format"
✅ "Set up pre-commit hooks for linting"
```

---

## Common Mistakes

### ❌ Mistake #1: Using Global Agent for Domain Logic

**Wrong:**
```
"Use debugging-expert to validate this equipment rental calculation"
```

**Right:**
```
"Use construction-domain-expert to validate this equipment rental calculation"
```

**Why?** construction-domain-expert knows the business rules, debugging-expert doesn't.

---

### ❌ Mistake #2: Using Wrong Specialist for Database Issues

**Wrong:**
```
"Use sql-server-optimizer to add a new column to Users table"
```

**Right:**
```
"Use efcore-migration-specialist to add a new column to Users table"
```

**Why?** Schema changes need EF Core migrations, not SQL optimization.

---

### ❌ Mistake #3: Not Checking Project Agents First

**Wrong:**
```
"Use security-auditor to check if this invoice total is calculated correctly"
```

**Right:**
```
"Use construction-domain-expert to validate invoice calculation logic"
```

**Why?** This is a business logic question, not a security question.

---

## Agent Invocation Syntax

**Correct Ways to Invoke:**

```
# Method 1: Direct request
"Use the construction-domain-expert agent to validate this workflow"

# Method 2: Task delegation
"Ask the sql-server-optimizer agent to analyze this query"

# Method 3: Problem-specific
"Have the api-resilience-specialist add retry logic for QuickBooks"
```

**Incorrect Ways:**

```
❌ "Run construction-domain-expert"  # Not clear what task
❌ "@construction-domain-expert"     # Wrong syntax
❌ "/construction-domain-expert"     # This is for slash commands
```

---

## Quick Reference Table

| Task Type | Project Agent | Global Fallback |
|-----------|---------------|-----------------|
| Business logic validation | construction-domain-expert | ❌ None (always use project agent) |
| Database migration | efcore-migration-specialist | ❌ None |
| Slow SQL query | sql-server-optimizer | ❌ None |
| Async/await conversion | dotnet-async-specialist | ❌ None |
| External API failure | api-resilience-specialist | ❌ None |
| Telerik UI issue | telerik-ui-specialist | ❌ None |
| MVC routing | aspnet-mvc-specialist | ❌ None |
| Background job | hangfire-specialist | ❌ None |
| .NET 6 DI/middleware | dotnet-core-specialist | ❌ None |
| Test-driven development | ❌ None | tdd-specialist |
| Security audit | ❌ None | security-auditor |
| Complex debugging | ❌ None | debugging-expert |
| Code review | ❌ None | code-reviewer |
| Performance profiling | ❌ None | performance-engineer |
| Git workflow | ❌ None | git-workflow-manager |

---

## Still Not Sure Which Agent?

**Ask yourself:**

1. **Is this about SoloManager's business domain?** → construction-domain-expert
2. **Is this about database schema/migrations?** → efcore-migration-specialist
3. **Is this about slow queries?** → sql-server-optimizer
4. **Is this about async/await?** → dotnet-async-specialist
5. **Is this about external API reliability?** → api-resilience-specialist
6. **Is this about Telerik components?** → telerik-ui-specialist
7. **Is this about MVC patterns?** → aspnet-mvc-specialist
8. **Is this about background jobs?** → hangfire-specialist
9. **Is this about .NET 6 configuration?** → dotnet-core-specialist
10. **None of the above?** → Check global agents (tdd-specialist, security-auditor, etc.)

---

**Pro Tip:** When in doubt, start with construction-domain-expert for anything related to SoloManager's core features. They can redirect you to the right specialist if needed.

---

**See Also:**
- [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) - Complete agent list
- [Error-Specialist Mapping](../specialists/error-specialist-mapping.md) - Auto-invocation rules
- [PLUGIN_SETUP_GUIDE.md](./PLUGIN_SETUP_GUIDE.md) - Initial setup

**Maintained By:** Stephen Baltazar
**Last Updated:** 2025-11-17
