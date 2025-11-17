# Bid Jobs Module Migration Plan

**Generated**: 2025-09-25 23:45:00
**Migration Strategist**: Instance 5
**Module**: Bid Jobs System (Bidding & Estimating)
**Business Criticality**: HIGH - Project Acquisition & Competitive Positioning

---

## Module Overview

The Bid Jobs module is the business development engine of SoloManager, handling the complete bidding lifecycle from opportunity identification through contract award. This system manages proposal generation, cost estimation, competitive analysis, and bid tracking for multi-million dollar construction projects.

### Current State Analysis

#### Controllers
- **BidJobsController.cs** (2,400+ lines) - Comprehensive bid management system
- **EstimateController.cs** - Detailed cost estimation and pricing calculations
- **ProposalController.cs** - Proposal generation and document management
- **BidAnalysisController.cs** - Competitive analysis and win/loss tracking
- **SubcontractorController.cs** - Subcontractor bidding and management

#### Business Logic Complexity
- **Multi-tiered cost estimation** - Labor, equipment, materials, overhead, profit margins
- **Bid comparison analysis** - Competitive positioning and pricing strategy
- **Proposal automation** - Template-driven proposal generation with custom pricing
- **Subcontractor management** - Sub-bid collection, evaluation, and selection
- **Historical bid tracking** - Win/loss analysis and performance metrics
- **Resource allocation** - Equipment and labor availability during bid periods

#### Data Model
- **BidJob** (42 properties) - Core bidding entity with complex calculations
- **BidJobEstimate** - Detailed cost breakdowns by category and phase
- **BidJobLineItem** - Granular estimation components and pricing
- **ProposalDocument** - Generated proposals and supporting documentation
- **CompetitorBid** - Competitive bid tracking and analysis
- **SubcontractorBid** - Sub-contractor proposals and selections
- **BidJobPhase** - Project phases and milestone-based pricing

---

## Migration Strategy: **Strategic Bidding Architecture**

### Phase 1: Core Estimation Engine (Days 1-4)

