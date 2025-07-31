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
    public interface ISalesTaxRepo
    {
        /// <summary>
        /// Get all sales tax from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllSalesTax(SearchRequestModel searchRequest);

        /// <summary>
        /// Get sales tax by perticular sales tax id from database.
        /// </summary>
        /// <param name="id">The SalesTax identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetSalesTax(Guid id);

        /// <summary>
        /// Insert or update sales tax in database.
        /// </summary>
        /// <param name="request"><see cref="SalesTaxViewModel"/>The SalesTax model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveSalesTax(SalesTaxViewModel request);

        /// <summary>
        /// Delete sales tax by perticular sales tax id from database.
        /// </summary>
        /// <param name="id">The SalesTax identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteSalesTax(Guid id);

        /// <summary>
        /// This is use for grid column tax name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SalesTaxNameFilter();
    }
    public class SalesTaxRepo : ISalesTaxRepo
    {
        private readonly ILogger<SalesTaxRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public SalesTaxRepo(ILogger<SalesTaxRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllSalesTax(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                SalesRViewModelData salesRViewModelData = new SalesRViewModelData();
                IQueryable<SalesTaxViewModel> salesTaxViewModel = (from St in db.SalesTax
                                                                   where St.Status != (int)StatusEnum.Deleted
                                                                   select new SalesTaxViewModel()
                                                                   {
                                                                       SalesTaxId = St.SalesTaxId,
                                                                       SalesTaxName = St.SalesTaxName,
                                                                       Tax = St.Tax,
                                                                       CreatedBy = St.CreatedBy,
                                                                       CreatedDate = St.CreatedDate,
                                                                       UpdatedBy = St.UpdatedBy,
                                                                       UpdatedDate = St.UpdatedDate,
                                                                       Status = St.Status
                                                                   });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    salesTaxViewModel = salesTaxViewModel.Where(e => (e.SalesTaxName != null && e.SalesTaxName.ToLower().Contains(searchTextLower)) ||
                                                      e.Tax.ToString().Contains(searchTextLower));
                }
                salesTaxViewModel = salesTaxViewModel.ApplyFiltering(searchRequest.request.Filters);
                salesRViewModelData.Total = salesTaxViewModel.Count();
                salesTaxViewModel = salesTaxViewModel.ApplySorting(searchRequest.request.Sorts);
                salesTaxViewModel = salesTaxViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                salesRViewModelData.Data = salesTaxViewModel.ToList();
                response.Data = salesRViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTaxRepo GetAllSalesTax - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetSalesTax(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SalesTaxViewModel salesTaxViewModel = (from st in db.SalesTax
                                                       where st.Status != (int)StatusEnum.Deleted
                                                              && st.SalesTaxId == id
                                                       select new SalesTaxViewModel()
                                                       {
                                                           SalesTaxId = st.SalesTaxId,
                                                           SalesTaxName = st.SalesTaxName,
                                                           Tax = st.Tax,
                                                       }).FirstOrDefault();
                if (salesTaxViewModel != null)
                {
                    response.Data = salesTaxViewModel;
                    response.Message = "Get Sales Tax Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTaxRepo GetSalesTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Sales Tax failed.";
            }
            return response;
        }

        public ApiResponseModel SaveSalesTax(SalesTaxViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.SalesTaxId != Guid.Empty)
                    Isdup = db.SalesTax.Any(p => p.SalesTaxName == request.SalesTaxName && p.SalesTaxId != request.SalesTaxId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.SalesTax.Any(p => p.SalesTaxName == request.SalesTaxName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Sales Tax {CommonString.AlreadyExist}";
                    return response;
                }

                SalesTax salesTax;
                if (request.SalesTaxId != Guid.Empty)//Update
                {
                    salesTax = db.SalesTax.FirstOrDefault(p => p.SalesTaxId == request.SalesTaxId);
                    salesTax.UpdatedBy = request.UpdatedBy;
                    salesTax.UpdatedDate = request.UpdatedDate;
                    db.Entry(salesTax).State = EntityState.Modified;
                }
                else //Insert
                {
                    salesTax = new SalesTax
                    {
                        SalesTaxId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.SalesTax.Add(salesTax);
                }
                salesTax.SalesTaxName = request.SalesTaxName;
                salesTax.Tax = request.Tax;
                db.SaveChanges();
                response.Message = $"Sales Tax {CommonString.SaveMsg}";
                response.Data = salesTax.SalesTaxId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTaxRepo SaveSalesTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Sales Tax {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteSalesTax(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SalesTax salesTax = db.SalesTax.FirstOrDefault(p => p.SalesTaxId == id);
                if (salesTax != null)
                {
                    salesTax.Status = (int)StatusEnum.Deleted;
                    db.Entry(salesTax).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Sales Tax {CommonString.DeleteMsg}";
                    response.Data = salesTax.SalesTaxId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTaxRepo DeleteSalesTax - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Sales Tax {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel SalesTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from St in db.SalesTax
                                    where St.Status != (int)StatusEnum.Deleted
                                    orderby St.SalesTaxName
                                    select new SelectListItem()
                                    {
                                        Text = St.SalesTaxName.Trim(),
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
                    response.Message = "SalesTaxNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"SalesTaxRepo SalesTaxNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"SalesTaxNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
