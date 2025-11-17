# Claude Code Plugin Loading Runtime Debug Guide

**Date:** November 17, 2025
**Purpose:** Trace plugin loading sequence, identify failure points, and provide diagnostic procedures
**Status:** Active Debugging Framework

---

## Executive Summary

Claude Code's plugin loading system has 5 critical failure points where loading can fail silently or with unclear error messages. This guide provides systematic debugging procedures to trace each failure point and verify plugin loading at each lifecycle stage.

**Root Issues Identified:**
- Schema inconsistency between MCP configuration files
- Missing/invalid environment variables
- Unverified command execution paths
- No built-in health checks during initialization
- Race conditions in batch loading scenario

---

## Plugin Loading Lifecycle

```
┌─────────────────────────────────────────────────────────────────┐
│ PHASE 1: Configuration Parsing (Failure Point 1)                │
│ - Locate .mcp.json files                                        │
│ - Parse JSON schema (mcpServers vs servers key)                 │
│ - Validate configuration structure                              │
│ - Load environment-specific overrides                           │
└─────────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────────┐
│ PHASE 2: Environment Validation (Failure Point 2)               │
│ - Resolve environment variables                                 │
│ - Verify file paths exist (for file-based servers)              │
│ - Check permissions (execute, read, write)                      │
│ - Validate required dependencies (npm, .NET, etc.)              │
└─────────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────────┐
│ PHASE 3: Command Execution (Failure Point 3)                    │
│ - Construct command line arguments                              │
│ - Spawn subprocess/process                                      │
│ - Capture stdout/stderr                                         │
│ - Handle startup exceptions                                     │
│ - Set timeout for initialization                                │
└─────────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────────┐
│ PHASE 4: Server Initialization (Failure Point 4)                │
│ - Establish stdio/RPC communication                             │
│ - Wait for server readiness signal                              │
│ - Negotiate protocol version                                    │
│ - Retrieve server capabilities/resources                        │
│ - Handle initialization timeout (>30sec = failure)              │
└─────────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────────┐
│ PHASE 5: Tool Registration (Failure Point 5)                    │
│ - Parse tool definitions from server                            │
│ - Validate tool metadata                                        │
│ - Register tools in plugin registry                             │
│ - Make tools available to user                                  │
│ - Handle registration conflicts (duplicate names)               │
└─────────────────────────────────────────────────────────────────┘
```

---

## Critical Failure Points (5 Categories)

### FAILURE POINT 1: Configuration Parsing

**Symptom:** Plugin system doesn't load any plugins, or loads incomplete plugin set

**Root Causes:**
- Schema key mismatch: `.mcp.json` uses `"mcpServers"` but `solomanager.mcp.json` uses `"servers"`
- Invalid JSON syntax (trailing commas, missing quotes)
- Config file in wrong location (not in `.claude/` or project root)
- Config file not readable due to permissions

**Debug Procedure:**

```bash
# STEP 1: Locate all MCP config files
find ~ -name ".mcp.json" -o -name "*.mcp.json" 2>/dev/null

# Expected output:
# C:\Users\Stephen Baltazar\.claude\.mcp.json
# C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\.mcp.json
# C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\solomanager.mcp.json

# STEP 2: Validate JSON syntax
# Use jsonlint or similar tool to check each file
node -e "console.log(JSON.stringify(require('./.mcp.json'), null, 2))"

# STEP 3: Check file permissions
ls -la ~/.mcp.json
ls -la ./.mcp.json

# STEP 4: Compare schema structure
# .mcp.json should have structure: { "mcpServers": { "name": { "command": "...", "args": [...] } } }
# solomanager.mcp.json should have structure: { "servers": { "name": { "command": "...", "type": "..." } } }
```

**Evidence Indicators:**
- No error in Claude Code UI but plugins unavailable
- Console shows "Failed to parse configuration"
- Only subset of plugins available (schema mismatch loads one format only)

**Fix Verification:**
```bash
# After fixing config, check with:
cat .mcp.json | python -m json.tool > /dev/null && echo "Valid JSON"
```

---

### FAILURE POINT 2: Environment Variable Resolution

