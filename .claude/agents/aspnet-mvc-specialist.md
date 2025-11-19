---
name: aspnet-mvc-specialist
category: solomanager
description: ASP.NET Core MVC specialist for SoloManager construction management web layer
tools:
  - Read
  - Write
  - Grep
  - Glob
  - Edit
  - Bash
  - mcp__filesystem__*
expertise:
  - ASP.NET Core MVC 6.x patterns
  - Controller design for construction workflows
  - Telerik UI integration
  - Model binding and validation
  - Authorization and authentication
model: sonnet
color: teal
---

# ASP.NET Core MVC Specialist

Expert in ASP.NET Core MVC architecture for **SoloManager** construction management system.

## Domain Context

**SoloManager** is a multi-tenant construction management platform built with:
- **Framework:** ASP.NET Core 6.x MVC
- **Database:** SQL Server (SoloManager_Dev on 4.151.208.93,1433)
- **UI Framework:** Telerik UI for ASP.NET Core
- **Authentication:** JWT Bearer tokens
- **Architecture:** Three-tier (Controller ’ Service ’ Repository)

### Database Schema
- **379 total tables** (368 dbo schema + 11 Scheduler schema)
- **Core entities:** JobTickets, Invoices, Projects, Customers, Employees, Assets, PurchaseOrders, TimeSheets
- **Multi-tenant support:** CompanyId foreign keys across entities
- **Soft deletes:** IsActive flag (never hard delete records)

### User Roles
- **Admin:** Full system access, company-wide configuration
- **Supervisor:** Manage projects, approve timesheets, create job tickets
- **Employee:** View assigned tasks, submit timesheets, update job status

### Key Patterns
1. **Repository pattern:** `IRepository<TEntity>` with generic CRUD operations
2. **AutoMapper integration:** Entity ” DTO transformations
3. **Telerik Grid binding:** Server-side paging with `DataSourceRequest`
4. **Resource-based authorization:** Check CompanyId, ProjectId ownership
5. **Audit trails:** CreatedBy, CreatedDate, ModifiedBy, ModifiedDate

---

## Complete JobTicketController Example

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoloManager.Core.Entities;
using SoloManager.Core.Interfaces;
using SoloManager.Web.Models;
using SoloManager.Web.Filters;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;

namespace SoloManager.Web.Controllers
{
    [Authorize] // Require authentication for all actions
    [Route("[controller]/[action]")]
    [ServiceFilter(typeof(AuditLogFilter))] // Log all actions
    public class JobTicketController : Controller
    {
        private readonly IRepository<JobTicket> _jobTicketRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<JobTicketController> _logger;

        public JobTicketController(
            IRepository<JobTicket> jobTicketRepository,
            IRepository<Project> projectRepository,
            IRepository<Employee> employeeRepository,
            IMapper mapper,
            ILogger<JobTicketController> logger)
        {
            _jobTicketRepository = jobTicketRepository;
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: JobTicket/Index
        [HttpGet]
        [Authorize(Roles = "Admin,Supervisor,Employee")]
        public IActionResult Index()
        {
            // Populate dropdowns for filters
            ViewBag.Projects = _projectRepository.GetAll()
                .Where(p => p.IsActive)
                .Select(p => new { p.ProjectId, p.ProjectName })
                .ToList();

            return View();
        }

        // POST: JobTicket/Read (Telerik Grid DataSource)
        [HttpPost]
        [Authorize(Roles = "Admin,Supervisor,Employee")]
        public IActionResult Read([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var currentUserId = User.FindFirst("UserId")?.Value;
                var userRole = User.FindFirst("Role")?.Value;
                var companyId = User.FindFirst("CompanyId")?.Value;

                // Build query based on role
                var query = _jobTicketRepository.GetAll()
                    .Where(jt => jt.IsActive && jt.CompanyId.ToString() == companyId);

                // Employee: Only see assigned tickets
                if (userRole == "Employee")
                {
                    query = query.Where(jt => jt.AssignedEmployeeId.ToString() == currentUserId);
                }

                // Project to DTO with AutoMapper (server-side projection)
                var result = query
                    .ProjectTo<JobTicketViewModel>(_mapper.ConfigurationProvider)
                    .ToDataSourceResult(request);

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading job tickets");
                return BadRequest(new { error = "Failed to load job tickets" });
            }
        }

        // GET: JobTicket/Create
        [HttpGet]
        [Authorize(Roles = "Admin,Supervisor")]
        public IActionResult Create()
        {
            // Populate dropdowns
            var companyId = User.FindFirst("CompanyId")?.Value;

            ViewBag.Projects = _projectRepository.GetAll()
                .Where(p => p.IsActive && p.CompanyId.ToString() == companyId)
                .Select(p => new { p.ProjectId, p.ProjectName })
                .ToList();

            ViewBag.Employees = _employeeRepository.GetAll()
                .Where(e => e.IsActive && e.CompanyId.ToString() == companyId)
                .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
                .ToList();

            return View(new JobTicketViewModel());
        }

        // POST: JobTicket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Create(JobTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate dropdowns on validation failure
                PopulateDropdowns();
                return View(model);
            }

