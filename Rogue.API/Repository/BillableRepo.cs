using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IBillableRepo
    {
        /// <summary>
        /// Get all billable name from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBillable(SearchRequestModel searchRequest);

        /// <summary>
        /// Get billable name by perticular billable name id from database.
        /// </summary>
        /// <param name="billableId">The BillableName identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBillable(long billableId);

        /// <summary>
        /// Insert or update billable name in database.
        /// </summary>
        /// <param name="request"><see cref="BillableViewModel"/>The BillableViewModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveBillable(BillableViewModel request);

        /// <summary>
        /// Delete billable by perticular billable id from database.
        /// </summary>
        /// <param name="billableId">The BillableName identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBillable(long billableId);

        /// <summary>
        /// Check billable name duplicate exist or not in database
        /// </summary>
        /// <param name="billableName">The billable name.</param>
        /// <param name="billableId">The BillableName identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateBillableName(string billableName, long billableId);
    }

    public class BillableRepo : IBillableRepo
    {
        private readonly ILogger<BillableRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BillableRepo(ILogger<BillableRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }


        public ApiResponseModel GetAllBillable(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                BillableViewModelData billableViewModelData = new BillableViewModelData();
                IQueryable<BillableViewModel> billableViewModels = (from e in db.Billable
                                                                    where e.Status != (int)StatusEnum.Deleted
                                                                    select new BillableViewModel()
                                                                    {
                                                                        BillableId = e.BillableId,
                                                                        BillableName = e.BillableName,
                                                                        CreatedBy = e.CreatedBy,
                                                                        CreatedDate = e.CreatedDate,
                                                                        UpdatedBy = e.UpdatedBy,
                                                                        UpdatedDate = e.UpdatedDate,
                                                                        Status = e.Status
                                                                    });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    billableViewModels = billableViewModels.Where(e => e.BillableName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                billableViewModels = billableViewModels.ApplyFiltering(searchRequest.request.Filters);
                billableViewModelData.Total = billableViewModels.Count();
                billableViewModels = billableViewModels.ApplySorting(searchRequest.request.Sorts);
                billableViewModels = billableViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                billableViewModelData.Data = billableViewModels.ToList();
                response.Data = billableViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillableRepo GetAllBillable - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetBillable(long billableId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BillableViewModel billableViewModel = (from b in db.Billable
                                                       where b.Status != (int)StatusEnum.Deleted
                                                       && b.BillableId == billableId
                                                       select new BillableViewModel()
                                                       {
                                                           BillableId = b.BillableId,
                                                           BillableName = b.BillableName,
                                                           CreatedBy = b.CreatedBy,
                                                           CreatedDate = b.CreatedDate,
                                                           UpdatedBy = b.UpdatedBy,
                                                           UpdatedDate = b.UpdatedDate,
                                                           Status = b.Status
                                                       }).FirstOrDefault();
                if (billableViewModel != null)
                {
                    response.Data = billableViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillableRepo GetBillable - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveBillable(BillableViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Billable billable;
                if (request.BillableId > 0)//Update
                {
                    billable = db.Billable.FirstOrDefault(p => p.BillableId == request.BillableId);
                    billable.UpdatedBy = request.UpdatedBy;
                    billable.UpdatedDate = request.UpdatedDate;
                    db.Entry(billable).State = EntityState.Modified;
                }
                else //Insert
                {
                    billable = new Billable
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.Billable.Add(billable);
                }
                billable.BillableName = request.BillableName;
                db.SaveChanges();
                response.Message = $"Billable {CommonString.SaveMsg}";
                response.Data = billable.BillableId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillableRepo SaveBillable - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;

        }

        public ApiResponseModel DeleteBillable(long billableId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //int usedCount = 0;
                //string message = "";
                //usedCount = db.PurchaseOrder.Count(p => p.BillableId == billableId);
                //if (usedCount > 0)
                //    message = "Purchase Order";
                //if (usedCount > 0)
                //{
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //    response.Message = $"Can not delete record because it is already used in {message}.";
                //    return response;
                //}
                Billable billable = db.Billable.FirstOrDefault(p => p.BillableId == billableId);
                if (billable != null)
                {
                    billable.Status = (int)StatusEnum.Deleted;
                    db.Entry(billable).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Billable {CommonString.DeleteMsg}";
                    response.Data = billable.BillableId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillableRepo DeleteBillable - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateBillableName(string billableName, long billableId)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                bool Isdup = false;
                if (billableId > 0)
                    Isdup = db.Billable.Any(p => p.BillableName == billableName && p.BillableId != billableId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Billable.Any(p => p.BillableName == billableName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillableRepo IsDuplicateBillableName - {ex }");
                return false;
            }
        }
    }
}
