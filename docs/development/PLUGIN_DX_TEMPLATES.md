# Plugin DX - Templates & Starting Points

**Purpose:** Ready-to-use templates for creating DX improvements
**Date:** 2025-11-17

---

## Template 1: .claude/PLUGIN_REGISTRY.md

**Time to Complete:** 30 minutes
**Difficulty:** Entry-level (compile from existing docs)

```markdown
# SoloManager Plugin Registry

Quick reference for all plugins, agents, and available commands.

**Last Updated:** 2025-11-17

---

## At a Glance

- **9 Project Agents** - SoloManager-specific domain experts
- **11 MCP Servers** - Integrated development tools
- **33 Global Plugins** - Framework-wide capabilities
- **5 Key Commands** - Automated workflows

## Quick Start for Your Role

### API Developer
Use: `api-resilience-specialist` (external integrations)
Use: `mssql` MCP tool (database queries)
Command: `/build` (compile)
Command: `/test` (verify)

### Database Admin
Use: `efcore-migration-specialist` (schema changes)
Use: `sql-server-optimizer` (query performance)
Use: `mssql` MCP tool (direct SQL)

### Full-Stack Developer
Use: `construction-domain-expert` (business logic)
Use: `dotnet-async-specialist` (C# async patterns)
Use: `telerik-ui-specialist` (UI components)
Use: `sequential-thinking` (complex planning)

---

## All Project Agents

| Agent | Specialty | When to Use | Docs |
|-------|-----------|-----------|------|
| `construction-domain-expert` | Business logic, workflows | Invoice bugs, job ticket issues | `.claude/agents/construction-domain-expert.md` |
| `efcore-migration-specialist` | Database schema, Entity Framework | N+1 queries, migrations | `.claude/agents/efcore-migration-specialist.md` |
| `dotnet-async-specialist` | Async/await patterns | Deadlocks, .Result/.Wait() issues | `.claude/agents/dotnet-async-specialist.md` |
| `sql-server-optimizer` | SQL query performance | Slow queries (>2s) | `.claude/agents/sql-server-optimizer.md` |
| `api-resilience-specialist` | External API integration | QuickBooks/Bill.com failures | `.claude/agents/api-resilience-specialist.md` |
| `telerik-ui-specialist` | Telerik UI components | Grid binding, AutoMapper | `.claude/agents/telerik-ui-specialist.md` |
| `hangfire-specialist` | Background jobs, scheduling | Job failures, recurring tasks | `.claude/agents/hangfire-specialist.md` |
| `aspnet-mvc-specialist` | MVC patterns, routing | Controller design, SignalR | `.claude/agents/aspnet-mvc-specialist.md` |
| `dotnet-core-specialist` | .NET 6 patterns, DI, middleware | DI issues, startup config | `.claude/agents/dotnet-core-specialist.md` |

---

## All MCP Servers

| Server | Capability | Use For | Setup |
|--------|-----------|---------|-------|
| `sequential-thinking` | Iterative problem solving | Complex planning, decision trees | Auto-loaded |
| `mssql` | SQL Server database access | Query data, schema inspection | Requires SQL_SERVER env var |
| `filesystem` | File operations | Read/write/list files | Auto-loaded |
| `memory` | Knowledge graph storage | Store context across sessions | Auto-loaded |
| `playwright` | Browser automation | E2E testing, UI interaction | Requires browser (downloads auto) |
| `constructflo-gemini` | AI development tools (16) | Semantic search, error diagnosis | Requires Gemini API key |
| `telerik-aspnetcorehtml-assistant` | Telerik HTML helpers | Generate Grid, DropDownList code | Requires Node.js + license |
| `telerik-aspnetcoretag-assistant` | Telerik TagHelpers | Modern component syntax | Requires Node.js + license |
| `QuickBooks Online` | QuickBooks API | Integration debugging | Requires QB API key |

---

## Key Commands

| Command | Purpose | Example |
|---------|---------|---------|
| `/build` | Compile SoloManager | `/build Rogue.API Release` |
| `/test` | Run test suites | `/test unit` |
| `/setup` | Initial environment setup | `/setup` |
| `/verify-migration` | Check .NET 6 status | `/verify-migration` |
| `/sync-todos` | GitHub issue sync | `/sync-todos` |

---

## Common Scenarios

### "I found a SQL performance issue"
1. Use `mssql` MCP → Query data
2. Use `sequential-thinking` → Analyze problem
3. Use `sql-server-optimizer` → Get recommendations

### "Invoice calculation is wrong"
1. Use `construction-domain-expert` → Understand rules
2. Use `mssql` MCP → Check data
3. Use `debugging-expert` → Trace issue

### "Telerik Grid not loading data"
1. Use `telerik-ui-specialist` → Check binding
2. Use `mssql` MCP → Verify data exists
3. Use `api-resilience-specialist` → Check API response

### "Page loads slowly"
1. Use `sql-server-optimizer` → Check query time
2. Use `telerik-ui-specialist` → Check rendering
3. Use `performance-engineer` (global) → Profile

---

## Need Help?

- **Setup issues?** See [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
- **Can't choose agent?** See [AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md)
- **Plugin failing?** See [PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)
- **New to system?** Run `validate-plugins.ps1`

---

## Reference

- Full analysis: [PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md)
- Action plan: [PLUGIN_DX_ACTION_PLAN.md](PLUGIN_DX_ACTION_PLAN.md)
- Complete docs: [docs/README.md](../README.md) → MCP section
```

