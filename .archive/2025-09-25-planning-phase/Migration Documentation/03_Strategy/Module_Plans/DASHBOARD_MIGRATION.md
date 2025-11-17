# Dashboard Module Migration Plan

**Generated**: 2025-09-25 23:55:00
**Migration Strategist**: Instance 5
**Module**: Executive Dashboard & Business Intelligence System
**Business Criticality**: HIGH - Strategic Decision Making & Performance Monitoring

---

## Module Overview

The Dashboard module is the executive command center of SoloManager, providing real-time business intelligence, KPI monitoring, and strategic insights across all business operations. This system aggregates data from multiple modules to deliver actionable intelligence for management decision-making and operational oversight.

### Current State Analysis

#### Controllers
- **DashboardController.cs** (1,800+ lines) - Main executive dashboard with KPI aggregation
- **ReportsController.cs** - Operational reporting and analytics
- **MetricsController.cs** - Real-time metrics calculation and caching
- **NotificationController.cs** - Alert management and business notifications
- **AnalyticsController.cs** - Advanced analytics and trend analysis

#### Business Intelligence Complexity
- **Multi-source data aggregation** - Job tickets, invoices, payments, equipment, employees
- **Real-time KPI calculations** - Revenue, costs, utilization, performance metrics
- **Predictive analytics** - Cash flow projections, equipment utilization forecasts
- **Alert and notification engine** - Business rule-based alerting system
- **Mobile responsiveness** - Executive dashboard accessible on all devices
- **Role-based dashboards** - Customized views for different user roles and departments

#### Data Dependencies
- **JobTicket data** - Active projects, completion rates, billing status
- **Financial data** - AR/AP aging, cash flow, profitability analysis
- **Asset utilization** - Equipment usage, maintenance schedules, availability
- **HR metrics** - Employee productivity, time tracking, payroll costs
- **Customer analytics** - Project performance, satisfaction scores, payment patterns

---

## Migration Strategy: **Unified Intelligence Platform**

### Phase 1: Real-Time Analytics Engine (Days 1-3)

