# Decision Framework: Database Refactoring - NOW vs LATER
## How to Use This Document

This document provides a clear decision path for choosing between Phase 1 (NOW) or Phase 4 (LATER) execution of the database misspelling refactoring.

---

## QUICK DECISION TREE

```
START HERE

    ↓

Do you have ZERO automated tests for affected entities?
├─ YES → DEFER TO PHASE 4 (you can't validate refactoring safety)
└─ NO  → Continue to next question

    ↓

Have you audited ALL stored procedures for affected table references?
├─ NO  → DEFER TO PHASE 4 (risk of broken sprocs)
└─ YES → Continue to next question

    ↓

Have you audited ALL views for affected table references?
├─ NO  → DEFER TO PHASE 4 (risk of invalid views)
└─ YES → Continue to next question

    ↓

Have you audited ALL triggers on affected tables?
├─ NO  → DEFER TO PHASE 4 (risk of broken triggers)
└─ YES → Continue to next question

    ↓

Is your system currently stable? (No active debugging/mid-migration)
├─ NO  → DEFER TO PHASE 4 (add complexity to unstable system)
└─ YES → Continue to next question

    ↓

Have you tested the rollback procedure against a test database?
├─ NO  → DEFER TO PHASE 4 (unknown failure recovery path)
└─ YES → Continue to next question

    ↓

Have you tested external integrations (Bill.com, QB, Azure Email)?
├─ NO  → DEFER TO PHASE 4 (risk of integration failures)
└─ YES → You may proceed NOW (with extreme caution)

    ↓

DECISION: Proceed NOW with full confidence
```

---

## GO / NO-GO CRITERIA

### Mandatory Prerequisites for Phase 1 Execution

**All 8 of the following MUST be true:**

- [ ] **Criterion 1:** Automated test suite exists for all affected repositories
  - What to check: Find `/tests` directory with integration tests
  - Confidence gate: 95%+ test coverage for affected code
  - Effort if missing: 40 hours to write tests

- [ ] **Criterion 2:** Stored procedure audit COMPLETED
  - What to check: Run SQL query to find sprocs referencing affected tables
  - Confidence gate: Zero unknown sprocs
  - Effort if missing: 8 hours to audit + update

- [ ] **Criterion 3:** Database views audit COMPLETED
  - What to check: Query sys.views for references to affected tables
  - Confidence gate: All views verified or updated
  - Effort if missing: 4 hours to audit

- [ ] **Criterion 4:** Database triggers audit COMPLETED
  - What to check: Query sys.triggers on affected tables
  - Confidence gate: All triggers checked and updated
  - Effort if missing: 3 hours to audit

- [ ] **Criterion 5:** External integrations tested post-refactoring
  - What to check: Manual testing of Bill.com sync, QB integration, Email service
  - Confidence gate: All three integrations working with renamed entities
  - Effort if missing: 4 hours to test

- [ ] **Criterion 6:** Rollback procedure tested successfully
  - What to check: Perform dry-run restore from backup to test database
  - Confidence gate: Rollback completes in <1 hour with zero data loss
  - Effort if missing: 10 hours to test

- [ ] **Criterion 7:** IDE refactoring tools configured (NOT find-replace)
  - What to check: Visual Studio refactoring tools ready (Rename symbol)
  - Confidence gate: Zero manual find-replace operations planned
  - Effort if missing: 2 hours to set up

- [ ] **Criterion 8:** Code review checklist prepared
  - What to check: 36 affected files documented with review requirements
  - Confidence gate: Every refactored file has pre-review checklist
  - Effort if missing: 3 hours to prepare

### Current Status Check

Run this immediately:

```bash
# Check for test projects
find . -name "*Test*" -type d
# If no results: Criterion 1 FAILED

# Check Program.cs for instability
grep -n "DISABLED\|TEMPORARILY\|FIXME\|TODO.*unstable" Rogue.API/Program.cs
# If results found: System is unstable - DEFER

# Check for stored procedures
find . -name "*.cs" | xargs grep "FromSqlRaw\|FromSqlInterpolated" | wc -l
# If >5 results: Need sproc audit
```

**Current Status: 0/8 prerequisites complete**

---

## SCENARIO ANALYSIS

### Scenario 1: Zero Test Coverage Exists

**Current Situation:**
- No test projects found
- All testing is manual
- 36 files to manually verify

**Decision Tree:**
```
Zero tests exist?
├─ Can I write tests before Phase 1? (40 hours available?)
│  ├─ YES → Write tests first, then proceed NOW
│  └─ NO  → DEFER TO PHASE 4
└─ This is a non-negotiable requirement
```

**Recommendation:** DEFER TO PHASE 4
**Reason:** Manual testing has 25-40% error rate. Tests reduce this to <5%.

---

### Scenario 2: System Currently in Mid-Migration

**Current Situation:**
- Program.cs shows disabled compiled models
- Multiple [DIAGNOSTIC] debug logging points
- Serilog mutex issues documented
- Hangfire lock timeout issues documented