---

## Template 2: docs/development/PLUGIN_SETUP_GUIDE.md

**Time to Complete:** 60 minutes
**Difficulty:** Entry-level (follow checklist)

```markdown
# Plugin Setup Guide - New Developer Checklist

Follow this guide to set up SoloManager's plugin ecosystem in 5 minutes.

**Estimated Time:** 5 minutes
**Difficulty:** Beginner-friendly
**Last Updated:** 2025-11-17

---

## Prerequisites Check (2 min)

Run this first to verify your environment:

### Windows
```powershell
# Run from PowerShell (Admin)
cd C:\Users\[YourUsername]\.claude
.\scripts\validate-plugins.ps1
```

Expected output:
```
✓ .NET 6 SDK installed: 6.0.x
✓ Node.js installed: 18.x
✓ SQL Server connection successful
✓ SQL_SERVER environment variable set
✓ TELERIK_LICENSE_PATH configured
```

If any FAIL: See "Troubleshooting" section below.

---

## Step 1: Clone Repository (1 min)

```bash
git clone https://github.com/[repo]/Solomanager-dev.git
cd Solomanager-dev-master
```

---

## Step 2: Configure Environment (1 min)

### Create .env.local File

Create file: `C:\Users\[YourUsername]\.env.local`

Content:
```bash
# SQL Server (ask team for current IP)
SQL_SERVER=4.151.208.93,1433
SQL_USER=solodevuser
SQL_PASSWORD=***ask-your-tech-lead***

# Telerik License
TELERIK_LICENSE_PATH=C:\Users\[YourUsername]\AppData\Roaming\Telerik\telerik-license.txt

# Optional: External APIs
QUICKBOOKS_API_KEY=***
BILL_COM_API_KEY=***
```

### Set Environment Variables

```powershell
[Environment]::SetEnvironmentVariable("SQL_SERVER", "4.151.208.93,1433")
[Environment]::SetEnvironmentVariable("SQL_USER", "solodevuser")
[Environment]::SetEnvironmentVariable("SQL_PASSWORD", "***")
```

**Restart VS Code after setting environment variables.**

---

## Step 3: Verify MCP Servers (1 min)

### Check .mcp.json

File: `C:\Users\[YourUsername]\apps\Solomanager-dev-master\.mcp.json`

Should contain:
```json
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": {...},
    "telerik-aspnetcoretag-assistant": {...}
  }
}
```

If missing:
1. Ask your tech lead for current .mcp.json
2. Copy to project root
3. Restart Claude Code

---

## Step 4: Open Project in Claude Code

1. Open Claude Code
2. File → Open Folder
3. Select: `C:\Users\[YourUsername]\apps\Solomanager-dev-master`
4. Wait 2 minutes for initialization

---

## Step 5: Test Plugin Integration (1 min)

Run this command in Claude Code:

```
I need to query the Users table from SoloManager_Dev database.
```

Expected: Claude Code uses `mssql` MCP to query database

If fails: See Troubleshooting below

---

## Troubleshooting

### "SQL connection failed"
**Problem:** Cannot connect to SQL Server

**Fix:**
1. Verify SQL_SERVER variable: `echo $env:SQL_SERVER`
2. Check password with tech lead
3. Test connection: `sqlcmd -S 4.151.208.93,1433 -U solodevuser -P "password"`

### "Telerik license not found"
**Problem:** MCP cannot find Telerik license

**Fix:**
1. Get license file from tech lead
2. Save to: `C:\Users\[YourUsername]\AppData\Roaming\Telerik\telerik-license.txt`
3. Update TELERIK_LICENSE_PATH environment variable

### "Cannot find module 'sqlite3'"
**Problem:** Node.js dependencies missing

**Fix:**
1. Install Node.js from nodejs.org
2. Restart Claude Code

### "npx: command not found"
**Problem:** NPM not in PATH

**Fix:**
1. Verify Node.js installation: `node --version`
2. Restart terminal/PowerShell
3. Check PATH includes Node.js bin directory

---

## Verify Everything Works

### Quick Test 1: Build Project
```powershell
cd C:\Users\[YourUsername]\apps\Solomanager-dev-master\Rogue.API
dotnet build
```

Should complete in <2 minutes

### Quick Test 2: Connect to Database
```bash
In Claude Code, ask: "How many users are in the database?"
```

Should return a number (uses mssql MCP)

### Quick Test 3: Test Agent
```bash
In Claude Code, ask: "I'm seeing N+1 queries in this code: [paste code]"
```

Should automatically invoke `efcore-migration-specialist`

---

## You're All Set!

Next steps:
1. Run `/build` command to compile solution
2. Read [AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md) to learn agents
3. Read [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) for quick reference
4. Join team Slack for questions

**Questions?** Ask your tech lead or post in #development channel
```

