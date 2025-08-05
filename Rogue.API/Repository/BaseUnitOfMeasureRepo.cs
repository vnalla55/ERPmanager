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
    public interface IBaseUnitOfMeasureRepo
    {
        /// <summary>
        /// Get all base unit of measure from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBaseUnitOfMeasure(SearchRequestModel searchRequest);

        /// <summary>
        /// Get base unit of measure by perticular base unit of measure id from database.
        /// </summary>
        /// <param name="baseUnitOfMeasureId">The BaseUnitOfMeasureMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBaseUnitOfMeasure(Guid baseUnitOfMeasureId);

        /// <summary>
        /// Insert or update base unit of measure in database.
        /// </summary>
        /// <param name="request"><see cref="BaseUnitOfMeasureViewModel"/>The BaseUnitOfMeasureViewModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveBaseUnitOfMeasure(BaseUnitOfMeasureViewModel request);

        /// <summary>
        /// Delete base unit of measure by perticular base unit of measure id from database.
        /// </summary>
        /// <param name="baseUnitOfMeasureId">The BaseUnitOfMeasureMaster identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBaseUnitOfMeasure(Guid baseUnitOfMeasureId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="BaseUnitOfMeasureViewModel"/> object.
        /// </returns>
        BaseUnitOfMeasureViewModel AddBaseUnitOfMeasure();

        /// <summary>
        /// Fill dropdown of base unit of measure based on measure type id.
        /// </summary>
        /// <param name="measureTypeId">The MeasureTypeId identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillBaseUnitOfMeasure(Guid measureTypeId);

        /// <summary>
        /// This is use for grid column baseunitname dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BaseUnitNameFilter();

        /// <summary>
        /// This is use for grid column measuretypename dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel MeasureTypeNameFilter();
    }

    public class BaseUnitOfMeasureRepo : IBaseUnitOfMeasureRepo
    {
        private readonly ILogger<BaseUnitOfMeasureRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BaseUnitOfMeasureRepo(ILogger<BaseUnitOfMeasureRepo> logger, RogueDbContext _db,TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllBaseUnitOfMeasure(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                BaseUnitOfMeasureViewModelData baseUnitOfMeasureViewModelData = new BaseUnitOfMeasureViewModelData();
                IQueryable<BaseUnitOfMeasureViewModel> baseUnitOfMeasureViewModel = (from bum in db.BaseUnitOfMeasureMaster
                                                                                     join mt in db.UnitOfMeasureTypeMaster on bum.MeasureTypeId equals mt.MeasureTypeId
                                                                                     where bum.Status != (int)StatusEnum.Deleted
                                                                                     orderby mt.MeasureTypeName
                                                                                     select new BaseUnitOfMeasureViewModel()
                                                                                     {
                                                                                         BaseUnitOfMeasureId = bum.BaseUnitOfMeasureId,
                                                                                         MeasureTypeId = bum.MeasureTypeId,
                                                                                         BaseUnitName = bum.BaseUnitName,
                                                                                         MeasureTypeName = mt.MeasureTypeName,
                                                                                         CreatedBy = bum.CreatedBy,
                                                                                         CreatedDate = bum.CreatedDate,
                                                                                         UpdatedBy = bum.UpdatedBy,
                                                                                         UpdatedDate = bum.UpdatedDate,
                                                                                         Status = bum.Status,
                                                                                         IsSystemRecord = bum.IsSystemRecord
                                                                                     });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    baseUnitOfMeasureViewModel = baseUnitOfMeasureViewModel.Where(e => e.MeasureTypeName.ToLower().Contains(searchTextLower) ||
                                                       e.BaseUnitName.ToLower().Contains(searchTextLower));
                }
                baseUnitOfMeasureViewModel = baseUnitOfMeasureViewModel.ApplyFiltering(searchRequest.request.Filters);
                baseUnitOfMeasureViewModelData.Total = baseUnitOfMeasureViewModel.Count();
                baseUnitOfMeasureViewModel = baseUnitOfMeasureViewModel.ApplySorting(searchRequest.request.Sorts);
                baseUnitOfMeasureViewModel = baseUnitOfMeasureViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                baseUnitOfMeasureViewModelData.Data = baseUnitOfMeasureViewModel.ToList();
                response.Data = baseUnitOfMeasureViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasureRepo GetAllBaseUnitOfMeasure - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetBaseUnitOfMeasure(Guid baseUnitOfMeasureId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BaseUnitOfMeasureViewModel baseUnitOfMeasureViewModel = (from bum in db.BaseUnitOfMeasureMaster
                                                                         where bum.Status != (int)StatusEnum.Deleted
                                                                         && bum.BaseUnitOfMeasureId == baseUnitOfMeasureId
                                                                         select new BaseUnitOfMeasureViewModel()
                                                                         {
                                                                             BaseUnitOfMeasureId = bum.BaseUnitOfMeasureId,
                                                                             MeasureTypeId = bum.MeasureTypeId,
                                                                             BaseUnitName = bum.BaseUnitName,
                                                                             CreatedBy = bum.CreatedBy,
                                                                             CreatedDate = bum.CreatedDate,
                                                                             UpdatedBy = bum.UpdatedBy,
                                                                             UpdatedDate = bum.UpdatedDate,
                                                                             Status = bum.Status,
                                                                             IsSystemRecord = bum.IsSystemRecord
                                                                         }).FirstOrDefault();
                if (baseUnitOfMeasureViewModel != null)
                {
                    baseUnitOfMeasureViewModel.ListOfUnitOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                                                          where atm.Status == (int)StatusEnum.Active
                                                                          orderby atm.MeasureTypeName
                                                                          select new SelectListItem()
                                                                          {
                                                                              Text = atm.MeasureTypeName,
                                                                              Value = atm.MeasureTypeId.ToString(),
                                                                          }).ToList();
                    response.Data = baseUnitOfMeasureViewModel;
                    response.Message = "Get Base Unit Of Measure Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasureRepo GetBaseUnitOfMeasure - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Base Unit Of Measure failed.";
            }
            return response;
        }

        public ApiResponseModel SaveBaseUnitOfMeasure(BaseUnitOfMeasureViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.BaseUnitOfMeasureId != Guid.Empty)
                    Isdup = db.BaseUnitOfMeasureMaster.Any(p => p.BaseUnitName == request.BaseUnitName && p.MeasureTypeId == request.MeasureTypeId && p.BaseUnitOfMeasureId != request.BaseUnitOfMeasureId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.BaseUnitOfMeasureMaster.Any(p => p.BaseUnitName == request.BaseUnitName && p.MeasureTypeId == request.MeasureTypeId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                BaseUnitOfMeasureMaster baseUnitOfMeasureMaster;
                if (request.BaseUnitOfMeasureId != Guid.Empty)//Update
                {
                    baseUnitOfMeasureMaster = db.BaseUnitOfMeasureMaster.FirstOrDefault(p => p.BaseUnitOfMeasureId == request.BaseUnitOfMeasureId);
                    baseUnitOfMeasureMaster.UpdatedBy = request.UpdatedBy;
                    baseUnitOfMeasureMaster.UpdatedDate = DateTime.UtcNow;
                    db.Entry(baseUnitOfMeasureMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    baseUnitOfMeasureMaster = new BaseUnitOfMeasureMaster
                    {
                        MeasureTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        Status = (int)StatusEnum.Active
                    };
                    db.BaseUnitOfMeasureMaster.Add(baseUnitOfMeasureMaster);
                }
                baseUnitOfMeasureMaster.BaseUnitName = request.BaseUnitName;
                baseUnitOfMeasureMaster.MeasureTypeId = request.MeasureTypeId;
                baseUnitOfMeasureMaster.IsSystemRecord = request.IsSystemRecord;
                db.SaveChanges();
                response.Message = $"Base Unit Of Measure { CommonString.SaveMsg}";
                response.Data = baseUnitOfMeasureMaster.BaseUnitOfMeasureId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo SaveBaseUnitOfMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Base Unit Of Measure {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteBaseUnitOfMeasure(Guid baseUnitOfMeasureId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.UOMforCustomerAndVendor.Count(p => p.Status != (int)StatusEnum.Deleted && p.BaseUnitOfMeasureId == baseUnitOfMeasureId);
                if (usedCount > 0)
                    message = "Unit Of Measure Customer And Vendor";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Base Unit Of Measure because it is already used in {message}.";
                    return response;
                }
                BaseUnitOfMeasureMaster baseUnitOfMeasureMaster = db.BaseUnitOfMeasureMaster.FirstOrDefault(p => p.BaseUnitOfMeasureId == baseUnitOfMeasureId);
                if (baseUnitOfMeasureMaster != null)
                {
                    baseUnitOfMeasureMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(baseUnitOfMeasureMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Base Unit Of Measure {CommonString.DeleteMsg}";
                    response.Data = baseUnitOfMeasureMaster.MeasureTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo DeleteBaseUnitOfMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Base Unit Of Measure {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public BaseUnitOfMeasureViewModel AddBaseUnitOfMeasure()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                BaseUnitOfMeasureViewModel baseUnitOfMeasureViewModel = new BaseUnitOfMeasureViewModel
                {
                    ListOfUnitOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                               where atm.Status == (int)StatusEnum.Active
                                               orderby atm.MeasureTypeName
                                               select new SelectListItem()
                                               {
                                                   Text = atm.MeasureTypeName,
                                                   Value = atm.MeasureTypeId.ToString(),
                                               }).ToList()
                };
                return baseUnitOfMeasureViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureTypeRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel FillBaseUnitOfMeasure(Guid measureTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfBaseUnitName = new List<SelectListItem>();
                listOfBaseUnitName = (from p in db.BaseUnitOfMeasureMaster
                                      where p.Status == (int)StatusEnum.Active && p.MeasureTypeId == measureTypeId
                                      orderby p.BaseUnitName
                                      select new SelectListItem()
                                      {
                                          Text = p.BaseUnitName,
                                          Value = p.BaseUnitOfMeasureId.ToString(),
                                      }).ToList();
                if (listOfBaseUnitName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfBaseUnitName;
                    response.Message = "FillBaseUnitOfMeasure Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasureRepo FillBaseUnitOfMeasure - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillBaseUnitOfMeasure failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel BaseUnitNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from bum in db.BaseUnitOfMeasureMaster
                                    where bum.Status != (int)StatusEnum.Deleted
                                    orderby bum.BaseUnitName
                                    select new SelectListItem()
                                    {
                                        Text = bum.BaseUnitName,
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
                    response.Message = " BaseUnitNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasureRepo BaseUnitNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"BaseUnitNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel MeasureTypeNameFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from bum in db.BaseUnitOfMeasureMaster
                                    join mt in db.UnitOfMeasureTypeMaster on bum.MeasureTypeId equals mt.MeasureTypeId
                                    where bum.Status != (int)StatusEnum.Deleted
                                    orderby mt.MeasureTypeName
                                    select new SelectListItem()
                                    {
                                        Text = mt.MeasureTypeName,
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
                    response.Message = " MeasureTypeNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BaseUnitOfMeasureRepo MeasureTypeNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"MeasureTypeNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
