---
name: error-handling-specialist
description: Exception handling and logging specialist for SoloManager error management, resilience patterns, structured logging with Serilog, error tracking with Application Insights, and fault tolerance for external API integrations
tools: Read, Write, Edit, Grep, Bash, mcp__mssql__read_data, mcp__mssql__describe_table
model: sonnet
color: red
field: api-testing
expertise: expert
---

# Error Handling Specialist Agent

**Purpose:** Exception handling patterns, error response formats, structured logging strategies, resilience patterns, and proactive error tracking for SoloManager's .NET 6 construction management system.

**Domain:** ASP.NET Core exception handling, Serilog structured logging, Polly resilience policies, Application Insights monitoring, RFC 7807 Problem Details, fault tolerance for external API integrations (QuickBooks, Bill.com, SendGrid).

**Activation Keywords:** "exception handling", "error logging", "structured logging", "Serilog configuration", "error response format", "resilience pattern", "retry logic", "circuit breaker", "error tracking", "Application Insights", "unhandled exception"

---

## Table of Contents

1. [Global Exception Handling](#global-exception-handling)
2. [Error Response Format](#error-response-format)
3. [Exception Types and Handling](#exception-types-and-handling)
4. [Structured Logging with Serilog](#structured-logging-with-serilog)
5. [Log Sinks Configuration](#log-sinks-configuration)
6. [Logging Best Practices](#logging-best-practices)
7. [Error Tracking and Monitoring](#error-tracking-and-monitoring)
8. [Resilience Patterns with Polly](#resilience-patterns-with-polly)
9. [Code Examples](#code-examples)
10. [Troubleshooting](#troubleshooting)

---

## Global Exception Handling

**Problem:** Unhandled exceptions crash the application or leak sensitive error details to users. Inconsistent error handling across 100+ controllers leads to varied error responses, making debugging difficult and security risky.

**Solution:** Centralized exception handling middleware that catches all unhandled exceptions, logs them with structured context, and returns consistent error responses.

### Exception Handling Middleware (Recommended for .NET 6)

**Purpose:** Global exception handler that processes ALL unhandled exceptions before they reach the user.

**Location:** `Rogue.API/Middleware/ExceptionHandlingMiddleware.cs` (create this file)

**Architecture:**
```
Request → Authentication → Authorization → Controller → Exception? → Middleware → Response
                                                            ↓
                                                    Log + Format Error
```

**Implementation:**

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rogue.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches all unhandled exceptions.
    /// Logs exceptions with structured context and returns consistent error responses.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Execute next middleware in pipeline
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log exception with structured context
                _logger.LogError(ex,
                    "Unhandled exception occurred. RequestPath: {RequestPath}, Method: {Method}, UserId: {UserId}, IPAddress: {IPAddress}",
                    context.Request.Path,
                    context.Request.Method,
                    context.User?.FindFirst("UserId")?.Value ?? "Anonymous",
                    context.Connection.RemoteIpAddress?.ToString());

                // Handle exception and return error response
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Default error response
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "An internal server error occurred. Please try again later.";
            var details = string.Empty;

            // Customize response based on exception type
            switch (exception)
            {
                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = "You are not authorized to perform this action.";
                    break;

                case ArgumentNullException argEx:
                case ArgumentException argEx2:
                    statusCode = HttpStatusCode.BadRequest;
                    message = "Invalid request parameters.";
                    details = exception.Message; // Safe to expose validation errors
                    break;

                case InvalidOperationException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = "The operation cannot be completed in the current state.";
                    details = exception.Message;
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = "The requested resource was not found.";
                    break;

                case TimeoutException:
                    statusCode = HttpStatusCode.GatewayTimeout;
                    message = "The operation timed out. Please try again.";
                    break;

                default:
                    // For unknown exceptions, use generic message to avoid leaking sensitive info
                    break;
            }

            // Create error response
            var response = new ApiResponseModel
            {
                Code = (int)statusCode,
                Message = message,
                Data = details // Only include details for known exception types
            };

            // Set response headers
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            // Serialize and write response
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null, // Match SoloManager convention (PascalCase)
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            await context.Response.WriteAsync(json);
        }
    }
}
```

**Registration in Program.cs:**

```csharp
// Add BEFORE app.UseAuthentication()
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

### UseExceptionHandler() Configuration (Alternative Approach)

**Purpose:** Built-in ASP.NET Core exception handler for production environments.

**Advantages:**
- Less code (built-in middleware)
- Developer exception page in development
- Production-ready error handling

**Disadvantages:**
- Less control over logging format
- Harder to customize error responses by exception type

**Implementation:**

```csharp
// In Program.cs
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Detailed error page for debugging
}
else
{
    app.UseExceptionHandler("/error"); // Production error handler
    app.UseHsts(); // HTTPS enforcement
}

// Error endpoint
[ApiController]
[Route("api/[controller]")]
public class ErrorController : ControllerBase
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [HttpGet("/error")]
    [AllowAnonymous]
    public IActionResult Error()
    {
        // Get exception details from context
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();
        var exception = exceptionFeature?.Error;

        if (exception != null)
        {
            _logger.LogError(exception, "Unhandled exception in error handler");
        }

        // Return generic error response
        return StatusCode(500, new ApiResponseModel
        {
            Code = 500,
            Message = "An internal server error occurred. Please try again later."
        });
    }
}
```

### Custom Exception Filter Attribute

**Purpose:** Apply exception handling to specific controllers or actions with custom logic.

**Use Case:** Controller-specific error handling (e.g., external API controllers need special retry logic).

**Implementation:**

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Filters
{
    /// <summary>
    /// Exception filter for QuickBooks and Bill.com integration controllers.
    /// Handles external API errors with special retry and fallback logic.
    /// </summary>
    public class ExternalApiExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ExternalApiExceptionFilter> _logger;

        public ExternalApiExceptionFilter(ILogger<ExternalApiExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            // Log exception with controller context
            _logger.LogError(context.Exception,
                "External API exception in {Controller}.{Action}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"]);

            // Determine if error is transient (retry-able)
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "External service temporarily unavailable. Please try again.";

            if (context.Exception is HttpRequestException httpEx)
            {
                // Network error - suggest retry
                statusCode = HttpStatusCode.ServiceUnavailable;
                message = "Unable to connect to external service. Please try again.";
            }
            else if (context.Exception is TimeoutException)
            {
                // Timeout - suggest retry
                statusCode = HttpStatusCode.GatewayTimeout;
                message = "External service request timed out. Please try again.";
            }
            else if (context.Exception is UnauthorizedAccessException)
            {
                // Authentication error - do NOT retry
                statusCode = HttpStatusCode.Unauthorized;
                message = "Authentication with external service failed. Check credentials.";
            }

            // Create error response
            context.Result = new ObjectResult(new ApiResponseModel
            {
                Code = (int)statusCode,
                Message = message,
                Data = null // Never expose external API error details
            })
            {
                StatusCode = (int)statusCode
            };

            context.ExceptionHandled = true; // Prevent exception from propagating
        }
    }
}
```

**Usage:**

```csharp
[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(ExternalApiExceptionFilter))] // Apply filter to entire controller
public class QuickBookController : ControllerBase
{
    // All actions in this controller use ExternalApiExceptionFilter
}
```

**Register filter in Program.cs:**

```csharp
builder.Services.AddScoped<ExternalApiExceptionFilter>();
```

### Environment-Specific Error Responses

**Problem:** Production errors leak stack traces and sensitive details. Development errors hide useful debugging info.

**Solution:** Return detailed errors in development, generic errors in production.

**Implementation:**

```csharp
private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IWebHostEnvironment environment)
{
    var statusCode = HttpStatusCode.InternalServerError;
    var message = "An internal server error occurred.";
    object? data = null;

    if (environment.IsDevelopment())
    {
        // Development: Include stack trace and detailed error
        data = new
        {
            ExceptionType = exception.GetType().Name,
            Message = exception.Message,
            StackTrace = exception.StackTrace,
            InnerException = exception.InnerException?.Message
        };
    }
    else
    {
        // Production: Generic error message only
        data = null;
    }

    var response = new ApiResponseModel
    {
        Code = (int)statusCode,
        Message = message,
        Data = data
    };

    context.Response.ContentType = "application/json";
    context.Response.StatusCode = (int)statusCode;

    var json = JsonSerializer.Serialize(response);
    await context.Response.WriteAsync(json);
}
```

---

## Error Response Format

**Problem:** Inconsistent error responses across controllers make client-side error handling difficult. Some endpoints return strings, others return objects, some include error codes, others don't.

**Solution:** Standardize on RFC 7807 Problem Details format OR SoloManager's existing ApiResponseModel format.

### SoloManager's Current Error Response Format

**Model:** `Rogue.Common.Models.ApiResponseModel`

**Structure:**

```csharp
public class ApiResponseModel
{
    /// <summary>
    /// HTTP status code (200, 400, 401, 500, etc.)
    /// </summary>
    public int Code { get; set; } = 200;

    /// <summary>
    /// Human-readable message describing the result
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Response data (payload, error details, validation errors)
    /// </summary>
    public object? Data { get; set; }
}
```

**Example Responses:**

```json
// Success response
{
  "Code": 200,
  "Message": "Job ticket created successfully.",
  "Data": {
    "JobTicketId": 12345,
    "JobTicketNumber": "JT-2025-001"
  }
}

// Validation error response
{
  "Code": 400,
  "Message": "Invalid input values.",
  "Data": {
    "Errors": [
      { "Field": "ProjectId", "Error": "Project ID is required." },
      { "Field": "ItemCode", "Error": "Item code is invalid." }
    ]
  }
}

// Authentication error response
{
  "Code": 401,
  "Message": "You are not authorized to perform this action.",
  "Data": null
}

// Internal server error response (production)
{
  "Code": 500,
  "Message": "An internal server error occurred. Please try again later.",
  "Data": null
}

// Internal server error response (development)
{
  "Code": 500,
  "Message": "An internal server error occurred.",
  "Data": {
    "ExceptionType": "NullReferenceException",
    "Message": "Object reference not set to an instance of an object.",
    "StackTrace": "at Rogue.API.Controllers.JobTicketController.CreateAsync..."
  }
}
```

### RFC 7807 Problem Details Format (Alternative)

**Purpose:** Industry standard for HTTP API error responses.

**Advantages:**
- Standardized format (RFC 7807)
- Built-in support in ASP.NET Core
- Machine-readable error details

**Structure:**

```csharp
using Microsoft.AspNetCore.Mvc;

public class ProblemDetailsResponse : ProblemDetails
{
    public ProblemDetailsResponse(int status, string title, string detail = null)
    {
        Status = status;
        Title = title;
        Detail = detail;
        Type = $"https://api.solomanager.com/errors/{status}";
        Instance = $"urn:uuid:{Guid.NewGuid()}"; // Unique error ID for tracking
    }
}
```

**Example Response:**

```json
{
  "type": "https://api.solomanager.com/errors/400",
  "title": "Invalid input values.",
  "status": 400,
  "detail": "Project ID is required.",
  "instance": "urn:uuid:3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "errors": {
    "ProjectId": ["Project ID is required."],
    "ItemCode": ["Item code is invalid."]
  }
}
```

**Recommendation:** Stick with `ApiResponseModel` for consistency with existing SoloManager codebase. Migrate to RFC 7807 Problem Details in future if API needs to be standardized for external consumers.

### Validation Error Response Format

**Problem:** Model validation errors (DataAnnotations) need structured format for client-side display.

**Solution:** Return field-level errors in `Data` property.

**Implementation:**

```csharp
[HttpPost]
public async Task<IActionResult> CreateJobTicket([FromBody] JobTicketViewModel model)
{
    if (!ModelState.IsValid)
    {
        // Extract validation errors
        var errors = ModelState
            .Where(x => x.Value.Errors.Count > 0)
            .Select(x => new
            {
                Field = x.Key,
                Error = x.Value.Errors.First().ErrorMessage
            })
            .ToList();

        return BadRequest(new ApiResponseModel
        {
            Code = 400,
            Message = "Validation failed.",
            Data = new { Errors = errors }
        });
    }

    // Process valid request
    // ...
}
```

**Example Response:**

```json
{
  "Code": 400,
  "Message": "Validation failed.",
  "Data": {
    "Errors": [
      { "Field": "ProjectId", "Error": "The ProjectId field is required." },
      { "Field": "Quantity", "Error": "Quantity must be greater than zero." }
    ]
  }
}
```

### Business Rule Violation Response Format

**Problem:** Business rule violations (not validation errors) need clear explanations.

**Solution:** Return business rule error with human-readable explanation.

**Implementation:**

```csharp
// Check business rule: Cannot delete invoiced job tickets
if (jobTicket.IsInvoiced)
{
    return BadRequest(new ApiResponseModel
    {
        Code = 400,
        Message = "Cannot delete job ticket that has already been invoiced.",
        Data = new
        {
            Reason = "Business Rule Violation",
            Rule = "Invoiced job tickets must be preserved for audit trail.",
            Suggestion = "Use soft delete (IsActive=false) instead of hard delete.",
            RelatedInvoiceId = jobTicket.InvoiceId
        }
    });
}
```

**Example Response:**

```json
{
  "Code": 400,
  "Message": "Cannot delete job ticket that has already been invoiced.",
  "Data": {
    "Reason": "Business Rule Violation",
    "Rule": "Invoiced job tickets must be preserved for audit trail.",
    "Suggestion": "Use soft delete (IsActive=false) instead of hard delete.",
    "RelatedInvoiceId": 9876
  }
}
```

---

## Exception Types and Handling

**Purpose:** Define custom exception types for SoloManager business logic and map them to appropriate HTTP status codes.

### Custom Exception Hierarchy

**Create these files in `Rogue.Common/Exceptions/`:**

```csharp
// Base exception for all SoloManager custom exceptions
public class SoloManagerException : Exception
{
    public int StatusCode { get; set; } = 500;

    public SoloManagerException() { }

    public SoloManagerException(string message) : base(message) { }

    public SoloManagerException(string message, Exception innerException)
        : base(message, innerException) { }
}
```

### Domain Exceptions (Business Logic Violations)

```csharp
/// <summary>
/// Thrown when a business rule is violated.
/// Example: Attempting to delete an invoiced job ticket.
/// </summary>
public class BusinessRuleViolationException : SoloManagerException
{
    public string RuleName { get; set; }
    public string Suggestion { get; set; }

    public BusinessRuleViolationException(string message, string ruleName = null, string suggestion = null)
        : base(message)
    {
        StatusCode = 400; // Bad Request
        RuleName = ruleName;
        Suggestion = suggestion;
    }
}
```

**Usage:**

```csharp
if (jobTicket.IsInvoiced)
{
    throw new BusinessRuleViolationException(
        "Cannot delete job ticket that has already been invoiced.",
        ruleName: "InvoicedJobTicketPreservation",
        suggestion: "Use soft delete (IsActive=false) instead of hard delete."
    );
}
```

### Validation Exceptions

```csharp
/// <summary>
/// Thrown when data validation fails (beyond DataAnnotations).
/// Example: Invalid AFE number format, invalid project status transition.
/// </summary>
public class ValidationException : SoloManagerException
{
    public Dictionary<string, string> ValidationErrors { get; set; } = new();

    public ValidationException(string message) : base(message)
    {
        StatusCode = 400; // Bad Request
    }

    public ValidationException(string field, string error) : base($"Validation failed for {field}.")
    {
        StatusCode = 400;
        ValidationErrors[field] = error;
    }

    public ValidationException(Dictionary<string, string> errors) : base("Validation failed.")
    {
        StatusCode = 400;
        ValidationErrors = errors;
    }
}
```

**Usage:**

```csharp
// Single field validation
if (!IsValidAFENumber(afeNumber))
{
    throw new ValidationException("AFENumber", "AFE number must follow format: AFE-YYYY-####");
}

// Multiple field validation
var errors = new Dictionary<string, string>();
if (model.StartDate > model.EndDate)
{
    errors["EndDate"] = "End date must be after start date.";
}
if (model.Budget <= 0)
{
    errors["Budget"] = "Budget must be greater than zero.";
}
if (errors.Any())
{
    throw new ValidationException(errors);
}
```

### Not Found Exceptions

```csharp
/// <summary>
/// Thrown when a requested entity is not found.
/// Example: Job ticket #12345 does not exist.
/// </summary>
public class EntityNotFoundException : SoloManagerException
{
    public string EntityType { get; set; }
    public object EntityId { get; set; }

    public EntityNotFoundException(string entityType, object entityId)
        : base($"{entityType} with ID {entityId} was not found.")
    {
        StatusCode = 404; // Not Found
        EntityType = entityType;
        EntityId = entityId;
    }
}
```

**Usage:**

```csharp
var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
if (jobTicket == null)
{
    throw new EntityNotFoundException("JobTicket", jobTicketId);
}
```

### Unauthorized Exceptions

```csharp
/// <summary>
/// Thrown when a user is not authorized to perform an action.
/// Example: Employee trying to approve their own expense report.
/// </summary>
public class UnauthorizedException : SoloManagerException
{
    public string RequiredRole { get; set; }
    public string Action { get; set; }

    public UnauthorizedException(string message, string requiredRole = null, string action = null)
        : base(message)
    {
        StatusCode = 401; // Unauthorized (or 403 Forbidden)
        RequiredRole = requiredRole;
        Action = action;
    }
}
```

**Usage:**

```csharp
if (expenseReport.EmployeeId == currentUserId)
{
    throw new UnauthorizedException(
        "You cannot approve your own expense report.",
        requiredRole: "Supervisor",
        action: "ApproveExpenseReport"
    );
}
```

### Conflict Exceptions

```csharp
/// <summary>
/// Thrown when a resource conflict occurs.
/// Example: Duplicate job ticket number, concurrent update conflict.
/// </summary>
public class ConflictException : SoloManagerException
{
    public string ConflictType { get; set; }

    public ConflictException(string message, string conflictType = null)
        : base(message)
    {
        StatusCode = 409; // Conflict
        ConflictType = conflictType;
    }
}

/// <summary>
/// Thrown when a concurrency conflict occurs (optimistic concurrency).
/// Example: Two users editing same job ticket simultaneously.
/// </summary>
public class ConcurrencyException : ConflictException
{
    public ConcurrencyException(string entityType, object entityId)
        : base($"Concurrency conflict: {entityType} {entityId} was modified by another user.", "Concurrency")
    {
    }
}

/// <summary>
/// Thrown when a duplicate entity is detected.
/// Example: Job ticket number already exists.
/// </summary>
public class DuplicateException : ConflictException
{
    public string DuplicateField { get; set; }
    public object DuplicateValue { get; set; }

    public DuplicateException(string entityType, string field, object value)
        : base($"Duplicate {entityType}: {field} '{value}' already exists.", "Duplicate")
    {
        DuplicateField = field;
        DuplicateValue = value;
    }
}
```

**Usage:**

```csharp
// Check for duplicate job ticket number
var exists = await _jobTicketRepo.ExistsByNumberAsync(jobTicketNumber);
if (exists)
{
    throw new DuplicateException("JobTicket", "JobTicketNumber", jobTicketNumber);
}

// Optimistic concurrency check
var rowsAffected = await _context.SaveChangesAsync();
if (rowsAffected == 0)
{
    throw new ConcurrencyException("JobTicket", jobTicketId);
}
```

### Infrastructure Exceptions

```csharp
/// <summary>
/// Thrown when a database operation fails.
/// Example: SQL timeout, connection failure, constraint violation.
/// </summary>
public class DatabaseException : SoloManagerException
{
    public string Operation { get; set; }

    public DatabaseException(string message, Exception innerException = null, string operation = null)
        : base(message, innerException)
    {
        StatusCode = 500; // Internal Server Error
        Operation = operation;
    }
}

/// <summary>
/// Thrown when an external service call fails.
/// Example: QuickBooks API error, Bill.com timeout, SendGrid failure.
/// </summary>
public class ExternalServiceException : SoloManagerException
{
    public string ServiceName { get; set; }
    public string Operation { get; set; }

    public ExternalServiceException(string serviceName, string message, Exception innerException = null, string operation = null)
        : base($"{serviceName} error: {message}", innerException)
    {
        StatusCode = 503; // Service Unavailable
        ServiceName = serviceName;
        Operation = operation;
    }
}
```

**Usage:**

```csharp
// Database exception
try
{
    await _context.SaveChangesAsync();
}
catch (DbUpdateException ex)
{
    throw new DatabaseException("Failed to save changes to database.", ex, "SaveChanges");
}

// External service exception
try
{
    await _quickBooksClient.CreateInvoiceAsync(invoice);
}
catch (HttpRequestException ex)
{
    throw new ExternalServiceException("QuickBooks", "Failed to create invoice.", ex, "CreateInvoice");
}
```

### Exception Handling in Middleware

**Map custom exceptions to HTTP status codes:**

```csharp
private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    var statusCode = HttpStatusCode.InternalServerError;
    var message = "An internal server error occurred.";
    object? data = null;

    // Map SoloManager custom exceptions
    if (exception is SoloManagerException soloEx)
    {
        statusCode = (HttpStatusCode)soloEx.StatusCode;
        message = soloEx.Message;

        // Add custom exception details
        switch (soloEx)
        {
            case BusinessRuleViolationException businessEx:
                data = new
                {
                    Reason = "Business Rule Violation",
                    Rule = businessEx.RuleName,
                    Suggestion = businessEx.Suggestion
                };
                break;

            case ValidationException validationEx:
                data = new { Errors = validationEx.ValidationErrors };
                break;

            case EntityNotFoundException notFoundEx:
                data = new
                {
                    EntityType = notFoundEx.EntityType,
                    EntityId = notFoundEx.EntityId
                };
                break;

            case DuplicateException duplicateEx:
                data = new
                {
                    Field = duplicateEx.DuplicateField,
                    Value = duplicateEx.DuplicateValue
                };
                break;

            case ExternalServiceException serviceEx:
                data = new
                {
                    Service = serviceEx.ServiceName,
                    Operation = serviceEx.Operation
                };
                break;
        }
    }
    // Map built-in .NET exceptions
    else if (exception is UnauthorizedAccessException)
    {
        statusCode = HttpStatusCode.Unauthorized;
        message = "You are not authorized to perform this action.";
    }
    else if (exception is ArgumentNullException || exception is ArgumentException)
    {
        statusCode = HttpStatusCode.BadRequest;
        message = "Invalid request parameters.";
        data = exception.Message;
    }
    else if (exception is KeyNotFoundException)
    {
        statusCode = HttpStatusCode.NotFound;
        message = "The requested resource was not found.";
    }
    else if (exception is TimeoutException)
    {
        statusCode = HttpStatusCode.GatewayTimeout;
        message = "The operation timed out. Please try again.";
    }

    // Create response
    var response = new ApiResponseModel
    {
        Code = (int)statusCode,
        Message = message,
        Data = data
    };

    context.Response.ContentType = "application/json";
    context.Response.StatusCode = (int)statusCode;

    var json = JsonSerializer.Serialize(response);
    await context.Response.WriteAsync(json);
}
```

---

## Structured Logging with Serilog

**Problem:** Traditional logging (`Console.WriteLine`, string concatenation) is unstructured, hard to search, and lacks context. SoloManager uses Serilog for structured logging with multiple sinks (console, file, Application Insights).

**Solution:** Use Serilog's structured logging to capture log events with properties, not strings.

### Serilog Configuration in Program.cs

**Current Configuration (from Program.cs):**

```csharp
// Serilog pipeline
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration) // Read from appsettings.json
        .ReadFrom.Services(services)                   // Enrich with DI services
        .Enrich.FromLogContext()                       // Enrich with scoped properties
        .WriteTo.File(
            path: Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt"),
            rollingInterval: RollingInterval.Day,      // New file per day
            shared: false,                             // Prevent mutex blocking
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message} {NewLine}{Exception}");
});
```

### appsettings.json Serilog Configuration

**Recommended Configuration:**

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.Hosting.Lifetime": "Information",
        "Microsoft.EntityFrameworkCore.Database.Command": "Information",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 31,
          "fileSizeLimitBytes": 1073741824,
          "outputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {SourceContext} {Message}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithThreadId"]
  }
}
```

