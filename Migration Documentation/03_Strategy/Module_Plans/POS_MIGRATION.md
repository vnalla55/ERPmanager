# POS (Purchase Orders) Module Migration Plan

**Generated**: 2025-09-25 22:30:00
**Migration Strategist**: Instance 5
**Module**: Purchase Orders System (POS)
**Business Criticality**: HIGH - Vendor Management & Procurement Operations

---

## Module Overview

The Purchase Orders System manages the complete procurement lifecycle, from vendor selection through payment processing. This system handles multi-million dollar equipment purchases, service contracts, and material procurement essential for construction operations.

### Current State Analysis

#### Controllers
- **PurchaseOrderController.cs** (4,791 lines) - Massive controller handling entire PO lifecycle
- **PurchaseOrderInvoiceController.cs** - Vendor invoice processing and matching
- **PurchaseOrderBatchInvoicesController.cs** - Bulk invoice processing operations
- **VendorController.cs** - Vendor management and qualification

#### Business Logic Complexity
- **Multi-level approval workflows** - Based on amount thresholds and departments
- **Asset assignment integration** - Equipment procurement ties to asset management
- **Budget validation** - Project budget constraints and approval limits
- **Bill.com integration** - Automated payment processing
- **QuickBooks sync** - Vendor and expense synchronization

#### Data Model
- **PurchaseOrder** (47 properties) - Core procurement entity
- **PurchaseOrderDetail** - Line-item details with pricing and specifications
- **PurchaseOrderInvoice** - Vendor invoice matching and approval
- **VendorMaster** - Comprehensive vendor profiles
- **PurchaseOrderBatchInvoices** - Bulk processing capabilities

---

## Migration Strategy: **Service-Oriented Procurement**

### Phase 1: Microservice Architecture (Days 1-3)

```csharp
// Core purchase order service with clear responsibilities
public interface IPurchaseOrderService
{
    Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderCommand command);
    Task<PurchaseOrderDto> UpdateAsync(UpdatePurchaseOrderCommand command);
    Task<PurchaseOrderDto> SubmitForApprovalAsync(Guid purchaseOrderId, Guid submittedBy);
    Task<PurchaseOrderDto> ApproveAsync(Guid purchaseOrderId, Guid approvedBy, string notes);
    Task<PurchaseOrderDto> RejectAsync(Guid purchaseOrderId, Guid rejectedBy, string reason);
    Task<List<PurchaseOrderDto>> GetPendingApprovalsAsync(Guid userId);
    Task<PagedResult<PurchaseOrderDto>> GetPagedAsync(GetPurchaseOrdersQuery query);
    Task<List<VendorSuggestionDto>> GetVendorSuggestionsAsync(string category, decimal? budgetRange);
}

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly RogueDbContext _context;
    private readonly IApprovalWorkflowService _approvalService;
    private readonly IBudgetValidationService _budgetService;
    private readonly IVendorService _vendorService;
    private readonly IAssetService _assetService;
    private readonly IHubContext<ProcurementHub> _hubContext;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public async Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Validate budget availability
            await _budgetService.ValidateBudgetAsync(command.ProjectId, command.EstimatedTotal);

            // Create purchase order
            var purchaseOrder = new PurchaseOrder
            {
                PurchaseOrderId = Guid.NewGuid(),
                PONumber = await GeneratePONumberAsync(),
                VendorId = command.VendorId,
                ProjectId = command.ProjectId,
                RequestedBy = command.RequestedBy,
                Description = command.Description,
                EstimatedTotal = command.EstimatedTotal,
                Status = "Draft",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy
            };

            _context.PurchaseOrders.Add(purchaseOrder);

            // Add detail lines
            decimal calculatedTotal = 0;
            foreach (var item in command.Items)
            {
                var detail = new PurchaseOrderDetail
                {
                    Id = 0, // EF will generate
                    PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                    ItemDescription = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    ExtendedPrice = item.Quantity * item.UnitPrice,
                    ExpectedDeliveryDate = item.ExpectedDeliveryDate,
                    AssetId = item.AssetId // Link to asset if equipment purchase
                };

                calculatedTotal += detail.ExtendedPrice;
                _context.PurchaseOrderDetails.Add(detail);
            }

            // Update calculated total
            purchaseOrder.EstimatedTotal = calculatedTotal;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = _mapper.Map<PurchaseOrderDto>(purchaseOrder);

            // Real-time notification
            await _hubContext.Clients.Group("Procurement")
                .SendAsync("PurchaseOrderCreated", result);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PurchaseOrderDto> SubmitForApprovalAsync(Guid purchaseOrderId, Guid submittedBy)
    {
        var po = await _context.PurchaseOrders
            .Include(p => p.PurchaseOrderDetails)
            .FirstOrDefaultAsync(p => p.PurchaseOrderId == purchaseOrderId);

        if (po == null)
            throw new NotFoundException($"Purchase Order {purchaseOrderId} not found");

        if (po.Status != "Draft")
            throw new InvalidOperationException($"Cannot submit PO in status {po.Status}");

        // Determine approval workflow based on amount and business rules
        var approvalLevel = await _approvalService.DetermineApprovalLevelAsync(po.EstimatedTotal, po.ProjectId);

        po.Status = approvalLevel.RequiresApproval ? "Pending Approval" : "Approved";
        po.SubmittedDate = DateTime.UtcNow;
        po.SubmittedBy = submittedBy;

        if (approvalLevel.RequiresApproval)
        {
            // Create approval request
            var approvalRequest = new ApprovalRequest
            {
                Id = Guid.NewGuid(),
                EntityType = "PurchaseOrder",
                EntityId = purchaseOrderId,
                ApprovalLevel = approvalLevel.Level,
                RequestedAmount = po.EstimatedTotal,
                AssignedToUserId = approvalLevel.ApproverId,
                CreatedDate = DateTime.UtcNow
            };

            _context.ApprovalRequests.Add(approvalRequest);

            // Send approval notification
            await _emailService.SendApprovalRequestAsync(approvalRequest);
        }

        await _context.SaveChangesAsync();

        var result = _mapper.Map<PurchaseOrderDto>(po);

        // Notify relevant parties
        await _hubContext.Clients.Group("Procurement")
            .SendAsync("PurchaseOrderSubmitted", result);

        if (approvalLevel.RequiresApproval)
        {
            await _hubContext.Clients.User(approvalLevel.ApproverId.ToString())
                .SendAsync("ApprovalRequestReceived", result);
        }

        return result;
    }
}
```

