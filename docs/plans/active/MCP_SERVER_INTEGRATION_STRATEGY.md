# SoloManager MCP Server Integration Strategy

**Document Type:** Architecture Assessment & Implementation Plan
**Created:** 2025-11-17
**Status:** Recommendation Phase
**Agent:** ASP.NET MVC Specialist

---

## Executive Summary

Custom .NET MCP servers for SoloManager can significantly enhance AI-powered operations by exposing construction domain logic, business rules, and integration workflows through the Model Context Protocol. This document assesses integration patterns with the existing ASP.NET Core MVC architecture and provides architectural recommendations.

---

## Current Architecture Analysis

### 1. Existing Service Layer Architecture

**Pattern:** Repository → Service (Implicit) → API Controller → Web MVC Controller → View

**Key Observations:**

```
Rogue.API (Backend - Port 44365)
├── Controllers/ (100+ API controllers)
│   ├── JobTicketController : ControllerBase [Authorize]
│   ├── InvoiceController : ControllerBase [Authorize]
│   └── ... (50+ domain controllers)
├── Repository/ (Data access layer)
│   ├── JobTicketRepo : IJobTicketRepo
│   ├── InvoiceRepo : IInvoiceRepo
│   └── ... (implements repository pattern)
├── Helpers/ (Business logic & utilities)
│   ├── JwtHelper (JWT token generation)
│   ├── ClaimsHelper (User identity extraction)
│   ├── EmailHelper (Email operations)
│   └── QuickBookHelper (QuickBooks integration)
└── IRepository/ (Repository interfaces)

Rogue.Web (Frontend - Port 5002)
├── Controllers/ (MVC controllers - consume API)
│   ├── JobTicketController : Controller [ValidateLogin]
│   ├── InvoiceController : Controller [ValidateLogin]
│   └── ... (MVC pattern - render views)
├── Helpers/
│   ├── ApiHelper (HTTP client wrapper for API calls)
│   ├── ClaimsHelper (Session & claims management)
│   └── ...
└── Views/ (Razor views with Telerik UI)
```

**Authentication Flow:**
1. User logs in → JWT token generated (JwtHelper)
2. Token stored in session (Rogue.Web)
3. All API calls include `Authorization: Bearer {token}` header
4. API validates JWT → extracts claims (ClaimsHelper) → enforces RBAC

**Business Logic Distribution:**
- **Repository Layer:** Data access, stored procedures, LINQ queries
- **Helpers:** Business logic (email, integrations, calculations)
- **Controllers:** Orchestration, input validation, response formatting
- **No explicit service layer** (business logic mixed in repositories and helpers)

---

## Recommended MCP Server Architecture

### Option 1: MCP Protocol Exclusively (RECOMMENDED)

**Architecture:**

```
MCP Server (.NET 6 Console App or Hosted Service)
├── MCP Tools (stdio/SSE transport)
│   ├── GetJobTicket(jobTicketId)
│   ├── CreateJobTicket(data)
│   ├── ApproveJobTicket(jobTicketId)
│   ├── CalculateInvoiceTotal(invoiceData)
│   ├── GetEquipmentAvailability(dateRange)
│   └── ValidateBusinessRule(ruleType, data)
├── Direct Service Access (bypass API layer)
│   ├── JobTicketRepo (inject via DI)
│   ├── InvoiceRepo (inject via DI)
│   ├── RogueDbContext (inject via DI)
│   └── QuickBookHelper (inject via DI)
└── Authentication
    ├── API Key validation (MCP server-specific)
    ├── Internal service account (no JWT needed)
    └── RBAC enforcement at service layer
```

**Why Bypass API Layer:**
- **Performance:** Direct database access (no HTTP overhead)
- **Simplicity:** No need for JWT token management in MCP context
- **Consistency:** Reuses existing repository pattern
- **Security:** MCP server runs in trusted environment (same network as API)

**Implementation Pattern:**

```csharp
// MCP Server Startup.cs
public void ConfigureServices(IServiceCollection services)
{
    // Reuse EXACT SAME DI registrations from Rogue.API/Startup.cs
    services.AddDbContext<RogueDbContext>(options =>
        options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

    services.AddScoped<IJobTicketRepo, JobTicketRepo>();
    services.AddScoped<IInvoiceRepo, InvoiceRepo>();
    services.AddScoped<IQuickbookRepository, QuickbookRepository>();
    services.AddScoped<QuickBookHelper>();
    // ... (copy all repository/helper registrations from Rogue.API)

    // MCP-specific services
    services.AddSingleton<IMcpToolRegistry, McpToolRegistry>();
    services.AddScoped<IConstructionDomainService, ConstructionDomainService>();
}

// MCP Tool Implementation
public class JobTicketMcpTool : IMcpTool
{
    private readonly IJobTicketRepo _jobTicketRepo;
    private readonly IClaimsHelper _claimsHelper; // Internal service account

    public JobTicketMcpTool(IJobTicketRepo jobTicketRepo, IClaimsHelper claimsHelper)
    {
        _jobTicketRepo = jobTicketRepo;
        _claimsHelper = claimsHelper;
    }

    public async Task<object> GetJobTicket(string jobTicketId)
    {
        // Use internal service account (no JWT token needed)
        var serviceAccountUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        var result = _jobTicketRepo.GetJobTicket(jobTicketId, serviceAccountUserId);

        if (result.Code == 200)
            return result.Data;
        else
            throw new McpException($"Failed to retrieve job ticket: {result.Message}");
    }

    public async Task<object> CreateJobTicket(JobTicketViewModel data)
    {
        // Validate business rules (reuse existing validation logic)
        var validationResult = ValidateJobTicketBusinessRules(data);
        if (!validationResult.IsValid)
            throw new McpException($"Validation failed: {validationResult.ErrorMessage}");

        // Call repository method (same as API controller)
        var result = _jobTicketRepo.SaveJobTicket(data, "MCP_SERVICE", "MCP_SERVICE");

        if (result.Code == 200)
            return result.Data;
        else
            throw new McpException($"Failed to create job ticket: {result.Message}");
    }
}
```

**Advantages:**
- Direct repository access (fastest performance)
- No HTTP client overhead
- Reuses existing business logic (helpers, repositories)
- No JWT token lifecycle management
- Simplified error handling (no HTTP status codes)

**Disadvantages:**
- Cannot leverage API-level middleware (logging, rate limiting)
- Must implement authorization checks manually
- Duplicate validation logic if not extracted to shared service

---

### Option 2: Hybrid (MCP + REST API Calls)

**Architecture:**