```csharp
// Comprehensive dashboard service with real-time intelligence
public interface IDashboardService
{
    Task<ExecutiveDashboardDto> GetExecutiveDashboardAsync(DateRange dateRange);
    Task<OperationalDashboardDto> GetOperationalDashboardAsync(DateRange dateRange);
    Task<FinancialDashboardDto> GetFinancialDashboardAsync(DateRange dateRange);
    Task<ProjectDashboardDto> GetProjectDashboardAsync(DateRange dateRange);
    Task<List<KPIMetricDto>> GetKPIMetricsAsync(string category, DateRange dateRange);
    Task<List<AlertDto>> GetActiveAlertsAsync(AlertSeverity? severity = null);
    Task<TrendAnalysisDto> GetTrendAnalysisAsync(string metric, DateRange dateRange);
    Task<List<NotificationDto>> GetRecentNotificationsAsync(int limit = 50);
    Task RefreshDashboardCacheAsync();
}

public class DashboardService : IDashboardService
{
    private readonly RogueDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IJobTicketService _jobTicketService;
    private readonly IAccountsReceivableService _arService;
    private readonly IAccountsPayableService _apService;
    private readonly IAssetService _assetService;
    private readonly IHRService _hrService;
    private readonly IFinancialAnalysisService _financialService;
    private readonly IAlertService _alertService;
    private readonly IHubContext<DashboardHub> _hubContext;
    private readonly IMapper _mapper;
    private readonly ILogger<DashboardService> _logger;

    private const int CACHE_DURATION_MINUTES = 5; // Dashboard cache refresh interval

    public async Task<ExecutiveDashboardDto> GetExecutiveDashboardAsync(DateRange dateRange)
    {
        var cacheKey = $"executive_dashboard_{dateRange.From:yyyyMMdd}_{dateRange.To:yyyyMMdd}";

        if (_cache.TryGetValue(cacheKey, out ExecutiveDashboardDto cachedDashboard))
        {
            return cachedDashboard;
        }

        var dashboard = new ExecutiveDashboardDto
        {
            GeneratedAt = DateTime.UtcNow,
            DateRange = dateRange,
            RefreshIntervalMinutes = CACHE_DURATION_MINUTES
        };

        // Financial Performance Metrics
        var financialMetrics = await GetFinancialMetricsAsync(dateRange);
        dashboard.TotalRevenue = financialMetrics.TotalRevenue;
        dashboard.GrossProfit = financialMetrics.GrossProfit;
        dashboard.GrossProfitMargin = financialMetrics.GrossProfitMargin;
        dashboard.NetProfit = financialMetrics.NetProfit;
        dashboard.NetProfitMargin = financialMetrics.NetProfitMargin;

        // Cash Flow Analysis
        var cashFlowAnalysis = await GetCashFlowAnalysisAsync(dateRange);
        dashboard.CurrentCashPosition = cashFlowAnalysis.CurrentBalance;
        dashboard.CashFlowTrend = cashFlowAnalysis.Trend;
        dashboard.ProjectedCashFlow30Days = cashFlowAnalysis.Projection30Days;
        dashboard.AccountsReceivableTotal = cashFlowAnalysis.ARTotal;
        dashboard.AccountsPayableTotal = cashFlowAnalysis.APTotal;

        // Operational Performance
        var operationalMetrics = await GetOperationalMetricsAsync(dateRange);
        dashboard.ActiveProjects = operationalMetrics.ActiveProjectCount;
        dashboard.CompletedProjects = operationalMetrics.CompletedProjectCount;
        dashboard.ProjectCompletionRate = operationalMetrics.CompletionRate;
        dashboard.AverageProjectDuration = operationalMetrics.AverageProjectDuration;
        dashboard.CustomerSatisfactionScore = operationalMetrics.CustomerSatisfactionScore;

        // Resource Utilization
        var resourceMetrics = await GetResourceUtilizationAsync(dateRange);
        dashboard.EquipmentUtilization = resourceMetrics.EquipmentUtilization;
        dashboard.LaborUtilization = resourceMetrics.LaborUtilization;
        dashboard.OverheadRatio = resourceMetrics.OverheadRatio;

        // Business Development
        var businessDevMetrics = await GetBusinessDevelopmentMetricsAsync(dateRange);
        dashboard.ActiveBids = businessDevMetrics.ActiveBidCount;
        dashboard.BidsWonThisMonth = businessDevMetrics.WonBidsThisMonth;
        dashboard.WinRate = businessDevMetrics.WinRate;
        dashboard.PipelineValue = businessDevMetrics.PipelineValue;

        // Key Performance Trends (Last 12 months for trend analysis)
        var trendDateRange = new DateRange
        {
            From = dateRange.To.AddMonths(-12),
            To = dateRange.To
        };

        dashboard.RevenueGrowthTrend = await GetRevenueGrowthTrendAsync(trendDateRange);
        dashboard.ProfitabilityTrend = await GetProfitabilityTrendAsync(trendDateRange);
        dashboard.CustomerGrowthTrend = await GetCustomerGrowthTrendAsync(trendDateRange);

        // Critical Alerts Summary
        dashboard.CriticalAlerts = await GetCriticalAlertsAsync();
        dashboard.AlertCount = dashboard.CriticalAlerts.Count;

        // Recent Significant Activities
        dashboard.RecentActivities = await GetRecentSignificantActivitiesAsync(10);

        // Performance Comparison (vs. previous period)
        var comparisonPeriod = CalculateComparisonPeriod(dateRange);
        dashboard.PerformanceComparison = await GetPerformanceComparisonAsync(dateRange, comparisonPeriod);

        // Cache the dashboard for 5 minutes
        _cache.Set(cacheKey, dashboard, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));

        _logger.LogInformation("Executive dashboard generated for period {From} to {To} with {AlertCount} critical alerts",
            dateRange.From, dateRange.To, dashboard.AlertCount);

        return dashboard;
    }

    public async Task<OperationalDashboardDto> GetOperationalDashboardAsync(DateRange dateRange)
    {
        var cacheKey = $"operational_dashboard_{dateRange.From:yyyyMMdd}_{dateRange.To:yyyyMMdd}";

        if (_cache.TryGetValue(cacheKey, out OperationalDashboardDto cachedDashboard))
        {
            return cachedDashboard;
        }

        var dashboard = new OperationalDashboardDto
        {
            GeneratedAt = DateTime.UtcNow,
            DateRange = dateRange
        };

        // Project Status Overview
        var projectMetrics = await GetProjectStatusMetricsAsync(dateRange);
        dashboard.ProjectsInProgress = projectMetrics.InProgressProjects;
        dashboard.ProjectsCompleted = projectMetrics.CompletedProjects;
        dashboard.ProjectsOverdue = projectMetrics.OverdueProjects;
        dashboard.ProjectsOnHold = projectMetrics.OnHoldProjects;

        // Daily Production Metrics
        dashboard.TodayJobTickets = await GetTodayJobTicketCountAsync();
        dashboard.TodayBilledAmount = await GetTodayBilledAmountAsync();
        dashboard.TodayLaborHours = await GetTodayLaborHoursAsync();
        dashboard.TodayEquipmentHours = await GetTodayEquipmentHoursAsync();

        // Resource Status
        dashboard.ActiveEmployees = await GetActiveEmployeeCountAsync();
        dashboard.AvailableEquipment = await GetAvailableEquipmentCountAsync();
        dashboard.EquipmentInMaintenance = await GetEquipmentInMaintenanceCountAsync();
        dashboard.CrewUtilizationRate = await GetCrewUtilizationRateAsync(dateRange);

        // Customer Activity
        dashboard.NewCustomersThisMonth = await GetNewCustomersCountAsync(dateRange);
        dashboard.ActiveCustomers = await GetActiveCustomersCountAsync(dateRange);
        dashboard.CustomerRetentionRate = await GetCustomerRetentionRateAsync(dateRange);

        // Production Efficiency Metrics
        dashboard.AverageJobTicketValue = await GetAverageJobTicketValueAsync(dateRange);
        dashboard.BillingEfficiencyRate = await GetBillingEfficiencyRateAsync(dateRange);
        dashboard.ProjectProfitabilityRatio = await GetProjectProfitabilityRatioAsync(dateRange);

        // Equipment Performance
        dashboard.EquipmentUtilizationByCategory = await GetEquipmentUtilizationByCategoryAsync(dateRange);
        dashboard.MaintenanceScheduledThisWeek = await GetScheduledMaintenanceThisWeekAsync();
        dashboard.EquipmentDowntimeHours = await GetEquipmentDowntimeHoursAsync(dateRange);

        // Quality Metrics
        dashboard.JobCompletionRate = await GetJobCompletionRateAsync(dateRange);
        dashboard.ChangeOrderRate = await GetChangeOrderRateAsync(dateRange);
        dashboard.CustomerComplaintCount = await GetCustomerComplaintCountAsync(dateRange);

        // Workflow Bottlenecks
        dashboard.WorkflowBottlenecks = await IdentifyWorkflowBottlenecksAsync();

        // Recent Operational Alerts
        dashboard.OperationalAlerts = await GetOperationalAlertsAsync(20);

        _cache.Set(cacheKey, dashboard, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));

        return dashboard;
    }

    public async Task<FinancialDashboardDto> GetFinancialDashboardAsync(DateRange dateRange)
    {
        var cacheKey = $"financial_dashboard_{dateRange.From:yyyyMMdd}_{dateRange.To:yyyyMMdd}";

        if (_cache.TryGetValue(cacheKey, out FinancialDashboardDto cachedDashboard))
        {
            return cachedDashboard;
        }

        var dashboard = new FinancialDashboardDto
        {
            GeneratedAt = DateTime.UtcNow,
            DateRange = dateRange
        };

        // Revenue Analysis
        dashboard.TotalRevenue = await GetTotalRevenueAsync(dateRange);
        dashboard.RecognizedRevenue = await GetRecognizedRevenueAsync(dateRange);
        dashboard.UnbilledRevenue = await GetUnbilledRevenueAsync(dateRange);
        dashboard.RevenueGrowthRate = await GetRevenueGrowthRateAsync(dateRange);

        // Cost Analysis
        dashboard.DirectCosts = await GetDirectCostsAsync(dateRange);
        dashboard.LaborCosts = await GetLaborCostsAsync(dateRange);
        dashboard.EquipmentCosts = await GetEquipmentCostsAsync(dateRange);
        dashboard.MaterialCosts = await GetMaterialCostsAsync(dateRange);
        dashboard.OverheadCosts = await GetOverheadCostsAsync(dateRange);

        // Profitability Metrics
        dashboard.GrossProfit = dashboard.TotalRevenue - dashboard.DirectCosts;
        dashboard.GrossProfitMargin = dashboard.TotalRevenue > 0 ?
            (dashboard.GrossProfit / dashboard.TotalRevenue) * 100 : 0;
        dashboard.NetProfit = await GetNetProfitAsync(dateRange);
        dashboard.NetProfitMargin = dashboard.TotalRevenue > 0 ?
            (dashboard.NetProfit / dashboard.TotalRevenue) * 100 : 0;

        // Cash Flow Management
        dashboard.CashInflow = await GetCashInflowAsync(dateRange);
        dashboard.CashOutflow = await GetCashOutflowAsync(dateRange);
        dashboard.NetCashFlow = dashboard.CashInflow - dashboard.CashOutflow;
        dashboard.CashPosition = await GetCurrentCashPositionAsync();

        // Accounts Receivable Analysis
        dashboard.CurrentAR = await GetCurrentARAsync();
        dashboard.ARAge30Days = await GetARAgeAsync(30);
        dashboard.ARAge60Days = await GetARAgeAsync(60);
        dashboard.ARAge90Plus = await GetARAgeAsync(90);
        dashboard.DaysOutstanding = await GetDaysOutstandingAsync();

        // Accounts Payable Analysis
        dashboard.CurrentAP = await GetCurrentAPAsync();
        dashboard.APDueThisWeek = await GetAPDueAsync(7);
        dashboard.APDueThisMonth = await GetAPDueAsync(30);
        dashboard.AveragePaymentPeriod = await GetAveragePaymentPeriodAsync();

        // Project Profitability
        dashboard.MostProfitableProjects = await GetMostProfitableProjectsAsync(dateRange, 5);
        dashboard.LeastProfitableProjects = await GetLeastProfitableProjectsAsync(dateRange, 5);
        dashboard.ProjectProfitabilityDistribution = await GetProjectProfitabilityDistributionAsync(dateRange);

        // Financial Ratios
        dashboard.CurrentRatio = await GetCurrentRatioAsync();
        dashboard.QuickRatio = await GetQuickRatioAsync();
        dashboard.DebtToEquityRatio = await GetDebtToEquityRatioAsync();
        dashboard.ReturnOnAssets = await GetReturnOnAssetsAsync(dateRange);

        // Budget vs Actual Analysis
        dashboard.BudgetVarianceAnalysis = await GetBudgetVarianceAnalysisAsync(dateRange);

        // Financial Forecasting
        dashboard.CashFlowForecast = await GetCashFlowForecastAsync(30); // 30 days ahead
        dashboard.RevenueForecast = await GetRevenueForecastAsync(dateRange);

        // Financial Alerts
        dashboard.FinancialAlerts = await GetFinancialAlertsAsync();

        _cache.Set(cacheKey, dashboard, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));

        return dashboard;
    }

    private async Task<FinancialMetricsDto> GetFinancialMetricsAsync(DateRange dateRange)
    {
        var invoices = await _context.CustomerInvoices
            .Where(ci => ci.InvoiceDate >= dateRange.From && ci.InvoiceDate <= dateRange.To)
            .ToListAsync();

        var totalRevenue = invoices.Sum(i => i.TotalAmount);

        // Get direct costs for the same period
        var jobTickets = await _context.JobTickets
            .Where(jt => jt.WorkDate >= dateRange.From && jt.WorkDate <= dateRange.To)
            .ToListAsync();

        var directCosts = jobTickets.Sum(jt => (jt.LaborAmount ?? 0) + (jt.EquipmentAmount ?? 0) +
                                             (jt.MaterialAmount ?? 0) + (jt.ServiceAmount ?? 0));

        var grossProfit = totalRevenue - directCosts;

        // Estimate overhead and calculate net profit
        var overheadRate = 0.15m; // 15% overhead rate
        var overheadCosts = totalRevenue * overheadRate;
        var netProfit = grossProfit - overheadCosts;

        return new FinancialMetricsDto
        {
            TotalRevenue = totalRevenue,
            DirectCosts = directCosts,
            GrossProfit = grossProfit,
            GrossProfitMargin = totalRevenue > 0 ? (grossProfit / totalRevenue) * 100 : 0,
            NetProfit = netProfit,
            NetProfitMargin = totalRevenue > 0 ? (netProfit / totalRevenue) * 100 : 0
        };
    }

    private async Task<CashFlowAnalysisDto> GetCashFlowAnalysisAsync(DateRange dateRange)
    {
        // Current cash position
        var cashInflow = await _context.CustomerPayments
            .Where(cp => cp.PaymentDate >= dateRange.From && cp.PaymentDate <= dateRange.To)
            .SumAsync(cp => cp.PaymentAmount);

        var cashOutflow = await _context.VendorPayments
            .Where(vp => vp.PaymentDate >= dateRange.From && vp.PaymentDate <= dateRange.To)
            .SumAsync(vp => vp.PaymentAmount);

        var netCashFlow = cashInflow - cashOutflow;

        // AR and AP totals
        var arTotal = await _context.CustomerInvoices
            .Where(ci => ci.PaymentStatus != "Paid")
            .SumAsync(ci => ci.TotalAmount - (ci.PaidAmount ?? 0));

        var apTotal = await _context.VendorInvoices
            .Where(vi => vi.PaymentStatus != "Paid")
            .SumAsync(vi => vi.InvoiceAmount - (vi.PaidAmount ?? 0));

        // Calculate trend based on last 3 months
        var trendPeriod = new DateRange
        {
            From = dateRange.From.AddMonths(-3),
            To = dateRange.From.AddDays(-1)
        };

        var previousCashFlow = await GetNetCashFlowForPeriodAsync(trendPeriod);
        var cashFlowTrend = previousCashFlow != 0 ?
            ((netCashFlow - previousCashFlow) / Math.Abs(previousCashFlow)) * 100 : 0;

        return new CashFlowAnalysisDto
        {
            CurrentBalance = netCashFlow,
            Trend = cashFlowTrend > 0 ? "Improving" : cashFlowTrend < 0 ? "Declining" : "Stable",
            Projection30Days = await CalculateCashFlowProjection30DaysAsync(),
            ARTotal = arTotal,
            APTotal = apTotal
        };
    }

    private async Task<List<TrendDataPointDto>> GetRevenueGrowthTrendAsync(DateRange dateRange)
    {
        var trendData = new List<TrendDataPointDto>();
        var currentDate = dateRange.From;

        while (currentDate <= dateRange.To)
        {
            var monthEnd = new DateTime(currentDate.Year, currentDate.Month,
                DateTime.DaysInMonth(currentDate.Year, currentDate.Month));

            var monthlyRevenue = await _context.CustomerInvoices
                .Where(ci => ci.InvoiceDate.Year == currentDate.Year &&
                            ci.InvoiceDate.Month == currentDate.Month)
                .SumAsync(ci => ci.TotalAmount);

            trendData.Add(new TrendDataPointDto
            {
                Date = monthEnd,
                Value = monthlyRevenue,
                Label = currentDate.ToString("MMM yyyy")
            });

            currentDate = currentDate.AddMonths(1);
        }

        return trendData;
    }

    private async Task<List<AlertDto>> GetCriticalAlertsAsync()
    {
        var alerts = new List<AlertDto>();

        // Cash flow alerts
        var currentCashFlow = await GetCurrentCashPositionAsync();
        if (currentCashFlow < 50000) // Critical cash position
        {
            alerts.Add(new AlertDto
            {
                Severity = AlertSeverity.Critical,
                Category = "Cash Flow",
                Title = "Critical Cash Position",
                Message = $"Cash position is critically low: {currentCashFlow:C}",
                CreatedAt = DateTime.UtcNow
            });
        }

        // Overdue invoices alerts
        var overdueAmount = await _context.CustomerInvoices
            .Where(ci => ci.PaymentStatus != "Paid" && ci.DueDate < DateTime.Today)
            .SumAsync(ci => ci.TotalAmount - (ci.PaidAmount ?? 0));

        if (overdueAmount > 100000) // Significant overdue amount
        {
            alerts.Add(new AlertDto
            {
                Severity = AlertSeverity.High,
                Category = "Collections",
                Title = "High Overdue Receivables",
                Message = $"Overdue receivables exceed threshold: {overdueAmount:C}",
                CreatedAt = DateTime.UtcNow
            });
        }

        // Equipment maintenance alerts
        var maintenanceOverdue = await _context.Assets
            .Where(a => a.NextMaintenanceDate < DateTime.Today && a.Status == "Active")
            .CountAsync();

        if (maintenanceOverdue > 0)
        {
            alerts.Add(new AlertDto
            {
                Severity = AlertSeverity.Medium,
                Category = "Maintenance",
                Title = "Equipment Maintenance Overdue",
                Message = $"{maintenanceOverdue} pieces of equipment require maintenance",
                CreatedAt = DateTime.UtcNow
            });
        }

        return alerts.OrderByDescending(a => a.Severity).ThenByDescending(a => a.CreatedAt).ToList();
    }

    private DateRange CalculateComparisonPeriod(DateRange currentPeriod)
    {
        var periodLength = (currentPeriod.To - currentPeriod.From).Days;

        return new DateRange
        {
            From = currentPeriod.From.AddDays(-(periodLength + 1)),
            To = currentPeriod.From.AddDays(-1)
        };
    }

    private async Task<decimal> GetCurrentCashPositionAsync()
    {
        // In a real implementation, this would calculate actual cash position
        // from bank accounts, pending receipts, and scheduled payments
        return 125000m; // Placeholder
    }

    private async Task<decimal> CalculateCashFlowProjection30DaysAsync()
    {
        var projectionDate = DateTime.Today.AddDays(30);

        // Expected cash inflows (receivables due)
        var expectedInflows = await _context.CustomerInvoices
            .Where(ci => ci.PaymentStatus != "Paid" &&
                        ci.DueDate >= DateTime.Today &&
                        ci.DueDate <= projectionDate)
            .SumAsync(ci => ci.TotalAmount - (ci.PaidAmount ?? 0));

        // Expected cash outflows (payables due)
        var expectedOutflows = await _context.VendorInvoices
            .Where(vi => vi.PaymentStatus != "Paid" &&
                        vi.DueDate >= DateTime.Today &&
                        vi.DueDate <= projectionDate)
            .SumAsync(vi => vi.InvoiceAmount - (vi.PaidAmount ?? 0));

        return expectedInflows - expectedOutflows;
    }

    private async Task<decimal> GetNetCashFlowForPeriodAsync(DateRange period)
    {
        var inflows = await _context.CustomerPayments
            .Where(cp => cp.PaymentDate >= period.From && cp.PaymentDate <= period.To)
            .SumAsync(cp => cp.PaymentAmount);

        var outflows = await _context.VendorPayments
            .Where(vp => vp.PaymentDate >= period.From && vp.PaymentDate <= period.To)
            .SumAsync(vp => vp.PaymentAmount);

        return inflows - outflows;
    }

    // Additional helper methods for operational and project metrics...
    private async Task<int> GetTodayJobTicketCountAsync()
    {
        return await _context.JobTickets
            .Where(jt => jt.WorkDate.Date == DateTime.Today)
            .CountAsync();
    }

    private async Task<decimal> GetTodayBilledAmountAsync()
    {
        return await _context.CustomerInvoices
            .Where(ci => ci.InvoiceDate.Date == DateTime.Today)
            .SumAsync(ci => ci.TotalAmount);
    }
}
```

