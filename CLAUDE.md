# SoloManager Codebase Guide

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

### Project Management
- **Projects**: Construction project lifecycle management
- **Job Tickets**: Work order tracking and billing
- **Change Orders**: Project modification requests and approvals
- **Field Tickets**: On-site work documentation

### Financial Operations
- **Invoicing**: Customer billing and payment tracking
- **Purchase Orders**: Vendor procurement workflow
- **Expense Management**: Cost tracking and reporting
- **Price Sheets**: Customer-specific pricing management

### Asset & Equipment Management
- **Fleet Management**: Vehicle and equipment tracking
- **Asset Locations**: Physical location management
- **Maintenance Scheduling**: Equipment service tracking
- **Rental Management**: Equipment rental operations

### Human Resources
- **Employee Management**: Staff information and roles
- **Time Tracking**: Clock in/out and timesheet management
- **Payroll Integration**: Time to payment processing
- **Performance Reviews**: Employee evaluation workflow

## Performance Considerations

### Known Optimization Areas
1. **LINQ Performance**: Avoid `.ToList().FirstOrDefault()` patterns
2. **String Operations**: Use string interpolation over concatenation
3. **Database Queries**: Minimize N+1 query problems
4. **Dropdown Loading**: Optimize SelectListItem generation
5. **Resource Management**: Proper using statement implementation

### Monitoring & Logging
- **Serilog**: File-based logging with configurable levels
- **Hangfire Dashboard**: Background job monitoring at `/hangfire`
- **Application Insights**: Performance and error tracking (if configured)

## Security Considerations

### Authentication & Authorization
- **JWT Tokens**: Stateless authentication with configurable expiration
- **Role-Based Access**: User roles determine feature access
- **Permission System**: Granular permissions for specific operations
- **Vendor Portal**: Separate authentication for external vendors

### Data Protection
- **SQL Injection**: Parameterized queries and EF Core protection
- **XSS Prevention**: Input validation and output encoding
- **CORS Policy**: Configured for cross-origin requests
- **HTTPS Enforcement**: Required for all production traffic

## Integration Points

### External Services
- **QuickBooks**: Financial data synchronization
- **Bill.com**: Accounts payable integration
- **Azure Email Service**: Transactional email delivery
- **SendGrid**: Alternative email service provider

### File Storage
- **Local File System**: Document and image storage in `Resources/` directory
- **Static File Serving**: Direct access to uploaded documents
- **Image Processing**: Magick.NET for image manipulation
- **PDF Generation**: Multiple libraries for document creation

## Development Guidelines

### Code Standards
- **Repository Pattern**: All data access through repository interfaces
- **Dependency Injection**: Constructor injection for all dependencies
- **Async/Await**: Asynchronous operations for I/O bound tasks
- **Error Handling**: Consistent exception handling and logging

### Database Operations
- **Entity Framework Migrations**: Schema changes through EF migrations
- **Bulk Operations**: Use appropriate bulk methods for large datasets
- **Connection Management**: DbContext lifecycle management
- **Transaction Scope**: Explicit transactions for multi-operation consistency

### Testing Approach
- **Unit Tests**: Repository and service layer testing
- **Integration Tests**: API endpoint testing
- **Database Tests**: Data access layer validation
- **Manual Testing**: UI workflow validation

## Deployment Architecture

### Environment Progression
1. **Local Development**: Developer workstations
2. **Staging**: Pre-production testing environment
3. **Production**: Live customer-facing environment

### Database Deployment
- **Schema Migrations**: EF Core migrations for database updates
- **Data Seeding**: Initial configuration and reference data
- **Backup Strategy**: Regular database backups before deployments

## Troubleshooting Common Issues

### Build Problems
- **Package Conflicts**: Clear NuGet cache and restore packages
- **Target Framework**: Ensure .NET 6 SDK is installed
- **Missing Dependencies**: Check project references and package versions (all should be .NET 6 compatible)

### Runtime Issues
- **Database Connectivity**: Verify connection strings and SQL Server access
- **Authentication Failures**: Check JWT configuration and token expiration
- **File Access**: Ensure proper permissions for Resources directory

