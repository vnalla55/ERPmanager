# Accounts Receivable (AR) Module Migration Plan

**Generated**: 2025-09-25 23:30:00
**Migration Strategist**: Instance 5
**Module**: Accounts Receivable System (AR)
**Business Criticality**: CRITICAL - Customer Billing & Cash Collection Operations

---

## Module Overview

The Accounts Receivable module is the revenue collection engine of SoloManager, processing customer invoices, payment collections, and credit management. This system handles the complete customer billing lifecycle from job completion through payment collection, managing millions in annual receivables.

### Current State Analysis

#### Controllers
- **InvoiceController.cs** (3,800+ lines) - Comprehensive customer invoicing system
- **CustomerController.cs** - Customer profile and credit management
- **PaymentController.cs** - Payment processing and application
- **CustomerStatementController.cs** - Monthly statement generation and delivery
- **CreditMemoController.cs** - Credit adjustments and dispute resolution
- **CollectionsController.cs** - Overdue account management and follow-up

#### Business Logic Complexity
- **Progressive invoicing** - Job-based billing with progress billing capabilities
- **Multi-project customer management** - Consolidated billing and payment application
- **Credit limit enforcement** - Real-time credit checking and hold management
- **Payment allocation** - Complex payment application across multiple invoices
- **Aging analysis** - Automated aging buckets and collection workflows
- **QuickBooks integration** - Real-time customer and invoice synchronization
- **Automated billing** - Scheduled invoice generation and delivery

#### Data Model
- **CustomerInvoice** (48 properties) - Core billing entity with complex calculations
- **InvoiceLineItem** - Detailed billing line items with project associations
- **CustomerPayment** - Payment transactions and allocation records
- **CustomerStatement** - Monthly statement generation and history
- **CreditMemo** - Credit adjustments and dispute tracking
- **CustomerCredit** - Credit limit and terms management
- **AgingBucket** - Automated aging analysis and reporting

---

## Migration Strategy: **Revenue Management Architecture**

### Phase 1: Core Billing Engine (Days 1-4)

