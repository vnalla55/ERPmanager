using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IEquipmentGLCodeRepo
    {
        /// <summary>
        /// Get all equipment gl code from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllEquipmentGLCode(SearchRequestModel searchRequest);

        /// <summary>
        /// Get equipment gl code by perticular equipment gl code id from database.
        /// </summary>
        /// <param name="equimentGLCodeId">The EquipmentGLCode identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEquipmentGLCode(string equimentGLCodeId);

        /// <summary>
        /// Insert or update equipment gl code in database.
        /// </summary>
        /// <param name="request"><see cref="EquipmentGLCodeViewModel"/>The EquipmentGLCode model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SaveEquipmentGLCode(EquipmentGLCodeViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete equipment gl code by perticular equipment gl code id from database.
        /// </summary>
        /// <param name="equimentGLCodeId">The EquipmentGLCode identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> DeleteEquipmentGLCode(string equimentGLCodeId);
        Task<ApiResponseModel> AllDeleteEquipmentGLCode(List<Guid> GlIds);

        /// <summary>
        /// Check equipment gl code duplicate exist or not in database
        /// </summary>
        /// <param name="GLCode">The GLCode identifier.</param>
        /// <param name="GLName">The GLName identifier.</param>
        /// <param name="equimentGLCodeId">The GLCode identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateEquipmentGLCode(string GLCode, string GLName, Guid equimentGLCodeId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddGLcodeForBill();

        /// <summary>
        /// Get all account type
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountType();

        /// <summary>
        /// Get all sub account type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountSubType();

        /// <summary>
        /// Get all account detail type list
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAccountDetailType();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Import holidays list  from excel.
        /// </summary>
        /// <param name="request"><see cref="CustomerPriceSheetDetailListViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ImportExcelSave(List<EquipmentGLCodeImportViewModel> request, Guid adminUserId);
    }

    public class EquipmentGLCodeRepo : IEquipmentGLCodeRepo
    {
        private readonly ILogger<IEquipmentGLCodeRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _BillDotComRepository;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EquipmentGLCodeRepo(ILogger<IEquipmentGLCodeRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IQuickbookRepository quickbookRepository, IBillDotComRepository billDotComRepository, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _quickbookRepository = quickbookRepository;
            _BillDotComRepository = billDotComRepository;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllEquipmentGLCode(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EquipmentGLCodeViewModelData equipmentGLCodeViewModelData = new EquipmentGLCodeViewModelData();
                IQueryable<EquipmentGLCodeViewModel> employeeGLCode = (from e in db.EquipmentGLCode
                                                                       join a in db.AccountTypeMaster on e.AccountTypeId equals a.AccountTypeId into aa
                                                                       from atm in aa.DefaultIfEmpty()
                                                                       join b in db.AccountDetailTypeMaster on e.AccountDetailTypeId equals b.AccountDetailTypeId into bb
                                                                       from dtm in bb.DefaultIfEmpty()
                                                                       join b in db.AccountTypeMaster on atm.ParentAccountTypeId equals b.AccountTypeId into cc
                                                                       from tm in cc.DefaultIfEmpty()
                                                                       join ep in db.EquipmentGLCode on e.EquipmentGLCodeId equals ep.ParentGLCodeId into epp
                                                                       from ppq in epp.DefaultIfEmpty()
                                                                       where e.Status == (int)StatusEnum.Active 
                                                                       select new EquipmentGLCodeViewModel()
                                                                       {
                                                                           EquipmentGLCodeId = e.EquipmentGLCodeId,
                                                                           GLCode = e.GLCode,
                                                                           GLName = e.GLName,
                                                                           IsBillable = e.IsBillable,
                                                                           IsReleaseOption = e.IsReleaseOption,
                                                                           IsRentalTracking = e.IsRentalTracking,
                                                                           IsTruckCode = e.IsTruckCode,
                                                                           Note = e.Note,
                                                                           AccountId = e.AccountTypeId,
                                                                           AccountTypeName = atm.AccountTypeName,
                                                                           SubTypeName = atm.IsSubType == true ? tm.AccountTypeName : "",
                                                                           AccountDetailTypeId = e.AccountDetailTypeId,
                                                                           AccountDetailTypeName = dtm.AccountDetailTypeName,
                                                                           IncomeTypeOrExpenseType = atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Income ? IncomeExpenseEnum.Income.ToString() :
                                                                                                     atm.IncomeTypeOrExpenseType.HasValue && atm.IncomeTypeOrExpenseType.Value == (int)IncomeExpenseEnum.Expense ? IncomeExpenseEnum.Expense.ToString() : "",
                                                                           CreatedBy = e.CreatedBy,
                                                                           CreatedDate = e.CreatedDate,
                                                                           UpdatedBy = e.UpdatedBy,
                                                                           UpdatedDate = e.UpdatedDate,
                                                                           Status = e.Status,
                                                                           ApprovedStatus = e.ApprovedStatus,
                                                                           ApprovedBy = e.ApprovedBy,
                                                                           RejectReason = e.RejectReason ?? "",
                                                                           IsSubGLCode=e.IsSubGLCode,
                                                                           ParentGLCodeName=ppq.GLName
                                                                       }).OrderBy(s=>s.GLName);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    employeeGLCode = employeeGLCode.Where(e => e.GLCode.ToLower().Contains(searchTextLower) ||
                                        (e.GLName != null && e.GLName.ToLower().Contains(searchTextLower)) ||
                                        (e.AccountTypeName != null && e.AccountTypeName.ToLower().Contains(searchTextLower)) ||
                                        (e.SubTypeName != null && e.SubTypeName.ToLower().Contains(searchTextLower)) ||
                                        (e.IncomeTypeOrExpenseType != null && e.IncomeTypeOrExpenseType.ToLower().Contains(searchTextLower)) ||
                                        (e.AccountDetailTypeName != null && e.AccountDetailTypeName.ToLower().Contains(searchTextLower))
                                        );
                }
                employeeGLCode = employeeGLCode.ApplyFiltering(searchRequest.request.Filters);
                equipmentGLCodeViewModelData.Total = employeeGLCode.Count();
                employeeGLCode = employeeGLCode.ApplySorting(searchRequest.request.Sorts);
                employeeGLCode = employeeGLCode.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                equipmentGLCodeViewModelData.Data = employeeGLCode.ToList();
                response.Data = equipmentGLCodeViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetAllEquipmentGLCode - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetEquipmentGLCode(string equimentGLCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid equimentId = Guid.Parse(equimentGLCodeId);
                EquipmentGLCodeViewModel equipmentGLCodeViewModel = (from e in db.EquipmentGLCode
                                                                     where e.Status != (int)StatusEnum.Deleted && e.EquipmentGLCodeId == equimentId
                                                                     select new EquipmentGLCodeViewModel()
                                                                     {
                                                                         EquipmentGLCodeId = e.EquipmentGLCodeId,
                                                                         GLCode = e.GLCode,
                                                                         GLName = e.GLName,
                                                                         IsBillable = e.IsBillable,
                                                                         IsReleaseOption = e.IsReleaseOption,
                                                                         IsRentalTracking = e.IsRentalTracking,
                                                                         IsTruckCode = e.IsTruckCode,
                                                                         Note = e.Note,
                                                                         AccountId = e.AccountTypeId,
                                                                         AccountDetailTypeId = e.AccountDetailTypeId,
                                                                         CreatedBy = e.CreatedBy,
                                                                         CreatedDate = e.CreatedDate,
                                                                         UpdatedBy = e.UpdatedBy,
                                                                         UpdatedDate = e.UpdatedDate,
                                                                         Status = e.Status,
                                                                         IsSubGLCode = e.IsSubGLCode,
                                                                         ParentGLCodeId = e.ParentGLCodeId,
                                                                         ApprovedStatus = e.ApprovedStatus,
                                                                         ApprovedBy = e.ApprovedBy,
                                                                         RejectReason = e.RejectReason ?? ""
                                                                     }).FirstOrDefault();
                if (equipmentGLCodeViewModel != null)
                {
                    equipmentGLCodeViewModel.ListOfAccountType = (from atm in db.AccountTypeMaster
                                                                  where atm.Status == (int)StatusEnum.Active
                                                                  orderby atm.AccountTypeName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = atm.AccountTypeName,
                                                                      Value = atm.AccountTypeId.ToString(),
                                                                  }).ToList();
                    equipmentGLCodeViewModel.ListOfAccountDetailType = (from dtm in db.AccountDetailTypeMaster
                                                                        where dtm.Status == (int)StatusEnum.Active
                                                                        && dtm.AccountTypeId == equipmentGLCodeViewModel.AccountId
                                                                        orderby dtm.AccountDetailTypeName ascending
                                                                        select new SelectListItem()
                                                                        {
                                                                            Text = dtm.AccountDetailTypeName,
                                                                            Value = dtm.AccountDetailTypeId.ToString(),
                                                                        }).ToList();
                    equipmentGLCodeViewModel.ListOfGlCode = (from g in db.EquipmentGLCode
                                                             join a in db.AccountTypeMaster on g.AccountTypeId equals a.AccountTypeId into bb
                                                             from at in bb.DefaultIfEmpty()
                                                             where g.Status == (int)StatusEnum.Active && g.EquipmentGLCodeId != equipmentGLCodeViewModel.EquipmentGLCodeId
                                                             orderby g.GLCode ascending
                                                             select new GlCodeSelectListItem()
                                                             {
                                                                 GLCode = g.GLCode + " - " + g.GLName,
                                                                 Id = g.EquipmentGLCodeId,
                                                                 ParentId = g.ParentGLCodeId,
                                                                 AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(at.IncomeTypeOrExpenseType)
                                                             }).ToList();
                    response.Data = equipmentGLCodeViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetEquipmentGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Equipment GLCode failed.";
            }
            return response;
        }

        public async Task<ApiResponseModel> SaveEquipmentGLCode(EquipmentGLCodeViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EquipmentGLCode equipmentGLCode;
                if (request.EquipmentGLCodeId != Guid.Empty)//Update
                {
                    equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == request.EquipmentGLCodeId);
                    equipmentGLCode.UpdatedBy = request.UpdatedBy;
                    equipmentGLCode.UpdatedDate = request.UpdatedDate;
                    db.Entry(equipmentGLCode).State = EntityState.Modified;
                }
                else //Insert
                {
                    equipmentGLCode = new EquipmentGLCode
                    {
                        EquipmentGLCodeId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.EquipmentGLCode.Add(equipmentGLCode);
                }
                equipmentGLCode.GLCode = request.GLCode;
                equipmentGLCode.IsBillable = request.IsBillable;
                equipmentGLCode.IsReleaseOption = request.IsReleaseOption;
                equipmentGLCode.IsRentalTracking = request.IsRentalTracking;
                equipmentGLCode.IsTruckCode = request.IsTruckCode;
                equipmentGLCode.Note = request.Note;
                equipmentGLCode.GLName = request.GLName;
                equipmentGLCode.AccountTypeId = request.AccountId;
                equipmentGLCode.AccountDetailTypeId = request.AccountDetailTypeId;
                equipmentGLCode.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                equipmentGLCode.IsSubGLCode = request.IsSubGLCode;
                equipmentGLCode.ParentGLCodeId = request.ParentGLCodeId;
                db.SaveChanges();


                response.Message = $"GL Code {CommonString.SaveMsg}";
                response.Data = equipmentGLCode.EquipmentGLCodeId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.GLCodeApproval, equipmentGLCode.EquipmentGLCodeId.ToString(), request.EquipmentGLCodeId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.EquipmentGLCodeId == Guid.Empty ? false : true);

                //-- GL Code Approved then SYNC in Bill.Com & QuickBook --//

                ////bool IsSyncWithQuickbook = false;
                ////string SyncGlCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbGLCode")?.Value;
                ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncGlCode) ?
                ////                        bool.Parse(SyncGlCode) : false;
                ////if (IsSyncWithQuickbook)
                ////{
                ////    _quickbookRepository.SyncGLCodeWithQuickBooks(equipmentGLCode);
                ////}
                ////bool IsSyncWithglcode = false;
                ////string Syncglcode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCGlCode")?.Value;
                ////IsSyncWithglcode = !string.IsNullOrEmpty(Syncglcode) ?
                ////                        bool.Parse(Syncglcode) : false;
                ////if (IsSyncWithglcode)
                ////{

                ////    var glCodeApiResponse = await _BillDotComRepository.GLCodesSaveBillCom(request, equipmentGLCode.BillComId);
                ////    if (string.IsNullOrEmpty(glCodeApiResponse?.response_data?.error_message))
                ////    {
                ////        equipmentGLCode.BillComId = glCodeApiResponse?.response_data.id;
                ////        db.SaveChanges();
                ////    }
                ////}
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmployeeTitleRepo SaveEquipmentGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GL Code {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        public async Task<ApiResponseModel> DeleteEquipmentGLCode(string equimentGLCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.ItemCode.Count(p => p.Status != (int)StatusEnum.Deleted && p.GLCodeIdExpense.ToString() == equimentGLCodeId || p.GLCodeIdIncome.ToString() == equimentGLCodeId);
                if (usedCount > 0)
                    message = "Item Code";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete EquipmentGLCode because it is already used in {message}.";
                    return response;
                }

                EquipmentGLCode equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId.ToString() == equimentGLCodeId);
                if (equipmentGLCode != null)
                {
                    equipmentGLCode.Status = (int)StatusEnum.Deleted;
                    db.Entry(equipmentGLCode).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"GL Code {CommonString.DeleteMsg}";
                    response.Data = equipmentGLCode.EquipmentGLCodeId;

                    bool IsSyncWithQuickbook = false;
                    string SyncGlCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbGLCode")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncGlCode) ?
                                            bool.Parse(SyncGlCode) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookAccount(equipmentGLCode.QuickBookId);
                    }

                    bool IsSyncWithglcode = false;
                    string Syncglcode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCGlCode")?.Value;
                    IsSyncWithglcode = !string.IsNullOrEmpty(Syncglcode) ?
                                            bool.Parse(Syncglcode) : false;
                    if (IsSyncWithglcode)
                    {
                        await _BillDotComRepository.GLCodesDeleteBillCom(equipmentGLCode.BillComId);
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo DeleteEquipmentGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        
        public async Task<ApiResponseModel> AllDeleteEquipmentGLCode(List<Guid> GlIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                foreach (var id in GlIds)
                {

                    string equimentGLCodeId = id.ToString();
                    usedCount = db.ItemCode.Count(p => p.Status != (int)StatusEnum.Deleted && p.GLCodeIdExpense.ToString() == equimentGLCodeId || p.GLCodeIdIncome.ToString() == equimentGLCodeId);
                    if (usedCount > 0)
                        message = "Item Code";
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete EquipmentGLCode because it is already used in {message}.";
                       
                    }

                    EquipmentGLCode equipmentGLCode = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId.ToString() == equimentGLCodeId);
                    if (equipmentGLCode != null)
                    {
                        equipmentGLCode.Status = (int)StatusEnum.Deleted;
                        db.Entry(equipmentGLCode).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = equipmentGLCode.EquipmentGLCodeId;

                        bool IsSyncWithQuickbook = false;
                        string SyncGlCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbGLCode")?.Value;
                        IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncGlCode) ?
                                                bool.Parse(SyncGlCode) : false;
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookAccount(equipmentGLCode.QuickBookId);
                        }

                        bool IsSyncWithglcode = false;
                        string Syncglcode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCGlCode")?.Value;
                        IsSyncWithglcode = !string.IsNullOrEmpty(Syncglcode) ?
                                                bool.Parse(Syncglcode) : false;
                        if (IsSyncWithglcode)
                        {
                            await _BillDotComRepository.GLCodesDeleteBillCom(equipmentGLCode.BillComId);
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"GL Code {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo DeleteEquipmentGLCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateEquipmentGLCode(string GLCode, string GLName, Guid equimentGLCodeId)
        {
            try
            {
                bool Isdup = false;
                if (equimentGLCodeId != Guid.Empty)
                    Isdup = db.EquipmentGLCode.Any(p => p.GLCode == GLCode && p.EquipmentGLCodeId != equimentGLCodeId && p.Status != (int)StatusEnum.Deleted); //&& p.GLName == GLName
                else
                    Isdup = db.EquipmentGLCode.Any(p => p.GLCode == GLCode && p.Status != (int)StatusEnum.Deleted); //&& p.GLName == GLName
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo IsDuplicateEquipmentGLCode - {ex}");
                return false;
            }
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EquipmentGLCodeViewModel equipmentGLCodeViewModel = new EquipmentGLCodeViewModel
                {
                    ListOfAccountType = (from atm in db.AccountTypeMaster
                                         where atm.Status == (int)StatusEnum.Active
                                         orderby atm.AccountTypeName ascending
                                         select new SelectListItem()
                                         {
                                             Text = atm.AccountTypeName,
                                             Value = atm.AccountTypeId.ToString(),
                                         }).ToList(),
                    ListOfGlCode = (from g in db.EquipmentGLCode
                                    join a in db.AccountTypeMaster on g.AccountTypeId equals a.AccountTypeId into bb
                                    from at in bb.DefaultIfEmpty()
                                    where g.Status == (int)StatusEnum.Active
                                    orderby g.GLCode ascending
                                    select new GlCodeSelectListItem()
                                    {
                                        GLCode = g.GLCode + " - " + g.GLName,
                                        Id = g.EquipmentGLCodeId,
                                        ParentId = g.ParentGLCodeId,
                                        AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(at.IncomeTypeOrExpenseType)
                                    }).ToList()
                };
                if (equipmentGLCodeViewModel.ListOfAccountType != null)
                {
                    response.Data = equipmentGLCodeViewModel;
                    response.Message = "Add Success.";
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Add failed.";
            }
            return response;
        }

        public ApiResponseModel AddGLcodeForBill()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                EquipmentGLCodeViewModel equipmentGLCodeViewModel = new EquipmentGLCodeViewModel
                {
                    ListOfAccountType = (from atm in db.AccountTypeMaster
                                         where atm.Status == (int)StatusEnum.Active && atm.IncomeTypeOrExpenseType == (int)IncomeExpenseEnum.Expense
                                         orderby atm.AccountTypeName ascending
                                         select new SelectListItem()
                                         {
                                             Text = atm.AccountTypeName,
                                             Value = atm.AccountTypeId.ToString(),
                                         }).ToList()
                };
                if (equipmentGLCodeViewModel.ListOfAccountType != null)
                {
                    response.Data = equipmentGLCodeViewModel;
                    response.Message = "Add Success.";
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Add failed.";
            }
            return response;
        }

        public ApiResponseModel GetAllAccountType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfAccountType = (from gl in db.EquipmentGLCode
                                         join u in db.AccountTypeMaster on gl.AccountTypeId equals u.AccountTypeId
                                         where gl.Status != (int)StatusEnum.Deleted
                                         orderby u.AccountTypeName ascending
                                         select new SelectListItem()
                                         {
                                             Text = u.AccountTypeName,
                                             Value = u.AccountTypeId.ToString(),
                                         }).Distinct().ToList();

                if (ListOfAccountType == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfAccountType;
                    response.Message = "AccountTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetAllAccountType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllAccountSubType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfAccountSubType = (from e in db.EquipmentGLCode
                                            join a in db.AccountTypeMaster on e.AccountTypeId equals a.AccountTypeId into aa
                                            from atm in aa.DefaultIfEmpty()
                                            join b in db.AccountTypeMaster on atm.ParentAccountTypeId equals b.AccountTypeId into cc
                                            from tm in cc.DefaultIfEmpty()
                                            where e.Status != (int)StatusEnum.Deleted
                                            select new SelectListItem()
                                            {
                                                Text = atm.IsSubType == true ? tm.AccountTypeName : "",
                                            }).Distinct().ToList();
                ListOfAccountSubType = ListOfAccountSubType.Where(p => p.Text != null && !string.IsNullOrWhiteSpace(p.Text)).Distinct().ToList();
                if (ListOfAccountSubType == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfAccountSubType;
                    response.Message = "AccountTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetAllAccountType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllAccountDetailType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfAccountDetailType = (from gl in db.EquipmentGLCode
                                               join u in db.AccountDetailTypeMaster on gl.AccountDetailTypeId equals u.AccountDetailTypeId
                                               where gl.Status != (int)StatusEnum.Deleted
                                               orderby u.AccountDetailTypeName ascending
                                               select new SelectListItem()
                                               {
                                                   Text = u.AccountDetailTypeName,
                                                   Value = u.AccountDetailTypeId.ToString(),
                                               }).Distinct().ToList();

                if (ListOfAccountDetailType == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfAccountDetailType;
                    response.Message = "AccountDetailTypeList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetAllAccountDetailType - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AccountDetailTypeList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.EquipmentGLCode
                                        where a.Status != (int)StatusEnum.Deleted && a.ApprovedBy != null
                                        group a by a.ApprovedBy into g
                                        select new SelectListItem()
                                        {
                                            Text = g.Key,
                                            Value = g.Key.ToString(),
                                        }).Distinct().ToList();

                if (ListOfSupervisor == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfSupervisor;
                    response.Message = "ApproveByList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    EquipmentGLCode po = db.EquipmentGLCode.FirstOrDefault(p => p.EquipmentGLCodeId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.GLCodeApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.GLName;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ImportExcelSave(List<EquipmentGLCodeImportViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable GLCModelListdt = _CommonRepo.ToDataTable(request.Select(p => new
                {
                    p.GLName,
                    p.GLCode,
                    p.AccountTypeName,
                    p.AccountDetailTypeName,
                    p.IsSubGLCode,
                    p.ParentGLCodeName,
                    p.IsBillable,
                    p.IsReleaseOption,
                    p.IsRentalTracking,
                    p.IsTruckCode,
                    p.Note
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<EquipmentGLCodeImportViewModel> model = new List<EquipmentGLCodeImportViewModel>();
                db.LoadStoredProc("dbo.SP_ImportGLcode", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@GLCodesListData", GLCModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<EquipmentGLCodeImportViewModel>().ToList();
                   });
                response.Data = model;
                response.Message = $"GL Code {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"EquipmentGLCodeRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"EquipmentGLCodeRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }
    }
}