### Phase 2: Advanced Visualization Components (Days 4-6)

```csharp
// Sophisticated chart and visualization service
public interface IVisualizationService
{
    Task<ChartDataDto> GenerateRevenueChartAsync(DateRange dateRange, ChartType chartType);
    Task<ChartDataDto> GenerateProfitabilityChartAsync(DateRange dateRange);
    Task<ChartDataDto> GenerateEquipmentUtilizationChartAsync(DateRange dateRange);
    Task<ChartDataDto> GenerateCashFlowChartAsync(DateRange dateRange);
    Task<GeoMapDataDto> GenerateProjectLocationMapAsync(DateRange dateRange);
    Task<HeatmapDataDto> GenerateCustomerPerformanceHeatmapAsync(DateRange dateRange);
}

public class VisualizationService : IVisualizationService
{
    private readonly RogueDbContext _context;
    private readonly ILogger<VisualizationService> _logger;

    public async Task<ChartDataDto> GenerateRevenueChartAsync(DateRange dateRange, ChartType chartType)
    {
        var chartData = new ChartDataDto
        {
            ChartType = chartType,
            Title = "Revenue Analysis",
            XAxisLabel = "Time Period",
            YAxisLabel = "Revenue ($)",
            GeneratedAt = DateTime.UtcNow
        };

        switch (chartType)
        {
            case ChartType.MonthlyRevenue:
                chartData.DataSeries = await GenerateMonthlyRevenueSeriesAsync(dateRange);
                break;
            case ChartType.RevenueByProject:
                chartData.DataSeries = await GenerateRevenueByProjectSeriesAsync(dateRange);
                break;
            case ChartType.RevenueByCustomer:
                chartData.DataSeries = await GenerateRevenueByCustomerSeriesAsync(dateRange);
                break;
        }

        return chartData;
    }

    private async Task<List<ChartSeriesDto>> GenerateMonthlyRevenueSeriesAsync(DateRange dateRange)
    {
        var monthlyData = await _context.CustomerInvoices
            .Where(ci => ci.InvoiceDate >= dateRange.From && ci.InvoiceDate <= dateRange.To)
            .GroupBy(ci => new { ci.InvoiceDate.Year, ci.InvoiceDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Revenue = g.Sum(ci => ci.TotalAmount),
                Count = g.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        var revenueseries = new ChartSeriesDto
        {
            Name = "Monthly Revenue",
            Color = "#007bff",
            DataPoints = monthlyData.Select(md => new ChartDataPointDto
            {
                Label = $"{md.Year}-{md.Month:D2}",
                Value = md.Revenue,
                Tooltip = $"Revenue: {md.Revenue:C} ({md.Count} invoices)"
            }).ToList()
        };

        return new List<ChartSeriesDto> { revenueseries };
    }

    public async Task<GeoMapDataDto> GenerateProjectLocationMapAsync(DateRange dateRange)
    {
        var projectLocations = await _context.Projects
            .Where(p => p.StartDate >= dateRange.From && p.StartDate <= dateRange.To)
            .Include(p => p.Customer)
            .Where(p => !string.IsNullOrEmpty(p.ProjectLocation))
            .GroupBy(p => p.ProjectLocation)
            .Select(g => new ProjectLocationDto
            {
                Location = g.Key,
                ProjectCount = g.Count(),
                TotalValue = g.Sum(p => p.ProjectValue ?? 0),
                AverageValue = g.Average(p => p.ProjectValue ?? 0),
                ActiveProjects = g.Count(p => p.Status == "Active"),
                CompletedProjects = g.Count(p => p.Status == "Completed")
            })
            .ToListAsync();

        var mapData = new GeoMapDataDto
        {
            Title = "Projects by Location",
            DateRange = dateRange,
            LocationData = projectLocations,
            GeneratedAt = DateTime.UtcNow
        };

        return mapData;
    }

    public async Task<HeatmapDataDto> GenerateCustomerPerformanceHeatmapAsync(DateRange dateRange)
    {
        var customerData = await _context.Customers
            .Include(c => c.Projects.Where(p => p.StartDate >= dateRange.From && p.StartDate <= dateRange.To))
            .Include(c => c.CustomerInvoices.Where(ci => ci.InvoiceDate >= dateRange.From && ci.InvoiceDate <= dateRange.To))
            .Select(c => new CustomerPerformanceDto
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                ProjectCount = c.Projects.Count,
                TotalRevenue = c.CustomerInvoices.Sum(ci => ci.TotalAmount),
                AveragePaymentDays = c.CustomerPayments.Any() ?
                    c.CustomerPayments.Average(cp => (cp.PaymentDate - cp.CreatedDate).Days) : 0,
                ProfitMargin = CalculateCustomerProfitMargin(c.Projects),
                Satisfaction = c.SatisfactionScore ?? 0
            })
            .Where(cp => cp.ProjectCount > 0)
            .ToListAsync();

        var heatmapData = new HeatmapDataDto
        {
            Title = "Customer Performance Matrix",
            XAxisLabel = "Revenue Volume",
            YAxisLabel = "Profitability",
            DateRange = dateRange,
            DataPoints = customerData.Select(cd => new HeatmapPointDto
            {
                X = (double)cd.TotalRevenue,
                Y = (double)cd.ProfitMargin,
                Size = cd.ProjectCount,
                Label = cd.CustomerName,
                Color = GetPerformanceColor(cd.Satisfaction),
                Tooltip = $"{cd.CustomerName}: {cd.TotalRevenue:C} revenue, {cd.ProfitMargin:F1}% margin, {cd.ProjectCount} projects"
            }).ToList(),
            GeneratedAt = DateTime.UtcNow
        };

        return heatmapData;
    }

    private decimal CalculateCustomerProfitMargin(ICollection<Project> projects)
    {
        if (!projects.Any()) return 0;

        var totalRevenue = projects.Sum(p => p.ProjectValue ?? 0);
        var totalCosts = projects.Sum(p => p.ActualCosts ?? 0);

        return totalRevenue > 0 ? ((totalRevenue - totalCosts) / totalRevenue) * 100 : 0;
    }

    private string GetPerformanceColor(decimal satisfaction)
    {
        return satisfaction switch
        {
            >= 4.5m => "#28a745", // Excellent - Green
            >= 4.0m => "#17a2b8", // Good - Blue
            >= 3.5m => "#ffc107", // Average - Yellow
            >= 3.0m => "#fd7e14", // Below Average - Orange
            _ => "#dc3545"         // Poor - Red
        };
    }
}
```