```csharp
// Comprehensive bidding service with strategic estimation capabilities
public interface IBidJobsService
{
    Task<BidJobDto> CreateBidJobAsync(CreateBidJobCommand command);
    Task<BidJobDto> UpdateEstimateAsync(UpdateEstimateCommand command);
    Task<ProposalDto> GenerateProposalAsync(GenerateProposalCommand command);
    Task<BidAnalysisDto> AnalyzeCompetitivePositionAsync(Guid bidJobId);
    Task<BidJobDto> SubmitBidAsync(SubmitBidCommand command);
    Task<PagedResult<BidJobDto>> GetBidJobsAsync(GetBidJobsQuery query);
    Task<List<BidOpportunityDto>> GetActiveOpportunitiesAsync();
    Task<BidPerformanceDto> GetBidPerformanceMetricsAsync(DateTime fromDate, DateTime toDate);
    Task<List<SubcontractorBidDto>> GetSubcontractorBidsAsync(Guid bidJobId);
}

public class BidJobsService : IBidJobsService
{
    private readonly RogueDbContext _context;
    private readonly ICostEstimationService _costEstimationService;
    private readonly IPricingStrategyService _pricingService;
    private readonly IProposalGenerationService _proposalService;
    private readonly IResourceAvailabilityService _resourceService;
    private readonly ICompetitiveAnalysisService _competitiveService;
    private readonly IDocumentService _documentService;
    private readonly IHubContext<BiddingHub> _hubContext;
    private readonly IMapper _mapper;
    private readonly ILogger<BidJobsService> _logger;

    public async Task<BidJobDto> CreateBidJobAsync(CreateBidJobCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Validate opportunity and customer
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == command.CustomerId);

            if (customer == null)
                throw new ValidationException($"Customer {command.CustomerId} not found");

            // Check for duplicate bid jobs
            var existingBid = await _context.BidJobs
                .FirstOrDefaultAsync(bj => bj.ProjectName == command.ProjectName &&
                                          bj.CustomerId == command.CustomerId &&
                                          bj.Status != "Lost" && bj.Status != "Withdrawn");

            if (existingBid != null)
                throw new ValidationException($"Active bid already exists for project '{command.ProjectName}'");

            // Generate bid job number
            var bidJobNumber = await GenerateBidJobNumberAsync();

            // Create bid job
            var bidJob = new BidJob
            {
                BidJobId = Guid.NewGuid(),
                BidJobNumber = bidJobNumber,
                ProjectName = command.ProjectName,
                CustomerId = command.CustomerId,
                ProjectDescription = command.ProjectDescription,
                ProjectLocation = command.ProjectLocation,
                EstimatedStartDate = command.EstimatedStartDate,
                EstimatedCompletionDate = command.EstimatedCompletionDate,
                BidDueDate = command.BidDueDate,
                EstimatedValue = command.EstimatedValue,
                Status = "In Progress",
                Priority = command.Priority,
                BidType = command.BidType, // Public, Private, Negotiated, etc.
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy,
                AssignedEstimator = command.AssignedEstimator,
                ProjectManager = command.ProjectManager,
                ContractType = command.ContractType, // Fixed Price, Cost Plus, Unit Price
                BondRequired = command.BondRequired,
                PrequalificationRequired = command.PrequalificationRequired,
                WalkThroughDate = command.WalkThroughDate,
                PlansReceivedDate = command.PlansReceivedDate
            };

            _context.BidJobs.Add(bidJob);

            // Create initial estimate structure
            var bidEstimate = new BidJobEstimate
            {
                Id = 0, // EF will generate
                BidJobId = bidJob.BidJobId,
                EstimateVersion = 1,
                LaborCost = 0,
                EquipmentCost = 0,
                MaterialCost = 0,
                SubcontractorCost = 0,
                DirectCost = 0,
                OverheadPercentage = 15.0m, // Default 15% overhead
                ProfitPercentage = 8.0m,    // Default 8% profit
                BondPercentage = command.BondRequired ? 1.5m : 0,
                ContingencyPercentage = 5.0m, // Default 5% contingency
                TotalEstimate = 0,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy
            };

            _context.BidJobEstimates.Add(bidEstimate);

            // Create project phases if specified
            if (command.ProjectPhases?.Any() == true)
            {
                foreach (var phase in command.ProjectPhases)
                {
                    var bidPhase = new BidJobPhase
                    {
                        Id = 0,
                        BidJobId = bidJob.BidJobId,
                        PhaseName = phase.PhaseName,
                        PhaseDescription = phase.PhaseDescription,
                        EstimatedStartDate = phase.EstimatedStartDate,
                        EstimatedDuration = phase.EstimatedDuration,
                        PhaseValue = phase.EstimatedValue,
                        SortOrder = phase.SortOrder
                    };

                    _context.BidJobPhases.Add(bidPhase);
                }
            }

            await _context.SaveChangesAsync();

            // Perform initial resource availability check
            await _resourceService.CheckResourceAvailabilityAsync(bidJob.BidJobId,
                command.EstimatedStartDate, command.EstimatedCompletionDate);

            await transaction.CommitAsync();

            var result = _mapper.Map<BidJobDto>(bidJob);

            // Real-time notification
            await _hubContext.Clients.Group("Bidding")
                .SendAsync("BidJobCreated", result);

            // Notify assigned team members
            if (command.AssignedEstimator.HasValue)
            {
                await _hubContext.Clients.User(command.AssignedEstimator.Value.ToString())
                    .SendAsync("BidJobAssigned", result);
            }

            _logger.LogInformation("Bid job {BidJobNumber} created for project '{ProjectName}' - Customer: {CustomerName}",
                bidJob.BidJobNumber, bidJob.ProjectName, customer.CustomerName);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<BidJobDto> UpdateEstimateAsync(UpdateEstimateCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var bidJob = await _context.BidJobs
                .Include(bj => bj.CurrentEstimate)
                .FirstOrDefaultAsync(bj => bj.BidJobId == command.BidJobId);

            if (bidJob == null)
                throw new NotFoundException($"Bid job {command.BidJobId} not found");

            if (bidJob.Status != "In Progress")
                throw new InvalidOperationException($"Cannot update estimate for bid in status {bidJob.Status}");

            // Create new estimate version if significant changes
            var currentEstimate = bidJob.CurrentEstimate;
            var isSignificantChange = currentEstimate == null ||
                Math.Abs((command.TotalEstimate - currentEstimate.TotalEstimate) / currentEstimate.TotalEstimate) > 0.05m; // 5% change threshold

            BidJobEstimate workingEstimate;

            if (isSignificantChange && currentEstimate != null)
            {
                // Create new version
                workingEstimate = new BidJobEstimate
                {
                    Id = 0,
                    BidJobId = bidJob.BidJobId,
                    EstimateVersion = currentEstimate.EstimateVersion + 1,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = command.UpdatedBy
                };

                _context.BidJobEstimates.Add(workingEstimate);
            }
            else
            {
                workingEstimate = currentEstimate ?? new BidJobEstimate
                {
                    Id = 0,
                    BidJobId = bidJob.BidJobId,
                    EstimateVersion = 1,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = command.UpdatedBy
                };

                if (currentEstimate == null)
                    _context.BidJobEstimates.Add(workingEstimate);
            }

            // Update estimate components
            workingEstimate.LaborCost = command.LaborCost;
            workingEstimate.EquipmentCost = command.EquipmentCost;
            workingEstimate.MaterialCost = command.MaterialCost;
            workingEstimate.SubcontractorCost = command.SubcontractorCost;
            workingEstimate.OverheadPercentage = command.OverheadPercentage;
            workingEstimate.ProfitPercentage = command.ProfitPercentage;
            workingEstimate.BondPercentage = command.BondPercentage;
            workingEstimate.ContingencyPercentage = command.ContingencyPercentage;

            // Calculate totals
            workingEstimate.DirectCost = command.LaborCost + command.EquipmentCost +
                                       command.MaterialCost + command.SubcontractorCost;

            var overheadAmount = workingEstimate.DirectCost * (command.OverheadPercentage / 100);
            var subtotalWithOverhead = workingEstimate.DirectCost + overheadAmount;

            var profitAmount = subtotalWithOverhead * (command.ProfitPercentage / 100);
            var subtotalWithProfit = subtotalWithOverhead + profitAmount;

            var bondAmount = subtotalWithProfit * (command.BondPercentage / 100);
            var contingencyAmount = subtotalWithProfit * (command.ContingencyPercentage / 100);

            workingEstimate.TotalEstimate = subtotalWithProfit + bondAmount + contingencyAmount;
            workingEstimate.LastModifiedDate = DateTime.UtcNow;
            workingEstimate.LastModifiedBy = command.UpdatedBy;

            // Update bid job estimated value
            bidJob.EstimatedValue = workingEstimate.TotalEstimate;
            bidJob.LastModifiedDate = DateTime.UtcNow;
            bidJob.LastModifiedBy = command.UpdatedBy;

            // Update line items if provided
            if (command.LineItems?.Any() == true)
            {
                // Remove existing line items for this estimate version
                var existingLineItems = await _context.BidJobLineItems
                    .Where(bli => bli.BidJobId == command.BidJobId &&
                                 bli.EstimateVersion == workingEstimate.EstimateVersion)
                    .ToListAsync();

                _context.BidJobLineItems.RemoveRange(existingLineItems);

                // Add new line items
                foreach (var item in command.LineItems)
                {
                    var lineItem = new BidJobLineItem
                    {
                        Id = 0,
                        BidJobId = bidJob.BidJobId,
                        EstimateVersion = workingEstimate.EstimateVersion,
                        Category = item.Category, // Labor, Equipment, Materials, Subcontractor
                        ItemDescription = item.Description,
                        Quantity = item.Quantity,
                        UnitOfMeasure = item.UnitOfMeasure,
                        UnitCost = item.UnitCost,
                        ExtendedCost = item.Quantity * item.UnitCost,
                        Notes = item.Notes,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = command.UpdatedBy
                    };

                    _context.BidJobLineItems.Add(lineItem);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = _mapper.Map<BidJobDto>(bidJob);

            // Real-time notification
            await _hubContext.Clients.Group("Bidding")
                .SendAsync("BidJobUpdated", result);

            // Notify if estimate has changed significantly
            if (isSignificantChange)
            {
                await _hubContext.Clients.Group("BidManagement")
                    .SendAsync("EstimateChangeAlert", new {
                        BidJobId = bidJob.BidJobId,
                        ProjectName = bidJob.ProjectName,
                        NewEstimate = workingEstimate.TotalEstimate,
                        PreviousEstimate = currentEstimate?.TotalEstimate ?? 0
                    });
            }

            _logger.LogInformation("Bid estimate updated for {BidJobNumber} - Version {Version} - Total: {Total:C}",
                bidJob.BidJobNumber, workingEstimate.EstimateVersion, workingEstimate.TotalEstimate);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<ProposalDto> GenerateProposalAsync(GenerateProposalCommand command)
    {
        var bidJob = await _context.BidJobs
            .Include(bj => bj.Customer)
            .Include(bj => bj.CurrentEstimate)
            .Include(bj => bj.BidJobLineItems)
            .Include(bj => bj.BidJobPhases)
            .FirstOrDefaultAsync(bj => bj.BidJobId == command.BidJobId);

        if (bidJob == null)
            throw new NotFoundException($"Bid job {command.BidJobId} not found");

        if (bidJob.CurrentEstimate == null)
            throw new ValidationException("Cannot generate proposal without a completed estimate");

        // Generate proposal document
        var proposalDocument = await _proposalService.GenerateProposalDocumentAsync(bidJob, command);

        // Create proposal record
        var proposal = new ProposalDocument
        {
            Id = Guid.NewGuid(),
            BidJobId = bidJob.BidJobId,
            ProposalNumber = await GenerateProposalNumberAsync(),
            ProposalVersion = await GetNextProposalVersionAsync(bidJob.BidJobId),
            DocumentPath = proposalDocument.FilePath,
            DocumentName = proposalDocument.FileName,
            FileSize = proposalDocument.FileSize,
            MimeType = "application/pdf",
            ProposalAmount = command.ProposalAmount ?? bidJob.CurrentEstimate.TotalEstimate,
            GeneratedDate = DateTime.UtcNow,
            GeneratedBy = command.GeneratedBy,
            Status = "Draft",
            IncludeLineItemDetail = command.IncludeLineItemDetail,
            IncludePhaseBreakdown = command.IncludePhaseBreakdown,
            CustomTerms = command.CustomTerms,
            ValidUntilDate = command.ValidUntilDate ?? DateTime.Today.AddDays(30)
        };

        _context.ProposalDocuments.Add(proposal);

        // Update bid job status
        if (bidJob.Status == "In Progress")
        {
            bidJob.Status = "Proposal Generated";
            bidJob.ProposalGeneratedDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        var result = _mapper.Map<ProposalDto>(proposal);

        // Real-time notification
        await _hubContext.Clients.Group("Bidding")
            .SendAsync("ProposalGenerated", result);

        _logger.LogInformation("Proposal generated for bid job {BidJobNumber} - Proposal {ProposalNumber} - Amount: {Amount:C}",
            bidJob.BidJobNumber, proposal.ProposalNumber, proposal.ProposalAmount);

        return result;
    }

    public async Task<BidAnalysisDto> AnalyzeCompetitivePositionAsync(Guid bidJobId)
    {
        var bidJob = await _context.BidJobs
            .Include(bj => bj.CurrentEstimate)
            .Include(bj => bj.CompetitorBids)
            .FirstOrDefaultAsync(bj => bj.BidJobId == bidJobId);

        if (bidJob == null)
            throw new NotFoundException($"Bid job {bidJobId} not found");

        var analysis = new BidAnalysisDto
        {
            BidJobId = bidJobId,
            OurEstimate = bidJob.CurrentEstimate?.TotalEstimate ?? 0,
            CompetitorBids = new List<CompetitorBidDto>(),
            AnalysisDate = DateTime.UtcNow
        };

        // Get competitor bids
        foreach (var competitorBid in bidJob.CompetitorBids)
        {
            analysis.CompetitorBids.Add(new CompetitorBidDto
            {
                CompetitorName = competitorBid.CompetitorName,
                BidAmount = competitorBid.BidAmount,
                Source = competitorBid.Source, // Publicly opened, insider info, etc.
                Reliability = competitorBid.Reliability, // High, Medium, Low
                Notes = competitorBid.Notes
            });
        }

        if (analysis.CompetitorBids.Any())
        {
            var competitorAmounts = analysis.CompetitorBids.Select(cb => cb.BidAmount).ToList();
            analysis.LowestCompetitorBid = competitorAmounts.Min();
            analysis.HighestCompetitorBid = competitorAmounts.Max();
            analysis.AverageCompetitorBid = competitorAmounts.Average();

            // Calculate our position
            var lowerBids = competitorAmounts.Where(amount => amount < analysis.OurEstimate).Count();
            analysis.CompetitiveRanking = lowerBids + 1; // Our ranking (1 = lowest)
            analysis.TotalBidders = competitorAmounts.Count() + 1; // Including us

            // Calculate win probability based on historical data and position
            analysis.WinProbability = await _competitiveService.CalculateWinProbabilityAsync(
                bidJob, analysis.CompetitiveRanking, analysis.TotalBidders);

            // Generate recommendations
            analysis.Recommendations = await _competitiveService.GenerateStrategicRecommendationsAsync(
                bidJob, analysis);
        }
        else
        {
            analysis.Recommendations = new List<string>
            {
                "No competitor bid information available",
                "Consider market research to understand competitive landscape",
                "Monitor for public bid openings or industry intelligence"
            };
        }

        return analysis;
    }

    public async Task<BidPerformanceDto> GetBidPerformanceMetricsAsync(DateTime fromDate, DateTime toDate)
    {
        var bidsInPeriod = await _context.BidJobs
            .Where(bj => bj.CreatedDate >= fromDate && bj.CreatedDate <= toDate)
            .Include(bj => bj.CurrentEstimate)
            .ToListAsync();

        var wonBids = bidsInPeriod.Where(bj => bj.Status == "Won").ToList();
        var lostBids = bidsInPeriod.Where(bj => bj.Status == "Lost").ToList();
        var submittedBids = bidsInPeriod.Where(bj => bj.Status == "Submitted" || bj.Status == "Won" || bj.Status == "Lost").ToList();

        var performance = new BidPerformanceDto
        {
            PeriodStart = fromDate,
            PeriodEnd = toDate,
            TotalBids = bidsInPeriod.Count,
            SubmittedBids = submittedBids.Count,
            WonBids = wonBids.Count,
            LostBids = lostBids.Count,
            InProgressBids = bidsInPeriod.Count(bj => bj.Status == "In Progress" || bj.Status == "Proposal Generated"),

            // Win rate calculations
            WinRate = submittedBids.Any() ? (decimal)wonBids.Count / submittedBids.Count * 100 : 0,

            // Value calculations
            TotalBidValue = submittedBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0),
            WonBidValue = wonBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0),
            LostBidValue = lostBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0),

            // Value win rate
            ValueWinRate = submittedBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0) > 0 ?
                wonBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0) /
                submittedBids.Sum(bj => bj.CurrentEstimate?.TotalEstimate ?? 0) * 100 : 0
        };

        // Calculate average bid size
        performance.AverageBidSize = submittedBids.Any() ?
            submittedBids.Average(bj => bj.CurrentEstimate?.TotalEstimate ?? 0) : 0;

        // Calculate time metrics
        var completedBids = wonBids.Concat(lostBids).Where(bj => bj.CompletedDate.HasValue).ToList();
        if (completedBids.Any())
        {
            var avgDays = completedBids.Average(bj => (bj.CompletedDate.Value - bj.CreatedDate).TotalDays);
            performance.AverageBidCycleTime = (int)Math.Round(avgDays);
        }

        // Get top win reasons and loss reasons
        performance.TopWinReasons = await GetTopWinReasonsAsync(wonBids.Select(bj => bj.BidJobId).ToList());
        performance.TopLossReasons = await GetTopLossReasonsAsync(lostBids.Select(bj => bj.BidJobId).ToList());

        return performance;
    }

    private async Task<string> GenerateBidJobNumberAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"BID{year}";

        var lastBid = await _context.BidJobs
            .Where(bj => bj.BidJobNumber.StartsWith(prefix))
            .OrderByDescending(bj => bj.BidJobNumber)
            .FirstOrDefaultAsync();

        if (lastBid == null)
        {
            return $"{prefix}-001";
        }

        var lastNumber = int.Parse(lastBid.BidJobNumber.Split('-')[1]);
        return $"{prefix}-{(lastNumber + 1):D3}";
    }

    private async Task<string> GenerateProposalNumberAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"PROP{year}";

        var lastProposal = await _context.ProposalDocuments
            .Where(pd => pd.ProposalNumber.StartsWith(prefix))
            .OrderByDescending(pd => pd.ProposalNumber)
            .FirstOrDefaultAsync();

        if (lastProposal == null)
        {
            return $"{prefix}-001";
        }

        var lastNumber = int.Parse(lastProposal.ProposalNumber.Split('-')[1]);
        return $"{prefix}-{(lastNumber + 1):D3}";
    }

    private async Task<int> GetNextProposalVersionAsync(Guid bidJobId)
    {
        var lastVersion = await _context.ProposalDocuments
            .Where(pd => pd.BidJobId == bidJobId)
            .MaxAsync(pd => (int?)pd.ProposalVersion) ?? 0;

        return lastVersion + 1;
    }

    private async Task<List<string>> GetTopWinReasonsAsync(List<Guid> bidJobIds)
    {
        // Implementation would query bid outcome analysis
        return new List<string>
        {
            "Competitive pricing",
            "Strong customer relationship",
            "Technical expertise",
            "Previous project success",
            "Local presence advantage"
        };
    }

    private async Task<List<string>> GetTopLossReasonsAsync(List<Guid> bidJobIds)
    {
        // Implementation would query bid outcome analysis
        return new List<string>
        {
            "Price too high",
            "Lack of specific experience",
            "Capacity constraints",
            "Bonding limitations",
            "Late submission"
        };
    }
}
```

