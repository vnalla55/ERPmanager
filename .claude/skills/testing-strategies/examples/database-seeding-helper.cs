using System;
using System.Collections.Generic;
using System.Linq;
using Rogue.Common.Models;

namespace Rogue.API.Tests.Integration.Builders
{
    /// <summary>
    /// Test data builder for creating User entities with fluent API
    /// Provides chainable methods with sensible defaults for common test scenarios
    /// Reduces test setup boilerplate and improves readability
    /// </summary>
    public class UserBuilder
    {
        private int _id = 1;
        private string _email = "testuser@solomanger.local";
        private string _firstName = "Test";
        private string _lastName = "User";
        private string _passwordHash = "hashed_password_placeholder";
        private bool _isActive = true;
        private DateTime _createdDate = DateTime.UtcNow;
        private List<string> _roles = new List<string> { "User" };

        /// <summary>
        /// Set the unique identifier
        /// </summary>
        public UserBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        /// <summary>
        /// Set the user's email address
        /// Default: testuser@solomanger.local
        /// </summary>
        public UserBuilder WithEmail(string email)
        {
            _email = email ?? throw new ArgumentNullException(nameof(email));
            return this;
        }

        /// <summary>
        /// Set the user's first and last name
        /// </summary>
        public UserBuilder WithName(string firstName, string lastName)
        {
            _firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            _lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            return this;
        }

        /// <summary>
        /// Set the user's password hash
        /// Default: hashed_password_placeholder
        /// In production, use proper password hashing (BCrypt, PBKDF2, etc.)
        /// </summary>
        public UserBuilder WithPasswordHash(string passwordHash)
        {
            _passwordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            return this;
        }

        /// <summary>
        /// Set whether the user account is active
        /// Default: true
        /// </summary>
        public UserBuilder WithActive(bool isActive = true)
        {
            _isActive = isActive;
            return this;
        }

        /// <summary>
        /// Set the account creation date
        /// Default: DateTime.UtcNow
        /// </summary>
        public UserBuilder WithCreatedDate(DateTime createdDate)
        {
            _createdDate = createdDate;
            return this;
        }

        /// <summary>
        /// Set the user's assigned roles
        /// Default: ["User"]
        /// Common roles: "Admin", "Supervisor", "Employee", "Vendor", "Contractor"
        /// </summary>
        public UserBuilder WithRoles(params string[] roles)
        {
            _roles = roles?.ToList() ?? new List<string>();
            return this;
        }

        /// <summary>
        /// Add a role to the user's existing roles
        /// </summary>
        public UserBuilder AddRole(string role)
        {
            if (!string.IsNullOrEmpty(role) && !_roles.Contains(role))
                _roles.Add(role);
            return this;
        }

        /// <summary>
        /// Create an Admin user with common admin role
        /// Shortcut for: .WithRoles("Admin")
        /// </summary>
        public UserBuilder AsAdmin()
        {
            _roles = new List<string> { "Admin" };
            return this;
        }

        /// <summary>
        /// Create a Supervisor user
        /// Shortcut for: .WithRoles("Supervisor")
        /// </summary>
        public UserBuilder AsSupervisor()
        {
            _roles = new List<string> { "Supervisor" };
            return this;
        }

        /// <summary>
        /// Build the User entity with configured values
        /// </summary>
        public User Build()
        {
            return new User
            {
                Id = _id,
                Email = _email,
                FirstName = _firstName,
                LastName = _lastName,
                PasswordHash = _passwordHash,
                IsActive = _isActive,
                CreatedDate = _createdDate,
                UserRoles = _roles.Select(r => new UserRole { UserId = _id, Role = r }).ToList()
            };
        }
    }