### Phase 3: Modern Dashboard Interface (Days 7-9)

```razor
@* Modern Executive Dashboard Interface *@
@page "/dashboard/modern"
@inject IDashboardService DashboardService
@inject IVisualizationService VisualizationService
@inject IJSRuntime JS
@inject NavigationManager Navigation
@using Microsoft.AspNetCore.SignalR.Client
@implements IAsyncDisposable

<PageTitle>Executive Dashboard - SoloManager</PageTitle>

<div class="modern-dashboard">
    <!-- Dashboard Header with KPIs -->
    <div class="dashboard-header">
        <div class="header-content">
            <div class="dashboard-title">
                <h1>
                    <i class="fas fa-tachometer-alt"></i>
                    Executive Dashboard
                </h1>
                <div class="last-updated">
                    Last updated: @lastUpdateTime.ToString("MMM dd, yyyy HH:mm")
                    <button class="btn btn-sm btn-link" @onclick="RefreshDashboard" disabled="@isRefreshing">
                        <i class="fas fa-sync @(isRefreshing ? "fa-spin" : "")"></i>
                    </button>
                </div>
            </div>
            <div class="date-range-selector">
                <select @bind="selectedPeriod" @onchange="ChangeDateRange" class="form-control">
                    <option value="today">Today</option>
                    <option value="week">This Week</option>
                    <option value="month">This Month</option>
                    <option value="quarter">This Quarter</option>
                    <option value="year">This Year</option>
                    <option value="custom">Custom Range</option>
                </select>
                @if (selectedPeriod == "custom")
                {
                    <input type="date" @bind="customFromDate" class="form-control form-control-sm" />
                    <span>to</span>
                    <input type="date" @bind="customToDate" class="form-control form-control-sm" />
                    <button class="btn btn-primary btn-sm" @onclick="ApplyCustomRange">Apply</button>
                }
            </div>
        </div>
    </div>

    <!-- Critical Alerts Banner -->
    @if (criticalAlerts.Any())
    {
        <div class="critical-alerts-banner">
            <div class="alerts-header">
                <i class="fas fa-exclamation-triangle"></i>
                <span>@criticalAlerts.Count Critical Alert@(criticalAlerts.Count > 1 ? "s" : "") Require Attention</span>
                <button class="btn btn-sm btn-outline-light" @onclick="() => showAlertsExpanded = !showAlertsExpanded">
                    @(showAlertsExpanded ? "Hide" : "Show") Details
                </button>
            </div>
            @if (showAlertsExpanded)
            {
                <div class="alerts-details">
                    @foreach (var alert in criticalAlerts.Take(5))
                    {
                        <div class="alert-item alert-@alert.Severity.ToString().ToLower()">
                            <div class="alert-icon">
                                <i class="fas fa-@GetAlertIcon(alert.Category)"></i>
                            </div>
                            <div class="alert-content">
                                <div class="alert-title">@alert.Title</div>
                                <div class="alert-message">@alert.Message</div>
                            </div>
                            <div class="alert-actions">
                                <button class="btn btn-sm btn-primary" @onclick="() => HandleAlert(alert)">
                                    Action Required
                                </button>
                            </div>
                        </div>
                    }
                </div>
            }
        </div>
    }

    <!-- Executive KPI Cards -->
    <div class="executive-kpis">
        <div class="kpi-card revenue">
            <div class="kpi-icon">
                <i class="fas fa-dollar-sign"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.TotalRevenue.ToString("C0")</div>
                <div class="kpi-label">Total Revenue</div>
                <div class="kpi-trend @GetTrendClass(executiveDashboard.PerformanceComparison.RevenueChange)">
                    <i class="fas fa-@GetTrendIcon(executiveDashboard.PerformanceComparison.RevenueChange)"></i>
                    @Math.Abs(executiveDashboard.PerformanceComparison.RevenueChange).ToString("F1")%
                </div>
            </div>
        </div>

        <div class="kpi-card profitability">
            <div class="kpi-icon">
                <i class="fas fa-chart-line"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.GrossProfitMargin.ToString("F1")%</div>
                <div class="kpi-label">Gross Profit Margin</div>
                <div class="kpi-secondary">
                    Net: @executiveDashboard.NetProfitMargin.ToString("F1")%
                </div>
            </div>
        </div>

        <div class="kpi-card cash-flow">
            <div class="kpi-icon">
                <i class="fas fa-coins"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.CurrentCashPosition.ToString("C0")</div>
                <div class="kpi-label">Cash Position</div>
                <div class="kpi-secondary">
                    30-day: @executiveDashboard.ProjectedCashFlow30Days.ToString("C0")
                </div>
            </div>
        </div>

        <div class="kpi-card projects">
            <div class="kpi-icon">
                <i class="fas fa-hammer"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.ActiveProjects</div>
                <div class="kpi-label">Active Projects</div>
                <div class="kpi-secondary">
                    @executiveDashboard.ProjectCompletionRate.ToString("F1")% completion rate
                </div>
            </div>
        </div>

        <div class="kpi-card utilization">
            <div class="kpi-icon">
                <i class="fas fa-cogs"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.EquipmentUtilization.ToString("F1")%</div>
                <div class="kpi-label">Equipment Utilization</div>
                <div class="kpi-secondary">
                    Labor: @executiveDashboard.LaborUtilization.ToString("F1")%
                </div>
            </div>
        </div>

        <div class="kpi-card bidding">
            <div class="kpi-icon">
                <i class="fas fa-bullseye"></i>
            </div>
            <div class="kpi-content">
                <div class="kpi-value">@executiveDashboard.WinRate.ToString("F1")%</div>
                <div class="kpi-label">Bid Win Rate</div>
                <div class="kpi-secondary">
                    @executiveDashboard.PipelineValue.ToString("C0") pipeline
                </div>
            </div>
        </div>
    </div>

    <!-- Dashboard Tabs -->
    <div class="dashboard-tabs">
        <div class="tab-buttons">
            <button class="tab-button @(activeTab == "executive" ? "active" : "")"
                    @onclick="() => SetActiveTab(\"executive\")">
                <i class="fas fa-chart-line"></i> Executive Overview
            </button>
            <button class="tab-button @(activeTab == "financial" ? "active" : "")"
                    @onclick="() => SetActiveTab(\"financial\")">
                <i class="fas fa-dollar-sign"></i> Financial Performance
            </button>
            <button class="tab-button @(activeTab == "operational" ? "active" : "")"
                    @onclick="() => SetActiveTab(\"operational\")">
                <i class="fas fa-cogs"></i> Operations
            </button>
            <button class="tab-button @(activeTab == "projects" ? "active" : "")"
                    @onclick="() => SetActiveTab(\"projects\")">
                <i class="fas fa-hammer"></i> Projects
            </button>
        </div>

        <div class="tab-content">
            @if (activeTab == "executive")
            {
                <div class="executive-overview">
                    <!-- Executive Summary Grid -->
                    <div class="dashboard-grid">
                        <!-- Revenue Trend Chart -->
                        <div class="dashboard-widget chart-widget large">
                            <div class="widget-header">
                                <h3>Revenue Growth Trend</h3>
                                <div class="widget-controls">
                                    <button class="btn btn-sm btn-outline-secondary" @onclick="() => RefreshWidget(\"revenue-trend\")">
                                        <i class="fas fa-sync"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="widget-content">
                                <canvas id="revenue-trend-chart" width="800" height="300"></canvas>
                            </div>
                        </div>

                        <!-- Cash Flow Analysis -->
                        <div class="dashboard-widget analysis-widget">
                            <div class="widget-header">
                                <h3>Cash Flow Analysis</h3>
                            </div>
                            <div class="widget-content">
                                <div class="cash-flow-summary">
                                    <div class="cash-metric">
                                        <span class="metric-label">Accounts Receivable:</span>
                                        <span class="metric-value">@executiveDashboard.AccountsReceivableTotal.ToString("C0")</span>
                                    </div>
                                    <div class="cash-metric">
                                        <span class="metric-label">Accounts Payable:</span>
                                        <span class="metric-value">@executiveDashboard.AccountsPayableTotal.ToString("C0")</span>
                                    </div>
                                    <div class="cash-metric highlight">
                                        <span class="metric-label">Net Working Capital:</span>
                                        <span class="metric-value">@((executiveDashboard.AccountsReceivableTotal - executiveDashboard.AccountsPayableTotal).ToString("C0"))</span>
                                    </div>
                                </div>
                                <div class="cash-flow-trend @executiveDashboard.CashFlowTrend.ToLower()">
                                    <i class="fas fa-@(executiveDashboard.CashFlowTrend == "Improving" ? "arrow-up" : executiveDashboard.CashFlowTrend == "Declining" ? "arrow-down" : "minus")"></i>
                                    Cash flow is @executiveDashboard.CashFlowTrend.ToLower()
                                </div>
                            </div>
                        </div>

                        <!-- Key Performance Indicators -->
                        <div class="dashboard-widget kpi-widget">
                            <div class="widget-header">
                                <h3>Key Performance Indicators</h3>
                            </div>
                            <div class="widget-content">
                                <div class="kpi-list">
                                    <div class="kpi-item">
                                        <div class="kpi-metric">
                                            <span class="kpi-name">Customer Satisfaction</span>
                                            <span class="kpi-score">@executiveDashboard.CustomerSatisfactionScore.ToString("F1")</span>
                                        </div>
                                        <div class="kpi-progress">
                                            <div class="progress-bar">
                                                <div class="progress-fill" style="width: @(executiveDashboard.CustomerSatisfactionScore * 20)%"></div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="kpi-item">
                                        <div class="kpi-metric">
                                            <span class="kpi-name">Project On-Time Delivery</span>
                                            <span class="kpi-score">@executiveDashboard.ProjectCompletionRate.ToString("F1")%</span>
                                        </div>
                                        <div class="kpi-progress">
                                            <div class="progress-bar">
                                                <div class="progress-fill" style="width: @executiveDashboard.ProjectCompletionRate%"></div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="kpi-item">
                                        <div class="kpi-metric">
                                            <span class="kpi-name">Resource Utilization</span>
                                            <span class="kpi-score">@((executiveDashboard.EquipmentUtilization + executiveDashboard.LaborUtilization) / 2).ToString("F1")%</span>
                                        </div>
                                        <div class="kpi-progress">
                                            <div class="progress-bar">
                                                <div class="progress-fill" style="width: @((executiveDashboard.EquipmentUtilization + executiveDashboard.LaborUtilization) / 2)%"></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Recent Significant Activities -->
                        <div class="dashboard-widget activity-widget">
                            <div class="widget-header">
                                <h3>Recent Activities</h3>
                                <a href="/activities" class="view-all-link">View All</a>
                            </div>
                            <div class="widget-content">
                                <div class="activity-list">
                                    @foreach (var activity in executiveDashboard.RecentActivities.Take(5))
                                    {
                                        <div class="activity-item activity-@activity.Type.ToLower()">
                                            <div class="activity-icon">
                                                <i class="fas fa-@GetActivityIcon(activity.Type)"></i>
                                            </div>
                                            <div class="activity-content">
                                                <div class="activity-description">@activity.Description</div>
                                                <div class="activity-meta">
                                                    <span class="activity-time">@activity.Timestamp.ToString("MMM dd, HH:mm")</span>
                                                    @if (activity.Amount.HasValue)
                                                    {
                                                        <span class="activity-amount">@activity.Amount.Value.ToString("C")</span>
                                                    }
                                                </div>
                                            </div>
                                        </div>
                                    }
                                </div>
                            </div>
                        </div>

                        <!-- Business Development Pipeline -->
                        <div class="dashboard-widget pipeline-widget">
                            <div class="widget-header">
                                <h3>Business Development Pipeline</h3>
                            </div>
                            <div class="widget-content">
                                <div class="pipeline-summary">
                                    <div class="pipeline-metric">
                                        <span class="pipeline-label">Active Bids:</span>
                                        <span class="pipeline-value">@executiveDashboard.ActiveBids</span>
                                    </div>
                                    <div class="pipeline-metric">
                                        <span class="pipeline-label">Pipeline Value:</span>
                                        <span class="pipeline-value">@executiveDashboard.PipelineValue.ToString("C0")</span>
                                    </div>
                                    <div class="pipeline-metric highlight">
                                        <span class="pipeline-label">Wins This Month:</span>
                                        <span class="pipeline-value">@executiveDashboard.BidsWonThisMonth</span>
                                    </div>
                                </div>
                                <div class="win-rate-indicator">
                                    <div class="win-rate-circle">
                                        <svg width="80" height="80" viewBox="0 0 80 80">
                                            <circle cx="40" cy="40" r="35" fill="none" stroke="#e9ecef" stroke-width="6"/>
                                            <circle cx="40" cy="40" r="35" fill="none" stroke="#28a745" stroke-width="6"
                                                    stroke-dasharray="@(2 * Math.PI * 35)"
                                                    stroke-dashoffset="@(2 * Math.PI * 35 * (1 - executiveDashboard.WinRate / 100))"
                                                    stroke-linecap="round" transform="rotate(-90 40 40)"/>
                                        </svg>
                                        <div class="win-rate-text">
                                            <span class="win-rate-percent">@executiveDashboard.WinRate.ToString("F0")%</span>
                                            <span class="win-rate-label">Win Rate</span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            }
            else if (activeTab == "financial")
            {
                <div class="financial-dashboard">
                    <div class="dashboard-grid">
                        <!-- Profitability Analysis -->
                        <div class="dashboard-widget chart-widget large">
                            <div class="widget-header">
                                <h3>Profitability Analysis</h3>
                            </div>
                            <div class="widget-content">
                                <canvas id="profitability-chart" width="800" height="300"></canvas>
                            </div>
                        </div>

                        <!-- AR Aging Analysis -->
                        <div class="dashboard-widget ar-aging-widget">
                            <div class="widget-header">
                                <h3>Accounts Receivable Aging</h3>
                            </div>
                            <div class="widget-content">
                                @if (financialDashboard != null)
                                {
                                    <div class="aging-breakdown">
                                        <div class="aging-bucket current">
                                            <div class="bucket-amount">@financialDashboard.CurrentAR.ToString("C0")</div>
                                            <div class="bucket-label">Current</div>
                                        </div>
                                        <div class="aging-bucket aged-30">
                                            <div class="bucket-amount">@financialDashboard.ARAge30Days.ToString("C0")</div>
                                            <div class="bucket-label">30+ Days</div>
                                        </div>
                                        <div class="aging-bucket aged-60">
                                            <div class="bucket-amount">@financialDashboard.ARAge60Days.ToString("C0")</div>
                                            <div class="bucket-label">60+ Days</div>
                                        </div>
                                        <div class="aging-bucket aged-90">
                                            <div class="bucket-amount">@financialDashboard.ARAge90Plus.ToString("C0")</div>
                                            <div class="bucket-label">90+ Days</div>
                                        </div>
                                    </div>
                                    <div class="dso-metric">
                                        <span class="dso-label">Days Sales Outstanding:</span>
                                        <span class="dso-value @GetDSOClass(financialDashboard.DaysOutstanding)">
                                            @financialDashboard.DaysOutstanding days
                                        </span>
                                    </div>
                                }
                            </div>
                        </div>

                        <!-- Cash Flow Forecast -->
                        <div class="dashboard-widget forecast-widget">
                            <div class="widget-header">
                                <h3>30-Day Cash Flow Forecast</h3>
                            </div>
                            <div class="widget-content">
                                <canvas id="cash-flow-forecast-chart" width="400" height="200"></canvas>
                            </div>
                        </div>

                        <!-- Financial Ratios -->
                        <div class="dashboard-widget ratios-widget">
                            <div class="widget-header">
                                <h3>Financial Ratios</h3>
                            </div>
                            <div class="widget-content">
                                @if (financialDashboard != null)
                                {
                                    <div class="ratios-grid">
                                        <div class="ratio-item">
                                            <div class="ratio-value">@financialDashboard.CurrentRatio.ToString("F2")</div>
                                            <div class="ratio-label">Current Ratio</div>
                                        </div>
                                        <div class="ratio-item">
                                            <div class="ratio-value">@financialDashboard.QuickRatio.ToString("F2")</div>
                                            <div class="ratio-label">Quick Ratio</div>
                                        </div>
                                        <div class="ratio-item">
                                            <div class="ratio-value">@financialDashboard.ReturnOnAssets.ToString("F1")%</div>
                                            <div class="ratio-label">Return on Assets</div>
                                        </div>
                                        <div class="ratio-item">
                                            <div class="ratio-value">@financialDashboard.DebtToEquityRatio.ToString("F2")</div>
                                            <div class="ratio-label">Debt-to-Equity</div>
                                        </div>
                                    </div>
                                }
                            </div>
                        </div>
                    </div>
                </div>
            }
            else if (activeTab == "operational")
            {
                <div class="operational-dashboard">
                    <div class="dashboard-grid">
                        <!-- Daily Production Metrics -->
                        <div class="dashboard-widget production-widget">
                            <div class="widget-header">
                                <h3>Today's Production</h3>
                            </div>
                            <div class="widget-content">
                                @if (operationalDashboard != null)
                                {
                                    <div class="production-metrics">
                                        <div class="production-metric">
                                            <div class="metric-icon"><i class="fas fa-clipboard-list"></i></div>
                                            <div class="metric-data">
                                                <div class="metric-value">@operationalDashboard.TodayJobTickets</div>
                                                <div class="metric-label">Job Tickets</div>
                                            </div>
                                        </div>
                                        <div class="production-metric">
                                            <div class="metric-icon"><i class="fas fa-dollar-sign"></i></div>
                                            <div class="metric-data">
                                                <div class="metric-value">@operationalDashboard.TodayBilledAmount.ToString("C0")</div>
                                                <div class="metric-label">Billed Amount</div>
                                            </div>
                                        </div>
                                        <div class="production-metric">
                                            <div class="metric-icon"><i class="fas fa-clock"></i></div>
                                            <div class="metric-data">
                                                <div class="metric-value">@operationalDashboard.TodayLaborHours</div>
                                                <div class="metric-label">Labor Hours</div>
                                            </div>
                                        </div>
                                        <div class="production-metric">
                                            <div class="metric-icon"><i class="fas fa-cogs"></i></div>
                                            <div class="metric-data">
                                                <div class="metric-value">@operationalDashboard.TodayEquipmentHours</div>
                                                <div class="metric-label">Equipment Hours</div>
                                            </div>
                                        </div>
                                    </div>
                                }
                            </div>
                        </div>

                        <!-- Equipment Utilization -->
                        <div class="dashboard-widget utilization-widget large">
                            <div class="widget-header">
                                <h3>Equipment Utilization by Category</h3>
                            </div>
                            <div class="widget-content">
                                <canvas id="equipment-utilization-chart" width="800" height="300"></canvas>
                            </div>
                        </div>

                        <!-- Resource Status -->
                        <div class="dashboard-widget resource-widget">
                            <div class="widget-header">
                                <h3>Resource Status</h3>
                            </div>
                            <div class="widget-content">
                                @if (operationalDashboard != null)
                                {
                                    <div class="resource-summary">
                                        <div class="resource-item">
                                            <div class="resource-count">@operationalDashboard.ActiveEmployees</div>
                                            <div class="resource-label">Active Employees</div>
                                        </div>
                                        <div class="resource-item">
                                            <div class="resource-count">@operationalDashboard.AvailableEquipment</div>
                                            <div class="resource-label">Available Equipment</div>
                                        </div>
                                        <div class="resource-item warning">
                                            <div class="resource-count">@operationalDashboard.EquipmentInMaintenance</div>
                                            <div class="resource-label">In Maintenance</div>
                                        </div>
                                        <div class="resource-item">
                                            <div class="resource-count">@operationalDashboard.CrewUtilizationRate.ToString("F1")%</div>
                                            <div class="resource-label">Crew Utilization</div>
                                        </div>
                                    </div>
                                }
                            </div>
                        </div>

                        <!-- Quality Metrics -->
                        <div class="dashboard-widget quality-widget">
                            <div class="widget-header">
                                <h3>Quality Metrics</h3>
                            </div>
                            <div class="widget-content">
                                @if (operationalDashboard != null)
                                {
                                    <div class="quality-metrics">
                                        <div class="quality-metric">
                                            <div class="metric-progress">
                                                <div class="progress-circle">
                                                    <svg width="60" height="60" viewBox="0 0 60 60">
                                                        <circle cx="30" cy="30" r="25" fill="none" stroke="#e9ecef" stroke-width="4"/>
                                                        <circle cx="30" cy="30" r="25" fill="none" stroke="#28a745" stroke-width="4"
                                                                stroke-dasharray="@(2 * Math.PI * 25)"
                                                                stroke-dashoffset="@(2 * Math.PI * 25 * (1 - operationalDashboard.JobCompletionRate / 100))"
                                                                stroke-linecap="round" transform="rotate(-90 30 30)"/>
                                                    </svg>
                                                    <div class="progress-text">@operationalDashboard.JobCompletionRate.ToString("F0")%</div>
                                                </div>
                                            </div>
                                            <div class="metric-label">Job Completion Rate</div>
                                        </div>

                                        <div class="quality-metric">
                                            <div class="metric-progress">
                                                <div class="progress-circle">
                                                    <svg width="60" height="60" viewBox="0 0 60 60">
                                                        <circle cx="30" cy="30" r="25" fill="none" stroke="#e9ecef" stroke-width="4"/>
                                                        <circle cx="30" cy="30" r="25" fill="none" stroke="#17a2b8" stroke-width="4"
                                                                stroke-dasharray="@(2 * Math.PI * 25)"
                                                                stroke-dashoffset="@(2 * Math.PI * 25 * (operationalDashboard.ChangeOrderRate / 100))"
                                                                stroke-linecap="round" transform="rotate(-90 30 30)"/>
                                                    </svg>
                                                    <div class="progress-text">@operationalDashboard.ChangeOrderRate.ToString("F0")%</div>
                                                </div>
                                            </div>
                                            <div class="metric-label">Change Order Rate</div>
                                        </div>

                                        <div class="quality-metric">
                                            <div class="complaint-count @(operationalDashboard.CustomerComplaintCount > 5 ? "high" : operationalDashboard.CustomerComplaintCount > 2 ? "medium" : "low")">
                                                @operationalDashboard.CustomerComplaintCount
                                            </div>
                                            <div class="metric-label">Customer Complaints</div>
                                        </div>
                                    </div>
                                }
                            </div>
                        </div>
                    </div>
                </div>
            }
        </div>
    </div>

    <!-- Real-time Activity Feed -->
    <div class="activity-feed-sidebar" @onclick="ToggleActivityFeed" class="@(showActivityFeed ? "expanded" : "collapsed")">
        <div class="feed-header">
            <h4>Live Activity</h4>
            <button class="btn btn-sm btn-outline-secondary">
                <i class="fas fa-@(showActivityFeed ? "chevron-right" : "chevron-left")"></i>
            </button>
        </div>
        @if (showActivityFeed)
        {
            <div class="feed-content">
                @foreach (var activity in recentActivities.Take(20))
                {
                    <div class="feed-item feed-@activity.Type.ToLower()">
                        <div class="feed-time">@activity.Timestamp.ToString("HH:mm")</div>
                        <div class="feed-description">@activity.Description</div>
                        @if (activity.Amount.HasValue)
                        {
                            <div class="feed-amount">@activity.Amount.Value.ToString("C")</div>
                        }
                    </div>
                }
            </div>
        }
    </div>
</div>

@code {
    // SignalR connection for real-time dashboard updates
    private HubConnection? hubConnection;

    // Dashboard data
    private ExecutiveDashboardDto executiveDashboard = new();
    private FinancialDashboardDto? financialDashboard;
    private OperationalDashboardDto? operationalDashboard;
    private List<AlertDto> criticalAlerts = new();
    private List<ActivityItemDto> recentActivities = new();

    // UI state
    private bool isRefreshing = false;
    private DateTime lastUpdateTime = DateTime.Now;
    private string activeTab = "executive";
    private string selectedPeriod = "month";
    private DateTime customFromDate = DateTime.Today.AddDays(-30);
    private DateTime customToDate = DateTime.Today;
    private bool showAlertsExpanded = false;
    private bool showActivityFeed = false;

    // Chart instances
    private IJSObjectReference? revenueChart;
    private IJSObjectReference? profitabilityChart;
    private IJSObjectReference? cashFlowChart;

    protected override async Task OnInitializedAsync()
    {
        await InitializeSignalR();
        await LoadDashboardData();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await InitializeCharts();
        }
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/dashboard"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<ActivityItemDto>("ActivityAdded", async (activity) =>
        {
            await InvokeAsync(() =>
            {
                recentActivities.Insert(0, activity);
                if (recentActivities.Count > 50)
                    recentActivities.RemoveAt(50);
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        hubConnection.On<AlertDto>("AlertCreated", async (alert) =>
        {
            await InvokeAsync(() =>
            {
                if (alert.Severity == AlertSeverity.Critical)
                {
                    criticalAlerts.Insert(0, alert);
                }
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        hubConnection.On("DashboardRefresh", async () =>
        {
            await InvokeAsync(async () =>
            {
                await RefreshDashboard();
            });
        });

        await hubConnection.StartAsync();
        await hubConnection.SendAsync("JoinGroup", "Dashboard");
    }

    private async Task LoadDashboardData()
    {
        isRefreshing = true;
        StateHasChanged();

        try
        {
            var dateRange = GetCurrentDateRange();

            // Load all dashboard data in parallel
            var executiveTask = DashboardService.GetExecutiveDashboardAsync(dateRange);
            var financialTask = DashboardService.GetFinancialDashboardAsync(dateRange);
            var operationalTask = DashboardService.GetOperationalDashboardAsync(dateRange);
            var alertsTask = DashboardService.GetActiveAlertsAsync(AlertSeverity.Critical);
            var activitiesTask = DashboardService.GetRecentNotificationsAsync(50);

            await Task.WhenAll(executiveTask, financialTask, operationalTask, alertsTask, activitiesTask);

            executiveDashboard = executiveTask.Result;
            financialDashboard = financialTask.Result;
            operationalDashboard = operationalTask.Result;
            criticalAlerts = alertsTask.Result.Where(a => a.Severity == AlertSeverity.Critical).ToList();
            recentActivities = activitiesTask.Result.Select(n => new ActivityItemDto
            {
                Type = n.Type,
                Description = n.Message,
                Timestamp = n.CreatedAt,
                Amount = n.Amount
            }).ToList();

            lastUpdateTime = DateTime.Now;

            // Update charts after data is loaded
            await UpdateCharts();
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Dashboard Load Failed", ex.Message);
        }
        finally
        {
            isRefreshing = false;
            StateHasChanged();
        }
    }

    private async Task InitializeCharts()
    {
        try
        {
            // Initialize Chart.js charts
            await JS.InvokeVoidAsync("initializeChart", "revenue-trend-chart", GetRevenueChartConfig());
            await JS.InvokeVoidAsync("initializeChart", "profitability-chart", GetProfitabilityChartConfig());
            await JS.InvokeVoidAsync("initializeChart", "cash-flow-forecast-chart", GetCashFlowChartConfig());
            await JS.InvokeVoidAsync("initializeChart", "equipment-utilization-chart", GetEquipmentUtilizationChartConfig());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Chart initialization failed: {ex.Message}");
        }
    }

    private async Task UpdateCharts()
    {
        try
        {
            if (executiveDashboard?.RevenueGrowthTrend != null)
            {
                await JS.InvokeVoidAsync("updateChart", "revenue-trend-chart", GetRevenueChartData());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Chart update failed: {ex.Message}");
        }
    }

    private object GetRevenueChartConfig()
    {
        return new
        {
            type = "line",
            data = GetRevenueChartData(),
            options = new
            {
                responsive = true,
                maintainAspectRatio = false,
                scales = new
                {
                    y = new
                    {
                        beginAtZero = true,
                        ticks = new
                        {
                            callback = "function(value) { return '$' + value.toLocaleString(); }"
                        }
                    }
                },
                plugins = new
                {
                    legend = new { display = false },
                    tooltip = new
                    {
                        callbacks = new
                        {
                            label = "function(context) { return '$' + context.parsed.y.toLocaleString(); }"
                        }
                    }
                }
            }
        };
    }

    private object GetRevenueChartData()
    {
        if (executiveDashboard?.RevenueGrowthTrend == null)
        {
            return new { labels = new string[0], datasets = new object[0] };
        }

        return new
        {
            labels = executiveDashboard.RevenueGrowthTrend.Select(t => t.Label).ToArray(),
            datasets = new[]
            {
                new
                {
                    label = "Revenue",
                    data = executiveDashboard.RevenueGrowthTrend.Select(t => t.Value).ToArray(),
                    borderColor = "#007bff",
                    backgroundColor = "rgba(0, 123, 255, 0.1)",
                    fill = true,
                    tension = 0.4
                }
            }
        };
    }

    // Additional chart configuration methods...
    private object GetProfitabilityChartConfig() => new { /* Chart config */ };
    private object GetCashFlowChartConfig() => new { /* Chart config */ };
    private object GetEquipmentUtilizationChartConfig() => new { /* Chart config */ };

    private DateRange GetCurrentDateRange()
    {
        return selectedPeriod switch
        {
            "today" => new DateRange { From = DateTime.Today, To = DateTime.Today },
            "week" => new DateRange { From = DateTime.Today.AddDays(-7), To = DateTime.Today },
            "month" => new DateRange { From = DateTime.Today.AddDays(-30), To = DateTime.Today },
            "quarter" => new DateRange { From = DateTime.Today.AddDays(-90), To = DateTime.Today },
            "year" => new DateRange { From = DateTime.Today.AddDays(-365), To = DateTime.Today },
            "custom" => new DateRange { From = customFromDate, To = customToDate },
            _ => new DateRange { From = DateTime.Today.AddDays(-30), To = DateTime.Today }
        };
    }

    private async Task RefreshDashboard()
    {
        await LoadDashboardData();
    }

    private void SetActiveTab(string tab)
    {
        activeTab = tab;
    }

    private async Task ChangeDateRange()
    {
        await LoadDashboardData();
    }

    private void ToggleActivityFeed()
    {
        showActivityFeed = !showActivityFeed;
    }

    private string GetTrendClass(decimal change)
    {
        return change > 0 ? "positive" : change < 0 ? "negative" : "neutral";
    }

    private string GetTrendIcon(decimal change)
    {
        return change > 0 ? "arrow-up" : change < 0 ? "arrow-down" : "minus";
    }

    private string GetAlertIcon(string category)
    {
        return category.ToLower() switch
        {
            "cash flow" => "coins",
            "collections" => "exclamation-triangle",
            "maintenance" => "wrench",
            "project" => "hammer",
            _ => "bell"
        };
    }

    private string GetActivityIcon(string type)
    {
        return type.ToLower() switch
        {
            "invoice" => "file-invoice",
            "payment" => "money-bill",
            "project" => "hammer",
            "equipment" => "cogs",
            _ => "info-circle"
        };
    }

    private string GetDSOClass(int days)
    {
        return days <= 30 ? "excellent" : days <= 45 ? "good" : days <= 60 ? "warning" : "critical";
    }

    // Cleanup
    public async ValueTask DisposeAsync()
    {
        if (hubConnection != null)
        {
            await hubConnection.SendAsync("LeaveGroup", "Dashboard");
            await hubConnection.DisposeAsync();
        }

        if (revenueChart != null) await revenueChart.DisposeAsync();
        if (profitabilityChart != null) await profitabilityChart.DisposeAsync();
        if (cashFlowChart != null) await cashFlowChart.DisposeAsync();
    }
}
```

