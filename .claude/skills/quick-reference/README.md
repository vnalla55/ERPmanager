# Skills Quick Reference Cards

**Last Updated:** 2025-11-18  
**Audience:** SoloManager developers needing fast access to technical guidance  
**Purpose:** Consolidated quick reference cards for common development tasks  
**Location:** `.claude/skills/quick-reference/`

---

## Overview

This directory contains 5 comprehensive quick reference cards designed for rapid lookups during active development. Each card focuses on a specific technical domain with decision trees, code examples, and best practices.

**Key Principle:** These are quick references, NOT tutorials. Use them when you:
- Need to remember the right pattern for a task
- Want to verify best practices before implementing
- Need to find a specific code example quickly
- Are making design decisions

For deep learning, see `.claude/skills/SKILL_WORKFLOWS.md` for complete end-to-end workflows.

---

## Quick Card Index

### 1. Async/Await Checklist
**File:** `async-await-checklist.md` (3,700+ words)  
**Use When:** Converting sync code to async, writing async methods, updating callers

**Quick Topics:**
- Method signature conversion (sync → async)
- EF Core async methods (.ToListAsync(), .FirstOrDefaultAsync())
- HttpClient async patterns
- File I/O async operations
- ConfigureAwait strategy
- Common mistakes and fixes
- Testing async code

**Key Takeaway:** Always await async operations; never use .Result or .Wait()

**Example Task:** Convert UserRepository from sync to async
1. Open this card to Step: "Repository Method Conversion"
2. Follow before/after pattern
3. Use "Common Mistakes" section to validate
4. Check "Testing Async Code" for test patterns

---

### 2. EF Core Performance Quick Reference
**File:** `ef-core-performance.md` (3,500+ words)  
**Use When:** Optimizing slow database queries, preventing N+1 queries, improving throughput

**Quick Topics:**
- Common performance antipatterns (ToList() then filter, select all columns)
- N+1 query prevention (Include, SelectMany, batch loading)
- Projection and column selection
- AsNoTracking usage
- Filtering at database level
- Efficient joins
- Pagination best practices
- Batch operations
- Query plan analysis
- Performance benchmarks

**Key Takeaway:** Filter and project at database level; only load what you need

**Example Task:** Optimize slow invoice list query (currently 3.2 seconds)
1. Open "Antipattern 1: ToList() Then Filter"
2. Check if query is doing ToList() too early
3. Look at "Projection & Column Selection" for examples
4. Use "Pagination Best Practices" if loading 1,000+ rows
5. Check "Performance Benchmarks" for expected improvement

---

### 3. SQL Server Indexing Decision Tree
**File:** `sql-indexing-decision-tree.md` (4,200+ words)  
**Use When:** Query is slow, need to add indexes, designing schema for performance

**Quick Topics:**
- Index selection decision tree (WHERE, ORDER BY, JOIN, GROUP BY)
- Index types (clustered, non-clustered, covering, filtered, unique, composite)
- Column selection strategy
- Composite index design patterns
- Index creation best practices
- Performance impact analysis
- Index fragmentation and maintenance
- Common indexing mistakes
- SoloManager index recommendations
- Index health monitoring

**Key Takeaway:** Use decision tree to identify right index; test before creating

**Example Task:** Query on Invoices WHERE CustomerId = 5 is slow (table scan)
1. Start at "STEP 2: WHERE Clause Indexing"
2. Single column → "Simple index" path
3. Follow "Index Creation Best Practices"
4. Use "Performance Impact Analysis" to verify improvement
5. Check "Maintenance Considerations" for ongoing care

---

### 4. Polly Resilience Policy Selector
**File:** `polly-policy-selector.md` (5,800+ words)  
**Use When:** Implementing resilient external API calls, handling failures gracefully, preventing cascade failures

**Quick Topics:**
- Policy decision tree (critical vs optional service)
- Timeout policy (values by service type)
- Retry policy (transient vs permanent failures, backoff strategies)
- Circuit breaker policy (state machine, configuration)
- Fallback policy (queue, cache, degrade, fail safely)
- Bulkhead policy (concurrent request limiting)
- Policy combinations (recommended wrapping order)
- SoloManager integration examples (QuickBooks, SendGrid)
- Testing resilience (timeout, retry, circuit breaker tests)
- Monitoring and observability (metrics, dashboards, alerts)