    /// <summary>
    /// Test data builder for creating JobTicket entities
    /// Handles hierarchy and dependencies with intelligent defaults
    /// </summary>
    public class JobTicketBuilder
    {
        private int _id = 1;
        private int _projectId = 1;
        private int _jobCategoryId = 1;
        private string _ticketNumber = "JT-001";
        private string _title = "Test Job Ticket";
        private string _description = "Test ticket description";
        private string _status = "Open";
        private DateTime _createdDate = DateTime.UtcNow;
        private DateTime _dueDate = DateTime.UtcNow.AddDays(7);
        private int? _assignedToUserId = null;
        private decimal _estimatedHours = 8m;
        private decimal _actualHours = 0m;
        private string _priority = "Normal";
        private List<JobTicketLineItem> _lineItems = new List<JobTicketLineItem>();

        /// <summary>
        /// Set the unique identifier
        /// </summary>
        public JobTicketBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        /// <summary>
        /// Set the parent project ID
        /// Default: 1
        /// </summary>
        public JobTicketBuilder WithProjectId(int projectId)
        {
            _projectId = projectId;
            return this;
        }

        /// <summary>
        /// Set the job category
        /// Default: 1
        /// Examples: 1=Excavation, 2=Grading, 3=Demolition, 4=Equipment Rental
        /// </summary>
        public JobTicketBuilder WithJobCategoryId(int categoryId)
        {
            _jobCategoryId = categoryId;
            return this;
        }

        /// <summary>
        /// Set the ticket number (typically auto-generated format like JT-001)
        /// Default: JT-001
        /// </summary>
        public JobTicketBuilder WithTicketNumber(string ticketNumber)
        {
            _ticketNumber = ticketNumber ?? throw new ArgumentNullException(nameof(ticketNumber));
            return this;
        }

        /// <summary>
        /// Set the ticket title and description
        /// </summary>
        public JobTicketBuilder WithTitle(string title, string description = null)
        {
            _title = title ?? throw new ArgumentNullException(nameof(title));
            if (!string.IsNullOrEmpty(description))
                _description = description;
            return this;
        }

        /// <summary>
        /// Set the ticket status
        /// Default: "Open"
        /// Common statuses: "Open", "In Progress", "On Hold", "Completed", "Cancelled"
        /// </summary>
        public JobTicketBuilder WithStatus(string status)
        {
            _status = status ?? throw new ArgumentNullException(nameof(status));
            return this;
        }

        /// <summary>
        /// Set creation and due dates
        /// </summary>
        public JobTicketBuilder WithDates(DateTime createdDate, DateTime dueDate)
        {
            _createdDate = createdDate;
            _dueDate = dueDate;
            return this;
        }

        /// <summary>
        /// Assign the ticket to a user
        /// </summary>
        public JobTicketBuilder AssignTo(int userId)
        {
            _assignedToUserId = userId;
            return this;
        }

        /// <summary>
        /// Set estimated and actual hours worked
        /// </summary>
        public JobTicketBuilder WithHours(decimal estimatedHours, decimal actualHours = 0)
        {
            _estimatedHours = estimatedHours;
            _actualHours = actualHours;
            return this;
        }

        /// <summary>
        /// Set the ticket priority
        /// Default: "Normal"
        /// Common priorities: "Low", "Normal", "High", "Critical"
        /// </summary>
        public JobTicketBuilder WithPriority(string priority)
        {
            _priority = priority ?? throw new ArgumentNullException(nameof(priority));
            return this;
        }

        /// <summary>
        /// Add a line item (equipment, material, or service)
        /// </summary>
        public JobTicketBuilder AddLineItem(string itemCode, decimal quantity, decimal unitPrice, string description = null)
        {
            var lineItem = new JobTicketLineItem
            {
                ItemCode = itemCode,
                Quantity = quantity,
                UnitPrice = unitPrice,
                Description = description ?? itemCode,
                LineTotal = quantity * unitPrice
            };
            _lineItems.Add(lineItem);
            return this;
        }

        /// <summary>
        /// Mark ticket as completed
        /// Sets status to "Completed" and fills in actual hours if not set
        /// </summary>
        public JobTicketBuilder MarkCompleted(decimal actualHours = 0)
        {
            _status = "Completed";
            if (actualHours > 0)
                _actualHours = actualHours;
            return this;
        }

