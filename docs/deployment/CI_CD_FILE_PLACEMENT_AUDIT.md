# CI/CD File Placement Audit Report

**Date:** November 18, 2025
**Project:** SoloManager (.NET 6)
**Scope:** Root-level CI/CD and deployment configuration files

---

## Executive Summary

The SoloManager project has a **mixed CI/CD configuration** with files distributed across root and subdirectories. Azure Pipelines YAML files (`.yml`) are in root (legacy practice), while GitHub Actions workflows are properly in `.github/workflows/`. This creates maintenance complexity and inconsistency.

**Key Finding:** Azure Pipelines are being phased out in favor of GitHub Actions, but Azure files remain in root causing confusion.

**Recommendation:** Consolidate CI/CD strategy, archive Azure Pipelines, and fully adopt GitHub Actions with proper directory structure.

---

## File Placement Analysis

### ✅ CORRECT LOCATION (Stay in Root)

These files are correctly positioned and should NOT be moved:

| File | Location | Reason | Status |
|------|----------|--------|--------|
| **.editorconfig** | Root | Visual Studio/IDE code style configuration | ✅ Correct |
| **.gitignore** | Root | Git exclusion rules (VCS critical) | ✅ Correct |
| **nuget.config** | Root | NuGet package source configuration | ✅ Correct |

**Why These Stay in Root:**
- **Tooling discovery**: IDEs and build tools look for these at project root
- **VCS critical**: Git specifically searches for `.gitignore` in root only
- **Build-time discovery**: NuGet searches for `nuget.config` in solution/project root during restore operations
- **Editor configuration**: `.editorconfig` must be in root for IDE recognition

---

### 🔄 MIXED STRATEGY (Azure Pipelines in Root + GitHub Actions)

These files reveal a **dual CI/CD strategy** that should be consolidated:

#### Azure Pipelines (Root - Legacy)
```
Root/
├── azure-pipelines-build.yml     ⚠️ Legacy (79 lines)
├── azure-pipelines-ci.yml        ⚠️ Legacy (217 lines - most comprehensive)
└── azure-pipelines-deploy.yml    ⚠️ Legacy (239 lines)
```

**Status:** Currently in root (Azure DevOps standard practice)

**Assessment:**
- Used for build, test, and IIS-based deployment to Windows servers
- Self-hosted agent pool ("Solom" and "Solomanager Web Server")
- Telerik NuGet feed configuration
- SQL Server integration tests
- Health check smoke tests
- IIS deployment with backup/restore logic

#### GitHub Actions (Correct Location)
```
.github/workflows/
├── ci-complete.yml              ✅ Correct (206 lines)
├── test.yml                      ✅ Correct (336 lines - comprehensive)
├── deploy-production.yml         ✅ Correct (121 lines)
└── dotnet6-windows-ci.yml        ✅ Correct (52 lines)
```

**Status:** Properly organized in `.github/workflows/`

**Assessment:**
- Modern approach using GitHub's native CI/CD
- More comprehensive test suite in `test.yml`
- Production deployment workflow
- Better integration with GitHub ecosystem

---

### 🐳 Docker Configuration (Root)

| File | Location | Reason | Status |
|------|----------|--------|--------|
| **docker-compose.test.yml** | Root | Integration test database (SQL Server 2022) | ⚠️ Needs Review |

**Current Use:**
- SQL Server 2022 container for integration tests
- Health checks with proper timeouts
- Resource limits (2 CPU cores, 2GB RAM max)
- Network isolation for test environment

**Placement Options:**
1. **Stay in Root**: Simpler for developers (`docker-compose up`)
2. **Move to `docker/` or `deployment/`**: Better organization
3. **Move to `tests/`**: Groups with test infrastructure

**Recommendation:** Create `docker/` directory for Docker Compose files (see section below)

---

## Recommendations by Category

### CORRECT LOCATION (Stay in Root)

```
✅ STAY IN ROOT:
   ├── .editorconfig          (IDE configuration)
   ├── .gitignore             (VCS exclusion)
   └── nuget.config           (NuGet discovery)
```

**Why:** Tooling discovery requires these at project root

---

### MOVE TO .github/workflows/

```
❌ CURRENTLY ROOTING (Azure Pipelines - Legacy):
   ├── azure-pipelines-build.yml
   ├── azure-pipelines-ci.yml
   └── azure-pipelines-deploy.yml

✅ SHOULD MOVE OR ARCHIVE:
   Option 1: Move to .github/workflows/ with .archive/
   Option 2: Archive to .archive/azure-pipelines-legacy/ (if keeping for reference)
   Option 3: Consolidate into GitHub Actions workflows
```

