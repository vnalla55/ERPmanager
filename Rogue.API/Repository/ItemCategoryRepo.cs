using Intuit.Ipp.Data;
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
using SendGrid.Helpers.Mail;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IItemCategoryRepo
    {
        /// <summary>
        /// Get all item category from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllItemCategory(SearchRequestModel searchRequest);

        /// <summary>
        /// Get item category by perticular item category id from database.
        /// </summary>
        /// <param name="itemCategoryId">The ItemCategory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemCategory(long itemCategoryId);

        /// <summary>
        /// Insert or update item category in database.
        /// </summary>
        /// <param name="request"><see cref="ItemCategoryViewModel"/>The ItemCategory model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveItemCategory(ItemCategoryViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete item category by perticular afe number id from database.
        /// </summary>
        /// <param name="itemCategoryId">The ItemCategory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteItemCategory(long itemCategoryId);
        ApiResponseModel AllDelete(List<long> ids);

        /// <summary>
        /// Check item category duplicate exist or not in database
        /// </summary>
        /// <param name="itemCategoryName">The item category name identifier.</param>
        /// <param name="itemCategoryId">The Item Category identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateItemCategory(string itemCategoryName, long itemCategoryId);

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel Add();
        ApiResponseModel FillItemCategoryByGlCode(Guid glCodeId);
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
        Task<ApiResponseModel> ImportExcelSave(List<ItemCategoryExcelViewModel> request, Guid adminUserId, string changesMadeby);
        List<ItemCategoryFlatModel> GetAllCategoriesFlat();
        bool IsDuplicateItemCategoryHierarchyLevel(string name, long itemCategoryId, long? parentCategoryId);
    }

    public class ItemCategoryRepo : IItemCategoryRepo
    {
        private readonly ILogger<ItemCategoryRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public ItemCategoryRepo(ILogger<ItemCategoryRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllItemCategory(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ItemCategoryViewModelData itemCategoryViewModelData = new ItemCategoryViewModelData();
                IQueryable<ItemCategoryViewModel> itemCategoryViewModel = (from e in db.ItemCategory
                                                                               //join p in db.ItemCategory on e.ItemCategoryId equals p.ParentCategoryId into pc
                                                                               //from pct in pc.DefaultIfEmpty()
                                                                           where e.Status != (int)StatusEnum.Deleted
                                                                           orderby e.ItemCategoryName
                                                                           select new ItemCategoryViewModel()
                                                                           {
                                                                               ItemCategoryId = e.ItemCategoryId,
                                                                               ItemCategoryName = e.ItemCategoryName,
                                                                               CategoryDescription = e.CategoryDescription,
                                                                               CreatedBy = e.CreatedBy,
                                                                               CreatedDate = e.CreatedDate,
                                                                               UpdatedBy = e.UpdatedBy,
                                                                               UpdatedDate = e.UpdatedDate,
                                                                               Status = e.Status,
                                                                               ApprovedStatus = e.ApprovedStatus,
                                                                               ApprovedBy = e.ApprovedBy,
                                                                               RejectReason = e.RejectReason ?? "",
                                                                               IsSubCategory = e.IsSubCategory,
                                                                               ParentCategoryName = (from parent in db.ItemCategory
                                                                                                     where parent.ItemCategoryId == e.ParentCategoryId
                                                                                                     select parent.ItemCategoryName).FirstOrDefault() ?? ""
                                                                           }).OrderBy(s => s.ItemCategoryName);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    itemCategoryViewModel = itemCategoryViewModel.Where(e => e.ItemCategoryName.ToLower().Contains(searchRequest.searchText.ToLower())
                    || e.CategoryDescription.ToLower().Contains(searchRequest.searchText.ToLower()));
                }
                itemCategoryViewModel = itemCategoryViewModel.ApplyFiltering(searchRequest.request.Filters);
                itemCategoryViewModelData.Total = itemCategoryViewModel.Count();
                itemCategoryViewModel = itemCategoryViewModel.ApplySorting(searchRequest.request.Sorts);
                itemCategoryViewModel = itemCategoryViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                itemCategoryViewModelData.Data = itemCategoryViewModel.ToList();
                response.Data = itemCategoryViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo GetAllItemCategory - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetItemCategory(long itemCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCategoryViewModel itemCategoryViewModel = (from a in db.ItemCategory
                                                               where a.Status != (int)StatusEnum.Deleted
                                                               && a.ItemCategoryId == itemCategoryId
                                                               select new ItemCategoryViewModel()
                                                               {
                                                                   ItemCategoryId = a.ItemCategoryId,
                                                                   ItemCategoryName = a.ItemCategoryName,
                                                                   CategoryDescription = a.CategoryDescription,
                                                                   CreatedBy = a.CreatedBy,
                                                                   CreatedDate = a.CreatedDate,
                                                                   UpdatedBy = a.UpdatedBy,
                                                                   UpdatedDate = a.UpdatedDate,
                                                                   Status = a.Status,
                                                                   ApprovedStatus = a.ApprovedStatus,
                                                                   ApprovedBy = a.ApprovedBy,
                                                                   RejectReason = a.RejectReason ?? "",
                                                                   GLCodeId = a.GLCodeId,
                                                                   IsSubCategory = a.IsSubCategory,
                                                                   ParentCategoryId = a.ParentCategoryId
                                                               }).FirstOrDefault();
                if (itemCategoryViewModel != null)
                {
                    //itemCategoryViewModel.ListOfGlCode = (from g in db.EquipmentGLCode
                    //                                      join a in db.AccountTypeMaster on g.AccountTypeId equals a.AccountTypeId into bb
                    //                                      from at in bb.DefaultIfEmpty()
                    //                                      where g.Status == (int)StatusEnum.Active
                    //                                      orderby g.GLCode ascending
                    //                                      select new GlCodeSelectListItem()
                    //                                      {
                    //                                          GLCode = g.GLCode + " - " + g.GLName,
                    //                                          Id = g.EquipmentGLCodeId,
                    //                                          ParentId = g.ParentGLCodeId,
                    //                                          AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(at.IncomeTypeOrExpenseType)
                    //                                      }).ToList();
                    itemCategoryViewModel.ListOfCategory = (from g in db.ItemCategory
                                                                //join b in db.ItemCategory on g.ItemCategoryId equals b.ParentCategoryId into bb
                                                                //from subcat in bb.DefaultIfEmpty()
                                                            where g.Status == (int)StatusEnum.Active
                                                            orderby g.ItemCategoryName ascending
                                                            select new CategorySelectListItem()
                                                            {
                                                                CategoryName = g.ItemCategoryName,
                                                                Id = g.ItemCategoryId,
                                                                ParentId = g.ParentCategoryId,
                                                                ParentCategoryName = g.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == g.ParentCategoryId).ItemCategoryName : string.Empty,
                                                            }).ToList();
                    response.Data = itemCategoryViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo GetItemCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveItemCategory(ItemCategoryViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCategory itemCategory;
                if (request.ItemCategoryId > 0)//Update
                {
                    itemCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == request.ItemCategoryId);
                    itemCategory.UpdatedBy = request.UpdatedBy;
                    itemCategory.UpdatedDate = request.UpdatedDate;
                    db.Entry(itemCategory).State = EntityState.Modified;
                }
                else //Insert
                {
                    itemCategory = new ItemCategory
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.ItemCategory.Add(itemCategory);
                }
                itemCategory.ItemCategoryName = request.ItemCategoryName;
                itemCategory.CategoryDescription = request.CategoryDescription;
                itemCategory.GLCodeId = request.GLCodeId;
                itemCategory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                itemCategory.IsSubCategory = request.IsSubCategory;
                itemCategory.ParentCategoryId = request.ParentCategoryId;
                itemCategory.FullyQualifiedCategoryName = GetFullyQualifiedCategoryName(itemCategory);
                db.SaveChanges();
                response.Message = $"Item Category {CommonString.SaveMsg}";
                response.Data = itemCategory.ItemCategoryId;

                ////bool IsSyncWithQuickbook = false;
                ////string SyncItemCategory = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCategory")?.Value;
                ////IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCategory) ?
                ////                        bool.Parse(SyncItemCategory) : false;
                ////if (IsSyncWithQuickbook)
                ////{
                ////    _quickbookRepository.SyncItemCategoryWithQuickBooks(itemCategory);
                ////}


                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ItemCategoryApproval, itemCategory.ItemCategoryId.ToString(), request.ItemCategoryId != 0 ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ItemCategoryId == 0 ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo SaveItemCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        private string GetFullyQualifiedCategoryName(ItemCategory category)
        {
            List<string> categoryNames = new List<string>();
            long? currentCategoryId = category.ParentCategoryId;

            // Traverse parent categories first
            while (currentCategoryId.HasValue)
            {
                var parentCategory = db.ItemCategory
                    .FirstOrDefault(c => c.ItemCategoryId == currentCategoryId.Value);

                if (parentCategory != null)
                {
                    categoryNames.Insert(0, parentCategory.ItemCategoryName);
                    currentCategoryId = parentCategory.ParentCategoryId;
                }
                else
                {
                    break;
                }
            }

            categoryNames.Add(category.ItemCategoryName);
            return string.Join(":", categoryNames);
        }

        public bool IsDuplicateItemCategory(string itemCategoryName, long itemCategoryId)
        {
            try
            {
                bool Isdup = false;
                if (itemCategoryId > 0)
                    Isdup = db.ItemCategory.Any(p => p.Status == (int)StatusEnum.Active && p.ItemCategoryName == itemCategoryName && p.ItemCategoryId != itemCategoryId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.ItemCategory.Any(p => p.Status == (int)StatusEnum.Active && p.ItemCategoryName == itemCategoryName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo IsDuplicateItemCategory - {ex}");
                return false;
            }
        }

        public ApiResponseModel DeleteItemCategory(long itemCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCategory itemCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemCategoryId);
                if (itemCategory != null)
                {
                    itemCategory.Status = (int)StatusEnum.Deleted;
                    db.Entry(itemCategory).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Item Category {CommonString.DeleteMsg}";
                    response.Data = itemCategory.ItemCategoryId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo DeleteItemCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel AllDelete(List<long> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                foreach (var itemCategoryId in ids)
                {
                    ItemCategory itemCategory = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemCategoryId);
                    if (itemCategory != null)
                    {
                        itemCategory.Status = (int)StatusEnum.Deleted;
                        db.Entry(itemCategory).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = itemCategory.ItemCategoryId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"Item Category {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo DeleteItemCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.ItemCategory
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
                _logger.LogError($"ItemCategoryRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ItemCategoryViewModel itemCategoryViewModel = new ItemCategoryViewModel
                {
                    //ListOfGlCode = (from g in db.EquipmentGLCode
                    //                join a in db.AccountTypeMaster on g.AccountTypeId equals a.AccountTypeId into bb
                    //                from at in bb.DefaultIfEmpty()
                    //                where g.Status == (int)StatusEnum.Active
                    //                orderby g.GLCode ascending
                    //                select new GlCodeSelectListItem()
                    //                {
                    //                    GLCode = g.GLCode + " - " + g.GLName,
                    //                    Id = g.EquipmentGLCodeId,
                    //                    ParentId = g.ParentGLCodeId,
                    //                    AccountType = CommonMethods.GetEnumDescription<IncomeExpenseEnum>(at.IncomeTypeOrExpenseType)
                    //                }).ToList(),
                    ListOfCategory = (from g in db.ItemCategory
                                          //join b in db.ItemCategory on g.ItemCategoryId equals b.ParentCategoryId into bb
                                          //from subcat in bb.DefaultIfEmpty()
                                      where g.Status == (int)StatusEnum.Active
                                      orderby g.ItemCategoryName ascending
                                      select new CategorySelectListItem()
                                      {
                                          CategoryName = g.ItemCategoryName,
                                          Id = g.ItemCategoryId,
                                          ParentId = g.ParentCategoryId,
                                          ParentCategoryName = g.ParentCategoryId != null ? db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == g.ParentCategoryId).ItemCategoryName : string.Empty,
                                      }).ToList()
                };
                if (itemCategoryViewModel != null)
                {
                    response.Data = itemCategoryViewModel;
                    response.Message = "Add Success.";
                }
                else
                {
                    response.Data = new List<GlCodeSelectListItem>();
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

        public ApiResponseModel FillItemCategoryByGlCode(Guid glCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> itemclassList = (from ic in db.ItemCategory
                                                      where ic.Status == (int)StatusEnum.Active
                                                      && ic.GLCodeId == glCodeId
                                                      orderby ic.ItemCategoryName ascending
                                                      select new SelectListItem
                                                      {
                                                          Text = ic.ItemCategoryName,
                                                          Value = ic.ItemCategoryId.ToString()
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
                _logger.LogError($"ItemCategoryRepo FillItemCategoryByGlCode - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillItemClassByCategoryId failed.";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdsLong)
                {

                    ItemCategory po = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = Guid.Empty;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;
                    arvm.IdLong = itemId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.ItemCategoryApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = Guid.Empty;
                    jtmv.Name = po.ItemCategoryName;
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
                _logger.LogError($"ItemCategoryRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public async Task<ApiResponseModel> ImportExcelSave(List<ItemCategoryExcelViewModel> request, Guid adminUserId, string changesMadeby)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(JsonConvert.SerializeObject(request));

                short commandTimeout = 120; // Timeout in seconds

                List<ItemCategoryExcelViewModel> model = new List<ItemCategoryExcelViewModel>();
                dt.Columns.Remove("Id");
                dt.Columns.Remove("RejectReason");
                dt.Columns.Remove("IsUpdateOrNew");
                db.LoadStoredProc("dbo.SP_ImportItemCategory", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@ItemCategoryType", dt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ItemCategoryExcelViewModel>().ToList();
                   });

                var changeData = model.Where(s => s.Id != 0 && string.IsNullOrEmpty(s.RejectReason)).ToList();
                if (changeData.Any())
                {
                    bool IsSyncWithQuickbook = false;
                    string SyncItemCategory = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCategory")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCategory) ?
                                            bool.Parse(SyncItemCategory) : false;
                    if (IsSyncWithQuickbook)
                    {
                        var cateIds = changeData.Select(s => s.Id).ToList();
                        var ItemCategores = (from x in db.ItemCategory
                                             where cateIds.Contains(x.ItemCategoryId)
                                             select x
                                       ).ToList();
                        foreach (var item in ItemCategores)
                        {
                            _quickbookRepository.SyncItemCategoryWithQuickBooks(item);

                        }
                    }
                }
                response.Data = model.Where(s => !string.IsNullOrEmpty(s.RejectReason)).ToList();
                response.Message = $"Item Category {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ItemCategoryRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public List<ItemCategoryFlatModel> GetAllCategoriesFlat()
        {
            try
            {
                return db.ItemCategory
                    .Where(x => x.Status != (int)StatusEnum.Deleted)
                    .OrderBy(x => x.ItemCategoryName)
                    .Select(x => new ItemCategoryFlatModel
                    {
                        ItemCategoryId = x.ItemCategoryId,
                        ItemCategoryName = x.ItemCategoryName,
                        ParentCategoryId = x.ParentCategoryId,
                        CategoryDescription = x.CategoryDescription,
                        ApprovedStatus = x.ApprovedStatus,
                        ApprovedBy = x.ApprovedBy,
                        RejectReason = x.RejectReason
                    }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo GetAllCategoriesFlat - {ex}");
                return new List<ItemCategoryFlatModel>();
            }
        }

        public bool IsDuplicateItemCategoryHierarchyLevel(string name, long itemCategoryId, long? parentCategoryId)
        {
            try
            {
                return db.ItemCategory.Any(x =>
                    x.ItemCategoryName.ToLower().Trim() == name.ToLower().Trim() &&
                    x.ParentCategoryId == parentCategoryId &&
                    x.ItemCategoryId != itemCategoryId &&
                    x.Status != (int)StatusEnum.Deleted);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ItemCategoryRepo IsDuplicateItemCategoryHierarchyLevel - {ex}");
                return false;
            }
        }
    }
}
