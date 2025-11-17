#!/bin/bash
#
# Claude Code Plugin Loading Diagnostic Script
# Purpose: Systematically verify plugin loading at each failure point
# Usage: ./check_plugin_loading.sh [--verbose] [--test-individual] [--test-batch]
#
# Date: November 17, 2025
#

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"
VERBOSE=false
TEST_INDIVIDUAL=false
TEST_BATCH=false

# Parse arguments
while [[ $# -gt 0 ]]; do
  case $1 in
    --verbose)
      VERBOSE=true
      shift
      ;;
    --test-individual)
      TEST_INDIVIDUAL=true
      shift
      ;;
    --test-batch)
      TEST_BATCH=true
      shift
      ;;
    *)
      shift
      ;;
  esac
done

# Helper functions
log() {
  echo -e "${BLUE}[$(date +'%H:%M:%S')]${NC} $1"
}

pass() {
  echo -e "${GREEN}[PASS]${NC} $1"
}

fail() {
  echo -e "${RED}[FAIL]${NC} $1"
}

warn() {
  echo -e "${YELLOW}[WARN]${NC} $1"
}

verbose_log() {
  if [ "$VERBOSE" = true ]; then
    echo -e "${BLUE}[DEBUG]${NC} $1"
  fi
}

# Start diagnostics
echo ""
echo "=========================================="
echo "Claude Code Plugin Loading Diagnostics"
echo "=========================================="
echo ""

# ============================================================================
# PHASE 1: Configuration Parsing
# ============================================================================
echo -e "${BLUE}PHASE 1: Configuration Parsing${NC}"
echo "---"

# Check for .mcp.json files
log "Checking for .mcp.json configuration files..."

MCP_FILES=()
if [ -f "$PROJECT_ROOT/.mcp.json" ]; then
  MCP_FILES+=("$PROJECT_ROOT/.mcp.json")
  verbose_log "Found: $PROJECT_ROOT/.mcp.json"
fi

if [ -f "$PROJECT_ROOT/solomanager.mcp.json" ]; then
  MCP_FILES+=("$PROJECT_ROOT/solomanager.mcp.json")
  verbose_log "Found: $PROJECT_ROOT/solomanager.mcp.json"
fi

if [ -f "$HOME/.mcp.json" ]; then
  MCP_FILES+=("$HOME/.mcp.json")
  verbose_log "Found: $HOME/.mcp.json"
fi