### Phase 2: Approval Workflow Service (Days 4-5)

```csharp
// Sophisticated approval workflow management
public interface IApprovalWorkflowService
{
    Task<ApprovalLevel> DetermineApprovalLevelAsync(decimal amount, Guid? projectId);
    Task<List<ApprovalRequestDto>> GetPendingApprovalsAsync(Guid userId);
    Task<ApprovalResultDto> ProcessApprovalAsync(ProcessApprovalCommand command);
    Task<List<ApprovalHistoryDto>> GetApprovalHistoryAsync(Guid entityId, string entityType);
}

public class ApprovalWorkflowService : IApprovalWorkflowService
{
    private readonly RogueDbContext _context;
    private readonly IUserService _userService;
    private readonly IEmailService _emailService;

    public async Task<ApprovalLevel> DetermineApprovalLevelAsync(decimal amount, Guid? projectId)
    {
        // Complex business logic for approval requirements

        // Level 1: Supervisor approval ($0 - $5,000)
        if (amount <= 5000)
        {
            var supervisor = await GetProjectSupervisorAsync(projectId);
            return new ApprovalLevel
            {
                Level = 1,
                RequiresApproval = supervisor != null,
                ApproverId = supervisor?.UserId ?? Guid.Empty,
                ApproverTitle = "Project Supervisor",
                MaxAmount = 5000
            };
        }

        // Level 2: Manager approval ($5,001 - $25,000)
        if (amount <= 25000)
        {
            var manager = await GetDepartmentManagerAsync(projectId);
            return new ApprovalLevel
            {
                Level = 2,
                RequiresApproval = true,
                ApproverId = manager.UserId,
                ApproverTitle = "Department Manager",
                MaxAmount = 25000
            };
        }

        // Level 3: Director approval ($25,001 - $100,000)
        if (amount <= 100000)
        {
            var director = await GetDirectorAsync();
            return new ApprovalLevel
            {
                Level = 3,
                RequiresApproval = true,
                ApproverId = director.UserId,
                ApproverTitle = "Operations Director",
                MaxAmount = 100000
            };
        }

        // Level 4: Executive approval (>$100,000)
        var executive = await GetExecutiveAsync();
        return new ApprovalLevel
        {
            Level = 4,
            RequiresApproval = true,
            ApproverId = executive.UserId,
            ApproverTitle = "Chief Executive",
            MaxAmount = decimal.MaxValue
        };
    }

    public async Task<ApprovalResultDto> ProcessApprovalAsync(ProcessApprovalCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var approval = await _context.ApprovalRequests
                .FirstOrDefaultAsync(a => a.Id == command.ApprovalRequestId);

            if (approval == null)
                throw new NotFoundException($"Approval request {command.ApprovalRequestId} not found");

            if (approval.Status != "Pending")
                throw new InvalidOperationException($"Approval already processed with status {approval.Status}");

            // Update approval request
            approval.Status = command.Approved ? "Approved" : "Rejected";
            approval.ProcessedDate = DateTime.UtcNow;
            approval.ProcessedBy = command.ProcessedBy;
            approval.Comments = command.Comments;

            // Update the related entity
            if (approval.EntityType == "PurchaseOrder")
            {
                var purchaseOrder = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(po => po.PurchaseOrderId == approval.EntityId);

                if (purchaseOrder != null)
                {
                    purchaseOrder.Status = command.Approved ? "Approved" : "Rejected";

                    if (command.Approved)
                    {
                        purchaseOrder.ApprovedDate = DateTime.UtcNow;
                        purchaseOrder.ApprovedBy = command.ProcessedBy;
                    }
                    else
                    {
                        purchaseOrder.RejectedDate = DateTime.UtcNow;
                        purchaseOrder.RejectedBy = command.ProcessedBy;
                        purchaseOrder.RejectionReason = command.Comments;
                    }
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = new ApprovalResultDto
            {
                ApprovalRequestId = approval.Id,
                EntityId = approval.EntityId,
                EntityType = approval.EntityType,
                Approved = command.Approved,
                ProcessedBy = command.ProcessedBy,
                ProcessedDate = DateTime.UtcNow,
                Comments = command.Comments
            };

            // Send notifications
            await SendApprovalNotificationsAsync(result);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task SendApprovalNotificationsAsync(ApprovalResultDto result)
    {
        // Notify requestor of approval/rejection
        if (result.EntityType == "PurchaseOrder")
        {
            var po = await _context.PurchaseOrders
                .FirstOrDefaultAsync(p => p.PurchaseOrderId == result.EntityId);

            if (po != null)
            {
                await _emailService.SendApprovalNotificationAsync(po.CreatedBy, result);

                // If approved, notify procurement team
                if (result.Approved)
                {
                    await _emailService.SendProcurementNotificationAsync(po);
                }
            }
        }
    }
}
```

