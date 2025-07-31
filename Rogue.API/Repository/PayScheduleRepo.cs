using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
using static Rogue.Common.Enums.PayrollEnums;

namespace Rogue.API.Repository
{
    public interface IPayScheduleRepo
    {
        /// <summary>
        /// Get all pay schedule from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPaySchedule(SearchRequestModel searchRequest);

        /// <summary>
        /// Get pay schedule by perticular pay schedule id from database.
        /// </summary>
        /// <param name="payScheduleId">The PaySchedule identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPaySchedule(Guid payScheduleId);

        /// <summary>
        /// Insert or update pay schedule in database.
        /// </summary>
        /// <param name="request"><see cref="PayScheduleViewModel"/>The PaySchedule model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePaySchedule(PayScheduleViewModel request);

        /// <summary>
        /// Delete pay schedule by perticular pay schedule id from database.
        /// </summary>
        /// <param name="payScheduleId">The PaySchedule identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePaySchedule(Guid payScheduleId);

        /// <summary>
        /// Check pay schedule duplicate exist or not in database
        /// </summary>
        /// <param name="PayScheduleName">The pay schedule name identifier.</param>
        /// <param name="payScheduleId">The pay schedule identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicatePaySchedule(string PayScheduleName, Guid payScheduleId);

