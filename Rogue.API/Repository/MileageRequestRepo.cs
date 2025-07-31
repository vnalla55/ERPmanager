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
    public interface IMileageRequestRepo
    {
        /// <summary>
        /// Get all mileage request from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllMileageRequest(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data like Employees,MileageSetting etc.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get mileage setting by perticular mileage setting id from database.
        /// </summary>
        /// <param name="mileageSettingId">The MileageSetting identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMileageSetting(Guid mileageSettingId);

        /// <summary>
        /// Get mileage request by perticular mileage request id from database.
        /// </summary>
        /// <param name="Id">The MileageRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMileageRequestByID(Guid Id);

        /// <summary>
        /// Insert or update mileage request in database.
        /// </summary>
        /// <param name="request"><see cref="MileageRequestViewModel"/>The MileageRequest model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveMileageRequest(MileageRequestViewModel request);

        /// <summary>
        /// Delete mileage request by perticular mileage request id from database.
        /// </summary>
        /// <param name="Id">The MileageRequest identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteMileageRequest(string Id);

        /// <summary>
        /// Change mileage request status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// Check mileage request duplicate exist or not in database
        /// </summary>
        /// <param name="employeeId">The employee identifier.</param>
        /// <param name="date">The Date Of milege request.</param>
        /// <param name="mileageSettingId">The milege setting identifier.</param>
        /// <param name="mileageRequestId">The milege request identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicate(Guid employeeId, DateTime date, Guid mileageSettingId, Guid mileageRequestId);

        /// <summary>
        /// This is use for grid column employee dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeFilter();

        /// <summary>
        /// This is use for grid column mileage dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMileageFilter();
    }
    public class MileageRequestRepo : IMileageRequestRepo
    {
        private readonly ILogger<MileageRequestRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public MileageRequestRepo(ILogger<MileageRequestRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllMileageRequest(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                MileageRequestViewModelData mileageRequestViewModelData = new MileageRequestViewModelData();
                IQueryable<MileageRequestListViewModel> mileageRequestListViewModels = (from mr in db.MileageRequest
                                                                                        join emp in db.Employee on mr.EmployeeId equals emp.ID
                                                                                        join ms in db.MileageSetting on mr.MileageSettingId equals ms.Id
                                                                                        where mr.Status != (int)StatusEnum.Deleted
                                                                                        orderby mr.CreatedDate descending
                                                                                        select new MileageRequestListViewModel()
                                                                                        {
                                                                                            Id = mr.Id,
                                                                                            Date = mr.Date,
                                                                                            Employeename = emp.FirstName + " " + emp.LastName,
                                                                                            Mileage = ms.Name,
                                                                                            Billable = mr.Billable,
                                                                                            RatePerMile = mr.RatePerMile,
                                                                                            BillableRate = mr.BillableRate,
                                                                                            ApprovedStatus = mr.ApprovedStatus,
                                                                                            ApprovedBy = mr.ApprovedBy,
                                                                                            RejectReason = mr.RejectReason,
                                                                                            FieldTicketNumber = string.Join(", ", (from jtp in db.JobTicketEmployeeDetail
                                                                                                                                   join jt in db.JobTicket on jtp.JobTicketId equals jt.JobTicketId
                                                                                                                                   //where jt.ApprovedStatus==(int)ApprovedStatusEnum.Approved
                                                                                                                                   where jtp.MileageRequestId == mr.Id
                                                                                                                                   select jt.JobTicketNo
                                                                                                        ).ToList()),
                                                                                            EmployeeId = emp.ID,
                                                                                            MileageSettingId = ms.Id,
                                                                                        });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    var searchTextLower = searchRequest.searchText.ToLower();
                    mileageRequestListViewModels = mileageRequestListViewModels.Where(e =>
                    e.Employeename.ToLower().Contains(searchTextLower) ||
                    e.Mileage.ToLower().Contains(searchTextLower) ||
                     e.Billable.ToLower().Contains(searchTextLower) ||
                     e.BillableRate.ToString().Contains(searchTextLower) ||
                     e.RatePerMile.ToString().Contains(searchTextLower)
                    );
                }
                mileageRequestListViewModels = mileageRequestListViewModels.ApplyFiltering(searchRequest.request.Filters);
                mileageRequestViewModelData.Total = mileageRequestListViewModels.Count();
                mileageRequestListViewModels = mileageRequestListViewModels.ApplySorting(searchRequest.request.Sorts);
                mileageRequestListViewModels = mileageRequestListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                mileageRequestViewModelData.Data = mileageRequestListViewModels.ToList();
                response.Data = mileageRequestViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo GetAllMileageRequest - {ex }");
                return null;
            }
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageRequestViewModel mileageRequest = new MileageRequestViewModel();
                mileageRequest.ListOfEmployee = (from u in db.Employee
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
                mileageRequest.ListOfMileageSetting = (from t in db.MileageSetting
                                                       where t.Status == (int)StatusEnum.Active && t.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       select new SelectListItem()
                                                       {
                                                           Text = t.Name,
                                                           Value = t.Id.ToString(),
                                                       }).ToList();
                if (mileageRequest != null)
                {
                    response.Data = mileageRequest;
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
                _logger.LogError($"MileageRequestRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetMileageSetting(Guid mileageId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageRequestViewModel mileage = (from mr in db.MileageSetting
                                                   where mr.Status != (int)StatusEnum.Deleted
                                                   where mr.Id == mileageId
                                                   select new MileageRequestViewModel
                                                   {
                                                       Billable = mr.Billable,
                                                       BillableRate = mr.BillableRate,
                                                       MileageSettingId = mr.Id,
                                                       RatePerMile = mr.RatePerMile,
                                                   }).FirstOrDefault();
                mileage.ListOfCustomer = (from r in db.Customer
                                          where r.Status == (int)StatusEnum.Active
                                          orderby r.CustomerName ascending
                                          select new SelectListItem()
                                          {
                                              Text = r.CustomerName,
                                              Value = r.CustomerId.ToString(),
                                          }).ToList();
                mileage.Customers = (from ur in db.MileageSettingCustomerMapping
                                     where ur.MileageSettingId == mileageId
                                     select ur.CustomerId.ToString()).ToList();
                foreach (string selectedValue in mileage.Customers)
                {
                    foreach (SelectListItem item in mileage.ListOfCustomer)
                    {
                        if (selectedValue == item.Value)
                            item.Selected = true;
                    }
                }
                if (mileage != null)
                {
                    response.Data = mileage;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo GetMileageRequest - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetMileageRequestByID(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageRequestViewModel mileageRequest = (from mr in db.MileageRequest
                                                          join emp in db.Employee on mr.EmployeeId equals emp.ID
                                                          join ms in db.MileageSetting on mr.MileageSettingId equals ms.Id
                                                          where mr.Status != (int)StatusEnum.Deleted
                                                          where mr.Id == Id
                                                          select new MileageRequestViewModel
                                                          {
                                                              Billable = mr.Billable,
                                                              BillableRate = mr.BillableRate,
                                                              MileageSettingId = ms.Id,
                                                              Id = mr.Id,
                                                              Notes = mr.Notes,
                                                              RatePerMile = mr.RatePerMile,
                                                              RejectReason = mr.RejectReason,
                                                              Status = mr.Status,
                                                              Updatedby = mr.Updatedby,
                                                              Updateddate = mr.Updateddate,
                                                              Date = mr.Date,
                                                              CreatedDate = mr.CreatedDate,
                                                              EmployeeId = mr.EmployeeId,
                                                              ApprovedStatus = mr.ApprovedStatus,
                                                              CreatedBy = mr.CreatedBy,
                                                              ApprovedDate = mr.ApprovedDate,
                                                              ApprovedBy = mr.ApprovedBy,
                                                          }).FirstOrDefault();
                if (mileageRequest != null)
                {
                    mileageRequest.ListOfEmployee = (from u in db.Employee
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

                    mileageRequest.ListOfMileageSetting = (from t in db.MileageSetting
                                                           where t.Status == (int)StatusEnum.Active && t.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           select new SelectListItem()
                                                           {
                                                               Text = t.Name,
                                                               Value = t.Id.ToString(),
                                                           }).ToList();
                    mileageRequest.ListOfCustomer = (from r in db.Customer
                                                     where r.Status == (int)StatusEnum.Active
                                                     orderby r.CustomerName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = r.CustomerName,
                                                         Value = r.CustomerId.ToString(),
                                                     }).ToList();
                    mileageRequest.Customers = (from ur in db.MileageRequestCustomerMapping
                                                where ur.MileageRequestId == Id
                                                select ur.CustomerId.ToString()).ToList();
                    mileageRequest.CustomersRequestIds = mileageRequest.Customers != null ? string.Join(",", mileageRequest.Customers) : string.Empty;
                    foreach (string selectedValue in mileageRequest.Customers)
                    {
                        foreach (SelectListItem item in mileageRequest.ListOfCustomer)
                        {
                            if (selectedValue == item.Value)
                                item.Selected = true;
                        }
                    }
                    response.Data = mileageRequest;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo GetMileageRequestByID - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveMileageRequest(MileageRequestViewModel request)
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

                    MileageRequest mileageRequest;
                    if (request.Id != Guid.Empty) // Update
                    {
                        mileageRequest = db.MileageRequest.Where(p => p.Id == request.Id && p.Status == (int)StatusEnum.Active).FirstOrDefault();
                        mileageRequest.Updatedby = request.UpdatedBy;
                        mileageRequest.Updateddate = DateTime.Now;
                        db.Entry(mileageRequest).State = EntityState.Modified;
                    }
                    else // Insert
                    {
                        mileageRequest = new MileageRequest
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                            Status = (int)StatusEnum.Active
                        };
                        db.MileageRequest.Add(mileageRequest);

                    }
                    mileageRequest.EmployeeId = request.EmployeeId;
                    mileageRequest.MileageSettingId = request.MileageSettingId;
                    mileageRequest.Billable = request.Billable;
                    mileageRequest.BillableRate = request.BillableRate;
                    mileageRequest.Date = (DateTime)request.Date;
                    mileageRequest.RatePerMile = request.RatePerMile;
                    mileageRequest.Notes = request.Notes;
                    mileageRequest.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                    List<MileageRequestCustomerMapping> mileageRequestCustomers = db.MileageRequestCustomerMapping.Where(p => p.MileageRequestId == request.Id).ToList();
                    if (mileageRequestCustomers != null && mileageRequestCustomers.Count > 0)
                    {
                        db.MileageRequestCustomerMapping.RemoveRange(mileageRequestCustomers);
                    }
                    if (!string.IsNullOrEmpty(request.CustomersRequestIds))
                    {
                        var customerIds = request.CustomersRequestIds.Split(',');
                        foreach (var item in customerIds)
                        {
                            MileageRequestCustomerMapping mileageRequestCustomerMapping = new MileageRequestCustomerMapping()
                            {
                                Id = Guid.NewGuid(),
                                MileageRequestId = request.Id == Guid.Empty ? mileageRequest.Id : request.Id,
                                //CustomerId = Convert.ToInt64(item)
                                CustomerId = long.Parse(item)
                            };
                            db.MileageRequestCustomerMapping.Add(mileageRequestCustomerMapping);
                        }
                    }
                    db.SaveChanges();

                    response.Message = $"Mileage Request {CommonString.SaveMsg}";
                    response.Data = request.Id != Guid.Empty ? request.Id : mileageRequest.Id;
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"MileageRequestRepo Save - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Mileage Request {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo Save - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteMileageRequest(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.MileageRequest.Count(x => x.Id.ToString() == Id && x.IsUsed == true);
                if (usedCount > 0)
                    message = "Job Ticket";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Milage Request because it is already used in {message}.";
                    return response;
                }

                MileageRequest mileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id.ToString() == Id);
                if (mileageRequest != null)
                {
                    mileageRequest.Status = (int)StatusEnum.Deleted;
                    db.Entry(mileageRequest).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Milage Request {CommonString.DeleteMsg}";
                    response.Data = mileageRequest.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo Delete - {ex }");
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
                    MileageRequest mileageRequest = db.MileageRequest.FirstOrDefault(p => p.Id == request.Id);

                    if (mileageRequest != null)
                    {
                        mileageRequest.ApprovedStatus = request.ApprovedStatus;
                        mileageRequest.ApprovedBy = userRequiredInfo.FullName;
                        mileageRequest.ApprovedDate = DateTime.Now;
                        mileageRequest.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                        db.Entry(mileageRequest).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Mileage Request status changed  to {approvedStatusText} successfully.";


                        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\MileageRequest.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@MileageRequest_Review", approvedStatusText);

                        var mileageDiem = (from mr in db.MileageRequest
                                           join emp in db.Employee on mr.EmployeeId equals emp.ID
                                           join ms in db.MileageSetting on mr.MileageSettingId equals ms.Id
                                           where mr.Status != (int)StatusEnum.Deleted && mr.MileageSettingId == mileageRequest.MileageSettingId
                                           orderby mr.CreatedDate descending
                                           select new MileageRequestListViewModel()
                                           {
                                               Date = mr.Date,
                                               Employeename = emp.FirstName + " " + emp.LastName,
                                               Mileage = ms.Name,
                                           }).FirstOrDefault();

                        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                        {
                            var approved = " The Mileage <b>" + mileageDiem.Mileage + "</b> of employee <b>" + mileageDiem.Employeename + "</b> for date <b>" + mileageDiem.Date.ToString("MM-dd-yyyy") + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", approved);
                        }
                        else
                        {
                            string rejectReason = request.RejectReason;
                            var rejected = " The Mileage <b>" + mileageDiem.Mileage + "</b> of employee <b>" + mileageDiem.Employeename + "</b> for date <b>" + mileageDiem.Date.ToString("MM-dd-yyyy") + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                        }

                        string subject = "Mileage Request Request Review";
                        var review = db.EmailNoticeRecipients.Where(p => p.Action == "MileageRequest").Select(p => p.Emails).FirstOrDefault();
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
                //    response.Message = "Only Admin User can approve or reject the Mileage Request.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public bool IsDuplicate(Guid employeeId, DateTime date, Guid mileageSettingId, Guid mileageRequestId)
        {
            try
            {
                var Isdup = false;
                if (mileageRequestId != Guid.Empty)
                    Isdup = db.MileageRequest.Any(p => p.EmployeeId == employeeId && p.Date.Date == date.Date && p.MileageSettingId == mileageSettingId && p.Id != mileageRequestId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.MileageRequest.Any(p => p.EmployeeId == employeeId && p.Date.Date == date.Date && p.MileageSettingId == mileageSettingId && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo IsDuplicate - {ex }");
                return false;
            }
        }

        public ApiResponseModel GetEmployeeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfEmployee = (from mr in db.MileageRequest
                                                       join emp in db.Employee on mr.EmployeeId equals emp.ID
                                                       where emp.Status == (int)StatusEnum.Active
                                                       where mr.Status == (int)StatusEnum.Active
                                                       orderby emp.FirstName + ' ' + emp.LastName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = emp.FirstName + ' ' + emp.LastName,
                                                       }).Distinct().ToList();
                if (listOfEmployee == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfEmployee;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo GetEmployeeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetEmployeeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetMileageFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfMileage = (from mr in db.MileageRequest
                                                      join ms in db.MileageSetting on mr.MileageSettingId equals ms.Id
                                                      where ms.Status == (int)StatusEnum.Active
                                                      where mr.Status == (int)StatusEnum.Active
                                                      orderby ms.Name ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = ms.Name
                                                      }).Distinct().ToList();
                if (listOfMileage == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfMileage;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageRequestRepo GetEmployeeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetEmployeeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