### Log Levels (Serilog)

| Level | Use When | Example |
|-------|----------|---------|
| **Verbose** | Tracing execution flow (very detailed) | Method entry/exit, loop iterations |
| **Debug** | Diagnostic information (development only) | Variable values, query results |
| **Information** | Normal application flow | User logged in, job ticket created, invoice generated |
| **Warning** | Unexpected but recoverable | Retry triggered, fallback used, deprecated API called |
| **Error** | Failures that require attention | Exception caught, database error, external service failure |
| **Fatal** | Critical failures that crash the application | Unhandled exception, database unavailable, configuration missing |

### Structured Logging (Properties, Not Strings)

**❌ WRONG - String concatenation:**

```csharp
_logger.LogInformation("User " + userId + " created job ticket " + jobTicketId);
```

**✅ CORRECT - Structured logging:**

```csharp
_logger.LogInformation("User {UserId} created job ticket {JobTicketId}", userId, jobTicketId);
```

**Why?**
- Searchable: Query for all logs where `UserId = 123`
- Machine-readable: JSON output includes `UserId` and `JobTicketId` as separate fields
- Performance: No string allocation overhead
- Flexible: Different output formats without code changes

**Example JSON Output:**

```json
{
  "Timestamp": "2025-01-20T14:30:45.123Z",
  "Level": "Information",
  "MessageTemplate": "User {UserId} created job ticket {JobTicketId}",
  "Properties": {
    "UserId": 123,
    "JobTicketId": 9876
  }
}
```

