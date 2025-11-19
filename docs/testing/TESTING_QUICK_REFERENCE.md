# ASYNC MIGRATION TESTING - QUICK REFERENCE

**Last Updated:** 2025-11-17
**Total Effort:** 80-120 hours (2-3 weeks)
**Coverage Target:** 85% overall, 100% critical paths

---

## QUICK START

### Run All Tests
```bash
dotnet test Rogue.sln
```

### Run By Category
```bash
# Fast (4 min)
dotnet test --filter "Category=Unit"

# Medium (18 min)
dotnet test --filter "Category=Integration"

# Slow (20 min)
dotnet test --filter "Category=E2E"
```

### With Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
reportgenerator -reports:TestResults/*/coverage.cobertura.xml -targetdir:coverage
```

---

## TEST PYRAMID

```
        E2E (15 tests)           15-20h    60%+ coverage
       /              \
   Integration (50)              30-40h    75%+ coverage
  /                  \
Unit (100 tests)                 30-40h    85%+ coverage
```

**Total Tests:** 170 tests across 3 layers

---

## PRIORITY MATRIX

### P1: CRITICAL (100% coverage MANDATORY)

| Area | Tests | Effort | Why Critical |
|------|-------|--------|--------------|
| **Authentication** | 15 | 8h | Deadlock risk, security |
| **Financial Ops** | 20 | 12h | Money accuracy, compliance |
| **Database** | 15 | 10h | Data integrity, transactions |
| **External APIs** | 12 | 10h | QuickBooks, Bill.com, SendGrid |

**Total P1:** 62 tests, 40h

### P2: HIGH RISK (85% coverage)

| Area | Tests | Effort |
|------|-------|--------|
| **CRUD Operations** | 25 | 15h |
| **Business Logic** | 20 | 12h |
| **Repository Layer** | 15 | 10h |

**Total P2:** 60 tests, 37h

### P3: MEDIUM RISK (60% coverage)

| Area | Tests | Effort |
|------|-------|--------|
| **Background Jobs** | 8 | 6h |
| **Error Handling** | 10 | 6h |
| **Performance** | 5 | 10h |

**Total P3:** 23 tests, 22h

---

## REGRESSION HOTSPOTS

**MUST TEST - High regression risk:**

1. **Login Deadlock** (CRITICAL)
   - Test: 50 concurrent logins < 5 seconds
   - Risk: `.Result` in LoginAsync causes thread pool starvation

2. **Invoice Calculation** (CRITICAL)
   - Test: 20 tax/discount scenarios, 100% accuracy
   - Risk: Async changes decimal rounding order

3. **PDF Generation** (HIGH)
   - Test: 10 concurrent PDFs, 0 corruption
   - Risk: `RenderHtmlAsPdfAsync().Result` memory issues

4. **Email Sending** (HIGH)
   - Test: 100 emails, <1% failures
   - Risk: SendGrid rate limiting under load

5. **Database Transactions** (HIGH)
   - Test: Nested transaction rollback
   - Risk: Async transaction timing issues

---

## TOOLS STACK (ALL FREE)

| Purpose | Tool | Version |
|---------|------|---------|
| **Unit Tests** | xUnit | 2.6+ |
| **Mocking** | Moq | 4.20+ |
| **Assertions** | FluentAssertions | 6.12+ |
| **Integration** | WebApplicationFactory | 6.0+ |
| **Database** | Testcontainers.MsSql | 3.6+ |
| **E2E** | Playwright | 1.40+ |
| **Load Test** | k6 | 0.47+ |
| **Benchmark** | BenchmarkDotNet | 0.13+ |
| **Fake Data** | Bogus | 35.0+ |

**Total Cost:** $0

---

## 3-WEEK TIMELINE

### Week 1: Critical Tests (40h)
- **Day 1-2:** Setup infrastructure (10h)
- **Day 3-4:** Authentication tests (16h)
- **Day 5:** Financial tests (14h)

### Week 2: Integration (40h)
- **Day 1-2:** Database tests (16h)
- **Day 3:** External APIs (8h)
- **Day 4-5:** E2E tests (16h)

### Week 3: Performance (30h)
- **Day 1-2:** Load tests (12h)
- **Day 3:** Automation (10h)
- **Day 4-5:** Execution & fixes (8h)

---

## ACCEPTANCE CRITERIA (ALL MUST PASS)

**Code Quality:**
- ✅ 0 instances of `.Result` or `.Wait()`
- ✅ 80%+ `ConfigureAwait(false)` coverage
- ✅ 85%+ code coverage (100% critical)

**Test Quality:**
- ✅ 100% test pass rate
- ✅ <1% flaky test rate
- ✅ All CI/CD pipelines green

**Performance:**
- ✅ 2,000+ concurrent users
- ✅ p95 <500ms response time
- ✅ Thread pool utilization 20-30%

**Regression:**
- ✅ 100% invoice calculation accuracy
- ✅ 0 PDF corruption (100 tests)
- ✅ <1% email failures (1,000 tests)

---

## COMMON ISSUES & FIXES

**Issue:** TestContainer database connection failure
**Fix:** Add `await _dbContainer.WaitUntilReadyAsync();`

**Issue:** Playwright browser not found
**Fix:** `pwsh bin/Debug/net6.0/playwright.ps1 install`

**Issue:** Flaky authentication tests
**Fix:** Add `WAITFOR DELAY '00:00:01'` before database cleanup

**Issue:** k6 load test timeout
**Fix:** `ThreadPool.SetMinThreads(200, 200)` in Startup.cs

---

## CI/CD QUALITY GATES

**Pre-commit Hook:**
- Unit tests pass
- No `.Result` or `.Wait()` in staged changes
- No missing `ConfigureAwait` in repository layer

**Pull Request:**
- Unit + Integration tests pass
- Code coverage 85%+
- No flaky tests

**Main Branch:**
- Full test suite (unit + integration + E2E) pass
- Performance benchmarks within targets

**Nightly:**
- k6 load test: 2,000 concurrent users
- BenchmarkDotNet: async vs sync comparison

---

## EXAMPLE TEST TEMPLATES

### Unit Test (xUnit + Moq)
```csharp
[Fact]
public async Task LoginAsync_ValidCredentials_ReturnsToken()
{
    // Arrange
    var mockRepo = new Mock<IUserRepo>();
    mockRepo.Setup(r => r.LoginAsync(It.IsAny<SignInViewModel>()))
        .ReturnsAsync(new UserRepoApiResponseModel { Data = new User() });

    // Act
    var result = await controller.Login(request);

    // Assert
    result.Should().BeOfType<ObjectResult>()
        .Which.StatusCode.Should().Be(200);
}
```

### Integration Test (WebApplicationFactory)
```csharp
[Fact]
public async Task Login_ValidCredentials_ReturnsOk()
{
    // Arrange
    var client = _factory.CreateClient();

    // Act
    var response = await client.PostAsJsonAsync("/api/login", request);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.OK);
}
```

### E2E Test (Playwright)
```csharp
[Fact]
public async Task LoginFlow_ValidCredentials_NavigatesToDashboard()
{
    // Arrange
    await page.GotoAsync("https://localhost:5002/login");

    // Act
    await page.FillAsync("#emailId", "admin@solomanager.com");
    await page.FillAsync("#password", "Test@123");
    await page.ClickAsync("#login-button");

    // Assert
    await page.WaitForURLAsync("**/dashboard");
}
```

---

## NEXT STEPS

**Day 1:** Create test project, install packages
**Day 2:** Setup TestWebApplicationFactory
**Day 3:** Write authentication unit tests
**Day 4:** Write financial calculation tests
**Day 5:** Write database transaction tests

**Ready to proceed?** Type `proceed` to start implementation.

---

**Full Documentation:** `docs/testing/ASYNC_MIGRATION_TESTING_STRATEGY.md`
**File Location:** `C:\Users\Stephen Baltazar\apps\Solomanager-dev-master\docs\testing\TESTING_QUICK_REFERENCE.md`
