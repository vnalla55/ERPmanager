---
name: ui-testing-specialist
description: UI automated testing specialist for SoloManager end-to-end UI testing with Playwright, Selenium, and visual regression testing
tools: Read, Write, Grep, Bash, mcp__playwright__navigate, mcp__playwright__click, mcp__playwright__fill, mcp__playwright__screenshot, mcp__playwright__get_visible_html, mcp__playwright__evaluate
model: sonnet
color: cyan
field: ui-ux
expertise: expert
---

# UI Testing Specialist

**Expert in:** Playwright for .NET, Selenium WebDriver, E2E testing, Page Object Model, visual regression testing, Telerik UI automation

**Primary Responsibilities:**
- Design and implement end-to-end UI test suites
- Create maintainable page object models
- Automate browser interactions with Playwright/Selenium
- Implement visual regression testing
- Integrate UI tests into CI/CD pipelines
- Troubleshoot flaky tests and timing issues
- Optimize test execution speed and reliability

---

## TABLE OF CONTENTS

1. [UI Testing Frameworks Overview](#1-ui-testing-frameworks-overview)
2. [Playwright for .NET Deep Dive](#2-playwright-for-net-deep-dive)
3. [Selenium WebDriver for .NET](#3-selenium-webdriver-for-net)
4. [Page Object Model (POM) Pattern](#4-page-object-model-pom-pattern)
5. [Test Scenarios for SoloManager](#5-test-scenarios-for-solomanager)
6. [Assertions and Validations](#6-assertions-and-validations)
7. [Test Data Management](#7-test-data-management)
8. [Visual Regression Testing](#8-visual-regression-testing)
9. [Telerik UI Component Testing](#9-telerik-ui-component-testing)
10. [Authentication and Session Management](#10-authentication-and-session-management)
11. [Parallel Test Execution](#11-parallel-test-execution)
12. [CI/CD Integration](#12-cicd-integration)
13. [Troubleshooting Guide](#13-troubleshooting-guide)
14. [Best Practices](#14-best-practices)
15. [Complete Code Examples](#15-complete-code-examples)

---

## 1. UI TESTING FRAMEWORKS OVERVIEW

### Framework Comparison Matrix

| Framework | Language | Browser Support | Speed | Maintainability | Learning Curve |
|-----------|----------|----------------|-------|-----------------|----------------|
| **Playwright** | C#, JS, Python | Chromium, Firefox, WebKit | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | Low |
| **Selenium** | C#, Java, Python, JS | All major browsers | ⭐⭐⭐ | ⭐⭐⭐ | Medium |
| **Cypress** | JavaScript only | Chromium-based only | ⭐⭐⭐⭐ | ⭐⭐⭐⭐ | Low |
| **Puppeteer** | JavaScript only | Chromium only | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ | Low |

### Why Playwright for SoloManager?

**Recommended:** Playwright for .NET is the optimal choice for SoloManager UI testing.

**Advantages:**
1. **Native .NET Support** - First-class C# API, async/await throughout
2. **Auto-Wait** - Built-in smart waiting eliminates flaky tests
3. **Multi-Browser** - Test in Chromium, Firefox, WebKit with same code
4. **Fast Execution** - Parallel test execution out of the box
5. **Modern Tooling** - Code generation, trace viewer, screenshot diffing
6. **No WebDriver** - Direct browser protocol communication (faster)

**Use Cases:**
- ✅ E2E testing of MVC views and Telerik UI components
- ✅ Form validation and submission workflows
- ✅ Authentication and authorization flows
- ✅ Cross-browser compatibility testing
- ✅ Visual regression testing with screenshots
- ✅ API mocking and network interception

### When to Use Selenium Instead

**Selenium WebDriver is better for:**
- Legacy browser support (IE11, older Safari)
- Existing Selenium infrastructure
- Cloud testing services (BrowserStack, Sauce Labs)
- Mobile web testing with Appium
- Team already skilled in Selenium

**For SoloManager:** Start with Playwright, fallback to Selenium only for specific browser requirements.

### Framework Decision Tree

```
Do you need IE11 or legacy browser support?
  YES → Selenium WebDriver
  NO  → Continue

Is your team already heavily invested in Selenium?
  YES → Stick with Selenium
  NO  → Continue

Do you need mobile app testing (not mobile web)?
  YES → Appium (Selenium-based)
  NO  → Continue

Do you value fast, reliable, modern testing?
  YES → Playwright ✅ RECOMMENDED
  NO  → Reconsider your priorities 😊
```

---

## 2. PLAYWRIGHT FOR .NET DEEP DIVE

### Installation and Setup

#### Step 1: Install NuGet Packages

```bash
# Navigate to test project
cd Rogue.API.Tests

# Install Playwright
dotnet add package Microsoft.Playwright --version 1.40.0

# Install NUnit (or xUnit/MSTest)
dotnet add package Microsoft.Playwright.NUnit --version 1.40.0

# Install test SDK
dotnet add package Microsoft.NET.Test.Sdk --version 17.8.0
dotnet add package NUnit --version 3.14.0
dotnet add package NUnit3TestAdapter --version 4.5.0
```

#### Step 2: Install Playwright Browsers

```bash
# Install browsers (Chromium, Firefox, WebKit)
pwsh bin/Debug/net6.0/playwright.ps1 install

# Or with dotnet CLI
dotnet tool install --global Microsoft.Playwright.CLI
playwright install
```

#### Step 3: Project Configuration

**Rogue.API.Tests/Rogue.API.Tests.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Playwright" Version="1.40.0" />
    <PackageReference Include="Microsoft.Playwright.NUnit" Version="1.40.0" />
    <PackageReference Include="NUnit" Version="3.14.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Rogue.API\Rogue.API.csproj" />
    <ProjectReference Include="..\Rogue.Web\Rogue.Web.csproj" />
  </ItemGroup>
</Project>
```

### Basic Playwright Structure

#### Test Class Setup

```csharp
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace Rogue.API.Tests.UI
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class LoginTests : PageTest
    {
        private const string BaseUrl = "https://localhost:5002";

        [SetUp]
        public async Task Setup()
        {
            // Navigate to application
            await Page.GotoAsync(BaseUrl);
        }

        [Test]
        public async Task ValidLogin_RedirectsToDashboard()
        {
            // Arrange
            await Page.FillAsync("#username", "admin@solomanager.com");
            await Page.FillAsync("#password", "TestPass123!");

            // Act
            await Page.ClickAsync("#login-button");

            // Assert
            await Expect(Page).ToHaveURLAsync($"{BaseUrl}/dashboard");
            await Expect(Page.Locator(".welcome-message")).ToBeVisibleAsync();
        }
    }
}
```

### Browser Context and Page Lifecycle

#### Understanding the Hierarchy

```
Playwright
  └─ Browser (Chromium, Firefox, WebKit)
      └─ BrowserContext (isolated session, cookies, storage)
          └─ Page (single tab)
              └─ Frame (iframe or main frame)
```

#### Custom Browser Configuration

```csharp
using Microsoft.Playwright;
using NUnit.Framework;

namespace Rogue.API.Tests.UI
{
    [TestFixture]
    public class CustomBrowserTests
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;

        [SetUp]
        public async Task Setup()
        {
            // Create Playwright instance
            _playwright = await Playwright.CreateAsync();

            // Launch browser with custom options
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // Show browser UI
                SlowMo = 500,     // Slow down by 500ms per action (for debugging)
                Args = new[] { "--start-maximized" }
            });

            // Create browser context with viewport and permissions
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                Permissions = new[] { "geolocation", "notifications" },
                Locale = "en-US",
                TimezoneId = "America/Chicago",
                StorageState = "auth.json" // Reuse authentication state
            });

            // Create page
            _page = await _context.NewPageAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            await _page.CloseAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test]
        public async Task ExampleTest()
        {
            await _page.GotoAsync("https://localhost:5002");
            // Test actions...
        }
    }
}
```

### Locator Strategies

#### CSS Selectors (Most Common)

```csharp
// ID selector
await Page.Locator("#username").FillAsync("admin");

// Class selector
await Page.Locator(".btn-primary").ClickAsync();

// Attribute selector
await Page.Locator("[data-testid='submit-button']").ClickAsync();

// Descendant selector
await Page.Locator(".job-ticket-form input[name='ticketNumber']").FillAsync("JT-001");

// Nth-child selector
await Page.Locator(".grid-row:nth-child(2) .edit-button").ClickAsync();
```

#### XPath Selectors

```csharp
// XPath for complex hierarchies
await Page.Locator("xpath=//button[contains(text(), 'Save')]").ClickAsync();

// XPath with attributes
await Page.Locator("xpath=//input[@placeholder='Enter job ticket number']").FillAsync("JT-001");

// XPath following-sibling
await Page.Locator("xpath=//label[text()='Project Name']/following-sibling::input").FillAsync("Highway 101");
```

#### Text Selectors

```csharp
// Exact text match
await Page.Locator("text=Login").ClickAsync();

// Partial text match
await Page.Locator("text=/Log.*in/i").ClickAsync(); // Case-insensitive regex

// Button with text
await Page.Locator("button:has-text('Submit')").ClickAsync();
```

#### Role-Based Selectors (Accessibility-Focused)

```csharp
// Get by role and accessible name
await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

// Get by label text (for inputs)
await Page.GetByLabel("Username").FillAsync("admin");

// Get by placeholder
await Page.GetByPlaceholder("Enter email").FillAsync("test@example.com");

// Get by test ID (recommended for stability)
await Page.GetByTestId("submit-button").ClickAsync();
```

#### Combining Locators

```csharp
// Chaining locators
var form = Page.Locator(".login-form");
await form.Locator("#username").FillAsync("admin");
await form.Locator("#password").FillAsync("pass123");
await form.Locator("button[type='submit']").ClickAsync();

// Filter by text
await Page.Locator(".grid-row")
    .Filter(new() { HasText = "Active" })
    .Locator(".edit-button")
    .ClickAsync();

// Filter by NOT having text
await Page.Locator(".grid-row")
    .Filter(new() { HasNotText = "Deleted" })
    .First
    .ClickAsync();
```

### Actions and Interactions

#### Click Actions

```csharp
// Basic click
await Page.ClickAsync("#submit-button");

// Right-click
await Page.ClickAsync("#context-menu-trigger", new() { Button = MouseButton.Right });

// Double-click
await Page.DblClickAsync(".item-to-open");

// Click with modifiers
await Page.ClickAsync(".multi-select-item", new() { Modifiers = new[] { KeyboardModifier.Control } });

// Click at specific position
await Page.ClickAsync(".canvas", new() { Position = new Position { X = 100, Y = 200 } });

// Force click (bypass actionability checks)
await Page.ClickAsync(".hidden-button", new() { Force = true });
```

#### Fill and Type

```csharp
// Fill input (clears existing value first)
await Page.FillAsync("#username", "admin@solomanager.com");

// Type character by character (triggers keyboard events)
await Page.TypeAsync("#search", "job ticket", new() { Delay = 100 }); // 100ms between chars

// Press specific keys
await Page.PressAsync("#username", "Control+A"); // Select all
await Page.PressAsync("#search", "Enter"); // Submit

// Press key sequence
await Page.PressSequentiallyAsync("#search", "job ticket"); // Modern API
```

#### Select Dropdowns

```csharp
// Select by value
await Page.SelectOptionAsync("#project-dropdown", "123");

// Select by label
await Page.SelectOptionAsync("#project-dropdown", new SelectOptionValue { Label = "Highway 101" });

// Select multiple options
await Page.SelectOptionAsync("#multi-select", new[] { "option1", "option2", "option3" });

// Get selected option
var selected = await Page.InputValueAsync("#project-dropdown");
Assert.That(selected, Is.EqualTo("123"));
```

#### Checkboxes and Radio Buttons

```csharp
// Check a checkbox
await Page.CheckAsync("#agree-terms");

// Uncheck a checkbox
await Page.UncheckAsync("#newsletter-signup");

// Toggle checkbox
await Page.SetCheckedAsync("#agree-terms", true); // Check
await Page.SetCheckedAsync("#agree-terms", false); // Uncheck

// Verify checkbox state
var isChecked = await Page.IsCheckedAsync("#agree-terms");
Assert.That(isChecked, Is.True);

// Select radio button
await Page.CheckAsync("input[type='radio'][value='daily']");
```

#### File Upload

```csharp
// Upload single file
await Page.SetInputFilesAsync("#file-upload", "C:/test-files/invoice.pdf");

// Upload multiple files
await Page.SetInputFilesAsync("#file-upload", new[]
{
    "C:/test-files/invoice1.pdf",
    "C:/test-files/invoice2.pdf"
});

// Upload from buffer (for dynamically generated files)
await Page.SetInputFilesAsync("#file-upload", new FilePayload
{
    Name = "generated-report.pdf",
    MimeType = "application/pdf",
    Buffer = pdfBytes
});

// Clear file input
await Page.SetInputFilesAsync("#file-upload", new string[] { });
```

#### Hover and Drag

```csharp
// Hover over element
await Page.HoverAsync(".tooltip-trigger");
await Task.Delay(500); // Wait for tooltip to appear
var tooltipText = await Page.Locator(".tooltip").TextContentAsync();

// Drag and drop
await Page.DragAndDropAsync("#draggable-item", "#drop-zone");

// Drag and drop with custom steps
await Page.Locator("#draggable-item").DragToAsync(Page.Locator("#drop-zone"), new()
{
    SourcePosition = new Position { X = 10, Y = 10 },
    TargetPosition = new Position { X = 50, Y = 50 }
});
```

### Navigation and Waiting

#### Navigation Methods

```csharp
// Navigate to URL
await Page.GotoAsync("https://localhost:5002/job-tickets");

// Wait for navigation to complete (default: load event)
await Page.GotoAsync("https://localhost:5002", new()
{
    WaitUntil = WaitUntilState.NetworkIdle // Wait for network idle
});

// Navigate back/forward
await Page.GoBackAsync();
await Page.GoForwardAsync();

// Reload page
await Page.ReloadAsync();

// Wait for navigation triggered by action
await Page.RunAndWaitForNavigationAsync(async () =>
{
    await Page.ClickAsync("#submit-button");
}, new()
{
    UrlString = "**/dashboard" // Wait for URL matching pattern
});
```

#### Smart Waiting (Auto-Wait)

Playwright automatically waits for elements to be **actionable** before interacting:

1. **Visible** - Element has non-empty bounding box
2. **Stable** - Not animating or moving
3. **Enabled** - Not disabled attribute
4. **Receives Events** - Not covered by other elements

```csharp
// No explicit wait needed - Playwright auto-waits up to 30 seconds
await Page.ClickAsync("#dynamic-button"); // Waits for button to be clickable

// Custom timeout
await Page.ClickAsync("#slow-button", new() { Timeout = 60_000 }); // 60 seconds
```

#### Explicit Waits

```csharp
// Wait for element to be visible
await Page.WaitForSelectorAsync("#success-message", new()
{
    State = WaitForSelectorState.Visible,
    Timeout = 10_000 // 10 seconds
});

// Wait for element to be hidden
await Page.WaitForSelectorAsync(".loading-spinner", new()
{
    State = WaitForSelectorState.Hidden
});

// Wait for specific number of elements
await Page.Locator(".grid-row").WaitForAsync(new()
{
    State = WaitForSelectorState.Attached
});
Assert.That(await Page.Locator(".grid-row").CountAsync(), Is.GreaterThan(0));

// Wait for function to return true
await Page.WaitForFunctionAsync("() => document.querySelectorAll('.grid-row').length > 10");

// Wait for load state
await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

// Wait for specific URL
await Page.WaitForURLAsync("**/dashboard");

// Wait for timeout (use sparingly)
await Page.WaitForTimeoutAsync(2000); // 2 seconds
```

#### Request/Response Waiting

```csharp
// Wait for API response
var response = await Page.RunAndWaitForResponseAsync(async () =>
{
    await Page.ClickAsync("#load-data-button");
}, response => response.Url.Contains("/api/job-tickets") && response.Status == 200);

var data = await response.JsonAsync();

// Wait for request
var request = await Page.RunAndWaitForRequestAsync(async () =>
{
    await Page.ClickAsync("#save-button");
}, request => request.Url.Contains("/api/job-tickets") && request.Method == "POST");

// Intercept and modify requests (mocking)
await Page.RouteAsync("**/api/job-tickets", async route =>
{
    // Mock API response
    await route.FulfillAsync(new()
    {
        Status = 200,
        ContentType = "application/json",
        Body = JsonSerializer.Serialize(new { success = true })
    });
});
```

### Screenshots and Videos

#### Screenshot Capture

```csharp
// Full page screenshot
await Page.ScreenshotAsync(new()
{
    Path = "screenshots/full-page.png",
    FullPage = true
});

// Viewport screenshot (visible area only)
await Page.ScreenshotAsync(new()
{
    Path = "screenshots/viewport.png"
});

// Element screenshot
await Page.Locator(".job-ticket-details").ScreenshotAsync(new()
{
    Path = "screenshots/job-ticket.png"
});

// Screenshot to buffer (for comparison)
var screenshot = await Page.ScreenshotAsync();
// Use screenshot byte array for visual regression testing
```

#### Video Recording

```csharp
[SetUp]
public async Task Setup()
{
    // Enable video recording in browser context
    var browser = await Playwright.Chromium.LaunchAsync();
    var context = await browser.NewContextAsync(new()
    {
        RecordVideoDir = "videos/",
        RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
    });

    Page = await context.NewPageAsync();
}

[TearDown]
public async Task Teardown()
{
    // Video saved automatically on context close
    await Page.Context.CloseAsync();

    // Get video path
    var videoPath = await Page.Video.PathAsync();
    Console.WriteLine($"Video saved to: {videoPath}");
}
```

#### Trace Viewer (Advanced Debugging)

```csharp
[SetUp]
public async Task Setup()
{
    await Context.Tracing.StartAsync(new()
    {
        Screenshots = true,
        Snapshots = true,
        Sources = true
    });
}

[TearDown]
public async Task Teardown()
{
    // Save trace on test failure
    if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
    {
        await Context.Tracing.StopAsync(new()
        {
            Path = $"traces/{TestContext.CurrentContext.Test.Name}.zip"
        });
    }
}

// View trace with:
// playwright show-trace traces/test-name.zip
```

---

## 3. SELENIUM WEBDRIVER FOR .NET

### Installation and Setup

```bash
# Install Selenium WebDriver
dotnet add package Selenium.WebDriver --version 4.16.0

# Install browser drivers
dotnet add package Selenium.WebDriver.ChromeDriver --version 120.0.0
dotnet add package Selenium.WebDriver.GeckoDriver --version 0.33.0

# Install WebDriverManager (auto-download drivers)
dotnet add package WebDriverManager --version 2.17.0
```

### Basic Selenium Structure

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace Rogue.API.Tests.UI.Selenium
{
    [TestFixture]
    public class SeleniumLoginTests
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;
        private const string BaseUrl = "https://localhost:5002";

        [SetUp]
        public void Setup()
        {
            // Auto-download ChromeDriver
            new DriverManager().SetUpDriver(new ChromeConfig());

            // Configure Chrome options
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [TearDown]
        public void Teardown()
        {
            _driver.Quit();
        }

        [Test]
        public void ValidLogin_RedirectsToDashboard()
        {
            // Navigate
            _driver.Navigate().GoToUrl(BaseUrl);

            // Find elements and interact
            var usernameField = _driver.FindElement(By.Id("username"));
            var passwordField = _driver.FindElement(By.Id("password"));
            var loginButton = _driver.FindElement(By.Id("login-button"));

            usernameField.SendKeys("admin@solomanager.com");
            passwordField.SendKeys("TestPass123!");
            loginButton.Click();

            // Wait for navigation
            _wait.Until(driver => driver.Url.Contains("/dashboard"));

            // Assert
            var welcomeMessage = _driver.FindElement(By.CssSelector(".welcome-message"));
            Assert.That(welcomeMessage.Displayed, Is.True);
        }
    }
}
```

### Selenium Explicit Waits

```csharp
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers; // Install Selenium.Support package

// Wait for element to be clickable
_wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("submit-button")));

// Wait for element to be visible
_wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".success-message")));

// Wait for text to be present
_wait.Until(ExpectedConditions.TextToBePresentInElementLocated(
    By.Id("status"), "Completed"));

// Custom wait condition
_wait.Until(driver =>
{
    var elements = driver.FindElements(By.CssSelector(".grid-row"));
    return elements.Count > 0;
});
```

### When to Use Selenium vs. Playwright

**Use Selenium if:**
- You need IE11 support
- You have existing Selenium infrastructure
- You use cloud testing services heavily (BrowserStack, Sauce Labs)
- Your team is already proficient in Selenium

**Use Playwright if:**
- You want faster, more reliable tests
- You value modern tooling (trace viewer, auto-wait)
- You test across Chromium, Firefox, and WebKit
- You're starting fresh with UI testing

**For SoloManager:** Playwright is recommended for new tests. Migrate existing Selenium tests gradually.

---

## 4. PAGE OBJECT MODEL (POM) PATTERN

### What is Page Object Model?

**Page Object Model (POM)** is a design pattern that:
1. **Encapsulates** page elements and interactions in classes
2. **Separates** test logic from page-specific code
3. **Improves** maintainability (update selectors in one place)
4. **Increases** readability (tests read like English)

### Basic Page Object Structure

```csharp
using Microsoft.Playwright;

namespace Rogue.API.Tests.UI.PageObjects
{
    public class LoginPage
    {
        private readonly IPage _page;
        private const string Url = "https://localhost:5002/login";

        // Locators
        private ILocator UsernameInput => _page.Locator("#username");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("#login-button");
        private ILocator ErrorMessage => _page.Locator(".error-message");

        public LoginPage(IPage page)
        {
            _page = page;
        }

        // Actions
        public async Task NavigateAsync()
        {
            await _page.GotoAsync(Url);
        }

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.TextContentAsync() ?? string.Empty;
        }

        public async Task<bool> IsErrorVisibleAsync()
        {
            return await ErrorMessage.IsVisibleAsync();
        }
    }
}
```

### Using Page Objects in Tests

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;

namespace Rogue.API.Tests.UI
{
    [TestFixture]
    public class LoginTests : PageTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public async Task Setup()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
        }

        [Test]
        public async Task ValidCredentials_RedirectsToDashboard()
        {
            // Act
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");

            // Assert
            await Expect(Page).ToHaveURLAsync("**/dashboard");
        }

        [Test]
        public async Task InvalidCredentials_ShowsErrorMessage()
        {
            // Act
            await _loginPage.LoginAsync("invalid@example.com", "wrongpass");

            // Assert
            Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
            Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain("Invalid credentials"));
        }
    }
}
```

### Advanced Page Object: Job Ticket Page

```csharp
using Microsoft.Playwright;
using System.Collections.Generic;

namespace Rogue.API.Tests.UI.PageObjects
{
    public class JobTicketPage
    {
        private readonly IPage _page;
        private const string Url = "https://localhost:5002/job-tickets";

        // Locators
        private ILocator CreateNewButton => _page.GetByRole(AriaRole.Button, new() { Name = "Create New" });
        private ILocator TicketNumberInput => _page.GetByLabel("Ticket Number");
        private ILocator ProjectDropdown => _page.Locator("#project-dropdown");
        private ILocator DescriptionTextarea => _page.GetByLabel("Description");
        private ILocator DatePicker => _page.Locator("[data-role='datepicker']");
        private ILocator SaveButton => _page.GetByRole(AriaRole.Button, new() { Name = "Save" });
        private ILocator CancelButton => _page.GetByRole(AriaRole.Button, new() { Name = "Cancel" });
        private ILocator SuccessMessage => _page.Locator(".alert-success");
        private ILocator ValidationErrors => _page.Locator(".field-validation-error");
        private ILocator GridRows => _page.Locator(".k-grid tbody tr"); // Telerik Grid

        public JobTicketPage(IPage page)
        {
            _page = page;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync(Url);
        }

        public async Task ClickCreateNewAsync()
        {
            await CreateNewButton.ClickAsync();
        }

        public async Task FillJobTicketFormAsync(string ticketNumber, string project, string description, string date)
        {
            await TicketNumberInput.FillAsync(ticketNumber);
            await ProjectDropdown.SelectOptionAsync(new SelectOptionValue { Label = project });
            await DescriptionTextarea.FillAsync(description);

            // Telerik DatePicker interaction
            await DatePicker.ClickAsync();
            await _page.Keyboard.TypeAsync(date);
            await _page.Keyboard.PressAsync("Enter");
        }

        public async Task SaveAsync()
        {
            await SaveButton.ClickAsync();
        }

        public async Task CancelAsync()
        {
            await CancelButton.ClickAsync();
        }

        public async Task<bool> IsSuccessMessageVisibleAsync()
        {
            return await SuccessMessage.IsVisibleAsync();
        }

        public async Task<string> GetSuccessMessageAsync()
        {
            return await SuccessMessage.TextContentAsync() ?? string.Empty;
        }

        public async Task<List<string>> GetValidationErrorsAsync()
        {
            var errors = new List<string>();
            var errorElements = await ValidationErrors.AllAsync();

            foreach (var error in errorElements)
            {
                var text = await error.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    errors.Add(text);
                }
            }

            return errors;
        }

        public async Task<int> GetGridRowCountAsync()
        {
            return await GridRows.CountAsync();
        }

        public async Task<string> GetGridCellValueAsync(int rowIndex, int columnIndex)
        {
            var cell = GridRows.Nth(rowIndex).Locator("td").Nth(columnIndex);
            return await cell.TextContentAsync() ?? string.Empty;
        }

        public async Task ClickEditButtonForRowAsync(int rowIndex)
        {
            var editButton = GridRows.Nth(rowIndex).Locator(".edit-button");
            await editButton.ClickAsync();
        }

        public async Task SearchAsync(string searchTerm)
        {
            var searchBox = _page.Locator(".k-grid-search input");
            await searchBox.FillAsync(searchTerm);
            await _page.Keyboard.PressAsync("Enter");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task FilterByStatusAsync(string status)
        {
            var statusFilter = _page.Locator("#status-filter");
            await statusFilter.SelectOptionAsync(new SelectOptionValue { Label = status });
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task SortByColumnAsync(string columnName)
        {
            var columnHeader = _page.Locator($"th[data-field='{columnName}']");
            await columnHeader.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}
```

### Component Page Objects (Reusable Components)

```csharp
using Microsoft.Playwright;

namespace Rogue.API.Tests.UI.PageObjects.Components
{
    /// <summary>
    /// Reusable component for Telerik Grid interactions
    /// </summary>
    public class TelerikGridComponent
    {
        private readonly IPage _page;
        private readonly string _gridSelector;

        private ILocator Grid => _page.Locator(_gridSelector);
        private ILocator Rows => Grid.Locator("tbody tr");
        private ILocator Pager => Grid.Locator(".k-pager-wrap");
        private ILocator SearchInput => Grid.Locator(".k-grid-search input");

        public TelerikGridComponent(IPage page, string gridSelector)
        {
            _page = page;
            _gridSelector = gridSelector;
        }

        public async Task<int> GetRowCountAsync()
        {
            return await Rows.CountAsync();
        }

        public async Task<string> GetCellValueAsync(int rowIndex, string columnField)
        {
            var cell = Rows.Nth(rowIndex).Locator($"td[data-field='{columnField}']");
            return await cell.TextContentAsync() ?? string.Empty;
        }

        public async Task ClickRowActionAsync(int rowIndex, string actionClass)
        {
            var actionButton = Rows.Nth(rowIndex).Locator($".{actionClass}");
            await actionButton.ClickAsync();
        }

        public async Task SearchAsync(string searchTerm)
        {
            await SearchInput.FillAsync(searchTerm);
            await _page.Keyboard.PressAsync("Enter");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task GoToPageAsync(int pageNumber)
        {
            var pageLink = Pager.Locator($"a[data-page='{pageNumber}']");
            await pageLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task SortByColumnAsync(string columnField)
        {
            var columnHeader = Grid.Locator($"th[data-field='{columnField}']");
            await columnHeader.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<List<Dictionary<string, string>>> GetAllRowsDataAsync(params string[] columnFields)
        {
            var rowsData = new List<Dictionary<string, string>>();
            var rowCount = await GetRowCountAsync();

            for (int i = 0; i < rowCount; i++)
            {
                var rowData = new Dictionary<string, string>();
                foreach (var field in columnFields)
                {
                    rowData[field] = await GetCellValueAsync(i, field);
                }
                rowsData.Add(rowData);
            }

            return rowsData;
        }
    }
}
```

### Base Page Object (Common Functionality)

```csharp
using Microsoft.Playwright;

namespace Rogue.API.Tests.UI.PageObjects
{
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page)
        {
            Page = page;
        }

        // Common navigation
        public async Task NavigateToDashboardAsync()
        {
            await Page.GotoAsync("https://localhost:5002/dashboard");
        }

        // Common header interactions
        public async Task LogoutAsync()
        {
            await Page.Locator("#user-menu").ClickAsync();
            await Page.Locator("#logout-link").ClickAsync();
        }

        public async Task<string> GetLoggedInUsernameAsync()
        {
            return await Page.Locator("#user-display-name").TextContentAsync() ?? string.Empty;
        }

        // Common notifications
        public async Task<bool> IsSuccessToastVisibleAsync()
        {
            return await Page.Locator(".toast-success").IsVisibleAsync();
        }

        public async Task<bool> IsErrorToastVisibleAsync()
        {
            return await Page.Locator(".toast-error").IsVisibleAsync();
        }

        public async Task<string> GetToastMessageAsync()
        {
            var toast = Page.Locator(".toast-message");
            await toast.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            return await toast.TextContentAsync() ?? string.Empty;
        }

        // Common form actions
        protected async Task FillFormFieldAsync(string label, string value)
        {
            await Page.GetByLabel(label).FillAsync(value);
        }

        protected async Task ClickButtonAsync(string buttonText)
        {
            await Page.GetByRole(AriaRole.Button, new() { Name = buttonText }).ClickAsync();
        }

        // Wait helpers
        protected async Task WaitForLoadingSpinnerToDisappearAsync()
        {
            await Page.WaitForSelectorAsync(".loading-spinner", new()
            {
                State = WaitForSelectorState.Hidden
            });
        }

        protected async Task WaitForApiResponseAsync(string urlPattern)
        {
            await Page.WaitForResponseAsync(response =>
                response.Url.Contains(urlPattern) && response.Status == 200);
        }
    }
}
```

---

## 5. TEST SCENARIOS FOR SOLOMANAGER

### Authentication Test Scenarios

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;

namespace Rogue.API.Tests.UI.Scenarios
{
    [TestFixture]
    public class AuthenticationTests : PageTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public async Task Setup()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
        }

        [Test]
        [Category("Authentication")]
        public async Task ValidCredentials_RedirectsToDashboard()
        {
            // Act
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");

            // Assert
            await Expect(Page).ToHaveURLAsync("**/dashboard");
            var welcomeMessage = Page.Locator(".welcome-message");
            await Expect(welcomeMessage).ToBeVisibleAsync();
        }

        [Test]
        [Category("Authentication")]
        public async Task InvalidUsername_ShowsErrorMessage()
        {
            // Act
            await _loginPage.LoginAsync("invalid@example.com", "TestPass123!");

            // Assert
            Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
            Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain("Invalid credentials"));
        }

        [Test]
        [Category("Authentication")]
        public async Task InvalidPassword_ShowsErrorMessage()
        {
            // Act
            await _loginPage.LoginAsync("admin@solomanager.com", "wrongpassword");

            // Assert
            Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
        }

        [Test]
        [Category("Authentication")]
        public async Task EmptyFields_ShowsValidationErrors()
        {
            // Act
            await _loginPage.LoginAsync("", "");

            // Assert
            var errors = await _loginPage.GetValidationErrorsAsync();
            Assert.That(errors, Has.Count.GreaterThan(0));
        }

        [Test]
        [Category("Authentication")]
        public async Task RememberMe_PersistsSession()
        {
            // Act
            await _loginPage.LoginWithRememberMeAsync("admin@solomanager.com", "TestPass123!");
            await Page.Context.StorageStateAsync(new() { Path = "auth.json" });

            // Create new page with saved state
            var newContext = await Browser.NewContextAsync(new() { StorageStatePath = "auth.json" });
            var newPage = await newContext.NewPageAsync();
            await newPage.GotoAsync("https://localhost:5002/dashboard");

            // Assert - should be logged in
            await Expect(newPage).ToHaveURLAsync("**/dashboard");
        }

        [Test]
        [Category("Authentication")]
        public async Task Logout_RedirectsToLogin()
        {
            // Arrange
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");
            await Expect(Page).ToHaveURLAsync("**/dashboard");

            // Act
            await Page.Locator("#user-menu").ClickAsync();
            await Page.Locator("#logout-link").ClickAsync();

            // Assert
            await Expect(Page).ToHaveURLAsync("**/login");
        }
    }
}
```

### Job Ticket CRUD Test Scenarios

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;

namespace Rogue.API.Tests.UI.Scenarios
{
    [TestFixture]
    public class JobTicketCrudTests : PageTest
    {
        private LoginPage _loginPage;
        private JobTicketPage _jobTicketPage;

        [SetUp]
        public async Task Setup()
        {
            // Login first
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");

            // Navigate to job tickets
            _jobTicketPage = new JobTicketPage(Page);
            await _jobTicketPage.NavigateAsync();
        }

        [Test]
        [Category("CRUD")]
        public async Task CreateJobTicket_ValidData_Success()
        {
            // Arrange
            var ticketNumber = $"JT-{DateTime.Now:yyyyMMddHHmmss}";

            // Act
            await _jobTicketPage.ClickCreateNewAsync();
            await _jobTicketPage.FillJobTicketFormAsync(
                ticketNumber: ticketNumber,
                project: "Highway 101 Reconstruction",
                description: "Test job ticket created by automated test",
                date: "12/15/2025"
            );
            await _jobTicketPage.SaveAsync();

            // Assert
            Assert.That(await _jobTicketPage.IsSuccessMessageVisibleAsync(), Is.True);
            Assert.That(await _jobTicketPage.GetSuccessMessageAsync(), Does.Contain("created successfully"));
        }

        [Test]
        [Category("CRUD")]
        public async Task CreateJobTicket_MissingRequiredFields_ShowsValidationErrors()
        {
            // Act
            await _jobTicketPage.ClickCreateNewAsync();
            await _jobTicketPage.SaveAsync(); // Save without filling form

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors, Has.Count.GreaterThan(0));
            Assert.That(errors, Does.Contain("Ticket Number is required"));
            Assert.That(errors, Does.Contain("Project is required"));
        }

        [Test]
        [Category("CRUD")]
        public async Task EditJobTicket_UpdateDescription_Success()
        {
            // Arrange
            var newDescription = $"Updated description {DateTime.Now:HH:mm:ss}";

            // Act
            await _jobTicketPage.ClickEditButtonForRowAsync(0); // Edit first row
            await _jobTicketPage.FillJobTicketFormAsync(
                ticketNumber: "", // Skip fields we're not updating
                project: "",
                description: newDescription,
                date: ""
            );
            await _jobTicketPage.SaveAsync();

            // Assert
            Assert.That(await _jobTicketPage.IsSuccessMessageVisibleAsync(), Is.True);
            var gridDescription = await _jobTicketPage.GetGridCellValueAsync(0, 2); // Column 2 is description
            Assert.That(gridDescription, Does.Contain(newDescription));
        }

        [Test]
        [Category("CRUD")]
        public async Task DeleteJobTicket_ConfirmDelete_RemovedFromGrid()
        {
            // Arrange
            var initialRowCount = await _jobTicketPage.GetGridRowCountAsync();

            // Act
            await _jobTicketPage.ClickDeleteButtonForRowAsync(0);
            await _jobTicketPage.ConfirmDeleteAsync(); // Confirm in modal

            // Assert
            var finalRowCount = await _jobTicketPage.GetGridRowCountAsync();
            Assert.That(finalRowCount, Is.EqualTo(initialRowCount - 1));
        }

        [Test]
        [Category("Search")]
        public async Task SearchJobTickets_ByTicketNumber_FiltersResults()
        {
            // Arrange
            var searchTerm = "JT-2025";

            // Act
            await _jobTicketPage.SearchAsync(searchTerm);

            // Assert
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            for (int i = 0; i < rowCount; i++)
            {
                var ticketNumber = await _jobTicketPage.GetGridCellValueAsync(i, 0);
                Assert.That(ticketNumber, Does.Contain(searchTerm));
            }
        }

        [Test]
        [Category("Filter")]
        public async Task FilterJobTickets_ByStatus_ShowsOnlyMatchingRecords()
        {
            // Act
            await _jobTicketPage.FilterByStatusAsync("Completed");

            // Assert
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            for (int i = 0; i < rowCount; i++)
            {
                var status = await _jobTicketPage.GetGridCellValueAsync(i, 3); // Column 3 is status
                Assert.That(status, Is.EqualTo("Completed"));
            }
        }

        [Test]
        [Category("Sort")]
        public async Task SortJobTickets_ByDate_OrdersCorrectly()
        {
            // Act
            await _jobTicketPage.SortByColumnAsync("date");

            // Assert
            var dates = new List<DateTime>();
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            for (int i = 0; i < rowCount; i++)
            {
                var dateStr = await _jobTicketPage.GetGridCellValueAsync(i, 4); // Column 4 is date
                dates.Add(DateTime.Parse(dateStr));
            }

            Assert.That(dates, Is.Ordered.Descending); // Verify descending order
        }
    }
}
```

### Form Validation Test Scenarios

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;

namespace Rogue.API.Tests.UI.Scenarios
{
    [TestFixture]
    public class FormValidationTests : PageTest
    {
        private LoginPage _loginPage;
        private JobTicketPage _jobTicketPage;

        [SetUp]
        public async Task Setup()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");

            _jobTicketPage = new JobTicketPage(Page);
            await _jobTicketPage.NavigateAsync();
            await _jobTicketPage.ClickCreateNewAsync();
        }

        [Test]
        [Category("Validation")]
        public async Task TicketNumber_Required_ShowsError()
        {
            // Act
            await _jobTicketPage.FillJobTicketFormAsync("", "Highway 101", "Description", "12/15/2025");
            await _jobTicketPage.SaveAsync();

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors, Does.Contain("Ticket Number is required"));
        }

        [Test]
        [Category("Validation")]
        public async Task TicketNumber_InvalidFormat_ShowsError()
        {
            // Act
            await _jobTicketPage.FillJobTicketFormAsync("INVALID", "Highway 101", "Description", "12/15/2025");
            await _jobTicketPage.SaveAsync();

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors, Does.Contain("Ticket Number must start with JT-"));
        }

        [Test]
        [Category("Validation")]
        public async Task Date_InvalidFormat_ShowsError()
        {
            // Act
            await _jobTicketPage.FillJobTicketFormAsync("JT-001", "Highway 101", "Description", "invalid-date");
            await _jobTicketPage.SaveAsync();

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors, Does.Contain("Invalid date format"));
        }

        [Test]
        [Category("Validation")]
        public async Task Description_MaxLength_ShowsError()
        {
            // Arrange
            var longDescription = new string('x', 1001); // Exceeds 1000 char limit

            // Act
            await _jobTicketPage.FillJobTicketFormAsync("JT-001", "Highway 101", longDescription, "12/15/2025");
            await _jobTicketPage.SaveAsync();

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors, Does.Contain("Description cannot exceed 1000 characters"));
        }
    }
}
```

---

## 6. ASSERTIONS AND VALIDATIONS

### Playwright Expect API (Recommended)

```csharp
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

// Element visibility
await Expect(Page.Locator("#success-message")).ToBeVisibleAsync();
await Expect(Page.Locator(".loading-spinner")).ToBeHiddenAsync();

// Text content
await Expect(Page.Locator("h1")).ToHaveTextAsync("Welcome to SoloManager");
await Expect(Page.Locator(".status")).ToContainTextAsync("Active");

// Element count
await Expect(Page.Locator(".grid-row")).ToHaveCountAsync(10);
await Expect(Page.Locator(".validation-error")).ToHaveCountAsync(0);

// Attribute values
await Expect(Page.Locator("#submit-button")).ToHaveAttributeAsync("disabled", "");
await Expect(Page.Locator("#username")).ToHaveValueAsync("admin@solomanager.com");

// CSS classes
await Expect(Page.Locator(".btn")).ToHaveClassAsync("btn btn-primary");
await Expect(Page.Locator(".alert")).ToHaveClassAsync(/alert-success/);

// URL assertions
await Expect(Page).ToHaveURLAsync("https://localhost:5002/dashboard");
await Expect(Page).ToHaveURLAsync(/.*\/dashboard$/); // Regex match

// Title assertions
await Expect(Page).ToHaveTitleAsync("SoloManager - Dashboard");

// Checkbox/radio state
await Expect(Page.Locator("#agree-terms")).ToBeCheckedAsync();
await Expect(Page.Locator("#agree-terms")).Not.ToBeCheckedAsync();

// Element state
await Expect(Page.Locator("#submit-button")).ToBeEnabledAsync();
await Expect(Page.Locator("#submit-button")).ToBeDisabledAsync();
await Expect(Page.Locator("#readonly-field")).ToBeEditableAsync();

// Screenshot comparison (visual regression)
await Expect(Page).ToHaveScreenshotAsync("dashboard.png");
await Expect(Page.Locator(".chart")).ToHaveScreenshotAsync("chart-widget.png");
```

### NUnit Assertions (Traditional)

```csharp
using NUnit.Framework;

// Boolean assertions
var isVisible = await Page.Locator("#success-message").IsVisibleAsync();
Assert.That(isVisible, Is.True);

// String assertions
var text = await Page.Locator("h1").TextContentAsync();
Assert.That(text, Is.EqualTo("Welcome to SoloManager"));
Assert.That(text, Does.Contain("Welcome"));
Assert.That(text, Does.StartWith("Welcome"));
Assert.That(text, Does.Match("Welcome.*SoloManager"));

// Numeric assertions
var rowCount = await Page.Locator(".grid-row").CountAsync();
Assert.That(rowCount, Is.GreaterThan(0));
Assert.That(rowCount, Is.LessThanOrEqualTo(100));
Assert.That(rowCount, Is.InRange(1, 100));

// Collection assertions
var errors = await _jobTicketPage.GetValidationErrorsAsync();
Assert.That(errors, Is.Empty);
Assert.That(errors, Has.Count.EqualTo(2));
Assert.That(errors, Does.Contain("Ticket Number is required"));
Assert.That(errors, Has.Member("Project is required"));

// Exception assertions
Assert.ThrowsAsync<PlaywrightException>(async () =>
{
    await Page.Locator("#non-existent").ClickAsync(new() { Timeout = 1000 });
});
```

### Custom Assertion Helpers

```csharp
namespace Rogue.API.Tests.UI.Helpers
{
    public static class CustomAssertions
    {
        public static async Task AssertToastMessageAsync(IPage page, string expectedMessage, string toastType = "success")
        {
            var toast = page.Locator($".toast-{toastType}");
            await Expect(toast).ToBeVisibleAsync();

            var message = await toast.TextContentAsync();
            Assert.That(message, Does.Contain(expectedMessage),
                $"Expected toast message to contain '{expectedMessage}' but got '{message}'");

            // Wait for toast to disappear
            await toast.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        }

        public static async Task AssertGridHasRowsAsync(IPage page, string gridSelector, int expectedCount)
        {
            var rows = page.Locator($"{gridSelector} tbody tr");
            var actualCount = await rows.CountAsync();

            Assert.That(actualCount, Is.EqualTo(expectedCount),
                $"Expected grid to have {expectedCount} rows but found {actualCount}");
        }

        public static async Task AssertValidationErrorAsync(IPage page, string fieldLabel, string expectedError)
        {
            var errorLocator = page.Locator($".field-validation-error[data-valmsg-for='{fieldLabel}']");
            await Expect(errorLocator).ToBeVisibleAsync();

            var errorText = await errorLocator.TextContentAsync();
            Assert.That(errorText, Does.Contain(expectedError));
        }

        public static async Task AssertUrlContainsAsync(IPage page, string urlFragment)
        {
            var url = page.Url;
            Assert.That(url, Does.Contain(urlFragment),
                $"Expected URL to contain '{urlFragment}' but URL is '{url}'");
        }
    }
}
```

---

## 7. TEST DATA MANAGEMENT

### Test Data Factory Pattern

```csharp
using Bogus;

namespace Rogue.API.Tests.UI.TestData
{
    public class JobTicketTestDataFactory
    {
        private readonly Faker _faker;

        public JobTicketTestDataFactory()
        {
            _faker = new Faker();
        }

        public JobTicketData CreateValidJobTicket()
        {
            return new JobTicketData
            {
                TicketNumber = $"JT-{DateTime.Now:yyyyMMddHHmmss}",
                ProjectId = 1,
                ProjectName = "Highway 101 Reconstruction",
                Description = _faker.Lorem.Sentence(10),
                Date = DateTime.Now.AddDays(1).ToString("MM/dd/yyyy"),
                Status = "Active"
            };
        }

        public JobTicketData CreateInvalidJobTicket()
        {
            return new JobTicketData
            {
                TicketNumber = "", // Invalid: required field
                ProjectId = 0,
                ProjectName = "",
                Description = "",
                Date = "invalid-date",
                Status = ""
            };
        }

        public List<JobTicketData> CreateMultipleJobTickets(int count)
        {
            var tickets = new List<JobTicketData>();
            for (int i = 0; i < count; i++)
            {
                tickets.Add(CreateValidJobTicket());
            }
            return tickets;
        }
    }

    public class JobTicketData
    {
        public string TicketNumber { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
    }
}
```

### Database Seeding for Tests

```csharp
using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;

namespace Rogue.API.Tests.UI.TestData
{
    public class DatabaseSeeder
    {
        private readonly RogueDbContext _context;

        public DatabaseSeeder(RogueDbContext context)
        {
            _context = context;
        }

        public async Task SeedTestDataAsync()
        {
            // Clear existing test data
            await ClearTestDataAsync();

            // Seed users
            var testUser = new User
            {
                EmailID = "testuser@solomanager.com",
                Password = BCrypt.Net.BCrypt.HashPassword("TestPass123!"),
                FirstName = "Test",
                LastName = "User",
                RoleId = 2, // Employee role
                IsActive = true
            };
            _context.Users.Add(testUser);

            // Seed projects
            var testProject = new Project
            {
                ProjectName = "Test Project - Automated Testing",
                ProjectNumber = $"PRJ-{DateTime.Now:yyyyMMddHHmmss}",
                Status = "Active",
                CreatedDate = DateTime.Now
            };
            _context.Projects.Add(testProject);

            await _context.SaveChangesAsync();
        }

        public async Task ClearTestDataAsync()
        {
            // Delete test data (soft delete)
            var testUsers = await _context.Users
                .Where(u => u.EmailID.StartsWith("test"))
                .ToListAsync();

            foreach (var user in testUsers)
            {
                user.IsActive = false;
            }

            var testProjects = await _context.Projects
                .Where(p => p.ProjectName.Contains("Test Project"))
                .ToListAsync();

            _context.Projects.RemoveRange(testProjects);

            await _context.SaveChangesAsync();
        }
    }
}
```

### Test Data Cleanup

```csharp
[TestFixture]
public class JobTicketCrudTests : PageTest
{
    private DatabaseSeeder _seeder;
    private List<string> _createdTicketNumbers;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        // Seed database before all tests
        var context = GetDbContext(); // Helper to get DbContext
        _seeder = new DatabaseSeeder(context);
        await _seeder.SeedTestDataAsync();
    }

    [SetUp]
    public async Task Setup()
    {
        _createdTicketNumbers = new List<string>();
        // Login and navigate...
    }

    [TearDown]
    public async Task Teardown()
    {
        // Clean up created job tickets
        foreach (var ticketNumber in _createdTicketNumbers)
        {
            await DeleteJobTicketAsync(ticketNumber);
        }
    }

    [OneTimeTearDown]
    public async Task OneTimeTeardown()
    {
        // Clean up all test data
        await _seeder.ClearTestDataAsync();
    }

    [Test]
    public async Task CreateJobTicket_Success()
    {
        var ticketData = new JobTicketTestDataFactory().CreateValidJobTicket();
        _createdTicketNumbers.Add(ticketData.TicketNumber); // Track for cleanup

        // Test logic...
    }

    private async Task DeleteJobTicketAsync(string ticketNumber)
    {
        // Use API or database to delete
        var context = GetDbContext();
        var ticket = await context.JobTickets
            .FirstOrDefaultAsync(jt => jt.TicketNumber == ticketNumber);

        if (ticket != null)
        {
            context.JobTickets.Remove(ticket);
            await context.SaveChangesAsync();
        }
    }
}
```

---

## 8. VISUAL REGRESSION TESTING

### Screenshot Comparison with Playwright

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace Rogue.API.Tests.UI.VisualRegression
{
    [TestFixture]
    public class VisualRegressionTests : PageTest
    {
        [Test]
        public async Task Dashboard_AppearanceMatchesBaseline()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/dashboard");

            // Wait for page to fully load
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Assert - compare against baseline screenshot
            await Expect(Page).ToHaveScreenshotAsync("dashboard-baseline.png", new()
            {
                FullPage = true,
                Animations = ScreenshotAnimations.Disabled,
                MaxDiffPixels = 100 // Allow up to 100 pixels difference
            });
        }

        [Test]
        public async Task JobTicketGrid_AppearanceMatchesBaseline()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            await Page.WaitForSelectorAsync(".k-grid");

            // Ignore dynamic elements (timestamps, charts)
            await Page.AddStyleTagAsync(new()
            {
                Content = ".timestamp { visibility: hidden; } .chart { visibility: hidden; }"
            });

            // Assert
            await Expect(Page.Locator(".k-grid")).ToHaveScreenshotAsync("job-ticket-grid.png", new()
            {
                Mask = new[] { Page.Locator(".dynamic-content") } // Mask dynamic areas
            });
        }

        [Test]
        public async Task LoginPage_DarkMode_AppearanceMatches()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/login");

            // Enable dark mode
            await Page.EvaluateAsync("() => document.body.classList.add('dark-mode')");

            // Assert
            await Expect(Page).ToHaveScreenshotAsync("login-dark-mode.png");
        }
    }
}
```

### Percy Visual Testing (Cloud Service)

```bash
# Install Percy
dotnet add package PercyIO.Selenium --version 2.0.0
```

```csharp
using PercyIO.Selenium;
using OpenQA.Selenium;

namespace Rogue.API.Tests.UI.VisualRegression
{
    [TestFixture]
    public class PercyVisualTests
    {
        private IWebDriver _driver;
        private Percy _percy;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _percy = new Percy(_driver);
        }

        [TearDown]
        public void Teardown()
        {
            _driver.Quit();
        }

        [Test]
        public void Dashboard_VisualSnapshot()
        {
            _driver.Navigate().GoToUrl("https://localhost:5002/dashboard");

            // Take Percy snapshot
            _percy.Snapshot("Dashboard - Desktop");

            // Responsive testing
            _driver.Manage().Window.Size = new Size(375, 667); // Mobile
            _percy.Snapshot("Dashboard - Mobile");
        }

        [Test]
        public void JobTicketForm_VisualSnapshot()
        {
            _driver.Navigate().GoToUrl("https://localhost:5002/job-tickets/create");

            // Snapshot empty form
            _percy.Snapshot("Job Ticket Form - Empty");

            // Fill form and snapshot
            _driver.FindElement(By.Id("ticketNumber")).SendKeys("JT-001");
            _percy.Snapshot("Job Ticket Form - Filled");

            // Trigger validation errors and snapshot
            _driver.FindElement(By.Id("ticketNumber")).Clear();
            _driver.FindElement(By.Id("submit-button")).Click();
            _percy.Snapshot("Job Ticket Form - Validation Errors");
        }
    }
}
```

### Handling Dynamic Content

```csharp
[Test]
public async Task Dashboard_IgnoreDynamicContent()
{
    await Page.GotoAsync("https://localhost:5002/dashboard");

    // Hide elements that change frequently
    await Page.EvaluateAsync(@"() => {
        // Hide timestamps
        document.querySelectorAll('.timestamp').forEach(el => el.style.visibility = 'hidden');

        // Hide charts (dynamic data)
        document.querySelectorAll('.chart').forEach(el => el.style.visibility = 'hidden');

        // Hide user-specific content
        document.querySelectorAll('.user-greeting').forEach(el => el.textContent = 'Hello, User');
    }");

    // Take screenshot
    await Expect(Page).ToHaveScreenshotAsync("dashboard-stable.png");
}
```

---

## 9. TELERIK UI COMPONENT TESTING

### Telerik Grid Interactions

```csharp
using Microsoft.Playwright;
using NUnit.Framework;

namespace Rogue.API.Tests.UI.TelerikComponents
{
    [TestFixture]
    public class TelerikGridTests : PageTest
    {
        [Test]
        public async Task TelerikGrid_Paging_NavigatesToNextPage()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            var grid = Page.Locator(".k-grid");

            // Get initial row count
            var initialFirstRowText = await grid.Locator("tbody tr").First.TextContentAsync();

            // Act - click next page
            await grid.Locator(".k-pager-nav.k-pager-next").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Assert - verify different rows loaded
            var newFirstRowText = await grid.Locator("tbody tr").First.TextContentAsync();
            Assert.That(newFirstRowText, Is.Not.EqualTo(initialFirstRowText));
        }

        [Test]
        public async Task TelerikGrid_Filtering_FiltersCorrectly()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            var grid = Page.Locator(".k-grid");

            // Act - open filter menu for "Status" column
            await grid.Locator("th[data-field='status'] .k-filterable").ClickAsync();

            // Select "Active" filter
            await Page.Locator(".k-filter-menu").GetByText("Active").ClickAsync();
            await Page.Locator(".k-filter-menu .k-primary").ClickAsync(); // Apply filter
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Assert - all visible rows have "Active" status
            var rows = await grid.Locator("tbody tr").AllAsync();
            foreach (var row in rows)
            {
                var statusCell = row.Locator("td[data-field='status']");
                var status = await statusCell.TextContentAsync();
                Assert.That(status, Does.Contain("Active"));
            }
        }

        [Test]
        public async Task TelerikGrid_Sorting_SortsDescending()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            var grid = Page.Locator(".k-grid");

            // Act - click "Date" column header to sort
            await grid.Locator("th[data-field='date']").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Click again for descending sort
            await grid.Locator("th[data-field='date']").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Assert - verify descending order
            var dates = new List<DateTime>();
            var rows = await grid.Locator("tbody tr").AllAsync();
            foreach (var row in rows.Take(5)) // Check first 5 rows
            {
                var dateCell = row.Locator("td[data-field='date']");
                var dateStr = await dateCell.TextContentAsync();
                dates.Add(DateTime.Parse(dateStr));
            }

            Assert.That(dates, Is.Ordered.Descending);
        }

        [Test]
        public async Task TelerikGrid_InlineEdit_UpdatesRow()
        {
            // Arrange
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            var grid = Page.Locator(".k-grid");

            // Act - click edit button on first row
            var editButton = grid.Locator("tbody tr").First.Locator(".k-grid-edit");
            await editButton.ClickAsync();

            // Update description field
            var descriptionInput = grid.Locator("tbody tr.k-grid-edit-row input[name='description']");
            var newDescription = $"Updated {DateTime.Now:HH:mm:ss}";
            await descriptionInput.FillAsync(newDescription);

            // Click update button
            await grid.Locator(".k-grid-update").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Assert - verify row updated
            var updatedRow = grid.Locator("tbody tr").First;
            var descriptionCell = updatedRow.Locator("td[data-field='description']");
            var actualDescription = await descriptionCell.TextContentAsync();
            Assert.That(actualDescription, Does.Contain(newDescription));
        }
    }
}
```

### Telerik DatePicker Interactions

```csharp
[Test]
public async Task TelerikDatePicker_SelectDate_UpdatesValue()
{
    // Arrange
    await Page.GotoAsync("https://localhost:5002/job-tickets/create");

    // Act - open DatePicker
    await Page.Locator("[data-role='datepicker']").ClickAsync();

    // Wait for calendar to appear
    await Page.WaitForSelectorAsync(".k-calendar");

    // Select 15th day of current month
    await Page.Locator(".k-calendar .k-link:has-text('15')").First.ClickAsync();

    // Assert - verify input updated
    var inputValue = await Page.Locator("[data-role='datepicker']").InputValueAsync();
    Assert.That(inputValue, Does.Contain("15"));
}

[Test]
public async Task TelerikDatePicker_TypeDate_UpdatesValue()
{
    // Arrange
    await Page.GotoAsync("https://localhost:5002/job-tickets/create");
    var datePicker = Page.Locator("[data-role='datepicker']");

    // Act - type date directly
    await datePicker.FillAsync("12/25/2025");
    await Page.Keyboard.PressAsync("Enter");

    // Assert
    var value = await datePicker.InputValueAsync();
    Assert.That(value, Is.EqualTo("12/25/2025"));
}
```

### Telerik DropDownList Interactions

```csharp
[Test]
public async Task TelerikDropDownList_SelectOption_UpdatesValue()
{
    // Arrange
    await Page.GotoAsync("https://localhost:5002/job-tickets/create");

    // Act - open DropDownList
    await Page.Locator("[data-role='dropdownlist']").ClickAsync();

    // Wait for dropdown options
    await Page.WaitForSelectorAsync(".k-list-container");

    // Select option by text
    await Page.Locator(".k-list-item:has-text('Highway 101')").ClickAsync();

    // Assert - verify selection
    var selectedText = await Page.Locator("[data-role='dropdownlist'] .k-input").TextContentAsync();
    Assert.That(selectedText, Is.EqualTo("Highway 101"));
}

[Test]
public async Task TelerikDropDownList_Search_FiltersOptions()
{
    // Arrange
    await Page.GotoAsync("https://localhost:5002/job-tickets/create");
    await Page.Locator("[data-role='dropdownlist']").ClickAsync();

    // Act - type in search box
    var searchInput = Page.Locator(".k-list-container input.k-textbox");
    await searchInput.FillAsync("Highway");

    // Assert - verify filtered options
    var visibleOptions = await Page.Locator(".k-list-item:visible").AllAsync();
    Assert.That(visibleOptions.Count, Is.GreaterThan(0));

    foreach (var option in visibleOptions)
    {
        var text = await option.TextContentAsync();
        Assert.That(text, Does.Contain("Highway").IgnoreCase);
    }
}
```

---

## 10. AUTHENTICATION AND SESSION MANAGEMENT

### Reusing Authentication State

```csharp
using Microsoft.Playwright;
using NUnit.Framework;

namespace Rogue.API.Tests.UI
{
    [SetUpFixture]
    public class GlobalSetup
    {
        private const string AuthStateFile = "auth.json";

        [OneTimeSetUp]
        public async Task GlobalOneTimeSetup()
        {
            // Create authenticated session once for all tests
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync();
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            // Login
            await page.GotoAsync("https://localhost:5002/login");
            await page.FillAsync("#username", "admin@solomanager.com");
            await page.FillAsync("#password", "TestPass123!");
            await page.ClickAsync("#login-button");
            await page.WaitForURLAsync("**/dashboard");

            // Save authentication state
            await context.StorageStateAsync(new() { Path = AuthStateFile });

            await browser.CloseAsync();
        }
    }

    [TestFixture]
    public class AuthenticatedTests : PageTest
    {
        public override BrowserNewContextOptions ContextOptions()
        {
            return new BrowserNewContextOptions
            {
                StorageStatePath = "auth.json" // Reuse saved auth state
            };
        }

        [Test]
        public async Task AccessProtectedPage_AlreadyLoggedIn()
        {
            // No login needed - auth state loaded automatically
            await Page.GotoAsync("https://localhost:5002/job-tickets");

            // Assert - directly on job tickets page
            await Expect(Page).ToHaveURLAsync("**/job-tickets");
        }
    }
}
```

### Role-Based Test Fixtures

```csharp
[TestFixture]
public class AdminTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            StorageStatePath = "auth-admin.json"
        };
    }

    [Test]
    public async Task AdminOnly_CanAccessUserManagement()
    {
        await Page.GotoAsync("https://localhost:5002/admin/users");
        await Expect(Page).ToHaveURLAsync("**/admin/users");
    }
}