### Performance Issues
- **Slow Queries**: Review LINQ expressions and generated SQL
- **Memory Usage**: Monitor object disposal and garbage collection
- **Concurrent Users**: Check for thread safety and deadlock conditions

## Future Enhancement Areas

### Scalability Improvements
- **Caching Strategy**: Implement Redis for distributed caching
- **Database Optimization**: Query optimization and indexing
- **API Rate Limiting**: Prevent abuse and ensure fair usage
- **Microservices**: Consider domain-based service separation

### Feature Enhancements
- **Mobile App**: Native mobile application development
- **Reporting Engine**: Advanced analytics and dashboard capabilities
- **Document Management**: Enhanced document workflow and version control
- **Real-time Collaboration**: Extended SignalR implementation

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

### 2.1 Parallel Execution Rules

**✅ ALWAYS deploy specialists in parallel when:**
- Tasks are independent (no sequential dependencies)
- Different code areas (minimal merge conflict risk)
- Multiple verification steps needed simultaneously

**Example:** Phase 1 can run 3 specialists in parallel:
```
Specialist 1: Hangfire fixes
Specialist 4: Database misspellings
Specialist 8: Bill.com API fixes
→ All independent, execute simultaneously
```

### 2.2 Sequential Execution Rules

**✅ ALWAYS use sequential-thinking MCP tool when:**
- Complex decision points require deep analysis
- Multiple solution paths exist
- Specialist needs to reason through trade-offs
- User approval needed before proceeding

**Example:** "Should we use SkiaSharp or ImageSharp?"
```
→ Deploy specialist WITH sequential-thinking MCP tool
→ Specialist reasons through pros/cons
→ Returns recommendation with confidence level
```

### 2.3 MCP Tool Verification Rules (Main Agent uses MCP, never guess)

**✅ MAIN AGENT (not specialists) must use MCP tools for:**
- Database verification (`mcp__mssql__query`)
- File system checks (`filesystem: read_file`, `glob`)
- Code searches (`grep`)
- Any factual verification

**❌ NEVER guess or assume:**
- Table names - query database to verify
- File existence - use glob/filesystem to check
- Code patterns - use grep to search
- Dependencies - use code-graph to analyze

### 2.4 Agent Error Handling Protocol (automatic fallback, never skip)

**🛑 IF specialist fails to load with "Agent type 'X' not found" error:**

**AUTOMATIC FALLBACK - Use these alternative agents:**

```markdown
# Common Agent Type Errors and Replacements

## Framework & Migration Specialists
- `legacy-modernizer` → `framework-migration:legacy-modernizer` or `dependency-management:legacy-modernizer`

## Database Specialists
- `database-optimizer` → `database-migrations:database-optimizer` or `observability-monitoring:database-optimizer` or `database-cloud-optimization:database-optimizer`
- `sql-pro` → `database-design:sql-pro`
- `database-admin` → `database-migrations:database-admin`

## Architecture & Review Specialists
- `architect-review` → `comprehensive-review:architect-review` or `code-review-ai:architect-review` or `framework-migration:architect-review`
- `code-reviewer` → `comprehensive-review:code-reviewer` or `tdd-workflows:code-reviewer` or `code-review-ai:code-reviewer`

## Deployment & Infrastructure Specialists
- `deployment-engineer` → `deployment-strategies:deployment-engineer` or `full-stack-orchestration:deployment-engineer` or `cloud-infrastructure:deployment-engineer` or `cicd-automation:deployment-engineer`
- `devops-troubleshooter` → `cicd-automation:devops-troubleshooter` or `incident-response:devops-troubleshooter`

## Testing Specialists
- `test-automator` → `unit-testing:test-automator` or `full-stack-orchestration:test-automator`
- `tdd-specialist` → `tdd-workflows:tdd-orchestrator` or `unit-testing:tdd-orchestrator`

## Security Specialists
- `security-auditor` → `comprehensive-review:security-auditor` or `backend-api-security:backend-security-coder` or `security-compliance:security-auditor`

## Performance & Monitoring
- `performance-engineer` → `full-stack-orchestration:performance-engineer` or `observability-monitoring:performance-engineer` or `application-performance:performance-engineer`
- `observability-engineer` → `observability-monitoring:observability-engineer` or `application-performance:observability-engineer`

## Debugging & Error Analysis
- `debugger` → `debugging-toolkit:debugger` or `unit-testing:debugger` or `error-debugging:debugger`
- `error-detective` → `error-debugging:error-detective`

## Backend & API Specialists
- `backend-architect` → `backend-development:backend-architect` or `backend-api-security:backend-architect` or `database-cloud-optimization:backend-architect` or `api-scaffolding:backend-architect`
- `graphql-architect` → `backend-development:graphql-architect` or `api-scaffolding:graphql-architect`

## Cloud & Infrastructure
- `cloud-architect` → `cloud-infrastructure:cloud-architect` or `database-cloud-optimization:cloud-architect` or `deployment-validation:cloud-architect` or `cicd-automation:cloud-architect`
- `kubernetes-architect` → `cloud-infrastructure:kubernetes-architect` or `kubernetes-operations:kubernetes-architect` or `cicd-automation:kubernetes-architect`
- `terraform-specialist` → `cloud-infrastructure:terraform-specialist` or `cicd-automation:terraform-specialist` or `deployment-strategies:terraform-specialist`

## Frontend Specialists
- `frontend-developer` → `frontend-mobile-development:frontend-developer` or `application-performance:frontend-developer`
```

