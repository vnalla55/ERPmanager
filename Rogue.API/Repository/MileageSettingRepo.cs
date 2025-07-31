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
    public interface IMileageSettingRepo
    {
        /// <summary>
        /// Get all mileage setting from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllMileageSetting(SearchRequestModel searchRequest);

        /// <summary>
        /// Get mileage setting by perticular mileage setting id from database.
        /// </summary>
        /// <param name="Id">The MileageSetting identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetMileageSetting(string Id);

        /// <summary>
        /// Insert or update mileage setting in database.
        /// </summary>
        /// <param name="request"><see cref="MileageSettingViewModel"/>The MileageSetting model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveMileageSetting(MileageSettingViewModel request);

        /// <summary>
        /// Delete mileage setting by perticular mileage setting id from database.
        /// </summary>
        /// <param name="Id">The MileageSetting identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteMileageSetting(string Id);

        /// <summary>
        /// Change mileage setting status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// Check mileage setting duplicate exist or not in database
        /// </summary>
        /// <param name="Name">The mileage setting name identifier.</param>
        /// <param name="Id">The mileage setting identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateOnboardingTemplate(string Name, Guid Id);

        /// <summary>
        /// Get dropdown list data like Customer list
        /// </summary>
        /// <returns>
        ///The <see cref="MileageSettingViewModel"/> object.
        /// </returns>
        MileageSettingViewModel Add();

        /// <summary>
        /// This is use for grid column mileage setting name dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel MileageSettingNameFilter();
    }
    public class MileageSettingRepo : IMileageSettingRepo
    {
        private readonly ILogger<MileageSettingRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public MileageSettingRepo(ILogger<MileageSettingRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailHelper emailHelper, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _emailHelper = emailHelper;
            _logger = logger;
            _hostEnvironment = environment;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }


        public ApiResponseModel GetAllMileageSetting(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                MileageSettingViewModelData MileageSettingViewModelData = new MileageSettingViewModelData();
                IQueryable<MileageSettingListViewModel> MileageSettingListViewModels = (from e in db.MileageSetting
                                                                                        where e.Status != (int)StatusEnum.Deleted
                                                                                        orderby e.CreatedDate descending
                                                                                        select new MileageSettingListViewModel()
                                                                                        {
                                                                                            Id = e.Id,
                                                                                            Name = e.Name,
                                                                                            RatePerMile = e.RatePerMile,
                                                                                            Billable = e.Billable,
                                                                                            BillableRate = e.BillableRate,
                                                                                            ApprovedBy = e.ApprovedBy,
                                                                                            ApprovedStatus = e.ApprovedStatus,
                                                                                            RejectReason = e.RejectReason
                                                                                        });
                var mslist = MileageSettingListViewModels.ToList();

                foreach (var item in mslist)
                {
                    var AsignedToIds = (from am in db.MileageSettingCustomerMapping
                                        where am.MileageSettingId == item.Id
                                        select am.CustomerId).ToList();

                    string CustomersName = "";

                    foreach (long selectedValue in AsignedToIds)
                    {
                        var Name = db.Customer.Where(x => x.CustomerId == selectedValue).Select(x => x.CustomerName).FirstOrDefault();
                        CustomersName = " " + Name + "," + CustomersName;
                    }

                    item.CustomerName = CustomersName.TrimEnd(',');
                }

                var msqurable = mslist.AsQueryable();

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    var searchTextLower = searchRequest.searchText.ToLower();
                    msqurable = msqurable.Where(e =>
                     e.Name.ToLower().Contains(searchTextLower) ||
                     e.Billable.ToLower().Contains(searchTextLower) ||
                     e.BillableRate.ToString().Contains(searchTextLower) ||
                     e.CustomerName.ToLower().Contains(searchTextLower) ||
                     e.RatePerMile.ToString().Contains(searchTextLower)
                      );
                }
                msqurable = msqurable.ApplyFiltering(searchRequest.request.Filters);
                MileageSettingViewModelData.Total = msqurable.Count();
                msqurable = msqurable.ApplySorting(searchRequest.request.Sorts);
                msqurable = msqurable.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                MileageSettingViewModelData.Data = msqurable.ToList();
                response.Data = MileageSettingViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo GetAllMileageSetting - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetMileageSetting(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageSettingViewModel MileageSettingViewModel = (from a in db.MileageSetting
                                                                   where a.Status != (int)StatusEnum.Deleted
                                                                   && a.Id.ToString() == Id
                                                                   select new MileageSettingViewModel()
                                                                   {
                                                                       Id = a.Id,
                                                                       Name = a.Name,
                                                                       CreatedDate = a.CreatedDate,
                                                                       CreatedBy = a.CreatedBy,
                                                                       Status = a.Status,
                                                                       Billable = a.Billable,
                                                                       BillableRate = a.BillableRate,
                                                                       RatePerMile = a.RatePerMile,
                                                                       UpdatedBy = a.Updatedby,
                                                                       UpdatedDate = a.Updateddate,
                                                                   }).FirstOrDefault();
                if (MileageSettingViewModel != null)
                {
                    MileageSettingViewModel.ListOfCustomer = (from r in db.Customer
                                                              where r.Status == (int)StatusEnum.Active
                                                              orderby r.CustomerName ascending
                                                              select new SelectListItem()
                                                              {
                                                                  Text = r.CustomerName,
                                                                  Value = r.CustomerId.ToString(),
                                                              }).ToList();

                    MileageSettingViewModel.CustomerIds = (from am in db.MileageSettingCustomerMapping
                                                           where am.MileageSettingId == MileageSettingViewModel.Id
                                                           select am.CustomerId).ToList();

                    foreach (long selectedValue in MileageSettingViewModel.CustomerIds)
                    {
                        foreach (SelectListItem item in MileageSettingViewModel.ListOfCustomer)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }
                    response.Data = MileageSettingViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo GetMileageSetting - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveMileageSetting(MileageSettingViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageSetting MileageSetting;
                if (request.Id != Guid.Empty)//Update
                {
                    MileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == request.Id);
                    MileageSetting.Updatedby = request.UpdatedBy;
                    MileageSetting.Updateddate = request.UpdatedDate;
                    db.Entry(MileageSetting).State = EntityState.Modified;
                }
                else //Insert
                {
                    MileageSetting = new MileageSetting
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.MileageSetting.Add(MileageSetting);
                }
                MileageSetting.Name = request.Name;
                MileageSetting.Billable = request.Billable;
                MileageSetting.RatePerMile = request.RatePerMile;
                MileageSetting.BillableRate = request.Billable == "No" ? 0 : request.BillableRate;
                MileageSetting.ApprovedStatus = (int)ApprovedStatusEnum.Pending;


                List<MileageSettingCustomerMapping> oldMileageSettingCustomerMappingList = db.MileageSettingCustomerMapping.Where(p => p.MileageSettingId == MileageSetting.Id).ToList();
                if (oldMileageSettingCustomerMappingList != null && oldMileageSettingCustomerMappingList.Count > 0)
                {
                    db.MileageSettingCustomerMapping.RemoveRange(oldMileageSettingCustomerMappingList);
                }

                List<MileageSettingCustomerMapping> mileageSettingCustomerMappingMappings = request.CustomerIds.Select(p => new MileageSettingCustomerMapping
                {
                    Id = Guid.NewGuid(),
                    MileageSettingId = MileageSetting.Id,
                    CustomerId = p,
                    UpdatedDate = request.UpdatedDate
                }).ToList();

                if (mileageSettingCustomerMappingMappings != null && mileageSettingCustomerMappingMappings.Count > 0)
                {
                    db.MileageSettingCustomerMapping.AddRange(mileageSettingCustomerMappingMappings);
                }

                db.SaveChanges();

                response.Message = $"Mileage Setting {CommonString.SaveMsg}";
                response.Data = MileageSetting.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo SaveMileageSetting - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Mileage Setting {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteMileageSetting(string Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                MileageSetting MileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id.ToString() == Id);
                if (MileageSetting != null)
                {
                    MileageSetting.Status = (int)StatusEnum.Deleted;
                    db.Entry(MileageSetting).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Mileage Setting {CommonString.DeleteMsg}";
                    response.Data = MileageSetting.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo Delete - {ex }");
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
                    MileageSetting MileageSetting = db.MileageSetting.FirstOrDefault(p => p.Id == request.Id);

                    if (MileageSetting != null)
                    {
                        MileageSetting.ApprovedStatus = request.ApprovedStatus;
                        MileageSetting.ApprovedBy = userRequiredInfo.FullName;
                        MileageSetting.ApprovedDate = DateTime.Now;
                        MileageSetting.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                        db.Entry(MileageSetting).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Mileage Setting status changed  to {approvedStatusText} successfully.";

                        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\MileageSetting.html";
                        string readdata = File.ReadAllText(path);
                        var body = "";
                        string replaceReason = Regex.Replace(readdata, "@MileageSetting_Review", approvedStatusText);

                        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                        {
                            var approved = " The Mileage Setting <b>" + MileageSetting.Name + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", approved);
                        }
                        else
                        {
                            string rejectReason = request.RejectReason;
                            var rejected = " The Mileage Setting <b>" + MileageSetting.Name + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                        }

                        string subject = "Mileage Setting Review";
                        var review = db.EmailNoticeRecipients.Where(p => p.Action == "MileageSetting").Select(p => p.Emails).FirstOrDefault();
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
                //    response.Message = "Only Admin User can approve or reject the Mileage Setting.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public bool IsDuplicateOnboardingTemplate(string Name, Guid Id)
        {
            try
            {
                bool Isdup = false;
                if (Id != Guid.Empty)
                    Isdup = db.MileageSetting.Any(p => p.Status == (int)StatusEnum.Active && p.Name == Name && p.Id != Id);
                else
                    Isdup = db.MileageSetting.Any(p => p.Status == (int)StatusEnum.Active && p.Name == Name);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo IsDuplicateMileageSetting - {ex }");
                return false;
            }
        }

        public MileageSettingViewModel Add()
        {
            try
            {
                MileageSettingViewModel MileageSettingViewModel = new MileageSettingViewModel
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
                return MileageSettingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel MileageSettingNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from e in db.MileageSetting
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
                    response.Message = " MileageSettingNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"MileageSettingRepo MileageSettingNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"MileageSettingNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
