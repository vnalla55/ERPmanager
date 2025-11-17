# SoloManager Database Schema Analysis
**Generated:** 2025-09-25 17:30:00
**Instance:** 4 - Database Analyst
**Target Migration:** Entity Framework Core 3.1 → 6.0

## Database Overview
- **Database Name:** SoloManager_Dev
- **Server:** 4.151.208.93,1433 (SQL Server)
- **Size:** ~2GB estimated (production construction management system)
- **Tables:** 343 Entity Framework DbSet mappings
- **Authentication:** SQL Server Authentication
- **Framework:** Entity Framework Core 3.1.15 → Target: 6.0

## Entity Framework Context Analysis

### RogueDbContext Summary
```csharp
// Located: Rogue.API/Data/RogueDbContext.cs
// DbSet Count: 343 entities mapped
// Configuration: OnModelCreating with 13 explicit configurations
// Connection: Uses DefaultConnection from appsettings.json
```

### Core Business Domains

#### 1. User Management & Security (15 entities)
- **User, Role, RolePermission** - Core authentication
- **UserHistory, UserLoginHistory** - Audit trails
- **VendorUser, VendorUserRole** - External portal users
- **UserCertificatesMapping** - Professional certifications
- **UserThirdPartyCredential** - Integration auth tokens

#### 2. Asset Management (25 entities)
- **Asset, AssetCategory, AssetLocation** - Core asset tracking
- **AssetPhotos, AssetDocuments, AssetExpense** - Asset documentation
- **AssetEventHistory, AssetEventAndStatus** - Lifecycle tracking
- **CheckOutAsset, CheckInAsset** - Asset movement
- **ReserveAsset, LeaseStartAsset, LeaseReturnAsset** - Rental operations
- **BrokenAsset, RepairAsset, LostAsset, FoundAsset** - Maintenance states
- **DisposeAsset, SellAsset** - Asset disposal
- **AssetExpenseType** - Expense categorization

#### 3. Customer Management (18 entities)
- **Customer, CustomerForeman** - Customer relationships
- **CustomerPriceSheet, CustomerPriceSheetDetail** - Custom pricing
- **CustomerPriceSheetDetailHistory** - Price change audit
- **CustomerHistory, CustomerAttachment** - Customer documentation
- **CustomerForemanBranchMapping** - Branch assignments
- **CustomerPaymentCycle** - Billing cycles
- **BranchLocationCustomerMapping** - Multi-location support

#### 4. Financial Operations (45 entities)

##### Invoice Management
- **Invoice, InvoiceDetail** - Standard invoicing
- **JobTicketInvoice, JobTicketInvoiceDetail** - Job-based billing
- **ProjectInvoice, ProjectInvoiceDetail** - Project billing
- **ChangeOrderInvoice, ChangeOrderInvoiceDetail** - Change order billing
- **InvoiceReceiptNoMapping** - Payment tracking

##### Purchase Order System
- **PurchaseOrder, PurchaseOrderDetail** - Procurement
- **PurchaseOrderInvoice, PurchaseOrderInvoiceDetail** - Vendor invoicing
- **PurchaseOrderDocuments, PurchaseOrderEditHistory** - Documentation
- **PurchaseOrderReceiveItems** - Inventory receipt
- **POBatchNoGenerator, PurchaseOrderBatchInvoices** - Batch processing

##### Payment Processing
- **ReceivePayment, ReceivePaymentDetail** - Customer payments
- **VendorPaymentDetails, POInvoicePaymentInfo** - Vendor payments
- **PaymentCycle, PaymentTerms** - Payment terms

#### 5. Project Management (35 entities)

##### Core Project Entities
- **Project, ProjectEmployeeMapping** - Project assignments
- **ProjectHistory, ProjectSupervisorMapping** - Project tracking
- **ProjectTemplates, ProjectTaskTemplate** - Project templates

##### Job Ticket System
- **JobTicket** - Core work orders (133 properties!)
- **JobTicketEmployeeDetail, JobTicketFleetDetail** - Resource assignments
- **JobTicketEquipmentsDetail, JobTicketHaulDetail** - Equipment usage
- **JobTicketServiceDetail, JobTicketMaterialDetail** - Service/material tracking
- **JobTicketHistory, JobTicketComment** - Job documentation
- **JobTicketDocuments** - File attachments

##### Change Order Management
- **ChangeOrderRequest, ChangeOrderRequestItem** - Change requests
- **ChangeOrderEmployeeDetail, ChangeOrderFleetDetail** - Resource changes
- **ChangeOrderEquipmentDetail, ChangeOrderHaulDetail** - Equipment changes
- **ChangeOrderServiceDetail, ChangeOrderMaterialDetail** - Service/material changes