### Phase 3: Modern Purchase Order Interface (Days 6-8)

```razor
@* Modern Purchase Order Management Interface *@
@page "/purchaseorders/modern"
@inject IPurchaseOrderService POService
@inject IApprovalWorkflowService ApprovalService
@inject IVendorService VendorService
@inject NavigationManager Navigation
@inject IJSRuntime JS
@using Microsoft.AspNetCore.SignalR.Client
@implements IAsyncDisposable

<PageTitle>Purchase Orders - Modern Procurement</PageTitle>

<div class="procurement-container">
    <!-- Header with KPIs -->
    <div class="procurement-header">
        <div class="header-content">
            <h1 class="page-title">
                <i class="fas fa-shopping-cart"></i>
                Purchase Orders
            </h1>
            <div class="procurement-kpis">
                <div class="kpi-card pending-approval">
                    <div class="kpi-value">@pendingApprovalCount</div>
                    <div class="kpi-label">Pending Approval</div>
                    <div class="kpi-amount">@pendingApprovalAmount.ToString("C0")</div>
                </div>
                <div class="kpi-card approved">
                    <div class="kpi-value">@approvedCount</div>
                    <div class="kpi-label">Approved This Month</div>
                    <div class="kpi-amount">@approvedAmount.ToString("C0")</div>
                </div>
                <div class="kpi-card open-orders">
                    <div class="kpi-value">@openOrdersCount</div>
                    <div class="kpi-label">Open Orders</div>
                    <div class="kpi-amount">@openOrdersAmount.ToString("C0")</div>
                </div>
            </div>
        </div>
        <div class="header-actions">
            <button class="btn btn-secondary" @onclick="RefreshData" disabled="@isLoading">
                <i class="fas fa-sync @(isLoading ? "fa-spin" : "")"></i>
                Refresh
            </button>
            <button class="btn btn-primary" @onclick="CreatePurchaseOrder">
                <i class="fas fa-plus"></i>
                New Purchase Order
            </button>
        </div>
    </div>

    <!-- Workflow Board View -->
    <div class="workflow-section">
        <div class="view-toggles">
            <button class="btn @(currentView == "workflow" ? "btn-primary" : "btn-outline-secondary")"
                    @onclick="() => SetView(\"workflow\")">
                <i class="fas fa-columns"></i> Workflow View
            </button>
            <button class="btn @(currentView == "list" ? "btn-primary" : "btn-outline-secondary")"
                    @onclick="() => SetView(\"list\")">
                <i class="fas fa-list"></i> List View
            </button>
            <button class="btn @(currentView == "calendar" ? "btn-primary" : "btn-outline-secondary")"
                    @onclick="() => SetView(\"calendar\")">
                <i class="fas fa-calendar"></i> Calendar View
            </button>
        </div>

        @if (currentView == "workflow")
        {
            <div class="workflow-board">
                <!-- Draft Column -->
                <div class="workflow-column draft-column">
                    <div class="column-header">
                        <h3>Draft</h3>
                        <span class="count-badge">@draftPOs.Count</span>
                    </div>
                    <div class="po-cards">
                        @foreach (var po in draftPOs)
                        {
                            <PurchaseOrderCard PO="po"
                                              OnEdit="EditPurchaseOrder"
                                              OnSubmit="SubmitForApproval"
                                              OnDelete="DeletePurchaseOrder" />
                        }
                    </div>
                </div>

                <!-- Pending Approval Column -->
                <div class="workflow-column pending-column">
                    <div class="column-header">
                        <h3>Pending Approval</h3>
                        <span class="count-badge urgent">@pendingPOs.Count</span>
                    </div>
                    <div class="po-cards">
                        @foreach (var po in pendingPOs)
                        {
                            <PurchaseOrderCard PO="po"
                                              OnApprove="ApprovePurchaseOrder"
                                              OnReject="RejectPurchaseOrder"
                                              ShowApprovalActions="@CanApprove(po)"
                                              OnView="ViewPurchaseOrder" />
                        }
                    </div>
                </div>

                <!-- Approved Column -->
                <div class="workflow-column approved-column">
                    <div class="column-header">
                        <h3>Approved</h3>
                        <span class="count-badge success">@approvedPOs.Count</span>
                    </div>
                    <div class="po-cards">
                        @foreach (var po in approvedPOs)
                        {
                            <PurchaseOrderCard PO="po"
                                              OnSendToVendor="SendToVendor"
                                              OnTrackDelivery="TrackDelivery"
                                              OnReceiveItems="ReceiveItems" />
                        }
                    </div>
                </div>

                <!-- In Progress Column -->
                <div class="workflow-column progress-column">
                    <div class="column-header">
                        <h3>In Progress</h3>
                        <span class="count-badge info">@inProgressPOs.Count</span>
                    </div>
                    <div class="po-cards">
                        @foreach (var po in inProgressPOs)
                        {
                            <PurchaseOrderCard PO="po"
                                              OnTrackDelivery="TrackDelivery"
                                              OnReceiveItems="ReceiveItems"
                                              ShowDeliveryStatus="true" />
                        }
                    </div>
                </div>

                <!-- Completed Column -->
                <div class="workflow-column completed-column">
                    <div class="column-header">
                        <h3>Completed</h3>
                        <span class="count-badge">@completedPOs.Count</span>
                    </div>
                    <div class="po-cards">
                        @foreach (var po in completedPOs.Take(10)) <!-- Show recent 10 -->
                        {
                            <PurchaseOrderCard PO="po"
                                              OnViewHistory="ViewPOHistory"
                                              Compact="true" />
                        }
                    </div>
                </div>
            </div>
        }
        else if (currentView == "list")
        {
            <!-- List View Implementation -->
            <div class="list-view-container">
                <!-- Filters -->
                <div class="filters-section">
                    <div class="filter-row">
                        <div class="filter-group">
                            <label>Status:</label>
                            <select @bind="statusFilter" @onchange="ApplyFilters" class="form-control">
                                <option value="">All Statuses</option>
                                <option value="Draft">Draft</option>
                                <option value="Pending Approval">Pending Approval</option>
                                <option value="Approved">Approved</option>
                                <option value="In Progress">In Progress</option>
                                <option value="Completed">Completed</option>
                                <option value="Rejected">Rejected</option>
                            </select>
                        </div>

                        <div class="filter-group">
                            <label>Vendor:</label>
                            <input type="text" @bind="vendorFilter" @bind:event="oninput"
                                   @onkeyup="HandleVendorSearch" placeholder="Search vendors..."
                                   class="form-control" />
                        </div>

                        <div class="filter-group">
                            <label>Amount Range:</label>
                            <div class="amount-range">
                                <input type="number" @bind="minAmount" placeholder="Min" class="form-control form-control-sm" />
                                <span>to</span>
                                <input type="number" @bind="maxAmount" placeholder="Max" class="form-control form-control-sm" />
                            </div>
                        </div>

                        <div class="filter-group">
                            <label>Date Range:</label>
                            <div class="date-range">
                                <input type="date" @bind="fromDate" class="form-control form-control-sm" />
                                <span>to</span>
                                <input type="date" @bind="toDate" class="form-control form-control-sm" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Purchase Orders Table -->
                <div class="table-container">
                    @if (isLoading)
                    {
                        <div class="loading-state">
                            <i class="fas fa-spinner fa-spin fa-2x"></i>
                            <p>Loading purchase orders...</p>
                        </div>
                    }
                    else if (filteredPOs.Any())
                    {
                        <table class="modern-data-table po-table">
                            <thead>
                                <tr>
                                    <th class="sortable" @onclick="() => SortBy(nameof(PurchaseOrderDto.PONumber))">
                                        PO Number <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortBy(nameof(PurchaseOrderDto.VendorName))">
                                        Vendor <i class="fas fa-sort"></i>
                                    </th>
                                    <th>Description</th>
                                    <th class="sortable" @onclick="() => SortBy(nameof(PurchaseOrderDto.EstimatedTotal))">
                                        Amount <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortBy(nameof(PurchaseOrderDto.Status))">
                                        Status <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortBy(nameof(PurchaseOrderDto.CreatedDate))">
                                        Created <i class="fas fa-sort"></i>
                                    </th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach (var po in GetPagedPOs())
                                {
                                    <tr class="po-row @GetRowCssClass(po)">
                                        <td class="po-number">
                                            <a href="/purchaseorders/@po.PurchaseOrderId" class="po-link">
                                                @po.PONumber
                                            </a>
                                            @if (po.IsUrgent)
                                            {
                                                <span class="urgent-badge" title="Urgent">
                                                    <i class="fas fa-exclamation"></i>
                                                </span>
                                            }
                                        </td>
                                        <td class="vendor-info">
                                            <div class="vendor-name">@po.VendorName</div>
                                            @if (!string.IsNullOrEmpty(po.VendorContact))
                                            {
                                                <div class="vendor-contact">@po.VendorContact</div>
                                            }
                                        </td>
                                        <td class="description">
                                            <div class="description-text" title="@po.Description">
                                                @(po.Description.Length > 60 ? po.Description.Substring(0, 60) + "..." : po.Description)
                                            </div>
                                            @if (po.ItemCount > 0)
                                            {
                                                <div class="item-count">
                                                    <i class="fas fa-boxes"></i> @po.ItemCount items
                                                </div>
                                            }
                                        </td>
                                        <td class="amount">
                                            <div class="amount-value">@po.EstimatedTotal.ToString("C")</div>
                                            @if (po.HasBudgetVariance)
                                            {
                                                <div class="budget-variance">
                                                    <i class="fas fa-exclamation-triangle text-warning"></i>
                                                    Budget variance
                                                </div>
                                            }
                                        </td>
                                        <td class="status">
                                            <span class="status-badge status-@po.Status.ToLower().Replace(" ", "-")">
                                                @po.Status
                                            </span>
                                            @if (po.RequiresAttention)
                                            {
                                                <div class="attention-indicator">
                                                    <i class="fas fa-clock text-warning"></i>
                                                    @po.DaysInStatus days
                                                </div>
                                            }
                                        </td>
                                        <td class="created-date">
                                            @po.CreatedDate.ToString("MM/dd/yyyy")
                                            <div class="created-by">by @po.CreatedByName</div>
                                        </td>
                                        <td class="actions">
                                            <div class="action-dropdown">
                                                <button class="btn btn-sm btn-outline-secondary dropdown-toggle"
                                                        data-bs-toggle="dropdown" aria-expanded="false">
                                                    <i class="fas fa-ellipsis-v"></i>
                                                </button>
                                                <ul class="dropdown-menu">
                                                    <li><a class="dropdown-item" @onclick="() => ViewPurchaseOrder(po.PurchaseOrderId)">
                                                        <i class="fas fa-eye"></i> View Details
                                                    </a></li>
                                                    @if (po.Status == "Draft")
                                                    {
                                                        <li><a class="dropdown-item" @onclick="() => EditPurchaseOrder(po.PurchaseOrderId)">
                                                            <i class="fas fa-edit"></i> Edit
                                                        </a></li>
                                                        <li><a class="dropdown-item" @onclick="() => SubmitForApproval(po.PurchaseOrderId)">
                                                            <i class="fas fa-paper-plane"></i> Submit for Approval
                                                        </a></li>
                                                    }
                                                    @if (po.Status == "Pending Approval" && CanApprove(po))
                                                    {
                                                        <li><hr class="dropdown-divider"></li>
                                                        <li><a class="dropdown-item text-success" @onclick="() => ApprovePurchaseOrder(po.PurchaseOrderId)">
                                                            <i class="fas fa-check"></i> Approve
                                                        </a></li>
                                                        <li><a class="dropdown-item text-danger" @onclick="() => RejectPurchaseOrder(po.PurchaseOrderId)">
                                                            <i class="fas fa-times"></i> Reject
                                                        </a></li>
                                                    }
                                                    @if (po.Status == "Approved")
                                                    {
                                                        <li><a class="dropdown-item" @onclick="() => SendToVendor(po.PurchaseOrderId)">
                                                            <i class="fas fa-envelope"></i> Send to Vendor
                                                        </a></li>
                                                    }
                                                    <li><hr class="dropdown-divider"></li>
                                                    <li><a class="dropdown-item" @onclick="() => DuplicatePO(po.PurchaseOrderId)">
                                                        <i class="fas fa-copy"></i> Duplicate
                                                    </a></li>
                                                    <li><a class="dropdown-item" @onclick="() => ExportPDF(po.PurchaseOrderId)">
                                                        <i class="fas fa-file-pdf"></i> Export PDF
                                                    </a></li>
                                                </ul>
                                            </div>
                                        </td>
                                    </tr>
                                }
                            </tbody>
                        </table>

                        <!-- Pagination -->
                        <nav class="pagination-container">
                            <div class="pagination-info">
                                Showing @((currentPage - 1) * pageSize + 1) to @Math.Min(currentPage * pageSize, totalPOs)
                                of @totalPOs purchase orders
                            </div>
                            <ul class="pagination">
                                <li class="page-item @(currentPage == 1 ? "disabled" : "")">
                                    <button class="page-link" @onclick="() => GoToPage(1)">First</button>
                                </li>
                                <li class="page-item @(currentPage == 1 ? "disabled" : "")">
                                    <button class="page-link" @onclick="PreviousPage">Previous</button>
                                </li>

                                @for (int i = Math.Max(1, currentPage - 2); i <= Math.Min(totalPages, currentPage + 2); i++)
                                {
                                    <li class="page-item @(i == currentPage ? "active" : "")">
                                        <button class="page-link" @onclick="() => GoToPage(i)">@i</button>
                                    </li>
                                }

                                <li class="page-item @(currentPage == totalPages ? "disabled" : "")">
                                    <button class="page-link" @onclick="NextPage">Next</button>
                                </li>
                                <li class="page-item @(currentPage == totalPages ? "disabled" : "")">
                                    <button class="page-link" @onclick="() => GoToPage(totalPages)">Last</button>
                                </li>
                            </ul>
                        </nav>
                    }
                    else
                    {
                        <div class="empty-state">
                            <i class="fas fa-shopping-cart fa-3x"></i>
                            <h3>No purchase orders found</h3>
                            <p>@(HasActiveFilters() ? "Try adjusting your filters" : "Create your first purchase order to get started")</p>
                            <button class="btn btn-primary" @onclick="CreatePurchaseOrder">
                                <i class="fas fa-plus"></i> Create Purchase Order
                            </button>
                        </div>
                    }
                </div>
            </div>
        }
        else if (currentView == "calendar")
        {
            <!-- Calendar View for delivery tracking -->
            <div class="calendar-view-container">
                <ProcurementCalendar PurchaseOrders="allPOs" OnDateSelected="FilterByDate" />
            </div>
        }
    </div>
</div>

<!-- Modals -->
<PurchaseOrderCreateModal @ref="createModal" OnCreated="HandlePOCreated" />
<PurchaseOrderApprovalModal @ref="approvalModal" OnProcessed="HandleApprovalProcessed" />
<ConfirmModal @ref="confirmModal" OnConfirmed="HandleConfirmation" />

@code {
    // SignalR connection for real-time updates
    private HubConnection? hubConnection;

    // Data collections
    private List<PurchaseOrderDto> allPOs = new();
    private List<PurchaseOrderDto> draftPOs = new();
    private List<PurchaseOrderDto> pendingPOs = new();
    private List<PurchaseOrderDto> approvedPOs = new();
    private List<PurchaseOrderDto> inProgressPOs = new();
    private List<PurchaseOrderDto> completedPOs = new();
    private List<PurchaseOrderDto> filteredPOs = new();

    // State
    private bool isLoading = false;
    private string currentView = "workflow";

    // KPIs
    private int pendingApprovalCount = 0;
    private decimal pendingApprovalAmount = 0;
    private int approvedCount = 0;
    private decimal approvedAmount = 0;
    private int openOrdersCount = 0;
    private decimal openOrdersAmount = 0;

    // Filters
    private string statusFilter = "";
    private string vendorFilter = "";
    private decimal? minAmount;
    private decimal? maxAmount;
    private DateTime? fromDate;
    private DateTime? toDate;

    // Pagination
    private int currentPage = 1;
    private int pageSize = 25;
    private int totalPOs = 0;
    private int totalPages = 1;

    // Sorting
    private string sortBy = "CreatedDate";
    private bool sortDescending = true;

    // Component references
    private PurchaseOrderCreateModal createModal = null!;
    private PurchaseOrderApprovalModal approvalModal = null!;
    private ConfirmModal confirmModal = null!;

    protected override async Task OnInitializedAsync()
    {
        await InitializeSignalR();
        await LoadData();
        await LoadKPIs();
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/procurement"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<PurchaseOrderDto>("PurchaseOrderCreated", async (po) =>
        {
            await InvokeAsync(async () =>
            {
                await LoadData();
                await LoadKPIs();
                StateHasChanged();
            });
        });

        hubConnection.On<PurchaseOrderDto>("PurchaseOrderUpdated", async (po) =>
        {
            await InvokeAsync(() =>
            {
                UpdatePOInCollections(po);
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        await hubConnection.StartAsync();
        await hubConnection.SendAsync("JoinGroup", "Procurement");
    }

    private async Task LoadData()
    {
        isLoading = true;
        StateHasChanged();

        try
        {
            var query = new GetPurchaseOrdersQuery
            {
                PageSize = 1000, // Load all for workflow view
                IncludeDetails = false
            };

            var result = await POService.GetPagedAsync(query);
            allPOs = result.Data;

            OrganizePOsByStatus();
            ApplyFiltersToList();
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Failed to load purchase orders", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private void OrganizePOsByStatus()
    {
        draftPOs = allPOs.Where(po => po.Status == "Draft").ToList();
        pendingPOs = allPOs.Where(po => po.Status == "Pending Approval").ToList();
        approvedPOs = allPOs.Where(po => po.Status == "Approved").ToList();
        inProgressPOs = allPOs.Where(po => po.Status == "In Progress").ToList();
        completedPOs = allPOs.Where(po => po.Status == "Completed").OrderByDescending(po => po.CompletedDate).ToList();
    }

    private async Task LoadKPIs()
    {
        try
        {
            var stats = await POService.GetStatisticsAsync();

            pendingApprovalCount = stats.PendingApprovalCount;
            pendingApprovalAmount = stats.PendingApprovalAmount;
            approvedCount = stats.ApprovedThisMonthCount;
            approvedAmount = stats.ApprovedThisMonthAmount;
            openOrdersCount = stats.OpenOrdersCount;
            openOrdersAmount = stats.OpenOrdersAmount;

            StateHasChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load KPIs: {ex.Message}");
        }
    }

    // Event handlers
    private void SetView(string view)
    {
        currentView = view;
        if (view == "list")
        {
            ApplyFiltersToList();
        }
    }

    private void CreatePurchaseOrder()
    {
        createModal.Show();
    }

    private async Task HandlePOCreated(PurchaseOrderDto newPO)
    {
        await LoadData();
        await LoadKPIs();
        await JS.InvokeVoidAsync("showToast", "success", "Purchase Order Created",
            $"PO {newPO.PONumber} created successfully");
    }

    private bool CanApprove(PurchaseOrderDto po)
    {
        // Implement approval permission logic
        return true; // Simplified for example
    }

    // More methods for handling PO operations...

    public async ValueTask DisposeAsync()
    {
        if (hubConnection != null)
        {
            await hubConnection.SendAsync("LeaveGroup", "Procurement");
            await hubConnection.DisposeAsync();
        }
    }
}
```

