# CI/CD File Migration - Step-by-Step Implementation Guide

**Project:** SoloManager (.NET 6)
**Target:** Organize CI/CD and Docker configuration files
**Duration:** 30-45 minutes (includes testing)
**Risk Level:** LOW

---

## Overview

This guide provides exact commands and steps to reorganize CI/CD and Docker configuration files in SoloManager.

**What's Changing:**
- Docker Compose files moved to dedicated `docker/` directory
- Azure Pipelines archived (legacy)
- GitHub Actions confirmed as primary CI/CD

---

## Prerequisites

- [ ] Git access to repository
- [ ] Local copy of SoloManager repo
- [ ] Docker Desktop installed (for testing)
- [ ] Review of audit recommendations approved by team

---

## Step-by-Step Implementation

### STEP 1: Backup Current State

Before making any changes, create a backup:

```bash
# Navigate to project root
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"

# Verify git status (should be clean)
git status
# Expected: nothing to commit, working tree clean

# Create backup branch (optional but recommended)
git branch backup/pre-docker-migration
```

**Verification:**
```bash
# Confirm backup branch created
git branch -l | grep backup
# Expected: backup/pre-docker-migration
```

---

### STEP 2: Create docker/ Directory

```bash
# Create docker directory
mkdir -p docker

# Verify it was created
ls -la docker
# Expected: (empty directory)
```

**Result:**
```
docker/
└── (empty)
```

---

### STEP 3: Move docker-compose.test.yml

```bash
# Move file from root to docker/
git mv docker-compose.test.yml docker/compose.test.yml

# Verify move
git status
# Expected: renamed: docker-compose.test.yml -> docker/compose.test.yml
```

**Result:**
```
docker/
└── compose.test.yml  (moved from root)
```

---

### STEP 4: Create .dockerignore

```bash
# Create .dockerignore in docker/ directory
cat > docker/.dockerignore << 'EOF'
# Build results
bin/
obj/
dist/

# IDE
.vs/
.vscode/
.idea/

# Git
.git
.gitignore

# Test files
**/*Tests
**/*Test

# Documentation
docs/
README.md
CLAUDE.md

# CI/CD
.github/
azure-pipelines-*.yml

# Environment files
.env*
appsettings.local.json

# OS files
.DS_Store
Thumbs.db

# Node modules
node_modules/
EOF

# Verify file created
ls -la docker/.dockerignore
```

**Result:**
```
docker/
├── compose.test.yml
└── .dockerignore
```

---

### STEP 5: Create docker/README.md

```bash
# Create Docker setup documentation
cat > docker/README.md << 'EOF'
# Docker Configuration

This directory contains Docker Compose files for SoloManager development and testing.

## Files

- **compose.test.yml** - SQL Server 2022 container for integration tests
- **.dockerignore** - Files to exclude from Docker builds

## Quick Start

### Start Integration Test Database

```bash
docker-compose -f docker/compose.test.yml up -d
```

### Verify Database is Ready

```bash
docker-compose -f docker/compose.test.yml ps
# Expected: sqlserver service in "Up" state
```

### Run Tests with Database

```bash
dotnet test --configuration Release --filter "Category=Integration"
```

### Stop Database

```bash
docker-compose -f docker/compose.test.yml down
```

## Configuration

### SQL Server Details
- **Container:** solomanager-test-db
- **Port:** 1433
- **SA Password:** Test@1234 (for testing only)
- **Database:** SoloManager_Dev (auto-created)

### Health Checks
- Interval: 10s
- Timeout: 5s
- Retries: 5
- Start Period: 40s

### Resource Limits
- CPU: 2 cores (max), 1 core (reserved)
- Memory: 2GB (max), 1GB (reserved)

## Development

### Accessing SQL Server Directly

```bash
# Using sqlcmd (Windows)
docker exec -it solomanager-test-db sqlcmd -S localhost -U sa -P Test@1234

# Using azure-cli (cross-platform)
docker exec -it solomanager-test-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P Test@1234
```

### Persisting Test Data

To persist database between container restarts, uncomment the volumes section in compose.test.yml:

```yaml
volumes:
  - sqlserver_test_data:/var/opt/mssql
