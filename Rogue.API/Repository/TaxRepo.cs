using Microsoft.AspNetCore.Mvc.Rendering;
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
    public interface ITaxRepo
    {
        /// <summary>
        /// Get all tax from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllTax(SearchRequestModel searchRequest);

        /// <summary>
        /// Get tax by perticular tax id from database.
        /// </summary>
        /// <param name="taxId">The Tax identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTax(Guid taxId);

        /// <summary>
        /// Insert or update tax in database.
        /// </summary>
        /// <param name="request"><see cref="TaxViewModel"/>The Tax model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveTax(TaxMasterViewModel request);

        /// <summary>
        /// Delete tax by perticular tax id from database.
        /// </summary>
        /// <param name="taxId">The Tax identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteTax(Guid taxId);

        /// <summary>
        /// This is use for grid column tax name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel TaxNameFilter();
    }

    public class TaxRepo : ITaxRepo
    {
        private readonly ILogger<TaxRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public TaxRepo(ILogger<TaxRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllTax(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                TaxMasterViewModelData taxMasterViewModelData = new TaxMasterViewModelData();
                IQueryable<TaxMasterViewModel> taxMasterViewModel = (from mt in db.TaxMaster
                                                                     where mt.Status != (int)StatusEnum.Deleted
                                                                     orderby mt.TaxName
                                                                     select new TaxMasterViewModel()
                                                                     {
                                                                         TaxId = mt.TaxId,
                                                                         TaxName = mt.TaxName,
                                                                         CreatedBy = mt.CreatedBy,
                                                                         CreatedDate = mt.CreatedDate,
                                                                         UpdatedBy = mt.UpdatedBy,
                                                                         UpdatedDate = mt.UpdatedDate,
                                                                         Status = mt.Status
                                                                     });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    taxMasterViewModel = taxMasterViewModel.Where(e => e.TaxName.ToLower().Contains(searchTextLower));
                }
                taxMasterViewModel = taxMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                taxMasterViewModelData.Total = taxMasterViewModel.Count();
                taxMasterViewModel = taxMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                taxMasterViewModel = taxMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                taxMasterViewModelData.Data = taxMasterViewModel.ToList();
                response.Data = taxMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TaxRepo GetAllTax - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetTax(Guid taxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                TaxMasterViewModel taxMasterViewModel = (from mt in db.TaxMaster
                                                         where mt.Status != (int)StatusEnum.Deleted
                                                         && mt.TaxId == taxId
                                                         select new TaxMasterViewModel()
                                                         {
                                                             TaxId = mt.TaxId,
                                                             TaxName = mt.TaxName,
                                                             CreatedBy = mt.CreatedBy,
                                                             CreatedDate = mt.CreatedDate,
                                                             UpdatedBy = mt.UpdatedBy,
                                                             UpdatedDate = mt.UpdatedDate,
                                                             Status = mt.Status
                                                         }).FirstOrDefault();
                if (taxMasterViewModel != null)
                {
                    response.Data = taxMasterViewModel;
                    response.Message = "Get Unit Of Measure Type Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TaxRepo GetTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Tax failed.";
            }
            return response;
        }

        public ApiResponseModel SaveTax(TaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.TaxId != Guid.Empty)
                    Isdup = db.TaxMaster.Any(p => p.TaxName == request.TaxName && p.TaxId != request.TaxId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.TaxMaster.Any(p => p.TaxName == request.TaxName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Record {CommonString.AlreadyExist}";
                    return response;
                }
                TaxMaster taxMaster;
                if (request.TaxId != Guid.Empty)//Update
                {
                    taxMaster = db.TaxMaster.FirstOrDefault(p => p.TaxId == request.TaxId);
                    taxMaster.UpdatedBy = request.UpdatedBy;
                    taxMaster.UpdatedDate = DateTime.UtcNow;
                    db.Entry(taxMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    taxMaster = new TaxMaster
                    {
                        TaxId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        Status = (int)StatusEnum.Active
                    };
                    db.TaxMaster.Add(taxMaster);
                }
                taxMaster.TaxName = request.TaxName;
                db.SaveChanges();
                response.Message = $"Tax { CommonString.SaveMsg}";
                response.Data = taxMaster.TaxId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TaxRepo SaveTax - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Tax {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteTax(Guid taxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = (from itr in db.ItemTaxRatesDetail
                             join ic in db.ItemCode on itr.ItemCodeId equals ic.ItemCodeId
                             where ic.Status != (int)StatusEnum.Deleted
                             select itr.TaxId).Count(p => p == taxId);
                if (usedCount > 0)
                    message = "ItemCode's Tax Detail Tab";
                else if (usedCount <= 0)
                {
                    usedCount = db.PurchaseOrderTaxDetail.Count(p => p.TaxId == taxId);
                    message = "Purchase Order";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Tax because it is already used in {message}.";
                    return response;
                }
                TaxMaster taxMaster = db.TaxMaster.FirstOrDefault(p => p.TaxId == taxId);
                if (taxMaster != null)
                {
                    taxMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(taxMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Tax {CommonString.DeleteMsg}";
                    response.Data = taxMaster.TaxId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"TaxRepo DeleteTax - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Tax {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel TaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from mt in db.TaxMaster
                                    where mt.Status != (int)StatusEnum.Deleted
                                    orderby mt.TaxName
                                    select new SelectListItem()
                                    {
                                        Text = mt.TaxName,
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
                    response.Message = "TaxNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"TaxRepo TaxNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TaxNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
