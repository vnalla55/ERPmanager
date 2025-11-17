# MCP Quick Reference for SoloManager Developers

**Quick Navigation:** [Full Matrix](./mcp-capability-matrix.md) | [Setup Guide](#setup) | [Common Workflows](#workflows)

---

## At a Glance

| Task | Use This MCP | Time Saved |
|------|-------------|-----------|
| Debug slow database query | `mssql` | 2 hours → 15 min |
| Find where X is calculated | `code-graph` or `constructflo-gemini` | 1 hour → 5 min |
| Understand project dependencies | `code-graph` | 3 hours → 30 min |
| Find security issues | `code-graph` + `constructflo-gemini` | 4+ hours → 1 hour |
| Test customer workflow E2E | `playwright` | 30 min manual → 2 min automated |
| Plan complex feature | `sequential-thinking` | 2 hours → 30 min |
| Check config files | `filesystem` | 45 min → 10 min |

---

## Server Relevance Guide

### 🔴 CRITICAL - Use Daily

#### mssql MCP
**When:** Need to inspect/query database
```sql
-- Example: Find slow queries
SELECT * FROM Invoice WHERE CustomerID = 123
-- Check schema changes after migration
```
**Tools:** query, list_tables, describe_table

#### code-graph MCP
**When:** Need to understand code relationships
- Find all repositories used by a controller
- Identify unused code
- Trace dependency chains
- Map authentication flow

#### filesystem MCP
**When:** Need to read/write configuration or project files
- Audit appsettings files
- Read/modify .csproj files
- Check migration files

---

### 🟡 HIGH - Use Weekly

#### sequential-thinking MCP
**When:** Planning complex features or debugging multi-step issues
**Example:** "I need to design invoice refactoring with tax support"
**Output:** Structured plan with phases and risk analysis

#### constructflo-gemini MCP
**When:** Need semantic search or error pattern analysis
**Examples:**
- "Find all invoice calculation code"
- "Show me all JWT validation failures"
- "Generate tests for invoice calculation"

#### playwright MCP
**When:** Testing user workflows end-to-end
**Example:** Test complete invoice creation workflow
**Benefit:** 50x faster than manual testing, catches regressions

---

### 🟢 MEDIUM - Use Monthly

#### memory MCP
**When:** Building architectural documentation
**Use:** Create persistent knowledge graph of system architecture

#### MCP_DOCKER MCP
**When:** Setting up isolated development environments
**Use:** Run MCP servers in containers

---

### ⚪ NOT RELEVANT

**shadcn MCP** - For React components, not applicable to SoloManager MVC/Telerik architecture

---

## Common Workflows

### Workflow 1: Debug "Invoice Total Wrong" Bug (20 minutes)

**Step 1: Use mssql to verify database**
```sql
SELECT Amount FROM Invoice WHERE InvoiceID = 54321
```
Expected: $10,000 | Actual: See result

**Step 2: Use code-graph to find calculation code**
- Search: "Where is invoice amount calculated?"
- Find: InvoiceRepository.cs, InvoiceMapper.cs, Controllers
- Trace: Repository → DTO Mapper → Controller → Response

**Step 3: Use constructflo-gemini to find similar issues**
- Search: "hardcoded amount modifications"
- Result: Found $500 hardcoding in mapper (demo code!)

**Step 4: Fix and commit**
```
Fix: Remove $500 demo code from InvoiceMapper.cs
Test: Create regression test
Commit: "fix: Remove demo code from invoice mapper"
```

**Time:** 20 minutes (vs 2-3 hours manual investigation)

---

### Workflow 2: Security Audit (1 hour)

**Step 1: Use code-graph to find all auth code**
- Find all `[Authorize]` attributes
- Find all JWT validation
- Find all role checks

**Step 2: Use constructflo-gemini to find patterns**
- Search: "hardcoded password OR api_key OR secret"
- Result: Any hardcoded secrets found?

**Step 3: Use filesystem to audit config**
```
Check: appsettings.json
Check: appsettings.Development.json
Check: appsettings.Production.json
Verify: NO hardcoded passwords or secrets
```

**Step 4: Generate report**
- Issues found: X
- Recommendations: Y
- Priority: CRITICAL/HIGH/MEDIUM

---

### Workflow 3: Performance Optimization (30 minutes)

**Symptom:** Endpoint `/api/invoice/GetCustomerInvoices` takes 5+ seconds

**Step 1: Use mssql to analyze execution plan**
```sql
SET STATISTICS IO ON
-- Run the slow query
SELECT TOP 10 * FROM Invoice WHERE CustomerId = 123
```
Look for: High logical reads, missing indexes, N+1 indicators

**Step 2: Use code-graph to find the LINQ query**
- Location: InvoiceRepository.GetCustomerInvoices()
- Issue: `.ToList().Where()` instead of `.Where().ToList()`?
- Fix: Move filter to database query

**Step 3: Test optimization**
```sql
-- Compare before/after execution plans
-- If new plan is better, apply code fix
```

**Step 4: Deploy and verify**
- Expected: <100ms response time
- Improvement: 50x faster

---

### Workflow 4: New Feature - Design Invoice Approval (45 minutes)

**Step 1: Use sequential-thinking to plan**
- Input: "Design invoice approval workflow"
- Output: Phases, risks, implementation order

**Step 2: Use code-graph to find similar patterns**
- How are other approvals handled? (Change orders, time off)
- What patterns should we follow?

**Step 3: Identify affected components**
- Database: New ApprovalStatus column?
- API: New endpoints?
- Web UI: New approval page?

**Step 4: Design test cases**
- Test: Happy path (approved)
- Test: Rejection (need to resubmit)
- Test: Concurrent approvals

**Result:** Clear implementation plan ready for coding

---

## Setup Instructions

### mssql MCP Setup

1. Edit `solomanager.mcp.json`:
```json
{
  "servers": {
    "MSSQL MCP": {
      "command": "C:\\Path\\To\\MssqlMcp.exe",
      "env": {
        "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;"
      }
    }
  }
}
```

2. Test connection:
```sql
SELECT @@VERSION
```

### code-graph MCP Setup

1. Ensure .NET 6.0 SDK installed
2. Point to Rogue.API.csproj or Rogue.sln

### playwright MCP Setup

1. Install: `npx playwright install`
2. Create test template (see examples in matrix)
3. Run: `npx playwright test`

---

## Most Common Commands

### Find Where Something is Calculated
```
Use: code-graph or constructflo-gemini
Query: "Where is [feature] calculated?"
Example: "Where is invoice tax calculated?"
```

### Check Database State
```
Use: mssql
Query: "SELECT * FROM [table] WHERE [condition]"
Example: "SELECT * FROM Invoice WHERE InvoiceID = 54321"
```

### Find All References to a Repository
```
Use: code-graph
Query: "Where is IInvoiceRepo used?"
Result: List of all controllers calling invoice repo
```

### Test User Workflow
```
Use: playwright
Action: Automate user steps (login → click → verify)
Result: Regression test that runs in seconds
```

### Analyze Slow Performance
```
Use: mssql + code-graph
Step 1: Database execution plan
Step 2: LINQ query analysis
Result: Performance improvement opportunity
```

---

## Pro Tips

### Tip 1: Combine Multiple MCP Servers
Don't use mssql alone - follow up with code-graph to find the buggy code.
Don't use code-graph alone - follow up with mssql to verify fix.

### Tip 2: Save MCP Query Results
Copy MCP results into comment before investigation:
```csharp
// [DEBUGGER:] mssql query result: Amount = 10000
// [DEBUGGER:] code-graph finding: InvoiceMapper adds $500 hardcoded
// [DEBUGGER:] constructflo-gemini: Found same pattern in 3 files
```

### Tip 3: Use sequential-thinking for Planning
Before writing code, use sequential-thinking MCP to:
- Break down the problem
- Identify all failure modes
- Plan test cases

### Tip 4: Playwright for Regression Prevention
Create E2E tests for critical workflows. Run automatically on every commit.
One playwright test = "We'll never break this workflow again"

### Tip 5: Document Your MCP Usage
When you find something with MCP, add a note to code:
```csharp
// [MCP:code-graph] Found with semantic search "invoice calculation"
// TODO: This should be in InvoiceCalculationService, not mapper
```

---

## Troubleshooting

### mssql Connection Fails
**Check:**
- SQL Server running on 4.151.208.93:1433?
- Username/password correct?
- Network connectivity? (`ping 4.151.208.93`)

**Test:** `SELECT 1`

---

### code-graph Returns No Results
**Check:**
- Project files (.csproj) are valid?
- C# syntax errors preventing parse?
- Try smaller scope (single file vs whole project)

**Test:** Run on single controller file

---

### playwright Test Times Out
**Check:**
- Application running on expected port?
- Authentication tokens valid?
- Increase wait time: `await _page.WaitForLoadStateAsync("networkidle");`

**Test:** Run in headed mode for debugging

---

## Next Steps

1. ✅ Read: Full [MCP Capability Matrix](./mcp-capability-matrix.md)
2. ✅ Setup: Configure mssql MCP with SQL Server credentials
3. ✅ Try: Run mssql MCP with sample query
4. ✅ Practice: Complete one workflow from "Common Workflows" section
5. ✅ Share: Tell team about your MCP experience

---

## Questions?

Refer to full matrix: [mcp-capability-matrix.md](./mcp-capability-matrix.md)

Each section contains:
- Detailed step-by-step workflows
- Real SoloManager examples
- Integration opportunities
- Known limitations

---

**Last Updated:** 2025-11-13
**For:** SoloManager Development Team
**Status:** Ready to Use