**Key Takeaway:** Use timeout + retry for all APIs; add circuit breaker for critical, frequent calls

**Example Task:** Add resilience to QuickBooks invoice sync
1. See "Critical Service Strategy" (critical path)
2. Start with "Basic Configuration" under Retry Policy
3. Add Circuit Breaker using "Circuit Breaker Configuration"
4. Implement fallback with "Option 1: Queue for Retry"
5. Copy pattern from "Example 1: QuickBooks Invoice Sync"
6. Set up monitoring with "Key Metrics to Track"

---

### 5. Decision Tree Guide (This File)
**File:** `README.md` (you are here)  
**Use When:** Need to find the right quick reference card or understand the structure

**Contents:**
- Quick card index and usage guide
- Navigation by use case
- Integration with skill workflows
- Comparison and relationship to other guides
- How to combine multiple cards for complex tasks

---

## Navigation by Use Case

### Use Case 1: "My Database Query is Slow"

1. **First:** Open `ef-core-performance.md`
   - Check "Common Performance Antipatterns" section
   - Identify if issue is ToList(), N+1, missing index, or projection

2. **If missing index:** Open `sql-indexing-decision-tree.md`
   - Use "Index Selection Decision Tree"
   - Create index following "Index Creation Best Practices"
   - Verify with "Performance Impact Analysis"

3. **If N+1 or projection:** Return to `ef-core-performance.md`
   - Use "N+1 Query Prevention" section
   - Implement Include() or projection patterns

### Use Case 2: "Converting Code to Async"

1. **First:** Open `async-await-checklist.md`
   - Check "Pre-Conversion Assessment" for candidates
   - Follow "Method Signature Conversion" for structure
   - Use "Database Call Conversion" for EF Core async

2. **If updating repositories:** Use "Repository Method Conversion" example
3. **If updating controllers:** Use "Controller Caller Updates" example
4. **For validation:** Check "Common Mistakes & Fixes" section
5. **For testing:** See "Testing Async Code" section

### Use Case 3: "API Call is Failing Too Often"

1. **First:** Open `polly-policy-selector.md`
   - Determine service criticality (critical vs optional)
   - Check "Policy Decision Tree"

2. **For design:** Use "Critical Service Strategy" or "Optional Service Strategy"
3. **For configuration:** Follow "Policy Combinations" section
4. **For SoloManager:** Copy pattern from "SoloManager Integration Examples"
5. **For testing:** Check "Testing Resilience" section
6. **For monitoring:** See "Monitoring & Observability" section

### Use Case 4: "Need to Optimize Invoice Listing Performance"

This is a complex task combining multiple cards:

1. **Card 1:** `ef-core-performance.md`
   - Section: "Common Performance Antipatterns" (check current query)
   - Section: "Projection & Column Selection" (select only needed columns)
   - Section: "Pagination Best Practices" (handle large result sets)

2. **Card 2:** `sql-indexing-decision-tree.md`
   - Section: "STEP 2: WHERE Clause Indexing" (optimize WHERE filters)
   - Section: "Index Creation Best Practices" (create missing indexes)

3. **Card 3:** `async-await-checklist.md`
   - Section: "Database Call Conversion" (use async methods)

**Expected Result:** Query time from 3.2s → 85ms (97% improvement)

### Use Case 5: "Designing New API Integration"

1. **Card:** `polly-policy-selector.md`
   - Section: "Policy Decision Tree" (determine resilience needs)
   - Section: "Recommended: Wrap Policies in Order" (design policy stack)
   - Section: "SoloManager Integration Examples" (find similar integration)

2. **For testing:** Check "Testing Resilience" section
3. **For production:** See "Monitoring & Observability" section

---

## How These Cards Relate to Skill Workflows

**Relationship Structure:**

```
SKILL_WORKFLOWS.md (Main Orchestration)
├─ Workflow 1: Async Migration
│  └─ Uses: async-await-checklist.md
│     └─ Detailed patterns, examples, validation
│
├─ Workflow 2: Performance Optimization
│  └─ Uses: ef-core-performance.md + sql-indexing-decision-tree.md
│     └─ Specific optimization patterns and index design
│
├─ Workflow 3: Resilient API Integration
│  └─ Uses: polly-policy-selector.md
│     └─ Policy selection and configuration details
│
└─ (Other workflows...)
   └─ May reference multiple quick reference cards

QUICK REFERENCE CARDS (Detailed Patterns)
├─ async-await-checklist.md
├─ ef-core-performance.md
├─ sql-indexing-decision-tree.md
├─ polly-policy-selector.md
└─ README.md (navigation)
```

