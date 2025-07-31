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
    public interface IHolidayRepo
    {
        /// <summary>
        /// Get all holiday from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllHolidays(SearchRequestModel searchRequest);

        /// <summary>
        /// Insert or update holiday in database.
        /// </summary>
        /// <param name="request"><see cref="HolidayMasterViewModel"/>The Holiday model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveHoliday(HolidayMasterViewModel request);

        /// <summary>
        /// Get holiday by perticular holiday id from database.
        /// </summary>
        /// <param name="Id">The holiday identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetHoliday(long Id);

        /// <summary>
        /// Delete holiday by perticular holiday id from database.
        /// </summary>
        /// <param name="Id">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteHoliday(long Id);

        /// <summary>
        /// Import holidays list  from excel.
        /// </summary>
        /// <param name="request"><see cref="HolidayMasterViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ImportExcelSave(List<HolidayMasterViewModel> request);

        /// <summary>
        /// This is use for grid column holiday name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetHolidayNameFilter();
    }
    public class HolidayRepo : IHolidayRepo
    {
        private readonly ILogger<HolidayRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public HolidayRepo(ILogger<HolidayRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllHolidays(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                HolidayMasterViewModelData holidayMasterViewModelData = new HolidayMasterViewModelData();
                IQueryable<HolidayMasterViewModel> holidayMasterViewModel = (from hm in db.HolidayMaster
                                                                             where hm.Status != (int)StatusEnum.Deleted
                                                                             orderby hm.Name
                                                                             select new HolidayMasterViewModel()
                                                                             {
                                                                                 Name = hm.Name,
                                                                                 Id = hm.Id,
                                                                                 Status = hm.Status,
                                                                                 Date = hm.Date
                                                                             });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    holidayMasterViewModel = holidayMasterViewModel.Where(e => e.Name.ToLower().Contains(searchTextLower));
                }
                holidayMasterViewModel = holidayMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                holidayMasterViewModelData.Total = holidayMasterViewModel.Count();
                holidayMasterViewModel = holidayMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                holidayMasterViewModel = holidayMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                holidayMasterViewModelData.Data = holidayMasterViewModel.ToList();
                response.Data = holidayMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo GetAllHolidays - {ex }");
                return null;
            }
        }

        public ApiResponseModel SaveHoliday(HolidayMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;
                if (request.Id != 0)
                    IsDuplicate = db.HolidayMaster.Any(p => p.Name == request.Name && p.Date == request.Date && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    IsDuplicate = db.HolidayMaster.Any(p => p.Name == request.Name && p.Date == request.Date && p.Status != (int)StatusEnum.Deleted);
                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Holiday Name {CommonString.AlreadyExist}";
                    return response;
                }
                HolidayMaster holidayMaster;
                if (request.Id != 0)//Update
                {
                    holidayMaster = db.HolidayMaster.FirstOrDefault(p => p.Id == request.Id);
                    db.Entry(holidayMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    holidayMaster = new HolidayMaster
                    {
                        Status = (int)StatusEnum.Active,
                    };
                    db.HolidayMaster.Add(holidayMaster);
                }
                holidayMaster.Name = request.Name;
                holidayMaster.Date = request.Date;
                db.SaveChanges();

                response.Message = $"Holiday {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo SaveHoliday - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Holiday {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ImportExcelSave(List<HolidayMasterViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var item in request)
                {
                    bool IsDuplicate = false;
                    if (item.Id != 0)
                        IsDuplicate = db.HolidayMaster.Any(p => p.Name == item.Name && p.Date == item.Date && p.Id != item.Id && p.Status != (int)StatusEnum.Deleted);
                    else
                        IsDuplicate = db.HolidayMaster.Any(p => p.Name == item.Name && p.Date == item.Date && p.Status != (int)StatusEnum.Deleted);
                    if (IsDuplicate == false)
                    {
                        HolidayMaster holidayMaster;

                        holidayMaster = new HolidayMaster
                        {
                            Status = (int)StatusEnum.Active,
                        };
                        db.HolidayMaster.Add(holidayMaster);

                        holidayMaster.Name = item.Name;
                        holidayMaster.Date = item.Date;
                        db.SaveChanges();
                    }

                }
                response.Message = $"Holiday {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo ImportExcelSave - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Holiday {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetHoliday(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                HolidayMasterViewModel holidayMasterViewModel = (from hm in db.HolidayMaster
                                                                 where hm.Status != (int)StatusEnum.Deleted
                                                                 && hm.Id == Id
                                                                 select new HolidayMasterViewModel()
                                                                 {
                                                                     Status = hm.Status,
                                                                     Id = hm.Id,
                                                                     Name = hm.Name,
                                                                     Date = hm.Date
                                                                 }).FirstOrDefault();
                if (holidayMasterViewModel != null)
                {
                    response.Data = holidayMasterViewModel;
                    response.Message = "GetHoliday Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo GetHoliday - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Holiday failed.";
            }
            return response;
        }

        public ApiResponseModel DeleteHoliday(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                HolidayMaster holidayMaster = db.HolidayMaster.FirstOrDefault(p => p.Id == Id);
                if (holidayMaster != null)
                {
                    holidayMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(holidayMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Holiday {CommonString.DeleteMsg}";
                    response.Data = holidayMaster.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo DeleteHoliday - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Holiday {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel GetHolidayNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfHoliday = (from usr in db.HolidayMaster
                                                      where usr.Status != (int)StatusEnum.Deleted
                                                      orderby usr.Name ascending
                                                      select new SelectListItem()
                                                      {
                                                          Text = usr.Name,
                                                      }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfHoliday == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfHoliday;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"HolidayRepo GetHolidayNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetHolidayNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