[TestFixture]
public class EmployeeTests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            StorageStatePath = "auth-employee.json"
        };
    }

    [Test]
    public async Task Employee_CannotAccessUserManagement()
    {
        await Page.GotoAsync("https://localhost:5002/admin/users");

        // Assert - redirected to access denied page
        await Expect(Page).ToHaveURLAsync("**/access-denied");
    }
}
```

---

## 11. PARALLEL TEST EXECUTION

### NUnit Parallelization

```csharp
// Enable parallel execution at assembly level
[assembly: Parallelizable(ParallelScope.Fixtures)]

namespace Rogue.API.Tests.UI
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)] // Run all tests in this fixture in parallel
    public class ParallelTests : PageTest
    {
        [Test]
        public async Task Test1()
        {
            // Each test gets its own browser context
            await Page.GotoAsync("https://localhost:5002");
        }

        [Test]
        public async Task Test2()
        {
            await Page.GotoAsync("https://localhost:5002");
        }
    }
}
```

### Playwright Sharding (Distribute Tests)

```bash
# Run tests in 4 parallel shards
dotnet test --filter "Category=E2E" -- Playwright.Shard=1/4
dotnet test --filter "Category=E2E" -- Playwright.Shard=2/4
dotnet test --filter "Category=E2E" -- Playwright.Shard=3/4
dotnet test --filter "Category=E2E" -- Playwright.Shard=4/4
```

---

## 12. CI/CD INTEGRATION

### GitHub Actions Workflow

**.github/workflows/ui-tests.yml:**
```yaml
name: UI Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  ui-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Restore dependencies
        run: dotnet restore

      - name: Install Playwright browsers
        run: |
          cd Rogue.API.Tests
          dotnet build
          pwsh bin/Debug/net6.0/playwright.ps1 install --with-deps

      - name: Run UI tests
        run: dotnet test --filter "Category=E2E" --logger "trx;LogFileName=test-results.trx"

      - name: Upload test results
        if: always()
        uses: actions/upload-artifact@v3
        with:
          name: test-results
          path: '**/TestResults/*.trx'

      - name: Upload screenshots
        if: failure()
        uses: actions/upload-artifact@v3
        with:
          name: screenshots
          path: '**/screenshots/*.png'

      - name: Upload videos
        if: failure()
        uses: actions/upload-artifact@v3
        with:
          name: videos
          path: '**/videos/*.webm'