---

## Phase 4: Integration & Testing (Days 9-10)

### Vendor Integration & Bill.com Sync
```csharp
public interface IBillDotComIntegrationService
{
    Task<bool> SyncVendorAsync(Guid vendorId);
    Task<string> SendPurchaseOrderAsync(Guid purchaseOrderId);
    Task<List<VendorInvoiceDto>> GetPendingInvoicesAsync();
    Task<PaymentDto> ProcessPaymentAsync(ProcessPaymentCommand command);
}

public class BillDotComIntegrationService : IBillDotComIntegrationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly RogueDbContext _context;

    public async Task<string> SendPurchaseOrderAsync(Guid purchaseOrderId)
    {
        var po = await _context.PurchaseOrders
            .Include(p => p.PurchaseOrderDetails)
            .Include(p => p.Vendor)
            .FirstOrDefaultAsync(p => p.PurchaseOrderId == purchaseOrderId);

        if (po == null)
            throw new NotFoundException($"Purchase Order {purchaseOrderId} not found");

        // Transform to Bill.com format
        var billComPO = new
        {
            vendorId = po.Vendor.BillDotComId,
            poNumber = po.PONumber,
            description = po.Description,
            dueDate = po.ExpectedDeliveryDate?.ToString("yyyy-MM-dd"),
            lineItems = po.PurchaseOrderDetails.Select(detail => new
            {
                description = detail.ItemDescription,
                quantity = detail.Quantity,
                unitPrice = detail.UnitPrice,
                amount = detail.ExtendedPrice
            }).ToArray()
        };

        var response = await _httpClient.PostAsJsonAsync("/api/v1/purchase-orders", billComPO);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<BillDotComResponse>();

        // Update PO with Bill.com ID
        po.BillDotComId = result.Id;
        po.SentToBillDotCom = true;
        po.SentToBillDotComDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return result.Id;
    }
}
```

