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
    public interface IBidClassRepo
    {
        /// <summary>
        /// Get all bid class from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBidClass(SearchRequestModel searchRequest);

        /// <summary>
        /// Insert or update account bid class in database.
        /// </summary>
        /// <param name="request"><see cref="BidClassMasterViewModel"/>The BidClassMaster model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveBidClass(BidClassMasterViewModel request, string changesMadeBy);

        /// <summary>
        /// Get bid class by perticular bid class id from database.
        /// </summary>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidClass(Guid bidClassId);

        /// <summary>
        /// Delete bid class by perticular base unit of bid class id from database.
        /// </summary>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBidClass(Guid bidClassId);

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class BidClassRepo : IBidClassRepo
    {
        private readonly ILogger<BidClassRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BidClassRepo(ILogger<BidClassRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel GetAllBidClass(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                BidClassMasterViewModelData bidClassMasterViewModelData = new BidClassMasterViewModelData();
                IQueryable<BidClassMasterViewModel> bidClassMasterViewModel = (from bcm in db.BidClassMaster
                                                                               where bcm.Status != (int)StatusEnum.Deleted
                                                                               orderby bcm.BidClassName
                                                                               select new BidClassMasterViewModel()
                                                                               {
                                                                                   BidClassId = bcm.BidClassId,
                                                                                   BidClassNo = bcm.BidClassNo,
                                                                                   BidClassName = bcm.BidClassName,
                                                                                   Note = bcm.Note,
                                                                                   CreatedBy = bcm.CreatedBy,
                                                                                   CreatedDate = bcm.CreatedDate,
                                                                                   UpdatedBy = bcm.UpdatedBy,
                                                                                   UpdatedDate = bcm.UpdatedDate,
                                                                                   Status = bcm.Status,
                                                                                   ApprovedStatus = bcm.ApprovedStatus,
                                                                                   ApprovedBy = bcm.ApprovedBy,
                                                                                   RejectReason = bcm.RejectReason ?? ""
                                                                               });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    bidClassMasterViewModel = bidClassMasterViewModel.Where(e => e.BidClassNo.ToLower().Contains(searchTextLower) ||
                                                        e.BidClassName.ToLower().Contains(searchTextLower));
                }
                bidClassMasterViewModel = bidClassMasterViewModel.ApplyFiltering(searchRequest.request.Filters);
                bidClassMasterViewModelData.Total = bidClassMasterViewModel.Count();
                bidClassMasterViewModel = bidClassMasterViewModel.ApplySorting(searchRequest.request.Sorts);
                bidClassMasterViewModel = bidClassMasterViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                bidClassMasterViewModelData.Data = bidClassMasterViewModel.ToList();
                response.Data = bidClassMasterViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidClassRepo GetAllBidClass - {ex }");
                return null;
            }
        }

        public ApiResponseModel SaveBidClass(BidClassMasterViewModel request, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;
                if (request.BidClassId != Guid.Empty)
                    IsDuplicate = db.BidClassMaster.Any(p => p.BidClassName == request.BidClassName && p.BidClassId != request.BidClassId && p.Status != (int)StatusEnum.Deleted);
                else
                    IsDuplicate = db.BidClassMaster.Any(p => p.BidClassName == request.BidClassName && p.Status != (int)StatusEnum.Deleted);
                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Bid Class Name {CommonString.AlreadyExist}";
                    return response;
                }
                BidClassMaster bidClassMaster;
                if (request.BidClassId != Guid.Empty)//Update
                {
                    bidClassMaster = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == request.BidClassId);
                    bidClassMaster.UpdatedBy = request.UpdatedBy;
                    bidClassMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(bidClassMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    bidClassMaster = new BidClassMaster
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.BidClassMaster.Add(bidClassMaster);
                }
                bidClassMaster.BidClassNo = request.BidClassNo;
                bidClassMaster.BidClassName = request.BidClassName;
                bidClassMaster.Note = request.Note;
                bidClassMaster.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();

                response.Message = $"Bid Class {CommonString.SaveMsg}";
                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.BidClassApproval, bidClassMaster.BidClassId.ToString(), request.BidClassId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.BidClassId == Guid.Empty ? false : true);

            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Class {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetBidClass(Guid bidClassId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BidClassMasterViewModel bidClassMasterViewModel = (from bcm in db.BidClassMaster
                                                                   where bcm.Status != (int)StatusEnum.Deleted
                                                                   && bcm.BidClassId == bidClassId
                                                                   select new BidClassMasterViewModel()
                                                                   {
                                                                       BidClassId = bcm.BidClassId,
                                                                       BidClassNo = bcm.BidClassNo,
                                                                       BidClassName = bcm.BidClassName,
                                                                       Note = bcm.Note,
                                                                       CreatedBy = bcm.CreatedBy,
                                                                       CreatedDate = bcm.CreatedDate,
                                                                       UpdatedBy = bcm.UpdatedBy,
                                                                       UpdatedDate = bcm.UpdatedDate,
                                                                       Status = bcm.Status,
                                                                       ApprovedStatus = bcm.ApprovedStatus,
                                                                       ApprovedBy = bcm.ApprovedBy,
                                                                       RejectReason = bcm.RejectReason ?? ""
                                                                   }).FirstOrDefault();
                if (bidClassMasterViewModel != null)
                {
                    response.Data = bidClassMasterViewModel;
                    response.Message = "GetBidClass Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidClassRepo GetBidClass - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetBidClass failed.";
            }
            return response;
        }

        public ApiResponseModel DeleteBidClass(Guid bidClassId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.BidItemMaster.Count(p => p.Status != (int)StatusEnum.Deleted && p.BidClassId == bidClassId);
                if (usedCount > 0)
                    message = "Bid Item";
                else if (usedCount <= 0)
                {
                    usedCount = db.ProjectBidItemDetail.Count(p => p.BidClassId == bidClassId);
                    message = "Project Bid Item";
                }
                else if (usedCount <= 0)
                {
                    usedCount = db.ProjectTemplates.Count(p => p.BidClassId == bidClassId);
                    message = "Project Templates";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Bid Class because it is already used in {message}.";
                    return response;
                }
                BidClassMaster bidClassMaster = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == bidClassId);
                if (bidClassMaster != null)
                {
                    bidClassMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(bidClassMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Bid Class {CommonString.DeleteMsg}";
                    response.Data = bidClassMaster.BidClassId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidClassRepo DeleteBidClass - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Class {CommonString.DeleteFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetApproveBy()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.BidClassMaster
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
                _logger.LogError($"BidClassRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ApproveBy failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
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

                    BidClassMaster po = db.BidClassMaster.FirstOrDefault(p => p.BidClassId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.BidClassApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.BidClassName;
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
                _logger.LogError($"BidClassRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