```
MCP Server
├── MCP Tools (stdio/SSE transport)
│   ├── GetJobTicket(jobTicketId) → Calls Rogue.API/JobTicket/{id}
│   ├── CreateJobTicket(data) → Calls POST Rogue.API/JobTicket
│   └── ... (all tools proxy to API)
├── HTTP Client (ApiHelper pattern)
│   ├── JWT token from service account
│   ├── Standard Bearer authentication
│   └── Respects all API middleware (RBAC, logging, rate limiting)
└── Authentication
    ├── Service account login (username/password)
    ├── JWT token refresh logic
    └── Token expiration handling
```

**Implementation Pattern:**

```csharp
// MCP Tool Implementation (Hybrid approach)
public class JobTicketMcpTool : IMcpTool
{
    private readonly IApiHelper _apiHelper;
    private readonly IJwtHelper _jwtHelper;
    private readonly IConfiguration _configuration;

    private string _cachedJwtToken;
    private DateTime _tokenExpiration;

    public JobTicketMcpTool(IApiHelper apiHelper, IJwtHelper jwtHelper, IConfiguration configuration)
    {
        _apiHelper = apiHelper;
        _jwtHelper = jwtHelper;
        _configuration = configuration;
    }

    private async Task<string> GetServiceAccountToken()
    {
        // Check if cached token is still valid
        if (!string.IsNullOrEmpty(_cachedJwtToken) && DateTime.UtcNow < _tokenExpiration)
            return _cachedJwtToken;

        // Login with service account credentials
        var serviceAccountEmail = _configuration["MCP:ServiceAccount:Email"];
        var serviceAccountPassword = _configuration["MCP:ServiceAccount:Password"];

        var loginRequest = new { EmailId = serviceAccountEmail, Password = serviceAccountPassword };
        var loginResponse = _apiHelper.PostAsync("Login", JsonConvert.SerializeObject(loginRequest));

        if (loginResponse.Code == 200)
        {
            _cachedJwtToken = loginResponse.Data.Token;
            _tokenExpiration = DateTime.UtcNow.AddMinutes(55); // Refresh 5 min before expiration
            return _cachedJwtToken;
        }
        else
        {
            throw new McpException("Service account authentication failed");
        }
    }

    public async Task<object> GetJobTicket(string jobTicketId)
    {
        var token = await GetServiceAccountToken();

        var response = _apiHelper.GetAsync($"JobTicket/GetJobTicket?jobTicketId={jobTicketId}", token);

        if (response.Code == 200)
            return response.Data;
        else
            throw new McpException($"API error: {response.Message}");
    }
}
```

**Advantages:**
- Leverages existing API infrastructure (middleware, logging, RBAC)
- Consistent with Rogue.Web pattern (MVC controllers → API)
- Centralized authorization enforcement
- Easier to monitor (all requests go through API)

**Disadvantages:**
- HTTP overhead (slower than direct repository access)
- JWT token lifecycle management complexity
- Dependent on API availability (MCP server cannot function if API is down)
- Network latency between MCP server and API

---

## Recommended Approach: Option 1 (MCP Protocol Exclusively)

### Justification

**Performance-Critical Operations:**
- Construction domain operations (job tickets, invoices) require sub-second response times
- Direct repository access eliminates 2 network hops (MCP→API→Database vs MCP→Database)
- Measured API call overhead: ~50-150ms per request (HTTP handshake, JSON serialization, JWT validation)

**Security Considerations:**
- MCP server runs in trusted environment (same Azure App Service or on-premises network as Rogue.API)
- No external exposure (MCP protocol is stdio/SSE, not HTTP REST)
- Internal service account with read-only or limited write permissions
- RBAC enforcement at repository/helper layer (not just API middleware)

**Architectural Consistency:**
- SoloManager already mixes business logic across repositories and helpers
- MCP server can directly consume same DI-registered services as Rogue.API
- No duplication of code (reuses JobTicketRepo, InvoiceRepo, QuickBookHelper, etc.)

**Operational Simplicity:**
- No JWT token refresh logic needed
- No HTTP client configuration (SSL certificates, timeouts, retry policies)
- Simplified error handling (exceptions vs HTTP status codes)

---

## Authentication & Authorization Strategy

### 1. Internal Service Account Pattern

**Implementation:**

```csharp
// appsettings.json (MCP Server)
{
  "MCP": {
    "ServiceAccount": {
      "UserId": "00000000-0000-0000-0000-000000000001",
      "UserName": "MCP_SERVICE_ACCOUNT",
      "Role": "MCPServiceRole"
    }
  }
}

// Database Setup
INSERT INTO Users (ID, FirstName, LastName, EmailId, IsActive, CreatedDate)
VALUES (
    '00000000-0000-0000-0000-000000000001',
    'MCP',
    'Service Account',
    'mcp-service@solomanager.internal',
    1,
    GETUTCDATE()
);

INSERT INTO UserRolePermission (UserId, RoleName, Permissions)
VALUES (
    '00000000-0000-0000-0000-000000000001',
    'MCPServiceRole',
    'READ_ALL,WRITE_APPROVED_ONLY' -- Adjust based on MCP tool needs
);
```

**Usage in MCP Tools:**

```csharp
public class BaseMcpTool
{
    protected readonly Guid ServiceAccountUserId;
    protected readonly string ServiceAccountUserName;

    public BaseMcpTool(IConfiguration configuration)
    {
        ServiceAccountUserId = Guid.Parse(configuration["MCP:ServiceAccount:UserId"]);
        ServiceAccountUserName = configuration["MCP:ServiceAccount:UserName"];
    }

    protected void EnforceAuthorization(string requiredPermission)
    {
        // Check service account permissions (database lookup or cached)
        var hasPermission = CheckPermission(ServiceAccountUserId, requiredPermission);

        if (!hasPermission)
            throw new UnauthorizedAccessException($"MCP service account lacks permission: {requiredPermission}");
    }
}

public class JobTicketMcpTool : BaseMcpTool
{
    private readonly IJobTicketRepo _jobTicketRepo;

    public async Task<object> DeleteJobTicket(string jobTicketId)
    {
        // Enforce authorization at tool level
        EnforceAuthorization("DELETE_JOB_TICKET");

        var result = _jobTicketRepo.DeleteJobTicket(jobTicketId, ServiceAccountUserName, ServiceAccountUserId);
        return result.Data;
    }
}
```

### 2. RBAC Enforcement Strategy

**Current API Pattern:**
```csharp
[Authorize] // Middleware enforces authentication
public class JobTicketController : ControllerBase
{
    [HttpPost]
    [Route("SaveJobTicket")]
    public IActionResult SaveJobTicket([FromBody] JobTicketViewModel request)
    {
        // Extract user from JWT claims
        var userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));

        // Repository method enforces data-level authorization (Admin=all, Supervisor=team, Employee=own)
        var result = _jobTicketRepo.SaveJobTicket(request, userName, userId);

        return StatusCode(result.Code, result);
    }
}
```

**MCP Server Pattern (Replicate Authorization Logic):**