---

## Phase 4: Testing & Performance Optimization (Days 10-12)

### Critical Dashboard Testing Scenarios

```csharp
[TestFixture]
public class DashboardModuleTests
{
    [Test]
    public async Task ExecutiveDashboard_LargeDataset_PerformsWithinLimits()
    {
        // Test scenario: 10,000+ job tickets, 5,000+ invoices, 1,000+ payments
        // Expected: Dashboard loads within 5 seconds with cached data
    }

    [Test]
    public async Task KPICalculations_ComplexScenarios_AccurateResults()
    {
        // Test scenario: Multiple projects, varied profitability, complex date ranges
        // Expected: All KPI calculations match manual verification within 0.1%
    }

    [Test]
    public async Task RealTimeUpdates_HighFrequency_HandlesConcurrency()
    {
        // Test scenario: 100+ simultaneous dashboard viewers with real-time updates
        // Expected: All users receive updates within 2 seconds
    }

    [Test]
    public async Task CachePerformance_DataChanges_RefreshesAppropriately()
    {
        // Test scenario: Major data changes affecting dashboard metrics
        // Expected: Cache invalidates correctly, fresh data loads within limits
    }

    [Test]
    public async Task ChartGeneration_VariousTimeRanges_RendersCorrectly()
    {
        // Test scenario: Daily, weekly, monthly, quarterly, yearly views
        // Expected: All chart data accurate, renders within 3 seconds
    }
}
```

