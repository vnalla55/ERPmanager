# SoloManager Plugin Setup Guide

**🎯 Goal:** Set up Claude Code plugins in 5 minutes
**👥 Audience:** New developers, teammates, future you
**📅 Last Updated:** 2025-11-17

---

## Quick Start (TL;DR - 5 Minutes)

```bash
# 1. Verify prerequisites (1 min)
node --version  # Should be v18+ or v20+
dotnet --version # Should be 6.0+

# 2. Copy environment template (1 min)
cp .env.example .env.local
# Edit .env.local with your credentials

# 3. Verify MCP connections (2 min)
# Open Claude Code
# Run: mcp__mssql__list_table
# Should see 64+ database tables

# 4. Test project agents (1 min)
# In Claude Code, say: "Use the construction-domain-expert agent to list all job ticket statuses"

# ✅ Done! If all 4 steps work, you're ready.
```

---

## Step-by-Step Setup

### Prerequisites Check (1 minute)

**Required Software:**
- ✅ Node.js 18+ or 20+ (for Telerik MCP servers)
- ✅ .NET 6 SDK (for MSSQL MCP server)
- ✅ Git Bash or PowerShell
- ✅ Claude Code installed

**Verify:**
```bash
node --version
# Expected: v18.x.x or v20.x.x

npm --version
# Expected: 9.x.x or higher

dotnet --version
# Expected: 6.0.xxx

git --version
# Expected: 2.x.x or higher
```

**If Missing:**
- Node.js: Download from https://nodejs.org/ (LTS version)
- .NET 6: Download from https://dotnet.microsoft.com/download/dotnet/6.0
- Claude Code: Install from VS Code extensions or https://claude.com/claude-code

---

### Environment Configuration (2 minutes)

**Step 1: Create `.env.local` file**

```bash
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master
cp .env.example .env.local
```

**Step 2: Edit `.env.local` with your credentials**

Open `.env.local` in your editor and fill in:

```bash
# Database Configuration
MSSQL_CONNECTION_STRING=Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true

# Telerik License Path
TELERIK_LICENSE_PATH=C:\\Users\\YOUR_USERNAME\\AppData\\Roaming\\Telerik\\telerik-license.txt
```

**Replace:**
- `YOUR_USERNAME` → Your database username (ask team lead)
- `YOUR_PASSWORD` → Your database password (ask team lead)
- `YOUR_USERNAME` → Your Windows username

**Important:** ⚠️ NEVER commit `.env.local` to git! It's already in `.gitignore`.

---

### Verify MCP Servers (2 minutes)

**Step 1: Start Claude Code**

Open VS Code or your Claude Code interface.

**Step 2: Test MSSQL Connection**

In Claude Code, type or say:
```
Test the MSSQL connection by listing all tables in the dbo schema.
```

Expected result:
```
✅ 64+ tables listed (Users, Projects, JobTickets, etc.)
```

If you see an error:
- Check `.mcp.json` or `solomanager.mcp.json` has correct CONNECTION_STRING
- Verify database credentials in `.env.local`
- Check network access to `4.151.208.93:1433`

**Step 3: Test Telerik MCPs**

```
Use the telerik-aspnetcorehtml-assistant to generate a Grid component.
```

Expected result:
```
✅ Code generated for Telerik Grid
```

If you see "license error":
- Check TELERIK_LICENSE_PATH in `.env.local`
- Verify `telerik-license.txt` file exists at that path
- Ask team lead for license file if missing

**Step 4: Test Sequential Thinking**

```
Use sequential thinking to solve: What's 15% of $1,234?
```

Expected result:
```
✅ Multi-step calculation with detailed reasoning
```

---

### Verify Project Agents (1 minute)

**Test Construction Domain Expert:**
```
Use the construction-domain-expert agent to explain the job ticket approval workflow.
```

Expected result:
```
✅ Detailed explanation of SoloManager's job ticket approval process
```

**Test EF Core Migration Specialist:**
```
Use the efcore-migration-specialist agent to explain how to add a new column to the Users table.
```

Expected result:
```
✅ Step-by-step migration creation guide
```

If agents don't work:
- Check `.claude/agents/` directory exists in project
- Verify agent files are present (`construction-domain-expert.md`, etc.)
- See [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) for full agent list

---

## Common Setup Issues

### Issue 1: "MSSQL connection failed"

**Symptoms:**
- `mcp__mssql__list_table` returns error
- "Connection refused" or "Login failed"

