using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Rogue.Common.DBModels;
using System;

namespace Rogue.API.Data
{
    public class RogueDbContext : DbContext
    {
        // private string _ConnectionString { get; set; }

        #region Constructor

        public RogueDbContext()
        {
        }

        //public RogueDbContext(string connectionString)
        //{
        //    _ConnectionString = connectionString;
        //}

        public RogueDbContext(DbContextOptions<RogueDbContext> options) : base(options)
        {

        }

        #endregion

        #region DBSET Properties

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<MenuItem> MenuItem { get; set; }
        public DbSet<MenuItemAction> MenuItemAction { get; set; }
        public DbSet<RolePermission> RolePermission { get; set; }
        public DbSet<CountryMaster> CountryMaster { get; set; }
        public DbSet<StateMaster> StateMaster { get; set; }
        public DbSet<UserRoleMapping> UserRoleMapping { get; set; }
        public DbSet<UserCertificatesMapping> UserCertificatesMapping { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<EmployeeTitle> EmployeeTitle { get; set; }
        public DbSet<EquipmentGLCode> EquipmentGLCode { get; set; }
        public DbSet<EquipmentPaymentMethod> EquipmentPaymentMethod { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<CustomerForeman> CustomerForeman { get; set; }
        public DbSet<LeaseLocation> LeaseLocation { get; set; }
        public DbSet<BranchLocation> BranchLocation { get; set; }
        public DbSet<JobClassType> JobClassType { get; set; }
        public DbSet<FieldTicketBillingType> FieldTicketBillingType { get; set; }
        public DbSet<Billable> Billable { get; set; }
        public DbSet<AFENumber> AFENumber { get; set; }
        public DbSet<ItemCode> ItemCode { get; set; }
        public DbSet<ItemPriceCostInfo> ItemPriceCostInfo { get; set; }
        public DbSet<ItemCategory> ItemCategory { get; set; }
        public DbSet<VendorMaster> VendorMaster { get; set; }
        public DbSet<PORecurringType> PORecurringType { get; set; }
        public DbSet<ItemClass> ItemClass { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrder { get; set; }
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetail { get; set; }
        public DbSet<PurchaseOrderDocuments> PurchaseOrderDocuments { get; set; }
        public DbSet<PurchaseOrderEditHistory> PurchaseOrderEditHistory { get; set; }
        public DbSet<JobTicket> JobTicket { get; set; }
        public DbSet<JobTicketDocuments> JobTicketDocuments { get; set; }
        public DbSet<JobTicketContractEmployee> JobTicketContractEmployee { get; set; }
        public DbSet<JobTicketEmployeeDetail> JobTicketEmployeeDetail { get; set; }
        public DbSet<JobTicketEquipmentsDetail> JobTicketEquipmentsDetail { get; set; }
        public DbSet<JobTicketFleetDetail> JobTicketFleetDetail { get; set; }
        public DbSet<JobTicketHaulDetail> JobTicketHaulDetail { get; set; }
        public DbSet<JobTicketMaterialDetail> JobTicketMaterialDetail { get; set; }
        public DbSet<JobTicketServiceDetail> JobTicketServiceDetail { get; set; }
        public DbSet<JobTicketHistory> JobTicketHistory { get; set; }
        public DbSet<LeaseLocationsAFEHistory> LeaseLocationsAFEHistory { get; set; }
        public DbSet<Invoice> Invoice { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetail { get; set; }
        public DbSet<ReceivePayment> ReceivePayment { get; set; }
        public DbSet<ReceivePaymentDetail> ReceivePaymentDetail { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<ExpenseType> ExpenseType { get; set; }
        public DbSet<Expense> Expense { get; set; }
        public DbSet<ExpenseReceipts> ExpenseReceipts { get; set; }
        public DbSet<CustomerPriceSheet> CustomerPriceSheet { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Fleet> Fleet { get; set; }
        public DbSet<AssignmentType> AssignmentType { get; set; }
        public DbSet<AssignAsset> AssignAsset { get; set; }
        public DbSet<JobTicketsPOMapping> JobTicketsPOMapping { get; set; }
        public DbSet<UserHistory> UserHistory { get; set; }
        public DbSet<UserLoginHistory> UserLoginHistory { get; set; }
        public DbSet<ItemCodeHistory> ItemCodeHistory { get; set; }
        public DbSet<PaymentCycle> PaymentCycle { get; set; }
        public DbSet<VendorPaymentSettingsBy> VendorPaymentSettingsBy { get; set; }
        public DbSet<VendorPaymentSettingsMethod> VendorPaymentSettingsMethod { get; set; }
        public DbSet<VendorHistory> VendorHistory { get; set; }
        public DbSet<VendorTypeMapping> VendorTypeMapping { get; set; }
        public DbSet<VendorContacts> VendorContacts { get; set; }
        public DbSet<VendorDocumentsMaster> VendorDocumentsMaster { get; set; }
        public DbSet<VendorDocumentsMapping> VendorDocumentsMapping { get; set; }
        public DbSet<CustomerHistory> CustomerHistory { get; set; }
        public DbSet<BidClassMaster> BidClassMaster { get; set; }
        public DbSet<Project> Project { get; set; }
        public DbSet<ProjectEmployeeMapping> ProjectEmployeeMapping { get; set; }
        public DbSet<ProjectSupervisorMapping> ProjectSupervisorMapping { get; set; }
        public DbSet<ProjectHistory> ProjectHistory { get; set; }
        public DbSet<PriceSheetMaster> PriceSheetMaster { get; set; }
        public DbSet<VendorUser> VendorUser { get; set; }
        public DbSet<VendorUserRole> VendorUserRole { get; set; }
        public DbSet<VendorUserRoleDetail> VendorUserRoleDetail { get; set; }
        public DbSet<VendorUserRoleMapping> VendorUserRoleMapping { get; set; }
        public DbSet<JobTicketCategory> JobTicketCategory { get; set; }
        public DbSet<EmailSettings> EmailSettings { get; set; }
        public DbSet<ProjectEmployeeDetail> ProjectEmployeeDetail { get; set; }
        //public DbSet<ProjectContractEmployeeDetail> ProjectContractEmployeeDetail { get; set; }
        public DbSet<ProjectFleetDetail> ProjectFleetDetail { get; set; }
        public DbSet<ProjectEquipmentDetail> ProjectEquipmentDetail { get; set; }
        public DbSet<ProjectHaulDetail> ProjectHaulDetail { get; set; }
        public DbSet<ProjectServiceDetail> ProjectServiceDetail { get; set; }
        public DbSet<ProjectMaterialDetail> ProjectMaterialDetail { get; set; }
        public DbSet<ProjectBidItemDetail> ProjectBidItemDetail { get; set; }
        public DbSet<BidItemMaster> BidItemMaster { get; set; }
        public DbSet<ProjectTemplates> ProjectTemplates { get; set; }
        public DbSet<ProjectTaskTemplate> ProjectTaskTemplate { get; set; }
        public DbSet<CurrencyMaster> CurrencyMaster { get; set; }
        public DbSet<DocumentTypeMaster> DocumentTypeMaster { get; set; }
        public DbSet<UserThirdPartyCredential> UserThirdPartyCredential { get; set; }
        public DbSet<AssetCategory> AssetCategory { get; set; }
        public DbSet<AssetLocation> AssetLocation { get; set; }
        public DbSet<AccountTypeMaster> AccountTypeMaster { get; set; }
        public DbSet<AccountDetailTypeMaster> AccountDetailTypeMaster { get; set; }
        public DbSet<DocumentLocationMaster> DocumentLocationMaster { get; set; }
        public DbSet<LeaseLocationHistory> LeaseLocationHistory { get; set; }
        public DbSet<PurchaseOrderInvoice> PurchaseOrderInvoice { get; set; }
        public DbSet<POBatchNoGenerator> POBatchNoGenerator { get; set; }
        public DbSet<PurchaseOrderBatchInvoices> PurchaseOrderBatchInvoices { get; set; }
        public DbSet<BatchInvoiceMapping> BatchInvoiceMapping { get; set; }
        public DbSet<AssetPhotos> AssetPhotos { get; set; }
        public DbSet<AssetEventAndStatus> AssetEventAndStatus { get; set; }
        public DbSet<AssetDocuments> AssetDocuments { get; set; }
        public DbSet<AssetExpense> AssetExpense { get; set; }
        public DbSet<LostAsset> LostAsset { get; set; }
        public DbSet<FoundAsset> FoundAsset { get; set; }
        public DbSet<RepairAsset> RepairAsset { get; set; }
        public DbSet<BrokenAsset> BrokenAsset { get; set; }
        public DbSet<DisposeAsset> DisposeAsset { get; set; }
        public DbSet<SellAsset> SellAsset { get; set; }
        public DbSet<LeaseStartAsset> LeaseStartAsset { get; set; }
        public DbSet<LeaseReturnAsset> LeaseReturnAsset { get; set; }
        public DbSet<LeaseTransferAsset> LeaseTransferAsset { get; set; }
        public DbSet<ReserveAsset> ReserveAsset { get; set; }
        public DbSet<AssetEventHistory> AssetEventHistory { get; set; }
        public DbSet<PerformanceReviewCriteria> PerformanceReviewCriteria { get; set; }
        public DbSet<UserPerformanceReview> UserPerformanceReview { get; set; }
        public DbSet<UserPerformanceReviewDetail> UserPerformanceReviewDetail { get; set; }
        public DbSet<UnitOfMeasureTypeMaster> UnitOfMeasureTypeMaster { get; set; }
        public DbSet<BaseUnitOfMeasureMaster> BaseUnitOfMeasureMaster { get; set; }
        public DbSet<TaxMaster> TaxMaster { get; set; }
        //public DbSet<UnitOfMeasureMaster> UnitOfMeasureMaster { get; set; } old reomve db
        public DbSet<UOMforCustomerAndVendor> UOMforCustomerAndVendor { get; set; }
        public DbSet<ItemTaxRatesDetail> ItemTaxRatesDetail { get; set; }
        public DbSet<CustomerPriceSheetDetail> CustomerPriceSheetDetail { get; set; }
        public DbSet<PurchaseOrderTaxDetail> PurchaseOrderTaxDetail { get; set; }
        public DbSet<CheckOutAsset> CheckOutAsset { get; set; }
        public DbSet<CheckInAsset> CheckInAsset { get; set; }
        public DbSet<UserFleetAssetMapping> UserFleetAssetMapping { get; set; }
        public DbSet<PurchaseOrderInvoiceComments> PurchaseOrderInvoiceComments { get; set; }
        public DbSet<PurchaseOrderInvoiceComment> PurchaseOrderInvoiceComment { get; set; }
        public DbSet<PurchaseOrderInvoiceHistory> PurchaseOrderInvoiceHistory { get; set; }
        public DbSet<SeriesNoMaster> SeriesNoMaster { get; set; }
        public DbSet<JobTicketTaxMaster> JobTicketTaxMaster { get; set; }
        public DbSet<CountyMaster> CountyMaster { get; set; }
        public DbSet<CityMaster> CityMaster { get; set; }
        public DbSet<StateAgencyMaster> StateAgencyMaster { get; set; }
        public DbSet<CustomTaxRatesMaster> CustomTaxRatesMaster { get; set; }
        public DbSet<EmailNoticeRecipients> EmailNoticeRecipients { get; set; }
        public DbSet<UserPayRaiseHistory> UserPayRaiseHistory { get; set; }
        public DbSet<UserPayrollSetting> UserPayrollSetting { get; set; }
        public DbSet<UserPTOVacation> UserPTOVacation { get; set; }
        public DbSet<UserCommissionAndBonus> UserCommissionAndBonus { get; set; }
        public DbSet<HolidayMaster> HolidayMaster { get; set; }
        public DbSet<StateAgencyTaxRecordPayment> StateAgencyTaxRecordPayment { get; set; }
        public DbSet<OnboardingTemplate> OnboardingTemplate { get; set; }
        public DbSet<OnboardingTemplateSection> OnboardingTemplateSection { get; set; }
        public DbSet<OnboardingTemplateTask> OnboardingTemplateTask { get; set; }
        public DbSet<EmployeeOnboarding> EmployeeOnboarding { get; set; }
        public DbSet<EmployeeAssignOnboardingTask> EmployeeAssignOnboardingTask { get; set; }
        public DbSet<PerDiemSetting> PerDiemSetting { get; set; }
        public DbSet<PerDiemRequest> PerDiemRequest { get; set; }
        public DbSet<JobTicketPerDiemRequestDetail> JobTicketPerDiemRequestDetail { get; set; }
        public DbSet<Hauler> Hauler { get; set; }
        public DbSet<ProjectAssetDetail> ProjectAssetDetail { get; set; }
        public DbSet<PurchaseOrderReleaseTransferLogHistory> PurchaseOrderReleaseTransferLogHistory { get; set; }
        public DbSet<PurchaseOrderAssignToMapping> PurchaseOrderAssignToMapping { get; set; }
        public DbSet<PaymentLocationMaster> PaymentLocationMaster { get; set; }
        public DbSet<POMinNetProfitMarginMaster> POMinNetProfitMarginMaster { get; set; }
        public DbSet<_AuditItemCode> _AuditItemCode { get; set; }
        public DbSet<LeaseLocation_Audit> LeaseLocation_Audit { get; set; }
        public DbSet<ItemPriceCostInfo_Audit> ItemPriceCostInfo_Audit { get; set; }
        public DbSet<BranchLocationCustomerMapping> BranchLocationCustomerMapping { get; set; }
        public DbSet<ItemTaxRatesDetail_Audit> ItemTaxRatesDetail_Audit { get; set; }
        public DbSet<JobClassTypeBranchMapping> JobClassTypeBranchMapping { get; set; }
        public DbSet<BillingTypeBranchMapping> BillingTypeBranchMapping { get; set; }
        public DbSet<PurchaseOrder_Audit> PurchaseOrder_Audit { get; set; }
        public DbSet<PurchaseOrderDocuments_Audit> PurchaseOrderDocuments_Audit { get; set; }
        public DbSet<PurchaseOrderDetail_Audit> PurchaseOrderDetail_Audit { get; set; }
        public DbSet<PurchaseOrderAssignToMapping_Audit> PurchaseOrderAssignToMapping_Audit { get; set; }
        public DbSet<AssetExpenseType> AssetExpenseType { get; set; }
        public DbSet<JobTicket_Audit> JobTicket_Audit { get; set; }
        public DbSet<Project_Audit> Project_Audit { get; set; }
        public DbSet<JobTicketEquipmentsDetail_Audit> JobTicketEquipmentsDetail_Audit { get; set; }
        public DbSet<PaySchedule> PaySchedule { get; set; }
        public DbSet<EmployeeClockInClockOut> EmployeeClockInClockOut { get; set; }
        public DbSet<JobTicketHaulDetail_Audit> JobTicketHaulDetail_Audit { get; set; }
        public DbSet<JobTicketServiceDetail_Audit> JobTicketServiceDetail_Audit { get; set; }
        public DbSet<JobTicketMaterialDetail_Audit> JobTicketMaterialDetail_Audit { get; set; }
        public DbSet<JobTicketFleetDetail_Audit> JobTicketFleetDetail_Audit { get; set; }
        public DbSet<JobTicketEmployeeDetail_Audit> JobTicketEmployeeDetail_Audit { get; set; }
        public DbSet<ProjectSupervisorMapping_Audit> ProjectSupervisorMapping_Audit { get; set; }

        public DbSet<JobTicketEmployeeHoursMapping> JobTicketEmployeeHoursMapping { get; set; }
        public DbSet<PayScheduleDetail> PayScheduleDetail { get; set; }
        public DbSet<ProjectEmployeeMapping_Audit> ProjectEmployeeMapping_Audit { get; set; }
        public DbSet<PurchaseOrderInvoices> PurchaseOrderInvoices { get; set; }
        public DbSet<PurchaseOrderInvoiceDetail> PurchaseOrderInvoiceDetail { get; set; }
        public DbSet<TimeOffRequest> TimeOffRequest { get; set; }
        public DbSet<TimeOffRequestDetail> TimeOffRequestDetail { get; set; }
        public DbSet<SalesTax> SalesTax { get; set; }
        public DbSet<PurchaseItemDetailReceivedQty> PurchaseItemDetailReceivedQty { get; set; }
        public DbSet<PurchaseInvoiceItemDetailQty> PurchaseInvoiceItemDetailQty { get; set; }
        public DbSet<GridViewColumnDynamic> GridViewColumnDynamic { get; set; }
        public DbSet<PurchaseOrderComments> PurchaseOrderComments { get; set; }
        public DbSet<JobTicketComment> JobTicketComment { get; set; }
        public DbSet<VendorFinancialSetting> VendorFinancialSetting { get; set; }
        public DbSet<PurchaseOrderReceiveItems> PurchaseOrderReceiveItems { get; set; }
        public DbSet<PurchaseOrderReceiveItemsDetail> PurchaseOrderReceiveItemsDetail { get; set; }
        public DbSet<InvoiceReceiptNoMapping> InvoiceReceiptNoMapping { get; set; }
        public DbSet<POInvoicePaymentInfo> POInvoicePaymentInfo { get; set; }
        public DbSet<VendorPaymentDetails> VendorPaymentDetails { get; set; }
        public DbSet<MileageSetting> MileageSetting { get; set; }
        public DbSet<MileageSettingCustomerMapping> MileageSettingCustomerMapping { get; set; }
        public DbSet<MileageRequest> MileageRequest { get; set; }
        public DbSet<MileageRequestCustomerMapping> MileageRequestCustomerMapping { get; set; }
        public DbSet<MainInvoiceOcr> MainInvoiceOcr { get; set; }
        public DbSet<ChildInvoiceOcr> ChildInvoiceOcr { get; set; }
        public DbSet<JobTicketInvoice> JobTicketInvoice { get; set; }
        public DbSet<JobTicketInvoiceDetail> JobTicketInvoiceDetail { get; set; }
        public DbSet<ChangeOrderRequestItem> ChangeOrderRequestItem { get; set; }
        public DbSet<ChangeOrderEmployeeDetail> ChangeOrderEmployeeDetail { get; set; }
        public DbSet<ChangeOrderFleetDetail> ChangeOrderFleetDetail { get; set; }
        public DbSet<ChangeOrderEquipmentDetail> ChangeOrderEquipmentDetail { get; set; }
        public DbSet<ChangeOrderHaulDetail> ChangeOrderHaulDetail { get; set; }
        public DbSet<ChangeOrderServiceDetail> ChangeOrderServiceDetail { get; set; }
        public DbSet<ChangeOrderMaterialDetail> ChangeOrderMaterialDetail { get; set; }
        public DbSet<ChangeOrderAssetDetail> ChangeOrderAssetDetail { get; set; }
        public DbSet<ChangeOrderRequest> ChangeOrderRequest { get; set; }
        public DbSet<ChangeOrderEmployeeMapping> ChangeOrderEmployeeMapping { get; set; }
        public DbSet<ChangeOrderSupervisorMapping> ChangeOrderSupervisorMapping { get; set; }
        public DbSet<ChangeOrderBidItemDetail> ChangeOrderBidItemDetail { get; set; }
        public DbSet<ChangeOrderTaskTemplate> ChangeOrderTaskTemplate { get; set; }
        public DbSet<ChangeOrderRequestTemplates> ChangeOrderRequestTemplates { get; set; }
        public DbSet<CustomerPaymentCycle> CustomerPaymentCycle { get; set; }
        public DbSet<ProjectInvoice> ProjectInvoice { get; set; }
        public DbSet<ProjectInvoiceDetail> ProjectInvoiceDetail { get; set; }
        public DbSet<ProjectInvoiceJobTicketMapping> ProjectInvoiceJobTicketMapping { get; set; }
        public DbSet<ChangeOrderInvoice> ChangeOrderInvoice { get; set; }
        public DbSet<ChangeOrderInvoiceDetail> ChangeOrderInvoiceDetail { get; set; }
        public DbSet<ChangeOrderInvoiceJobTicketMapping> ChangeOrderInvoiceJobTicketMapping { get; set; }
        public DbSet<MenuItemLink> MenuItemLink { get; set; }
        public DbSet<ProcessBill> ProcessBill { get; set; }
        public DbSet<ApplicationConfiguration> ApplicationConfiguration { get; set; }
        public DbSet<WorkFlowApprovalType> WorkFlowApprovalType { get; set; }
        public DbSet<WorkFlowApprovalCriteria> WorkFlowApprovalCriteria { get; set; }
        public DbSet<WorkFlowApprovalRequest> WorkFlowApprovalRequest { get; set; }
        public DbSet<WorkFlowApprovalRequestDetail> WorkFlowApprovalRequestDetail { get; set; }
        public DbSet<WorkFlowApprovalExemptedUsers> WorkFlowApprovalExemptedUsers { get; set; }
        public DbSet<ApprovalRequest> ApprovalRequest { get; set; }
        public DbSet<Integration> Integration { get; set; }
        public DbSet<Setting> Setting { get; set; }
        public DbSet<JobTicketInvoiceQB> JobTicketInvoiceQB { get; set; }
        public DbSet<JobTicketInvoiceDetailQB> JobTicketInvoiceDetailQB { get; set; }
        public DbSet<ItemCodeQB> ItemCodeQB { get; set; }
        public DbSet<AccountTypeMasterQB> AccountTypeMasterQB { get; set; }
        public DbSet<CustomerQB> CustomerQB { get; set; }
        public DbSet<PaymentQB> PaymentQB { get; set; }
        public DbSet<PaymentDetailQB> PaymentDetailQB { get; set; }
        public DbSet<ExpensesQB> ExpensesQB { get; set; }
        public DbSet<ExpenseBillQB> ExpenseBillQB { get; set; }
        public DbSet<ExpenseBillDetailQB> ExpenseBillDetailQB { get; set; }
        public DbSet<ExpenseBillPaymentQB> ExpenseBillPaymentQB { get; set; }
        public DbSet<ExpenseBillPaymentDetailQB> ExpenseBillPaymentDetailQB { get; set; }
        public DbSet<WorkFlowApprovalRequestDeparments> WorkFlowApprovalRequestDeparments { get; set; }

        public DbSet<VendorBillCom> VendorBillCom { get; set; }
        public DbSet<PaymentTerms> PaymentTerms { get; set; }
        public DbSet<GLCodeBillCom> GLCodeBillCom { get; set; }

        public DbSet<Notification> Notification { get; set; }
        public DbSet<EmployeeTransferHistory> EmployeeTransferHistory { get; set; }

        public DbSet<ExpenseDetail> ExpenseDetail { get; set; }
        public DbSet<JobTicketInvoiceDocuments> JobTicketInvoiceDocuments { get; set; }

        public DbSet<BillBillCom> BillBillCom { get; set; }
        public DbSet<BillLineItemBillCom> BillLineItemBillCom { get; set; }
        public DbSet<PurchaseOrderInvoiceAttachment> PurchaseOrderInvoiceAttachment { get; set; }

        public DbSet<JobTicketInvoiceQBSync> JobTicketInvoiceQBSync { get; set; }
        public DbSet<JobTicketInvoiceDetailQBSync> JobTicketInvoiceDetailQBSync { get; set; }
        public DbSet<ReceivePaymentQBSync> ReceivePaymentQBSync { get; set; }

        public DbSet<BillingTypeGlCodeMapping> BillingTypeGlCodeMapping { get; set; }
        public DbSet<JobClassTypeGLCodeMapping> JobClassTypeGLCodeMapping { get; set; }
        public DbSet<Bundle> Bundle { get; set; }
        public DbSet<BundleItemMapping> BundleItemMapping { get; set; }
        public DbSet<PurchaseOrderInvoiceApprovers> PurchaseOrderInvoiceApprovers { get; set; }
        public DbSet<QuickBookWebHookEvents> QuickBookWebHookEvents { get; set; }
        public DbSet<BillDotComUser> BillDotComUser { get; set; }
        public DbSet<QuickBookEmployee> QuickBookEmployee { get; set; }
        public DbSet<CustomerPriceSheetDetailHistory> CustomerPriceSheetDetailHistory { get; set; }
        public DbSet<JobTicketItemCategoryToMapping> JobTicketItemCategoryToMapping { get; set; }
        public DbSet<ItemClassBranchMapping> ItemClassBranchMapping { get; set; }
        public DbSet<CustomerForemanBranchMapping> CustomerForemanBranchMapping { get; set; }
        public DbSet<LeaseLocationsBranchMapping> LeaseLocationsBranchMapping { get; set; }
        public DbSet<AFEBranchLocationMapping> AFEBranchLocationMapping { get; set; }
        public DbSet<CustomerAttachment> CustomerAttachment { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<EmployeePayrollSetting> EmployeePayrollSetting { get; set; }
        public DbSet<EmployeeCertificatesMapping> EmployeeCertificatesMapping { get; set; }
        public DbSet<EmployeePTOVacation> EmployeePTOVacation { get; set; }
        public DbSet<EmployeePerformanceReview> EmployeePerformanceReview { get; set; }
        public DbSet<EmployeePerformanceReviewDetail> EmployeePerformanceReviewDetail { get; set; }
        public DbSet<EmployeePayRaiseHistory> EmployeePayRaiseHistory { get; set; }
        public DbSet<EmployeeHistory> EmployeeHistory { get; set; }
        public DbSet<EmployeeFleetAssetMapping> EmployeeFleetAssetMapping { get; set; }
        public DbSet<EmployeeCommissionAndBonus> EmployeeCommissionAndBonus { get; set; }
        public DbSet<EmployeeAssignToMapping> EmployeeAssignToMapping { get; set; }
        public DbSet<JobClassTypeBillingTypesMapping> JobClassTypeBillingTypesMapping { get; set; }
        public DbSet<JobClassTypeItemCategoryMapping> JobClassTypeItemCategoryMapping { get; set; }
        public DbSet<Item> Item { get; set; }
        public DbSet<ItemCodeMapping> ItemCodeMapping { get; set; }
        public DbSet<EmployeeTitleItemCodeMap> EmployeeTitleItemCodeMap { get; set; }
        public DbSet<ItemClassJobClassTypeMapping> ItemClassJobClassTypeMappings { get; set; }
        public DbSet<AFEJobTicketItemImageCount> AFEJobTicketItemImageCounts { get; set; }
        public DbSet<PhotoComments> PhotoComments { get; set; }

        // Keyless DTO sets for stored procedure projections (EF Core 6)
        public DbSet<Rogue.Common.Models.AFENumberViewModel> AFENumberViewModel { get; set; }
        public DbSet<Rogue.Common.Models.AFENumberViewModelTemp> AFENumberViewModelTemp { get; set; }
        public DbSet<Rogue.Common.Models.PurchaseOrderListViewModel> PurchaseOrderListViewModel { get; set; }
        public DbSet<Rogue.Common.Models.ItemCodeListViewModel> ItemCodeListViewModel { get; set; }
        public DbSet<Rogue.Common.Models.JobTicketListViewModel> JobTicketListViewModel { get; set; }
        public DbSet<Rogue.Common.Models.WorkFlowApprovalListViewModel> WorkFlowApprovalListViewModel { get; set; }

        #endregion

        #region Override Methods

        // FIX 1 (CRITICAL): Removed OnConfiguring override to respect dependency injection
        // DbContext is now configured exclusively in Startup.cs via services.AddDbContext()
        // This ensures proper environment-aware configuration (Development, Staging, Production)

        // REMOVED CODE (Anti-pattern - bypassed DI):
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     IConfigurationRoot configuration = new ConfigurationBuilder()
        //     .SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json").Build();
        //     if (!optionsBuilder.IsConfigured)
        //     {
        //         optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        //     }
        // }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // FIX (CRITICAL): Ignore generic collection types that EF Core tries to map as entities
            // These types are used in view models/DTOs but should NOT be mapped to database tables
            // Program.cs references this fix at lines 99-100
            modelBuilder.Ignore<List<long>>();
            modelBuilder.Ignore<List<string>>();

            // Map entity to actual table name in SoloManager_Dev
            // Database table is named "User" (singular) under schema "dbo"
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<PurchaseOrderDetail_Audit>().HasNoKey();
            modelBuilder.Entity<PurchaseOrderTaxDetail_Audit>().HasNoKey();
            modelBuilder.Entity<PurchaseOrderAssignToMapping_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicket_Audit>().HasNoKey();
            modelBuilder.Entity<Project_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketEquipmentsDetail_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketHaulDetail_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketServiceDetail_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketMaterialDetail_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketFleetDetail_Audit>().HasNoKey();
            modelBuilder.Entity<JobTicketEmployeeDetail_Audit>().HasNoKey();
            modelBuilder.Entity<ProjectSupervisorMapping_Audit>().HasNoKey();
            modelBuilder.Entity<ProjectEmployeeMapping_Audit>().HasNoKey();

            // Keyless DTOs for raw SQL/Stored procedure mappings
            modelBuilder.Entity<Rogue.Common.Models.AFENumberViewModel>().HasNoKey();
            modelBuilder.Entity<Rogue.Common.Models.AFENumberViewModelTemp>().HasNoKey();
            modelBuilder.Entity<Rogue.Common.Models.PurchaseOrderListViewModel>().HasNoKey();
            modelBuilder.Entity<Rogue.Common.Models.ItemCodeListViewModel>().HasNoKey();
            modelBuilder.Entity<Rogue.Common.Models.JobTicketListViewModel>().HasNoKey();
            modelBuilder.Entity<Rogue.Common.Models.WorkFlowApprovalListViewModel>().HasNoKey();
        }

        #endregion

    }
}

