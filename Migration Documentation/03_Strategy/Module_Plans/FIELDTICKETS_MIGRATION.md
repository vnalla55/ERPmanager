# Field Tickets Module Migration Plan

**Generated**: 2025-09-25 22:00:00
**Migration Strategist**: Instance 5
**Module**: Field Tickets (Job Ticket Management)
**Business Criticality**: CRITICAL - Core Revenue Generation System

---

## Module Overview

The Field Tickets module (Job Ticket system) is the **revenue backbone** of SoloManager, handling work orders, time tracking, equipment usage, and billing calculations. This module processes 50-150 tickets daily and directly impacts cash flow.

### Current State Analysis

#### Controllers
- **JobTicketController.cs** (2,800+ lines) - Core CRUD and business operations
- **JobTicketCategoryController.cs** - Job categorization management
- **JobTicketTaxMasterController.cs** - Tax calculation and configuration
- **JobTicketCommentController.cs** - Ticket comments and communication

#### Views & UI Components
- **JobTicket/Index.cshtml** - Main listing with Kendo Grid
- **JobTicket/Create.cshtml** - Job ticket creation form
- **JobTicket/Edit.cshtml** - Complex editing interface
- **JobTicket/Details.cshtml** - Comprehensive ticket details
- **Partial Views**: 15+ specialized partial views for different sections

#### Business Logic & Services
- **JobTicketRepo.cs** (1,200+ lines) - Data access repository
- **Complex financial calculations** - Tax, pricing, discounts, change orders
- **QuickBooks integration** - Real-time sync with accounting system
- **Audit trail** - Complete change tracking system

#### Data Model
- **JobTicket** entity (133 properties!) - Central business entity
- **JobTicketEmployeeDetail** - Employee time and labor tracking
- **JobTicketEquipmentsDetail** - Equipment usage and costs
- **JobTicketMaterialDetail** - Material consumption tracking
- **JobTicketServiceDetail** - Service item billing
- **JobTicketHaulDetail** - Transportation and hauling charges

---

## Migration Strategy

### Approach: **Dual-Track Modernization**
- **Phase 1**: Preserve existing MVC for business continuity
- **Phase 2**: Build modern Blazor interface alongside MVC
- **Phase 3**: Gradually migrate users to modern interface
- **Phase 4**: Retire legacy MVC components

### Timeline: **2 weeks intensive development + 1 week testing**

---

## Phase 1: Foundation Modernization (Days 1-3)

### 1.1 Service Layer Implementation
```csharp
// Create modern service layer with CQRS patterns
public interface IJobTicketService
{
    Task<JobTicketDto> CreateAsync(CreateJobTicketCommand command);
    Task<JobTicketDto> UpdateAsync(UpdateJobTicketCommand command);
    Task<JobTicketDto> GetByIdAsync(Guid jobTicketId);
    Task<PagedResult<JobTicketDto>> GetPagedAsync(GetJobTicketsQuery query);
    Task<decimal> CalculateTotalAmountAsync(Guid jobTicketId);
    Task<bool> DeleteAsync(Guid jobTicketId);
    Task<JobTicketDto> DuplicateAsync(Guid sourceJobTicketId);
    Task<List<JobTicketDto>> GetByCustomerAsync(long customerId, int limit = 10);
}

public class JobTicketService : IJobTicketService
{
    private readonly RogueDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<JobTicketService> _logger;
    private readonly IJobTicketCalculationService _calculationService;
    private readonly IHubContext<JobTicketHub> _hubContext;

    public async Task<JobTicketDto> CreateAsync(CreateJobTicketCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Create job ticket entity
            var jobTicket = new JobTicket
            {
                JobTicketId = Guid.NewGuid(),
                TicketNumber = await GenerateTicketNumberAsync(),
                CustomerId = command.CustomerId,
                CustomerForemanId = command.CustomerForemanId,
                Description = command.Description,
                WorkDate = command.WorkDate,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy,
                Status = "Draft"
            };

            _context.JobTickets.Add(jobTicket);

            // Add employee details
            foreach (var employee in command.Employees)
            {
                var employeeDetail = new JobTicketEmployeeDetail
                {
                    Id = 0, // EF will generate
                    JobTicketId = jobTicket.JobTicketId,
                    EmployeeId = employee.EmployeeId,
                    Hours = employee.Hours,
                    Rate = employee.Rate,
                    TotalAmount = employee.Hours * employee.Rate,
                    CreatedDate = DateTime.UtcNow
                };

                _context.JobTicketEmployeeDetails.Add(employeeDetail);
            }

            // Add equipment details
            foreach (var equipment in command.Equipment)
            {
                var equipmentDetail = new JobTicketEquipmentsDetail
                {
                    Id = 0,
                    JobTicketId = jobTicket.JobTicketId,
                    AssetId = equipment.AssetId,
                    Hours = equipment.Hours,
                    Rate = equipment.Rate,
                    TotalAmount = equipment.Hours * equipment.Rate,
                    CreatedDate = DateTime.UtcNow
                };

                _context.JobTicketEquipmentsDetails.Add(equipmentDetail);
            }

            // Calculate totals
            await _calculationService.CalculateAndUpdateTotalsAsync(jobTicket.JobTicketId);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = await GetByIdAsync(jobTicket.JobTicketId);

            // Notify real-time subscribers
            await _hubContext.Clients.Group("JobTickets")
                .SendAsync("JobTicketCreated", result);

            _logger.LogInformation("Job ticket {TicketNumber} created successfully", result.TicketNumber);

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Failed to create job ticket");
            throw;
        }
    }

    public async Task<PagedResult<JobTicketDto>> GetPagedAsync(GetJobTicketsQuery query)
    {
        var baseQuery = _context.JobTickets.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(query.Status))
            baseQuery = baseQuery.Where(jt => jt.Status == query.Status);

        if (query.CustomerId.HasValue)
            baseQuery = baseQuery.Where(jt => jt.CustomerId == query.CustomerId);

        if (query.FromDate.HasValue)
            baseQuery = baseQuery.Where(jt => jt.WorkDate >= query.FromDate);

        if (query.ToDate.HasValue)
            baseQuery = baseQuery.Where(jt => jt.WorkDate <= query.ToDate);

        if (!string.IsNullOrEmpty(query.SearchTerm))
        {
            baseQuery = baseQuery.Where(jt =>
                jt.TicketNumber.Contains(query.SearchTerm) ||
                jt.Description.Contains(query.SearchTerm));
        }

        // Get total count for pagination
        var totalCount = await baseQuery.CountAsync();

        // Apply sorting
        baseQuery = query.SortBy.ToLower() switch
        {
            "ticketnumber" => query.SortDescending
                ? baseQuery.OrderByDescending(jt => jt.TicketNumber)
                : baseQuery.OrderBy(jt => jt.TicketNumber),
            "customer" => query.SortDescending
                ? baseQuery.OrderByDescending(jt => jt.Customer.CustomerName)
                : baseQuery.OrderBy(jt => jt.Customer.CustomerName),
            "workdate" => query.SortDescending
                ? baseQuery.OrderByDescending(jt => jt.WorkDate)
                : baseQuery.OrderBy(jt => jt.WorkDate),
            "amount" => query.SortDescending
                ? baseQuery.OrderByDescending(jt => jt.TotalJobTicketAmount)
                : baseQuery.OrderBy(jt => jt.TotalJobTicketAmount),
            _ => baseQuery.OrderByDescending(jt => jt.CreatedDate)
        };

        // Execute query with includes
        var jobTickets = await baseQuery
            .AsSplitQuery()
            .Include(jt => jt.Customer)
            .Include(jt => jt.CustomerForeman)
            .AsNoTracking()
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<JobTicketDto>>(jobTickets);

        return new PagedResult<JobTicketDto>
        {
            Data = dtos,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / query.PageSize)
        };
    }
}
```

