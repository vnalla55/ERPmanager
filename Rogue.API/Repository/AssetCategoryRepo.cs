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
    public interface IAssetCategoryRepo
    {
        /// <summary>
        /// Get all asset category from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAssetCategory(SearchRequestModel searchRequest);

        /// <summary>
        /// Get asset category by perticular assetcategoryid from database.
        /// </summary>
        /// <param name="assetCategoryId">The AssetCategory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAssetCategory(Guid assetCategoryId);

        /// <summary>
        /// Insert or update assetcategory in database.
        /// </summary>
        /// <param name="request"><see cref="AssetCategoryViewModel"/>The AssetCategory model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssetCategory(AssetCategoryViewModel request, string changesMadeBy);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="AssetCategoryViewModel"/> object.
        /// </returns>
        AssetCategoryViewModel Add();

        /// <summary>
        /// Delete assetcategory by perticular assetcategoryid from database.
        /// </summary>
        /// <param name="assetCategoryId">The AssetCategory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAssetCategory(Guid assetCategoryId);

        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class AssetCategoryRepo : IAssetCategoryRepo
    {
        private readonly ILogger<AssetCategoryRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public AssetCategoryRepo(ILogger<AssetCategoryRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllAssetCategory(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AssetCategoryViewModelData assetCategoryViewModelData = new AssetCategoryViewModelData();
                IQueryable<AssetCategoryViewModel> assetCategoryViewModel = (from ac in db.AssetCategory
                                                                             join a in db.ItemCategory on ac.ItemCategoryId equals a.ItemCategoryId into aa
                                                                             from cat in aa.DefaultIfEmpty()
                                                                                 //join b in db.ItemClass on ac.ItemClassId equals b.ItemClassId into bb
                                                                                 //from ic in bb.DefaultIfEmpty()
                                                                             where ac.Status != (int)StatusEnum.Deleted
                                                                             orderby ac.AssetCategoryName
                                                                             select new AssetCategoryViewModel()
                                                                             {
                                                                                 AssetCategoryId = ac.AssetCategoryId,
                                                                                 AssetCategoryName = ac.AssetCategoryName,
                                                                                 ItemCategoryId = ac.ItemCategoryId,
                                                                                 ItemCategoryName = cat.ItemCategoryName,
                                                                                 CreatedBy = ac.CreatedBy,
                                                                                 CreatedDate = ac.CreatedDate,
                                                                                 UpdatedBy = ac.UpdatedBy,
                                                                                 UpdatedDate = ac.UpdatedDate,
                                                                                 Status = ac.Status,
                                                                                 ApprovedStatus = ac.ApprovedStatus,
                                                                                 ApprovedBy = ac.ApprovedBy,
                                                                                 RejectReason = ac.RejectReason ?? ""
                                                                             });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    assetCategoryViewModel = assetCategoryViewModel.Where(e => e.AssetCategoryName.ToLower().Contains(searchTextLower) ||
                                                        e.ItemCategoryName.ToLower().Contains(searchTextLower)
                                                        );
                }
                assetCategoryViewModel = assetCategoryViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetCategoryViewModelData.Total = assetCategoryViewModel.Count();
                assetCategoryViewModel = assetCategoryViewModel.ApplySorting(searchRequest.request.Sorts);
                assetCategoryViewModel = assetCategoryViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetCategoryViewModelData.Data = assetCategoryViewModel.ToList();
                response.Data = assetCategoryViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryRepo GetAllAssetCategory - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAssetCategory(Guid assetCategoryId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssetCategoryViewModel assetLocationViewModel = (from ac in db.AssetCategory
                                                                 join a in db.ItemCategory on ac.ItemCategoryId equals a.ItemCategoryId into aa
                                                                 from cat in aa.DefaultIfEmpty()
                                                                     //join b in db.ItemClass on ac.ItemClassId equals b.ItemClassId into bb
                                                                     //from ic in bb.DefaultIfEmpty()
                                                                 where ac.Status != (int)StatusEnum.Deleted
                                                                        && ac.AssetCategoryId == assetCategoryId
                                                                 select new AssetCategoryViewModel()
                                                                 {
                                                                     AssetCategoryId = ac.AssetCategoryId,
                                                                     ItemCategoryId = ac.ItemCategoryId,
                                                                     AssetCategoryName = ac.AssetCategoryName,
                                                                     ItemCategoryName = cat.ItemCategoryName,
                                                                     CreatedBy = ac.CreatedBy,
                                                                     CreatedDate = ac.CreatedDate,
                                                                     UpdatedBy = ac.UpdatedBy,
                                                                     UpdatedDate = ac.UpdatedDate,
                                                                     Status = ac.Status,
                                                                     ApprovedStatus = ac.ApprovedStatus,
                                                                     ApprovedBy = ac.ApprovedBy,
                                                                     RejectReason = ac.RejectReason ?? ""
                                                                 }).FirstOrDefault();
                if (assetLocationViewModel != null)
                {
                    assetLocationViewModel.ListOfItemCategory = (from ic in db.ItemCategory
                                                                 where ic.Status == (int)StatusEnum.Active
                                                                 orderby ic.ItemCategoryName
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = ic.ItemCategoryName,
                                                                     Value = ic.ItemCategoryId.ToString(),
                                                                 }).ToList();
                    response.Data = assetLocationViewModel;
                    response.Message = "Get Asset Category Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryRepo GetAssetCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetAssetCategory failed.";
            }
            return response;
        }

        public ApiResponseModel SaveAssetCategory(AssetCategoryViewModel request, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.AssetCategoryId != Guid.Empty)
                    Isdup = db.AssetCategory.Any(p => p.AssetCategoryName.Trim() == request.AssetCategoryName.Trim() && p.AssetCategoryId != request.AssetCategoryId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AssetCategory.Any(p => p.AssetCategoryName.Trim() == request.AssetCategoryName.Trim() && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = CommonString.RecordAlreadyExist;
                    return response;
                }
                AssetCategory assetCategory;
                if (request.AssetCategoryId != Guid.Empty)//Update
                {
                    assetCategory = db.AssetCategory.FirstOrDefault(p => p.AssetCategoryId == request.AssetCategoryId);
                    assetCategory.UpdatedBy = request.UpdatedBy;
                    assetCategory.UpdatedDate = request.UpdatedDate;
                    db.Entry(assetCategory).State = EntityState.Modified;
                }
                else //Insert
                {
                    assetCategory = new AssetCategory
                    {
                        AssetCategoryId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AssetCategory.Add(assetCategory);
                }
                assetCategory.AssetCategoryName = request.AssetCategoryName;
                assetCategory.ItemCategoryId = request.ItemCategoryId;
                assetCategory.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();
                response.Message = $"Asset Category {CommonString.SaveMsg}";
                response.Data = assetCategory.AssetCategoryId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AssetCategoryApproval, assetCategory.AssetCategoryId.ToString(), request.AssetCategoryId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.AssetCategoryId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryRepo SaveAssetCategory - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Category {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public AssetCategoryViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                AssetCategoryViewModel assetLocationViewModel = new AssetCategoryViewModel
                {
                    ListOfItemCategory = (from ic in db.ItemCategory
                                          where ic.Status == (int)StatusEnum.Active
                                          orderby ic.ItemCategoryName
                                          select new SelectListItem()
                                          {
                                              Text = ic.ItemCategoryName,
                                              Value = ic.ItemCategoryId.ToString(),
                                          }).ToList()
                };
                return assetLocationViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteAssetCategory(Guid assetCategoryId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.AssignAsset.Count(p => p.IsDeleted == false && p.AssetCategoryId == assetCategoryId);
                if (usedCount > 0)
                    message = "Manage Asset";
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Asset Category because it is already used in {message}.";
                    return response;
                }
                AssetCategory assetLocation = db.AssetCategory.FirstOrDefault(p => p.AssetCategoryId == assetCategoryId);
                if (assetLocation != null)
                {
                    assetLocation.Status = (int)StatusEnum.Deleted;
                    db.Entry(assetLocation).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Asset Category {CommonString.DeleteMsg}";
                    response.Data = assetLocation.AssetCategoryId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo DeleteAssetLocation - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Category {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    AssetCategory po = db.AssetCategory.FirstOrDefault(p => p.AssetCategoryId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.AssetCategoryApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.AssetCategoryName;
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
                _logger.LogError($"AssetCategoryRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