```

## CI/CD Integration

GitHub Actions workflow (`test.yml`) uses this compose file for integration tests:

```yaml
docker-compose -f docker/compose.test.yml up -d
# Run tests with DB available
docker-compose -f docker/compose.test.yml down
```

Azure Pipelines can be updated to use the new path:

```yaml
# Update from: docker-compose.test.yml
# Update to: docker/compose.test.yml
docker-compose -f docker/compose.test.yml up -d
```

## Troubleshooting

### Container fails to start
```bash
# Check logs
docker-compose -f docker/compose.test.yml logs

# Verify port 1433 is available
lsof -i :1433  # macOS/Linux
netstat -ano | findstr :1433  # Windows
```

### Health check failing
```bash
# Increase start_period in compose.test.yml from 40s to 60s
# Some slower systems need more time for SQL Server to start
```

### Tests timeout
```bash
# Increase timeout in health check from 5s to 10s
# Or adjust test timeout in test runner
```

## Next Steps

- [ ] Add docker/compose.yml for main application services (optional)
- [ ] Add docker/compose.local.yml for local development (optional)
- [ ] Add Dockerfile.api and Dockerfile.web if using Docker builds (optional)
- [ ] Update CI/CD references in GitHub Actions workflows

---

**Last Updated:** November 18, 2025
**Status:** Testing Infrastructure Documentation
EOF

# Verify file created
cat docker/README.md | head -20
```

**Result:**
```
docker/
├── compose.test.yml
├── .dockerignore
└── README.md
```

---

### STEP 6: Update CI/CD References (GitHub Actions)

Find and update docker-compose references in GitHub Actions workflows:

```bash
# Check which workflows reference docker-compose
grep -r "docker-compose.test.yml" .github/workflows/

# Expected output:
# .github/workflows/test.yml: ... docker-compose.test.yml ...
```

```bash
# Update test.yml (if it references docker-compose.test.yml)
# Note: Use exact path format used in workflow
# Common formats:
#   - docker-compose.test.yml (old)
#   - docker/compose.test.yml (new)
#   - ./docker/compose.test.yml (alternative)

# Example sed command (for reference):
# sed -i 's|docker-compose.test.yml|docker/compose.test.yml|g' .github/workflows/test.yml

# MANUAL APPROACH (more reliable):
# 1. Open .github/workflows/test.yml in editor
# 2. Find: docker-compose.test.yml
# 3. Replace with: docker/compose.test.yml
# 4. Save file
```

---

### STEP 7: Test Docker Compose from New Location

```bash
# Test that docker-compose works from new location
cd "C:\Users\Stephen Baltazar\apps\Solomanager-dev-master"

# Start the test database container
docker-compose -f docker/compose.test.yml up -d

# Wait for health check
echo "Waiting for SQL Server to be healthy..."
sleep 60

# Verify container is running and healthy
docker-compose -f docker/compose.test.yml ps
# Expected: sqlserver is "Up" and "(healthy)"

# Test database connection
docker exec solomanager-test-db /opt/mssql-tools/bin/sqlcmd \
  -S localhost \
  -U sa \
  -P Test@1234 \
  -Q "SELECT @@VERSION;"

# Stop container
docker-compose -f docker/compose.test.yml down

# Verify container is stopped
docker-compose -f docker/compose.test.yml ps
# Expected: (empty or exited)
```

**Expected Output:**
```
Creating network "solomanager-dev-master_test" with driver "bridge"
Creating solomanager-test-db ... done

Container      Command           Status              Ports
solomanager... "/opt/mssql/bi... Up (healthy)       0.0.0.0:1433->1433/tcp

Microsoft SQL Server 2022 (RTM-CU1) ...
```

---

### STEP 8: Verify Git Changes

```bash
# Check what files have been added/modified
git status

# Expected output:
#   new file:   docker/.dockerignore
#   new file:   docker/README.md
#   renamed:    docker-compose.test.yml -> docker/compose.test.yml

# Show diff (optional)
git diff --cached
```

---

### STEP 9: Commit Changes