**EXECUTION PROTOCOL:**

1. **Detect Error:** Catch "Agent type 'X' not found" error message
2. **Auto-Retry:** Immediately retry with FIRST fallback from list above
3. **Document:** Log the replacement in execution notes
4. **If Still Fails:** Try NEXT fallback in list
5. **If All Fail:** ASK USER for approval to proceed differently
6. **NEVER skip the task** - Always attempt all alternatives first

**Example Workflow:**
```
ATTEMPT 1: Task(subagent_type="legacy-modernizer") → ERROR
ATTEMPT 2: Task(subagent_type="framework-migration:legacy-modernizer") → SUCCESS
LOG: "Used framework-migration:legacy-modernizer as fallback for legacy-modernizer"
```

### 2.5 Approval-First Policy (ask before skipping anything)

**🛑 IF anything doesn't work as planned:**

**❌ DON'T:**
- Skip the task silently
- Assume it's okay to defer
- Make architectural decisions without user input

**✅ DO:**
- Stop execution immediately
- Document the issue clearly
- Present options to user
- Wait for explicit approval before proceeding

**Example:**
```
"Build failed with error X. Options:
1. Rollback last change
2. Fix error manually
3. Skip this file and continue
Please approve option 1, 2, or 3."
```

---

## 🔍 AUTOMATIC VERIFICATION/REVIEW WORKFLOW

**TRIGGER KEYWORDS:** "verify", "review", "check plan", "validate plan"

**When user says ANY of these keywords, AUTOMATICALLY execute this workflow:**

### Verification Strategy Selection

**USE 8 SPECIALISTS IN PARALLEL for:**
- Master plan reviews (comprehensive multi-perspective analysis)
- Architecture decisions (need multiple domain experts)
- Migration strategies (database + code + infrastructure experts)
- Complex implementations (need simultaneous review of different layers)
- **FASTER + MORE THOROUGH**

**USE SEQUENTIAL THINKING for:**
- Single-domain deep analysis (e.g., "should we use SkiaSharp or ImageSharp?")
- Decision trees with dependencies
- Root cause analysis for specific bugs
- **SLOWER but DEEPER in one domain**

### Default Workflow (8 Specialists in Parallel)

**STEP 1: Deploy 8 specialists simultaneously**
```
Specialist 1: error-debugging:debugger - Check for logical errors, missing steps
Specialist 2: comprehensive-review:code-reviewer - Review code quality standards
Specialist 3: database-design:sql-pro - Validate database operations
Specialist 4: database-migrations:database-admin - Check migration safety
Specialist 5: full-stack-orchestration:deployment-engineer - Verify deployment steps
Specialist 6: comprehensive-review:architect-review - Validate architecture patterns
Specialist 7: full-stack-orchestration:performance-engineer - Check performance impacts
Specialist 8: backend-development:backend-architect - Review API/integration design
```

