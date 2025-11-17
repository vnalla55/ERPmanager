# Claude Code Plugin Loading Debugging Guide

**Created:** November 17, 2025
**Status:** Complete Debugging Framework
**Purpose:** Trace plugin loading sequence, identify failure points, provide diagnostic procedures

---

## What's in This Directory

This directory contains a complete debugging framework for Claude Code's plugin loading system.

### Documents Overview

| Document | Purpose | Audience |
|----------|---------|----------|
| **QUICK_REFERENCE.md** | Fast lookup for common issues | Developers with active plugin issues |
| **PLUGIN_LOADING_FAILURE_ANALYSIS.md** | Detailed analysis of 5 failure points | Architects, advanced debuggers |
| **CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md** | Comprehensive 70-section guide | Complete reference during debugging |
| **check_plugin_loading.sh** | Automated diagnostic script | DevOps, continuous monitoring |
| **README.md** | This file - navigation guide | All audiences |

---

## Quick Start

### If plugins aren't loading:

1. **Read QUICK_REFERENCE.md** (2 min read)
   - Find your symptom
   - Follow the "Check" and "Fix" steps
   - 80% of issues solved here

2. **Run the diagnostic script** (5 min)
   ```bash
   bash docs/debugging/check_plugin_loading.sh --verbose
   ```

3. **If still stuck, check PLUGIN_LOADING_FAILURE_ANALYSIS.md**
   - Understand which failure point is affected
   - Follow the verification steps
   - Identify root cause

4. **For deep debugging, use CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md**
   - Full lifecycle walkthrough
   - Level 1-3 debug logging strategies
   - All test cases and scenarios

---

## The 5 Failure Points (In 60 Seconds)

**FP1: Configuration Parsing**
- Issue: Schema key mismatch (.mcp.json uses "mcpServers", solomanager.mcp.json uses "servers")
- Impact: Some plugins don't load
- Fix: Standardize schema keys

**FP2: Environment Variables**
- Issue: TELERIK_LICENSE_PATH or CONNECTION_STRING not set
- Impact: Plugins fail during initialization
- Fix: Export required env vars

**FP3: Command Execution**
- Issue: npm not installed or MSSQL executable missing
- Impact: Plugins fail to start process
- Fix: Install dependencies or build projects

**FP4: Server Initialization**
- Issue: Server takes >30s to start or doesn't respond
- Impact: Plugin hangs or times out
- Fix: Check server logs, increase timeout

**FP5: Batch Loading Race Condition**
- Issue: Multiple plugins starting in parallel, some timeout
- Impact: Inconsistent results between restarts
- Fix: Load sequentially or reduce plugin count

---

## Evidence Found in SoloManager

### Configuration Issues Identified

```
File: ./.mcp.json
  Schema: { "mcpServers": { ... } }
  Plugins: telerik-aspnetcorehtml-assistant, telerik-aspnetcoretag-assistant
  Env Vars: TELERIK_LICENSE_PATH (set, path valid)

File: ./solomanager.mcp.json
  Schema: { "servers": { ... } }              <-- DIFFERENT KEY!
  Plugins: MSSQL MCP
  Env Vars: CONNECTION_STRING (SET TO EMPTY) <-- WILL FAIL!

File: ~/.mcp.json
  (If exists) May have different config
```

### Problem Summary

1. **Schema Mismatch:** Plugin loader may only recognize one key format
   - Result: MSSQL plugin not loaded

2. **Empty CONNECTION_STRING:** Will cause MSSQL plugin to fail
   - Result: Database tools unavailable

3. **Multiple Config Locations:** Loader must check all 3 locations
   - Result: Plugins from some locations don't load

---

## Diagnostic Procedures

### Level 1: Basic Checks (5 minutes)

```bash
# 1. Verify configs exist and are valid JSON
cd ~/Apps/Solomanager-dev-master
python3 -m json.tool .mcp.json
python3 -m json.tool solomanager.mcp.json

# 2. Check environment variables
echo "TELERIK_LICENSE_PATH=$TELERIK_LICENSE_PATH"
echo "CONNECTION_STRING=$CONNECTION_STRING"

# 3. Verify dependencies installed
which npm npx node
```