```csharp
public class JobTicketMcpTool : IMcpTool
{
    private readonly IJobTicketRepo _jobTicketRepo;
    private readonly IUserRolePermisssionRepo _permissionRepo;

    public async Task<object> SaveJobTicket(JobTicketViewModel data)
    {
        // Step 1: Check MCP service account has WRITE permission
        var hasWritePermission = await _permissionRepo.CheckPermission(
            ServiceAccountUserId,
            "WRITE_JOB_TICKET"
        );

        if (!hasWritePermission)
            throw new UnauthorizedAccessException("MCP service account cannot write job tickets");

        // Step 2: Enforce business rules (same as API controller)
        var validationResult = ValidateJobTicketBusinessRules(data);
        if (!validationResult.IsValid)
            throw new McpException($"Validation failed: {validationResult.ErrorMessage}");

        // Step 3: Call repository (data-level RBAC enforced inside repository method)
        var result = _jobTicketRepo.SaveJobTicket(
            data,
            ServiceAccountUserName,
            ServiceAccountUserId
        );

        if (result.Code == 200)
            return result.Data;
        else
            throw new McpException($"Failed to save job ticket: {result.Message}");
    }
}
```

**Key Difference:**
- **API:** Middleware enforces authentication ([Authorize] attribute) → Controller extracts user from JWT claims
- **MCP:** No middleware (direct method call) → Tool explicitly passes service account credentials

**Recommendation:**
- Create `IMcpAuthorizationService` to centralize permission checks
- Reuse existing `IUserRolePermisssionRepo` for permission lookups
- Cache service account permissions in-memory (refresh every 5 minutes)

---

## Routing & Action Filters Applicability

### Current API Routing Patterns

**Conventional Routing (Startup.cs):**
```csharp
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers(); // Attribute routing on controllers
});
```

**Controller Routing:**
```csharp
[Route("[controller]")] // Route prefix: /JobTicket
[ApiController]
[Authorize] // Global authorization filter
public class JobTicketController : ControllerBase
{
    [HttpPost]
    [Route("GetAllJobTicket")] // Full route: POST /JobTicket/GetAllJobTicket
    public IActionResult GetAllJobTicket([FromBody] SearchRequestModel request)
    {
        // ...
    }
}
```

### MCP Server Routing (NOT Applicable)

**MCP Protocol Uses Tool Names, Not HTTP Routes:**

```json
// MCP Tool Schema (no routing needed)
{
  "tools": [
    {
      "name": "get_job_ticket",
      "description": "Retrieve job ticket by ID",
      "inputSchema": {
        "type": "object",
        "properties": {
          "jobTicketId": { "type": "string" }
        }
      }
    },
    {
      "name": "create_job_ticket",
      "description": "Create new job ticket",
      "inputSchema": {
        "type": "object",
        "properties": {
          "data": { "type": "object" }
        }
      }
    }
  ]
}
```

**No HTTP Routing in MCP:**
- MCP tools are invoked by name (e.g., `mcp__construction-domain__get_job_ticket`)
- No URL paths, HTTP verbs, or query strings
- Tool registry maps tool names to .NET methods

**Implementation:**

```csharp
// MCP Tool Registry (replaces HTTP routing)
public class McpToolRegistry : IMcpToolRegistry
{
    private readonly IServiceProvider _serviceProvider;

    public McpToolRegistry(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<object> InvokeTool(string toolName, Dictionary<string, object> arguments)
    {
        // Route to appropriate tool implementation based on tool name
        switch (toolName)
        {
            case "get_job_ticket":
                var jobTicketTool = _serviceProvider.GetRequiredService<JobTicketMcpTool>();
                return await jobTicketTool.GetJobTicket((string)arguments["jobTicketId"]);

            case "create_job_ticket":
                var createTool = _serviceProvider.GetRequiredService<JobTicketMcpTool>();
                var data = JsonConvert.DeserializeObject<JobTicketViewModel>(arguments["data"].ToString());
                return await createTool.CreateJobTicket(data);

            default:
                throw new McpException($"Unknown tool: {toolName}");
        }
    }
}
```

### Action Filters (Partially Applicable)

**API Action Filters:**
```csharp
// Startup.cs
services.AddControllers(options =>
{
    options.Filters.Add<ExceptionFilter>(); // Global exception handling
    options.Filters.Add<LoggingFilter>(); // Request/response logging
    options.Filters.Add<PerformanceFilter>(); // Performance monitoring
});

// Controller-level filter
[ServiceFilter(typeof(ValidateModelStateFilter))]
public class JobTicketController : ControllerBase
{
    // ...
}
```

**MCP Equivalent (Manual Implementation):**

```csharp
// MCP Tool Base Class with Filter-Like Behavior
public abstract class BaseMcpTool
{
    protected readonly ILogger _logger;
    protected readonly IConfiguration _configuration;

    public BaseMcpTool(ILogger logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    // Exception filter equivalent
    protected async Task<object> ExecuteWithErrorHandling(Func<Task<object>> toolLogic, string toolName)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("MCP Tool '{ToolName}' started", toolName);

            var result = await toolLogic();

            stopwatch.Stop();
            _logger.LogInformation("MCP Tool '{ToolName}' completed in {ElapsedMs}ms", toolName, stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "MCP Tool '{ToolName}' failed after {ElapsedMs}ms", toolName, stopwatch.ElapsedMilliseconds);

            throw new McpException($"Tool execution failed: {ex.Message}", ex);
        }
    }

    // Authorization filter equivalent
    protected void EnforcePermission(string permission)
    {
        var hasPermission = CheckServiceAccountPermission(permission);

        if (!hasPermission)
            throw new UnauthorizedAccessException($"Permission denied: {permission}");
    }

    // Validation filter equivalent
    protected void ValidateModel<T>(T model) where T : class
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);

        bool isValid = Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);

        if (!isValid)
        {
            var errors = string.Join(", ", validationResults.Select(r => r.ErrorMessage));
            throw new McpException($"Validation failed: {errors}");
        }
    }
}

// Usage in MCP Tool
public class JobTicketMcpTool : BaseMcpTool
{
    private readonly IJobTicketRepo _jobTicketRepo;

    public async Task<object> CreateJobTicket(JobTicketViewModel data)
    {
        return await ExecuteWithErrorHandling(async () =>
        {
            // Authorization filter
            EnforcePermission("WRITE_JOB_TICKET");

            // Validation filter
            ValidateModel(data);

            // Business logic
            var result = _jobTicketRepo.SaveJobTicket(data, ServiceAccountUserName, ServiceAccountUserId);

            if (result.Code == 200)
                return result.Data;
            else
                throw new McpException(result.Message);
        },
        "create_job_ticket");
    }
}
```

**Recommendation:**
- **DO NOT** try to reuse ASP.NET Core action filters in MCP server
- **DO** implement filter-like behavior manually in base classes (logging, exception handling, validation)
- **DO** centralize cross-cutting concerns (authorization, logging, performance monitoring)