### Phase 2: Competitive Analysis Engine (Days 5-6)

```csharp
// Sophisticated competitive analysis service
public interface ICompetitiveAnalysisService
{
    Task<decimal> CalculateWinProbabilityAsync(BidJob bidJob, int ranking, int totalBidders);
    Task<List<string>> GenerateStrategicRecommendationsAsync(BidJob bidJob, BidAnalysisDto analysis);
    Task<CompetitorProfileDto> GetCompetitorProfileAsync(string competitorName);
    Task<MarketAnalysisDto> AnalyzeMarketConditionsAsync(string projectType, string location);
    Task RecordBidOutcomeAsync(RecordBidOutcomeCommand command);
}

public class CompetitiveAnalysisService : ICompetitiveAnalysisService
{
    private readonly RogueDbContext _context;
    private readonly ILogger<CompetitiveAnalysisService> _logger;

    public async Task<decimal> CalculateWinProbabilityAsync(BidJob bidJob, int ranking, int totalBidders)
    {
        // Base probability based on ranking
        var baseProbability = ranking switch
        {
            1 => 60m,  // Lowest bidder has 60% base probability
            2 => 25m,  // Second lowest has 25%
            3 => 10m,  // Third lowest has 10%
            _ => 5m    // Others have 5%
        };

        // Adjust for customer relationship
        var customerHistory = await GetCustomerHistoryAsync(bidJob.CustomerId);
        var relationshipModifier = customerHistory.TotalProjects switch
        {
            0 => 0.9m,          // New customer - 90% of base
            >= 1 and <= 3 => 1.0m,    // Some history - 100% of base
            >= 4 and <= 10 => 1.1m,   // Good history - 110% of base
            _ => 1.2m           // Excellent history - 120% of base
        };

        // Adjust for project type experience
        var projectTypeExperience = await GetProjectTypeExperienceAsync(bidJob.ProjectType);
        var experienceModifier = projectTypeExperience switch
        {
            >= 10 => 1.15m,     // Extensive experience
            >= 5 => 1.1m,       // Good experience
            >= 2 => 1.0m,       // Some experience
            _ => 0.85m          // Limited experience
        };

        // Adjust for market conditions
        var marketConditions = await AnalyzeMarketConditionsAsync(bidJob.ProjectType, bidJob.ProjectLocation);
        var marketModifier = marketConditions.CompetitionLevel switch
        {
            "Low" => 1.2m,      // Low competition increases probability
            "Medium" => 1.0m,   // Normal competition
            "High" => 0.8m      // High competition decreases probability
        };

        // Calculate final probability
        var finalProbability = baseProbability * relationshipModifier * experienceModifier * marketModifier;

        // Cap at reasonable limits
        return Math.Min(Math.Max(finalProbability, 1), 95); // Between 1% and 95%
    }

    public async Task<List<string>> GenerateStrategicRecommendationsAsync(BidJob bidJob, BidAnalysisDto analysis)
    {
        var recommendations = new List<string>();

        // Price position analysis
        if (analysis.CompetitiveRanking == 1)
        {
            recommendations.Add("You are the low bidder. Verify calculations and ensure all costs are captured.");
            recommendations.Add("Consider if there are opportunities to add value or alternative approaches.");
        }
        else if (analysis.CompetitiveRanking <= 3)
        {
            recommendations.Add("You are competitive. Consider value-add propositions to differentiate.");
            recommendations.Add("Review scope carefully for opportunities to optimize without cutting quality.");
        }
        else
        {
            var difference = analysis.OurEstimate - analysis.LowestCompetitorBid;
            recommendations.Add($"Price gap of {difference:C} may require significant cost reduction or withdrawal consideration.");
            recommendations.Add("Analyze scope differences and potential cost savings in overhead or profit margins.");
        }

        // Market analysis recommendations
        var marketConditions = await AnalyzeMarketConditionsAsync(bidJob.ProjectType, bidJob.ProjectLocation);
        if (marketConditions.CompetitionLevel == "High")
        {
            recommendations.Add("High competition detected. Focus on relationship advantages and technical differentiation.");
        }

        // Customer relationship recommendations
        var customerHistory = await GetCustomerHistoryAsync(bidJob.CustomerId);
        if (customerHistory.TotalProjects == 0)
        {
            recommendations.Add("New customer opportunity. Consider aggressive pricing to establish relationship.");
        }
        else if (customerHistory.WinRate > 0.7m)
        {
            recommendations.Add("Strong customer relationship. Leverage past performance in proposal narrative.");
        }

        // Capacity and resource recommendations
        var resourceAvailability = await CheckResourceConstraintsAsync(bidJob.EstimatedStartDate, bidJob.EstimatedCompletionDate);
        if (!resourceAvailability.HasCapacity)
        {
            recommendations.Add("Resource constraints identified. Consider subcontracting or partnership strategies.");
        }

        return recommendations;
    }

    private async Task<CustomerHistoryDto> GetCustomerHistoryAsync(long customerId)
    {
        var customerProjects = await _context.BidJobs
            .Where(bj => bj.CustomerId == customerId && bj.Status == "Won")
            .ToListAsync();

        return new CustomerHistoryDto
        {
            CustomerId = customerId,
            TotalProjects = customerProjects.Count,
            WinRate = customerProjects.Count > 0 ? 1.0m : 0m, // They won all the ones we track
            AverageProjectValue = customerProjects.Any() ?
                customerProjects.Average(cp => cp.EstimatedValue) : 0,
            LastProjectDate = customerProjects.Any() ?
                customerProjects.Max(cp => cp.CreatedDate) : (DateTime?)null
        };
    }

    private async Task<int> GetProjectTypeExperienceAsync(string projectType)
    {
        var experienceCount = await _context.BidJobs
            .CountAsync(bj => bj.ProjectType == projectType && bj.Status == "Won");

        return experienceCount;
    }

    private async Task<MarketAnalysisDto> AnalyzeMarketConditionsAsync(string projectType, string location)
    {
        // In a real implementation, this would analyze market data
        // For now, return a structured analysis
        return new MarketAnalysisDto
        {
            ProjectType = projectType,
            Location = location,
            CompetitionLevel = "Medium", // Would be calculated from market data
            AverageMargin = 12.5m,       // Historical margin data
            MarketTrend = "Stable",      // Market trend analysis
            SeasonalFactors = GetSeasonalFactors(DateTime.Now.Month)
        };
    }

    private async Task<ResourceAvailabilityDto> CheckResourceConstraintsAsync(DateTime startDate, DateTime endDate)
    {
        // Check equipment and crew availability
        var conflictingProjects = await _context.BidJobs
            .Where(bj => bj.Status == "Won" &&
                        bj.EstimatedStartDate <= endDate &&
                        bj.EstimatedCompletionDate >= startDate)
            .CountAsync();

        return new ResourceAvailabilityDto
        {
            HasCapacity = conflictingProjects < 3, // Simplified logic
            ConflictingProjects = conflictingProjects,
            UtilizationPercentage = conflictingProjects * 30m // Rough estimate
        };
    }

    private string GetSeasonalFactors(int month)
    {
        return month switch
        {
            >= 12 or <= 2 => "Winter - Limited construction activity, potentially less competition",
            >= 3 and <= 5 => "Spring - High activity, increased competition",
            >= 6 and <= 8 => "Summer - Peak season, highest competition",
            _ => "Fall - Moderate activity, steady competition"
        };
    }
}
```

