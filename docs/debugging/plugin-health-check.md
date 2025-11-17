# Plugin Health Check - Comprehensive Diagnostics

**Purpose:** Verify all plugin infrastructure is working correctly
**Run Time:** ~5 minutes
**Last Updated:** 2025-11-17

---

## Quick Health Check Commands

### 1. MCP Servers Health

```bash
# Test MSSQL Connection
mcp__mssql__list_table(parameters: ["dbo"])
# ✅ Expected: 64+ tables listed

# Test Sequential Thinking
# Ask Claude: "Use sequential thinking to calculate 15% of $1,234"
# ✅ Expected: Multi-step reasoning with detailed calculation

# Test Filesystem Access
mcp__filesystem__list_directory(path: "C:\\Users\\Stephen Baltazar\\Apps\\Solomanager-dev-master")
# ✅ Expected: List of project directories

# Test Playwright (if installed)
mcp__playwright__playwright_navigate(url: "https://example.com", headless: true)
# ✅ Expected: Browser automation successful

# Test Telerik MCP
# Ask Claude: "Generate a Telerik Grid for the Users table using HtmlHelper"
# ✅ Expected: Code generated with proper Telerik syntax
```

---

### 2. Project Agents Health

Test each of the 9 SoloManager-specific agents:

```bash
# Test construction-domain-expert
# Say: "Use construction-domain-expert to list common job ticket statuses"
# ✅ Expected: Business logic explanation with domain expertise

# Test efcore-migration-specialist
# Say: "Use efcore-migration-specialist to explain how to add an index"
# ✅ Expected: EF Core migration instructions

# Test dotnet-async-specialist
# Say: "Use dotnet-async-specialist to explain async/await best practices"
# ✅ Expected: Async pattern guidance

# Test sql-server-optimizer
# Say: "Use sql-server-optimizer to explain query optimization"
# ✅ Expected: SQL Server performance guidance

# Test api-resilience-specialist
# Say: "Use api-resilience-specialist to explain retry patterns"
# ✅ Expected: Resilience pattern explanation

# Test telerik-ui-specialist
# Say: "Use telerik-ui-specialist to explain Grid server-side paging"
# ✅ Expected: Telerik-specific guidance

# Test aspnet-mvc-specialist
# Say: "Use aspnet-mvc-specialist to explain routing patterns"
# ✅ Expected: MVC-specific guidance

# Test hangfire-specialist
# Say: "Use hangfire-specialist to explain recurring job setup"
# ✅ Expected: Hangfire configuration guidance

# Test dotnet-core-specialist
# Say: "Use dotnet-core-specialist to explain dependency injection"
# ✅ Expected: .NET 6 DI guidance
```

---

### 3. Configuration Files Check

```bash
# Verify MCP configuration files exist
ls -la "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.mcp.json"
ls -la "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\solomanager.mcp.json"
ls -la "C:\Users\Stephen Baltazar\.claude\claude_code_config.json"

# Verify .env.local exists (not .env.example)
ls -la "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.env.local"

# Verify project agents directory
ls -la "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\agents\"
# ✅ Expected: 9 .md files

# Verify commands directory
ls -la "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.claude\commands\"
# ✅ Expected: 5 .md files (build.md, test.md, migrate.md, setup.md, debug-db.md)
```

---

### 4. Plugin Installation Status

```bash
# Check installed plugins count
# File: C:\Users\Stephen Baltazar\.claude\plugins\installed_plugins.json
# Current: 35 plugins registered
# Total available: 66 plugins
# Missing: 31 plugins (47% installation rate)

# List missing plugins (from debugging analysis):
- agent-orchestration
- arm-cortex-microcontrollers
- blockchain-web3
- business-analytics
- code-refactoring
- codebase-cleanup
- content-marketing
- context-management
- customer-sales-automation
- data-validation-suite
- developer-essentials
- distributed-debugging
- documentation-generation
- error-diagnostics
- frontend-mobile-security
- functional-programming
- game-development
- hr-legal-compliance
- julia-development
- jvm-languages
- machine-learning-ops
- multi-platform-apps
- performance-testing-review
- quantitative-trading
- seo-analysis-monitoring
- seo-content-creation
- seo-technical-optimization
- shell-scripting
- systems-programming
- team-collaboration
- web-scripting
```

---

## Automated Health Check Script

### PowerShell Version