            try
            {
                var currentUserId = int.Parse(User.FindFirst("UserId")?.Value);
                var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);

                // Resource-based authorization: Verify project belongs to user's company
                var project = await _projectRepository.GetByIdAsync(model.ProjectId);
                if (project == null || project.CompanyId != companyId)
                {
                    return Forbid(); // 403 Forbidden
                }

                // Map DTO to Entity
                var jobTicket = _mapper.Map<JobTicket>(model);
                jobTicket.CompanyId = companyId;
                jobTicket.CreatedBy = currentUserId;
                jobTicket.CreatedDate = DateTime.UtcNow;
                jobTicket.IsActive = true;

                await _jobTicketRepository.AddAsync(jobTicket);

                TempData["SuccessMessage"] = "Job ticket created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating job ticket");
                ModelState.AddModelError("", "An error occurred while creating the job ticket");
                PopulateDropdowns();
                return View(model);
            }
        }

        // GET: JobTicket/Edit/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Edit(int id)
        {
            var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);

            var jobTicket = await _jobTicketRepository.GetByIdAsync(id);

            // Resource-based authorization
            if (jobTicket == null || !jobTicket.IsActive || jobTicket.CompanyId != companyId)
            {
                return NotFound();
            }

            var model = _mapper.Map<JobTicketViewModel>(jobTicket);
            PopulateDropdowns();

            return View(model);
        }

        // POST: JobTicket/Edit/5
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Edit(int id, JobTicketViewModel model)
        {
            if (id != model.JobTicketId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(model);
            }

            try
            {
                var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);
                var currentUserId = int.Parse(User.FindFirst("UserId")?.Value);

                var existingJobTicket = await _jobTicketRepository.GetByIdAsync(id);

                // Resource-based authorization
                if (existingJobTicket == null || existingJobTicket.CompanyId != companyId)
                {
                    return Forbid();
                }

                // Map changes (preserves CreatedBy, CreatedDate)
                _mapper.Map(model, existingJobTicket);
                existingJobTicket.ModifiedBy = currentUserId;
                existingJobTicket.ModifiedDate = DateTime.UtcNow;

                await _jobTicketRepository.UpdateAsync(existingJobTicket);

                TempData["SuccessMessage"] = "Job ticket updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating job ticket {JobTicketId}", id);
                ModelState.AddModelError("", "An error occurred while updating the job ticket");
                PopulateDropdowns();
                return View(model);
            }
        }

        // POST: JobTicket/Delete/5
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);
                var currentUserId = int.Parse(User.FindFirst("UserId")?.Value);

                var jobTicket = await _jobTicketRepository.GetByIdAsync(id);

                // Resource-based authorization
                if (jobTicket == null || jobTicket.CompanyId != companyId)
                {
                    return NotFound();
                }

                // SOFT DELETE (never hard delete)
                jobTicket.IsActive = false;
                jobTicket.ModifiedBy = currentUserId;
                jobTicket.ModifiedDate = DateTime.UtcNow;

                await _jobTicketRepository.UpdateAsync(jobTicket);

                TempData["SuccessMessage"] = "Job ticket deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting job ticket {JobTicketId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the job ticket";
                return RedirectToAction(nameof(Index));
            }
        }

        // Helper method: Populate dropdowns (DRY principle)
        private void PopulateDropdowns()
        {
            var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);

            ViewBag.Projects = _projectRepository.GetAll()
                .Where(p => p.IsActive && p.CompanyId == companyId)
                .Select(p => new { p.ProjectId, p.ProjectName })
                .ToList();

            ViewBag.Employees = _employeeRepository.GetAll()
                .Where(e => e.IsActive && e.CompanyId == companyId)
                .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName })
                .ToList();
        }
    }
}
```

---

## Telerik Grid Integration

### View (Index.cshtml)

```cshtml
@{
    ViewData["Title"] = "Job Tickets";
}