```csharp
// Comprehensive AR service with revenue cycle management
public interface IAccountsReceivableService
{
    Task<CustomerInvoiceDto> CreateInvoiceAsync(CreateCustomerInvoiceCommand command);
    Task<CustomerInvoiceDto> GenerateProgressBillAsync(GenerateProgressBillCommand command);
    Task<PaymentDto> ProcessPaymentAsync(ProcessCustomerPaymentCommand command);
    Task<CreditMemoDto> CreateCreditMemoAsync(CreateCreditMemoCommand command);
    Task<CustomerStatementDto> GenerateStatementAsync(Guid customerId, DateTime statementDate);
    Task<PagedResult<CustomerInvoiceDto>> GetCustomerInvoicesAsync(GetCustomerInvoicesQuery query);
    Task<AgingReportDto> GenerateAgingReportAsync(DateTime asOfDate);
    Task<List<CollectionItemDto>> GetCollectionItemsAsync(CollectionPriorityLevel priority);
    Task<CustomerCreditDto> UpdateCreditLimitAsync(UpdateCreditLimitCommand command);
}

public class AccountsReceivableService : IAccountsReceivableService
{
    private readonly RogueDbContext _context;
    private readonly IJobTicketService _jobTicketService;
    private readonly ICustomerService _customerService;
    private readonly ICreditCheckService _creditService;
    private readonly IQuickBooksService _quickBooksService;
    private readonly IEmailService _emailService;
    private readonly IPdfGenerationService _pdfService;
    private readonly IHubContext<FinanceHub> _hubContext;
    private readonly IMapper _mapper;
    private readonly ILogger<AccountsReceivableService> _logger;

    public async Task<CustomerInvoiceDto> CreateInvoiceAsync(CreateCustomerInvoiceCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Validate customer and credit status
            var customer = await _context.Customers
                .Include(c => c.CustomerCredit)
                .FirstOrDefaultAsync(c => c.CustomerId == command.CustomerId);

            if (customer == null)
                throw new ValidationException($"Customer {command.CustomerId} not found");

            if (customer.Status != "Active")
                throw new ValidationException($"Cannot invoice inactive customer: {customer.CustomerName}");

            // Check credit hold status
            await _creditService.ValidateCustomerCreditAsync(customer.CustomerId, command.InvoiceAmount);

            // Generate invoice number
            var invoiceNumber = await GenerateInvoiceNumberAsync();

            // Create customer invoice
            var customerInvoice = new CustomerInvoice
            {
                InvoiceId = Guid.NewGuid(),
                InvoiceNumber = invoiceNumber,
                CustomerId = command.CustomerId,
                InvoiceDate = command.InvoiceDate,
                DueDate = CalculateDueDate(command.InvoiceDate, customer.PaymentTerms),
                ProjectId = command.ProjectId,
                JobTicketId = command.JobTicketId,
                Description = command.Description,
                SubtotalAmount = 0, // Will be calculated from line items
                TaxAmount = command.TaxAmount,
                DiscountAmount = command.DiscountAmount,
                TotalAmount = 0, // Will be calculated
                Status = "Draft",
                PaymentStatus = "Unpaid",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy,
                PaymentTerms = customer.PaymentTerms,
                BillingAddressId = command.BillingAddressId
            };

            _context.CustomerInvoices.Add(customerInvoice);

            // Add invoice line items
            decimal calculatedSubtotal = 0;
            foreach (var item in command.LineItems)
            {
                var lineItem = new InvoiceLineItem
                {
                    Id = 0, // EF will generate
                    InvoiceId = customerInvoice.InvoiceId,
                    ItemType = item.ItemType, // Labor, Equipment, Material, Service
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    ExtendedPrice = item.Quantity * item.UnitPrice,
                    ProjectId = command.ProjectId,
                    JobTicketId = item.JobTicketId,
                    AssetId = item.AssetId,
                    EmployeeId = item.EmployeeId,
                    CostCode = item.CostCode,
                    TaxExempt = item.TaxExempt,
                    ServiceDate = item.ServiceDate
                };

                calculatedSubtotal += lineItem.ExtendedPrice;
                _context.InvoiceLineItems.Add(lineItem);
            }

            // Calculate invoice totals
            customerInvoice.SubtotalAmount = calculatedSubtotal;
            customerInvoice.TotalAmount = calculatedSubtotal + command.TaxAmount - command.DiscountAmount;

            // Update customer credit utilization
            await UpdateCustomerCreditUtilizationAsync(customer.CustomerId, customerInvoice.TotalAmount);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = _mapper.Map<CustomerInvoiceDto>(customerInvoice);

            // Real-time notification
            await _hubContext.Clients.Group("AccountsReceivable")
                .SendAsync("InvoiceCreated", result);

            // Sync with QuickBooks asynchronously
            _ = Task.Run(async () =>
            {
                try
                {
                    await _quickBooksService.SyncCustomerInvoiceAsync(customerInvoice.InvoiceId);
                    _logger.LogInformation("Invoice {InvoiceNumber} synced to QuickBooks successfully",
                        customerInvoice.InvoiceNumber);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to sync invoice {InvoiceNumber} to QuickBooks",
                        customerInvoice.InvoiceNumber);
                }
            });

            _logger.LogInformation("Customer invoice {InvoiceNumber} created for {CustomerName} - Amount: {Amount:C}",
                customerInvoice.InvoiceNumber, customer.CustomerName, customerInvoice.TotalAmount);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<CustomerInvoiceDto> GenerateProgressBillAsync(GenerateProgressBillCommand command)
    {
        var project = await _context.Projects
            .Include(p => p.Customer)
            .Include(p => p.JobTickets.Where(jt => jt.Status == "Completed" && !jt.Invoiced))
            .FirstOrDefaultAsync(p => p.ProjectId == command.ProjectId);

        if (project == null)
            throw new NotFoundException($"Project {command.ProjectId} not found");

        // Calculate billable amounts from completed job tickets
        var completedJobTickets = project.JobTickets.Where(jt => jt.Status == "Completed" && !jt.Invoiced).ToList();

        if (!completedJobTickets.Any())
            throw new ValidationException("No completed, unbilled job tickets found for this project");

        // Group billable items by type
        var laborItems = new List<CreateInvoiceLineItemDto>();
        var equipmentItems = new List<CreateInvoiceLineItemDto>();
        var materialItems = new List<CreateInvoiceLineItemDto>();
        var serviceItems = new List<CreateInvoiceLineItemDto>();

        foreach (var jobTicket in completedJobTickets)
        {
            // Get job ticket details
            var jobTicketDetails = await _jobTicketService.GetJobTicketDetailsAsync(jobTicket.JobTicketId);

            // Labor charges
            if (jobTicketDetails.LaborAmount > 0)
            {
                laborItems.Add(new CreateInvoiceLineItemDto
                {
                    ItemType = "Labor",
                    Description = $"Labor - {jobTicket.Description} ({jobTicket.WorkDate:MM/dd/yyyy})",
                    Quantity = jobTicketDetails.TotalLaborHours,
                    UnitPrice = jobTicketDetails.LaborAmount / jobTicketDetails.TotalLaborHours,
                    JobTicketId = jobTicket.JobTicketId,
                    ServiceDate = jobTicket.WorkDate,
                    CostCode = jobTicket.CostCode
                });
            }

            // Equipment charges
            if (jobTicketDetails.EquipmentAmount > 0)
            {
                equipmentItems.Add(new CreateInvoiceLineItemDto
                {
                    ItemType = "Equipment",
                    Description = $"Equipment - {jobTicket.Description} ({jobTicket.WorkDate:MM/dd/yyyy})",
                    Quantity = jobTicketDetails.TotalEquipmentHours,
                    UnitPrice = jobTicketDetails.EquipmentAmount / jobTicketDetails.TotalEquipmentHours,
                    JobTicketId = jobTicket.JobTicketId,
                    ServiceDate = jobTicket.WorkDate,
                    CostCode = jobTicket.CostCode
                });
            }

            // Material charges
            if (jobTicketDetails.MaterialAmount > 0)
            {
                materialItems.Add(new CreateInvoiceLineItemDto
                {
                    ItemType = "Materials",
                    Description = $"Materials - {jobTicket.Description} ({jobTicket.WorkDate:MM/dd/yyyy})",
                    Quantity = 1,
                    UnitPrice = jobTicketDetails.MaterialAmount,
                    JobTicketId = jobTicket.JobTicketId,
                    ServiceDate = jobTicket.WorkDate,
                    CostCode = jobTicket.CostCode
                });
            }
        }

        // Combine all line items
        var allLineItems = laborItems.Concat(equipmentItems).Concat(materialItems).Concat(serviceItems).ToList();

        // Calculate tax
        var subtotal = allLineItems.Sum(item => item.Quantity * item.UnitPrice);
        var taxAmount = await CalculateTaxAmountAsync(project.CustomerId, subtotal, command.TaxExempt);

        // Create invoice
        var createCommand = new CreateCustomerInvoiceCommand
        {
            CustomerId = project.CustomerId,
            ProjectId = command.ProjectId,
            InvoiceDate = command.BillingDate,
            Description = $"Progress Billing - {project.ProjectName}",
            LineItems = allLineItems,
            TaxAmount = taxAmount,
            DiscountAmount = command.DiscountAmount,
            CreatedBy = command.CreatedBy
        };

        var invoice = await CreateInvoiceAsync(createCommand);

        // Mark job tickets as invoiced
        foreach (var jobTicket in completedJobTickets)
        {
            jobTicket.Invoiced = true;
            jobTicket.InvoiceId = invoice.InvoiceId;
            jobTicket.InvoicedDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Progress bill {InvoiceNumber} generated for project {ProjectName} with {JobTicketCount} job tickets",
            invoice.InvoiceNumber, project.ProjectName, completedJobTickets.Count);

        return invoice;
    }

    public async Task<PaymentDto> ProcessPaymentAsync(ProcessCustomerPaymentCommand command)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == command.CustomerId);

            if (customer == null)
                throw new NotFoundException($"Customer {command.CustomerId} not found");

            // Create customer payment record
            var customerPayment = new CustomerPayment
            {
                PaymentId = Guid.NewGuid(),
                CustomerId = command.CustomerId,
                PaymentAmount = command.PaymentAmount,
                PaymentDate = command.PaymentDate,
                PaymentMethod = command.PaymentMethod,
                CheckNumber = command.CheckNumber,
                ReferenceNumber = command.ReferenceNumber,
                DepositDate = command.DepositDate,
                BankAccountId = command.BankAccountId,
                Notes = command.Notes,
                Status = "Unapplied",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = command.CreatedBy
            };

            _context.CustomerPayments.Add(customerPayment);

            // Apply payment to invoices if specified
            decimal remainingPayment = command.PaymentAmount;

            if (command.InvoiceAllocations?.Any() == true)
            {
                foreach (var allocation in command.InvoiceAllocations)
                {
                    if (remainingPayment <= 0) break;

                    var invoice = await _context.CustomerInvoices
                        .FirstOrDefaultAsync(ci => ci.InvoiceId == allocation.InvoiceId);

                    if (invoice == null) continue;

                    var allocationAmount = Math.Min(allocation.AllocationAmount, remainingPayment);
                    var currentBalance = invoice.TotalAmount - (invoice.PaidAmount ?? 0);
                    var actualAllocation = Math.Min(allocationAmount, currentBalance);

                    if (actualAllocation > 0)
                    {
                        // Create payment allocation record
                        var paymentAllocation = new PaymentAllocation
                        {
                            Id = Guid.NewGuid(),
                            PaymentId = customerPayment.PaymentId,
                            InvoiceId = allocation.InvoiceId,
                            AllocationAmount = actualAllocation,
                            AllocationDate = command.PaymentDate,
                            CreatedDate = DateTime.UtcNow
                        };

                        _context.PaymentAllocations.Add(paymentAllocation);

                        // Update invoice paid amount
                        invoice.PaidAmount = (invoice.PaidAmount ?? 0) + actualAllocation;

                        // Update invoice payment status
                        var newBalance = invoice.TotalAmount - invoice.PaidAmount.Value;
                        if (newBalance <= 0.01m) // Allow for penny rounding differences
                        {
                            invoice.PaymentStatus = "Paid";
                            invoice.PaidDate = command.PaymentDate;
                        }
                        else
                        {
                            invoice.PaymentStatus = "Partial";
                        }

                        remainingPayment -= actualAllocation;
                    }
                }

                customerPayment.Status = remainingPayment <= 0.01m ? "Applied" : "Partially Applied";
                customerPayment.UnappliedAmount = remainingPayment;
            }
            else
            {
                // Auto-apply to oldest invoices first
                var unpaidInvoices = await _context.CustomerInvoices
                    .Where(ci => ci.CustomerId == command.CustomerId &&
                                ci.PaymentStatus != "Paid")
                    .OrderBy(ci => ci.DueDate)
                    .ThenBy(ci => ci.InvoiceDate)
                    .ToListAsync();

                foreach (var invoice in unpaidInvoices)
                {
                    if (remainingPayment <= 0) break;

                    var currentBalance = invoice.TotalAmount - (invoice.PaidAmount ?? 0);
                    var allocationAmount = Math.Min(remainingPayment, currentBalance);

                    if (allocationAmount > 0)
                    {
                        var paymentAllocation = new PaymentAllocation
                        {
                            Id = Guid.NewGuid(),
                            PaymentId = customerPayment.PaymentId,
                            InvoiceId = invoice.InvoiceId,
                            AllocationAmount = allocationAmount,
                            AllocationDate = command.PaymentDate,
                            CreatedDate = DateTime.UtcNow
                        };

                        _context.PaymentAllocations.Add(paymentAllocation);

                        invoice.PaidAmount = (invoice.PaidAmount ?? 0) + allocationAmount;

                        var newBalance = invoice.TotalAmount - invoice.PaidAmount.Value;
                        if (newBalance <= 0.01m)
                        {
                            invoice.PaymentStatus = "Paid";
                            invoice.PaidDate = command.PaymentDate;
                        }
                        else
                        {
                            invoice.PaymentStatus = "Partial";
                        }

                        remainingPayment -= allocationAmount;
                    }
                }

                customerPayment.Status = remainingPayment <= 0.01m ? "Applied" : "Partially Applied";
                customerPayment.UnappliedAmount = remainingPayment;
            }

            // Update customer credit utilization
            await UpdateCustomerCreditUtilizationAsync(customer.CustomerId, -command.PaymentAmount);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var result = _mapper.Map<PaymentDto>(customerPayment);

            // Real-time notification
            await _hubContext.Clients.Group("AccountsReceivable")
                .SendAsync("PaymentProcessed", result);

            // Sync with QuickBooks
            _ = Task.Run(async () =>
            {
                try
                {
                    await _quickBooksService.SyncCustomerPaymentAsync(customerPayment.PaymentId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to sync payment {PaymentId} to QuickBooks",
                        customerPayment.PaymentId);
                }
            });

            _logger.LogInformation("Customer payment processed: {PaymentAmount:C} from {CustomerName} - {Status}",
                command.PaymentAmount, customer.CustomerName, customerPayment.Status);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<AgingReportDto> GenerateAgingReportAsync(DateTime asOfDate)
    {
        var unpaidInvoices = await _context.CustomerInvoices
            .Where(ci => ci.PaymentStatus != "Paid" &&
                        ci.InvoiceDate <= asOfDate)
            .Include(ci => ci.Customer)
            .ToListAsync();

        var agingBuckets = new List<AgingBucketDto>();

        // Group customers and calculate aging
        var customerGroups = unpaidInvoices.GroupBy(ci => new { ci.CustomerId, ci.Customer.CustomerName });

        foreach (var customerGroup in customerGroups)
        {
            var current = 0m;
            var days30 = 0m;
            var days60 = 0m;
            var days90 = 0m;
            var daysOver90 = 0m;

            foreach (var invoice in customerGroup)
            {
                var balance = invoice.TotalAmount - (invoice.PaidAmount ?? 0);
                var daysPastDue = (asOfDate - invoice.DueDate).Days;

                if (daysPastDue <= 0)
                    current += balance;
                else if (daysPastDue <= 30)
                    days30 += balance;
                else if (daysPastDue <= 60)
                    days60 += balance;
                else if (daysPastDue <= 90)
                    days90 += balance;
                else
                    daysOver90 += balance;
            }

            var totalBalance = current + days30 + days60 + days90 + daysOver90;

            if (totalBalance > 0)
            {
                agingBuckets.Add(new AgingBucketDto
                {
                    CustomerId = customerGroup.Key.CustomerId,
                    CustomerName = customerGroup.Key.CustomerName,
                    CurrentAmount = current,
                    Days30Amount = days30,
                    Days60Amount = days60,
                    Days90Amount = days90,
                    Over90Amount = daysOver90,
                    TotalAmount = totalBalance,
                    InvoiceCount = customerGroup.Count(),
                    OldestInvoiceDate = customerGroup.Min(i => i.InvoiceDate),
                    LastPaymentDate = customerGroup.Max(i => i.Customer.LastPaymentDate)
                });
            }
        }

        var agingReport = new AgingReportDto
        {
            AsOfDate = asOfDate,
            GeneratedDate = DateTime.UtcNow,
            CustomerBuckets = agingBuckets.OrderByDescending(ab => ab.TotalAmount).ToList(),
            TotalCurrent = agingBuckets.Sum(ab => ab.CurrentAmount),
            Total30Days = agingBuckets.Sum(ab => ab.Days30Amount),
            Total60Days = agingBuckets.Sum(ab => ab.Days60Amount),
            Total90Days = agingBuckets.Sum(ab => ab.Days90Amount),
            TotalOver90 = agingBuckets.Sum(ab => ab.Over90Amount),
            GrandTotal = agingBuckets.Sum(ab => ab.TotalAmount),
            CustomerCount = agingBuckets.Count
        };

        return agingReport;
    }

    public async Task<List<CollectionItemDto>> GetCollectionItemsAsync(CollectionPriorityLevel priority)
    {
        var cutoffDate = DateTime.Today.AddDays(-30); // Base cutoff for collections

        var query = _context.CustomerInvoices
            .Where(ci => ci.PaymentStatus != "Paid" &&
                        ci.DueDate < DateTime.Today)
            .Include(ci => ci.Customer)
            .AsQueryable();

        // Apply priority filtering
        switch (priority)
        {
            case CollectionPriorityLevel.High:
                query = query.Where(ci => ci.DueDate < DateTime.Today.AddDays(-60) ||
                                         ci.TotalAmount > 10000);
                break;
            case CollectionPriorityLevel.Medium:
                query = query.Where(ci => ci.DueDate < DateTime.Today.AddDays(-30) &&
                                         ci.DueDate >= DateTime.Today.AddDays(-60));
                break;
            case CollectionPriorityLevel.Low:
                query = query.Where(ci => ci.DueDate < DateTime.Today &&
                                         ci.DueDate >= DateTime.Today.AddDays(-30));
                break;
        }

        var overdueInvoices = await query.ToListAsync();

        var collectionItems = new List<CollectionItemDto>();

        var customerGroups = overdueInvoices.GroupBy(ci => new { ci.CustomerId, ci.Customer });

        foreach (var customerGroup in customerGroups)
        {
            var customer = customerGroup.Key.Customer;
            var invoices = customerGroup.ToList();
            var totalOwed = invoices.Sum(i => i.TotalAmount - (i.PaidAmount ?? 0));
            var oldestInvoice = invoices.OrderBy(i => i.DueDate).First();
            var daysPastDue = (DateTime.Today - oldestInvoice.DueDate).Days;

            // Calculate collection priority score
            var priorityScore = CalculateCollectionPriorityScore(totalOwed, daysPastDue, customer.PaymentHistory);

            collectionItems.Add(new CollectionItemDto
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                TotalAmountDue = totalOwed,
                OldestInvoiceDate = oldestInvoice.InvoiceDate,
                DaysPastDue = daysPastDue,
                InvoiceCount = invoices.Count,
                PriorityScore = priorityScore,
                Priority = priority,
                LastContactDate = customer.LastContactDate,
                ContactMethod = customer.PreferredContactMethod,
                Phone = customer.Phone,
                Email = customer.Email,
                CollectionNotes = customer.CollectionNotes,
                CreditHold = customer.CreditHold
            });
        }

        return collectionItems
            .OrderByDescending(ci => ci.PriorityScore)
            .ThenByDescending(ci => ci.TotalAmountDue)
            .ToList();
    }

    private DateTime CalculateDueDate(DateTime invoiceDate, string paymentTerms)
    {
        return paymentTerms?.ToUpper() switch
        {
            "NET 10" => invoiceDate.AddDays(10),
            "NET 15" => invoiceDate.AddDays(15),
            "NET 30" => invoiceDate.AddDays(30),
            "NET 60" => invoiceDate.AddDays(60),
            "COD" => invoiceDate,
            _ => invoiceDate.AddDays(30) // Default to NET 30
        };
    }

    private async Task<string> GenerateInvoiceNumberAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"INV{year}";

        var lastInvoice = await _context.CustomerInvoices
            .Where(ci => ci.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(ci => ci.InvoiceNumber)
            .FirstOrDefaultAsync();

        if (lastInvoice == null)
        {
            return $"{prefix}-001";
        }

        var lastNumber = int.Parse(lastInvoice.InvoiceNumber.Split('-')[1]);
        return $"{prefix}-{(lastNumber + 1):D3}";
    }

    private async Task<decimal> CalculateTaxAmountAsync(long customerId, decimal subtotal, bool taxExempt)
    {
        if (taxExempt) return 0;

        var customer = await _context.Customers
            .Include(c => c.TaxSettings)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        var taxRate = customer?.TaxSettings?.TaxRate ?? 8.25m; // Default tax rate
        return subtotal * (taxRate / 100);
    }

    private async Task UpdateCustomerCreditUtilizationAsync(long customerId, decimal amount)
    {
        var customerCredit = await _context.CustomerCredits
            .FirstOrDefaultAsync(cc => cc.CustomerId == customerId);

        if (customerCredit != null)
        {
            customerCredit.CurrentBalance += amount;
            customerCredit.AvailableCredit = customerCredit.CreditLimit - customerCredit.CurrentBalance;
            customerCredit.LastUpdated = DateTime.UtcNow;
        }
    }

    private int CalculateCollectionPriorityScore(decimal amount, int daysPastDue, string paymentHistory)
    {
        var score = 0;

        // Amount scoring
        if (amount > 50000) score += 50;
        else if (amount > 25000) score += 35;
        else if (amount > 10000) score += 25;
        else if (amount > 5000) score += 15;
        else score += 10;

        // Days past due scoring
        if (daysPastDue > 90) score += 40;
        else if (daysPastDue > 60) score += 30;
        else if (daysPastDue > 30) score += 20;
        else score += 10;

        // Payment history modifier
        switch (paymentHistory?.ToUpper())
        {
            case "EXCELLENT":
                score = (int)(score * 0.8); // Reduce priority for good payers
                break;
            case "POOR":
                score = (int)(score * 1.3); // Increase priority for poor payers
                break;
            case "DELINQUENT":
                score = (int)(score * 1.5); // High priority for delinquent accounts
                break;
        }

        return Math.Min(score, 100); // Cap at 100
    }
}
```