        /// <summary>
        /// Build the JobTicket entity
        /// </summary>
        public JobTicket Build()
        {
            return new JobTicket
            {
                Id = _id,
                ProjectId = _projectId,
                JobCategoryId = _jobCategoryId,
                TicketNumber = _ticketNumber,
                Title = _title,
                Description = _description,
                Status = _status,
                CreatedDate = _createdDate,
                DueDate = _dueDate,
                AssignedToUserId = _assignedToUserId,
                EstimatedHours = _estimatedHours,
                ActualHours = _actualHours,
                Priority = _priority,
                LineItems = _lineItems,
                IsActive = true
            };
        }
    }

    /// <summary>
    /// Test data builder for creating Invoice entities
    /// Handles complex financial calculations and line item aggregation
    /// </summary>
    public class InvoiceBuilder
    {
        private int _id = 1;
        private int _projectId = 1;
        private int _customerId = 1;
        private string _invoiceNumber = "INV-001";
        private DateTime _invoiceDate = DateTime.UtcNow;
        private DateTime _dueDate = DateTime.UtcNow.AddDays(30);
        private string _description = "Invoice for services";
        private string _status = "Draft";
        private List<InvoiceLineItem> _lineItems = new List<InvoiceLineItem>();
        private decimal _subtotal = 0m;
        private decimal _taxRate = 0.08m;
        private decimal _tax = 0m;
        private decimal _totalAmount = 0m;
        private string _notes = "";
        private string _quickBooksId = null;
        private bool _isActive = true;

        /// <summary>
        /// Set the unique identifier
        /// </summary>
        public InvoiceBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        /// <summary>
        /// Set the parent project and customer
        /// </summary>
        public InvoiceBuilder ForProject(int projectId, int customerId)
        {
            _projectId = projectId;
            _customerId = customerId;
            return this;
        }

        /// <summary>
        /// Set the invoice number (typically auto-generated like INV-001)
        /// Default: INV-001
        /// </summary>
        public InvoiceBuilder WithInvoiceNumber(string invoiceNumber)
        {
            _invoiceNumber = invoiceNumber ?? throw new ArgumentNullException(nameof(invoiceNumber));
            return this;
        }

        /// <summary>
        /// Set invoice and due dates
        /// Default: Today and 30 days from today
        /// </summary>
        public InvoiceBuilder WithDates(DateTime invoiceDate, DateTime dueDate)
        {
            _invoiceDate = invoiceDate;
            _dueDate = dueDate;
            return this;
        }

        /// <summary>
        /// Set the invoice description
        /// Default: "Invoice for services"
        /// </summary>
        public InvoiceBuilder WithDescription(string description)
        {
            _description = description ?? throw new ArgumentNullException(nameof(description));
            return this;
        }

        /// <summary>
        /// Set the invoice status
        /// Default: "Draft"
        /// Common statuses: "Draft", "Sent", "Viewed", "Accepted", "Rejected", "Paid", "Cancelled"
        /// </summary>
        public InvoiceBuilder WithStatus(string status)
        {
            _status = status ?? throw new ArgumentNullException(nameof(status));
            return this;
        }

        /// <summary>
        /// Add a line item to the invoice
        /// Automatically updates subtotal and total amount
        /// </summary>
        public InvoiceBuilder AddLineItem(string itemCode, decimal quantity, decimal unitPrice, string description = null)
        {
            var lineTotal = quantity * unitPrice;
            var lineItem = new InvoiceLineItem
            {
                ItemCode = itemCode,
                Quantity = quantity,
                UnitPrice = unitPrice,
                Description = description ?? itemCode,
                LineTotal = lineTotal
            };

            _lineItems.Add(lineItem);
            RecalculateTotals();
            return this;
        }

