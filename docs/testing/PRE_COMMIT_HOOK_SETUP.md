# Pre-Commit Hook Setup Guide

**Last Updated:** 2025-11-18

Automated test quality gate enforcement for SoloManager development.

---

## Overview

The pre-commit hook automatically runs tests before allowing commits, ensuring that broken code never enters the repository. This enforces the Test-Driven Development (TDD) quality gate requirement.

**Benefits:**
- ✅ Prevents broken code from being committed
- ✅ Enforces test coverage requirements
- ✅ Reduces CI/CD pipeline failures
- ✅ Maintains codebase quality standards
- ✅ Provides immediate feedback to developers

---

## Pre-Commit Hook Script

### Complete Script Content

Save this script as `.git/hooks/pre-commit`:

```bash
#!/bin/bash

# SoloManager Pre-Commit Hook
# Purpose: Run tests before allowing commits to ensure code quality
# Last Updated: 2025-11-18

# Color codes for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
PROJECT_ROOT=$(git rev-parse --show-toplevel)
TEST_PROJECT="Rogue.API.Tests"
TEST_PATH="$PROJECT_ROOT/$TEST_PROJECT"

echo ""
echo -e "${BLUE}═══════════════════════════════════════════════════════${NC}"
echo -e "${BLUE}   SoloManager Pre-Commit Quality Gate${NC}"
echo -e "${BLUE}═══════════════════════════════════════════════════════${NC}"
echo ""

# Check if test project exists
if [ ! -d "$TEST_PATH" ]; then
    echo -e "${YELLOW}⚠️  Warning: Test project not found at $TEST_PATH${NC}"
    echo -e "${YELLOW}   Skipping test execution (no tests to run)${NC}"
    echo ""
    exit 0
fi

# Display what's being committed
echo -e "${BLUE}📋 Files staged for commit:${NC}"
git diff --cached --name-status | head -10
TOTAL_FILES=$(git diff --cached --name-status | wc -l)
if [ "$TOTAL_FILES" -gt 10 ]; then
    echo -e "${YELLOW}   ... and $((TOTAL_FILES - 10)) more files${NC}"
fi
echo ""

# Build the solution first (required for tests)
echo -e "${BLUE}🔨 Building solution...${NC}"
cd "$PROJECT_ROOT"
dotnet build --nologo --verbosity quiet > /dev/null 2>&1

if [ $? -ne 0 ]; then
    echo -e "${RED}❌ Build failed. Cannot run tests.${NC}"
    echo -e "${RED}   Fix build errors before committing.${NC}"
    echo ""
    echo -e "${YELLOW}💡 Tip: Run 'dotnet build' to see detailed error messages${NC}"
    echo ""
    exit 1
fi

echo -e "${GREEN}✅ Build successful${NC}"
echo ""

# Run tests
echo -e "${BLUE}🧪 Running tests...${NC}"
echo ""

cd "$TEST_PATH"
dotnet test --no-build --verbosity normal --nologo

TEST_EXIT_CODE=$?

echo ""

# Evaluate test results
if [ $TEST_EXIT_CODE -eq 0 ]; then
    echo -e "${GREEN}═══════════════════════════════════════════════════════${NC}"
    echo -e "${GREEN}   ✅ ALL TESTS PASSED - COMMIT ALLOWED${NC}"
    echo -e "${GREEN}═══════════════════════════════════════════════════════${NC}"
    echo ""
    exit 0
else
    echo -e "${RED}═══════════════════════════════════════════════════════${NC}"
    echo -e "${RED}   ❌ TESTS FAILED - COMMIT ABORTED${NC}"
    echo -e "${RED}═══════════════════════════════════════════════════════${NC}"
    echo ""
    echo -e "${YELLOW}📝 Next Steps:${NC}"
    echo -e "${YELLOW}   1. Fix failing tests${NC}"
    echo -e "${YELLOW}   2. Run 'dotnet test' to verify fixes${NC}"
    echo -e "${YELLOW}   3. Try committing again${NC}"
    echo ""
    echo -e "${YELLOW}🚨 Emergency Bypass:${NC}"
    echo -e "${YELLOW}   Use 'git commit --no-verify' to skip tests${NC}"
    echo -e "${YELLOW}   ⚠️  Only for hotfixes or emergency situations${NC}"
    echo ""
    exit 1
fi
```

---

## Installation Instructions

### Windows (Git Bash / PowerShell)

**Step 1: Create the hook file**