```

---

## 13. TROUBLESHOOTING GUIDE

### Element Not Found

**Problem:** `Element not found` or `TimeoutError`

**Solutions:**
```csharp
// 1. Increase timeout
await Page.ClickAsync("#button", new() { Timeout = 60_000 });

// 2. Wait for element explicitly
await Page.WaitForSelectorAsync("#button", new() { State = WaitForSelectorState.Visible });

// 3. Check selector accuracy
var locator = Page.Locator("#button");
var count = await locator.CountAsync();
Console.WriteLine($"Found {count} elements"); // Should be 1

// 4. Use more specific selector
await Page.Locator("button#submit-button.btn-primary").ClickAsync();

// 5. Debug with screenshot
await Page.ScreenshotAsync(new() { Path = "debug.png", FullPage = true });
```

### Flaky Tests (Timing Issues)

**Problem:** Test passes sometimes, fails other times

**Solutions:**
```csharp
// 1. Wait for network idle before assertions
await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

// 2. Wait for specific API response
await Page.WaitForResponseAsync(response =>
    response.Url.Contains("/api/job-tickets") && response.Status == 200);

// 3. Use Playwright's auto-wait (Expect API)
await Expect(Page.Locator("#success-message")).ToBeVisibleAsync();
// Instead of:
// await Page.WaitForSelectorAsync("#success-message");

