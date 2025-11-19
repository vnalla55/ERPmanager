# SoloManager Test Data Builders

**Quick Reference for fluent builder pattern implementation in SoloManager test suite**

## Overview

This directory contains reusable builder classes for creating test data. Each builder provides:

- ✅ **Fluent API** - Readable, chainable method calls
- ✅ **Sensible Defaults** - Minimal setup required for valid entities
- ✅ **Type Safety** - Compile-time validation of builder methods
- ✅ **Immutability** - Each `Build()` creates a fresh instance

## Quick Start

### Basic Usage

```csharp
// Create a simple user
var user = new UserBuilder()
    .WithEmailId("john@test.com")
    .Build();

// Create a project with custom pricing
var project = new ProjectBuilder()
    .WithProjectName("Highway Project")
    .WithTotalRawUnitCost(50000.00m)
    .Build();

// Create a job ticket with multiple charges
var jobTicket = new JobTicketBuilder()
    .WithJobTicketNo("JT-2024-001")
    .WithEmployeeDetailTotalAmount(1500.00m)
    .WithMaterialDetailTotalAmount(2000.00m)
    .Build();

// Create an invoice with line items
var invoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-001")
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Equipment Rental")
            .WithQty(5)
            .WithRate(100.00m)
            .Build()
    )
    .Build();
```

## Available Builders

| Builder | Entity | Common Use Cases |
|---------|--------|------------------|
| **UserBuilder** | `User` | Authentication, employees, supervisors |
| **ProjectBuilder** | `Project` | Project creation, budget/pricing scenarios |
| **JobTicketBuilder** | `JobTicket` | Job ticket creation, multiple detail types |
| **InvoiceBuilder** | `Invoice` | Invoice creation, billing scenarios |
| **InvoiceDetailBuilder** | `InvoiceDetail` | Line items for invoices |
| **PurchaseOrderBuilder** | `PurchaseOrder` | Purchase order creation, approval workflows |
| **EmployeeBuilder** | `Employee` | Employee management, contractors, drivers |

## Builders in Detail

### UserBuilder

**Default Values:**
- ID: Random GUID
- FirstName: "John"
- LastName: "Doe"
- EmailId: "john@test.com"
- Status: 1 (Active)
- BillingRate: $50.00/hr
- IsEnable: true
- IsEmailVerified: true

**Common Scenarios:**

```csharp
// Basic user
var user = new UserBuilder().Build();

// Active employee with custom billing rate
var employee = new UserBuilder()
    .WithFirstName("Alice")
    .WithBillingRate(65.00m)
    .Build();

// Driver user
var driver = new UserBuilder()
    .WithFirstName("Bob")
    .WithIsDriver(true)
    .Build();

// Supervisor
var supervisor = new UserBuilder()
    .WithFirstName("Manager")
    .WithApprovedStatus(1)
    .Build();

// Inactive user
var inactive = new UserBuilder()
    .WithIsEnable(false)
    .Build();
```

### ProjectBuilder

**Default Values:**
- ProjectId: Random GUID
- ProjectNumber: "PROJ-001"
- ProjectName: "Test Project"
- CustomerId: 1
- ProfitMarginPercentage: 15%
- TotalRawUnitCost: $10,000
- TotalPriceToCustomer: $12,000
- ApprovedStatus: 1 (Approved)

**Common Scenarios:**

```csharp
// Basic project
var project = new ProjectBuilder().Build();

// High-value project
var largeProject = new ProjectBuilder()
    .WithProjectName("Shopping Mall Construction")
    .WithTotalRawUnitCost(500000.00m)
    .WithTotalPriceToCustomer(575000.00m)
    .Build();

// Pending approval
var pendingProject = new ProjectBuilder()
    .WithProjectName("New Project")
    .WithApprovedStatus(0) // Pending
    .Build();

// Rejected project
var rejectedProject = new ProjectBuilder()
    .WithProjectName("Cancelled Project")
    .WithApprovedStatus(-1) // Rejected
    .Build();
```

### JobTicketBuilder

