# SoloManager Architecture Baseline Document
**Analysis Date:** 2025-09-25
**Framework Version:** .NET Core 3.1 (Target: .NET 6)
**Analyzed By:** Instance 1 - Lead Migration Architect

## EXECUTIVE SUMMARY

SoloManager is a comprehensive 3-tier construction management application built on .NET Core 3.1. The solution comprises 2,280 C# files across 3 projects with 216 controllers, extensive Entity Framework integration, and multiple third-party dependencies including Telerik UI, Hangfire, and QuickBooks SDK.

## SOLUTION ARCHITECTURE

### Project Structure Overview
```
Solomanager-dev/
├── Rogue.sln                          # Main solution file
├── Rogue.Web/                         # MVC Web Application (netcoreapp3.1)
│   ├── Controllers/                   # 104 MVC Controllers
│   ├── Views/                         # Razor views with Telerik UI
│   ├── Areas/Vendor/                  # Vendor portal area
│   ├── Models/                        # View models
│   └── wwwroot/                       # Static assets
├── Rogue.API/                         # Web API Backend (netcoreapp3.1)
│   ├── Controllers/                   # 102 API Controllers
│   ├── Repository/                    # Repository pattern implementations
│   ├── Data/                          # DbContext and data configuration
│   ├── Helpers/                       # Utility classes
│   └── EmailTemplates/                # HTML email templates
└── Rogue.Common/                      # Shared Library (netstandard2.0)
    ├── DBModels/                      # Entity Framework models
    └── Models/                        # Shared DTOs and view models
```

### Architecture Layers

#### 1. Presentation Layer (Rogue.Web)
- **Technology**: ASP.NET Core 3.1 MVC
- **UI Framework**: Telerik UI for ASP.NET Core 2023.3.1114
- **Authentication**: Session-based with JWT token integration
- **Areas**: Main application + Vendor portal
- **Controllers**: 104 MVC controllers handling web UI
- **Views**: Razor pages with extensive Telerik components

#### 2. API Layer (Rogue.API)
- **Technology**: ASP.NET Core 3.1 Web API
- **Authentication**: JWT Bearer tokens
- **Controllers**: 102 API controllers
- **Repository Pattern**: Extensive use of IRepository interfaces
- **Background Jobs**: Hangfire integration
- **Documentation**: Swagger/OpenAPI (development only)

#### 3. Data Access Layer (Rogue.Common)
- **Technology**: .NET Standard 2.0
- **ORM**: Entity Framework Core 3.1.15
- **Database**: SQL Server
- **Models**: 305+ Entity Framework models
- **Shared Logic**: Business DTOs and common utilities

## DEPENDENCY INJECTION ARCHITECTURE

### Service Registration Pattern
The application uses extensive DI container registration with 80+ scoped services:

```csharp
// Repository Pattern Registration
services.AddScoped<IUserRepo, UserRepo>();
services.AddScoped<IJobTicketRepo, JobTicketRepo>();
services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
// ... 80+ similar registrations
```

### Key Service Categories
1. **Repository Services**: 60+ data access repositories
2. **Helper Services**: JWT, Claims, Email, Scheduling helpers
3. **Integration Services**: QuickBooks, Bill.com, Azure Email
4. **Background Services**: Hangfire job processing

## DATABASE ARCHITECTURE

### Entity Framework Configuration
- **Context**: `RogueDbContext` with SQL Server provider
- **Connection**: SQL Server via connection string
- **Models**: 305+ entity models in `Rogue.Common/DBModels/`
- **Migrations**: Code-first approach

### Key Business Entities
- **Core Operations**: JobTickets, Invoices, PurchaseOrders
- **Asset Management**: ManageAsset, AssetCategory, AssetLocation
- **HR Management**: Employee, TimeSheet, PerformanceReview
- **Financial**: Vendors, Customers, Payments, Taxes
- **Project Management**: Projects, ChangeOrders, AFE Numbers

## AUTHENTICATION & SECURITY

### Current Implementation
```csharp
// JWT Configuration (Rogue.API/Startup.cs)
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,    // Security Issue
            ValidateAudience = false   // Security Issue
        };
    });
```