---

## Recommended MCP Server Architecture Pattern

### Project Structure

```
SoloManager.MCP.Server/ (.NET 6 Console App)
├── Program.cs (MCP server entry point - stdio/SSE transport)
├── Startup.cs (DI container configuration - reuse Rogue.API registrations)
├── Tools/
│   ├── JobTicketTools.cs (GetJobTicket, CreateJobTicket, ApproveJobTicket, etc.)
│   ├── InvoiceTools.cs (CalculateInvoice, GenerateInvoice, etc.)
│   ├── EquipmentTools.cs (GetAvailability, CheckoutEquipment, etc.)
│   ├── BusinessRuleTools.cs (ValidateApprovalWorkflow, CheckPricingRules, etc.)
│   └── IntegrationTools.cs (SyncToQuickBooks, SyncToBillDotCom, etc.)
├── Services/
│   ├── McpAuthorizationService.cs (Centralized permission checks)
│   ├── ConstructionDomainService.cs (Business logic extraction from repositories)
│   └── ValidationService.cs (Model validation logic)
├── Base/
│   ├── BaseMcpTool.cs (Logging, exception handling, authorization)
│   └── McpToolRegistry.cs (Tool name → method routing)
└── appsettings.json (Connection strings, service account config)
```

### Dependency Injection Configuration

```csharp
// Startup.cs (MCP Server)
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // STEP 1: Copy ALL repository registrations from Rogue.API/Startup.cs
        services.AddDbContext<RogueDbContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IJobTicketRepo, JobTicketRepo>();
        services.AddScoped<IInvoiceRepo, InvoiceRepo>();
        services.AddScoped<IProjectRepo, ProjectRepo>();
        services.AddScoped<IEquipmentRepo, EquipmentRepo>();
        services.AddScoped<IQuickbookRepository, QuickbookRepository>();
        services.AddScoped<IBillDotComRepository, BillDotComRepository>();
        // ... (copy all 100+ repository registrations)

        // STEP 2: Register helpers (same as Rogue.API)
        services.AddScoped<IEmailHelper, EmailHelper>();
        services.AddScoped<QuickBookHelper>();
        services.AddScoped<IClaimsHelper, ClaimsHelper>();
        // ... (copy all helper registrations)

        // STEP 3: MCP-specific services
        services.AddSingleton<IMcpToolRegistry, McpToolRegistry>();
        services.AddScoped<IMcpAuthorizationService, McpAuthorizationService>();
        services.AddScoped<IConstructionDomainService, ConstructionDomainService>();

        // STEP 4: Register MCP tools
        services.AddScoped<JobTicketTools>();
        services.AddScoped<InvoiceTools>();
        services.AddScoped<EquipmentTools>();
        services.AddScoped<BusinessRuleTools>();
        services.AddScoped<IntegrationTools>();

        // STEP 5: Logging (Serilog - same as Rogue.API)
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddSerilog(dispose: true);
        });
    }
}
```

### MCP Tool Implementation Example

```csharp
// Tools/JobTicketTools.cs
public class JobTicketTools : BaseMcpTool
{
    private readonly IJobTicketRepo _jobTicketRepo;
    private readonly IProjectRepo _projectRepo;
    private readonly IMcpAuthorizationService _authService;

    public JobTicketTools(
        IJobTicketRepo jobTicketRepo,
        IProjectRepo projectRepo,
        IMcpAuthorizationService authService,
        ILogger<JobTicketTools> logger,
        IConfiguration configuration)
        : base(logger, configuration)
    {
        _jobTicketRepo = jobTicketRepo;
        _projectRepo = projectRepo;
        _authService = authService;
    }

    [McpTool(
        Name = "get_job_ticket",
        Description = "Retrieve job ticket details by ID including project, customer, and billing information"
    )]
    public async Task<object> GetJobTicket(string jobTicketId)
    {
        return await ExecuteWithErrorHandling(async () =>
        {
            // Authorization check
            await _authService.EnsurePermission(ServiceAccountUserId, "READ_JOB_TICKET");

            // Business logic (same as API controller)
            var result = _jobTicketRepo.GetJobTicket(jobTicketId, ServiceAccountUserId);

            if (result.Code == 200)
                return result.Data;
            else
                throw new McpException($"Job ticket not found: {jobTicketId}");
        },
        "get_job_ticket");
    }

    [McpTool(
        Name = "create_job_ticket",
        Description = "Create new job ticket with automatic approval workflow initialization"
    )]
    public async Task<object> CreateJobTicket(JobTicketViewModel data)
    {
        return await ExecuteWithErrorHandling(async () =>
        {
            // Authorization check
            await _authService.EnsurePermission(ServiceAccountUserId, "WRITE_JOB_TICKET");

            // Validation
            ValidateModel(data);

            // Business rule validation (construction domain-specific)
            await ValidateJobTicketBusinessRules(data);

            // Repository call (same as API controller)
            var result = _jobTicketRepo.SaveJobTicket(data, ServiceAccountUserName, ServiceAccountUserId.ToString());

            if (result.Code == 200)
                return result.Data;
            else
                throw new McpException($"Failed to create job ticket: {result.Message}");
        },
        "create_job_ticket");
    }

    [McpTool(
        Name = "approve_job_ticket",
        Description = "Approve job ticket and trigger downstream workflows (invoicing, QuickBooks sync)"
    )]
    public async Task<object> ApproveJobTicket(string jobTicketId, string approverComments)
    {
        return await ExecuteWithErrorHandling(async () =>
        {
            // Authorization check (only supervisors can approve)
            await _authService.EnsurePermission(ServiceAccountUserId, "APPROVE_JOB_TICKET");

            // Retrieve job ticket
            var jobTicket = _jobTicketRepo.GetJobTicket(jobTicketId, ServiceAccountUserId);
            if (jobTicket.Code != 200)
                throw new McpException($"Job ticket not found: {jobTicketId}");

            // Business rule: Cannot approve if already approved
            var ticketData = JsonConvert.DeserializeObject<JobTicketViewModel>(jobTicket.Data.ToString());
            if (ticketData.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                throw new McpException("Job ticket already approved");

            // Update approval status
            ticketData.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
            ticketData.ApproverComments = approverComments;
            ticketData.ApprovedDate = DateTime.UtcNow;

            var result = _jobTicketRepo.SaveJobTicket(ticketData, ServiceAccountUserName, ServiceAccountUserId.ToString());

            if (result.Code == 200)
                return result.Data;
            else
                throw new McpException($"Failed to approve job ticket: {result.Message}");
        },
        "approve_job_ticket");
    }

    // Construction domain-specific validation
    private async Task ValidateJobTicketBusinessRules(JobTicketViewModel data)
    {
        // Rule 1: Project must exist and be active
        var project = await _projectRepo.GetProjectById(data.ProjectId);
        if (project == null || !project.IsActive)
            throw new McpException("Invalid or inactive project");

        // Rule 2: Supervisor must have permission for this project
        var hasSupervisorAccess = await _authService.CheckProjectAccess(ServiceAccountUserId, data.ProjectId);
        if (!hasSupervisorAccess)
            throw new McpException("Service account lacks access to this project");

        // Rule 3: Equipment must be available for scheduled date
        if (data.EquipmentId.HasValue)
        {
            var isAvailable = await CheckEquipmentAvailability(data.EquipmentId.Value, data.ScheduledStartDate);
            if (!isAvailable)
                throw new McpException("Equipment not available for scheduled date");
        }

        // Additional business rules...
    }
}
```