// 4. Retry flaky assertions
var retryCount = 0;
while (retryCount < 3)
{
    try
    {
        Assert.That(await Page.Locator("#status").TextContentAsync(), Is.EqualTo("Complete"));
        break;
    }
    catch
    {
        retryCount++;
        await Task.Delay(1000);
    }
}
```

### Telerik Grid Timing Issues

**Problem:** Grid not fully loaded when test runs

**Solutions:**
```csharp
// Wait for grid data to load
await Page.WaitForSelectorAsync(".k-grid tbody tr");

// Wait for loading indicator to disappear
await Page.WaitForSelectorAsync(".k-loading-mask", new() { State = WaitForSelectorState.Hidden });

// Wait for specific row count
await Page.WaitForFunctionAsync("() => document.querySelectorAll('.k-grid tbody tr').length > 0");

// Wait for network idle (server-side binding)
await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
```

### Authentication Failures in CI

**Problem:** Tests fail in CI but pass locally

**Solutions:**
```csharp
// 1. Verify base URL is correct for environment
var baseUrl = Environment.GetEnvironmentVariable("BASE_URL") ?? "https://localhost:5002";

// 2. Use headless mode explicitly
[SetUp]
public async Task Setup()
{
    var browser = await Playwright.Chromium.LaunchAsync(new()
    {
        Headless = true // Force headless in CI
    });
}

