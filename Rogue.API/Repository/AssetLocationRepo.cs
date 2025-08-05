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
    public interface IAssetLocationRepo
    {
        /// <summary>
        /// Get all assetlocation type from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAssetLocation(SearchRequestModel searchRequest);

        /// <summary>
        /// Get assetlocation by perticular assetlocationid from database.
        /// </summary>
        /// <param name="assetLocationId">The AssetLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAssetLocation(Guid assetLocationId);

        /// <summary>
        /// Insert or update assetlocation in database.
        /// </summary>
        /// <param name="request"><see cref="AssetLocationViewModel"/>The AssetLocation model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssetLocation(AssetLocationViewModel request, string changesMadeBy);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="AssetLocationViewModel"/> object.
        /// </returns>
        AssetLocationViewModel Add();

        /// <summary>
        /// Delete assetlocation by perticular assetlocationid from database.
        /// </summary>
        /// <param name="assetLocationId">The AssetLocation identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAssetLocation(Guid assetLocationId);

        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class AssetLocationRepo : IAssetLocationRepo
    {
        private readonly ILogger<AssignmentTypeRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public AssetLocationRepo(ILogger<AssignmentTypeRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllAssetLocation(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                AssetLocationViewModelData assetLocationViewModelData = new AssetLocationViewModelData();
                IQueryable<AssetLocationViewModel> assetLocationViewModel = (from al in db.AssetLocation
                                                                             join bl in db.BranchLocation on al.BranchLocationId equals bl.BranchId
                                                                             where al.Status != (int)StatusEnum.Deleted
                                                                             orderby al.AssetLocationName
                                                                             select new AssetLocationViewModel()
                                                                             {
                                                                                 AssetLocationId = al.AssetLocationId,
                                                                                 AssetLocationName = al.AssetLocationName,
                                                                                 BranchLocationId = al.BranchLocationId,
                                                                                 BranchLocationName = bl.BranchLocationName,
                                                                                 CreatedBy = al.CreatedBy,
                                                                                 CreatedDate = al.CreatedDate,
                                                                                 UpdatedBy = al.UpdatedBy,
                                                                                 UpdatedDate = al.UpdatedDate,
                                                                                 Status = al.Status,
                                                                                 ApprovedStatus = al.ApprovedStatus,
                                                                                 ApprovedBy = al.ApprovedBy,
                                                                                 RejectReason = al.RejectReason ?? ""
                                                                             });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    assetLocationViewModel = assetLocationViewModel.Where(e => e.AssetLocationName.ToLower().Contains(searchTextLower) ||
                                                        e.BranchLocationName.ToLower().Contains(searchTextLower)
                                                        );
                }
                assetLocationViewModel = assetLocationViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetLocationViewModelData.Total = assetLocationViewModel.Count();
                assetLocationViewModel = assetLocationViewModel.ApplySorting(searchRequest.request.Sorts);
                assetLocationViewModel = assetLocationViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetLocationViewModelData.Data = assetLocationViewModel.ToList();
                response.Data = assetLocationViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo GetAllAssetLocation - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetAssetLocation(Guid assetLocationId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssetLocationViewModel assetLocationViewModel = (from al in db.AssetLocation
                                                                 where al.Status != (int)StatusEnum.Deleted
                                                                        && al.AssetLocationId == assetLocationId
                                                                 select new AssetLocationViewModel()
                                                                 {
                                                                     AssetLocationId = al.AssetLocationId,
                                                                     AssetLocationName = al.AssetLocationName,
                                                                     BranchLocationId = al.BranchLocationId,
                                                                     CreatedBy = al.CreatedBy,
                                                                     CreatedDate = al.CreatedDate,
                                                                     UpdatedBy = al.UpdatedBy,
                                                                     UpdatedDate = al.UpdatedDate,
                                                                     Status = al.Status,
                                                                     ApprovedStatus = al.ApprovedStatus,
                                                                     ApprovedBy = al.ApprovedBy,
                                                                     RejectReason = al.RejectReason ?? ""
                                                                 }).FirstOrDefault();
                if (assetLocationViewModel != null)
                {
                    assetLocationViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                   where bl.Status == (int)StatusEnum.Active
                                                                   orderby bl.BranchLocationName
                                                                   select new SelectListItem()
                                                                   {
                                                                       Text = bl.BranchLocationName,
                                                                       Value = bl.BranchId.ToString(),
                                                                   }).ToList();
                    response.Data = assetLocationViewModel;
                    response.Message = "Get Asset Location Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo GetAssetLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetAssetLocation failed.";
            }
            return response;
        }

        public ApiResponseModel SaveAssetLocation(AssetLocationViewModel request, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool Isdup = false;
                if (request.AssetLocationId != Guid.Empty)
                    Isdup = db.AssetLocation.Any(p => p.AssetLocationName == request.AssetLocationName && p.BranchLocationId == request.BranchLocationId && p.AssetLocationId != request.AssetLocationId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AssetLocation.Any(p => p.AssetLocationName == request.AssetLocationName && p.BranchLocationId == request.BranchLocationId && p.Status != (int)StatusEnum.Deleted);
                if (Isdup)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Record already exists!";
                    return response;
                }
                AssetLocation assetLocation;
                if (request.AssetLocationId != Guid.Empty)//Update
                {
                    assetLocation = db.AssetLocation.FirstOrDefault(p => p.AssetLocationId == request.AssetLocationId);
                    assetLocation.UpdatedBy = request.UpdatedBy;
                    assetLocation.UpdatedDate = request.UpdatedDate;
                    db.Entry(assetLocation).State = EntityState.Modified;
                }
                else //Insert
                {
                    assetLocation = new AssetLocation
                    {
                        AssetLocationId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AssetLocation.Add(assetLocation);
                }
                assetLocation.AssetLocationName = request.AssetLocationName;
                assetLocation.BranchLocationId = request.BranchLocationId;
                assetLocation.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                db.SaveChanges();
                response.Message = $"Asset Location {CommonString.SaveMsg}";
                response.Data = assetLocation.AssetLocationId;

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AssetLocationApproval, assetLocation.AssetLocationId.ToString(), request.AssetLocationId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.AssetLocationId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo SaveAssetLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Location {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public AssetLocationViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                AssetLocationViewModel assetLocationViewModel = new AssetLocationViewModel
                {
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            orderby bl.BranchLocationName
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList()
                };
                return assetLocationViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel DeleteAssetLocation(Guid assetLocationId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.AssignAsset.Count(p => p.IsDeleted == false && p.AssetLocationId == assetLocationId);
                if (usedCount > 0)
                    message = "Manage Asset";
                else if (usedCount <= 0)
                {
                    usedCount = (from lra in db.LeaseReturnAsset
                                 join aa in db.AssignAsset on lra.AssignAssetId equals aa.Id
                                 where aa.IsDeleted == false
                                 select lra.AssetLocationId).Count(p => p == assetLocationId);
                    message = "Lease Return Asset";
                }
                else if (usedCount <= 0)
                {
                    usedCount = (from ra in db.ReserveAsset
                                 join aa in db.AssignAsset on ra.AssignAssetId equals aa.Id
                                 where aa.IsDeleted == false
                                 select ra.AssetLocationId).Count(p => p == assetLocationId);
                    message = "Reserve Asset";
                }
                else if (usedCount <= 0)
                {
                    usedCount = (from coa in db.CheckOutAsset
                                 join aa in db.AssignAsset on coa.AssignAssetId equals aa.Id
                                 where aa.IsDeleted == false
                                 select coa.AssetLocationId).Count(p => p == assetLocationId);
                    message = "Check Out Asset";
                }
                else if (usedCount <= 0)
                {
                    usedCount = (from cia in db.CheckInAsset
                                 join coa in db.CheckOutAsset on cia.CheckOutAssetId equals coa.Id
                                 join aa in db.AssignAsset on coa.AssignAssetId equals aa.Id
                                 where aa.IsDeleted == false
                                 select cia.AssetLocationId).Count(p => p == assetLocationId);
                    message = "Check In Asset";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Unit Of Measure Type because it is already used in {message}.";
                    return response;
                }
                AssetLocation assetLocation = db.AssetLocation.FirstOrDefault(p => p.AssetLocationId == assetLocationId);
                if (assetLocation != null)
                {
                    assetLocation.Status = (int)StatusEnum.Deleted;
                    db.Entry(assetLocation).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Asset Location {CommonString.DeleteMsg}";
                    response.Data = assetLocation.AssetLocationId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetLocationRepo DeleteAssetLocation - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Location {CommonString.DeleteFailedMsg}";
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

                    AssetLocation po = db.AssetLocation.FirstOrDefault(p => p.AssetLocationId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.AssetLocationApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.AssetLocationName;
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
                _logger.LogError($"AssetLocationRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