**Default Values:**
- JobTicketId: Random GUID
- JobTicketNo: "JT-001"
- CustomerId: 1
- EmployeeDetailTotalAmount: $500
- MaterialDetailTotalAmount: $300
- EquipmentDetailTotalAmount: $400
- TotalJobTicketAmount: $1,200
- TaxPercentage: 10%
- ApprovedStatus: 1 (Approved)

**Common Scenarios:**

```csharp
// Basic job ticket
var jobTicket = new JobTicketBuilder().Build();

// Complex ticket with multiple charge types
var complexTicket = new JobTicketBuilder()
    .WithJobTicketNo("JT-COMPLEX-001")
    .WithEmployeeDetailTotalAmount(2000.00m)   // 40 hrs @ $50/hr
    .WithMaterialDetailTotalAmount(1500.00m)   // Materials
    .WithEquipmentDetailTotalAmount(800.00m)   // Equipment rental
    .WithFleetDetailTotalAmount(600.00m)       // Fleet charges
    .WithTotalJobTicketAmount(4900.00m)
    .WithTotalJobTicketTax(490.00m)
    .Build();

// High-tax ticket
var taxedTicket = new JobTicketBuilder()
    .WithTaxPercentage(15.00m)
    .WithTotalJobTicketAmount(2000.00m)
    .WithTotalJobTicketTax(300.00m)
    .Build();

// Pending approval
var pendingTicket = new JobTicketBuilder()
    .WithApprovedStatus(0)
    .Build();
```

### InvoiceBuilder

**Default Values:**
- InvoiceId: Random GUID
- InvoiceNo: "INV-001"
- CustomerId: 1
- SubTotal: $1,000
- TotalTax: $100
- GrandTotal: $1,100
- DueDate: 30 days from today
- PaidStatus: 0 (Unpaid)

**Common Scenarios:**

```csharp
// Basic invoice
var invoice = new InvoiceBuilder().Build();

// Invoice with single line item
var simpleInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-001")
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Equipment Rental")
            .WithQty(5)
            .WithRate(100.00m)
            .WithAmount(500.00m)
            .Build()
    )
    .Build();

// Invoice with multiple line items
var complexInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-002")
    .WithLineItem(new InvoiceDetailBuilder()
        .WithItem("Labor")
        .WithDescription("40 hours @ $50/hr")
        .WithQty(40)
        .WithRate(50.00m)
        .WithAmount(2000.00m)
        .Build()
    )
    .WithLineItem(new InvoiceDetailBuilder()
        .WithItem("Materials")
        .WithQty(1)
        .WithRate(1500.00m)
        .WithAmount(1500.00m)
        .Build()
    )
    .WithSubTotal(3500.00m)
    .WithTotalTax(350.00m)
    .WithGrandTotal(3850.00m)
    .Build();

// Paid invoice
var paidInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-PAID-001")
    .AsPaid() // Sets PaidStatus=1, PaymentDate=Now
    .Build();

// Partially paid invoice
var partialInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-PARTIAL-001")
    .AsPartiallyPaid()
    .Build();
```

### InvoiceDetailBuilder

**Default Values:**
- InvoiceDetailId: Random GUID
- Item: "Service"
- Description: "Standard service"
- Qty: 1
- Rate: $100.00
- Amount: $100.00
- ServiceDate: Today

**Common Scenarios:**

```csharp
// Basic line item
var lineItem = new InvoiceDetailBuilder().Build();

// Equipment rental line item
var equipmentItem = new InvoiceDetailBuilder()
    .WithItem("Excavator Rental")
    .WithDescription("CAT 320 Excavator - 5 days")
    .WithQty(5)
    .WithRate(150.00m)
    .WithAmount(750.00m)
    .Build();

// Labor line item
var laborItem = new InvoiceDetailBuilder()
    .WithItem("Labor")
    .WithQty(40)
    .WithRate(50.00m)
    .WithAmount(2000.00m)
    .Build();

// Material line item
var materialItem = new InvoiceDetailBuilder()
    .WithItem("Concrete")
    .WithDescription("3000 PSI concrete, 50 cubic yards")
    .WithQty(50)
    .WithRate(150.00m)
    .WithAmount(7500.00m)
    .Build();
```