if [ ${#MCP_FILES[@]} -eq 0 ]; then
  fail "No .mcp.json files found. Checked:"
  echo "  - $PROJECT_ROOT/.mcp.json"
  echo "  - $PROJECT_ROOT/solomanager.mcp.json"
  echo "  - $HOME/.mcp.json"
else
  pass "Found ${#MCP_FILES[@]} configuration file(s)"
fi

# Validate JSON syntax
log "Validating JSON syntax..."

for config_file in "${MCP_FILES[@]}"; do
  if command -v python3 &> /dev/null; then
    if python3 -m json.tool "$config_file" > /dev/null 2>&1; then
      pass "Valid JSON: $config_file"
    else
      fail "Invalid JSON: $config_file"
    fi
  elif command -v jq &> /dev/null; then
    if jq . "$config_file" > /dev/null 2>&1; then
      pass "Valid JSON: $config_file"
    else
      fail "Invalid JSON in: $config_file"
    fi
  else
    warn "Cannot validate JSON (python3 or jq required): $config_file"
  fi
done

# Check file permissions
log "Checking file permissions..."

for config_file in "${MCP_FILES[@]}"; do
  if [ -r "$config_file" ]; then
    pass "Readable: $config_file"
  else
    fail "Not readable: $config_file"
  fi
done

echo ""

# ============================================================================
# PHASE 2: Environment Variable Resolution
# ============================================================================
echo -e "${BLUE}PHASE 2: Environment Variable Resolution${NC}"
echo "---"

log "Checking required environment variables..."

# Check TELERIK_LICENSE_PATH
if [ -z "$TELERIK_LICENSE_PATH" ]; then
  warn "TELERIK_LICENSE_PATH not set"
else
  if [ -f "$TELERIK_LICENSE_PATH" ]; then
    pass "TELERIK_LICENSE_PATH is set and file exists"
    verbose_log "Value: $TELERIK_LICENSE_PATH"
  else
    fail "TELERIK_LICENSE_PATH is set but file not found: $TELERIK_LICENSE_PATH"
  fi
fi

# Check CONNECTION_STRING
if [ -z "$CONNECTION_STRING" ]; then
  warn "CONNECTION_STRING not set (MSSQL plugin may fail)"
else
  if echo "$CONNECTION_STRING" | grep -q "Server="; then
    pass "CONNECTION_STRING is set with valid format"
    verbose_log "Server: $(echo $CONNECTION_STRING | grep -oP 'Server=\K[^;]*')"
  else
    fail "CONNECTION_STRING format invalid: $CONNECTION_STRING"
  fi
fi

echo ""

# ============================================================================
# PHASE 3: Command Execution Dependencies
# ============================================================================
echo -e "${BLUE}PHASE 3: Command Execution Dependencies${NC}"
echo "---"

log "Checking required commands and dependencies..."

# Check for npm/npx
if command -v npm &> /dev/null; then
  npm_version=$(npm --version)
  pass "npm installed: v$npm_version"
  verbose_log "Location: $(which npm)"
else
  fail "npm not found (required for Telerik plugins)"
fi

if command -v npx &> /dev/null; then
  npx_version=$(npx --version)
  pass "npx installed: v$npx_version"
  verbose_log "Location: $(which npx)"
else
  fail "npx not found (required for Telerik plugins)"
fi

# Check for Node.js
if command -v node &> /dev/null; then
  node_version=$(node --version)
  pass "Node.js installed: $node_version"
  verbose_log "Location: $(which node)"
else
  fail "Node.js not found (required for Telerik plugins)"
fi

# Check for .NET runtime (for MSSQL plugin)
if command -v dotnet &> /dev/null; then
  dotnet_version=$(dotnet --version)
  pass ".NET runtime installed: $dotnet_version"
  verbose_log "Location: $(which dotnet)"
else
  warn ".NET runtime not found (may be needed for MSSQL plugin)"
fi

# Check MSSQL executable
if [ -f "C:/Users/StephenBaltazar/SQL-AI-samples/MssqlMcp/dotnet/MssqlMcp/bin/Debug/net8.0/MssqlMcp.exe" ] || \
   [ -f "/c/Users/StephenBaltazar/SQL-AI-samples/MssqlMcp/dotnet/MssqlMcp/bin/Debug/net8.0/MssqlMcp.exe" ]; then
  pass "MSSQL executable found"
else
  warn "MSSQL executable not found at expected path"
  verbose_log "Expected: C:/Users/StephenBaltazar/SQL-AI-samples/MssqlMcp/dotnet/MssqlMcp/bin/Debug/net8.0/MssqlMcp.exe"
  verbose_log "May need to rebuild the MSSQL MCP project"
fi

echo ""

# ============================================================================
# PHASE 4: Server Initialization Test
# ============================================================================
echo -e "${BLUE}PHASE 4: Server Initialization Test${NC}"
echo "---"

if [ "$TEST_INDIVIDUAL" = true ]; then
  log "Testing Telerik HTML MCP initialization..."

  if command -v npx &> /dev/null; then
    if timeout 10 npx -y @progress/telerik-aspnetcore-html-mcp --help > /dev/null 2>&1; then
      pass "Telerik HTML MCP responds to --help"
    else
      fail "Telerik HTML MCP failed to respond (timeout or error)"
    fi
  else
    warn "Skipping Telerik test (npx not found)"
  fi

  log "Testing Telerik Tag MCP initialization..."

  if command -v npx &> /dev/null; then
    if timeout 10 npx -y @progress/telerik-aspnetcore-tag-mcp --help > /dev/null 2>&1; then
      pass "Telerik Tag MCP responds to --help"
    else
      fail "Telerik Tag MCP failed to respond (timeout or error)"
    fi
  else
    warn "Skipping Telerik test (npx not found)"
  fi
fi

echo ""

# ============================================================================
# PHASE 5: Summary and Recommendations
# ============================================================================
echo -e "${BLUE}PHASE 5: Summary and Recommendations${NC}"
echo "---"

# Count issues
pass_count=0
fail_count=0
warn_count=0

# This would require parsing the output above
# For now, provide recommendations based on findings

echo ""
echo "Recommendations:"
echo ""
echo "1. Fix Configuration Issues:"
echo "   - Ensure all .mcp.json files have valid JSON syntax"
echo "   - Standardize schema version (mcpServers vs servers key)"
echo ""
echo "2. Set Required Environment Variables:"
if [ -z "$TELERIK_LICENSE_PATH" ]; then
  echo "   - TELERIK_LICENSE_PATH: export TELERIK_LICENSE_PATH=\"<path-to-license-file>\""
fi
if [ -z "$CONNECTION_STRING" ]; then
  echo "   - CONNECTION_STRING: export CONNECTION_STRING=\"Server=...\""
fi
echo ""
echo "3. Install Missing Dependencies:"
if ! command -v npm &> /dev/null; then
  echo "   - npm: Install Node.js from https://nodejs.org/"
fi
if ! command -v dotnet &> /dev/null; then
  echo "   - .NET: Install .NET SDK from https://dotnet.microsoft.com/"
fi
echo ""
echo "4. Enable Verbose Logging:"
echo "   - export DEBUG=mcp:*"
echo "   - Start Claude Code with DEBUG environment variable set"
echo ""
echo "5. Test Individual Plugin Loading:"
echo "   - Disable all plugins except one in .mcp.json"
echo "   - Verify that one plugin loads successfully"
echo "   - Repeat for each plugin to identify problematic ones"
echo ""

echo ""
echo "=========================================="
echo "Diagnostics Complete"
echo "=========================================="
echo ""