**Why:**
- Azure Pipelines files don't follow GitHub convention
- Creates confusion with dual CI/CD system
- GitHub Actions workflows already in correct location
- Easier team onboarding with single CI/CD strategy

---

### CREATE NEW DIRECTORY: `docker/`

```
📁 RECOMMENDED STRUCTURE:
   docker/
   ├── compose.yml              (Main application services)
   ├── compose.test.yml         (Test database - move from root)
   ├── compose.local.yml        (Local development - create)
   ├── docker-compose.override.yml
   ├── Dockerfile.api           (API service)
   ├── Dockerfile.web           (Web application)
   └── README.md                (Docker setup guide)
```

**Benefits:**
- All Docker-related files in one location
- Easy discovery for containerization
- Scales as Docker usage increases
- Follows Docker Hub conventions

**Action:** Move `docker-compose.test.yml` → `docker/compose.test.yml`

---

### Optional: CREATE `deployment/` DIRECTORY

```
📁 OPTIONAL STRUCTURE (for future non-CI/CD deployments):
   deployment/
   ├── scripts/
   │   ├── setup-net6-environment.ps1
   │   ├── pre-deployment-checks.ps1
   │   └── post-deployment-validation.ps1
   ├── configs/
   │   ├── appsettings.Staging.json
   │   ├── appsettings.Production.json
   │   └── web.config
   ├── terraform/               (if using IaC)
   ├── helm/                    (if using Kubernetes)
   └── README.md                (Deployment guide)
```

**Status:** Not yet needed, but recommended for future growth

---

## Current State Assessment

### Strengths ✅
1. **Dual CI/CD**: Both Azure Pipelines and GitHub Actions available
2. **Test Infrastructure**: Docker Compose for SQL Server integration tests
3. **Configuration Management**: NuGet, EditorConfig, and .gitignore properly configured
4. **Self-hosted Agents**: Windows agent pool for IIS deployment
5. **Telerik Integration**: Proper NuGet feed configuration

### Issues ⚠️
1. **Legacy Azure Files in Root**: Should be archived or moved
2. **No Docker Directory**: `docker-compose.test.yml` clutters root
3. **Inconsistent Strategy**: Two CI/CD systems running in parallel
4. **Missing Documentation**: No clear guidance on which CI/CD to use
5. **Maintenance Confusion**: Developers unsure which pipeline to update

### Gaps 🔴
1. No dedicated `deployment/` directory for manual deployment scripts
2. No `.dockerignore` file for Docker builds
3. Limited Docker Compose orchestration (only test DB)
4. No compose file for local development

---

## Migration Plan

### Phase 1: Organize Current Files (Immediate)

**Action Items:**
1. Create `docker/` directory
2. Move `docker-compose.test.yml` → `docker/compose.test.yml`
3. Create `.dockerignore` file in `docker/` directory
4. Document in `CLAUDE.md` which CI/CD system is primary

**Time Estimate:** 15 minutes
**Risk:** Low (file organization only)

```bash
# Phase 1 Commands
mkdir -p docker
mv docker-compose.test.yml docker/compose.test.yml
git add docker/ .dockerignore docs/deployment/CI_CD_FILE_PLACEMENT_AUDIT.md
git commit -m "refactor: organize Docker and CI/CD configuration files"
```

### Phase 2: Archive Azure Pipelines (Planned)

**Conditions:**
- GitHub Actions proven stable in production (2+ weeks)
- All team members trained on GitHub Actions
- No ongoing Azure DevOps agent usage

**Action Items:**
1. Create `.archive/azure-pipelines-legacy/` directory
2. Move Azure Pipeline YAMLs to archive
3. Create `MIGRATION_NOTES.md` explaining sunset timeline
4. Update documentation

**Time Estimate:** 30 minutes
**Risk:** Low if Phase 1 complete and GitHub Actions stable

### Phase 3: Consolidate GitHub Actions (Future)

**When:** After Azure Pipelines archived for 4+ weeks

**Action Items:**
1. Merge CI/CD workflows into single comprehensive workflow
2. Eliminate redundant workflow definitions
3. Create workflow templates for consistency
4. Documentation update

**Time Estimate:** 1-2 hours
**Risk:** Medium (requires testing)

---

## File-by-File Review

### .editorconfig ✅ CORRECT