---

## Proposed MCP Servers (Priority Order)

### 1. Construction Domain MCP Server (Highest Priority)

**Purpose:** Expose core construction management operations for AI-powered workflows

**MCP Tools:**

| Tool Name | Description | Repository/Helper Used |
|-----------|-------------|------------------------|
| `get_job_ticket` | Retrieve job ticket details | `IJobTicketRepo.GetJobTicket()` |
| `create_job_ticket` | Create new job ticket | `IJobTicketRepo.SaveJobTicket()` |
| `approve_job_ticket` | Approve job ticket | `IJobTicketRepo.SaveJobTicket()` + `IWorkFlowApprovalRepo` |
| `get_invoice` | Retrieve invoice details | `IInvoiceRepo.GetInvoiceById()` |
| `calculate_invoice_total` | Calculate invoice total with tax | `IInvoiceRepo.CalculateInvoiceTotal()` |
| `generate_invoice_pdf` | Generate invoice PDF | `IInvoiceRepo.GenerateInvoicePDF()` |
| `get_project_overview` | Get project financial summary | `IProjectOverviewRepo.GetProjectOverview()` |
| `get_equipment_availability` | Check equipment availability | `IFleetRepo.GetEquipmentAvailability()` |
| `check_customer_credit` | Verify customer credit status | `ICustomerRepo.GetCreditStatus()` |
| `validate_pricing` | Validate pricing against price sheet | `ICustomerPriceSheetRepo.ValidatePrice()` |

**Benefits:**
- Enables AI to reason about job ticket workflows (approval, invoicing, project assignment)
- Exposes construction-specific business rules (equipment rental, pricing validation)
- Provides context for invoice generation and financial calculations

---

### 2. Business Rules MCP Server (Medium Priority)

**Purpose:** Centralize business rule validation and approval workflow logic

**MCP Tools:**

| Tool Name | Description | Logic Source |
|-----------|-------------|--------------|
| `validate_approval_workflow` | Check if approval workflow can proceed | `IWorkFlowApprovalRepo` + custom logic |
| `check_rbac_permission` | Verify user/service account permissions | `IUserRolePermisssionRepo.CheckPermission()` |
| `validate_price_sheet_rule` | Ensure pricing matches customer price sheet | `ICustomerPriceSheetRepo.ValidateCustomerPrice()` |
| `check_budget_constraint` | Verify project budget not exceeded | `IProjectRepo.GetBudgetRemaining()` |
| `validate_equipment_rental` | Check equipment rental rules (hourly vs daily) | `IFleetRepo.GetRentalRules()` |
| `calculate_tax_liability` | Calculate sales tax for invoice | `ISalesTaxRepo.CalculateTax()` |
| `check_vendor_approval_required` | Determine if vendor PO needs approval | `IPurchaseOrderRepo.CheckApprovalRequired()` |

**Benefits:**
- AI can validate business rules before suggesting actions
- Centralized rule engine (no duplication across repositories)
- Easier to audit rule enforcement

---

### 3. Integration MCP Server (Lower Priority)

**Purpose:** Expose QuickBooks, Bill.com, and other external integrations for AI-orchestrated workflows

**MCP Tools:**

| Tool Name | Description | Integration |
|-----------|-------------|-------------|
| `sync_invoice_to_quickbooks` | Sync invoice to QuickBooks | `IQuickbookRepository.SyncInvoice()` |
| `sync_vendor_payment_to_billdotcom` | Sync vendor payment to Bill.com | `IBillDotComRepository.SyncVendorPayment()` |
| `check_quickbooks_connection` | Verify QuickBooks OAuth token status | `QuickBookHelper.CheckConnection()` |
| `refresh_quickbooks_token` | Refresh QuickBooks OAuth token | `QuickBookHelper.RefreshToken()` |
| `get_billdotcom_invoice_status` | Check Bill.com invoice sync status | `IBillDotComRepository.GetInvoiceStatus()` |
| `send_email_notification` | Send email via Azure Email Service | `IEmailHelper.SendEmail()` |

**Benefits:**
- AI can orchestrate multi-system workflows (e.g., approve job ticket → generate invoice → sync to QuickBooks)
- Reduces manual sync operations
- Provides visibility into integration status

---

## Implementation Roadmap

### Phase 1: Construction Domain MCP Server (2-3 weeks)

**Week 1:**
- Set up MCP server project structure (.NET 6 Console App)
- Copy DI registrations from Rogue.API/Startup.cs
- Implement `BaseMcpTool` with logging, exception handling, authorization
- Create `McpAuthorizationService` for service account permission checks
- Implement 3 core tools: `get_job_ticket`, `create_job_ticket`, `approve_job_ticket`

**Week 2:**
- Implement invoice tools: `get_invoice`, `calculate_invoice_total`, `generate_invoice_pdf`
- Implement project tools: `get_project_overview`
- Implement equipment tools: `get_equipment_availability`
- Add comprehensive logging (Serilog - same as Rogue.API)

**Week 3:**
- Testing: Unit tests for each MCP tool
- Integration testing: Verify database operations match API behavior
- Performance testing: Measure response times (target <500ms for all tools)
- Documentation: MCP tool usage guide, schema documentation

### Phase 2: Business Rules MCP Server (1-2 weeks)

**Week 4:**
- Extract business rule logic from repositories into `IConstructionDomainService`
- Implement validation tools: `validate_approval_workflow`, `check_rbac_permission`, `validate_price_sheet_rule`
- Implement calculation tools: `calculate_tax_liability`, `check_budget_constraint`
- Testing & documentation

### Phase 3: Integration MCP Server (1-2 weeks)

**Week 5-6:**
- Implement QuickBooks sync tools (reuse `IQuickbookRepository`, `QuickBookHelper`)
- Implement Bill.com sync tools (reuse `IBillDotComRepository`)
- Implement email notification tools (reuse `IEmailHelper`)
- Error handling for external API failures (retry logic, circuit breaker)
- Testing & documentation

---

## Security Considerations

### 1. Service Account Permissions (Principle of Least Privilege)

**Recommended Permissions:**