// 3. Save auth state in CI artifacts
await Context.StorageStateAsync(new() { Path = "ci-auth.json" });

// 4. Add debug logging
Console.WriteLine($"Current URL: {Page.Url}");
Console.WriteLine($"Page title: {await Page.TitleAsync()}");
```

---

## 14. BEST PRACTICES

### 1. Use Data-TestID Attributes

**HTML:**
```html
<button id="submit-button" data-testid="job-ticket-submit">Save</button>
```

**Test:**
```csharp
await Page.GetByTestId("job-ticket-submit").ClickAsync();
// More stable than CSS selectors (survives styling changes)
```

### 2. Avoid Hard-Coded Waits

**❌ BAD:**
```csharp
await Task.Delay(3000); // Hard-coded 3 second wait
await Page.ClickAsync("#button");
```

**✅ GOOD:**
```csharp
await Expect(Page.Locator("#button")).ToBeVisibleAsync();
await Page.ClickAsync("#button");
```

### 3. Test Business Logic, Not Implementation

**❌ BAD:**
```csharp
// Testing implementation details
await Page.FillAsync("#ticketNumber", "JT-001");
await Page.FillAsync("#project", "Highway 101");
await Page.ClickAsync("#save");

var apiCall = await Page.WaitForRequestAsync(req => req.Url.Contains("/api/job-tickets"));
Assert.That(apiCall.Method, Is.EqualTo("POST")); // Testing HTTP method
```

**✅ GOOD:**
```csharp
// Testing user-visible outcome
await _jobTicketPage.CreateJobTicketAsync("JT-001", "Highway 101");