### Phase 2: Customer Credit Management (Days 5-6)

```csharp
// Comprehensive credit management service
public interface ICreditCheckService
{
    Task ValidateCustomerCreditAsync(long customerId, decimal transactionAmount);
    Task<CustomerCreditDto> UpdateCreditLimitAsync(UpdateCreditLimitCommand command);
    Task<CreditHoldDto> PlaceOnCreditHoldAsync(PlaceCreditHoldCommand command);
    Task<CreditHoldDto> RemoveFromCreditHoldAsync(RemoveCreditHoldCommand command);
    Task<List<CustomerCreditSummaryDto>> GetCustomerCreditSummariesAsync();
    Task<CreditReportDto> GenerateCreditReportAsync(long customerId);
}

public class CreditCheckService : ICreditCheckService
{
    private readonly RogueDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly ILogger<CreditCheckService> _logger;

    public async Task ValidateCustomerCreditAsync(long customerId, decimal transactionAmount)
    {
        var customerCredit = await _context.CustomerCredits
            .Include(cc => cc.Customer)
            .FirstOrDefaultAsync(cc => cc.CustomerId == customerId);

        if (customerCredit == null)
        {
            // Create default credit record for new customers
            customerCredit = new CustomerCredit
            {
                CustomerId = customerId,
                CreditLimit = 10000, // Default $10K limit
                CurrentBalance = 0,
                AvailableCredit = 10000,
                PaymentTerms = "NET 30",
                CreditHold = false,
                CreatedDate = DateTime.UtcNow
            };

            _context.CustomerCredits.Add(customerCredit);
            await _context.SaveChangesAsync();
        }

        // Check credit hold status
        if (customerCredit.CreditHold)
        {
            throw new CreditHoldException($"Customer {customerCredit.Customer?.CustomerName} is on credit hold. Cannot process transaction.");
        }

        // Check available credit
        var projectedBalance = customerCredit.CurrentBalance + transactionAmount;
        if (projectedBalance > customerCredit.CreditLimit)
        {
            var availableCredit = customerCredit.CreditLimit - customerCredit.CurrentBalance;

            if (availableCredit <= 0)
            {
                throw new CreditLimitExceededException(
                    $"Credit limit exceeded. Customer has no available credit. " +
                    $"Current balance: {customerCredit.CurrentBalance:C}, " +
                    $"Credit limit: {customerCredit.CreditLimit:C}");
            }
            else
            {
                throw new CreditLimitExceededException(
                    $"Transaction amount {transactionAmount:C} exceeds available credit of {availableCredit:C}. " +
                    $"Current balance: {customerCredit.CurrentBalance:C}, " +
                    $"Credit limit: {customerCredit.CreditLimit:C}");
            }
        }

        // Check for overdue accounts
        var overdueAmount = await GetOverdueAmountAsync(customerId);
        if (overdueAmount > 0)
        {
            // Allow small overdue amounts but warn for larger ones
            if (overdueAmount > 1000)
            {
                await _notificationService.NotifyOverdueAccountAsync(customerId, overdueAmount);

                if (overdueAmount > customerCredit.CreditLimit * 0.1m) // 10% of credit limit
                {
                    throw new OverdueAccountException(
                        $"Customer has significant overdue balance of {overdueAmount:C}. " +
                        $"Review account before processing new charges.");
                }
            }
        }

        _logger.LogDebug("Credit validation passed for customer {CustomerId} - Transaction: {Amount:C}, Available: {Available:C}",
            customerId, transactionAmount, customerCredit.AvailableCredit);
    }

    private async Task<decimal> GetOverdueAmountAsync(long customerId)
    {
        var overdueInvoices = await _context.CustomerInvoices
            .Where(ci => ci.CustomerId == customerId &&
                        ci.PaymentStatus != "Paid" &&
                        ci.DueDate < DateTime.Today)
            .ToListAsync();

        return overdueInvoices.Sum(oi => oi.TotalAmount - (oi.PaidAmount ?? 0));
    }
}
```