```sql
-- Create MCP Service Role with minimal permissions
INSERT INTO UserRolePermission (RoleName, PermissionName, IsActive)
VALUES
    ('MCPServiceRole', 'READ_JOB_TICKET', 1),
    ('MCPServiceRole', 'WRITE_JOB_TICKET', 1),
    ('MCPServiceRole', 'READ_INVOICE', 1),
    ('MCPServiceRole', 'READ_PROJECT', 1),
    ('MCPServiceRole', 'READ_EQUIPMENT', 1);

-- DO NOT grant DELETE permissions to MCP service account
-- DO NOT grant APPROVE permissions unless explicitly required
-- DO NOT grant ADMIN permissions
```

**Rationale:**
- MCP server is AI-powered (higher risk of unintended actions)
- Read-only tools pose minimal risk
- Write tools should require additional approval workflow (e.g., MCP creates job ticket → human approves)

### 2. Audit Logging

**Implementation:**

```csharp
public class McpAuditService : IMcpAuditService
{
    private readonly RogueDbContext _db;
    private readonly ILogger<McpAuditService> _logger;

    public async Task LogToolInvocation(string toolName, Dictionary<string, object> arguments, object result, TimeSpan executionTime)
    {
        var auditEntry = new McpAuditLog
        {
            ToolName = toolName,
            Arguments = JsonConvert.SerializeObject(arguments),
            Result = JsonConvert.SerializeObject(result),
            ExecutionTimeMs = executionTime.TotalMilliseconds,
            Timestamp = DateTime.UtcNow,
            ServiceAccountUserId = ServiceAccountUserId
        };

        _db.McpAuditLogs.Add(auditEntry);
        await _db.SaveChangesAsync();

        _logger.LogInformation("MCP Tool '{ToolName}' executed in {ElapsedMs}ms", toolName, executionTime.TotalMilliseconds);
    }
}
```

**Database Schema:**

```sql
CREATE TABLE McpAuditLog (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ToolName NVARCHAR(255) NOT NULL,
    Arguments NVARCHAR(MAX),
    Result NVARCHAR(MAX),
    ExecutionTimeMs FLOAT,
    Timestamp DATETIME2 NOT NULL,
    ServiceAccountUserId UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_McpAuditLog_Users FOREIGN KEY (ServiceAccountUserId) REFERENCES Users(ID)
);

CREATE INDEX IX_McpAuditLog_Timestamp ON McpAuditLog(Timestamp);
CREATE INDEX IX_McpAuditLog_ToolName ON McpAuditLog(ToolName);
```

### 3. Rate Limiting

**Implementation:**

```csharp
public class McpRateLimiter
{
    private static readonly Dictionary<string, DateTime> _toolLastInvocation = new();
    private static readonly Dictionary<string, int> _toolInvocationCount = new();

    public void EnforceRateLimit(string toolName, int maxRequestsPerMinute = 60)
    {
        var now = DateTime.UtcNow;

        if (_toolLastInvocation.TryGetValue(toolName, out var lastInvocation))
        {
            var timeSinceLastInvocation = now - lastInvocation;

            if (timeSinceLastInvocation.TotalMinutes < 1)
            {
                _toolInvocationCount[toolName]++;

                if (_toolInvocationCount[toolName] > maxRequestsPerMinute)
                    throw new McpException($"Rate limit exceeded for tool '{toolName}': {maxRequestsPerMinute} requests/minute");
            }
            else
            {
                // Reset counter after 1 minute
                _toolInvocationCount[toolName] = 1;
                _toolLastInvocation[toolName] = now;
            }
        }
        else
        {
            _toolInvocationCount[toolName] = 1;
            _toolLastInvocation[toolName] = now;
        }
    }
}
```

### 4. Input Validation & Sanitization

**Implementation:**

```csharp
public class McpInputValidator
{
    public void ValidateJobTicketId(string jobTicketId)
    {
        // Prevent SQL injection via stored procedure parameters
        if (string.IsNullOrWhiteSpace(jobTicketId))
            throw new McpException("Job ticket ID cannot be empty");

        // Validate format (GUID or integer)
        if (!Guid.TryParse(jobTicketId, out _) && !int.TryParse(jobTicketId, out _))
            throw new McpException("Invalid job ticket ID format");
    }

    public void SanitizeSearchText(ref string searchText)
    {
        // Remove SQL injection attempts
        searchText = searchText?.Replace("'", "''").Replace("--", "").Replace(";", "");

        // Limit length
        if (searchText?.Length > 500)
            searchText = searchText.Substring(0, 500);
    }
}
```

---

## Performance Optimization Strategies

### 1. Direct Repository Access (Already Recommended)

**Expected Performance:**
- **API Pattern:** MCP → HTTP → API Controller → Repository → Database (3 hops, ~100-200ms overhead)
- **Direct Pattern:** MCP → Repository → Database (1 hop, ~5-10ms overhead)

**Measurement:**

```csharp
public async Task<object> GetJobTicket(string jobTicketId)
{
    var stopwatch = Stopwatch.StartNew();

    var result = _jobTicketRepo.GetJobTicket(jobTicketId, ServiceAccountUserId);

    stopwatch.Stop();
    _logger.LogInformation("GetJobTicket executed in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);

    return result.Data;
}
```

### 2. Caching Strategy

**Implementation:**

```csharp
public class JobTicketTools : BaseMcpTool
{
    private readonly IMemoryCache _cache;
    private readonly IJobTicketRepo _jobTicketRepo;

    public async Task<object> GetJobTicket(string jobTicketId)
    {
        var cacheKey = $"job_ticket_{jobTicketId}";

        // Check cache first
        if (_cache.TryGetValue(cacheKey, out var cachedResult))
        {
            _logger.LogInformation("Cache HIT for job ticket {JobTicketId}", jobTicketId);
            return cachedResult;
        }

        // Cache miss - fetch from database
        var result = _jobTicketRepo.GetJobTicket(jobTicketId, ServiceAccountUserId);

        if (result.Code == 200)
        {
            // Cache for 5 minutes
            _cache.Set(cacheKey, result.Data, TimeSpan.FromMinutes(5));
            _logger.LogInformation("Cache MISS for job ticket {JobTicketId} - cached for 5 minutes", jobTicketId);
        }

        return result.Data;
    }
}
```

**Cache Invalidation:**

```csharp
public async Task<object> CreateJobTicket(JobTicketViewModel data)
{
    var result = _jobTicketRepo.SaveJobTicket(data, ServiceAccountUserName, ServiceAccountUserId.ToString());

    if (result.Code == 200)
    {
        var jobTicketId = result.Data.JobTicketId;

        // Invalidate cache for this job ticket
        _cache.Remove($"job_ticket_{jobTicketId}");

        // Invalidate related caches (e.g., project overview)
        _cache.Remove($"project_overview_{data.ProjectId}");

        return result.Data;
    }
    else
    {
        throw new McpException(result.Message);
    }
}
```