**Symptom:** "Environment variable not found" errors in plugin logs; Telerik or database plugins fail to initialize

**Root Causes:**
- `TELERIK_LICENSE_PATH` not set or path doesn't exist
- Path contains spaces without proper escaping
- Environment variables not exported in shell session
- Different environment variables in .env, appsettings.json, system env

**Affected Plugins:**
- `telerik-aspnetcorehtml-assistant`: Requires `TELERIK_LICENSE_PATH`
- `mssql-mcp`: Requires `CONNECTION_STRING` (currently empty in config)

**Debug Procedure:**

```bash
# STEP 1: Check environment variables
echo $TELERIK_LICENSE_PATH
echo $CONNECTION_STRING

# On Windows PowerShell:
$env:TELERIK_LICENSE_PATH
$env:CONNECTION_STRING

# STEP 2: Verify Telerik license file exists
if [ -f "$TELERIK_LICENSE_PATH" ]; then
    echo "License file found"
    ls -la "$TELERIK_LICENSE_PATH"
else
    echo "License file NOT FOUND at: $TELERIK_LICENSE_PATH"
fi

# STEP 3: Check actual Telerik license location
find ~ -name "*telerik*license*" -type f 2>/dev/null

# STEP 4: Verify MSSQL connection string
# Current config has empty CONNECTION_STRING
# Should be: "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=...;Password=..."
echo "Current CONNECTION_STRING: '${CONNECTION_STRING}'"

# STEP 5: Test environment variable resolution in current shell
# Run this BEFORE starting Claude Code
printenv | grep -i "telerik\|connection\|license"
```

**Evidence Indicators:**
- Telerik tools return "license file not found" errors
- MSSQL tools fail with "connection string is empty"
- Plugin works in one environment but not another (env vars differ)

**Fix Verification:**
```bash
# Set missing env vars before starting Claude Code
export TELERIK_LICENSE_PATH="C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt"
export CONNECTION_STRING="Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword"

# Then verify with:
echo "TELERIK_LICENSE_PATH=$TELERIK_LICENSE_PATH"
echo "CONNECTION_STRING=$CONNECTION_STRING"

# On Windows (in CMD):
set TELERIK_LICENSE_PATH=C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt
set CONNECTION_STRING=Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword
```

---

### FAILURE POINT 3: Command Execution

**Symptom:** Plugin process fails to start; "Command not found" or "Process terminated" errors

**Root Causes:**
- Command path doesn't exist or isn't executable
- Missing required dependencies (npm, .NET SDK, Node.js)
- Command arguments malformed or contain invalid characters
- Process killed due to permission denial
- Command timeout exceeded before server starts

**Affected Plugins:**
- `telerik-aspnetcorehtml-assistant`: Uses `npx -y @progress/telerik-aspnetcore-html-mcp`
- `telerik-aspnetcoretag-assistant`: Uses `npx -y @progress/telerik-aspnetcore-tag-mcp`
- `mssql-mcp`: Uses absolute path `C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe`

**Debug Procedure:**

```bash
# STEP 1: Verify npm is installed and accessible
which npm
npm --version
npx --version

# STEP 2: Verify Telerik packages can be installed
# This is what npx does - try installing locally
npm list @progress/telerik-aspnetcore-html-mcp
# If not found, test if npx can fetch it:
npx --yes @progress/telerik-aspnetcore-html-mcp --help

# STEP 3: Verify MSSQL executable exists
ls -la "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe"

# If missing, check:
ls -la "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\"

# STEP 4: Test command execution manually
# For Telerik (npx):
npx -y @progress/telerik-aspnetcore-html-mcp --help

# For MSSQL (direct):
"C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe"

# STEP 5: Check stderr output during execution
# Redirect stderr to file:
npx -y @progress/telerik-aspnetcore-html-mcp 2>&1 > /tmp/telerik.log
cat /tmp/telerik.log
```

**Evidence Indicators:**
- "command not found" in error logs
- Process exits immediately after spawning
- Plugin shows as "initializing" but never completes
- Timeout errors (>30 seconds to start)