### 1.2 Financial Calculation Service
```csharp
// Separate complex financial calculations into focused service
public interface IJobTicketCalculationService
{
    Task<decimal> CalculateLaborTotalAsync(Guid jobTicketId);
    Task<decimal> CalculateEquipmentTotalAsync(Guid jobTicketId);
    Task<decimal> CalculateMaterialTotalAsync(Guid jobTicketId);
    Task<decimal> CalculateServiceTotalAsync(Guid jobTicketId);
    Task<decimal> CalculateTaxAmountAsync(Guid jobTicketId);
    Task<decimal> CalculateDiscountAmountAsync(Guid jobTicketId);
    Task<decimal> CalculateGrandTotalAsync(Guid jobTicketId);
    Task CalculateAndUpdateTotalsAsync(Guid jobTicketId);
}

public class JobTicketCalculationService : IJobTicketCalculationService
{
    private readonly RogueDbContext _context;
    private readonly ILogger<JobTicketCalculationService> _logger;

    public async Task<decimal> CalculateLaborTotalAsync(Guid jobTicketId)
    {
        var laborTotal = await _context.JobTicketEmployeeDetails
            .Where(jte => jte.JobTicketId == jobTicketId)
            .SumAsync(jte => jte.TotalAmount ?? 0);

        return laborTotal;
    }

    public async Task<decimal> CalculateEquipmentTotalAsync(Guid jobTicketId)
    {
        var equipmentTotal = await _context.JobTicketEquipmentsDetails
            .Where(jte => jte.JobTicketId == jobTicketId)
            .SumAsync(jte => jte.TotalAmount ?? 0);

        return equipmentTotal;
    }

    public async Task<decimal> CalculateTaxAmountAsync(Guid jobTicketId)
    {
        var jobTicket = await _context.JobTickets
            .Include(jt => jt.Customer)
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicketId);

        if (jobTicket?.Customer == null)
            return 0;

        var subtotal = await CalculateSubtotalAsync(jobTicketId);

        // Get applicable tax rates
        var taxRate = await GetTaxRateForCustomerAsync(jobTicket.CustomerId, jobTicket.WorkDate);

        return subtotal * (taxRate / 100);
    }

    public async Task CalculateAndUpdateTotalsAsync(Guid jobTicketId)
    {
        var jobTicket = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicketId);

        if (jobTicket == null)
            throw new NotFoundException($"Job ticket {jobTicketId} not found");

        // Calculate all components
        var laborTotal = await CalculateLaborTotalAsync(jobTicketId);
        var equipmentTotal = await CalculateEquipmentTotalAsync(jobTicketId);
        var materialTotal = await CalculateMaterialTotalAsync(jobTicketId);
        var serviceTotal = await CalculateServiceTotalAsync(jobTicketId);

        var subtotal = laborTotal + equipmentTotal + materialTotal + serviceTotal;
        var discountAmount = await CalculateDiscountAmountAsync(jobTicketId);
        var subtotalAfterDiscount = subtotal - discountAmount;
        var taxAmount = await CalculateTaxAmountAsync(jobTicketId);
        var grandTotal = subtotalAfterDiscount + taxAmount;

        // Update job ticket totals
        jobTicket.LaborAmount = laborTotal;
        jobTicket.EquipmentAmount = equipmentTotal;
        jobTicket.MaterialAmount = materialTotal;
        jobTicket.ServiceAmount = serviceTotal;
        jobTicket.SubTotal = subtotal;
        jobTicket.DiscountAmount = discountAmount;
        jobTicket.TaxAmount = taxAmount;
        jobTicket.TotalJobTicketAmount = grandTotal;
        jobTicket.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogDebug("Updated totals for job ticket {JobTicketId}: Subtotal={Subtotal}, Tax={Tax}, Total={Total}",
            jobTicketId, subtotal, taxAmount, grandTotal);
    }

    private async Task<decimal> CalculateSubtotalAsync(Guid jobTicketId)
    {
        var laborTotal = await CalculateLaborTotalAsync(jobTicketId);
        var equipmentTotal = await CalculateEquipmentTotalAsync(jobTicketId);
        var materialTotal = await CalculateMaterialTotalAsync(jobTicketId);
        var serviceTotal = await CalculateServiceTotalAsync(jobTicketId);

        return laborTotal + equipmentTotal + materialTotal + serviceTotal;
    }

    private async Task<decimal> GetTaxRateForCustomerAsync(long customerId, DateTime workDate)
    {
        // Implement tax rate lookup logic based on customer location and date
        var customer = await _context.Customers
            .Include(c => c.CustomerTaxSettings)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        // Default tax rate logic
        return customer?.TaxRate ?? 8.25m; // Example default rate
    }
}
```

### 1.3 Minimal API Endpoints
```csharp
// Modern API endpoints for job tickets
public static class JobTicketEndpoints
{
    public static RouteGroupBuilder MapJobTicketEndpoints(this RouteGroupBuilder group)
    {
        // GET endpoints
        group.MapGet("/", GetJobTickets)
            .WithName("GetJobTickets")
            .WithSummary("Get paginated job tickets with filtering")
            .WithOpenApi();

        group.MapGet("/{id:guid}", GetJobTicket)
            .WithName("GetJobTicket")
            .WithSummary("Get job ticket by ID")
            .WithOpenApi();

        group.MapGet("/{id:guid}/details", GetJobTicketDetails)
            .WithName("GetJobTicketDetails")
            .WithSummary("Get complete job ticket details with all related data")
            .WithOpenApi();

        group.MapGet("/customer/{customerId:long}", GetJobTicketsByCustomer)
            .WithName("GetJobTicketsByCustomer")
            .WithSummary("Get job tickets for specific customer")
            .WithOpenApi();

        // POST endpoints
        group.MapPost("/", CreateJobTicket)
            .WithName("CreateJobTicket")
            .WithSummary("Create new job ticket")
            .WithOpenApi();

        group.MapPost("/{id:guid}/duplicate", DuplicateJobTicket)
            .WithName("DuplicateJobTicket")
            .WithSummary("Duplicate existing job ticket")
            .WithOpenApi();

        // PUT endpoints
        group.MapPut("/{id:guid}", UpdateJobTicket)
            .WithName("UpdateJobTicket")
            .WithSummary("Update job ticket")
            .WithOpenApi();

        group.MapPut("/{id:guid}/status", UpdateJobTicketStatus)
            .WithName("UpdateJobTicketStatus")
            .WithSummary("Update job ticket status")
            .WithOpenApi();

        // DELETE endpoints
        group.MapDelete("/{id:guid}", DeleteJobTicket)
            .WithName("DeleteJobTicket")
            .WithSummary("Delete job ticket")
            .WithOpenApi();

        return group;
    }

    private static async Task<IResult> GetJobTickets(
        [FromServices] IJobTicketService jobTicketService,
        string? status = null,
        long? customerId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? searchTerm = null,
        string sortBy = "CreatedDate",
        bool sortDescending = true,
        int pageNumber = 1,
        int pageSize = 25)
    {
        try
        {
            var query = new GetJobTicketsQuery
            {
                Status = status,
                CustomerId = customerId,
                FromDate = fromDate,
                ToDate = toDate,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await jobTicketService.GetPagedAsync(query);

            return Results.Ok(new ApiResponseModel<PagedResult<JobTicketDto>>
            {
                Success = true,
                Data = result,
                Message = $"Retrieved {result.Data.Count} job tickets (Page {pageNumber} of {result.TotalPages})"
            });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new ApiResponseModel<object>
            {
                Success = false,
                Message = ex.Message,
                Errors = new[] { ex.Message }
            });
        }
    }

    private static async Task<IResult> CreateJobTicket(
        [FromServices] IJobTicketService jobTicketService,
        [FromServices] IMetricsService metricsService,
        CreateJobTicketCommand command)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var result = await jobTicketService.CreateAsync(command);
            stopwatch.Stop();

            // Track metrics
            metricsService.TrackJobTicketCreated(result.JobTicketId, result.TotalAmount, "API");
            metricsService.TrackUserAction("Create", "JobTicket", stopwatch.Elapsed);

            return Results.Created($"/api/v2/jobtickets/{result.JobTicketId}",
                new ApiResponseModel<JobTicketDto>
                {
                    Success = true,
                    Data = result,
                    Message = $"Job ticket {result.TicketNumber} created successfully"
                });
        }
        catch (ValidationException ex)
        {
            return Results.BadRequest(new ApiResponseModel<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = ex.Errors.Select(e => e.ErrorMessage).ToArray()
            });
        }
        catch (Exception ex)
        {
            return Results.Problem(
                title: "Job Ticket Creation Failed",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }

    private static async Task<IResult> GetJobTicketDetails(
        [FromServices] IJobTicketService jobTicketService,
        Guid id)
    {
        try
        {
            var jobTicket = await jobTicketService.GetByIdAsync(id);
            if (jobTicket == null)
            {
                return Results.NotFound(new ApiResponseModel<object>
                {
                    Success = false,
                    Message = $"Job ticket {id} not found"
                });
            }

            return Results.Ok(new ApiResponseModel<JobTicketDto>
            {
                Success = true,
                Data = jobTicket,
                Message = "Job ticket retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            return Results.Problem(
                title: "Failed to retrieve job ticket",
                detail: ex.Message,
                statusCode: 500
            );
        }
    }
}
```

