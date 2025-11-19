# SoloManager Codebase Guide

---

## QUICK NAVIGATION

**Critical:** [Database Verification](#-database-verification-protocol-mandatory---no-exceptions) 🔒 | [Agent Selection Protocol](#-agent-selection-protocol-mandatory---strict-priority-order) ⚡ | [Deletion Protocol](docs/protocols/deletion-protocol.md) ⚠️ | [Execution Protocols](docs/protocols/execution-protocols.md) | [Verification Workflow](docs/protocols/verification-workflow.md)

**Guides:** [.NET 6 Migration](docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md) | [Before You Code](#development-guidelines) | [Testing Standards](#testing-approach) | [Troubleshooting](docs/troubleshooting.md)

**Technical:** [Solution Architecture](#solution-architecture) | [Database Configuration](#database-configuration) | [Repository Pattern](#repository-pattern-implementation) | [Authentication Flow](#authentication-flow)

**.NET Architecture:** [Dependency Injection](#repository-pattern-implementation) | [Entity Framework](#data-access-patterns) | [JWT Authentication](#authentication-flow) | [Hangfire Jobs](#background-jobs)

**Construction Domain:** [Business Domains](docs/architecture/business-domains.md) | [Future Roadmap](docs/roadmap.md)

**UI/Frontend:** [Telerik UI](#key-technology-stack) | [MVC Architecture](#web-layer-rogueweb) | [SignalR](#web-layer-rogueweb)

**Integrations:** [QuickBooks](#quickbooks) | [Bill.com](#bill-com) | [Azure Services](#azure-services) | [SendGrid](#sendgrid)

**Agents & Specialists:** [Project Agents](#project-specific-agents-solomanager) | [Error-Specialist Mapping](docs/specialists/error-specialist-mapping.md)

---

## CRITICAL CONSTRAINTS (MANDATORY)

### 1. Repository Pattern Architecture

**STRICT:** All data access through `IRepository<T>` interfaces, business logic in service layer

**Pattern:** Controllers → Validate input → Call service → Return result | Services → Business logic, RBAC, data access

**Anti-Pattern:** Direct DbContext usage in controllers, business logic in controllers

### 2. Entity Framework Core Best Practices

**ALWAYS:**
- Async/await for all database operations (`ToListAsync()`, `FirstOrDefaultAsync()`)
- Parameterized queries (EF Core does this automatically)
- `.AsNoTracking()` for read-only queries
- Explicit transactions for multi-step operations

**NEVER:**
- Sync-over-async patterns (`.Result`, `.Wait()`)
- `ToList().FirstOrDefault()` (use `FirstOrDefaultAsync()` directly)
- Hard deletes (use soft delete with `IsActive` flag)

### 3. Dependency Injection

**Registration:** All repositories, services, helpers in `Startup.cs` using `services.AddScoped<I, T>()`

**Lifetime:**
- `AddScoped`: Per-request (repositories, DbContext)
- `AddSingleton`: Application lifetime (configuration, caching)
- `AddTransient`: Per-use (helpers, utilities)

### 4. Authentication & Authorization

**JWT Bearer:** All API endpoints require valid JWT token unless explicitly marked `[AllowAnonymous]`

**RBAC:** Role-based authorization at TWO levels:
- Middleware: `[Authorize(Roles = "Admin,Supervisor")]` on controllers/actions
- Service: Data filtering (Admin=all, Supervisor=team, Employee=own records)

### 5. Hangfire Background Jobs

**Configuration:** All recurring jobs registered in `Startup.cs`

**Best Practices:**
- Idempotent job implementations (safe to retry)
- Transaction-wrapped operations
- Proper error handling and logging
- Dashboard monitoring at `/hangfire`

### 6. Database Migrations

**Order:** Migration → Test locally → Deploy to staging → Verify → Deploy to production

**Rules:**
- NEVER edit existing migration files
- ALWAYS create new migration for schema changes
- Test rollback scenarios
- Backup database before applying migrations

---

## 🔒 DATABASE VERIFICATION PROTOCOL (MANDATORY - NO EXCEPTIONS)

**🛑 CRITICAL: ALWAYS verify database connection before ANY database operation.**

### Mandatory Database Identity

**ONLY ALLOWED DATABASE:** `SoloManager_Dev`

**Connection Details:**
- **Server**: `4.151.208.93,1433`
- **Database**: `SoloManager_Dev`
- **Authentication**: SQL Server authentication with dedicated service accounts
- **Schemas**: `dbo` (368 tables), `Scheduler` (11 Hangfire tables)

### Pre-Operation Verification (REQUIRED)

**BEFORE any database operation, you MUST:**

1. **Verify database name** using MCP tool:
   ```
   mssql: list_table → Confirms connection to SoloManager_Dev
   ```

2. **Check response includes expected tables**:
   - Core tables: Users, Projects, JobTickets, Invoices, PurchaseOrders
   - Scheduler tables: Scheduler.Job, Scheduler.JobQueue
   - Total: 379 tables (368 dbo + 11 Scheduler)

3. **If verification fails**:
   - ❌ STOP immediately
   - 🚨 Alert user: "Database verification failed - not connected to SoloManager_Dev"
   - ⚠️ DO NOT proceed with any database operations
   - 🔧 Wait for user to resolve connection issues

### Automatic Verification Workflow

**For EVERY database operation session:**

```
STEP 1: First database interaction
  └─ Run: mssql: list_table (no parameters)

STEP 2: Verify response
  └─ Check: Tables include "dbo.User", "dbo.Project", "Scheduler.Job"
  └─ Check: Total tables ≈ 379

STEP 3: Proceed with operations
  └─ If verified ✅ → Continue with database work
  └─ If failed ❌ → STOP and alert user
```

### Session Verification Rules

**When to verify:**
- ✅ At start of EVERY new conversation/session
- ✅ Before ANY schema modification (migrations, table changes)
- ✅ Before ANY bulk data operations (inserts, updates, deletes)
- ✅ After any error suggesting wrong database connection
- ✅ When user explicitly requests verification

**When verification can be skipped:**
- ✅ Subsequent queries in SAME session after initial verification
- ✅ Read-only queries after successful verification
- ❌ NEVER skip for destructive operations (DROP, DELETE, TRUNCATE)

### Error Detection

**Signs of wrong database:**
- Missing expected tables (Users, Projects, JobTickets)
- Unexpected schema structure
- Different table count (not ~379 tables)
- Missing Scheduler schema
- Connection errors or timeouts

**Immediate actions:**
1. 🛑 STOP all operations
2. 🚨 Alert user with specific error details
3. 📋 Log what was attempted
4. ⏳ Wait for user to confirm connection fixed
5. 🔄 Re-verify before resuming

### Verification Response Format

**On successful verification:**
```markdown
✅ **Database Verified**: Connected to SoloManager_Dev
- Server: 4.151.208.93,1433
- Tables: 379 (368 dbo + 11 Scheduler)
- Core tables present: Users, Projects, JobTickets, Invoices
- Status: Ready for operations
```

**On failed verification:**
```markdown
❌ **Database Verification FAILED**
- Expected: SoloManager_Dev
- Found: [database name or "UNKNOWN"]
- Issue: [specific problem - missing tables, wrong count, etc.]
- Action: ALL database operations BLOCKED until resolved
- User: Please verify connection configuration in .mcp.json
```

### Integration with Other Protocols

**Verification is FIRST step before:**
- Deletion/Drop Protocol (docs/protocols/deletion-protocol.md)
- Database migrations (efcore-migration-specialist)
- Schema changes (sql-server-optimizer)
- Bulk data operations
- Production deployments

**Why This Matters:**
- Prevents accidental operations on wrong database
- Protects production data from dev operations
- Ensures MCP configuration is correct
- Provides audit trail of database interactions
- Maintains data integrity across environments

**REMEMBER: When in doubt about database connection, VERIFY. Never assume you're connected to the right database.**

---

## ⚡ AGENT SELECTION PROTOCOL (MANDATORY - STRICT PRIORITY ORDER)

**CRITICAL RULE: Always use specialists for review, search, analysis, and debugging tasks. NEVER use main agent for these operations.**

### Selection Hierarchy (STRICT ORDER)

```
1. PROJECT-SPECIFIC AGENTS (FIRST PRIORITY)
   ↓ If none exist for task domain
2. GLOBAL AGENTS (SECOND PRIORITY)
   ↓ If none exist for task domain
3. RECOMMEND NEW SPECIALIST (CREATE GAP ANALYSIS)
   ↓ Never proceed without specialist
4. ASK USER FOR APPROVAL
```

### Step-by-Step Selection Process

**STEP 1: Identify Task Type**
- Review/Analysis → USE SPECIALIST (never main agent)
- Search/Grep/Pattern Finding → USE SPECIALIST (never main agent)
- Debugging/Root Cause → USE SPECIALIST (never main agent)
- Code Quality Check → USE SPECIALIST (never main agent)
- Simple read/write file → Main agent OK
- Direct MCP tool usage → Main agent OK

**STEP 2: Check Project-Specific Agents First**
```
Does SoloManager have a specialist for this domain?
  ✅ YES → Use project-specific agent
  ❌ NO  → Continue to Step 3
```

**Available Project Agents:**
- `construction-domain-expert` - Business logic, workflows, compliance
- `efcore-migration-specialist` - Database migrations, N+1, indexing
- `dotnet-async-specialist` - Async/await, .Result/.Wait() fixes
- `sql-server-optimizer` - Query performance, indexes
- `api-resilience-specialist` - External API integrations
- `telerik-ui-specialist` - Telerik Grid/UI optimization
- `aspnet-mvc-specialist` - MVC patterns, routing
- `hangfire-specialist` - Background jobs, scheduling
- `dotnet-core-specialist` - .NET 6 patterns, DI

**STEP 3: Check Global Agents (Fallback)**
```
Does global library have matching specialist?
  ✅ YES → Use global agent
  ❌ NO  → Continue to Step 4
```

**Common Global Agents:**
- `debugging-expert` - General debugging (7-Phase Investigation)
- `security-auditor` - OWASP, vulnerabilities
- `performance-engineer` - Profiling, optimization
- `test-automator` - Test generation
- `code-reviewer` - Code quality checks
- `tdd-specialist` - Test-Driven Development

**STEP 4: No Matching Specialist (GAP IDENTIFIED)**
```markdown
🚨 SPECIALIST GAP IDENTIFIED

**Task:** [Description of what user asked for]

**Current Coverage:**
- ✅ Available: [List existing specialists that partially cover this]
- ❌ Missing: [Specific domain expertise needed]

**Recommended New Specialist:**
- **Name:** `[domain-name]-specialist`
- **Purpose:** [What this specialist would handle]
- **Example Tasks:** [3-5 example use cases]
- **Tools Needed:** [MCP tools, skills, access required]

**Temporary Solution:**
- Use combination of: [List 2-3 existing specialists]
- Limitations: [What won't be covered optimally]

**User Decision Required:**
1. Proceed with temporary solution (sub-optimal)
2. Create new specialist agent first (optimal)
3. Adjust task scope to match existing specialists
```

### Specialist Usage Rules

**✅ ALWAYS USE SPECIALISTS FOR:**
- Code review and analysis
- Error debugging and root cause investigation
- Pattern searching across codebase
- Architecture validation
- Performance analysis
- Security audits
- Database query optimization
- Business logic validation
- Test coverage analysis
- Documentation quality review

**✅ MAIN AGENT REQUIRED FOR:**
- **Direct MCP tool calls** (mssql, filesystem, playwright, etc.)
- **Database verification** (query tables, check columns, verify schema)
- **File system operations** (read/write files, search patterns)
- **Orchestrating multi-specialist workflows**
- **Presenting consolidated reports**
- **User interaction and approval requests**
- **Simple read/write operations** that don't require analysis

**⚠️ WORKFLOW: Main Agent → Specialists → Main Agent**
```
STEP 1: Main Agent uses MCP tools to gather facts
  └─ Query database, read files, check schema

STEP 2: Deploy specialists to analyze findings
  └─ 8 project specialists review backend, frontend, API, code

STEP 3: Main Agent uses MCP tools to verify specialist recommendations
  └─ Query database to confirm, check file system, validate schema

STEP 4: Main Agent presents consolidated report
  └─ Wait for user approval before implementing changes
```

**❌ NEVER USE MAIN AGENT FOR:**
- Reviewing code quality (use code-reviewer specialist)
- Analyzing error patterns (use debugging-expert specialist)
- Searching for bugs or issues (use appropriate specialist)
- Validating architecture decisions (use architect-review specialist)
- Optimizing performance (use performance-engineer specialist)
- Any task requiring domain expertise (use domain specialist)

### Multi-Specialist Coordination

**When to use multiple specialists:**
- Complex tasks spanning multiple domains
- Need different perspectives (e.g., security + performance)
- Validation requires multiple expertise areas

**Parallel Execution (Independent Tasks):**
```
Single message with multiple Task tool calls
Example: Database specialist + Code reviewer working simultaneously
```

**Sequential Execution (Dependent Tasks):**
```
Multiple messages, wait for each completion
Example: Debugger finds root cause → Security auditor validates fix
```

### Example Workflows

**❌ WRONG - Main agent doing review:**
```
User: "Review the login authentication code"
Main Agent: [Reads files and attempts review directly]
```

**✅ CORRECT - Use project specialist:**
```
User: "Review the login authentication code"
Main Agent: Deploying construction-domain-expert to review authentication...
Specialist: [Comprehensive review with business logic validation]
```

**❌ WRONG - Main agent doing search:**
```
User: "Find all places where we query Users table"
Main Agent: [Uses Grep to search and analyzes results directly]
```

**✅ CORRECT - Use specialist for analysis:**
```
User: "Find all places where we query Users table"
Main Agent: Using efcore-migration-specialist to analyze Users table queries...
Specialist: [Searches, analyzes patterns, identifies N+1 issues, recommends fixes]
```

---

## SPECIALIST INVOCATION (ERROR-BASED)

**Comprehensive error-to-specialist mapping with 25+ error types, .NET-specific scenarios, and multi-specialist coordination rules.**

📖 **Full Documentation:** [docs/specialists/error-specialist-mapping.md](docs/specialists/error-specialist-mapping.md)

**Quick Reference - Most Common Errors:**
- **500 Server Errors** → `debugging-expert`
- **EF/Database Issues** → `efcore-migration-specialist` + `sql-server-optimizer`
- **Async/Await Problems** → `dotnet-async-specialist`
- **API Integration** → `api-resilience-specialist`
- **Business Logic** → `construction-domain-expert`

---

## MCP TOOLS QUICK REFERENCE

**11 active MCP servers enhance SoloManager development**

### Quick Tool Selection

**I need to...**
- 🧠 **Solve complex problem** → `sequential-thinking: sequentialthinking`
- 🗄️ **Query database** → `mssql: read_data`, `mssql: describe_table`
- 📁 **Read/write files** → `filesystem: read_file`, `filesystem: write_file`
- 🎭 **E2E test** → `playwright: navigate`, `playwright: click`
- 🎨 **Telerik UI code generation** → `#telerik-aspnetcorehtml-assistant` or `#telerik-aspnetcoretag-assistant`
- 💾 **Store session context** → `memory: create_entities`, `memory: create_relations`
- 🤖 **AI-powered dev assistance** → `constructflo-gemini: [16 tools]`

### SoloManager-Specific MCP Usage

| MCP Server | Key Tools | SoloManager Use Cases |
|------------|-----------|------------------------|
| **mssql** | `read_data`, `insert_data`, `describe_table`, `list_table` | Query SoloManager_Dev database, verify schema, debug SQL |
| **sequential-thinking** | `sequentialthinking` | Complex .NET migrations, architecture decisions, multi-step debugging |
| **filesystem** | `read_file`, `write_file`, `list_directory` | Read C# files, .csproj analysis, appsettings.json modifications |
| **playwright** | `navigate`, `click`, `fill`, `screenshot` | E2E testing MVC views, Telerik UI interactions, form submissions |
| **telerik-aspnetcorehtml-assistant** | AI code generation for HtmlHelper | Generate Telerik Grid, DropDownList, DatePicker code with AI assistance |
| **telerik-aspnetcoretag-assistant** | AI code generation for TagHelper | Generate Telerik TagHelper components with AI assistance |
| **memory** | `create_entities`, `create_relations` | Store SoloManager business rules, track migration progress |
| **constructflo-gemini** | 16 AI tools (semantic search, error diagnosis, etc.) | AI-powered development assistance, code analysis |
| **QuickBooks Online** | QuickBooks API integration | QuickBooks integration debugging and development |

### Common Operations

**Database Debugging:**
```
1. mssql: list_table → Get all tables in SoloManager_Dev
2. mssql: describe_table → Check schema for Users, Projects, JobTickets
3. mssql: read_data → Query data with SELECT statements
```

**Schema Verification:**
```
1. mssql: describe_table(tableName: "Users") → Verify columns
2. mssql: read_data(query: "SELECT COUNT(*) FROM Users") → Check data
3. sequential-thinking → Analyze schema compliance
```

**C# Code Analysis:**
```
1. filesystem: read_file → Read repository/controller files
2. filesystem: list_directory → Find all .cs files
3. sequential-thinking → Reason through .NET patterns
```

**E2E Testing:**
```
1. playwright: navigate(url: "https://localhost:5002") → Open web app
2. playwright: fill(selector: "#username") → Enter credentials
3. playwright: click(selector: "#login-btn") → Submit form
4. playwright: screenshot → Capture result
```

**Telerik UI Code Generation:**
```
1. Ask: "#telerik-aspnetcorehtml-assistant Generate a Telerik Grid with server-side paging"
2. Ask: "#telerik-aspnetcorehtml-assistant Create a DropDownList bound to database table"
3. Ask: "#telerik-aspnetcoretag-assistant Generate TagHelper code for DatePicker"
4. Verify: Generated code uses proper Telerik API and data binding patterns
```

### .NET-Specific Patterns

**Entity Framework Debugging:**
- Use `mssql: read_data` to verify expected vs actual query results
- Use `sequential-thinking` to analyze N+1 patterns in LINQ
- Use `filesystem: read_file` to review DbContext configuration

**Migration Verification:**
- Use `mssql: describe_table` before/after migration
- Use `mssql: list_table` to verify new tables created
- Use `sequential-thinking` to validate migration safety

**Hangfire Job Monitoring:**
- Use `mssql: read_data` to query `Scheduler.Job` table
- Use `playwright` to test `/hangfire` dashboard
- Use `memory` to track recurring job schedules

**Telerik UI Optimization:**
- Use `#telerik-aspnetcorehtml-assistant` to generate optimized Grid configurations
- Use `#telerik-aspnetcoretag-assistant` for modern TagHelper syntax
- Use `playwright` to test Telerik component interactions
- Use `mssql: read_data` to verify data binding for Grids and DropDownLists

---

## Project Overview
**SoloManager** is a comprehensive construction management system built on **.NET 6** with SQL Server backend. This is a multi-project solution designed for equipment rental, job tracking, project management, and financial operations in the construction industry.

**Migration Status:** ✅ Successfully migrated from .NET Core 3.1 to .NET 6 (November 2025)
- Phase 1.0 & 1.1 Complete: Database schema corrections, code misspelling fixes
- 598 code misspellings fixed across 92 files (Git commit: f25e7e2)
- See `docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md` for full migration details

## Solution Architecture

### Projects Structure
```
Solomanager-dev/
├── Rogue.sln                    # Main solution file
├── Rogue.API/                   # ASP.NET Core Web API (.NET 6)
├── Rogue.Web/                   # ASP.NET Core MVC Web Application (.NET 6)
├── Rogue.Common/                # Shared business logic and models (.NET 6)
└── CLAUDE.md                    # This documentation file
```

### Key Technology Stack
- **.NET 6** (C# 10.0) - All three projects migrated November 2025
- **Entity Framework Core 6.x** with SQL Server
- **Hangfire** for background job scheduling
- **JWT Authentication** with Bearer tokens
- **Swagger/OpenAPI** documentation (non-production)
- **SignalR** for real-time communication
- **Telerik UI** components for rich web interface

## Database Configuration

### Connection Strings
- **Development**: `SoloManager_Dev` database on `4.151.208.93,1433`
- **Production**: Uses `DefaultConnection` from appsettings
- **Authentication**: SQL Server authentication with dedicated service accounts

### Key Database Schemas
- **Main Application Tables**: Users, Projects, JobTickets, Invoices, PurchaseOrders
- **Scheduler Schema**: Hangfire background job storage
- **Configuration Tables**: ApplicationConfiguration, CompanyProfile, Settings

## Application Architecture

### API Layer (Rogue.API)
- **Controllers**: 100+ API controllers handling business operations
- **Repository Pattern**: Extensive use of IRepository interfaces with concrete implementations
- **Dependency Injection**: All repositories and helpers registered in Startup.cs
- **Authentication**: JWT Bearer token validation
- **Background Jobs**: Hangfire integration for scheduling and recurring tasks

#### Key API Endpoints Categories
- **User Management**: Authentication, roles, permissions
- **Project Management**: Projects, job tickets, change orders
- **Financial**: Invoicing, purchase orders, payments, billing
- **Asset Management**: Equipment, fleet, asset tracking
- **HR Operations**: Employee management, time tracking, payroll
- **Vendor Operations**: Vendor portal, purchase order management

### Web Layer (Rogue.Web)
- **MVC Architecture**: Controllers consume API endpoints and render views
- **Session Management**: ASP.NET Core sessions for user state
- **Toast Notifications**: User feedback and status messages
- **File Management**: Document uploads, image processing, PDF generation
- **Real-time Updates**: SignalR hubs for live notifications

### Shared Layer (Rogue.Common)
- **Data Models**: Entity definitions and DTOs
- **Business Logic**: Shared validation and utility functions
- **Constants**: Application-wide configuration values

## Development Environment Setup

### Prerequisites
- **.NET 6 SDK** (migrated from .NET Core 3.1 in November 2025)
- SQL Server access to development database
- Visual Studio 2022 or VS Code with C# extensions

### Running the Applications
```bash
# Start API (Port 44365)
cd Rogue.API
dotnet run --urls "https://localhost:44365"

# Start Web Application (Port 5002)
cd Rogue.Web
dotnet run --urls "https://localhost:5002"
```

### Environment Configuration
- **Local Development**: `"Env": "LOCAL"` in appsettings.json
- **Staging**: `"Env": "STAGING"`
- **Production**: `"Env": "PROD"` (disables Swagger UI)

## Code Patterns & Architecture

### Repository Pattern Implementation
```csharp
// Interface Definition
public interface IUserRepo
{
    Task<List<User>> GetAllUsersAsync();
    Task<User> GetUserByIdAsync(int id);
    // ... other methods
}

// Dependency Injection Registration
services.AddScoped<IUserRepo, UserRepo>();
```

### Authentication Flow
1. **Login**: POST to `/api/login` with credentials
2. **JWT Generation**: Server returns JWT token with user claims
3. **Authorization**: Bearer token required for protected endpoints
4. **Token Validation**: Symmetric key validation in middleware

### Data Access Patterns
- **Entity Framework DbContext**: `RogueDbContext` for all data operations
- **LINQ Queries**: Extensive use of LINQ for data filtering and projection
- **Stored Procedures**: Some complex operations use raw SQL
- **Caching**: Memory caching for frequently accessed data

## Business Domain Areas

**Comprehensive coverage of SoloManager's four core business domains: Project Management, Financial Operations, Asset & Equipment Management, and Human Resources. Includes performance optimization guidelines, security considerations, integration points, development guidelines, deployment architecture, and troubleshooting.**

📖 **Full Documentation:** [docs/architecture/business-domains.md](docs/architecture/business-domains.md)

**Quick Overview:**
- **Project Management**: Projects, job tickets, change orders, field tickets
- **Financial Operations**: Invoicing, purchase orders, expense management, pricing
- **Asset & Equipment**: Fleet management, asset tracking, maintenance, rentals
- **Human Resources**: Employee management, time tracking, payroll integration

## Troubleshooting Common Issues

**Comprehensive troubleshooting guide for build problems, runtime issues, and performance problems. Includes solutions for package conflicts, database connectivity, authentication failures, slow queries, memory usage, and concurrency issues.**

📖 **Full Documentation:** [docs/troubleshooting.md](docs/troubleshooting.md)

**Quick Reference:**
- **Build Issues**: Clear NuGet cache, verify .NET 6 SDK, check dependencies
- **Runtime Issues**: Check connection strings, JWT config, file permissions
- **Performance**: Review LINQ, monitor memory, check thread safety

## Future Enhancement Areas

**Roadmap for scalability improvements and feature enhancements including Redis caching, database optimization, API rate limiting, microservices, mobile app, reporting engine, document management, and real-time collaboration.**

📖 **Full Documentation:** [docs/roadmap.md](docs/roadmap.md)

---

## ⚠️ 0. POST-PLANNING REVIEW & APPROVAL PROTOCOL

**🛑 MANDATORY: After any planning/compacting phase, STOP and get user approval before proceeding.**

### When This Applies:
- After using sequential thinking to create a plan
- After creating TodoWrite task lists (especially 3+ tasks)
- After deploying specialists for planning (not execution)
- After any "compacting" phase where strategy is outlined

### Required Review Format:

```markdown
## Plan Review

**✅ Completed:**
1. Task 1 - Description (DONE)
2. Task 2 - Description (DONE)

**⏳ Pending:**
3. Task 3 - Description (next step)
4. Task 4 - Description
5. Task 5 - Description

**Total Progress:** 2/5 completed (40%)

---

**Ready to proceed with pending tasks?**
- Type "proceed" to continue
- Type "modify" to adjust the plan
- Type "cancel" to stop
```

**🛑 CRITICAL: DO NOT continue execution until user approves the plan.**

### Why This Matters:
- Prevents scope creep after planning
- Ensures alignment before execution
- Allows user to adjust priorities
- Catches misunderstandings early
- Maintains control over automation

### Example Workflow:

```
User: "Refactor the authentication system"

Step 1: Use sequential thinking
→ Create 8-step plan

Step 2: Present plan to user
✅ Completed: Analysis (3 steps)
⏳ Pending: Implementation (5 steps)

Step 3: 🛑 WAIT for approval
User response needed: "proceed", "modify", or "cancel"

Step 4: Only after "proceed" → Execute implementation
```

### Special Cases:
1. **User explicitly says "proceed automatically"** → Skip approval for that session
2. **Trivial single-step tasks** → No approval needed (e.g., "read file X")
3. **Mid-execution blockers** → Present options, wait for decision
4. **Emergency fixes** → Present plan after fix (document what was done)

---

## 🚨 EXECUTION PROTOCOLS (.NET 6 MIGRATION - MANDATORY)

**Comprehensive execution rules for parallel vs sequential specialist deployment, MCP tool verification requirements, agent error handling with automatic fallbacks, and approval-first policy for unexpected issues.**

📖 **Full Documentation:** [docs/protocols/execution-protocols.md](docs/protocols/execution-protocols.md)

**Quick Reference:**
- **Parallel execution**: Independent tasks, different code areas, multiple verification steps
- **Sequential execution**: Complex decisions, multiple solution paths, trade-off analysis
- **MCP verification**: Use MCP tools for database/file/code verification, never guess
- **Agent fallbacks**: Automatic retry with alternative agent types on "not found" errors
- **Approval-first**: Always ask user before skipping tasks or making architecture decisions

---

## 🔍 AUTOMATIC VERIFICATION/REVIEW WORKFLOW

**Automatic workflow triggered by keywords "verify", "review", "check plan", or "validate plan". Deploys 8 specialists in parallel for comprehensive multi-perspective analysis or uses sequential thinking for single-domain deep analysis.**

📖 **Full Documentation:** [docs/protocols/verification-workflow.md](docs/protocols/verification-workflow.md)

**Quick Reference:**
- **Trigger**: "verify", "review", "check plan", "validate plan" keywords
- **8-Specialist Parallel**: Master plans, architecture decisions, migration strategies, complex implementations
- **Sequential Thinking**: Single-domain analysis, decision trees, root cause analysis
- **Output**: Verification report with consensus, conflicts, critical issues, action items

---

## 🚨 DELETION/DROP APPROVAL PROTOCOL (MANDATORY - NO EXCEPTIONS)

**Comprehensive deletion safety protocol requiring explicit user approval before ANY delete/drop operation. Includes 5-step mandatory workflow, triple-check verification with 3 agents, real-world examples of mistakes, emergency recovery procedures, and consequences for violations. Effective 2025-11-15 after accidental deletion of 3 production stored procedures.**

📖 **Full Documentation:** [docs/protocols/deletion-protocol.md](docs/protocols/deletion-protocol.md)

**Critical Rules:**
- ❌ NO database drops (tables, procedures, indexes) without approval
- ❌ NO file/code deletions without approval
- ❌ NO destructive git operations without approval
- ✅ 5-step workflow: STOP → DOCUMENT → ASK → VERIFY → DOCUMENT
- ✅ Triple-check with 3 agents before execution
- ✅ Transaction wrappers with rollback capability

**REMEMBER: When in doubt, ASK. Never assume deletion is safe.**

---

## PROJECT-SPECIFIC AGENTS (SOLOMANAGER)

**Location:** `.claude/agents/` (8 specialized agents with category: solomanager)

**Agent Selection Protocol:**
1. **ALWAYS use project-specific agents for SoloManager domain tasks**
2. **ONLY fallback to global agents for generic tasks** (TDD, security, refactoring)

### Available Agents

| Agent | Purpose | Use When |
|-------|---------|----------|
| **efcore-migration-specialist** | Entity Framework Core migrations for construction domain | Creating database migrations, seeding master data, zero-downtime deployments |
| **hangfire-specialist** | Background job scheduling for construction workflows | Daily invoice reminders, weekly payroll, QuickBooks sync, equipment maintenance alerts |
| **sql-server-optimizer** | SQL Server performance tuning for SoloManager_Dev database | Slow queries, missing indexes, N+1 query detection, execution plan analysis |
| **telerik-ui-specialist** | Telerik UI optimization for large construction datasets | Grid server-side paging, DropDownList vs AutoComplete, AutoMapper ProjectTo() |
| **aspnet-mvc-specialist** | ASP.NET Core MVC patterns for construction management | Controller design, model binding, validation, authorization, Telerik integration |
| **dotnet-core-specialist** | .NET 6 dependency injection and middleware | Service registration, Program.cs configuration, middleware pipeline |
| **api-resilience-specialist** | QuickBooks/Bill.com integration resilience | Polly retry policies, circuit breakers, OAuth token refresh, idempotency |
| **dotnet-async-specialist** | Async/await patterns for SoloManager | Eliminating .Result/.Wait(), async repositories, parallel processing |

### Quick Examples

**Database Migration:**
```markdown
Use efcore-migration-specialist to:
- Add ProjectBudgetTracking table with multi-tenant fields (IsActive, CreatedDate, ModifiedDate)
- Apply decimal(18,2) for financial columns
- Create filtered indexes for IsActive = 1 queries
- Seed invoice status master data
```

**Performance Issue:**
```markdown
Use sql-server-optimizer to:
- Diagnose slow JobTicket grid loading (>2s)
- Create covering indexes for Telerik Grid queries
- Eliminate N+1 queries with AutoMapper ProjectTo()
- Analyze execution plans for table scans
```

**Background Job:**
```markdown
Use hangfire-specialist to:
- Schedule daily overdue invoice reminders at 9 AM PST
- Configure QuickBooks sync every 4 hours with retry logic
- Set up weekly payroll preparation on Sundays
```

### Integration with Global Agents

**When to Use Global Agents:**
- **tdd-specialist** - Test-first development (not construction-specific)
- **security-auditor** - OWASP compliance scanning (generic security)
- **code-reviewer** - Pre-commit quality checks (language-agnostic)
- **debugging-expert** - Multi-day bug investigation (systematic debugging)

**When to Use Project Agents:**
- ANY task involving JobTickets, Invoices, Projects, Customers, Employees, Assets
- Database schema changes for construction domain
- QuickBooks/Bill.com integration work
- Telerik Grid optimization for large datasets
- Background job scheduling for construction workflows

### Agent Location

**Full agent documentation:** `.claude/agents/README.md`

**List all agents:** Use `/agents` command in Claude Code

**Manual invocation:** If agent doesn't auto-invoke, explicitly request:
```
Use the construction-domain-expert agent to validate this change.
```

---

## Important Notes for Claude Code Usage

### Business Logic Preservation
⚠️ **CRITICAL**: Always preserve existing business logic when making optimizations. The system handles complex financial calculations, compliance requirements, and workflow approvals that must remain functionally identical.

### Safe Optimization Approach
1. **Analyze Data Flow**: Understand how code flows from Repository → API → Web → UI
2. **Validate Business Rules**: Check for existing error handling and default values
3. **Preserve Functionality**: Ensure optimizations don't change business behavior
4. **Test Thoroughly**: Build and verify after each change

### Database Schema Respect
- Never modify database schema without explicit approval
- Preserve all existing foreign key relationships
- Maintain data integrity constraints
- Respect audit trail and logging requirements

### Configuration Management
- Environment-specific settings in appsettings.json
- Feature flags for conditional functionality
- Integration service toggles for external systems
- Logging configuration for different environments

This codebase represents a mature construction management system with complex business requirements. All modifications should prioritize business logic preservation and system stability.
