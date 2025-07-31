using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Hosting;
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
using System.IO;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IManageAssetRepo
    {
        /// <summary>
        /// Get all manage asset from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ManageAssetList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all manage asset with job ticket detail from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTicketDetailsOfAsset(SearchRequestModel searchRequest);

        #region Methods of Asset Events
        /// <summary>
        /// Insert lost asset in database.
        /// </summary>
        /// <param name="request"><see cref="LostAssetViewModel"/>The LostAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveLostAsset(LostAssetViewModel request);

        /// <summary>
        /// Insert found asset in database.
        /// </summary>
        /// <param name="request"><see cref="FoundAssetViewModel"/>The FoundAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveFoundAsset(FoundAssetViewModel request);

        /// <summary>
        /// Insert broken asset in database.
        /// </summary>
        /// <param name="request"><see cref="BrokenAssetViewModel"/>The BrokenAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveBrokenAsset(BrokenAssetViewModel request);

        /// <summary>
        /// Insert repair asset in database.
        /// </summary>
        /// <param name="request"><see cref="RepairAssetViewModel"/>The RepairAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveRepairAsset(RepairAssetViewModel request);

        /// <summary>
        /// Insert dispose asset in database.
        /// </summary>
        /// <param name="request"><see cref="DisposeAssetViewModel"/>The DisposeAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveDisposeAsset(DisposeAssetViewModel request);

        /// <summary>
        /// Get all customer list.
        /// </summary>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel GetCustomerList();

        /// <summary>
        /// Get list of CustomerRepresentative,CustomerLeaseLocation based on customer
        /// </summary>
        /// <param name="CustomerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="FillCustomerLeaseLocationAndRepresentative"/> object.
        /// </returns>
        public FillCustomerLeaseLocationAndRepresentative AddLeaseStart(long CustomerId);

        /// <summary>
        /// Insert sell asset in database.
        /// </summary>
        /// <param name="request"><see cref="SellAssetViewModel"/>The SellAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveSellAsset(SellAssetViewModel request);

        /// <summary>
        /// Insert lease start asset in database.
        /// </summary>
        /// <param name="request"><see cref="LeaseStartAssetViewModel"/>The LeaseStartAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveLeaseStartAsset(LeaseStartAssetViewModel request, string changesMadeBy);

        /// <summary>
        /// Insert lease return asset in database.
        /// </summary>
        /// <param name="request"><see cref="LeaseReturnAssetViewModel"/>The LeaseReturnAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveLeaseReturnAsset(LeaseReturnAssetViewModel request);

        /// <summary>
        /// Get list of BranchLocation,AssetLocation.
        /// </summary>
        /// <returns>
        ///The <see cref="LeaseReturnAssetViewModel"/> object.
        /// </returns>
        public LeaseReturnAssetViewModel AddLeaseReturnAssetList();

        /// <summary>
        /// Get list of Customer,Employee.
        /// </summary>
        /// <returns>
        ///The <see cref="LeaseTransferAssetViewModel"/> object.
        /// </returns>
        public LeaseTransferAssetViewModel AddLeaseTransferAsset();

        /// <summary>
        /// Insert lease transfer asset in database.
        /// </summary>
        /// <param name="request"><see cref="LeaseTransferAssetViewModel"/>The LeaseTransferAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveLeaseTransferAsset(LeaseTransferAssetViewModel request);

        /// <summary>
        /// Get list of ReserveType,CustomerRepresentative,CustomerLocation,Employee and AssetLocation.
        /// </summary>
        /// <returns>
        ///The <see cref="ReserveAssetViewModel"/> object.
        /// </returns>
        public ReserveAssetViewModel AddReserveAssetList();

        /// <summary>
        /// Insert reserve asset in database.
        /// </summary>
        /// <param name="request"><see cref="ReserveAssetViewModel"/>The ReserveAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> 
        public ApiResponseModel SaveReserveAsset(ReserveAssetViewModel request);

        /// <summary>
        /// Get list of BranchLocation,Employee,CustomerLocation and AssetLocation.
        /// </summary>
        /// <param name="assignAssetId">The AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="CheckOutAssetViewModel"/> object.
        /// </returns>
        public CheckOutAssetViewModel AddCheckOutAsset(Guid assignAssetId);

        /// <summary>
        /// Insert check out asset in database.
        /// </summary>
        /// <param name="request"><see cref="CheckOutAssetViewModel"/>The CheckOutAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> 
        public ApiResponseModel SaveCheckOutAsset(CheckOutAssetViewModel request, string changesMadeBy);

        /// <summary>
        /// Get list of BranchLocation,Employee and AssetLocation.
        /// </summary>
        /// <param name="assignAssetId">The AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="CheckOutAssetViewModel"/> object.
        /// </returns>
        public ApiResponseModel AddCheckInAsset(Guid assignAssetId);

        /// <summary>
        /// Insert check in asset in database.
        /// </summary>
        /// <param name="request"><see cref="CheckInAssetViewModel"/>The CheckInAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> 
        public ApiResponseModel SaveCheckInAsset(CheckInAssetViewModel request);

        #endregion

        #region Methods Of Edit Asset 
        /// <summary>
        /// Insert asset photos in database.
        /// </summary>
        /// <param name="request"><see cref="AssetPhotosViewModel"/>The AssetPhotos model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveAssetPhotos(AssetPhotosViewModel request);

        /// <summary>
        /// Delete asset photo by perticular asset photos id from database.
        /// </summary>
        /// <param name="assetPhotoId">The AssetPhotos identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel DeleteAssetPhoto(Guid assetPhotoId);

        /// <summary>
        /// Get asset basic details with photos
        /// </summary>
        /// <param name="assignAssetId">The AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel GetEditAssetHeaderDetails(Guid assignAssetId);

        /// <summary>
        /// Get all details of perticular asset based on assign asset id from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditAssetDetailList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list like DocumentTypes data
        /// </summary>
        /// <returns>
        ///The <see cref="AssetDocumentViewModel"/> object.
        /// </returns>
        public AssetDocumentViewModel AddAssetDocument();

        /// <summary>
        /// Get dropdown list like Vendors,Expense and AssignAssetName data
        /// </summary>
        /// <param name="id">The AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="AssetExpenseViewModel"/> object.
        /// </returns>
        public AssetExpenseViewModel AddAssetExpense(Guid id);


        /// <summary>
        /// Get details of asset expense based on perticular asset expense id.
        /// </summary>
        /// <param name="id">tje AssetExpense identifier.</param>
        /// <returns>
        ///The <see cref="AssetExpenseViewModel"/> object.
        /// </returns>
        AssetExpenseViewModel EditAssetExpense(Guid expenseId);

        /// <summary>
        /// Insert or insert asset document in database.
        /// </summary>
        /// <param name="request"><see cref="AssetDocumentViewModel"/>The AssetDocument model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel SaveAssetDocument(AssetDocumentViewModel request);

        /// <summary>
        /// Insert or insert asset expense in database.
        /// </summary>
        /// <param name="request"><see cref="AssetExpenseViewModel"/>The AssetExpense model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveAssetExpense(AssetExpenseViewModel request);

        /// <summary>
        /// Delete asset document by perticular asset document id from database.
        /// </summary>
        /// <param name="documentId">The AssetDocument identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel DeleteAssetDocument(Guid documentId);

        /// <summary>
        /// Delete asset expense by perticular asset expense id from database.
        /// </summary>
        /// <param name="expenseId">The AssetExpense identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteExpense(Guid expenseId);

        /// <summary>
        /// Get all merged asset of perticular asset based on assign asset id from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditMergedAssetList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list like AssignAssetNo data
        /// </summary>
        /// <param name="AssignAssetId">the AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="AssetDocumentViewModel"/> object.
        /// </returns>
        public MergeAssetViewModel AddMergeAsset(Guid AssignAssetId);

        /// <summary>
        /// Store merge asset to parent or child in database.
        /// </summary>
        /// <param name="request"><see cref="SaveMergeAssetViewModel"/>The SaveMergeAsset model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel MergeAssetToParentOrChild(SaveMergeAssetViewModel request);

        /// <summary>
        /// Remove merge asset link in database.
        /// </summary>
        /// <param name="request"><see cref="UnlinkAssetViewModel"/>The UnlinkAsset model.</param>
        /// <param name="UpdatedBy">Current login userid.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel UnlinkMergedAsset(UnlinkAssetViewModel request, Guid UpdatedBy);

        /// <summary>
        /// Update merge assign asset as transact as a whole based on perticular assign asset in database.
        /// </summary>
        /// <param name="request"><see cref="UpdateTransactAsAWholeViewModel"/>The UpdateTransactAsAWhole model.</param>
        /// <param name="UpdatedBy">Current login userid.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        public ApiResponseModel UpdateTransactAsAWhole(UpdateTransactAsAWholeViewModel request, Guid UpdatedBy);

        /// <summary>
        /// Get all asset expense from database based on assign asset.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditAssetExpenseList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all asset document from database based on assign asset.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditAssetDocumentList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all asset reservation from database based on assign asset.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditAssetReservationList(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all asset history from database based on assign asset.
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEditAssetHistoryList(SearchRequestModel searchRequest);

        #endregion
        /// <summary>
        /// Delete assign asset if not in used by perticular assign asset id from database.
        /// </summary>
        /// <param name="id">The AssignAsset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteAsset(Guid id);

        /// <summary>
        /// Get dropdown list data like AssignmentType,Department,Supervisor,BranchLocation,AssetCategory and AssetLocation.
        /// </summary>
        /// <returns>
        ///The <see cref="AssignAssetsViewModel"/> object.
        /// </returns>
        AssignAssetsViewModel AddNewAsset();

        /// <summary>
        /// Get list of Item Class based on Asset Category.
        /// </summary>
        /// <param name="assetCategoryId">The AssetCategory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemClassList(Guid assetCategoryId);

        /// <summary>
        /// This is use for grid column Status dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabStatusFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for grid column Customer dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabCustomerFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for grid column Customer Represenatative dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabCustomerRepresenatativeFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for grid column Branch Location dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabBranchLocationFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for grid column Asset Location dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for grid column AssignedTo dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DetailTabAssignedToFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for document tab grid column File Type dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentTabFileTypeFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for document tab grid column File Name dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentTabFileNameFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for document tab grid column Document Type dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentTabDocumentTypeFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for document tab grid column Added By dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DocumentTabAddedByFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for reserve tab grid column Reserve Type dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabReserveTypeFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for reserve tab grid column Customer dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabCustomerFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for reserve tab grid column Customer Representative dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabCustomerRepresentativeFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for reserve tab grid column Branch Location dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabBranchLocationFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for reserve tab grid column Asset Location dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for reserve tab grid column AssignedTo dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ReserveTabAssignedToFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for expense tab grid column Expense Type dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ExpenseTabExpenseTypeFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for expense tab grid column Vendor Name dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ExpenseTabVendorNameFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for expense tab grid column Source dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ExpenseTabSourceFilter(Guid assignAssetId);

        /// <summary>
        /// This is use for history tab grid column Event dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HistoryTabEventFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use history tab for grid column AssignedTo dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HistoryTabAssignedToFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for history tab grid column Asset Location dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HistoryTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for history tab grid column Status dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HistoryTabStatusFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for history tab grid column ActionBy dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="currentUserId">The Current login userid identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel HistoryTabActionByFilter(Guid assignAssetId, Guid currentUserId);

        /// <summary>
        /// This is use for income tab grid column like "fieldName" dropdown filter
        /// </summary>
        /// <param name="assignAssetId">The Assign Asset identifier.</param>
        /// <param name="fieldName">This is flag for tab type like Equipment,Hauler etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel IncomeTabFilter(Guid assignAssetId, string fieldName);

        ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);
    }
    public class ManageAssetRepo : IManageAssetRepo
    {
        private readonly ILogger<ManageAssetRepo> _logger;
        public RogueDbContext db;
        public IHostEnvironment _hostingEnvironment;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ManageAssetRepo(ILogger<ManageAssetRepo> logger, RogueDbContext _db, IHostEnvironment hostingEnvironment, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel ManageAssetList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ManageAssetListViewModelData manageAssetListViewModelData = new ManageAssetListViewModelData();
                List<ManageAssetListViewModel> model = new List<ManageAssetListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_ManageAssetList")
                   .WithSqlParam("UserId", searchRequest.UserId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<ManageAssetListViewModel>().ToList();
                   });

                IQueryable<ManageAssetListViewModel> manageAssetListViewModel = model.AsQueryable<ManageAssetListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower();
                    manageAssetListViewModel = manageAssetListViewModel.Where(e => e.AssetId.ToLower().Contains(searchText) ||
                                                         e.ItemDescription.ToLower().Contains(searchText) ||
                                                         (e.Brand != null && e.Brand.ToLower().Contains(searchText)) ||
                                                         e.CreatedByName.ToLower().Contains(searchText) ||
                                                         (e.PurchasedFrom != null && e.PurchasedFrom.ToLower().Contains(searchText)) ||
                                                         (e.Model != null && e.Model.ToLower().Contains(searchText)) ||
                                                         (e.SerialOrVin != null && e.SerialOrVin.ToLower().Contains(searchText)) ||
                                                         (e.BranchLocationName != null && e.BranchLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssetLocationName != null && e.AssetLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssetCategoryName != null && e.AssetCategoryName.ToLower().Contains(searchText)) ||
                                                         (e.DepartmentName != null && e.DepartmentName.ToLower().Contains(searchText)) ||
                                                         (e.AssignedToName != null && e.AssignedToName.ToLower().Contains(searchText)) ||
                                                         (e.Relation != null && e.Relation.ToLower().Contains(searchText)) ||
                                                         (e.LeasedTo != null && e.LeasedTo.ToLower().Contains(searchText)) ||
                                                         (e.CustomerLocationName != null && e.CustomerLocationName.ToLower().Contains(searchText)) ||
                                                         (e.Notes != null && e.Notes.ToLower().Contains(searchText)) ||
                                                         (e.Status != null && e.Status.ToLower().Contains(searchText)) ||
                                                         (e.EventName != null && e.EventName.ToLower().Contains(searchText)) ||
                                                          e.Cost.ToString().Contains(searchText)
                                                 );

                }
                manageAssetListViewModel = manageAssetListViewModel.ApplyFiltering(searchRequest.request.Filters);
                manageAssetListViewModelData.Total = manageAssetListViewModel.Count();
                manageAssetListViewModel = manageAssetListViewModel.ApplySorting(searchRequest.request.Sorts);
                manageAssetListViewModel = manageAssetListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                manageAssetListViewModelData.Data = manageAssetListViewModel.ToList();
                response.Data = manageAssetListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ManageAssetList - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetTicketDetailsOfAsset(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                TicketDetailsOfAssetViewModelData ticketDetailsOfAssetViewModelData = new TicketDetailsOfAssetViewModelData();
                var tabName = (from aa in db.AssignAsset
                               join ac in db.AssetCategory on aa.AssetCategoryId equals ac.AssetCategoryId
                               where ac.Status == (int)StatusEnum.Active
                               join ic in db.ItemCategory on ac.ItemCategoryId equals ic.ItemCategoryId
                               where ic.Status == (int)StatusEnum.Active
                               join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                               where psm.Status == (int)StatusEnum.Active
                               join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                               where jtc.Status == (int)StatusEnum.Active
                               where aa.IsDeleted == false && aa.Id == searchRequest.AssignAssetId
                               select
                                   jtc.Name
                           ).FirstOrDefault();
                IQueryable<TicketDetailsOfAssetViewModel> ticketDetailsOfAssetViewModel;
                if (tabName == "Fleet")
                {
                    ticketDetailsOfAssetViewModel = (from e in db.AssignAsset
                                                     join a in db.JobTicketFleetDetail on e.Id equals a.AssignAssetId into aa
                                                     from jfd in aa.DefaultIfEmpty()
                                                     join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                                     join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                                     join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                     join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                                     join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                     join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                     join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                                     where e.IsDeleted == false && e.Id == searchRequest.AssignAssetId
                                                     orderby jt.CreatedDate descending
                                                     let ticketTotal = jt.EmployeeDetailTotalAmount + jt.FleetDetailTotalAmount + jt.EquipmentsDetailTotalAmount + jt.HaulDetailTotalAmount + jt.ServiceDetailTotalAmount + jt.MaterialDetailTotalAmount
                                                     select new TicketDetailsOfAssetViewModel()
                                                     {
                                                         JobTicketId = jt.JobTicketId,
                                                         AssignAssetId = e.Id,
                                                         ServiceDate = jt.JobDate,
                                                         JobTicketNo = jt.JobTicketNo,
                                                         AFENumber = jt.AFENumber,
                                                         BillingTypeName = bt.BilingTypeName,
                                                         CustomerName = cst.CustomerName,
                                                         JobClassType = jct.JobClassTypeName,
                                                         LeaseLocationName = ll.LeaseLocationName,
                                                         SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                         OrderedBy = ucb.FirstName + ' ' + ucb.LastName,
                                                         TicketTotal = ticketTotal
                                                     });
                }
                else if (tabName == "Equipment")
                {
                    ticketDetailsOfAssetViewModel = (from e in db.AssignAsset
                                                     join a in db.JobTicketEquipmentsDetail on e.Id equals a.AssignAssetId into aa
                                                     from jfd in aa.DefaultIfEmpty()
                                                     join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                                     join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                                     join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                     join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                                     join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                     join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                     join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                                     where e.IsDeleted == false && e.Id == searchRequest.AssignAssetId
                                                     orderby jt.CreatedDate descending
                                                     let ticketTotal = jt.EmployeeDetailTotalAmount + jt.FleetDetailTotalAmount + jt.EquipmentsDetailTotalAmount + jt.HaulDetailTotalAmount + jt.ServiceDetailTotalAmount + jt.MaterialDetailTotalAmount
                                                     select new TicketDetailsOfAssetViewModel()
                                                     {
                                                         JobTicketId = jt.JobTicketId,
                                                         AssignAssetId = e.Id,
                                                         ServiceDate = jt.JobDate,
                                                         JobTicketNo = jt.JobTicketNo,
                                                         AFENumber = jt.AFENumber,
                                                         BillingTypeName = bt.BilingTypeName,
                                                         CustomerName = cst.CustomerName,
                                                         JobClassType = jct.JobClassTypeName,
                                                         LeaseLocationName = ll.LeaseLocationName,
                                                         SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                         OrderedBy = ucb.FirstName + ' ' + ucb.LastName,
                                                         TicketTotal = ticketTotal
                                                     });
                }
                else if (tabName == "Hauler")
                {
                    ticketDetailsOfAssetViewModel = (from e in db.AssignAsset
                                                     join a in db.JobTicketHaulDetail on e.Id equals a.AssignAssetId into aa
                                                     from jfd in aa.DefaultIfEmpty()
                                                     join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                                     join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                                     join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                     join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                                     join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                     join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                     join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                                     where e.IsDeleted == false && e.Id == searchRequest.AssignAssetId
                                                     orderby jt.CreatedDate descending
                                                     let ticketTotal = jt.EmployeeDetailTotalAmount + jt.FleetDetailTotalAmount + jt.EquipmentsDetailTotalAmount + jt.HaulDetailTotalAmount + jt.ServiceDetailTotalAmount + jt.MaterialDetailTotalAmount
                                                     select new TicketDetailsOfAssetViewModel()
                                                     {
                                                         JobTicketId = jt.JobTicketId,
                                                         AssignAssetId = e.Id,
                                                         ServiceDate = jt.JobDate,
                                                         JobTicketNo = jt.JobTicketNo,
                                                         AFENumber = jt.AFENumber,
                                                         BillingTypeName = bt.BilingTypeName,
                                                         CustomerName = cst.CustomerName,
                                                         JobClassType = jct.JobClassTypeName,
                                                         LeaseLocationName = ll.LeaseLocationName,
                                                         SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                         OrderedBy = ucb.FirstName + ' ' + ucb.LastName,
                                                         TicketTotal = ticketTotal
                                                     });
                }
                else if (tabName == "Service")
                {
                    ticketDetailsOfAssetViewModel = (from e in db.AssignAsset
                                                     join a in db.JobTicketServiceDetail on e.Id equals a.AssignAssetId into aa
                                                     from jfd in aa.DefaultIfEmpty()
                                                     join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                                     join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                                     join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                     join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                                     join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                     join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                     join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                                     where e.IsDeleted == false && e.Id == searchRequest.AssignAssetId
                                                     orderby jt.CreatedDate descending
                                                     let ticketTotal = jt.EmployeeDetailTotalAmount + jt.FleetDetailTotalAmount + jt.EquipmentsDetailTotalAmount + jt.HaulDetailTotalAmount + jt.ServiceDetailTotalAmount + jt.MaterialDetailTotalAmount
                                                     select new TicketDetailsOfAssetViewModel()
                                                     {
                                                         JobTicketId = jt.JobTicketId,
                                                         AssignAssetId = e.Id,
                                                         ServiceDate = jt.JobDate,
                                                         JobTicketNo = jt.JobTicketNo,
                                                         AFENumber = jt.AFENumber,
                                                         BillingTypeName = bt.BilingTypeName,
                                                         CustomerName = cst.CustomerName,
                                                         JobClassType = jct.JobClassTypeName,
                                                         LeaseLocationName = ll.LeaseLocationName,
                                                         SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                         OrderedBy = ucb.FirstName + ' ' + ucb.LastName,
                                                         TicketTotal = ticketTotal
                                                     });
                }
                else  // Material
                {
                    ticketDetailsOfAssetViewModel = (from e in db.AssignAsset
                                                     join a in db.JobTicketMaterialDetail on e.Id equals a.AssignAssetId into aa
                                                     from jfd in aa.DefaultIfEmpty()
                                                     join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                                     where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                                     join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                                     join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                                     join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                                     join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                                     join sup in db.Employee on jt.SupervisorId equals sup.ID
                                                     join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                                     where e.IsDeleted == false && e.Id == searchRequest.AssignAssetId
                                                     orderby jt.CreatedDate descending
                                                     let ticketTotal = jt.EmployeeDetailTotalAmount + jt.FleetDetailTotalAmount + jt.EquipmentsDetailTotalAmount + jt.HaulDetailTotalAmount + jt.ServiceDetailTotalAmount + jt.MaterialDetailTotalAmount
                                                     select new TicketDetailsOfAssetViewModel()
                                                     {
                                                         JobTicketId = jt.JobTicketId,
                                                         AssignAssetId = e.Id,
                                                         ServiceDate = jt.JobDate,
                                                         JobTicketNo = jt.JobTicketNo,
                                                         AFENumber = jt.AFENumber,
                                                         BillingTypeName = bt.BilingTypeName,
                                                         CustomerName = cst.CustomerName,
                                                         JobClassType = jct.JobClassTypeName,
                                                         LeaseLocationName = ll.LeaseLocationName,
                                                         SupervisorName = sup.FirstName + ' ' + sup.LastName,
                                                         OrderedBy = ucb.FirstName + ' ' + ucb.LastName,
                                                         TicketTotal = ticketTotal
                                                     });
                }
                //IQueryable<TicketDetailsOfAssetViewModel> ticketDetailsOfAssetViewModel = fleetAssets.Concat(equipmentAssets).Concat(haulAssets).Concat(serviceAssets).Concat(materialAssets);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    var searchTextLower = searchRequest.searchText.ToLower();
                    ticketDetailsOfAssetViewModel = ticketDetailsOfAssetViewModel.Where(e => e.JobTicketNo.ToLower().Contains(searchTextLower)
                                                    || e.AFENumber.ToLower().Contains(searchTextLower)
                                                    || e.BillingTypeName.ToLower().Contains(searchTextLower)
                                                    || e.CustomerName.ToLower().Contains(searchTextLower)
                                                    || e.JobClassType.ToLower().Contains(searchTextLower)
                                                    || e.LeaseLocationName.ToLower().Contains(searchTextLower)
                                                    || e.SupervisorName.ToLower().Contains(searchTextLower)
                                                    || e.OrderedBy.ToLower().Contains(searchTextLower)
                                                    || e.TicketTotal.ToString().Contains(searchTextLower)
                                                    );
                }
                ticketDetailsOfAssetViewModel = ticketDetailsOfAssetViewModel.ApplyFiltering(searchRequest.request.Filters);
                ticketDetailsOfAssetViewModelData.Total = ticketDetailsOfAssetViewModel.Count();
                ticketDetailsOfAssetViewModel = ticketDetailsOfAssetViewModel.ApplySorting(searchRequest.request.Sorts);
                ticketDetailsOfAssetViewModel = ticketDetailsOfAssetViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                ticketDetailsOfAssetViewModelData.Data = ticketDetailsOfAssetViewModel.ToList();
                response.Data = ticketDetailsOfAssetViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetTicketDetailsOfAsset - {ex }");
                return null;
            }
        }

        #region Methods of Asset Events

        #region Lost Asset
        public ApiResponseModel SaveLostAsset(LostAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[LostAsset] table

                        LostAsset lostAsset = new LostAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            LostDate = request.LostDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.LostAsset.Add(lostAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "LOST/MISSING");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Lost Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveLostAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Lost Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveLostAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lost Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #region Found Asset
        public ApiResponseModel SaveFoundAsset(FoundAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[FoundAsset] table

                        FoundAsset foundAsset = new FoundAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            FoundDate = request.FoundDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.FoundAsset.Add(foundAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "FOUND");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Found Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveFoundAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Found Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveFoundAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Found Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #region Repair Asset
        public ApiResponseModel SaveRepairAsset(RepairAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[RepairAsset] table

                        RepairAsset repairAsset = new RepairAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            ScheduleOn = request.ScheduleOn,
                            IsAssignedToEmp = request.IsAssignedToEmp,
                            RepairCost = request.RepairCost,
                            IsCompleted = request.IsCompleted,
                            CompletedOn = request.CompletedOn,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.RepairAsset.Add(repairAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "REPAIR");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = null,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Repair Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveRepairAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Repair Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveRepairAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Repair Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #region Broken Asset
        public ApiResponseModel SaveBrokenAsset(BrokenAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[BrokenAsset] table

                        BrokenAsset brokenAsset = new BrokenAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            BrokenOn = request.BrokenOn,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.BrokenAsset.Add(brokenAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "BROKEN");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table
                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Broken Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveBrokenAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Broken Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveBrokenAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Broken Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #region Dispose Asset
        public ApiResponseModel SaveDisposeAsset(DisposeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[DisposeAsset] table

                        DisposeAsset disposeAsset = new DisposeAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            DisposedOn = request.DisposedOn,
                            CustomerId = request.CustomerId,
                            CustomerRepId = request.CustomerRepId,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.DisposeAsset.Add(disposeAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "DISPOSE");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = null,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Dispose Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveDisposeAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Dispose Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveDisposeAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Dispose Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetCustomerList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> customerList = new List<SelectListItem>();
                customerList = (from r in db.Customer
                                where r.Status == (int)StatusEnum.Active
                                orderby r.CustomerName ascending
                                select new SelectListItem()
                                {
                                    Text = r.CustomerName,
                                    Value = r.CustomerId.ToString(),
                                }).ToList();

                if (customerList == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Message = "Success.";
                    response.Data = customerList;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetCustomerList - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetCustomerList failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }
        #endregion

        #region Sell Asset
        public ApiResponseModel SaveSellAsset(SellAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Sell Asset detail into [dbo].[SellAsset] table

                        SellAsset sellAsset = new SellAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            CustomerId = request.CustomerId,
                            CustomerRepresentativeId = request.CustomerRepresentativeId,
                            SaleDate = request.SaleDate,
                            SaleAmount = request.SaleAmount,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.SellAsset.Add(sellAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "SELL");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = null,
                            Notes = string.Empty,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Sell Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveSellAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Sell Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveLostAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lost Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #region Lease Return Asset
        public ApiResponseModel SaveLeaseReturnAsset(LeaseReturnAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[LeaseReturnAsset] table

                        LeaseReturnAsset leaseReturnAsset = new LeaseReturnAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            LeaseEndDate = request.LeaseEndDate,
                            BranchLocationId = request.BranchLocationId,
                            AssetLocationId = request.AssetLocationId,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.LeaseReturnAsset.Add(leaseReturnAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "LEASE RETURN");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = request.AssetLocationId,
                            DueDate = request.LeaseEndDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Lease Return Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveLeaseReturnAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Lease Return Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveLeaseReturnAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Return Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public LeaseReturnAssetViewModel AddLeaseReturnAssetList()
        {
            try
            {
                LeaseReturnAssetViewModel leaseReturnAssetViewModel = new LeaseReturnAssetViewModel
                {
                    BranchLocationList = (from b in db.BranchLocation
                                          where b.Status == (int)StatusEnum.Active
                                          orderby b.BranchLocationName
                                          select new SelectListItem()
                                          {
                                              Text = b.BranchLocationName,
                                              Value = b.BranchId.ToString(),
                                          }).ToList(),
                    AssetLocationList = (from al in db.AssetLocation
                                         where al.Status == (int)StatusEnum.Active
                                         orderby al.AssetLocationName
                                         select new SelectListItem()
                                         {
                                             Text = al.AssetLocationName,
                                             Value = al.AssetLocationId.ToString(),
                                         }).ToList()
                };
                return leaseReturnAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddLeaseReturnAssetList - {ex}");
                return null;
            }
        }
        #endregion

        #region Lease Start Asset

        public ApiResponseModel SaveLeaseStartAsset(LeaseStartAssetViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Sell Asset detail into [dbo].[LeaseStartAsset] table

                        LeaseStartAsset leaseStartAsset = new LeaseStartAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            LeaseBeginsDate = request.LeaseBeginsDate,
                            LeaseEndDate = request.LeaseEndDate,
                            CustomerId = request.CustomerId,
                            CustomerRepresentativeId = request.CustomerRepresentativeId,
                            CustomerLocationId = request.CustomerLocationId,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now,
                            ApprovedStatus = (int)ApprovedStatusEnum.Approved
                        };
                        db.LeaseStartAsset.Add(leaseStartAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "LEASE");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = null,
                            DueDate = request.LeaseEndDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Lease Start Asset {CommonString.SaveMsg}";

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveSellAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Lease Start Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveLeaseStartAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Start Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public FillCustomerLeaseLocationAndRepresentative AddLeaseStart(long CustomerId)
        {
            try
            {
                FillCustomerLeaseLocationAndRepresentative foremanWithLeaselocation = new FillCustomerLeaseLocationAndRepresentative
                {
                    ListOfCustomerRepresentative = (from cr in db.CustomerForeman
                                                    where cr.Status == (int)StatusEnum.Active
                                                    && cr.CustomerId == CustomerId
                                                    orderby cr.FirstName + ' ' + cr.LastName ascending
                                                    select new SelectListItem()
                                                    {
                                                        Text = cr.FirstName + ' ' + cr.LastName,
                                                        Value = cr.CustomerForemanId.ToString(),
                                                    }).ToList(),
                    ListOfCustomerLocation = (from ll in db.LeaseLocation
                                              where ll.Status == (int)StatusEnum.Active
                                              && ll.CustomerId == CustomerId
                                              orderby ll.LeaseLocationName ascending
                                              select new SelectListItem()
                                              {
                                                  Text = ll.LeaseLocationName,
                                                  Value = ll.LeaseLocationId.ToString(),
                                              }).ToList()
                };
                return foremanWithLeaselocation;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddLeaseStart - {ex}");
                return null;
            }
        }


        #endregion

        #region Lease Transfer Asset

        public LeaseTransferAssetViewModel AddLeaseTransferAsset()
        {
            try
            {
                LeaseTransferAssetViewModel leaseTransferAssetViewModel = new LeaseTransferAssetViewModel
                {
                    ListOfCustomer = (from r in db.Customer
                                      where r.Status == (int)StatusEnum.Active
                                      select new SelectListItem()
                                      {
                                          Text = r.CustomerName,
                                          Value = r.CustomerId.ToString(),
                                      }).ToList(),
                    ListOfEmployee = (from u in db.Employee
                                      //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      //where r.Status == (int)StatusEnum.Active
                                      where u.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                      orderby u.FirstName + ' ' + u.LastName
                                      select new SelectListItem()
                                      {
                                          Text = u.FirstName + ' ' + u.LastName,
                                          Value = u.ID.ToString(),
                                      }).ToList()
                };
                return leaseTransferAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddLeaseStart - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveLeaseTransferAsset(LeaseTransferAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Sell Asset detail into [dbo].[LeaseTransferAsset] table

                        LeaseTransferAsset leaseTransferAsset = new LeaseTransferAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            LeaseBeginsDate = request.LeaseBeginsDate,
                            LeaseEndDate = request.LeaseEndDate,
                            CustomerId = request.CustomerId,
                            CustomerRepresentativeId = request.CustomerRepresentativeId,
                            CustomerLocationId = request.CustomerLocationId,
                            SupervisorId = request.SupervisorId,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.LeaseTransferAsset.Add(leaseTransferAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "LEASE TRANSFER");

                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = request.SupervisorId,
                            AssetLocationId = null,
                            DueDate = request.LeaseEndDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);
                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.SupervisorId = request.SupervisorId;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Lease Transfer Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveLeaseTransferAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Lease Transfer Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveLeaseTransferAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Lease Transfer Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        #endregion

        #region Reserve Asset
        public ApiResponseModel SaveReserveAsset(ReserveAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    foreach (Guid assignAssetId in request.AssignAssetIds)
                    {
                        #region Save Lost Asset detail into [dbo].[ReserveAsset] table

                        ReserveAsset reserveAsset = new ReserveAsset
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            ReserveBeginsDate = request.ReserveBeginsDate,
                            ReserveTypeId = request.ReserveTypeId,
                            IsReserveForCustomer = request.IsReserveForCustomer,
                            CustomerRepresentativeId = request.CustomerRepresentativeId,
                            CustomerLocationId = request.CustomerLocationId,
                            EmployeeId = request.EmployeeId,
                            AssetLocationId = request.AssetLocationId,
                            ReserveEndsDate = request.ReserveEndsDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.ReserveAsset.Add(reserveAsset);

                        #endregion

                        AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "RESERVE");
                        AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == assignAssetId);
                        #region Add New Entry in [dbo].[AssetEventHistory] table

                        AssetEventHistory assetEventHistory = new AssetEventHistory
                        {
                            Id = Guid.NewGuid(),
                            AssignAssetId = assignAssetId,
                            AssetEventAndStatusId = assetEventAndStatus.ID,
                            SupervisorId = assignAsset.SupervisorId,
                            AssetLocationId = request.AssetLocationId,
                            DueDate = request.ReserveEndsDate,
                            Notes = request.Notes,
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetEventHistory.Add(assetEventHistory);

                        #endregion

                        #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table

                        if (assignAsset != null)
                        {
                            assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                            assignAsset.UpdatedBy = request.CreatedBy;
                            assignAsset.UpdatedDate = DateTime.Now;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }

                        #endregion
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Reserve Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveReserveAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Reserve Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveReserveAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Reserve Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ReserveAssetViewModel AddReserveAssetList()
        {
            try
            {
                List<SelectListItem> staticReserveTypeList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Check Out", Value = "1" },
                    new SelectListItem{ Text="Lease", Value = "2" },
                };
                ReserveAssetViewModel reserveAssetViewModel = new ReserveAssetViewModel
                {
                    ReserveTypeList = staticReserveTypeList,
                    CustomerRepresentativeList = (from cr in db.CustomerForeman
                                                  where cr.Status == (int)StatusEnum.Active
                                                  orderby (cr.FirstName + " " + cr.LastName) ascending
                                                  select new SelectListItem()
                                                  {
                                                      Text = cr.FirstName + " " + cr.LastName,
                                                      Value = cr.CustomerForemanId.ToString(),
                                                  }).ToList(),
                    CustomerLocationList = (from ll in db.LeaseLocation
                                            where ll.Status == (int)StatusEnum.Active
                                            orderby ll.LeaseLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = ll.LeaseLocationName,
                                                Value = ll.LeaseLocationId.ToString(),
                                            }).ToList(),
                    EmployeeList = (from u in db.Employee
                                    //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                    //join r in db.Role on ur.RoleId equals r.RoleId
                                    //where r.Status == (int)StatusEnum.Active
                                    //&& r.RoleName == "Employee"
                                    orderby u.FirstName + ' ' + u.LastName
                                    select new SelectListItem()
                                    {
                                        Text = u.FirstName + ' ' + u.LastName,
                                        Value = u.ID.ToString(),
                                    }).ToList(),
                    AssetLocationList = (from al in db.AssetLocation
                                         where al.Status == (int)StatusEnum.Active
                                         orderby al.AssetLocationName
                                         select new SelectListItem()
                                         {
                                             Text = al.AssetLocationName,
                                             Value = al.AssetLocationId.ToString(),
                                         }).ToList()
                };
                return reserveAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddReserveAssetList - {ex}");
                return null;
            }
        }

        #endregion

        #region Check Out Asset
        public CheckOutAssetViewModel AddCheckOutAsset(Guid assignAssetId)
        {
            try
            {
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                CheckOutAssetViewModel checkOutAssetViewModel = new CheckOutAssetViewModel
                {
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            orderby bl.BranchLocationName ascending
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString()
                                            }).ToList(),
                    ListOfEmployee = (from u in db.Employee
                                      //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                      //join r in db.Role on ur.RoleId equals r.RoleId
                                      //where r.Status == (int)StatusEnum.Active
                                      where u.Status == (int)StatusEnum.Active
                                      //&& r.RoleName == "Employee"
                                      //&& ur.UserId != assignAsset.SupervisorId
                                      orderby u.FirstName + ' ' + u.LastName
                                      select new SelectListItem()
                                      {
                                          Text = u.FirstName + ' ' + u.LastName,
                                          Value = u.ID.ToString()
                                      }).ToList(),
                    ListOfAssetLocation = (from al in db.AssetLocation
                                           where al.Status == (int)StatusEnum.Active
                                           orderby al.AssetLocationName
                                           select new SelectListItem()
                                           {
                                               Text = al.AssetLocationName,
                                               Value = al.AssetLocationId.ToString()
                                           }).ToList()
                };
                return checkOutAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddCheckOutAsset - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveCheckOutAsset(CheckOutAssetViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {

                    #region Save Check Out Asset detail into [dbo].[CheckOutAsset] table

                    CheckOutAsset checkOutAsset = new CheckOutAsset
                    {
                        Id = Guid.NewGuid(),
                        AssignAssetId = request.AssignAssetId,
                        CheckOutDate = request.CheckOutDate,
                        IsCheckedOutToEmployee = request.IsCheckedOutToEmployee,
                        EmployeeId = request.EmployeeId,
                        BranchLocationId = request.BranchLocationId,
                        AssetLocationId = request.AssetLocationId,
                        Notes = request.Notes,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now,
                        ApprovedStatus = (int)ApprovedStatusEnum.Approved
                    };
                    db.CheckOutAsset.Add(checkOutAsset);

                    #endregion

                    AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "CHECK OUT");
                    AssignAsset assignAsset = db.AssignAsset.OrderByDescending(p => p.CreatedDate).FirstOrDefault(p => p.Id == request.AssignAssetId);

                    #region Add New Entry in [dbo].[AssetEventHistory] table

                    AssetEventHistory assetEventHistory = new AssetEventHistory
                    {
                        Id = Guid.NewGuid(),
                        AssignAssetId = assignAsset.Id,
                        AssetEventAndStatusId = assetEventAndStatus.ID,
                        SupervisorId = request.EmployeeId,
                        AssetLocationId = request.AssetLocationId,
                        DueDate = null,
                        Notes = request.Notes,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now
                    };
                    db.AssetEventHistory.Add(assetEventHistory);

                    #endregion

                    #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table
                    if (assignAsset != null)
                    {
                        assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                        assignAsset.UpdatedBy = request.CreatedBy;
                        assignAsset.UpdatedDate = DateTime.Now;
                        db.Entry(assignAsset).State = EntityState.Modified;
                    }
                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Check Out Asset {CommonString.SaveMsg}";

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveCheckOutAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Check Out Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveCheckOutAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Check Out Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion


        #region Check In Asset

        public ApiResponseModel AddCheckInAsset(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CheckInAssetViewModel checkInAssetViewModel = (from raa in db.AssignAsset
                                                               join a in db.AssetLocation on raa.AssetLocationId equals a.AssetLocationId into aa
                                                               from al in aa.DefaultIfEmpty()
                                                               join b in db.BranchLocation on raa.BranchLocationId equals b.BranchId into bb
                                                               from bl in bb.DefaultIfEmpty()
                                                               join c in db.Employee on raa.SupervisorId equals c.ID into cc
                                                               from emp in cc.DefaultIfEmpty()
                                                               join d in db.CheckOutAsset on raa.Id equals d.AssignAssetId into dd
                                                               from coa in dd.DefaultIfEmpty()
                                                               where raa.Id == assignAssetId
                                                               orderby coa.CreatedDate descending
                                                               select new CheckInAssetViewModel()
                                                               {
                                                                   BranchLocationName = bl.BranchLocationName,
                                                                   CheckedInToEmployeeOrBranchLocation = coa.IsCheckedOutToEmployee ? "Employee" : "Location",//(Location=Branch Location)
                                                                   EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                                                   AssetLocationName = al.AssetLocationName,
                                                                   IsCheckedOutToEmployee = coa.IsCheckedOutToEmployee,
                                                                   EmployeeId = raa.SupervisorId,
                                                                   BranchLocationId = raa.BranchLocationId,
                                                                   AssetLocationId = raa.AssetLocationId ?? Guid.Empty, //AssetLocationId = raa.AssetLocationId.HasValue ? raa.AssetLocationId.Value : Guid.Empty,
                                                               }).FirstOrDefault();
                if (checkInAssetViewModel != null)
                {
                    checkInAssetViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                                  where bl.Status == (int)StatusEnum.Active
                                                                  orderby bl.BranchLocationName ascending
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = bl.BranchLocationName,
                                                                      Value = bl.BranchId.ToString()
                                                                  }).ToList();
                    checkInAssetViewModel.ListOfEmployee = (from u in db.Employee
                                                            //join ur in db.UserRoleMapping on u.ID equals ur.UserId
                                                            //join r in db.Role on ur.RoleId equals r.RoleId
                                                            //where r.Status == (int)StatusEnum.Active
                                                            where u.Status == (int)StatusEnum.Active
                                                            //&& r.RoleName == "Employee"
                                                            orderby u.FirstName + ' ' + u.LastName
                                                            select new SelectListItem()
                                                            {
                                                                Text = u.FirstName + ' ' + u.LastName,
                                                                Value = u.ID.ToString()
                                                            }).ToList();
                    checkInAssetViewModel.ListOfAssetLocation = (from al in db.AssetLocation
                                                                 where al.Status == (int)StatusEnum.Active
                                                                 orderby al.AssetLocationName
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = al.AssetLocationName,
                                                                     Value = al.AssetLocationId.ToString()
                                                                 }).ToList();
                    response.Data = checkInAssetViewModel;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddCheckInAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel SaveCheckInAsset(CheckInAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {

                    #region Save Check Out Asset detail into [dbo].[CheckOutAsset] table
                    CheckOutAsset checkOutAsset = db.CheckOutAsset.OrderByDescending(p => p.CreatedDate).FirstOrDefault(p => p.AssignAssetId == request.AssignAssetId);
                    if (checkOutAsset == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        return response;
                    }
                    CheckInAsset checkInAsset = new CheckInAsset
                    {
                        Id = Guid.NewGuid(),
                        CheckOutAssetId = checkOutAsset.Id,
                        CheckInDate = request.CheckInDate,
                        IsCheckedOutToEmployee = request.IsCheckedOutToEmployee,
                        BranchLocationId = request.BranchLocationId,
                        EmployeeId = request.EmployeeId,
                        AssetLocationId = request.AssetLocationId,
                        Notes = request.Notes,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now
                    };
                    db.CheckInAsset.Add(checkInAsset);

                    #endregion

                    AssetEventAndStatus assetEventAndStatus = db.AssetEventAndStatus.FirstOrDefault(x => x.Event.ToUpper() == "CHECK IN");
                    AssignAsset assignAsset = db.AssignAsset.OrderByDescending(p => p.CreatedDate).FirstOrDefault(p => p.Id == request.AssignAssetId);

                    #region Add New Entry in [dbo].[AssetEventHistory] table

                    AssetEventHistory assetEventHistory = new AssetEventHistory
                    {
                        Id = Guid.NewGuid(),
                        AssignAssetId = assignAsset.Id,
                        AssetEventAndStatusId = assetEventAndStatus.ID,
                        SupervisorId = null,
                        AssetLocationId = null,
                        DueDate = null,
                        Notes = request.Notes,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = DateTime.Now
                    };
                    db.AssetEventHistory.Add(assetEventHistory);

                    #endregion

                    #region Update AssetEventAndStatusId in [dbo].[AssignAsset] table
                    if (assignAsset != null)
                    {
                        assignAsset.AssetEventAndStatusId = assetEventAndStatus.ID;
                        assignAsset.UpdatedBy = request.CreatedBy;
                        assignAsset.UpdatedDate = DateTime.Now;
                        db.Entry(assignAsset).State = EntityState.Modified;
                    }
                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Check In Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveCheckInAsset - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Check In Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveCheckInAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Check In Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        #endregion

        #endregion

        #region Methods Of Edit Asset 

        public ApiResponseModel SaveAssetPhotos(AssetPhotosViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    SaveDoc doc = new SaveDoc();
                    AssetPhotos assetPhotos;
                    foreach (AssetPhotoInfo item in request.AssetPhotoInfos)
                    {
                        MemoryStream ms = new MemoryStream();
                        item.AssetPhotos.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();

                        assetPhotos = db.AssetPhotos.Where(p => p.Id == item.AssetPhotoId).FirstOrDefault();
                        if (assetPhotos != null)
                        {
                            if (!string.IsNullOrEmpty(base64))
                            {
                                //Remove old Image
                                doc.DeleteImage(assetPhotos.FileName, ImageTypeEnum.AssetPhotos, _hostingEnvironment);

                                //Save new Images
                                string name = Guid.NewGuid().ToString();
                                string savedImageName = doc.SaveImage(base64, ImageTypeEnum.AssetPhotos, name, _hostingEnvironment, ImageSendType.Base64);
                                assetPhotos.FileName = savedImageName;
                                assetPhotos.DisplayName = item.DisplayName;
                                assetPhotos.UpdatedBy = request.UpdatedBy;
                                assetPhotos.UpdatedDate = DateTime.Now;
                                assetPhotos.AssignAssetId = request.AssignAssetId;
                            }
                        }
                        else
                        {
                            #region Save New Image

                            string name = Guid.NewGuid().ToString();
                            string savedImageName = doc.SaveImage(base64, ImageTypeEnum.AssetPhotos, name, _hostingEnvironment, ImageSendType.Base64);

                            #endregion
                            assetPhotos = new AssetPhotos
                            {
                                CreatedBy = request.CreatedBy,
                                CreatedDate = DateTime.Now,
                                FileName = savedImageName,
                                DisplayName = item.DisplayName,
                                AssignAssetId = request.AssignAssetId
                            };
                            db.AssetPhotos.Add(assetPhotos);
                        }
                    }
                    db.SaveChanges();

                    transaction.Commit();
                    response.Message = $"Asset Photos {CommonString.SaveMsg}";
                    response.Data = request.AssignAssetId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveAssetPhotos - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Asset Photos {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveAssetPhotos - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Photos {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteAssetPhoto(Guid assetPhotoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                AssetPhotos assetPhotos = db.AssetPhotos.FirstOrDefault(p => p.Id == assetPhotoId);
                if (assetPhotos != null)
                {
                    doc.DeleteImage(assetPhotos.FileName, ImageTypeEnum.AssetPhotos, _hostingEnvironment);
                    db.AssetPhotos.Remove(assetPhotos);
                    db.SaveChanges();
                    response.Message = $"Asset Photo {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = $"No Asset Photo Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DeleteAssetPhoto - {ex }");
                response.Message = $"Asset Photo {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetEditAssetHeaderDetails(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                EditAssetHeaderDetailsViewModel assignAsset = (from aa in db.AssignAsset
                                                               join a in db.ItemCode on aa.ItemCodeId equals a.ItemCodeId into aaa
                                                               from itm in aaa.DefaultIfEmpty()
                                                               join b in db.PurchaseOrder on aa.PurchaseOrderId equals b.PurchaseOrderId into bbb
                                                               from po in bbb.DefaultIfEmpty()
                                                               join c in db.BranchLocation on aa.BranchLocationId equals c.BranchId into ccc
                                                               from bl in ccc.DefaultIfEmpty()
                                                               join d in db.AssetLocation on aa.AssetLocationId equals d.AssetLocationId into ddd
                                                               from al in ddd.DefaultIfEmpty()
                                                               join e in db.AssetCategory on aa.AssetCategoryId equals e.AssetCategoryId into eee
                                                               from acat in eee.DefaultIfEmpty()
                                                               join f in db.Department on aa.DepartmentId equals f.DepartmentId into fff
                                                               from dept in fff.DefaultIfEmpty()
                                                                   //join g in db.Users on aa.SupervisorId equals g.SupervisorId into ggg
                                                                   //from sup in ggg.DefaultIfEmpty()
                                                               join g in db.Employee on aa.SupervisorId equals g.ID into ggg
                                                               from sup in ggg.DefaultIfEmpty()
                                                               join h in db.AssetEventAndStatus on aa.AssetEventAndStatusId equals h.ID into hhh
                                                               from assetstatus in hhh.DefaultIfEmpty()
                                                               where aa.Id == assignAssetId
                                                               select new EditAssetHeaderDetailsViewModel
                                                               {
                                                                   Id = aa.Id,
                                                                   AssignAssetNo = aa.AssignAssetNo,
                                                                   PurchaseDate = aa.PurchaseDate == null ? po.CreatedDate.ToString("MM/dd/yyyy") : aa.PurchaseDate.Value.ToString("MM/dd/yyyy"),
                                                                   Cost = aa.Cost,
                                                                   Make = aa.Make,
                                                                   Model = aa.Model,
                                                                   PurchasedFrom = aa.PurchasedFrom,
                                                                   SerialNoOrVin = aa.SerialOrVin,
                                                                   BranchLocationName = bl.BranchLocationName,
                                                                   AssetLocationName = al.AssetLocationName,
                                                                   AssetCategoryName = acat.AssetCategoryName,
                                                                   DepartmentName = dept.DepartmentName,
                                                                   AssignedToName = sup.FirstName + ' ' + sup.LastName,
                                                                   AssetEventAndStatusId = aa.AssetEventAndStatusId,
                                                                   Status = aa.AssetEventAndStatusId == 0 ? "Available" : assetstatus.Status,
                                                                   EventName = assetstatus.EventName,
                                                                   ItemDescription = itm.ItemDescription
                                                               }).FirstOrDefault();
                if (assignAsset != null)
                {
                    List<AssetPhotoInfo> AssetPhotoInfos = (from ap in db.AssetPhotos
                                                            where ap.AssignAssetId == assignAssetId
                                                            select new AssetPhotoInfo
                                                            {
                                                                AssetPhotoId = ap.Id,
                                                                DisplayName = ap.DisplayName,
                                                                FileName = ap.FileName,
                                                                FullPath = _hostingEnvironment.ContentRootPath + doc.GetImageURL(ap.FileName, ImageTypeEnum.AssetPhotos)
                                                            }).ToList();
                    if (AssetPhotoInfos != null && AssetPhotoInfos.Count > 0)
                    {
                        AssetPhotosViewModel assetPhotosViewModel = new AssetPhotosViewModel
                        {
                            AssignAssetId = assignAssetId,
                            AssetPhotoInfos = AssetPhotoInfos
                        };
                        assignAsset.AssetPhotosViewModel = assetPhotosViewModel;
                    }
                    response.Data = assignAsset;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetHeaderDetails - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetEditAssetDetailList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                AssetDetailViewModelData assetDetailViewModelData = new AssetDetailViewModelData();
                List<AssetDetailViewModel> model = new List<AssetDetailViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_GetEditAssetDetailList")
                   .WithSqlParam("UserId", searchRequest.UserId)
                   .WithSqlParam("AssignAssetId", searchRequest.AssignAssetId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<AssetDetailViewModel>().ToList();
                   });

                IQueryable<AssetDetailViewModel> manageAssetListViewModel = model.AsQueryable<AssetDetailViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower().Trim();
                    manageAssetListViewModel = manageAssetListViewModel.Where(e => //e.Date.ToString().Contains(searchText) ||
                                                         (e.Status != null && e.Status.ToLower().Contains(searchText)) ||
                                                         (e.CustomerName != null && e.CustomerName.ToLower().Contains(searchText)) ||
                                                         (e.CustomerRepName != null && e.CustomerRepName.ToLower().Contains(searchText)) ||
                                                         //(e.StartDate != null && e.StartDate.ToString().Contains(searchText)) ||
                                                         //(e.EndDate != null && e.EndDate.ToString().Contains(searchText)) ||
                                                         (e.BranchLocationName != null && e.BranchLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssetLocationName != null && e.AssetLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssignedToName != null && e.AssignedToName.ToLower().Contains(searchText)) ||
                                                         (e.Notes != null && e.Notes.ToLower().Contains(searchText))
                                                 );

                }
                manageAssetListViewModel = manageAssetListViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetDetailViewModelData.Total = manageAssetListViewModel.Count();
                manageAssetListViewModel = manageAssetListViewModel.ApplySorting(searchRequest.request.Sorts);
                manageAssetListViewModel = manageAssetListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetDetailViewModelData.Data = manageAssetListViewModel.ToList();
                response.Data = assetDetailViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetDetailList - {ex }");
                return null;
            }
        }

        public AssetDocumentViewModel AddAssetDocument()
        {
            try
            {
                AssetDocumentViewModel assetDocumentViewModel = new AssetDocumentViewModel
                {
                    ListOfDocumentType = (from dtm in db.DocumentTypeMaster
                                          join dlm in db.DocumentLocationMaster on dtm.DocumentLocationId equals dlm.Id
                                          where dtm.Status == (int)StatusEnum.Active
                                          && dlm.DocumentLocationName == "Asset Document Tab"
                                          orderby dtm.DocumentTypeName
                                          select new SelectListItem()
                                          {
                                              Text = dtm.DocumentTypeName,
                                              Value = dtm.Id.ToString(),
                                          }).ToList()
                };
                return assetDocumentViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddAssetDocument - {ex}");
                return null;
            }
        }

        public AssetExpenseViewModel AddAssetExpense(Guid id)
        {
            try
            {
                AssetExpenseViewModel assetDocumentViewModel = new AssetExpenseViewModel
                {
                    AssignAssetName = db.AssignAsset.FirstOrDefault(p => p.Id == id).AssignAssetNo,
                    ListOfVendor = (from dtm in db.VendorMaster
                                    where dtm.Status == (int)StatusEnum.Active
                                    orderby dtm.VendorName
                                    select new SelectListItem()
                                    {
                                        Text = dtm.VendorName,
                                        Value = dtm.Id.ToString(),
                                    }).ToList(),
                    ListOfExpense = (from aet in db.AssetExpenseType
                                     where aet.Status == (int)StatusEnum.Active
                                     orderby aet.Id
                                     select new ExpenseSelectListItem()
                                     {
                                         ExpenseName = aet.ExpenseName,
                                         Id = aet.Id,
                                         ParentId = aet.ParentId
                                     }).ToList()
                };
                return assetDocumentViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddAssetDocument - {ex}");
                return null;
            }
        }

        public AssetExpenseViewModel EditAssetExpense(Guid expenseId)
        {
            try
            {
                AssetExpenseViewModel assetExpenseViewModel = (from x in db.AssetExpense
                                                               where x.Id == expenseId
                                                               select new AssetExpenseViewModel()
                                                               {
                                                                   Id = x.Id,
                                                                   AssignAssetId = x.AssignAssetId,
                                                                   Amount = x.Amount,
                                                                   AssignAssetName = db.AssignAsset.FirstOrDefault(p => p.Id == x.AssignAssetId).AssignAssetNo,
                                                                   ExpenseType = x.ExpenseType,
                                                                   ExpenseDate = x.ExpenseDate.HasValue ? x.ExpenseDate.Value : DateTime.Now,
                                                                   StartDate = x.StartDate.HasValue ? x.StartDate.Value : DateTime.Now,
                                                                   EndDate = x.EndDate.HasValue ? x.EndDate.Value : DateTime.Now,
                                                                   Note = x.Note,
                                                                   VendorId = x.VendorId,
                                                                   Source = x.Source,
                                                                   FrequencyTypeId = x.FrequencyTypeId,
                                                               }).FirstOrDefault();



                if (assetExpenseViewModel != null)
                {
                    assetExpenseViewModel.ListOfVendor = (from dtm in db.VendorMaster
                                                          where dtm.Status == (int)StatusEnum.Active
                                                          orderby dtm.VendorName
                                                          select new SelectListItem()
                                                          {
                                                              Text = dtm.VendorName,
                                                              Value = dtm.Id.ToString(),
                                                          }).ToList();

                    assetExpenseViewModel.ListOfExpense = (from aet in db.AssetExpenseType
                                                           where aet.Status == (int)StatusEnum.Active
                                                           orderby aet.Id
                                                           select new ExpenseSelectListItem()
                                                           {
                                                               ExpenseName = aet.ExpenseName,
                                                               Id = aet.Id,
                                                               ParentId = aet.ParentId
                                                           }).ToList();
                }
                return assetExpenseViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo EditAssetExpense - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveAssetDocument(AssetDocumentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    SaveDoc doc = new SaveDoc();
                    AssetDocuments assetDocuments;
                    if (request.DocumentId != Guid.Empty)   //Update 
                    {
                        assetDocuments = db.AssetDocuments.FirstOrDefault(p => p.Id == request.DocumentId);
                        assetDocuments.UpdatedBy = request.CreatedBy;
                        assetDocuments.UpdatedDate = DateTime.Now;
                        db.Entry(assetDocuments).State = EntityState.Modified;

                        MemoryStream ms = new MemoryStream();
                        request.File.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();

                        if (!string.IsNullOrEmpty(base64))
                        {
                            //Remove old Image
                            doc.DeleteImage(assetDocuments.FileName, ImageTypeEnum.AssetDocument, _hostingEnvironment);

                            //Save new Images
                            string name = Guid.NewGuid().ToString();
                            string fileExtention = System.IO.Path.GetExtension(request.DisplayName);
                            string savedImageName = doc.SaveImage(base64, ImageTypeEnum.AssetDocument, name, _hostingEnvironment, ImageSendType.Base64);
                            assetDocuments.FileName = savedImageName;
                            assetDocuments.DisplayName = request.DisplayName;
                            assetDocuments.FileExtension = fileExtention;
                        }
                    }
                    else   //Insert
                    {
                        assetDocuments = new AssetDocuments
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        MemoryStream ms = new MemoryStream();
                        request.File.CopyTo(ms);
                        byte[] fileBytes = ms.ToArray();
                        string base64 = Convert.ToBase64String(fileBytes);
                        ms.Dispose();

                        //Save new Images
                        string name = Guid.NewGuid().ToString();
                        string fileExtention = System.IO.Path.GetExtension(request.DisplayName);
                        string savedImageName = doc.SaveImage(base64, ImageTypeEnum.AssetDocument, name, _hostingEnvironment, ImageSendType.Base64);
                        assetDocuments.FileName = savedImageName;
                        assetDocuments.DisplayName = request.DisplayName;
                        assetDocuments.FileExtension = fileExtention;
                        db.AssetDocuments.Add(assetDocuments);
                    }
                    assetDocuments.AssignAssetId = request.AssignAssetId;
                    assetDocuments.Description = request.Description;
                    assetDocuments.StartDate = request.StartDate;
                    assetDocuments.ExpirationDate = request.ExpirationDate;
                    assetDocuments.DocumentTypeId = request.DocumentTypeId;
                    db.SaveChanges();

                    transaction.Commit();
                    response.Message = $"Asset Document {CommonString.SaveMsg}";
                    response.Data = assetDocuments.Id;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo SaveAssetDocument - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Asset Document {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveAssetDocument - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Document {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel SaveAssetExpense(AssetExpenseViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                try
                {
                    AssetExpense assetExpense;
                    if (request.Id != Guid.Empty)   //Update 
                    {
                        assetExpense = db.AssetExpense.FirstOrDefault(p => p.Id == request.Id);
                        assetExpense.UpdatedBy = request.CreatedBy;
                        assetExpense.UpdatedDate = DateTime.Now;
                        db.Entry(assetExpense).State = EntityState.Modified;
                    }
                    else   //Insert
                    {
                        assetExpense = new AssetExpense
                        {
                            CreatedBy = request.CreatedBy,
                            CreatedDate = DateTime.Now
                        };
                        db.AssetExpense.Add(assetExpense);
                    }
                    assetExpense.AssignAssetId = request.AssignAssetId;
                    assetExpense.ExpenseType = request.ExpenseType;
                    assetExpense.VendorId = request.VendorId;
                    assetExpense.Amount = request.Amount;
                    assetExpense.Source = request.Source;
                    if (request.Source == false)
                    {
                        assetExpense.StartDate = request.StartDate;
                        assetExpense.EndDate = request.EndDate;
                        assetExpense.ExpenseDate = null;
                    }
                    else
                    {
                        assetExpense.ExpenseDate = request.ExpenseDate;
                        assetExpense.StartDate = null;
                        assetExpense.EndDate = null;
                    }
                    assetExpense.FrequencyTypeId = request.FrequencyTypeId;
                    assetExpense.Note = request.Note;
                    db.SaveChanges();

                    response.Message = $"Asset Expense {CommonString.SaveMsg}";
                    response.Data = assetExpense.Id;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ManageAssetRepo SaveAssetExpense - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Asset Expense {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo SaveAssetExpense - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Asset Expense {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel DeleteAssetDocument(Guid documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                AssetDocuments assetDocuments = db.AssetDocuments.FirstOrDefault(p => p.Id == documentId);
                if (assetDocuments != null)
                {
                    doc.DeleteImage(assetDocuments.FileName, ImageTypeEnum.AssetDocument, _hostingEnvironment);
                    db.AssetDocuments.Remove(assetDocuments);
                    db.SaveChanges();
                    response.Message = $"Asset Document {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = $"No Asset Document Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DeleteDocument - {ex }");
                response.Message = $"Asset Document {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteExpense(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssetExpense assetExpense = db.AssetExpense.FirstOrDefault(p => p.Id == expenseId);
                if (assetExpense != null)
                {
                    db.AssetExpense.Remove(assetExpense);
                    db.SaveChanges();
                    response.Message = $"Asset Expense {CommonString.DeleteMsg}";
                }
                else
                {
                    response.Message = $"No Asset Expense Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DeleteExpense - {ex }");
                response.Message = $"Asset Expense {CommonString.DeleteFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        #region Merge Asset

        public ApiResponseModel GetEditMergedAssetList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                MergeAssetViewModelData mergeAssetViewModelData = new MergeAssetViewModelData();
                List<MergeAssetViewModel> model = new List<MergeAssetViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_EditMergedAssetList")
                   .WithSqlParam("UserId", searchRequest.UserId)
                   .WithSqlParam("AssignAssetId", searchRequest.AssignAssetId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<MergeAssetViewModel>().ToList();
                   });

                IQueryable<MergeAssetViewModel> manageAssetListViewModel = model.AsQueryable<MergeAssetViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower().Trim();
                    manageAssetListViewModel = manageAssetListViewModel.Where(e => (e.AssetName != null && e.AssetName.ToLower().Contains(searchText)) ||
                                                         (e.Relation != null && e.Relation.ToLower().Contains(searchText)) ||
                                                         (e.AssignAssetNo != null && e.AssignAssetNo.ToLower().Contains(searchText)) ||
                                                         (e.Description != null && e.Description.ToLower().Contains(searchText))
                                                 );
                }
                manageAssetListViewModel = manageAssetListViewModel.ApplyFiltering(searchRequest.request.Filters);
                mergeAssetViewModelData.Total = manageAssetListViewModel.Count();
                manageAssetListViewModel = manageAssetListViewModel.ApplySorting(searchRequest.request.Sorts);
                manageAssetListViewModel = manageAssetListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                mergeAssetViewModelData.Data = manageAssetListViewModel.ToList();
                response.Data = mergeAssetViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditMergedAssetList - {ex }");
                return null;
            }
        }
        public MergeAssetViewModel AddMergeAsset(Guid AssignAssetId)
        {
            try
            {
                MergeAssetViewModel mergeAssetViewModel = new MergeAssetViewModel
                {
                    ListOfAssignAssetNo = (from aa in db.AssignAsset
                                           join ic in db.ItemCode on aa.ItemCodeId equals ic.ItemCodeId
                                           where aa.Id != AssignAssetId
                                           && aa.ParentAssetId == null   //Parent Asset
                                                                         //aa.ParentAssetId!=null   //Child Asset     
                                           orderby aa.CreatedDate ascending
                                           select new SelectListItem()
                                           {
                                               Text = aa.AssignAssetNo + " - " + ic.ItemDescription,
                                               Value = aa.Id.ToString(),
                                           }).ToList()
                };
                return mergeAssetViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo AddMergeAsset - {ex}");
                return null;
            }
        }
        public ApiResponseModel MergeAssetToParentOrChild(SaveMergeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            string strParentOrChild = request.IsWantToMergeWithParent ? "Parent" : "Child";
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(a => a.Id == request.AssignAssetId);
                    AssignAsset assignAssetMergeWith = db.AssignAsset.FirstOrDefault(a => a.Id == request.AssignAssetIdMergeWith);
                    if (request.IsWantToMergeWithParent == true) //Merge Parent Asset
                    {
                        if (assignAsset != null)
                        {
                            assignAsset.ParentAssetId = request.AssignAssetIdMergeWith;
                            assignAsset.MergedBy = request.MergedBy;
                            assignAsset.MergedDate = DateTime.Now;
                            assignAsset.IsTransactAsWhole = request.IsTransactAsAwhole;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }
                        if (assignAssetMergeWith != null)
                        {
                            assignAssetMergeWith.ParentAssetId = null;
                            assignAssetMergeWith.MergedBy = request.MergedBy;
                            assignAssetMergeWith.MergedDate = DateTime.Now;
                            //assignAsset.IsTransactAsWhole = request.IsTransactAsAwhole;
                            db.Entry(assignAssetMergeWith).State = EntityState.Modified;
                        }
                    }
                    else     //Merge Child Asset
                    {
                        if (assignAsset != null)
                        {
                            assignAsset.ParentAssetId = null;
                            assignAsset.MergedBy = request.MergedBy;
                            assignAsset.MergedDate = DateTime.Now;
                            //assignAsset.IsTransactAsWhole = request.IsTransactAsAwhole;
                            db.Entry(assignAsset).State = EntityState.Modified;
                        }
                        if (assignAssetMergeWith != null)
                        {
                            assignAssetMergeWith.ParentAssetId = request.AssignAssetId;
                            assignAssetMergeWith.MergedBy = request.MergedBy;
                            assignAssetMergeWith.MergedDate = DateTime.Now;
                            assignAssetMergeWith.IsTransactAsWhole = request.IsTransactAsAwhole;
                            db.Entry(assignAssetMergeWith).State = EntityState.Modified;
                        }
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Merge {strParentOrChild} Asset {CommonString.SaveMsg}";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ManageAssetRepo MergeAssetToParentOrChild - {ex }");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Merge {strParentOrChild} Asset {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo MergeAssetToParentOrChild - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Merge {strParentOrChild} Asset {CommonString.SaveFailedMsg}";
            }
            return response;
        }
        public ApiResponseModel UnlinkMergedAsset(UnlinkAssetViewModel request, Guid UpdatedBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssignAsset parentAssignAsset = db.AssignAsset.Where(p => p.Id == request.EditAssignAssetId
                && p.ParentAssetId == request.AssignAssetId).FirstOrDefault();

                if (parentAssignAsset != null)
                {
                    parentAssignAsset.ParentAssetId = null;
                    parentAssignAsset.UpdatedBy = UpdatedBy;
                    parentAssignAsset.UpdatedDate = DateTime.Now;
                    parentAssignAsset.IsTransactAsWhole = false;
                    db.Entry(parentAssignAsset).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Merged Asset {CommonString.UnlinkedMsg}";
                }
                else
                {
                    AssignAsset childassignAsset = db.AssignAsset.Where(p => p.Id == request.AssignAssetId
                                                        && p.ParentAssetId == request.EditAssignAssetId).FirstOrDefault();
                    if (childassignAsset != null)
                    {
                        childassignAsset.ParentAssetId = null;
                        childassignAsset.UpdatedBy = UpdatedBy;
                        childassignAsset.UpdatedDate = DateTime.Now;
                        childassignAsset.IsTransactAsWhole = false;
                        db.Entry(childassignAsset).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = $"Merged Asset {CommonString.UnlinkedMsg}";
                    }
                    else
                    {
                        response.Message = $"No Asset Found.";
                        response.Code = (int)HttpStatusCode.NotFound;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo UnlinkMergedAsset - {ex }");
                response.Message = $"Merged Asset {CommonString.UnlinkedFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel UpdateTransactAsAWhole(UpdateTransactAsAWholeViewModel request, Guid UpdatedBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid? childAssignAssetId = db.AssignAsset.Where(p => p.Id == request.AssignAssetId).Select(p => p.ParentAssetId).FirstOrDefault();
                List<AssignAsset> assignAsset = new List<AssignAsset>();
                if (childAssignAssetId != null && childAssignAssetId != Guid.Empty)
                {
                    assignAsset = db.AssignAsset.Where(p => p.Id == childAssignAssetId || p.ParentAssetId == childAssignAssetId).Where(w => w.ParentAssetId != null).ToList();
                }
                else
                {
                    assignAsset = db.AssignAsset.Where(p => p.Id == request.AssignAssetId || p.ParentAssetId == request.AssignAssetId).Where(w => w.ParentAssetId != null).ToList();
                }
                if (assignAsset != null)
                {
                    foreach (AssignAsset assignasset in assignAsset)
                    {
                        assignasset.IsTransactAsWhole = request.IsTransactAsAwhole;
                        assignasset.UpdatedBy = UpdatedBy;
                        assignasset.UpdatedDate = DateTime.Now;
                        db.Entry(assignasset).State = EntityState.Modified;
                    }
                    db.SaveChanges();
                    response.Message = $"The transact as a whole {CommonString.UpdatedMsg}";
                }
                else
                {
                    response.Message = $"No Asset Found.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo UpdateTransactAsAWhole - {ex }");
                response.Message = $"The transact as a whole {CommonString.UpdatedFailedMsg}";
                response.Code = (int)HttpStatusCode.InternalServerError;
            }
            return response;
        }
        #endregion

        public ApiResponseModel GetEditAssetDocumentList(SearchRequestModel searchRequest)
        {
            try
            {
                SaveDoc doc = new SaveDoc();
                ApiResponseModel response = new ApiResponseModel();
                AssetDocumentViewModelData assetDocumentViewModelData = new AssetDocumentViewModelData();
                IQueryable<AssetDocumentViewModel> assetDocumentViewModel = (from ad in db.AssetDocuments
                                                                             join usr in db.Users on ad.CreatedBy equals usr.ID
                                                                             join a in db.DocumentTypeMaster on ad.DocumentTypeId equals a.Id into aa
                                                                             from dtm in aa.DefaultIfEmpty()
                                                                             where ad.AssignAssetId == searchRequest.AssignAssetId
                                                                             select new AssetDocumentViewModel()
                                                                             {
                                                                                 DocumentId = ad.Id,
                                                                                 AssignAssetId = ad.Id,
                                                                                 Description = ad.Description,
                                                                                 FileName = ad.FileName,
                                                                                 DisplayName = ad.DisplayName,
                                                                                 FileExtension = ad.FileExtension,
                                                                                 DocumentTypeId = ad.DocumentTypeId,
                                                                                 StartDate = ad.StartDate,
                                                                                 ExpirationDate = ad.ExpirationDate,
                                                                                 DocumentTypeName = dtm.DocumentTypeName,
                                                                                 AddedByName = usr.FirstName + ' ' + usr.LastName,
                                                                                 FullFilePath = _hostingEnvironment.ContentRootPath + doc.GetImageURL(ad.FileName, ImageTypeEnum.AssetDocument),
                                                                                 CreatedBy = ad.CreatedBy,
                                                                                 CreatedDate = ad.CreatedDate,
                                                                                 UpdatedBy = ad.UpdatedBy,
                                                                                 UpdatedDate = ad.UpdatedDate,
                                                                             });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    assetDocumentViewModel = assetDocumentViewModel.Where(e => e.Description.ToLower().Contains(searchTextLower) ||
                                                        e.DisplayName.ToLower().Contains(searchTextLower) ||
                                                        e.FileExtension.ToLower().Contains(searchTextLower) ||
                                                        e.AddedByName.ToLower().Contains(searchTextLower) ||
                                                        (e.DocumentTypeName != null && e.DocumentTypeName.ToLower().Contains(searchTextLower))
                                                        );
                }
                assetDocumentViewModel = assetDocumentViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetDocumentViewModelData.Total = assetDocumentViewModel.Count();
                assetDocumentViewModel = assetDocumentViewModel.ApplySorting(searchRequest.request.Sorts);
                assetDocumentViewModel = assetDocumentViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetDocumentViewModelData.Data = assetDocumentViewModel.ToList();
                response.Data = assetDocumentViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AssetCategoryRepo GetEditAssetDocumentList - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetEditAssetExpenseList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                AssetExpenseViewModelData assetExoenseViewModelData = new AssetExpenseViewModelData();
                IQueryable<AssetExpenseViewModel> assetExpenseViewModel = (from ad in db.AssetExpense
                                                                           join v in db.VendorMaster on ad.VendorId equals v.Id into aa
                                                                           from v in aa.DefaultIfEmpty()
                                                                           join ae in db.AssetExpenseType on ad.ExpenseType equals ae.Id into bb
                                                                           from ae in bb.DefaultIfEmpty()
                                                                           where ad.AssignAssetId == searchRequest.AssignAssetId
                                                                           select new AssetExpenseViewModel()
                                                                           {
                                                                               Id = ad.Id,
                                                                               VendorId = v.Id,
                                                                               AssignAssetId = ad.AssignAssetId,
                                                                               ExpenseTypeName = ae.ExpenseName,
                                                                               VendorName = v.VendorName,
                                                                               Amount = ad.Amount,
                                                                               Source = ad.Source,
                                                                               Note = ad.Note,
                                                                               ExpenseDate = ad.ExpenseDate.HasValue ? ad.ExpenseDate.Value : (DateTime?)null,
                                                                               StartDate = ad.StartDate.HasValue ? ad.StartDate.Value : (DateTime?)null,
                                                                               EndDate = ad.EndDate.HasValue ? ad.EndDate.Value : (DateTime?)null,
                                                                               ExpenseType = ad.ExpenseType,
                                                                               CreatedBy = ad.CreatedBy,
                                                                               CreatedDate = ad.CreatedDate,
                                                                               UpdatedBy = ad.UpdatedBy,
                                                                               UpdatedDate = ad.UpdatedDate,
                                                                           });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    assetExpenseViewModel = assetExpenseViewModel.Where(e => e.VendorName.ToLower().Contains(searchTextLower) ||
                                                        e.Amount.ToString().ToLower().Contains(searchTextLower) ||
                                                        e.ExpenseDate.ToString().ToLower().Contains(searchTextLower) ||
                                                        e.Note.ToLower().Contains(searchTextLower)
                                                        );
                }
                assetExpenseViewModel = assetExpenseViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetExoenseViewModelData.Total = assetExpenseViewModel.Count();
                assetExpenseViewModel = assetExpenseViewModel.ApplySorting(searchRequest.request.Sorts);
                assetExpenseViewModel = assetExpenseViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetExoenseViewModelData.Data = assetExpenseViewModel.ToList();
                response.Data = assetExoenseViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetExpenseList - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetEditAssetReservationList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                EditAssetReservationListViewModelData editAssetReservationListViewModelData = new EditAssetReservationListViewModelData();
                List<EditAssetReservationListViewModel> model = new List<EditAssetReservationListViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_EditAssetReservationList")
                   .WithSqlParam("UserId", searchRequest.UserId)
                   .WithSqlParam("AssignAssetId", searchRequest.AssignAssetId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<EditAssetReservationListViewModel>().ToList();
                   });
                IQueryable<EditAssetReservationListViewModel> editAssetReservationListViewModel = model.AsQueryable<EditAssetReservationListViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower().Trim();
                    editAssetReservationListViewModel = editAssetReservationListViewModel.Where(e => e.ReserveTypeName.ToLower().Contains(searchText) ||
                                                         e.CustomerName.ToLower().Contains(searchText) ||
                                                         e.CustomerRepresentativeName.ToLower().Contains(searchText) ||
                                                         (e.BranchLocationName != null && e.BranchLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssetLocationName != null && e.AssetLocationName.ToLower().Contains(searchText)) ||
                                                         (e.AssignedToName != null && e.AssignedToName.ToLower().Contains(searchText)) ||
                                                         (e.Notes != null && e.Notes.ToLower().Contains(searchText))
                                                 );
                }
                editAssetReservationListViewModel = editAssetReservationListViewModel.ApplyFiltering(searchRequest.request.Filters);
                editAssetReservationListViewModelData.Total = editAssetReservationListViewModel.Count();
                editAssetReservationListViewModel = editAssetReservationListViewModel.ApplySorting(searchRequest.request.Sorts);
                editAssetReservationListViewModel = editAssetReservationListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                editAssetReservationListViewModelData.Data = editAssetReservationListViewModel.ToList();
                response.Data = editAssetReservationListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetReservationList - {ex }");
                return null;
            }
        }

        public ApiResponseModel GetEditAssetHistoryList(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                AssetEventHistoryViewModelData assetEventHistoryViewModelData = new AssetEventHistoryViewModelData();
                List<AssetEventHistoryViewModel> model = new List<AssetEventHistoryViewModel>();
                db.LoadStoredProc("dbo.SP_DataTable_EditAssetHistoryList")
                   .WithSqlParam("UserId", searchRequest.UserId)
                   .WithSqlParam("AssignAssetId", searchRequest.AssignAssetId)
                   .ExecuteStoredProc((handler) =>
                   {
                       model = handler.ReadToList<AssetEventHistoryViewModel>().ToList();
                   });
                IQueryable<AssetEventHistoryViewModel> manageAssetListViewModel = model.AsQueryable<AssetEventHistoryViewModel>();
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchText = searchRequest.searchText.ToLower().Trim();
                    manageAssetListViewModel = manageAssetListViewModel.Where(e => //e.Date.ToLower().Contains(searchText) ||
                                                        (e.Time != null && e.Time.ToLower().Contains(searchText)) ||
                                                         (e.Event != null && e.Event.ToLower().Contains(searchText)) ||
                                                         (e.AssignedToName != null && e.AssignedToName.ToLower().Contains(searchText)) ||
                                                         (e.AssetLocationName != null && e.AssetLocationName.ToLower().Contains(searchText)) ||
                                                         //(e.DueDate != null && e.DueDate.ToString().Contains(searchText)) ||
                                                         (e.Status != null && e.Status.ToLower().Contains(searchText)) ||
                                                         (e.Notes != null && e.Notes.ToLower().Contains(searchText)) ||
                                                         (e.ActionByName != null && e.ActionByName.ToLower().Contains(searchText))
                                                 );
                }
                manageAssetListViewModel = manageAssetListViewModel.ApplyFiltering(searchRequest.request.Filters);
                assetEventHistoryViewModelData.Total = manageAssetListViewModel.Count();
                manageAssetListViewModel = manageAssetListViewModel.ApplySorting(searchRequest.request.Sorts);
                manageAssetListViewModel = manageAssetListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                assetEventHistoryViewModelData.Data = manageAssetListViewModel.ToList();
                response.Data = assetEventHistoryViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetEditAssetHistoryList - {ex }");
                return null;
            }
        }

        #endregion


        public ApiResponseModel DeleteAsset(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                int usedCount = 0;
                string message = "";
                usedCount = (from ufa in db.UserFleetAssetMapping
                             join usr in db.Employee on ufa.UserId equals usr.ID
                             join aa in db.AssignAsset on ufa.AssignAssetId equals aa.Id
                             where usr.IsDriver == true && aa.IsDeleted == false
                             select ufa.AssignAssetId).Count(p => p == id);
                if (usedCount > 0)
                {
                    response.Code = (int)HttpStatusCode.Forbidden;
                    response.Message = $"Can not delete Asset because it is already used in {message}.";
                    return response;
                }
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.Id == id);
                if (assignAsset != null)
                {
                    assignAsset.IsDeleted = true;
                    db.Entry(assignAsset).State = EntityState.Modified;
                    db.SaveChanges();
                    response.Message = $"Assign Asset {CommonString.DeleteMsg}";
                    response.Data = assignAsset.Id;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DeleteAsset - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public AssignAssetsViewModel AddNewAsset()
        {
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                AssignAssetsViewModel assignAssetsViewModel = new AssignAssetsViewModel
                {
                    ReceivedDate = DateTime.Now,
                    //AssetCategoryId = (from ac in db.AssetCategory
                    //                   where ac.Status == (int)StatusEnum.Active
                    //                   && ac.ItemCategoryId == itemCode.ItemCategoryId
                    //                   && ac.ItemClassId == itemCode.ItemClassId
                    //                   select
                    //                      ac.AssetCategoryId
                    //                                     ).FirstOrDefault(),
                    ListOfAssignmentType = (from at in db.AssignmentType
                                            where at.Status == (int)StatusEnum.Active
                                            orderby at.AssignmentTypeName
                                            select new SelectListItem()
                                            {
                                                Text = at.AssignmentTypeName,
                                                Value = at.AssignmentTypeId.ToString(),
                                            }).ToList(),
                    ListOfDepartment = (from dpt in db.Department
                                        where dpt.Status == (int)StatusEnum.Active
                                        orderby dpt.DepartmentName
                                        select new SelectListItem()
                                        {
                                            Text = dpt.DepartmentName,
                                            Value = dpt.DepartmentId.ToString(),
                                        }).ToList(),
                    ListOfSupervisor = (from m in db.Employee
                                        //join ur in db.UserRoleMapping on m.ID equals ur.UserId
                                        //join r in db.Role on ur.RoleId equals r.RoleId
                                        //where r.Status == (int)StatusEnum.Active
                                        where m.Status == (int)StatusEnum.Active
                                        //&& r.RoleName == "Employee"
                                        orderby m.FirstName + ' ' + m.LastName
                                        select new SelectListItem()
                                        {
                                            Text = m.FirstName + ' ' + m.LastName,
                                            Value = m.ID.ToString(),
                                        }).ToList(),
                    ListOfBranchLocation = (from bl in db.BranchLocation
                                            where bl.Status == (int)StatusEnum.Active
                                            orderby bl.BranchLocationName
                                            select new SelectListItem()
                                            {
                                                Text = bl.BranchLocationName,
                                                Value = bl.BranchId.ToString(),
                                            }).ToList(),
                    ListOfAssetCategory = (from ac in db.AssetCategory
                                           where ac.Status == (int)StatusEnum.Active
                                           orderby ac.AssetCategoryName
                                           select new SelectListItem()
                                           {
                                               Text = ac.AssetCategoryName,
                                               Value = ac.AssetCategoryId.ToString(),
                                           }).ToList(),
                    ListOfAssetLocation = (from al in db.AssetLocation
                                           where al.Status == (int)StatusEnum.Active
                                           orderby al.AssetLocationName
                                           select new SelectListItem()
                                           {
                                               Text = al.AssetLocationName,
                                               Value = al.AssetLocationId.ToString(),
                                           }).ToList(),
                    ListOfBillableAsset = yesNoList,
                    ListOfItemClass=(from ic in db.ItemClass
                                     where ic.Status==(int)StatusEnum.Active
                                     orderby ic.ItemClassName
                                     select new SelectListItem()
                                     {
                                         Text=ic.ItemClassName,
                                         Value=ic.ItemClassId.ToString()
                                     }).ToList()
                };
                return assignAssetsViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderRepo AddAssignAssets - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetItemClassList(Guid assetCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                AssetCategoryByItemCodeViewModel assetCategoryByItemCode = new AssetCategoryByItemCodeViewModel();
                assetCategoryByItemCode = (from ac in db.AssetCategory
                                           where ac.Status == (int)StatusEnum.Active && ac.AssetCategoryId == assetCategoryId
                                           select new AssetCategoryByItemCodeViewModel
                                           {
                                               ItemCategoryId = ac.ItemCategoryId,
                                               //ItemClassId = ac.ItemClassId,
                                           }).FirstOrDefault();
                if (assetCategoryByItemCode != null)
                {
                    assetCategoryByItemCode.ListOfItemClass = (from ic in db.ItemClass
                                                               where ic.Status == (int)StatusEnum.Active
                                                               select new SelectListItem()
                                                               {
                                                                   Text = ic.ItemClassName,
                                                                   Value = ic.ItemClassId.ToString(),
                                                               }).Distinct().ToList();
                    assetCategoryByItemCode.ItemCategory = db.ItemCategory.Where(x => x.ItemCategoryId == assetCategoryByItemCode.ItemCategoryId).Select(r => r.ItemCategoryName).FirstOrDefault();
                    //assetCategoryByItemCode.ItemClass = db.ItemClass.Where(x => x.ItemClassId == assetCategoryByItemCode.ItemClassId).Select(r => r.ItemClassName).FirstOrDefault();
                    response.Data = assetCategoryByItemCode;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo GetItemClassList - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        #region Dropdown Filter 

        public ApiResponseModel DetailTabStatusFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = aeas.Status
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "DetailTabStatusFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DetailTabCustomerFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {

                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = aeh.AssetEventAndStatusId == 8 ? (from da in db.DisposeAsset
                                                                                     join cst in db.Customer on da.CustomerId equals cst.CustomerId
                                                                                     where da.AssignAssetId == aeh.AssignAssetId
                                                                                     orderby da.CreatedDate descending
                                                                                     select cst.CustomerName
                                                                                    ).FirstOrDefault() :
                                                   aeh.AssetEventAndStatusId == 10 ? (from da in db.SellAsset
                                                                                      join cst in db.Customer on da.CustomerId equals cst.CustomerId
                                                                                      where da.AssignAssetId == aeh.AssignAssetId
                                                                                      orderby da.CreatedDate descending
                                                                                      select cst.CustomerName
                                                                                    ).FirstOrDefault() :
                                                  aeh.AssetEventAndStatusId == 11 ? (from da in db.LeaseStartAsset
                                                                                     join cst in db.Customer on da.CustomerId equals cst.CustomerId
                                                                                     where da.AssignAssetId == aeh.AssignAssetId
                                                                                     orderby da.CreatedDate descending
                                                                                     select cst.CustomerName
                                                                                    ).FirstOrDefault() :
                                                 aeh.AssetEventAndStatusId == 13 ? (from da in db.LeaseTransferAsset
                                                                                    join cst in db.Customer on da.CustomerId equals cst.CustomerId
                                                                                    where da.AssignAssetId == aeh.AssignAssetId
                                                                                    orderby da.CreatedDate descending
                                                                                    select cst.CustomerName
                                                                                    ).FirstOrDefault() : null,
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = " DetailTabCustomerFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabCustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabCustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DetailTabCustomerRepresenatativeFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = aeh.AssetEventAndStatusId == 8 ? (from da in db.DisposeAsset
                                                                                     join cf in db.CustomerForeman on da.CustomerRepId equals cf.CustomerForemanId
                                                                                     where da.AssignAssetId == aeh.AssignAssetId
                                                                                     orderby da.CreatedDate descending
                                                                                     select cf.FirstName + ' ' + cf.LastName
                                                                                    ).FirstOrDefault() :
                                                   aeh.AssetEventAndStatusId == 10 ? (from da in db.SellAsset
                                                                                      join cf in db.CustomerForeman on da.CustomerRepresentativeId equals cf.CustomerForemanId
                                                                                      where da.AssignAssetId == aeh.AssignAssetId
                                                                                      orderby da.CreatedDate descending
                                                                                      select cf.FirstName + ' ' + cf.LastName
                                                                                    ).FirstOrDefault() :
                                                  aeh.AssetEventAndStatusId == 11 ? (from da in db.LeaseStartAsset
                                                                                     join cf in db.CustomerForeman on da.CustomerRepresentativeId equals cf.CustomerForemanId
                                                                                     where da.AssignAssetId == aeh.AssignAssetId
                                                                                     orderby da.CreatedDate descending
                                                                                     select cf.FirstName + ' ' + cf.LastName
                                                                                    ).FirstOrDefault() :
                                                 aeh.AssetEventAndStatusId == 13 ? (from da in db.LeaseTransferAsset
                                                                                    join cf in db.CustomerForeman on da.CustomerRepresentativeId equals cf.CustomerForemanId
                                                                                    where da.AssignAssetId == aeh.AssignAssetId
                                                                                    orderby da.CreatedDate descending
                                                                                    select cf.FirstName + ' ' + cf.LastName
                                                                                    ).FirstOrDefault() :
                                               aeh.AssetEventAndStatusId == 14 ? (from da in db.ReserveAsset
                                                                                  join cf in db.CustomerForeman on da.CustomerRepresentativeId equals cf.CustomerForemanId
                                                                                  where da.AssignAssetId == aeh.AssignAssetId
                                                                                  orderby da.CreatedDate descending
                                                                                  select cf.FirstName + ' ' + cf.LastName
                                                                                    ).FirstOrDefault() : null,
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = " DetailTabCustomerFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabCustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabCustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DetailTabBranchLocationFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = branchLocation.BranchLocationName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "DetailTabStatusFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DetailTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = assetLocation.AssetLocationName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "DetailTabStatusFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DetailTabAssignedToFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aa in db.AssignAsset on aeh.AssignAssetId equals aa.Id
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join sup in db.Employee on aa.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join bl in db.BranchLocation on aa.BranchLocationId equals bl.BranchId into blJoin
                                        from branchLocation in blJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = supervisor.FirstName + ' ' + supervisor.LastName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "DetailTabStatusFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DetailTabStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DetailTabStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }


        public ApiResponseModel DocumentTabFileTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetDocuments
                                    join usr in db.Users on ad.CreatedBy equals usr.ID
                                    join a in db.DocumentTypeMaster on ad.DocumentTypeId equals a.Id into aa
                                    from dtm in aa.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = ad.FileExtension
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "DocumentTabFileTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DocumentTabFileTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentTabFileTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DocumentTabFileNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetDocuments
                                    join usr in db.Users on ad.CreatedBy equals usr.ID
                                    join a in db.DocumentTypeMaster on ad.DocumentTypeId equals a.Id into aa
                                    from dtm in aa.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = ad.DisplayName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "DocumentTabFileNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DocumentTabFileNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentTabFileNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DocumentTabDocumentTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetDocuments
                                    join usr in db.Users on ad.CreatedBy equals usr.ID
                                    join a in db.DocumentTypeMaster on ad.DocumentTypeId equals a.Id into aa
                                    from dtm in aa.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = dtm.DocumentTypeName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "DocumentTabFileNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DocumentTabFileNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentTabFileNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel DocumentTabAddedByFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetDocuments
                                    join usr in db.Users on ad.CreatedBy equals usr.ID
                                    join a in db.DocumentTypeMaster on ad.DocumentTypeId equals a.Id into aa
                                    from dtm in aa.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = usr.FirstName + ' ' + usr.LastName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "DocumentTabAddedByFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo DocumentTabAddedByFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"DocumentTabAddedByFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabReserveTypeFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = ra.ReserveTypeId == 1 ? "Check Out" : ra.ReserveTypeId == 2 ? "Lease" : ""
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabReserveTypeFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabReserveTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabReserveTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabCustomerFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        join aa in db.AssignAsset on ra.AssignAssetId equals aa.Id into bb
                                        from assign in bb.DefaultIfEmpty()
                                        join c in db.PurchaseOrder on assign.PurchaseOrderId equals c.PurchaseOrderId into cc
                                        from po in cc.DefaultIfEmpty()
                                        join d in db.Customer on po.CustomerId equals d.CustomerId into dd
                                        from cst in dd.DefaultIfEmpty()
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = cst.CustomerName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabCustomerFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabCustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabCustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabCustomerRepresentativeFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        join a in db.CustomerForeman on ra.CustomerRepresentativeId equals a.CustomerForemanId into aa
                                        from cf in aa.DefaultIfEmpty()
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = cf.FirstName + ' ' + cf.LastName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabCustomerFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabCustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabCustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabBranchLocationFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        join aa in db.AssignAsset on ra.AssignAssetId equals aa.Id into bb
                                        from assign in bb.DefaultIfEmpty()
                                        join c in db.BranchLocation on assign.BranchLocationId equals c.BranchId into cc
                                        from bl in cc.DefaultIfEmpty()
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = bl.BranchLocationName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabCustomerFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabCustomerFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabCustomerFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        join aa in db.AssignAsset on ra.AssignAssetId equals aa.Id into bb
                                        from assign in bb.DefaultIfEmpty()
                                        join d in db.AssetLocation on ra.AssetLocationId equals d.AssetLocationId into dd
                                        from alra in dd.DefaultIfEmpty()
                                        join c in db.AssetLocation on assign.AssetLocationId equals c.AssetLocationId into cc
                                        from al in cc.DefaultIfEmpty()
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = alra.AssetLocationName != null ? alra.AssetLocationName : al.AssetLocationName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabAssetLocationFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabAssetLocationFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabAssetLocationFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ReserveTabAssignedToFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from ra in db.ReserveAsset
                                        join aa in db.AssignAsset on ra.AssignAssetId equals aa.Id into bb
                                        from assign in bb.DefaultIfEmpty()
                                        join c in db.Employee on assign.SupervisorId equals c.ID into cc
                                        from sup in cc.DefaultIfEmpty()
                                        where ra.AssignAssetId == assignAssetId
                                        select new SelectListItem()
                                        {
                                            Text = sup.FirstName + ' ' + sup.LastName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "ReserveTabAssignedToFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ReserveTabAssignedToFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ReserveTabAssignedToFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel IncomeTabFilter(Guid assignAssetId, string fieldName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tabName = (from aa in db.AssignAsset
                               join ac in db.AssetCategory on aa.AssetCategoryId equals ac.AssetCategoryId
                               where ac.Status == (int)StatusEnum.Active
                               join ic in db.ItemCategory on ac.ItemCategoryId equals ic.ItemCategoryId
                               where ic.Status == (int)StatusEnum.Active
                               join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                               where psm.Status == (int)StatusEnum.Active
                               join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                               where jtc.Status == (int)StatusEnum.Active
                               where aa.IsDeleted == false && aa.Id == assignAssetId
                               select
                                   jtc.Name
                           ).FirstOrDefault();
                var listOfFilter = new List<SelectListItem>();
                if (tabName == "Fleet")
                {
                    listOfFilter = (from e in db.AssignAsset
                                    join a in db.JobTicketFleetDetail on e.Id equals a.AssignAssetId into aa
                                    from jfd in aa.DefaultIfEmpty()
                                    join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                    join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                    join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                    join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                    join sup in db.Employee on jt.SupervisorId equals sup.ID
                                    join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                    where e.IsDeleted == false && e.Id == assignAssetId
                                    orderby jt.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = fieldName == "TicketNo" ? jt.JobTicketNo :
                                               fieldName == "CustomerName" ? cst.CustomerName :
                                               fieldName == "OrderedBy" ? ucb.FirstName + ' ' + ucb.LastName :
                                               fieldName == "Supervisor" ? sup.FirstName + ' ' + sup.LastName :
                                               fieldName == "LeaseLocation" ? ll.LeaseLocationName :
                                               fieldName == "AFE" ? jt.AFENumber :
                                               fieldName == "BillingType" ? bt.BilingTypeName :
                                               fieldName == "ClassType" ? jct.JobClassTypeName : null
                                    }).Distinct().ToList();
                }
                else if (tabName == "Equipment")
                {
                    listOfFilter = (from e in db.AssignAsset
                                    join a in db.JobTicketEquipmentsDetail on e.Id equals a.AssignAssetId into aa
                                    from jfd in aa.DefaultIfEmpty()
                                    join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                    join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                    join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                    join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                    join sup in db.Employee on jt.SupervisorId equals sup.ID
                                    join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                    where e.IsDeleted == false && e.Id == assignAssetId
                                    orderby jt.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = fieldName == "TicketNo" ? jt.JobTicketNo :
                                               fieldName == "CustomerName" ? cst.CustomerName :
                                               fieldName == "OrderedBy" ? ucb.FirstName + ' ' + ucb.LastName :
                                               fieldName == "Supervisor" ? sup.FirstName + ' ' + sup.LastName :
                                               fieldName == "LeaseLocation" ? ll.LeaseLocationName :
                                               fieldName == "AFE" ? jt.AFENumber :
                                               fieldName == "BillingType" ? bt.BilingTypeName :
                                               fieldName == "ClassType" ? jct.JobClassTypeName : null
                                    }).Distinct().ToList();
                }
                else if (tabName == "Hauler")
                {
                    listOfFilter = (from e in db.AssignAsset
                                    join a in db.JobTicketHaulDetail on e.Id equals a.AssignAssetId into aa
                                    from jfd in aa.DefaultIfEmpty()
                                    join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                    join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                    join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                    join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                    join sup in db.Employee on jt.SupervisorId equals sup.ID
                                    join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                    where e.IsDeleted == false && e.Id == assignAssetId
                                    orderby jt.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = fieldName == "TicketNo" ? jt.JobTicketNo :
                                               fieldName == "CustomerName" ? cst.CustomerName :
                                               fieldName == "OrderedBy" ? ucb.FirstName + ' ' + ucb.LastName :
                                               fieldName == "Supervisor" ? sup.FirstName + ' ' + sup.LastName :
                                               fieldName == "LeaseLocation" ? ll.LeaseLocationName :
                                               fieldName == "AFE" ? jt.AFENumber :
                                               fieldName == "BillingType" ? bt.BilingTypeName :
                                               fieldName == "ClassType" ? jct.JobClassTypeName : null
                                    }).Distinct().ToList();
                }
                else if (tabName == "Service")
                {
                    listOfFilter = (from e in db.AssignAsset
                                    join a in db.JobTicketServiceDetail on e.Id equals a.AssignAssetId into aa
                                    from jfd in aa.DefaultIfEmpty()
                                    join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                    join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                    join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                    join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                    join sup in db.Employee on jt.SupervisorId equals sup.ID
                                    join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                    where e.IsDeleted == false && e.Id == assignAssetId
                                    orderby jt.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = fieldName == "TicketNo" ? jt.JobTicketNo :
                                               fieldName == "CustomerName" ? cst.CustomerName :
                                               fieldName == "OrderedBy" ? ucb.FirstName + ' ' + ucb.LastName :
                                               fieldName == "Supervisor" ? sup.FirstName + ' ' + sup.LastName :
                                               fieldName == "LeaseLocation" ? ll.LeaseLocationName :
                                               fieldName == "AFE" ? jt.AFENumber :
                                               fieldName == "BillingType" ? bt.BilingTypeName :
                                               fieldName == "ClassType" ? jct.JobClassTypeName : null
                                    }).Distinct().ToList();
                }
                else  // Material
                {
                    listOfFilter = (from e in db.AssignAsset
                                    join a in db.JobTicketMaterialDetail on e.Id equals a.AssignAssetId into aa
                                    from jfd in aa.DefaultIfEmpty()
                                    join jt in db.JobTicket on jfd.JobTicketId equals jt.JobTicketId
                                    where jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved || jt.ApprovedStatus == (int)ApprovedStatusEnum.Pending
                                    join bt in db.FieldTicketBilingType on jt.BillingTypeId equals bt.BilingTypeId
                                    join cst in db.Customer on jt.CustomerId equals cst.CustomerId
                                    join jct in db.JobClassType on jt.JobClassTypeId equals jct.JobClassTypeId
                                    join ll in db.LeaseLocation on jt.LeaseLocationId equals ll.LeaseLocationId
                                    join sup in db.Employee on jt.SupervisorId equals sup.ID
                                    join ucb in db.Users on jt.CreatedBy equals ucb.ID
                                    where e.IsDeleted == false && e.Id == assignAssetId
                                    orderby jt.CreatedDate descending
                                    select new SelectListItem()
                                    {
                                        Text = fieldName == "TicketNo" ? jt.JobTicketNo :
                                               fieldName == "CustomerName" ? cst.CustomerName :
                                               fieldName == "OrderedBy" ? ucb.FirstName + ' ' + ucb.LastName :
                                               fieldName == "Supervisor" ? sup.FirstName + ' ' + sup.LastName :
                                               fieldName == "LeaseLocation" ? ll.LeaseLocationName :
                                               fieldName == "AFE" ? jt.AFENumber :
                                               fieldName == "BillingType" ? bt.BilingTypeName :
                                               fieldName == "ClassType" ? jct.JobClassTypeName : null
                                    }).Distinct().ToList();
                }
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
                    response.Message = "IncomeTabFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo IncomeTabFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"IncomeTabFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ExpenseTabExpenseTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetExpense
                                    join v in db.VendorMaster on ad.VendorId equals v.Id into aa
                                    from v in aa.DefaultIfEmpty()
                                    join ae in db.AssetExpenseType on ad.ExpenseType equals ae.Id into bb
                                    from ae in bb.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = ae.ExpenseName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "ExpenseTabExpenseTypeFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ExpenseTabExpenseTypeFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ExpenseTabExpenseTypeFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ExpenseTabVendorNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetExpense
                                    join v in db.VendorMaster on ad.VendorId equals v.Id into aa
                                    from v in aa.DefaultIfEmpty()
                                    join ae in db.AssetExpenseType on ad.ExpenseType equals ae.Id into bb
                                    from ae in bb.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = v.VendorName
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "ExpenseTabVendorNameFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ExpenseTabVendorNameFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ExpenseTabVendorNameFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel ExpenseTabSourceFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var ListOfFilter = (from ad in db.AssetExpense
                                    join v in db.VendorMaster on ad.VendorId equals v.Id into aa
                                    from v in aa.DefaultIfEmpty()
                                    join ae in db.AssetExpenseType on ad.ExpenseType equals ae.Id into bb
                                    from ae in bb.DefaultIfEmpty()
                                    where ad.AssignAssetId == assignAssetId
                                    select new SelectListItem()
                                    {
                                        Text = ad.Source ? "Single Expense" : "Recurring Expense"
                                    }).Distinct().ToList();
                ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                if (ListOfFilter == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                else
                {
                    response.Data = ListOfFilter;
                    response.Message = "ExpenseTabSourceFilter Success.";
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo ExpenseTabSourceFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ExpenseTabSourceFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HistoryTabEventFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join cb in db.Users on aeh.CreatedBy equals cb.ID
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join sup in db.Employee on aeh.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        orderby aeh.CreatedDate descending
                                        select new SelectListItem()
                                        {
                                            Text = aeas.Event
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "HistoryTabEventFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo HistoryTabEventFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HistoryTabEventFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HistoryTabAssignedToFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join cb in db.Users on aeh.CreatedBy equals cb.ID
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join sup in db.Employee on aeh.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        orderby aeh.CreatedDate descending
                                        select new SelectListItem()
                                        {
                                            Text = $"{supervisor.FirstName} {supervisor.LastName}"
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "HistoryTabAssignedToFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo HistoryTabAssignedToFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HistoryTabAssignedToFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HistoryTabAssetLocationFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join cb in db.Users on aeh.CreatedBy equals cb.ID
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join sup in db.Employee on aeh.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        orderby aeh.CreatedDate descending
                                        select new SelectListItem()
                                        {
                                            Text = assetLocation.AssetLocationName
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "HistoryTabAssetLocationFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo HistoryTabAssetLocationFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HistoryTabAssetLocationFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HistoryTabStatusFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join cb in db.Users on aeh.CreatedBy equals cb.ID
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join sup in db.Employee on aeh.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        orderby aeh.CreatedDate descending
                                        select new SelectListItem()
                                        {
                                            Text = aeas.Status
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "HistoryTabStatusFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo HistoryTabStatusFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HistoryTabStatusFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel HistoryTabActionByFilter(Guid assignAssetId, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == currentUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == currentUserId
                                                               select r.RoleName).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo != null && userRequiredInfo.userRoles != null && userRequiredInfo.userRoles.Contains("Super Admin"))  //Admin User
                {
                    var ListOfFilter = (from aeh in db.AssetEventHistory
                                        join aeas in db.AssetEventAndStatus on aeh.AssetEventAndStatusId equals aeas.ID
                                        join cb in db.Users on aeh.CreatedBy equals cb.ID
                                        join al in db.AssetLocation on aeh.AssetLocationId equals al.AssetLocationId into alJoin
                                        from assetLocation in alJoin.DefaultIfEmpty()
                                        join sup in db.Employee on aeh.SupervisorId equals sup.ID into supJoin
                                        from supervisor in supJoin.DefaultIfEmpty()
                                        where aeh.AssignAssetId == assignAssetId
                                        orderby aeh.CreatedDate descending
                                        select new SelectListItem()
                                        {
                                            Text = $"{cb.FirstName} {cb.LastName}"
                                        }).Distinct().ToList();
                    ListOfFilter = ListOfFilter.Where(p => p.Text != null).Distinct().ToList();
                    if (ListOfFilter == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = ListOfFilter;
                        response.Message = "HistoryTabActionByFilter Success.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetRepo HistoryTabActionByFilter - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"HistoryTabActionByFilter failed.";
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #endregion

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {

                    AssignAsset po = db.AssignAsset.FirstOrDefault(p => p.Id == itemId);

                    ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                    arvm.Id = itemId;
                    arvm.ApprovedStatus = request.ApprovedStatus;
                    arvm.RejectReason = request.RejectReason;
                    arvm.NewId = request.NewId;

                    response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.AssetApproval, true);

                    JTApprovedModel jtmv = new JTApprovedModel();
                    jtmv.Id = itemId;
                    jtmv.Name = po.AssignAssetNo;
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
                _logger.LogError($"ManageAssetRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
    }
}
