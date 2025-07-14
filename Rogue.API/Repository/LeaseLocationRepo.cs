using Hangfire;
using Intuit.Ipp.Data;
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
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface ILeaseLocationRepo
    {
        /// <summary>
        /// Get all lease location from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllLeaseLocation(SearchRequestModel searchRequest);

        /// <summary>
        /// Get lease location by perticular lease location id from database.
        /// </summary>
        /// <param name="leaseLocationId">The LeaseLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetLeaseLocation(string leaseLocationId);

        /// <summary>
        /// Insert or update lease location number in database.
        /// </summary>
        /// <param name="request"><see cref="LeaseLocationViewModel"/>The LeaseLocation model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveLeaseLocation(LeaseLocationViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete lease location by perticular lease location id from database.
        /// </summary>
        /// <param name="leaseLocationId">The LeaseLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteLeaseLocation(string leaseLocationId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check lease location duplicate exist or not in database
        /// </summary>
        /// <param name="leaseLocationName">The Lease location Name identifier.</param>
        /// <param name="leaseLocationId">The lease location identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateLeaseLocation(string leaseLocationName, Guid leaseLocationId, long customerId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="LeaseLocationViewModel"/> object.
        /// </returns>
        LeaseLocationViewModel Add();

        /// <summary>
        /// Change lease location status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Get list of country based on state name.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCounty(long stateName);

        /// <summary>
        /// Get list of city based on country name.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCity(long countyName);

        /// <summary>
        /// Get list of lease location based on customer.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillLeaseLocation(long customerId);

        /// <summary>
        /// Get lease location history based on perticular history id.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ViewHistoryDetail(Guid historyId);

        /// <summary>
        /// Get list of city for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCity();

        /// <summary>
        /// Get list of state for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllState();

        /// <summary>
        /// Get list of country for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCountry();

        /// <summary>
        /// Get list of job ticket created for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTOrderBy();

        /// <summary>
        /// Get list of job ticket afe for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTAFE();

        /// <summary>
        /// Get list of lease location for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllLeaseLocsList();

        /// <summary>
        /// Get list of customer for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomersList();

        /// <summary>
        /// Get list of sub customer for grid dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        List<SelectListItem> GetSubCustomersByParent(long parentCustomerId);

        /// <summary>
        /// Import holidays list  from excel.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetDetailListViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ImportExcelSave(List<LeaseLocationViewModel> request, Guid adminUserId);

        ApiResponseModel GetBranchLocation(long customerId);

        /// <summary>
        /// Get list of lease location based on customer & branch based on customer.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillBranchsLocations(long customerId);
        ApiResponseModel FillLeaseLocationsBySubCustomer(long subCustomerId);
    }

    public class LeaseLocationRepo : ILeaseLocationRepo
    {
        private readonly ILogger<CustomerForemanRepo> _logger;
        public RogueDbContext db;
        private IWebHostEnvironment _hostEnvironment;
        private readonly IEmailHelper _emailHelper;
        private readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;

        public LeaseLocationRepo(ILogger<CustomerForemanRepo> logger, RogueDbContext _db, IWebHostEnvironment environment, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests)
        {
            _logger = logger;
            db = _db;
            _hostEnvironment = environment;
            _emailHelper = emailHelper;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;

        }

        public ApiResponseModel GetAllLeaseLocation(SearchRequestModel searchRequest)
        {
            try
            {
                string searchTextLower = "";
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    searchTextLower = searchRequest.searchText.ToLower();

                }
                ApiResponseModel response = new ApiResponseModel();
                LeaseLocationViewModelData leaseLocationViewModelData = new LeaseLocationViewModelData();
                IQueryable<LeaseLocationViewModel> leaseLocationViewModels = (from l in db.LeaseLocation
                                                                              join c in db.Customer on l.CustomerId equals c.CustomerId into cc
                                                                              from cust in cc.DefaultIfEmpty()
                                                                              join u in db.Users on l.CreatedBy equals u.ID into aa
                                                                              from usr in aa.DefaultIfEmpty()
                                                                              join u in db.Users on l.UpdatedBy equals u.ID into bb
                                                                              from upu in bb.DefaultIfEmpty()
                                                                              join d in db.StateMaster on l.StateId equals d.StateId into dd
                                                                              from st in dd.DefaultIfEmpty()
                                                                              join e in db.CountyMaster on l.CountyId equals e.CountyId into ee
                                                                              from cot in ee.DefaultIfEmpty()
                                                                              join f in db.CityMaster on l.CityId equals f.CityId into ff
                                                                              from cty in ff.DefaultIfEmpty()
                                                                              where l.Status != (int)StatusEnum.Deleted
                                                                              && (searchTextLower == "" ||
                                                                              (
                                                                              l.LeaseLocationName.ToLower().Contains(searchTextLower)
                                                                              || l.Latitude.ToLower().Contains(searchTextLower)
                                                                              || l.Longitude.ToLower().Contains(searchTextLower)
                                                                              || (cust != null && cust.CustomerName.ToLower().Contains(searchTextLower))
                                                                              || (l.AFENumber != null && l.AFENumber.ToLower().Contains(searchTextLower))
                                                                              || (cot != null && cot.CountyName.ToLower().Contains(searchTextLower)) ||
                                                                            (st != null && st.StateName.ToLower().Contains(searchTextLower)) ||
                                                                            (cty != null && cty.CityName.ToLower().Contains(searchTextLower)) ||
                                               (l.Address != null && l.Address.ToLower().Contains(searchTextLower)) ||
                                                                 (usr != null && usr.UserName.ToLower().Contains(searchTextLower))))
                                                                              orderby l.CreatedDate descending
                                                                              select new LeaseLocationViewModel()
                                                                              {
                                                                                  LeaseLocationId = l.LeaseLocationId,
                                                                                  LeaseLocationName = l.LeaseLocationName,
                                                                                  Note = l.Note,
                                                                                  CustomerId = l.CustomerId,
                                                                                  CustomerName = cust.CustomerName,
                                                                                  AFENumber = l.AFENumber,
                                                                                  County = cot.CountyName,
                                                                                  Address = l.Address,
                                                                                  City = cty.CityName,
                                                                                  State = st.StateName,
                                                                                  CreatedBy = l.CreatedBy,
                                                                                  CreatedByName = usr.FirstName + ' ' + usr.LastName,
                                                                                  CreatedDate = l.CreatedDate,
                                                                                  UpdatedBy = l.UpdatedBy,
                                                                                  UpdatedByName = usr.FirstName + ' ' + usr.LastName,
                                                                                  UpdatedDate = l.UpdatedDate,
                                                                                  Status = l.Status,
                                                                                  ApprovedStatus = l.ApprovedStatus,
                                                                                  ApprovedBy = l.ApprovedBy,
                                                                                  RejectReason = l.RejectReason,
                                                                                  Latitude = l.Latitude,
                                                                                  Longitude = l.Longitude,
                                                                                  BranchName = string.Join(" @,@ ",
           from x in db.LeaseLocationsBranchMapping
           join b in db.BranchLocation on x.BranchId equals b.BranchId
           where x.CustomerId == l.CustomerId && x.LeaseLocationId == l.LeaseLocationId
           select b.BranchLocationName)
                                                                              });
                //if (!string.IsNullOrEmpty(searchRequest.searchText))
                //{
                //    string searchTextLower = searchRequest.searchText.ToLower();
                //    leaseLocationViewModels = leaseLocationViewModels.Where(l => l.LeaseLocationName.ToLower().Contains(searchTextLower) ||
                //    (l.CustomerName != null && l.CustomerName.ToLower().Contains(searchTextLower)) ||
                //    (l.AFENumber != null && l.AFENumber.ToLower().Contains(searchTextLower)) ||
                //    (l.County != null && l.County.ToLower().Contains(searchTextLower)) ||
                //    (l.State != null && l.State.ToLower().Contains(searchTextLower)) ||
                //    (l.City != null && l.City.ToLower().Contains(searchTextLower)) ||
                //    (l.Address != null && l.Address.ToLower().Contains(searchTextLower)) ||
                //    (l.CreatedByName != null && l.CreatedByName.ToLower().Contains(searchTextLower)) ||
                //    (l.BranchName != null && l.BranchName.ToLower().Contains(searchTextLower))
                //    );
                //}
                leaseLocationViewModels = leaseLocationViewModels.ApplyFiltering(searchRequest.request.Filters);
                leaseLocationViewModelData.Total = leaseLocationViewModels.Count();
                leaseLocationViewModels = leaseLocationViewModels.ApplySorting(searchRequest.request.Sorts);
                leaseLocationViewModels = leaseLocationViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                var data = leaseLocationViewModels.ToList();
                //     foreach (var item in data)
                //     {
                //         item.BranchName = string.Join("@,@ ",
                //from x in db.LeaseLocationsBranchMapping
                //join b in db.BranchLocation on x.BranchId equals b.BranchId
                //where x.CustomerId == item.CustomerId && x.LeaseLocationId == item.LeaseLocationId
                //select b.BranchLocationName);
                //     }
                leaseLocationViewModelData.Data = data;
                response.Data = leaseLocationViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllLeaseLocation - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetLeaseLocation(string leaseLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                LeaseLocationViewModel leaseLocationViewModel = (from l in db.LeaseLocation
                                                                 join c in db.Customer on l.CustomerId equals c.CustomerId into cc
                                                                 from cust in cc.DefaultIfEmpty()
                                                                 where l.Status != (int)StatusEnum.Deleted
                                                                 && l.LeaseLocationId.ToString() == leaseLocationId
                                                                 select new LeaseLocationViewModel()
                                                                 {
                                                                     LeaseLocationId = l.LeaseLocationId,
                                                                     CustomerId = l.CustomerId,
                                                                     SubCustomerId = l.SubCustomerId,
                                                                     CustomerName = cust.CustomerName,
                                                                     LeaseLocationName = l.LeaseLocationName,
                                                                     AFENumber = l.AFENumber,
                                                                     Address = l.Address,
                                                                     StateId = l.StateId,
                                                                     CountyId = l.CountyId,
                                                                     CityId = l.CityId,
                                                                     ZipCode = l.ZipCode,
                                                                     Note = l.Note,
                                                                     CreatedBy = l.CreatedBy,
                                                                     CreatedDate = l.CreatedDate,
                                                                     UpdatedBy = l.UpdatedBy,
                                                                     UpdatedDate = l.UpdatedDate,
                                                                     Status = l.Status,
                                                                     ApprovedStatus = l.ApprovedStatus,
                                                                     ApprovedBy = l.ApprovedBy,
                                                                     RejectReason = l.RejectReason,
                                                                     Latitude = l.Latitude,
                                                                     Longitude = l.Longitude
                                                                 }).FirstOrDefault();
                if (leaseLocationViewModel != null)
                {
                    long? parentCustomerId = db.Customer
                       .Where(c => c.CustomerId == leaseLocationViewModel.CustomerId)
                       .Select(c => c.CustomerId)
                       .FirstOrDefault();

                    leaseLocationViewModel.BranchsIds = (from x in db.LeaseLocationsBranchMapping
                                                         where x.LeaseLocationId == leaseLocationViewModel.LeaseLocationId
                                                         select x.BranchId
                                                       ).ToList();
                    leaseLocationViewModel.ListOfBranchs = (from blm in db.BranchLocationCustomerMapping
                                                            join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                                            orderby bl.BranchLocationName
                                                            where blm.CustomerId == leaseLocationViewModel.CustomerId && bl.Status == (int)StatusEnum.Active
                                                            select new SelectListItem
                                                            {
                                                                Text = bl.BranchLocationName,
                                                                Value = blm.BranchId.ToString(),
                                                            }).ToList();
                    leaseLocationViewModel.ListOfCustomer = (from r in db.Customer
                                                             where r.Status == (int)StatusEnum.Active
                                                             && !r.IsSubCustomer
                                                             && r.ParentCustomerId == null
                                                             orderby r.CustomerName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = r.CustomerName,
                                                                 Value = r.CustomerId.ToString(),
                                                             }).ToList();
                    leaseLocationViewModel.ListOfSubCustomer = (from c in db.Customer
                                                            where c.Status == (int)StatusEnum.Active
                                                                  && c.IsSubCustomer == true
                                                                  && c.ParentCustomerId == parentCustomerId
                                                            orderby c.CustomerName
                                                            select new SelectListItem
                                                            {
                                                                Text = c.CustomerName,
                                                                Value = c.CustomerId.ToString()
                                                            }).ToList();
                    leaseLocationViewModel.ListOfStatus = (from r in db.Status
                                                           where r.Description != "Deleted"
                                                           orderby r.Description ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = r.Description,
                                                               Value = r.StatusID.ToString(),
                                                           }).ToList();
                    leaseLocationViewModel.ListOfState = (from lm in db.StateMaster
                                                          orderby lm.StateName
                                                          select new SelectListItem
                                                          {
                                                              Text = lm.StateName,
                                                              Value = lm.StateId.ToString(),
                                                          }).ToList();
                    leaseLocationViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                           orderby cm.CountyName
                                                           where cm.StateId == leaseLocationViewModel.StateId
                                                           select new SelectListItem
                                                           {
                                                               Text = cm.CountyName,
                                                               Value = cm.CountyId.ToString(),
                                                           }).ToList();
                    leaseLocationViewModel.ListOfCity = (from ctm in db.CityMaster
                                                         orderby ctm.CityName
                                                         where ctm.CountyId == leaseLocationViewModel.CountyId
                                                         select new SelectListItem
                                                         {
                                                             Text = ctm.CityName,
                                                             Value = ctm.CityId.ToString(),
                                                         }).ToList();
                    leaseLocationViewModel.LeaseLocationsAFEHistoryViewModels = (from llafe in db.LeaseLocationsAFEHistory
                                                                                 join bt in db.FieldTicketBilingType on llafe.BillingTypeId equals bt.BilingTypeId into aa
                                                                                 from bltype in aa.DefaultIfEmpty()
                                                                                 join u in db.Users on llafe.SubmittedById equals u.ID into bb
                                                                                 from usr in bb.DefaultIfEmpty()
                                                                                 where llafe.LeaseLocationId == leaseLocationViewModel.LeaseLocationId
                                                                                 orderby llafe.UpdatedDate descending
                                                                                 select new LeaseLocationsAFEHistoryViewModel()
                                                                                 {
                                                                                     Id = llafe.Id,
                                                                                     LeaseLocationId = llafe.LeaseLocationId,
                                                                                     AFENumber = llafe.AFENumber,
                                                                                     BillingTypeId = llafe.BillingTypeId,
                                                                                     BillingTypeName = bltype.BilingTypeName,
                                                                                     StartingDate = llafe.StartingDate,
                                                                                     EndingDate = llafe.EndingDate,
                                                                                     SubmittedById = llafe.SubmittedById,
                                                                                     SubmittedByName = usr.FirstName + ' ' + usr.LastName,
                                                                                     UpdatedDate = llafe.UpdatedDate,
                                                                                     TotalBilledout = llafe.TotalBilledout
                                                                                 }).ToList();
                    leaseLocationViewModel.LeaseLocationHistory = (from llh in db.LeaseLocationHistory
                                                                   where llh.LeaseLocationId == leaseLocationViewModel.LeaseLocationId
                                                                   select new LeaseLocationHistoryViewModel()
                                                                   {
                                                                       Id = llh.Id,
                                                                       Action = llh.Action,
                                                                       LeaseLocationId = llh.LeaseLocationId,
                                                                       EffectDate = llh.EffectDate,
                                                                       ChangesMadeBy = llh.ChangesMadeBy,
                                                                       Notes = llh.Notes
                                                                   }).ToList();
                    response.Data = leaseLocationViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetLeaseLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveLeaseLocation(LeaseLocationViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string actionForHistory = "";
                #region Validation for Invalid AFENumber Enter ->Cuurently Commented
                //var aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberOrAFEProperty == request.AFENumber && p.Status != (int)StatusEnum.Deleted);
                //if (aFENumber == null)
                //{
                //    response.Code = (int)HttpStatusCode.NotFound;
                //    response.Message = "AFENumber does not exists!";
                //    return response;
                //}
                #endregion

                LeaseLocation leaseLocation;
                if (request.LeaseLocationId != Guid.Empty)//Update
                {
                    leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == request.LeaseLocationId);
                    leaseLocation.UpdatedBy = request.UpdatedBy;
                    leaseLocation.UpdatedDate = request.UpdatedDate;
                    db.Entry(leaseLocation).State = EntityState.Modified;

                    actionForHistory = CommonString.Edited;
                }
                else //Insert
                {
                    leaseLocation = new LeaseLocation
                    {
                        LeaseLocationId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate
                    };
                    db.LeaseLocation.Add(leaseLocation);

                    actionForHistory = CommonString.Added;
                }
                leaseLocation.LeaseLocationName = request.LeaseLocationName;
                leaseLocation.CustomerId = request.CustomerId;
                leaseLocation.SubCustomerId = request.SubCustomerId;
                leaseLocation.AFENumber = request.AFENumber;
                leaseLocation.Address = request.Address;
                leaseLocation.CityId = request.CityId;
                leaseLocation.StateId = request.StateId;
                leaseLocation.CountyId = request.CountyId;
                leaseLocation.ZipCode = request.ZipCode;
                leaseLocation.Note = request.Note;
                leaseLocation.Status = request.Status;
                leaseLocation.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                leaseLocation.ApprovedBy = request.ApprovedBy;
                leaseLocation.RejectReason = request.RejectReason;
                leaseLocation.Latitude = request.Latitude;
                leaseLocation.Longitude = request.Longitude;
                db.SaveChanges();

                // Remove all existing mappings for the LeaseLocation
                var existingMappings = db.LeaseLocationsBranchMapping
                                         .Where(x => x.LeaseLocationId == leaseLocation.LeaseLocationId)
                                         .ToList();
                if (existingMappings.Any())
                {
                    db.LeaseLocationsBranchMapping.RemoveRange(existingMappings);
                    db.SaveChanges(); // Save immediately to prevent duplicate constraint issues
                }

                // Add all selected mappings again
                if (request.BranchsIds != null && request.BranchsIds.Count > 0)
                {
                    var newMappings = request.BranchsIds.Select(branchId => new LeaseLocationsBranchMapping
                    {
                        BranchId = branchId,
                        CustomerId = leaseLocation.CustomerId,
                        LeaseLocationId = leaseLocation.LeaseLocationId,
                    }).ToList();

                    db.LeaseLocationsBranchMapping.AddRange(newMappings);
                }
                db.SaveChanges();



                #region Manage History Of User
                LeaseLocationHistory leaseLocationHistory = new LeaseLocationHistory
                {
                    Id = Guid.NewGuid(),
                    LeaseLocationId = leaseLocation.LeaseLocationId,
                    EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                    Action = actionForHistory,
                    ChangesMadeBy = changesMadeBy,
                    Notes = string.Empty
                };
                db.LeaseLocationHistory.Add(leaseLocationHistory);
                db.SaveChanges();
                #endregion

                response.Data = leaseLocation.LeaseLocationId;
                response.Message = $"Lease Location {CommonString.SaveMsg}";

                _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.LeaseLocationApproval, leaseLocation.LeaseLocationId.ToString(), request.LeaseLocationId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.LeaseLocationId == Guid.Empty ? false : true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo SaveLeaseLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Location {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public bool IsDuplicateLeaseLocation(string leaseLocationName, Guid leaseLocationId, long customerId)
        {
            try
            {
                var Isdup = false;
                if (leaseLocationId != Guid.Empty)
                    Isdup = db.LeaseLocation.Any(p => p.CustomerId == customerId && p.LeaseLocationName == leaseLocationName && p.LeaseLocationId != leaseLocationId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.LeaseLocation.Any(p => p.CustomerId == customerId && p.LeaseLocationName == leaseLocationName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo IsDuplicateLeaseLocation - {ex}");
                return false;
            }
        }

        public LeaseLocationViewModel Add()
        {
            try
            {
                LeaseLocationViewModel leaseLocationViewModel = new LeaseLocationViewModel
                {
                    ListOfBranchs = (from blm in db.BranchLocationCustomerMapping
                                    join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                    where bl.Status == (int)StatusEnum.Active
                                    orderby bl.BranchLocationName
                                    select new SelectListItem
                                    {
                                        Text = bl.BranchLocationName,
                                        Value = bl.BranchId.ToString()
                                    }).Distinct().ToList(),
                    ListOfStatus = (from r in db.Status
                                    where r.Description != "Deleted"
                                    orderby r.Description ascending
                                    select new SelectListItem()
                                    {
                                        Text = r.Description,
                                        Value = r.StatusID.ToString(),
                                    }).ToList(),
                    ListOfState = (from r in db.StateMaster
                                   where r.Status == (int)StatusEnum.Active
                                   orderby r.StateName ascending
                                   select new SelectListItem()
                                   {
                                       Text = r.StateName,
                                       Value = r.StateId.ToString(),
                                   }).ToList()
                };
                return leaseLocationViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo Add - {ex}");
                return null;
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

                    LeaseLocation po = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.LeaseLocationApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.LeaseLocationName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;
                return response;

                ////var userRequiredInfo = (from a in db.Users
                ////                        where a.Status == (int)StatusEnum.Active
                ////                         && a.ID == adminUserId
                ////                        select new UserModel
                ////                        {
                ////                            FullName = a.FirstName + ' ' + a.LastName,
                ////                            userRoles = (from ua in db.UserRoleMapping
                ////                                         join r in db.Role on ua.RoleId equals r.RoleId
                ////                                         where ua.UserId == adminUserId
                ////                                         select r.RoleName
                ////                                                          ).ToList(),
                ////                        }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////    LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == request.Id);
                ////    if (leaseLocation != null)
                ////    {
                ////        leaseLocation.ApprovedStatus = request.ApprovedStatus;
                ////        leaseLocation.ApprovedBy = userRequiredInfo.FullName;
                ////        leaseLocation.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////        db.Entry(leaseLocation).State = EntityState.Modified;

                ////        #region Manage History Table - Inserting Record

                ////        string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////        LeaseLocationHistory leaseLocationHistory = new LeaseLocationHistory()
                ////        {
                ////            Id = Guid.NewGuid(),
                ////            LeaseLocationId = leaseLocation.LeaseLocationId,
                ////            EffectDate = DateTime.Now,
                ////            Action = approvedStatusText,
                ////            ChangesMadeBy = userRequiredInfo.FullName,
                ////            Notes = string.Empty,
                ////        };
                ////        db.LeaseLocationHistory.Add(leaseLocationHistory);

                ////        #endregion

                ////        db.SaveChanges();
                ////        response.Message = $"Lease Location status changed  to {approvedStatusText} successfully.";

                ////        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\LeaseLocation.html";
                ////        string readdata = File.ReadAllText(path);
                ////        var body = "";
                ////        string replaceReason = Regex.Replace(readdata, "@LeaseLocation_Review", approvedStatusText);

                ////        string customerName = db.Customer.Where(p => p.CustomerId == leaseLocation.CustomerId).Select(p => p.CustomerName).FirstOrDefault();

                ////        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////        {
                ////            var approved = " The Lease Location <b>" + leaseLocation.LeaseLocationName + "</b> for customer <b>" + customerName + " </b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////            body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////        }
                ////        else
                ////        {
                ////            string rejectReason = request.RejectReason;
                ////            var rejected = " The Lease Location <b>" + leaseLocation.LeaseLocationName + "</b> for customer <b>" + customerName + " </b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////        }

                ////        string subject = "Lease Location Review";
                ////        var review = db.EmailNoticeRecipients.Where(p => p.Action == "LeaseLocation").Select(p => p.Emails).FirstOrDefault();

                ////        BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////        //SendEmail(review, subject, body, "Rogue Energy Service");
                ////    }
                ////    else
                ////    {
                ////        response.Message = CommonString.NoRecordFound;
                ////        response.Code = (int)HttpStatusCode.NotFound;
                ////    }
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Lease Location.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}

            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel DeleteLeaseLocation(string leaseLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.AFENumber
                    .Where(p => p.Status != (int)StatusEnum.Deleted && p.LeaseLocationIds != null)
                    .ToList()
                    .Count(p => p.LeaseLocationIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Contains(leaseLocationId));
                if (usedCount > 0)
                    message = "AFE Number";
                else if (usedCount <= 0)
                {
                    usedCount = db.PurchaseOrder.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                    message = "Purchase Order";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.Project.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                    message = "Project";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.JobTicket.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                    message = "Job Ticket";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Lease Location because it is already used in {message}.";
                    return response;
                }
                LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId.ToString() == leaseLocationId);
                if (leaseLocation != null)
                {
                    leaseLocation.Status = (int)StatusEnum.Deleted;
                    db.Entry(leaseLocation).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Lease Location {CommonString.DeleteMsg}";
                    response.Data = leaseLocation.LeaseLocationId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo DeleteLeaseLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Location {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var item in ids)
                {
                    string leaseLocationId = item.ToString();

                    int usedCount = 0;
                    string message = "";
                    usedCount = db.AFENumber
                        .Where(p => p.Status != (int)StatusEnum.Deleted && p.LeaseLocationIds != null)
                        .ToList()
                        .Count(p => p.LeaseLocationIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Contains(leaseLocationId));
                    if (usedCount > 0)
                        message = "AFE Number";
                    else if (usedCount <= 0)
                    {
                        usedCount = db.PurchaseOrder.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                        message = "Purchase Order";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.Project.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                        message = "Project";
                    }
                    else if (usedCount <= 0)
                    {
                        usedCount = db.JobTicket.Count(p => p.LeaseLocationId.ToString() == leaseLocationId);
                        message = "Job Ticket";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete Lease Location because it is already used in {message}.";
                        return response;
                    }
                    LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId.ToString() == leaseLocationId);
                    if (leaseLocation != null)
                    {
                        leaseLocation.Status = (int)StatusEnum.Deleted;
                        db.Entry(leaseLocation).State = EntityState.Modified;
                        db.SaveChanges();

                        response.Data = leaseLocation.LeaseLocationId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Lease Location {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo AllDelete - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Location {CommonString.DeleteFailedMsg}";
            }
            return response;
        }
        public ApiResponseModel FillCounty(long stateId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfCounty = new List<SelectListItem>();
                listOfCounty = (from lm in db.CountyMaster
                                orderby lm.CountyName
                                where lm.StateId == stateId
                                select new SelectListItem
                                {
                                    Text = lm.CountyName,
                                    Value = lm.CountyId.ToString(),
                                }).ToList();
                if (listOfCounty == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCounty;
                    response.Message = "FillCounty Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillCounty - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCounty failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillCity(long countyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfCity = new List<SelectListItem>();
                listOfCity = (from lm in db.CityMaster
                              orderby lm.CityName
                              where lm.CountyId == countyId
                              select new SelectListItem
                              {
                                  Text = lm.CityName,
                                  Value = lm.CityId.ToString(),
                              }).ToList();
                if (listOfCity == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCity;
                    response.Message = "FillCity Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillCity - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCity failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillLeaseLocation(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listLeaseLocation = new List<SelectListItem>();
                listLeaseLocation = (from ll in db.LeaseLocation
                                     orderby ll.LeaseLocationName
                                     where ll.CustomerId == customerId
                                     && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && ll.Status == (int)StatusEnum.Active
                                     select new SelectListItem
                                     {
                                         Text = ll.LeaseLocationName,
                                         Value = ll.LeaseLocationId.ToString(),
                                     }).ToList();
                if (listLeaseLocation == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listLeaseLocation;
                    response.Message = "FillLeaseLocation Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillLeaseLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillLeaseLocation failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }


        public ApiResponseModel FillBranchsLocations(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerBranchsLocationsModel customerBranchsLocations = new CustomerBranchsLocationsModel();
                //customerBranchsLocations.ListOfLeaseLocation = (from ll in db.LeaseLocation
                //                                                orderby ll.LeaseLocationName
                //                                                where ll.CustomerId == customerId
                //                                                && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                && ll.Status == (int)StatusEnum.Active
                //                                                select new SelectListItem
                //                                                {
                //                                                    Text = ll.LeaseLocationName,
                //                                                    Value = ll.LeaseLocationId.ToString(),
                //                                                }).ToList();

                customerBranchsLocations.ListOfBranch = (from blm in db.BranchLocationCustomerMapping
                                                         join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                                         where blm.CustomerId == customerId
                                                               && bl.Status == (int)StatusEnum.Active
                                                               && (bl.BranchLocationName.ToLower() == "midland, tx"
                                                                   || bl.BranchLocationName.ToLower() == "haltom city, tx")
                                                         orderby bl.BranchLocationName
                                                         select new SelectListItem
                                                         {
                                                             Text = bl.BranchLocationName,
                                                             Value = blm.BranchId.ToString(),
                                                         }).ToList();
                response.Data = customerBranchsLocations;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo FillLeaseLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillLeaseLocation failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillLeaseLocationsBySubCustomer(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Initialize a new model to store the list of lease locations
                var customerBranchsLocations = new CustomerBranchsLocationsModel();

                // Fetch Lease Locations based on SubCustomerId
                customerBranchsLocations.ListOfLeaseLocation = (from ll in db.LeaseLocation
                                                                where ll.SubCustomerId == subCustomerId
                                                                && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                && ll.Status == (int)StatusEnum.Active
                                                                select new SelectListItem
                                                                {
                                                                    Text = ll.LeaseLocationName,
                                                                    Value = ll.LeaseLocationId.ToString()
                                                                }).ToList();

                // Return the list of Lease Locations as part of the API response
                response.Data = customerBranchsLocations.ListOfLeaseLocation;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching Lease Locations for SubCustomer: {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error fetching Lease Locations.";
                response.Data = new List<SelectListItem>(); // Return empty list in case of failure
                return response;
            }
        }

        public ApiResponseModel ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DateTime effectDate = db.LeaseLocationHistory.FirstOrDefault(p => p.Id == historyId).EffectDate;

                List<LeaseLocation_Audit> auditLeaseLocationList = db.LeaseLocation_Audit.Where(p => p.UpdatedDate == effectDate).Take(2).ToList();
                if (auditLeaseLocationList == null || auditLeaseLocationList.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }
                HistoryDetailListViewModel historyDetailListViewModel = new HistoryDetailListViewModel();
                LeaseLocation_Audit oldHistory = auditLeaseLocationList.Where(p => p.Flag == "OLD").FirstOrDefault();
                LeaseLocation_Audit newHistory = auditLeaseLocationList.Where(p => p.Flag == "NEW").FirstOrDefault();

                HistoryDetailViewModel historyDetail;
                if (oldHistory.CustomerId != newHistory.CustomerId)
                {
                    string oldCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == oldHistory.CustomerId)?.CustomerName;
                    string newCustomerName = db.Customer.FirstOrDefault(p => p.CustomerId == newHistory.CustomerId)?.CustomerName;
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Customer Name";
                    historyDetail.OldValue = oldCustomerName;
                    historyDetail.NewValue = newCustomerName;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }
                if (oldHistory.LeaseLocationName != newHistory.LeaseLocationName)
                {
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Lease Location Name";
                    historyDetail.OldValue = oldHistory.LeaseLocationName;
                    historyDetail.NewValue = newHistory.LeaseLocationName;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }
                if (oldHistory.AFENumber != newHistory.AFENumber)
                {
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "AFE Number";
                    historyDetail.OldValue = oldHistory.AFENumber;
                    historyDetail.NewValue = newHistory.AFENumber;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }
                if (oldHistory.Note != newHistory.Note)
                {
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Note";
                    historyDetail.OldValue = oldHistory.Note;
                    historyDetail.NewValue = newHistory.Note;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }

                if (oldHistory.Status != newHistory.Status)
                {
                    string oldStatus = db.Status.FirstOrDefault(p => p.StatusID == oldHistory.Status)?.Description;
                    string newStatus = db.Status.FirstOrDefault(p => p.StatusID == newHistory.Status)?.Description;
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Status";
                    historyDetail.OldValue = oldStatus;
                    historyDetail.NewValue = newStatus;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }

                if (oldHistory.Address != newHistory.Address)
                {
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Address";
                    historyDetail.OldValue = oldHistory.Address;
                    historyDetail.NewValue = newHistory.Address;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }

                if (oldHistory.ZipCode != newHistory.ZipCode)
                {
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "Zip Code";
                    historyDetail.OldValue = oldHistory.ZipCode;
                    historyDetail.NewValue = newHistory.ZipCode;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }

                if (oldHistory.StateId != newHistory.StateId)
                {
                    string oldStateName = db.StateMaster.FirstOrDefault(p => p.StateId == oldHistory.StateId)?.StateName;
                    string newStateName = db.StateMaster.FirstOrDefault(p => p.StateId == newHistory.StateId)?.StateName;
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "State Name";
                    historyDetail.OldValue = oldStateName;
                    historyDetail.NewValue = newStateName;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }
                if (oldHistory.CountyId != newHistory.CountyId)
                {
                    string oldCountyName = db.CountyMaster.FirstOrDefault(p => p.CountyId == oldHistory.CountyId)?.CountyName;
                    string newCountyName = db.CountyMaster.FirstOrDefault(p => p.CountyId == newHistory.CountyId)?.CountyName;
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "County Name";
                    historyDetail.OldValue = oldCountyName;
                    historyDetail.NewValue = newCountyName;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }
                if (oldHistory.CityId != newHistory.CityId)
                {
                    string oldCityName = db.CityMaster.FirstOrDefault(p => p.CityId == oldHistory.CityId)?.CityName;
                    string newCityName = db.CityMaster.FirstOrDefault(p => p.CityId == newHistory.CityId)?.CityName;
                    historyDetail = new HistoryDetailViewModel();
                    historyDetail.ColumnName = "City Name";
                    historyDetail.OldValue = oldCityName;
                    historyDetail.NewValue = newCityName;
                    historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                }

                response.Data = historyDetailListViewModel;
                response.Message = $"{CommonString.Success}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo ViewHistoryDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"View History Detail {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel GetAllCity()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfCity = (from u in db.LeaseLocation
                                  join c in db.CityMaster on u.CityId equals c.CityId
                                  where u.Status != (int)StatusEnum.Deleted
                                  select new SelectListItem()
                                  {
                                      Text = c.CityName,
                                      Value = u.CityId.ToString(),
                                  }).Distinct().ToList();

                if (ListOfCity == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCity;
                    response.Message = "CityList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllCity - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CityList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllState()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfState = (from u in db.LeaseLocation
                                   join s in db.StateMaster on u.StateId equals s.StateId
                                   where u.Status != (int)StatusEnum.Deleted
                                   select new SelectListItem()
                                   {
                                       Text = s.StateName,
                                       Value = u.StateId.ToString(),
                                   }).Distinct().ToList();

                if (ListOfState == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfState;
                    response.Message = "StateList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllState - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"StateList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllCountry()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfCountry = (from l in db.LeaseLocation
                                     join c in db.CountyMaster on l.CountyId equals c.CountyId
                                     where l.Status != (int)StatusEnum.Deleted
                                     select new SelectListItem()
                                     {
                                         Text = c.CountyName,
                                         Value = l.CountyId.ToString(),
                                     }).Distinct().ToList();

                if (ListOfCountry == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCountry;
                    response.Message = "CountryList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllCountry - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CountryList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfCustomer = (from a in db.LeaseLocation
                                      join c in db.Customer on a.CustomerId equals c.CustomerId
                                      where a.Status != (int)StatusEnum.Deleted
                                      && c.ParentCustomerId == null && c.IsSubCustomer == false
                                      orderby c.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString(),
                                      }).Distinct().ToList();


                if (ListOfCustomer == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCustomer;
                    response.Message = "CustomersList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllCustomersList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomersList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public List<SelectListItem> GetSubCustomersByParent(long parentCustomerId)
        {
            try
            {
                var subCustomers = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                          && c.IsSubCustomer == true
                                          && c.ParentCustomerId == parentCustomerId
                                    orderby c.CustomerName
                                    select new SelectListItem
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
                                    }).ToList();

                return subCustomers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetSubCustomersByParent - {ex}");
                return new List<SelectListItem>();
            }
        }

        public ApiResponseModel GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.LeaseLocation
                                        join u in db.Users on a.CreatedBy equals u.ID
                                        where a.Status != (int)StatusEnum.Deleted
                                        orderby u.FirstName + ' ' + u.LastName ascending
                                        select new SelectListItem()
                                        {
                                            Text = u.FirstName + ' ' + u.LastName,
                                            Value = u.ID.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllJTOrderBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from u in db.LeaseLocation
                                        where u.Status == (int)StatusEnum.Active && u.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                        select new SelectListItem()
                                        {
                                            Text = u.AFENumber,
                                            Value = u.LeaseLocationId.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllJTAFE - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfLeaselocations = (from a in db.LeaseLocation
                                            where a.Status != (int)StatusEnum.Deleted
                                            orderby a.LeaseLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = a.LeaseLocationName,
                                                Value = a.LeaseLocationId.ToString(),
                                            }).Distinct().ToList();

                if (ListOfLeaselocations == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfLeaselocations;
                    response.Message = "LeaseLocsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo GetAllLeaseLocsList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"LeaseLocsList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ImportExcelSave(List<LeaseLocationViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable LeaseModelListdt = _commonRepo.ToDataTable(request.Select(p => new
                {
                    p.LeaseLocationName,
                    p.CustomerName,
                    p.Address,
                    p.State,
                    p.City,
                    p.ZipCode,
                    p.AFENumber
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<LeaseLocationViewModel> model = new List<LeaseLocationViewModel>();
                db.LoadStoredProc("dbo.SP_ImportLeaseLocation", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@LeaseLocationListData", LeaseModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<LeaseLocationViewModel>().ToList();
                   });
                response.Data = model;
                response.Message = $"Lease Location {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"LeaseLocationRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"LeaseLocationRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetBranchLocation(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfBranch = new List<SelectListItem>();
                listOfBranch = (from blm in db.BranchLocationCustomerMapping
                                join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                orderby bl.BranchLocationName
                                where blm.CustomerId == customerId && bl.Status == (int)StatusEnum.Active
                                select new SelectListItem
                                {
                                    Text = bl.BranchLocationName,
                                    Value = blm.BranchId.ToString(),
                                }).ToList();
                if (listOfBranch == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfBranch;
                    response.Message = "FillBranch Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketTaxMasterRepo GetBranchLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetBranchLocation failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }
    }
}