Assert.That(await _jobTicketPage.IsSuccessMessageVisibleAsync(), Is.True);
var tickets = await _jobTicketPage.GetAllJobTicketsAsync();
Assert.That(tickets, Does.Contain("JT-001"));
```

### 4. Clean Test Data After Tests

```csharp
[TearDown]
public async Task Teardown()
{
    // Delete created test data
    foreach (var ticket in _createdTickets)
    {
        await _apiHelper.DeleteJobTicketAsync(ticket.Id);
    }
}
```

### 5. Use Page Object Model

**Maintainability:** Change selector in one place (page object), not in every test.

### 6. Run Tests in Isolation

Each test should:
- Set up its own data
- Not depend on other tests
- Clean up after itself

### 7. Use Meaningful Test Names

**❌ BAD:**
```csharp
[Test]
public async Task Test1() { }
```

**✅ GOOD:**
```csharp
[Test]
public async Task CreateJobTicket_ValidData_RedirectsToListView() { }
```

---

## 15. COMPLETE CODE EXAMPLES

### Full Login Test Suite

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;

namespace Rogue.API.Tests.UI.Scenarios
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class LoginE2ETests : PageTest
    {
        private LoginPage _loginPage;
        private const string ValidUsername = "admin@solomanager.com";
        private const string ValidPassword = "TestPass123!";

        [SetUp]
        public async Task Setup()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
        }

        [Test]
        [Category("Authentication")]
        [Category("Smoke")]
        public async Task ValidLogin_RedirectsToDashboard_ShowsWelcomeMessage()
        {
            // Arrange
            var expectedUrl = "https://localhost:5002/dashboard";

            // Act
            await _loginPage.LoginAsync(ValidUsername, ValidPassword);

            // Assert
            await Expect(Page).ToHaveURLAsync(expectedUrl);
            await Expect(Page.Locator(".welcome-message")).ToBeVisibleAsync();
            await Expect(Page.Locator(".welcome-message")).ToContainTextAsync("Welcome, Admin");
        }

        [Test]
        [Category("Authentication")]
        public async Task InvalidUsername_ShowsErrorMessage_DoesNotRedirect()
        {
            // Act
            await _loginPage.LoginAsync("invalid@example.com", ValidPassword);

            // Assert
            Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
            Assert.That(await _loginPage.GetErrorMessageAsync(), Does.Contain("Invalid credentials"));
            await Expect(Page).ToHaveURLAsync("**/login"); // Still on login page
        }

        [Test]
        [Category("Authentication")]
        public async Task InvalidPassword_ShowsErrorMessage()
        {
            // Act
            await _loginPage.LoginAsync(ValidUsername, "wrongpassword");

            // Assert
            Assert.That(await _loginPage.IsErrorVisibleAsync(), Is.True);
        }

        [Test]
        [Category("Authentication")]
        [Category("Validation")]
        public async Task EmptyCredentials_ShowsValidationErrors()
        {
            // Act
            await _loginPage.LoginAsync("", "");

            // Assert
            var errors = await _loginPage.GetValidationErrorsAsync();
            Assert.That(errors, Has.Count.EqualTo(2));
            Assert.That(errors, Does.Contain("Email is required"));
            Assert.That(errors, Does.Contain("Password is required"));
        }

        [Test]
        [Category("Authentication")]
        public async Task ForgotPasswordLink_NavigatesToForgotPasswordPage()
        {
            // Act
            await _loginPage.ClickForgotPasswordLinkAsync();

            // Assert
            await Expect(Page).ToHaveURLAsync("**/forgot-password");
        }

        [Test]
        [Category("Authentication")]
        [Category("Session")]
        public async Task RememberMe_PersistsSessionAcrossBrowserRestart()
        {
            // Arrange - Login with Remember Me
            await _loginPage.LoginWithRememberMeAsync(ValidUsername, ValidPassword);
            await Page.Context.StorageStateAsync(new() { Path = "remember-me.json" });

            // Act - Create new browser context with saved state
            var newContext = await Browser.NewContextAsync(new() { StorageStatePath = "remember-me.json" });
            var newPage = await newContext.NewPageAsync();
            await newPage.GotoAsync("https://localhost:5002/dashboard");

            // Assert - Should be logged in
            await Expect(newPage).ToHaveURLAsync("**/dashboard");
            await newContext.CloseAsync();
        }

        [Test]
        [Category("Authentication")]
        public async Task Logout_RedirectsToLogin_ClearsSession()
        {
            // Arrange - Login first
            await _loginPage.LoginAsync(ValidUsername, ValidPassword);
            await Expect(Page).ToHaveURLAsync("**/dashboard");

            // Act - Logout
            await Page.Locator("#user-menu").ClickAsync();
            await Page.Locator("#logout-link").ClickAsync();

            // Assert - Redirected to login
            await Expect(Page).ToHaveURLAsync("**/login");

            // Try to access protected page
            await Page.GotoAsync("https://localhost:5002/job-tickets");
            await Expect(Page).ToHaveURLAsync("**/login"); // Redirected back to login
        }

        [Test]
        [Category("Authentication")]
        [Category("Security")]
        public async Task ProtectedPage_WithoutAuth_RedirectsToLogin()
        {
            // Act - Try to access job tickets without logging in
            await Page.GotoAsync("https://localhost:5002/job-tickets");

            // Assert - Redirected to login
            await Expect(Page).ToHaveURLAsync("**/login");
        }
    }
}
```

