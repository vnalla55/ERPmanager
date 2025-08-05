using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using static System.Net.Mime.MediaTypeNames;
using SendGrid;
using Hangfire;
using System.Text.RegularExpressions;
using Rogue.API.Helpers;
using System.IO;
using System.Data;
using Intuit.Ipp.Core.Configuration;


namespace Rogue.API.Repository
{
    public interface IApprovalsRequestsRepo
    {

        /// <summary>
        /// Get Work Flow Approval list from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApprovalsRequestsRepoList(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// This is use for Work Flow Approval grid column Approval Type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ApprovalTypeFilter(Guid currentUserId);

        /// <summary>
        /// Change approval request status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and ID identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId, string ApprovalTypeName, bool IsDirectSuperAdmin = false, bool IsVendor = false);
    }

    public class ApprovalsRequestsRepo : IApprovalsRequestsRepo
    {
        private readonly ILogger<ApprovalsRequestsRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _commonRepo;
        private readonly IBillDotComRepository _billDotComRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ApprovalsRequestsRepo(ILogger<ApprovalsRequestsRepo> logger, IConfiguration configuration, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo, IBillDotComRepository billDotComRepo, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _commonRepo = commonRepo;
            _billDotComRepo = billDotComRepo;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetApprovalsRequestsRepoList(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                ApprovalsRequestsListViewModelData workFlowApprovalListViewModelData = new ApprovalsRequestsListViewModelData();
                List<ApprovalsRequestsListViewModel> model = new List<ApprovalsRequestsListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_WFApprovalsRequestList")
                    .WithSqlParam("@Status", (int)StatusEnum.Active)
                    .WithSqlParam("@UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ApprovalsRequestsListViewModel>().ToList();
                   });
                IQueryable<ApprovalsRequestsListViewModel> workFlowApprovalListViewModel = model.AsQueryable();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    workFlowApprovalListViewModel = workFlowApprovalListViewModel.ToList().AsQueryable().Where(e =>
                                                (e.ApprovalType != null && e.ApprovalType.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.RequestBy != null && e.RequestBy.ToLower().Contains(searchRequest.searchText.ToLower()))
                                                //|| (e.CreateDate != null && e.CreateDate.Contains(searchRequest.searchText.ToLower()))
                                                );
                }
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyFiltering(searchRequest.request.Filters);
                workFlowApprovalListViewModelData.Total = workFlowApprovalListViewModel.Count();
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplySorting(searchRequest.request.Sorts);
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                workFlowApprovalListViewModelData.Data = workFlowApprovalListViewModel.ToList();
                response.Data = workFlowApprovalListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApprovalsRequestsRepo GetApprovalsRequestsRepoList - {ex}");
                return null;
            }
        }


        public ApiResponseModel ApprovalTypeFilter(Guid currentUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                var ListOfFilter = new List<SelectListItem>();
                if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                {
                    ListOfFilter = (from wfr in db.ApprovalRequest
                                    join wfat in db.WorkFlowApprovalType on wfr.ApprovalTypeId equals wfat.Id
                                    where wfr.Status == (int)StatusEnum.Active
                                    orderby wfr.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = wfat.ApprovalName,
                                    }).Distinct().ToList();
                }
                else
                {
                    ListOfFilter = (from wfr in db.ApprovalRequest
                                    join wfat in db.WorkFlowApprovalType on wfr.ApprovalTypeId equals wfat.Id
                                    where wfr.Status == (int)StatusEnum.Active
                                    & wfr.CreatedBy == userRequiredInfo.ID
                                    orderby wfr.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = wfat.ApprovalName,
                                    }).Distinct().ToList();
                }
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
                    response.Message = " ApprovalTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApprovalsRequestsRepo ApprovalTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApprovalTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #region Change Approve Status Approval Type wise
        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId, string approvalTypeName, bool IsDirectSuperAdmin, bool IsVendor)
        {
            using var db = _tenantDbContextFactory.Create();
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
                                                               select r.RoleName).ToList(),
                                                  ID = a.ID
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }

                ApprovalRequest approvalrequest = new ApprovalRequest();
                if (IsDirectSuperAdmin)
                {
                    if (IsVendor)
                    {
                        approvalrequest = db.ApprovalRequest.Where(r => r.UniqueId == Convert.ToString(request.NewId) && r.Status == (int)StatusEnum.Active && r.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending).FirstOrDefault();
                    }
                    else
                    {
                        //for publish error reoslve below line added
                        // approvalrequest = db.ApprovalRequest.Where(r => r.UniqueId == Convert.ToString(request.Id==Guid.Empty? request.IdLong: request.Id) && r.Status == (int)StatusEnum.Active && r.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending).FirstOrDefault();
                        approvalrequest = db.ApprovalRequest.Where(r => r.UniqueId == (request.Id == Guid.Empty
                                                                                        ? request.IdLong.ToString()
                                                                                        : request.Id.ToString())
                                                                                    && r.Status == (int)StatusEnum.Active
                                                                                    && r.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending)
                                                                                .FirstOrDefault();
                    }
                }
                else
                {
                    approvalrequest = db.ApprovalRequest.Where(r => r.Id == request.Id && r.Status == (int)StatusEnum.Active).FirstOrDefault();
                }

                if (approvalrequest != null)
                {

                    var wfrequest = db.WorkFlowApprovalRequest.Where(r => r.Id == approvalrequest.WorkFlowApprovalRequestId).FirstOrDefault();

                    if (string.IsNullOrEmpty(approvalTypeName))
                    {
                        approvalTypeName = db.WorkFlowApprovalType.FirstOrDefault(r => r.Id == wfrequest.ApprovalTypeId).ApprovalName;
                    }

                    bool IsSuperAdmin = false;

                    if (userRequiredInfo.userRoles.Contains("Super Admin"))
                    {
                        IsSuperAdmin = true;
                    }

                    // Handle the specific type of record (ItemCode, PO, BidItem, etc.)
                    object record = _commonRepo.GetRecordBasedOnApprovalType(approvalTypeName, approvalrequest.UniqueId);

                    if (record != null)
                    {
                        response = ApprovalTypeChangeStatus(record, request, approvalrequest, userRequiredInfo, wfrequest, IsSuperAdmin, approvalTypeName);
                    }
                    else
                    {
                        response.Message = CommonString.NoRecordFound;
                        response.Code = (int)HttpStatusCode.NotFound;
                    }
                } // If not Found in Approval Request then Super Admin Approved Data /// Grid Single / Multiple record Update 
                else
                {
                    // Handle the specific type of record (ItemCode, PO, BidItem, etc.)
                    object record = null;
                    if (IsVendor)
                    {
                        record = _commonRepo.GetRecordBasedOnApprovalType(approvalTypeName, request.NewId.ToString());
                    }
                    else
                    {
                        record = _commonRepo.GetRecordBasedOnApprovalType(approvalTypeName, request.Id == Guid.Empty ? request.IdLong.ToString() : request.Id.ToString());
                    }
                    response = ApprovalTypeChangeStatus(record, request, null, userRequiredInfo, null, true, approvalTypeName);


                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApprovalsRequestsRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        #endregion

        #region Common Method
        public bool SuperAdmin(ApproveRejectViewModel request, ApprovalRequest approvalRequest, Guid approvedby)
        {
            DateTime Currentdate = DateTime.Now;

            approvalRequest.ApprovedStatus1 = request.ApprovedStatus;
            approvalRequest.Approver1Date = Currentdate;
            approvalRequest.Approver1Reason = request.RejectReason;
            approvalRequest.ApprovedBy1 = approvedby;
            approvalRequest.ApprovedStatus2 = request.ApprovedStatus;
            approvalRequest.Approver2Date = Currentdate;
            approvalRequest.Approver2Reason = request.RejectReason;
            approvalRequest.ApprovedBy2 = approvedby;

            approvalRequest.ApprovedStatus3 = request.ApprovedStatus;
            approvalRequest.Approver3Date = Currentdate;
            approvalRequest.Approver3Reason = request.RejectReason;
            approvalRequest.ApprovedBy3 = approvedby;

            db.SaveChanges();

            return true;
        }

        private ApiResponseModel ApprovalTypeChangeStatus(object record, ApproveRejectViewModel request, ApprovalRequest approvalRequest, UserModel userRequiredInfo, WorkFlowApprovalRequest wfrequest, bool IsSuperAdmin, string approvaltypename)
        {
            using var db = _tenantDbContextFactory.Create();
            using IDbContextTransaction transaction = db.Database.BeginTransaction();
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                bool IsUpdateStatus = false;

                string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;

                if (record != null)
                {
                    // Super Admin then no condition apply
                    if (IsSuperAdmin)
                    {
                        // Super Admin Direct Grid & Multiple Approve / Reject Apply
                        if (approvalRequest != null && approvalRequest.Id != Guid.Empty)
                        {
                            SuperAdmin(request, approvalRequest, userRequiredInfo.ID);


                            List<Notification> deleteOldNotification = db.Notification.Where(p => p.WorkFlowRequestId == approvalRequest.WorkFlowApprovalRequestId && p.Type == approvalRequest.ApprovalTypeId && p.TypeId == approvalRequest.UniqueId).ToList();
                            if (deleteOldNotification != null && deleteOldNotification.Count > 0)
                            {
                                foreach (var oldNotification in deleteOldNotification)
                                {
                                    oldNotification.Status = (int)StatusEnum.Deleted;
                                    db.Entry(oldNotification).State = EntityState.Modified;
                                }
                                db.SaveChanges();
                            }
                        }

                        IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);

                        if (IsUpdateStatus)
                        {
                            response.Message = $"Super Admin has record {approvedStatusText} successfully.";
                        }
                        else
                        {
                            if (approvaltypename == CommonString.ProjectQuotesApproval && !IsUpdateStatus)
                            {
                                response.Message = "Bid Quote needs to have at least 1 Bid Item for approval.";
                                response.Code = (int)HttpStatusCode.Forbidden;
                            }
                            else if (approvaltypename == CommonString.ChangeOrdersApproval && !IsUpdateStatus)
                            {
                                response.Message = "Change Order Request needs to have at least 1 Bid Item for approval.";
                                response.Code = (int)HttpStatusCode.Forbidden;
                            }
                            else
                            {
                                response.Message = CommonString.InternalServerError;
                                response.Code = (int)HttpStatusCode.InternalServerError;
                            }
                        }
                    }
                    else
                    {
                        if (wfrequest.HierarchyLevel == 1)
                        {
                            if (approvalRequest.Approver1 != null && approvalRequest.AlternateApprover1 != null && approvalRequest.ApprovedStatus1 == (int)ApprovedStatusEnum.Pending)
                            {
                                if (approvalRequest.Approver1 == userRequiredInfo.ID || approvalRequest.AlternateApprover1 == userRequiredInfo.ID)
                                {
                                    approvalRequest.ApprovedStatus1 = request.ApprovedStatus;
                                    approvalRequest.Approver1Date = DateTime.Now;
                                    approvalRequest.Approver1Reason = request.RejectReason;
                                    approvalRequest.ApprovedBy1 = userRequiredInfo.ID;

                                    db.SaveChanges();

                                    IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);

                                    if (IsUpdateStatus)
                                    {
                                        response.Message = $"Approver1 or AlternateApprover1 {approvedStatusText} successfully.";
                                    }
                                    else
                                    {
                                        response.Message = CommonString.InternalServerError;
                                        response.Code = (int)HttpStatusCode.InternalServerError;
                                    }

                                }
                                else
                                {
                                    response.Code = (int)HttpStatusCode.NotFound;
                                    response.Message = CommonString.NoRecordFound;
                                }
                            }
                        }
                        else if (wfrequest.HierarchyLevel == 2)
                        {
                            if (approvalRequest.Approver1 != null && approvalRequest.Approver1Date != null
                                && approvalRequest.ApprovedStatus1 == (int)ApprovedStatusEnum.Approved)
                            {
                                if (approvalRequest.Approver2 == userRequiredInfo.ID || approvalRequest.AlternateApprover2 == userRequiredInfo.ID)
                                {
                                    //For Approver 2 Or alternate approver 2 record is approve
                                    approvalRequest.ApprovedStatus2 = request.ApprovedStatus;
                                    approvalRequest.Approver2Date = DateTime.Now;
                                    approvalRequest.Approver2Reason = request.RejectReason;
                                    approvalRequest.ApprovedBy2 = userRequiredInfo.ID;

                                    db.SaveChanges();

                                    IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);

                                    if (IsUpdateStatus)
                                    {
                                        response.Message = $"Approver2 or AlternateApprover2 {approvedStatusText} successfully.";
                                    }
                                    else
                                    {
                                        response.Message = CommonString.InternalServerError;
                                        response.Code = (int)HttpStatusCode.InternalServerError;
                                    }

                                }
                            }
                            else if (approvalRequest.Approver1 == userRequiredInfo.ID || approvalRequest.AlternateApprover1 == userRequiredInfo.ID)
                            {
                                approvalRequest.ApprovedStatus1 = request.ApprovedStatus;
                                approvalRequest.Approver1Date = DateTime.Now;
                                approvalRequest.Approver1Reason = request.RejectReason;
                                approvalRequest.ApprovedBy1 = userRequiredInfo.ID;

                                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                                {
                                    approvalRequest.ApprovedStatus2 = (int)ApprovedStatusEnum.Pending;

                                    SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                                    {
                                        Message = CommonString.NotifyWhenApprovalTypeAddOrUpdateAndRuleApply.Replace("#ApprovalTypeName#", approvaltypename)
                                                                                                             .Replace("#UniqueNo#", approvalRequest.UniqueNo)
                                                                                                             .Replace("#RedirectUrl#", "/ApprovalRequest/Index"),
                                        Type = approvalRequest.ApprovalTypeId,
                                        TypeId = approvalRequest.UniqueId,
                                        WorkFlowRequestId = wfrequest.Id
                                    };
                                    if (wfrequest.IsSendAlertAlternateApprover)
                                    {
                                        _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver2.Value, wfrequest.AlternateApprover2.Value });
                                        _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver2.Value, wfrequest.AlternateApprover2.Value });
                                    }
                                    else
                                    {
                                        _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver2.Value });
                                        _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver2.Value });
                                    }
                                }
                                else
                                {
                                    approvalRequest.ApprovedStatus2 = (int)ApprovedStatusEnum.Draft;
                                }
                                db.SaveChanges();

                                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                                {
                                    IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);

                                }
                                response.Message = $"Approver1 or AlternateApprover1 {approvedStatusText} successfully.";

                            }
                        }
                        else if (wfrequest.HierarchyLevel == 3)
                        {
                            if (approvalRequest.Approver2 != null && approvalRequest.Approver2Date != null
                                && approvalRequest.ApprovedStatus2 == (int)ApprovedStatusEnum.Approved)
                            {
                                if (approvalRequest.Approver3 == userRequiredInfo.ID || approvalRequest.AlternateApprover3 == userRequiredInfo.ID)
                                {
                                    //For Approver 3 Or alternate approver 3 record is approve
                                    approvalRequest.ApprovedStatus3 = request.ApprovedStatus;
                                    approvalRequest.Approver3Date = DateTime.Now;
                                    approvalRequest.Approver3Reason = request.RejectReason;
                                    approvalRequest.ApprovedBy3 = userRequiredInfo.ID;

                                    db.SaveChanges();

                                    IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);

                                    if (IsUpdateStatus)
                                    {
                                        response.Message = $"Approver3 or AlternateApprover3 {approvedStatusText} successfully.";
                                    }
                                    else
                                    {
                                        response.Message = CommonString.InternalServerError;
                                        response.Code = (int)HttpStatusCode.InternalServerError;
                                    }

                                }
                            }
                            else if (approvalRequest.Approver1 != null && approvalRequest.Approver1Date != null
                                && approvalRequest.ApprovedStatus1 == (int)ApprovedStatusEnum.Approved)
                            {
                                if (approvalRequest.Approver2 == userRequiredInfo.ID || approvalRequest.AlternateApprover2 == userRequiredInfo.ID)
                                {
                                    approvalRequest.ApprovedStatus2 = request.ApprovedStatus;
                                    approvalRequest.Approver2Date = DateTime.Now;
                                    approvalRequest.Approver2Reason = request.RejectReason;
                                    approvalRequest.ApprovedBy2 = userRequiredInfo.ID;
                                    approvalRequest.ApprovedStatus3 = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Draft;
                                    db.SaveChanges();

                                    if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                                    {
                                        SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                                        {
                                            Message = CommonString.NotifyWhenApprovalTypeAddOrUpdateAndRuleApply.Replace("#ApprovalTypeName#", approvaltypename)
                                                                                                               .Replace("#UniqueNo#", approvalRequest.UniqueNo)
                                                                                                               .Replace("#RedirectUrl#", "/ApprovalRequest/Index"),
                                            Type = approvalRequest.ApprovalTypeId,
                                            TypeId = approvalRequest.UniqueId,
                                            WorkFlowRequestId = wfrequest.Id
                                        };
                                        if (wfrequest.IsSendAlertAlternateApprover)
                                        {
                                            _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver3.Value, wfrequest.AlternateApprover3.Value });
                                            _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver3.Value, wfrequest.AlternateApprover3.Value });
                                        }
                                        else
                                        {
                                            _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver3.Value });
                                            _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver3.Value });
                                        }
                                    }

                                    if (request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                                    {
                                        IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);
                                    }

                                    response.Message = $"Approver2 or AlternateApprover2 {approvedStatusText} successfully.";

                                }
                            }
                            else if (approvalRequest.Approver1 == userRequiredInfo.ID || approvalRequest.AlternateApprover1 == userRequiredInfo.ID)
                            {
                                approvalRequest.ApprovedStatus1 = request.ApprovedStatus;
                                approvalRequest.Approver1Date = DateTime.Now;
                                approvalRequest.Approver1Reason = request.RejectReason;
                                approvalRequest.ApprovedBy1 = userRequiredInfo.ID;
                                approvalRequest.ApprovedStatus2 = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? (int)ApprovedStatusEnum.Pending : (int)ApprovedStatusEnum.Draft;
                                db.SaveChanges();

                                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                                {
                                    SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                                    {
                                        Message = CommonString.NotifyWhenApprovalTypeAddOrUpdateAndRuleApply.Replace("#ApprovalTypeName#", approvaltypename)
                                                                                                           .Replace("#UniqueNo#", approvalRequest.UniqueNo)
                                                                                                           .Replace("#RedirectUrl#", "/ApprovalRequest/Index"),
                                        Type = approvalRequest.ApprovalTypeId,
                                        TypeId = approvalRequest.UniqueId,
                                        WorkFlowRequestId = wfrequest.Id
                                    };
                                    if (wfrequest.IsSendAlertAlternateApprover)
                                    {
                                        _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver2.Value, wfrequest.AlternateApprover2.Value });
                                        _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver2.Value, wfrequest.AlternateApprover2.Value });
                                    }
                                    else
                                    {
                                        _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { wfrequest.Approver2.Value });
                                        _commonRepo.SendApprovalEmail(approvaltypename, record, new List<Guid> { wfrequest.Approver2.Value });
                                    }
                                }

                                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                                {
                                    IsUpdateStatus = UpdateStatus(approvaltypename, record, request, userRequiredInfo, approvedStatusText);
                                }

                                response.Message = $"Approver1 or AlternateApprover1 {approvedStatusText} successfully.";

                            }
                        }
                    }
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                response.Message = ex.Message.ToString();
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        private bool UpdateStatus(string approvaltypename, object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsUpdateStatus = false;

            if (approvaltypename == CommonString.ItemCodeApproval)
            {
                IsUpdateStatus = ItemCodeStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.JobTicketApproval)
            {
                IsUpdateStatus = JobTicketStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.ExpenseApproval)
            {
                IsUpdateStatus = ExpenseStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.ProjectQuotesApproval)
            {
                IsUpdateStatus = ProjectQuotesStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.LeaseLocationApproval)
            {
                IsUpdateStatus = LeaseLocationStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.AFENumerApproval)
            {
                IsUpdateStatus = AFENumberStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.BidClassApproval)
            {
                IsUpdateStatus = BidClassStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.BidItemApproval)
            {
                IsUpdateStatus = BidItemStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.PurchaseOrderApproval)
            {
                IsUpdateStatus = PurchaseOrderStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.DepartmentApproval)
            {
                IsUpdateStatus = DepartmentStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.GLCodeApproval)
            {
                IsUpdateStatus = GLCodeStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.ItemCategoryApproval)
            {
                IsUpdateStatus = ItemCategoryStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.AddItemClassApproval)
            {
                IsUpdateStatus = ItemClassStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.JobCommissionerApproval)
            {
                IsUpdateStatus = JobCommissionerStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.TicketClassApproval)
            {
                IsUpdateStatus = TicketClassStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.EmployeeTitleApproval)
            {
                IsUpdateStatus = EmployeeTitleStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.UserRolePermissionApproval)
            {
                IsUpdateStatus = UserRoleStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.CustomerRateApproval)
            {
                IsUpdateStatus = CustomerRateStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.OnboardingProfileApproval)
            {
                IsUpdateStatus = OnboardingProfileStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.TimeOffRequestApproval)
            {
                IsUpdateStatus = TimeOffRequestStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.VendorPaymentMethodApproval)
            {
                IsUpdateStatus = PaymentMethodStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.VendorApproval)
            {
                IsUpdateStatus = VendorStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.ChangeOrdersApproval)
            {
                IsUpdateStatus = ChangeOrderStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.AssetApproval)
            {
                IsUpdateStatus = AssetStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.AssetLocationApproval)
            {
                IsUpdateStatus = AssetLocationStatus(record, request, userRequiredInfo, approvedStatusText);
                ////IsUpdateStatus = AssetCheckOutStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.AssetCategoryApproval)
            {
                IsUpdateStatus = AssetCategoryStatus(record, request, userRequiredInfo, approvedStatusText);
                ////IsUpdateStatus = AssetLeaseStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.UserApproval)
            {
                IsUpdateStatus = UserStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.EmployeeApproval)
            {
                IsUpdateStatus = EmployeeStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.BillsApproval)
            {
                IsUpdateStatus = VendorInvoicesStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.PayRaiseApproval)
            {
                IsUpdateStatus = PayRaiseStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.InvoiceApproval)
            {
                IsUpdateStatus = InvoiceStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.StandAloneInvoiceApproval)
            {
                IsUpdateStatus = StandAloneInvoiceStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.EmployeeTransferApproval)
            {
                IsUpdateStatus = EmployeeTransferStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            else if (approvaltypename == CommonString.BundleApproval)
            {
                IsUpdateStatus = BundleStatus(record, request, userRequiredInfo, approvedStatusText);
            }
            return IsUpdateStatus;
        }

        #endregion

        #region ITEM CODE

        private bool ItemCodeStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var itemCode = record as ItemCode;

                itemCode.ApprovedStatus = request.ApprovedStatus;
                itemCode.ApprovedBy = userRequiredInfo.FullName;
                itemCode.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                itemCode.UpdatedBy = userRequiredInfo.ID;
                itemCode.UpdatedDate = DateTime.UtcNow;
                db.Entry(itemCode).State = EntityState.Modified;

                #region Approved /Reject Inner Detail

                List<ItemPriceCostInfo> priceCostInfos = db.ItemPriceCostInfo.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                if (priceCostInfos != null && priceCostInfos.Count > 0)
                {
                    foreach (var priceCostInfo in priceCostInfos)
                    {
                        priceCostInfo.ApprovedStatus = request.ApprovedStatus;
                        priceCostInfo.ApprovedBy = userRequiredInfo.FullName;
                        priceCostInfo.RejectReason = request.RejectReason;
                        priceCostInfo.AddEditAction = 0;
                    }
                }

                List<ItemTaxRatesDetail> itemTaxRatesDetails = db.ItemTaxRatesDetail.Where(p => p.ItemCodeId == itemCode.ItemCodeId).ToList();
                if (itemTaxRatesDetails != null && itemTaxRatesDetails.Count > 0)
                {
                    foreach (var itemTaxRatesDetail in itemTaxRatesDetails)
                    {
                        itemTaxRatesDetail.ApprovedStatus = request.ApprovedStatus;
                        itemTaxRatesDetail.ApprovedBy = userRequiredInfo.FullName;
                        itemTaxRatesDetail.RejectReason = request.RejectReason;
                        itemTaxRatesDetail.AddEditAction = 0;
                    }
                }

                #endregion

                #region Manage History Table - Inserting Record

                ItemCodeHistory itemCodeHistory = new ItemCodeHistory()
                {
                    Id = Guid.NewGuid(),
                    ItemCodeId = itemCode.ItemCodeId,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.ItemCodeHistory.Add(itemCodeHistory);

                #endregion

                db.SaveChanges();

                #region SYNC QuickBook
                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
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
                }
                #endregion

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ItemCodes.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@ItemCodes_Review", approvedStatusText);

                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Item Code <b>" + itemCode.ItemCodeName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Item Code <b>" + itemCode.ItemCodeName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Item Code Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = itemCode.ItemCodeId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemCode.CreatedBy.Value }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemCode.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region JOB TICKET

        private bool JobTicketStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var jobTicket = record as JobTicket;

                List<Guid> purchaseOrderIds = null;

                jobTicket.ApprovedStatus = request.ApprovedStatus;
                jobTicket.ApprovedBy = userRequiredInfo.FullName;
                jobTicket.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(jobTicket).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
                    approvedStatusText = CommonString.Approved;
                }
                else if (request.ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                {
                    approvedStatusText = CommonString.UnApproved;
                }
                else
                {
                    approvedStatusText = CommonString.Rejected;
                }
                JobTicketHistory jobTicketHistory = new JobTicketHistory()
                {
                    JobTicketId = jobTicket.JobTicketId,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = request.RejectReason == null ? string.Empty : request.RejectReason
                };
                db.JobTicketHistory.Add(jobTicketHistory);

                #endregion

                db.SaveChanges();
                //response.Message = $"Job Ticket status changed to {approvedStatusText} successfully.";

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketReview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@JobTicket_Review", approvedStatusText);
                string customerName = db.Customer.Where(p => p.CustomerId == jobTicket.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == jobTicket.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is approved by <b>" + jobTicket.ApprovedBy + "</b> for the customer <b>" + customerName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                    purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();

                }
                else if ((int)ApprovedStatusEnum.Pending == request.ApprovedStatus)
                {
                    approverejectMessage = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is Unapprove by <b>" + jobTicket.ApprovedBy + "</b> for the customer <b>" + customerName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                    purchaseOrderIds = db.JobTicketsPOMapping.Where(p => p.JobTicketId == jobTicket.JobTicketId).Select(p => p.PurchaseOrderId).Distinct().ToList();

                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = "The Job Ticket No. <b>" + jobTicket.JobTicketNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + jobTicket.ApprovedBy + "</b> the customer <b>" + customerName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Job Ticket Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = jobTicket.JobTicketId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { jobTicket.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jobTicket.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                #region Check & Update PO Criteria Status
                if (purchaseOrderIds != null && purchaseOrderIds.Count > 0)
                {
                    BackgroundJob.Enqueue(() => CheckOpenPoCriteriaStatus(purchaseOrderIds));
                }
                #endregion

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        public void CheckOpenPoCriteriaStatus(List<Guid> purchaseOrderIds)
        {
            foreach (var item in purchaseOrderIds)
            {
                _commonRepo.CheckOpenPOCriteriaStatus(item);
            }
        }

        #endregion

        #region Expense

        private bool ExpenseStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var expense = record as Expense;

                expense.ApprovedStatus = request.ApprovedStatus;
                expense.ApprovedBy = userRequiredInfo.FullName;
                expense.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(expense).State = EntityState.Modified;

                db.SaveChanges();


                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncExpense = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbExpense")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncExpense) ?
                                            bool.Parse(SyncExpense) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncExpenseWithQuickBooks(expense.ExpenseId);
                    }
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ExpenseManagement.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@ExpenseManagement_Review", approvedStatusText);

                var expenseManagement = (from e in db.Expense
                                         join usr in db.Users on e.CreatedBy equals usr.ID
                                         select usr.FirstName + "" + usr.LastName).FirstOrDefault();
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Expense User <b>" + expenseManagement + "</b> with Amount <b>" + expense.Amount + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Expense User <b>" + expenseManagement + "</b> with Amount <b>" + expense.Amount + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Expense Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = expense.ExpenseId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { expense.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == expense.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Project Quote
        private bool ProjectQuotesStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var project = record as Project;
                var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == project.ProjectId).Count();
                if (projectQuoteBidItems <= 0)
                {
                    return IsStatusUpdate = false;
                }

                project.ApprovedStatus = request.ApprovedStatus;
                project.ApprovedBy = userRequiredInfo.FullName;
                project.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                project.ProjectInvoiceType = request.NewId == 0 ? (int)ProjectInvoiceTypeEnum.BasedonBidClass : request.NewId;  // Invoice Type
                db.Entry(project).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                ProjectHistory projectHistory = new ProjectHistory()
                {
                    ProjectHistoryId = Guid.NewGuid(),
                    ProjectId = project.ProjectId,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.ProjectHistory.Add(projectHistory);

                #endregion

                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ProjectsQuotes.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@ProjectsQuotes_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Projects Quote <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Projects Quote <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Projects Quote Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = project.ProjectId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { project.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == project.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Lease Location 

        private bool LeaseLocationStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var leaseLocation = record as LeaseLocation;

                leaseLocation.ApprovedStatus = request.ApprovedStatus;
                leaseLocation.ApprovedBy = userRequiredInfo.FullName;
                leaseLocation.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(leaseLocation).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                LeaseLocationHistory leaseLocationHistory = new LeaseLocationHistory()
                {
                    Id = Guid.NewGuid(),
                    LeaseLocationId = leaseLocation.LeaseLocationId,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.LeaseLocationHistory.Add(leaseLocationHistory);

                #endregion

                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\LeaseLocation.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@LeaseLocation_Review", approvedStatusText);

                string customerName = db.Customer.Where(p => p.CustomerId == leaseLocation.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Lease Location <b>" + leaseLocation.LeaseLocationName + "</b> for customer <b>" + customerName + " </b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Lease Location <b>" + leaseLocation.LeaseLocationName + "</b> for customer <b>" + customerName + " </b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Lease Location Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = leaseLocation.LeaseLocationId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseLocation.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseLocation.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region AFE Number
        private bool AFENumberStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var aFENumber = record as AFENumber;

                aFENumber.ApprovedStatus = request.ApprovedStatus;
                aFENumber.ApprovedBy = userRequiredInfo.FullName;
                aFENumber.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(aFENumber).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\AFEreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string customerName = db.Customer.Where(p => p.CustomerId == aFENumber.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == aFENumber.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "AFE Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = aFENumber.AFENumberId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { aFENumber.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == aFENumber.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Bid Class
        private bool BidClassStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var aFENumber = record as BidClassMaster;

                aFENumber.ApprovedStatus = request.ApprovedStatus;
                aFENumber.ApprovedBy = userRequiredInfo.FullName;
                aFENumber.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(aFENumber).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\BidClassreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Bid Class <b>" + aFENumber.BidClassName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Bid Class <b>" + aFENumber.BidClassName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Bid Class Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = aFENumber.BidClassId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { aFENumber.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == aFENumber.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Bid Item
        private bool BidItemStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var aFENumber = record as BidItemMaster;

                aFENumber.ApprovedStatus = request.ApprovedStatus;
                aFENumber.ApprovedBy = userRequiredInfo.FullName;
                aFENumber.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(aFENumber).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\BidItemreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string bclassName = db.BidClassMaster.Where(p => p.BidClassId == aFENumber.BidClassId).Select(p => p.BidClassName).FirstOrDefault();
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = "The Bid Item <b>" + aFENumber.BidItemName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the bid class <b>" + bclassName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Bid Item <b>" + aFENumber.BidItemName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the bid class <b>" + bclassName + "</b>."; // and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Bid Item Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = aFENumber.BidItemId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { aFENumber.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == aFENumber.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Purchase Order
        private bool PurchaseOrderStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var purchaseOrder = record as PurchaseOrder;

                purchaseOrder.ApprovedStatus = request.ApprovedStatus;
                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    purchaseOrder.POStatus = (int)POStatusEnum.Open;
                purchaseOrder.ApprovedBy = userRequiredInfo.FullName;
                purchaseOrder.ApprovedDate = DateTime.Now;
                purchaseOrder.UpdatedBy = userRequiredInfo.ID;
                purchaseOrder.UpdatedDate = DateTime.Now;
                purchaseOrder.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(purchaseOrder).State = EntityState.Modified;

                #region Manage History Table - Inserting Record
                PurchaseOrderEditHistory editHistory = new PurchaseOrderEditHistory()
                {
                    PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                    EditedDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.PurchaseOrderEditHistory.Add(editHistory);

                #endregion

                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POReview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@PO_Review", approvedStatusText);
                string customerName = db.Customer.Where(p => p.CustomerId == purchaseOrder.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == purchaseOrder.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();
                string approverejectMessage = "";

                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Purchase Order No. <b>" + purchaseOrder.PurchaseOrderNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "PO Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = purchaseOrder.PurchaseOrderId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { purchaseOrder.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == purchaseOrder.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Department
        private bool DepartmentStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var department = record as Department;

                department.ApprovedStatus = request.ApprovedStatus;
                department.ApprovedBy = userRequiredInfo.FullName;
                department.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(department).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Departmentreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Department Name is <b>" + department.DepartmentName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Department Name is <b>" + department.DepartmentName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Department Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = department.DepartmentId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { department.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == department.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region GLCode
        private bool GLCodeStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var equipmentGLCode = record as EquipmentGLCode;

                equipmentGLCode.ApprovedStatus = request.ApprovedStatus;
                equipmentGLCode.ApprovedBy = userRequiredInfo.FullName;
                equipmentGLCode.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(equipmentGLCode).State = EntityState.Modified;
                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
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
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\EquipmentGLCodereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Equipment GLCode is <b>" + equipmentGLCode.GLCode + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Equipment GLCode is <b>" + equipmentGLCode.GLCode + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Equipment GLCode Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = equipmentGLCode.EquipmentGLCodeId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { equipmentGLCode.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == equipmentGLCode.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Item Category
        private bool ItemCategoryStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var itemCategory = record as ItemCategory;

                itemCategory.ApprovedStatus = request.ApprovedStatus;
                itemCategory.ApprovedBy = userRequiredInfo.FullName;
                itemCategory.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(itemCategory).State = EntityState.Modified;
                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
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
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ItemCategoryreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Item Category is <b>" + itemCategory.ItemCategoryName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Item Category is <b>" + itemCategory.ItemCategoryName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Item Category Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = itemCategory.ItemCategoryId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemCategory.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemCategory.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Item Class
        private bool ItemClassStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var itemClass = record as ItemClass;

                itemClass.ApprovedStatus = request.ApprovedStatus;
                itemClass.ApprovedBy = userRequiredInfo.FullName;
                itemClass.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(itemClass).State = EntityState.Modified;
                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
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
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ItemClassreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Item Category is <b>" + itemClass.ItemClassName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Item Category is <b>" + itemClass.ItemClassName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Item Class Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { itemClass.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == itemClass.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region JobCommissioner
        private bool JobCommissionerStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var customerForeman = record as CustomerForeman;

                customerForeman.ApprovedStatus = request.ApprovedStatus;
                customerForeman.ApprovedBy = userRequiredInfo.FullName;
                customerForeman.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(customerForeman).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobCommissionerreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Job Commisioner is <b>" + customerForeman.FirstName + " " + customerForeman.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Job Commisioner is <b>" + customerForeman.FirstName + " " + customerForeman.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Job Commisioner Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = customerForeman.CustomerForemanId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { customerForeman.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == customerForeman.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Job Ticket Class Type
        private bool TicketClassStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            bool IsStatusUpdate = false;
            try
            {
                var jobClassType = record as JobClassType;

                jobClassType.ApprovedStatus = request.ApprovedStatus;
                jobClassType.ApprovedBy = userRequiredInfo.FullName;
                jobClassType.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(jobClassType).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\JobTicketClassTypereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Job Ticket Class Type is <b>" + jobClassType.JobClassTypeName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Job Ticket Class Type is <b>" + jobClassType.JobClassTypeName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Job Ticket Class Type Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = jobClassType.JobClassTypeId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { jobClassType.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jobClassType.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Employee Title
        private bool EmployeeTitleStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var employeeTitle = record as EmployeeTitle;

                employeeTitle.ApprovedStatus = request.ApprovedStatus;
                employeeTitle.ApprovedBy = userRequiredInfo.FullName;
                employeeTitle.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(employeeTitle).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\EmployeeTitlereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Employee Title is <b>" + employeeTitle.EmployeeTitleName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Employee Title is <b>" + employeeTitle.EmployeeTitleName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Employee Title Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = employeeTitle.EmployeeTitleId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { employeeTitle.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == employeeTitle.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region User Role
        private bool UserRoleStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var role = record as Role;

                role.ApprovedStatus = request.ApprovedStatus;
                role.ApprovedBy = userRequiredInfo.FullName;
                role.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(role).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\UserRolereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The User Role & Permission is <b>" + role.RoleName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The User Role & Permission is <b>" + role.RoleName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "User Role & Permission Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = role.RoleId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { role.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == role.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Customer Rate
        private bool CustomerRateStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var customerPriceSheetDetail = record as CustomerPriceSheetDetail;
                var historyLastRecord = db.CustomerPriceSheetDetailHistory.OrderByDescending(p => p.CreatedDate).FirstOrDefault(p => p.CustomerPriceSheetDetailId == customerPriceSheetDetail.Id);
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    customerPriceSheetDetail.Price = customerPriceSheetDetail.NewPrice == null ? customerPriceSheetDetail.Price : (decimal)customerPriceSheetDetail.NewPrice;
                    customerPriceSheetDetail.NewPrice = null;
                    customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    if (historyLastRecord != null)
                    {
                        historyLastRecord.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                        historyLastRecord.ApprovedBy = userRequiredInfo.FullName;
                    }
                }
                else if ((int)ApprovedStatusEnum.Rejected == request.ApprovedStatus)
                {
                    if (historyLastRecord != null)
                    {
                        historyLastRecord.ApprovedStatus = (int)ApprovedStatusEnum.Rejected;
                        historyLastRecord.ApprovedBy = userRequiredInfo.FullName;
                    }
                    if (customerPriceSheetDetail.NewPrice == null)
                    {
                        customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Rejected;
                    }
                    else
                    {
                        customerPriceSheetDetail.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                    }
                    customerPriceSheetDetail.NewPrice = null;
                }
                customerPriceSheetDetail.ApprovedBy = userRequiredInfo.FullName;
                customerPriceSheetDetail.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(customerPriceSheetDetail).State = EntityState.Modified;
                db.SaveChanges();

                var custprice = db.CustomerPriceSheet.FirstOrDefault(r => r.CustomerPriceSheetId == customerPriceSheetDetail.CustomerPriceSheetId);


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\CustomerRatereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Customer Rate is <b>" + customerPriceSheetDetail.Price + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Customer Rate is <b>" + customerPriceSheetDetail.Price + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Customer Rate Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = customerPriceSheetDetail.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { custprice.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == custprice.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Onboarding Profile Tempalate
        private bool OnboardingProfileStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var onboardingTemplate = record as OnboardingTemplate;

                onboardingTemplate.ApprovedStatus = request.ApprovedStatus;
                onboardingTemplate.ApprovedBy = userRequiredInfo.FullName;
                onboardingTemplate.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(onboardingTemplate).State = EntityState.Modified;
                db.SaveChanges();


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\OnboardingTemplatereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Onboarding Profile Template is <b>" + onboardingTemplate.TemplateName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Onboarding Profile Template is <b>" + onboardingTemplate.TemplateName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Onboarding Profile Template Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = onboardingTemplate.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { onboardingTemplate.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == onboardingTemplate.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Time Off Request
        private bool TimeOffRequestStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            //using IDbContextTransaction transaction = db.Database.BeginTransaction();

            try
            {
                string approverejectMessage = "";
                var timeOffRequest = record as TimeOffRequest;

                timeOffRequest.ApprovedStatus = request.ApprovedStatus;
                timeOffRequest.ApprovedBy = userRequiredInfo.FullName;
                timeOffRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(timeOffRequest).State = EntityState.Modified;

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)   // if Approved Then Payroll CurrentBalance of PTO,Vacation & Sick Leave - Total Hours
                {
                    List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == timeOffRequest.EmployeeId).ToList();
                    if (UserPTOVacation != null || UserPTOVacation.Count > 0)
                    {
                        switch (timeOffRequest.ReasonId)
                        {
                            case (int)TimeOffReason.PTO:
                                UserPTOVacation updatePTOCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.PTOPay && p.IsPTOPay == true);
                                if (updatePTOCurrentBalance != null)
                                {
                                    if (updatePTOCurrentBalance.CurrentBalance.HasValue)
                                    {
                                        updatePTOCurrentBalance.CurrentBalance = updatePTOCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                                        db.Entry(updatePTOCurrentBalance).State = EntityState.Modified;
                                    }
                                }
                                break;
                            case (int)TimeOffReason.Vacation:
                                UserPTOVacation updateVacationCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.VacationPay && p.IsVacationPay == true);
                                if (updateVacationCurrentBalance != null)
                                {
                                    if (updateVacationCurrentBalance.CurrentBalance.HasValue)
                                    {
                                        updateVacationCurrentBalance.CurrentBalance = updateVacationCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                                        db.Entry(updateVacationCurrentBalance).State = EntityState.Modified;
                                    }
                                }
                                break;
                            case (int)TimeOffReason.SickLeave:
                                UserPTOVacation updateSickCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.SickLeavePay && p.IsSickLeavePay == true);
                                if (updateSickCurrentBalance != null)
                                {
                                    if (updateSickCurrentBalance.CurrentBalance.HasValue)
                                    {
                                        updateSickCurrentBalance.CurrentBalance = updateSickCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                                        db.Entry(updateSickCurrentBalance).State = EntityState.Modified;
                                    }
                                }
                                break;
                        }
                    }
                }

                db.SaveChanges();

                var timeofreq = db.Employee.FirstOrDefault(r => r.ID == timeOffRequest.EmployeeId);

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\TimeOffRequestreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The TimeOff Request Employee is <b>" + timeofreq.FirstName + " " + timeofreq.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The TimeOff Request Employee is <b>" + timeofreq.FirstName + " " + timeofreq.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                //transaction.Commit();

                string subject = "TimeOff Request Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = timeOffRequest.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { timeOffRequest.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == timeOffRequest.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {
                //transaction.Rollback();
                _logger.LogError($"ApprovalsRequestsRepo TimeOffRequestStatus - {ex}");
                return IsStatusUpdate;
            }
            return IsStatusUpdate;
        }

        #endregion

        #region Payment Method
        private bool PaymentMethodStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var equipmentPaymentMethod = record as EquipmentPaymentMethod;

                equipmentPaymentMethod.ApprovedStatus = request.ApprovedStatus;
                equipmentPaymentMethod.ApprovedBy = userRequiredInfo.FullName;
                equipmentPaymentMethod.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(equipmentPaymentMethod).State = EntityState.Modified;
                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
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
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\PaymentMethodreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Payment Method <b>" + equipmentPaymentMethod.PaymentMethodName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Payment Method is <b>" + equipmentPaymentMethod.PaymentMethodName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Payment Method Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = equipmentPaymentMethod.EquipmentPaymentId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { equipmentPaymentMethod.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == equipmentPaymentMethod.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Add New Vendor
        private bool VendorStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var vendorMaster = record as VendorMaster;

                vendorMaster.ApprovedStatus = request.ApprovedStatus;
                vendorMaster.ApprovedBy = userRequiredInfo.FullName;
                vendorMaster.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(vendorMaster).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                VendorHistory vendorHistory = new VendorHistory()
                {
                    VendorId = vendorMaster.Id,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.VendorHistory.Add(vendorHistory);

                #endregion

                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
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
                }

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\VendorReview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@Vendor_Review", approvedStatusText);
                string approverejectMessage = "";

                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Vendor <b>" + vendorMaster.VendorName + "(" + vendorMaster.VendorID + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Vendor <b>" + vendorMaster.VendorName + "(" + vendorMaster.VendorID + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }


                #region Send Mail To Vendor

                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus && vendorMaster.IsAccessVendorPannel)
                {
                    if (vendorMaster.IsApproveMailSend == false)
                    {
                        var templatePath = _hostEnvironment.ContentRootPath + @"\EmailTemplates\VendorApproved.html";
                        string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");
                        var vendorLoginUrl = webBaseUrl + @"/Vendor/Login";
                        var vendorEmail = vendorMaster.Email;
                        var vendorPassword = CommonMethods.Decrypt(vendorMaster.Password);

                        string readTemplateData = File.ReadAllText(templatePath);
                        var vendorEmailbody = "";
                        string vendorEmailsubject = "Your vendor account is approved";
                        string afterUrlReplace = Regex.Replace(readTemplateData, "@Url", vendorLoginUrl);
                        vendorEmailbody = Regex.Replace(afterUrlReplace, "@Email", vendorEmail);
                        vendorEmailbody = Regex.Replace(vendorEmailbody, "@Password", vendorPassword);
                        //BackgroundJob.Enqueue(() => SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service"));
                        //SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service");
                        bool isMailSend = _emailHelper.SendEmail(vendorEmail, vendorEmailsubject, vendorEmailbody, "Rogue Energy Service");
                        if (isMailSend)
                        {
                            vendorMaster.IsApproveMailSend = true;
                            db.Entry(vendorMaster).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                    }
                }
                #endregion

                string subject = "Vendor Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = vendorMaster.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { vendorMaster.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == vendorMaster.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Change Orders
        private bool ChangeOrderStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var changeOrderRequest = record as ChangeOrderRequest;
                var changeOrderBidItems = db.ChangeOrderBidItemDetail.Where(p => p.ChangeOrderRequestId == changeOrderRequest.ChangeOrderId).Count();
                if (changeOrderBidItems <= 0)
                {
                    return IsStatusUpdate = false;
                }

                changeOrderRequest.ApprovedStatus = request.ApprovedStatus;
                changeOrderRequest.ApprovedBy = userRequiredInfo.FullName;
                changeOrderRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                changeOrderRequest.ChangeOrderInvoiceType = request.NewId == 0 ? (int)ProjectInvoiceTypeEnum.BasedonBidClass : request.NewId;  // Invoice Type Default Value Set
                db.Entry(changeOrderRequest).State = EntityState.Modified;
                db.SaveChanges();

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ChangeOrders.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@ChangeOrders_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Change Order Request <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Change Order Request <b>" + changeOrderRequest.ChangeOrderName + "(" + changeOrderRequest.ChangeOrderNumber + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Change Order Request Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = changeOrderRequest.ChangeOrderId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { changeOrderRequest.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == changeOrderRequest.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {
            }
            return IsStatusUpdate;
        }

        #endregion

        #region Asset
        private bool AssetStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var leaseStartAsset = record as AssignAsset;

                leaseStartAsset.ApprovedStatus = request.ApprovedStatus;
                leaseStartAsset.ApprovedBy = userRequiredInfo.FullName;
                leaseStartAsset.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == leaseStartAsset.Id).AssignAssetNo;

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Assetreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Asset Approval <b>" + AssetNO + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Asset Approval is <b>" + AssetNO + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Asset Approval Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = leaseStartAsset.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Asset Lease
        private bool AssetLeaseStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var leaseStartAsset = record as LeaseStartAsset;

                leaseStartAsset.ApprovedStatus = request.ApprovedStatus;
                leaseStartAsset.ApprovedBy = userRequiredInfo.FullName;
                leaseStartAsset.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == leaseStartAsset.AssignAssetId).AssignAssetNo;

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\LeaseAssetreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Asset Lease Approval <b>" + AssetNO + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Asset Lease Approval is <b>" + AssetNO + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Asset Lease Approval Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = leaseStartAsset.AssignAssetId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Asset CheckOut
        private bool AssetCheckOutStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var checkOutAsset = record as CheckOutAsset;

                checkOutAsset.ApprovedStatus = request.ApprovedStatus;
                checkOutAsset.ApprovedBy = userRequiredInfo.FullName;
                checkOutAsset.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(checkOutAsset).State = EntityState.Modified;
                db.SaveChanges();

                var AssetNO = db.AssignAsset.FirstOrDefault(r => r.Id == checkOutAsset.AssignAssetId).AssignAssetNo;

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\CheckOutAssetreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Asset Check out <b>" + AssetNO + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Asset Check out is <b>" + AssetNO + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Asset Check out Approval Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = checkOutAsset.AssignAssetId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { checkOutAsset.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == checkOutAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Asset Location
        private bool AssetLocationStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var leaseStartAsset = record as AssetLocation;

                leaseStartAsset.ApprovedStatus = request.ApprovedStatus;
                leaseStartAsset.ApprovedBy = userRequiredInfo.FullName;
                leaseStartAsset.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(leaseStartAsset).State = EntityState.Modified;
                db.SaveChanges();

                var AssetNO = db.AssetLocation.FirstOrDefault(r => r.AssetLocationId == leaseStartAsset.AssetLocationId).AssetLocationName;

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\AssetLocationreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Asset Location Approval <b>" + AssetNO + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Asset Location Approval is <b>" + AssetNO + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Asset Location Approval Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = leaseStartAsset.AssetLocationId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { leaseStartAsset.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == leaseStartAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Asset Category
        private bool AssetCategoryStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var checkOutAsset = record as AssetCategory;

                checkOutAsset.ApprovedStatus = request.ApprovedStatus;
                checkOutAsset.ApprovedBy = userRequiredInfo.FullName;
                checkOutAsset.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(checkOutAsset).State = EntityState.Modified;
                db.SaveChanges();

                var AssetNO = db.AssetCategory.FirstOrDefault(r => r.AssetCategoryId == checkOutAsset.AssetCategoryId).AssetCategoryName;

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\AssetCategoryreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Asset Category out <b>" + AssetNO + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Asset Category is <b>" + AssetNO + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Asset Category Approval Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = checkOutAsset.AssetCategoryId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { checkOutAsset.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == checkOutAsset.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Add User [Employee]
        private bool UserStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var user = record as User;

                user.ApprovedStatus = request.ApprovedStatus;
                user.ApprovedBy = userRequiredInfo.FullName;
                user.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(user).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                UserHistory userHistory = new UserHistory()
                {
                    UserHistoryId = Guid.NewGuid(),
                    UserId = user.ID,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.UserHistory.Add(userHistory);

                #endregion

                db.SaveChanges();


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Userreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The User is <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The User is <b>" + user.FirstName + " " + user.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "User Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = user.ID.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { user.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == user.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Add User [Employee]
        private bool EmployeeStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var employee = record as Employee;

                employee.ApprovedStatus = request.ApprovedStatus;
                employee.ApprovedBy = userRequiredInfo.FullName;
                employee.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(employee).State = EntityState.Modified;

                #region Manage History Table - Inserting Record

                EmployeeHistory userHistory = new EmployeeHistory()
                {
                    EmployeeHistoryId = Guid.NewGuid(),
                    EmployeeId = employee.ID,
                    EffectDate = DateTime.Now,
                    Action = approvedStatusText,
                    ChangesMadeBy = userRequiredInfo.FullName,
                    Notes = string.Empty,
                };
                db.EmployeeHistory.Add(userHistory);

                #endregion

                db.SaveChanges();


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Userreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Employee is <b>" + employee.FirstName + " " + employee.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Employee is <b>" + employee.FirstName + " " + employee.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Employee Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = employee.ID.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { employee.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == employee.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Pay Raise
        private bool PayRaiseStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var uprh = record as UserPayRaiseHistory;

                uprh.ApprovedStatus = request.ApprovedStatus;
                uprh.ApprovedBy = userRequiredInfo.FullName;
                uprh.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                db.Entry(uprh).State = EntityState.Modified;
                db.SaveChanges();

                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    var userpayroll = db.UserPayrollSetting.FirstOrDefault(r => r.UserId == uprh.UserId);
                    if (userpayroll != null)
                    {
                        userpayroll.RegularPayRate = uprh.RegularPayType;

                        #region PayType
                        if (uprh.RegularPayType == (int)PayrollEnums.RegularPayType.Salary)
                        {
                            userpayroll.SalaryPayRate = uprh.PayRate;
                        }
                        else if (uprh.RegularPayType == (int)PayrollEnums.RegularPayType.Hourly)
                        {
                            userpayroll.HourlyPayRate = uprh.PayRate;

                        }
                        else if (uprh.RegularPayType == (int)PayrollEnums.RegularPayType.DayRate)
                        {
                            userpayroll.DayRatePayRate = uprh.PayRate;
                        }
                        else if (uprh.RegularPayType == (int)PayrollEnums.RegularPayType.HourlyContract)
                        {
                            userpayroll.HourlyContractPayRate = uprh.PayRate;
                        }
                        #endregion
                        db.Entry(userpayroll).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                }

                string stringValue = Enum.GetName(typeof(PayrollEnums.RegularPayType), uprh.RegularPayType);

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\PayRaisereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Pay Raise is <b>" + stringValue + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b>."; // for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Pay Raise is <b>" + stringValue + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b>."; // the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Pay Raise Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = uprh.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { uprh.RequestedUserId }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == uprh.RequestedUserId && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Vendor Invoices
        private bool VendorInvoicesStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var purchaseOrderInvoice = record as PurchaseOrderInvoices;

                purchaseOrderInvoice.ApprovedStatus = request.ApprovedStatus;
                purchaseOrderInvoice.ApprovedBy = userRequiredInfo.FullName;
                purchaseOrderInvoice.RejectReason = request.RejectReason ?? string.Empty;
                db.Entry(purchaseOrderInvoice).State = EntityState.Modified;

                db.SaveChanges();

                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
                    #region Sync To Bill.Com

                    bool IsSyncWithBill = false;
                    string Syncbill = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCBill")?.Value;
                    IsSyncWithBill = !string.IsNullOrEmpty(Syncbill) ?
                                            bool.Parse(Syncbill) : false;
                    if (IsSyncWithBill)
                    {
                        _billDotComRepo.CreateOrUpdateBillSoloToBilCom(purchaseOrderInvoice, purchaseOrderInvoice.BillComId, purchaseOrderInvoice.InvoiceId).GetAwaiter().GetResult();
                    }
                    #endregion
                }

                #region Manage History Table - Inserting Record

                //PurchaseOrderInvoiceHistory editHistory = new PurchaseOrderInvoiceHistory()
                //{
                //    Id = Guid.NewGuid(),
                //    InvoiceId = purchaseOrderInvoice.InvoiceId,
                //    EffectDate = DateTime.Now,
                //    Action = approvedStatusText,
                //    ChangesMadeBy = userRequiredInfo.FullName,
                //    Notes = string.Empty,
                //};
                //db.PurchaseOrderInvoiceHistory.Add(editHistory);

                #endregion

                if (request.ApprovedStatus == 3) // Reject / On hold then remove in batch
                {
                    var batchId = db.BatchInvoiceMappping.FirstOrDefault(x => x.InvoiceId == request.Id)?.BatchId;

                    var batchinvlist = db.BatchInvoiceMappping.Where(x => x.BatchId == batchId).ToList();

                    if (batchinvlist != null)
                    {
                        if (batchinvlist.Count() == 1)
                        {
                            PurchaseOrderBatchInvoices purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.FirstOrDefault(p => p.BatchId == batchinvlist.FirstOrDefault().BatchId);

                            db.BatchInvoiceMappping.RemoveRange(batchinvlist);
                            db.PurchaseOrderBatchInvoices.Remove(purchaseOrderBatchInvoices);
                            db.SaveChanges();

                        }
                        else if (batchinvlist.Count() > 1)
                        {
                            var oldbatchrecordremove = db.BatchInvoiceMappping.FirstOrDefault(x => x.InvoiceId == request.Id);

                            if (oldbatchrecordremove != null)
                            {
                                db.BatchInvoiceMappping.Remove(oldbatchrecordremove);
                                db.SaveChanges();


                                decimal invoicetotal = db.PurchaseOrderInvoices.FirstOrDefault(p => p.InvoiceId == request.Id).GrandTotal;

                                PurchaseOrderBatchInvoices purchaseOrderBatchInvoices = db.PurchaseOrderBatchInvoices.FirstOrDefault(p => p.BatchId == batchinvlist.FirstOrDefault().BatchId);


                                if (purchaseOrderBatchInvoices != null)
                                {
                                    purchaseOrderBatchInvoices.BatchAmount = purchaseOrderBatchInvoices.BatchAmount - invoicetotal;
                                    purchaseOrderBatchInvoices.UpdatedBy = userRequiredInfo.ID;
                                    purchaseOrderBatchInvoices.UpdatedDate = DateTime.UtcNow;
                                    db.Entry(purchaseOrderBatchInvoices).State = EntityState.Modified;
                                }

                                db.SaveChanges();

                            }
                        }
                    }
                }


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\POBills.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@POBills_Review", approvedStatusText);
                string approverejectMessage = "";
                var pONumber = db.PurchaseOrder.FirstOrDefault(p => p.PurchaseOrderId == purchaseOrderInvoice.PurchaseOrderId).PurchaseOrderNo;
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Bill No. <b>" + purchaseOrderInvoice.InvoiceNo + "</b> of PO # <b>" + pONumber + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Bill No. <b>" + purchaseOrderInvoice.InvoiceNo + "</b> of PO # <b>" + pONumber + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Bills Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = purchaseOrderInvoice.InvoiceId.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { purchaseOrderInvoice.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == purchaseOrderInvoice.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Invoices
        private bool InvoiceStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var jti = record as JobTicketInvoice;

                jti.ApprovedStatus = request.ApprovedStatus;
                jti.ApprovedBy = userRequiredInfo.FullName;
                jti.RejectReason = request.RejectReason ?? string.Empty;
                db.Entry(jti).State = EntityState.Modified;
                db.SaveChanges();

                #region Sync To QuickBook
                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncInvoice(jti.Id);
                    }
                }
                #endregion

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Invoicesreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Invoice No. <b>" + jti.InvoiceNo + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Invoice No. <b>" + jti.InvoiceNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Invoice Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = jti.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { jti.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jti.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region StandAlone Invoice
        private bool StandAloneInvoiceStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var jti = record as JobTicketInvoice;

                jti.ApprovedStatus = request.ApprovedStatus;
                jti.ApprovedBy = userRequiredInfo.FullName;
                jti.RejectReason = request.RejectReason ?? string.Empty;
                db.Entry(jti).State = EntityState.Modified;
                db.SaveChanges();

                #region Sync To QuickBook
                if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncInvoice = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbInvoice")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncInvoice) ?
                                            bool.Parse(SyncInvoice) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncInvoice(jti.Id);
                    }
                }
                #endregion

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Invoicesreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Invoice No. <b>" + jti.InvoiceNo + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Invoice No. <b>" + jti.InvoiceNo + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Standalone Invoice Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = jti.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { jti.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == jti.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Employee Transfer
        private bool EmployeeTransferStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var eth = record as EmployeeTransferHistory;

                eth.ApprovedStatus = request.ApprovedStatus;
                eth.ApprovedBy = userRequiredInfo.FullName;
                eth.RejectReason = request.RejectReason ?? string.Empty;
                db.Entry(eth).State = EntityState.Modified;
                db.SaveChanges();


                var user = db.Users.FirstOrDefault(r => r.ID == eth.UserId);

                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Invoicesreview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    if (user != null)
                    {
                        user.AssignedToId = eth.AssignToId;
                        db.Entry(user).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    approverejectMessage = " The Employee Transfer - <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Employee Transfer - <b>" + user.FirstName + " " + user.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Employee Transfer Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = eth.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { (Guid)eth.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == eth.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        #region Bundle
        private bool BundleStatus(object record, ApproveRejectViewModel request, UserModel userRequiredInfo, string approvedStatusText)
        {
            using var db = _tenantDbContextFactory.Create();
            bool IsStatusUpdate = false;
            try
            {
                var eth = record as Bundle;

                eth.ApprovedStatus = request.ApprovedStatus;
                eth.ApprovedBy = userRequiredInfo.FullName;
                eth.RejectReason = request.RejectReason ?? string.Empty;
                db.Entry(eth).State = EntityState.Modified;
                db.SaveChanges();


                var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\Bundlereview.html";
                string readdata = File.ReadAllText(path);
                var body = "";
                string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                string approverejectMessage = "";
                if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                {
                    approverejectMessage = " The Bundle - <b>" + eth.BundleName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }
                else
                {
                    string rejectReason = request.RejectReason;
                    approverejectMessage = " The Bundle - <b>" + eth.BundleName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                    body = Regex.Replace(replaceReason, "@STATUS", approverejectMessage);
                }

                string subject = "Bundle Review";

                SendNotificationViewModel sendNotification = new SendNotificationViewModel()
                {
                    Message = approverejectMessage,
                    TypeId = eth.Id.ToString(),
                };
                _commonRepo.SendInAppNotificationsForUser(sendNotification, new List<Guid> { (Guid)eth.CreatedBy }); //For creator Send Notification

                var recordCreatorEmail = db.Users.FirstOrDefault(p => p.ID == eth.CreatedBy && p.Status != (int)StatusEnum.Deleted)?.EmailId;

                BackgroundJob.Enqueue(() => SendEmail(recordCreatorEmail, subject, body, "Rogue Energy Service"));

                IsStatusUpdate = true;
            }
            catch (Exception ex)
            {

            }
            return IsStatusUpdate;
        }

        #endregion

        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }

        public void RecordCreatorNotifyWithEmailNotification()
        {


        }
    }
}
