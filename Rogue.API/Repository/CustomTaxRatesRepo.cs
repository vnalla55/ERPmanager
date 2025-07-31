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
    public interface ICustomTaxRatesRepo
    {
        /// <summary>
        /// Get all custom tax rate from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomTaxRates(SearchRequestModel searchRequest);

        /// <summary>
        /// Get custom tax rate by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomTaxRates(Guid id);

        /// <summary>
        /// Insert or update custom tax rate in database.
        /// </summary>
        /// <param name="request"><see cref="CustomTaxRatesViewModel"/>The CustomTaxRate model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomTaxRates(CustomTaxRatesViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="CustomTaxRatesViewModel"/> object.
        /// </returns>
        CustomTaxRatesViewModel Add();

        /// <summary>
        /// Delete custom tax rate by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteCustomTaxRates(Guid id);

        /// <summary>
        /// Get all customer tax rate list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillCustomTaxRatesName();


        /// <summary>
        /// Get custom tax rate by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CustomTaxRates(Guid id);

        /// <summary>
        /// This is use for grid column state agency name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel StateAgencyNameFilter();

        /// <summary>
        /// This is use for grid column tax department name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel TaxDepartmentNameFilter();

        /// <summary>
        /// This is use for grid column custom tax name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel CustomTaxNameFilter();
    }

    public class CustomTaxRatesRepo : ICustomTaxRatesRepo
    {
        private readonly ILogger<CustomTaxRatesRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public CustomTaxRatesRepo(ILogger<CustomTaxRatesRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllCustomTaxRates(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                CustomTaxRatesViewModelData customTaxRatesViewModelData = new CustomTaxRatesViewModelData();
                IQueryable<CustomTaxRatesViewModel> customTaxRatesViewModel = (from dtm in db.CustomTaxRatesMaster
                                                                               join sam in db.StateAgencyMaster on dtm.StateAgencyId equals sam.StateAgencyId
                                                                               join sm in db.StateMaster on sam.StateId equals sm.StateId
                                                                               where dtm.Status != (int)StatusEnum.Deleted
                                                                               orderby dtm.CustomTaxName
                                                                               select new CustomTaxRatesViewModel()
                                                                               {
                                                                                   Id = dtm.Id,
                                                                                   CustomTaxName = dtm.CustomTaxName,
                                                                                   StateAgencyId = dtm.StateAgencyId,
                                                                                   StateAgencyName = sm.StateName,
                                                                                   TaxDepartmentName = sam.TaxDepartmentName,
                                                                                   TaxPercentage = dtm.TaxPercentage,
                                                                                   CreatedBy = dtm.CreatedBy,
                                                                                   CreatedDate = dtm.CreatedDate,
                                                                                   UpdatedBy = dtm.UpdatedBy,
                                                                                   UpdatedDate = dtm.UpdatedDate,
                                                                                   Status = dtm.Status
                                                                               });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    customTaxRatesViewModel = customTaxRatesViewModel.Where(e => e.CustomTaxName.ToLower().Contains(searchTextLower) ||
                                                        e.StateAgencyName.ToLower().Contains(searchTextLower) ||
                                                         e.TaxDepartmentName.ToLower().Contains(searchTextLower) ||
                                                         e.TaxPercentage.ToString().Contains(searchTextLower)
                                                        );
                }
                customTaxRatesViewModel = customTaxRatesViewModel.ApplyFiltering(searchRequest.request.Filters);
                customTaxRatesViewModelData.Total = customTaxRatesViewModel.Count();
                customTaxRatesViewModel = customTaxRatesViewModel.ApplySorting(searchRequest.request.Sorts);
                customTaxRatesViewModel = customTaxRatesViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                customTaxRatesViewModelData.Data = customTaxRatesViewModel.ToList();
                response.Data = customTaxRatesViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo GetAllAssetLocation - {ex.Message }");
                return null;
            }
        }

        public ApiResponseModel GetCustomTaxRates(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomTaxRatesViewModel customTaxRatesViewModel = (from al in db.CustomTaxRatesMaster
                                                                   where al.Status != (int)StatusEnum.Deleted
                                                                      && al.Id == id
                                                                   select new CustomTaxRatesViewModel()
                                                                   {
                                                                       Id = al.Id,
                                                                       CustomTaxName = al.CustomTaxName,
                                                                       StateAgencyId = al.StateAgencyId,
                                                                       TaxPercentage = al.TaxPercentage,
                                                                       CreatedBy = al.CreatedBy,
                                                                       CreatedDate = al.CreatedDate,
                                                                       UpdatedBy = al.UpdatedBy,
                                                                       UpdatedDate = al.UpdatedDate,
                                                                       Status = al.Status
                                                                   }).FirstOrDefault();
                if (customTaxRatesViewModel != null)
                {
                    customTaxRatesViewModel.ListOfStateAgency = (from ctrm in db.StateAgencyMaster
                                                                 join sm in db.StateMaster on ctrm.StateId equals sm.StateId
                                                                 where ctrm.Status == (int)StatusEnum.Active
                                                                 orderby ctrm.StateId
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = sm.StateName + '-' + ctrm.TaxDepartmentName,
                                                                     Value = ctrm.StateAgencyId.ToString(),
                                                                 }).ToList();
                    response.Data = customTaxRatesViewModel;
                    response.Message = "Get Account Detail Type Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo GetAssetLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetAccountDetailType failed.";
            }
            return response;
        }

        public ApiResponseModel SaveCustomTaxRates(CustomTaxRatesViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                    Isdup = db.CustomTaxRatesMaster.Any(p => p.CustomTaxName == request.CustomTaxName && p.StateAgencyId == request.StateAgencyId && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.CustomTaxRatesMaster.Any(p => p.CustomTaxName == request.CustomTaxName && p.StateAgencyId == request.StateAgencyId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                CustomTaxRatesMaster customTaxRatesMaster;
                if (request.Id != Guid.Empty)//Update
                {
                    customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == request.Id);
                    customTaxRatesMaster.UpdatedBy = request.UpdatedBy;
                    customTaxRatesMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(customTaxRatesMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    customTaxRatesMaster = new CustomTaxRatesMaster
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.CustomTaxRatesMaster.Add(customTaxRatesMaster);
                }
                customTaxRatesMaster.CustomTaxName = request.CustomTaxName;
                customTaxRatesMaster.StateAgencyId = request.StateAgencyId;
                customTaxRatesMaster.TaxPercentage = request.TaxPercentage;
                db.SaveChanges();
                response.Message = $"Custom Tax Rates { CommonString.SaveMsg}";
                response.Data = customTaxRatesMaster.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo SaveCustomTaxRates - {ex.Message }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Custom Tax Rates {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public CustomTaxRatesViewModel Add()
        {
            try
            {
                CustomTaxRatesViewModel customTaxRatesViewModel = new CustomTaxRatesViewModel
                {
                    ListOfStateAgency = (from ctrm in db.StateAgencyMaster
                                         join sm in db.StateMaster on ctrm.StateId equals sm.StateId
                                         where ctrm.Status == (int)StatusEnum.Active
                                         orderby ctrm.StateId
                                         select new SelectListItem()
                                         {
                                             Text = sm.StateName + '-' + ctrm.TaxDepartmentName,
                                             Value = ctrm.StateAgencyId.ToString(),
                                         }).ToList()
                };
                return customTaxRatesViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo Add - {ex.Message}");
                return null;
            }
        }

        public ApiResponseModel DeleteCustomTaxRates(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.Customer.Count(p => p.Status != (int)StatusEnum.Deleted && p.CustomTaxRatesId == id);
                if (usedCount > 0)
                    message = "Customer";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Custom Tax Rate because it is already used in {message}.";
                    return response;
                }
                CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == id);
                if (customTaxRatesMaster != null)
                {
                    customTaxRatesMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(customTaxRatesMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Custom Tax Rates {CommonString.DeleteMsg}";
                    response.Data = customTaxRatesMaster.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo DeleteCustomTaxRates - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Custom Tax Rates {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillCustomTaxRatesName()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<CustomTaxRatesListViewModel> customTaxRatesListViewModel = (from ctm in db.CustomTaxRatesMaster
                                                                                 where ctm.Status == (int)StatusEnum.Active
                                                                                 orderby ctm.CustomTaxName
                                                                                 select new CustomTaxRatesListViewModel()
                                                                                 {
                                                                                     Id = ctm.Id,
                                                                                     CustomTaxName = ctm.CustomTaxName,
                                                                                     TaxPercentage = ctm.TaxPercentage
                                                                                 }).ToList();
                if (customTaxRatesListViewModel == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = customTaxRatesListViewModel;
                    response.Message = "FillCustomTaxRatesName Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo FillCustomTaxRatesName - {ex.Message }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillCustomTaxRatesName failed.";
            }
            return response;
        }


        public ApiResponseModel CustomTaxRates(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return response;
                }
                decimal customTaxRate = db.CustomTaxRatesMaster.Where(p => p.Id == id).Select(p => p.TaxPercentage).FirstOrDefault();

                response.Data = customTaxRate;
                response.Message = "CustomTaxRates Success.";
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo CustomTaxRates - {ex.Message }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomTaxRates failed.";
            }
            return response;
        }


        public ApiResponseModel CustomTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfCustomTaxName = (from ctr in db.CustomTaxRatesMaster
                                           where ctr.Status != (int)StatusEnum.Deleted
                                           orderby ctr.CustomTaxName
                                           select new SelectListItem()
                                           {
                                               Text = ctr.CustomTaxName
                                           }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfCustomTaxName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfCustomTaxName;
                    response.Message = "CustomTaxNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo CustomTaxNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomTaxNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfStateAgencyName = (from ctr in db.CustomTaxRatesMaster
                                             join sam in db.StateAgencyMaster on ctr.StateAgencyId equals sam.StateAgencyId
                                             join sm in db.StateMaster on sam.StateId equals sm.StateId
                                             where sm.Status == (int)StatusEnum.Active
                                             where ctr.Status != (int)StatusEnum.Deleted
                                             orderby sm.StateName
                                             select new SelectListItem()
                                             {
                                                 Text = sm.StateName,
                                             }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfStateAgencyName == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfStateAgencyName;
                    response.Message = "StateAgencyNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo StateAgencyNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"StateAgencyNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfTaxDepartment = (from ctr in db.CustomTaxRatesMaster
                                           join sam in db.StateAgencyMaster on ctr.StateAgencyId equals sam.StateAgencyId
                                           where sam.Status != (int)StatusEnum.Deleted
                                           where ctr.Status != (int)StatusEnum.Deleted
                                           orderby sam.TaxDepartmentName
                                           select new SelectListItem()
                                           {
                                               Text = sam.TaxDepartmentName
                                           }).Distinct().ToList().Where(p => p.Text != null).ToList();
                if (listOfTaxDepartment == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfTaxDepartment;
                    response.Message = " TaxDepartmentNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomTaxRatesRepo TaxDepartmentNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"TaxDepartmentNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