---

## Template 3: .env.example

**Time to Complete:** 10 minutes
**Difficulty:** Trivial (copy-paste)

```bash
# SoloManager Development Environment Configuration
# Copy this file to .env.local and fill in values
# WARNING: .env.local is gitignored - do NOT commit

# SQL Server Configuration
SQL_SERVER=4.151.208.93,1433
SQL_USER=solodevuser
SQL_PASSWORD=*** (ask your tech lead)

# Telerik UI Configuration
TELERIK_LICENSE_PATH=C:\Users\[YourUsername]\AppData\Roaming\Telerik\telerik-license.txt

# External API Integration (optional)
QUICKBOOKS_API_KEY=*** (ask tech lead if needed)
BILL_COM_API_KEY=*** (ask tech lead if needed)

# Development Settings
ENVIRONMENT=LOCAL
DEBUG_MODE=true
LOG_LEVEL=Debug

# Notes:
# - .env.local is git-ignored (safe for secrets)
# - Environment variables override appsettings.json
# - Restart Claude Code after changing this file
# - See docs/configuration/configuration.md for details
```

---

## Template 4: .claude/commands/build.md

**Time to Complete:** 15 minutes per command
**Difficulty:** Entry-level

```markdown
# /build

Compiles the SoloManager .NET 6 solution.

## Usage

```
/build [project] [configuration] [extra-args]
```

## Examples

```
/build                              # Build all projects (Debug)
/build Rogue.API                    # Build API only
/build Rogue.Web Release            # Build Web in Release mode
/build Rogue.API Release /p:WarningLevel=0  # Suppress warnings
```

## What This Does

1. Restores NuGet packages
2. Compiles C# source
3. Runs TypeScript build (if present)
4. Outputs binaries to `bin/[Configuration]/`

## Prerequisites

- .NET 6 SDK installed (`dotnet --version`)
- No build in progress
- 5 minutes
- ~2 GB disk space

## Common Issues

### "Cannot find 'dotnet'"
```powershell
# Install .NET 6 from https://dotnet.microsoft.com/download
dotnet --version  # Should show 6.0.x
```

### "NuGet restore failed"
```powershell
# Clear NuGet cache
dotnet nuget locals all --clear
# Retry build
```

### "Compilation errors in Entity Framework"
```powershell
# Remove bin/obj and retry
Remove-Item -Recurse bin, obj
dotnet build
```

## Next Steps

After successful build:
1. Run `/test` to verify tests pass
2. Run project in Visual Studio to debug
3. Check `docs/development/` for implementation guides
```

---

## Template 5: docs/development/AGENT_SELECTION_GUIDE.md

**Time to Complete:** 45 minutes
**Difficulty:** Entry-level (decision tree)

```markdown
# Agent Selection Guide - Choose Your Expert

This guide helps you pick the right agent for your task.

**Last Updated:** 2025-11-17

---

## Decision Tree

### I Found a Bug

```
What type of bug?

├─ "Page loads slowly"
│  └─ Use: sql-server-optimizer (if DB)
│     OR: telerik-ui-specialist (if UI)
│     OR: performance-engineer (global - if unsure)
│
├─ "Invoice amount is wrong"
│  └─ Use: construction-domain-expert (business logic)
│
├─ "API call times out"
│  └─ Use: api-resilience-specialist
│
├─ "The code has .Result or .Wait()"
│  └─ Use: dotnet-async-specialist
│
├─ "Getting 'NullReferenceException' in EF"
│  └─ Use: efcore-migration-specialist
│
├─ "Authorization check failed"
│  └─ Use: construction-domain-expert (custom RBAC)
│
├─ "Hangfire job keeps failing"
│  └─ Use: hangfire-specialist
│
└─ "Not sure?"
   └─ Use: debugging-expert (global fallback)
