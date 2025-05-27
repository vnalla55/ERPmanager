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
using SendGrid;
using SendGrid.Helpers.Mail;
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
    public interface IEmployeeRepo
    {
        /// <summary>
        /// Get all users from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEmployees(SearchRequestModel searchRequest);

        EmployeesViewModel AddEmployee();

        /// <summary>
        /// Get user by perticular user id from database.
        /// </summary>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployee(Guid Id);
        EmployeesViewModel FillBranchMappingData(Guid currentUserId, long branchLocationId);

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
        ApiResponseModel SaveEmployee(EmployeesViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete user by perticular user id from database.
        /// </summary>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteEmployee(string Id);

        /// <summary>
        /// Check user emailId or username duplicate exist or not in database
        /// </summary>
        /// <param name="emailId">The emailId identifier.</param>
        /// <param name="UserName">The user name identifier.</param>
        /// <param name="Id">The Users identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateRecord(string emailId, Guid Id);

        /// <summary>
        /// Get employee Certificate list from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeCertificateList(SearchRequestModel searchRequest);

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
    }

    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ILogger<EmployeeRepo> _logger;
        public RogueDbContext db;
        public readonly IConfiguration _configuration;
        public readonly IHostEnvironment _hostingEnvironment;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;

        public EmployeeRepo(ILogger<EmployeeRepo> logger, IConfiguration configuration, IHostEnvironment hostingEnvironment, RogueDbContext _db, IEmailHelper emailHelper, IWebHostEnvironment environment, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository)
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

        public ApiResponseModel GetAllEmployees(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EmployeesModelData userModelData = new EmployeesModelData();
                IQueryable<EmployeesViewModel> employeesViewModels = (from u in db.Employee
                                                                      join r in db.EmployeeTitle on u.EmployeeTitleId equals r.EmployeeTitleId into aa
                                                                      from title in aa.DefaultIfEmpty()
                                                                      join b in db.BranchLocation on u.BranchLocationId equals b.BranchId into bb
                                                                      from bra in bb.DefaultIfEmpty()
                                                                      join c in db.Department on u.DepartmentId equals c.DepartmentId into cc
                                                                      from dep in cc.DefaultIfEmpty()
                                                                      join d in db.Employee on u.SupervisorId equals d.ID into dd
                                                                      from sup in dd.DefaultIfEmpty()
                                                                      join e in db.EmployeePayrollSetting on u.ID equals e.EmployeeId into ee
                                                                      from prt in ee.DefaultIfEmpty()
                                                                      join f in db.PaySchedule on prt.PayScheduleId equals f.PayScheduleId into ff
                                                                      from pay in ff.DefaultIfEmpty()
                                                                      where u.Status != (int)StatusEnum.Deleted
                                                                      orderby u.FirstName + ' ' + u.LastName
                                                                      select new EmployeesViewModel()
                                                                      {
                                                                          ID = u.ID,
                                                                          FirstName = u.FirstName,
                                                                          LastName = u.LastName,
                                                                          FullName = u.FirstName + " " + u.LastName,
                                                                          EmployeeTitle = title.EmployeeTitleName,
                                                                          BranchName = bra.BranchLocationName,
                                                                          Department = dep.DepartmentName,
                                                                          SupervisorName = sup.FirstName + " " + sup.LastName,
                                                                          EmailId = u.EmailId,
                                                                          BillingAccess = u.TicketBillingAccess,
                                                                          PayScheduleType = pay.PayScheduleName,
                                                                          PhoneNumber = u.PhoneNumber,
                                                                          IsContractor = u.IsContractor,
                                                                          HireDate = u.HireDate,
                                                                          HourlyPayRate = prt.HourlyPayRate,
                                                                          TerminationDate = u.TerminationDate,
                                                                          IsRehireable = u.IsRehireable,
                                                                          Note = u.Note,
                                                                          TruckAssociated = u.TruckAssociated,
                                                                          Status = u.Status != null ? u.Status.Value : 0,
                                                                          Address = u.Address,
                                                                          StateId = u.StateId,
                                                                          CountyId = u.CountyId,
                                                                          CityId = u.CityId,
                                                                          ZipCode = u.ZipCode,
                                                                          Location = u.Location,
                                                                          CreatedBy = u.CreatedBy,
                                                                          CreatedDate = u.CreatedDate,
                                                                          UpdatedBy = u.UpdatedBy,
                                                                          UpdatedDate = u.UpdatedDate,
                                                                          IsDriver = u.IsDriver,
                                                                          ApprovedStatus = u.ApprovedStatus,
                                                                          ApprovedBy = u.ApprovedBy,
                                                                          RejectReason = u.RejectReason,
                                                                          AssignedToList = (from eam in db.EmployeeAssignToMapping
                                                                                            join e in db.Employee on eam.EmployeeId equals e.ID
                                                                                            join a in db.EmployeeTitle on e.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                                                            from et in aa.DefaultIfEmpty()
                                                                                            join b in db.Employee on e.SupervisorId equals b.ID into bb
                                                                                            from spr in bb.DefaultIfEmpty()
                                                                                            where eam.AssignedToId == u.ID
                                                                                            select e.FirstName + " " + e.LastName
                                                                                           ).ToList(),
                                                                      });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    List<EmployeesViewModel> usermodellist = employeesViewModels.ToList();
                    employeesViewModels = usermodellist.AsQueryable<EmployeesViewModel>().Where(p => (p.UserName != null && p.UserName.ToLower().Contains(searchTextLower)) || (p.FullName != null && p.FullName.ToLower().Contains(searchTextLower)) ||
                                    (p.PhoneNumber != null && p.PhoneNumber.ToLower().Contains(searchTextLower)) || (p.EmailId != null && p.EmailId.ToLower().Contains(searchTextLower))
                                    || (p.EmployeeTitle != null && p.EmployeeTitle.ToLower().Contains(searchTextLower))
                                    || (p.BranchName != null && p.BranchName.ToLower().Contains(searchTextLower))
                                    || (p.Department != null && p.Department.ToLower().Contains(searchTextLower))
                                    || (p.SupervisorName != null && p.SupervisorName.ToLower().Contains(searchTextLower))
                                    || (p.TicketBillingAccess != null && p.TicketBillingAccess.ToLower().Contains(searchTextLower))
                                    || (p.ApprovedStatusText != null && p.ApprovedStatusText.ToLower().Contains(searchTextLower)));
                }
                employeesViewModels = employeesViewModels.ApplyFiltering(searchRequest.request.Filters);
                userModelData.Total = employeesViewModels.Count();
                employeesViewModels = employeesViewModels.ApplySorting(searchRequest.request.Sorts);
                employeesViewModels = employeesViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                userModelData.Data = employeesViewModels.ToList();
                //userListModel.UserModels = userModelData.Data;
                response.Data = userModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeRepo GetAllEmployees - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetEmployee(Guid Id)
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
                EmployeesViewModel employeesViewModel = (from u in db.Employee
                                                         join a in db.EmployeePayrollSetting on u.ID equals a.EmployeeId into aa
                                                         from ps in aa.DefaultIfEmpty()
                                                         join b in db.Users on u.EmailId equals b.EmailId into bb
                                                         from use in bb.DefaultIfEmpty()
                                                         where u.ID == Id
                                                         select new EmployeesViewModel()
                                                         {
                                                             ID = u.ID,
                                                             FirstName = u.FirstName,
                                                             LastName = u.LastName,
                                                             //UserName = u.UserName,
                                                             EmailId = u.EmailId.ToLower(),
                                                             PhoneNumber = u.PhoneNumber,
                                                             SupervisorId = u.SupervisorId,
                                                             //Status = u.Status,
                                                             IsContractor = u.IsContractor,
                                                             EmployeeTitleId = u.EmployeeTitleId,
                                                             AssignedToId = u.AssignedToId,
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
                                                             PayScheduleId = ps.PayScheduleId,
                                                             RegularPayType = ps.RegularPayType,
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
                                                             OTRate = ps.OTRate,
                                                             Status = u.Status != null ? u.Status.Value : 0,
                                                             UserDetails = use != null ? new List<UserDetail>
                                                             {
                                                                  new UserDetail
                                                                  {
                                                                      FullName = use.FirstName +" "+ use.LastName,
                                                                      PhoneNumber = use.PhoneNumber,
                                                                      Role = string.Join(",", (from ua in db.UserRoleMapping
                                                                             join r in db.Role on ua.RoleId equals r.RoleId
                                                                             where ua.UserId == use.ID
                                                                             select r.RoleName).ToList()),
                                                                     AccountStatus = use.IsEnable ? "Enable":"Disable"
                                                                  }
                                                             } : new List<UserDetail>(),
                                                             AssignedUserDetails = (from eam in db.EmployeeAssignToMapping
                                                                                    join e in db.Employee on eam.EmployeeId equals e.ID
                                                                                    join a in db.EmployeeTitle on e.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                                                    from et in aa.DefaultIfEmpty()
                                                                                    join b in db.Employee on e.SupervisorId equals b.ID into bb
                                                                                    from spr in bb.DefaultIfEmpty()
                                                                                    where eam.AssignedToId == u.ID
                                                                                    orderby e.FirstName + " " + e.LastName
                                                                                    select new AssignedUserDetail
                                                                                    {
                                                                                        FullName = e.FirstName + " " + e.LastName,
                                                                                        Email = e.EmailId,
                                                                                        EmployeeTitle = et.EmployeeTitleName,
                                                                                        SupervisorName = spr.FirstName + " " + spr.LastName,
                                                                                    }).ToList(),
                                                         }).FirstOrDefault();
                if (employeesViewModel != null)
                {
                    employeesViewModel.UserCertificatesMappings = (from usm in db.EmployeeCertificatesMapping
                                                                   join a in db.DocumentTypeMaster on usm.DocumentTypeId equals a.Id into aa
                                                                   from dtm in aa.DefaultIfEmpty()
                                                                   where usm.EmployeeId == employeesViewModel.ID
                                                                   let expirationDays = (usm.ExpirationDate ?? usm.IssueDate) - DateTime.UtcNow //first check Expiration date Has value if not then Take Issue Date
                                                                   select new UserCertificateMappingViewModel()
                                                                   {
                                                                       CertificateMappingId = usm.CertificateMappingId,
                                                                       UserId = usm.EmployeeId,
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
                                                                   }
                                            ).ToList();
                    if (employeesViewModel.UserCertificatesMappings != null && employeesViewModel.UserCertificatesMappings.Count > 0)
                    {
                        employeesViewModel.UserCertificatesMappings.ForEach(p => p.ListOfDocumentType = (from dtm in db.DocumentTypeMaster
                                                                                                         where dtm.Status == (int)StatusEnum.Active
                                                                                                         orderby dtm.DocumentTypeName
                                                                                                         select new SelectListItem()
                                                                                                         {
                                                                                                             Text = dtm.DocumentTypeName,
                                                                                                             Value = dtm.Id.ToString(),
                                                                                                         }).ToList());
                    }
                    employeesViewModel.UserAssetViewModels = (from ast in db.AssignAsset
                                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                              where ast.SupervisorId == employeesViewModel.ID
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
                    employeesViewModel.UserHistoryViewModels = (from uh in db.UserHistory
                                                                where uh.UserId == employeesViewModel.ID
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
                    employeesViewModel.EmployeePerformances = (from pr in db.EmployeePerformanceReview
                                                               join emp in db.Employee on pr.EmployeeId equals emp.ID
                                                               join a in db.Employee on emp.SupervisorId equals a.ID into aa
                                                               from sup in aa.DefaultIfEmpty()
                                                               where pr.EmployeeId == employeesViewModel.ID
                                                               select new EmployeePerformanceListViewModel()
                                                               {
                                                                   Id = pr.Id,
                                                                   UserId = pr.EmployeeId,
                                                                   DateReviewed = pr.CreatedDate,
                                                                   PerformanceRating = pr.OverallPerformanceRating,
                                                                   ReviewedBy = sup.FirstName + ' ' + sup.LastName,
                                                                   ReportsTo = sup.FirstName + ' ' + sup.LastName,
                                                                   Status = pr.Status
                                                               }).ToList();
                    employeesViewModel.ListOfState = (from lm in db.StateMaster
                                                      orderby lm.StateName
                                                      select new SelectListItem
                                                      {
                                                          Text = lm.StateName,
                                                          Value = lm.StateId.ToString(),
                                                      }).ToList();
                    employeesViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                       orderby cm.CountyName
                                                       where cm.StateId == employeesViewModel.StateId
                                                       select new SelectListItem
                                                       {
                                                           Text = cm.CountyName,
                                                           Value = cm.CountyId.ToString(),
                                                       }).ToList();
                    employeesViewModel.ListOfCity = (from ctm in db.CityMaster
                                                     orderby ctm.CityName
                                                     where ctm.CountyId == employeesViewModel.CountyId
                                                     select new SelectListItem
                                                     {
                                                         Text = ctm.CityName,
                                                         Value = ctm.CityId.ToString(),
                                                     }).ToList();
                    employeesViewModel.ListOfStatus = (from r in db.Status
                                                       where r.Description != "Deleted"
                                                       orderby r.Description ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = r.Description,
                                                           Value = r.StatusID.ToString(),
                                                       }).ToList();
                    employeesViewModel.ListOfEmployeeTitles = (from r in db.EmployeeTitle
                                                               where r.Status == (int)StatusEnum.Active
                                                               orderby r.EmployeeTitleName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = r.EmployeeTitleName,
                                                                   Value = r.EmployeeTitleId.ToString(),
                                                               }).ToList();
                    employeesViewModel.ListOfAssignedTo = (from u in db.Employee
                                                           where u.Status == (int)StatusEnum.Active
                                                           && u.ID != Id && u.BranchLocationId == employeesViewModel.BranchLocationId
                                                           orderby u.FirstName + ' ' + u.LastName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = u.FirstName + ' ' + u.LastName,
                                                               Value = u.ID.ToString(),
                                                           }).ToList();
                    employeesViewModel.ListOfSupervisor = (from m in db.Employee
                                                           where m.Status == (int)StatusEnum.Active && m.ID != Id && m.BranchLocationId == employeesViewModel.BranchLocationId
                                                           orderby m.FirstName + ' ' + m.LastName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = m.FirstName + ' ' + m.LastName,
                                                               Value = m.ID.ToString(),
                                                           }).ToList();
                    employeesViewModel.ListOfEmployeeType = employeeTypeList;
                    employeesViewModel.ListOfTicketBillingAccess = yesNoList;
                    employeesViewModel.userRoles = (from ur in db.UserRoleMapping
                                                    where ur.UserId == employeesViewModel.ID
                                                    select ur.RoleId.ToString()).ToList();
                    employeesViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                               where bl.Status == (int)StatusEnum.Active
                                                               orderby bl.BranchLocationName ascending
                                                               select new SelectListItem()
                                                               {
                                                                   Text = bl.BranchLocationName,
                                                                   Value = bl.BranchId.ToString(),
                                                               }).ToList();
                    //employeesViewModel.ListOfDepartment = (from bl in db.Department
                    //                                       where bl.Status == (int)StatusEnum.Active && bl.BranchLocationIds == employeesViewModel.BranchLocationId
                    //                                       orderby bl.DepartmentName ascending
                    //                                       select new SelectListItem()
                    //                                       {
                    //                                           Text = bl.DepartmentName,
                    //                                           Value = bl.DepartmentId.ToString(),
                    //                                       }).ToList();
                    var branchId = employeesViewModel.BranchLocationId;

                    employeesViewModel.ListOfDepartment = db.Department
                        .Where(bl => bl.Status == (int)StatusEnum.Active)
                        .AsEnumerable()
                        .Where(bl =>
                            !string.IsNullOrEmpty(bl.BranchLocationIds) &&
                            bl.BranchLocationIds
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(id => long.TryParse(id, out var val) ? val : 0)
                                .Any(val => val == branchId)
                        )
                        .OrderBy(bl => bl.DepartmentName)
                        .Select(bl => new SelectListItem
                        {
                            Text = bl.DepartmentName,
                            Value = bl.DepartmentId.ToString()
                        })
                        .ToList();

                    employeesViewModel.PayScheduleTypes = (from bl in db.PaySchedule
                                                           where bl.Status == (int)StatusEnum.Active
                                                           orderby bl.PayScheduleName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = bl.PayScheduleName,
                                                               Value = bl.PayScheduleId.ToString(),
                                                           }).ToList();

                    #region New Code According to Adding New Asset
                    employeesViewModel.ListOfFleetAsset = (from ast in db.AssignAsset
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
                    employeesViewModel.FleetCategoryAssignAssetIds = (from ufa in db.UserFleetAssetMapping
                                                                      where ufa.UserId == employeesViewModel.ID
                                                                      select ufa.AssignAssetId.ToString()).ToList();
                    foreach (string selectedValue in employeesViewModel.FleetCategoryAssignAssetIds)
                    {
                        foreach (SelectListItem item in employeesViewModel.ListOfFleetAsset)
                        {
                            if (selectedValue == item.Value)
                                item.Selected = true;
                        }
                    }

                    employeesViewModel.AssignAssetsIds = (from am in db.EmployeeAssignToMapping
                                                          where am.EmployeeId == employeesViewModel.ID
                                                          select am.AssignedToId).ToList();
                    foreach (Guid selectedValue in employeesViewModel.AssignAssetsIds)
                    {
                        foreach (SelectListItem item in employeesViewModel.ListOfAssignedTo)
                        {
                            if (Convert.ToString(selectedValue).ToUpper() == item.Value)
                                item.Selected = true;
                        }
                    }
                    if (employeesViewModel.PayScheduleId != Guid.Empty)
                    {
                        employeesViewModel.UserPTOVacationModel = (from uPTOVac in db.EmployeePTOVacation
                                                                   where uPTOVac.EmployeeId == employeesViewModel.ID
                                                                   orderby uPTOVac.PayType ascending
                                                                   select new UserPTOVacationViewModel
                                                                   {
                                                                       Id = uPTOVac.Id,
                                                                       UserId = uPTOVac.EmployeeId,
                                                                       PayRuleId = uPTOVac.PayRuleId,
                                                                       PayType = uPTOVac.PayType,
                                                                       IsPTOPay = uPTOVac.IsPTOPay,
                                                                       IsVacationPay = uPTOVac.IsVacationPay,
                                                                       IsSickLeavePay = uPTOVac.IsSickLeavePay,
                                                                       Hours = uPTOVac.Hours,
                                                                       CurrentBalance = uPTOVac.CurrentBalance,
                                                                       MaxAllowedHrs = uPTOVac.MaxAllowedHrs
                                                                   }).ToList();
                        if (employeesViewModel.UserPTOVacationModel != null && employeesViewModel.UserPTOVacationModel.Count > 0)
                        {
                            employeesViewModel.UserPTOVacationModel.ForEach(p => p.PayRuleTypes = CommonMethods.GetEnumLst<PayrollEnums.PTOVacationPayRule>());
                        }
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

                            employeesViewModel.UserPTOVacationModel.Add(userPTO);
                            employeesViewModel.UserPTOVacationModel.Add(userVacation);
                            employeesViewModel.UserPTOVacationModel.Add(userSickLeave);
                        }

                        employeesViewModel.UserPayRaiseHistoryViewModels = (from uprh in db.EmployeePayRaiseHistory
                                                                            join usr in db.Employee on uprh.RequestedEmployeeId equals usr.ID
                                                                            where uprh.EmployeeId == employeesViewModel.ID
                                                                            select new UserPayRaiseHistoryViewModel
                                                                            {
                                                                                Id = uprh.Id,
                                                                                UserId = uprh.EmployeeId,
                                                                                DateIssued = uprh.DateIssued,
                                                                                DateEnded = uprh.DateEnded,
                                                                                PayRate = uprh.PayRate,
                                                                                Status = uprh.Status,
                                                                                ApprovedBy = uprh.ApprovedBy,
                                                                                RequestedUserId = uprh.RequestedEmployeeId,
                                                                                RequestedUserName = usr.FirstName + ' ' + usr.LastName,
                                                                                ApprovedStatus = uprh.ApprovedStatus,
                                                                                RejectReason = uprh.RejectReason,
                                                                                PayType = uprh.RegularPayType
                                                                            }).ToList();

                        employeesViewModel.UserTransferHistoryViewModels = (from uprh in db.EmployeeTransferHistory
                                                                            join usr in db.Employee on uprh.UserId equals usr.ID
                                                                            join assiusr in db.Employee on uprh.AssignToId equals assiusr.ID
                                                                            where uprh.UserId == employeesViewModel.ID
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
                    }
                    response.Data = employeesViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeRepo GetEmployee - {ex}");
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

        public ApiResponseModel SaveEmployee(EmployeesViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {

                    #region User & UserCertificateMapping

                    Employee employee;
                    SaveDoc doc = new SaveDoc();
                    EmployeePayrollSetting userPayrollSetting;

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
                        employee = db.Employee.FirstOrDefault(p => p.ID == request.ID);
                        employee.UpdatedBy = request.UpdatedBy;
                        employee.UpdatedDate = request.UpdatedDate;
                        db.Entry(employee).State = EntityState.Modified;

                        #region Delete UserCertificateMapping 

                        IQueryable<EmployeeCertificatesMapping> oldCertificateMappinglist = db.EmployeeCertificatesMapping.Where(p => p.EmployeeId == employee.ID);
                        List<Guid> newDetailsIds = request.UserCertificatesMappings.Select(p => p.CertificateMappingId).ToList();
                        List<EmployeeCertificatesMapping> deleteCertificatelist = oldCertificateMappinglist.Where(p => !newDetailsIds.Any(u => u == p.CertificateMappingId)).ToList();
                        if (deleteCertificatelist != null && deleteCertificatelist.Count > 0)
                        {
                            #region Remove Images Deleted By User

                            List<string> deletedlist = new List<string>();
                            foreach (EmployeeCertificatesMapping item in deleteCertificatelist)
                            {
                                deletedlist.Add(item.FileName);
                            }
                            doc.DeleteImages(deletedlist, ImageTypeEnum.CertificateImage, _hostingEnvironment);

                            #endregion

                            db.EmployeeCertificatesMapping.RemoveRange(deleteCertificatelist);
                            db.SaveChanges();
                        }

                        #endregion

                        #region Save & Update UserCertificateMapping

                        foreach (UserCertificateMappingViewModel item in request.UserCertificatesMappings)
                        {
                            EmployeeCertificatesMapping certificateDetail = db.EmployeeCertificatesMapping.Where(p => p.CertificateMappingId == item.CertificateMappingId).FirstOrDefault();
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
                                certificateDetail.EmployeeId = employee.ID;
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

                                certificateDetail = new EmployeeCertificatesMapping
                                {
                                    EmployeeId = employee.ID,
                                    FileName = savedImageName,
                                    ExpirationDate = item.ExpirationDate,
                                    DisplayName = item.DisplayName,
                                    DocumentTypeId = item.DocumentTypeId,
                                    IssueDate = item.IssueDate,
                                    SubmittedDate = DateTime.UtcNow,
                                    Comments = item.Comments
                                };
                                db.EmployeeCertificatesMapping.Add(certificateDetail);
                            }
                            db.SaveChanges();
                        }

                        #endregion

                        List<EmployeeAssignToMapping> oldemployeeAssignToMappings = db.EmployeeAssignToMapping.Where(p => p.EmployeeId == request.ID).ToList();
                        if (oldemployeeAssignToMappings != null && oldemployeeAssignToMappings.Count > 0)
                        {
                            db.EmployeeAssignToMapping.RemoveRange(oldemployeeAssignToMappings);
                        }
                        if (request.AsignedToIds != null)
                        {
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
                        }

                        if (request.PayScheduleId != Guid.Empty)
                        {
                            userPayrollSetting = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == request.ID);
                            if (userPayrollSetting != null)
                            {

                                userPayrollSetting.EmployeeId = employee.ID;
                                userPayrollSetting.IsBonus = request.IsBonus;
                                userPayrollSetting.IsCommission = request.IsCommission;
                                userPayrollSetting.PayScheduleId = request.PayScheduleId;
                                userPayrollSetting.RegularPayType = request.RegularPayType;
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
                                userPayrollSetting = new EmployeePayrollSetting();
                                userPayrollSetting.EmployeeId = employee.ID;
                                userPayrollSetting.IsBonus = request.IsBonus;
                                userPayrollSetting.IsCommission = request.IsCommission;
                                userPayrollSetting.PayScheduleId = request.PayScheduleId;
                                userPayrollSetting.RegularPayType = request.RegularPayType;
                                userPayrollSetting.NoOfHoursDay = request.NoOfHoursDay;
                                userPayrollSetting.NoOfHoursWeek = request.NoOfHoursWeek;
                                userPayrollSetting.SalaryPayRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate;
                                userPayrollSetting.HourlyPayRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate;
                                userPayrollSetting.DayRatePayRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate;
                                userPayrollSetting.HourlyContractPayRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate;
                                userPayrollSetting.OTRate = request.OTRate;

                                userPayrollSetting.SupplementalWagesPayRate = request.SupplementalWagesPayRate;
                                db.EmployeePayrollSetting.Add(userPayrollSetting);
                            }

                            #region PTO,Vacation remove Old Data Insert New Data
                            foreach (var item in request.UserPTOVacationModel)
                            {
                                EmployeePTOVacation userPTO = db.EmployeePTOVacation.Where(p => p.Id == item.Id && p.EmployeeId == employee.ID).FirstOrDefault();
                                if (userPTO != null)
                                {
                                    userPTO.EmployeeId = employee.ID;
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
                                    db.EmployeePTOVacation.Update(userPTO);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    userPTO = new EmployeePTOVacation();
                                    userPTO.Id = Guid.NewGuid();
                                    userPTO.EmployeeId = employee.ID;
                                    userPTO.PayType = item.PayType;
                                    userPTO.IsPTOPay = item.IsPTOPay;
                                    userPTO.IsVacationPay = item.IsVacationPay;
                                    userPTO.IsSickLeavePay = item.IsSickLeavePay;
                                    userPTO.PayRuleId = item.PayRuleId;
                                    userPTO.CurrentBalance = item.Hours;
                                    userPTO.Hours = item.Hours;
                                    userPTO.MaxAllowedHrs = item.MaxAllowedHrs;
                                    db.EmployeePTOVacation.Add(userPTO);
                                    db.SaveChanges();
                                }
                            }

                            #endregion

                            if (userPayrollSetting.Id != Guid.Empty) // OLD // request.RegularPayRate)
                            {

                                #region Old  PayRaiseHistory Update
                                EmployeePayRaiseHistory lastRecordUserPayRaiseHistory = db.EmployeePayRaiseHistory.Where(p => p.EmployeeId == employee.ID).ToList().LastOrDefault();

                                //Last record not mtach in request record then update & add approval request
                                if (lastRecordUserPayRaiseHistory != null && (lastRecordUserPayRaiseHistory.RegularPayType != request.RegularPayType || lastRecordUserPayRaiseHistory.PayRate != FinalRate))
                                {
                                    lastRecordUserPayRaiseHistory.DateEnded = DateTime.Now;
                                    lastRecordUserPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.PayRaised;
                                    lastRecordUserPayRaiseHistory.RequestedEmployeeId = request.UpdatedBy.Value;
                                    lastRecordUserPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Draft;

                                    db.SaveChanges();

                                    EmployeePayRaiseHistory userPayRaiseHistory = new EmployeePayRaiseHistory();
                                    userPayRaiseHistory.Id = Guid.NewGuid();
                                    userPayRaiseHistory.DateIssued = DateTime.Now;
                                    userPayRaiseHistory.DateEnded = null;
                                    userPayRaiseHistory.EmployeeId = employee.ID;
                                    userPayRaiseHistory.RequestedEmployeeId = request.UpdatedBy.Value;
                                    userPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.Current;
                                    userPayRaiseHistory.ApprovedBy = null;
                                    userPayRaiseHistory.PayRate = (decimal)FinalRate;
                                    userPayRaiseHistory.RegularPayType = request.RegularPayType;
                                    userPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                                    db.EmployeePayRaiseHistory.Add(userPayRaiseHistory);
                                    db.SaveChanges();
                                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.PayRaiseApproval, userPayRaiseHistory.Id.ToString(), request.UpdatedBy.Value, changesMadeBy, true);

                                }

                                #endregion


                            }

                        }

                        actionForHistory = CommonString.Edited;
                    }
                    else//Insert
                    {
                        employee = new Employee
                        {
                            ID = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate
                        };
                        db.Employee.Add(employee);
                        if (request.AsignedToIds != null)
                        {
                            List<EmployeeAssignToMapping> employeeAssignToMappings = request.AsignedToIds.Select(p => new EmployeeAssignToMapping
                            {
                                Id = Guid.NewGuid(),
                                EmployeeId = employee.ID,
                                AssignedToId = p,
                                CreatedDate = request.CreatedDate
                            }).ToList();
                            if (employeeAssignToMappings != null && employeeAssignToMappings.Count > 0)
                            {
                                db.EmployeeAssignToMapping.AddRange(employeeAssignToMappings);
                            }
                        }

                        #region User Certificate mapping

                        foreach (UserCertificateMappingViewModel item in request.UserCertificatesMappings)
                        {
                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(item.ImageBase64, ImageTypeEnum.CertificateImage, name, _hostingEnvironment, ImageSendType.Base64);
                            EmployeeCertificatesMapping userCertificatesMapping = new EmployeeCertificatesMapping()
                            {
                                CertificateMappingId = Guid.NewGuid(),
                                EmployeeId = employee.ID,
                                ExpirationDate = item.ExpirationDate,
                                FileName = savedImageName,
                                DisplayName = item.DisplayName,
                                DocumentTypeId = item.DocumentTypeId,
                                IssueDate = item.IssueDate,
                                SubmittedDate = DateTime.UtcNow,
                                Comments = item.Comments,
                            };
                            db.EmployeeCertificatesMapping.Add(userCertificatesMapping);
                        }

                        #endregion

                        if (request.PayScheduleId != Guid.Empty)
                        {
                            userPayrollSetting = new EmployeePayrollSetting
                            {
                                Id = Guid.NewGuid(),
                                EmployeeId = employee.ID,
                                IsBonus = request.IsBonus,
                                IsCommission = request.IsCommission,
                                PayScheduleId = request.PayScheduleId,
                                RegularPayType = request.RegularPayType,
                                NoOfHoursDay = request.NoOfHoursDay,
                                NoOfHoursWeek = request.NoOfHoursWeek,
                                SalaryPayRate = request.SalaryPayRate == 0 ? request.SalaryPayRateHiden : request.SalaryPayRate,
                                HourlyPayRate = request.HourlyPayRate == 0 ? request.HourlyPayRateHiden : request.HourlyPayRate,
                                DayRatePayRate = request.DayRatePayRate == 0 ? request.DayRatePayRateHiden : request.DayRatePayRate,
                                HourlyContractPayRate = request.HourlyContractPayRate == 0 ? request.HourlyContractPayRateHiden : request.HourlyContractPayRate,
                                SupplementalWagesPayRate = request.SupplementalWagesPayRate,
                                OTRate = request.OTRate
                            };
                            db.EmployeePayrollSetting.Add(userPayrollSetting);

                            #region PTOVacation - Insert

                            List<EmployeePTOVacation> newUserPTOVacation = request.UserPTOVacationModel.Select(p => new EmployeePTOVacation
                            {
                                Id = Guid.NewGuid(),
                                EmployeeId = employee.ID,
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
                                db.EmployeePTOVacation.AddRange(newUserPTOVacation);
                            }

                            #endregion

                            #region User Pay Raise History - Insert
                            EmployeePayRaiseHistory userPayRaiseHistory = new EmployeePayRaiseHistory();
                            userPayRaiseHistory.Id = Guid.NewGuid();
                            userPayRaiseHistory.DateIssued = DateTime.Now;
                            userPayRaiseHistory.DateEnded = null;
                            userPayRaiseHistory.EmployeeId = employee.ID;
                            userPayRaiseHistory.RequestedEmployeeId = request.CreatedBy;
                            userPayRaiseHistory.Status = (int)PayrollEnums.PayRaiseStatus.Current;
                            userPayRaiseHistory.ApprovedBy = null;
                            userPayRaiseHistory.PayRate = (decimal)FinalRate; // OLD //RegularPayRate;
                            userPayRaiseHistory.RegularPayType = request.RegularPayType;
                            userPayRaiseHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                            db.EmployeePayRaiseHistory.Add(userPayRaiseHistory);
                            #endregion
                        }
                        actionForHistory = CommonString.Added;
                    }


                    // Employee Transfer Approval //
                    if (request.ID != Guid.Empty && request.AssignedToId != null && employee.AssignedToId != request.AssignedToId)
                    {
                        #region Employee tansfer History

                        EmployeeTransferHistory empHistory = new EmployeeTransferHistory();
                        empHistory.AssignToId = (Guid)request.AssignedToId;
                        empHistory.UserId = employee.ID;
                        empHistory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        empHistory.CreatedDate = DateTime.Now;
                        empHistory.CreatedBy = request.ID != Guid.Empty ? request.UpdatedBy : request.CreatedBy;
                        db.EmployeeTransferHistory.Add(empHistory);
                        db.SaveChanges();
                        #endregion

                        _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.EmployeeTransferApproval, empHistory.Id.ToString(), empHistory.Id != 0 ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, empHistory.Id == 0 ? false : true);
                    }

                    employee.Status = request.Status;
                    employee.FirstName = request.FirstName;
                    employee.LastName = request.LastName;
                    //employee.UserName = request.UserName;
                    employee.EmailId = request.EmailId;
                    employee.Status = request.Status;
                    employee.SupervisorId = request.SupervisorId;
                    employee.IsContractor = request.IsContractor ?? "No"; //request.IsContractor==null then no else Yes
                    employee.EmployeeTitleId = request.EmployeeTitleId;
                    employee.AssignedToId = request.AssignedToId;
                    employee.HireDate = request.HireDate;
                    employee.TerminationDate = request.TerminationDate;
                    employee.IsRehireable = request.IsRehireable;
                    employee.Note = request.Note;
                    employee.TruckAssociated = request.TruckAssociated;
                    employee.BranchLocationId = request.BranchLocationId;
                    employee.Address = request.Address;
                    employee.CityId = request.CityId;
                    employee.StateId = request.StateId;
                    employee.CountyId = request.CountyId;
                    employee.ZipCode = request.ZipCode;
                    employee.DepartmentId = request.DepartmentId;
                    employee.IsDriver = request.IsDriver;
                    employee.DateOfBirth = request.DateOfBirth;
                    employee.SocialSecurityNo = request.SocialSecurityNo;
                    employee.EmployeeID = request.EmployeeID;
                    employee.TicketBillingAccess = request.TicketBillingAccess;
                    employee.PhoneNumber = request.PhoneNumber;
                    //employee.IsEnable = request.IsEnable;
                    employee.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                    foreach (var item in request.AssignAssetsIds)
                    {
                        var assignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == item);
                        if (assignAsset != null)
                        {
                            assignAsset.IsAssetLocation = false;
                            assignAsset.SupervisorId = employee.ID;
                            db.AssignAsset.Update(assignAsset);
                        }
                    }
                    #endregion

                    #region User Third Party Credential, User Fleet Asset Mapping - Save & Update

                    //if (request.ID != Guid.Empty)
                    //{
                    //    List<UserThirdPartyCredential> oldUserThirdPartyCredentials = db.UserThirdPartyCredential.Where(p => p.UserId == employee.ID).ToList();
                    //    if (oldUserThirdPartyCredentials != null && oldUserThirdPartyCredentials.Count > 0)
                    //    {
                    //        db.UserThirdPartyCredential.RemoveRange(oldUserThirdPartyCredentials);
                    //    }
                    //    List<UserFleetAssetMapping> oldUserFleetAssetMappings = db.UserFleetAssetMapping.Where(p => p.UserId == employee.ID).ToList();
                    //    if (oldUserFleetAssetMappings != null && oldUserFleetAssetMappings.Count > 0)
                    //    {
                    //        db.UserFleetAssetMapping.RemoveRange(oldUserFleetAssetMappings);
                    //    }
                    //}
                    //List<UserThirdPartyCredential> userThirdPartyCredentials = request.UserThirdPartyCredentials.Select(p => new UserThirdPartyCredential
                    //{
                    //    Id = Guid.NewGuid(),
                    //    UserId = employee.ID,
                    //    SoftwareName = p.SoftwareName,
                    //    SoftwareLocation = p.SoftwareLocation,
                    //    UserName = p.UserName,
                    //    Password = p.Password,
                    //    AccessLevel = p.AccessLevel
                    //}).ToList();
                    //db.UserThirdPartyCredential.AddRange(userThirdPartyCredentials);

                    List<EmployeeFleetAssetMapping> userFleetAssetMappings = request.FleetCategoryAssignAssetIds.Select(p => new EmployeeFleetAssetMapping
                    {
                        Id = Guid.NewGuid(),
                        EmployeeId = employee.ID,
                        AssignAssetId = Guid.Parse(p)
                    }).ToList();
                    db.EmployeeFleetAssetMapping.AddRange(userFleetAssetMappings);

                    #endregion

                    #region Role Mapping

                    //List<UserRoleMapping> oldUserRoleMappinglist = db.UserRoleMapping.Where(p => p.UserId == employee.ID).ToList();
                    //if (oldUserRoleMappinglist != null && oldUserRoleMappinglist.Count > 0)
                    //{
                    //    db.UserRoleMapping.RemoveRange(oldUserRoleMappinglist);
                    //}
                    //foreach (UserRoleMappingViewModel item in request.UserRoleMappings)
                    //{
                    //    UserRoleMapping userRoleMapping = new UserRoleMapping()
                    //    {
                    //        RoleMappingId = Guid.NewGuid(),
                    //        UserId = employee.ID,
                    //        RoleId = item.RoleId
                    //    };
                    //    db.UserRoleMapping.Add(userRoleMapping);
                    //}

                    #endregion

                    #region Fleet Insert/Update Automatically
                    if (!string.IsNullOrEmpty(request.TruckAssociated))
                    {
                        Fleet fleet;
                        fleet = db.Fleet.FirstOrDefault(p => p.UserId == employee.ID);
                        if (fleet != null) //Update
                        {
                            fleet.UpdatedBy = employee.ID;
                            fleet.UpdatedDate = DateTime.Now;
                        }
                        else
                        {
                            fleet = new Fleet
                            {
                                CreatedBy = employee.ID,
                                CreatedDate = DateTime.Now,
                                Status = (int)StatusEnum.Active
                            };
                            db.Fleet.Add(fleet);
                        }
                        fleet.FleetName = employee.TruckAssociated;
                        fleet.UserId = employee.ID;
                    }
                    #endregion

                    #region Manage History Of User
                    EmployeeHistory userHistory = new EmployeeHistory
                    {
                        EmployeeHistoryId = Guid.NewGuid(),
                        EmployeeId = employee.ID,
                        EffectDate = DateTime.Now,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = string.Empty
                    };
                    db.EmployeeHistory.Add(userHistory);
                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    // Employee Add/Update Approval //
                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.EmployeeApproval, employee.ID.ToString(), request.ID != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ID == Guid.Empty ? false : true);

                    //bool IsSyncWithQuickbook = false;
                    //string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value;
                    //IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                    //                        bool.Parse(SyncVendor) : false;
                    //if (IsSyncWithQuickbook)
                    //{
                    //    _quickbookRepository.SyncUserWithQuickBooks(employee);
                    //}

                }
                catch (Exception ex)
                {
                    _logger.LogError($"EmployeeRepo SaveEmployee - {ex}");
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
            response.Message = $"User {CommonString.SaveMsg}.";
            return response;
        }

        public ApiResponseModel DeleteEmployee(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Employee employee = db.Employee.FirstOrDefault(p => p.ID.ToString() == Id);
                if (employee != null)
                {
                    employee.Status = (int)StatusEnum.Deleted;
                    db.Entry(employee).State = EntityState.Modified;
                    db.SaveChanges();
                    //bool IsSyncWithQuickbook = false;
                    //string SyncVendor = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbUser")?.Value;
                    //IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncVendor) ?
                    //                        bool.Parse(SyncVendor) : false;
                    //if (IsSyncWithQuickbook)
                    //{
                    //    _quickbookRepository.DeleteQuickBookEmployee(user.QuickBookId);
                    //}
                    response.Message = $"Employee {CommonString.DeleteMsg}";
                    response.Data = employee.ID;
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

        public EmployeesViewModel AddEmployee()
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
                EmployeesViewModel employeesViewModel = new EmployeesViewModel();

                employeesViewModel.ListOfState = (from r in db.StateMaster
                                                  where r.Status == (int)StatusEnum.Active
                                                  orderby r.StateName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = r.StateName,
                                                      Value = r.StateId.ToString(),
                                                  }).ToList();
                employeesViewModel.ListOfStatus = (from r in db.Status
                                                   where r.Description != "Deleted"
                                                   orderby r.Description ascending
                                                   select new SelectListItem()
                                                   {
                                                       Text = r.Description,
                                                       Value = r.StatusID.ToString(),
                                                   }).ToList();
                employeesViewModel.ListOfEmployeeTitles = (from r in db.EmployeeTitle
                                                           where r.Status == (int)StatusEnum.Active
                                                           orderby r.EmployeeTitleName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = r.EmployeeTitleName,
                                                               Value = r.EmployeeTitleId.ToString(),
                                                           }).ToList();
                employeesViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                           where bl.Status == (int)StatusEnum.Active
                                                           orderby bl.BranchLocationName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = bl.BranchLocationName,
                                                               Value = bl.BranchId.ToString(),
                                                           }).ToList();
                employeesViewModel.PayScheduleTypes = (from dpt in db.PaySchedule
                                                       where dpt.Status == (int)StatusEnum.Active
                                                       orderby dpt.PayScheduleName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = dpt.PayScheduleName,
                                                           Value = dpt.PayScheduleId.ToString(),
                                                       }).ToList();
                employeesViewModel.PayScheduleId = db.PaySchedule.FirstOrDefault(p => p.IsDefaultPaySchedule && p.Status == (int)StatusEnum.Active).PayScheduleId;
                employeesViewModel.ListOfEmployeeType = employeeTypeList;
                employeesViewModel.ListOfTicketBillingAccess = yesNoList;

                #region New Code
                employeesViewModel.ListOfFleetAsset = (from ast in db.AssignAsset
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

                employeesViewModel.ListOfItem = (from r in db.ItemCode
                                                 where r.Status == (int)StatusEnum.Active && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 orderby r.ItemDescription ascending
                                                 select new SelectListItem()
                                                 {
                                                     Text = r.ItemCodeName,
                                                     Value = r.ItemCodeId.ToString(),
                                                 }).ToList();
                employeesViewModel.ListOfCustomer = (from r in db.Customer
                                                     where r.Status == (int)StatusEnum.Active
                                                     orderby r.CustomerName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = r.CustomerName,
                                                         Value = r.CustomerId.ToString(),
                                                     }).ToList();
                return employeesViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeRepo Add - {ex}");
                return null;
            }
        }

        public EmployeesViewModel FillBranchMappingData(Guid currentUserId, long branchLocationId)
        {
            try
            {
                EmployeesViewModel userViewModel = new EmployeesViewModel();
                userViewModel.ListOfSupervisor = (from u in db.Employee
                                                      //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                                      //where r.Status == (int)StatusEnum.Active
                                                  where u.Status == (int)StatusEnum.Active && u.BranchLocationId == branchLocationId
                                                  orderby u.FirstName + ' ' + u.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = u.FirstName + ' ' + u.LastName,
                                                      Value = u.ID.ToString(),
                                                  }).ToList();
                userViewModel.ListOfAssignedTo = (from u in db.Employee
                                                  where u.Status == (int)StatusEnum.Active && u.BranchLocationId == branchLocationId
                                                  orderby u.FirstName + ' ' + u.LastName ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = u.FirstName + ' ' + u.LastName,
                                                      Value = u.ID.ToString(),
                                                  }).ToList();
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

        public bool IsDuplicateRecord(string emailId, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.Employee.Any(p => (p.EmailId.ToLower() == emailId.ToLower()) && p.ID != Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Employee.Any(p => (p.EmailId.ToLower() == emailId.ToLower()) && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeRepo IsDuplicateEmailId - {ex}");
                return false;
            }
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    Employee employee = db.Employee.FirstOrDefault(p => p.ID == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.EmployeeApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = employee.FirstName + " " + employee.LastName;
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
                _logger.LogError($"EmployeeRepo ChangeApprovedStatus - {ex}");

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
                    var uname = db.Employee.FirstOrDefault(r => r.ID == po.UserId);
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
                UserCertificateMappingViewModel userCertificatesMappingViewModel = (from usm in db.UserCertificatesMapping
                                                                                    where usm.UserId == userId && usm.CertificateMappingId == certificatesMappingId
                                                                                    select new UserCertificateMappingViewModel()
                                                                                    {
                                                                                        CertificateMappingId = usm.CertificateMappingId,
                                                                                        ExpirationDate = usm.ExpirationDate,
                                                                                        UserId = usm.UserId,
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
                    userCertificateMappingViewModel = (from usr in db.Employee
                                                       join cm in db.EmployeeCertificatesMapping on usr.ID equals cm.EmployeeId
                                                       join a in db.DocumentTypeMaster on cm.DocumentTypeId equals a.Id into aa
                                                       from dtm in aa.DefaultIfEmpty()
                                                       where cm.CertificateMappingId == detailTableId
                                                       let expiringInDays = (cm.ExpirationDate ?? cm.IssueDate) - DateTime.UtcNow   //If ExpirationDate Have Value then this date else issue Date is consider
                                                       select new UserCertificateMappingViewModel
                                                       {
                                                           CertificateMappingId = cm.CertificateMappingId,
                                                           UserId = cm.EmployeeId,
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
                UserPerformanceReviewViewModel user = (from u in db.Employee
                                                       join a in db.Employee on u.SupervisorId equals a.ID into aa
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
                        Employee user = db.Employee.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == userPerformanceReview.UserId);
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
                UserPerformanceReviewViewModel userPerformanceReview = (from pr in db.EmployeePerformanceReview
                                                                        join a in db.Employee on pr.EmployeeId equals a.ID into aa
                                                                        from emp in aa.DefaultIfEmpty()
                                                                        join b in db.Employee on emp.SupervisorId equals b.ID into bb
                                                                        from sup in bb.DefaultIfEmpty()
                                                                        join c in db.Department on emp.DepartmentId equals c.DepartmentId into cc
                                                                        from dept in cc.DefaultIfEmpty()
                                                                        join d in db.EmployeeTitle on emp.EmployeeTitleId equals d.EmployeeTitleId into dd
                                                                        from emptitle in dd.DefaultIfEmpty()
                                                                        where pr.Status == (int)StatusEnum.Active && pr.Id == id
                                                                        select new UserPerformanceReviewViewModel
                                                                        {
                                                                            Id = pr.Id,
                                                                            UserId = pr.EmployeeId,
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
                IQueryable<EmployeeUserViewModel> employeeUsers = (from u in db.Employee
                                                                   join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                                                   from ua in aa.DefaultIfEmpty()
                                                                   join sp in db.Employee on u.SupervisorId equals sp.ID into bb
                                                                   from sp in bb.DefaultIfEmpty()
                                                                   join d in db.Employee on u.AssignedToId equals d.ID into dd
                                                                   from atid in dd.DefaultIfEmpty()
                                                                   join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                                   from et in ett.DefaultIfEmpty()
                                                                   join r in db.Role on ua.RoleId equals r.RoleId
                                                                   where u.Status == (int)StatusEnum.Active
                                                                   select new EmployeeUserViewModel()
                                                                   {
                                                                       EmployeeName = u.FirstName + ' ' + u.LastName,
                                                                       Id = u.ID,
                                                                       EmployeeTitle = et.EmployeeTitleName,
                                                                       Supervisor = sp.FirstName + ' ' + sp.LastName,
                                                                       AssignToName = atid.FirstName + ' ' + atid.LastName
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
                                                               join d in db.Employee on u.AssignedToId equals d.ID into dd
                                                               from atid in dd.DefaultIfEmpty()
                                                               join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                               from et in ett.DefaultIfEmpty()
                                                               where u.Status == (int)StatusEnum.Active && u.IsDriver == true
                                                               select new DriverUserViewModel()
                                                               {
                                                                   DriverName = u.FirstName + ' ' + u.LastName,
                                                                   Id = u.ID,
                                                                   EmployeeTitle = et.EmployeeTitleName,
                                                                   Supervisor = sp.FirstName + ' ' + sp.LastName,
                                                                   AssignToName = atid.FirstName + ' ' + atid.LastName,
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
    }
}