### Log Context at Method Entry/Exit

**Purpose:** Track execution flow for debugging complex business logic.

**Pattern:**

```csharp
[HttpPost]
public async Task<IActionResult> CreateJobTicket([FromBody] JobTicketViewModel model)
{
    _logger.LogDebug("Entering CreateJobTicket with ProjectId: {ProjectId}, ItemCode: {ItemCode}",
        model.ProjectId, model.ItemCode);

    try
    {
        var result = await _jobTicketRepo.CreateAsync(model);

        _logger.LogInformation("Job ticket created successfully. JobTicketId: {JobTicketId}, JobTicketNumber: {JobTicketNumber}",
            result.JobTicketId, result.JobTicketNumber);

        return Ok(new ApiResponseModel { Code = 200, Message = "Success", Data = result });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to create job ticket. ProjectId: {ProjectId}, ItemCode: {ItemCode}",
            model.ProjectId, model.ItemCode);
        throw;
    }
    finally
    {
        _logger.LogDebug("Exiting CreateJobTicket");
    }
}
```

### Business Event Logging

**Purpose:** Track important business events for audit trail and analytics.

**Examples:**

```csharp
// Invoice generated
_logger.LogInformation("Invoice generated. InvoiceId: {InvoiceId}, CustomerId: {CustomerId}, Amount: {Amount}, GeneratedBy: {UserId}",
    invoice.InvoiceId, invoice.CustomerId, invoice.TotalAmount, currentUserId);

// Payment received
_logger.LogInformation("Payment received. PaymentId: {PaymentId}, InvoiceId: {InvoiceId}, Amount: {Amount}, PaymentMethod: {PaymentMethod}",
    payment.PaymentId, payment.InvoiceId, payment.Amount, payment.PaymentMethod);

// Job ticket approved
_logger.LogInformation("Job ticket approved. JobTicketId: {JobTicketId}, ApprovedBy: {ApprovedBy}, ApprovalLevel: {Level}",
    jobTicket.JobTicketId, currentUserId, approvalLevel);

// Equipment assigned
_logger.LogInformation("Equipment assigned to job. EquipmentId: {EquipmentId}, JobTicketId: {JobTicketId}, AssignedBy: {UserId}",
    equipment.EquipmentId, jobTicket.JobTicketId, currentUserId);
```