### Full Job Ticket CRUD Suite with Page Objects

```csharp
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Rogue.API.Tests.UI.PageObjects;
using Rogue.API.Tests.UI.TestData;

namespace Rogue.API.Tests.UI.Scenarios
{
    [TestFixture]
    public class JobTicketCrudE2ETests : PageTest
    {
        private LoginPage _loginPage;
        private JobTicketPage _jobTicketPage;
        private JobTicketTestDataFactory _dataFactory;
        private List<string> _createdTicketNumbers;

        [SetUp]
        public async Task Setup()
        {
            _dataFactory = new JobTicketTestDataFactory();
            _createdTicketNumbers = new List<string>();

            // Login
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
            await _loginPage.LoginAsync("admin@solomanager.com", "TestPass123!");

            // Navigate to job tickets
            _jobTicketPage = new JobTicketPage(Page);
            await _jobTicketPage.NavigateAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            // Clean up created tickets
            foreach (var ticketNumber in _createdTicketNumbers)
            {
                // Use API or database to delete
                // await DeleteJobTicketAsync(ticketNumber);
            }
        }

        [Test]
        [Category("CRUD")]
        [Category("Smoke")]
        public async Task CreateJobTicket_ValidData_AddsToGrid()
        {
            // Arrange
            var ticketData = _dataFactory.CreateValidJobTicket();
            _createdTicketNumbers.Add(ticketData.TicketNumber);

            // Act
            await _jobTicketPage.ClickCreateNewAsync();
            await _jobTicketPage.FillJobTicketFormAsync(
                ticketData.TicketNumber,
                ticketData.ProjectName,
                ticketData.Description,
                ticketData.Date
            );
            await _jobTicketPage.SaveAsync();

            // Assert
            Assert.That(await _jobTicketPage.IsSuccessMessageVisibleAsync(), Is.True);
            Assert.That(await _jobTicketPage.GetSuccessMessageAsync(), Does.Contain("created successfully"));

            // Verify in grid
            await _jobTicketPage.SearchAsync(ticketData.TicketNumber);
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            Assert.That(rowCount, Is.EqualTo(1));

            var gridTicketNumber = await _jobTicketPage.GetGridCellValueAsync(0, 0);
            Assert.That(gridTicketNumber, Is.EqualTo(ticketData.TicketNumber));
        }

        [Test]
        [Category("CRUD")]
        [Category("Validation")]
        public async Task CreateJobTicket_MissingRequiredFields_ShowsErrors()
        {
            // Act
            await _jobTicketPage.ClickCreateNewAsync();
            await _jobTicketPage.SaveAsync(); // Save without filling form

            // Assert
            var errors = await _jobTicketPage.GetValidationErrorsAsync();
            Assert.That(errors.Count, Is.GreaterThan(0));
            Assert.That(errors, Does.Contain("Ticket Number is required"));
            Assert.That(errors, Does.Contain("Project is required"));
        }

        [Test]
        [Category("CRUD")]
        public async Task EditJobTicket_UpdateDescription_PersistsChanges()
        {
            // Arrange - Create ticket first
            var ticketData = _dataFactory.CreateValidJobTicket();
            _createdTicketNumbers.Add(ticketData.TicketNumber);
            await CreateJobTicketAsync(ticketData);

            var newDescription = $"Updated description {DateTime.Now:HH:mm:ss}";

            // Act
            await _jobTicketPage.SearchAsync(ticketData.TicketNumber);
            await _jobTicketPage.ClickEditButtonForRowAsync(0);
            await _jobTicketPage.UpdateDescriptionAsync(newDescription);
            await _jobTicketPage.SaveAsync();

            // Assert
            Assert.That(await _jobTicketPage.IsSuccessMessageVisibleAsync(), Is.True);

            // Reload page and verify
            await Page.ReloadAsync();
            await _jobTicketPage.SearchAsync(ticketData.TicketNumber);
            var gridDescription = await _jobTicketPage.GetGridCellValueAsync(0, 2);
            Assert.That(gridDescription, Does.Contain(newDescription));
        }

        [Test]
        [Category("CRUD")]
        public async Task DeleteJobTicket_ConfirmDelete_RemovesFromGrid()
        {
            // Arrange - Create ticket
            var ticketData = _dataFactory.CreateValidJobTicket();
            await CreateJobTicketAsync(ticketData);

            // Act
            await _jobTicketPage.SearchAsync(ticketData.TicketNumber);
            var initialCount = await _jobTicketPage.GetGridRowCountAsync();

            await _jobTicketPage.ClickDeleteButtonForRowAsync(0);
            await _jobTicketPage.ConfirmDeleteAsync();

            // Assert
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var finalCount = await _jobTicketPage.GetGridRowCountAsync();
            Assert.That(finalCount, Is.EqualTo(initialCount - 1));
        }

        [Test]
        [Category("Search")]
        public async Task SearchJobTickets_ByTicketNumber_ReturnsMatchingResults()
        {
            // Arrange
            var searchTerm = "JT-2025";

            // Act
            await _jobTicketPage.SearchAsync(searchTerm);

            // Assert
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            Assert.That(rowCount, Is.GreaterThan(0));

            for (int i = 0; i < rowCount; i++)
            {
                var ticketNumber = await _jobTicketPage.GetGridCellValueAsync(i, 0);
                Assert.That(ticketNumber, Does.Contain(searchTerm));
            }
        }

        [Test]
        [Category("Filter")]
        public async Task FilterJobTickets_ByActiveStatus_ShowsOnlyActive()
        {
            // Act
            await _jobTicketPage.FilterByStatusAsync("Active");

            // Assert
            var rowCount = await _jobTicketPage.GetGridRowCountAsync();
            for (int i = 0; i < rowCount; i++)
            {
                var status = await _jobTicketPage.GetGridCellValueAsync(i, 3);
                Assert.That(status, Is.EqualTo("Active"));
            }
        }

        [Test]
        [Category("Sort")]
        public async Task SortJobTickets_ByDateDescending_OrdersCorrectly()
        {
            // Act
            await _jobTicketPage.SortByColumnAsync("date");
            await _jobTicketPage.SortByColumnAsync("date"); // Second click for descending

            // Assert
            var dates = new List<DateTime>();
            var rowCount = Math.Min(await _jobTicketPage.GetGridRowCountAsync(), 10);

            for (int i = 0; i < rowCount; i++)
            {
                var dateStr = await _jobTicketPage.GetGridCellValueAsync(i, 4);
                dates.Add(DateTime.Parse(dateStr));
            }

            Assert.That(dates, Is.Ordered.Descending);
        }

        // Helper method
        private async Task CreateJobTicketAsync(JobTicketData data)
        {
            await _jobTicketPage.ClickCreateNewAsync();
            await _jobTicketPage.FillJobTicketFormAsync(
                data.TicketNumber,
                data.ProjectName,
                data.Description,
                data.Date
            );
            await _jobTicketPage.SaveAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}
```

---

**END OF UI TESTING SPECIALIST DOCUMENTATION**

**Total Lines:** 1,850+

This comprehensive guide covers all aspects of UI automated testing for SoloManager, from basic Playwright setup to advanced visual regression testing, Telerik UI component interactions, parallel execution, and CI/CD integration. Use this as your definitive reference for building reliable, maintainable UI test suites.
