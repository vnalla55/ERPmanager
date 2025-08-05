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
    public interface IBidItemRepo
    {
        /// <summary>
        /// Get all bid item from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllBidItem(SearchRequestModel searchRequest);

        /// <summary>
        /// Get bid item by perticular bid item id from database.
        /// </summary>
        /// <param name="bidItemId">The BidItem identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidItem(Guid bidItemId);

        /// <summary>
        /// Insert or update bid item in database.
        /// </summary>
        /// <param name="request"><see cref="BidItemViewModel"/>The BidItemViewModel model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveBidItem(BidItemViewModel request, string changesMadeBy);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="BidItemViewModel"/> object.
        /// </returns>
        BidItemViewModel Add();

        /// <summary>
        /// Get all bid item based on bid class id from database.
        /// </summary>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillBidItemsByBidClassId(Guid bidClassId);

        /// <summary>
        /// Delete bid item by perticular bid item id from database.
        /// </summary>
        /// <param name="bidItemId">The BidItem identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteBidItem(Guid bidItemId);

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }

    public class BidItemRepo : IBidItemRepo
    {
        private readonly ILogger<BidItemRepo> _logger;
        public RogueDbContext db;
        private readonly ICommonRepo _CommonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public BidItemRepo(ILogger<BidItemRepo> logger, RogueDbContext _db, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _CommonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public BidItemViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                BidItemViewModel bidItemViewModel = new BidItemViewModel
                {
                    ListOfBidClass = (from bcm in db.BidClassMaster
                                      where bcm.Status == (int)StatusEnum.Active
                                      orderby bcm.BidClassName ascending
                                      select new SelectListItem()
                                      {
                                          Text = bcm.BidClassNo + " - " + bcm.BidClassName,
                                          Value = bcm.BidClassId.ToString(),
                                      }).ToList()
                };
                return bidItemViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidItemRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllBidItem(SearchRequestModel searchRequest)
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                ApiResponseModel response = new ApiResponseModel();
                BidItemViewModelData bidItemViewModelData = new BidItemViewModelData();
                IQueryable<BidItemViewModel> bidItemViewModel = (from bim in db.BidItemMaster
                                                                 join bcm in db.BidClassMaster on bim.BidClassId equals bcm.BidClassId
                                                                 where bim.Status != (int)StatusEnum.Deleted
                                                                 orderby bim.BidItemName
                                                                 select new BidItemViewModel()
                                                                 {
                                                                     BidItemId = bim.BidItemId,
                                                                     BidItemNo = bim.BidItemNo,
                                                                     BidItemName = bim.BidItemName,
                                                                     BidClassId = bim.BidClassId,
                                                                     BidClassName = bcm.BidClassNo + " - " + bcm.BidClassName,
                                                                     Note = bim.Note,
                                                                     CreatedBy = bim.CreatedBy,
                                                                     CreatedDate = bim.CreatedDate,
                                                                     UpdatedBy = bim.UpdatedBy,
                                                                     UpdatedDate = bim.UpdatedDate,
                                                                     Status = bim.Status,
                                                                     ApprovedStatus = bim.ApprovedStatus,
                                                                     ApprovedBy = bim.ApprovedBy,
                                                                     RejectReason = bim.RejectReason ?? ""
                                                                 });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    bidItemViewModel = bidItemViewModel.Where(e => e.BidItemNo.ToLower().Contains(searchTextLower) ||
                                                        e.BidItemName.ToLower().Contains(searchTextLower) ||
                                                        e.BidClassName.ToLower().Contains(searchTextLower));
                }
                bidItemViewModel = bidItemViewModel.ApplyFiltering(searchRequest.request.Filters);
                bidItemViewModelData.Total = bidItemViewModel.Count();
                bidItemViewModel = bidItemViewModel.ApplySorting(searchRequest.request.Sorts);
                bidItemViewModel = bidItemViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                bidItemViewModelData.Data = bidItemViewModel.ToList();
                response.Data = bidItemViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidClassRepo GetAllBidClass - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetBidItem(Guid bidItemId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                BidItemViewModel bidItemViewModel = (from bim in db.BidItemMaster
                                                     join bcm in db.BidClassMaster on bim.BidClassId equals bcm.BidClassId
                                                     where bim.Status != (int)StatusEnum.Deleted
                                                            && bim.BidItemId == bidItemId
                                                     select new BidItemViewModel()
                                                     {
                                                         BidItemId = bim.BidItemId,
                                                         BidItemNo = bim.BidItemNo,
                                                         BidItemName = bim.BidItemName,
                                                         BidClassId = bim.BidClassId,
                                                         BidClassName = bcm.BidClassNo + " - " + bcm.BidClassName,
                                                         Note = bim.Note,
                                                         CreatedBy = bim.CreatedBy,
                                                         CreatedDate = bim.CreatedDate,
                                                         UpdatedBy = bim.UpdatedBy,
                                                         UpdatedDate = bim.UpdatedDate,
                                                         Status = bim.Status,
                                                         ApprovedStatus = bcm.ApprovedStatus,
                                                         ApprovedBy = bcm.ApprovedBy,
                                                         RejectReason = bcm.RejectReason ?? ""
                                                     }).FirstOrDefault();
                if (bidItemViewModel != null)
                {
                    bidItemViewModel.ListOfBidClass = (from bcm in db.BidClassMaster
                                                       where bcm.Status == (int)StatusEnum.Active
                                                       orderby bcm.BidClassName
                                                       select new SelectListItem()
                                                       {
                                                           Text = bcm.BidClassNo + " - " + bcm.BidClassName,
                                                           Value = bcm.BidClassId.ToString(),
                                                       }).ToList();
                    response.Data = bidItemViewModel;
                    response.Message = "GetBidItem Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidClassRepo GetBidItem - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetBidItem failed.";
            }
            return response;
        }

        public ApiResponseModel SaveBidItem(BidItemViewModel request, string changesMadeBy)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool IsDuplicate = false;
                if (request.BidItemId != Guid.Empty)
                    IsDuplicate = db.BidItemMaster.Any(p => p.BidClassId == request.BidClassId && p.BidItemName == request.BidItemName && p.BidItemId != request.BidItemId && p.Status != (int)StatusEnum.Deleted);
                else
                    IsDuplicate = db.BidItemMaster.Any(p => p.BidClassId == request.BidClassId && p.BidItemName == request.BidItemName && p.Status != (int)StatusEnum.Deleted);
                if (IsDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Bid Item Name {CommonString.AlreadyExist}";
                    return response;
                }
                BidItemMaster bidItemMaster;
                if (request.BidItemId != Guid.Empty)//Update
                {
                    bidItemMaster = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == request.BidItemId);
                    bidItemMaster.UpdatedBy = request.UpdatedBy;
                    bidItemMaster.UpdatedDate = request.UpdatedDate;
                    db.Entry(bidItemMaster).State = EntityState.Modified;
                }
                else //Insert
                {
                    bidItemMaster = new BidItemMaster
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.BidItemMaster.Add(bidItemMaster);
                }
                bidItemMaster.BidItemNo = request.BidItemNo;
                bidItemMaster.BidItemName = request.BidItemName;
                bidItemMaster.BidClassId = request.BidClassId;
                bidItemMaster.Note = request.Note;
                bidItemMaster.ApprovedStatus = (int)ApprovedStatusEnum.Pending;

                db.SaveChanges();
                response.Message = $"Bid Item {CommonString.SaveMsg}";

                _CommonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.BidItemApproval, bidItemMaster.BidItemId.ToString(), request.BidItemId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.BidItemId == Guid.Empty ? false : true);

            }
            catch (Exception ex)
            {
                _logger.LogError($"BidItemRepo SaveBidItem - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Item {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel FillBidItemsByBidClassId(Guid bidClassId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfBidItem = new List<SelectListItem>();
                listOfBidItem = (from bim in db.BidItemMaster
                                 where bim.Status != (int)StatusEnum.Deleted &&
                                 bim.BidClassId == bidClassId
                                 orderby bim.BidItemName ascending
                                 select new SelectListItem()
                                 {
                                     Text = bim.BidItemName,
                                     Value = bim.BidItemId.ToString(),
                                 }).ToList();
                if (listOfBidItem == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Message = "Success.";
                    response.Data = listOfBidItem;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidItemRepo GetBidItemsByBidClassId - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetBidItemsByBidClassId failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel DeleteBidItem(Guid bidItemId)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = db.ProjectBidItemDetail.Count(p => p.BidItemId == bidItemId);
                if (usedCount > 0)
                    message = "Project Bid Item";
                else if (usedCount <= 0)
                {
                    usedCount = db.ProjectTemplates.Count(p => p.BidItemId == bidItemId);
                    message = "Project Templates";
                }
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Bid Item because it is already used in {message}.";
                    return response;
                }
                BidItemMaster bidItemMaster = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == bidItemId);
                if (bidItemMaster != null)
                {
                    bidItemMaster.Status = (int)StatusEnum.Deleted;
                    db.Entry(bidItemMaster).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Bid Item {CommonString.DeleteMsg}";
                    response.Data = bidItemMaster.BidItemId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidItemRepo DeleteBidItem - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Item {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel GetApproveBy()
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.BidItemMaster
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
                _logger.LogError($"BidItemRepo GetApproveBy - {ex}");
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

                    BidItemMaster po = db.BidItemMaster.FirstOrDefault(p => p.BidItemId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.BidItemApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.BidItemName;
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
                _logger.LogError($"BidItemRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
