using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.Models;
using System.Linq;
using System;
using Rogue.Common.Enums;
using Microsoft.EntityFrameworkCore;
using Rogue.Common.DBModels;
using Rogue.Common.Helper;
using System.Collections.Generic;
using System.Net;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.API.CustomBinding;

namespace Rogue.API.Repository
{
    public interface IBundleRepo
    {
        /// <summary>
        /// Get all bundle from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBundle(SearchRequestModel searchRequest);

        /// <summary>
        /// Get Bundle by perticular id from database.
        /// </summary>
        /// <param name="id">The Bundle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBundle(Guid id);

        /// <summary>
        /// Check Bundle duplicate exist or not in database
        /// </summary>
        /// <param name="bundleName">The bundleName identifier.</param>
        /// <param name="id">The bundle identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateBundle(string bundleName, Guid id);

        /// <summary>
        /// Insert or update bundle in database.
        /// </summary>
        /// <param name="request"><see cref="BundleViewModel"/>The Bundle model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveBundle(BundleViewModel request, string changesMadeBy);

        /// <summary>
        /// Delete bundle by perticular id from database.
        /// </summary>
        /// <param name="id">The Bundle identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBundle(Guid id);
        ApiResponseModel AllDelete(List<Guid> id);

        /// <summary>
        /// This is use for grid column bundle name dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BundleNameFilter();

        /// <summary>
        /// This is use for grid column sku dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel BundleSkuFilter();