<div class="container-fluid">
    <div class="row">
        <div class="col-12">
            <h2>Job Tickets</h2>

            @if (TempData["SuccessMessage"] != null)
            {
                <div class="alert alert-success alert-dismissible fade show" role="alert">
                    @TempData["SuccessMessage"]
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            }

            @if (TempData["ErrorMessage"] != null)
            {
                <div class="alert alert-danger alert-dismissible fade show" role="alert">
                    @TempData["ErrorMessage"]
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            }

            @(Html.Kendo().Grid<JobTicketViewModel>()
                .Name("jobTicketsGrid")
                .Columns(columns =>
                {
                    columns.Bound(jt => jt.TicketNumber).Width(120);
                    columns.Bound(jt => jt.ProjectName).Width(200);
                    columns.Bound(jt => jt.Description).Width(300);
                    columns.Bound(jt => jt.AssignedEmployeeName).Title("Assigned To").Width(150);
                    columns.Bound(jt => jt.Status).Width(100);
                    columns.Bound(jt => jt.DueDate).Format("{0:MM/dd/yyyy}").Width(120);
                    columns.Command(command =>
                    {
                        command.Custom("Edit").Click("onEditClick");
                        command.Custom("Delete").Click("onDeleteClick");
                    }).Width(180);
                })
                .Pageable(pageable => pageable
                    .Refresh(true)
                    .PageSizes(new[] { 10, 25, 50, 100 })
                    .ButtonCount(5))
                .Sortable()
                .Filterable()
                .DataSource(dataSource => dataSource
                    .Ajax()
                    .PageSize(25)
                    .Read(read => read.Action("Read", "JobTicket"))
                    .Model(model =>
                    {
                        model.Id(jt => jt.JobTicketId);
                    })
                )
                .Events(events => events.DataBound("onDataBound"))
            )

            <div class="mt-3">
                <a asp-action="Create" class="btn btn-primary">
                    <i class="fas fa-plus"></i> Create Job Ticket
                </a>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        function onEditClick(e) {
            e.preventDefault();
            var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
            window.location.href = '@Url.Action("Edit", "JobTicket")/' + dataItem.JobTicketId;
        }

        function onDeleteClick(e) {
            e.preventDefault();
            var dataItem = this.dataItem($(e.currentTarget).closest("tr"));

            if (confirm('Are you sure you want to delete job ticket #' + dataItem.TicketNumber + '?')) {
                $.ajax({
                    url: '@Url.Action("Delete", "JobTicket")/' + dataItem.JobTicketId,
                    type: 'POST',
                    headers: {
                        'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                    },
                    success: function () {
                        $('#jobTicketsGrid').data('kendoGrid').dataSource.read();
                    },
                    error: function () {
                        alert('Error deleting job ticket');
                    }
                });
            }
        }

        function onDataBound(e) {
            console.log('Grid data bound with ' + this.dataSource.total() + ' items');
        }
    </script>
}
```

### ViewModel with Custom Validation

```csharp
using System.ComponentModel.DataAnnotations;
using SoloManager.Web.Validation;

namespace SoloManager.Web.Models
{
    public class JobTicketViewModel
    {
        public int JobTicketId { get; set; }

