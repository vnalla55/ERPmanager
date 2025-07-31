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
    public interface IItemClassRepo
    {
        /// <summary>
        /// Get all item class from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllItemClass(SearchRequestModel searchRequest);

        /// <summary>
        /// Get afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="itemClassId">The ItemClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemClass(long itemClassId);

        /// <summary>
        /// Insert or update item class in database.
        /// </summary>
        /// <param name="request"><see cref="ItemClassViewModel"/>The ItemClass model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> SaveItemClass(ItemClassViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete item class by perticular item class id from database.
        /// </summary>
        /// <param name="itemClassId">The ItemClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> DeleteItemClass(long itemClassId);
        Task<ApiResponseModel> AllDelete(List<long> ids);

        /// <summary>
        /// Check item class duplicate exist or not in database
        /// </summary>
        /// <param name="itemClassName">The Item class name identifier.</param>
        /// <param name="itemClassId">The lease ItemClass identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateItemClass(string itemClassName, long itemClassId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel Add();

        /// <summary>
        /// Fill item class based on category.
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        ApiResponseModel FillItemClassByCategoryId();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class ItemClassRepo : IItemClassRepo
    {
        private readonly ILogger<ItemClassRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly IBillDotComRepository _BillDotComRepository;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ItemClassRepo(ILogger<ItemClassRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IQuickbookRepository quickbookRepository, IBillDotComRepository billDotComRepository, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _quickbookRepository = quickbookRepository;
            _BillDotComRepository = billDotComRepository;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllItemClass(SearchRequestModel searchRequest)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemClassEntities = db.ItemClass
                                          .Where(e => e.Status != (int)StatusEnum.Deleted)
                                          .OrderBy(e => e.ItemClassName)
                                          .ToList(); // Materialize here

                var branchMappings = db.ItemClassBranchMapping
                                       .Join(db.BranchLocation,
                                             map => map.BranchId,
                                             branch => branch.BranchId,
                                             (map, branch) => new { map.ItemClassId, branch.BranchLocationName })
                                       .ToList();

                var jobTypeMappings = db.ItemClassJobClassTypeMappings
                                        .Join(db.JobClassType,
                                              map => map.JobClassTypeId,
                                              job => job.JobClassTypeId,
                                              (map, job) => new { map.ItemClassId, job.JobClassTypeName })
                                        .ToList();

                List<ItemClassViewModel> itemClassViewModelList = itemClassEntities
                    .Select(e => new ItemClassViewModel
                    {
                        ItemClassId = e.ItemClassId,
                        ItemClassName = e.ItemClassName,
                        SystemUseNo = e.SystemUseNo,
                        CreatedBy = e.CreatedBy,
                        CreatedDate = e.CreatedDate,
                        UpdatedBy = e.UpdatedBy,
                        UpdatedDate = e.UpdatedDate,
                        Status = e.Status,
                        ApprovedStatus = e.ApprovedStatus,
                        ApprovedBy = e.ApprovedBy,
                        RejectReason = e.RejectReason ?? "",
                        BranchesName = string.Join(", ", branchMappings
                            .Where(b => b.ItemClassId == e.ItemClassId)
                            .Select(b => b.BranchLocationName)),
                        JobTypesName = string.Join(", ", jobTypeMappings
                            .Where(j => j.ItemClassId == e.ItemClassId)
                            .Select(j => j.JobClassTypeName))
                    }).ToList();

                // Apply search and filtering
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    itemClassViewModelList = itemClassViewModelList
                        .Where(e => e.ItemClassName.ToLower().Contains(searchRequest.searchText.ToLower()))
                        .ToList();
                }

                var total = itemClassViewModelList.Count;
                itemClassViewModelList = itemClassViewModelList
                    .AsQueryable()
                    .ApplySorting(searchRequest.request.Sorts)
                    .ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize)
                    .ToList();

                response.Data = new ItemClassViewModelData
                {
                    Total = total,
                    Data = itemClassViewModelList
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo GetAllItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                return response;
            }
        }
        public ApiResponseModel GetItemClass(long itemClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemClassViewModel itemClassViewModel = (from ic in db.ItemClass
                                                         where ic.Status != (int)StatusEnum.Deleted
                                                         && ic.ItemClassId == itemClassId
                                                         select new ItemClassViewModel()
                                                         {
                                                             ItemClassId = ic.ItemClassId,
                                                             ItemClassName = ic.ItemClassName,
                                                             SystemUseNo = ic.SystemUseNo,
                                                             CreatedBy = ic.CreatedBy,
                                                             CreatedDate = ic.CreatedDate,
                                                             UpdatedBy = ic.UpdatedBy,
                                                             UpdatedDate = ic.UpdatedDate,
                                                             Status = ic.Status,
                                                             ApprovedStatus = ic.ApprovedStatus,
                                                             ApprovedBy = ic.ApprovedBy,
                                                             RejectReason = ic.RejectReason ?? ""
                                                         }).FirstOrDefault();
                if (itemClassViewModel != null)
                {
                    itemClassViewModel.ListOfCategory = (from sm in db.ItemCategory
                                                         where sm.Status == (int)StatusEnum.Active
                                                         orderby sm.ItemCategoryName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = sm.ItemCategoryName,
                                                             Value = sm.ItemCategoryId.ToString(),
                                                         }).ToList();
                    itemClassViewModel.BranchsIds = (from am in db.ItemClassBranchMapping
                                                     where am.ItemClassId == itemClassViewModel.ItemClassId
                                                     select am.BranchId).ToList();
                    itemClassViewModel.ListOfBranchs = (from lm in db.BranchLocation
                                                        join b in db.BranchLocation on lm.BranchId equals b.BranchId
                                                        where b.Status == (int)StatusEnum.Active
                                                        select new SelectListItem()
                                                        {
                                                            Text = b.BranchLocationName,
                                                            Value = lm.BranchId.ToString(),
                                                        }).ToList();

                    itemClassViewModel.JobClassTypeIds = db.ItemClassJobClassTypeMappings
                    .Where(x => x.ItemClassId == itemClassViewModel.ItemClassId)
                    .Select(x => x.JobClassTypeId).ToList();
                    itemClassViewModel.ListOfJobClassTypes = (from jct in db.JobClassType
                                                              where jct.Status == (int)StatusEnum.Active
                                                              orderby jct.JobClassTypeName
                                                              select new SelectListItem
                                                              {
                                                                  Text = jct.JobClassTypeName,
                                                                  Value = jct.JobClassTypeId.ToString(),
                                                                  Selected = itemClassViewModel.JobClassTypeIds.Contains(jct.JobClassTypeId)
                                                              }).ToList();
                    foreach (long selectedValue in itemClassViewModel.BranchsIds)
                    {
                        foreach (SelectListItem item in itemClassViewModel.ListOfBranchs)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    response.Data = itemClassViewModel;
                    response.Message = "GetItemClass successfully";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo GetItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetItemClass failed.";
            }
            return response;
        }
        public async Task<ApiResponseModel> SaveItemClass(ItemClassViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemClass itemclass;
                if (request.ItemClassId > 0) // Update
                {
                    itemclass = db.ItemClass.FirstOrDefault(p => p.ItemClassId == request.ItemClassId);
                    itemclass.UpdatedBy = request.UpdatedBy;
                    itemclass.UpdatedDate = request.UpdatedDate;
                    db.Entry(itemclass).State = EntityState.Modified;

                    #region Delete & Insert BranchMapping
                    var oldBranchMappingList = db.ItemClassBranchMapping.Where(p => p.ItemClassId == itemclass.ItemClassId).ToList();
                    if (oldBranchMappingList.Any())
                        db.ItemClassBranchMapping.RemoveRange(oldBranchMappingList);

                    if (request.BranchsIds != null && request.BranchsIds.Any())
                    {
                        var newBranchMappings = request.BranchsIds.Select(p => new ItemClassBranchMapping
                        {
                            ItemClassId = itemclass.ItemClassId,
                            BranchId = p,
                        }).ToList();

                        db.ItemClassBranchMapping.AddRange(newBranchMappings);
                    }
                    #endregion

                    #region Delete & Insert JobClassType Mapping
                    var oldJobTypeMappings = db.ItemClassJobClassTypeMappings
                        .Where(p => p.ItemClassId == itemclass.ItemClassId)
                        .ToList();

                    if (oldJobTypeMappings.Any())
                        db.ItemClassJobClassTypeMappings.RemoveRange(oldJobTypeMappings);

                    if (request.JobClassTypeIds != null && request.JobClassTypeIds.Any())
                    {
                        var newJobTypeMappings = request.JobClassTypeIds.Select(jct => new ItemClassJobClassTypeMapping
                        {
                            ItemClassId = itemclass.ItemClassId,
                            JobClassTypeId = jct
                        }).ToList();

                        db.ItemClassJobClassTypeMappings.AddRange(newJobTypeMappings);
                    }
                    #endregion
                }
                else // Insert
                {
                    itemclass = new ItemClass
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.ItemClass.Add(itemclass);
                }

                itemclass.ItemClassName = request.ItemClassName;
                itemclass.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();

                if (request.ItemClassId == 0)
                {
                    #region Insert BranchMapping after getting new ItemClassId
                    if (request.BranchsIds != null && request.BranchsIds.Any())
                    {
                        var newBranchMappings = request.BranchsIds.Select(p => new ItemClassBranchMapping
                        {
                            ItemClassId = itemclass.ItemClassId,
                            BranchId = p,
                        }).ToList();

                        db.ItemClassBranchMapping.AddRange(newBranchMappings);
                    }
                    #endregion

                    #region Insert JobClassType Mapping after insert
                    if (request.JobClassTypeIds != null && request.JobClassTypeIds.Any())
                    {
                        var newJobTypeMappings = request.JobClassTypeIds.Select(jct => new ItemClassJobClassTypeMapping
                        {
                            ItemClassId = itemclass.ItemClassId,
                            JobClassTypeId = jct
                        }).ToList();

                        db.ItemClassJobClassTypeMappings.AddRange(newJobTypeMappings);
                    }
                    #endregion

                    db.SaveChanges();
                }

                response.Message = $"Item Class {CommonString.SaveMsg}";
                response.Data = itemclass.ItemClassId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(
                    CommonString.AddItemClassApproval,
                    itemclass.ItemClassId.ToString(),
                    request.ItemClassId != 0 ? request.UpdatedBy.Value : request.CreatedBy,
                    changesMadeBy,
                    request.ItemClassId != 0
                );
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo SaveItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public bool IsDuplicateItemClass(string itemClassName, long itemClassId)
        {
            try
            {
                bool Isdup = false;
                if (itemClassId > 0)
                    Isdup = db.ItemClass.Any(p => p.Status == (int)StatusEnum.Active && p.ItemClassName == itemClassName && p.ItemClassId != itemClassId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.ItemClass.Any(p => p.Status == (int)StatusEnum.Active && p.ItemClassName == itemClassName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo IsDuplicateItemClass - {ex}");
                return false;
            }
        }

        public async Task<ApiResponseModel> DeleteItemClass(long itemClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemClass itemClass = await db.ItemClass.FirstOrDefaultAsync(p => p.ItemClassId == itemClassId);
                if (itemClass != null)
                {
                    #region Delete   BranchLocationCustomerMapping

                    List<ItemClassBranchMapping> oldcustrepBranchMappingList = db.ItemClassBranchMapping.Where(p => p.ItemClassId.ToString() == itemClassId.ToString()).ToList();
                    if (oldcustrepBranchMappingList != null && oldcustrepBranchMappingList.Count > 0)
                    {
                        db.ItemClassBranchMapping.RemoveRange(oldcustrepBranchMappingList);
                    }
                    #endregion

                    itemClass.Status = (int)StatusEnum.Deleted;
                    db.Entry(itemClass).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Item Class {CommonString.DeleteMsg}";
                    response.Data = itemClass.ItemClassId;

                    bool IsSyncWithQuickbook = false;
                    string SyncItemClass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemClass")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemClass) ?
                                            bool.Parse(SyncItemClass) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookItemClass(itemClass.QuickBookId);
                    }

                    bool IsSyncWithitemclass = false;
                    string Syncglitemclass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCItemClass")?.Value;
                    IsSyncWithitemclass = !string.IsNullOrEmpty(Syncglitemclass) ?
                                            bool.Parse(Syncglitemclass) : false;
                    if (IsSyncWithitemclass)
                    {
                        await _BillDotComRepository.ItemClassesDeleteBillCom(itemClass.BillComId);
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
                _logger.LogError($"ItemClassRepo DeleteItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public async Task<ApiResponseModel> AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsSyncWithQuickbook = false;
                string SyncItemClass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemClass")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemClass) ?
                                        bool.Parse(SyncItemClass) : false;

                bool IsSyncWithitemclass = false;
                string Syncglitemclass = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToBDCItemClass")?.Value;
                IsSyncWithitemclass = !string.IsNullOrEmpty(Syncglitemclass) ?
                                        bool.Parse(Syncglitemclass) : false;
                foreach (var itemClassId in ids)
                {


                    ItemClass itemClass = await db.ItemClass.FirstOrDefaultAsync(p => p.ItemClassId == itemClassId);
                    if (itemClass != null)
                    {
                        #region Delete   BranchLocationCustomerMapping

                        List<ItemClassBranchMapping> oldcustrepBranchMappingList = db.ItemClassBranchMapping.Where(p => p.ItemClassId.ToString() == itemClassId.ToString()).ToList();
                        if (oldcustrepBranchMappingList != null && oldcustrepBranchMappingList.Count > 0)
                        {
                            db.ItemClassBranchMapping.RemoveRange(oldcustrepBranchMappingList);
                        }
                        #endregion

                        itemClass.Status = (int)StatusEnum.Deleted;
                        db.Entry(itemClass).State = EntityState.Modified;
                        db.SaveChanges();

                        response.Data = itemClass.ItemClassId;
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookItemClass(itemClass.QuickBookId);
                        }
                        if (IsSyncWithitemclass)
                        {
                            await _BillDotComRepository.ItemClassesDeleteBillCom(itemClass.BillComId);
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
                    response.Message = $"Item Class {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo DeleteItemClass - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemClassViewModel itemClassViewModel = new ItemClassViewModel
                {
                    ListOfCategory = (from sm in db.ItemCategory
                                      where sm.Status == (int)StatusEnum.Active
                                      orderby sm.ItemCategoryName ascending
                                      select new SelectListItem()
                                      {
                                          Text = sm.ItemCategoryName,
                                          Value = sm.ItemCategoryId.ToString(),
                                      }).ToList(),
                    ListOfBranchs = (from sm in db.BranchLocation
                                     where sm.Status == (int)StatusEnum.Active
                                     orderby sm.BranchLocationName ascending
                                     select new SelectListItem()
                                     {
                                         Text = sm.BranchLocationName,
                                         Value = sm.BranchId.ToString(),
                                     }).ToList(),
                    ListOfJobClassTypes = (from jct in db.JobClassType
                                           where jct.Status == (int)StatusEnum.Active
                                           orderby jct.JobClassTypeName
                                           select new SelectListItem
                                           {
                                               Text = jct.JobClassTypeName,
                                               Value = jct.JobClassTypeId.ToString()
                                           }).ToList()
                };
                if (itemClassViewModel != null)
                {
                    response.Data = itemClassViewModel;
                    response.Message = "Add successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add failed.";
            }
            return response;
        }

        public ApiResponseModel FillItemClassByCategoryId()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> itemclassList = (from ic in db.ItemClass
                                                      where ic.Status == (int)StatusEnum.Active
                                                      orderby ic.ItemClassName ascending
                                                      select new SelectListItem
                                                      {
                                                          Text = ic.ItemClassName,
                                                          Value = ic.ItemClassId.ToString()
                                                      }).ToList();
                if (itemclassList != null)
                {
                    response.Data = itemclassList;
                    response.Message = "FillItemClassByCategoryId Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemClassRepo FillItemClassByCategoryId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillItemClassByCategoryId failed.";
            }
            return response;
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.ItemClass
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
                _logger.LogError($"ItemClassRepo GetApproveBy - {ex}");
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

                foreach (var itemId in request.IdsLong)
                {

                    ItemClass po = db.ItemClass.FirstOrDefault(p => p.ItemClassId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = Guid.Empty;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;
                    arvm.IdLong = itemId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.AddItemClassApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = Guid.Empty;
                    jtmv.Name = po.ItemClassName;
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
                _logger.LogError($"ItemClassRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

    }
}