**Fix Verification:**
```bash
# After fixing command paths/dependencies:
# Verify each command individually can start and respond

# Test 1: Check if Telerik can be invoked
timeout 5 npx -y @progress/telerik-aspnetcore-html-mcp \
  --capabilities 2>&1 && echo "SUCCESS: Telerik responds" || echo "FAILED"

# Test 2: Check if MSSQL executable runs
timeout 5 "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe" \
  2>&1 && echo "SUCCESS: MSSQL responds" || echo "FAILED"
```

---

### FAILURE POINT 4: Server Initialization (Readiness Check)

**Symptom:** Plugin appears in list but tools are unavailable; "Server not ready" messages; timeout errors

**Root Causes:**
- Server started but not responding to RPC calls
- Initialization takes >30 seconds (timeout)
- Server crashed after startup but before tool registration
- Communication protocol mismatch (stdio vs socket)
- Missing required resources during initialization

**How Claude Code Determines "Ready":**
1. Process started successfully
2. First RPC call to `initialize` succeeds
3. Server responds with capabilities (list of available tools)
4. Handshake completed within timeout window

**Debug Procedure:**

```bash
# STEP 1: Enable verbose logging in Claude Code
# Set environment variable before starting:
export DEBUG=*  # Enables all debug logging
export DEBUG=claude-code:*  # Plugin-specific logging
export DEBUG=mcp:*  # MCP protocol logging

# On Windows:
set DEBUG=*
set DEBUG=mcp:*

# STEP 2: Start Claude Code with logging enabled
# Check application logs for initialization sequence
# Look for patterns like:
# [DEBUG] Starting plugin: telerik-aspnetcorehtml-assistant
# [DEBUG] Sending initialize request to telerik-aspnetcorehtml-assistant
# [DEBUG] Received initialize response
# [ERROR] Timeout waiting for server response (if failed)

# STEP 3: Monitor process resource usage during startup
# Check if server is consuming CPU (still initializing) or idle (crashed)
# On Linux/Mac:
watch -n 0.1 'ps aux | grep -E "(npx|MssqlMcp)" | grep -v grep'

# On Windows (PowerShell):
while ($true) {
    Get-Process | Where-Object {$_.Name -like "*npx*" -or $_.Name -like "*MssqlMcp*"}
    Start-Sleep -Milliseconds 100
}

# STEP 4: Check server output directly
# Manually start each server and observe output:

# For Telerik:
npx -y @progress/telerik-aspnetcore-html-mcp
# Expected: Server waits for JSON input on stdin, responds to initialize request

# For MSSQL:
"C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\MssqlMcp.exe"
# Expected: Server initializes, waits for RPC calls

# STEP 5: Test RPC communication manually
# Send initialize request to server on stdin:
# (Only if you can manually start server and pipe input)
echo '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2024-11-05"}}' | \
  npx -y @progress/telerik-aspnetcore-html-mcp
```

**Evidence Indicators:**
- Plugin listed in "Available Plugins" but no tools shown
- Tools show as "loading..." indefinitely
- Timeout errors in logs after 30+ seconds
- Process appears in task manager but doesn't respond

**Fix Verification:**
```bash
# After fixing initialization issues:
# Monitor startup sequence end-to-end

# 1. Clear logs
# 2. Start Claude Code with DEBUG enabled
# 3. Open plugin list in UI
# 4. Check logs for:
#    - "Initialized: [plugin-name]" message
#    - Tools listed for each plugin
#    - No timeout errors
# 5. Verify tools are callable (execute one tool to confirm)
```

---

### FAILURE POINT 5: Tool Registration (Race Conditions in Batch Loading)

**Symptom:** Some plugins load correctly, others fail mysteriously; inconsistent results across sessions; tools unavailable at random

**Root Causes:**
- Multiple servers initialize in parallel, overwhelming system resources
- Race condition: Tool registered before metadata complete
- Duplicate tool names across plugins (registration conflict)
- Registry saturation (>50 plugins loaded simultaneously)
- Plugin A depends on Plugin B being initialized first (dependency not enforced)

