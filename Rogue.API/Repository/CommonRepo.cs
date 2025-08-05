using Hangfire;
using Intuit.Ipp.Core.Configuration;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using SendGrid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using static Rogue.Common.Enums.PayrollEnums;

namespace Rogue.API.Repository
{
    public interface ICommonRepo
    {
        /// <summary>
        /// Get First Companay Data
        /// </summary>
        /// <returns></returns>
        CompanyDataViewModel GetFirstCompanayData();

        /// <summary>
        /// Insert pay schedule detail in database.
        /// </summary>
        /// <param name="request"><see cref="PayScheduleDetail"/>The PayScheduleDetail model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveOrUpdatePayScheduleDetail(PayScheduleDetail request);

        /// <summary>
        /// Update all pay schedule based current date time
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateAllPaySchedule();

        /// <summary>
        /// Get Dynamic column visible list base on it's grid name or current user
        /// </summary>
        /// <param name="gridName">Perticular page grid identifier</param>
        /// <param name="currentUserId">Current login userid</param>
        /// <returns></returns>
        ApiResponseModel GetGridViewColumnDynamic(string gridName, Guid currentUserId);

        /// <summary>
        /// Get Dynamic column visible list for multiple grid base on it's grid name or current user
        /// </summary>
        /// <param name="gridNames">Perticular page grid names identifier</param>
        /// <param name="currentUserId">Current login userid</param>
        /// <returns></returns>
        ApiResponseModel GetMultiGridViewColumnDynamic(string gridNames, Guid currentUserId);

        /// <summary>
        /// Insert or update grid column list with visibility,displayname,sortorder etc in database.
        /// </summary>
        /// <param name="request"><see cref="AddGirdColumn"/>The GirdColumn model.</param>
        /// <param name="currentUserId">Current user login userid</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveOrUpdateColumn(AddGirdColumn request, Guid currentUserId);

        /// <summary>
        ///  Get all menu with it's link for direct redirect 
        /// </summary>
        /// <param name="menuName">For perticular menu like PurchaseOrder,JobTicket etc..</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllMenuItems(string menuName);

        /// <summary>
        /// Get all customer list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomersList();

        /// <summary>
        /// Get all customer foreman list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomerForemanList();

        /// <summary>
        /// Get all supervisir list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllSupervisorsList();

        /// <summary>
        /// Get all lease location list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllLeaseLocsList();

        /// <summary>
        /// Get all bill type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBillTypesList();

        /// <summary>
        /// Get all class type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllClassTypesList();

        /// <summary>
        /// Get all jobticket number list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTNoList();

        /// <summary>
        /// Get all jobticket order by list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTOrderBy();

        /// <summary>
        /// Get all jobticket afe list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTAFE();

        /// <summary>
        /// Get all jobticket invoice list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTInvoice();

        /// <summary>
        /// Get all city list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCity();

        /// <summary>
        /// Get all state list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllState();

        /// <summary>
        /// Get all country list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCountry();

        /// <summary>
        /// This is use for grid column employee title dropdown filter
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEmployeeTitleFilterList();

        /// <summary>
        /// Get all vendor name list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorNameList();

        /// <summary>
        /// Get all vendor id's list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorIDList();

        /// <summary>
        /// Get all vendor class type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllVendorClassTypeList();

        /// <summary>
        /// Get all payment cycle list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPaymentCycle();

        /// <summary>
        /// Get all parent account type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllParentAccountType();

        /// <summary>
        /// Get all account type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountType();

        /// <summary>
        /// Get all account sub type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountSubType();

        /// <summary>
        /// Get all account detail type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountDetailType();

        /// <summary>
        /// Get all gl name list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllGLName();

        /// <summary>
        /// Get all gl code list
        /// </summary> 
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllGLCode();

        /// <summary>
        /// Get all hauler name list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllHaulerName();

        /// <summary>
        /// Gat all gl type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllGLType();

        /// <summary>
        /// Get all item class list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllItemClass();

        /// <summary>
        /// Get all item class list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemClassByBranch(long branchId);

        /// <summary>
        /// Get all item category list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllItemCat();

        /// <summary>
        /// This is use for grid column project bid class number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidClassNumberFilter();

        /// <summary>
        /// This is use for grid column project bid class name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidClassNameFilter();

        /// <summary>
        /// This is use for grid column project bid class dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidClassFilter();

        /// <summary>
        /// This is use for grid column project bid item name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidItemNameFilter();

        /// <summary>
        /// This is use for grid column project bid item number dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidItemNumberFilter();

        /// <summary>
        /// This is use for grid column project contact name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectContactNameFilter();

        /// <summary>
        /// This is use for grid column project customer dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectCustomerNameFilter();

        /// <summary>
        /// This is use for grid column project name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectNameFilter();

        /// <summary>
        /// This is use for grid column project quote contact name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectQuoteContactNameFilter();

        /// <summary>
        /// This is use for grid column project quote customer name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectQuoteCustomerNameFilter();

        /// <summary>
        /// This is use for grid column project type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectTypeFilter();

        /// <summary>
        /// This is use for grid column project quote name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectQuoteNameFilter();

        /// <summary>
        /// This is use for grid column asset category dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssetCategoryListFilter();

        /// <summary>
        /// This is use for grid column item category dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ItemCategoryListFilter();

        /// <summary>
        /// This is use for grid column asset location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssetLocationListFilter();

        /// <summary>
        /// This is use for grid column asset brach location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AssetBrachLocationListFilter();

        /// <summary>
        /// This is use for grid column manage asset ids dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetIdsListFilter();

        /// <summary>
        /// This is use for grid column manage aseet item description dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAseetItemDescriptionListFilter();

        /// <summary>
        /// This is use for grid column manage asset brand dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetBrandListFilter();

        /// <summary>
        /// This is use for grid column manage asset purchased from dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetPurchasedFromListFilter();

        /// <summary>
        /// This is use for grid column manage asset model dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetModelListFilter();

        /// <summary>
        /// This is use for grid column manage asset serial dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetSerialListFilter();

        /// <summary>
        /// This is use for grid column manage asset branch location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetBranchLocationListFilter();

        /// <summary>
        /// This is use for grid column manage asset location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetLocationListFilter();

        /// <summary>
        /// This is use for grid column manage asset category dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetCategoryListFilter();

        /// <summary>
        /// This is use for grid column manage asset department dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetDepartmentListFilter();

        /// <summary>
        /// This is use for grid column manage asset assigned to dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetAssignedToListFilter();

        /// <summary>
        /// This is use for grid column manage asset status dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetStatusListFilter();

        /// <summary>
        /// This is use for grid column manage asset relation dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetRelationListFilter();

        /// <summary>
        /// This is use for grid column manage asset lease dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetLeaseToListFilter();

        /// <summary>
        /// This is use for grid column manage asset customer location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetCustomerLocationListFilter();

        /// <summary>
        /// This is use for grid column manage asset created by filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetCreatedByListFilter();

        /// <summary>
        /// This is use for get dashboard count like custome count etc..
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUserDashboardData();

        void CheckApprovalRequestRulesAppliedOrNot(string approvalTypeName, string recordUniqueId, Guid currentUserId, string currentUserName, bool IsUpdate);

        void ApproveRecordDirectly(object record, string approvalTypeName, string currentUserName, string recordUniqueId, Guid currentUserId, bool IsNoRuleApply, bool IsWithoutRule);

        /// <summary>
        /// This is use for in App notification for user
        /// </summary>
        /// <returns> 
        /// The boolean value Notification send or not
        /// </returns>
        bool SendInAppNotificationsForUser(SendNotificationViewModel model, List<Guid> notifyUserIds = null);

        /// <summary>
        /// This is use for in Send Approval Emails
        /// </summary>
        void SendApprovalEmail(string approvalTypeName, object record, List<Guid> notifyUserIds);

        /// <summary>
        /// This is use for Icon Notification List 
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetIconNotificationList(Guid requestedId);

        public object GetRecordBasedOnApprovalType(string approvalTypeName, string recordUniqueId);

        /// <summary>
        /// Checks the criteria status of an open purchase order (PO) based on various conditions such as billing errors, order not received, pricing errors, and markup errors.
        /// </summary>
        /// <param name="purchaseOrderId">The unique identifier of the purchase order to check.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CheckOpenPOCriteriaStatus(Guid purchaseOrderId);
        ApiResponseModel SaveOrUpdateColumnWidth(AddGridColumnRequest request, Guid currentUserId);
        DataTable ToDataTable<T>(List<T> items);
        ApiResponseModel GetCustomersByBranchIds(List<long> branchIds);
        List<SelectListItem> GetSubCustomersByParent(long parentCustomerId);

    }
    public class CommonRepo : ICommonRepo
    {
        private readonly ILogger<CommonRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailHelper _emailHelper;
        public readonly IHostEnvironment _hostingEnvironment;
        public readonly IConfiguration _configuration;
        private readonly IBillDotComRepository _billDotComRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public CommonRepo(ILogger<CommonRepo> logger, RogueDbContext _db, IHostEnvironment hostingEnvironment, IEmailHelper emailHelper, IConfiguration configuration, IBillDotComRepository billDotComRepo, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _emailHelper = emailHelper;
            _configuration = configuration;
            _billDotComRepo = billDotComRepo;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public CompanyDataViewModel GetFirstCompanayData()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                var companyDetail = (from p in db.Company
                                     join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                     from stm in aa.DefaultIfEmpty()
                                     join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                     from cunty in bb.DefaultIfEmpty()
                                     join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                     from ctymstr in cc.DefaultIfEmpty()
                                     select new CompanyDataViewModel
                                     {
                                         CompanyId = p.CompanyId,
                                         CompanyName = p.CompanyName,
                                         PhoneNo = p.PhoneNo,
                                         Address = p.Address,
                                         StateName = stm.StateName == null ? "" : stm.StateName,
                                         CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                         CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                         Email = p.Email,
                                         ZipCode = p.ZipCode,
                                         Website = p.Website,
                                         LogoImageUrl = p.LogoImageUrl
                                     }).FirstOrDefault();
                if (companyDetail != null)
                    return companyDetail;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetFirstCompanayData - {ex}");
                return null;
            }

        }