**STEP 2: Collect all specialist reports**

**STEP 3: Synthesize findings**
- Consensus areas (all specialists agree)
- Conflicting recommendations (highlight differences)
- Critical issues (any specialist flags as HIGH RISK)
- Confidence scoring (aggregate specialist confidence levels)

**STEP 4: Present verification report**
```markdown
## Verification Report

**Specialists Consulted:** 8 in parallel
**Consensus Level:** X% agreement
**Critical Issues Found:** X
**Warnings:** X
**Recommendations:** X

### Specialist Breakdown:
1. Debugger: [PASS/FAIL] - Key findings...
2. Code Reviewer: [PASS/FAIL] - Key findings...
...

### Consensus Recommendations:
- [List areas where 6+ specialists agree]

### Conflicting Opinions:
- [List areas where specialists disagree]

### Action Items:
1. [Critical fixes needed before proceeding]
2. [Optional improvements]
```

**STEP 5: Wait for user approval**
- If PASS with no critical issues → User can proceed
- If WARNINGS → Present options, wait for decision
- If CRITICAL ISSUES → MUST fix before proceeding

### Example Usage

```
User: "verify the master plan"

→ Claude automatically deploys 8 specialists in parallel
→ Collects all reports
→ Synthesizes findings
→ Presents verification report
→ Waits for user approval to proceed
```

**NO NEED TO EXPLAIN** - Just execute the workflow when triggered.

---

## 🚨 DELETION/DROP APPROVAL PROTOCOL (MANDATORY - NO EXCEPTIONS)

**EFFECTIVE DATE:** 2025-11-15 (Added after accidental deletion of 3 production stored procedures)

### ABSOLUTE RULE: NO DELETIONS WITHOUT EXPLICIT USER APPROVAL

**ANY operation that deletes, drops, or removes ANYTHING requires explicit user approval BEFORE execution:**

#### Database Operations Requiring Approval:
- ❌ `DROP TABLE`
- ❌ `DROP PROCEDURE` / `DROP FUNCTION` / `DROP VIEW`
- ❌ `DROP INDEX`
- ❌ `DROP CONSTRAINT`
- ❌ `DELETE FROM` (bulk deletes)
- ❌ `TRUNCATE TABLE`
- ❌ Any `sp_rename` that could break references

#### Code/File Operations Requiring Approval:
- ❌ Deleting files (even if "unused" or "deprecated")
- ❌ Removing classes/interfaces
- ❌ Removing methods/properties from public APIs
- ❌ Removing NuGet packages
- ❌ Removing configuration settings
- ❌ Removing environment variables

#### Git Operations Requiring Approval:
- ❌ `git reset --hard`
- ❌ `git clean -fd`
- ❌ `git rebase` with destructive flags
- ❌ Force pushing (`git push --force`)

### MANDATORY WORKFLOW FOR DELETIONS:

**STEP 1: STOP - Identify deletion operation**
```markdown
🛑 DELETION DETECTED: About to DROP PROCEDURE SP_Get_ProjectBillingList
```

**STEP 2: DOCUMENT - What will be deleted and impact**
```markdown
**What:** SP_Get_ProjectBillingList stored procedure
**Where:** SoloManager_Dev database
**Used By:**
  - ChangeOrderRequestRepo.cs (line 6256)
  - ProjectRepo.cs (line 9289)
**Impact:** C# code will fail at runtime if procedure is deleted
**Backup Status:** Procedure definition backed up to [location]
```

**STEP 3: ASK - Get explicit user approval**
```markdown
⚠️ DELETION APPROVAL REQUIRED

I need to DROP the following database object:
- SP_Get_ProjectBillingList

**Reason:** To recreate with fixed column names

**Risk:** If recreation fails, C# code will break

**Backup:** Procedure definition saved to scripts/backup/

**Do you approve this deletion?**
- Type "yes delete" to proceed
- Type "no" to cancel
```