### PurchaseOrderBuilder

**Default Values:**
- PurchaseOrderId: Random GUID
- PurchaseOrderNo: "PO-001"
- CustomerId: 1
- VendorId: 1
- SubTotal: $5,000
- GrandTotal: $5,500
- ApprovedStatus: 1 (Approved)
- SalesTaxPercentage: 10%

**Common Scenarios:**

```csharp
// Basic purchase order
var po = new PurchaseOrderBuilder().Build();

// Approved PO
var approvedPO = new PurchaseOrderBuilder()
    .WithPurchaseOrderNo("PO-2024-001")
    .WithVendorId(5)
    .AsApproved()
    .Build();

// Pending approval
var pendingPO = new PurchaseOrderBuilder()
    .WithPurchaseOrderNo("PO-2024-002")
    .AsPending()
    .Build();

// Rejected PO
var rejectedPO = new PurchaseOrderBuilder()
    .WithPurchaseOrderNo("PO-2024-003")
    .AsRejected("Budget exceeded")
    .Build();

// Large PO with custom pricing
var largePO = new PurchaseOrderBuilder()
    .WithPurchaseOrderNo("PO-LARGE-001")
    .WithSubTotal(25000.00m)
    .WithSalesTaxPercentage(8.5m)
    .WithSalesTaxAmount(2125.00m)
    .WithGrandTotal(27125.00m)
    .Build();
```

### EmployeeBuilder

**Default Values:**
- ID: Random GUID
- FirstName: "John"
- LastName: "Smith"
- EmailId: "john@test.com"
- Status: 1 (Active)
- IsContractor: "N"
- IsDriver: false
- HireDate: 2 years ago
- IsRehireable: "Y"

**Common Scenarios:**

```csharp
// Basic employee
var employee = new EmployeeBuilder().Build();

// Active employee
var activeEmp = new EmployeeBuilder()
    .WithFirstName("Alice")
    .WithEmailId("alice@company.com")
    .AsActive()
    .Build();

// Contractor
var contractor = new EmployeeBuilder()
    .WithFirstName("Bob")
    .AsContractor()
    .Build();

// Driver employee
var driver = new EmployeeBuilder()
    .WithFirstName("Charlie")
    .WithIsDriver(true)
    .Build();

// Terminated employee
var terminated = new EmployeeBuilder()
    .WithFirstName("Dave")
    .AsTerminated()
    .Build();

// Inactive employee
var inactive = new EmployeeBuilder()
    .WithFirstName("Eve")
    .AsInactive()
    .Build();
```

## Best Practices

### 1. Use Builders for All Test Data
```csharp
// Good
var user = new UserBuilder().WithEmailId("test@test.com").Build();

// Avoid
var user = new User { 
    ID = Guid.NewGuid(), 
    EmailId = "test@test.com",
    // ... 20 more properties
};
```

### 2. Override Only What Matters
```csharp
// Good - Only what the test cares about
var invoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-SPECIAL")
    .Build();

// Avoid - Setting unnecessary properties
var invoice = new InvoiceBuilder()
    .WithInvoiceId(Guid.NewGuid())
    .WithInvoiceNo("INV-SPECIAL")
    .WithCreatedBy(Guid.NewGuid())
    .WithCustomerId(1)
    .WithSubTotal(1000.00m)
    .Build();
```

### 3. Compose Builders for Complex Scenarios
```csharp
// Good - Readable composition
var invoice = new InvoiceBuilder()
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Equipment")
            .Build()
    )
    .Build();

// Avoid - Manual nesting
var detail = new InvoiceDetail { InvoiceId = invoiceId, Item = "Equipment" };
// (Now have to manually link it)
```

### 4. Use Convenience Methods for Common Patterns
```csharp
// Good - Convenience method
var paidInvoice = new InvoiceBuilder().AsPaid().Build();

// Avoid - Manual property setting
var invoice = new InvoiceBuilder()
    .WithPaidStatus(1)
    .WithPaymentDate(DateTime.Now)
    .WithAmountDueTotal(0m)
    .Build();
```