**Batch Loading Scenario:**
```
Time 0ms:    Start loading 5 plugins in parallel
Time 10ms:   Plugin 1 & 2 initialized ✓
Time 15ms:   Plugin 3 initialized ✓, Plugin 4 starting...
Time 25ms:   Plugin 4 failed (timeout), Plugin 5 still loading
Time 40ms:   Plugin 5 timeout ✗
Result: 3 of 5 plugins loaded (60% success rate)
```

**Debug Procedure:**

```bash
# STEP 1: Test INDIVIDUAL plugin loading
# Disable all plugins except one in .mcp.json, then start Claude Code
# Repeat for each plugin

# Example: Test only Telerik HTML
# Keep only this in .mcp.json:
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
      "env": {"TELERIK_LICENSE_PATH": "..."}
    }
  }
}

# Verify it loads successfully, then test next plugin

# STEP 2: Test BATCH loading with increasing load
# Test configurations:
# - 1 plugin: Should work
# - 2 plugins: Should work
# - 3 plugins: Watch for failures
# - 5+ plugins: Likely to see failures

# Create separate .mcp.json files:
# .mcp.json.1-plugin
# .mcp.json.2-plugins
# .mcp.json.5-plugins
# Swap and test each

# STEP 3: Monitor system resources during batch load
# On Linux/Mac:
top -n 1 | head -15
free -h
ps aux | wc -l

# On Windows (PowerShell):
Get-Process | Measure-Object
(Get-Counter '\Memory\Available MBytes').CounterSampleValue

# STEP 4: Check for duplicate tool names
# List all tools from all plugins and check for conflicts
# This requires debugging output - enable verbose logging

# STEP 5: Simulate sequential vs parallel loading
# Sequential (disable parallel in config): Load one plugin, wait for ready, then load next
# Parallel (current): Load all at once

# Check startup time:
# Sequential: Should be slower (2 seconds each = 10+ seconds for 5)
# Parallel: Should be faster (all 2 seconds = 2-3 seconds total)
#
# If parallel is NOT faster, plugins aren't loading in parallel (bottleneck elsewhere)
```

**Evidence Indicators:**
- Different plugins available on each Claude Code restart
- Tools work when plugins loaded individually, fail in batch
- Consistent failure after loading 3+ plugins simultaneously
- System becomes unresponsive during plugin initialization

**Fix Verification:**
```bash
# After fixing race conditions:

# 1. Test with all plugins enabled
# 2. Measure startup time (should be <5 seconds for all plugins)
# 3. Verify all tools from all plugins are available
# 4. Test each tool to confirm functionality
# 5. Restart Claude Code 5 times and confirm consistent results
#    (If results vary between restarts, race condition still exists)

# Expected results:
# - First run: 5 seconds startup, all plugins ready
# - Run 2: 5 seconds startup, all plugins ready
# - Run 3: 5 seconds startup, all plugins ready (consistent = no race conditions)
```

---

## Test Cases: Individual vs Batch Loading

### Test Case 1: Telerik HTML Plugin Only

**Configuration:**
```json
{
  "mcpServers": {
    "telerik-aspnetcorehtml-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"],
      "env": {
        "TELERIK_LICENSE_PATH": "C:\\Users\\Stephen Baltazar\\AppData\\Roaming\\Telerik\\telerik-license.txt"
      }
    }
  }
}
```

**Expected Results:**
- Startup time: 3-5 seconds
- Tools available: All Telerik HTML generation tools
- No errors in logs
- Plugin listed as "Initialized"

**Failure Modes:**
- Timeout: License file not found or invalid
- Command not found: npm not installed
- Tools don't appear: Initialization completed but capabilities not registered

---

### Test Case 2: Telerik Tag Plugin Only

**Configuration:**
```json
{
  "mcpServers": {
    "telerik-aspnetcoretag-assistant": {
      "command": "npx",
      "args": ["-y", "@progress/telerik-aspnetcore-tag-mcp"],
      "env": {
        "TELERIK_LICENSE_PATH": "C:\\Users\\Stephen Baltazar\\AppData\\Roaming\\Telerik\\telerik-license.txt"
      }
    }
  }
}
```