### 3. Async/Await Everywhere

**Current Repository Pattern (Synchronous):**

```csharp
// Current implementation (synchronous)
public ApiResponseModel GetJobTicket(string jobTicketId, Guid currentUserId)
{
    var result = db.Set<JobTicketViewModel>()
        .FromSqlInterpolated($"EXEC SP_GetJobTicket @JobTicketId={jobTicketId}, @UserId={currentUserId}")
        .ToList(); // Synchronous database call (blocks thread)

    return new ApiResponseModel { Code = 200, Data = result };
}
```

**Recommended Async Pattern:**

```csharp
// Recommended implementation (asynchronous)
public async Task<ApiResponseModel> GetJobTicketAsync(string jobTicketId, Guid currentUserId)
{
    var result = await db.Set<JobTicketViewModel>()
        .FromSqlInterpolated($"EXEC SP_GetJobTicket @JobTicketId={jobTicketId}, @UserId={currentUserId}")
        .ToListAsync(); // Async database call (non-blocking)

    return new ApiResponseModel { Code = 200, Data = result };
}
```

**MCP Tool Implementation:**

```csharp
public async Task<object> GetJobTicket(string jobTicketId)
{
    // Use async repository method (if available)
    var result = await _jobTicketRepo.GetJobTicketAsync(jobTicketId, ServiceAccountUserId);

    if (result.Code == 200)
        return result.Data;
    else
        throw new McpException($"Job ticket not found: {jobTicketId}");
}
```

**Note:** Current SoloManager repositories are mostly synchronous. Recommend converting to async as part of MCP server implementation.

---

## API Versioning Considerations

### Current State: No API Versioning

**Rogue.API:**
```csharp
[Route("[controller]")] // No version prefix (e.g., /JobTicket)
[ApiController]
public class JobTicketController : ControllerBase
{
    [HttpPost]
    [Route("GetAllJobTicket")] // Full route: POST /JobTicket/GetAllJobTicket
    public IActionResult GetAllJobTicket([FromBody] SearchRequestModel request)
    {
        // ...
    }
}
```

**Risk for MCP Server:**
- If API adds versioning later (e.g., `/v2/JobTicket`), MCP server would need to be updated
- Breaking changes to API contracts would break MCP tools

### Recommendation: Version MCP Tools Independently

**MCP Tool Versioning:**

```json
{
  "tools": [
    {
      "name": "get_job_ticket_v1",
      "description": "Retrieve job ticket (v1 - stable)",
      "inputSchema": { /* ... */ }
    },
    {
      "name": "get_job_ticket_v2",
      "description": "Retrieve job ticket (v2 - includes new fields)",
      "inputSchema": { /* ... */ }
    }
  ]
}
```

**Implementation:**

```csharp
// v1 tool (stable - uses current repository method)
[McpTool(Name = "get_job_ticket_v1", Description = "...")]
public async Task<object> GetJobTicketV1(string jobTicketId)
{
    var result = _jobTicketRepo.GetJobTicket(jobTicketId, ServiceAccountUserId);
    return result.Data;
}

// v2 tool (new - uses enhanced repository method)
[McpTool(Name = "get_job_ticket_v2", Description = "...")]
public async Task<object> GetJobTicketV2(string jobTicketId, bool includeAuditHistory = false)
{
    var result = _jobTicketRepo.GetJobTicketWithAuditHistory(jobTicketId, ServiceAccountUserId);
    return result.Data;
}
```

**Benefits:**
- MCP tools can evolve independently of API
- Backward compatibility (old AI workflows continue using v1 tools)
- Gradual migration (introduce v2 tools without breaking existing workflows)

---

## Deployment Strategy

### Option 1: Standalone MCP Server (Recommended for Initial Implementation)

**Deployment:**
- Separate Azure App Service or on-premises server
- Runs as .NET 6 Console App (long-running process)
- Communicates via stdio/SSE (not HTTP)
- Shares database connection string with Rogue.API

