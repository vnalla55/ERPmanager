# SPECIALIST 6: SECURITY TOOLING REVIEW

**Date:** 2025-11-18
**Reviewer:** Security Auditor (Specialist 6 of 8)
**Scope:** SoloManager DevSecOps tooling gaps and critical vulnerability coverage
**Status:** ⚠️ CRITICAL GAPS IDENTIFIED - 3 CVSS 9.0+ vulnerabilities, no automated security gates

---

## EXECUTIVE SUMMARY

**Critical Finding:** SoloManager has **NO project-specific security tooling** and relies entirely on global security-auditor agent with manual detection methods.

**3 CRITICAL vulnerabilities (CVSS 9.0+) discovered in Phase 1.2:**
- ❌ QuickBooks OAuth tokens in plaintext (CVSS 9.8)
- ❌ Bill.com credentials in plaintext (CVSS 9.8)
- ❌ User passwords fake encryption Base64 (CVSS 9.1)

**Root Cause:** No automated secret scanning, no SAST/DAST tools, no secrets management integration.

**Immediate Action Required:** Create 2 security specialists + integrate secret scanning in Phase 1.3 (30 min window).

---

## CURRENT SECURITY TOOLING

### Agents: ⚠️ NO PROJECT-SPECIFIC SECURITY AGENTS

**Project Agents (9 total):**
- construction-domain-expert ❌ (business logic, not security)
- efcore-migration-specialist ❌ (database, not security)
- dotnet-async-specialist ❌ (async patterns, not security)
- sql-server-optimizer ❌ (performance, not security)
- api-resilience-specialist ❌ (reliability, not security)
- telerik-ui-specialist ❌ (UI optimization, not security)
- aspnet-mvc-specialist ❌ (MVC patterns, not security)
- hangfire-specialist ❌ (background jobs, not security)
- dotnet-core-specialist ❌ (.NET 6 patterns, not security)

**Global Agents (fallback):**
- security-auditor ✅ (OWASP, vulnerability scanning - GENERIC)

**Gap Impact:**
- No .NET 6 security specialist for C# crypto implementation
- No secrets management specialist for Key Vault integration
- No construction-industry compliance specialist
- No financial-integration security specialist (QuickBooks/Bill.com)
- Generic security auditor lacks SoloManager context

---

### MCP Tools: ⚠️ NO DEDICATED SECURITY SCANNING TOOLS

**Available MCP Servers (11 total):**

| MCP Server | Security Use | Gap Analysis |
|------------|--------------|--------------|
| **mssql** | ✅ Query password storage, audit DB security settings | ⚠️ Manual queries required, no automated scanning |
| **filesystem** | ✅ Search for hardcoded credentials, check file permissions | ⚠️ Manual search patterns, no secret detection rules |
| **sequential-thinking** | ✅ Systematic vulnerability analysis, threat modeling | ✅ Good for root cause analysis |
| **constructflo-gemini** | ✅ Semantic search for security patterns (16 AI tools) | ⚠️ AI-based, not rule-based security scanning |
| **playwright** | ✅ Test XSS, CSRF, authentication flows (E2E testing) | ⚠️ Manual test scenarios, no DAST automation |
| **memory** | ✅ Store security findings, track vulnerabilities | ✅ Good for audit trail |

**CRITICAL GAPS:**
- ❌ **No SAST tool** (Semgrep, SonarQube, Checkmarx, CodeQL)
- ❌ **No DAST tool** (OWASP ZAP, Burp Suite integration)
- ❌ **No dependency scanner** (Snyk, WhiteSource, OWASP Dependency-Check)
- ❌ **No secret detection** (TruffleHog, GitGuardian, GitHub Advanced Security)
- ❌ **No Azure Key Vault MCP** (secrets management integration)
- ❌ **No security linter** (pre-commit security checks)

**Impact:** All 3 CRITICAL vulnerabilities were discovered MANUALLY during Phase 1.2 code review. No automated detection prevented them from being committed.

---

### Skills: ⚠️ LIMITED SECURITY KNOWLEDGE MODULES

**Available Security Skills:**

| Skill Plugin | Capabilities | Gap Analysis |
|--------------|--------------|--------------|
| **security-scanning** | `/security-sast` - SAST analysis ✅<br>`sast-configuration` - Configure SAST tools ✅ | ✅ Good foundation, needs activation |
| **backend-api-security** | API security patterns ✅ | ⚠️ Generic patterns, no .NET 6 specifics |
| **frontend-mobile-security** | Client-side security ✅ | ⚠️ Not directly applicable (MVC server-side) |

