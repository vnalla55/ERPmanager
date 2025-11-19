# CI/CD File Placement - Quick Reference

**TL;DR - Three Categories of Files**

---

## Category 1: ✅ CORRECT LOCATION (Stay in Root)

These files MUST stay in root for tooling discovery:

```
Root/
├── .editorconfig       ✅ IDE code style (Visual Studio reads from root)
├── .gitignore          ✅ Git exclusions (VCS critical)
└── nuget.config        ✅ NuGet feeds (build tool discovery)
```

**Why they're correct:**
- Tools look for these at project root by default
- Moving them breaks tooling discovery
- Standard practice across .NET ecosystem

---

## Category 2: ⚠️ NEEDS MIGRATION (Azure Pipelines - Legacy)

These files should be archived or moved:

```
Root/
├── azure-pipelines-build.yml    ⚠️ ARCHIVE THIS
├── azure-pipelines-ci.yml       ⚠️ ARCHIVE THIS
└── azure-pipelines-deploy.yml   ⚠️ ARCHIVE THIS

Migration Path:
├── Option 1: Move to .archive/azure-pipelines-legacy/ (keep for reference)
├── Option 2: Delete if GitHub Actions has feature parity
├── Option 3: Move to deployment/ if keeping IIS deployment
```

**Why they need migration:**
- Azure Pipelines files don't follow GitHub conventions
- Duplicate functionality already in GitHub Actions (`.github/workflows/`)
- Creates confusion with dual CI/CD system
- Clutters root directory

**Current GitHub Actions Alternatives:**
```
.github/workflows/
├── ci-complete.yml              ✅ Build + Test + Quality (replaces ci.yml)
├── test.yml                      ✅ Comprehensive tests (replaces build.yml)
├── deploy-production.yml         ✅ Production deploy
└── dotnet6-windows-ci.yml        ✅ Windows-specific
```

---

## Category 3: 🐳 NEEDS ORGANIZATION (Docker Files)

These files should be organized into a dedicated directory:

```
Current (Root):
└── docker-compose.test.yml      ⚠️ MOVE TO docker/

Recommended Structure:
docker/
├── compose.test.yml             (MOVE from root)
├── compose.yml                  (Main application - optional)
├── compose.local.yml            (Local dev - optional)
├── .dockerignore                (NEW - create)
├── Dockerfile.api               (If using Docker builds)
├── Dockerfile.web               (If using Docker builds)
└── README.md                    (Docker setup guide)
```

**Why organize:**
- Docker Compose is containerization infrastructure
- Keeps all Docker-related files together
- Easier discovery and maintenance
- Scales as Docker usage increases

---

## Quick Decision Matrix

| File | Current Location | Recommendation | Action |
|------|------------------|-----------------|--------|
| `.editorconfig` | Root | ✅ Stay in root | No change |
| `.gitignore` | Root | ✅ Stay in root | No change |
| `nuget.config` | Root | ✅ Stay in root | No change |
| `azure-pipelines-build.yml` | Root | ⚠️ Archive | Move to `.archive/` |
| `azure-pipelines-ci.yml` | Root | ⚠️ Archive | Move to `.archive/` |
| `azure-pipelines-deploy.yml` | Root | ⚠️ Archive/Keep | Move to `deployment/` or `.archive/` |
| `docker-compose.test.yml` | Root | 🐳 Organize | Move to `docker/` |

---

## Directory Structure After Migration

```
SoloManager-dev/
│
├── .github/
│   └── workflows/                    ✅ GitHub Actions (correct)
│       ├── ci-complete.yml
│       ├── test.yml
│       ├── deploy-production.yml
│       └── dotnet6-windows-ci.yml
│
├── docker/                           🆕 NEW (organize Docker files)
│   ├── compose.test.yml              (moved from root)
│   ├── .dockerignore                 (new)
│   └── README.md                     (new)
│
├── .archive/
│   └── azure-pipelines-legacy/       🆕 NEW (if archiving)
│       ├── azure-pipelines-build.yml
│       ├── azure-pipelines-ci.yml
│       └── azure-pipelines-deploy.yml
│
├── .editorconfig                     ✅ STAY
├── .gitignore                        ✅ STAY
└── nuget.config                      ✅ STAY
```