**Usage Pattern:**

1. **Starting point:** See workflow overview in SKILL_WORKFLOWS.md
2. **Getting specific:** Jump to relevant quick reference card
3. **Implementation:** Follow concrete examples in card
4. **Validation:** Use decision trees and checklists
5. **Final review:** Return to workflow for completion criteria

---

## Comparison: When to Use Each Card

| Scenario | Card | Section |
|----------|------|---------|
| Convert method to async | async-await-checklist | Method Signature Conversion |
| Optimize query | ef-core-performance | Antipatterns → Projection |
| Add missing index | sql-indexing-decision-tree | Index Selection Decision Tree |
| Design API resilience | polly-policy-selector | Policy Decision Tree |
| Handle timeout | polly-policy-selector | Timeout Policy |
| Prevent N+1 queries | ef-core-performance | N+1 Query Prevention |
| Create covering index | sql-indexing-decision-tree | Covering Index section |
| Test async code | async-await-checklist | Testing Async Code |
| Test resilience | polly-policy-selector | Testing Resilience |
| Monitor performance | ef-core-performance | Query Plan Analysis |
| Monitor API | polly-policy-selector | Monitoring & Observability |

---

## Key Patterns Across Cards

### Pattern 1: Decision Trees

All cards use decision trees for problem analysis:

**async-await-checklist:**
```
Method to convert?
  ├─ Does it perform I/O?
  ├─ Is it called from Hangfire?
  └─ Is it called from constructor?
```

**ef-core-performance:**
```
Query slow (>1s)?
  ├─ Is it a WHERE clause?
  ├─ Is it an ORDER BY?
  ├─ Is it a JOIN?
  └─ Is it a GROUP BY?
```

**sql-indexing-decision-tree:**
```
Is this query slow?
  ├─ WHERE clause indexing
  ├─ Sorting index
  ├─ JOIN index
  └─ Aggregation index
```

**polly-policy-selector:**
```
Adding resilience?
  ├─ Is this critical path?
  ├─ Can service fail temporarily?
  └─ Is service called frequently?
```

### Pattern 2: Before/After Examples

Every card includes before/after code examples showing wrong vs correct patterns.

### Pattern 3: SoloManager Specific Content

All cards include SoloManager-specific examples and recommendations.

### Pattern 4: Quick Checklists

Each card includes validation checklists for pre-deployment verification.

---

## Integration with Development Workflow

### Typical Development Session

```
Step 1: Get Task Assignment
        "Optimize invoice listing page (currently slow)"

Step 2: Review Skills Workflow
        SKILL_WORKFLOWS.md → Workflow 2: Performance Optimization
        Shows overall strategy and steps

Step 3: Open Relevant Quick Reference Cards
        ef-core-performance.md (query patterns)
        sql-indexing-decision-tree.md (index design)

Step 4: Follow Decision Trees
        "Is query doing ToList() too early?" → YES
        "Select all columns?" → YES
        → Fix both issues

Step 5: Implement Changes
        Use code examples from quick reference cards
        Copy patterns and adapt to your code

Step 6: Verify with Checklists
        Use "Quick Reference Summary" in card
        Run before/after performance measurements

Step 7: Complete Workflow
        Return to SKILL_WORKFLOWS.md
        Verify all completion criteria met
```

---

## File Organization

```
.claude/skills/
├── SKILL_WORKFLOWS.md (Main guide, 10,500+ words)
│   └─ 6 complete workflows with decision points
│
├── quick-reference/
│   ├── README.md (This file, 2,000+ words)
│   │   └─ Navigation, usage guide, integration
│   │
│   ├── async-await-checklist.md (3,700+ words)
│   │   └─ Async/await patterns and examples
│   │
│   ├── ef-core-performance.md (3,500+ words)
│   │   └─ EF Core query optimization
│   │
│   ├── sql-indexing-decision-tree.md (4,200+ words)
│   │   └─ SQL Server indexing strategy
│   │
│   └── polly-policy-selector.md (5,800+ words)
│       └─ API resilience pattern selection
│
└── (Future additions)
    ├── hangfire-best-practices.md
    ├── security-validation-patterns.md
    ├── testing-patterns.md
    └── deployment-checklist.md
```