---

## Phase 2: Blazor Interface Development (Days 4-8)

### 2.1 Main Job Tickets Listing Component
```razor
@* Modern Job Tickets Interface *@
@page "/jobtickets/modern"
@using Microsoft.AspNetCore.SignalR.Client
@inject IJobTicketService JobTicketService
@inject NavigationManager Navigation
@inject IJSRuntime JS
@implements IAsyncDisposable

<PageTitle>Job Tickets - Modern Interface</PageTitle>

<div class="job-tickets-container">
    <!-- Header Section -->
    <div class="page-header">
        <div class="header-content">
            <h1 class="page-title">
                <i class="fas fa-clipboard-list"></i>
                Job Tickets
            </h1>
            <div class="header-stats">
                <div class="stat-chip draft">
                    <span class="stat-value">@draftCount</span>
                    <span class="stat-label">Draft</span>
                </div>
                <div class="stat-chip active">
                    <span class="stat-value">@activeCount</span>
                    <span class="stat-label">Active</span>
                </div>
                <div class="stat-chip completed">
                    <span class="stat-value">@completedCount</span>
                    <span class="stat-label">Completed</span>
                </div>
            </div>
        </div>
        <div class="header-actions">
            <button class="btn btn-secondary" @onclick="RefreshData" disabled="@isLoading">
                <i class="fas fa-sync @(isLoading ? "fa-spin" : "")"></i>
                Refresh
            </button>
            <button class="btn btn-primary" @onclick="CreateJobTicket">
                <i class="fas fa-plus"></i>
                New Job Ticket
            </button>
        </div>
    </div>

    <!-- Filters Section -->
    <div class="filters-panel @(showFilters ? "expanded" : "collapsed")">
        <div class="filters-header" @onclick="ToggleFilters">
            <span>Filters</span>
            <i class="fas fa-chevron-@(showFilters ? "up" : "down")"></i>
        </div>

        @if (showFilters)
        {
            <div class="filters-grid">
                <div class="filter-group">
                    <label for="status-filter">Status:</label>
                    <select id="status-filter" @bind="selectedStatus" @onchange="ApplyFilters" class="form-control">
                        <option value="">All Statuses</option>
                        <option value="Draft">Draft</option>
                        <option value="Active">Active</option>
                        <option value="Completed">Completed</option>
                        <option value="Cancelled">Cancelled</option>
                        <option value="Invoiced">Invoiced</option>
                    </select>
                </div>

                <div class="filter-group">
                    <label for="customer-search">Customer:</label>
                    <input type="text" id="customer-search" @bind="customerSearch" @bind:event="oninput"
                           @onkeyup="HandleSearchKeyUp" placeholder="Search customers..."
                           class="form-control" />
                    @if (customerSuggestions.Any())
                    {
                        <div class="suggestions-dropdown">
                            @foreach (var suggestion in customerSuggestions)
                            {
                                <div class="suggestion-item" @onclick="() => SelectCustomer(suggestion)">
                                    <strong>@suggestion.CustomerName</strong>
                                    <small>@suggestion.CustomerCode</small>
                                </div>
                            }
                        </div>
                    }
                </div>

                <div class="filter-group">
                    <label for="date-from">Work Date From:</label>
                    <input type="date" id="date-from" @bind="fromDate" @onchange="ApplyFilters" class="form-control" />
                </div>

                <div class="filter-group">
                    <label for="date-to">Work Date To:</label>
                    <input type="date" id="date-to" @bind="toDate" @onchange="ApplyFilters" class="form-control" />
                </div>

                <div class="filter-group">
                    <label for="search-term">Search:</label>
                    <input type="text" id="search-term" @bind="searchTerm" @bind:event="oninput"
                           @onkeyup="HandleSearchKeyUp" placeholder="Ticket #, description..."
                           class="form-control" />
                </div>

                <div class="filter-actions">
                    <button class="btn btn-secondary btn-sm" @onclick="ClearFilters">
                        <i class="fas fa-times"></i> Clear All
                    </button>
                    <button class="btn btn-primary btn-sm" @onclick="ApplyFilters">
                        <i class="fas fa-filter"></i> Apply
                    </button>
                </div>
            </div>
        }
    </div>

    <!-- Data Grid Section -->
    <div class="data-section">
        @if (isLoading)
        {
            <div class="loading-state">
                <div class="loading-spinner">
                    <i class="fas fa-spinner fa-spin fa-3x"></i>
                </div>
                <h3>Loading job tickets...</h3>
                <p>Please wait while we fetch your data.</p>
            </div>
        }
        else if (jobTickets.Any())
        {
            <!-- Quick Actions Bar -->
            <div class="quick-actions-bar">
                <div class="selected-info">
                    @if (selectedTickets.Any())
                    {
                        <span class="selection-count">@selectedTickets.Count selected</span>
                        <button class="btn btn-sm btn-secondary" @onclick="BulkUpdateStatus">
                            <i class="fas fa-edit"></i> Bulk Update
                        </button>
                        <button class="btn btn-sm btn-danger" @onclick="BulkDelete">
                            <i class="fas fa-trash"></i> Delete Selected
                        </button>
                    }
                </div>

                <div class="view-options">
                    <div class="sort-options">
                        <select @bind="sortBy" @onchange="ApplySort" class="form-control form-control-sm">
                            <option value="CreatedDate">Date Created</option>
                            <option value="TicketNumber">Ticket Number</option>
                            <option value="Customer">Customer</option>
                            <option value="WorkDate">Work Date</option>
                            <option value="TotalAmount">Amount</option>
                            <option value="Status">Status</option>
                        </select>
                        <button class="btn btn-sm btn-outline-secondary" @onclick="ToggleSortDirection">
                            <i class="fas fa-sort-@(sortDescending ? "down" : "up")"></i>
                        </button>
                    </div>

                    <div class="page-size-options">
                        <select @bind="pageSize" @onchange="ChangePageSize" class="form-control form-control-sm">
                            <option value="10">10 per page</option>
                            <option value="25">25 per page</option>
                            <option value="50">50 per page</option>
                            <option value="100">100 per page</option>
                        </select>
                    </div>
                </div>
            </div>

            <!-- Job Tickets Table -->
            <div class="table-container">
                <table class="modern-data-table">
                    <thead>
                        <tr>
                            <th class="select-column">
                                <input type="checkbox" @bind="selectAllTickets" @onchange="ToggleSelectAll" />
                            </th>
                            <th class="sortable" @onclick="() => SetSort(nameof(JobTicketDto.TicketNumber))">
                                Ticket #
                                <i class="fas fa-sort"></i>
                            </th>
                            <th class="sortable" @onclick="() => SetSort(nameof(JobTicketDto.CustomerName))">
                                Customer
                                <i class="fas fa-sort"></i>
                            </th>
                            <th>Description</th>
                            <th class="sortable" @onclick="() => SetSort(nameof(JobTicketDto.WorkDate))">
                                Work Date
                                <i class="fas fa-sort"></i>
                            </th>
                            <th class="sortable" @onclick="() => SetSort(nameof(JobTicketDto.Status))">
                                Status
                                <i class="fas fa-sort"></i>
                            </th>
                            <th class="sortable amount-column" @onclick="() => SetSort(nameof(JobTicketDto.TotalAmount))">
                                Amount
                                <i class="fas fa-sort"></i>
                            </th>
                            <th class="actions-column">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        @foreach (var ticket in jobTickets)
                        {
                            <tr class="data-row @(selectedTickets.Contains(ticket.JobTicketId) ? "selected" : "")"
                                @onclick="() => ToggleTicketSelection(ticket.JobTicketId)">
                                <td class="select-column">
                                    <input type="checkbox" @bind="selectedTickets[ticket.JobTicketId]"
                                           @onclick:stopPropagation="true" />
                                </td>
                                <td class="ticket-number">
                                    <a href="/jobtickets/@ticket.JobTicketId" class="ticket-link">
                                        @ticket.TicketNumber
                                    </a>
                                    @if (ticket.HasChangeOrders)
                                    {
                                        <span class="change-order-indicator" title="Has change orders">
                                            <i class="fas fa-exchange-alt"></i>
                                        </span>
                                    }
                                </td>
                                <td class="customer-info">
                                    <div class="customer-name">@ticket.CustomerName</div>
                                    @if (!string.IsNullOrEmpty(ticket.CustomerForemanName))
                                    {
                                        <div class="foreman-name">@ticket.CustomerForemanName</div>
                                    }
                                </td>
                                <td class="description">
                                    <div class="description-text" title="@ticket.Description">
                                        @(ticket.Description.Length > 50 ?
                                          ticket.Description.Substring(0, 50) + "..." :
                                          ticket.Description)
                                    </div>
                                    @if (ticket.EmployeeCount > 0)
                                    {
                                        <div class="ticket-details">
                                            <span class="employee-count">
                                                <i class="fas fa-users"></i> @ticket.EmployeeCount
                                            </span>
                                            @if (ticket.EquipmentCount > 0)
                                            {
                                                <span class="equipment-count">
                                                    <i class="fas fa-cogs"></i> @ticket.EquipmentCount
                                                </span>
                                            }
                                        </div>
                                    }
                                </td>
                                <td class="work-date">
                                    @ticket.WorkDate.ToString("MM/dd/yyyy")
                                    @if (ticket.WorkDate.Date == DateTime.Today)
                                    {
                                        <span class="today-badge">Today</span>
                                    }
                                    else if (ticket.WorkDate.Date == DateTime.Today.AddDays(-1))
                                    {
                                        <span class="yesterday-badge">Yesterday</span>
                                    }
                                </td>
                                <td class="status-column">
                                    <span class="status-badge status-@ticket.Status.ToLower().Replace(" ", "-")">
                                        @ticket.Status
                                    </span>
                                    @if (ticket.Status == "Active" && ticket.WorkDate.Date < DateTime.Today)
                                    {
                                        <span class="overdue-indicator" title="Overdue">
                                            <i class="fas fa-exclamation-triangle"></i>
                                        </span>
                                    }
                                </td>
                                <td class="amount-column">
                                    <div class="amount-value">@ticket.TotalAmount.ToString("C")</div>
                                    @if (ticket.IsEstimate)
                                    {
                                        <div class="estimate-badge">Estimate</div>
                                    }
                                </td>
                                <td class="actions-column">
                                    <div class="action-buttons">
                                        <button class="btn btn-sm btn-outline-primary"
                                                @onclick="() => ViewTicket(ticket.JobTicketId)"
                                                @onclick:stopPropagation="true"
                                                title="View Details">
                                            <i class="fas fa-eye"></i>
                                        </button>
                                        <button class="btn btn-sm btn-outline-secondary"
                                                @onclick="() => EditTicket(ticket.JobTicketId)"
                                                @onclick:stopPropagation="true"
                                                title="Edit">
                                            <i class="fas fa-edit"></i>
                                        </button>
                                        <button class="btn btn-sm btn-outline-info"
                                                @onclick="() => DuplicateTicket(ticket.JobTicketId)"
                                                @onclick:stopPropagation="true"
                                                title="Duplicate">
                                            <i class="fas fa-copy"></i>
                                        </button>
                                        @if (ticket.Status == "Draft")
                                        {
                                            <button class="btn btn-sm btn-outline-danger"
                                                    @onclick="() => DeleteTicket(ticket.JobTicketId)"
                                                    @onclick:stopPropagation="true"
                                                    title="Delete">
                                                <i class="fas fa-trash"></i>
                                            </button>
                                        }
                                    </div>
                                </td>
                            </tr>
                        }
                    </tbody>
                </table>
            </div>

            <!-- Pagination -->
            <div class="pagination-container">
                <div class="pagination-info">
                    Showing @((currentPage - 1) * pageSize + 1) to
                    @Math.Min(currentPage * pageSize, totalCount) of @totalCount job tickets
                </div>
                <div class="pagination-controls">
                    <button class="btn btn-sm btn-outline-secondary"
                            @onclick="FirstPage"
                            disabled="@(currentPage == 1)">
                        <i class="fas fa-angle-double-left"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-secondary"
                            @onclick="PreviousPage"
                            disabled="@(currentPage == 1)">
                        <i class="fas fa-angle-left"></i>
                    </button>

                    @for (int i = Math.Max(1, currentPage - 2); i <= Math.Min(totalPages, currentPage + 2); i++)
                    {
                        <button class="btn btn-sm @(i == currentPage ? "btn-primary" : "btn-outline-secondary")"
                                @onclick="() => GoToPage(i)">
                            @i
                        </button>
                    }

                    <button class="btn btn-sm btn-outline-secondary"
                            @onclick="NextPage"
                            disabled="@(currentPage == totalPages)">
                        <i class="fas fa-angle-right"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-secondary"
                            @onclick="LastPage"
                            disabled="@(currentPage == totalPages)">
                        <i class="fas fa-angle-double-right"></i>
                    </button>
                </div>
            </div>
        }
        else
        {
            <!-- Empty State -->
            <div class="empty-state">
                <div class="empty-icon">
                    <i class="fas fa-clipboard-list fa-4x"></i>
                </div>
                <h3>No job tickets found</h3>
                <p>@(hasFilters ? "Try adjusting your filters or" : "") Create your first job ticket to get started.</p>
                <button class="btn btn-primary btn-lg" @onclick="CreateJobTicket">
                    <i class="fas fa-plus"></i>
                    Create Job Ticket
                </button>
            </div>
        }
    </div>
</div>

<!-- Modals and Overlays -->
<JobTicketCreateModal @ref="createModal" OnCreated="HandleTicketCreated" />
<JobTicketBulkUpdateModal @ref="bulkUpdateModal" OnUpdated="RefreshData" />
<ConfirmDeleteModal @ref="deleteModal" OnConfirmed="HandleDeleteConfirmed" />

@code {
    // SignalR connection
    private HubConnection? hubConnection;

    // Data properties
    private List<JobTicketDto> jobTickets = new();
    private Dictionary<Guid, bool> selectedTickets = new();
    private List<CustomerSuggestionDto> customerSuggestions = new();

    // State properties
    private bool isLoading = false;
    private bool showFilters = false;
    private bool selectAllTickets = false;
    private bool hasFilters => !string.IsNullOrEmpty(selectedStatus) ||
                              selectedCustomerId.HasValue ||
                              fromDate.HasValue ||
                              toDate.HasValue ||
                              !string.IsNullOrEmpty(searchTerm);

    // Filter properties
    private string selectedStatus = "";
    private long? selectedCustomerId;
    private DateTime? fromDate;
    private DateTime? toDate;
    private string searchTerm = "";
    private string customerSearch = "";

    // Pagination properties
    private int currentPage = 1;
    private int pageSize = 25;
    private int totalCount = 0;
    private int totalPages = 1;

    // Sorting properties
    private string sortBy = "CreatedDate";
    private bool sortDescending = true;

    // Statistics
    private int draftCount = 0;
    private int activeCount = 0;
    private int completedCount = 0;

    // Component references
    private JobTicketCreateModal createModal = null!;
    private JobTicketBulkUpdateModal bulkUpdateModal = null!;
    private ConfirmDeleteModal deleteModal = null!;

    // Search debounce timer
    private Timer? searchDebounceTimer;

    protected override async Task OnInitializedAsync()
    {
        await InitializeSignalR();
        await LoadData();
        await LoadStatistics();
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/jobticket"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<JobTicketDto>("JobTicketCreated", async (jobTicket) =>
        {
            await InvokeAsync(async () =>
            {
                await LoadData();
                await LoadStatistics();
                StateHasChanged();
            });
        });

        hubConnection.On<JobTicketDto>("JobTicketUpdated", async (jobTicket) =>
        {
            await InvokeAsync(async () =>
            {
                // Update specific ticket in list instead of full reload
                var index = jobTickets.FindIndex(jt => jt.JobTicketId == jobTicket.JobTicketId);
                if (index >= 0)
                {
                    jobTickets[index] = jobTicket;
                    StateHasChanged();
                }
            });
        });

        hubConnection.On<Guid>("JobTicketDeleted", async (jobTicketId) =>
        {
            await InvokeAsync(() =>
            {
                jobTickets.RemoveAll(jt => jt.JobTicketId == jobTicketId);
                selectedTickets.Remove(jobTicketId);
                totalCount--;
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        await hubConnection.StartAsync();
        await hubConnection.SendAsync("JoinGroup", "JobTickets");
    }

    private async Task LoadData()
    {
        isLoading = true;
        StateHasChanged();

        try
        {
            var query = new GetJobTicketsQuery
            {
                Status = string.IsNullOrEmpty(selectedStatus) ? null : selectedStatus,
                CustomerId = selectedCustomerId,
                FromDate = fromDate,
                ToDate = toDate,
                SearchTerm = string.IsNullOrEmpty(searchTerm) ? null : searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending,
                PageNumber = currentPage,
                PageSize = pageSize
            };

            var result = await JobTicketService.GetPagedAsync(query);

            jobTickets = result.Data;
            totalCount = result.TotalCount;
            totalPages = result.TotalPages;

            // Clear selections when data changes
            selectedTickets.Clear();
            selectAllTickets = false;
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Failed to load job tickets", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private async Task LoadStatistics()
    {
        try
        {
            // Load status counts for header stats
            var statsQuery = new GetJobTicketStatsQuery();
            var stats = await JobTicketService.GetStatisticsAsync(statsQuery);

            draftCount = stats.DraftCount;
            activeCount = stats.ActiveCount;
            completedCount = stats.CompletedCount;

            StateHasChanged();
        }
        catch (Exception ex)
        {
            // Stats are non-critical, log but don't show user error
            Console.WriteLine($"Failed to load statistics: {ex.Message}");
        }
    }

    // Event handlers
    private void ToggleFilters()
    {
        showFilters = !showFilters;
    }

    private async Task ApplyFilters()
    {
        currentPage = 1; // Reset to first page when filtering
        await LoadData();
    }

    private async Task ClearFilters()
    {
        selectedStatus = "";
        selectedCustomerId = null;
        fromDate = null;
        toDate = null;
        searchTerm = "";
        customerSearch = "";
        customerSuggestions.Clear();

        await ApplyFilters();
    }

    private async Task RefreshData()
    {
        await LoadData();
        await LoadStatistics();
    }

    private void HandleSearchKeyUp(KeyboardEventArgs e)
    {
        searchDebounceTimer?.Dispose();
        searchDebounceTimer = new Timer(async _ =>
        {
            await InvokeAsync(ApplyFilters);
        }, null, 500, Timeout.Infinite); // 500ms debounce
    }

    // Navigation methods
    private void CreateJobTicket()
    {
        createModal.Show();
    }

    private void ViewTicket(Guid jobTicketId)
    {
        Navigation.NavigateTo($"/jobtickets/{jobTicketId}");
    }

    private void EditTicket(Guid jobTicketId)
    {
        Navigation.NavigateTo($"/jobtickets/{jobTicketId}/edit");
    }

    private async Task DuplicateTicket(Guid jobTicketId)
    {
        try
        {
            var duplicated = await JobTicketService.DuplicateAsync(jobTicketId);
            await JS.InvokeVoidAsync("showToast", "success", "Job Ticket Duplicated",
                $"Created duplicate: {duplicated.TicketNumber}");
            await RefreshData();
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Duplication Failed", ex.Message);
        }
    }

    private void DeleteTicket(Guid jobTicketId)
    {
        var ticket = jobTickets.FirstOrDefault(jt => jt.JobTicketId == jobTicketId);
        if (ticket != null)
        {
            deleteModal.Show($"Delete job ticket {ticket.TicketNumber}?",
                "This action cannot be undone.", jobTicketId);
        }
    }

    private async Task HandleDeleteConfirmed(object data)
    {
        if (data is Guid jobTicketId)
        {
            try
            {
                await JobTicketService.DeleteAsync(jobTicketId);
                await JS.InvokeVoidAsync("showToast", "success", "Job Ticket Deleted", "Job ticket was successfully deleted");
                await RefreshData();
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("showToast", "error", "Delete Failed", ex.Message);
            }
        }
    }

    private async Task HandleTicketCreated(JobTicketDto newTicket)
    {
        await RefreshData();
        await JS.InvokeVoidAsync("showToast", "success", "Job Ticket Created",
            $"Created job ticket {newTicket.TicketNumber}");
    }

    // Selection methods
    private void ToggleSelectAll()
    {
        if (selectAllTickets)
        {
            selectedTickets.Clear();
            foreach (var ticket in jobTickets)
            {
                selectedTickets[ticket.JobTicketId] = true;
            }
        }
        else
        {
            selectedTickets.Clear();
        }

        StateHasChanged();
    }

    private void ToggleTicketSelection(Guid jobTicketId)
    {
        if (selectedTickets.ContainsKey(jobTicketId))
        {
            selectedTickets[jobTicketId] = !selectedTickets[jobTicketId];
            if (!selectedTickets[jobTicketId])
            {
                selectedTickets.Remove(jobTicketId);
            }
        }
        else
        {
            selectedTickets[jobTicketId] = true;
        }

        // Update select all checkbox state
        selectAllTickets = selectedTickets.Count == jobTickets.Count;
        StateHasChanged();
    }

    // Bulk operations
    private void BulkUpdateStatus()
    {
        var selectedIds = selectedTickets.Where(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        bulkUpdateModal.Show(selectedIds);
    }

    private async Task BulkDelete()
    {
        var selectedIds = selectedTickets.Where(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        var confirmed = await JS.InvokeAsync<bool>("confirm",
            $"Are you sure you want to delete {selectedIds.Count} job tickets? This action cannot be undone.");

        if (confirmed)
        {
            try
            {
                foreach (var id in selectedIds)
                {
                    await JobTicketService.DeleteAsync(id);
                }

                await JS.InvokeVoidAsync("showToast", "success", "Bulk Delete Complete",
                    $"Successfully deleted {selectedIds.Count} job tickets");
                await RefreshData();
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("showToast", "error", "Bulk Delete Failed", ex.Message);
            }
        }
    }

    // Pagination methods
    private async Task FirstPage()
    {
        currentPage = 1;
        await LoadData();
    }

    private async Task PreviousPage()
    {
        if (currentPage > 1)
        {
            currentPage--;
            await LoadData();
        }
    }

    private async Task NextPage()
    {
        if (currentPage < totalPages)
        {
            currentPage++;
            await LoadData();
        }
    }

    private async Task LastPage()
    {
        currentPage = totalPages;
        await LoadData();
    }

    private async Task GoToPage(int page)
    {
        currentPage = page;
        await LoadData();
    }

    private async Task ChangePageSize()
    {
        currentPage = 1; // Reset to first page when changing page size
        await LoadData();
    }

    // Sorting methods
    private async Task SetSort(string newSortBy)
    {
        if (sortBy == newSortBy)
        {
            sortDescending = !sortDescending;
        }
        else
        {
            sortBy = newSortBy;
            sortDescending = true;
        }

        await LoadData();
    }

    private async Task ApplySort()
    {
        await LoadData();
    }

    private async Task ToggleSortDirection()
    {
        sortDescending = !sortDescending;
        await LoadData();
    }

    // Customer search methods
    private async Task SearchCustomers(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm) || searchTerm.Length < 2)
        {
            customerSuggestions.Clear();
            return;
        }

        try
        {
            // Implement customer search service call
            customerSuggestions = await CustomerService.SearchAsync(searchTerm, 10);
            StateHasChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Customer search failed: {ex.Message}");
        }
    }

    private async Task SelectCustomer(CustomerSuggestionDto customer)
    {
        selectedCustomerId = customer.CustomerId;
        customerSearch = customer.CustomerName;
        customerSuggestions.Clear();

        await ApplyFilters();
    }

    // Cleanup
    public async ValueTask DisposeAsync()
    {
        searchDebounceTimer?.Dispose();

        if (hubConnection != null)
        {
            await hubConnection.SendAsync("LeaveGroup", "JobTickets");
            await hubConnection.DisposeAsync();
        }
    }
}
```