### Phase 3: Modern AR Interface (Days 7-9)

```razor
@* Modern Accounts Receivable Management Interface *@
@page "/accountsreceivable/modern"
@inject IAccountsReceivableService ARService
@inject ICreditCheckService CreditService
@inject ICustomerService CustomerService
@inject NavigationManager Navigation
@inject IJSRuntime JS
@using Microsoft.AspNetCore.SignalR.Client
@implements IAsyncDisposable

<PageTitle>Accounts Receivable - Revenue Management Center</PageTitle>

<div class="ar-container">
    <!-- Revenue Dashboard Header -->
    <div class="ar-header">
        <div class="header-content">
            <h1 class="page-title">
                <i class="fas fa-hand-holding-usd"></i>
                Accounts Receivable
            </h1>
            <div class="revenue-kpis">
                <div class="kpi-card outstanding-ar">
                    <div class="kpi-icon"><i class="fas fa-file-invoice"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@outstandingInvoiceCount</div>
                        <div class="kpi-label">Outstanding Invoices</div>
                        <div class="kpi-amount">@outstandingARAmount.ToString("C0")</div>
                    </div>
                </div>
                <div class="kpi-card current-ar">
                    <div class="kpi-icon"><i class="fas fa-calendar-check"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@currentARCount</div>
                        <div class="kpi-label">Current (0-30 days)</div>
                        <div class="kpi-amount">@currentARAmount.ToString("C0")</div>
                    </div>
                </div>
                <div class="kpi-card overdue-ar">
                    <div class="kpi-icon"><i class="fas fa-exclamation-triangle"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@overdueARCount</div>
                        <div class="kpi-label">Past Due</div>
                        <div class="kpi-amount">@overdueARAmount.ToString("C0")</div>
                    </div>
                </div>
                <div class="kpi-card collections">
                    <div class="kpi-icon"><i class="fas fa-phone"></i></div>
                    <div class="kpi-content">
                        <div class="kpi-value">@collectionsCount</div>
                        <div class="kpi-label">Collections Required</div>
                        <div class="kpi-amount">@collectionsAmount.ToString("C0")</div>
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
                <button class="btn btn-info" @onclick="ViewAgingReport">
                    <i class="fas fa-chart-bar"></i>
                    Aging Report
                </button>
                <button class="btn btn-warning" @onclick="ViewCollections">
                    <i class="fas fa-phone-alt"></i>
                    Collections
                </button>
                <button class="btn btn-success" @onclick="ProcessPayment">
                    <i class="fas fa-money-bill"></i>
                    Payment
                </button>
                <button class="btn btn-primary" @onclick="CreateInvoice">
                    <i class="fas fa-plus"></i>
                    New Invoice
                </button>
            </div>
        </div>
    </div>

    <!-- AR Management Tabs -->
    <div class="ar-tabs-section">
        <div class="ar-tabs">
            <button class="ar-tab @(currentTab == "dashboard" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"dashboard\")">
                <i class="fas fa-tachometer-alt"></i> Dashboard
            </button>
            <button class="ar-tab @(currentTab == "invoices" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"invoices\")">
                <i class="fas fa-file-invoice"></i> Invoices
            </button>
            <button class="ar-tab @(currentTab == "payments" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"payments\")">
                <i class="fas fa-hand-holding-usd"></i> Payments
            </button>
            <button class="ar-tab @(currentTab == "aging" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"aging\")">
                <i class="fas fa-chart-line"></i> Aging Analysis
            </button>
            <button class="ar-tab @(currentTab == "collections" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"collections\")">
                <i class="fas fa-phone-volume"></i> Collections
            </button>
            <button class="ar-tab @(currentTab == "credit" ? "active" : "")"
                    @onclick="() => SetCurrentTab(\"credit\")">
                <i class="fas fa-credit-card"></i> Credit Management
            </button>
        </div>

        @if (currentTab == "dashboard")
        {
            <div class="ar-dashboard">
                <!-- Quick Stats Grid -->
                <div class="dashboard-grid">
                    <div class="stat-card revenue-today">
                        <div class="stat-header">
                            <h3>Today's Invoicing</h3>
                            <i class="fas fa-calendar-day"></i>
                        </div>
                        <div class="stat-value">@todayInvoiceAmount.ToString("C0")</div>
                        <div class="stat-detail">@todayInvoiceCount invoices generated</div>
                    </div>

                    <div class="stat-card payments-today">
                        <div class="stat-header">
                            <h3>Today's Collections</h3>
                            <i class="fas fa-money-bill-wave"></i>
                        </div>
                        <div class="stat-value">@todayPaymentAmount.ToString("C0")</div>
                        <div class="stat-detail">@todayPaymentCount payments received</div>
                    </div>

                    <div class="stat-card dso">
                        <div class="stat-header">
                            <h3>Days Sales Outstanding</h3>
                            <i class="fas fa-hourglass-half"></i>
                        </div>
                        <div class="stat-value">@daysOutstanding</div>
                        <div class="stat-detail stat-@(daysOutstanding <= 45 ? "good" : daysOutstanding <= 60 ? "warning" : "danger")">
                            @(daysOutstanding <= 45 ? "Excellent" : daysOutstanding <= 60 ? "Good" : "Needs Attention")
                        </div>
                    </div>

                    <div class="stat-card collection-efficiency">
                        <div class="stat-header">
                            <h3>Collection Efficiency</h3>
                            <i class="fas fa-percentage"></i>
                        </div>
                        <div class="stat-value">@collectionEfficiency.ToString("F1")%</div>
                        <div class="stat-detail">This month's collection rate</div>
                    </div>
                </div>

                <!-- Aging Chart -->
                <div class="aging-chart-container">
                    <div class="chart-header">
                        <h3>Accounts Receivable Aging</h3>
                        <div class="chart-controls">
                            <button class="btn btn-sm btn-outline-secondary" @onclick="RefreshAgingChart">
                                <i class="fas fa-sync"></i> Refresh
                            </button>
                        </div>
                    </div>
                    <div class="aging-chart">
                        <AgingChart AgingData="agingReportData" />
                    </div>
                </div>

                <!-- Top Priority Collections -->
                <div class="priority-collections">
                    <div class="section-header">
                        <h3>Priority Collections</h3>
                        <button class="btn btn-sm btn-primary" @onclick="() => SetCurrentTab(\"collections\")">
                            View All <i class="fas fa-arrow-right"></i>
                        </button>
                    </div>
                    <div class="collection-items">
                        @if (priorityCollections.Any())
                        {
                            @foreach (var item in priorityCollections.Take(5))
                            {
                                <div class="collection-item priority-@item.Priority.ToString().ToLower()">
                                    <div class="customer-info">
                                        <div class="customer-name">@item.CustomerName</div>
                                        <div class="collection-details">
                                            <span class="amount">@item.TotalAmountDue.ToString("C")</span>
                                            <span class="days-overdue">@item.DaysPastDue days overdue</span>
                                            <span class="invoice-count">@item.InvoiceCount invoices</span>
                                        </div>
                                    </div>
                                    <div class="collection-actions">
                                        <button class="btn btn-sm btn-primary" @onclick="() => ContactCustomer(item.CustomerId)">
                                            <i class="fas fa-phone"></i> Contact
                                        </button>
                                        <button class="btn btn-sm btn-secondary" @onclick="() => ViewCustomerAccount(item.CustomerId)">
                                            <i class="fas fa-eye"></i> View
                                        </button>
                                    </div>
                                </div>
                            }
                        }
                        else
                        {
                            <div class="empty-collections">
                                <i class="fas fa-check-circle fa-2x text-success"></i>
                                <p>No priority collections at this time</p>
                            </div>
                        }
                    </div>
                </div>

                <!-- Recent Activity -->
                <div class="recent-activity">
                    <div class="section-header">
                        <h3>Recent Activity</h3>
                        <div class="activity-filters">
                            <button class="filter-btn @(activityFilter == "all" ? "active" : "")"
                                    @onclick="() => FilterActivity(\"all\")">All</button>
                            <button class="filter-btn @(activityFilter == "invoices" ? "active" : "")"
                                    @onclick="() => FilterActivity(\"invoices\")">Invoices</button>
                            <button class="filter-btn @(activityFilter == "payments" ? "active" : "")"
                                    @onclick="() => FilterActivity(\"payments\")">Payments</button>
                        </div>
                    </div>
                    <div class="activity-list">
                        @foreach (var activity in GetFilteredActivities().Take(10))
                        {
                            <div class="activity-item activity-@activity.Type.ToLower()">
                                <div class="activity-icon">
                                    <i class="fas fa-@(GetActivityIcon(activity.Type))"></i>
                                </div>
                                <div class="activity-content">
                                    <div class="activity-description">@activity.Description</div>
                                    <div class="activity-meta">
                                        <span class="activity-time">@activity.Timestamp.ToString("MM/dd/yyyy HH:mm")</span>
                                        <span class="activity-user">by @activity.UserName</span>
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
        }
        else if (currentTab == "invoices")
        {
            <div class="invoices-section">
                <!-- Invoice Filters -->
                <div class="invoice-filters">
                    <div class="filter-row">
                        <div class="filter-group">
                            <label>Status:</label>
                            <select @bind="invoiceStatusFilter" @onchange="ApplyInvoiceFilters" class="form-control">
                                <option value="">All Statuses</option>
                                <option value="Draft">Draft</option>
                                <option value="Sent">Sent</option>
                                <option value="Partial">Partially Paid</option>
                                <option value="Paid">Paid</option>
                                <option value="Overdue">Overdue</option>
                            </select>
                        </div>

                        <div class="filter-group">
                            <label>Customer:</label>
                            <input type="text" @bind="customerNameFilter" @bind:event="oninput"
                                   @onkeyup="HandleCustomerSearch" placeholder="Search customers..."
                                   class="form-control" />
                        </div>

                        <div class="filter-group">
                            <label>Date Range:</label>
                            <div class="date-range-inputs">
                                <input type="date" @bind="invoiceDateFrom" @onchange="ApplyInvoiceFilters"
                                       class="form-control form-control-sm" />
                                <span>to</span>
                                <input type="date" @bind="invoiceDateTo" @onchange="ApplyInvoiceFilters"
                                       class="form-control form-control-sm" />
                            </div>
                        </div>

                        <div class="filter-group">
                            <label>Amount Range:</label>
                            <div class="amount-range-inputs">
                                <input type="number" @bind="minInvoiceAmount" placeholder="Min"
                                       class="form-control form-control-sm" />
                                <span>to</span>
                                <input type="number" @bind="maxInvoiceAmount" placeholder="Max"
                                       class="form-control form-control-sm" />
                            </div>
                        </div>
                    </div>

                    <div class="filter-actions">
                        <button class="btn btn-primary" @onclick="ApplyInvoiceFilters">
                            <i class="fas fa-search"></i> Apply Filters
                        </button>
                        <button class="btn btn-secondary" @onclick="ClearInvoiceFilters">
                            <i class="fas fa-times"></i> Clear All
                        </button>
                    </div>
                </div>

                <!-- Invoices Table -->
                <div class="invoices-table-container">
                    @if (isLoading)
                    {
                        <div class="loading-state">
                            <i class="fas fa-spinner fa-spin fa-2x"></i>
                            <p>Loading invoices...</p>
                        </div>
                    }
                    else if (filteredInvoices.Any())
                    {
                        <div class="invoices-summary">
                            <div class="summary-stats">
                                <span>@filteredInvoices.Count invoices</span>
                                <span>Total: @filteredInvoices.Sum(i => i.TotalAmount).ToString("C")</span>
                                <span>Outstanding: @filteredInvoices.Where(i => i.PaymentStatus != "Paid").Sum(i => i.TotalAmount - (i.PaidAmount ?? 0)).ToString("C")</span>
                            </div>
                            <div class="bulk-actions">
                                @if (selectedInvoices.Any())
                                {
                                    <span>@selectedInvoices.Count selected</span>
                                    <button class="btn btn-sm btn-primary" @onclick="BulkSendStatements">
                                        <i class="fas fa-envelope"></i> Send Statements
                                    </button>
                                    <button class="btn btn-sm btn-secondary" @onclick="BulkExportPDF">
                                        <i class="fas fa-file-pdf"></i> Export PDF
                                    </button>
                                }
                            </div>
                        </div>

                        <table class="modern-data-table invoices-table">
                            <thead>
                                <tr>
                                    <th class="select-column">
                                        <input type="checkbox" @bind="selectAllInvoices" @onchange="ToggleSelectAllInvoices" />
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.InvoiceNumber))">
                                        Invoice # <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.CustomerName))">
                                        Customer <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.InvoiceDate))">
                                        Invoice Date <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.DueDate))">
                                        Due Date <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.TotalAmount))">
                                        Amount <i class="fas fa-sort"></i>
                                    </th>
                                    <th class="sortable" @onclick="() => SortInvoicesBy(nameof(CustomerInvoiceDto.PaymentStatus))">
                                        Status <i class="fas fa-sort"></i>
                                    </th>
                                    <th>Days Outstanding</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach (var invoice in GetPagedInvoices())
                                {
                                    <tr class="invoice-row @GetInvoiceRowClass(invoice)">
                                        <td class="select-column">
                                            <input type="checkbox" @bind="selectedInvoices[invoice.InvoiceId]"
                                                   @onclick:stopPropagation="true" />
                                        </td>
                                        <td class="invoice-number">
                                            <a href="/invoices/@invoice.InvoiceId" class="invoice-link">
                                                @invoice.InvoiceNumber
                                            </a>
                                            @if (invoice.IsOverdue)
                                            {
                                                <span class="overdue-indicator" title="Overdue">
                                                    <i class="fas fa-exclamation-triangle"></i>
                                                </span>
                                            }
                                        </td>
                                        <td class="customer-info">
                                            <div class="customer-name">@invoice.CustomerName</div>
                                            @if (!string.IsNullOrEmpty(invoice.ProjectName))
                                            {
                                                <div class="project-name">@invoice.ProjectName</div>
                                            }
                                        </td>
                                        <td class="invoice-date">@invoice.InvoiceDate.ToString("MM/dd/yyyy")</td>
                                        <td class="due-date">
                                            @invoice.DueDate.ToString("MM/dd/yyyy")
                                            @if (invoice.IsOverdue)
                                            {
                                                <div class="overdue-days">@invoice.DaysOutstanding days overdue</div>
                                            }
                                        </td>
                                        <td class="amount">
                                            <div class="total-amount">@invoice.TotalAmount.ToString("C")</div>
                                            @if (invoice.PaidAmount.HasValue && invoice.PaidAmount > 0)
                                            {
                                                <div class="paid-amount">Paid: @invoice.PaidAmount.Value.ToString("C")</div>
                                                <div class="balance-amount">Balance: @((invoice.TotalAmount - invoice.PaidAmount.Value).ToString("C"))</div>
                                            }
                                        </td>
                                        <td class="payment-status">
                                            <span class="status-badge status-@invoice.PaymentStatus.ToLower()">
                                                @invoice.PaymentStatus
                                            </span>
                                        </td>
                                        <td class="days-outstanding">
                                            <span class="days-count @GetDaysOutstandingClass(invoice.DaysOutstanding)">
                                                @invoice.DaysOutstanding
                                            </span>
                                        </td>
                                        <td class="invoice-actions">
                                            <div class="action-dropdown">
                                                <button class="btn btn-sm btn-outline-secondary dropdown-toggle"
                                                        data-bs-toggle="dropdown">
                                                    <i class="fas fa-ellipsis-v"></i>
                                                </button>
                                                <ul class="dropdown-menu">
                                                    <li><a class="dropdown-item" @onclick="() => ViewInvoice(invoice.InvoiceId)">
                                                        <i class="fas fa-eye"></i> View Details
                                                    </a></li>
                                                    <li><a class="dropdown-item" @onclick="() => SendInvoice(invoice.InvoiceId)">
                                                        <i class="fas fa-envelope"></i> Send Invoice
                                                    </a></li>
                                                    <li><a class="dropdown-item" @onclick="() => RecordPayment(invoice.InvoiceId)">
                                                        <i class="fas fa-money-bill"></i> Record Payment
                                                    </a></li>
                                                    <li><a class="dropdown-item" @onclick="() => CreateCreditMemo(invoice.InvoiceId)">
                                                        <i class="fas fa-minus-circle"></i> Credit Memo
                                                    </a></li>
                                                    <li><hr class="dropdown-divider"></li>
                                                    <li><a class="dropdown-item" @onclick="() => PrintInvoice(invoice.InvoiceId)">
                                                        <i class="fas fa-print"></i> Print
                                                    </a></li>
                                                    <li><a class="dropdown-item" @onclick="() => ExportInvoicePDF(invoice.InvoiceId)">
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
                        <div class="pagination-container">
                            <div class="pagination-info">
                                Showing @((invoiceCurrentPage - 1) * invoicePageSize + 1) to
                                @Math.Min(invoiceCurrentPage * invoicePageSize, filteredInvoices.Count)
                                of @filteredInvoices.Count invoices
                            </div>
                            <!-- Pagination controls here -->
                        </div>
                    }
                    else
                    {
                        <div class="empty-invoices">
                            <i class="fas fa-file-invoice fa-3x"></i>
                            <h3>No invoices found</h3>
                            <p>@(HasInvoiceFilters() ? "Try adjusting your filters" : "Create your first invoice to get started")</p>
                            <button class="btn btn-primary" @onclick="CreateInvoice">
                                <i class="fas fa-plus"></i> Create Invoice
                            </button>
                        </div>
                    }
                </div>
            </div>
        }
        else if (currentTab == "collections")
        {
            <div class="collections-section">
                <div class="collections-header">
                    <h2>Collections Management</h2>
                    <p>Prioritized list of accounts requiring collection attention</p>
                    <div class="collections-controls">
                        <div class="priority-filters">
                            <button class="priority-btn @(collectionPriority == CollectionPriorityLevel.High ? "active high" : "high")"
                                    @onclick="() => FilterCollectionsByPriority(CollectionPriorityLevel.High)">
                                High Priority (@highPriorityCount)
                            </button>
                            <button class="priority-btn @(collectionPriority == CollectionPriorityLevel.Medium ? "active medium" : "medium")"
                                    @onclick="() => FilterCollectionsByPriority(CollectionPriorityLevel.Medium)">
                                Medium Priority (@mediumPriorityCount)
                            </button>
                            <button class="priority-btn @(collectionPriority == CollectionPriorityLevel.Low ? "active low" : "low")"
                                    @onclick="() => FilterCollectionsByPriority(CollectionPriorityLevel.Low)">
                                Low Priority (@lowPriorityCount)
                            </button>
                        </div>
                        <button class="btn btn-success" @onclick="ExportCollectionsReport">
                            <i class="fas fa-file-excel"></i> Export Report
                        </button>
                    </div>
                </div>

                <div class="collections-list">
                    @if (filteredCollections.Any())
                    {
                        @foreach (var item in filteredCollections)
                        {
                            <div class="collection-card priority-@item.Priority.ToString().ToLower()">
                                <div class="collection-header">
                                    <div class="customer-summary">
                                        <h4>@item.CustomerName</h4>
                                        <div class="collection-metrics">
                                            <span class="total-due">@item.TotalAmountDue.ToString("C")</span>
                                            <span class="days-overdue">@item.DaysPastDue days overdue</span>
                                            <span class="invoice-count">@item.InvoiceCount invoices</span>
                                            <span class="priority-score">Priority Score: @item.PriorityScore</span>
                                        </div>
                                        <div class="contact-info">
                                            <span class="phone">@item.Phone</span>
                                            <span class="email">@item.Email</span>
                                            @if (item.LastContactDate.HasValue)
                                            {
                                                <span class="last-contact">Last contact: @item.LastContactDate.Value.ToString("MM/dd/yyyy")</span>
                                            }
                                        </div>
                                    </div>

                                    <div class="collection-actions">
                                        <div class="primary-actions">
                                            <button class="btn btn-primary" @onclick="() => ContactCustomer(item.CustomerId)">
                                                <i class="fas fa-phone"></i> Call Customer
                                            </button>
                                            <button class="btn btn-info" @onclick="() => SendCollectionEmail(item.CustomerId)">
                                                <i class="fas fa-envelope"></i> Send Email
                                            </button>
                                            <button class="btn btn-secondary" @onclick="() => ViewCustomerAccount(item.CustomerId)">
                                                <i class="fas fa-user"></i> Customer Details
                                            </button>
                                        </div>
                                        <div class="secondary-actions">
                                            <button class="btn btn-sm btn-warning" @onclick="() => SetPaymentPlan(item.CustomerId)">
                                                <i class="fas fa-calendar-alt"></i> Payment Plan
                                            </button>
                                            <button class="btn btn-sm btn-danger" @onclick="() => PlaceOnHold(item.CustomerId)">
                                                <i class="fas fa-ban"></i> Credit Hold
                                            </button>
                                            <button class="btn btn-sm btn-success" @onclick="() => RecordCollectionActivity(item.CustomerId)">
                                                <i class="fas fa-notes-medical"></i> Log Activity
                                            </button>
                                        </div>
                                    </div>
                                </div>

                                @if (!string.IsNullOrEmpty(item.CollectionNotes))
                                {
                                    <div class="collection-notes">
                                        <strong>Collection Notes:</strong>
                                        <p>@item.CollectionNotes</p>
                                    </div>
                                }

                                <div class="collection-history">
                                    <button class="btn btn-sm btn-outline-secondary" @onclick="() => ToggleCollectionHistory(item.CustomerId)">
                                        <i class="fas fa-history"></i> Collection History
                                    </button>
                                    @if (expandedCollectionHistory.Contains(item.CustomerId))
                                    {
                                        <div class="history-details">
                                            <CollectionHistoryComponent CustomerId="item.CustomerId" />
                                        </div>
                                    }
                                </div>
                            </div>
                        }
                    }
                    else
                    {
                        <div class="empty-collections">
                            <i class="fas fa-check-circle fa-4x text-success"></i>
                            <h3>No collections required</h3>
                            <p>All accounts are current or within acceptable payment terms</p>
                        </div>
                    }
                </div>
            </div>
        }
    </div>
</div>

<!-- Modals -->
<InvoiceCreateModal @ref="invoiceCreateModal" OnCreated="HandleInvoiceCreated" />
<PaymentRecordModal @ref="paymentRecordModal" OnPaymentRecorded="HandlePaymentRecorded" />
<AgingReportModal @ref="agingReportModal" />
<CollectionActivityModal @ref="collectionActivityModal" OnActivityLogged="HandleCollectionActivityLogged" />

@code {
    // SignalR connection for real-time updates
    private HubConnection? hubConnection;

    // Data collections
    private List<CustomerInvoiceDto> allInvoices = new();
    private List<CustomerInvoiceDto> filteredInvoices = new();
    private List<CollectionItemDto> allCollections = new();
    private List<CollectionItemDto> filteredCollections = new();
    private List<CollectionItemDto> priorityCollections = new();
    private List<ActivityItemDto> recentActivities = new();
    private AgingReportDto agingReportData = new();

    // State management
    private bool isLoading = false;
    private string currentTab = "dashboard";
    private string activityFilter = "all";
    private CollectionPriorityLevel collectionPriority = CollectionPriorityLevel.High;

    // KPI data
    private int outstandingInvoiceCount = 0;
    private decimal outstandingARAmount = 0;
    private int currentARCount = 0;
    private decimal currentARAmount = 0;
    private int overdueARCount = 0;
    private decimal overdueARAmount = 0;
    private int collectionsCount = 0;
    private decimal collectionsAmount = 0;
    private decimal todayInvoiceAmount = 0;
    private int todayInvoiceCount = 0;
    private decimal todayPaymentAmount = 0;
    private int todayPaymentCount = 0;
    private int daysOutstanding = 0;
    private decimal collectionEfficiency = 0;

    // Collections data
    private int highPriorityCount = 0;
    private int mediumPriorityCount = 0;
    private int lowPriorityCount = 0;

    // Filtering and pagination
    private string invoiceStatusFilter = "";
    private string customerNameFilter = "";
    private DateTime? invoiceDateFrom;
    private DateTime? invoiceDateTo;
    private decimal? minInvoiceAmount;
    private decimal? maxInvoiceAmount;
    private int invoiceCurrentPage = 1;
    private int invoicePageSize = 25;

    // Selection management
    private Dictionary<Guid, bool> selectedInvoices = new();
    private bool selectAllInvoices = false;
    private HashSet<long> expandedCollectionHistory = new();

    // Component references
    private InvoiceCreateModal invoiceCreateModal = null!;
    private PaymentRecordModal paymentRecordModal = null!;
    private AgingReportModal agingReportModal = null!;
    private CollectionActivityModal collectionActivityModal = null!;

    protected override async Task OnInitializedAsync()
    {
        await InitializeSignalR();
        await LoadData();
        await LoadKPIs();
        await LoadCollectionsData();
        await LoadAgingReport();
        await LoadRecentActivities();
    }

    private async Task InitializeSignalR()
    {
        hubConnection = new HubConnectionBuilder()
            .WithUrl(Navigation.ToAbsoluteUri("/hubs/finance"))
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<CustomerInvoiceDto>("InvoiceCreated", async (invoice) =>
        {
            await InvokeAsync(async () =>
            {
                await LoadData();
                await LoadKPIs();
                StateHasChanged();
            });
        });

        hubConnection.On<PaymentDto>("PaymentRecorded", async (payment) =>
        {
            await InvokeAsync(async () =>
            {
                await LoadData();
                await LoadKPIs();
                await LoadCollectionsData();
                StateHasChanged();
            });
        });

        await hubConnection.StartAsync();
        await hubConnection.SendAsync("JoinGroup", "AccountsReceivable");
    }

    private async Task LoadData()
    {
        isLoading = true;
        StateHasChanged();

        try
        {
            var query = new GetCustomerInvoicesQuery
            {
                IncludeAll = true,
                PageSize = 1000
            };

            var result = await ARService.GetCustomerInvoicesAsync(query);
            allInvoices = result.Data;

            ApplyInvoiceFilters();
        }
        catch (Exception ex)
        {
            await JS.InvokeVoidAsync("showToast", "error", "Failed to load AR data", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private async Task LoadKPIs()
    {
        try
        {
            var stats = await ARService.GetStatisticsAsync();

            outstandingInvoiceCount = stats.OutstandingInvoiceCount;
            outstandingARAmount = stats.OutstandingAmount;
            currentARCount = stats.CurrentARCount;
            currentARAmount = stats.CurrentARAmount;
            overdueARCount = stats.OverdueARCount;
            overdueARAmount = stats.OverdueARAmount;
            collectionsCount = stats.CollectionsRequiredCount;
            collectionsAmount = stats.CollectionsRequiredAmount;
            todayInvoiceAmount = stats.TodayInvoiceAmount;
            todayInvoiceCount = stats.TodayInvoiceCount;
            todayPaymentAmount = stats.TodayPaymentAmount;
            todayPaymentCount = stats.TodayPaymentCount;
            daysOutstanding = stats.DaysOutstanding;
            collectionEfficiency = stats.CollectionEfficiency;

            StateHasChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load AR KPIs: {ex.Message}");
        }
    }

    private async Task LoadCollectionsData()
    {
        try
        {
            var highPriority = await ARService.GetCollectionItemsAsync(CollectionPriorityLevel.High);
            var mediumPriority = await ARService.GetCollectionItemsAsync(CollectionPriorityLevel.Medium);
            var lowPriority = await ARService.GetCollectionItemsAsync(CollectionPriorityLevel.Low);

            allCollections = highPriority.Concat(mediumPriority).Concat(lowPriority).ToList();
            priorityCollections = highPriority.Take(5).ToList();

            highPriorityCount = highPriority.Count;
            mediumPriorityCount = mediumPriority.Count;
            lowPriorityCount = lowPriority.Count;

            FilterCollectionsByPriority(collectionPriority);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load collections data: {ex.Message}");
        }
    }

    private async Task LoadAgingReport()
    {
        try
        {
            agingReportData = await ARService.GenerateAgingReportAsync(DateTime.Today);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load aging report: {ex.Message}");
        }
    }

    private async Task LoadRecentActivities()
    {
        try
        {
            recentActivities = await ARService.GetRecentActivitiesAsync(50);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load recent activities: {ex.Message}");
        }
    }

    // Event handlers and helper methods
    private void SetCurrentTab(string tab)
    {
        currentTab = tab;
    }

    private void CreateInvoice()
    {
        invoiceCreateModal.Show();
    }

    private async Task HandleInvoiceCreated(CustomerInvoiceDto invoice)
    {
        await LoadData();
        await LoadKPIs();
        await JS.InvokeVoidAsync("showToast", "success", "Invoice Created",
            $"Invoice {invoice.InvoiceNumber} created successfully");
    }

    private void ProcessPayment()
    {
        paymentRecordModal.Show();
    }

    private async Task HandlePaymentRecorded(PaymentDto payment)
    {
        await LoadData();
        await LoadKPIs();
        await LoadCollectionsData();
        await JS.InvokeVoidAsync("showToast", "success", "Payment Recorded",
            $"Payment of {payment.PaymentAmount:C} recorded successfully");
    }

    private void FilterCollectionsByPriority(CollectionPriorityLevel priority)
    {
        collectionPriority = priority;
        filteredCollections = allCollections.Where(c => c.Priority == priority).ToList();
    }

    private void ApplyInvoiceFilters()
    {
        filteredInvoices = allInvoices.AsQueryable();

        if (!string.IsNullOrEmpty(invoiceStatusFilter))
        {
            filteredInvoices = filteredInvoices.Where(i => i.PaymentStatus == invoiceStatusFilter).ToList();
        }

        if (!string.IsNullOrEmpty(customerNameFilter))
        {
            filteredInvoices = filteredInvoices.Where(i => i.CustomerName.Contains(customerNameFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (invoiceDateFrom.HasValue)
        {
            filteredInvoices = filteredInvoices.Where(i => i.InvoiceDate >= invoiceDateFrom.Value).ToList();
        }

        if (invoiceDateTo.HasValue)
        {
            filteredInvoices = filteredInvoices.Where(i => i.InvoiceDate <= invoiceDateTo.Value).ToList();
        }

        if (minInvoiceAmount.HasValue)
        {
            filteredInvoices = filteredInvoices.Where(i => i.TotalAmount >= minInvoiceAmount.Value).ToList();
        }

        if (maxInvoiceAmount.HasValue)
        {
            filteredInvoices = filteredInvoices.Where(i => i.TotalAmount <= maxInvoiceAmount.Value).ToList();
        }

        invoiceCurrentPage = 1; // Reset pagination
        StateHasChanged();
    }

    private void FilterActivity(string filter)
    {
        activityFilter = filter;
    }

    private List<ActivityItemDto> GetFilteredActivities()
    {
        return activityFilter switch
        {
            "invoices" => recentActivities.Where(a => a.Type == "Invoice").ToList(),
            "payments" => recentActivities.Where(a => a.Type == "Payment").ToList(),
            _ => recentActivities
        };
    }

    private string GetActivityIcon(string type)
    {
        return type.ToLower() switch
        {
            "invoice" => "file-invoice",
            "payment" => "money-bill",
            "credit" => "minus-circle",
            "collection" => "phone",
            _ => "info-circle"
        };
    }

    private List<CustomerInvoiceDto> GetPagedInvoices()
    {
        var startIndex = (invoiceCurrentPage - 1) * invoicePageSize;
        return filteredInvoices.Skip(startIndex).Take(invoicePageSize).ToList();
    }

    private string GetInvoiceRowClass(CustomerInvoiceDto invoice)
    {
        var classes = new List<string>();

        if (invoice.IsOverdue)
            classes.Add("overdue");

        if (invoice.PaymentStatus == "Paid")
            classes.Add("paid");

        if (selectedInvoices.ContainsKey(invoice.InvoiceId) && selectedInvoices[invoice.InvoiceId])
            classes.Add("selected");

        return string.Join(" ", classes);
    }

    private string GetDaysOutstandingClass(int days)
    {
        return days switch
        {
            <= 30 => "current",
            <= 60 => "warning",
            <= 90 => "overdue",
            _ => "critical"
        };
    }

    private bool HasInvoiceFilters()
    {
        return !string.IsNullOrEmpty(invoiceStatusFilter) ||
               !string.IsNullOrEmpty(customerNameFilter) ||
               invoiceDateFrom.HasValue ||
               invoiceDateTo.HasValue ||
               minInvoiceAmount.HasValue ||
               maxInvoiceAmount.HasValue;
    }

    private async Task RefreshData()
    {
        await LoadData();
        await LoadKPIs();
        await LoadCollectionsData();
        await LoadAgingReport();
        await LoadRecentActivities();
    }

    private void ToggleCollectionHistory(long customerId)
    {
        if (expandedCollectionHistory.Contains(customerId))
        {
            expandedCollectionHistory.Remove(customerId);
        }
        else
        {
            expandedCollectionHistory.Add(customerId);
        }
    }

    // Cleanup
    public async ValueTask DisposeAsync()
    {
        if (hubConnection != null)
        {
            await hubConnection.SendAsync("LeaveGroup", "AccountsReceivable");
            await hubConnection.DisposeAsync();
        }
    }
}
```

