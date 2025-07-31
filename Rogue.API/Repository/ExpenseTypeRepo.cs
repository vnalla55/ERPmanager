using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Linq;

namespace Rogue.API.Repository
{
    public interface IExpenseTypeRepo
    {
        /// <summary>
        /// Get all expense type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllExpenseType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get expense type by perticular expense type id from database.
        /// </summary>
        /// <param name="expenseTypeId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ExpenseTypeViewModel GetExpenseType(long expenseTypeId);

        /// <summary>
        /// Insert or update ExpenseType in database.
        /// </summary>
        /// <param name="request"><see cref="ExpenseTypeViewModel"/>The ExpenseType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ExpenseTypeViewModel SaveExpenseType(ExpenseTypeViewModel request);

        /// <summary>
        /// Delete expense type by perticular afe number id from database.
        /// </summary>
        /// <param name="expenseTypeId">The ExpenseType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        long DeleteExpenseType(long expenseTypeId);

        /// <summary>
        /// Check expense type duplicate exist or not in database
        /// </summary>
        /// <param name="expenseTypeName">The expense type name identifier.</param>
        /// <param name="expenseTypeId">The ExpenseType identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateExpenseTypeName(string expenseTypeName, long expenseTypeId);

    }

    public class ExpenseTypeRepo : IExpenseTypeRepo
    {
        private readonly ILogger<ExpenseTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ExpenseTypeRepo(ILogger<ExpenseTypeRepo> logger, RogueDbContext _db, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            db = _db;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllExpenseType(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ExpenseTypeViewModelData expenseTypeViewModelData = new ExpenseTypeViewModelData();
                IQueryable<ExpenseTypeViewModel> expenseTypeViewModels = (from e in db.ExpenseType
                                                                          where e.Status != (int)StatusEnum.Deleted
                                                                          select new ExpenseTypeViewModel()
                                                                          {
                                                                              ExpenseTypeId = e.ExpenseTypeId,
                                                                              ExpenseTypeName = e.ExpenseTypeName,
                                                                              CreatedBy = e.CreatedBy,
                                                                              CreatedDate = e.CreatedDate,
                                                                              UpdatedBy = e.UpdatedBy,
                                                                              UpdatedDate = e.UpdatedDate,
                                                                              Status = e.Status
                                                                          });

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    expenseTypeViewModels = expenseTypeViewModels.Where(e => e.ExpenseTypeName.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                expenseTypeViewModels = expenseTypeViewModels.ApplyFiltering(searchRequest.request.Filters);
                expenseTypeViewModelData.Total = expenseTypeViewModels.Count();
                expenseTypeViewModels = expenseTypeViewModels.ApplySorting(searchRequest.request.Sorts);
                expenseTypeViewModels = expenseTypeViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                expenseTypeViewModelData.Data = expenseTypeViewModels.ToList();
                response.Data = expenseTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseTypeRepo GetAllExpenseType - {ex }");
                return null;
            }
        }

        public ExpenseTypeViewModel GetExpenseType(long expenseTypeId)
        {
            try
            {
                return (from et in db.ExpenseType
                        where et.Status != (int)StatusEnum.Deleted
                        && et.ExpenseTypeId == expenseTypeId
                        select new ExpenseTypeViewModel()
                        {
                            ExpenseTypeId = et.ExpenseTypeId,
                            ExpenseTypeName = et.ExpenseTypeName,
                            CreatedBy = et.CreatedBy,
                            CreatedDate = et.CreatedDate,
                            UpdatedBy = et.UpdatedBy,
                            UpdatedDate = et.UpdatedDate,
                            Status = et.Status
                        }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseTypeRepo GetExpenseType - {ex }");
                return null;
            }
        }

        public ExpenseTypeViewModel SaveExpenseType(ExpenseTypeViewModel request)
        {
            try
            {
                ExpenseType expenseType;
                if (request.ExpenseTypeId > 0)//Update
                {
                    expenseType = db.ExpenseType.FirstOrDefault(p => p.ExpenseTypeId == request.ExpenseTypeId);
                    expenseType.UpdatedBy = request.UpdatedBy;
                    expenseType.UpdatedDate = request.UpdatedDate;
                    db.Entry(expenseType).State = EntityState.Modified;
                }
                else //Insert
                {
                    expenseType = new ExpenseType
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.ExpenseType.Add(expenseType);
                }
                expenseType.ExpenseTypeName = request.ExpenseTypeName;
                db.SaveChanges();
                ExpenseTypeViewModel expenseTypeViewModel = new ExpenseTypeViewModel()
                {
                    ExpenseTypeId = expenseType.ExpenseTypeId,
                    ExpenseTypeName = expenseType.ExpenseTypeName,
                    CreatedBy = expenseType.CreatedBy,
                    CreatedDate = expenseType.CreatedDate,
                    UpdatedBy = expenseType.UpdatedBy,
                    UpdatedDate = expenseType.UpdatedDate,
                    Status = expenseType.Status,
                };
                return expenseTypeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseTypeRepo SaveExpenseType - {ex }");
                return null;
            }
        }

        public bool IsDuplicateExpenseTypeName(string expenseTypeName, long expenseTypeId)
        {
            try
            {
                bool Isdup = false;
                if (expenseTypeId > 0)
                    Isdup = db.ExpenseType.Any(p => p.ExpenseTypeName == expenseTypeName && p.ExpenseTypeId != expenseTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.ExpenseType.Any(p => p.ExpenseTypeName == expenseTypeName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseTypeRepo IsDuplicateExpenseTypeName - {ex }");
                return false;
            }
        }

        public long DeleteExpenseType(long expenseTypeId)
        {
            try
            {
                ExpenseType expenseType = db.ExpenseType.FirstOrDefault(p => p.ExpenseTypeId == expenseTypeId);
                if (expenseType != null)
                {
                    expenseType.Status = (int)StatusEnum.Deleted;
                    db.Entry(expenseType).State = EntityState.Modified;
                    db.SaveChanges();
                    return expenseType.ExpenseTypeId;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ExpenseTypeRepo DeleteExpenseType - {ex }");
                return 0;
            }
        }

    }
}