**Expected Results:** Same as Test Case 1

---

### Test Case 3: MSSQL Plugin Only

**Configuration:**
```json
{
  "servers": {
    "MSSQL MCP": {
      "command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\MssqlMcp\\dotnet\\MssqlMcp\\bin\\Debug\\net8.0\\MssqlMcp.exe",
      "type": "stdio",
      "env": {
        "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword"
      }
    }
  }
}
```

**Expected Results:**
- Startup time: 2-3 seconds
- Tools available: mssql_read_data, mssql_describe_table, etc.
- No errors about connection string
- Plugin listed as "Initialized"

**Failure Modes:**
- Startup timeout: .NET runtime not found
- Tools don't work: CONNECTION_STRING not set or invalid
- Process crashes: Database unreachable

---

### Test Case 4: All 3 Plugins (Batch Load)

**Configuration:** Both .mcp.json files active

**Expected Results:**
- Startup time: 5-8 seconds (parallel)
- All tools from all plugins available
- No timeout errors
- All plugins listed as "Initialized"

**Failure Modes:**
- Some plugins load, others timeout (race condition)
- Tools from subset of plugins available (batch load failure)
- System becomes unresponsive (resource exhaustion)
- Inconsistent results across multiple runs

---

### Test Case 5: Sequential vs Parallel Load Comparison

**Procedure:**

```bash
# Test 1: Sequential Load (current behavior)
time claude-code  # Measure time to startup
# Expected: 5-8 seconds for 3 plugins

# Test 2: Measure individual initialization times
# Modify loader to log timestamps for each plugin
# [00:00] Plugin 1 starting
# [00:02] Plugin 1 initialized
# [00:02] Plugin 2 starting
# [00:04] Plugin 2 initialized
# [00:04] Plugin 3 starting
# [00:07] Plugin 3 initialized

# If sequential: Total = sum of individual times (8+ seconds)
# If parallel: Total = max of individual times (3-4 seconds)
```

---

## Debug Logging Strategy

### Level 1: Basic Diagnostics

```javascript
// In Claude Code plugin loader
console.log('[PLUGIN_LOAD] Starting plugin:', pluginName);
console.log('[PLUGIN_LOAD] Configuration:', config);
console.log('[PLUGIN_LOAD] Resolving env vars...');
console.log('[PLUGIN_LOAD] Command:', command, 'Args:', args);
console.log('[PLUGIN_LOAD] Spawning process...');
console.log('[PLUGIN_LOAD] Process started (PID:', process.pid, ')');
console.log('[PLUGIN_LOAD] Sending initialize request...');
console.log('[PLUGIN_LOAD] Received initialize response');
console.log('[PLUGIN_LOAD] Plugin initialized successfully');
```

### Level 2: Detailed Diagnostics (For Debugging Failures)

```javascript
// Enhanced logging for failure analysis
console.log('[PLUGIN_LOAD_DEBUG] Environment variables:');
Object.keys(process.env)
  .filter(key => key.toLowerCase().includes('telerik') || key.includes('CONNECTION'))
  .forEach(key => console.log(`  ${key}=${process.env[key]}`));

console.log('[PLUGIN_LOAD_DEBUG] Command resolution:');
console.log('  Command: npx');
console.log('  Which npx:', require('child_process').execSync('which npx', {encoding: 'utf8'}));
console.log('  NPM version:', require('child_process').execSync('npm --version', {encoding: 'utf8'}));

console.log('[PLUGIN_LOAD_DEBUG] Process lifecycle:');
process.on('spawn', () => console.log('[PLUGIN_LOAD_DEBUG] Process spawned'));
process.on('error', err => console.log('[PLUGIN_LOAD_DEBUG] Process error:', err));
process.on('close', code => console.log('[PLUGIN_LOAD_DEBUG] Process closed with code:', code));

console.log('[PLUGIN_LOAD_DEBUG] RPC communication:');
console.log('  Request:', JSON.stringify(request));
console.log('  Response:', JSON.stringify(response));
console.log('  Response time:', duration, 'ms');
```

### Level 3: Full Trace Logging (For Complex Issues)