```
Location: Root
Lines: 6
Status: ✅ STAY IN ROOT

What it does:
- Configures C# code style rules
- Visual Studio reads from root
- Ensures consistent formatting across IDE

Assessment: Correct location, but incomplete (only has [*.cs] section)
Recommendation: Expand to include [*.json], [*.xml], [*.yml] sections
```

### .gitignore ✅ CORRECT

```
Location: Root
Lines: 35
Status: ✅ STAY IN ROOT

What it does:
- Excludes build artifacts (bin/, obj/)
- Excludes IDE files (.vs/, .vscode/, .idea/)
- Excludes environment files (.env.local)
- Excludes OS files (Thumbs.db, .DS_Store)
- Excludes NuGet packages and node_modules

Assessment: Good coverage, follows .NET standard
Recommendation: Add entries for:
  - **/appsettings.local.json
  - **/launchSettings.local.json
  - *.log files from tests
  - .coverage files
```

### nuget.config ✅ CORRECT

```
Location: Root
Lines: 6
Status: ✅ STAY IN ROOT

What it does:
- Defines NuGet package sources
- Currently only includes nuget.org
- Azure Pipelines add Telerik source at build time

Assessment: Minimal but functional
Recommendation: Consider adding:
  - NuGet.org as explicit default source
  - Symbol source for debugging
  - Local package cache configuration
```

### azure-pipelines-build.yml ⚠️ LEGACY

```
Location: Root
Lines: 90
Status: ⚠️ CONSIDER ARCHIVING

What it does:
- Simple build pipeline
- Restores, configures Telerik, builds solution
- No deployment, no testing

Assessment: Superseded by more comprehensive pipelines
Recommendation: Archive to .archive/azure-pipelines-legacy/
```

### azure-pipelines-ci.yml ⚠️ LEGACY (Most Comprehensive)

```
Location: Root
Lines: 217
Status: ⚠️ CONSIDER ARCHIVING

What it does:
- Multi-stage: Build → Test → QualityGate
- Runs unit tests with coverage
- Runs integration tests with database
- Health check smoke tests
- Code coverage reporting

Assessment: Most complete Azure pipeline, but same functionality in GitHub Actions
Recommendation: Archive after verifying GitHub Actions has feature parity
```

### azure-pipelines-deploy.yml ⚠️ LEGACY

```
Location: Root
Lines: 239
Status: ⚠️ LEGACY - IIS DEPLOYMENT

What it does:
- Manually triggered (no automatic triggers)
- Deploys to Windows IIS servers
- Creates timestamped backups
- Preserves configuration files during deployment
- Verifies IIS sites started

Assessment: Specific to Windows/IIS infrastructure
Recommendation: Keep if IIS deployment required, otherwise archive
               Consider moving to deployment/ if kept
```

### docker-compose.test.yml ⚠️ NEEDS ORGANIZATION

```
Location: Root
Lines: 116
Status: ⚠️ MOVE TO docker/compose.test.yml

What it does:
- SQL Server 2022 container for integration tests
- Health checks
- Resource limits (2 CPU, 2GB RAM)
- Network isolation
- Optional volume persistence

Assessment: Well-configured, but root placement clutters repository
Recommendation: Move to docker/compose.test.yml
               Consider creating docker/compose.local.yml for dev
```

---

## Azure Pipelines vs GitHub Actions Comparison

| Feature | Azure Pipelines | GitHub Actions |
|---------|-----------------|-----------------|
| **Location** | Root (azure-pipelines-*.yml) | `.github/workflows/` |
| **Trigger** | File: azure-pipelines.yml | Directory standard: workflows/ |
| **File Count** | 3 files (build, ci, deploy) | 4 files (complete) |
| **Test Coverage** | Yes (azure-pipelines-ci.yml) | Yes (test.yml) |
| **Health Checks** | Yes (smoke tests) | Yes |
| **Agent Pool** | Self-hosted ("Solom") | GitHub-hosted + self-hosted |
| **Complexity** | Build + CI + Deploy split | Consolidated workflows |
| **Maintenance** | Higher (three separate files) | Better organized |
| **Team Onboarding** | Requires Azure DevOps knowledge | Git-native, easier |

**Verdict:** GitHub Actions is recommended as primary strategy

---

## Recommended Directory Structure