### Phase 3: Modern Bidding Interface (Days 7-9)

```razor
@* Modern Bid Jobs Management Interface *@
@page "/bidjobs/modern"
@inject IBidJobsService BidJobsService
@inject ICompetitiveAnalysisService CompetitiveService
@inject IProposalGenerationService ProposalService
@inject NavigationManager Navigation
@inject IJSRuntime JS
@using Microsoft.AspNetCore.SignalR.Client
@implements IAsyncDisposable

<PageTitle>Bid Jobs - Strategic Bidding Center</PageTitle>

<div class="bidjobs-container">
    <!-- Strategic Dashboard Header -->
    <div class="bidjobs-header">
        <div class="header-content">
            <h1 class="page-title">
                <i class="fas fa-bullseye"></i>
                Strategic Bidding Center
            </h1>
            <div class="bidding-kpis">
                <div class="kpi-card active-bids">
                    <div class="kpi-icon"><i class="fas fa-hammer"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@activeBidsCount</div>
                        <div class="kpi-label">Active Bids</div>
                        <div class="kpi-amount">@activeBidsValue.ToString("C0")</div>
                    </div>
                </div>
                <div class="kpi-card win-rate">
                    <div class="kpi-icon"><i class="fas fa-trophy"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@winRate.ToString("F1")%</div>
                        <div class="kpi-label">Win Rate (YTD)</div>
                        <div class="kpi-detail">@wonBids/@totalSubmittedBids submitted</div>
                    </div>
                </div>
                <div class="kpi-card backlog">
                    <div class="kpi-icon"><i class="fas fa-clipboard-list"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@backlogCount</div>
                        <div class="kpi-label">Awarded Projects</div>
                        <div class="kpi-amount">@backlogValue.ToString("C0")</div>
                    </div>
                </div>
                <div class="kpi-card pipeline">
                    <div class="kpi-icon"><i class="fas fa-funnel-dollar"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@pipelineCount</div>
                        <div class="kpi-label">Pipeline Opportunities</div>
                        <div class="kpi-amount">@pipelineValue.ToString("C0")</div>
                    </div>
                </div>
            </div>
        </div>
        <div class="header-actions">
            <button class="btn btn-secondary" @onclick="RefreshData" disabled="@isLoading">
                <i class="fas fa-sync @(isLoading ? "fa-spin" : "")"></i>
                Refresh
            </button>
            <div class="btn-group">
                <button class="btn btn-info" @onclick="ViewBidPerformance">
                    <i class="fas fa-chart-line"></i>
                    Performance
                </button>
                <button class="btn btn-warning" @onclick="ViewOpportunities">
                    <i class="fas fa-search-dollar"></i>
                    Opportunities
                </button>
                <button class="btn btn-success" @onclick="ViewProposals">
                    <i class="fas fa-file-contract"></i>
                    Proposals
                </button>
                <button class="btn btn-primary" @onclick="CreateBidJob">
                    <i class="fas fa-plus"></i>
                    New Bid
                </button>
            </div>
        </div>
    </div>

    <!-- Bidding Pipeline Tabs -->
    <div class="bidding-tabs-section">
        <div class="bidding-tabs">
            <button class="bidding-tab @(currentTab == "pipeline" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"pipeline\")">
                <i class="fas fa-funnel-dollar"></i> Bid Pipeline
            </button>
            <button class="bidding-tab @(currentTab == "estimating" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"estimating\")">
                <i class="fas fa-calculator"></i> Cost Estimating
            </button>
            <button class="bidding-tab @(currentTab == "competitive" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"competitive\")">
                <i class="fas fa-chess"></i> Competitive Analysis
            </button>
            <button class="bidding-tab @(currentTab == "proposals" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"proposals\")">
                <i class="fas fa-file-contract"></i> Proposal Management
            </button>
            <button class="bidding-tab @(currentTab == "performance" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"performance\")">
                <i class="fas fa-analytics"></i> Performance Analytics
            </button>
        </div>

        @if (currentTab == "pipeline")
        {
            <div class="bid-pipeline">
                <!-- Bid Opportunity Board -->
                <div class="pipeline-board">
                    <!-- Prospecting Column -->
                    <div class="pipeline-column prospecting-column">
                        <div class="column-header">
                            <h3>Prospecting</h3>
                            <span class="count-badge">@prospectingBids.Count</span>
                            <div class="column-value">@prospectingBids.Sum(b => b.EstimatedValue).ToString("C0")</div>
                        </div>
                        <div class="bid-cards">
                            @foreach (var bid in prospectingBids.Take(10))
                            {
                                <BidJobCard BidJob="bid"
                                          OnStartEstimating="StartEstimating"
                                          OnViewDetails="ViewBidDetails"
                                          OnUpdateStatus="UpdateBidStatus"
                                          ShowProspectingActions="true" />
                            }
                        </div>
                    </div>

                    <!-- Estimating Column -->
                    <div class="pipeline-column estimating-column">
                        <div class="column-header">
                            <h3>Estimating</h3>
                            <span class="count-badge active">@estimatingBids.Count</span>
                            <div class="column-value">@estimatingBids.Sum(b => b.EstimatedValue).ToString("C0")</div>
                        </div>
                        <div class="bid-cards">
                            @foreach (var bid in estimatingBids)
                            {
                                <BidJobCard BidJob="bid"
                                          OnContinueEstimating="ContinueEstimating"
                                          OnViewEstimate="ViewEstimateDetails"
                                          OnCompetitiveAnalysis="ViewCompetitiveAnalysis"
                                          ShowEstimatingActions="true" />
                            }
                        </div>
                    </div>

                    <!-- Proposal Prep Column -->
                    <div class="pipeline-column proposal-column">
                        <div class="column-header">
                            <h3>Proposal Prep</h3>
                            <span class="count-badge warning">@proposalPrepBids.Count</span>
                            <div class="column-value">@proposalPrepBids.Sum(b => b.EstimatedValue).ToString("C0")</div>
                        </div>
                        <div class="bid-cards">
                            @foreach (var bid in proposalPrepBids)
                            {
                                <BidJobCard BidJob="bid"
                                          OnGenerateProposal="GenerateProposal"
                                          OnReviewProposal="ReviewProposal"
                                          OnSubmitBid="SubmitBid"
                                          ShowProposalActions="true" />
                            }
                        </div>
                    </div>

                    <!-- Submitted Column -->
                    <div class="pipeline-column submitted-column">
                        <div class="column-header">
                            <h3>Submitted</h3>
                            <span class="count-badge info">@submittedBids.Count</span>
                            <div class="column-value">@submittedBids.Sum(b => b.EstimatedValue).ToString("C0")</div>
                        </div>
                        <div class="bid-cards">
                            @foreach (var bid in submittedBids)
                            {
                                <BidJobCard BidJob="bid"
                                          OnTrackBidOpening="TrackBidOpening"
                                          OnRecordOutcome="RecordBidOutcome"
                                          OnFollowUp="FollowUpOnBid"
                                          ShowSubmittedActions="true" />
                            }
                        </div>
                    </div>

                    <!-- Won/Lost Column -->
                    <div class="pipeline-column outcome-column">
                        <div class="column-header">
                            <h3>Completed</h3>
                            <span class="count-badge">@completedBids.Count</span>
                            <div class="outcome-breakdown">
                                <div class="won-section">
                                    <span class="won-count">@wonBids</span>
                                    <span class="won-label">Won</span>
                                </div>
                                <div class="lost-section">
                                    <span class="lost-count">@lostBids</span>
                                    <span class="lost-label">Lost</span>
                                </div>
                            </div>
                        </div>
                        <div class="bid-cards">
                            @foreach (var bid in completedBids.Take(8)) <!-- Recent completions -->
                            {
                                <BidJobCard BidJob="bid"
                                          OnViewOutcome="ViewBidOutcome"
                                          OnLessonsLearned="DocumentLessonsLearned"
                                          OnDuplicateBid="DuplicateBid"
                                          Compact="true" />
                            }
                        </div>
                    </div>
                </div>

                <!-- Priority Alerts -->
                <div class="priority-alerts">
                    <div class="alerts-header">
                        <h3>Priority Alerts</h3>
                        <button class="btn btn-sm btn-secondary" @onclick="RefreshAlerts">
                            <i class="fas fa-sync"></i>
                        </button>
                    </div>
                    <div class="alert-items">
                        @if (priorityAlerts.Any())
                        {
                            @foreach (var alert in priorityAlerts.Take(5))
                            {
                                <div class="alert-item alert-@alert.Priority.ToLower()">
                                    <div class="alert-icon">
                                        <i class="fas fa-@(GetAlertIcon(alert.Type))"></i>
                                    </div>
                                    <div class="alert-content">
                                        <div class="alert-title">@alert.Title</div>
                                        <div class="alert-description">@alert.Description</div>
                                        <div class="alert-meta">
                                            <span class="alert-project">@alert.ProjectName</span>
                                            <span class="alert-time">@alert.CreatedTime.ToString("MM/dd HH:mm")</span>
                                        </div>
                                    </div>
                                    <div class="alert-actions">
                                        <button class="btn btn-sm btn-primary" @onclick="() => HandleAlert(alert.BidJobId)">
                                            Action
                                        </button>
                                        <button class="btn btn-sm btn-secondary" @onclick="() => DismissAlert(alert.Id)">
                                            Dismiss
                                        </button>
                                    </div>
                                </div>
                            }
                        }
                        else
                        {
                            <div class="no-alerts">
                                <i class="fas fa-check-circle text-success"></i>
                                <p>No priority alerts at this time</p>
                            </div>
                        }
                    </div>
                </div>
            </div>
        }
        else if (currentTab == "estimating")
        {
            <div class="estimating-center">
                <div class="estimating-header">
                    <h2>Cost Estimating Workbench</h2>
                    <p>Detailed cost estimation and pricing strategies for active bids</p>
                    <div class="estimating-controls">
                        <div class="estimate-filters">
                            <select @bind="estimateFilter" @onchange="FilterEstimates" class="form-control">
                                <option value="all">All Estimates</option>
                                <option value="in-progress">In Progress</option>
                                <option value="needs-review">Needs Review</option>
                                <option value="completed">Completed</option>
                            </select>
                        </div>
                        <button class="btn btn-primary" @onclick="CreateNewEstimate">
                            <i class="fas fa-plus"></i> New Estimate
                        </button>
                    </div>
                </div>

                <div class="estimating-workspace">
                    @if (activeEstimates.Any())
                    {
                        <div class="estimates-grid">
                            @foreach (var estimate in activeEstimates)
                            {
                                <div class="estimate-card">
                                    <div class="estimate-header">
                                        <div class="project-info">
                                            <h4>@estimate.ProjectName</h4>
                                            <div class="estimate-meta">
                                                <span class="bid-number">@estimate.BidJobNumber</span>
                                                <span class="customer">@estimate.CustomerName</span>
                                                <span class="due-date">Due: @estimate.BidDueDate.ToString("MM/dd/yyyy")</span>
                                            </div>
                                        </div>
                                        <div class="estimate-status">
                                            <span class="status-badge status-@estimate.Status.ToLower().Replace(" ", "-")">
                                                @estimate.Status
                                            </span>
                                            <div class="completion-percentage">
                                                @estimate.CompletionPercentage% Complete
                                            </div>
                                        </div>
                                    </div>

                                    <div class="estimate-summary">
                                        <div class="cost-breakdown">
                                            <div class="cost-row">
                                                <span class="cost-label">Labor:</span>
                                                <span class="cost-value">@estimate.LaborCost.ToString("C0")</span>
                                            </div>
                                            <div class="cost-row">
                                                <span class="cost-label">Equipment:</span>
                                                <span class="cost-value">@estimate.EquipmentCost.ToString("C0")</span>
                                            </div>
                                            <div class="cost-row">
                                                <span class="cost-label">Materials:</span>
                                                <span class="cost-value">@estimate.MaterialCost.ToString("C0")</span>
                                            </div>
                                            <div class="cost-row">
                                                <span class="cost-label">Subcontractors:</span>
                                                <span class="cost-value">@estimate.SubcontractorCost.ToString("C0")</span>
                                            </div>
                                            <div class="cost-row total-row">
                                                <span class="cost-label">Total Estimate:</span>
                                                <span class="cost-value">@estimate.TotalEstimate.ToString("C0")</span>
                                            </div>
                                        </div>

                                        <div class="estimate-progress">
                                            <div class="progress-bar">
                                                <div class="progress-fill" style="width: @(estimate.CompletionPercentage)%"></div>
                                            </div>
                                            <div class="progress-indicators">
                                                <div class="indicator @(estimate.LaborComplete ? "complete" : "incomplete")" title="Labor">L</div>
                                                <div class="indicator @(estimate.EquipmentComplete ? "complete" : "incomplete")" title="Equipment">E</div>
                                                <div class="indicator @(estimate.MaterialsComplete ? "complete" : "incomplete")" title="Materials">M</div>
                                                <div class="indicator @(estimate.SubsComplete ? "complete" : "incomplete")" title="Subcontractors">S</div>
                                                <div class="indicator @(estimate.OverheadComplete ? "complete" : "incomplete")" title="Overhead">O</div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="estimate-actions">
                                        <button class="btn btn-primary" @onclick="() => ContinueEstimate(estimate.BidJobId)">
                                            <i class="fas fa-calculator"></i> Continue
                                        </button>
                                        <button class="btn btn-secondary" @onclick="() => ReviewEstimate(estimate.BidJobId)">
                                            <i class="fas fa-eye"></i> Review
                                        </button>
                                        <button class="btn btn-info" @onclick="() => CompareEstimate(estimate.BidJobId)">
                                            <i class="fas fa-balance-scale"></i> Compare
                                        </button>
                                        <div class="dropdown">
                                            <button class="btn btn-outline-secondary btn-sm dropdown-toggle" data-bs-toggle="dropdown">
                                                <i class="fas fa-ellipsis-v"></i>
                                            </button>
                                            <ul class="dropdown-menu">
                                                <li><a class="dropdown-item" @onclick="() => DuplicateEstimate(estimate.BidJobId)">
                                                    <i class="fas fa-copy"></i> Duplicate
                                                </a></li>
                                                <li><a class="dropdown-item" @onclick="() => ExportEstimate(estimate.BidJobId)">
                                                    <i class="fas fa-file-export"></i> Export
                                                </a></li>
                                                <li><a class="dropdown-item" @onclick="() => ArchiveEstimate(estimate.BidJobId)">
                                                    <i class="fas fa-archive"></i> Archive
                                                </a></li>
                                            </ul>
                                        </div>
                                    </div>

                                    @if (estimate.HasAlerts)
                                    {
                                        <div class="estimate-alerts">
                                            @foreach (var alert in estimate.Alerts.Take(2))
                                            {
                                                <div class="mini-alert alert-@alert.Severity.ToLower()">
                                                    <i class="fas fa-exclamation-triangle"></i>
                                                    @alert.Message
                                                </div>
                                            }
                                        </div>
                                    }
                                </div>
                            }
                        </div>
                    }
                    else
                    {
                        <div class="empty-estimates">
                            <i class="fas fa-calculator fa-4x"></i>
                            <h3>No active estimates</h3>
                            <p>Create a new bid to start estimating project costs</p>
                            <button class="btn btn-primary btn-lg" @onclick="CreateBidJob">
                                <i class="fas fa-plus"></i> Create New Bid
                            </button>
                        </div>
                    }
                </div>
            </div>
        }
        else if (currentTab == "competitive")
        {
            <div class="competitive-analysis">
                <div class="competitive-header">
                    <h2>Competitive Intelligence Dashboard</h2>
                    <p>Analyze market position and develop winning strategies</p>
                </div>

                <div class="competitive-workspace">
                    @if (competitiveAnalyses.Any())
                    {
                        @foreach (var analysis in competitiveAnalyses)
                        {
                            <div class="competitive-card">
                                <div class="competitive-header">
                                    <div class="project-summary">
                                        <h4>@analysis.ProjectName</h4>
                                        <div class="analysis-meta">
                                            <span class="bid-number">@analysis.BidJobNumber</span>
                                            <span class="analysis-date">Analysis: @analysis.AnalysisDate.ToString("MM/dd/yyyy")</span>
                                            <span class="bid-count">@analysis.TotalBidders bidders</span>
                                        </div>
                                    </div>
                                    <div class="competitive-position">
                                        <div class="ranking">
                                            <span class="ranking-number">#{analysis.CompetitiveRanking}</span>
                                            <span class="ranking-label">Position</span>
                                        </div>
                                        <div class="win-probability">
                                            <div class="probability-circle">
                                                <span class="probability-value">@analysis.WinProbability.ToString("F0")%</span>
                                            </div>
                                            <span class="probability-label">Win Probability</span>
                                        </div>
                                    </div>
                                </div>

                                <div class="bid-comparison">
                                    <div class="comparison-chart">
                                        <div class="our-bid">
                                            <div class="bid-bar our-bar" style="height: @(GetBarHeight(analysis.OurEstimate, analysis.HighestCompetitorBid))%"></div>
                                            <div class="bid-label">Our Bid</div>
                                            <div class="bid-amount">@analysis.OurEstimate.ToString("C0")</div>
                                        </div>
                                        <div class="competitor-bids">
                                            <div class="low-bid">
                                                <div class="bid-bar low-bar" style="height: @(GetBarHeight(analysis.LowestCompetitorBid, analysis.HighestCompetitorBid))%"></div>
                                                <div class="bid-label">Low Bid</div>
                                                <div class="bid-amount">@analysis.LowestCompetitorBid.ToString("C0")</div>
                                            </div>
                                            <div class="avg-bid">
                                                <div class="bid-bar avg-bar" style="height: @(GetBarHeight(analysis.AverageCompetitorBid, analysis.HighestCompetitorBid))%"></div>
                                                <div class="bid-label">Average</div>
                                                <div class="bid-amount">@analysis.AverageCompetitorBid.ToString("C0")</div>
                                            </div>
                                            <div class="high-bid">
                                                <div class="bid-bar high-bar" style="height: 100%"></div>
                                                <div class="bid-label">High Bid</div>
                                                <div class="bid-amount">@analysis.HighestCompetitorBid.ToString("C0")</div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="competitor-details">
                                        <h5>Known Competitors</h5>
                                        @if (analysis.CompetitorBids.Any())
                                        {
                                            <div class="competitor-list">
                                                @foreach (var competitor in analysis.CompetitorBids)
                                                {
                                                    <div class="competitor-item">
                                                        <span class="competitor-name">@competitor.CompetitorName</span>
                                                        <span class="competitor-bid">@competitor.BidAmount.ToString("C0")</span>
                                                        <span class="reliability-badge reliability-@competitor.Reliability.ToLower()">
                                                            @competitor.Reliability
                                                        </span>
                                                    </div>
                                                }
                                            </div>
                                        }
                                        else
                                        {
                                            <p class="no-competitor-info">No competitor information available</p>
                                        }
                                    </div>
                                </div>

                                <div class="strategic-recommendations">
                                    <h5>Strategic Recommendations</h5>
                                    @if (analysis.Recommendations.Any())
                                    {
                                        <ul class="recommendation-list">
                                            @foreach (var recommendation in analysis.Recommendations.Take(3))
                                            {
                                                <li>@recommendation</li>
                                            }
                                        </ul>
                                        @if (analysis.Recommendations.Count > 3)
                                        {
                                            <button class="btn btn-sm btn-link" @onclick="() => ExpandRecommendations(analysis.BidJobId)">
                                                View all @analysis.Recommendations.Count recommendations
                                            </button>
                                        }
                                    }
                                    else
                                    {
                                        <p class="no-recommendations">No specific recommendations available</p>
                                    }
                                </div>

                                <div class="competitive-actions">
                                    <button class="btn btn-primary" @onclick="() => UpdateAnalysis(analysis.BidJobId)">
                                        <i class="fas fa-sync"></i> Update Analysis
                                    </button>
                                    <button class="btn btn-secondary" @onclick="() => AddCompetitorInfo(analysis.BidJobId)">
                                        <i class="fas fa-users"></i> Add Competitor
                                    </button>
                                    <button class="btn btn-info" @onclick="() => ViewMarketAnalysis(analysis.BidJobId)">
                                        <i class="fas fa-chart-area"></i> Market Analysis
                                    </button>
                                    <button class="btn btn-success" @onclick="() => FinalizeStrategy(analysis.BidJobId)">
                                        <i class="fas fa-chess-queen"></i> Finalize Strategy
                                    </button>
                                </div>
                            </div>
                        }
                    }
                    else
                    {
                        <div class="empty-competitive">
                            <i class="fas fa-chess fa-4x"></i>
                            <h3>No competitive analyses available</h3>
                            <p>Competitive analysis becomes available once bids reach the proposal stage</p>
                        </div>
                    }
                </div>
            </div>
        }
    </div>
</div>

<!-- Modals -->
<BidJobCreateModal @ref="bidJobCreateModal" OnCreated="HandleBidJobCreated" />
<EstimateWorkshopModal @ref="estimateWorkshopModal" OnEstimateUpdated="HandleEstimateUpdated" />
<ProposalGenerationModal @ref="proposalGenerationModal" OnProposalGenerated="HandleProposalGenerated" />
<CompetitiveAnalysisModal @ref="competitiveAnalysisModal" OnAnalysisUpdated="HandleAnalysisUpdated" />
<BidPerformanceModal @ref="bidPerformanceModal" />

@code {
    // SignalR connection for real-time bidding updates
    private HubConnection? hubConnection;

    // Data collections organized by pipeline stage
    private List<BidJobDto> allBidJobs = new();
    private List<BidJobDto> prospectingBids = new();
    private List<BidJobDto> estimatingBids = new();
    private List<BidJobDto> proposalPrepBids = new();
    private List<BidJobDto> submittedBids = new();
    private List<BidJobDto> completedBids = new();

    // Estimating workspace data
    private List<EstimateWorkbenchDto> activeEstimates = new();
    private List<CompetitiveAnalysisDto> competitiveAnalyses = new();
    private List<BidAlertDto> priorityAlerts = new();

    // State management
    private bool isLoading = false;
    private string currentTab = "pipeline";
    private string estimateFilter = "all";

    // KPI data
    private int activeBidsCount = 0;
    private decimal activeBidsValue = 0;
    private decimal winRate = 0;
    private int wonBids = 0;
    private int totalSubmittedBids = 0;
    private int backlogCount = 0;
    private decimal backlogValue = 0;
    private int pipelineCount = 0;
    private decimal pipelineValue = 0;

    // Component references
    private BidJobCreateModal bidJobCreateModal = null!;
    private EstimateWorkshopModal estimateWorkshopModal = null!;
    private ProposalGenerationModal proposalGenerationModal = null!;
    private CompetitiveAnalysisModal competitiveAnalysisModal = null!;
    private BidPerformanceModal bidPerformanceModal = null!;

    protected override async Task OnInitializedAsync()
    {
        await InitializeSignalR();
        await LoadData();
        await LoadKPIs();
        await LoadEstimatingData();
        await LoadCompetitiveData();
        await LoadAlerts();
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/bidding"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<BidJobDto>("BidJobCreated", async (bidJob) =>
        {
            await InvokeAsync(async () =>
            {
                await LoadData();
                await LoadKPIs();
                StateHasChanged();
            });
        });

        hubConnection.On<BidJobDto>("BidJobUpdated", async (bidJob) =>
        {
            await InvokeAsync(() =>
            {
                UpdateBidJobInCollections(bidJob);
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        hubConnection.On<BidAlertDto>("BidAlertCreated", async (alert) =>
        {
            await InvokeAsync(() =>
            {
                priorityAlerts.Insert(0, alert);
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        await hubConnection.StartAsync();
        await hubConnection.SendAsync("JoinGroup", "Bidding");
    }

    private async Task LoadData()
    {
        isLoading = true;
        StateHasChanged();

        try
        {
            var query = new GetBidJobsQuery
            {
                IncludeAll = true,
                PageSize = 1000
            };

            var result = await BidJobsService.GetBidJobsAsync(query);
            allBidJobs = result.Data;

            OrganizeBidsByStage();
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Failed to load bid jobs", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private void OrganizeBidsByStage()
    {
        prospectingBids = allBidJobs.Where(b => b.Status == "Prospecting" || b.Status == "Qualifying").ToList();
        estimatingBids = allBidJobs.Where(b => b.Status == "In Progress" || b.Status == "Estimating").ToList();
        proposalPrepBids = allBidJobs.Where(b => b.Status == "Proposal Generated" || b.Status == "Proposal Review").ToList();
        submittedBids = allBidJobs.Where(b => b.Status == "Submitted").ToList();
        completedBids = allBidJobs.Where(b => b.Status == "Won" || b.Status == "Lost" || b.Status == "Withdrawn")
            .OrderByDescending(b => b.CompletedDate ?? b.LastModifiedDate).ToList();
    }

    private async Task LoadKPIs()
    {
        try
        {
            var performance = await BidJobsService.GetBidPerformanceMetricsAsync(
                DateTime.Today.AddYears(-1), DateTime.Today);

            activeBidsCount = allBidJobs.Count(b => b.Status != "Won" && b.Status != "Lost" && b.Status != "Withdrawn");
            activeBidsValue = allBidJobs.Where(b => b.Status != "Won" && b.Status != "Lost" && b.Status != "Withdrawn")
                .Sum(b => b.EstimatedValue);
            winRate = performance.WinRate;
            wonBids = performance.WonBids;
            totalSubmittedBids = performance.SubmittedBids;
            backlogCount = allBidJobs.Count(b => b.Status == "Won");
            backlogValue = allBidJobs.Where(b => b.Status == "Won").Sum(b => b.EstimatedValue);
            pipelineCount = allBidJobs.Count(b => b.Status != "Won" && b.Status != "Lost" && b.Status != "Withdrawn");
            pipelineValue = allBidJobs.Where(b => b.Status != "Won" && b.Status != "Lost" && b.Status != "Withdrawn")
                .Sum(b => b.EstimatedValue);

            StateHasChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load bid KPIs: {ex.Message}");
        }
    }

    private async Task LoadEstimatingData()
    {
        try
        {
            // Load active estimates for the estimating workbench
            activeEstimates = await BidJobsService.GetActiveEstimatesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load estimating data: {ex.Message}");
        }
    }

    private async Task LoadCompetitiveData()
    {
        try
        {
            // Load competitive analyses for submitted bids
            var submittedBidIds = submittedBids.Select(b => b.BidJobId).ToList();
            competitiveAnalyses = new List<CompetitiveAnalysisDto>();

            foreach (var bidId in submittedBidIds)
            {
                try
                {
                    var analysis = await CompetitiveService.AnalyzeCompetitivePositionAsync(bidId);
                    competitiveAnalyses.Add(analysis);
                }
                catch
                {
                    // Skip bids without competitive data
                    continue;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load competitive data: {ex.Message}");
        }
    }

    private async Task LoadAlerts()
    {
        try
        {
            priorityAlerts = await BidJobsService.GetPriorityAlertsAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load alerts: {ex.Message}");
        }
    }

    // Event handlers and helper methods
    private void SetCurrentTab(string tab)
    {
        currentTab = tab;
    }

    private void CreateBidJob()
    {
        bidJobCreateModal.Show();
    }

    private async Task HandleBidJobCreated(BidJobDto bidJob)
    {
        await LoadData();
        await LoadKPIs();
        await JS.InvokeVoidAsync("showToast", "success", "Bid Job Created",
            $"Bid job {bidJob.BidJobNumber} for '{bidJob.ProjectName}' created successfully");
    }

    private void StartEstimating(Guid bidJobId)
    {
        estimateWorkshopModal.Show(bidJobId);
    }

    private async Task HandleEstimateUpdated(EstimateUpdatedEventArgs args)
    {
        await LoadData();
        await LoadEstimatingData();
        await JS.InvokeVoidAsync("showToast", "success", "Estimate Updated",
            $"Estimate for {args.ProjectName} updated - Total: {args.TotalEstimate:C}");
    }

    private string GetAlertIcon(string alertType)
    {
        return alertType.ToLower() switch
        {
            "due-date" => "calendar-exclamation",
            "competitor" => "users",
            "estimate" => "calculator",
            "proposal" => "file-contract",
            _ => "exclamation-triangle"
        };
    }

    private int GetBarHeight(decimal amount, decimal maxAmount)
    {
        if (maxAmount == 0) return 0;
        return (int)((amount / maxAmount) * 100);
    }

    private void UpdateBidJobInCollections(BidJobDto bidJob)
    {
        // Remove from all collections first
        prospectingBids.RemoveAll(b => b.BidJobId == bidJob.BidJobId);
        estimatingBids.RemoveAll(b => b.BidJobId == bidJob.BidJobId);
        proposalPrepBids.RemoveAll(b => b.BidJobId == bidJob.BidJobId);
        submittedBids.RemoveAll(b => b.BidJobId == bidJob.BidJobId);
        completedBids.RemoveAll(b => b.BidJobId == bidJob.BidJobId);

        // Add to appropriate collection based on status
        switch (bidJob.Status)
        {
            case "Prospecting":
            case "Qualifying":
                prospectingBids.Add(bidJob);
                break;
            case "In Progress":
            case "Estimating":
                estimatingBids.Add(bidJob);
                break;
            case "Proposal Generated":
            case "Proposal Review":
                proposalPrepBids.Add(bidJob);
                break;
            case "Submitted":
                submittedBids.Add(bidJob);
                break;
            case "Won":
            case "Lost":
            case "Withdrawn":
                completedBids.Insert(0, bidJob); // Add to beginning for recent completions
                break;
        }
    }

    private async Task RefreshData()
    {
        await LoadData();
        await LoadKPIs();
        await LoadEstimatingData();
        await LoadCompetitiveData();
        await LoadAlerts();
    }

    // Cleanup
    public async ValueTask DisposeAsync()
    {
        if (hubConnection != null)
        {
            await hubConnection.SendAsync("LeaveGroup", "Bidding");
            await hubConnection.DisposeAsync();
        }
    }
}
```