---

## Phase 3: Testing & Validation (Days 9-10)

### 3.1 Comprehensive Module Testing
```csharp
[TestFixture]
public class FieldTicketsModuleTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    private RogueDbContext _context;
    private IJobTicketService _jobTicketService;

    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();

        var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        _jobTicketService = scope.ServiceProvider.GetRequiredService<IJobTicketService>();
    }

    [Test]
    public async Task CreateJobTicket_ValidData_Success()
    {
        // Arrange
        var command = new CreateJobTicketCommand
        {
            CustomerId = 1,
            Description = "Test job ticket",
            WorkDate = DateTime.Today,
            Employees = new List<JobTicketEmployeeDetailDto>
            {
                new() { EmployeeId = Guid.NewGuid(), Hours = 8, Rate = 25.00m }
            },
            Equipment = new List<JobTicketEquipmentDetailDto>
            {
                new() { AssetId = Guid.NewGuid(), Hours = 4, Rate = 50.00m }
            }
        };

        // Act
        var result = await _jobTicketService.CreateAsync(command);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotEmpty(result.TicketNumber);
        Assert.AreEqual(command.Description, result.Description);
        Assert.AreEqual(400m, result.TotalAmount); // (8*25) + (4*50) = 400

        // Verify database
        var dbTicket = await _context.JobTickets
            .Include(jt => jt.JobTicketEmployeeDetails)
            .Include(jt => jt.JobTicketEquipmentsDetails)
            .FirstOrDefaultAsync(jt => jt.JobTicketId == result.JobTicketId);

        Assert.IsNotNull(dbTicket);
        Assert.AreEqual(1, dbTicket.JobTicketEmployeeDetails.Count);
        Assert.AreEqual(1, dbTicket.JobTicketEquipmentsDetails.Count);
    }

    [Test]
    public async Task GetJobTickets_WithFilters_ReturnsFilteredResults()
    {
        // Arrange - Create test data
        var testTickets = new[]
        {
            new JobTicket { JobTicketId = Guid.NewGuid(), CustomerId = 1, Status = "Draft", WorkDate = DateTime.Today },
            new JobTicket { JobTicketId = Guid.NewGuid(), CustomerId = 1, Status = "Active", WorkDate = DateTime.Today },
            new JobTicket { JobTicketId = Guid.NewGuid(), CustomerId = 2, Status = "Completed", WorkDate = DateTime.Yesterday }
        };

        _context.JobTickets.AddRange(testTickets);
        await _context.SaveChangesAsync();

        var query = new GetJobTicketsQuery
        {
            Status = "Active",
            CustomerId = 1,
            PageSize = 50
        };

        // Act
        var result = await _jobTicketService.GetPagedAsync(query);

        // Assert
        Assert.AreEqual(1, result.Data.Count);
        Assert.AreEqual("Active", result.Data[0].Status);
        Assert.AreEqual(1, result.Data[0].CustomerId);
    }

    [Test]
    public async Task CalculateJobTicketTotal_ComplexScenario_AccurateCalculation()
    {
        // Arrange - Complex scenario with multiple components and tax
        var jobTicket = new JobTicket
        {
            JobTicketId = Guid.NewGuid(),
            CustomerId = 1,
            CreatedDate = DateTime.UtcNow
        };

        _context.JobTickets.Add(jobTicket);

        // Add employee details
        _context.JobTicketEmployeeDetails.AddRange(new[]
        {
            new JobTicketEmployeeDetail
            {
                JobTicketId = jobTicket.JobTicketId,
                Hours = 8, Rate = 25.00m,
                TotalAmount = 200.00m
            },
            new JobTicketEmployeeDetail
            {
                JobTicketId = jobTicket.JobTicketId,
                Hours = 4, Rate = 30.00m,
                TotalAmount = 120.00m
            }
        });

        // Add equipment details
        _context.JobTicketEquipmentsDetails.Add(new JobTicketEquipmentsDetail
        {
            JobTicketId = jobTicket.JobTicketId,
            Hours = 6, Rate = 45.00m,
            TotalAmount = 270.00m
        });

        // Add material details
        _context.JobTicketMaterialDetails.Add(new JobTicketMaterialDetail
        {
            JobTicketId = jobTicket.JobTicketId,
            Quantity = 10, Rate = 15.00m,
            TotalAmount = 150.00m
        });

        await _context.SaveChangesAsync();

        var calculationService = _factory.Services.CreateScope()
            .ServiceProvider.GetRequiredService<IJobTicketCalculationService>();

        // Act
        await calculationService.CalculateAndUpdateTotalsAsync(jobTicket.JobTicketId);

        // Assert
        var updatedTicket = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);

        Assert.IsNotNull(updatedTicket);
        Assert.AreEqual(320.00m, updatedTicket.LaborAmount); // 200 + 120
        Assert.AreEqual(270.00m, updatedTicket.EquipmentAmount);
        Assert.AreEqual(150.00m, updatedTicket.MaterialAmount);
        Assert.AreEqual(740.00m, updatedTicket.SubTotal); // 320 + 270 + 150

        // Verify tax calculation (assuming 8.25% tax rate)
        var expectedTax = 740.00m * 0.0825m; // 61.05
        Assert.AreEqual(expectedTax, updatedTicket.TaxAmount, 0.01m);

        var expectedTotal = 740.00m + expectedTax;
        Assert.AreEqual(expectedTotal, updatedTicket.TotalJobTicketAmount, 0.01m);
    }

    [Test]
    public async Task DuplicateJobTicket_ValidTicket_CreatesExactCopy()
    {
        // Arrange
        var originalTicket = new JobTicket
        {
            JobTicketId = Guid.NewGuid(),
            TicketNumber = "ORIG-001",
            CustomerId = 1,
            Description = "Original ticket",
            WorkDate = DateTime.Today,
            CreatedDate = DateTime.UtcNow
        };

        _context.JobTickets.Add(originalTicket);

        _context.JobTicketEmployeeDetails.Add(new JobTicketEmployeeDetail
        {
            JobTicketId = originalTicket.JobTicketId,
            EmployeeId = Guid.NewGuid(),
            Hours = 8,
            Rate = 25.00m,
            TotalAmount = 200.00m
        });

        await _context.SaveChangesAsync();

        // Act
        var duplicatedTicket = await _jobTicketService.DuplicateAsync(originalTicket.JobTicketId);

        // Assert
        Assert.IsNotNull(duplicatedTicket);
        Assert.AreNotEqual(originalTicket.JobTicketId, duplicatedTicket.JobTicketId);
        Assert.AreNotEqual(originalTicket.TicketNumber, duplicatedTicket.TicketNumber);
        Assert.AreEqual(originalTicket.CustomerId, duplicatedTicket.CustomerId);
        Assert.AreEqual(originalTicket.Description, duplicatedTicket.Description);

        // Verify employee details were duplicated
        var duplicatedEmployees = await _context.JobTicketEmployeeDetails
            .Where(jte => jte.JobTicketId == duplicatedTicket.JobTicketId)
            .CountAsync();

        Assert.AreEqual(1, duplicatedEmployees);
    }

    [Test]
    public async Task JobTicketAPI_EndToEndWorkflow_AllOperationsWork()
    {
        // Arrange
        var createCommand = new CreateJobTicketCommand
        {
            CustomerId = 1,
            Description = "API test ticket",
            WorkDate = DateTime.Today,
            Employees = new List<JobTicketEmployeeDetailDto>
            {
                new() { EmployeeId = Guid.NewGuid(), Hours = 8, Rate = 25.00m }
            }
        };

        // Act & Assert

        // 1. Create job ticket
        var createResponse = await _client.PostAsJsonAsync("/api/v2/jobtickets", createCommand);
        createResponse.EnsureSuccessStatusCode();

        var createResult = await createResponse.Content
            .ReadFromJsonAsync<ApiResponseModel<JobTicketDto>>();

        Assert.IsNotNull(createResult?.Data);
        var ticketId = createResult.Data.JobTicketId;

        // 2. Get job ticket details
        var getResponse = await _client.GetAsync($"/api/v2/jobtickets/{ticketId}");
        getResponse.EnsureSuccessStatusCode();

        var getResult = await getResponse.Content
            .ReadFromJsonAsync<ApiResponseModel<JobTicketDto>>();

        Assert.IsNotNull(getResult?.Data);
        Assert.AreEqual(ticketId, getResult.Data.JobTicketId);

        // 3. Update job ticket
        var updateCommand = new UpdateJobTicketCommand
        {
            JobTicketId = ticketId,
            Description = "Updated API test ticket",
            Status = "Active"
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/v2/jobtickets/{ticketId}", updateCommand);
        updateResponse.EnsureSuccessStatusCode();

        // 4. Verify update
        var verifyResponse = await _client.GetAsync($"/api/v2/jobtickets/{ticketId}");
        var verifyResult = await verifyResponse.Content
            .ReadFromJsonAsync<ApiResponseModel<JobTicketDto>>();

        Assert.AreEqual("Updated API test ticket", verifyResult?.Data?.Description);
        Assert.AreEqual("Active", verifyResult?.Data?.Status);

        // 5. Get job tickets list
        var listResponse = await _client.GetAsync("/api/v2/jobtickets?pageSize=50");
        listResponse.EnsureSuccessStatusCode();

        var listResult = await listResponse.Content
            .ReadFromJsonAsync<ApiResponseModel<PagedResult<JobTicketDto>>>();

        Assert.IsNotNull(listResult?.Data);
        Assert.IsTrue(listResult.Data.Data.Any(jt => jt.JobTicketId == ticketId));
    }

    [Test]
    public async Task JobTicketStatusWorkflow_ValidTransitions_Success()
    {
        // Arrange
        var jobTicket = new JobTicket
        {
            JobTicketId = Guid.NewGuid(),
            Status = "Draft",
            CreatedDate = DateTime.UtcNow
        };

        _context.JobTickets.Add(jobTicket);
        await _context.SaveChangesAsync();

        // Act & Assert - Test valid status transitions

        // Draft -> Active
        var activateCommand = new UpdateJobTicketStatusCommand
        {
            JobTicketId = jobTicket.JobTicketId,
            NewStatus = "Active",
            UpdatedBy = Guid.NewGuid()
        };

        await _jobTicketService.UpdateStatusAsync(activateCommand);

        var activeTicket = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);
        Assert.AreEqual("Active", activeTicket.Status);

        // Active -> Completed
        var completeCommand = new UpdateJobTicketStatusCommand
        {
            JobTicketId = jobTicket.JobTicketId,
            NewStatus = "Completed",
            UpdatedBy = Guid.NewGuid()
        };

        await _jobTicketService.UpdateStatusAsync(completeCommand);

        var completedTicket = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);
        Assert.AreEqual("Completed", completedTicket.Status);
        Assert.IsNotNull(completedTicket.CompletedDate);
    }

    [Test]
    public async Task JobTicketValidation_InvalidData_ThrowsValidationException()
    {
        // Arrange
        var invalidCommand = new CreateJobTicketCommand
        {
            CustomerId = 0, // Invalid customer ID
            Description = "", // Empty description
            WorkDate = DateTime.MinValue, // Invalid work date
            Employees = new List<JobTicketEmployeeDetailDto>() // No employees
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => _jobTicketService.CreateAsync(invalidCommand));

        Assert.IsTrue(ex.Errors.Any(e => e.PropertyName == nameof(invalidCommand.CustomerId)));
        Assert.IsTrue(ex.Errors.Any(e => e.PropertyName == nameof(invalidCommand.Description)));
        Assert.IsTrue(ex.Errors.Any(e => e.PropertyName == nameof(invalidCommand.WorkDate)));
    }

    [Test]
    public async Task JobTicketSearch_VariousSearchTerms_ReturnsRelevantResults()
    {
        // Arrange - Create test data with searchable content
        var testTickets = new[]
        {
            new JobTicket
            {
                JobTicketId = Guid.NewGuid(),
                TicketNumber = "JT-001",
                Description = "Road construction project",
                CreatedDate = DateTime.UtcNow
            },
            new JobTicket
            {
                JobTicketId = Guid.NewGuid(),
                TicketNumber = "JT-002",
                Description = "Bridge maintenance work",
                CreatedDate = DateTime.UtcNow
            },
            new JobTicket
            {
                JobTicketId = Guid.NewGuid(),
                TicketNumber = "JT-003",
                Description = "Sidewalk repair",
                CreatedDate = DateTime.UtcNow
            }
        };

        _context.JobTickets.AddRange(testTickets);
        await _context.SaveChangesAsync();

        // Test search by ticket number
        var ticketNumberQuery = new GetJobTicketsQuery
        {
            SearchTerm = "JT-002",
            PageSize = 50
        };

        var ticketNumberResult = await _jobTicketService.GetPagedAsync(ticketNumberQuery);
        Assert.AreEqual(1, ticketNumberResult.Data.Count);
        Assert.AreEqual("JT-002", ticketNumberResult.Data[0].TicketNumber);

        // Test search by description
        var descriptionQuery = new GetJobTicketsQuery
        {
            SearchTerm = "construction",
            PageSize = 50
        };

        var descriptionResult = await _jobTicketService.GetPagedAsync(descriptionQuery);
        Assert.AreEqual(1, descriptionResult.Data.Count);
        Assert.IsTrue(descriptionResult.Data[0].Description.Contains("construction", StringComparison.OrdinalIgnoreCase));

        // Test partial match
        var partialQuery = new GetJobTicketsQuery
        {
            SearchTerm = "main",
            PageSize = 50
        };

        var partialResult = await _jobTicketService.GetPagedAsync(partialQuery);
        Assert.AreEqual(1, partialResult.Data.Count);
        Assert.IsTrue(partialResult.Data[0].Description.Contains("maintenance", StringComparison.OrdinalIgnoreCase));
    }

    [TearDown]
    public void TearDown()
    {
        _context?.Dispose();
        _client?.Dispose();
        _factory?.Dispose();
    }
}
```