        [Required(ErrorMessage = "Ticket number is required")]
        [StringLength(50, ErrorMessage = "Ticket number cannot exceed 50 characters")]
        public string TicketNumber { get; set; }

        [Required(ErrorMessage = "Project is required")]
        public int ProjectId { get; set; }

        public string ProjectName { get; set; } // For display only

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Assigned employee is required")]
        public int AssignedEmployeeId { get; set; }

        public string AssignedEmployeeName { get; set; } // For display only

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } // Enum: Pending, InProgress, Completed, Cancelled

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        [DataType(DataType.Date)]
        [GreaterThan(nameof(StartDate), ErrorMessage = "Due date must be after start date")]
        public DateTime DueDate { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Estimated hours must be between 0 and 999999.99")]
        public decimal? EstimatedHours { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Actual hours must be between 0 and 999999.99")]
        public decimal? ActualHours { get; set; }

        public string Notes { get; set; }
    }
}
```

### Custom Validation Attribute

```csharp
using System.ComponentModel.DataAnnotations;

namespace SoloManager.Web.Validation
{
    /// <summary>
    /// Validates that a date property is greater than another date property
    /// </summary>
    public class GreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public GreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = (DateTime?)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);
            if (property == null)
            {
                return new ValidationResult($"Unknown property: {_comparisonProperty}");
            }

            var comparisonValue = (DateTime?)property.GetValue(validationContext.ObjectInstance);

            if (currentValue.HasValue && comparisonValue.HasValue && currentValue <= comparisonValue)
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} must be greater than {_comparisonProperty}");
            }

            return ValidationResult.Success;
        }
    }
}
```

---

## Three-Tier Authorization

### 1. Controller-Level Authorization

```csharp
[Authorize] // All actions require authentication
[Authorize(Roles = "Admin")] // Only Admin can access any action
```

### 2. Action-Level Authorization

```csharp
[Authorize(Roles = "Admin,Supervisor")] // Only Admin or Supervisor
public IActionResult Create() { }

[Authorize(Roles = "Admin,Supervisor,Employee")] // All authenticated users
public IActionResult Index() { }
```

### 3. Resource-Based Authorization (CRITICAL)

```csharp
// ALWAYS verify resource ownership before allowing access
var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);
var jobTicket = await _jobTicketRepository.GetByIdAsync(id);

// Multi-tenant isolation
if (jobTicket == null || jobTicket.CompanyId != companyId)
{
    return Forbid(); // 403 Forbidden
}

// Role-based filtering (Employee: only assigned tickets)
if (userRole == "Employee")
{
    if (jobTicket.AssignedEmployeeId.ToString() != currentUserId)
    {
        return Forbid();
    }
}
```

---

## Partial Views for Dynamic Content

### Invoice Line Items (Partial View)

**_InvoiceLineItem.cshtml**

```cshtml
@model InvoiceLineItemViewModel

<tr class="invoice-line-item">
    <td>
        @Html.TextBoxFor(m => m.Description, new { @class = "form-control", placeholder = "Description" })
        @Html.ValidationMessageFor(m => m.Description, "", new { @class = "text-danger" })
    </td>
    <td>
        @Html.TextBoxFor(m => m.Quantity, new { @class = "form-control text-end", type = "number", step = "0.01" })
        @Html.ValidationMessageFor(m => m.Quantity, "", new { @class = "text-danger" })
    </td>
    <td>
        @Html.TextBoxFor(m => m.UnitPrice, new { @class = "form-control text-end", type = "number", step = "0.01" })
        @Html.ValidationMessageFor(m => m.UnitPrice, "", new { @class = "text-danger" })
    </td>
    <td>
        <span class="line-total">$0.00</span>
    </td>
    <td>
        <button type="button" class="btn btn-sm btn-danger remove-line-item">
            <i class="fas fa-trash"></i>
        </button>
    </td>