---

## Phase 4: Testing & Validation (Days 10-12)

### Critical AR Testing Scenarios

```csharp
[TestFixture]
public class AccountsReceivableModuleTests
{
    [Test]
    public async Task ProgressBilling_JobTicketCompletion_GeneratesAccurateInvoice()
    {
        // Test scenario: Multiple completed job tickets on project
        // Expected: Single consolidated invoice with all line items
    }

    [Test]
    public async Task PaymentApplication_MultipleInvoices_AppliesCorrectly()
    {
        // Test scenario: $5000 payment for customer with multiple outstanding invoices
        // Expected: Payment applied to oldest invoices first, balances updated correctly
    }

    [Test]
    public async Task CreditLimitCheck_ExceedsLimit_BlocksNewCharges()
    {
        // Test scenario: Customer at credit limit attempts new invoice
        // Expected: Transaction blocked with clear error message
    }

    [Test]
    public async Task AgingReport_VariousScenarios_CalculatesAccurately()
    {
        // Test scenario: Invoices with different due dates and payment statuses
        // Expected: Correct aging bucket categorization and totals
    }

    [Test]
    public async Task CollectionsPriority_ScoringAlgorithm_RanksCorrectly()
    {
        // Test scenario: Multiple overdue customers with different profiles
        // Expected: Priority scoring reflects business rules accurately
    }
}
```

