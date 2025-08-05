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
    public interface IAccountDetailTypeRepo
    {
        /// <summary>
        /// Get all account detail type from database
        /// </summary>
        /// <param name="searchRequest"> <see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountDetailType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get account detail type by perticular account detail type id from database.
        /// </summary>
        /// <param name="accountDetailTypeId">The AccountDetailType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAccountDetailType(Guid accountDetailTypeId);

        /// <summary>
        /// Insert or update account detail type in database.
        /// </summary>
        /// <param name="request"> <see cref="AccountDetailTypeViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAccountDetailType(AccountDetailTypeViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="AccountDetailTypeViewModel"/> object.
        /// </returns>
        AccountDetailTypeViewModel Add();

        /// <summary>
        /// Delete account detail type by perticular account detail type id from database.
        /// </summary>
        /// <param name="accountDetailTypeId">The AccountDetailType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAccountDetailType(Guid accountDetailTypeId);

        /// <summary>
        /// Get all account detail type based on AccountType
        /// </summary>
        /// <param name="accountTypeId">The AccountType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillAccountDetailType(Guid accountTypeId);

        /// <summary>
        /// This is use for grid column dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AccountTypeFilter();
    }

    public class AccountDetailTypeRepo : IAccountDetailTypeRepo
    {
        private readonly ILogger<AccountDetailTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;
        public AccountDetailTypeRepo(ILogger<AccountDetailTypeRepo> logger, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllAccountDetailType(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AccountDetailTypeViewModelData accountDetailTypeViewModelData = new AccountDetailTypeViewModelData();
                IQueryable<AccountDetailTypeViewModel> accountDetailTypeViewModel = (from dtm in db.AccountDetailTypeMaster
                                                                                     join atm in db.AccountTypeMaster on dtm.AccountTypeId equals atm.AccountTypeId
                                                                                     where dtm.Status != (int)StatusEnum.Deleted
                                                                                     orderby atm.AccountTypeName
                                                                                     select new AccountDetailTypeViewModel()
                                                                                     {
                                                                                         AccountDetailTypeId = dtm.AccountDetailTypeId,
                                                                                         AccountDetailTypeName = dtm.AccountDetailTypeName,
                                                                                         AccountId = atm.AccountTypeId,
                                                                                         AccountTypeName = atm.AccountTypeName,
                                                                                         IncomeTypeOrExpenseType = atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Income ? IncomeExpenseEnum.Income.ToString() :
                                                                                                         atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Expense ? IncomeExpenseEnum.Expense.ToString() : "",
                                                                                         CreatedBy = dtm.CreatedBy,
                                                                                         CreatedDate = dtm.CreatedDate,
                                                                                         UpdatedBy = dtm.UpdatedBy,
                                                                                         UpdatedDate = dtm.UpdatedDate,
                                                                                         Status = dtm.Status
                                                                                     }).OrderBy(s=>s.AccountDetailTypeName);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    accountDetailTypeViewModel = accountDetailTypeViewModel.Where(e => e.AccountDetailTypeName.ToLower().Contains(searchTextLower) ||
                                                                                     e.AccountTypeName.ToLower().Contains(searchTextLower) ||
                                                                                    e.IncomeTypeOrExpenseType.ToLower().Contains(searchTextLower)
                                                                                    );
                }
                accountDetailTypeViewModel = accountDetailTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                accountDetailTypeViewModelData.Total = accountDetailTypeViewModel.Count();
                accountDetailTypeViewModel = accountDetailTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                accountDetailTypeViewModel = accountDetailTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                accountDetailTypeViewModelData.Data = accountDetailTypeViewModel.ToList();
                response.Data = accountDetailTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo GetAllAssetLocation - {ex.Message}");
                return null;
            }
        }

        public ApiResponseModel GetAccountDetailType(Guid accountDetailTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AccountDetailTypeViewModel accountDetailTypeViewModel = (from al in db.AccountDetailTypeMaster
                                                                         where al.Status != (int)StatusEnum.Deleted
                                                                                && al.AccountDetailTypeId == accountDetailTypeId
                                                                         select new AccountDetailTypeViewModel()
                                                                         {
                                                                             AccountDetailTypeId = al.AccountDetailTypeId,
                                                                             AccountDetailTypeName = al.AccountDetailTypeName,
                                                                             AccountId = al.AccountTypeId,
                                                                             CreatedBy = al.CreatedBy,
                                                                             CreatedDate = al.CreatedDate,
                                                                             UpdatedBy = al.UpdatedBy,
                                                                             UpdatedDate = al.UpdatedDate,
                                                                             Status = al.Status
                                                                         }).FirstOrDefault();
                if (accountDetailTypeViewModel != null)
                {
                    accountDetailTypeViewModel.ListOfAccountDetailType = (from atm in db.AccountTypeMaster
                                                                          where atm.Status == (int)StatusEnum.Active
                                                                          orderby atm.AccountTypeName
                                                                          select new SelectListItem()
                                                                          {
                                                                              Text = atm.AccountTypeName,
                                                                              Value = atm.AccountTypeId.ToString(),
                                                                          }).ToList();
                    response.Data = accountDetailTypeViewModel;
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
                _logger.LogError($"AccountDetailTypeRepo GetAssetLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetAccountDetailType failed.";
            }
            return response;
        }

        public ApiResponseModel SaveAccountDetailType(AccountDetailTypeViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.AccountDetailTypeId != Guid.Empty)
                    Isdup = db.AccountDetailTypeMaster.Any(p => p.AccountDetailTypeName == request.AccountDetailTypeName && p.AccountTypeId == request.AccountId && p.AccountDetailTypeId != request.AccountDetailTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AccountDetailTypeMaster.Any(p => p.AccountDetailTypeName == request.AccountDetailTypeName && p.AccountTypeId == request.AccountId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                AccountDetailTypeMaster accountDetailTypeMaster;
                if (request.AccountDetailTypeId != Guid.Empty)//Update
                {
                    accountDetailTypeMaster = db.AccountDetailTypeMaster.FirstOrDefault(p => p.AccountDetailTypeId == request.AccountDetailTypeId);
                    accountDetailTypeMaster.UpdatedBy = request.UpdatedBy;
                    accountDetailTypeMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(accountDetailTypeMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    accountDetailTypeMaster = new AccountDetailTypeMaster
                    {
                        AccountDetailTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AccountDetailTypeMaster.Add(accountDetailTypeMaster);
                }
                accountDetailTypeMaster.AccountTypeId = request.AccountId;
                accountDetailTypeMaster.AccountDetailTypeName = request.AccountDetailTypeName;
                db.SaveChanges();
                response.Message = $"Account Detail Type {CommonString.SaveMsg}";
                response.Data = accountDetailTypeMaster.AccountDetailTypeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo SaveAccountDetailType - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Account Detail Type {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public AccountDetailTypeViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                AccountDetailTypeViewModel accountDetailTypeViewModel = new AccountDetailTypeViewModel
                {
                    ListOfAccountDetailType = (from atm in db.AccountTypeMaster
                                               where atm.Status == (int)StatusEnum.Active
                                               orderby atm.AccountTypeName
                                               select new SelectListItem()
                                               {
                                                   Text = atm.AccountTypeName,
                                                   Value = atm.AccountTypeId.ToString(),
                                               }).ToList()
                };
                return accountDetailTypeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo Add - {ex.Message}");
                return null;
            }
        }

        public ApiResponseModel DeleteAccountDetailType(Guid accountDetailTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.EquipmentGLCode.Count(p => p.Status != (int)StatusEnum.Deleted && p.AccountDetailTypeId == accountDetailTypeId);
                if (usedCount > 0)
                    message = "GL Code";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Account Detail Type because it is already used in {message}.";
                    return response;
                }
                AccountDetailTypeMaster accountDetailTypeMaster = db.AccountDetailTypeMaster.FirstOrDefault(p => p.AccountDetailTypeId == accountDetailTypeId);
                if (accountDetailTypeMaster != null)
                {
                    accountDetailTypeMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(accountDetailTypeMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Account Detail Type {CommonString.DeleteMsg}";
                    response.Data = accountDetailTypeMaster.AccountDetailTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo DeleteAccountDetailType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Account Detail Type {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillAccountDetailType(Guid accountTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfAccountDetailType = new List<SelectListItem>();
                listOfAccountDetailType = (from dtm in db.AccountDetailTypeMaster
                                           where dtm.Status == (int)StatusEnum.Active && dtm.AccountTypeId == accountTypeId
                                           orderby dtm.AccountDetailTypeName
                                           select new SelectListItem()
                                           {
                                               Text = dtm.AccountDetailTypeName,
                                               Value = dtm.AccountDetailTypeId.ToString(),
                                           }).ToList();
                if (listOfAccountDetailType == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfAccountDetailType;
                    response.Message = "FillAccountDetailType Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo FillAccountDetailType - {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillAccountDetailType failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel AccountTypeFilter()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from dtm in db.AccountDetailTypeMaster
                                    join atm in db.AccountTypeMaster on dtm.AccountTypeId equals atm.AccountTypeId
                                    where dtm.Status != (int)StatusEnum.Deleted
                                    orderby dtm.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = atm.AccountTypeName,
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
                    response.Message = "AccountTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountDetailTypeRepo AccountTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }
    }
}
