using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.DBModels;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Rogue.API.IRepository
{
    public interface IJobTicketRepo
    {
        /// <summary>
        /// Get all job ticket from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJobTicket(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all approved job ticket  from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllApprovedJobTicket(SearchRequestModel searchRequest);

        /// <summary>
        /// Get job ticket by perticular job ticket id from database.
        /// </summary>
        /// <param name="jobTicketId">The JobTicket identifier.</param>
        /// <param name="currentUserId">The Current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetJobTicket(string jobTicketId, Guid currentUserId);

        /// <summary>
        /// Insert or update job ticket in database.
        /// </summary>
        /// <param name="request"><see cref="JobTicketViewModel"/>The JobTicket model.</param>
        /// <param name="changesMadeBy">The Current login username identifier.</param>
        /// <param name="currentUserId">The Current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveJobTicket(JobTicketViewModel request, string changesMadeBy, string currentUserId);

        /// <summary>
        /// Delete job ticket by perticular job ticket id from database.
        /// </summary>
        /// <param name="jobTicketId">The JobTicket identifier.</param>
        /// <param name="currentUserId">The Current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteJobTicket(string jobTicketId, string currentUserId);
        ApiResponseModel AllDelete(List<Guid> ids, string currentUserId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="JobTicketViewModel"/> object.
        /// </returns>
        JobTicketViewModel Add();

        /// <summary>
        /// Change job ticket status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
        ApiResponseModel InvoiceChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// This is use for add employee in jobticket get list of employee and customer uom and if Id sended and exit then get perticular job ticket employee details.
        /// </summary>
        /// <param name="userId">the current user login userid.</param>
        /// <param name="CustomerId">The Customer identifier for UOM.</param>
        /// <param name="Id">The JobTicketEmployeeDetail identifier.</param>
        /// <returns>
        ///The <see cref="JobTicketEmployeeDetailViewModel"/> object.
        /// </returns>
        JobTicketEmployeeDetailViewModel AddEmployee(Guid userId, long CustomerId, long Id, Guid supervisorId, long branchId);

        /// <summary>
        /// This is use for add employee over time in jobticket get list of employee,Employee title and customer uom and if Id sended and exit then get perticular job ticket employee details.
        /// </summary>
        /// <param name="userId">the current user login userid.</param>
        /// <param name="customerId">The Customer identifier for UOM.</param>
        /// <param name="employeeId">The UserPayrollSetting identifier for UOM.</param>
        /// <param name="Id">The JobTicketEmployeeDetail identifier.</param>
        /// <param name="isProjectMarkup">This is flag for jobticket in selected project is markup or not</param>
        /// <param name="isDaily">This is flag for daily payroll or hourlu payroll</param>
        /// <returns>
        ///The <see cref="JobTicketEmployeeDetailViewModel"/> object.
        /// </returns>
        JobTicketEmployeeDetailViewModel AddEmployeeOverTime(Guid userId, long customerId, Guid employeeId, long Id, bool isProjectMarkup, bool isDaily);

        /// <summary>
        /// This is use for add employee in jobticket get list of contract employee,employee title and customer uom and if Id sended and exit then get perticular job ticket employee details.
        /// </summary>
        /// <param name="userId">the current user login userid.</param>
        /// <param name="CustomerId">The Customer identifier for UOM.</param>
        /// <param name="Id">The JobTicketEmployeeDetail identifier.</param>
        /// <returns>
        ///The <see cref="JobTicketEmployeeDetailViewModel"/> object.
        /// </returns>
        JobTicketContractEmployeeViewModel AddContractEmployee(Guid userId, Guid supervisorId, long customerId, long Id);

        /// <summary>
        /// This is use for add edit fleet in jobticket get list of fleet and customer uom and if Id sended and exit then get perticular job ticket fleet details.
        /// </summary>
        /// <param name="request"><see cref="AddFleetInJobTicketModel"/>The AddFleetInJobTicket model.</param>
        /// <returns>
        ///The <see cref="JobTicketFleetDetailViewModel"/> object.
        /// </returns>
        JobTicketFleetDetailViewModel AddFleet(AddFleetInJobTicketModel request);

        /// <summary>
        /// Fill purchase order for Equipment,Hauler,Service,Material and Fleet
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillPurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Fill purchase order for Equipment
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillEquipmentPurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Fill purchase order for Fleet
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillFleetPurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Fill purchase order for Hauler
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillHaulPurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Fill purchase order for Service
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillServicePurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Fill purchase order for Material
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <param name="userId">the current user login userid.</param>
        /// <returns>
        ///The <see cref="Rogue.Common.Models.FillPurchaseOrderNo"/> object.
        /// </returns>
        FillPurchaseOrderNo FillMaterialPurchaseOrderNo(PoToItemViewModel request, Guid userId);

        /// <summary>
        /// Add new fleet in jobticket fleet section for get list of purchase order and UOM
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <returns>
        ///The <see cref="JobTicketFleetDetailViewModel"/> object.
        /// </returns>
        JobTicketFleetDetailViewModel AddNewFleets(PoToItemViewModel request);

        /// <summary>
        /// Get purchase order items and rate for fleet
        /// </summary>
        /// <param name="equipmentId">The ItemCode identifier.</param>
        /// <param name="purchaseId">The Purchase Order identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <param name="isAsset">This is flag for aset or purchase order.</param>
        /// <param name="IsCheckInProject">This is flag for check </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetFleetPOItem(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject);

        /// <summary>
        /// Get employee UOM
        /// </summary>
        /// <param name="employeeTitleId">The Employee Title identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeUOM(Guid employeeTitleId, Guid projectId, long custId);

        /// <summary>
        /// Add new equipment in jobticket equipment section for get list of purchase order and UOM
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <returns>
        ///The <see cref="JobTicketEquipmentsDetailViewModel"/> object.
        /// </returns>
        JobTicketEquipmentsDetailViewModel AddNewEquipments(PoToItemViewModel request);

        /// <summary>
        /// Get purchase order items and rate for equipment
        /// </summary>
        /// <param name="equipmentId">The ItemCode identifier.</param>
        /// <param name="purchaseId">The Purchase Order identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <param name="isAsset">This is flag for aset or purchase order.</param>
        /// <param name="IsCheckInProject">This is flag for check </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEquipmentsPOItem(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject);
        //OLD Code List<JobTicketEquipmentsDetailViewModel> AddNewEquipments(PoToItemViewModel request);

        /// <summary>
        /// Add new haul in jobticket haul section for get list of purchase order and UOM
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <returns>
        ///The <see cref="JobTicketHaulDetailViewModel"/> object.
        /// </returns>
        JobTicketHaulDetailViewModel AddNewHauls(PoToItemViewModel request);

        /// <summary>
        /// Get purchase order items and rate for haul
        /// </summary>
        /// <param name="equipmentId">The ItemCode identifier.</param>
        /// <param name="purchaseId">The Purchase Order identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <param name="isAsset">This is flag for aset or purchase order.</param>
        /// <param name="IsCheckInProject">This is flag for check </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetHaulPOItem(Guid equipmentId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject);
        // OLD List<JobTicketHaulDetailViewModel> AddNewHauls(PoToItemViewModel request);

        /// <summary>
        /// Add new service in jobticket service section for get list of purchase order and UOM
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <returns>
        ///The <see cref="JobTicketServiceDetailViewModel"/> object.
        /// </returns>
        JobTicketServiceDetailViewModel AddNewServices(PoToItemViewModel request);

        /// <summary>
        /// Get purchase order items and rate for service
        /// </summary>
        /// <param name="equipmentId">The ItemCode identifier.</param>
        /// <param name="purchaseId">The Purchase Order identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <param name="isAsset">This is flag for aset or purchase order.</param>
        /// <param name="IsCheckInProject">This is flag for check </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetServicePOItem(Guid serviceId, Guid purchaseId, Guid? projectId, long custId, long? subCustomerId, bool isAsset, bool IsCheckInProject, string afeNumber);
        // OLD List<JobTicketServiceDetailViewModel> AddNewServices(PoToItemViewModel request);

        /// <summary>
        /// Add new material in jobticket material section for get list of purchase order and UOM
        /// </summary>
        /// <param name="request"><see cref="PoToItemViewModel"/>The PoToItem model.</param>
        /// <returns>
        ///The <see cref="JobTicketMaterialDetailViewModel"/> object.
        /// </returns>
        JobTicketMaterialDetailViewModel AddNewMaterials(PoToItemViewModel request);

        /// <summary>
        /// Get purchase order items and rate for material
        /// </summary>
        /// <param name="equipmentId">The ItemCode identifier.</param>
        /// <param name="purchaseId">The Purchase Order identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="custId">The Customer identifier.</param>
        /// <param name="isAsset">This is flag for aset or purchase order.</param>
        /// <param name="IsCheckInProject">This is flag for check </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMaterialPOItem(Guid materialId, Guid purchaseId, Guid? projectId, long custId, bool isAsset, bool IsCheckInProject);
        // OLD List<JobTicketMaterialDetailViewModel> AddNewMaterials(PoToItemViewModel request);

        /// <summary>
        /// Generate new jobticket no.
        /// </summary>
        /// <returns>jobticket no</returns>
        string GenerateJobTicketNo();

        #region Get UOM for Customer Perticular if Not Found Than all

        /// <summary>
        /// Get list of customer UOM
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The list of <see cref="SelectListItem"/> object.
        /// </returns>
        List<SelectListItem> GetCustomerUnits(long customerId);

        #endregion

        //ApiResponseModel AddAutomaticFleet(Guid employeeId, int Hours, Guid refId, long customerId);
        /// <summary>
        /// Get tax percentage based on customer,jobclass,lease location and branch location
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="jobClassTypeId">The Job Class Type identifier.</param>
        /// <param name="leaseLocationId">The Vendor identifier.</param>
        /// <param name="branchLocationId">The Branch Location identifier.</param>
        /// <returns>Tax Percentage decimal</returns>
        decimal GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// Get data like AFENumber,IsCustomTax,CustomTaxName,CustomerSalesTaxTypeId,TaxPercentage,LeaseLocationId and also list of Lease Location and Customer Foreman
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="jobClassTypeId">The JobClassType identifier.</param>
        /// <param name="leaseLocationId">The LeaseLocation identifier.</param>
        /// <param name="branchLocationId">The BranchLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerData(long branchId, long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId, long? subcustomer, Guid? billingTypeId, string currentAFENumber = null);

        /// <summary>
        /// Get details of JobTicketPerDiem if exist and list of PerDiem date and list of employee
        /// </summary>
        /// <param name="id">The JobTicketPerDiem identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddPerDiemRequest(Guid? id);

        /// <summary>
        /// Get list of PerDiemRequest based on employee
        /// </summary>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerDiemRequestDateList(Guid employeeId);

        /// <summary>
        /// Get details of perticular PerDiemRequest
        /// </summary>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="perDiemRequestId">The PerDiemRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerDiemRequestData(Guid employeeId, Guid perDiemRequestId);

        /// <summary>
        /// Get list of project based on customer
        /// </summary>
        /// <param name="custId">>The Customer identifier.</param>
        /// <param name="type">This is flag for all project or only change order project</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillProject(long custId, string type);

        /// <summary>
        /// Get list of Bid Class based on project
        /// </summary>
        /// <param name="projectId">>The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillBidClass(Guid projectId);

        /// <summary>
        /// Get list of Bid Item based on Project and BidClass
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillBidItem(Guid projectId, Guid bidClassId);

        /// <summary>
        /// Get purchase order name with no.
        /// </summary>
        /// <param name="poId">The PurchaseOrder identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPONameById(Guid poId);

        /// <summary>
        /// Get  list of assign asset and list of UOM
        /// </summary>
        /// <param name="assignAseetId">The AssignAsset identifier.</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="AssignAssetJobTicketResponseModel"/> object.
        /// </returns>
        AssignAssetJobTicketResponseModel GetAssetIdToItem(Guid assignAseetId, long customerId);

        /// <summary>
        /// Get  list of assign asset and list of UOM
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustInvType(string idcustname);

        /// <summary>
        /// Get employee basic details like EmployeeTitleId,NoOfHoursDay,TotalHours and also list of List Of EmployeePreDiem and List Of MileageRequest and employee used hours
        /// </summary>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="jobTicketDate">The Current Job Ticket Date.</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeePrediem(Guid employeeId, DateTime jobTicketDate, long customerId, Guid projectId);

        /// <summary>
        /// Get Tax percentage based on Customer,CustomerSalesTax,LeaseLocation and BranchLocation.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="CustomerSalesTaxTypeId">The CustomerSalesTax identifier.</param>
        /// <param name="leaseLocationId">The LeaseLocation identifier.</param>
        /// <param name="branchLocationId">The BranchLocation identifier.</param>
        /// <returns>Return tax percentage decimal</returns>
        decimal GetTaxPercentageForJobTicket(long customerId, int CustomerSalesTaxTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// This is used for get total Quantity and recieved Quantity
        /// </summary>
        /// <param name="itemId">The ItemCode identifier.</param>
        /// <param name="poId">The PurchaseOrder identifier.</param>
        /// <param name="type">This is flag for Fleet,Equipment,Haul etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel MatchPOReceiveQuantity(Guid itemId, Guid poId, int type, int detailId, Guid uomTypeId);

        /// <summary>
        /// Get list of BillingType,Supervisior,JobClassType and Customer based on Branch Location
        /// </summary>
        /// <param name="branchLocationId">The BranchLocation identifier.</param>
        /// <returns>
        ///The <see cref="JobTicketViewModel"/> object.
        /// </returns>
        JobTicketViewModel FillBranchMappingData(long branchLocationId);
        List<SelectListJTItemOption> GetJobClassTypesByItemClass(List<long> itemClassIds);
        List<SelectListItem> GetSubCustomersByParent(long parentCustomerId);
        ApiResponseModel FillBillingTypeBasedOnJobType(Guid jobClassTypeId);

        /// <summary>
        /// Get JobTicketHistory of perticular job ticket history id.
        /// </summary>
        /// <param name="historyId">The JobTicketHistory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ViewHistoryDetail(long historyId);

        /// <summary>
        /// Get list of comment of perticular JobTicket
        /// </summary>
        /// <param name="jobTicketId">The JobTicket identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetJobTicketComments(Guid jobTicketId);

        /// <summary>
        /// Add new comment against perticular job ticket
        /// </summary>
        /// <param name="request"><see cref="AddJobTicketCommentRequestViewModel"/>The AddJobTicketCommentRequest model.</param>
        /// <param name="CommentedByName"></param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddJobTicketComment(AddJobTicketCommentRequestViewModel request, string CommentedByName);

        /// <summary>
        /// Get Mileage Request detail based on perticular mileage request id.
        /// </summary>
        /// <param name="mileageRequestId">The MileageRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMileageRequestData(Guid mileageRequestId);

        /// <summary>
        /// Get details for generate invoice based on job tickets
        /// </summary>
        /// <param name="request"><see cref="GenerateInvoice"/>The GenerateInvoice model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCombineAndGenerateInvoice(GenerateInvoice request);
        ApiResponseModel GetMultipleCombineAndGenerateInvoice(GenerateInvoice request);

        /// <summary>
        /// Check invoice no duplicate exist or not in database
        /// </summary>
        /// <param name="id">The Invoice identifier.</param>
        /// <param name="invoiceNo">>The Invoice No identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateCombineAndGenerateInvoice(Guid id, string invoiceNo);

        /// <summary>
        /// Job ticket invoice insert or update in database
        /// </summary>
        /// <param name="request"><see cref="GenerateInvoice"/>The GenerateInvoice model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> CombineAndGenerateInvoiceSave(JobTicketInvoiceViewModel request, string changesMadeBy);
        Task<ApiResponseModel> CombineAndGenerateMultiInvoiceSave(MultiplJobTicketInvoiceViewModel model, string changesMadeBy);
        ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25);
        string DownloadInvoiceDocument(long documentId);
        Task<ApiResponseModel> GenerateInvoiceFile(Guid jobTicketInvoiceId);
        Task<ApiResponseModel> GenerateJobTicketPdf(Guid jobTicketId);
        Task<byte[]> BulkGenerateJobTicketPdfs(List<Guid> ticketIds);
        ApiResponseModel SendInvoiceToCustomer(Guid invoiceId);
        ApiResponseModel SendInvoiceSummaryToCustomer(Guid invoiceId, string summaryUrl);
        ApiResponseModel GetSendInvoiceLink(Guid invoiceId);
        ApiResponseModel GetInvoiceSummaryData(Guid invoiceId);

        /// <summary>
        /// Get job ticket invoice by perticular job ticket invoice id from database.
        /// </summary>
        /// <param name="id">The Job Ticket Invoice identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetByIdCombineAndGenerateInvoice(Guid id, bool isDuplicate = false);

        /// <summary>
        /// Get list of item code and UOM for create new invoice based on customer
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddJobTocketInvoiceDetail(long customerId, Guid itemId);
        ApiResponseModel AddBundleItemJTInvoiceDetail(Guid bundleId);

        /// <summary>
        /// Get rate from customer price sheet based on itemcode,UOM and customer
        /// </summary>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="uomId">The UOM identifier.</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRates(Guid itemCodeId, Guid uomId, long customerId);

        /// <summary>
        /// Get list of Customer,DiscountType,InvoiceFileType,Due date etc for create new stand alone invoice.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddStandaloneInvoice();

        /// <summary>
        /// Delete job ticket invoice based on perticular job ticket invoice id.
        /// </summary>
        /// <param name="Id">The JobTicketInvoice identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteJobTicketInvoice(Guid Id);

        /// <summary>
        /// Void job ticket invoice based on perticular job ticket invoice id.
        /// </summary>
        /// <param name="Id">The JobTicketInvoice identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel VoidJobTicketInvoice(Guid Id);


        /// <summary>
        /// Get list of customer payment cycle based on customer.
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillICustomerPaymentCycle(long customerId);

        /// <summary>
        /// Get list of change order request based on project.
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillChangeOrderRequest(Guid projectId);

        /// <summary>
        /// Get list of bid class based on change order request
        /// </summary>
        /// <param name="changeOrderRequestId">The ChangeOrderRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillChangeOrderBidClass(Guid changeOrderRequestId);

        /// <summary>
        /// Get list of bid item based on change order request and bid class
        /// </summary>
        /// <param name="changeOrderRequestId">The ChangeOrderRequest identifier.</param>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillChangeOrderBidItem(Guid changeOrderRequestId, Guid bidClassId);

        /// <summary>
        /// Get all customer list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomersList();

        /// <summary>
        /// Get all supervisors list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllSupervisorsList();

        /// <summary>
        /// Get all leaselocation list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllLeaseLocsList();

        /// <summary>
        /// Get all bill type list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBillTypesList();

        /// <summary>
        /// Get all class type list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllClassTypesList();

        /// <summary>
        /// Get all job ticket created list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTOrderBy();

        /// <summary>
        ///  Get all job ticket afe list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTAFE();

        /// <summary>
        /// Get all job ticket invoice list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTInvoice();

        /// <summary>
        /// Get all job ticket customer foreman list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomerForemanList();

        /// <summary>
        /// This is use for grid column ticket invoice number dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel InvoiceNumberListFilter();

        /// <summary>
        /// This is use for grid column ticket invoice customer dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel InvoiceCustomerNameListFilter();

        /// <summary>
        /// This is use for grid column ready to invoice job ticket invoice dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketNoFilter();

        /// <summary>
        /// This is use for grid column ready to invoice job ticket customer dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketCustomerFilter();

        /// <summary>
        /// This is use for grid column readyto invoice jobticket order by dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJTOrderByFilter();

        /// <summary>
        /// This is use for grid column ready to invoice jobticket supervisor dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketSupervisorFilter();

        /// <summary>
        /// This is use for grid column ready to invoice job ticket lease location dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketLeaseLocFilter();

        /// <summary>
        /// This is use for grid column ready Sto invoice job ticket afe dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJTAFEFilter();

        /// <summary>
        /// This is use for grid column ready to invoice job ticket bill type dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketBillTypeFilter();

        /// <summary>
        /// This is use for grid column ready to invoice job ticket class type dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReadyToInvoiceJobTicketClassTypeFilter();

        /// <summary>
        /// Check job ticket no duplicate exist or not in database
        /// </summary>
        /// <param name="jobTicketNo">The customer identifier.</param>
        /// <param name="purchaseOrderId">The purchase order identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateJobTicketNo(string jobTicketNo, Guid jobTicketId);
        //List<SelectListItem> GetEmployeesByTitleId(Guid employeeTitleId, Guid userId);
        List<SelectListItem> GetEmployeesByTitleId(Guid employeeTitleId, Guid userId, Guid supervisorId, long branchId);
        ApiResponseModel GetAFEs(string menuName, long customerId, long subcustomerId, long branchLocationId, Guid jobClassTypeId, Guid billingTypeId);
        EffectiveImageCountDto GetEffectiveImageCount(Guid itemCodeId, string afeNumber);
        ApiResponseModel TranslateDescription(string description, string targetLanguage);
        ApiResponseModel RephraseDescription(string description);
        ApiResponseModel FetchServiceImagesForModal(string afeNo, string serviceId);
    }
}
