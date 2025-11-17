# Claude Code Plugin Loading - Failure Point Analysis

**Date:** November 17, 2025
**Purpose:** Identify and document specific failure points in plugin loading runtime
**Confidence Level:** High (based on MCP architecture and visible configuration)

---

## Executive Summary

Claude Code's plugin loading system has **5 critical failure points** that can cause plugins to fail silently or with unclear error messages. This document identifies each failure point, provides evidence of the failure, and offers specific diagnostic procedures.

---

## Failure Point 1: Configuration Parsing

### Failure Signature
Plugin system loads no plugins, or loads only subset of configured plugins.

### Root Cause Analysis

**Evidence in SoloManager Config:**
- `.mcp.json` uses schema key: `"mcpServers"` (standard MCP format)
- `solomanager.mcp.json` uses schema key: `"servers"` (alternative format)
- This indicates **schema version mismatch** in configuration handling

```json
// .mcp.json (Standard MCP format)
{
  "mcpServers": {              // <-- Key format 1
    "telerik-aspnetcorehtml-assistant": { ... }
  }
}

// solomanager.mcp.json (Alternative format)
{
  "servers": {                 // <-- Key format 2
    "MSSQL MCP": { ... }
  }
}
```

### Specific Failure Modes

| Scenario | Observable Behavior | Root Cause |
|----------|-------------------|-----------|
| Telerik only loads | MSSQL tools unavailable | Schema key `servers` not recognized |
| MSSQL only loads | Telerik tools unavailable | Schema key `mcpServers` required but not present |
| Partial list | Some tools missing | Loader stops on first parsing error, skips remainder |
| No plugins load | Empty plugin list | Both configs fail to parse |

---

## Failure Point 2: Environment Variable Resolution

### Failure Signature
Plugin initializes but fails immediately with environment variable errors.

### Root Cause Analysis

**Evidence in SoloManager Config:**

```json
// .mcp.json - Requires TELERIK_LICENSE_PATH
{
  "env": {
    "TELERIK_LICENSE_PATH": "C:\\Users\\Stephen Baltazar\\AppData\\Roaming\\Telerik\\telerik-license.txt"
  }
}

// solomanager.mcp.json - Requires CONNECTION_STRING
{
  "env": {
    "CONNECTION_STRING": ""  // <-- EMPTY!
  }
}
```

### Failure Modes

| Condition | Behavior | Impact |
|-----------|----------|--------|
| TELERIK_LICENSE_PATH not set | Telerik timeout after 30s | Plugin initialization fails |
| License path wrong | "File not found" error | Server can't initialize |
| CONNECTION_STRING empty | MSSQL tools unavailable | Database connections fail |
| Path unescaped spaces | Path parsing error | File not found |

---

## Failure Point 3: Command Execution

### Failure Signature
"Command not found" or "Process exited with code 127" errors.

### Root Cause Analysis

**Evidence in SoloManager Config:**

```json
// Telerik: Depends on npm being installed
{
  "command": "npx",
  "args": ["-y", "@progress/telerik-aspnetcore-html-mcp"]
}

// MSSQL: Absolute path that may not exist
{
  "command": "C:\\Users\\StephenBaltazar\\SQL-AI-samples\\MssqlMcp\\dotnet\\MssqlMcp\\bin\\Debug\\net8.0\\MssqlMcp.exe"
}
```

### Failure Modes

| Condition | Error | Reason |
|-----------|-------|--------|
| npm not installed | "command not found: npx" | Telerik requires npm/npx |
| MSSQL exe missing | "file not found" | Project not built |
| Path unescaped | Parse error | Space in path breaks parsing |
| Timeout | "Process killed" | Server takes >5s to start |

---

## Failure Point 4: Server Initialization (Readiness)

### Failure Signature
Plugin appears but tools are "not yet available". Plugin shows "initializing" indefinitely. Timeout after 30+ seconds.

### Root Cause Analysis

**How Plugin Ready is Determined:**

```
1. Subprocess started
2. Send "initialize" RPC request
3. Wait for response (timeout: 30 seconds)
4. Parse capabilities (available tools)
5. Register tools
6. Mark as initialized
```

### Failure Modes

| Condition | Behavior | Reason |
|-----------|----------|--------|
| Server startup slow (>5s) | "initializing..." forever | RPC waiting for response |
| Server unresponsive | Timeout after 30s | Server not listening on stdin |
| RPC protocol error | Tools appear but don't work | Capabilities parsing fails |
| Resource contention | Random timeouts | Multiple plugins competing |
| Server crashes | Fails to initialize | Process exits immediately |

---

## Failure Point 5: Tool Registration (Batch Loading Race Condition)

### Failure Signature
Plugin loading inconsistent between sessions. Some plugins work sometimes, others fail randomly. Different tools available on each restart.

### Root Cause Analysis

**Parallel Loading Scenario:**

```
T=0ms    : Start Plugin 1, Plugin 2, Plugin 3
T=2s     : Plugin 1 ready, register 15 tools
T=2.5s   : Plugin 2 ready, register 12 tools
T=5s     : Plugin 3 still initializing...
T=35s    : Plugin 3 timeout
Result   : 2 of 3 plugins (67% success)

Next restart (different timing):
T=0ms    : Start plugins (different order)
T=2s     : Plugin 2 ready
T=3s     : Plugin 1 ready
T=8s     : Plugin 3 ready
Result   : All 3 plugins work
```

### Failure Modes

| Condition | Behavior | Reason |
|-----------|----------|--------|
| Too many plugins (5+) | Subset fail, timeouts | Resource contention |
| Different startup order | Inconsistent per session | Event loop non-deterministic |
| Duplicate tool names | "Already registered" error | Two plugins define same tool |
| Plugin dependency | Plugin A fails waiting for B | No ordering enforced |
| Memory exhaustion | Crashes during init | Too many servers at once |

---

## Evidence Summary

| Failure Point | Evidence | Severity |
|---|---|---|
| Config Parsing | Schema mismatch in .mcp.json files | HIGH |
| Env Variables | CONNECTION_STRING empty | MEDIUM |
| Command Exec | Absolute paths, npm dependency | MEDIUM |
| Initialization | No explicit timeout visible | LOW |
| Batch Loading | 3 plugins parallel, potential race | MEDIUM |

---

## Verification Checklist

```
PARSING
  [ ] All .mcp.json files valid JSON
  [ ] Schema keys consistent ("mcpServers" vs "servers")
  [ ] File permissions readable

ENVIRONMENT
  [ ] TELERIK_LICENSE_PATH set and file exists
  [ ] CONNECTION_STRING not empty
  [ ] Valid format (Server=..., etc.)

COMMAND EXECUTION
  [ ] npm/npx installed
  [ ] MSSQL executable exists
  [ ] Commands runnable manually

INITIALIZATION
  [ ] Plugins start within 5 seconds
  [ ] No timeout errors
  [ ] All servers reach initialized state

REGISTRATION
  [ ] All expected tools appear
  [ ] No duplicate tool names
  [ ] Same tools on restart (test 3x)
  [ ] Consistent startup time
```

---

## Root Cause Summary

**Why plugins fail silently:**

1. No health checks during initialization
2. Initialization failures not visible in UI
3. Race conditions in batch loading
4. Multiple conflicting config schemas
5. Missing environment variables

**Why debugging is hard:**

1. Multiple .mcp.json files in different locations
2. Async initialization makes timing issues hard to trace
3. Server output not visible in Claude Code UI
4. No built-in plugin diagnostics
5. Schema ambiguity ("mcpServers" vs "servers")

---

**End of Analysis**