---

## Phase 4: Testing & Validation (Days 10-12)

### Critical BidJobs Testing Scenarios

```csharp
[TestFixture]
public class BidJobsModuleTests
{
    [Test]
    public async Task EstimateCalculation_ComplexProject_AccurateResults()
    {
        // Test scenario: Multi-phase project with labor, equipment, materials, subs
        // Expected: Accurate totals with proper overhead, profit, and contingency calculations
    }

    [Test]
    public async Task CompetitiveAnalysis_MultipleBidders_CorrectRanking()
    {
        // Test scenario: 5 bidders with varying bid amounts
        // Expected: Correct competitive ranking and win probability calculation
    }

    [Test]
    public async Task ProposalGeneration_CustomTerms_ProducesDocument()
    {
        // Test scenario: Proposal with custom terms and pricing
        // Expected: PDF generated with all specified content and formatting
    }

    [Test]
    public async Task BidTracking_StatusProgression_ValidWorkflow()
    {
        // Test scenario: Bid progressing through all stages
        // Expected: Valid status transitions and proper notifications
    }

    [Test]
    public async Task WinLossAnalysis_HistoricalData_AccurateMetrics()
    {
        // Test scenario: Analysis of 50 historical bids
        // Expected: Correct win rate, average bid size, and cycle time calculations
    }
}
```

