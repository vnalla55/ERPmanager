# SoloManager Test Data Builders Guide

**Last Updated:** 2025-11-18  
**Scope:** Comprehensive builder pattern implementation for SoloManager entity test data generation  
**Target Audience:** QA Engineers, Test Automation Specialists, Developers

---

## Table of Contents

1. [Overview](#overview)
2. [Builder Pattern Philosophy](#builder-pattern-philosophy)
3. [Installation & Setup](#installation--setup)
4. [Builder Implementations](#builder-implementations)
5. [Fixture Patterns](#fixture-patterns)
6. [Best Practices](#best-practices)
7. [Advanced Scenarios](#advanced-scenarios)
8. [Troubleshooting](#troubleshooting)

---

## Overview

The **Builder Pattern** for test data provides:

- ✅ **Fluent API** for readable test setup (`WithName("Test").WithStatus(1).Build()`)
- ✅ **Sensible Defaults** for commonly used values (no need to set every property)
- ✅ **Composability** for complex scenarios (invoices with line items, job tickets with materials)
- ✅ **Maintainability** when entity properties change (update builder, not 100+ tests)
- ✅ **Discoverability** via IntelliSense (see all available properties in IDE)
- ✅ **Consistency** across test suites (same data setup patterns everywhere)

### Problem It Solves

**Before Builders (Anti-Pattern):**
```csharp
var user = new User
{
    ID = Guid.NewGuid(),
    FirstName = "John",
    LastName = "Doe",
    EmailId = "john@test.com",
    UserName = "john_doe",
    Password = "hashed_password",
    PhoneNumber = "555-1234",
    Status = 1,
    IsEnable = true,
    BillingRate = 50.00m,
    CreatedBy = Guid.NewGuid(),
    CreatedDate = DateTime.Now,
    BranchLocationId = 1,
    IsDriver = false,
    IsEmailVerified = true,
    // ... 20 more required properties
};
```

**After Builders (Best Practice):**
```csharp
var user = new UserBuilder()
    .WithFirstName("John")
    .WithLastName("Doe")
    .Build();
```

The builder handles all defaults automatically.

---

## Builder Pattern Philosophy

### Three Core Principles

**1. Sensible Defaults**
- Every property has a reasonable default value
- Tests override only what matters for that test case
- Reduces test setup boilerplate from 20 lines to 2-3 lines

**2. Immutability**
- Builder creates new instances (doesn't mutate state)
- Safe to use in parallel tests
- Each test gets fresh, unmodified data

**3. Composability**
- Builders combine easily for complex scenarios
- Invoice builder builds on top of InvoiceDetail builder
- JobTicket builder builds on top of material/equipment details

### Conventions

**Property Naming:**
- `WithPropertyName()` for single properties
- `WithPropertyNameCollection()` or `With{Entity}List()` for collections
- `Build()` returns the final entity instance
- `BuildAsync()` for operations requiring async setup (database inserts)

**Defaults Strategy:**
```csharp
ID/Guid Properties     → Guid.NewGuid()
String Properties      → Faker.Generate() for realistic data, "Test" for fixed
Numeric (int/long)     → 1 for IDs, sensible range for values (e.g., 50-5000)
Decimal Properties     → 100.00m for amounts, 0.10m for percentages
DateTime Properties    → DateTime.Now for creation, 30 days ahead for due dates
Boolean Properties     → true for "IsEnabled", false for "IsContractor", etc.
Collections            → Empty list (tests can add items if needed)
Foreign Keys           → Guid.NewGuid() or 1L (tests override with real parent)
```

---

## Installation & Setup

### NuGet Dependencies

```xml
<!-- Rogue.API.Tests / Rogue.Web.Tests .csproj -->
<ItemGroup>
    <!-- Testing Framework -->
    <PackageReference Include="xunit" Version="2.6.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.1" />
    
    <!-- Mocking & Fixtures -->
    <PackageReference Include="Moq" Version="4.20.70" />
    <PackageReference Include="Bogus" Version="35.5.1" />
    
    <!-- EF Core Testing -->
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="6.0.0" />
    
    <!-- Assertion -->
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
</ItemGroup>
```

### Project Structure

```
Rogue.API.Tests/
├── Builders/
│   ├── UserBuilder.cs
│   ├── ProjectBuilder.cs
│   ├── JobTicketBuilder.cs
│   ├── InvoiceBuilder.cs
│   ├── PurchaseOrderBuilder.cs
│   ├── EmployeeBuilder.cs
│   └── AssetBuilder.cs
├── Fixtures/
│   ├── DatabaseFixture.cs
│   ├── AuthenticationFixture.cs
│   └── ApiFixture.cs
├── Tests/
│   ├── Controllers/
│   ├── Services/
│   └── Repositories/
└── appsettings.Test.json
```

---

## Builder Implementations

### 1. UserBuilder

**Purpose:** Create User entities with sensible defaults for authentication testing  
**Bogus Integration:** Uses Faker for realistic names, emails, phone numbers  

```csharp
using System;
using System.Collections.Generic;
using Bogus;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Builder for User entity with sensible defaults for test data creation.
    /// Handles authentication users, employees, and supervisors.
    /// </summary>
    public class UserBuilder
    {
        private readonly Faker<User> _faker;
        private Guid _id = Guid.NewGuid();
        private string _firstName = "John";
        private string _lastName = "Doe";
        private string _userName = "john_doe";
        private string _emailId = "john@test.com";
        private string _password = "HashedPassword123!"; // Pre-hashed for testing
        private string _phoneNumber = "555-1234-5678";
        private int _status = 1; // Active
        private bool _isEnable = true;
        private long _branchLocationId = 1L;
        private decimal _billingRate = 50.00m;
        private decimal _billingRateOvertime = 75.00m;
        private decimal _yardRate = 35.00m;
        private decimal _payrollRate = 25.00m;
        private DateTime? _hireDate = DateTime.Now.AddYears(-2);
        private DateTime? _terminationDate = null;
        private bool _isDriver = false;
        private bool _isContractor = false;
        private bool _isEmailVerified = true;
        private int? _approvedStatus = 1; // Approved
        private Guid? _departmentId = null;
        private Guid? _supervisorId = null;
        private Guid _createdBy = Guid.NewGuid();

        public UserBuilder()
        {
            // Faker configured for realistic user data
            _faker = new Faker<User>()
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.EmailId, f => f.Internet.Email())
                .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber());
        }

        /// <summary>Set user ID (GUID).</summary>
        public UserBuilder WithId(Guid id)
        {
            _id = id;
            return this;
        }

        /// <summary>Set first name. Defaults to "John".</summary>
        public UserBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        /// <summary>Set last name. Defaults to "Doe".</summary>
        public UserBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        /// <summary>Set username. Defaults to "john_doe".</summary>
        public UserBuilder WithUserName(string userName)
        {
            _userName = userName;
            return this;
        }

        /// <summary>Set email ID. Defaults to "john@test.com".</summary>
        public UserBuilder WithEmailId(string emailId)
        {
            _emailId = emailId;
            return this;
        }

        /// <summary>Set password (must be pre-hashed). Defaults to test hash.</summary>
        public UserBuilder WithPassword(string password)
        {
            _password = password;
            return this;
        }

        /// <summary>Set phone number. Defaults to "555-1234-5678".</summary>
        public UserBuilder WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        /// <summary>Set status code. 1=Active, 0=Inactive. Defaults to 1.</summary>
        public UserBuilder WithStatus(int status)
        {
            _status = status;
            return this;
        }

        /// <summary>Set whether user is enabled. Defaults to true.</summary>
        public UserBuilder WithIsEnable(bool isEnable)
        {
            _isEnable = isEnable;
            return this;
        }

        /// <summary>Set branch location ID. Defaults to 1.</summary>
        public UserBuilder WithBranchLocationId(long branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        /// <summary>Set billing rate (hourly). Defaults to $50.00.</summary>
        public UserBuilder WithBillingRate(decimal rate)
        {
            _billingRate = rate;
            return this;
        }

        /// <summary>Set overtime billing rate. Defaults to $75.00.</summary>
        public UserBuilder WithBillingRateOvertime(decimal rate)
        {
            _billingRateOvertime = rate;
            return this;
        }

        /// <summary>Set yard rate. Defaults to $35.00.</summary>
        public UserBuilder WithYardRate(decimal rate)
        {
            _yardRate = rate;
            return this;
        }

        /// <summary>Set payroll rate. Defaults to $25.00.</summary>
        public UserBuilder WithPayrollRate(decimal rate)
        {
            _payrollRate = rate;
            return this;
        }

        /// <summary>Set hire date. Defaults to 2 years ago.</summary>
        public UserBuilder WithHireDate(DateTime? hireDate)
        {
            _hireDate = hireDate;
            return this;
        }

        /// <summary>Set termination date (for departed employees).</summary>
        public UserBuilder WithTerminationDate(DateTime? terminationDate)
        {
            _terminationDate = terminationDate;
            return this;
        }

        /// <summary>Set whether user is a driver. Defaults to false.</summary>
        public UserBuilder WithIsDriver(bool isDriver)
        {
            _isDriver = isDriver;
            return this;
        }

        /// <summary>Set whether user is a contractor. Defaults to false.</summary>
        public UserBuilder WithIsContractor(bool isContractor)
        {
            _isContractor = isContractor;
            return this;
        }

        /// <summary>Set whether email is verified. Defaults to true.</summary>
        public UserBuilder WithIsEmailVerified(bool isVerified)
        {
            _isEmailVerified = isVerified;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public UserBuilder WithApprovedStatus(int? status)
        {
            _approvedStatus = status;
            return this;
        }

        /// <summary>Set department ID.</summary>
        public UserBuilder WithDepartmentId(Guid? departmentId)
        {
            _departmentId = departmentId;
            return this;
        }

        /// <summary>Set supervisor ID (for reporting relationships).</summary>
        public UserBuilder WithSupervisorId(Guid? supervisorId)
        {
            _supervisorId = supervisorId;
            return this;
        }

        /// <summary>Set user who created this record. Defaults to random GUID.</summary>
        public UserBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        /// <summary>Create a User with all configured properties.</summary>
        public User Build()
        {
            return new User
            {
                ID = _id,
                FirstName = _firstName,
                LastName = _lastName,
                UserName = _userName,
                EmailId = _emailId,
                Password = _password,
                PhoneNumber = _phoneNumber,
                Status = _status,
                IsEnable = _isEnable,
                BranchLocationId = _branchLocationId,
                BillingRate = _billingRate,
                BillingRateOvertime = _billingRateOvertime,
                YardRate = _yardRate,
                PayrollRate = _payrollRate,
                HireDate = _hireDate,
                TerminationDate = _terminationDate,
                IsDriver = _isDriver,
                IsContractor = _isContractor,
                IsEmailVerified = _isEmailVerified,
                ApprovedStatus = _approvedStatus,
                DepartmentId = _departmentId,
                SupervisorId = _supervisorId,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedDate = null,
                UpdatedBy = null,
                // Additional defaults
                Note = string.Empty,
                TruckAssociated = "N",
                IsRehireable = "Y",
                Location = "Main",
                Address = "123 Main St",
                ZipCode = "12345",
                ProfilePhoto = null,
                QuickBookId = null,
                SyncToken = null
            };
        }
    }
}
```

**Usage Examples:**

```csharp
// Minimal setup - uses all defaults
var basicUser = new UserBuilder().Build();

// Test active user with specific email
var testUser = new UserBuilder()
    .WithEmailId("test@company.com")
    .WithFirstName("Alice")
    .Build();

// Supervisor user
var supervisorUser = new UserBuilder()
    .WithFirstName("Manager")
    .WithLastName("Smith")
    .WithApprovedStatus(1)
    .Build();

// Driver employee
var driverUser = new UserBuilder()
    .WithFirstName("John")
    .WithIsDriver(true)
    .WithBillingRate(45.00m)
    .Build();

// Disabled user (inactive)
var inactiveUser = new UserBuilder()
    .WithIsEnable(false)
    .WithStatus(0)
    .Build();
```

---

### 2. ProjectBuilder

**Purpose:** Create Project entities with financial calculations and approval workflows  
**Complexity:** Handles multiple percentage fields (profit margin, tax, overhead)

```csharp
using System;
using Bogus;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Builder for Project entity with sensible defaults.
    /// Handles project creation with financial and approval data.
    /// </summary>
    public class ProjectBuilder
    {
        private readonly Faker _faker;
        private Guid _projectId = Guid.NewGuid();
        private string _projectNumber = "PROJ-001";
        private string _projectName = "Test Project";
        private long _customerId = 1L;
        private Guid? _leaseLocationId = Guid.NewGuid();
        private Guid? _customerForemanId = Guid.NewGuid();
        private bool _isRateFromMarkup = false;
        private DateTime? _startDate = DateTime.Now;
        private DateTime? _targetCompleteDate = DateTime.Now.AddMonths(1);
        private decimal _profitMarginPercentage = 15.00m;
        private decimal _taxRatePercentage = 10.00m;
        private decimal _overHeadRatePercentage = 5.00m;
        private decimal _bondRatePercentage = 2.00m;
        private decimal _totalRawUnitCost = 10000.00m;
        private decimal _totalPriceToCustomer = 12000.00m;
        private int _approvedStatus = 1; // Approved
        private Guid? _jobClassTypeId = Guid.NewGuid();
        private long? _branchLocationId = 1L;
        private Guid _createdBy = Guid.NewGuid();

        public ProjectBuilder()
        {
            _faker = new Faker();
        }

        public ProjectBuilder WithProjectId(Guid projectId)
        {
            _projectId = projectId;
            return this;
        }

        public ProjectBuilder WithProjectNumber(string projectNumber)
        {
            _projectNumber = projectNumber;
            return this;
        }

        public ProjectBuilder WithProjectName(string projectName)
        {
            _projectName = projectName;
            return this;
        }

        public ProjectBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        public ProjectBuilder WithLeaseLocationId(Guid? leaseLocationId)
        {
            _leaseLocationId = leaseLocationId;
            return this;
        }

        public ProjectBuilder WithCustomerForemanId(Guid? customerForemanId)
        {
            _customerForemanId = customerForemanId;
            return this;
        }

        public ProjectBuilder WithIsRateFromMarkup(bool isRate)
        {
            _isRateFromMarkup = isRate;
            return this;
        }

        public ProjectBuilder WithStartDate(DateTime? startDate)
        {
            _startDate = startDate;
            return this;
        }

        public ProjectBuilder WithTargetCompleteDate(DateTime? targetDate)
        {
            _targetCompleteDate = targetDate;
            return this;
        }

        /// <summary>Set profit margin percentage. Defaults to 15%.</summary>
        public ProjectBuilder WithProfitMarginPercentage(decimal percentage)
        {
            _profitMarginPercentage = percentage;
            return this;
        }

        /// <summary>Set tax rate percentage. Defaults to 10%.</summary>
        public ProjectBuilder WithTaxRatePercentage(decimal percentage)
        {
            _taxRatePercentage = percentage;
            return this;
        }

        /// <summary>Set overhead rate percentage. Defaults to 5%.</summary>
        public ProjectBuilder WithOverHeadRatePercentage(decimal percentage)
        {
            _overHeadRatePercentage = percentage;
            return this;
        }

        /// <summary>Set bond rate percentage. Defaults to 2%.</summary>
        public ProjectBuilder WithBondRatePercentage(decimal percentage)
        {
            _bondRatePercentage = percentage;
            return this;
        }

        /// <summary>Set total raw unit cost. Defaults to $10,000.</summary>
        public ProjectBuilder WithTotalRawUnitCost(decimal cost)
        {
            _totalRawUnitCost = cost;
            return this;
        }

        /// <summary>Set total price to customer. Defaults to $12,000.</summary>
        public ProjectBuilder WithTotalPriceToCustomer(decimal price)
        {
            _totalPriceToCustomer = price;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public ProjectBuilder WithApprovedStatus(int status)
        {
            _approvedStatus = status;
            return this;
        }

        public ProjectBuilder WithJobClassTypeId(Guid? jobClassTypeId)
        {
            _jobClassTypeId = jobClassTypeId;
            return this;
        }

        public ProjectBuilder WithBranchLocationId(long? branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public ProjectBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        public Project Build()
        {
            return new Project
            {
                ProjectId = _projectId,
                ProjectNumber = _projectNumber,
                ProjectName = _projectName,
                CustomerId = _customerId,
                LeaseLocationId = _leaseLocationId,
                CustomerForemanId = _customerForemanId,
                IsRateFromMarkup = _isRateFromMarkup,
                AepartmentNoOrSiteNo = "SITE-001",
                StartDate = _startDate,
                TargetCompleteDate = _targetCompleteDate,
                ProfitMarginPercentage = _profitMarginPercentage,
                TaxRatePercentage = _taxRatePercentage,
                OverHeadRatePercentage = _overHeadRatePercentage,
                BondRatePercentage = _bondRatePercentage,
                TotalRawUnitCost = _totalRawUnitCost,
                TotalPriceToCustomer = _totalPriceToCustomer,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                ApprovedStatus = _approvedStatus,
                ApprovedBy = null,
                RejectReason = null,
                CustomerReceiveDate = null,
                CustomerApprovedSatus = 1,
                CustomerRejectReason = null,
                CustomerQuoteApproverName = null,
                JobClassTypeId = _jobClassTypeId,
                BranchLocationId = _branchLocationId,
                CustomerSalesTaxTypeId = null,
                CustomTaxRatesId = null,
                TaxPercentage = 0,
                TaxApplicable = "Y",
                ProjectInvoiceType = 1,
                Phone = "555-0000",
                Email = "project@test.com",
                FaxNumber = null,
                SteetAddress = "123 Construction Ave",
                StateId = null,
                CountyId = null,
                CityId = null,
                ZipCode = "12345",
                QuoteInvoiceFileName = null
            };
        }
    }
}
```

**Usage Examples:**

```csharp
// Minimal project
var project = new ProjectBuilder().Build();

// Project with custom pricing
var pricedProject = new ProjectBuilder()
    .WithProjectName("Highway Expansion")
    .WithTotalRawUnitCost(50000.00m)
    .WithTotalPriceToCustomer(58000.00m)
    .WithProfitMarginPercentage(10.00m)
    .Build();

// Pending approval
var pendingProject = new ProjectBuilder()
    .WithProjectName("Pending Approval Project")
    .WithApprovedStatus(0) // Pending
    .Build();
```

---

### 3. JobTicketBuilder

**Purpose:** Create JobTicket entities with complex calculations (employee totals, tax, materials)  
**Complexity:** High - involves multiple detail types (employee, equipment, materials)

```csharp
using System;
using System.Collections.Generic;
using Bogus;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Builder for JobTicket entity with sensible defaults.
    /// Handles job tickets with multiple detail types and tax calculations.
    /// </summary>
    public class JobTicketBuilder
    {
        private Guid _jobTicketId = Guid.NewGuid();
        private string _jobTicketNo = "JT-001";
        private DateTime _jobDate = DateTime.Now;
        private long _customerId = 1L;
        private Guid? _billingTypeId = Guid.NewGuid();
        private string _afeNumber = "AFE-001";
        private Guid? _supervisorId = Guid.NewGuid();
        private Guid _customerForemanId = Guid.NewGuid();
        private Guid? _jobClassTypeId = Guid.NewGuid();
        private Guid _leaseLocationId = Guid.NewGuid();
        private long _branchLocationId = 1L;
        private string _description = "Standard job ticket";
        private int _approvedStatus = 1; // Approved
        private decimal _taxPercentage = 10.00m;
        private decimal _employeeDetailTotalAmount = 500.00m;
        private decimal _materialDetailTotalAmount = 300.00m;
        private decimal _equipmentDetailTotalAmount = 400.00m;
        private decimal _totalJobTicketAmount = 1200.00m;
        private decimal _totalJobTicketTax = 120.00m;
        private Guid _createdBy = Guid.NewGuid();
        private Guid? _projectId = null;

        public JobTicketBuilder()
        {
        }

        public JobTicketBuilder WithJobTicketId(Guid jobTicketId)
        {
            _jobTicketId = jobTicketId;
            return this;
        }

        public JobTicketBuilder WithJobTicketNo(string jobTicketNo)
        {
            _jobTicketNo = jobTicketNo;
            return this;
        }

        public JobTicketBuilder WithJobDate(DateTime jobDate)
        {
            _jobDate = jobDate;
            return this;
        }

        public JobTicketBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        public JobTicketBuilder WithBillingTypeId(Guid? billingTypeId)
        {
            _billingTypeId = billingTypeId;
            return this;
        }

        public JobTicketBuilder WithAfeNumber(string afeNumber)
        {
            _afeNumber = afeNumber;
            return this;
        }

        public JobTicketBuilder WithSupervisorId(Guid? supervisorId)
        {
            _supervisorId = supervisorId;
            return this;
        }

        public JobTicketBuilder WithCustomerForemanId(Guid customerForemanId)
        {
            _customerForemanId = customerForemanId;
            return this;
        }

        public JobTicketBuilder WithJobClassTypeId(Guid? jobClassTypeId)
        {
            _jobClassTypeId = jobClassTypeId;
            return this;
        }

        public JobTicketBuilder WithLeaseLocationId(Guid leaseLocationId)
        {
            _leaseLocationId = leaseLocationId;
            return this;
        }

        public JobTicketBuilder WithBranchLocationId(long branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public JobTicketBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public JobTicketBuilder WithApprovedStatus(int status)
        {
            _approvedStatus = status;
            return this;
        }

        /// <summary>Set tax percentage. Defaults to 10%.</summary>
        public JobTicketBuilder WithTaxPercentage(decimal percentage)
        {
            _taxPercentage = percentage;
            return this;
        }

        /// <summary>Set total employee charges. Defaults to $500.</summary>
        public JobTicketBuilder WithEmployeeDetailTotalAmount(decimal amount)
        {
            _employeeDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total material charges. Defaults to $300.</summary>
        public JobTicketBuilder WithMaterialDetailTotalAmount(decimal amount)
        {
            _materialDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total equipment charges. Defaults to $400.</summary>
        public JobTicketBuilder WithEquipmentDetailTotalAmount(decimal amount)
        {
            _equipmentDetailTotalAmount = amount;
            return this;
        }

        /// <summary>Set total job ticket amount before tax. Defaults to $1200.</summary>
        public JobTicketBuilder WithTotalJobTicketAmount(decimal amount)
        {
            _totalJobTicketAmount = amount;
            return this;
        }

        /// <summary>Set total job ticket tax. Defaults to $120.</summary>
        public JobTicketBuilder WithTotalJobTicketTax(decimal tax)
        {
            _totalJobTicketTax = tax;
            return this;
        }

        public JobTicketBuilder WithProjectId(Guid? projectId)
        {
            _projectId = projectId;
            return this;
        }

        public JobTicketBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        public JobTicket Build()
        {
            return new JobTicket
            {
                JobTicketId = _jobTicketId,
                JobTicketNo = _jobTicketNo,
                JobDate = _jobDate,
                CustomerId = _customerId,
                BillingTypeId = _billingTypeId,
                AFENumber = _afeNumber,
                SupervisorId = _supervisorId,
                CustomerForemanId = _customerForemanId,
                JobClassTypeId = _jobClassTypeId,
                LeaseLocationId = _leaseLocationId,
                BranchLocationId = _branchLocationId,
                Description = _description,
                ApprovedBy = null,
                ApprovedStatus = _approvedStatus,
                ItemClassIds = string.Empty,
                RejectReason = null,
                TaxPercentage = _taxPercentage,
                EmployeeDetailTotalAmount = _employeeDetailTotalAmount,
                MaterialDetailTotalAmount = _materialDetailTotalAmount,
                EquipmentDetailTotalAmount = _equipmentDetailTotalAmount,
                FleetDetailTotalAmount = 0m,
                HaulDetailTotalAmount = 0m,
                ServiceDetailTotalAmount = 0m,
                ContractEmployeeTotalAmount = 0m,
                EmployeeTotalTax = 0m,
                ContractEmployeeTotalTax = 0m,
                FleetTotalTax = 0m,
                EquipmentTotalTax = 0m,
                HaulTotalTax = 0m,
                ServiceTotalTax = 0m,
                MaterialTotalTax = 0m,
                TotalJobTicketTax = _totalJobTicketTax,
                TotalJobTicketAmount = _totalJobTicketAmount,
                PerDiemRequestTotalAmount = 0m,
                MileageRequestTotalAmount = 0m,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                ProjectId = _projectId,
                BidClassId = null,
                BidItemId = null,
                TotalQuoteAmount = 0m,
                CustomerSalesTaxTypeId = null,
                CustomTaxRatesId = null,
                ParentId = null,
                ChangeOrderRequestId = null,
                JobTicketPdf = null,
                SubCustomerId = null
            };
        }
    }
}
```

**Usage Examples:**

```csharp
// Minimal job ticket
var jobTicket = new JobTicketBuilder().Build();

// Job ticket with materials and equipment
var complexTicket = new JobTicketBuilder()
    .WithJobTicketNo("JT-2024-001")
    .WithCustomerId(5)
    .WithEmployeeDetailTotalAmount(750.00m)
    .WithMaterialDetailTotalAmount(500.00m)
    .WithEquipmentDetailTotalAmount(600.00m)
    .WithTotalJobTicketAmount(1850.00m)
    .WithTotalJobTicketTax(185.00m)
    .Build();

// High-tax job ticket
var taxedTicket = new JobTicketBuilder()
    .WithTaxPercentage(15.00m)
    .WithTotalJobTicketTax(180.00m)
    .Build();
```

---

### 4. InvoiceBuilder

**Purpose:** Create Invoice entities with line items  
**Pattern:** Combines InvoiceBuilder with InvoiceDetailBuilder for complex scenarios

```csharp
using System;
using System.Collections.Generic;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Builder for Invoice entity with sensible defaults.
    /// Supports building invoices with line items via InvoiceDetailBuilder.
    /// </summary>
    public class InvoiceBuilder
    {
        private Guid _invoiceId = Guid.NewGuid();
        private string _invoiceNo = "INV-001";
        private DateTime _invoiceDate = DateTime.Now;
        private DateTime? _openInvoiceDate = DateTime.Now;
        private DateTime? _dueDate = DateTime.Now.AddDays(30);
        private string _terms = "Net 30";
        private long _customerId = 1L;
        private int _paidStatus = 0; // Unpaid
        private DateTime? _paymentDate = null;
        private decimal _subTotal = 1000.00m;
        private decimal _totalTax = 100.00m;
        private decimal _grandTotal = 1100.00m;
        private decimal _amountDueTotal = 1100.00m;
        private Guid _createdBy = Guid.NewGuid();
        private List<InvoiceDetail> _lineItems = new List<InvoiceDetail>();

        public InvoiceBuilder()
        {
        }

        public InvoiceBuilder WithInvoiceId(Guid invoiceId)
        {
            _invoiceId = invoiceId;
            return this;
        }

        public InvoiceBuilder WithInvoiceNo(string invoiceNo)
        {
            _invoiceNo = invoiceNo;
            return this;
        }

        public InvoiceBuilder WithInvoiceDate(DateTime invoiceDate)
        {
            _invoiceDate = invoiceDate;
            return this;
        }

        public InvoiceBuilder WithDueDate(DateTime? dueDate)
        {
            _dueDate = dueDate;
            return this;
        }

        public InvoiceBuilder WithTerms(string terms)
        {
            _terms = terms;
            return this;
        }

        public InvoiceBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        /// <summary>Set payment status. 0=Unpaid, 1=Paid, 2=Partial. Defaults to 0.</summary>
        public InvoiceBuilder WithPaidStatus(int status)
        {
            _paidStatus = status;
            return this;
        }

        public InvoiceBuilder WithPaymentDate(DateTime? paymentDate)
        {
            _paymentDate = paymentDate;
            return this;
        }

        /// <summary>Set subtotal amount. Defaults to $1000.</summary>
        public InvoiceBuilder WithSubTotal(decimal subTotal)
        {
            _subTotal = subTotal;
            return this;
        }

        /// <summary>Set total tax amount. Defaults to $100.</summary>
        public InvoiceBuilder WithTotalTax(decimal totalTax)
        {
            _totalTax = totalTax;
            return this;
        }

        /// <summary>Set grand total (subtotal + tax). Defaults to $1100.</summary>
        public InvoiceBuilder WithGrandTotal(decimal grandTotal)
        {
            _grandTotal = grandTotal;
            return this;
        }

        /// <summary>Set amount due (unpaid portion). Defaults to $1100.</summary>
        public InvoiceBuilder WithAmountDueTotal(decimal amountDue)
        {
            _amountDueTotal = amountDue;
            return this;
        }

        /// <summary>Add a line item to the invoice.</summary>
        public InvoiceBuilder WithLineItem(InvoiceDetail lineItem)
        {
            if (lineItem.InvoiceId == Guid.Empty)
            {
                lineItem.InvoiceId = _invoiceId;
            }
            _lineItems.Add(lineItem);
            return this;
        }

        /// <summary>Add a line item using a builder.</summary>
        public InvoiceBuilder WithLineItem(InvoiceDetailBuilder lineItemBuilder)
        {
            var lineItem = lineItemBuilder.Build();
            return WithLineItem(lineItem);
        }

        /// <summary>Add multiple line items.</summary>
        public InvoiceBuilder WithLineItems(List<InvoiceDetail> lineItems)
        {
            _lineItems.Clear();
            foreach (var item in lineItems)
            {
                if (item.InvoiceId == Guid.Empty)
                {
                    item.InvoiceId = _invoiceId;
                }
                _lineItems.Add(item);
            }
            return this;
        }

        public InvoiceBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        /// <summary>Mark invoice as paid.</summary>
        public InvoiceBuilder AsPaid()
        {
            _paidStatus = 1;
            _paymentDate = DateTime.Now;
            _amountDueTotal = 0m;
            return this;
        }

        public Invoice Build()
        {
            return new Invoice
            {
                InvoiceId = _invoiceId,
                InvoiceNo = _invoiceNo,
                InvoiceDate = _invoiceDate,
                OpenTicketDate = _invoiceDate,
                OpenInvoiceDate = _openInvoiceDate,
                DueDate = _dueDate,
                Terms = _terms,
                CustomerId = _customerId,
                PaidStatus = _paidStatus,
                PaymentDate = _paymentDate,
                SubTotal = _subTotal,
                TotalTax = _totalTax,
                GrandTotal = _grandTotal,
                AmountDueTotal = _amountDueTotal,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null
            };
        }
    }

    /// <summary>
    /// Builder for InvoiceDetail (line items) with sensible defaults.
    /// </summary>
    public class InvoiceDetailBuilder
    {
        private Guid _invoiceDetailId = Guid.NewGuid();
        private Guid _invoiceId = Guid.Empty; // Must be set by parent InvoiceBuilder
        private string _item = "Service";
        private string _description = "Standard service";
        private DateTime? _serviceDate = DateTime.Now;
        private int _qty = 1;
        private decimal _rate = 100.00m;
        private decimal _amount = 100.00m;
        private Guid? _jobTicketId = null;

        public InvoiceDetailBuilder()
        {
        }

        public InvoiceDetailBuilder WithInvoiceDetailId(Guid id)
        {
            _invoiceDetailId = id;
            return this;
        }

        public InvoiceDetailBuilder WithInvoiceId(Guid invoiceId)
        {
            _invoiceId = invoiceId;
            return this;
        }

        public InvoiceDetailBuilder WithItem(string item)
        {
            _item = item;
            return this;
        }

        public InvoiceDetailBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public InvoiceDetailBuilder WithServiceDate(DateTime? serviceDate)
        {
            _serviceDate = serviceDate;
            return this;
        }

        public InvoiceDetailBuilder WithQty(int qty)
        {
            _qty = qty;
            return this;
        }

        public InvoiceDetailBuilder WithRate(decimal rate)
        {
            _rate = rate;
            return this;
        }

        public InvoiceDetailBuilder WithAmount(decimal amount)
        {
            _amount = amount;
            return this;
        }

        public InvoiceDetailBuilder WithJobTicketId(Guid? jobTicketId)
        {
            _jobTicketId = jobTicketId;
            return this;
        }

        public InvoiceDetail Build()
        {
            return new InvoiceDetail
            {
                InvoiceDetailId = _invoiceDetailId,
                InvoiceId = _invoiceId,
                Item = _item,
                Description = _description,
                ServiceDate = _serviceDate,
                Qty = _qty,
                Rate = _rate,
                Amount = _amount,
                JobTicketId = _jobTicketId
            };
        }
    }
}
```

**Usage Examples:**

```csharp
// Minimal invoice
var invoice = new InvoiceBuilder().Build();

// Invoice with single line item
var invoiceWithItem = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-001")
    .WithCustomerId(10)
    .WithSubTotal(500.00m)
    .WithTotalTax(50.00m)
    .WithGrandTotal(550.00m)
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Equipment Rental")
            .WithDescription("Excavator - 5 days")
            .WithQty(5)
            .WithRate(100.00m)
            .WithAmount(500.00m)
            .Build()
    )
    .Build();

// Invoice with multiple line items
var multiLineInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-002")
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Labor")
            .WithQty(40)
            .WithRate(50.00m)
            .WithAmount(2000.00m)
            .Build()
    )
    .WithLineItem(
        new InvoiceDetailBuilder()
            .WithItem("Equipment")
            .WithQty(10)
            .WithRate(150.00m)
            .WithAmount(1500.00m)
            .Build()
    )
    .WithSubTotal(3500.00m)
    .WithTotalTax(350.00m)
    .WithGrandTotal(3850.00m)
    .Build();

// Paid invoice
var paidInvoice = new InvoiceBuilder()
    .WithInvoiceNo("INV-2024-003")
    .AsPaid() // Automatically sets PaidStatus=1, PaymentDate=Now
    .Build();
```

---

### 5. Additional Builders (Brief Reference)

#### PurchaseOrderBuilder

```csharp
var purchaseOrder = new PurchaseOrderBuilder()
    .WithPurchaseOrderNo("PO-2024-001")
    .WithCustomerId(5)
    .WithVendorId(2)
    .WithSubTotal(5000.00m)
    .WithGrandTotal(5500.00m)
    .Build();

// With approval workflow
var approvedPO = new PurchaseOrderBuilder()
    .WithApprovedStatus(1)
    .WithApprovedDate(DateTime.Now)
    .Build();
```

#### EmployeeBuilder

```csharp
var employee = new EmployeeBuilder()
    .WithFirstName("Jane")
    .WithLastName("Smith")
    .WithEmailId("jane.smith@company.com")
    .WithIsDriver(true)
    .Build();

// Contractor
var contractor = new EmployeeBuilder()
    .WithIsContractor(true)
    .Build();
```

---

## Fixture Patterns

### Pattern 1: Class Fixture (Per-Test-Class Setup)

**Use Case:** Database seeding shared across all tests in a class

```csharp
using Xunit;
using Moq;
using Rogue.API.Tests.Builders;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Fixtures
{
    /// <summary>
    /// Fixture providing a fresh database context and common test users/projects.
    /// Used with [Collection] for per-class setup.
    /// </summary>
    public class DatabaseFixture : IDisposable
    {
        public RogueDbContext DbContext { get; private set; }
        public Guid AdminUserId { get; private set; }
        public Guid SupervisorUserId { get; private set; }
        public long DefaultCustomerId { get; private set; } = 1L;

        public DatabaseFixture()
        {
            // Initialize in-memory database
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            DbContext = new RogueDbContext(options);
            DbContext.Database.EnsureCreated();

            // Seed default test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            // Create admin user
            var adminUser = new UserBuilder()
                .WithFirstName("Admin")
                .WithApprovedStatus(1)
                .Build();
            AdminUserId = adminUser.ID;
            DbContext.Users.Add(adminUser);

            // Create supervisor user
            var supervisorUser = new UserBuilder()
                .WithFirstName("Supervisor")
                .WithSupervisorId(null)
                .Build();
            SupervisorUserId = supervisorUser.ID;
            DbContext.Users.Add(supervisorUser);

            DbContext.SaveChanges();
        }

        public void Dispose()
        {
            DbContext?.Dispose();
        }
    }
}

// Usage in test class
[Collection("Database collection")]
public class ProjectControllerTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public ProjectControllerTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateProject_WithValidData_ReturnsSuccess()
    {
        // All tests in this class share _fixture.DbContext with seeded data
        var project = new ProjectBuilder()
            .WithCustomerId(_fixture.DefaultCustomerId)
            .WithCreatedBy(_fixture.AdminUserId)
            .Build();

        _fixture.DbContext.Projects.Add(project);
        await _fixture.DbContext.SaveChangesAsync();

        Assert.NotNull(project.ProjectId);
    }
}
```

### Pattern 2: Collection Fixture (Shared Across Multiple Classes)

**Use Case:** Expensive setup (like test database) shared across test classes

```csharp
using Xunit;

namespace Rogue.API.Tests.Fixtures
{
    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // This class is never instantiated
        // It exists only to define the collection and link the fixture
    }

    // Usage in multiple test classes
    [Collection("Database collection")]
    public class UserRepositoryTests
    {
        private readonly DatabaseFixture _fixture;

        public UserRepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GetUserById_WithValidId_ReturnsUser()
        {
            var user = new UserBuilder().Build();
            _fixture.DbContext.Users.Add(user);
            await _fixture.DbContext.SaveChangesAsync();

            var repo = new UserRepo(_fixture.DbContext);
            var result = await repo.GetUserByIdAsync(user.ID);

            Assert.NotNull(result);
        }
    }

    [Collection("Database collection")]
    public class ProjectRepositoryTests
    {
        private readonly DatabaseFixture _fixture;

        public ProjectRepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GetProjectById_WithValidId_ReturnsProject()
        {
            var project = new ProjectBuilder().Build();
            _fixture.DbContext.Projects.Add(project);
            await _fixture.DbContext.SaveChangesAsync();

            var repo = new ProjectRepo(_fixture.DbContext);
            var result = await repo.GetProjectByIdAsync(project.ProjectId);

            Assert.NotNull(result);
        }
    }
}
```

### Pattern 3: Async Fixture (For Async Initialization)

**Use Case:** Async database setup (migrations, seeding)

```csharp
using Xunit;
using System.Threading.Tasks;

namespace Rogue.API.Tests.Fixtures
{
    public class AsyncDatabaseFixture : IAsyncLifetime
    {
        public RogueDbContext DbContext { get; private set; }

        public async Task InitializeAsync()
        {
            // Async setup code
            var options = new DbContextOptionsBuilder<RogueDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            DbContext = new RogueDbContext(options);
            await DbContext.Database.EnsureCreatedAsync();
            
            // Async seed
            await SeedTestDataAsync();
        }

        public async Task DisposeAsync()
        {
            if (DbContext != null)
            {
                await DbContext.DisposeAsync();
            }
        }

        private async Task SeedTestDataAsync()
        {
            var user = new UserBuilder().Build();
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();
        }
    }

    // Usage
    [Collection("Async database collection")]
    public class AsyncDatabaseTests : IClassFixture<AsyncDatabaseFixture>
    {
        private readonly AsyncDatabaseFixture _fixture;

        public AsyncDatabaseTests(AsyncDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Test_WithAsyncFixture()
        {
            // Fixture is already initialized and seeded
            var users = await _fixture.DbContext.Users.ToListAsync();
            Assert.NotEmpty(users);
        }
    }
}
```

---

## Best Practices

### 1. Sensible Defaults Convention

**Rule:** Every builder property must have a default that makes a valid, usable entity.

```csharp
// Good: Defaults allow minimal setup
var user = new UserBuilder().Build();
Assert.NotNull(user.ID);
Assert.NotNull(user.FirstName);
Assert.True(user.IsEnable);

// Bad: Builder requires too many overwrites
var poorBuilder = new UserBuilder()
    .WithFirstName("Test")
    .WithLastName("User")
    .WithEmailId("test@example.com")
    .WithPassword("hash")
    .WithBranchLocationId(1)
    .WithStatus(1)
    .WithIsEnable(true)
    .Build();
```

### 2. Immutability Pattern

**Rule:** Builders create new instances; don't mutate existing objects.

```csharp
// Good: Each Build() returns a new instance
var user1 = new UserBuilder().WithFirstName("Alice").Build();
var user2 = new UserBuilder().WithFirstName("Bob").Build();
Assert.NotEqual(user1.ID, user2.ID);

// Bad: Modifying builder state
var builder = new UserBuilder();
var user1 = builder.WithFirstName("Alice").Build();
var user2 = builder.WithFirstName("Bob").Build();
// Both users might share state
```

### 3. Composition Over Inheritance

**Rule:** Use composition (builders calling other builders) instead of inheritance.

```csharp
// Good: Composition
var invoice = new InvoiceBuilder()
    .WithLineItem(new InvoiceDetailBuilder().Build())
    .Build();

// Avoid: Deep inheritance hierarchies
public class AdvancedInvoiceBuilder : InvoiceBuilder { }
public class ComplexInvoiceBuilder : AdvancedInvoiceBuilder { }
```

### 4. Separation of Concerns

**Rule:** Builders only build entities; keep repository/service mocking separate.

```csharp
// Good: Builder builds entity, fixture handles database
var user = new UserBuilder().Build(); // Entity created
_fixture.DbContext.Users.Add(user);   // Database interaction
await _fixture.DbContext.SaveChangesAsync();

// Bad: Builder does too much
public class UserBuilder
{
    public async Task<User> BuildAndSaveAsync(RogueDbContext db)
    {
        // Too much responsibility
    }
}
```

### 5. Documentation Comments

**Rule:** Every public builder method needs XML documentation.

```csharp
/// <summary>Set billing rate (hourly wage). Defaults to $50.00/hr.</summary>
/// <remarks>
/// Used for calculating labor charges on job tickets.
/// Cannot be negative. Standard rates: $25-150/hr depending on role.
/// </remarks>
public UserBuilder WithBillingRate(decimal rate)
{
    _billingRate = rate;
    return this;
}
```

### 6. Validation in Build() Method

**Rule:** Call any required validation in Build(), not in builder methods.

```csharp
public User Build()
{
    // Validate at build time
    if (string.IsNullOrWhiteSpace(_emailId))
        throw new InvalidOperationException("EmailId is required");
    
    if (_billingRate < 0)
        throw new InvalidOperationException("BillingRate cannot be negative");

    return new User { /* ... */ };
}

// Usage
try
{
    var user = new UserBuilder()
        .WithBillingRate(-50) // Invalid
        .Build();
}
catch (InvalidOperationException ex)
{
    Assert.Contains("cannot be negative", ex.Message);
}
```

### 7. Test Data Randomization

**Rule:** Use Bogus library for realistic, random test data when appropriate.

```csharp
using Bogus;

public class RealisticUserBuilder
{
    private readonly Faker<User> _faker;

    public RealisticUserBuilder()
    {
        _faker = new Faker<User>()
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.EmailId, f => f.Internet.Email())
            .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber());
    }

    public User BuildRandom()
    {
        return _faker.Generate();
    }
}

// Usage: Generate 10 unique users
var users = Enumerable.Range(0, 10)
    .Select(_ => new RealisticUserBuilder().BuildRandom())
    .ToList();
```

### 8. Collection Initialization

**Rule:** Provide convenient methods for building collections.

```csharp
public class InvoiceBuilder
{
    private List<InvoiceDetail> _lineItems = new();

    public InvoiceBuilder WithLineItem(InvoiceDetail item)
    {
        _lineItems.Add(item);
        return this;
    }

    public InvoiceBuilder WithLineItems(params InvoiceDetail[] items)
    {
        _lineItems.AddRange(items);
        return this;
    }

    // Convenience method
    public InvoiceBuilder WithStandardLineItems()
    {
        return WithLineItem(new InvoiceDetailBuilder().Build())
            .WithLineItem(new InvoiceDetailBuilder().WithQty(2).Build());
    }
}

// Usage
var invoice = new InvoiceBuilder()
    .WithStandardLineItems()
    .Build();
```

---

## Advanced Scenarios

### Scenario 1: Building Complex Job Tickets with Multiple Details

```csharp
[Fact]
public async Task CreateJobTicket_WithComplexDetails_CalculatesTotals()
{
    // Build a job ticket with employee, material, and equipment charges
    var jobTicket = new JobTicketBuilder()
        .WithJobTicketNo("JT-COMPLEX-001")
        .WithEmployeeDetailTotalAmount(1500.00m) // 30 hours @ $50/hr
        .WithMaterialDetailTotalAmount(2000.00m)  // Materials
        .WithEquipmentDetailTotalAmount(800.00m)  // Equipment rental
        .WithTaxPercentage(10.00m)
        .WithTotalJobTicketAmount(4300.00m)       // Sum of above
        .WithTotalJobTicketTax(430.00m)           // 10% tax
        .Build();

    _context.JobTickets.Add(jobTicket);
    await _context.SaveChangesAsync();

    // Verify totals are correctly calculated
    var retrieved = await _context.JobTickets
        .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);

    Assert.Equal(4300.00m, retrieved.TotalJobTicketAmount);
    Assert.Equal(430.00m, retrieved.TotalJobTicketTax);
}
```

### Scenario 2: Building Related Entity Hierarchies

```csharp
[Fact]
public async Task CreateProject_WithLinkedJobTickets_MaintainsRelationships()
{
    var projectId = Guid.NewGuid();
    
    var project = new ProjectBuilder()
        .WithProjectId(projectId)
        .WithProjectName("Multi-Phase Construction")
        .Build();

    var jobTicket1 = new JobTicketBuilder()
        .WithProjectId(projectId)
        .WithJobTicketNo("JT-PHASE1")
        .Build();

    var jobTicket2 = new JobTicketBuilder()
        .WithProjectId(projectId)
        .WithJobTicketNo("JT-PHASE2")
        .Build();

    _context.Projects.Add(project);
    _context.JobTickets.AddRange(jobTicket1, jobTicket2);
    await _context.SaveChangesAsync();

    var projectWithTickets = await _context.Projects
        .Include(p => p.JobTickets)
        .FirstOrDefaultAsync(p => p.ProjectId == projectId);

    Assert.NotNull(projectWithTickets);
    Assert.Equal(2, projectWithTickets.JobTickets.Count);
}
```

### Scenario 3: Testing Approval Workflows

```csharp
[Theory]
[InlineData(1, true)]  // Approved
[InlineData(0, false)] // Pending
[InlineData(-1, false)] // Rejected
public async Task Project_ApprovalStatus_AffectsInvoicing(int status, bool shouldInvoice)
{
    var project = new ProjectBuilder()
        .WithApprovedStatus(status)
        .Build();

    var invoice = new InvoiceBuilder()
        .WithCustomerId(project.CustomerId)
        .Build();

    // Simulate approval-dependent logic
    var canInvoice = project.ApprovedStatus == 1;
    Assert.Equal(shouldInvoice, canInvoice);
}
```

### Scenario 4: Parametric Test Data

```csharp
[Theory]
[MemberData(nameof(ProjectBudgetScenarios))]
public void ProjectBudget_VariousScenarios_CalculatesCorrectly(
    decimal cost, decimal margin, decimal expectedPrice)
{
    var project = new ProjectBuilder()
        .WithTotalRawUnitCost(cost)
        .WithProfitMarginPercentage(margin)
        .WithTotalPriceToCustomer(expectedPrice)
        .Build();

    Assert.Equal(expectedPrice, project.TotalPriceToCustomer);
}

public static IEnumerable<object[]> ProjectBudgetScenarios()
{
    yield return new object[] { 10000m, 10m, 11000m };   // 10% profit
    yield return new object[] { 5000m, 15m, 5750m };     // 15% profit
    yield return new object[] { 20000m, 20m, 24000m };   // 20% profit
}
```

---

## Troubleshooting

### Issue 1: "Builder doesn't have required property X"

**Cause:** Entity model changed but builder wasn't updated.

**Solution:** Review entity's new properties and add builder methods:

```csharp
// After entity adds new property
public string NewProperty { get; set; }

// Add to builder
private string _newProperty = "default";

public BuilderClass WithNewProperty(string value)
{
    _newProperty = value;
    return this;
}

// Add to Build() method
public Entity Build()
{
    return new Entity
    {
        // ...
        NewProperty = _newProperty
    };
}
```

### Issue 2: "Tests fail with foreign key constraint violations"

**Cause:** Parent entity doesn't exist when building child entity.

**Solution:** Ensure parent is seeded before child:

```csharp
// Good: Parent first, then child
var project = new ProjectBuilder().Build();
_fixture.DbContext.Projects.Add(project);
await _fixture.DbContext.SaveChangesAsync();

var jobTicket = new JobTicketBuilder()
    .WithProjectId(project.ProjectId)
    .Build();
_fixture.DbContext.JobTickets.Add(jobTicket);
await _fixture.DbContext.SaveChangesAsync();

// Bad: Child without parent
var orphanTicket = new JobTicketBuilder()
    .WithProjectId(Guid.NewGuid()) // Non-existent parent
    .Build();
_fixture.DbContext.JobTickets.Add(orphanTicket);
// Will fail on SaveChangesAsync
```

### Issue 3: "Builder doesn't reset between tests"

**Cause:** Builder state persists across test instances.

**Solution:** Ensure each test creates a new builder instance:

```csharp
// Good: New instance per test
[Fact]
public void Test1()
{
    var user = new UserBuilder().WithFirstName("Alice").Build();
}

[Fact]
public void Test2()
{
    var user = new UserBuilder().WithFirstName("Bob").Build(); // Fresh instance
}

// Bad: Reusing builder
private UserBuilder _sharedBuilder = new();

[Fact]
public void Test1()
{
    var user = _sharedBuilder.WithFirstName("Alice").Build();
}

[Fact]
public void Test2()
{
    var user = _sharedBuilder.WithFirstName("Bob").Build(); // May be contaminated
}
```

### Issue 4: "Decimal precision issues in financial calculations"

**Cause:** Using float instead of decimal for money values.

**Solution:** Always use `decimal` with proper scale:

```csharp
// Good: Decimal with explicit precision
_billingRate = 50.00m;  // Always use 'm' suffix
_taxAmount = (100 * 0.1m).ToString("F2"); // Two decimal places

// Bad: Float for money
_billingRate = 50.00;   // This is a double
_taxAmount = 100 * 0.1; // Floating-point precision errors
```

---

## Summary & Quick Reference

| Pattern | Use Case | Example |
|---------|----------|---------|
| **UserBuilder** | Creating test users, employees, supervisors | `new UserBuilder().WithEmailId("test@company.com").Build()` |
| **ProjectBuilder** | Building projects with budget/pricing | `new ProjectBuilder().WithTotalRawUnitCost(50000).Build()` |
| **JobTicketBuilder** | Creating job tickets with detail totals | `new JobTicketBuilder().WithEmployeeDetailTotalAmount(1500).Build()` |
| **InvoiceBuilder** | Building invoices with line items | `new InvoiceBuilder().WithLineItem(...).Build()` |
| **IClassFixture** | Per-test-class database setup | `[IClassFixture<DatabaseFixture>]` |
| **ICollectionFixture** | Shared database across multiple classes | `[Collection("Database collection")]` |
| **IAsyncLifetime** | Async setup/teardown | `InitializeAsync()` / `DisposeAsync()` |

**Key Principles:**
1. **Sensible defaults** reduce boilerplate
2. **Fluent API** improves readability
3. **Fixtures** manage expensive setup
4. **Composition** handles complex scenarios
5. **Documentation** makes builders discoverable

---

**File Location:** `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\testing\TEST_DATA_BUILDERS.md`  
**Last Updated:** 2025-11-18  
**Maintainer:** Test Automation Team