---

## Migration Success Criteria

### Technical Success Metrics
- ✅ **Dashboard Load Performance**: Initial load within 5 seconds, cached loads within 2 seconds
- ✅ **Real-time Updates**: Activity feed updates within 2 seconds of events
- ✅ **Chart Rendering**: All charts render within 3 seconds with smooth animations
- ✅ **KPI Accuracy**: All calculations match source data within 0.1% accuracy
- ✅ **Mobile Responsiveness**: Full functionality on tablets and smartphones

### Business Intelligence Success
- ✅ **Executive Visibility**: Complete business overview in single dashboard view
- ✅ **Operational Insight**: Real-time operational metrics for daily management
- ✅ **Financial Control**: Comprehensive financial health monitoring
- ✅ **Predictive Analytics**: Cash flow and revenue forecasting capabilities
- ✅ **Alert System**: Proactive notifications for critical business issues

### User Experience Success
- ✅ **Intuitive Navigation**: Users can access all key metrics within 2 clicks
- ✅ **Customizable Views**: Role-based dashboards tailored to user needs
- ✅ **Interactive Charts**: Drill-down capabilities and dynamic filtering
- ✅ **Modern Design**: Contemporary, professional interface design
- ✅ **Accessibility**: Compliant with WCAG 2.1 guidelines