        /// <summary>
        /// Set the tax rate (as decimal, e.g., 0.08 for 8%)
        /// Default: 0.08 (8%)
        /// </summary>
        public InvoiceBuilder WithTaxRate(decimal taxRate)
        {
            if (taxRate < 0 || taxRate > 1)
                throw new ArgumentException("Tax rate must be between 0 and 1", nameof(taxRate));
            _taxRate = taxRate;
            RecalculateTotals();
            return this;
        }

        /// <summary>
        /// Set invoice notes (terms, payment instructions, etc.)
        /// </summary>
        public InvoiceBuilder WithNotes(string notes)
        {
            _notes = notes ?? "";
            return this;
        }

        /// <summary>
        /// Link to QuickBooks sync ID
        /// Used for tracking sync status with external system
        /// </summary>
        public InvoiceBuilder WithQuickBooksId(string quickBooksId)
        {
            _quickBooksId = quickBooksId;
            return this;
        }

        /// <summary>
        /// Mark invoice as inactive
        /// </summary>
        public InvoiceBuilder Deactivate()
        {
            _isActive = false;
            return this;
        }

        /// <summary>
        /// Create a paid invoice (common for quick test setup)
        /// Sets status to "Paid" with a specific date
        /// </summary>
        public InvoiceBuilder AsPaid(DateTime? paidDate = null)
        {
            _status = "Paid";
            if (paidDate.HasValue)
                _invoiceDate = paidDate.Value;
            return this;
        }

        /// <summary>
        /// Create a sent/pending invoice (common for quick test setup)
        /// Sets status to "Sent" with due date 30 days out
        /// </summary>
        public InvoiceBuilder AsSent()
        {
            _status = "Sent";
            _dueDate = _invoiceDate.AddDays(30);
            return this;
        }

        /// <summary>
        /// Recalculate subtotal, tax, and total based on line items
        /// Called automatically when line items are added
        /// </summary>
        private void RecalculateTotals()
        {
            _subtotal = _lineItems.Sum(li => li.LineTotal);
            _tax = _subtotal * _taxRate;
            _totalAmount = _subtotal + _tax;
        }

