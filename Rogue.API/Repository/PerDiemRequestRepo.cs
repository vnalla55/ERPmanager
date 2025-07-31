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
    public interface IPerDiemRequestRepo
    {
        /// <summary>
        /// Get all perdiem request from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPerDiemRequest(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data like list of Employee,PerDiem.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get perdiem by perticular perdiem id from database.
        /// </summary>
        /// <param name="perdiemId">The PerDiem identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerDiem(Guid perdiemId);

        /// <summary>
        /// Get perdiem request by perticular perdiem request id from database.
        /// </summary>
        /// <param name="Id">The PerDiemRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerDiemRequsetByID(Guid Id);

        /// <summary>
        /// Insert or update perdiem request in database.
        /// </summary>
        /// <param name="request"><see cref="PerDiemRequestViewModel"/>The PerDiemRequest model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePerDiemRequest(PerDiemRequestViewModel request);

        /// <summary>
        /// Delete perdiem request by perticular perdiem request id from database.
        /// </summary>
        /// <param name="Id">The PerDiemRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePerDiemRequest(string Id);

        /// <summary>
        /// Change perdiem request status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// This is use for grid column perdiem request UOM dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemRequestUOMFilter();

        /// <summary>
        /// This is use for grid column perdiem request name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemRequestNameFilter();

        /// <summary>
        /// This is use for grid column perdiem request employee name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemRequestEmployeeNameFilter();

        /// <summary>
        /// This is use for grid column perdiem job ticket dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemJTFilter();

    }

    public class PerDiemRequestRepo : IPerDiemRequestRepo
    {
        private readonly ILogger<PerDiemRequestRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public PerDiemRequestRepo(ILogger<PerDiemRequestRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllPerDiemRequest(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PerDiemRequestListViewModelData perDiemRequestListData = new PerDiemRequestListViewModelData();
                IQueryable<PerDiemRequestListViewModel> perDiemRequestViewModel = (from pdr in db.PerDiemRequest
                                                                                   join emp in db.Employee on pdr.EmployeeId equals emp.ID
                                                                                   join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
                                                                                   where pdr.Status != (int)StatusEnum.Deleted
                                                                                   orderby pdr.CreatedDate descending
                                                                                   select new PerDiemRequestListViewModel()
                                                                                   {
                                                                                       Id = pdr.Id,
                                                                                       Date = pdr.Date,
                                                                                       EmployeeName = emp.FirstName + " " + emp.LastName,
                                                                                       PerDiem = pds.Name,
                                                                                       Billable = pdr.Billable,
                                                                                       PayDiemRate = pdr.PayDiemRate,
                                                                                       BillableRate = pdr.BillableRate,
                                                                                       UOMName = (from UOMCV in db.UOMforCustomerAndVendor
                                                                                                      //join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                                                                                                  where UOMCV.Status == (int)StatusEnum.Active
                                                                                                  && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                  && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                                                  && UOMCV.Id == pdr.UOMId
                                                                                                  select UOMCV.UnitOfMeasureName).FirstOrDefault(),
                                                                                       ApprovedStatus = pdr.ApprovedStatus,
                                                                                       ApprovedBy = pdr.ApprovedBy,
                                                                                       RejectReason = pdr.RejectReason,
                                                                                       JobTicketNumber =string.Join(",",(from jtp in db.JobTicketEmployeeDetail
                                                                                                          join jt in db.JobTicket on jtp.JobTicketId equals jt.JobTicketId
                                                                                                          //where jt.ApprovedStatus==(int)ApprovedStatusEnum.Approved
                                                                                                          where jtp.PerDiemRequestId == pdr.Id
                                                                                                          select jt.JobTicketNo
                                                                                                        ).ToList())
                                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    var searchTextLower = searchRequest.searchText.ToLower();
                    perDiemRequestViewModel = perDiemRequestViewModel.Where(e =>
                    e.EmployeeName.ToLower().Contains(searchTextLower) ||
                    e.PerDiem.ToLower().Contains(searchTextLower) ||
                     e.Billable.ToLower().Contains(searchTextLower) ||
                     e.BillableRate.ToString().Contains(searchTextLower) ||
                     e.PayDiemRate.ToString().Contains(searchTextLower) ||
                     e.UOMName.ToLower().Contains(searchTextLower)
                    );
                }
                perDiemRequestViewModel = perDiemRequestViewModel.ApplyFiltering(searchRequest.request.Filters);
                perDiemRequestListData.Total = perDiemRequestViewModel.Count();
                perDiemRequestViewModel = perDiemRequestViewModel.ApplySorting(searchRequest.request.Sorts);
                perDiemRequestViewModel = perDiemRequestViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                perDiemRequestListData.Data = perDiemRequestViewModel.ToList();
                response.Data = perDiemRequestListData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo GetAllPerDiemRequest - {ex }");
                return null;
            }
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemRequestViewModel perdiemModel = new PerDiemRequestViewModel();

                perdiemModel.ListOfEmployee = (from u in db.Employee
                                               //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                               //join r in db.Role on ur.RoleId equals r.RoleId
                                               //where r.Status == (int)StatusEnum.Active
                                               where u.Status == (int)StatusEnum.Active
                                               //&& r.RoleName == "Employee"
                                               orderby u.FirstName + ' ' + u.LastName ascending
                                               select new SelectListItem()
                                               {
                                                   Text = u.FirstName + " " + u.LastName,
                                                   Value = u.ID.ToString(),
                                               }).ToList();
                perdiemModel.ListOfPerDiem = (from t in db.PerDiemSetting
                                              where t.Status == (int)StatusEnum.Active && t.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                              select new SelectListItem()
                                              {
                                                  Text = t.Name,
                                                  Value = t.Id.ToString(),
                                              }).ToList();

                if (perdiemModel != null)
                {
                    response.Data = perdiemModel;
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
                _logger.LogError($"PerDiemRequestRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetPerDiem(Guid perdiemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemRequestViewModel perdiem = new PerDiemRequestViewModel();

                perdiem = (from s in db.PerDiemSetting
                           join c in db.Customer on s.CustomerId equals c.CustomerId
                           join UOMCV in db.UOMforCustomerAndVendor on s.UOMId equals UOMCV.Id
                           where UOMCV.Status == (int)StatusEnum.Active
                           && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                           && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                           && (UOMCV.CustomerId == s.CustomerId || (UOMCV.CustomerId == null))
                           where s.Id == perdiemId
                           select new PerDiemRequestViewModel
                           {
                               PerDiemSettingId = s.Id,
                               PerDiem = s.Name,
                               Billable = s.Billable,
                               PayDiemRate = s.PayDiemRate,
                               CustomerId = s.CustomerId,
                               CustomerName = c.CustomerName,
                               BillableRate = s.BillableRate,
                               UOMId = s.UOMId,
                               UOMName = UOMCV.UnitOfMeasureName
                           }).FirstOrDefault();

                if (perdiem != null)
                {
                    response.Data = perdiem;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo GetPerDiem - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetPerDiemRequsetByID(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemRequestViewModel perDiemRequestViewModel = (from a in db.PerDiemRequest
                                                                   join b in db.Employee on a.EmployeeId equals b.ID into bb
                                                                   from emp in bb.DefaultIfEmpty()
                                                                   join c in db.Customer on a.CustomerId equals c.CustomerId
                                                                   join UOMCV in db.UOMforCustomerAndVendor on a.UOMId equals UOMCV.Id
                                                                   where UOMCV.Status == (int)StatusEnum.Active
                                                                   && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                   && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                   && (UOMCV.CustomerId == a.CustomerId || (UOMCV.CustomerId == null && UOMCV.CustomerId == null))
                                                                   where a.Status != (int)StatusEnum.Deleted && a.Id == Id
                                                                   select new PerDiemRequestViewModel()
                                                                   {
                                                                       Id = a.Id,
                                                                       PerDiemSettingId = a.PerDiemSettingId,
                                                                       EmployeeId = a.EmployeeId,
                                                                       Date = a.Date,
                                                                       EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                       Status = a.Status,
                                                                       Billable = a.Billable,
                                                                       BillableRate = a.BillableRate,
                                                                       CustomerId = a.CustomerId,
                                                                       CustomerName = c.CustomerName,
                                                                       PayDiemRate = a.PayDiemRate,
                                                                       UOMId = a.UOMId,
                                                                       UOMName = UOMCV.UnitOfMeasureName,
                                                                       Notes = a.Notes
                                                                   }).FirstOrDefault();
                if (perDiemRequestViewModel != null)
                {
                    perDiemRequestViewModel.ListOfEmployee = (from u in db.Employee
                                                              //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                              //join r in db.Role on ur.RoleId equals r.RoleId
                                                              //where r.Status == (int)StatusEnum.Active
                                                              where u.Status == (int)StatusEnum.Active
                                                              //&& r.RoleName == "Employee"
                                                              orderby u.FirstName + ' ' + u.LastName ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = u.FirstName + " " + u.LastName,
                                                                  Value = u.ID.ToString(),
                                                              }).ToList();

                    perDiemRequestViewModel.ListOfPerDiem = (from t in db.PerDiemSetting
                                                             where t.Status == (int)StatusEnum.Active && t.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                             select new SelectListItem()
                                                             {
                                                                 Text = t.Name,
                                                                 Value = t.Id.ToString(),
                                                             }).ToList();

                    response.Data = perDiemRequestViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo GetPerDiemRequsetByID - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SavePerDiemRequest(PerDiemRequestViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.PerDiemRequest.Count(x => x.Id == request.Id && x.IsUsed == true);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not Update Per Diem Request because it is already used in {message}.";
                        return response;
                    }

                    PerDiemRequest perDiemRequest;
                    if (request.Id != Guid.Empty) // Update
                    {
                        perDiemRequest = db.PerDiemRequest.Where(p => p.Id == request.Id && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                        perDiemRequest.Updatedby = request.UpdatedBy;
                        perDiemRequest.Updateddate = DateTime.Now;
                        db.Entry(perDiemRequest).State = EntityState.Modified;
                    }
                    else // Insert
                    {
                        perDiemRequest = new PerDiemRequest
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                            Status = (int)StatusEnum.Active
                        };
                        db.PerDiemRequest.Add(perDiemRequest);
                    }
                    perDiemRequest.EmployeeId = request.EmployeeId;
                    perDiemRequest.PerDiemSettingId = request.PerDiemSettingId;
                    perDiemRequest.Billable = request.Billable;
                    perDiemRequest.BillableRate = request.BillableRate;
                    perDiemRequest.Date = (DateTime)request.Date;
                    perDiemRequest.PayDiemRate = request.PayDiemRate;
                    perDiemRequest.CustomerId = request.CustomerId;
                    perDiemRequest.UOMId = request.UOMId;
                    perDiemRequest.Notes = request.Notes;
                    perDiemRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();

                    response.Message = $"Per Diem Request {CommonString.SaveMsg}";
                    response.Data = request.Id != Guid.Empty ? request.Id : perDiemRequest.Id;
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"PerDiemRequestRepo Save - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Per Diem Request {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo Save - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeletePerDiemRequest(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.PerDiemRequest.Count(x => x.Id.ToString() == Id && x.IsUsed == true);
                if (usedCount > 0)
                    message = "Job Ticket";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Per Diem Request because it is already used in {message}.";
                    return response;
                }

                PerDiemRequest perDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id.ToString() == Id);
                if (perDiemRequest != null)
                {
                    perDiemRequest.Status = (int)StatusEnum.Deleted;
                    db.Entry(perDiemRequest).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Per Diem Request {CommonString.DeleteMsg}";
                    response.Data = perDiemRequest.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo Delete - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID.ToString() == adminUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId.ToString() == adminUserId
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
                    PerDiemRequest perDiemRequest = db.PerDiemRequest.FirstOrDefault(p => p.Id == request.Id);

                    if (perDiemRequest != null)
                    {
                        perDiemRequest.ApprovedStatus = request.ApprovedStatus;
                        perDiemRequest.ApprovedBy = userRequiredInfo.FullName;
                        perDiemRequest.ApprovedDate = DateTime.Now;
                        perDiemRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                        db.Entry(perDiemRequest).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Per Diem Request status changed  to {approvedStatusText} successfully.";

                        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\PerDiemRequest.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@PerDiemRequest_Review", approvedStatusText);

                        var perDiem = (from pdr in db.PerDiemRequest
                                       join emp in db.Employee on pdr.EmployeeId equals emp.ID
                                       join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
                                       where pdr.Status != (int)StatusEnum.Deleted && pdr.PerDiemSettingId == perDiemRequest.PerDiemSettingId
                                       orderby pdr.CreatedDate descending
                                       select new PerDiemRequestListViewModel()
                                       {
                                           Date = pdr.Date,
                                           EmployeeName = emp.FirstName + " " + emp.LastName,
                                           PerDiem = pds.Name,
                                       }).FirstOrDefault();

                        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                        {
                            var approved = " The Per Diem <b>" + perDiem.PerDiem + "</b> of employee <b>" + perDiem.EmployeeName + "</b> for date <b>" + perDiem.Date.Value.ToString("MM-dd-yyyy") + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", approved);
                        }
                        else
                        {
                            string rejectReason = request.RejectReason;
                            var rejected = " The Per Diem <b>" + perDiem.PerDiem + "</b> of employee <b>" + perDiem.EmployeeName + "</b> for date <b>" + perDiem.Date.Value.ToString("MM-dd-yyyy") + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                        }

                        string subject = "Per Diem Request Review";
                        var review = db.EmailNoticeRecipients.Where(p => p.Action == "PerDiemRequest").Select(p => p.Emails).FirstOrDefault();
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
                //    response.Message = "Only Admin User can approve or reject the Per Diem Request.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }

        public ApiResponseModel PerDiemRequestEmployeeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pdr in db.PerDiemRequest
                                    join emp in db.Employee on pdr.EmployeeId equals emp.ID
                                    join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
                                    where pdr.Status != (int)StatusEnum.Deleted
                                    orderby emp.FirstName
                                    select new SelectListItem()
                                    {
                                        Text = emp.FirstName.Trim() + " " + emp.LastName.Trim(),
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
                    response.Message = " PerDiemRequestEmployeeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo PerDiemRequestEmployeeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemRequestEmployeeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel PerDiemRequestNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pdr in db.PerDiemRequest
                                    join pds in db.PerDiemSetting on pdr.PerDiemSettingId equals pds.Id
                                    orderby pds.Name
                                    select new SelectListItem()
                                    {
                                        Text = pds.Name,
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
                    response.Message = " PerDiemRequestNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo PerDiemRequestNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemRequestNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel PerDiemRequestUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pdr in db.PerDiemRequest
                                    where pdr.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = (from UOMCV in db.UOMforCustomerAndVendor
                                                where UOMCV.Status == (int)StatusEnum.Active
                                                && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                && UOMCV.Id == pdr.UOMId
                                                select UOMCV.UnitOfMeasureName).FirstOrDefault().Trim(),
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
                    response.Message = " PerDiemRequestUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo PerDiemRequestUOMFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemRequestUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel PerDiemJTFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from pdr in db.PerDiemRequest
                                    join jtp in db.JobTicketPerDiemRequestDetail on pdr.Id equals jtp.PerDiemRequestId
                                    join jt in db.JobTicket on jtp.JobTicketId equals jt.JobTicketId
                                    select new SelectListItem()
                                    {
                                        Text = jt.JobTicketNo,
                                        Value = jt.JobTicketId.ToString()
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
                    response.Message = " PerDiemRequestUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemRequestRepo PerDiemJTFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemRequestUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