---

## Success Criteria

### Technical Success
- ✅ **Approval Workflow**: Multi-level approvals process correctly based on amount thresholds
- ✅ **Real-time Updates**: Workflow board reflects status changes immediately
- ✅ **Integration**: Bill.com and QuickBooks sync without data loss
- ✅ **Performance**: Complex PO queries return results within 2 seconds
- ✅ **Budget Validation**: Prevents over-budget purchases automatically

### Business Success
- ✅ **Procurement Efficiency**: 40% reduction in approval cycle time
- ✅ **Vendor Management**: Improved vendor performance tracking
- ✅ **Budget Control**: Real-time budget validation prevents overruns
- ✅ **Audit Trail**: Complete approval history for compliance
- ✅ **Mobile Access**: Full functionality on tablets for field approvals

### User Experience Success
- ✅ **Workflow Visibility**: Visual status board improves process transparency
- ✅ **Approval Notifications**: Real-time notifications reduce delays
- ✅ **Search Performance**: Find POs instantly across all criteria
- ✅ **Bulk Operations**: Process multiple POs efficiently
- ✅ **Vendor Integration**: Seamless vendor portal communication

---

**POS Module Migration Status**: Ready for Implementation
**Estimated Timeline**: 10 days intensive development
**Business Impact**: HIGH - Procurement process modernization
**Integration Criticality**: Bill.com and QuickBooks sync preservation essential