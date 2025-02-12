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
using static Rogue.Common.Enums.PayrollEnums;

namespace Rogue.API.Repository
{
    public interface IClockInClockOutRepo
    {
        /// <summary>
        /// Get all clock in clock out from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllClockInClockOut(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Insert or update clock in clock out in database.
        /// </summary>
        /// <param name="request"><see cref="ClockInClockOutModel"/>The ClockInClockOut model.</param>
        /// <param name="changesMadeBy">Current user login username</param>
        /// <param name="currentUserId">Current user login userid</param>
        /// <returns></returns>
        ApiResponseModel Save(ClockInClockOutModel request, string changesMadeBy, string currentUserId);

        /// <summary>
        /// Change clock in clock out status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Delete clock in clock out by perticular clock in clock out id from database.
        /// </summary>
        /// <param name="Id">The ClockInClockOut identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Delete(long Id);

        /// <summary>
        /// Get clock in clock out by perticular clock in clock out id from database.
        /// </summary>
        /// <param name="Id">The ClockInClockOut identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetById(long Id);

        /// <summary>
        /// Fill Users based on his Supervisor
        /// </summary>
        /// <param name="Id">The SupervisorName identifier.</param>
        /// <returns></returns>
        ApiResponseModel FillSupervisorName(Guid Id);

        /// <summary>
        /// This is use for grid column clock in clock out employee name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ClockInClockOutEmployeeNameFilter();

        /// <summary>
        /// This is use for grid column clock in clock out supervisor dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ClockInClockOutSupervisorFilter();
    }

    public class ClockInClockOutRepo : IClockInClockOutRepo
    {
        private readonly ILogger<ClockInClockOutRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        public ClockInClockOutRepo(ILogger<ClockInClockOutRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper)
        {
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
        }

        public ApiResponseModel GetAllClockInClockOut(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ClockInClockOutViewData ClockInClockOutViewModelData = new ClockInClockOutViewData();

                DateTime? FromDateST;
                DateTime? ToDateEd;
                if (searchRequest.DueDateStart != null && searchRequest.DueDateStart != DateTime.MinValue)
                    FromDateST = searchRequest.DueDateStart;
                else
                    FromDateST = null;
                if (searchRequest.DueDateEnd != null && searchRequest.DueDateEnd != DateTime.MinValue)
                    ToDateEd = searchRequest.DueDateEnd;
                else
                    ToDateEd = null;

                IQueryable<ClockInClockOutViewModel> ClockInClockOuts = (from e in db.EmployeeClockInClockOut
                                                                         join u in db.Users on e.EmployeeId equals u.ID
                                                                         where e.Status != (int)StatusEnum.Deleted && (searchRequest.UserId != Guid.Empty ? e.EmployeeId == searchRequest.UserId : true)
                                                                         && ((FromDateST == null && ToDateEd == null) || ((e.JobDate >= FromDateST && e.JobDate <= ToDateEd)))
                                                                         orderby e.JobDate descending
                                                                         select new ClockInClockOutViewModel()
                                                                         {
                                                                             Id = e.Id,
                                                                             JobDate = e.JobDate,
                                                                             EmployeeName = u.FirstName.Trim() + ' ' + u.LastName.Trim(),
                                                                             SupervisorName = (from u in db.Users
                                                                                               join sup in db.Users on u.ID equals sup.SupervisorId
                                                                                               where sup.ID == e.EmployeeId
                                                                                               select u.FirstName + " " + u.LastName).FirstOrDefault(),
                                                                             StartTime = DateTime.Today.Add(e.StartTime).ToString("hh:mm tt"),
                                                                             BreakStartTime = e.BreakStartTime != null ? DateTime.Today.Add((TimeSpan)e.BreakStartTime).ToString("hh:mm tt") : "",
                                                                             BreakEndTime = e.BreakEndTime != null ? DateTime.Today.Add((TimeSpan)e.BreakEndTime).ToString("hh:mm tt") : "",
                                                                             EndTime = DateTime.Today.Add(e.EndTime).ToString("hh:mm tt"),
                                                                             TotalHours = DateTime.Today.Add(((e.EndTime - e.StartTime) - (e.BreakEndTime.Value - e.BreakStartTime.Value))).ToString("HH:mm"),
                                                                             Description = e.Description,
                                                                             Status = e.Status,
                                                                             ApprovedStatus = e.ApprovedStatus,
                                                                             ApprovedBy = e.ApprovedBy,
                                                                             RejectReason = e.RejectReason
                                                                         });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    ClockInClockOuts = ClockInClockOuts.Where(e => e.EmployeeName.Trim().ToLower().Contains(searchRequest.searchText.Trim().ToLower()) || e.SupervisorName.Trim().ToLower().Contains(searchRequest.searchText.Trim().ToLower()));
                }
                ClockInClockOuts = ClockInClockOuts.ApplyFiltering(searchRequest.request.Filters);
                ClockInClockOutViewModelData.Total = ClockInClockOuts.Count();
                ClockInClockOuts = ClockInClockOuts.ApplySorting(searchRequest.request.Sorts);
                ClockInClockOuts = ClockInClockOuts.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                ClockInClockOutViewModelData.Data = ClockInClockOuts.ToList();

                response.Data = ClockInClockOutViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo GetAllClockInClockOut - {ex}");