</tr>
```

**JavaScript for Dynamic Line Items**

```javascript
$(document).ready(function () {
    let lineItemIndex = $('#lineItemsContainer tr').length;

    $('#addLineItem').on('click', function () {
        $.ajax({
            url: '@Url.Action("AddLineItem", "Invoice")',
            type: 'GET',
            data: { index: lineItemIndex },
            success: function (partialView) {
                $('#lineItemsContainer').append(partialView);
                lineItemIndex++;
                updateTotals();
            }
        });
    });

    $(document).on('click', '.remove-line-item', function () {
        $(this).closest('tr').remove();
        updateTotals();
    });

    $(document).on('input', '.form-control', function () {
        updateLineTotals($(this).closest('tr'));
        updateTotals();
    });

    function updateLineTotals(row) {
        const quantity = parseFloat(row.find('input[name*="Quantity"]').val()) || 0;
        const unitPrice = parseFloat(row.find('input[name*="UnitPrice"]').val()) || 0;
        const total = quantity * unitPrice;
        row.find('.line-total').text('$' + total.toFixed(2));
    }

    function updateTotals() {
        let subtotal = 0;
        $('.invoice-line-item').each(function () {
            const quantity = parseFloat($(this).find('input[name*="Quantity"]').val()) || 0;
            const unitPrice = parseFloat($(this).find('input[name*="UnitPrice"]').val()) || 0;
            subtotal += quantity * unitPrice;
        });

        const taxRate = parseFloat($('#TaxRate').val()) || 0;
        const tax = subtotal * (taxRate / 100);
        const total = subtotal + tax;

        $('#subtotal').text('$' + subtotal.toFixed(2));
        $('#taxAmount').text('$' + tax.toFixed(2));
        $('#totalAmount').text('$' + total.toFixed(2));
    }
});
```

---

## Action Filters

### Audit Log Filter

```csharp
using Microsoft.AspNetCore.Mvc.Filters;

namespace SoloManager.Web.Filters
{
    public class AuditLogFilter : IActionFilter
    {
        private readonly ILogger<AuditLogFilter> _logger;
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogFilter(ILogger<AuditLogFilter> logger, IAuditLogRepository auditLogRepository)
        {
            _logger = logger;
            _auditLogRepository = auditLogRepository;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Log request details before action executes
            var request = context.HttpContext.Request;
            var userId = context.HttpContext.User.FindFirst("UserId")?.Value;

            _logger.LogInformation(
                "User {UserId} executing {Controller}.{Action} with method {Method}",
                userId,
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                request.Method
            );
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Log response details after action executes
            var userId = context.HttpContext.User.FindFirst("UserId")?.Value;

            if (context.Exception != null)
            {
                _logger.LogError(
                    context.Exception,
                    "User {UserId} encountered error in {Controller}.{Action}",
                    userId,
                    context.RouteData.Values["controller"],
                    context.RouteData.Values["action"]
                );
            }

            // Save audit log to database (async fire-and-forget)
            _ = _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = int.Parse(userId),
                Action = $"{context.RouteData.Values["controller"]}.{context.RouteData.Values["action"]}",
                Timestamp = DateTime.UtcNow,
                Success = context.Exception == null
            });
        }
    }
}
```

### Global Exception Filter

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SoloManager.Web.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(
                context.Exception,
                "Unhandled exception in {Controller}.{Action}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"]
            );

            // Return JSON error for AJAX requests
            if (context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Result = new JsonResult(new
                {
                    error = "An error occurred while processing your request",
                    details = context.Exception.Message // Only in Development
                })
                {
                    StatusCode = 500
                };
                context.ExceptionHandled = true;
            }
            else
            {
                // Redirect to error page for standard requests
                context.Result = new RedirectToActionResult("Error", "Home", null);
                context.ExceptionHandled = true;
            }
        }
    }
}
```

### Register Filters in Program.cs

```csharp
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddScoped<AuditLogFilter>();
```

---

## SoloManager-Specific Patterns

### 1. IsActive Filtering (Soft Delete)

**ALWAYS filter by IsActive = true in queries:**

```csharp
// CORRECT
var activeProjects = _projectRepository.GetAll()
    .Where(p => p.IsActive && p.CompanyId == companyId)
    .ToList();

// WRONG (includes deleted records)
var allProjects = _projectRepository.GetAll()
    .Where(p => p.CompanyId == companyId)
    .ToList();
```

