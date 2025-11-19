#!/bin/bash

##############################################################################
# initialize-test-db.sh
#
# Bash equivalent of initialize-test-db.ps1 for Linux/macOS
#
# Initializes SQL Server test database with EF Core migrations for SoloManager.
#
# Usage:
#   ./scripts/initialize-test-db.sh
#   ./scripts/initialize-test-db.sh --connection "Server=custom;User Id=sa;Password=Test@1234;TrustServerCertificate=true"
#
# Prerequisites:
#   - Docker installed and running
#   - SQL Server container running (docker-compose up)
#   - .NET 6 SDK installed
#   - dotnet-ef tool installed: dotnet tool install -g dotnet-ef
#
##############################################################################

set -e  # Exit on error

# ============================================================================
# CONFIGURATION
# ============================================================================

CONNECTION_STRING="${1:-Server=localhost,1433;User Id=sa;Password=Test@1234;TrustServerCertificate=true}"
DATABASE_NAME="${2:-SoloManager_Test}"
MAX_RETRIES=30
RETRY_DELAY=2

# Color output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m'  # No Color

# Output functions
write_success() {
    echo -e "${GREEN}✓${NC} $1"
}

write_error() {
    echo -e "${RED}✗${NC} $1"
}

write_warning() {
    echo -e "${YELLOW}⚠${NC} $1"
}

write_info() {
    echo -e "${CYAN}→${NC} $1"
}

# ============================================================================
# STEP 1: VERIFY PREREQUISITES
# ============================================================================

write_info "Step 1: Verifying prerequisites..."

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    write_error "dotnet not found. Please install .NET 6 SDK"
    exit 1
fi

write_success "dotnet found: $(dotnet --version)"

# Check if dotnet-ef is installed
if ! dotnet ef --version &> /dev/null; then
    write_warning "dotnet-ef not found. Installing..."
    dotnet tool install -g dotnet-ef
    write_success "dotnet-ef installed"
else
    write_success "dotnet-ef found: $(dotnet ef --version)"
fi

# ============================================================================
# STEP 2: WAIT FOR SQL SERVER TO BE READY
# ============================================================================

write_info "Step 2: Waiting for SQL Server container to be ready..."

RETRY_COUNT=0
CONNECTED=false
START_TIME=$(date +%s)

while [ $RETRY_COUNT -lt $MAX_RETRIES ] && [ "$CONNECTED" = false ]; do
    # Try using docker exec to test SQL connection
    # This is more reliable than requiring sqlcmd

    if docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
        -S localhost -U sa -P "Test@1234" -Q "SELECT 1" &> /dev/null; then
        CONNECTED=true
        write_success "SQL Server is ready and accepting connections"
    else
        RETRY_COUNT=$((RETRY_COUNT + 1))
        if [ $RETRY_COUNT -lt $MAX_RETRIES ]; then
            write_info "Connection attempt failed, retrying in ${RETRY_DELAY}s (attempt $RETRY_COUNT/$MAX_RETRIES)..."
            sleep $RETRY_DELAY
        fi
    fi
done

if [ "$CONNECTED" = false ]; then
    END_TIME=$(date +%s)
    ELAPSED=$((END_TIME - START_TIME))
    write_error "SQL Server failed to start after $MAX_RETRIES attempts (${ELAPSED}s)"
    write_warning "Troubleshooting steps:"
    write_warning "1. Check Docker container is running: docker ps"
    write_warning "2. Check SQL Server logs: docker logs solomanager-test-db"
    write_warning "3. Try manually: docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P Test@1234"
    exit 1
fi

END_TIME=$(date +%s)
ELAPSED=$((END_TIME - START_TIME))
write_success "SQL Server ready in ${ELAPSED}s"

# ============================================================================
# STEP 3: VERIFY PROJECT STRUCTURE
# ============================================================================

write_info "Step 3: Verifying project structure..."

if [ ! -d "Rogue.API" ]; then
    write_error "Rogue.API directory not found!"
    write_info "Please run this script from project root directory containing Rogue.API/"
    exit 1
fi

if [ ! -f "Rogue.API/Rogue.API.csproj" ]; then
    write_error "Rogue.API.csproj not found!"
    exit 1
fi

write_success "Project structure verified"

# ============================================================================
# STEP 4: CREATE TEST DATABASE
# ============================================================================

write_info "Step 4: Creating test database..."

CREATE_DB_SQL="IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '$DATABASE_NAME')
BEGIN
    CREATE DATABASE [$DATABASE_NAME]
    PRINT 'Database created: $DATABASE_NAME'
END
ELSE
BEGIN
    PRINT 'Database already exists: $DATABASE_NAME'
END"

if docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P "Test@1234" -Q "$CREATE_DB_SQL" &> /dev/null; then
    write_success "Database '$DATABASE_NAME' ready"
else
    write_error "Failed to create database"
    exit 1
fi

# ============================================================================
# STEP 5: NAVIGATE TO PROJECT AND APPLY MIGRATIONS
# ============================================================================

write_info "Step 5: Applying EF Core migrations..."

pushd Rogue.API > /dev/null

# Build full connection string with database name
DB_CONNECTION_STRING="${CONNECTION_STRING};Database=${DATABASE_NAME}"

write_info "Applying migrations with connection: Server=localhost;Database=$DATABASE_NAME;..."

# Apply migrations with verbose output
if dotnet ef database update \
    --connection "$DB_CONNECTION_STRING" \
    --configuration Debug \
    --no-build \
    --verbose; then
    write_success "All migrations applied successfully"
else
    write_error "Failed to apply migrations"
    popd > /dev/null
    exit 1
fi

popd > /dev/null

# ============================================================================
# STEP 6: VERIFY DATABASE SETUP
# ============================================================================

write_info "Step 6: Verifying database setup..."

# Query table counts using docker exec
DBO_TABLE_COUNT=$(docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P "Test@1234" -d "$DATABASE_NAME" \
    -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'" \
    -h -1 2>/dev/null | tail -1 | xargs)

SCHEDULER_TABLE_COUNT=$(docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P "Test@1234" -d "$DATABASE_NAME" \
    -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Scheduler'" \
    -h -1 2>/dev/null | tail -1 | xargs)

TOTAL_TABLES=$((DBO_TABLE_COUNT + SCHEDULER_TABLE_COUNT))

if [ $TOTAL_TABLES -ge 360 ]; then
    write_success "Database schema verified:"
    write_success "  - dbo schema: $DBO_TABLE_COUNT tables (expected ~368)"
    write_success "  - Scheduler schema: $SCHEDULER_TABLE_COUNT tables (expected ~11)"
    write_success "  - Total: $TOTAL_TABLES tables"
else
    write_warning "Unexpected table count: $TOTAL_TABLES (expected ~379)"
    write_warning "This may indicate incomplete migrations"
fi

# ============================================================================
# STEP 7: COMPLETION
# ============================================================================

echo ""
write_success "Test database initialization complete!"

echo ""
write_info "Connection Details:"
write_info "  Server: localhost,1433"
write_info "  Database: $DATABASE_NAME"
write_info "  User: sa"
write_info "  Connection String: ${CONNECTION_STRING};Database=$DATABASE_NAME"

echo ""
write_info "Next Steps:"
write_info "  1. Run integration tests:"
write_info "     dotnet test Rogue.API.Tests"
echo ""
write_info "  2. Or run specific test file:"
write_info "     dotnet test Rogue.API.Tests --filter Integration"
echo ""
write_info "  3. To cleanup, stop Docker container:"
write_info "     docker-compose -f docker-compose.test.yml down"

echo ""
write_success "Database ready for testing!"

exit 0
