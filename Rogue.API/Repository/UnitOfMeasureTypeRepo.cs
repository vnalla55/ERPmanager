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
    public interface IUnitOfMeasureTypeRepo
    {
        /// <summary>
        /// Get all unit of measure type from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllUnitOfMeasureType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get unit of measure type by perticular measure type id from database.
        /// </summary>
        /// <param name="measureTypeId">The UnitOfMeasureTypeMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitOfMeasureType(Guid measureTypeId);

        /// <summary>
        /// Insert or update unit of measure type in database.
        /// </summary>
        /// <param name="request"> <see cref="UnitOfMeasureTypeViewModel"/>The UnitOfMeasureType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveUnitOfMeasureType(UnitOfMeasureTypeViewModel request);

        /// <summary>
        /// Delete unit of measure type by perticular measure type id from database.
        /// </summary>
        /// <param name="measureTypeId">The UnitOfMeasureTypeMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteUnitOfMeasureType(Guid measureTypeId);

        /// <summary>
        /// This is use for grid column base measure type name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UnitOfMeasureTypeNameFilter();
    }

    public class UnitOfMeasureTypeRepo : IUnitOfMeasureTypeRepo
    {
        private readonly ILogger<UnitOfMeasureTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public UnitOfMeasureTypeRepo(ILogger<UnitOfMeasureTypeRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllUnitOfMeasureType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UnitOfMeasureTypeViewModelData unitOfMeasureTypeViewModelData = new UnitOfMeasureTypeViewModelData();
                IQueryable<UnitOfMeasureTypeViewModel> unitOfMeasureTypeViewModel = (from mt in db.UnitOfMeasureTypeMaster
                                                                                     where mt.Status != (int)StatusEnum.Deleted
                                                                                     orderby mt.MeasureTypeName
                                                                                     select new UnitOfMeasureTypeViewModel()
                                                                                     {
                                                                                         MeasureTypeId = mt.MeasureTypeId,
                                                                                         MeasureTypeName = mt.MeasureTypeName,
                                                                                         CreatedBy = mt.CreatedBy,
                                                                                         CreatedDate = mt.CreatedDate,
                                                                                         UpdatedBy = mt.UpdatedBy,
                                                                                         UpdatedDate = mt.UpdatedDate,
                                                                                         Status = mt.Status,
                                                                                         IsSystemRecord = mt.IsSystemRecord
                                                                                     });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    unitOfMeasureTypeViewModel = unitOfMeasureTypeViewModel.Where(e => e.MeasureTypeName.ToLower().Contains(searchTextLower));
                }
                unitOfMeasureTypeViewModel = unitOfMeasureTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                unitOfMeasureTypeViewModelData.Total = unitOfMeasureTypeViewModel.Count();
                unitOfMeasureTypeViewModel = unitOfMeasureTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                unitOfMeasureTypeViewModel = unitOfMeasureTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                unitOfMeasureTypeViewModelData.Data = unitOfMeasureTypeViewModel.ToList();
                response.Data = unitOfMeasureTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo GetAllUnitOfMeasureType - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetUnitOfMeasureType(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UnitOfMeasureTypeViewModel unitOfMeasureTypeViewModel = (from mt in db.UnitOfMeasureTypeMaster
                                                                         where mt.Status != (int)StatusEnum.Deleted
                                                                         && mt.MeasureTypeId == measureTypeId
                                                                         select new UnitOfMeasureTypeViewModel()
                                                                         {
                                                                             MeasureTypeId = mt.MeasureTypeId,
                                                                             MeasureTypeName = mt.MeasureTypeName,
                                                                             CreatedBy = mt.CreatedBy,
                                                                             CreatedDate = mt.CreatedDate,
                                                                             UpdatedBy = mt.UpdatedBy,
                                                                             UpdatedDate = mt.UpdatedDate,
                                                                             Status = mt.Status,
                                                                             IsSystemRecord = mt.IsSystemRecord
                                                                         }).FirstOrDefault();
                if (unitOfMeasureTypeViewModel != null)
                {
                    response.Data = unitOfMeasureTypeViewModel;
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
                _logger.LogError($"UnitOfMeasureTypeRepo GetUnitOfMeasureType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Unit Of Measure Type failed.";
            }
            return response;
        }

        public ApiResponseModel SaveUnitOfMeasureType(UnitOfMeasureTypeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.MeasureTypeId != Guid.Empty)
                    Isdup = db.UnitOfMeasureTypeMaster.Any(p => p.MeasureTypeName == request.MeasureTypeName && p.MeasureTypeId != request.MeasureTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.UnitOfMeasureTypeMaster.Any(p => p.MeasureTypeName == request.MeasureTypeName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Record {CommonString.AlreadyExist}";
                    return response;
                }
                UnitOfMeasureTypeMaster unitOfMeasureTypeMaster;
                if (request.MeasureTypeId != Guid.Empty)//Update
                {
                    unitOfMeasureTypeMaster = db.UnitOfMeasureTypeMaster.FirstOrDefault(p => p.MeasureTypeId == request.MeasureTypeId);
                    unitOfMeasureTypeMaster.UpdatedBy = request.UpdatedBy;
                    unitOfMeasureTypeMaster.UpdatedDate = DateTime.UtcNow;
                    db.Entry(unitOfMeasureTypeMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    unitOfMeasureTypeMaster = new UnitOfMeasureTypeMaster
                    {
                        MeasureTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        Status = (int)StatusEnum.Active
                    };
                    db.UnitOfMeasureTypeMaster.Add(unitOfMeasureTypeMaster);
                }
                unitOfMeasureTypeMaster.MeasureTypeName = request.MeasureTypeName;
                unitOfMeasureTypeMaster.IsSystemRecord = false;
                db.SaveChanges();
                response.Message = $"Unit Of Measure Type { CommonString.SaveMsg}";
                response.Data = unitOfMeasureTypeMaster.MeasureTypeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo SaveUnitOfMeasureType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit Of Measure Type {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteUnitOfMeasureType(Guid measureTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.BaseUnitOfMeasureMaster.Count(p => p.Status != (int)StatusEnum.Deleted && p.MeasureTypeId == measureTypeId);
                if (usedCount > 0)
                    message = "Base Unit Of Measure Master";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Unit Of Measure Type because it is already used in {message}.";
                    return response;
                }
                UnitOfMeasureTypeMaster unitOfMeasureTypeMaster = db.UnitOfMeasureTypeMaster.FirstOrDefault(p => p.MeasureTypeId == measureTypeId);
                if (unitOfMeasureTypeMaster != null)
                {
                    unitOfMeasureTypeMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(unitOfMeasureTypeMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Unit Of Measure Type {CommonString.DeleteMsg}";
                    response.Data = unitOfMeasureTypeMaster.MeasureTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo DeleteUnitOfMeasureType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit Of Measure Type {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel UnitOfMeasureTypeNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from umt in db.UnitOfMeasureTypeMaster
                                    where umt.Status != (int)StatusEnum.Deleted
                                    orderby umt.MeasureTypeName
                                    select new SelectListItem()
                                    {
                                        Text = umt.MeasureTypeName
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
                    response.Message = "UnitOfMeasureTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo UnitOfMeasureTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"UnitOfMeasureTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
