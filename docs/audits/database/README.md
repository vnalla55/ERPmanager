# Database Audits

**Category:** Database Quality Assurance
**Purpose:** Database schema, dependencies, and performance audit documentation

---

## Overview

This folder contains comprehensive database audit documentation organized by audit type.

## Audit Categories

### Schema Audits (`schema/`)

Database schema analysis, refactoring assessments, and migration planning:

- **RISK_ASSESSMENT_DATABASE_REFACTORING.md** - Risk analysis for database refactoring initiatives

### Dependency Audits (`dependencies/`)

Database dependency mapping and impact analysis:

- **HIDDEN_DEPENDENCIES_AUDIT.md** - Audit of hidden database dependencies and coupling
- **resource-gap-analysis.md** - Resource and dependency gap analysis

### Performance Audits (`performance/`)

Database performance baselines and optimization recommendations:

- (Performance audit documents)

---

## Database Audit Workflow

1. **Planning** - Define audit scope and objectives
2. **Discovery** - Execute queries to gather metrics
3. **Analysis** - Identify issues and risks
4. **Recommendations** - Propose solutions
5. **Implementation** - Execute approved changes
6. **Verification** - Validate improvements
7. **Archive** - Move completed audits to `.archive/audits/database/YYYY-MM-DD/`

---

## Quick Links

- **Parent:** [Audits Index](../README.md)
- **Subdirectories:** [Schema](schema/) | [Dependencies](dependencies/) | [Performance](performance/)
- **Related:** [Plans](../../plans/) | [Meta-Analysis](../../meta/)

---

**Last Updated:** 2025-11-16
**Maintainer:** Database Team
