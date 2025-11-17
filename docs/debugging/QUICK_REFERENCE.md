# Claude Code Plugin Loading - Quick Reference

**Created:** November 17, 2025
**Purpose:** Quick lookup for specific plugin loading issues
**Use:** When plugins aren't working, check here first

---

## 5 Failure Points At A Glance

### 1. Configuration Parsing
**Symptom:** No plugins load or only some load
**Check:** Are both .mcp.json files using consistent schema keys?
```bash
grep -o '"[a-zA-Z]*Servers"' *.mcp.json
# Should output same key for both files
```
**Fix:** Standardize to use "mcpServers" in all config files

---

### 2. Environment Variables
**Symptom:** Plugin initializes but fails immediately
**Check:** Are required env vars set?
```bash
echo "TELERIK_LICENSE_PATH=$TELERIK_LICENSE_PATH"
echo "CONNECTION_STRING=$CONNECTION_STRING"
```
**Fix:** Export missing variables before starting Claude Code

---

### 3. Command Execution
**Symptom:** "Command not found" or "File not found" error
**Check:** Do required commands exist?
```bash
which npm npx node dotnet
ls -la "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe"
```
**Fix:** Install missing dependencies or build MSSQL project

---

### 4. Server Initialization
**Symptom:** Plugin appears but tools are "loading..." forever or timeout after 30s
**Check:** Enable verbose logging
```bash
export DEBUG=mcp:*
# Then start Claude Code and check logs
```
**Fix:** Check server logs, increase timeout, reduce plugin count

---

### 5. Batch Loading Race Condition
**Symptom:** Different plugins available each restart, inconsistent results
**Check:** Test with only 1 plugin enabled
```json
// .mcp.json - disable all but one
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": { ... }
    // Remove other plugins temporarily
  }
}
```
**Fix:** Load plugins sequentially instead of in parallel, or reduce count

---

## Quick Diagnosis

**No plugins load at all:**
1. Check .mcp.json exists in project root
2. Check JSON syntax is valid
3. Check schema keys match (mcpServers vs servers)

**Some plugins missing:**
1. Check environment variables set
2. Verify file paths exist
3. Check command dependencies installed

**Plugins load but tools don't work:**
1. Verify CONNECTION_STRING not empty
2. Check MSSQL database accessible
3. Verify Telerik license valid

**Inconsistent results per restart:**
1. Reduce plugin count to test
2. Enable verbose logging
3. Check system resources during startup

---

## File Locations

```
Config files:
  C:\Users\Stephen Baltazar\.mcp.json (global)
  C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.mcp.json (project)
  C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\solomanager.mcp.json (project)

Debug files:
  docs/debugging/CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md (comprehensive guide)
  docs/debugging/PLUGIN_LOADING_FAILURE_ANALYSIS.md (detailed analysis)
  docs/debugging/check_plugin_loading.sh (diagnostic script)
```

---

## Enable Diagnostic Logging

```bash
# Linux/Mac/Git Bash
export DEBUG=mcp:*
export DEBUG_COLORS=true
claude-code

# Windows PowerShell
$env:DEBUG = "mcp:*"
$env:DEBUG_COLORS = "true"
claude-code

# Then check logs in:
# <Claude Code installation>/logs/
# or
# ~/.claude/logs/
```

---

## Most Common Issues & Quick Fixes

### Issue: "TELERIK_LICENSE_PATH not found"
**Fix:**
```bash
export TELERIK_LICENSE_PATH="C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt"
```

### Issue: "CONNECTION_STRING not provided"
**Fix:** Update solomanager.mcp.json:
```json
{
  "servers": {
    "MSSQL MCP": {
      "env": {
        "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword"
      }
    }
  }
}
```

### Issue: "command not found: npx"
**Fix:**
```bash
# Install Node.js from https://nodejs.org/
# Then verify:
npm --version
npx --version
```

### Issue: "Cannot find MssqlMcp.exe"
**Fix:**
```bash
# Build the MSSQL MCP project
cd ~/SQL-AI-samples/MssqlMcp/dotnet
dotnet build -c Debug
```

### Issue: Plugins load inconsistently
**Fix:** Disable all but one plugin in .mcp.json, test individually, then add one at a time

---

## Testing Procedure

**Step 1:** Test one plugin in isolation
```json
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
      "env": { "TELERIK_LICENSE_PATH": "..." }
    }
  }
}
```
- Start Claude Code
- Verify plugin loads
- Check tools available
- Move to next plugin

**Step 2:** Test batch loading
- Enable all plugins
- Start Claude Code
- Verify all tools available
- Restart 3 times, compare results
- Should be identical each time

**Step 3:** Monitor resources
```bash
watch -n 0.5 'free -h; ps aux | grep -E "(npx|MssqlMcp|claude)" | grep -v grep'
```
- Should see processes start one by one
- Memory usage should stabilize
- CPU usage spike then decrease

---

## Contact Points for Further Help

1. **Telerik Issues:** Check `@progress/telerik-aspnetcore-html-mcp` package logs
2. **MSSQL Issues:** Check `C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\` project
3. **Claude Code Issues:** Check Claude Code logs and GitHub issues

---

**Last Updated:** November 17, 2025
**Maintenance:** Update when new plugins are added or schemas change