```powershell
# Navigate to your SoloManager project root
cd C:\Users\Stephen Baltazar\apps\Solomanager-dev-master

# Create hooks directory if it doesn't exist
mkdir .git\hooks -ErrorAction SilentlyContinue

# Copy the script content to the pre-commit file
# (Use the Write tool or copy manually)
```

**Step 2: Make the script executable (Git Bash)**

```bash
# Open Git Bash in project root
cd /c/Users/Stephen\ Baltazar/apps/Solomanager-dev-master

# Make hook executable
chmod +x .git/hooks/pre-commit

# Verify permissions
ls -la .git/hooks/pre-commit
```

**Step 3: Test the hook**

```bash
# Make a trivial change
echo "# Test change" >> README.md

# Stage the change
git add README.md

# Attempt to commit (should trigger hook)
git commit -m "test: verify pre-commit hook"

# Expected: Hook runs tests, then allows/blocks commit based on results
```

### Linux / macOS

**Step 1: Create and make executable**

```bash
# Navigate to project root
cd ~/apps/Solomanager-dev-master

# Create hook file
touch .git/hooks/pre-commit

# Copy script content to the file (use editor or paste)
nano .git/hooks/pre-commit

# Make executable
chmod +x .git/hooks/pre-commit
```

**Step 2: Test the hook**

```bash
# Make a trivial change
echo "# Test change" >> README.md

# Stage and commit
git add README.md
git commit -m "test: verify pre-commit hook"
```

---

## Usage Examples

### Example 1: Commit with Passing Tests

```bash
$ git add Rogue.API/Controllers/UserController.cs
$ git commit -m "feat: add user profile endpoint"

═══════════════════════════════════════════════════════
   SoloManager Pre-Commit Quality Gate
═══════════════════════════════════════════════════════

📋 Files staged for commit:
M	Rogue.API/Controllers/UserController.cs

🔨 Building solution...
✅ Build successful

🧪 Running tests...

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    42, Skipped:     0, Total:    42, Duration: 2.3s

═══════════════════════════════════════════════════════
   ✅ ALL TESTS PASSED - COMMIT ALLOWED
═══════════════════════════════════════════════════════

[feature/user-profile a1b2c3d] feat: add user profile endpoint
 1 file changed, 15 insertions(+), 2 deletions(-)
```

### Example 2: Commit with Failing Tests

```bash
$ git add Rogue.API/Repository/UserRepo.cs
$ git commit -m "refactor: update user repository query"

═══════════════════════════════════════════════════════
   SoloManager Pre-Commit Quality Gate
═══════════════════════════════════════════════════════

📋 Files staged for commit:
M	Rogue.API/Repository/UserRepo.cs

🔨 Building solution...
✅ Build successful

🧪 Running tests...

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Failed!  - Failed:     3, Passed:    39, Skipped:     0, Total:    42, Duration: 2.1s

Failed Tests:
  UserRepoTests.GetUserByEmail_ShouldReturnUser_WhenEmailExists
  UserRepoTests.GetUserById_ShouldReturnNull_WhenUserDoesNotExist
  UserRepoTests.UpdateUser_ShouldSaveChanges_WhenUserIsValid

═══════════════════════════════════════════════════════
   ❌ TESTS FAILED - COMMIT ABORTED
═══════════════════════════════════════════════════════

📝 Next Steps:
   1. Fix failing tests
   2. Run 'dotnet test' to verify fixes
   3. Try committing again

🚨 Emergency Bypass:
   Use 'git commit --no-verify' to skip tests
   ⚠️  Only for hotfixes or emergency situations
```

### Example 3: Emergency Bypass (Use Sparingly!)

```bash
# Production is down, hotfix needed IMMEDIATELY
$ git add Rogue.API/Controllers/HotfixController.cs
$ git commit --no-verify -m "hotfix: critical production bug - tests to follow"

[hotfix/critical-bug d4e5f6g] hotfix: critical production bug - tests to follow
 1 file changed, 8 insertions(+), 1 deletion(-)
```

**⚠️ Important:** Always create a follow-up commit with tests as soon as the emergency is resolved.

---

## Hook Best Practices

### When to Use `--no-verify`

**✅ Acceptable Use Cases:**
- Production hotfix (critical bug blocking users)
- Reverting a broken commit (git revert)
- Emergency rollback (infrastructure down)
- Non-code commits (documentation-only changes where tests are known to pass)

**❌ Unacceptable Use Cases:**
- "Tests take too long" (optimize tests instead)
- "I'll fix tests later" (breaks TDD discipline)
- "Just this once" (becomes habit)
- Regular feature development