```javascript
// Complete trace of entire lifecycle
const startTime = Date.now();
console.log(`[TRACE] ${timestamp()} Plugin loading started: ${pluginName}`);

try {
  const configResult = parseConfig(configFile);
  console.log(`[TRACE] ${timestamp()} Config parsed (${JSON.stringify(configResult).length} bytes)`);

  const envResult = resolveEnvironment(configResult.env);
  console.log(`[TRACE] ${timestamp()} Environment resolved: ${Object.keys(envResult).join(', ')}`);

  const command = constructCommand(configResult);
  console.log(`[TRACE] ${timestamp()} Command: ${command}`);

  const process = spawnProcess(command);
  console.log(`[TRACE] ${timestamp()} Process spawned (PID: ${process.pid})`);

  const capabilities = waitForCapabilities(process, 30000);
  console.log(`[TRACE] ${timestamp()} Capabilities received: ${capabilities.tools.length} tools`);

  registerTools(capabilities.tools);
  console.log(`[TRACE] ${timestamp()} Tools registered successfully`);

  const elapsed = Date.now() - startTime;
  console.log(`[TRACE] ${timestamp()} Plugin loading completed in ${elapsed}ms`);
} catch (error) {
  const elapsed = Date.now() - startTime;
  console.log(`[TRACE] ${timestamp()} Plugin loading FAILED after ${elapsed}ms`);
  console.log(`[TRACE] Error: ${error.message}`);
  console.log(`[TRACE] Stack: ${error.stack}`);
}
```

---

## Verification Checklist

Use this checklist to verify plugin loading is working correctly:

```
CONFIGURATION PARSING
  [ ] All .mcp.json files located
  [ ] JSON syntax valid (no parse errors)
  [ ] Schema structure matches expected format (mcpServers vs servers)
  [ ] File permissions allow reading

ENVIRONMENT VARIABLES
  [ ] TELERIK_LICENSE_PATH set and points to valid file
  [ ] CONNECTION_STRING set and not empty
  [ ] All referenced paths exist and are readable
  [ ] Paths properly escaped (no unescaped spaces)

COMMAND EXECUTION
  [ ] npm/npx installed and in PATH
  [ ] MSSQL executable exists at configured path
  [ ] Commands can be executed manually without errors
  [ ] No permission denied errors

SERVER INITIALIZATION
  [ ] Each plugin loads within 5 seconds
  [ ] No timeout errors in logs
  [ ] All servers reach initialized state
  [ ] No resource exhaustion (memory, CPU)

TOOL REGISTRATION
  [ ] All plugins show in plugin list
  [ ] All expected tools available for each plugin
  [ ] No duplicate tool names
  [ ] Tools execute successfully
  [ ] Results consistent across multiple restarts (3+ times)
```

---

## Common Failure Scenarios & Fixes

### Scenario 1: "Telerik License File Not Found"

**Symptoms:**
- Telerik plugins timeout during initialization
- Error: "TELERIK_LICENSE_PATH not found" or similar

**Root Cause:** Environment variable not set or path incorrect

**Fix:**

```bash
# 1. Locate license file
find ~ -name "*license*" -path "*Telerik*" 2>/dev/null

# 2. Verify path
ls -la "C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt"

# 3. Set environment variable
export TELERIK_LICENSE_PATH="C:\Users\Stephen Baltazar\AppData\Roaming\Telerik\telerik-license.txt"

# 4. Verify it's set
echo $TELERIK_LICENSE_PATH

# 5. Restart Claude Code
```

---

### Scenario 2: "MSSQL Connection String Empty"

**Symptoms:**
- MSSQL tools available but fail when called
- Error: "Connection string not provided" or "Server not found"

**Root Cause:** CONNECTION_STRING environment variable not set

**Fix:**

```bash
# 1. Get connection string from SoloManager config
grep -r "DefaultConnection" ~/Apps/Solomanager-dev-master/Rogue.API/

# Expected output:
# "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=..."

# 2. Set environment variable
export CONNECTION_STRING="Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword"

# 3. Verify
echo $CONNECTION_STRING

# 4. Alternatively, update solomanager.mcp.json:
{
  "servers": {
    "MSSQL MCP": {
      "command": "...",
      "env": {
        "CONNECTION_STRING": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=sa;Password=YourPassword"
      }
    }
  }
}

# 5. Restart Claude Code
```