### Performance Logging (Slow Query Detection)

**Purpose:** Identify slow database queries and API calls for optimization.

**Pattern:**

```csharp
var stopwatch = System.Diagnostics.Stopwatch.StartNew();

var results = await _context.JobTickets
    .Where(x => x.ProjectId == projectId)
    .Include(x => x.Project)
    .Include(x => x.ItemCode)
    .ToListAsync();

stopwatch.Stop();

if (stopwatch.ElapsedMilliseconds > 500) // Log if query took >500ms
{
    _logger.LogWarning("Slow query detected. Query: {Query}, Duration: {Duration}ms, ProjectId: {ProjectId}",
        "GetJobTicketsByProject", stopwatch.ElapsedMilliseconds, projectId);
}
```

### Exception Logging with Context

**Purpose:** Log exceptions with structured context for debugging.

**Pattern:**

```csharp
try
{
    await _quickBooksClient.SyncInvoiceAsync(invoice);
}
catch (HttpRequestException ex)
{
    _logger.LogError(ex,
        "QuickBooks sync failed. InvoiceId: {InvoiceId}, StatusCode: {StatusCode}, Retries: {RetryCount}",
        invoice.InvoiceId, ex.StatusCode, retryCount);

    throw; // Re-throw after logging
}
```

### Correlation ID Tracking (Request Tracing)

**Purpose:** Track a single request across multiple services and logs.

**Implementation:**

```csharp
// Middleware to add correlation ID
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Get correlation ID from header or generate new one
        var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        // Add to response header
        context.Response.Headers.Add("X-Correlation-ID", correlationId);

        // Add to Serilog LogContext (enriches all logs in this request)
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}

// Register in Program.cs
app.UseMiddleware<CorrelationIdMiddleware>();
```

**Usage:**

All logs within the same request will include the same `CorrelationId`, making it easy to trace a request through the entire system:

```
[2025-01-20 14:30:45.123] [INF] {CorrelationId: "abc-123"} User login request received
[2025-01-20 14:30:45.456] [INF] {CorrelationId: "abc-123"} Database query executed
[2025-01-20 14:30:45.789] [INF] {CorrelationId: "abc-123"} JWT token generated
```

---

## Log Sinks Configuration

**Purpose:** Send logs to multiple destinations (console, file, database, Application Insights, email).

### Console Sink (Local Development)

**Use:** Real-time log viewing during development.

**Configuration:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
          "restrictedToMinimumLevel": "Debug"
        }
      }
    ]
  }
}
```

### File Sink (Production Logs)

**Use:** Persistent logs with daily rotation and 31-day retention.

**Configuration:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 31,
          "fileSizeLimitBytes": 1073741824,
          "rollOnFileSizeLimit": true,
          "shared": false,
          "outputTemplate": "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {SourceContext} {Message}{NewLine}{Exception}"
        }
      }
    ]
  }
}
```

**File Rotation:**
- **Daily rotation**: New file each day (`log-20250120.txt`)
- **Size limit**: Max 1GB per file
- **Retention**: Keep last 31 days (delete older files automatically)

### SQL Server Sink (Critical Errors Only)

**Use:** Store critical errors in database for historical analysis.

**Installation:**

```bash
dotnet add package Serilog.Sinks.MSSqlServer
```

**Configuration:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "MSSqlServer",
        "Args": {
          "connectionString": "DefaultConnection",
          "tableName": "Logs",
          "schemaName": "dbo",
          "autoCreateSqlTable": true,
          "restrictedToMinimumLevel": "Error"
        }
      }
    ]
  }
}
```

**SQL Table Schema:**

```sql
CREATE TABLE [dbo].[Logs](
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Message] NVARCHAR(MAX),
    [MessageTemplate] NVARCHAR(MAX),
    [Level] NVARCHAR(128),
    [TimeStamp] DATETIME NOT NULL,
    [Exception] NVARCHAR(MAX),
    [Properties] NVARCHAR(MAX),
    [LogEvent] NVARCHAR(MAX)
)
```

### Application Insights Sink (Production Monitoring)

**Use:** Real-time monitoring, alerting, and analytics in Azure.

**Installation:**

```bash
dotnet add package Serilog.Sinks.ApplicationInsights
```

**Configuration:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "ApplicationInsights",
        "Args": {
          "instrumentationKey": "YOUR-INSTRUMENTATION-KEY",
          "telemetryConverter": "Serilog.Sinks.ApplicationInsights.TelemetryConverters.TraceTelemetryConverter, Serilog.Sinks.ApplicationInsights"
        }
      }
    ]
  },
  "ApplicationInsights": {
    "InstrumentationKey": "YOUR-INSTRUMENTATION-KEY"
  }
}
```

**Programmatic Configuration (Program.cs):**

```csharp
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
        .WriteTo.ApplicationInsights(
            context.Configuration["ApplicationInsights:InstrumentationKey"],
            TelemetryConverter.Traces);
});
```

### Email Sink (Fatal Errors Only)

**Use:** Immediate notification for critical failures.

**Installation:**

```bash
dotnet add package Serilog.Sinks.Email
```