### 5. Keep Builder State Isolated
```csharp
// Good - Each test gets fresh builder
[Fact]
public void Test1() {
    var user = new UserBuilder().Build();
}

[Fact]
public void Test2() {
    var user = new UserBuilder().Build(); // Fresh instance
}

// Avoid - Sharing builder instance
private UserBuilder _builder = new();

[Fact]
public void Test1() {
    var user = _builder.Build();
}
```

## Common Patterns

### Testing with Multiple Related Entities

```csharp
[Fact]
public async Task CreateJobTicket_WithProject_MaintainsRelationship()
{
    var projectId = Guid.NewGuid();
    var project = new ProjectBuilder()
        .WithProjectId(projectId)
        .Build();

    var jobTicket = new JobTicketBuilder()
        .WithProjectId(projectId)
        .Build();

    _context.Projects.Add(project);
    _context.JobTickets.Add(jobTicket);
    await _context.SaveChangesAsync();

    var result = await _context.Projects
        .Include(p => p.JobTickets)
        .FirstOrDefaultAsync(p => p.ProjectId == projectId);

    Assert.Single(result.JobTickets);
}
```

### Testing Approval Workflows

```csharp
[Theory]
[InlineData(1, true)]  // Approved
[InlineData(0, false)] // Pending
[InlineData(-1, false)] // Rejected
public async Task Invoice_ApprovalStatus_AffectsProcessing(int status, bool shouldProcess)
{
    var invoice = new InvoiceBuilder()
        .WithApprovedStatus(status)
        .Build();

    // Test approval-dependent logic
    var canProcess = invoice.ApprovedStatus == 1;
    Assert.Equal(shouldProcess, canProcess);
}
```

### Testing Financial Calculations

```csharp
[Fact]
public async Task JobTicket_WithMultipleCharges_CalculatesTotals()
{
    var jobTicket = new JobTicketBuilder()
        .WithEmployeeDetailTotalAmount(1000.00m)
        .WithMaterialDetailTotalAmount(500.00m)
        .WithEquipmentDetailTotalAmount(250.00m)
        .WithTaxPercentage(10.00m)
        .WithTotalJobTicketAmount(1750.00m)
        .WithTotalJobTicketTax(175.00m)
        .Build();

    Assert.Equal(1750.00m, jobTicket.TotalJobTicketAmount);
    Assert.Equal(175.00m, jobTicket.TotalJobTicketTax);
}
```

## Troubleshooting

### Builder throws validation error

**Problem:** `InvalidOperationException: EmailId is required`

**Solution:** Ensure required properties are set before calling Build()
```csharp
var user = new UserBuilder()
    .WithEmailId("user@test.com") // Required
    .Build();
```

### Foreign key constraint violation

**Problem:** `DbUpdateException: The INSERT, UPDATE, or DELETE statement conflicted with a FOREIGN KEY constraint`

**Solution:** Ensure parent entities are seeded first
```csharp
// Good - Parent first
_context.Projects.Add(project);
await _context.SaveChangesAsync();

var jobTicket = new JobTicketBuilder()
    .WithProjectId(project.ProjectId)
    .Build();
_context.JobTickets.Add(jobTicket);
await _context.SaveChangesAsync();
```

### Tests fail with decimal precision errors

**Problem:** Financial calculations don't match expected values

**Solution:** Always use `decimal` type with 'm' suffix
```csharp
// Good
var rate = 100.00m;
var tax = (rate * 0.10m).ToString("F2");

// Bad
var rate = 100.00; // This is a double
var tax = rate * 0.10; // Floating-point precision errors
```

## Additional Resources

- **Full Documentation:** [docs/testing/TEST_DATA_BUILDERS.md](../../docs/testing/TEST_DATA_BUILDERS.md)
- **NuGet Dependencies:** See `Rogue.API.Tests.csproj` for required packages
- **Fixture Patterns:** See fixture implementations in related test files

---

**Maintained by:** Test Automation Team  
**Last Updated:** 2025-11-18  
**File Location:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\Rogue.API.Tests\Builders\`
