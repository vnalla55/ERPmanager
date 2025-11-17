# Security Audits

**Category:** Security & Risk Assessment
**Purpose:** Security vulnerability assessments, risk analysis, and compliance documentation

---

## Overview

This folder contains security audit documentation, including vulnerability assessments, risk reports, and compliance verification.

## Documents in This Folder

- **RISK_ASSESSMENT_EXECUTIVE_SUMMARY.md** - High-level executive summary of security risk assessments
- **README_RISK_ASSESSMENT.md** - Detailed risk assessment documentation and findings

---

## Security Audit Focus Areas

### Vulnerability Assessment

- OWASP Top 10 compliance
- SQL injection vulnerabilities
- Cross-site scripting (XSS) risks
- Authentication/authorization flaws
- Secret exposure risks

### Risk Analysis

- Business impact assessment
- Threat modeling
- Attack surface analysis
- Risk prioritization matrix

### Compliance & Standards

- Data protection compliance (GDPR, HIPAA, etc.)
- Industry security standards
- Security best practices
- Audit trail requirements

---

## Security Audit Workflow

1. **Scope Definition** - Define audit boundaries
2. **Vulnerability Scanning** - Automated and manual testing
3. **Risk Analysis** - Assess business impact
4. **Recommendations** - Prioritize remediation
5. **Remediation** - Implement fixes
6. **Verification** - Validate security improvements
7. **Compliance** - Document compliance status

---

## Archive Guidance

⚠️ **IMPORTANT:** Security audits should remain active until ALL critical and high-priority findings are resolved.

Archive security audits when:
- All vulnerabilities are remediated
- Compliance is achieved and verified
- Report is for historical reference only (12+ months)
- New audit supersedes previous assessment

Move to `.archive/audits/security/YYYY-MM-DD/`

---

## Quick Links

- **Parent:** [Audits Index](../README.md)
- **Related:** [Code Audits](../code/) | [API Audits](../api/)
- **See Also:** [Root CLAUDE.md](../../../CLAUDE.md) for security development guidelines

---

**Last Updated:** 2025-11-16
**Maintainer:** Security Team