---

## Migration Success Criteria

### Technical Success Metrics
- ✅ **Invoice Generation Performance**: Progress bills generate within 5 seconds
- ✅ **Payment Application Accuracy**: 100% accurate payment allocation across invoices
- ✅ **Credit Limit Enforcement**: Real-time credit checking prevents overages
- ✅ **Aging Calculations**: Aging reports update within 10 seconds
- ✅ **Collections Prioritization**: Priority scoring algorithm ranks accounts effectively

### Business Success Metrics
- ✅ **Days Sales Outstanding**: 15% improvement in DSO through better collections
- ✅ **Collection Efficiency**: 20% increase in collection success rates
- ✅ **Invoice Cycle Time**: 50% reduction in time from job completion to invoice
- ✅ **Payment Processing**: Automated payment application reduces manual effort by 70%
- ✅ **Customer Satisfaction**: Improved billing accuracy and payment options

### Risk Mitigation Success
- ✅ **Revenue Protection**: Zero revenue loss during migration process
- ✅ **Customer Relationships**: No disruption to customer billing or payment processes
- ✅ **Credit Management**: Maintained control over customer credit limits and collections
- ✅ **Regulatory Compliance**: All tax calculations and reporting requirements met
- ✅ **Integration Continuity**: QuickBooks synchronization maintained throughout migration