**Rule of Thumb:** If you're using `--no-verify` more than once a month, something is wrong.

### Performance Optimization

**Current Approach (Full Test Suite):**
```bash
# Runs ALL tests on every commit
dotnet test --no-build --verbosity normal
```

**Optimized Approach (Future Enhancement):**
```bash
# Run only tests for changed files (requires test organization)
# Example: If UserController.cs changed, run UserControllerTests only
```

**Build Optimization:**
- Hook uses `--no-build` for tests (requires prior build)
- Build step uses `--verbosity quiet` to reduce noise
- Tests use `--verbosity normal` to show failures clearly

### Team Adoption Strategy

**Option 1: Manual Installation (Current)**
- Each developer installs hook manually
- ✅ Pros: Developer control, easy to customize
- ❌ Cons: Not enforced, developers might forget

**Option 2: Automated Installation (Recommended)**

Create `scripts/install-hooks.sh`:

```bash
#!/bin/bash
# Install git hooks for all team members

SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
PROJECT_ROOT="$(dirname "$SCRIPT_DIR")"

echo "Installing pre-commit hook..."
cp "$PROJECT_ROOT/hooks-templates/pre-commit" "$PROJECT_ROOT/.git/hooks/pre-commit"
chmod +x "$PROJECT_ROOT/.git/hooks/pre-commit"
echo "✅ Pre-commit hook installed successfully"
```

Then add to onboarding documentation:
```bash
# First-time setup
./scripts/install-hooks.sh
```

**Option 3: Core.hooksPath (Git 2.9+)**

```bash
# Set global hooks directory
git config core.hooksPath .githooks

# Store hooks in .githooks/ directory (checked into repo)
# All developers automatically use these hooks
```

---

## Troubleshooting

### Issue 1: Hook Not Running

**Symptoms:**
- Commits succeed without seeing test output
- No "SoloManager Pre-Commit Quality Gate" message

**Solutions:**

1. **Check hook exists:**
   ```bash
   ls -la .git/hooks/pre-commit
   ```
   Expected: File exists with executable permissions (`-rwxr-xr-x`)

2. **Verify executable permissions:**
   ```bash
   # Windows (Git Bash)
   chmod +x .git/hooks/pre-commit

   # Verify
   git config core.hooksPath  # Should be empty or .git/hooks
   ```

3. **Test hook manually:**
   ```bash
   .git/hooks/pre-commit
   # Should run tests and show output
   ```

4. **Check Git config:**
   ```bash
   git config core.hooksPath
   # If set, change to: git config --unset core.hooksPath
   ```

### Issue 2: Hook Fails with "Command Not Found"

**Symptoms:**
```
.git/hooks/pre-commit: line 15: dotnet: command not found
```

**Solutions:**

1. **Verify .NET SDK installed:**
   ```bash
   dotnet --version
   # Should show: 6.0.x or higher
   ```

2. **Add .NET to PATH in hook:**
   ```bash
   # Add at top of pre-commit script (after shebang)
   export PATH="$PATH:/usr/local/share/dotnet"
   # Or on Windows: export PATH="$PATH:/c/Program Files/dotnet"
   ```

3. **Use full path to dotnet:**
   ```bash
   # Find dotnet location
   which dotnet  # Unix/Mac
   where dotnet  # Windows

   # Update script to use full path
   /usr/local/bin/dotnet test --no-build ...
   ```

### Issue 3: Tests Pass Locally But Hook Fails

**Symptoms:**
- `dotnet test` passes when run manually
- Pre-commit hook reports test failures

**Solutions:**

1. **Build before testing:**
   ```bash
   # Hook already includes build step, but verify:
   dotnet build
   dotnet test --no-build
   ```

2. **Check working directory:**
   ```bash
   # Hook changes to project root automatically
   # Verify test path is correct:
   echo "TEST_PATH: $TEST_PATH"
   ls -la "$TEST_PATH"
   ```

3. **Review test output verbosity:**
   ```bash
   # Change --verbosity normal to detailed for debugging
   dotnet test --no-build --verbosity detailed
   ```

### Issue 4: Hook Runs But Tests Skipped

**Symptoms:**
```
⚠️  Warning: Test project not found at C:\...\Rogue.API.Tests
   Skipping test execution (no tests to run)
```

**Solutions:**

1. **Create test project:**
   ```bash
   # If tests don't exist yet, create them:
   dotnet new xunit -n Rogue.API.Tests
   dotnet sln add Rogue.API.Tests/Rogue.API.Tests.csproj
   ```

