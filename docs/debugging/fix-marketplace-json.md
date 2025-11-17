# Marketplace.json Agent Path Fixes

**Date:** 2025-11-17
**Issue:** 24 broken agent path references in marketplace.json
**Root Cause:** Agent files renamed to avoid YAML frontmatter conflicts with global agents

---

## Agent Path Mapping

| Plugin | Generic Name | Actual Filename |
|--------|--------------|-----------------|
| code-documentation | code-reviewer.md | docs-code-reviewer.md |
| git-pr-workflows | code-reviewer.md | git-pr-code-reviewer.md |
| tdd-workflows | code-reviewer.md | tdd-code-reviewer.md |
| code-refactoring | code-reviewer.md | refactoring-code-reviewer.md |
| comprehensive-review | code-reviewer.md | comprehensive-code-reviewer.md |
| codebase-cleanup | code-reviewer.md | cleanup-code-reviewer.md |
| full-stack-orchestration | test-automator.md | fullstack-test-automator.md |
| unit-testing | test-automator.md | unit-test-automator.md |
| performance-testing-review | test-automator.md | perf-test-automator.md |
| codebase-cleanup | test-automator.md | cleanup-test-automator.md |
| full-stack-orchestration | security-auditor.md | fullstack-security-auditor.md |
| comprehensive-review | security-auditor.md | comprehensive-security-auditor.md |
| security-scanning | security-auditor.md | scanning-security-auditor.md |
| security-compliance | security-auditor.md | compliance-security-auditor.md |
| full-stack-orchestration | performance-engineer.md | fullstack-performance-engineer.md |
| observability-monitoring | performance-engineer.md | observability-performance-engineer.md |
| application-performance | performance-engineer.md | app-performance-engineer.md |
| performance-testing-review | performance-engineer.md | perf-test-performance-engineer.md |
| incident-response | devops-troubleshooter.md | incident-devops-troubleshooter.md |
| distributed-debugging | devops-troubleshooter.md | distributed-devops-troubleshooter.md |
| cicd-automation | devops-troubleshooter.md | cicd-devops-troubleshooter.md |
| error-debugging | error-detective.md | error-debug-detective.md |
| error-diagnostics | error-detective.md | error-diag-error-detective.md |
| distributed-debugging | error-detective.md | distributed-error-detective.md |

---

## Automated Fix Script

Due to the complexity of fixing 24 paths across multiple plugin entries without breaking JSON structure, I recommend **manual verification** of each change rather than automated replacement.

### Step-by-Step Manual Fix

**File:** `C:\Users\Stephen Baltazar\.claude\plugins\marketplaces\claude-code-workflows\.claude-plugin\marketplace.json`

#### 1. code-documentation (line 40)
```json
OLD: "./agents/code-reviewer.md"
NEW: "./agents/docs-code-reviewer.md"
```

#### 2. git-pr-workflows (line 98)
```json
OLD: "./agents/code-reviewer.md"
NEW: "./agents/git-pr-code-reviewer.md"
```

#### 3. tdd-workflows (line 253)
```json
OLD: "./agents/code-reviewer.md"
NEW: "./agents/tdd-code-reviewer.md"
```

#### 4. code-refactoring (line 310)
```json
OLD: "./agents/code-reviewer.md"
NEW: "./agents/refactoring-code-reviewer.md"
```

#### 5. comprehensive-review (lines 934, 936)
```json
OLD: "./agents/code-reviewer.md"
NEW: "./agents/comprehensive-code-reviewer.md"

OLD: "./agents/security-auditor.md"
NEW: "./agents/comprehensive-security-auditor.md"
```

#### 6. codebase-cleanup (lines 1030, 1031)
```json
OLD: "./agents/test-automator.md"
NEW: "./agents/cleanup-test-automator.md"

OLD: "./agents/code-reviewer.md"
NEW: "./agents/cleanup-code-reviewer.md"
```

#### 7. full-stack-orchestration (lines 190, 191, 192)
```json
OLD: "./agents/test-automator.md"
NEW: "./agents/fullstack-test-automator.md"

OLD: "./agents/security-auditor.md"
NEW: "./agents/fullstack-security-auditor.md"

OLD: "./agents/performance-engineer.md"
NEW: "./agents/fullstack-performance-engineer.md"
```