---

## Implementation Steps

### Step 1: Create docker/ directory
```bash
mkdir -p docker
```

### Step 2: Move docker-compose file
```bash
mv docker-compose.test.yml docker/compose.test.yml
```

### Step 3: Create .dockerignore
```bash
# Create empty placeholder or copy from .gitignore with Docker-specific rules
touch docker/.dockerignore
```

### Step 4: Verify GitHub Actions work
```bash
# Test that GitHub Actions workflows execute correctly
# - ci-complete.yml
# - test.yml
# - deploy-production.yml
```

### Step 5: Archive Azure Pipelines (optional - only if GitHub Actions proven)
```bash
mkdir -p .archive/azure-pipelines-legacy
mv azure-pipelines-*.yml .archive/azure-pipelines-legacy/
```

### Step 6: Commit changes
```bash
git add docker/ .archive/ docs/deployment/CI_CD_*.md
git commit -m "refactor: organize CI/CD and Docker configuration files"
```

---

## Why This Matters

### Current Problems ❌
1. **Root Clutter**: 3 Azure Pipeline files + 1 Docker Compose file in root
2. **Dual Systems**: Azure Pipelines + GitHub Actions running in parallel
3. **Confusion**: Team unsure which CI/CD system is primary
4. **Maintenance**: Changes needed in both systems
5. **Onboarding**: New developers confused by file placement

### After Migration ✅
1. **Clean Root**: Only essential tooling config files in root
2. **Single Strategy**: GitHub Actions as primary CI/CD
3. **Clear Organization**: Docker files in dedicated directory
4. **Easier Maintenance**: Single source of truth
5. **Better Onboarding**: Clear file organization

---

## Timeline

| Phase | Tasks | Timeline | Risk |
|-------|-------|----------|------|
| **Phase 1** | Create docker/ directory, move files | 15 min | Low |
| **Phase 2** | Archive Azure Pipelines | 30 min | Low |
| **Phase 3** | Update documentation | 20 min | Low |
| **Phase 4** | Consolidate GitHub workflows (optional) | 1-2 hours | Medium |

**Total Time: 1-2 hours** (most of which is optional Phase 4)

---

## Files Affected

### Summary
- **Files to Move:** 1 (docker-compose.test.yml)
- **Files to Create:** 2 (docker/.dockerignore, docs/deployment/*.md)
- **Files to Archive:** 3 (optional - azure-pipelines-*.yml)
- **Files to Leave Alone:** 3 (.editorconfig, .gitignore, nuget.config)
- **Total Files:** 9 configuration files currently

### By Impact
- **Critical Path:** Move docker-compose.test.yml (prevents test failures)
- **High Priority:** Update documentation (team clarity)
- **Medium Priority:** Archive Azure Pipelines (cleanup)
- **Optional:** Consolidate GitHub workflows (nice-to-have)

---

## Testing Checklist

After migration, verify:

- [ ] Docker container tests still work: `docker-compose -f docker/compose.test.yml up`
- [ ] GitHub Actions workflows trigger correctly on push/PR
- [ ] All build artifacts generated in correct locations
- [ ] Test results published to GitHub
- [ ] Code coverage reports generated
- [ ] Health check tests pass
- [ ] Documentation links updated (if any)

---

## Related Documentation

- **Full Audit:** `docs/deployment/CI_CD_FILE_PLACEMENT_AUDIT.md`
- **CI/CD Strategy:** `docs/deployment/CI_CD_STRATEGY.md` (create)
- **Docker Setup:** `docs/deployment/DOCKER_SETUP.md` (create)
- **Deployment Guide:** `docs/deployment/DEPLOYMENT_GUIDE.md` (existing)

---

## Questions?

**For each file, ask:**
1. Where does the tool look for this file?
2. Can it be moved without breaking the tool?
3. Is it part of VCS or build discovery?

**For CI/CD files:**
1. Which system is this for (Azure Pipelines vs GitHub Actions)?
2. Is this functionality already in GitHub Actions?
3. Do we still need Azure Pipelines?

---

**Last Updated:** November 18, 2025
**Status:** Recommended for Implementation
