# SoloManager Stored Procedures Review
**Generated:** 2025-09-25 18:00:00
**Instance:** 4 - Database Analyst
**Migration Target:** Entity Framework Core 3.1 → 6.0

## Executive Summary
SoloManager extensively uses stored procedures through the Snickler.EFCore library across **31 repository files** with **55+ unique stored procedures**. Migration to EF Core 6 requires careful compatibility testing and potential migration to native EF Core patterns.

## Stored Procedure Usage Analysis

### Technology Stack
```csharp
// Current implementation using Snickler.EFCore 2.0.0
using Snickler.EFCore;

// Pattern used across 31 repository files
db.LoadStoredProc("dbo.SP_ProcedureName")
    .WithSqlParam("@Parameter", value)
    .ExecuteStoredProc((handler) => { ... });
```

### High-Frequency Stored Procedures

#### 1. SP_JobTicketFillPOItemNo (8 occurrences) 🔥 CRITICAL
- **Purpose:** Auto-fill purchase order item numbers for job tickets
- **Used By:** JobTicketRepo.cs (multiple methods)
- **Business Impact:** Core job ticket workflow functionality
- **Migration Priority:** HIGH - Business critical operation

#### 2. SP_AutoNumber (7 occurrences) 🔥 CRITICAL
- **Purpose:** Generate sequential numbers for invoices, POs, change orders
- **Used By:** Multiple invoice and PO repositories
- **Business Impact:** Financial document numbering - CRITICAL
- **Migration Priority:** CRITICAL - Financial integrity dependency

#### 3. SP_FillPurchaseOrderNo (2 occurrences)
- **Purpose:** Generate purchase order numbers
- **Used By:** PurchaseOrderRepo.cs
- **Business Impact:** Purchase order workflow
- **Migration Priority:** HIGH

### Data Reporting Stored Procedures

#### 1. SP_DataTable_GrossProfitByProject
```csharp
// Complex financial reporting
db.LoadStoredProc("dbo.SP_DataTable_GrossProfitByProject")
    .WithSqlParam("@ApprovedStatus", (int)ApprovedStatusEnum.Approved)
    .ExecuteStoredProc((handler) => { ... });
```
- **Business Function:** Project profitability analysis
- **Migration Action:** Convert to LINQ or keep SP

#### 2. SP_DataTable_CostByProject
- **Business Function:** Project cost analysis
- **Complexity:** Multi-table joins and calculations
- **Migration Action:** Evaluate LINQ performance vs SP retention

### Import/Export Stored Procedures

#### Critical Import Procedures
1. **SP_ImportCustomer** - Customer data import
2. **SP_ImportItemcode** - Item code bulk import
3. **SP_ImportCustomerPriceSheet_New** - Price sheet import
4. **SP_ImportAFENumber** - AFE number import
5. **SP_ImportLeaseLocation** - Lease location import
6. **SP_ImportVendor** - Vendor data import

```csharp
// Typical import pattern with bulk operations
db.LoadStoredProc("dbo.SP_ImportCustomer", true, commandTimeout)
    .WithSqlParam("@CreatedBy", adminUserId)
    .WithSqlParam("@CustomerTableType", dt)  // DataTable parameter
    .ExecuteStoredProc((handler) => { ... });
```

**Migration Challenge:** DataTable parameters need conversion to EF Core 6 bulk operations.

## Complete Stored Procedure Inventory

### Category 1: Auto-Numbering (CRITICAL)
| SP Name | Frequency | Used By | EF Core 6 Action |
|---------|-----------|---------|------------------|
| SP_AutoNumber | 7 | Multiple | **Keep - Financial Critical** |
| SP_JobTicketFillPOItemNo | 8 | JobTicketRepo | **Keep - Business Critical** |
| SP_FillPurchaseOrderNo | 2 | PurchaseOrderRepo | **Keep - Sequential Numbers** |

### Category 2: Data Import/Export (HIGH)
| SP Name | Used By | Migration Action |
|---------|---------|------------------|
| SP_ImportCustomer | CustomerRepo | **Convert to EF Core Bulk** |
| SP_ImportItemcode | ItemCodeRepo | **Convert to EF Core Bulk** |
| SP_ImportCustomerPriceSheet_New | CustomerPriceSheetRepo | **Convert to EF Core Bulk** |
| SP_ImportAFENumber | AFENumberRepo | **Convert to EF Core Bulk** |
| SP_ImportLeaseLocation | LeaseLocationRepo | **Convert to EF Core Bulk** |
| SP_ImportVendor | VendorRepo | **Convert to EF Core Bulk** |
| SP_ImportItemCategory | ItemCategoryRepo | **Convert to EF Core Bulk** |
| SP_ImportGLcode | EquipmentGLCodeRepo | **Convert to EF Core Bulk** |
| SP_ImportCustomerRepresentative | CustomerForemanRepo | **Convert to EF Core Bulk** |

### Category 3: Complex Reporting (MEDIUM)
| SP Name | Purpose | Migration Action |
|---------|---------|------------------|
| SP_DataTable_GrossProfitByProject | Project profitability | **Evaluate LINQ vs SP** |
| SP_DataTable_CostByProject | Project costs | **Evaluate LINQ vs SP** |
| SP_DataTable_ManageAssetList | Asset management grid | **Convert to LINQ** |
| SP_DataTable_WorkFlowApprovalList | Approval workflows | **Convert to LINQ** |
| SP_VendorDashboardData | Vendor dashboard | **Keep for Performance** |