**CRITICAL GAPS:**
- ❌ **No .NET-specific security patterns skill** (C# crypto, ASP.NET Core auth)
- ❌ **No OWASP Top 10 compliance skill** (comprehensive checklist)
- ❌ **No secrets management skill** (Azure Key Vault, HashiCorp Vault)
- ❌ **No authentication/authorization best practices skill** (JWT security, RBAC)
- ❌ **No SQL injection prevention skill** (EF Core best practices)
- ❌ **No XSS protection skill** (Razor view security, CSP headers)
- ❌ **No CSRF protection skill** (anti-forgery tokens)
- ❌ **No security testing patterns skill** (security unit tests, fuzzing)

**Impact:** Developers lack guidance on .NET 6 secure coding patterns specific to SoloManager's architecture.

---

### Plugins: ⚠️ GENERIC SECURITY, NO DEVSECOPS AUTOMATION

**Available Security Plugins (from 64 total):**

| Plugin Category | Available | Gap Analysis |
|----------------|-----------|--------------|
| **Security** | backend-api-security ✅<br>frontend-mobile-security ✅<br>security-scanning ✅ | ⚠️ Generic, no .NET/.NET 6 focus |
| **Infrastructure** | cloud-infrastructure (AWS/Azure/GCP) ✅<br>kubernetes-architect ✅ | ⚠️ May include cloud security, needs verification |

**CRITICAL GAPS:**
- ❌ **No DevSecOps automation plugin** (security gates in CI/CD)
- ❌ **No security-gates plugin** (pre-commit security checks)
- ❌ **No compliance-frameworks plugin** (GDPR, HIPAA, SOC 2, ISO 27001)
- ❌ **No secrets-management plugin** (Vault/Key Vault integration)
- ❌ **No vulnerability-management plugin** (CVE tracking, patch management)
- ❌ **No threat-modeling plugin** (STRIDE, PASTA methodologies)
- ❌ **No penetration-testing plugin** (automated security testing)
- ❌ **No security-monitoring plugin** (SIEM/SOAR integration)

**Construction Industry Specific Gaps:**
- ❌ **No construction-compliance plugin** (industry regulations)
- ❌ **No financial-data-security plugin** (QuickBooks/Bill.com security)
- ❌ **No customer-data-protection plugin** (construction project data)

**Impact:** No automated DevSecOps workflow. Security is 100% manual review during code review phase.

---

## CRITICAL VULNERABILITIES vs. CURRENT TOOLING

### Vulnerability 1: QuickBooks OAuth Tokens Plaintext (CVSS 9.8)

**Current Detection:** ❌ NONE (discovered manually during Phase 1.2)

**Could Be Detected By:**
- Secret scanning tool (TruffleHog, GitGuardian, GitHub Advanced Security)
- SAST tool with secret detection rules
- Pre-commit hook scanning for API tokens

**Current Remediation Tools:** ❌ NONE
- No Azure Key Vault MCP integration
- No secrets-management specialist agent
- No credential rotation automation

**Impact:** Complete compromise of QuickBooks integration, financial data breach, invoice manipulation, customer data exposure.

---

### Vulnerability 2: Bill.com Credentials Plaintext (CVSS 9.8)

**Current Detection:** ❌ NONE (discovered manually during Phase 1.2)

**Could Be Detected By:**
- Same as Vulnerability 1 (secret scanning)

**Current Remediation Tools:** ❌ NONE
- Same gaps as Vulnerability 1

**Impact:** Complete compromise of Bill.com integration, payment fraud risk, unauthorized bill payments, financial loss.

---

### Vulnerability 3: User Passwords Base64 Fake Encryption (CVSS 9.1)

**Current Detection:** ✅ PARTIAL - `mssql` tool can query password storage

**Could Be Detected By:**
- SAST tool analyzing C# code for crypto usage
- Security linter checking for insecure crypto patterns
- .NET security specialist reviewing authentication code

**Current Remediation Tools:** ❌ NONE
- No .NET security specialist agent
- No crypto best practices skill
- No password hashing library recommendations

**Impact:** All user accounts compromised if database accessed (379 tables, sensitive construction/financial data).

---

## OTHER OWASP TOP 10 SECURITY CONCERNS

### 1. SQL Injection Prevention

**Current State:** ✅ GOOD - EF Core parameterization (automatic)

**Detection Capability:**
- ✅ `constructflo-gemini` can search for raw SQL queries
- ✅ `efcore-migration-specialist` can audit LINQ usage
- ❌ No SAST rule to ENFORCE EF Core usage (could regress)

**Verification:** ⚠️ Manual review required, no automated enforcement

---

### 2. XSS Protection

**Current State:** ✅ PARTIAL - Razor views auto-escape (default)

**Detection Capability:**
- ❌ No DAST tool to test XSS vulnerabilities
- ❌ No browser-based security testing automation
- ⚠️ Could manually test with `playwright` tool (not automated)

**Verification:** ❌ No automated XSS testing

---

### 3. Authentication/Authorization

**Current State:** ✅ GOOD - JWT Bearer tokens, role-based authorization

**Detection Capability:**
- ❌ No auth flow security audit
- ❌ No JWT security best practices checker (key management, token expiration, signing algorithms)
- ❌ No RBAC misconfiguration detection

**Verification:** ⚠️ Manual review required

---

### 4. Input Validation (100+ Controllers)

**Current State:** ⚠️ UNKNOWN - Needs comprehensive audit

**Detection Capability:**
- ❌ No input validation security scanner
- ❌ No OWASP Input Validation skill
- ⚠️ Could manually review with `filesystem` + `constructflo-gemini` (labor-intensive)

**Verification:** ❌ No automated input validation testing

---

### 5. CORS Configuration

**Current State:** ⚠️ UNKNOWN - Needs audit

**Detection Capability:**
- ❌ No web security configuration auditor
- ⚠️ Could manually check `Startup.cs` CORS policy

**Verification:** ❌ No automated CORS testing

---

### 6. HTTPS/TLS Enforcement

**Current State:** ✅ LIKELY GOOD - ASP.NET Core defaults to HTTPS

**Detection Capability:**
- ❌ No SSL/TLS configuration validator
- ❌ No certificate expiration monitoring

**Verification:** ⚠️ Manual review of `appsettings.json` and hosting configuration

---

## GAPS IDENTIFIED

### 1. Missing Agents (PROJECT-SPECIFIC)

**CRITICAL Priority:**
- ❌ `dotnet-security-specialist`
  - **Purpose:** .NET 6 security best practices, crypto implementation, secure coding patterns
  - **Example Tasks:**
    - Fix Base64 password encryption (upgrade to bcrypt/Argon2)
    - Validate JWT token configuration (key management, expiration)
    - Audit authentication/authorization patterns
    - Review C# crypto usage (AES, RSA, signing)
    - Enforce ASP.NET Core security headers (CSP, HSTS, X-Frame-Options)
  - **Tools Needed:** SAST integration, crypto library recommendations, .NET security analyzers

- ❌ `secrets-management-specialist`
  - **Purpose:** Azure Key Vault integration, secret rotation, credential lifecycle management
  - **Example Tasks:**
    - Migrate QuickBooks OAuth tokens to Key Vault
    - Migrate Bill.com credentials to Key Vault
    - Implement secret rotation for external APIs
    - Configure environment-specific Key Vault instances (Dev/Staging/Prod)
    - Audit secret access logs
  - **Tools Needed:** Azure Key Vault MCP tool (CREATE NEW), secret rotation automation

**HIGH Priority:**
- ❌ `owasp-compliance-specialist`
  - **Purpose:** OWASP Top 10 verification, secure coding standards enforcement
  - **Example Tasks:**
    - Audit input validation across 100+ controllers
    - Verify XSS protection in Razor views
    - Check CSRF token implementation
    - Validate authentication/authorization flows
    - Review error handling (no information leakage)
  - **Tools Needed:** OWASP ASVS checklist, security testing automation

- ❌ `construction-security-specialist`
  - **Purpose:** Construction industry compliance, financial data protection
  - **Example Tasks:**
    - Validate customer data protection (construction project data)
    - Audit financial integration security (QuickBooks, Bill.com)
    - Review employee data privacy (HR operations)
    - Check document security (PDF uploads, image storage)
    - Verify multi-tenant data isolation
  - **Tools Needed:** Industry compliance frameworks, data classification tools

---

### 2. Missing MCP Tools

**CRITICAL Priority:**
- ❌ **Azure Key Vault MCP Server**
  - **Capabilities:** Read/write secrets, manage access policies, rotate credentials
  - **Use Cases:** Replace plaintext credentials in appsettings, environment-specific secret management
  - **Integration:** Development, Staging, Production environments

- ❌ **Secret Scanning Tool**
  - **Options:** TruffleHog, GitGuardian CLI, GitHub Advanced Security
  - **Capabilities:** Scan code/commits for secrets, custom regex patterns, pre-commit hooks
  - **Use Cases:** Prevent QuickBooks/Bill.com credentials from being committed

**HIGH Priority:**
- ❌ **SAST Tool Integration**
  - **Options:** Semgrep, SonarQube, Roslyn Analyzers, Security Code Scan
  - **Capabilities:** .NET security rules, OWASP Top 10 detection, custom rules
  - **Use Cases:** Automated crypto validation, auth pattern enforcement, input validation checks

- ❌ **DAST Tool Integration**
  - **Options:** OWASP ZAP, Burp Suite, Playwright security scenarios
  - **Capabilities:** Dynamic security testing, XSS/CSRF detection, auth bypass testing
  - **Use Cases:** Automated security testing in CI/CD pipeline

- ❌ **Dependency Scanner**
  - **Options:** Snyk, WhiteSource, OWASP Dependency-Check, GitHub Dependabot
  - **Capabilities:** CVE detection in NuGet packages, license compliance
  - **Use Cases:** Detect vulnerable dependencies (Telerik, EF Core, Hangfire, etc.)

---

### 3. Missing Skills

**CRITICAL Priority:**
- ❌ `.NET 6 Secure Coding Patterns` skill
  - Crypto implementation (bcrypt, Argon2, AES)
  - JWT security best practices
  - ASP.NET Core authentication/authorization
  - Secure session management
  - Input validation and sanitization

- ❌ `Azure Key Vault Integration` skill
  - Secret retrieval patterns
  - Managed identity authentication
  - Secret rotation automation
  - Environment-specific configuration

**HIGH Priority:**
- ❌ `OWASP Top 10 Compliance` skill
  - A01:2021 Broken Access Control
  - A02:2021 Cryptographic Failures (CURRENT ISSUE)
  - A03:2021 Injection
  - A04:2021 Insecure Design
  - A05:2021 Security Misconfiguration
  - A07:2021 Identification/Authentication Failures
  - A08:2021 Software/Data Integrity Failures

- ❌ `Security Testing Patterns` skill
  - Security unit tests
  - Authentication/authorization testing
  - Penetration testing scenarios
  - Fuzzing techniques

---

### 4. Missing Plugins

**CRITICAL Priority:**
- ❌ **DevSecOps Automation** plugin
  - Security gates in CI/CD pipeline
  - Pre-commit security checks
  - Automated vulnerability scanning
  - Security test automation

- ❌ **Secrets Management** plugin
  - Azure Key Vault integration
  - HashiCorp Vault integration
  - Secret rotation workflows
  - Credential lifecycle management

**HIGH Priority:**
- ❌ **Compliance Frameworks** plugin
  - GDPR compliance (customer data)
  - SOC 2 Type II (security controls)
  - ISO 27001 (information security)
  - Construction industry regulations

- ❌ **Vulnerability Management** plugin
  - CVE tracking and prioritization
  - Patch management automation
  - Security advisory monitoring
  - Risk assessment and scoring

---

## RECOMMENDATIONS

### PHASE 1.3: CRITICAL SECURITY QUICK WINS (30 MINUTES)

**Objective:** Address 3 CRITICAL vulnerabilities (CVSS 9.0+) discovered in Phase 1.2

**Actions:**

1. **CREATE `dotnet-security-specialist` Agent** (10 min)
   - Purpose: .NET 6 security best practices, crypto implementation
   - Immediate Task: Fix Base64 password encryption → bcrypt/Argon2
   - Location: `.claude/agents/dotnet-security-specialist.md`
   - Tools: SAST integration, crypto library recommendations

2. **CREATE `secrets-management-specialist` Agent** (10 min)
   - Purpose: Azure Key Vault integration, secret rotation
   - Immediate Task: Migrate QuickBooks/Bill.com credentials to Key Vault
   - Location: `.claude/agents/secrets-management-specialist.md`
   - Tools: Azure Key Vault MCP tool (CREATE in Phase 1.4)

3. **ADD Secret Scanning Pre-Commit Hook** (10 min)
   - Tool: TruffleHog or GitGuardian CLI
   - Purpose: Prevent plaintext secrets from being committed
   - Integration: `.git/hooks/pre-commit` script
   - Coverage: API keys, OAuth tokens, database credentials

**Expected Outcome:**
- ✅ 2 new security specialists ready for Phase 1.3 implementation
- ✅ Pre-commit hook prevents future secret leaks
- ✅ Clear remediation path for 3 CRITICAL vulnerabilities

---

### PHASE 1.4: DEVSECOPS MATURITY (AUTOMATED SECURITY GATES)

**Objective:** Shift-left security with automated scanning and enforcement

**Priority 2 Actions:**

4. **INTEGRATE SAST Tool** (Semgrep or SonarQube)
   - Use existing `/security-scanning:security-sast` skill
   - Add to CI/CD pipeline (Azure DevOps or GitHub Actions)
   - Rules: OWASP Top 10, .NET security patterns, custom SoloManager rules
   - Gate: Block PRs with CRITICAL/HIGH severity findings

5. **CREATE `owasp-compliance-specialist` Agent**
   - Purpose: OWASP Top 10 verification, secure coding patterns
   - Coverage: Input validation, XSS, CSRF, authentication, authorization
   - Integration: Pre-commit code review workflow
   - Checklist: OWASP ASVS Level 2 compliance

6. **CREATE Azure Key Vault MCP Server**
   - Purpose: Read/write secrets programmatically
   - Integration: Replace plaintext credentials in appsettings
   - Lifecycle: Development, Staging, Production environments
   - Authentication: Managed Identity (Azure-hosted) or Service Principal (local dev)

**Expected Outcome:**
- ✅ SAST tool prevents security regressions
- ✅ OWASP compliance automated
- ✅ Secrets managed centrally in Key Vault

---

### PHASE 1.5+: ENHANCED SECURITY DX (COMPREHENSIVE COVERAGE)

**Objective:** Complete DevSecOps toolchain with DAST, dependency scanning, and monitoring

**Priority 3 Actions:**

7. **ADD DAST Capabilities Using Playwright**
   - Extend existing `playwright` MCP tool with security test scenarios
   - Tests: XSS, CSRF, authentication bypass, session management
   - Automate: E2E test suite with security assertions
   - Report: Security test results in CI/CD dashboard

8. **INTEGRATE Dependency Scanner** (Snyk or GitHub Dependabot)
   - Scan NuGet packages for CVEs
   - Alert: Vulnerable dependencies (Telerik, EF Core, Hangfire)
   - Automation: Weekly dependency updates PRs
   - Gate: Block deployment with CRITICAL vulnerabilities

9. **CREATE `construction-security-specialist` Agent**
   - Purpose: Construction industry compliance, financial data protection
   - Coverage: Customer data, financial integrations, employee privacy
   - Standards: Industry-specific regulations
   - Audits: Quarterly compliance reviews

10. **SETUP Security Monitoring** (Optional - Production)
    - SIEM integration (Azure Sentinel or Splunk)
    - Security event correlation
    - Anomaly detection
    - Incident response automation

**Expected Outcome:**
- ✅ Comprehensive security testing (SAST + DAST + Dependency Scanning)
- ✅ Industry-specific compliance coverage
- ✅ Security monitoring and incident response capability

---

## IMMEDIATE NEXT STEPS (PHASE 1.3)

**For Specialist 7 (Documentation Engineer) to document:**

1. **Create Agent Specifications:**
   - `dotnet-security-specialist.md` agent specification
   - `secrets-management-specialist.md` agent specification
   - Document tools, example tasks, integration points

2. **Create Pre-Commit Hook Guide:**
   - Install TruffleHog/GitGuardian CLI
   - Configure `.git/hooks/pre-commit` script
   - Test secret detection (QuickBooks token, Bill.com credentials)
   - Document developer workflow

3. **Document Security Tooling Gaps:**
   - Current vs. desired state
   - Prioritized roadmap (Phase 1.3 → 1.5+)
   - Integration points with existing tools
   - Success metrics (vulnerabilities detected, false positive rate)

**Success Criteria for Phase 1.3:**
- ✅ 2 security specialists created and tested
- ✅ Pre-commit hook blocks secret commits
- ✅ 3 CRITICAL vulnerabilities have clear remediation path
- ✅ Documentation updated with security best practices

---

## CONCLUSION

**Current State:** SoloManager has **CRITICAL security tooling gaps** with no automated security gates. 3 CVSS 9.0+ vulnerabilities were discovered manually.

**Root Cause:** No project-specific security agents, no SAST/DAST tools, no secrets management integration, no DevSecOps automation.

**Impact:** High risk of security regressions, manual security review burden, no shift-left security.

**Recommended Path:**
- **Phase 1.3 (30 min):** Create 2 security specialists + pre-commit secret scanning
- **Phase 1.4 (2-4 hours):** Integrate SAST, create OWASP compliance specialist, Azure Key Vault MCP
- **Phase 1.5+ (ongoing):** DAST, dependency scanning, security monitoring

**Priority:** **CRITICAL** - Address immediately in Phase 1.3 to prevent additional vulnerabilities from being introduced.

---

**Prepared by:** Security Auditor (Specialist 6)
**Review Status:** Complete
**Next Specialist:** Documentation Engineer (Specialist 7) - Document findings and create agent specs
