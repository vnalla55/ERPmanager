using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface IChangeOrderRequestRepo
    {
        /// <summary>
        /// Get basic details for add new change order request
        /// </summary>
        /// <param name="changeOrderId">Change order id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddChangeOrderRequestItem(Guid changeOrderId);

        /// <summary>
        /// Add or edit employee detail in employee section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditEmployee(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit fleet detail in fleet section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditFleet(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit equipment detail in equipment section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditEquipment(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit haul detail in haul section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditHaul(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit service detail in service section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditService(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit material detail in material section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditMaterial(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId);

        /// <summary>
        /// Add or edit asset detail in asset section
        /// </summary>
        /// <param name="changeOrderId">change order id</param>
        /// <param name="detailTableId">detail table id</param>
        /// <param name="TabType">tab type like hauler,equipment,materialmservice etc..</param>
        /// <param name="templatechangeOrderId">change order template id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditAsset(Guid changeOrderId, Guid detailTableId, string TabType, Guid templatechangeOrderId);

        /// <summary>
        /// Get customer UOM for employee
        /// </summary>
        /// <param name="customerId">The Customer identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerUOMForEmployee(long customerId, Guid? itemCodeId, Guid changeOrderId);

        /// <summary>
        /// Get item rate for change order
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOM identifier for customer and vendor.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemRateForChangeOrder(Guid changeOrderId, long vendorId, Guid assignAssetId, Guid UOMForCustomerAndVendorId);

        /// <summary>
        /// Get raw unit cost for asset
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRawUnitCostForAsset(Guid assignAssetId, long customerId);

        /// <summary>
        /// Get unit price for asset
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="customerUOMId">The Customer UOM identifier.</param>
        /// <param name="extraMarkup">Extra markup</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitPriceForAsset(Guid changeOrderId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup);

        /// <summary>
        /// Get unit price for item
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="itemId">The Item Code identifier.</param>
        /// <param name="vendorUOMId">The Vendor UOM identifier.</param>
        /// <param name="customerUOMId">The Customer UOM identifier.</param>
        /// <param name="extraMarkup">The extra markup.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitPriceForItem(Guid changeOrderId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup);

        /// <summary>
        /// Get basic details for add new change order
        /// </summary>
        /// <returns>
        ///The <see cref="ChangeOrderRequestViewModel"/> object.
        /// </returns>
        ChangeOrderRequestViewModel AddChangeOrderRequest();

        /// <summary>
        /// Insert or update chane order in database.
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestViewModel"/>The ChangeOrder model.</param>
        /// <param name="changesMadeBy">Current login userid for who made changes</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveChangeOrderRequest(ChangeOrderRequestViewModel request, string changesMadeBy);

        /// <summary>
        /// Get all change order from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>S
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetChangeOrderRequests(SearchRequestModel searchRequest);

        /// <summary>
        /// Update change order request or it's status
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestDetailViewModel"/>The ChangeOrderRequestDetail model.</param>
        /// <param name="updatedBy">Current login userid</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateChangeOrderRequestStatus(ChangeOrderRequestDetailViewModel request, Guid updatedBy, string changesMadeBy);

        /// <summary>
        /// Get change order request based on perticular change order request id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetChangeOrderRequest(Guid changeOrderId);

        /// <summary>
        /// Get all bid items based on perticular change order request id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderBidItemList(Guid changeOrderId);

        /// <summary>
        /// Change change order status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectProjectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderRequestApprovedStatus(ApproveRejectProjectViewModel request, Guid adminUserId);

        /// <summary>
        /// Insert change order items in database.
        /// </summary>
        /// <param name="request"><see cref="ChangeOrderRequestItemViewModel"/>The ChangeOrderRequestItem model.</param>
        /// <param name="changesMadeBy">Current login userid</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveChangeOrderRequestJobItems(ChangeOrderRequestItemViewModel request, string changesMadeBy);

        /// <summary>
        /// Get change order request based on change order id, bid class id and bid item id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="bidClassId">The Bid Class identifier.</param>
        /// <param name="bidItemId">The Bid Item identifier.</param>
        /// <param name="templatechangeOrderId">The Change Order Template identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EditChangeOrderJobItems(Guid changeOrderId, Guid bidClassId, Guid bidItemId, Guid templatechangeOrderId);

        /// <summary>
        /// Get employee rate for change order based on change order id,employee id,item code id,UOM customer and vendor id.
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <param name="itemCodeId">The ItemCode identifier.</param>
        /// <param name="UOMForCustomerAndVendorId">The UOMCustomerVendor identifier.</param>
        /// <param name="extraMarkup">change order extra markup.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeRateForChangeOrder(Guid changeOrderId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup);

        /// <summary>
        /// Delete change order job bid
        /// </summary>
        /// <param name="jobBidId">The Change Order Bid Item identifier.</param>
        /// <param name="userId">Current login userid</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteChangeOrderJobBid(Guid jobBidId, Guid userId);

        /// <summary>
        /// Change change request customer status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderRequestCustomerApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Get quote detail by change order id,
        /// </summary>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <param name="isSubTotalOnly">Pass flag for with subtotal or without subtotal</param>
        /// <param name="currentUserName">Current user login username</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetQuoteDetail(Guid changeOrderId, bool isSubTotalOnly, string currentUserName);

        /// <summary>
        /// Change Order Quotation send to the customer
        /// </summary>
        /// <param name="request">The <see cref="ChangeOrderQuoteOptionsViewModel"/> object of ChangeOrderQuoteOptions model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SendQuoteTemplate(ChangeOrderQuoteOptionsViewModel request);

        /// <summary>
        /// Get existing change order template based template id.
        /// </summary>
        /// <param name="templateId">The Change Order Template identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel LoadChangeOrderTemplate(Guid templateId, Guid changeOrderId);

        /// <summary>
        /// Get existing change order template based template id.
        /// </summary>
        /// <param name="templateId">The Change Order Template identifier.</param>
        /// <param name="changeOrderId">The Change Order identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel LoadChangeOrderTaskTemplate(Guid templateId, Guid changeOrderId);

        /// <summary>
        /// Get project details based on project id
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetProjectDetail(Guid projectId);

        /// <summary>
        /// This is use for grid column change order name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderNameFilter();

        /// <summary>
        /// This is use for grid column change project name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderProjectNameFilter();

        /// <summary>
        /// This is use for grid column customer name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderCustomerNameFilter();

        /// <summary>
        /// This is use for grid column contact name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeOrderContactNameFilter();

        /// <summary>
        /// Get all change order billing type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetChangeOrderBilling(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all bid tickets billed out from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidTicketsBilledOut(SearchRequestModel searchRequest);

        /// <summary>
        /// Get bid tickets billed out amount based on change order id
        /// </summary>
        /// <param name="changeOrderId"></param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidTicketsBilledOutAmount(Guid changeOrderId);

        /// <summary>
        /// Get all invoice ticket from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoiceTicketList(SearchRequestModel searchRequest);

    }
    public class ChangeOrderRequestRepo : IChangeOrderRequestRepo
    {
        private readonly ILogger<ChangeOrderRequestRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailHelper _emailHelper;
        public readonly IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        public readonly IConfiguration _configuration;
        public readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public ChangeOrderRequestRepo(ILogger<ChangeOrderRequestRepo> logger, RogueDbContext _db, IEmailHelper emailHelper, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IConfiguration configuration, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _emailHelper = emailHelper;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _configuration = configuration;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel AddChangeOrderRequestItem(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                ChangeOrderRequestItemViewModel changeOrderJobItems = new ChangeOrderRequestItemViewModel
                {
                    ChangeOrderId = changeOrderRequest.ChangeOrderId,
                    ProjectId = changeOrderRequest.ProjectId,
                    ProfitMargin = changeOrderRequest.ProfitMarginPercentage,
                    OverheadRate = changeOrderRequest.OverHeadRatePercentage,
                    TaxRate = changeOrderRequest.TaxRatePercentage,
                    BondRate = changeOrderRequest.BondRatePercentage,
                    IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                    ListOfBidClass = (from cst in db.BidClassMaster
                                      where cst.Status == (int)StatusEnum.Active
                                      orderby cst.BidClassName
                                      select new SelectListItem()
                                      {
                                          Text = cst.BidClassName,
                                          Value = cst.BidClassId.ToString(),
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList,
                    ListOfTemplate = (from cst in db.ChangeOrderRequestTemplates
                                      orderby cst.TemplateName
                                      select new SelectListItem()
                                      {
                                          Text = cst.TemplateName,
                                          Value = cst.Id.ToString(),
                                      }).ToList(),
                    TaxApplicable = changeOrderRequest.TaxApplicable,
                    TaxPercentage = changeOrderRequest.TaxPercentage,
                    CustomerId = changeOrderRequest.CustomerId,
                    ListOfProject = (from p in db.Project
                                     where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     orderby p.ProjectName
                                     select new ProjectSelectList()
                                     {
                                         Text = p.ProjectName,
                                         Value = p.ProjectId.ToString(),
                                         CustomerId = Convert.ToString(p.CustomerId)
                                     }).ToList(),
                };
                response.Data = changeOrderJobItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddChangeOrderRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddChangeOrderRequest failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditEmployee(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totalMarkupPer = 0;
                ChangeOrderEmployeeDetailViewModel changeOrderEmployeeDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }
                    changeOrderEmployeeDetailViewModel = new ChangeOrderEmployeeDetailViewModel();
                    changeOrderEmployeeDetailViewModel = (from cem in db.ChangeOrderEmployeeDetail
                                                          join usr in db.Employee on cem.EmployeeId equals usr.ID
                                                          join a in db.EmployeeTitle on cem.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                          from title in aa.DefaultIfEmpty()
                                                          join b in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals b.Id into bb
                                                          from uomcv in bb.DefaultIfEmpty()
                                                          where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                          join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                          from uomt in ff.DefaultIfEmpty()
                                                          where cem.Id == detailTableId
                                                          select new ChangeOrderEmployeeDetailViewModel
                                                          {
                                                              Id = cem.Id,
                                                              EmployeeId = cem.EmployeeId,
                                                              EmployeeTitleId = cem.EmployeeTitleId,
                                                              EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                              ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                              AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                              EmployeeTitleName = title.EmployeeTitleName,
                                                              Hours = cem.Hours,
                                                              ProjectId = changeOrderRequest.ProjectId,
                                                              UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.UOMforCustomerAndVendorId : null,
                                                              RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : null,
                                                              RawUnitCost = cem.RawUnitCost,
                                                              TotalCost = cem.TotalCost,
                                                              UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                              TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                              RefId = cem.RefId,
                                                              ItemCodeId = cem.ItemCodeId == null ? cem.PerDiemSettingId : cem.ItemCodeId,
                                                              IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                              TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                              AdditionalCost = cem.AdditionalCost,
                                                              isPerDiemSetting = cem.PerDiemSettingId == null ? false : true,
                                                              PerDiemSettingId = cem.PerDiemSettingId,
                                                              SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                              UOMType = uomt.MeasureTypeName,
                                                              ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                              //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                              ChangeOrderRequestId = changeOrderId
                                                          }).FirstOrDefault();

                    if (changeOrderEmployeeDetailViewModel.isPerDiemSetting == false && changeOrderRequest.IsRateFromMarkup || changeOrderRequest == null)
                    {
                        changeOrderEmployeeDetailViewModel.ListOfRateType = (from uomcv in db.UOMforCustomerAndVendor
                                                                             where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                                                             && uomcv.Status == (int)StatusEnum.Active
                                                                             && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                             orderby uomcv.CreatedDate
                                                                             select new SelectListItem()
                                                                             {
                                                                                 Text = uomcv.UnitOfMeasureName,
                                                                                 Value = uomcv.Id.ToString(),
                                                                             }).ToList();
                    }
                    else if (changeOrderEmployeeDetailViewModel.isPerDiemSetting)
                    {
                        changeOrderEmployeeDetailViewModel.ListOfRateType = (from e in db.PerDiemSetting
                                                                             join uomcv in db.UOMforCustomerAndVendor on e.UOMId equals uomcv.Id
                                                                             where uomcv.Status == (int)StatusEnum.Active
                                                                                     && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             where e.Status != (int)StatusEnum.Deleted
                                                                                    && e.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                                    e.Id == changeOrderEmployeeDetailViewModel.PerDiemSettingId
                                                                             select new SelectListItem()
                                                                             {
                                                                                 Text = uomcv.UnitOfMeasureName,
                                                                                 Value = e.UOMId.ToString()
                                                                             }).ToList();
                    }
                    else
                    {
                        var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == changeOrderRequest.CustomerId).CustomerPriceSheetId;
                        changeOrderEmployeeDetailViewModel.ListOfRateType = (from cpd in db.CustomerPriceSheetDetail
                                                                             join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                                             from uom in aa.DefaultIfEmpty()
                                                                             where uom.Status == (int)StatusEnum.Active
                                                                             && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                             //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                                             && cpd.IsDeleted == false && cpd.ItemCodeId == changeOrderEmployeeDetailViewModel.ItemCodeId
                                                                             select new SelectListItem()
                                                                             {
                                                                                 Text = uom.UnitOfMeasureName,
                                                                                 Value = uom.Id.ToString(),
                                                                             }).ToList();
                    }
                }
                else  //Add Mode
                {
                    changeOrderEmployeeDetailViewModel = new ChangeOrderEmployeeDetailViewModel
                    {
                        Hours = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderEmployeeDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderEmployeeDetailViewModel.ExtraMarkupPercentage;
                    changeOrderEmployeeDetailViewModel.RefId = Guid.NewGuid();
                }
                #region Common Code for AddEdit Mode
                changeOrderEmployeeDetailViewModel.ListOfEmployee = (from ic in db.ChangeOrderEmployeeMapping
                                                                     join emp in db.Employee on ic.EmployeeId equals emp.ID
                                                                     where emp.Status == (int)StatusEnum.Active
                                                                     where ic.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId //&& emp.IsContractor == "No"
                                                                     && ic.IsUsed == true
                                                                     orderby emp.FirstName + ' ' + emp.LastName
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = emp.FirstName + ' ' + emp.LastName,
                                                                         Value = ic.EmployeeId.ToString(),
                                                                     }).ToList();
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == changeOrderRequest.CustomerId);
                if (customerPriceSheet != null)
                {
                    changeOrderEmployeeDetailViewModel.ListOfEmployeeTitle = (from cpd in db.CustomerPriceSheetDetail
                                                                              join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                                                              join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId
                                                                              join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                                                              where cpd.IsDeleted == false && ic.ItemCategoryName.ToLower() == "employee" &&
                                                                              itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved && itm.Status == (int)StatusEnum.Active
                                                                              && cp.CustomerId == changeOrderRequest.CustomerId
                                                                              select new ProjectEmployeeCustomViewModel()
                                                                              {
                                                                                  Text = itm.ItemDescription,
                                                                                  Value = itm.ItemCodeId.ToString(),
                                                                                  IsPerDiemSetting = false
                                                                              }).Distinct().ToList();

                    List<ProjectEmployeeCustomViewModel> ListOfEmployeeTitle = (from e in db.PerDiemSetting
                                                                                where e.Status != (int)StatusEnum.Deleted && e.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                                e.CustomerId == changeOrderRequest.CustomerId
                                                                                select new ProjectEmployeeCustomViewModel()
                                                                                {
                                                                                    Text = e.Name,
                                                                                    Value = e.Id.ToString(),
                                                                                    IsPerDiemSetting = true
                                                                                }).ToList();

                    changeOrderEmployeeDetailViewModel.ListOfEmployeeTitle.AddRange(ListOfEmployeeTitle);
                }
                changeOrderEmployeeDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;
                #endregion
                changeOrderEmployeeDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderEmployeeDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                if (detailTableId != Guid.Empty)  //Edit Mode
                    response.Message = $"Edit Employee failed.";
                else
                    response.Message = $"Add Employee failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditFleet(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ChangeOrderFleetDetailViewModel changeOrderFleetDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    changeOrderFleetDetailViewModel = new ChangeOrderFleetDetailViewModel();
                    changeOrderFleetDetailViewModel = (from cem in db.ChangeOrderFleetDetail
                                                       join itm in db.ItemCode on cem.ItemCodeId equals itm.ItemCodeId
                                                       join uomcv in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals uomcv.Id
                                                       where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       join uomcst in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals uomcst.Id into cc
                                                       from uomcst in cc.DefaultIfEmpty()
                                                       join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                       from uomt in ff.DefaultIfEmpty()
                                                       join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                       from cstuomt in cst.DefaultIfEmpty()
                                                       where cem.Id == detailTableId
                                                       select new ChangeOrderFleetDetailViewModel
                                                       {
                                                           Id = cem.Id,
                                                           //ProjectId = changeOrderId,
                                                           VendorId = cem.VendorId,
                                                           ItemCodeId = cem.ItemCodeId,
                                                           ItemDescription = itm.ItemDescription,
                                                           AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                           Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                           UOMForCustomerAndVendorId = cem.UOMforCustomerAndVendorId,
                                                           RateTypeName = uomcv.UnitOfMeasureName,
                                                           RawUnitCost = cem.RawUnitCost,
                                                           TotalCost = cem.TotalCost,
                                                           ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                           UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                           TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                           CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                           AdditionalCost = cem.AdditionalCost,
                                                           VendorQty = cem.VendorQty,
                                                           IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                           TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                           SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                           UOMType = cstuomt.MeasureTypeName,
                                                           VendorUOMType = uomt.MeasureTypeName,
                                                           ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                           //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                           ChangeOrderRequestId = changeOrderId
                                                       }).FirstOrDefault();
                    changeOrderFleetDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                      join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                      join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                      join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                      where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                      pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.Status == (int)StatusEnum.Active && pci.VendorId == changeOrderFleetDetailViewModel.VendorId
                                                                      && jtc.Name.Trim() == "Fleet" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = ic.ItemDescription,
                                                                          Value = ic.ItemCodeId.ToString(),
                                                                      }).Distinct().ToList();
                    changeOrderFleetDetailViewModel.ListOfRateType = GetVendorUnits(changeOrderFleetDetailViewModel.VendorId);
                    var res = GetCustomerUOM(changeOrderRequest.CustomerId, changeOrderFleetDetailViewModel.ItemCodeId);
                    changeOrderFleetDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    changeOrderFleetDetailViewModel = new ChangeOrderFleetDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderFleetDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderFleetDetailViewModel.ExtraMarkupPercentage;
                    changeOrderFleetDetailViewModel.RefId = Guid.NewGuid();
                }
                #region Common Code for AddEdit Mode
                changeOrderFleetDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                                where vm.Status == (int)StatusEnum.Active
                                                                 && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                orderby vm.VendorName
                                                                select new SelectListItem()
                                                                {
                                                                    Text = vm.VendorName,
                                                                    Value = vm.Id.ToString(),
                                                                }).ToList();
                changeOrderFleetDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;
                #endregion
                changeOrderFleetDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderFleetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditFleet failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditEquipment(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totalMarkupPer = 0;
                ChangeOrderEquipmentDetailViewModel changeOrderEquipmentDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    changeOrderEquipmentDetailViewModel = new ChangeOrderEquipmentDetailViewModel();
                    changeOrderEquipmentDetailViewModel = (from cem in db.ChangeOrderEquipmentDetail
                                                           join itm in db.ItemCode on cem.ItemCodeId equals itm.ItemCodeId
                                                           join uomcv in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals uomcv.Id
                                                           where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           join uomcst in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals uomcst.Id into cc
                                                           from uomcst in cc.DefaultIfEmpty()
                                                           join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                           from uomt in ff.DefaultIfEmpty()
                                                           join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                           from cstuomt in cst.DefaultIfEmpty()
                                                           where cem.Id == detailTableId
                                                           select new ChangeOrderEquipmentDetailViewModel
                                                           {
                                                               Id = cem.Id,
                                                               //ProjectId = changeOrderId,
                                                               VendorId = cem.VendorId,
                                                               ItemCodeId = cem.ItemCodeId,
                                                               ItemDescription = itm.ItemDescription,
                                                               AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                               Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                               UOMforCustomerAndVendorId = cem.UOMforCustomerAndVendorId,
                                                               RateTypeName = uomcv.UnitOfMeasureName,
                                                               RawUnitCost = cem.RawUnitCost,
                                                               TotalCost = cem.TotalCost,
                                                               ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                               UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                               TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                               CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                               VendorQty = cem.VendorQty,
                                                               AdditionalCost = cem.AdditionalCost,
                                                               IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                               TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                               SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                               UOMType = cstuomt.MeasureTypeName,
                                                               VendorUOMType = uomt.MeasureTypeName,
                                                               ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                               ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                               //ChangeOrderRequestId = changeOrderId
                                                           }).FirstOrDefault();
                    changeOrderEquipmentDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                          join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                          join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                          join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                          where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                          pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                          && ic.Status == (int)StatusEnum.Active && pci.VendorId == changeOrderEquipmentDetailViewModel.VendorId
                                                                          && jtc.Name.Trim() == "Equipment" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                          select new SelectListItem()
                                                                          {
                                                                              Text = ic.ItemDescription,
                                                                              Value = ic.ItemCodeId.ToString(),
                                                                          }).Distinct().ToList();
                    changeOrderEquipmentDetailViewModel.ListOfRateType = GetVendorUnits(changeOrderEquipmentDetailViewModel.VendorId);
                    var res = GetCustomerUOM(changeOrderRequest.CustomerId, changeOrderEquipmentDetailViewModel.ItemCodeId);
                    changeOrderEquipmentDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    changeOrderEquipmentDetailViewModel = new ChangeOrderEquipmentDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderEquipmentDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderEquipmentDetailViewModel.ExtraMarkupPercentage;
                }
                #region Common Code for AddEdit Mode
                changeOrderEquipmentDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                                    where vm.Status == (int)StatusEnum.Active
                                                                     && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                    orderby vm.VendorName
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = vm.VendorName,
                                                                        Value = vm.Id.ToString(),
                                                                    }).ToList();
                changeOrderEquipmentDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;
                changeOrderEquipmentDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                #endregion

                response.Data = changeOrderEquipmentDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditEquipment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditEquipment failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditHaul(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totalMarkupPer = 0;
                ChangeOrderHaulDetailViewModel changeOrderHaulDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    changeOrderHaulDetailViewModel = new ChangeOrderHaulDetailViewModel();
                    changeOrderHaulDetailViewModel = (from cem in db.ChangeOrderHaulDetail
                                                      join itm in db.ItemCode on cem.ItemCodeId equals itm.ItemCodeId
                                                      join uomcv in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals uomcv.Id
                                                      where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      join uomcst in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals uomcst.Id into cc
                                                      from uomcst in cc.DefaultIfEmpty()
                                                      join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                      from uomt in ff.DefaultIfEmpty()
                                                      join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                      from cstuomt in cst.DefaultIfEmpty()
                                                      where cem.Id == detailTableId
                                                      select new ChangeOrderHaulDetailViewModel
                                                      {
                                                          Id = cem.Id,
                                                          //ProjectId = changeOrderId,
                                                          VendorId = cem.VendorId,
                                                          ItemCodeId = cem.ItemCodeId,
                                                          ItemDescription = itm.ItemDescription,
                                                          AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                          Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                          UOMforCustomerAndVendorId = cem.UOMforCustomerAndVendorId,
                                                          RateTypeName = uomcv.UnitOfMeasureName,
                                                          RawUnitCost = cem.RawUnitCost,
                                                          TotalCost = cem.TotalCost,
                                                          ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                          UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                          TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                          CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                          VendorQty = cem.VendorQty,
                                                          AdditionalCost = cem.AdditionalCost,
                                                          IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                          TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                          SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                          UOMType = cstuomt.MeasureTypeName,
                                                          VendorUOMType = uomt.MeasureTypeName,
                                                          ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                          //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                          ChangeOrderRequestId = changeOrderId
                                                      }).FirstOrDefault();

                    changeOrderHaulDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                     join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                     join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                     join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                     where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                     pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                     && ic.Status == (int)StatusEnum.Active && pci.VendorId == changeOrderHaulDetailViewModel.VendorId
                                                                     && jtc.Name.Trim() == "Hauler" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = ic.ItemDescription,
                                                                         Value = ic.ItemCodeId.ToString(),
                                                                     }).Distinct().ToList();
                    changeOrderHaulDetailViewModel.ListOfRateType = GetVendorUnits(changeOrderHaulDetailViewModel.VendorId);
                    var res = GetCustomerUOM(changeOrderRequest.CustomerId, changeOrderHaulDetailViewModel.ItemCodeId);
                    changeOrderHaulDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    changeOrderHaulDetailViewModel = new ChangeOrderHaulDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderHaulDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderHaulDetailViewModel.ExtraMarkupPercentage;
                }
                #region Common Code for AddEdit Mode
                changeOrderHaulDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                               where vm.Status == (int)StatusEnum.Active
                                                                && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                               orderby vm.VendorName
                                                               select new SelectListItem()
                                                               {
                                                                   Text = vm.VendorName,
                                                                   Value = vm.Id.ToString(),
                                                               }).ToList();
                changeOrderHaulDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;

                #endregion
                changeOrderHaulDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderHaulDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditHaul - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditHaul failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditService(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totalMarkupPer = 0;
                ChangeOrderServiceDetailViewModel changeOrderServiceDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    changeOrderServiceDetailViewModel = new ChangeOrderServiceDetailViewModel();
                    changeOrderServiceDetailViewModel = (from cem in db.ChangeOrderServiceDetail
                                                         join itm in db.ItemCode on cem.ItemCodeId equals itm.ItemCodeId
                                                         join uomcv in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals uomcv.Id
                                                         where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         join uomcst in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals uomcst.Id into cc
                                                         from uomcst in cc.DefaultIfEmpty()
                                                         join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                         from uomt in ff.DefaultIfEmpty()
                                                         join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                         from cstuomt in cst.DefaultIfEmpty()
                                                         where cem.Id == detailTableId
                                                         select new ChangeOrderServiceDetailViewModel
                                                         {
                                                             Id = cem.Id,
                                                             //ProjectId = changeOrderId,
                                                             VendorId = cem.VendorId,
                                                             ItemCodeId = cem.ItemCodeId,
                                                             ItemDescription = itm.ItemDescription,
                                                             AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                             Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                             UOMforCustomerAndVendorId = cem.UOMforCustomerAndVendorId,
                                                             RateTypeName = uomcv.UnitOfMeasureName,
                                                             RawUnitCost = cem.RawUnitCost,
                                                             TotalCost = cem.TotalCost,
                                                             ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                             VendorQty = cem.VendorQty,
                                                             AdditionalCost = cem.AdditionalCost,
                                                             IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                             TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                             SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                             UOMType = cstuomt.MeasureTypeName,
                                                             VendorUOMType = uomt.MeasureTypeName,
                                                             ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                             //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                             ChangeOrderRequestId = changeOrderId
                                                         }).FirstOrDefault();
                    changeOrderServiceDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                        join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                        join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                        join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                        where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                        pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                        && ic.Status == (int)StatusEnum.Active && pci.VendorId == changeOrderServiceDetailViewModel.VendorId
                                                                        && jtc.Name.Trim() == "Service" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = ic.ItemDescription,
                                                                            Value = ic.ItemCodeId.ToString(),
                                                                        }).Distinct().ToList();
                    changeOrderServiceDetailViewModel.ListOfRateType = GetVendorUnits(changeOrderServiceDetailViewModel.VendorId);
                    var res = GetCustomerUOM(changeOrderRequest.CustomerId, changeOrderServiceDetailViewModel.ItemCodeId);
                    changeOrderServiceDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    changeOrderServiceDetailViewModel = new ChangeOrderServiceDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderServiceDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderServiceDetailViewModel.ExtraMarkupPercentage;
                }
                #region Common Code for AddEdit Mode
                changeOrderServiceDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                                  where vm.Status == (int)StatusEnum.Active
                                                                   && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  orderby vm.VendorName
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = vm.VendorName,
                                                                      Value = vm.Id.ToString(),
                                                                  }).ToList();
                changeOrderServiceDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;

                #endregion
                changeOrderServiceDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderServiceDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditService - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditService failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditMaterial(Guid changeOrderId, Guid detailTableId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal totalMarkupPer = 0;
                ChangeOrderMaterialDetailViewModel changeOrderMaterialDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    changeOrderMaterialDetailViewModel = new ChangeOrderMaterialDetailViewModel();
                    changeOrderMaterialDetailViewModel = (from cem in db.ChangeOrderMaterialDetail
                                                          join itm in db.ItemCode on cem.ItemCodeId equals itm.ItemCodeId
                                                          join uomcv in db.UOMforCustomerAndVendor on cem.UOMforCustomerAndVendorId equals uomcv.Id
                                                          where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          join uomcst in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals uomcst.Id into cc
                                                          from uomcst in cc.DefaultIfEmpty()
                                                          join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                          from uomt in ff.DefaultIfEmpty()
                                                          join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                          from cstuomt in cst.DefaultIfEmpty()
                                                          where cem.Id == detailTableId
                                                          select new ChangeOrderMaterialDetailViewModel
                                                          {
                                                              Id = cem.Id,
                                                              //ProjectId = changeOrderId,
                                                              VendorId = cem.VendorId,
                                                              ItemCodeId = cem.ItemCodeId,
                                                              ItemDescription = itm.ItemDescription,
                                                              //AdditionalMarkup = additionalMarkUp,
                                                              AdditionalMarkupPercentage = cem.AdditionalMarkupPercentage,
                                                              Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                              UOMforCustomerAndVendorId = cem.UOMforCustomerAndVendorId,
                                                              RateTypeName = uomcv.UnitOfMeasureName,
                                                              RawUnitCost = cem.RawUnitCost,
                                                              TotalCost = cem.TotalCost,
                                                              ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkupPercentage : 0,
                                                              UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                              TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                              CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                              AdditionalCost = cem.AdditionalCost,
                                                              VendorQty = cem.VendorQty,
                                                              IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                              TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                              SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                              UOMType = cstuomt.MeasureTypeName,
                                                              VendorUOMType = uomt.MeasureTypeName,
                                                              ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                              //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                              ChangeOrderRequestId = changeOrderId
                                                          }).FirstOrDefault();
                    changeOrderMaterialDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                         join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                         join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                         join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                         where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                         pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && ic.Status == (int)StatusEnum.Active && pci.VendorId == changeOrderMaterialDetailViewModel.VendorId
                                                                         && jtc.Name.Trim() == "Material" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = ic.ItemDescription,
                                                                             Value = ic.ItemCodeId.ToString(),
                                                                         }).Distinct().ToList();
                    changeOrderMaterialDetailViewModel.ListOfRateType = GetVendorUnits(changeOrderMaterialDetailViewModel.VendorId);
                    var res = GetCustomerUOM(changeOrderRequest.CustomerId, changeOrderMaterialDetailViewModel.ItemCodeId);
                    changeOrderMaterialDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    changeOrderMaterialDetailViewModel = new ChangeOrderMaterialDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    changeOrderMaterialDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + changeOrderMaterialDetailViewModel.ExtraMarkupPercentage;
                }
                #region Common Code for AddEdit Mode
                changeOrderMaterialDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                                   where vm.Status == (int)StatusEnum.Active
                                                                    && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                   orderby vm.VendorName
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = vm.VendorName,
                                                                       Value = vm.Id.ToString(),
                                                                   }).ToList();

                changeOrderMaterialDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;

                #endregion
                changeOrderMaterialDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderMaterialDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditMaterial failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditAsset(Guid changeOrderId, Guid detailTableId, string TabType, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderAssetDetailViewModel changeOrderAssetDetailViewModel;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 }; //for Status=Available (0-Available,CheckIn-2,Found-4,Undo Broken-7,Undo Dispose-9,Lease Return-12) 
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }
                    changeOrderAssetDetailViewModel = new ChangeOrderAssetDetailViewModel();
                    changeOrderAssetDetailViewModel = (from cem in db.ChangeOrderAssetDetail
                                                       join ast in db.AssignAsset on cem.AssignAssetId equals ast.Id
                                                       where AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId) && ast.IsDeleted == false
                                                       join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                       from po in bb.DefaultIfEmpty()
                                                       join itm in db.ItemCode on ast.ItemCodeId equals itm.ItemCodeId
                                                       join c in db.UOMforCustomerAndVendor on cem.CustomerUOMId equals c.Id into cc
                                                       from uomcv in cc.DefaultIfEmpty()
                                                       where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                       join cstuomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                       from cstuomt in cst.DefaultIfEmpty()
                                                       where cem.Id == detailTableId
                                                       select new ChangeOrderAssetDetailViewModel
                                                       {
                                                           Id = cem.Id,
                                                           //ProjectId = changeOrderId,
                                                           TabType = TabType,
                                                           AssignAssetId = cem.AssignAssetId,
                                                           AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + itm.ItemDescription : ast.AssignAssetNo + '-' + itm.ItemDescription,
                                                           Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.Qty : 0,
                                                           RawUnitCost = cem.RawUnitCost,
                                                           TotalCost = cem.TotalCost,
                                                           ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.ExtraMarkUpPercentage : 0,
                                                           UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.UnitPrice : 0,
                                                           TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TotalPrice : 0,
                                                           CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.CustomerUOMId : null,
                                                           CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : "",
                                                           IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.IsTaxApply : false,
                                                           AdditionalCost = cem.AdditionalCost,
                                                           TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cem.TaxAmount : 0,
                                                           VendorQty = cem.VendorQty,
                                                           SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? cem.SubTotal : 0,
                                                           AssetUOMType = cstuomt.MeasureTypeName,
                                                           ChangeOrderBidItemDetailId = cem.ChangeOrderBidItemDetailId,
                                                           //ChangeOrderRequestId = cem.ChangeOrderRequestId,
                                                           ChangeOrderRequestId = changeOrderId
                                                       }).FirstOrDefault();

                    Guid itemcodeId = db.AssignAsset.Where(p => p.Id == changeOrderAssetDetailViewModel.AssignAssetId && p.IsDeleted == false).Select(p => p.ItemCodeId).FirstOrDefault();
                    var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == changeOrderRequest.CustomerId).CustomerPriceSheetId;
                    changeOrderAssetDetailViewModel.ListOfCustomerUOM = (from cpd in db.CustomerPriceSheetDetail
                                                                         join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                                         from uom in aa.DefaultIfEmpty()
                                                                         where uom.Status == (int)StatusEnum.Active
                                                                             && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                             //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                                              && cpd.IsDeleted == false && cpd.ItemCodeId == itemcodeId
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = uom.UnitOfMeasureName,
                                                                             Value = uom.Id.ToString(),
                                                                         }).ToList();
                }
                else  //Add Mode
                {
                    changeOrderAssetDetailViewModel = new ChangeOrderAssetDetailViewModel();
                }
                #region Common Code for AddEdit Mode
                changeOrderAssetDetailViewModel.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;

                changeOrderAssetDetailViewModel.ListOfAsset = (from ast in db.AssignAsset
                                                               join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                               where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                               join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                               from po in bb.DefaultIfEmpty()
                                                               join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                               from ac in aa.DefaultIfEmpty()
                                                               where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == TabType
                                                               && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                               && ast.IsDeleted == false
                                                               select new SelectListItem()
                                                               {
                                                                   Text = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                   Value = ast.Id.ToString()
                                                               }).ToList();
                #endregion
                changeOrderAssetDetailViewModel.TaxApplicable = changeOrderRequest.TaxApplicable;
                response.Data = changeOrderAssetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddEditAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add/Edit Asset failed.";
            }
            return response;
        }

        public ApiResponseModel GetCustomerUOMForEmployee(long customerId, Guid? itemCodeId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.Where(p => p.ChangeOrderId == changeOrderId).FirstOrDefault();
                List<SelectListItem> customerUnits = new List<SelectListItem>();
                if (changeOrderRequest.IsRateFromMarkup || changeOrderRequest == null)
                {
                    customerUnits = (from uomcv in db.UOMforCustomerAndVendor
                                     where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                     && uomcv.Status == (int)StatusEnum.Active
                                     && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                     orderby uomcv.CreatedDate
                                     select new SelectListItem()
                                     {
                                         Text = uomcv.UnitOfMeasureName,
                                         Value = uomcv.Id.ToString(),
                                     }).ToList();
                }
                else
                {
                    var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId).CustomerPriceSheetId;
                    customerUnits = (from cpd in db.CustomerPriceSheetDetail
                                     join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                     from uom in aa.DefaultIfEmpty()
                                     where uom.Status == (int)StatusEnum.Active
                                     && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                     //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && cpd.CustomerPriceSheetId == customerPriceSheetid
                                     && cpd.IsDeleted == false && cpd.ItemCodeId == itemCodeId
                                     select new SelectListItem()
                                     {
                                         Text = uom.UnitOfMeasureName,
                                         Value = uom.Id.ToString(),
                                     }).ToList();
                }
                if (customerUnits != null && customerUnits.Count > 0)
                {
                    response.Data = customerUnits;
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetCustomerUOMForEmployee - {ex}");
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetEmployeeRateForChangeOrder(Guid changeOrderId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ProjectEmployeeRateViewModel projectEmployeeRateViewModel;

                string UOMType = string.Empty;
                if (UOMForCustomerAndVendorId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == UOMForCustomerAndVendorId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                Employee user = db.Employee.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == employeeId);
                decimal payRollRate = 0;
                EmployeePayrollSetting userPayroll = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == user.ID);
                if (userPayroll == null)
                    payRollRate = 0;
                else
                    payRollRate = userPayroll.HourlyPayRate.HasValue ? userPayroll.HourlyPayRate.Value : 0;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest.IsRateFromMarkup)   // RawUnit Cost + MarkUP = UnitPrice
                {
                    if (UOMForCustomerAndVendorId != Guid.Empty)
                    {
                        var UOMPayrollType = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == UOMForCustomerAndVendorId).UnitOfMeasureName;
                        if (userPayroll == null)
                            payRollRate = 0;
                        else
                            payRollRate = UOMPayrollType.ToLower().Contains("hourly") ? userPayroll.HourlyPayRate.HasValue ? userPayroll.HourlyPayRate.Value : 0 : userPayroll.DayRatePayRate.HasValue ? userPayroll.DayRatePayRate.Value : 0;
                    }
                    else
                    {
                        payRollRate = 0;
                    }
                    decimal rawUnitCost = payRollRate;
                    decimal finalUnitPrice = 0;
                    decimal unitprice = rawUnitCost * changeOrderRequest.ProfitMarginPercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.TaxRatePercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.OverHeadRatePercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.BondRatePercentage / 100;
                    if (extraMarkup > 0)
                    {
                        decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                        decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                        finalUnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                    }
                    else
                    {
                        finalUnitPrice = rawUnitCost + unitprice;
                    }

                    projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                    {
                        EmployeeId = user.ID,
                        EmployeTitleId = user.EmployeeTitleId,
                        EmployeeName = user.FirstName + ' ' + user.LastName,
                        PayRollRate = payRollRate,
                        Rate = finalUnitPrice,
                        EmployeeItemId = (from u in db.Employee
                                          join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
                                          join i in db.ItemCode on e.EmployeeTitleName equals i.ItemDescription
                                          join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                                          where u.ID == employeeId && i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.ItemCategoryName.ToLower() == "employee"
                                          select i.ItemCodeId).FirstOrDefault(),
                        UOMType = UOMType
                    };
                    response.Data = projectEmployeeRateViewModel;
                    response.Message = $"Get Employee Rate For Change Order success.";
                }
                else
                {
                    CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == changeOrderRequest.CustomerId);
                    if (customerPriceSheet != null)
                    {
                        projectEmployeeRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                        join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                        where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        where 
                                                        //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                        cpd.IsDeleted == false
                                                        && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                        && cpd.ItemCodeId == itemCodeId && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                                        select new ProjectEmployeeRateViewModel()
                                                        {
                                                            EmployeeId = user.ID,
                                                            EmployeTitleId = user.EmployeeTitleId,
                                                            EmployeeName = user.FirstName + ' ' + user.LastName,
                                                            PayRollRate = payRollRate,
                                                            Rate = cpd.Price
                                                        }).FirstOrDefault();
                        if (projectEmployeeRateViewModel == null)
                        {
                            #region Default Price Sheet Rate
                            projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                            {
                                EmployeeId = user.ID,
                                EmployeTitleId = user.EmployeeTitleId,
                                EmployeeName = user.FirstName + ' ' + user.LastName,
                                PayRollRate = payRollRate,
                                Rate = 0,
                                UOMType = UOMType
                            };
                            #endregion
                        }
                        else
                        {
                            if (extraMarkup > 0)
                            {
                                decimal beforeExtraMarkupUnitPrice = projectEmployeeRateViewModel.Rate;
                                decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                projectEmployeeRateViewModel.Rate = projectEmployeeRateViewModel.Rate + afterExtraMarkupUnitPrice;
                            }
                            projectEmployeeRateViewModel.UOMType = UOMType;
                        }
                    }
                    else
                    {
                        #region Default Price Sheet Rate
                        projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                        {
                            EmployeeId = user.ID,
                            EmployeTitleId = user.EmployeeTitleId,
                            EmployeeName = user.FirstName + ' ' + user.LastName,
                            PayRollRate = payRollRate,
                            Rate = 0,
                            UOMType = UOMType
                        };
                        #endregion
                    }
                    response.Data = projectEmployeeRateViewModel;
                    response.Message = $"Get Employee Rate For Change Order success.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetEmployeeRateForChangeOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get EmployeeRate For Change Order failed.";
            }
            return response;
        }

        public ApiResponseModel GetItemRateForChangeOrder(Guid changeOrderId, long vendorId, Guid assignAssetId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal unitPrice = 0, rawUnitCost = 0;
                long customerId = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId).CustomerId;
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                if (assignAsset == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Asset not found.";
                    return response;
                }
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == assignAsset.ItemCodeId && p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                if (itemCode != null && itemCode.IsCustomerRate == true)
                {
                    CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                    if (customerPriceSheet != null)
                    {
                        ItemClassRateViewModel itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                         join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                         where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         where 
                                                                         //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved && 
                                                                         cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                                         && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId && cpd.ItemCodeId == assignAsset.ItemCodeId
                                                                         select new ItemClassRateViewModel()
                                                                         {
                                                                             Rate = cpd.Price
                                                                         }).FirstOrDefault();
                        if (itemClassRateViewModel == null)
                        {
                            unitPrice = 0;
                        }
                        else
                        {
                            unitPrice = itemClassRateViewModel.Rate;
                            DisplyItemPriceDetail itemRawUnitRates = (from pci in db.ItemPriceCostInfo
                                                                      join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                      join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                                                      from uomcv in aa.DefaultIfEmpty()
                                                                      where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.Status == (int)StatusEnum.Active
                                                                      && pci.ItemCodeId == assignAsset.ItemCodeId
                                                                      && pci.VendorId == vendorId
                                                                      && uomcv.Id == UOMForCustomerAndVendorId
                                                                      orderby uomcv.UnitOfMeasureName
                                                                      select new DisplyItemPriceDetail
                                                                      {
                                                                          UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                          Price = pci.Price,
                                                                          UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                                      }).FirstOrDefault();
                            if (itemRawUnitRates != null)
                            {
                                rawUnitCost = itemRawUnitRates.Price;
                            }
                        }
                    }
                    else
                    {
                        unitPrice = 0;
                    }
                }
                else
                {
                    DisplyItemPriceDetail itemRawUnitRates = (from pci in db.ItemPriceCostInfo
                                                              join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                              join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                                              from uomcv in aa.DefaultIfEmpty()
                                                              where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              && ic.Status == (int)StatusEnum.Active
                                                              && pci.ItemCodeId == assignAsset.ItemCodeId
                                                              && pci.VendorId == vendorId
                                                              && uomcv.Id == UOMForCustomerAndVendorId
                                                              orderby uomcv.UnitOfMeasureName
                                                              select new DisplyItemPriceDetail
                                                              {
                                                                  UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                  Price = pci.Price,
                                                                  UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                              }).FirstOrDefault();
                    if (itemRawUnitRates == null)
                    {
                        rawUnitCost = 0;
                    }
                    else
                    {
                        rawUnitCost = itemRawUnitRates.Price;
                    }
                }
                response.Data = new ProjectItemRateResponse { RawUnitCost = rawUnitCost, UnitPrice = unitPrice };
                response.Message = $"GetItemRateForChangeOrder success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetItemRateForChangeOrder - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemRateForChangeOrder failed.";
            }
            return response;
        }

        public ApiResponseModel GetUnitPriceForItem(Guid changeOrderId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            ProjectQuoteUOMTypeModel pqUOMTypeModel = new ProjectQuoteUOMTypeModel();

            try
            {
                string UOMType = string.Empty;
                if (customerUOMId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == customerUOMId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                long customerId = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId).CustomerId;
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ItemCodeId == itemId);

                if (itemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Item Code record not found.";
                    return response;
                }

                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"No Change Order found.";
                    return response;
                }
                if (changeOrderRequest.IsRateFromMarkup)   // Is MarkUp Selected
                {
                    decimal rawUnitCost = (from ic in db.ItemCode
                                           join ipi in db.ItemPriceCostInfo on ic.ItemCodeId equals ipi.ItemCodeId
                                           where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 && ic.Status == (int)StatusEnum.Active
                                                 && ipi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 && ipi.VendorId == vendorId && ipi.ItemCodeId == itemId && ipi.UOMforCustomerAndVendorId == vendorUOMId
                                           select ipi.Price).FirstOrDefault();
                    decimal unitprice = rawUnitCost * changeOrderRequest.ProfitMarginPercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.TaxRatePercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.OverHeadRatePercentage / 100;
                    unitprice += rawUnitCost * changeOrderRequest.BondRatePercentage / 100;
                    if (extraMarkup > 0)
                    {
                        decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                        decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                        pqUOMTypeModel.UnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                    }
                    else
                    {
                        pqUOMTypeModel.UnitPrice = rawUnitCost + unitprice;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                    }
                    response.Message = "GetUnitPriceForItem Success.";
                }
                else
                {
                    if (itemCode.IsCustomerRate)  // Is Customer PriceSheet Selected
                    {
                        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                        if (customerPriceSheet != null)
                        {
                            decimal unitPrice = (from cpd in db.CustomerPriceSheetDetail
                                                 join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                 where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 where 
                                                 //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved && 
                                                 cpd.IsDeleted == false
                                                 && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                 && cpd.ItemCodeId == itemCode.ItemCodeId && cpd.UOMForCustomerAndVendorId == customerUOMId
                                                 select
                                                           cpd.Price
                                                       ).FirstOrDefault();
                            if (extraMarkup > 0)
                            {
                                decimal beforeExtraMarkupUnitPrice = unitPrice;
                                decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                pqUOMTypeModel.UnitPrice = unitPrice + afterExtraMarkupUnitPrice;
                                pqUOMTypeModel.UOMType = UOMType;

                                response.Data = pqUOMTypeModel;
                            }
                            else
                            {
                                pqUOMTypeModel.UnitPrice = unitPrice;
                                pqUOMTypeModel.UOMType = UOMType;

                                response.Data = pqUOMTypeModel;
                            }
                            response.Message = "GetUnitPriceForItem Success.";
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = 0;
                            pqUOMTypeModel.UOMType = UOMType;

                            response.Data = pqUOMTypeModel;
                            response.Message = "GetUnitPriceForItem Success.";
                        }
                    }
                    else
                    {
                        pqUOMTypeModel.UnitPrice = 0;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                        response.Message = "GetUnitPriceForItem Success.";
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetUnitPriceForItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                pqUOMTypeModel.UnitPrice = 0;
                pqUOMTypeModel.UOMType = string.Empty;
                response.Data = pqUOMTypeModel;
            }
            return response;
        }

        public ApiResponseModel GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectAssetDetailViewModel model = new ProjectAssetDetailViewModel();
                decimal rawUnitCost = db.AssignAsset.Where(p => p.Id == assignAssetId && p.IsDeleted == false).Select(p => p.Cost).FirstOrDefault();
                Guid itemcodeId = db.AssignAsset.Where(p => p.Id == assignAssetId && p.IsDeleted == false).Select(p => p.ItemCodeId).FirstOrDefault();
                var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId).CustomerPriceSheetId;
                model.ListOfCustomerUOM = (from cpd in db.CustomerPriceSheetDetail
                                           join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                           from uom in aa.DefaultIfEmpty()
                                           where uom.Status == (int)StatusEnum.Active
                                               && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                               //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                && cpd.IsDeleted == false && cpd.ItemCodeId == itemcodeId
                                           select new SelectListItem()
                                           {
                                               Text = uom.UnitOfMeasureName,
                                               Value = uom.Id.ToString(),
                                           }).ToList();

                model.RawUnitCost = rawUnitCost;
                response.Data = model;
                response.Message = "GetRawUnitCostForAsset Success.";

            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetRawUnitCostForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = 0;
            }
            return response;
        }

        public ApiResponseModel GetUnitPriceForAsset(Guid changeOrderId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            ProjectQuoteUOMTypeModel pqUOMTypeModel = new ProjectQuoteUOMTypeModel();
            string UOMType = string.Empty;

            try
            {
                if (customerUOMId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == customerUOMId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                long customerId = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId).CustomerId;
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                if (assignAsset == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Asset not found.";
                    pqUOMTypeModel.UnitPrice = 0;
                    pqUOMTypeModel.UOMType = UOMType;
                    response.Data = pqUOMTypeModel;
                    return response;
                }
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == assignAsset.ItemCodeId && p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                if (itemCode != null)
                {
                    ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                    if (changeOrderRequest == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = $"No Change Order Request found.";
                        pqUOMTypeModel.UnitPrice = 0;
                        pqUOMTypeModel.UOMType = UOMType;
                        response.Data = pqUOMTypeModel;
                        return response;
                    }

                    if (changeOrderRequest.IsRateFromMarkup)   // Is MarkUp Selected
                    {
                        decimal rawUnitCost = assignAsset.Cost;
                        decimal unitprice = rawUnitCost * changeOrderRequest.ProfitMarginPercentage / 100;
                        unitprice += rawUnitCost * changeOrderRequest.TaxRatePercentage / 100;
                        unitprice += rawUnitCost * changeOrderRequest.OverHeadRatePercentage / 100;
                        unitprice += rawUnitCost * changeOrderRequest.BondRatePercentage / 100;

                        if (extraMarkup > 0)
                        {
                            decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                            decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                            pqUOMTypeModel.UnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = rawUnitCost + unitprice;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                    }
                    else
                    {
                        if (itemCode.IsCustomerRate)  // Is Customer PriceSheet Selected
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                            if (customerPriceSheet == null)
                            {
                                pqUOMTypeModel.UnitPrice = 0;
                                pqUOMTypeModel.UOMType = UOMType;
                                response.Data = pqUOMTypeModel;
                            }
                            else
                            {
                                decimal unitPrice = (from cpd in db.CustomerPriceSheetDetail
                                                     join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                     where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     where 
                                                     //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                     cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                     && cpd.UOMForCustomerAndVendorId == customerUOMId && cpd.ItemCodeId == assignAsset.ItemCodeId
                                                     select
                                                         cpd.Price
                                                               ).FirstOrDefault();
                                if (extraMarkup > 0)
                                {
                                    decimal beforeExtraMarkupUnitPrice = unitPrice;
                                    decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                    pqUOMTypeModel.UnitPrice = unitPrice + afterExtraMarkupUnitPrice;
                                    pqUOMTypeModel.UOMType = UOMType;
                                    response.Data = pqUOMTypeModel;
                                }
                                else
                                {
                                    pqUOMTypeModel.UnitPrice = unitPrice;
                                    pqUOMTypeModel.UOMType = UOMType;
                                    response.Data = pqUOMTypeModel;
                                }
                            }
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = 0;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                    }
                }
                else
                {
                    pqUOMTypeModel.UnitPrice = 0;
                    pqUOMTypeModel.UOMType = UOMType;
                    response.Data = pqUOMTypeModel;
                }
                response.Message = $"Get UnitPrice For Asset success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetUnitPriceForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get UnitPrice For Asset failed.";
                pqUOMTypeModel.UnitPrice = 0;
                pqUOMTypeModel.UOMType = UOMType;
                response.Data = pqUOMTypeModel;
            }
            return response;
        }

        public List<SelectListItem> GetVendorUnits(long vendorId)
        {
            try
            {
                List<SelectListItem> vendorUnits = (from uomcv in db.UOMforCustomerAndVendor
                                                    where uomcv.Status == (int)StatusEnum.Active
                                                   && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                   && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                   && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                    orderby uomcv.CreatedDate
                                                    select new SelectListItem()
                                                    {
                                                        Text = uomcv.UnitOfMeasureName,
                                                        Value = uomcv.Id.ToString(),
                                                    }).ToList();
                if (vendorUnits != null && vendorUnits.Count > 0)
                {
                    return vendorUnits;
                }
                else
                {
                    return new List<SelectListItem>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetVendorUnits - {ex}");
                return new List<SelectListItem>();
            }
        }
        public ApiResponseModel GetCustomerUOM(long customerId, Guid? itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId).CustomerPriceSheetId;
                List<SelectListItem> customerUnits = (from cpd in db.CustomerPriceSheetDetail
                                                      join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                      from uom in aa.DefaultIfEmpty()
                                                      where uom.Status == (int)StatusEnum.Active
                                                      && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                      //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                      && cpd.IsDeleted == false && cpd.ItemCodeId == itemCodeId
                                                      select new SelectListItem()
                                                      {
                                                          Text = uom.UnitOfMeasureName,
                                                          Value = uom.Id.ToString(),
                                                      }).ToList();
                if (customerUnits != null && customerUnits.Count > 0)
                {
                    response.Data = customerUnits;
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetCustomerUOM - {ex}");
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ChangeOrderRequestViewModel AddChangeOrderRequest()
        {
            try
            {
                ChangeOrderRequestViewModel changeOrderRequestViewModel = new ChangeOrderRequestViewModel();
                changeOrderRequestViewModel.ListOfCustomer = (from cst in db.Customer
                                                              where cst.Status == (int)StatusEnum.Active
                                                              orderby cst.CustomerName
                                                              select new SelectListItem()
                                                              {
                                                                  Text = cst.CustomerName,
                                                                  Value = cst.CustomerId.ToString(),
                                                              }).ToList();
                changeOrderRequestViewModel.ListOfProject = (from p in db.Project
                                                             where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                             orderby p.ProjectName
                                                             select new ProjectSelectList()
                                                             {
                                                                 Text = p.ProjectName,
                                                                 Value = p.ProjectId.ToString(),
                                                                 CustomerId = Convert.ToString(p.CustomerId)
                                                             }).ToList();
                changeOrderRequestViewModel.ListOfCustomer.Insert(0, new SelectListItem { Text = "+ Add New Customer", Value = "-1" });
                changeOrderRequestViewModel.ListOfState = (from r in db.StateMaster
                                                           where r.Status == (int)StatusEnum.Active
                                                           orderby r.StateName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = r.StateName,
                                                               Value = r.StateId.ToString(),
                                                           }).ToList();
                changeOrderRequestViewModel.ListOfSupervisor = (from u in db.Employee
                                                                join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                                                where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                                                orderby u.FirstName + ' ' + u.LastName ascending
                                                                select new SelectListItem()
                                                                {
                                                                    Text = u.FirstName + ' ' + u.LastName,
                                                                    Value = u.ID.ToString(),
                                                                }).ToList();
                changeOrderRequestViewModel.ListOfEmployeeTitle = (from cst in db.EmployeeTitle
                                                                   join usr in db.Employee on cst.EmployeeTitleId equals usr.EmployeeTitleId
                                                                   where usr.Status == (int)StatusEnum.Active
                                                                   where cst.Status == (int)StatusEnum.Active
                                                                   orderby cst.EmployeeTitleName
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = cst.EmployeeTitleName,
                                                                       Value = cst.EmployeeTitleId.ToString(),
                                                                   }).OrderBy(p => p.Text).Distinct().ToList();
                changeOrderRequestViewModel.ListOfJobClassType = (from jct in db.JobClassType
                                                                  where jct.Status == (int)StatusEnum.Active
                                                                  orderby jct.JobClassTypeName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = jct.JobClassTypeName,
                                                                      Value = jct.JobClassTypeId.ToString(),
                                                                  }).ToList();
                changeOrderRequestViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                    where bl.Status == (int)StatusEnum.Active
                                                                    orderby bl.BranchLocationName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = bl.BranchLocationName,
                                                                        Value = bl.BranchId.ToString(),
                                                                    }).ToList();
                changeOrderRequestViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                                    where ctm.Status == (int)StatusEnum.Active
                                                                    orderby ctm.CustomTaxName
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = ctm.CustomTaxName,
                                                                        Value = ctm.Id.ToString()
                                                                    }).ToList();


                return changeOrderRequestViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo AddChangeOrderRequest - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveChangeOrderRequest(ChangeOrderRequestViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    //string actionForHistory = "";
                    string savemsg = "";
                    ChangeOrderRequest changeOrderRequest;
                    if (request.ChangeOrderId != Guid.Empty)//Update
                    {
                        changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.ChangeOrderId);
                        changeOrderRequest.UpdatedBy = request.UpdatedBy;
                        changeOrderRequest.UpdatedDate = request.UpdatedDate;
                        db.Entry(changeOrderRequest).State = EntityState.Modified;
                        //actionForHistory = CommonString.Edited;
                        savemsg = "updated";
                    }
                    else //Insert
                    {
                        changeOrderRequest = new ChangeOrderRequest
                        {
                            ChangeOrderId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            CustomerApprovedSatus = (int)ApprovedStatusEnum.Pending
                        };
                        db.ChangeOrderRequest.Add(changeOrderRequest);
                        //actionForHistory = CommonString.Added;
                        savemsg = "created";
                    }
                    string TaxApplicable = db.JobClassType.Where(p => p.JobClassTypeId == request.JobClassTypeId).Select(p => p.TaxApplicable).FirstOrDefault();
                    changeOrderRequest.ProjectId = request.ProjectId;
                    changeOrderRequest.ChangeOrderNumber = request.ChangeOrderNumber;
                    changeOrderRequest.ChangeOrderName = request.ChangeOrderName;
                    changeOrderRequest.CustomerId = request.CustomerId;
                    changeOrderRequest.CustomerName = request.CustomerName;
                    changeOrderRequest.LeaseLocationId = request.LeaseLocationId;
                    changeOrderRequest.EmailId = request.EmailId;
                    changeOrderRequest.Phone = request.Phone;
                    changeOrderRequest.AepartmentNoOrSiteNo = request.AepartmentNoOrSiteNo;
                    changeOrderRequest.Fax = request.Fax;
                    changeOrderRequest.StreetAddress = request.StreetAddress;
                    changeOrderRequest.StateId = request.StateId;
                    changeOrderRequest.CountyId = request.CountyId;
                    changeOrderRequest.CityId = request.CityId;
                    changeOrderRequest.Zip = request.Zip;
                    changeOrderRequest.StartDate = request.StartDate;
                    changeOrderRequest.TargetCompleteDate = request.TargetCompleteDate;
                    changeOrderRequest.ProfitMarginPercentage = request.ProfitMarginPercentage;
                    changeOrderRequest.TaxRatePercentage = request.TaxRatePercentage;
                    changeOrderRequest.OverHeadRatePercentage = request.OverHeadRatePercentage;
                    changeOrderRequest.BondRatePercentage = request.BondRatePercentage;
                    changeOrderRequest.CustomerForemanId = request.CustomerForemanId;
                    changeOrderRequest.ContactFaxNumber = request.ContactFaxNumber;
                    changeOrderRequest.ContactPhoneNumber = request.ContactPhoneNumber;
                    changeOrderRequest.ContactEmailId = request.ContactEmailId;
                    changeOrderRequest.IsRateFromMarkup = request.IsRateFromMarkup;
                    changeOrderRequest.TotalRawUnitCost = request.TotalRawUnitCost;
                    changeOrderRequest.TotalPriceToCustomer = request.TotalPriceToCustomer;
                    changeOrderRequest.CustomerQuoteApproverName = request.CustomerQuoteApproverName;
                    changeOrderRequest.JobClassTypeId = request.JobClassTypeId;
                    changeOrderRequest.BranchLocationId = request.BranchLocationId;
                    changeOrderRequest.CustomerSalesTaxTypeId = request.CustomerSalesTaxTypeId;
                    changeOrderRequest.CustomTaxRatesId = request.CustomTaxRatesId;
                    changeOrderRequest.TaxPercentage = request.TaxPercentage;
                    changeOrderRequest.TaxApplicable = TaxApplicable;
                    changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    changeOrderRequest.ApprovedBy = request.ApprovedBy;
                    changeOrderRequest.RejectReason = request.RejectReason;
                    changeOrderRequest.CustomerReceiveDate = request.CustomerReceiveDate;
                    changeOrderRequest.CustomerRejectReason = request.CustomerRejectReason;
                    db.SaveChanges();

                    //#region Update Customer  FaxNumber
                    //Customer Customer = db.Customer.FirstOrDefault(p => p.CustomerId == changeOrderRequest.CustomerId);
                    //if (Customer != null)
                    //{
                    //    Customer.FaxNumber = request.Fax;
                    //    db.Entry(Customer).State = EntityState.Modified;
                    //}
                    //#endregion

                    //#region Update CustomerForeman FaxNumber 
                    //CustomerForeman CustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == changeOrderRequest.CustomerForemanId);
                    //if (CustomerForeman != null)
                    //{
                    //    CustomerForeman.FaxNumber = request.ContactPersonFaxNumber;
                    //    db.Entry(Customer).State = EntityState.Modified;
                    //}
                    //#endregion

                    if (request.ChangeOrderId != Guid.Empty)
                    {
                        #region Remove Old Detail Table Entry
                        List<ChangeOrderEmployeeMapping> oldChangeOrderEmployeeMapping = db.ChangeOrderEmployeeMapping.Where(p => p.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId).ToList();
                        if (oldChangeOrderEmployeeMapping != null && oldChangeOrderEmployeeMapping.Count > 0)
                        {
                            db.ChangeOrderEmployeeMapping.RemoveRange(oldChangeOrderEmployeeMapping);
                        }
                        List<ChangeOrderSupervisorMapping> oldChangeOrderSupervisorMappingList = db.ChangeOrderSupervisorMapping.Where(p => p.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId).ToList();
                        if (oldChangeOrderSupervisorMappingList != null && oldChangeOrderSupervisorMappingList.Count > 0)
                        {
                            db.ChangeOrderSupervisorMapping.RemoveRange(oldChangeOrderSupervisorMappingList);
                        }
                        #endregion

                        List<ChangeOrderEmployeeMapping> ChangeOrderEmployeeMappings = request.ChangeOrderRequestEmployeeMappingViewModels.Select(p => new ChangeOrderEmployeeMapping
                        {
                            Id = Guid.NewGuid(),
                            ChangeOrderRequestId = changeOrderRequest.ChangeOrderId,
                            EmployeeId = p.EmployeeId,
                            IsUsed = p.IsUsed,
                            CreatedDate = request.UpdatedDate,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (ChangeOrderEmployeeMappings != null && ChangeOrderEmployeeMappings.Count > 0)
                        {
                            db.ChangeOrderEmployeeMapping.AddRange(ChangeOrderEmployeeMappings);
                        }
                        List<ChangeOrderSupervisorMapping> newChangeOrderSupervisorMapping = request.SupervisorIds.Select(p => new ChangeOrderSupervisorMapping
                        {
                            Id = Guid.NewGuid(),
                            ChangeOrderRequestId = changeOrderRequest.ChangeOrderId,
                            SupervisorId = p,
                            CreatedDate = request.UpdatedDate,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (newChangeOrderSupervisorMapping != null && newChangeOrderSupervisorMapping.Count > 0)
                        {
                            db.ChangeOrderSupervisorMapping.AddRange(newChangeOrderSupervisorMapping);
                        }
                    }
                    if (request.ChangeOrderId == Guid.Empty) // Do Not Remove This
                    {
                        #region Insert In Detail Table 
                        ChangeOrderEmployeeMapping ChangeOrderEmployeeMapping;
                        foreach (ChangeOrderEmployeeMappingViewModel employeeId in request.ChangeOrderRequestEmployeeMappingViewModels)
                        {
                            ChangeOrderEmployeeMapping = new ChangeOrderEmployeeMapping
                            {
                                Id = Guid.NewGuid(),
                                ChangeOrderRequestId = changeOrderRequest.ChangeOrderId,
                                EmployeeId = employeeId.EmployeeId,
                                IsUsed = employeeId.IsUsed,
                                CreatedDate = request.CreatedDate
                            };
                            db.ChangeOrderEmployeeMapping.Add(ChangeOrderEmployeeMapping);
                        }
                        #endregion

                        #region Insert In ChangeOrderSupervisorMapping
                        List<ChangeOrderSupervisorMapping> ChangeOrderSupervisorMapping = request.SupervisorIds.Select(p => new ChangeOrderSupervisorMapping
                        {
                            Id = Guid.NewGuid(),
                            ChangeOrderRequestId = changeOrderRequest.ChangeOrderId,
                            SupervisorId = p,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        if (ChangeOrderSupervisorMapping != null && ChangeOrderSupervisorMapping.Count > 0)
                        {
                            db.ChangeOrderSupervisorMapping.AddRange(ChangeOrderSupervisorMapping);
                        }
                        #endregion
                    }
                    #region Manage History Table - Inserting Record
                    //ProjectHistory projectHistory = new ProjectHistory()
                    //{
                    //    ProjectHistoryId = Guid.NewGuid(),
                    //    ProjectId = project.ProjectId,
                    //    EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                    //    Action = actionForHistory,
                    //    ChangesMadeBy = changesMadeBy,
                    //    Notes = "",
                    //};
                    //db.ProjectHistory.Add(projectHistory);
                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Change Order Request successfully {savemsg}.";
                    response.Data = changeOrderRequest.ChangeOrderId;

                    _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ChangeOrdersApproval, changeOrderRequest.ChangeOrderId.ToString(), request.UpdatedBy.HasValue ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ChangeOrderId == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ChangeOrderRequestRepo SaveChangeOrderRequest - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Change Order Request {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo SaveChangeOrderRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Change Order Request {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetChangeOrderRequests(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ChangeOrderRequestListViewModelData changeOrderListViewModelData = new ChangeOrderRequestListViewModelData();
                IQueryable<ChangeOrderRequestListViewModel> changeOrderListViewModel = (from p in db.ChangeOrderRequest
                                                                                        join pr in db.Project on p.ProjectId equals pr.ProjectId
                                                                                        join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                                                                        from cr in aa.DefaultIfEmpty()
                                                                                            //where p.ApprovedStatus != (int)ApprovedStatusEnum.Approved
                                                                                        orderby p.CreatedDate descending
                                                                                        select new ChangeOrderRequestListViewModel()
                                                                                        {
                                                                                            ChangeOrderId = p.ChangeOrderId,
                                                                                            ChangeOrderName = p.ChangeOrderName,
                                                                                            ProjectId = pr.ProjectId,
                                                                                            ProjectName = pr.ProjectName,
                                                                                            CustomerName = p.CustomerName,
                                                                                            ContactPersonName = cr.FirstName.Trim() + ' ' + cr.LastName.Trim(),
                                                                                            ApprovedStatus = p.ApprovedStatus,
                                                                                            ApprovedBy = p.ApprovedBy,
                                                                                            RejectReason = p.RejectReason,
                                                                                            CustomerReceivedDate = p.CustomerReceiveDate,
                                                                                            CustomerApprovedStatus = p.CustomerApprovedSatus,
                                                                                            CustomerRejectReason = p.CustomerRejectReason,
                                                                                            CustomerQuoteApproverName = p.CustomerQuoteApproverName,
                                                                                            CreatedDate = p.CreatedDate,
                                                                                            TotalCost = p.TotalRawUnitCost,
                                                                                            TotalQuote = p.TotalPriceToCustomer,
                                                                                            ProjectType = p.IsRateFromMarkup == true ? "Markup" : "Customer Price Sheet",
                                                                                            InvoiceType = p.ChangeOrderInvoiceType == 1 ? "Bid Class" : "Bid Item"
                                                                                        });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    changeOrderListViewModel = changeOrderListViewModel.ToList().AsQueryable().Where(e => (e.ChangeOrderName != null && e.ChangeOrderName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.CustomerName != null && e.CustomerName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.ProjectName != null && e.ProjectName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.InvoiceType != null && e.InvoiceType.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.ContactPersonName != null && e.ContactPersonName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                e.TotalCost.ToString().Contains(searchRequest.searchText) ||
                                                e.TotalQuote.ToString().Contains(searchRequest.searchText) ||
                                                (e.ProjectType != null && e.ProjectType.ToLower().Contains(searchRequest.searchText.ToLower()))
                                                );
                }
                changeOrderListViewModel = changeOrderListViewModel.ApplyFiltering(searchRequest.request.Filters);
                changeOrderListViewModelData.Total = changeOrderListViewModel.Count();
                changeOrderListViewModel = changeOrderListViewModel.ApplySorting(searchRequest.request.Sorts);
                changeOrderListViewModel = changeOrderListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                changeOrderListViewModelData.Data = changeOrderListViewModel.ToList();
                response.Data = changeOrderListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetChangeOrderRequests - {ex}");
                return null;
            }
        }

        public ApiResponseModel UpdateChangeOrderRequestStatus(ChangeOrderRequestDetailViewModel request, Guid updatedBy, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.ChangeOrderId);
                    if (changeOrderRequest != null)
                    {
                        #region Save AS Template 
                        if (request.SaveAsTemplate == "Yes")
                        {
                            ChangeOrderTaskTemplate ChangeOrderTaskTemplate = db.ChangeOrderTaskTemplate.FirstOrDefault(p => p.TemplateName == request.TemplateName);
                            if (ChangeOrderTaskTemplate != null)
                            {
                                ChangeOrderTaskTemplate.ChangeOrderId = request.ChangeOrderId;
                                ChangeOrderTaskTemplate.TemplateName = request.TemplateName;
                                db.Entry(ChangeOrderTaskTemplate).State = EntityState.Modified;
                            }
                            else
                            {
                                ChangeOrderTaskTemplate = new ChangeOrderTaskTemplate
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderId = changeOrderRequest.ChangeOrderId,
                                    TemplateName = request.TemplateName
                                };
                                db.ChangeOrderTaskTemplate.Add(ChangeOrderTaskTemplate);
                            }
                        }
                        #endregion

                        #region Copy Template Change Order Request Data To Current Change Order Request
                        decimal totalMarkupPer = 0;
                        totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                        if (request.TemplateChangeOrderId != Guid.Empty)
                        {
                            #region Remove Delete Table Data 

                            List<ChangeOrderEmployeeDetail> oldChangeOrderEmployeeDetail = (from ed in db.ChangeOrderEmployeeDetail
                                                                                            where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                            select ed).ToList();
                            if (oldChangeOrderEmployeeDetail != null && oldChangeOrderEmployeeDetail.Count > 0)
                            {
                                db.ChangeOrderEmployeeDetail.RemoveRange(oldChangeOrderEmployeeDetail);
                                db.SaveChanges();
                            }
                            List<ChangeOrderFleetDetail> oldChangeOrderFleetDetail = (from ed in db.ChangeOrderFleetDetail
                                                                                      where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                      select ed).ToList();
                            if (oldChangeOrderFleetDetail != null && oldChangeOrderFleetDetail.Count > 0)
                            {
                                db.ChangeOrderFleetDetail.RemoveRange(oldChangeOrderFleetDetail);
                            }
                            List<ChangeOrderEquipmentDetail> oldChangeOrderEquipmentDetail = (from ed in db.ChangeOrderEquipmentDetail
                                                                                              where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                              select ed).ToList();
                            if (oldChangeOrderEquipmentDetail != null && oldChangeOrderEquipmentDetail.Count > 0)
                            {
                                db.ChangeOrderEquipmentDetail.RemoveRange(oldChangeOrderEquipmentDetail);
                                db.SaveChanges();
                            }
                            List<ChangeOrderHaulDetail> oldChangeOrderHaulDetail = (from ed in db.ChangeOrderHaulDetail
                                                                                    where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                    select ed).ToList();
                            if (oldChangeOrderHaulDetail != null && oldChangeOrderHaulDetail.Count > 0)
                            {
                                db.ChangeOrderHaulDetail.RemoveRange(oldChangeOrderHaulDetail);
                                db.SaveChanges();
                            }
                            List<ChangeOrderServiceDetail> oldChangeOrderServiceDetail = (from ed in db.ChangeOrderServiceDetail
                                                                                          where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                          select ed).ToList();
                            if (oldChangeOrderServiceDetail != null && oldChangeOrderServiceDetail.Count > 0)
                            {
                                db.ChangeOrderServiceDetail.RemoveRange(oldChangeOrderServiceDetail);
                                db.SaveChanges();
                            }
                            List<ChangeOrderMaterialDetail> oldChangeOrderMaterialDetail = (from ed in db.ChangeOrderMaterialDetail
                                                                                            where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                            select ed).ToList();
                            if (oldChangeOrderMaterialDetail != null && oldChangeOrderMaterialDetail.Count > 0)
                            {
                                db.ChangeOrderMaterialDetail.RemoveRange(oldChangeOrderMaterialDetail);
                                db.SaveChanges();
                            }

                            List<ChangeOrderAssetDetail> oldChangeOrderAssetDetail = (from ed in db.ChangeOrderAssetDetail
                                                                                      where ed.ChangeOrderRequestId == request.ChangeOrderId
                                                                                      select ed).ToList();
                            if (oldChangeOrderAssetDetail != null && oldChangeOrderAssetDetail.Count > 0)
                            {
                                db.ChangeOrderAssetDetail.RemoveRange(oldChangeOrderAssetDetail);
                                db.SaveChanges();
                            }

                            #region Remove Old ChangeOrderBidItemDetail
                            List<ChangeOrderBidItemDetail> oldChangeOrderBidItemDetail = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId).ToList();
                            if (oldChangeOrderBidItemDetail != null && oldChangeOrderBidItemDetail.Count > 0)
                            {
                                db.ChangeOrderBidItemDetail.RemoveRange(oldChangeOrderBidItemDetail);
                                db.SaveChanges();
                            }
                            #endregion

                            #endregion

                            foreach (ChangeOrderRequestBidItemListViewModel item in request.changeOrderRequestBidItemListViewModels)
                            {
                                #region Insert In Detail Table
                                ChangeOrderBidItemDetail ChangeOrderTask = new ChangeOrderBidItemDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    BidClassId = item.BidClassId,
                                    BidItemId = item.BidItemId,
                                    BidItemQty = item.BidItemQty,
                                    RawUnitCost = item.RawUnitCost,
                                    UnitPrice = item.UnitPrice,
                                    TotalPrice = item.BidItemQty * item.UnitPrice
                                };
                                db.ChangeOrderBidItemDetail.Add(ChangeOrderTask);
                                db.SaveChanges();
                                List<ChangeOrderEmployeeDetail> ChangeOrderEmployeeDetails = db.ChangeOrderEmployeeDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderEmployeeDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    EmployeeTitleId = p.EmployeeTitleId,
                                    EmployeeId = p.EmployeeId,
                                    PerDiemSettingId = p.PerDiemSettingId,
                                    ItemCodeId = p.ItemCodeId,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    Hours = p.Hours,
                                    RawUnitCost = p.RawUnitCost,
                                    AdditionalCost = p.AdditionalCost,
                                    TotalCost = p.TotalCost,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    SubTotal = p.SubTotal,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    TotalPrice = p.TotalPrice,
                                }).ToList();
                                if (ChangeOrderEmployeeDetails != null && ChangeOrderEmployeeDetails.Count > 0)
                                {
                                    db.ChangeOrderEmployeeDetail.AddRange(ChangeOrderEmployeeDetails);
                                }

                                List<ChangeOrderFleetDetail> ChangeOrderFleetDetails = db.ChangeOrderFleetDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderFleetDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    VendorId = p.VendorId,
                                    //ItemCodeId = p.ItemCodeId,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    ItemCodeId = p.ItemCodeId,
                                    SubTotal = p.SubTotal,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AssignAssetId = p.AssignAssetId,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId
                                }).ToList();
                                if (ChangeOrderFleetDetails != null && ChangeOrderFleetDetails.Count > 0)
                                {
                                    db.ChangeOrderFleetDetail.AddRange(ChangeOrderFleetDetails);
                                    db.SaveChanges();
                                }
                                List<ChangeOrderEquipmentDetail> ChangeOrderEquipmentDetails = db.ChangeOrderEquipmentDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderEquipmentDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (ChangeOrderEquipmentDetails != null && ChangeOrderEquipmentDetails.Count > 0)
                                {
                                    db.ChangeOrderEquipmentDetail.AddRange(ChangeOrderEquipmentDetails);
                                    db.SaveChanges();
                                }
                                List<ChangeOrderHaulDetail> ChangeOrderHaulsDetails = db.ChangeOrderHaulDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderHaulDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (ChangeOrderHaulsDetails != null && ChangeOrderHaulsDetails.Count > 0)
                                {
                                    db.ChangeOrderHaulDetail.AddRange(ChangeOrderHaulsDetails);
                                    db.SaveChanges();
                                }
                                List<ChangeOrderServiceDetail> ChangeOrderServiceDetails = db.ChangeOrderServiceDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderServiceDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (ChangeOrderServiceDetails != null && ChangeOrderServiceDetails.Count > 0)
                                {
                                    db.ChangeOrderServiceDetail.AddRange(ChangeOrderServiceDetails);
                                    db.SaveChanges();
                                }
                                List<ChangeOrderMaterialDetail> ChangeOrderMaterialDetails = db.ChangeOrderMaterialDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderMaterialDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (ChangeOrderMaterialDetails != null && ChangeOrderMaterialDetails.Count > 0)
                                {
                                    db.ChangeOrderMaterialDetail.AddRange(ChangeOrderMaterialDetails);
                                    db.SaveChanges();
                                }

                                List<ChangeOrderAssetDetail> ChangeOrderAssetDetails = db.ChangeOrderAssetDetail.Where(p => p.ChangeOrderBidItemDetailId == item.Id).Select(p => new ChangeOrderAssetDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ChangeOrderRequestId = request.ChangeOrderId,
                                    TabType = p.TabType,
                                    ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                                    AssignAssetId = p.AssignAssetId,
                                    VendorQty = p.VendorQty,
                                    RawUnitCost = p.RawUnitCost,
                                    TotalCost = p.TotalCost,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    Qty = p.Qty,
                                    UnitPrice = p.UnitPrice,
                                    ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                                    SubTotal = p.SubTotal,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    TotalPrice = p.TotalPrice
                                }).ToList();
                                if (ChangeOrderAssetDetails != null && ChangeOrderAssetDetails.Count > 0)
                                {
                                    db.ChangeOrderAssetDetail.AddRange(ChangeOrderAssetDetails);
                                    db.SaveChanges();
                                }

                                #endregion

                                #region Update Main Change Order Request TotalRawUnitCost and TotalPriceToCustomer

                                ChangeOrderRequest updateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.ChangeOrderId);
                                if (updateChangeOrder != null)
                                {
                                    updateChangeOrder.TotalRawUnitCost = request.TotalRawUnitCost;
                                    updateChangeOrder.TotalPriceToCustomer = request.TotalPriceToCustomer;
                                    db.Entry(updateChangeOrder).State = EntityState.Modified;
                                }
                                db.SaveChanges();
                                #endregion
                            }
                        }

                        #endregion

                        ////if (request.IsSaveAsDraft)
                        ////{
                        ////    changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                        ////}
                        ////else
                        ////{
                        ////    changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        ////}

                        var changeOrderBidItems = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId).Count();

                        if (request.IsSaveAsDraft || changeOrderBidItems == 0)
                        {
                            changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                        }
                        else
                        {
                            changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        }

                        changeOrderRequest.UpdatedBy = updatedBy;
                        changeOrderRequest.UpdatedDate = DateTime.UtcNow;
                        db.Entry(changeOrderRequest).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = "Change Order Request Updated Successfully.";
                        transaction.Commit();

                        if (!request.IsSaveAsDraft || changeOrderBidItems > 0)
                        {
                            _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ChangeOrdersApproval, changeOrderRequest.ChangeOrderId.ToString(), updatedBy, changesMadeBy, request.ChangeOrderId == Guid.Empty ? false : true);
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ChangeOrderRequestRepo UpdateChangeOrderRequestStatus - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Change Order Request update failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo UpdateChangeOrderRequestStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Change Order Request update failed.";
            }
            return response;
        }

        public ApiResponseModel GetChangeOrderRequest(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderRequestViewModel changeOrderRequestViewModel = (from e in db.ChangeOrderRequest
                                                                           where e.ChangeOrderId == changeOrderId
                                                                           select new ChangeOrderRequestViewModel()
                                                                           {
                                                                               ChangeOrderId = e.ChangeOrderId,
                                                                               CreatedBy = e.CreatedBy,
                                                                               CreatedDate = e.CreatedDate,
                                                                               CustomerApprovedSatus = e.CustomerApprovedSatus,
                                                                               UpdatedBy = e.UpdatedBy,
                                                                               UpdatedDate = e.UpdatedDate,
                                                                               ProjectId = e.ProjectId,
                                                                               ChangeOrderNumber = e.ChangeOrderNumber,
                                                                               ChangeOrderName = e.ChangeOrderName,
                                                                               CustomerId = e.CustomerId,
                                                                               CustomerName = e.CustomerName,
                                                                               LeaseLocationId = e.LeaseLocationId,
                                                                               EmailId = e.EmailId,
                                                                               Phone = e.Phone,
                                                                               AepartmentNoOrSiteNo = e.AepartmentNoOrSiteNo,
                                                                               Fax = e.Fax,
                                                                               StreetAddress = e.StreetAddress,
                                                                               StateId = e.StateId,
                                                                               CountyId = e.CountyId,
                                                                               CityId = e.CityId,
                                                                               Zip = e.Zip,
                                                                               StartDate = e.StartDate,
                                                                               TargetCompleteDate = e.TargetCompleteDate,
                                                                               ProfitMarginPercentage = e.ProfitMarginPercentage,
                                                                               TaxRatePercentage = e.TaxRatePercentage,
                                                                               OverHeadRatePercentage = e.OverHeadRatePercentage,
                                                                               BondRatePercentage = e.BondRatePercentage,
                                                                               CustomerForemanId = e.CustomerForemanId,
                                                                               ContactFaxNumber = e.ContactFaxNumber,
                                                                               ContactPhoneNumber = e.ContactPhoneNumber,
                                                                               ContactEmailId = e.ContactEmailId,
                                                                               IsRateFromMarkup = e.IsRateFromMarkup,
                                                                               TotalRawUnitCost = e.TotalRawUnitCost,
                                                                               TotalPriceToCustomer = e.TotalPriceToCustomer,
                                                                               CustomerQuoteApproverName = e.CustomerQuoteApproverName,
                                                                               JobClassTypeId = e.JobClassTypeId,
                                                                               BranchLocationId = e.BranchLocationId,
                                                                               CustomerSalesTaxTypeId = e.CustomerSalesTaxTypeId,
                                                                               CustomTaxRatesId = e.CustomTaxRatesId,
                                                                               TaxPercentage = e.TaxPercentage,
                                                                               TaxApplicable = e.TaxApplicable,
                                                                               ApprovedStatus = e.ApprovedStatus,
                                                                               ApprovedBy = e.ApprovedBy,
                                                                               RejectReason = e.RejectReason,
                                                                               CustomerReceiveDate = e.CustomerReceiveDate,
                                                                               CustomerRejectReason = e.CustomerRejectReason,
                                                                           }).FirstOrDefault();
                if (changeOrderRequestViewModel != null)
                {
                    changeOrderRequestViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                                        where ctm.Status == (int)StatusEnum.Active
                                                                        orderby ctm.CustomTaxName
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = ctm.CustomTaxName,
                                                                            Value = ctm.Id.ToString()
                                                                        }).ToList();
                    changeOrderRequestViewModel.ListOfProject = (from p in db.Project
                                                                 where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                 orderby p.ProjectName
                                                                 select new ProjectSelectList()
                                                                 {
                                                                     Text = p.ProjectName,
                                                                     Value = p.ProjectId.ToString(),
                                                                     CustomerId = Convert.ToString(p.CustomerId)
                                                                 }).ToList();
                    //projectViewModel.ProjectHistoryViewModels = (from ph in db.ProjectHistory
                    //                                             where ph.ProjectId == projectViewModel.ProjectId
                    //                                             orderby ph.EffectDate descending
                    //                                             select new ProjectHistoryViewModel()
                    //                                             {
                    //                                                 ProjectHistoryId = ph.ProjectHistoryId,
                    //                                                 ProjectId = ph.ProjectId,
                    //                                                 EffectDate = ph.EffectDate,
                    //                                                 Action = ph.Action,
                    //                                                 ChangesMadeBy = ph.ChangesMadeBy,
                    //                                                 Notes = ph.Notes
                    //                                             }).ToList();
                    changeOrderRequestViewModel.ListOfCustomer = (from cst in db.Customer
                                                                  where cst.Status == (int)StatusEnum.Active
                                                                  orderby cst.CustomerName
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = cst.CustomerName,
                                                                      Value = cst.CustomerId.ToString(),
                                                                  }).ToList();
                    changeOrderRequestViewModel.ListOfCustomer.Insert(0, new SelectListItem { Text = "+ Add New Customer", Value = "-1" });

                    changeOrderRequestViewModel.ListOfLeaseLocation = (from ll in db.LeaseLocation
                                                                       where ll.Status == (int)StatusEnum.Active
                                                                       && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                       && ll.CustomerId == changeOrderRequestViewModel.CustomerId
                                                                       orderby ll.LeaseLocationName
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = ll.LeaseLocationName,
                                                                           Value = ll.LeaseLocationId.ToString(),
                                                                       }).ToList();

                    changeOrderRequestViewModel.ListOfState = (from lm in db.StateMaster
                                                               orderby lm.StateName
                                                               select new SelectListItem
                                                               {
                                                                   Text = lm.StateName,
                                                                   Value = lm.StateId.ToString(),
                                                               }).ToList();
                    changeOrderRequestViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                                orderby cm.CountyName
                                                                where cm.StateId == changeOrderRequestViewModel.StateId
                                                                select new SelectListItem
                                                                {
                                                                    Text = cm.CountyName,
                                                                    Value = cm.CountyId.ToString(),
                                                                }).ToList();
                    changeOrderRequestViewModel.ListOfCity = (from ctm in db.CityMaster
                                                              orderby ctm.CityName
                                                              where ctm.CountyId == changeOrderRequestViewModel.CountyId
                                                              select new SelectListItem
                                                              {
                                                                  Text = ctm.CityName,
                                                                  Value = ctm.CityId.ToString(),
                                                              }).ToList();
                    changeOrderRequestViewModel.ListOfJobClassType = (from jct in db.JobClassType
                                                                      where jct.Status == (int)StatusEnum.Active
                                                                      orderby jct.JobClassTypeName ascending
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = jct.JobClassTypeName,
                                                                          Value = jct.JobClassTypeId.ToString(),
                                                                      }).ToList();

                    changeOrderRequestViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                        where bl.Status == (int)StatusEnum.Active
                                                                        orderby bl.BranchLocationName ascending
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = bl.BranchLocationName,
                                                                            Value = bl.BranchId.ToString(),
                                                                        }).ToList();
                    changeOrderRequestViewModel.ListOfCustomerRepresentative = (from cst in db.CustomerForeman
                                                                                where cst.Status == (int)StatusEnum.Active
                                                                                && cst.CustomerId == changeOrderRequestViewModel.CustomerId
                                                                                orderby cst.FirstName + ' ' + cst.LastName
                                                                                select new SelectListItem()
                                                                                {
                                                                                    Text = cst.FirstName + ' ' + cst.LastName,
                                                                                    Value = cst.CustomerForemanId.ToString().ToLower(),
                                                                                }).ToList();
                    changeOrderRequestViewModel.ListOfCustomerRepresentative.Insert(0, new SelectListItem { Text = "+ Add New Customer Representative", Value = "-1" });
                    changeOrderRequestViewModel.ListOfSupervisor = (from u in db.Employee
                                                                    join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                                                    where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                                                    orderby u.FirstName + ' ' + u.LastName ascending
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = u.FirstName + ' ' + u.LastName,
                                                                        Value = u.ID.ToString(),
                                                                    }).ToList();

                    changeOrderRequestViewModel.SupervisorIds = (from am in db.ChangeOrderSupervisorMapping
                                                                 where am.ChangeOrderRequestId == changeOrderRequestViewModel.ChangeOrderId
                                                                 select am.SupervisorId).ToList();
                    foreach (Guid selectedValue in changeOrderRequestViewModel.SupervisorIds)
                    {
                        foreach (SelectListItem item in changeOrderRequestViewModel.ListOfSupervisor)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }
                    changeOrderRequestViewModel.ListOfEmployeeTitle = (from cst in db.EmployeeTitle
                                                                       join usr in db.Employee on cst.EmployeeTitleId equals usr.EmployeeTitleId
                                                                       where usr.Status == (int)StatusEnum.Active
                                                                       where cst.Status == (int)StatusEnum.Active
                                                                       orderby cst.EmployeeTitleName
                                                                       select new SelectListItem()
                                                                       {
                                                                           Text = cst.EmployeeTitleName,
                                                                           Value = cst.EmployeeTitleId.ToString(),
                                                                       }).OrderBy(p => p.Text).Distinct().ToList();

                    changeOrderRequestViewModel.EmployeeTitleId = (from am in db.ChangeOrderEmployeeMapping
                                                                   join user in db.Employee on am.EmployeeId equals user.ID
                                                                   join empt in db.EmployeeTitle on user.EmployeeTitleId equals empt.EmployeeTitleId
                                                                   where am.ChangeOrderRequestId == changeOrderRequestViewModel.ChangeOrderId
                                                                   select empt.EmployeeTitleId).ToList();

                    foreach (Guid selectedValue in changeOrderRequestViewModel.EmployeeTitleId)
                    {
                        foreach (SelectListItem item in changeOrderRequestViewModel.ListOfEmployeeTitle)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    changeOrderRequestViewModel.ChangeOrderRequestEmployeeMappingViewModels = (from pem in db.ChangeOrderEmployeeMapping
                                                                                               join usr in db.Employee on pem.EmployeeId equals usr.ID
                                                                                               join pet in db.EmployeeTitle on usr.EmployeeTitleId equals pet.EmployeeTitleId
                                                                                               where pem.ChangeOrderRequestId == changeOrderRequestViewModel.ChangeOrderId
                                                                                               select new ChangeOrderEmployeeMappingViewModel()
                                                                                               {
                                                                                                   MappingId = pem.Id,
                                                                                                   ChangeOrderRequestId = pem.ChangeOrderRequestId,
                                                                                                   EmployeeId = pem.EmployeeId,
                                                                                                   EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                                                                   IsUsed = pem.IsUsed,
                                                                                                   EmployeeTitleId = pet.EmployeeTitleId,
                                                                                                   EmployeeTitleName = pet.EmployeeTitleName
                                                                                               }).ToList();
                    List<ChangeOrderEmployeeMappingViewModel> emplist = new List<ChangeOrderEmployeeMappingViewModel>();
                    foreach (var item in changeOrderRequestViewModel.ChangeOrderRequestEmployeeMappingViewModels.GroupBy(p => p.EmployeeTitleId))
                    {
                        var Employees = db.Employee.Where(p => p.EmployeeTitleId == item.FirstOrDefault().EmployeeTitleId && p.Status == (int)StatusEnum.Active).ToList();
                        ChangeOrderEmployeeMappingViewModel mappingViewModel = new ChangeOrderEmployeeMappingViewModel();
                        mappingViewModel.ChangeOrderRequestId = item.FirstOrDefault().ChangeOrderRequestId;
                        mappingViewModel.MappingId = item.FirstOrDefault().MappingId;
                        mappingViewModel.EmployeeTitleId = item.FirstOrDefault().EmployeeTitleId;
                        mappingViewModel.EmployeeTitleName = item.FirstOrDefault().EmployeeTitleName;
                        mappingViewModel.EmployeeId = item.FirstOrDefault().EmployeeId;
                        mappingViewModel.EmployeeName = item.FirstOrDefault().EmployeeName;
                        mappingViewModel.IsUsed = item.FirstOrDefault().IsUsed;
                        foreach (var emp in Employees)
                        {
                            mappingViewModel.EmployeeList.Add(new ChangeOrderEmployeeViewModel
                            {
                                EmployeeId = emp.ID,
                                EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                EmployeeTitleId = item.FirstOrDefault().EmployeeTitleId,
                                ChangeOrderRequestId = item.FirstOrDefault().ChangeOrderRequestId,
                                MappingId = item.FirstOrDefault().MappingId,
                                IsUsed = db.ChangeOrderEmployeeMapping.FirstOrDefault(p => p.ChangeOrderRequestId == item.FirstOrDefault().ChangeOrderRequestId && p.EmployeeId == emp.ID)?.IsUsed ?? false
                            });
                        }
                        emplist.Add(mappingViewModel);
                    }
                    changeOrderRequestViewModel.ChangeOrderRequestEmployeeMappingViewModels = emplist;

                    response.Data = changeOrderRequestViewModel;
                    response.Message = $"Get Change Order Request Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetChangeOrderRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get Change Order Request failed.";
            }
            return response;
        }

        public ApiResponseModel ChangeOrderBidItemList(Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool isSaveAsDraft = false;
                int changeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId).ApprovedStatus;
                if (changeOrder == (int)ApprovedStatusEnum.Draft)
                {
                    isSaveAsDraft = true;
                }
                else
                {
                    isSaveAsDraft = false;
                }
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ChangeOrderRequestDetailViewModel changeOrderDetail = new ChangeOrderRequestDetailViewModel
                {
                    ChangeOrderId = changeOrderId,
                    IsSaveAsDraft = isSaveAsDraft,
                    ListOfTemplate = (from m in db.ChangeOrderTaskTemplate
                                      orderby m.TemplateName
                                      select new SelectListItem
                                      {
                                          Text = m.TemplateName,
                                          Value = m.Id.ToString()
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList
                };
                db.LoadStoredProc("dbo.SP_DataTable_ChangeOrderBidItemList")
                    .WithSqlParam("changeOrderId", changeOrderId)
                   .ExecuteStoredProc((handler) =>
                   {
                       changeOrderDetail.changeOrderRequestBidItemListViewModels = handler.ReadToList<ChangeOrderRequestBidItemListViewModel>().ToList();
                   });
                if (changeOrderDetail == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                else
                {
                    response.Data = changeOrderDetail;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderBidItemList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ChangeOrderBidItemList failed.";
            }
            return response;
        }

        public ApiResponseModel ChangeOrderRequestApprovedStatus(ApproveRejectProjectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    JTApprovedModel jtmv = new JTApprovedModel();

                    ChangeOrderRequest po = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == itemId);

                    var projectQuoteBidItems = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == itemId).Count();

                    if (po.TotalRawUnitCost == null || po.TotalRawUnitCost <= 0) // totalCost
                    {
                        jtmv.Id = itemId;
                        jtmv.Name = po.ChangeOrderName;
                        jtmv.Status = 3;
                        jtmv.Code = 403;
                        jtmv.Message = "The total cost of changeorder request must be greater than zero for approval.";

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                    else if (projectQuoteBidItems <= 0) // Bid Item
                    {
                        jtmv.Id = itemId;
                        jtmv.Name = po.ChangeOrderName;
                        jtmv.Status = 3;
                        jtmv.Code = 403;
                        jtmv.Message = "ChangeOrder request needs to have at least 1 Bid Item for approval.";

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                    else
                    {
                        ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                        arvm.Id = itemId;
                        arvm.ApprovedStatus = request.ApprovedStatus;
                        arvm.RejectReason = request.RejectReason;
                        arvm.NewId = request.ProjectInvoiceType;

                        response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.ChangeOrdersApproval, true);

                        jtmv.Id = itemId;
                        jtmv.Name = po.ChangeOrderName;
                        jtmv.Status = (response.Code == 404 || response.Code == 403) ? 3 : response.Code == 500 ? 5 : 1;
                        jtmv.Code = response.Code;
                        jtmv.Message = response.Message;

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                ////UserModel userRequiredInfo = (from a in db.Users
                ////                              where a.Status == (int)StatusEnum.Active
                ////                               && a.ID == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId == adminUserId
                ////                                               select r.RoleName
                ////                                                                ).ToList(),
                ////                              }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.Id);
                ////if (changeOrderRequest != null)
                ////{
                ////    var changeOrderBidItems = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId).Count();
                ////    if (changeOrderBidItems <= 0)
                ////    {
                ////        response.Message = "Change Order Request needs to have at least 1 Bid Item for approval.";
                ////        response.Code = (int)HttpStatusCode.Forbidden;
                ////        return response;
                ////    }

                ////    changeOrderRequest.ApprovedStatus = request.ApprovedStatus;
                ////    changeOrderRequest.ApprovedBy = userRequiredInfo.FullName;
                ////    changeOrderRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    changeOrderRequest.ChangeOrderInvoiceType = request.ProjectInvoiceType;
                ////    db.Entry(changeOrderRequest).State = EntityState.Modified;

                ////    #region Manage History Table - Inserting Record

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    //ProjectHistory projectHistory = new ProjectHistory()
                ////    //{
                ////    //    ProjectHistoryId = Guid.NewGuid(),
                ////    //    ProjectId = project.ProjectId,
                ////    //    EffectDate = DateTime.Now,
                ////    //    Action = approvedStatusText,
                ////    //    ChangesMadeBy = userRequiredInfo.FullName,
                ////    //    Notes = string.Empty,
                ////    //};
                ////    //db.ProjectHistory.Add(projectHistory);

                ////    #endregion

                ////    db.SaveChanges();
                ////    response.Message = $"Change Order Request status changed to {approvedStatusText} successfully.";
                ////    response.Data = changeOrderRequest.ChangeOrderId;

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ChangeOrders.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@ChangeOrders_Review", approvedStatusText);

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Change Order Request <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Change Order Request <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Change Order Request Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ChangeOrders").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Change Order Request.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderRequestApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel ChangeOrderRequestCustomerApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ChangeOrderId == request.Id);
                if (changeOrderRequest != null)
                {
                    changeOrderRequest.CustomerApprovedSatus = request.ApprovedStatus;
                    changeOrderRequest.CustomerQuoteApproverName = userRequiredInfo.FullName;
                    //changeOrderRequest.CustomerRejectReason = changeOrderRequest.RejectReason;
                    changeOrderRequest.CustomerRejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    changeOrderRequest.CustomerReceiveDate = DateTime.Now;
                    db.Entry(changeOrderRequest).State = EntityState.Modified;

                    #region Manage History Table - Inserting Record

                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    //ProjectHistory projectHistory = new ProjectHistory()
                    //{
                    //    ProjectHistoryId = Guid.NewGuid(),
                    //    ProjectId = changeOrderRequest.ProjectId,
                    //    EffectDate = DateTime.Now,
                    //    Action = approvedStatusText,
                    //    ChangesMadeBy = userRequiredInfo.FullName,
                    //    Notes = string.Empty,
                    //};
                    //db.ProjectHistory.Add(projectHistory);

                    #endregion

                    db.SaveChanges();
                    //response.Message = $"Project Customer Approved Status changed to {approvedStatusText} successfully.";
                    response.Message = $"Change Order Request {approvedStatusText} for Customer successfully.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ChangeOrdersCustomer.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@ChangeOrdersCustomer_Review", approvedStatusText);

                    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                    {
                        var approved = " The Change Order <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is approved from Customer side by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);
                    }
                    else
                    {
                        string rejectReason = request.RejectReason;
                        var rejected = " The Change Order <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is rejected from Customer side because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                    }

                    string subject = "Change Order Customer Review";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ChangeOrdersCustomer").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                    //SendEmail(review, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Message = "Change Order Request needs to be approved before Customer approval or rejection.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Change Order Request.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderRequestCustomerApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel SaveChangeOrderRequestJobItems(ChangeOrderRequestItemViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    if (request.ChangeOrderId == Guid.Empty)
                    {
                        response.Message = CommonString.NoRecordFound;
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                    #region Is Duplicate record checking
                    bool IsDuplicate = false;
                    if (request.Id != Guid.Empty)
                        IsDuplicate = db.ChangeOrderBidItemDetail.Any(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId && p.Id != request.Id);
                    else
                        IsDuplicate = db.ChangeOrderBidItemDetail.Any(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (IsDuplicate)
                    {
                        response.Code = (int)HttpStatusCode.AlreadyReported;
                        response.Message = "This Bid Class and Bid Item already exists!";
                        return response;
                    }
                    #endregion

                    #region Remove Old Detail Table Data

                    List<ChangeOrderAssetDetail> oldChangeOrderHaulAssetDetail = (from ed in db.ChangeOrderAssetDetail
                                                                                  join bid in db.ChangeOrderBidItemDetail on ed.ChangeOrderBidItemDetailId equals bid.Id
                                                                                  where ed.ChangeOrderRequestId == request.ChangeOrderId && bid.BidClassId == request.BidClassId
                                                                                  && bid.BidItemId == request.BidItemId && ed.TabType == "Haul"
                                                                                  select ed).ToList();
                    if (oldChangeOrderHaulAssetDetail != null && oldChangeOrderHaulAssetDetail.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.RemoveRange(oldChangeOrderHaulAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }

                    List<ChangeOrderAssetDetail> oldChangeOrderServiceAssetDetail = (from ed in db.ChangeOrderAssetDetail
                                                                                     join bid in db.ChangeOrderBidItemDetail on ed.ChangeOrderBidItemDetailId equals bid.Id
                                                                                     where ed.ChangeOrderRequestId == request.ChangeOrderId && bid.BidClassId == request.BidClassId
                                                                                    && bid.BidItemId == request.BidItemId && ed.TabType == "Service"
                                                                                     select ed).ToList();
                    if (oldChangeOrderServiceAssetDetail != null && oldChangeOrderServiceAssetDetail.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.RemoveRange(oldChangeOrderServiceAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }


                    List<ChangeOrderAssetDetail> oldChangeOrderMaterialAssetDetail = (from ed in db.ChangeOrderAssetDetail
                                                                                      join bid in db.ChangeOrderBidItemDetail on ed.ChangeOrderBidItemDetailId equals bid.Id
                                                                                      where ed.ChangeOrderRequestId == request.ChangeOrderId && bid.BidClassId == request.BidClassId
                                                                                      && bid.BidItemId == request.BidItemId && ed.TabType == "Material"
                                                                                      select ed).ToList();
                    if (oldChangeOrderMaterialAssetDetail != null && oldChangeOrderMaterialAssetDetail.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.RemoveRange(oldChangeOrderMaterialAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }

                    #endregion

                    #region Insert In Detail Table

                    ChangeOrderBidItemDetail ChangeOrderTask;
                    bool isTaskEditMode = true;
                    ChangeOrderTask = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (ChangeOrderTask != null)
                    {
                        ChangeOrderTask.BidClassId = request.BidClassId;
                        ChangeOrderTask.BidItemId = request.BidItemId;
                        ChangeOrderTask.BidItemQty = request.BidItemQty;
                        ChangeOrderTask.NetProfitMargin = request.NetProfitMargin;
                        ChangeOrderTask.NetProfitMarkup = request.NetProfitMarkup;
                    }
                    else
                    {
                        ChangeOrderTask = new ChangeOrderBidItemDetail
                        {
                            Id = Guid.NewGuid(),
                            ChangeOrderRequestId = request.ChangeOrderId,
                            BidClassId = request.BidClassId,
                            BidItemId = request.BidItemId,
                            BidItemQty = request.BidItemQty,
                            NetProfitMargin = request.NetProfitMargin,
                            NetProfitMarkup = request.NetProfitMarkup,
                        };
                        db.ChangeOrderBidItemDetail.Add(ChangeOrderTask);
                        isTaskEditMode = false;
                    }
                    db.SaveChanges();//Do Not Remove This

                    #region Employee Tab

                    if (isTaskEditMode)
                    {
                        List<ChangeOrderEmployeeDetail> oldEmployeeDetails = db.ChangeOrderEmployeeDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newEmployeeDetailsIds = request.ChangeOrderEmployees.Select(p => p.Id).ToList();
                        List<ChangeOrderEmployeeDetail> deleteEmployeeDetailList = oldEmployeeDetails.Where(p => !newEmployeeDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEmployeeDetailList != null && deleteEmployeeDetailList.Count > 0)
                        {
                            db.ChangeOrderEmployeeDetail.RemoveRange(deleteEmployeeDetailList);
                        }

                        List<Guid> oldEmployeeIds = oldEmployeeDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderEmployeeDetailViewModel> updatedEmployees = request.ChangeOrderEmployees.Where(p => p.Id != Guid.Empty & oldEmployeeIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedEmployees)
                        {
                            var updateEmployee = db.ChangeOrderEmployeeDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEmployee != null)
                            {
                                updateEmployee.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateEmployee.EmployeeId = item.EmployeeId;
                                updateEmployee.EmployeeTitleId = item.EmployeeTitleId == Guid.Empty ? null : item.EmployeeTitleId;
                                updateEmployee.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateEmployee.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateEmployee.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                updateEmployee.Hours = item.Hours;
                                updateEmployee.TotalCost = item.TotalCost;
                                updateEmployee.RawUnitCost = item.RawUnitCost;
                                updateEmployee.UnitPrice = item.UnitPrice;
                                updateEmployee.TotalPrice = item.TotalPrice;
                                updateEmployee.RefId = item.RefId;
                                updateEmployee.ItemCodeId = item.isPerDiemSetting == false ? item.ItemCodeId : null;
                                updateEmployee.PerDiemSettingId = item.isPerDiemSetting == true ? item.ItemCodeId : null;
                                updateEmployee.IsTaxApply = item.IsTaxApply;
                                updateEmployee.TaxAmount = item.TaxAmount;
                                updateEmployee.AdditionalCost = item.AdditionalCost;
                                updateEmployee.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderEmployeeDetail> newEmployeeAdded = request.ChangeOrderEmployees.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderEmployeeDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        EmployeeId = p.EmployeeId,
                        EmployeeTitleId = p.EmployeeTitleId == Guid.Empty ? null : p.EmployeeTitleId,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        Hours = p.Hours,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        RefId = p.RefId,
                        ItemCodeId = p.isPerDiemSetting == false ? p.ItemCodeId : null,
                        PerDiemSettingId = p.isPerDiemSetting == true ? p.ItemCodeId : null,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        AdditionalCost = p.AdditionalCost,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEmployeeAdded != null && newEmployeeAdded.Count > 0)
                    {
                        db.ChangeOrderEmployeeDetail.AddRange(newEmployeeAdded);
                    }

                    #endregion

                    #region Fleet Tab

                    if (isTaskEditMode)
                    {
                        List<ChangeOrderFleetDetail> oldFleetDetails = db.ChangeOrderFleetDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newFleetDetailsIds = request.ChangeOrderFleets.Select(p => p.Id).ToList();
                        List<ChangeOrderFleetDetail> deleteFleetDetailList = oldFleetDetails.Where(p => !newFleetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteFleetDetailList != null && deleteFleetDetailList.Count > 0)
                        {
                            db.ChangeOrderFleetDetail.RemoveRange(deleteFleetDetailList);
                        }

                        List<Guid> oldFleetIds = oldFleetDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderFleetDetailViewModel> updatedFleets = request.ChangeOrderFleets.Where(p => p.Id != Guid.Empty & oldFleetIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedFleets)
                        {
                            var updateFleet = db.ChangeOrderFleetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateFleet != null)
                            {
                                updateFleet.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateFleet.VendorId = item.VendorId;
                                updateFleet.AssignAssetId = item.AssignAssetId;
                                updateFleet.UOMforCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updateFleet.Qty = item.Qty;
                                updateFleet.TotalCost = item.TotalCost;
                                updateFleet.RawUnitCost = item.RawUnitCost;
                                updateFleet.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateFleet.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateFleet.UnitPrice = item.UnitPrice;
                                updateFleet.TotalPrice = item.TotalPrice;
                                updateFleet.RefId = item.RefId;
                                updateFleet.ItemCodeId = item.ItemCodeId;
                                updateFleet.CustomerUOMId = item.CustomerUOMId;
                                updateFleet.AdditionalCost = item.AdditionalCost;
                                updateFleet.VendorQty = item.VendorQty;
                                updateFleet.IsTaxApply = item.IsTaxApply;
                                updateFleet.TaxAmount = item.TaxAmount;
                                updateFleet.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderFleetDetail> changeOrderFleetDetails = request.ChangeOrderFleets.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderFleetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        VendorId = p.VendorId,
                        //ItemCodeId = p.ItemCodeId,
                        AssignAssetId = p.AssignAssetId,
                        UOMforCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        RefId = p.RefId,
                        ItemCodeId = p.ItemCodeId,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (changeOrderFleetDetails != null && changeOrderFleetDetails.Count > 0)
                    {
                        db.ChangeOrderFleetDetail.AddRange(changeOrderFleetDetails);
                    }

                    if (isTaskEditMode)
                    {
                        List<ChangeOrderAssetDetail> oldFleetAssetDetails = db.ChangeOrderAssetDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id && p.TabType == "Fleet").ToList();
                        List<Guid> newFleetAssetDetailsIds = request.ChangeOrderFleetAssets.Select(p => p.Id).ToList();
                        List<ChangeOrderAssetDetail> deleteFleetAseetDetailList = oldFleetAssetDetails.Where(p => !newFleetAssetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteFleetAseetDetailList != null && deleteFleetAseetDetailList.Count > 0)
                        {
                            db.ChangeOrderAssetDetail.RemoveRange(deleteFleetAseetDetailList);
                        }

                        List<Guid> oldFleetAssetIds = oldFleetAssetDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderAssetDetailViewModel> updatedFleetAssets = request.ChangeOrderFleetAssets.Where(p => p.Id != Guid.Empty & oldFleetAssetIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedFleetAssets)
                        {
                            var updateFleetAsset = db.ChangeOrderAssetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateFleetAsset != null)
                            {
                                updateFleetAsset.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateFleetAsset.TabType = "Fleet";
                                updateFleetAsset.AssignAssetId = item.AssignAssetId;
                                updateFleetAsset.Qty = item.Qty;
                                updateFleetAsset.RawUnitCost = item.RawUnitCost;
                                updateFleetAsset.TotalCost = item.TotalCost;
                                updateFleetAsset.CustomerUOMId = item.CustomerUOMId;
                                updateFleetAsset.ExtraMarkUpPercentage = item.ExtraMarkUpPercentage;
                                updateFleetAsset.UnitPrice = item.UnitPrice;
                                updateFleetAsset.TotalPrice = item.TotalPrice;
                                updateFleetAsset.IsTaxApply = item.IsTaxApply;
                                updateFleetAsset.AdditionalCost = item.AdditionalCost;
                                updateFleetAsset.TaxAmount = item.TaxAmount;
                                updateFleetAsset.VendorQty = item.VendorQty;
                                updateFleetAsset.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderAssetDetail> ChangeOrderFleetAssetDetails = request.ChangeOrderFleetAssets.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        TabType = "Fleet",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (ChangeOrderFleetAssetDetails != null && ChangeOrderFleetAssetDetails.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.AddRange(ChangeOrderFleetAssetDetails);
                    }

                    #endregion

                    #region Equipment Tab
                    if (isTaskEditMode)
                    {

                        List<ChangeOrderEquipmentDetail> oldEquipmentsDetails = db.ChangeOrderEquipmentDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newEquipmentDetailsIds = request.ChangeOrderEquipments.Select(p => p.Id).ToList();
                        List<ChangeOrderEquipmentDetail> deleteEquipmentDetailList = oldEquipmentsDetails.Where(p => !newEquipmentDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEquipmentDetailList != null && deleteEquipmentDetailList.Count > 0)
                        {
                            db.ChangeOrderEquipmentDetail.RemoveRange(deleteEquipmentDetailList);
                        }

                        List<Guid> oldEquipmentIds = oldEquipmentsDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderEquipmentDetailViewModel> updatedEquipments = request.ChangeOrderEquipments.Where(p => p.Id != Guid.Empty & oldEquipmentIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedEquipments)
                        {
                            var updateEquipment = db.ChangeOrderEquipmentDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEquipment != null)
                            {
                                updateEquipment.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateEquipment.VendorId = item.VendorId;
                                updateEquipment.ItemCodeId = item.ItemCodeId;
                                updateEquipment.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                updateEquipment.Qty = item.Qty;
                                updateEquipment.TotalCost = item.TotalCost;
                                updateEquipment.RawUnitCost = item.RawUnitCost;
                                updateEquipment.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateEquipment.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateEquipment.UnitPrice = item.UnitPrice;
                                updateEquipment.TotalPrice = item.TotalPrice;
                                updateEquipment.CustomerUOMId = item.CustomerUOMId;
                                updateEquipment.AdditionalCost = item.AdditionalCost;
                                updateEquipment.VendorQty = item.VendorQty;
                                updateEquipment.IsTaxApply = item.IsTaxApply;
                                updateEquipment.TaxAmount = item.TaxAmount;
                                updateEquipment.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderEquipmentDetail> newEquipmentAdded = request.ChangeOrderEquipments.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderEquipmentDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEquipmentAdded != null && newEquipmentAdded.Count > 0)
                    {
                        db.ChangeOrderEquipmentDetail.AddRange(newEquipmentAdded);
                    }

                    if (isTaskEditMode)
                    {
                        List<ChangeOrderAssetDetail> oldEquipmentAssetDetails = db.ChangeOrderAssetDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id && p.TabType == "Equipment").ToList();
                        List<Guid> newEquipmentAssetDetailsIds = request.ChangeOrderEquipmentAssets.Select(p => p.Id).ToList();
                        List<ChangeOrderAssetDetail> deleteEquipmentAseetDetailList = oldEquipmentAssetDetails.Where(p => !newEquipmentAssetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEquipmentAseetDetailList != null && deleteEquipmentAseetDetailList.Count > 0)
                        {
                            db.ChangeOrderAssetDetail.RemoveRange(deleteEquipmentAseetDetailList);
                        }

                        List<Guid> oldEquipmentAssetIds = oldEquipmentAssetDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderAssetDetailViewModel> updateEquipmentAssets = request.ChangeOrderEquipmentAssets.Where(p => p.Id != Guid.Empty & oldEquipmentAssetIds.Contains(p.Id)).ToList();
                        foreach (var item in updateEquipmentAssets)
                        {
                            var updateEquipmentAsset = db.ChangeOrderAssetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEquipmentAsset != null)
                            {
                                updateEquipmentAsset.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateEquipmentAsset.TabType = "Equipment";
                                updateEquipmentAsset.AssignAssetId = item.AssignAssetId;
                                updateEquipmentAsset.Qty = item.Qty;
                                updateEquipmentAsset.RawUnitCost = item.RawUnitCost;
                                updateEquipmentAsset.TotalCost = item.TotalCost;
                                updateEquipmentAsset.CustomerUOMId = item.CustomerUOMId;
                                updateEquipmentAsset.ExtraMarkUpPercentage = item.ExtraMarkUpPercentage;
                                updateEquipmentAsset.UnitPrice = item.UnitPrice;
                                updateEquipmentAsset.TotalPrice = item.TotalPrice;
                                updateEquipmentAsset.IsTaxApply = item.IsTaxApply;
                                updateEquipmentAsset.AdditionalCost = item.AdditionalCost;
                                updateEquipmentAsset.TaxAmount = item.TaxAmount;
                                updateEquipmentAsset.VendorQty = item.VendorQty;
                                updateEquipmentAsset.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderAssetDetail> newEquipmentAssetDetails = request.ChangeOrderEquipmentAssets.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        TabType = "Equipment",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEquipmentAssetDetails != null && newEquipmentAssetDetails.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.AddRange(newEquipmentAssetDetails);
                    }

                    #endregion

                    #region Haul Tab
                    if (isTaskEditMode)
                    {
                        List<ChangeOrderHaulDetail> oldHaulDetails = db.ChangeOrderHaulDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newHaulDetailsIds = request.ChangeOrderHauls.Select(p => p.Id).ToList();
                        List<ChangeOrderHaulDetail> deleteHaulDetailList = oldHaulDetails.Where(p => !newHaulDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteHaulDetailList != null && deleteHaulDetailList.Count > 0)
                        {
                            db.ChangeOrderHaulDetail.RemoveRange(deleteHaulDetailList);
                        }

                        List<Guid> oldHaulIds = oldHaulDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderHaulDetailViewModel> updatedHauls = request.ChangeOrderHauls.Where(p => p.Id != Guid.Empty & oldHaulIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedHauls)
                        {
                            var updatedHaul = db.ChangeOrderHaulDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updatedHaul != null)
                            {
                                updatedHaul.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updatedHaul.VendorId = item.VendorId;
                                updatedHaul.ItemCodeId = item.ItemCodeId;
                                updatedHaul.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                updatedHaul.Qty = item.Qty;
                                updatedHaul.TotalCost = item.TotalCost;
                                updatedHaul.RawUnitCost = item.RawUnitCost;
                                updatedHaul.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updatedHaul.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updatedHaul.UnitPrice = item.UnitPrice;
                                updatedHaul.TotalPrice = item.TotalPrice;
                                updatedHaul.CustomerUOMId = item.CustomerUOMId;
                                updatedHaul.AdditionalCost = item.AdditionalCost;
                                updatedHaul.VendorQty = item.VendorQty;
                                updatedHaul.IsTaxApply = item.IsTaxApply;
                                updatedHaul.TaxAmount = item.TaxAmount;
                                updatedHaul.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderHaulDetail> newHaulAdded = request.ChangeOrderHauls.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderHaulDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newHaulAdded != null && newHaulAdded.Count > 0)
                    {
                        db.ChangeOrderHaulDetail.AddRange(newHaulAdded);
                    }

                    #endregion

                    #region Service Tab

                    if (isTaskEditMode)
                    {
                        List<ChangeOrderServiceDetail> oldServiceDetails = db.ChangeOrderServiceDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newServiceDetailsIds = request.ChangeOrderServices.Select(p => p.Id).ToList();
                        List<ChangeOrderServiceDetail> deleteServiceDetailList = oldServiceDetails.Where(p => !newServiceDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteServiceDetailList != null && deleteServiceDetailList.Count > 0)
                        {
                            db.ChangeOrderServiceDetail.RemoveRange(deleteServiceDetailList);
                        }

                        List<Guid> oldServiceIds = oldServiceDetails.Select(p => p.Id).ToList();
                        List<ChangeOrderServiceDetailViewModel> updatedServices = request.ChangeOrderServices.Where(p => p.Id != Guid.Empty & oldServiceIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedServices)
                        {
                            var updatedService = db.ChangeOrderServiceDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updatedService != null)
                            {
                                updatedService.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updatedService.VendorId = item.VendorId;
                                updatedService.ItemCodeId = item.ItemCodeId;
                                updatedService.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                updatedService.Qty = item.Qty;
                                updatedService.TotalCost = item.TotalCost;
                                updatedService.RawUnitCost = item.RawUnitCost;
                                updatedService.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updatedService.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updatedService.UnitPrice = item.UnitPrice;
                                updatedService.TotalPrice = item.TotalPrice;
                                updatedService.CustomerUOMId = item.CustomerUOMId;
                                updatedService.AdditionalCost = item.AdditionalCost;
                                updatedService.VendorQty = item.VendorQty;
                                updatedService.IsTaxApply = item.IsTaxApply;
                                updatedService.TaxAmount = item.TaxAmount;
                                updatedService.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderServiceDetail> newServiceAdd = request.ChangeOrderServices.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderServiceDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (newServiceAdd != null && newServiceAdd.Count > 0)
                    {
                        db.ChangeOrderServiceDetail.AddRange(newServiceAdd);
                    }
                    #endregion

                    #region Material Tab

                    if (isTaskEditMode)
                    {

                        List<ChangeOrderMaterialDetail> oldMaterialDetails = db.ChangeOrderMaterialDetail.Where(p => p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                        List<Guid> newMaterialDetailsIds = request.ChangeOrderMaterials.Select(p => p.Id).ToList();
                        List<ChangeOrderMaterialDetail> deleteMaterialDetailList = oldMaterialDetails.Where(p => !newMaterialDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteMaterialDetailList != null && deleteMaterialDetailList.Count > 0)
                        {
                            db.ChangeOrderMaterialDetail.RemoveRange(deleteMaterialDetailList);
                        }

                        List<Guid> oldMaterialIds = deleteMaterialDetailList.Select(p => p.Id).ToList();
                        List<ChangeOrderMaterialDetailViewModel> updatedMaterials = request.ChangeOrderMaterials.Where(p => p.Id != Guid.Empty & oldMaterialIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedMaterials)
                        {
                            var updateMaterial = db.ChangeOrderMaterialDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateMaterial != null)
                            {
                                updateMaterial.ChangeOrderBidItemDetailId = ChangeOrderTask.Id;
                                updateMaterial.VendorId = item.VendorId;
                                updateMaterial.ItemCodeId = item.ItemCodeId;
                                updateMaterial.UOMforCustomerAndVendorId = item.UOMforCustomerAndVendorId;
                                updateMaterial.Qty = item.Qty;
                                updateMaterial.TotalCost = item.TotalCost;
                                updateMaterial.RawUnitCost = item.RawUnitCost;
                                updateMaterial.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateMaterial.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateMaterial.UnitPrice = item.UnitPrice;
                                updateMaterial.TotalPrice = item.TotalPrice;
                                updateMaterial.CustomerUOMId = item.CustomerUOMId;
                                updateMaterial.AdditionalCost = item.AdditionalCost;
                                updateMaterial.VendorQty = item.VendorQty;
                                updateMaterial.IsTaxApply = item.IsTaxApply;
                                updateMaterial.TaxAmount = item.TaxAmount;
                                updateMaterial.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ChangeOrderMaterialDetail> newMaterialAdd = request.ChangeOrderMaterials.Where(p => p.Id == Guid.Empty || request.TemplateChangeOrderId != Guid.Empty).Select(p => new ChangeOrderMaterialDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMforCustomerAndVendorId = p.UOMforCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newMaterialAdd != null && newMaterialAdd.Count > 0)
                    {
                        db.ChangeOrderMaterialDetail.AddRange(newMaterialAdd);
                    }

                    #endregion


                    #endregion

                    db.SaveChanges(); //Do not remove this


                    #region Asset Section Insert
                    List<ChangeOrderAssetDetail> changeOrderHaulAssets = request.ChangeOrderHaulAssets.Select(p => new ChangeOrderAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        TabType = "Haul",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (changeOrderHaulAssets != null && changeOrderHaulAssets.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.AddRange(changeOrderHaulAssets);
                        db.SaveChanges();
                    }

                    List<ChangeOrderAssetDetail> changeOrderServiceAssets = request.ChangeOrderServiceAssets.Select(p => new ChangeOrderAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        TabType = "Service",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (changeOrderServiceAssets != null && changeOrderServiceAssets.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.AddRange(changeOrderServiceAssets);
                        db.SaveChanges();
                    }

                    List<ChangeOrderAssetDetail> changeOrderMaterialAssets = request.ChangeOrderMaterialAssets.Select(p => new ChangeOrderAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ChangeOrderRequestId = request.ChangeOrderId,
                        ChangeOrderBidItemDetailId = ChangeOrderTask.Id,
                        TabType = "Material",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (changeOrderMaterialAssets != null && changeOrderMaterialAssets.Count > 0)
                    {
                        db.ChangeOrderAssetDetail.AddRange(changeOrderMaterialAssets);
                        db.SaveChanges();
                    }


                    #endregion

                    #region Update RawUnitCost,UnitPrice,BidItemQty in ChangeOrderBidItem Detail
                    decimal rawUnitCost = 0, unitPrice = 0, totalTax = 0;
                    decimal employeeTotalRawUnitCost = 0, employeeTotalUnitPrice = 0, fleetTotalRawUnitCost = 0, fleetTotalUnitPrice = 0;
                    decimal equipmentTotalRawUnitCost = 0, equipmentTotalUnitPrice = 0, haulTotalRawUnitCost = 0, haulTotalUnitPrice = 0, serviceTotalRawUnitCost = 0, serviceTotalUnitPrice = 0, materialTotalRawUnitCost = 0, materialTotalUnitPrice = 0;
                    decimal emloyeeTax = 0, equipmentTax = 0, fleetTax = 0, haulTax = 0, serviceTax = 0, materialTax = 0;
                    List<ChangeOrderEmployeeDetail> employeeTab = db.ChangeOrderEmployeeDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (employeeTab != null)
                    {
                        employeeTotalRawUnitCost = employeeTab.Sum(p => p.TotalCost);
                        employeeTotalUnitPrice = employeeTab.Sum(p => p.TotalPrice);
                        emloyeeTax = employeeTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    List<ChangeOrderFleetDetail> fleetTab = db.ChangeOrderFleetDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (fleetTab != null)
                    {
                        fleetTotalRawUnitCost = fleetTab.Sum(p => p.TotalCost);
                        fleetTotalUnitPrice = fleetTab.Sum(p => p.TotalPrice);
                        fleetTax = fleetTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    List<ChangeOrderEquipmentDetail> equipmentTab = db.ChangeOrderEquipmentDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (equipmentTab != null)
                    {
                        equipmentTotalRawUnitCost = equipmentTab.Sum(p => p.TotalCost);
                        equipmentTotalUnitPrice = equipmentTab.Sum(p => p.TotalPrice);
                        equipmentTax = equipmentTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    List<ChangeOrderHaulDetail> haulTab = db.ChangeOrderHaulDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (haulTab != null)
                    {
                        haulTotalRawUnitCost = haulTab.Sum(p => p.TotalCost);
                        haulTotalUnitPrice = haulTab.Sum(p => p.TotalPrice);
                        haulTax = haulTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    List<ChangeOrderServiceDetail> serviceTab = db.ChangeOrderServiceDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (serviceTab != null)
                    {
                        serviceTotalRawUnitCost = serviceTab.Sum(p => p.TotalCost);
                        serviceTotalUnitPrice = serviceTab.Sum(p => p.TotalPrice);
                        serviceTax = serviceTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    List<ChangeOrderMaterialDetail> materialTab = db.ChangeOrderMaterialDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (materialTab != null)
                    {
                        materialTotalRawUnitCost = materialTab.Sum(p => p.TotalCost);
                        materialTotalUnitPrice = materialTab.Sum(p => p.TotalPrice);
                        materialTax = materialTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }

                    #region Asset Tab 
                    decimal allAssetTabTotalRawUnitCost = 0, allAssetTabTotalUnitPrice = 0, allAssetTax = 0;
                    List<ChangeOrderAssetDetail> allAssetTab = db.ChangeOrderAssetDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.ChangeOrderBidItemDetailId == ChangeOrderTask.Id).ToList();
                    if (materialTab != null)
                    {
                        allAssetTabTotalRawUnitCost = allAssetTab.Sum(p => p.TotalCost);
                        allAssetTabTotalUnitPrice = allAssetTab.Sum(p => p.TotalPrice);
                        allAssetTax = allAssetTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount.HasValue ? p.TaxAmount.Value : 0);
                    }
                    #endregion

                    //other tab also calc....
                    rawUnitCost = employeeTotalRawUnitCost + fleetTotalRawUnitCost + equipmentTotalRawUnitCost + haulTotalRawUnitCost + serviceTotalRawUnitCost + materialTotalRawUnitCost + allAssetTabTotalRawUnitCost;
                    unitPrice = employeeTotalUnitPrice + fleetTotalUnitPrice + equipmentTotalUnitPrice + haulTotalUnitPrice + serviceTotalUnitPrice + materialTotalUnitPrice + allAssetTabTotalUnitPrice;
                    totalTax = emloyeeTax + equipmentTax + fleetTax + haulTax + serviceTax + materialTax + allAssetTax;
                    ChangeOrderBidItemDetail changeOrderBidItem = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.ChangeOrderRequestId == request.ChangeOrderId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (changeOrderBidItem != null)
                    {
                        changeOrderBidItem.BidItemQty = request.BidItemQty;
                        changeOrderBidItem.RawUnitCost = rawUnitCost;
                        changeOrderBidItem.UnitPrice = unitPrice;
                        changeOrderBidItem.TotalPrice = unitPrice * request.BidItemQty;
                        changeOrderBidItem.TotalTax = totalTax;
                    }
                    db.SaveChanges(); //Do not Remove this
                    #endregion

                    #region Update Main Change Order TotalRawUnitCost and TotalPriceToCustomer
                    decimal totalRawUnitCost = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId).Sum(p => p.RawUnitCost * p.BidItemQty);
                    decimal totalPriceToCustomer = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == request.ChangeOrderId).Sum(p => p.UnitPrice * p.BidItemQty);
                    ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.ChangeOrderId);
                    if (changeOrderRequest != null)
                    {
                        changeOrderRequest.TotalRawUnitCost = totalRawUnitCost;
                        changeOrderRequest.TotalPriceToCustomer = totalPriceToCustomer;
                        changeOrderRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending; // New Code
                        changeOrderRequest.UpdatedBy = request.UpdatedBy;
                        changeOrderRequest.UpdatedDate = request.UpdatedDate;
                        db.Entry(changeOrderRequest).State = EntityState.Modified;
                    }
                    #endregion

                    #region ChangeOrderBidItem Save AS Template 
                    if (request.SaveAsTemplate == "Yes")
                    {
                        ChangeOrderRequestTemplates changeOrderTemplates = db.ChangeOrderRequestTemplates.FirstOrDefault(p => p.TemplateName == request.TemplateName);
                        if (changeOrderTemplates != null)
                        {
                            changeOrderTemplates.ChangeOrderId = changeOrderTemplates.ChangeOrderId;
                            changeOrderTemplates.BidClassId = request.BidClassId;
                            changeOrderTemplates.BidItemId = request.BidItemId;
                            changeOrderTemplates.BidItemQty = request.BidItemQty;
                            changeOrderTemplates.TemplateName = request.TemplateName;
                            db.Entry(changeOrderTemplates).State = EntityState.Modified;
                        }
                        else
                        {
                            changeOrderTemplates = new ChangeOrderRequestTemplates
                            {
                                Id = Guid.NewGuid(),
                                ChangeOrderId = changeOrderRequest.ChangeOrderId,
                                BidClassId = request.BidClassId,
                                BidItemId = request.BidItemId,
                                BidItemQty = request.BidItemQty,
                                TemplateName = request.TemplateName
                            };
                            db.ChangeOrderRequestTemplates.Add(changeOrderTemplates);
                        }
                    }
                    #endregion

                    db.SaveChanges();  //Do Not Remove This
                    transaction.Commit();

                    response.Message = $"Bid Job {CommonString.SaveMsg}";
                    response.Data = request.ChangeOrderId;

                    _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ChangeOrdersApproval, changeOrderRequest.ChangeOrderId.ToString(), (Guid)request.UpdatedBy, changesMadeBy, request.ChangeOrderId == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"SaveChangeOrderRequestJobItems ChangeOrderRequestRepo - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Bid Job {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"SaveChangeOrderRequestJobItems ChangeOrderRequestRepo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Job {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel EditChangeOrderJobItems(Guid changeOrderId, Guid bidClassId, Guid bidItemId, Guid templatechangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };

                decimal totalMarkupPer = 0;
                Guid idToLoadChangeOrder = changeOrderId;
                if (templatechangeOrderId != Guid.Empty)
                    idToLoadChangeOrder = templatechangeOrderId;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                var customer = (from cst in db.Customer
                                where cst.Status == (int)StatusEnum.Active && cst.CustomerId == changeOrderRequest.CustomerId
                                select cst).FirstOrDefault();
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                ChangeOrderBidItemDetail changeOrderBidItemDetail = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.ChangeOrderRequestId == idToLoadChangeOrder && p.BidClassId == bidClassId && p.BidItemId == bidItemId);
                ChangeOrderRequestItemViewModel changeOrderRequestItemViewModel = new ChangeOrderRequestItemViewModel
                {
                    ChangeOrderId = changeOrderId,
                    TemplateChangeOrderId = templatechangeOrderId,
                    ProfitMargin = changeOrderRequest.ProfitMarginPercentage,
                    OverheadRate = changeOrderRequest.OverHeadRatePercentage,
                    TaxRate = changeOrderRequest.TaxRatePercentage,
                    BondRate = changeOrderRequest.BondRatePercentage,
                    IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                    BidClassId = changeOrderBidItemDetail.BidClassId,
                    BidItemId = changeOrderBidItemDetail.BidItemId,
                    BidItemQty = changeOrderBidItemDetail.BidItemQty,
                    Id = changeOrderBidItemDetail.Id,
                    TaxApplicable = changeOrderRequest.TaxApplicable,
                    TaxPercentage = changeOrderRequest.TaxPercentage,
                    NetProfitMarkup = changeOrderBidItemDetail.NetProfitMarkup,
                    NetProfitMargin = changeOrderBidItemDetail.NetProfitMargin,
                    CustomerId = changeOrderRequest.CustomerId,
                    //CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
                };
                if (changeOrderRequestItemViewModel != null)
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templatechangeOrderId != Guid.Empty)
                    {
                        ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == templatechangeOrderId);
                        if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                        {
                            isSameCustomer = true;
                            if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Change Order Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }
                    changeOrderRequestItemViewModel.ChangeOrderEmployees = (from ped in db.ChangeOrderEmployeeDetail
                                                                            join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                            join usr in db.Employee on ped.EmployeeId equals usr.ID
                                                                            join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId into dd
                                                                            from ic in dd.DefaultIfEmpty()
                                                                            where (ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved || ic == null)
                                                                            join ps in db.PerDiemSetting on ped.PerDiemSettingId equals ps.Id into ee
                                                                            from ps in ee.DefaultIfEmpty()
                                                                            join b in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals b.Id into bb
                                                                            from uomcv in bb.DefaultIfEmpty()
                                                                            where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                                            join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                            from uomt in ff.DefaultIfEmpty()
                                                                            where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                            select new ChangeOrderEmployeeDetailViewModel
                                                                            {
                                                                                Id = ped.Id,
                                                                                ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                                EmployeeId = ped.EmployeeId,
                                                                                EmployeeTitleId = ped.EmployeeTitleId,
                                                                                EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                                                EmployeeTitleName = ic.ItemDescription != null ? ic.ItemDescription : ps.Name,
                                                                                Hours = ped.Hours,
                                                                                UOMForCustomerAndVendorId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UOMforCustomerAndVendorId : null,
                                                                                ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                                RateTypeName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : "",
                                                                                RawUnitCost = ped.RawUnitCost,
                                                                                TotalCost = ped.TotalCost,
                                                                                UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                                TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                                ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                                AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                                RefId = ped.RefId,
                                                                                ItemCodeId = ped.ItemCodeId != null ? ped.ItemCodeId : ped.PerDiemSettingId,
                                                                                EmployeeItemName = ic.ItemDescription,
                                                                                IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                                IsTaxApply = ped.IsTaxApply,
                                                                                TaxAmount = ped.TaxAmount,
                                                                                AdditionalCost = ped.AdditionalCost,
                                                                                isPerDiemSetting = ped.PerDiemSettingId == null ? false : true,
                                                                                SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                                UOMType = uomt.MeasureTypeName
                                                                            }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderFleets = (from ped in db.ChangeOrderFleetDetail
                                                                         join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                         join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                                         join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                                         where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                                         from vm in bb.DefaultIfEmpty()
                                                                         join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                                         from uomcst in cc.DefaultIfEmpty()
                                                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                         join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                         from uomt in ff.DefaultIfEmpty()
                                                                         join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                         from cstuomt in cst.DefaultIfEmpty()
                                                                         where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                         select new ChangeOrderFleetDetailViewModel
                                                                         {
                                                                             Id = ped.Id,
                                                                             ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                             VendorId = ped.VendorId,
                                                                             VendorName = vm.VendorName,
                                                                             ItemCodeId = ped.ItemCodeId,
                                                                             ItemDescription = ic.ItemDescription,
                                                                             Qty = ped.Qty,
                                                                             RateTypeName = uomcv.UnitOfMeasureName,
                                                                             UOMForCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                             ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                             RawUnitCost = ped.RawUnitCost,
                                                                             TotalCost = ped.TotalCost,
                                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                             ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                             AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                             CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                             IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                             AdditionalCost = ped.AdditionalCost,
                                                                             VendorQty = ped.VendorQty,
                                                                             IsTaxApply = ped.IsTaxApply,
                                                                             TaxAmount = ped.TaxAmount,
                                                                             SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                             UOMType = cstuomt.MeasureTypeName,
                                                                             VendorUOMType = uomt.MeasureTypeName
                                                                         }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderEquipments = (from ped in db.ChangeOrderEquipmentDetail
                                                                             join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                             join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                                             join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                                             where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                                             from vm in bb.DefaultIfEmpty()
                                                                             join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                                             from uomcst in cc.DefaultIfEmpty()
                                                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                             join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                             from uomt in ff.DefaultIfEmpty()
                                                                             join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                             from cstuomt in cst.DefaultIfEmpty()
                                                                             where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                             select new ChangeOrderEquipmentDetailViewModel
                                                                             {
                                                                                 Id = ped.Id,
                                                                                 ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                                 VendorId = ped.VendorId,
                                                                                 VendorName = vm.VendorName,
                                                                                 ItemCodeId = ped.ItemCodeId,
                                                                                 ItemDescription = ic.ItemDescription,
                                                                                 Qty = ped.Qty,
                                                                                 RateTypeName = uomcv.UnitOfMeasureName,
                                                                                 UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                                 ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                                 RawUnitCost = ped.RawUnitCost,
                                                                                 TotalCost = ped.TotalCost,
                                                                                 UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                                 TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                                 ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                                 AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                                 CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                                 CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                 IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                                 AdditionalCost = ped.AdditionalCost,
                                                                                 VendorQty = ped.VendorQty,
                                                                                 IsTaxApply = ped.IsTaxApply,
                                                                                 TaxAmount = ped.TaxAmount,
                                                                                 SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                                 UOMType = cstuomt.MeasureTypeName,
                                                                                 VendorUOMType = uomt.MeasureTypeName
                                                                             }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderHauls = (from ped in db.ChangeOrderHaulDetail
                                                                        join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                        join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                                        join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                                        where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                        join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                                        from vm in bb.DefaultIfEmpty()
                                                                        join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                                        from uomcst in cc.DefaultIfEmpty()
                                                                        where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                        join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                        from uomt in ff.DefaultIfEmpty()
                                                                        join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                        from cstuomt in cst.DefaultIfEmpty()
                                                                        where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                        select new ChangeOrderHaulDetailViewModel
                                                                        {
                                                                            Id = ped.Id,
                                                                            ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                            VendorId = ped.VendorId,
                                                                            VendorName = vm.VendorName,
                                                                            ItemCodeId = ped.ItemCodeId,
                                                                            ItemDescription = ic.ItemDescription,
                                                                            Qty = ped.Qty,
                                                                            UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                            ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                            RateTypeName = uomcv.UnitOfMeasureName,
                                                                            RawUnitCost = ped.RawUnitCost,
                                                                            TotalCost = ped.TotalCost,
                                                                            UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                            TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                            ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                            AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                            CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                            CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                            IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                            AdditionalCost = ped.AdditionalCost,
                                                                            VendorQty = ped.VendorQty,
                                                                            IsTaxApply = ped.IsTaxApply,
                                                                            TaxAmount = ped.TaxAmount,
                                                                            SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                            UOMType = cstuomt.MeasureTypeName,
                                                                            VendorUOMType = uomt.MeasureTypeName
                                                                        }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderServices = (from ped in db.ChangeOrderServiceDetail
                                                                           join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                           join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                                           join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                                           where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                           join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                                           from vm in bb.DefaultIfEmpty()
                                                                           join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                                           from uomcst in cc.DefaultIfEmpty()
                                                                           where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                           join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                           from uomt in ff.DefaultIfEmpty()
                                                                           join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                           from cstuomt in cst.DefaultIfEmpty()
                                                                           where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                           select new ChangeOrderServiceDetailViewModel
                                                                           {
                                                                               Id = ped.Id,
                                                                               ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                               VendorId = ped.VendorId,
                                                                               VendorName = vm.VendorName,
                                                                               ItemCodeId = ped.ItemCodeId,
                                                                               ItemDescription = ic.ItemDescription,
                                                                               Qty = ped.Qty,
                                                                               UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                               ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                               RateTypeName = uomcv.UnitOfMeasureName,
                                                                               RawUnitCost = ped.RawUnitCost,
                                                                               TotalCost = ped.TotalCost,
                                                                               UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                               TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                               ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                               AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                               CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                               CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                               IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                               AdditionalCost = ped.AdditionalCost,
                                                                               VendorQty = ped.VendorQty,
                                                                               IsTaxApply = ped.IsTaxApply,
                                                                               TaxAmount = ped.TaxAmount,
                                                                               SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                               UOMType = cstuomt.MeasureTypeName,
                                                                               VendorUOMType = uomt.MeasureTypeName
                                                                           }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderMaterials = (from ped in db.ChangeOrderMaterialDetail
                                                                            join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                                            join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                                            join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                                            where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                            join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                                            from vm in bb.DefaultIfEmpty()
                                                                            join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                                            from uomcst in cc.DefaultIfEmpty()
                                                                            where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                            join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                                            from uomt in ff.DefaultIfEmpty()
                                                                            join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                            from cstuomt in cst.DefaultIfEmpty()
                                                                            where ped.ChangeOrderRequestId == idToLoadChangeOrder && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                            select new ChangeOrderMaterialDetailViewModel
                                                                            {
                                                                                Id = ped.Id,
                                                                                ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                                VendorId = ped.VendorId,
                                                                                VendorName = vm.VendorName,
                                                                                ItemCodeId = ped.ItemCodeId,
                                                                                ItemDescription = ic.ItemDescription,
                                                                                Qty = ped.Qty,
                                                                                UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                                ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                                RateTypeName = uomcv.UnitOfMeasureName,
                                                                                RawUnitCost = ped.RawUnitCost,
                                                                                TotalCost = ped.TotalCost,
                                                                                UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                                TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                                ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                                AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                                                CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                                CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                IsRateFromMarkup = changeOrderRequestItemViewModel.IsRateFromMarkup,
                                                                                AdditionalCost = ped.AdditionalCost,
                                                                                VendorQty = ped.VendorQty,
                                                                                IsTaxApply = ped.IsTaxApply,
                                                                                TaxAmount = ped.TaxAmount,
                                                                                SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                                                UOMType = cstuomt.MeasureTypeName,
                                                                                VendorUOMType = uomt.MeasureTypeName
                                                                            }).ToList();
                    List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 };
                    changeOrderRequestItemViewModel.ChangeOrderFleetAssets = (from p in db.ChangeOrderAssetDetail
                                                                              join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                              join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                              from uomcst in cc.DefaultIfEmpty()
                                                                              where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                              join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                              where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                              join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                              from po in bb.DefaultIfEmpty()
                                                                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                              from ac in aa.DefaultIfEmpty()
                                                                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                                                              && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                              && ast.IsDeleted == false
                                                                              join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                              from cstuomt in cst.DefaultIfEmpty()
                                                                              where p.ChangeOrderRequestId == idToLoadChangeOrder && p.TabType == "Fleet" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                              select new ChangeOrderAssetDetailViewModel
                                                                              {
                                                                                  Id = p.Id,
                                                                                  ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                                  ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                                  TabType = p.TabType,
                                                                                  AssignAssetId = p.AssignAssetId,
                                                                                  Qty = p.Qty,
                                                                                  RawUnitCost = p.RawUnitCost,
                                                                                  TotalCost = p.TotalCost,
                                                                                  CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                                  ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                                  UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                                  TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                                  IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                                  CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                  AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                                  AdditionalCost = p.AdditionalCost,
                                                                                  VendorQty = p.VendorQty,
                                                                                  IsTaxApply = p.IsTaxApply,
                                                                                  TaxAmount = p.TaxAmount,
                                                                                  SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                                  AssetUOMType = cstuomt.MeasureTypeName
                                                                              }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderEquipmentAssets = (from p in db.ChangeOrderAssetDetail
                                                                                  join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                                  join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                                  from uomcst in cc.DefaultIfEmpty()
                                                                                  where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                                  join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                                  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                                  where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                  join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                                  from po in bb.DefaultIfEmpty()
                                                                                  join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                                  from ac in aa.DefaultIfEmpty()
                                                                                  where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
                                                                                  && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                                  && ast.IsDeleted == false
                                                                                  join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                                  from cstuomt in cst.DefaultIfEmpty()
                                                                                  where p.ChangeOrderRequestId == idToLoadChangeOrder && p.TabType == "Equipment" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                                  select new ChangeOrderAssetDetailViewModel
                                                                                  {
                                                                                      Id = p.Id,
                                                                                      ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                                      ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                                      TabType = p.TabType,
                                                                                      AssignAssetId = p.AssignAssetId,
                                                                                      Qty = p.Qty,
                                                                                      RawUnitCost = p.RawUnitCost,
                                                                                      TotalCost = p.TotalCost,
                                                                                      CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                                      ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                                      UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                                      TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                                      IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                                      CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                      AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                                      AdditionalCost = p.AdditionalCost,
                                                                                      VendorQty = p.VendorQty,
                                                                                      IsTaxApply = p.IsTaxApply,
                                                                                      TaxAmount = p.TaxAmount,
                                                                                      SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                                      AssetUOMType = cstuomt.MeasureTypeName
                                                                                  }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderHaulAssets = (from p in db.ChangeOrderAssetDetail
                                                                             join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                             join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                             from uomcst in cc.DefaultIfEmpty()
                                                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                             join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                             where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                             join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                             from po in bb.DefaultIfEmpty()
                                                                             join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                             from ac in aa.DefaultIfEmpty()
                                                                             where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower().Trim() == "haul"
                                                                             && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                             && ast.IsDeleted == false
                                                                             join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                             from cstuomt in cst.DefaultIfEmpty()
                                                                             where p.ChangeOrderRequestId == idToLoadChangeOrder && p.TabType == "Haul" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                             select new ChangeOrderAssetDetailViewModel
                                                                             {
                                                                                 Id = p.Id,
                                                                                 ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                                 ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                                 TabType = p.TabType,
                                                                                 AssignAssetId = p.AssignAssetId,
                                                                                 Qty = p.Qty,
                                                                                 RawUnitCost = p.RawUnitCost,
                                                                                 TotalCost = p.TotalCost,
                                                                                 CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                                 ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                                 UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                                 TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                                 IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                                 CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                 AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                                 AdditionalCost = p.AdditionalCost,
                                                                                 VendorQty = p.VendorQty,
                                                                                 IsTaxApply = p.IsTaxApply,
                                                                                 TaxAmount = p.TaxAmount,
                                                                                 SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                                 AssetUOMType = cstuomt.MeasureTypeName
                                                                             }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderServiceAssets = (from p in db.ChangeOrderAssetDetail
                                                                                join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                                join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                                from uomcst in cc.DefaultIfEmpty()
                                                                                where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                                join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                                join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                                where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                                from po in bb.DefaultIfEmpty()
                                                                                join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                                from ac in aa.DefaultIfEmpty()
                                                                                where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "service"
                                                                                && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                                && ast.IsDeleted == false
                                                                                join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                                from cstuomt in cst.DefaultIfEmpty()
                                                                                where p.ChangeOrderRequestId == idToLoadChangeOrder && p.TabType == "Service" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                                select new ChangeOrderAssetDetailViewModel
                                                                                {
                                                                                    Id = p.Id,
                                                                                    ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                                    ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                                    TabType = p.TabType,
                                                                                    AssignAssetId = p.AssignAssetId,
                                                                                    Qty = p.Qty,
                                                                                    RawUnitCost = p.RawUnitCost,
                                                                                    TotalCost = p.TotalCost,
                                                                                    CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                                    ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                                    UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                                    TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                                    IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                                    CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                    AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                                    AdditionalCost = p.AdditionalCost,
                                                                                    VendorQty = p.VendorQty,
                                                                                    IsTaxApply = p.IsTaxApply,
                                                                                    TaxAmount = p.TaxAmount,
                                                                                    SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                                    AssetUOMType = cstuomt.MeasureTypeName
                                                                                }).ToList();
                    changeOrderRequestItemViewModel.ChangeOrderMaterialAssets = (from p in db.ChangeOrderAssetDetail
                                                                                 join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                                 join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                                 from uomcst in cc.DefaultIfEmpty()
                                                                                 where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                                 join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                                 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                                 where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                 join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                                 from po in bb.DefaultIfEmpty()
                                                                                 join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                                 from ac in aa.DefaultIfEmpty()
                                                                                 where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
                                                                                 && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                                 && ast.IsDeleted == false
                                                                                 join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                                                 from cstuomt in cst.DefaultIfEmpty()
                                                                                 where p.ChangeOrderRequestId == idToLoadChangeOrder && p.TabType == "Material" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                                                 select new ChangeOrderAssetDetailViewModel
                                                                                 {
                                                                                     Id = p.Id,
                                                                                     ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                                     ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                                     TabType = p.TabType,
                                                                                     AssignAssetId = p.AssignAssetId,
                                                                                     Qty = p.Qty,
                                                                                     RawUnitCost = p.RawUnitCost,
                                                                                     TotalCost = p.TotalCost,
                                                                                     CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                                     ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                                     UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                                     TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                                     IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                                     CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                                     AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                                     AdditionalCost = p.AdditionalCost,
                                                                                     VendorQty = p.VendorQty,
                                                                                     IsTaxApply = p.IsTaxApply,
                                                                                     TaxAmount = p.TaxAmount,
                                                                                     SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                                     AssetUOMType = cstuomt.MeasureTypeName
                                                                                 }).ToList();
                    changeOrderRequestItemViewModel.ListOfBidClass = (from cst in db.BidClassMaster
                                                                      where cst.Status == (int)StatusEnum.Active
                                                                      orderby cst.BidClassName
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = cst.BidClassName,
                                                                          Value = cst.BidClassId.ToString(),
                                                                      }).ToList();
                    changeOrderRequestItemViewModel.ListOfBidItem = (from cst in db.BidItemMaster
                                                                     where cst.Status == (int)StatusEnum.Active
                                                                     && cst.BidClassId == changeOrderBidItemDetail.BidClassId
                                                                     orderby cst.BidItemName
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = cst.BidItemName,
                                                                         Value = cst.BidItemId.ToString(),
                                                                     }).ToList();
                    changeOrderRequestItemViewModel.ListOfSaveAsTemplate = yesNoList;
                    changeOrderRequestItemViewModel.ListOfTemplate = (from cst in db.ChangeOrderRequestTemplates
                                                                      orderby cst.TemplateName
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = cst.TemplateName,
                                                                          Value = cst.Id.ToString(),
                                                                      }).ToList();
                }
                response.Data = changeOrderRequestItemViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo EditChangeOrderJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Edit ChangeOrder Job Items failed.";
            }
            return response;
        }

        public ApiResponseModel DeleteChangeOrderJobBid(Guid jobBidId, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ChangeOrderBidItemDetail changeOrderBidItemDetail = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.Id == jobBidId);
                if (changeOrderBidItemDetail != null)
                {
                    ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ApprovedStatus != (int)ApprovedStatusEnum.Pending && p.ChangeOrderId == changeOrderBidItemDetail.ChangeOrderRequestId);
                    if (changeOrderRequest != null)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "Only pending Change Orders's Job Bid deleted!";
                        return response;
                    }

                    using IDbContextTransaction transaction = db.Database.BeginTransaction();
                    try
                    {
                        List<ChangeOrderEquipmentDetail> changeOrderEquipmentDetails = db.ChangeOrderEquipmentDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderEquipmentDetails != null && changeOrderEquipmentDetails.Count > 0)
                        {
                            db.ChangeOrderEquipmentDetail.RemoveRange(changeOrderEquipmentDetails);
                            db.SaveChanges();
                        }
                        List<ChangeOrderHaulDetail> changeOrderHaulDetails = db.ChangeOrderHaulDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderHaulDetails != null && changeOrderHaulDetails.Count > 0)
                        {
                            db.ChangeOrderHaulDetail.RemoveRange(changeOrderHaulDetails);
                            db.SaveChanges();
                        }
                        List<ChangeOrderServiceDetail> changeOrderServiceDetails = db.ChangeOrderServiceDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderServiceDetails != null && changeOrderServiceDetails.Count > 0)
                        {
                            db.ChangeOrderServiceDetail.RemoveRange(changeOrderServiceDetails);
                            db.SaveChanges();
                        }
                        List<ChangeOrderMaterialDetail> changeOrderMaterialDetails = db.ChangeOrderMaterialDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderMaterialDetails != null && changeOrderMaterialDetails.Count > 0)
                        {
                            db.ChangeOrderMaterialDetail.RemoveRange(changeOrderMaterialDetails);
                            db.SaveChanges();
                        }
                        List<ChangeOrderEmployeeDetail> changeOrderEmployeeDetails = db.ChangeOrderEmployeeDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderEmployeeDetails != null && changeOrderEmployeeDetails.Count > 0)
                        {
                            db.ChangeOrderEmployeeDetail.RemoveRange(changeOrderEmployeeDetails);
                            db.SaveChanges();
                        }
                        List<ChangeOrderFleetDetail> changeOrderFleetDetail = db.ChangeOrderFleetDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderFleetDetail != null && changeOrderFleetDetail.Count > 0)
                        {
                            db.ChangeOrderFleetDetail.RemoveRange(changeOrderFleetDetail);
                            db.SaveChanges();
                        }

                        #region Delete All Tab Asset
                        List<ChangeOrderAssetDetail> changeOrderAssetDetail = db.ChangeOrderAssetDetail.Where(p => p.ChangeOrderBidItemDetailId == changeOrderBidItemDetail.Id).ToList();
                        if (changeOrderAssetDetail != null && changeOrderAssetDetail.Count > 0)
                        {
                            db.ChangeOrderAssetDetail.RemoveRange(changeOrderAssetDetail);
                            db.SaveChanges();
                        }
                        #endregion

                        #region MyRegion
                        ChangeOrderRequest updateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderBidItemDetail.ChangeOrderRequestId);
                        if (updateChangeOrder != null)
                        {
                            updateChangeOrder.TotalRawUnitCost = updateChangeOrder.TotalRawUnitCost - (changeOrderBidItemDetail.BidItemQty * changeOrderBidItemDetail.RawUnitCost);
                            updateChangeOrder.TotalPriceToCustomer = updateChangeOrder.TotalPriceToCustomer - changeOrderBidItemDetail.TotalPrice;
                            updateChangeOrder.UpdatedDate = DateTime.Now;
                            updateChangeOrder.UpdatedBy = userId;
                            db.SaveChanges();
                        }
                        #endregion

                        db.ChangeOrderBidItemDetail.Remove(changeOrderBidItemDetail);

                        db.SaveChanges();
                        transaction.Commit();

                        response.Message = $"Bid Job {CommonString.DeleteMsg}";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.LogError($"ChangeOrderRequestRepo DeleteChangeOrderJobBid - {ex}");
                        response.Code = (int)HttpStatusCode.InternalServerError;
                        response.Message = $"Bid Job {CommonString.DeleteFailedMsg}";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo DeleteChangeOrderJobBid - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Job {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetQuoteDetail(Guid changeOrderId, bool isSubTotalOnly, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    if (changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{changeOrderRequest.ChangeOrderName} is rejected.";
                        return response;
                    }
                    if (changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Pending || changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{changeOrderRequest.ChangeOrderName} status is {changeOrderRequest.ApprovedStatus} but not approved yet.";
                        return response;
                    }
                    Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == changeOrderRequest.CustomerId);
                    CustomerForeman customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == changeOrderRequest.CustomerForemanId);
                    ChangeOrderQuoteFormatViewModel quoteFormatViewModel = new ChangeOrderQuoteFormatViewModel
                    {
                        ProjectId = changeOrderRequest.ProjectId,
                        ChangeOrderId = changeOrderRequest.ChangeOrderId,
                        ChangeOrderName = changeOrderRequest.ChangeOrderName,
                        CustomerName = customer != null ? customer.CustomerName : "",
                        CustomerRelativeName = customerForeman != null ? customerForeman.FirstName + ' ' + customerForeman.LastName : "",
                        CreatedDate = DateTime.Now.ToString("MMM dd,yyyy"),
                        StartingDate = changeOrderRequest.StartDate.HasValue ? changeOrderRequest.StartDate.Value.ToString("MMM dd,yyyy") : "",
                        From = currentUserName,
                        CustomerReceiveDate = changeOrderRequest.UpdatedDate.HasValue ? changeOrderRequest.UpdatedDate.Value.ToString("MMM dd,yyyy") : "",
                        Phone = customer.Phone,
                        Email = customer.Email,
                        AddendumReceived = "None",
                        AcceptedBy = changeOrderRequest.ApprovedBy
                    };
                    List<ChangeOrderRequestBidItemListViewModel> changeOrderbidItemDetails = new List<ChangeOrderRequestBidItemListViewModel>();
                    if (isSubTotalOnly)
                    {
                        changeOrderbidItemDetails = (from pbi in db.ChangeOrderBidItemDetail
                                                     join bcm in db.BidClassMaster on pbi.BidClassId equals bcm.BidClassId
                                                     join bim in db.BidItemMaster on pbi.BidItemId equals bim.BidItemId
                                                     where pbi.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId
                                                     select new ChangeOrderRequestBidItemListViewModel()
                                                     {
                                                         Id = pbi.Id,
                                                         ChangeOrderId = pbi.ChangeOrderRequestId,
                                                         BidClassId = pbi.BidClassId,
                                                         BidClassNo = bcm.BidClassNo,
                                                         BidClassName = bcm.BidClassName,
                                                         BidItemId = pbi.BidItemId,
                                                         BidItemNo = bim.BidItemNo,
                                                         BidItemName = bim.BidItemName,
                                                         BidItemQty = pbi.BidItemQty,
                                                         RawUnitCost = pbi.RawUnitCost,
                                                         UnitPrice = pbi.UnitPrice,
                                                         TotalPrice = pbi.TotalPrice,
                                                     }).ToList();
                    }
                    else
                    {
                        changeOrderbidItemDetails = (from pbi in db.ChangeOrderBidItemDetail
                                                     join bcm in db.BidClassMaster on pbi.BidClassId equals bcm.BidClassId
                                                     join bim in db.BidItemMaster on pbi.BidItemId equals bim.BidItemId
                                                     where pbi.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId
                                                     select new ChangeOrderRequestBidItemListViewModel()
                                                     {
                                                         Id = pbi.Id,
                                                         ChangeOrderId = pbi.ChangeOrderRequestId,
                                                         BidClassId = pbi.BidClassId,
                                                         BidClassNo = bcm.BidClassNo,
                                                         BidClassName = bcm.BidClassName,
                                                         BidItemId = pbi.BidItemId,
                                                         BidItemNo = bim.BidItemNo,
                                                         BidItemName = bim.BidItemName,
                                                         BidItemQty = pbi.BidItemQty,
                                                         RawUnitCost = pbi.RawUnitCost,
                                                         UnitPrice = pbi.UnitPrice,
                                                         TotalPrice = pbi.TotalPrice,
                                                     }).ToList();
                    }
                    List<GetBidClassGroupDetailViewModel> bidClassIds =
                        (from pbi in changeOrderbidItemDetails
                         group pbi by pbi.BidClassId into bidClassIdGroup
                         select new GetBidClassGroupDetailViewModel
                         {
                             BidClassId = bidClassIdGroup.Key,
                             BidClassName = bidClassIdGroup.FirstOrDefault().BidClassName,
                             SubTotal = bidClassIdGroup.Sum(x => x.TotalPrice)
                         }).ToList();
                    ChangeOrderBidClassGroupModel bidClassGroupModel;
                    List<ChangeOrderBidClassGroupModel> bidClassGroupModels = new List<ChangeOrderBidClassGroupModel>();
                    foreach (GetBidClassGroupDetailViewModel item in bidClassIds)
                    {
                        bidClassGroupModel = new ChangeOrderBidClassGroupModel();
                        foreach (var pbi in changeOrderbidItemDetails)
                        {
                            if (item.BidClassId == pbi.BidClassId)
                            {
                                bidClassGroupModel.BidItems.Add(pbi);
                            }
                        }
                        bidClassGroupModel.BidClassName = item.BidClassName;
                        bidClassGroupModel.SubTotal = item.SubTotal;
                        bidClassGroupModels.Add(bidClassGroupModel);
                    }
                    quoteFormatViewModel.BidClasses.AddRange(bidClassGroupModels);
                    quoteFormatViewModel.Total = bidClassGroupModels.Sum(p => p.SubTotal);
                    response.Data = quoteFormatViewModel;
                    response.Message = "Get Quote Detail Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Quote Detail failed";
            }
            return response;
        }

        public ApiResponseModel SendQuoteTemplate(ChangeOrderQuoteOptionsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == request.ChangeOrderId);
                if (changeOrderRequest != null)
                {
                    if (changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{changeOrderRequest.ChangeOrderName} is rejected.so can not Send Quote.";
                        return response;
                    }
                    if (changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Pending || changeOrderRequest.ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{changeOrderRequest.ChangeOrderName} status is {changeOrderRequest.ApprovedStatus} but not approved yet.so can not Send Quote.";
                        return response;
                    }
                    Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == changeOrderRequest.CustomerId);
                    if (!string.IsNullOrEmpty(customer.Email))
                    {
                        string body = $"Hello {customer.CustomerName}, Your Change Order Quotation is Attached below.";

                        string attachmentsFolderPath = Path.Combine(_hostingEnvironment.ContentRootPath, "Resources", "Attachments");
                        if (!Directory.Exists(attachmentsFolderPath))
                            Directory.CreateDirectory(attachmentsFolderPath);
                        string fileName = changeOrderRequest.ChangeOrderName + '_' + changeOrderRequest.ChangeOrderName + ".pdf";
                        string filePath = Path.Combine(attachmentsFolderPath, fileName);
                        using (FileStream imageFile = new FileStream(filePath, FileMode.Create))
                        {
                            imageFile.Write(request.PdfFileBytes, 0, request.PdfFileBytes.Length);
                            imageFile.Flush();
                            imageFile.Close();
                            imageFile.Dispose();
                        }
                        Attachment attachment = new Attachment(filePath);
                        bool IsMailSended = _emailHelper.SendEmail(customer.Email, $"Solo Manager - Quote of {changeOrderRequest.ChangeOrderName}", body, "", attachment);
                        if (IsMailSended)
                        {
                            response.Message = "Mail is Sended to Customer's email address successfully.";
                            try
                            {
                                if (System.IO.File.Exists(filePath))
                                    System.IO.File.Delete(filePath);
                            }
                            catch
                            {
                            }
                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = "Mail Sending failed.";
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "Customer Email not found.So Can not send Quote.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo SendQuoteTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Send Quote Template failed";
            }
            return response;
        }

        public ApiResponseModel LoadChangeOrderTemplate(Guid templateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ChangeOrderRequestTemplates changeOrderTemplates = db.ChangeOrderRequestTemplates.FirstOrDefault(p => p.Id == templateId);
                if (changeOrderTemplates == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }
                decimal totalMarkupPer = 0;
                ChangeOrderRequest changeOrderRequest = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);
                if (changeOrderRequest != null)
                {
                    totalMarkupPer = changeOrderRequest.ProfitMarginPercentage + changeOrderRequest.TaxRatePercentage + changeOrderRequest.OverHeadRatePercentage + changeOrderRequest.BondRatePercentage;
                }
                ChangeOrderRequest templateChangeOrder = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderTemplates.ChangeOrderId);
                #region Rate Type Checking Display Or Not
                bool isSameCustomer = false;
                bool isRateFromMarkUpSameInBoth = false;
                if (templateChangeOrder != null)
                {
                    if (changeOrderRequest.CustomerId == templateChangeOrder.CustomerId)
                    {
                        isSameCustomer = true;
                        if (changeOrderRequest.IsRateFromMarkup == templateChangeOrder.IsRateFromMarkup)
                        {
                            isRateFromMarkUpSameInBoth = true;
                        }
                    }
                }
                else
                {
                    isSameCustomer = true;
                    isRateFromMarkUpSameInBoth = true;
                }


                #endregion Rate Type Checking Display Or Not
                ChangeOrderBidItemDetail changeOrderBidItemDetail = db.ChangeOrderBidItemDetail.FirstOrDefault(p => p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.BidClassId == changeOrderTemplates.BidClassId && p.BidItemId == changeOrderTemplates.BidItemId);


                int bidItemQty = changeOrderTemplates.BidItemQty;
                ChangeOrderRequestItemViewModel changeOrderJobItems = new ChangeOrderRequestItemViewModel();
                changeOrderJobItems.TaxApplicable = changeOrderRequest.TaxApplicable;
                changeOrderJobItems.TaxPercentage = changeOrderRequest.TaxPercentage;
                changeOrderJobItems.NetProfitMarkup = changeOrderBidItemDetail.NetProfitMarkup;
                changeOrderJobItems.NetProfitMargin = changeOrderBidItemDetail.NetProfitMargin;
                changeOrderJobItems.CustomerId = changeOrderRequest.CustomerId;

                changeOrderJobItems.ChangeOrderEmployees = (from ped in db.ChangeOrderEmployeeDetail
                                                            join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                            join usr in db.Employee on ped.EmployeeId equals usr.ID
                                                            join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId into dd
                                                            from ic in dd.DefaultIfEmpty()
                                                            where (ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved || ic == null)
                                                            join ps in db.PerDiemSetting on ped.PerDiemSettingId equals ps.Id into ee
                                                            from ps in ee.DefaultIfEmpty()
                                                            join b in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals b.Id into bb
                                                            from uomcv in bb.DefaultIfEmpty()
                                                            where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                            where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                            select new ChangeOrderEmployeeDetailViewModel
                                                            {
                                                                Id = ped.Id,
                                                                ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                EmployeeId = ped.EmployeeId,
                                                                EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                                EmployeeTitleId = ped.EmployeeTitleId,
                                                                EmployeeTitleName = ic.ItemDescription != null ? ic.ItemDescription : ps.Name,
                                                                Hours = ped.Hours,
                                                                UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UOMforCustomerAndVendorId : null,
                                                                RateTypeName = uomcv.UnitOfMeasureName,
                                                                RawUnitCost = ped.RawUnitCost,
                                                                TotalCost = ped.TotalCost,
                                                                UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                AdditionalMarkupPercentage = totalMarkupPer,
                                                                RefId = ped.RefId,
                                                                IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                                TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                                AdditionalCost = ped.AdditionalCost,
                                                                ItemCodeId = ped.ItemCodeId != null ? ped.ItemCodeId : ped.PerDiemSettingId,
                                                                ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                EmployeeItemName = ic.ItemDescription,
                                                                isPerDiemSetting = ped.PerDiemSettingId == null ? false : true,
                                                                SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                            }).ToList();
                changeOrderJobItems.ChangeOrderFleets = (from ped in db.ChangeOrderFleetDetail
                                                         join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                         join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                         join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                         where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                         from vm in bb.DefaultIfEmpty()
                                                         join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                         from uomcst in cc.DefaultIfEmpty()
                                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                         where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                         select new ChangeOrderFleetDetailViewModel
                                                         {
                                                             Id = ped.Id,
                                                             ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                             VendorId = ped.VendorId,
                                                             VendorName = vm.VendorName,
                                                             ItemCodeId = ped.ItemCodeId,
                                                             ItemDescription = ic.ItemDescription,
                                                             Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                             UOMForCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                             RateTypeName = uomcv.UnitOfMeasureName,
                                                             RawUnitCost = ped.RawUnitCost,
                                                             TotalCost = ped.TotalCost,
                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                             ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                             AdditionalMarkupPercentage = totalMarkupPer,
                                                             CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                             IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup, // Hide Show Customer UOM
                                                             AdditionalCost = ped.AdditionalCost,
                                                             VendorQty = ped.VendorQty,
                                                             IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                             TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                             ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                             SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                         }).ToList();
                changeOrderJobItems.ChangeOrderEquipments = (from ped in db.ChangeOrderEquipmentDetail
                                                             join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                             join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                             join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                             where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                             join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                             from vm in bb.DefaultIfEmpty()
                                                             join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                             from uomcst in cc.DefaultIfEmpty()
                                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                             where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                             select new ChangeOrderEquipmentDetailViewModel
                                                             {
                                                                 Id = ped.Id,
                                                                 ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                 VendorId = ped.VendorId,
                                                                 VendorName = vm.VendorName,
                                                                 ItemCodeId = ped.ItemCodeId,
                                                                 ItemDescription = ic.ItemDescription,
                                                                 Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                                 UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                 RateTypeName = uomcv.UnitOfMeasureName,
                                                                 RawUnitCost = ped.RawUnitCost,
                                                                 TotalCost = ped.TotalCost,
                                                                 UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                 TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                 CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                 ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                 AdditionalMarkupPercentage = totalMarkupPer,
                                                                 CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                 IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup, // Hide Show Customer UOM
                                                                 AdditionalCost = ped.AdditionalCost,
                                                                 VendorQty = ped.VendorQty,
                                                                 IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                                 TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                                 ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                 SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                             }).ToList();
                changeOrderJobItems.ChangeOrderHauls = (from ped in db.ChangeOrderHaulDetail
                                                        join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                        join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                        join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                        where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                        from vm in bb.DefaultIfEmpty()
                                                        join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                        from uomcst in cc.DefaultIfEmpty()
                                                        where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                        where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                        select new ChangeOrderHaulDetailViewModel
                                                        {
                                                            Id = ped.Id,
                                                            ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                            VendorId = ped.VendorId,
                                                            VendorName = vm.VendorName,
                                                            ItemCodeId = ped.ItemCodeId,
                                                            ItemDescription = ic.ItemDescription,
                                                            Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                            UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                            RateTypeName = uomcv.UnitOfMeasureName,
                                                            RawUnitCost = ped.RawUnitCost,
                                                            TotalCost = ped.TotalCost,
                                                            UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                            TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                            CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                            ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                            AdditionalMarkupPercentage = totalMarkupPer,
                                                            CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                            IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup, // Hide Show Customer UOM
                                                            AdditionalCost = ped.AdditionalCost,
                                                            VendorQty = ped.VendorQty,
                                                            IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                            TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                            ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                            SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                        }).ToList();
                changeOrderJobItems.ChangeOrderServices = (from ped in db.ChangeOrderServiceDetail
                                                           join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                           join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                           join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                           where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                           from vm in bb.DefaultIfEmpty()
                                                           join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                           from uomcst in cc.DefaultIfEmpty()
                                                           where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                           where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                           select new ChangeOrderServiceDetailViewModel
                                                           {
                                                               Id = ped.Id,
                                                               ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                               VendorId = ped.VendorId,
                                                               VendorName = vm.VendorName,
                                                               ItemCodeId = ped.ItemCodeId,
                                                               ItemDescription = ic.ItemDescription,
                                                               Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                               UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                               RateTypeName = uomcv.UnitOfMeasureName,
                                                               RawUnitCost = ped.RawUnitCost,
                                                               TotalCost = ped.TotalCost,
                                                               UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                               TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                               CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                               ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                               AdditionalMarkupPercentage = totalMarkupPer,
                                                               CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                               IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup, // Hide Show Customer UOM
                                                               AdditionalCost = ped.AdditionalCost,
                                                               VendorQty = ped.VendorQty,
                                                               IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                               TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                               ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                               SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                           }).ToList();
                changeOrderJobItems.ChangeOrderMaterials = (from ped in db.ChangeOrderMaterialDetail
                                                            join pbi in db.ChangeOrderBidItemDetail on ped.ChangeOrderBidItemDetailId equals pbi.Id
                                                            join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                            join uomcv in db.UOMforCustomerAndVendor on ped.UOMforCustomerAndVendorId equals uomcv.Id
                                                            where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                            from vm in bb.DefaultIfEmpty()
                                                            join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                            from uomcst in cc.DefaultIfEmpty()
                                                            where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                            where ped.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                            select new ChangeOrderMaterialDetailViewModel
                                                            {
                                                                Id = ped.Id,
                                                                ChangeOrderRequestId = ped.ChangeOrderRequestId,
                                                                VendorId = ped.VendorId,
                                                                VendorName = vm.VendorName,
                                                                ItemCodeId = ped.ItemCodeId,
                                                                ItemDescription = ic.ItemDescription,
                                                                Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                                UOMforCustomerAndVendorId = ped.UOMforCustomerAndVendorId,
                                                                RateTypeName = uomcv.UnitOfMeasureName,
                                                                RawUnitCost = ped.RawUnitCost,
                                                                TotalCost = ped.TotalCost,
                                                                UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                                TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                                CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                                ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                                AdditionalMarkupPercentage = totalMarkupPer,
                                                                CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup, // Hide Show Customer UOM
                                                                AdditionalCost = ped.AdditionalCost,
                                                                VendorQty = ped.VendorQty,
                                                                IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                                TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,
                                                                ChangeOrderBidItemDetailId = ped.ChangeOrderBidItemDetailId,
                                                                SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                            }).ToList();

                List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 };

                changeOrderJobItems.ChangeOrderFleetAssets = (from p in db.ChangeOrderAssetDetail
                                                              join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                              join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                              from uomcst in cc.DefaultIfEmpty()
                                                              where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                              join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                              where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                              from po in bb.DefaultIfEmpty()
                                                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                              from ac in aa.DefaultIfEmpty()
                                                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                                              && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                              && ast.IsDeleted == false
                                                              where p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.TabType == "Fleet" && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                              select new ChangeOrderAssetDetailViewModel
                                                              {
                                                                  Id = p.Id,
                                                                  ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                  ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                  TabType = p.TabType,
                                                                  AssignAssetId = p.AssignAssetId,
                                                                  Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                                  RawUnitCost = p.RawUnitCost,
                                                                  TotalCost = p.TotalCost,
                                                                  CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                  ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                  UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                  TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                  IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                  CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                  AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                  AdditionalCost = p.AdditionalCost,
                                                                  VendorQty = p.VendorQty,
                                                                  IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                                  TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                                  SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                              }).ToList();

                changeOrderJobItems.ChangeOrderEquipmentAssets = (from p in db.ChangeOrderAssetDetail
                                                                  join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                  join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                  from uomcst in cc.DefaultIfEmpty()
                                                                  where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                  join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                  where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                  from po in bb.DefaultIfEmpty()
                                                                  join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                  from ac in aa.DefaultIfEmpty()
                                                                  where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
                                                                  && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                  && ast.IsDeleted == false
                                                                  where p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.TabType == "Equipment" && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                                  select new ChangeOrderAssetDetailViewModel
                                                                  {
                                                                      Id = p.Id,
                                                                      ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                      ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                      TabType = p.TabType,
                                                                      AssignAssetId = p.AssignAssetId,
                                                                      Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                                      RawUnitCost = p.RawUnitCost,
                                                                      TotalCost = p.TotalCost,
                                                                      CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                      ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                      UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                      TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                      IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                      CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                      AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                      AdditionalCost = p.AdditionalCost,
                                                                      VendorQty = p.VendorQty,
                                                                      IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                                      TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                                      SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                  }).ToList();

                changeOrderJobItems.ChangeOrderHaulAssets = (from p in db.ChangeOrderAssetDetail
                                                             join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                             join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                             from uomcst in cc.DefaultIfEmpty()
                                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                             join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                             where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                             join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                             from po in bb.DefaultIfEmpty()
                                                             join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                             from ac in aa.DefaultIfEmpty()
                                                             where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "haul"
                                                             && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                             && ast.IsDeleted == false
                                                             where p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.TabType == "Haul" && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                             select new ChangeOrderAssetDetailViewModel
                                                             {
                                                                 Id = p.Id,
                                                                 ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                 ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                 TabType = p.TabType,
                                                                 AssignAssetId = p.AssignAssetId,
                                                                 Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                                 RawUnitCost = p.RawUnitCost,
                                                                 TotalCost = p.TotalCost,
                                                                 CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                 ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                 UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                 TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                 IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                 CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                 AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                 AdditionalCost = p.AdditionalCost,
                                                                 VendorQty = p.VendorQty,
                                                                 IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                                 TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                                 SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                             }).ToList();


                changeOrderJobItems.ChangeOrderServiceAssets = (from p in db.ChangeOrderAssetDetail
                                                                join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                from uomcst in cc.DefaultIfEmpty()
                                                                where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                from po in bb.DefaultIfEmpty()
                                                                join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                from ac in aa.DefaultIfEmpty()
                                                                where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "service"
                                                                && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                && ast.IsDeleted == false
                                                                where p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.TabType == "Service" && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                                select new ChangeOrderAssetDetailViewModel
                                                                {
                                                                    Id = p.Id,
                                                                    ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                    ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                    TabType = p.TabType,
                                                                    AssignAssetId = p.AssignAssetId,
                                                                    Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                                    RawUnitCost = p.RawUnitCost,
                                                                    TotalCost = p.TotalCost,
                                                                    CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                    ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                    UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                    TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                    IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                    CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                    AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                    AdditionalCost = p.AdditionalCost,
                                                                    VendorQty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.VendorQty : 0,
                                                                    IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                                    TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                                    SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                }).ToList();

                changeOrderJobItems.ChangeOrderMaterialAssets = (from p in db.ChangeOrderAssetDetail
                                                                 join pbi in db.ChangeOrderBidItemDetail on p.ChangeOrderBidItemDetailId equals pbi.Id
                                                                 join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                                 from uomcst in cc.DefaultIfEmpty()
                                                                 where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                                 join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                                 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                                 where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                 join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                                 from po in bb.DefaultIfEmpty()
                                                                 join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                                 from ac in aa.DefaultIfEmpty()
                                                                 where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
                                                                 && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                                 && ast.IsDeleted == false
                                                                 where p.ChangeOrderRequestId == changeOrderTemplates.ChangeOrderId && p.TabType == "Material" && pbi.BidClassId == changeOrderTemplates.BidClassId && pbi.BidItemId == changeOrderTemplates.BidItemId
                                                                 select new ChangeOrderAssetDetailViewModel
                                                                 {
                                                                     Id = p.Id,
                                                                     ChangeOrderRequestId = p.ChangeOrderRequestId,
                                                                     ChangeOrderBidItemDetailId = p.ChangeOrderBidItemDetailId,
                                                                     TabType = p.TabType,
                                                                     AssignAssetId = p.AssignAssetId,
                                                                     Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                                     RawUnitCost = p.RawUnitCost,
                                                                     TotalCost = p.TotalCost,
                                                                     CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                     ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                     UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                     TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                     IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup,
                                                                     CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                     AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                     AdditionalCost = p.AdditionalCost,
                                                                     VendorQty = p.VendorQty,
                                                                     IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                                     TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                                     SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                                 }).ToList();

                changeOrderJobItems.TemplateChangeOrderId = changeOrderTemplates.ChangeOrderId;
                changeOrderJobItems.ChangeOrderId = changeOrderId;
                changeOrderJobItems.ProfitMargin = changeOrderRequest.ProfitMarginPercentage;
                changeOrderJobItems.OverheadRate = changeOrderRequest.OverHeadRatePercentage;
                changeOrderJobItems.TaxRate = changeOrderRequest.TaxRatePercentage;
                changeOrderJobItems.BondRate = changeOrderRequest.BondRatePercentage;
                changeOrderJobItems.BidClassId = changeOrderTemplates.BidClassId;
                changeOrderJobItems.BidItemId = changeOrderTemplates.BidItemId;
                changeOrderJobItems.BidItemQty = changeOrderTemplates.BidItemQty;
                changeOrderJobItems.IsRateFromMarkup = changeOrderRequest.IsRateFromMarkup;
                changeOrderJobItems.ListOfBidClass = (from cst in db.BidClassMaster
                                                      where cst.Status == (int)StatusEnum.Active
                                                      orderby cst.BidClassName
                                                      select new SelectListItem()
                                                      {
                                                          Text = cst.BidClassName,
                                                          Value = cst.BidClassId.ToString(),
                                                      }).ToList();
                changeOrderJobItems.ListOfBidItem = (from cst in db.BidItemMaster
                                                     where cst.Status == (int)StatusEnum.Active
                                                     orderby cst.BidItemName
                                                     select new SelectListItem()
                                                     {
                                                         Text = cst.BidItemName,
                                                         Value = cst.BidItemId.ToString(),
                                                     }).ToList();
                changeOrderJobItems.ListOfSaveAsTemplate = yesNoList;
                changeOrderJobItems.ListOfTemplate = (from cst in db.ChangeOrderRequestTemplates
                                                      orderby cst.TemplateName
                                                      select new SelectListItem()
                                                      {
                                                          Text = cst.TemplateName,
                                                          Value = cst.Id.ToString(),
                                                      }).ToList();
                response.Data = changeOrderJobItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo LoadChangeOrderTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Load Change Order Template failed.";
            }
            return response;
        }

        public ApiResponseModel LoadChangeOrderTaskTemplate(Guid templateId, Guid changeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderTaskTemplate TaskTemplate = db.ChangeOrderTaskTemplate.FirstOrDefault(p => p.Id == templateId);
                if (TaskTemplate == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ChangeOrderRequestDetailViewModel projectDetail = new ChangeOrderRequestDetailViewModel
                {
                    TemplateChangeOrderId = TaskTemplate.ChangeOrderId,
                    ChangeOrderId = changeOrderId,
                    IsSaveAsDraft = false,
                    ListOfTemplate = (from m in db.ChangeOrderTaskTemplate
                                      orderby m.TemplateName
                                      select new SelectListItem
                                      {
                                          Text = m.TemplateName,
                                          Value = m.Id.ToString()
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList
                };
                db.LoadStoredProc("dbo.SP_DataTable_ChangeOrderBidItemList")
                    .WithSqlParam("changeOrderId", TaskTemplate.ChangeOrderId)
                   .ExecuteStoredProc((handler) =>
                   {
                       projectDetail.changeOrderRequestBidItemListViewModels = handler.ReadToList<ChangeOrderRequestBidItemListViewModel>().ToList();
                   });

                ChangeOrderRequest templateProject = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == TaskTemplate.ChangeOrderId);
                ChangeOrderRequest currentProject = db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == changeOrderId);

                if (templateProject.CustomerId != currentProject.CustomerId)
                {
                    projectDetail.changeOrderRequestBidItemListViewModels.ForEach(p => p.UnitPrice = 0);
                    projectDetail.changeOrderRequestBidItemListViewModels.ForEach(p => p.TotalPrice = 0);
                }
                if (templateProject.IsRateFromMarkup != currentProject.IsRateFromMarkup)
                {
                    projectDetail.changeOrderRequestBidItemListViewModels.ForEach(p => p.UnitPrice = 0);
                    projectDetail.changeOrderRequestBidItemListViewModels.ForEach(p => p.TotalPrice = 0);
                }
                if (projectDetail == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                else
                {
                    response.Data = projectDetail;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo LoadChangeOrderTaskTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Load Change Order Task Template failed.";
            }
            return response;
        }


        public ApiResponseModel GetProjectDetail(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ChangeOrderRequestViewModel projectViewModel = (from e in db.Project
                                                                where e.ProjectId == projectId
                                                                select new ChangeOrderRequestViewModel()
                                                                {
                                                                    ProjectId = e.ProjectId,
                                                                    AepartmentNoOrSiteNo = e.AepartmentNoOrSiteNo,
                                                                    CustomerId = e.CustomerId,
                                                                    LeaseLocationId = e.LeaseLocationId,
                                                                    CustomerRepresentativeId = e.CustomerForemanId,
                                                                    IsMarkupRate = e.IsRateFromMarkup,
                                                                    ProfitMarginPercentage = e.ProfitMarginPercentage,
                                                                    TaxRatePercentage = e.TaxRatePercentage,
                                                                    OverHeadRatePercentage = e.OverHeadRatePercentage,
                                                                    BondRatePercentage = e.BondRatePercentage,
                                                                    CreatedBy = e.CreatedBy,
                                                                    CreatedDate = e.CreatedDate,
                                                                    UpdatedBy = e.UpdatedBy,
                                                                    UpdatedDate = e.UpdatedDate,
                                                                    ApprovedStatus = e.ApprovedStatus,
                                                                    ApprovedBy = e.ApprovedBy,
                                                                    RejectReason = e.RejectReason,
                                                                    CustomerReceiveDate = e.CustomerReceiveDate,
                                                                    CustomerApprovedSatus = e.CustomerApprovedSatus,
                                                                    CustomerRejectReason = e.CustomerRejectReason,
                                                                    BranchLocationId = e.BranchLocationId,
                                                                    JobClassTypeId = e.JobClassTypeId,
                                                                    CustomerSalesTaxTypeId = e.CustomerSalesTaxTypeId,
                                                                    CustomTaxRatesId = e.CustomTaxRatesId,
                                                                    TaxPercentage = e.TaxPercentage,
                                                                    IsRateFromMarkup = e.IsRateFromMarkup
                                                                }).FirstOrDefault();
                if (projectViewModel != null)
                {
                    var customer = db.Customer.Where(p => p.CustomerId == projectViewModel.CustomerId).FirstOrDefault();
                    projectViewModel.EmailId = customer.Email;
                    projectViewModel.Phone = customer.Phone;
                    projectViewModel.Fax = customer.FaxNumber;
                    projectViewModel.StreetAddress = customer.Address;
                    projectViewModel.StateId = customer.StateId;
                    projectViewModel.CountyId = customer.CountyId;
                    projectViewModel.CityId = customer.CityId;
                    projectViewModel.ZipCode = customer.ZipCode;
                    projectViewModel.CustomerName = customer.CustomerName;

                    var CustomerResp = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == projectViewModel.CustomerRepresentativeId);
                    if (CustomerResp != null)
                    {
                        projectViewModel.ContactFaxNumber = CustomerResp.FaxNumber;
                        projectViewModel.ContactPhoneNumber = CustomerResp.Phone;
                        projectViewModel.ContactEmailId = CustomerResp.Email;
                    }

                    projectViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                             where ctm.Status == (int)StatusEnum.Active
                                                             orderby ctm.CustomTaxName
                                                             select new SelectListItem()
                                                             {
                                                                 Text = ctm.CustomTaxName,
                                                                 Value = ctm.Id.ToString()
                                                             }).ToList();
                    projectViewModel.ListOfCustomer = (from cst in db.Customer
                                                       where cst.Status == (int)StatusEnum.Active
                                                       orderby cst.CustomerName
                                                       select new SelectListItem()
                                                       {
                                                           Text = cst.CustomerName,
                                                           Value = cst.CustomerId.ToString(),
                                                       }).ToList();
                    projectViewModel.ListOfLeaseLocation = (from ll in db.LeaseLocation
                                                            where ll.Status == (int)StatusEnum.Active
                                                            && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            && ll.CustomerId == projectViewModel.CustomerId
                                                            orderby ll.LeaseLocationName
                                                            select new SelectListItem()
                                                            {
                                                                Text = ll.LeaseLocationName,
                                                                Value = ll.LeaseLocationId.ToString(),
                                                            }).ToList();

                    projectViewModel.ListOfState = (from lm in db.StateMaster
                                                    orderby lm.StateName
                                                    select new SelectListItem
                                                    {
                                                        Text = lm.StateName,
                                                        Value = lm.StateId.ToString(),
                                                    }).ToList();
                    projectViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                     orderby cm.CountyName
                                                     where cm.StateId == projectViewModel.StateId
                                                     select new SelectListItem
                                                     {
                                                         Text = cm.CountyName,
                                                         Value = cm.CountyId.ToString(),
                                                     }).ToList();
                    projectViewModel.ListOfCity = (from ctm in db.CityMaster
                                                   orderby ctm.CityName
                                                   where ctm.CountyId == projectViewModel.CountyId
                                                   select new SelectListItem
                                                   {
                                                       Text = ctm.CityName,
                                                       Value = ctm.CityId.ToString(),
                                                   }).ToList();
                    projectViewModel.ListOfJobClassType = (from jct in db.JobClassType
                                                           where jct.Status == (int)StatusEnum.Active
                                                           orderby jct.JobClassTypeName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = jct.JobClassTypeName,
                                                               Value = jct.JobClassTypeId.ToString(),
                                                           }).ToList();

                    projectViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                             where bl.Status == (int)StatusEnum.Active
                                                             orderby bl.BranchLocationName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = bl.BranchLocationName,
                                                                 Value = bl.BranchId.ToString(),
                                                             }).ToList();
                    projectViewModel.ListOfCustomerRepresentative = (from cst in db.CustomerForeman
                                                                     where cst.Status == (int)StatusEnum.Active
                                                                     && cst.CustomerId == projectViewModel.CustomerId
                                                                     orderby cst.FirstName + ' ' + cst.LastName
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = cst.FirstName + ' ' + cst.LastName,
                                                                         Value = cst.CustomerForemanId.ToString().ToLower(),
                                                                     }).ToList();

                    response.Data = projectViewModel;
                    response.Message = $"Get Project Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetProjectDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get Project failed.";
            }
            return response;
        }


        public ApiResponseModel ChangeOrderNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from co in db.ChangeOrderRequest
                                    where co.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby co.ChangeOrderName descending
                                    select new SelectListItem()
                                    {
                                        Text = co.ChangeOrderName.Trim(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ChangeOrderNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ChangeOrderNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ChangeOrderProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from co in db.ChangeOrderRequest
                                    join pr in db.Project on co.ProjectId equals pr.ProjectId
                                    where co.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby pr.ProjectName descending
                                    select new SelectListItem()
                                    {
                                        Text = pr.ProjectName.Trim(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ChangeOrderProjectNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderProjectNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ChangeOrderProjectNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ChangeOrderCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from p in db.ChangeOrderRequest
                                    orderby p.CustomerName descending
                                    select new SelectListItem()
                                    {
                                        Text = p.CustomerName.Trim(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ChangeOrderCustomerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderCustomerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ChangeOrderCustomerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ChangeOrderContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from p in db.ChangeOrderRequest
                                    join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                    from cr in aa.DefaultIfEmpty()
                                    orderby cr.FirstName descending
                                    select new SelectListItem()
                                    {
                                        Text = cr.FirstName.Trim() + ' ' + cr.LastName.Trim(),
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " ChangeOrderContactNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo ChangeOrderContactNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ChangeOrderContactNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetChangeOrderBilling(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ChangeOrderBillingViewModellData changeOrderBillingViewModellData = new ChangeOrderBillingViewModellData();
                List<ChangeOrderBillingViewModel> changeorderBillingLst = new List<ChangeOrderBillingViewModel>();

                #region    OLD CODE
                ////IQueryable<ChangeOrderBillingViewModel> changeOrderBillings = (from co in db.ChangeOrderRequest
                ////                                                               join p in db.Project on co.ProjectId equals p.ProjectId
                ////                                                               where co.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                               let currentProjectTotal = (from jt in db.JobTicket
                ////                                                                                          join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                          from BT in bb.DefaultIfEmpty()
                ////                                                                                          where
                ////                                                                                           jt.ChangeOrderRequestId == co.ChangeOrderId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                          && jt.BidClassId != null
                ////                                                                                          && jt.BidItemId != null
                ////                                                                                          && BT.BilingTypeName == "ChangeOrder"
                ////                                                                                          select jt.TotalJobTicketAmount).Sum()
                ////                                                               //let markupCurrentProjectTotal = p.IsRateFromMarkup == false ? currentProjectTotal : (currentProjectTotal + ((currentProjectTotal * p.ProfitMarginPercentage) / 100) + ((currentProjectTotal * p.OverHeadRatePercentage) / 100) + ((currentProjectTotal * p.TaxRatePercentage) / 100) + ((currentProjectTotal * p.BondRatePercentage) / 100))
                ////                                                               let tickets = (from a in db.JobTicket
                ////                                                                              join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                              from BT in bb.DefaultIfEmpty()
                ////                                                                              where a.ChangeOrderRequestId == co.ChangeOrderId && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved 
                ////                                                                              && a.ProjectId == co.ProjectId
                ////                                                                              && a.BidClassId != null
                ////                                                                              && a.BidItemId != null
                ////                                                                              && BT.BilingTypeName == "ChangeOrder"
                ////                                                                              select a.JobTicketId).Count()

                ////                                                               let totalBilledOut = (from a in db.JobTicket
                ////                                                                                     join id in db.JobTicketInvoiceDetail on a.JobTicketId equals id.JobTicketId
                ////                                                                                     join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                     from BT in bb.DefaultIfEmpty()
                ////                                                                                     where a.ChangeOrderRequestId == co.ChangeOrderId && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                     && a.BidClassId != null
                ////                                                                                     && a.BidItemId != null
                ////                                                                                     && BT.BilingTypeName == "ChangeOrder"
                ////                                                                                     select id.IsTaxApply ? id.Total + id.Tax : id.Total).Sum()

                ////                                                               let payrollCost = (from jt in db.JobTicket
                ////                                                                                  join jtemp in db.JobTicketEmployeeDetail on jt.JobTicketId equals jtemp.JobTicketId
                ////                                                                                  join uomcv in db.UOMforCustomerAndVendor on jtemp.UOMforCustomerAndVendorId equals uomcv.Id
                ////                                                                                  where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                  join UPS in db.UserPayrollSetting on jtemp.EmployeeId equals UPS.UserId
                ////                                                                                  join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                  from BT in bb.DefaultIfEmpty()
                ////                                                                                  where jt.ChangeOrderRequestId == co.ChangeOrderId
                ////                                                                                   && jt.ProjectId == co.ProjectId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                   && jt.JobDate.Date >= co.StartDate.Value.Date && jt.JobDate.Date <= co.TargetCompleteDate.Value.Date
                ////                                                                                   && jt.BidClassId != null
                ////                                                                                   && jt.BidItemId != null
                ////                                                                                   && BT.BilingTypeName == "ChangeOrder"
                ////                                                                                  group new { uomcv, UPS, jtemp } by jt.ProjectId into g
                ////                                                                                  select g.Sum(x =>
                ////                                                                                      x.uomcv.UnitOfMeasureName == "Daily" ? x.UPS.DayRatePayRate :
                ////                                                                                      x.uomcv.UnitOfMeasureName == "Hourly" ? x.UPS.HourlyPayRate * x.jtemp.Hours :
                ////                                                                                      x.uomcv.UnitOfMeasureName == "OverTime" ? x.UPS.HourlyPayRate * (x.UPS.OTRate == 0 ? (decimal)1 : x.UPS.OTRate) * x.jtemp.Hours :
                ////                                                                                      0 // Default value for unexpected cases
                ////                                                                                  )).FirstOrDefault()
                ////                                                               let invoiceCost = (from po in db.PurchaseOrder
                ////                                                                                  join poi in db.PurchaseOrderInvoices on po.PurchaseOrderId equals poi.PurchaseOrderId
                ////                                                                                  join vm in db.VendorMaster on poi.VendorId equals vm.Id
                ////                                                                                  join b in db.FieldTicketBilingType on po.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                  from BT in bb.DefaultIfEmpty()
                ////                                                                                  where po.ProjectId == co.ProjectId
                ////                                                                                        && BT.BilingTypeName == "ChangeOrder"
                ////                                                                                        && po.Status == (int)StatusEnum.Active
                ////                                                                                        && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                        && !db.ProcessBill
                ////                                                                                            .Where(pb => pb.Status != (int)StatusEnum.Deleted && pb.VendorName == vm.VendorName)
                ////                                                                                            .Select(pb => pb.InvoiceNo.ToLower())
                ////                                                                                            .Contains(poi.InvoiceNo.ToLower())
                ////                                                                                  group poi by po.ProjectId into g
                ////                                                                                  select g.Sum(x => x.GrandTotal)).FirstOrDefault()
                ////                                                               let openPOCost = (from po in db.PurchaseOrder
                ////                                                                                 join b in db.FieldTicketBilingType on po.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                 from BT in bb.DefaultIfEmpty()
                ////                                                                                 where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                       && po.POStatus == (int)POStatusEnum.Open
                ////                                                                                       && po.POCriteriaStatus != 0
                ////                                                                                       && po.Status != (int)StatusEnum.Deleted
                ////                                                                                       && po.ProjectId == co.ProjectId
                ////                                                                                       && BT.BilingTypeName == "ChangeOrder"
                ////                                                                                 select po.GrandTotal).Sum()
                ////                                                               orderby p.CreatedDate descending
                ////                                                               select new ChangeOrderBillingViewModel()
                ////                                                               {
                ////                                                                   ChangeOrderId = co.ChangeOrderId,
                ////                                                                   ChangeOrderName = co.ChangeOrderName,
                ////                                                                   ProjectId = p.ProjectId,
                ////                                                                   ProjectName = p.ProjectName,
                ////                                                                   ProjectTotal = (decimal)co.TotalPriceToCustomer,
                ////                                                                   ProjectCost = (decimal)co.TotalRawUnitCost,
                ////                                                                   Profitmargin = (decimal)co.TotalPriceToCustomer != 0 ? ((decimal)co.TotalPriceToCustomer - (decimal)co.TotalRawUnitCost) / (decimal)co.TotalPriceToCustomer * 100 : 0,
                ////                                                                   //CurrentProjectTotal = co.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal,
                ////                                                                   CurrentProjectTotal = currentProjectTotal ,
                ////                                                                   CurrentProjectCost = (payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0),
                ////                                                                   //ProfitMargin = (p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal) != 0 ?
                ////                                                                   //                 (((p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal) -
                ////                                                                   //                  ((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0) )) /
                ////                                                                   //                  (p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal)) * 100 : 0,//  ((CurrentProjectTotal- CurrentProjectCost) / CurrentProjectCost) * 100
                ////                                                                   ProfitMargin = (currentProjectTotal) != 0 ?
                ////                                                                                    (((currentProjectTotal) -
                ////                                                                                     ((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0))) /
                ////                                                                                     (currentProjectTotal)) * 100 : 0,//  ((CurrentProjectTotal- CurrentProjectCost) / CurrentProjectCost) * 100
                ////                                                                   //RemainingTotal = (decimal)co.TotalPriceToCustomer - (co.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal),
                ////                                                                   RemainingTotal = (decimal)co.TotalPriceToCustomer - (decimal)currentProjectTotal,
                ////                                                                   RemainingCost = (decimal)co.TotalRawUnitCost - (decimal)((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0) ), //ProjectCost-CurrentProjectCost
                ////                                                                   Tickets = tickets,
                ////                                                                   TotalBilledOut = totalBilledOut,
                ////                                                                   RemainingBillOut = (decimal)co.TotalPriceToCustomer - totalBilledOut,
                ////                                                               });
                #endregion

                db.LoadStoredProc("dbo.SP_Get_ChangeOrderBillingList")
                .ExecuteStoredProc((handler) =>
                {
                    changeorderBillingLst = handler.ReadToList<ChangeOrderBillingViewModel>().ToList();
                });

                changeorderBillingLst.ForEach(p =>
                {
                    p.CurrentProfitMargin = p.CurrentProjectTotal != 0 ? ((p.CurrentProjectTotal - p.CurrentProjectCost) / p.CurrentProjectTotal) * 100 : 0;
                    p.RemainingCost = p.RemainingCost - p.CurrentProjectCost;
                });


                var changeOrderBillings = changeorderBillingLst.AsQueryable();

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    changeOrderBillings = changeOrderBillings.ToList().AsQueryable().Where(e => e.ProjectName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                                e.ChangeOrderName.ToLower().ToString().Contains(searchRequest.searchText.ToLower()) ||
                                                e.ProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.ProjectCost.ToString().Contains(searchRequest.searchText) ||
                                                e.Profitmargin.ToString().Contains(searchRequest.searchText) ||
                                                e.CurrentProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.CurrentProjectCost.ToString().Contains(searchRequest.searchText) ||
                                                e.CurrentProfitMargin.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingCost.ToString().Contains(searchRequest.searchText) ||
                                                e.Tickets.ToString().Contains(searchRequest.searchText) ||
                                                e.TotalBilledOut.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingBillOut.ToString().Contains(searchRequest.searchText)
                                                );
                }
                changeOrderBillings = changeOrderBillings.ApplyFiltering(searchRequest.request.Filters);
                changeOrderBillingViewModellData.Total = changeOrderBillings.Count();
                changeOrderBillings = changeOrderBillings.ApplySorting(searchRequest.request.Sorts);
                changeOrderBillings = changeOrderBillings.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                changeOrderBillingViewModellData.Data = changeOrderBillings.ToList();
                response.Data = changeOrderBillingViewModellData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetProjectBilling - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBidTicketsBilledOut(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BidTicketsBilledOutViewModellData changeOrderListViewModelData = new BidTicketsBilledOutViewModellData();
                IQueryable<BidTicketsBilledOutViewModel> changeOrderBillingViews = (from co in db.ChangeOrderRequest
                                                                                    join J in db.JobTicket on co.ChangeOrderId equals J.ChangeOrderRequestId
                                                                                    where J.BidClassId != null && J.BidItemId != null && J.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                    join C in db.Customer on co.CustomerId equals C.CustomerId into aa
                                                                                    from C in aa.DefaultIfEmpty()
                                                                                    join U in db.Users on J.CreatedBy equals U.ID into bb
                                                                                    from U in bb.DefaultIfEmpty()
                                                                                    join US in db.Employee on J.SupervisorId equals US.ID into cc
                                                                                    from US in cc.DefaultIfEmpty()
                                                                                    join L in db.LeaseLocation on J.LeaseLocationId equals L.LeaseLocationId into dd
                                                                                    from L in dd.DefaultIfEmpty()
                                                                                    join BT in db.FieldTicketBilingType on J.BillingTypeId equals BT.BilingTypeId into ee
                                                                                    from BT in ee.DefaultIfEmpty()
                                                                                    join BCM in db.BidClassMaster on J.BidClassId equals BCM.BidClassId into ff
                                                                                    from BCM in ff.DefaultIfEmpty()
                                                                                    join BIM in db.BidItemMaster on J.BidItemId equals BIM.BidItemId into gg
                                                                                    from BIM in gg.DefaultIfEmpty()
                                                                                    join JCT in db.JobClassType on J.JobClassTypeId equals JCT.JobClassTypeId into hh
                                                                                    from JCT in hh.DefaultIfEmpty()
                                                                                    join k in db.ChangeOrderInvoiceJobTicketMapping on J.JobTicketId equals k.JobTicketId into kk
                                                                                    from cojtm in kk.DefaultIfEmpty()
                                                                                    where cojtm == null
                                                                                    let invoiceNo = (from JI in db.JobTicketInvoice
                                                                                                     join JID in db.JobTicketInvoiceDetail on JI.Id equals JID.JobTicketInvoiceId
                                                                                                     where JID.JobTicketId == J.JobTicketId
                                                                                                     select JI.InvoiceNo)
                                                                                        .Distinct().ToList()
                                                                                    where co.ChangeOrderId == searchRequest.Id
                                                                                    && BT.BilingTypeName == "ChangeOrder"   //If Require Then Added this line 
                                                                                    select new BidTicketsBilledOutViewModel
                                                                                    {
                                                                                        ProjectId = co.ChangeOrderId,
                                                                                        ChangeOrderId = co.ChangeOrderId,
                                                                                        JobTicketId = J.JobTicketId,
                                                                                        JobTicketNo = J.JobTicketNo,
                                                                                        ServiceDate = J.JobDate,
                                                                                        ChangeOrderName = co.ChangeOrderName,
                                                                                        CustomerName = C.CustomerName,
                                                                                        Supervisor = US.FirstName + " " + US.LastName,
                                                                                        OrderBy = U.FirstName + " " + U.LastName,
                                                                                        LeaseLocationName = L.LeaseLocationName,
                                                                                        AFENumber = J.AFENumber,
                                                                                        BilingTypeName = BT.BilingTypeName,
                                                                                        BidClassName = BCM.BidClassName,
                                                                                        BidItemName = BIM.BidItemName,
                                                                                        JobClassTypeName = JCT.JobClassTypeName,
                                                                                        InvoiceNo = string.Join(", ", invoiceNo.Distinct()),
                                                                                        InvoiceTotal = db.JobTicketInvoice
                                                                                        .Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                        .Where(j => j.JobTicketId == J.JobTicketId)
                                                                                        .Select(j => j.GrandTotal)
                                                                                        .Distinct()
                                                                                        .Sum(),
                                                                                        ProjectTotal = (decimal)co.TotalPriceToCustomer
                                                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    changeOrderBillingViews = changeOrderBillingViews.ToList().AsQueryable().Where(e => e.ChangeOrderName.ToLower().Contains(searchTextLower) ||
                                                e.JobTicketNo.ToLower().ToString().Contains(searchTextLower) ||
                                                e.CustomerName.ToLower().ToString().Contains(searchTextLower) ||
                                                e.Supervisor.ToLower().ToString().Contains(searchTextLower) ||
                                                e.OrderBy.ToLower().ToString().Contains(searchTextLower) ||
                                                e.LeaseLocationName.ToLower().ToString().Contains(searchTextLower) ||
                                               (e.AFENumber != null && e.AFENumber.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BilingTypeName != null && e.BilingTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidClassName != null && e.BidClassName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidItemName != null && e.BidItemName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.JobClassTypeName != null && e.JobClassTypeName.ToLower().ToString().Contains(searchTextLower))
                                                );
                }

                if (changeOrderBillingViews != null && changeOrderBillingViews.Count() > 0)
                {
                    changeOrderListViewModelData.InvoiceTotal = changeOrderBillingViews.ToList().Sum(p => p.InvoiceTotal);
                    changeOrderListViewModelData.ProjectTotal = changeOrderBillingViews.ToList().FirstOrDefault().ProjectTotal;
                }

                changeOrderBillingViews = changeOrderBillingViews.ApplyFiltering(searchRequest.request.Filters);
                changeOrderListViewModelData.Total = changeOrderBillingViews.Count();
                changeOrderBillingViews = changeOrderBillingViews.ApplySorting(searchRequest.request.Sorts);
                changeOrderBillingViews = changeOrderBillingViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                changeOrderListViewModelData.Data = changeOrderBillingViews.ToList();
                response.Data = changeOrderListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetBidTicketsBilledOut - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBidTicketsBilledOutAmount(Guid changeOrderId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                IQueryable<BidTicketsBilledOutAmount> changeOrderBillingViews = (from co in db.ChangeOrderRequest
                                                                                 join J in db.JobTicket on co.ChangeOrderId equals J.ChangeOrderRequestId
                                                                                 where co.ChangeOrderId == changeOrderId
                                                                                 select new BidTicketsBilledOutAmount
                                                                                 {
                                                                                     //InvoiceTotal = db.JobTicketInvoice
                                                                                     //.Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                     //.Where(j => j.JobTicketId == J.JobTicketId)
                                                                                     //.Select(j => j.GrandTotal)
                                                                                     //.Distinct()
                                                                                     //.Sum(),
                                                                                     InvoiceTotal = db.ChangeOrderInvoice.Where(p => p.ChangeOrderId == co.ChangeOrderId).Select(p => p.GrandTotal).Sum(),
                                                                                     ProjectTotal = (decimal)co.TotalPriceToCustomer,
                                                                                     InvoiceType = co.ChangeOrderInvoiceType == 1 ? "Bid Class" : "Bid Item"
                                                                                 });
                if (changeOrderBillingViews != null && changeOrderBillingViews.Count() > 0)
                {
                    BidTicketsBilledOutAmount bidTicketsBilledOutAmount = new BidTicketsBilledOutAmount();
                    //bidTicketsBilledOutAmount.InvoiceTotal = changeOrderBillingViews.ToList().Sum(p => p.InvoiceTotal);
                    bidTicketsBilledOutAmount.InvoiceTotal = changeOrderBillingViews.ToList().FirstOrDefault().InvoiceTotal;
                    bidTicketsBilledOutAmount.ProjectTotal = changeOrderBillingViews.ToList().FirstOrDefault().ProjectTotal;
                    bidTicketsBilledOutAmount.InvoiceType = changeOrderBillingViews.ToList().FirstOrDefault().InvoiceType;
                    response.Data = bidTicketsBilledOutAmount;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetBidTicketsBilledOutAmount - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetInvoiceTicketList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                SaveDoc doc = new SaveDoc();
                BidTicketsBilledOutViewModellData invoicedTicketsData = new BidTicketsBilledOutViewModellData();
                IQueryable<BidTicketsBilledOutViewModel> invoicedTickets = (from co in db.ChangeOrderRequest
                                                                            join J in db.JobTicket on co.ChangeOrderId equals J.ChangeOrderRequestId
                                                                            join C in db.Customer on co.CustomerId equals C.CustomerId into aa
                                                                            from C in aa.DefaultIfEmpty()
                                                                            join U in db.Users on J.CreatedBy equals U.ID into bb
                                                                            from U in bb.DefaultIfEmpty()
                                                                            join US in db.Employee on J.SupervisorId equals US.ID into cc
                                                                            from US in cc.DefaultIfEmpty()
                                                                            join L in db.LeaseLocation on J.LeaseLocationId equals L.LeaseLocationId into dd
                                                                            from L in dd.DefaultIfEmpty()
                                                                            join BT in db.FieldTicketBilingType on J.BillingTypeId equals BT.BilingTypeId into ee
                                                                            from BT in ee.DefaultIfEmpty()
                                                                            join BCM in db.BidClassMaster on J.BidClassId equals BCM.BidClassId into ff
                                                                            from BCM in ff.DefaultIfEmpty()
                                                                            join BIM in db.BidItemMaster on J.BidItemId equals BIM.BidItemId into gg
                                                                            from BIM in gg.DefaultIfEmpty()
                                                                            join JCT in db.JobClassType on J.JobClassTypeId equals JCT.JobClassTypeId into hh
                                                                            from JCT in hh.DefaultIfEmpty()
                                                                            join cojtm in db.ChangeOrderInvoiceJobTicketMapping on J.JobTicketId equals cojtm.JobTicketId
                                                                            join ci in db.ChangeOrderInvoice on cojtm.ChangeOrderInvoiceId equals ci.Id
                                                                            where ci.Status == (int)StatusEnum.Active
                                                                            let invoiceNo = (from JI in db.JobTicketInvoice
                                                                                             join JID in db.JobTicketInvoiceDetail on JI.Id equals JID.JobTicketInvoiceId
                                                                                             where JID.JobTicketId == J.JobTicketId
                                                                                             select JI.InvoiceNo)
                                                                                .Distinct().ToList()
                                                                            where co.ChangeOrderId == searchRequest.Id
                                                                              && BT.BilingTypeName == "ChangeOrder"
                                                                            select new BidTicketsBilledOutViewModel
                                                                            {
                                                                                ProjectId = co.ChangeOrderId,
                                                                                ChangeOrderId = co.ChangeOrderId,
                                                                                JobTicketId = J.JobTicketId,
                                                                                JobTicketNo = J.JobTicketNo,
                                                                                ServiceDate = J.JobDate,
                                                                                ChangeOrderName = co.ChangeOrderName,
                                                                                CustomerName = C.CustomerName,
                                                                                Supervisor = US.FirstName + " " + US.LastName,
                                                                                OrderBy = U.FirstName + " " + U.LastName,
                                                                                LeaseLocationName = L.LeaseLocationName,
                                                                                AFENumber = J.AFENumber,
                                                                                BilingTypeName = BT.BilingTypeName,
                                                                                BidClassName = BCM.BidClassName,
                                                                                BidItemName = BIM.BidItemName,
                                                                                JobClassTypeName = JCT.JobClassTypeName,
                                                                                //InvoiceNo = string.Join(", ", invoiceNo.Distinct()),
                                                                                InvoiceNo = ci.InvoiceNo,
                                                                                InvoiceTotal = db.JobTicketInvoice
                                                                                .Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                .Where(j => j.JobTicketId == J.JobTicketId)
                                                                                .Select(j => j.GrandTotal)
                                                                                .Distinct()
                                                                                .Sum(),
                                                                                ProjectTotal = (decimal)co.TotalPriceToCustomer,
                                                                                ProjectInvoiceId = ci.Id,
                                                                                PrintWithTicketFileName = ci.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(ci.PrintWithTicketFileName, ImageTypeEnum.ChangeOrderInvoicePDF) : "",
                                                                            }).OrderByDescending(r => r.InvoiceNo);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    invoicedTickets = invoicedTickets.ToList().AsQueryable().Where(e => e.ChangeOrderName.ToLower().Contains(searchTextLower) ||
                                                e.JobTicketNo.ToLower().ToString().Contains(searchTextLower) ||
                                                e.CustomerName.ToLower().ToString().Contains(searchTextLower) ||
                                                e.Supervisor.ToLower().ToString().Contains(searchTextLower) ||
                                                e.OrderBy.ToLower().ToString().Contains(searchTextLower) ||
                                                e.LeaseLocationName.ToLower().ToString().Contains(searchTextLower) ||
                                               (e.AFENumber != null && e.AFENumber.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BilingTypeName != null && e.BilingTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidClassName != null && e.BidClassName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidItemName != null && e.BidItemName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.JobClassTypeName != null && e.JobClassTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.InvoiceNo != null && e.InvoiceNo.ToLower().ToString().Contains(searchTextLower))
                                                );
                }

                if (invoicedTickets != null && invoicedTickets.Count() > 0)
                {
                    invoicedTicketsData.InvoiceTotal = invoicedTickets.ToList().Sum(p => p.InvoiceTotal);
                    invoicedTicketsData.ProjectTotal = invoicedTickets.ToList().FirstOrDefault().ProjectTotal;
                }

                invoicedTickets = invoicedTickets.ApplyFiltering(searchRequest.request.Filters);
                invoicedTicketsData.Total = invoicedTickets.Count();
                invoicedTickets = invoicedTickets.ApplySorting(searchRequest.request.Sorts);
                invoicedTickets = invoicedTickets.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                invoicedTicketsData.Data = invoicedTickets.ToList();
                response.Data = invoicedTicketsData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderRequestRepo GetInvoiceTicketList - {ex}");
                return null;
            }
        }
    }
}