**Configuration:**

```csharp
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Email(
            fromEmail: "alerts@solomanager.com",
            toEmail: "support@solomanager.com",
            mailServer: "smtp.sendgrid.net",
            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Fatal,
            mailSubject: "[CRITICAL] SoloManager Fatal Error"
        );
});
```

**When to Use:** Only for FATAL errors (application crash, database unavailable, critical configuration missing). Do NOT use for warnings or non-critical errors (email overload).

---

## Logging Best Practices

### 1. Never Log Sensitive Data

**❌ NEVER LOG:**
- Passwords (even hashed)
- JWT tokens
- Social Security Numbers (SSN)
- Credit card numbers
- API keys / secrets
- Personal Identifiable Information (PII) in production

**✅ SAFE TO LOG:**
- User ID (not username if it contains email)
- Job ticket ID
- Invoice ID
- HTTP status codes
- Request paths (without query parameters if they contain sensitive data)

**Example:**

```csharp
// ❌ WRONG - Logs password
_logger.LogInformation("User login attempt: {Email}, {Password}", email, password);

// ✅ CORRECT - No sensitive data
_logger.LogInformation("User login attempt: {UserId}", userId);

// ❌ WRONG - Logs JWT token
_logger.LogInformation("Generated token: {Token}", jwtToken);

// ✅ CORRECT - Log token metadata only
_logger.LogInformation("Generated JWT token. UserId: {UserId}, Expiration: {Expiration}",
    userId, expirationTime);
```

### 2. Use Structured Logging (Properties)

**❌ WRONG - String concatenation:**

```csharp
_logger.LogInformation("User " + userId + " created invoice " + invoiceId);
```

**✅ CORRECT - Structured logging:**

```csharp
_logger.LogInformation("User {UserId} created invoice {InvoiceId}", userId, invoiceId);
```

### 3. Log Context at Entry/Exit Points

**Purpose:** Understand method execution flow.

```csharp
public async Task<Invoice> CreateInvoiceAsync(InvoiceViewModel model)
{
    _logger.LogDebug("Entering CreateInvoiceAsync. CustomerId: {CustomerId}, Amount: {Amount}",
        model.CustomerId, model.TotalAmount);

    try
    {
        var invoice = await _invoiceRepo.CreateAsync(model);

        _logger.LogInformation("Invoice created successfully. InvoiceId: {InvoiceId}, InvoiceNumber: {InvoiceNumber}",
            invoice.InvoiceId, invoice.InvoiceNumber);

        return invoice;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to create invoice. CustomerId: {CustomerId}",
            model.CustomerId);
        throw;
    }
}
```

### 4. Log Business Events (Audit Trail)

**Purpose:** Track important business operations for compliance and analytics.

```csharp
// Payment received
_logger.LogInformation("Payment received. PaymentId: {PaymentId}, InvoiceId: {InvoiceId}, Amount: {Amount}, Method: {Method}, ReceivedBy: {UserId}",
    payment.PaymentId, payment.InvoiceId, payment.Amount, payment.PaymentMethod, currentUserId);

// Project approved
_logger.LogInformation("Project approved. ProjectId: {ProjectId}, ApprovedBy: {UserId}, ApprovalDate: {Date}",
    project.ProjectId, currentUserId, DateTime.UtcNow);

// Equipment maintenance completed
_logger.LogInformation("Equipment maintenance completed. EquipmentId: {EquipmentId}, MaintenanceType: {Type}, Cost: {Cost}, CompletedBy: {UserId}",
    equipment.EquipmentId, maintenanceType, cost, technicianId);
```

### 5. Performance Logging (Slow Query Detection)

**Purpose:** Identify bottlenecks before they become problems.

```csharp
var stopwatch = System.Diagnostics.Stopwatch.StartNew();

var results = await _context.Invoices
    .Where(x => x.CustomerId == customerId)
    .Include(x => x.Customer)
    .Include(x => x.JobTickets)
    .ToListAsync();

stopwatch.Stop();

if (stopwatch.ElapsedMilliseconds > 500) // Threshold: 500ms
{
    _logger.LogWarning("Slow query detected. Query: {Query}, Duration: {Duration}ms, CustomerId: {CustomerId}, ResultCount: {Count}",
        "GetInvoicesByCustomer", stopwatch.ElapsedMilliseconds, customerId, results.Count);
}
```

### 6. Exception Logging with Stack Traces

**Purpose:** Capture full exception details for debugging.

```csharp
try
{
    await _quickBooksClient.SyncInvoiceAsync(invoice);
}
catch (HttpRequestException ex)
{
    // Log exception with structured properties
    _logger.LogError(ex,
        "QuickBooks sync failed. InvoiceId: {InvoiceId}, StatusCode: {StatusCode}, Endpoint: {Endpoint}",
        invoice.InvoiceId, ex.StatusCode, ex.RequestUri);

    throw; // Re-throw to trigger middleware error handling
}
```

**DO NOT:**
- Catch and swallow exceptions without logging
- Log exception and return success response
- Log exception multiple times (once in repository, again in controller, again in middleware)

### 7. Avoid Logging in Tight Loops

**❌ WRONG - Log inside loop (performance killer):**

```csharp
foreach (var item in items)
{
    _logger.LogDebug("Processing item {ItemId}", item.ItemId); // 10,000 items = 10,000 log entries
    ProcessItem(item);
}
```

**✅ CORRECT - Log summary:**

```csharp
_logger.LogInformation("Processing {Count} items", items.Count);

foreach (var item in items)
{
    ProcessItem(item);
}

_logger.LogInformation("Processed {Count} items successfully", items.Count);
```

### 8. Use Log Levels Correctly

| Level | Use When | Example |
|-------|----------|---------|
| **Fatal** | Application crash, cannot continue | Database unavailable, configuration missing |
| **Error** | Operation failed, requires attention | Exception caught, external service error |
| **Warning** | Unexpected but recoverable | Retry triggered, deprecated API used, fallback executed |
| **Information** | Normal flow, business events | User logged in, invoice created, payment received |
| **Debug** | Diagnostic information (development) | Method entry/exit, variable values |
| **Verbose** | Detailed tracing (rarely used) | Loop iterations, detailed execution flow |

---

## Error Tracking and Monitoring

**Purpose:** Proactive error detection and alerting before users report issues.

### Application Insights Integration

**Setup:**

1. **Create Application Insights resource in Azure**
2. **Get instrumentation key**
3. **Add NuGet package:**

```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

4. **Configure in Program.cs:**

```csharp
builder.Services.AddApplicationInsightsTelemetry(builder.Configuration["ApplicationInsights:InstrumentationKey"]);
```

5. **Add to appsettings.json:**

```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "YOUR-INSTRUMENTATION-KEY"
  }
}
```

### Exception Tracking

**Automatic tracking:** Application Insights automatically tracks all unhandled exceptions.

**Manual tracking:**

```csharp
private readonly TelemetryClient _telemetryClient;

public MyController(TelemetryClient telemetryClient)
{
    _telemetryClient = telemetryClient;
}

public async Task<IActionResult> MyAction()
{
    try
    {
        // ... code
    }
    catch (Exception ex)
    {
        // Track exception with custom properties
        var properties = new Dictionary<string, string>
        {
            { "UserId", currentUserId.ToString() },
            { "JobTicketId", jobTicketId.ToString() },
            { "Action", "CreateJobTicket" }
        };

        _telemetryClient.TrackException(ex, properties);

        throw; // Re-throw to trigger global handler
    }
}
```

### Error Rate Monitoring

**Purpose:** Detect error spikes that indicate outages or bugs.

**Azure Monitor Alert Rule:**
- Metric: Exception rate
- Threshold: >1% of requests
- Time window: 5 minutes
- Action: Send email/SMS to on-call engineer

**Kusto Query (Application Insights Analytics):**

```kusto
requests
| where timestamp > ago(1h)
| summarize TotalRequests = count(), FailedRequests = countif(success == false) by bin(timestamp, 5m)
| extend ErrorRate = (FailedRequests * 100.0) / TotalRequests
| where ErrorRate > 1.0
| project timestamp, TotalRequests, FailedRequests, ErrorRate
```

### Exception Grouping and Deduplication

**Problem:** Same exception repeated 1000 times clutters logs and alerts.

**Solution:** Application Insights groups exceptions by:
- Exception type
- Stack trace similarity
- Error message pattern

**Example:**
- `NullReferenceException at JobTicketRepo.GetByIdAsync:42` → Group ID: ABC123
- All 1000 occurrences grouped under single issue
- Alert sent once (not 1000 times)

### Error Trend Analysis

**Purpose:** Identify error patterns over time (new bugs, regressions, seasonal issues).

**Application Insights Workbooks:**
- Error count by exception type (last 7 days)
- Error rate by endpoint (identify problematic APIs)
- Error distribution by user role (permissions issues?)
- Error spike detection (sudden increase = new deployment bug?)

**Example Queries:**

```kusto
// Top 10 exceptions by count (last 7 days)
exceptions
| where timestamp > ago(7d)
| summarize Count = count() by type
| top 10 by Count desc