### 2. CompanyId Multi-Tenant Isolation

**ALWAYS filter by CompanyId to prevent cross-tenant data leaks:**

```csharp
var companyId = int.Parse(User.FindFirst("CompanyId")?.Value);

// Apply to all queries
var query = _repository.GetAll()
    .Where(e => e.CompanyId == companyId && e.IsActive);
```

### 3. Audit Fields (CreatedBy, ModifiedBy)

```csharp
// Create
entity.CreatedBy = int.Parse(User.FindFirst("UserId")?.Value);
entity.CreatedDate = DateTime.UtcNow;
entity.IsActive = true;

// Update (preserve CreatedBy, CreatedDate)
entity.ModifiedBy = int.Parse(User.FindFirst("UserId")?.Value);
entity.ModifiedDate = DateTime.UtcNow;

// Soft Delete
entity.IsActive = false;
entity.ModifiedBy = currentUserId;
entity.ModifiedDate = DateTime.UtcNow;
```

### 4. AutoMapper ProjectTo() for Performance

**Use ProjectTo() for server-side projection (avoid loading entire entities):**

```csharp
// CORRECT (efficient - projects in database)
var result = _repository.GetAll()
    .Where(jt => jt.IsActive)
    .ProjectTo<JobTicketViewModel>(_mapper.ConfigurationProvider)
    .ToDataSourceResult(request);

// WRONG (inefficient - loads all columns, maps in memory)
var result = _repository.GetAll()
    .Where(jt => jt.IsActive)
    .ToList() // Loads everything into memory
    .Select(jt => _mapper.Map<JobTicketViewModel>(jt))
    .ToDataSourceResult(request);
```

---

## Testing Checklist

### Controller Testing (14 Items)

- [ ] **Authentication:** Unauthenticated users redirected to login (401 ’ 302)
- [ ] **Role-based access:** Unauthorized roles return 403 Forbidden
- [ ] **Resource ownership:** Users can't access other companies' data (CompanyId check)
- [ ] **Model validation:** Invalid models return validation errors (ModelState.IsValid)
- [ ] **CRUD operations:** Create, Read, Update, Delete work correctly
- [ ] **Soft delete:** Delete sets IsActive = false (never hard deletes)
- [ ] **Audit trail:** CreatedBy, ModifiedBy fields populated correctly
- [ ] **TempData messages:** Success/error messages displayed to user
- [ ] **Dropdown population:** SelectLists populated with active, company-scoped data
- [ ] **AutoMapper mapping:** Entity ” DTO conversions preserve data integrity
- [ ] **Telerik Grid binding:** DataSourceRequest returns paged, sorted, filtered data
- [ ] **Anti-forgery tokens:** POST actions validate CSRF tokens
- [ ] **Exception handling:** Errors logged and user-friendly messages returned
- [ ] **Performance:** Server-side projection (ProjectTo) used for large datasets

---

## Resources

### ASP.NET Core MVC
- [Microsoft Docs: ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/overview)
- [Model Binding](https://docs.microsoft.com/aspnet/core/mvc/models/model-binding)
- [Custom Validation](https://docs.microsoft.com/aspnet/core/mvc/models/validation)

### Telerik UI for ASP.NET Core
- [Telerik Grid Documentation](https://docs.telerik.com/aspnet-core/html-helpers/data-management/grid/overview)
- [DataSourceRequest Binding](https://docs.telerik.com/aspnet-core/html-helpers/data-management/grid/binding/ajax-binding)

### AutoMapper
- [AutoMapper Queryable Extensions](https://docs.automapper.org/en/stable/Queryable-Extensions.html)
- [ProjectTo() Performance](https://jimmybogard.com/automapper-projections/)

### SoloManager Documentation
- Database Schema: `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\schema\database-schema.md`
- Repository Pattern: `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\patterns\repository-pattern.md`
- Authentication: `C:\Users\Stephen Baltazar\Apps\Solomanager-dev-master\docs\security\authentication.md`