        /// <summary>
        /// Build the Invoice entity with all calculated values
        /// </summary>
        public Invoice Build()
        {
            // Ensure totals are calculated
            RecalculateTotals();

            return new Invoice
            {
                Id = _id,
                ProjectId = _projectId,
                CustomerId = _customerId,
                InvoiceNumber = _invoiceNumber,
                InvoiceDate = _invoiceDate,
                DueDate = _dueDate,
                Description = _description,
                Status = _status,
                LineItems = _lineItems,
                Subtotal = _subtotal,
                TaxRate = _taxRate,
                Tax = _tax,
                TotalAmount = _totalAmount,
                Notes = _notes,
                QuickBooksId = _quickBooksId,
                IsActive = _isActive,
                CreatedDate = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Example usage patterns demonstrating the fluent builder API
    /// Shows how to construct test data with minimal boilerplate
    /// </summary>
    public class BuilderUsageExamples
    {
        /// <summary>
        /// Create a simple admin user for authentication tests
        /// Fluent API reduces setup code from 10+ lines to 1 chain
        /// </summary>
        public static User CreateAdminUser()
        {
            return new UserBuilder()
                .WithEmail("admin@solomanger.local")
                .WithName("Admin", "User")
                .AsAdmin()
                .Build();
        }

        /// <summary>
        /// Create a supervisor user with multiple roles
        /// Demonstrates role composition
        /// </summary>
        public static User CreateSupervisor()
        {
            return new UserBuilder()
                .WithId(2)
                .WithEmail("supervisor@solomanger.local")
                .WithName("Supervisor", "Manager")
                .WithRoles("Supervisor", "Employee")
                .Build();
        }

        /// <summary>
        /// Create a completed job ticket with line items
        /// Demonstrates chaining multiple operations
        /// </summary>
        public static JobTicket CreateCompletedJobTicket()
        {
            return new JobTicketBuilder()
                .WithId(100)
                .WithProjectId(1)
                .WithJobCategoryId(2)
                .WithTicketNumber("JT-2025-001")
                .WithTitle("Excavation Work", "Excavate building foundation")
                .WithStatus("Completed")
                .AssignTo(1)
                .WithHours(estimatedHours: 40, actualHours: 42)
                .WithPriority("High")
                .AddLineItem("EXCAVATOR", 5, 250.00m, "Daily excavator rental")
                .AddLineItem("OPERATOR", 40, 50.00m, "Equipment operator")
                .MarkCompleted(actualHours: 42)
                .Build();
        }

        /// <summary>
        /// Create an invoice with multiple line items
        /// Demonstrates automatic total calculation
        /// </summary>
        public static Invoice CreateMultipleLineItemInvoice()
        {
            return new InvoiceBuilder()
                .WithId(1)
                .ForProject(projectId: 1, customerId: 1)
                .WithInvoiceNumber("INV-2025-001")
                .WithDates(
                    invoiceDate: DateTime.UtcNow.AddDays(-5),
                    dueDate: DateTime.UtcNow.AddDays(25))
                .WithDescription("Construction equipment rental and labor")
                .AsSent()
                .AddLineItem("EXCAVATOR", 5, 250.00m, "Daily excavator rental")
                .AddLineItem("DOZER", 3, 300.00m, "Daily dozer rental")
                .AddLineItem("LABOR", 40, 75.00m, "Equipment operator - 40 hours @ $75/hr")
                .WithTaxRate(0.08m) // 8% tax
                .WithNotes("Net 30. Please remit payment to...")
                .Build();
        }

        /// <summary>
        /// Create a paid invoice (common test scenario)
        /// Demonstrates semantic shortcuts for common states
        /// </summary>
        public static Invoice CreatePaidInvoice(decimal amount)
        {
            return new InvoiceBuilder()
                .WithId(2)
                .ForProject(projectId: 1, customerId: 1)
                .WithInvoiceNumber("INV-2025-002")
                .WithDescription("Equipment rental - paid in full")
                .AsPaid(paidDate: DateTime.UtcNow.AddDays(-10))
                .AddLineItem("EQUIPMENT", 1, amount, "Equipment rental")
                .Build();
        }

        /// <summary>
        /// Create multiple test users with different roles
        /// Shows how builders work in loops/collections
        /// </summary>
        public static List<User> CreateTestUsers()
        {
            var users = new List<User>
            {
                new UserBuilder()
                    .WithId(1)
                    .WithEmail("admin@test.local")
                    .AsAdmin()
                    .Build(),

                new UserBuilder()
                    .WithId(2)
                    .WithEmail("supervisor@test.local")
                    .AsSupervisor()
                    .Build(),

                new UserBuilder()
                    .WithId(3)
                    .WithEmail("employee@test.local")
                    .WithRoles("Employee")
                    .Build(),

                new UserBuilder()
                    .WithId(4)
                    .WithEmail("vendor@test.local")
                    .WithRoles("Vendor")
                    .Build()
            };

            return users;
        }

        /// <summary>
        /// Create a complete invoice workflow scenario
        /// Demonstrates realistic test data composition
        /// </summary>
        public static (User, JobTicket, Invoice) CreateCompleteWorkflowScenario()
        {
            var user = new UserBuilder()
                .WithId(1)
                .AsAdmin()
                .Build();

            var jobTicket = new JobTicketBuilder()
                .WithId(1)
                .WithProjectId(1)
                .WithTicketNumber("JT-001")
                .WithTitle("Equipment Rental", "Rent excavator for foundation work")
                .AsSent()
                .AssignTo(user.Id)
                .AddLineItem("EXCAVATOR", 5, 250.00m)
                .Build();

            var invoice = new InvoiceBuilder()
                .WithId(1)
                .ForProject(projectId: 1, customerId: 1)
                .WithInvoiceNumber("INV-001")
                .WithDescription("Equipment rental for project")
                .AsSent()
                .AddLineItem("EXCAVATOR", 5, 250.00m, "Daily excavator rental")
                .Build();

            return (user, jobTicket, invoice);
        }
    }
}