                return null;
            }
        }

        public ApiResponseModel GetById(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ClockInClockOutModel clockInClockOutModelModel = (from a in db.EmployeeClockInClockOut
                                                                  join b in db.Users on a.EmployeeId equals b.ID into bb
                                                                  from emp in bb.DefaultIfEmpty()
                                                                  where a.Status != (int)StatusEnum.Deleted
                                                                  && a.Id == Id
                                                                  select new ClockInClockOutModel()
                                                                  {
                                                                      Id = a.Id,
                                                                      JobDate = a.JobDate,
                                                                      EmployeeId = a.EmployeeId,
                                                                      EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                      StartTime = new DateTime().Add(a.StartTime).ToString("hh:mm tt"),
                                                                      EndTime = new DateTime().Add(a.EndTime).ToString("hh:mm tt"),
                                                                      BreakStartTime = a.BreakStartTime != null ? new DateTime().Add(a.BreakStartTime.Value).ToString("hh:mm tt") : null,
                                                                      BreakEndTime = a.BreakEndTime != null ? new DateTime().Add(a.BreakEndTime.Value).ToString("hh:mm tt") : null,
                                                                      Description = a.Description,
                                                                      CreatedBy = a.CreatedBy,
                                                                      CreatedDate = a.CreatedDate,
                                                                      UpdatedBy = a.UpdatedBy,
                                                                      UpdatedDate = a.UpdatedDate,
                                                                      Status = a.Status
                                                                  }).FirstOrDefault();
                if (clockInClockOutModelModel != null)
                {
                    clockInClockOutModelModel.ListOfEmployee = (from u in db.Users
                                                                join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                                join r in db.Role on ur.RoleId equals r.RoleId
                                                                where r.Status == (int)StatusEnum.Active
                                                                where u.Status == (int)StatusEnum.Active
                                                                && r.RoleName == "Employee"
                                                                orderby u.FirstName + ' ' + u.LastName
                                                                select new SelectListItem()
                                                                {
                                                                    Text = u.FirstName + ' ' + u.LastName,
                                                                    Value = u.ID.ToString()
                                                                }).ToList();
                    clockInClockOutModelModel.SupervisorName = (from u in db.Users
                                                                join sup in db.Users on u.ID equals sup.SupervisorId
                                                                where sup.ID == clockInClockOutModelModel.EmployeeId
                                                                select u.FirstName + " " + u.LastName).FirstOrDefault();

                    response.Data = clockInClockOutModelModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo GetById - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ClockInClockOutModel itemClassViewModel = new ClockInClockOutModel
                {
                    ListOfEmployee = (from u in db.Users
                                      join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                      join r in db.Role on ur.RoleId equals r.RoleId
                                      where r.Status == (int)StatusEnum.Active
                                      where u.Status == (int)StatusEnum.Active
                                      && r.RoleName == "Employee"
                                      orderby u.FirstName + ' ' + u.LastName
                                      select new SelectListItem()
                                      {
                                          Text = u.FirstName + ' ' + u.LastName,
                                          Value = u.ID.ToString()
                                      }).ToList()
                };
                if (itemClassViewModel != null)
                {
                    response.Data = itemClassViewModel;
                    response.Message = "Add successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add failed.";
            }
            return response;
        }

        #region Save Code Commented For Another Entry After 12 AM 

        //public ApiResponseModel Save(ClockInClockOutModel request, string changesMadeBy, string currentUserId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        var jobticketEmployee = (from je in db.JobTicketEmployeeDetail
        //                                 join j in db.JobTicket on je.JobTicketId equals j.JobTicketId
        //                                 join e in db.Users on je.EmployeeId equals e.ID into aa
        //                                 from e in aa.DefaultIfEmpty()
        //                                 where j.JobDate.Date == request.JobDate.Date && je.EmployeeId == request.EmployeeId && ((je.Starttime != null && je.Starttime < DateTime.Parse(request.EndTime).TimeOfDay) && (je.Endtime != null && je.Endtime > DateTime.Parse(request.StartTime).TimeOfDay))
        //                                 select new
        //                                 {
        //                                     JobTicketId = j.JobTicketId,
        //                                     EmployeeName = e.FirstName + " " + e.LastName
        //                                 }).FirstOrDefault();
        //        if (jobticketEmployee != null && Guid.Parse(Convert.ToString(jobticketEmployee.JobTicketId)) != Guid.Empty)
        //        {
        //            response.Message = $"Hours entered for user '{jobticketEmployee.EmployeeName}' conflicts with Job Ticket entry";
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            return response;
        //        }
        //        EmployeeClockInClockOut employeeClockInClockOut;
        //        if (request.Id > 0)//Update
        //        {
        //            employeeClockInClockOut = db.EmployeeClockInClockOut.FirstOrDefault(p => p.Id == request.Id);
        //            employeeClockInClockOut.UpdatedBy = request.UpdatedBy;
        //            employeeClockInClockOut.UpdatedDate = request.UpdatedDate;
        //            db.Entry(employeeClockInClockOut).State = EntityState.Modified;


        //            var PayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
        //            if (PayScheduleId != Guid.Empty)
        //            {
        //                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == PayScheduleId).FirstOrDefault();
        //                if (paySchedule != null)
        //                {
        //                    var payScheduleDetailId = (from p in db.PayScheduleDetail
        //                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= request.JobDate && p.PayScheduleEndDate >= request.JobDate)
        //                                               orderby p.PayScheduleStartDate descending
        //                                               select new
        //                                               {
        //                                                   p.Id
        //                                               }).FirstOrDefault();
        //                    if (payScheduleDetailId != null)
        //                    {
        //                        var TotalTime = DateTime.Parse(request.EndTime).Subtract(DateTime.Parse(request.StartTime));
        //                        var deleteJobTicketEmployeeHours = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == employeeClockInClockOut.EmployeeId && p.ClockInClockOutId == request.Id).ToList();
        //                        if (deleteJobTicketEmployeeHours != null)
        //                        {
        //                            decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false && p.ClockInClockOutId != request.Id).Sum(p => p.Hours);
        //                            var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;

        //                            if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
        //                            {


        //                                decimal remainingHours = totalFrequency - totalHoursOfEmployee;
        //                                if (remainingHours < TotalTime.Hours)
        //                                {
        //                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
        //                                    if (jobTicketEmployeeHours != null)
        //                                    {
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = remainingHours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
        //                                    }
        //                                    else
        //                                    {
        //                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                        jobTicketEmployeeHours.Id = new Guid();
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = remainingHours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                                    }

        //                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
        //                                    if (jobTicketEmployeeHoursOvertime != null)
        //                                    {
        //                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHoursOvertime.Hours = TotalTime.Hours - remainingHours;
        //                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
        //                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
        //                                    }
        //                                    else
        //                                    {
        //                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
        //                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
        //                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHoursOvertime.Hours = TotalTime.Hours - remainingHours;
        //                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
        //                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
        //                                    if (jobTicketEmployeeHours != null)
        //                                    {
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
        //                                    }
        //                                    else
        //                                    {
        //                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                        jobTicketEmployeeHours.Id = new Guid();
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                                    }
        //                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
        //                                }
        //                            }
        //                            else
        //                            {
        //                                if (totalHoursOfEmployee == totalFrequency)
        //                                {
        //                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
        //                                    if (jobTicketEmployeeHoursOvertime != null)
        //                                    {
        //                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHoursOvertime.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
        //                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
        //                                    }
        //                                    else
        //                                    {
        //                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
        //                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
        //                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHoursOvertime.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
        //                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
        //                                    }
        //                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false));
        //                                }
        //                                else
        //                                {
        //                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
        //                                    if (jobTicketEmployeeHours != null)
        //                                    {
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
        //                                    }
        //                                    else
        //                                    {
        //                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                        jobTicketEmployeeHours.Id = new Guid();
        //                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                        jobTicketEmployeeHours.Hours = TotalTime.Hours;
        //                                        jobTicketEmployeeHours.IsOverTime = false;
        //                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                                    }
        //                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        else //Insert
        //        {
        //            employeeClockInClockOut = new EmployeeClockInClockOut
        //            {
        //                CreatedBy = request.CreatedBy,
        //                CreatedDate = request.CreatedDate,
        //                Status = (int)StatusEnum.Active,
        //                ApprovedStatus = (int)ApprovedStatusEnum.Pending
        //            };
        //            db.EmployeeClockInClockOut.Add(employeeClockInClockOut);
        //        }
        //        employeeClockInClockOut.JobDate = request.JobDate;
        //        employeeClockInClockOut.EmployeeId = request.EmployeeId;
        //        employeeClockInClockOut.StartTime = DateTime.Parse(request.StartTime).TimeOfDay; // TimeSpan.Parse(request.StartTime.Replace(" AM", "").Replace(" PM", ""));
        //        employeeClockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
        //        employeeClockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
        //        employeeClockInClockOut.EndTime = DateTime.Parse(request.EndTime).TimeOfDay;
        //        employeeClockInClockOut.Description = request.Description;
        //        db.SaveChanges();

        //        if (request.Id == 0)
        //        {
        //            var employeePayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
        //            if (employeePayScheduleId != Guid.Empty)
        //            {
        //                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId).FirstOrDefault();
        //                if (paySchedule != null)
        //                {
        //                    var payScheduleDetailId = (from p in db.PayScheduleDetail
        //                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= request.JobDate && p.PayScheduleEndDate >= request.JobDate)
        //                                               orderby p.PayScheduleStartDate descending
        //                                               select new
        //                                               {
        //                                                   p.Id
        //                                               }).FirstOrDefault();

        //                    if (payScheduleDetailId != null && payScheduleDetailId.Id != Guid.Empty)
        //                    {
        //                        decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
        //                        var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;

        //                        if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
        //                        {
        //                            decimal remainingHours = totalFrequency - totalHoursOfEmployee;
        //                            if (remainingHours < (employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours))
        //                            {
        //                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                jobTicketEmployeeHours.Id = new Guid();
        //                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                jobTicketEmployeeHours.Hours = remainingHours;
        //                                jobTicketEmployeeHours.IsOverTime = false;
        //                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

        //                                JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
        //                                jobTicketEmployeeHoursOvertime.Id = new Guid();
        //                                jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
        //                                jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                jobTicketEmployeeHoursOvertime.Hours = (employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - remainingHours;
        //                                jobTicketEmployeeHoursOvertime.IsOverTime = true;
        //                                jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
        //                                jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
        //                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
        //                            }
        //                            else
        //                            {
        //                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                jobTicketEmployeeHours.Id = new Guid();
        //                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                jobTicketEmployeeHours.Hours = (employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours);
        //                                jobTicketEmployeeHours.IsOverTime = false;
        //                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (totalHoursOfEmployee == totalFrequency)
        //                            {
        //                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                jobTicketEmployeeHours.Id = new Guid();
        //                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                jobTicketEmployeeHours.Hours = (employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours);
        //                                jobTicketEmployeeHours.IsOverTime = true;
        //                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                            }
        //                            else
        //                            {
        //                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
        //                                jobTicketEmployeeHours.Id = new Guid();
        //                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
        //                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
        //                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
        //                                jobTicketEmployeeHours.Hours = (employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours);
        //                                jobTicketEmployeeHours.IsOverTime = false;
        //                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
        //                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
        //                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            db.SaveChanges();
        //        }

        //        response.Message = $"Timesheet {CommonString.SaveMsg}";
        //        response.Data = employeeClockInClockOut.Id;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ClockInClockOutRepo Save - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;
        //    }
        //    return response;
        //}

        #endregion

        public ApiResponseModel Save(ClockInClockOutModel request, string changesMadeBy, string currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    var startTime = DateTime.Parse(request.StartTime).TimeOfDay;
                    var endTime = DateTime.Parse(request.EndTime).TimeOfDay;
                    if (endTime < startTime)  //Create Another Entry
                    {
                        var jobticketEmployee = (from je in db.JobTicketEmployeeDetail
                                                 join j in db.JobTicket on je.JobTicketId equals j.JobTicketId
                                                 join e in db.Users on je.EmployeeId equals e.ID into aa
                                                 from e in aa.DefaultIfEmpty()
                                                 where je.EmployeeId == request.EmployeeId
                                                 && (j.JobDate.Date == request.JobDate.Date || j.JobDate.Date == request.JobDate.AddDays(1).Date)
                                                 && ((je.Starttime != null && je.Starttime < CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay) && (je.Endtime != null && je.Endtime > startTime)
                                                  || (je.Starttime != null && je.Starttime < endTime) && (je.Endtime != null && je.Endtime > CommonMethods.StartOfDay(request.JobDate.AddDays(1)).TimeOfDay))
                                                 select new
                                                 {
                                                     JobTicketId = j.JobTicketId,
                                                     EmployeeName = e.FirstName + " " + e.LastName
                                                 }).FirstOrDefault();
                        if (jobticketEmployee != null && Guid.Parse(Convert.ToString(jobticketEmployee.JobTicketId)) != Guid.Empty)
                        {
                            response.Message = $"Hours entered for user '{jobticketEmployee.EmployeeName}' conflicts with Job Ticket entry";
                            response.Code = (int)HttpStatusCode.BadRequest;
                            return response;
                        }

                        if (request.Id > 0)  // Update Code
                        {
                            EmployeeClockInClockOut clockInClockOut = db.EmployeeClockInClockOut.FirstOrDefault(p => p.Id == request.Id);
                            clockInClockOut.UpdatedBy = request.UpdatedBy;
                            clockInClockOut.UpdatedDate = request.UpdatedDate;
                            clockInClockOut.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                            clockInClockOut.JobDate = request.JobDate;
                            clockInClockOut.EmployeeId = request.EmployeeId;
                            clockInClockOut.StartTime = startTime;
                            clockInClockOut.EndTime = CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay;
                            clockInClockOut.Description = request.Description;
                            db.Entry(clockInClockOut).State = EntityState.Modified;

                            EmployeeClockInClockOut empclockInClockOut = new EmployeeClockInClockOut()
                            {
                                CreatedBy = request.UpdatedBy.Value,
                                CreatedDate = request.UpdatedDate.Value,
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                JobDate = request.JobDate.AddDays(1),
                                EmployeeId = request.EmployeeId,
                                StartTime = CommonMethods.StartOfDay(request.JobDate.AddDays(1)).TimeOfDay,
                                EndTime = endTime,
                                Description = request.Description,
                            };
                            db.EmployeeClockInClockOut.Add(empclockInClockOut);

                            if (request.BreakStartTime == null)
                            {

                            }
                            else
                            {
                                var firstEntryEndTime = CommonMethods.EndOfDay(request.JobDate).Hour;
                                var firstBreakStartTime = DateTime.Parse(request.BreakStartTime).Hour;
                                var breakEndTime = (DateTime.Parse(request.BreakEndTime).TimeOfDay).TotalHours;
                                if (firstBreakStartTime <= firstEntryEndTime && firstBreakStartTime >= startTime.Hours && breakEndTime > (CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay).TotalHours)
                                {
                                    clockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    clockInClockOut.BreakEndTime = CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay;
                                    empclockInClockOut.BreakStartTime = CommonMethods.StartOfDay(request.JobDate.AddDays(1)).TimeOfDay;
                                    empclockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                                else if (firstBreakStartTime <= firstEntryEndTime && firstBreakStartTime >= startTime.Hours)
                                {
                                    clockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    clockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                                else
                                {
                                    empclockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    empclockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                            }
                            db.SaveChanges();
                            empclockInClockOut.ParentId = clockInClockOut.Id;
                            db.Entry(empclockInClockOut).State = EntityState.Modified;
                            db.EmployeeClockInClockOut.Update(empclockInClockOut);

                            #region Update Entry In JobTicketEmployeeHoursMapping 

                            var employeePayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
                            if (employeePayScheduleId != Guid.Empty)
                            {
                                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId).FirstOrDefault();
                                if (paySchedule != null)
                                {

                                    #region For Updated Entry Update Hours In JobTicketEmployeeHoursMapping

                                    var payScheduleDetailIdForUpdateEntry = (from p in db.PayScheduleDetail
                                                                             where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= clockInClockOut.JobDate && p.PayScheduleEndDate >= clockInClockOut.JobDate)
                                                                             orderby p.PayScheduleStartDate descending
                                                                             select new
                                                                             {
                                                                                 p.Id
                                                                             }).FirstOrDefault();
                                    if (payScheduleDetailIdForUpdateEntry != null)
                                    {
                                        int midNight12AMHours = 24;
                                        //var TotalTime = DateTime.Parse(request.EndTime).Subtract(DateTime.Parse(request.StartTime));
                                        int totalhour = midNight12AMHours - (clockInClockOut.StartTime.Hours -Convert.ToInt32((clockInClockOut.BreakEndTime?.Hours - clockInClockOut.BreakStartTime?.Hours)));
                                        var deleteJobTicketEmployeeHours = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailIdForUpdateEntry.Id && p.EmployeeId == clockInClockOut.EmployeeId && p.ClockInClockOutId == request.Id).ToList();
                                        if (deleteJobTicketEmployeeHours != null)
                                        {
                                            decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailIdForUpdateEntry.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false && p.ClockInClockOutId != request.Id).Sum(p => p.Hours);
                                            var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;
                                            if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                            {

                                                decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                                if (remainingHours < (totalhour))
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = remainingHours;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = remainingHours;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }

                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
                                                    if (jobTicketEmployeeHoursOvertime != null)
                                                    {
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = totalhour - remainingHours;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = totalhour - remainingHours;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                }
                                                else
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = totalhour;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = totalhour;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
                                                }
                                            }
                                            else
                                            {
                                                if (totalHoursOfEmployee == totalFrequency)
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
                                                    if (jobTicketEmployeeHoursOvertime != null)
                                                    {
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = totalhour;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = totalhour;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false));
                                                }
                                                else
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = totalhour;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForUpdateEntry.Id;
                                                        jobTicketEmployeeHours.Hours = totalhour;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
                                                }
                                            }
                                        }
                                    }

                                    #endregion

                                    #region  For Inserted Entry Update Entry In JobTicketEmployeeHoursMapping 

                                    var payScheduleDetailId = (from p in db.PayScheduleDetail
                                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= empclockInClockOut.JobDate && p.PayScheduleEndDate >= empclockInClockOut.JobDate)
                                                               orderby p.PayScheduleStartDate descending
                                                               select new
                                                               {
                                                                   p.Id
                                                               }).FirstOrDefault();
                                    if (payScheduleDetailId != null && payScheduleDetailId.Id != Guid.Empty)
                                    {
                                        decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
                                        var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;
                                        if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                        {
                                            decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                            if (remainingHours < (empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours))
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = remainingHours;
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                jobTicketEmployeeHoursOvertime.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHoursOvertime.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours)-Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours)) - remainingHours;
                                                jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                jobTicketEmployeeHoursOvertime.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                        else
                                        {
                                            if (totalHoursOfEmployee == totalFrequency)
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = true;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                    }

                                    #endregion

                                }
                            }
                            db.SaveChanges();

                            #endregion

                        }
                        else
                        {
                            // Insert Code
                            EmployeeClockInClockOut clockInClockOut = new EmployeeClockInClockOut()
                            {
                                CreatedBy = request.CreatedBy,
                                CreatedDate = request.CreatedDate,
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                JobDate = request.JobDate,
                                EmployeeId = request.EmployeeId,
                                StartTime = startTime,
                                EndTime = CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay,
                                Description = request.Description,
                            };
                            db.EmployeeClockInClockOut.Add(clockInClockOut);

                            EmployeeClockInClockOut empclockInClockOut = new EmployeeClockInClockOut()
                            {
                                CreatedBy = request.CreatedBy,
                                CreatedDate = request.CreatedDate,
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending,
                                JobDate = request.JobDate.AddDays(1),
                                EmployeeId = request.EmployeeId,
                                StartTime = CommonMethods.StartOfDay(request.JobDate.AddDays(1)).TimeOfDay,
                                EndTime = endTime,
                                Description = request.Description,
                            };
                            db.EmployeeClockInClockOut.Add(empclockInClockOut);

                            if (request.BreakStartTime == null)
                            {

                            }
                            else
                            {
                                var firstEntryEndTime = CommonMethods.EndOfDay(request.JobDate).Hour;
                                var firstBreakStartTime = DateTime.Parse(request.BreakStartTime).Hour;
                                var breakEndTime = (DateTime.Parse(request.BreakEndTime).TimeOfDay).TotalHours;
                                if (firstBreakStartTime <= firstEntryEndTime && firstBreakStartTime >= startTime.Hours && breakEndTime > (CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay).TotalHours)
                                {
                                    clockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    clockInClockOut.BreakEndTime = CommonMethods.EndOfDay12AM(request.JobDate).TimeOfDay;
                                    empclockInClockOut.BreakStartTime = CommonMethods.StartOfDay(request.JobDate.AddDays(1)).TimeOfDay;
                                    empclockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                                else if (firstBreakStartTime <= firstEntryEndTime && firstBreakStartTime >= startTime.Hours)
                                {
                                    clockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    clockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                                else
                                {
                                    empclockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                                    empclockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                                }
                            }
                            db.SaveChanges();
                            empclockInClockOut.ParentId = clockInClockOut.Id;
                            db.Entry(empclockInClockOut).State = EntityState.Modified;
                            db.EmployeeClockInClockOut.Update(empclockInClockOut);


                            #region Update Entry In JobTicketEmployeeHoursMapping 

                            var employeePayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
                            if (employeePayScheduleId != Guid.Empty)
                            {
                                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId).FirstOrDefault();
                                if (paySchedule != null)
                                {

                                    #region First Entry -> Manage Hours In JobTicketEmployeeHoursMapping

                                    var payScheduleDetailId = (from p in db.PayScheduleDetail
                                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= clockInClockOut.JobDate && p.PayScheduleEndDate >= clockInClockOut.JobDate)
                                                               orderby p.PayScheduleStartDate descending
                                                               select new
                                                               {
                                                                   p.Id
                                                               }).FirstOrDefault();
                                    if (payScheduleDetailId != null && payScheduleDetailId.Id != Guid.Empty)
                                    {
                                        int midNight12AMHours = 24;
                                        decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
                                        var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;
                                        if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                        {
                                            decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                            if (remainingHours < (midNight12AMHours - clockInClockOut.StartTime.Hours))
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = remainingHours;
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                jobTicketEmployeeHoursOvertime.ClockInClockOutId = clockInClockOut.Id;
                                                jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHoursOvertime.Hours = ((midNight12AMHours - clockInClockOut.StartTime.Hours) - Convert.ToInt32(clockInClockOut.BreakEndTime?.Hours - clockInClockOut.BreakStartTime?.Hours))  - remainingHours;
                                                jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                jobTicketEmployeeHoursOvertime.ModuleCreateDate = clockInClockOut.JobDate;
                                                jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((midNight12AMHours - clockInClockOut.StartTime.Hours) - Convert.ToInt32(clockInClockOut.BreakEndTime?.Hours - clockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                        else
                                        {

                                            if (totalHoursOfEmployee == totalFrequency)
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((midNight12AMHours - clockInClockOut.StartTime.Hours) - Convert.ToInt32(clockInClockOut.BreakEndTime?.Hours - clockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = true;
                                                jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = clockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = ((midNight12AMHours - clockInClockOut.StartTime.Hours) - Convert.ToInt32(clockInClockOut.BreakEndTime?.Hours - clockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = clockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                    }

                                    #endregion

                                    #region Second Entry -> Manage Hours In JobTicketEmployeeHoursMapping

                                    var payScheduleDetailIdForSecondEntry = (from p in db.PayScheduleDetail
                                                                             where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= empclockInClockOut.JobDate && p.PayScheduleEndDate >= empclockInClockOut.JobDate)
                                                                             orderby p.PayScheduleStartDate descending
                                                                             select new
                                                                             {
                                                                                 p.Id
                                                                             }).FirstOrDefault();
                                    if (payScheduleDetailIdForSecondEntry != null && payScheduleDetailIdForSecondEntry.Id != Guid.Empty)
                                    {
                                        decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailIdForSecondEntry.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
                                        var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;
                                        if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                        {
                                            decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                            if (remainingHours < ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) -Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours)))
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForSecondEntry.Id;
                                                jobTicketEmployeeHours.Hours = remainingHours;
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                jobTicketEmployeeHoursOvertime.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailIdForSecondEntry.Id;
                                                jobTicketEmployeeHoursOvertime.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours)) - remainingHours;
                                                jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                jobTicketEmployeeHoursOvertime.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForSecondEntry.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                        else
                                        {

                                            if (totalHoursOfEmployee == totalFrequency)
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForSecondEntry.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = true;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = empclockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailIdForSecondEntry.Id;
                                                jobTicketEmployeeHours.Hours = ((empclockInClockOut.EndTime.Hours - empclockInClockOut.StartTime.Hours) - Convert.ToInt32(empclockInClockOut.BreakEndTime?.Hours - empclockInClockOut.BreakStartTime?.Hours));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = empclockInClockOut.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                    }


                                    #endregion
                                }
                            }
                            db.SaveChanges();

                            #endregion

                        }
                    }
                    else
                    {
                        #region Insert / Update Entry As it is for 1 Entry Only

                        var jobticketEmployee = (from je in db.JobTicketEmployeeDetail
                                                 join j in db.JobTicket on je.JobTicketId equals j.JobTicketId
                                                 join e in db.Users on je.EmployeeId equals e.ID into aa
                                                 from e in aa.DefaultIfEmpty()
                                                 where j.JobDate.Date == request.JobDate.Date && je.EmployeeId == request.EmployeeId
                                                 && ((je.Starttime != null && je.Starttime < DateTime.Parse(request.EndTime).TimeOfDay) && (je.Endtime != null && je.Endtime > DateTime.Parse(request.StartTime).TimeOfDay))
                                                 select new
                                                 {
                                                     JobTicketId = j.JobTicketId,
                                                     EmployeeName = e.FirstName + " " + e.LastName
                                                 }).FirstOrDefault();
                        if (jobticketEmployee != null && Guid.Parse(Convert.ToString(jobticketEmployee.JobTicketId)) != Guid.Empty)
                        {
                            response.Message = $"Hours entered for user '{jobticketEmployee.EmployeeName}' conflicts with Job Ticket entry";
                            response.Code = (int)HttpStatusCode.BadRequest;
                            return response;
                        }

                        EmployeeClockInClockOut employeeClockInClockOut;
                        if (request.Id > 0)//Update
                        {
                            employeeClockInClockOut = db.EmployeeClockInClockOut.FirstOrDefault(p => p.Id == request.Id);
                            employeeClockInClockOut.UpdatedBy = request.UpdatedBy;
                            employeeClockInClockOut.UpdatedDate = request.UpdatedDate;
                            db.Entry(employeeClockInClockOut).State = EntityState.Modified;


                            var PayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
                            if (PayScheduleId != Guid.Empty)
                            {
                                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == PayScheduleId).FirstOrDefault();
                                if (paySchedule != null)
                                {
                                    var payScheduleDetailId = (from p in db.PayScheduleDetail
                                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= request.JobDate && p.PayScheduleEndDate >= request.JobDate)
                                                               orderby p.PayScheduleStartDate descending
                                                               select new
                                                               {
                                                                   p.Id
                                                               }).FirstOrDefault();
                                    if (payScheduleDetailId != null)
                                    {
                                        var TotalTime = DateTime.Parse(request.EndTime).Subtract(DateTime.Parse(request.StartTime));
                                        var BreakTotalTime = string.IsNullOrWhiteSpace(request.BreakEndTime)?TimeSpan.Zero: DateTime.Parse(request.BreakEndTime).Subtract(DateTime.Parse(request.BreakStartTime));
                                        var deleteJobTicketEmployeeHours = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == employeeClockInClockOut.EmployeeId && p.ClockInClockOutId == request.Id).ToList();
                                        if (deleteJobTicketEmployeeHours != null)
                                        {
                                            decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false && p.ClockInClockOutId != request.Id).Sum(p => p.Hours);
                                            var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;

                                            if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                            {

                                                decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                                if (remainingHours < (TotalTime.Hours - BreakTotalTime.Hours))
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = remainingHours;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = remainingHours;
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }

                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
                                                    if (jobTicketEmployeeHoursOvertime != null)
                                                    {
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = (TotalTime.Hours - BreakTotalTime.Hours) - remainingHours;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = (TotalTime.Hours - BreakTotalTime.Hours) - remainingHours;
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                }
                                                else
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
                                                }
                                            }
                                            else
                                            {
                                                if (totalHoursOfEmployee == totalFrequency)
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == true).FirstOrDefault();
                                                    if (jobTicketEmployeeHoursOvertime != null)
                                                    {
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                        jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHoursOvertime.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                        jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHoursOvertime);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false));
                                                }
                                                else
                                                {
                                                    JobTicketEmployeeHoursMapping jobTicketEmployeeHours = deleteJobTicketEmployeeHours.Where(p => p.IsOverTime == false).FirstOrDefault();
                                                    if (jobTicketEmployeeHours != null)
                                                    {
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Update(jobTicketEmployeeHours);
                                                    }
                                                    else
                                                    {
                                                        jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                        jobTicketEmployeeHours.Id = new Guid();
                                                        jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                        jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                        jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                        jobTicketEmployeeHours.Hours = (TotalTime.Hours - BreakTotalTime.Hours);
                                                        jobTicketEmployeeHours.IsOverTime = false;
                                                        jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                        jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                        db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                                    }
                                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours.Where(p => p.IsOverTime));
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else //Insert
                        {
                            employeeClockInClockOut = new EmployeeClockInClockOut
                            {
                                CreatedBy = request.CreatedBy,
                                CreatedDate = request.CreatedDate,
                                Status = (int)StatusEnum.Active,
                                ApprovedStatus = (int)ApprovedStatusEnum.Pending
                            };
                            db.EmployeeClockInClockOut.Add(employeeClockInClockOut);
                        }
                        employeeClockInClockOut.JobDate = request.JobDate;
                        employeeClockInClockOut.EmployeeId = request.EmployeeId;
                        employeeClockInClockOut.StartTime = DateTime.Parse(request.StartTime).TimeOfDay; // TimeSpan.Parse(request.StartTime.Replace(" AM", "").Replace(" PM", ""));
                        employeeClockInClockOut.BreakStartTime = request.BreakStartTime != null ? DateTime.Parse(request.BreakStartTime).TimeOfDay : (TimeSpan?)null;
                        employeeClockInClockOut.BreakEndTime = request.BreakEndTime != null ? DateTime.Parse(request.BreakEndTime).TimeOfDay : (TimeSpan?)null;
                        employeeClockInClockOut.EndTime = DateTime.Parse(request.EndTime).TimeOfDay;
                        employeeClockInClockOut.Description = request.Description;
                        db.SaveChanges();

                        if (request.Id == 0)
                        {
                            var employeePayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == request.EmployeeId)?.PayScheduleId;
                            if (employeePayScheduleId != Guid.Empty)
                            {
                                var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == employeePayScheduleId).FirstOrDefault();
                                if (paySchedule != null)
                                {
                                    var payScheduleDetailId = (from p in db.PayScheduleDetail
                                                               where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= request.JobDate && p.PayScheduleEndDate >= request.JobDate)
                                                               orderby p.PayScheduleStartDate descending
                                                               select new
                                                               {
                                                                   p.Id
                                                               }).FirstOrDefault();

                                    if (payScheduleDetailId != null && payScheduleDetailId.Id != Guid.Empty)
                                    {
                                        decimal totalHoursOfEmployee = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == request.EmployeeId && p.IsOverTime == false).Sum(p => p.Hours);
                                        var totalFrequency = paySchedule.PayFrequency == (int)PaySchedulePayFrequency.Weekly ? (int)PayFrequencyEnum.Weekly : (int)PayFrequencyEnum.BiWeekly;

                                        if (totalHoursOfEmployee != 0 && totalHoursOfEmployee < totalFrequency)
                                        {
                                            decimal remainingHours = totalFrequency - totalHoursOfEmployee;
                                            if (remainingHours < ((employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - (employeeClockInClockOut.BreakEndTime?.Hours - employeeClockInClockOut.BreakStartTime?.Hours)))
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = remainingHours;
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);

                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHoursOvertime = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHoursOvertime.Id = new Guid();
                                                jobTicketEmployeeHoursOvertime.ClockInClockOutId = employeeClockInClockOut.Id;
                                                jobTicketEmployeeHoursOvertime.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHoursOvertime.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHoursOvertime.Hours = Convert.ToDecimal(((employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - (employeeClockInClockOut.BreakEndTime?.Hours - employeeClockInClockOut.BreakStartTime?.Hours))) - remainingHours;
                                                jobTicketEmployeeHoursOvertime.IsOverTime = true;
                                                jobTicketEmployeeHoursOvertime.ModuleCreateDate = request.JobDate;
                                                jobTicketEmployeeHoursOvertime.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHoursOvertime);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours =Convert.ToDecimal(((employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - (employeeClockInClockOut.BreakEndTime?.Hours - employeeClockInClockOut.BreakStartTime?.Hours)));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                        else
                                        {
                                            if (totalHoursOfEmployee == totalFrequency)
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = Convert.ToDecimal(((employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - (employeeClockInClockOut.BreakEndTime?.Hours - employeeClockInClockOut.BreakStartTime?.Hours)));
                                                jobTicketEmployeeHours.IsOverTime = true;
                                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                            else
                                            {
                                                JobTicketEmployeeHoursMapping jobTicketEmployeeHours = new JobTicketEmployeeHoursMapping();
                                                jobTicketEmployeeHours.Id = new Guid();
                                                jobTicketEmployeeHours.ClockInClockOutId = employeeClockInClockOut.Id;
                                                jobTicketEmployeeHours.EmployeeId = request.EmployeeId;
                                                jobTicketEmployeeHours.PayScheduleDetailId = payScheduleDetailId.Id;
                                                jobTicketEmployeeHours.Hours = Convert.ToDecimal(((employeeClockInClockOut.EndTime.Hours - employeeClockInClockOut.StartTime.Hours) - (employeeClockInClockOut.BreakEndTime?.Hours - employeeClockInClockOut.BreakStartTime?.Hours)));
                                                jobTicketEmployeeHours.IsOverTime = false;
                                                jobTicketEmployeeHours.ModuleCreateDate = request.JobDate;
                                                jobTicketEmployeeHours.CreatedDate = DateTime.Now;
                                                db.JobTicketEmployeeHoursMapping.Add(jobTicketEmployeeHours);
                                            }
                                        }
                                    }
                                }
                            }
                            db.SaveChanges();
                        }

                        #endregion
                    }

                    transaction.Commit();
                    response.Message = $"Timesheet {CommonString.SaveMsg}";
                    //response.Data = employeeClockInClockOut.Id;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ClockInClockOutRepo Save - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Timesheet {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo Save - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Timesheet {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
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
                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    EmployeeClockInClockOut clockInClockOut = db.EmployeeClockInClockOut.FirstOrDefault(p => p.Id == request.NewId);
                    if (clockInClockOut != null)
                    {
                        clockInClockOut.ApprovedStatus = request.ApprovedStatus;
                        clockInClockOut.ApprovedBy = userRequiredInfo.FullName;
                        clockInClockOut.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                        db.Entry(clockInClockOut).State = EntityState.Modified;

                        db.SaveChanges();

                        response.Message = $"TimeSheet status changed to {approvedStatusText} successfully.";


                        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ClockInClockOut.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@ClockInClockOut_Review", approvedStatusText);

                        var employee = db.Users.FirstOrDefault(p => p.ID == clockInClockOut.EmployeeId);

                        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                        {
                            var approved = " The Timesheet <b>" + employee.FirstName + " " + employee.LastName + "</b> for date <b>" + clockInClockOut.JobDate.ToString("MM-dd-yyyy") + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", approved);
                        }
                        else
                        {
                            string rejectReason = request.RejectReason;
                            var rejected = " The Timesheet <b>" + employee.FirstName + " " + employee.LastName + "</b> for date <b>" + clockInClockOut.JobDate.ToString("MM-dd-yyyy") + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                        }

                        string subject = "Timesheet Review";
                        var review = db.EmailNoticeRecipients.Where(p => p.Action == "ClockInClockOut").Select(p => p.Emails).FirstOrDefault();
                        //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                        BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                        //SendEmail(review, subject, body, "Rogue Energy Service");
                    }
                    else
                    {
                        response.Message = CommonString.NoRecordFound;
                        response.Code = (int)HttpStatusCode.NotFound;
                    }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the TimeSheet.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EmployeeClockInClockOut itemCategory = db.EmployeeClockInClockOut.FirstOrDefault(p => p.Id == Id);
                if (itemCategory != null)
                {
                    var PayScheduleId = db.UserPayrollSetting.FirstOrDefault(p => p.UserId == itemCategory.EmployeeId)?.PayScheduleId;
                    if (PayScheduleId != Guid.Empty)
                    {
                        var paySchedule = db.PaySchedule.Where(p => p.PayScheduleId == PayScheduleId).FirstOrDefault();
                        if (paySchedule != null)
                        {
                            var payScheduleDetailId = (from p in db.PayScheduleDetail
                                                       where p.PayScheduleId == paySchedule.PayScheduleId && (p.PayScheduleStartDate <= itemCategory.JobDate && p.PayScheduleEndDate >= itemCategory.JobDate)
                                                       orderby p.PayScheduleStartDate descending
                                                       select new
                                                       {
                                                           p.Id
                                                       }).FirstOrDefault();
                            if (payScheduleDetailId != null)
                            {
                                var deleteJobTicketEmployeeHours = db.JobTicketEmployeeHoursMapping.Where(p => p.PayScheduleDetailId == payScheduleDetailId.Id && p.EmployeeId == itemCategory.EmployeeId && p.ClockInClockOutId == itemCategory.Id).ToList();
                                if (deleteJobTicketEmployeeHours != null)
                                {
                                    db.JobTicketEmployeeHoursMapping.RemoveRange(deleteJobTicketEmployeeHours);
                                }
                            }
                        }
                    }


                    itemCategory.Status = (int)StatusEnum.Deleted;
                    db.Entry(itemCategory).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"TimeSheet {CommonString.DeleteMsg}";
                    response.Data = itemCategory.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo DeleteItemCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel FillSupervisorName(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var SupervisorName = (from u in db.Users
                                      join sup in db.Users on u.ID equals sup.SupervisorId
                                      where sup.ID == Id
                                      select u.FirstName + " " + u.LastName).FirstOrDefault();
                // db.Users.Where(x => x.SupervisorId == Id).Select(x => x.FirstName + " " + x.LastName).FirstOrDefault();

                if (SupervisorName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = "";
                }
                else
                {
                    response.Data = SupervisorName;
                    response.Message = "FillSupervisorName Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo FillSupervisorName - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillSupervisorName failed.";
                response.Data = "";
            }
            return response;
        }


        #region Dropdown Filter
        public ApiResponseModel ClockInClockOutEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.EmployeeClockInClockOut
                                    join u in db.Users on e.EmployeeId equals u.ID
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby u.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName.Trim() + ' ' + u.LastName.Trim(),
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
                    response.Message = " ClockInClockOutEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo ClockInClockOutEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClockInClockOutEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel ClockInClockOutSupervisorFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.EmployeeClockInClockOut
                                    join u in db.Users on e.EmployeeId equals u.ID
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby u.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = (from u in db.Users
                                                join sup in db.Users on u.ID equals sup.SupervisorId
                                                where sup.ID == e.EmployeeId
                                                select u.FirstName + " " + u.LastName).FirstOrDefault(),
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
                    response.Message = " ClockInClockOutSupervisorFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ClockInClockOutRepo ClockInClockOutSupervisorFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClockInClockOutSupervisorFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        #endregion
    }
}
