using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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
    public interface IPerDiemSettingRepo
    {
        /// <summary>
        /// Get all perdiem setting from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPerDiemSetting(SearchRequestModel searchRequest);

        /// <summary>
        /// Get perdiem setting by perticular perdiem setting id from database.
        /// </summary>
        /// <param name="Id">The PerDiemSetting identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerDiemSetting(string Id);

        /// <summary>
        /// Insert or update perdiem setting in database.
        /// </summary>
        /// <param name="request"><see cref="PerDiemSettingViewModel"/>The PerDiemSetting model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePerDiemSetting(PerDiemSettingViewModel request);

        /// <summary>
        /// Delete perdiem setting by perticular perdiem setting id from database.
        /// </summary>
        /// <param name="Id">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePerDiemSetting(string Id);

        /// <summary>
        /// Change perdiem setting status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// Check perdiem setting duplicate exist or not in database
        /// </summary>
        /// <param name="Name">The perdiem setting name identifier.</param>
        /// <param name="Id">The perdiem setting identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicatePerDiemSetting(string Name, Guid Id);

        /// <summary>
        /// Get dropdown list data like list of customer.
        /// </summary>
        /// <returns>
        ///The <see cref="PerDiemSettingViewModel"/> object.
        /// </returns>
        PerDiemSettingViewModel Add();

        /// <summary>
        /// This is use for grid column perdiem setting name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemSettingNameFilter();

        /// <summary>
        /// This is use for grid column perdiem settingUOM dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemSettingUOMFilter();

        /// <summary>
        /// This is use for grid column perdiem customer dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel PerDiemCustomerFilter();
    }
    public class PerDiemSettingRepo : IPerDiemSettingRepo
    {
        private readonly ILogger<PerDiemSettingRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public PerDiemSettingRepo(ILogger<PerDiemSettingRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _emailHelper = emailHelper;
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }


        public ApiResponseModel GetAllPerDiemSetting(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PerDiemSettingViewModelData perDiemSettingViewModelData = new PerDiemSettingViewModelData();
                IQueryable<PerDiemSettingListViewModel> perDiemSettingListViewModels = (from e in db.PerDiemSetting
                                                                                        where e.Status != (int)StatusEnum.Deleted
                                                                                        select new PerDiemSettingListViewModel()
                                                                                        {
                                                                                            Id = e.Id,
                                                                                            Name = e.Name,
                                                                                            PayDiemRate = e.PayDiemRate,
                                                                                            Billable = e.Billable,
                                                                                            BillableRate = e.BillableRate,
                                                                                            CustomerName = (from r in db.Customer
                                                                                                            where r.Status == (int)StatusEnum.Active && r.CustomerId == e.CustomerId
                                                                                                            select r.CustomerName).FirstOrDefault(),
                                                                                            UOMName = (from UOMCV in db.UOMforCustomerAndVendor
                                                                                                       where UOMCV.Status == (int)StatusEnum.Active
                                                                                                       && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                                       && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                                                       && UOMCV.Id == e.UOMId
                                                                                                       select UOMCV.UnitOfMeasureName).FirstOrDefault(),
                                                                                            ApprovedBy = e.ApprovedBy,
                                                                                            ApprovedStatus = e.ApprovedStatus,
                                                                                            RejectReason = e.RejectReason
                                                                                        });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    var searchTextLower = searchRequest.searchText.ToLower();
                    perDiemSettingListViewModels = perDiemSettingListViewModels.Where(e =>
                     e.Name.ToLower().Contains(searchTextLower) ||
                     e.Billable.ToLower().Contains(searchTextLower) ||
                     e.BillableRate.ToString().Contains(searchTextLower) ||
                     e.CustomerName.ToLower().Contains(searchTextLower) ||
                     e.PayDiemRate.ToString().Contains(searchTextLower) ||
                     e.UOMName.ToLower().Contains(searchTextLower)
                      );
                }
                perDiemSettingListViewModels = perDiemSettingListViewModels.ApplyFiltering(searchRequest.request.Filters);
                perDiemSettingViewModelData.Total = perDiemSettingListViewModels.Count();
                perDiemSettingListViewModels = perDiemSettingListViewModels.ApplySorting(searchRequest.request.Sorts);
                perDiemSettingListViewModels = perDiemSettingListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                perDiemSettingViewModelData.Data = perDiemSettingListViewModels.ToList();
                response.Data = perDiemSettingViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo GetAllPerDiemSetting - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetPerDiemSetting(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemSettingViewModel perDiemSettingViewModel = (from a in db.PerDiemSetting
                                                                   where a.Status != (int)StatusEnum.Deleted
                                                                   && a.Id.ToString() == Id
                                                                   select new PerDiemSettingViewModel()
                                                                   {
                                                                       Id = a.Id,
                                                                       Name = a.Name,
                                                                       CreatedDate = a.CreatedDate,
                                                                       CreatedBy = a.CreatedBy,
                                                                       Status = a.Status,
                                                                       Billable = a.Billable,
                                                                       BillableRate = a.BillableRate,
                                                                       CustomerId = a.CustomerId,
                                                                       PayDiemRate = a.PayDiemRate,
                                                                       UOMId = a.UOMId,
                                                                       UpdatedBy = a.Updatedby,
                                                                       UpdatedDate = a.Updateddate,
                                                                   }).FirstOrDefault();
                if (perDiemSettingViewModel != null)
                {
                    perDiemSettingViewModel.ListOfCustomer = (from r in db.Customer
                                                              where r.Status == (int)StatusEnum.Active
                                                              orderby r.CustomerName ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = r.CustomerName,
                                                                  Value = r.CustomerId.ToString(),
                                                              }).ToList();
                    perDiemSettingViewModel.ListOfUOM = (from UOMCV in db.UOMforCustomerAndVendor
                                                         where UOMCV.Status == (int)StatusEnum.Active
                                                         && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                         && (UOMCV.CustomerId == perDiemSettingViewModel.CustomerId || (UOMCV.CustomerId == null && UOMCV.CustomerId == null))
                                                         orderby UOMCV.UnitOfMeasureName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = UOMCV.UnitOfMeasureName,
                                                             Value = UOMCV.Id.ToString(),
                                                         }).ToList();
                    response.Data = perDiemSettingViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo GetPerDiemSetting - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SavePerDiemSetting(PerDiemSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemSetting perDiemSetting;
                if (request.Id != Guid.Empty)//Update
                {
                    perDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == request.Id);
                    perDiemSetting.Updatedby = request.UpdatedBy;
                    perDiemSetting.Updateddate = request.UpdatedDate;
                    db.Entry(perDiemSetting).State = EntityState.Modified;
                }
                else //Insert
                {
                    perDiemSetting = new PerDiemSetting
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.PerDiemSetting.Add(perDiemSetting);
                }
                perDiemSetting.Name = request.Name;
                perDiemSetting.Billable = request.Billable;
                perDiemSetting.PayDiemRate = request.PayDiemRate;
                perDiemSetting.CustomerId = request.CustomerId;
                perDiemSetting.BillableRate = request.Billable == "No" ? 0 : request.BillableRate;
                perDiemSetting.UOMId = request.UOMId;
                perDiemSetting.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                db.SaveChanges();
                response.Message = $"Per Diem Setting {CommonString.SaveMsg}";
                response.Data = perDiemSetting.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo SavePerDiemSetting - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Per Diem Setting {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeletePerDiemSetting(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemSetting perDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id.ToString() == Id);
                if (perDiemSetting != null)
                {
                    perDiemSetting.Status = (int)StatusEnum.Deleted;
                    db.Entry(perDiemSetting).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Per Diem Setting {CommonString.DeleteMsg}";
                    response.Data = perDiemSetting.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo Delete - {ex }");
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
                    PerDiemSetting perDiemSetting = db.PerDiemSetting.FirstOrDefault(p => p.Id == request.Id);

                    if (perDiemSetting != null)
                    {
                        perDiemSetting.ApprovedStatus = request.ApprovedStatus;
                        perDiemSetting.ApprovedBy = userRequiredInfo.FullName;
                        perDiemSetting.ApprovedDate = DateTime.Now;
                        perDiemSetting.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                        db.Entry(perDiemSetting).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Per Diem Setting status changed  to {approvedStatusText} successfully.";

                        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\PerDiemSetting.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@PerDiemSetting_Review", approvedStatusText);

                        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                        {
                            var approved = " The Per Diem Setting <b>" + perDiemSetting.Name + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", approved);
                        }
                        else
                        {
                            string rejectReason = request.RejectReason;
                            var rejected = " The Per Diem Setting <b>" + perDiemSetting.Name + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                        }

                        string subject = "Per Diem Setting Review";
                        var review = db.EmailNoticeRecipients.Where(p => p.Action == "PerDiemSetting").Select(p => p.Emails).FirstOrDefault();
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
                //    response.Message = "Only Admin User can approve or reject the Per Diem Setting.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public bool IsDuplicatePerDiemSetting(string Name, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.PerDiemSetting.Any(p => p.Status == (int)StatusEnum.Active && p.Name == Name && p.Id != Id);
                else
                    Isdup = db.PerDiemSetting.Any(p => p.Status == (int)StatusEnum.Active && p.Name == Name);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo IsDuplicatePerDiemSetting - {ex }");
                return false;
            }
        }

        public PerDiemSettingViewModel Add()
        {
            try
            {
                PerDiemSettingViewModel perDiemSettingViewModel = new PerDiemSettingViewModel
                {
                    ListOfCustomer = (from r in db.Customer
                                      where r.Status == (int)StatusEnum.Active
                                      orderby r.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = r.CustomerName,
                                          Value = r.CustomerId.ToString(),
                                      }).ToList(),
                };
                return perDiemSettingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo Add - {ex}");
                return null;
            }
        }


        public ApiResponseModel PerDiemSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.PerDiemSetting
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.Name
                                    select new SelectListItem()
                                    {
                                        Text = e.Name.Trim(),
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
                    response.Message = " PerDiemSettingNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo PerDiemSettingNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemSettingNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
        public ApiResponseModel PerDiemSettingUOMFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.PerDiemSetting
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = (from UOMCV in db.UOMforCustomerAndVendor
                                                where UOMCV.Status == (int)StatusEnum.Active
                                                && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                && UOMCV.Id == e.UOMId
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
                    response.Message = " PerDiemSettingUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo PerDiemSettingUOMFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemSettingUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel PerDiemCustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.PerDiemSetting
                                    join c in db.Customer on e.CustomerId equals c.CustomerId
                                    where e.Status != (int)StatusEnum.Deleted
                                    select new SelectListItem()
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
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
                    response.Message = " PerDiemSettingUOMFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerDiemSettingRepo PerDiemSettingUOMFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"PerDiemSettingUOMFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