### 3.2 Performance Testing
```csharp
[TestFixture]
public class FieldTicketsPerformanceTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    private RogueDbContext _context;
    private IJobTicketService _jobTicketService;

    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();

        var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<RogueDbContext>();
        _jobTicketService = scope.ServiceProvider.GetRequiredService<IJobTicketService>();
    }

    [Test]
    public async Task GetJobTickets_LargeDataset_PerformsWithinLimits()
    {
        // Arrange - Create large dataset
        var largeDataset = Enumerable.Range(1, 1000)
            .Select(i => new JobTicket
            {
                JobTicketId = Guid.NewGuid(),
                TicketNumber = $"PERF-{i:0000}",
                CustomerId = (i % 10) + 1,
                Description = $"Performance test ticket {i}",
                WorkDate = DateTime.Today.AddDays(-i % 365),
                CreatedDate = DateTime.UtcNow.AddHours(-i),
                Status = i % 3 == 0 ? "Completed" : i % 2 == 0 ? "Active" : "Draft"
            });

        _context.JobTickets.AddRange(largeDataset);
        await _context.SaveChangesAsync();

        var query = new GetJobTicketsQuery
        {
            PageSize = 50,
            PageNumber = 1
        };

        // Act
        var stopwatch = Stopwatch.StartNew();
        var result = await _jobTicketService.GetPagedAsync(query);
        stopwatch.Stop();

        // Assert
        Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 2000,
            "Query should complete within 2 seconds");
        Assert.AreEqual(50, result.Data.Count);
        Assert.AreEqual(1000, result.TotalCount);
        Assert.AreEqual(20, result.TotalPages);
    }

    [Test]
    public async Task CreateJobTicket_ConcurrentCreation_HandlesLoad()
    {
        // Arrange
        var concurrentTasks = new List<Task<JobTicketDto>>();

        // Act - Create 20 job tickets concurrently
        for (int i = 0; i < 20; i++)
        {
            var command = new CreateJobTicketCommand
            {
                CustomerId = (i % 5) + 1,
                Description = $"Concurrent test ticket {i}",
                WorkDate = DateTime.Today,
                Employees = new List<JobTicketEmployeeDetailDto>
                {
                    new() { EmployeeId = Guid.NewGuid(), Hours = 8, Rate = 25.00m }
                }
            };

            concurrentTasks.Add(_jobTicketService.CreateAsync(command));
        }

        var stopwatch = Stopwatch.StartNew();
        var results = await Task.WhenAll(concurrentTasks);
        stopwatch.Stop();

        // Assert
        Assert.AreEqual(20, results.Length);
        Assert.IsTrue(results.All(r => r != null && !string.IsNullOrEmpty(r.TicketNumber)));
        Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 10000,
            "Concurrent creation should complete within 10 seconds");

        // Verify all tickets were created with unique numbers
        var ticketNumbers = results.Select(r => r.TicketNumber).ToList();
        Assert.AreEqual(20, ticketNumbers.Distinct().Count(),
            "All ticket numbers should be unique");
    }

    [Test]
    public async Task JobTicketCalculations_ComplexScenario_PerformsEfficiently()
    {
        // Arrange - Create job ticket with many detail records
        var jobTicket = new JobTicket
        {
            JobTicketId = Guid.NewGuid(),
            CustomerId = 1,
            CreatedDate = DateTime.UtcNow
        };

        _context.JobTickets.Add(jobTicket);

        // Add many employee details
        var employees = Enumerable.Range(1, 50)
            .Select(i => new JobTicketEmployeeDetail
            {
                JobTicketId = jobTicket.JobTicketId,
                EmployeeId = Guid.NewGuid(),
                Hours = 8,
                Rate = 20 + i,
                TotalAmount = 8 * (20 + i)
            });

        _context.JobTicketEmployeeDetails.AddRange(employees);

        // Add many equipment details
        var equipment = Enumerable.Range(1, 20)
            .Select(i => new JobTicketEquipmentsDetail
            {
                JobTicketId = jobTicket.JobTicketId,
                AssetId = Guid.NewGuid(),
                Hours = 4,
                Rate = 50 + i,
                TotalAmount = 4 * (50 + i)
            });

        _context.JobTicketEquipmentsDetails.AddRange(equipment);

        await _context.SaveChangesAsync();

        var calculationService = _factory.Services.CreateScope()
            .ServiceProvider.GetRequiredService<IJobTicketCalculationService>();

        // Act
        var stopwatch = Stopwatch.StartNew();
        await calculationService.CalculateAndUpdateTotalsAsync(jobTicket.JobTicketId);
        stopwatch.Stop();

        // Assert
        Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 1000,
            "Complex calculation should complete within 1 second");

        var updatedTicket = await _context.JobTickets
            .FirstOrDefaultAsync(jt => jt.JobTicketId == jobTicket.JobTicketId);

        Assert.IsNotNull(updatedTicket);
        Assert.Greater(updatedTicket.LaborAmount, 0);
        Assert.Greater(updatedTicket.EquipmentAmount, 0);
        Assert.Greater(updatedTicket.TotalJobTicketAmount, 0);
    }

    [Test]
    public async Task JobTicketAPI_HighThroughput_MaintainsPerformance()
    {
        // Arrange - Prepare for high throughput test
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act - Make 100 concurrent API calls
        for (int i = 0; i < 100; i++)
        {
            tasks.Add(_client.GetAsync("/api/v2/jobtickets?pageSize=10"));
        }

        var stopwatch = Stopwatch.StartNew();
        var responses = await Task.WhenAll(tasks);
        stopwatch.Stop();

        // Assert
        Assert.IsTrue(responses.All(r => r.IsSuccessStatusCode),
            "All API calls should succeed");

        Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 15000,
            "100 concurrent API calls should complete within 15 seconds");

        var averageResponseTime = stopwatch.ElapsedMilliseconds / 100.0;
        Assert.LessOrEqual(averageResponseTime, 500,
            "Average response time should be under 500ms");
    }

    [Test]
    public async Task JobTicketSearch_FullTextSearch_RespondsQuickly()
    {
        // Arrange - Create diverse dataset for search testing
        var searchTestData = new[]
        {
            "Road construction and asphalt repair work",
            "Bridge maintenance and inspection services",
            "Sidewalk installation project downtown",
            "Parking lot resurfacing and line painting",
            "Highway guardrail replacement work",
            "Traffic signal installation and wiring",
            "Storm drain cleaning and repair",
            "Street lighting maintenance and bulb replacement",
            "Concrete curb and gutter installation",
            "Landscape maintenance and tree trimming"
        };

        var testTickets = searchTestData.Select((desc, i) => new JobTicket
        {
            JobTicketId = Guid.NewGuid(),
            TicketNumber = $"SEARCH-{i + 1:000}",
            Description = desc,
            CustomerId = (i % 3) + 1,
            CreatedDate = DateTime.UtcNow
        });

        _context.JobTickets.AddRange(testTickets);
        await _context.SaveChangesAsync();

        var searchTerms = new[] { "road", "bridge", "maintenance", "installation", "repair" };

        // Act & Assert - Test various search scenarios
        foreach (var searchTerm in searchTerms)
        {
            var query = new GetJobTicketsQuery
            {
                SearchTerm = searchTerm,
                PageSize = 50
            };

            var stopwatch = Stopwatch.StartNew();
            var result = await _jobTicketService.GetPagedAsync(query);
            stopwatch.Stop();

            Assert.LessOrEqual(stopwatch.ElapsedMilliseconds, 1000,
                $"Search for '{searchTerm}' should complete within 1 second");

            Assert.IsTrue(result.Data.All(jt =>
                jt.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)),
                $"All results should contain search term '{searchTerm}'");
        }
    }

    [TearDown]
    public void TearDown()
    {
        _context?.Dispose();
        _client?.Dispose();
        _factory?.Dispose();
    }
}
```