2. **Update TEST_PROJECT variable in hook:**
   ```bash
   # Edit .git/hooks/pre-commit
   TEST_PROJECT="Rogue.API.Tests"  # Change to your test project name
   ```

3. **Verify test project location:**
   ```bash
   ls -la Rogue.API.Tests/
   # Should contain .csproj file and test files
   ```

### Issue 5: Hook Runs Too Slowly

**Symptoms:**
- Hook takes >30 seconds to complete
- Tests run fine manually but hook is slow

**Solutions:**

1. **Optimize build step:**
   ```bash
   # Use incremental builds
   dotnet build --no-restore --verbosity quiet
   ```

2. **Run only unit tests (not integration):**
   ```bash
   # Filter to fast tests only
   dotnet test --filter "Category=Unit" --no-build
   ```

3. **Parallel test execution:**
   ```bash
   # Run tests in parallel (default in xUnit)
   dotnet test --no-build -- xUnit.ParallelizeAssembly=true
   ```

4. **Consider test organization:**
   - Keep integration tests separate from unit tests
   - Run only unit tests in pre-commit hook
   - Run full test suite in CI/CD pipeline

---

## Advanced Configuration

### Selective Test Execution

Run tests only for changed files (advanced):

```bash
#!/bin/bash
# Get changed files
CHANGED_FILES=$(git diff --cached --name-only --diff-filter=ACM | grep '\.cs$')

# Determine which test namespaces to run
if echo "$CHANGED_FILES" | grep -q "Controllers/"; then
    dotnet test --filter "FullyQualifiedName~Controllers" --no-build
elif echo "$CHANGED_FILES" | grep -q "Repository/"; then
    dotnet test --filter "FullyQualifiedName~Repository" --no-build
else
    # Run all tests if unsure
    dotnet test --no-build
fi
```

### Integration with CI/CD

Ensure local hook matches CI/CD test requirements:

```yaml
# .github/workflows/ci.yml
- name: Run Tests (matches pre-commit hook)
  run: |
    dotnet build --no-restore
    dotnet test --no-build --verbosity normal
```

### Custom Test Filters

Run specific test categories:

```bash
# Only critical tests (fast-running, high-value)
dotnet test --filter "Priority=Critical" --no-build

# Exclude slow integration tests
dotnet test --filter "Category!=Integration" --no-build

# Run tests for specific namespace
dotnet test --filter "FullyQualifiedName~Rogue.API.Tests.Controllers" --no-build
```

---

## Frequently Asked Questions

**Q: Can I disable the hook temporarily?**

A: Yes, rename the file:
```bash
mv .git/hooks/pre-commit .git/hooks/pre-commit.disabled
# Re-enable later:
mv .git/hooks/pre-commit.disabled .git/hooks/pre-commit
```

**Q: Does the hook run for amended commits?**

A: Yes, `git commit --amend` triggers the pre-commit hook unless you use `--no-verify`.

**Q: Can I customize the hook for my workflow?**

A: Absolutely! Edit `.git/hooks/pre-commit` to add/remove checks (linting, code formatting, etc.).

**Q: What about merge commits?**

A: Pre-commit hooks do NOT run for merge commits by default. Use `prepare-commit-msg` hook if needed.

**Q: How do I share hooks with the team?**

A: Store in `.githooks/` directory and set `git config core.hooksPath .githooks` (Git 2.9+).

---

## Summary Checklist

**Installation:**
- [ ] Copy script to `.git/hooks/pre-commit`
- [ ] Make executable with `chmod +x`
- [ ] Test with trivial commit
- [ ] Verify tests run and output displays correctly

**Verification:**
- [ ] Hook blocks commits when tests fail
- [ ] Hook allows commits when tests pass
- [ ] `--no-verify` bypass works for emergencies
- [ ] Build step completes successfully

**Team Adoption:**
- [ ] Document hook in team onboarding guide
- [ ] Add installation instructions to README.md
- [ ] Consider automated installation script
- [ ] Align with CI/CD test requirements

---

**Related Documentation:**
- [Testing Standards](./TESTING_STANDARDS.md)
- [TDD Workflow](./TDD_WORKFLOW.md)
- [CI/CD Integration](../cicd/CI_CD_PIPELINE.md)
- [Git Workflow](../../.claude/templates/git-workflow.md)

**Last Reviewed:** 2025-11-18
**Owner:** Development Team
**Status:** Active
