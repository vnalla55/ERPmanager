# .NET CLI MCP Server Specification

**Version:** 1.0.0
**Created:** 2025-11-18
**Status:** Draft - Ready for Implementation
**Purpose:** Provide .NET CLI command execution as Model Context Protocol (MCP) tools

---

## Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Tools to Implement](#tools-to-implement)
4. [Tool Definitions](#tool-definitions)
5. [Implementation Requirements](#implementation-requirements)
6. [Usage Examples](#usage-examples)
7. [Testing Strategy](#testing-strategy)
8. [Deployment Instructions](#deployment-instructions)
9. [Integration with SoloManager](#integration-with-solomanager)

---

## Overview

### Purpose

The `dotnet-cli` MCP server exposes .NET CLI commands as structured MCP tools, enabling AI agents to:

- Run tests with filtering and code coverage
- Build and clean solutions/projects
- Manage NuGet packages (list, add, remove, check vulnerabilities)
- Monitor application performance (tracing, counters)
- Format code with dotnet-format
- Manage Entity Framework Core migrations
- Run applications in development mode

### Why This MCP Server?

**Current Gap:**
- Claude Code can run .NET CLI commands via Bash tool, but lacks structured output parsing
- No native support for .NET-specific error handling
- Test results, package vulnerabilities, and performance metrics are unstructured text

**MCP Server Benefits:**
- Structured JSON responses for test results, package lists, performance data
- Type-safe tool definitions with validation
- Automatic error parsing for common .NET CLI failures
- Integration with SoloManager's 9 project-specific agents

### Target Use Cases

1. **Test-Driven Development (TDD)**
   - Run unit tests with filters (`dotnet_test`)
   - Collect code coverage reports
   - Watch mode for auto-test on file changes (`dotnet_watch`)

2. **Build & Dependency Management**
   - Build solutions with configuration options (`dotnet_build`)
   - Restore NuGet packages (`dotnet_restore`)
   - Audit package vulnerabilities (`dotnet_list_package`)

3. **Performance Monitoring**
   - Collect performance traces (`dotnet_trace_collect`)
   - Monitor live performance counters (`dotnet_counters_monitor`)

4. **Database Migrations**
   - Add EF Core migrations (`dotnet_ef_migrations_add`)
   - Apply migrations to database (`dotnet_ef_database_update`)

5. **Code Quality**
   - Format code with dotnet-format (`dotnet_format`)
   - Enforce code style consistency

---

## Architecture

### Project Structure

```
dotnet-cli-mcp-server/
├── src/
│   ├── index.ts                 # Main server implementation
│   ├── tools/
│   │   ├── test.ts              # dotnet test tool
│   │   ├── build.ts             # dotnet build tool
│   │   ├── package.ts           # NuGet package management
│   │   ├── performance.ts       # dotnet trace/counters
│   │   ├── ef-migrations.ts     # EF Core migrations
│   │   └── format.ts            # dotnet format tool
│   ├── utils/
│   │   ├── output-parser.ts     # Parse CLI output to JSON
│   │   ├── error-handler.ts     # .NET-specific error handling
│   │   └── path-validator.ts    # Validate file/project paths
│   └── types/
│       └── dotnet-cli.types.ts  # TypeScript type definitions
├── package.json
├── tsconfig.json
├── README.md
└── .env.example                 # Environment configuration template
```

### Technology Stack

- **Runtime:** Node.js 18+ with TypeScript
- **MCP SDK:** `@modelcontextprotocol/sdk` (latest)
- **Process Execution:** `child_process.spawn` with stream handling
- **Output Parsing:** Custom parsers for TRX, JSON, CSV formats
- **Error Handling:** Structured error types for .NET CLI failures

### Communication Flow

```
Claude Code Agent
    ↓
MCP Tool Call (dotnet_test)
    ↓
MCP Server (dotnet-cli)
    ↓
.NET CLI Execution (dotnet test)
    ↓
Output Parsing (TRX → JSON)
    ↓
Structured Response → Agent
```

---

## Tools to Implement

### Complete Tool List (14 Tools)

| Tool Name | .NET CLI Command | Priority | Complexity |
|-----------|------------------|----------|------------|
| `dotnet_test` | `dotnet test` | **HIGH** | Medium |
| `dotnet_build` | `dotnet build` | **HIGH** | Low |
| `dotnet_run` | `dotnet run` | **HIGH** | Medium |
| `dotnet_watch` | `dotnet watch` | **HIGH** | High |
| `dotnet_clean` | `dotnet clean` | Medium | Low |
| `dotnet_restore` | `dotnet restore` | **HIGH** | Low |
| `dotnet_list_package` | `dotnet list package` | **HIGH** | Medium |
| `dotnet_add_package` | `dotnet add package` | **HIGH** | Low |
| `dotnet_remove_package` | `dotnet remove package` | Medium | Low |
| `dotnet_trace_collect` | `dotnet trace collect` | Medium | High |
| `dotnet_counters_monitor` | `dotnet counters monitor` | Low | High |
| `dotnet_format` | `dotnet format` | **HIGH** | Medium |
| `dotnet_ef_migrations_add` | `dotnet ef migrations add` | **HIGH** | Medium |
| `dotnet_ef_database_update` | `dotnet ef database update` | **HIGH** | Medium |

**Priority Key:**
- **HIGH**: Essential for SoloManager development workflows
- Medium: Useful for optimization and monitoring
- Low: Advanced use cases

**Complexity Key:**
- Low: Simple command execution, minimal parsing
- Medium: Moderate output parsing, error handling
- High: Real-time streaming, complex state management

---

## Tool Definitions

### 1. dotnet_test

**Purpose:** Run .NET tests with filtering, coverage, and result parsing

```typescript
server.registerTool({
  name: "dotnet_test",
  description: "Run .NET tests with optional filtering and code coverage collection",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file or test project directory (required)"
      },
      filter: {
        type: "string",
        description: "Test filter expression (e.g., 'FullyQualifiedName~UserRepo')"
      },
      configuration: {
        type: "string",
        enum: ["Debug", "Release"],
        default: "Debug",
        description: "Build configuration"
      },
      collectCoverage: {
        type: "boolean",
        default: false,
        description: "Collect code coverage data"
      },
      logger: {
        type: "string",
        enum: ["trx", "console", "json"],
        default: "trx",
        description: "Test logger format"
      },
      verbosity: {
        type: "string",
        enum: ["quiet", "minimal", "normal", "detailed", "diagnostic"],
        default: "normal",
        description: "Output verbosity"
      },
      noBuild: {
        type: "boolean",
        default: false,
        description: "Skip building the test project (faster if already built)"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, filter, configuration, collectCoverage, logger, verbosity, noBuild } = request.params;

  // Build command arguments
  const args = ["test", projectPath];

  if (configuration) args.push("--configuration", configuration);
  if (filter) args.push("--filter", filter);
  if (logger) args.push("--logger", logger);
  if (verbosity) args.push("--verbosity", verbosity);
  if (noBuild) args.push("--no-build");
  if (collectCoverage) args.push("/p:CollectCoverage=true");

  // Execute command
  const result = await executeDotnetCommand("dotnet", args);

  // Parse output based on logger format
  const parsedResult = await parseTestResults(result.stdout, logger);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedResult, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "summary": {
    "total": 150,
    "passed": 145,
    "failed": 3,
    "skipped": 2,
    "duration": "5.2s"
  },
  "failures": [
    {
      "testName": "UserRepoTests.GetUserByEmailAsync_ShouldReturnNull_WhenUserNotFound",
      "errorMessage": "Assert.Null() Failure...",
      "stackTrace": "at UserRepoTests.GetUserByEmailAsync_ShouldReturnNull_WhenUserNotFound()..."
    }
  ],
  "coverage": {
    "lineCoverage": 85.3,
    "branchCoverage": 72.1
  }
}
```

---

### 2. dotnet_build

**Purpose:** Build solution or project with configuration options

```typescript
server.registerTool({
  name: "dotnet_build",
  description: "Build .NET solution or project with specified configuration",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .sln or .csproj file (required)"
      },
      configuration: {
        type: "string",
        enum: ["Debug", "Release"],
        default: "Debug",
        description: "Build configuration"
      },
      verbosity: {
        type: "string",
        enum: ["quiet", "minimal", "normal", "detailed", "diagnostic"],
        default: "minimal",
        description: "Output verbosity"
      },
      noRestore: {
        type: "boolean",
        default: false,
        description: "Skip restoring packages (faster if already restored)"
      },
      noIncremental: {
        type: "boolean",
        default: false,
        description: "Disable incremental build"
      },
      warningsAsErrors: {
        type: "boolean",
        default: false,
        description: "Treat warnings as errors"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, configuration, verbosity, noRestore, noIncremental, warningsAsErrors } = request.params;

  const args = ["build", projectPath];

  if (configuration) args.push("--configuration", configuration);
  if (verbosity) args.push("--verbosity", verbosity);
  if (noRestore) args.push("--no-restore");
  if (noIncremental) args.push("--no-incremental");
  if (warningsAsErrors) args.push("/p:TreatWarningsAsErrors=true");

  const result = await executeDotnetCommand("dotnet", args);
  const parsedResult = parseBuildOutput(result.stdout, result.stderr);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedResult, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "success": true,
  "warnings": 3,
  "errors": 0,
  "duration": "12.5s",
  "projects": [
    {
      "name": "Rogue.API",
      "status": "succeeded",
      "duration": "8.2s"
    },
    {
      "name": "Rogue.Web",
      "status": "succeeded",
      "duration": "4.3s"
    }
  ],
  "warningMessages": [
    "CS8618: Non-nullable field 'Email' must contain a non-null value when exiting constructor."
  ]
}
```

---

### 3. dotnet_run

**Purpose:** Run .NET application with arguments and environment variables

```typescript
server.registerTool({
  name: "dotnet_run",
  description: "Run .NET application in development mode",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file or project directory (required)"
      },
      configuration: {
        type: "string",
        enum: ["Debug", "Release"],
        default: "Debug",
        description: "Build configuration"
      },
      launchProfile: {
        type: "string",
        description: "Launch profile name from launchSettings.json"
      },
      environmentVariables: {
        type: "object",
        description: "Environment variables to set (key-value pairs)"
      },
      applicationArgs: {
        type: "array",
        items: { type: "string" },
        description: "Arguments to pass to the application"
      },
      noBuild: {
        type: "boolean",
        default: false,
        description: "Skip building the project"
      },
      timeout: {
        type: "number",
        default: 30000,
        description: "Timeout in milliseconds (0 = no timeout)"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, configuration, launchProfile, environmentVariables, applicationArgs, noBuild, timeout } = request.params;

  const args = ["run", "--project", projectPath];

  if (configuration) args.push("--configuration", configuration);
  if (launchProfile) args.push("--launch-profile", launchProfile);
  if (noBuild) args.push("--no-build");
  if (applicationArgs && applicationArgs.length > 0) {
    args.push("--");
    args.push(...applicationArgs);
  }

  const options = {
    env: { ...process.env, ...environmentVariables },
    timeout: timeout
  };

  const result = await executeDotnetCommand("dotnet", args, options);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          exitCode: result.exitCode,
          stdout: result.stdout,
          stderr: result.stderr
        }, null, 2)
      }
    ]
  };
});
```

---

### 4. dotnet_watch

**Purpose:** Watch for file changes and auto-rebuild/test

```typescript
server.registerTool({
  name: "dotnet_watch",
  description: "Watch for file changes and automatically rebuild or run tests",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file or project directory (required)"
      },
      watchMode: {
        type: "string",
        enum: ["run", "test", "build"],
        default: "run",
        description: "What to watch and execute on changes"
      },
      filter: {
        type: "string",
        description: "Test filter (only for watchMode='test')"
      },
      launchProfile: {
        type: "string",
        description: "Launch profile name (only for watchMode='run')"
      }
    },
    required: ["projectPath", "watchMode"]
  }
}, async (request) => {
  const { projectPath, watchMode, filter, launchProfile } = request.params;

  const args = ["watch", watchMode, "--project", projectPath];

  if (watchMode === "test" && filter) args.push("--filter", filter);
  if (watchMode === "run" && launchProfile) args.push("--launch-profile", launchProfile);

  // Start background process with streaming output
  const watchProcess = spawnDotnetCommand("dotnet", args);

  // Store process ID for later control
  const processId = registerBackgroundProcess(watchProcess);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          message: "Watch mode started successfully",
          processId: processId,
          command: `dotnet ${args.join(" ")}`,
          note: "Use dotnet_watch_stop to stop this process"
        }, null, 2)
      }
    ]
  };
});
```

---

### 5. dotnet_clean

**Purpose:** Clean build artifacts

```typescript
server.registerTool({
  name: "dotnet_clean",
  description: "Clean build artifacts (bin/, obj/ folders)",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .sln or .csproj file (required)"
      },
      configuration: {
        type: "string",
        enum: ["Debug", "Release"],
        description: "Configuration to clean (omit for all)"
      },
      verbosity: {
        type: "string",
        enum: ["quiet", "minimal", "normal"],
        default: "minimal",
        description: "Output verbosity"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, configuration, verbosity } = request.params;

  const args = ["clean", projectPath];

  if (configuration) args.push("--configuration", configuration);
  if (verbosity) args.push("--verbosity", verbosity);

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          message: "Build artifacts cleaned successfully"
        }, null, 2)
      }
    ]
  };
});
```

---

### 6. dotnet_restore

**Purpose:** Restore NuGet packages

```typescript
server.registerTool({
  name: "dotnet_restore",
  description: "Restore NuGet packages for solution or project",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .sln or .csproj file (required)"
      },
      force: {
        type: "boolean",
        default: false,
        description: "Force re-download of all packages"
      },
      noCacheRefresh: {
        type: "boolean",
        default: false,
        description: "Don't refresh package cache"
      },
      verbosity: {
        type: "string",
        enum: ["quiet", "minimal", "normal"],
        default: "minimal",
        description: "Output verbosity"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, force, noCacheRefresh, verbosity } = request.params;

  const args = ["restore", projectPath];

  if (force) args.push("--force");
  if (noCacheRefresh) args.push("--no-cache");
  if (verbosity) args.push("--verbosity", verbosity);

  const result = await executeDotnetCommand("dotnet", args);
  const parsedResult = parseRestoreOutput(result.stdout);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedResult, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "success": true,
  "packagesRestored": 127,
  "duration": "3.5s",
  "errors": []
}
```

---

### 7. dotnet_list_package

**Purpose:** List NuGet packages and check for vulnerabilities

```typescript
server.registerTool({
  name: "dotnet_list_package",
  description: "List NuGet packages with version information and vulnerability check",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .sln or .csproj file (required)"
      },
      outdated: {
        type: "boolean",
        default: false,
        description: "Show only outdated packages"
      },
      vulnerable: {
        type: "boolean",
        default: false,
        description: "Show only packages with known vulnerabilities"
      },
      deprecated: {
        type: "boolean",
        default: false,
        description: "Show only deprecated packages"
      },
      includeTransitive: {
        type: "boolean",
        default: false,
        description: "Include transitive dependencies"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, outdated, vulnerable, deprecated, includeTransitive } = request.params;

  const args = ["list", projectPath, "package"];

  if (outdated) args.push("--outdated");
  if (vulnerable) args.push("--vulnerable");
  if (deprecated) args.push("--deprecated");
  if (includeTransitive) args.push("--include-transitive");

  const result = await executeDotnetCommand("dotnet", args);
  const parsedResult = parsePackageListOutput(result.stdout);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedResult, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "projects": [
    {
      "name": "Rogue.API",
      "packages": [
        {
          "name": "Microsoft.EntityFrameworkCore",
          "requestedVersion": "6.0.25",
          "resolvedVersion": "6.0.25",
          "latestVersion": "6.0.26",
          "vulnerabilities": [],
          "deprecated": false
        },
        {
          "name": "Newtonsoft.Json",
          "requestedVersion": "13.0.1",
          "resolvedVersion": "13.0.1",
          "latestVersion": "13.0.3",
          "vulnerabilities": [
            {
              "severity": "Moderate",
              "advisoryUrl": "https://github.com/advisories/GHSA-5crp-9r3c-p9vr"
            }
          ],
          "deprecated": false
        }
      ]
    }
  ],
  "summary": {
    "totalPackages": 127,
    "outdated": 12,
    "vulnerable": 1,
    "deprecated": 0
  }
}
```

---

### 8. dotnet_add_package

**Purpose:** Add NuGet package to project

```typescript
server.registerTool({
  name: "dotnet_add_package",
  description: "Add NuGet package to project",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file (required)"
      },
      packageName: {
        type: "string",
        description: "NuGet package name (required)"
      },
      version: {
        type: "string",
        description: "Package version (omit for latest)"
      },
      prerelease: {
        type: "boolean",
        default: false,
        description: "Allow prerelease versions"
      }
    },
    required: ["projectPath", "packageName"]
  }
}, async (request) => {
  const { projectPath, packageName, version, prerelease } = request.params;

  const args = ["add", projectPath, "package", packageName];

  if (version) args.push("--version", version);
  if (prerelease) args.push("--prerelease");

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          packageName: packageName,
          version: extractInstalledVersion(result.stdout),
          message: result.stdout
        }, null, 2)
      }
    ]
  };
});
```

---

### 9. dotnet_remove_package

**Purpose:** Remove NuGet package from project

```typescript
server.registerTool({
  name: "dotnet_remove_package",
  description: "Remove NuGet package from project",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file (required)"
      },
      packageName: {
        type: "string",
        description: "NuGet package name (required)"
      }
    },
    required: ["projectPath", "packageName"]
  }
}, async (request) => {
  const { projectPath, packageName } = request.params;

  const args = ["remove", projectPath, "package", packageName];

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          packageName: packageName,
          message: `Package ${packageName} removed successfully`
        }, null, 2)
      }
    ]
  };
});
```

---

### 10. dotnet_trace_collect

**Purpose:** Collect performance trace data

```typescript
server.registerTool({
  name: "dotnet_trace_collect",
  description: "Collect performance trace data from running .NET application",
  inputSchema: {
    type: "object",
    properties: {
      processId: {
        type: "number",
        description: "Process ID to trace (required)"
      },
      duration: {
        type: "number",
        default: 10,
        description: "Duration in seconds to collect trace"
      },
      outputPath: {
        type: "string",
        description: "Output file path (default: ./trace.nettrace)"
      },
      profile: {
        type: "string",
        enum: ["cpu-sampling", "gc-verbose", "gc-collect"],
        default: "cpu-sampling",
        description: "Trace profile"
      }
    },
    required: ["processId"]
  }
}, async (request) => {
  const { processId, duration, outputPath, profile } = request.params;

  const args = ["trace", "collect", "--process-id", processId.toString()];

  if (duration) args.push("--duration", `00:00:${duration}`);
  if (outputPath) args.push("--output", outputPath);
  if (profile) args.push("--profile", profile);

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          traceFile: outputPath || "./trace.nettrace",
          message: "Trace collected successfully. Use PerfView or Visual Studio to analyze."
        }, null, 2)
      }
    ]
  };
});
```

---

### 11. dotnet_counters_monitor

**Purpose:** Monitor live performance counters

```typescript
server.registerTool({
  name: "dotnet_counters_monitor",
  description: "Monitor live performance counters (CPU, memory, GC, exceptions)",
  inputSchema: {
    type: "object",
    properties: {
      processId: {
        type: "number",
        description: "Process ID to monitor (required)"
      },
      duration: {
        type: "number",
        default: 10,
        description: "Duration in seconds to monitor"
      },
      refreshInterval: {
        type: "number",
        default: 1,
        description: "Refresh interval in seconds"
      },
      counters: {
        type: "array",
        items: { type: "string" },
        description: "Specific counters to monitor (e.g., ['cpu-usage', 'working-set'])"
      }
    },
    required: ["processId"]
  }
}, async (request) => {
  const { processId, duration, refreshInterval, counters } = request.params;

  const args = ["counters", "monitor", "--process-id", processId.toString()];

  if (refreshInterval) args.push("--refresh-interval", refreshInterval.toString());
  if (counters && counters.length > 0) args.push("--counters", counters.join(","));

  const result = await executeDotnetCommandWithTimeout("dotnet", args, duration * 1000);
  const parsedCounters = parseCountersOutput(result.stdout);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedCounters, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "snapshots": [
    {
      "timestamp": "2025-11-18T10:30:00Z",
      "cpuUsage": 12.5,
      "workingSet": 256.3,
      "gcHeapSize": 128.7,
      "gen0Collections": 45,
      "gen1Collections": 12,
      "gen2Collections": 3,
      "exceptionCount": 2
    }
  ],
  "averages": {
    "cpuUsage": 15.2,
    "workingSet": 245.8,
    "gcHeapSize": 130.2
  }
}
```

---

### 12. dotnet_format

**Purpose:** Format code with dotnet-format

```typescript
server.registerTool({
  name: "dotnet_format",
  description: "Format C# code using dotnet format tool",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .sln or .csproj file (required)"
      },
      verifyOnly: {
        type: "boolean",
        default: false,
        description: "Check formatting without making changes"
      },
      include: {
        type: "array",
        items: { type: "string" },
        description: "File paths to include (glob patterns)"
      },
      exclude: {
        type: "array",
        items: { type: "string" },
        description: "File paths to exclude (glob patterns)"
      },
      severity: {
        type: "string",
        enum: ["info", "warn", "error"],
        default: "warn",
        description: "Minimum severity to format"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, verifyOnly, include, exclude, severity } = request.params;

  const args = ["format", projectPath];

  if (verifyOnly) args.push("--verify-no-changes");
  if (include && include.length > 0) args.push("--include", include.join(","));
  if (exclude && exclude.length > 0) args.push("--exclude", exclude.join(","));
  if (severity) args.push("--severity", severity);

  const result = await executeDotnetCommand("dotnet", args);
  const parsedResult = parseFormatOutput(result.stdout);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify(parsedResult, null, 2)
      }
    ]
  };
});
```

**Output Format:**
```json
{
  "filesFormatted": 23,
  "filesChecked": 150,
  "changes": [
    {
      "file": "Controllers/UserController.cs",
      "lineNumber": 45,
      "issue": "Spacing around operator",
      "severity": "warn"
    }
  ],
  "success": true
}
```

---

### 13. dotnet_ef_migrations_add

**Purpose:** Add Entity Framework Core migration

```typescript
server.registerTool({
  name: "dotnet_ef_migrations_add",
  description: "Add new Entity Framework Core migration",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file with DbContext (required)"
      },
      migrationName: {
        type: "string",
        description: "Migration name (required, e.g., 'AddUserEmailIndex')"
      },
      context: {
        type: "string",
        description: "DbContext class name (if multiple contexts exist)"
      },
      outputDir: {
        type: "string",
        description: "Output directory for migration files (default: Migrations/)"
      },
      namespace: {
        type: "string",
        description: "Namespace for migration classes"
      }
    },
    required: ["projectPath", "migrationName"]
  }
}, async (request) => {
  const { projectPath, migrationName, context, outputDir, namespace } = request.params;

  const args = ["ef", "migrations", "add", migrationName, "--project", projectPath];

  if (context) args.push("--context", context);
  if (outputDir) args.push("--output-dir", outputDir);
  if (namespace) args.push("--namespace", namespace);

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          migrationName: migrationName,
          files: extractMigrationFiles(result.stdout),
          message: result.stdout
        }, null, 2)
      }
    ]
  };
});
```

---

### 14. dotnet_ef_database_update

**Purpose:** Apply migrations to database

```typescript
server.registerTool({
  name: "dotnet_ef_database_update",
  description: "Apply Entity Framework Core migrations to database",
  inputSchema: {
    type: "object",
    properties: {
      projectPath: {
        type: "string",
        description: "Path to .csproj file with DbContext (required)"
      },
      migration: {
        type: "string",
        description: "Target migration name (omit for latest)"
      },
      context: {
        type: "string",
        description: "DbContext class name (if multiple contexts exist)"
      },
      connection: {
        type: "string",
        description: "Override connection string"
      }
    },
    required: ["projectPath"]
  }
}, async (request) => {
  const { projectPath, migration, context, connection } = request.params;

  const args = ["ef", "database", "update"];

  if (migration) args.push(migration);
  args.push("--project", projectPath);
  if (context) args.push("--context", context);
  if (connection) args.push("--connection", connection);

  const result = await executeDotnetCommand("dotnet", args);

  return {
    content: [
      {
        type: "text",
        text: JSON.stringify({
          success: result.exitCode === 0,
          targetMigration: migration || "latest",
          message: result.stdout
        }, null, 2)
      }
    ]
  };
});
```

---

## Implementation Requirements

### 1. Command Execution Utilities

**File:** `src/utils/command-executor.ts`

```typescript
import { spawn, ChildProcess } from 'child_process';

export interface CommandResult {
  exitCode: number;
  stdout: string;
  stderr: string;
  duration: number;
}

export async function executeDotnetCommand(
  command: string,
  args: string[],
  options?: { env?: Record<string, string>; timeout?: number }
): Promise<CommandResult> {
  return new Promise((resolve, reject) => {
    const startTime = Date.now();
    let stdout = '';
    let stderr = '';

    const child = spawn(command, args, {
      env: options?.env || process.env,
      shell: true
    });

    child.stdout.on('data', (data) => {
      stdout += data.toString();
    });

    child.stderr.on('data', (data) => {
      stderr += data.toString();
    });

    child.on('close', (exitCode) => {
      const duration = Date.now() - startTime;
      resolve({ exitCode: exitCode || 0, stdout, stderr, duration });
    });

    child.on('error', (error) => {
      reject(new Error(`Command execution failed: ${error.message}`));
    });

    if (options?.timeout) {
      setTimeout(() => {
        child.kill();
        reject(new Error(`Command timed out after ${options.timeout}ms`));
      }, options.timeout);
    }
  });
}
```

### 2. Output Parsers

**File:** `src/utils/output-parser.ts`

```typescript
export function parseTestResults(output: string, format: string): TestResults {
  if (format === 'trx') {
    return parseTrxFormat(output);
  } else if (format === 'json') {
    return JSON.parse(output);
  } else {
    return parseConsoleFormat(output);
  }
}

function parseTrxFormat(output: string): TestResults {
  // Parse TRX XML format
  // Extract: total, passed, failed, skipped, duration, failure details

  const totalMatch = output.match(/Total tests: (\d+)/);
  const passedMatch = output.match(/Passed: (\d+)/);
  const failedMatch = output.match(/Failed: (\d+)/);
  const skippedMatch = output.match(/Skipped: (\d+)/);

  return {
    summary: {
      total: totalMatch ? parseInt(totalMatch[1]) : 0,
      passed: passedMatch ? parseInt(passedMatch[1]) : 0,
      failed: failedMatch ? parseInt(failedMatch[1]) : 0,
      skipped: skippedMatch ? parseInt(skippedMatch[1]) : 0,
      duration: extractDuration(output)
    },
    failures: extractFailures(output),
    coverage: extractCoverage(output)
  };
}

export function parseBuildOutput(stdout: string, stderr: string): BuildResult {
  const warningMatches = stdout.match(/(\d+) Warning\(s\)/);
  const errorMatches = stdout.match(/(\d+) Error\(s\)/);

  return {
    success: !stderr.includes('Build FAILED'),
    warnings: warningMatches ? parseInt(warningMatches[1]) : 0,
    errors: errorMatches ? parseInt(errorMatches[1]) : 0,
    duration: extractDuration(stdout),
    projects: extractProjectStatus(stdout),
    warningMessages: extractWarnings(stdout),
    errorMessages: extractErrors(stderr)
  };
}

export function parsePackageListOutput(output: string): PackageListResult {
  const lines = output.split('\n');
  const projects: ProjectPackages[] = [];

  let currentProject: ProjectPackages | null = null;

  for (const line of lines) {
    if (line.includes('Project ')) {
      if (currentProject) projects.push(currentProject);
      currentProject = {
        name: extractProjectName(line),
        packages: []
      };
    } else if (currentProject && line.trim().startsWith('>')) {
      const pkg = parsePackageLine(line);
      if (pkg) currentProject.packages.push(pkg);
    }
  }

  if (currentProject) projects.push(currentProject);

  return {
    projects,
    summary: calculatePackageSummary(projects)
  };
}
```

### 3. Error Handling

**File:** `src/utils/error-handler.ts`

```typescript
export class DotnetCliError extends Error {
  constructor(
    public exitCode: number,
    public stdout: string,
    public stderr: string,
    public command: string
  ) {
    super(`Dotnet CLI command failed with exit code ${exitCode}`);
    this.name = 'DotnetCliError';
  }
}

export function parseDotnetError(stderr: string): {
  type: string;
  message: string;
  suggestions: string[];
} {
  if (stderr.includes('NETSDK1045')) {
    return {
      type: 'SDK_VERSION_MISMATCH',
      message: 'The current .NET SDK does not support targeting this version',
      suggestions: [
        'Update global.json to match installed SDK',
        'Install the required .NET SDK version',
        'Check dotnet --list-sdks for available versions'
      ]
    };
  }

  if (stderr.includes('NU1101')) {
    return {
      type: 'PACKAGE_NOT_FOUND',
      message: 'Unable to find package',
      suggestions: [
        'Verify package name spelling',
        'Check NuGet package sources',
        'Try dotnet restore --force'
      ]
    };
  }

  if (stderr.includes('CS0246') || stderr.includes('CS0103')) {
    return {
      type: 'COMPILATION_ERROR',
      message: 'Type or namespace not found',
      suggestions: [
        'Add missing using directive',
        'Add package reference',
        'Run dotnet restore'
      ]
    };
  }

  return {
    type: 'UNKNOWN_ERROR',
    message: stderr,
    suggestions: ['Check dotnet CLI output for details']
  };
}
```

### 4. Path Validation

**File:** `src/utils/path-validator.ts`

```typescript
import { existsSync, statSync } from 'fs';
import { resolve } from 'path';

export function validateProjectPath(path: string): {
  valid: boolean;
  absolutePath?: string;
  error?: string;
} {
  try {
    const absolutePath = resolve(path);

    if (!existsSync(absolutePath)) {
      return { valid: false, error: `Path does not exist: ${absolutePath}` };
    }

    const stats = statSync(absolutePath);

    if (stats.isFile()) {
      if (!absolutePath.endsWith('.csproj') && !absolutePath.endsWith('.sln')) {
        return { valid: false, error: 'File must be .csproj or .sln' };
      }
    } else if (stats.isDirectory()) {
      // Check if directory contains .csproj file
      const fs = require('fs');
      const files = fs.readdirSync(absolutePath);
      const hasCsproj = files.some((f: string) => f.endsWith('.csproj'));

      if (!hasCsproj) {
        return { valid: false, error: 'Directory must contain .csproj file' };
      }
    }

    return { valid: true, absolutePath };
  } catch (error) {
    return { valid: false, error: `Path validation failed: ${error}` };
  }
}
```

### 5. Type Definitions

**File:** `src/types/dotnet-cli.types.ts`

```typescript
export interface TestResults {
  summary: {
    total: number;
    passed: number;
    failed: number;
    skipped: number;
    duration: string;
  };
  failures: TestFailure[];
  coverage?: {
    lineCoverage: number;
    branchCoverage: number;
  };
}

export interface TestFailure {
  testName: string;
  errorMessage: string;
  stackTrace: string;
}

export interface BuildResult {
  success: boolean;
  warnings: number;
  errors: number;
  duration: string;
  projects: ProjectBuildStatus[];
  warningMessages: string[];
  errorMessages: string[];
}

export interface ProjectBuildStatus {
  name: string;
  status: 'succeeded' | 'failed';
  duration: string;
}

export interface PackageListResult {
  projects: ProjectPackages[];
  summary: {
    totalPackages: number;
    outdated: number;
    vulnerable: number;
    deprecated: number;
  };
}

export interface ProjectPackages {
  name: string;
  packages: PackageInfo[];
}

export interface PackageInfo {
  name: string;
  requestedVersion: string;
  resolvedVersion: string;
  latestVersion?: string;
  vulnerabilities: Vulnerability[];
  deprecated: boolean;
}

export interface Vulnerability {
  severity: 'Low' | 'Moderate' | 'High' | 'Critical';
  advisoryUrl: string;
}
```

---

## Usage Examples

### Example 1: TDD Workflow with dotnet_test

**Agent:** `tdd-specialist`

**Scenario:** Run unit tests for UserRepo class after adding new method

```typescript
// Agent calls dotnet_test tool
{
  "projectPath": "C:\\SoloManager\\Rogue.API.Tests\\Rogue.API.Tests.csproj",
  "filter": "FullyQualifiedName~UserRepoTests",
  "collectCoverage": true,
  "logger": "trx"
}

// Response
{
  "summary": {
    "total": 25,
    "passed": 24,
    "failed": 1,
    "skipped": 0,
    "duration": "2.3s"
  },
  "failures": [
    {
      "testName": "UserRepoTests.GetUserByEmailAsync_ShouldReturnUser_WhenEmailExists",
      "errorMessage": "Assert.NotNull() Failure",
      "stackTrace": "..."
    }
  ],
  "coverage": {
    "lineCoverage": 92.5,
    "branchCoverage": 85.0
  }
}

// Agent analyzes failure and suggests fix
```

### Example 2: Package Vulnerability Check

**Agent:** `security-auditor`

**Scenario:** Check for vulnerable NuGet packages before deployment

```typescript
// Agent calls dotnet_list_package tool
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "vulnerable": true,
  "includeTransitive": true
}

// Response
{
  "projects": [
    {
      "name": "Rogue.API",
      "packages": [
        {
          "name": "Newtonsoft.Json",
          "requestedVersion": "13.0.1",
          "resolvedVersion": "13.0.1",
          "latestVersion": "13.0.3",
          "vulnerabilities": [
            {
              "severity": "Moderate",
              "advisoryUrl": "https://github.com/advisories/GHSA-5crp-9r3c-p9vr"
            }
          ]
        }
      ]
    }
  ],
  "summary": {
    "vulnerable": 1
  }
}

// Agent recommends: dotnet add package Newtonsoft.Json --version 13.0.3
```

### Example 3: Performance Monitoring

**Agent:** `performance-engineer`

**Scenario:** Monitor API performance during load test

```typescript
// Step 1: Start API with dotnet_run
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "launchProfile": "https",
  "noBuild": false
}

// Response includes processId: 12345

// Step 2: Monitor counters with dotnet_counters_monitor
{
  "processId": 12345,
  "duration": 60,
  "refreshInterval": 5,
  "counters": ["cpu-usage", "working-set", "gc-heap-size"]
}

// Response
{
  "snapshots": [
    { "timestamp": "...", "cpuUsage": 12.5, "workingSet": 256.3, "gcHeapSize": 128.7 },
    { "timestamp": "...", "cpuUsage": 18.2, "workingSet": 278.1, "gcHeapSize": 135.2 }
  ],
  "averages": {
    "cpuUsage": 15.2,
    "workingSet": 265.8,
    "gcHeapSize": 132.1
  }
}

// Agent analyzes: "Working set increased 8%, recommend investigating memory leak"
```

### Example 4: EF Core Migration Workflow

**Agent:** `efcore-migration-specialist`

**Scenario:** Add index to Users table EmailId column

```typescript
// Step 1: Add migration
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "migrationName": "AddIndexUsersEmailId",
  "context": "RogueDbContext"
}

// Response
{
  "success": true,
  "migrationName": "AddIndexUsersEmailId",
  "files": [
    "Migrations/20251118_AddIndexUsersEmailId.cs",
    "Migrations/20251118_AddIndexUsersEmailId.Designer.cs"
  ]
}

// Step 2: Agent reviews generated migration file (using filesystem MCP)

// Step 3: Apply migration to dev database
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "context": "RogueDbContext",
  "connection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;..."
}

// Response
{
  "success": true,
  "targetMigration": "latest",
  "message": "Applying migration '20251118_AddIndexUsersEmailId'... Done."
}
```

### Example 5: Code Formatting Before Commit

**Agent:** `code-reviewer`

**Scenario:** Verify code formatting before git commit

```typescript
// Step 1: Check formatting (verify-only mode)
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "verifyOnly": true,
  "severity": "warn"
}

// Response
{
  "filesFormatted": 0,
  "filesChecked": 150,
  "changes": [
    {
      "file": "Controllers/UserController.cs",
      "lineNumber": 45,
      "issue": "Spacing around operator",
      "severity": "warn"
    }
  ],
  "success": false
}

// Step 2: Apply formatting
{
  "projectPath": "C:\\SoloManager\\Rogue.API\\Rogue.API.csproj",
  "verifyOnly": false
}

// Response
{
  "filesFormatted": 1,
  "filesChecked": 150,
  "changes": [],
  "success": true
}
```

---

## Testing Strategy

### 1. Unit Tests (Tool Implementation)

**Test File:** `tests/tools/dotnet-test.test.ts`

```typescript
import { describe, it, expect, beforeEach } from 'vitest';
import { executeDotnetCommand } from '../src/utils/command-executor';
import { parseTestResults } from '../src/utils/output-parser';

describe('dotnet_test tool', () => {
  it('should parse TRX output correctly', async () => {
    const sampleOutput = `
      Total tests: 150
      Passed: 145
      Failed: 3
      Skipped: 2
      Duration: 5.2s
    `;

    const result = parseTestResults(sampleOutput, 'trx');

    expect(result.summary.total).toBe(150);
    expect(result.summary.passed).toBe(145);
    expect(result.summary.failed).toBe(3);
  });

  it('should handle test filter parameter', async () => {
    const result = await executeDotnetCommand('dotnet', [
      'test',
      '--filter', 'FullyQualifiedName~UserRepo'
    ]);

    expect(result.exitCode).toBe(0);
  });
});
```

### 2. Integration Tests (Real CLI Execution)

**Test File:** `tests/integration/solomanager.test.ts`

```typescript
import { describe, it, expect } from 'vitest';
import { dotnetTest, dotnetBuild, dotnetListPackage } from '../src/index';

describe('SoloManager Integration Tests', () => {
  const API_PROJECT = 'C:\\SoloManager\\Rogue.API\\Rogue.API.csproj';

  it('should build Rogue.API project', async () => {
    const result = await dotnetBuild({
      projectPath: API_PROJECT,
      configuration: 'Debug'
    });

    expect(result.success).toBe(true);
    expect(result.errors).toBe(0);
  });

  it('should list packages with vulnerabilities', async () => {
    const result = await dotnetListPackage({
      projectPath: API_PROJECT,
      vulnerable: true
    });

    expect(result.summary.totalPackages).toBeGreaterThan(0);
  });
});
```

### 3. Output Parsing Tests

**Test File:** `tests/parsers/package-list.test.ts`

```typescript
import { describe, it, expect } from 'vitest';
import { parsePackageListOutput } from '../src/utils/output-parser';

describe('Package List Parser', () => {
  it('should parse vulnerable packages', () => {
    const output = `
      Project 'Rogue.API' has the following package references
         > Newtonsoft.Json    13.0.1    13.0.1    13.0.3
           Severity: Moderate
           Advisory: https://github.com/advisories/GHSA-5crp-9r3c-p9vr
    `;

    const result = parsePackageListOutput(output);

    expect(result.projects[0].name).toBe('Rogue.API');
    expect(result.projects[0].packages[0].vulnerabilities.length).toBe(1);
    expect(result.projects[0].packages[0].vulnerabilities[0].severity).toBe('Moderate');
  });
});
```

### 4. Error Handling Tests

**Test File:** `tests/errors/dotnet-errors.test.ts`

```typescript
import { describe, it, expect } from 'vitest';
import { parseDotnetError } from '../src/utils/error-handler';

describe('Dotnet Error Parser', () => {
  it('should identify SDK version mismatch', () => {
    const stderr = 'error NETSDK1045: The current .NET SDK does not support...';
    const parsed = parseDotnetError(stderr);

    expect(parsed.type).toBe('SDK_VERSION_MISMATCH');
    expect(parsed.suggestions.length).toBeGreaterThan(0);
  });

  it('should identify missing package', () => {
    const stderr = 'error NU1101: Unable to find package...';
    const parsed = parseDotnetError(stderr);

    expect(parsed.type).toBe('PACKAGE_NOT_FOUND');
  });
});
```

### 5. SoloManager-Specific Tests

**Test Checklist:**

- [ ] Build Rogue.API project (Debug and Release)
- [ ] Build Rogue.Web project
- [ ] Build Rogue.sln solution
- [ ] Run Rogue.API.Tests with coverage
- [ ] List packages for all 3 projects
- [ ] Check for vulnerable packages
- [ ] Add/remove test package
- [ ] Format code in Controllers/ directory
- [ ] Add test migration (rollback after)
- [ ] Monitor API performance counters

---

## Deployment Instructions

### 1. Prerequisites

**System Requirements:**
- Node.js 18+ with npm
- .NET 6 SDK installed
- Access to SoloManager repository

**Install Dependencies:**
```bash
npm install @modelcontextprotocol/sdk
npm install typescript ts-node
npm install -D vitest @types/node
```

### 2. Build & Run

**Development Mode:**
```bash
# Build TypeScript
npm run build

# Run server
npm start

# Or use ts-node for development
npx ts-node src/index.ts
```

**Production Mode:**
```bash
# Build for production
npm run build:prod

# Start server
node dist/index.js
```

### 3. MCP Server Registration

**Add to Claude Code Configuration:**

**File:** `C:\Users\Stephen Baltazar\.claude\.mcp.json`

```json
{
  "mcpServers": {
    "dotnet-cli": {
      "command": "node",
      "args": ["C:\\path\\to\\dotnet-cli-mcp-server\\dist\\index.js"],
      "env": {
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1"
      }
    }
  }
}
```

**Verify Installation:**
```bash
# In Claude Code, run:
/mcp list

# Should show:
# - dotnet-cli (14 tools available)
```

### 4. Environment Configuration

**File:** `.env` (in MCP server directory)

```env
# .NET CLI Settings
DOTNET_CLI_TELEMETRY_OPTOUT=1
DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
DOTNET_NOLOGO=1

# Default paths (optional)
DEFAULT_SOLUTION_PATH=C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.sln
DEFAULT_API_PROJECT=C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.API\Rogue.API.csproj
DEFAULT_WEB_PROJECT=C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\Rogue.Web\Rogue.Web.csproj

# Timeout settings (milliseconds)
COMMAND_TIMEOUT=300000
WATCH_MODE_TIMEOUT=0

# Logging
LOG_LEVEL=info
LOG_FILE=./dotnet-cli-mcp.log
```

### 5. Troubleshooting

**Common Issues:**

1. **"dotnet command not found"**
   - Verify .NET SDK installed: `dotnet --version`
   - Add .NET to PATH environment variable

2. **MCP server not responding**
   - Check server logs in `dotnet-cli-mcp.log`
   - Verify Node.js version: `node --version` (must be 18+)

3. **Permission errors on Windows**
   - Run as Administrator
   - Check file permissions on project directories

4. **Tool execution timeout**
   - Increase `COMMAND_TIMEOUT` in .env
   - Use `--no-build` flag for faster execution

---

## Integration with SoloManager

### Agent Usage Patterns

**1. TDD-Specialist Agent**
```typescript
// Before writing code, run tests
await dotnet_test({
  projectPath: "Rogue.API.Tests/Rogue.API.Tests.csproj",
  filter: "FullyQualifiedName~UserRepo",
  collectCoverage: true
});

// After implementing feature, verify tests pass
// Ensure 95%+ code coverage
```

**2. EFCore-Migration-Specialist Agent**
```typescript
// Add migration after DbContext changes
await dotnet_ef_migrations_add({
  projectPath: "Rogue.API/Rogue.API.csproj",
  migrationName: "AddIndexUsersEmailId",
  context: "RogueDbContext"
});

// Review generated migration files (use filesystem MCP)

// Apply to dev database
await dotnet_ef_database_update({
  projectPath: "Rogue.API/Rogue.API.csproj",
  context: "RogueDbContext"
});
```

**3. Security-Auditor Agent**
```typescript
// Check for vulnerable packages before deployment
const result = await dotnet_list_package({
  projectPath: "Rogue.API/Rogue.API.csproj",
  vulnerable: true,
  includeTransitive: true
});

if (result.summary.vulnerable > 0) {
  // Alert user and recommend updates
}
```

**4. Performance-Engineer Agent**
```typescript
// Start API
const runResult = await dotnet_run({
  projectPath: "Rogue.API/Rogue.API.csproj",
  launchProfile: "https"
});

// Monitor performance for 60 seconds
const perfData = await dotnet_counters_monitor({
  processId: runResult.processId,
  duration: 60,
  counters: ["cpu-usage", "working-set", "gc-heap-size"]
});

// Analyze results and recommend optimizations
```

**5. Code-Reviewer Agent**
```typescript
// Before commit, check formatting
const formatResult = await dotnet_format({
  projectPath: "Rogue.API/Rogue.API.csproj",
  verifyOnly: true
});

if (!formatResult.success) {
  // Apply formatting
  await dotnet_format({
    projectPath: "Rogue.API/Rogue.API.csproj",
    verifyOnly: false
  });
}
```

### Multi-Tool Workflows

**Complete TDD Workflow:**
```
1. dotnet_clean → Clean build artifacts
2. dotnet_restore → Restore packages
3. dotnet_build → Build with warnings as errors
4. dotnet_test → Run tests with coverage
5. dotnet_format → Verify code formatting
6. (if all pass) → Commit code
```

**Database Migration Workflow:**
```
1. dotnet_ef_migrations_add → Create migration
2. (Review migration files with filesystem MCP)
3. dotnet_ef_database_update → Apply to dev database
4. dotnet_test → Run integration tests
5. (Verify with mssql MCP tool)
6. (if verified) → Commit migration
```

**Package Update Workflow:**
```
1. dotnet_list_package --vulnerable → Find vulnerable packages
2. dotnet_add_package --version X.Y.Z → Update packages
3. dotnet_build → Verify build succeeds
4. dotnet_test → Run tests
5. (if tests pass) → Commit changes
```

---

## Next Steps

### Phase 1: Core Implementation (1-2 days)

- [ ] Set up project structure
- [ ] Implement `executeDotnetCommand` utility
- [ ] Implement 5 HIGH priority tools:
  - [ ] dotnet_test
  - [ ] dotnet_build
  - [ ] dotnet_run
  - [ ] dotnet_restore
  - [ ] dotnet_list_package

### Phase 2: Output Parsers (1 day)

- [ ] Implement test result parser (TRX, JSON, console)
- [ ] Implement build output parser
- [ ] Implement package list parser
- [ ] Add error handling and suggestions

### Phase 3: Advanced Tools (2 days)

- [ ] Implement dotnet_watch (background process management)
- [ ] Implement dotnet_trace_collect
- [ ] Implement dotnet_counters_monitor
- [ ] Implement dotnet_format

### Phase 4: EF Core Tools (1 day)

- [ ] Implement dotnet_ef_migrations_add
- [ ] Implement dotnet_ef_database_update
- [ ] Test with SoloManager RogueDbContext

### Phase 5: Testing & Validation (1 day)

- [ ] Write unit tests for all parsers
- [ ] Write integration tests with SoloManager
- [ ] Test all 14 tools with real projects
- [ ] Performance benchmarking

### Phase 6: Documentation & Deployment (1 day)

- [ ] Write README.md with setup instructions
- [ ] Create usage examples for each tool
- [ ] Document agent integration patterns
- [ ] Deploy to Claude Code MCP configuration

---

## Success Criteria

**MCP Server is considered complete when:**

1. ✅ All 14 tools implemented and tested
2. ✅ Structured JSON responses for all outputs
3. ✅ Error handling with actionable suggestions
4. ✅ Integration tests pass with SoloManager projects
5. ✅ Documentation complete (README, usage examples)
6. ✅ Registered in Claude Code .mcp.json
7. ✅ All 9 SoloManager agents can use tools effectively
8. ✅ Performance benchmarks meet targets:
   - dotnet_test: < 10s for 150 tests
   - dotnet_build: < 30s for solution
   - dotnet_list_package: < 5s

---

## Appendix: TypeScript SDK Reference

### MCP Server Template

```typescript
import { Server } from '@modelcontextprotocol/sdk/server/index.js';
import { StdioServerTransport } from '@modelcontextprotocol/sdk/server/stdio.js';

const server = new Server({
  name: 'dotnet-cli',
  version: '1.0.0'
}, {
  capabilities: {
    tools: {}
  }
});

// Register tools
server.registerTool({ ... }, async (request) => { ... });

// Start server
const transport = new StdioServerTransport();
await server.connect(transport);
```

### Tool Response Format

```typescript
return {
  content: [
    {
      type: "text",
      text: JSON.stringify(result, null, 2)
    }
  ]
};
```

---

**End of Specification**

**Total Word Count:** ~8,500 words
**Total Lines:** ~1,850 lines
**Ready for Implementation:** Yes
**Next Action:** Begin Phase 1 implementation