```

### I'm Implementing a Feature

```
What component?

├─ Backend API endpoint
│  └─ Use: dotnet-core-specialist (DI, startup)
│     OR: aspnet-mvc-specialist (routing, filters)
│
├─ Database schema change
│  └─ Use: efcore-migration-specialist
│
├─ Telerik UI component
│  └─ Use: telerik-ui-specialist
│
├─ Background job
│  └─ Use: hangfire-specialist
│
├─ External API integration
│  └─ Use: api-resilience-specialist
│
├─ Business logic
│  └─ Use: construction-domain-expert
│
└─ Architecture decision
   └─ Use: sequential-thinking (global)
```

### I Need to Optimize Code

```
Which layer?

├─ Database queries
│  └─ Use: sql-server-optimizer
│     OR: efcore-migration-specialist (EF-specific)
│
├─ C# async/await
│  └─ Use: dotnet-async-specialist
│
├─ Telerik UI rendering
│  └─ Use: telerik-ui-specialist
│
├─ API response time
│  └─ Use: api-resilience-specialist (external)
│     OR: aspnet-mvc-specialist (internal)
│
└─ Full stack (unsure which layer)
   └─ Use: sequential-thinking (analyze)
      THEN pick specific agent
```

---

## Scenario-Based Examples

### Scenario 1: "Query is slow (>2 seconds)"

**Steps:**
1. What's the query? → Show agent code
2. Is it Entity Framework?
   - YES: Use `efcore-migration-specialist`
   - NO: Use `sql-server-optimizer`
3. Fix suggested → Implement + test

### Scenario 2: "Invoice calculation differs from QuickBooks"

**Steps:**
1. Use `construction-domain-expert` → Understand invoice rules
2. Use `mssql` MCP → Check database values
3. Compare to QuickBooks → Why the difference?
4. Fix → Update calculation logic

### Scenario 3: "Page loads in 10 seconds"

**Analysis:** Multiple possible causes
1. Database slow? → `sql-server-optimizer`
2. API slow? → `api-resilience-specialist`
3. UI slow? → `telerik-ui-specialist`
4. Unsure? → `sequential-thinking` to analyze

### Scenario 4: "Getting 'NullReferenceException' in EF"

**Steps:**
1. Use `efcore-migration-specialist` → Likely EF pattern issue
2. Check: Missing includes? Lazy loading? Deleted entity?
3. Fix → Add .Include() or change query

---

## When to Use Global Agents

Project agents are domain-specific. Use **global agents** for:

| Use Case | Global Agent |
|----------|--------------|
| Test-Driven Development | `tdd-specialist` |
| Security assessment | `security-auditor` |
| Performance profiling | `performance-engineer` |
| Code review | `code-reviewer` |
| Git/PR workflows | `git-workflow-manager` |
| Documentation | `documentation-engineer` |

---

## Agent Not Working?

If agent doesn't solve problem:
1. Try different agent from same category
2. Use `sequential-thinking` to analyze issue
3. Ask tech lead in #development
4. Post in troubleshooting guide

---

## Reference

- All agents: [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)
- Setup issues: [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
- Troubleshooting: [PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)
```

---

## How to Use These Templates

1. **Copy the appropriate template** from above
2. **Customize with SoloManager specifics**
   - Replace `[YourUsername]` with actual user path
   - Replace `***` with actual credentials (in .env only)
   - Add team-specific details
3. **Create the file in correct location**
4. **Have someone review it**
5. **Test with new developer**
6. **Iterate based on feedback**

---

## Order of Implementation

1. **First:** `.env.example` (5 min) - Foundation for setup
2. **Second:** `PLUGIN_SETUP_GUIDE.md` (60 min) - Onboarding blocker
3. **Third:** `PLUGIN_REGISTRY.md` (30 min) - Discovery mechanism
4. **Fourth:** `AGENT_SELECTION_GUIDE.md` (45 min) - Decision support
5. **Then:** Commands (60 min) - Automation

---

## Quick Copy-Paste Starting Points

Each template above includes:
- Realistic examples for SoloManager
- Complete sections ready to customize
- Troubleshooting sections
- Reference links
- Quick test procedures

**Recommended approach:**
1. Copy template
2. Remove/replace placeholders
3. Add team-specific details
4. Have tech lead review
5. Test with new developer
6. Done!

---

*All templates ready for use | Fill in SoloManager specifics | Test before publishing*
