# Automatic Verification/Review Workflow

**Last Updated:** 2025-11-17

This document defines the automatic verification workflow triggered by specific keywords during SoloManager development.

---

## Trigger Keywords

**AUTOMATIC EXECUTION when user says:**
- "verify"
- "review"
- "check plan"
- "validate plan"

---

## Verification Strategy Selection

### USE 8 SPECIALISTS IN PARALLEL for:
- Master plan reviews (comprehensive multi-perspective analysis)
- Architecture decisions (need multiple domain experts)
- Migration strategies (database + code + infrastructure experts)
- Complex implementations (need simultaneous review of different layers)
- **FASTER + MORE THOROUGH**

### USE SEQUENTIAL THINKING for:
- Single-domain deep analysis (e.g., "should we use SkiaSharp or ImageSharp?")
- Decision trees with dependencies
- Root cause analysis for specific bugs
- **SLOWER but DEEPER in one domain**

---

## Default Workflow (8 Specialists in Parallel)

### STEP 1: Deploy 8 specialists simultaneously

```
Specialist 1: error-debugging:debugger - Check for logical errors, missing steps
Specialist 2: comprehensive-review:code-reviewer - Review code quality standards
Specialist 3: database-design:sql-pro - Validate database operations
Specialist 4: database-migrations:database-admin - Check migration safety
Specialist 5: full-stack-orchestration:deployment-engineer - Verify deployment steps
Specialist 6: comprehensive-review:architect-review - Validate architecture patterns
Specialist 7: full-stack-orchestration:performance-engineer - Check performance impacts
Specialist 8: backend-development:backend-architect - Review API/integration design
```

### STEP 2: Collect all specialist reports

Gather comprehensive findings from all 8 specialists running in parallel.

### STEP 3: Synthesize findings

- **Consensus areas** (all specialists agree)
- **Conflicting recommendations** (highlight differences)
- **Critical issues** (any specialist flags as HIGH RISK)
- **Confidence scoring** (aggregate specialist confidence levels)

### STEP 4: Present verification report

```markdown
## Verification Report

**Specialists Consulted:** 8 in parallel
**Consensus Level:** X% agreement
**Critical Issues Found:** X
**Warnings:** X
**Recommendations:** X

### Specialist Breakdown:
1. Debugger: [PASS/FAIL] - Key findings...
2. Code Reviewer: [PASS/FAIL] - Key findings...
...

### Consensus Recommendations:
- [List areas where 6+ specialists agree]

### Conflicting Opinions:
- [List areas where specialists disagree]

### Action Items:
1. [Critical fixes needed before proceeding]
2. [Optional improvements]
```

### STEP 5: Wait for user approval

- If PASS with no critical issues → User can proceed
- If WARNINGS → Present options, wait for decision
- If CRITICAL ISSUES → MUST fix before proceeding

---

## Example Usage

```
User: "verify the master plan"

→ Claude automatically deploys 8 specialists in parallel
→ Collects all reports
→ Synthesizes findings
→ Presents verification report
→ Waits for user approval to proceed
```

**NO NEED TO EXPLAIN** - Just execute the workflow when triggered.

---

**Related Documentation:**
- [Execution Protocols](./execution-protocols.md)
- [Deletion Protocol](./deletion-protocol.md)
- [Error-Specialist Mapping](../specialists/error-specialist-mapping.md)