```bash
# Stage all changes
git add docker/
git add .github/

# Commit with descriptive message
git commit -m "refactor: organize CI/CD and Docker configuration files

- Move docker-compose.test.yml to docker/compose.test.yml
- Create docker/.dockerignore for container build configuration
- Add docker/README.md with Docker setup documentation
- Update GitHub Actions workflows to reference new docker path
- GitHub Actions remains primary CI/CD system
- Azure Pipelines files available in .archive/azure-pipelines-legacy/ (if archived)"

# Verify commit
git log --oneline -1
# Expected: refactor: organize CI/CD and Docker configuration files
```

---

### STEP 10: (Optional) Archive Azure Pipelines

Only do this if GitHub Actions has feature parity:

```bash
# Create archive directory
mkdir -p .archive/azure-pipelines-legacy

# Move Azure Pipelines files
git mv azure-pipelines-build.yml .archive/azure-pipelines-legacy/
git mv azure-pipelines-ci.yml .archive/azure-pipelines-legacy/
git mv azure-pipelines-deploy.yml .archive/azure-pipelines-legacy/

# Create migration notes
cat > .archive/azure-pipelines-legacy/MIGRATION_NOTES.md << 'EOF'
# Azure Pipelines - Legacy Configuration

These files are archived as the SoloManager project has consolidated on GitHub Actions.

## Timeline
- **December 1, 2025:** Azure Pipelines archived
- **December 31, 2025:** Remove from repository (if no issues)
- **January 31, 2026:** Declare fully migrated

## What These Did
- **azure-pipelines-build.yml:** Simple build pipeline (superseded by ci-complete.yml)
- **azure-pipelines-ci.yml:** Comprehensive CI with tests (superseded by test.yml)
- **azure-pipelines-deploy.yml:** IIS deployment to Windows servers

## Migration Path
All functionality has been migrated to GitHub Actions:
- Build: `.github/workflows/ci-complete.yml`
- Tests: `.github/workflows/test.yml`
- Deploy: `.github/workflows/deploy-production.yml`

## If You Need to Restore
```bash
git log --all -- azure-pipelines-*.yml
git show COMMIT:azure-pipelines-*.yml > azure-pipelines-*.yml
```

## Questions?
See docs/deployment/CI_CD_FILE_PLACEMENT_AUDIT.md for full analysis.
EOF

# Commit archive
git add .archive/
git commit -m "docs: archive legacy Azure Pipelines configuration

- Move azure-pipelines-*.yml to .archive/azure-pipelines-legacy/
- GitHub Actions now primary CI/CD system
- Azure Pipelines retained for reference and rollback
- Full migration notes in .archive/azure-pipelines-legacy/MIGRATION_NOTES.md"
```

---

### STEP 11: Verify No Broken References

```bash
# Search for any remaining references to old docker-compose location
grep -r "docker-compose.test.yml" . \
  --exclude-dir=.git \
  --exclude-dir=node_modules \
  --exclude="*.exe" \
  --exclude-dir=.vs

# Expected: No results (or only in .archive/ or documentation)

# Search for references to Azure Pipelines (if archived)
grep -r "azure-pipelines" . \
  --exclude-dir=.git \
  --exclude-dir=.archive

# Expected: No results in active code
```

---

### STEP 12: Update CLAUDE.md (Optional but Recommended)

```bash
# Add CI/CD strategy section to CLAUDE.md
# Location: After the MCP TOOLS section
# Content: See template below
```

**Template to Add to CLAUDE.md:**

```markdown
## CI/CD System Strategy

**Primary System:** GitHub Actions (`.github/workflows/`)
- All new CI/CD work uses GitHub Actions
- Triggers: Push to any branch, Pull Requests
- Workflows:
  - `ci-complete.yml` - Build and quality checks
  - `test.yml` - Comprehensive test suite
  - `deploy-production.yml` - Production deployment

**Legacy System:** Azure Pipelines (Archived)
- Being phased out
- Reference files in `.archive/azure-pipelines-legacy/`
- Sunset timeline: January 31, 2026
- Keep only if IIS-specific functionality needed

**Docker Infrastructure:** `docker/` Directory
- `compose.test.yml` - SQL Server 2022 for integration tests
- `.dockerignore` - Container build exclusions
- All Docker-related files in one location

**Action Required:** Do not use Azure Pipelines for new features.
All new CI/CD changes go in `.github/workflows/`.
```

---

## Verification Checklist

After completing all steps, verify:

- [ ] `docker/` directory created
- [ ] `docker-compose.test.yml` moved to `docker/compose.test.yml`
- [ ] `docker/.dockerignore` created with proper rules
- [ ] `docker/README.md` created with documentation
- [ ] Docker Compose test succeeds: `docker-compose -f docker/compose.test.yml up -d`
- [ ] GitHub Actions workflows updated with new path
- [ ] No references to old `docker-compose.test.yml` location (except .archive)
- [ ] Git commits created with descriptive messages
- [ ] CLAUDE.md updated with CI/CD strategy (optional)
- [ ] Team members notified of changes
- [ ] Documentation in `docs/deployment/` created

---

## Rollback Plan

If something goes wrong, rollback is simple:

```bash
# Option 1: Revert specific commits
git log --oneline | grep "organize CI/CD"
git revert COMMIT_HASH

# Option 2: Reset to backup branch
git checkout backup/pre-docker-migration
git checkout -b main
git reset --hard backup/pre-docker-migration

# Option 3: Restore from git
git show HEAD~1:docker-compose.test.yml > docker-compose.test.yml
git rm -r docker/
git commit -m "rollback: restore docker-compose.test.yml to root"
```

---

## Troubleshooting

### Issue: docker-compose not found

```bash
# Solution: Use full path
docker-compose -f ./docker/compose.test.yml up -d

# Or: Navigate to project root first
cd /path/to/solomanager
docker-compose -f docker/compose.test.yml up -d
```

### Issue: Port 1433 already in use

```bash
# Find process using port 1433
lsof -i :1433        # macOS/Linux
netstat -ano | findstr 1433  # Windows

# Kill existing container
docker-compose -f docker/compose.test.yml down
docker system prune  # Clean up
```

### Issue: Health check failing

```bash
# Check logs
docker logs solomanager-test-db

# Try increasing start_period in docker/compose.test.yml
# Change: start_period: 40s
# To:     start_period: 60s
```

### Issue: Git merge conflicts

```bash
# If others have pushed changes meanwhile
git pull origin main
# Resolve conflicts in affected files
git add .
git commit -m "merge: resolve conflicts with main branch"
```

---

## Post-Implementation Tasks

After migration, schedule these follow-up tasks:

- [ ] **Week 1:** Monitor GitHub Actions builds - ensure all pass
- [ ] **Week 1:** Test integration tests with docker-compose from new location
- [ ] **Week 2:** Gather team feedback on new file organization
- [ ] **Week 2:** Update developer onboarding documentation
- [ ] **Week 4:** Decide on Azure Pipelines archival timeline
- [ ] **Week 4:** (Optional) Consolidate GitHub Actions workflows

---

## Success Criteria

Implementation is successful when:

1. ✅ All files moved to correct locations
2. ✅ Docker Compose works from new location
3. ✅ GitHub Actions workflows execute correctly
4. ✅ No broken references in codebase
5. ✅ Tests pass (unit + integration)
6. ✅ Team informed and onboarded
7. ✅ Documentation updated

---

## Timeline & Estimates

| Task | Time | Cumulative |
|------|------|-----------|
| Create docker/ directory | 2 min | 2 min |
| Move docker-compose.test.yml | 2 min | 4 min |
| Create .dockerignore | 3 min | 7 min |
| Create docker/README.md | 5 min | 12 min |
| Update GitHub Actions workflows | 5 min | 17 min |
| Test Docker Compose | 15 min | 32 min |
| Verify git changes | 3 min | 35 min |
| Commit changes | 3 min | 38 min |
| Archive Azure Pipelines (optional) | 5 min | 43 min |
| Update CLAUDE.md (optional) | 5 min | 48 min |

**Total: 30-45 minutes** (depending on optional steps)

---

## Related Documents

- **Audit Report:** `docs/deployment/CI_CD_FILE_PLACEMENT_AUDIT.md`
- **Quick Reference:** `docs/deployment/CI_CD_PLACEMENT_QUICK_REFERENCE.md`
- **Summary:** `docs/deployment/CI_CD_FILE_PLACEMENT_SUMMARY.md`
- **This Guide:** `docs/deployment/IMPLEMENTATION_GUIDE.md`

---

**Created:** November 18, 2025
**Status:** Ready for Implementation
**Approved By:** [Team Lead]
