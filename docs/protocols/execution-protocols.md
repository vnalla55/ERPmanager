# Execution Protocols (.NET 6 Migration - MANDATORY)

**Last Updated:** 2025-11-17

This document defines execution protocols for SoloManager development, particularly for complex multi-specialist tasks and .NET 6 migration work.

---

## 2.1 Parallel Execution Rules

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

---

## 2.2 Sequential Execution Rules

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

---

## 2.3 MCP Tool Verification Rules

**Main Agent uses MCP, never guess**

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

---

## 2.4 Agent Error Handling Protocol

**Automatic fallback, never skip**

**🛑 IF specialist fails to load with "Agent type 'X' not found" error:**

### AUTOMATIC FALLBACK - Use these alternative agents:

#### Framework & Migration Specialists
- `legacy-modernizer` → `framework-migration:legacy-modernizer` or `dependency-management:legacy-modernizer`

#### Database Specialists
- `database-optimizer` → `database-migrations:database-optimizer` or `observability-monitoring:database-optimizer` or `database-cloud-optimization:database-optimizer`
- `sql-pro` → `database-design:sql-pro`
- `database-admin` → `database-migrations:database-admin`

#### Architecture & Review Specialists
- `architect-review` → `comprehensive-review:architect-review` or `code-review-ai:architect-review` or `framework-migration:architect-review`
- `code-reviewer` → `comprehensive-review:code-reviewer` or `tdd-workflows:code-reviewer` or `code-review-ai:code-reviewer`

#### Deployment & Infrastructure Specialists
- `deployment-engineer` → `deployment-strategies:deployment-engineer` or `full-stack-orchestration:deployment-engineer` or `cloud-infrastructure:deployment-engineer` or `cicd-automation:deployment-engineer`
- `devops-troubleshooter` → `cicd-automation:devops-troubleshooter` or `incident-response:devops-troubleshooter`

#### Testing Specialists
- `test-automator` → `unit-testing:test-automator` or `full-stack-orchestration:test-automator`
- `tdd-specialist` → `tdd-workflows:tdd-orchestrator` or `unit-testing:tdd-orchestrator`

#### Security Specialists
- `security-auditor` → `comprehensive-review:security-auditor` or `backend-api-security:backend-security-coder` or `security-compliance:security-auditor`

#### Performance & Monitoring
- `performance-engineer` → `full-stack-orchestration:performance-engineer` or `observability-monitoring:performance-engineer` or `application-performance:performance-engineer`
- `observability-engineer` → `observability-monitoring:observability-engineer` or `application-performance:observability-engineer`

#### Debugging & Error Analysis
- `debugger` → `debugging-toolkit:debugger` or `unit-testing:debugger` or `error-debugging:debugger`
- `error-detective` → `error-debugging:error-detective`

#### Backend & API Specialists
- `backend-architect` → `backend-development:backend-architect` or `backend-api-security:backend-architect` or `database-cloud-optimization:backend-architect` or `api-scaffolding:backend-architect`
- `graphql-architect` → `backend-development:graphql-architect` or `api-scaffolding:graphql-architect`

#### Cloud & Infrastructure
- `cloud-architect` → `cloud-infrastructure:cloud-architect` or `database-cloud-optimization:cloud-architect` or `deployment-validation:cloud-architect` or `cicd-automation:cloud-architect`
- `kubernetes-architect` → `cloud-infrastructure:kubernetes-architect` or `kubernetes-operations:kubernetes-architect` or `cicd-automation:kubernetes-architect`
- `terraform-specialist` → `cloud-infrastructure:terraform-specialist` or `cicd-automation:terraform-specialist` or `deployment-strategies:terraform-specialist`

#### Frontend Specialists
- `frontend-developer` → `frontend-mobile-development:frontend-developer` or `application-performance:frontend-developer`

### EXECUTION PROTOCOL:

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

---

## 2.5 Approval-First Policy

**Ask before skipping anything**

**🛑 IF anything doesn't work as planned:**

### ❌ DON'T:
- Skip the task silently
- Assume it's okay to defer
- Make architectural decisions without user input

### ✅ DO:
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

**Related Documentation:**
- [Error-Specialist Mapping](../specialists/error-specialist-mapping.md)
- [Deletion Protocol](./deletion-protocol.md)
- [Verification Workflow](./verification-workflow.md)
