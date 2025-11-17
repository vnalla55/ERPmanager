# SoloManager - Construction Management System

Comprehensive construction management platform for equipment rental, job tracking, project management, and financial operations.

## Tech Stack

- **.NET 6** (upgraded from .NET Core 3.1 - November 2025)
- **SQL Server** - Database
- **Entity Framework Core** - ORM
- **Hangfire** - Background job scheduling
- **SignalR** - Real-time communication
- **Telerik UI** - Rich web interface

## Migration Status

✅ **Phase 1.0 & 1.1 Complete** (November 17, 2025)
- Database schema: 7 tables verified correct, 1 column renamed
- Code quality: 598 misspellings fixed across 92 files
- Documentation: Root directory consolidated (industry standard achieved)
- Git commit: 824338c

⏳ **Phase 1.2 Starting** (Hangfire Re-enablement)
- Estimated: 18 hours
- Goal: Restore background job processing
- Tasks: Fix configuration, re-enable server, restore job scheduling

## Quick Start

See [docs/README.md](docs/README.md) for complete documentation.

## Development Guidelines

See [CLAUDE.md](CLAUDE.md) for AI development guidelines and coding standards.

## Documentation

- **Active Plans:** `docs/plans/active/` - Current implementation work
- **Audits:** `docs/audits/` - Code and database audits
- **Archive:** `.archive/` - Completed work and historical artifacts
- **Deployment:** `docs/deployment/` - Azure deployment guides

## Project Structure

```
Rogue.sln                    # Main solution file
├── Rogue.API/              # ASP.NET Core Web API (.NET 6)
├── Rogue.Web/              # ASP.NET Core MVC Web Application
├── Rogue.Common/           # Shared business logic and models
├── docs/                   # Documentation
├── scripts/                # Database and setup scripts
└── .archive/               # Completed work
```

## Key Features

- **Project Management** - Construction project lifecycle tracking
- **Job Tickets** - Work order management and billing
- **Equipment Management** - Fleet and asset tracking
- **Financial Operations** - Invoicing, purchase orders, expense management
- **Vendor Portal** - External vendor integration
- **Time Tracking** - Employee timesheets and payroll integration

## Development Environment

### Prerequisites
- .NET 6 SDK (migrated from .NET Core 3.1 in November 2025)
- SQL Server access to development database
- Visual Studio 2022 or VS Code with C# extensions

### Running the Applications

```bash
# Start API (Port 44365)
cd Rogue.API
dotnet run --urls "https://localhost:44365"

# Start Web Application (Port 5002)
cd Rogue.Web
dotnet run --urls "https://localhost:5002"
```

## Contributing

See project-specific guidelines in [CLAUDE.md](CLAUDE.md) for:
- Test-Driven Development (TDD) requirements
- Security-first development practices
- Code quality standards
- Commit conventions

## License

Proprietary - SoloManager Construction Management System