#### 6. Inventory & Item Management (25 entities)
- **ItemCode, ItemClass, ItemCategory** - Item taxonomy
- **ItemPriceCostInfo** - Pricing information
- **Item, ItemCodeMapping** - Item relationships
- **Bundle, BundleItemMapping** - Item bundling
- **UnitOfMeasureTypeMaster, BaseUnitOfMeasureMaster** - Measurement units
- **ItemTaxRatesDetail** - Tax configuration
- **ItemCodeHistory** - Price change audit

#### 7. Human Resources (30 entities)
- **Employee, EmployeeTitle** - Employee records
- **EmployeePayrollSetting, EmployeePayRaiseHistory** - Payroll
- **EmployeePTOVacation, EmployeeCommisionAndBonus** - Benefits
- **EmployeePerformanceReview, PerformanceReviewCriteria** - Reviews
- **EmployeeOnboarding, OnboardingTemplate** - New hire process
- **TimeOffRequest, TimeOffRequestDetail** - Leave management
- **EmployeeClockInClockOut** - Time tracking
- **PaySchedule, PayScheduleDetail** - Payroll scheduling

#### 8. Fleet Management (12 entities)
- **Fleet, Hauler** - Vehicle tracking
- **UserFleetAssetMapping, EmployeeFleetAssetMapping** - Fleet assignments
- **MileageSetting, MileageRequest** - Mileage tracking
- **PerDiemSetting, PerDiemRequest** - Travel allowances

#### 9. Vendor Management (15 entities)
- **VendorMaster, VendorHistory** - Vendor relationships
- **VendorContacts, VendorDocumentsMaster** - Vendor documentation
- **VendorFinancialSetting, VendorPaymentSettingsBy** - Payment settings
- **VendorTypeMapping** - Vendor categorization

#### 10. Integration Systems (25 entities)

##### QuickBooks Integration
- **CustomerQB, ItemCodeQB, AccountTypeMasterQB** - QB sync entities
- **JobTicketInvoiceQB, JobTicketInvoiceDetailQB** - Invoice sync
- **PaymentQB, PaymentDetailQB** - Payment sync
- **ExpensesQB, ExpenseBillQB** - Expense sync
- **QuickBookEmployee, QuickBookWebHookEvents** - QB webhook system

##### Bill.com Integration
- **VendorBillCom, BillBillCom, BillLineItemBillCom** - Bill.com sync
- **BillDotComUser, GLCodeBillCom** - Bill.com users/GL codes

#### 11. Configuration & Master Data (40 entities)
- **ApplicationConfiguration, Setting, Integration** - App settings
- **CountryMaster, StateMaster, CountyMaster, CityMaster** - Location data
- **TaxMaster, CustomTaxRatesMaster, SalesTax** - Tax configuration
- **CurrencyMaster, DocumentTypeMaster** - Reference data
- **WorkFlowApprovalType, WorkFlowApprovalCriteria** - Approval workflows

### Audit Trail Architecture

#### Dedicated Audit Tables (15 entities)
```csharp
// Pattern: {EntityName}_Audit with Flag column indicating operation
public class JobTicketEmployeeDetail_Audit
{
    public Guid AuditId { get; set; }  // Primary audit identifier
    public string Flag { get; set; }   // INSERT/UPDATE/DELETE
    // ... all original entity properties
}
```

**Audit Entities Identified:**
- `PurchaseOrder_Audit, PurchaseOrderDetail_Audit`
- `JobTicket_Audit, JobTicketEmployeeDetail_Audit`
- `JobTicketEquipmentsDetail_Audit, JobTicketFleetDetail_Audit`
- `Project_Audit, ProjectEmployeeMapping_Audit`
- `LeaseLocation_Audit, ItemPriceCostInfo_Audit`
- `ItemTaxRatesDetail_Audit`

**Configuration Required:**
```csharp
// In OnModelCreating - Audit tables have no primary key
modelBuilder.Entity<PurchaseOrderDetail_Audit>().HasNoKey();
modelBuilder.Entity<JobTicketEmployeeDetail_Audit>().HasNoKey();
// ... 13 total audit table configurations
```

### Data Types & Precision Analysis

#### Financial Precision Requirements
```csharp
[Column(TypeName = "decimal(18,2)")]  // Standard currency - 137 occurrences
[Column(TypeName = "decimal(18,3)")]  // Tax rates/percentages - 23 occurrences
```

**Critical Financial Fields:**
- JobTicket: 17 decimal(18,2) fields for totals/amounts
- Customer: QbBalance, QbBalanceWithJobs
- All invoice/payment entities: Amount, Total, Tax fields
- Asset expense tracking: Cost, depreciation calculations

#### GUID vs Long Key Strategy
- **GUID Primary Keys:** JobTicket, Project, ChangeOrder entities (complex workflows)
- **Long Primary Keys:** Customer, Employee, Vendor entities (integration friendly)
- **Mixed Dependencies:** JobTicket.CustomerId (long) references Customer.CustomerId