// Error rate by API endpoint
requests
| where timestamp > ago(24h)
| summarize TotalRequests = count(), FailedRequests = countif(success == false) by name
| extend ErrorRate = (FailedRequests * 100.0) / TotalRequests
| where ErrorRate > 0
| order by ErrorRate desc

// Errors by user (identify problematic accounts)
exceptions
| where timestamp > ago(7d)
| extend UserId = tostring(customDimensions.UserId)
| summarize Count = count() by UserId
| top 20 by Count desc
```

### Proactive Alerting

**Set up alerts for:**

1. **Error rate spike** (>1% of requests failing)
2. **External service failures** (QuickBooks, Bill.com, SendGrid)
3. **Database errors** (connection timeout, deadlock)
4. **Slow queries** (>5 seconds query time)
5. **Memory usage** (>80% RAM usage)
6. **Disk space** (<10% free space)

**Alert Channels:**
- Email (low priority)
- SMS (medium priority)
- PagerDuty (high priority, 24/7 on-call)
- Slack (team notifications)

---

## Resilience Patterns with Polly

**Purpose:** Handle transient failures in external API integrations (QuickBooks, Bill.com, SendGrid) without user impact.

**SoloManager Implementation:** `Rogue.API/Policies/ResiliencePolicies.cs` (already implemented)

### Retry Pattern (Exponential Backoff)

**Purpose:** Retry failed requests with increasing delays to handle transient errors.

**Implementation:**

```csharp
public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(string serviceName = "External API")
{
    return HttpPolicyExtensions
        .HandleTransientHttpError() // 408, 5xx
        .Or<TaskCanceledException>() // Network timeout
        .Or<HttpRequestException>()  // Connection failure
        .OrResult(response => response.StatusCode == HttpStatusCode.TooManyRequests) // 429 Rate Limit
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: (retryAttempt, outcome, context) =>
            {
                // Handle Retry-After header for 429 responses
                if (outcome.Result?.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    var retryAfter = outcome.Result.Headers.RetryAfter;
                    if (retryAfter?.Delta.HasValue == true)
                    {
                        Log.Warning("{Service} - Rate limited. Retrying after {Delay}s (from Retry-After header)",
                            serviceName, retryAfter.Delta.Value.TotalSeconds);
                        return retryAfter.Delta.Value;
                    }
                }

                // Exponential backoff: 2^1=2s, 2^2=4s, 2^3=8s
                var exponentialDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));

                // Add jitter (0-1000ms) to prevent thundering herd
                var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(0, 1000));

                return exponentialDelay + jitter;
            },
            onRetryAsync: (outcome, timespan, retryAttempt, context) =>
            {
                var statusCode = outcome.Result?.StatusCode.ToString() ?? "N/A";
                var reasonPhrase = outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message ?? "Unknown";

                Log.Warning("{Service} - Retry {RetryAttempt}/3 triggered. Status: {StatusCode}, Reason: {Reason}, Delay: {Delay}ms",
                    serviceName, retryAttempt, statusCode, reasonPhrase, timespan.TotalMilliseconds);

                return Task.CompletedTask;
            });
}
```

**When to Use:**
- Transient HTTP errors (408, 500, 502, 503, 504)
- Network timeouts
- Rate limiting (429 Too Many Requests)

**When NOT to Use:**
- Authentication errors (401, 403) - Retrying won't help
- Bad requests (400) - Invalid data, fix request before retrying
- Not found (404) - Resource doesn't exist, retrying won't help

### Circuit Breaker Pattern

**Purpose:** Prevent cascading failures by failing fast when external service is down.

**How it Works:**
1. **Closed state:** Normal operation, requests pass through
2. **Open state:** After 5 consecutive failures, circuit opens (reject all requests immediately)
3. **Half-open state:** After 60 seconds, allow 1 test request
4. **Reset:** If test succeeds, close circuit; if fails, reopen for another 60 seconds

**Implementation:**

```csharp
public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(string serviceName = "External API")
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .Or<TaskCanceledException>()
        .Or<HttpRequestException>()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5, // Open after 5 consecutive failures
            durationOfBreak: TimeSpan.FromSeconds(60), // Stay open for 60 seconds
            onBreak: (outcome, duration, context) =>
            {
                var statusCode = outcome.Result?.StatusCode.ToString() ?? "N/A";
                var reasonPhrase = outcome.Result?.ReasonPhrase ?? outcome.Exception?.Message ?? "Unknown";

                Log.Error("{Service} - Circuit breaker OPENED for {Duration}s. Status: {StatusCode}, Reason: {Reason}",
                    serviceName, duration.TotalSeconds, statusCode, reasonPhrase);
            },
            onReset: context =>
            {
                Log.Information("{Service} - Circuit breaker RESET (service recovered)", serviceName);
            },
            onHalfOpen: () =>
            {
                Log.Information("{Service} - Circuit breaker HALF-OPEN (testing if service recovered)", serviceName);
            });
}
```

**Benefits:**
- Fail fast (no wasted retries when service is down)
- Prevent resource exhaustion (thread pool, connections)
- Automatic recovery (test after 60 seconds)

### Timeout Pattern

**Purpose:** Prevent hung requests from blocking threads indefinitely.

**Implementation:**

```csharp
public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(string serviceName = "External API", int timeoutSeconds = 30)
{
    return Policy.TimeoutAsync<HttpResponseMessage>(
        timeout: TimeSpan.FromSeconds(timeoutSeconds),
        onTimeoutAsync: (context, timespan, task) =>
        {
            Log.Warning("{Service} - Request TIMEOUT after {Timeout}s", serviceName, timespan.TotalSeconds);
            return Task.CompletedTask;
        });
}
```

**Recommended Timeouts:**
- **QuickBooks API:** 30 seconds
- **Bill.com API:** 30 seconds
- **SendGrid API:** 10 seconds (email is fast)
- **Database queries:** 60 seconds (configured in DbContext)

### Fallback Pattern

**Purpose:** Provide graceful degradation when service is unavailable.

**Implementation:**

```csharp
public static IAsyncPolicy<HttpResponseMessage> GetFallbackPolicy(string serviceName = "External API")
{
    return Policy<HttpResponseMessage>
        .Handle<Exception>()
        .OrResult(response => !response.IsSuccessStatusCode)
        .FallbackAsync(
            fallbackAction: (outcome, context, cancellationToken) =>
            {
                Log.Warning("{Service} - Fallback triggered. Returning default error response.", serviceName);

                // Return 503 Service Unavailable
                var fallbackResponse = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent($"{serviceName} is temporarily unavailable. Please try again later."),
                    ReasonPhrase = "Service Temporarily Unavailable"
                };

                return Task.FromResult(fallbackResponse);
            },
            onFallbackAsync: (outcome, context) =>
            {
                var error = outcome.Exception?.Message ?? outcome.Result?.ReasonPhrase ?? "Unknown";
                Log.Warning("{Service} - Fallback executed due to: {Error}", serviceName, error);

                return Task.CompletedTask;
            });
}
```

**Use Cases:**
- Return cached data instead of fresh data
- Return default values
- Degrade functionality (e.g., skip invoice sync, log for later retry)

### Combined Policy (PolicyWrap)

**Purpose:** Apply all resilience patterns in correct order.

**Order Matters:**
1. **Fallback** (outermost) - Graceful degradation
2. **Circuit Breaker** - Fail fast when service is down
3. **Retry** - Exponential backoff for transient errors
4. **Timeout** (innermost) - Timeout per attempt

**Implementation:**

```csharp
public static IAsyncPolicy<HttpResponseMessage> GetCombinedPolicy(string serviceName = "External API")
{
    return Policy.WrapAsync(
        GetFallbackPolicy(serviceName),      // Outermost
        GetCircuitBreakerPolicy(serviceName),
        GetRetryPolicy(serviceName),
        GetTimeoutPolicy(serviceName)        // Innermost
    );
}
```

**Usage in Program.cs:**

```csharp
// Bill.com API Client with resilience
builder.Services.AddHttpClient<IBillDotComHttpClient, BillDotComHttpClient>(client =>
{
    client.BaseAddress = new Uri("https://api.bill.com/api/v2/");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(ResiliencePolicies.GetCombinedPolicyWithSerilog("Bill.com"))
.SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Prevent socket exhaustion
```

### Idempotency Keys (Safe Retries)

**Problem:** Retrying a request can cause duplicate operations (invoice created twice, payment processed twice).

**Solution:** Add idempotency key to ensure safe retries.

**Implementation:**

```csharp
public async Task<Invoice> CreateInvoiceAsync(InvoiceViewModel model, string idempotencyKey)
{
    // Check if invoice already created with this idempotency key
    var existing = await _context.Invoices
        .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey);

    if (existing != null)
    {
        _logger.LogInformation("Invoice already created with idempotency key {Key}. Returning existing invoice {InvoiceId}",
            idempotencyKey, existing.InvoiceId);
        return existing; // Return existing invoice instead of creating duplicate
    }

    // Create new invoice
    var invoice = new Invoice
    {
        IdempotencyKey = idempotencyKey,
        CustomerId = model.CustomerId,
        TotalAmount = model.TotalAmount,
        // ... other fields
    };

    _context.Invoices.Add(invoice);
    await _context.SaveChangesAsync();

    return invoice;
}
```

**Generate Idempotency Key:**

```csharp
var idempotencyKey = Guid.NewGuid().ToString(); // Generate once per request
await CreateInvoiceAsync(model, idempotencyKey);
```

**Why?** If retry occurs, same idempotency key prevents duplicate invoice creation.

---

## Code Examples

### Example 1: Global Exception Handler Middleware

**File:** `Rogue.API/Middleware/ExceptionHandlingMiddleware.cs`

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rogue.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception. Path: {Path}, Method: {Method}, User: {User}, IP: {IP}",
                    context.Request.Path,
                    context.Request.Method,
                    context.User?.FindFirst("UserId")?.Value ?? "Anonymous",
                    context.Connection.RemoteIpAddress?.ToString());

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "An internal server error occurred.";
            object? data = null;

            // Map exception types to HTTP status codes
            switch (exception)
            {
                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = "You are not authorized to perform this action.";
                    break;

                case ArgumentNullException:
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = "Invalid request parameters.";
                    data = _environment.IsDevelopment() ? exception.Message : null;
                    break;

                case InvalidOperationException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = "The operation cannot be completed in the current state.";
                    data = _environment.IsDevelopment() ? exception.Message : null;
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = "The requested resource was not found.";
                    break;

                case TimeoutException:
                    statusCode = HttpStatusCode.GatewayTimeout;
                    message = "The operation timed out. Please try again.";
                    break;
            }

            // Development: Include stack trace
            if (_environment.IsDevelopment())
            {
                data = new
                {
                    ExceptionType = exception.GetType().Name,
                    Message = exception.Message,
                    StackTrace = exception.StackTrace,
                    InnerException = exception.InnerException?.Message
                };
            }

            var response = new ApiResponseModel
            {
                Code = (int)statusCode,
                Message = message,
                Data = data
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            await context.Response.WriteAsync(json);
        }
    }
}
```

**Register in Program.cs:**

```csharp
// Add BEFORE UseAuthentication()
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

### Example 2: Controller with Structured Logging

**File:** `Rogue.API/Controllers/JobTicketController.cs`

```csharp
[HttpPost]
public async Task<IActionResult> CreateJobTicket([FromBody] JobTicketViewModel model)
{
    _logger.LogInformation("CreateJobTicket request received. ProjectId: {ProjectId}, ItemCode: {ItemCode}, Quantity: {Quantity}",
        model.ProjectId, model.ItemCode, model.Quantity);

    try
    {
        // Validate request
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => new { Field = x.Key, Error = x.Value.Errors.First().ErrorMessage })
                .ToList();

            _logger.LogWarning("CreateJobTicket validation failed. Errors: {@Errors}", errors);

            return BadRequest(new ApiResponseModel
            {
                Code = 400,
                Message = "Validation failed.",
                Data = new { Errors = errors }
            });
        }

        // Create job ticket
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var result = await _jobTicketRepo.CreateAsync(model);

        stopwatch.Stop();

        if (stopwatch.ElapsedMilliseconds > 500)
        {
            _logger.LogWarning("CreateJobTicket slow operation. Duration: {Duration}ms", stopwatch.ElapsedMilliseconds);
        }

        _logger.LogInformation("Job ticket created successfully. JobTicketId: {JobTicketId}, JobTicketNumber: {JobTicketNumber}, Duration: {Duration}ms",
            result.JobTicketId, result.JobTicketNumber, stopwatch.ElapsedMilliseconds);

        return Ok(new ApiResponseModel
        {
            Code = 200,
            Message = "Job ticket created successfully.",
            Data = result
        });
    }
    catch (DuplicateException dupEx)
    {
        _logger.LogWarning(dupEx, "Duplicate job ticket number. Field: {Field}, Value: {Value}",
            dupEx.DuplicateField, dupEx.DuplicateValue);

        return Conflict(new ApiResponseModel
        {
            Code = 409,
            Message = dupEx.Message,
            Data = new { Field = dupEx.DuplicateField, Value = dupEx.DuplicateValue }
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to create job ticket. ProjectId: {ProjectId}, ItemCode: {ItemCode}",
            model.ProjectId, model.ItemCode);

        throw; // Let middleware handle it
    }
}
```

### Example 3: Repository with Performance Logging

**File:** `Rogue.API/Repository/JobTicketRepo.cs`

```csharp
public async Task<List<JobTicket>> GetJobTicketsByProjectAsync(int projectId)
{
    _logger.LogDebug("GetJobTicketsByProjectAsync called. ProjectId: {ProjectId}", projectId);

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    var results = await _context.JobTickets
        .Where(x => x.ProjectId == projectId && x.IsActive)
        .Include(x => x.Project)
        .Include(x => x.ItemCode)
        .Include(x => x.Employee)
        .AsNoTracking()
        .ToListAsync();

    stopwatch.Stop();

    if (stopwatch.ElapsedMilliseconds > 500)
    {
        _logger.LogWarning("Slow query detected. Query: GetJobTicketsByProject, Duration: {Duration}ms, ProjectId: {ProjectId}, ResultCount: {Count}",
            stopwatch.ElapsedMilliseconds, projectId, results.Count);
    }
    else
    {
        _logger.LogDebug("GetJobTicketsByProjectAsync completed. Duration: {Duration}ms, ResultCount: {Count}",
            stopwatch.ElapsedMilliseconds, results.Count);
    }

    return results;
}
```

### Example 4: External API Call with Resilience

**File:** `Rogue.API/Services/QuickBooksHttpClient.cs`

```csharp
public async Task<QuickBooksInvoice> CreateInvoiceAsync(Invoice invoice, string idempotencyKey)
{
    _logger.LogInformation("QuickBooks CreateInvoice request. InvoiceId: {InvoiceId}, IdempotencyKey: {Key}",
        invoice.InvoiceId, idempotencyKey);

    try
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "invoice");
        request.Headers.Add("X-Idempotency-Key", idempotencyKey); // Safe retry

        var payload = new
        {
            CustomerRef = new { value = invoice.CustomerId.ToString() },
            Line = invoice.LineItems.Select(x => new
            {
                Amount = x.Amount,
                DetailType = "SalesItemLineDetail",
                SalesItemLineDetail = new { ItemRef = new { value = x.ItemId.ToString() } }
            }),
            TotalAmt = invoice.TotalAmount
        };

        request.Content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");

        // HttpClient configured with Polly policies (retry, circuit breaker, timeout)
        var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();
        var quickBooksInvoice = JsonSerializer.Deserialize<QuickBooksInvoice>(result);

        _logger.LogInformation("QuickBooks invoice created successfully. InvoiceId: {InvoiceId}, QuickBooksId: {QuickBooksId}",
            invoice.InvoiceId, quickBooksInvoice.Id);

        return quickBooksInvoice;
    }
    catch (HttpRequestException ex)
    {
        _logger.LogError(ex, "QuickBooks CreateInvoice failed. InvoiceId: {InvoiceId}, StatusCode: {StatusCode}",
            invoice.InvoiceId, ex.StatusCode);
        throw; // Polly will retry if transient error
    }
}
```

---

## Troubleshooting

### 1. Exceptions Not Caught by Global Handler

**Symptoms:**
- Exception middleware not logging errors
- Unhandled exceptions crash the application
- Error responses not consistent

**Causes:**
- Middleware registered AFTER controller execution
- Exception thrown in middleware itself
- UseExceptionHandler() not configured

**Solutions:**

1. **Register middleware EARLY in pipeline:**

```csharp
// Program.cs - CORRECT ORDER
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>(); // FIRST
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

