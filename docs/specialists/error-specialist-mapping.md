# Error-Specialist Mapping & Auto-Invocation Rules

**Last Updated:** 2025-11-17

This document defines the automatic specialist invocation rules for SoloManager development. When specific errors or patterns are encountered, Claude Code should automatically invoke the appropriate specialist without asking for permission.

---

## Specialist Invocation Table

**Auto-invoke on errors:**

| Error | SoloManager Specialist | Global Fallback |
|-------|------------------------|-----------------|
| **500 Internal Server Error** | `debugging-expert` | `debugging-expert` |
| **404 Not Found (API)** | `debugging-expert` + `aspnet-mvc-specialist` | `debugging-expert` |
| **403/401 Unauthorized** | `construction-domain-expert` (RBAC rules) | `security-auditor` |
| **400 Bad Request** | `debugging-expert` | `debugging-expert` |
| **Entity Framework Errors** | `efcore-migration-specialist` | `sql-pro` |
| **N+1 Query Performance** | `efcore-migration-specialist` | `sql-query-optimizer` |
| **Async/Await Deadlocks** | `dotnet-async-specialist` | `debugging-expert` |
| **Sync-over-async (.Result/.Wait)** | `dotnet-async-specialist` | `debugging-expert` |
| **SQL Server Slow Queries (>2s)** | `sql-server-optimizer` | `performance-engineer` |
| **Database Migration Errors** | `efcore-migration-specialist` | `database-architect` |
| **Repository Pattern Violations** | `construction-domain-expert` | `backend-architect` |
| **Dependency Injection Errors** | `dotnet-core-specialist` | `debugging-expert` |
| **JWT Authentication Failures** | `construction-domain-expert` (custom auth) | `security-auditor` |
| **Hangfire Job Failures** | `hangfire-specialist` | `debugging-expert` |
| **Telerik UI Binding Issues** | `telerik-ui-specialist` | `frontend-developer` |
| **AutoMapper Configuration** | `telerik-ui-specialist` | `debugging-expert` |
| **QuickBooks Integration Errors** | `api-resilience-specialist` | `debugging-expert` |
| **Bill.com API Failures** | `api-resilience-specialist` | `debugging-expert` |
| **SignalR Connection Issues** | `aspnet-mvc-specialist` | `debugging-expert` |
| **File Upload Failures** | `aspnet-mvc-specialist` | `debugging-expert` |
| **Test Failures (Unit)** | `debugging-expert` | `tdd-specialist` |
| **Test Failures (Integration)** | `debugging-expert` | `test-automator` |
| **Build Failures (.NET 6)** | `dotnet-core-specialist` | `code-reviewer` |
| **NuGet Package Conflicts** | `dotnet-core-specialist` | `debugging-expert` |
| **Business Logic Errors** | `construction-domain-expert` | `debugging-expert` |

---

## .NET-Specific Auto-Invoke Scenarios

**Invoke IMMEDIATELY without asking when encountering:**

### 1. Async/Await Anti-Patterns
**Patterns:**
- `.Result` or `.Wait()` blocking calls
- `Task.Run()` wrapping async methods
- Missing `ConfigureAwait(false)` in library code

**Action:** Use `dotnet-async-specialist`

### 2. Entity Framework Performance
**Patterns:**
- N+1 query patterns detected
- Missing `.AsNoTracking()` on read-only queries
- `ToList().FirstOrDefault()` instead of `FirstOrDefaultAsync()`
- Cartesian explosion in LINQ queries

**Action:** Use `efcore-migration-specialist` + `sql-server-optimizer`

### 3. Repository Pattern Violations
**Patterns:**
- Direct `DbContext` usage in controllers
- Business logic in controllers (>20 lines)
- Missing repository interfaces
- Incorrect DI lifetime registration

**Action:** Use `construction-domain-expert`

### 4. Database Schema Issues
**Patterns:**
- Missing foreign key constraints
- Incorrect column types or nullability
- Missing indexes on frequently queried columns
- Migration rollback failures

**Action:** Use `efcore-migration-specialist` + `sql-server-optimizer`

### 5. External API Integration
**Patterns:**
- QuickBooks OAuth token refresh failures
- Bill.com API rate limiting
- Missing retry logic or circuit breakers
- Timeout exceptions without fallback

**Action:** Use `api-resilience-specialist`

### 6. Construction Business Logic
**Patterns:**
- Job ticket approval workflow violations
- Invoice calculation errors
- Equipment rental rate mismatches
- Project-to-customer assignment issues

**Action:** Use `construction-domain-expert`

### 7. Telerik UI Performance
**Patterns:**
- Grid loading >3 seconds with <1000 rows
- Dropdown population causing UI freeze
- Missing server-side paging/filtering
- AutoMapper projection issues

**Action:** Use `telerik-ui-specialist`

### 8. Hangfire Background Jobs
**Patterns:**
- Job execution exceeding 5 minute timeout
- Recurring job not triggering on schedule
- Job state stuck in "Processing"
- Missing error handling causing job abandonment

**Action:** Use `hangfire-specialist`

---

## Multi-Specialist Coordination

**MANDATORY: Use 2+ specialists for non-trivial tasks**

### Execution Patterns

**Parallel:** Independent investigations (single message, multiple Task calls)
**Sequential:** Dependencies exist (multiple messages, wait for completion)

### Common Combinations

| Scenario | Specialist Combination |
|----------|------------------------|
| **Database Performance** | `sql-server-optimizer` + `efcore-migration-specialist` |
| **API Integration** | `api-resilience-specialist` + `construction-domain-expert` |
| **UI Optimization** | `telerik-ui-specialist` + `aspnet-mvc-specialist` |
| **Migration Issues** | `efcore-migration-specialist` + `dotnet-core-specialist` |
| **Authentication Bugs** | `construction-domain-expert` + `aspnet-mvc-specialist` |

---

**Related Documentation:**
- [Execution Protocols](../protocols/execution-protocols.md)
- [Agent Error Handling](../protocols/agent-error-handling.md)
- [Project-Specific Agents](../../.claude/agents/README.md)
