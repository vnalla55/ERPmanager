using Hangfire;
using Intuit.Ipp.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Rogue.API.Repository
{
    public interface IAFENumberRepo
    {
        /// <summary>
        /// Get all afenumbers from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllAFENumbers(SearchRequestModel searchRequest);
        ApiResponseModel GetAllClosedAFENumbers(SearchRequestModel searchRequest);

        /// <summary>
        /// Get afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="aFENumberId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAFENumber(string aFENumberId);

        /// <summary>
        /// Insert or update afe number in database.
        /// </summary>
        /// <param name="request"><see cref="AFENumberViewModel"/>The AccountDetailType model.</param>
        /// <param name="currentUserName">The Login User Name.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAFENumber(AFENumberViewModel request, string currentUserName);

        /// <summary>
        /// Delete afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="aFENumberId">The AFENumber identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAFENumber(string aFENumberId);
        ApiResponseModel AllDelete(List<Guid> ids);

        /// <summary>
        /// Check afenumber duplicate exist or not in database
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <param name="leaseLocationId">The lease location identifier.</param>
        /// <param name="aFENumberId">The AFENumber identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateCustomerIdAndAFENumber(long customerId, string aFENumber, Guid aFENumberId);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="AFENumberViewModel"/> object.
        /// </returns>
        AFENumberViewModel Add();

        /// <summary>
        /// Change afe number status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId);

        /// <summary>
        /// This is use for grid column OrderBy dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTOrderBy();

        /// <summary>
        /// This is use for grid column afenumber dropdown filter.
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllJTAFE();

        /// <summary>
        /// This is use for grid column lease location dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllLeaseLocsList();

        /// <summary>
        /// This is use for grid column customers dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetAllCustomersList();

        /// <summary>
        /// This is use for grid column approveby dropdown filter
        /// </summary>
        /// <returns> 
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetApproveBy();

        ApiResponseModel ImportExcelSave(List<AFENumberViewModel> request, Guid adminUserId);
        List<object> GetActiveItemCodesWithImageCount(long subCustomerId);
        ApiResponseModel SaveManualServiceItems(Guid afeNumberId, List<ImageCountUpdateViewModel> items, Guid leaseLocationId);
        ApiResponseModel MinimumRequiredImages(bool isMinimumRequiredimages, string AfeNumberId);

        ApiResponseModel DeleteImageCountItem(string AfeNumberId, string itemCodeId);
        List<SelectListItem> GetSubCustomersByParent(long parentCustomerId);
        ApiResponseModel CloseAFENumber(Guid afeNumberId);
        List<SelectListJTItemOption> GetJobTypesBySubCustomer(long subCustomerId);
        List<SelectListJTItemOption> GetJobTypesByCustomer(long customerId);
    }

    public class AFENumberRepo : IAFENumberRepo
    {
        private readonly ILogger<AFENumberRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailNoticeRecipientsRepo _emailNoticeRecipientsRepo;
        private readonly IEmailHelper _emailHelper;
        private IWebHostEnvironment _hostEnvironment;
        private readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;


        public AFENumberRepo(ILogger<AFENumberRepo> logger, IWebHostEnvironment environment, RogueDbContext _db, IEmailNoticeRecipientsRepo emailNoticeRecipientsRepo, IEmailHelper emailHelper, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests)
        {
            _emailHelper = emailHelper;
            _logger = logger;
            db = _db;
            _emailNoticeRecipientsRepo = emailNoticeRecipientsRepo;
            _hostEnvironment = environment;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;

        }

        public ApiResponseModel GetAllAFENumbers(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                AFENumberViewModelData aFENumberViewModelData = new AFENumberViewModelData();
                List<AFENumberViewModel> model = new List<AFENumberViewModel>();
                db.LoadStoredProc("dbo.SP_Datatable_AFENumber")
                   .ExecuteStoredProc((handler) =>
                   {
                       var tempModel = handler.ReadToList<AFENumberViewModelTemp>().ToList();

                       model = tempModel.Select(t => new AFENumberViewModel
                       {
                           AFENumberId = t.AFENumberId,
                           AFENumberOrAFEProperty = t.AFENumberOrAFEProperty,
                           CustomerId = t.CustomerId,
                           SubCustomerId = t.SubCustomerId,
                           CustomerName = t.CustomerName,
                           BillingTypeId = t.BillingTypeId,
                           JobClassTypeId = t.JobClassTypeId,
                           LeaseLocationIds = !string.IsNullOrWhiteSpace(t.LeaseLocationIds)
                           ? t.LeaseLocationIds.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                           : (t.LeaseLocationId != null && t.LeaseLocationId != Guid.Empty
                           ? new List<string> { t.LeaseLocationId.ToString() }
                           : new List<string>()),
                           LeaseLocationNames = t.LeaseLocationNames,
                           Note = t.Note,
                           ApprovedStatus = t.ApprovedStatus,
                           ApprovedBy = t.ApprovedBy,
                           CreatedByName = t.CreatedByName,
                           UpdatedByName = t.UpdatedByName,
                           RejectReason = t.RejectReason,
                           MinimumRequiredImages = t.MinimumRequiredImages,
                           EnableServiceItems = t.EnableServiceItems,
                           ReceivedDate = t.ReceivedDate,
                           StartDate = t.StartDate,
                           DueDate = t.DueDate,
                           EndDate = t.EndDate,
                           BranchNames = t.BranchNames,
                           JobClassTypeName = t.JobClassTypeName,
                           BilingTypeName = t.BilingTypeName,
                           UpdatedDate = t.UpdatedDate,
                           TotalItemsUploaded = t.TotalItemsUploaded,
                           TotalItemsRequired = t.TotalItemsRequired,
                           ProjectTracker = t.ProjectTracker,
                       }).ToList();
                   });

                IQueryable<AFENumberViewModel> afeNumberViewModels = model.AsQueryable<AFENumberViewModel>();
                afeNumberViewModels = afeNumberViewModels.Where(x => x.ApprovedStatus != (int)ApprovedStatusEnum.Closed);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    afeNumberViewModels = afeNumberViewModels.Where(e => e.AFENumberOrAFEProperty.ToLower().Contains(searchTextLower) || e.CustomerName.ToLower().Contains(searchTextLower) ||
                    e.LeaseLocationName.ToLower().Contains(searchTextLower) || (e.ApprovedBy != null && e.ApprovedBy.ToLower().Contains(searchTextLower)) || e.ApprovedStatusText.ToLower().Contains(searchTextLower) ||
                   (e.UpdatedByName != null && e.UpdatedByName.ToLower().Contains(searchTextLower)));
                }
                afeNumberViewModels = afeNumberViewModels.ApplyFiltering(searchRequest.request.Filters);
                aFENumberViewModelData.Total = afeNumberViewModels.Count();
                afeNumberViewModels = afeNumberViewModels.ApplySorting(searchRequest.request.Sorts);
                afeNumberViewModels = afeNumberViewModels.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                aFENumberViewModelData.Data = afeNumberViewModels.ToList();
                response.Data = aFENumberViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllAFENumbers - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetAllClosedAFENumbers(SearchRequestModel searchRequest)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumberViewModelData viewModelData = new AFENumberViewModelData();
                List<AFENumberViewModel> model = new List<AFENumberViewModel>();

                db.LoadStoredProc("dbo.SP_Datatable_AFENumber")
                  .ExecuteStoredProc((handler) =>
                  {
                      model = handler.ReadToList<AFENumberViewModel>().ToList();
                  });

                var result = model.Where(x => x.ApprovedStatus == (int)ApprovedStatusEnum.Closed).AsQueryable();

                result = result.ApplyFiltering(searchRequest.request.Filters);
                viewModelData.Total = result.Count();
                result = result.ApplySorting(searchRequest.request.Sorts);
                result = result.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                viewModelData.Data = result.ToList();

                response.Data = viewModelData;
                response.Code = (int)HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllClosedAFENumbers - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error fetching Closed AFEs.";
            }

            return response;
        }

        public ApiResponseModel GetAFENumber(string aFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Fetch AFE entity
                var afeEntity = db.AFENumber
                  .FirstOrDefault(a => a.Status != (int)StatusEnum.Deleted &&
                    a.AFENumberId.ToString() == aFENumberId);

                if (afeEntity == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }

                //Extract list from comma-separated LeaseLocationIds
                var combinedLeaseLocationIds = !string.IsNullOrWhiteSpace(afeEntity.LeaseLocationIds) ?
                  afeEntity.LeaseLocationIds.ToLower().Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() :
                  new List<string>();

                //Extract single LeaseLocationId (if exists)
                var singleId = afeEntity.LeaseLocationId?.ToString()?.ToLower();

                //Merge both into a final list
                var finalLeaseLocationIds = new List<string>(combinedLeaseLocationIds);

                // Add singleId if it's not null or already present
                if (!string.IsNullOrWhiteSpace(singleId) && !finalLeaseLocationIds.Contains(singleId))
                {
                    finalLeaseLocationIds.Add(singleId);
                }

                // Initialize ViewModel
                var viewModel = new AFENumberViewModel
                {
                    AFENumberId = afeEntity.AFENumberId,
                    AFENumberOrAFEProperty = afeEntity.AFENumberOrAFEProperty,
                    CustomerId = afeEntity.CustomerId,
                    SubCustomerId = afeEntity.SubCustomerId,
                    JobClassTypeId = afeEntity.JobClassTypeId,
                    BillingTypeId = afeEntity.BillingTypeId,
                    LeaseLocationIds = finalLeaseLocationIds,
                    Note = afeEntity.Note,
                    ApprovedStatus = afeEntity.ApprovedStatus,
                    ApprovedBy = afeEntity.ApprovedBy,
                    RejectReason = afeEntity.RejectReason,
                    CreatedBy = afeEntity.CreatedBy,
                    CreatedDate = afeEntity.CreatedDate,
                    UpdatedBy = afeEntity.UpdatedBy,
                    UpdatedDate = afeEntity.UpdatedDate,
                    Status = afeEntity.Status,
                    MinimumRequiredImages = afeEntity.MinimumRequiredImages ?? false,
                    EnableServiceItems = afeEntity.EnableServiceItems ?? false,
                    ReceivedDate = afeEntity.ReceivedDate,
                    StartDate = afeEntity.StartDate,
                    DueDate = afeEntity.DueDate,
                    EndDate = afeEntity.EndDate,

                };

                var selectedLeaseIds = new HashSet<string>(finalLeaseLocationIds ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
                var effectiveCustomerId = viewModel.SubCustomerId ?? viewModel.CustomerId; // sub if present, else customer


                // Dropdowns
                // Dropdowns
                long? parentCustomerId = db.Customer
                    .Where(c => c.CustomerId == viewModel.CustomerId)
                    .Select(c => c.CustomerId)
                    .FirstOrDefault();

                viewModel.ListOfCustomer = db.Customer
                    .Where(c => c.Status == (int)StatusEnum.Active && !c.IsSubCustomer && c.ParentCustomerId == null)
                    .OrderBy(c => c.CustomerName)
                    .Select(c => new SelectListItem { Text = c.CustomerName, Value = c.CustomerId.ToString() })
                    .ToList();

                // Sub customers under the selected customer
                viewModel.ListOfSubCustomer = db.Customer
                    .Where(c => c.Status == (int)StatusEnum.Active && c.IsSubCustomer && c.ParentCustomerId == viewModel.CustomerId)
                    .OrderBy(c => c.CustomerName)
                    .Select(c => new SelectListItem { Text = c.CustomerName, Value = c.CustomerId.ToString() })
                    .ToList();

                // expose to the view so you can disable the dropdown on load if none exist
                viewModel.HasSubCustomers = viewModel.ListOfSubCustomer.Any();

                // Lease locations: by SubCustomer when present, otherwise by Customer
                viewModel.ListOfleaselocations =
                    (viewModel.SubCustomerId.HasValue
                        ? db.LeaseLocation.Where(l => l.Status == (int)StatusEnum.Active &&
                                                      l.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                      l.SubCustomerId == viewModel.SubCustomerId)
                        : db.LeaseLocation.Where(l => l.Status == (int)StatusEnum.Active &&
                                                      l.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                      l.CustomerId == viewModel.CustomerId))
                    .OrderBy(l => l.LeaseLocationName)
                    .Select(l => new SelectListItem
                    {
                        Text = l.LeaseLocationName,
                        Value = l.LeaseLocationId.ToString(),
                        Selected = selectedLeaseIds.Contains(l.LeaseLocationId.ToString()) // preselect on edit
                    })
                    .ToList();
                viewModel.BranchIds = db.AFEBranchLocationMapping
                .Where(x => x.AFENumberId == viewModel.AFENumberId)
                .Select(x => x.BranchLocationId)
                .ToList();

                viewModel.ListOfBranch = (from blm in db.BranchLocationCustomerMapping
                                          join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                          where blm.CustomerId == viewModel.CustomerId &&
                  bl.Status == (int)StatusEnum.Active
                                          orderby bl.BranchLocationName
                                          select new SelectListItem
                                          {
                                              Text = bl.BranchLocationName,
                                              Value = blm.BranchId.ToString()
                                          }).ToList();

                // Job types: derive from Price Sheet of the effective customer (sub if present else customer)
                var itemClassIds =
                    (from cps in db.CustomerPriceSheet
                     join cpsd in db.CustomerPriceSheetDetail on cps.CustomerPriceSheetId equals cpsd.CustomerPriceSheetId
                     where cps.CustomerId == effectiveCustomerId && cps.Status == (int)StatusEnum.Active
                     select cpsd.ItemClassId).Distinct();

                viewModel.ListOfJobClassType =
                    (from jct in db.JobClassType
                     join map in db.ItemClassJobClassTypeMappings on jct.JobClassTypeId equals map.JobClassTypeId
                     where itemClassIds.Contains(map.ItemClassId) && jct.Status == (int)StatusEnum.Active
                     orderby jct.JobClassTypeName
                     select new SelectListJTItemOption
                     {
                         Text = jct.JobClassTypeName,
                         Value = jct.JobClassTypeId.ToString(),
                         IsTaxable = jct.TaxApplicable,
                     })
                    .Distinct()
                    .ToList();

                viewModel.ListOfBilingType = (from bt in db.FieldTicketBilingType
                                              join map in db.JobClassTypeBillingTypesMapping on bt.BilingTypeId equals map.BillingTypeId
                                              where map.JobClassTypeId == viewModel.JobClassTypeId &&
                  bt.Status == (int)StatusEnum.Active
                                              orderby bt.BilingTypeName
                                              select new SelectListItem
                                              {
                                                  Text = bt.BilingTypeName,
                                                  Value = bt.BilingTypeId.ToString()
                                              }).ToList();

                // Preload related maps for totals
                string afeNumberStr = viewModel.AFENumberOrAFEProperty ?? string.Empty;

                var itemUploadMap = (from detail in db.JobTicketServiceDetail
                                     join jt in db.JobTicket on detail.JobTicketId equals jt.JobTicketId
                                     where jt.AFENumber.Trim().ToLower() == afeNumberStr.Trim().ToLower() &&
                    jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    detail.ServiceId != Guid.Empty
                                     group detail by detail.ServiceId into g
                                     select new
                                     {
                                         ItemCodeId = g.Key,
                                         ItemsUploaded = g.Sum(x => x.Quantity)
                                     }).ToList()
                  .ToDictionary(x => x.ItemCodeId, x => x.ItemsUploaded);

                var imageUploadMap = (from doc in db.JobTicketDocuments
                                      join jt in db.JobTicket on doc.JobTicketId equals jt.JobTicketId
                                      where jt.AFENumber.Trim().ToLower() == afeNumberStr.Trim().ToLower() &&
                    jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    doc.ItemCodeId != null
                                      group doc by doc.ItemCodeId into g
                                      select new
                                      {
                                          ItemCodeId = g.Key,
                                          ImagesUploaded = g.Count()
                                      }).ToList()
                  .ToDictionary(x => x.ItemCodeId.Value, x => x.ImagesUploaded);

                var priceMap = db.CustomerPriceSheet
                  .Where(cps => cps.CustomerId == viewModel.SubCustomerId &&
                    cps.Status == (int)StatusEnum.Active)
                  .Join(db.CustomerPriceSheetDetail,
                    cps => cps.CustomerPriceSheetId,
                    cpsd => cpsd.CustomerPriceSheetId,
                    (cps, cpsd) => new
                    {
                        cpsd.ItemCodeId,
                        cpsd.Price,
                        cpsd.ApprovedStatus
                    })
                  .Where(x => x.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                  .AsEnumerable()
                  .GroupBy(x => x.ItemCodeId)
                  .ToDictionary(g => g.Key, g => g.First().Price);

                // Grouped service items (LeaseLocationServiceItems)
                viewModel.LeaseLocationServiceItems = viewModel.LeaseLocationIds
                  .Select(leaseId => new LeaseLocationServiceItemViewModel
                  {
                      LeaseLocationId = Guid.Parse(leaseId),
                      LeaseLocationName = db.LeaseLocation
                      .Where(l => l.LeaseLocationId.ToString() == leaseId)
                      .Select(l => l.LeaseLocationName)
                      .FirstOrDefault(),
                      ServiceItems = db.AFEJobTicketItemImageCounts
                      .Where(j => j.AFENumberId == viewModel.AFENumberId && (
                        (combinedLeaseLocationIds.Count == 1 && combinedLeaseLocationIds.First() == singleId) ||
                        (
                          string.IsNullOrWhiteSpace(singleId) ||
                          leaseId != singleId ||
                          combinedLeaseLocationIds.Contains(singleId) ?
                          j.LeaseLocationId.ToString() == leaseId :
                          true
                        )
                      ))
                      .Join(
                        db.ItemCode.Where(ic => ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved),
                        j => j.ItemCodeId,
                        ic => ic.ItemCodeId,
                        (j, ic) => new
                        {
                            JobTicketItem = j,
                            ItemCode = ic
                        }
                      ).AsEnumerable()
                      .GroupBy(x => x.JobTicketItem.ItemCodeId)
                      .Select(g => g
                        .OrderByDescending(x => x.JobTicketItem.CreatedDate)
                        .FirstOrDefault()
                      )
                      .ToList()
                      .Select(x => new ImageCountUpdateViewModel
                      {
                          ItemCodeId = x.JobTicketItem.ItemCodeId,
                          ItemCodeName = x.ItemCode.ItemCodeName,
                          ImageCount = x.JobTicketItem.ImageCount,
                          ItemsRequired = x.JobTicketItem.ItemsRequired,
                          Notes = x.JobTicketItem.Notes,
                          ItemsUploaded = itemUploadMap.TryGetValue(x.JobTicketItem.ItemCodeId, out
                            var uploaded) ? (int?)uploaded : 0,
                          ImagesUploaded = imageUploadMap.TryGetValue(x.JobTicketItem.ItemCodeId, out
                            var images) ? images : 0,
                          CurrentItemsTotal = priceMap.TryGetValue(x.JobTicketItem.ItemCodeId, out
                            var price) ?
                          Math.Round(price * uploaded, 2) : 0,
                          ProjectedItemsTotal = priceMap.TryGetValue(x.JobTicketItem.ItemCodeId, out
                            var price2) ?
                          Math.Round(price2 * (x.JobTicketItem.ItemsRequired ?? 0), 2) : 0
                      }).ToList()
                  }).ToList();

                response.Data = viewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }
        public ApiResponseModel SaveAFENumber(AFENumberViewModel request, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumber aFENumber;
                if (request.AFENumberId != Guid.Empty)//Update
                {
                    aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId == request.AFENumberId);
                    aFENumber.UpdatedBy = request.UpdatedBy;
                    aFENumber.UpdatedDate = request.UpdatedDate;
                    db.Entry(aFENumber).State = EntityState.Modified;
                }
                else //Insert
                {
                    aFENumber = new AFENumber
                    {
                        AFENumberId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.AFENumber.Add(aFENumber);
                }
                aFENumber.AFENumberOrAFEProperty = request.AFENumberOrAFEProperty;
                aFENumber.CustomerId = request.CustomerId;
                aFENumber.SubCustomerId = request.SubCustomerId;
                aFENumber.JobClassTypeId = request.JobClassTypeId;
                aFENumber.BillingTypeId = request.BillingTypeId;
                //if (string.IsNullOrEmpty(aFENumber.LeaseLocationId.ToString()))

                aFENumber.LeaseLocationIds = string.Join(",", request.LeaseLocationIds);

                aFENumber.Note = request.Note;
                aFENumber.EnableServiceItems = request.EnableServiceItems;
                aFENumber.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                aFENumber.ReceivedDate = request.ReceivedDate;
                aFENumber.StartDate = request.StartDate;
                aFENumber.DueDate = request.DueDate;
                aFENumber.EndDate = request.EndDate;
                aFENumber.MinimumRequiredImages = request.MinimumRequiredImages;
                db.SaveChanges();

                #region Update Lease Location AFE

                //var leaseLocationName = (from afe in db.AFENumber
                //                              join ll in db.LeaseLocation  on afe.LeaseLocationId equals ll.LeaseLocationId
                //                              where ll.CustomerId == aFENumber.CustomerId 
                //                             select new {
                //                                 ll.LeaseLocationName
                //                             }).FirstOrDefault();
                var leaseLocationUpdate = db.LeaseLocation
                    .Where(p => p.CustomerId == aFENumber.CustomerId
                             && aFENumber.LeaseLocationIds.Contains(p.LeaseLocationId.ToString()))
                    .ToList();

                if (leaseLocationUpdate.Any())
                {
                    foreach (var leaseLocation in leaseLocationUpdate)
                    {
                        leaseLocation.AFENumber = aFENumber.AFENumberOrAFEProperty;
                        leaseLocation.UpdatedDate = DateTime.Now;
                        leaseLocation.UpdatedBy = request.AFENumberId == Guid.Empty
                                                    ? aFENumber.CreatedBy
                                                    : aFENumber.UpdatedBy;

                        db.Entry(leaseLocation).State = EntityState.Modified;
                    }

                    db.SaveChanges();
                }
                #endregion


                if (request.AFENumberId != Guid.Empty)
                {
                    List<AFEBranchLocationMapping> deleteLeaseLocationsBranchMapping =
                                     (from x in db.AFEBranchLocationMapping
                                      where x.AFENumberId == aFENumber.AFENumberId && !request.BranchIds.Contains(x.BranchLocationId)
                                      select x).ToList();
                    if (deleteLeaseLocationsBranchMapping != null && deleteLeaseLocationsBranchMapping.Count > 0)
                    {
                        db.AFEBranchLocationMapping.RemoveRange(deleteLeaseLocationsBranchMapping);
                    }
                }

                if (request.BranchIds != null && request.BranchIds.Count > 0)
                {
                    var oldAFEBranchLocationMapping = db.AFEBranchLocationMapping.Where(s => s.AFENumberId == request.AFENumberId);
                    var oldBranchId = oldAFEBranchLocationMapping.Select(s => s.BranchLocationId);
                    var AfeBranchMapping = (from x in request.BranchIds
                                            where !oldBranchId.Contains(x)
                                            select new AFEBranchLocationMapping
                                            {
                                                Id = Guid.NewGuid(),
                                                AFENumberId = aFENumber.AFENumberId,
                                                BranchLocationId = x,
                                            }).ToList();

                    if (AfeBranchMapping != null && AfeBranchMapping.Count > 0)
                    {
                        db.AFEBranchLocationMapping.AddRange(AfeBranchMapping);
                    }
                }

                response.Message = $"AFE Number/Property {CommonString.SaveMsg}";
                response.Data = aFENumber.AFENumberId;

                _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.AFENumerApproval, aFENumber.AFENumberId.ToString(), request.AFENumberId != Guid.Empty ? request.UpdatedBy.Value : request.CreatedBy, currentUserName, request.AFENumberId == Guid.Empty ? false : true);

                if (request.LeaseLocationServiceItems != null && request.LeaseLocationServiceItems.Any())
                {
                    // Get existing service items for this AFE
                    var existingItems = db.AFEJobTicketItemImageCounts
                        .Where(x => x.AFENumberId == aFENumber.AFENumberId)
                        .ToList();

                    // Determine which lease locations are still selected
                    var selectedLeaseLocationIds = request.LeaseLocationServiceItems
                        .Select(x => x.LeaseLocationId)
                        .Distinct()
                        .ToList();

                    var selectedLeaseLocationItemCodePairs = request.LeaseLocationServiceItems
                    .SelectMany(x => x.ServiceItems.Select(item => new
                    {
                        LeaseLocationId = x.LeaseLocationId,
                        ItemCodeId = item.ItemCodeId
                    }))
                    .Distinct()
                    .ToList();

                    var itemsToRemove = existingItems
                    .Where(x => x.LeaseLocationId.HasValue &&
                !selectedLeaseLocationItemCodePairs.Any(p =>
                    p.LeaseLocationId == x.LeaseLocationId.Value &&
                    p.ItemCodeId == x.ItemCodeId))
                 .ToList();

                    if (itemsToRemove.Any())
                    {
                        db.AFEJobTicketItemImageCounts.RemoveRange(itemsToRemove);
                    }

                    // Update or insert service items for selected lease locations
                    foreach (var lease in request.LeaseLocationServiceItems)
                    {
                        foreach (var item in lease.ServiceItems
                            .GroupBy(i => i.ItemCodeId)
                            .Select(g => g.First())) // ensure no duplicates for ItemCodeId
                        {
                            var existingItem = existingItems.FirstOrDefault(x =>
                                x.LeaseLocationId == lease.LeaseLocationId &&
                                x.ItemCodeId == item.ItemCodeId);

                            if (existingItem != null)
                            {
                                // Update existing item
                                existingItem.Notes = item.Notes;
                                existingItem.ImageCount = item.ImageCount;
                                existingItem.ItemsRequired = item.ItemsRequired;
                                existingItem.UpdatedDate = DateTime.Now;
                                db.Entry(existingItem).State = EntityState.Modified;
                            }
                            else
                            {
                                // Insert new item
                                db.AFEJobTicketItemImageCounts.Add(new AFEJobTicketItemImageCount
                                {
                                    Id = Guid.NewGuid(),
                                    AFENumberId = aFENumber.AFENumberId,
                                    LeaseLocationId = lease.LeaseLocationId,
                                    ItemCodeId = item.ItemCodeId,
                                    Notes = item.Notes,
                                    ImageCount = item.ImageCount,
                                    ItemsRequired = item.ItemsRequired,
                                    CreatedDate = DateTime.Now
                                });
                            }
                        }
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo SaveAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AFE Number/Property {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteAFENumber(string aFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId.ToString() == aFENumberId);
                if (aFENumber != null)
                {
                    #region Check Dependency 
                    int usedCount = 0;
                    string message = "";
                    usedCount = db.JobTicket.Count(p => p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                    if (usedCount > 0)
                        message = "Job Ticket";
                    //else if (usedCount <= 0)
                    //{
                    //    usedCount = db.JobBid.Count(p => p.Status != (int)StatusEnum.Deleted && p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                    //    message = "Job Bid";
                    //}
                    else if (usedCount <= 0)
                    {
                        usedCount = db.ReceivePayment.Count(p => p.AFENumberOrRefNo == aFENumber.AFENumberOrAFEProperty);
                        message = "Receive Payment";
                    }
                    if (usedCount > 0)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"Can not delete AFENumber because it is already used in {message}.";
                        return response;
                    }
                    #endregion

                    aFENumber.Status = (int)StatusEnum.Deleted;
                    db.Entry(aFENumber).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"AFE Number/Property {CommonString.DeleteMsg}";
                    response.Data = aFENumber.AFENumberId;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo DeleteAFENumber - {ex}");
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
                foreach (var item in ids)
                {
                    string aFENumberId = item.ToString();

                    AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId.ToString() == aFENumberId);
                    if (aFENumber != null)
                    {
                        #region Check Dependency 
                        int usedCount = 0;
                        string message = "";
                        usedCount = db.JobTicket.Count(p => p.AFENumber == aFENumber.AFENumberOrAFEProperty);
                        if (usedCount > 0)
                            message = "Job Ticket";
                        else if (usedCount <= 0)
                        {
                            usedCount = db.ReceivePayment.Count(p => p.AFENumberOrRefNo == aFENumber.AFENumberOrAFEProperty);
                            message = "Receive Payment";
                        }
                        if (usedCount > 0)
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = $"Can not delete AFENumber because it is already used in {message}.";
                            return response;
                        }
                        #endregion

                        aFENumber.Status = (int)StatusEnum.Deleted;
                        db.Entry(aFENumber).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Data = aFENumber.AFENumberId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                if (string.IsNullOrEmpty(response.Message))
                {
                    response.Message = $"AFE Number/Property {CommonString.DeleteMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo DeleteAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public AFENumberViewModel Add()
        {
            try
            {
                AFENumberViewModel afeNumberViewModel = new AFENumberViewModel
                {
                    ListOfBranch = (from blm in db.BranchLocationCustomerMapping
                                    join bl in db.BranchLocation on blm.BranchId equals bl.BranchId
                                    where bl.Status == (int)StatusEnum.Active
                                    orderby bl.BranchLocationName
                                    select new SelectListItem
                                    {
                                        Text = bl.BranchLocationName,
                                        Value = bl.BranchId.ToString()
                                    }).Distinct().ToList()
                };

                return afeNumberViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo Add - {ex}");
                return null;
            }
        }


        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, string adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    AFENumber po = db.AFENumber.FirstOrDefault(p => p.AFENumberId == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, Guid.Parse(adminUserId), CommonString.AFENumerApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.AFENumberOrAFEProperty;
                    jtmv.Status = response.Code == 404 ? 3 : response.Code == 500 ? 5 : 1;
                    jtmv.Code = response.Code;
                    jtmv.Message = response.Message;

                    response.Data = jtmv;
                    jtmvLst.Add(response.Data);
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;

                ////UserModel userRequiredInfo = (from a in db.Users
                ////                              where a.Status == (int)StatusEnum.Active
                ////                               && a.ID.ToString() == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId.ToString() == adminUserId
                ////                                               select r.RoleName
                ////                                                                ).ToList(),
                ////                              }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    AFENumber aFENumber = db.AFENumber.FirstOrDefault(p => p.AFENumberId == request.Id);

                ////    if (aFENumber != null)
                ////    {
                ////        aFENumber.ApprovedStatus = request.ApprovedStatus;
                ////        aFENumber.ApprovedBy = userRequiredInfo.FullName;
                ////        aFENumber.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////        db.Entry(aFENumber).State = EntityState.Modified;
                ////        db.SaveChanges();
                ////        response.Message = $"AFE Numbers status changed  to {approvedStatusText} successfully.";

                ////        var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\AFEreview.html";
                ////        string readdata = File.ReadAllText(path);
                ////        var body = "";
                ////        string replaceReason = Regex.Replace(readdata, "@AFE_Review", approvedStatusText);
                ////        string customerName = db.Customer.Where(p => p.CustomerId == aFENumber.CustomerId).Select(p => p.CustomerName).FirstOrDefault();
                ////        string leaseLocationName = db.LeaseLocation.Where(p => p.LeaseLocationId == aFENumber.LeaseLocationId).Select(p => p.LeaseLocationName).FirstOrDefault();

                ////        if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////        {
                ////            var approved = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is approved by <b>" + userRequiredInfo.FullName + "</b> for the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////            body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////        }
                ////        else
                ////        {
                ////            string rejectReason = request.RejectReason;
                ////            var rejected = " The AFE No. <b>" + aFENumber.AFENumberOrAFEProperty + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + "</b> the customer <b>" + customerName + "</b> and lease location <b>" + leaseLocationName + "</b>.";
                ////            body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////        }

                ////        string subject = "AFE Review";
                ////        var affreview = db.EmailNoticeRecipients.Where(p => p.Action == "AFEreview").Select(p => p.Emails).FirstOrDefault();
                ////        //var emailsend = _emailHelper.SendEmail(affreview, subject, body, "Rogue Energy Service");
                ////        BackgroundJob.Enqueue(() => SendEmail(affreview, subject, body, "Rogue Energy Service"));
                ////    }
                ////    else
                ////    {
                ////        response.Message = CommonString.NoRecordFound;
                ////        response.Code = (int)HttpStatusCode.NotFound;
                ////    }
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the AFE Number/Property.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public bool IsDuplicateCustomerIdAndAFENumber(long customerId, string AfeNumber, Guid aFENumberId)
        {
            try
            {
                bool Isdup = false;
                if (aFENumberId != Guid.Empty)
                    Isdup = db.AFENumber.Any(p => p.CustomerId == customerId && p.AFENumberOrAFEProperty == AfeNumber && p.AFENumberId != aFENumberId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.AFENumber.Any(p => p.CustomerId == customerId && p.AFENumberOrAFEProperty == AfeNumber && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo IsDuplicateCustomerIdAndAFENumber - {ex}");
                return false;
            }
        }

        public ApiResponseModel GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfCustomer = (from a in db.AFENumber
                                      join c in db.Customer on a.CustomerId equals c.CustomerId
                                      where a.Status != (int)StatusEnum.Deleted
                                      && c.ParentCustomerId == null && c.IsSubCustomer == false
                                      orderby c.CustomerName ascending
                                      select new SelectListItem()
                                      {
                                          Text = c.CustomerName,
                                          Value = c.CustomerId.ToString(),
                                      }).Distinct().ToList();


                if (ListOfCustomer == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfCustomer;
                    response.Message = "CustomersList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllCustomersList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"CustomersList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public List<SelectListItem> GetSubCustomersByParent(long parentCustomerId)
        {
            try
            {
                var subCustomers = (from c in db.Customer
                                    where c.Status == (int)StatusEnum.Active
                                          && c.IsSubCustomer == true
                                          && c.ParentCustomerId == parentCustomerId
                                    orderby c.CustomerName
                                    select new SelectListItem
                                    {
                                        Text = c.CustomerName,
                                        Value = c.CustomerId.ToString()
                                    }).ToList();

                return subCustomers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetSubCustomersByParent - {ex}");
                return new List<SelectListItem>();
            }
        }

        public ApiResponseModel GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.AFENumber
                                        join u in db.Users on a.UpdatedBy equals u.ID
                                        where a.Status != (int)StatusEnum.Deleted && a.UpdatedBy != null
                                        orderby u.FirstName + ' ' + u.LastName ascending
                                        select new SelectListItem()
                                        {
                                            Text = u.FirstName + ' ' + u.LastName,
                                            Value = u.ID.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllJTOrderBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetApproveBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from a in db.AFENumber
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetApproveBy - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfSupervisor = (from u in db.AFENumber
                                        where u.Status == (int)StatusEnum.Active && u.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                                        select new SelectListItem()
                                        {
                                            Text = u.AFENumberOrAFEProperty,
                                            Value = u.AFENumberId.ToString(),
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
                    response.Message = "SupervisorsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllJTAFE - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ClassTypes failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfLeaselocations = db.LeaseLocation
                    .AsEnumerable()
                    .Where(r => db.AFENumber
                        .Where(a => a.Status != (int)StatusEnum.Deleted && a.LeaseLocationIds != null)
                        .AsEnumerable()
                        .Any(a => a.LeaseLocationIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Any(id => id.Equals(r.LeaseLocationId.ToString(), StringComparison.OrdinalIgnoreCase))))
                    .OrderBy(r => r.LeaseLocationName)
                    .Select(r => new SelectListItem
                    {
                        Text = r.LeaseLocationName,
                        Value = r.LeaseLocationId.ToString()
                    })
                    .Distinct()
                    .ToList();
                ;

                if (ListOfLeaselocations == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfLeaselocations;
                    response.Message = "LeaseLocsList Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo GetAllLeaseLocsList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"LeaseLocsList failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ImportExcelSave(List<AFENumberViewModel> request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var dataSet = new DataSet();

                DataTable LeaseModelListdt = _commonRepo.ToDataTable(request.Select(p => new
                {
                    p.AFENumberOrAFEProperty,
                    p.CustomerName,
                    p.LeaseLocationName,
                    p.Note
                }).ToList());

                // Increase the command timeout (e.g., 2 minutes = 120 seconds)
                short commandTimeout = 120; // Timeout in seconds

                List<AFENumberViewModel> model = new List<AFENumberViewModel>();
                db.LoadStoredProc("dbo.SP_ImportAFENumber", true, commandTimeout)
                    .WithSqlParam("@CreatedBy", adminUserId)
                    .WithSqlParam("@AFENumsListData", LeaseModelListdt)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<AFENumberViewModel>().ToList();
                   });
                response.Data = model;
                response.Message = $"AFE Number {CommonString.SaveMsg}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo ImportExcelSave - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AFENumberRepo Import Excel {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public List<object> GetActiveItemCodesWithImageCount(long subCustomerId)
        {
            try
            {
                if (subCustomerId <= 0)
                    return new List<object>();

                var subCustomer = db.Customer.FirstOrDefault(c => c.CustomerId == subCustomerId && c.Status == (int)StatusEnum.Active);
                if (subCustomer == null || string.IsNullOrWhiteSpace(subCustomer.CustomerName))
                    return new List<object>();

                var subCustomerName = subCustomer.CustomerName.Trim().ToLower();

                var matchingCategoryIds = db.ItemCategory
                    .Where(cat =>
                        cat.Status == (int)StatusEnum.Active &&
                        cat.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                        cat.ItemCategoryName != null &&
                        cat.ItemCategoryName.Trim().ToLower().Contains(subCustomerName)
                    )
                    .Select(cat => (long?)cat.ItemCategoryId)
                    .Where(id => id.HasValue)
                    .Select(id => id.Value)
                    .ToList();

                if (!matchingCategoryIds.Any())
                    return new List<object>();

                var items = db.ItemCode
                    .Where(x =>
                        x.Status == (int)StatusEnum.Active &&
                        x.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                        x.ItemCategoryId != null &&
                        matchingCategoryIds.Contains((long)x.ItemCategoryId)
                    )
                    .Select(x => new
                    {
                        ItemCodeId = x.ItemCodeId,
                        ItemCodeName = x.ItemCodeName ?? "",
                        ItemDescription = x.ItemDescription ?? "",
                        RequiredImageCount = x.RequiredImageCount
                    })
                    .ToList<object>();

                return items;
            }
            catch (Exception ex)
            {
                return new List<object>();
            }
        }

        public ApiResponseModel SaveManualServiceItems(Guid afeNumberId, List<ImageCountUpdateViewModel> items, Guid leaseLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                // Remove existing items for this AFE & LeaseLocation
                var existingItems = db.AFEJobTicketItemImageCounts
                    .Where(x => x.AFENumberId == afeNumberId && x.LeaseLocationId == leaseLocationId)
                    .ToList();

                if (existingItems.Any())
                {
                    db.AFEJobTicketItemImageCounts.RemoveRange(existingItems);
                }

                // Insert new items
                foreach (var item in items)
                {
                    // Get ItemCodeName of the current ItemCodeId
                    var itemCodeName = db.ItemCode
                        .Where(ic => ic.ItemCodeId == item.ItemCodeId)
                        .Select(ic => ic.ItemCodeName)
                        .FirstOrDefault();

                    if (string.IsNullOrEmpty(itemCodeName))
                        continue;

                    // Get all ItemCodeIds that match this ItemCodeName
                    var matchingItemCodes = db.ItemCode
                        .Where(ic => ic.ItemCodeName.ToLower() == itemCodeName.ToLower() && ic.Status == (int)StatusEnum.Active)
                        .Select(ic => ic.ItemCodeId)
                        .ToList();

                    // Insert all matching ItemCodeIds for this LeaseLocation
                    foreach (var itemCodeId in matchingItemCodes)
                    {
                        db.AFEJobTicketItemImageCounts.Add(new AFEJobTicketItemImageCount
                        {
                            Id = Guid.NewGuid(),
                            AFENumberId = afeNumberId,
                            LeaseLocationId = leaseLocationId,
                            ItemCodeId = itemCodeId,
                            ImageCount = item.ImageCount,
                            ItemsRequired = item.ItemsRequired,
                            CreatedDate = DateTime.Now
                        });
                    }
                }

                db.SaveChanges();

                response.Code = (int)HttpStatusCode.OK;
                response.Message = "Manual service items saved successfully for the selected Lease Location.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo SaveManualServiceItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to save manual service items.";
            }

            return response;
        }

        public ApiResponseModel MinimumRequiredImages(bool isMinimumRequiredimages, string AfeNumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrWhiteSpace(AfeNumberId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "AFE Number is required.";
                    return response;
                }

                AFENumber afeEntity = null;

                if (Guid.TryParse(AfeNumberId, out Guid parsedId))
                {
                    afeEntity = db.AFENumber.FirstOrDefault(c => c.AFENumberId == parsedId);
                }
                else
                {
                    // Check if record exists by name
                    afeEntity = db.AFENumber.FirstOrDefault(c => c.AFENumberOrAFEProperty == AfeNumberId);

                    // Auto-create if it doesn't exist
                    if (afeEntity == null)
                    {
                        afeEntity = new AFENumber
                        {
                            AFENumberOrAFEProperty = AfeNumberId,
                            MinimumRequiredImages = isMinimumRequiredimages,
                            CreatedDate = DateTime.UtcNow,
                            Status = 1 // Or whatever your default status is
                        };

                        db.AFENumber.Add(afeEntity);
                        db.SaveChanges();

                        response.Code = (int)HttpStatusCode.OK;
                        response.Message = "AFE created and MinimumRequiredImages set.";
                        return response;
                    }
                }

                if (afeEntity != null)
                {
                    afeEntity.MinimumRequiredImages = isMinimumRequiredimages;
                    db.SaveChanges();

                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "MinimumRequiredImages updated successfully.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "AFE not found.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo MinimumRequiredImages - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to toggle MinimumRequiredImages.";
            }

            return response;
        }

        public ApiResponseModel DeleteImageCountItem(string AfeNumberProperty, string itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var itemCodeName = db.ItemCode.Where(c => c.ItemCodeId.ToString() == itemCodeId).Select(c => c.ItemCodeName).FirstOrDefault();
                var itemCodeIds = db.ItemCode.Where(c => c.ItemCodeName == itemCodeName).Select(c => c.ItemCodeId).ToList();
                var AfeNumberId = db.AFENumber.Where(c => c.AFENumberOrAFEProperty == AfeNumberProperty).Select(c => c.AFENumberId).FirstOrDefault();
                var toRemove = db.AFEJobTicketItemImageCounts.Where(c => itemCodeIds.Contains(c.ItemCodeId) && c.AFENumberId == AfeNumberId).ToList();
                db.AFEJobTicketItemImageCounts.RemoveRange(toRemove);
                db.SaveChanges();
                response.Code = (int)HttpStatusCode.OK;
                response.Message = "AFEJobTicketItemImageCount deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberRepo DeleteImageCountItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to toggle MinimumRequiredImages.";
            }
            return response;
        }

        public ApiResponseModel CloseAFENumber(Guid afeNumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var afe = db.AFENumber.FirstOrDefault(x => x.AFENumberId == afeNumberId && x.Status != (int)StatusEnum.Deleted);
                if (afe == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = "AFE not found.";
                    return response;
                }


                if (!afe.EnableServiceItems.GetValueOrDefault() && !afe.MinimumRequiredImages.GetValueOrDefault())
                {
                    afe.ApprovedStatus = (int)ApprovedStatusEnum.Closed;
                    afe.UpdatedDate = DateTime.UtcNow;
                    db.Entry(afe).State = EntityState.Modified;
                    db.SaveChanges();

                    response.Code = (int)HttpStatusCode.OK;
                    response.Message = "AFE closed successfully.";
                    response.Data = afe.AFENumberId;
                    return response;
                }

                var afeNumber = afe.AFENumberOrAFEProperty;

                var usedJobTicketIds = db.JobTicket
                .Where(jt => jt.AFENumber != null
                && jt.AFENumber.Trim().ToLower() == afeNumber
                && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                .Select(jt => jt.JobTicketId)
                .ToList();

                var requiredItems = db.AFEJobTicketItemImageCounts
                    .Where(x => x.AFENumberId == afeNumberId)
                    .ToList();

                List<string> errors = new List<string>();

                foreach (var req in requiredItems)
                {
                    var itemCodeId = req.ItemCodeId;
                    int requiredImageCount = req.ImageCount;
                    int requiredItemCount = req.ItemsRequired ?? 0;

                    string itemName = db.ItemCode
                        .Where(ic => ic.ItemCodeId == itemCodeId)
                        .Select(ic => ic.ItemCodeName)
                        .FirstOrDefault() ?? itemCodeId.ToString();

                    bool serviceUsed = db.JobTicketServiceDetail
                        .Any(detail => usedJobTicketIds.Contains(detail.JobTicketId)
                                    && (detail.ItemCodeId == itemCodeId || detail.ServiceId == itemCodeId));

                    if (!serviceUsed)
                    {
                        errors.Add($"Item: {itemName} is not used in any approved Job Ticket.");
                        continue;
                    }

                    int actualImageCount = db.JobTicketDocuments
                        .Count(doc => usedJobTicketIds.Contains(doc.JobTicketId)
                                   && (doc.ItemCodeId == itemCodeId || doc.ItemCodeId == itemCodeId));

                    if (actualImageCount < requiredImageCount)
                    {
                        errors.Add($"Item: {itemName} requires {requiredImageCount} images, found {actualImageCount}.");
                    }

                    decimal totalQty = db.JobTicketServiceDetail
                        .Where(d => usedJobTicketIds.Contains(d.JobTicketId)
                                 && (d.ItemCodeId == itemCodeId || d.ServiceId == itemCodeId))
                        .Sum(d => (decimal?)d.Quantity) ?? 0;

                    if (totalQty < requiredItemCount)
                    {
                        errors.Add($"Item: {itemName} requires {requiredItemCount} items, but only {totalQty} were uploaded.");
                    }
                }

                if (errors.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = string.Join("\n", errors);
                    return response;
                }

                afe.ApprovedStatus = (int)ApprovedStatusEnum.Closed;
                afe.UpdatedDate = DateTime.UtcNow;
                db.Entry(afe).State = EntityState.Modified;
                db.SaveChanges();

                response.Code = (int)HttpStatusCode.OK;
                response.Message = "AFE closed successfully.";
                response.Data = afe.AFENumberId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CloseAFENumber Error: {ex.Message}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "An error occurred while closing AFE.";
            }

            return response;
        }

        public List<SelectListJTItemOption> GetJobTypesBySubCustomer(long subCustomerId)
        {
            try
            {
                //Get distinct ItemClassIds for the SubCustomer
                var itemClassIds = (from cps in db.CustomerPriceSheet
                                    join cpsd in db.CustomerPriceSheetDetail on cps.CustomerPriceSheetId equals cpsd.CustomerPriceSheetId
                                    where cps.CustomerId == subCustomerId
                                          && cps.Status == (int)StatusEnum.Active
                                    //&& cpsd.Status == (int)StatusEnum.Active
                                    select cpsd.ItemClassId).Distinct();

                //Map those ItemClassIds to JobClassTypes
                var jobClassTypes = (from jct in db.JobClassType
                                     join map in db.ItemClassJobClassTypeMappings on jct.JobClassTypeId equals map.JobClassTypeId
                                     where itemClassIds.Contains(map.ItemClassId)
                                           && jct.Status == (int)StatusEnum.Active
                                     orderby jct.JobClassTypeName
                                     select new SelectListJTItemOption
                                     {
                                         Text = jct.JobClassTypeName,
                                         Value = jct.JobClassTypeId.ToString(),
                                         IsTaxable = jct.TaxApplicable
                                     }).Distinct().ToList();

                return jobClassTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetJobTypesBySubCustomer - {ex}");
                return new List<SelectListJTItemOption>();
            }
        }

        public List<SelectListJTItemOption> GetJobTypesByCustomer(long customerId)
        {
            try
            {
                //Get distinct ItemClassIds for the Customer
                var itemClassIds = (from cps in db.CustomerPriceSheet
                                    join cpsd in db.CustomerPriceSheetDetail on cps.CustomerPriceSheetId equals cpsd.CustomerPriceSheetId
                                    where cps.CustomerId == customerId
                                          && cps.Status == (int)StatusEnum.Active
                                    //&& cpsd.Status == (int)StatusEnum.Active
                                    select cpsd.ItemClassId).Distinct();

                //Map those ItemClassIds to JobClassTypes
                var jobClassTypes = (from jct in db.JobClassType
                                     join map in db.ItemClassJobClassTypeMappings on jct.JobClassTypeId equals map.JobClassTypeId
                                     where itemClassIds.Contains(map.ItemClassId)
                                           && jct.Status == (int)StatusEnum.Active
                                     orderby jct.JobClassTypeName
                                     select new SelectListJTItemOption
                                     {
                                         Text = jct.JobClassTypeName,
                                         Value = jct.JobClassTypeId.ToString(),
                                         IsTaxable = jct.TaxApplicable
                                     }).Distinct().ToList();

                return jobClassTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketRepo GetJobTypesBySubCustomer - {ex}");
                return new List<SelectListJTItemOption>();
            }
        }
    }
}