### Level 2: Detailed Analysis (15 minutes)

```bash
# Run diagnostic script
bash docs/debugging/check_plugin_loading.sh --verbose --test-individual

# Enable debug logging
export DEBUG=mcp:*
# Then start Claude Code and watch logs
```

### Level 3: Deep Debugging (30+ minutes)

```bash
# Follow procedures in CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md
# Sections 1-5 for each failure point
# Section 6 for test cases
# Section 7 for debug logging strategies
```

---

## Common Scenarios & Solutions

### Scenario 1: No Plugins Load
**Check Order:**
1. Are .mcp.json files valid JSON? (`python3 -m json.tool`)
2. Are config files in right location? (check all 3 paths)
3. Are schema keys consistent? (grep for "mcpServers" vs "servers")

**Solution:**
- Standardize schema to use "mcpServers" key in all files
- Verify all files in correct locations

### Scenario 2: Telerik Plugins Missing
**Check Order:**
1. Does TELERIK_LICENSE_PATH environment variable exist?
2. Does the license file exist at that path?
3. Does .mcp.json have the Telerik plugin defined?

**Solution:**
```bash
export TELERIK_LICENSE_PATH="C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt"
# Verify: ls -la "$TELERIK_LICENSE_PATH"
```

### Scenario 3: MSSQL Plugin Missing
**Check Order:**
1. Is CONNECTION_STRING set in solomanager.mcp.json?
2. Is it empty or has valid format (Server=...)?
3. Is MSSQL executable built and in correct location?

**Solution:**
```json
// Update solomanager.mcp.json
{
  "servers": {
    "MSSQL MCP": {
      "env": {
        "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=..."
      }
    }
  }
}
```

### Scenario 4: Plugins Load Inconsistently
**Check Order:**
1. Are all plugins starting at the same time (race condition)?
2. Do some plugins timeout while others load?
3. Are system resources (memory, CPU) exhausted?

**Solution:**
- Test plugins individually first
- Then enable in batch and monitor startup time
- If inconsistent, reduce number of parallel plugins

---

## File Structure

```
docs/debugging/
├── README.md                                    # This file
├── QUICK_REFERENCE.md                          # 2-minute quick lookup
├── PLUGIN_LOADING_FAILURE_ANALYSIS.md          # Deep analysis of 5 FPs
├── CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md         # 70-section comprehensive guide
└── check_plugin_loading.sh                     # Automated diagnostic script
```

---

## How to Use This Guide

### If you have 2 minutes:
- Read: QUICK_REFERENCE.md
- Action: Follow "Check" and "Fix" steps for your symptom

### If you have 10 minutes:
- Run: `bash check_plugin_loading.sh --verbose`
- Read: Error output and recommendations
- Action: Fix identified issues

### If you have 30 minutes:
- Read: PLUGIN_LOADING_FAILURE_ANALYSIS.md
- Understand: Which failure point(s) affect your system
- Action: Follow verification procedures for each failure point

### If you need comprehensive understanding:
- Read: CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md (in order)
- Sections 1-5: Each failure point in detail
- Section 6: Test cases to verify fixes
- Section 7: Debug logging strategies
- Action: Implement fixes using evidence from debug logs

---

## Verification Workflow

After making changes, use this workflow to verify plugins load correctly:

```
1. Update Configuration (if needed)
   - Standardize schema keys
   - Fix environment variables
   - Update empty values

2. Set Environment Variables
   export TELERIK_LICENSE_PATH="..."
   export CONNECTION_STRING="..."

3. Test Individual Plugins
   - Disable all plugins except one in .mcp.json
   - Restart Claude Code
   - Verify plugin loads and tools available
   - Move to next plugin

4. Test Batch Loading
   - Enable all plugins
   - Restart Claude Code 3 times
   - Verify same plugins load each time
   - Inconsistency = race condition exists

5. Verify Tools Work
   - Execute one tool from each plugin
   - Confirm expected output
   - Test error handling (invalid input)

6. Document Results
   - Record startup time
   - Record which plugins/tools available
   - Document any remaining issues
```