---

## Tips for Effective Usage

### Tip 1: Bookmark Frequently Used Sections

Add browser bookmarks to sections you use regularly:
- `ef-core-performance.md#n1-query-prevention`
- `sql-indexing-decision-tree.md#index-selection-decision-tree`
- `polly-policy-selector.md#recommended-wrap-policies-in-order`

### Tip 2: Use Ctrl+F (Find in Page)

Quick references are designed for searching:
- Looking for N+1? Search in ef-core-performance.md
- Need timeout example? Search in polly-policy-selector.md
- Forgot async pattern? Search in async-await-checklist.md

### Tip 3: Combine Cards for Complex Tasks

Don't limit yourself to one card:
- Slow query? Use ef-core performance + indexing decision tree
- New feature? Use async checklist + testing patterns
- API integration? Use polly selector + error handling patterns

### Tip 4: Keep Updated

Cards are versioned with "Last Updated" date:
- Check version if guidance differs from your experience
- Report feedback in project documentation
- Updates published with feature releases

### Tip 5: Reference in Code Comments

Link to cards in your code for context:

```csharp
// See .claude/skills/quick-reference/async-await-checklist.md
// Section: "Common Mistakes & Fixes" for why we use ConfigureAwait(false)
public async Task<User> GetUserByIdAsync(int id)
{
    return await _context.Users
        .FirstOrDefaultAsync(u => u.UserId == id)
        .ConfigureAwait(false);
}
```

---

## Common Questions

**Q: Which card should I use for slow API endpoint?**
A: Start with `ef-core-performance.md` if database query is slow, or `polly-policy-selector.md` if external API call is slow. Often both are involved.

**Q: Can I reference multiple cards for one task?**
A: Yes! Complex optimization might use async checklist + EF Core performance + indexing decision tree.

**Q: What if card doesn't have my specific scenario?**
A: Check SKILL_WORKFLOWS.md for complete workflow that might cover it. Cards focus on patterns; workflows show end-to-end solutions.

**Q: Are these cards production-ready code?**
A: Examples show patterns and best practices. Adapt to your specific requirements before production use.

**Q: How often are cards updated?**
A: Quarterly or as new patterns emerge. Check "Last Updated" date at top of each card.

---

## Related Documentation

**Within .claude/skills/:**
- `SKILL_WORKFLOWS.md` - Complete end-to-end workflows (higher level)

**Within project:**
- `CLAUDE.md` - Project-specific guidelines and specialist mapping
- `docs/` - Detailed technical documentation and guides
- `.claude/agents/` - Specialist agents for domain expertise

**Specialist Agents for Deep Help:**
- `dotnet-async-specialist` - Async/await deep expertise
- `efcore-migration-specialist` - EF Core optimization
- `sql-server-optimizer` - SQL Server indexing and performance
- `api-resilience-specialist` - Polly and API resilience

---

## Content Stats

| Card | Word Count | Topics | Examples | Decision Points |
|------|-----------|--------|----------|-----------------|
| async-await-checklist | 3,700 | 10 | 15+ | 3 |
| ef-core-performance | 3,500 | 10 | 12+ | 4 |
| sql-indexing-decision | 4,200 | 10 | 10+ | 5 |
| polly-policy-selector | 5,800 | 10 | 8+ | 4 |
| **Total** | **17,200+** | **40** | **45+** | **16** |

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025-11-18 | Initial release, 5 quick reference cards |

---

## Feedback & Improvements

Found an issue or have a suggestion? Document it in:
- `docs/feedback/` - Create issue documentation
- Project CLAUDE.md updates section
- Share with development team for next quarterly update

---

## Quick Access Shortcuts

**Need Async Help?**
→ `.claude/skills/quick-reference/async-await-checklist.md`

**Need Performance Help?**
→ `.claude/skills/quick-reference/ef-core-performance.md`

**Need Index Help?**
→ `.claude/skills/quick-reference/sql-indexing-decision-tree.md`

**Need API Resilience Help?**
→ `.claude/skills/quick-reference/polly-policy-selector.md`

**Need Workflow Overview?**
→ `.claude/skills/SKILL_WORKFLOWS.md`

---

**File Location:** `.claude/skills/quick-reference/README.md`  
**Version:** 1.0  
**Last Updated:** 2025-11-18  
**Character Count:** ~2,000 words