```powershell
# Save as: plugin-health-check.ps1

Write-Host "=== SoloManager Plugin Health Check ===" -ForegroundColor Cyan
Write-Host ""

# 1. Check prerequisites
Write-Host "1. Checking Prerequisites..." -ForegroundColor Yellow
$hasNode = Get-Command node -ErrorAction SilentlyContinue
$hasDotnet = Get-Command dotnet -ErrorAction SilentlyContinue
$hasGit = Get-Command git -ErrorAction SilentlyContinue

if ($hasNode) {
    Write-Host "  ✅ Node.js: $(node --version)" -ForegroundColor Green
} else {
    Write-Host "  ❌ Node.js: Not found" -ForegroundColor Red
}

if ($hasDotnet) {
    Write-Host "  ✅ .NET: $(dotnet --version)" -ForegroundColor Green
} else {
    Write-Host "  ❌ .NET: Not found" -ForegroundColor Red
}

if ($hasGit) {
    Write-Host "  ✅ Git: $(git --version)" -ForegroundColor Green
} else {
    Write-Host "  ❌ Git: Not found" -ForegroundColor Red
}
Write-Host ""

# 2. Check configuration files
Write-Host "2. Checking Configuration Files..." -ForegroundColor Yellow

$projectRoot = "C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master"
$globalConfig = "C:\Users\Stephen Baltazar\.claude"

$configFiles = @(
    "$projectRoot\.mcp.json",
    "$projectRoot\solomanager.mcp.json",
    "$projectRoot\.env.local",
    "$projectRoot\.env.example",
    "$globalConfig\claude_code_config.json",
    "$globalConfig\settings.local.json"
)

foreach ($file in $configFiles) {
    if (Test-Path $file) {
        Write-Host "  ✅ $(Split-Path $file -Leaf)" -ForegroundColor Green
    } else {
        Write-Host "  ❌ $(Split-Path $file -Leaf) - Missing" -ForegroundColor Red
    }
}
Write-Host ""

# 3. Check project agents
Write-Host "3. Checking Project Agents..." -ForegroundColor Yellow

$agentsPath = "$projectRoot\.claude\agents"
if (Test-Path $agentsPath) {
    $agentCount = (Get-ChildItem "$agentsPath\*.md" -ErrorAction SilentlyContinue | Measure-Object).Count
    if ($agentCount -eq 9) {
        Write-Host "  ✅ All 9 project agents found" -ForegroundColor Green
    } else {
        Write-Host "  ⚠️  Found $agentCount agents (expected 9)" -ForegroundColor Yellow
    }
} else {
    Write-Host "  ❌ Agents directory not found" -ForegroundColor Red
}
Write-Host ""

# 4. Check slash commands
Write-Host "4. Checking Slash Commands..." -ForegroundColor Yellow

$commandsPath = "$projectRoot\.claude\commands"
if (Test-Path $commandsPath) {
    $commandCount = (Get-ChildItem "$commandsPath\*.md" -ErrorAction SilentlyContinue | Measure-Object).Count
    if ($commandCount -ge 5) {
        Write-Host "  ✅ $commandCount slash commands found" -ForegroundColor Green
        Get-ChildItem "$commandsPath\*.md" | ForEach-Object {
            Write-Host "     - $($_.BaseName)" -ForegroundColor Gray
        }
    } else {
        Write-Host "  ⚠️  Found $commandCount commands (expected 5+)" -ForegroundColor Yellow
    }
} else {
    Write-Host "  ❌ Commands directory not found" -ForegroundColor Red
}
Write-Host ""

# 5. Check plugin installation
Write-Host "5. Checking Plugin Installation..." -ForegroundColor Yellow

$installedPlugins = "$globalConfig\plugins\installed_plugins.json"
if (Test-Path $installedPlugins) {
    $content = Get-Content $installedPlugins -Raw | ConvertFrom-Json
    $installedCount = ($content.PSObject.Properties | Measure-Object).Count
    Write-Host "  ✅ $installedCount plugins installed (66 available)" -ForegroundColor Green

    if ($installedCount -lt 66) {
        $missing = 66 - $installedCount
        Write-Host "  ⚠️  $missing plugins not installed (47% missing)" -ForegroundColor Yellow
    }
} else {
    Write-Host "  ❌ installed_plugins.json not found" -ForegroundColor Red
}
Write-Host ""

# 6. Summary
Write-Host "=== Health Check Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "  1. Test MCP servers in Claude Code (mcp__mssql__list_table)" -ForegroundColor Gray
Write-Host "  2. Test project agents (Use construction-domain-expert)" -ForegroundColor Gray
Write-Host "  3. Run /build command to verify build system" -ForegroundColor Gray
Write-Host "  4. Review docs/development/PLUGIN_SETUP_GUIDE.md" -ForegroundColor Gray
Write-Host ""
```

---

### Bash Version