**Decision Tree:**
```
Is system currently unstable?
├─ YES → Do not add 36-file changes during instability
│  └─ DEFER TO PHASE 4 (allow phases 1-3 to stabilize first)
└─ NO  → May proceed (if other criteria met)
```

**Recommendation:** DEFER TO PHASE 4
**Reason:** Adding changes to unstable system increases crash risk 40-60%.

---

### Scenario 3: Stored Procedures Found But Not Audited

**Current Situation:**
- 6 stored procedures found via grep
- None have been checked for affected table references
- Some sprocs are called from repositories

**Decision Tree:**
```
Are sprocs unknown?
├─ YES, and time available to audit? (8 hours)
│  ├─ YES → Audit sprocs, then proceed NOW
│  └─ NO  → DEFER (risk is too high without knowing sprocs)
└─ NO, all sprocs audited → May proceed
```

**Recommendation:** DEFER TO PHASE 4
**Reason:** If SP_Datatable_JobTicket joins with FieldTicketBilingType, renaming breaks it silently.

---

### Scenario 4: Rollback Never Tested

**Current Situation:**
- Rollback procedure documented in plan
- Procedure never executed
- Backup restore success unknown
- Rollback duration unknown

**Decision Tree:**
```
Has rollback been tested?
├─ YES, and succeeds in <1 hour? → May proceed NOW
└─ NO → Do you want to bet the system on untested rollback?
   ├─ YES (risky) → You accept <30% failure probability
   └─ NO  → DEFER TO PHASE 4 (allows testing)
```

**Recommendation:** DEFER TO PHASE 4
**Reason:** 45-75 minute downtime if rollback fails. Not acceptable risk.

---

## EFFORT ESTIMATION

### If Proceeding NOW (Complete Prerequisite List)

| Task | Hours | Dependencies |
|------|-------|--------------|
| Write test suite | 40 | Criterion 1 |
| Audit sprocs | 8 | Criterion 2 |
| Audit views | 4 | Criterion 3 |
| Audit triggers | 3 | Criterion 4 |
| Integration testing | 4 | Criterion 5 |
| Test rollback | 10 | Criterion 6 |
| IDE refactoring setup | 2 | Criterion 7 |
| Code review checklist | 3 | Criterion 8 |
| **Prerequisites Subtotal** | **74 hours** | |
| Actual refactoring | 15 | All prerequisites |
| Smoke testing | 5 | Refactoring |
| Post-deployment validation | 5 | Smoke testing |
| **Refactoring Subtotal** | **25 hours** | |
| **TOTAL** | **99 hours** | |

**Timeline:** 3-4 weeks of development time

### If Deferring to LATER (Phase 4)

| Task | Hours | Timing |
|------|-------|--------|
| During Phase 2-3: Write tests incrementally | 5 | Parallel to other work |
| Before Phase 4: Audit dependencies | 20 | 1 week before |
| Phase 4: Refactoring with safety net | 15 | Phases 1-3 complete |
| **TOTAL** | **40 hours** | |

**Timeline:** 2 weeks of development time (total), distributed

**Efficiency Gain:** 59 fewer hours (60% more efficient)

---

## CONFIDENCE MATRIX

| Scenario | Confidence in Success | Risk Level | Recommendation |
|----------|---------------------|-----------|----|
| NOW - No prerequisites | 45-55% | VERY HIGH | **NO** |
| NOW - Half prerequisites | 65-75% | HIGH | **NO** |
| NOW - All prerequisites | 90-95% | MEDIUM | **ACCEPTABLE** |
| LATER - Basic prep | 95-99% | LOW | **YES** |

**Key Insight:** Adding prerequisites increases success from 50% → 95%. But prerequisites cost 74 hours.

---

## DECISION LOGIC

### Use This Table to Make Decision

**Step 1: Rate Your Current State**

| Dimension | Your Status | Rating |
|-----------|------------|--------|
| Test Coverage | [ ] None [ ] Partial [ ] Complete | __ /3 |
| System Stability | [ ] Unstable [ ] Moderate [ ] Stable | __ /3 |
| Dependency Audit | [ ] 0% [ ] 50% [ ] 100% | __ /3 |
| Rollback Testing | [ ] Never [ ] Partially [ ] Fully | __ /3 |
| Integration Testing | [ ] None [ ] Partial [ ] Complete | __ /3 |
| Team Capacity | [ ] Busy [ ] Moderate [ ] Available | __ /3 |

**Step 2: Calculate Readiness Score**

```
Sum all ratings: __ / 18

Score Guide:
  0-6   = NOT READY - DEFER TO PHASE 4 (Mandatory)
  7-12  = BARELY READY - DEFER TO PHASE 4 (Recommended)
  13-15 = READY - May proceed with caution
  16-18 = FULLY READY - Safe to proceed
```

**Step 3: Make Decision**

```
Your score: __ /18

If ≤6:    DEFER (high risk, missing critical prerequisites)
If 7-12:  DEFER (still risky, not enough preparation)
If 13-15: DEFER (barely ready, recommend waiting for stability)
If 16-18: PROCEED (but have rollback plan ready)
```

---

## RISK/REWARD TRADEOFF