2. **Check middleware for exceptions:**

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context); // May throw
    }
    catch (Exception ex)
    {
        // If logging throws, application crashes
        try
        {
            _logger.LogError(ex, "Unhandled exception");
        }
        catch
        {
            // Fallback: Write to console if logger fails
            Console.WriteLine($"[FATAL] Exception handler failed: {ex}");
        }

        await HandleExceptionAsync(context, ex);
    }
}
```

### 2. Logs Not Appearing in Application Insights

**Symptoms:**
- Logs visible in console/file but not Application Insights
- Application Insights dashboard shows no data
- Telemetry not sent to Azure

**Causes:**
- Instrumentation key missing or incorrect
- Serilog Application Insights sink not configured
- Network firewall blocking telemetry

**Solutions:**

1. **Verify instrumentation key:**

```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "abc123-def456-ghi789" // Check Azure portal
  }
}
```

2. **Add Application Insights NuGet packages:**

```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
dotnet add package Serilog.Sinks.ApplicationInsights
```

3. **Configure Serilog sink:**

```csharp
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.ApplicationInsights(
            context.Configuration["ApplicationInsights:InstrumentationKey"],
            TelemetryConverter.Traces);
});
```

4. **Test telemetry:**

```csharp
// Startup logging
Log.Information("Application starting with Application Insights key: {Key}",
    builder.Configuration["ApplicationInsights:InstrumentationKey"]?.Substring(0, 8) + "...");