### Known Security Issues
- **CORS**: `AllowAnyOrigin()` in production
- **JWT**: Disabled issuer/audience validation
- **Hangfire**: Unsecured dashboard with `AllowAllDashboardAuthFilter`
- **HTTPS**: `RequireHttpsMetadata = false` in JWT config

## INTEGRATION ARCHITECTURE

### External System Integrations

#### 1. QuickBooks Integration
- **Package**: IppDotNetSdkForQuickBooksApiV3 v14.6.4
- **Purpose**: Financial data synchronization
- **Implementation**: `QuickBookHelper` and `QuickbookRepository`
- **Status**: .NET Standard 2.0 compatible

#### 2. Bill.com Integration
- **Purpose**: Accounts payable processing
- **Implementation**: `BillDotComRepository`
- **Status**: Custom REST API integration

#### 3. Hangfire Background Jobs
- **Package**: Hangfire.AspNetCore v1.8.4
- **Purpose**: Background job processing, recurring tasks
- **Storage**: SQL Server storage
- **Dashboard**: Unsecured at `/hangfire` endpoint

#### 4. Email Services
- **Primary**: SendGrid v9.29.3
- **Secondary**: Azure Email Service
- **Templates**: 50+ HTML email templates

### File Management
- **Storage**: Local file system in `Resources/` directory
- **Types**: Documents, images, attachments, invoices
- **Processing**: Magick.NET for image manipulation
- **PDF Generation**: iTextSharp and PDFsharp

## CONFIGURATION PATTERNS