        /// <summary>
        /// Get perticular pay schedule employee list
        /// </summary>
        /// <param name="payScheduleId">The pay schedule identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeAssignedList(Guid payScheduleId);
    }
    public class PayScheduleRepo : IPayScheduleRepo
    {
        private readonly ILogger<PayScheduleRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonRepo;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public PayScheduleRepo(ILogger<PayScheduleRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, ICommonRepo commonRepo, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _commonRepo = commonRepo;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllPaySchedule(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PayScheduleViewModelData payScheduleViewModelData = new PayScheduleViewModelData();
                IQueryable<PayScheduleViewModel> payScheduleViewModels = (from a in db.PaySchedule
                                                                          where a.Status != (int)StatusEnum.Deleted
                                                                          orderby a.CreatedDate descending
                                                                          select new PayScheduleViewModel()
                                                                          {
                                                                              PayScheduleId = a.PayScheduleId,
                                                                              BeginningNextPayPeriodDate = a.BeginningNextPayPeriodDate,
                                                                              PayFrequency = a.PayFrequency,
                                                                              PayFrequencyName = CommonMethods.GetEnumDescription<PaySchedulePayFrequency>(a.PayFrequency),
                                                                              IsDefaultPaySchedule = a.IsDefaultPaySchedule,
                                                                              NextPaydayDate = a.NextPaydayDate,
                                                                              PayrollEndDate = a.PayrollEndDate,
                                                                              PayScheduleName = a.PayScheduleName,
                                                                              Default = a.IsDefaultPaySchedule == true ? "Yes" : "No",
                                                                              CreatedBy = a.CreatedBy,
                                                                              CreatedDate = a.CreatedDate,
                                                                              UpdatedBy = a.UpdatedBy,
                                                                              UpdatedDate = a.UpdatedDate,
                                                                              EmployeeAssigned = (from u in db.Employee
                                                                                                  //join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                                                                                  //from ua in aa.DefaultIfEmpty()
                                                                                                  join sp in db.Employee on u.SupervisorId equals sp.ID into bb
                                                                                                  from sp in bb.DefaultIfEmpty()
                                                                                                  join d in db.Employee on u.AssignedToId equals d.ID into dd
                                                                                                  from atid in dd.DefaultIfEmpty()
                                                                                                  join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                                                                  from et in ett.DefaultIfEmpty()
                                                                                                  //join r in db.Role on ua.RoleId equals r.RoleId
                                                                                                  join p in db.EmployeePayrollSetting on u.ID equals p.EmployeeId
                                                                                                  where p.PayScheduleId == a.PayScheduleId
                                                                                                  //where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                                                                                  where u.Status == (int)StatusEnum.Active
                                                                                                  select u.ID).Count(),
                                                                              Status = a.Status,
                                                                          });

                List<PayScheduleViewModel> paySchedules = payScheduleViewModels.ToList();
                foreach (var item in paySchedules)
                {
                    int PayFrequencyDay = item.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? 6 : 13;
                    if (DateTime.Now.Date > item.BeginningNextPayPeriodDate.AddDays(PayFrequencyDay).Date)
                    {
                        item.PayrollEndDate = item.BeginningNextPayPeriodDate.AddDays(PayFrequencyDay);
                        item.CurrentPayScheduleStartDate = item.BeginningNextPayPeriodDate.AddDays(PayFrequencyDay + 1);
                        item.CurrentPayScheduleEndDate = item.CurrentPayScheduleStartDate.Value.AddDays(PayFrequencyDay);
                        int dayDifference = (item.NextPaydayDate.Value.Date - item.PayrollEndDate.Value.Date).Days;
                        item.CurrentPaySchedulePaydayDate = item.CurrentPayScheduleEndDate.Value.AddDays(dayDifference);
                        int i = 1;
                        while (DateTime.Now.Date > item.PayrollEndDate.Value)
                        {
                            item.PayrollEndDate = item.PayrollEndDate.Value.AddDays(PayFrequencyDay + 1);
                            item.CurrentPayScheduleStartDate = item.BeginningNextPayPeriodDate.AddDays(i * (PayFrequencyDay + 1));
                            item.CurrentPayScheduleEndDate = item.CurrentPayScheduleStartDate.Value.AddDays(PayFrequencyDay);
                            item.CurrentPaySchedulePaydayDate = item.CurrentPayScheduleEndDate.Value.AddDays(dayDifference);
                            i++;
                        }
                    }
                    else
                    {
                        item.CurrentPayScheduleStartDate = item.BeginningNextPayPeriodDate;
                        item.PayrollEndDate = item.BeginningNextPayPeriodDate.AddDays(PayFrequencyDay);
                        item.CurrentPayScheduleEndDate = item.CurrentPayScheduleStartDate.Value.AddDays(PayFrequencyDay);
                        int dayDifference = (item.NextPaydayDate.Value.Date - item.PayrollEndDate.Value.Date).Days;
                        item.CurrentPaySchedulePaydayDate = item.CurrentPayScheduleEndDate.Value.AddDays(dayDifference);
                    }
                }
                payScheduleViewModels = paySchedules.AsQueryable<PayScheduleViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    List<PayScheduleViewModel> payScheduleViews = payScheduleViewModels.ToList();

                    string searchTextLower = searchRequest.searchText.ToLower();
                    payScheduleViewModels = payScheduleViews.AsQueryable<PayScheduleViewModel>().Where(e => e.PayScheduleName.ToLower().Contains(searchTextLower) ||
                    (e.PayFrequencyName != null && e.PayFrequencyName.ToLower().Contains(searchTextLower)) ||
                    (e.Default != null && e.Default.ToLower().Contains(searchTextLower)) ||
                    (e.EmployeeAssigned.ToString().Contains(searchTextLower))
                    );
                }

                payScheduleViewModels = payScheduleViewModels.ApplyFiltering(searchRequest.request.Filters);
                payScheduleViewModelData.Total = payScheduleViewModels.Count();
                payScheduleViewModels = payScheduleViewModels.ApplySorting(searchRequest.request.Sorts);
                payScheduleViewModels = payScheduleViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                payScheduleViewModelData.Data = payScheduleViewModels.ToList();

                response.Data = payScheduleViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo GetAllPaySchedule - {ex}");
                return null;
            }
        }
        public ApiResponseModel GetPaySchedule(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PayScheduleViewModel payScheduleViewModel = (from a in db.PaySchedule
                                                             where a.Status != (int)StatusEnum.Deleted
                                                              && a.PayScheduleId == payScheduleId
                                                             select new PayScheduleViewModel()
                                                             {
                                                                 PayScheduleId = a.PayScheduleId,
                                                                 BeginningNextPayPeriodDate = a.BeginningNextPayPeriodDate,
                                                                 PayFrequency = a.PayFrequency,
                                                                 IsDefaultPaySchedule = a.IsDefaultPaySchedule,
                                                                 NextPaydayDate = a.NextPaydayDate,
                                                                 PayrollEndDate = a.PayrollEndDate,
                                                                 PayScheduleName = a.PayScheduleName,
                                                                 CreatedBy = a.CreatedBy,
                                                                 CreatedDate = a.CreatedDate,
                                                                 UpdatedBy = a.UpdatedBy,
                                                                 UpdatedDate = a.UpdatedDate,
                                                                 Status = a.Status,
                                                             }).FirstOrDefault();
                if (payScheduleViewModel != null)
                {
                    response.Data = payScheduleViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo GetPaySchedule - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SavePaySchedule(PayScheduleViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PaySchedule paySchedule;
                int PayFrequencyDay = request.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? 6 : 13;
                if (request.PayScheduleId != Guid.Empty)//Update
                {
                    paySchedule = db.PaySchedule.FirstOrDefault(p => p.PayScheduleId == request.PayScheduleId);
                    paySchedule.UpdatedBy = request.UpdatedBy;
                    paySchedule.UpdatedDate = request.UpdatedDate;
                    db.Entry(paySchedule).State = EntityState.Modified;
                }
                else //Insert
                {
                    paySchedule = new PaySchedule
                    {
                        PayScheduleId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active,
                    };
                    db.PaySchedule.Add(paySchedule);
                }

                paySchedule.BeginningNextPayPeriodDate = request.BeginningNextPayPeriodDate;
                paySchedule.NextPaydayDate = request.NextPaydayDate;
                paySchedule.CurrentPayScheduleStartDate = request.BeginningNextPayPeriodDate;
                paySchedule.CurrentPayScheduleEndDate = request.BeginningNextPayPeriodDate.AddDays(PayFrequencyDay);
                paySchedule.PayScheduleName = request.PayScheduleName;
                paySchedule.PayFrequency = request.PayFrequency;
                paySchedule.PayrollEndDate = request.PayrollEndDate;
                if (request.IsDefaultPaySchedule == true)
                {
                    db.LoadStoredProc("dbo.UpdateDefaultAllPaySchedule")
                   .ExecuteStoredProc((handler) =>
                   {
                   });
                }
                paySchedule.IsDefaultPaySchedule = request.IsDefaultPaySchedule;
                db.SaveChanges();

                PayScheduleDetail payScheduleDetail = new PayScheduleDetail();
                payScheduleDetail.PayScheduleId = paySchedule.PayScheduleId;
                payScheduleDetail.PayScheduleStartDate = paySchedule.CurrentPayScheduleStartDate.Value;
                payScheduleDetail.PayScheduleEndDate = paySchedule.CurrentPayScheduleEndDate.Value;

                _commonRepo.SaveOrUpdatePayScheduleDetail(payScheduleDetail);

                response.Message = $"Pay Schedule {CommonString.SaveMsg}";
                response.Data = paySchedule.PayScheduleId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo SavePaySchedule - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PaySchedule {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeletePaySchedule(Guid payScheduleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PaySchedule paySchedule = db.PaySchedule.FirstOrDefault(p => p.PayScheduleId == payScheduleId);
                if (paySchedule != null)
                {

                    paySchedule.Status = (int)StatusEnum.Deleted;
                    db.Entry(paySchedule).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Pay Schedule {CommonString.DeleteMsg}";
                    response.Data = paySchedule.PayScheduleId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo DeletePaySchedule - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicatePaySchedule(string PayScheduleName, Guid payScheduleId)
        {
            try
            {
                bool Isdup = false;
                if (payScheduleId != Guid.Empty)
                    Isdup = db.PaySchedule.Any(p => p.PayScheduleId != payScheduleId && p.PayScheduleName == PayScheduleName && p.Status == (int)StatusEnum.Active);
                else
                    Isdup = db.PaySchedule.Any(p => p.PayScheduleName == PayScheduleName && p.Status == (int)StatusEnum.Active);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo IsDuplicatePaySchedule - {ex}");
                return false;
            }
        }

        public ApiResponseModel GetEmployeeAssignedList(Guid payScheduleId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<PayScheduleAssignedEmployeeListViewModel> model = (from u in db.Employee
                                                                        //join ua in db.UserRoleMapping on u.ID equals ua.UserId into aa
                                                                        //from ua in aa.DefaultIfEmpty()
                                                                        join sp in db.Employee on u.SupervisorId equals sp.ID into bb
                                                                        from sp in bb.DefaultIfEmpty()
                                                                        join d in db.Employee on u.AssignedToId equals d.ID into dd
                                                                        from atid in dd.DefaultIfEmpty()
                                                                        join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId into ett
                                                                        from et in ett.DefaultIfEmpty()
                                                                        //join r in db.Role on ua.RoleId equals r.RoleId
                                                                        join p in db.EmployeePayrollSetting on u.ID equals p.EmployeeId
                                                                        where p.PayScheduleId == payScheduleId
                                                                        //where r.Status == (int)StatusEnum.Active && r.RoleName == "Employee"
                                                                        where u.Status == (int)StatusEnum.Active
                                                                        select new PayScheduleAssignedEmployeeListViewModel()
                                                                        {
                                                                            EmployeeName = u.FirstName + ' ' + u.LastName,
                                                                            EmployeeTitle = et.EmployeeTitleName
                                                                        }).ToList();
                response.Data = model;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PayScheduleRepo GetEmployeeAssignedList - {ex}");
                return null;
            }
        }
    }
}
