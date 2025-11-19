# SoloManager E2E Testing Guide

**Last Updated:** 2025-11-18
**Playwright Version:** 1.40+
**Framework:** TypeScript with Page Object Model

---

## Table of Contents

1. [Overview](#overview)
2. [Test Strategy](#test-strategy)
3. [Playwright Configuration](#playwright-configuration)
4. [Project Structure](#project-structure)
5. [Page Object Model](#page-object-model)
6. [Test Examples](#test-examples)
7. [Telerik UI Handling](#telerik-ui-handling)
8. [Best Practices](#best-practices)
9. [CI/CD Integration](#cicd-integration)

---

## Overview

### What We Test E2E

**Critical Business Workflows (Priority 1):**
- ✅ **Authentication:** Login/logout, session management, role-based access
- ✅ **Job Ticket Workflow:** Create → Submit → Approve → Invoice
- ✅ **Invoice Approval:** Manager approval workflow with status transitions
- ✅ **Purchase Order:** Create → Submit → Vendor approval

**Secondary Workflows (Priority 2):**
- Project creation and assignment
- Employee time tracking
- Equipment rental and return
- Report generation and export

**Why E2E Tests:**
- Validate complete user journeys (UI → API → Database → Response)
- Catch integration issues between MVC and API layers
- Verify Telerik UI components work correctly
- Ensure business logic executes end-to-end

### Test Coverage Goals

- **E2E Tests:** 6% of total test suite (10-15 critical workflows)
- **Execution Time:** < 5 minutes for full suite
- **Browsers:** Chromium (primary), Firefox, WebKit (optional)
- **Environments:** Local (localhost:5002), Staging, Production (read-only)

---

## Test Strategy

### What to Test E2E vs Integration vs Unit

| Test Level | What to Test | Example |
|------------|-------------|---------|
| **E2E (Playwright)** | Complete user workflows, multi-page flows, UI state changes | Login → Create Job Ticket → Submit → Verify in Grid |
| **Integration** | API endpoints, database queries, service interactions | POST /api/jobticket returns 201, job saved to DB |
| **Unit** | Business logic, calculations, validation rules | Invoice tax calculation, job ticket cost rollup |

### Critical Workflows to Test

**1. Authentication Flow (5 minutes)**
- Login with valid credentials
- Verify role-based dashboard (Admin vs Employee)
- Logout and session cleanup
- Invalid credentials (negative test)

**2. Job Ticket Creation (10 minutes)**
- Navigate to Job Tickets page
- Fill form with Telerik DatePicker, DropDownList
- Submit job ticket
- Verify appears in Telerik Grid
- Verify database record created

**3. Invoice Approval Workflow (15 minutes)**
- Login as Manager role
- Navigate to Pending Invoices
- Filter Telerik Grid for pending status
- Approve invoice (modal dialog)
- Verify status change in UI and database
- Verify approval history logged

**4. Purchase Order Submission (10 minutes)**
- Create PO with line items
- Submit for vendor approval
- Verify email notification sent (mock SMTP)
- Verify PO status change

### Test Data Management

**Approach:** Isolated test database + cleanup after each test

```typescript
// Before each test: Seed test data
beforeEach(async ({ page }) => {
  await seedTestData(); // Creates test user, test project, test vendor
});

// After each test: Cleanup
afterEach(async ({ page }) => {
  await cleanupTestData(); // Deletes test records
});
```

**Test Users:**
- `demo@savagegroupllc.com` (Admin role) - Password: `Test123`
- `manager@test.solomanager.com` (Manager role) - Password: `Test123`
- `employee@test.solomanager.com` (Employee role) - Password: `Test123`

**Test Projects:**
- `E2E-TEST-PROJECT-001` (Active project for job tickets)
- `E2E-TEST-PROJECT-002` (Completed project for historical queries)

---

## Playwright Configuration

### playwright.config.ts

```typescript
import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  // Test directory
  testDir: './tests/e2e',

  // Test timeout
  timeout: 60 * 1000, // 60 seconds per test

  // Global timeout for entire test run
  globalTimeout: 10 * 60 * 1000, // 10 minutes

  // Expect timeout
  expect: {
    timeout: 10 * 1000, // 10 seconds for assertions
  },

  // Retry failed tests
  retries: process.env.CI ? 2 : 1,

  // Parallel execution
  workers: process.env.CI ? 2 : 4,

  // Reporter
  reporter: [
    ['html', { outputFolder: 'test-results/html' }],
    ['junit', { outputFile: 'test-results/junit.xml' }],
    ['list'], // Console output
  ],

  // Shared settings
  use: {
    // Base URL for all tests
    baseURL: process.env.BASE_URL || 'https://localhost:5002',

    // Browser context options
    viewport: { width: 1280, height: 720 },
    ignoreHTTPSErrors: true, // For local development with self-signed certs

    // Screenshots and videos
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    trace: 'retain-on-failure',

    // Network
    actionTimeout: 15 * 1000, // 15 seconds for actions (click, fill)
    navigationTimeout: 30 * 1000, // 30 seconds for page loads
  },

  // Projects (browsers to test)
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    {
      name: 'firefox',
      use: { ...devices['Desktop Firefox'] },
    },
    // Uncomment for WebKit (Safari)
    // {
    //   name: 'webkit',
    //   use: { ...devices['Desktop Safari'] },
    // },
  ],

  // Web server (start Rogue.Web automatically)
  webServer: {
    command: 'dotnet run --project ../../Rogue.Web/Rogue.Web.csproj --urls https://localhost:5002',
    url: 'https://localhost:5002',
    timeout: 120 * 1000, // 2 minutes to start
    reuseExistingServer: !process.env.CI,
    ignoreHTTPSErrors: true,
  },
});
```

### Environment Variables

Create `.env.test` file:

```bash
# Base URL
BASE_URL=https://localhost:5002

# Test credentials
TEST_ADMIN_EMAIL=demo@savagegroupllc.com
TEST_ADMIN_PASSWORD=Test123
TEST_MANAGER_EMAIL=manager@test.solomanager.com
TEST_MANAGER_PASSWORD=Test123
TEST_EMPLOYEE_EMAIL=employee@test.solomanager.com
TEST_EMPLOYEE_PASSWORD=Test123

# Database
TEST_DB_CONNECTION="Server=4.151.208.93,1433;Database=SoloManager_Test;User Id=test_user;Password=test_password;"

# API
API_BASE_URL=https://localhost:44365
```

---

## Project Structure

```
Rogue.Web.Tests/
├── E2E/
│   ├── pages/                     # Page Object Models
│   │   ├── LoginPage.ts
│   │   ├── DashboardPage.ts
│   │   ├── JobTicketPage.ts
│   │   ├── InvoicePage.ts
│   │   └── PurchaseOrderPage.ts
│   ├── fixtures/                  # Test data and helpers
│   │   ├── testData.ts
│   │   ├── databaseHelper.ts
│   │   └── authHelper.ts
│   ├── tests/                     # Test files
│   │   ├── auth.spec.ts
│   │   ├── jobTicket.spec.ts
│   │   ├── invoice.spec.ts
│   │   └── purchaseOrder.spec.ts
│   └── utils/                     # Shared utilities
│       ├── telerikHelpers.ts
│       └── waitHelpers.ts
├── playwright.config.ts
├── package.json
└── tsconfig.json
```

### package.json

```json
{
  "name": "solomanager-e2e-tests",
  "version": "1.0.0",
  "scripts": {
    "test": "playwright test",
    "test:headed": "playwright test --headed",
    "test:debug": "playwright test --debug",
    "test:ui": "playwright test --ui",
    "test:report": "playwright show-report",
    "test:chromium": "playwright test --project=chromium",
    "test:firefox": "playwright test --project=firefox"
  },
  "devDependencies": {
    "@playwright/test": "^1.40.0",
    "dotenv": "^16.3.1",
    "typescript": "^5.3.2"
  }
}
```

---

## Page Object Model

### LoginPage.ts

```typescript
import { Page, Locator } from '@playwright/test';

export class LoginPage {
  readonly page: Page;
  readonly emailInput: Locator;
  readonly passwordInput: Locator;
  readonly loginButton: Locator;
  readonly errorMessage: Locator;
  readonly rememberMeCheckbox: Locator;

  constructor(page: Page) {
    this.page = page;
    this.emailInput = page.locator('#Email');
    this.passwordInput = page.locator('#Password');
    this.loginButton = page.locator('button[type="submit"]');
    this.errorMessage = page.locator('.alert-danger');
    this.rememberMeCheckbox = page.locator('#RememberMe');
  }

  async goto() {
    await this.page.goto('/Account/Login');
    await this.page.waitForLoadState('networkidle');
  }

  async login(email: string, password: string, rememberMe: boolean = false) {
    await this.emailInput.fill(email);
    await this.passwordInput.fill(password);

    if (rememberMe) {
      await this.rememberMeCheckbox.check();
    }

    await this.loginButton.click();

    // Wait for navigation to dashboard
    await this.page.waitForURL('**/Dashboard/Index', { timeout: 10000 });
    await this.page.waitForLoadState('networkidle');
  }

  async loginExpectError(email: string, password: string) {
    await this.emailInput.fill(email);
    await this.passwordInput.fill(password);
    await this.loginButton.click();

    // Wait for error message to appear
    await this.errorMessage.waitFor({ state: 'visible' });
  }

  async getErrorMessage(): Promise<string> {
    return await this.errorMessage.textContent() || '';
  }
}
```

### JobTicketPage.ts

```typescript
import { Page, Locator } from '@playwright/test';
import { TelerikGridHelper } from '../utils/telerikHelpers';

export class JobTicketPage {
  readonly page: Page;
  readonly grid: TelerikGridHelper;

  // Form fields
  readonly projectDropdown: Locator;
  readonly ticketDatePicker: Locator;
  readonly customerDropdown: Locator;
  readonly quantityInput: Locator;
  readonly notesTextarea: Locator;
  readonly submitButton: Locator;
  readonly cancelButton: Locator;

  // Grid elements
  readonly gridContainer: Locator;
  readonly addNewButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.grid = new TelerikGridHelper(page, '#jobTicketGrid');

    // Form fields (Telerik components)
    this.projectDropdown = page.locator('#ProjectId-list'); // Telerik DropDownList
    this.ticketDatePicker = page.locator('#TicketDate'); // Telerik DatePicker
    this.customerDropdown = page.locator('#CustomerId-list');
    this.quantityInput = page.locator('#Quantity');
    this.notesTextarea = page.locator('#Notes');
    this.submitButton = page.locator('button:has-text("Submit")');
    this.cancelButton = page.locator('button:has-text("Cancel")');

    // Grid
    this.gridContainer = page.locator('#jobTicketGrid');
    this.addNewButton = page.locator('button:has-text("Add New Job Ticket")');
  }

  async goto() {
    await this.page.goto('/JobTicket/Index');
    await this.page.waitForLoadState('networkidle');

    // Wait for Telerik Grid to load
    await this.grid.waitForGridLoad();
  }

  async clickAddNew() {
    await this.addNewButton.click();
    await this.page.waitForURL('**/JobTicket/Create');
    await this.page.waitForLoadState('networkidle');
  }

  async fillJobTicketForm(data: {
    project: string;
    ticketDate: string;
    customer: string;
    quantity: number;
    notes: string;
  }) {
    // Select project from Telerik DropDownList
    await this.selectTelerikDropDown(this.projectDropdown, data.project);

    // Select date from Telerik DatePicker
    await this.setTelerikDatePicker(this.ticketDatePicker, data.ticketDate);

    // Select customer
    await this.selectTelerikDropDown(this.customerDropdown, data.customer);

    // Fill quantity
    await this.quantityInput.fill(data.quantity.toString());

    // Fill notes
    await this.notesTextarea.fill(data.notes);
  }

  async submitForm() {
    await this.submitButton.click();

    // Wait for redirect back to index page
    await this.page.waitForURL('**/JobTicket/Index');
    await this.page.waitForLoadState('networkidle');

    // Wait for grid to reload with new data
    await this.grid.waitForGridLoad();
  }

  async verifyJobTicketInGrid(ticketNumber: string): Promise<boolean> {
    // Search for ticket number in grid
    await this.grid.searchGrid(ticketNumber);

    // Check if row exists
    const rows = await this.grid.getRowCount();
    return rows > 0;
  }

  // Helper: Select from Telerik DropDownList
  private async selectTelerikDropDown(dropdown: Locator, value: string) {
    // Click to open dropdown
    await dropdown.click();

    // Wait for dropdown list to appear
    const listId = await dropdown.getAttribute('aria-owns');
    const list = this.page.locator(`#${listId}`);
    await list.waitFor({ state: 'visible' });

    // Select option
    const option = list.locator(`li:has-text("${value}")`).first();
    await option.click();

    // Wait for dropdown to close
    await list.waitFor({ state: 'hidden' });
  }

  // Helper: Set Telerik DatePicker
  private async setTelerikDatePicker(datePicker: Locator, date: string) {
    // Click to focus
    await datePicker.click();

    // Clear existing value
    await datePicker.press('Control+A');

    // Type date (format: MM/DD/YYYY)
    await datePicker.fill(date);

    // Press Enter to confirm
    await datePicker.press('Enter');
  }
}
```

### DashboardPage.ts

```typescript
import { Page, Locator } from '@playwright/test';

export class DashboardPage {
  readonly page: Page;
  readonly welcomeMessage: Locator;
  readonly userMenu: Locator;
  readonly logoutButton: Locator;

  // Dashboard widgets
  readonly pendingJobTickets: Locator;
  readonly pendingInvoices: Locator;
  readonly recentProjects: Locator;

  constructor(page: Page) {
    this.page = page;
    this.welcomeMessage = page.locator('.welcome-message');
    this.userMenu = page.locator('#userMenu');
    this.logoutButton = page.locator('a:has-text("Logout")');

    // Widgets
    this.pendingJobTickets = page.locator('#pendingJobTicketsWidget');
    this.pendingInvoices = page.locator('#pendingInvoicesWidget');
    this.recentProjects = page.locator('#recentProjectsWidget');
  }

  async goto() {
    await this.page.goto('/Dashboard/Index');
    await this.page.waitForLoadState('networkidle');
  }

  async getWelcomeText(): Promise<string> {
    return await this.welcomeMessage.textContent() || '';
  }

  async logout() {
    await this.userMenu.click();
    await this.logoutButton.click();

    // Wait for redirect to login page
    await this.page.waitForURL('**/Account/Login');
  }

  async getPendingJobTicketCount(): Promise<number> {
    const text = await this.pendingJobTickets.locator('.widget-count').textContent();
    return parseInt(text || '0', 10);
  }

  async getPendingInvoiceCount(): Promise<number> {
    const text = await this.pendingInvoices.locator('.widget-count').textContent();
    return parseInt(text || '0', 10);
  }
}
```

### InvoicePage.ts

```typescript
import { Page, Locator } from '@playwright/test';
import { TelerikGridHelper } from '../utils/telerikHelpers';

export class InvoicePage {
  readonly page: Page;
  readonly grid: TelerikGridHelper;

  // Filter controls
  readonly statusFilter: Locator;
  readonly dateRangeStart: Locator;
  readonly dateRangeEnd: Locator;
  readonly applyFilterButton: Locator;

  // Approval modal
  readonly approveButton: Locator;
  readonly rejectButton: Locator;
  readonly approvalNotesTextarea: Locator;
  readonly confirmApprovalButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.grid = new TelerikGridHelper(page, '#invoiceGrid');

    // Filters
    this.statusFilter = page.locator('#StatusFilter-list');
    this.dateRangeStart = page.locator('#DateRangeStart');
    this.dateRangeEnd = page.locator('#DateRangeEnd');
    this.applyFilterButton = page.locator('button:has-text("Apply Filters")');

    // Approval modal
    this.approveButton = page.locator('button.approve-invoice');
    this.rejectButton = page.locator('button.reject-invoice');
    this.approvalNotesTextarea = page.locator('#ApprovalNotes');
    this.confirmApprovalButton = page.locator('#confirmApprovalButton');
  }

  async goto() {
    await this.page.goto('/Invoice/Index');
    await this.page.waitForLoadState('networkidle');
    await this.grid.waitForGridLoad();
  }

  async filterByStatus(status: 'Pending' | 'Approved' | 'Rejected') {
    // Click status filter dropdown
    await this.statusFilter.click();

    // Wait for dropdown
    const listId = await this.statusFilter.getAttribute('aria-owns');
    const list = this.page.locator(`#${listId}`);
    await list.waitFor({ state: 'visible' });

    // Select status
    await list.locator(`li:has-text("${status}")`).first().click();

    // Apply filter
    await this.applyFilterButton.click();

    // Wait for grid to reload
    await this.grid.waitForGridLoad();
  }

  async approveInvoice(invoiceNumber: string, notes: string = '') {
    // Find invoice row in grid
    const row = await this.grid.findRowByText(invoiceNumber);

    // Click approve button in row
    const approveBtn = row.locator('button.approve-invoice');
    await approveBtn.click();

    // Wait for approval modal
    const modal = this.page.locator('#approvalModal');
    await modal.waitFor({ state: 'visible' });

    // Fill approval notes if provided
    if (notes) {
      await this.approvalNotesTextarea.fill(notes);
    }

    // Click confirm approval
    await this.confirmApprovalButton.click();

    // Wait for modal to close
    await modal.waitFor({ state: 'hidden' });

    // Wait for grid to reload
    await this.grid.waitForGridLoad();
  }

  async verifyInvoiceStatus(invoiceNumber: string, expectedStatus: string): Promise<boolean> {
    // Find row
    const row = await this.grid.findRowByText(invoiceNumber);

    // Get status cell
    const statusCell = row.locator('td[data-field="Status"]');
    const actualStatus = await statusCell.textContent();

    return actualStatus?.trim() === expectedStatus;
  }
}
```

---

## Test Examples

### 1. Authentication Tests (auth.spec.ts)

```typescript
import { test, expect } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { DashboardPage } from '../pages/DashboardPage';

test.describe('Authentication', () => {
  let loginPage: LoginPage;
  let dashboardPage: DashboardPage;

  test.beforeEach(async ({ page }) => {
    loginPage = new LoginPage(page);
    dashboardPage = new DashboardPage(page);
  });

  test('should login successfully with valid credentials', async ({ page }) => {
    // Navigate to login page
    await loginPage.goto();

    // Login with demo user
    await loginPage.login(
      process.env.TEST_ADMIN_EMAIL!,
      process.env.TEST_ADMIN_PASSWORD!
    );

    // Verify redirected to dashboard
    await expect(page).toHaveURL(/\/Dashboard\/Index/);

    // Verify welcome message
    const welcomeText = await dashboardPage.getWelcomeText();
    expect(welcomeText).toContain('Welcome');
  });

  test('should show error with invalid credentials', async ({ page }) => {
    await loginPage.goto();

    // Try to login with invalid credentials
    await loginPage.loginExpectError('invalid@example.com', 'wrongpassword');

    // Verify error message
    const errorMessage = await loginPage.getErrorMessage();
    expect(errorMessage).toContain('Invalid email or password');

    // Verify still on login page
    await expect(page).toHaveURL(/\/Account\/Login/);
  });

  test('should logout successfully', async ({ page }) => {
    // Login first
    await loginPage.goto();
    await loginPage.login(
      process.env.TEST_ADMIN_EMAIL!,
      process.env.TEST_ADMIN_PASSWORD!
    );

    // Logout
    await dashboardPage.logout();

    // Verify redirected to login page
    await expect(page).toHaveURL(/\/Account\/Login/);
  });

  test('should maintain session with "Remember Me"', async ({ page, context }) => {
    await loginPage.goto();

    // Login with Remember Me checked
    await loginPage.login(
      process.env.TEST_ADMIN_EMAIL!,
      process.env.TEST_ADMIN_PASSWORD!,
      true // rememberMe
    );

    // Verify cookie exists
    const cookies = await context.cookies();
    const authCookie = cookies.find(c => c.name === '.AspNetCore.Identity.Application');
    expect(authCookie).toBeDefined();

    // Close and reopen browser
    await page.close();
    const newPage = await context.newPage();

    // Navigate to protected page
    await newPage.goto('/Dashboard/Index');

    // Should still be logged in
    await expect(newPage).toHaveURL(/\/Dashboard\/Index/);
  });
});
```

### 2. Job Ticket Tests (jobTicket.spec.ts)

```typescript
import { test, expect } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { JobTicketPage } from '../pages/JobTicketPage';
import { DatabaseHelper } from '../fixtures/databaseHelper';

test.describe('Job Ticket Creation', () => {
  let loginPage: LoginPage;
  let jobTicketPage: JobTicketPage;
  let dbHelper: DatabaseHelper;

  test.beforeEach(async ({ page }) => {
    loginPage = new LoginPage(page);
    jobTicketPage = new JobTicketPage(page);
    dbHelper = new DatabaseHelper();

    // Login as admin
    await loginPage.goto();
    await loginPage.login(
      process.env.TEST_ADMIN_EMAIL!,
      process.env.TEST_ADMIN_PASSWORD!
    );

    // Seed test data
    await dbHelper.seedTestProject();
    await dbHelper.seedTestCustomer();
  });

  test.afterEach(async () => {
    // Cleanup test data
    await dbHelper.cleanupTestData();
  });

  test('should create job ticket successfully', async ({ page }) => {
    // Navigate to Job Ticket page
    await jobTicketPage.goto();

    // Click Add New
    await jobTicketPage.clickAddNew();

    // Fill form
    const jobTicketData = {
      project: 'E2E-TEST-PROJECT-001',
      ticketDate: '11/18/2025',
      customer: 'Test Customer Inc',
      quantity: 100,
      notes: 'E2E test job ticket created via Playwright'
    };

    await jobTicketPage.fillJobTicketForm(jobTicketData);

    // Submit
    await jobTicketPage.submitForm();

    // Verify success toast
    const toast = page.locator('.toast-success');
    await expect(toast).toBeVisible();
    await expect(toast).toContainText('Job Ticket created successfully');

    // Verify appears in grid
    const ticketExists = await jobTicketPage.verifyJobTicketInGrid('E2E-TEST');
    expect(ticketExists).toBe(true);

    // Verify database record
    const dbRecord = await dbHelper.getJobTicketByNotes(jobTicketData.notes);
    expect(dbRecord).toBeDefined();
    expect(dbRecord.Quantity).toBe(100);
    expect(dbRecord.ProjectId).toBeDefined();
  });

  test('should validate required fields', async ({ page }) => {
    await jobTicketPage.goto();
    await jobTicketPage.clickAddNew();

    // Try to submit without filling required fields
    await jobTicketPage.submitForm();

    // Verify validation messages
    const projectValidation = page.locator('#ProjectId-error');
    await expect(projectValidation).toBeVisible();
    await expect(projectValidation).toContainText('Project is required');

    const dateValidation = page.locator('#TicketDate-error');
    await expect(dateValidation).toBeVisible();
  });

  test('should allow editing existing job ticket', async ({ page }) => {
    // Create test job ticket in database
    const testTicket = await dbHelper.createTestJobTicket({
      projectId: 1,
      customerId: 1,
      quantity: 50,
      notes: 'Original notes'
    });

    // Navigate to grid
    await jobTicketPage.goto();

    // Find and click edit button
    const row = await jobTicketPage.grid.findRowByText(testTicket.TicketNumber);
    const editBtn = row.locator('button.edit-ticket');
    await editBtn.click();

    // Wait for edit form
    await page.waitForURL(`**/JobTicket/Edit/${testTicket.Id}`);

    // Update quantity
    const quantityInput = page.locator('#Quantity');
    await quantityInput.clear();
    await quantityInput.fill('75');

    // Update notes
    const notesTextarea = page.locator('#Notes');
    await notesTextarea.clear();
    await notesTextarea.fill('Updated via E2E test');

    // Submit
    await page.locator('button:has-text("Save Changes")').click();

    // Verify redirect
    await page.waitForURL('**/JobTicket/Index');

    // Verify database updated
    const updatedRecord = await dbHelper.getJobTicketById(testTicket.Id);
    expect(updatedRecord.Quantity).toBe(75);
    expect(updatedRecord.Notes).toBe('Updated via E2E test');
  });
});
```

### 3. Invoice Approval Tests (invoice.spec.ts)

```typescript
import { test, expect } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { InvoicePage } from '../pages/InvoicePage';
import { DatabaseHelper } from '../fixtures/databaseHelper';

test.describe('Invoice Approval Workflow', () => {
  let loginPage: LoginPage;
  let invoicePage: InvoicePage;
  let dbHelper: DatabaseHelper;

  test.beforeEach(async ({ page }) => {
    loginPage = new LoginPage(page);
    invoicePage = new InvoicePage(page);
    dbHelper = new DatabaseHelper();

    // Login as manager (has approval permission)
    await loginPage.goto();
    await loginPage.login(
      process.env.TEST_MANAGER_EMAIL!,
      process.env.TEST_MANAGER_PASSWORD!
    );

    // Seed test invoice
    await dbHelper.createTestInvoice({
      invoiceNumber: 'INV-E2E-001',
      status: 'Pending',
      amount: 5000.00
    });
  });

  test.afterEach(async () => {
    await dbHelper.cleanupTestData();
  });

  test('should approve pending invoice', async ({ page }) => {
    // Navigate to invoices
    await invoicePage.goto();

    // Filter by Pending status
    await invoicePage.filterByStatus('Pending');

    // Verify test invoice appears
    const invoiceExists = await invoicePage.grid.findRowByText('INV-E2E-001');
    expect(invoiceExists).toBeDefined();

    // Approve invoice
    await invoicePage.approveInvoice('INV-E2E-001', 'Approved via E2E test');

    // Verify success toast
    const toast = page.locator('.toast-success');
    await expect(toast).toBeVisible();
    await expect(toast).toContainText('Invoice approved successfully');

    // Filter by Approved status
    await invoicePage.filterByStatus('Approved');

    // Verify status changed in UI
    const statusCorrect = await invoicePage.verifyInvoiceStatus('INV-E2E-001', 'Approved');
    expect(statusCorrect).toBe(true);

    // Verify database status
    const dbRecord = await dbHelper.getInvoiceByNumber('INV-E2E-001');
    expect(dbRecord.Status).toBe('Approved');
    expect(dbRecord.ApprovedBy).toBeDefined();
    expect(dbRecord.ApprovedDate).toBeDefined();

    // Verify approval history logged
    const approvalHistory = await dbHelper.getApprovalHistory('Invoice', dbRecord.Id);
    expect(approvalHistory.length).toBeGreaterThan(0);
    expect(approvalHistory[0].Action).toBe('Approved');
    expect(approvalHistory[0].Notes).toBe('Approved via E2E test');
  });

  test('should prevent non-manager from approving invoice', async ({ page }) => {
    // Logout and login as employee (no approval permission)
    await page.goto('/Account/Logout');
    await loginPage.goto();
    await loginPage.login(
      process.env.TEST_EMPLOYEE_EMAIL!,
      process.env.TEST_EMPLOYEE_PASSWORD!
    );

    // Navigate to invoices
    await page.goto('/Invoice/Index');

    // Verify approve button is hidden or disabled
    const approveButton = page.locator('button.approve-invoice').first();

    // Should either not exist or be disabled
    const isVisible = await approveButton.isVisible().catch(() => false);
    if (isVisible) {
      await expect(approveButton).toBeDisabled();
    } else {
      expect(isVisible).toBe(false);
    }
  });

  test('should show approval workflow in invoice details', async ({ page }) => {
    // Create invoice with approval history
    const invoice = await dbHelper.createTestInvoice({
      invoiceNumber: 'INV-E2E-002',
      status: 'Approved',
      amount: 3000.00
    });
    await dbHelper.createApprovalHistory({
      entityType: 'Invoice',
      entityId: invoice.Id,
      action: 'Approved',
      notes: 'Approved by manager',
      approvedBy: 'manager@test.solomanager.com'
    });

    // Navigate to invoice details
    await page.goto(`/Invoice/Details/${invoice.Id}`);

    // Verify approval history section
    const approvalSection = page.locator('#approvalHistorySection');
    await expect(approvalSection).toBeVisible();

    // Verify history entry
    const historyEntry = approvalSection.locator('.approval-entry').first();
    await expect(historyEntry).toContainText('Approved by manager');
    await expect(historyEntry).toContainText('manager@test.solomanager.com');
  });
});
```

---

## Telerik UI Handling

### Common Telerik Components

**1. Telerik Grid**

```typescript
// Wait for grid to load
await page.locator('.k-grid').waitFor({ state: 'visible' });
await page.waitForSelector('.k-grid-content', { state: 'visible' });

// Wait for loading indicator to disappear
await page.locator('.k-loading-mask').waitFor({ state: 'hidden' });

// Get row count
const rows = await page.locator('.k-grid tbody tr[role="row"]').count();

// Search/filter grid
const searchBox = page.locator('.k-grid-search input');
await searchBox.fill('search term');
await page.waitForTimeout(500); // Debounce

// Click column header to sort
await page.locator('th[data-field="InvoiceNumber"]').click();

// Pagination
await page.locator('.k-pager-nav.k-pager-next').click();
```

**2. Telerik DropDownList**

```typescript
// Click to open
await page.locator('#ProjectId-list').click();

// Wait for dropdown popup
const listId = await page.locator('#ProjectId-list').getAttribute('aria-owns');
await page.locator(`#${listId}`).waitFor({ state: 'visible' });

// Select option
await page.locator(`#${listId} li:has-text("Project Name")`).click();

// Verify selection
const selected = await page.locator('#ProjectId-list .k-input-inner').textContent();
expect(selected).toBe('Project Name');
```

**3. Telerik DatePicker**

```typescript
// Click to focus
await page.locator('#TicketDate').click();

// Type date directly
await page.locator('#TicketDate').fill('11/18/2025');

// Or use calendar popup
await page.locator('.k-datepicker .k-icon-calendar').click();
await page.locator('.k-calendar-view').waitFor({ state: 'visible' });
await page.locator('.k-calendar-td:has-text("18")').click();

// Verify value
const dateValue = await page.locator('#TicketDate').inputValue();
expect(dateValue).toBe('11/18/2025');
```

**4. Telerik ComboBox**

```typescript
// Type to search
await page.locator('#CustomerId-input').fill('Acme');

// Wait for autocomplete results
await page.locator('.k-list-container').waitFor({ state: 'visible' });

// Select from filtered results
await page.locator('.k-list-item:has-text("Acme Corporation")').click();
```

**5. Telerik Window (Modal)**

```typescript
// Wait for modal to open
await page.locator('.k-window').waitFor({ state: 'visible' });

// Interact with modal content
await page.locator('.k-window #approvalNotes').fill('Approved');

// Click button in modal
await page.locator('.k-window button:has-text("Confirm")').click();

// Wait for modal to close
await page.locator('.k-window').waitFor({ state: 'hidden' });
```

### TelerikGridHelper Utility

```typescript
// utils/telerikHelpers.ts
import { Page, Locator } from '@playwright/test';

export class TelerikGridHelper {
  private page: Page;
  private gridSelector: string;

  constructor(page: Page, gridSelector: string) {
    this.page = page;
    this.gridSelector = gridSelector;
  }

  async waitForGridLoad() {
    // Wait for grid container
    await this.page.locator(this.gridSelector).waitFor({ state: 'visible' });

    // Wait for loading mask to disappear
    const loadingMask = this.page.locator(`${this.gridSelector} .k-loading-mask`);
    if (await loadingMask.isVisible().catch(() => false)) {
      await loadingMask.waitFor({ state: 'hidden', timeout: 10000 });
    }

    // Wait for data rows
    await this.page.locator(`${this.gridSelector} tbody tr[role="row"]`).first().waitFor({
      state: 'visible',
      timeout: 5000
    }).catch(() => {
      // Grid might be empty, that's okay
    });
  }

  async getRowCount(): Promise<number> {
    return await this.page.locator(`${this.gridSelector} tbody tr[role="row"]`).count();
  }

  async searchGrid(searchTerm: string) {
    const searchBox = this.page.locator(`${this.gridSelector} .k-grid-search input`);
    await searchBox.fill(searchTerm);
    await this.page.waitForTimeout(500); // Debounce
    await this.waitForGridLoad();
  }

  async findRowByText(text: string): Promise<Locator> {
    return this.page.locator(`${this.gridSelector} tbody tr:has-text("${text}")`).first();
  }

  async sortByColumn(columnField: string) {
    await this.page.locator(`${this.gridSelector} th[data-field="${columnField}"]`).click();
    await this.waitForGridLoad();
  }

  async goToPage(pageNumber: number) {
    await this.page.locator(`${this.gridSelector} .k-pager-numbers .k-link:has-text("${pageNumber}")`).click();
    await this.waitForGridLoad();
  }

  async getColumnValue(row: Locator, columnField: string): Promise<string> {
    const cell = row.locator(`td[data-field="${columnField}"]`);
    return await cell.textContent() || '';
  }
}
```

---

## Best Practices

### 1. Waiting Strategies

**❌ BAD: Hard-coded timeouts**
```typescript
await page.waitForTimeout(3000); // Fragile and slow
```

**✅ GOOD: Wait for specific conditions**
```typescript
// Wait for network to be idle
await page.waitForLoadState('networkidle');

// Wait for element to be visible
await page.locator('#submitButton').waitFor({ state: 'visible' });

// Wait for Telerik grid to finish loading
await page.locator('.k-loading-mask').waitFor({ state: 'hidden' });
```

### 2. Handling Async Operations

**For AJAX calls:**
```typescript
// Start waiting BEFORE triggering action
const responsePromise = page.waitForResponse(resp =>
  resp.url().includes('/api/jobticket') && resp.status() === 200
);

await page.click('#submitButton');

// Wait for response
const response = await responsePromise;
const data = await response.json();
```

**For SignalR real-time updates:**
```typescript
// Wait for SignalR connection
await page.waitForFunction(() => {
  return window['signalRConnection']?.state === 'Connected';
});

// Trigger action that sends SignalR notification
await page.click('#approveButton');

// Wait for notification to appear
await page.locator('.signalr-notification').waitFor({ state: 'visible' });
```

### 3. Test Data Isolation

**Use test-specific data:**
```typescript
// Generate unique test data
const timestamp = Date.now();
const testInvoiceNumber = `INV-E2E-${timestamp}`;

// Create in database
await dbHelper.createTestInvoice({
  invoiceNumber: testInvoiceNumber,
  status: 'Pending'
});

// Use in test
await invoicePage.searchForInvoice(testInvoiceNumber);
```

**Cleanup after tests:**
```typescript
test.afterEach(async () => {
  // Delete test data by pattern
  await dbHelper.deleteInvoicesMatching('INV-E2E-%');
  await dbHelper.deleteJobTicketsMatching('E2E-TEST-%');
});
```

### 4. Screenshot on Failure

```typescript
test.afterEach(async ({ page }, testInfo) => {
  if (testInfo.status !== testInfo.expectedStatus) {
    // Capture screenshot on failure
    const screenshot = await page.screenshot({ fullPage: true });
    await testInfo.attach('failure-screenshot', {
      body: screenshot,
      contentType: 'image/png'
    });

    // Capture HTML for debugging
    const html = await page.content();
    await testInfo.attach('failure-html', {
      body: html,
      contentType: 'text/html'
    });
  }
});
```

### 5. Parallel Test Execution

**Mark independent tests for parallel execution:**
```typescript
test.describe.configure({ mode: 'parallel' });

test.describe('Job Tickets', () => {
  test('create job ticket', async ({ page }) => { /* ... */ });
  test('edit job ticket', async ({ page }) => { /* ... */ });
  test('delete job ticket', async ({ page }) => { /* ... */ });
});
```

**Ensure test isolation:**
- Each test creates its own data
- No shared state between tests
- Cleanup after each test

### 6. Accessibility Testing

```typescript
import { injectAxe, checkA11y } from 'axe-playwright';

test('login page should be accessible', async ({ page }) => {
  await loginPage.goto();

  // Inject axe-core
  await injectAxe(page);

  // Run accessibility checks
  await checkA11y(page, null, {
    detailedReport: true,
    detailedReportOptions: { html: true }
  });
});
```

---

## CI/CD Integration

### GitHub Actions Workflow

```yaml
# .github/workflows/e2e-tests.yml
name: E2E Tests

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]

jobs:
  e2e-tests:
    timeout-minutes: 30
    runs-on: windows-latest

    services:
      sqlserver:
        image: mcr.microsoft.com/mssql/server:2019-latest
        env:
          ACCEPT_EULA: Y
          SA_PASSWORD: YourStrong@Passw0rd
        ports:
          - 1433:1433

    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET 6
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '6.0.x'

      - name: Setup Node.js
        uses: actions/setup-node@v3
        with:
          node-version: '18'

      - name: Install dependencies
        working-directory: ./Rogue.Web.Tests/E2E
        run: npm ci

      - name: Install Playwright browsers
        working-directory: ./Rogue.Web.Tests/E2E
        run: npx playwright install --with-deps

      - name: Restore database
        run: |
          sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "CREATE DATABASE SoloManager_Test"
          dotnet ef database update --project Rogue.API/Rogue.API.csproj

      - name: Build solution
        run: dotnet build --configuration Release

      - name: Run E2E tests
        working-directory: ./Rogue.Web.Tests/E2E
        env:
          BASE_URL: https://localhost:5002
          TEST_ADMIN_EMAIL: demo@savagegroupllc.com
          TEST_ADMIN_PASSWORD: Test123
        run: npx playwright test

      - name: Upload test results
        if: always()
        uses: actions/upload-artifact@v3
        with:
          name: playwright-report
          path: Rogue.Web.Tests/E2E/test-results/
          retention-days: 30
```

### Azure DevOps Pipeline

```yaml
# azure-pipelines-e2e.yml
trigger:
  branches:
    include:
      - main
      - develop

pool:
  vmImage: 'windows-latest'

variables:
  buildConfiguration: 'Release'

steps:
  - task: UseDotNet@2
    inputs:
      version: '6.0.x'

  - task: NodeTool@0
    inputs:
      versionSpec: '18.x'

  - script: |
      cd Rogue.Web.Tests\E2E
      npm ci
    displayName: 'Install npm dependencies'

  - script: |
      cd Rogue.Web.Tests\E2E
      npx playwright install --with-deps
    displayName: 'Install Playwright browsers'

  - task: DotNetCoreCLI@2
    inputs:
      command: 'build'
      projects: '**/*.csproj'
      arguments: '--configuration $(buildConfiguration)'

  - script: |
      cd Rogue.Web.Tests\E2E
      npx playwright test
    displayName: 'Run E2E tests'
    env:
      BASE_URL: $(BASE_URL)
      TEST_ADMIN_EMAIL: $(TEST_ADMIN_EMAIL)
      TEST_ADMIN_PASSWORD: $(TEST_ADMIN_PASSWORD)

  - task: PublishTestResults@2
    condition: always()
    inputs:
      testResultsFormat: 'JUnit'
      testResultsFiles: 'Rogue.Web.Tests/E2E/test-results/junit.xml'

  - task: PublishPipelineArtifact@1
    condition: always()
    inputs:
      targetPath: 'Rogue.Web.Tests/E2E/test-results'
      artifact: 'playwright-report'
```

---

## DatabaseHelper Implementation

```typescript
// fixtures/databaseHelper.ts
import * as sql from 'mssql';

export class DatabaseHelper {
  private pool: sql.ConnectionPool;

  constructor() {
    const config: sql.config = {
      server: '4.151.208.93',
      port: 1433,
      database: 'SoloManager_Test',
      user: process.env.DB_USER!,
      password: process.env.DB_PASSWORD!,
      options: {
        encrypt: true,
        trustServerCertificate: true
      }
    };

    this.pool = new sql.ConnectionPool(config);
  }

  async connect() {
    if (!this.pool.connected) {
      await this.pool.connect();
    }
  }

  async disconnect() {
    await this.pool.close();
  }

  async createTestInvoice(data: {
    invoiceNumber: string;
    status: string;
    amount: number;
  }): Promise<any> {
    await this.connect();

    const result = await this.pool.request()
      .input('invoiceNumber', sql.NVarChar, data.invoiceNumber)
      .input('status', sql.NVarChar, data.status)
      .input('amount', sql.Decimal(18, 2), data.amount)
      .query(`
        INSERT INTO Invoices (InvoiceNumber, Status, Amount, CreatedDate)
        OUTPUT INSERTED.*
        VALUES (@invoiceNumber, @status, @amount, GETDATE())
      `);

    return result.recordset[0];
  }

  async getInvoiceByNumber(invoiceNumber: string): Promise<any> {
    await this.connect();

    const result = await this.pool.request()
      .input('invoiceNumber', sql.NVarChar, invoiceNumber)
      .query('SELECT * FROM Invoices WHERE InvoiceNumber = @invoiceNumber');

    return result.recordset[0];
  }

  async cleanupTestData() {
    await this.connect();

    await this.pool.request()
      .query(`
        DELETE FROM Invoices WHERE InvoiceNumber LIKE 'INV-E2E-%';
        DELETE FROM JobTickets WHERE Notes LIKE '%E2E test%';
        DELETE FROM Projects WHERE ProjectName LIKE 'E2E-TEST-%';
      `);
  }

  // ... other helper methods
}
```

---

## Summary

### Test Execution Commands

```bash
# Run all tests
npm test

# Run in headed mode (see browser)
npm run test:headed

# Run specific test file
npx playwright test tests/auth.spec.ts

# Run in debug mode (step through)
npm run test:debug

# View HTML report
npm run test:report

# Run only Chromium tests
npm run test:chromium

# Run with UI mode (interactive)
npm run test:ui
```

### Key Takeaways

1. **Use Page Object Model** for maintainable tests
2. **Wait for Telerik components** to finish loading before interacting
3. **Isolate test data** - create unique data per test, cleanup after
4. **Verify both UI and database** for complete validation
5. **Run in CI/CD** to catch regressions early
6. **Screenshot failures** for debugging
7. **Test critical workflows** - don't try to test everything E2E

### Next Steps

1. ✅ Create `Rogue.Web.Tests/E2E/` directory
2. ✅ Install Playwright: `npm init playwright@latest`
3. ✅ Copy `playwright.config.ts` from this guide
4. ✅ Implement Page Object Models
5. ✅ Write first test (auth.spec.ts)
6. ✅ Integrate with CI/CD pipeline
7. ✅ Document test data requirements
8. ✅ Train team on running/writing E2E tests

---

**Questions? See [docs/troubleshooting.md](../troubleshooting.md) or contact QA team.**