#### 8. unit-testing (line 221)
```json
OLD: "./agents/test-automator.md"
NEW: "./agents/unit-test-automator.md"
```

#### 9. security-scanning (line 1117)
```json
OLD: "./agents/security-auditor.md"
NEW: "./agents/scanning-security-auditor.md"
```

#### 10. security-compliance (line 1149)
```json
OLD: "./agents/security-auditor.md"
NEW: "./agents/compliance-security-auditor.md"
```

#### 11. observability-monitoring (line 674)
```json
OLD: "./agents/performance-engineer.md"
NEW: "./agents/observability-performance-engineer.md"
```

#### 12. application-performance (line 873)
```json
OLD: "./agents/performance-engineer.md"
NEW: "./agents/app-performance-engineer.md"
```

#### 13. performance-testing-review (lines 963, 964)
```json
OLD: "./agents/performance-engineer.md"
NEW: "./agents/perf-test-performance-engineer.md"

OLD: "./agents/test-automator.md"
NEW: "./agents/perf-test-automator.md"
```

#### 14. incident-response (line 583)
```json
OLD: "./agents/devops-troubleshooter.md"
NEW: "./agents/incident-devops-troubleshooter.md"
```

#### 15. distributed-debugging (lines 640, 641)
```json
OLD: "./agents/error-detective.md"
NEW: "./agents/distributed-error-detective.md"

OLD: "./agents/devops-troubleshooter.md"
NEW: "./agents/distributed-devops-troubleshooter.md"
```

#### 16. cicd-automation (line 837)
```json
OLD: "./agents/devops-troubleshooter.md"
NEW: "./agents/cicd-devops-troubleshooter.md"
```

#### 17. error-debugging (line 368)
```json
OLD: "./agents/error-detective.md"
NEW: "./agents/error-debug-detective.md"
```

#### 18. error-diagnostics (line 613)
```json
OLD: "./agents/error-detective.md"
NEW: "./agents/error-diag-error-detective.md"
```

---

## Verification After Fix

```bash
# Check that all referenced agent files exist
cd "C:\Users\Stephen Baltazar\.claude\plugins\marketplaces\claude-code-workflows\plugins"

# For each plugin, verify agent files exist
ls code-documentation/agents/docs-code-reviewer.md
ls git-pr-workflows/agents/git-pr-code-reviewer.md
ls tdd-workflows/agents/tdd-code-reviewer.md
# ... continue for all 24 paths
```

---

## Recommended Approach

**MANUAL FIX (Recommended):**
1. Open `marketplace.json` in VS Code
2. Use Find & Replace with MANUAL confirmation for each instance
3. Search for each plugin name to locate its section
4. Update agent paths based on mapping table above
5. Validate JSON after each change
6. Commit changes with detailed message

**AUTOMATED FIX (Risky):**
- Could break JSON structure if not careful
- May update wrong instances if multiple plugins use same generic name
- Requires extensive testing after execution

---

## Impact Assessment

**Before Fix:**
- 24 broken agent path references
- Plugins partially load but fail when invoking agents
- Silent failures ("agent not found" errors)

**After Fix:**
- All agent paths resolve correctly
- Plugins can invoke specialized agents
- Improved plugin reliability

---

## Testing Plan

After applying fixes:

1. Restart Claude Code
2. Test each affected plugin:
   - code-documentation: Invoke docs-code-reviewer
   - git-pr-workflows: Invoke git-pr-code-reviewer
   - tdd-workflows: Invoke tdd-code-reviewer
   - etc.
3. Verify no "agent not found" errors
4. Check Claude Code logs for warnings

---

**Status:** ⚠️ MANUAL FIX REQUIRED
**Priority:** MEDIUM (plugins partially work, but not optimal)
**Estimated Time:** 30-45 minutes for manual verification and fixing
**Risk:** LOW (JSON validation will catch syntax errors)

---

**Alternative Solution:**
Instead of fixing marketplace.json, you could:
1. Rename actual agent files back to generic names (code-reviewer.md, etc.)
2. Accept YAML frontmatter name conflicts with global agents
3. Claude Code would handle conflicts by using fully qualified names

**Trade-off:** Simpler file structure vs. potential naming confusion

---

**Decision:** Recommend keeping current renamed files (docs-code-reviewer.md, etc.) and fixing marketplace.json to match actual filenames. This maintains clear separation between global and plugin agents.