---

## Migration Success Criteria

### Technical Success Metrics
- ✅ **Estimate Accuracy**: Cost calculations within 2% of manual verification
- ✅ **Proposal Generation**: PDF proposals generated within 30 seconds
- ✅ **Competitive Analysis**: Win probability calculations within 5% of historical accuracy
- ✅ **Performance Analytics**: Reporting metrics calculated in real-time
- ✅ **Resource Planning**: Equipment and labor availability checked accurately

### Business Success Metrics
- ✅ **Bid Cycle Time**: 25% reduction in time from opportunity to submission
- ✅ **Win Rate Improvement**: 10% improvement in win rate through better analysis
- ✅ **Estimating Efficiency**: 40% faster estimate preparation through modern tools
- ✅ **Competitive Intelligence**: Better market positioning through systematic analysis
- ✅ **Proposal Quality**: Professional proposals with consistent formatting and content

### Strategic Success Metrics
- ✅ **Pipeline Visibility**: Real-time visibility into all bid opportunities
- ✅ **Resource Optimization**: Better allocation of estimating and proposal resources
- ✅ **Market Intelligence**: Systematic competitive tracking and analysis
- ✅ **Performance Analytics**: Data-driven bid strategy improvements
- ✅ **Team Collaboration**: Improved coordination between estimating and business development

