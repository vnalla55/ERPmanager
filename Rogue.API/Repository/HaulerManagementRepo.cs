using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IHaulerManagementRepo
    {
        /// <summary>
        /// Get all hauler from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllHauler(SearchRequestModel searchRequest);

        /// <summary>
        /// Get hauler by perticular hauler id from database.
        /// </summary>
        /// <param name="haulerId">The Hauler identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetHauler(string haulerId);

        /// <summary>
        /// Insert or update hauler in database.
        /// </summary>
        /// <param name="request"><see cref="HaulerViewModel"/>The Hauler model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveHauler(HaulerViewModel request);

        /// <summary>
        /// Delete hauler by perticular hauler id from database.
        /// </summary>
        /// <param name="haulerId">The Hauler identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteHauler(string haulerId);
        ApiResponseModel AllDeleteHauler(List<Guid> ids);

        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="HaulerName">The Hauler Name identifier.</param>
        /// <param name="haulerId">The Hauler identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateHauler(string HaulerName, Guid haulerId);
    }
    public class HaulerManagementRepo : IHaulerManagementRepo
    {
        private readonly ILogger<HaulerManagementRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private IWebHostEnvironment _hostEnvironment;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public HaulerManagementRepo(ILogger<HaulerManagementRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllHauler(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                HaulerViewModelData haulerManagementViewModelData = new HaulerViewModelData();
                IQueryable<HaulerViewModel> haulerManagementViewModels = (from a in db.Hauler
                                                                          where a.Status != (int)StatusEnum.Deleted
                                                                          orderby a.CreatedDate descending
                                                                          select new HaulerViewModel()
                                                                          {
                                                                              Id = a.Id,
                                                                              VendorId = a.VendorId,
                                                                              HaulerName = a.HaulerName,
                                                                              CreatedBy = a.CreatedBy,
                                                                              CreatedDate = a.CreatedDate,
                                                                              UpdatedBy = a.UpdatedBy,
                                                                              UpdatedDate = a.UpdatedDate,
                                                                              Status = a.Status
                                                                          }).OrderBy(s=>s.HaulerName);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    haulerManagementViewModels = haulerManagementViewModels.Where(e => e.HaulerName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                haulerManagementViewModels = haulerManagementViewModels.ApplyFiltering(searchRequest.request.Filters);
                haulerManagementViewModelData.Total = haulerManagementViewModels.Count();
                haulerManagementViewModels = haulerManagementViewModels.ApplySorting(searchRequest.request.Sorts);
                haulerManagementViewModels = haulerManagementViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                haulerManagementViewModelData.Data = haulerManagementViewModels.ToList();
                response.Data = haulerManagementViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo GetAllHauler - {ex }");
                return null;
            }
        }
        public ApiResponseModel GetHauler(string haulerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                HaulerViewModel haulerManagementViewModel = (from a in db.Hauler
                                                             where a.Status != (int)StatusEnum.Deleted
                                                             && a.Id.ToString() == haulerId
                                                             select new HaulerViewModel()
                                                             {
                                                                 Id = a.Id,
                                                                 VendorId = a.VendorId,
                                                                 HaulerName = a.HaulerName,
                                                                 CreatedBy = a.CreatedBy,
                                                                 CreatedDate = a.CreatedDate,
                                                                 UpdatedBy = a.UpdatedBy,
                                                                 UpdatedDate = a.UpdatedDate,
                                                                 Status = a.Status
                                                             }).FirstOrDefault();
                if (haulerManagementViewModel != null)
                {
                    response.Data = haulerManagementViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo GetHauler - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveHauler(HaulerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Hauler haulerManagement;
                if (request.Id != Guid.Empty)//Update
                {
                    haulerManagement = db.Hauler.FirstOrDefault(p => p.Id == request.Id);
                    haulerManagement.UpdatedBy = request.UpdatedBy;
                    haulerManagement.UpdatedDate = request.UpdatedDate;
                    haulerManagement.VendorId = request.VendorId;
                    if (request.VendorId > 0)
                    {
                        VendorMaster vendorMaster = db.VendorMaster.FirstOrDefault(p => p.Id == request.VendorId);
                        if (vendorMaster != null)
                        {
                            vendorMaster.VendorName = request.HaulerName;
                            vendorMaster.UpdatedBy = request.UpdatedBy;
                            vendorMaster.UpdatedDate = request.UpdatedDate;
                            db.Entry(vendorMaster).State = EntityState.Modified;
                        }
                    }

                    db.Entry(haulerManagement).State = EntityState.Modified;
                }
                else //Insert
                {
                    haulerManagement = new Hauler
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active,
                        VendorId = null
                    };


                    db.Hauler.Add(haulerManagement);
                }
                haulerManagement.HaulerName = request.HaulerName;
                db.SaveChanges();


                response.Message = $"Hauler {CommonString.SaveMsg}";
                response.Data = haulerManagement.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo SaveHauler - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Hauler {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteHauler(string haulerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.Id.ToString() == haulerId);
                if (haulerManagement != null)
                {

                    haulerManagement.Status = (int)StatusEnum.Deleted;
                    db.Entry(haulerManagement).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Hauler {CommonString.DeleteMsg}";
                    response.Data = haulerManagement.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo DeleteHauler - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel AllDeleteHauler(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var id in ids)
                {
                    string haulerId = id.ToString();

                    Hauler haulerManagement = db.Hauler.FirstOrDefault(p => p.Id.ToString() == haulerId);
                    if (haulerManagement != null)
                    {

                        haulerManagement.Status = (int)StatusEnum.Deleted;
                        db.Entry(haulerManagement).State = EntityState.Modified;
                        db.SaveChanges();
                      
                        response.Data = haulerManagement.Id;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Hauler {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo AllDeleteHauler - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateHauler(string HaulerName, Guid haulerId)
        {
            try
            {
                bool Isdup = false;
                if (haulerId != Guid.Empty)
                    Isdup = db.Hauler.Any(p => p.Id != haulerId && p.HaulerName == HaulerName && p.Status == (int)StatusEnum.Active);
                else
                    Isdup = db.Hauler.Any(p => p.HaulerName == HaulerName && p.Status == (int)StatusEnum.Active);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"HaulerManagementRepo IsDuplicateHauler - {ex }");
                return false;
            }
        }
    }
}