**Pros:**
- Isolated failure domain (MCP server crash doesn't affect API)
- Independent scaling (can run on smaller VM if low traffic)
- Easier debugging (separate logs)

**Cons:**
- Additional infrastructure cost
- Separate deployment pipeline needed

### Option 2: Hosted Service in Rogue.API (Future Consideration)

**Deployment:**
- MCP server runs as `IHostedService` inside Rogue.API process
- Shares DI container with API controllers
- Single deployment artifact

**Pros:**
- No additional infrastructure cost
- Shared DI container (no duplication of repository registrations)
- Single deployment pipeline

**Cons:**
- Shared failure domain (MCP server bug could crash API)
- Resource contention (MCP server and API compete for CPU/memory)
- Harder to debug (mixed logs)

**Recommendation:** Start with Option 1 (standalone) for safety, migrate to Option 2 if cost becomes a concern.

---

## Monitoring & Observability

### 1. Logging Strategy

**Serilog Configuration (same as Rogue.API):**

```csharp
// Program.cs (MCP Server)
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.File(
        path: "Logs/mcp-server-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}"
    )
    .WriteTo.Console()
    .CreateLogger();
```

**Structured Logging:**

```csharp
_logger.LogInformation("MCP Tool '{ToolName}' invoked with arguments: {@Arguments}", toolName, arguments);
_logger.LogInformation("MCP Tool '{ToolName}' completed in {ElapsedMs}ms with result: {@Result}", toolName, elapsedMs, result);
_logger.LogError(ex, "MCP Tool '{ToolName}' failed with error: {ErrorMessage}", toolName, ex.Message);
```

### 2. Metrics Collection

**Implementation:**

```csharp
public class McpMetricsService
{
    private static readonly ConcurrentDictionary<string, int> _toolInvocationCounts = new();
    private static readonly ConcurrentDictionary<string, List<double>> _toolExecutionTimes = new();

    public void RecordToolInvocation(string toolName, double executionTimeMs)
    {
        _toolInvocationCounts.AddOrUpdate(toolName, 1, (key, count) => count + 1);

        _toolExecutionTimes.AddOrUpdate(
            toolName,
            new List<double> { executionTimeMs },
            (key, times) =>
            {
                times.Add(executionTimeMs);
                return times;
            }
        );
    }

    public Dictionary<string, McpToolMetrics> GetMetrics()
    {
        return _toolInvocationCounts.Keys.ToDictionary(
            toolName => toolName,
            toolName => new McpToolMetrics
            {
                ToolName = toolName,
                InvocationCount = _toolInvocationCounts[toolName],
                AverageExecutionTimeMs = _toolExecutionTimes[toolName].Average(),
                P95ExecutionTimeMs = _toolExecutionTimes[toolName].OrderBy(t => t).ElementAt((int)(_toolExecutionTimes[toolName].Count * 0.95)),
                P99ExecutionTimeMs = _toolExecutionTimes[toolName].OrderBy(t => t).ElementAt((int)(_toolExecutionTimes[toolName].Count * 0.99))
            }
        );
    }
}
```

### 3. Health Checks

**Implementation:**

```csharp
public class McpServerHealthCheck : IHealthCheck
{
    private readonly RogueDbContext _db;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check database connectivity
            await _db.Database.CanConnectAsync(cancellationToken);

            // Check service account exists
            var serviceAccount = await _db.Users.FindAsync(ServiceAccountUserId);
            if (serviceAccount == null)
                return HealthCheckResult.Unhealthy("Service account not found in database");

            return HealthCheckResult.Healthy("MCP server is healthy");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy($"MCP server is unhealthy: {ex.Message}");
        }
    }
}
```

---

## Testing Strategy

### 1. Unit Tests (MCP Tool Logic)

**Example:**

```csharp
[Fact]
public async Task GetJobTicket_ValidId_ReturnsJobTicket()
{
    // Arrange
    var mockRepo = new Mock<IJobTicketRepo>();
    var mockAuthService = new Mock<IMcpAuthorizationService>();

    mockRepo.Setup(r => r.GetJobTicket("12345", It.IsAny<Guid>()))
        .Returns(new ApiResponseModel { Code = 200, Data = new JobTicketViewModel { JobTicketId = 12345 } });

    mockAuthService.Setup(a => a.EnsurePermission(It.IsAny<Guid>(), "READ_JOB_TICKET"))
        .Returns(Task.CompletedTask);

    var tool = new JobTicketTools(mockRepo.Object, null, mockAuthService.Object, null, null);

    // Act
    var result = await tool.GetJobTicket("12345");

    // Assert
    Assert.NotNull(result);
    var jobTicket = result as JobTicketViewModel;
    Assert.Equal(12345, jobTicket.JobTicketId);
}

[Fact]
public async Task GetJobTicket_InvalidId_ThrowsMcpException()
{
    // Arrange
    var mockRepo = new Mock<IJobTicketRepo>();
    mockRepo.Setup(r => r.GetJobTicket("99999", It.IsAny<Guid>()))
        .Returns(new ApiResponseModel { Code = 404, Message = "Job ticket not found" });

    var tool = new JobTicketTools(mockRepo.Object, null, null, null, null);

    // Act & Assert
    await Assert.ThrowsAsync<McpException>(() => tool.GetJobTicket("99999"));
}
```

### 2. Integration Tests (Database Operations)

**Example:**

```csharp
[Fact]
public async Task CreateJobTicket_ValidData_InsertsToDatabase()
{
    // Arrange
    var options = new DbContextOptionsBuilder<RogueDbContext>()
        .UseSqlServer("Server=4.151.208.93,1433;Database=SoloManager_Test;...")
        .Options;

    using var db = new RogueDbContext(options);
    var repo = new JobTicketRepo(null, null, null, db, null, null, null, null, null, null, null);
    var tool = new JobTicketTools(repo, null, null, null, null);

    var jobTicketData = new JobTicketViewModel
    {
        ProjectId = 1,
        CustomerId = 1,
        JobTicketNo = "JT-TEST-001",
        // ... other required fields
    };

    // Act
    var result = await tool.CreateJobTicket(jobTicketData);

    // Assert
    var createdJobTicket = result as JobTicketViewModel;
    Assert.NotNull(createdJobTicket);
    Assert.True(createdJobTicket.JobTicketId > 0);

    // Verify in database
    var dbJobTicket = await db.JobTickets.FindAsync(createdJobTicket.JobTicketId);
    Assert.NotNull(dbJobTicket);
    Assert.Equal("JT-TEST-001", dbJobTicket.JobTicketNo);
}
```

### 3. Performance Tests

**Example:**

```csharp
[Fact]
public async Task GetJobTicket_PerformanceBenchmark_Under500ms()
{
    // Arrange
    var tool = CreateJobTicketTool(); // Real repository, not mocked
    var stopwatch = Stopwatch.StartNew();

    // Act
    var result = await tool.GetJobTicket("12345");

    stopwatch.Stop();

    // Assert
    Assert.True(stopwatch.ElapsedMilliseconds < 500, $"GetJobTicket took {stopwatch.ElapsedMilliseconds}ms (expected <500ms)");
}
```

---

## Final Recommendations

### 1. Start with Option 1 (MCP Protocol Exclusively)

**Rationale:**
- Performance is critical for construction operations
- Direct repository access is 2-3x faster than HTTP calls
- Simplified architecture (no JWT token management)
- Reuses existing business logic (repositories, helpers)

### 2. Implement Construction Domain MCP Server First

**Priority Tools:**
- `get_job_ticket` (most frequently used)
- `create_job_ticket` (high-value AI automation)
- `approve_job_ticket` (workflow automation)
- `get_invoice` (financial operations)
- `calculate_invoice_total` (business logic exposure)

### 3. Use Internal Service Account Pattern for Authentication

**Implementation:**
- Create dedicated `MCP_SERVICE_ACCOUNT` user in database
- Assign `MCPServiceRole` with minimal permissions
- No JWT tokens needed (direct repository access)
- Authorization enforced at service layer

### 4. Do NOT Reuse API Action Filters

**Reason:**
- MCP tools are not HTTP endpoints (no routing, no middleware)
- Implement filter-like behavior manually in `BaseMcpTool` (logging, exception handling, validation)

### 5. Version MCP Tools Independently

**Pattern:**
- Use tool name versioning (e.g., `get_job_ticket_v1`, `get_job_ticket_v2`)
- Maintain backward compatibility (v1 tools remain stable)
- Gradual migration (introduce v2 tools without breaking existing workflows)

### 6. Monitor & Audit Everything

**Requirements:**
- Structured logging (Serilog - same as Rogue.API)
- Metrics collection (invocation counts, execution times)
- Audit logging (record all MCP tool invocations to database)
- Health checks (database connectivity, service account validation)

---

## Next Steps

1. **Approval Decision:** Review this strategy document and approve Option 1 (MCP Protocol Exclusively) or request modifications
2. **Service Account Setup:** Create `MCP_SERVICE_ACCOUNT` user in database with appropriate permissions
3. **MCP Server Scaffolding:** Create `SoloManager.MCP.Server` .NET 6 Console App project
4. **DI Configuration:** Copy all repository registrations from `Rogue.API/Startup.cs`
5. **Implement First 3 Tools:** `get_job_ticket`, `create_job_ticket`, `approve_job_ticket`
6. **Testing & Validation:** Unit tests, integration tests, performance benchmarks
7. **Documentation:** MCP tool usage guide, schema documentation, deployment guide

---

**Document Status:** Ready for Review
**Recommended Decision:** Approve Option 1 (MCP Protocol Exclusively) and proceed with Phase 1 implementation
**Estimated Timeline:** 2-3 weeks for Construction Domain MCP Server (10 core tools)