```bash
#!/bin/bash
# Save as: plugin-health-check.sh

echo "=== SoloManager Plugin Health Check ==="
echo ""

# 1. Check prerequisites
echo "1. Checking Prerequisites..."
command -v node >/dev/null 2>&1 && echo "  ✅ Node.js: $(node --version)" || echo "  ❌ Node.js: Not found"
command -v dotnet >/dev/null 2>&1 && echo "  ✅ .NET: $(dotnet --version)" || echo "  ❌ .NET: Not found"
command -v git >/dev/null 2>&1 && echo "  ✅ Git: $(git --version)" || echo "  ❌ Git: Not found"
echo ""

# 2. Check configuration files
echo "2. Checking Configuration Files..."
PROJECT_ROOT="/c/Users/Stephen Baltazar/Apps/Solomanager-dev-master"
GLOBAL_CONFIG="/c/Users/Stephen Baltazar/.claude"

declare -a CONFIG_FILES=(
    "$PROJECT_ROOT/.mcp.json"
    "$PROJECT_ROOT/solomanager.mcp.json"
    "$PROJECT_ROOT/.env.local"
    "$PROJECT_ROOT/.env.example"
    "$GLOBAL_CONFIG/claude_code_config.json"
    "$GLOBAL_CONFIG/settings.local.json"
)

for file in "${CONFIG_FILES[@]}"; do
    if [ -f "$file" ]; then
        echo "  ✅ $(basename "$file")"
    else
        echo "  ❌ $(basename "$file") - Missing"
    fi
done
echo ""

# 3. Check project agents
echo "3. Checking Project Agents..."
AGENTS_PATH="$PROJECT_ROOT/.claude/agents"
if [ -d "$AGENTS_PATH" ]; then
    AGENT_COUNT=$(ls -1 "$AGENTS_PATH"/*.md 2>/dev/null | wc -l)
    if [ "$AGENT_COUNT" -eq 9 ]; then
        echo "  ✅ All 9 project agents found"
    else
        echo "  ⚠️  Found $AGENT_COUNT agents (expected 9)"
    fi
else
    echo "  ❌ Agents directory not found"
fi
echo ""

# 4. Check slash commands
echo "4. Checking Slash Commands..."
COMMANDS_PATH="$PROJECT_ROOT/.claude/commands"
if [ -d "$COMMANDS_PATH" ]; then
    COMMAND_COUNT=$(ls -1 "$COMMANDS_PATH"/*.md 2>/dev/null | wc -l)
    if [ "$COMMAND_COUNT" -ge 5 ]; then
        echo "  ✅ $COMMAND_COUNT slash commands found"
        ls -1 "$COMMANDS_PATH"/*.md 2>/dev/null | while read file; do
            echo "     - $(basename "$file" .md)"
        done
    else
        echo "  ⚠️  Found $COMMAND_COUNT commands (expected 5+)"
    fi
else
    echo "  ❌ Commands directory not found"
fi
echo ""

# 5. Summary
echo "=== Health Check Complete ==="
echo ""
echo "Next Steps:"
echo "  1. Test MCP servers in Claude Code (mcp__mssql__list_table)"
echo "  2. Test project agents (Use construction-domain-expert)"
echo "  3. Run /build command to verify build system"
echo "  4. Review docs/development/PLUGIN_SETUP_GUIDE.md"
echo ""
```

---

## Expected Results

### All Green (✅)
```
=== SoloManager Plugin Health Check ===

1. Checking Prerequisites...
  ✅ Node.js: v20.x.x
  ✅ .NET: 6.0.xxx
  ✅ Git: 2.x.x

2. Checking Configuration Files...
  ✅ .mcp.json
  ✅ solomanager.mcp.json
  ✅ .env.local
  ✅ .env.example
  ✅ claude_code_config.json
  ✅ settings.local.json

3. Checking Project Agents...
  ✅ All 9 project agents found

4. Checking Slash Commands...
  ✅ 5 slash commands found
     - build
     - test
     - migrate
     - setup
     - debug-db

5. Checking Plugin Installation...
  ✅ 35 plugins installed (66 available)
  ⚠️  31 plugins not installed (47% missing)

=== Health Check Complete ===
```

---

## Troubleshooting Common Issues

### Issue: "Node.js not found"
```bash
# Install Node.js LTS
Download from: https://nodejs.org/
# Restart terminal after installation
```

### Issue: ".env.local missing"
```bash
cp .env.example .env.local
# Edit .env.local with your credentials
```

### Issue: "Agents directory not found"
```bash
# Verify you're in the correct project directory
pwd
# Should show: /c/Users/Stephen Baltazar/Apps/Solomanager-dev-master

# Check if .claude directory exists
ls -la .claude/
```

### Issue: "MCP connection failed"
```bash
# Test connection string in solomanager.mcp.json
# Verify database credentials in .env.local
# Check network access to database server
```

---

## Continuous Monitoring

Run this health check:
- After fresh clone
- After plugin updates
- After configuration changes
- Weekly (automated via CI/CD)
- Before major deployments

---

**See Also:**
- [PLUGIN_SETUP_GUIDE.md](../development/PLUGIN_SETUP_GUIDE.md) - Initial setup
- [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) - Plugin reference
- [CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md](./CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md) - Detailed debugging
