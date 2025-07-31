using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface ITimeOffRequestRepo
    {
        /// <summary>
        /// Get all time off request without pay from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTimeOffRequests(SearchRequestModel searchRequest, Guid currentUserId);

        /// <summary>
        /// Get time off request by perticular time off request from database.
        /// </summary>
        /// <param name="id">The TimeOffRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTimeOffRequest(Guid id);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="TimeOffRequestViewModel"/> object.
        /// </returns>
        TimeOffRequestViewModel Add(Guid currentUserId);

        /// <summary>
        /// Insert or update time off request in database.
        /// </summary>
        /// <param name="request"><see cref="TimeOffRequestViewModel"/>The TimeOffRequest model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveTimeOffRequest(TimeOffRequestViewModel request, string changesMadeBy);

        /// <summary>
        /// Change time off request status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete time off request by perticular time off request id from database.
        /// </summary>
        /// <param name="aFENumberId">The TimeOffRequest identifier.</param>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteTimeOffRequest(Guid id, Guid currentUserId);

        /// <summary>
        /// Get all leave reasion by perticular employee id from database.
        /// </summary>
        /// <param name="employeeId">The Employee identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetReasonsByEmployeeId(Guid employeeId);

        /// <summary>
        /// This is use for grid column employee name dropdown filter.
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel TimeOffRequestEmployeeNameFilter(Guid currentUserId);

        /// <summary>
        /// This is use for grid column time request off type dropdown filter.
        /// </summary>
        /// <param name="currentUserId">The current login userid identifier.</param>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel TimeOffRequestTimeOffTypeFilter(Guid currentUserId);
    }

    public class TimeOffRequestRepo : ITimeOffRequestRepo
    {
        private readonly ILogger<TimeOffRequestRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public TimeOffRequestRepo(ILogger<TimeOffRequestRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel GetTimeOffRequests(SearchRequestModel searchRequest, Guid currentUserId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                TimeOffRequestListViewModelData timeOffRequestListViewModelData = new TimeOffRequestListViewModelData();

                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                IQueryable<TimeOffRequestListViewModel> timeOffRequestListViewModel;
                timeOffRequestListViewModel = (from tor in db.TimeOffRequest
                                               join usr in db.Employee on tor.EmployeeId equals usr.ID
                                               where tor.Status != (int)StatusEnum.Deleted
                                               && (currentUserId != Guid.Empty ? tor.EmployeeId == currentUserId : true)
                                               let timeoftype = (CommonMethods.GetEnumDescription<TimeOffReason>(tor.ReasonId)).Replace("(Paid)", "").Replace("(Unpaid)", "").Trim()
                                               orderby tor.CreatedDate descending
                                               select new TimeOffRequestListViewModel()
                                               {
                                                   Id = tor.Id,
                                                   StartDate = tor.StartDate,
                                                   EndDate = tor.EndDate,
                                                   RejectReason = tor.RejectReason,
                                                   ApprovedStatus = tor.ApprovedStatus,
                                                   ApprovedBy = tor.ApprovedBy,
                                                   EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                   SubmittedOn = tor.CreatedDate,
                                                   TimeOffType = timeoftype,
                                                   TotalHours = tor.TotalHours,
                                                   Duration = tor.Duration
                                               });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();

                    timeOffRequestListViewModel = timeOffRequestListViewModel.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(e => e.EmployeeName.ToLower().Contains(searchTextLower) ||
                    (e.Duration != null && e.Duration.ToLower().Contains(searchTextLower)) ||
                    (e.TimeOffType != null && e.TimeOffType.ToLower().Contains(searchTextLower))
                    );
                }
                timeOffRequestListViewModel = timeOffRequestListViewModel.ApplyFiltering(searchRequest.request.Filters);

                if (!string.IsNullOrEmpty(searchRequest.FromTime) || !string.IsNullOrEmpty(searchRequest.ToTime))
                {
                    if (!string.IsNullOrEmpty(searchRequest.FromTime) && !string.IsNullOrEmpty(searchRequest.ToTime))
                    {
                        TimeSpan dtpFrom = TimeSpan.Parse(searchRequest.FromTime);
                        TimeSpan dtpTo = TimeSpan.Parse(searchRequest.ToTime);
                        double fromTotalhours = dtpFrom.TotalHours;
                        double toTotalhours = dtpTo.TotalHours;
                        timeOffRequestListViewModel = timeOffRequestListViewModel.Where(p => p.TotalHours >= (decimal)fromTotalhours && p.TotalHours <= (decimal)toTotalhours);
                    }
                    else if (!string.IsNullOrEmpty(searchRequest.FromTime) && string.IsNullOrEmpty(searchRequest.ToTime))
                    {
                        TimeSpan dtpFrom = TimeSpan.Parse(searchRequest.FromTime);
                        double totalhours = dtpFrom.TotalHours;
                        timeOffRequestListViewModel = timeOffRequestListViewModel.Where(p => p.TotalHours >= (decimal)totalhours);
                    }
                    else  //(string.IsNullOrEmpty(searchRequest.FromTime) && !string.IsNullOrEmpty(searchRequest.ToTime))
                    {
                        TimeSpan dtpTo = TimeSpan.Parse(searchRequest.ToTime);
                        double totalhours = dtpTo.TotalHours;
                        timeOffRequestListViewModel = timeOffRequestListViewModel.Where(p => p.TotalHours <= (decimal)totalhours);
                    }
                }
                timeOffRequestListViewModelData.Total = timeOffRequestListViewModel.Count();
                timeOffRequestListViewModel = timeOffRequestListViewModel.ApplySorting(searchRequest.request.Sorts);
                timeOffRequestListViewModel = timeOffRequestListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                timeOffRequestListViewModelData.Data = timeOffRequestListViewModel.ToList();
                response.Data = timeOffRequestListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo GetTimeOffRequests - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetTimeOffRequest(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TimeOffRequestViewModel timeOffRequestViewModel = (from tor in db.TimeOffRequest
                                                                   join usr in db.Employee on tor.EmployeeId equals usr.ID
                                                                   where tor.Status != (int)StatusEnum.Deleted
                                                                   && tor.Id == id
                                                                   select new TimeOffRequestViewModel()
                                                                   {
                                                                       Id = tor.Id,
                                                                       EmployeeId = tor.EmployeeId,
                                                                       EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                                       SupervisorId = tor.SupervisorId,
                                                                       StartDate = tor.StartDate,
                                                                       EndDate = tor.EndDate,
                                                                       ReasonId = tor.ReasonId,
                                                                       Description = tor.Description,
                                                                       TotalHours = tor.TotalHours,
                                                                       ApprovedStatus = tor.ApprovedStatus,
                                                                       ApprovedBy = tor.ApprovedBy,
                                                                       RejectReason = tor.RejectReason,
                                                                       CreatedBy = tor.CreatedBy,
                                                                       CreatedDate = tor.CreatedDate,
                                                                       UpdatedBy = tor.UpdatedBy,
                                                                       UpdatedDate = tor.UpdatedDate,
                                                                       Status = tor.Status,
                                                                       Duration = tor.Duration
                                                                   }).FirstOrDefault();
                if (timeOffRequestViewModel != null)
                {
                    string supervisor = "";
                    var supid = db.Employee.Where(x => x.ID == timeOffRequestViewModel.EmployeeId).Select(r => r.SupervisorId).FirstOrDefault();
                    if (supid != null)
                    {
                        supervisor = db.Employee.Where(x => x.ID == supid).Select(r => r.FirstName + " " + r.LastName).FirstOrDefault();
                    }
                    timeOffRequestViewModel.SupervisorName = supervisor;
                    timeOffRequestViewModel.ListOfEmployee = (from u in db.Employee
                                                              //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                              //join r in db.Role on ur.RoleId equals r.RoleId
                                                              //where r.Status == (int)StatusEnum.Active
                                                              where u.Status == (int)StatusEnum.Active
                                                              //&& r.RoleName == "Employee"
                                                              orderby u.FirstName + ' ' + u.LastName ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = u.FirstName + ' ' + u.LastName,
                                                                  Value = u.ID.ToString()
                                                              }).ToList();
                    //timeOffRequestViewModel.ListOfReason = CommonMethods.GetEnumLists<TimeOffReason>();
                    timeOffRequestViewModel.TimeOffRequestDetailViewModels = (from tord in db.TimeOffRequestDetail
                                                                              where tord.TimeOffRequestId == timeOffRequestViewModel.Id
                                                                              orderby tord.CreatedDate ascending
                                                                              select new TimeOffRequestDetailViewModel()
                                                                              {
                                                                                  Id = tord.Id,
                                                                                  TimeOfDay = tord.TimeOfDay,
                                                                                  TimeOffRequestId = tord.TimeOffRequestId,
                                                                                  StartTime = new DateTime().Add(tord.StartTime).ToString("hh:mm tt"),
                                                                                  EndTime = new DateTime().Add(tord.EndTime).ToString("hh:mm tt"),
                                                                                  SubTotal = tord.SubTotal,
                                                                                  SubTotalText = new DateTime().Add(tord.SubTotal).ToString("hh:mm")
                                                                              }).ToList();
                    List<SelectListItem> ListOfReason = CommonMethods.GetEnumLists<TimeOffReason>();
                    List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == timeOffRequestViewModel.EmployeeId).ToList();
                    if (UserPTOVacation == null || UserPTOVacation.Count == 0)
                    {
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                    }
                    else  //if (UserPTOVacation != null && UserPTOVacation.Count > 0)
                    {
                        bool IsPTOPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.PTOPay).Select(p => p.IsPTOPay).FirstOrDefault();
                        bool IsVacationPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.VacationPay).Select(p => p.IsVacationPay).FirstOrDefault();
                        bool IsSickLeavePay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.SickLeavePay).Select(p => p.IsSickLeavePay).FirstOrDefault();
                        if (IsPTOPay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                        }
                        if (IsVacationPay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                        }
                        if (IsSickLeavePay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                        }
                    }
                    List<SelectListItem> paidReason = ListOfReason.Where(p => p.Text.Contains("(Paid)")).OrderBy(p => p.Text).ToList();
                    List<SelectListItem> unPaidReason = ListOfReason.Where(p => p.Text.Contains("(Unpaid)")).OrderBy(p => p.Text).ToList();
                    if (paidReason != null && paidReason.Count > 0)
                    {
                        timeOffRequestViewModel.ListOfReason.AddRange(paidReason);
                    }
                    timeOffRequestViewModel.ListOfReason.AddRange(unPaidReason);
                    response.Data = timeOffRequestViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo GetTimeOffRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public TimeOffRequestViewModel Add(Guid currentUserId)
        {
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
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    List<SelectListItem> employeeList = (from u in db.Employee
                                                         //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                         //join r in db.Role on ur.RoleId equals r.RoleId
                                                         //where r.Status == (int)StatusEnum.Active
                                                         where u.Status == (int)StatusEnum.Active
                                                         //&& r.RoleName == "Employee"
                                                         orderby u.FirstName + ' ' + u.LastName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = u.FirstName + ' ' + u.LastName,
                                                             Value = u.ID.ToString()
                                                         }).ToList();
                    TimeOffRequestViewModel timeOffRequestViewModel = new TimeOffRequestViewModel()
                    {
                        ListOfEmployee = employeeList,
                        //ListOfReason = CommonMethods.GetEnumLists<TimeOffReason>()
                    };
                    return timeOffRequestViewModel;
                }

                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Employee")) // Other User
                {
                    List<SelectListItem> employeeList = (from u in db.Employee
                                                         //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                         //join r in db.Role on ur.RoleId equals r.RoleId
                                                         //where r.Status == (int)StatusEnum.Active
                                                         where u.Status == (int)StatusEnum.Active
                                                         //&& r.RoleName == "Employee"
                                                         orderby u.FirstName + ' ' + u.LastName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = u.FirstName + ' ' + u.LastName,
                                                             Value = u.ID.ToString()
                                                         }).ToList();
                    string supervisor = "";
                    var supid = db.Employee.Where(x => x.ID == currentUserId).Select(r => r.SupervisorId).FirstOrDefault();
                    if (supid != null)
                    {
                        supervisor = db.Employee.Where(x => x.ID == supid).Select(r => r.FirstName + " " + r.LastName).FirstOrDefault();
                    }
                    TimeOffRequestViewModel timeOffRequestViewModel = new TimeOffRequestViewModel()
                    {
                        ListOfEmployee = employeeList,
                        EmployeeId = currentUserId,
                        SupervisorName = supervisor,
                    };
                    List<SelectListItem> ListOfReason = CommonMethods.GetEnumLists<TimeOffReason>();
                    List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == currentUserId).ToList();
                    if (UserPTOVacation == null || UserPTOVacation.Count == 0)
                    {
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                    }
                    else  //if (UserPTOVacation != null && UserPTOVacation.Count > 0)
                    {
                        bool IsPTOPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.PTOPay).Select(p => p.IsPTOPay).FirstOrDefault();
                        bool IsVacationPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.VacationPay).Select(p => p.IsVacationPay).FirstOrDefault();
                        bool IsSickLeavePay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.SickLeavePay).Select(p => p.IsSickLeavePay).FirstOrDefault();
                        if (IsPTOPay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                        }
                        if (IsVacationPay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                        }
                        if (IsSickLeavePay == false)
                        {
                            ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                        }
                    }
                    List<SelectListItem> paidReason = ListOfReason.Where(p => p.Text.Contains("(Paid)")).OrderBy(p => p.Text).ToList();
                    List<SelectListItem> unPaidReason = ListOfReason.Where(p => p.Text.Contains("(Unpaid)")).OrderBy(p => p.Text).ToList();
                    if (paidReason != null && paidReason.Count > 0)
                    {
                        timeOffRequestViewModel.ListOfReason.AddRange(paidReason);
                    }
                    timeOffRequestViewModel.ListOfReason.AddRange(unPaidReason);
                    return timeOffRequestViewModel;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveTimeOffRequest(TimeOffRequestViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    DateTime currentDate = DateTime.Now;
                    TimeOffRequest timeOffRequest;
                    if (request.Id != Guid.Empty) // Update
                    {
                        timeOffRequest = db.TimeOffRequest.Where(p => p.Id == request.Id).FirstOrDefault();
                        timeOffRequest.UpdatedBy = request.UpdatedBy;
                        timeOffRequest.UpdatedDate = currentDate;
                        timeOffRequest.EmployeeId = request.EmployeeId;
                        timeOffRequest.SupervisorId = request.SupervisorId;
                        timeOffRequest.StartDate = request.StartDate;
                        timeOffRequest.EndDate = request.EndDate;
                        timeOffRequest.ReasonId = request.ReasonId;
                        timeOffRequest.Description = request.Description;
                        timeOffRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        timeOffRequest.Duration = request.Duration;
                        timeOffRequest.TotalHours = request.TotalHours;
                        db.Entry(timeOffRequest).State = EntityState.Modified;

                        List<TimeOffRequestDetail> oldTimeOffRequestDetails = db.TimeOffRequestDetail.Where(p => p.TimeOffRequestId == request.Id).ToList();
                        List<Guid> newTimeOffRequestDetailIds = request.TimeOffRequestDetailViewModels.Select(p => p.Id).ToList();
                        List<TimeOffRequestDetail> deleteTimeOffRequestDetailList = oldTimeOffRequestDetails.Where(p => !newTimeOffRequestDetailIds.Any(u => u == p.Id)).ToList();
                        if (deleteTimeOffRequestDetailList != null && deleteTimeOffRequestDetailList.Count > 0)
                        {
                            db.TimeOffRequestDetail.RemoveRange(deleteTimeOffRequestDetailList);
                        }

                        List<Guid> oldTimeOffRequestDetailIds = oldTimeOffRequestDetails.Select(p => p.Id).ToList();
                        List<TimeOffRequestDetailViewModel> updateTimeOffRequestDetails = request.TimeOffRequestDetailViewModels.Where(p => p.Id != Guid.Empty & oldTimeOffRequestDetailIds.Contains(p.Id)).ToList();
                        foreach (var item in updateTimeOffRequestDetails)
                        {
                            TimeOffRequestDetail updateTimeOffRequestDetail = db.TimeOffRequestDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateTimeOffRequestDetail != null)
                            {
                                updateTimeOffRequestDetail.TimeOfDay = item.TimeOfDay;
                                updateTimeOffRequestDetail.StartTime = DateTime.Parse(item.StartTime).TimeOfDay;
                                updateTimeOffRequestDetail.EndTime = DateTime.Parse(item.EndTime).TimeOfDay;
                                updateTimeOffRequestDetail.SubTotal = DateTime.Parse(item.EndTime).TimeOfDay.Subtract(DateTime.Parse(item.StartTime).TimeOfDay);
                            }
                        }
                        db.SaveChanges();

                        List<TimeOffRequestDetail> timeOffRequestDetails = request.TimeOffRequestDetailViewModels.Where(p => p.Id == Guid.Empty).Select(p => new TimeOffRequestDetail
                        {
                            Id = Guid.NewGuid(),
                            TimeOffRequestId = timeOffRequest.Id,
                            StartTime = DateTime.Parse(p.StartTime).TimeOfDay,
                            EndTime = DateTime.Parse(p.EndTime).TimeOfDay,
                            TimeOfDay = p.TimeOfDay,
                            CreatedDate = currentDate
                        }).ToList();
                        if (timeOffRequestDetails != null && timeOffRequestDetails.Count > 0)
                        {
                            db.TimeOffRequestDetail.AddRange(timeOffRequestDetails);
                            db.SaveChanges();
                        }

                    }
                    else // Insert
                    {
                        timeOffRequest = new TimeOffRequest
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = currentDate,
                            Status = (int)StatusEnum.Active
                        };
                        db.TimeOffRequest.Add(timeOffRequest);
                        timeOffRequest.EmployeeId = request.EmployeeId;
                        timeOffRequest.SupervisorId = request.SupervisorId;
                        timeOffRequest.StartDate = request.StartDate;
                        timeOffRequest.EndDate = request.EndDate;
                        timeOffRequest.ReasonId = request.ReasonId;
                        timeOffRequest.Description = request.Description;
                        timeOffRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        timeOffRequest.Duration = request.Duration;
                        timeOffRequest.TotalHours = request.TotalHours;
                        db.SaveChanges();

                        List<TimeOffRequestDetail> timeOffRequestDetails = request.TimeOffRequestDetailViewModels.Select(p => new TimeOffRequestDetail
                        {
                            Id = Guid.NewGuid(),
                            TimeOffRequestId = timeOffRequest.Id,
                            StartTime = DateTime.Parse(p.StartTime).TimeOfDay,
                            EndTime = DateTime.Parse(p.EndTime).TimeOfDay,
                            TimeOfDay = p.TimeOfDay,
                            CreatedDate = currentDate,
                            SubTotal = DateTime.Parse(p.EndTime).TimeOfDay.Subtract(DateTime.Parse(p.StartTime).TimeOfDay)
                        }).ToList();
                        if (timeOffRequestDetails != null && timeOffRequestDetails.Count > 0)
                        {
                            db.TimeOffRequestDetail.AddRange(timeOffRequestDetails);
                            db.SaveChanges();
                        }
                    }

                    response.Message = $"Time Off Request {CommonString.SaveMsg}";
                    response.Data = timeOffRequest.Id;
                    transaction.Commit();

                    _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.TimeOffRequestApproval, timeOffRequest.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"TimeOffRequestRepo  Save - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Time Off Request {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeOnboardingRepo Save - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    TimeOffRequest po = db.TimeOffRequest.FirstOrDefault(p => p.Id == itemId);
                    var empname = db.Employee.FirstOrDefault(r=>r.ID==po.EmployeeId);
                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.TimeOffRequestApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = empname.FirstName +" "+ empname.LastName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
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
                ////using IDbContextTransaction transaction = db.Database.BeginTransaction();
                ////try
                ////{
                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    TimeOffRequest timeOffRequest = db.TimeOffRequest.FirstOrDefault(p => p.Id == request.Id);
                ////    if (timeOffRequest != null)
                ////    {
                ////        timeOffRequest.ApprovedStatus = request.ApprovedStatus;
                ////        timeOffRequest.ApprovedBy = userRequiredInfo.FullName;
                ////        timeOffRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////        db.Entry(timeOffRequest).State = EntityState.Modified;

                ////        if (request.ApprovedStatus == (int)ApprovedStatusEnum.Approved)   // if Approved Then Payroll CurrentBalance of PTO,Vacation & Sick Leave - Total Hours
                ////        {
                ////            List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == timeOffRequest.EmployeeId).ToList();
                ////            if (UserPTOVacation != null || UserPTOVacation.Count > 0)
                ////            {
                ////                switch (timeOffRequest.ReasonId)
                ////                {
                ////                    case (int)TimeOffReason.PTO:
                ////                        UserPTOVacation updatePTOCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.PTOPay && p.IsPTOPay == true);
                ////                        if (updatePTOCurrentBalance != null)
                ////                        {
                ////                            if (updatePTOCurrentBalance.CurrentBalance.HasValue)
                ////                            {
                ////                                updatePTOCurrentBalance.CurrentBalance = updatePTOCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                ////                                db.Entry(updatePTOCurrentBalance).State = EntityState.Modified;
                ////                            }
                ////                        }
                ////                        break;
                ////                    case (int)TimeOffReason.Vacation:
                ////                        UserPTOVacation updateVacationCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.VacationPay && p.IsVacationPay == true);
                ////                        if (updateVacationCurrentBalance != null)
                ////                        {
                ////                            if (updateVacationCurrentBalance.CurrentBalance.HasValue)
                ////                            {
                ////                                updateVacationCurrentBalance.CurrentBalance = updateVacationCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                ////                                db.Entry(updateVacationCurrentBalance).State = EntityState.Modified;
                ////                            }
                ////                        }
                ////                        break;
                ////                    case (int)TimeOffReason.SickLeave:
                ////                        UserPTOVacation updateSickCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.SickLeavePay && p.IsSickLeavePay == true);
                ////                        if (updateSickCurrentBalance != null)
                ////                        {
                ////                            if (updateSickCurrentBalance.CurrentBalance.HasValue)
                ////                            {
                ////                                updateSickCurrentBalance.CurrentBalance = updateSickCurrentBalance.CurrentBalance.Value - timeOffRequest.TotalHours;
                ////                                db.Entry(updateSickCurrentBalance).State = EntityState.Modified;
                ////                            }
                ////                        }
                ////                        break;
                ////                }
                ////            }
                ////        }

                ////        db.SaveChanges();
                ////        response.Message = $"Time Off Request status changed  to {approvedStatusText} successfully.";

                ////        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\TimeOffRequest.html";
                ////        string readdata = File.ReadAllText(path);
                ////        var body = "";
                ////        string replaceReason = Regex.Replace(readdata, "@TimeOffRequest_Review", approvedStatusText);
                ////        var employee = db.Users.FirstOrDefault(p => p.ID == timeOffRequest.EmployeeId);

                ////        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////        {
                ////            var approved = " The Time Off Request <b>" + employee.FirstName + " " + employee.LastName + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////            body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////        }
                ////        else
                ////        {
                ////            string rejectReason = request.RejectReason;
                ////            var rejected = " The Time Off Request <b>" + employee.FirstName + " " + employee.LastName + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////        }

                ////        string subject = "Time Off Request Review";
                ////        var review = db.EmailNoticeRecipients.Where(p => p.Action == "TimeOffRequest").Select(p => p.Emails).FirstOrDefault();
                ////        //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////        BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////        //SendEmail(review, subject, body, "Rogue Energy Service");
                ////    }
                ////    else
                ////    {
                ////        response.Message = CommonString.NoRecordFound;
                ////        response.Code = (int)HttpStatusCode.NotFound;
                ////    }
                ////    transaction.Commit();
                ////}
                ////catch (Exception ex)
                ////{
                ////    transaction.Rollback();
                ////    _logger.LogError($"TimeOffRequestRepo ChangeApprovedStatus - {ex}");
                ////    response.Code = (int)HttpStatusCode.InternalServerError;
                ////    response.Message = CommonString.InternalServerError;
                ////    return response;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Time Off Request.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel DeleteTimeOffRequest(Guid id, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    TimeOffRequest timeOffRequest = db.TimeOffRequest.FirstOrDefault(p => p.Id == id);
                    if (timeOffRequest != null)
                    {
                        timeOffRequest.Status = (int)StatusEnum.Deleted;
                        timeOffRequest.UpdatedBy = currentUserId;
                        timeOffRequest.UpdatedDate = DateTime.Now;
                        db.Entry(timeOffRequest).State = EntityState.Modified;

                        if (timeOffRequest.ApprovedStatus == (int)ApprovedStatusEnum.Approved)   // if Approved Then  Total Hours + Payroll CurrentBalance of PTO,Vacation & Sick Leave
                        {
                            List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == timeOffRequest.EmployeeId).ToList();
                            if (UserPTOVacation != null || UserPTOVacation.Count > 0)
                            {
                                //var totalHourMinSpan = TimeSpan.FromHours(Convert.ToDouble(timeOffRequest.TotalHours));
                                //int hours = totalHourMinSpan.Hours;
                                //int minuntes = totalHourMinSpan.Minutes;
                                switch (timeOffRequest.ReasonId)
                                {
                                    case (int)TimeOffReason.PTO:
                                        UserPTOVacation updatePTOCurrentBalance = UserPTOVacation.FirstOrDefault(p => p.PayType == (int)PayrollEnums.PayType.PTOPay && p.IsPTOPay == true);
                                        if (updatePTOCurrentBalance != null)
                                        {
                                            if (updatePTOCurrentBalance.CurrentBalance.HasValue)
                                            {
                                                updatePTOCurrentBalance.CurrentBalance = updatePTOCurrentBalance.CurrentBalance.Value + timeOffRequest.TotalHours;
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
                                                updateVacationCurrentBalance.CurrentBalance = updateVacationCurrentBalance.CurrentBalance.Value + timeOffRequest.TotalHours;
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
                                                updateSickCurrentBalance.CurrentBalance = updateSickCurrentBalance.CurrentBalance.Value + timeOffRequest.TotalHours;
                                                db.Entry(updateSickCurrentBalance).State = EntityState.Modified;
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        db.SaveChanges();
                        response.Message = $"Time Off Request {CommonString.DeleteMsg}";
                        response.Data = timeOffRequest.Id;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"TimeOffRequestRepo ChangeApprovedStatus - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = CommonString.InternalServerError;
                    return response;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo DeleteTimeOffRequest - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetReasonsByEmployeeId(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string supervisor = "";
                var supId = db.Employee.Where(x => x.ID == employeeId).Select(r => r.SupervisorId).FirstOrDefault();
                if (supId != null)
                {
                    supervisor = db.Employee.Where(x => x.ID == supId).Select(r => r.FirstName + " " + r.LastName).FirstOrDefault();
                }
                GetReasonAndSupervisorByEmployee data = new GetReasonAndSupervisorByEmployee()
                {
                    Supervisor = supervisor
                };
                List<SelectListItem> ListOfReason = CommonMethods.GetEnumLists<TimeOffReason>();
                List<UserPTOVacation> UserPTOVacation = db.UserPTOVacation.Where(p => p.UserId == employeeId).ToList();
                if (UserPTOVacation == null || UserPTOVacation.Count == 0)
                {
                    ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                    ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                    ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                }
                else  // if (UserPTOVacation != null && UserPTOVacation.Count > 0)
                {
                    bool IsPTOPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.PTOPay).Select(p => p.IsPTOPay).FirstOrDefault();
                    bool IsVacationPay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.VacationPay).Select(p => p.IsVacationPay).FirstOrDefault();
                    bool IsSickLeavePay = UserPTOVacation.Where(p => p.PayType == (int)PayrollEnums.PayType.SickLeavePay).Select(p => p.IsSickLeavePay).FirstOrDefault();
                    if (IsPTOPay == false)
                    {
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.PTO).ToString()).ToList();
                    }
                    if (IsVacationPay == false)
                    {
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.Vacation).ToString()).ToList();
                    }
                    if (IsSickLeavePay == false)
                    {
                        ListOfReason = ListOfReason.Where(p => p.Value != ((int)TimeOffReason.SickLeave).ToString()).ToList();
                    }
                }
                List<SelectListItem> paidReason = ListOfReason.Where(p => p.Text.Contains("(Paid)")).OrderBy(p => p.Text).ToList();
                List<SelectListItem> unPaidReason = ListOfReason.Where(p => p.Text.Contains("(Unpaid)")).OrderBy(p => p.Text).ToList();
                if (paidReason != null && paidReason.Count > 0)
                {
                    data.ListOfReason.AddRange(paidReason);
                }
                data.ListOfReason.AddRange(unPaidReason);
                response.Data = data;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo GetReasonsByEmployeeId - {ex}");
                response.Message = CommonString.InternalServerError;
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel TimeOffRequestEmployeeNameFilter(Guid currentUserId)
        {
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
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from tor in db.TimeOffRequest
                                    join usr in db.Employee on tor.EmployeeId equals usr.ID
                                    where tor.Status != (int)StatusEnum.Deleted
                                    && (currentUserId != Guid.Empty ? tor.EmployeeId == currentUserId : true)
                                    orderby tor.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = usr.FirstName + ' ' + usr.LastName,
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
                    response.Message = " TimeOffRequestEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo TimeOffRequestEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TimeOffRequestEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel TimeOffRequestTimeOffTypeFilter(Guid currentUserId)
        {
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
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    currentUserId = Guid.Empty;
                }
                var ListOfFilter = (from tor in db.TimeOffRequest
                                    join usr in db.Employee on tor.EmployeeId equals usr.ID
                                    where tor.Status != (int)StatusEnum.Deleted
                                    && (currentUserId != Guid.Empty ? tor.EmployeeId == currentUserId : true)
                                    let timeoftype = (CommonMethods.GetEnumDescription<TimeOffReason>(tor.ReasonId)).Replace("(Paid)", "").Replace("(Unpaid)", "").Trim()
                                    orderby tor.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = timeoftype,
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
                    response.Message = " TimeOffRequestTimeOffTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TimeOffRequestRepo TimeOffRequestTimeOffTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TimeOffRequestTimeOffTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