        /// <summary>
        /// This is use for lasy loading get 25 items
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25);

        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class BundleRepo : IBundleRepo
    {
        private readonly ILogger<BundleRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly IQuickbookRepository _quickbookRepository;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BundleRepo(ILogger<BundleRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, IQuickbookRepository quickbookRepository, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _quickbookRepository = quickbookRepository;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public ApiResponseModel GetAllBundle(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BundleListViewModelData bundleListViewModelData = new BundleListViewModelData();
                IQueryable<BundleListViewModel> bundleListViewModels = (from e in db.Bundle
                                                                        where e.Status != (int)StatusEnum.Deleted
                                                                        orderby e.CreatedDate descending
                                                                        select new BundleListViewModel()
                                                                        {
                                                                            Id = e.Id,
                                                                            BundleName = e.BundleName,
                                                                            Sku = e.Sku,
                                                                            SalesDescription = e.SalesDescription,
                                                                            CreatedDate = e.CreatedDate,
                                                                            ApprovedStatus = e.ApprovedStatus,
                                                                            ApprovedBy = e.ApprovedBy,
                                                                            RejectReason = e.RejectReason ?? ""
                                                                        });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    bundleListViewModels = bundleListViewModels.Where(e => e.BundleName.ToLower().Contains(searchTextLower) ||
                      (e.Sku != null && e.Sku.ToLower().Contains(searchTextLower)) ||
                      (e.SalesDescription != null && e.SalesDescription.ToLower().Contains(searchTextLower))
                      );
                }
                bundleListViewModels = bundleListViewModels.ApplyFiltering(searchRequest.request.Filters);
                bundleListViewModelData.Total = bundleListViewModels.Count();
                bundleListViewModels = bundleListViewModels.ApplySorting(searchRequest.request.Sorts);
                bundleListViewModels = bundleListViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                bundleListViewModelData.Data = bundleListViewModels.ToList();
                response.Data = bundleListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo GetAllBundle - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBundle(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BundleViewModel bundleViewModel = (from e in db.Bundle
                                                   where e.Status != (int)StatusEnum.Deleted && e.Id == id
                                                   select new BundleViewModel()
                                                   {
                                                       Id = e.Id,
                                                       BundleName = e.BundleName,
                                                       ItemType = e.ItemType,
                                                       Sku = e.Sku,
                                                       SalesDescription = e.SalesDescription,
                                                       IsDisplayPrintingOrSending = e.IsDisplayPrintingOrSending,
                                                       CreatedBy = e.CreatedBy,
                                                       CreatedDate = e.CreatedDate,
                                                       UpdatedBy = e.UpdatedBy,
                                                       UpdatedDate = e.UpdatedDate,
                                                       Status = e.Status,
                                                       ApprovedStatus = e.ApprovedStatus,
                                                       ApprovedBy = e.ApprovedBy,
                                                       RejectReason = e.RejectReason ?? ""
                                                   }).FirstOrDefault();
                if (bundleViewModel != null)
                {
                    bundleViewModel.ListOfItemType = CommonMethods.GetEnumLists<BundleItemTypeEnum>();
                    bundleViewModel.BundleItems = (from bm in db.BundleItemMapping
                                                   join ic in db.ItemCode on bm.ItemCodeId equals ic.ItemCodeId
                                                   where bm.BundleId == bundleViewModel.Id
                                                   select new BundleItemMappingViewModel
                                                   {
                                                       Id = bm.Id,
                                                       ItemCodeId = bm.ItemCodeId,
                                                       ItemDescription = ic.ItemDescription,
                                                       Qty = bm.Qty
                                                   }).ToList();
                    //if (bundleViewModel.BundleItems != null && bundleViewModel.BundleItems.Count > 0)
                    //{
                    //    bundleViewModel.BundleItems.ForEach(p => p.ListOfItem = (from ic in db.ItemCode
                    //                                                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                             && pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                             && ic.Status == (int)StatusEnum.Active
                    //                                                             select new SelectListItem()
                    //                                                             {
                    //                                                                 Text = ic.ItemDescription,
                    //                                                                 Value = ic.ItemCodeId.ToString(),
                    //                                                             }).Distinct().ToList()
                    //                                        );

                    //}

                    response.Data = bundleViewModel;
                    response.Message = CommonString.Success;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo GetBundle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public bool IsDuplicateBundle(string bundleName, Guid id)
        {
            try
            {
                bool Isdup = false;
                if (id != Guid.Empty)
                    Isdup = db.Bundle.Any(p => p.BundleName == bundleName && p.Id != id && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Bundle.Any(p => p.BundleName == bundleName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo IsDuplicateBundle - {ex}");
                return false;
            }
        }

        public ApiResponseModel SaveBundle(BundleViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Bundle bundle;
                if (request.Id != Guid.Empty)//Update
                {
                    bundle = db.Bundle.FirstOrDefault(p => p.Id == request.Id);
                    bundle.UpdatedBy = request.UpdatedBy;
                    bundle.UpdatedDate = request.UpdatedDate;
                    db.Entry(bundle).State = EntityState.Modified;

                    #region Delete old record of BundleItemMapping

                    List<BundleItemMapping> oldBundleItemMappingList = db.BundleItemMapping.Where(p => p.BundleId == request.Id).ToList();
                    if (oldBundleItemMappingList != null && oldBundleItemMappingList.Count > 0)
                    {
                        db.BundleItemMapping.RemoveRange(oldBundleItemMappingList);
                    }

                    #endregion

                }
                else //Insert
                {
                    bundle = new Bundle
                    {
                        Id = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.Bundle.Add(bundle);
                }
                bundle.BundleName = request.BundleName;
                bundle.ItemType = request.ItemType;
                bundle.Sku = request.Sku;
                bundle.SalesDescription = request.SalesDescription;
                bundle.IsDisplayPrintingOrSending = request.IsDisplayPrintingOrSending;
                bundle.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();

                if (request.BundleItems != null && request.BundleItems.Count > 0) //add/Update common insert
                {
                    List<BundleItemMapping> bundleItemMappings = request.BundleItems.Select(p => new BundleItemMapping
                    {
                        Id = p.Id,
                        BundleId = bundle.Id,
                        ItemCodeId = p.ItemCodeId,
                        Qty = p.Qty,
                    }).ToList();
                    if (bundleItemMappings != null && bundleItemMappings.Count > 0)
                    {
                        db.BundleItemMapping.AddRange(bundleItemMappings);
                    }
                    db.SaveChanges();
                }
                bool IsSyncWithQuickbook = false;
                string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                        bool.Parse(SyncItemCode) : false;
                if (IsSyncWithQuickbook)
                {
                    _quickbookRepository.SyncItemBundleCodeWithQuickBooks(bundle.Id);
                }
                response.Message = $"Bundle {CommonString.SaveMsg}";
                response.Data = bundle.Id;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.BundleApproval, bundle.Id.ToString(), request.Id != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.Id == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo SaveBundle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel GetItems(string searchTerm = "", int page = 1, int pageSize = 25)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var query = db.ItemCode.Where(dt => dt.Status == (int)StatusEnum.Active && (dt.Type.HasValue ? dt.Type == (int)Intuit.Ipp.Data.ItemTypeEnum.Service : false) && dt.ParentItemCodeId == null);

                var combinedList = query
               .Select(dt => new ItemCodeSelectListData
               {
                   id = dt.ItemCodeId.ToString(),
                   text = dt.ItemName,
               });

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    combinedList = combinedList.Where(dt => dt.text.Contains(searchTerm));
                }

                var totalRecords = combinedList.Count();
                var itemClasses = combinedList
                                  .OrderBy(dt => dt.text)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .Select(dt => new ItemCodeSelectListData
                                  {
                                      id = dt.id.ToString(),
                                      text = dt.text,
                                      //category = db.ItemCategory.FirstOrDefault(p => p.ItemCategoryId.ToString() == dt.category).ItemCategoryName
                                  }).ToList();

                ItemCodePaginationModel itemCodePagination = new ItemCodePaginationModel();
                itemCodePagination.results = itemClasses;
                itemCodePagination.pagination = new { more = (page * pageSize) < totalRecords };
                response.Data = itemCodePagination;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetItems - {ex}");
                response.Data = new List<ItemCodeSelectListData>();
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItems failed.";
            }
            return response;
        }

        public ApiResponseModel DeleteBundle(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Bundle bundle = db.Bundle.FirstOrDefault(p => p.Id == id);
                if (bundle != null)
                {
                    bundle.Status = (int)StatusEnum.Deleted;
                    db.Entry(bundle).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Bundle {CommonString.DeleteMsg}";
                    response.Data = bundle.Id;
                    bool IsSyncWithQuickbook = false;
                    string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                    IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                            bool.Parse(SyncItemCode) : false;
                    if (IsSyncWithQuickbook)
                    {
                        _quickbookRepository.DeleteQuickBookItem(bundle.QuickBookId);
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
                _logger.LogError($"BundleRepo DeleteBundle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel AllDelete(List<Guid> ids)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsSyncWithQuickbook = false;
                string SyncItemCode = db.Setting.FirstOrDefault(x => x.SettingOption == "SyncSoloToQbItemCode")?.Value;
                IsSyncWithQuickbook = !string.IsNullOrEmpty(SyncItemCode) ?
                                        bool.Parse(SyncItemCode) : false;
                foreach (var id in ids)
                {
                    Bundle bundle = db.Bundle.FirstOrDefault(p => p.Id == id);
                    if (bundle != null)
                    {
                        bundle.Status = (int)StatusEnum.Deleted;
                        db.Entry(bundle).State = EntityState.Modified;
                        db.SaveChanges();
                        
                        response.Data = bundle.Id;
                     
                        if (IsSyncWithQuickbook)
                        {
                            _quickbookRepository.DeleteQuickBookItem(bundle.QuickBookId);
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
                    response.Message = $"Bundle {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo DeleteBundle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel BundleNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfFilter = (from e in db.Bundle
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.BundleName ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.BundleName.Trim(),
                                    }).Distinct().ToList();
                listOfFilter = listOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (listOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfFilter;
                    response.Message = CommonString.Success;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo BundleNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel BundleSkuFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var listOfFilter = (from e in db.Bundle
                                    where e.Status != (int)StatusEnum.Deleted
                                    orderby e.Sku ascending
                                    select new SelectListItem()
                                    {
                                        Text = e.Sku.Trim(),
                                    }).Distinct().ToList();
                listOfFilter = listOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (listOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = listOfFilter;
                    response.Message = CommonString.Success;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BundleRepo BundleSkuFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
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

                    Bundle po = db.Bundle.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.BundleApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.BundleName;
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
                _logger.LogError($"BundleRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
