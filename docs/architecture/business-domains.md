# SoloManager Business Domain Areas

**Last Updated:** 2025-11-17

This document outlines the core business domains and functional areas of the SoloManager construction management system.

---

## Project Management

### Core Functions
- **Projects**: Construction project lifecycle management
- **Job Tickets**: Work order tracking and billing
- **Change Orders**: Project modification requests and approvals
- **Field Tickets**: On-site work documentation

---

## Financial Operations

### Core Functions
- **Invoicing**: Customer billing and payment tracking
- **Purchase Orders**: Vendor procurement workflow
- **Expense Management**: Cost tracking and reporting
- **Price Sheets**: Customer-specific pricing management

---

## Asset & Equipment Management

### Core Functions
- **Fleet Management**: Vehicle and equipment tracking
- **Asset Locations**: Physical location management
- **Maintenance Scheduling**: Equipment service tracking
- **Rental Management**: Equipment rental operations

---

## Human Resources

### Core Functions
- **Employee Management**: Staff information and roles
- **Time Tracking**: Clock in/out and timesheet management
- **Payroll Integration**: Time to payment processing
- **Performance Reviews**: Employee evaluation workflow

---

## Performance Considerations

### Known Optimization Areas
1. **LINQ Performance**: Avoid `.ToList().FirstOrDefault()` patterns
2. **String Operations**: Use string interpolation over concatenation
3. **Database Queries**: Minimize N+1 query problems
4. **Dropdown Loading**: Optimize SelectListItem generation
5. **Resource Management**: Proper using statement implementation

### Monitoring & Logging
- **Serilog**: File-based logging with configurable levels
- **Hangfire Dashboard**: Background job monitoring at `/hangfire`
- **Application Insights**: Performance and error tracking (if configured)

---

## Security Considerations

### Authentication & Authorization
- **JWT Tokens**: Stateless authentication with configurable expiration
- **Role-Based Access**: User roles determine feature access
- **Permission System**: Granular permissions for specific operations
- **Vendor Portal**: Separate authentication for external vendors

### Data Protection
- **SQL Injection**: Parameterized queries and EF Core protection
- **XSS Prevention**: Input validation and output encoding
- **CORS Policy**: Configured for cross-origin requests
- **HTTPS Enforcement**: Required for all production traffic

---

## Integration Points

### External Services
- **QuickBooks**: Financial data synchronization
- **Bill.com**: Accounts payable integration
- **Azure Email Service**: Transactional email delivery
- **SendGrid**: Alternative email service provider

### File Storage
- **Local File System**: Document and image storage in `Resources/` directory
- **Static File Serving**: Direct access to uploaded documents
- **Image Processing**: Magick.NET for image manipulation
- **PDF Generation**: Multiple libraries for document creation

---

## Development Guidelines

### Code Standards
- **Repository Pattern**: All data access through repository interfaces
- **Dependency Injection**: Constructor injection for all dependencies
- **Async/Await**: Asynchronous operations for I/O bound tasks
- **Error Handling**: Consistent exception handling and logging

### Database Operations
- **Entity Framework Migrations**: Schema changes through EF migrations
- **Bulk Operations**: Use appropriate bulk methods for large datasets
- **Connection Management**: DbContext lifecycle management
- **Transaction Scope**: Explicit transactions for multi-operation consistency

### Testing Approach
- **Unit Tests**: Repository and service layer testing
- **Integration Tests**: API endpoint testing
- **Database Tests**: Data access layer validation
- **Manual Testing**: UI workflow validation

---

## Deployment Architecture

### Environment Progression
1. **Local Development**: Developer workstations
2. **Staging**: Pre-production testing environment
3. **Production**: Live customer-facing environment

### Database Deployment
- **Schema Migrations**: EF Core migrations for database updates
- **Data Seeding**: Initial configuration and reference data
- **Backup Strategy**: Regular database backups before deployments

---

**Related Documentation:**
- [Troubleshooting Guide](../troubleshooting.md)
- [Future Roadmap](../roadmap.md)
- [Database Configuration](../../CLAUDE.md#database-configuration)