### Category 4: List/Grid Data (LOW-MEDIUM)
| SP Name | Purpose | Migration Action |
|---------|---------|------------------|
| SP_Datatable_JobTicket | Job ticket listing | **Convert to LINQ** |
| SP_Datatable_ItemCode | Item code listing | **Convert to LINQ** |
| SP_Datatable_ItemCodeChild | Child item codes | **Convert to LINQ** |
| SP_Datatable_AFENumber | AFE number listing | **Convert to LINQ** |
| SP_Datatable_POList | Purchase order listing | **Convert to LINQ** |
| SP_Datatable_POOpenList | Open PO listing | **Convert to LINQ** |
| SP_Datatable_POClosedList | Closed PO listing | **Convert to LINQ** |
| SP_Datatable_POArchivedList | Archived PO listing | **Convert to LINQ** |

### Category 5: Audit/History (MEDIUM)
| SP Name | Purpose | Migration Action |
|---------|---------|------------------|
| SP_GetJobTicketHistoryDetail | Job ticket audit history | **Keep - Audit Critical** |
| SP_GetItemCodeHistroyDetail | Item code audit history | **Keep - Audit Critical** |
| SP_GetProjectHistoryDetail | Project audit history | **Keep - Audit Critical** |
| SP_PurchaseOrderHistoryDetail | PO audit history | **Keep - Audit Critical** |

## Snickler.EFCore Migration Analysis

### Current Usage Pattern
```csharp
// Standard Snickler.EFCore pattern in SoloManager
using Snickler.EFCore;

public async Task<List<Model>> GetDataAsync()
{
    List<Model> results = new List<Model>();
    await db.LoadStoredProc("dbo.SP_ProcedureName")
        .WithSqlParam("@Param1", value1)
        .WithSqlParam("@Param2", value2)
        .ExecuteStoredProc((handler) =>
        {
            results = handler.ReadToList<Model>();
        });
    return results;
}
```

### EF Core 6 Native Alternative
```csharp
// Native EF Core 6 approach
public async Task<List<Model>> GetDataAsync()
{
    var results = await context.Models
        .FromSqlRaw("EXEC dbo.SP_ProcedureName @Param1, @Param2",
                    new SqlParameter("@Param1", value1),
                    new SqlParameter("@Param2", value2))
        .ToListAsync();
    return results;
}
```

### Compatibility Assessment

#### Snickler.EFCore 2.0.0 with EF Core 6
- **Package Status:** Needs compatibility verification
- **Risk Level:** MEDIUM - Third-party dependency
- **Testing Required:** Full integration testing with EF Core 6
- **Fallback Plan:** Migrate to native EF Core stored procedure calls

## Migration Strategy by Category

### KEEP AS-IS (High Risk to Change)
1. **Auto-numbering SPs** - Business critical, complex logic
2. **Audit/History SPs** - Compliance and audit trail critical
3. **Complex Financial Calculations** - Risk of calculation errors

### MIGRATE TO EF CORE 6 LINQ
1. **Simple listing queries** - Better performance with compiled queries
2. **Basic CRUD operations** - Leverage EF Core change tracking
3. **Standard filtering/sorting** - More maintainable LINQ expressions

### CONVERT TO BULK OPERATIONS
1. **Import procedures** - Use EF Core 6 bulk extensions
2. **Batch updates** - Leverage EF Core 6 batch operations

## Recommended Migration Phases

### Phase 1: Compatibility Testing (Week 1)
1. **Test Snickler.EFCore 2.0.0** with EF Core 6
2. **Verify all critical SPs** function correctly
3. **Identify breaking changes** in SP execution

### Phase 2: Low-Risk Migrations (Week 2-3)
1. **Convert simple listing SPs** to LINQ
2. **Replace basic data retrieval** SPs
3. **Update parameter handling** where needed

### Phase 3: Bulk Operation Conversion (Week 4)
1. **Migrate import SPs** to EF Core bulk operations
2. **Convert batch update operations**
3. **Optimize performance** of converted operations

### Phase 4: Critical SP Optimization (Week 5)
1. **Performance test** retained SPs
2. **Optimize critical paths** if needed
3. **Document final SP inventory**

## Performance Considerations

### Stored Procedure Advantages
- **Pre-compiled execution plans**
- **Reduced network roundtrips**
- **Complex business logic encapsulation**
- **SQL Server query optimization**

### EF Core 6 LINQ Advantages
- **Compiled query support**
- **Type safety and IntelliSense**
- **Easier testing and mocking**
- **Better integration with EF change tracking**

## Testing Requirements

### Critical Test Scenarios
1. **Auto-numbering accuracy** - Ensure sequential number generation
2. **Financial calculation precision** - Verify decimal accuracy
3. **Bulk import performance** - Compare SP vs EF Core bulk operations
4. **Audit trail integrity** - Ensure history SPs maintain data integrity
5. **Complex reporting accuracy** - Validate financial reports

### Performance Benchmarks
- **Execution time comparisons** - SP vs LINQ equivalent
- **Memory usage analysis** - Large result set handling
- **Concurrent operation testing** - Multi-user scenarios

## Risk Assessment

### HIGH RISK
- **Auto-numbering SPs** - Financial document integrity
- **Audit/History SPs** - Compliance requirements
- **Complex calculations** - Financial accuracy

### MEDIUM RISK
- **Reporting SPs** - Business intelligence accuracy
- **Bulk import operations** - Data integrity during import
- **Third-party dependency** - Snickler.EFCore compatibility

### LOW RISK
- **Simple listing queries** - Easily convertible to LINQ
- **Basic CRUD operations** - Standard EF Core patterns
- **Parameter adjustments** - Minor code changes

---

**Stored Procedure Analysis Status:** ✅ COMPLETE
**Total Procedures Identified:** 55+ unique stored procedures
**Migration Approach:** Hybrid - Keep critical SPs, convert suitable operations to LINQ
**Testing Priority:** Financial and audit procedures require extensive validation