using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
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
using SendGrid;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using static Rogue.Common.Enums.PayrollEnums;

namespace Rogue.API.Repository
{
    public interface IUserRepo
    {
        /// <summary>
        /// Get all users from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllUsers(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        UserModel Add(Guid currentUserId, long branchId);

        UserViewModel AddUser();

        /// <summary>
        /// Get user by perticular user id from database.
        /// </summary>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUser(Guid Id);

        ApiResponseModel GetUserById(Guid Id);
        UserModel FillBranchMappingData(Guid currentUserId, long branchLocationId);

        /// <summary>
        /// Get available all assign asset list.
        /// </summary>
        /// <returns></returns>
        public ApiResponseModel GetAvailableAssetList(Guid userId, List<Guid> assignAssetIds);

        /// <summary>
        /// Insert or update user in database.
        /// </summary>
        /// <param name="request"> <see cref="UserModel"/>The UserModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveUser(UserModel request, string changesMadeBy);

        public ApiResponseModel CreateOrUpdate(UserViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete user by perticular user id from database.
        /// </summary>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteUser(string Id);

        /// <summary>
        /// Authenticates a user by validating the provided credentials against the database.
        /// </summary>
        /// <param name="request"> <see cref="SignInViewModel"/>The SignIn model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Login(SignInViewModel model);

        /// <summary>
        /// Authenticates a user asynchronously by validating the provided credentials against the database.
        /// </summary>
        /// <param name="model"> <see cref="SignInViewModel"/>The SignIn model.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> LoginAsync(SignInViewModel model, CancellationToken ct = default);

        /// <summary>
        /// Check user emailId or username duplicate exist or not in database
        /// </summary>
        /// <param name="emailId">The emailId identifier.</param>
        /// <param name="UserName">The user name identifier.</param>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateRecord(string emailId, string UserName, Guid Id);

        /// <summary>
        /// Get role names  dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="SelectListItem"/> object.
        /// </returns>
        List<SelectListItem> FillRolesForListing();

        /// <summary>
        /// Change user password in database.
        /// </summary>
        /// <param name="request"> <see cref="ChangePasswordViewModel"/>The ChangePassword model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangePassword(ChangePasswordViewModel request, Guid currentUserId);

        /// <summary>
        /// Get employee Certificate list from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeCertificateList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get user authencation log list from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAuthLog(SearchRequestModel searchRequest);

        /// <summary>
        /// Change user with driver role status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reason and Users identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        ApiResponseModel ChangeApprovedStatusPR(ApproveRejectViewModel request, Guid adminUserId);

        ApiResponseModel ChangeApprovedStatusET(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Get certificate by perticular user id and certificates mapping id from database.
        /// </summary>
        /// <param name="userId">The Users identifier.</param>
        /// <param name="certificatesMappingId">The UserCertificatesMapping identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        UserCertificateMappingViewModel GetCertificate(Guid userId, Guid certificatesMappingId);

        /// <summary>
        /// Check user email exist or not in database
        /// </summary>
        /// <param name="email">The email identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsUserEmailValid(string email);

        /// <summary>
        /// Reset user password in database.
        /// </summary>
        /// <param name="email">The user email identifier.</param>
        /// <param name="password">The user password identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ResetPassword(string email, string password);

        /// <summary>
        /// Set user Password in database.
        /// </summary>
        /// <param name="email">The user email identifier.</param>
        /// <param name="password">The user password identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SetPassword(string email, string password);

        /// <summary>
        /// Get users by perticular employee title ids from database.
        /// </summary>
        /// <param name="employeeTitleId">The EmployeeTitle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUsersByEmployeeTitleId(List<Guid> employeeTitleId);

        /// <summary>
        /// Get add or edit basic document data by periticular user id and certificates mapping id database.
        /// </summary>
        /// <param name="userId">The Users identifier.</param>
        /// <param name="detailTableId">The UserCertificatesMapping identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddEditDocument(Guid userId, Guid detailTableId);

        /// <summary>
        /// Insert or update performance review detail in database.
        /// </summary>
        /// <param name="request"> <see cref="UserPerformanceReviewViewModel"/>The UserPerformanceReview model.</param>
        /// <param name="IsReviewed">The IsReviewed Idenitifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveUserPerformanceReview(UserPerformanceReviewViewModel request, bool IsReviewed);

        /// <summary>
        /// Get dropdown list data by perticular user id in database.
        /// </summary>
        /// <param name="userId">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddUserPerformanceReview(Guid userId);

        /// <summary>
        /// Get dropdown list data by perticular user id in database.
        /// </summary>
        /// <param name="id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUserPerformanceReview(Guid id);

        /// <summary>
        /// Get user third party credential list by perticular user id in database.
        /// </summary>
        /// <param name="id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUserSystemExportData(Guid id);

        /// <summary>
        /// Get employee users from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeUserList(SearchRequestModel searchRequest);


        /// <summary>
        /// Get Driver users from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetDriverUserList(SearchRequestModel searchRequest);


        /// <summary>
        /// Enable or disable user in database.
        /// </summary>
        /// <param name="request">The <see cref="EmployeeUserStatusChangeViewModel"/></param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeUserStatusChange(EmployeeUserStatusChangeViewModel model);

        #region DropDown Filter

        /// <summary>
        /// This is use for employee certificate grid column employee name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeCertificateEmployeeNameFilter();

        /// <summary>
        /// This is use for employee certificate grid column uploaded document name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeCertificateFilter();

        /// <summary>
        /// This is use for employee certificate grid column branch dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeCertificateBranchFilter();

        /// <summary>
        /// This is use for employee certificate grid column department dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeCertificateDepartmentFilter();

        /// <summary>
        /// This is use for employee grid column employee name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeListEmployeeNameFilter();

        /// <summary>
        /// This is use for employee grid column supervisor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeListSupervisorFilter();

        /// <summary>
        /// This is use for employee grid column assigned user dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeListAssignedUserFilter();

        /// <summary>
        /// This is use for employee grid column employee title dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EmployeeListEmployeeTitleFilter();


        /// <summary>
        /// This is use for driver grid column driver name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DriverListDriverNameFilter();

        /// <summary>
        /// This is use for driver grid column supervisor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DriverListSupervisorFilter();

        /// <summary>
        /// This is use for driver grid column assigned user dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DriverListAssignedUserFilter();

        /// <summary>
        /// This is use for employee grid column employee title dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DriverListEmployeeTitleFilter();


        /// <summary>
        /// This is use for authentication log grid column email dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAuthLogListEmailFilter();

        /// <summary>
        /// This is use for authentication log grid column IP dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAuthLogListIPFilter();

        #endregion

        #region User List DropDown Filter
        ApiResponseModel GetUserListUserNameFilter();
        ApiResponseModel GetUserListFullNameFilter();
        ApiResponseModel GetUserListEmailFilter();
        ApiResponseModel GetUserListPhoneNoFilter();
        #endregion

        /// <summary>
        /// Reset user password for SuperAdmin User  use in database.
        /// </summary>
        /// <param name="request"> <see cref="ResetUserPasswordViewModel"/>The ResetUserPassword model.</param>
        /// <param name="currentUserId">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ResetUserPassword(ResetUserPasswordViewModel request, Guid currentUserId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <param name="currentUserId">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="UserProfileViewModel"/> object.
        /// </returns>
        UserProfileViewModel AddProfile(Guid currentUserId);

        /// <summary>
        /// Update user profile in database.
        /// </summary>
        /// <param name="request"> <see cref="UserProfileViewModel"/>The UserProfile model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveMyProfile(UserProfileViewModel request);


        /// <summary>
        /// Sent Email for account activate
        /// </summary>
        /// <param name="ids">User Identifier</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ActivateUsers(List<Guid> ids);

    }

    public class UserRepo : IUserRepo
    {
        private readonly ILogger<UserRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public readonly IHostEnvironment _hostingEnvironment;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;

        public UserRepo(ILogger<UserRepo> logger, IConfiguration configuration, IHostEnvironment hostingEnvironment, RogueDbContext _db, IEmailHelper emailHelper, IWebHostEnvironment environment, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository)
        {
            _logger = logger;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _emailHelper = emailHelper;
            db = _db;
            _hostEnvironment = environment;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
        }

        public ApiResponseModel GetEmployeeCertificateList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeeCertificateListViewModelData employeeCertificateListViewModelData = new EmployeeCertificateListViewModelData();
                List<EmployeeCertificateListViewModel> model = new List<EmployeeCertificateListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_EmployeeCertificateList")
                   .WithSqlParam("ExpiredInDays", searchRequest.ExpiredInDays)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<EmployeeCertificateListViewModel>().ToList();
                   });
                IQueryable<EmployeeCertificateListViewModel> employeeCertificateListViewModel = model.AsQueryable<EmployeeCertificateListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    employeeCertificateListViewModel = employeeCertificateListViewModel.Where(e => e.EmployeeName.ToLower().Contains(searchTextLower) ||
                                        (e.EmployeeTitleName != null && e.EmployeeTitleName.ToLower().Contains(searchTextLower)) ||
                                          (e.BranchLocationName != null && e.BranchLocationName.ToLower().Contains(searchTextLower)) ||
                                          (e.DepartmentName != null && e.DepartmentName.ToLower().Contains(searchTextLower)) ||
                                          (e.DisplayName != null && e.DisplayName.ToLower().Contains(searchTextLower))
                                        );
                }
                employeeCertificateListViewModel = employeeCertificateListViewModel.ApplyFiltering(searchRequest.request.Filters);
                employeeCertificateListViewModelData.Total = employeeCertificateListViewModel.Count();
                employeeCertificateListViewModel = employeeCertificateListViewModel.ApplySorting(searchRequest.request.Sorts);
                employeeCertificateListViewModel = employeeCertificateListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                employeeCertificateListViewModelData.Data = employeeCertificateListViewModel.ToList();
                response.Data = employeeCertificateListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetEmployeeCertificateList - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllUsers(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UserModelData userModelData = new UserModelData();
                UserListModel userListModel = new UserListModel
                {
                    listOfRole = (from r in db.Role
                                  where r.Status != (int)StatusEnum.Deleted
                                  select new SelectListItem()
                                  {
                                      Text = r.RoleName,
                                      Value = r.RoleId.ToString(),
                                  }).ToList()
                };
                IQueryable<UserModel> userModels = (from u in db.Users
                                                        //join r in db.UserRoleMapping on u.ID equals r.UserId into cc
                                                        //from rolemap in cc.DefaultIfEmpty()
                                                    where u.Status != (int)StatusEnum.Deleted
                                                    orderby u.FirstName + ' ' + u.LastName
                                                    select new UserModel()
                                                    {
                                                        ID = u.ID,
                                                        FirstName = u.FirstName,
                                                        LastName = u.LastName,
                                                        UserName = u.UserName,
                                                        FullName = u.FirstName + " " + u.LastName,
                                                        EmailId = u.EmailId,
                                                        PhoneNumber = u.PhoneNumber,
                                                        // SupervisorId = u.SupervisorId,
                                                        Status = u.Status,
                                                        IsContractor = u.IsContractor,
                                                        // EmployeeTitleId = u.EmployeeTitleId,
                                                        // FieldClerkId = u.FieldClerkId,
                                                        BillingRate = u.BillingRate,
                                                        BillingRateOvertime = u.BillingRateOvertime,
                                                        YardRate = u.YardRate,
                                                        PayrollRate = u.PayrollRate,
                                                        HireDate = u.HireDate,
                                                        TerminationDate = u.TerminationDate,
                                                        IsRehireable = u.IsRehireable,
                                                        Note = u.Note,
                                                        TruckAssociated = u.TruckAssociated,
                                                        Address = u.Address,
                                                        StateId = u.StateId,
                                                        CountyId = u.CountyId,
                                                        CityId = u.CityId,
                                                        ZipCode = u.ZipCode,
                                                        LastLoginTime = u.LastLoginTime,
                                                        Location = u.Location,
                                                        CreatedBy = u.CreatedBy,
                                                        CreatedDate = u.CreatedDate,
                                                        UpdatedBy = u.UpdatedBy,
                                                        UpdatedDate = u.UpdatedDate,
                                                        IsDriver = u.IsDriver,
                                                        ApprovedStatus = u.ApprovedStatus,
                                                        ApprovedBy = u.ApprovedBy,
                                                        RejectReason = u.RejectReason,
                                                        userRoles = (from ua in db.UserRoleMapping
                                                                     join r in db.Role on ua.RoleId equals r.RoleId
                                                                     where ua.UserId == u.ID
                                                                     select r.RoleName
                                                                                 ).ToList(),
                                                        RoleMappingIds = (from ua in db.UserRoleMapping
                                                                          join r in db.Role on ua.RoleId equals r.RoleId
                                                                          where ua.UserId == u.ID
                                                                          select r.RoleId
                                                                                 ).ToList(),
                                                        IsEmailVerified = u.IsEmailVerified
                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText) || searchRequest.roleId != 0)
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    if (searchRequest.roleId != 0)
                    {
                        List<UserModel> usermodellist = userModels.ToList();
                        usermodellist = usermodellist.Where(p => p.RoleMappingIds.Any(u => u == searchRequest.roleId)).ToList();
                        userModels = usermodellist.AsQueryable<UserModel>().Where(p => (p.UserName != null && p.UserName.ToLower().Contains(searchTextLower)) || (p.FullName != null && p.FullName.ToLower().Contains(searchTextLower)) ||
                                        (p.PhoneNumber != null && p.PhoneNumber.ToLower().Contains(searchTextLower)) || (p.EmailId != null && p.EmailId.ToLower().Contains(searchTextLower))
                                        || (p.ApprovedStatusText != null && p.ApprovedStatusText.ToLower().Contains(searchTextLower)));
                    }
                    else
                    {
                        List<UserModel> usermodellist = userModels.ToList();
                        userModels = usermodellist.AsQueryable<UserModel>().Where(p => (p.UserName != null && p.UserName.ToLower().Contains(searchTextLower))
                                        || (p.RoleIds != null && p.RoleIds.ToLower().Contains(searchTextLower)) ||
                                        (p.FullName != null && p.FullName.ToLower().Contains(searchTextLower)) ||
                                        (p.PhoneNumber != null && p.PhoneNumber.Contains(searchTextLower)) || (p.EmailId != null && p.EmailId.ToLower().Contains(searchTextLower))
                                        || (p.ApprovedStatusText != null && p.ApprovedStatusText.ToLower().Contains(searchTextLower)));

                    }
                }
                userModels = userModels.ApplyFiltering(searchRequest.request.Filters);
                userModelData.Total = userModels.Count();
                userModels = userModels.ApplySorting(searchRequest.request.Sorts);
                userModels = userModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                userModelData.Data = userModels.ToList();
                userListModel.UserModels = userModelData.Data;
                response.Data = userModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetAllUser - {ex}");
                return null;
            }
        }

        //public ApiResponseModel GetAllEmployees(SearchRequestModel searchRequest)
        //{
        //    try
        //    {
        //        ApiResponseModel response = new ApiResponseModel();
        //        UserModelData userModelData = new UserModelData();

        //        IQueryable<EmployeeModel> userModels = (from u in db.Users
        //                                            join ua in db.UserRoleMapping on u.ID equals ua.UserId
        //                                            join r in db.Role on ua.RoleId equals r.RoleId
        //                                            where ua.UserId == u.ID
        //                                            where u.Status != (int)StatusEnum.Deleted
        //                                                 && r.RoleName.ToLower() == "employee"
        //                                            orderby u.FirstName + ' ' + u.LastName
        //                                            select new EmployeeModel()
        //                                            {
        //                                                ID = u.ID,
        //                                                FirstName = u.FirstName,
        //                                                LastName = u.LastName,
        //                                                FullName = u.FirstName + " " + u.LastName,
        //                                                SupervisorName= db.Users.Where(x=>x.SupervisorId==u.SupervisorId).Select(r=>r.FirstName + ''+ r.LastName).FirstOrDefault(),
        //                                                Status = u.Status,

        //                                            });
        //        if (!string.IsNullOrEmpty(searchRequest.searchText) || searchRequest.roleId != 0)
        //        {
        //            string searchTextLower = searchRequest.searchText.ToLower();

        //                List<EmployeeModel> usermodellist = userModels.ToList();
        //                userModels = usermodellist.AsQueryable<EmployeeModel>().Where(p => (p.FullName != null && p.FullName.ToLower().Contains(searchTextLower)));


        //        }
        //        userModelData.Total = userModels.Count();
        //        userModels = userModels.ApplyFiltering(searchRequest.request.Filters);
        //        userModels = userModels.ApplySorting(searchRequest.request.Sorts);
        //        userModels = userModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
        //        userModelData.Data = userModels.ToList();
        //        userListModel.UserModels = userModelData.Data;
        //        response.Data = userModelData;
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"UserRepo GetAllUser - {ex }");
        //        return null;
        //    }
        //}

        public ApiResponseModel GetUser(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                List<SelectListItem> employeeTypeList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Contracted", Value = "Yes" },
                    new SelectListItem{ Text="Non-Contracted", Value = "No" },
                };
                SaveDoc doc = new SaveDoc();
                UserModel userModel = (from u in db.Users
                                       join a in db.UserPayrollSetting on u.ID equals a.UserId into aa
                                       from ps in aa.DefaultIfEmpty()
                                       where u.ID == Id
                                       select new UserModel()
                                       {
                                           ID = u.ID,
                                           FirstName = u.FirstName,
                                           LastName = u.LastName,
                                           UserName = u.UserName,
                                           EmailId = u.EmailId.ToLower(),
                                           PhoneNumber = u.PhoneNumber,
                                           SupervisorId = u.SupervisorId,
                                           Status = u.Status,
                                           IsContractor = u.IsContractor,
                                           EmployeeTitleId = u.EmployeeTitleId,
                                           BillingRate = u.BillingRate,
                                           BillingRateOvertime = u.BillingRateOvertime,
                                           AssignedToId = u.AssignedToId,
                                           YardRate = u.YardRate,
                                           PayrollRate = u.PayrollRate,
                                           HireDate = u.HireDate,
                                           TerminationDate = u.TerminationDate,
                                           IsRehireable = u.IsRehireable,
                                           Note = u.Note,
                                           TruckAssociated = u.TruckAssociated,
                                           BranchLocationId = u.BranchLocationId,
                                           Address = u.Address,
                                           StateId = u.StateId,
                                           CountyId = u.CountyId,
                                           CityId = u.CityId,
                                           ZipCode = u.ZipCode,
                                           LastLoginTime = u.LastLoginTime,
                                           Location = u.Location,
                                           DepartmentId = u.DepartmentId,
                                           CreatedBy = u.CreatedBy,
                                           CreatedDate = u.CreatedDate,
                                           UpdatedBy = u.UpdatedBy,
                                           UpdatedDate = u.UpdatedDate,
                                           IsDriver = u.IsDriver,
                                           ApprovedStatus = u.ApprovedStatus,
                                           ApprovedBy = u.ApprovedBy,
                                           RejectReason = u.RejectReason,
                                           DateOfBirth = u.DateOfBirth,
                                           SocialSecurityNo = u.SocialSecurityNo,
                                           EmployeeID = u.EmployeeID,
                                           TicketBillingAccess = u.TicketBillingAccess,
                                           IsEmailVerified = u.IsEmailVerified,
                                           IsEnable = u.IsEnable,
                                           PayScheduleId = ps.PayScheduleId,
                                           ////EffectiveDate = ps.EffectiveDate,
                                           ////StartWeekDay = ps.StartWeekDay,
                                           RegularPayType = ps.RegularPayType,
                                           // OLD //RegularPayRate = ps.RegularPayRate,
                                           // New //
                                           SalaryPayRate = ps.SalaryPayRate,
                                           SalaryPayRateHiden = ps.SalaryPayRate,
                                           HourlyPayRateHiden = ps.HourlyPayRate,
                                           DayRatePayRateHiden = ps.DayRatePayRate,
                                           HourlyPayRate = ps.HourlyPayRate,
                                           DayRatePayRate = ps.DayRatePayRate,
                                           HourlyContractPayRate = ps.HourlyContractPayRate,
                                           HourlyContractPayRateHiden = ps.HourlyContractPayRate,
                                           NoOfHoursDay = ps.NoOfHoursDay,
                                           NoOfHoursWeek = ps.NoOfHoursWeek,
                                           SupplementalWagesPayRate = ps.SupplementalWagesPayRate.HasValue ? ps.SupplementalWagesPayRate.Value : 0,
                                           OTRate = ps.OTRate
                                       }).FirstOrDefault();
                if (userModel != null)
                {
                    userModel.UserCertificatesMappings = (from usm in db.UserCertificatesMapping
                                                          join a in db.DocumentTypeMaster on usm.DocumentTypeId equals a.Id into aa
                                                          from dtm in aa.DefaultIfEmpty()
                                                          where usm.UserId == userModel.ID
                                                          let expirationDays = (usm.ExpirationDate ?? usm.IssueDate) - DateTime.UtcNow //first check Expiration date Has value if not then Take Issue Date
                                                          select new UserCertificateMappingViewModel()
                                                          {
                                                              CertificateMappingId = usm.CertificateMappingId,
                                                              UserId = usm.UserId,
                                                              FileName = usm.FileName,
                                                              DisplayName = usm.DisplayName,
                                                              IssueDate = usm.IssueDate,
                                                              ExpirationDate = usm.ExpirationDate,
                                                              SubmittedDate = usm.SubmittedDate,
                                                              DocumentTypeId = usm.DocumentTypeId,
                                                              DocumentTypeName = dtm.DocumentTypeName,
                                                              ExpiringInDays = expirationDays.HasValue ? expirationDays.Value.Days : 0,
                                                              ImageFullPath = doc.GetImageURL(usm.FileName, ImageTypeEnum.CertificateImage),
                                                              Comments = usm.Comments
                                                              //,
                                                              //ListOfDocumentType = (from dtm in db.DocumentTypeMaster
                                                              //                      where dtm.Status == (int)StatusEnum.Active
                                                              //                      orderby dtm.DocumentTypeName
                                                              //                      select new SelectListItem()
                                                              //                      {
                                                              //                          Text = dtm.DocumentTypeName,
                                                              //                          Value = dtm.Id.ToString(),
                                                              //                      }).ToList()
                                                          }
                                            ).ToList();
                    if (userModel.UserCertificatesMappings != null && userModel.UserCertificatesMappings.Count > 0)
                    {
                        userModel.UserCertificatesMappings.ForEach(p => p.ListOfDocumentType = (from dtm in db.DocumentTypeMaster
                                                                                                where dtm.Status == (int)StatusEnum.Active
                                                                                                orderby dtm.DocumentTypeName
                                                                                                select new SelectListItem()
                                                                                                {
                                                                                                    Text = dtm.DocumentTypeName,
                                                                                                    Value = dtm.Id.ToString(),
                                                                                                }).ToList());
                    }
                    userModel.UserThirdPartyCredentials = (from utpc in db.UserThirdPartyCredential
                                                           where utpc.UserId == userModel.ID
                                                           select new UserThirdPartyCredentialViewModel()
                                                           {
                                                               Id = utpc.Id,
                                                               UserId = utpc.UserId,
                                                               SoftwareName = utpc.SoftwareName,
                                                               SoftwareLocation = utpc.SoftwareLocation,
                                                               UserName = utpc.UserName,
                                                               Password = utpc.Password,
                                                               AccessLevel = utpc.AccessLevel
                                                           }).ToList();
                    userModel.UserAssetViewModels = (from ast in db.AssignAsset
                                                     join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                     where ast.SupervisorId == userModel.ID
                                                           && ast.IsDeleted == false
                                                     select new UserAssetViewModel()
                                                     {
                                                         UserId = ast.SupervisorId,
                                                         AssetId = ast.Id,
                                                         AssignAssetNo = ast.AssignAssetNo,
                                                         AssetName = ic.ItemDescription,
                                                         PurchaseOrderId = ast.PurchaseOrderId,
                                                         ItemCodeId = ast.ItemCodeId,
                                                         Make = ast.Make,
                                                         Model = ast.Model,
                                                         Quantity = ast.SelectedItemCount,
                                                         Year = ast.UpdatedBy.HasValue ? ast.UpdatedDate.Value.Year : ast.CreatedDate.Year,
                                                         SerialOrVin = ast.SerialOrVin,
                                                         TotalCost = ast.Cost
                                                     }).ToList();
                    userModel.UserHistoryViewModels = (from uh in db.UserHistory
                                                       where uh.UserId == userModel.ID
                                                       orderby uh.EffectDate descending
                                                       select new UserHistoryViewModel()
                                                       {
                                                           UserHistoryId = uh.UserHistoryId,
                                                           Action = uh.Action,
                                                           UserId = uh.UserId,
                                                           EffectDate = uh.EffectDate,
                                                           ChangesMadeBy = uh.ChangesMadeBy,
                                                           Notes = uh.Notes
                                                       }).ToList();
                    userModel.EmployeePerformances = (from pr in db.UserPerformanceReview
                                                      join emp in db.Users on pr.UserId equals emp.ID
                                                      join a in db.Users on emp.SupervisorId equals a.ID into aa
                                                      from sup in aa.DefaultIfEmpty()
                                                      where pr.UserId == userModel.ID
                                                      select new EmployeePerformanceListViewModel()
                                                      {
                                                          Id = pr.Id,
                                                          UserId = pr.UserId,
                                                          DateReviewed = pr.CreatedDate,
                                                          PerformanceRating = pr.OverallPerformanceRating,
                                                          ReviewedBy = sup.FirstName + ' ' + sup.LastName,
                                                          ReportsTo = sup.FirstName + ' ' + sup.LastName,
                                                          Status = pr.Status
                                                      }).ToList();
                    userModel.Roles = (from r in db.Role
                                       where r.Status == (int)StatusEnum.Active
                                       orderby r.RoleName ascending
                                       select new SelectListItem()
                                       {
                                           Text = r.RoleName,
                                           Value = r.RoleId.ToString(),
                                       }).ToList();
                    if (userModel.Roles == null)
                        userModel.Roles = new List<SelectListItem>();

                    userModel.ListOfState = (from lm in db.StateMaster
                                             orderby lm.StateName
                                             select new SelectListItem
                                             {
                                                 Text = lm.StateName,
                                                 Value = lm.StateId.ToString(),
                                             }).ToList();
                    userModel.ListOfCounty = (from cm in db.CountyMaster
                                              orderby cm.CountyName
                                              where cm.StateId == userModel.StateId
                                              select new SelectListItem
                                              {
                                                  Text = cm.CountyName,
                                                  Value = cm.CountyId.ToString(),
                                              }).ToList();
                    userModel.ListOfCity = (from ctm in db.CityMaster
                                            orderby ctm.CityName
                                            where ctm.CountyId == userModel.CountyId
                                            select new SelectListItem
                                            {
                                                Text = ctm.CityName,
                                                Value = ctm.CityId.ToString(),
                                            }).ToList();
                    userModel.ListOfStatus = (from r in db.Status
                                              where r.Description != "Deleted"
                                              orderby r.Description ascending
                                              select new SelectListItem()
                                              {
                                                  Text = r.Description,
                                                  Value = r.StatusID.ToString(),
                                              }).ToList();
                    userModel.ListOfEmployeeTitles = (from r in db.EmployeeTitle
                                                      where r.Status == (int)StatusEnum.Active
                                                      orderby r.EmployeeTitleName ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = r.EmployeeTitleName,
                                                          Value = r.EmployeeTitleId.ToString(),
                                                      }).ToList();
                    userModel.ListOfAssignedTo = (from u in db.Users
                                                  join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where r.Status == (int)StatusEnum.Active
                                                  where u.Status == (int)StatusEnum.Active
                                                  && r.RoleName == "Employee"
                                                  && u.ID != Id && u.BranchLocationId == userModel.BranchLocationId
                                                  orderby u.FirstName + ' ' + u.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = u.FirstName + ' ' + u.LastName,
                                                      Value = u.ID.ToString(),
                                                  }).ToList();
                    userModel.ListOfSupervisor = (from m in db.Users
                                                  join ur in db.UserRoleMapping on m.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where r.Status == (int)StatusEnum.Active
                                                  where m.Status == (int)StatusEnum.Active && m.ID != Id
                                                      && r.RoleName == "Employee" && m.BranchLocationId == userModel.BranchLocationId
                                                  orderby m.FirstName + ' ' + m.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = m.FirstName + ' ' + m.LastName,
                                                      Value = m.ID.ToString(),
                                                  }).ToList();
                    userModel.ListOfEmployeeType = employeeTypeList;
                    userModel.ListOfTicketBillingAccess = yesNoList;
                    userModel.userRoles = (from ur in db.UserRoleMapping
                                           where ur.UserId == userModel.ID
                                           select ur.RoleId.ToString()).ToList();
                    userModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                      where bl.Status == (int)StatusEnum.Active
                                                      orderby bl.BranchLocationName ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = bl.BranchLocationName,
                                                          Value = bl.BranchId.ToString(),
                                                      }).ToList();
                    //userModel.ListOfDepartment = (from bl in db.Department
                    //                              where bl.Status == (int)StatusEnum.Active && bl.BranchLocationId == userModel.BranchLocationId
                    //                              orderby bl.DepartmentName ascending
                    //                              select new SelectListItem()
                    //                              {
                    //                                  Text = bl.DepartmentName,
                    //                                  Value = bl.DepartmentId.ToString(),
                    //                              }).ToList();
                    userModel.ListOfDepartment = db.Department
                        .Where(bl => bl.Status == (int)StatusEnum.Active)
                        .AsEnumerable()
                        .Where(bl =>
                            !string.IsNullOrWhiteSpace(bl.BranchLocationIds) &&
                            bl.BranchLocationIds
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(id => long.TryParse(id, out var val) ? val : 0)
                                .Contains(userModel.BranchLocationId)
                        )
                        .OrderBy(bl => bl.DepartmentName)
                        .Select(bl => new SelectListItem
                        {
                            Text = bl.DepartmentName,
                            Value = bl.DepartmentId.ToString()
                        })
                        .ToList();

                    userModel.PayScheduleTypes = (from bl in db.PaySchedule
                                                  where bl.Status == (int)StatusEnum.Active
                                                  orderby bl.PayScheduleName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = bl.PayScheduleName,
                                                      Value = bl.PayScheduleId.ToString(),
                                                  }).ToList();
                    #region Old Code
                    //userModel.ListOfFleetAsset = (from ast in db.AssignAsset
                    //                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                    //                              join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                    //                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                    //                              from ac in aa.DefaultIfEmpty()
                    //                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                    //                              && ast.AssetEventAndStatusId == 0
                    //                              && ast.IsDeleted == false
                    //                              && ic.Status == (int)StatusEnum.Active
                    //                              && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                              select new SelectListItem()
                    //                              {
                    //                                  Text = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                    //                                  Value = ast.Id.ToString()
                    //                              }).ToList(); 
                    #endregion

                    #region New Code According to Adding New Asset
                    userModel.ListOfFleetAsset = (from ast in db.AssignAsset
                                                  join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                  join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                  from po in bb.DefaultIfEmpty()
                                                  join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                  from ac in aa.DefaultIfEmpty()
                                                  where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                                  && ast.AssetEventAndStatusId == 0
                                                  && ast.IsDeleted == false
                                                  && ic.Status == (int)StatusEnum.Active
                                                  && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                  select new SelectListItem()
                                                  {
                                                      Text = po.PurchaseOrderNo == null ? ast.AssignAssetNo + '-' + ic.ItemDescription : po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                      Value = ast.Id.ToString()
                                                  }).ToList();
                    #endregion
                    userModel.FleetCategoryAssignAssetIds = (from ufa in db.UserFleetAssetMapping
                                                             where ufa.UserId == userModel.ID
                                                             select ufa.AssignAssetId.ToString()).ToList();
                    foreach (string selectedValue in userModel.FleetCategoryAssignAssetIds)
                    {
                        foreach (SelectListItem item in userModel.ListOfFleetAsset)
                        {
                            if (selectedValue == item.Value)
                                item.Selected = true;
                        }
                    }

                    userModel.AssignAssetsIds = (from am in db.EmployeeAssignToMapping
                                                 where am.EmployeeId == userModel.ID
                                                 select am.AssignedToId).ToList();
                    foreach (Guid selectedValue in userModel.AssignAssetsIds)
                    {
                        foreach (SelectListItem item in userModel.ListOfAssignedTo)
                        {
                            if (Convert.ToString(selectedValue).ToUpper() == item.Value)
                                item.Selected = true;
                        }
                    }
                    if (userModel.PayScheduleId != Guid.Empty)
                    {
                        userModel.UserPTOVacationModel = (from uPTOVac in db.UserPTOVacation
                                                          where uPTOVac.UserId == userModel.ID
                                                          orderby uPTOVac.PayType ascending
                                                          select new UserPTOVacationViewModel
                                                          {
                                                              Id = uPTOVac.Id,
                                                              UserId = uPTOVac.UserId,
                                                              PayRuleId = uPTOVac.PayRuleId,
                                                              PayType = uPTOVac.PayType,
                                                              IsPTOPay = uPTOVac.IsPTOPay,
                                                              IsVacationPay = uPTOVac.IsVacationPay,
                                                              IsSickLeavePay = uPTOVac.IsSickLeavePay,
                                                              Hours = uPTOVac.Hours,
                                                              CurrentBalance = uPTOVac.CurrentBalance,
                                                              MaxAllowedHrs = uPTOVac.MaxAllowedHrs
                                                          }).ToList();
                        if (userModel.UserPTOVacationModel != null && userModel.UserPTOVacationModel.Count > 0)
                        {
                            userModel.UserPTOVacationModel.ForEach(p => p.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>());
                        }
                        //if (userModel.UserPTOVacationModel != null && userModel.UserPTOVacationModel.Count == 3)
                        //{
                        //    userModel.UserPTOVacationModel[0].PayType = (int)PayrollEnums.PayType.PTOPay;
                        //    userModel.UserPTOVacationModel[1].PayType = (int)PayrollEnums.PayType.VacationPay;
                        //    userModel.UserPTOVacationModel[2].PayType = (int)PayrollEnums.PayType.SickLeavePay;
                        //}
                        //else if (userModel.UserPTOVacationModel != null && userModel.UserPTOVacationModel.Count == 2) // For Old Record Loading 
                        //{
                        //    userModel.UserPTOVacationModel[0].PayType = (int)PayrollEnums.PayType.PTOPay;
                        //    userModel.UserPTOVacationModel[1].PayType = (int)PayrollEnums.PayType.VacationPay;

                        //    UserPTOVacationViewModel userSickLeave = new UserPTOVacationViewModel();
                        //    userSickLeave.PayType = (int)PayrollEnums.PayType.SickLeavePay;
                        //    userModel.UserPTOVacationModel.Add(userSickLeave);
                        //}
                        else
                        {

                            UserPTOVacationViewModel userPTO = new UserPTOVacationViewModel();
                            userPTO.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                            userPTO.PayType = (int)PayrollEnums.PayType.PTOPay;

                            UserPTOVacationViewModel userVacation = new UserPTOVacationViewModel();
                            userVacation.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                            userVacation.PayType = (int)PayrollEnums.PayType.VacationPay;

                            UserPTOVacationViewModel userSickLeave = new UserPTOVacationViewModel();
                            userSickLeave.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>();
                            userSickLeave.PayType = (int)PayrollEnums.PayType.SickLeavePay;

                            userModel.UserPTOVacationModel.Add(userPTO);
                            userModel.UserPTOVacationModel.Add(userVacation);
                            userModel.UserPTOVacationModel.Add(userSickLeave);
                        }


                        userModel.UserPayRaiseHistoryViewModels = (from uprh in db.UserPayRaiseHistory
                                                                   join usr in db.Users on uprh.RequestedUserId equals usr.ID
                                                                   where uprh.UserId == userModel.ID
                                                                   select new UserPayRaiseHistoryViewModel
                                                                   {
                                                                       Id = uprh.Id,
                                                                       UserId = uprh.UserId,
                                                                       DateIssued = uprh.DateIssued,
                                                                       DateEnded = uprh.DateEnded,
                                                                       PayRate = uprh.PayRate,
                                                                       Status = uprh.Status,
                                                                       ApprovedBy = uprh.ApprovedBy,
                                                                       RequestedUserId = uprh.RequestedUserId,
                                                                       RequestedUserName = usr.FirstName + ' ' + usr.LastName,
                                                                       ApprovedStatus = uprh.ApprovedStatus,
                                                                       RejectReason = uprh.RejectReason,
                                                                       PayType = uprh.RegularPayType
                                                                   }).ToList();

                        userModel.UserTransferHistoryViewModels = (from uprh in db.EmployeeTransferHistory
                                                                   join usr in db.Users on uprh.UserId equals usr.ID
                                                                   join assiusr in db.Users on uprh.AssignToId equals assiusr.ID
                                                                   where uprh.UserId == userModel.ID
                                                                   select new UserTransferHistoryViewModel
                                                                   {
                                                                       Id = uprh.Id,
                                                                       UserName = usr.FirstName + " " + usr.LastName,
                                                                       AssignToName = assiusr.FirstName + " " + assiusr.LastName,
                                                                       ApprovedBy = uprh.ApprovedBy,
                                                                       ApprovedStatus = uprh.ApprovedStatus,
                                                                       RejectReason = uprh.RejectReason,
                                                                       DateIssued = (DateTime)uprh.CreatedDate
                                                                   }).ToList();
                        ////var userCommissionBonus = (from cb in db.UserCommissionAndBonus
                        ////                          where cb.UserId == userModel.ID
                        ////                          select new UserCommissionBonusViewModel
                        ////                          {
                        ////                              Id = cb.Id,
                        ////                              UserId = cb.UserId,
                        ////                              Flag = cb.Flag,
                        ////                              PayType = cb.PayType,
                        ////                              PayRate = cb.PayRate,
                        ////                              PayRuleType = cb.PayRuleType,
                        ////                              IsSelectItem = cb.IsSelectItem,
                        ////                              ItemIds = cb.ItemIds,
                        ////                              Option1IsCustomerOrAll = cb.Option1IsCustomerOrAll,
                        ////                              Option1CustomerIds = cb.Option1CustomerIds,
                        ////                              Option1ProfitMarginPer = cb.Option1ProfitMarginPer,
                        ////                              Option2IsInvoiceBilledOutOn = cb.Option2IsInvoiceBilledOutOn,
                        ////                              Option2IsPOorAsset = cb.Option2IsPOorAsset,
                        ////                              Option2POorAsset = cb.Option2POorAsset,
                        ////                              Option2IsCustomerOrAll = cb.Option2IsCustomerOrAll,
                        ////                              Option2CustomerIds = cb.Option2CustomerIds,
                        ////                              Option3IsCustomerRepresentative = cb.Option3IsCustomerRepresentative,
                        ////                              Option3CustomerRepresentativeIds = cb.Option3CustomerRepresentativeIds,
                        ////                              Option3IsInvoiceBilledOutOn = cb.Option3IsInvoiceBilledOutOn,
                        ////                              Option4IsNotToExceed = cb.Option4IsNotToExceed,
                        ////                              Option4Rate = cb.Option4Rate,
                        ////                              Option4IsCustomerRepresentative = cb.Option4IsCustomerRepresentative,
                        ////                              Option4CustomerRepresentativeIds = cb.Option4CustomerRepresentativeIds,
                        ////                              Option4CommissionFrequencyId = cb.Option4CommissionFrequencyId,
                        ////                              Option4PayFrequencyId = cb.Option4PayFrequencyId,
                        ////                              Option5IsNotToExceed = cb.Option5IsNotToExceed,
                        ////                              Option5Rate = cb.Option5Rate,
                        ////                              Option5PayFrequencyId = cb.Option5PayFrequencyId,
                        ////                              Option5CommissionFrequencyId = cb.Option5CommissionFrequencyId
                        ////                          }).ToList();
                        ////var itemList = (from r in db.ItemCode
                        ////                where r.Status == (int)StatusEnum.Active && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        ////                orderby r.ItemDescription ascending
                        ////                select new SelectListItem()
                        ////                {
                        ////                    Text = r.ItemCodeName,
                        ////                    Value = r.ItemCodeId.ToString(),
                        ////                }).ToList();
                        ////var customerList = (from r in db.Customer
                        ////                    where r.Status == (int)StatusEnum.Active
                        ////                    orderby r.CustomerName ascending
                        ////                    select new SelectListItem()
                        ////                    {
                        ////                        Text = r.CustomerName,
                        ////                        Value = r.CustomerId.ToString(),
                        ////                    }).ToList();
                        //var Commission = userCommissionBonus.Where(p => p.Flag == (int)PayrollEnums.Flag.Commission).FirstOrDefault();
                        //if (Commission.Option1CustomerIds == "-1")
                        //{
                        //    Commission.ListOfCustomerOrVendor = (from r in db.CustomerForeman
                        //                                        where r.Status == (int)StatusEnum.Active
                        //                                        orderby (r.FirstName + " " + r.LastName) ascending
                        //                                        select new SelectListItem()
                        //                                        {
                        //                                            Text = r.FirstName + " " + r.LastName,
                        //                                            Value = r.CustomerForemanId.ToString(),
                        //                                        }).ToList();
                        //    Commission.ListOfItem = itemList;
                        //    Commission.ListOfCustomer = customerList;
                        //}
                        //else
                        //{
                        //    List<string> customerIdsList = Commission.Option1CustomerIds.Split(',').Select(p => p).ToList();
                        //    Commission.ListOfCustomerOrVendor = (from r in db.CustomerForeman
                        //                                        where r.Status == (int)StatusEnum.Active
                        //                                        && customerIdsList.Contains(r.CustomerId.ToString())
                        //                                        orderby (r.FirstName + " " + r.LastName) ascending
                        //                                        select new SelectListItem()
                        //                                        {
                        //                                            Text = r.FirstName + " " + r.LastName,
                        //                                            Value = r.CustomerForemanId.ToString(),
                        //                                        }).ToList();
                        //    Commission.ListOfItem = itemList;
                        //    Commission.ListOfCustomer = customerList;
                        //}
                        //var bonus = userCommissionBonus.Where(p => p.Flag == (int)PayrollEnums.Flag.Bonus).FirstOrDefault();
                        //if (bonus.Option1CustomerIds == "-1")
                        //{
                        //    bonus.ListOfCustomerOrVendor = (from r in db.CustomerForeman
                        //                                    where r.Status == (int)StatusEnum.Active
                        //                                    orderby (r.FirstName + " " + r.LastName) ascending
                        //                                    select new SelectListItem()
                        //                                    {
                        //                                        Text = r.FirstName + " " + r.LastName,
                        //                                        Value = r.CustomerForemanId.ToString(),
                        //                                    }).ToList();
                        //    bonus.ListOfItem = itemList;
                        //    bonus.ListOfCustomer = customerList;
                        //}
                        //else
                        //{
                        //    List<string> customerIdsList = bonus.Option1CustomerIds.Split(',').Select(p => p).ToList();
                        //    bonus.ListOfCustomerOrVendor = (from r in db.CustomerForeman
                        //                                    where r.Status == (int)StatusEnum.Active
                        //                                    && customerIdsList.Contains(r.CustomerId.ToString())
                        //                                    orderby (r.FirstName + " " + r.LastName) ascending
                        //                                    select new SelectListItem()
                        //                                    {
                        //                                        Text = r.FirstName + " " + r.LastName,
                        //                                        Value = r.CustomerForemanId.ToString(),
                        //                                    }).ToList();
                        //    bonus.ListOfItem = itemList;
                        //    bonus.ListOfCustomer = customerList;
                        //}
                        //userModel.UserCommissionBonusModel.Add(Commission);
                        //userModel.UserCommissionBonusModel.Add(bonus);
                    }
                    response.Data = userModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetUserById(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserViewModel userModel = (from u in db.Users
                                           where u.ID == Id
                                           select new UserViewModel()
                                           {
                                               ID = u.ID,
                                               FirstName = u.FirstName,
                                               LastName = u.LastName,
                                               UserName = u.UserName,
                                               EmailId = u.EmailId.ToLower(),
                                               PhoneNumber = u.PhoneNumber,
                                               Status = u.Status,
                                               CreatedBy = u.CreatedBy,
                                               CreatedDate = u.CreatedDate,
                                               UpdatedBy = u.UpdatedBy,
                                               UpdatedDate = u.UpdatedDate,
                                               IsEnable = u.IsEnable,
                                           }).FirstOrDefault();
                if (userModel != null)
                {
                    userModel.UserThirdPartyCredentials = (from utpc in db.UserThirdPartyCredential
                                                           where utpc.UserId == userModel.ID
                                                           select new UserThirdPartyCredentialViewModel()
                                                           {
                                                               Id = utpc.Id,
                                                               UserId = utpc.UserId,
                                                               SoftwareName = utpc.SoftwareName,
                                                               SoftwareLocation = utpc.SoftwareLocation,
                                                               UserName = utpc.UserName,
                                                               Password = utpc.Password,
                                                               AccessLevel = utpc.AccessLevel
                                                           }).ToList();
                    userModel.Roles = (from r in db.Role
                                       where r.Status == (int)StatusEnum.Active
                                       orderby r.RoleName ascending
                                       select new SelectListItem()
                                       {
                                           Text = r.RoleName,
                                           Value = r.RoleId.ToString(),
                                       }).ToList();
                    userModel.userRoles = (from ur in db.UserRoleMapping
                                           where ur.UserId == userModel.ID
                                           select ur.RoleId.ToString()).ToList();
                    //userModel.UserTransferHistoryViewModels = (from uprh in db.EmployeeTransferHistory
                    //                                           join usr in db.Users on uprh.UserId equals usr.ID
                    //                                           join assiusr in db.Users on uprh.AssignToId equals assiusr.ID
                    //                                           where uprh.UserId == userModel.ID
                    //                                           select new UserTransferHistoryViewModel
                    //                                           {
                    //                                               Id = uprh.Id,
                    //                                               UserName = usr.FirstName + " " + usr.LastName,
                    //                                               AssignToName = assiusr.FirstName + " " + assiusr.LastName,
                    //                                               ApprovedBy = uprh.ApprovedBy,
                    //                                               ApprovedStatus = uprh.ApprovedStatus,
                    //                                               RejectReason = uprh.RejectReason,
                    //                                               DateIssued = (DateTime)uprh.CreatedDate
                    //                                           }).ToList();
                    response.Data = userModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetAvailableAssetList(Guid userId, List<Guid> assignAssetIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<UserAssetViewModel> userAssetViewModel = new List<UserAssetViewModel>();
                userAssetViewModel = (from ast in db.AssignAsset
                                      join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                      where ast.AssetEventAndStatusId == 0 && ast.SupervisorId != userId && !assignAssetIds.Contains(ast.Id)
                                            && ast.IsDeleted == false
                                      select new UserAssetViewModel()
                                      {
                                          UserId = ast.SupervisorId,
                                          AssetId = ast.Id,
                                          AssignAssetNo = ast.AssignAssetNo,
                                          AssetName = ic.ItemDescription,
                                          PurchaseOrderId = ast.PurchaseOrderId,
                                          ItemCodeId = ast.ItemCodeId,
                                          Make = ast.Make,
                                          Model = ast.Model,
                                          Quantity = ast.SelectedItemCount,
                                          Year = ast.UpdatedBy.HasValue ? ast.UpdatedDate.Value.Year : ast.CreatedDate.Year,
                                          SerialOrVin = ast.SerialOrVin,
                                          TotalCost = ast.Cost
                                      }).ToList();
                response.Data = userAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetAvailableAssetList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveUser(UserModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    // OLD Code //
                    //decimal RegularPayRate = 0;
                    //int RegularPayType = 0;
                    //if (request.SalaryPayRate > 0)
                    //{
                    //    RegularPayRate = request.SalaryPayRate;
                    //    RegularPayType = request.SalaryPayType;
                    //}
                    //else if (request.HourlyPayRate > 0)
                    //{
                    //    RegularPayRate = request.HourlyPayRate;
                    //    RegularPayType = request.HourlyPayType;
                    //}
                    //else if (request.DayRatePayRate > 0)
                    //{
                    //    RegularPayRate = request.DayRatePayRate;
                    //    RegularPayType = request.SalaryPayType;
                    //}
                    //else if (request.HourlyContractPayRate > 0)
                    //{
                    //    RegularPayRate = request.HourlyContractPayRate;
                    //    RegularPayType = request.HourlyContractPayType;
                    //}

                    #region User & UserCertificateMapping

                    User user;
                    SaveDoc doc = new SaveDoc();
                    UserPayrollSetting userPayrollSetting;

                    #region PayRate 
                    decimal? FinalRate = 0;
                    if (request.RegularPayType == (int)PayrollEnums.RegularPayType.Salary)
                    {
                        FinalRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate;
                    }
                    else if (request.RegularPayType == (int)PayrollEnums.RegularPayType.Hourly)
                    {
                        FinalRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate;

                    }
                    else if (request.RegularPayType == (int)PayrollEnums.RegularPayType.DayRate)
                    {
                        FinalRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate;
                    }
                    else if (request.RegularPayType == (int)PayrollEnums.RegularPayType.HourlyContract)
                    {
                        FinalRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate;
                    }
                    #endregion

                    string actionForHistory = "";
                    if (request.ID != Guid.Empty)//Update
                    {
                        user = db.Users.FirstOrDefault(p => p.ID == request.ID);
                        user.UpdatedBy = request.UpdatedBy;
                        user.UpdatedDate = request.UpdatedDate;
                        db.Entry(user).State = EntityState.Modified;

                        #region Delete UserCertificateMapping 

                        IQueryable<UserCertificatesMapping> oldCertificateMappinglist = db.UserCertificatesMapping.Where(p => p.UserId == user.ID);
                        List<Guid> newDetailsIds = request.UserCertificatesMappings.Select(p => p.CertificateMappingId).ToList();
                        List<UserCertificatesMapping> deleteCertificatelist = oldCertificateMappinglist.Where(p => !newDetailsIds.Any(u => u == p.CertificateMappingId)).ToList();
                        if (deleteCertificatelist != null && deleteCertificatelist.Count > 0)
                        {
                            #region Remove Images Deleted By User

                            List<string> deletedlist = new List<string>();
                            foreach (UserCertificatesMapping item in deleteCertificatelist)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.CertificateImage, _hostingEnvironment);

                            #endregion

                            db.UserCertificatesMapping.RemoveRange(deleteCertificatelist);
                            db.SaveChanges();
                        }

                        #endregion

                        #region Save & Update UserCertificateMapping

                        foreach (UserCertificateMappingViewModel item in request.UserCertificatesMappings)
                        {
                            UserCertificatesMapping certificateDetail = db.UserCertificatesMapping.Where(p => p.CertificateMappingId == item.CertificateMappingId).FirstOrDefault();
                            if (certificateDetail != null)
                            {
                                if (!string.IsNullOrEmpty(item.ImageBase64))
                                {
                                    //Remove old Image
                                    doc.DeleteImage(certificateDetail.FileName, ImageTypeEnum.CertificateImage, _hostingEnvironment);

                                    //Save new Images
                                    string name = Guid.NewGuid().ToString();
                                    string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CertificateImage, name, _hostingEnvironment, ImageSendType.Base64);
                                    certificateDetail.FileName = savedImageName;
                                }
                                certificateDetail.UserId = user.ID;
                                certificateDetail.ExpirationDate = item.ExpirationDate;
                                certificateDetail.DisplayName = item.DisplayName;
                                certificateDetail.DocumentTypeId = item.DocumentTypeId;
                                certificateDetail.IssueDate = item.IssueDate;
                                certificateDetail.SubmittedDate = DateTime.UtcNow;
                                certificateDetail.Comments = item.Comments;
                            }
                            else
                            {
                                #region Save New Image

                                string name = Guid.NewGuid().ToString();
                                string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CertificateImage, name, _hostingEnvironment, ImageSendType.Base64);

                                #endregion

                                certificateDetail = new UserCertificatesMapping
                                {
                                    UserId = user.ID,
                                    FileName = savedImageName,
                                    ExpirationDate = item.ExpirationDate,
                                    DisplayName = item.DisplayName,
                                    DocumentTypeId = item.DocumentTypeId,
                                    IssueDate = item.IssueDate,
                                    SubmittedDate = DateTime.UtcNow,
                                    Comments = item.Comments
                                };
                                db.UserCertificatesMapping.Add(certificateDetail);

                                //UserAssetMappingVM.Add(roleDetail);  //for Returing User Object
                            }
                            db.SaveChanges();
                        }

                        #endregion

                        List<EmployeeAssignToMapping> oldemployeeAssignToMappings = db.EmployeeAssignToMapping.Where(p => p.EmployeeId == request.ID).ToList();
                        if (oldemployeeAssignToMappings != null && oldemployeeAssignToMappings.Count > 0)
                        {
                            db.EmployeeAssignToMapping.RemoveRange(oldemployeeAssignToMappings);
                        }

                        List<EmployeeAssignToMapping> employeeAssignToMappings = request.AsignedToIds.Select(p => new EmployeeAssignToMapping
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = request.ID,
                            AssignedToId = p,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (employeeAssignToMappings != null && employeeAssignToMappings.Count > 0)
                        {
                            db.EmployeeAssignToMapping.AddRange(employeeAssignToMappings);
                        }

                        if (request.PayScheduleId != Guid.Empty)
                        {
                            userPayrollSetting = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.ID);
                            if (userPayrollSetting != null)
                            {

                                userPayrollSetting.UserId = user.ID;
                                userPayrollSetting.IsBonus = request.IsBonus;
                                userPayrollSetting.IsCommission = request.IsCommission;
                                userPayrollSetting.PayScheduleId = request.PayScheduleId;
                                ////userPayrollSetting.EffectiveDate = request.EffectiveDate;
                                ////userPayrollSetting.StartWeekDay = request.StartWeekDay;
                                userPayrollSetting.RegularPayType = request.RegularPayType;
                                // OLD //userPayrollSetting.RegularPayType = RegularPayType;
                                //userPayrollSetting.RegularPayRate = request.RegularPayRate;
                                // OLD //userPayrollSetting.RegularPayRate = RegularPayRate;
                                userPayrollSetting.NoOfHoursDay = request.NoOfHoursDay;
                                userPayrollSetting.NoOfHoursWeek = request.NoOfHoursWeek;
                                userPayrollSetting.SalaryPayRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate;
                                userPayrollSetting.HourlyPayRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate;
                                userPayrollSetting.DayRatePayRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate;
                                userPayrollSetting.HourlyContractPayRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate;
                                userPayrollSetting.OTRate = request.OTRate;

                                userPayrollSetting.SupplementalWagesPayRate = request.SupplementalWagesPayRate;
                                db.Entry(userPayrollSetting).State = EntityState.Modified;
                            }
                            else
                            {
                                userPayrollSetting = new UserPayrollSetting();
                                userPayrollSetting.UserId = user.ID;
                                userPayrollSetting.IsBonus = request.IsBonus;
                                userPayrollSetting.IsCommission = request.IsCommission;
                                userPayrollSetting.PayScheduleId = request.PayScheduleId;
                                ////userPayrollSetting.EffectiveDate = request.EffectiveDate;
                                ////userPayrollSetting.StartWeekDay = request.StartWeekDay;
                                userPayrollSetting.RegularPayType = request.RegularPayType;
                                // OLD //userPayrollSetting.RegularPayType = RegularPayType;
                                //userPayrollSetting.RegularPayRate = request.RegularPayRate;
                                // OLD //userPayrollSetting.RegularPayRate = RegularPayRate;
                                userPayrollSetting.NoOfHoursDay = request.NoOfHoursDay;
                                userPayrollSetting.NoOfHoursWeek = request.NoOfHoursWeek;
                                userPayrollSetting.SalaryPayRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate;
                                userPayrollSetting.HourlyPayRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate;
                                userPayrollSetting.DayRatePayRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate;
                                userPayrollSetting.HourlyContractPayRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate;
                                userPayrollSetting.OTRate = request.OTRate;

                                userPayrollSetting.SupplementalWagesPayRate = request.SupplementalWagesPayRate;
                                db.UserPayrollSetting.Add(userPayrollSetting);
                            }

                            #region PTO,Vacation remove Old Data Insert New Data
                            //List<UserPTOVacation> oldUserPTOVacationList = db.UserPTOVacation.Where(p => p.UserId == user.ID).ToList();
                            //if (oldUserPTOVacationList != null && oldUserPTOVacationList.Count > 0)
                            //{
                            //    db.UserPTOVacation.RemoveRange(oldUserPTOVacationList);
                            //}

                            //List<UserPTOVacation> newUserPTOVacation = request.UserPTOVacationModel.Select(p => new UserPTOVacation
                            //{
                            //    Id = Guid.NewGuid(),
                            //    UserId = user.ID,
                            //    PayType = p.PayType,
                            //    IsPTOPay = p.IsPTOPay,
                            //    IsVacationPay = p.IsVacationPay,
                            //    IsSickLeavePay = p.IsSickLeavePay,
                            //    PayRuleId = p.PayRuleId,
                            //    CurrentBalance = p.CurrentBalance,
                            //    Hours = p.Hours,
                            //    MaxAllowedHrs = p.MaxAllowedHrs
                            //}).ToList();
                            //if (newUserPTOVacation != null && newUserPTOVacation.Count > 0)
                            //{
                            //    db.UserPTOVacation.AddRange(newUserPTOVacation);
                            //}

                            foreach (var item in request.UserPTOVacationModel)
                            {
                                UserPTOVacation userPTO = db.UserPTOVacation.Where(p => p.Id == item.Id && p.UserId == user.ID).FirstOrDefault();
                                if (userPTO != null)
                                {
                                    userPTO.UserId = user.ID;
                                    userPTO.PayType = item.PayType;
                                    userPTO.IsPTOPay = item.IsPTOPay;
                                    userPTO.IsVacationPay = item.IsVacationPay;
                                    userPTO.IsSickLeavePay = item.IsSickLeavePay;
                                    userPTO.PayRuleId = item.PayRuleId;
                                    if (userPTO.CurrentBalance == null || userPTO.CurrentBalance == 0)
                                    {
                                        userPTO.CurrentBalance = item.Hours;
                                    }
                                    userPTO.Hours = item.Hours;
                                    userPTO.MaxAllowedHrs = item.MaxAllowedHrs;
                                    db.UserPTOVacation.Update(userPTO);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    userPTO = new UserPTOVacation();
                                    userPTO.Id = Guid.NewGuid();
                                    userPTO.UserId = user.ID;
                                    userPTO.PayType = item.PayType;
                                    userPTO.IsPTOPay = item.IsPTOPay;
                                    userPTO.IsVacationPay = item.IsVacationPay;
                                    userPTO.IsSickLeavePay = item.IsSickLeavePay;
                                    userPTO.PayRuleId = item.PayRuleId;
                                    userPTO.CurrentBalance = item.Hours;
                                    userPTO.Hours = item.Hours;
                                    userPTO.MaxAllowedHrs = item.MaxAllowedHrs;
                                    db.UserPTOVacation.Add(userPTO);
                                    db.SaveChanges();
                                }
                            }

                            #endregion

                            #region UserCommission And Bonus remove Old Data Insert New Data
                            ////List<UserCommissionAndBonus> oldUserCommissionAndBonusList = db.UserCommissionAndBonus.Where(p => p.UserId == user.ID).ToList();
                            ////if (oldUserCommissionAndBonusList != null && oldUserCommissionAndBonusList.Count > 0)
                            ////{
                            ////    db.UserCommissionAndBonus.RemoveRange(oldUserCommissionAndBonusList);
                            ////}

                            ////UserCommissionAndBonus userCommissionAndBonus;
                            ////foreach (var item1 in request.UserCommissionBonusModel)
                            ////{
                            ////    userCommissionAndBonus = new UserCommissionAndBonus
                            ////    {
                            ////        Id = Guid.NewGuid(),
                            ////        UserId = user.ID,
                            ////        Flag = item1.Flag,
                            ////        PayType = item1.PayType,
                            ////        PayRate = item1.PayRate,
                            ////        PayRuleType = item1.PayRuleType,
                            ////        IsSelectItem = item1.IsSelectItem,
                            ////        ItemIds = item1.ItemIds,
                            ////        Option1IsCustomerOrAll = item1.Option1IsCustomerOrAll,
                            ////        Option1CustomerIds = item1.Option1CustomerIds,
                            ////        Option1ProfitMarginPer = item1.Option1ProfitMarginPer,
                            ////        Option2IsInvoiceBilledOutOn = item1.Option2IsInvoiceBilledOutOn,
                            ////        Option2IsPOorAsset = item1.Option2IsPOorAsset,
                            ////        Option2POorAsset = item1.Option2POorAsset,
                            ////        Option2IsCustomerOrAll = item1.Option2IsCustomerOrAll,
                            ////        Option2CustomerIds = item1.Option2CustomerIds,
                            ////        Option3IsCustomerRepresentative = item1.Option3IsCustomerRepresentative,
                            ////        Option3CustomerRepresentativeIds = item1.Option3CustomerRepresentativeIds,
                            ////        Option3IsInvoiceBilledOutOn = item1.Option3IsInvoiceBilledOutOn,
                            ////        Option4IsNotToExceed = item1.Option4IsNotToExceed,
                            ////        Option4Rate = item1.Option4Rate,
                            ////        Option4CommissionFrequencyId = item1.Option4CommissionFrequencyId,
                            ////        Option4PayFrequencyId = item1.Option4PayFrequencyId,
                            ////        Option4IsCustomerRepresentative = item1.Option4IsCustomerRepresentative,
                            ////        Option4CustomerRepresentativeIds = item1.Option4CustomerRepresentativeIds,
                            ////        Option5IsNotToExceed = item1.Option5IsNotToExceed,
                            ////        Option5Rate = item1.Option5Rate,
                            ////        Option5CommissionFrequencyId = item1.Option5CommissionFrequencyId,
                            ////        Option5PayFrequencyId = item1.Option5PayFrequencyId
                            ////    };
                            ////    db.UserCommissionAndBonus.Add(userCommissionAndBonus);
                            ////}
                            #endregion

                            if (userPayrollSetting.Id != Guid.Empty) // OLD // request.RegularPayRate)
                            {

                                #region Old  PayRaiseHistory Update
                                UserPayRaiseHistory lastRecordUserPayRaiseHistory = db.UserPayRaiseHistory.Where(p => p.UserId == user.ID).ToList().LastOrDefault();

                                //Last record not mtach in request record then update & add approval request
                                if (lastRecordUserPayRaiseHistory != null && (lastRecordUserPayRaiseHistory.RegularPayType != request.RegularPayType || lastRecordUserPayRaiseHistory.PayRate != FinalRate))
                                {
                                    lastRecordUserPayRaiseHistory.DateEnded = DateTime.Now;
                                    lastRecordUserPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.PayRaised;
                                    lastRecordUserPayRaiseHistory.RequestedUserId = request.UpdatedBy.Value;
                                    lastRecordUserPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Draft;

                                    db.SaveChanges();

                                    UserPayRaiseHistory userPayRaiseHistory = new UserPayRaiseHistory();
                                    userPayRaiseHistory.Id = Guid.NewGuid();
                                    userPayRaiseHistory.DateIssued = DateTime.Now;
                                    userPayRaiseHistory.DateEnded = null;
                                    userPayRaiseHistory.UserId = user.ID;
                                    userPayRaiseHistory.RequestedUserId = request.UpdatedBy.Value;
                                    userPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.Current;
                                    userPayRaiseHistory.ApprovedBy = null;
                                    userPayRaiseHistory.PayRate = (decimal)FinalRate;
                                    userPayRaiseHistory.RegularPayType = request.RegularPayType;
                                    userPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                                    db.UserPayRaiseHistory.Add(userPayRaiseHistory);
                                    db.SaveChanges();

                                    // Employee Pay Raise Update //
                                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.PayRaiseApproval, userPayRaiseHistory.Id.ToString(), request.UpdatedBy.Value, changesMadeBy, true);

                                }

                                #endregion


                            }

                        }

                        actionForHistory = CommonString.Edited;
                    }
                    else//Insert
                    {
                        user = new User
                        {
                            ID = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            //user.Password = CommonMethods.Encrypt(request.Password); //Old Code
                            Password = null, // New Code
                            IsEmailVerified = false
                        };
                        db.Users.Add(user);

                        List<EmployeeAssignToMapping> employeeAssignToMappings = request.AsignedToIds.Select(p => new EmployeeAssignToMapping
                        {
                            Id = Guid.NewGuid(),
                            EmployeeId = user.ID,
                            AssignedToId = p,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        if (employeeAssignToMappings != null && employeeAssignToMappings.Count > 0)
                        {
                            db.EmployeeAssignToMapping.AddRange(employeeAssignToMappings);
                        }

                        #region User Certificate mapping

                        foreach (UserCertificateMappingViewModel item in request.UserCertificatesMappings)
                        {
                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CertificateImage, name, _hostingEnvironment, ImageSendType.Base64);
                            UserCertificatesMapping userCertificatesMapping = new UserCertificatesMapping()
                            {
                                CertificateMappingId = Guid.NewGuid(),
                                UserId = user.ID,
                                ExpirationDate = item.ExpirationDate,
                                FileName = savedImageName,
                                DisplayName = item.DisplayName,
                                DocumentTypeId = item.DocumentTypeId,
                                IssueDate = item.IssueDate,
                                SubmittedDate = DateTime.UtcNow,
                                Comments = item.Comments,
                            };
                            db.UserCertificatesMapping.Add(userCertificatesMapping);
                        }

                        #endregion

                        if (request.PayScheduleId != Guid.Empty)
                        {
                            userPayrollSetting = new UserPayrollSetting
                            {
                                Id = Guid.NewGuid(),
                                UserId = user.ID,
                                IsBonus = request.IsBonus,
                                IsCommission = request.IsCommission,
                                PayScheduleId = request.PayScheduleId,
                                ////EffectiveDate = request.EffectiveDate,
                                ////StartWeekDay = request.StartWeekDay,
                                RegularPayType = request.RegularPayType,
                                //OLD //RegularPayType = RegularPayType,
                                //RegularPayRate = request.RegularPayRate,
                                //OLD //RegularPayRate = RegularPayRate,
                                NoOfHoursDay = request.NoOfHoursDay,
                                NoOfHoursWeek = request.NoOfHoursWeek,
                                SalaryPayRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate,
                                HourlyPayRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate,
                                DayRatePayRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate,
                                HourlyContractPayRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate,
                                SupplementalWagesPayRate = request.SupplementalWagesPayRate,
                                OTRate = request.OTRate
                            };
                            db.UserPayrollSetting.Add(userPayrollSetting);

                            #region PTOVacation - Insert

                            List<UserPTOVacation> newUserPTOVacation = request.UserPTOVacationModel.Select(p => new UserPTOVacation
                            {
                                Id = Guid.NewGuid(),
                                UserId = user.ID,
                                PayType = p.PayType,
                                IsPTOPay = p.IsPTOPay,
                                IsVacationPay = p.IsVacationPay,
                                IsSickLeavePay = p.IsSickLeavePay,
                                PayRuleId = p.PayRuleId,
                                CurrentBalance = p.CurrentBalance,
                                Hours = p.Hours,
                                MaxAllowedHrs = p.MaxAllowedHrs
                            }).ToList();
                            if (newUserPTOVacation != null && newUserPTOVacation.Count > 0)
                            {
                                db.UserPTOVacation.AddRange(newUserPTOVacation);
                            }

                            #endregion

                            #region UserCommission And Bonus remove Insert New Data
                            ////UserCommissionAndBonus userCommissionAndBonus;
                            ////foreach (var item1 in request.UserCommissionBonusModel)
                            ////{
                            ////    userCommissionAndBonus = new UserCommissionAndBonus
                            ////    {
                            ////        Id = Guid.NewGuid(),
                            ////        UserId = user.ID,
                            ////        Flag = item1.Flag,
                            ////        PayType = item1.PayType,
                            ////        PayRate = item1.PayRate,
                            ////        PayRuleType = item1.PayRuleType,
                            ////        IsSelectItem = item1.IsSelectItem,
                            ////        ItemIds = item1.ItemIds,
                            ////        Option1IsCustomerOrAll = item1.Option1IsCustomerOrAll,
                            ////        Option1CustomerIds = item1.Option1CustomerIds,
                            ////        Option1ProfitMarginPer = item1.Option1ProfitMarginPer,
                            ////        Option2IsInvoiceBilledOutOn = item1.Option2IsInvoiceBilledOutOn,
                            ////        Option2IsPOorAsset = item1.Option2IsPOorAsset,
                            ////        Option2POorAsset = item1.Option2POorAsset,
                            ////        Option2IsCustomerOrAll = item1.Option2IsCustomerOrAll,
                            ////        Option2CustomerIds = item1.Option2CustomerIds,
                            ////        Option3IsCustomerRepresentative = item1.Option3IsCustomerRepresentative,
                            ////        Option3CustomerRepresentativeIds = item1.Option3CustomerRepresentativeIds,
                            ////        Option3IsInvoiceBilledOutOn = item1.Option3IsInvoiceBilledOutOn,
                            ////        Option4IsNotToExceed = item1.Option4IsNotToExceed,
                            ////        Option4Rate = item1.Option4Rate,
                            ////        Option4CommissionFrequencyId = item1.Option4CommissionFrequencyId,
                            ////        Option4PayFrequencyId = item1.Option4PayFrequencyId,
                            ////        Option4IsCustomerRepresentative = item1.Option4IsCustomerRepresentative,
                            ////        Option4CustomerRepresentativeIds = item1.Option4CustomerRepresentativeIds,
                            ////        Option5IsNotToExceed = item1.Option5IsNotToExceed,
                            ////        Option5Rate = item1.Option5Rate,
                            ////        Option5CommissionFrequencyId = item1.Option5CommissionFrequencyId,
                            ////        Option5PayFrequencyId = item1.Option5PayFrequencyId
                            ////    };
                            ////    db.UserCommissionAndBonus.Add(userCommissionAndBonus);
                            ////}
                            #endregion



                            #region User Pay Raise History - Insert
                            UserPayRaiseHistory userPayRaiseHistory = new UserPayRaiseHistory();
                            userPayRaiseHistory.Id = Guid.NewGuid();
                            userPayRaiseHistory.DateIssued = DateTime.Now;
                            userPayRaiseHistory.DateEnded = null;
                            userPayRaiseHistory.UserId = user.ID;
                            userPayRaiseHistory.RequestedUserId = request.CreatedBy;
                            userPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.Current;
                            userPayRaiseHistory.ApprovedBy = null;
                            userPayRaiseHistory.PayRate = (decimal)FinalRate; // OLD //RegularPayRate;
                            userPayRaiseHistory.RegularPayType = request.RegularPayType;
                            userPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                            db.UserPayRaiseHistory.Add(userPayRaiseHistory);
                            #endregion

                        }

                        actionForHistory = CommonString.Added;
                    }


                    // Employee Transfer Approval //
                    if (request.ID != Guid.Empty && request.AssignedToId != null && user.AssignedToId != request.AssignedToId)
                    {
                        #region Employee tansfer History

                        EmployeeTransferHistory empHistory = new EmployeeTransferHistory();
                        empHistory.AssignToId = (Guid)request.AssignedToId;
                        empHistory.UserId = user.ID;
                        empHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        empHistory.CreatedDate = DateTime.Now;
                        empHistory.CreatedBy = request.ID != Guid.Empty ? request.UpdatedBy : request.CreatedBy;
                        db.EmployeeTransferHistory.Add(empHistory);
                        db.SaveChanges();
                        #endregion

                        _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.EmployeeTransferApproval, empHistory.Id.ToString(), empHistory.Id != 0 ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, empHistory.Id == 0 ? false : true);
                    }

                    user.FirstName = request.FirstName;
                    user.LastName = request.LastName;
                    user.UserName = request.UserName;
                    user.EmailId = request.EmailId;
                    user.PhoneNumber = request.PhoneNumber;
                    //OLD
                    //if (request.IsEnable)
                    //    user.Status = (int)StatusEnum.Active;
                    //else
                    //    user.Status = (int)StatusEnum.InActive;
                    //NEW
                    user.Status = request.Status;
                    user.SupervisorId = request.SupervisorId;
                    user.IsContractor = request.IsContractor ?? "No"; //request.IsContractor==null then no else Yes
                    user.EmployeeTitleId = request.EmployeeTitleId;
                    user.AssignedToId = request.AssignedToId;
                    user.BillingRate = request.BillingRate;
                    user.BillingRateOvertime = request.BillingRateOvertime;
                    user.YardRate = request.YardRate;
                    user.PayrollRate = request.PayrollRate;
                    user.HireDate = request.HireDate;
                    user.TerminationDate = request.TerminationDate;
                    user.IsRehireable = request.IsRehireable;
                    user.Note = request.Note;
                    user.TruckAssociated = request.TruckAssociated;
                    user.BranchLocationId = request.BranchLocationId;
                    user.Address = request.Address;
                    user.CityId = request.CityId;
                    user.StateId = request.StateId;
                    user.CountyId = request.CountyId;
                    user.ZipCode = request.ZipCode;
                    user.DepartmentId = request.DepartmentId;
                    //// OLD CODE
                    ////if (request.IsDriver)
                    ////{
                    ////    user.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    ////}
                    user.IsDriver = request.IsDriver;
                    user.DateOfBirth = request.DateOfBirth;
                    user.SocialSecurityNo = request.SocialSecurityNo;
                    user.EmployeeID = request.EmployeeID;
                    user.TicketBillingAccess = request.TicketBillingAccess;
                    user.IsEnable = request.IsEnable;
                    //// NEW CODE
                    user.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    //db.SaveChanges();



                    foreach (var item in request.AssignAssetsIds)
                    {
                        var assignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == item);
                        if (assignAsset != null)
                        {
                            assignAsset.IsAssetLocation = false;
                            assignAsset.SupervisorId = user.ID;
                            db.AssignAsset.Update(assignAsset);
                        }
                    }
                    #endregion

                    #region User Third Party Credential, User Fleet Asset Mapping - Save & Update

                    if (request.ID != Guid.Empty)
                    {
                        List<UserThirdPartyCredential> oldUserThirdPartyCredentials = db.UserThirdPartyCredential.Where(p => p.UserId == user.ID).ToList();
                        if (oldUserThirdPartyCredentials != null && oldUserThirdPartyCredentials.Count > 0)
                        {
                            db.UserThirdPartyCredential.RemoveRange(oldUserThirdPartyCredentials);
                        }
                        List<UserFleetAssetMapping> oldUserFleetAssetMappings = db.UserFleetAssetMapping.Where(p => p.UserId == user.ID).ToList();
                        if (oldUserFleetAssetMappings != null && oldUserFleetAssetMappings.Count > 0)
                        {
                            db.UserFleetAssetMapping.RemoveRange(oldUserFleetAssetMappings);
                        }
                    }
                    List<UserThirdPartyCredential> userThirdPartyCredentials = request.UserThirdPartyCredentials.Select(p => new UserThirdPartyCredential
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.ID,
                        SoftwareName = p.SoftwareName,
                        SoftwareLocation = p.SoftwareLocation,
                        UserName = p.UserName,
                        Password = p.Password,
                        AccessLevel = p.AccessLevel
                    }).ToList();
                    db.UserThirdPartyCredential.AddRange(userThirdPartyCredentials);

                    List<UserFleetAssetMapping> userFleetAssetMappings = request.FleetCategoryAssignAssetIds.Select(p => new UserFleetAssetMapping
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.ID,
                        AssignAssetId = Guid.Parse(p)
                    }).ToList();
                    db.UserFleetAssetMapping.AddRange(userFleetAssetMappings);

                    #endregion

                    #region Role Mapping

                    List<UserRoleMapping> oldUserRoleMappinglist = db.UserRoleMapping.Where(p => p.UserId == user.ID).ToList();
                    if (oldUserRoleMappinglist != null && oldUserRoleMappinglist.Count > 0)
                    {
                        db.UserRoleMapping.RemoveRange(oldUserRoleMappinglist);
                    }
                    foreach (UserRoleMappingViewModel item in request.UserRoleMappings)
                    {
                        UserRoleMapping userRoleMapping = new UserRoleMapping()
                        {
                            RoleMappingId = Guid.NewGuid(),
                            UserId = user.ID,
                            RoleId = item.RoleId
                        };
                        db.UserRoleMapping.Add(userRoleMapping);
                    }

                    #endregion

                    #region Fleet Insert/Update Automatically
                    if (!string.IsNullOrEmpty(request.TruckAssociated))
                    {
                        Fleet fleet;
                        fleet = db.Fleet.FirstOrDefault(p => p.UserId == user.ID);
                        if (fleet != null) //Update
                        {
                            fleet.UpdatedBy = user.ID;
                            fleet.UpdatedDate = DateTime.Now;
                        }
                        else
                        {
                            fleet = new Fleet
                            {
                                CreatedBy = user.ID,
                                CreatedDate = DateTime.Now,
                                Status = (int)StatusEnum.Active
                            };
                            db.Fleet.Add(fleet);
                        }
                        fleet.FleetName = user.TruckAssociated;
                        fleet.UserId = user.ID;
                    }
                    #endregion

                    #region Manage History Of User
                    UserHistory userHistory = new UserHistory
                    {
                        UserHistoryId = Guid.NewGuid(),
                        UserId = user.ID,
                        EffectDate = DateTime.Now,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = string.Empty
                    };
                    db.UserHistory.Add(userHistory);
                    #endregion

                    db.SaveChanges();

                    // Employee Add/Update Approval //
                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.UserApproval, user.ID.ToString(), request.ID != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ID == Guid.Empty ? false : true);

                    bool IsSyncWithQuickbook = false;
                    string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                            bool.Parse(SyncVendor) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.SyncUserWithQuickBooks(user);
                    }
                    if (user.IsEmailVerified)
                    {
                        response.Message = $"User {CommonString.SaveMsg}";
                        transaction.Commit();
                        return response;
                    }
                    else
                    {
                        if (request.Status == (int)StatusEnum.Active && request.IsEnable)
                        {
                            string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");

                            string strValid = user.EmailId;
                            string URL = CommonMethods.Encrypt(strValid);

                            string body = $@"Hello {user.FirstName} {user.LastName},<br /><br /><b>Please click the following link to activate your account</b>" +
                                 $"<br/><a href = {webBaseUrl}/ForgotPassword/ChangePassword?token={URL}> Click here to activate your account.</a> ";

                            string subject = "Set Password";

                            if (_emailHelper.SendEmail(user.EmailId, subject, body, "Rogue Energy Service"))
                            {
                                //response.Message = $"User {CommonString.SaveMsg}Mail is Sended to User's Registered Email Id for setting Password.";
                                response.Message = $"User {CommonString.SaveMsg} An email has been sent to User's registered email address for setting password.";
                                response.Data = URL;
                                transaction.Commit();
                                return response;
                            }
                            else
                            {
                                response.Code = (int)HttpStatusCode.Forbidden;
                                response.Message = "Mail Sending failed.";
                                return response;
                            }
                        }
                        else
                        {
                            response.Message = $"User {CommonString.SaveMsg}.";
                            transaction.Commit();
                            return response;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"UserRepo SaveUser - {ex}");
                    transaction.Rollback();
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"User {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo SaveUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"User {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel CreateOrUpdate(UserViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    #region User & UserCertificateMapping

                    User user;
                    string actionForHistory = "";
                    if (request.ID != Guid.Empty)//Update
                    {
                        user = db.Users.FirstOrDefault(p => p.ID == request.ID);
                        user.UpdatedBy = request.UpdatedBy;
                        user.UpdatedDate = request.UpdatedDate;
                        db.Entry(user).State = EntityState.Modified;
                        actionForHistory = CommonString.Edited;
                    }
                    else//Insert
                    {
                        user = new User
                        {
                            ID = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                            //user.Password = CommonMethods.Encrypt(request.Password); //Old Code
                            Password = null, // New Code
                            IsEmailVerified = false
                        };
                        db.Users.Add(user);
                        actionForHistory = CommonString.Added;
                    }

                    user.FirstName = request.FirstName;
                    user.LastName = request.LastName;
                    user.UserName = request.UserName;
                    user.EmailId = request.EmailId;
                    user.PhoneNumber = request.PhoneNumber;
                    user.IsEnable = request.IsEnable;
                    if (request.IsEnable)
                    {
                        user.Status = (int)StatusEnum.Active;
                    }
                    user.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    #endregion

                    #region User Third Party Credential, User Fleet Asset Mapping - Save & Update

                    if (request.ID != Guid.Empty)
                    {
                        List<UserThirdPartyCredential> oldUserThirdPartyCredentials = db.UserThirdPartyCredential.Where(p => p.UserId == user.ID).ToList();
                        if (oldUserThirdPartyCredentials != null && oldUserThirdPartyCredentials.Count > 0)
                        {
                            db.UserThirdPartyCredential.RemoveRange(oldUserThirdPartyCredentials);
                        }
                        List<UserFleetAssetMapping> oldUserFleetAssetMappings = db.UserFleetAssetMapping.Where(p => p.UserId == user.ID).ToList();
                        if (oldUserFleetAssetMappings != null && oldUserFleetAssetMappings.Count > 0)
                        {
                            db.UserFleetAssetMapping.RemoveRange(oldUserFleetAssetMappings);
                        }
                    }
                    List<UserThirdPartyCredential> userThirdPartyCredentials = request.UserThirdPartyCredentials.Select(p => new UserThirdPartyCredential
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.ID,
                        SoftwareName = p.SoftwareName,
                        SoftwareLocation = p.SoftwareLocation,
                        UserName = p.UserName,
                        Password = p.Password,
                        AccessLevel = p.AccessLevel
                    }).ToList();
                    db.UserThirdPartyCredential.AddRange(userThirdPartyCredentials);
                    #endregion

                    #region Role Mapping

                    List<UserRoleMapping> oldUserRoleMappinglist = db.UserRoleMapping.Where(p => p.UserId == user.ID).ToList();
                    if (oldUserRoleMappinglist != null && oldUserRoleMappinglist.Count > 0)
                    {
                        db.UserRoleMapping.RemoveRange(oldUserRoleMappinglist);
                    }
                    foreach (UserRoleMappingViewModel item in request.UserRoleMappings)
                    {
                        UserRoleMapping userRoleMapping = new UserRoleMapping()
                        {
                            RoleMappingId = Guid.NewGuid(),
                            UserId = user.ID,
                            RoleId = item.RoleId
                        };
                        db.UserRoleMapping.Add(userRoleMapping);
                    }
                    #endregion

                    #region Manage History Of User
                    UserHistory userHistory = new UserHistory
                    {
                        UserHistoryId = Guid.NewGuid(),
                        UserId = user.ID,
                        EffectDate = DateTime.Now,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = string.Empty
                    };
                    db.UserHistory.Add(userHistory);
                    #endregion

                    db.SaveChanges();

                    // Employee Add/Update Approval //
                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.UserApproval, user.ID.ToString(), request.ID != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ID == Guid.Empty ? false : true);

                    //bool IsSyncWithQuickbook = false;
                    //string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value;
                    //IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                    //                        bool.Parse(SyncVendor) : false;
                    //if (IsSyncWithQuickbook)
                    //{
                    //    _quickbookRepository.SyncUserWithQuickBooks(user);
                    //}
                    if (user.IsEmailVerified)
                    {
                        response.Message = $"User {CommonString.SaveMsg}";
                        transaction.Commit();
                        return response;
                    }
                    else
                    {
                        if (request.Status == (int)StatusEnum.Active && request.IsEnable)
                        {
                            string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");

                            string strValid = user.EmailId;
                            string URL = CommonMethods.Encrypt(strValid);

                            string body = $@"Hello {user.FirstName} {user.LastName},<br /><br /><b>Please click the following link to activate your account</b>" +
                                 $"<br/><a href = {webBaseUrl}/ForgotPassword/ChangePassword?token={URL}> Click here to activate your account.</a> ";

                            string subject = "Set Password";

                            if (_emailHelper.SendEmail(user.EmailId, subject, body, "Rogue Energy Service"))
                            {
                                //response.Message = $"User {CommonString.SaveMsg}Mail is Sended to User's Registered Email Id for setting Password.";
                                response.Message = $"User {CommonString.SaveMsg} An email has been sent to User's registered email address for setting password.";
                                response.Data = URL;
                                transaction.Commit();
                                return response;
                            }
                            else
                            {
                                response.Code = (int)HttpStatusCode.Forbidden;
                                response.Message = "Mail Sending failed.";
                                return response;
                            }
                        }
                        else
                        {
                            response.Message = $"User {CommonString.SaveMsg}.";
                            transaction.Commit();
                            return response;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"UserRepo SaveUser - {ex}");
                    transaction.Rollback();
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"User {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo CreateOrUpdate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"User {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteUser(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                User user = db.Users.FirstOrDefault(p => p.ID.ToString() == Id);
                if (user != null)
                {
                    user.Status = (int)StatusEnum.Deleted;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    bool IsSyncWithQuickbook = false;
                    string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                                            bool.Parse(SyncVendor) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookEmployee(user.QuickBookId);
                    }
                    response.Message = $"User {CommonString.DeleteMsg}";
                    response.Data = user.ID;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo DeleteUser - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        /// <summary>
        /// Authenticates a user asynchronously (async implementation).
        /// Uses tracked entity pattern for optimal EF Core performance.
        /// </summary>
        public async Task<ApiResponseModel> LoginAsync(SignInViewModel request, CancellationToken ct = default)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                string encryptedPassword = CommonMethods.Encrypt(request.Password);

                // CRITICAL DEBUG: Output password hash comparison to console
                Console.WriteLine($"[PASSWORD DEBUG] Input: '{request.Password}'");
                Console.WriteLine($"[PASSWORD DEBUG] Encrypted (generated): '{encryptedPassword}'");
                Console.WriteLine($"[PASSWORD DEBUG] Expected (database): 'VGVzdDEyM215U2VjcmV0a2V5QDEyMw=='");
                Console.WriteLine($"[PASSWORD DEBUG] Match: {encryptedPassword == "VGVzdDEyM215U2VjcmV0a2V5QDEyMw=="}");

                // FIX 2 (HIGH): Add diagnostic logging for login attempts
                _logger.LogInformation("LoginAsync attempt for email: {Email}, encrypted password length: {PasswordLength}",
                    request.EmailId, encryptedPassword?.Length ?? 0);

                if (request == null || string.IsNullOrEmpty(encryptedPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    _logger.LogWarning("LoginAsync failed: Invalid input values (null request or empty password)");
                    return response;
                }
                if (string.IsNullOrEmpty(request.EmailId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please provide EmailId Or UserName.";
                    _logger.LogWarning("LoginAsync failed: No email provided");
                    return response;
                }

                // FIX 3 (MEDIUM): Add email trimming to prevent whitespace issues
                var normalizedEmail = request.EmailId.Trim().ToLower();

                // CRITICAL DEBUG: Test each WHERE clause condition separately
                Console.WriteLine($"[WHERE DEBUG] Normalized email: '{normalizedEmail}'");
                Console.WriteLine($"[WHERE DEBUG] Encrypted password: '{encryptedPassword}'");

                // Step 1: Find user by email ONLY
                // SQL Server collation SQL_Latin1_General_CP1_CI_AS is case-insensitive
                // So direct comparison works without ToLower()
                User userByEmail = null;
                try
                {
                    Console.WriteLine($"[WHERE DEBUG] Attempting query...");
                    userByEmail = await db.Users
                        .Where(u => u.EmailId.Trim() == request.EmailId.Trim())
                        .FirstOrDefaultAsync(ct);
                    Console.WriteLine($"[WHERE DEBUG] Step 1 - User by email: {(userByEmail != null ? "FOUND" : "NOT FOUND")}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WHERE DEBUG] EXCEPTION: {ex.Message}");
                    Console.WriteLine($"[WHERE DEBUG] Stack trace: {ex.StackTrace}");
                }

                if (userByEmail != null)
                {
                    Console.WriteLine($"[WHERE DEBUG] User IsEnable: {userByEmail.IsEnable}");
                    Console.WriteLine($"[WHERE DEBUG] User Status: {userByEmail.Status} (Active={( int)StatusEnum.Active})");
                    Console.WriteLine($"[WHERE DEBUG] User Password (DB): '{userByEmail.Password}'");
                    Console.WriteLine($"[WHERE DEBUG] Password match: {userByEmail.Password == encryptedPassword}");
                }

                // FIX 1 (CRITICAL): SQL Server collation SQL_Latin1_General_CP1_CI_AS is case-insensitive
                // Direct comparison works without ToLower() since collation handles case-insensitivity
                // This avoids EF Core 6.x translation issues with nested LOWER(LTRIM(RTRIM()))
                User user = await db.Users
                    .Where(u => u.EmailId.Trim() == request.EmailId.Trim()
                             && u.Password == encryptedPassword
                             && u.IsEnable
                             && u.Status == (int)StatusEnum.Active)
                    .FirstOrDefaultAsync(ct);

                // FIX 2 (HIGH): Log when user is found or not found
                if (user == null)
                {
                    _logger.LogWarning("LoginAsync failed: User not found for email: {Email}", normalizedEmail);
                }
                else
                {
                    _logger.LogInformation("LoginAsync successful: User found for email: {Email}, UserID: {UserId}", normalizedEmail, user.ID);
                }

                if (user != null)
                {
                    #region Here Update last login time rem.
                    UserLoginHistory userLoginHistory = new UserLoginHistory
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = DateTime.Now,
                        Email = user.EmailId,
                        IsAuthenticationSuceessful = true,
                        IPAddress = request.IPAddress
                    };
                    db.UserLoginHistory.Add(userLoginHistory);

                    // Update LastLoginTime on tracked entity
                    user.LastLoginTime = DateTime.Now;
                    await db.SaveChangesAsync(ct);

                    #endregion

                    user.ProfilePhoto = user.ProfilePhoto == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto);

                    ////string companylogourl = db.Company.FirstOrDefault()?.LogoImageUrl;
                    ////string companyFullUrl = companylogourl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(companylogourl, ImageTypeEnum.CompanyProfileLogo);
                    string appconfiglogourl = (await db.ApplicationConfiguration.FirstOrDefaultAsync(ct))?.LogoUrl;
                    string appconfigFullUrl = appconfiglogourl == null ? "/images/NoImage103x52.png" : $"{_configuration.GetSection("BaseAPIURL").Value}{doc.GetImageURL(appconfiglogourl, ImageTypeEnum.ApplicationconfigurationLogo)}";

                    var apthemecolor = await db.ApplicationConfiguration.FirstOrDefaultAsync(ct);

                    _logger.LogInformation("[DEBUGGER:] ApplicationConfiguration loaded: {IsNull}", apthemecolor == null ? "NULL" : "NOT NULL");

                    if (apthemecolor == null)
                    {
                        _logger.LogError("[DEBUGGER:] CRITICAL - ApplicationConfiguration table is empty. Cannot complete login.");
                        response.Code = (int)HttpStatusCode.InternalServerError;
                        response.Message = "System configuration missing. Please contact your administrator.";
                        return response;
                    }

                    AppConfigThemeColorModel actcm = new AppConfigThemeColorModel();

                    actcm.HeaderColor = apthemecolor.HeaderColor;
                    actcm.HeaderIconColor = apthemecolor.HeaderIconColor;
                    actcm.MenuLinkColor = apthemecolor.MenuLinkColor;
                    actcm.MenuButtonColor = apthemecolor.MenuLinkColor;
                    actcm.MenuFontColor = apthemecolor.MenuFontColor;
                    actcm.ButtonFontColor = apthemecolor.ButtonFontColor;
                    actcm.NavigationLink = apthemecolor.NavigationLink;
                    actcm.ActionIconGrid = apthemecolor.ActionIconGrid;
                    actcm.MenuButtonColor = apthemecolor.MenuButtonColor;
                    actcm.PrimaryButtonColor = apthemecolor.PrimaryButtonColor;
                    actcm.PrimaryButtonHover = apthemecolor.PrimaryButtonHover;
                    actcm.SideMenuBackgroundColor = apthemecolor.SideMenuBackgroundColor;

                    UserModel userModel = new UserModel
                    {
                        ID = user.ID,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        EmailId = user.EmailId.ToLower(),
                        ProfilePhoto = user.ProfilePhoto,
                        LastLoginTime = user.LastLoginTime,
                        userRoles = await (from ua in db.UserRoleMapping
                                     join r in db.Role on ua.RoleId equals r.RoleId
                                     where r.Status == (int)StatusEnum.Active
                                     where ua.UserId == user.ID
                                     select r.RoleName).ToListAsync(ct),
                        AppConfigLogo = appconfigFullUrl,
                        AppConfigThemeColor = actcm
                    };

                    #region Menu RolePermissions Assigning

                    var userRoleMapping = await (from urm in db.UserRoleMapping
                                           join r in db.Role on urm.RoleId equals r.RoleId
                                           where r.Status == (int)StatusEnum.Active
                                           where urm.UserId == user.ID
                                           select new UserRoleMapingRoleIds
                                           {
                                               RoleId = urm.RoleId
                                           }).ToListAsync(ct);
                    if (userRoleMapping != null && userRoleMapping.Count > 0)
                    {
                        var roleIds = userRoleMapping.Select(p => p.RoleId).ToList();
                        List<MenuItemPermissions> rolePermissions = await (from rpm in db.RolePermission
                                                                     join mi in db.MenuItem on rpm.MenuItemId equals mi.MenuItemId
                                                                     join mia in db.MenuItemAction on rpm.MenuItemActionId equals mia.MenuItemActionId
                                                                     join a in db.MenuItem on mi.ParentID equals a.MenuItemId into aa
                                                                     from pmi in aa.DefaultIfEmpty()
                                                                     where roleIds.Contains(rpm.RoleId)
                                                                     select new MenuItemPermissions
                                                                     {
                                                                         RoleId = rpm.RoleId,
                                                                         MenuItemActionName = mia.ActionName,
                                                                         MenuItemName = mi.MenuItemName,
                                                                         MenuItemView = mi.MenuItemView,
                                                                         MenuItemID = rpm.MenuItemId,
                                                                         MenuItemController = mi.MenuItemController,
                                                                         MenuItemActionId = rpm.MenuItemActionId,
                                                                         IsAccess = rpm.IsAccess,
                                                                         SortOrder = mi.SortOrder,
                                                                         ParentID = mi.ParentID,
                                                                         ParentMenuName = pmi.MenuItemName
                                                                     }).ToListAsync(ct);
                        if (rolePermissions != null && rolePermissions.Count > 0)
                        {
                            userModel.MenuPermissions = rolePermissions;
                        }
                    }

                    #endregion

                    response.Message = "Login Successfully";
                    response.Data = userModel;
                }
                else
                {
                    UserLoginHistory userLoginHistory = new UserLoginHistory
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = DateTime.Now,
                        Email = request.EmailId,
                        IsAuthenticationSuceessful = false,
                        IPAddress = request.IPAddress
                    };
                    db.UserLoginHistory.Add(userLoginHistory);
                    await db.SaveChangesAsync(ct);
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Email or Password is Wrong.";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserRepo LoginAsync - {ex}");
            }
            return response;
        }

        /// <summary>
        /// Synchronous wrapper for backward compatibility.
        /// TODO: Remove this method once all callers are converted to async.
        /// </summary>
        public ApiResponseModel Login(SignInViewModel request)
        {
            // Temporary sync wrapper - calls async method
            return LoginAsync(request).GetAwaiter().GetResult();
        }

        // Original Login implementation preserved below for reference during migration
        // TODO: Remove once LoginAsync is fully tested and deployed
        private ApiResponseModel Login_Original(SignInViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                string encryptedPassword = CommonMethods.Encrypt(request.Password);

                // FIX 2 (HIGH): Add diagnostic logging for login attempts
                _logger.LogInformation("Login attempt for email: {Email}, encrypted password length: {PasswordLength}",
                    request.EmailId, encryptedPassword?.Length ?? 0);

                if (request == null || string.IsNullOrEmpty(encryptedPassword))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    _logger.LogWarning("Login failed: Invalid input values (null request or empty password)");
                    return response;
                }
                if (string.IsNullOrEmpty(request.EmailId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please provide EmailId Or UserName.";
                    _logger.LogWarning("Login failed: No email provided");
                    return response;
                }

                // FIX 3 (MEDIUM): Add email trimming to prevent whitespace issues
                var normalizedEmail = request.EmailId.Trim().ToLower();

                User user = (from u in db.Users
                             where (u.EmailId.Trim().ToLower() == normalizedEmail /*|| u.UserName == request.EmailId*/)
                             && u.Password == encryptedPassword && u.IsEnable == true && u.Status == (int)StatusEnum.Active
                             select new User()
                             {
                                 ID = u.ID,
                                 FirstName = u.FirstName,
                                 LastName = u.LastName,
                                 UserName = u.UserName,
                                 EmailId = u.EmailId.ToLower(),
                                 Password = u.Password,
                                 PhoneNumber = u.PhoneNumber,
                                 SupervisorId = u.SupervisorId,
                                 Status = u.Status,
                                 IsContractor = u.IsContractor,
                                 EmployeeTitleId = u.EmployeeTitleId,
                                 BillingRate = u.BillingRate,
                                 BillingRateOvertime = u.BillingRateOvertime,
                                 AssignedToId = u.AssignedToId,
                                 YardRate = u.YardRate,
                                 PayrollRate = u.PayrollRate,
                                 HireDate = u.HireDate,
                                 TerminationDate = u.TerminationDate,
                                 IsRehireable = u.IsRehireable,
                                 Note = u.Note,
                                 TruckAssociated = u.TruckAssociated,
                                 BranchLocationId = u.BranchLocationId,
                                 Address = u.Address,
                                 StateId = u.StateId,
                                 CountyId = u.CountyId,
                                 CityId = u.CityId,
                                 ZipCode = u.ZipCode,
                                 LastLoginTime = u.LastLoginTime,
                                 Location = u.Location,
                                 DepartmentId = u.DepartmentId,
                                 CreatedBy = u.CreatedBy,
                                 CreatedDate = u.CreatedDate,
                                 UpdatedBy = u.UpdatedBy,
                                 UpdatedDate = u.UpdatedDate,
                                 IsDriver = u.IsDriver,
                                 ApprovedStatus = u.ApprovedStatus,
                                 ApprovedBy = u.ApprovedBy,
                                 RejectReason = u.RejectReason,
                                 IsEmailVerified = u.IsEmailVerified,
                                 DateOfBirth = u.DateOfBirth,
                                 SocialSecurityNo = u.SocialSecurityNo,
                                 EmployeeID = u.EmployeeID,
                                 TicketBillingAccess = u.TicketBillingAccess,
                                 IsEnable = u.IsEnable,
                                 ProfilePhoto = u.ProfilePhoto,
                             }).FirstOrDefault();

                // FIX 2 (HIGH): Log when user is found or not found
                if (user == null)
                {
                    _logger.LogWarning("Login failed: User not found for email: {Email}", normalizedEmail);
                }
                else
                {
                    _logger.LogInformation("Login successful: User found for email: {Email}, UserID: {UserId}", normalizedEmail, user.ID);
                }

                if (user != null)
                {
                    #region Here Update last login time rem.
                    UserLoginHistory userLoginHistory = new UserLoginHistory
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = DateTime.Now,
                        Email = user.EmailId,
                        IsAuthenticationSuceessful = true,
                        IPAddress = request.IPAddress
                    };
                    db.UserLoginHistory.Add(userLoginHistory);

                    user.LastLoginTime = DateTime.Now;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();

                    #endregion

                    user.ProfilePhoto = user.ProfilePhoto == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto);

                    ////string companylogourl = db.Company.FirstOrDefault()?.LogoImageUrl;
                    ////string companyFullUrl = companylogourl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(companylogourl, ImageTypeEnum.CompanyProfileLogo);
                    string appconfiglogourl = db.ApplicationConfiguration.FirstOrDefault()?.LogoUrl;
                    string appconfigFullUrl = appconfiglogourl == null ? "/images/NoImage103x52.png" : $"{_configuration.GetSection("BaseAPIURL").Value}{doc.GetImageURL(appconfiglogourl, ImageTypeEnum.ApplicationconfigurationLogo)}";

                    var apthemecolor = db.ApplicationConfiguration.FirstOrDefault();

                    AppConfigThemeColorModel actcm = new AppConfigThemeColorModel();

                    actcm.HeaderColor = apthemecolor.HeaderColor;
                    actcm.HeaderIconColor = apthemecolor.HeaderIconColor;
                    actcm.MenuLinkColor = apthemecolor.MenuLinkColor;
                    actcm.MenuButtonColor = apthemecolor.MenuLinkColor;
                    actcm.MenuFontColor = apthemecolor.MenuFontColor;
                    actcm.ButtonFontColor = apthemecolor.ButtonFontColor;
                    actcm.NavigationLink = apthemecolor.NavigationLink;
                    actcm.ActionIconGrid = apthemecolor.ActionIconGrid;
                    actcm.MenuButtonColor = apthemecolor.MenuButtonColor;
                    actcm.PrimaryButtonColor = apthemecolor.PrimaryButtonColor;
                    actcm.PrimaryButtonHover = apthemecolor.PrimaryButtonHover;
                    actcm.SideMenuBackgroundColor = apthemecolor.SideMenuBackgroundColor;

                    UserModel userModel = new UserModel
                    {
                        ID = user.ID,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        EmailId = user.EmailId.ToLower(),
                        ProfilePhoto = user.ProfilePhoto,
                        LastLoginTime = user.LastLoginTime,
                        userRoles = (from ua in db.UserRoleMapping
                                     join r in db.Role on ua.RoleId equals r.RoleId
                                     where r.Status == (int)StatusEnum.Active
                                     where ua.UserId == user.ID
                                     select r.RoleName).ToList(),
                        AppConfigLogo = appconfigFullUrl,
                        AppConfigThemeColor = actcm
                    };

                    #region Menu RolePermissions Assigning

                    var userRoleMapping = (from urm in db.UserRoleMapping
                                           join r in db.Role on urm.RoleId equals r.RoleId
                                           where r.Status == (int)StatusEnum.Active
                                           where urm.UserId == user.ID
                                           select new UserRoleMapingRoleIds
                                           {
                                               RoleId = urm.RoleId
                                           }).ToList();
                    if (userRoleMapping != null && userRoleMapping.Count > 0)
                    {
                        var roleIds = userRoleMapping.Select(p => p.RoleId).ToList();
                        List<MenuItemPermissions> rolePermissions = (from rpm in db.RolePermission
                                                                     join mi in db.MenuItem on rpm.MenuItemId equals mi.MenuItemId
                                                                     join mia in db.MenuItemAction on rpm.MenuItemActionId equals mia.MenuItemActionId
                                                                     join a in db.MenuItem on mi.ParentID equals a.MenuItemId into aa
                                                                     from pmi in aa.DefaultIfEmpty()
                                                                     where roleIds.Contains(rpm.RoleId)
                                                                     select new MenuItemPermissions
                                                                     {
                                                                         RoleId = rpm.RoleId,
                                                                         MenuItemActionName = mia.ActionName,
                                                                         MenuItemName = mi.MenuItemName,
                                                                         MenuItemView = mi.MenuItemView,
                                                                         MenuItemID = rpm.MenuItemId,
                                                                         MenuItemController = mi.MenuItemController,
                                                                         MenuItemActionId = rpm.MenuItemActionId,
                                                                         IsAccess = rpm.IsAccess,
                                                                         SortOrder = mi.SortOrder,
                                                                         ParentID = mi.ParentID,
                                                                         ParentMenuName = pmi.MenuItemName
                                                                     }).ToList();
                        if (rolePermissions != null && rolePermissions.Count > 0)
                        {
                            userModel.MenuPermissions = rolePermissions;
                        }
                    }

                    #endregion

                    response.Message = "Login Successfully";
                    response.Data = userModel;
                }
                else
                {
                    UserLoginHistory userLoginHistory = new UserLoginHistory
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = DateTime.Now,
                        Email = request.EmailId,
                        IsAuthenticationSuceessful = false,
                        IPAddress = request.IPAddress
                    };
                    db.UserLoginHistory.Add(userLoginHistory);
                    db.SaveChanges();
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Email or Password is Wrong.";
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserRepo Login - {ex}");
            }
            return response;
        }

        public UserModel Add(Guid currentUserId, long branchId)
        {
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                List<SelectListItem> employeeTypeList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Contracted", Value = "Yes" },
                    new SelectListItem{ Text="Non-Contracted", Value = "No" },
                };
                UserModel userModel = new UserModel();
                userModel.Roles = (from r in db.Role
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.RoleName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.RoleName,
                                       Value = r.RoleId.ToString(),
                                   }).ToList();

                userModel.ListOfState = (from r in db.StateMaster
                                         where r.Status == (int)StatusEnum.Active
                                         orderby r.StateName ascending
                                         select new SelectListItem()
                                         {
                                             Text = r.StateName,
                                             Value = r.StateId.ToString(),
                                         }).ToList();
                userModel.ListOfStatus = (from r in db.Status
                                          where r.Description != "Deleted"
                                          orderby r.Description ascending
                                          select new SelectListItem()
                                          {
                                              Text = r.Description,
                                              Value = r.StatusID.ToString(),
                                          }).ToList();
                userModel.ListOfEmployeeTitles = (from r in db.EmployeeTitle
                                                  where r.Status == (int)StatusEnum.Active
                                                  orderby r.EmployeeTitleName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = r.EmployeeTitleName,
                                                      Value = r.EmployeeTitleId.ToString(),
                                                  }).ToList();
                //userModel.ListOfAssignedTo = (from u in db.Users
                //                              join ur in db.UserRoleMapping on u.ID equals ur.UserId
                //                              join r in db.Role on ur.RoleId equals r.RoleId
                //                              where r.Status == (int)StatusEnum.Active
                //                              where u.Status == (int)StatusEnum.Active
                //                              && r.RoleName == "Employee"
                //                              && u.ID != currentUserId
                //                              orderby u.FirstName + ' ' + u.LastName ascending
                //                              select new SelectListItem()
                //                              {
                //                                  Text = u.FirstName + ' ' + u.LastName,
                //                                  Value = u.ID.ToString(),
                //                              }).ToList();
                //userModel.ListOfSupervisor = (from u in db.Users
                //                              join ur in db.UserRoleMapping on u.ID equals ur.UserId
                //                              join r in db.Role on ur.RoleId equals r.RoleId
                //                              where r.Status == (int)StatusEnum.Active
                //                              where u.Status == (int)StatusEnum.Active
                //                              && r.RoleName == "Employee"
                //                              orderby u.FirstName + ' ' + u.LastName ascending
                //                              select new SelectListItem()
                //                              {
                //                                  Text = u.FirstName + ' ' + u.LastName,
                //                                  Value = u.ID.ToString(),
                //                              }).ToList();
                userModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                  where bl.Status == (int)StatusEnum.Active
                                                  orderby bl.BranchLocationName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = bl.BranchLocationName,
                                                      Value = bl.BranchId.ToString(),
                                                  }).ToList();
                //userModel.ListOfDepartment = (from dpt in db.Department
                //                              where dpt.Status == (int)StatusEnum.Active
                //                              orderby dpt.DepartmentName ascending
                //                              select new SelectListItem()
                //                              {
                //                                  Text = dpt.DepartmentName,
                //                                  Value = dpt.DepartmentId.ToString(),
                //                              }).ToList();
                userModel.PayScheduleTypes = (from dpt in db.PaySchedule
                                              where dpt.Status == (int)StatusEnum.Active
                                              orderby dpt.PayScheduleName ascending
                                              select new SelectListItem()
                                              {
                                                  Text = dpt.PayScheduleName,
                                                  Value = dpt.PayScheduleId.ToString(),
                                              }).ToList();
                userModel.ListOfBranchEmployees = (from e in db.Employee
                                                   where e.Status == (int)StatusEnum.Active
                                                   orderby e.FirstName + " " + e.LastName
                                                   select new SelectListItem
                                                   {
                                                       Text = e.FirstName + " " + e.LastName,
                                                       Value = e.ID.ToString()
                                                   }).ToList();
                userModel.PayScheduleId = db.PaySchedule.FirstOrDefault(p => p.IsDefaultPaySchedule && p.Status == (int)StatusEnum.Active).PayScheduleId;
                userModel.ListOfEmployeeType = employeeTypeList;
                userModel.ListOfTicketBillingAccess = yesNoList;

                #region Old code
                //userModel.ListOfFleetAsset = (from ast in db.AssignAsset
                //                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                              join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                //                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                              from ac in aa.DefaultIfEmpty()
                //                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                //                              && ast.AssetEventAndStatusId == 0
                //                              && ast.IsDeleted == false
                //                              && ic.Status == (int)StatusEnum.Active
                //                              && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                              select new SelectListItem()
                //                              {
                //                                  Text = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                //                                  Value = ast.Id.ToString()
                //                              }).ToList();
                #endregion

                #region New Code
                userModel.ListOfFleetAsset = (from ast in db.AssignAsset
                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                              join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                              from po in bb.DefaultIfEmpty()
                                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                              from ac in aa.DefaultIfEmpty()
                                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                              && ast.AssetEventAndStatusId == 0
                                              && ast.IsDeleted == false
                                              && ic.Status == (int)StatusEnum.Active
                                              && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              select new SelectListItem()
                                              {
                                                  Text = po.PurchaseOrderNo == null ? ast.AssignAssetNo + '-' + ic.ItemDescription : po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                  Value = ast.Id.ToString()
                                              }).ToList();
                #endregion

                userModel.ListOfItem = (from r in db.ItemCode
                                        where r.Status == (int)StatusEnum.Active && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                        orderby r.ItemDescription ascending
                                        select new SelectListItem()
                                        {
                                            Text = r.ItemCodeName,
                                            Value = r.ItemCodeId.ToString(),
                                        }).ToList();
                userModel.ListOfCustomer = (from r in db.Customer
                                            where r.Status == (int)StatusEnum.Active
                                            orderby r.CustomerName ascending
                                            select new SelectListItem()
                                            {
                                                Text = r.CustomerName,
                                                Value = r.CustomerId.ToString(),
                                            }).ToList();
                userModel.BranchName = db.BranchLocation.Where(c => c.BranchId == branchId).Select(c => c.BranchLocationName).FirstOrDefault();
                return userModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo Add - {ex}");
                return null;
            }
        }

        public UserViewModel AddUser()
        {
            try
            {
                UserViewModel userModel = new UserViewModel();
                userModel.Roles = (from r in db.Role
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.RoleName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.RoleName,
                                       Value = r.RoleId.ToString(),
                                   }).ToList();
                userModel.IsEnable = true;
                return userModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo Add - {ex}");
                return null;
            }
        }

        public UserModel FillBranchMappingData(Guid currentUserId, long branchLocationId)
        {
            try
            {
                UserModel userViewModel = new UserModel();
                userViewModel.ListOfSupervisor = (from u in db.Users
                                                  join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where r.Status == (int)StatusEnum.Active
                                                  where u.Status == (int)StatusEnum.Active
                                                  && r.RoleName == "Employee" && u.BranchLocationId == branchLocationId
                                                  orderby u.FirstName + ' ' + u.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = u.FirstName + ' ' + u.LastName,
                                                      Value = u.ID.ToString(),
                                                  }).ToList();
                userViewModel.ListOfAssignedTo = (from u in db.Users
                                                  join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                  join r in db.Role on ur.RoleId equals r.RoleId
                                                  where r.Status == (int)StatusEnum.Active
                                                  where u.Status == (int)StatusEnum.Active
                                                  && r.RoleName == "Employee" && u.ID != currentUserId && u.BranchLocationId == branchLocationId
                                                  orderby u.FirstName + ' ' + u.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = u.FirstName + ' ' + u.LastName,
                                                      Value = u.ID.ToString(),
                                                  }).ToList();
                //userViewModel.ListOfDepartment = (from dpt in db.Department
                //                                  where dpt.Status == (int)StatusEnum.Active && dpt.BranchLocationId == branchLocationId
                //                                  orderby dpt.DepartmentName ascending
                //                                  select new SelectListItem()
                //                                  {
                //                                      Text = dpt.DepartmentName,
                //                                      Value = dpt.DepartmentId.ToString(),
                //                                  }).ToList();

                userViewModel.ListOfDepartment = db.Department
                    .Where(dpt => dpt.Status == (int)StatusEnum.Active)
                    .AsEnumerable()
                    .Where(dpt =>
                        !string.IsNullOrWhiteSpace(dpt.BranchLocationIds) &&
                        dpt.BranchLocationIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => long.TryParse(id, out var val) ? val : 0)
                            .Contains(branchLocationId)
                    )
                    .OrderBy(dpt => dpt.DepartmentName)
                    .Select(dpt => new SelectListItem
                    {
                        Text = dpt.DepartmentName,
                        Value = dpt.DepartmentId.ToString()
                    })
                    .ToList();
                return userViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo FillBranchMappingData - {ex}");
                return null;
            }
        }

        public bool IsDuplicateRecord(string emailId, string UserName, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.Users.Any(p => (p.EmailId.ToLower() == emailId.ToLower() /*|| p.UserName == UserName*/) && p.ID != Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Users.Any(p => (p.EmailId.ToLower() == emailId.ToLower() /*|| p.UserName == UserName*/) && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo IsDuplicateEmailId - {ex}");
                return false;
            }
        }

        public List<SelectListItem> FillRolesForListing()
        {
            try
            {
                return (from r in db.Role
                        where r.Status != (int)StatusEnum.Deleted
                        orderby r.RoleName ascending
                        select new SelectListItem()
                        {
                            Text = r.RoleName,
                            Value = r.RoleId.ToString(),
                        }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo FillRolesForListing - {ex}");
                return null;
            }
        }

        public ApiResponseModel ChangePassword(ChangePasswordViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                User userCheckValidPassword = db.Users.FirstOrDefault(p => p.ID == currentUserId && p.Password == CommonMethods.Encrypt(request.OldPassword));
                if (userCheckValidPassword == null)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Old Password entered is incorrect.Please enter valid Old Password.";

                    return response;
                }
                User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ID == currentUserId);
                if (user != null)
                {
                    user.Password = CommonMethods.Encrypt(request.NewPassword);
                    user.UpdatedBy = user.ID;
                    user.UpdatedDate = DateTime.Now;
                    user.Status = (int)StatusEnum.Active;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Data = user.ID;
                    response.Message = $"Change Password Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ChangePassWord - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred during Changing Password.";
            }
            return response;
        }

        //For SuperAdmin Use
        public ApiResponseModel ResetUserPassword(ResetUserPasswordViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.ID == request.UserId);
                if (user != null)
                {
                    user.Password = CommonMethods.Encrypt(request.NewPassword);
                    user.UpdatedBy = user.ID;
                    user.UpdatedDate = DateTime.Now;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Data = user.ID;
                    response.Message = $"User {user.FirstName + ' ' + user.LastName} Password changed successfully.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ResetPassword.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";

                    //var approved = "Your password has been reset. your new password is <b>" + request.NewPassword + "</b> .";
                    body = Regex.Replace(readdata, "@PASSWORD", request.NewPassword);

                    string subject = "Change Password";

                    BackgroundJob.Enqueue(() => SendEmail(user.EmailId, subject, body, "Rogue Energy Service"));
                    //SendEmail(user.EmailId, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ChangePassWord - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Error occurred during Changing Password.";
            }
            return response;
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    try
                    {

                        User po = db.Users.FirstOrDefault(p => p.ID == itemId);

                        ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                        arvm.Id = itemId;
                        arvm.ApprovedStatus = request.ApprovedStatus;
                        arvm.RejectReason = request.RejectReason;
                        arvm.NewId = request.NewId;

                        response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.UserApproval, true);

                        JTApprovedModel jtmv = new JTApprovedModel();
                        jtmv.Id = itemId;
                        jtmv.Name = po.FirstName + " " + po.LastName;
                        jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                        jtmv.Code = response.Code;
                        jtmv.Message = response.Message;

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                    catch (Exception e)
                    {

                        throw;
                    }
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                #region Old code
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
                ////User user = db.Users.FirstOrDefault(p => p.ID == request.Id);
                ////if (user != null)
                ////{
                ////    user.ApprovedStatus = request.ApprovedStatus;
                ////    user.ApprovedBy = userRequiredInfo.FullName;
                ////    user.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    db.Entry(user).State = EntityState.Modified;

                ////    #region Manage History Table - Inserting Record

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    UserHistory userHistory = new UserHistory()
                ////    {
                ////        UserHistoryId = Guid.NewGuid(),
                ////        UserId = user.ID,
                ////        EffectDate = DateTime.Now,
                ////        Action = approvedStatusText,
                ////        ChangesMadeBy = userRequiredInfo.FullName,
                ////        Notes = string.Empty,
                ////    };
                ////    db.UserHistory.Add(userHistory);

                ////    #endregion

                ////    db.SaveChanges();

                ////    response.Message = $"Driver status changed to {approvedStatusText} successfully.";

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\DriverManagement.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@DriverManagement_Review", approvedStatusText);

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Driver <b>" + user.FirstName + " " + user.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Driver <b>" + user.FirstName + " " + user.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Driver Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "DriverManagement").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");


                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Driver.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                #endregion

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ChangeApprovedStatusPR(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    UserPayRaiseHistory po = db.UserPayRaiseHistory.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.PayRaiseApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.PayRate.ToString();
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ChangeApprovedStatusPR - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ChangeApprovedStatusET(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdsLong)
                {

                    EmployeeTransferHistory po = db.EmployeeTransferHistory.FirstOrDefault(p => p.Id == itemId);
                    var uname = db.Users.FirstOrDefault(r => r.ID == po.UserId);
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.IdLong = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.EmployeeTransferApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    //jtmv.Id = itemId;
                    jtmv.Name = uname.FirstName + " " + uname.LastName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ChangeApprovedStatusET - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public UserCertificateMappingViewModel GetCertificate(Guid userId, Guid certificatesMappingId)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                UserCertificateMappingViewModel userCertificatesMappingViewModel = (from usm in db.EmployeeCertificatesMapping
                                                                                    where usm.EmployeeId == userId && usm.CertificateMappingId == certificatesMappingId
                                                                                    select new UserCertificateMappingViewModel()
                                                                                    {
                                                                                        CertificateMappingId = usm.CertificateMappingId,
                                                                                        ExpirationDate = usm.ExpirationDate,
                                                                                        UserId = usm.EmployeeId,
                                                                                        FileName = usm.FileName,
                                                                                        ImageFullPath = string.IsNullOrEmpty(usm.FileName) ? string.Empty : doc.GetImageURL(usm.FileName, ImageTypeEnum.CertificateImage)
                                                                                    }).FirstOrDefault();
                return userCertificatesMappingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetCertificate - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAuthLog(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UserLoginHistoryViewModelData userLoginHistoryViewModelData = new UserLoginHistoryViewModelData();
                IQueryable<UserLoginHistoryViewModel> userLoginHistoryViewModels = (from ulh in db.UserLoginHistory
                                                                                    orderby ulh.Timestamp descending
                                                                                    select new UserLoginHistoryViewModel()
                                                                                    {
                                                                                        Id = ulh.Id,
                                                                                        Timestamp = ulh.Timestamp,
                                                                                        Email = ulh.Email,
                                                                                        IPAddress = ulh.IPAddress,
                                                                                        IsAuthenticationSuceessful = ulh.IsAuthenticationSuceessful
                                                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    userLoginHistoryViewModels = userLoginHistoryViewModels.Where(p => (p.Email != null && p.Email.ToLower().Contains(searchTextLower)) ||
                               (p.IPAddress != null && p.IPAddress.ToLower().Contains(searchTextLower)));

                }
                userLoginHistoryViewModels = userLoginHistoryViewModels.ApplyFiltering(searchRequest.request.Filters);
                userLoginHistoryViewModelData.Total = userLoginHistoryViewModels.Count();
                userLoginHistoryViewModels = userLoginHistoryViewModels.ApplySorting(searchRequest.request.Sorts);
                userLoginHistoryViewModels = userLoginHistoryViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                userLoginHistoryViewModelData.Data = userLoginHistoryViewModels.ToList();
                response.Data = userLoginHistoryViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetAuthLog - {ex}");
                return null;
            }
        }

        public bool IsUserEmailValid(string email)
        {
            try
            {
                bool IsEmailExist = false;
                bool isUserIsDriver = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.EmailId == email).IsDriver;
                if (isUserIsDriver)
                {
                    IsEmailExist = db.Users.Any(p => p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                       p.EmailId == email);
                }
                else
                {
                    IsEmailExist = db.Users.Any(p => p.Status != (int)StatusEnum.Deleted && p.EmailId == email);
                }
                return IsEmailExist;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo IsUserEmailValid - {ex}");
                return false;
            }
        }

        public ApiResponseModel ResetPassword(string email, string password)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid Request.";

                    return response;
                }
                User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted &&
                                    p.EmailId == email);
                if (user != null)
                {
                    user.Password = CommonMethods.Encrypt(password);
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "Password updated Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "User not found.";
                    response.Data = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ResetPassword - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Password change failed.";
            }
            return response;
        }

        public ApiResponseModel SetPassword(string email, string password)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid Request.";
                    return response;
                }
                User user = db.Users.FirstOrDefault(p => p.Status != (int)StatusEnum.Deleted && p.EmailId == email);
                if (user != null)
                {
                    if (user.IsEmailVerified == true)
                    {
                        response.Code = (int)HttpStatusCode.RequestTimeout;
                        response.Message = "The Link is expired because user has already generated Password from Link.";
                        return response;
                    }
                    user.Password = CommonMethods.Encrypt(password);
                    user.IsEmailVerified = true;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "Password updated Successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "User not found.";
                    response.Data = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo SetPassword - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Password change failed.";
            }
            return response;
        }

        //public ApiResponseModel GetUsersByEmployeeTitleId(Guid employeeTitleId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        List<EmployeesByEmployeeTitleId> employees = (from usr in db.Users
        //                                                      where usr.Status == (int)StatusEnum.Active && usr.EmployeeTitleId == employeeTitleId
        //                                                      select new EmployeesByEmployeeTitleId
        //                                                      {
        //                                                          EmployeeId = usr.ID,
        //                                                          EmployeeName = usr.FirstName + ' ' + usr.LastName
        //                                                      }).ToList();
        //        if (employees != null && employees.Count > 0)
        //        {
        //            response.Data = employees;
        //            response.Message = "GetUsersByEmployeeTitleId Success.";
        //        }
        //        else
        //        {
        //            response.Code = (int)HttpStatusCode.NotFound;
        //            response.Message = CommonString.NoRecordFound;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"UserRepo - GetUsersByEmployeeTitleId -  {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = $"UserRepo GetUsersByEmployeeTitleId failed.";
        //    }
        //    return response;
        //}

        public ApiResponseModel GetUsersByEmployeeTitleId(List<Guid> employeeTitleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //List<ProjectEmployeeMappingViewModel> emp = (from usr in db.Users
                //                                             where usr.Status == (int)StatusEnum.Active && employeeTitleId.Contains(usr.EmployeeTitleId.Value)
                //                                             select new ProjectEmployeeMappingViewModel
                //                                             {

                //                                                 EmployeeId = usr.ID,
                //                                                 EmployeeName = usr.FirstName + ' ' + usr.LastName
                //                                             }).ToList();

                List<ProjectEmployeeMappingViewModel> employees = (from usr in db.EmployeeTitle
                                                                   where usr.Status == (int)StatusEnum.Active && employeeTitleId.Contains(usr.EmployeeTitleId)
                                                                   select new ProjectEmployeeMappingViewModel
                                                                   {
                                                                       EmployeeList = db.Employee.Where(p => p.EmployeeTitleId == usr.EmployeeTitleId).Select(p => new EmployeeViewModel
                                                                       {
                                                                           EmployeeId = p.ID,
                                                                           EmployeeName = p.FirstName + ' ' + p.LastName,
                                                                           EmployeeTitleId = usr.EmployeeTitleId,
                                                                       }).ToList(),
                                                                       EmployeeTitleId = usr.EmployeeTitleId,
                                                                       EmployeeTitleName = usr.EmployeeTitleName
                                                                   }).ToList();


                //List<EmployeesByEmployeeTitleId> employees = (from usr in db.Users
                //                                              where usr.Status == (int)StatusEnum.Active && usr.EmployeeTitleId == employeeTitleId
                //                                              select new EmployeesByEmployeeTitleId
                //                                              {
                //                                                  EmployeeId = usr.ID,
                //                                                  EmployeeName = usr.FirstName + ' ' + usr.LastName
                //                                              }).ToList();
                if (employees != null && employees.Count > 0)
                {
                    response.Data = employees;
                    response.Message = "GetUsersByEmployeeTitleId Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo - GetUsersByEmployeeTitleId -  {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UserRepo GetUsersByEmployeeTitleId failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditDocument(Guid userId, Guid detailTableId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserCertificateMappingViewModel userCertificateMappingViewModel;
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    SaveDoc doc = new SaveDoc();
                    userCertificateMappingViewModel = (from usr in db.Users
                                                       join cm in db.UserCertificatesMapping on usr.ID equals cm.UserId
                                                       join a in db.DocumentTypeMaster on cm.DocumentTypeId equals a.Id into aa
                                                       from dtm in aa.DefaultIfEmpty()
                                                       where cm.CertificateMappingId == detailTableId
                                                       let expiringInDays = (cm.ExpirationDate ?? cm.IssueDate) - DateTime.UtcNow   //If ExpirationDate Have Value then this date else issue Date is consider
                                                       select new UserCertificateMappingViewModel
                                                       {
                                                           CertificateMappingId = cm.CertificateMappingId,
                                                           UserId = cm.UserId,
                                                           FileName = cm.FileName,
                                                           DisplayName = cm.DisplayName,
                                                           ImageFullPath = doc.GetImageURL(cm.FileName, ImageTypeEnum.CertificateImage),
                                                           IssueDate = cm.IssueDate,
                                                           ExpirationDate = cm.ExpirationDate,
                                                           SubmittedDate = cm.SubmittedDate,
                                                           Comments = cm.Comments,
                                                           DocumentTypeId = cm.DocumentTypeId,
                                                           DocumentTypeName = dtm.DocumentTypeName,
                                                           ExpiringInDays = expiringInDays.HasValue ? expiringInDays.Value.Days : 0
                                                       }).FirstOrDefault();
                }
                else  //Add Mode
                {
                    userCertificateMappingViewModel = new UserCertificateMappingViewModel
                    {
                        UserId = userId
                    };
                }
                #region Common Code for AddEdit Mode
                userCertificateMappingViewModel.ListOfDocumentType = (from dtm in db.DocumentTypeMaster
                                                                      join dlm in db.DocumentLocationMaster on dtm.DocumentLocationId equals dlm.Id
                                                                      where dtm.Status == (int)StatusEnum.Active
                                                                      && dlm.DocumentLocationName == "Employee Document Tab"
                                                                      orderby dtm.DocumentTypeName
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = dtm.DocumentTypeName,
                                                                          Value = dtm.Id.ToString(),
                                                                      }).ToList();
                #endregion

                response.Data = userCertificateMappingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo AddEditDocument - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditDocument failed.";
            }
            return response;
        }

        public ApiResponseModel AddUserPerformanceReview(Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserPerformanceReviewViewModel user = (from u in db.Users
                                                       join a in db.Users on u.SupervisorId equals a.ID into aa
                                                       from sup in aa.DefaultIfEmpty()
                                                       join b in db.Department on u.DepartmentId equals b.DepartmentId into bb
                                                       from dept in bb.DefaultIfEmpty()
                                                       join c in db.EmployeeTitle on u.EmployeeTitleId equals c.EmployeeTitleId into cc
                                                       from emptitle in cc.DefaultIfEmpty()
                                                       where u.ID == userId
                                                       select new UserPerformanceReviewViewModel
                                                       {
                                                           EmployeeName = u.FirstName + ' ' + u.LastName,
                                                           SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                           DepartmentName = dept.DepartmentName,
                                                           Position = emptitle.EmployeeTitleName
                                                       }).FirstOrDefault();
                if (user != null)
                {
                    user.UserPerformanceReviews = (from m in db.PerformanceReviewCriteria
                                                   where m.Status == (int)StatusEnum.Active
                                                   select new UserPerformanceReviewDetailViewModel
                                                   {
                                                       Title = m.Title,
                                                       Description = m.Description,
                                                       CriteriaId = m.Id
                                                   }).OrderBy(p => p.Title).ToList();
                    response.Data = user;
                    response.Message = $"AddUserPerformanceReview  {CommonString.Success}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo AddUserPerformanceReview - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddUserPerformanceReview failed.";
            }
            return response;
        }

        public ApiResponseModel SaveUserPerformanceReview(UserPerformanceReviewViewModel request, bool IsReviewed)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    SaveDoc doc = new SaveDoc();
                    UserPerformanceReview userPerformanceReview;
                    if (IsReviewed)
                    {
                        userPerformanceReview = db.UserPerformanceReview.FirstOrDefault(p => p.Id == request.Id);
                        userPerformanceReview.UpdatedDate = DateTime.UtcNow;
                        userPerformanceReview.EmployeeSignDate = request.EmployeeSignDate;
                        if (!string.IsNullOrEmpty(request.EmployeeSignBase64))
                        {
                            //Remove old Image
                            doc.DeleteImage(request.EmployeeSignaturePath, ImageTypeEnum.UserPerformanceReview, _hostingEnvironment);

                            string employeeSign = Guid.NewGuid().ToString();
                            request.EmployeeSignBase64 = request.EmployeeSignBase64.Substring(22);
                            string employeeSignImageName = doc.SaveImage(request.EmployeeSignBase64, ImageTypeEnum.UserPerformanceReview, employeeSign, _hostingEnvironment, ImageSendType.Base64);
                            userPerformanceReview.EmployeeSignaturePath = employeeSignImageName;
                        }
                        db.SaveChanges();
                        transaction.Commit();
                        response.Message = $"Employee Performance Review {CommonString.UpdatedMsg}";
                        return response;
                    }
                    else
                    {
                        if (request.Id != Guid.Empty) // Update
                        {
                            userPerformanceReview = db.UserPerformanceReview.FirstOrDefault(p => p.Id == request.Id);
                            userPerformanceReview.UpdatedBy = request.UpdatedBy;
                            userPerformanceReview.UpdatedDate = DateTime.UtcNow;
                            db.Entry(userPerformanceReview).State = EntityState.Modified;
                            if (!string.IsNullOrEmpty(request.SupervisorSignBase64))
                            {
                                //Remove old Image
                                doc.DeleteImage(request.SupervisorSignaturePath, ImageTypeEnum.UserPerformanceReview, _hostingEnvironment);

                                string supervisorSign = Guid.NewGuid().ToString();
                                request.SupervisorSignBase64 = request.SupervisorSignBase64.Substring(22);
                                string supervisorImageName = doc.SaveImage(request.SupervisorSignBase64, ImageTypeEnum.UserPerformanceReview, supervisorSign, _hostingEnvironment, ImageSendType.Base64);
                                userPerformanceReview.SupervisorSignaturePath = supervisorImageName;
                            }
                            if (!string.IsNullOrEmpty(request.EmployeeSignBase64))
                            {
                                //Remove old Image
                                doc.DeleteImage(request.EmployeeSignaturePath, ImageTypeEnum.UserPerformanceReview, _hostingEnvironment);

                                string employeeSign = Guid.NewGuid().ToString();
                                request.EmployeeSignBase64 = request.EmployeeSignBase64.Substring(22);
                                string employeeSignImageName = doc.SaveImage(request.EmployeeSignBase64, ImageTypeEnum.UserPerformanceReview, employeeSign, _hostingEnvironment, ImageSendType.Base64);
                                userPerformanceReview.EmployeeSignaturePath = employeeSignImageName;
                            }
                        }
                        else //Insert
                        {
                            userPerformanceReview = new UserPerformanceReview
                            {
                                Id = Guid.NewGuid(),
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.UtcNow,
                                Status = (int)StatusEnum.Active
                            };
                            db.UserPerformanceReview.Add(userPerformanceReview);
                            if (!string.IsNullOrEmpty(request.SupervisorSignBase64))
                            {
                                string supervisorSign = Guid.NewGuid().ToString();
                                request.SupervisorSignBase64 = request.SupervisorSignBase64.Substring(22);
                                string supervisorImageName = doc.SaveImage(request.SupervisorSignBase64, ImageTypeEnum.UserPerformanceReview, supervisorSign, _hostingEnvironment, ImageSendType.Base64);
                                userPerformanceReview.SupervisorSignaturePath = supervisorImageName;
                            }
                            if (!string.IsNullOrEmpty(request.EmployeeSignBase64))
                            {
                                string employeeSign = Guid.NewGuid().ToString();
                                request.EmployeeSignBase64 = request.EmployeeSignBase64.Substring(22);
                                string employeeSignImageName = doc.SaveImage(request.EmployeeSignBase64, ImageTypeEnum.UserPerformanceReview, employeeSign, _hostingEnvironment, ImageSendType.Base64);
                                userPerformanceReview.EmployeeSignaturePath = employeeSignImageName;
                            }
                        }
                        userPerformanceReview.UserId = request.UserId;
                        userPerformanceReview.StartsFromDate = request.StartsFromDate;
                        userPerformanceReview.EndToDate = request.EndToDate;
                        userPerformanceReview.AccomplishmentsDuringPeriod = request.AccomplishmentsDuringPeriod;
                        userPerformanceReview.RequiringImprovement = request.RequiringImprovement;
                        userPerformanceReview.ActionsTakenToImprovePerformance = request.ActionsTakenToImprovePerformance;
                        userPerformanceReview.ProfessionalDevelopmentGoal = request.ProfessionalDevelopmentGoal;
                        userPerformanceReview.OverallPerformanceRating = request.OverallPerformanceRating;//request.UserPerformanceReviews.Sum(p => p.CriteriaValue) / request.UserPerformanceReviews.Count;//Here Calc if required
                        userPerformanceReview.EmployeeComments = request.EmployeeComments;
                        userPerformanceReview.EmployeeSignDate = request.EmployeeSignDate;
                        userPerformanceReview.SupervisorSignDate = request.SupervisorSignDate;
                        db.SaveChanges();
                        if (request.Id != Guid.Empty) //Update
                        {
                            List<UserPerformanceReviewDetail> userPerformanceReviewDetail = db.UserPerformanceReviewDetail.Where(p => p.PerformanceReviewId == userPerformanceReview.Id).ToList();
                            if (userPerformanceReviewDetail != null && userPerformanceReviewDetail.Count > 0)
                            {
                                db.UserPerformanceReviewDetail.RemoveRange(userPerformanceReviewDetail);
                            }
                        }
                        List<UserPerformanceReviewDetail> UserPerformanceReviewDetails = request.UserPerformanceReviews.Select(p => new UserPerformanceReviewDetail
                        {
                            Id = Guid.NewGuid(),
                            PerformanceReviewId = userPerformanceReview.Id,
                            CriteriaId = p.CriteriaId,
                            CriteriaValue = p.CriteriaValue
                        }).ToList();
                        db.UserPerformanceReviewDetail.AddRange(UserPerformanceReviewDetails);
                        db.SaveChanges();

                        string webBaseUrl = _configuration.GetSection("WebBaseUrl").Value;
                        User user = db.Users.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == userPerformanceReview.UserId);
                        string strValid = userPerformanceReview.Id.ToString();
                        string encryptedValue = CommonMethods.Encrypt(strValid);
                        string body = @"Hello ,<br /><br /><b>Please click the following link to Sign your Performance Review</b>
                        <br/><a href = " + webBaseUrl + "/EmployeePerformanceReview/Index?prId=" + encryptedValue + "> Click here to Sign Performance Review.</a> ";
                        string subject = "Sign your Performance";
                        if (_emailHelper.SendEmail(user.EmailId, subject, body, "Rogue Energy Service"))
                        {
                            transaction.Commit();
                            response.Message = $"Employee Performance Review {CommonString.SaveMsg} and Mail is sended to Employee's Registered Email Id.";
                            response.Data = userPerformanceReview.UserId;
                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.InternalServerError;
                            response.Message = $"Employee Performance Review {CommonString.SaveMsg} but Mail Sending failed.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"UserRepo SaveUserPerformanceReview - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Employee Performance Review {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo SaveUserPerformanceReview - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Employee Performance Review {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetUserPerformanceReview(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                UserPerformanceReviewViewModel userPerformanceReview = (from pr in db.UserPerformanceReview
                                                                        join a in db.Users on pr.UserId equals a.ID into aa
                                                                        from emp in aa.DefaultIfEmpty()
                                                                        join b in db.Users on emp.SupervisorId equals b.ID into bb
                                                                        from sup in bb.DefaultIfEmpty()
                                                                        join c in db.Department on emp.DepartmentId equals c.DepartmentId into cc
                                                                        from dept in cc.DefaultIfEmpty()
                                                                        join d in db.EmployeeTitle on emp.EmployeeTitleId equals d.EmployeeTitleId into dd
                                                                        from emptitle in dd.DefaultIfEmpty()
                                                                        where pr.Status == (int)StatusEnum.Active && pr.Id == id
                                                                        select new UserPerformanceReviewViewModel
                                                                        {
                                                                            Id = pr.Id,
                                                                            UserId = pr.UserId,
                                                                            EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                            SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                                            DepartmentName = dept.DepartmentName,
                                                                            Position = emptitle.EmployeeTitleName,
                                                                            StartsFromDate = pr.StartsFromDate,
                                                                            EndToDate = pr.EndToDate,
                                                                            AccomplishmentsDuringPeriod = pr.AccomplishmentsDuringPeriod,
                                                                            RequiringImprovement = pr.RequiringImprovement,
                                                                            ActionsTakenToImprovePerformance = pr.ActionsTakenToImprovePerformance,
                                                                            ProfessionalDevelopmentGoal = pr.ProfessionalDevelopmentGoal,
                                                                            OverallPerformanceRating = pr.OverallPerformanceRating,
                                                                            EmployeeComments = pr.EmployeeComments,
                                                                            EmployeeSignDate = pr.EmployeeSignDate,
                                                                            EmployeeSignaturePath = pr.EmployeeSignaturePath,
                                                                            SupervisorSignDate = pr.SupervisorSignDate,
                                                                            SupervisorSignaturePath = pr.SupervisorSignaturePath,
                                                                            EmployeeSignatureFullPath = string.IsNullOrEmpty(pr.EmployeeSignaturePath) ? "" : _configuration.GetSection("BaseAPIURL").Value + doc.GetImageURL(pr.EmployeeSignaturePath, ImageTypeEnum.UserPerformanceReview),
                                                                            SupervisorSignatureFullPath = string.IsNullOrEmpty(pr.SupervisorSignaturePath) ? "" : _configuration.GetSection("BaseAPIURL").Value + doc.GetImageURL(pr.SupervisorSignaturePath, ImageTypeEnum.UserPerformanceReview),
                                                                            CreatedBy = pr.CreatedBy,
                                                                            CreatedDate = pr.CreatedDate,
                                                                            UpdatedBy = pr.UpdatedBy,
                                                                            UpdatedDate = pr.UpdatedDate,
                                                                            Status = pr.Status
                                                                        }).FirstOrDefault();
                if (userPerformanceReview != null)
                {
                    //userPerformanceReview.UserPerformanceReviews = (from pr in db.UserPerformanceReviewDetail
                    //                                                join rc in db.PerformanceReviewCriteria on pr.CriteriaId equals rc.Id
                    //                                                where pr.PerformanceReviewId == userPerformanceReview.Id
                    //                                                select new UserPerformanceReviewDetailViewModel()
                    //                                                {
                    //                                                    Id = pr.Id,
                    //                                                    PerformanceReviewId = pr.PerformanceReviewId,
                    //                                                    Title = rc.Title,
                    //                                                    Description = rc.Description,
                    //                                                    CriteriaValue = pr.CriteriaValue,
                    //                                                    CriteriaId = pr.CriteriaId,
                    //                                                }).OrderBy(p => p.Title).ToList();
                    userPerformanceReview.UserPerformanceReviews = (from rc in db.PerformanceReviewCriteria
                                                                    join pr in db.UserPerformanceReviewDetail
                                                                    on new { rc.Id, PerformanceReviewId = userPerformanceReview.Id }
                                                                    equals new { Id = pr.CriteriaId, pr.PerformanceReviewId } into aa
                                                                    from pr in aa.DefaultIfEmpty()
                                                                    select new UserPerformanceReviewDetailViewModel
                                                                    {
                                                                        Id = pr != null ? pr.Id : default(Guid),
                                                                        PerformanceReviewId = pr != null ? pr.PerformanceReviewId : default(Guid),
                                                                        Title = rc.Title,
                                                                        Description = rc.Description,
                                                                        CriteriaValue = pr.CriteriaValue,
                                                                        CriteriaId = rc.Id,
                                                                    })
                                              .OrderBy(p => p.Title)
                                              .ToList();

                    response.Data = userPerformanceReview;
                    response.Message = $"GetUserPerformanceReview {CommonString.Success}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserPerformanceReview - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserPerformanceReview {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetUserSystemExportData(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<UserThirdPartyCredentialExportModel> UserThirdPartyCredentials = new List<UserThirdPartyCredentialExportModel>();
                UserThirdPartyCredentials = (from utpc in db.UserThirdPartyCredential
                                             where utpc.UserId == id
                                             select new UserThirdPartyCredentialExportModel()
                                             {
                                                 SoftwareName = utpc.SoftwareName,
                                                 SoftwareLocation = utpc.SoftwareLocation,
                                                 UserName = utpc.UserName,
                                                 Password = utpc.Password,
                                                 AccessLevel = utpc.AccessLevel
                                             }).ToList();

                if (UserThirdPartyCredentials != null)
                {

                    response.Data = UserThirdPartyCredentials;
                    response.Message = $"GetUserSystemExportData {CommonString.Success}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserSystemExportData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserSystemExportData {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetEmployeeUserList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeeUserViewModelData employeeUserViewModelData = new EmployeeUserViewModelData();
                IQueryable<EmployeeUserViewModel> employeeUsers = (from u in db.Users
                                                                   join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                                                   from ua in aa.DefaultIfEmpty()
                                                                   join sp in db.Users on u.SupervisorId equals sp.ID into bb
                                                                   from sp in bb.DefaultIfEmpty()
                                                                   join d in db.Users on u.AssignedToId equals d.ID into dd
                                                                   from atid in dd.DefaultIfEmpty()
                                                                   join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                                   from et in ett.DefaultIfEmpty()
                                                                   join r in db.Role on ua.RoleId equals r.RoleId
                                                                   where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                                                   where u.Status == (int)StatusEnum.Active
                                                                   select new EmployeeUserViewModel()
                                                                   {
                                                                       EmployeeName = u.FirstName + ' ' + u.LastName,
                                                                       Id = u.ID,
                                                                       EmployeeTitle = et.EmployeeTitleName,
                                                                       Supervisor = sp.FirstName + ' ' + sp.LastName,
                                                                       AssignToName = atid.FirstName + ' ' + atid.LastName,
                                                                       Status = u.IsEnable == true ? "Enable" : "Disable",
                                                                       IsEnable = u.IsEnable
                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    employeeUsers = employeeUsers.Where(e => e.EmployeeName.ToLower().Contains(searchTextLower) ||
                             (e.EmployeeTitle != null && e.EmployeeTitle.ToLower().Contains(searchTextLower)) ||
                             (e.AssignToName != null && e.AssignToName.ToLower().Contains(searchTextLower)) ||
                             (e.Supervisor != null && e.Supervisor.ToLower().Contains(searchTextLower)) ||
                             e.Status.ToLower().Contains(searchTextLower)
                             );
                }

                employeeUsers = employeeUsers.ApplyFiltering(searchRequest.request.Filters);
                employeeUserViewModelData.Total = employeeUsers.Count();
                employeeUsers = employeeUsers.ApplySorting(searchRequest.request.Sorts);
                employeeUsers = employeeUsers.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                employeeUserViewModelData.Data = employeeUsers.ToList();
                response.Data = employeeUserViewModelData;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetEmployeeUserList - {ex}");
                return null;
            }
        }


        public ApiResponseModel GetDriverUserList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                DriverUserViewModelData driverUserViewModelData = new DriverUserViewModelData();
                IQueryable<DriverUserViewModel> driverUsers = (from u in db.Employee
                                                               join sp in db.Employee on u.SupervisorId equals sp.ID into bb
                                                               from sp in bb.DefaultIfEmpty()
                                                                   //join d in db.Users on u.AssignedToId equals d.ID into dd
                                                                   //from atid in dd.DefaultIfEmpty()
                                                               join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                               from et in ett.DefaultIfEmpty()
                                                               where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                                               select new DriverUserViewModel()
                                                               {
                                                                   DriverName = u.FirstName + ' ' + u.LastName,
                                                                   Id = u.ID,
                                                                   EmployeeTitle = et.EmployeeTitleName,
                                                                   Supervisor = sp.FirstName + ' ' + sp.LastName,
                                                                   //AssignToName = atid.FirstName + ' ' + atid.LastName,
                                                                   AssignToName = string.Join(",", (from blm in db.EmployeeAssignToMapping
                                                                                   join bl in db.Employee on blm.AssignedToId equals bl.ID
                                                                                   where blm.EmployeeId == u.ID
                                                                                   select bl.FirstName + ' ' + bl.LastName
                                                                                           ).ToList()),
                                                               });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    driverUsers = driverUsers.Where(e => e.DriverName.ToLower().Contains(searchTextLower) ||
                             (e.EmployeeTitle != null && e.EmployeeTitle.ToLower().Contains(searchTextLower)) ||
                             (e.AssignToName != null && e.AssignToName.ToLower().Contains(searchTextLower)) ||
                             (e.Supervisor != null && e.Supervisor.ToLower().Contains(searchTextLower)) ||
                             e.Status.ToLower().Contains(searchTextLower)
                             );
                }

                driverUsers = driverUsers.ApplyFiltering(searchRequest.request.Filters);
                driverUserViewModelData.Total = driverUsers.Count();
                driverUsers = driverUsers.ApplySorting(searchRequest.request.Sorts);
                driverUsers = driverUsers.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                driverUserViewModelData.Data = driverUsers.ToList();
                response.Data = driverUserViewModelData;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetDriverUserList - {ex}");
                return null;
            }
        }


        public ApiResponseModel EmployeeUserStatusChange(EmployeeUserStatusChangeViewModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                User user = db.Users.FirstOrDefault(p => p.ID == model.Id && p.Status != (int)StatusEnum.Deleted);
                if (user != null)
                {
                    user.IsEnable = model.IsEnable;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Employee Status {CommonString.UpdatedMsg}";
                    response.Data = user.ID;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeUserStatusChange - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }



        #region DropDown Filter
        public ApiResponseModel EmployeeCertificateEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from usm in db.UserCertificatesMapping
                                    join u in db.Users on usm.UserId equals u.ID
                                    where u.FirstName != null && u.LastName != null
                                    orderby usm.SubmittedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = $"{u.FirstName} {u.LastName}",
                                    }).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " EmployeeCertificateEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeCertificateEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeCertificateEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeCertificateFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from usm in db.UserCertificatesMapping
                                    orderby usm.SubmittedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = usm.DisplayName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " EmployeeCertificateFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeCertificateFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeCertificateFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeCertificateBranchFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from usm in db.UserCertificatesMapping
                                    join u in db.Users on usm.UserId equals u.ID
                                    join bl in db.BranchLocation on u.BranchLocationId equals bl.BranchId into branchGroup
                                    from bl in branchGroup.DefaultIfEmpty()
                                    orderby usm.SubmittedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = bl.BranchLocationName,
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
                    response.Message = " EmployeeCertificateBranchFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeCertificateBranchFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeCertificateBranchFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeCertificateDepartmentFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from usm in db.UserCertificatesMapping
                                    join u in db.Users on usm.UserId equals u.ID
                                    join dm in db.Department on u.DepartmentId equals dm.DepartmentId into departmentGroup
                                    from dm in departmentGroup.DefaultIfEmpty()
                                    orderby usm.SubmittedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = dm.DepartmentName,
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
                    response.Message = " EmployeeCertificateDepartmentFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeCertificateDepartmentFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeCertificateDepartmentFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel EmployeeListEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                    from ua in aa.DefaultIfEmpty()
                                    join r in db.Role on ua.RoleId equals r.RoleId
                                    where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                    where u.Status == (int)StatusEnum.Active
                                    orderby u.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName + ' ' + u.LastName,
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
                    response.Message = " EmployeeListEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeListEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeListEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeListSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                    from ua in aa.DefaultIfEmpty()
                                    join sp in db.Users on u.SupervisorId equals sp.ID into bb
                                    from sp in bb.DefaultIfEmpty()
                                    join r in db.Role on ua.RoleId equals r.RoleId
                                    where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                    where u.Status == (int)StatusEnum.Active
                                    orderby sp.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = sp.FirstName + ' ' + sp.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " EmployeeListSupervisorFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeListSupervisorFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeListSupervisorFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeListAssignedUserFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                    from ua in aa.DefaultIfEmpty()
                                    join d in db.Users on u.AssignedToId equals d.ID into dd
                                    from atid in dd.DefaultIfEmpty()
                                    join r in db.Role on ua.RoleId equals r.RoleId
                                    where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                    where u.Status == (int)StatusEnum.Active
                                    orderby atid.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = atid.FirstName + ' ' + atid.LastName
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
                    response.Message = " EmployeeListAssignedUserFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeListAssignedUserFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeListAssignedUserFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel EmployeeListEmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                    from ua in aa.DefaultIfEmpty()
                                    join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                    from et in ett.DefaultIfEmpty()
                                    join r in db.Role on ua.RoleId equals r.RoleId
                                    where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                    where u.Status == (int)StatusEnum.Active
                                    orderby et.EmployeeTitleName descending
                                    select new SelectListItem()
                                    {
                                        Text = et.EmployeeTitleName,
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
                    response.Message = " EmployeeListEmployeeTitleFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeListEmployeeTitleFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeListEmployeeTitleFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DriverListDriverNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                    orderby u.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName + ' ' + u.LastName,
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
                    response.Message = " DriverListEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo DriverListEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DriverListEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel DriverListSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join sp in db.Users on u.SupervisorId equals sp.ID into bb
                                    from sp in bb.DefaultIfEmpty()
                                    where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                    orderby sp.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = sp.FirstName + ' ' + sp.LastName,
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = " EmployeeListSupervisorFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo EmployeeListSupervisorFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EmployeeListSupervisorFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel DriverListAssignedUserFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join d in db.Users on u.AssignedToId equals d.ID into dd
                                    from atid in dd.DefaultIfEmpty()
                                    where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                    orderby atid.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = atid.FirstName + ' ' + atid.LastName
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
                    response.Message = " DriverListAssignedUserFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo DriverListAssignedUserFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DriverListAssignedUserFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel DriverListEmployeeTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from u in db.Users
                                    join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                    from et in ett.DefaultIfEmpty()
                                    where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                    orderby et.EmployeeTitleName descending
                                    select new SelectListItem()
                                    {
                                        Text = et.EmployeeTitleName,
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
                    response.Message = " DriverListEmployeeTitleFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo DriverListEmployeeTitleFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DriverListEmployeeTitleFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #endregion



        public ApiResponseModel GetUserListUserNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //List<SelectListItem> listOfUserName = (from usr in db.Users
                //                                       where usr.Status != (int)StatusEnum.Deleted
                //                                       orderby usr.UserName ascending
                //                                       select new SelectListItem()
                //                                       {
                //                                           Text = usr.UserName,
                //                                       }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();

                List<SelectListItem> listOfUserName = db.Users
               .Where(usr => usr.Status != (int)StatusEnum.Deleted).Distinct()
               .OrderBy(usr => usr.UserName)
               .Select(usr => new SelectListItem { Text = usr.UserName })
               .ToList();
                if (listOfUserName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfUserName;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserListUserNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserListUserNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetUserListFullNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfFullName = (from usr in db.Users
                                                       where usr.Status != (int)StatusEnum.Deleted
                                                       orderby usr.FirstName + ' ' + usr.LastName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = usr.FirstName + ' ' + usr.LastName,
                                                       }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfFullName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfFullName;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserListFullNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserListFullNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetUserListEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfEmail = (from usr in db.Users
                                                    where usr.Status != (int)StatusEnum.Deleted
                                                    orderby usr.EmailId ascending
                                                    select new SelectListItem()
                                                    {
                                                        Text = usr.EmailId,
                                                        Value = usr.ID.ToString()
                                                    }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfEmail == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfEmail;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserListEmailFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserListEmailFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetUserListPhoneNoFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfPhoneNo = (from usr in db.Users
                                                      where usr.Status != (int)StatusEnum.Deleted
                                                      orderby usr.PhoneNumber ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = usr.PhoneNumber
                                                      }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfPhoneNo == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfPhoneNo;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetUserListPhoneNoFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUserListPhoneNoFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel GetAuthLogListEmailFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfEmail = (from usr in db.UserLoginHistory
                                                    orderby usr.Email ascending
                                                    select new SelectListItem()
                                                    {
                                                        Text = usr.Email
                                                    }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfEmail == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfEmail;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetAuthLogListEmailFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetAuthLogListEmailFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAuthLogListIPFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfIp = (from usr in db.UserLoginHistory
                                                 orderby usr.IPAddress ascending
                                                 select new SelectListItem()
                                                 {
                                                     Text = usr.IPAddress
                                                 }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfIp == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfIp;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetAuthLogListIPFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetAuthLogListIPFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public UserProfileViewModel AddProfile(Guid currentUserId)
        {
            try
            {

                UserProfileViewModel userModel = new UserProfileViewModel();
                SaveDoc doc = new SaveDoc();

                userModel = (from c in db.Users
                             where c.ID == currentUserId
                             select new UserProfileViewModel()
                             {
                                 ID = c.ID,
                                 FirstName = c.FirstName,
                                 LastName = c.LastName,
                                 Address = c.Address,
                                 StateId = c.StateId,
                                 CountyId = c.CountyId,
                                 CityId = c.CityId,
                                 ProfilePhoto = c.ProfilePhoto == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(c.ProfilePhoto, ImageTypeEnum.UserProfilePhoto),
                                 DateOfBirth = c.DateOfBirth,
                                 SocialSecurityNo = c.SocialSecurityNo,
                                 PhoneNumber = c.PhoneNumber
                             }).FirstOrDefault();

                if (userModel != null)
                {
                    userModel.ListOfState = (from sm in db.StateMaster
                                             where sm.Status == (int)StatusEnum.Active
                                             orderby sm.StateName
                                             select new SelectListItem()
                                             {
                                                 Text = sm.StateName,
                                                 Value = sm.StateId.ToString(),
                                             }).ToList();

                    userModel.ListOfCounty = (from lm in db.CountyMaster
                                              orderby lm.CountyName
                                              where lm.StateId == userModel.StateId
                                              select new SelectListItem
                                              {
                                                  Text = lm.CountyName,
                                                  Value = lm.CountyId.ToString(),
                                              }).ToList();
                    userModel.ListOfCity = (from ctm in db.CityMaster
                                            orderby ctm.CityName
                                            where ctm.CountyId == userModel.CountyId
                                            select new SelectListItem
                                            {
                                                Text = ctm.CityName,
                                                Value = ctm.CityId.ToString(),
                                            }).ToList();
                }

                return userModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo AddProfile - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveMyProfile(UserProfileViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string ProfilePhoto = "";
                SaveDoc doc = new SaveDoc();
                User user;
                if (request.ID != Guid.Empty)//Update
                {
                    user = db.Users.FirstOrDefault(p => p.ID == request.ID);

                    if (request.ImageBase64 != null)
                    {
                        //Remove old Image
                        doc.DeleteImage(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto, _hostingEnvironment);
                        //Save new Images
                        string name = Guid.NewGuid().ToString();
                        //string fileExtention = System.IO.Path.GetExtension(request.DisplayName);
                        string savedImageName = doc.SaveImage(request.ImageBase64, ImageTypeEnum.UserProfilePhoto, name, _hostingEnvironment, ImageSendType.Base64);
                        user.ProfilePhoto = savedImageName;
                        ProfilePhoto = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto);

                    }
                    else if (string.IsNullOrEmpty(request.ProfilePhoto)) //Delete Image Code
                    {
                        //Remove old Image
                        doc.DeleteImage(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto, _hostingEnvironment);

                        user.ProfilePhoto = null;
                        ProfilePhoto = request.ProfilePhoto == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto);
                    }
                    else
                    {
                        user.ProfilePhoto = user.ProfilePhoto == null ? null : user.ProfilePhoto;
                        ProfilePhoto = user.ProfilePhoto == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(user.ProfilePhoto, ImageTypeEnum.UserProfilePhoto);
                    }

                    user.FirstName = request.FirstName;
                    user.LastName = request.LastName;
                    user.Address = request.Address;
                    user.DateOfBirth = request.DateOfBirth;
                    user.StateId = request.StateId;
                    user.CityId = request.CityId;
                    user.CountyId = request.CountyId;
                    user.PhoneNumber = request.PhoneNumber;
                    user.SocialSecurityNo = request.SocialSecurityNo;
                    db.SaveChanges();
                }

                response.Message = $"User Profile {CommonString.UpdatedMsg}";
                response.Data = ProfilePhoto;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo SaveMyProfile - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"User Profile {CommonString.UpdatedFailedMsg}";
            }
            return response;
        }



        public ApiResponseModel ActivateUsers(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var users = db.Users.Where(p => ids.Contains(p.ID) && p.Status != (int)StatusEnum.Deleted).ToList();
                List<string> msgs = new List<string>();
                if (users != null && users.Count > 0)
                {
                    foreach (var user in users)
                    {
                        if (user.IsEmailVerified == false)
                        {
                            if (!string.IsNullOrEmpty(user.EmailId))
                            {
                                string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");
                                string strValid = user.EmailId;
                                string URL = CommonMethods.Encrypt(strValid);

                                string body = @"Hello " + user.FirstName + " " + user.LastName + ",<br /><br /><b>Please click the following link to activate your account</b>" +
                                     "<br/><a href = " + webBaseUrl + "/ForgotPassword/ChangePassword?token=" + URL + "> Click here to activate your account.</a> ";

                                string subject = "Set Password";

                                if (_emailHelper.SendEmail(user.EmailId, subject, body, "Rogue Energy Service"))
                                {
                                    //response.Message = $"User {CommonString.SaveMsg}Mail is Sended to User's Registered Email Id for setting Password.";
                                    msgs.Add($"An email has been sent to {user.FirstName} {user.LastName}'s registered email address for password setup.");
                                }
                                else
                                {
                                    msgs.Add($"Failed to send an email to {user.FirstName} {user.LastName}'s registered email address.");
                                }
                            }
                            else
                            {
                                msgs.Add($"User email not exist, so the email was not sent to {user.FirstName} {user.LastName}'s registered email address.");
                            }
                        }
                        else
                        {
                            msgs.Add($"User is already verified, so the email was not sent to {user.FirstName} {user.LastName}'s registered email address.");
                        }
                        user.ApprovedStatus = (int)ApprovedStatusEnum.Approved;
                        user.Status = (int)StatusEnum.Active;
                    }
                    db.SaveChanges();
                    response.Message = string.Join("<br />", msgs);
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo ActivateUsers - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"{CommonString.InternalServerError}";
            }
            return response;
        }
    }
}