---

## Risk Assessment & Mitigation

### Critical Risk Areas

#### 1. Revenue Recognition (CRITICAL)
- **Risk**: Incorrect invoice calculations affecting revenue reporting
- **Mitigation**:
  - Side-by-side validation of all invoice calculations
  - Progressive billing logic tested against historical data
  - Real-time validation against job ticket totals
  - Rollback procedures for revenue correction if needed

#### 2. Payment Application Logic (HIGH)
- **Risk**: Incorrect payment allocation causing customer disputes
- **Mitigation**:
  - Comprehensive testing of payment application scenarios
  - Manual override capabilities for complex situations
  - Customer statement validation before delivery
  - Payment history preservation during migration

#### 3. Credit Management (HIGH)
- **Risk**: Credit limit enforcement failures leading to bad debt
- **Mitigation**:
  - Real-time credit checking with multiple validation points
  - Automated hold placement for high-risk accounts
  - Manager override capabilities for business exceptions
  - Daily credit utilization monitoring and alerting

#### 4. Collections Process (MEDIUM)
- **Risk**: Disruption to established collections workflows
- **Mitigation**:
  - Parallel testing with existing collections team
  - Training materials and workflow documentation
  - Gradual rollout of new collections interface
  - Fallback to manual processes if needed

### Rollback Procedures
1. **Invoice Reversal**: Ability to reverse incorrect invoices within 24 hours
2. **Payment Re-application**: Tools to re-apply payments if allocation errors occur
3. **Credit Limit Reset**: Emergency procedures to adjust credit limits
4. **Customer Communication**: Templates for explaining any billing corrections

---

**AR Module Migration Status**: Ready for Implementation
**Estimated Timeline**: 12 days intensive development
**Business Impact**: CRITICAL - Revenue cycle management
**Success Probability**: HIGH - Proven financial calculations and established patterns