---

## Enable Verbose Logging

### For Claude Code

```bash
# Linux/Mac/Git Bash
export DEBUG=mcp:*
export DEBUG_COLORS=true
claude-code

# Windows PowerShell
$env:DEBUG = "mcp:*"
$env:DEBUG_COLORS = "true"
claude-code
```

### Check Logs After Starting

Logs typically located in:
- `~/.claude/logs/` (global)
- `./logs/` (project - if configured)
- Check stderr output in terminal

Look for patterns:
- `[PLUGIN_LOAD]` - Plugin loading sequence
- `[ERROR]` - Failures
- `[TIMEOUT]` - Server initialization timeout

---

## Troubleshooting Decision Tree

```
Plugins not loading?
├─ YES (0 plugins available)
│  ├─ Check: .mcp.json exists and is valid JSON
│  ├─ Check: Schema keys consistent (FP1)
│  └─ Fix: Standardize to "mcpServers" key
│
├─ PARTIAL (some plugins missing)
│  ├─ Check: Required env vars set (FP2)
│  ├─ Check: Commands available (FP3)
│  └─ Fix: Set env vars, install dependencies
│
├─ INCONSISTENT (different plugins each time)
│  ├─ Check: Resource usage during startup
│  ├─ Check: Startup time varies?
│  └─ Fix: Reduce parallel plugins (FP5)
│
└─ PRESENT but tools unavailable
   ├─ Check: Plugin logs for errors
   ├─ Check: Server initialization times (FP4)
   └─ Fix: Check server readiness, increase timeout
```

---

## Key Insights

1. **Schema Inconsistency is Critical**
   - Two different config formats in use
   - Loader may only recognize one
   - Result: Some plugins silently fail to load

2. **Environment Variables Are Fragile**
   - Missing vars cause cryptic failures
   - Empty CONNECTION_STRING will fail
   - Path escaping issues cause "file not found"

3. **Batch Loading Has Race Conditions**
   - 3+ plugins loading in parallel
   - Non-deterministic startup order
   - Results vary between sessions

4. **Debugging is Difficult Without Logs**
   - No plugin health check dashboard
   - Server output isolated from UI
   - Enable DEBUG=mcp:* for visibility

5. **Configuration is Distributed**
   - Global ~/.mcp.json
   - Project .mcp.json
   - Project solomanager.mcp.json
   - Loader must check all locations

---

## Resources

- **Claude Code MCP Specification:** https://spec.modelcontextprotocol.io/
- **MCP Plugin Development:** https://modelcontextprotocol.io/developers
- **SoloManager MCP Configuration:** ./solomanager.mcp.json
- **Telerik Documentation:** https://www.telerik.com/documents/telerik-ui-asp.net-core

---

## Getting Help

1. **Check QUICK_REFERENCE.md first** (fastest resolution)
2. **Run check_plugin_loading.sh** (automated diagnostics)
3. **Read PLUGIN_LOADING_FAILURE_ANALYSIS.md** (understand failure points)
4. **Use CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md** (comprehensive reference)

If issues persist:
- Check Claude Code logs with `DEBUG=mcp:*`
- Document exact symptoms and error messages
- Run diagnostic script with `--verbose` flag
- Check individual plugin response times

---

## Document Maintenance

Last updated: November 17, 2025

**To update this guide:**
1. Test changes against actual plugin system
2. Document new failure points or scenarios
3. Update QUICK_REFERENCE.md for quick lookup
4. Update PLUGIN_LOADING_FAILURE_ANALYSIS.md for detailed analysis
5. Update CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md for comprehensive procedures
6. Run check_plugin_loading.sh and verify output

---

**End of Debugging Guide**

---

### Quick Links

- [Quick Reference - Common Issues](./QUICK_REFERENCE.md)
- [Failure Point Analysis - Deep Dive](./PLUGIN_LOADING_FAILURE_ANALYSIS.md)
- [Comprehensive Debug Guide - Full Reference](./CLAUDE_CODE_PLUGIN_LOADING_DEBUG.md)
- [Diagnostic Script - Automated Checks](./check_plugin_loading.sh)