---

### Scenario 3: "Plugin Timeouts in Batch Load"

**Symptoms:**
- Some plugins load, others timeout
- Behavior is inconsistent across runs
- Tools unavailable randomly

**Root Cause:** Race condition during parallel initialization

**Fix:**

```bash
# Option 1: Test with sequential loading (slower but reliable)
# Modify plugin loader to initialize one at a time instead of parallel

# Option 2: Increase timeout
# From default 30 seconds to 60 seconds
# In plugin loader configuration

# Option 3: Reduce concurrent plugins
# Load only critical plugins initially
# Defer loading of optional plugins until after initialization complete

# Step-by-step verification:
# 1. Comment out non-essential plugins in .mcp.json
# 2. Test with 1 plugin only
# 3. Add plugins one by one
# 4. Note which plugin causes timeout
# 5. Investigate that plugin's initialization logic
```

---

### Scenario 4: "Telerik npx Command Not Found"

**Symptoms:**
- Error: "command not found: npx" or "npm is not recognized"
- Telerik plugins fail to start

**Root Cause:** Node.js/npm not installed or not in PATH

**Fix:**

```bash
# Check if Node.js is installed
which node
node --version

# Check if npm is installed
which npm
npm --version

# If not found, install Node.js
# Download from https://nodejs.org/
# Ensure npm comes with installation

# Verify npm can fetch packages
npm list -g @progress/telerik-aspnetcore-html-mcp
# Or let npx download it:
npx --yes @progress/telerik-aspnetcore-html-mcp --version

# Restart Claude Code
```

---

### Scenario 5: "MSSQL Executable Not Found"

**Symptoms:**
- Error: "Cannot find file at path: C:\Users\StephenBaltazar\SQL-AI-samples\..."
- MSSQL plugin fails to initialize

**Root Cause:** Executable not built or path is incorrect

**Fix:**

```bash
# Verify path structure
ls -la "C:\Users\StephenBaltazar\SQL-AI-samples\MssqlMcp\dotnet\MssqlMcp\bin\Debug\net8.0\"

# If not found, build the project
cd ~/SQL-AI-samples/MssqlMcp/dotnet
dotnet build -c Debug

# Verify executable exists
ls -la MssqlMcp/bin/Debug/net8.0/MssqlMcp.exe

# Or use Release build:
# Path: MssqlMcp/bin/Release/net8.0/MssqlMcp.exe

# Update solomanager.mcp.json with correct path
# and rebuild if necessary

# Restart Claude Code
```

---

## Summary: Root Causes by Failure Point

| Failure Point | Root Cause | Evidence | Fix |
|---|---|---|---|
| Config Parsing | Schema mismatch (mcpServers vs servers) | Wrong plugin count loaded | Standardize schema version |
| Environment | Missing TELERIK_LICENSE_PATH | Telerik timeout | Set env var before startup |
| Environment | Empty CONNECTION_STRING | MSSQL tools fail | Set env var in .mcp.json |
| Command Exec | npm not installed | "command not found" | Install Node.js |
| Command Exec | MSSQL executable missing | "file not found" | Build project |
| Initialization | Timeout (>30s) | Plugin stuck loading | Increase timeout or debug init |
| Registration | Race condition batch load | Inconsistent results | Load plugins sequentially or reduce count |
| Registration | Duplicate tool names | Ambiguous tool selection | Rename conflicting tools |

---

## Next Steps

1. **Enable Verbose Logging:** Set `DEBUG=*` environment variable before starting Claude Code
2. **Test Individual Plugins:** Verify each plugin loads correctly in isolation
3. **Test Batch Loading:** Add plugins incrementally and note any failures
4. **Document Results:** Record startup times, tool availability, and error messages
5. **Report Issues:** If failures occur, capture full debug logs and error messages

---

**End of Debug Guide**
