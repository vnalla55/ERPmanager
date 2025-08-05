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
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IAccountTypeRepo
    {
        /// <summary>
        /// Get all account type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountType(SearchRequestModel searchRequest);

        /// <summary>
        /// Get account type by perticular account type id from database.
        /// </summary>
        /// <param name="accountTypeId">The AccountType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAccountType(Guid accountTypeId);

        /// <summary>
        /// Insert or update account type in database.
        /// </summary>
        /// <param name="request"><see cref="AccountTypeViewModel"/>The AccountType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAccountType(AccountTypeViewModel request);

        /// <summary>
        /// Delete account type by perticular account type id from database.
        /// </summary>
        /// <param name="accountTypeId">The AccountType identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAccountType(Guid accountTypeId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="AccountDetailTypeViewModel"/> object.
        /// </returns>
        AccountTypeViewModel Add();

        /// <summary>
        /// Get all child account type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllChildAccountType(SearchRequestModel searchRequest);
    }

    public class AccountTypeRepo : IAccountTypeRepo
    {
        private readonly ILogger<AccountTypeRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public AccountTypeRepo(ILogger<AccountTypeRepo> logger, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllAccountType(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AccountTypeViewModelData accountTypeViewModelData = new AccountTypeViewModelData();
                IQueryable<AccountTypeViewModel> accountTypeViewModel = (from atm in db.AccountTypeMaster
                                                                         where atm.Status != (int)StatusEnum.Deleted && atm.ParentAccountTypeId == null
                                                                         orderby atm.AccountTypeName
                                                                         select new AccountTypeViewModel()
                                                                         {
                                                                             AccountTypeId = atm.AccountTypeId,
                                                                             AccountTypeName = atm.AccountTypeName,
                                                                             CreatedBy = atm.CreatedBy,
                                                                             CreatedDate = atm.CreatedDate,
                                                                             UpdatedBy = atm.UpdatedBy,
                                                                             UpdatedDate = atm.UpdatedDate,
                                                                             Status = atm.Status,
                                                                             IncomeTypeOrExpense = atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Income ? IncomeExpenseEnum.Income.ToString() :
                                                                                                   atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Expense ? IncomeExpenseEnum.Expense.ToString() : "",
                                                                         }).OrderBy(s=>s.AccountTypeName);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    accountTypeViewModel = accountTypeViewModel.Where(e => e.AccountTypeName.ToLower().Contains(searchTextLower));
                }
                accountTypeViewModel = accountTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                accountTypeViewModelData.Total = accountTypeViewModel.Count();
                accountTypeViewModel = accountTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                accountTypeViewModel = accountTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                accountTypeViewModelData.Data = accountTypeViewModel.ToList();
                response.Data = accountTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo GetAllAccountType - {ex.Message }");
                return null;
            }
        }

        public ApiResponseModel GetAllChildAccountType(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AccountTypeViewModelData accountTypeViewModelData = new AccountTypeViewModelData();
                IQueryable<AccountTypeViewModel> accountTypeViewModel = (from atm in db.AccountTypeMaster
                                                                         where atm.Status != (int)StatusEnum.Deleted && atm.ParentAccountTypeId == searchRequest.Id
                                                                         select new AccountTypeViewModel()
                                                                         {
                                                                             AccountTypeId = atm.AccountTypeId,
                                                                             AccountTypeName = atm.AccountTypeName,
                                                                             CreatedBy = atm.CreatedBy,
                                                                             CreatedDate = atm.CreatedDate,
                                                                             UpdatedBy = atm.UpdatedBy,
                                                                             UpdatedDate = atm.UpdatedDate,
                                                                             Status = atm.Status,
                                                                             IncomeTypeOrExpense = atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Income ? IncomeExpenseEnum.Income.ToString() :
                                                                                                   atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Expense ? IncomeExpenseEnum.Expense.ToString() : "",
                                                                         });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    accountTypeViewModel = accountTypeViewModel.Where(e => e.AccountTypeName.ToLower().Contains(searchTextLower));
                }
                accountTypeViewModel = accountTypeViewModel.ApplyFiltering(searchRequest.request.Filters);
                accountTypeViewModelData.Total = accountTypeViewModel.Count();
                accountTypeViewModel = accountTypeViewModel.ApplySorting(searchRequest.request.Sorts);
                accountTypeViewModel = accountTypeViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                accountTypeViewModelData.Data = accountTypeViewModel.ToList();
                response.Data = accountTypeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo GetAllAccountType - {ex.Message }");
                return null;
            }
        }

        public AccountTypeViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                AccountTypeViewModel accountTypeViewModel = new AccountTypeViewModel
                {
                    ListOfParentAccountType = (from atm in db.AccountTypeMaster
                                               where atm.Status == (int)StatusEnum.Active
                                               orderby atm.AccountTypeName
                                               select new SelectListItem()
                                               {
                                                   Text = atm.AccountTypeName,
                                                   Value = atm.AccountTypeId.ToString(),
                                               }).ToList()
                };
                return accountTypeViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAccountType(Guid accountTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AccountTypeViewModel accountTypeViewModel = (from atm in db.AccountTypeMaster
                                                             where atm.Status != (int)StatusEnum.Deleted
                                                                  && atm.AccountTypeId == accountTypeId
                                                             select new AccountTypeViewModel()
                                                             {
                                                                 AccountTypeId = atm.AccountTypeId,
                                                                 AccountTypeName = atm.AccountTypeName,
                                                                 CreatedBy = atm.CreatedBy,
                                                                 CreatedDate = atm.CreatedDate,
                                                                 UpdatedBy = atm.UpdatedBy,
                                                                 UpdatedDate = atm.UpdatedDate,
                                                                 Status = atm.Status,
                                                                 IncomeTypeOrExpenseId = atm.IncomeTypeOrExpenseType,
                                                                 IsSubType = atm.IsSubType,
                                                                 ParentAccountTypeId = atm.ParentAccountTypeId
                                                             }).FirstOrDefault();
                if (accountTypeViewModel != null)
                {
                    accountTypeViewModel.ListOfParentAccountType = (from atm in db.AccountTypeMaster
                                                                    where atm.Status == (int)StatusEnum.Active
                                                                    orderby atm.AccountTypeName
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = atm.AccountTypeName,
                                                                        Value = atm.AccountTypeId.ToString(),
                                                                    }).ToList();
                }
                if (accountTypeViewModel != null)
                {
                    response.Data = accountTypeViewModel;
                    response.Message = "Get Account Type Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo GetAccountType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveAccountType(AccountTypeViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.AccountTypeId != Guid.Empty)
                    Isdup = db.AccountTypeMaster.Any(p => p.AccountTypeName == request.AccountTypeName && p.AccountTypeId != request.AccountTypeId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AccountTypeMaster.Any(p => p.AccountTypeName == request.AccountTypeName && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                AccountTypeMaster acccountTypeMaster;
                if (request.AccountTypeId != Guid.Empty)//Update
                {
                    acccountTypeMaster = db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == request.AccountTypeId);
                    acccountTypeMaster.UpdatedBy = request.UpdatedBy;
                    acccountTypeMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(acccountTypeMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    acccountTypeMaster = new AccountTypeMaster
                    {
                        AccountTypeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AccountTypeMaster.Add(acccountTypeMaster);
                }
                acccountTypeMaster.AccountTypeName = request.AccountTypeName;
                acccountTypeMaster.IncomeTypeOrExpenseType = request.IncomeTypeOrExpenseId;
                acccountTypeMaster.IsSubType = request.IsSubType;
                acccountTypeMaster.ParentAccountTypeId = request.ParentAccountTypeId;
                db.SaveChanges();
                response.Message = $"Account Type { CommonString.SaveMsg}";
                response.Data = acccountTypeMaster.AccountTypeId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo SaveAccountType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Account Type {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteAccountType(Guid accountTypeId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.AccountDetailTypeMaster.Count(p => p.Status != (int)StatusEnum.Deleted && p.AccountTypeId == accountTypeId);
                if (usedCount > 0)
                    message = "Account Detail Type Master";
                else if (usedCount <= 0)
                {
                    usedCount = db.EquipmentGLCode.Count(p => p.Status != (int)StatusEnum.Deleted && p.AccountTypeId == accountTypeId);
                    message = "GL Code";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Account Type because it is already used in {message}.";
                    return response;
                }
                AccountTypeMaster accountTypeMaster = db.AccountTypeMaster.FirstOrDefault(p => p.AccountTypeId == accountTypeId);
                if (accountTypeMaster != null)
                {
                    accountTypeMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(accountTypeMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Account Type {CommonString.DeleteMsg}";
                    response.Data = accountTypeMaster.AccountTypeId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AccountTypeRepo DeleteAccountType - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
    }
}
