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
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IUnitOfMeasureRepo
    {
        ApiResponseModel GetAllUnitOfMeasure(SearchRequestModel searchRequest);

        ApiResponseModel GetUnitOfMeasure(Guid unitOfMeasureId);

        ApiResponseModel SaveUnitOfMeasure(UnitOfMeasureMasterViewModel request);

        ApiResponseModel DeleteUnitOfMeasure(Guid unitOfMeasureId);

        UnitOfMeasureMasterViewModel Add();

        ApiResponseModel FillUnitOfMeasure(Guid baseunitOfMeasureId);

        ApiResponseModel GetUOMDetails(Guid unitOfMeasureId);
    }

    public class UnitOfMeasureRepo : IUnitOfMeasureRepo
    {
        private readonly ILogger<UnitOfMeasureRepo> _logger;
        public RogueDbContext db;

        public UnitOfMeasureRepo(ILogger<UnitOfMeasureRepo> logger, RogueDbContext _db)
        {
            _logger = logger;
            db = _db;
        }

        public ApiResponseModel GetAllUnitOfMeasure(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                UnitOfMeasureMasterViewModelData unitOfMeasureMasterViewModelData = new UnitOfMeasureMasterViewModelData();
                IQueryable<UnitOfMeasureMasterViewModel> unitOfMeasureMasterViewModel = (from uom in db.UnitOfMeasureMaster
                                                    join mt in db.UnitOfMeasureTypeMaster on uom.MeasureTypeId equals mt.MeasureTypeId
                                                    join buom in db.BaseUnitOfMeasureMaster on uom.BaseUnitOfMeasureId equals buom.BaseUnitOfMeasureId
                                                    where uom.Status != (int)StatusEnum.Deleted
                                                    orderby mt.MeasureTypeName,buom.BaseUnitName
                                                    select new UnitOfMeasureMasterViewModel()
                                                    {
                                                        UnitOfMeasureId = uom.UnitOfMeasureId,
                                                        UnitOfMeasureName = uom.UnitOfMeasureName,
                                                        BaseUnitOfMeasureId = uom.BaseUnitOfMeasureId,
                                                        BaseUnitOfMeasureName = buom.BaseUnitName,
                                                        MeasureTypeId = uom.MeasureTypeId,
                                                        MeasureTypeName = mt.MeasureTypeName,
                                                        CreatedBy = uom.CreatedBy,
                                                        CreatedDate = uom.CreatedDate,
                                                        UpdatedBy = uom.UpdatedBy,
                                                        UpdatedDate = uom.UpdatedDate,
                                                        Status = uom.Status
                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    unitOfMeasureMasterViewModel = unitOfMeasureMasterViewModel.Where(e => e.MeasureTypeName.ToLower().Contains(searchTextLower) ||
                                                                                        e.BaseUnitOfMeasureName.ToLower().Contains(searchTextLower) ||
                                                                                        e.UnitOfMeasureName.ToLower().Contains(searchTextLower)
                                                                                        );
                }
                unitOfMeasureMasterViewModelData.Total = unitOfMeasureMasterViewModel.Count();
                unitOfMeasureMasterViewModel = unitOfMeasureMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                unitOfMeasureMasterViewModel = unitOfMeasureMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                unitOfMeasureMasterViewModel = unitOfMeasureMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                unitOfMeasureMasterViewModelData.Data = unitOfMeasureMasterViewModel.OrderBy(p => p.MeasureTypeName).ThenBy(p => p.BaseUnitOfMeasureName).ToList();
                response.Data = unitOfMeasureMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo GetAllBaseUnitOfMeasure - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetUnitOfMeasure(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UnitOfMeasureMasterViewModel unitOfMeasureViewModel = (from uom in db.UnitOfMeasureMaster
                                                                       where uom.Status != (int)StatusEnum.Deleted
                                                                       && uom.UnitOfMeasureId == unitOfMeasureId
                                                                       select new UnitOfMeasureMasterViewModel()
                                                                       {
                                                                           UnitOfMeasureId = uom.UnitOfMeasureId,
                                                                           BaseUnitOfMeasureId = uom.BaseUnitOfMeasureId,
                                                                           MeasureTypeId = uom.MeasureTypeId,
                                                                           UnitOfMeasureName = uom.UnitOfMeasureName,
                                                                           CreatedBy = uom.CreatedBy,
                                                                           CreatedDate = uom.CreatedDate,
                                                                           UpdatedBy = uom.UpdatedBy,
                                                                           UpdatedDate = uom.UpdatedDate,
                                                                           Status = uom.Status
                                                                       }).FirstOrDefault();
                if (unitOfMeasureViewModel != null)
                {
                    unitOfMeasureViewModel.ListOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                                                where atm.Status == (int)StatusEnum.Active
                                                                orderby atm.MeasureTypeName
                                                                select new SelectListItem()
                                                                {
                                                                    Text = atm.MeasureTypeName,
                                                                    Value = atm.MeasureTypeId.ToString(),
                                                                }).ToList();
                    unitOfMeasureViewModel.ListOfBaseUnitOfMeasure = (from buom in db.BaseUnitOfMeasureMaster
                                                                      where buom.Status == (int)StatusEnum.Active
                                                                      && buom.MeasureTypeId == unitOfMeasureViewModel.MeasureTypeId
                                                                      orderby buom.BaseUnitName
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = buom.BaseUnitName,
                                                                          Value = buom.BaseUnitOfMeasureId.ToString(),
                                                                      }).ToList();
                    response.Data = unitOfMeasureViewModel;
                    response.Message = "Get Unit Of Measure Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo GetBaseUnitOfMeasure - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Unit Of Measure failed.";
            }
            return response;
        }

        public ApiResponseModel SaveUnitOfMeasure(UnitOfMeasureMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.UnitOfMeasureId != Guid.Empty)
                    Isdup = db.UnitOfMeasureMaster.Any(p => p.UnitOfMeasureName == request.UnitOfMeasureName && p.MeasureTypeId == request.MeasureTypeId && p.BaseUnitOfMeasureId == request.BaseUnitOfMeasureId && p.UnitOfMeasureId != request.UnitOfMeasureId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.UnitOfMeasureMaster.Any(p => p.UnitOfMeasureName == request.UnitOfMeasureName && p.MeasureTypeId == request.MeasureTypeId && p.BaseUnitOfMeasureId == request.BaseUnitOfMeasureId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Record {CommonString.AlreadyExist}";
                    return response;
                }
                UnitOfMeasureMaster unitOfMeasureMaster;
                if (request.UnitOfMeasureId != Guid.Empty)//Update
                {
                    unitOfMeasureMaster = db.UnitOfMeasureMaster.FirstOrDefault(p => p.UnitOfMeasureId == request.UnitOfMeasureId);
                    unitOfMeasureMaster.UpdatedBy = request.UpdatedBy;
                    unitOfMeasureMaster.UpdatedDate = DateTime.UtcNow;
                    db.Entry(unitOfMeasureMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    unitOfMeasureMaster = new UnitOfMeasureMaster
                    {
                        UnitOfMeasureId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        Status = (int)StatusEnum.Active
                    };
                    db.UnitOfMeasureMaster.Add(unitOfMeasureMaster);
                }
                unitOfMeasureMaster.MeasureTypeId = request.MeasureTypeId;
                unitOfMeasureMaster.BaseUnitOfMeasureId = request.BaseUnitOfMeasureId;
                unitOfMeasureMaster.UnitOfMeasureName = request.UnitOfMeasureName;
                db.SaveChanges();
                response.Message = $"Unit Of Measure { CommonString.SaveMsg}";
                response.Data = unitOfMeasureMaster.BaseUnitOfMeasureId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo SaveUnitOfMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit Of Measure {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteUnitOfMeasure(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                //RP OLD usedCount = db.UOMforCustomerAndVendor.Count(p => p.Status != (int)StatusEnum.Deleted && p.UnitOfMeasureId == unitOfMeasureId);
                if (usedCount > 0)
                    message = "UOM for Customer & Vendor";
                //else if (usedCount <= 0)
                //{
                //    usedCount = (from pci in db.ItemPriceCostInfo
                //                 join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                //                 where ic.Status != (int)StatusEnum.Deleted
                //                 select pci.UnitOfMeasureId).Count(p => p == unitOfMeasureId);
                //    message = "Item Price Cost Info";
                //}
                //else if (usedCount <= 0)
                //{   
                //    usedCount = (from pci in db.ItemUnitExpenseMapping join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId 
                //                 where ic.Status != (int)StatusEnum.Deleted select pci.UnitOfMeasureId).Count(p => p == unitOfMeasureId);
                //    message = "ItemCode Expense Unit";
                //}
                //else if (usedCount <= 0)
                //{
                //    usedCount = (from iim in db.ItemUnitIncomeMapping
                //                 join ic in db.ItemCode on iim.ItemCodeId equals ic.ItemCodeId
                //                 where ic.Status != (int)StatusEnum.Deleted
                //                 select iim.UnitOfMeasureId).Count(p => p == unitOfMeasureId);
                //    message = "ItemCode Income Unit";
                //}
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Unit Of Measure because it is already used in {message}.";
                    return response;
                }
                UnitOfMeasureMaster baseUnitOfMeasureMaster = db.UnitOfMeasureMaster.FirstOrDefault(p => p.UnitOfMeasureId == unitOfMeasureId);
                if (baseUnitOfMeasureMaster != null)
                {
                    baseUnitOfMeasureMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(baseUnitOfMeasureMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Unit Of Measure {CommonString.DeleteMsg}";
                    response.Data = baseUnitOfMeasureMaster.UnitOfMeasureId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo DeleteUnitOfMeasure - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Unit Of Measure {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public UnitOfMeasureMasterViewModel Add()
        {
            try
            {
                UnitOfMeasureMasterViewModel unitOfMeasureMasterViewModel = new UnitOfMeasureMasterViewModel
                {
                    ListOfMeasureType = (from atm in db.UnitOfMeasureTypeMaster
                                         where atm.Status == (int)StatusEnum.Active
                                         orderby atm.MeasureTypeName
                                         select new SelectListItem()
                                         {
                                             Text = atm.MeasureTypeName,
                                             Value = atm.MeasureTypeId.ToString(),
                                         }).ToList()
                };
                return unitOfMeasureMasterViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel FillUnitOfMeasure(Guid baseunitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfUnitOfMeasureName = new List<SelectListItem>();
                listOfUnitOfMeasureName = (from p in db.UnitOfMeasureMaster
                                           where p.Status == (int)StatusEnum.Active
                                           && p.BaseUnitOfMeasureId == baseunitOfMeasureId
                                           orderby p.UnitOfMeasureName
                                           select new SelectListItem()
                                           {
                                               Text = p.UnitOfMeasureName,
                                               Value = p.UnitOfMeasureId.ToString(),
                                           }).ToList();
                if (listOfUnitOfMeasureName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfUnitOfMeasureName;
                    response.Message = "FillUnitOfMeasure Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo FillUnitOfMeasure - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillUnitOfMeasure failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel GetUOMDetails(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UOMDetailsByUnitOfMeasureId uOMDetailsByUnitOfMeasureId = (from uomm in db.UnitOfMeasureMaster
                                                                           join bum in db.BaseUnitOfMeasureMaster on uomm.BaseUnitOfMeasureId equals bum.BaseUnitOfMeasureId
                                                                           join mtm in db.UnitOfMeasureTypeMaster on uomm.MeasureTypeId equals mtm.MeasureTypeId
                                                                           where uomm.UnitOfMeasureId == unitOfMeasureId
                                                                           select new UOMDetailsByUnitOfMeasureId
                                                                           {
                                                                               UnitOfMeasureId = uomm.UnitOfMeasureId,
                                                                               BaseUnitOfMeasureId = uomm.BaseUnitOfMeasureId,
                                                                               BaseUnitName = bum.BaseUnitName,
                                                                               MeasureTypeId = uomm.MeasureTypeId,
                                                                               MeasureTypeName = mtm.MeasureTypeName
                                                                           }).FirstOrDefault();
                if (uOMDetailsByUnitOfMeasureId != null)
                {
                    response.Message = CommonString.Success;
                    response.Data = uOMDetailsByUnitOfMeasureId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureRepo GetUOMDetails - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetUOMDetails failed.";
            }
            return response;
        }
    }
}