---

## Migration Success Criteria

### Technical Success Metrics
- ✅ **API Response Times**: All endpoints respond within 500ms for typical queries
- ✅ **Database Performance**: Complex calculations complete within 2 seconds
- ✅ **Concurrent Operations**: Handle 20+ simultaneous job ticket creations
- ✅ **Search Performance**: Full-text search returns results within 1 second
- ✅ **Real-time Updates**: SignalR notifications delivered within 100ms
- ✅ **Zero Data Loss**: All existing job tickets and calculations preserved exactly

### Business Success Metrics
- ✅ **User Experience**: Modern interface reduces task completion time by 30%
- ✅ **Mobile Responsiveness**: Full functionality on tablets and smartphones
- ✅ **Real-time Visibility**: Dashboard updates immediately upon job ticket changes
- ✅ **Workflow Efficiency**: Bulk operations reduce administrative overhead
- ✅ **Financial Accuracy**: All tax and pricing calculations identical to legacy system

### Migration-Specific Metrics
- ✅ **Feature Parity**: 100% of existing functionality available in modern interface
- ✅ **Integration Continuity**: QuickBooks sync continues uninterrupted
- ✅ **Audit Trail**: Complete change history preserved during migration
- ✅ **User Training**: Zero additional training required for basic operations
- ✅ **System Reliability**: 99.9% uptime during migration period

