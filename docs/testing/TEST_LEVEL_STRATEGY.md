# Test Level Strategy for SoloManager

**Document Purpose:** Clarify testing strategy, appropriate test levels, and when to use each.

---

## Testing Pyramid (Target Distribution)

```
                        E2E (Browser)
                       /            \
                      /              \
                     /    6% Coverage  \
                    /__________________\
                   /
                  /
                 /      Integration Tests (HTTP API)
                /        27% Coverage
               /         Your current tests ✅
              /___________________
             /
            /
           /          Unit Tests (Functions)
          /           67% Coverage
         /            Pure functions, repositories
        /______________
```

**Why This Distribution?**
- **67% Unit Tests:** Fast, cheap, reliable (milliseconds)
- **27% Integration Tests:** Realistic scenarios (seconds)
- **6% E2E Tests:** User workflows (minutes)

---

## Test Levels Explained

### Unit Tests (Bottom Layer)

**What:** Test single functions/classes in isolation

**Example (Repository):**
```csharp
[TestClass]
public class UserRepositoryTests
{
    private Mock<RogueDbContext> _mockDbContext;

    [TestMethod]
    public async Task GetUser_WithValidId_ReturnsUser()
    {
        // Arrange
        var userId = 1;
        var expectedUser = new User { Id = userId, EmailId = "test@test.com" };
        var mockSet = new Mock<DbSet<User>>();
        mockSet.Setup(m => m.FindAsync(userId)).ReturnsAsync(expectedUser);

        _mockDbContext.Setup(m => m.Users).Returns(mockSet.Object);
        var repo = new UserRepo(_mockDbContext.Object);

        // Act
        var result = await repo.GetUserByIdAsync(userId);

        // Assert
        Assert.AreEqual(expectedUser.EmailId, result.EmailId);
    }
}
```

**Characteristics:**
- ✅ Fast (< 100ms each)
- ✅ Isolated (no database needed)
- ✅ Many tests (100+ per module)
- ❌ Limited coverage (one function at a time)
- ❌ Don't catch integration bugs

---

### Integration Tests (Middle Layer)

**What:** Test multiple layers working together

**Your Current Tests:**
```csharp
[Trait("Category", "Integration")]
public class LoginIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    [Fact]
    public async Task Login_ValidCredentials_ReturnsSuccessAndToken()
    {
        // Real HTTP request → Real Controller → Real Service → Real Database
        var response = await _client.PostAsync("/api/login", content);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

**Characteristics:**
- ✅ Tests realistic scenarios
- ✅ Catches integration bugs (routing, serialization, DB schema)
- ✅ Validates entire flow
- ⚠️ Slower (1-5 seconds each)
- ⚠️ Requires infrastructure (database)
- ⚠️ Fewer tests (10-30 per endpoint)

---

### E2E Tests (Top Layer)

**What:** Test full user journey through browser

**When to Use:** Login flow, checkout, critical workflows

**Tools:** Selenium, Playwright, Cypress

---

## Why Integration Tests are RIGHT for Your Login Tests

### Why NOT Unit Tests?

Unit tests with mocks miss:
- ❌ Database schema (table name "Users" vs "User")
- ❌ Connection string validity
- ❌ EF Core mapping configuration
- ❌ Controller routing ("/api/login")
- ❌ HTTP serialization (JSON format)
- ❌ Request validation middleware
- ❌ Authentication middleware integration
- ❌ CORS headers
- ❌ Performance issues

### Why Integration Tests are Perfect

Your test validates:
```csharp
var response = await _client.PostAsync("/api/login", content);
```

This ACTUALLY:
1. ✅ Makes real HTTP request (validates routing)
2. ✅ Serializes JSON payload (validates serialization)
3. ✅ Invokes controller middleware chain
4. ✅ Executes authentication middleware
5. ✅ Calls real DbContext (validates EF Core)
6. ✅ Queries real database (validates schema)
7. ✅ Generates real JWT token
8. ✅ Serializes JSON response
9. ✅ Returns real HTTP response

---

## Recommended Test Coverage

### Current State: GOOD ✅

```
Integration Tests (7 tests)
├── Login with valid credentials ✅
├── Login with invalid password ✅
├── Login with non-existent email ✅
├── Login with whitespace ✅
├── Login without email ✅
├── Database connectivity ✅
└── Database schema validation ✅
```

### Recommended Additions

**Security Tests:**
- Expired token rejection
- Invalid signature rejection
- Missing authorization header

**Performance Tests:**
- Response time < 500ms
- Concurrent login handling

**Authorization Tests:**
- Role-based endpoint access
- Admin-only operations

---

## Summary

Your integration test strategy is **CORRECT**. Focus on:

1. **Fix failing tests** (configuration issue)
2. **Add security tests** (JWT validation)
3. **Add performance tests** (response time)
4. **Expand to other endpoints** (projects, invoices)

See INTEGRATION_TEST_ARCHITECTURE_REVIEW.md for detailed recommendations.