**Solutions:**
1. Check `solomanager.mcp.json` has correct `CONNECTION_STRING`
2. Verify `.env.local` has correct database credentials
3. Test database connection directly:
```bash
sqlcmd -S 4.151.208.93,1433 -U solodevuser -P YOUR_PASSWORD -d SoloManager_Dev -Q "SELECT COUNT(*) FROM Users"
```
4. Check firewall/VPN access to `4.151.208.93:1433`

---

### Issue 2: "Telerik license error"

**Symptoms:**
- Telerik MCP tools fail with license error
- "License file not found"

**Solutions:**
1. Ask team lead for `telerik-license.txt` file
2. Place in `C:\Users\YOUR_USERNAME\AppData\Roaming\Telerik\`
3. Update `.env.local` with correct path
4. Restart Claude Code

---

### Issue 3: "Agent not found"

**Symptoms:**
- "Agent type 'construction-domain-expert' not found"
- Agent invocation fails

**Solutions:**
1. Check you're in the SoloManager project directory
2. Verify `.claude/agents/` exists with 9 agent files:
```bash
ls .claude/agents/
# Should show: construction-domain-expert.md, efcore-migration-specialist.md, etc.
```
3. Use exact agent name from [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)

---

### Issue 4: "npm not found" or "npx not found"

**Symptoms:**
- Telerik MCP fails with "command not found"
- Node.js tools unavailable

**Solutions:**
1. Install Node.js: https://nodejs.org/ (LTS version)
2. Restart terminal/Claude Code after installation
3. Verify with `node --version` and `npm --version`

---

### Issue 5: "Permission denied" errors

**Symptoms:**
- Cannot write to `.env.local`
- Cannot access certain directories

**Solutions:**
1. Run as administrator (Windows)
2. Check file permissions:
```bash
ls -la .env.local
# Should be: -rw-r--r--
```
3. Change permissions if needed:
```bash
chmod 644 .env.local
```

---

## Configuration Files Reference

| File | Purpose | Commit to Git? |
|------|---------|----------------|
| `.mcp.json` | Project-agnostic MCP servers (Telerik, sequential-thinking) | ✅ YES |
| `solomanager.mcp.json` | SoloManager-specific MCP (MSSQL) | ✅ YES (without credentials) |
| `.env.local` | Your personal credentials | ❌ NO (in .gitignore) |
| `.env.example` | Template for .env.local | ✅ YES |
| `.claude/agents/` | Project-specific agents | ✅ YES |
| `.claude/PLUGIN_REGISTRY.md` | Global plugin registry | ✅ YES (global config) |

---

## Next Steps After Setup

**1. Read Documentation:**
- [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) - All available plugins
- [AGENT_SELECTION_GUIDE.md](./AGENT_SELECTION_GUIDE.md) - Which agent to use when
- [Error-Specialist Mapping](../specialists/error-specialist-mapping.md) - Auto-invocation rules

**2. Try Common Tasks:**
- Query database: `mcp__mssql__read_data(query: "SELECT TOP 10 * FROM Users")`
- Validate business logic: Use `construction-domain-expert` agent
- Optimize SQL: Use `sql-server-optimizer` agent
- Generate Telerik UI: Use `telerik-aspnetcorehtml-assistant`

**3. Explore Slash Commands (Coming Soon):**
```
/build    # Build SoloManager solution
/test     # Run test suite
/migrate  # Create EF Core migration
```

---

## Quick Health Check

Run this to verify everything is working:

```bash
# 1. Database connection
echo "Testing MSSQL..."
# In Claude Code: mcp__mssql__list_table

# 2. Project agents
echo "Testing construction-domain-expert..."
# In Claude Code: "Use construction-domain-expert to list invoice statuses"

# 3. Telerik tools
echo "Testing Telerik MCP..."
# In Claude Code: "Generate a Telerik Grid for Users table"

# ✅ If all 3 work, setup is complete!
```

---

## Getting Help

**Problem not listed above?**

1. Check [Troubleshooting Guide](../troubleshooting.md)
2. Check [Plugin DX Analysis](./PLUGIN_DX_ANALYSIS.md) (comprehensive issues list)
3. Check [Plugin Loading Debug Guide](../debugging/CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md)
4. Ask team on Slack #solomanager-dev
5. Create GitHub issue with error message and steps to reproduce

**Document Updates:**
If you find a setup issue not listed here, please:
1. Fix the issue
2. Document the solution
3. Update this guide
4. Commit to repository

---

**Maintained By:** Stephen Baltazar
**Last Updated:** 2025-11-17
**Next Review:** 2025-12-01