### Complex Entity Relationships

#### JobTicket - Central Business Entity
```csharp
public class JobTicket  // 133 properties - most complex entity
{
    public Guid JobTicketId { get; set; }
    public long CustomerId { get; set; }              // FK to Customer
    public Guid CustomerForemanId { get; set; }       // FK to CustomerForeman
    public Nullable<Guid> SupervisorId { get; set; }  // FK to Employee
    public Guid LeaseLocationId { get; set; }         // FK to LeaseLocation
    public long BranchLocationId { get; set; }        // FK to BranchLocation

    // Related Details (1:many relationships)
    // JobTicketEmployeeDetail, JobTicketFleetDetail
    // JobTicketEquipmentsDetail, JobTicketHaulDetail
    // JobTicketServiceDetail, JobTicketMaterialDetail

    // Financial calculations - 17 decimal fields
    // Tax calculations - 7 decimal fields
    // Amount calculations - 8 decimal fields
}
```

#### Many-to-Many Mapping Tables (Current EF Core 3.1 Pattern)
- `UserRoleMapping` - Users to Roles
- `BranchLocationCustomerMapping` - Branch to Customer assignments
- `JobClassTypeBranchMapping` - Job types to branch locations
- `ProjectEmployeeMapping` - Project to Employee assignments
- `ItemClassJobClassTypeMapping` - Item classes to job types

### Database Constraints & Keys Analysis

#### Primary Key Patterns
```csharp
// GUID Keys (workflow entities)
[Key] public Guid JobTicketId { get; set; }
[Key] public Guid ProjectId { get; set; }
[Key] public Guid ChangeOrderRequestId { get; set; }

// Long Keys (master data)
[Key] public long CustomerId { get; set; }
[Key] public long Id { get; set; }  // Generic pattern in detail tables
```

#### Foreign Key Relationships
- **Customer Hub:** 15+ entities reference CustomerId
- **JobTicket Hub:** 8 detail entities reference JobTicketId
- **Project Hub:** 12 entities reference ProjectId
- **Employee Hub:** 10+ entities reference employee relationships

### Integration Points & External Dependencies

#### QuickBooks Sync Architecture
- Separate QB entities maintain QuickBooks IDs
- Webhook system for real-time sync
- Dedicated QB sync entities with QB-specific fields

#### Bill.com Integration
- Mirror entities for Bill.com data synchronization
- Vendor payment processing through Bill.com APIs
- GL code mapping for accounting integration

### Performance Considerations

#### Large Table Indicators
- **JobTicket:** High transaction volume (work orders)
- **Invoice/InvoiceDetail:** Financial transactions
- **AssetEventHistory:** Asset lifecycle tracking
- **UserLoginHistory:** Authentication logs
- **PurchaseOrder/Detail:** Procurement transactions

#### Index Requirements Analysis
- Customer lookups by name, QuickBooks ID
- JobTicket queries by date, customer, status
- Asset tracking by location, category, status
- Financial reporting by date ranges, customers
- Employee time tracking queries

## EF Core 3.1 Specific Configurations

### Current DbContext Patterns
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Explicit table mapping
    modelBuilder.Entity<User>().ToTable<User>("User");

    // Audit table configuration - No primary keys
    modelBuilder.Entity<PurchaseOrderDetail_Audit>().HasNoKey();
    // ... 12 more audit table configurations
}
```

### Connection String Configuration
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    IConfigurationRoot configuration = new ConfigurationBuilder()
        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
        .AddJsonFile("appsettings.json").Build();

    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
    }
}
```

## Migration Risk Assessment

### HIGH RISK - Data Integrity
- **Financial calculations:** 160+ decimal fields requiring precision preservation
- **Audit trail continuity:** 15 audit tables with complex trigger dependencies
- **Integration sync:** QuickBooks/Bill.com data consistency during migration

### MEDIUM RISK - Performance Impact
- **Query translation changes:** EF Core 6 client evaluation removal
- **Change tracking:** Large entity graphs (JobTicket with 133 properties)
- **Bulk operations:** Invoice/payment batch processing

### LOW RISK - Schema Compatibility
- **Table structures:** Standard SQL Server schemas
- **Data types:** Compatible SQL Server types
- **Relationships:** Foreign keys will transfer cleanly

## Next Steps Required

1. **Stored Procedure Inventory:** Identify raw SQL usage in repositories
2. **Index Analysis:** Current index performance and optimization opportunities
3. **Query Pattern Review:** Complex LINQ expressions that may break in EF Core 6
4. **Integration Testing:** QuickBooks/Bill.com sync during migration
5. **Performance Baseline:** Current query execution times and resource usage

---

**Database Analysis Status:** ✅ COMPLETE
**Critical Findings:** 343 entities, complex audit architecture, extensive financial calculations
**Next Phase:** EF Core 6 breaking changes analysis and migration strategy