```
SoloManager-dev/
├── .github/
│   └── workflows/                    ✅ GitHub Actions (correct location)
│       ├── ci-complete.yml           (Build + Test + Quality)
│       ├── test.yml                  (Comprehensive test suite)
│       ├── deploy-production.yml     (Production deployment)
│       └── dotnet6-windows-ci.yml    (Windows-specific)
│
├── .archive/
│   └── azure-pipelines-legacy/       (If archived)
│       ├── azure-pipelines-build.yml
│       ├── azure-pipelines-ci.yml
│       └── azure-pipelines-deploy.yml
│
├── docker/                           (NEW - Docker Compose files)
│   ├── compose.yml                   (Main application)
│   ├── compose.test.yml              (MOVE from root)
│   ├── compose.local.yml             (Optional - local dev)
│   ├── .dockerignore                 (NEW)
│   ├── Dockerfile.api                (Optional - if using)
│   ├── Dockerfile.web                (Optional - if using)
│   └── README.md                     (Docker setup)
│
├── scripts/                          (Existing - deployment scripts)
│   ├── initialize-test-db.ps1
│   ├── initialize-test-db.sh
│   ├── start-watch-tests.ps1
│   └── ...
│
├── docs/
│   ├── deployment/
│   │   ├── CI_CD_FILE_PLACEMENT_AUDIT.md    (This file)
│   │   ├── CI_CD_STRATEGY.md                (Recommended)
│   │   └── DOCKER_SETUP.md                  (Recommended)
│   └── ...
│
├── .editorconfig                     ✅ STAY IN ROOT
├── .gitignore                        ✅ STAY IN ROOT
├── nuget.config                      ✅ STAY IN ROOT
│
└── azure-pipelines-*.yml             ⚠️ ARCHIVE OR DELETE (legacy)
```

---

## Action Items

### Immediate (This Sprint)

- [ ] Review this audit report with team
- [ ] Create `docker/` directory
- [ ] Move `docker-compose.test.yml` to `docker/compose.test.yml`
- [ ] Create `.dockerignore` file
- [ ] Update CLAUDE.md with CI/CD strategy guidance
- [ ] Commit changes with message: "refactor: organize CI/CD and Docker configuration files"

### Short-term (Next Sprint)

- [ ] Create `docs/deployment/CI_CD_STRATEGY.md` explaining dual system
- [ ] Create `docs/deployment/DOCKER_SETUP.md` with Docker Compose guide
- [ ] Verify GitHub Actions has complete feature parity with Azure Pipelines
- [ ] Train team on GitHub Actions workflows
- [ ] Test docker-compose.test.yml from new location

### Medium-term (2-3 Sprints)

- [ ] Archive Azure Pipelines files to `.archive/` if no longer needed
- [ ] Create deployment/ directory for manual deployment scripts
- [ ] Consolidate GitHub Actions workflows (merge redundant files)
- [ ] Add docker-compose.local.yml for local development

### Long-term (Future)

- [ ] Consider Kubernetes deployment instead of IIS
- [ ] Implement Helm charts in deployment/ directory
- [ ] Full GitOps workflow with ArgoCD (optional)

---

## Related Documentation

- **Location:** `docs/deployment/` (this directory)
- **Files:**
  - `CI_CD_FILE_PLACEMENT_AUDIT.md` (this report)
  - `CI_CD_STRATEGY.md` (recommended - create)
  - `DOCKER_SETUP.md` (recommended - create)

---

## Sign-Off

**Audit Performed By:** Claude Code (Deployment Engineer)
**Date:** November 18, 2025
**Status:** Complete and Ready for Review

**Approval Required From:**
- [ ] DevOps Engineer or CI/CD Lead
- [ ] Team Lead
- [ ] Technical Architect

---

## Appendix: File Sizes and Complexity

| File | Lines | Size | Complexity | Purpose |
|------|-------|------|------------|---------|
| azure-pipelines-build.yml | 90 | 2.4 KB | Medium | Legacy build only |
| azure-pipelines-ci.yml | 217 | 7.3 KB | High | Legacy comprehensive |
| azure-pipelines-deploy.yml | 239 | 8.8 KB | High | Legacy IIS deploy |
| docker-compose.test.yml | 116 | 3.2 KB | Medium | Test database |
| .editorconfig | 6 | 389 B | Low | Code style |
| .gitignore | 35 | 350 B | Low | VCS exclusion |
| nuget.config | 6 | 186 B | Low | Package sources |
| **Total** | **709** | **22.5 KB** | - | - |

**GitHub Actions Files:**
| File | Lines | Size | Complexity |
|------|-------|------|------------|
| ci-complete.yml | 206 | 7.6 KB | High |
| test.yml | 336 | 13.9 KB | High |
| deploy-production.yml | 121 | 4.4 KB | Medium |
| dotnet6-windows-ci.yml | 52 | 2.1 KB | Low |
| **Total** | **715** | **28 KB** | - |

---

**End of Report**
