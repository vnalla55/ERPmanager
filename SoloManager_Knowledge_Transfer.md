# SoloManager Application - Knowledge Transfer Document

## Table of Contents
1. [System Overview](#system-overview)
2. [Architecture](#architecture)
3. [Technology Stack](#technology-stack)
4. [Project Structure](#project-structure)
5. [Database Configuration](#database-configuration)
6. [Development Environment Setup](#development-environment-setup)
7. [Core Modules](#core-modules)
8. [Authentication & Security](#authentication--security)
9. [Third-Party Integrations](#third-party-integrations)
10. [Deployment](#deployment)
11. [Maintenance & Troubleshooting](#maintenance--troubleshooting)
12. [Development Guidelines](#development-guidelines)

---

## System Overview

SoloManager is a comprehensive business management application designed for field service operations, project management, and financial tracking. The system manages:

- **Field Operations**: Job tickets, equipment tracking, employee management
- **Financial Management**: Invoicing, purchase orders, expense tracking
- **Asset Management**: Equipment, fleet, and inventory management
- **Project Management**: Customer projects, bidding, and approval workflows
- **Integration**: QuickBooks and Bill.com synchronization

### Business Context
- **Industry**: Field service management, construction, oil & gas operations
- **Primary Users**: Field workers, project managers, administrators, vendors
- **Key Business Processes**: Job tracking, invoicing, equipment management, vendor management

---

## Architecture

### Application Architecture
```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Rogue.Web     │    │   Rogue.API     │    │  Rogue.Common   │
│   (MVC App)     │◄──►│  (REST API)     │◄──►│   (Shared)      │
│   Port: 5002/3  │    │  Port: 5000/1   │    │   (Models)      │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         │                       │                       │
         ▼                       ▼                       ▼
┌─────────────────────────────────────────────────────────────────┐
│                    SQL Server Database                          │
│                  (SoloManager_Dev)                             │
│                 Server: 4.151.208.93                           │
└─────────────────────────────────────────────────────────────────┘
```

### Framework: .NET 6.0
- **API**: ASP.NET Core Web API
- **Web**: ASP.NET Core MVC
- **Authentication**: JWT Bearer tokens
- **Background Jobs**: Hangfire
- **ORM**: Entity Framework Core

---

## Technology Stack

### Backend Technologies
- **.NET 6.0** - Core framework (upgraded from .NET Core 3.1)
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Primary database
- **Hangfire** - Background job processing
- **JWT** - Authentication tokens
- **Swagger/OpenAPI** - API documentation

### Frontend Technologies
- **ASP.NET Core MVC** - Server-side rendering
- **JavaScript/jQuery** - Client-side interactions
- **Bootstrap** - UI framework
- **HTML5/CSS3** - Markup and styling

### Third-Party Services
- **QuickBooks API** - Financial data synchronization
- **Bill.com API** - Invoice and payment processing
- **SMTP** - Email notifications
- **Azure Storage** (Optional) - File storage

---

## Project Structure

### Solution Components

#### 1. Rogue.API
**Purpose**: REST API backend service
**Port**: 5000 (HTTP), 5001 (HTTPS)

```
Rogue.API/
├── Controllers/         # API endpoints (97+ controllers)
├── Data/               # Database context
├── Helpers/            # Utility classes
├── IRepository/        # Repository interfaces
├── Repository/         # Data access layer
├── CustomBinding/      # Model binding
├── EmailTemplates/     # Email templates
├── InvoiceTemplate/    # Invoice generation
├── PugPdf.Core/       # PDF generation
├── Program.cs          # Application entry point
├── Startup.cs          # Service configuration
└── appsettings.json    # Configuration
```

#### 2. Rogue.Web
**Purpose**: MVC web application frontend
**Port**: 5002 (HTTP), 5003 (HTTPS)

```
Rogue.Web/
├── Areas/              # MVC areas
├── Controllers/        # MVC controllers
├── Views/              # Razor views
├── Models/             # View models
├── wwwroot/           # Static files
├── Helpers/           # UI helpers
├── Hub/               # SignalR hubs
├── Service/           # Business services
├── Program.cs         # Application entry point
├── Startup.cs         # Service configuration
└── appsettings.json   # Configuration
```

#### 3. Rogue.Common
**Purpose**: Shared models and utilities

```
Rogue.Common/
├── Models/             # 200+ shared view models
├── DBModels/          # Database entity models
├── Enums/             # Enumeration types
└── Helper/            # Shared utilities
```

---

## Database Configuration

### Connection Details
- **Server**: 4.151.208.93,1433
- **Database**: SoloManager_Dev
- **Authentication**: SQL Server Authentication
- **User**: solodevuser
- **Connection String**: 
  ```
  Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;
  ```

### Key Database Objects
- **Tables**: Employee, Customer, JobTicket, Invoice, PurchaseOrder, Asset, Project
- **Views**: Various reporting and summary views
- **Stored Procedures**: Business logic and complex queries
- **Functions**: Calculation and utility functions

---

## Development Environment Setup

### Prerequisites
1. **Visual Studio 2022** or **VS Code**
2. **.NET 6.0 SDK**
3. **SQL Server Management Studio** (SSMS)
4. **Git** for version control

### Local Development Setup

#### 1. Clone Repository
```bash
git clone [repository-url]
cd Solomanager-dev
```

#### 2. Restore Dependencies
```bash
dotnet restore
```

#### 3. Update Database Connection
Update `appsettings.json` in both projects:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=4.151.208.93,1433;Database=SoloManager_Dev;User Id=solodevuser;Password=1careStar;MultipleActiveResultSets=True;"
  }
}
```

#### 4. Build Solutions
```bash
# Build API
dotnet build Rogue.API/Rogue.API.csproj

# Build Web
dotnet build Rogue.Web/Rogue.Web.csproj
```

#### 5. Run Applications
```bash
# Terminal 1 - API
cd Rogue.API
dotnet run

# Terminal 2 - Web
cd Rogue.Web
dotnet run
```

### Access URLs
- **API**: https://localhost:5001
- **Web Application**: https://localhost:5003
- **API Documentation**: https://localhost:5001/swagger

---

## Core Modules

### 1. Employee Management
- **Controllers**: EmployeeController, EmployeeTitleController
- **Models**: EmployeeViewModel, EmployeeTitleViewModel
- **Features**: Employee profiles, titles, onboarding, performance reviews

### 2. Customer Management
- **Controllers**: CustomerController, CustomerForemanController
- **Models**: CustomerViewModel, CustomerForemanViewModel
- **Features**: Customer profiles, representatives, pricing sheets

### 3. Job Ticket Management
- **Controllers**: JobTicketController, JobTicketCategoryController
- **Models**: JobTicketViewModel, JobTicketListViewModel
- **Features**: Field ticket creation, tracking, billing

### 4. Invoice Management
- **Controllers**: InvoiceController, CustomerInvoiceController
- **Models**: InvoiceViewModel, InvoiceDetailViewModel
- **Features**: Invoice generation, tracking, payments

### 5. Purchase Order Management
- **Controllers**: PurchaseOrderController, PurchaseOrderInvoiceController
- **Models**: PurchaseOrderViewModel, POListViewModel
- **Features**: PO creation, approval, receiving

### 6. Asset Management
- **Controllers**: ManageAssetController, AssetCategoryController
- **Models**: ManageAssetListViewModel, AssetCategoryViewModel
- **Features**: Equipment tracking, maintenance, assignments

### 7. Project Management
- **Controllers**: ProjectController, ProjectInvoiceController
- **Models**: ProjectViewModel, ProjectDetailViewModel
- **Features**: Project tracking, bidding, customer approvals

### 8. Fleet Management
- **Controllers**: FleetController
- **Models**: FleetViewModel
- **Features**: Vehicle tracking, assignments, rates

### 9. Vendor Management
- **Controllers**: VendorController, VendorUsersController
- **Models**: VendorViewModel, VendorListViewModel
- **Features**: Vendor profiles, users, purchase orders

---

## Authentication & Security

### JWT Authentication
- **Implementation**: JWT Bearer tokens
- **Configuration**: JwtHelper class
- **Token Expiration**: 60 minutes (configurable)
- **Secret Key**: Stored in appsettings.json

### Authorization Levels
1. **Employee Users**: Standard application access
2. **Admin Users**: Full system access
3. **Vendor Users**: Limited vendor portal access
4. **Branch Admins**: Branch-specific administration

### Security Features
- **Password Encryption**: Secure password hashing
- **Role-based Access**: Permission-based feature access
- **Session Management**: JWT token validation
- **Audit Logging**: User action tracking

---

## Third-Party Integrations

### 1. QuickBooks Integration
- **Purpose**: Financial data synchronization
- **Components**: QuickBookController, QuickBookSettings
- **Features**: 
  - Customer sync
  - Invoice sync
  - Chart of accounts sync
  - Payment sync

### 2. Bill.com Integration
- **Purpose**: Invoice processing and payments
- **Components**: BillDotComController, BillDotComSettings
- **Features**:
  - Invoice upload
  - Payment processing
  - Approval workflows
  - Document management

### 3. Email Services
- **SMTP Configuration**: Configurable email settings
- **Templates**: Email template system
- **Notifications**: Automated notifications

---

## Deployment

### Production Environment
- **Server Environment**: Windows Server with IIS
- **Database**: SQL Server (production instance)
- **Application Pool**: .NET 6.0 runtime

### Configuration Management
```json
{
  "Env": "PRODUCTION",
  "BaseAPIURL": "https://api.solo-manager.com",
  "WebBaseUrl": "https://portal.solo-manager.com",
  "ConnectionStrings": {
    "DefaultConnection": "[Production Connection String]"
  }
}
```

### Deployment Steps
1. **Build Release**: `dotnet publish -c Release`
2. **Database Migration**: Run EF migrations
3. **IIS Setup**: Configure application pools and sites
4. **SSL Certificates**: Install and configure HTTPS
5. **Environment Variables**: Set production configurations

---

## Maintenance & Troubleshooting

### Common Issues

#### 1. Database Connection Issues
- **Symptoms**: 500 errors, timeout exceptions
- **Solutions**: 
  - Verify connection string
  - Check database server status
  - Review firewall settings

#### 2. Authentication Problems
- **Symptoms**: 401 Unauthorized errors
- **Solutions**:
  - Verify JWT configuration
  - Check token expiration
  - Review user permissions

#### 3. Performance Issues
- **Symptoms**: Slow response times
- **Solutions**:
  - Review database queries
  - Check Hangfire job queue
  - Monitor server resources

### Logging
- **Location**: `Logs/` directory
- **Format**: Structured logging with timestamps
- **Levels**: Information, Warning, Error

### Backup Procedures
1. **Database Backup**: Daily automated backups
2. **Application Files**: Version control with Git
3. **Configuration**: Secure configuration backup

---

## Development Guidelines

### Code Standards
- **Naming**: PascalCase for classes, camelCase for variables
- **Architecture**: Repository pattern with dependency injection
- **Error Handling**: Try-catch blocks with proper logging
- **Comments**: XML documentation for public methods

### Testing
- **Unit Tests**: Repository and service layer testing
- **Integration Tests**: API endpoint testing
- **Manual Testing**: UI functionality verification

### Version Control
- **Branching**: Feature branches from main
- **Commits**: Descriptive commit messages
- **Pull Requests**: Code review process

### Performance Considerations
- **Database**: Use indexed queries, avoid N+1 problems
- **API**: Implement pagination for large datasets
- **Caching**: Consider output caching for static data
- **Background Jobs**: Use Hangfire for long-running operations

---

## Key Contacts & Documentation

### Development Team
- **Technical Lead**: [Contact Information]
- **Database Administrator**: [Contact Information]
- **DevOps Engineer**: [Contact Information]

### External Resources
- **.NET 6.0 Documentation**: https://docs.microsoft.com/en-us/dotnet/
- **Entity Framework Core**: https://docs.microsoft.com/en-us/ef/core/
- **Hangfire Documentation**: https://docs.hangfire.io/

### Business Contacts
- **Product Owner**: [Contact Information]
- **Business Analysts**: [Contact Information]
- **End User Representatives**: [Contact Information]

---

## Appendices

### A. API Endpoints Summary
- **Authentication**: `/Account/LoginEmployee`
- **Employees**: `/Employee/*`
- **Customers**: `/Customer/*`
- **Job Tickets**: `/JobTicket/*`
- **Invoices**: `/Invoice/*`
- **Purchase Orders**: `/PurchaseOrder/*`
- **Assets**: `/ManageAsset/*`

### B. Database Schema Summary
- **Core Tables**: ~50 main business tables
- **Lookup Tables**: ~30 reference data tables
- **Audit Tables**: Historical tracking tables
- **Integration Tables**: QuickBooks/Bill.com sync tables

### C. Configuration Reference
- **JWT Settings**: Token configuration
- **Database Settings**: Connection and timeout settings
- **Email Settings**: SMTP configuration
- **Integration Settings**: Third-party API configurations

---

*Document Version: 1.0*  
*Last Updated: August 2025*  
*Next Review: December 2025*