---

## Risk Assessment & Mitigation

### Critical Risk Areas

#### 1. Performance with Large Datasets (CRITICAL)
- **Risk**: Dashboard becomes slow with years of historical data
- **Mitigation**:
  - Aggressive caching strategy with intelligent cache invalidation
  - Data aggregation tables for commonly used metrics
  - Asynchronous loading of non-critical dashboard components
  - Database query optimization and indexing

#### 2. Real-time Update Reliability (HIGH)
- **Risk**: SignalR connections failing during high load
- **Mitigation**:
  - Connection resilience with automatic reconnection
  - Fallback to periodic refresh if real-time fails
  - Load balancing for SignalR hubs
  - Graceful degradation during service issues

#### 3. KPI Calculation Accuracy (HIGH)
- **Risk**: Complex aggregations producing incorrect business metrics
- **Mitigation**:
  - Comprehensive unit testing of all calculation logic
  - Side-by-side validation with existing reports
  - Automated verification against source data
  - Manual spot-checking procedures for critical metrics

#### 4. Browser Compatibility (MEDIUM)
- **Risk**: Chart rendering issues on older browsers or mobile devices
- **Mitigation**:
  - Progressive enhancement with fallback displays
  - Cross-browser testing on major platforms
  - Mobile-first responsive design approach
  - Alternative text-based views for accessibility

### Rollback Procedures
1. **Dashboard Revert**: Quick rollback to previous dashboard version
2. **Cache Reset**: Emergency cache clearing for data consistency issues
3. **Chart Fallback**: Text-based metric display if charts fail
4. **Performance Degradation**: Simplified view mode during high load

---

**Dashboard Module Migration Status**: Ready for Implementation
**Estimated Timeline**: 12 days intensive development
**Business Impact**: HIGH - Executive decision making and operational oversight
**Success Probability**: HIGH - Proven dashboard patterns with comprehensive caching and optimization