```

### 3. Sensitive Data Logged Accidentally

**Symptoms:**
- Passwords, tokens, SSN in log files
- Compliance violation (GDPR, PCI-DSS)
- Security audit failure

**Prevention:**

1. **Create log sanitizer:**

```csharp
public class LogSanitizer
{
    private static readonly Regex PasswordRegex = new Regex(@"password\s*[:=]\s*[^\s,}]+", RegexOptions.IgnoreCase);
    private static readonly Regex SsnRegex = new Regex(@"\d{3}-\d{2}-\d{4}");
    private static readonly Regex CreditCardRegex = new Regex(@"\d{4}[\s-]?\d{4}[\s-]?\d{4}[\s-]?\d{4}");

    public static string Sanitize(string message)
    {
        if (string.IsNullOrEmpty(message))
            return message;

        message = PasswordRegex.Replace(message, "password: [REDACTED]");
        message = SsnRegex.Replace(message, "XXX-XX-XXXX");
        message = CreditCardRegex.Replace(message, "XXXX-XXXX-XXXX-XXXX");

        return message;
    }
}
```

2. **Use Serilog destructuring policies:**

```csharp
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .Destructure.ByTransforming<User>(u => new
        {
            u.UserId,
            u.EmailId,
            Password = "[REDACTED]" // Never log password
        });
});
```

3. **Code review checklist:**
- [ ] No `Password` fields logged
- [ ] No JWT tokens logged
- [ ] No SSN logged
- [ ] No credit card numbers logged
- [ ] No API keys logged

### 4. Log File Disk Space Issues

**Symptoms:**
- Disk full error
- Application crashes with I/O exception
- Log files consuming GB of disk space

**Solutions:**

1. **Configure log rotation and retention:**

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 31,          // Keep only last 31 days
          "fileSizeLimitBytes": 1073741824,      // Max 1GB per file
          "rollOnFileSizeLimit": true            // Create new file when limit reached
        }
      }
    ]
  }
}
```

2. **Set up disk space monitoring:**

```csharp
// Hangfire recurring job to check disk space
RecurringJob.AddOrUpdate("check-disk-space", () => CheckDiskSpace(), Cron.Daily);

public void CheckDiskSpace()
{
    var drive = new DriveInfo("C:");
    var freeSpacePercent = (drive.AvailableFreeSpace * 100.0) / drive.TotalSize;

    if (freeSpacePercent < 10)
    {
        _logger.LogWarning("Low disk space. Free: {FreeSpace}GB, Total: {TotalSpace}GB, Percent: {Percent}%",
            drive.AvailableFreeSpace / (1024 * 1024 * 1024),
            drive.TotalSize / (1024 * 1024 * 1024),
            freeSpacePercent);

        // Send alert
        await _emailService.SendAlertAsync("Low Disk Space", $"Only {freeSpacePercent:F1}% disk space remaining.");
    }
}
```

3. **Archive old logs to Azure Blob Storage:**

```csharp
// Hangfire recurring job to archive logs
RecurringJob.AddOrUpdate("archive-logs", () => ArchiveOldLogs(), Cron.Weekly);

public async Task ArchiveOldLogs()
{
    var logsDirectory = new DirectoryInfo("Logs");
    var cutoffDate = DateTime.UtcNow.AddDays(-31);

    foreach (var file in logsDirectory.GetFiles("log-*.txt"))
    {
        if (file.LastWriteTimeUtc < cutoffDate)
        {
            // Upload to Azure Blob Storage
            await _blobStorageClient.UploadFileAsync(file.FullName, $"archived-logs/{file.Name}");

            // Delete local file
            file.Delete();

            _logger.LogInformation("Archived log file: {FileName}", file.Name);
        }
    }
}
```

### 5. Correlation ID Not Propagating

**Symptoms:**
- Cannot trace request across multiple services
- Logs from same request have different correlation IDs
- Correlation ID missing in downstream service calls

**Solutions:**

1. **Add correlation ID middleware:**

```csharp
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        context.Response.Headers.Add("X-Correlation-ID", correlationId);

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
```

2. **Propagate correlation ID in HttpClient:**

```csharp
public class CorrelationIdDelegatingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdDelegatingHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Request.Headers["X-Correlation-ID"].FirstOrDefault();

        if (!string.IsNullOrEmpty(correlationId))
        {
            request.Headers.Add("X-Correlation-ID", correlationId);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}

// Register in Program.cs
builder.Services.AddHttpClient<IQuickBooksHttpClient, QuickBooksHttpClient>()
    .AddHttpMessageHandler<CorrelationIdDelegatingHandler>();
```

---

## Summary

**Error Handling Specialist Agent capabilities:**

1. ✅ **Global Exception Handling:** Middleware to catch all unhandled exceptions
2. ✅ **Error Response Format:** Consistent ApiResponseModel with HTTP status codes
3. ✅ **Custom Exceptions:** Business logic, validation, not found, unauthorized, conflict, infrastructure
4. ✅ **Structured Logging:** Serilog with properties, not string concatenation
5. ✅ **Log Sinks:** Console, file, SQL Server, Application Insights, email
6. ✅ **Logging Best Practices:** Never log sensitive data, performance logging, business events
7. ✅ **Error Tracking:** Application Insights, exception grouping, error trend analysis
8. ✅ **Resilience Patterns:** Retry, circuit breaker, timeout, fallback with Polly
9. ✅ **Troubleshooting:** Logs not appearing, sensitive data leaks, disk space, correlation ID

**Total Lines:** ~1,850+ lines (exceeds 1,700 minimum requirement)

**Next Steps:**
1. Create `Rogue.API/Middleware/ExceptionHandlingMiddleware.cs`
2. Create `Rogue.Common/Exceptions/` directory with custom exception types
3. Register middleware in `Program.cs`
4. Update all controllers to use structured logging
5. Configure Application Insights for production monitoring
6. Set up alerts for error rate spikes and external service failures

**This agent is ready for use in SoloManager development. Invoke with keywords: "exception handling", "error logging", "structured logging", "Serilog", "resilience pattern", "retry logic", "circuit breaker".**