        public ApiResponseModel SaveOrUpdatePayScheduleDetail(PayScheduleDetail request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.Id = new Guid();
                db.PayScheduleDetail.Add(request);
                response.Message = "PayScheduleDetail save successfully.";
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo SaveOrUpdatePayScheduleDetail - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PayScheduleDetail failed.";
            }
            return response;
        }

        public ApiResponseModel UpdateAllPaySchedule()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var PaySchedule = db.PaySchedule.Where(p => p.Status != (int)StatusEnum.Deleted).ToList();
                foreach (var item in PaySchedule)
                {
                    if (DateTime.Now > item.CurrentPayScheduleEndDate)
                    {
                        int PayFrequencyDay = item.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? 6 : 13;
                        PayScheduleDetail payScheduleDetail = new PayScheduleDetail();
                        payScheduleDetail.PayScheduleId = item.PayScheduleId;
                        payScheduleDetail.PayScheduleStartDate = item.CurrentPayScheduleStartDate.Value.AddDays(PayFrequencyDay + 1);
                        payScheduleDetail.PayScheduleEndDate = item.CurrentPayScheduleEndDate.Value.AddDays(PayFrequencyDay + 1);
                        SaveOrUpdatePayScheduleDetail(payScheduleDetail);

                        var payschedule = db.PaySchedule.Where(p => p.PayScheduleId == item.PayScheduleId).FirstOrDefault();
                        if (payschedule != null)
                        {
                            payschedule.CurrentPayScheduleStartDate = payScheduleDetail.PayScheduleStartDate;
                            payschedule.CurrentPayScheduleEndDate = payScheduleDetail.PayScheduleEndDate;
                            db.PaySchedule.Update(payschedule);
                            db.SaveChanges();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo UpdateAllPaySchedule - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UpdateAllPaySchedule failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }


        public ApiResponseModel GetGridViewColumnDynamic(string gridName, Guid currentUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var gridViewColumnDynamicViewModel = (from p in db.GridViewColumnDynamic
                                                      where p.GridName.ToLower() == gridName.ToLower() && p.UserId == currentUserId
                                                      orderby p.SortOrder
                                                      select new GridViewColumnDynamicViewModel()
                                                      {
                                                          Id = p.Id,
                                                          GridName = p.GridName,
                                                          ColumnName = p.ColumnName,
                                                          IsVisible = p.IsVisible,
                                                          UserId = p.UserId,
                                                          DisplayName = p.DisplayName,
                                                          ColumnWidth = p.ColumnWidth,
                                                          SortOrder = p.SortOrder,
                                                          IsSortApplicable = p.IsSortApplicable,
                                                          SortDirection = p.SortDirection
                                                      }).ToList();

                if (gridViewColumnDynamicViewModel.Count > 0)
                {
                    response.Data = gridViewColumnDynamicViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GridViewColumnDynamic - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveOrUpdateColumn(AddGirdColumn request, Guid currentUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var gridcolumn = db.GridViewColumnDynamic.Where(p => p.UserId == currentUserId && p.GridName.ToLower() == request.GridName.ToLower()).ToList();

                Dictionary<string, string> existingColumnWidths = gridcolumn.ToDictionary(
       p => p.ColumnName,
       p => !string.IsNullOrEmpty(p.ColumnWidth) ? p.ColumnWidth : "80");

                Dictionary<string, bool> existingColumnSortState = gridcolumn.ToDictionary(
       p => p.ColumnName,
       p => p.IsSortApplicable ?? false);

                Dictionary<string, int> existingColumnSortDirection = gridcolumn.ToDictionary(
p => p.ColumnName,
p => p.SortDirection);

                if (gridcolumn != null && gridcolumn.Count() > 0)
                {
                    db.GridViewColumnDynamic.RemoveRange(gridcolumn);
                    db.SaveChanges();
                }

                List<GridViewColumnDynamic> gvcdmList = new List<GridViewColumnDynamic>();

                foreach (var item in request.GridColumn)
                {
                    GridViewColumnDynamic gvcdm = new GridViewColumnDynamic();

                    if (item.ColumnName != null)
                    {
                        gvcdm.Id = Guid.NewGuid();
                        gvcdm.UserId = currentUserId;
                        gvcdm.GridName = request.GridName;
                        gvcdm.ColumnName = item.ColumnName;
                        gvcdm.IsVisible = item.IsVisible;
                        gvcdm.DisplayName = item.DisplayName;
                        gvcdm.SortOrder = item.SortOrder;
                        string columnWidth = item.ColumnWidth;
                        gvcdm.ColumnWidth = string.IsNullOrEmpty(columnWidth)
         ? existingColumnWidths.GetValueOrDefault(item.ColumnName, "0") 
         : columnWidth;
                        gvcdm.IsSortApplicable = existingColumnSortState.GetValueOrDefault(item.ColumnName, false);
                        gvcdm.SortDirection = existingColumnSortDirection.GetValueOrDefault(item.ColumnName, 0);

                        gvcdmList.Add(gvcdm);
                    }
                }

                db.GridViewColumnDynamic.AddRange(gvcdmList);
                db.SaveChanges();

                var gridViewColumnDynamicViewModel = (from p in db.GridViewColumnDynamic
                                                      where p.GridName.ToLower() == request.GridName.ToLower() && p.UserId == currentUserId
                                                      orderby p.SortOrder
                                                      select new GridViewColumnDynamicViewModel()
                                                      {
                                                          Id = p.Id,
                                                          GridName = p.GridName,
                                                          ColumnName = p.ColumnName,
                                                          IsVisible = p.IsVisible,
                                                          UserId = p.UserId,
                                                          DisplayName = p.DisplayName,
                                                          SortOrder = p.SortOrder
                                                      }).ToList();

                if (gridViewColumnDynamicViewModel.Count > 0)
                {
                    response.Data = gridViewColumnDynamicViewModel;
                }

                response.Message = "Grid save successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo SaveOrUpdateColumn - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CommonRepo SaveOrUpdateColumn failed.";
            }
            return response;
        }

        public ApiResponseModel SaveOrUpdateColumnWidth(AddGridColumnRequest request, Guid currentUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var gridName = request?.GridName?.Trim().ToLower();

                var existingUserColumnMapping = db.GridViewColumnDynamic
                    .FirstOrDefault(x =>
                        x.GridName != null &&
                        gridName != null &&
                        x.GridName.Trim().ToLower() == gridName &&
                        x.UserId == currentUserId);

                if (existingUserColumnMapping == null && request.AllColumns != null)
                {
                    List<GridViewColumnDynamic> gvcdmList = new List<GridViewColumnDynamic>();
                    var sortDirection = 0;
                    var isSorted = false;
                    for (var i = 0; i < request.AllColumns.Count(); i++)
                    {
                        if (request.AllColumns[i]?.ColumnName.ToLower() == request.SortColumn?.ToLower())
                        {
                            sortDirection = request.SortDirection == "desc" ? 1 : 0;
                            isSorted = true;
                        }
                        else
                        {
                            sortDirection = 0;
                            isSorted = false;
                        }
                        GridViewColumnDynamic gvcdm = new GridViewColumnDynamic();
                        request.AllColumns[i].SortOrder = i + 1;
                        gvcdm.Id = Guid.NewGuid();
                        gvcdm.UserId = currentUserId;
                        gvcdm.GridName = request.GridName;
                        gvcdm.ColumnName = request.AllColumns[i]?.ColumnName;
                        gvcdm.IsVisible = true;
                        gvcdm.DisplayName = request.AllColumns[i]?.DisplayName;
                        gvcdm.SortOrder = request.AllColumns[i].SortOrder;
                        gvcdm.ColumnWidth = request.AllColumns[i]?.ColumnWidth;
                        gvcdm.IsSortApplicable = isSorted;
                        gvcdm.SortDirection = sortDirection;
                        if (request.AllColumns[i]?.ColumnName != null &&
    !Enum.IsDefined(typeof(RestrictedColumnsEnum), request.AllColumns[i].ColumnName?.Trim()))
                        {
                            gvcdmList.Add(gvcdm);

                        }

                    }
                    db.GridViewColumnDynamic.AddRange(gvcdmList);
                }
                else
                {
                    var gridcolumns = db.GridViewColumnDynamic.Where(p => p.UserId == currentUserId && p.GridName.ToLower() == request.GridName.ToLower()).ToList();

                    var gridcolumn = gridcolumns.Where(p => p.ColumnName == request.ColumnList?.FirstOrDefault().ColumnName).FirstOrDefault();

                    if (gridcolumn != null)
                    {
                        gridcolumn.ColumnWidth = request.ColumnList.FirstOrDefault()?.ColumnWidth;
                         if(gridcolumn.ColumnName?.ToLower() == request?.SortColumn?.ToLower())
                        {
                            gridcolumn.IsSortApplicable = true;
                            gridcolumn.SortDirection = request?.SortDirection == "desc" ? 1 : 0;
                        }
                    }

                    else if (request.ColumnList != null &&
         request.ColumnList.FirstOrDefault()?.ColumnName != null &&
         !Enum.IsDefined(typeof(RestrictedColumnsEnum), request.ColumnList.FirstOrDefault().ColumnName?.Trim()))
                    {
                        GridViewColumnDynamic gvcdm = new GridViewColumnDynamic();


                        gvcdm.Id = Guid.NewGuid();
                        gvcdm.UserId = currentUserId;
                        gvcdm.GridName = request.GridName;
                        gvcdm.ColumnName = request.ColumnList.FirstOrDefault()?.ColumnName;
                        gvcdm.IsVisible = true;
                        gvcdm.IsSortApplicable = true;
                        gvcdm.SortDirection = request.SortDirection == "desc" ? 1 : 0;
                        gvcdm.DisplayName = request.ColumnList.FirstOrDefault()?.DisplayName;
                        //gvcdm.SortOrder = item.SortOrder;
                        gvcdm.ColumnWidth = request.ColumnList.FirstOrDefault()?.ColumnWidth;
                        db.GridViewColumnDynamic.Add(gvcdm);

                    }
                    foreach (var col in gridcolumns)
                    {
                        if (request.SortColumn != null && col.ColumnName.ToLower() != request.SortColumn?.ToLower())
                        {
                            col.IsSortApplicable = false;
                            col.SortDirection = 0;
                        }
                        if (request.SortColumn == null && request.ColumnList == null)
                        {
                            col.IsSortApplicable = false;
                            col.SortDirection = 0;
                        }
                    }
                }

                db.SaveChanges();

                var gridViewColumnDynamicViewModel = (from p in db.GridViewColumnDynamic
                                                      where p.GridName.ToLower() == request.GridName.ToLower() && p.UserId == currentUserId
                                                      orderby p.SortOrder
                                                      select new GridViewColumnDynamicViewModel()
                                                      {
                                                          Id = p.Id,
                                                          GridName = p.GridName,
                                                          ColumnName = p.ColumnName,
                                                          IsVisible = p.IsVisible,
                                                          UserId = p.UserId,
                                                          DisplayName = p.DisplayName,
                                                          ColumnWidth = p.ColumnWidth,
                                                          SortOrder = p.SortOrder
                                                      }).ToList();

                if (gridViewColumnDynamicViewModel.Count > 0)
                {
                    response.Data = gridViewColumnDynamicViewModel;
                }

                response.Message = "Column width save successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo SaveOrUpdateColumnWidth - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CommonRepo SaveOrUpdateColumnWidth failed.";
            }
            return response;
        }

        public ApiResponseModel GetMultiGridViewColumnDynamic(string gridNames, Guid currentUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string[] gridNameArray = gridNames.Split(',');
                var gridViewColumnDynamicViewModel = (from p in db.GridViewColumnDynamic
                                                      where gridNameArray.Contains(p.GridName) && p.UserId == currentUserId
                                                      select new GridViewColumnDynamicViewModel()
                                                      {
                                                          Id = p.Id,
                                                          GridName = p.GridName,
                                                          ColumnName = p.ColumnName,
                                                          IsVisible = p.IsVisible,
                                                          UserId = p.UserId,
                                                          DisplayName = p.DisplayName,
                                                          ColumnWidth = p.ColumnWidth,
                                                          SortOrder = p.SortOrder,
                                                          IsSortApplicable = p.IsSortApplicable,
                                                          SortDirection = p.SortDirection
                                                      }).OrderBy(p => p.SortOrder).ThenBy(p => p.DisplayName).ToList();
                if (gridViewColumnDynamicViewModel.Count > 0)
                {
                    response.Data = gridViewColumnDynamicViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GridViewColumnDynamic - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAllMenuItems(string menuName)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfMenus = (from c in db.MenuItemLink
                                   where c.Status == (int)StatusEnum.Active
                                   && c.MenuName.Contains(menuName)
                                   orderby c.MenuName ascending
                                   select new SelectListItem()
                                   {
                                       Text = c.MenuName,
                                       Value = c.MenuLink,
                                   }).ToList();

                if (ListOfMenus == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfMenus;
                    response.Message = "MenuLinkList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllMenuItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"MenuLinkList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetUserDashboardData()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customerCount = db.Customer.Count(p => p.Status == (int)StatusEnum.Active);
                var JTUsedPOIds = db.JobTicketsPOMapping.Select(p => p.PurchaseOrderId).ToList();
                var ticketPendingForInvoice = (from jt in db.JobTicket
                                               join a in db.JobTicketInvoiceDetail on jt.JobTicketId equals a.JobTicketId into aa
                                               from jid in aa.DefaultIfEmpty()
                                               where jid == null || jid.Id == null
                                               select jt.JobTicketId).Count();
                var unbilledPurchaseOrders = (from po in db.PurchaseOrder
                                              where !JTUsedPOIds.Contains(po.PurchaseOrderId)
                                              select po.PurchaseOrderId).Count();
                var outstandingInvoices = (from JTI in db.JobTicketInvoice
                                           join RP in db.ReceivePayment on JTI.Id equals RP.InvoiceId into aa
                                           from RP in aa.DefaultIfEmpty()
                                           where RP.ReceivePaymentId == null
                                           select JTI.Id).Count();
                UserDashboardViewModel userDashboardViewModel = new UserDashboardViewModel()
                {
                    TotalCustomersCount = customerCount,
                    TicketsPendingForInvoice = ticketPendingForInvoice,
                    OutstandingInvoicesCount = outstandingInvoices,
                    UnbilledPurchaseOrders = unbilledPurchaseOrders
                };
                response.Data = userDashboardViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetUserDashboardData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserDashboardData failed.";
                response.Data = new UserDashboardViewModel();
            }
            return response;
        }

        #region Grid DDL Filter

        public ApiResponseModel GetAllCustomersList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                    orderby c.CustomerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = c.CustomerName,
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
                    response.Message = "CustomersList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllCustomersList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomersList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllCustomerForemanList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from c in db.CustomerForeman
                                    where c.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = c.FirstName + " " + c.LastName,
                                        //Value = c.CustomerForemanId.ToString(),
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
                    response.Message = "CustomerForemanList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllCustomersList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomerForemanList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllSupervisorsList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Employee // Emp title is supervisour then get user.
                                    join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                    where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                    orderby u.FirstName + ' ' + u.LastName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName + ' ' + u.LastName,
                                        //Value = u.ID.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllSupervisorsList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"SupervisorsList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllLeaseLocsList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from r in db.LeaseLocation
                                    where r.Status == (int)StatusEnum.Active
                                     && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby r.LeaseLocationName ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.LeaseLocationName,
                                        //Value = r.LeaseLocationId.ToString(),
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
                    response.Message = "LeaseLocsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllLeaseLocsList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"LeaseLocsList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllBillTypesList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from bt in db.FieldTicketBilingType
                                        //join btbm in db.BilingTypeBranchMapping on bt.BilingTypeId equals btbm.BilingTypeId
                                    where bt.Status == (int)StatusEnum.Active
                                    orderby bt.BilingTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = bt.BilingTypeName,
                                        //Value = bt.BilingTypeId.ToString(),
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
                    response.Message = "BillTypes Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllBillTypesList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BillTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllClassTypesList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from jct in db.JobClassType
                                        //join jctbm in db.JobClassTypeBranchMapping on jct.JobClassTypeId equals jctbm.JobClassTypeId
                                    where jct.Status == (int)StatusEnum.Active
                                    orderby jct.JobClassTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = jct.JobClassTypeName,
                                        //Value = jct.JobClassTypeId.ToString()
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
                    response.Message = "ClassTypes Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllClassTypesList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTNoList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from jct in db.JobTicket
                                    orderby jct.JobTicketNo ascending
                                    select new SelectListItem()
                                    {
                                        Text = jct.JobTicketNo,
                                        //Value = jct.JobTicketId.ToString()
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
                    response.Message = "ClassTypes Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllJTNoList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTOrderBy()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Employee
                                    where u.Status == (int)StatusEnum.Active && u.IsDriver == false
                                    orderby u.FirstName + ' ' + u.LastName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName + ' ' + u.LastName,
                                        //Value = u.ID.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllJTOrderBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTAFE()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.AFENumber
                                    where u.Status == (int)StatusEnum.Active && u.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    select new SelectListItem()
                                    {
                                        Text = u.AFENumberOrAFEProperty,
                                        //Value = u.AFENumberId.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllJTAFE - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTInvoice()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.JobTicketInvoice
                                    select new SelectListItem()
                                    {
                                        Text = Convert.ToString(u.InvoiceNo),
                                        //Value = u.Id.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllJTInvoice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllCity()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.CityMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.CityName,
                                        //Value = u.CityId.ToString(),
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
                    response.Message = "CityList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllCity - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CityList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllState()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.StateMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.StateName,
                                        //Value = u.StateId.ToString(),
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
                    response.Message = "StateList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllState - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"StateList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllCountry()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.CountyMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.CountyName,
                                        //Value = u.CountyId.ToString(),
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
                    response.Message = "CountryList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllCountry - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CountryList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllEmployeeTitleFilterList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.EmployeeTitle
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.EmployeeTitleName,
                                        //Value = u.EmployeeTitleId.ToString(),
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
                    response.Message = "EmployeeTitleList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllCountry - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeTitleList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorNameList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.VendorName,
                                        //Value = u.Id.ToString(),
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
                    response.Message = "VendorNameList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllVendorNameList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorNameList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorIDList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.VendorMaster
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.VendorID,
                                        //Value = u.Id.ToString(),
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
                    response.Message = "VendorIDList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllVendorIDList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorIDList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllVendorClassTypeList()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.ItemClass
                                    where u.Status == (int)StatusEnum.Active
                                    select new SelectListItem()
                                    {
                                        Text = u.ItemClassName,
                                        //Value = u.ItemClassId.ToString(),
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
                    response.Message = "VendorClassTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllVendorClassTypeList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"VendorClassTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllPaymentCycle()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.PaymentCycle
                                    where u.Status == (int)StatusEnum.Active
                                    orderby u.PaymentCycleName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.PaymentCycleName,
                                        // Value = u.PaymentCycleId.ToString(),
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
                    response.Message = "PaymentCycleList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllPaymentCycle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PaymentCycleList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        //Parent
        public ApiResponseModel GetAllParentAccountType()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from atm in db.AccountTypeMaster
                                    where atm.Status != (int)StatusEnum.Deleted && atm.ParentAccountTypeId == null
                                    orderby atm.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = atm.AccountTypeName,
                                        //Value = atm.AccountTypeId.ToString(),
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
                    response.Message = "AccountTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllAccountType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        //All
        public ApiResponseModel GetAllAccountType()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.AccountTypeMaster
                                    where u.Status == (int)StatusEnum.Active
                                    orderby u.AccountTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.AccountTypeName,
                                        //Value = u.AccountTypeId.ToString(),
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
                    response.Message = "AccountTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllAccountType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllAccountSubType()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.AccountTypeMaster
                                    where u.Status == (int)StatusEnum.Active && u.IsSubType == true
                                    orderby u.AccountTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.AccountTypeName,
                                        //Value = u.AccountTypeId.ToString(),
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
                    response.Message = "AccountTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllAccountType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllAccountDetailType()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.AccountDetailTypeMaster
                                    where u.Status == (int)StatusEnum.Active
                                    orderby u.AccountDetailTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.AccountDetailTypeName,
                                        //Value = u.AccountDetailTypeId.ToString(),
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
                    response.Message = "AccountDetailTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllAccountDetailType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountDetailTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllGLName()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.EquipmentGLCode
                                    where u.Status != (int)StatusEnum.Deleted
                                    orderby u.GLName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.GLName,
                                        //Value = u.EquipmentGLCodeId.ToString(),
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
                    response.Message = "GLNameList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllGLName - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GLNameList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllGLCode()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.EquipmentGLCode
                                    where u.Status != (int)StatusEnum.Deleted
                                    orderby u.GLCode ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.GLCode,
                                        //Value = u.EquipmentGLCodeId.ToString(),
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
                    response.Message = "GLCodeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GLCodeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel GetAllHaulerName()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Hauler
                                    where u.Status != (int)StatusEnum.Deleted
                                    orderby u.HaulerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = u.HaulerName,
                                        //Value = u.Id.ToString(),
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
                    response.Message = "HaulerList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllHaulerName - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HaulerList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllGLType()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.ExpenseType
                                    where et.Status != (int)StatusEnum.Deleted
                                    orderby et.ExpenseTypeName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.ExpenseTypeName,
                                        //Value = et.ExpenseTypeId.ToString(),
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
                    response.Message = "GLTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllGLType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GLTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllItemClass()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.ItemClass
                                    where et.Status == (int)StatusEnum.Active
                                    orderby et.ItemClassName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.ItemClassName,
                                        //Value = et.ItemClassId.ToString()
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
                    response.Message = "ItemClassList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemClassList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel GetItemClassByBranch(long branchId) 
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemClasses = (from c in db.ItemClass
                                   join jctbm in db.ItemClassBranchMapping on c.ItemClassId equals jctbm.ItemClassId
                                   where c.Status == (int)StatusEnum.Active &&
                                         jctbm.BranchId == branchId 
                                         //&&
                                         //c.QuickBookId != null
                                   orderby c.ItemClassName
                                   select new SelectListItem
                                   {
                                       Text = c.ItemClassName,
                                       Value = c.ItemClassId.ToString()
                                   }).Distinct().ToList();

                response.Data = itemClasses;
                response.Code = itemClasses.Any() ? (int)HttpStatusCode.OK : (int)HttpStatusCode.NotFound;
                response.Message = itemClasses.Any() ? "Success" : "No item classes found.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetItemClassByBranch - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch item classes.";
                response.Data = new List<SelectListItem>();
            }

            return response;
        }

        public ApiResponseModel GetAllItemCat()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.ItemCategory
                                    where et.Status == (int)StatusEnum.Active
                                    orderby et.ItemCategoryName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.ItemCategoryName,
                                        //Value = et.ItemCategoryId.ToString(),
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
                    response.Message = "ItemCatList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo GetAllItemCat - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemCatList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ProjectBidClassNumberFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.BidClassMaster
                                    where et.Status != (int)StatusEnum.Deleted
                                    orderby et.BidClassNo ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.BidClassNo,
                                        //Value = et.BidClassId.ToString(),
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
                    response.Message = "ProjectBidClassNumberList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectBidClassNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidClassNumberList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectBidClassNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.BidClassMaster
                                    where et.Status != (int)StatusEnum.Deleted
                                    orderby et.BidClassName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.BidClassName,
                                        //Value = et.BidClassId.ToString(),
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
                    response.Message = " ProjectBidClassNameList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectBidClassNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidClassNameList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectBidItemNumberFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.BidItemMaster
                                    where et.Status != (int)StatusEnum.Deleted
                                    orderby et.BidItemNo ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.BidItemNo,
                                        //Value = et.BidItemId.ToString(),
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
                    response.Message = "ProjectBidItemNumberList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectBidItemNumberFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidItemNumberList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectBidItemNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.BidItemMaster
                                    where et.Status != (int)StatusEnum.Deleted
                                    orderby et.BidItemName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.BidItemName,
                                        //Value = et.BidItemId.ToString(),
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
                    response.Message = " ProjectBidItemNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectBidClassNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidItemNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectBidClassFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from bim in db.BidItemMaster
                                    join et in db.BidClassMaster on bim.BidClassId equals et.BidClassId
                                    where bim.Status != (int)StatusEnum.Deleted
                                    orderby et.BidClassName ascending
                                    select new SelectListItem()
                                    {
                                        Text = et.BidClassNo + " - " + et.BidClassName,
                                        //Value = et.BidClassId.ToString(),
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
                    response.Message = " ProjectBidClassList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectBidClassNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidClassList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ProjectNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfItemClass = (from et in db.Project
                                       where et.ApprovedStatus == (int)ApprovedStatusEnum.Approved && et.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved
                                       orderby et.ProjectName ascending
                                       select new SelectListItem()
                                       {
                                           Text = et.ProjectName,
                                           //Value = et.ProjectId.ToString(),
                                       }).Distinct().ToList();
                ListOfItemClass = ListOfItemClass.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfItemClass == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfItemClass;
                    response.Message = "ProjectNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectCustomerNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.Project
                                    join cst in db.Customer on et.CustomerId equals cst.CustomerId
                                    where et.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby cst.CustomerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = cst.CustomerName,
                                        //Value = cst.CustomerId.ToString(),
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
                    response.Message = " ProjectCustomerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectCustomerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectCustomerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectContactNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from p in db.Project
                                    join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                    from cr in aa.DefaultIfEmpty()
                                    where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                    orderby cr.FirstName ascending
                                    select new SelectListItem()
                                    {
                                        Text = cr.FirstName + ' ' + cr.LastName,
                                        //Value = cr.CustomerForemanId.ToString(),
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
                    response.Message = " ProjectContactNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectContactNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectContactNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ProjectQuoteNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfItemClass = (from et in db.Project
                                       where et.CustomerApprovedSatus != (int)ApprovedStatusEnum.Approved
                                       orderby et.ProjectName ascending
                                       select new SelectListItem()
                                       {
                                           Text = et.ProjectName,
                                           //Value = et.ProjectId.ToString(),
                                       }).Distinct().ToList();
                ListOfItemClass = ListOfItemClass.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfItemClass == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfItemClass;
                    response.Message = "ProjectQuoteNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectQuoteNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectQuoteNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectQuoteCustomerNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from et in db.Project
                                    join cst in db.Customer on et.CustomerId equals cst.CustomerId
                                    where et.ApprovedStatus != (int)ApprovedStatusEnum.Approved
                                    orderby cst.CustomerName ascending
                                    select new SelectListItem()
                                    {
                                        Text = cst.CustomerName,
                                        //Value = cst.CustomerId.ToString(),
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
                    response.Message = " ProjectQuoteCustomerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectQuoteCustomerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectCustomerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectTypeFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = new List<SelectListItem>
                                   {
                                       new SelectListItem{ Text="Customer Price Sheet"},
                                       new SelectListItem{ Text="Markup"},
                                   };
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
                    response.Message = " ProjectQuoteCustomerNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectQuoteCustomerNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectCustomerNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ProjectQuoteContactNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from p in db.Project
                                    join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                    from cr in aa.DefaultIfEmpty()
                                    where p.ApprovedStatus != (int)ApprovedStatusEnum.Approved
                                    orderby cr.FirstName ascending
                                    select new SelectListItem()
                                    {
                                        Text = cr.FirstName + ' ' + cr.LastName,
                                        //Value = cr.CustomerForemanId.ToString(),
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
                    response.Message = " ProjectQuoteContactNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ProjectQuoteContactNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectContactNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel AssetCategoryListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ac in db.AssetCategory
                                    where ac.Status != (int)StatusEnum.Deleted
                                    orderby ac.AssetCategoryName
                                    select new SelectListItem()
                                    {
                                        Text = ac.AssetCategoryName,
                                        //Value = ac.AssetCategoryId.ToString(),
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
                    response.Message = " AssetCategoryListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo AssetCategoryListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssetCategoryListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ItemCategoryListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ac in db.AssetCategory
                                    join a in db.ItemCategory on ac.ItemCategoryId equals a.ItemCategoryId into aa
                                    from cat in aa.DefaultIfEmpty()
                                    where ac.Status != (int)StatusEnum.Deleted
                                    orderby cat.ItemCategoryName
                                    select new SelectListItem()
                                    {
                                        Text = cat.ItemCategoryName,
                                        //Value = cat.ItemCategoryId.ToString(),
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
                    response.Message = " ItemCategoryListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ItemCategoryListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemCategoryListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel AssetLocationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from al in db.AssetLocation
                                    where al.Status != (int)StatusEnum.Deleted
                                    orderby al.AssetLocationName
                                    select new SelectListItem()
                                    {
                                        Text = al.AssetLocationName,
                                        //Value = al.AssetLocationId.ToString(),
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
                    response.Message = " AssetLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo AssetLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssetLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel AssetBrachLocationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from al in db.AssetLocation
                                    join bl in db.BranchLocation on al.BranchLocationId equals bl.BranchId
                                    where al.Status != (int)StatusEnum.Deleted
                                    orderby bl.BranchLocationName
                                    select new SelectListItem()
                                    {
                                        Text = bl.BranchLocationName,
                                        //Value = bl.BranchId.ToString(),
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
                    response.Message = " AssetBrachLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo AssetBrachLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AssetBrachLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ManageAssetIdsListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.AssignAssetNo
                                    select new SelectListItem()
                                    {
                                        Text = AA.AssignAssetNo,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetIdsListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetIdsListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetIdsListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAseetItemDescriptionListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join IC in db.ItemCode on AA.ItemCodeId equals IC.ItemCodeId
                                    where AA.IsDeleted == false
                                    orderby IC.ItemDescription
                                    select new SelectListItem()
                                    {
                                        Text = IC.ItemDescription,
                                        //Value = IC.ItemCodeId.ToString(),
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
                    response.Message = " ManageAseetItemDescriptionListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAseetItemDescriptionListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAseetItemDescriptionListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetBrandListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.Make
                                    select new SelectListItem()
                                    {
                                        Text = AA.Make,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetBrandListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetBrandListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetBrandListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetPurchasedFromListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.PurchasedFrom
                                    select new SelectListItem()
                                    {
                                        Text = AA.PurchasedFrom,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetPurchasedFromListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetPurchasedFromListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetPurchasedFromListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetModelListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.Model
                                    select new SelectListItem()
                                    {
                                        Text = AA.Model,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetModelListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetModelListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetModelListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetSerialListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = AA.SerialOrVin,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetSerialListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetSerialListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetSerialListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetBranchLocationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join BL in db.BranchLocation on AA.BranchLocationId equals BL.BranchId into dd
                                    from BL in dd.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.Id
                                    select new SelectListItem()
                                    {
                                        //Text = AA.AssetEventAndStatusId == 1 ? AA.AssetEventAndStatusId == 2 ? (from COA in db.CheckOutAsset
                                        //                                                                        join BN in db.BranchLocation on COA.BranchLocationId equals BN.BranchId into aa
                                        //                                                                        from BN in aa.DefaultIfEmpty()
                                        //                                                                        where COA.AssignAssetId == AA.Id
                                        //                                                                        select BN.BranchLocationName).FirstOrDefault() : (from CIA in db.CheckInAsset
                                        //                                                                                                                          join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                        //                                                                                                                          join BN in db.BranchLocation on CIA.BranchLocationId equals BN.BranchId into aa
                                        //                                                                                                                          from BN in aa.DefaultIfEmpty()
                                        //                                                                                                                          where COA.AssignAssetId == AA.Id
                                        //                                                                                                                          select BN.BranchLocationName).FirstOrDefault() : BL.BranchLocationName,

                                        Text = AA.AssetEventAndStatusId == 1 ? (from COA in db.CheckOutAsset
                                                                                join BN in db.BranchLocation on COA.BranchLocationId equals BN.BranchId into aa
                                                                                from BN in aa.DefaultIfEmpty()
                                                                                where COA.AssignAssetId == AA.Id
                                                                                select BN.BranchLocationName).FirstOrDefault() : (AA.AssetEventAndStatusId == 2 ? (from CIA in db.CheckInAsset
                                                                                                                                                                   join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                                                                                                                                                   join BN in db.BranchLocation on CIA.BranchLocationId equals BN.BranchId into aa
                                                                                                                                                                   from BN in aa.DefaultIfEmpty()
                                                                                                                                                                   where COA.AssignAssetId == AA.Id
                                                                                                                                                                   select BN.BranchLocationName).FirstOrDefault() : BL.BranchLocationName),

                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetBranchLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetBranchLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetBranchLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetLocationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join AL in db.AssetLocation on AA.AssetLocationId equals AL.AssetLocationId into ee
                                    from AL in ee.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.Id
                                    select new SelectListItem()
                                    {
                                        //Text = AA.AssetEventAndStatusId == 1 ? AA.AssetEventAndStatusId == 2 ? (from COA in db.CheckOutAsset
                                        //                                                                        join ALN in db.AssetLocation on COA.AssetLocationId equals ALN.AssetLocationId into aa
                                        //                                                                        from ALN in aa.DefaultIfEmpty()
                                        //                                                                        where COA.AssignAssetId == AA.Id
                                        //                                                                        select ALN.AssetLocationName).FirstOrDefault() : (from CIA in db.CheckInAsset
                                        //                                                                                                                          join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                        //                                                                                                                          join ALN in db.AssetLocation on CIA.AssetLocationId equals ALN.AssetLocationId into aa
                                        //                                                                                                                          from ALN in aa.DefaultIfEmpty()
                                        //                                                                                                                          where COA.AssignAssetId == AA.Id
                                        //                                                                                                                          select ALN.AssetLocationName).FirstOrDefault() : AL.AssetLocationName,
                                        Text = AA.AssetEventAndStatusId == 1 ? (from COA in db.CheckOutAsset
                                                                                join ALN in db.AssetLocation on COA.AssetLocationId equals ALN.AssetLocationId into aa
                                                                                from ALN in aa.DefaultIfEmpty()
                                                                                where COA.AssignAssetId == AA.Id
                                                                                select ALN.AssetLocationName).FirstOrDefault() : (AA.AssetEventAndStatusId == 2 ? (from CIA in db.CheckInAsset
                                                                                                                                                                   join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                                                                                                                                                   join ALN in db.AssetLocation on CIA.AssetLocationId equals ALN.AssetLocationId into aa
                                                                                                                                                                   from ALN in aa.DefaultIfEmpty()
                                                                                                                                                                   where COA.AssignAssetId == AA.Id
                                                                                                                                                                   select ALN.AssetLocationName).FirstOrDefault() : AL.AssetLocationName),

                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetCategoryListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join CAT in db.AssetCategory on AA.AssetCategoryId equals CAT.AssetCategoryId into ff
                                    from CAT in ff.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = CAT.AssetCategoryName,
                                        //Value = CAT.AssetCategoryId.ToString(),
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
                    response.Message = " ManageAssetCategoryListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetCategoryListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetCategoryListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetDepartmentListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join DPT in db.Department on AA.DepartmentId equals DPT.DepartmentId into aa
                                    from DPT in aa.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = DPT.DepartmentName,
                                        //Value = DPT.DepartmentId.ToString(),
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
                    response.Message = " ManageAssetDepartmentListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetDepartmentListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetDepartmentListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetAssignedToListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join USR in db.Employee on AA.SupervisorId equals USR.ID into bb
                                    from USR in bb.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.Id
                                    select new SelectListItem()
                                    {
                                        //Text = AA.AssetEventAndStatusId == 1 ? AA.AssetEventAndStatusId == 2 ? (from COA in db.CheckOutAsset
                                        //                                                                        join EMP in db.Users on COA.EmployeeId equals EMP.ID into aa
                                        //                                                                        from EMP in aa.DefaultIfEmpty()
                                        //                                                                        where COA.AssignAssetId == AA.Id
                                        //                                                                        select EMP.FirstName + ' ' + EMP.LastName).FirstOrDefault() : (from CIA in db.CheckInAsset
                                        //                                                                                                                                       join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                        //                                                                                                                                       join EMP in db.Users on CIA.EmployeeId equals EMP.ID into aa
                                        //                                                                                                                                       from EMP in aa.DefaultIfEmpty()
                                        //                                                                                                                                       where COA.AssignAssetId == AA.Id
                                        //                                                                                                                                       select EMP.FirstName + ' ' + EMP.LastName).FirstOrDefault() : USR.FirstName + ' ' + USR.LastName,

                                        Text = AA.AssetEventAndStatusId == 1 ? (from COA in db.CheckOutAsset
                                                                                join EMP in db.Employee on COA.EmployeeId equals EMP.ID into aa
                                                                                from EMP in aa.DefaultIfEmpty()
                                                                                where COA.AssignAssetId == AA.Id
                                                                                select EMP.FirstName + ' ' + EMP.LastName).FirstOrDefault() : (AA.AssetEventAndStatusId == 2 ? (from CIA in db.CheckInAsset
                                                                                                                                                                                join COA in db.CheckOutAsset on CIA.CheckOutAssetId equals COA.Id
                                                                                                                                                                                join EMP in db.Employee on CIA.EmployeeId equals EMP.ID into aa
                                                                                                                                                                                from EMP in aa.DefaultIfEmpty()
                                                                                                                                                                                where COA.AssignAssetId == AA.Id
                                                                                                                                                                                select EMP.FirstName + ' ' + EMP.LastName).FirstOrDefault() : USR.FirstName + ' ' + USR.LastName),
                                        //Value = USR.ID.ToString(),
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
                    response.Message = " ManageAssetAssignedToListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetAssignedToListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetAssignedToListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetStatusListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join AES in db.AssetEventAndStatus on AA.AssetEventAndStatusId equals AES.ID into gg
                                    from AES in gg.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        //Text = AA.AssetEventAndStatusId == 0 ? "Available" : AES.Status + " " + AES.EventName,
                                        Text = AA.AssetEventAndStatusId == 0 ? "Available" : AES.Status,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetStatusListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetStatusListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetStatusListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetRelationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = AA.AssetEventAndStatusId == 11 ? "Parent" : "Child",
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetRelationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetRelationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetRelationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetLeaseToListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = AA.AssetEventAndStatusId == 11 ? (from LSA in db.LeaseStartAsset
                                                                                 join CST in db.Customer on LSA.CustomerId equals CST.CustomerId into aa
                                                                                 from CST in aa.DefaultIfEmpty()
                                                                                 where LSA.AssignAssetId == AA.Id
                                                                                 select CST.CustomerName).FirstOrDefault() : null,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetLeaseToListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetLeaseToListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetLeaseToListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetCustomerLocationListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    where AA.IsDeleted == false
                                    orderby AA.Id
                                    select new SelectListItem()
                                    {
                                        Text = AA.AssetEventAndStatusId == 11 ? (from LSA in db.LeaseStartAsset
                                                                                 join LL in db.LeaseLocation on LSA.CustomerLocationId equals LL.LeaseLocationId into aa
                                                                                 from LL in aa.DefaultIfEmpty()
                                                                                 where LSA.AssignAssetId == AA.Id
                                                                                 select LL.LeaseLocationName).FirstOrDefault() : (AA.AssetEventAndStatusId == 13 ? (from LTA in db.LeaseTransferAsset
                                                                                                                                                                    join LL in db.LeaseLocation on LTA.CustomerLocationId equals LL.LeaseLocationId into aa
                                                                                                                                                                    from LL in aa.DefaultIfEmpty()
                                                                                                                                                                    where LTA.AssignAssetId == AA.Id
                                                                                                                                                                    select LL.LeaseLocationName).FirstOrDefault() : (AA.AssetEventAndStatusId == 14 ? (from RA in db.ReserveAsset
                                                                                                                                                                                                                                                       join LL in db.LeaseLocation on RA.CustomerLocationId equals LL.LeaseLocationId into aa
                                                                                                                                                                                                                                                       from LL in aa.DefaultIfEmpty()
                                                                                                                                                                                                                                                       where RA.AssignAssetId == AA.Id
                                                                                                                                                                                                                                                       select LL.LeaseLocationName).FirstOrDefault() : null))
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetCustomerLocationListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetCustomerLocationListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetCustomerLocationListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ManageAssetCreatedByListFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from AA in db.AssignAsset
                                    join CRB in db.Users on AA.CreatedBy equals CRB.ID into cc
                                    from CRB in cc.DefaultIfEmpty()
                                    where AA.IsDeleted == false
                                    orderby AA.SerialOrVin
                                    select new SelectListItem()
                                    {
                                        Text = CRB.FirstName + ' ' + CRB.LastName,
                                        //Value = AA.Id.ToString(),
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
                    response.Message = " ManageAssetCreatedByListFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo ManageAssetCreatedByListFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ManageAssetCreatedByListFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #endregion

        #region Add Approval Request Rule
        public void CheckApprovalRequestRulesAppliedOrNot(string approvalTypeName, string recordUniqueId, Guid currentUserId, string currentUserName, bool IsUpdate)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {

                //Criteria rule Group count Order By Desc
                var approvalTypeRules = (from wr in db.WorkFlowApprovalRequest
                                         join wd in db.WorkFlowApprovalRequestDetail on wr.Id equals wd.WorkFlowApprovalRequestId
                                         join wfat in db.WorkFlowApprovalType on wr.ApprovalTypeId equals wfat.Id
                                         where wfat.ApprovalName.ToLower() == approvalTypeName.ToLower()
                                              && wr.Status == (int)StatusEnum.Active
                                         group wr by wr.Id into g
                                         select new
                                         {
                                             Count = g.Count(),
                                             WorkFlowApprovalRequestId = g.Key
                                         }).OrderByDescending(x => x.Count).ToList();

                // Handle the specific type of record (ItemCode, PO, BidItem, etc.)
                object record = GetRecordBasedOnApprovalType(approvalTypeName, recordUniqueId);

                // If Rule & Criteria Found
                if (record != null && approvalTypeRules != null && approvalTypeRules.Count > 0)
                {
                    bool isRuleApplied = false; // Track if any rule is applied

                    foreach (var rule in approvalTypeRules)
                    {
                        WorkFlowApprovalRequest approvalRequestWf = db.WorkFlowApprovalRequest.FirstOrDefault(r => r.Id == rule.WorkFlowApprovalRequestId && r.Status == (int)StatusEnum.Active);

                        var exemptedUsersList = db.WorkFlowApprovalExemptedUsers.Where(p => p.WorkFlowApprovalRequestId == approvalRequestWf.Id
                             && p.Status == (int)StatusEnum.Active).ToList();

                        // Skip if the current user is exempted
                        if (exemptedUsersList.Any() && exemptedUsersList.Select(p => p.ApproverUserId).Contains(currentUserId))
                        {
                            isRuleApplied = false;
                            break;
                        }

                        if (approvalRequestWf.IsApproversApproveOwntransactions) //then rule applied 
                        {

                            bool result = ApplyApprovalRule(approvalRequestWf, record, approvalTypeName, currentUserId, currentUserName, recordUniqueId, IsUpdate);
                            if (result)
                            {
                                isRuleApplied = true;
                                break;
                            }
                        }
                        else
                        {
                            if (approvalRequestWf.HierarchyLevel == 1)
                            {
                                if (approvalRequestWf.Approver1 == currentUserId || approvalRequestWf.AlternateApprover1 == currentUserId)
                                {
                                    ApproveRecordDirectly(record, approvalTypeName, currentUserName, recordUniqueId, currentUserId, true, false);
                                    isRuleApplied = true;   //IsApproversApproveOwntransactions rules applied
                                    break;
                                }
                                else
                                {
                                    bool result = ApplyApprovalRule(approvalRequestWf, record, approvalTypeName, currentUserId, currentUserName, recordUniqueId, IsUpdate);
                                    if (result)
                                    {
                                        isRuleApplied = true;
                                        break;
                                    }

                                }
                            }
                            else
                            {
                                bool result = ApplyApprovalRule(approvalRequestWf, record, approvalTypeName, currentUserId, currentUserName, recordUniqueId, IsUpdate);
                                if (result)
                                {
                                    isRuleApplied = true;
                                    break;
                                }
                            }
                        }
                    }

                    // If no rules are applied, directly approve the record
                    if (!isRuleApplied)
                    {
                        ApproveRecordDirectly(record, approvalTypeName, currentUserName, recordUniqueId, currentUserId, true, true);
                    }
                }
                else // If No Criteria found BUT just Rule Create
                {
                    var apltypeid = db.WorkFlowApprovalType.FirstOrDefault(r => r.ApprovalName == approvalTypeName)?.Id;

                    WorkFlowApprovalRequest approvalRequestWf = db.WorkFlowApprovalRequest.FirstOrDefault(r => r.ApprovalTypeId == apltypeid && r.Status == (int)StatusEnum.Active);

                    if (approvalRequestWf != null)
                    {
                        var exemptedUsersList = db.WorkFlowApprovalExemptedUsers.Where(p => p.WorkFlowApprovalRequestId == approvalRequestWf.Id
                             && p.Status == (int)StatusEnum.Active).ToList();

                        var criteriaStatus = new Dictionary<string, (bool hasValue, bool isMatched)>();

                        // Skip if the current user is exempted
                        if (exemptedUsersList.Any() && exemptedUsersList.Select(p => p.ApproverUserId).Contains(currentUserId))
                        {
                            ApproveRecordDirectly(record, approvalTypeName, currentUserName, recordUniqueId, currentUserId, true, false);
                        }

                        if (approvalRequestWf.IsApproversApproveOwntransactions) //then rule applied 
                        {
                            ProcessApproval(approvalRequestWf, record, currentUserId, recordUniqueId, criteriaStatus, approvalTypeName, IsUpdate);
                        }
                        else
                        {
                            if (approvalRequestWf.HierarchyLevel == 1)
                            {
                                if (approvalRequestWf.Approver1 == currentUserId || approvalRequestWf.AlternateApprover1 == currentUserId)
                                {
                                    ApproveRecordDirectly(record, approvalTypeName, currentUserName, recordUniqueId, currentUserId, true, false);
                                    //IsApproversApproveOwntransactions rules applied
                                }
                                else
                                {
                                    ProcessApproval(approvalRequestWf, record, currentUserId, recordUniqueId, criteriaStatus, approvalTypeName, IsUpdate);
                                }
                            }
                            else
                            {
                                ProcessApproval(approvalRequestWf, record, currentUserId, recordUniqueId, criteriaStatus, approvalTypeName, IsUpdate);
                            }
                        }
                    }
                    else // If No Rule Create Then Direct Approve
                    {
                        ApproveRecordDirectly(record, approvalTypeName, currentUserName, recordUniqueId, currentUserId, true, true);
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo CheckApprovalRequestRulesAppliedOrNot - {ex}");
                throw;
            }
        }

        // Method to retrieve the record based on approval type
        public object GetRecordBasedOnApprovalType(string approvalTypeName, string recordUniqueId)
        {
            using var db = _tenantDbContextFactory.Create();
            switch (approvalTypeName)
            {
                case CommonString.ItemCodeApproval:
                    return db.ItemCode.FirstOrDefault(p => p.ItemCodeId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.PurchaseOrderApproval:
                    return db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.JobTicketApproval:
                    return db.JobTicket.FirstOrDefault(p => p.JobTicketId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.ProjectQuotesApproval:
                    return db.Project.FirstOrDefault(p => p.ProjectId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.ExpenseApproval:
                    return db.Expense.FirstOrDefault(p => p.ExpenseId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.BidItemApproval:
                    return db.BidItemMaster.FirstOrDefault(p => p.BidItemId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.BidClassApproval:
                    return db.BidClassMaster.FirstOrDefault(p => p.BidClassId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.LeaseLocationApproval:
                    return db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.AFENumerApproval:
                    return db.AFENumber.FirstOrDefault(p => p.AFENumberId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.DepartmentApproval:
                    return db.Department.FirstOrDefault(p => p.DepartmentId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.GLCodeApproval:
                    return db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.ItemCategoryApproval:
                    return db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == Convert.ToInt16(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.AddItemClassApproval:
                    return db.ItemClass.FirstOrDefault(p => p.ItemClassId == Convert.ToInt16(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.JobCommissionerApproval:
                    return db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.TicketClassApproval:
                    return db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.EmployeeTitleApproval:
                    return db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.UserRolePermissionApproval:
                    return db.Role.FirstOrDefault(p => p.RoleId == Convert.ToInt64(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.CustomerRateApproval:
                    return db.CustomerPriceSheetDetail.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.OnboardingProfileApproval:
                    return db.OnboardingTemplate.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.TimeOffRequestApproval:
                    return db.TimeOffRequest.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.VendorPaymentMethodApproval:
                    return db.EquipmentPaymentMethod.FirstOrDefault(p => p.EquipmentPaymentId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.VendorApproval:
                    return db.VendorMaster.FirstOrDefault(p => p.Id == Convert.ToInt64(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.ChangeOrdersApproval:
                    return db.ChangeOrderRequest.FirstOrDefault(p => p.ChangeOrderId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.AssetLocationApproval:
                    return db.AssetLocation.FirstOrDefault(p => p.AssetLocationId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.AssetCategoryApproval:
                    return db.AssetCategory.FirstOrDefault(p => p.AssetCategoryId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.UserApproval:
                    return db.Users.FirstOrDefault(p => p.ID == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.EmployeeApproval:
                    return db.Employee.FirstOrDefault(p => p.ID == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.BillsApproval:
                    return db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.PayRaiseApproval:
                    return db.UserPayRaiseHistory.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.InvoiceApproval:
                    return db.JobTicketInvoice.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.StandAloneInvoiceApproval:
                    return db.JobTicketInvoice.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending && p.IsStandalone == true);
                case CommonString.EmployeeTransferApproval:
                    return db.EmployeeTransferHistory.FirstOrDefault(p => p.Id == Convert.ToInt64(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.AssetApproval:
                    return db.AssignAsset.FirstOrDefault(p => p.Id == Guid.Parse(recordUniqueId) && p.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                case CommonString.BundleApproval:
                    return db.Bundle.FirstOrDefault(r => r.Id == Guid.Parse(recordUniqueId) && r.ApprovedStatus == (int)ApprovedStatusEnum.Pending);
                default:
                    return null;
            }
        }

        // Method to apply approval rules for a given item rule and record
        private bool ApplyApprovalRule(WorkFlowApprovalRequest itemrule, object record, string approvalTypeName, Guid currentUserId, string currentUserName, string recordUniqueId, bool IsUpdate)
        {
            using var db = _tenantDbContextFactory.Create();
            var requestDetails = (from wrd in db.WorkFlowApprovalRequestDetail
                                  where wrd.WorkFlowApprovalRequestId == itemrule.Id
                                  && !string.IsNullOrEmpty(wrd.ApprovalCriteriaValue)
                                  && wrd.Status == (int)StatusEnum.Active
                                  group wrd by wrd.ApprovalCriteriaId into g
                                  select new
                                  {
                                      Count = g.Count(),
                                      ApprovalCriteriaId = g.Key
                                  }).OrderByDescending(x => x.Count).ToList();
            // Retrieve request details
            //var requestDetails = db.WorkFlowApprovalRequestDetail
            //                        .Where(p => p.WorkFlowApprovalRequestId == itemrule.Id
            //                                 && !string.IsNullOrEmpty(p.ApprovalCriteriaValue)
            //                                 && p.Status == (int)StatusEnum.Active))
            //                        .ToList();



            // Dictionary to track criteria and their matched status
            var criteriaStatus = new Dictionary<string, (bool hasValue, bool isMatched)>();

            foreach (var itemruledetail in requestDetails)
            {
                var approvalCriteriaValues = db.WorkFlowApprovalRequestDetail
                                               .Where(wrd => wrd.ApprovalCriteriaId == itemruledetail.ApprovalCriteriaId && wrd.WorkFlowApprovalRequestId == itemrule.Id)
                                               .ToList();

                var matchingCriteria = db.WorkFlowApprovalCriteria
                                        .FirstOrDefault(p => p.ApprovalTypeId == itemrule.ApprovalTypeId
                                                         && p.Id == itemruledetail.ApprovalCriteriaId
                                                         && p.Status == (int)StatusEnum.Active);
                if (matchingCriteria != null)
                {
                    string criteriaName = matchingCriteria.CriteriaColumnName ?? matchingCriteria.CriteriaColumnName.ToLower().Replace(" ", "");
                    string criteria = matchingCriteria.CriteriaName ?? matchingCriteria.CriteriaName.ToLower().Replace(" ", "");
                    string approvalCriteriaValue = string.Join(",", approvalCriteriaValues.Select(wrd => wrd.ApprovalCriteriaValue));
                    string approvalCriteriaOtherValue = string.Join(",", approvalCriteriaValues.Where(wrd => !string.IsNullOrWhiteSpace(wrd.ApprovalCriteriaValueOther)).Select(wrd => wrd.ApprovalCriteriaValueOther));
                    bool isRangeCriteria = matchingCriteria.IsRangeCriteria;
                    ApplyDynamicApprovalCriteria(record, isRangeCriteria, criteriaName, criteria, approvalCriteriaValue, approvalCriteriaOtherValue, criteriaStatus, approvalTypeName);

                }
            }

            // Define rules for ItemCode approval based on criteriaStatus
            return ProcessApproval(itemrule, record, currentUserId, recordUniqueId, criteriaStatus, approvalTypeName, IsUpdate);

        }

        // Dynamically apply approval criteria by checking the corresponding field on the record
        private void ApplyDynamicApprovalCriteria(object record, bool isRangeCriteria, string criteriaName, string criteria, string approvalCriteriaValue, string approvalCriteriaOtherValue, Dictionary<string, (bool hasValue, bool isMatched)> criteriaStatus, string approvalTypeName)
        {
            using var db = _tenantDbContextFactory.Create();
            if (approvalTypeName == CommonString.TicketClassApproval)
            {
                var jct = record as JobClassType;
                var jctbranch = db.JobClassTypeBranchMapping.Where(r => r.JobClassTypeId == jct.JobClassTypeId).ToList();
                if (jctbranch != null && jctbranch.Count > 0)
                {
                    var jctbl = jctbranch as List<JobClassTypeBranchMapping>;

                    // Iterate through each item in the list
                    foreach (var item in jctbl)
                    {
                        var recordType = item.GetType();
                        var property = recordType.GetProperty(criteriaName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                        if (property != null)
                        {
                            var propertyValue = property.GetValue(item)?.ToString();

                            // Check if the property value is not null or empty
                            if (!string.IsNullOrEmpty(propertyValue))
                            {
                                // Check if the property value contains the approvalCriteriaValue
                                if (propertyValue.Contains(approvalCriteriaValue))
                                {
                                    criteriaStatus[criteriaName] = (true, true);
                                    break; // Exit the loop if a match is found
                                }
                            }
                        }
                    }

                    // If no match was found, set the status to false
                    if (!criteriaStatus.ContainsKey(criteriaName))
                    {
                        criteriaStatus[criteriaName] = (false, false);
                    }

                }
            }
            else if (approvalTypeName == CommonString.PayRaiseApproval && criteriaName.ToLower() != "payrate" && criteria.ToLower() != "pay increase")
            {
                var payrise = record as UserPayRaiseHistory;
                var emp = db.Employee.FirstOrDefault(r => r.ID == payrise.UserId);

                var recordType = emp.GetType();
                var property = recordType.GetProperty(criteriaName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                if (property != null)
                {
                    var propertyValue = property.GetValue(emp)?.ToString();
                    if (!string.IsNullOrEmpty(propertyValue))
                    {
                        criteriaStatus[criteriaName] = (true, approvalCriteriaValue.Contains(propertyValue));
                    }
                    else
                    {
                        criteriaStatus[criteriaName] = (false, false);
                    }
                }
            }
            else if (approvalTypeName == CommonString.InvoiceApproval) // Job Ticket Invoice
            {
                var inv = record as JobTicketInvoice;
                var FTInv = db.JobTicketInvoiceDetail.Where(r => r.JobTicketInvoiceId == inv.Id).Select(r => r.JobTicketId).Distinct().ToList();
                if (FTInv != null && FTInv.Count > 0)
                {
                    var JT = db.JobTicket.Where(x => FTInv.Contains(x.JobTicketId)).ToList();

                    // Iterate through each item in the list
                    foreach (var item in JT)
                    {
                        var recordType = item.GetType();
                        var property = recordType.GetProperty(criteriaName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                        if (property != null)
                        {
                            var propertyValue = property.GetValue(item)?.ToString();

                            // Check if the property value is not null or empty
                            if (!string.IsNullOrEmpty(propertyValue))
                            {
                                // Check if the property value contains the approvalCriteriaValue
                                if (propertyValue.Contains(approvalCriteriaValue))
                                {
                                    criteriaStatus[criteriaName] = (true, true);
                                    break; // Exit the loop if a match is found
                                }
                            }
                        }
                    }

                    // If no match was found, set the status to false
                    if (!criteriaStatus.ContainsKey(criteriaName))
                    {
                        criteriaStatus[criteriaName] = (false, false);
                    }

                }
            }
            else
            {
                var recordType = record.GetType();
                var property = recordType.GetProperty(criteriaName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

                if (property != null)
                {
                    var propertyValue = property.GetValue(record)?.ToString();

                    if (isRangeCriteria)
                    {
                        if (!string.IsNullOrEmpty(approvalCriteriaValue) && !string.IsNullOrEmpty(approvalCriteriaOtherValue))
                        {
                            // "From-To" logic for a range
                            criteriaStatus[criteriaName] = (true, decimal.Parse(propertyValue) > decimal.Parse(approvalCriteriaValue)
                                                                && decimal.Parse(propertyValue) < decimal.Parse(approvalCriteriaOtherValue));
                        }
                        else if (!string.IsNullOrEmpty(approvalCriteriaValue) && string.IsNullOrEmpty(approvalCriteriaOtherValue))
                        {
                            // "From" logic for greater than 
                            criteriaStatus[criteriaName] = (true, decimal.Parse(propertyValue) > decimal.Parse(approvalCriteriaValue));
                        }
                        else if (string.IsNullOrEmpty(approvalCriteriaValue) && !string.IsNullOrEmpty(approvalCriteriaOtherValue))
                        {
                            // "To" logic for less than 
                            criteriaStatus[criteriaName] = (true, decimal.Parse(propertyValue) < decimal.Parse(approvalCriteriaOtherValue));
                        }
                        else
                        {
                            // Handle case where no valid criteria are provided
                            criteriaStatus[criteriaName] = (false, false);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(propertyValue))
                        {
                            criteriaStatus[criteriaName] = (true, approvalCriteriaValue.Contains(propertyValue));
                        }
                        else
                        {
                            criteriaStatus[criteriaName] = (false, false);
                        }
                    }
                }
            }
        }

        // Process approval based on criteriaStatus dictionary
        private bool ProcessApproval(WorkFlowApprovalRequest itemrule, object record, Guid currentUserId, string recordUniqueId, Dictionary<string, (bool hasValue, bool isMatched)> criteriaStatus, string approvalTypeName, bool IsUpdate)
        {
            using var db = _tenantDbContextFactory.Create();
            //if (criteriaStatus.Count <= 0) //Added this below for branchLoc & dept changes  
            //{
            //    return false;
            //}

            bool allCriteriaMatched = criteriaStatus.All(c => c.Value.hasValue && c.Value.isMatched);
            if (allCriteriaMatched || criteriaStatus.Count <= 0)
            {
                string uniqueNo = GetRecordUniqueNo(record, approvalTypeName);
                if (IsUpdate) // Already Exists
                {
                    var approvalRequestExist = db.ApprovalRequest.Where(p => p.UniqueId == recordUniqueId && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                    if (approvalRequestExist != null) // Not found in Update mode
                    {
                        if (approvalRequestExist.WorkFlowApprovalRequestId == itemrule.Id) //rule same
                        {
                            approvalRequestExist.UniqueNo = GetRecordUniqueNo(record, approvalTypeName);
                            approvalRequestExist.Approver1Date = null;
                            approvalRequestExist.ApprovedStatus1 = (int)ApprovedStatusEnum.Pending;
                            approvalRequestExist.Approver1Reason = null;
                            approvalRequestExist.Approver2Date = null;
                            approvalRequestExist.ApprovedStatus2 = (int)ApprovedStatusEnum.Draft;
                            approvalRequestExist.Approver2Reason = null;
                            approvalRequestExist.Approver3Date = null;
                            approvalRequestExist.ApprovedStatus3 = (int)ApprovedStatusEnum.Draft;
                            approvalRequestExist.Approver3Reason = null;
                            approvalRequestExist.UpdatedBy = currentUserId;
                            approvalRequestExist.UpdatedDate = DateTime.Now;
                            db.SaveChanges();

                            List<Notification> deleteOldNotification = db.Notification.Where(p => p.WorkFlowRequestId == itemrule.Id && p.Type == itemrule.ApprovalTypeId && p.TypeId == recordUniqueId).ToList();
                            if (deleteOldNotification != null && deleteOldNotification.Count > 0)
                            {
                                foreach (var oldNotification in deleteOldNotification)
                                {
                                    oldNotification.Status = (int)StatusEnum.Deleted;
                                    db.Entry(oldNotification).State = EntityState.Modified;
                                }
                                db.SaveChanges();
                            }

                            CommonSendInAppNotificationEmailMethod(approvalTypeName, uniqueNo, itemrule, recordUniqueId, record);

                        }
                        else  //if rule change
                        {
                            //int level = db.WorkFlowApprovalRequest.FirstOrDefault(p => p.Id == approvalRequestExist.WorkFlowApprovalRequestId).HierarchyLevel;
                            //if (level == 1 && approvalRequestExist.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending ||
                            //    (level == 2 && approvalRequestExist.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending && approvalRequestExist.ApprovedStatus2 == (int)ApprovedStatusEnum.Draft) ||
                            //    (level == 3 && approvalRequestExist.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending && approvalRequestExist.ApprovedStatus2 == (int)ApprovedStatusEnum.Draft && approvalRequestExist.ApprovedStatus3 == (int)ApprovedStatusEnum.Draft)
                            //   )

                            if (approvalRequestExist.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending ||
                                approvalRequestExist.ApprovedStatus2 == (int)ApprovedStatusEnum.Pending ||
                                approvalRequestExist.ApprovedStatus3 == (int)ApprovedStatusEnum.Pending)
                            {
                                approvalRequestExist.Status = (int)StatusEnum.Deleted;
                                approvalRequestExist.UpdatedBy = currentUserId;
                                approvalRequestExist.UpdatedDate = DateTime.Now;
                                db.SaveChanges();

                                AddApprovalRequest(itemrule, record, approvalTypeName, currentUserId, recordUniqueId);


                                List<Notification> deleteOldNotification = db.Notification.Where(p => p.WorkFlowRequestId == approvalRequestExist.WorkFlowApprovalRequestId && p.Type == approvalRequestExist.ApprovalTypeId && p.TypeId == recordUniqueId).ToList();
                                if (deleteOldNotification != null && deleteOldNotification.Count > 0)
                                {
                                    foreach (var oldNotification in deleteOldNotification)
                                    {
                                        oldNotification.Status = (int)StatusEnum.Deleted;
                                        db.Entry(oldNotification).State = EntityState.Modified;
                                    }
                                    db.SaveChanges();
                                }

                                CommonSendInAppNotificationEmailMethod(approvalTypeName, uniqueNo, itemrule, recordUniqueId, record);

                            }
                            else // Add New
                            {
                                AddApprovalRequest(itemrule, record, approvalTypeName, currentUserId, recordUniqueId);
                                CommonSendInAppNotificationEmailMethod(approvalTypeName, uniqueNo, itemrule, recordUniqueId, record);
                            }
                        }
                    }
                    else // Add New
                    {
                        AddApprovalRequest(itemrule, record, approvalTypeName, currentUserId, recordUniqueId);
                        CommonSendInAppNotificationEmailMethod(approvalTypeName, uniqueNo, itemrule, recordUniqueId, record);

                    }
                }
                else // New Add
                {
                    AddApprovalRequest(itemrule, record, approvalTypeName, currentUserId, recordUniqueId);
                    CommonSendInAppNotificationEmailMethod(approvalTypeName, uniqueNo, itemrule, recordUniqueId, record);
                }
                return true;
            }

            return false;
        }


        private void CommonSendInAppNotificationEmailMethod(string approvalTypeName, string uniqueNo, WorkFlowApprovalRequest itemrule, string recordUniqueId, object record)
        {
            SendNotificationViewModel sendNotification = new SendNotificationViewModel()
            {
                Message = CommonString.NotifyWhenApprovalTypeAddOrUpdateAndRuleApply.Replace("#ApprovalTypeName#", approvalTypeName)
                                                                                            .Replace("#UniqueNo#", uniqueNo)
                                                                                            .Replace("#RedirectUrl#", "/ApprovalRequest/Index"),
                Type = itemrule.ApprovalTypeId,
                TypeId = recordUniqueId,
                WorkFlowRequestId = itemrule.Id
            };
            if (itemrule.IsSendAlertAlternateApprover)
            {
                SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemrule.Approver1, itemrule.AlternateApprover1 });
                SendApprovalEmail(approvalTypeName, record, new List<Guid> { itemrule.Approver1, itemrule.AlternateApprover1 });
            }
            else
            {
                SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemrule.Approver1 });
                SendApprovalEmail(approvalTypeName, record, new List<Guid> { itemrule.Approver1 });
            }
        }


        // Method to create and save an approval request
        private void AddApprovalRequest(WorkFlowApprovalRequest itemrule, object record, string approvalTypeName, Guid currentUserId, string recordUniqueId)
        {
            using var db = _tenantDbContextFactory.Create();
            // Populate the approval request based on the type of record
            ApprovalRequest approvalRequest = new ApprovalRequest()
            {
                WorkFlowApprovalRequestId = itemrule.Id,
                ApprovalTypeId = itemrule.ApprovalTypeId,
                UniqueId = recordUniqueId,
                UniqueNo = GetRecordUniqueNo(record, approvalTypeName),
                RedirectURL = GetViewRedirectUrl(approvalTypeName, recordUniqueId),
                Approver1 = itemrule.Approver1,
                ApprovedStatus1 = (int)ApprovedStatusEnum.Pending,
                AlternateApprover1 = itemrule.AlternateApprover1,
                Approver2 = itemrule.Approver2,
                ApprovedStatus2 = (int)ApprovedStatusEnum.Draft,
                AlternateApprover2 = itemrule.AlternateApprover2,
                Approver3 = itemrule.Approver3,
                AlternateApprover3 = itemrule.AlternateApprover3,
                ApprovedStatus3 = (int)ApprovedStatusEnum.Draft,
                Status = (int)StatusEnum.Active,
                CreatedBy = currentUserId,
                CreatedDate = DateTime.Now,
            };

            db.ApprovalRequest.Add(approvalRequest);
            db.SaveChanges();
        }

        //Method to Get Record Unique No
        private string GetRecordUniqueNo(object record, string approvalTypeName)
        {
            using var db = _tenantDbContextFactory.Create();
            switch (approvalTypeName)
            {
                case CommonString.ItemCodeApproval:
                    return (record as ItemCode)?.ItemCodeName;
                case CommonString.PurchaseOrderApproval:
                    return (record as PurchaseOrder)?.PurchaseOrderNo;
                case CommonString.JobTicketApproval:
                    return (record as JobTicket)?.JobTicketNo;
                case CommonString.ProjectQuotesApproval:
                    return (record as Project)?.ProjectNumber;
                case CommonString.ExpenseApproval:
                    var expenseName = db.Users.FirstOrDefault(r => r.ID == (record as Expense).CreatedBy);
                    return expenseName.FirstName + " " + expenseName.LastName;
                case CommonString.BidClassApproval:
                    var bclassName = db.BidClassMaster.FirstOrDefault(r => r.BidClassId == (record as BidClassMaster).BidClassId).BidClassName;
                    return bclassName;
                case CommonString.BidItemApproval:
                    var bitemName = db.BidItemMaster.FirstOrDefault(r => r.BidItemId == (record as BidItemMaster).BidItemId).BidItemName;
                    return bitemName;
                case CommonString.LeaseLocationApproval:
                    return (record as LeaseLocation)?.LeaseLocationName;
                case CommonString.AFENumerApproval:
                    return (record as AFENumber)?.AFENumberOrAFEProperty;
                case CommonString.DepartmentApproval:
                    return (record as Department)?.DepartmentName;
                case CommonString.GLCodeApproval:
                    var GL = db.EquipmentGLCode.FirstOrDefault(r => r.EquipmentGLCodeId == (record as EquipmentGLCode).EquipmentGLCodeId);
                    return GL.GLCode + " | " + GL.GLName;
                case CommonString.ItemCategoryApproval:
                    return (record as ItemCategory)?.ItemCategoryName;
                case CommonString.AddItemClassApproval:
                    return (record as ItemClass)?.ItemClassName;
                case CommonString.JobCommissionerApproval:
                    return (record as CustomerForeman)?.FirstName + " " + (record as CustomerForeman)?.LastName;
                case CommonString.TicketClassApproval:
                    return (record as JobClassType)?.JobClassTypeName;
                case CommonString.EmployeeTitleApproval:
                    return (record as EmployeeTitle)?.EmployeeTitleName;
                case CommonString.UserRolePermissionApproval:
                    return (record as Role)?.RoleName;
                case CommonString.CustomerRateApproval:
                    var CPSD = record as CustomerPriceSheetDetail;
                    var CP = db.CustomerPriceSheet.FirstOrDefault(r => r.CustomerPriceSheetId == CPSD.CustomerPriceSheetId);
                    var CustName = db.Customer.FirstOrDefault(r => r.CustomerId == CP.CustomerId).CustomerName;
                    var IteName = db.ItemCode.FirstOrDefault(r => r.ItemCodeId == CPSD.ItemCodeId).ItemCodeName;
                    var UOM = db.UOMforCustomerAndVendor.FirstOrDefault(r => r.Id == CPSD.UOMForCustomerAndVendorId).UnitOfMeasureName;
                    var FinalName = CustName + " | " + IteName + " | " + UOM + " | " + ((CPSD.NewPrice != null && CPSD.NewPrice.Value > 0) ? CPSD.NewPrice.Value.ToString() : CPSD.Price.ToString());
                    return FinalName;
                case CommonString.OnboardingProfileApproval:
                    return (record as OnboardingTemplate)?.TemplateName;
                case CommonString.TimeOffRequestApproval:
                    var timeofreq = db.Users.FirstOrDefault(r => r.ID == (record as TimeOffRequest).EmployeeId);
                    return timeofreq.FirstName + " " + timeofreq.LastName;
                case CommonString.VendorPaymentMethodApproval:
                    return (record as EquipmentPaymentMethod)?.PaymentMethodName;
                case CommonString.VendorApproval:
                    return (record as VendorMaster)?.VendorName;
                case CommonString.ChangeOrdersApproval:
                    return (record as ChangeOrderRequest)?.ChangeOrderNumber;
                case CommonString.AssetLocationApproval:
                    return db.AssetLocation.FirstOrDefault(r => r.AssetLocationId == (record as AssetLocation).AssetLocationId).AssetLocationName;
                case CommonString.AssetCategoryApproval:
                    return db.AssetCategory.FirstOrDefault(r => r.AssetCategoryId == (record as AssetCategory).AssetCategoryId).AssetCategoryName;
                case CommonString.EmployeeApproval:
                    var uname = db.Employee.FirstOrDefault(r => r.ID == (record as Employee).ID);
                    return uname.FirstName + " " + uname.LastName;
                case CommonString.BillsApproval:
                    return db.PurchaseOrderInvoices.FirstOrDefault(r => r.InvoiceId == (record as PurchaseOrderInvoices).InvoiceId).InvoiceNo;
                case CommonString.PayRaiseApproval:
                    var enam = db.Users.FirstOrDefault(r => r.ID == (record as UserPayRaiseHistory).UserId);
                    var paytype = db.UserPayRaiseHistory.FirstOrDefault(r => r.Id == (record as UserPayRaiseHistory).Id).RegularPayType;
                    return enam.FirstName + " " + enam.LastName + " | " + Enum.GetName(typeof(PayrollEnums.RegularPayType), paytype).ToString();
                case CommonString.InvoiceApproval:
                    return db.JobTicketInvoice.FirstOrDefault(r => r.Id == (record as JobTicketInvoice).Id).InvoiceNo.ToString();
                case CommonString.StandAloneInvoiceApproval:
                    return db.JobTicketInvoice.FirstOrDefault(r => r.Id == (record as JobTicketInvoice).Id).InvoiceNo.ToString();
                case CommonString.EmployeeTransferApproval:
                    var empuname = db.Users.FirstOrDefault(r => r.ID == (record as EmployeeTransferHistory).UserId);
                    return empuname.FirstName + " " + empuname.LastName;
                case CommonString.AssetApproval:
                    return db.AssignAsset.FirstOrDefault(r => r.Id == (record as AssignAsset).Id).AssignAssetNo;
                case CommonString.BundleApproval:
                    return db.Bundle.FirstOrDefault(r => r.Id == (record as Bundle).Id).BundleName;
                default:
                    return string.Empty;
            }
        }

        //Method to Get View Redirect Url
        private string GetViewRedirectUrl(string approvalTypeName, string uniqueId)
        {
            switch (approvalTypeName)
            {
                case CommonString.ItemCodeApproval:
                    return "/ItemCodes/Edit?itemCodeId=" + uniqueId + "&isListlocation=No";
                case CommonString.JobTicketApproval:
                    return "/JobTicket/Edit?jobTicketId=" + uniqueId + "&IsViewOnly=False&isListLocation=No";
                case CommonString.PurchaseOrderApproval:
                    return "/PurchaseOrder/Edit?purchaseOrderId=" + uniqueId + "&IsViewOnly=False&isListLocation=No";
                case CommonString.ProjectQuotesApproval:
                    return "/Project/Edit?projectId=" + uniqueId + "&location=Index";
                case CommonString.ExpenseApproval:
                    return "/ExpenseManagement/Edit?expenseId=" + uniqueId;
                case CommonString.BidClassApproval:
                    return "/ProjectBidClass/Edit?bidClassId=" + uniqueId + "&isListlocation=No";
                case CommonString.BidItemApproval:
                    return "/ProjectBidItem/Edit?bidItemId=" + uniqueId + "&IsViewOnly=False&isListLocation=No";
                case CommonString.LeaseLocationApproval:
                    return "/LeaseLocation/Edit?leaseid=" + uniqueId + "&IsViewOnly=False&isListLocation=No";
                case CommonString.AFENumerApproval:
                    return "/AFENumber/Edit?afeid=" + uniqueId + "&IsViewOnly=False&isListLocation=No";
                case CommonString.DepartmentApproval:
                    return "/Department/Edit?departmentId=" + uniqueId;
                case CommonString.GLCodeApproval:
                    return "/EquipmentGLCode/Edit?eqid=" + uniqueId;
                case CommonString.ItemCategoryApproval:
                    return "/ItemCategory/Edit?categoryId=" + uniqueId + "&isListlocation=No";
                case CommonString.AddItemClassApproval:
                    return "/ItemClass/Edit?eqclassid=" + uniqueId + "&isListlocation=No";
                case CommonString.JobCommissionerApproval:
                    return "/JobCommissioner/Edit?cusFiremanid=" + uniqueId + "&isListlocation=No";
                case CommonString.TicketClassApproval:
                    return "/jobtypes/Edit?jobClassId=" + uniqueId;
                case CommonString.EmployeeTitleApproval:
                    return "/ManageEmployees/Edit?eqEmpid=" + uniqueId + "&isListlocation=No";
                case CommonString.UserRolePermissionApproval:
                    return "/RolePermission/Edit?roleId=" + uniqueId;
                case CommonString.CustomerRateApproval:
                    return "/Customer/EditCusPriceSheet?id=" + uniqueId;
                case CommonString.OnboardingProfileApproval:
                    return "/OnboardingTemplate/Edit?id=" + uniqueId;
                case CommonString.TimeOffRequestApproval:
                    return "/TimeOffRequest/Edit?id=" + uniqueId;
                case CommonString.VendorPaymentMethodApproval:
                    return "/TimeOffRequest/Edit?eqPaymentid=" + uniqueId + "&isListlocation=No";
                case CommonString.VendorApproval:
                    return "/ManageVendor/Edit?Id=" + uniqueId + "&isListlocation=No";
                case CommonString.ChangeOrdersApproval:
                    return "/ChangeOrderRequest/Edit?changeOrderId=" + uniqueId + "&location=Index";
                case CommonString.AssetLocationApproval:
                    return "/AssetLocation/Index";
                case CommonString.AssetCategoryApproval:
                    return "/AssetType/Index";
                case CommonString.EmployeeApproval:
                    return "/Employee/Edit?Id=" + uniqueId;
                case CommonString.BillsApproval:
                    return "/PurchaseOrder/EditPurchaseOrderInvoice?invoiceId=" + uniqueId + "&isFromPayable=False&tabIndex=1";
                case CommonString.PayRaiseApproval:
                    var userId = db.UserPayRaiseHistory.FirstOrDefault(r => r.Id == Guid.Parse(uniqueId)).UserId;
                    return "/user/edit/" + userId + "#parentHorizontalTab3";
                case CommonString.InvoiceApproval:
                    return "/jobticket/editjobticketinvoice/" + uniqueId;
                case CommonString.StandAloneInvoiceApproval:
                    return "/jobticket/editjobticketinvoice/" + uniqueId;
                case CommonString.EmployeeTransferApproval:
                    var emp = db.EmployeeTransferHistory.FirstOrDefault(r => r.Id.ToString() == uniqueId);
                    return "/user/edit/" + emp?.UserId + "#parentHorizontalTab7";
                case CommonString.AssetApproval:
                    return "/manageasset/edit?assetId=" + uniqueId + "#parentHorizontalTab1";
                case CommonString.BundleApproval:
                    return "/bundle/edit/" + uniqueId + "?isListlocation=No";
                default:
                    return string.Empty;
            }
        }

        // Method to directly approve a record
        public void ApproveRecordDirectly(object record, string approvalTypeName, string currentUserName, string recordUniqueId, Guid currentUserId, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var approvalRequestExist = db.ApprovalRequest.Where(p => p.UniqueId == recordUniqueId && p.Status == (int)StatusEnum.Active).FirstOrDefault();
            if (approvalRequestExist != null)
            {
                if (approvalRequestExist.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending ||
                    approvalRequestExist.ApprovedStatus2 == (int)ApprovedStatusEnum.Pending ||
                    approvalRequestExist.ApprovedStatus3 == (int)ApprovedStatusEnum.Pending)
                {
                    approvalRequestExist.Status = (int)StatusEnum.Deleted;
                    approvalRequestExist.UpdatedBy = currentUserId;
                    approvalRequestExist.UpdatedDate = DateTime.Now;

                    List<Notification> deleteOldNotification = db.Notification.Where(p => p.WorkFlowRequestId == approvalRequestExist.WorkFlowApprovalRequestId && p.Type == approvalRequestExist.ApprovalTypeId && p.TypeId == recordUniqueId).ToList();
                    if (deleteOldNotification != null && deleteOldNotification.Count > 0)
                    {
                        foreach (var oldNotification in deleteOldNotification)
                        {
                            oldNotification.Status = (int)StatusEnum.Deleted;
                            db.Entry(oldNotification).State = EntityState.Modified;
                        }
                    }

                    db.SaveChanges();
                }
            }
            switch (approvalTypeName)
            {
                case CommonString.ItemCodeApproval:
                    ApproveItemCodeRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.JobTicketApproval:
                    ApproveJobTicketRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.ProjectQuotesApproval:
                    ApproveProjectQuoteRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.ExpenseApproval:
                    ApproveExpenseRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.LeaseLocationApproval:
                    ApproveLeaseLocationRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.BidClassApproval:
                    ApproveBidClassRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.BidItemApproval:
                    ApproveBidItemRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.AFENumerApproval:
                    ApproveAFENumberRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.PurchaseOrderApproval:
                    ApprovePurchaseOrderRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.DepartmentApproval:
                    ApproveDepartmentRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.GLCodeApproval:
                    ApproveGLCodeRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.ItemCategoryApproval:
                    ApproveItemCategoryRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.AddItemClassApproval:
                    ApproveItemClassRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.JobCommissionerApproval:
                    ApproveJobCommissionerRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.TicketClassApproval:
                    ApproveTicketClassRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.EmployeeTitleApproval:
                    ApproveEmployeeTitleRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.UserRolePermissionApproval:
                    ApproveUserRoleRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.CustomerRateApproval:
                    ApproveCustomerRateRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.OnboardingProfileApproval:
                    ApproveOnboardingProfileRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.TimeOffRequestApproval:
                    ApproveTimeOffRequestRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.VendorPaymentMethodApproval:
                    ApproveVendorPaymentMethodRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.VendorApproval:
                    ApproveVendorRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.ChangeOrdersApproval:
                    ApproveChangeOrdersRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.AssetApproval:
                    ApproveAssetRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.AssetLocationApproval:
                    ApproveAssetLocationRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    ////ApproveAssetCheckOutRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.AssetCategoryApproval:
                    ApproveAssetCategoryRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    ////ApproveAssetLeaseRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.EmployeeApproval:
                    ApproveEmployeeRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.UserApproval:
                    ApproveUserRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.BillsApproval:
                    ApproveVendorInvoicesRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.PayRaiseApproval:
                    ApprovePayRaiseRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.InvoiceApproval:
                    ApproveInvoiceRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.StandAloneInvoiceApproval:
                    ApproveStandAloneInvoiceRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.EmployeeTransferApproval:
                    ApproveEmployeeTransferRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                case CommonString.BundleApproval:
                    ApproveBundleRecord(record, currentUserName, IsNoRuleApply, IsWithoutRule);
                    break;
                default:
                    throw new InvalidOperationException("Unknown approval type.");
            }
        }


        #region Approval Type
        public void ApproveItemCodeRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var itemCode = record as ItemCode;
            if (itemCode != null)
            {
                itemCode.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                itemCode.ApprovedBy = IsWithoutRule ? "" : IsWithoutRule ? "" : currentUserName;
                db.SaveChanges();

                if (!IsWithoutRule)
                {

                    #region Approved /Reject Inner Detail

                    List<ItemPriceCostInfo> priceCostInfos = db.ItemPriceCostInfo.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                    if (priceCostInfos != null && priceCostInfos.Count > 0)
                    {
                        foreach (var priceCostInfo in priceCostInfos)
                        {
                            priceCostInfo.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            priceCostInfo.ApprovedBy = currentUserName;
                            priceCostInfo.AddEditAction = 0;
                        }
                    }

                    List<ItemTaxRatesDetail> itemTaxRatesDetails = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                    if (itemTaxRatesDetails != null && itemTaxRatesDetails.Count > 0)
                    {
                        foreach (var itemTaxRatesDetail in itemTaxRatesDetails)
                        {
                            itemTaxRatesDetail.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            itemTaxRatesDetail.ApprovedBy = currentUserName;
                            itemTaxRatesDetail.AddEditAction = 0;
                        }
                    }

                    #endregion

                    #region Manage History

                    ItemCodeHistory itemCodeHistory = new ItemCodeHistory
                    {
                        Id = Guid.NewGuid(),
                        ItemCodeId = itemCode.ItemCodeId,
                        EffectDate = DateTime.Now,
                        Action = CommonString.Approved,
                        ChangesMadeBy = currentUserName,
                        Notes = "",
                    };
                    db.ItemCodeHistory.Add(itemCodeHistory);

                    #endregion

                    db.SaveChanges();

                    #region SYNC QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                            bool.Parse(SyncItemCode) : false;
                    if (IsSyncWithQuickbook)
                    {
                        List<ItemCode> mitemCodeList = new List<ItemCode>();
                        mitemCodeList = db.ItemCode.Where(r => r.ItemCodeId != itemCode.ItemCodeId && r.ItemCodeName.ToLower() == itemCode.ItemCodeName.ToLower()).ToList();

                        var MItemCodeDeleteIds = string.Empty;
                        if (mitemCodeList.Count() > 0)
                        {
                            MItemCodeDeleteIds = string.Join(",", mitemCodeList.Where(r => r.Status == (int)StatusEnum.Deleted).Select(r => r.ItemCodeId.ToString()));
                        }
                        _quickbookRepository.SyncItemCodeWithQuickBooks(itemCode, MItemCodeDeleteIds, mitemCodeList);
                    }

                    #endregion

                    if (!IsNoRuleApply)
                    {
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ItemCodes.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@ItemCodes_Review", CommonString.Approved);

                        var approved = " The Item Code <b>" + itemCode.ItemCodeName + "</b> is approved by <b>" + currentUserName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Item Code Review";

                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemCode.CreatedBy.Value && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = itemCode.ItemCodeId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemCode.CreatedBy.Value }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveJobTicketRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var jobTicket = record as JobTicket;
            if (jobTicket != null)
            {
                jobTicket.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                jobTicket.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    #region Manage History
                    JobTicketHistory jobTicketHistory = new JobTicketHistory()
                    {
                        JobTicketId = jobTicket.JobTicketId,
                        EffectDate = DateTime.Now,
                        Action = CommonString.Approved,
                        ChangesMadeBy = currentUserName,
                        Notes = "",
                    };
                    db.JobTicketHistory.Add(jobTicketHistory);
                    #endregion

                    db.SaveChanges();
                    if (!IsNoRuleApply)
                    {
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketReview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@JobTicket_Review", CommonString.Approved);
                        string customerName = db.Customer.Where(p => p.CustomerId == jobTicket.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                        string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == jobTicket.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                        var approved = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is approved by <b>" + jobTicket.ApprovedBy + "</b> for the customer <b>" + customerName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Job Ticket Review";

                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jobTicket.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = jobTicket.JobTicketId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { jobTicket.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
                //TODO : Here Pending
                //List<Guid> purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();
            }
        }

        public void ApproveProjectQuoteRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var project = record as Project;
            if (project != null)
            {
                var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == project.ProjectId).Count();
                if (projectQuoteBidItems <= 0)
                {
                    project.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                    db.Entry(project).State = EntityState.Modified;
                    db.SaveChanges();
                }
                else
                {
                    project.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                    project.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                    project.ProjectInvoiceType = (int)ProjectInvoiceTypeEnum.BasedonBidClass;  //Default Value Set
                    db.Entry(project).State = EntityState.Modified;
                    db.SaveChanges();

                    if (!IsWithoutRule)
                    {
                        #region Manage History Table - Inserting Record

                        ProjectHistory projectHistory = new ProjectHistory()
                        {
                            ProjectHistoryId = Guid.NewGuid(),
                            ProjectId = project.ProjectId,
                            EffectDate = DateTime.Now,
                            Action = CommonString.Approved,
                            ChangesMadeBy = currentUserName,
                            Notes = string.Empty,
                        };
                        db.ProjectHistory.Add(projectHistory);

                        #endregion

                        db.SaveChanges();

                        if (!IsNoRuleApply)
                        {
                            var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ProjectsQuotes.html";
                            string readdata = File.ReadAllText(path);
                            var body = "";
                            string replaceReason = Regex.Replace(readdata, "@ProjectsQuotes_Review", CommonString.Approved);

                            var message = " The Projects Quote <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is approved by <b>" + currentUserName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", message);


                            string subject = "Projects Quote Review";

                            var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == project.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                            SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                            {
                                Message = message,
                                TypeId = project.ProjectId.ToString(),
                            };
                            SendInAppNotificationsForUser(sendNotification, new List<Guid> { project.CreatedBy }); //For creator Send Notification

                            BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                        }
                    }
                }
            }

        }

        public void ApproveExpenseRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var expense = record as Expense;
            if (expense != null)
            {
                expense.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                expense.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(expense).State = EntityState.Modified;

                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region SYNC to QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncExpense = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncExpense) ?
                                            bool.Parse(SyncExpense) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncExpenseWithQuickBooks(expense.ExpenseId);
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ExpenseManagement.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@ExpenseManagement_Review", CommonString.Approved);

                        var expenseManagement = (from e in db.Expense
                                                 join usr in db.Users on e.CreatedBy equals usr.ID
                                                 select usr.FirstName + "" + usr.LastName).FirstOrDefault();


                        var approved = " The Expense User <b>" + expenseManagement + "</b> with Amount <b>" + expense.Amount + "</b> is approved by <b>" + currentUserName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);


                        string subject = "Expense Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == expense.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = expense.ExpenseId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { expense.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveLeaseLocationRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var leaseLocation = record as LeaseLocation;
            if (leaseLocation != null)
            {
                leaseLocation.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                leaseLocation.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(leaseLocation).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    #region Manage History Table - Inserting Record

                    string approvedStatusText = CommonString.Approved;
                    LeaseLocationHistory leaseLocationHistory = new LeaseLocationHistory()
                    {
                        Id = Guid.NewGuid(),
                        LeaseLocationId = leaseLocation.LeaseLocationId,
                        EffectDate = DateTime.Now,
                        Action = approvedStatusText,
                        ChangesMadeBy = currentUserName,
                        Notes = string.Empty,
                    };
                    db.LeaseLocationHistory.Add(leaseLocationHistory);

                    #endregion

                    db.SaveChanges();
                    if (!IsNoRuleApply)
                    {
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\LeaseLocation.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@LeaseLocation_Review", approvedStatusText);

                        string customerName = db.Customer.Where(p => p.CustomerId == leaseLocation.CustomerId).Select(p => p.CustomerName).FirstOrDefault();

                        var approved = " The Lease Location <b>" + leaseLocation.LeaseLocationName + "</b> for customer <b>" + customerName + " </b> is approved by <b>" + currentUserName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Lease Location Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseLocation.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = leaseLocation.LeaseLocationId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseLocation.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAFENumberRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var aFENumber = record as AFENumber;
            if (aFENumber != null)
            {
                aFENumber.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                aFENumber.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(aFENumber).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\AFEreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                        string customerName = db.Customer.Where(p => p.CustomerId == aFENumber.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                        string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == aFENumber.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                        var approved = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is approved by <b>" + currentUserName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "AFE Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == aFENumber.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = aFENumber.AFENumberId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { aFENumber.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveBidClassRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var bidclass = record as BidClassMaster;
            if (bidclass != null)
            {
                bidclass.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                bidclass.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(bidclass).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\BidClassreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Bid Class <b>" + bidclass.BidClassName + "</b> is approved by <b>" + currentUserName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Bid Class Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == bidclass.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = bidclass.BidClassId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { bidclass.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveBidItemRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var biditem = record as BidItemMaster;
            if (biditem != null)
            {
                biditem.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                biditem.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(biditem).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\BidItemreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                        string bidclassName = db.BidClassMaster.Where(p => p.BidClassId == biditem.BidClassId).Select(p => p.BidClassName).FirstOrDefault();

                        var approved = " The Bid Item <b>" + biditem.BidItemName + "</b> is approved by <b>" + currentUserName + "</b> for the bid class is <b>" + bidclassName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Bid Item Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == biditem.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = biditem.BidItemId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { biditem.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApprovePurchaseOrderRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var purchaseOrder = record as PurchaseOrder;
            if (purchaseOrder != null)
            {

                purchaseOrder.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                purchaseOrder.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                purchaseOrder.POStatus = (int)POStatusEnum.Open;
                db.Entry(purchaseOrder).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    #region Manage History Table - Inserting Record
                    string approvedStatusText = purchaseOrder.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    PurchaseOrderEditHistory editHistory = new PurchaseOrderEditHistory()
                    {
                        PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                        EditedDate = DateTime.Now,
                        Action = approvedStatusText,
                        ChangesMadeBy = currentUserName,
                        Notes = string.Empty,
                    };
                    db.PurchaseOrderEditHistory.Add(editHistory);

                    #endregion

                    db.SaveChanges();
                    if (!IsNoRuleApply)
                    {
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\POReview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@PO_Review", approvedStatusText);
                        string customerName = db.Customer.Where(p => p.CustomerId == purchaseOrder.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                        string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == purchaseOrder.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                        var approved = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is approved by <b>" + currentUserName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "PO Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == purchaseOrder.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = purchaseOrder.PurchaseOrderId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { purchaseOrder.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveDepartmentRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var department = record as Department;
            if (department != null)
            {
                department.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                department.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(department).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Departmentreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Department Name - <b>" + department.DepartmentName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Department Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == department.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = department.DepartmentId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { department.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveGLCodeRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var equipmentGLCode = record as EquipmentGLCode;
            if (equipmentGLCode != null)
            {
                equipmentGLCode.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                equipmentGLCode.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(equipmentGLCode).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region Sync to Quickbook & Bill.Com
                    bool IsSyncWithQuickbook = false;
                    string SyncGlCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbGLCode")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncGlCode) ?
                                            bool.Parse(SyncGlCode) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncGLCodeWithQuickBooks(equipmentGLCode);
                    }

                    bool IsSyncWithglcode = false;
                    string Syncglcode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCGlCode")?.Value;
                    IsSyncWithglcode = !string.IsNullOrEmpty(Syncglcode) ?
                                            bool.Parse(Syncglcode) : false;
                    if (IsSyncWithglcode)
                    {

                        var glCodeApiResponse = _billDotComRepo.GLCodesSaveBillCom(equipmentGLCode, equipmentGLCode.BillComId).Result;
                        if (string.IsNullOrEmpty(glCodeApiResponse?.response_data?.error_message))
                        {
                            equipmentGLCode.BillComId = glCodeApiResponse?.response_data.id;
                            db.SaveChanges();
                        }
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\EquipmentGLCodereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Equipment GLCode - <b>" + equipmentGLCode.GLCode + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Equipment GLCode Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == equipmentGLCode.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = equipmentGLCode.EquipmentGLCodeId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { equipmentGLCode.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveItemCategoryRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var itemCategory = record as ItemCategory;
            if (itemCategory != null)
            {
                itemCategory.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                itemCategory.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(itemCategory).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region SYNC

                    bool IsSyncWithQuickbook = false;
                    string SyncItemCategory = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCategory")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCategory) ?
                                            bool.Parse(SyncItemCategory) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncItemCategoryWithQuickBooks(itemCategory);
                    }

                    #endregion

                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ItemCategoryreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Item Category - <b>" + itemCategory.ItemCategoryName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Item Category Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemCategory.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = itemCategory.ItemCategoryId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemCategory.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveItemClassRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var itemClass = record as ItemClass;
            if (itemClass != null)
            {
                itemClass.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                itemClass.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(itemClass).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region SYNC Bill.Com & QuickBook

                    bool IsSyncWithQuickbook = false;
                    string SyncItemClass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemClass")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemClass) ?
                                            bool.Parse(SyncItemClass) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncItemClassWithQuickBooks(itemClass);
                    }

                    bool IsSyncWithitemclass = false;
                    string Syncglitemclass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCItemClass")?.Value;
                    IsSyncWithitemclass = !string.IsNullOrEmpty(Syncglitemclass) ?
                                            bool.Parse(Syncglitemclass) : false;
                    if (IsSyncWithitemclass)
                    {

                        var itemClassBillCode = _billDotComRepo.ItemClassesSaveBillCom(itemClass, itemClass.BillComId).Result;
                        if (!string.IsNullOrEmpty(itemClassBillCode?.response_data?.id))
                        {
                            itemClass.BillComId = itemClassBillCode?.response_data?.id;
                            db.SaveChanges();
                        }
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ItemClassreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Item Class - <b>" + itemClass.ItemClassName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Item Class Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemClass.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = itemClass.ItemClassId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemClass.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveJobCommissionerRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var customerForeman = record as CustomerForeman;
            if (customerForeman != null)
            {
                customerForeman.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                customerForeman.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(customerForeman).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\JobCommissionerreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Job Commisioner - <b>" + customerForeman.FirstName + " " + customerForeman.LastName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Job Commisioner Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == customerForeman.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = customerForeman.CustomerForemanId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { customerForeman.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveTicketClassRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var jobClassType = record as JobClassType;
            if (jobClassType != null)
            {
                jobClassType.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                jobClassType.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(jobClassType).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketClassTypereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Job Ticket Class Type - <b>" + jobClassType.JobClassTypeName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Job Ticket Class Type Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jobClassType.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = jobClassType.JobClassTypeId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { jobClassType.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveEmployeeTitleRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var employeeTitle = record as EmployeeTitle;
            if (employeeTitle != null)
            {
                employeeTitle.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                employeeTitle.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(employeeTitle).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\EmployeeTitlereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Employee Title - <b>" + employeeTitle.EmployeeTitleName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Employee Title Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == employeeTitle.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = employeeTitle.EmployeeTitleId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { employeeTitle.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveUserRoleRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var role = record as Role;
            if (role != null)
            {
                role.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                role.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(role).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\UserRolereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The User Role & Permission - <b>" + role.RoleName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "User Role & Permission Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == role.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = role.RoleId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { role.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveCustomerRateRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var customerPriceSheetDetail = record as CustomerPriceSheetDetail;
            if (customerPriceSheetDetail != null)
            {
                var historyLastRecord = db.CustomerPriceSheetDetailHistory.OrderByDescending(p => p.CreatedDate).FirstOrDefault(p => p.CustomerPriceSheetDetailId == customerPriceSheetDetail.Id);

                if ((IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved) == (int)ApprovedStatusEnum.Approved)
                {
                    customerPriceSheetDetail.Price = (decimal)customerPriceSheetDetail.NewPrice;
                    customerPriceSheetDetail.NewPrice = null;
                    customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    if (historyLastRecord != null)
                    {
                        historyLastRecord.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                        historyLastRecord.ApprovedBy = currentUserName;
                    }
                }
                else if ((int)ApprovedStatusEnum.Rejected == (IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved))
                {
                    if (customerPriceSheetDetail.NewPrice == null)
                    {
                        customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Rejected;
                        if (historyLastRecord != null)
                        {
                            historyLastRecord.ApprovedStatus = (int)ApprovedStatusEnum.Rejected;
                            historyLastRecord.ApprovedBy = currentUserName;
                        }
                    }
                    else
                    {
                        customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                        if (historyLastRecord != null)
                        {
                            historyLastRecord.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                            historyLastRecord.ApprovedBy = currentUserName;
                        }
                    }
                    customerPriceSheetDetail.NewPrice = null;
                }
                else
                {
                    customerPriceSheetDetail.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                }
                customerPriceSheetDetail.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(customerPriceSheetDetail).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var custprice = db.CustomerPriceSheet.FirstOrDefault(r => r.CustomerPriceSheetId == customerPriceSheetDetail.CustomerPriceSheetId);

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\CustomerRatereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Customer Rate is - <b>" + customerPriceSheetDetail.Price + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Customer Rate Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == custprice.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = customerPriceSheetDetail.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { custprice.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveOnboardingProfileRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var onboardingTemplate = record as OnboardingTemplate;
            if (onboardingTemplate != null)
            {
                onboardingTemplate.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                onboardingTemplate.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(onboardingTemplate).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\OnboardingTemplatereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Onboarding Profile Template is - <b>" + onboardingTemplate.TemplateName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Onboarding Profile Template Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == onboardingTemplate.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = onboardingTemplate.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { onboardingTemplate.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveTimeOffRequestRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var timeOffRequest = record as TimeOffRequest;
            if (timeOffRequest != null)
            {
                timeOffRequest.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                timeOffRequest.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(timeOffRequest).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var timeofreq = db.Employee.FirstOrDefault(r => r.ID == timeOffRequest.EmployeeId);

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\TimeOffRequestreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Time Off Request Employee is - <b>" + timeofreq.FirstName + " " + timeofreq.LastName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Time Off Request Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == timeOffRequest.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = timeOffRequest.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { timeOffRequest.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveVendorPaymentMethodRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var equipmentPaymentMethod = record as EquipmentPaymentMethod;
            if (equipmentPaymentMethod != null)
            {
                equipmentPaymentMethod.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                equipmentPaymentMethod.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(equipmentPaymentMethod).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region Sync To QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncPaymentMethod = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbPaymentMathod")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncPaymentMethod) ?
                                            bool.Parse(SyncPaymentMethod) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncPaymentMethodWithQuickBooks(equipmentPaymentMethod);
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\PaymentMethodreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Payment Method is - <b>" + equipmentPaymentMethod.PaymentMethodName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Payment Method Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == equipmentPaymentMethod.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = equipmentPaymentMethod.EquipmentPaymentId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { equipmentPaymentMethod.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveVendorRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var vendorMaster = record as VendorMaster;
            if (vendorMaster != null)
            {
                vendorMaster.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                vendorMaster.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(vendorMaster).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region Sync Bill.Com & QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbVendor")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                            bool.Parse(SyncVendor) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncVendorWithQuickBooks(vendorMaster);
                    }

                    bool IsSyncWithBill = false;
                    string SyncVendorBill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToVendors")?.Value;
                    IsSyncWithBill = !string.IsNullOrEmpty(SyncVendorBill) ?
                                            bool.Parse(SyncVendorBill) : false;
                    if (IsSyncWithBill)
                    {
                        var vendorsBillCom = _billDotComRepo.VendorsSaveBillCom(vendorMaster).Result;
                        if (!string.IsNullOrEmpty(vendorsBillCom?.response_data?.id))
                        {
                            vendorMaster.BillcomVendorId = vendorsBillCom?.response_data?.id;
                            db.SaveChanges();
                        }
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\VendorReview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Vendor is - <b>" + vendorMaster.VendorName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Vendor Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == vendorMaster.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = vendorMaster.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { vendorMaster.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveChangeOrdersRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var changeOrderRequest = record as ChangeOrderRequest;
            if (changeOrderRequest != null)
            {
                changeOrderRequest.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                changeOrderRequest.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(changeOrderRequest).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\ChangeOrderreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Change Orders Number is - <b>" + changeOrderRequest.ChangeOrderNumber + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Change Orders Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == changeOrderRequest.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = changeOrderRequest.ChangeOrderId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { changeOrderRequest.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAssetCheckOutRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var checkOutAsset = record as CheckOutAsset;
            if (checkOutAsset != null)
            {
                checkOutAsset.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                checkOutAsset.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(checkOutAsset).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == checkOutAsset.AssignAssetId).AssignAssetNo;

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\CheckOutAssetreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Asset Check out Approval is - <b>" + AssetNO + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Asset Check out Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == checkOutAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = checkOutAsset.AssignAssetId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { checkOutAsset.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAssetLeaseRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var leaseStartAsset = record as LeaseStartAsset;
            if (leaseStartAsset != null)
            {
                leaseStartAsset.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                leaseStartAsset.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == leaseStartAsset.AssignAssetId).AssignAssetNo;

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\LeaseAssetreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Asset Lease Approval is - <b>" + AssetNO + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Asset Lease Approval Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = leaseStartAsset.AssignAssetId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAssetCategoryRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var checkOutAsset = record as AssetCategory;
            if (checkOutAsset != null)
            {
                checkOutAsset.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                checkOutAsset.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(checkOutAsset).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var AssetNO = db.AssetCategory.FirstOrDefault(r => r.AssetCategoryId == checkOutAsset.AssetCategoryId).AssetCategoryName;

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\AssetCategoryreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Asset Cateogry Approval is - <b>" + AssetNO + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Asset Cateogry Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == checkOutAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = checkOutAsset.AssetCategoryId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { checkOutAsset.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAssetLocationRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var leaseStartAsset = record as AssetLocation;
            if (leaseStartAsset != null)
            {
                leaseStartAsset.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                leaseStartAsset.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var AssetNO = db.AssetLocation.FirstOrDefault(r => r.AssetLocationId == leaseStartAsset.AssetLocationId).AssetLocationName;

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\AssetLocationreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Asset Location Approval is - <b>" + AssetNO + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Asset Location Approval Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = leaseStartAsset.AssetLocationId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveAssetRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var leaseStartAsset = record as AssignAsset;
            if (leaseStartAsset != null)
            {
                leaseStartAsset.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                leaseStartAsset.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {
                        var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == leaseStartAsset.Id).AssignAssetNo;

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Assetreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Asset Approval is - <b>" + AssetNO + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Asset Approval Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = leaseStartAsset.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveEmployeeRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var user = record as User;
            if (user != null)
            {
                user.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                user.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Userreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Employee is - <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Employee Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == user.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = user.ID.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { user.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveUserRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var user = record as User;
            if (user != null)
            {
                user.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                user.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Userreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The User is - <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "User Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == user.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = user.ID.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { user.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveVendorInvoicesRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var purchaseOrderInvoices = record as PurchaseOrderInvoices;
            if (purchaseOrderInvoices != null)
            {
                purchaseOrderInvoices.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                purchaseOrderInvoices.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(purchaseOrderInvoices).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region Sync To Bill.Com

                    bool IsSyncWithBill = false;
                    string Syncbill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBill")?.Value;
                    IsSyncWithBill = !string.IsNullOrEmpty(Syncbill) ?
                                            bool.Parse(Syncbill) : false;
                    if (IsSyncWithBill)
                    {
                        _billDotComRepo.CreateOrUpdateBillSoloToBilCom(purchaseOrderInvoices, purchaseOrderInvoices.BillComId, purchaseOrderInvoices.InvoiceId).GetAwaiter().GetResult();
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\VendorInvoicereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Bill - <b>" + purchaseOrderInvoices.InvoiceNo + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Bill Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == purchaseOrderInvoices.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = purchaseOrderInvoices.InvoiceId.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { purchaseOrderInvoices.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApprovePayRaiseRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var userPayRaiseHistory = record as UserPayRaiseHistory;
            if (userPayRaiseHistory != null)
            {
                userPayRaiseHistory.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                userPayRaiseHistory.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(userPayRaiseHistory).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    var userpayroll = db.UserPayrollSetting.FirstOrDefault(r => r.UserId == userPayRaiseHistory.UserId);
                    if (userpayroll != null)
                    {
                        userpayroll.RegularPayRate = userPayRaiseHistory.RegularPayType;

                        #region PayType
                        if (userPayRaiseHistory.RegularPayType == (int)PayrollEnums.RegularPayType.Salary)
                        {
                            userpayroll.SalaryPayRate = userPayRaiseHistory.PayRate;
                        }
                        else if (userPayRaiseHistory.RegularPayType == (int)PayrollEnums.RegularPayType.Hourly)
                        {
                            userpayroll.HourlyPayRate = userPayRaiseHistory.PayRate;

                        }
                        else if (userPayRaiseHistory.RegularPayType == (int)PayrollEnums.RegularPayType.DayRate)
                        {
                            userpayroll.DayRatePayRate = userPayRaiseHistory.PayRate;
                        }
                        else if (userPayRaiseHistory.RegularPayType == (int)PayrollEnums.RegularPayType.HourlyContract)
                        {
                            userpayroll.HourlyContractPayRate = userPayRaiseHistory.PayRate;
                        }
                        #endregion
                        db.Entry(userpayroll).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\PayRaisereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        string stringValue = Enum.GetName(typeof(PayrollEnums.RegularPayType), userPayRaiseHistory.RegularPayType);

                        var approved = " The Pay Raise - <b>" + stringValue + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Pay Raise Review";
                        var recordCreatorEmail = db.Employee.FirstOrDefault(p => p.ID == userPayRaiseHistory.RequestedUserId && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = userPayRaiseHistory.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { userPayRaiseHistory.RequestedUserId }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveInvoiceRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var jti = record as JobTicketInvoice;
            if (jti != null)
            {
                jti.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                jti.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(jti).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    #region Sync To QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncInvoice(jti.Id);
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Invoicesreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Invoice No - <b>" + jti.InvoiceNo.ToString() + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Invoice Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jti.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = jti.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { jti.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveStandAloneInvoiceRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var jti = record as JobTicketInvoice;
            if (jti != null)
            {
                jti.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                jti.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(jti).State = EntityState.Modified;
                db.SaveChanges();

                if (!IsWithoutRule)
                {
                    #region Sync To QuickBook
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncInvoice(jti.Id);
                    }
                    #endregion

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Invoicesreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Standalone Invoice No - <b>" + jti.InvoiceNo.ToString() + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Standalone Invoice Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jti.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = jti.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { jti.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveEmployeeTransferRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var eth = record as EmployeeTransferHistory;
            if (eth != null)
            {
                eth.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                eth.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(eth).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {
                    var user = db.Users.FirstOrDefault(r => r.ID == eth.UserId);
                    if (user != null)
                    {
                        user.AssignedToId = eth.AssignToId;
                        db.Entry(user).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\EmployeeTransferreview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Employee Transfer - <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Employee Transfer Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == eth.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = eth.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { (Guid)eth.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }

        public void ApproveBundleRecord(object record, string currentUserName, bool IsNoRuleApply, bool IsWithoutRule)
        {
            using var db = _tenantDbContextFactory.Create();
            var eth = record as Bundle;
            if (eth != null)
            {
                eth.ApprovedStatus = IsWithoutRule ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Approved;
                eth.ApprovedBy = IsWithoutRule ? "" : currentUserName;
                db.Entry(eth).State = EntityState.Modified;
                db.SaveChanges();
                if (!IsWithoutRule)
                {

                    if (!IsNoRuleApply)
                    {

                        string approvedStatusText = CommonString.Approved;
                        var path = _hostingEnvironment.ContentRootPath + @"\Emailtemplates\Bundlereview.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);

                        var approved = " The Bundle - <b>" + eth.BundleName + "</b> is approved by <b>" + currentUserName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);

                        string subject = "Bundle Review";
                        var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == eth.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                        {
                            Message = approved,
                            TypeId = eth.Id.ToString(),
                        };
                        SendInAppNotificationsForUser(sendNotification, new List<Guid> { (Guid)eth.CreatedBy }); //For creator Send Notification

                        BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));
                    }
                }
            }
        }


        #endregion

        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }


        #endregion

        //Method To Send Notification to Users
        public bool SendInAppNotificationsForUser(SendNotificationViewModel model, List<Guid> notifyUserIds = null)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {
                if (string.IsNullOrWhiteSpace(model.Message) && (notifyUserIds == null || notifyUserIds.Count == 0))
                {
                    return false;
                }
                var userNotifications = new List<Notification>();
                foreach (var item in notifyUserIds)
                {
                    if (db.Users.Any(p => p.ID == item))
                    {
                        Notification noti = new Notification();
                        noti.UserId = item;
                        noti.Message = model.Message;
                        noti.Title = model.Title;
                        noti.MessageHtml = model.MessageHtml;
                        noti.Type = model.Type != null ? model.Type.Value : 0;
                        noti.WorkFlowRequestId = model.WorkFlowRequestId;
                        noti.TypeId = model.TypeId;
                        noti.IsRead = false;
                        noti.ReadDate = null;
                        noti.Status = (int)StatusEnum.Active;
                        noti.CreatedDate = DateTime.Now;
                        userNotifications.Add(noti);
                    }
                }

                //var userNotifications = notifyUserIds.Select(userId => new Notification
                //{
                //    UserId = userId,
                //    Message = model.Message,
                //    Title = model.Title,
                //    MessageHtml = model.MessageHtml,
                //    Type = model.Type != null ? model.Type.Value : 0,
                //    WorkFlowRequestId = model.WorkFlowRequestId,
                //    TypeId = model.TypeId,
                //    IsRead = false,
                //    ReadDate = null,
                //    Status = (int)StatusEnum.Active,
                //    CreatedDate = DateTime.Now
                //});
                db.Notification.AddRange(userNotifications);
                db.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public void SendApprovalEmail(string approvalTypeName, object record, List<Guid> notifyUserIds)
        {
            using var db = _tenantDbContextFactory.Create();
            switch (approvalTypeName)
            {
                case CommonString.ItemCodeApproval:
                    var itemCode = record as ItemCode;
                    if (itemCode != null)
                    {
                        EmailSendApproval(itemCode.ItemCodeName, CommonString.ItemCodeEmailText, notifyUserIds);
                    }
                    //SendItemCodeApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.LeaseLocationApproval:
                    var leaseLocation = record as LeaseLocation;
                    if (leaseLocation != null)
                    {
                        EmailSendApproval(leaseLocation.LeaseLocationName, CommonString.LeaseLocEmailText, notifyUserIds);
                    }
                    //SendLeaseLocationApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.AFENumerApproval:
                    var afenum = record as AFENumber;
                    if (afenum != null)
                    {
                        EmailSendApproval(afenum.AFENumberOrAFEProperty, CommonString.AFENumerApproval, notifyUserIds);
                    }
                    //SendAFENumberApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.JobTicketApproval:
                    var jt = record as JobTicket;
                    if (jt != null)
                    {
                        EmailSendApproval(jt.JobTicketNo, CommonString.JobTicketApproval, notifyUserIds);
                    }
                    //SendJobTicketApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.ExpenseApproval:
                    var exp = record as Expense;
                    if (exp != null)
                    {
                        var expusername = db.Users.FirstOrDefault(r => r.ID == exp.CreatedBy);
                        EmailSendApproval(expusername.FirstName + "" + expusername.LastName, CommonString.ExpenseApproval, notifyUserIds);
                    }
                    //SendExpenseApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.ProjectQuotesApproval:
                    var proj = record as Project;
                    if (proj != null)
                    {
                        EmailSendApproval(proj.ProjectName, CommonString.ProjectQuotesApproval, notifyUserIds);
                    }
                    //SendProjectQuotesApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.BidClassApproval:
                    var bidcls = record as BidClassMaster;
                    if (bidcls != null)
                    {
                        EmailSendApproval(bidcls.BidClassName, CommonString.BidClassEmailText, notifyUserIds);
                    }
                    //SendBidClassApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.BidItemApproval:
                    var bidItemMaster = record as BidItemMaster;
                    if (bidItemMaster != null)
                    {
                        EmailSendApproval(bidItemMaster.BidItemName, CommonString.BidItemEmailText, notifyUserIds);
                    }
                    //SendBidItemApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.PurchaseOrderApproval:
                    var po = record as PurchaseOrder;
                    if (po != null)
                    {
                        EmailSendApproval(po.PurchaseOrderNo, CommonString.PurchaseOrderApproval, notifyUserIds);
                    }
                    //SendPurchaseOrderApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.DepartmentApproval:
                    var dept = record as Department;
                    if (dept != null)
                    {
                        EmailSendApproval(dept.DepartmentName, CommonString.DepartmentEmailText, notifyUserIds);
                    }
                    //SendDepartmentApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.GLCodeApproval:
                    var eqglcode = record as EquipmentGLCode;
                    if (eqglcode != null)
                    {
                        EmailSendApproval(eqglcode.GLCode, CommonString.GLCodeEmailText, notifyUserIds);
                    }
                    //SendGLCodeApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.ItemCategoryApproval:
                    var icat = record as ItemCategory;
                    if (icat != null)
                    {
                        EmailSendApproval(icat.ItemCategoryName, CommonString.ItemCategoryEmailText, notifyUserIds);
                    }
                    //SendItemCategoryApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.AddItemClassApproval:
                    var icls = record as ItemClass;
                    if (icls != null)
                    {
                        EmailSendApproval(icls.ItemClassName, CommonString.AddItemClassEmailText, notifyUserIds);
                    }
                    //SendItemClassApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.JobCommissionerApproval:
                    var custfr = record as CustomerForeman;
                    if (custfr != null)
                    {
                        EmailSendApproval(custfr.FirstName + "" + custfr.LastName, CommonString.JobCommissionerEmailText, notifyUserIds);
                    }
                    //SendJobCommissionerApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.TicketClassApproval:
                    var jtcls = record as JobClassType;
                    if (jtcls != null)
                    {
                        EmailSendApproval(jtcls.JobClassTypeName, CommonString.TicketClassEmailText, notifyUserIds);
                    }
                    //SendTicketClassApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.EmployeeTitleApproval:
                    var emptt = record as EmployeeTitle;
                    if (emptt != null)
                    {
                        EmailSendApproval(emptt.EmployeeTitleName, CommonString.EmployeeTitleApproval, notifyUserIds);
                    }
                    //SendEmployeeTitleApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.UserRolePermissionApproval:
                    var rol = record as Role;
                    if (rol != null)
                    {
                        EmailSendApproval(rol.RoleName, CommonString.UserRolePermissionApproval, notifyUserIds);
                    }
                    //SendUserRoleApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.CustomerRateApproval:
                    var cpsd = record as CustomerPriceSheetDetail;
                    if (cpsd != null)
                    {
                        EmailSendApproval(cpsd.Price.ToString(), CommonString.CustomerRateApproval, notifyUserIds);
                    }
                    //SendCustomerRateApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.OnboardingProfileApproval:
                    var obt = record as OnboardingTemplate;
                    if (obt != null)
                    {
                        EmailSendApproval(obt.TemplateName, CommonString.OnboardingTemplateEmailText, notifyUserIds);
                    }
                    //SendOnboardingProfileApprovalEmail(record, notifyUserIds);
                    break;
                case CommonString.TimeOffRequestApproval:
                    var tor = record as TimeOffRequest;
                    if (tor != null)
                    {
                        var timeofreq = db.Users.FirstOrDefault(r => r.ID == tor.EmployeeId);

                        EmailSendApproval(timeofreq.FirstName + " " + timeofreq.LastName, CommonString.TimeOffRequestApproval, notifyUserIds);
                    }
                    break;
                case CommonString.VendorPaymentMethodApproval:
                    var epm = record as EquipmentPaymentMethod;
                    if (epm != null)
                    {
                        EmailSendApproval(epm.PaymentMethodName, CommonString.PaymentMethodEmailText, notifyUserIds);
                    }
                    break;
                case CommonString.VendorApproval:
                    var vndm = record as VendorMaster;
                    if (vndm != null)
                    {
                        EmailSendApproval(vndm.VendorName, CommonString.VendorApproval, notifyUserIds);
                    }
                    break;
                case CommonString.ChangeOrdersApproval:
                    var cor = record as ChangeOrderRequest;
                    if (cor != null)
                    {
                        EmailSendApproval(cor.ChangeOrderNumber, CommonString.ChangeOrdersApproval, notifyUserIds);
                    }
                    break;
                case CommonString.AssetApproval:
                    var asa = record as AssignAsset;
                    if (asa != null)
                    {
                        var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == asa.Id).AssignAssetNo;
                        EmailSendApproval(AssetNO, CommonString.AssetLocationApproval, notifyUserIds);
                    }
                    break;
                case CommonString.AssetLocationApproval:
                    var coa = record as AssetLocation;
                    if (coa != null)
                    {
                        var AssetNO = db.AssetLocation.FirstOrDefault(r => r.AssetLocationId == coa.AssetLocationId).AssetLocationName;
                        EmailSendApproval(AssetNO, CommonString.AssetLocationApproval, notifyUserIds);
                    }
                    break;
                case CommonString.AssetCategoryApproval:
                    var lsa = record as AssetCategory;
                    if (lsa != null)
                    {
                        var AssetNO = db.AssetCategory.FirstOrDefault(r => r.AssetCategoryId == lsa.AssetCategoryId).AssetCategoryName;
                        EmailSendApproval(AssetNO, CommonString.AssetCategoryApproval, notifyUserIds);
                    }
                    break;
                case CommonString.EmployeeApproval:
                    var user = record as Employee;
                    if (user != null)
                    {
                        EmailSendApproval(user.FirstName + "" + user.LastName, CommonString.UserEmailText, notifyUserIds);
                    }
                    break;
                case CommonString.BillsApproval:
                    var poi = record as PurchaseOrderInvoices;
                    if (poi != null)
                    {
                        EmailSendApproval(poi.InvoiceNo, CommonString.BillsApproval, notifyUserIds);
                    }
                    break;
                case CommonString.PayRaiseApproval:
                    var uph = record as UserPayRaiseHistory;
                    if (uph != null)
                    {
                        string stringValue = Enum.GetName(typeof(PayrollEnums.RegularPayType), uph.RegularPayType);
                        EmailSendApproval(stringValue, CommonString.PayRaiseApproval, notifyUserIds);
                    }
                    break;
                case CommonString.InvoiceApproval:
                    var jti = record as JobTicketInvoice;
                    if (jti != null)
                    {
                        EmailSendApproval(jti.InvoiceNo.ToString(), CommonString.InvoiceApproval, notifyUserIds);
                    }
                    break;
                case CommonString.StandAloneInvoiceApproval:
                    var stjti = record as JobTicketInvoice;
                    if (stjti != null)
                    {
                        EmailSendApproval(stjti.InvoiceNo.ToString(), CommonString.StandAloneInvoiceApproval, notifyUserIds);
                    }
                    break;
                case CommonString.EmployeeTransferApproval:
                    var eth = record as EmployeeTransferHistory;
                    if (eth != null)
                    {
                        var emp = db.Users.FirstOrDefault(r => r.ID == eth.UserId);
                        EmailSendApproval(emp.FirstName + " " + emp.LastName, CommonString.EmployeeTransferApproval, notifyUserIds);
                    }
                    break;
                default:
                    break;
            }
        }

        public void EmailSendApproval(string ApprovalTypeName, string SubjectText, List<Guid> notifyUserIds = null)
        {
            using var db = _tenantDbContextFactory.Create();
            var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
            var commaSeparatedEmails = string.Join(",", userEmails);

            var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ApprovalsRequest.html";
            string readdata = File.ReadAllText(path);
            var body = "";
            string replaceReason = Regex.Replace(readdata, "@ApprovalName", SubjectText);

            var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
            body = Regex.Replace(replaceReason, "@UniqueName", ApprovalTypeName);
            body = Regex.Replace(body, "@APTypeName", SubjectText);
            body = Regex.Replace(body, "@AaprovalRequestpath", aaprovalRequestpath);

            string subject = SubjectText + " - " + ApprovalTypeName + " " + CommonString.ApprovalRequestEmailSubject;

            BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, CommonString.ApprovalRequestEmailTitle));
        }

        #region OLD EMAIL METHOD

        ////public void SendItemCodeApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var itemCode = record as ItemCode;
        ////    if (itemCode != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ApprovalsRequest.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.ItemCodeApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Item Code <b>{itemCode.ItemCodeName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = CommonString.ItemCodeEmailText + " - " + itemCode.ItemCodeName + " " + CommonString.ApprovalRequestEmailSubject;

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, CommonString.ApprovalRequestEmailTitle));
        ////    }
        ////}

        ////public void SendLeaseLocationApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var leaseLocation = record as LeaseLocation;
        ////    if (leaseLocation != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.LeaseLocationApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Lease Location <b>{leaseLocation.LeaseLocationName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Lease Location - {leaseLocation.LeaseLocationName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendAFENumberApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var afeNumber = record as AFENumber;
        ////    if (afeNumber != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.AFENumerApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The AFE Number <b>{afeNumber.AFENumberOrAFEProperty}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"AFE Number - {afeNumber.AFENumberOrAFEProperty} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendJobTicketApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var jobTicket = record as JobTicket;
        ////    if (jobTicket != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.JobTicketApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The JobTicket No. <b>{jobTicket.JobTicketNo}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"JobTicket No. -{jobTicket.JobTicketNo} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendExpenseApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var expense = record as Expense;

        ////    var exptypename = db.ExpenseType.FirstOrDefault(r => r.ExpenseTypeId == expense.ExpenseTypeId).ExpenseTypeName;
        ////    if (expense != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.ExpenseApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Expense <b>{exptypename}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Expense -{exptypename} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendProjectQuotesApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var project = record as Project;

        ////    if (project != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.ProjectQuotesApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Project Quote <b>{project.ProjectName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Project Quote -{project.ProjectName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendBidClassApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var afeNumber = record as BidClassMaster;
        ////    if (afeNumber != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.BidClassApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Bid Class <b>{afeNumber.BidClassName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Bid Class - {afeNumber.BidClassName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendBidItemApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var afeNumber = record as BidItemMaster;
        ////    if (afeNumber != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.BidItemApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Bid Item <b>{afeNumber.BidItemName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Bid Item - {afeNumber.BidItemName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendPurchaseOrderApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var purchaseOrder = record as PurchaseOrder;
        ////    if (purchaseOrder != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Purchase Order No. <b>{purchaseOrder.PurchaseOrderNo}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Purchase Order No - {purchaseOrder.PurchaseOrderNo} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendDepartmentApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var department = record as Department;
        ////    if (department != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Department Name <b>{department.DepartmentName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Department - {department.DepartmentName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendGLCodeApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var equipmentGLCode = record as EquipmentGLCode;
        ////    if (equipmentGLCode != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Equipment GLCode <b>{equipmentGLCode.GLCode}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Equipment GLCode - {equipmentGLCode.GLCode} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendItemCategoryApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var itemCategory = record as ItemCategory;
        ////    if (itemCategory != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Item Category <b>{itemCategory.ItemCategoryName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Item Category - {itemCategory.ItemCategoryName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendItemClassApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var itemClass = record as ItemClass;
        ////    if (itemClass != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Item Class <b>{itemClass.ItemClassName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Item Class - {itemClass.ItemClassName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendJobCommissionerApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var customerForeman = record as CustomerForeman;
        ////    if (customerForeman != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Job Commisioner <b>{customerForeman.FirstName + " " + customerForeman.LastName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Job Commisioner - {customerForeman.FirstName + " " + customerForeman.LastName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendTicketClassApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var jobClassType = record as JobClassType;
        ////    if (jobClassType != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Job Ticket Class Type <b>{jobClassType.JobClassTypeName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Job Ticket Class Type - {jobClassType.JobClassTypeName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendEmployeeTitleApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var employeeTitle = record as EmployeeTitle;
        ////    if (employeeTitle != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Employee Title <b>{employeeTitle.EmployeeTitleName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Employee Title - {employeeTitle.EmployeeTitleName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendUserRoleApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var role = record as Role;
        ////    if (role != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The User Role & Permission <b>{role.RoleName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"User Role & Permission - {role.RoleName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendCustomerRateApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var customerPriceSheetDetail = record as CustomerPriceSheetDetail;
        ////    if (customerPriceSheetDetail != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Customer Rate is <b>{customerPriceSheetDetail.Price}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Customer Rate - {customerPriceSheetDetail.Price} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        ////public void SendOnboardingProfileApprovalEmail(object record, List<Guid> notifyUserIds = null)
        ////{
        ////    var onboardingTemplate = record as OnboardingTemplate;
        ////    if (onboardingTemplate != null)
        ////    {
        ////        var userEmails = db.Users.Where(p => notifyUserIds.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).Select(p => p.EmailId).ToList();
        ////        var commaSeparatedEmails = string.Join(",", userEmails);

        ////        var path = _hostingEnvironment.ContentRootPath + @"\EmailTemplates\ItemCodesApprovals.html";
        ////        string readdata = File.ReadAllText(path);
        ////        var body = "";
        ////        string replaceReason = Regex.Replace(readdata, "@ApprovalName", CommonString.PurchaseOrderApproval);

        ////        var aaprovalRequestpath = _configuration.GetSection("WebBaseUrl").Value + "/ApprovalRequest/Index";
        ////        var text = $" The Onboarding Profile Template is <b>{onboardingTemplate.TemplateName}</b> is waiting for your approval.<b><br/>" +
        ////                    $"<a href='{aaprovalRequestpath}'>Click here to approve/reject.</a> ";
        ////        body = Regex.Replace(replaceReason, "@TextContent", text);

        ////        string subject = $"Onboarding Profile Template - {onboardingTemplate.TemplateName} is waiting for approval";

        ////        BackgroundJob.Enqueue(() => SendEmail(commaSeparatedEmails, subject, body, "Rogue Energy Service"));
        ////    }
        ////}

        #endregion

        public ApiResponseModel GetIconNotificationList(Guid requestedId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                NotificationViewModelData notificationViewModelData = new NotificationViewModelData();
                if (requestedId != Guid.Empty)
                {
                    var nlist = new List<NotificationViewModel>();

                    var usernotifications = (from un in db.Notification
                                             where un.Status == (int)StatusEnum.Active && un.UserId == requestedId
                                             select new NotificationViewModel
                                             {
                                                 Id = un.Id,
                                                 UserId = un.UserId,
                                                 Message = un.Message,
                                                 MessageHtml = un.MessageHtml,
                                                 IsRead = un.IsRead,
                                                 Type = un.Type,
                                                 TypeId = un.TypeId,
                                                 Title = un.Title,
                                                 ReadDate = un.ReadDate,
                                                 CreatedDate = un.CreatedDate
                                             }).AsEnumerable()
                                .Select(n => new NotificationViewModel
                                {
                                    Id = n.Id,
                                    UserId = n.UserId,
                                    Message = n.Message,
                                    MessageHtml = n.MessageHtml,
                                    IsRead = n.IsRead,
                                    ReadDate = n.ReadDate,
                                    Type = n.Type,
                                    TypeId = n.TypeId,
                                    Title = n.Title,
                                    CreatedDate = n.CreatedDate
                                }).OrderBy(x => x.IsRead).ThenByDescending(x => x.CreatedDate);

                    notificationViewModelData.Total = usernotifications.Where(x => x.IsRead == false).Count();

                    nlist.AddRange(usernotifications.Take(CommonMethods.NotificationCount).ToList());

                    notificationViewModelData.Data = nlist.OrderBy(x => x.IsRead).ThenByDescending(x => x.CreatedDate).Take(CommonMethods.NotificationCount).ToList();
                }
                if (notificationViewModelData.Data.Count == 0)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                response.Data = notificationViewModelData;
                return response;
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        #region PO Status Update

        public ApiResponseModel CheckOpenPOCriteriaStatus(Guid purchaseOrderId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                #region 2.Billing Error

                //for billable
                //string BillableName = (from po in db.PurchaseOrder
                //                       join b in db.Billable on po.BillableId equals b.BillableId
                //                       where po.PurchaseOrderId == purchaseOrderId
                //                       select b.BillableName).FirstOrDefault();

                //if (BillableName.ToLower() != "no") //No Billable
                //{
                var equpmentPo = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var flletPo = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Hours).Sum();
                var haulPo = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var servicePo = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();
                var materialPo = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Select(x => x.Quantity).Sum();

                decimal ttlUsedPoItem = equpmentPo + flletPo + haulPo + servicePo + materialPo;

                //var ttlPoIte = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(x => x.ReceivedQty).Sum();

                decimal ttlPoItemReceive = (from POR in db.PurchaseOrderReceiveItems
                                            join PORD in db.PurchaseOrderReceiveItemsDetail on POR.Id equals PORD.POReceiveItemId
                                            where POR.PurchaseOrderId == purchaseOrderId
                                            select
                                            PORD.ReceiveQty
                                    ).Sum();

                if (ttlUsedPoItem != ttlPoItemReceive)
                {
                    //Billing Error
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.BillingError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.BillingError;
                        response.Message = "Billing Error.";
                        return response;
                    }
                }
                //}

                #endregion

                #region 3.Order Not Received

                // int PurchaseOrderDetails = db.PurchaseOrderDetail.Count(p => p.PurchaseOrderId == purchaseOrderId && p.Qty != p.ReceivedQty);

                decimal PurchaseOrderDetailsTotalQty = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Select(p => p.Qty).Sum();
                if (PurchaseOrderDetailsTotalQty != ttlPoItemReceive)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.OrderNotReceived);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.OrderNotReceived;
                        response.Message = "Order Not Received.";
                        return response;
                    }
                }

                #endregion

                #region 4.Missing Invoice  -> Now Commented For New Changes

                //bool purchaseOrderInvoice = db.PurchaseOrderInvoices.Any(p => p.PurchaseOrderId == purchaseOrderId /*&& p.ApprovedStatus == (int)ApprovedStatusEnum.Approved*/);
                //if (!purchaseOrderInvoice)
                //{
                //    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MissingInvoice);
                //    if (updatePOCriteriaStatus)
                //    {
                //        //Updated OCriteriaStatus Succesfully
                //        response.Code = (int)POCriteriaStatusEnum.MissingInvoice;
                //        response.Message = "Missing Invoice.";
                //        return response;
                //    }
                //}

                #endregion

                #region 5.Pricing Error  -> Old Commented Code Before Multiple PO Invoices

                //decimal poAmount = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
                //decimal invoiceAmount = db.PurchaseOrderInvoices.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId).GrandTotal;
                //if (poAmount != invoiceAmount)
                //{
                //    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.PricingError);
                //    if (updatePOCriteriaStatus)
                //    {
                //        //Updated OCriteriaStatus Succesfully
                //        response.Code = (int)POCriteriaStatusEnum.PricingError;
                //        response.Message = "Pricing Error.";
                //        return response;
                //    }
                //}

                #endregion

                #region 5.Pricing Error

                decimal poAllBillableItemAmount = db.PurchaseOrderDetail.Where(p => p.PurchaseOrderId == purchaseOrderId && p.IsBillable == true).Sum(p => p.Total);
                decimal allInvoiceItemAmount = (from poid in db.PurchaseOrderInvoiceDetail
                                                join poi in db.PurchaseOrderInvoices on poid.InvoiceId equals poi.InvoiceId
                                                where poi.PurchaseOrderId == purchaseOrderId
                                                select poid.Total
                                                ).Sum();
                if (poAllBillableItemAmount != allInvoiceItemAmount)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.PricingError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.PricingError;
                        response.Message = "Pricing Error.";
                        return response;
                    }
                }

                #endregion


                #region 1.MarkUp Error
                //var equpmentPottl = db.JobTicketEquipmentsDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);

                var equpmentPottl = (from jed in db.JobTicketEquipmentsDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                //var flletPottl = db.JobTicketFleetDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var flletPottl = (from jed in db.JobTicketFleetDetail
                                  join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                  where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                  select new { jed.Amount }).Sum(p => p.Amount);
                //var haulPottl = db.JobTicketHaulDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var haulPottl = (from jed in db.JobTicketHaulDetail
                                 join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                 where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                 select new { jed.Amount }).Sum(p => p.Amount);
                //var servicePottl = db.JobTicketServiceDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var servicePottl = (from jed in db.JobTicketServiceDetail
                                    join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                    where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                    select new { jed.Amount }).Sum(p => p.Amount);
                //var materialPottl = db.JobTicketMaterialDetail.Where(p => p.PurchaseOrderId == purchaseOrderId).Sum(p => p.Amount);
                var materialPottl = (from jed in db.JobTicketMaterialDetail
                                     join j in db.JobTicket on jed.JobTicketId equals j.JobTicketId
                                     where j.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jed.PurchaseOrderId == purchaseOrderId
                                     select new { jed.Amount }).Sum(p => p.Amount);

                var cost = db.PurchaseOrderInvoices.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved).Sum(p => p.GrandTotal);

                var totalSales = equpmentPottl + flletPottl + haulPottl + servicePottl + materialPottl;

                var totalNetProfit = totalSales > 0 ? ((totalSales - cost) / totalSales) * 100 : 0;

                var NetProfitRatio = db.POMinNetProfitMarginMaster.FirstOrDefault().POProfitMargin;

                if (NetProfitRatio > totalNetProfit)
                {
                    bool updatePOCriteriaStatus = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.MarkUpError);
                    if (updatePOCriteriaStatus)
                    {
                        //Updated OCriteriaStatus Succesfully
                        response.Code = (int)POCriteriaStatusEnum.MarkUpError;
                        response.Message = "MarkUp Error.";
                        return response;
                    }
                }

                #endregion

                #region 0. No Error

                bool noError = UpdatePOCriteriaStatus(purchaseOrderId, (int)POCriteriaStatusEnum.NoError);
                if (noError)
                {
                    //PO Meet All Criteria
                    response.Code = (int)POCriteriaStatusEnum.NoError;
                    response.Message = "PO Meet All Criteria.";
                    return response;
                }

                #endregion

                #region IF No Error Then Update POStatus TO ReadyToBatch

                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderId);
                if (purchaseOrder != null && purchaseOrder.POStatus == (int)POStatusEnum.ReadyToBatch)
                {
                    purchaseOrder.POStatus = (int)POStatusEnum.ReadyToBatch;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                }

                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo CheckOpenPOCriteriaStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Check Open PO Criteria Status failed.";
            }
            return response;
        }

        public bool UpdatePOCriteriaStatus(Guid PurchaseOrderId, int value)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {
                PurchaseOrder purchaseOrder = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == PurchaseOrderId);
                if (purchaseOrder != null && purchaseOrder.POCriteriaStatus != value)
                {
                    purchaseOrder.POCriteriaStatus = value;
                    db.Entry(purchaseOrder).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CommonRepo UpdatePOCriteriaStatus - {ex}");
                return false;
            }
            return true;
        }
        #endregion

        public DataTable ToDataTable<T>(List<T> items)
        {
            using var db = _tenantDbContextFactory.Create();
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in Props)
            {
                Type propType = prop.PropertyType;
                if (Nullable.GetUnderlyingType(propType) != null)
                {
                    propType = Nullable.GetUnderlyingType(propType);
                }

                dataTable.Columns.Add(prop.Name, propType);
            }

            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    var value = Props[i].GetValue(item, null);
                    if (value == null && Nullable.GetUnderlyingType(Props[i].PropertyType) != null)
                    {
                        // If the value is null and the property is nullable, assign DBNull.Value
                        values[i] = DBNull.Value;
                    }
                    else
                    {
                        values[i] = value;
                    }
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }
        public ApiResponseModel GetCustomersByBranchIds(List<long> branchIds)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (branchIds == null || branchIds.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "No branch selected.";
                    response.Data = new List<SelectListItem>();
                    return response;
                }

                var ListOfCustomer = (from map in db.BranchLocationCustomerMapping
                                      join c in db.Customer on map.CustomerId equals c.CustomerId
                                      where branchIds.Contains(map.BranchId)
                                            && c.Status == (int)StatusEnum.Active
                                            && c.ParentCustomerId == null
                                            && c.IsSubCustomer == false
                                      orderby c.CustomerName
                                      select new SelectListItem
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString()
                                      })
                                      .Distinct()
                                      .ToList();

                response.Code = 200;
                response.Data = ListOfCustomer;
                response.Message = ListOfCustomer.Any() ? "CustomersList Success." : "No customers found.";

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetCustomersByBranchIds - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to load customers.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public List<SelectListItem> GetSubCustomersByParent(long parentCustomerId)
        {
            using var db = _tenantDbContextFactory.Create();
            try
            {
                var subCustomers = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                          && c.IsSubCustomer == true
                                          && c.ParentCustomerId == parentCustomerId
                                    orderby c.CustomerName
                                    select new SelectListItem
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
                                    }).ToList();

                return subCustomers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetSubCustomersByParent - {ex}");
                return new List<SelectListItem>();
            }
        }

    }
}

