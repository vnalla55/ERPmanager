# SoloManager Codebase Guide

---

## QUICK NAVIGATION

**Critical:** [Deletion Protocol](docs/protocols/deletion-protocol.md) ⚠️ | [Execution Protocols](docs/protocols/execution-protocols.md) | [Verification Workflow](docs/protocols/verification-workflow.md) | [Project Agents](#project-specific-agents-use-these-first)

**Guides:** [.NET 6 Migration](docs/plans/active/DOTNET6_COMPLETION_MASTER_PLAN.md) | [Before You Code](#development-guidelines) | [Testing Standards](#testing-approach) | [Troubleshooting](docs/troubleshooting.md)

**Technical:** [Solution Architecture](#solution-architecture) | [Database Configuration](#database-configuration) | [Repository Pattern](#repository-pattern-implementation) | [Authentication Flow](#authentication-flow)

**.NET Architecture:** [Dependency Injection](#repository-pattern-implementation) | [Entity Framework](#data-access-patterns) | [JWT Authentication](#authentication-flow) | [Hangfire Jobs](#background-jobs)

**Construction Domain:** [Business Domains](docs/architecture/business-domains.md) | [Future Roadmap](docs/roadmap.md)

**UI/Frontend:** [Telerik UI](#key-technology-stack) | [MVC Architecture](#web-layer-rogueweb) | [SignalR](#web-layer-rogueweb)

**Integrations:** [QuickBooks](#quickbooks) | [Bill.com](#bill-com) | [Azure Services](#azure-services) | [SendGrid](#sendgrid)

**Agents & Specialists:** [Project Agents](#project-specific-agents-use-these-first) | [Error-Specialist Mapping](docs/specialists/error-specialist-mapping.md)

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

## SPECIALIST INVOCATION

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

## 🤖 PROJECT-SPECIFIC AGENTS (USE THESE FIRST!)

**⚠️ MANDATORY: Always use SoloManager's project-specific agents before falling back to global agents.**

### Agent Selection Protocol

**STRICT PRIORITY ORDER:**
1. **PROJECT AGENTS FIRST** - Use SoloManager-specific agents (in `.claude/agents/`)
2. **GLOBAL AGENTS SECOND** - Only if project lacks specialist for the task

### Available Project Agents

| Agent | Use For | Example Tasks |
|-------|---------|---------------|
| **construction-domain-expert** | Business logic, workflows, compliance | Validate job ticket workflow, invoice approval process, equipment rental rules |
| **efcore-migration-specialist** | Database migrations, N+1 queries, indexing | Create migrations, fix N+1 patterns, add indexes |
| **dotnet-async-specialist** | Async/await conversion, eliminate .Result/.Wait() | Convert sync code to async, fix deadlocks, improve concurrency |
| **sql-server-optimizer** | Slow queries, index optimization, performance tuning | Analyze execution plans, create indexes, optimize T-SQL |
| **api-resilience-specialist** | External API integration reliability | Add retry logic for QuickBooks/Bill.com, circuit breakers, fault tolerance |
| **telerik-ui-specialist** | Telerik Grid/UI optimization, AutoMapper | Server-side paging, replace custom bindings, optimize dropdowns |
| **aspnet-mvc-specialist** | MVC patterns, routing, action filters | Controller design, view composition, model binding |
| **hangfire-specialist** | Background jobs, scheduling, monitoring | Job configuration, recurring tasks, retry policies |
| **dotnet-core-specialist** | .NET 6 patterns, DI, middleware | Dependency injection, startup configuration, middleware pipelines |

### When to Use Project vs. Global Agents

**✅ USE PROJECT AGENTS for:**
- Construction business logic (job tickets, invoices, equipment)
- SoloManager database schema and migrations
- .NET 6 specific patterns in this codebase
- Telerik UI components used in this project
- QuickBooks/Bill.com integrations
- SQL Server optimization for SoloManager database

**✅ USE GLOBAL AGENTS for:**
- Universal TDD patterns (no project context needed)
- General security auditing (OWASP, not domain-specific)
- Git workflows and PR management
- Generic performance profiling
- Universal refactoring patterns

**❌ NEVER use global agent when project agent exists for that domain:**
```
❌ WRONG: Use global "debugging-expert" for job ticket bug
✅ CORRECT: Use "construction-domain-expert" (knows workflow)

❌ WRONG: Use global "database-optimizer" for slow invoice query
✅ CORRECT: Use "sql-server-optimizer" (knows SoloManager schema)
```

### Quick Reference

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