### Application Settings Structure
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "SQL Server connection"
  },
  "APIURL": {
    "BaseURL": "API base configuration"
  },
  "Logging": {
    "PathFormat": "File logging configuration",
    "OutputTemplate": "Log format template"
  },
  "JWT": {
    "SecretKey": "JWT signing key",
    "Issuer": "Token issuer",
    "Audience": "Token audience"
  }
}
```

### Environment-Specific Configuration
- **Development**: Full Swagger UI, detailed logging
- **Staging**: Limited debug features
- **Production**: Swagger disabled, production logging

## BUILD & DEPLOYMENT

### Current Build Configuration
- **Solution File**: `Rogue.sln`
- **Target Framework**: `netcoreapp3.1` (Web/API), `netstandard2.0` (Common)
- **Language Version**: C# 9.0 (explicitly set in Rogue.API)
- **Build Tools**: .NET Core CLI, Visual Studio

### Deployment Architecture
- **Web Application**: IIS hosting (typical)
- **API Backend**: Self-hosted or IIS
- **Database**: SQL Server on-premises or cloud
- **Background Jobs**: Hangfire server process

## PERFORMANCE CHARACTERISTICS

### Known Performance Patterns
- **Repository Pattern**: Heavy use across all data operations
- **Dependency Injection**: 80+ scoped services per request
- **Entity Framework**: Extensive LINQ usage, potential N+1 issues
- **Session Management**: ASP.NET Core sessions for web application
- **Caching**: Memory caching configured but usage patterns unknown

### Resource Usage
- **Memory**: Extensive object graphs through EF Core
- **CPU**: Background job processing via Hangfire
- **I/O**: File system operations for document storage
- **Network**: External API calls to QuickBooks, Bill.com

## CODE ORGANIZATION PATTERNS

### Repository Pattern Implementation
```csharp
// Standard repository interface pattern
public interface IJobTicketRepo
{
    Task<List<JobTicket>> GetAllAsync();
    Task<JobTicket> GetByIdAsync(int id);
    Task<bool> CreateAsync(JobTicket jobTicket);
    Task<bool> UpdateAsync(JobTicket jobTicket);
    Task<bool> DeleteAsync(int id);
}
```

### Controller Architecture
- **API Controllers**: RESTful endpoints returning JSON
- **MVC Controllers**: Server-side rendering with Razor
- **Area Controllers**: Separate vendor portal functionality
- **Base Controllers**: Common functionality inheritance

## TECHNOLOGY STACK INVENTORY

### Core Framework
- **.NET Version**: Core 3.1 (Target: .NET 6)
- **C# Version**: 9.0 (Rogue.API), default (others)
- **ASP.NET Core**: 3.1.x with MVC and Web API

### Major Dependencies
| Package | Version | Purpose | Migration Impact |
|---------|---------|---------|------------------|
| Microsoft.EntityFrameworkCore | 3.1.15 | Data Access | HIGH - Breaking changes |
| Telerik.UI.for.AspNet.Core | 2023.3.1114 | UI Components | CRITICAL - Compatibility risk |
| Hangfire.AspNetCore | 1.8.4 | Background Jobs | MEDIUM - Schema updates |
| Microsoft.AspNetCore.Authentication.JwtBearer | 3.1.15 | Authentication | HIGH - Security updates |
| IppDotNetSdkForQuickBooksApiV3 | 14.6.4 | QuickBooks API | LOW - .NET Standard |
| SendGrid | 9.29.3 | Email Service | LOW - Current version |

### Development Dependencies
- **Swashbuckle.AspNetCore**: API documentation
- **Microsoft.VisualStudio.Web.CodeGeneration.Design**: Scaffolding
- **Serilog.Extensions.Logging.File**: File logging

## MIGRATION IMPACT ANALYSIS

### High-Impact Areas
1. **Startup Configuration**: Conversion to minimal hosting model
2. **Entity Framework**: Breaking changes in 6.0
3. **Authentication**: JWT configuration updates
4. **Telerik UI**: Compatibility verification required

### Medium-Impact Areas
1. **Dependency Injection**: Service registration patterns
2. **Middleware Pipeline**: Configuration updates
3. **Background Jobs**: Hangfire compatibility

### Low-Impact Areas
1. **Business Logic**: Repository implementations
2. **Data Models**: Entity definitions
3. **External APIs**: Most integrations use .NET Standard

## TESTING INFRASTRUCTURE

### Current State
- **Unit Tests**: No test projects found in solution
- **Integration Tests**: No dedicated test infrastructure
- **Testing Strategy**: Manual testing appears to be primary method

### Testing Requirements for Migration
- **Unit Tests**: Need to create for critical business logic
- **Integration Tests**: API endpoint testing
- **UI Tests**: Telerik component functionality
- **Database Tests**: Entity Framework migration validation

## DOCUMENTATION & KNOWLEDGE BASE

### Available Documentation
- **CLAUDE.md**: Comprehensive codebase guide
- **README.md**: Basic project information
- **Code Comments**: Varies by module
- **API Documentation**: Swagger for development

### Knowledge Gaps
- **Architecture Decisions**: Limited ADR documentation
- **Business Rules**: Embedded in code, not externally documented
- **Deployment Procedures**: Not formally documented
- **Performance Baselines**: No established metrics

## RECOMMENDATIONS FOR MIGRATION

### Phase 1: Immediate Actions
1. Create comprehensive test suite
2. Document current performance baselines
3. Research Telerik UI .NET 6 compatibility
4. Plan Entity Framework migration strategy

### Phase 2: Preparation
1. Address security vulnerabilities
2. Modernize configuration patterns
3. Implement logging and monitoring
4. Create rollback procedures

### Phase 3: Migration Execution
1. Update target frameworks incrementally
2. Migrate packages by priority
3. Address breaking changes systematically
4. Validate functionality continuously

## CONCLUSION

SoloManager represents a mature, feature-rich construction management application with significant complexity across multiple domains. The migration to .NET 6 presents moderate-to-high complexity due to the extensive dependency graph, particularly around Telerik UI components and Entity Framework.

**Critical Success Factors:**
- Telerik UI compatibility verification
- Entity Framework migration planning
- Security vulnerability remediation
- Comprehensive testing strategy
- Performance baseline maintenance

**Migration Readiness Assessment:** MEDIUM-HIGH
- Architecture is well-structured for migration
- Dependencies require careful analysis
- Security issues provide migration opportunity
- Business logic complexity requires thorough testing

---

**Document Version:** 1.0
**Last Updated:** 2025-09-25 16:30:00
**Next Review:** Instance 2 - Code Compatibility Analysis