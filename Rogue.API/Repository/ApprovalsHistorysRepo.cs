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


namespace Rogue.API.Repository
{
    public interface IApprovalsHistorysRepo
    {
        /// <summary>
        /// Get Work Flow Approval list from database
        /// </summary>
        /// <param name="searchHistory"><see cref="SearchHistoryModel"/>Search History model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApprovalsHistorysRepoList(SearchRequestModel searchHistory, Guid currentUserId);

        /// <summary>
        /// This is use for Work Flow Approval grid column Approval Type dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ApprovalTypeFilter(Guid currentUserId);

    }

    public class ApprovalsHistorysRepo : IApprovalsHistorysRepo
    {
        private readonly ILogger<ApprovalsHistorysRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly IPurchaseOrderInvoiceRepo _purchaseOrderInvoiceRepo;
        private readonly ICommonRepo _commonRepo;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ApprovalsHistorysRepo(ILogger<ApprovalsHistorysRepo> logger, IConfiguration configuration, IWebHostEnvironment environment, IEmailHelper emailHelper, IPurchaseOrderInvoiceRepo purchaseOrderInvoiceRepo, ICommonRepo commonRepo, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _purchaseOrderInvoiceRepo = purchaseOrderInvoiceRepo;
            _commonRepo = commonRepo;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetApprovalsHistorysRepoList(SearchRequestModel searchHistory, Guid currentUserId)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                ApprovalsHistoryListViewModelData workFlowApprovalListViewModelData = new ApprovalsHistoryListViewModelData();
                List<ApprovalsHistoryListViewModel> model = new List<ApprovalsHistoryListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_WFApprovalsHistoryList")
                    .WithSqlParam("@Status", (int)StatusEnum.Active)
                    .WithSqlParam("@UserId", currentUserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ApprovalsHistoryListViewModel>().ToList();
                   });
                IQueryable<ApprovalsHistoryListViewModel> workFlowApprovalListViewModel = model.AsQueryable();
                if (!string.IsNullOrEmpty(searchHistory.searchText))
                {
                    workFlowApprovalListViewModel = workFlowApprovalListViewModel.ToList().AsQueryable().Where(e =>
                                                (e.ApprovalType != null && e.ApprovalType.ToLower().Contains(searchHistory.searchText.ToLower())) ||
                                                (e.ApproverName != null && e.ApproverName.ToLower().Contains(searchHistory.searchText.ToLower()))
                                                //|| (e.CreateDate != null && e.CreateDate.Contains(searchHistory.searchText.ToLower()))
                                                );
                }
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyFiltering(searchHistory.request.Filters);
                workFlowApprovalListViewModelData.Total = workFlowApprovalListViewModel.Count();
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplySorting(searchHistory.request.Sorts);
                workFlowApprovalListViewModel = workFlowApprovalListViewModel.ApplyPaging(searchHistory.request.Page, searchHistory.request.PageSize);
                workFlowApprovalListViewModelData.Data = workFlowApprovalListViewModel.ToList();
                response.Data = workFlowApprovalListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApprovalsHistorysRepo GetApprovalsHistorysRepoList - {ex}");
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
                _logger.LogError($"ApprovalsHistorysRepo ApprovalTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApprovalTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