---

## Risk Assessment & Mitigation

### Critical Risk Areas

#### 1. Estimate Accuracy (CRITICAL)
- **Risk**: Calculation errors leading to unprofitable bids or lost opportunities
- **Mitigation**:
  - Side-by-side validation of all calculation formulas
  - Comprehensive unit testing of cost calculation logic
  - Historical estimate comparison and validation
  - Multiple review checkpoints in estimate workflow

#### 2. Competitive Data Security (HIGH)
- **Risk**: Unauthorized access to sensitive competitive intelligence
- **Mitigation**:
  - Role-based access controls for competitive data
  - Encrypted storage of competitor information
  - Audit logging for all competitive data access
  - Regular security reviews and access audits

#### 3. Proposal Generation Reliability (HIGH)
- **Risk**: Proposal generation failures during critical bid deadlines
- **Mitigation**:
  - Redundant document generation systems
  - Template validation and testing procedures
  - Manual fallback procedures for critical deadlines
  - Real-time monitoring of proposal generation services

#### 4. Historical Data Migration (MEDIUM)
- **Risk**: Loss of historical bid performance data
- **Mitigation**:
  - Complete data backup before migration
  - Gradual migration with validation at each step
  - Parallel systems during transition period
  - Historical reporting verification post-migration

### Rollback Procedures
1. **Estimate Rollback**: Ability to revert to previous estimate versions
2. **Proposal Regeneration**: Tools to recreate proposals if generation fails
3. **Competitive Data Restore**: Backup and restore procedures for intelligence data
4. **Status Reset**: Emergency procedures to reset bid statuses if needed

---

**BidJobs Module Migration Status**: Ready for Implementation
**Estimated Timeline**: 12 days intensive development
**Business Impact**: HIGH - Strategic business development capabilities
**Success Probability**: HIGH - Proven estimation algorithms and document generation patterns