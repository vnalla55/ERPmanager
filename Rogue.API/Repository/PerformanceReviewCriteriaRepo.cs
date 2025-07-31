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
    public interface IPerformanceReviewCriteriaRepo
    {
        /// <summary>
        /// Get all performance review criteria from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllPerformanceReviewCriteria(SearchRequestModel searchRequest);

        /// <summary>
        /// Get performance review criteria by perticular performance review criteria id from database.
        /// </summary>
        /// <param name="id">The PerformanceReviewCriteria identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetPerformanceReviewCriteria(Guid id);

        /// <summary>
        /// Insert or update performance review criteria in database.
        /// </summary>
        /// <param name="request"><see cref="PerformanceReviewCriteriaViewModel"/>The PerformanceReviewCriteria model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SavePerformanceReviewCriteria(PerformanceReviewCriteriaViewModel request);

        /// <summary>
        /// Delete performance review criteria by perticular performance review criteria id from database.
        /// </summary>
        /// <param name="id">The PerformanceReviewCriteria identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeletePerformanceReviewCriteria(Guid id);

        /// <summary>
        /// This is use for grid column performance review criteria title dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTitleFilter();
    }

    public class PerformanceReviewCriteriaRepo : IPerformanceReviewCriteriaRepo
    {
        private readonly ILogger<PerformanceReviewCriteriaRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public PerformanceReviewCriteriaRepo(ILogger<PerformanceReviewCriteriaRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllPerformanceReviewCriteria(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                PerformanceReviewCriteriaViewModelData performanceReviewCriteriaViewModelData = new PerformanceReviewCriteriaViewModelData();
                IQueryable<PerformanceReviewCriteriaViewModel> performanceReviewCriteriaViewModel = (from prc in db.PerformanceReviewCriteria
                                                                                                     where prc.Status != (int)StatusEnum.Deleted
                                                                                                     orderby prc.Title ascending
                                                                                                     select new PerformanceReviewCriteriaViewModel()
                                                                                                     {
                                                                                                         Id = prc.Id,
                                                                                                         Title = prc.Title,
                                                                                                         Description = prc.Description,
                                                                                                         CreatedBy = prc.CreatedBy,
                                                                                                         CreatedDate = prc.CreatedDate,
                                                                                                         UpdatedBy = prc.UpdatedBy,
                                                                                                         UpdatedDate = prc.UpdatedDate,
                                                                                                         Status = prc.Status
                                                                                                     });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    performanceReviewCriteriaViewModel = performanceReviewCriteriaViewModel.Where(e => e.Title.ToLower().Contains(searchTextLower) ||
                                                       (e.Description != null && e.Description.ToLower().Contains(searchTextLower))
                                                        );
                }
                performanceReviewCriteriaViewModel = performanceReviewCriteriaViewModel.ApplyFiltering(searchRequest.request.Filters);
                performanceReviewCriteriaViewModelData.Total = performanceReviewCriteriaViewModel.Count();
                performanceReviewCriteriaViewModel = performanceReviewCriteriaViewModel.ApplySorting(searchRequest.request.Sorts);
                performanceReviewCriteriaViewModel = performanceReviewCriteriaViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                performanceReviewCriteriaViewModelData.Data = performanceReviewCriteriaViewModel.ToList();
                response.Data = performanceReviewCriteriaViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerformanceReviewCriteriaRepo GetAllPerformanceReviewCriteria - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetPerformanceReviewCriteria(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerformanceReviewCriteriaViewModel performanceReviewCriteriaViewModel = (from prc in db.PerformanceReviewCriteria
                                                                                         where prc.Id == id
                                                                                         select new PerformanceReviewCriteriaViewModel()
                                                                                         {
                                                                                             Id = prc.Id,
                                                                                             Title = prc.Title,
                                                                                             Description = prc.Description,
                                                                                             CreatedBy = prc.CreatedBy,
                                                                                             CreatedDate = prc.CreatedDate,
                                                                                             UpdatedBy = prc.UpdatedBy,
                                                                                             UpdatedDate = prc.UpdatedDate,
                                                                                             Status = prc.Status
                                                                                         }).FirstOrDefault();
                if (performanceReviewCriteriaViewModel != null)
                {
                    response.Data = performanceReviewCriteriaViewModel;
                    response.Message = $"Get Performance Review Criteria {CommonString.Success}";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerformanceReviewCriteriaRepo GetPerformanceReviewCriteria - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetPerformanceReviewCriteria {CommonString.Failed}";
            }
            return response;
        }

        public ApiResponseModel SavePerformanceReviewCriteria(PerformanceReviewCriteriaViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.Id != Guid.Empty)
                    Isdup = db.PerformanceReviewCriteria.Any(p => p.Title == request.Title && p.Id != request.Id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.PerformanceReviewCriteria.Any(p => p.Title == request.Title && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"{CommonString.AlreadyExist}";
                    return response;
                }
                PerformanceReviewCriteria performanceReviewCriteria;
                if (request.Id != Guid.Empty)//Update
                {
                    performanceReviewCriteria = db.PerformanceReviewCriteria.FirstOrDefault(p => p.Id == request.Id);
                    performanceReviewCriteria.UpdatedBy = request.UpdatedBy;
                    performanceReviewCriteria.UpdatedDate = request.UpdatedDate;
                    db.Entry(performanceReviewCriteria).State = EntityState.Modified;
                }
                else //Insert
                {
                    performanceReviewCriteria = new PerformanceReviewCriteria
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.PerformanceReviewCriteria.Add(performanceReviewCriteria);
                }
                performanceReviewCriteria.Title = request.Title;
                performanceReviewCriteria.Description = request.Description;
                db.SaveChanges();
                response.Message = $"Performance Review Criteria { CommonString.SaveMsg}";
                response.Data = performanceReviewCriteria.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerformanceReviewCriteriaRepo SavePerformanceReviewCriteria - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Performance Review Criteria {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeletePerformanceReviewCriteria(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerformanceReviewCriteria performanceReviewCriteria = db.PerformanceReviewCriteria.FirstOrDefault(p => p.Id == id);
                if (performanceReviewCriteria != null)
                {
                    performanceReviewCriteria.Status = (int)StatusEnum.Deleted;
                    db.Entry(performanceReviewCriteria).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Performance Review Criteria {CommonString.DeleteMsg}";
                    response.Data = performanceReviewCriteria.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PerformanceReviewCriteriaRepo DeletePerformanceReviewCriteria - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Performance Review Criteria {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetTitleFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfTitle = (from prc in db.PerformanceReviewCriteria
                                                    where prc.Status != (int)StatusEnum.Deleted
                                                    orderby prc.Title ascending
                                                    select new SelectListItem()
                                                    {
                                                        Text = prc.Title
                                                    }).Distinct().ToList().Where(p => !string.IsNullOrEmpty(p.Text)).ToList();
                if (listOfTitle == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfTitle;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"UserRepo GetTitleFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetTitleFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

    }
}
