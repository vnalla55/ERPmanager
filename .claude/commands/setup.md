# Setup SoloManager Development Environment

Complete setup of development environment for new developers.

## Task

1. Verify prerequisites (Node.js, .NET 6, Git)
2. Check database connectivity
3. Verify MCP server configuration
4. Test project agents
5. Create .env.local from .env.example
6. Run initial build and test
7. Generate setup report

## Steps

### 1. Prerequisites Check

```bash
# Check Node.js
node --version  # Expected: v18.x or v20.x
npm --version   # Expected: 9.x or higher

# Check .NET 6
dotnet --version  # Expected: 6.0.xxx

# Check Git
git --version  # Expected: 2.x.x
```

### 2. Environment Configuration

```bash
# Create .env.local from template
cp .env.example .env.local

# Prompt user for:
# - Database username
# - Database password
# - Telerik license path
```

### 3. Database Connectivity

```bash
# Test MSSQL connection via MCP
# In Claude Code: mcp__mssql__list_table

# Expected: 64+ tables listed
```

### 4. Agent Verification

```bash
# Verify project agents exist
ls .claude/agents/

# Expected: 9 agent files
# - construction-domain-expert.md
# - efcore-migration-specialist.md
# - dotnet-async-specialist.md
# - sql-server-optimizer.md
# - api-resilience-specialist.md
# - telerik-ui-specialist.md
# - aspnet-mvc-specialist.md
# - hangfire-specialist.md
# - dotnet-core-specialist.md
```

### 5. Initial Build

```bash
# Restore and build
cd "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master"
dotnet restore Rogue.sln
dotnet build Rogue.sln --configuration Release
```

### 6. Run Tests

```bash
# Run test suite
dotnet test Rogue.sln --configuration Release --no-build
```

## Success Criteria

All checks must pass:
- ✅ Node.js 18+ installed
- ✅ .NET 6 SDK installed
- ✅ Git installed
- ✅ .env.local created with credentials
- ✅ MSSQL MCP connection works
- ✅ 9 project agents accessible
- ✅ Solution builds successfully (0 errors)
- ✅ Tests pass (or at least run without crashing)

## On Failure

If setup fails at any step:
1. Stop and report which step failed
2. Show specific error message
3. Provide troubleshooting steps for that specific failure
4. Offer to retry failed step after fix
5. Don't proceed to next steps until current step passes

## Troubleshooting Guide

**Node.js not found:**
- Download from https://nodejs.org/ (LTS version)
- Restart terminal after installation

**.NET 6 not found:**
- Download from https://dotnet.microsoft.com/download/dotnet/6.0
- Install SDK, not just runtime

**Database connection fails:**
- Check firewall/VPN access to 4.151.208.93:1433
- Verify credentials in .env.local
- Ask team lead for database access if needed

**Build fails:**
- Check for NuGet package restore issues
- Verify all dependencies installed
- Check for .NET version mismatch

**Tests fail:**
- This may be expected if database is empty
- Check if migrations need to be applied
- Verify database has test data

## Related Commands

- `/build` - Build solution after setup
- `/test` - Run tests after setup
- `/migrate` - Apply database migrations

## Post-Setup

After successful setup, read:
1. [PLUGIN_SETUP_GUIDE.md](../docs/development/PLUGIN_SETUP_GUIDE.md)
2. [AGENT_SELECTION_GUIDE.md](../docs/development/AGENT_SELECTION_GUIDE.md)
3. [PLUGIN_REGISTRY.md](../.claude/PLUGIN_REGISTRY.md)