---

## Risk Assessment & Mitigation

### High-Risk Areas
1. **Financial Calculation Logic** - Any error affects revenue
   - **Mitigation**: Comprehensive unit tests for all calculation scenarios
   - **Validation**: Side-by-side comparison with legacy calculations

2. **Real-time Updates** - SignalR complexity could cause issues
   - **Mitigation**: Fallback to polling if SignalR fails
   - **Testing**: Load testing with multiple concurrent users

3. **Data Migration** - Large volume job ticket history
   - **Mitigation**: Phased migration with validation at each step
   - **Rollback**: Complete database restore capability

### Medium-Risk Areas
1. **User Interface Changes** - Staff adaptation to modern interface
   - **Mitigation**: Parallel deployment allowing gradual transition
   - **Training**: Video tutorials and documentation

2. **Search Performance** - Full-text search on large datasets
   - **Mitigation**: Database indexing optimization
   - **Fallback**: Simple filtering if search performance degrades

### Low-Risk Areas
1. **API Compatibility** - Well-established patterns
2. **Database Schema** - Minimal changes to existing structure
3. **Integration Points** - QuickBooks API calls unchanged

---

**Field Tickets Module Migration Status**: Ready for Implementation
**Estimated Completion**: 10 days intensive development
**Business Impact**: Critical - Core revenue system enhancement
**Success Probability**: HIGH - Proven patterns with comprehensive testing