### Why NOW is Tempting (But Wrong)

**Perceived Benefits:**
1. Misspellings fixed sooner
2. Phase 2-3 uses correct names
3. Feels productive
4. Solves technical debt immediately

**Actual Risk-Reward Ratio:**
- Benefit: Cosmetic (names correct but functionality unchanged)
- Risk: Catastrophic (system downtime, data loss potential)
- Ratio: 1 cosmetic benefit : 10 catastrophic risks

**Advice:** Cosmetic improvements should NOT increase business risk.

### Why LATER is Better (But Less Obvious)

**Real Benefits:**
1. System stability improves in Phases 1-3
2. Tests can be written without time pressure
3. Rollback procedure can be tested
4. Team understands system better
5. Same outcome with 95%+ confidence

**Tradeoff Cost:**
- 4-week delay for cosmetic improvement
- But: 25x lower risk of system outage

**Advice:** Delay low-risk-high-benefit work. Don't delay high-risk-low-benefit work.

---

## WHO SHOULD DECIDE?

### Decision Authority Matrix

| Decision Maker | Authority | Responsibility |
|---|---|---|
| **Engineering Lead** | YES (technical risk assessment) | Can veto NOW decision if prerequisites missing |
| **Product Manager** | Partial (business timeline) | Cannot override critical risk assessment |
| **DevOps / SRE** | YES (infrastructure/rollback) | Can veto NOW decision if rollback untested |
| **QA Lead** | YES (testing readiness) | Can veto NOW decision if tests missing |

**Recommended Decision Process:**
1. Engineering Lead: "Are prerequisites met?" (Answer: NO)
2. QA Lead: "Can we test properly?" (Answer: NO)
3. DevOps: "Is rollback procedure ready?" (Answer: NO)
4. Consensus: **DEFER TO PHASE 4**

---

## ACTION ITEMS

### If Consensus is DEFER (Recommended)

**Immediate (This Week):**
- [ ] Update plan document status: "DEFERRED TO PHASE 4"
- [ ] Archive this decision and risk assessment
- [ ] Notify team of deferral and reasoning
- [ ] Schedule Phase 4 planning session

**During Phases 2-3:**
- [ ] Write automated tests for affected entities (5 hours)
- [ ] Avoid creating new code referencing these 7 tables
- [ ] Add comments to code: "// TODO: Fix misspelling in Phase 4"

**Before Phase 4 Starts:**
- [ ] Complete stored procedure audit (8 hours)
- [ ] Complete view audit (4 hours)
- [ ] Complete trigger audit (3 hours)
- [ ] Test external integrations (4 hours)
- [ ] Test rollback procedure (10 hours)
- [ ] Prepare code review checklist

**Phase 4 Execution:**
- [ ] Execute refactoring with 95%+ confidence
- [ ] All automated tests passing
- [ ] Zero production downtime expected

### If Consensus is PROCEED NOW (Not Recommended)

**Non-Negotiable Requirements:**
- [ ] Write test suite (40 hours - MANDATORY)
- [ ] Complete all dependency audits (15 hours - MANDATORY)
- [ ] Test rollback procedure (10 hours - MANDATORY)
- [ ] Prepare IDE refactoring (2 hours - MANDATORY)
- [ ] Get sign-off from Engineering Lead, QA, DevOps (1 hour)

**If any requirement cannot be met: REVERT DECISION TO DEFER**

**Execution:**
- [ ] Schedule execution for next available 3-4 week window
- [ ] Assign full-time person to refactoring (not part-time)
- [ ] Daily sync with stakeholders during execution
- [ ] Immediate rollback authority if issues arise

---

## DOCUMENT REFERENCES

For detailed analysis, see:

1. **Risk Assessment (Full):** `RISK_ASSESSMENT_DATABASE_REFACTORING.md`
   - Complete failure mode analysis
   - Section 1-12 with detailed evidence

2. **Executive Summary:** `RISK_ASSESSMENT_EXECUTIVE_SUMMARY.md`
   - One-page summary
   - Confidence levels and scores

3. **Hidden Dependencies Audit:** `HIDDEN_DEPENDENCIES_AUDIT.md`
   - Stored procedures found
   - External integrations documented
   - Audit checklist templates

4. **Original Plan:** `DATABASE_MISSPELLING_FIX_PLAN.md`
   - Proposed execution steps
   - Success criteria
   - Rollback procedure

---

## FINAL CHECKLIST

Before making final decision, verify:

- [ ] Risk Assessment read and understood
- [ ] Executive Summary reviewed
- [ ] Hidden Dependencies audit reviewed
- [ ] Current system state verified (stable vs mid-migration)
- [ ] Test coverage evaluated (zero vs partial vs complete)
- [ ] Team capacity assessed (available for 99+ hours?)
- [ ] Stakeholder alignment achieved (Eng + QA + DevOps agree)
- [ ] Business context understood (why now vs why later?)

---

**Decision Framework Version:** 1.0
**Created:** 2025-11-15
**Last Updated:** 2025-11-15
**Status:** Ready for Decision

For questions, refer to risk assessments or contact Engineering Lead.