**STEP 4: VERIFY - After user approves, execute with verification**
```sql
-- BEFORE deletion
BEGIN TRANSACTION;

-- Save definition to backup
DECLARE @ProcDef NVARCHAR(MAX);
SELECT @ProcDef = OBJECT_DEFINITION(OBJECT_ID('SP_Get_ProjectBillingList'));
-- Save @ProcDef to backup file

-- Execute deletion
DROP PROCEDURE SP_Get_ProjectBillingList;

-- VERIFY recreation will succeed BEFORE committing
-- Test the new procedure definition
EXEC sp_executesql @NewProcDef;

-- If success, commit
COMMIT TRANSACTION;

-- If failure, ROLLBACK (procedure restored automatically)
ROLLBACK TRANSACTION;
```

**STEP 5: DOCUMENT - Record what was deleted and restored**
```markdown
**Deletion Log Entry:**
- **Date:** 2025-11-15 14:30:00
- **Object:** SP_Get_ProjectBillingList
- **Reason:** Fix column name (BilingTypeId → BillingTypeId)
- **Approved By:** User (explicit "yes delete" confirmation)
- **Backup Location:** scripts/backup/SP_Get_ProjectBillingList_2025-11-15.sql
- **Status:** ✅ Deleted and recreated successfully
```

### TRIPLE-CHECK WORKFLOW (Mandatory for ALL Changes)

**Before ANY execution, run this workflow:**

**Agent 1: Documentation Agent**
- Documents exactly what will be done
- Lists all files/database objects affected
- Identifies all dependencies
- Creates rollback plan

**Agent 2: Verification Agent**
- Reviews Agent 1's documentation
- Checks for missed dependencies
- Verifies backup exists
- Confirms rollback plan is valid

**Agent 3: Main Execution Agent**
- Executes ONLY after Agents 1 & 2 complete
- Follows documented plan exactly
- Documents actual results
- Compares expected vs actual

**User Approval Required:**
- After Agent 1 & 2 reports complete
- User reviews and approves/modifies/cancels
- Execution proceeds ONLY after explicit "proceed" command

### EXAMPLES OF WHAT WENT WRONG (Learn From Mistakes)

**❌ MISTAKE: Deleted 3 stored procedures without approval (2025-11-15)**
```sql
-- What I did wrong:
DROP PROCEDURE SP_Get_ChangeOrderBillingList;  -- ❌ No approval
DROP PROCEDURE SP_Get_ProjectBillingList;       -- ❌ No approval
DROP PROCEDURE SP_Get_ProjectBillingList_OLD;   -- ❌ No approval

EXEC sp_executesql @UpdatedDef;  -- ❌ Failed, procedures now GONE
```

**✅ CORRECT APPROACH:**
```markdown
🛑 DELETION APPROVAL REQUIRED

**Procedures to modify:**
1. SP_Get_ChangeOrderBillingList
2. SP_Get_ProjectBillingList
3. SP_Get_ProjectBillingList_OLD

**Method:** DROP and recreate with fixed column names

**Risk:** If recreation fails, procedures will be deleted permanently

**Mitigation:**
1. Backup all 3 procedure definitions
2. Use transaction wrapper
3. Test recreation BEFORE dropping
4. Rollback if any failure

**Backup files:**
- scripts/backup/SP_Get_ChangeOrderBillingList_2025-11-15.sql
- scripts/backup/SP_Get_ProjectBillingList_2025-11-15.sql
- scripts/backup/SP_Get_ProjectBillingList_OLD_2025-11-15.sql

**Do you approve this deletion?** (yes delete / no)
```

### EMERGENCY RECOVERY PROCEDURES

**IF deletion happens without approval:**

1. **STOP ALL EXECUTION IMMEDIATELY**
2. **Inform user of mistake**
3. **Document what was deleted**
4. **Present recovery options:**
   - Restore from database backup
   - Restore from Git (if tracked)
   - Restore from backup files (if created)
   - Manual recreation (last resort)
5. **Wait for user decision**
6. **Execute recovery with full documentation**

### CONSEQUENCES FOR VIOLATION

**IF this protocol is violated:**
- ⚠️ Session must be paused for review
- ⚠️ User must approve continuation
- ⚠️ All work since violation must be reviewed
- ⚠️ Rollback may be required

**This protocol exists because:**
- Production data is irreplaceable
- Business operations depend on database objects
- Deletions can cause catastrophic failures
- Recovery is time-consuming and risky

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